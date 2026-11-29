using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Domain.Maps;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class LayeredFieldSaveTests
{
    [Fact]
    public void NormalVisitRebuildReadsSecondaryCollisionAndReturnsThroughThePrimaryMarker()
    {
        var (definition, data) = Fixture(255, 0, 30);
        var session = Assert.IsType<SessionStarted>(GameSession.Start(definition, data)).Session;
        var east = new Move(ExplorationDirection.East);
        var onSecondary = FieldVisitSnapshotTests.Perform(session, session.Current, east);
        Assert.Equal((byte)2, onSecondary.Exploration!.PlayerEntity.Motion.Layer);
        var detached = FieldVisitSnapshotTests.Rebuild(session, onSecondary);
        foreach (var before in new[] { onSecondary, detached })
        {
            var blocked = FieldVisitSnapshotTests.Perform(session, before, new Move(ExplorationDirection.North));
            Assert.Equal(new MapPosition(5, 4), blocked.Exploration!.PlayerEntity.Position);
            var landing = FieldVisitSnapshotTests.Perform(session, blocked, east);
            var primary = FieldVisitSnapshotTests.Perform(session, landing, east);
            Assert.Equal(new MapPosition(7, 3), primary.Exploration!.PlayerEntity.Position);
            Assert.Equal((byte)0, primary.Exploration.PlayerEntity.Motion.Layer);
        }
    }

    private static (ScenarioDefinition, ExplorationStartInput) Fixture(int plane, int ox, int oy)
    {
        var (original, data) = OpeningFixture.Create(true);
        var words = new ushort[4096];
        words[4 * 64 + 5] = 0x2000;
        words[3 * 64 + 6] = 0xC000;
        words[(4 + oy) * 64 + 5 + ox] = 0x8000;
        words[(3 + oy) * 64 + 6 + ox] = 0x8000;
        words[(3 + oy) * 64 + 7 + ox] = 0x2400;
        words[(3 + oy) * 64 + 5 + ox] = words[(2 + oy) * 64 + 6 + ox] = 0xC000;
        var old = original.Exploration!;
        var map = old.Maps[new("map-22")];
        var layered = new ExplorationMapDefinition(map.Map, new(words), map.Traversal, map.Entities, map.Events,
            onLoad: map.OnLoad, population: map.Population, entryFlags: map.EntryFlags, basePalette: map.BasePalette,
            viewAreas: [new(0, 0, 63, 63, plane == 0 ? ox : 0, plane == 0 ? oy : 0,
                plane == 0 ? 0 : ox, plane == 0 ? 0 : oy, 256, 256, 256, 256, 0, 0, 0, 0, plane)]);
        var visuals = old.Visuals! with
        {
            Sprites = new[] { 0, 1 }.ToDictionary(id => id, id => new ExplorationSpriteVisual(id, [], null, 0)),
        };
        var world = new ExplorationDefinition(old.Maps.Values.Select(m => m.Map == map.Map ? layered : m),
            old.Programs.Values, provenance: old.Provenance, partyFlags: old.PartyFlags, visuals: visuals);
        var definition = new ScenarioDefinition(original.Package, original.Encounters.Values, exploration: world)
            { SaveRecipeRevision = original.SaveRecipeRevision };
        return (definition, OpeningFixture.At(data, map.Map, new(4, 4), 0, flags: [.. data.Flags, 776]));
    }
}
