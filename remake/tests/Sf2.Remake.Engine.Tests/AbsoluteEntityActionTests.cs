using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class AbsoluteEntityActionTests
{
    [Fact]
    public void NonWaitingDestinationShrinksDuringTravelThenWaitsBeforeHidingAndReturningControl()
    {
        var session = StartActions(ShrinkingActions);
        Tick(session);
        var started = Walker(session);
        Assert.Equal(2 * 384, started.Motion.X);
        Assert.Equal(4 * 384, started.Motion.XDestination);
        Assert.True(started.Motion.IsMoving);
        Assert.False(started.WaitingForMotion);
        Assert.Equal((ushort)22, started.RenderSize);
        Assert.True(started.WaitingForSprite);

        // Motion continues while a real sprite request is pending; ticks cannot acknowledge it.
        Tick(session);
        var pending = Walker(session);
        Assert.Equal(started.Motion.X + 32, pending.Motion.X);
        Assert.Equal(started.ActionCursor, pending.ActionCursor);
        Assert.Equal(started.SpriteRequest, pending.SpriteRequest);
        Assert.DoesNotContain(900, session.Current.Story.Flags);

        foreach (ushort size in new ushort[] { 20, 18, 16, 14, 12 })
        {
            Ready(session);
            Tick(session);
            var shrinking = Walker(session);
            Assert.Equal(size, shrinking.RenderSize);
            Assert.True(shrinking.Motion.IsMoving);
            Assert.True(shrinking.WaitingForSprite);
            Assert.Null(shrinking.Sprite);
        }
        Ready(session);
        Tick(session);
        Assert.IsType<WaitEntityDestination>(Walker(session).Actions!.Actions[Walker(session).ActionCursor]);
        Assert.DoesNotContain(900, session.Current.Story.Flags);
        Finish(session);
        var arrived = Walker(session);
        Assert.Equal(4 * 384, arrived.Motion.X);
        Assert.False(arrived.Motion.IsMoving);
        Assert.Equal(0, arrived.Sprite);
        Assert.True(arrived.IsScriptIdle);
        Assert.Contains(900, session.Current.Story.Flags);
        Assert.Null(session.Current.Story.Wait);
        var origin = session.Current.Exploration!.PlayerEntity.Position;
        Accept(session, new Move(ExplorationDirection.South));
        for (int i = 0; i < 16 && session.Current.Story.Wait is not null; i++) Tick(session);
        Assert.Equal(new MapPosition(origin.X, origin.Y + 1), session.Current.Exploration.PlayerEntity.Position);
    }

    [Fact]
    public void ObstructionRetriesTheSameDestinationBeforeExecutingItsFollowingActions()
    {
        var session = StartActions(ShrinkingActions, blocked: true);
        for (int i = 0; i < 3; i++)
        {
            Tick(session);
            var blocked = Walker(session);
            Assert.IsType<MoveEntityAbsolute>(blocked.Actions!.Actions[blocked.ActionCursor]);
            Assert.Equal(2 * 384, blocked.Motion.X);
            Assert.Equal(blocked.Motion.X, blocked.Motion.XDestination);
            Assert.False(blocked.WaitingForMotion);
            Assert.False(blocked.WaitingForSprite);
            Assert.Equal((ushort)24, blocked.RenderSize);
        }
        // The other actor releases its reserved destination through its own ordinary action.
        for (int i = 0; i < 5 && !Walker(session).Motion.IsMoving; i++) Tick(session);
        Assert.True(Walker(session).Motion.IsMoving);
        Assert.Equal(2 * 384, Walker(session).Motion.X);
        Assert.Equal((ushort)22, Walker(session).RenderSize);
        Finish(session);
        Assert.Equal(4 * 384, Walker(session).Motion.X);
        Assert.Contains(900, session.Current.Story.Flags);
    }

    [Theory]
    [InlineData("")]
    [InlineData(",\"wait\":true")]
    public void LegacyAndExplicitWaitingDestinationsDelayFollowingActionsUntilArrival(string wait)
    {
        var session = StartActions($$"""
            [{"op":"destination","position":{"x":4,"y":1}{{wait}}},
             {"op":"sprite-size","size":12},{"op":"idle"}]
            """);
        ushort initialSize = session.Current.Exploration!.SpriteSize;
        Tick(session);
        var started = Walker(session);
        Assert.True(started.WaitingForMotion);
        Assert.Equal(2 * 384, started.Motion.X);
        Assert.Equal(initialSize, session.Current.Exploration.SpriteSize);
        for (int i = 0; i < 23; i++)
        {
            Tick(session);
            Assert.True(Walker(session).Motion.IsMoving);
            Assert.Equal(initialSize, session.Current.Exploration.SpriteSize);
        }
        Tick(session);
        Assert.False(Walker(session).Motion.IsMoving);
        Assert.Equal((ushort)12, session.Current.Exploration.SpriteSize);
        Assert.Contains(900, session.Current.Story.Flags);
    }

    private static readonly string ShrinkingActions = """
        [{"op":"flags","field":"a","mask":32,"value":32},
         {"op":"flags","field":"b","mask":8,"value":8},
         {"op":"destination","position":{"x":4,"y":1},"wait":false},
         {"op":"sprite-size","size":22},{"op":"refresh-sprite","source":"authored-shrink"},
         {"op":"sprite-size","size":20},{"op":"refresh-sprite","source":"authored-shrink"},
         {"op":"sprite-size","size":18},{"op":"refresh-sprite","source":"authored-shrink"},
         {"op":"sprite-size","size":16},{"op":"refresh-sprite","source":"authored-shrink"},
         {"op":"sprite-size","size":14},{"op":"refresh-sprite","source":"authored-shrink"},
         {"op":"sprite-size","size":12},{"op":"refresh-sprite","source":"authored-shrink"},
         {"op":"wait-destination"},{"op":"sprite","sprite":0},{"op":"idle"}]
        """;

    private static GameSession StartActions(string actions, bool blocked = false) => Start("harbor-arrival", document =>
    {
        var map = document["world"]!["maps"]![0]!;
        map["entities"]![0]!["speed"] = 32;
        if (blocked)
            map["entities"]!.AsArray().Add(JsonNode.Parse("""
                {"id":"blocker","position":{"x":4,"y":1},"facing":0,"speed":32,
                 "visible":true,"obstruction":true,"actions":[{"op":"wait","ticks":3},
                  {"op":"destination","position":{"x":5,"y":1}},{"op":"idle"}]}
                """));
        document["world"]!["programs"]![0]!["instructions"] = JsonNode.Parse($$"""
            [{"op":"motion","entity":"ferryman","wait":true,"installation":"SlotTimer","actions":{{actions}}},
             {"op":"set-flag","flag":900,"value":true},{"op":"end"}]
            """);
        document["start"]!["program"] = JsonNode.Parse("""{"program":"invitation","instruction":0}""");
    });

    private static ExplorationEntity Walker(GameSession session) => session.Current.Exploration!.Entities[new("ferryman")];
    private static void Tick(GameSession session) => Accept(session, new AdvanceSimulation(session.Current.Story.Wait?.Token));
    private static void Ready(GameSession session)
    {
        var actor = Walker(session);
        Assert.True(actor.WaitingForSprite);
        Accept(session, new EntitySpriteReady(actor.Slot, actor.SpriteRequest));
    }
    private static void Finish(GameSession session)
    {
        for (int i = 0; i < 64 && !session.Current.Story.Flags.Contains(900); i++)
        {
            var actor = Walker(session);
            if (actor.WaitingForSprite && actor.SpriteReady != actor.SpriteRequest) Ready(session);
            Tick(session);
        }
        Assert.Contains(900, session.Current.Story.Flags);
    }
}
