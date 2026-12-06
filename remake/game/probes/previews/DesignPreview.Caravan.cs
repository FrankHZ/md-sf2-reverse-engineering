using System.Text.Json;
using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.GodotAdapter.Input;

namespace Sf2.Remake.GodotAdapter;

internal enum PreviewEntryMode
{
    Party,
    Prepare,
    Shop,
    Church,
    Caravan,
    DialogueReading,
    DialogueChoice,
    FieldMenu,
    Battle,
    Inspection,
    Outcome,
    System,
    Settings,
}

public sealed partial class GameRoot
{
    private static readonly string[] CampaignPreviewRoles =
    [
        "SF2_PRIVATE_EXPLORATION_CONTENT",
        "SF2_PRIVATE_BATTLE01_DATA",
        "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN",
        "SF2_PRIVATE_STATIC_DATA",
        "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD",
    ];

    private static readonly string[] OpeningInputRoles =
    [
        "SF2_PRIVATE_BATTLE01_DATA",
        "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN",
        "SF2_PRIVATE_STATIC_DATA",
        "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD",
    ];

    private bool _previewFieldInteracted;
    private WaitToken? _previewConfirmedWait;
    private bool _previewPrepareOpened;
    private bool _previewBattleSkipped;

    internal static bool HasRegisteredCampaignRoles() =>
        CampaignPreviewRoles.All(role =>
            System.Environment.GetEnvironmentVariable(role) is { Length: > 0 } path &&
            Path.IsPathFullyQualified(path) && File.Exists(path));

    // When launched directly from Godot with SF2_SHARED_INPUT_ROOT set (and without --authored-only),
    // populate missing role paths from the tracked selection.json so all preview scenes get real assets.
    internal static void TryPopulateRegisteredSelectionFromSharedRoot()
    {
        if (HasRegisteredCampaignRoles()) return;
        string? shared = System.Environment.GetEnvironmentVariable("SF2_SHARED_INPUT_ROOT");
        if (string.IsNullOrWhiteSpace(shared) || !Path.IsPathFullyQualified(shared) || !Directory.Exists(shared))
            return;
        string selectionPath = ProjectSettings.GlobalizePath("res://../docs/content/metadata/selection.json");
        if (!File.Exists(selectionPath)) return;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllBytes(selectionPath));
            var root = doc.RootElement;
            string gameplay = Path.Combine(shared, root.GetProperty("gameplay").GetString()!);
            string entry = Path.Combine(shared, root.GetProperty("entry").GetString()!, "entry.json");
            string opening = Path.Combine(shared, root.GetProperty("opening").GetString()!, "opening", "opening.json");
            string catalog = Path.Combine(shared, root.GetProperty("display-catalog").GetString()!, "world.zh-CN.json");

            static void SetIfMissing(string key, string value)
            {
                if (string.IsNullOrWhiteSpace(System.Environment.GetEnvironmentVariable(key)) && File.Exists(value))
                    System.Environment.SetEnvironmentVariable(key, value);
            }

