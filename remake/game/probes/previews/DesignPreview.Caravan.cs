using System.Collections.Concurrent;
using System.Text.Json;
using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.GodotAdapter.Input;

namespace Sf2.Remake.GodotAdapter;

internal enum PreviewEntryMode
{
    Party,
    Prepare,
    Shop,
    Church,
    Caravan,
    Smith,
    DialogueReading,
    DialogueChoice,
    FieldMenu,
    Battle,
    Inspection,
    Outcome,
    System,
    Settings,
}

internal sealed class CachedPreviewScenarioSource(ScenarioReadResult result) : IScenarioSource
{
    public ScenarioReadResult Read() => result;
}

internal sealed partial class PreviewAssetPreloader
{
    private readonly ConcurrentDictionary<string, Task<ScenarioReadResult>> _authoredCache = new(StringComparer.Ordinal);
    private Task<ScenarioReadResult>? _campaignBaseTask;
    private Task<ScenarioReadResult>? _customCaravanTask;
    private string? _customCaravanPath;

    internal bool CampaignReady => _campaignBaseTask?.IsCompletedSuccessfully == true;
    internal bool CampaignLoading => _campaignBaseTask is { IsCompleted: false };
    internal int CampaignReadCount { get; private set; }

    internal void StartCampaignPreload()
    {
        if (_campaignBaseTask is not null || !GameRoot.HasRegisteredCampaignRoles()) return;
        EnsureMockSaveStorePath();
        CampaignReadCount++;
        var reader = GameRoot.CreateCampaignNewGameReader();
        _campaignBaseTask = Task.Run(() =>
        {
            var result = reader.Read();
            if (result is ExplorationReadAccepted accepted) SeedMockSaves(accepted);
            return result;
        });
    }

    internal async Task<ScenarioReadResult?> GetCampaignSceneAsync(
        string mapId, int x, int y, byte facing, int[] flags)
    {
        StartCampaignPreload();
        if (_campaignBaseTask is null) return null;
        var baseResult = await _campaignBaseTask;
        if (baseResult is not ExplorationReadAccepted accepted) return baseResult;
        return DeriveCampaignStart(accepted, mapId, x, y, facing, flags);
    }

    internal async Task<(ScenarioReadResult? Result, string Mode, string? LegacySeed, string? Error)>
        GetCaravanSceneAsync(string? explicitStartPath)
    {
        string? startPath = explicitStartPath;
        if (string.IsNullOrWhiteSpace(startPath))
        {
            string envStart = System.Environment.GetEnvironmentVariable("SF2_CARAVAN_PREVIEW_START") ?? "";
            startPath = string.IsNullOrWhiteSpace(envStart)
                ? ProjectSettings.GlobalizePath("res://probes/previews/caravan-map26-start.json")
                : envStart;
        }

        if (GameRoot.HasRegisteredCampaignRoles())
        {
            if (IsDefaultCaravanStart(startPath))
            {
                StartCampaignPreload();
                if (_campaignBaseTask is not null && await _campaignBaseTask is ExplorationReadAccepted accepted)
                    return (DeriveCaravanStart(accepted), "campaign-selection", null, null);
            }
            if (!Path.IsPathFullyQualified(startPath) || !File.Exists(startPath))
                return (null, "missing-start", null, $"Caravan preview start file not found: {startPath}");

            if (_customCaravanTask is null || !string.Equals(_customCaravanPath, startPath, StringComparison.OrdinalIgnoreCase))
            {
                _customCaravanPath = startPath;
                CampaignReadCount++;
                var reader = GameRoot.CreateCampaignReader(startPath);
                _customCaravanTask = Task.Run(reader.Read);
            }
            return (await _customCaravanTask, "campaign-selection", null, null);
        }

        string? legacySeed = System.Environment.GetEnvironmentVariable("SF2_CARAVAN_PREVIEW_SEED");
        if (!string.IsNullOrWhiteSpace(legacySeed) && Path.IsPathFullyQualified(legacySeed))
            return (null, "legacy-seed", legacySeed, null);

        return (null, "unconfigured", null,
            "Load the registered campaign media selection (e.g. via remake/game/probes/previews/launch_preview.py --tab caravan) or set SF2_CARAVAN_PREVIEW_SEED.");
    }

