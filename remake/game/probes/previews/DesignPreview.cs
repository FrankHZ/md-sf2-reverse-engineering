using System.Text.Json;
using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Previews;

public partial class DesignPreview : Control
{
    private enum Tab { Witch, Dialogue, Church, Battle, Members, Shop, Field, Inspect, Results, System }
    private enum Sample { Default, DialogueChoice, Preparation, Caravan }
    private enum Outcome { Victory, Defeat, Retreat }
    private readonly record struct CanvasPreset(string Id, Vector2I TargetClient, Vector2I InternalSize, string ZhLabel, string EnLabel);

    private const float ToolbarHeight = 72;
    private static readonly Rect2 StageBounds = new(0, ToolbarHeight, 1920, 1080 - ToolbarHeight);
    private static readonly CanvasPreset[] Presets =
    [
        new("1600x900", new(1600, 900), new(1920, 1080), "1600×900 适配 (1080p)", "1600×900 fit (1080p)"),
        new("1920x1080", new(1920, 1080), new(1920, 1080), "1920×1080", "1920×1080"),
        new("2560x1440", new(2560, 1440), new(2560, 1440), "2560×1440", "2560×1440"),
        new("3560x2089", new(3560, 2089), new(3560, 2089), "3560×2089 近4K", "3560×2089 near-4K"),
    ];

    private readonly SubViewport _game = new()
    {
        Name = "ProductionViewport",
        Size = new(1920, 1080),
        RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
    };
    private readonly Button[] _tabs = new Button[10];
    private TextureRect _picture = null!;
    private OptionButton _outcomes = null!, _canvasSize = null!;
    private Button _sampleSwitch = null!, _motion = null!, _language = null!;
    private GameRoot? _host;
    private PreviewEntry? _entry;
    private ulong _entryDeadline;
    private InputSettings _settings = new() { FormatVersion = 1, Language = "zh-CN" };
    private string _save = "";
    private string? _caravanStartPath;
    private string _caravanMode = "unused";
    private Tab _tab;
    private Sample _sample;
    private Outcome _outcome;
    private bool _menuOpen;
    private string _presentedLanguage = "";
    private bool _presentedMotion;
    private Vector2I _targetClient = new(1920, 1080);
    private Vector2I _internalSize = new(1920, 1080);
    private float _displayScale = (1080 - ToolbarHeight) / 1080f;
    private Rect2 _pictureBounds = new(64, ToolbarHeight, 1792, 1008);
    private Transform2D _inputTransform = Transform2D.Identity;
    private static PackedScene Main => GD.Load<PackedScene>("res://Main.tscn");
    private string T(string zh, string en) => _settings.Language == "en" ? en : zh;

    public override void _Ready()
    {
        GetWindow().Title = "SF2 · Production UI preview";
        var args = OS.GetCmdlineUserArgs();
        if (ArgValue(args, "--lang") is { } lang && lang is "en" or "zh-CN")
            _settings.Language = lang;
        _caravanStartPath = ArgValue(args, "--caravan-start");
        GameText.Initialize(_settings.Language);
        _save = NewSavePath();
        AddChild(_game);
        _picture = Place(this, new TextureRect
        {
            Name = "ProductionPicture",
            Texture = _game.GetTexture(),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            MouseFilter = MouseFilterEnum.Ignore,
        }, _pictureBounds);
        BuildToolbar();
        if (ArgValue(args, "--canvas") is { } canvasArg && TryParseDimensions(canvasArg, out var requested))
            ApplyCanvas(requested);
        else
            ApplyCanvas(new(1920, 1080));

        _outcome = args.Contains("--retreat") ? Outcome.Retreat :
            args.Contains("--defeat") ? Outcome.Defeat : Outcome.Victory;
        var tab = args.Contains("--battle") ? Tab.Battle : args.Contains("--inspect") ? Tab.Inspect :
            args.Any(arg => arg is "--field" or "--caravan") ? Tab.Field :
            args.Any(arg => arg is "--members" or "--prepare") ? Tab.Members :
            args.Contains("--shop") ? Tab.Shop : args.Contains("--church") ? Tab.Church :
            args.Any(arg => arg is "--dialogue" or "--dialogue-choice") ? Tab.Dialogue : args.Contains("--system") ? Tab.System :
            args.Any(arg => arg is "--results" or "--defeat" or "--retreat") ? Tab.Results : Tab.Witch;
        var sample = tab switch
        {
            Tab.Dialogue when args.Contains("--dialogue-choice") => Sample.DialogueChoice,
            Tab.Members when args.Contains("--prepare") => Sample.Preparation,
            Tab.Field when args.Contains("--caravan") => Sample.Caravan,
            _ => Sample.Default,
        };
        SelectTab(tab, sample);
    }