            SetIfMissing("SF2_PRIVATE_EXPLORATION_CONTENT", Path.Combine(gameplay, "world.json"));
            SetIfMissing("SF2_PRIVATE_BATTLE_SCENE_CONTENT", Path.Combine(gameplay, "main-scenes.json"));
            SetIfMissing("SF2_PRIVATE_ENTRY_CONTENT", entry);
            SetIfMissing("SF2_ENTRY_DISPLAY_CATALOG", Path.Combine(Path.GetDirectoryName(entry)!, "entry.zh-CN.json"));
            SetIfMissing("SF2_PRIVATE_OPENING_CONTENT", opening);
            SetIfMissing("SF2_DISPLAY_CATALOG", catalog);
            foreach (string role in OpeningInputRoles)
                SetIfMissing(role, Path.Combine(gameplay, "opening-inputs", role + ".json"));
        }
        catch (Exception)
        {
            // Keep explicit env/fallback resolution authoritative if selection.json is absent or unreadable.
        }
    }

    private static string EnvRequired(string role) => System.Environment.GetEnvironmentVariable(role)!;
    private static string? EnvOptional(string role) =>
        System.Environment.GetEnvironmentVariable(role) is { Length: > 0 } value ? value : null;

    private static string WritePreviewStartFile(string id, string json)
    {
        string dir = ProjectSettings.GlobalizePath("user://design-preview/starts");
        Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, id + ".json");
        File.WriteAllText(path, json);
        return path;
    }

    internal static IScenarioSource? ResolveCampaignFieldStart(string id, string startJson)
    {
        if (!HasRegisteredCampaignRoles()) return null;
        string path = WritePreviewStartFile(id, startJson);
        return PrivateExplorationReader.CampaignStart(
            EnvRequired("SF2_PRIVATE_EXPLORATION_CONTENT"),
            path,
            EnvRequired("SF2_PRIVATE_BATTLE01_DATA"),
            EnvRequired("SF2_PRIVATE_BATTLE01_SCENE"),
            EnvRequired("SF2_PRIVATE_BATTLE01_TERRAIN"),
            EnvRequired("SF2_PRIVATE_STATIC_DATA"),
            EnvRequired("SF2_PRIVATE_ENEMY_DATA"),
            EnvRequired("SF2_PRIVATE_ENEMY_GOLD"),
            EnvOptional("SF2_PRIVATE_BATTLE_SCENE_CONTENT"));
    }

    internal static IScenarioSource? ResolveCampaignBattle01()
    {
        const string battle01MapStart = """
            {
              "formatVersion": 1,
              "controlledBoundary": "Dedicated DesignPreview real-asset Battle01 Granseal Tower entry.",
              "start": {
                "map": "map-57",
                "player": "entity-0",
                "position": { "x": 8, "y": 18 },
                "facing": 1,
                "speed": 32,
                "flags": [0, 1, 2, 32, 33, 34, 401, 451],
                "textSettings": { "messageSpeed": 3, "mouthControl": 0, "viewSpeed": 0 }
              }
            }
            """;
        return ResolveCampaignFieldStart("map57-battle01", battle01MapStart);
    }

    internal static (IScenarioSource? Source, string Mode, string? LegacySeed, string? Error) ResolveCaravanPreview(string? explicitStartPath)
    {
        string? startPath = explicitStartPath;
        if (string.IsNullOrWhiteSpace(startPath))
        {
            string envStart = System.Environment.GetEnvironmentVariable("SF2_CARAVAN_PREVIEW_START") ?? "";
            startPath = string.IsNullOrWhiteSpace(envStart)
                ? ProjectSettings.GlobalizePath("res://probes/previews/caravan-map26-start.json")
                : envStart;
        }

        if (HasRegisteredCampaignRoles())
        {
            if (!Path.IsPathFullyQualified(startPath) || !File.Exists(startPath))
                return (null, "missing-start", null, $"Caravan preview start file not found: {startPath}");

            var source = PrivateExplorationReader.CampaignStart(
                EnvRequired("SF2_PRIVATE_EXPLORATION_CONTENT"),
                startPath,
                EnvRequired("SF2_PRIVATE_BATTLE01_DATA"),
                EnvRequired("SF2_PRIVATE_BATTLE01_SCENE"),
                EnvRequired("SF2_PRIVATE_BATTLE01_TERRAIN"),
                EnvRequired("SF2_PRIVATE_STATIC_DATA"),
                EnvRequired("SF2_PRIVATE_ENEMY_DATA"),
                EnvRequired("SF2_PRIVATE_ENEMY_GOLD"),
                EnvOptional("SF2_PRIVATE_BATTLE_SCENE_CONTENT"));
            return (source, "campaign-selection", null, null);
        }

        string? legacySeed = System.Environment.GetEnvironmentVariable("SF2_CARAVAN_PREVIEW_SEED");
        if (!string.IsNullOrWhiteSpace(legacySeed) && Path.IsPathFullyQualified(legacySeed))
            return (null, "legacy-seed", legacySeed, null);

        return (null, "unconfigured", null,
            "Load the registered campaign media selection (e.g. via remake/game/probes/previews/launch_preview.py --tab caravan) or set SF2_CARAVAN_PREVIEW_SEED.");
    }

    internal void LoadCaravanPreview(string? legacySeed = null, string? error = null)
    {
        if (!string.IsNullOrWhiteSpace(error))
        {
            Fail(new(SessionFailureKind.ContentError, "caravan-preview-config", "SF2_PRIVATE_EXPLORATION_CONTENT", error));
            return;
        }
        var seed = legacySeed ?? System.Environment.GetEnvironmentVariable("SF2_CARAVAN_PREVIEW_SEED");
        if (seed is null || !Path.IsPathFullyQualified(seed))
        {
            Fail(new(SessionFailureKind.ContentError, "caravan-preview-seed", "SF2_CARAVAN_PREVIEW_SEED",
                "Load the registered campaign media selection or select an absolute Caravan approach save."));
            return;
        }

        // Continue reads the seed afresh. The restored field admits Talk through normal input.
        _seedFile = seed;
        ShowContinue(loadSeed: true);
    }

    internal void ResetPreviewEntryDriver()
    {
        _previewFieldInteracted = false;
        _previewConfirmedWait = null;
        _previewPrepareOpened = false;
        _previewBattleSkipped = false;
    }

    internal bool AdvancePreviewMode(PreviewEntryMode mode)
    {
        if (_input is null || _session is null) return _entry is not null;
        if (_input.GameplayHeld || !GetWindow().HasFocus()) return false;

        switch (mode)
        {
            case PreviewEntryMode.Party:
                return AdvancePreviewEntry(PreviewEntry.Party);
            case PreviewEntryMode.FieldMenu:
                return AdvancePreviewEntry(PreviewEntry.FieldMenu);
            case PreviewEntryMode.Battle:
                if (_battle is null) return false;
                if (_battle.StartupError is not null || _session.Current.Selection is not null) return true;
                if (!_previewBattleSkipped)
                {
                    _previewBattleSkipped = true;
                    _battle.HandleAction(GameAction.Cancel);
                }
                return false;
            case PreviewEntryMode.Inspection:
                if (_battle is null) return false;
                if (_battle.StartupError is not null) return true;
                if (_session.Current.Selection is null)
                {
                    if (!_previewBattleSkipped)
                    {
                        _previewBattleSkipped = true;
                        _battle.HandleAction(GameAction.Cancel);
                    }
                    return false;
                }
                return _battle.EnterInspection();
            case PreviewEntryMode.Outcome:
                return AdvancePreviewEntry(PreviewEntry.Outcome);
            case PreviewEntryMode.System:
                return AdvancePreviewEntry(PreviewEntry.System);
            case PreviewEntryMode.Settings:
                if (_settings is not null) return true;
                if (_systemMenu is null)
                {
                    OpenPreviewSystemMenu();
                    return false;
                }
                if (_systemMenu.Visible)
                {
                    ShowSettings();
                    return _settings is not null;
                }
                return false;
            case PreviewEntryMode.Prepare:
                if (_exploration is not { } prepField || !prepField.IsVisibleInTree()) return true;
                if (prepField.FindChild("FieldActions", true, false) is Control actions && actions.IsVisibleInTree())
                    return true;
                if (!prepField.PartyMenuOpen)
                {
                    prepField.OpenPreviewFieldMenu(true);
                    return false;
                }
                if (!_previewPrepareOpened)
                {
                    _previewPrepareOpened = prepField.HandleAction(GameAction.Confirm);
                }
                return false;
            case PreviewEntryMode.DialogueReading:
                if (_exploration is not { } readField || !readField.IsVisibleInTree()) return true;
                if (_session.Current.Story.Wait is DialogueWait or FieldTextWait or W1TextWait or ChoiceWait) return true;
                if (readField.CanOpenHostMenu && _session.Current.HasSettledFieldEntry &&
                    !_previewFieldInteracted && _session.QueryExplorationInteraction() is not null)
                {
                    _previewFieldInteracted = readField.HandleAction(GameAction.Confirm);
                }
                return false;
            case PreviewEntryMode.DialogueChoice:
                if (_exploration is not { } dlgField || !dlgField.IsVisibleInTree()) return true;
                if (_session.Current.Story.Wait is ChoiceWait) return true;
                if (_session.Current.Story.Wait is DialogueWait or FieldTextWait or W1TextWait)
                {
                    var wait = _session.Current.Story.Wait;
                    if (_session.Current.CanWaitForText || wait is FieldTextWait or W1TextWait)
                    {
                        if (_previewConfirmedWait != wait.Token || _session.Current.Story.Typewriting)
                        {
                            _previewConfirmedWait = wait.Token;
                            dlgField.HandleAction(GameAction.Confirm);
                        }
                    }
                    return false;
                }
                if (dlgField.CanOpenHostMenu && _session.Current.HasSettledFieldEntry &&
                    !_previewFieldInteracted && _session.QueryExplorationInteraction() is not null)
                {
                    _previewFieldInteracted = dlgField.HandleAction(GameAction.Confirm);
                }
                return false;
            case PreviewEntryMode.Shop:
            case PreviewEntryMode.Church:
            case PreviewEntryMode.Caravan:
                return AdvanceServiceCaller(mode);
            default:
                return true;
        }
    }

    private bool AdvanceServiceCaller(PreviewEntryMode mode)
    {
        if (_entry is not null || _settings is not null || _slots is not null || _systemMenu is not null) return true;
        if (_exploration is not { } field || !field.IsVisibleInTree()) return true;
        var wait = _session!.Current.Story.Wait;
        if (mode == PreviewEntryMode.Shop && wait is ShopWait) return true;
        if (mode == PreviewEntryMode.Church && wait is ChurchWait) return true;
        if (mode == PreviewEntryMode.Caravan && wait is CaravanWait) return true;

        if (wait is ShopWait or ChurchWait or CaravanWait)
        {
            field.HandleAction(GameAction.Cancel);
            return false;
        }
        if (field.PartyMenuOpen)
        {
            field.HandleAction(GameAction.Cancel);
            return false;
        }
        if (wait is FieldTextWait or DialogueWait or W1TextWait)
        {
            if (_previewConfirmedWait != wait.Token || _session.Current.Story.Typewriting || _session.Current.CanWaitForText)
            {
                _previewConfirmedWait = wait.Token;
                field.HandleAction(GameAction.Confirm);
            }
            return false;
        }
        if (!field.CanOpenHostMenu || !_session.Current.HasSettledFieldEntry) return false;
        if (!_previewFieldInteracted && _session.QueryExplorationInteraction() is not null)
        {
            _previewFieldInteracted = field.HandleAction(GameAction.Confirm);
        }
        return false;
    }
}
