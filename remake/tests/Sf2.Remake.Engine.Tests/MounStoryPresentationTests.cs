using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class MounStoryPresentationTests
{
    // Finite program facts from the pinned Map31 picture callback, with synthetic visuals below.
    private const string PictureSearchPrograms = """
        [
          {"id":"cs-5d732","source":"disasm/data/maps/entries/map31/mapsetups/scripts.asm:cs_5D732",
           "entitiesRunning":true,"instructions":[
             {"op":"open-service-portrait","portrait":52,"flags":128},
             {"op":"wait-ticks","ticks":180},{"op":"close-portrait"},
             {"op":"close-text"},{"op":"end-map-script"}]},
          {"id":"map31-descfunc0","source":"disasm/data/maps/entries/map31/mapsetups/s4_descriptions.asm:Map31_DescFunc0",
           "entitiesRunning":false,"instructions":[
             {"op":"branch-flag","flag":832,"whenSet":false,"target":{"program":"return-5d5bc","instruction":0}},
             {"op":"call","target":{"program":"cs-5d732","instruction":0},"activateEntities":true},
             {"op":"jump","target":{"program":"return-5d5bc","instruction":0}}]},
          {"id":"return-5d5bc","source":"disasm/data/maps/entries/map31/mapsetups/s4_descriptions.asm:return_5D5BC",
           "entitiesRunning":false,"instructions":[{"op":"end"}]},
          {"id":"search-map31-descfunc0","source":"disasm/data/maps/entries/map31/mapsetups/s4_descriptions.asm:Map31_DescFunc0",
           "entitiesRunning":false,"instructions":[
             {"op":"call","target":{"program":"map31-descfunc0","instruction":0}},
             {"op":"close-portrait"},{"op":"close-text"},{"op":"end"}]}
        ]
        """;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PictureSearchUsesPainterFlagAndReturnsThroughTheDescriptionCaller(bool painted)
    {
        var session = ExplorationTextWaitTests.StartFieldText("A{W1}", interaction: true, startEvent: false,
            configure: document =>
            {
                var world = document["world"]!;
                foreach (var program in JsonNode.Parse(PictureSearchPrograms)!.AsArray())
                    world["programs"]!.AsArray().Add(program!.DeepClone());
                foreach (int id in new[] { 403, 404, 405, 408, 409, 410, 412, 423, 427 })
                    world["texts"]!.AsArray().Add(new JsonObject { ["id"] = id, ["text"] = "A{W1}" });
                AddPicture(world);
                document["start"]!["position"] = JsonNode.Parse("""{"x":29,"y":6}""");
                document["start"]!["facing"] = 1;
                document["start"]!["flags"] = painted ? new JsonArray(832) : new JsonArray();
                world["maps"]![0]!["search"] = JsonNode.Parse("""
                    {"chests":[],"otherItems":[],"closedChest":55297,"openChest":55298,
                     "descriptions":[{"position":{"x":29,"y":5},"menuOnly":false,
                       "program":{"program":"search-map31-descfunc0","instruction":0}}]}
                    """);
            });
        var party = session.Current.Exploration!.Party;
        // The description has no menu-only condition. Both ordinary callers remain usable.
        foreach (bool menu in new[] { true, false })
        {
            var result = Accept(session, new Search(menu));
            Assert.Contains(result.Observations, row => row.Kind == "field-search");
            if (painted)
            {
                Assert.IsType<AreaDescriptionContext>(session.Current.Story.EventCaller);
                Assert.Equal(2, session.Current.Story.Callers.Count);
                AdvanceUntil(session, () => session.Current.Story.Wait is TickWait);
                var portrait = Assert.IsType<OpenPortraitWindow>(session.Current.Story.PortraitWindow);
                Assert.Equal(52, portrait.Portrait);
                Assert.Equal(128, portrait.Flags);
                Assert.True(portrait.Work!.Registered);
                var wait = Assert.IsType<TickWait>(session.Current.Story.Wait);
                Assert.Equal(180, wait.Remaining);
                Accept(session, new AdvanceSimulation(wait.Token, 179));
                Assert.Equal(1, Assert.IsType<TickWait>(session.Current.Story.Wait).Remaining);
                Accept(session, new AdvanceSimulation(wait.Token));
                Assert.True(Assert.IsType<PortraitMovementWait>(session.Current.Story.Wait).Closing);
            }
            else
            {
                Assert.DoesNotContain(result.Observations, row => row.Kind == "portrait-window-moving");
                Assert.IsType<ClosedPortraitWindow>(session.Current.Story.PortraitWindow);
            }
            AdvanceUntil(session, () => session.Current.CanWaitAtInput);
            Assert.IsType<ClosedPortraitWindow>(session.Current.Story.PortraitWindow);
            Assert.IsType<ClosedTextWindow>(session.Current.Story.TextWindow);
            Assert.Null(session.Current.Story.EventCaller);
            Assert.Empty(session.Current.Story.Callers);
            Assert.Equal(painted ? new[] { 832 } : [], session.Current.Story.Flags);
            Assert.Equal(party.Actors, session.Current.Exploration!.Party.Actors);
        }
        Accept(session, new Move(ExplorationDirection.South));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(128)]
    [InlineData(192)]
    public void ExplicitPortraitKeepsItsKeyAndFlagsThroughWaitAndReturnsFieldControl(byte flags)
    {
        var session = Picture(flags);
        Assert.IsType<PortraitMovementWait>(session.Current.Story.Wait);
        var opening = Assert.IsType<OpenPortraitWindow>(session.Current.Story.PortraitWindow);
        Assert.Equal(52, opening.Portrait);
        Assert.Equal(flags, opening.Flags);
        Assert.False(opening.Work!.Registered);
        AdvanceUntil(session, () => session.Current.Story.Wait is TickWait);
        var wait = Assert.IsType<TickWait>(session.Current.Story.Wait);
        Assert.Equal(180, wait.Remaining);
        Assert.True(Assert.IsType<OpenPortraitWindow>(session.Current.Story.PortraitWindow).Work!.Registered);
        Accept(session, new AdvanceSimulation(wait.Token, 179));
        Assert.Equal(1, Assert.IsType<TickWait>(session.Current.Story.Wait).Remaining);
        var held = Assert.IsType<OpenPortraitWindow>(session.Current.Story.PortraitWindow);
        Assert.Equal(52, held.Portrait);
        Assert.Equal(flags, held.Flags);
        Accept(session, new AdvanceSimulation(wait.Token));
        Assert.True(Assert.IsType<PortraitMovementWait>(session.Current.Story.Wait).Closing);
        Assert.False(Assert.IsType<OpenPortraitWindow>(session.Current.Story.PortraitWindow).Work!.Registered);
        AdvanceUntil(session, () => session.Current.CanWaitAtInput);
        Assert.IsType<ClosedPortraitWindow>(session.Current.Story.PortraitWindow);
        Assert.Empty(session.Current.Story.Callers);
        Assert.Null(session.Current.Story.EventCaller);
        Accept(session, new Move(ExplorationDirection.South));
    }

    [Fact]
    public void ExplicitOpenPreservesAnExistingRegisteredPortraitUntilClose()
    {
        var session = Picture(128, existingPortrait: true);
        AdvanceUntil(session, () => session.Current.Story.Wait is TickWait);
        var portrait = Assert.IsType<OpenPortraitWindow>(session.Current.Story.PortraitWindow);
        Assert.Equal(7, portrait.Portrait);
        Assert.Equal(0, portrait.Flags);
        Assert.True(portrait.Work!.Registered);
        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token, 180));
        AdvanceUntil(session, () => session.Current.CanWaitAtInput);
        Assert.IsType<ClosedPortraitWindow>(session.Current.Story.PortraitWindow);
    }

    private static GameSession Picture(byte flags, bool existingPortrait = false) =>
        ExplorationTextWaitTests.StartFieldText("A{W1}", interaction: true, configure: document =>
        {
            var world = document["world"]!;
            AddPicture(world);
            // The ordinary caller either has no portrait or opens key 7. It never selects 52.
            if (existingPortrait) world["presentation"]!["sprites"]![0]!["portrait"] = 7;
            world["programs"]![0]!["instructions"] = JsonNode.Parse($$"""
                [{"op":"open-service-portrait","portrait":52,"flags":{{flags}}},
                 {"op":"wait-ticks","ticks":180}, {"op":"close-portrait"}, {"op":"end"}]
                """);
        });

    private static void AddPicture(JsonNode world)
    {
        var portraits = world["presentation"]!["portraits"]!.AsArray();
        var picture = portraits[0]!.DeepClone();
        picture["portrait"] = 52;
        portraits.Add(picture);
    }

    private static void AdvanceUntil(GameSession session, Func<bool> ready)
    {
        for (int i = 0; !ready() && i < 40; i++)
            Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        Assert.True(ready());
    }
}
