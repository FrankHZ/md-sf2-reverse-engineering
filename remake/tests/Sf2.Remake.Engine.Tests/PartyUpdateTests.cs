using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class PartyUpdateTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RestoringOneResourceAndReturningToTheFieldPreservesTheRestOfTheParty(bool hp)
    {
        var (basis, start) = OpeningFixture.Create(joined: true);
        var world = basis.Exploration!;
        var definition = new ScenarioDefinition(basis.Package, basis.Encounters.Values, exploration: new(
            world.Maps.Values, [new("restore", [new WriteFlag(33, false), new RestoreMemberResource(1, hp), new EndProgram()])],
            provenance: world.Provenance, partyFlags: world.PartyFlags, visuals: world.Visuals));
        var leader = start.Party.Actors[0];
        var reserve = start.Party.Actors[1] with { Hp = 0 };
        var party = start.Party.WithResources([leader, reserve], start.Party.Gold);
        var input = new ExplorationStartInput(start.Map, start.Player, start.Position, start.Facing, start.Speed,
            start.Flags, party, new("restore", 0), display: start.Display, textSettings: start.TextSettings);

        var session = Assert.IsType<SessionStarted>(GameSession.Start(definition, input)).Session;
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Equal(start.Flags.Except([33]).Order(), session.Current.Story.Flags);
        var after = session.Current.Exploration!.Party;
        Assert.Equal(leader.Actor, Assert.Single(after.ActiveAllies!));
        var expected = hp ? reserve with { Hp = reserve.Progress!.MaxHp } : reserve with { Mp = reserve.Progress!.MaxMp };
        Assert.Equal(new[] { leader, expected }, after.Actors);
        Assert.Equal(party.Gold, after.Gold);
        Assert.Equal(party.MainSeed, after.MainSeed);
        Assert.Equal(party.ThinkingSeed, after.ThinkingSeed);
        Assert.Same(party.ItemCustody, after.ItemCustody);
        Assert.Same(party.NewBattle, after.NewBattle);
    }
}
