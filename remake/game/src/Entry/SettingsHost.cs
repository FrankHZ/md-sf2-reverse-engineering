using Godot;
using Sf2.Remake.GodotAdapter.Audio;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter;

public sealed partial class GameRoot
{
    internal bool LargeTextEnabled => _input?.Settings.LargeText ?? true;
    internal event Action<bool>? ReadingSizeChanged;

    private SettingsStore? _preferences;
    private SettingsView? _settings;
    private string? _settingsNotice;
    private bool _settingsOverride;
    private InputEvent? _settingsActivation, _settingsRelease;
    private bool _battleSettings;

    public string ReadSettingsHostObservationJson() => System.Text.Json.JsonSerializer.Serialize(new
    { applied = _input?.Settings, hints = _input?.ObserveHints(), acceleration = _input?.ObserveAccelerationState(), releaseBarrier = _releaseBarrier, remapRelease = _settingsRelease?.AsText(),
        remapDevice = _settingsRelease?.Device, held = _input?.GameplayHeld, localization = GameText.Observe() });

    private void HandleSettingsAction(GameAction action, InputEvent input)
    {
        _settingsActivation = input;
        try { _settings?.Handle(action, input); }
        finally { _settingsActivation = null; }
    }

    // Only the event that activated Apply survives remapping. No historical key set
    // participates in global admission; focus loss cancels this temporary barrier.
    private bool BlockSettingsRelease(InputEvent input)
    {
        if (_settingsRelease is null || input is InputEventMouse) return false;
        _input?.Resolve(input); _input?.DisarmMovement(); _input?.DisarmWait();
        bool released = (_settingsRelease, input) switch
        {
            (InputEventKey old, InputEventKey current) => old.Keycode == current.Keycode && !current.Pressed,
            (InputEventJoypadButton old, InputEventJoypadButton current) => old.Device == current.Device && old.ButtonIndex == current.ButtonIndex && !current.Pressed,
            (InputEventJoypadMotion old, InputEventJoypadMotion current) => old.Device == current.Device && old.Axis == current.Axis && Math.Abs(current.AxisValue) < 0.35f,
            _ => false,
        };
        if (released) { _settingsRelease = null; DisarmInput(); }
        return true;
    }

    private void HostFocusLost()
    {
        _input?.HintFocus(false);
        DisarmInput();
        _input?.ReleaseMappedHolds();
        _windowRecovery?.Suspend();
        _entry?.SuspendPointer();
        _slots?.SuspendPointer();
        _windowQuit?.SuspendPointer();
        _opening?.Pointer.Suspend();
        ApplyHostPause();
        _systemMenu?.SuspendPointer();
        if (_settings is null && _settingsRelease is null) return;
        _settingsRelease = null; _releaseBarrier = false;
        _settings?.AbortCapture(); _settings?.SuspendPointer();
    }

    private void SettingsNotification(int what)
    {
        if (what == NotificationWMCloseRequest)
        {
            if (_preview is not null) return;
            // Cancel the draft before the existing Quit owner creates any confirmation.
            CloseSettings(); RequestQuit();
        }
    }

    private void LoadPreferences(string? launchOverride)
    {
        _settingsOverride = launchOverride is not null;
        InputSettings settings;
        if (launchOverride is not null)
        {
            settings = InputSettings.Load(launchOverride);
            _settingsNotice = "This launch uses a read-only --input-settings override. Relaunch without it to edit ordinary preferences.";
        }
        else
        {
            try
            {
                _preferences = new SettingsStore(Selected("SF2_SAVE_ROOT"), Selected("SF2_SAVE_NAMESPACE"),
                    Entry.PackagedStartup.StorageBoundary);
                settings = _preferences.Load(); _settingsNotice = _preferences.Error;
            }
            catch (ArgumentException)
            {
                settings = InputSettings.Load(null);
                _settingsNotice = "Preferences storage is not configured safely. Current defaults are usable; configure SF2_SAVE_ROOT and SF2_SAVE_NAMESPACE outside the checkout, then relaunch to save changes.";
            }
        }
        ConfigureInput(settings);
        if (GameText.StartupError is { } languageError) _settingsNotice = languageError + (_settingsNotice is null ? "" : "\n" + _settingsNotice);
    }

    private void ConfigureInput(InputSettings settings)
    {
        GameText.Initialize(settings.Language);
        _input = new GameInput(settings);
        SessionAudioBuses.Apply(settings);
        _input.HintFocus(GetWindow().HasFocus(), GetViewport().GetMousePosition());
        _input.HintsChanged += RefreshInputHints;
    }

    private void RefreshInputHints()
    {
        RefreshOpeningHints();
        _entry?.RefreshInputHints(); _slots?.RefreshInputHints();
        _systemMenu?.RefreshInputHints(); _settings?.RefreshInputHints();
        _windowRecovery?.RefreshInputHints(); _windowQuit?.RefreshInputHints();
        RefreshPersistentMenuHint();
        _battle?.RefreshInputHints();
    }

