using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

internal static class PrivateBattlefieldReader
{
    internal static BattlefieldPresentation Read(string path, BattleDefinition battle, BattleSceneDefinition scenes)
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
        Object(root, "battlefield", "version", "encounter", "map", "presentation");
        _ = Number(root, "version", 1, 1);
        Require(Id(root, "encounter") == battle.Encounter, "battlefield-encounter", "battlefield.encounter");
        var row = root.GetProperty("map");
        Object(row, "battlefield.map", "id", "layout", "areas");
        var id = new MapId(Id(row, "id"));
        Require(battle.SourceMapRegion?.Map == id, "battlefield-map", "battlefield.map.id");
        var geometry = ExplorationMapGeometryReader.Read(row);
        var origin = battle.SourceMapRegion!.Origin;
        var corner = new MapPosition(origin.X + battle.Width - 1, origin.Y + battle.Height - 1);
        Require(geometry.Traversal.SelectActiveArea(origin)?.Area.Contains(corner) == true,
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

        return new(new(id, geometry.Layout, geometry.Traversal, [], [],
            overlays: geometry.Overlays, viewAreas: geometry.Views), visuals);
    }
}
