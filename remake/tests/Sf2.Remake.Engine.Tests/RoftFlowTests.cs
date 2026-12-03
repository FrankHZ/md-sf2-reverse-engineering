using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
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

public sealed class RoftFlowTests
{
    private const string Bundle = "SF2_PRIVATE_ROFT_WORLD";
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate = new(() =>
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
        return (world, catalog.Catalog!);
    });

    // Post-crash, living Bowie/Peter, Astral as FOLLOWER_B. Select following Zynk per visit.
    private static GameSession At(int map, int x, int y, byte facing, params int[] flags) =>
        StartAt(Candidate.Value.World, map, new(x, y), [0, 7, 22, 24, 32, 39, 65, 67, 70, 80, 399,
            436, 440, 442, 443, 484, 532, 533, 534, 830, 833, 836, 999, .. flags], facing, egress: 45);

    private static ExplorationEntity Actor(GameSession session, int id) =>
        session.Current.Exploration!.Entities[new($"entity-{id}")];

    private static void Line(GameSession session, int id, int? speaker = null) =>
        NazcaPostCrashContentTests.ReadLine(session, Candidate.Value.Catalog, id,
            speaker.HasValue ? new EntityRef($"entity-{speaker}") : null);

    private static void Step(GameSession session, ExplorationDirection direction, int map, int x, int y)
    {
        Accept(session, new Move(direction));
        Complete(session);
        Assert.Equal(new MapId($"map-{map}"), session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(x, y), session.Current.Exploration.PlayerEntity.Position);
    }

    private static void Talk(GameSession session, int id)
    {
        EntityRef actor = new($"entity-{id}");
        Assert.Equal(actor, session.QueryExplorationInteraction());
        Accept(session, new Interact(actor));
    }

    [PrivateInputFact(Bundle)]
    public void FirstTownEntryGreetsThePartyAndFreshReentryLeavesTheEntranceFree()
    {
        var session = At(76, 8, 48, 1, 76);
        Assert.DoesNotContain(535, session.Current.Story.Flags);
        Accept(session, new Move(North));
        Complete(session, until: s => s.Exploration!.Map == new MapId("map-38"));
        Assert.Equal((new MapPosition(14, 30), (byte)1), (Actor(session, 0).Position, Actor(session, 0).Motion.Facing));
        Line(session, 2132, 128);
        Assert.Equal(new MapId("map-38"), session.Current.Exploration!.Map);
        Assert.Equal((new MapPosition(14, 28), (byte)1), (Actor(session, 0).Position, Actor(session, 0).Motion.Facing));
        Assert.Equal(new MapPosition(13, 29), Actor(session, 7).Position);
        Assert.Equal((2, new MapPosition(14, 29)), (Actor(session, 31).Slot, Actor(session, 31).Position));
        Assert.Equal(209, Actor(session, 31).Sprite);
        Assert.Equal((3, new MapPosition(15, 29)), (Actor(session, 26).Slot, Actor(session, 26).Position));
        Assert.NotNull(Actor(session, 26).Follower);
        Assert.Equal(new MapPosition(14, 26), Actor(session, 128).Position);
        Line(session, 2133, 7);
        Assert.Equal(new MapPosition(10, 25), Actor(session, 128).Position);
        Line(session, 2134, 128);
        Line(session, 2135, 128);
        Assert.Equal(new MapPosition(12, 27), Actor(session, 128).Position);
        Line(session, 2136, 128);
        Assert.DoesNotContain(910, session.Current.Story.Flags);
        Complete(session);
        foreach (int flag in new[] { 910, 258, 76 }) Assert.Contains(flag, session.Current.Story.Flags);
        foreach (int flag in new[] { 911, 921, 26, 58 }) Assert.DoesNotContain(flag, session.Current.Story.Flags);
        Step(session, South, 38, 14, 29);
        Step(session, South, 38, 14, 30);
        Step(session, South, 76, 8, 48);
        Assert.Equal((byte)3, Actor(session, 0).Motion.Facing);
        Accept(session, new Move(North));
        var lines = new List<(int Id, int? Speaker)>();
        Complete(session, lines);
        Assert.Empty(lines);
        Assert.Equal((new MapId("map-38"), new MapPosition(14, 30), (byte)1),
            (session.Current.Exploration.Map, Actor(session, 0).Position, Actor(session, 0).Motion.Facing));
        Assert.DoesNotContain(258, session.Current.Story.Flags);
        Step(session, North, 38, 14, 29);
    }

    [PrivateInputFact(Bundle)]
    public void FollowingZynkWitnessesPetroThenJoinsAndReturnsFieldControl()
    {
        var session = At(38, 12, 5, 3, 76, 910);
        var before = session.Current.Exploration!.Party;
        Assert.NotNull(Actor(session, 26).Follower);
        Accept(session, new Move(South));
        int[] speakers = [137, 142, 137, 142, 142, 142, 137];
        for (int i = 0; i < speakers.Length; i++)
        {
            Line(session, 2154 + i, speakers[i]);
            Assert.DoesNotContain(911, session.Current.Story.Flags);
            Assert.Equal("MUSIC_SAD_THEME_3", session.Current.Story.Music!.Cue);
            Assert.Equal("MUSIC_TOWN", session.Current.Story.Music.Previous.First());
            Assert.True(Actor(session, 142).Visible);
            Assert.Equal(byte.MaxValue, Actor(session, 142).Motion.AnimationCounter);
        }
        Complete(session);
        Assert.Contains(911, session.Current.Story.Flags);
        Assert.Equal("MUSIC_TOWN", session.Current.Story.Music!.Cue);
        Assert.Equal(new MapPosition(13, 3), Actor(session, 142).Position);
        Assert.DoesNotContain(26, session.Current.Story.Flags);
        Step(session, South, 38, 12, 7);
        Accept(session, new Move(South));
        Line(session, 2169, 7);
        Assert.Equal(new MapPosition(12, 9), Actor(session, 0).Position);
        Assert.Equal(new MapPosition(11, 8), Actor(session, 7).Position);
        Assert.Equal(new MapPosition(13, 8), Actor(session, 31).Position);
        // The second Jump runs concurrently with Peter's first line.
        Assert.Equal(8, Actor(session, 26).Position.X);
        Assert.InRange(Actor(session, 26).Position.Y, 7, 8);
        Line(session, 2170, 31);
        for (int id = 2171; id <= 2174; id++) Line(session, id, 26);
        Assert.Equal((new MapPosition(7, 8), (byte)0), (Actor(session, 26).Position, Actor(session, 26).Motion.Facing));
        Assert.DoesNotContain(26, session.Current.Story.Flags);
        Line(session, 446);
        var join = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        Assert.Contains(join.DisplayNames!, n => n.Member == 26 && n.ClassId == 29);
        Assert.Contains(join.DisplayNames!, n => n.Member == 26 && n.ClassId is null);
        foreach (int flag in new[] { 26, 58, 76 }) Assert.Contains(flag, session.Current.Story.Flags);
        Line(session, 2175, 26);
        Assert.DoesNotContain(76, session.Current.Story.Flags);
        Complete(session);
        foreach (var (actor, leader) in new[] { (7, 0), (31, 7), (26, 31) })
            Assert.Equal(new EntityFollower(Actor(session, leader).Slot, -24, 0), Actor(session, actor).Follower);
        var party = session.Current.Exploration!.Party;
        Assert.Equal(before.Actors, party.Actors);
        Assert.Same(before.ItemCustody, party.ItemCustody);
        Assert.Equal(before.Gold, party.Gold);
        Assert.Contains(new ActorRef("ally-26"), party.ActiveAllies!);
        var again = new List<(int Id, int? Speaker)>();
        Accept(session, new Move(North));
        Complete(session, again);
        Assert.Empty(again);
        Assert.Equal(new MapPosition(12, 8), Actor(session, 0).Position);
        Step(session, South, 38, 12, 9);

        // Resume at the outer gate with the party and flags actually produced by the ceremony.
        var field = session.Current.Exploration!;
        var palette = field.Definition.BasePalette!;
        var gate = new ExplorationStartInput(field.Map, field.Player, new(14, 30), 3, 32,
            session.Current.Story.Flags, field.Party, display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: session.Current.Story.EgressMap);
        var revisit = Assert.IsType<SessionStarted>(GameSession.Start(session.Definition, gate)).Session;
        Complete(revisit);
        Step(revisit, South, 76, 8, 48);
        Accept(revisit, new Move(North));
        Complete(revisit, again);
        Assert.Empty(again);
        Assert.Equal(new MapPosition(14, 30), Actor(revisit, 0).Position);
        Assert.DoesNotContain(revisit.Current.Exploration!.AllEntities, e => e.Entity == new EntityRef("entity-26"));
        Assert.Contains(new ActorRef("ally-26"), revisit.Current.Exploration.Party.ActiveAllies!);
        Step(revisit, North, 38, 14, 29);
    }

    [PrivateInputFact(Bundle)]
    public void LaterVisitCreatesZynkAndRequiresTheConversationWithPetrosCompanion()
    {
        var session = At(38, 13, 5, 1, 910, 921);
        Assert.DoesNotContain(26, session.Current.Story.Flags);
        Assert.DoesNotContain(76, session.Current.Story.Flags);
        Assert.Contains(911, session.Current.Story.Flags);
        Assert.Contains(260, session.Current.Story.Flags);
        Assert.Equal(new MapPosition(11, 8), Actor(session, 26).Position);
        Assert.Null(Actor(session, 26).Follower);
        Talk(session, 138);
        Line(session, 2167);
        Line(session, 2168);
        Assert.Equal(new EntityRef("entity-138"), session.Current.Story.EntityEvent!.Entity);
        Complete(session);
        Assert.Contains(257, session.Current.Story.Flags);
        Assert.DoesNotContain(256, session.Current.Story.Flags);
        Step(session, West, 38, 12, 5);
        Step(session, South, 38, 12, 6);
        Step(session, South, 38, 12, 7);
        Step(session, South, 38, 12, 8);
        Assert.DoesNotContain(26, session.Current.Story.Flags);
        for (int y = 7; y >= 4; y--) Step(session, North, 38, 12, y);
        Talk(session, 137);
        Line(session, 2165);
        Line(session, 2166);
        Assert.Equal(new EntityRef("entity-137"), session.Current.Story.EntityEvent!.Entity);
        Complete(session);
        Assert.Contains(256, session.Current.Story.Flags);
        for (int y = 5; y <= 7; y++) Step(session, South, 38, 12, y);
        Accept(session, new Move(South));
        Line(session, 2169, 7);
        Line(session, 446);
        Line(session, 2175, 26);
        Complete(session);
        Assert.Contains(26, session.Current.Story.Flags);
        Assert.Contains(58, session.Current.Story.Flags);
        Assert.DoesNotContain(76, session.Current.Story.Flags);
        Step(session, South, 38, 12, 10);
    }

    [PrivateInputFact(Bundle)]
    public void BothMerchantsOfferTheirStockAndAnItemPurchaseReachesTheParty()
    {
        foreach (var (npc, x, y, facing, stock) in new[] {
            (140, 31, 16, 1, new byte[] {63,64,78,79,38,39,49,50,91,92,28,29}),
            (141, 33, 4, 0, new byte[] {0,1,2,3,5,4}) })
        {
            var session = At(38, x, y, (byte)facing, 910, 76);
            Talk(session, npc);
            Complete(session, until: current => current.Story.Wait is ShopWait);
            var shop = ShopServiceTests.Wait(session);
            Assert.Equal(stock, shop.Definition.Stock);
            foreach (byte item in stock)
                Assert.Equal("zh-CN", Candidate.Value.Catalog.ResolveName("name.item", item,
                    session.Definition.FieldPreparation!.Items[item].Name).EffectiveLocale);
            if (npc == 141)
            {
                uint? gold = session.Current.Exploration!.Party.Gold;
                int Herbs() => session.Current.Exploration!.Party.Actors.Single(a => a.Actor == new ActorRef("ally-0"))
                    .SourceLoadout!.Items.Count(i => i == 0);
                var before = Herbs();
                ShopServiceTests.Buy(session, 0, new("ally-0"));
                var price = ShopServiceTests.Wait(session).Offer!.Price;
                ShopServiceTests.Pay(session);
                Assert.Equal(gold - price, session.Current.Exploration!.Party.Gold);
                Assert.Equal(before + 1, Herbs());
                ShopServiceTests.Continue(session);
            }
            for (int i = 0; i < 4 && session.Current.Story.Wait is ShopWait menu; i++)
                Accept(session, new BackShop(menu.Token));
            Complete(session);
            Step(session, npc == 140 ? South : West, 38, npc == 140 ? 31 : 32, npc == 140 ? 17 : 4);
        }
    }

    [PrivateInputFact(Bundle)]
    public void RoftChestsAwardTheirPlacedItemsAndTheBookshelfCanBeRead()
    {
        foreach (var (x, y, facing, flag, item) in new[] { (3, 29, 2, 190, 17), (43, 5, 3, 191, 2) })
        {
            var session = At(38, x, y, (byte)facing, 910, 76);
            Assert.DoesNotContain(flag, session.Current.Story.Flags);
            Accept(session, new Search());
            var result = Assert.IsType<FieldSearchWait>(session.Current.Story.Wait);
            Assert.Equal(FieldSearchKind.Item, result.Result.Kind);
            Assert.Equal((ushort)item, result.Result.ItemWord);
            Assert.Contains(flag, session.Current.Story.Flags);
            var recipient = session.Current.Exploration!.Party.Actors.Single(a => a.Actor == result.Result.Recipient);
            Assert.Contains((ushort)item, recipient.SourceLoadout!.Items);
            Assert.Equal("zh-CN", Candidate.Value.Catalog.ResolveName("name.item", item, result.Result.ItemName!).EffectiveLocale);
            Assert.Equal(new[] {403}, result.Result.Texts);
            ReadSearch(session, result.Result);
            Accept(session, new Acknowledge(result.Token));
            Step(session, flag == 190 ? North : East, 38, flag == 190 ? 3 : 44, flag == 190 ? 28 : 5);
        }
        var book = At(38, 3, 15, 1, 910, 76);
        Accept(book, new Search());
        var wait = Assert.IsType<FieldSearchWait>(book.Current.Story.Wait);
        Assert.Equal(FieldSearchKind.Description, wait.Result.Kind);
        Assert.Equal(new[] {427, 4171}, wait.Result.Texts);
        ReadSearch(book, wait.Result);
        Accept(book, new Acknowledge(wait.Token));
        Assert.True(book.Current.CanWaitAtInput);
    }

    private static void ReadSearch(GameSession session, FieldSearchResult result)
    {
        foreach (int id in result.Texts)
        {
            var world = session.Definition.Exploration!;
            var names = world.TextTokens[id].Select((token, index) => (token, index))
                .Where(pair => pair.token.Kind == ExplorationTextTokenKind.MemberName)
                .Select(pair => new DisplayNameBinding(pair.index, 0, CharacterNames.Member(session.Definition, session.Current.Story, 0), null)).ToArray();
            var display = Candidate.Value.Catalog.Resolve(id, world, names, reflow: true);
            Assert.Equal("zh-CN", display.EffectiveLocale);
            Assert.Null(display.Reason);
        }
    }

    [PrivateInputFact(Bundle)]
    public void RecordAtThePriestChangesTheRefugeOnlyOnSuccessfulPublication()
    {
        var session = At(38, 21, 27, 0, 910, 76);
        foreach (bool record in new[] { false, true })
        {
            Talk(session, 139);
            Complete(session, until: s => s.Story.Wait is ChurchWait);
            Assert.Equal(new MapId("map-45"), session.Current.Story.EgressMap);
            Accept(session, new LeaveChurch(Assert.IsType<ChurchWait>(session.Current.Story.Wait).Token, Save: record));
            Complete(session);
            Assert.Equal(new MapId("map-45"), session.Current.Story.EgressMap);
        }
        for (int tick = 0; tick < 180 && !session.QueryFieldSnapshot(church: true).Allowed; tick++)
        {
            foreach (var actor in session.Current.Exploration!.AllEntities.Where(e => e.WaitingForSprite && e.SpriteReady != e.SpriteRequest))
                Accept(session, new EntitySpriteReady(actor.Slot, actor.SpriteRequest));
            Accept(session, new AdvanceSimulation(Ticks: 1));
        }
        var published = session.RecordChurchSnapshot(session.Current.SessionId, session.Current.Revision,
            data => data.Landing == new FieldReturnAnchor(new("map-38"), new(21, 27), 0));
        Assert.Null(published.Error);
        Assert.Equal(new MapId("map-38"), session.Current.Story.EgressMap);
        var refuge = session.Current.Exploration!.Definition.ChurchSavepoint!;
        Assert.Equal((new MapPosition(21, 27), (byte)0), (refuge.Position, refuge.Facing));
        Step(session, West, 38, 20, 27);
    }

    [PrivateInputFact(Bundle)]
    public void InteriorDoorRoundTripKeepsThePopulationAndTemporaryFlags()
    {
        var session = At(38, 31, 6, 3, 910, 921);
        var initial = session.Current.Exploration!;
        Assert.Contains(260, session.Current.Story.Flags);
        var zynk = Actor(session, 26);
        Step(session, South, 38, 18, 6);
        Step(session, North, 38, 31, 6);
        Assert.Equal(initial.AllEntities.Select(e => (e.Entity, e.Slot)),
            session.Current.Exploration!.AllEntities.Select(e => (e.Entity, e.Slot)));
        Assert.Equal((zynk.Slot, zynk.Position), (Actor(session, 26).Slot, Actor(session, 26).Position));
        Assert.Contains(260, session.Current.Story.Flags);
    }
}
