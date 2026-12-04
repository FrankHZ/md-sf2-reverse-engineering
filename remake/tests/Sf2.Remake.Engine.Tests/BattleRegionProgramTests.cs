using System.Text.Json;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class BattleRegionProgramTests
{
    internal static SessionStarted Start(IEnumerable<StoryInstruction>? instructions = null, bool inside = true, int[]? flags = null)
    {
        var input = Admitted("hidden-spawns");
        var old = input.Definition.Encounters[input.Start.Encounter];
        var init = old.Initialization!;
        var battle = new BattleDefinition(old.Encounter, old.Map, old.Width, old.Height, old.Terrain,
            old.Deployments, old.Spells.Values, old.Rewards, new(init.Regions, BattleRegionProgram.Authored,
                sourceCombatants: init.SourceCombatants, enemyCount: init.EnemyCount,
                regionPrograms: [new(0, 386, "region"), new(0, 386, "never")]), outcome: old.Outcome);
        var story = new BattleStoryDefinition([
            new("region", instructions ?? [new CallProgram(new("child", 0)), new WriteFlag(400, true), new EndProgram()]),
            new("child", [new ShowText(TextDisplayMode.Single, null, TextId: 1), new ReturnProgram()]),
            new("never", [new WriteFlag(401, true), new EndProgram()])], new Dictionary<int, string> { [1] = "A new ally is listening." });
        var definition = new ScenarioDefinition("round-program", [battle], battleStory: story);
        var start = new BattleStartInput(battle.Encounter, input.Start.Actors.Select(a =>
            a.Actor == HiddenSpawnTests.Leader && inside ? a with { PositionOverride = new(2, 3) } : a),
            input.Start.MainSeed, input.Start.ThinkingSeed, input.Start.Gold, storyFlags: flags);
        return Assert.IsType<SessionStarted>(GameSession.Start(definition, start));
    }

    internal static SessionResult Submit(GameSession session, SessionCommand command) => session.Submit(
        new(session.Current.SessionId, session.Current.Revision, session.Current.Selection?.Actor, command));

    [Fact]
    public void SharedStoryCallWaitAndMatchingResumePreserveBattleAndWrapperPrefix()
    {
        var started = Start(); var session = started.Session; var pending = session.Current;
        Assert.Null(started.Result.Failure); Assert.Equal(SessionMode.Battle, pending.Mode);
        Assert.Equal(0, pending.Battle.Round); Assert.Contains(386, pending.Story.Flags);
        Assert.Equal(new ProgramLocation("child", 0), pending.Story.Cursor);
        Assert.Single(pending.Story.Callers); var wait = Assert.IsType<DialogueWait>(pending.Story.Wait);
        Assert.Equal("stale-or-wrong-wait", Submit(session, new Acknowledge(new(wait.Token.Value + 1))).Failure!.Code);
        Assert.Same(pending, session.Current);
        var done = Submit(session, new Acknowledge(wait.Token)); Assert.Null(done.Failure);
        Assert.Contains(386, done.Snapshot.Story.Flags); Assert.Contains(400, done.Snapshot.Story.Flags);
        Assert.DoesNotContain(401, done.Snapshot.Story.Flags); Assert.Empty(done.Snapshot.Story.Callers);
        Assert.Null(done.Snapshot.Story.Cursor);
        var after = session.Current;
        Assert.NotNull(Submit(session, new Acknowledge(wait.Token)).Failure); Assert.Same(after, session.Current);
        Assert.Equal(pending.Battle.MainSeed, after.Battle.MainSeed); // spawning waits still precede generation
    }

    [Fact]
    public void OrderedLayoutWritesSurviveWaitsAndTwoOrdinaryRegionScans()
    {
        var input = Admitted("hidden-spawns");
        var old = input.Definition.Encounters[input.Start.Encounter];
        var init = old.Initialization!;
        var mapId = new MapId("map-packed");
        var battle = new BattleDefinition(old.Encounter, old.Map, old.Width, old.Height, old.Terrain,
            old.Deployments, old.Spells.Values, old.Rewards, new(init.Regions, BattleRegionProgram.Authored,
                sourceCombatants: init.SourceCombatants, enemyCount: init.EnemyCount,
                regionPrograms: [new(0, 387, "first"), new(0, 388, "second")]), outcome: old.Outcome,
            sourceMapRegion: new(mapId, new(16, 19)));
        var words = new ushort[4096];
        words[19 * 64 + 16] = 0xA012;
        words[60 * 64] = 0xFC13;
        words[60 * 64 + 1] = 0x8014;
        var map = new ExplorationMapDefinition(mapId, new(words), new([new(0, 0, 63, 63)]), [], [],
            layoutEvents: new([], [new(387, new(0, 60, 16, 19, 1, 1)), new(388, new(1, 60, 16, 19, 1, 1))], new([])),
            overlays: [new(0, 60)]);
        using var source = JsonDocument.Parse("""
            {"battleStory":{"texts":[],"programs":[{"id":"first","instructions":[
              {"op":"camera-speed","speed":48},{"op":"camera-target","position":{"x":2,"y":3}},
              {"op":"present","kind":"CameraWait","resource":null,"entity":null,"position":null},
              {"op":"copy-layout","copy":{"source":{"x":0,"y":60},"destination":{"x":0,"y":0},"width":1,"height":1}},
              {"op":"wait-ticks","ticks":1},
              {"op":"copy-layout","copy":{"source":{"x":0,"y":0},"destination":{"x":1,"y":0},"width":1,"height":1}},
              {"op":"end"}]},{"id":"second","instructions":[{"op":"set-flag","flag":702,"value":true},{"op":"end"}]}]}}
            """);
        var story = BattleStoryReader.Read(source.RootElement, [battle])!;
        var definition = new ScenarioDefinition("cropped-region", [battle], exploration: new([map], story.Programs.Values));
        GameSession Begin(params int[] flags) => Assert.IsType<SessionStarted>(GameSession.Start(definition,
            new BattleStartInput(battle.Encounter, input.Start.Actors.Select(a => a.Actor == HiddenSpawnTests.Leader
                ? a with { PositionOverride = new(2, 3) } : a), input.Start.MainSeed, input.Start.ThinkingSeed,
                input.Start.Gold, storyFlags: flags))).Session;
        var session = Begin();
        var camera = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        var before = session.Current.Battle;
        Assert.Contains(387, session.Current.Story.Flags);
        Assert.DoesNotContain(388, session.Current.Story.Flags);
        Assert.Equal((ushort)48, session.Current.BattleRound!.CameraSpeed);
        Assert.Equal((ushort)0xA012, before.Layout![0, 0]);
        Assert.Equal((ushort)0xFC13, before.Layout[0, 60]);
        var first = Accept(session, new CompletePresentation(camera.Token, camera.Cue.Kind));
        var wait = Assert.IsType<TickWait>(first.Snapshot.Story.Wait);
        var prefix = first.Snapshot.Battle;
        Assert.Equal((ushort)0xFC13, prefix.Layout![0, 0]);
        Assert.Equal((ushort)0, prefix.Layout[1, 0]);
        Assert.Equal(before.Actors, prefix.Actors);
        Assert.Equal(before.Queue, prefix.Queue);
        Assert.Same(before.Definition.Terrain, prefix.Definition.Terrain);
        Assert.NotNull(Send(session, new AdvanceSimulation(camera.Token)).Failure);
        Assert.Same(first.Snapshot, session.Current);
        var done = Accept(session, new AdvanceSimulation(wait.Token));
        Assert.Equal((ushort)0xFC13, done.Snapshot.Battle.Layout![1, 0]);
        Assert.DoesNotContain(388, session.Current.Story.Flags);
        HiddenSpawnSessionTests.Settle(session, done);
        for (int i = 0; i < 8 && !session.Current.Story.Flags.Contains(388); i++)
            HiddenSpawnSessionTests.Settle(session, EngineTestContent.Stay(session));
        Assert.Contains(702, session.Current.Story.Flags);
        Assert.Equal(done.Snapshot.Battle.Layout, session.Current.Battle.Layout);
        Assert.Contains(702, Begin(387).Current.Story.Flags);
        Assert.Equal((ushort)0x8014, Begin(387, 388).Current.Battle.Layout![0, 0]);
    }

    [Fact]
    public void MaplessRoundRefusesTheCopyAtItsPcAfterCommittingEarlierInstructions()
    {
        var started = Start([new WriteFlag(402, true), new CopyMapLayout(new(0, 0, 1, 1, 1, 1)), new EndProgram()]);
        Assert.Equal("battle-layout-unavailable", started.Result.Failure!.Code);
        Assert.Equal(new ProgramLocation("region", 1), started.Session.Current.Story.Cursor);
        Assert.Contains(402, started.Session.Current.Story.Flags);
        Assert.Null(started.Session.Current.Battle.Layout);
    }

    [Fact]
    public void ReachedExplorationOnlyOperationFailsWithEarlierWritesAndExactPc()
    {
        var started = Start([new WriteFlag(402, true), new ResetPartyBattleStats(), new EndProgram()]);
        Assert.Equal("battle-program-instruction", started.Result.Failure!.Code);
        Assert.Equal(new ProgramLocation("region", 1), started.Session.Current.Story.Cursor);
        Assert.Contains(386, started.Session.Current.Story.Flags); Assert.Contains(402, started.Session.Current.Story.Flags);
        Assert.Equal(0, started.Session.Current.Battle.Round);
        var before = started.Session.Current;
        var retry = Submit(started.Session, new AdvanceSimulation());
        Assert.Equal("session-stopped", retry.Failure!.Code);
        Assert.Equal(before.Revision, retry.Snapshot.Revision); Assert.Equal(before.Battle.MainSeed, retry.Snapshot.Battle.MainSeed);
    }

    [Theory]
    [InlineData(false, false)] [InlineData(true, true)]
    public void NoRegionOrHeldSharedFlagSkipsBothRows(bool inside, bool played)
    {
        var started = Start(inside: inside, flags: played ? [386] : []);
        Assert.Null(started.Result.Failure); Assert.Null(started.Session.Current.Story.Cursor);
        Assert.DoesNotContain(400, started.Session.Current.Story.Flags);
        Assert.DoesNotContain(401, started.Session.Current.Story.Flags);
    }
}
