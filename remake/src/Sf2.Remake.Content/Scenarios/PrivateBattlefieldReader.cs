using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

internal static class PrivateBattlefieldReader
{
    internal static (BattlefieldPresentation Field, BattleStoryDefinition? Story) Read(string path, BattleDefinition battle, BattleSceneDefinition scenes)
    {
        Require(Path.IsPathFullyQualified(path), "battlefield-content-selection", "battlefield");
        byte[] bytes;
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            Require(stream.Length is > 0 and <= 2 * 1024 * 1024, "document-size", "battlefield");
            bytes = new byte[(int)stream.Length];
            stream.ReadExactly(bytes);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new AdmissionIssue(new(SessionFailureKind.ContentError,
                "battlefield-content-unavailable", "battlefield", "Battlefield content is unavailable."));
        }

        using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 16 });
        var root = document.RootElement;
        ObjectOptional(root, "battlefield", "battleStory", "version", "encounter", "map", "presentation");
        _ = Number(root, "version", 1, 1);
        Require(Id(root, "encounter") == battle.Encounter, "battlefield-encounter", "battlefield.encounter");
        var row = root.GetProperty("map");
        ObjectOptional(row, "battlefield.map", "layoutEvents", "id", "layout", "areas");
        var id = new MapId(Id(row, "id"));
        Require(battle.SourceMapRegion?.Map == id, "battlefield-map", "battlefield.map.id");
        var geometry = ExplorationMapGeometryReader.Read(row);
        var origin = battle.SourceMapRegion!.Origin;
        var layout = row.GetProperty("layout");
        Require(origin.Y + battle.Height <= layout.GetArrayLength() && origin.X + battle.Width <= layout[0].GetArrayLength(),
            "battlefield-map-layout", "battlefield.map.layout");
        Require(geometry.Traversal.SelectActiveArea(origin) is not null,
            "battlefield-map-area", "battlefield.map.areas");

        var presentation = root.GetProperty("presentation");
        Object(presentation, "battlefield.presentation", "maps", "sprites", "portraits");
        var visuals = ExplorationAssetReader.Read(presentation);
        Require(visuals.Maps.Count == 1 && visuals.Maps.ContainsKey(id),
            "battlefield-map-visual", "battlefield.presentation.maps");

        var field = scenes.FieldDeath;
        Require(field is not null, "battlefield-field-sprites", "battleScenes.fieldDeath");
        foreach (var actor in battle.Deployments)
        {
            bool bound = actor.Faction == BattleFaction.Ally
                ? field!.AllySprites.TryGetValue(actor.Initialization?.AllyPartyMember ?? actor.ProcessingOrder, out int sprite)
                : field!.EnemySprites.TryGetValue(actor.Actor, out sprite);
            Require(bound && visuals.Sprites.ContainsKey(sprite),
                "battlefield-actor-visual", "battlefield.presentation.sprites");
        }
        Require((field!.Neutrals ?? []).All(neutral => visuals.Sprites.ContainsKey(neutral.Sprite)),
            "battlefield-neutral-visual", "battlefield.presentation.sprites");

        var story = root.TryGetProperty("battleStory", out _) ? BattleStoryReader.Read(root, [battle]) : null;
        return (new(new(id, geometry.Layout, geometry.Traversal, [], [],
            layoutEvents: row.TryGetProperty("layoutEvents", out var events) ? ExplorationContentReader.ReadLayoutEvents(events) : null,
            overlays: geometry.Overlays, viewAreas: geometry.Views), visuals), story);
    }
}
