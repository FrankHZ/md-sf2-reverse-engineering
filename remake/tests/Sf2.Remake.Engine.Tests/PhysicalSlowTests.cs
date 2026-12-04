using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class PhysicalSlowTests
{
    private static readonly ActorRef Opener = new("mage"), Victim = new("priest"), Enemy = new("smoke");
    private const string ArchDemon = "CRITICAL_SLOW|DOUBLE_1IN32|COUNTER_1IN16";
    private const string ZeonGuard = "CRITICAL_SLOW|DOUBLE_1IN16|COUNTER_1IN16";

    [Theory]
    [InlineData(0x100, 20)]
    [InlineData(0x500, 18)]
    public void HitShowsBothBaseStatLossesBeforeRefreshingAnImmuneTarget(ushort status, byte oldAgi)
    {
        var session = StartYard(4, status: status);
        FinishMovement(session, Stay(session));
        var action = session.Current.BattleScene!;
        var draws = action.Action.ConstructionEffects.Where(e => e.Kind.StartsWith("rng-")).ToArray();
        Assert.Equal(new[] { "rng-dodge", "rng-critical", "rng-spread-1", "rng-spread-2", "rng-double", "rng-counter" },
            draws.Select(e => e.Kind));
        Assert.Equal((ushort?)4, draws[1].RandomRange);
        Assert.Equal((ushort?)32, draws[4].RandomRange);
        Assert.Equal(status, session.Current.Battle.GetActor(Victim).Status);
        var damage = Until(session, BattleScenePhase.ResultMessage);
        Assert.Equal(("physical-first", Enemy, Victim), (damage.ActionKind, damage.Actor, damage.Target));
        Assert.Equal(5, damage.Amount);
        Assert.False(damage.Critical);
        var unit = session.Current.Battle.GetActor(Victim);
        Assert.Equal(25, unit.Hp);
        Assert.Equal(3, unit.Definition.Resistance >> 14);
        Assert.Equal(status, unit.Status);
        Advance(session);
        AssertNotice(BattleScenePhase.SlowAgilityMessage, 7);
        Advance(session);
        AssertNotice(BattleScenePhase.SupportDefenseMessage, 1);
        var reaction = Advance(session);
        var write = Assert.Single(reaction.Observations, e => e.Kind == "slow-inflicted");
        Assert.Equal((Victim, (long?)status, (long?)0xD00), (write.Actor, write.Before, write.After));
        var battle = session.Current.Battle;
        unit = battle.GetActor(Victim);
        Assert.Equal((0xD00, 4, 13), ((int)unit.Status, (int)unit.Defense, (int)unit.Agility));
        Assert.Equal(6, new Sf2PhysicalAction().EstimateDamage(battle, Enemy, Victim));
        BattleTurnFlow.GenerateQueue(battle, out var queue);
        Assert.Equal(13, queue.Candidates.Single(c => c.Actor == Victim).Agility);
        Assert.Equal(20, unit.Mp);
        Assert.Equal(5, battle.GetActor(Enemy).Mp);
        FinishBattleScenes(session, reaction);
        Assert.Equal(Victim, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);

        void AssertNotice(BattleScenePhase phase, int amount)
        {
            var scene = session.Current.BattleScene!;
            Assert.Equal(phase, scene.Phase);
            Assert.True(scene.RequiresAcknowledgement);
            Assert.Equal(Victim, scene.Target);
            Assert.Equal(amount, scene.SupportStatAmount);
            var target = session.Current.Battle.GetActor(Victim);
            Assert.Equal(status, target.Status);
            Assert.Equal(oldAgi, target.Agility);
            Assert.Equal(5, target.Defense);
        }
    }

    [Fact]
    public void OwnerStaysThroughThePhysicalDurationAndRecoversBothStats()
    {
        var session = StartYard(4);
        FinishBattleScenes(session, Stay(session));
        Assert.Equal(Victim, session.Current.Selection!.Actor);
        List<long?> counts = [];
        var observations = new List<SessionObservation>();
        for (int i = 0; i < 8 && counts.Count < 3; i++)
        {
            var turn = FinishBattleScenes(session, Stay(session));
            observations.AddRange(turn.Observations);
            counts.AddRange(turn.Observations.Where(e => e.Actor == Victim && e.Kind == "slow-status")
                .Select(e => e.After & 0xC00));
        }
        Assert.Equal(new long?[] { 0x800, 0x400, 0 }, counts);
        Assert.Contains(observations, e => e.Kind == "slow-expired" && e.Actor == Victim);
        var recovered = session.Current.Battle.GetActor(Victim);
        Assert.Equal(0, recovered.Status & 0xC00);
        Assert.Equal(20, recovered.Agility);
        Assert.Equal(5, recovered.Defense);
    }

    [Theory]
    [InlineData(14u, 30, 30, "dodge")]
    [InlineData(0u, 30, 25, "hp")]
    [InlineData(4u, 1, 0, "hp")]
    public void DodgeNonProcAndLethalDamageSkipSlow(uint seed, ushort hp, ushort remaining, string impact)
    {
        var session = StartYard(seed, hp: hp);
        var result = FinishBattleScenes(session, Stay(session));
        Assert.Contains(result.Observations, e => e.Kind == impact && e.Actor == Victim);
        Assert.DoesNotContain(result.Observations, e => e.Kind == "slow-inflicted");
        var unit = session.Current.Battle.GetActor(Victim);
        Assert.Equal(remaining, unit.Hp);
        Assert.Equal(0, unit.Status & 0xC00);
    }

    [Theory]
    [InlineData(false, 20u, "physical-second")]
    [InlineData(true, 20941u, "physical-counter")]
    public void FollowUpStrikeSlowsItsOwnTarget(bool counter, uint seed, string kind)
    {
        var session = StartYard(seed, prowess: ZeonGuard, adjacentOpener: counter);
        if (counter)
        {
            Accept(session, new Confirm());
            Accept(session, new ChooseAction(SessionAction.PhysicalAttack));
            Accept(session, new SelectTarget(Enemy));
            Accept(session, new Confirm());
        }
        else FinishMovement(session, Stay(session));
        var notice = Until(session, BattleScenePhase.SlowAgilityMessage);
        var target = counter ? Opener : Victim;
        Assert.Equal((kind, Enemy, target), (notice.ActionKind, notice.Actor, notice.Target));
        // The counter target has base agility 100 with the extra-action bit set (228).
        Assert.Equal(counter ? 85 : 7, notice.SupportStatAmount);
        Assert.Equal(0, session.Current.Battle.GetActor(target).Status & 0xC00);
        Advance(session);
        var reaction = Advance(session);
        Assert.Contains(reaction.Observations, e => e.Kind == "slow-inflicted" && e.Actor == target);
        Assert.Equal(0xC00, session.Current.Battle.GetActor(target).Status & 0xC00);
        FinishBattleScenes(session, reaction);
        Assert.NotNull(session.Current.Selection);
    }

    private static BattleSceneState Until(GameSession session, BattleScenePhase phase)
    {
        while (session.Current.BattleScene is { } scene && scene.Phase != phase)
            Advance(session);
        var reached = Assert.IsType<BattleSceneState>(session.Current.BattleScene);
        Assert.Equal(phase, reached.Phase);
        return reached;
    }

    private static SessionResult Advance(GameSession session)
    {
        var scene = session.Current.BattleScene!;
        return Accept(session, scene.RequiresAcknowledgement ? new Acknowledge(scene.Token) :
            new CompletePresentation(scene.Token, scene.CompletionKind));
    }

    private static GameSession StartYard(uint seed, ushort status = 0x100, ushort hp = 30,
        string prowess = ArchDemon, bool adjacentOpener = false)
    {
        var yard = Document("silence-watch");
        var placements = yard["encounters"]![0]!["placements"]!;
        placements[0]!["x"] = adjacentOpener ? 2 : 8;
        placements[0]!["y"] = adjacentOpener ? 2 : 7;
        placements[2]!["x"] = 2;
        placements[2]!["y"] = 3;
        var actors = yard["actors"]!;
        actors[0]!["extraRoundAction"] = adjacentOpener;
        actors[1]!["agility"] = 20;
        actors[1]!["resistance"] = 3 << 14;
        actors[1]!["spells"] = new JsonArray();
        actors[2]!["spells"] = new JsonArray();
        actors[2]!["extraRoundAction"] = false;
        actors[2]!["agility"] = 60;
        var read = Assert.IsType<ScenarioReadAccepted>(Reader(yard).Read());
        var court = Assert.Single(read.Definition.Encounters.Values);
        var enemy = court.Deployments.Single(d => d.Actor == Enemy).Definition;
        var profile = PrivateBattleActionBindings.Physical(new(null!, [], [], [], [], [], []), prowess, [], leader: true, gold: 7);
        var striker = new BattleActorDefinition(Enemy, enemy.ClassRule, enemy.Level, enemy.MaxHp, enemy.MaxMp,
            enemy.Attack, enemy.Defense, enemy.Agility, enemy.ExtraRoundAction, enemy.Move, enemy.Spells, profile, enemy.Mover,
            enemy.SourceLoadout);
        var encounter = court.WithDeployments(court.Deployments.Select(d => d.Actor == Enemy ? d with { Definition = striker } : d));
        var start = read.Start.WithResources(read.Start.Actors.Select(a => a.Actor == Victim ? a with { Status = status, Hp = hp } : a),
            read.Start.Gold).WithSeeds(seed << 16, read.Start.ThinkingSeed);
        return Assert.IsType<SessionStarted>(GameSession.Start(new ScenarioDefinition("physical-slow", [encounter]), start)).Session;
    }
}