    private static string? ArgValue(string[] args, string flag)
    {
        int index = Array.IndexOf(args, flag);
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
    }

    private static bool TryParseDimensions(string value, out Vector2I size)
    {
        size = default;
        string[] parts = value.Split('x', 'X');
        if (parts.Length != 2 || !int.TryParse(parts[0], out int w) || !int.TryParse(parts[1], out int h))
            return false;
        if (w < 1600 || h < 900 || w > 7680 || h > 4320) return false;
        size = new(w, h);
        return true;
    }

    private static Vector2I ProductionInternalSize(Vector2I client) =>
        client.X < 1920 || client.Y < 1080 ? new(1920, 1080) : client;

    private void ApplyCanvas(Vector2I targetClient)
    {
        _targetClient = targetClient;
        _internalSize = ProductionInternalSize(targetClient);
        _displayScale = Mathf.Min(StageBounds.Size.X / _internalSize.X, StageBounds.Size.Y / _internalSize.Y);
        var fitSize = new Vector2(_internalSize.X * _displayScale, _internalSize.Y * _displayScale);
        _pictureBounds = new(StageBounds.Position + (StageBounds.Size - fitSize) / 2f, fitSize);
        _inputTransform = new Transform2D(
            new(_displayScale, 0), new(0, _displayScale), _pictureBounds.Position).AffineInverse();
        _game.Size = _internalSize;
        if (_picture is not null)
        {
            _picture.Position = _pictureBounds.Position;
            _picture.Size = _pictureBounds.Size;
        }
        PaintCanvasSelector();
    }

    public void SetPreviewCanvas(int width, int height)
    {
        if (width < 1600 || height < 900 || width > 7680 || height > 4320) return;
        ApplyCanvas(new(width, height));
    }

    public void SelectPreviewSample(string tabName, string sampleName = "default")
    {
        if (!Enum.TryParse<Tab>(tabName, ignoreCase: true, out var tab)) return;
        Sample sample = sampleName.ToLowerInvariant() switch
        {
            "dialogue-choice" or "dialoguechoice" => Sample.DialogueChoice,
            "prepare" or "preparation" => Sample.Preparation,
            "caravan" => Sample.Caravan,
            _ => Sample.Default,
        };
        SelectTab(tab, sample);
    }

    public string ReadPreviewObservationJson()
    {
        var viewport = _game.GetVisibleRect();
        var menuArea = PresentationCanvas.MenuArea(viewport);
        var menuButton = PresentationCanvas.MenuButtonRect(viewport);
        var menuReservation = PresentationCanvas.MenuReservation(viewport);
        var window = GetWindow();
        static object Box(Rect2 r) => new { x = r.Position.X, y = r.Position.Y, width = r.Size.X, height = r.Size.Y };
        return JsonSerializer.Serialize(new
        {
            embeddedPreview = true,
            tab = _tab.ToString(),
            sample = _sample.ToString(),
            language = _settings.Language,
            reducedFlash = _settings.ReducedFlash,
            caravanMode = _caravanMode,
            targetClient = new { width = _targetClient.X, height = _targetClient.Y },
            hostClient = new { width = window.Size.X, height = window.Size.Y },
            windowPosition = new { x = window.Position.X, y = window.Position.Y },
            windowDpi = DisplayServer.ScreenGetDpi(window.CurrentScreen),
            internalViewport = Box(viewport),
            pictureBounds = Box(_pictureBounds),
            displayScale = _displayScale,
            menuArea = Box(menuArea),
            menuButton = Box(menuButton),
            menuReservation = Box(menuReservation),
        });
    }

