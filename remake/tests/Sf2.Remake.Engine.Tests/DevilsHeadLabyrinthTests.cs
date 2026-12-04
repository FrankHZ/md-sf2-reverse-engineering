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

public sealed class DevilsHeadLabyrinthTests
{
    private const string Bundle = "SF2_PRIVATE_DEVILS_HEAD_LABYRINTH";
    private static readonly MapId Maze = new("map-28"), Head = new("map-41");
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

    private static GameSession At(MapId map, int x, int y, byte facing, int[] flags, BattleStartInput? party = null)
    {
        var world = Candidate.Value;
        var palette = world.Definition.Exploration!.Maps[map].BasePalette!;
        var start = new ExplorationStartInput(map, new("entity-0"), new(x, y), facing, 32,
            [0, 7, 32, 39, 80, .. flags], party ?? world.Start.Party,
            display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-38"));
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

    [PrivateInputFact(Bundle)]
    public void TheOpenedHeadAdmitsTheSwordAndFollowersAndRestoresWalkingOutside()
    {
        // Carry the actual item from the shrine service into a local, already-open head.
        var shrine = At(new("map-42"), 39, 3, 1, []);
        Accept(shrine, new Search());
        Complete(shrine, until: s => s.Story.Wait is MandatoryItemWait);
        var receipt = Assert.IsType<MandatoryItemWait>(shrine.Current.Story.Wait);
        Assert.Equal(67, receipt.Item);
        Assert.True(receipt.Received);
        Accept(shrine, new Acknowledge(receipt.Token));
        Complete(shrine);
        var party = shrine.Current.Exploration!.Party;
        var session = At(Head, 6, 8, 1, [28, 60, 67, 71, 538, 902, 930], party);
        var before = session.Current;
        Step(session, North, Maze, 16, 30, 1);
        Assert.Equal(new[] { "entity-0", "entity-7", "entity-28" },
            session.Current.Exploration!.AllEntities.Select(e => e.Entity.Value));
        Assert.All(session.Current.Exploration.AllEntities.Skip(1), e => Assert.NotNull(e.Follower));
        Step(session, West, Maze, 15, 30, 2);
        Step(session, South, Head, 6, 8, 3);
        Step(session, South, Head, 6, 9, 3);
        Assert.Equal(before.Story.Flags, session.Current.Story.Flags);
        Assert.Equal(before.Story.PartyLists!.Joined, session.Current.Story.PartyLists!.Joined);
        Assert.Equal(before.Story.PartyLists.Active, session.Current.Story.PartyLists.Active);
        Assert.Single(session.QueryFieldActions(receipt.Member!.Value).Items, i => i.Word == 67);
    }

    [PrivateInputFact(Bundle)]
    public void MarkedStepsWaitForArrivalThenJumpAndFallInBothDirections()
    {
        Fall(27, 23, East, 1);
        Fall(24, 11, West, -1);
    }

    private static void Fall(int x, int y, ExplorationDirection direction, int dx)
    {
        var s = At(Maze, x, y, 3, [930]);
        var flags = s.Current.Story.Flags;
        int markerX = x + dx;
        Assert.Equal(0x1400, s.Current.Exploration!.Layout[markerX, y] & 0x3C00);
        Accept(s, new Move(direction));
        Complete(s, until: st => st.Story.Wait is PhysicalEntityWait);
        var wait = Assert.IsType<PhysicalEntityWait>(s.Current.Story.Wait);
        Assert.Equal((0, EntityWaitCompletion.MotionStopped), (wait.Slot, wait.Completion));
        var moving = s.Current.Exploration!.PlayerEntity.Motion;
        Assert.True(moving.IsMoving);
        Assert.Equal(markerX * 384, moving.XDestination);
        Assert.Equal(dx == 1 ? 0 : 2, moving.Facing);
        Complete(s, until: st => st.Story.Wait is EntityWait { Completion: EntityWaitCompletion.ScriptIdle });
        Assert.Equal(new MapPosition(markerX, y), s.Current.Exploration!.PlayerEntity.Position);
        Assert.False(s.Current.Exploration.PlayerEntity.Motion.IsMoving);
        Assert.Equal(dx == 1 ? "cs-5f3a2" : "cs-5f3c4", s.Current.Story.Cursor!.Value.Program);

        var initWait = s.Current.Story.Wait!.Token;
        Complete(s, until: st => st.Story.Wait?.Token != initWait);
        if (dx < 0)
        {
            Assert.Equal(2, Assert.IsType<TickWait>(s.Current.Story.Wait).Remaining);
            Complete(s, until: st => st.Story.Wait is EntityWait);
        }
        Assert.Equal(EntityWaitCompletion.ScriptIdle, Assert.IsType<EntityWait>(s.Current.Story.Wait).Completion);
        Complete(s, until: st => st.Exploration!.PlayerEntity.Motion.Y < y * 384);
        Complete(s, until: st => st.Story.Wait is TickWait { Remaining: 2 });
        Complete(s, until: st => st.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.Sound });
        var sound = Assert.IsType<PresentationWait>(s.Current.Story.Wait);
        Assert.Equal("SFX_FALLING", sound.Cue.Resource);
        var field = s.Current.Exploration!;
        var visuals = s.Definition.Exploration!.Visuals!;
        var area = ExplorationViewContext.Resolve(field, s.Current.Story.LogicalView).Area;
        var music = s.Current.Story.Music?.Cue ?? ExplorationAudio.SelectCue(visuals.Audio, visuals.Maps[Maze].Music[area].Field, null);
        Assert.Equal("MUSIC_BATTLE_THEME_1", music);
        var falling = visuals.Audio[ExplorationAudio.SelectCue(visuals.Audio, 88, visuals.Audio[music].TimerB)];
        Assert.Equal((88, 0xBD), (falling.Command, falling.TimerB));
        Assert.True(falling.SampleFrames > 0);
        int fromX = field.PlayerEntity.Motion.X, fromY = field.PlayerEntity.Motion.Y;
        Accept(s, new CompletePresentation(sound.Token, sound.Cue.Kind));
        Complete(s, until: st => st.Story.Wait is TickWait { Remaining: 2 });
        var landed = s.Current.Exploration!.PlayerEntity;
        Assert.Equal((fromX + dx * 384, fromY + 384), ((int)landed.Motion.X, (int)landed.Motion.Y));
        Assert.False(landed.Motion.IsMoving);
        Complete(s);
        Step(s, direction, Maze, landed.Position.X + dx, landed.Position.Y, dx == 1 ? (byte)0 : (byte)2);
        Assert.Equal(flags, s.Current.Story.Flags);
    }

    [PrivateInputFact(Bundle)]
    public void BothDoorTilesOpenTheSameWarpAndOnlyF100RebuildsTheSeparateLayoutCopy()
    {
        foreach (var (x, held) in new[] { (15, false), (16, true) })
        {
            var s = At(Maze, x, 16, 1, held ? [100] : []);
            var field = s.Current.Exploration!;
            var layout = field.Definition.Layout;
            Assert.Contains(Enumerable.Range(0, 6), y => Enumerable.Range(0, 4).Any(i =>
                layout[33 + i, 8 + y] != layout[10 + i, 16 + y]));
            for (int y = 0; y < 6; y++)
                for (int i = 0; i < 4; i++)
                    Assert.Equal(held ? layout[33 + i, 8 + y] : layout[10 + i, 16 + y], field.Layout[10 + i, 16 + y]);
            Assert.Equal(0x400, field.Layout[x, 15] & 0x3C00);
            var result = Accept(s, new Move(North));
            Assert.Contains(result.Observations, o => o.Kind == "door-opened");
            var frontier = Assert.IsType<FieldSearchWait>(s.Current.Story.Wait);
            Assert.Equal(FieldSearchKind.Unavailable, frontier.Result.Kind);
            var opened = s.Current.Exploration!;
            for (int y = 0; y < 2; y++)
                for (int i = 0; i < 2; i++)
                    Assert.Equal(layout[34 + i, y], opened.Layout[15 + i, 14 + y]);
            Assert.Equal(0x1000, opened.Layout[x, 15] & 0x3C00);
            Assert.Equal(held, s.Current.Story.Flags.Contains(100));
            Assert.Equal("map-28-warp-0", Assert.Single(opened.Definition.Events, e =>
                e.Kind == ExplorationEventKind.Warp && e.Y == 15).Program!.Value.Program);
            Assert.Equal(Maze, opened.Map);
            Accept(s, new Acknowledge(frontier.Token));
            Step(s, South, Maze, x, 17, 3);
            var reload = At(Maze, x, 16, 1, s.Current.Story.Flags.ToArray());
            Assert.Equal(layout[x, 15], reload.Current.Exploration!.Layout[x, 15]);
        }
    }

    [Fact]
    public void ArrivalReadsLivePhysicalFacingWhileItsScriptIsStillBusy()
    {
        var battle = Admitted();
        var leader = new EntityRef("leader");
        var alias = new EntityRef("entity-0");
        var map = new ExplorationMapDefinition(new("room"), new(new ushort[4096]), new([new(0, 0, 8, 8)]),
            [new(alias, new(3, 2), 0, 32)],
            [new(ExplorationEventKind.Interact, null, null, alias, new("arrive", 0), EntityFlags: 0)]);
        var program = new StoryProgram("arrive", [
            new SetEntityDestination(leader, new(2, 3), false),
            new StartEntityMotion(leader, new([new WaitEntityDestination(), new FaceEntity(6),
                new WaitEntityTicks(90), new IdleEntityAction()]), false),
            new ActivateEntityUpdates(), new WaitForPhysicalMotion(0),
            new BranchPhysicalFacing(0, 0, false, new("arrive", 6)), new EndProgram(),
            new WriteFlag(101, true), new WaitProgramTicks(1), new EndProgram(),
        ], entitiesRunning: false);
        var definition = new ScenarioDefinition("physical-arrival", battle.Definition.Encounters.Values,
            exploration: new([map], [program]));
        var session = Assert.IsType<SessionStarted>(GameSession.Start(definition,
            new ExplorationStartInput(map.Map, leader, new(2, 2), 0, 32, [], battle.Start))).Session;
        Accept(session, new Interact(alias));
        var wait = Assert.IsType<PhysicalEntityWait>(session.Current.Story.Wait);
        Assert.Equal(0, wait.Slot);
        Assert.True(session.Current.Exploration!.PlayerEntity.Motion.IsMoving);
        Assert.Equal(0, session.Current.Story.EntityEvent!.InteractionFacing);
        Assert.Equal(1, session.Current.Exploration.Entities[alias].Slot);
        Complete(session, until: st => st.Story.Wait is TickWait);
        var arrived = session.Current.Exploration!;
        Assert.False(arrived.PlayerEntity.Motion.IsMoving);
        Assert.False(arrived.PlayerEntity.IsScriptIdle);
        Assert.Equal(6, arrived.PlayerEntity.Motion.Facing);
        Assert.Equal(0, arrived.Entities[alias].Motion.Facing);
        Assert.Contains(101, session.Current.Story.Flags);
    }
}
