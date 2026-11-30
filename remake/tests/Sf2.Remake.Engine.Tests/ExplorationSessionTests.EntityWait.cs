using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed partial class ExplorationSessionTests
{
    [Fact]
    public void DirectZoneReturnWaitsForItsPlayerInitSpriteToBeConsumed()
    {
        var (original, before) = ControlWorld();
        var field = before.Exploration!;
        var words = new ushort[WorkingMapLayout.WordCount];
        words[4 * 64 + 5] = 0x1400;
        var layout = new WorkingMapLayout(words);
        var map = new ExplorationMapDefinition(field.Map, layout, field.Definition.Traversal, [],
            [new(ExplorationEventKind.SourceZone, 5, 4, null, new("zone", 0), RequiredMarker: 0x1400,
                SourceInit: new([new RefreshEntitySprite("zone-init"), new IdleEntityAction()]))],
            population: field.Population);
        var definition = new ScenarioDefinition("zone-sprite", original.Encounters.Values, exploration: new([map],
            [new("zone", [new EndProgram()])]));
        var world = new ExplorationState(map, layout, field.Player, field.AllEntities, field.Party);
        before = new(before.SessionId, before.Revision, before.ObservationSequence, new ActiveExploration(world),
            before.Story, before.StopReason);

        var moving = Step(definition, before, new Move(ExplorationDirection.East)).Snapshot;
        var arrival = Step(definition, moving, new AdvanceSimulation(moving.Story.Wait!.Token)).Snapshot;
        var wait = Assert.IsType<ZoneArrivalWait>(arrival.Story.Wait);
        var pending = Step(definition, arrival, new AdvanceSimulation(wait.Token, 60)).Snapshot;
        var player = pending.Exploration!.PlayerEntity;
        Assert.Equal(new MapPosition(5, 4), player.Position);
        Assert.False(player.Motion.IsMoving);
        Assert.True(player.WaitingForSprite);
        Assert.NotEqual(player.SpriteRequest, player.SpriteReady);
        Assert.Equal(wait, pending.Story.Wait);
        Assert.False(pending.CanWaitAtInput);
        Assert.IsType<RefreshEntitySprite>(player.Actions!.Actions[player.ActionCursor]);

        var stale = ExplorationDispatcher.Submit(definition, pending, new EntitySpriteReady(player.Slot, player.SpriteRequest - 1));
        Assert.Equal("stale-or-wrong-sprite", stale.Failure?.Code);
        Assert.Same(pending, stale.Snapshot);
        var mounted = Step(definition, pending, new EntitySpriteReady(player.Slot, player.SpriteRequest)).Snapshot;
        Assert.Equal(wait, mounted.Story.Wait);
        Assert.True(mounted.Exploration!.PlayerEntity.WaitingForSprite);
        Assert.Equal(player.SpriteRequest, mounted.Exploration.PlayerEntity.SpriteReady);
        var duplicate = ExplorationDispatcher.Submit(definition, mounted, new EntitySpriteReady(player.Slot, player.SpriteRequest));
        Assert.Equal("stale-or-wrong-sprite", duplicate.Failure?.Code);
        Assert.Same(mounted, duplicate.Snapshot);

        var returned = Step(definition, mounted, new AdvanceSimulation(wait.Token)).Snapshot;
        Assert.True(returned.CanWaitAtInput);
        Assert.False(returned.Exploration!.PlayerEntity.WaitingForSprite);
        Assert.Null(returned.Exploration.PlayerEntity.Actions);
        Assert.Equal(player.SpriteRequest, returned.Exploration.PlayerEntity.SpriteRequest);
        var next = Step(definition, returned, new Move(ExplorationDirection.East)).Snapshot;
        var walked = Step(definition, next, new AdvanceSimulation(next.Story.Wait!.Token, 60)).Snapshot;
        Assert.True(walked.CanWaitAtInput);
        Assert.Equal(new MapPosition(6, 4), walked.Exploration!.PlayerEntity.Position);
    }

    [Theory]
    [InlineData(1200, 0, 0)]
    [InlineData(600, 0, 88)]
    [InlineData(600, 5, 83)]
    [InlineData(255, 0, 0)]
    [InlineData(256, 0, 0)]
    [InlineData(40, 5, 35)]
    [InlineData(255, 254, 1)]
    [InlineData(256, 255, 1)]
    [InlineData(128, 128, 0)]
    [InlineData(127, 128, 255)]
    public void SourceEntityWaitUsesTheSignedTimerAndContinuesInTheClearingService(
        int operand, int initialTimer, int expectedIncrements)
    {
        var session = StartProgram($$"""
            [{"op":"motion","entity":"ferryman","wait":false,"actions":[
                {"op":"wait-timer","operand":{{operand}}},{"op":"refresh-sprite","source":"waiting"}]},
             {"op":"end"}]
            """);
        var world = session.Current.Exploration!;
        var npc = world.Entities[new("ferryman")];
        world = world.WithEntity(npc with { Motion = npc.Motion with { WaitTimer = (byte)initialTimer } });
        for (int elapsed = 1; elapsed <= expectedIncrements; elapsed++)
        {
            var tick = EntityActionRunner.Tick(world);
            Assert.Null(tick.Failure);
            world = tick.World;
            var pending = world.Entities[npc.Entity];
            Assert.Equal(0, pending.ActionCursor);
            Assert.Equal(unchecked((byte)(initialTimer + elapsed)), pending.Motion.WaitTimer);
        }
        var cleared = EntityActionRunner.Tick(world);
        Assert.Null(cleared.Failure);
        var next = cleared.World.Entities[npc.Entity];
        Assert.Equal(0, next.Motion.WaitTimer);
        Assert.Equal(1, next.ActionCursor);
        Assert.True(next.WaitingForSprite);
    }

    [Theory]
    [InlineData("""{"op":"wait-timer","operand":1200}""", true)]
    [InlineData("""{"op":"wait","ticks":176}""", false)]
    public void AsynchronousEntityWaitAllowsTheCallerToProceedBeforeTheActorMoves(string action, bool moves)
    {
        var session = StartProgram($$"""
            [{"op":"motion","entity":"ferryman","installation":"SlotTimer","wait":false,
              "actions":[{{action}},{"op":"move","x":1,"y":0}]},
             {"op":"set-flag","flag":14,"value":true},{"op":"end"}]
            """);
        var installed = session.Current.Exploration!.Entities[new("ferryman")];
        Assert.Contains(14, session.Current.Story.Flags);
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Equal(installed.Slot, installed.Motion.WaitTimer);
        Assert.False(installed.Motion.IsMoving);
        Accept(session, new WaitAtInput());
        var after = session.Current.Exploration!.Entities[installed.Entity];
        Assert.Equal(moves ? 2 : 0, after.ActionCursor);
        Assert.Equal(moves ? 0 : installed.Slot + 1, after.Motion.WaitTimer);
        Assert.Equal(installed.Motion.X + (moves ? 384 : 0), after.Motion.XDestination);
    }
}