    public string CapturePreviewStill(string absolutePath)
    {
        if (string.IsNullOrWhiteSpace(absolutePath) || !Path.IsPathFullyQualified(absolutePath))
            return "error:requires-absolute-path";
        string? directory = Path.GetDirectoryName(absolutePath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        var image = _game.GetTexture()?.GetImage();
        if (image is null || image.IsEmpty()) return "error:empty-image";
        var error = image.SavePng(absolutePath);
        return error == Error.Ok ? "ok" : $"error:{error}";
    }

    private void BuildToolbar()
    {
        var toolbar = Place(this, new Panel
        {
            Name = "PreviewToolbar",
            Theme = StoryTheme.CreateEntry(groupedRows: true),
            MouseFilter = MouseFilterEnum.Ignore,
        }, new(0, 0, 1920, ToolbarHeight));
        var tabs = Place(toolbar, new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore }, new(12, 12, 1096, 48));
        tabs.AddThemeConstantOverride("separation", 4);
        for (int i = 0; i < _tabs.Length; i++)
        {
            var tab = (Tab)i;
            _tabs[i] = new Button
            {
                Name = tab.ToString(),
                FocusMode = FocusModeEnum.None,
                SizeFlagsHorizontal = SizeFlags.ExpandFill,
            };
            _tabs[i].AddThemeFontSizeOverride("font_size", 20);
            _tabs[i].Pressed += () => SelectTab(tab);
            tabs.AddChild(_tabs[i]);
        }
        Rect2 sampleSlot = new(1118, 12, 200, 48);
        _outcomes = Place(toolbar, new OptionButton { Name = "Outcome", FocusMode = FocusModeEnum.None }, sampleSlot);
        _outcomes.AddThemeFontSizeOverride("font_size", 20);
        _outcomes.ItemSelected += index => { _outcome = (Outcome)index; SelectTab(Tab.Results); };
        _sampleSwitch = Place(toolbar, new Button { Name = "SampleSwitch", FocusMode = FocusModeEnum.None }, sampleSlot);
        _sampleSwitch.AddThemeFontSizeOverride("font_size", 20);
        _sampleSwitch.Pressed += SwitchSample;

        _canvasSize = Place(toolbar, new OptionButton { Name = "CanvasSize", FocusMode = FocusModeEnum.None }, new(1328, 12, 236, 48));
        _canvasSize.AddThemeFontSizeOverride("font_size", 18);
        _canvasSize.ItemSelected += index =>
        {
            if (index >= 0 && index < Presets.Length) ApplyCanvas(Presets[index].TargetClient);
        };

        _motion = Place(toolbar, new Button { Name = "Motion", FocusMode = FocusModeEnum.None }, new(1574, 12, 154, 48));
        _language = Place(toolbar, new Button { Name = "Language", FocusMode = FocusModeEnum.None }, new(1738, 12, 170, 48));
        _motion.AddThemeFontSizeOverride("font_size", 20);
        _language.AddThemeFontSizeOverride("font_size", 20);
        _motion.Pressed += () => _host?.SetPreviewAppearance(_settings.Language, !_settings.ReducedFlash);
        _language.Pressed += ToggleLanguage;
    }

