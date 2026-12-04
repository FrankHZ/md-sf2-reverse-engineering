using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class AncientTowerExplorationTests
{
    private const string Bundle = "SF2_PRIVATE_ANCIENT_TOWER";
    private static readonly EntityRef Creed = new("entity-128");
    private static readonly MapId Roft = new("map-38");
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

    private static GameSession At(int map, int x, int y, byte facing, params int[] flags)
    {
        var world = Candidate.Value.World;
        var field = world.Definition.Exploration!.Maps[new($"map-{map}")];
        var carried = world.Start.Party;
        var party = carried.WithResources(carried.Actors.Select(a => a.Actor.Value == "ally-7"
            ? FieldInventory.WithLoadout(a, BattleInventory.Add(a.SourceLoadout!, 67)) : a).ToArray(), 61);
        var start = new ExplorationStartInput(field.Map, new("entity-0"), new(x, y), facing, 32,
            [0, 7, 28, 32, 39, 60, 67, 71, 80, 399, 490, 540, 902, 910, 930, .. flags], party,
            display: new(3, field.BasePalette!, field.BasePalette!, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: Roft);
        var launch = GameSession.Start(world.Definition, start);
        Assert.True(launch is SessionStarted, (launch as SessionStartFailed)?.Failure.ToString());
        var started = (SessionStarted)launch;
        Assert.Null(started.Result.Failure);
        Complete(started.Session);
        return started.Session;
    }

    private static void Step(GameSession s, ExplorationDirection direction, int map, int x, int y, byte facing)
    {
        Accept(s, new Move(direction));
        Complete(s);
        var field = s.Current.Exploration!;
        Assert.Equal((new MapId($"map-{map}"), new MapPosition(x, y), facing),
            (field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
    }

    [PrivateInputFact(Bundle)]
    public void TheNorthernExitKeepsThePartyAndFreshTowerEntryRebuildsTheVisit()
    {
        var s = At(54, 16, 1, 1, 903, 257);
        var before = s.Current;
        Step(s, North, 56, 16, 48, 1);
        var field = s.Current.Exploration!;
        var view = s.Current.Story.LogicalView!;
        Assert.Equal((256, 64), (view.Area.ParallaxAY, view.Area.ParallaxBY));
        Assert.Equal(15360, view.AY.Position);
        Assert.Equal(view.AY.Position / 4, view.BY.Position);
        var creed = field.Entities[Creed];
        Assert.Equal((new MapPosition(42, 39), (byte)1, 212), (creed.Position, creed.Motion.Facing, creed.Sprite));
        Assert.NotNull(field.Entities[new("entity-7")].Follower);
        Assert.NotNull(field.Entities[new("entity-28")].Follower);
        Assert.Equal(before.Story.PartyLists!.Joined, s.Current.Story.PartyLists!.Joined);
        Assert.Contains(28, s.Current.Story.PartyLists.Joined.Select(n => (int)n));
        Assert.Equal(before.Story.PartyLists.Active, s.Current.Story.PartyLists.Active);
        Assert.Single(s.QueryFieldActions(new("ally-7")).Items, i => i.Word == 67);
        Assert.Equal(61u, field.Party.Gold);
        Assert.Equal(before.Story.Flags.Where(f => f != 257), s.Current.Story.Flags);
        Assert.Equal(Roft, s.Current.Story.EgressMap);
        Step(s, West, 56, 15, 48, 2);
        Step(s, South, 54, 16, 1, 3);
        Step(s, South, 54, 16, 2, 3);
        Step(s, North, 54, 16, 1, 1);
        Step(s, North, 56, 16, 48, 1);
        Assert.Contains(903, s.Current.Story.Flags);
        Assert.DoesNotContain(257, s.Current.Story.Flags);
        Assert.Equal(creed.Position, s.Current.Exploration!.Entities[Creed].Position);
    }

    [PrivateInputFact(Bundle)]
    public void CurrentStairsKeepTheLiveCastAndVisitAcrossTheFloorBands()
    {
        // The diagonal eastward step rises from the left stair into its marked endpoint.
        var side = At(56, 40, 48, 0, 257);
        var original = side.Current.Exploration!;
        Step(side, East, 56, 41, 35, 0);
        Step(side, East, 56, 42, 35, 0);
        Step(side, West, 56, 41, 47, 2);
        Assert.Equal(original.Aliases, side.Current.Exploration!.Aliases);
        Assert.Equal(original.AllEntities.Select(e => (e.Entity, e.Slot, e.Sprite)),
            side.Current.Exploration.AllEntities.Select(e => (e.Entity, e.Slot, e.Sprite)));
        Assert.Contains(257, side.Current.Story.Flags);

        var lower = At(56, 15, 36, 1, 257);
        Step(lower, North, 56, 42, 62, 1);
        Step(lower, South, 56, 15, 36, 3);
        Assert.Contains(257, lower.Current.Story.Flags);

        var upper = At(56, 16, 24, 1, 257);
        Step(upper, North, 56, 43, 40, 1);
        Assert.DoesNotContain(903, upper.Current.Story.Flags);
        Assert.DoesNotContain(441, upper.Current.Story.Flags);
        Assert.DoesNotContain(904, upper.Current.Story.Flags);
        Step(upper, South, 56, 16, 24, 3);
        Assert.Contains(257, upper.Current.Story.Flags);
    }

    private static void Talk(GameSession s)
    {
        Assert.Equal(Creed, s.QueryExplorationInteraction());
        Accept(s, new Interact(Creed));
    }

    private static void Introduction(GameSession s)
    {
        int[] speakers = [128, 7, 128, 128, 0, 128, 128];
        for (int i = 0; i < speakers.Length; i++)
        {
            int id = 3604 + i;
            NazcaPostCrashContentTests.ReadLine(s, Candidate.Value.Catalog, id, new($"entity-{speakers[i]}"));
            Assert.DoesNotContain(903, s.Current.Story.Flags);
            Assert.DoesNotContain(441, s.Current.Story.Flags);
            Assert.DoesNotContain(904, s.Current.Story.Flags);
            if (id is 3606 or 3609)
                Assert.Equal(id == 3606 ? 7 : 0,
                    Assert.Single(Assert.IsType<FieldTextWait>(s.Current.Story.Wait).DisplayNames!).Member);
        }
    }

    private static ChurchWait Offer(GameSession s)
    {
        // Check the very next text so a repeat cannot silently replay the introduction.
        Complete(s, until: st => st.Story.Wait is FieldTextWait);
        Assert.Equal(3611, Assert.IsType<FieldTextWait>(s.Current.Story.Wait).Text);
        foreach (int id in new[] { 3611, 3612 })
        {
            NazcaPostCrashContentTests.ReadLine(s, Candidate.Value.Catalog, id);
            Assert.Equal(Creed, s.Current.Story.EntityEvent!.Entity);
            Assert.Contains(903, s.Current.Story.Flags);
        }
        Complete(s, until: st => st.Story.Wait is ChurchWait);
        return Assert.IsType<ChurchWait>(s.Current.Story.Wait);
    }

    [PrivateInputFact(Bundle)]
    public void TalkTurnsTheActorsAndOffersChurchWhileOnlyRecordChangesTheRefuge()
    {
        var s = At(56, 43, 39, 2);
        var flags = s.Current.Story.Flags;
        Talk(s);
        Introduction(s);
        var field = s.Current.Exploration!;
        Assert.Equal((byte)0, field.Entities[Creed].Motion.Facing);
        Assert.Equal((byte)2, field.PlayerEntity.Motion.Facing);
        Assert.Equal((byte)2, field.Entities[new("entity-7")].Motion.Facing);
        // Finish the final introductory window before requiring the next line.
        Complete(s, until: st => st.Story.Wait is FieldTextWait { Text: 3611 });
        var menu = Offer(s);
        Accept(s, new LeaveChurch(menu.Token));
        Complete(s);
        Assert.Equal(flags.Append(903).Order(), s.Current.Story.Flags.Order());
        Assert.Equal(Roft, s.Current.Story.EgressMap);
        Step(s, North, 56, 43, 38, 1);
        Step(s, West, 56, 42, 38, 2);
        Accept(s, new Move(South)); // Creed obstructs the step and Bowie faces him.
        Complete(s);
        Talk(s);
        menu = Offer(s);
        Accept(s, new LeaveChurch(menu.Token, Save: true));
        Complete(s);
        Assert.Equal(Roft, s.Current.Story.EgressMap);
        for (int i = 0; i < 180 && !s.QueryFieldSnapshot(church: true).Allowed; i++)
        {
            foreach (var actor in s.Current.Exploration!.AllEntities.Where(e => e.WaitingForSprite && e.SpriteReady != e.SpriteRequest))
                Accept(s, new EntitySpriteReady(actor.Slot, actor.SpriteRequest));
            Accept(s, new AdvanceSimulation(Ticks: 1));
        }
        byte[]? bytes = null;
        var record = s.RecordChurchSnapshot(s.Current.SessionId, s.Current.Revision, data =>
        {
            bytes = OpeningSaveJson.WriteRecord(new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, data));
            return true;
        });
        Assert.Null(record.Error);
        Assert.NotNull(bytes);
        var saved = Assert.IsType<FieldSnapshotRecord>(OpeningSaveJson.ReadRecord(bytes, 1));
        Assert.Equal(new FieldReturnAnchor(new("map-56"), new(42, 38), 3), saved.Data.Landing);
        Assert.Equal(new MapId("map-56"), s.Current.Story.EgressMap);
        Assert.Equal(flags.Append(903).Order(), s.Current.Story.Flags.Order());
        Step(s, East, 56, 43, 38, 0);
        Step(s, South, 56, 43, 39, 3);
        // Talk-first: crossing the zone arms the battle without a second scene or service.
        StepWithoutDialogue(s, South);
        Assert.Contains(441, s.Current.Story.Flags);
        Assert.Contains(904, s.Current.Story.Flags);
    }

    private static void StepWithoutDialogue(GameSession s, ExplorationDirection direction)
    {
        Accept(s, new Move(direction));
        Complete(s, until: st => st.CanWaitAtInput || st.Story.Wait is FieldTextWait or ChurchWait);
        Assert.True(s.Current.CanWaitAtInput);
        Assert.Equal(new MapPosition(43, 40), s.Current.Exploration!.PlayerEntity.Position);
    }

    [PrivateInputFact(Bundle)]
    public void TheMarkedZoneIntroducesCreedOnceAndAHeldLatchDoesNotRearmTheBattle()
    {
        var s = At(56, 43, 39, 3);
        Accept(s, new Move(South));
        Introduction(s);
        Complete(s, until: st => st.CanWaitAtInput || st.Story.Wait is ChurchWait);
        Assert.True(s.Current.CanWaitAtInput);
        Assert.All(new[] { 903, 441, 904 }, flag => Assert.Contains(flag, s.Current.Story.Flags));
        Assert.Equal(Roft, s.Current.Story.EgressMap);
        Step(s, North, 56, 43, 39, 1);

        var latched = At(56, 43, 39, 3, 904);
        StepWithoutDialogue(latched, South);
        Assert.DoesNotContain(903, latched.Current.Story.Flags);
        Assert.DoesNotContain(441, latched.Current.Story.Flags);
    }

    [PrivateInputFact(Bundle)]
    public void TheUpperExitAndArmedY24RequestIdentifyTheirRespectiveFrontiers()
    {
        var north = At(56, 16, 6, 1);
        Accept(north, new Move(North));
        var wait = Assert.IsType<FieldSearchWait>(north.Current.Story.Wait);
        Assert.Equal(FieldSearchKind.Unavailable, wait.Result.Kind);
        Assert.Equal("map-56-warp-1", Assert.Single(north.Current.Exploration!.Definition.Events,
            e => e.Kind == ExplorationEventKind.Warp && e.Y == 5).Program!.Value.Program);
        Accept(north, new Acknowledge(wait.Token));
        Step(north, South, 56, 16, 7, 3);

        var armed = At(56, 42, 40, 3, 441);
        var stop = Send(armed, new Move(South));
        Assert.Equal("battle-entry-unavailable", stop.Failure?.Code);
        Assert.Equal("battle-41", stop.Failure?.Field);
    }
}