    internal ScenarioReadResult GetAuthoredScene(string key, Func<IScenarioSource> factory) =>
        _authoredCache.GetOrAdd(key, _ => Task.FromResult(factory().Read())).Result;

    internal bool TryGetCampaignSceneImmediate(
        string mapId, int x, int y, byte facing, int[] flags, out ScenarioReadResult? result)
    {
        result = null;
        if (_campaignBaseTask is not { IsCompletedSuccessfully: true }) return false;
        var baseResult = _campaignBaseTask.Result;
        result = baseResult is ExplorationReadAccepted accepted
            ? DeriveCampaignStart(accepted, mapId, x, y, facing, flags)
            : baseResult;
        return true;
    }

    internal bool TryGetCaravanSceneImmediate(
        string? explicitStartPath, out (ScenarioReadResult? Result, string Mode, string? LegacySeed, string? Error) resolved)
    {
        resolved = default;
        string? startPath = explicitStartPath;
        if (string.IsNullOrWhiteSpace(startPath))
        {
            string envStart = System.Environment.GetEnvironmentVariable("SF2_CARAVAN_PREVIEW_START") ?? "";
            startPath = string.IsNullOrWhiteSpace(envStart)
                ? ProjectSettings.GlobalizePath("res://probes/previews/caravan-map26-start.json")
                : envStart;
        }
        if (GameRoot.HasRegisteredCampaignRoles() &&
            _campaignBaseTask is { IsCompletedSuccessfully: true } &&
            IsDefaultCaravanStart(startPath) &&
            _campaignBaseTask.Result is ExplorationReadAccepted accepted)
        {
            resolved = (DeriveCaravanStart(accepted), "campaign-selection", null, null);
            return true;
        }
        return false;
    }

    private static bool IsDefaultCaravanStart(string? startPath) =>
        string.IsNullOrWhiteSpace(startPath) ||
        string.Equals(Path.GetFullPath(startPath),
            Path.GetFullPath(ProjectSettings.GlobalizePath("res://probes/previews/caravan-map26-start.json")),
            StringComparison.OrdinalIgnoreCase);

    private static ExplorationReadAccepted DeriveCaravanStart(ExplorationReadAccepted baseAccepted) =>
        DeriveCampaignStart(baseAccepted, "map-26", 11, 36, 1, Previews.DesignPreview.Map26Flags,
            textSettings: new(3, 0, 0));

    private static ExplorationReadAccepted DeriveCampaignStart(
        ExplorationReadAccepted baseAccepted, string mapName, int x, int y, byte facing, int[] flags,
        BattleStartInput? carried = null, ExplorationTextSettings? textSettings = null)
    {
        var definition = baseAccepted.Definition;
        var exploration = definition.Exploration!;
        var mapId = new MapId(mapName);
        var palette = exploration.Maps[mapId].BasePalette!;
        var display = new ExplorationDisplay(3, palette, palette, FullFadeVisibility.BaseRestored);
        var lists = MapPartyMembership.Rebuild(flags, exploration.PartyFlags!);
        var active = lists.Active.Select(member => new ActorRef($"ally-{member}")).ToArray();
        var baseParty = carried ?? baseAccepted.Start.Party;
        var party = new BattleStartInput(baseParty.Encounter, baseParty.Actors, baseParty.MainSeed,
            baseParty.ThinkingSeed, baseParty.Gold, baseParty.NewBattle, active, baseParty.ItemCustody);
        var start = new ExplorationStartInput(
            mapId,
            new EntityRef("entity-0"),
            new MapPosition(x, y),
            facing,
            32,
            flags,
            party,
            display: display,
            textSettings: textSettings ?? baseAccepted.Start.TextSettings,
            stepCounter: 0,
            egressMap: mapName == "map-19" ? new MapId("map-3") : mapId);
        return new ExplorationReadAccepted(definition, start);
    }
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

