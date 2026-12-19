using System.Text.Json;
using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Previews;

public partial class DesignPreview : Control
{
    private enum Tab { Witch, Dialogue, Church, Battle, Members, Shop, Field, Inspect, Results, System, Ending }
    internal enum Sample
    {
        Default, DialogueChoice, MandatoryItem, Preparation, Caravan, Smith, SmithReady, Settings,
        BattleWindow, BattleFull, MapFeedback, Gauges, FairyTrial, MagicFlat, MagicGrouped,
        Farewell, WriteFailed, Check, Bonus, NoDestination,
    }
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

    private const float ToolbarHeight = 88;
    private static readonly Rect2 StageBounds = new(0, ToolbarHeight, 1920, 1080 - ToolbarHeight);

    private static readonly SceneSpec[] Scenes =
    [
        new("witch", Tab.Witch, Sample.Default, Outcome.Victory, "--witch", "F1", "标题与女巫", "Title & Witch"),
        new("dialogue", Tab.Dialogue, Sample.Default, Outcome.Victory, "--dialogue", "F2", "对白：阅读", "Dialogue: Reading"),
        new("dialogue-choice", Tab.Dialogue, Sample.DialogueChoice, Outcome.Victory, "--dialogue-choice", null, "对白：是／否选择", "Dialogue: Yes / No"),
        new("mandatory-item", Tab.Dialogue, Sample.MandatoryItem, Outcome.Victory, "--mandatory-item", null, "剧情必得物品：背包已满", "Story Item: Full Packs"),
        new("church", Tab.Church, Sample.Default, Outcome.Victory, "--church", "F3", "教堂服务", "Church Service"),
        new("battle", Tab.Battle, Sample.Default, Outcome.Victory, "--battle", "F4", "战场操作", "Battle"),
        new("battle-window", Tab.Battle, Sample.BattleWindow, Outcome.Victory, "--battle-window", null, "战场：地图开窗", "Battle: Window"),
        new("battle-full", Tab.Battle, Sample.BattleFull, Outcome.Victory, "--battle-full", null, "战场：全屏特写", "Battle: Full screen"),
        new("map-feedback", Tab.Battle, Sample.MapFeedback, Outcome.Victory, "--map-feedback", null, "战场：关闭特写 · 伤害与回复", "Battle: Off · Damage & Recovery"),
        new("magic-flat", Tab.Battle, Sample.MagicFlat, Outcome.Victory, "--magic-flat", null, "魔法：平铺", "Magic: Flat"),
        new("magic-grouped", Tab.Battle, Sample.MagicGrouped, Outcome.Victory, "--magic-grouped", null, "魔法：先选法术", "Magic: Spell first"),
        new("gauges", Tab.Battle, Sample.Gauges, Outcome.Victory, "--gauges", null, "战场：生命与经验", "Battle: HP & EXP"),
        new("fairy-trial", Tab.Battle, Sample.FairyTrial, Outcome.Victory, "--fairy-trial", null, "妖精森林：计时试炼", "Fairy Woods: Time Trial"),
        new("members", Tab.Members, Sample.Default, Outcome.Victory, "--members", "F5", "队员状态", "Members"),
        new("prepare", Tab.Members, Sample.Preparation, Outcome.Victory, "--prepare", null, "队员整备（装备／交付／道具／魔法）", "Prepare (Equip / Give / Item / Magic)"),
        new("shop", Tab.Shop, Sample.Default, Outcome.Victory, "--shop", "F6", "商店服务", "Shop Service"),
        new("field", Tab.Field, Sample.Default, Outcome.Victory, "--field", "F7", "探索与冒险菜单", "Field & Adventure"),
        new("caravan", Tab.Field, Sample.Caravan, Outcome.Victory, "--caravan", "F11", "马车服务（编队／仓库／道具）", "Caravan Service (Join / Depot / Item)"),
        new("smith", Tab.Field, Sample.Smith, Outcome.Victory, "--smith", null, "矮人铁匠", "Dwarven Smith"),
        new("smith-ready", Tab.Field, Sample.SmithReady, Outcome.Victory, "--smith-ready", null, "矮人铁匠：取件", "Dwarven Smith: Pickup"),
        new("inspect", Tab.Inspect, Sample.Default, Outcome.Victory, "--inspect", "F8", "战场检视", "Battle Inspect"),
        new("results", Tab.Results, Sample.Default, Outcome.Victory, "--results", "F9", "战果：胜利", "Results: Victory"),
        new("defeat", Tab.Results, Sample.Default, Outcome.Defeat, "--defeat", null, "战果：败北", "Results: Defeat"),
        new("retreat", Tab.Results, Sample.Default, Outcome.Retreat, "--retreat", null, "战果：撤退", "Results: Retreat"),
        new("ending-witch", Tab.Ending, Sample.Farewell, Outcome.Victory, "--ending-witch", null, "片尾女巫：告别", "Ending Witch: Farewell"),
        new("completion-failed", Tab.Ending, Sample.WriteFailed, Outcome.Victory, "--completion-failed", null, "完成记录：写入失败", "Completion: Write Failed"),
        new("completion-check", Tab.Ending, Sample.Check, Outcome.Victory, "--completion-check", null, "完成记录：待检查", "Completion: Check Record"),
        new("bonus-terminal", Tab.Ending, Sample.Bonus, Outcome.Victory, "--bonus-terminal", null, "奖励战：结束菜单", "Battle 00: Finish"),
        new("bonus-no-destination", Tab.Ending, Sample.NoDestination, Outcome.Victory, "--bonus-no-destination", null, "奖励战：无存档位置", "Battle 00: No Destination"),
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

    private static readonly int[] GransealFlags = [0, 1, 2, 32, 33, 34, 609];
    private static readonly int[] Map26Flags = [0, 1, 2, 7, 32, 33, 34, 212, 522, 776, 777, 778, 779, 780];
    private static readonly int[] Map19DialogueFlags = [0, 1, 2, 32, 33, 34, 605];
    private static readonly int[] Battle01Flags = [0, 1, 2, 32, 33, 34, 401, 451];

    private readonly SubViewport _game = new()
    {
        Name = "ProductionViewport",
        Size = new(1920, 1080),
        RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
    };
    private readonly PreviewAssetPreloader _assets = new();
    private TextureRect _picture = null!;
    private OptionButton _sceneSelect = null!, _canvasSize = null!;
    private Button _prevScene = null!, _nextScene = null!, _resetScene = null!, _inputMode = null!, _graphicsMode = null!, _motion = null!, _language = null!;
    private InputParadigm? _inputParadigm;
    private GameRoot? _host;
    private PreviewEntryMode? _entry;
    private ulong _entryDeadline;
    private InputSettings _settings = new() { FormatVersion = 1, Language = "zh-CN" };
    private string _save = "";
    private string? _caravanStartPath;
    private string _caravanMode = "unused";
    private string _assetMode = "authored";
    private bool _authoredOnly;
    private bool _campaignAssetsAllowed;
    private bool _suppressSceneEvent;
    private bool _sceneLoading;
    private int _switchGeneration;
    private Tab _tab;
    private Sample _sample;
    private bool? _animationsBeforeSample;
    private Outcome _outcome;
    private int _sceneIndex;
    private bool _menuOpen;
    private bool _presentedPreloadReady;
    private string _presentedLanguage = "";
    private string _presentedGraphicsMode = "";
    private InputParadigm? _presentedParadigm;
    private bool _presentedMotion;
    private Vector2I _targetClient = new(1920, 1080);
    private Vector2I _internalSize = new(1920, 1080);
    private float _displayScale = (1080 - ToolbarHeight) / 1080f;
    private Rect2 _pictureBounds = new(64, ToolbarHeight, 1792, 1008);
    private Transform2D _inputTransform = Transform2D.Identity;
    private static PackedScene Main => GD.Load<PackedScene>("res://Main.tscn");
    private string T(string zh, string en) => _settings.Language == "en" ? en : zh;
    private bool UseCampaignAssets => _campaignAssetsAllowed && GameRoot.HasRegisteredCampaignRoles();
    private bool ToolbarPopupOpen =>
        _sceneSelect?.GetPopup().Visible == true || _canvasSize?.GetPopup().Visible == true;

    public override void _Ready()
    {
        GetWindow().Title = "SF2 · Production UI preview";
        var args = OS.GetCmdlineUserArgs();
        bool scriptMode = OS.GetCmdlineArgs().Contains("--script");
        bool explicitCampaign = args.Contains("--campaign-assets") ||
            !string.IsNullOrWhiteSpace(System.Environment.GetEnvironmentVariable("SF2_UI_PREVIEW_MODE"));
        _authoredOnly = args.Contains("--authored-only");
        _campaignAssetsAllowed = !_authoredOnly && (!scriptMode || explicitCampaign);
        if (_campaignAssetsAllowed && !args.Contains("--authored-package"))
            GameRoot.TryPopulateRegisteredSelectionFromSharedRoot();

        if (ArgValue(args, "--lang") is { } lang && lang is "en" or "zh-CN")
            _settings.Language = lang;
        if (ArgValue(args, "--graphics") is { } graphics && graphics is "original" or "hd")
            _settings.GraphicsMode = graphics;
        StoryTheme.ApplyGraphicsMode(_settings.GraphicsMode);
        _caravanStartPath = ArgValue(args, "--caravan-start");
        GameText.Initialize(_settings.Language);
        _save = NewSavePath();

        // Preload campaign world/sprites/portraits/battle-scenes once on a background thread at startup
        // so scene switches reuse the immutable ScenarioDefinition without UI-thread disk/JSON stalls.
        if (UseCampaignAssets && !args.Contains("--authored-package"))
            _assets.StartCampaignPreload(_caravanStartPath);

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

    public void SetPreviewGraphicsMode(string mode)
    {
        if (mode is not ("original" or "hd")) return;
        if (_host is not null)
        {
            _host.SetPreviewAppearance(_settings.Language, _settings.ReducedFlash, mode);
            if (_host.PreviewSettings is { } live) _settings = live;
        }
        else
        {
            _settings.GraphicsMode = mode;
            StoryTheme.ApplyGraphicsMode(mode);
        }
        PaintToolbar();
    }

    public void SetPreviewInputParadigm(string mode)
    {
        _inputParadigm = mode.ToLowerInvariant() switch
        {
            "keyboard-mouse" or "kbm" => InputParadigm.KeyboardMouse,
            "keyboard-only" or "keyboard" or "kb" => InputParadigm.KeyboardOnly,
            "pad" or "gamepad" => InputParadigm.Gamepad,
            _ => null,
        };
        _host?.SetPreviewInputParadigm(_inputParadigm);
        PaintToolbar();
    }

    public void SelectPreviewSample(string tabName, string sampleName = "default")
    {
        string normalizedTab = tabName.ToLowerInvariant();
        string normalizedSample = sampleName.ToLowerInvariant();
        static bool FieldService(string id) => id is "caravan" or "smith" or "smith-ready";
        if (FieldService(normalizedTab) || FieldService(normalizedSample))
        {
            SelectSceneById(FieldService(normalizedTab) ? normalizedTab : normalizedSample);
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
        if (normalizedTab == "fairy-trial" || normalizedSample == "fairy-trial")
        {
            SelectSceneById("fairy-trial");
            return;
        }
        if (normalizedTab == "mandatory-item" || normalizedSample == "mandatory-item")
        {
            SelectSceneById("mandatory-item");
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
        float uiScale = PresentationCanvas.UiScale(viewport);
        var uiViewport = PresentationCanvas.UiRect(viewport);
        var menuArea = PresentationCanvas.MenuArea(uiViewport);
        var actionBar = PresentationCanvas.ActionBarRect(uiViewport);
        var menuButton = _host?.PreviewActionBar?.MenuButton is { } btn && btn.IsVisibleInTree()
            ? btn.GetGlobalRect() : default;
        var menuReservation = PresentationCanvas.MenuReservation(uiViewport);
        var window = GetWindow();
        static object Box(Rect2 r) => new { x = r.Position.X, y = r.Position.Y, width = r.Size.X, height = r.Size.Y };
        return JsonSerializer.Serialize(new
        {
            embeddedPreview = true,
            toolbarHeight = ToolbarHeight,
            inputParadigm = (_host?.PreviewParadigm ?? _inputParadigm ?? InputParadigm.KeyboardMouse).ToString(),
            sceneId = Scenes[DisplayedSceneIndex()].Id,
            underlyingSceneId = Scenes[_sceneIndex].Id,
            sceneCount = Scenes.Length,
            tab = _tab.ToString(),
            sample = _sample.ToString(),
            systemMenuVisible = _host?.PreviewSystemVisible == true,
            assetMode = _assetMode,
            campaignPreloadReady = _assets.CampaignReady,
            campaignReadCount = _assets.CampaignReadCount,
            sceneLoading = _sceneLoading,
            language = _settings.Language,
            graphicsMode = _settings.GraphicsMode,
            frameMode = StoryTheme.ActiveGraphicsMode,
            reducedFlash = _settings.ReducedFlash,
            battleAnimations = _settings.BattleAnimations,
            caravanMode = _caravanMode,
            targetClient = new { width = _targetClient.X, height = _targetClient.Y },
            hostClient = new { width = window.Size.X, height = window.Size.Y },
            windowPosition = new { x = window.Position.X, y = window.Position.Y },
            windowDpi = DisplayServer.ScreenGetDpi(window.CurrentScreen),
            internalViewport = Box(viewport),
            uiScale,
            uiViewport = Box(uiViewport),
            pictureBounds = Box(_pictureBounds),
            displayScale = _displayScale,
            menuArea = Box(menuArea),
            actionBar = Box(actionBar),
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

        _prevScene = Place(toolbar, new Button { Name = "PrevScene", Text = "‹", FocusMode = FocusModeEnum.None }, new(16, 16, 48, 56));
        _prevScene.AddThemeFontSizeOverride("font_size", 24);
        _prevScene.Pressed += () => SelectScene((DisplayedSceneIndex() - 1 + Scenes.Length) % Scenes.Length);

        _sceneSelect = Place(toolbar, new OptionButton { Name = "SceneSelect", FocusMode = FocusModeEnum.None }, new(72, 16, 480, 56));
        _sceneSelect.AddThemeFontSizeOverride("font_size", 22);
        _sceneSelect.ItemSelected += index =>
        {
            if (!_suppressSceneEvent && index >= 0 && index < Scenes.Length)
                SelectScene((int)index, forceReload: index == DisplayedSceneIndex());
        };

        _nextScene = Place(toolbar, new Button { Name = "NextScene", Text = "›", FocusMode = FocusModeEnum.None }, new(560, 16, 48, 56));
        _nextScene.AddThemeFontSizeOverride("font_size", 24);
        _nextScene.Pressed += () => SelectScene((DisplayedSceneIndex() + 1) % Scenes.Length);

        _resetScene = Place(toolbar, new Button { Name = "ResetScene", FocusMode = FocusModeEnum.None }, new(618, 16, 96, 56));
        _resetScene.AddThemeFontSizeOverride("font_size", 20);
        _resetScene.Pressed += () => SelectScene(DisplayedSceneIndex(), forceReload: true);

        _canvasSize = Place(toolbar, new OptionButton { Name = "CanvasSize", FocusMode = FocusModeEnum.None }, new(724, 16, 368, 56));
        _canvasSize.AddThemeFontSizeOverride("font_size", 20);
        _canvasSize.ItemSelected += index =>
        {
            if (index >= 0 && index < Presets.Length) ApplyCanvas(Presets[index].TargetClient);
        };

        _inputMode = Place(toolbar, new Button { Name = "InputMode", FocusMode = FocusModeEnum.None }, new(1102, 16, 196, 56));
        _graphicsMode = Place(toolbar, new Button { Name = "GraphicsMode", FocusMode = FocusModeEnum.None }, new(1308, 16, 186, 56));
        _motion = Place(toolbar, new Button { Name = "Motion", FocusMode = FocusModeEnum.None }, new(1504, 16, 198, 56));
        _language = Place(toolbar, new Button { Name = "Language", FocusMode = FocusModeEnum.None }, new(1712, 16, 192, 56));
        _inputMode.AddThemeFontSizeOverride("font_size", 20);
        _graphicsMode.AddThemeFontSizeOverride("font_size", 20);
        _motion.AddThemeFontSizeOverride("font_size", 20);
        _language.AddThemeFontSizeOverride("font_size", 20);
        _inputMode.Pressed += CycleInputParadigm;
        _graphicsMode.Pressed += ToggleGraphicsMode;
        _motion.Pressed += () => _host?.SetPreviewAppearance(_settings.Language, !_settings.ReducedFlash);
        _language.Pressed += ToggleLanguage;
    }

    private int SystemSceneIndex() => Array.FindIndex(Scenes, s => s.Id == "system");

    private int DisplayedSceneIndex() =>
        _host?.PreviewSystemVisible == true && Scenes[_sceneIndex].Id != "system" ? SystemSceneIndex() : _sceneIndex;

    private void PaintSceneSelector()
    {
        if (_sceneSelect is null) return;
        _suppressSceneEvent = true;
        bool comparison = _sample is Sample.BattleWindow or Sample.BattleFull or Sample.MapFeedback;
        _sceneSelect.AllowReselect = _tab == Tab.Ending || comparison ||
            _sample is Sample.FairyTrial or Sample.MandatoryItem or Sample.MagicFlat or Sample.MagicGrouped or Sample.Smith or Sample.SmithReady;
        _sceneSelect.Clear();
        for (int i = 0; i < Scenes.Length; i++)
        {
            var spec = Scenes[i];
            string key = spec.Shortcut is not null ? $"[{spec.Shortcut}] " : "";
            _sceneSelect.AddItem($"{i + 1}/{Scenes.Length} · {key}{T(spec.ZhLabel, spec.EnLabel)}");
        }
        _sceneSelect.Select(Math.Clamp(DisplayedSceneIndex(), 0, Scenes.Length - 1));
        string preloadStatus = _assets.CampaignLoading
            ? T("（启动预加载中…）", " (preloading...)")
            : _assets.CampaignReady
                ? T("（正式素材已预加载缓存）", " (campaign assets cached)")
                : "";
        _sceneSelect.TooltipText = T(
            $"场景切换（当前素材：{(_assetMode == "campaign" ? "正式战役素材" : "占位/authored")}）{preloadStatus}。可用下拉菜单、‹/› 或 F1–F11 快速切换。",
            $"Scene switcher (active assets: {_assetMode}){preloadStatus}. Use dropdown, ‹/›, or F1–F11.");
        if (_sample is Sample.MagicFlat or Sample.MagicGrouped)
            _sceneSelect.TooltipText += T(
                "\n按 Enter、H 打开魔法。用 ‹/› 切换平铺与先选法术，每次从同一起点开始。",
                "\nPress Enter, H for Magic. Use ‹/› to compare Flat and Spell first from the same start.");
        if (_tab == Tab.Ending && _assetMode == "campaign")
            _sceneSelect.TooltipText += _sample == Sample.Farewell
                ? T("\n等女巫说完，画面会自动变白。按 L 切换语言。", "\nWait for the automatic fade to white. Press L to switch languages.")
                : T("\n上下选择，Enter 确认。Esc 不关闭菜单。重载可重试。", "\nChoose with Up/Down and Enter. Esc keeps this menu open. Reset to repeat.");
        if (_sample == Sample.FairyTrial)
            _sceneSelect.TooltipText += T(
                "\n按 Enter、F、Enter 攻击。按 Enter 读完成绩。邀请时按 Enter 再挑战，Esc 回码头。重载清空纪录。",
                "\nAttack with Enter, F, Enter. Dismiss the result with Enter. At the prompt, Enter retries and Esc returns to the quay. Reset clears the record.");
        if (comparison)
            _sceneSelect.TooltipText += T(
                "\n对照 BLAZE 2：重载后依次按 Enter、H、↓、Enter、Enter。用 ‹/› 切换并重开。",
                "\nCompare BLAZE 2 after Reset with Enter, H, ↓, Enter, Enter. Use ‹/› to restart in another mode.");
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

    private void CycleInputParadigm()
    {
        var current = _host?.PreviewParadigm ?? _inputParadigm ?? InputParadigm.KeyboardMouse;
        _inputParadigm = current switch
        {
            InputParadigm.KeyboardMouse => InputParadigm.KeyboardOnly,
            InputParadigm.KeyboardOnly => InputParadigm.Gamepad,
            _ => InputParadigm.KeyboardMouse,
        };
        _host?.SetPreviewInputParadigm(_inputParadigm);
        PaintToolbar();
    }

    private void ToggleGraphicsMode() =>
        SetPreviewGraphicsMode(_settings.GraphicsMode == "hd" ? "original" : "hd");

    private void ToggleLanguage() =>
        _host?.SetPreviewAppearance(T("en", "zh-CN"), _settings.ReducedFlash);

    private void PaintToolbar()
    {
        if (_tab == Tab.Ending && _presentedLanguage != _settings.Language) _host?.TranslateEndingPreview();
        _presentedLanguage = _settings.Language;
        _presentedGraphicsMode = _settings.GraphicsMode;
        _presentedParadigm = _host?.PreviewParadigm ?? _inputParadigm;
        _presentedMotion = _settings.ReducedFlash;
        _presentedPreloadReady = _assets.CampaignReady;
        _menuOpen = _host?.PreviewSystemVisible == true;
        PaintSceneSelector();
        _resetScene.Text = _sceneLoading ? T("载入…", "Load…") : T("重载", "Reset");
        PaintCanvasSelector();
        var paradigm = _presentedParadigm ?? InputParadigm.KeyboardMouse;
        _inputMode.Text = paradigm switch
        {
            InputParadigm.KeyboardOnly => T("输入：纯键盘", "Input: KB"),
            InputParadigm.Gamepad => T("输入：手柄", "Input: Pad"),
            _ => T("输入：键鼠", "Input: KB+M"),
        };
        _graphicsMode.Text = _settings.GraphicsMode == "hd" ? T("画质：HD", "Art: HD") : T("画质：原版", "Art: Classic");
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

    private static bool? SampleAnimations(Sample sample) => sample switch
    {
        Sample.BattleWindow or Sample.BattleFull => true,
        Sample.MapFeedback or Sample.Gauges or Sample.FairyTrial or Sample.MagicFlat or Sample.MagicGrouped => false,
        _ => null,
    };

    private static bool SharedFieldTab(Tab tab, Sample sample) =>
        sample == Sample.Default && tab is Tab.Members or Tab.Shop or Tab.Field;

    private static string NewSavePath() =>
        ProjectSettings.GlobalizePath($"user://design-preview/{Guid.NewGuid():N}/slot.json");

    private void SelectScene(int index, bool forceReload = false)
    {
        int clamped = Math.Clamp(index, 0, Scenes.Length - 1);
        var spec = Scenes[clamped];
        if (!forceReload && clamped == _sceneIndex && _host?.PreviewSystemVisible == true && spec.Id != "system")
        {
            _host.OpenPreviewSystemMenu();
            PaintToolbar();
            return;
        }
        SelectTab(spec.Tab, spec.Sample, forceReload, targetSceneIndex: clamped, outcomeOverride: spec.Outcome, allowSystemOverlay: false);
    }

    private async void SelectTab(
        Tab tab,
        Sample? sample = null,
        bool forceReload = false,
        int? targetSceneIndex = null,
        Outcome? outcomeOverride = null,
        bool allowSystemOverlay = false)
    {
        if (_host?.PreviewLoading == true) return;
        var nextSample = sample ?? (tab == _tab ? _sample : Sample.Default);
        var nextOutcome = outcomeOverride ?? _outcome;
        int matched = targetSceneIndex ?? Array.FindIndex(Scenes,
            s => s.Tab == tab && s.Sample == nextSample && (tab != Tab.Results || s.Outcome == nextOutcome));
        int nextSceneIndex = matched >= 0 ? matched : _sceneIndex;

        if (!forceReload && tab == Tab.System && nextSample == Sample.Default && _host is { } existing)
        {
            if (existing.TryReturnFromSettingsToSystemMenu())
            {
                _sceneLoading = false;
                _entry = null;
                if (_tab == Tab.System && _sample == Sample.Settings)
                {
                    _sample = Sample.Default;
                    _sceneIndex = SystemSceneIndex();
                }
                PaintToolbar();
                return;
            }
            if (allowSystemOverlay && existing.PreviewHasSession && existing.OpenPreviewSystemMenu())
            {
                PaintToolbar();
                return;
            }
            if (!allowSystemOverlay && existing.PreviewSystemVisible)
            {
                _sceneLoading = false;
                _tab = Tab.System;
                _sample = Sample.Default;
                _sceneIndex = nextSceneIndex;
                _entry = null;
                PaintToolbar();
                return;
            }
        }

        bool reuse = !forceReload && !_sceneLoading && tab != _tab && SharedFieldTab(_tab, _sample) &&
            SharedFieldTab(tab, nextSample) && _host?.PreviewFieldAvailable == true;
        int generation = ++_switchGeneration;
        if (!reuse)
        {
            (IScenarioSource? Source, string AssetMode, string CaravanMode, string? LegacySeed, string? CaravanError) resolved;
            if (!TryResolveSceneSourceImmediate(tab, nextSample, nextOutcome, out resolved))
            {
                _sceneLoading = true;
                PaintToolbar();
                try
                {
                    resolved = await ResolveSceneSourceAsync(tab, nextSample, nextOutcome);
                }
                catch (Exception error)
                {
                    GD.PushWarning($"DesignPreview: scene load failed ({tab}/{nextSample}): {error.GetType().Name}: {error.Message}");
                    if (generation == _switchGeneration && IsInstanceValid(this) && IsInsideTree())
                    {
                        _sceneLoading = false;
                        PaintToolbar();
                    }
                    return;
                }
                if (generation != _switchGeneration || !IsInstanceValid(this) || !IsInsideTree()) return;
            }
            _sceneLoading = false;
            _tab = tab;
            _sample = nextSample;
            _outcome = nextOutcome;
            _sceneIndex = nextSceneIndex;

            if (_host is not null)
            {
                _settings = _host.PreviewSettings?.Draft() ?? _settings;
                _game.RemoveChild(_host);
                _host.QueueFree();
            }
            if (_animationsBeforeSample is { } previous)
            {
                _settings.BattleAnimations = previous;
                _animationsBeforeSample = null;
            }
            if (SampleAnimations(nextSample) is { } animations)
            {
                _animationsBeforeSample = _settings.BattleAnimations;
                _settings.BattleAnimations = animations;
            }
            _assetMode = resolved.AssetMode;
            _caravanMode = resolved.CaravanMode;

            var host = Main.Instantiate<GameRoot>();
            host.ConfigurePreview(resolved.Source, _settings,
                tab == Tab.Ending || nextSample is Sample.FairyTrial or Sample.Caravan or Sample.Smith or Sample.SmithReady ? NewSavePath() : _save,
                () => Callable.From(() =>
                {
                    if (_host == host && !_sceneLoading && IsInsideTree()) SelectScene(0);
                }).CallDeferred());
            _host = host;
            _game.AddChild(host);
            if (tab == Tab.Ending) host.StartEndingPreview(nextSample);
            if (nextSample == Sample.MagicGrouped) host.EnableGroupedMagicPreview();
            if (nextSample == Sample.BattleWindow) host.EnableBattleWindowPreview();
            if (_inputParadigm is { } paradigm) host.SetPreviewInputParadigm(paradigm);
            if (nextSample == Sample.Caravan && resolved.Source is null)
                host.LoadCaravanPreview(resolved.LegacySeed, resolved.CaravanError);
        }
        else
        {
            _sceneLoading = false;
            _tab = tab;
            _sample = nextSample;
            _outcome = nextOutcome;
            _sceneIndex = nextSceneIndex;
        }
        _host?.ResetPreviewEntryDriver();
        _entry = (tab, _sample) switch
        {
            (Tab.Dialogue, Sample.DialogueChoice) => PreviewEntryMode.DialogueChoice,
            (Tab.Dialogue, _) when _assetMode == "campaign" => PreviewEntryMode.DialogueReading,
            (Tab.Church, _) when _assetMode == "campaign" => PreviewEntryMode.Church,
            (Tab.Battle, _) when _assetMode == "campaign" => PreviewEntryMode.Battle,
            (Tab.Members, Sample.Preparation) => PreviewEntryMode.Prepare,
            (Tab.Members, _) => PreviewEntryMode.Party,
            (Tab.Shop, _) => PreviewEntryMode.Shop,
            (Tab.Field, Sample.Caravan) => PreviewEntryMode.Caravan,
            (Tab.Field, Sample.Smith or Sample.SmithReady) => PreviewEntryMode.Smith,
            (Tab.Field, _) => PreviewEntryMode.FieldMenu,
            (Tab.Inspect, _) => PreviewEntryMode.Inspection,
            (Tab.Results, _) => PreviewEntryMode.Outcome,
            (Tab.System, Sample.Settings) => PreviewEntryMode.Settings,
            (Tab.System, _) => PreviewEntryMode.System,
            _ => null,
        };
        _entryDeadline = Time.GetTicksMsec() + 12000;
        PaintToolbar();
    }

    private bool TryResolveSceneSourceImmediate(
        Tab tab, Sample sample, Outcome outcome,
        out (IScenarioSource? Source, string AssetMode, string CaravanMode, string? LegacySeed, string? CaravanError) resolved)
    {
        if (tab == Tab.Ending || sample is Sample.Smith or Sample.SmithReady)
        {
            resolved = default;
            return false;
        }
        if (sample == Sample.Caravan)
        {
            if (_assets.TryGetCaravanSceneImmediate(_caravanStartPath, out var ready))
            {
                IScenarioSource? src = ready.Result is null ? null : new CachedPreviewScenarioSource(ready.Result);
                resolved = (src, src is not null ? "campaign" : "legacy", ready.Mode, ready.LegacySeed, ready.Error);
                return true;
            }
            resolved = default;
            return false;
        }
        if (tab == Tab.Witch)
        {
            resolved = (null, UseCampaignAssets ? "campaign" : "authored", "unused", null, null);
            return true;
        }

        bool explicitAuthoredPackage = OS.GetCmdlineUserArgs().Contains("--authored-package");
        if (UseCampaignAssets && !explicitAuthoredPackage && tab != Tab.Results &&
            sample != Sample.MandatoryItem && SampleAnimations(sample) is null)
        {
            ScenarioReadResult? cached = null;
            bool ok = tab switch
            {
                Tab.Dialogue => _assets.TryGetCampaignSceneImmediate("map-19", 16, 6, 1, Map19DialogueFlags, out cached),
                Tab.Church => _assets.TryGetCampaignSceneImmediate("map-26", 4, 36, 1, Map26Flags, out cached),
                Tab.Battle or Tab.Inspect => _assets.TryGetCampaignSceneImmediate("map-57", 8, 18, 1, Battle01Flags, out cached),
                Tab.Members or Tab.Shop or Tab.Field or Tab.System =>
                    _assets.TryGetCampaignSceneImmediate("map-3", 8, 20, 1, GransealFlags, out cached),
                _ => false,
            };
            if (ok && cached is not null)
            {
                resolved = (new CachedPreviewScenarioSource(cached), "campaign", "unused", null, null);
                return true;
            }
            resolved = default;
            return false;
        }

        string authoredKey = $"{tab}:{sample}:{outcome}:{(explicitAuthoredPackage ? ArgValue(OS.GetCmdlineUserArgs(), "--authored-package") : "")}";
        if (Source(tab, sample, outcome) is { } authoredSource)
        {
            var cached = _assets.GetAuthoredScene(authoredKey, () => authoredSource);
            resolved = (new CachedPreviewScenarioSource(cached), "authored", "unused", null, null);
            return true;
        }
        resolved = (null, "authored", "unused", null, null);
        return true;
    }

    private async Task<(IScenarioSource? Source, string AssetMode, string CaravanMode, string? LegacySeed, string? CaravanError)>
        ResolveSceneSourceAsync(Tab tab, Sample sample, Outcome outcome)
    {
        if (tab == Tab.Ending)
        {
            var ending = await _assets.GetEndingSceneAsync(UseCampaignAssets);
            return (new CachedPreviewScenarioSource(ending), ending is ExplorationReadAccepted ? "campaign" : "unconfigured",
                "unused", null, null);
        }
        if (sample is Sample.Smith or Sample.SmithReady)
        {
            var smith = await _assets.GetSmithSceneAsync(UseCampaignAssets, sample == Sample.SmithReady);
            return (new CachedPreviewScenarioSource(smith), smith is ExplorationReadAccepted ? "campaign" : "unconfigured",
                "unused", null, null);
        }
        if (sample == Sample.Caravan)
        {
            var (result, mode, legacySeed, error) = await _assets.GetCaravanSceneAsync(_caravanStartPath);
            IScenarioSource? source = result is null ? null : new CachedPreviewScenarioSource(result);
            return (source, source is not null ? "campaign" : "legacy", mode, legacySeed, error);
        }
        if (tab == Tab.Witch)
            return (null, UseCampaignAssets ? "campaign" : "authored", "unused", null, null);

        bool explicitAuthoredPackage = OS.GetCmdlineUserArgs().Contains("--authored-package");
        if (UseCampaignAssets && !explicitAuthoredPackage)
        {
            Task<ScenarioReadResult?>? campaignTask = tab switch
            {
                Tab.Dialogue => _assets.GetCampaignSceneAsync("map-19", 16, 6, 1, Map19DialogueFlags),
                Tab.Church => _assets.GetCampaignSceneAsync("map-26", 4, 36, 1, Map26Flags),
                Tab.Battle or Tab.Inspect => _assets.GetCampaignSceneAsync("map-57", 8, 18, 1, Battle01Flags),
                Tab.Members or Tab.Shop or Tab.Field or Tab.System =>
                    _assets.GetCampaignSceneAsync("map-3", 8, 20, 1, GransealFlags),
                _ => null,
            };
            if (campaignTask is not null && await campaignTask is { } campaignResult)
                return (new CachedPreviewScenarioSource(campaignResult), "campaign", "unused", null, null);
        }

        string authoredKey = $"{tab}:{sample}:{outcome}:{(explicitAuthoredPackage ? ArgValue(OS.GetCmdlineUserArgs(), "--authored-package") : "")}";
        if (Source(tab, sample, outcome) is { } authoredSource)
        {
            var cached = _assets.GetAuthoredScene(authoredKey, () => authoredSource);
            return (new CachedPreviewScenarioSource(cached), "authored", "unused", null, null);
        }
        return (null, "authored", "unused", null, null);
    }

    public override void _Process(double delta)
    {
        if (_host?.PreviewSettings is { } settings) _settings = settings;
        if (_sample == Sample.FairyTrial) _host?.RefreshTrialPreview(_presentedLanguage != _settings.Language);
        if (_entry is { } entry && (_host?.AdvancePreviewMode(entry) == true || Time.GetTicksMsec() >= _entryDeadline))
            _entry = null;
        if (_presentedLanguage != _settings.Language || _presentedGraphicsMode != _settings.GraphicsMode ||
            _presentedParadigm != (_host?.PreviewParadigm ?? _inputParadigm) ||
            _presentedMotion != _settings.ReducedFlash ||
            _presentedPreloadReady != _assets.CampaignReady ||
            _menuOpen != (_host?.PreviewSystemVisible == true)) PaintToolbar();
    }

    public override void _Input(InputEvent input)
    {
        if (ToolbarPopupOpen) return;
        if (input is InputEventKey { Pressed: true, Echo: false, Keycode: >= Key.F1 and <= Key.F10 } shortcut)
        {
            var tab = (Tab)((int)shortcut.Keycode - (int)Key.F1);
            SelectTab(tab, Sample.Default, allowSystemOverlay: tab == Tab.System);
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
