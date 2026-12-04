using System.Text.Json.Nodes;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class PortraitPoseTests
{
    [Fact]
    public void ClosedPoseSurvivesTextAndRepeatedOpenUntilANewWindowStartsAnimating()
    {
        var session = Dialogue("""
            [{"op":"open-service-portrait","portrait":7,"flags":128},{"op":"wait-ticks","ticks":2},
             {"op":"show-text","text":101,"mode":"single","speaker":"ferryman","explicitWindows":true},
             {"op":"hold-closed-portrait-pose"},{"op":"open-portrait","entity":"ferryman","flags":0},
             {"op":"text-cursor","text":100},{"op":"show-text","mode":"single","speaker":"ferryman","explicitWindows":true},
             {"op":"wait-ticks","ticks":140},{"op":"close-portrait"},
             {"op":"open-service-portrait","portrait":7,"flags":0},{"op":"wait-ticks","ticks":22},{"op":"end"}]
            """);
        AdvanceTo<TickWait>(session);
        var caller = Assert.IsType<EntityEventContext>(session.Current.Story.EventCaller);
        var initial = Window(session).Work!;
        Assert.True(initial.AutomaticAnimation);
        Tick(session, 2);
        for (int step = 0; step < 30 && session.Current.Story.Wait is FieldTextWait { LogicalDone: false }; step++)
            Tick(session);
        var spoken = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        Assert.True(spoken.LogicalDone);
        var speaking = Window(session).Work!;
        Assert.True(speaking.MouthOpen);
        Accept(session, new CompleteTextReveal(spoken.Token));
        var pending = Assert.IsType<PortraitPoseWait>(session.Current.Story.Wait);
        var paused = Window(session).Work!;
        Assert.Equal(speaking with { AutomaticAnimation = false }, paused);
        Assert.False(paused.EyesClosed);
        var before = session.Current;
        var stale = Send(session, new AdvanceSimulation(new WaitToken(pending.Token.Value - 1)));
        Assert.Equal("stale-or-wrong-wait", stale.Failure?.Code);
        Assert.Same(before, session.Current);

        var resumed = Tick(session, 8);
        Assert.Equal(before.Story.SimulationTick + 1, session.Current.Story.SimulationTick);
        Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        Assert.Same(caller, session.Current.Story.EventCaller);
        void StillHeld(SessionResult step)
        {
            var portrait = Window(session);
            Assert.Equal(7, portrait.Portrait);
            Assert.Equal(128, portrait.Flags);
            var work = portrait.Work!;
            Assert.True(work.Registered && work.EyesClosed);
            Assert.False(work.AutomaticAnimation);
            Assert.False(work.MouthOpen);
            Assert.Equal((paused.Blink, paused.Mouth), (work.Blink, work.Mouth));
            Assert.DoesNotContain(step.Observations, row => row.Kind.StartsWith("rng-portrait-"));
        }
        StillHeld(resumed);
        for (int step = 0; step < 100 && !session.Current.CanWaitForText; step++)
            StillHeld(ReadOrTick(session));
        Assert.True(session.Current.CanWaitForText);
        StillHeld(Accept(session, new WaitForText(session.Current.Story.Wait!.Token)));
        StillHeld(Accept(session, new Acknowledge(session.Current.Story.Wait!.Token)));
        for (int step = 0; step < 20 && session.Current.Story.Wait is FieldTextWait; step++)
            StillHeld(ReadOrTick(session));
        Assert.Equal(140, Assert.IsType<TickWait>(session.Current.Story.Wait).Remaining);
        StillHeld(Tick(session, 139));
        Tick(session);
        Assert.True(Assert.IsType<PortraitMovementWait>(session.Current.Story.Wait).Closing);
        Assert.False(Window(session).Work!.Registered);

        AdvanceTo<TickWait>(session);
        var reopened = Window(session);
        Assert.Equal(0, reopened.Flags);
        Assert.True(reopened.Work!.Registered && reopened.Work.AutomaticAnimation);
        Assert.False(reopened.Work.EyesClosed || reopened.Work.MouthOpen);
        Assert.Equal((initial.Blink, initial.Mouth), (reopened.Work.Blink, reopened.Work.Mouth));
        Tick(session, 17);
        Assert.True(Window(session).Work!.EyesClosed);
        Assert.Contains(Tick(session, 3).Observations, row => row.Kind == "rng-portrait-blink");
        Assert.False(Window(session).Work!.EyesClosed);
        for (int step = 0; step < 40 && !session.Current.CanWaitAtInput; step++) Tick(session);
        Assert.IsType<ClosedPortraitWindow>(session.Current.Story.PortraitWindow);
        Assert.Null(session.Current.Story.EventCaller);
        Assert.True(session.Current.CanWaitAtInput);
        Accept(session, new Move(ExplorationDirection.South));
    }

    [Fact]
    public void DialogueSkipServicesThePoseBeforeReturningToFieldInput()
    {
        var session = Dialogue("""
            [{"op":"open-service-portrait","portrait":7,"flags":128},
             {"op":"text-cursor","text":100},{"op":"show-text","mode":"single","speaker":"ferryman","explicitWindows":true},
             {"op":"hold-closed-portrait-pose"},{"op":"end"}]
            """);
        AdvanceTo<FieldTextWait>(session);
        Accept(session, new SkipDialogueSegment(session.Current.Story.Wait!.Token));
        List<string> kinds = [];
        for (int batch = 0; batch < 20 && session.Current.Story.SegmentSkip is not null; batch++)
            kinds.AddRange(Accept(session, new AdvanceDialogueSegmentSkip()).Observations.Select(row => row.Kind));
        Assert.Equal(new[] { "portrait-pose-service", "portrait-pose-held" },
            kinds.Where(kind => kind.StartsWith("portrait-pose-")));
        Assert.True(session.Current.CanWaitAtInput);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PoseRequiresAnOpenServicedPortrait(bool bound)
    {
        var session = Dialogue("""[{"op":"wait-ticks","ticks":3},{"op":"hold-closed-portrait-pose"},{"op":"end"}]""", bound);
        AdvanceTo<TickWait>(session);
        var result = Send(session, new AdvanceSimulation(session.Current.Story.Wait!.Token, 3));
        Assert.Equal("field-portrait-context", result.Failure?.Code);
        if (bound) Assert.IsType<ClosedPortraitWindow>(session.Current.Story.PortraitWindow);
        else Assert.IsType<UnknownPortraitWindow>(session.Current.Story.PortraitWindow);
    }

    private static GameSession Dialogue(string instructions, bool bound = true) =>
        ExplorationTextWaitTests.StartFieldText("Sleeping.{W1}", second: "A", interaction: true, configure: document =>
        {
            document["world"]!["programs"]![0]!["instructions"] = JsonNode.Parse(instructions);
            if (!bound) document["start"]!.AsObject().Remove("textSettings");
        });

    private static OpenPortraitWindow Window(GameSession session) =>
        Assert.IsType<OpenPortraitWindow>(session.Current.Story.PortraitWindow);

    private static SessionResult Tick(GameSession session, int count = 1) =>
        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token, count));

    private static SessionResult ReadOrTick(GameSession session) =>
        session.Current.Story.Wait is FieldTextWait { LogicalDone: true, Revealed: false } text
            ? Accept(session, new CompleteTextReveal(text.Token)) : Tick(session);

    private static void AdvanceTo<T>(GameSession session) where T : ProgramWait
    {
        for (int step = 0; step < 30 && session.Current.Story.Wait is not T; step++) Tick(session);
        Assert.IsType<T>(session.Current.Story.Wait);
    }
}
