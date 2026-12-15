using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed partial class ExplorationSessionTests
{
    [Theory]
    [InlineData("split")]
    [InlineData("end")]
    [InlineData("return")]
    [InlineData("jump")]
    [InlineData("dispatch")]
    [InlineData("loop")]
    public void WarpPreflightIgnoresUnrelatedFlashAndResumesWalking(string shape)
    {
        var write = new WriteFlag(602, true);
        var flash = new PresentCue(PresentationCueKind.FlashWhite, "white");
        var (definition, before) = WarpWorld([], false, 123, onLoad: shape switch
        {
            "split" => [write, new EndProgram()],
            "end" => [write, new EndProgram(), flash, new EndProgram()],
            "return" => [new CallProgram(new("arrive", 2)), new EndProgram(), write, new ReturnProgram(), flash, new EndProgram()],
            "jump" => [write, new JumpProgram(new("arrive", 4)), flash, new EndProgram(), new EndProgram()],
            "dispatch" => [new JumpProgram(new("arrive", 1)), new BranchFlag(602, true, new("arrive", 4)),
                write, new EndProgram(), flash, new EndProgram()],
            "loop" => [write, new BranchFlag(602, true, new("arrive", 3)), new JumpProgram(new("arrive", 0)),
                new EndProgram(), flash, new EndProgram()],
            _ => throw new ArgumentOutOfRangeException(nameof(shape)),
        });
        if (shape == "split")
        {
            var world = definition.Exploration!;
            definition = new("warp", definition.Encounters.Values, exploration: new(world.Maps.Values,
                world.Programs.Values.Append(new StoryProgram("other", [flash, new EndProgram()]))));
        }

        var load = DrainFade(definition, ReachFade(definition, before), true);
        var reveal = Step(definition, load, new AdvanceSimulation(load.Story.Wait!.Token, 600)).Snapshot;
        var arrived = DrainFade(definition, reveal, true);
        Assert.Equal("destination", arrived.Exploration!.Map.Value);
        Assert.Equal(new MapPosition(9, 9), arrived.Exploration.PlayerEntity.Position);
        Assert.Contains(602, arrived.Story.Flags);
        Assert.Equal(SessionStopReason.PlayerInput, arrived.StopReason);
        var walk = Step(definition, arrived, new Move(ExplorationDirection.East)).Snapshot;
        var moved = Step(definition, walk, new AdvanceSimulation(walk.Story.Wait!.Token, 600)).Snapshot;
        Assert.Equal(new MapPosition(10, 9), moved.Exploration!.PlayerEntity.Position);
    }

    [Theory]
    [InlineData("jump")]
    [InlineData("callee")]
    [InlineData("caller")]
    [InlineData("revisit")]
    [InlineData("fallthrough")]
    [InlineData("choice")]
    [InlineData("removed")]
    [InlineData("battle")]
    public void WarpPreflightRejectsPotentialFlashBeforeMovement(string shape)
    {
        var write = new WriteFlag(602, true);
        var flash = new PresentCue(PresentationCueKind.FlashWhite, "white");
        var target = new ProgramLocation("arrive", 3);
        var (definition, before) = WarpWorld([], false, 123, onLoad: shape switch
        {
            "jump" => [write, new JumpProgram(target), new EndProgram(), flash, new EndProgram()],
            "callee" => [write, new CallProgram(target), new EndProgram(), flash, new ReturnProgram()],
            "caller" => [new CallProgram(target), flash, new EndProgram(), write, new ReturnProgram()],
            "revisit" => [new BranchFlag(602, true, target), write, new JumpProgram(new("arrive", 0)), flash, new EndProgram()],
            "fallthrough" => [write, new BranchFlag(602, true, target), flash, new EndProgram()],
            "choice" => [write, new ChooseYesNo(null, target), new EndProgram(), flash, new EndProgram()],
            "removed" => [write, new BranchRemovedPartyMember(true, target), new EndProgram(), flash, new EndProgram()],
            "battle" => [write, new SourceRandomBattle(1, target), new EndProgram(), flash, new EndProgram()],
            _ => throw new ArgumentOutOfRangeException(nameof(shape)),
        });

        var result = ExplorationDispatcher.Submit(definition, before, new Move(ExplorationDirection.East));
        Assert.Equal(SessionStopReason.Unsupported, result.StopReason);
        Assert.Equal("flash-pulse-binding", result.Failure!.Code);
        Assert.Same(before.Active, result.Snapshot.Active);
        Assert.Same(before.Story, result.Snapshot.Story);
        Assert.Empty(result.Observations);
    }
}
