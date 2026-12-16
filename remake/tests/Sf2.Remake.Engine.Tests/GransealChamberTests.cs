using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class GransealChamberTests
{
    private const string Bundle = "SF2_PRIVATE_GRANSEAL_CHAMBER_WORLD";
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate =
        new(() => Battle42OutcomeTests.ReadWorld(Bundle));
    private static readonly MapId Castle = new("map-19"), Chamber = new("map-20"), Refuge = new("map-56");

    private static EntityRef Id(int actor) => new($"entity-{actor}");

    private static GameSession Visit(MapId map, int x, int y, byte facing, bool council = true)
    {
        var world = Candidate.Value.World;
        var carried = world.Start.Party;
        var actors = carried.Actors.Select(a => a.Actor.Value == "ally-7"
            ? FieldInventory.WithLoadout(a, BattleInventory.Add(a.SourceLoadout!, 67)) : a);
        var party = new BattleStartInput(carried.Encounter, actors, carried.MainSeed, carried.ThinkingSeed,
            61, carried.NewBattle, carried.ActiveAllies, itemCustody: new([18], new Dictionary<byte, byte> { [97] = 1 }, new([new(0, 1)])));
        int[] flags = [0, 1, 2, 3, 4, 7, 8, 11, 28, 32, 39, 80, 399, 543, .. council ? new[] { 981, 982 } : []];
        var palette = world.Definition.Exploration!.Maps[map].BasePalette!;
        var start = new ExplorationStartInput(map, Id(0), new(x, y), facing, 32, flags, party,
            display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: Refuge);
        var opened = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start));
        Assert.Null(opened.Result.Failure);
        Complete(opened.Session);
        Assert.Equal(flags.Order(), opened.Session.Current.Story.Flags.Order());
        return opened.Session;
    }

    private static void Carried(SessionSnapshot before, GameSession s, params int[] addedFlags)
    {
        var party = s.Current.Exploration!.Party;
        var original = before.Exploration!.Party;
        Assert.Equal(original.Actors, party.Actors);
        Assert.Equal(original.ItemCustody, party.ItemCustody);
        Assert.Equal(original.Gold, party.Gold);
        Assert.Equal(before.Story.PartyLists!.Joined, s.Current.Story.PartyLists!.Joined);
        Assert.Equal(before.Story.PartyLists.Active, s.Current.Story.PartyLists.Active);
        Assert.Equal(before.Story.Flags.Concat(addedFlags).Order(), s.Current.Story.Flags.Order());
        Assert.Equal(Refuge, s.Current.Story.EgressMap);
    }

    private static void Walk(GameSession s, ExplorationDirection direction, int x, int y)
    {
        Accept(s, new Move(direction));
        var texts = new List<(int Id, int? Speaker)>();
        Complete(s, texts);
        Assert.Empty(texts);
        Assert.Equal(new MapPosition(x, y), s.Current.Exploration!.PlayerEntity.Position);
    }

    private static void Talk(GameSession s, int actor)
    {
        Assert.Equal(Id(actor), s.QueryExplorationInteraction());
        Accept(s, new Interact(Id(actor)));
    }

    private static void Line(GameSession s, int text, int actor) =>
        NazcaPostCrashContentTests.ReadLine(s, Candidate.Value.Catalog, text, Id(actor));

    private static void Residents(GameSession s)
    {
        var field = s.Current.Exploration!;
        Assert.Equal((Chamber, "ms-map20-flag543"), (field.Map, field.Definition.Body.Setup!.Value));
        var residents = field.AllEntities.Where(e => e.Origin is ResidentEntityOrigin).ToArray();
        Assert.Equal(Enumerable.Range(128, 6).Select(Id), residents.Select(e => e.Entity));
        Assert.Equal(new[] { (27,50,2,205), (20,52,3,204), (16,9,1,196), (35,11,0,206), (39,56,0,206), (22,7,1,208) },
            residents.Select(e => (e.Position.X, e.Position.Y, (int)e.Motion.Facing, (int)e.Sprite!)));
    }

    [PrivateInputFact(Bundle)]
    public void RoyalStairsRebuildTheChamberAndReturnToTheCastle()
    {
        var s = Visit(Castle, 22, 4, 0);
        var before = s.Current;
        Accept(s, new Move(East));
        Complete(s, until: state => state.Story.Cursor?.Program == "byte-633ba" &&
            state.Story.Wait is PresentationWait { Cue.Resource: "MUSIC_TOWN" });
        Assert.Equal("MUSIC_TOWN", s.Current.Story.Music!.Cue);
        Complete(s, until: state => state.Story.Wait is FullFadeWait { Kind: PresentationCueKind.FadeIn });
        Complete(s);
        Assert.Equal(FullFadeVisibility.BaseRestored, s.Current.Story.Display!.Visibility);
        Assert.Equal(new MapPosition(23, 37), s.Current.Exploration!.PlayerEntity.Position);
        Residents(s);
        Walk(s, South, 23, 38);
        Walk(s, North, 23, 3);
        Assert.Equal((Castle, "ms-map19-flag982"), (s.Current.Exploration.Map, s.Current.Exploration.Definition.Body.Setup!.Value));
        Walk(s, West, 22, 4);
        Walk(s, East, 23, 37);
        Residents(s);
        Walk(s, South, 23, 38);
        Carried(before, s);

        var exit = Visit(Castle, 26, 30, 3);
        var castle = exit.Current;
        Walk(exit, South, 29, 2);
        Assert.Equal(new MapId("map-3"), exit.Current.Exploration!.Map);
        Walk(exit, South, 29, 3);
        Carried(castle, exit);
    }

    [PrivateInputFact(Bundle)]
    public void InteriorStairsRetainResidentsAndBothHintsWhileRunningTheChamberInitializer()
    {
        var s = Visit(Chamber, 26, 36, 2);
        var before = s.Current;
        Walk(s, West, 25, 50);
        Accept(s, new Move(East));
        Line(s, 4009, 128);
        Assert.Equal(0, Assert.Single(Assert.IsType<FieldTextWait>(s.Current.Story.Wait).DisplayNames!).Member);
        Assert.IsType<ZoneEventContext>(s.Current.Story.EventCaller);
        Line(s, 4010, 128);
        Line(s, 4011, 128);
        Assert.DoesNotContain(983, s.Current.Story.Flags);
        Complete(s);
        Carried(before, s, 983);
        Talk(s, 128);
        Line(s, 4010, 128);
        Line(s, 4011, 128);
        Complete(s);
        Walk(s, South, 26, 51);
        Walk(s, East, 27, 51);
        Accept(s, new Move(South));
        Line(s, 4012, 128);
        Assert.DoesNotContain(984, s.Current.Story.Flags);
        Complete(s);
        Walk(s, North, 27, 51);
        Walk(s, West, 26, 51);
        Walk(s, West, 25, 51);
        Assert.Equal((byte)3, s.Current.Exploration!.Entities[Id(128)].Motion.Facing);
        Walk(s, North, 25, 35);
        // CURRENT keeps the physical residents. Both source paths run the map initializer again.
        foreach (var resident in before.Exploration!.AllEntities.Where(e => e.Origin is ResidentEntityOrigin))
            Assert.Same(resident.Origin, s.Current.Exploration.Entities[resident.Entity].Origin);
        Assert.Equal((byte)2, s.Current.Exploration.Entities[Id(128)].Motion.Facing);
        Assert.Equal(before.Exploration!.Aliases, s.Current.Exploration.Aliases);
        Walk(s, East, 26, 36);
        Carried(before, s, 983, 984);
    }

    [PrivateInputFact(Bundle)]
    public void BeforeTheCouncilTheMinisterWaitsForAstralAndGivesTheBedsideHintOnce()
    {
        var s = Visit(Chamber, 27, 53, 1, council: false);
        var before = s.Current;
        var minister = before.Exploration!.Entities[Id(128)];
        Assert.Equal((new MapPosition(27, 51), (byte)3), (minister.Position, minister.Motion.Facing));
        Accept(s, new Move(North));
        Line(s, 4012, 128);
        Assert.DoesNotContain(984, s.Current.Story.Flags);
        Complete(s);
        Talk(s, 128);
        Line(s, 3942, 128);
        Line(s, 3943, 128);
        Line(s, 3944, 128);
        Complete(s);
        Walk(s, South, 27, 53);
        Walk(s, North, 27, 52);
        Carried(before, s, 984);

        var early = Visit(Chamber, 25, 51, 0, council: false);
        var unchanged = early.Current;
        Walk(early, East, 26, 51);
        Carried(unchanged, early);
    }

    [PrivateInputFact(Bundle)]
    public void ElisSleepsThroughHerLineAndTheKissTileStopsBeforeTheQuestion()
    {
        var s = Visit(Chamber, 21, 52, 2);
        var before = s.Current;
        Talk(s, 129);
        Line(s, 4015, 129);
        var portrait = Assert.IsType<OpenPortraitWindow>(s.Current.Story.PortraitWindow);
        Assert.Equal(30, portrait.Portrait);
        Assert.True(portrait.Work is { Registered: true, EyesClosed: true, MouthOpen: false, AutomaticAnimation: false });
        Complete(s);
        Assert.IsType<ClosedPortraitWindow>(s.Current.Story.PortraitWindow);
        Walk(s, South, 21, 53);
        Walk(s, West, 20, 53);
        Walk(s, West, 19, 53);
        Accept(s, new Move(North));
        var stopped = Send(s, new AdvanceSimulation(s.Current.Story.Wait!.Token));
        Assert.Equal("program-opcode", stopped.Failure?.Code);
        Assert.Contains("Map20_21F_ZoneEvent0", stopped.Failure!.Field);
        Assert.Equal(new ProgramLocation("map20-21f-zoneevent0", 0), s.Current.Story.Cursor);
        Assert.IsType<ClosedTextWindow>(s.Current.Story.TextWindow);
        Carried(before, s);
    }

    [PrivateInputFact(Bundle)]
    public void TheMaidRecognizesBowieAndSearchingTheShelvesGivesOnlyADescription()
    {
        var s = Visit(Chamber, 21, 7, 0);
        var before = s.Current;
        Talk(s, 133);
        Line(s, 4024, 133);
        Assert.Equal(0, Assert.Single(Assert.IsType<FieldTextWait>(s.Current.Story.Wait).DisplayNames!).Member);
        Line(s, 4025, 133);
        Complete(s);
        Walk(s, South, 21, 8);
        Carried(before, s);

        var book = Visit(Chamber, 17, 37, 1);
        var carried = book.Current;
        Accept(book, new Search());
        var wait = Assert.IsType<FieldSearchWait>(book.Current.Story.Wait);
        Assert.Equal(FieldSearchKind.Description, wait.Result.Kind);
        Assert.Equal(new[] { 427, 4059 }, wait.Result.Texts);
        var catalog = Candidate.Value.Catalog;
        var name = CharacterNames.Member(book.Definition, book.Current.Story, 0);
        foreach (int id in wait.Result.Texts)
        {
            DisplayNameBinding[] bindings = id == 427 ? [new(0, 0, name, null)] : [];
            var display = catalog.Resolve(id, book.Definition.Exploration!, bindings, reflow: true);
            Assert.Equal("zh-CN", display.EffectiveLocale);
            Assert.Null(display.Reason);
            Assert.Empty(display.NameDiagnostics ?? []);
            if (id == 427) Assert.Contains(catalog.ResolveName("name.ally", 0, name).Text, display.Text);
        }
        Accept(book, new Acknowledge(wait.Token));
        Walk(book, East, 18, 37);
        Carried(carried, book);
    }
}
