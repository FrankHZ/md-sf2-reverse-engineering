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

public sealed class GransRoadGuidanceTests
{
    private static readonly Lazy<ExplorationReadAccepted> Selected = new(ReadSelected);
    // Carried crash unlocks, a completed Roft road and the early shrine disclosure.
    // Neither the town greeting nor either optional Zynk role is part of this start.
    private static readonly int[] Grans = [0, 4, 7, 22, 24, 32, 39, 65, 67, 70, 80, 399, 440, 442, 443,
        484, 485, 508, 530, 531, 532, 533, 534, 535, 611, 612, 663, 700, 830, 833, 836, 999];

    private static GameSession At(int map, int x, int y, params int[] history) =>
        StartAt(Selected.Value, map, new(x, y), [.. Grans, .. history], egress: 38);

    private static void Expect(GameSession session, string goal, string route)
    {
        var state = session.Current;
        var guide = Assert.IsType<FieldGuidance>(session.QueryFieldGuidance());
        Assert.Equal(("guidance." + goal, "guidance." + route), (guide.ObjectiveKey, guide.RouteKey));
        Assert.Equal(guide, session.QueryFieldGuidance());
        Assert.Same(state, session.Current);
    }

    private static void Walk(GameSession session, ExplorationDirection direction, int map, int x, int y)
    {
        Accept(session, new Move(direction));
        Complete(session);
        var field = session.Current.Exploration!;
        Assert.Equal((new MapId($"map-{map}"), new MapPosition(x, y)), (field.Map, field.PlayerEntity.Position));
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void BothFieldEntrancesAndTheSouthernReturnUseTheirOwnRoad()
    {
        var north = At(76, 1, 32, 436);
        Expect(north, "follow-grans-road", "roft-west-crossing");
        Walk(north, West, 77, 62, 32);
        Expect(north, "follow-grans-road", "flower-north-entrance");
        for (int x = 61; x >= 57; x--) Walk(north, West, 77, x, 32);
        Accept(north, new Move(South));
        Complete(north, until: state => state.Story.Wait is FieldTextWait { Text: 2946 });
        Assert.Null(north.QueryFieldGuidance());
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), north.Definition);
        Assert.Null(catalog.Error);
        var line = catalog.Catalog!.Resolve((FieldTextWait)north.Current.Story.Wait!,
            north.Definition.Exploration!, reflow: true);
        Assert.Equal("zh-CN", line.EffectiveLocale);
        Assert.Null(line.Reason);

