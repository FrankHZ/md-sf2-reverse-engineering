using System.Text.Json;
using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class NazcaShipPresentationTests
{
    private const string Declaration = """
        {"op":"scene-entities","population":{"allyCount":30,"nonAllyStart":128,"playerSprite":0,"followers":[]},
         "position":{"x":1,"y":1},"facing":0,"entities":[
          {"id":"entity-128","position":{"x":4,"y":4},"facing":0,"speed":96,"visible":true,"obstruction":false,"sprite":253},
          {"id":"entity-129","position":{"x":6,"y":4},"facing":1,"speed":96,"visible":true,"obstruction":false,"sprite":30}]}
        """;
    private const string Pause = """{"op":"wait-ticks","ticks":1}""";
    private const string Restore = """{"op":"restore-special-palette","entity":"entity-128"}""";
    private static ushort[] BaseColors => Enumerable.Repeat((ushort)0x444, 16).ToArray();
    private static ushort[] TargetColors
    {
        get { var colors = BaseColors; colors[2] = 0xEEE; colors[3] = 0x222; return colors; }
    }
    private static string Palette(bool returns, ushort[]? colors = null) => JsonSerializer.Serialize(new
        { op = "special-palette", entity = "entity-128", colors = colors ?? TargetColors, @return = returns });

    private static GameSession StartShip(string operations, bool black = false, Action<JsonNode>? configure = null) =>
        ExplorationTextWaitTests.StartFieldText("A", enabled: true, configure: document =>
        {
            document["start"]!["player"] = "entity-0";
            foreach (var map in document["world"]!["maps"]!.AsArray())
                map!["basePalette"] = JsonNode.Parse("""{"color2":1092,"color3":1092}""");
            document["start"]!["display"] = JsonSerializer.SerializeToNode(new
            {
                period = 3, @base = new { color2 = 1092, color3 = 1092 },
                current = new { color2 = black ? 0 : 1092, color3 = black ? 0 : 1092 },
                visibility = black ? "black" : "base-restored",
            });
            // Deliberately authored unequal rectangles, not the original ship layout.
            var playerVisual = document["world"]!["presentation"]!["sprites"]![0]!.DeepClone();
            playerVisual["sprite"] = 0;
            document["world"]!["presentation"]!["sprites"]!.AsArray().Add(playerVisual);
            var parts = Enumerable.Range(0, 18).Select(i => new
                { x = (i % 9) * 3 - 12, y = i / 9 * 7, width = 2, height = 3, sourceX = i % 2 * 2, sourceY = 0 });
            document["world"]!["presentation"]!["sprites"]!.AsArray().Add(JsonSerializer.SerializeToNode(new
            {
                sprite = 253, portrait = (int?)null, speech = 0,
                composite = new { width = 4, height = 3, indices = Convert.ToBase64String(new byte[] { 2, 0, 3, 3, 2, 2, 3, 0, 2, 2, 3, 3 }),
                    colors = BaseColors, parts },
            }));
            document["world"]!["programs"]![0]!["instructions"] = JsonNode.Parse($"[{Declaration},{operations}]");
            configure?.Invoke(document);
        });

    private static ExplorationEntity Ship(GameSession session) => session.Current.Exploration!.Entities[new("entity-128")];
    private static NazcaShipVisual Resource(GameSession session) => session.Definition.Exploration!.Visuals!.Sprites[253].Composite!;
    private static void Ready(GameSession session)
    {
        Assert.IsType<EntitySetSpriteWait>(session.Current.Story.Wait);
        var waiting = session.Current.Exploration!.AllEntities.Where(e => e.WaitingForSprite).ToArray();
        foreach (var entity in waiting) Accept(session, new EntitySpriteReady(entity.Slot, entity.SpriteRequest));
    }
    private static void Ticks(GameSession session, int ticks) =>
        Accept(session, new AdvanceSimulation(Assert.IsType<TickWait>(session.Current.Story.Wait).Token, ticks));

    [Fact]
    public void ActualDeclarationResetsLayerWhileLiveUnsignedChangesProjectBothGroups()
    {
        var session = StartShip($$"""
            {"op":"entity-layer","entity":"entity-128","layer":255},
            {"op":"adjust-special-layer","entity":"entity-128","delta":1},{{Pause}},
            {"op":"adjust-special-layer","entity":"entity-128","delta":-1},{{Pause}},
            {"op":"entity-layer","entity":"entity-128","layer":24},{{Pause}},
            {{Declaration}},{{Pause}},{"op":"end"}
            """);
        Assert.Equal(47, Ship(session).Slot);
        Assert.Equal(47, session.Current.Exploration!.Aliases[new("entity-128")]);
        Ready(session);
        Assert.Equal(0, Ship(session).Motion.Layer);
        Ticks(session, 1);
        Assert.Equal(255, Ship(session).Motion.Layer);
        Ticks(session, 1);
        var resource = Resource(session);
        var odd = resource.Project(Ship(session).Motion.Layer, 1);
        var even = resource.Project(24, 2);
        Assert.Equal(18, odd.Count);
        Assert.All(odd.Take(9), p => { Assert.Equal(p.Part.X, p.X); Assert.Equal(p.Part.Y - 24, p.Y); Assert.False(p.Hidden); });
        Assert.All(odd.Skip(9), p => { Assert.Equal(p.Part.X - 24, p.X); Assert.Equal(p.Part.Y, p.Y); Assert.False(p.Hidden); });
        Assert.All(even.Skip(9), p => Assert.True(p.Hidden));
        Assert.Equal(0, session.Current.Exploration!.Entities[new("entity-129")].Motion.Layer);
        Ticks(session, 1);
        Assert.Equal(0, Ship(session).Motion.Layer);
        Ready(session);
        Ticks(session, 1);
        Assert.True(session.Current.CanWaitAtInput);
    }

    [Fact]
    public void ReturningBankRepeatsUntilExplicitRestorationAndThenReturnsOrdinaryControl()
    {
        var session = StartShip($"{Palette(true)},{{\"op\":\"wait-ticks\",\"ticks\":96}},{Restore},{{\"op\":\"wait-ticks\",\"ticks\":32}},{{\"op\":\"end\"}}");
        Ready(session);
        var state = session.Current.Story.Display!.Special!;
        Assert.Equal(BaseColors, state.ColorsAt(state.StartedAt));
        Ticks(session, 32); Assert.Equal(TargetColors, state.ColorsAt(session.Current.Story.SimulationTick));
        Ticks(session, 32); Assert.Equal(BaseColors, state.ColorsAt(session.Current.Story.SimulationTick));
        Ticks(session, 32);
        var restored = session.Current.Story.Display!.Special!;
        Assert.False(restored.Return);
        Assert.Equal(TargetColors, restored.Copy);
        Ticks(session, 32);
        Assert.Null(session.Current.Story.Display!.Special);
        Assert.True(session.Current.CanWaitAtInput);
        var before = session.Current.Exploration!.PlayerEntity.Position;
        Accept(session, new Move(ExplorationDirection.East));
        while (session.Current.Story.Wait is EntityWait move) Accept(session, new AdvanceSimulation(move.Token));
        Assert.Equal(new MapPosition(before.X + 1, before.Y), session.Current.Exploration!.PlayerEntity.Position);
    }

    [Fact]
    public void ReplacementUsesLiveCurrentSlotsAndSceneMapKeepsTheBankAndActors()
    {
        var session = StartShip($$"""
            {"op":"entity-layer","entity":"entity-128","layer":24},
            {{Palette(true)}},{"op":"wait-ticks","ticks":16},{{Palette(false, BaseColors)}},
            {"op":"scene-map","map":"yard-map","camera":{"x":0,"y":0} },{{Pause}},
            {{Restore}},{"op":"wait-ticks","ticks":32},{"op":"end-scene"}
            """, black: true);
        Ready(session);
        var bank = session.Current.Story.Display!.Special!;
        var actor = Ship(session);
        var party = session.Current.Exploration!.Party;
        var resource = Resource(session);
        Assert.Equal(resource.Colors[resource.Index(0, 0)], resource.Colors[resource.Index(2, 0)]);
        var middle = bank.ColorsAt(bank.StartedAt + 16);
        Assert.NotEqual(middle[resource.Index(0, 0)], middle[resource.Index(2, 0)]);
        Ticks(session, 16);
        Assert.Equal("yard-map", session.Current.Exploration!.Map.Value);
        var retained = Ship(session);
        Assert.Equal((actor.Entity, actor.Slot, actor.Sprite, actor.Visible, actor.SpriteRequest, actor.Motion.Layer, actor.Position),
            (retained.Entity, retained.Slot, retained.Sprite, retained.Visible, retained.SpriteRequest, retained.Motion.Layer, retained.Position));
        Assert.Equal(party.Actors, session.Current.Exploration.Party.Actors);
        Assert.Equal(party.Gold, session.Current.Exploration.Party.Gold);
        Assert.Equal(middle, session.Current.Story.Display!.Special!.Copy);
        Assert.Equal(47, session.Current.Exploration.Aliases[new("entity-128")]);
        Ticks(session, 1); Ticks(session, 32);
        Assert.IsType<SceneEndWait>(session.Current.Story.Wait);
        Assert.Null(session.Current.Story.Display!.Special);
    }

    [Fact]
    public void QueuedRebuildConsumesLiveBankBeforeDestinationOnLoadAndReturnsControl()
    {
        var session = StartShip($$"""
            {{Palette(true)}},{{Pause}},
            {"op":"queue-warp","map":"arrival","position":{"x":3,"y":2},"facing":1},
            {"op":"set-flag","flag":700,"value":true},{"op":"end"}
            """, configure: document =>
        {
            var world = document["world"]!;
            var destination = world["maps"]![0]!.DeepClone();
            destination["id"] = "arrival";
            destination["events"] = new JsonArray();
            destination["onLoad"] = JsonNode.Parse("""{"program":"arrival-init","instruction":0}""");
            world["maps"]!.AsArray().Add(destination);
            var visual = world["presentation"]!["maps"]![0]!.DeepClone();
            visual["map"] = "arrival";
            world["presentation"]!["maps"]!.AsArray().Add(visual);
            world["programs"]!.AsArray().Add(JsonNode.Parse("""
                {"id":"arrival-init","instructions":[{"op":"set-flag","flag":701,"value":true},
                 {"op":"wait-ticks","ticks":1},{"op":"end"}]}
                """));
        });
        Ready(session);
        var original = session.Current.Exploration!;
        var bank = session.Current.Story.Display!.Special!;
        Assert.True(bank.Return);
        Ticks(session, 1);
        Assert.Same(original.Definition, session.Current.Exploration!.Definition);
        Assert.Same(bank, session.Current.Story.Display!.Special);
        Assert.Contains(700, session.Current.Story.Flags);
        Assert.DoesNotContain(701, session.Current.Story.Flags);
        Assert.IsType<FullFadeWait>(session.Current.Story.Wait);
        for (int i = 0; i < 200 && !session.Current.Story.Flags.Contains(701); i++)
        {
            if (session.Current.Story.Wait is FullFadeWait { LogicalDone: true } fade)
                Accept(session, new CompletePresentation(fade.Token, fade.Kind));
            else Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        }
        Assert.Contains(701, session.Current.Story.Flags);
        Assert.Equal("arrival", session.Current.Exploration!.Map.Value);
        Assert.NotSame(original, session.Current.Exploration);
        Assert.Equal(new MapPosition(3, 2), session.Current.Exploration.PlayerEntity.Position);
        Assert.Equal(1, session.Current.Exploration.PlayerEntity.Motion.Facing);
        Assert.False(session.Current.Exploration.Aliases.ContainsKey(new("entity-128")));
        Assert.Null(session.Current.Story.Display!.Special);
        Assert.Equal(new ProgramLocation("arrival-init", 1), session.Current.Story.Cursor);
        Ticks(session, 1);
        for (int i = 0; i < 200 && !session.Current.CanWaitAtInput; i++)
        {
            if (session.Current.Story.Wait is FullFadeWait { LogicalDone: true } fade)
                Accept(session, new CompletePresentation(fade.Token, fade.Kind));
            else Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        }
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Null(session.Current.Story.ScriptWarp);
        Assert.Null(session.Current.Story.Warp);
        Assert.Null(session.Current.Story.Display!.Special);
    }

    [Fact]
    public void ActiveSpecialTransitionCannotEscapeIntoFieldSaveOrInput()
    {
        var session = StartShip($"{Palette(true)},{Pause},{{\"op\":\"end\"}}");
        Ready(session);
        var result = Send(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        Assert.Equal("field-special-palette-active", result.Failure!.Code);
        Assert.False(session.QueryFieldSnapshot().Allowed);
    }

    [Theory]
    [InlineData(16, true)]
    [InlineData(24, false)]
    public void OrdinaryActorKeepsItsExistingLayerAdmission(int layer, bool allowed)
    {
        var session = StartShip($$"""{{Pause}},{"op":"entity-layer","entity":"entity-129","layer":{{layer}}},{{Pause}},{"op":"end"}""");
        Ready(session);
        var result = Send(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        if (allowed)
        {
            Assert.Null(result.Failure);
            Assert.Equal(16, session.Current.Exploration!.Entities[new("entity-129")].Motion.Layer);
        }
        else Assert.Equal("entity-layer", result.Failure!.Code);
    }

    [Fact]
    public void CompositeUsesExistingCameraMotionAndSpriteRefreshAcknowledgement()
    {
        var session = StartShip("""
            {"op":"entity-layer","entity":"entity-128","layer":24},
            {"op":"camera-entity","entity":"entity-128"},
            {"op":"entity-destination","entity":"entity-128","position":{"x":5,"y":4},"wait":true},
            {"op":"sprite","entity":"entity-128","sprite":253},
            {"op":"wait-ticks","ticks":1},{"op":"end"}
            """);
        Ready(session);
        Assert.Equal(47, session.Current.Story.LogicalView!.TargetSlot);
        long oldRequest = Ship(session).SpriteRequest;
        for (int i = 0; i < 20 && session.Current.Story.Wait is EntityWait motion; i++)
            Accept(session, new AdvanceSimulation(motion.Token));
        var refresh = Assert.IsType<EntitySpriteWait>(session.Current.Story.Wait);
        Assert.Equal(new MapPosition(5, 4), Ship(session).Position);
        Assert.Equal(24, Ship(session).Motion.Layer);
        Assert.Equal(47, refresh.Slot);
        Assert.NotEqual(oldRequest, refresh.Request);
        Assert.NotNull(Send(session, new EntitySpriteReady(refresh.Slot, oldRequest)).Failure);
        Accept(session, new EntitySpriteReady(refresh.Slot, refresh.Request));
        Ticks(session, 1);
        Assert.True(session.Current.CanWaitAtInput);
    }
}
