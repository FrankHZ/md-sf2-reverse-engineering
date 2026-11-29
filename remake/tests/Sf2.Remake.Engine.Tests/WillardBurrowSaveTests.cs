using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Domain.Maps;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class WillardBurrowSaveTests
{
    [Theory]
    [InlineData(false, false, 2, 7, 1)]
    [InlineData(false, true, 30, 8, 0)]
    [InlineData(true, false, 42, 21, 3)]
    [InlineData(true, true, 20, 3, 2)]
    public void ColdRestorePreservesIndependentFlagsAndSelectsPopulation(bool complete, bool confronted,
        int x, int y, byte facing)
    {
        var (basis, data) = OpeningFixture.Create();
        var world = basis.Exploration!;
        var source = world.Maps[new("map-57")];
        var cave = new ExplorationMapDefinition(new("map-27"), source.Layout, source.Traversal,
            [new(new("entity-128"), new(43, 20), 2, 32, Sprite: 79),
             new(new("entity-129"), new(43, 21), 2, 32, Sprite: 154),
             new(new("entity-130"), new(43, 22), 2, 32, Sprite: 79)], [],
            onLoad: source.OnLoad, population: source.Population,
            setup: new(new("ordinary"), [new(new("523"), new("empty"))]),
            setups: [new(new("empty"), [], [], source.OnLoad, null, source.Population!)],
            basePalette: source.BasePalette, viewAreas: source.ViewAreas);
        var definition = new ScenarioDefinition(basis.Package, basis.Encounters.Values,
            exploration: new(world.Maps.Values.Append(cave), world.Programs.Values,
                provenance: world.Provenance, partyFlags: world.PartyFlags, visuals: world.Visuals! with { Maps = world.Visuals.Maps.Append(new(cave.Map, world.Visuals.Maps[source.Map] with { Map = cave.Map })).ToDictionary() }))
            { SaveRecipeRevision = basis.SaveRecipeRevision };
        var flags = data.Flags.Concat(complete ? new[] { 523 } : new[] { 423 })
            .Concat(confronted ? new[] { 781, 473, 519 } : []).ToArray();
        var start = OpeningFixture.At(data, cave.Map, new(x, y), facing, flags);
        var initial = Assert.IsType<SessionStarted>(GameSession.Start(definition, start, RuleCompositions.Sf2())).Session;
        var capture = initial.CaptureFieldSnapshot(initial.Current.SessionId, initial.Current.Revision);
        Assert.Null(capture.Error);
        var session = Assert.IsType<SessionStarted>(GameSession.RestoreField(definition, capture.Data!, initial.Rules)).Session;
        var field = session.Current.Exploration!;
        Assert.Equal(new MapPosition(x, y), field.PlayerEntity.Position);
        Assert.Equal(facing, field.PlayerEntity.Motion.Facing);
        Assert.Equal(!complete, field.AllEntities.Any(entity => entity.Entity.Value == "entity-129"));
        Assert.True(field.TryResolveEntity(new("entity-129"), out var lookup));
        Assert.Equal(complete ? field.PlayerEntity.Slot : 2, lookup.Slot);
        Assert.Equal(flags.Order(), session.Current.Story.Flags.Order());
        Assert.DoesNotContain(999, session.Current.Story.Flags);
        Assert.Equal(data.Party.ItemCustody!.Depot, field.Party.ItemCustody!.Depot);
    }
}