    private void PaintCanvasSelector()
    {
        if (_canvasSize is null) return;
        _canvasSize.Clear();
        int selected = -1;
        for (int i = 0; i < Presets.Length; i++)
        {
            _canvasSize.AddItem(T(Presets[i].ZhLabel, Presets[i].EnLabel));
            if (Presets[i].TargetClient == _targetClient) selected = i;
        }
        if (selected < 0)
        {
            string label = _internalSize == _targetClient
                ? $"{_targetClient.X}×{_targetClient.Y}"
                : $"{_targetClient.X}×{_targetClient.Y} ({_internalSize.X}×{_internalSize.Y})";
            _canvasSize.AddItem(label);
            selected = Presets.Length;
        }
        _canvasSize.Select(selected);
        _canvasSize.TooltipText = T(
            $"嵌入预览内部画布：{_internalSize.X}×{_internalSize.Y}（目标客户区 {_targetClient.X}×{_targetClient.Y}）。原生高 DPI 与鼠标命中需在 Main 窗口核对。",
            $"Embedded internal canvas: {_internalSize.X}x{_internalSize.Y} (target client {_targetClient.X}x{_targetClient.Y}). Native DPI and OS mouse picking belong to Main.");
    }

    private void ToggleLanguage() =>
        _host?.SetPreviewAppearance(T("en", "zh-CN"), _settings.ReducedFlash);

    private void SwitchSample()
    {
        var sample = (_tab, _sample) switch
        {
            (Tab.Dialogue, Sample.Default) => Sample.DialogueChoice,
            (Tab.Members, Sample.Default) => Sample.Preparation,
            (Tab.Field, Sample.Default) => Sample.Caravan,
            _ => Sample.Default,
        };
        SelectTab(_tab, sample);
    }

    private void PaintToolbar()
    {
        _presentedLanguage = _settings.Language;
        _presentedMotion = _settings.ReducedFlash;
        _menuOpen = _host?.PreviewSystemOpen == true;
        string[] names = [T("女巫", "Witch"), T("对白", "Dialogue"), T("教堂", "Church"), T("战斗", "Battle"),
            T("队员", "Members"), T("商店", "Shop"), T("探索", "Field"), T("检视", "Inspect"),
            T("战果", "Results"), T("系统", "System")];
        for (int i = 0; i < _tabs.Length; i++)
        {
            _tabs[i].Text = $"F{i + 1} {names[i]}";
            StoryTheme.Select(_tabs[i], i == (int)(_menuOpen ? Tab.System : _tab));
        }
        _outcomes.Clear();
        _outcomes.AddItem(T("胜利", "Victory"));
        _outcomes.AddItem(T("败北", "Defeat"));
        _outcomes.AddItem(T("撤退", "Retreat"));
        _outcomes.Select((int)_outcome);
        _outcomes.Visible = _tab == Tab.Results && !_menuOpen;
        _sampleSwitch.Visible = _tab is (Tab.Dialogue or Tab.Members or Tab.Field) && !_menuOpen;
        _sampleSwitch.Text = (_tab, _sample) switch
        {
            (Tab.Dialogue, Sample.DialogueChoice) => T("切换至阅读", "Show Reading"),
            (Tab.Dialogue, _) => T("切换至是／否", "Show Yes / No"),
            (Tab.Members, Sample.Preparation) => T("切换至补给", "Show Supplies"),
            (Tab.Members, _) => T("切换至整备", "Show Preparation"),
            (Tab.Field, Sample.Caravan) => T("切换至探索", "Show Field"),
            (Tab.Field, _) => T("切换至马车", "Show Caravan"),
            _ => "",
        };
        PaintCanvasSelector();
        _motion.Text = _settings.ReducedFlash ? T("动效：减弱", "Motion: low") : T("动效：开", "Motion: on");
        _language.Text = T("English / L", "中文 / L");
    }

    private static TControl Place<TControl>(Control parent, TControl node, Rect2 rect) where TControl : Control
    {
        node.Position = rect.Position;
        node.Size = rect.Size;
        parent.AddChild(node);
        return node;
    }

