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
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class DojoContentTests
{
    private static readonly Lazy<ExplorationReadAccepted> Candidate = new(ReadSelected);
    private static readonly Lazy<DisplayCatalog> Chinese = new(() =>
    {
        var read = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), Candidate.Value.Definition);
        Assert.Null(read.Error);
        return read.Catalog!;
    });
    private static readonly int[] CrashFlags =
        [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80, 436, 440, 442, 443, 484, 532, 533, 534, 830, 833, 836, 999];

    private static GameSession At(int map, int x, int y, byte facing, params int[] extra) =>
        StartAt(Candidate.Value, map, new(x, y), [.. CrashFlags, .. extra], facing, egress: 31);

    private static void Walk(GameSession session, ExplorationDirection direction)
    {
        Accept(session, new Move(direction));
        Complete(session);
    }

    private static void Position(GameSession session, int map, int x, int y, byte? facing = null)
    {
        var field = session.Current.Exploration!;
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Equal(new MapId($"map-{map}"), field.Map);
        Assert.Equal(new MapPosition(x, y), field.PlayerEntity.Position);
        if (facing.HasValue) Assert.Equal(facing.Value, field.PlayerEntity.Motion.Facing);
    }

    private static void Talk(GameSession session, int npc)
    {
        var entity = new EntityRef($"entity-{npc}");
        Assert.Equal(entity, session.QueryExplorationInteraction());
        Accept(session, new Interact(entity));
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void OverworldEntranceBuildsTheDojoAndSouthExitReturnsWalkingControl()
    {
        var session = At(75, 3, 27, 2);
        Walk(session, ExplorationDirection.West);
        Position(session, 45, 13, 43, 1);
        var field = session.Current.Exploration!;
        Assert.Equal(new[] { 0, 7, 31, 26, 25, 128, 129, 130, 131, 132, 133, 134, 135 }
            .Select(id => new EntityRef($"entity-{id}")), field.AllEntities.Select(e => e.Entity));
        Assert.Equal(217, field.Entities[new("entity-25")].Sprite);
        Walk(session, ExplorationDirection.South);
        Position(session, 75, 2, 27, 3);
        Walk(session, ExplorationDirection.East);
        Position(session, 75, 3, 27);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void InteriorPassageRoundTripRetainsWorkingLayoutAndPopulation()
    {
        var session = At(45, 21, 24, 0, 256);
        var field = session.Current.Exploration!;
        Walk(session, ExplorationDirection.East);
        Position(session, 45, 15, 52, 2);
        Walk(session, ExplorationDirection.West);
        Position(session, 45, 14, 52);
        Walk(session, ExplorationDirection.East);
        Position(session, 45, 22, 23, 2);
        Assert.Contains(256, session.Current.Story.Flags);
        Assert.Same(field.Layout, session.Current.Exploration!.Layout);
        Assert.Equal(field.AllEntities.Select(e => (e.Entity, e.Slot)),
            session.Current.Exploration.AllEntities.Select(e => (e.Entity, e.Slot)));
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void PriestRecordsTheNewRefugeAndItsPublishedSaveContinuesAtTheDojo()
    {
        var session = At(45, 12, 25, 1);
        Talk(session, 131);
        foreach (int id in new[] { 2081, 2082 })
        {
            NazcaPostCrashContentTests.ReadLine(session, Chinese.Value, id);
            Assert.Equal(new EntityRef("entity-131"), session.Current.Story.EntityEvent!.Entity);
        }
        Complete(session, until: s => s.Story.Wait is ChurchWait);
        Assert.Equal(new MapId("map-31"), session.Current.Story.EgressMap);
        Assert.DoesNotContain(399, session.Current.Story.Flags);
        Accept(session, new LeaveChurch(Assert.IsType<ChurchWait>(session.Current.Story.Wait).Token, Save: true));
        Complete(session);
        for (int tick = 0; tick < 64 && !session.QueryFieldSnapshot(church: true).Allowed; tick++)
        {
            foreach (var actor in session.Current.Exploration!.AllEntities.Where(e => e.WaitingForSprite && e.SpriteReady != e.SpriteRequest))
                Accept(session, new EntitySpriteReady(actor.Slot, actor.SpriteRequest));
            Accept(session, new AdvanceSimulation(Ticks: 1));
        }
        byte[]? bytes = null;
        var published = session.RecordChurchSnapshot(session.Current.SessionId, session.Current.Revision, data =>
        {
            bytes = OpeningSaveJson.WriteRecord(new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, data));
            return true;
        });
        Assert.Null(published.Error);
        Assert.NotNull(bytes);
        Assert.Contains(399, session.Current.Story.Flags);
        Assert.Equal(new MapId("map-45"), session.Current.Story.EgressMap);
        var record = Assert.IsType<FieldSnapshotRecord>(OpeningSaveJson.ReadRecord(bytes, 1));
        var cold = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(session.Definition, record, session.Rules)).Session;
        Position(cold, 45, 12, 25, 1);
        Assert.Equal(session.Current.Story.EgressMap, cold.Current.Story.EgressMap);
        Assert.Contains(399, cold.Current.Story.Flags);
        var trainers = new[] { new EntityRef("entity-132"), new EntityRef("entity-133") };
        foreach (var id in trainers)
        {
            var live = session.Current.Exploration!.Entities[id];
            var restored = cold.Current.Exploration!.Entities[id];
            Assert.Same(live.Actions, restored.Actions);
            Assert.Equal((live.ActionCursor, live.WaitingForMotion, live.Motion),
                (restored.ActionCursor, restored.WaitingForMotion, restored.Motion));
        }
        Walk(cold, ExplorationDirection.South);
        Position(cold, 45, 12, 26);
        var advanced = new HashSet<EntityRef>();
        for (int tick = 0; tick < 160 && advanced.Count < trainers.Length; tick++)
        {
            foreach (var id in trainers)
                if (cold.Current.Exploration!.Entities[id].Motion.Y != session.Current.Exploration!.Entities[id].Motion.Y)
                    advanced.Add(id);
            foreach (var actor in cold.Current.Exploration!.AllEntities.Where(e => e.WaitingForSprite && e.SpriteReady != e.SpriteRequest))
                Accept(cold, new EntitySpriteReady(actor.Slot, actor.SpriteRequest));
            Accept(cold, new AdvanceSimulation(Ticks: 1));
        }
        Assert.Equal(trainers.Length, advanced.Count);

        var west = cold.Definition.Exploration!.Maps[new("map-75")];
        var palette = west.BasePalette!;
        var start = new ExplorationStartInput(west.Map, new("entity-0"), new(3, 27), 2, 32,
            cold.Current.Story.Flags, cold.Current.Exploration!.Party,
            display: new(3, palette, palette, FullFadeVisibility.BaseRestored), textSettings: new(2, 0, 0),
            stepCounter: 0, egressMap: cold.Current.Story.EgressMap);
        var field = Assert.IsType<SessionStarted>(GameSession.Start(cold.Definition, start)).Session;
        Complete(field);
        var cast = Accept(field, new FieldCast(new("ally-0"), new("egress", 1)));
        Assert.Contains(cast.Observations, row => row.Kind == "field-egress-paid");
        Complete(field);
        Position(field, 45, 12, 25, 1);
        Walk(field, ExplorationDirection.South);
        Position(field, 45, 12, 26);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void SearchGrantsTheThreePlacedItemsAndDescribesTheWell()
    {
        foreach (var (x, y, facing, flag, item) in new[] { (25,42,0,189,123), (6,19,2,186,122), (21,26,0,187,15) })
        {
            var session = At(45, x, y, (byte)facing);
            Accept(session, new Search());
            var wait = Assert.IsType<FieldSearchWait>(session.Current.Story.Wait);
            Assert.Equal(FieldSearchKind.Item, wait.Result.Kind);
            Assert.Equal((ushort)item, wait.Result.ItemWord);
            Assert.Contains(flag, session.Current.Story.Flags);
            var recipient = session.Current.Exploration!.Party.Actors.Single(a => a.Actor == wait.Result.Recipient);
            Assert.Contains((ushort)item, recipient.SourceLoadout!.Items);
            Assert.Equal("zh-CN", Chinese.Value.ResolveName("name.item", item, wait.Result.ItemName!).EffectiveLocale);
            Accept(session, new Acknowledge(wait.Token));
            Assert.True(session.Current.CanWaitAtInput);
        }
        var well = At(45, 21, 34, 1);
        Accept(well, new Search());
        var description = Assert.IsType<FieldSearchWait>(well.Current.Story.Wait);
        Assert.Equal(FieldSearchKind.Description, description.Result.Kind);
        Assert.Equal(new[] { 428, 4170 }, description.Result.Texts);
        Accept(well, new Acknowledge(description.Token));
        Assert.True(well.Current.CanWaitAtInput);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void TrainingContinuesAroundAnOrdinaryResidentConversation()
    {
        var session = At(45, 12, 26, 3);
        Talk(session, 129);
        NazcaPostCrashContentTests.ReadLine(session, Chinese.Value, 2079);
        Assert.Equal(new EntityRef("entity-129"), session.Current.Story.EntityEvent!.Entity);
        Complete(session);
        var field = session.Current.Exploration!;
        var trainers = new[] { new EntityRef("entity-132"), new EntityRef("entity-133") };
        var moving = new HashSet<EntityRef>();
        for (int tick = 0; tick < 160 && moving.Count < trainers.Length; tick++)
        {
            foreach (var entity in field.AllEntities.Where(e => e.WaitingForSprite && e.SpriteReady != e.SpriteRequest))
                Accept(session, new EntitySpriteReady(entity.Slot, entity.SpriteRequest));
            Accept(session, new AdvanceSimulation(Ticks: 1));
            field = session.Current.Exploration!;
            foreach (var trainer in trainers.Where(id => field.Entities[id].Motion.IsMoving)) moving.Add(trainer);
        }
        Assert.Equal(trainers.Length, moving.Count);
        Assert.True(session.Current.CanWaitAtInput);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void Y17RecruitmentKeepsSheelasCarriedResourcesAndRebuildsOrdinaryFollowersOutside()
    {
        var session = At(45, 6, 18, 1);
        EntityRef sheela = new("entity-25");
        var before = session.Current.Exploration!.Party.Actors.Single(a => a.Actor == new ActorRef("ally-25"));
        Assert.Equal((byte)20, before.Progress!.ClassId);
        Assert.True(before.Hp > 0);
        Assert.NotNull(before.SourceLoadout);
        Assert.DoesNotContain(25, session.Current.Story.Flags);
        Accept(session, new Move(ExplorationDirection.North));
        int[] speakers = [25,25,31,31,25,25,31,31,25,31,25,31,25,25,31,31,25,31,7,31,31,31,
            25,31,25,31,25,31,31,25,31,25,25,25,25,31,25,31,25,31,7,25];
        var texts = new List<int>();
        var spans = new HashSet<(int Id, int Start, int End)>();
        bool movedInPose = false;
        Complete(session, until: current =>
        {
            var actor = current.Exploration!.Entities[sheela];
            movedInPose |= actor.Sprite == 217 && actor.Motion.IsMoving;
            if (current.Story.Wait is FieldTextWait wait && spans.Add((wait.Text, wait.DisplayStart, wait.DisplayEnd)))
            {
                var window = Assert.IsType<OpenTextWindow>(current.Story.TextWindow);
                if (!texts.Contains(wait.Text)) texts.Add(wait.Text);
                if (wait.Text != 446)
                {
                    Assert.InRange(wait.Text, 2083, 2124);
                    Assert.Equal(new EntityRef($"entity-{speakers[wait.Text - 2083]}"), window.Speaker);
                }
                Assert.Equal(wait.Text is 2087 or 2095 or 2097 or 2103 or 2110
                    ? TextDisplayMode.Continued : TextDisplayMode.Single, window.Mode);
                var world = session.Definition.Exploration!;
                Assert.Null(DisplayCatalog.Canonical(wait, world, reflow: true).Reason);
                var display = Chinese.Value.Resolve(wait, world, reflow: true);
                Assert.Equal("zh-CN", display.EffectiveLocale);
                Assert.Null(display.Reason);
                Assert.Empty(display.NameDiagnostics ?? []);
                if (wait.Text == 446)
                {
                    Assert.Contains(wait.DisplayNames!, name => name.Member == 25 && name.CanonicalName == "MMNK" && name.ClassId == 20);
                    Assert.Contains(wait.DisplayNames!, name => name.Member == 25 && name.ClassId is null);
                }
            }
            return current.CanWaitAtInput;
        });
        Assert.Equal(Enumerable.Range(2083, 40).Concat([446, 2123, 2124]), texts);
        Assert.True(movedInPose);
        var field = session.Current.Exploration!;
        Assert.Equal(54, field.Entities[sheela].Sprite);
        Assert.Equal(new EntityFollower(field.PlayerEntity.Slot, -24, -24), field.Entities[sheela].Follower);
        Assert.Equal(before, field.Party.Actors.Single(a => a.Actor == before.Actor));
        Assert.Contains(25, session.Current.Story.Flags);
        Assert.Contains(57, session.Current.Story.Flags);
        while (field.PlayerEntity.Position.Y < 16)
        {
            var previous = field.PlayerEntity.Position;
            Walk(session, ExplorationDirection.South);
            field = session.Current.Exploration!;
            Assert.Equal(previous.Y + 1, field.PlayerEntity.Position.Y);
        }
        for (int x = field.PlayerEntity.Position.X; x > 4; x--) Walk(session, ExplorationDirection.West);
        Position(session, 75, 2, 27, 3);
        Assert.Equal(new[] { 30, 7, 31, 26 }.Select(id => new EntityRef($"entity-{id}")),
            session.Current.Exploration!.AllEntities.Where(e => e.Follower is not null).Select(e => e.Entity));
        Walk(session, ExplorationDirection.East);
        Position(session, 75, 3, 27);
        Walk(session, ExplorationDirection.West);
        Position(session, 45, 13, 43, 1);
        Assert.Equal(0x7000, (int)session.Current.Exploration!.Entities[sheela].Motion.X);

        var joined = At(45, 6, 18, 1, 25, 57);
        var replay = new List<(int Id, int? Speaker)>();
        Accept(joined, new Move(ExplorationDirection.North));
        Complete(joined, replay);
        Assert.Empty(replay);
        Position(joined, 45, 6, 17, 1);
        Walk(joined, ExplorationDirection.South);
        Position(joined, 45, 6, 18);
    }
}
