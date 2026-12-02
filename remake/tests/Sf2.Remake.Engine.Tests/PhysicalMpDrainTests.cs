using System.Text.Json.Nodes;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Domain.Battles;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class PhysicalMpDrainTests
{
    private static readonly ActorRef Attacker = new("swordsman"), Target = new("raider");

    [Fact]
    public void AuthoredNativeStartReachesEnemyCounterDrainThroughOrdinaryInput()
    {
        var session = Start("battle-mp-drain");
        var result = Attack(session);
        Assert.Equal(new[] { "physical-first", "physical-counter", "physical-mp-drain", "physical-mp-drain" },
            session.Current.BattleScene!.Action.Reactions.Select(r => r.Action));
        int animations = 0, messages = 0;
        while (session.Current.BattleScene is { } scene)
        {
            if (scene.Phase == BattleScenePhase.ActionAnimation) animations++;
            Assert.NotEqual(BattleScenePhase.SpellCost, scene.Phase);
            Assert.Null(scene.SupportSpell);
            if (scene.IsPhysicalMpDrain && scene.Phase == BattleScenePhase.ResultMessage)
            {
                messages++;
                Assert.Equal(Target, scene.Actor);
                Assert.Equal(Attacker, scene.MpDrainTarget);
                Assert.Equal(5, scene.Amount);
                Assert.Equal(Attacker, scene.DisplayedAlly);
                Assert.Equal(Target, scene.DisplayedEnemy);
            }
            result = Accept(session, scene.RequiresAcknowledgement ? new Acknowledge(scene.Token) :
                new CompletePresentation(scene.Token, scene.CompletionKind));
        }
        Assert.Equal(2, animations);
        Assert.Equal(1, messages);
        Assert.Equal((ushort)56, session.Current.Battle.GetActor(Attacker).Hp);
        Assert.Equal((ushort)53, session.Current.Battle.GetActor(Target).Hp);
        Assert.Equal((byte)5, session.Current.Battle.GetActor(Attacker).Mp);
        Assert.Equal((byte)7, session.Current.Battle.GetActor(Target).Mp);
        Assert.Equal((byte)2, session.Current.Battle.GetActor(Attacker).Exp!.Value);
        Assert.True(session.Current.HasBattleControl);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [Theory]
    [InlineData(10, 2, 3, 5)]
    [InlineData(2, 19, 2, 20)]
    [InlineData(10, 20, 3, 20)]
    [InlineData(0, 2, 0, 2)]
    public void RealInputDeliversDamageThenClampedMpPairAndReturnsToControl(int targetMp, int actorMp, int drain, int restored)
    {
        var session = StartDrainer(doc =>
        {
            doc["start"]!["actors"]![0]!["mp"] = actorMp;
            doc["start"]!["actors"]![2]!["mp"] = targetMp;
            doc["start"]!["actors"]![2]!["status"] = "silence2";
        });
        ushort status = session.Current.Battle.GetActor(Target).Status;
        var action = Attack(session);
        Assert.Equal(60, session.Current.Battle.GetActor(Target).Hp);
        Assert.Equal(actorMp, session.Current.Battle.GetActor(Attacker).Mp);
        var reactions = session.Current.BattleScene!.Action.Reactions;
        Assert.Equal(drain == 0 ? 1 : 3, reactions.Count);
        Assert.Equal(BattleReactionKind.Damage, reactions[0].Kind);
        Assert.False(reactions[0].Critical);
        Assert.Equal(7, reactions[0].Amount); // MAGIC_DRAIN has no critical damage bonus.
        var phases = new List<BattleScenePhase>();
        var resources = new List<(ActorRef?, byte, byte)>();
        int drainMessages = 0;
        while (session.Current.BattleScene is { } scene)
        {
            phases.Add(scene.Phase);
            if (scene.Phase == BattleScenePhase.Reaction && scene.IsPhysicalMpDrain)
            {
                Assert.Equal(53, session.Current.Battle.GetActor(Target).Hp);
                resources.Add((scene.Target, session.Current.Battle.GetActor(Target).Mp, session.Current.Battle.GetActor(Attacker).Mp));
                Assert.Equal(Attacker, scene.DisplayedAlly);
                Assert.Equal(Target, scene.DisplayedEnemy);
                Assert.Null(scene.SupportSpell);
            }
            if (scene.Phase == BattleScenePhase.ResultMessage && scene.IsPhysicalMpDrain)
            {
                drainMessages++;
                Assert.Equal(Target, scene.MpDrainTarget);
                Assert.Equal(drain, scene.Amount);
            }
            action = Accept(session, scene.RequiresAcknowledgement ? new Acknowledge(scene.Token) :
                new CompletePresentation(scene.Token, scene.CompletionKind));
        }
        Assert.Equal(drain == 0 ? [] : new[] { (Target as ActorRef?, (byte)(targetMp - drain), (byte)actorMp),
            (Attacker as ActorRef?, (byte)(targetMp - drain), (byte)restored) }, resources);
        Assert.Equal(drain == 0 ? 0 : 1, drainMessages);
        Assert.DoesNotContain(BattleScenePhase.SpellCost, phases);
        Assert.Single(phases, phase => phase == BattleScenePhase.ActionAnimation);
        Assert.Equal(status, session.Current.Battle.GetActor(Target).Status);
        Assert.Equal(targetMp - drain, session.Current.Battle.GetActor(Target).Mp);
        Assert.Equal(restored, session.Current.Battle.GetActor(Attacker).Mp);
        if (drain > 0) Assert.Equal(5, session.Current.Battle.GetActor(Attacker).Exp!.Value);
        Assert.True(session.Current.HasBattleControl);
    }

    [Fact]
    public void DrainPrecedesCurseRecoilAndPreservesItsCurrentResources()
    {
        var session = StartDrainer(doc => doc["start"]!["actors"]![0]!["status"] = "curse");
        var result = Attack(session);
        var reactions = session.Current.BattleScene!.Action.Reactions;
        Assert.Equal(new[] { "physical-first", "physical-mp-drain", "physical-mp-drain", "curse-recoil" }, reactions.Select(r => r.Action));
        Assert.Equal((byte)5, reactions[3].MpBefore);
        Assert.Equal((byte)5, reactions[3].MpAfter);
        var draws = ConstructionRolls(result).Select(r => r.Kind).ToList();
        Assert.True(draws.IndexOf("rng-mp-absorb") < draws.IndexOf("rng-curse-recoil"));
        Assert.True(draws.IndexOf("rng-curse-recoil") < draws.IndexOf("rng-double"));
        while (session.Current.BattleScene is { } scene)
        {
            if (scene.IsCurseRecoil) Assert.Equal(Target, scene.DisplayedEnemy);
            result = Accept(session, scene.RequiresAcknowledgement ? new Acknowledge(scene.Token) :
                new CompletePresentation(scene.Token, scene.CompletionKind));
        }
        Assert.Equal(59, session.Current.Battle.GetActor(Attacker).Hp);
        Assert.Equal(5, session.Current.Battle.GetActor(Attacker).Mp);
        Assert.Equal(5, session.Current.Battle.GetActor(Attacker).Exp!.Value);
        Assert.Equal((ushort)4, session.Current.Battle.GetActor(Attacker).Status);
    }

    [Theory]
    [InlineData(0, 60, false)]
    [InlineData(14, 60, true)]
    [InlineData(4, 1, false)]
    public void NontriggerMissAndLethalHitDoNotDrain(int seed, int targetHp, bool missed)
    {
        var session = Seeded(seed, doc =>
        {
            doc["start"]!["actors"]![2]!["hp"] = targetHp;
            if (targetHp == 1)
            {
                var extra = Document("stone-court");
                doc["actors"]!.AsArray().Add(extra["actors"]![3]!.DeepClone());
                doc["start"]!["actors"]!.AsArray().Add(extra["start"]!["actors"]![3]!.DeepClone());
                doc["encounters"]![0]!["placements"]!.AsArray().Add(extra["encounters"]![0]!["placements"]![3]!.DeepClone());
            }
        });
        var result = Attack(session);
        var reactions = session.Current.BattleScene!.Action.Reactions;
        Assert.Equal(missed ? BattleReactionKind.Dodge : BattleReactionKind.Damage, reactions[0].Kind);
        Assert.DoesNotContain(reactions, r => r.Kind == BattleReactionKind.Resource);
        Assert.DoesNotContain(result.Observations, row => row.Kind == "rng-mp-absorb");
        FinishBattleScenes(session, result);
        Assert.Equal(2, session.Current.Battle.GetActor(Attacker).Mp);
        Assert.Equal(10, session.Current.Battle.GetActor(Target).Mp);
    }

    [Theory]
    [InlineData(28, 2)]
    [InlineData(1, 3)]
    public void SubsequentStrikeUsesDeliveredMpWithoutReplayingPhysicalAnimation(int seed, int strikes)
    {
        var session = Seeded(seed);
        var result = Attack(session);
        var reactions = session.Current.BattleScene!.Action.Reactions;
        int recovered = reactions.ToList().FindLastIndex(r => r.Kind == BattleReactionKind.Resource);
        Assert.True(recovered > 0 && recovered + 1 < reactions.Count);
        var later = reactions[recovered + 1];
        Assert.Equal(later.Target == Attacker ? reactions[recovered].MpAfter : reactions[recovered - 1].MpAfter, later.MpBefore);
        var phases = new List<BattleScenePhase>();
        while (session.Current.BattleScene is { } scene)
        {
            phases.Add(scene.Phase);
            result = Accept(session, scene.RequiresAcknowledgement ? new Acknowledge(scene.Token) :
                new CompletePresentation(scene.Token, scene.CompletionKind));
        }
        Assert.Equal(strikes, phases.Count(p => p == BattleScenePhase.ActionAnimation));
        Assert.DoesNotContain(BattleScenePhase.SpellCost, phases);
        Assert.True(session.Current.HasBattleControl);
    }

    [Fact]
    public void EnemyDrainRetainsBothSceneSidesAndDoesNotAwardStatusExperience()
    {
        var session = StartDrainer(doc => doc["actors"]![2]!["physical"]!["critical"] =
            doc["actors"]![0]!["physical"]!["critical"]!.DeepClone());
        var battle = session.Current.Battle.With(mainSeed: (400u << 16) | 0x1234u);
        var action = PhysicalBattleAction.PrepareSourceDefault(battle, Target, battle.GetActor(Target).Position!, Attacker);
        Assert.Null(action.Reward);
        var current = BattleSceneContinuation.Begin(session.Current, action, []).Snapshot;
        bool recovered = false;
        while (current.BattleScene is { } scene)
        {
            if (scene.IsPhysicalMpDrain)
            {
                Assert.Equal(Attacker, scene.DisplayedAlly);
                Assert.Equal(Target, scene.DisplayedEnemy);
                if (scene.Phase == BattleScenePhase.ResultMessage)
                { recovered = true; Assert.Equal(Attacker, scene.MpDrainTarget); Assert.Equal(2, scene.Amount); }
            }
            var result = BattleSceneContinuation.Submit(current, scene.RequiresAcknowledgement ? new Acknowledge(scene.Token) :
                new CompletePresentation(scene.Token, scene.CompletionKind));
            Assert.Null(result.Failure);
            current = result.Snapshot;
            Assert.DoesNotContain(result.Observations, row => row.Kind == "exp");
        }
        Assert.True(recovered);
        Assert.Equal(0, current.Battle.GetActor(Attacker).Exp!.Value);
    }

    private static GameSession StartDrainer(Action<JsonNode>? change = null) => Start("battle-mp-drain", doc =>
    {
        doc["actors"]![0]!["physical"]!["critical"] = doc["actors"]![2]!["physical"]!["critical"]!.DeepClone();
        doc["actors"]![2]!["physical"]!["critical"] = new JsonObject { ["chance"] = "one-in-16", ["damageBonus"] = "quarter" };
        doc["start"]!["actors"]![0]!["mp"] = 2;
        doc["start"]!["actors"]![2]!["mp"] = 10;
        doc["start"]!["mainSeed"] = (4u << 16) | 0x1234u;
        change?.Invoke(doc);
    });

    private static GameSession Seeded(int seed, Action<JsonNode>? change = null) => StartDrainer(doc =>
    {
        doc["start"]!["mainSeed"] = ((uint)seed << 16) | 0x1234u;
        change?.Invoke(doc);
    });

    private static SessionResult Attack(GameSession session)
    {
        Accept(session, new Confirm());
        Accept(session, new ChooseAction(SessionAction.PhysicalAttack));
        Accept(session, new SelectTarget(Target));
        return Accept(session, new Confirm());
    }
}
