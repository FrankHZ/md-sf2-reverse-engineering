using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle30RulesTests
{
    [Fact]
    public void ZalbardCriticalAddsOneQuarterBeforeDownwardVariance()
    {
        var rule = PhysicalCriticalRule.Zalbard;
        var hit = PhysicalStrikeRules.Resolve(60, 20, 200, 256, 0x03200000, 32,
            rule.ChanceDenominator, rule.DamageBonusShift);
        Assert.False(hit.Dodged);
        Assert.True(hit.Critical);
        Assert.Equal(39, hit.Damage);
        Assert.Equal((ushort)161, hit.Hp);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void AllSixShrineWarpsKeepAreaAndReturnPopulationCoherent()
    {
        var admitted = ReadSelected();
        int[] flags = [0, 1, 2, 7, 32, 33, 34, 39, 80, 83, 399, 480, 530, 700, 840];
        foreach (var (x, y, direction, map, toX, toY, area) in new[] {
            (2,15,ExplorationDirection.North,1,48,30,2),
            (20,15,ExplorationDirection.North,1,27,8,1),
            (48,30,ExplorationDirection.South,1,2,15,0),
            (27,8,ExplorationDirection.South,1,20,15,0),
            (10,31,ExplorationDirection.South,0,14,12,0),
            (12,31,ExplorationDirection.South,0,15,12,0) })
        {
            var session = StartAt(admitted, 1, new(x,y), flags, 1, 15);
            Accept(session, new Move(direction)); Complete(session);
            Assert.Equal(new MapId($"map-{map}"), session.Current.Exploration!.Map);
            Assert.Equal(new MapPosition(toX,toY), session.Current.Exploration.PlayerEntity.Position);
            Assert.Equal(area, session.Current.Exploration.Definition.SelectSceneArea(session.Current.Exploration.PlayerEntity.Position).Index);
            Assert.Contains(530, session.Current.Story.Flags);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void RepeatBattlePaysEgressAndWingAndLosesGoldAtEachRealRainAnchor()
    {
        var admitted = ReadSelected();
        foreach (int anchor in new[] { 2, 15, 36 })
        foreach (string outcome in new[] { "egress", "wing", "defeat" })
        {
            var session = Enter(admitted, 14, true, anchor);
            for (int turn = 0; session.Current.Selection!.Actor != new ActorRef("ally-0"); turn++)
            {
                Assert.True(turn < 12);
                Accept(session, new Confirm()); Accept(session, new ChooseAction(SessionAction.Stay)); Accept(session, new Confirm());
                Complete(session, until: s => s.HasBattleControl);
            }
            var current = session.Current;
            var player = current.Battle.GetActor(new("ally-0"));
            int wingSlot = player.SourceLoadout!.Items.ToList().FindIndex(word => (word & 127) == 127);
            Assert.True(wingSlot >= 0);
            var changed = outcome switch
            {
                "wing" => player.With(sourceLoadout: new(player.SourceLoadout.Items.Select((word, index) => index == wingSlot ? (ushort)4 : word), player.SourceLoadout.Spells)),
                "defeat" => player.With(hp: 1, status: PoisonTurnRules.Status),
                _ => player,
            };
            var battle = current.Battle.With(actors: current.Battle.Actors.Select(a => a.Actor == player.Actor ? changed : a));
            session = ColdBattle(session, battle);
            byte mp = session.Current.Battle.GetActor(player.Actor).Mp;
            Accept(session, new Confirm());
            if (outcome == "defeat") Accept(session, new ChooseAction(SessionAction.Stay));
            else
            {
                Accept(session, outcome == "wing" ? new SelectItem(wingSlot) : new SelectSpell(new("egress", 1)));
                Accept(session, new SelectTarget(player.Actor));
            }
            Accept(session, new Confirm());
            if (outcome != "defeat")
            {
                Assert.NotNull(session.Current.BattleRetreat);
                if (outcome == "egress")
                {
                    Assert.Equal((byte)8, session.Current.BattleRetreat!.PaidMp);
                    Assert.Equal(mp - 8, session.Current.Battle.GetActor(player.Actor).Mp);
                }
                else Assert.Equal((ushort)127, session.Current.Battle.GetActor(player.Actor).SourceLoadout!.Items[wingSlot]);
            }
            Complete(session);
            var field = session.Current.Exploration!;
            Assert.Equal(new MapId($"map-{anchor}"), field.Map);
            Assert.Equal($"ms-map{anchor}-flag530", field.Definition.Body.Setup!.Value);
            Assert.Equal(field.Definition.ChurchSavepoint!.Position, field.PlayerEntity.Position);
            Assert.Contains(530, session.Current.Story.Flags);
            var bowie = field.Party.Actors.Single(a => a.Actor == player.Actor);
            Assert.True(bowie.Hp > 0);
            Assert.Equal(outcome == "defeat" ? 50u : 101u, field.Party.Gold);
            if (outcome == "egress") Assert.Equal(player.MaxMp, bowie.Mp);
            if (outcome == "wing") Assert.Equal((ushort)127, bowie.SourceLoadout!.Items[wingSlot]);
            Accept(session, new Move(ExplorationDirection.South)); Complete(session);
            ColdRestore(session);
        }
    }

    private static GameSession ColdBattle(GameSession session, EngineBattleState battle)
    {
        var visuals = session.Definition.Exploration!.Visuals!;
        if (session.Current.Story.Music is { } music)
            Accept(session, new ObserveBattleMusic(music.Map, music.Area, new(music.Cue, music.Previous)));
        else
        {
            int command = visuals.Maps[new("map-1")].Music[0].Battle;
            string cue = visuals.Audio.Single(row => row.Value.Command == command).Key;
            Accept(session, new ObserveBattleMusic(new("map-1"), 0, new(cue, [])));
        }
        var now=session.Current;
        var player=battle.GetActor(now.Selection!.Actor);
        var state=new SessionSnapshot(now.SessionId,now.Revision,now.ObservationSequence,
            new ActiveBattle(battle,new(player.Actor,BattleMovement.Preview(battle,player.Actor,player.Position!),BattleSelectionStage.Movement)),
            now.Story,SessionStopReason.PlayerInput);
        var capture=BattleSave.Capture(session.Definition,state,session.Rules,state.SessionId,state.Revision);
        Assert.Null(capture.Error);
        var wire=OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(new BattleSaveRecord(1,1,DateTimeOffset.UnixEpoch,capture.Data!)),1);
        return Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(session.Definition,wire,session.Rules)).Session;
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void ActiveZalbardAndHarpyUseTheirActualSpellBooks()
    {
        var session = Enter(ReadSelected(), 14, true);
        foreach (var (actor, spell) in new[] { ("enemy-0", "bolt"), ("enemy-6", "freeze") })
        foreach (byte rank in new byte[] { 2, 1, 0 })
        {
            var original = session.Current.Battle;
            var enemy = original.GetActor(new(actor));
            byte mp = rank == 2 ? enemy.Mp : rank == 1 ? original.Definition.AttackSpells[new(spell, 1)].MpCost : (byte)0;
            var battle = original.With(mainSeed: 0x07D00000, actors: original.Actors.Select(a => a.Actor == enemy.Actor
                ? a.With(mp: mp, position: new(11, 13), activationWord: (ushort)(a.ActivationWord!.Value | 1))
                : a.Actor == new ActorRef("ally-0") ? a.With(position: new(11, 15))
                : a.Position == new MapPosition(11, 13) ? a.With(position: enemy.Position) : a));
            var decision = new SourceEnemyAi().Decide(battle, enemy.Actor, session.Rules.Physical, session.Rules.Actions);
            Assert.True(!battle.Actors.Any(a => a.Actor != enemy.Actor && a.Hp > 0 && a.Position == decision.Destination),
                $"{actor}/{rank}: destination {decision.Destination}; occupants {string.Join(',', battle.Actors.Where(a => a.Position == decision.Destination).Select(a => a.Actor))}");
            decision.Validate(battle, enemy.Actor);
            if (rank == 0)
            {
                Assert.NotEqual(BattleActionKind.AttackSpell, decision.ChosenAction?.Kind);
                Assert.Equal(mp, decision.Battle.GetActor(enemy.Actor).Mp);
                continue;
            }
            Assert.Equal(new BattleActionRef(BattleActionKind.AttackSpell, new(spell, rank)), decision.ChosenAction);
            var offer = decision.ChosenAction!.Value;
            var rule = session.Rules.Actions.Single(r => r.Kind == offer.Kind);
            var result = BattleActionRules.Prepare(rule, decision.Battle, enemy.Actor, decision.Destination,
                offer, decision.Target!.Value, session.Rules.Progression);
            var committed = result.ApplySpellCost(result.Prepared);
            Assert.Equal(mp - original.Definition.AttackSpells[offer.Spell!.Value].MpCost, committed.GetActor(enemy.Actor).Mp);
            Assert.Contains(result.Reactions, reaction => reaction.Kind == BattleReactionKind.Damage && reaction.HpAfter < reaction.HpBefore);
            foreach (var reaction in result.Reactions)
            {
                committed = result.ApplyReaction(committed, reaction);
                Assert.Equal(reaction.HpAfter, committed.GetActor(reaction.Target).Hp);
            }
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void BothNorthernEntriesRunTheFullOpeningAndLeaderVictoryReturnsToAFreshShrine()
    {
        var admitted = ReadSelected();
        foreach (bool repeat in new[] { false, true })
        {
            var session = Enter(admitted, repeat ? 15 : 14, repeat);
            var battle = session.Current.Battle;
            Assert.Equal("battle-30", battle.Definition.Encounter);
            Assert.Contains(480, session.Current.Story.Flags);
            Assert.Equal(repeat, session.Current.Story.Flags.Contains(530));
            Assert.Equal(!repeat, session.Current.Story.Flags.Contains(430));
            var boss = battle.GetActor(new("enemy-0"));
            var hidden = battle.GetActor(new("enemy-15"));
            Assert.Equal((ushort)0, hidden.Hp);
            Assert.True(hidden.Position is null || hidden.Position.X < 0);
            // The hidden source slot is not initialized until an actual spawn; its retained
            // definition carries the item without granting it to the live inactive record.
            Assert.Equal((byte)123, (byte)(hidden.Definition.SourceLoadout!.Items[0] & 127));
            Assert.Equal(2, battle.Queue.Count(row => row.Actor == boss.Actor));
            Assert.Equal((4, 4, 8, 4), (boss.Definition.Physical!.Critical.ChanceDenominator,
                boss.Definition.Physical.Critical.DamageBonusDenominator,
                boss.Definition.Physical.Critical.DoubleChanceDenominator,
                boss.Definition.Physical.Critical.CounterChanceDenominator));
            var player = battle.GetActor(session.Current.Selection!.Actor);
            var near = new[] { new MapPosition(10, 7), new MapPosition(11, 8), new MapPosition(11, 6) }
                .First(p => battle.Actors.All(a => a.Actor == player.Actor || a.Position != p));
            var actors = battle.Actors.Select(a => a.Actor == player.Actor ? a.With(position: near)
                : a.Actor == boss.Actor ? a.With(hp: 1) : a).ToArray();
            var controlledBattle = battle.With(actors: actors);
            if (session.Current.Story.Music is { } music)
                Accept(session, new ObserveBattleMusic(music.Map, music.Area, new(music.Cue, music.Previous)));
            else
            {
                var visuals = admitted.Definition.Exploration!.Visuals!;
                int command = visuals.Maps[new("map-1")].Music[0].Battle;
                string cue = visuals.Audio.Single(row => row.Value.Command == command).Key;
                Accept(session, new ObserveBattleMusic(new("map-1"), 0, new(cue, [])));
            }
            var current = session.Current;
            var controlled = new SessionSnapshot(current.SessionId, current.Revision, current.ObservationSequence,
                new ActiveBattle(controlledBattle, new(player.Actor, BattleMovement.Preview(controlledBattle, player.Actor, near),
                    BattleSelectionStage.Movement)), current.Story, SessionStopReason.PlayerInput);
            var saved = BattleSave.Capture(session.Definition, controlled, session.Rules, controlled.SessionId, controlled.Revision);
            Assert.Null(saved.Error);
            var wire = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(new BattleSaveRecord(1, 1,
                DateTimeOffset.UnixEpoch, saved.Data!)), 1);
            var cold = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(session.Definition, wire, session.Rules)).Session;
            var seed = cold.Current.Battle.GetActor(new("ally-0")).Position!;
            Assert.Equal(14, cold.Current.Battle.Actors.Count(a => !a.IsAlly && a.Actor != boss.Actor && a.Hp > 0));
            Accept(cold, new Confirm()); Accept(cold, new ChooseAction(SessionAction.PhysicalAttack));
            Accept(cold, new SelectTarget(boss.Actor)); Accept(cold, new Confirm());
            var texts = new List<(int Id, int? Speaker)>();
            Complete(cold, texts);
            Assert.Equal(new MapId("map-1"), cold.Current.Exploration!.Map);
            Assert.Equal(seed, cold.Current.Exploration.PlayerEntity.Position);
            Assert.Contains(530, cold.Current.Story.Flags); Assert.DoesNotContain(430, cold.Current.Story.Flags);
            Assert.Equal(!repeat, texts.Any(t => t.Id == 2765));
            if (!repeat) Assert.All(Enumerable.Range(2765, 46), id => Assert.Contains(texts, t => t.Id == id));
            Assert.DoesNotContain(cold.Current.Exploration.AllEntities, e => e.Sprite is 155 or 172 or 215);
            var before = cold.Current.Exploration.PlayerEntity.Position;
            Accept(cold, new Move(ExplorationDirection.South)); Complete(cold);
            Assert.NotEqual(before, cold.Current.Exploration.PlayerEntity.Position);
            Accept(cold, new Search()); Complete(cold);
            ColdRestore(cold);
        }
    }

    internal static GameSession Enter(ExplorationReadAccepted admitted, int column, bool repeat, int anchor = 15)
    {
        var map = admitted.Definition.Exploration!.Maps[new("map-0")]; var palette = map.BasePalette!;
        var supplied = admitted.Start.Party;
        var party = new BattleStartInput(supplied.Encounter, supplied.Actors, 123, 456, 101,
            supplied.NewBattle! with { Origin = BattleStartOrigin.NewGame, BridgeBoundary = "",
                AlreadyRefreshedAllies = true, RosterOnly = true, SkipIntro = false },
            supplied.ActiveAllies, supplied.ItemCustody, supplied.StoryFlags, supplied.Visuals,
            supplied.RetainedSourceSlots, supplied.DeathCredit);
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(column, 12), 1, 32,
            [0, 1, 2, 7, 32, 33, 34, 39, 80, 83, 399, 430, 529, 700, 801, 840, .. repeat ? new[] { 480, 530 } : []], party,
            display: new(3, palette, palette, FullFadeVisibility.BaseRestored), textSettings: new(2, 0, 0),
            stepCounter: 0, egressMap: new($"map-{anchor}"));
        var session = Assert.IsType<SessionStarted>(GameSession.Start(admitted.Definition, start)).Session;
        Complete(session);
        Accept(session, new Move(ExplorationDirection.North));
        var texts = new List<(int Id, int? Speaker)>();
        Complete(session, texts, current => current.HasBattleControl);
        if (!repeat) Assert.All(Enumerable.Range(2760, 5), id => Assert.Contains(texts, t => t.Id == id));
        else Assert.DoesNotContain(texts, t => t.Id is >= 2760 and <= 2764);
        return session;
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void TayaEntryPointsKeepMembershipCapacityAndSceneCompletionSeparate()
    {
        var admitted = ReadSelected();
        foreach (var (search, capacity, joined, complete) in new[] {
            (false,11,false,false), (true,12,false,false), (true,11,true,false),
            (false,11,false,true), (true,11,true,true) })
        {
            int[] flags = [.. Enumerable.Range(0, capacity), .. Enumerable.Range(32, capacity),
                80, 83, 399, 530, 700, .. joined ? new[] { 21 } : [], .. complete ? new[] { 841 } : []];
            var session = StartAt(admitted, 1, new(44, 27), flags, 1, 15);
            var before = session.Current.Exploration!.Party;
            var texts = new List<(int Id, int? Speaker)>();
            Accept(session, search ? new Search() : new Interact(new("entity-136")));
            Complete(session, texts);
            Assert.Contains(841, session.Current.Story.Flags);
            Assert.Equal(joined || !complete, session.Current.Story.Flags.Contains(21));
            Assert.Equal(!complete && capacity < 12, session.Current.Story.Flags.Contains(53));
            Assert.Equal(before.Actors, session.Current.Exploration!.Party.Actors);
            Assert.Equal(before.Gold, session.Current.Exploration.Party.Gold);
            if (!complete) Assert.All(Enumerable.Range(3649, 16), id => Assert.Contains(texts, t => t.Id == id));
            Accept(session, new Move(ExplorationDirection.South)); Complete(session);
            var cold = ColdRestore(session);
            Assert.Contains(841, cold.Current.Story.Flags);
            Accept(cold, new Move(ExplorationDirection.South)); Complete(cold);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void ShrineLoreAndChestSearchRemainRepeatableWithoutDuplicateRewards()
    {
        var admitted = ReadSelected();
        int[] flags = [0, 1, 2, 7, 32, 33, 34, 39, 80, 83, 399, 530, 700];
        foreach (var (id, x, y, face) in new[] { (128,41,9,1),(129,43,9,1),(130,44,10,0),(131,44,13,0),
            (132,43,16,1),(133,41,16,1),(134,40,13,2),(135,40,10,2) })
        {
            var session = StartAt(admitted, 1, new(x,y), flags, (byte)face, 15);
            for (int i=0;i<2;i++)
            {
                var texts = new List<(int Id,int? Speaker)>();
                Accept(session, new Interact(new($"entity-{id}"))); Complete(session,texts);
                Assert.Contains(texts, t => t.Id == 3665 + 2*(id-128));
                Assert.Contains(texts, t => t.Id == 3666 + 2*(id-128));
            }
        }
        foreach (var (x,y,flag) in new[] { (3,16,180),(19,16,204),(32,35,181),(34,35,182) })
        {
            var session = StartAt(admitted, 1, new(x,y),flags,1,15);
            Accept(session,new Search()); Complete(session);
            Assert.Contains(flag,session.Current.Story.Flags);
            var party=session.Current.Exploration!.Party;
            Accept(session,new Search()); Complete(session);
            Assert.Equal(party.Actors,session.Current.Exploration!.Party.Actors);
            ColdRestore(session);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void FullPacksLeaveEachShrineChestUnclaimedUntilAnActualSlotIsFreed()
    {
        var admitted = ReadSelected();
        var source = admitted.Start;
        var full = source.Party.WithResources(source.Party.Actors.Select(a => a with {
            SourceLoadout = new BattleSourceLoadout(a.SourceLoadout!.Items.Select(word =>
                (word & 127) == 127 ? (ushort)0 : word), a.SourceLoadout.Spells) }).ToArray(), 60);
        admitted = admitted with { Start = new(source.Map, source.Player, source.Position, source.Facing,
            source.Speed, source.Flags, full) };
        foreach (var (x,y,flag,item) in new[] { (3,16,180,65),(19,16,204,123),(32,35,181,9),(34,35,182,1) })
        {
            var session = StartAt(admitted, 1, new(x,y), [0,32,80,83,399,530,700], 1,15);
            var before = session.Current.Exploration!.Party;
            Accept(session, new Search()); Complete(session);
            Assert.DoesNotContain(flag, session.Current.Story.Flags);
            Assert.Equal(before.Actors, session.Current.Exploration!.Party.Actors);
            var leader = before.Actors.Single(a => a.Actor == new ActorRef("ally-0"));
            int slot = leader.SourceLoadout!.Items.ToList().FindIndex(word => word == 0);
            Assert.True(slot >= 0);
            Accept(session, new FieldDrop(leader.Actor, slot, 0));
            Accept(session, new Search()); Complete(session);
            Assert.Contains(flag, session.Current.Story.Flags);
            var received = session.Current.Exploration.Party.Actors.Single(a => a.Actor == leader.Actor).SourceLoadout!.Items;
            Assert.Equal(leader.SourceLoadout.Items.Count(word => (word & 127) == item) + 1,
                received.Count(word => (word & 127) == item));
            Assert.DoesNotContain(received, word => (word & 127) == 127);
            ColdRestore(session);
        }
    }

    private static void Complete(GameSession session, List<(int Id, int? Speaker)>? texts = null,
        Func<SessionSnapshot, bool>? until = null)
    {
        until ??= s => s.CanWaitAtInput;
        do
        {
            MitulaReturnTests.Complete(session, texts, s => until(s) || s.Story.Wait is FieldSearchWait);
            if (session.Current.Story.Wait is FieldSearchWait search) Accept(session, new Acknowledge(search.Token));
        } while (!until(session.Current));
    }
}
