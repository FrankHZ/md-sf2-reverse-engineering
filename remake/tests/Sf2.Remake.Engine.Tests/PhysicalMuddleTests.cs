using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class PhysicalMuddleTests
{
    private static readonly ActorRef Opener = new("mage"), Victim = new("priest"), Enemy = new("smoke");

    [Theory]
    [InlineData(0x100)]
    [InlineData(0x118)]
    public void SurvivingHitShowsConfusionThenWritesStatusAndChangesTheVictimsTurn(ushort status)
    {
        var session = StartYard(4, status);
        Assert.Equal(Opener, session.Current.Selection!.Actor);
        FinishMovement(session, Stay(session));
        var attack = Assert.IsType<BattleSceneState>(session.Current.BattleScene);
        Assert.Equal(Enemy, attack.Actor);
        Assert.Equal(Victim, attack.Target);
        Assert.Equal("physical-first", attack.ActionKind);
        var draws = attack.Action.ConstructionEffects.Where(e => e.Kind.StartsWith("rng-"));
        Assert.Equal(new[] { "rng-dodge", "rng-critical", "rng-spread-1", "rng-spread-2", "rng-double", "rng-counter" },
            draws.Select(e => e.Kind));
        Assert.Equal((ushort?)4, draws.Single(e => e.Kind == "rng-critical").RandomRange);
        Assert.Equal((ushort?)16, draws.Single(e => e.Kind == "rng-double").RandomRange);
        Assert.Equal(30, session.Current.Battle.GetActor(Victim).Hp);
        while (session.Current.BattleScene!.Phase != BattleScenePhase.ResultMessage)
        {
            Assert.NotEqual(BattleScenePhase.SpellCost, session.Current.BattleScene.Phase);
            Advance(session);
        }
        var result = session.Current.BattleScene;
        Assert.False(result.Critical);
        Assert.Equal(5, result.Amount);
        Assert.Equal(25, session.Current.Battle.GetActor(Victim).Hp);
        Assert.Equal(status, session.Current.Battle.GetActor(Victim).Status);
        Accept(session, new Acknowledge(result.Token));
        var notice = session.Current.BattleScene!;
        Assert.Equal(BattleScenePhase.MuddleMessage, notice.Phase);
        Assert.Equal(Victim, notice.Target);
        Assert.False(notice.RequiresAcknowledgement);
        Assert.Equal(status, session.Current.Battle.GetActor(Victim).Status);
        var write = Advance(session);
        var changed = Assert.Single(write.Observations, e => e.Kind == "muddle-inflicted");
        Assert.Equal((Victim, (long?)status, (long?)0x138), (changed.Actor, changed.Before, changed.After));
        Assert.Equal(0x138, session.Current.Battle.GetActor(Victim).Status);
        Assert.Equal(5, session.Current.Battle.GetActor(Enemy).Mp);
        Assert.Equal(20, session.Current.Battle.GetActor(Victim).Mp);

        var continued = FinishBattleScenes(session, write);
        var decision = Assert.Single(continued.Observations, e => e.Kind == "rng-muddle-self-guard");
        Assert.Equal((Victim, Victim), (decision.Actor, decision.Target));
        var recovery = Assert.Single(continued.Observations, e => e.Kind == "rng-muddle-expiry");
        Assert.Equal(Victim, recovery.Actor);
        Assert.Equal((ushort?)0x30, recovery.RandomRange);
        Assert.Equal(Opener, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [Theory]
    [InlineData(14u, 30, 30, "dodge")]
    [InlineData(0u, 30, 25, "hp")]
    [InlineData(4u, 1, 0, "hp")]
    public void DodgeFailedCriticalAndLethalHitSkipConfusion(uint seed, ushort hp, ushort remaining, string impact)
    {
        var session = StartYard(seed, hp: hp);
        var played = FinishBattleScenes(session, Stay(session));
        Assert.Contains(played.Observations, e => e.Kind == impact && e.Actor == Victim);
        Assert.DoesNotContain(played.Observations, e => e.Kind == "muddle-inflicted");
        var victim = session.Current.Battle.GetActor(Victim);
        Assert.Equal(remaining, victim.Hp);
        Assert.Equal(remaining == 0 ? 0 : 0x100, victim.Status);
    }

    [Fact]
    public void SecondHitCanConfuseAfterAnOrdinaryFirstHit()
    {
        var session = StartYard(20);
        FinishMovement(session, Stay(session));
        while (session.Current.BattleScene!.Phase != BattleScenePhase.MuddleMessage)
            Advance(session);
        var second = session.Current.BattleScene;
        Assert.Equal("physical-second", second.ActionKind);
        Assert.Equal(Victim, second.Target);
        Assert.Equal(20, session.Current.Battle.GetActor(Victim).Hp);
        Assert.Equal(0x100, session.Current.Battle.GetActor(Victim).Status);
        Advance(session);
        Assert.Equal(0x138, session.Current.Battle.GetActor(Victim).Status);
    }

    [Fact]
    public void ReaperCounterConfusesTheOriginalAttacker()
    {
        var session = StartYard(183, adjacentOpener: true);
        Accept(session, new Confirm());
        Accept(session, new ChooseAction(SessionAction.PhysicalAttack));
        Accept(session, new SelectTarget(Enemy));
        Accept(session, new Confirm());
        while (session.Current.BattleScene!.Phase != BattleScenePhase.MuddleMessage)
            Advance(session);
        var counter = session.Current.BattleScene;
        Assert.Equal("physical-counter", counter.ActionKind);
        Assert.Equal(Enemy, counter.Actor);
        Assert.Equal(Opener, counter.Target);
        Assert.Equal(2, counter.Amount);
        Assert.False(counter.Critical);
        Assert.Equal(28, session.Current.Battle.GetActor(Opener).Hp);
        Advance(session);
        Assert.Equal(0x38, session.Current.Battle.GetActor(Opener).Status);
    }

    private static SessionResult Advance(GameSession session)
    {
        var scene = Assert.IsType<BattleSceneState>(session.Current.BattleScene);
        return Accept(session, scene.RequiresAcknowledgement ? new Acknowledge(scene.Token) :
            new CompletePresentation(scene.Token, scene.CompletionKind));
    }

    private static GameSession StartYard(uint seed, ushort status = 0x100, ushort hp = 30, bool adjacentOpener = false)
    {
        var yard = Document("silence-watch");
        var placements = yard["encounters"]![0]!["placements"]!;
        placements[0]!["x"] = adjacentOpener ? 2 : 8;
        placements[0]!["y"] = adjacentOpener ? 2 : 7;
        placements[2]!["x"] = 2;
        placements[2]!["y"] = 3;
        yard["actors"]![1]!["agility"] = 20;
        yard["actors"]![1]!["resistance"] = 3 << 14;
        yard["actors"]![1]!["spells"] = new JsonArray();
        yard["actors"]![2]!["spells"] = new JsonArray();
        yard["actors"]![2]!["extraRoundAction"] = false;
        yard["actors"]![2]!["agility"] = 60;
        var read = Assert.IsType<ScenarioReadAccepted>(Reader(yard).Read());
        var court = Assert.Single(read.Definition.Encounters.Values);
        var enemy = court.Deployments.Single(d => d.Actor == Enemy).Definition;
        var physical = PrivateBattleActionBindings.Physical(new(null!, [], [], [], [], [], []),
            "CRITICAL_MUDDLE|DOUBLE_1IN16|COUNTER_1IN16", [], leader: true, gold: 7);
        var reaper = new BattleActorDefinition(Enemy, enemy.ClassRule, enemy.Level, enemy.MaxHp, enemy.MaxMp,
            enemy.Attack, enemy.Defense, enemy.Agility, false, enemy.Move, [], physical, BattleMover.Regular,
            enemy.SourceLoadout);
        var encounter = court.WithDeployments(court.Deployments.Select(d => d.Actor == Enemy ? d with { Definition = reaper } : d));
        var start = read.Start.WithResources(read.Start.Actors.Select(a => a.Actor == Victim ? a with { Status = status, Hp = hp } : a),
            read.Start.Gold).WithSeeds(seed << 16, read.Start.ThinkingSeed);
        var launch = GameSession.Start(new ScenarioDefinition("physical-muddle", [encounter]), start);
        Assert.True(launch is SessionStarted, launch.ToString());
        return ((SessionStarted)launch).Session;
    }
}
