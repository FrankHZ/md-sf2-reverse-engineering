using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class BattleReturnFadeTests
{
    private static readonly PresentCue Fade = new(PresentationCueKind.FadeIn, "black");

    private static (ScenarioDefinition Definition, SessionResult Result) Return(
        StoryInstruction[] setup, StoryInstruction[] tail, bool black = false)
    {
        var session = EngineTestContent.Start("harbor-arrival");
        var field = session.Current.Exploration!;
        var map = field.Definition;
        var destination = new ExplorationMapDefinition(map.Map, map.Layout, map.Traversal, map.Entities, [],
            onLoad: new("setup", 0), basePalette: new(546, 1092));
        var definition = new ScenarioDefinition("return", session.Definition.Encounters.Values,
            exploration: new([destination], [
                new("setup", [.. setup, new EndProgram()]),
                new("home", [new ReturnBattleMap(), .. tail, new EndProgram()])]));
        var visible = new PalettePair(1092, 546);
        var story = new StoryState(cursor: new("home", 0), continuation: ProgramContinuation.OutcomeMapLoaded,
            enteringBattle: new(field.Party.Encounter, null, null, null, null, null),
            outcomeReturn: new(map.Map, field.PlayerEntity.Position, 1),
            display: black ? new(3, visible, new(0, 0), FullFadeVisibility.Black)
                : new(3, visible, visible, FullFadeVisibility.BaseRestored));
        var result = ProgramRunner.Run(definition, session.Current.WithStory(story), []);
        Assert.Null(result.Failure);
        return (definition, result);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SetupRestoringThePairNeedsNoRevealOrClockAdvance(bool zeroWait)
    {
        var (_, result) = Return([new CopyCurrentToBasePalette()],
            zeroWait ? [new WaitProgramTicks(0), Fade] : [Fade]);
        Assert.True(result.Snapshot.CanWaitAtInput);
        Assert.Equal(0, result.Snapshot.Story.SimulationTick);
        Assert.DoesNotContain(result.Observations, e => e.Kind == "full-fade-started");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OnlyTheRequiredReturnOrExplicitSetupFadeRuns(bool setupReveals)
    {
        var (definition, result) = Return(setupReveals ? [new CopyCurrentToBasePalette(), Fade] : [],
            [new WaitProgramTicks(0), Fade], black: !setupReveals);
        var fade = Assert.IsType<FullFadeWait>(result.Snapshot.Story.Wait);
        Assert.Equal(setupReveals ? "setup" : "home", result.Snapshot.Story.Cursor?.Program);
        Assert.Equal(PresentationCueKind.FadeIn, fade.Kind);
        var timed = ExplorationDispatcher.Submit(definition, result.Snapshot, new AdvanceSimulation(fade.Token, 25));
        Assert.Null(timed.Failure);
        Assert.Equal(SessionStopReason.PresentationWait, timed.Snapshot.StopReason);
        Assert.Equal(25, timed.Snapshot.Story.SimulationTick);
        var done = ExplorationDispatcher.Submit(definition, timed.Snapshot, new CompletePresentation(fade.Token, fade.Kind));
        Assert.Null(done.Failure);
        Assert.True(done.Snapshot.CanWaitAtInput);
        Assert.Equal(setupReveals ? new PalettePair(1092, 546) : new PalettePair(546, 1092),
            done.Snapshot.Story.Display!.Current);
    }

    [Fact]
    public void ExplicitFadeAndSecondPlainFadeStillRunOnAnEqualPair()
    {
        var (_, explicitFade) = Return([new CopyCurrentToBasePalette()], [Fade with { FullBlack = new() }]);
        Assert.IsType<FullFadeWait>(explicitFade.Snapshot.Story.Wait);
        var (_, second) = Return([new CopyCurrentToBasePalette()], [Fade, Fade]);
        Assert.IsType<FullFadeWait>(second.Snapshot.Story.Wait);
        Assert.Single(second.Observations, e => e.Detail == nameof(PresentCue));
    }

    [Fact]
    public void BypassingTheReturnStillRunsAnOrdinaryFade()
    {
        var session = EngineTestContent.Start("harbor-arrival");
        const string name = "source-outcome-return";
        var definition = new ScenarioDefinition("explicit", session.Definition.Encounters.Values,
            exploration: new([session.Current.Exploration!.Definition], [
                new(name, [new JumpProgram(new(name, 2)), new ReturnBattleMap(), Fade, new EndProgram()])]));
        var pair = new PalettePair(546, 1092);
        var story = new StoryState(cursor: new(name, 0), continuation: ProgramContinuation.OutcomeMapLoaded,
            display: new(3, pair, pair, FullFadeVisibility.BaseRestored));
        var result = ProgramRunner.Run(definition, session.Current.WithStory(story), []);
        Assert.Null(result.Failure);
        Assert.IsType<FullFadeWait>(result.Snapshot.Story.Wait);
    }

    [Fact]
    public void ARealWaitStillDelaysTheFollowingScriptFade()
    {
        var (definition, result) = Return([new CopyCurrentToBasePalette()], [new WaitProgramTicks(2), Fade]);
        var wait = Assert.IsType<TickWait>(result.Snapshot.Story.Wait);
        var next = ExplorationDispatcher.Submit(definition, result.Snapshot, new AdvanceSimulation(wait.Token, 2));
        Assert.Null(next.Failure);
        Assert.Equal(2, next.Snapshot.Story.SimulationTick);
        Assert.IsType<FullFadeWait>(next.Snapshot.Story.Wait);
    }
}
