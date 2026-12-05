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
using static Sf2.Remake.Engine.Tests.GalamGuidanceTests;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class ForceSwordGuidanceTests
{
    private static readonly Lazy<ExplorationReadAccepted> Selected = new(ReadSelected);
    private static readonly ActorRef Bowie = new("ally-0"), Peter = new("ally-7");

    private static GameSession At(int map, int x, int y, params int[] flags) =>
        StartAt(Selected.Value, map, new(x, y), [.. AfterBaron, .. flags], facing: 1, egress: 38);

    private static void Walk(GameSession s, ExplorationDirection direction, int steps = 1)
    {
        for (int i = 0; i < steps; i++)
        {
            var field = s.Current.Exploration!;
            Accept(s, new Move(direction));
            Complete(s);
            var after = s.Current.Exploration!;
            Assert.NotEqual((field.Map, field.PlayerEntity.Position), (after.Map, after.PlayerEntity.Position));
        }
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void SouthernRoadOpensTheBattleAndThePaidReturnKeepsItsKnownOpponent()
    {
        var s = At(66, 25, 27, 538, 910);
        Expect(s, "ancient-shrine-goal", "southern-shrine-road", "ancient-shrine");
        Accept(s, new Move(South));
        Complete(s, until: state => state.Story.Wait is FieldTextWait { Text: 3029 });
        Assert.Null(s.QueryFieldGuidance());
        var paired = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), s.Definition);
        Assert.Null(paired.Error);
        var catalog = paired.Catalog!;
        NazcaPostCrashContentTests.ReadLine(s, catalog, 3029, new("entity-128"));
        Assert.Equal("九头蛇", catalog.ResolveName("name.enemy", 33, "HYDRA").Text);
        Assert.Equal("神力之剑", catalog.ResolveName("name.item", 67, "FORCE SWORD").Text);
        Complete(s, until: state => state.CanDebugWinBattle);
        Assert.Equal("battle-39", s.Current.Battle.Definition.Encounter);
        Assert.Contains(489, s.Current.Story.Flags);
        Assert.Null(s.QueryFieldGuidance());
        for (int turn = 0; s.Current.Selection!.Actor != Bowie; turn++)
        {
            Assert.True(turn < 12);
            Stay(s);
            Complete(s, until: state => state.CanDebugWinBattle);
        }
        Accept(s, new Confirm());
        Accept(s, new SelectSpell(new("egress", 1)));
        Accept(s, new SelectTarget(Bowie));
        Accept(s, new Confirm());
        Assert.Equal(new SpellRetreatPayment(new("egress", 1), 8), s.Current.BattleRetreat!.Payment);
        Assert.Null(s.QueryFieldGuidance());
        Complete(s);
        Assert.DoesNotContain(539, s.Current.Story.Flags);
        Assert.Equal(new MapId("map-38"), s.Current.Exploration!.Map);
        Expect(s, "return-to-hydra", "roft-west-departure");

        Accept(s, new Interact(new("entity-139")));
        Complete(s, until: state => state.Story.Wait is ChurchWait);
        Assert.Null(s.QueryFieldGuidance());
        Accept(s, new LeaveChurch(s.Current.Story.Wait!.Token, Save: false));
        Complete(s);
        Expect(s, "return-to-hydra", "roft-west-departure");

        var retry = At(66, 25, 27, 538, 489);
        Expect(retry, "return-to-hydra", "hydra-road");
        Accept(retry, new Move(South));
        Complete(retry, until: state => state.CanDebugWinBattle);
        Accept(retry, new DebugWinBattle());
        Complete(retry);
        Assert.Contains(539, retry.Current.Story.Flags);
        Expect(retry, "ancient-shrine-goal", "southern-ruins-road", "ancient-shrine");
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void FromTheSouthernEntranceThePartyTakesTheSwordAndWalksThroughTheHead()
    {
        var s = At(66, 33, 44, 538, 539);
        Expect(s, "ancient-shrine-goal", "southern-ruins-road", "ancient-shrine");
        Walk(s, North);
        Expect(s, "explore-ancient-shrine", "enter-shrine-door", "ancient-shrine");
        Walk(s, North, 10);
        Expect(s, "explore-ancient-shrine", "shrine-west-stairs", "ancient-shrine");
        Walk(s, North, 8); Walk(s, West, 4); Walk(s, South); Walk(s, West); Walk(s, South, 2);
        Expect(s, "explore-ancient-shrine", "explore-shrine-aisle", "ancient-shrine");
        Walk(s, South, 3);
        Accept(s, new Move(South));
        Complete(s, until: state => state.Story.Wait is FieldTextWait { Text: 3337 });
        Assert.Null(s.QueryFieldGuidance());
        Complete(s);
        Expect(s, "follow-lit-passage", "enter-lit-passage", "southern-ruins");
        Walk(s, North);
        Expect(s, "follow-lit-passage", "search-north-rock", "southern-ruins");
        Walk(s, North, 5);
        Accept(s, new Search(false));
        Complete(s);
        Assert.DoesNotContain(902, s.Current.Story.Flags);
        Accept(s, new Search());
        Complete(s, until: state => state.Story.Wait is MandatoryItemWait);
        var receipt = Assert.IsType<MandatoryItemWait>(s.Current.Story.Wait);
        Assert.True(receipt.Received);
        Assert.Equal(67, receipt.Item);
        Assert.DoesNotContain(902, s.Current.Story.Flags);
        Assert.Null(s.QueryFieldGuidance());
        Accept(s, new Acknowledge(receipt.Token));
        Complete(s);
        Expect(s, "find-tower-door", "leave-rock-chamber", "devils-head");
        var recipient = receipt.Member!.Value;
        var sword = Assert.Single(s.QueryFieldActions(recipient).Items, i => i.Word == 67);
        Accept(s, new FieldGive(recipient, sword.Slot, sword.Word, Peter));
        s = ColdRestore(s);
        Expect(s, "find-tower-door", "leave-rock-chamber", "devils-head");
        Walk(s, South, 6);
        Expect(s, "find-tower-door", "return-shrine-stairs", "devils-head");
        Walk(s, South, 4); Walk(s, West, 6); Walk(s, North, 2); Walk(s, West); Walk(s, North, 5);
        Expect(s, "find-tower-door", "leave-shrine-hall", "devils-head");
        Walk(s, North, 2); Walk(s, East, 3); Walk(s, South, 3); Walk(s, East);
        Walk(s, South, 3); Walk(s, East); Walk(s, South, 3);
        Expect(s, "find-tower-door", "leave-shrine-grounds", "devils-head");
        Walk(s, South, 10);
        Expect(s, "find-tower-door", "approach-stone-head", "devils-head");

        // The eastern inlet is reached from above the hills, even from the southern ruins.
        Walk(s, South); Walk(s, West, 4); Walk(s, North, 9); Walk(s, West); Walk(s, North);
        Walk(s, West); Walk(s, North, 15); Walk(s, East, 10); Walk(s, South, 7);
        Walk(s, West); Walk(s, South); Walk(s, West);
        Expect(s, "find-tower-door", "use-sword-at-head", "devils-head");
        Walk(s, North, 6);
        Accept(s, new Search());
        Complete(s, until: state => state.Story.Wait is FieldTextWait { Text: 3512 });
        Complete(s);
        var carried = Assert.Single(s.QueryFieldActions(Peter).Items, i => i.Word == 67);
        Accept(s, new FieldUseItem(Peter, carried.Slot, carried.Word));
        Complete(s, until: state => state.Story.Wait is FieldTextWait { Text: 3513 });
        Assert.Null(s.QueryFieldGuidance());
        Complete(s);
        Expect(s, "enter-head-passage", "walk-through-head", "devils-head");
        Walk(s, South, 7);
        Expect(s, "enter-head-passage", "approach-stone-head", "devils-head");
        Walk(s, West);
        Expect(s, "enter-head-passage", "walk-through-head", "devils-head");
        var joined = s.Current.Story.PartyLists!.Joined;
        Walk(s, North, 7);
        Assert.Equal((new MapId("map-28"), new MapPosition(16, 30)),
            (s.Current.Exploration!.Map, s.Current.Exploration.PlayerEntity.Position));
        Assert.Equal(joined, s.Current.Story.PartyLists!.Joined);
        Assert.Contains(s.QueryFieldActions(Peter).Items, i => i.Word == 67);
        Assert.Null(s.QueryFieldGuidance());
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void TheClosedStatueUsesJoinedInventoryAndTheOpenPassageNeedsNoRecruit()
    {
        var world = Selected.Value;
        var party = world.Start.Party;
        var reserve = new ActorRef("ally-22");
        var actors = party.Actors.Select(a => a.Actor == reserve
            ? a with { Hp = 0, SourceLoadout = new([67, 127, 127, 127], []) } : a);
        var depot = new BattleItemCustody([], new Dictionary<byte, byte>(), [67]);
        var carried = new BattleStartInput(party.Encounter, actors, party.MainSeed, party.ThinkingSeed,
            party.Gold, party.NewBattle, party.ActiveAllies, depot);
        GameSession Head(params int[] flags)
        {
            var map = world.Definition.Exploration!.Maps[new("map-41")];
            var start = new ExplorationStartInput(map.Map, new("entity-0"), new(6, 8), 3, 32,
                [0, 7, 32, 39, 67, 70, 80, .. flags], carried,
                display: new(3, map.BasePalette!, map.BasePalette!, FullFadeVisibility.BaseRestored),
                textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-38"));
            var result = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start));
            Assert.Null(result.Result.Failure);
            Complete(result.Session);
            return result.Session;
        }
        var closed = Head();
        Expect(closed, "explore-southern-ruins", "inspect-closed-statue", "southern-ruins");
        var missing = Head(902);
        Assert.Contains((byte)67, missing.Current.Exploration!.Party.ItemCustody!.Depot);
        Expect(missing, "locate-force-sword", "check-sword-custody", "devils-head");
        var held = Head(22);
        Assert.DoesNotContain(22, held.Current.Story.PartyLists!.Active);
        Assert.Equal(0, held.QueryPartyDetails()!.Members.Single(m => m.Carried.Actor == reserve).Carried.Hp);
        Expect(held, "investigate-with-sword", "use-sword-at-head", "devils-head");
        var slot = Assert.Single(held.QueryFieldActions(reserve).Items, i => i.Word == 67);
        var use = new FieldUseItem(reserve, slot.Slot, slot.Word);
        Assert.Contains(Accept(held, use).Observations, o => o.Kind == "field-no-effect");
        Expect(held, "investigate-with-sword", "use-sword-at-head", "devils-head");
        Walk(held, South); Walk(held, North);
        Accept(held, use);
        Complete(held);
        Assert.Contains(930, held.Current.Story.Flags);
        Assert.DoesNotContain(902, held.Current.Story.Flags);
        Assert.DoesNotContain(539, held.Current.Story.Flags);
        var opened = Head(930);
        Expect(opened, "enter-head-passage", "walk-through-head", "devils-head");
        Assert.DoesNotContain(28, opened.Current.Story.PartyLists!.Joined);
        Assert.DoesNotContain(71, opened.Current.Story.Flags);
        foreach (int later in new[] {490, 540, 903, 541, 983, 500})
            Assert.Null(Head(930, later).QueryFieldGuidance());
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void TheTwoEntrancesKeepIndependentLayoutAndDisclosure()
    {
        var history = AfterBaron.Except([4, 508]).Append(539).ToArray();
        var noHead = StartAt(Selected.Value, 66, new(36, 28), history, egress: 38);
        Expect(noHead, "explore-southern-ruins", "southern-ruins-road", "southern-ruins");
        Walk(noHead, West);
        Assert.Equal(new MapId("map-66"), noHead.Current.Exploration!.Map);
        var south = StartAt(Selected.Value, 66, new(33, 44), history, egress: 38);
        Walk(south, North);
        Expect(south, "explore-southern-ruins", "enter-shrine-door", "southern-ruins");
        var open = StartAt(Selected.Value, 66, new(36, 28), [.. history, 930], egress: 38);
        Expect(open, "enter-head-passage", "head-road-closed", "devils-head");
    }
}

public sealed class PreviousShrineGuidanceTests
{
    [PrivateInputFact("SF2_PRIVATE_BATTLE39_OUTCOME")]
    public void Battle39OutcomePairKeepsItsApproachAndStopsBeforeTheSwordScripts()
    {
        var root = PrivateInputFactAttribute.RequireInput("SF2_PRIVATE_BATTLE39_OUTCOME");
        string Input(string key) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{key}.json");
        var read = new OpeningNewGameReader(Path.Combine(root, "world.json"), Input("BATTLE01_DATA"), Input("BATTLE01_SCENE"),
            Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"), Input("ENEMY_GOLD"), 123, 456,
            Path.Combine(root, "main-scenes.json")).Read();
        var world = Assert.IsType<ExplorationReadAccepted>(read);
        Assert.Null(DisplayCatalogReader.Read(File.ReadAllBytes(Path.Combine(root, "world.zh-CN.json")), world.Definition).Error);
        var flags = AfterBaron.Append(538).ToArray();
        Expect(StartAt(world, 66, new(25, 27), flags), "ancient-shrine-goal", "southern-shrine-road", "ancient-shrine");
        Assert.Null(StartAt(world, 66, new(25, 27), [.. flags, 539]).QueryFieldGuidance());
        Assert.Null(StartAt(world, 42, new(39, 3), [.. flags, 901]).QueryFieldGuidance());
    }
}
