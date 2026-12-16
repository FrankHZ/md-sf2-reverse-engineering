using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle41OutcomeTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE41_OUTCOME";
    private static readonly ActorRef Bowie = new("ally-0"), Peter = new("ally-7");
    private static readonly FieldReturnAnchor Tower = new(new("map-56"), new(42, 38), 3);
    private static readonly FieldReturnAnchor Roft = new(new("map-38"), new(21, 27), 0);
    private static readonly Lazy<ExplorationReadAccepted> World = new(() =>
    {
        var root = PrivateInputFactAttribute.RequireInput(Bundle);
        string Input(string key) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{key}.json");
        var read = new OpeningNewGameReader(Path.Combine(root, "world.json"), Input("BATTLE01_DATA"),
            Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"),
            Input("ENEMY_GOLD"), 123, 456, Path.Combine(root, "main-scenes.json")).Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        var world = (ExplorationReadAccepted)read;
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(Path.Combine(root, "world.zh-CN.json")), world.Definition);
        Assert.Null(catalog.Error);
        Assert.Equal("zh-CN", catalog.Catalog!.ResolveName("name.item", 97, "Holy Staff").EffectiveLocale);
        return world;
    });

    private static GameSession Enter(MapId refuge, bool completed = false)
    {
        var world = World.Value;
        var map = world.Definition.Exploration!.Maps[Tower.Map];
        var carried = world.Start.Party;
        var actors = carried.Actors.Select(a => a.Actor == Peter
            ? FieldInventory.WithLoadout(a, BattleInventory.Add(a.SourceLoadout!, 67)) : a);
        var party = new BattleStartInput(carried.Encounter, actors, carried.MainSeed, carried.ThinkingSeed, 61,
            carried.NewBattle, carried.ActiveAllies, itemCustody: new([14], new Dictionary<byte, byte> { [25] = 1 }, new([new(0, 1)])));
        int[] flags = [0, 7, 28, 32, 39, 67, 70, 71, 80, 399, 441, 490, 491, 540, 902, 903, 904, 910, 930];
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(43, 40), 3, 32,
            completed ? [.. flags, 541] : flags, party,
            display: new(3, map.BasePalette!, map.BasePalette!, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: refuge);
        var session = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
        Complete(session);
        Accept(session, new Move(South));
        Complete(session, until: s => s.CanDebugWinBattle);
        Assert.Equal("battle-41", session.Current.Battle.Definition.Encounter);
        Assert.Contains(491, session.Current.Story.Flags);
        Assert.Equal(!completed, session.Current.Story.Flags.Contains(441));
        Assert.Equal(completed, session.Current.Story.Flags.Contains(541));
        return session;
    }

    private static void ReachBowie(GameSession session)
    {
        for (int turn = 0; session.Current.Selection!.Actor != Bowie; turn++)
        {
            Assert.True(turn < 12, "Bowie did not reach movement input");
            Stay(session);
            Complete(session, until: s => s.CanDebugWinBattle);
        }
    }

    private static void Walk(GameSession session, FieldReturnAnchor anchor, ExplorationDirection step, MapPosition next)
    {
        var field = session.Current.Exploration!;
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Null(session.Current.Story.EnteringBattle);
        Assert.Equal(anchor, new(field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        Accept(session, new Move(step));
        Complete(session);
        Assert.Equal((anchor.Map, next), (session.Current.Exploration!.Map, session.Current.Exploration.PlayerEntity.Position));
    }

    [PrivateInputFact(Bundle)]
    public void StayingOneTileNorthReturnsPetersActionMenuAfterTheDemonMastersMove()
    {
        var session = Enter(Roft.Map);
        ReachBowie(session);
        var battle = session.Current.Battle;
        var slots = battle.Definition.Initialization!.SourceCombatants;
        var distant = slots[130];
        var nearer = slots[135];
        Assert.Equal(new MapPosition(16, 26), battle.GetActor(Bowie).Position);
        FinishMovement(session, Accept(session, new Move(North)));
        var turn = FinishBattleScenes(session, Stay(session));

        Assert.Equal(new MapPosition(16, 25), turn.Snapshot.Battle.GetActor(Bowie).Position);
        Assert.Contains(turn.Observations, e => e.Actor == nearer && e.Kind == "battle-movement-finished" &&
            e.From == new MapPosition(19, 12) && e.To == new MapPosition(17, 12));
        Assert.Contains(turn.Observations, e => e.Actor == distant && e.Kind == "ai-move-target" &&
            e.Target == Bowie && e.Before == 255 && e.After == 0);
        Assert.Contains(turn.Observations, e => e.Actor == distant && e.Kind == "action-committed");
        Assert.Equal(new MapPosition(16, 7), turn.Snapshot.Battle.GetActor(distant).Position);
        Assert.Equal(Peter, turn.Snapshot.Selection!.Actor);
        Assert.Equal(BattleSelectionStage.ActionChoice, Accept(session, new Confirm()).Snapshot.Selection!.Stage);
    }

    [PrivateInputFact(Bundle)]
    public void TheEmptyAftermathReturnsThePartyToItsMovedBattlePosition()
    {
        var session = Enter(Roft.Map);
        ReachBowie(session);
        var from = session.Current.Battle.GetActor(Bowie).Position!;
        foreach (var step in new[] { North, North, East, East, East })
            FinishMovement(session, Accept(session, new Move(step)));
        Stay(session);
        Complete(session, until: s => s.CanDebugWinBattle);
        Assert.Equal(new MapPosition(from.X + 3, from.Y - 2), session.Current.Battle.GetActor(Bowie).Position);

        var battle = session.Current.Battle;
        var drops = Assert.IsType<EnemyItemDropDefinition>(battle.Definition.ItemDrops);
        Assert.Equal(new EnemyDropRow(41, 129, 97, 18), Assert.Single(drops.Rows));
        var shaman = battle.Definition.Initialization!.SourceCombatants[129];
        Assert.Equal(129, drops.EnemySlots[shaman]);
        Assert.Equal((byte)85, battle.GetActor(shaman).Deployment.SourceEnemy);
        Assert.Contains((ushort)225, battle.GetActor(shaman).SourceLoadout!.Items);
        Assert.True(drops.Items[97].Rare);
        Assert.DoesNotContain((byte)18, battle.ItemCustody!.OnceFlags);
        WinAndWalk(session, afterRuns: true);
    }

    [PrivateInputFact(Bundle)]
    public void ACompletedRepeatSkipsTheAfterProgramAndReturnsWalkingControl() =>
        WinAndWalk(Enter(Tower.Map, completed: true), afterRuns: false);

    private static void WinAndWalk(GameSession session, bool afterRuns)
    {
        var before = session.Current;
        var first = before.Battle.GetActor(new($"ally-{before.Story.PartyLists!.Active.First()}"));
        var anchor = new FieldReturnAnchor(Tower.Map, first.Position!, first.Facing);
        var win = Accept(session, new DebugWinBattle());
        Assert.Contains(win.Observations, o => o.Kind == "outcome-program-started" && o.Detail == "Victory");
        Assert.Equal(afterRuns, win.Observations.Any(o => o.Program?.Program == "ms-empty" && o.Detail == "EndProgram"));
        Assert.Contains(win.Observations, o => o.Kind == "after-battle-join" && o.Detail == "0");
        Assert.Equal(anchor, win.Snapshot.Story.OutcomeReturn);
        Assert.Equal("source-outcome-return", win.Snapshot.Story.Cursor?.Program);
        var lines = new List<(int, int?)>();
        Complete(session, lines);
        Assert.Empty(lines);
        var story = session.Current.Story;
        Assert.Equal(before.Story.Flags.Where(f => f != 441).Append(541).Distinct().Order(), story.Flags.Order());
        Assert.Equal(before.Story.EgressMap, story.EgressMap);
        Assert.Equal(before.Story.PartyLists.Joined, story.PartyLists!.Joined);
        Assert.Equal(before.Story.PartyLists.Active, story.PartyLists.Active);
        var party = session.Current.Exploration!.Party;
        Assert.Equal(before.Battle.Gold, party.Gold);
        foreach (var actor in before.Battle.Actors.Where(a => a.IsAlly))
            Assert.Equal(actor.SourceLoadout!.Items, party.Actors.Single(a => a.Actor == actor.Actor).SourceLoadout!.Items);
        foreach (var actor in before.Story.FieldPlayer!.RetainedAllies ?? [])
            Assert.Equal(actor.SourceLoadout?.Items, party.Actors.Single(a => a.Actor == actor.Actor).SourceLoadout?.Items);
        Assert.Contains((ushort)67, party.Actors.Single(a => a.Actor == Peter).SourceLoadout!.Items);
        Assert.Equal(before.Battle.ItemCustody!.OnceFlags, party.ItemCustody!.OnceFlags);
        Assert.Equal(before.Battle.ItemCustody.Deals, party.ItemCustody.Deals);
        Assert.Equal(before.Battle.ItemCustody.Depot, party.ItemCustody.Depot);
        Walk(session, anchor, East, new(anchor.Position.X + 1, anchor.Position.Y));
    }

    [PrivateInputFact(Bundle)]
    public void EgressReturnsToCreedsRecordedChurch() => Retreat(Tower, East, new(43, 38));

    [PrivateInputFact(Bundle)]
    public void EgressReturnsToRoftWhenItIsTheCurrentChurch() => Retreat(Roft, West, new(20, 27));

    private static void Retreat(FieldReturnAnchor church, ExplorationDirection step, MapPosition next)
    {
        var session = Enter(church.Map);
        ReachBowie(session);
        var before = session.Current;
        var spell = new SpellRef("egress", 1);
        Accept(session, new Confirm());
        Accept(session, new SelectSpell(spell));
        Accept(session, new SelectTarget(Bowie));
        Accept(session, new Confirm());
        var text = Assert.IsType<BattleRetreatState>(session.Current.BattleRetreat);
        Assert.Equal(new SpellRetreatPayment(spell, 8), text.Payment);
        Assert.Equal(before.Battle.GetActor(Bowie).Mp - 8, session.Current.Battle.GetActor(Bowie).Mp);
        Assert.False(text.Revealed);
        Accept(session, new CompleteTextReveal(text.Token));
        Assert.True(session.Current.BattleRetreat!.Revealed);
        Accept(session, new Acknowledge(text.Token));
        Complete(session);
        Assert.Equal(before.Story.Flags.Order(), session.Current.Story.Flags.Order());
        Assert.Equal(church.Map, session.Current.Story.EgressMap);
        Walk(session, church, step, next);
    }
}
