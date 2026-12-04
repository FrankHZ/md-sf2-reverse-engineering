using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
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

public sealed class AncientTowerStairwayTests
{
    private const string Bundle = "SF2_PRIVATE_ANCIENT_TOWER_STAIRWAY";
    private static readonly MapId Tower = new("map-56"), Stairs = new("map-60");
    private static readonly EntityRef Creed = new("entity-128");
    private static readonly Lazy<ExplorationReadAccepted> Candidate = new(() =>
    {
        var root = PrivateInputFactAttribute.RequireInput(Bundle);
        string Input(string key) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{key}.json");
        var read = new OpeningNewGameReader(Path.Combine(root, "world.json"), Input("BATTLE01_DATA"),
            Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"),
            Input("ENEMY_GOLD"), 123, 456, Path.Combine(root, "main-scenes.json")).Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        var world = (ExplorationReadAccepted)read;
        Assert.Null(DisplayCatalogReader.Read(File.ReadAllBytes(Path.Combine(root, "world.zh-CN.json")), world.Definition).Error);
        return world;
    });

    private static GameSession At(MapId map, int x, int y, bool held = false)
    {
        var world = Candidate.Value;
        var palette = world.Definition.Exploration!.Maps[map].BasePalette!;
        var carried = world.Start.Party;
        var party = carried.WithResources(carried.Actors.Select(a => a.Actor.Value == "ally-7"
            ? FieldInventory.WithLoadout(a, BattleInventory.Add(a.SourceLoadout!, 67)) : a).ToArray(), 61);
        int[] flags = [0, 7, 28, 32, 39, 67, 71, 80, 257, 490, 491, 540, 541, 902, 903, 904, 910, 930];
        var start = new ExplorationStartInput(map, new("entity-0"), new(x, y), 1, 32,
            held ? [.. flags, 999] : flags, party,
            display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: Tower);
        var started = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start));
        Assert.Null(started.Result.Failure);
        Complete(started.Session);
        return started.Session;
    }

    private static void Step(GameSession s, ExplorationDirection direction, MapId map, int x, int y, byte facing)
    {
        Accept(s, new Move(direction));
        Complete(s);
        var field = s.Current.Exploration!;
        Assert.Equal((map, new MapPosition(x, y), facing), (field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
    }

    private static void Party(GameSession s)
    {
        var field = s.Current.Exploration!;
        Assert.Equal(new[] { 0, 7, 28 }, s.Current.Story.PartyLists!.Joined);
        Assert.Equal(new[] { 0, 7 }, s.Current.Story.PartyLists.Active);
        Assert.NotNull(field.Entities[new("entity-7")].Follower);
        Assert.NotNull(field.Entities[new("entity-28")].Follower);
        Assert.Single(s.QueryFieldActions(new("ally-7")).Items, item => item.Word == 67);
        Assert.Equal(61u, field.Party.Gold);
        Assert.Equal(Tower, s.Current.Story.EgressMap);
    }

    private static void CheckCopies(GameSession s, bool held)
    {
        var field = s.Current.Exploration!;
        var original = field.Definition.Layout;
        foreach (var (left, height) in new[] { (12, 4), (1, 3) })
        {
            for (int dy = 0; dy < height; dy++)
                for (int x = left; x < left + 4; x++)
                    Assert.Equal(original[x, (held ? 57 : 52) + dy], field.Layout[x, 52 + dy]);
        }
    }

    [PrivateInputFact(Bundle)]
    public void NorthStairRebuildsTheFlagSelectedInteriorAndTheReturnRestoresCreed()
    {
        foreach (bool held in new[] { false, true })
        {
            var s = At(Tower, 16, 6, held);
            var flags = s.Current.Story.Flags.Where(f => f != 257).ToArray();
            Assert.Contains(257, s.Current.Story.Flags);
            Step(s, North, Stairs, 57, 24, 1);
            Party(s);
            Assert.Equal(flags, s.Current.Story.Flags);
            Assert.Equal(new[] { "entity-0", "entity-7", "entity-28" },
                s.Current.Exploration!.AllEntities.Select(actor => actor.Entity.Value));
            CheckCopies(s, held);
            Step(s, South, Stairs, 57, 25, 3);
            Step(s, South, Tower, 15, 6, 3);
            Party(s);
            Assert.Equal(flags, s.Current.Story.Flags);
            var creed = s.Current.Exploration!.Entities[Creed];
            Assert.Equal((new MapPosition(42, 39), (byte)1, 212), (creed.Position, creed.Motion.Facing, creed.Sprite));
            Step(s, South, Tower, 15, 7, 3);
        }
    }

    [PrivateInputFact(Bundle)]
    public void CurrentStairsKeepTheVisitAcrossAnAsymmetricReturnAndTheBackgroundFloors()
    {
        var s = At(Stairs, 62, 9);
        var flags = s.Current.Story.Flags;
        Step(s, South, Stairs, 14, 2, 3);
        Step(s, North, Stairs, 61, 9, 1);
        Step(s, North, Stairs, 61, 8, 1);
        Assert.Equal(flags, s.Current.Story.Flags);
        Assert.Contains(257, s.Current.Story.Flags);
        Party(s);

        var floors = At(Stairs, 1, 8);
        Step(floors, North, Stairs, 1, 29, 1);
        Assert.Equal(0, floors.Current.Story.LogicalView!.Area.Layer);
        Step(floors, South, Stairs, 1, 8, 3);
        Step(floors, South, Stairs, 1, 9, 3);
        Assert.Contains(257, floors.Current.Story.Flags);
        Party(floors);
    }

    [PrivateInputFact(Bundle)]
    public void FlagCopyOpensTheMarkedStepAndTheExactReturnWinsOnRow26()
    {
        var clear = At(Stairs, 4, 53);
        CheckCopies(clear, false);
        Step(clear, West, Stairs, 3, 53, 2);
        Step(clear, East, Stairs, 4, 53, 0);

        var held = At(Stairs, 4, 53, true);
        var before = held.Current.Exploration!.Layout;
        CheckCopies(held, true);
        Assert.Equal(0x1000, before[3, 53] & 0x3c00);
        Step(held, West, Stairs, 39, 26, 2);
        Step(held, West, Stairs, 38, 27, 6); // Down-left on the diagonal stair.
        Step(held, East, Stairs, 3, 53, 0);
        Assert.Equal(before.Words, held.Current.Exploration!.Layout.Words);
        Assert.Contains(257, held.Current.Story.Flags);
        Assert.Contains(999, held.Current.Story.Flags);
        Party(held);
        Step(held, East, Stairs, 4, 53, 0);
    }
}
