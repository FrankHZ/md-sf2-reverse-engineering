using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

// Finite private reader/GameSession integration, separate from Battle31RulesTests.
public sealed class Battle31ContentTests
{
    internal static readonly int[] RainFlags = [0, 1, 2, 7, 32, 33, 34, 39, 80, 83, 399, 530, 700];

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void FrayjaOfferPersistsFollowingWithoutRecruitingAndHeldOfferIsInert()
    {
        var admitted = ReadSelected();
        foreach (bool held in new[] { false, true })
        {
            var session = StartAt(admitted, 36, new(27, 9), [..RainFlags, ..held ? new[] { 811 } : []], 1, 15);
            var party = session.Current.Exploration!.Party;
            var texts = new List<(int Id, int? Speaker)>();
            Accept(session, new Interact(new("entity-22"))); Complete(session, texts);
            Assert.Contains(811, session.Current.Story.Flags);
            Assert.Equal(!held, session.Current.Story.Flags.Contains(82));
            Assert.Equal(!held, session.Current.Story.Flags.Contains(431));
            Assert.DoesNotContain(22, session.Current.Story.Flags); Assert.DoesNotContain(54, session.Current.Story.Flags);
            Assert.Equal(party.Actors, session.Current.Exploration!.Party.Actors);
            Assert.Equal(party.Gold, session.Current.Exploration.Party.Gold);
            if (!held) Assert.All(Enumerable.Range(3323, 11), id => Assert.Contains(texts, t => t.Id == id));
            else Assert.Empty(texts);
            var cold = ColdRestore(session);
            Assert.Equal(session.Current.Story.Flags.Order(), cold.Current.Story.Flags.Order());
            Accept(cold, new Move(ExplorationDirection.South)); Complete(cold);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void NormalCastleExitAdmitsAllFifteenEnemiesAndHeldCompletionStillEntersOnce()
    {
        var admitted = ReadSelected();
        foreach (bool repeat in new[] { false, true })
        {
            var session = Enter(admitted, repeat);
            var battle = session.Current.Battle;
            Assert.Equal("battle-31", battle.Definition.Encounter);
            Assert.Equal(15, battle.Actors.Count(a => !a.IsAlly && a.Hp > 0 && a.Position is { X: >= 0 }));
            Assert.Contains(481, session.Current.Story.Flags);
            Assert.Equal(repeat, session.Current.Story.Flags.Contains(531));
            Assert.Equal(!repeat, session.Current.Story.Flags.Contains(431));
            Assert.Contains(new SpellRef("freeze", 3), battle.GetActor(new("enemy-2")).Definition.Spells);
            Assert.DoesNotContain(22, session.Current.Story.Flags); Assert.DoesNotContain(54, session.Current.Story.Flags);
            var cold = ColdBattle(session, battle);
            Assert.Equal(battle.Actors.Select(a => (a.Actor, a.Hp, a.Mp, a.Position)),
                cold.Current.Battle.Actors.Select(a => (a.Actor, a.Hp, a.Mp, a.Position)));
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void LegalLeaderAndExhaustionResultsReturnControlAndKeepCompanionFlags()
    {
        var admitted = ReadSelected();
        foreach (string ending in new[] { "leader", "exhaustion", "victory-before-poison" })
        {
            var session = Enter(admitted);
            if (ending == "victory-before-poison")
                for (int turn = 0; session.Current.Selection!.Actor != new ActorRef("ally-0"); turn++)
                {
                    Assert.True(turn < 12);
                    Accept(session, new Confirm()); Accept(session, new ChooseAction(SessionAction.Stay)); Accept(session, new Confirm());
                    Complete(session, until: s => s.HasBattleControl);
                }
            var battle = session.Current.Battle;
            var player = battle.GetActor(session.Current.Selection!.Actor);
            bool exhaustion = ending != "leader";
            bool poison = ending == "victory-before-poison";
            var victim = new ActorRef(exhaustion ? "enemy-14" : "enemy-0");
            var changed = battle.With(mainSeed: 123, actors: battle.Actors.Select(a =>
                a.Actor == player.Actor ? a.With(position: new(23, 28), hp: poison ? (ushort)1 : a.Hp,
                    status: poison ? PoisonTurnRules.Status : a.Status) :
                a.Actor == victim ? a.With(position: new(23, 27), hp: 1) :
                exhaustion && !a.IsAlly ? a.With(hp: 0) : a));
            Assert.Equal(BattleOutcomeKind.Defeat, BattleOutcomeRules.Check(changed.With(actors:
                changed.Actors.Select(a => !a.IsAlly || a.Actor == new ActorRef("ally-0") ? a.With(hp: 0) : a))));
            session = ColdBattle(session, changed);
            Accept(session, new Confirm()); Accept(session, new ChooseAction(SessionAction.PhysicalAttack));
            Accept(session, new SelectTarget(victim)); Accept(session, new Confirm()); Complete(session);
            Assert.Equal(new MapId("map-2"), session.Current.Exploration!.Map);
            Assert.Contains(531, session.Current.Story.Flags);
            Assert.DoesNotContain(431, session.Current.Story.Flags);
            Assert.Contains(811, session.Current.Story.Flags); Assert.Contains(82, session.Current.Story.Flags);
            Assert.DoesNotContain(22, session.Current.Story.Flags); Assert.DoesNotContain(54, session.Current.Story.Flags);
            Assert.Equal(new MapId("map-15"), session.Current.Story.EgressMap);
            var before = session.Current.Exploration.PlayerEntity.Position;
            Accept(session, new Move(ExplorationDirection.South)); Complete(session);
            Assert.NotEqual(before, session.Current.Exploration!.PlayerEntity.Position);
            ColdRestore(session);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void PaidRetreatAndDefeatUseFixedCastlePositionWithoutChangingForeignChurch()
    {
        var admitted = ReadSelected();
        foreach (string outcome in new[] { "egress", "wing", "defeat" })
        {
            var session = Enter(admitted, repeat: true);
            for (int turn = 0; session.Current.Selection!.Actor != new ActorRef("ally-0"); turn++)
            {
                Assert.True(turn < 12);
                Accept(session, new Confirm()); Accept(session, new ChooseAction(SessionAction.Stay)); Accept(session, new Confirm());
                Complete(session, until: s => s.HasBattleControl);
            }
            var original = session.Current.Battle; var player = original.GetActor(new("ally-0"));
            int slot = player.SourceLoadout!.Items.ToList().FindIndex(word => (word & 127) == 127);
            Assert.True(slot >= 0);
            var changed = outcome switch {
                "wing" => player.With(sourceLoadout: new(player.SourceLoadout.Items.Select((word, i) => i == slot ? (ushort)4 : word), player.SourceLoadout.Spells)),
                "defeat" => player.With(hp: 1, status: PoisonTurnRules.Status), _ => player };
            session = ColdBattle(session, original.With(actors: original.Actors.Select(a => a.Actor == player.Actor ? changed : a)));
            byte mp = session.Current.Battle.GetActor(player.Actor).Mp;
            Accept(session, new Confirm());
            if (outcome == "defeat") Accept(session, new ChooseAction(SessionAction.Stay));
            else {
                Accept(session, outcome == "wing" ? new SelectItem(slot) : new SelectSpell(new("egress", 1)));
                Accept(session, new SelectTarget(player.Actor));
            }
            Accept(session, new Confirm());
            if (outcome == "egress") Assert.Equal(mp - 8, session.Current.Battle.GetActor(player.Actor).Mp);
            if (outcome == "wing") Assert.Equal((ushort)127, session.Current.Battle.GetActor(player.Actor).SourceLoadout!.Items[slot]);
            Complete(session);
            var field = session.Current.Exploration!;
            Assert.Equal(new MapId("map-36"), field.Map);
            Assert.Equal(new MapPosition(40, 5), field.PlayerEntity.Position);
            Assert.Equal((byte)1, field.PlayerEntity.Motion.Facing);
            Assert.Equal(new MapId("map-15"), session.Current.Story.EgressMap);
            Assert.Equal(outcome == "defeat" ? 30u : 60u, field.Party.Gold);
            Assert.Contains(811, session.Current.Story.Flags); Assert.Contains(82, session.Current.Story.Flags);
            var cold = ColdRestore(session);
            Assert.Equal(new MapId("map-15"), cold.Current.Story.EgressMap);
            Accept(cold, new Move(ExplorationDirection.South)); Complete(cold);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void LastEnemyPoisonSuffixReturnsWithoutRequiringAnotherDefeatedHook()
    {
        var session = Enter(ReadSelected());
        var battle = session.Current.Battle;
        var last = new ActorRef("enemy-0");
        session = ColdBattle(session, battle.With(actors: battle.Actors.Select(a => a.IsAlly ? a :
            a.With(hp: a.Actor == last ? (ushort)1 : (ushort)0,
                status: a.Actor == last ? PoisonTurnRules.Status : a.Status))));
        for (int turn = 0; session.Current.BattleScene?.IsPoisonTurn != true; turn++)
        {
            Assert.True(turn < 12);
            Accept(session, new Confirm()); Accept(session, new ChooseAction(SessionAction.Stay)); Accept(session, new Confirm());
            Complete(session, until: s => s.HasBattleControl || s.BattleScene?.IsPoisonTurn == true);
        }
        Assert.Equal(last, session.Current.BattleScene!.Actor);
        Complete(session);
        Assert.Equal(new MapId("map-2"), session.Current.Exploration!.Map);
        Assert.Contains(531, session.Current.Story.Flags);
        Assert.DoesNotContain(431, session.Current.Story.Flags);
        ColdRestore(session);
    }

    internal static GameSession Enter(ExplorationReadAccepted admitted, bool repeat = false)
    {
        // Controlled lawful pre-state at the real castle exit; Move drives the actual warp/admission.
        var session = StartAt(admitted, 36, new(20, 30),
            [..RainFlags, 431, 811, 82, 433, 434, ..repeat ? new[] { 481, 531 } : []], 3, 15);
        Accept(session, new Move(ExplorationDirection.South));
        var texts = new List<(int Id, int? Speaker)>();
        Complete(session, texts, s => s.HasBattleControl);
        if (!repeat) Assert.All(Enumerable.Range(2811, 34), id => Assert.Contains(texts, t => t.Id == id));
        else Assert.DoesNotContain(texts, t => t.Id is >= 2811 and <= 2844);
        return session;
    }

    internal static GameSession ColdBattle(GameSession session, EngineBattleState battle)
    {
        var visuals = session.Definition.Exploration!.Visuals!;
        int command = visuals.Maps[new("map-2")].Music[0].Battle;
        string cue = visuals.Audio.Single(row => row.Value.Command == command).Key;
        Accept(session, new ObserveBattleMusic(new("map-2"), 0, new(cue, [])));
        var now = session.Current; var actor = battle.GetActor(now.Selection!.Actor);
        var controlled = new SessionSnapshot(now.SessionId, now.Revision, now.ObservationSequence,
            new ActiveBattle(battle, new(actor.Actor, BattleMovement.Preview(battle, actor.Actor, actor.Position!),
                BattleSelectionStage.Movement)), now.Story, SessionStopReason.PlayerInput);
        var saved = BattleSave.Capture(session.Definition, controlled, session.Rules, controlled.SessionId, controlled.Revision);
        Assert.Null(saved.Error);
        var wire = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, saved.Data!)), 1);
        return Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(session.Definition, wire, session.Rules)).Session;
    }
}
