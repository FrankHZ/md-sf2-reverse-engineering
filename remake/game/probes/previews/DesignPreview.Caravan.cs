using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Content.Scenarios;

namespace Sf2.Remake.GodotAdapter;

public sealed partial class GameRoot
{
    private static readonly string[] CampaignCaravanRoles =
    [
        "SF2_PRIVATE_EXPLORATION_CONTENT",
        "SF2_PRIVATE_BATTLE01_DATA",
        "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN",
        "SF2_PRIVATE_STATIC_DATA",
        "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD",
    ];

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

        bool hasCampaign = CampaignCaravanRoles.All(role =>
            System.Environment.GetEnvironmentVariable(role) is { Length: > 0 } path && Path.IsPathFullyQualified(path));
        if (hasCampaign)
        {
            if (!Path.IsPathFullyQualified(startPath) || !File.Exists(startPath))
                return (null, "missing-start", null, $"Caravan preview start file not found: {startPath}");

            string Selected(string role) => System.Environment.GetEnvironmentVariable(role)!;
            string? Optional(string role) => System.Environment.GetEnvironmentVariable(role) is { Length: > 0 } value ? value : null;
            var source = PrivateExplorationReader.CampaignStart(
                Selected("SF2_PRIVATE_EXPLORATION_CONTENT"),
                startPath,
                Selected("SF2_PRIVATE_BATTLE01_DATA"),
                Selected("SF2_PRIVATE_BATTLE01_SCENE"),
                Selected("SF2_PRIVATE_BATTLE01_TERRAIN"),
                Selected("SF2_PRIVATE_STATIC_DATA"),
                Selected("SF2_PRIVATE_ENEMY_DATA"),
                Selected("SF2_PRIVATE_ENEMY_GOLD"),
                Optional("SF2_PRIVATE_BATTLE_SCENE_CONTENT"));
            return (source, "campaign-selection", null, null);
        }

        string? legacySeed = System.Environment.GetEnvironmentVariable("SF2_CARAVAN_PREVIEW_SEED");
        if (!string.IsNullOrWhiteSpace(legacySeed) && Path.IsPathFullyQualified(legacySeed))
            return (null, "legacy-seed", legacySeed, null);

        return (null, "unconfigured", null,
            "Load the registered campaign media selection (e.g. via remake/game/probes/previews/launch_preview.py --caravan) or set SF2_CARAVAN_PREVIEW_SEED.");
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
}