    internal static IScenarioSource CreateCampaignNewGameReader() =>
        new OpeningNewGameReader(
            EnvRequired("SF2_PRIVATE_EXPLORATION_CONTENT"),
            EnvRequired("SF2_PRIVATE_BATTLE01_DATA"),
            EnvRequired("SF2_PRIVATE_BATTLE01_SCENE"),
            EnvRequired("SF2_PRIVATE_BATTLE01_TERRAIN"),
            EnvRequired("SF2_PRIVATE_STATIC_DATA"),
            EnvRequired("SF2_PRIVATE_ENEMY_DATA"),
            EnvRequired("SF2_PRIVATE_ENEMY_GOLD"),
            123,
            456,
            EnvOptional("SF2_PRIVATE_BATTLE_SCENE_CONTENT"));

    internal static IScenarioSource CreateCampaignReader(string startPath) =>
        PrivateExplorationReader.CampaignStart(
            EnvRequired("SF2_PRIVATE_EXPLORATION_CONTENT"),
            startPath,
            EnvRequired("SF2_PRIVATE_BATTLE01_DATA"),
            EnvRequired("SF2_PRIVATE_BATTLE01_SCENE"),
            EnvRequired("SF2_PRIVATE_BATTLE01_TERRAIN"),
            EnvRequired("SF2_PRIVATE_STATIC_DATA"),
            EnvRequired("SF2_PRIVATE_ENEMY_DATA"),
            EnvRequired("SF2_PRIVATE_ENEMY_GOLD"),
            EnvOptional("SF2_PRIVATE_BATTLE_SCENE_CONTENT"));

    // When launched directly from Godot with SF2_SHARED_INPUT_ROOT set (and without --authored-only),
    // populate any missing role paths from the tracked selection.json so all preview scenes get real assets.
    internal static void TryPopulateRegisteredSelectionFromSharedRoot()
    {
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
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or
            KeyNotFoundException or InvalidOperationException or FormatException)
        {
            GD.PushWarning($"DesignPreview: skipped selection.json fallback ({selectionPath}): {error.GetType().Name}: {error.Message}");
        }
    }

    private static string EnvRequired(string role) => System.Environment.GetEnvironmentVariable(role)!;
    private static string? EnvOptional(string role) =>
        System.Environment.GetEnvironmentVariable(role) is { Length: > 0 } value ? value : null;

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

    internal bool PreviewSystemVisible => _systemMenu is { Visible: true };

    internal void EnableGroupedMagicPreview() => _battle?.EnableGroupedMagicPreview();

    internal bool TryReturnFromSettingsToSystemMenu()
    {
        if (_settings is null) return false;
        CloseSettings();
        return _systemMenu is { Visible: true };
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
                return AdvanceFieldMenuCaller(openParty: true);
            case PreviewEntryMode.FieldMenu:
                return AdvanceFieldMenuCaller(openParty: false);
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
                    AdvancePreviewEntry(PreviewEntry.System);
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
            case PreviewEntryMode.Smith:
                return AdvanceServiceCaller(mode);
            default:
                return true;
        }
    }

    private bool AdvanceFieldMenuCaller(bool openParty)
    {
        if (_entry is not null || _settings is not null || _slots is not null || _systemMenu is not null) return true;
        if (_exploration is not { } field || !field.IsVisibleInTree()) return true;
        var wait = _session!.Current.Story.Wait;
        if (wait is ShopWait or ChurchWait or CaravanWait)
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
        return field.OpenPreviewFieldMenu(openParty);
    }

    private bool AdvanceServiceCaller(PreviewEntryMode mode)
    {
        if (_entry is not null || _settings is not null || _slots is not null || _systemMenu is not null) return true;
        if (_exploration is not { } field || !field.IsVisibleInTree()) return true;
        var wait = _session!.Current.Story.Wait;
        if (mode == PreviewEntryMode.Shop && wait is ShopWait) return true;
        if (mode == PreviewEntryMode.Church && wait is ChurchWait) return true;
        if (mode == PreviewEntryMode.Caravan && wait is CaravanWait) return true;
        if (mode == PreviewEntryMode.Smith && wait is SmithWait) return true;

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
