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
    private enum Sample { Default, DialogueChoice, Preparation, Caravan, Settings }
    private enum Outcome { Victory, Defeat, Retreat }

    private readonly record struct SceneSpec(
        string Id,
        Tab Tab,
        Sample Sample,
        Outcome Outcome,
        string? Flag,
        string? Shortcut,
        string ZhLabel,
        string EnLabel);

    private readonly record struct CanvasPreset(string Id, Vector2I TargetClient, Vector2I InternalSize, string ZhLabel, string EnLabel);

    private const float ToolbarHeight = 72;
    private static readonly Rect2 StageBounds = new(0, ToolbarHeight, 1920, 1080 - ToolbarHeight);

    private static readonly SceneSpec[] Scenes =
    [
        new("witch", Tab.Witch, Sample.Default, Outcome.Victory, "--witch", "F1", "标题与女巫", "Title & Witch"),
        new("dialogue", Tab.Dialogue, Sample.Default, Outcome.Victory, "--dialogue", "F2", "对白：阅读", "Dialogue: Reading"),
        new("dialogue-choice", Tab.Dialogue, Sample.DialogueChoice, Outcome.Victory, "--dialogue-choice", null, "对白：是／否选择", "Dialogue: Yes / No"),
        new("church", Tab.Church, Sample.Default, Outcome.Victory, "--church", "F3", "教堂服务", "Church Service"),
        new("battle", Tab.Battle, Sample.Default, Outcome.Victory, "--battle", "F4", "战场操作", "Battle"),
        new("members", Tab.Members, Sample.Default, Outcome.Victory, "--members", "F5", "队员状态", "Members"),
        new("prepare", Tab.Members, Sample.Preparation, Outcome.Victory, "--prepare", null, "队员整备（装备／交付／道具／魔法）", "Prepare (Equip / Give / Item / Magic)"),
        new("shop", Tab.Shop, Sample.Default, Outcome.Victory, "--shop", "F6", "商店服务", "Shop Service"),
        new("field", Tab.Field, Sample.Default, Outcome.Victory, "--field", "F7", "探索与冒险菜单", "Field & Adventure"),
        new("caravan", Tab.Field, Sample.Caravan, Outcome.Victory, "--caravan", "F11", "马车服务（编队／仓库／道具）", "Caravan Service (Join / Depot / Item)"),
        new("inspect", Tab.Inspect, Sample.Default, Outcome.Victory, "--inspect", "F8", "战场检视", "Battle Inspect"),
        new("results", Tab.Results, Sample.Default, Outcome.Victory, "--results", "F9", "战果：胜利", "Results: Victory"),
        new("defeat", Tab.Results, Sample.Default, Outcome.Defeat, "--defeat", null, "战果：败北", "Results: Defeat"),
        new("retreat", Tab.Results, Sample.Default, Outcome.Retreat, "--retreat", null, "战果：撤退", "Results: Retreat"),
        new("system", Tab.System, Sample.Default, Outcome.Victory, "--system", "F10", "系统菜单", "System Menu"),
        new("settings", Tab.System, Sample.Settings, Outcome.Victory, "--settings", null, "系统设置", "Settings"),
    ];

    private static readonly CanvasPreset[] Presets =
    [
        new("1600x900", new(1600, 900), new(1920, 1080), "画布：1600×900 适配 (1080p)", "Canvas: 1600×900 fit (1080p)"),
        new("1920x1080", new(1920, 1080), new(1920, 1080), "画布：1920×1080", "Canvas: 1920×1080"),
        new("2560x1440", new(2560, 1440), new(2560, 1440), "画布：2560×1440", "Canvas: 2560×1440"),
        new("3560x2089", new(3560, 2089), new(3560, 2089), "画布：3560×2089 近4K", "Canvas: 3560×2089 near-4K"),
    ];

    private const string GransealShopPartyStart = """
        {
          "formatVersion": 1,
          "controlledBoundary": "Dedicated DesignPreview Granseal Map3 real-asset party/shop/field start.",
          "start": {
            "map": "map-3",
            "player": "entity-0",
            "position": { "x": 8, "y": 20 },
            "facing": 1,
            "speed": 32,
            "flags": [0, 1, 2, 32, 33, 34, 609],
            "textSettings": { "messageSpeed": 3, "mouthControl": 0, "viewSpeed": 0 }
          }
        }
        """;

    private const string Map26ChurchStart = """
        {
          "formatVersion": 1,
          "controlledBoundary": "Dedicated DesignPreview Map26 real-asset HQ Church start.",
          "start": {
            "map": "map-26",
            "player": "entity-0",
            "position": { "x": 4, "y": 36 },
            "facing": 1,
            "speed": 32,
            "flags": [0, 1, 2, 7, 32, 33, 34, 212, 522, 776, 777, 778, 779, 780],
            "textSettings": { "messageSpeed": 3, "mouthControl": 0, "viewSpeed": 0 }
          }
        }
        """;

    private const string Map19DialogueStart = """
        {
          "formatVersion": 1,
          "controlledBoundary": "Dedicated DesignPreview Map19 real-asset castle portrait dialogue and Yes/No start.",
          "start": {
            "map": "map-19",
            "player": "entity-0",
            "position": { "x": 16, "y": 6 },
            "facing": 1,
            "speed": 32,
            "flags": [0, 1, 2, 32, 33, 34, 605],
            "textSettings": { "messageSpeed": 3, "mouthControl": 0, "viewSpeed": 0 }
          }
        }
        """;

    private readonly SubViewport _game = new()
    {
        Name = "ProductionViewport",
        Size = new(1920, 1080),
        RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
    };
    private TextureRect _picture = null!;
    private OptionButton _sceneSelect = null!, _canvasSize = null!;
    private Button _prevScene = null!, _nextScene = null!, _resetScene = null!, _motion = null!, _language = null!;
    private GameRoot? _host;
    private PreviewEntryMode? _entry;
    private ulong _entryDeadline;
    private InputSettings _settings = new() { FormatVersion = 1, Language = "zh-CN" };
    private string _save = "";
    private string? _caravanStartPath;
    private string _caravanMode = "unused";
    private string _assetMode = "authored";
    private bool _authoredOnly;
    private bool _suppressSceneEvent;
    private Tab _tab;
    private Sample _sample;
    private Outcome _outcome;
    private int _sceneIndex;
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
    private bool UseCampaignAssets => !_authoredOnly && GameRoot.HasRegisteredCampaignRoles();
    private bool ToolbarPopupOpen =>
        _sceneSelect?.GetPopup().Visible == true || _canvasSize?.GetPopup().Visible == true;

    public override void _Ready()
    {
        GetWindow().Title = "SF2 · Production UI preview";
        var args = OS.GetCmdlineUserArgs();
        _authoredOnly = args.Contains("--authored-only");
        if (!_authoredOnly && !args.Contains("--authored-package") && !OS.GetCmdlineArgs().Contains("--script"))
            GameRoot.TryPopulateRegisteredSelectionFromSharedRoot();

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

        int initial = 0;
        for (int i = 0; i < Scenes.Length; i++)
        {
            if (Scenes[i].Flag is { } flag && args.Contains(flag))
            {
                initial = i;
                break;
            }
        }
        SelectScene(initial);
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
        string normalizedTab = tabName.ToLowerInvariant();
        string normalizedSample = sampleName.ToLowerInvariant();
        if (normalizedTab == "caravan" || normalizedSample == "caravan")
        {
            SelectSceneById("caravan");
            return;
        }
        if (normalizedTab == "prepare" || normalizedSample is "prepare" or "preparation")
        {
            SelectSceneById("prepare");
            return;
        }
        if (normalizedTab == "settings" || normalizedSample == "settings")
        {
            SelectSceneById("settings");
            return;
        }
        if (normalizedSample is "dialogue-choice" or "dialoguechoice")
        {
            SelectSceneById("dialogue-choice");
            return;
        }
        if (Enum.TryParse<Tab>(tabName, ignoreCase: true, out var tab))
            SelectTab(tab, Sample.Default);
    }

    public void SelectSceneById(string id)
    {
        int index = Array.FindIndex(Scenes, scene => string.Equals(scene.Id, id, StringComparison.OrdinalIgnoreCase));
        if (index >= 0) SelectScene(index);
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
            sceneId = Scenes[_sceneIndex].Id,
            sceneCount = Scenes.Length,
            tab = _tab.ToString(),
            sample = _sample.ToString(),
            assetMode = _assetMode,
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

        _prevScene = Place(toolbar, new Button { Name = "PrevScene", Text = "‹", FocusMode = FocusModeEnum.None }, new(16, 12, 48, 48));
        _prevScene.AddThemeFontSizeOverride("font_size", 24);
        _prevScene.Pressed += () => SelectScene((_sceneIndex - 1 + Scenes.Length) % Scenes.Length);

        _sceneSelect = Place(toolbar, new OptionButton { Name = "SceneSelect", FocusMode = FocusModeEnum.None }, new(72, 12, 680, 48));
        _sceneSelect.AddThemeFontSizeOverride("font_size", 22);
        _sceneSelect.ItemSelected += index =>
        {
            if (!_suppressSceneEvent && index >= 0 && index < Scenes.Length)
                SelectScene((int)index, forceReload: index == _sceneIndex);
        };

        _nextScene = Place(toolbar, new Button { Name = "NextScene", Text = "›", FocusMode = FocusModeEnum.None }, new(760, 12, 48, 48));
        _nextScene.AddThemeFontSizeOverride("font_size", 24);
        _nextScene.Pressed += () => SelectScene((_sceneIndex + 1) % Scenes.Length);

        _resetScene = Place(toolbar, new Button { Name = "ResetScene", FocusMode = FocusModeEnum.None }, new(820, 12, 112, 48));
        _resetScene.AddThemeFontSizeOverride("font_size", 20);
        _resetScene.Pressed += () => SelectScene(_sceneIndex, forceReload: true);

        _canvasSize = Place(toolbar, new OptionButton { Name = "CanvasSize", FocusMode = FocusModeEnum.None }, new(956, 12, 440, 48));
        _canvasSize.AddThemeFontSizeOverride("font_size", 20);
        _canvasSize.ItemSelected += index =>
        {
            if (index >= 0 && index < Presets.Length) ApplyCanvas(Presets[index].TargetClient);
        };

        _motion = Place(toolbar, new Button { Name = "Motion", FocusMode = FocusModeEnum.None }, new(1412, 12, 220, 48));
        _language = Place(toolbar, new Button { Name = "Language", FocusMode = FocusModeEnum.None }, new(1648, 12, 256, 48));
        _motion.AddThemeFontSizeOverride("font_size", 20);
        _language.AddThemeFontSizeOverride("font_size", 20);
        _motion.Pressed += () => _host?.SetPreviewAppearance(_settings.Language, !_settings.ReducedFlash);
        _language.Pressed += ToggleLanguage;
    }

    private void PaintSceneSelector()
    {
        if (_sceneSelect is null) return;
        _suppressSceneEvent = true;
        _sceneSelect.Clear();
        for (int i = 0; i < Scenes.Length; i++)
        {
            var spec = Scenes[i];
            string key = spec.Shortcut is not null ? $"[{spec.Shortcut}] " : "";
            _sceneSelect.AddItem($"{i + 1}/{Scenes.Length} · {key}{T(spec.ZhLabel, spec.EnLabel)}");
        }
        int shown = _menuOpen && _tab != Tab.System
            ? Array.FindIndex(Scenes, s => s.Id == "system")
            : _sceneIndex;
        _sceneSelect.Select(Math.Clamp(shown, 0, Scenes.Length - 1));
        _sceneSelect.TooltipText = T(
            $"场景切换（当前素材：{(_assetMode == "campaign" ? "正式战役素材" : "占位/authored")}）。可用下拉菜单、‹/› 或 F1–F11 快速切换。",
            $"Scene switcher (active assets: {_assetMode}). Use dropdown, ‹/›, or F1–F11.");
        _suppressSceneEvent = false;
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
                ? T($"画布：{_targetClient.X}×{_targetClient.Y}", $"Canvas: {_targetClient.X}×{_targetClient.Y}")
                : T($"画布：{_targetClient.X}×{_targetClient.Y} ({_internalSize.X}×{_internalSize.Y})", $"Canvas: {_targetClient.X}×{_targetClient.Y} ({_internalSize.X}×{_internalSize.Y})");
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

    private void PaintToolbar()
    {
        _presentedLanguage = _settings.Language;
        _presentedMotion = _settings.ReducedFlash;
        _menuOpen = _host?.PreviewSystemOpen == true;
        PaintSceneSelector();
        _resetScene.Text = T("重载", "Reset");
        PaintCanvasSelector();
        _motion.Text = _settings.ReducedFlash ? T("动效：减弱", "Motion: low") : T("动效：开", "Motion: on");
        _language.Text = T("切换英文 / L", "中文 / L");
    }

    private static TControl Place<TControl>(Control parent, TControl node, Rect2 rect) where TControl : Control
    {
        node.Position = rect.Position;
        node.Size = rect.Size;
        parent.AddChild(node);
        return node;
    }

    private static bool SharedFieldTab(Tab tab, Sample sample) =>
        sample == Sample.Default && tab is Tab.Members or Tab.Shop or Tab.Field;

    private static string NewSavePath() =>
        ProjectSettings.GlobalizePath($"user://design-preview/{Guid.NewGuid():N}/slot.json");

    private void SelectScene(int index, bool forceReload = false)
    {
        var spec = Scenes[Math.Clamp(index, 0, Scenes.Length - 1)];
        _sceneIndex = Math.Clamp(index, 0, Scenes.Length - 1);
        _outcome = spec.Outcome;
        SelectTab(spec.Tab, spec.Sample, forceReload);
    }

    private void SelectTab(Tab tab, Sample? sample = null, bool forceReload = false)
    {
        if (_host?.PreviewLoading == true) return;
        var nextSample = sample ?? (tab == _tab ? _sample : Sample.Default);
        int matched = Array.FindIndex(Scenes, s => s.Tab == tab && s.Sample == nextSample && (tab != Tab.Results || s.Outcome == _outcome));
        if (matched >= 0) _sceneIndex = matched;

        if (!forceReload && tab == Tab.System && nextSample == Sample.Default && _host is { PreviewHasSession: true } existing)
        {
            if (existing.OpenPreviewSystemMenu()) PaintToolbar();
            return;
        }
        bool reuse = !forceReload && tab != _tab && SharedFieldTab(_tab, _sample) && SharedFieldTab(tab, nextSample) &&
            _host?.PreviewFieldAvailable == true;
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
            (IScenarioSource? source, string assetMode, string caravanMode, string? legacySeed, string? caravanError) =
                ResolveSceneSource(tab, _sample, _outcome);
            _assetMode = assetMode;
            _caravanMode = caravanMode;

            var host = Main.Instantiate<GameRoot>();
            host.ConfigurePreview(source, _settings,
                _sample == Sample.Caravan ? NewSavePath() : _save,
                () => Callable.From(() => SelectScene(0)).CallDeferred());
            _host = host;
            _game.AddChild(host);
            if (_sample == Sample.Caravan && source is null)
                host.LoadCaravanPreview(legacySeed, caravanError);
        }
        _host?.ResetPreviewEntryDriver();
        _entry = (tab, _sample) switch
        {
            (Tab.Dialogue, Sample.DialogueChoice) => PreviewEntryMode.DialogueChoice,
            (Tab.Dialogue, _) when _assetMode == "campaign" => PreviewEntryMode.DialogueReading,
            (Tab.Church, _) when _assetMode == "campaign" => PreviewEntryMode.Church,
            (Tab.Members, Sample.Preparation) => PreviewEntryMode.Prepare,
            (Tab.Members, _) => PreviewEntryMode.Party,
            (Tab.Shop, _) => PreviewEntryMode.Shop,
            (Tab.Field, Sample.Caravan) => PreviewEntryMode.Caravan,
            (Tab.Field, _) => PreviewEntryMode.FieldMenu,
            (Tab.Battle, _) when _assetMode == "campaign" => PreviewEntryMode.Battle,
            (Tab.Inspect, _) => PreviewEntryMode.Inspection,
            (Tab.Results, _) => PreviewEntryMode.Outcome,
            (Tab.System, Sample.Settings) => PreviewEntryMode.Settings,
            (Tab.System, _) => PreviewEntryMode.System,
            _ => null,
        };
        _entryDeadline = Time.GetTicksMsec() + 12000;
        PaintToolbar();
    }

    private (IScenarioSource? Source, string AssetMode, string CaravanMode, string? LegacySeed, string? CaravanError)
        ResolveSceneSource(Tab tab, Sample sample, Outcome outcome)
    {
        if (sample == Sample.Caravan)
        {
            var (caravanSource, mode, legacySeed, error) = GameRoot.ResolveCaravanPreview(_caravanStartPath);
            return (caravanSource, caravanSource is not null ? "campaign" : "legacy", mode, legacySeed, error);
        }
        if (tab == Tab.Witch)
            return (null, UseCampaignAssets ? "campaign" : "authored", "unused", null, null);

        bool explicitAuthoredPackage = OS.GetCmdlineUserArgs().Contains("--authored-package");
        if (UseCampaignAssets && !explicitAuthoredPackage)
        {
            IScenarioSource? campaign = tab switch
            {
                Tab.Dialogue => GameRoot.ResolveCampaignFieldStart("map19-dialogue", Map19DialogueStart),
                Tab.Church => GameRoot.ResolveCampaignFieldStart("map26-church", Map26ChurchStart),
                Tab.Battle or Tab.Inspect => GameRoot.ResolveCampaignBattle01(),
                Tab.Members or Tab.Shop or Tab.Field or Tab.System =>
                    GameRoot.ResolveCampaignFieldStart("map3-granseal", GransealShopPartyStart),
                _ => null,
            };
            if (campaign is not null)
                return (campaign, "campaign", "unused", null, null);
        }
        return (Source(tab, sample, outcome), "authored", "unused", null, null);
    }

    public override void _Process(double delta)
    {
        if (_host?.PreviewSettings is { } settings) _settings = settings;
        if (_presentedLanguage != _settings.Language || _presentedMotion != _settings.ReducedFlash ||
            _menuOpen != (_host?.PreviewSystemOpen == true)) PaintToolbar();
        if (_entry is { } entry && (_host?.AdvancePreviewMode(entry) == true || Time.GetTicksMsec() >= _entryDeadline))
            _entry = null;
    }

    public override void _Input(InputEvent input)
    {
        if (ToolbarPopupOpen) return;
        if (input is InputEventKey { Pressed: true, Echo: false, Keycode: >= Key.F1 and <= Key.F10 } shortcut)
        {
            var tab = (Tab)((int)shortcut.Keycode - (int)Key.F1);
            SelectTab(tab, Sample.Default);
            GetViewport().SetInputAsHandled();
            return;
        }
        if (input is InputEventKey { Pressed: true, Echo: false, Keycode: Key.F11 })
        {
            SelectSceneById("caravan");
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
