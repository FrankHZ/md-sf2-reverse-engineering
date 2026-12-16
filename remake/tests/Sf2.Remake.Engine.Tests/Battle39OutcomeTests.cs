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
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle39OutcomeTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE39_OUTCOME";
    private static readonly ActorRef Bowie = new("ally-0");
    private static readonly FieldReturnAnchor Roft = new(new("map-38"), new(21, 27), 0);
    private static readonly Lazy<ExplorationReadAccepted> Candidate = new(() =>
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
        foreach (int item in new[] { 25, 18 })
            Assert.Null(catalog.Catalog!.ResolveName("name.item", item, "").Reason);
        return world;
    });

    private static GameSession Enter(byte maxHp = 80)
    {
        var world = Candidate.Value;
        var map = world.Definition.Exploration!.Maps[new("map-66")];
        var carried = world.Start.Party;
        var actors = carried.Actors.Select(a => a.Actor == Bowie
            ? a with { Hp = maxHp, Progress = a.Progress! with { MaxHp = maxHp, Defense = 100 } }
            : a);
        // Prior custody and an odd purse make resets and defeat rounding observable.
        var party = new BattleStartInput(carried.Encounter, actors, carried.MainSeed, carried.ThinkingSeed, 61,
            carried.NewBattle, carried.ActiveAllies, itemCustody: new([14], new Dictionary<byte, byte> { [25] = 1 }, new([new(0, 1)])));
        int[] flags = [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80, 399, 488, 489, 508, 537, 538, 611, 836, 910];
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(25, 27), 3, 32, flags, party,
            display: new(3, map.BasePalette!, map.BasePalette!, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: Roft.Map);
        var session = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
        Complete(session);
        Accept(session, new Move(South));
        Complete(session, until: s => s.CanDebugWinBattle);
        Assert.Equal("battle-39", session.Current.Battle.Definition.Encounter);
        Assert.Equal(party.Gold, session.Current.Battle.Gold);
        Assert.Equal(party.ItemCustody!.OnceFlags, session.Current.Battle.ItemCustody!.OnceFlags);
        Assert.Equal(party.ItemCustody.Deals, session.Current.Battle.ItemCustody.Deals);
        Assert.Equal(party.ItemCustody.Depot, session.Current.Battle.ItemCustody.Depot);
        Assert.Contains(439, session.Current.Story.Flags);
        Assert.Contains(489, session.Current.Story.Flags);
        Assert.DoesNotContain(539, session.Current.Story.Flags);
        return session;
    }

    private static void ReachBowie(GameSession session)
    {
        for (int turn = 0; session.Current.Selection!.Actor != Bowie; turn++)
        {
            Assert.True(turn < 12, "Bowie did not reach player input");
            Stay(session);
            Complete(session, until: s => s.CanDebugWinBattle);
        }
    }

    private static void AssertReturnAndStep(GameSession session, FieldReturnAnchor anchor,
        ExplorationDirection step, MapPosition next)
    {
        var field = session.Current.Exploration!;
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Null(session.Current.Story.EnteringBattle);
        Assert.Equal(Roft.Map, session.Current.Story.EgressMap);
        Assert.Equal(anchor, new(field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        Accept(session, new Move(step));
        Complete(session);
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Equal(anchor.Map, session.Current.Exploration!.Map);
        Assert.Equal(next, session.Current.Exploration.PlayerEntity.Position);
    }

    private static void AssertRetainedParty(GameSession session, SessionSnapshot before)
    {
        var party = session.Current.Exploration!.Party;
        Assert.Equal(before.Story.PartyLists!.Joined, session.Current.Story.PartyLists!.Joined);
        Assert.Equal(before.Story.PartyLists.Active, session.Current.Story.PartyLists.Active);
        foreach (var ally in before.Battle.Actors.Where(a => a.IsAlly))
            Assert.Equal(ally.SourceLoadout!.Items, party.Actors.Single(a => a.Actor == ally.Actor).SourceLoadout!.Items);
        foreach (var reserve in before.Story.FieldPlayer!.RetainedAllies ?? [])
            Assert.Equal(reserve.SourceLoadout?.Items, party.Actors.Single(a => a.Actor == reserve.Actor).SourceLoadout?.Items);
        Assert.Equal(before.Battle.ItemCustody!.OnceFlags, party.ItemCustody!.OnceFlags);
        Assert.Equal(before.Battle.ItemCustody.Deals, party.ItemCustody.Deals);
        Assert.Equal(before.Battle.ItemCustody.Depot, party.ItemCustody.Depot);
    }

    [PrivateInputFact(Bundle)]
    public void EmptyAfterRejoinsBowieAndReturnsFromHisActualBattlePosition()
    {
        var session = Enter();
        ReachBowie(session);
        var from = session.Current.Battle.GetActor(Bowie).Position!;
        FinishMovement(session, Accept(session, new Move(East)));
        Stay(session);
        Complete(session, until: s => s.CanDebugWinBattle);
        ReachBowie(session);
        // Walk back to the committed tile facing right after the intervening turns.
        FinishMovement(session, Accept(session, new Move(West)));
        FinishMovement(session, Accept(session, new Move(East)));
        var before = session.Current;
        var first = before.Battle.GetActor(new($"ally-{before.Story.PartyLists!.Active.First()}"));
        Assert.Equal(new MapPosition(from.X + 1, from.Y), first.Position);
        Assert.Equal((byte)0, first.Facing); // Right, distinct from the route's default Down.
        var anchor = new FieldReturnAnchor(new("map-66"), new(first.Position!.X + 17, first.Position.Y + 20), first.Facing);
        var drops = Assert.IsType<EnemyItemDropDefinition>(before.Battle.Definition.ItemDrops);
        Assert.Equal(new EnemyDropRow[] { new(39, 130, 25, 15), new(39, 136, 18, 16) }, drops.Rows);
        foreach (var row in drops.Rows)
            Assert.Equal(row.EnemySlot, drops.EnemySlots[before.Battle.Definition.Initialization!.SourceCombatants[row.EnemySlot]]);

        Assert.Equal("ms-empty", before.Story.EnteringBattle!.Outcome!.AfterProgram.Program);
        var win = Accept(session, new DebugWinBattle());
        var tail = win.Observations.Where(e => e.Kind is "outcome-program-started" or "after-battle-join"
            or "battle-unlock-cleared" or "battle-completed-set").Select(e => (e.Kind, e.Detail));
        Assert.Equal([("outcome-program-started", "Victory"), ("after-battle-join", "0"),
            ("battle-unlock-cleared", "439"), ("battle-completed-set", "539")], tail);
        Assert.Equal(anchor, win.Snapshot.Story.OutcomeReturn);
        Assert.Equal("source-outcome-return", win.Snapshot.Story.Cursor?.Program);
        var lines = new List<(int, int?)>();
        Complete(session, lines);
        Assert.Empty(lines);
        Assert.Equal(before.Story.Flags.Where(f => f != 439).Append(539).Order(), session.Current.Story.Flags.Order());
        Assert.Equal(before.Battle.Gold, session.Current.Exploration!.Party.Gold);
        AssertRetainedParty(session, before);
        AssertReturnAndStep(session, anchor, South, new(anchor.Position.X, anchor.Position.Y + 1));
    }

    [PrivateInputFact(Bundle)]
    public void PaidEgressClearsTheUnfinishedEncounterAndReturnsToRoft()
    {
        var session = Enter();
        ReachBowie(session);
        var before = session.Current;
        var spell = new SpellRef("egress", 1);
        Assert.False(before.Story.EnteringBattle!.Outcome!.FixedEgress);
        Accept(session, new Confirm());
        Accept(session, new SelectSpell(spell));
        Accept(session, new SelectTarget(Bowie));
        Accept(session, new Confirm());
        var text = Assert.IsType<BattleRetreatState>(session.Current.BattleRetreat);
        Assert.Equal(new SpellRetreatPayment(spell, 8), text.Payment);
        Assert.Equal("Bowie cast EGRESS level 1!", text.TextFor("Bowie"));
        Assert.Equal(before.Battle.GetActor(Bowie).Mp - 8, session.Current.Battle.GetActor(Bowie).Mp);
        Assert.Contains(439, session.Current.Story.Flags);
        Accept(session, new CompleteTextReveal(text.Token));
        Assert.True(session.Current.BattleRetreat!.Revealed);
        Accept(session, new Acknowledge(text.Token));
        Complete(session);
        Assert.Equal(before.Story.Flags.Where(f => f != 439).Order(), session.Current.Story.Flags.Order());
        var bowie = session.Current.Exploration!.Party.Actors.Single(a => a.Actor == Bowie);
        Assert.Equal(bowie.Progress!.MaxMp, bowie.Mp);
        Assert.Equal(before.Battle.Gold, session.Current.Exploration.Party.Gold);
        AssertRetainedParty(session, before);
        AssertReturnAndStep(session, Roft, West, new(20, 27));
    }

    [PrivateInputFact(Bundle)]
    public void LeaderDefeatHalvesGoldAndClearsTheUnfinishedEncounterAtRoft()
    {
        var session = Enter(maxHp: 12);
        var before = session.Current;
        Assert.Equal(12, before.Battle.GetActor(Bowie).Hp);
        for (int turn = 0; session.Current.Mode == SessionMode.Battle; turn++)
        {
            Assert.True(turn < 12, "Expected leader defeat within twelve player turns");
            Stay(session);
            Complete(session, until: s => s.Mode == SessionMode.Exploration || s.CanDebugWinBattle);
        }
        Assert.Equal(0, session.Current.Exploration!.Party.Actors.Single(a => a.Actor == Bowie).Hp);
        var lines = new List<(int, int?)>();
        Complete(session, lines);
        Assert.Contains(lines, line => line.Item1 == 363);
        Assert.Equal(before.Story.Flags.Where(f => f != 439).Order(), session.Current.Story.Flags.Order());
        var bowie = session.Current.Exploration!.Party.Actors.Single(a => a.Actor == Bowie);
        Assert.Equal(bowie.Progress!.MaxHp, bowie.Hp);
        Assert.Equal(before.Battle.Gold / 2, session.Current.Exploration.Party.Gold);
        AssertRetainedParty(session, before);
        AssertReturnAndStep(session, Roft, West, new(20, 27));
    }
}