    private void RefreshPersistentMenuHint()
    {
        if (_menuButton is null || _input is null) return;
        bool padUnavailable = !_input.MenuPadAvailable;
        UI.StoryTheme.ConfigureEntryReading(_menuButton.Theme, LargeTextEnabled, tooltipIsBody: padUnavailable);
        _menuButton.AddThemeFontSizeOverride("font_size", LargeTextEnabled ? UI.StoryTheme.LargeBodySize : UI.StoryTheme.HintSize);
        _menuButton.TooltipText = _input.CompactHint(GameAction.Menu) +
            (padUnavailable ? "\n" + GameText.Get("system.no-pad") : "");
    }

    private bool BattleSettingsAvailable => _entry is null && _systemMenu is not null && _session is { } session &&
        SessionPresentationOwner.IsBattle(session.Current) && _battle?.IsVisibleInTree() == true;

    private bool CanOpenSettings => _input is not null && _settings is null && _slots is null && _nameEntry is null &&
        (_entry?.CanOpenSettings == true || _entry is null && (_exploration?.CanOpenHostMenu == true || BattleSettingsAvailable));

    private void ShowSettings()
    {
        if (!CanOpenSettings) return;
        _input!.DisarmMovement(); _input.DisarmWait();
        _settings = new SettingsView { Name = "SettingsView", Input = _input, Close = CloseSettings,
            Apply = ApplySettings, BattleContext = BattleSettingsAvailable, ReadOnly = _settingsOverride, Notice = _settingsOverride ? GameText.Get("ui.settings.readonly") + (GameText.StartupError is null ? "" : "\n" + GameText.StartupError) : _settingsNotice is null ? null : _settingsNotice + "\n" + GameText.Get("ui.settings.storage") };
        _hostUi.AddChild(_settings); CoverSystemMenu(); ApplyHostPause(); DisarmInput();
    }

    private void ShowBattleSpeed()
    {
        if (_input is null || _settings is not null || _entry is not null || _systemMenu is not null ||
            _slots is not null || _nameEntry is not null || _windowRecovery is not null || _windowQuit is not null ||
            _battle?.CanOpenBattleSpeed != true) return;
        _battleSettings = true;
        _settings = new SettingsView { Name = "SettingsView", Input = _input, Close = CloseSettings,
            Apply = ApplySettings, BattleOnly = true, ReadOnly = _settingsOverride,
            Notice = _settingsOverride ? GameText.Get("ui.settings.readonly") : _settingsNotice };
        _hostUi.AddChild(_settings); ApplyHostPause(); DisarmInput();
    }

    private string? ApplySettings(InputSettings candidate, bool reset)
    {
        if (_settingsOverride) return GameText.Get("ui.settings.readonly");
        if (_preferences is null && _preview is null) return _settingsNotice + "\n" + GameText.Get("ui.settings.storage");
        Dictionary<GameAction, ActionBinding> prepared;
        GameText.Candidate display;
        try { prepared = GameInput.Prepare(candidate); }
        catch (ArgumentException) { return GameText.Get("ui.settings.invalid"); }
        try { display = GameText.Prepare(candidate.Language); }
        catch (ArgumentException) { return GameText.Get("ui.settings.display"); }
        try
        {
            if (BattleSettingsAvailable) _battle!.PrepareGraphics(candidate);
            else _exploration?.PrepareGraphics(candidate.GraphicsMode);
        }
        catch (InvalidOperationException) { return GameText.Get("ui.settings.graphics-error"); }
        string? error = _preferences?.Write(candidate, reset);
        if (error is not null) return error + "\n" + GameText.Get("ui.settings.storage");
        _settingsRelease = _settingsActivation;
        bool resizeText = LargeTextEnabled != candidate.LargeText;
        _input!.Apply(candidate, prepared);
        if (resizeText) ReadingSizeChanged?.Invoke(candidate.LargeText);
        SessionAudioBuses.Apply(candidate);
        GameText.Publish(display); RefreshInputHints(); _settingsNotice = null;
        _exploration?.PublishGraphics();
        if (BattleSettingsAvailable) _battle!.RefreshSettingsProjection();
        _entry?.ConfigureHints(_input);
        RefreshSystemMenuLabels();
        return null;
    }

    private void CloseSettings()
    {
        if (_settings is not { } settings) return;
        _settings = null; _hostUi.RemoveChild(settings); settings.QueueFree();
        if (_battleSettings) { _battleSettings = false; _battle?.ReturnFromBattleSpeed(); }
        ReturnToSystemMenu();
        ApplyHostPause(); DisarmInput();
    }

}
