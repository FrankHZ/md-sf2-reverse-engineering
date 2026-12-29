using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.HiddenSpawnSessionTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class PrismLaserCampaignTests
{
    private static readonly ActorRef Bowie = new("ally-0"), Peter = new("ally-7");

    private static BattleStartInput StartInput(ExplorationReadAccepted world, int number, uint seed)
    {
        var carried = world.Start.Party;
        var encounter = $"battle-{number}";
        var members = carried.Actors.ToDictionary(a => a.Actor);
        var bowie = members[Bowie];
        bowie = bowie with { Hp = 80, Progress = bowie.Progress! with { MaxHp = 80, Defense = 100 } };
        members[Bowie] = number == 0 ? bowie :
            FieldInventory.WithLoadout(bowie, BattleInventory.Add(bowie.SourceLoadout!, 19));
        var defaults = world.Definition.EncounterStarts[encounter].Actors.ToDictionary(a => a.Actor);
        var actors = world.Definition.Encounters[encounter].Deployments.Select(d =>
            d.Faction == BattleFaction.Ally ? members[d.Actor] : defaults[d.Actor]);
        var policy = carried.NewBattle! with { SkipIntro = false, BeforeBattleRouted = true };
        return new BattleStartInput(encounter, actors, seed, 456, 60, policy, [Bowie, Peter],
            carried.ItemCustody, storyFlags: [0, 7, 32, 39], deathCredit: new(null));
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void OffRayPowerRingAndEnemySilenceLetLineAttackersFinishAndReturnInput()
    {
        var world = MitulaReturnTests.ReadSelected();
        foreach (var (number, shooter, hit) in new (int, ActorRef, MapPosition)[]
        {
            (36, new("enemy-2"), new(15, 11)),
            (43, new("enemy-7"), new(18, 7)),
            (0, new("enemy-10"), new(11, 20)),
        })
        {
            var start = StartInput(world, number, number == 0 ? 65536u : 123u);
            var opened = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start));
            var session = opened.Session;
            Settle(session, opened.Result);
            Assert.Equal(Peter, session.Current.Selection!.Actor);
            var initial = session.Current.Battle;
            Settle(session, Stay(session));
            Assert.Equal(Bowie, session.Current.Selection!.Actor);
            SessionResult result;
            if (number == 0)
                result = Stay(session);
            else
            {
                Accept(session, new Confirm());
                Accept(session, new SelectItem(2));
                Accept(session, new SelectTarget(Peter));
                result = Accept(session, new Confirm());
            }
            var events = Settle(session, result).Observations;
            Assert.DoesNotContain(events, e => e.Actor == shooter && e.Kind == "rng-prism-damage");
            if (number == 0)
                Assert.Contains(events, e => e.Actor == Bowie && e.Kind == "silence-status" && e.After == 0x200);
            Assert.Contains(events, e => e.Actor == shooter && e.Kind == "action-committed");
            Assert.Equal(number == 0 ? 0x200 : 0xC000, session.Current.Battle.GetActor(number == 0 ? Bowie : Peter).Status);
            Assert.Equal(2, session.Current.Battle.Round);
            Accept(session, new Confirm());
            Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);

            // Replay the same formation with a boosted Bowie on the ray and Peter next.
            var placed = initial.With(mainSeed: 0x12340000, queue: [new(shooter, 30), new(Peter, 20)], cursor: 0,
                actors: initial.Actors.Select(a => a.Actor == Bowie
                    ? a.With(position: hit, status: 0x3000, refreshStats: true) : a));
            var before = new SessionSnapshot(Guid.NewGuid(), 0, 0, placed, null, SessionStopReason.SimulationWait);
            var shot = BattleAdvancer.Advance(before, [], session.Rules);
            Assert.Null(shot.Failure);
            Assert.Equal(Bowie, shot.Snapshot.BattleScene!.Laser!.Focus);
            Assert.Equal(2, shot.Observations.Count(e => e.Kind == "rng-prism-damage" && e.Target == Bowie));
            var after = FinishTurn(shot.Snapshot, session.Rules, shooter, Peter);
            Assert.Equal(66, after.GetActor(Bowie).Hp);
            Assert.Equal(0x3000, after.GetActor(Bowie).Status);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void GuardRejectsConfusedControlButTakesItsTurnAfterSlow()
    {
        var world = MitulaReturnTests.ReadSelected();
        var start = StartInput(world, 43, 123);
        var battle = BattleTurnFlow.Start(world.Definition.Encounters[start.Encounter], start);
        var rules = RuleCompositions.Sf2();
        var guard = new ActorRef("enemy-7");
        Assert.Equal(new MapPosition(19, 7), battle.GetActor(guard).Position);
        // Supply Kazin's MUDDLE 2 or Sarah's SLOW 1 before any enemy movement.
        foreach (var (id, spell, packed, seed) in new (string, SpellRef, byte, uint)[]
        {
            ("ally-4", new("muddle", 2), 71, 4500),
            ("ally-1", new("slow", 1), 4, 4500),
            ("ally-1", new("slow", 1), 4, 1000),
        })
        {
            var caster = battle.GetActor(new(id));
            var book = new BattleSourceLoadout(caster.SourceLoadout!.Items, [packed, 63, 63, 63]);
            var progress = caster.Progress! with { MaxMp = 20, Spells = [spell], SourceLoadout = book };
            var placed = battle.With(mainSeed: seed << 16, cursor: 0,
                queue: [new(caster.Actor, 30), new(guard, 20), new(Bowie, 10)],
                actors: battle.Actors.Select(a => a.Actor == caster.Actor
                    ? a.With(position: new(20, 7), mp: 20, progress: progress) : a));
            var current = BattleSaveFixture.At(placed, new StoryState(start.StoryFlags));
            void Submit(SessionCommand command)
            {
                var result = BattleCommandDispatcher.Submit(current, command, rules);
                Assert.Null(result.Failure);
                current = result.Snapshot;
            }
            Submit(new Confirm());
            Submit(new SelectSpell(spell));
            if (spell.Value == "muddle")
            {
                var refused = BattleCommandDispatcher.Submit(current, new SelectTarget(guard), rules);
                Assert.Equal("muddle-target-turn", refused.Failure?.Code);
                Assert.Same(current.Battle, refused.Snapshot.Battle);
                Assert.Empty(refused.Observations);
                Submit(new Cancel());
                Assert.Equal(BattleSelectionStage.Movement, current.Selection!.Stage);
                Assert.Equal(20, current.Battle.GetActor(caster.Actor).Mp);
                continue;
            }
            Submit(new SelectTarget(guard));
            Submit(new Confirm());
            Assert.Equal(seed == 4500 ? 0xC00 : 0, current.Battle.GetActor(guard).Status);
            var after = FinishTurn(current, rules, guard, Bowie);
            Assert.Equal(seed == 4500 ? 0x800 : 0, after.GetActor(guard).Status);
        }
    }

    private static EngineBattleState FinishTurn(SessionSnapshot current, SessionRules rules, ActorRef shooter, ActorRef next)
    {
        List<SessionObservation> events = [];
        for (int stepIndex = 0; current.BattleScene is not null; stepIndex++)
        {
            Assert.True(stepIndex < 100);
            var step = BattleSceneContinuation.Submit(current, AttackSpellSessionTests.Next(current), rules);
            Assert.Null(step.Failure);
            events.AddRange(step.Observations);
            current = step.Snapshot;
        }
        Assert.Contains(events, e => e.Kind == "action-committed" && e.Actor == shooter);
        Assert.Equal(next, current.Selection!.Actor);
        var menu = BattleCommandDispatcher.Submit(current, new Confirm(), rules);
        Assert.Null(menu.Failure);
        Assert.Equal(BattleSelectionStage.ActionChoice, menu.Snapshot.Selection!.Stage);
        return current.Battle;
    }
}
