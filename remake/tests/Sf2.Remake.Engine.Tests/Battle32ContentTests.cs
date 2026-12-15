using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

// Finite actual private reader/session observation, not a producer or verifier test.
public sealed class Battle32ContentTests
{
    internal static readonly int[] Flags = [..Battle31ContentTests.RainFlags, 527, 531, 811, 82];

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void PairedCatalogResolvesChapterDialogueAndBothBoundaryDisclosures()
    {
        var definition = ReadSelected().Definition;
        var admitted = DisplayCatalogReader.Read(File.ReadAllBytes(Environment.GetEnvironmentVariable("SF2_DISPLAY_CATALOG")!), definition);
        Assert.Null(admitted.Error);
        var source = definition.Exploration!;
        foreach (int id in Enumerable.Range(2845, 21).Concat([60009, 60010]))
        {
            var names = source.TextTokens[id].Select((token, index) => (token, index))
                .Where(pair => pair.token.Kind == ExplorationTextTokenKind.MemberName && pair.token.Member is not null)
                .Select(pair => new DisplayNameBinding(pair.index, pair.token.Member!.Value,
                    source.MemberNames[pair.token.Member.Value], null)).ToArray();
            var resolved = admitted.Catalog!.Resolve(id, source, names, reflow: true);
            Assert.True(resolved.Reason is null, $"{id}: {resolved.Reason}");
            Assert.Equal("zh-CN", resolved.EffectiveLocale);
            Assert.NotEmpty(resolved.Text);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void LegalVictoryRunsFullAfterAndColdFieldReturnsFromBothMounDoors()
    {
        var admitted = ReadSelected();
        var session = Enter(admitted);
        var battle = session.Current.Battle;
        var player = battle.GetActor(session.Current.Selection!.Actor);
        session = ColdBattle(session, battle.With(mainSeed: 123, actors: battle.Actors.Select(a =>
            a.Actor == player.Actor ? a.With(position: new(5, 40)) :
            a.Actor == new ActorRef("enemy-0") ? a.With(position: new(5, 39), hp: 1) : a)));
        var texts = new List<(int Id, int? Speaker)>();
        Accept(session, new Confirm()); Accept(session, new ChooseAction(SessionAction.PhysicalAttack));
        Accept(session, new SelectTarget(new("enemy-0"))); Accept(session, new Confirm()); Complete(session, texts);
        Assert.Equal(new MapId("map-74"), session.Current.Exploration!.Map);
        Assert.All(Enumerable.Range(2853, 13), id => Assert.Contains(texts, t => t.Id == id));
        Assert.Contains(texts, t => t.Id == 446);
        Assert.Contains(532, session.Current.Story.Flags); Assert.DoesNotContain(432, session.Current.Story.Flags);
        Assert.Contains(23, session.Current.Story.Flags); Assert.DoesNotContain(55, session.Current.Story.Flags);
        Assert.Contains(82, session.Current.Story.Flags); Assert.DoesNotContain(22, session.Current.Story.Flags);
        Assert.Equal(new MapId("map-15"), session.Current.Story.EgressMap);
        var cold = ColdRestore(session);
        Walk(cold, ExplorationDirection.South);
        var map = cold.Definition.Exploration!.Maps[new("map-74")];
        var layout = FieldLayout.Load(map, cold.Current.Story.Flags);
        var west = Enumerable.Range(0, 64).Select(y => new MapPosition(1,y)).First(p =>
            map.Traversal.IsWithinActiveArea(p) && !OriginalMapTraversal.IsBlocked(layout,p) && (layout[0,p.Y] & 0x3c00) == 0x1000);
        foreach (var edge in new[] { (new MapPosition(5,25), ExplorationDirection.West),
                                     (new MapPosition(3,24), ExplorationDirection.South),
                                     (west, ExplorationDirection.West) })
        {
            var start = new ExplorationStartInput(map.Map, new("entity-0"), edge.Item1, 2, 32,
                cold.Current.Story.Flags, cold.Current.Exploration!.Party,
                display: cold.Current.Story.Display, textSettings: cold.Current.Story.TextSettings,
                stepCounter: 0, egressMap: cold.Current.Story.EgressMap);
            var begun = GameSession.Start(cold.Definition, start);
            Assert.True(begun is SessionStarted, $"{edge.Item1}: {(begun as SessionStartFailed)?.Failure}");
            var boundary = ((SessionStarted)begun).Session;
            Complete(boundary);
            var flags = boundary.Current.Story.Flags.ToArray();
            var feedback = new List<(int Id, int? Speaker)>();
            Accept(boundary, new Move(edge.Item2)); Complete(boundary, feedback);
            Assert.Contains(feedback, t => t.Id == (edge.Item1 == west ? 60010 : 60009));
            Assert.Equal(map.Map, boundary.Current.Exploration!.Map);
            Assert.Equal(flags, boundary.Current.Story.Flags);
            Assert.True(boundary.Current.CanWaitAtInput);
        }
        foreach (var seam in new[] { (78, 74, ExplorationDirection.North), (78, 70, ExplorationDirection.South),
                                     (78, 72, ExplorationDirection.West), (15, 74, ExplorationDirection.South) })
        {
            var from = cold.Definition.Exploration.Maps[new($"map-{seam.Item1}")];
            var to = cold.Definition.Exploration.Maps[new($"map-{seam.Item2}")];
            var left = FieldLayout.Load(from,cold.Current.Story.Flags);
            var right = FieldLayout.Load(to,cold.Current.Story.Flags);
            MapPosition origin;
            if (seam.Item1 == 15) origin = new(31,30);
            else
            {
                origin = Enumerable.Range(1,62).Select(axis => seam.Item3 switch {
                    ExplorationDirection.West => new MapPosition(1,axis),
                    ExplorationDirection.North => new MapPosition(axis,1), _ => new MapPosition(axis,62) }).First(p =>
                    from.Traversal.IsWithinActiveArea(p) && !OriginalMapTraversal.IsBlocked(left,p) &&
                    !OriginalMapTraversal.IsBlocked(right,seam.Item3 switch {
                        ExplorationDirection.West => new(62,p.Y), ExplorationDirection.North => new(p.X,62), _ => new(p.X,1) }));
            }
            var start = new ExplorationStartInput(from.Map,new("entity-0"),origin,0,32,cold.Current.Story.Flags,cold.Current.Exploration!.Party,
                display: cold.Current.Story.Display,textSettings: cold.Current.Story.TextSettings,stepCounter:0,egressMap:cold.Current.Story.EgressMap);
            var travel = Assert.IsType<SessionStarted>(GameSession.Start(cold.Definition,start)).Session;
            Complete(travel); Walk(travel,seam.Item3);
            Assert.Equal(to.Map,travel.Current.Exploration!.Map);
            Walk(travel,seam.Item3 switch { ExplorationDirection.North => ExplorationDirection.South,
                ExplorationDirection.South => ExplorationDirection.North, _ => ExplorationDirection.East });
            Assert.Equal(from.Map,travel.Current.Exploration!.Map);
            Assert.Equal(cold.Current.Story.EgressMap,travel.Current.Story.EgressMap);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void PaidEgressWingAndPoisonDefeatReturnToPacalonWithoutMovingChurch()
    {
        var admitted = ReadSelected();
        foreach (string ending in new[] { "egress", "wing", "defeat" })
        {
            var session = Enter(admitted);
            for (int turn = 0; session.Current.Selection!.Actor != new ActorRef("ally-0"); turn++)
            {
                Assert.True(turn < 12);
                Accept(session, new Confirm()); Accept(session, new ChooseAction(SessionAction.Stay)); Accept(session, new Confirm());
                Complete(session, until: current => current.HasBattleControl);
            }
            var battle = session.Current.Battle; var leader = battle.GetActor(new("ally-0"));
            int slot = leader.SourceLoadout!.Items.ToList().FindIndex(word => (word & 127) == 127);
            Assert.True(slot >= 0);
            var changed = ending switch {
                "wing" => leader.With(sourceLoadout: new(leader.SourceLoadout.Items.Select((v,i) => i == slot ? (ushort)4 : v), leader.SourceLoadout.Spells)),
                "defeat" => leader.With(hp: 1, status: PoisonTurnRules.Status), _ => leader };
            session = ColdBattle(session, battle.With(actors: battle.Actors.Select(a => a.Actor == leader.Actor ? changed : a)));
            Accept(session, new Confirm());
            if (ending == "defeat") Accept(session, new ChooseAction(SessionAction.Stay));
            else
            {
                Accept(session, ending == "wing" ? new SelectItem(slot) : new SelectSpell(new("egress", 1)));
                Accept(session, new SelectTarget(leader.Actor));
            }
            Accept(session, new Confirm());
            if (ending == "egress") Assert.Equal(leader.Mp - 8, session.Current.Battle.GetActor(leader.Actor).Mp);
            if (ending == "wing") Assert.Equal((ushort)127, session.Current.Battle.GetActor(leader.Actor).SourceLoadout!.Items[slot]);
            Complete(session);
            Assert.Equal(new MapId("map-2"), session.Current.Exploration!.Map);
            Assert.Equal(new MapPosition(41, 10), session.Current.Exploration.PlayerEntity.Position);
            Assert.Equal(new MapId("map-15"), session.Current.Story.EgressMap);
            Assert.Equal(ending == "defeat" ? 30u : 60u, session.Current.Exploration.Party.Gold);
            Walk(ColdRestore(session), ExplorationDirection.South);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void AdmittedDarkSniperAndAbsentClearRetainTheirRealSceneResourcesOnRetry()
    {
        var admitted = ReadSelected();
        var definition = admitted.Definition;
        var source = definition.Encounters["battle-27"];
        var defaults = definition.EncounterStarts[source.Encounter];
        var party = admitted.Start.Party;
        var policy = party.NewBattle! with { SkipIntro = false, BeforeBattleRouted = true };
        var sourceBattle = BattleTurnFlow.Start(source, new(source.Encounter, defaults.Actors, 123, 456, 60,
            policy, [new("ally-0")], party.ItemCustody, storyFlags: [0,32], deathCredit: new(null)));
        var carry = RetainedEnemySlot.Capture(sourceBattle, null)!;
        Assert.Equal((byte)62, carry.Deployment.SourceEnemy);
        var target = definition.Encounters["battle-32"];
        var session = Enter(admitted);
        foreach (bool clear in new[] { false, true })
        {
            var absent = source.WithDeployments(source.Deployments.Where(d => d.ProcessingOrder != 143));
            var value = clear ? RetainedEnemySlot.Capture(new(absent, sourceBattle.Actors.Where(a => a.ProcessingOrder != 143),
                0,0,0,[],0,60), carry)! : carry;
            var carried = party.Actors.ToDictionary(a => a.Actor);
            var starts = definition.EncounterStarts[target.Encounter].Actors.Select(a => a.Actor == value.Deployment.Actor ? value.Start() :
                carried.TryGetValue(a.Actor, out var ally) ? ally with { PositionOverride = null } : a);
            var retry = BattleTurnFlow.Start(target, new(target.Encounter, starts, 123,456,60,policy,
                [new("ally-0")], party.ItemCustody, storyFlags: [0,23,32], deathCredit: new(null), retainedEnemy143: value));
            var live = retry.Actors.Single(a => a.ProcessingOrder == 143);
            Assert.Equal(clear ? 0 : carry.Actor.Hp, live.Hp);
            Assert.False(BattleActivationRules.BeforeRound(retry).Regions!.Flags[2]);
            var scene = definition.ScenesFor(retry.Definition)!;
            var original = definition.ScenesFor(source)!;
            Assert.Equal(original.EnemyNames![live.Actor], scene.EnemyNames![live.Actor]);
            Assert.Equal(original.Enemies[live.Actor], scene.Enemies[live.Actor]);
            Assert.Equal(original.FieldDeath!.EnemySprites[live.Actor], scene.FieldDeath!.EnemySprites[live.Actor]);
            Assert.All(scene.Enemies[live.Actor].Frames.Concat(scene.Enemies[live.Actor].WeaponFrames), id => Assert.True(scene.Rasters.ContainsKey(id)));
            var flags = Flags.Concat([23]).ToArray();
            retry = BattleMapLayout.Install(retry, BattleMapLayout.Select(definition, retry.Definition), flags);
            var story = session.Current.Story.Copy(null, flags: flags,
                partyLists: MapPartyMembership.Rebuild(flags,definition.Exploration!.PartyFlags!),
                fieldPlayer: session.Current.Story.FieldPlayer! with { RetainedEnemy143 = value });
            var ready = retry.With(round:1,queue:[new(new("ally-0"),20),new(null,255)],cursor:0);
            var cold = ColdBattle(session,ready,new("ally-0"),story);
            Assert.Equal((byte)62,cold.Current.Battle.Actors.Single(a => a.ProcessingOrder == 143).Deployment.SourceEnemy);
            if (!clear) Assert.Equal(live.Actor, cold.Current.Battle.Visuals!.Resolve(live.Actor).Appearance);
            Accept(cold,new Confirm());
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void NormalRainExitRunsOpeningAndRegionConversionThroughTheWorldAuthority()
    {
        var admitted = ReadSelected();
        var session = Enter(admitted);
        Assert.Equal(16, session.Current.Battle.Actors.Count(a => !a.IsAlly));
        var slots = session.Current.Battle.Definition.Initialization!.SourceCombatants!;
        Assert.All(Enumerable.Range(128, 32), slot => Assert.Equal(slot < 144, slots.ContainsKey(slot)));
        Assert.DoesNotContain(22, session.Current.Story.Flags);
        var before = session.Current.Battle;
        var leader = before.GetActor(session.Current.Selection!.Actor);
        var changed = before.With(actors: before.Actors.Select(a => a.Actor == leader.Actor ? a.With(position: new(1, 33)) : a));
        session = ColdBattle(session, changed);
        for (int turn = 0; !session.Current.Story.Flags.Contains(386); turn++)
        {
            Assert.True(turn < 12);
            Accept(session, new Confirm()); Accept(session, new ChooseAction(SessionAction.Stay)); Accept(session, new Confirm());
            Complete(session, until: current => current.HasBattleControl);
        }
        Assert.Contains(386, session.Current.Story.Flags);
        Assert.Contains(23, session.Current.Story.Flags);
        Assert.Contains(55, session.Current.Story.Flags);
        var battle = session.Current.Battle;
        Assert.Equal(BattleControl.Automatic, battle.GetActor(new("ally-23")).Control);
        Assert.Equal(battle.Visuals!.Resolve(new("enemy-15")), battle.Visuals.Resolve(new("ally-23")));
        var cold = ColdBattle(session, battle);
        Assert.Equal(battle.Visuals.Resolve(new("ally-23")), cold.Current.Battle.Visuals!.Resolve(new("ally-23")));
        Assert.Equal(BattleControl.Automatic, cold.Current.Battle.GetActor(new("ally-23")).Control);
        Accept(cold, new Confirm());
    }

    internal static GameSession Enter(ExplorationReadAccepted admitted)
    {
        var session = StartAt(admitted, 2, new(21, 30), Flags, 3, 15);
        Walk(session, ExplorationDirection.South);
        Assert.Equal(new MapId("map-78"), session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(22, 16), session.Current.Exploration.PlayerEntity.Position);
        Walk(session, ExplorationDirection.West, 2);
        Walk(session, ExplorationDirection.North, 16);
        Assert.Equal(new MapId("map-74"), session.Current.Exploration!.Map);
        var texts = new List<(int Id, int? Speaker)>();
        Accept(session, new Move(ExplorationDirection.North));
        Complete(session, texts, current => current.HasBattleControl);
        Assert.Equal("battle-32", session.Current.Battle.Definition.Encounter);
        Assert.All(Enumerable.Range(2845, 4), id => Assert.Contains(texts, t => t.Id == id));
        return session;
    }

    internal static void Walk(GameSession session, ExplorationDirection direction, int count = 1)
    {
        for (int step = 0; step < count; step++) { Accept(session, new Move(direction)); Complete(session); }
    }

    internal static GameSession ColdBattle(GameSession session, EngineBattleState battle, ActorRef? selected = null, StoryState? story = null)
    {
        var visuals = session.Definition.Exploration!.Visuals!;
        int command = visuals.Maps[new("map-74")].Music[0].Battle;
        string cue = visuals.Audio.Single(row => row.Value.Command == command).Key;
        Accept(session, new ObserveBattleMusic(new("map-74"), 0, new(cue, [])));
        var now = session.Current; var actor = battle.GetActor(selected ?? now.Selection!.Actor);
        var controlled = new SessionSnapshot(now.SessionId, now.Revision, now.ObservationSequence,
            new ActiveBattle(battle, new(actor.Actor, BattleMovement.Preview(battle, actor.Actor, actor.Position!),
                BattleSelectionStage.Movement)), story?.Copy(story.Cursor, music: now.Story.Music) ?? now.Story, SessionStopReason.PlayerInput);
        var saved = BattleSave.Capture(session.Definition, controlled, session.Rules, controlled.SessionId, controlled.Revision);
        Assert.Null(saved.Error);
        var record = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, saved.Data!)), 1);
        return Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(session.Definition, record, session.Rules)).Session;
    }
}