        // The ordinary completed field has both exits and can be crossed again.
        var south = At(77, 57, 35, 486, 536);
        Expect(south, "beyond-the-flowers", "beyond-flower-exit");
        Walk(south, North, 53, 10, 30);
        Expect(south, "beyond-the-flowers", "flower-field-south");
        Walk(south, South, 77, 57, 35);
        Expect(south, "beyond-the-flowers", "beyond-flower-exit");
        Assert.DoesNotContain(487, south.Current.Story.Flags);
        Expect(At(77, 57, 35, 487), "return-to-red-baron", "beyond-flower-exit");
        Assert.Null(At(77, 57, 62, 537).QueryFieldGuidance());
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void FlowerRetryAndPaidReturnKeepTheKnownFightAtTheRoftChurch()
    {
        var retry = At(77, 57, 35, 436, 486, 910);
        Expect(retry, "return-to-prism-flowers", "flower-south-entrance");
        Accept(retry, new Move(North));
        Complete(retry, until: s => s.CanDebugWinBattle);
        Assert.Null(retry.QueryFieldGuidance());
        var bowie = new ActorRef("ally-0");
        for (int turns = 0; retry.Current.Selection!.Actor != bowie; turns++)
        {
            Assert.True(turns < 12);
            Stay(retry);
            Complete(retry, until: s => s.CanDebugWinBattle);
        }
        Accept(retry, new Confirm());
        Accept(retry, new SelectSpell(new("egress", 1)));
        Accept(retry, new SelectTarget(bowie));
        Accept(retry, new Confirm());
        var retreat = Assert.IsType<BattleRetreatState>(retry.Current.BattleRetreat);
        Assert.Null(retry.QueryFieldGuidance());
        Accept(retry, new CompleteTextReveal(retreat.Token));
        Accept(retry, new Acknowledge(retreat.Token));
        Complete(retry);
        Assert.Equal(new MapPosition(21, 27), retry.Current.Exploration!.PlayerEntity.Position);
        Expect(retry, "return-to-prism-flowers", "roft-west-departure");
        Walk(retry, West, 38, 20, 27);
        Expect(At(45, 12, 25, 536, 487), "return-to-red-baron", "dojo-priest-or-west");
        Assert.Null(At(31, 20, 8, 536, 487).QueryFieldGuidance());
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void SouthernCrossingAndDrawbridgeUseIndependentLocalApproaches()
    {
        var edge = At(77, 31, 62, 536, 537);
        Expect(edge, "follow-southern-road", "galam-south-crossing");
        Walk(edge, South, 66, 31, 1);
        Expect(edge, "follow-southern-road", "enter-galam-north");
        Walk(edge, North, 77, 31, 62);
        Expect(edge, "follow-southern-road", "galam-south-crossing");

        var bridge = At(66, 30, 8, 537, 488);
        Expect(bridge, "return-to-geshp", "drawbridge-road");
        Accept(bridge, new Move(South));
        Complete(bridge, until: state => state.CanDebugWinBattle);
        Assert.Equal("battle-38", bridge.Current.Battle.Definition.Encounter);
        Assert.Null(bridge.QueryFieldGuidance());

        var aftermath = At(66, 30, 12, 537, 488, 538);
        Expect(aftermath, "ancient-shrine-goal", "southern-shrine-road");
        Walk(aftermath, South, 66, 30, 13);
        Expect(aftermath, "ancient-shrine-goal", "southern-shrine-road");
        var withoutDisclosure = StartAt(Selected.Value, 66, new(25, 27),
            [.. Grans.Where(flag => flag != 612), 538], egress: 38);
        Expect(withoutDisclosure, "follow-southern-road", "continue-across-grans");
        foreach (var (flag, goal) in new[] { (489, "return-to-hydra"), (539, "ancient-shrine-goal"),
            (901, "follow-lit-passage"), (902, "locate-force-sword"), (930, "enter-head-passage") })
            Expect(At(38, 21, 27, 910, 538, flag), goal, "roft-west-departure");
        foreach (int later in new[] { 490, 541, 492, 543, 981, 984, 500 })
            Assert.Null(At(38, 21, 27, 910, 538, later).QueryFieldGuidance());
    }

    [PrivateInputFact("SF2_PRIVATE_ROFT_WORLD")]
    public void EarlierRoftWorldEndsAtItsWesternBoundary()
    {
        string root = PrivateInputFactAttribute.RequireInput("SF2_PRIVATE_ROFT_WORLD");
        string Input(string name) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{name}.json");
        var read = new OpeningNewGameReader(Path.Combine(root, "world.json"), Input("BATTLE01_DATA"),
            Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"),
            Input("ENEMY_GOLD"), 123, 456, Path.Combine(root, "main-scenes.json")).Read();
        var world = Assert.IsType<ExplorationReadAccepted>(read);
        var road = StartAt(world, 76, new(8, 48), [.. Grans, 436], egress: 45);
        Expect(road, "visit-roft", "enter-roft");
        var town = StartAt(world, 38, new(14, 30), [.. Grans, 436, 910], egress: 38);
        Expect(town, "explore-roft", "roft-services-exit");
        Assert.Null(StartAt(world, 76, new(8, 48), [.. Grans, 436, 910], egress: 38).QueryFieldGuidance());
    }
}
