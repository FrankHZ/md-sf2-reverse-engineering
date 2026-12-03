using System.Text.Json.Nodes;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class BurstRockSessionTests
{
    private static readonly ActorRef Mage = new("mage"), Fuse = new("fuse"), Sentry = new("sentry"),
        West = new("west"), East = new("east"), Far = new("far");

    private static JsonNode Actor(JsonNode rows, string key, ActorRef actor) =>
        rows.AsArray().Single(row => (string?)row![key] == actor.Value)!;
    private static void Place(JsonNode doc, ActorRef actor, int x, int y)
    {
        var row = Actor(doc["encounters"]![0]!["placements"]!, "actor", actor);
        row["x"] = x; row["y"] = y;
    }
    private static void Hp(JsonNode doc, ActorRef actor, int hp) =>
        Actor(doc["start"]!["actors"]!, "actor", actor)["hp"] = hp;
    private static void PlayerFirst(JsonNode doc) =>
        Actor(doc["actors"]!, "id", Fuse)["agility"] = 1;

    private static SessionStarted Open(Action<JsonNode>? arrange = null)
    {
        var doc = Document("burst-rock");
        arrange?.Invoke(doc);
        var start = Assert.IsType<SessionStarted>(GameSession.Start(Reader(doc)));
        Assert.Null(start.Result.Failure);
        return start;
    }

    private static SessionCommand Next(BattleSceneState scene) => scene.RequiresAcknowledgement
        ? new Acknowledge(scene.Token) : new CompletePresentation(scene.Token, scene.CompletionKind);

    [Fact]
    public void ActiveExplosionSelectsOnlyTheLastLethalRockAndDeliversAnEmptyFinalPass()
    {
        var opened = Open(); var session = opened.Session;
        var events = opened.Result.Observations.ToList();
        Assert.Equal((ushort)4, Assert.Single(events, e => e.Kind == "thinking-rng").RandomValue);
        Assert.Equal(new[] { Mage, Mage, Sentry, Sentry }, events.Where(e => e.Kind == "rng-burst-variance").Select(e => e.Target!.Value));
        List<ActorRef> passes = [], victims = [], announcedDeaths = [];
        while (session.Current.BattleScene is { } scene)
        {
            if (scene.IsBurstRock)
            {
                Assert.False(session.Current.HasBattleControl);
                Assert.Null(session.Current.Battle.FirstAlly);
                Assert.Null(session.Current.BattleResult);
                var unit = session.Current.Battle.GetActor(scene.Actor);
                Assert.Equal(unit.Position, scene.ExplosionOrigin);
                if (scene.Phase == BattleScenePhase.ActionMessage)
                {
                    passes.Add(scene.Actor);
                    Assert.Equal(scene.Actor, scene.DisplayedEnemy);
                    Assert.True(unit.Hp > 0);
                    if (scene.Actor == Far) Assert.Null(scene.Target);
                }
                if (scene.Phase == BattleScenePhase.ResultMessage)
                {
                    var victim = session.Current.Battle.GetActor(scene.Target!.Value);
                    victims.Add(victim.Actor);
                    Assert.Equal(victim.Actor, victim.IsAlly ? scene.DisplayedAlly : scene.DisplayedEnemy);
                    if (victim.Actor == Mage || victim.Actor == Sentry)
                    {
                        Assert.InRange(scene.Amount, 14, 18);
                        Assert.Equal(victim.MaxHp - scene.Amount, victim.Hp);
                    }
                    else
                    {
                        Assert.Equal(18, scene.Amount);
                        Assert.True(scene.TargetDefeated);
                        Assert.Equal(victim.Actor == West ? 0 : 18, victim.Hp);
                        Assert.Equal(victim.Actor == West ? -18 : 0, scene.HpChange);
                    }
                }
                if (scene.Phase == BattleScenePhase.DeathMessage) announcedDeaths.Add(scene.Target!.Value);
                if (scene.Phase == BattleScenePhase.End) Assert.Equal(new[] { Fuse, West, East, Far }, scene.DeadActors);
            }
            var command = Next(scene);
            var step = Accept(session, command); events.AddRange(step.Observations);
            if (scene.IsBurstRock && scene.Phase == BattleScenePhase.ActionAnimation)
            {
                Assert.Equal(0, session.Current.Battle.GetActor(scene.Actor).Hp);
                Assert.NotNull(Send(session, command).Failure);
                Assert.NotNull(Send(session, new Confirm()).Failure);
                Assert.Same(step.Snapshot, session.Current);
            }
        }
        Assert.Equal(new[] { Fuse, East, Far }, passes);
        Assert.Equal(new[] { Mage, Sentry, West, East, Far }, victims);
        Assert.Equal(new[] { West, East, Far }, announcedDeaths);
        Assert.Equal(new[] { Fuse, West, East, Far }, events.Where(e => e.Kind == "death-cleanup").Select(e => e.Actor!.Value));
        Assert.Single(events, e => e.Kind == "scene-ended" && e.Actor == Fuse);
        Assert.DoesNotContain(events, e => e.Kind is "exp" or "gold" or "kills" or "item-received");
        Assert.Equal(Mage, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void EnemyOnlyAndEmptyRingTakeMoveOneAndStayAtAnAttackStop(bool enemyInRing)
    {
        var opened = Open(doc =>
        {
            doc["start"]!["thinkingSeed"] = 0x6865ABCDu;
            Place(doc, Mage, 8, 5); Place(doc, Sentry, 8, enemyInRing ? 9 : 12);
            foreach (var rock in new[] { West, East, Far }) Hp(doc, rock, 0);
        });
        var session = opened.Session;
        var events = opened.Result.Observations.ToList();
        Assert.Equal(enemyInRing ? new ushort?[] { 1 } : [], events.Where(e => e.Kind == "thinking-rng").Select(e => e.RandomValue));
        var movement = Assert.IsType<BattleMovementState>(session.Current.BattleMovement);
        Assert.Equal(Fuse, movement.Actor); Assert.Null(movement.Target); Assert.Null(movement.ChosenAction);
        var stop = movement.Path[^1];
        Assert.True(BattleRange.Contains(stop, session.Current.Battle.GetActor(Mage).Position!, 1, 1));
        Assert.Contains(events, e => e.Kind == "regions-tested-cleared" && e.Before == 1 && e.After == 0);
        Assert.True(session.Current.Battle.Regions!.Flags[0]); Assert.Equal(0, session.Current.Battle.Regions.Tested);
        Assert.Equal(enemyInRing ? 0x0165ABCDu : 0x6865ABCDu, session.Current.Battle.ThinkingSeed);
        var result = FinishMovement(session, opened.Result);
        Assert.Contains(result.Observations, e => e.Kind == "ai-command-move1");
        Assert.DoesNotContain(result.Observations, e => e.Kind is "scene-prepared" or "ai-command-attack1");
        Assert.Equal(stop, session.Current.Battle.GetActor(Fuse).Position);
        Assert.Equal(Mage, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PhysicalPrefixDropsBeforeDetonationAndEndChecksTheOriginalAlly(bool lethalToAttacker)
    {
        var session = Open(doc =>
        {
            PlayerFirst(doc); Actor(doc["actors"]!, "id", Mage)["level"] = 7;
            Hp(doc, Fuse, 1); Hp(doc, Sentry, 1);
            Hp(doc, Mage, lethalToAttacker ? 1 : 60);
            foreach (var rock in new[] { West, East, Far }) Hp(doc, rock, 0);
            Place(doc, Mage, 8, 6);
        }).Session;
        FinishMovement(session, Accept(session, new Move(ExplorationDirection.South)));
        Accept(session, new Confirm()); Accept(session, new ChooseAction(SessionAction.PhysicalAttack));
        Accept(session, new SelectTarget(Fuse));
        var events = Accept(session, new Confirm()).Observations.ToList();
        Assert.DoesNotContain(events, e => e.Kind is "rng-spread-1" or "rng-spread-2");
        Assert.Equal(lethalToAttacker ? 73u : 77u, session.Current.Battle.Gold);
        List<BattleScenePhase> prefix = [];
        int originalDamage = 0;
        while (session.Current.BattleScene is { } scene)
        {
            if (!scene.IsFieldDeath && !scene.IsBurstRock) prefix.Add(scene.Phase);
            if (!scene.IsBurstRock && scene.Phase is BattleScenePhase.ResultMessage or BattleScenePhase.DeathMessage or BattleScenePhase.ItemReceivedMessage)
            {
                if (scene.Phase == BattleScenePhase.ResultMessage) originalDamage = scene.Amount;
                Assert.Equal(1, session.Current.Battle.GetActor(Fuse).Hp);
                Assert.True(scene.TargetDefeated); Assert.Equal(0, scene.HpChange);
                Assert.DoesNotContain(Fuse, scene.DeadActors);
            }
            if (scene.IsBurstRock && scene.Phase == BattleScenePhase.ActionMessage)
            {
                Assert.Equal(BattleScenePhase.ItemReceivedMessage, prefix[^1]);
                Assert.Equal(0, session.Current.Battle.GetActor(Mage).SourceLoadout!.Items[0]);
                Assert.Equal(Fuse, scene.Actor); Assert.Equal(Mage, session.Current.Battle.FirstAlly);
            }
            if (scene.Phase == BattleScenePhase.End)
            {
                Assert.Equal(new MapPosition(8, 7), scene.Action.Destination);
                Assert.Equal(Mage, scene.Action.Actor);
                Assert.Equal(lethalToAttacker ? new[] { Fuse, Mage, Sentry } : [Fuse, Sentry], scene.DeadActors);
            }
            events.AddRange(Accept(session, Next(scene)).Observations);
        }
        Assert.Equal(new[] { BattleScenePhase.ResultMessage, BattleScenePhase.DeathMessage, BattleScenePhase.ItemDroppedMessage, BattleScenePhase.ItemReceivedMessage },
            prefix.Where(p => p is BattleScenePhase.ResultMessage or BattleScenePhase.DeathMessage or BattleScenePhase.ItemDroppedMessage or BattleScenePhase.ItemReceivedMessage));
        var ally = session.Current.Battle.GetActor(Mage);
        // Level 7 against level 1 earns 10 for this kill. Only the physical hit
        // contributes damage EXP against the rock's maximum HP of 24.
        int expectedExp = Math.Min(49, 10 + originalDamage * 10 / 24)
            + events.Count(e => e.Kind == "rng-exp-plus" && e.RandomValue == 0)
            - events.Count(e => e.Kind == "rng-exp-minus" && e.RandomValue == 0);
        Assert.Equal(lethalToAttacker ? 0 : expectedExp, (int)ally.Exp!);
        Assert.Equal((ushort)2, ally.Kills);
        Assert.Equal(lethalToAttacker ? 1 : 0, (int)ally.Defeats!);
        Assert.Equal(0, ally.SourceLoadout!.Items[0]);
        Assert.Equal(lethalToAttacker ? BattleOutcomeKind.Defeat : BattleOutcomeKind.Victory, session.Current.BattleResult);
        Assert.Single(events, e => e.Kind == "scene-ended" && e.Actor == Mage);
        Assert.Equal(lethalToAttacker ? 0 : 2, events.Count(e => e.Kind is "rng-exp-plus" or "rng-exp-minus"));
        Assert.Equal(lethalToAttacker ? 0 : 1, events.Count(e => e.Kind == "gold"));
    }

    [Fact]
    public void AreaSpellUsesSourceOrderAndOneRockSweepThenFinishesAllReactionsBeforeVictory()
    {
        var session = Open(doc =>
        {
            PlayerFirst(doc);
            Place(doc, Sentry, 8, 8); Place(doc, West, 7, 8); Place(doc, East, 9, 8);
            Place(doc, Far, 8, 9); Place(doc, Fuse, 11, 8);
            Hp(doc, Sentry, 1); Hp(doc, West, 6); Hp(doc, East, 2); Hp(doc, Far, 8); Hp(doc, Fuse, 1);
        }).Session;
        Accept(session, new Confirm()); Accept(session, new SelectSpell(new("blaze", 2)));
        Accept(session, new SelectTarget(Sentry));
        var events = Accept(session, new Confirm()).Observations.ToList();
        Assert.Equal(new[] { Sentry, West, Far, East }, events.Where(e => e.Kind == "rng-spell-critical").Select(e => e.Target!.Value));
        Assert.Equal(new[] { Sentry, Sentry }, events.Where(e => e.Kind == "rng-spell-variance").Select(e => e.Target!.Value));
        List<ActorRef> targets = [], passes = [];
        while (session.Current.BattleScene is { } scene)
        {
            Assert.Null(session.Current.BattleResult);
            if (scene.IsBurstRock)
            {
                Assert.Null(scene.AttackSpell);
                Assert.Equal(14, session.Current.Battle.GetActor(Mage).Mp);
                if (scene.Phase == BattleScenePhase.ActionMessage) passes.Add(scene.Actor);
            }
            if (scene.Phase == BattleScenePhase.ResultMessage && scene.AttackSpell is not null)
            {
                targets.Add(scene.Target!.Value);
                if (scene.Target == East) Assert.Equal(2, session.Current.Battle.GetActor(East).Hp);
            }
            events.AddRange(Accept(session, Next(scene)).Observations);
        }
        Assert.Equal(new[] { Sentry, West, Far, East }, targets);
        Assert.Equal(new[] { East, Fuse }, passes);
        Assert.Equal(new[] { Sentry, West, Far, East, Fuse }, events.Where(e => e.Kind == "death-cleanup").Select(e => e.Actor!.Value));
        Assert.Single(events, e => e.Kind == "mp" && e.Actor == Mage);
        Assert.Single(events, e => e.Kind == "scene-ended");
        Assert.Equal(BattleOutcomeKind.Victory, session.Current.BattleResult);
    }

    [Fact]
    public void SuppliedCounterContextHalvesEveryPassAndCenterOccupantsAreExcluded()
    {
        var battle = Open().Session.Current.Battle;
        battle = battle.With(actors: battle.Actors.Select(a => a.Actor == Mage ? a.With(position: battle.GetActor(Fuse).Position) :
            a.Actor == East || a.Actor == Far ? a.With(hp: 9) : a));
        uint seed = battle.MainSeed;
        var passes = BurstRockResolution.Build(battle, [], Fuse, true, ref seed, []);
        Assert.Equal(new[] { Fuse, East, Far }, passes.Select(pass => pass.Actor));
        Assert.DoesNotContain(passes[0].Hits, hit => hit.Target == Mage);
        Assert.All(passes.SelectMany(pass => pass.Hits).Where(hit => BurstRock.IsRock(battle.GetActor(hit.Target))),
            hit => Assert.Equal(9, hit.Amount));
    }
}
