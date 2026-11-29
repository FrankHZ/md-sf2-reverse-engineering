using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Gameplay.Sf2;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class Map3SaveSetupTests
{
    [Fact]
    public void SettledGransealKeepsTheSavedTileSeparateFromThePublishedChurchRefuge()
    {
        var session = StartSettledGranseal(includeChurch: true);
        var before = session.Current;
        var ordinary = session.CaptureFieldSnapshot(before.SessionId, before.Revision);
        Assert.Null(ordinary.Error);
        Assert.Equal("map-16", ordinary.Data!.Snapshot.Registers.EgressMap.Value);
        Assert.DoesNotContain(399, ordinary.Data.Snapshot.Registers.Flags);

        var offer = session.QueryFieldSnapshot(church: true);
        Assert.True(offer.Allowed, offer.Error);
        Assert.Equal(new MapPosition(31, 13), offer.Landing!.Position);
        var recorded = session.RecordChurchSnapshot(offer.SessionId, offer.Revision, _ => true);
        Assert.Null(recorded.Error);
        Assert.Equal(ordinary.Data.Landing, recorded.Data!.Landing);
        Assert.Equal("map-3", recorded.Data.Snapshot.Registers.EgressMap.Value);
        Assert.Contains(399, session.Current.Story.Flags);
        Assert.Equal(new FieldReturnAnchor(new("map-3"), new(32, 13), 1),
            Sf2OutcomeReturnPolicy.FindEgress(session.Definition, session.Current.Story.EgressMap!));
        var resumed = Assert.IsType<SessionStarted>(GameSession.RestoreField(session.Definition, recorded.Data, session.Rules)).Session;
        Assert.Equal(offer.Landing.Position, resumed.Current.Exploration!.PlayerEntity.Position);
        Assert.True(resumed.Current.CanWaitAtInput);
    }

    [Fact]
    public void SettledGransealCanSaveWithoutTheChurchBinding()
    {
        var session = StartSettledGranseal(includeChurch: false);
        var before = session.Current;
        Assert.Equal("save-location-unavailable", session.QueryFieldSnapshot(church: true).Error);
        Assert.Equal("save-location-unavailable", session.RecordChurchSnapshot(before.SessionId, before.Revision,
            _ => throw new InvalidOperationException("Unbound Record reached publication")).Error);
        Assert.Same(before, session.Current);
        Assert.True(session.QueryFieldSnapshot().Allowed);
    }

    private static GameSession StartSettledGranseal(bool includeChurch)
    {
        var (basis, input) = OpeningFixture.Create(joined: true);
        var old = basis.Exploration!;
        var source = old.Maps[new("map-3")];
        var population = source.Population!;
        var map = new ExplorationMapDefinition(source.Map, source.Layout, source.Traversal, source.Entities, source.Events,
            population: population, basePalette: source.BasePalette, viewAreas: source.ViewAreas,
            setup: new(new("ms-map3"), [new(new("506"), new("ms-map3-flag506"))]),
            setups: [new(new("ms-map3-flag506"), [], [], null, null, population)])
            { ChurchSavepoint = includeChurch ? source.ChurchSavepoint : null };
        static ExplorationMapDefinition Refuge(ExplorationMapDefinition map) =>
            new(map.Map, map.Layout, map.Traversal, [], [], basePalette: map.BasePalette, viewAreas: map.ViewAreas)
            { ChurchSavepoint = new(map.Map, new(4, 5), 3) };
        var definition = new ScenarioDefinition(basis.Package, basis.Encounters.Values, exploration:
            new(old.Maps.Values.Select(row => row.Map == map.Map ? map : row.Map.Value == "map-57" ? Refuge(row) : row), [], provenance: old.Provenance,
                partyFlags: old.PartyFlags, visuals: old.Visuals))
            { SaveRecipeRevision = basis.SaveRecipeRevision, DefeatFallback = (new("map-16"), new("map-57")) };
        var start = OpeningFixture.At(input, map.Map, new(31, 13), 2, flags: [.. input.Flags, 506], egress: new("map-16"));
        return Assert.IsType<SessionStarted>(GameSession.Start(definition, start, RuleCompositions.Sf2())).Session;
    }
}
