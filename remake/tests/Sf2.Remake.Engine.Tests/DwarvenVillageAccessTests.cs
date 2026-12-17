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
using static Sf2.Remake.Engine.Tests.MagicTunnelAccessTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class DwarvenVillageAccessTests
{
    private const string Bundle = "SF2_PRIVATE_DWARVEN_VILLAGE_WORLD";
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate =
        new(() => Battle42OutcomeTests.ReadWorld(Bundle));
    private static readonly ActorRef Carrier = new("ally-22"), Leader = new("ally-0");

    private static GameSession Start(int map, int x, int y, byte facing, bool depot = false,
        int[]? extra = null, int[]? omit = null, short steps = 0, int fullPacks = 0, bool wounded = false)
    {
        var a = Candidate.Value.World;
        var field = a.Definition.Exploration!.Maps[new($"map-{map}")];
        int[] flags = [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80, 156, 399, 440, 442, 443, 484, 485,
            486, 487, 508, 532, 533, 534, 535, 536, 537, 611, 830, 833, 836, 910, 999, .. extra ?? []];
        var party = a.Start.Party.WithActiveAllies([Leader, new("ally-7")]);
        var actors = party.Actors.Select(actor =>
        {
            if (wounded && actor.Actor == Leader) return actor with { Hp = 1 };
            bool full = fullPacks == 4 && actor.Actor.Value is "ally-0" or "ally-7" or "ally-22" or "ally-24"
                || fullPacks == 1 && actor.Actor == Leader;
            if (!full && actor.Actor != Carrier) return actor;
            ushort[] pack = full ? [0, 0, 0, 0] : [127, 127, 127, 127];
            if (actor.Actor == Carrier && !depot) pack[0] = 115;
            return FieldInventory.WithLoadout(actor, new(pack, actor.SourceLoadout!.Spells));
        });
        var custody = depot ? party.ItemCustody!.WithDepot(new([new(115, 1)])) : party.ItemCustody;
        var start = new ExplorationStartInput(field.Map, new("entity-0"), new(x, y), facing, 32,
            flags.Except(omit ?? []), party.WithResources(actors, 60, custody), textSettings: new(2, 0, 0),
            stepCounter: steps, display: new(3, field.BasePalette!, field.BasePalette!, FullFadeVisibility.BaseRestored),
            egressMap: new("map-38"));
        var s = Assert.IsType<SessionStarted>(GameSession.Start(a.Definition, start)).Session;
        Complete(s);
        return s;
    }

    private static ExplorationState Here(GameSession s, int map, int x, int y, byte facing)
    {
        Assert.True(s.Current.CanWaitAtInput);
        var field = s.Current.Exploration!;
        Assert.Equal((new MapId($"map-{map}"), new MapPosition(x, y), facing),
            (field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        return field;
    }

    private static void Line(GameSession s, int id)
    {
        Complete(s, until: c => c.Story.Wait is FieldTextWait w && w.Text == id);
        var wait = Assert.IsType<FieldTextWait>(s.Current.Story.Wait);
        var world = s.Definition.Exploration!;
        var en = DisplayCatalog.Canonical(wait, world);
        Assert.Null(en.Reason);
        Assert.NotEmpty(en.Text);
        var zh = Candidate.Value.Catalog.Resolve(wait, world, reflow: true);
        Assert.Equal("zh-CN", zh.EffectiveLocale);
        Assert.Null(zh.Reason);
        Assert.Empty(zh.NameDiagnostics ?? []);
    }

    private static FieldUseItem Stone(GameSession s)
    {
        var item = Assert.Single(s.QueryFieldActions(Carrier).Items, i => i.Word == 115);
        Assert.Equal(FieldRecoveryEffect.MapEvent, item.Use);
        return new(Carrier, item.Slot, item.Word);
    }

    [PrivateInputFact(Bundle)]
    public void StoneNeedsCurrentJoinedSlotAndOccupiedTileFacingWest()
    {
        var depot = Start(77, 43, 42, 2, depot: true);
        var before = depot.Current;
        foreach (var id in new[] { 0, 7, 22, 24 })
            Assert.DoesNotContain(depot.QueryFieldActions(new($"ally-{id}")).Items, i => i.Word == 115);
        Assert.Equal("field-item-slot", Send(depot, new FieldUseItem(Carrier, 0, 115)).Failure!.Code);
        Assert.Same(before, depot.Current);
        Step(depot, West);
        Here(depot, 77, 43, 42, 2);
        foreach (var (x, facing) in new (int, byte)[] { (43, 0), (44, 2) })
        {
            var s = Start(77, x, 42, facing);
            var prior = s.Current;
            Assert.Equal("field-no-effect", Assert.Single(Accept(s, Stone(s)).Observations).Kind);
            Assert.Same(prior.Exploration!.Party, Here(s, 77, x, 42, facing).Party);
            Assert.DoesNotContain(900, s.Current.Story.Flags);
        }
    }

    [PrivateInputFact(Bundle)]
    public void ReserveStoneOpensOnceAndThreeStepsReachTheVillage()
    {
        var s = Start(77, 43, 42, 2);
        var before = s.Current;
        Assert.Equal("field-stale-item", Send(s, new FieldUseItem(Carrier, 0, 116)).Failure!.Code);
        Assert.Equal("field-item-slot", Send(s, new FieldUseItem(Carrier, 1, 115)).Failure!.Code);
        Assert.Same(before, s.Current);
        Assert.Equal(0xC086, s.Current.Exploration!.Layout[42, 42]);
        Assert.Contains(Accept(s, Stone(s)).Observations, o => o.Kind == "field-item-event");
        Line(s, 421);
        Assert.DoesNotContain(900, s.Current.Story.Flags);
        var message = Assert.IsType<FieldTextWait>(s.Current.Story.Wait);
        Assert.Contains(message.DisplayNames!, n => n.ItemId == 115);
        Assert.Equal("field-snapshot-busy", s.QueryFieldSnapshot().Error);
        void Cue(string name, int block)
        {
            Complete(s, until: c => c.Story.Wait is PresentationWait);
            var cue = Assert.IsType<PresentationWait>(s.Current.Story.Wait);
            Assert.Equal(name, cue.Cue.Resource);
            if (name == "white-pulses") Assert.Equal(24, cue.Cue.DurationTicks);
            Assert.Contains(900, s.Current.Story.Flags);
            Assert.Equal(block, s.Current.Exploration!.Layout[42, 42]);
            Assert.Equal("field-snapshot-busy", s.QueryFieldSnapshot().Error);
            Accept(s, new CompletePresentation(cue.Token, cue.Cue.Kind));
        }
        void Pause(byte quake)
        {
            Complete(s, until: c => c.Story.Wait is TickWait);
            Assert.Equal(60, Assert.IsType<TickWait>(s.Current.Story.Wait).Remaining);
            Assert.Equal(quake, s.Current.Exploration!.Quake);
            Accept(s, new AdvanceSimulation(s.Current.Story.Wait!.Token, Ticks: 60));
        }
        Cue("SFX_BIG_DOOR_RUMBLE", 0xC086);
        Pause(1);
        Cue("SFX_BOOST", 0xC086);
        Cue("white-pulses", 0xC086);
        Cue("white-pulses", 4);
        Pause(1);
        Pause(0);
        Complete(s);
        var opened = Here(s, 77, 43, 42, 2);
        Assert.Equal(4, opened.Layout[42, 42]);
        Accept(s, Stone(s));
        Line(s, 421);
        Line(s, 422);
        Complete(s, until: c => c.CanWaitAtInput || c.Story.Wait is PresentationWait or TickWait);
        Assert.True(s.Current.CanWaitAtInput);
        Assert.Same(opened.Layout, s.Current.Exploration!.Layout);
        s = ColdRestore(s);
        Assert.Contains(900, s.Current.Story.Flags);
        Assert.Equal(4, Here(s, 77, 43, 42, 2).Layout[42, 42]);
        Stone(s);
        Step(s, West, 3);
        Here(s, 29, 15, 20, 1);
        Stone(s);
        Step(s, North);
        Here(s, 29, 15, 19, 1);
    }

    [PrivateInputFact(Bundle)]
    public void StairsPreservePopulationFlagsAndWorkingChest()
    {
        var s = Start(29, 9, 10, 2, extra: [193, 300, 900], omit: [80], steps: 25000, wounded: true);
        var field = s.Current.Exploration!;
        Assert.Equal(field.Definition.Search!.OpenChest, field.Layout[7, 2]);
        var visual = s.Definition.Exploration!.Visuals!.Maps[field.Map];
        Assert.Equal(new[] { 37, 37 }, visual.Music.Select(m => m.Field));
        var animation = Assert.IsType<MapTileAnimation>(visual.TileAnimation);
        Assert.Equal(new[] { -1, 0, 0, 1, 1, 0 }, new[] { 1, 2, 21, 22, 41, 42 }.Select(i => animation.PhaseAt(i)));
        Assert.All(animation.Phases, p => Assert.NotEmpty(p.Blocks));
        Assert.Equal(2, field.Definition.Traversal.ActiveAreas.Count);
        Assert.Equal(18, field.Definition.Events.Count(e => e.Kind == ExplorationEventKind.Warp));
        Step(s, West);
        var inside = Here(s, 29, 40, 10, 2);
        Assert.Equal((short)4999, s.Current.Story.StepCounter);
        Assert.True(inside.Party.Actors.Single(a => a.Actor == Leader).Hp > 1);
        Assert.DoesNotContain(80, s.Current.Story.Flags);
        Assert.Contains(300, s.Current.Story.Flags);
        Assert.Same(field.Layout, inside.Layout);
        Step(s, West);
        Here(s, 29, 39, 11, 6); // Southwest on the sloping step.
        Step(s, East);
        var outside = Here(s, 29, 8, 10, 0);
        Assert.Same(field.Layout, outside.Layout);
        Assert.Same(field.PopulationSource, outside.PopulationSource);
        Assert.Equal(field.Aliases, outside.Aliases);
        Assert.Contains(300, s.Current.Story.Flags);
        Assert.DoesNotContain(80, s.Current.Story.Flags);
        Assert.Equal((short)0, s.Current.Story.StepCounter);
        Step(s, East);
        Here(s, 29, 9, 10, 0);
    }

    [PrivateInputFact(Bundle)]
    public void BothExitsRebuildTheRoadAndReentryRestoresTheVillage()
    {
        foreach (bool north in new[] { true, false })
        {
            var s = Start(29, north ? 28 : 15, north ? 1 : 20, north ? (byte)1 : (byte)3,
                extra: [193, 194, 195, 256, 383, 900], omit: [80], steps: 25000, wounded: true);
            Step(s, north ? North : South);
            var road = Here(s, 77, 41, 42, 3);
            Assert.Equal(4, road.Layout[42, 42]);
            Assert.Equal((short)4999, s.Current.Story.StepCounter);
            Assert.True(road.Party.Actors.Single(a => a.Actor == Leader).Hp > 1);
            Assert.Contains(80, s.Current.Story.Flags);
            Assert.DoesNotContain(s.Current.Story.Flags, flag => flag is >= 256 and < 384);
            Step(s, East);
            Here(s, 77, 42, 42, 0);
            Step(s, West, 2);
            var village = Here(s, 29, 15, 20, 1);
            Assert.Empty(s.QueryUnclaimedFieldItems());
            Assert.Equal(village.Definition.Search!.OpenChest, village.Layout[7, 2]);
            Assert.Equal(village.Definition.Search.OpenChest, village.Layout[18, 18]);
            Assert.Contains(195, s.Current.Story.Flags);
            Assert.Equal(new MapPosition(39, 5), village.Entities[new("entity-128")].Position);
        }
    }

    [PrivateInputFact(Bundle)]
    public void ScrollLoadsTheFlagCopyWithoutRebuildingTheVisit()
    {
        var s = Start(76, 1, 22, 2, extra: [300, 900], omit: [80], steps: 25000, wounded: true);
        Step(s, West);
        var road = Here(s, 77, 62, 22, 2);
        Assert.Equal(4, road.Layout[42, 42]);
        Assert.Equal((short)24999, s.Current.Story.StepCounter);
        Assert.Equal(1, road.Party.Actors.Single(a => a.Actor == Leader).Hp);
        Assert.DoesNotContain(80, s.Current.Story.Flags);
        Assert.Contains(300, s.Current.Story.Flags);
        Step(s, West);
        Here(s, 77, 61, 22, 2);
    }

    [PrivateInputFact(Bundle)]
    public void ArmedRoadInterceptsTheExitBeforeExploration()
    {
        foreach (bool repeat in new[] { false, true })
        {
            var s = Start(29, 15, 20, 3, extra: [437, 900], omit: repeat ? [] : [487, 537]);
            Accept(s, new Move(South));
            Complete(s, until: c => c.Story.EnteringBattle?.Encounter == "battle-37");
            if (!repeat)
            {
                Complete(s, until: c => c.Story.Wait is FieldTextWait);
                Assert.Contains(437, s.Current.Story.Flags);
                continue;
            }
            var texts = new List<(int Id, int? Speaker)>();
            Complete(s, texts, c => c.HasBattleControl && c.StopReason == SessionStopReason.PlayerInput);
            Assert.Empty(texts);
            Assert.DoesNotContain(437, s.Current.Story.Flags);
            Assert.Contains(537, s.Current.Story.Flags);
            Assert.Equal("battle-37", s.Current.Battle.Definition.Encounter);
            Accept(s, new Confirm());
            Assert.Equal(BattleSelectionStage.ActionChoice, s.Current.Selection!.Stage);
        }
    }

    private static void Talk(GameSession s, int id)
    {
        EntityRef target = new($"entity-{id}");
        Assert.Equal(target, s.QueryExplorationInteraction());
        Accept(s, new Interact(target));
    }

    private static FieldSearchResult Feedback(GameSession s)
    {
        var wait = Assert.IsType<FieldSearchWait>(s.Current.Story.Wait);
        Accept(s, new Acknowledge(wait.Token));
        Assert.True(s.Current.CanWaitAtInput);
        return wait.Result;
    }

    [PrivateInputFact(Bundle)]
    public void AllFourConversationsAndTheUnavailableSmithReturnControl()
    {
        foreach (var (id, x, y, facing, lines) in new (int, int, int, byte, int[])[] {
            (131, 45, 5, 0, [2125]), (132, 59, 17, 1, [2126, 2127]),
            (133, 37, 13, 1, [2128, 2129]), (134, 36, 7, 0, [2130, 2131]) })
        {
            var s = Start(29, x, y, facing, extra: [900]);
            Talk(s, id);
            foreach (int text in lines) Line(s, text);
            Complete(s);
            Here(s, 29, x, y, facing);
            Assert.Null(s.Current.Story.EventCaller);
            Step(s, West);
            Here(s, 29, x - 1, y, 2);
        }
        var smith = Start(29, 38, 5, 0, extra: [900]);
        var party = smith.Current.Exploration!.Party;
        Talk(smith, 128);
        Assert.Equal(FieldSearchKind.Unavailable, Feedback(smith).Kind);
        var after = smith.Current.Exploration!.Party;
        Assert.Equal(party.Actors, after.Actors);
        Assert.Same(party.ItemCustody, after.ItemCustody);
        Assert.Equal(party.Gold, after.Gold);
        Step(smith, West);
        Here(smith, 29, 37, 5, 2);
    }

    [PrivateInputFact(Bundle)]
    public void ShopUsesTheOpenSideOfTheDeskAndChargesForOneHerb()
    {
        var side = Start(29, 57, 10, 0, extra: [900]);
        Assert.Null(side.QueryExplorationInteraction());
        var s = Start(29, 59, 11, 1, extra: [900]);
        Talk(s, 130);
        Complete(s, until: c => c.Story.Wait is ShopWait);
        var menu = ShopServiceTests.Wait(s);
        Assert.Equal(new byte[] { 0, 1, 2, 3, 5, 4 }, menu.Definition.Stock);
        foreach (byte item in menu.Definition.Stock)
            Assert.Equal("zh-CN", Candidate.Value.Catalog.ResolveName("name.item", item,
                s.Definition.FieldPreparation!.Items[item].Name).EffectiveLocale);
        int Herbs() => s.Current.Exploration!.Party.Actors.Single(a => a.Actor == Leader).SourceLoadout!.Items.Count(i => i == 0);
        var before = Herbs();
        ShopServiceTests.Buy(s, 0, Leader);
        var price = ShopServiceTests.Wait(s).Offer!.Price;
        ShopServiceTests.Pay(s);
        Assert.Equal(60u - price, s.Current.Exploration!.Party.Gold);
        Assert.Equal(before + 1, Herbs());
        ShopServiceTests.Continue(s);
        for (int i = 0; i < 4 && s.Current.Story.Wait is ShopWait wait; i++) Accept(s, new BackShop(wait.Token));
        Complete(s);
        Step(s, West);
        Here(s, 29, 58, 11, 2);
    }

    [PrivateInputFact(Bundle)]
    public void OnlyPublishedRecordSetsTheRefugeForTheNextPaidReturn()
    {
        var s = Start(29, 55, 10, 1, extra: [900], omit: [399]);
        Talk(s, 129);
        Complete(s, until: c => c.Story.Wait is ChurchWait);
        Accept(s, new LeaveChurch(s.Current.Story.Wait!.Token, Save: true));
        Complete(s);
        for (int i = 0; i < 180 && !s.QueryFieldSnapshot(church: true).Allowed; i++)
        {
            foreach (var actor in s.Current.Exploration!.AllEntities.Where(e => e.WaitingForSprite && e.SpriteReady != e.SpriteRequest))
                Accept(s, new EntitySpriteReady(actor.Slot, actor.SpriteRequest));
            Accept(s, new AdvanceSimulation(Ticks: 1));
        }
        var before = s.Current;
        var refused = s.RecordChurchSnapshot(before.SessionId, before.Revision, _ => false);
        Assert.NotNull(refused.Data);
        Assert.Same(before, s.Current);
        Assert.DoesNotContain(399, s.Current.Story.Flags);
        Assert.Equal(new MapId("map-38"), s.Current.Story.EgressMap);
        var published = s.RecordChurchSnapshot(before.SessionId, before.Revision, data =>
            data.Landing == new FieldReturnAnchor(new("map-29"), new(55, 10), 1));
        Assert.Null(published.Error);
        Assert.Equal(new MapId("map-29"), s.Current.Story.EgressMap);
        Assert.Contains(399, s.Current.Story.Flags);
        s = ColdRestore(s);
        Here(s, 29, 55, 10, 1);
        Step(s, East, 2);
        Step(s, North);
        Step(s, East, 2);
        Step(s, North, 2);
        Step(s, East);
        Here(s, 29, 28, 6, 0);
        Step(s, North, 6);
        Here(s, 77, 41, 42, 3);
        var cast = Accept(s, new FieldCast(Leader, new("egress", 1)));
        Assert.Contains(cast.Observations, o => o.Kind == "field-egress-paid");
        Complete(s);
        Here(s, 29, 55, 10, 1);
        Step(s, West);
        Here(s, 29, 54, 10, 2);
    }

    private static FieldSearchResult Investigate(GameSession s)
    {
        Assert.True(s.CanSearch);
        Accept(s, new Search());
        return Feedback(s);
    }

    [PrivateInputFact(Bundle)]
    public void BookUsesTheFacedTileAndBothTextCatalogs()
    {
        var s = Start(29, 54, 10, 1, extra: [900]);
        var result = Investigate(s);
        Assert.Equal(FieldSearchKind.Description, result.Kind);
        Assert.Equal(new[] { 427, 4175 }, result.Texts);
        var world = s.Definition.Exploration!;
        foreach (int id in result.Texts)
        {
            DisplayNameBinding[] names = id == 427 ? [new(0, 0, CharacterNames.Member(s.Definition, s.Current.Story, 0), null)] : [];
            Assert.Null(DisplayCatalog.Canonical(id, world, names).Reason);
            var zh = Candidate.Value.Catalog.Resolve(id, world, names, reflow: true);
            Assert.Equal("zh-CN", zh.EffectiveLocale);
            Assert.Null(zh.Reason);
        }
        Step(s, East);
        Here(s, 29, 55, 10, 0);
    }

    [PrivateInputFact(Bundle)]
    public void FullPacksKeepEachRewardRetryableAndSettledVisitsCannotDuplicateIt()
    {
        foreach (var (x, y, flag, item, chest) in new (int, int, int, ushort, bool)[] {
            (7, 2, 193, 23, true), (18, 18, 194, 6, true), (44, 19, 195, 101, false) })
        {
            GameSession Stand(int full) => Start(29, x, y + (chest ? 1 : -1), chest ? (byte)1 : (byte)3,
                extra: [900], fullPacks: full);
            var receipt = new FieldItemReceipt(new("map-29"), new(x, y), flag, chest);
            var all = Stand(4);
            var field = all.Current.Exploration!;
            var full = Investigate(all);
            Assert.Equal(FieldSearchKind.Full, full.Kind);
            Assert.Equal(receipt, full.Receipt);
            Assert.Same(field.Layout, all.Current.Exploration!.Layout);
            Assert.Equal(field.Party.Actors, all.Current.Exploration.Party.Actors);
            Assert.Same(field.Party.ItemCustody, all.Current.Exploration.Party.ItemCustody);
            Assert.DoesNotContain(flag, all.Current.Story.Flags);
            Accept(all, new FieldDrop(Leader, 0, 0));
            Assert.Equal(Leader, Investigate(all).Recipient);

            var s = Stand(1);
            Assert.Contains(receipt.Position, s.QueryUnclaimedFieldItems());
            var reward = Investigate(s);
            Assert.Equal(FieldSearchKind.Item, reward.Kind);
            Assert.Equal(receipt, reward.Receipt);
            Assert.Equal(item, reward.ItemWord);
            Assert.Equal(new ActorRef("ally-7"), reward.Recipient);
            Assert.Equal("zh-CN", Candidate.Value.Catalog.ResolveName("name.item", item, reward.ItemName!).EffectiveLocale);
            s = ColdRestore(s);
            Assert.Contains(flag, s.Current.Story.Flags);
            if (chest) Assert.Equal(field.Definition.Search!.OpenChest, s.Current.Exploration!.Layout[x, y]);
            var repeat = Investigate(s);
            Assert.Equal(FieldSearchKind.Empty, repeat.Kind);
            Assert.Equal(receipt, repeat.Receipt);
            Assert.Null(repeat.ItemWord);
            Assert.Single(s.Current.Exploration!.Party.Actors.Single(a => a.Actor == reward.Recipient)
                .SourceLoadout!.Items, i => i == item);
            Step(s, West);
            Here(s, 29, x - 1, y + (chest ? 1 : -1), 2);
        }
    }
}
