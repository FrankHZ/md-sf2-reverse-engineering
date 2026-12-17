using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class EnemyTargetingSessionTests
{
    [Theory]
    [InlineData(false, EnemyTargeting.Ouch)]
    [InlineData(true, EnemyTargeting.Ouch)]
    [InlineData(false, EnemyTargeting.UsaNormal)]
    [InlineData(true, EnemyTargeting.Super)]
    public void OnlyNextBattleChangesAndEveryRejectionPreservesTheSnapshot(bool battle, EnemyTargeting choice)
    {
        var session = Start();
        var before = session.Current;
        var offer = session.QueryEnemyTargeting();
        Assert.True(offer.Allowed, offer.Error);
        Assert.Equal(battle ? EnemyTargeting.Normal : null, offer.ThisBattle);
        Assert.Equal(EnemyTargeting.Normal, offer.NextBattle);
        var apply = new CommandEnvelope(offer.SessionId, offer.Revision, offer.Actor, new SetEnemyTargeting(choice));
        Reject(apply with { SessionId = Guid.NewGuid() }, "stale-input");
        Reject(apply with { Actor = battle ? null : new ActorRef("wrong") }, "wrong-actor");
        foreach (var invalid in new[] { EnemyTargeting.Normal, EnemyTargeting.Focused, (EnemyTargeting)7 })
            Reject(apply with { Command = new SetEnemyTargeting(invalid) }, "enemy-targeting");
        var result = session.Submit(apply);
        Assert.Null(result.Failure);
        var after = session.Current;
        Assert.Equal(before.Revision + 1, after.Revision);
        Assert.Equal(before.ObservationSequence + 1, after.ObservationSequence);
        Assert.Equal("enemy-targeting-changed", Assert.Single(result.Observations).Kind);
        Assert.Equal(before.Story.SimulationTick, after.Story.SimulationTick);
        Assert.Equal(choice, session.QueryEnemyTargeting().NextBattle);
        if (battle)
        {
            Assert.Same(before.Active, after.Active);
            Assert.Equal(EnemyTargeting.Normal, session.QueryEnemyTargeting().ThisBattle);
            Assert.Equal(before.Story.FieldPlayer! with { NextEnemyTargeting = choice }, after.Story.FieldPlayer);
        }
        else
        {
            Assert.Same(before.Story, after.Story);
            var old = before.Exploration!.Party;
            var party = after.Exploration!.Party;
            Assert.Equal(old.NewBattle! with { EnemyTargeting = choice }, party.NewBattle);
            Assert.Equal((old.MainSeed, old.ThinkingSeed, old.Gold), (party.MainSeed, party.ThinkingSeed, party.Gold));
            Assert.Same(old.ItemCustody, party.ItemCustody);
            Assert.Equal(old.Actors, party.Actors);
        }
        Reject(apply, "stale-input");
        Assert.Empty(Accept(session, apply.Command).Observations);
        Assert.Same(after, session.Current);
        foreach (var legacy in new[] { EnemyTargeting.Normal, EnemyTargeting.Focused })
            Reject(apply with { Command = new SetEnemyTargeting(legacy), ExpectedRevision = after.Revision }, "enemy-targeting");
        Accept(session, new SetEnemyTargeting(EnemyTargeting.Hard));
        Assert.Equal(EnemyTargeting.Hard, session.QueryEnemyTargeting().NextBattle);
        if (battle)
        {
            Accept(session, new Move(ExplorationDirection.East));
            Assert.False(session.QueryEnemyTargeting().Allowed);
            Reject(apply with { ExpectedRevision = session.Current.Revision }, "enemy-targeting-busy");
        }

        GameSession Start()
        {
            if (!battle)
            {
                var (world, start) = OpeningFixture.Create();
                return Assert.IsType<SessionStarted>(GameSession.Start(world, start)).Session;
            }
            var (definition, current) = BattleSaveFixture.Create();
            return Assert.IsType<SessionStarted>(GameSession.RestoreBattle(definition,
                BattleSaveFixture.Capture(definition, current), RuleCompositions.Sf2())).Session;
        }

        void Reject(CommandEnvelope envelope, string code)
        {
            var prior = session.Current;
            var rejected = session.Submit(envelope);
            Assert.Equal(code, rejected.Failure!.Code);
            Assert.Empty(rejected.Observations);
            Assert.Same(prior, session.Current);
        }
    }
}
