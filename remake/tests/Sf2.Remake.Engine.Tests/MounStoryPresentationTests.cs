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
            var portraits = world["presentation"]!["portraits"]!.AsArray();
            var picture = portraits[0]!.DeepClone();
            picture["portrait"] = 52;
            portraits.Add(picture);
            // The ordinary caller either has no portrait or opens key 7. It never selects 52.
            if (existingPortrait) world["presentation"]!["sprites"]![0]!["portrait"] = 7;
            world["programs"]![0]!["instructions"] = JsonNode.Parse($$"""
                [{"op":"open-service-portrait","portrait":52,"flags":{{flags}}},
                 {"op":"wait-ticks","ticks":180}, {"op":"close-portrait"}, {"op":"end"}]
                """);
        });

    private static void AdvanceUntil(GameSession session, Func<bool> ready)
    {
        for (int i = 0; !ready() && i < 40; i++)
            Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        Assert.True(ready());
    }
}
