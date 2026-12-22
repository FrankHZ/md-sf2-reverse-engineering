using Godot;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.UI;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;

namespace Sf2.Remake.GodotAdapter.Entry;

public sealed partial class SessionEntryView : Control
{
    internal Action? NewGame, Cancel, Continue, Quit, Settings;
    internal Func<Task<bool>>? CheckContinueDefault { get; init; }
    internal bool CanOpenSettings => _page == -2 && !Reading && !_setup && !_activated && !CheckingSaves && Revealed;
    internal bool HasContinueDialogue => _assets?.Content.Dialogue.ContainsKey("225") == true;
    internal StartupSelection Selection { private get; init; } = null!;
    internal EntryPresentationAssets? Prepared { private get; set; }
    internal CampaignIdentity? Campaign { get; init; }
    internal bool Replacement { get; init; }
    private EntryPresentationAssets? _assets;
    private EntryBackdrop _backdrop = null!;
    private StoryDialoguePanel _dialogue = null!;
    private Button _start = null!;
    private Button _read = null!;
    private Label _hint = null!;
    private ScrollContainer _actionScroll = null!;
    private VBoxContainer _actions = null!;
    private readonly List<Button> _buttons = [];
    private readonly MenuInteraction _interaction = new();
    private GameInput? _input;
    private int _page = -1, _selection;
    private int _continueText;
    private Task<bool>? _continueDefault;
    private Action? _farewellAcknowledged;
    private double _revealed;
    private bool _latched, _activated, _failed, _setup;
    private string? _assetError;
    private DisplayResult? _entryDisplay;
    private SessionFailure? _failure;
    private bool _canRetry;
    private bool Revealed => _dialogue.Body.VisibleCharacters < 0 || _dialogue.Body.VisibleCharacters >= _dialogue.Body.GetTotalCharacterCount();
    private bool Reading => _page >= 0 || _continueText != 0;
    internal bool CanSkipGreeting => _page >= 0 && _continueText == 0;
    private bool CheckingSaves => _continueDefault is not null;
    private string Stage => _page == -1 ? "title" : _continueText != 0 ? "continue-dialogue" :
        _page >= 0 ? "dialogue" : CheckingSaves ? "checking-saves" : "menu";

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); Theme = StoryTheme.CreateEntry(journey: true);
        _backdrop = new EntryBackdrop { Name = "EntryBackdrop" }; AddChild(_backdrop);
        _backdrop.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _dialogue = new StoryDialoguePanel { Name = "EntryDialogue", LayoutRegion = EntryLayout.Greeting, TopAligned = true }; AddChild(_dialogue);
        _start = new Button { Name = "Start", Text = GameText.Get("entry.press-start"), Position = new(640, 900), Size = new(640, 72), FocusMode = FocusModeEnum.None };
        _start.Pressed += Advance; AddChild(_start); StoryTheme.Select(_start, true);
        _actionScroll = new ScrollContainer { Name = "EntryActions", Position = new(EntryLayout.Window.Position.X, EntryLayout.Greeting.Position.Y + 224), Size = new(EntryLayout.Window.Size.X, 360),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        AddChild(_actionScroll);
        _actions = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _actions.AddThemeConstantOverride("separation", 16); _actionScroll.AddChild(_actions);
        _read = new Button { Name = "ReadDialogue", Text = GameText.Get("entry.continue"), CustomMinimumSize = new(0, 76),
            FocusMode = FocusModeEnum.None, Visible = false };
        _read.Pressed += () => { if (Reading) Advance(); else ReadMenu(); }; _actions.AddChild(_read);
        StoryTheme.EntryChoice(_read); StoryTheme.Select(_read, true);
        _hint = new Label { Name = "EntryHint", Position = new(1216, 900), Size = new(640, 160),
            HorizontalAlignment = HorizontalAlignment.Center, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AddChild(_hint);
        string[] names = Replacement ? ["NewGame", "Settings"] : ["NewGame", "Continue", "Quit", "Settings"];
        string[] keys = Replacement ? ["entry.new", "ui.settings.entry"] : ["entry.new", "entry.continue", "entry.quit", "ui.settings.entry"];
        _interaction.Suspend();
        for (int index = 0; index < names.Length; index++)
        {
            int selected = index;
            var button = new Button { Name = names[index], Text = GameText.Get(keys[index]),
                AutowrapMode = TextServer.AutowrapMode.WordSmart, CustomMinimumSize = new(0, 76), FocusMode = FocusModeEnum.None, Visible = false };
            button.Pressed += () => Activate(selected);
            _actions.AddChild(button); StoryTheme.EntryChoice(button); _buttons.Add(button);
        }
        RefreshHint();
        string operation = "load title/Witch presentation (SF2_PRIVATE_ENTRY_CONTENT)";
        try
        {
            _assets = Prepared ?? new EntryPresentationAssets(Selection);
            Prepared = null;
            operation = "attach entry audio";
            _assets.AttachAudio(this);
            // Host pause owns audio explicitly; disabling entry gestures must not pause BGM.
            GetNode<AudioStreamPlayer>("SessionMusic").ProcessMode = ProcessModeEnum.Always;
            string cue = Replacement ? "MUSIC_WITCH" : "MUSIC_TITLE";
            operation = $"start entry music ({cue})";
            _assets.Audio!.Play(cue);
            _backdrop.Assets = _assets;
        }
        catch (Exception error) when (error is System.IO.IOException or UnauthorizedAccessException or ArgumentException or
            System.Text.Json.JsonException or InvalidOperationException or KeyNotFoundException or FormatException)
        {
            _assets?.Dispose(); _assets = null;
            _assetError = "entry-content-unavailable";
            GD.PushWarning($"{_assetError}: {operation}: {error.GetType().Name}: {error.Message}");
        }
        if (_assetError is not null) { ShowMenu(); _buttons[0].Disabled = true; }
        else if (Replacement) ShowMenu(startMusic: false);
    }

    internal void ConfigureHints(GameInput input)
    {
        _input = input; RefreshInputHints();
    }
    internal void RefreshInputHints()
    {
        if (_input is not { } input) return; _backdrop.ReducedFlash = input.Settings.ReducedFlash; _backdrop.Preferences = input.Settings;
        for (int i = 0; i < _buttons.Count - 1; i++)
            _buttons[i].Text = GameText.Get(i == 0 ? "entry.new" : i == 1 ? "entry.continue" : "entry.quit");
        if (_buttons.Count > 0) _buttons[^1].Text = GameText.Get("ui.settings.entry");
        _start.Text = GameText.Get("entry.start", input.CompactHint(GameAction.Confirm));
        _start.TooltipText = input.CompactHint(GameAction.Confirm) + " / " + input.CompactHint(GameAction.Equipment);
        foreach (var button in _buttons)
            button.TooltipText = GameText.Get("entry.choose-tooltip", input.CompactHint(GameAction.Confirm), input.CompactHint(GameAction.Cancel));
        if (_page == -2 && !Reading)
        {
            _entryDisplay = Replacement || _assetError is not null || _failure is not null ? null : _assets?.Dialogue(221);
            string text = _failure is not null ? FailureText() : _assetError is not null ? GameText.Get("entry.assets") :
                Replacement ? GameText.Get("entry.replacement") : _entryDisplay?.Text ?? GameText.Get("entry.unavailable");
            if (_dialogue.Body.Text != text) { _dialogue.ResetReading(); _dialogue.Body.Text = text; }
            if (Revealed) _dialogue.Body.VisibleCharacters = -1;
        }
        RefreshHint();
    }
    internal void Setup(bool active)
    {
        _continueText = 0;
        _interaction.Suspend();
        _activated = active; _setup = active;
        foreach (var button in _buttons) button.Visible = !active;
        _dialogue.Visible = !active; _hint.Visible = !active;
    }
    internal void ReturnFromSetup() { _activated = _setup = false; ShowMenu(restoreSelection: true); }
    internal void ShowContinueFarewell(string leader, Action acknowledged)
    {
        _activated = _setup = false;
        _interaction.Suspend();
        _farewellAcknowledged = acknowledged;
        _continueText = 226;
        EntryMessage(_continueText, leader);
        Latch();
    }
    internal void PauseAudio(bool paused) => _assets?.Audio?.SetPaused(paused);
    public override void _ExitTree()
    {
        _backdrop.Assets = null; _assets?.Dispose(); _assets = null;
    }
    public override void _Process(double delta)
    {
        _interaction.ReleaseIfNeutral();
        if (_input?.GameplayHeld == false) _latched = false;
        if (!IsVisibleInTree()) return;
        if (_continueDefault is { IsCompleted: true } check)
        {
            _continueDefault = null;
            if (check.IsFaulted) GD.PushWarning("entry-save-default: " + check.Exception!.GetBaseException().GetType().Name);
            if (_page == -2 && !_failed) Select(check.IsCompletedSuccessfully && check.Result ? 1 : 0);
        }
        if (!Revealed)
        {
            _revealed = Math.Min(_dialogue.Body.GetTotalCharacterCount(), _revealed + delta * (_input?.Settings.CharactersPerSecond ?? 40));
            _dialogue.Body.VisibleCharacters = (int)_revealed;
        }
        _backdrop.Speaking = !Revealed;
        RefreshHint();
    }
    internal void SuspendPointer() => _interaction.Suspend();
    private void Hover(Vector2 position)
    {
        int hit = MenuInteraction.HitButton(_buttons, position, _ => _actionScroll, button => !button.Disabled);
        if (hit >= 0 && hit != _selection) Select(hit);
    }
    internal bool HandlePointerCancel(InputEvent input) => _interaction.RouteButtonOverlay(
        input,
        focused: GetWindow().HasFocus(),
        canHover: _page == -2 && _input?.KeyboardMouseHints == true,
        backBounds: GetGlobalRect(),
        boundary: (_page, _setup, _activated),
        onHover: Hover,
        onBack: () => Handle(GameAction.Cancel));
    internal bool Handle(GameAction action, bool direct = false)
    {
        _interaction.ResetForAction();
        if (direct && _input?.GameplayHeld == false) _latched = false;
        if (_latched || _activated) return false;
        if (_page == -1)
        {
            if (action is not (GameAction.Confirm or GameAction.Equipment) || _assets is null) return false;
            Advance();
        }
        else if (Reading)
        {
            if (action == GameAction.Equipment && _continueText == 0) { Latch(); ShowMenu(); }
            else if (action == GameAction.Confirm) Advance();
            else if (action == GameAction.Cancel && _continueText == 225) { Latch(); ShowMenu(restoreSelection: true); }
            else if (action == GameAction.Cancel && _continueText == 0) { Latch(); ShowTitle(); }
            else return false;
        }
        else if (CheckingSaves && action != GameAction.Cancel) return false;
        else if (action is GameAction.Up or GameAction.Down)
            Select(MenuInteraction.StepIndex(_selection, _buttons.Count, action == GameAction.Up ? -1 : 1));
        else if (action == GameAction.Cancel)
        {
            if (!Replacement && (_failed || _assetError is not null)) return false;
            Latch(); if (Replacement) Cancel?.Invoke(); else ShowTitle();
        }
        else if (action == GameAction.Confirm)
        {
            if (!Revealed) { _dialogue.Body.VisibleCharacters = -1; Latch(); }
            else return Activate(_selection);
        }
        else return false;
        return true;
    }
    private void Latch() => _latched = _input?.GameplayHeld == true;
    private void Advance()
    {
        if (_latched || _activated || _assets is null) return;
        Latch();
        if (_page == -1)
        {
            _page = 0; _start.Hide(); _backdrop.Witch = true; _backdrop.Arrival = true;
            _assets.Audio!.Play("MUSIC_WITCH"); EntryMessage(216); return;
        }
        if (!Revealed) { _dialogue.Body.VisibleCharacters = -1; return; }
        if (_dialogue.ReadMore()) return;
        if (_continueText == 225) { Continue?.Invoke(); return; }
        if (_continueText == 226) { _continueText = 224; EntryMessage(_continueText); return; }
        if (_continueText == 224) { _activated = true; _farewellAcknowledged?.Invoke(); return; }
        if (++_page >= 5) { ShowMenu(); return; }
        _backdrop.Arrival = false; EntryMessage(216 + _page);
    }
    private void ShowMenu(bool startMusic = true, bool restoreSelection = false)
    {
        _interaction.Suspend();
        _failure = null; _canRetry = false;
        _continueText = 0;
        _page = -2; _start.Hide(); _backdrop.Witch = true; _backdrop.Arrival = false;
        if (!restoreSelection && !Replacement && !_failed && _assetError is null)
            _continueDefault ??= CheckContinueDefault?.Invoke();
        if (startMusic && _assets is not null) _assets.Audio!.Play("MUSIC_WITCH");
        if (_assetError is not null) Message(GameText.Get("entry.assets"));
        else if (Replacement) Message(GameText.Get("entry.replacement"));
        else EntryMessage(221);
        Select(restoreSelection ? _selection : Replacement ? 1 : 0);
    }
    private void ShowTitle()
    {
        if (_failed || _assetError is not null) return;
        _page = -1; _backdrop.Witch = false; _dialogue.Hide(); _start.Show();
        foreach (var button in _buttons) button.Hide();
        _assets!.Audio!.Play("MUSIC_TITLE");
    }
    private void Message(string text)
    {
        _entryDisplay = null;
        _revealed = 0; _dialogue.ResetReading(); _dialogue.Body.Text = text;
        _dialogue.Body.VisibleCharacters = _input?.Settings.TextMode == "adjustable" ? 0 : -1;
        _dialogue.Present(true, false, false, new()); RefreshHint();
    }
    private void EntryMessage(int id, string? leader = null)
    {
        var display = _assets!.Dialogue(id, leader);
        Message(display.Text); _entryDisplay = display; RefreshHint();
    }
    private void RefreshHint()
    {
        if (_setup) { _hint.Hide(); _read.Hide(); return; }
        _read.Visible = Reading || _page == -2 && _dialogue.MoreBelow;
        foreach (var button in _buttons) button.Visible = _page == -2 && !_read.Visible && !CheckingSaves;
        _actionScroll.Visible = _page != -1;
        _read.Text = !Revealed ? GameText.Get("entry.reveal") : _dialogue.MoreBelow ? GameText.Get("entry.more") : GameText.Get("entry.continue");
        string info = _page == -2 && !Reading && CheckingSaves ? GameText.Get("entry.loading") :
            _page == -2 && !_read.Visible && _selection == 0 && !_buttons[0].Disabled ? GameText.Get("entry.strategy") : "";
        if (Campaign is not null && _page == -2 && !_read.Visible && !CheckingSaves)
            info = (info + "\n" + GameText.CurrentCampaign(Campaign)).TrimStart();
        if (_input?.Settings.ShowDebugDiagnostics == true)
        {
            if (GameText.Language != "en" && _entryDisplay?.Reason is { } reason)
                info = (info + "\n" + GameText.Get("localization.fallback", reason)).TrimStart();
            string fallback = GameText.Fallback("entry.", includeKey: true);
            if (fallback.Length > 0) info = (info + "\n" + fallback).TrimStart();
        }
        _hint.Text = info;
        _hint.Visible = _page != -1 && _hint.Text.Length > 0;
        _hint.Size = new(EntryLayout.Window.Size.X, 0);
        float hintHeight = _hint.Visible ? _hint.GetMinimumSize().Y : 0;
        float actionsTop = _dialogue.Visible && _dialogue.Size.Y > 0
            ? _dialogue.Position.Y + _dialogue.Size.Y + 24f
            : EntryLayout.Greeting.Position.Y;
        float maxActionsHeight = MathF.Max(76f, EntryLayout.Window.End.Y - (_hint.Visible ? hintHeight + 24f : 0f) - actionsTop);
        float contentHeight = _actions.GetCombinedMinimumSize().Y;
        float actionsHeight = contentHeight > 0 ? MathF.Min(contentHeight, maxActionsHeight) : maxActionsHeight;
        _actionScroll.Position = new(EntryLayout.Window.Position.X, actionsTop);
        _actionScroll.Size = new(EntryLayout.Window.Size.X, MathF.Max(76f, actionsHeight));
        _hint.Position = new(EntryLayout.Window.Position.X,
            MathF.Min(EntryLayout.Window.End.Y - hintHeight, _actionScroll.Position.Y + _actionScroll.Size.Y + 28f));
    }

    internal ActionHintSpec ReadActionHintSpec()
    {
        if (!IsVisibleInTree() || _input is null || _setup || _page == -1 || CheckingSaves)
            return new(false, []);
        List<ActionHintItem> items = [];
        if (!Revealed)
            items.Add(new(_input.ConfirmBadge(), GameText.Get("actionbar.reveal")));
        else if (_dialogue.MoreBelow)
            items.Add(new(_input.ConfirmBadge(), GameText.Get("actionbar.more")));
        else if (_continueText != 0)
            items.Add(new(_input.ConfirmBadge(), GameText.Get("actionbar.continue")));
        else if (_page >= 0)
        {
            items.Add(new(_input.ConfirmBadge(), GameText.Get("actionbar.continue")));
            items.Add(new(_input.ActionBadge(GameAction.Equipment), GameText.Get("actionbar.read-menu")));
        }
        else
        {
            items.Add(new(_input.VerticalMoveBadge(), GameText.Get("actionbar.select")));
            items.Add(new(_input.ConfirmBadge(), GameText.Get("actionbar.confirm")));
        }
        bool canBack = _continueText is 0 or 225 && (Replacement || (!_failed && _assetError is null));
        ActionBarButtonSpec? back = canBack
            ? new ActionBarButtonSpec(_input.CancelBadge(), GameText.Get("actionbar.back"),
                Visible: true, Enabled: true, OnPressed: () => Handle(GameAction.Cancel))
            : null;
        return new(items.Count > 0 || back is not null, items, SecondaryAction: back);
    }
    private void Select(int index)
    {
        _selection = index;
        for (int i = 0; i < _buttons.Count; i++) StoryTheme.Select(_buttons[i], i == index);
        Callable.From(() => { if (IsInstanceValid(_buttons[index]) && _buttons[index].IsVisibleInTree())
            _actionScroll.EnsureControlVisible(_buttons[index]); }).CallDeferred();
    }
    private bool Activate(int index)
    {
        if (_page != -2 || Reading || CheckingSaves || _activated || _latched) return false;
        if (index != _buttons.Count - 1 && ReadMenu()) return true;
        if (_buttons[index].Disabled) return false;
        Select(index); Latch();
        if (index == _buttons.Count - 1) { Settings?.Invoke(); return true; }
        if (index == 0) { _activated = true; NewGame?.Invoke(); }
        else if (index == 1)
        {
            if (!HasContinueDialogue) Continue?.Invoke();
            else { _continueText = 225; _interaction.Suspend(); EntryMessage(_continueText); }
        }
        else Quit?.Invoke();
        return true;
    }
    private bool ReadMenu()
    {
        if (_latched || _activated) return false;
        if (!Revealed) { _dialogue.Body.VisibleCharacters = -1; Latch(); return true; }
        if (_dialogue.ReadMore()) { Latch(); return true; }
        return false;
    }
    internal void Fail(SessionFailure failure, bool canRetry)
    {
        _activated = false; _failed = true; ShowMenu(); _buttons[0].Disabled = !canRetry || _assets is null;
        _failure = failure; _canRetry = canRetry;
        Message(FailureText());
    }
    private string FailureText() => GameText.Get("entry.fail", _failure!.Code, _failure.Field, _canRetry
            ? GameText.Get("entry.retry-help")
            : GameText.Get("entry.launch-help"));
    public string ReadEntryObservationJson() => System.Text.Json.JsonSerializer.Serialize(new
    {
        title = _page == -1, stage = Stage, replacement = Replacement,
        selectedAction = _page == -2 && _buttons[_selection].IsVisibleInTree() ? _buttons[_selection].Name.ToString() : null,
        continueText = _continueText == 0 ? (int?)null : _continueText,
        failure = _failure, canRetry = _canRetry,
        titleSelection = _selection, page = _page, message = _dialogue.Body.Text, visibleCharacters = _dialogue.Body.VisibleCharacters,
        totalCharacters = _dialogue.Body.GetTotalCharacterCount(), latched = _latched, activated = _activated, assetError = _assetError,
        artFrame = _backdrop.Frame, artRect = new { x = _backdrop.Art.Position.X, y = _backdrop.Art.Position.Y, width = _backdrop.Art.Size.X, height = _backdrop.Art.Size.Y },
        numeralOffset = _backdrop.NumeralOffset, numeralOpacity = _backdrop.NumeralOpacity,
        graphicsMode = _input?.Settings.GraphicsMode, variant = _backdrop.Variant,
        drawnTextures = _backdrop.DrawnTextures?.Select(pair => new { name = pair.Key,
            texture = pair.Value.GetInstanceId().ToString(), width = pair.Value.GetWidth(), height = pair.Value.GetHeight() }),
        textureCount = _assets?.Textures.Count ?? 0, sourceWidth = 256, sourceHeight = 224, integerScale = 4,
        textureIds = _assets?.Textures.Values.Select(texture => texture.GetInstanceId().ToString()).ToArray(),
        layers = _page == -1 ? new[] { "numeral", "title", "start" } : new[] { "witch", "menu", "dialogue" },
        buttons = _buttons.Select(button => new { name = button.Name.ToString(), visible = button.IsVisibleInTree(), disabled = button.Disabled,
            x = button.Position.X, y = button.Position.Y, width = button.Size.X, height = button.Size.Y }),
        displayLocale = _entryDisplay?.EffectiveLocale, displayFallback = _entryDisplay?.Reason,
        audio = _assets?.Audio?.ObservePlayback(), dialogue = _dialogue.Observe(),
    });
}