    private static bool FieldTab(Tab tab) => tab is Tab.Members or Tab.Shop or Tab.Field;

    private static string NewSavePath() =>
        ProjectSettings.GlobalizePath($"user://design-preview/{Guid.NewGuid():N}/slot.json");

    private void SelectTab(Tab tab, Sample? sample = null)
    {
        if (_host?.PreviewLoading == true) return;
        if (tab == Tab.System && _host is { PreviewHasSession: true } existing)
        {
            if (existing.OpenPreviewSystemMenu()) PaintToolbar();
            return;
        }
        var nextSample = sample ?? (tab == _tab ? _sample : Sample.Default);
        bool reuse = tab != _tab && FieldTab(_tab) && FieldTab(tab) && _host?.PreviewFieldAvailable == true &&
            _sample == Sample.Default && nextSample == Sample.Default;
        _tab = tab;
        _sample = nextSample;
        if (!reuse)
        {
            if (_host is not null)
            {
                _settings = _host.PreviewSettings?.Draft() ?? _settings;
                _game.RemoveChild(_host);
                _host.QueueFree();
            }
            IScenarioSource? source = Source(tab, _sample, _outcome);
            string? legacySeed = null, caravanError = null;
            if (_sample == Sample.Caravan)
            {
                (source, _caravanMode, legacySeed, caravanError) = GameRoot.ResolveCaravanPreview(_caravanStartPath);
            }
            else
            {
                _caravanMode = "unused";
            }

            var host = Main.Instantiate<GameRoot>();
            host.ConfigurePreview(source, _settings,
                _sample == Sample.Caravan ? NewSavePath() : _save,
                () => Callable.From(() => SelectTab(Tab.Witch)).CallDeferred());
            _host = host;
            _game.AddChild(host);
            if (_sample == Sample.Caravan && source is null)
                host.LoadCaravanPreview(legacySeed, caravanError);
        }
        _entry = tab switch
        {
            Tab.Members => PreviewEntry.Party, Tab.Shop => PreviewEntry.Shop,
            Tab.Field when _sample == Sample.Default => PreviewEntry.FieldMenu,
            Tab.Inspect => PreviewEntry.Inspection, Tab.Results => PreviewEntry.Outcome, Tab.System => PreviewEntry.System,
            _ => null,
        };
        _entryDeadline = Time.GetTicksMsec() + 6000;
        PaintToolbar();
    }

    public override void _Process(double delta)
    {
        if (_host?.PreviewSettings is { } settings) _settings = settings;
        if (_presentedLanguage != _settings.Language || _presentedMotion != _settings.ReducedFlash ||
            _menuOpen != (_host?.PreviewSystemOpen == true)) PaintToolbar();
        if (_entry is { } entry && (_host?.AdvancePreviewEntry(entry) == true || Time.GetTicksMsec() >= _entryDeadline))
            _entry = null;
    }

    public override void _Input(InputEvent input)
    {
        if (input is InputEventKey { Pressed: true, Echo: false, Keycode: >= Key.F1 and <= Key.F10 } shortcut)
        {
            var tab = (Tab)((int)shortcut.Keycode - (int)Key.F1);
            SelectTab(tab);
            GetViewport().SetInputAsHandled();
            return;
        }
        if (input is InputEventKey { Keycode: Key.L, Pressed: true, Echo: false } && _host?.PreviewNameEntryOpen != true)
        {
            ToggleLanguage();
            GetViewport().SetInputAsHandled();
            return;
        }
        if (input is InputEventMouse mouse)
        {
            bool inside = _pictureBounds.HasPoint(mouse.Position);
            if (!inside && mouse is not (InputEventMouseMotion or InputEventMouseButton { Pressed: false })) return;
            using var local = input.XformedBy(_inputTransform);
            _game.PushInput(local, inLocalCoords: true);
            if (!inside) return;
        }
        else _game.PushInput(input, inLocalCoords: true);
        GetViewport().SetInputAsHandled();
    }
}
