using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Domain.Battles;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class SceneMusicContextTests
{
    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, -3)]
    [InlineData(true, 1)]
    [InlineData(true, 7)]
    public void SceneViewOwnsFiniteHistoryAndCompletionWithRetainedActors(bool offArea, int scroll)
    {
        var session = Scene(offArea, scroll);
        var loaded = Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        Assert.Equal(1, ExplorationViewContext.Resolve(loaded.Snapshot.Exploration!, loaded.Snapshot.Story.LogicalView).Area);
        Assert.Equal(offArea, loaded.Snapshot.Exploration!.Definition.Traversal
            .SelectActiveArea(loaded.Snapshot.Exploration.PlayerEntity.Position) is null);
        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        var music = session.Current.Story.Music!;
        Assert.Equal(1, music.Area);
        Assert.Equal("finite", music.Cue);
        Assert.Equal(new[] { "area-b" }, music.Previous);
        Assert.Equal(scroll, session.Current.Story.LogicalView!.Area.AutoscrollAX);
        var sound = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Accept(session, new CompletePresentation(sound.Token, sound.Cue.Kind));
        Assert.IsType<MusicWait>(session.Current.Story.Wait);
        var before = session.Current;
        Assert.Equal("stale-or-wrong-music", Send(session, new CompleteMusic(music.Generation - 1, music.Cue)).Failure!.Code);
        Assert.Same(before, session.Current);
        Accept(session, new AdvanceSimulation(before.Story.Wait!.Token, 6));
        Assert.True(Assert.IsType<MusicWait>(session.Current.Story.Wait).LogicalDone);
        Assert.False(session.Current.Story.Music!.ActualDone);
        Accept(session, new CompleteMusic(music.Generation, music.Cue));
        Assert.Equal("area-b", session.Current.Story.Music!.Cue);
        Assert.Empty(session.Current.Story.Music.Previous);
        Assert.Equal(1, session.Current.Story.Music.Area);
        var previous = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Accept(session, new CompletePresentation(previous.Token, previous.Cue.Kind));
        Assert.IsType<TickWait>(session.Current.Story.Wait);
        Assert.NotNull(Send(session, new CompleteMusic(music.Generation, music.Cue)).Failure);
    }

    [Fact]
    public void MidWaitConfirmStillNeedsTheLastServiceGroupAndRestoresMusicOnce()
    {
        var session = Start("scene-music-context");
        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        var sound = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Accept(session, new CompletePresentation(sound.Token, sound.Cue.Kind));
        var wait = Assert.IsType<MusicWait>(session.Current.Story.Wait);
        long start = session.Current.Story.SimulationTick;
        Accept(session, new AdvanceSimulation(wait.Token));
        var mid = session.Current;
        Assert.True(CompleteJoinMusicWait.CanConfirm(mid, session.Definition.Exploration!));
        var confirm = new CompleteJoinMusicWait(wait.Token);
        Assert.Equal("join-music-confirm-unavailable", Send(session, confirm).Failure?.Code);
        Assert.Same(mid, session.Current);

        Accept(session, new AdvanceSimulation(wait.Token, 8));
        var result = Accept(session, confirm);
        Assert.Equal(start + 3, result.Snapshot.Story.SimulationTick);
        Assert.Single(result.Observations, row => row.Kind == "music-delivery-skipped");
        Assert.Equal("area-b", result.Snapshot.Story.Music!.Cue);
        Assert.Empty(result.Snapshot.Story.Music.Previous);
        var previous = Assert.IsType<PresentationWait>(result.Snapshot.Story.Wait);
        Assert.Equal(PresentationCueKind.PreviousMusic, previous.Cue.Kind);
        Assert.NotEqual(wait.Token, previous.Token);
        Assert.NotNull(Send(session, confirm).Failure);
        Assert.Same(result.Snapshot, session.Current);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SceneLoadCarriesScriptedFiniteCueAndPreviousHistory(bool finishedBeforeLoad)
    {
        var session = Start("scene-music-context", document =>
        {
            var instructions = document["world"]!["programs"]![0]!["instructions"]!.AsArray();
            var request = instructions[4]!.DeepClone();
            instructions.RemoveAt(4);
            instructions.Insert(1, request);
        });

        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        var sound = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        var requested = session.Current.Story.Music!;
        Assert.Equal(("finite", "quay", 0), (requested.Cue, requested.Map.Value, requested.Area));
        Assert.Equal(new[] { "area-a" }, requested.Previous);
        if (finishedBeforeLoad)
            Accept(session, new CompleteMusic(requested.Generation, requested.Cue));

        var loaded = Accept(session, new CompletePresentation(sound.Token, sound.Cue.Kind));
        var carried = loaded.Snapshot.Story.Music!;
        Assert.Equal(requested with { Map = new("yard-map"), Area = 1, ActualDone = finishedBeforeLoad }, carried);
        Assert.DoesNotContain(loaded.Observations, row => row.Kind == "field-map-music-selected");

        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        var wait = Assert.IsType<MusicWait>(session.Current.Story.Wait);
        Assert.Equal(requested.Generation, wait.Generation);
        Accept(session, new AdvanceSimulation(wait.Token, 6));
        if (!finishedBeforeLoad)
            Accept(session, new CompleteMusic(requested.Generation, requested.Cue));
        var previous = session.Current.Story.Music!;
        Assert.Equal(("area-a", "yard-map", 1), (previous.Cue, previous.Map.Value, previous.Area));
        Assert.Empty(previous.Previous);
        Assert.NotEqual(requested.Generation, previous.Generation);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UnresolvedViewFailsBeforeMusicOrWaitPublication(bool ambiguous)
    {
        var session = Scene(false, 0);
        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        var current = session.Current;
        var view = current.Story.LogicalView!;
        if (ambiguous)
        {
            // Content rejects duplicate traversal bounds. Exercise the runtime guard with
            // immutable view data that has ambiguous identity after scroll normalization.
            var world = current.Exploration!;
            var map = world.Definition;
            var duplicate = view.Area with { AutoscrollAX = 9 };
            var definition = new ExplorationMapDefinition(map.Map, map.Layout, map.Traversal, map.Entities, map.Events,
                viewAreas: map.ViewAreas.Append(duplicate));
            var changed = new ExplorationState(definition, world.Layout, world.Player, world.AllEntities, world.Party);
            current = new(current.SessionId, current.Revision, current.ObservationSequence,
                new ActiveExploration(changed), current.Story, current.StopReason);
        }
        if (!ambiguous) view = view with { Area = view.Area with { ForegroundY = 33 } };
        var entry = current.WithStory(current.Story.Copy(new("music-scene", 4), logicalView: view));
        var result = ProgramRunner.Run(session.Definition, entry, []);
        Assert.Equal(ambiguous ? "map-music-area-ambiguous" : "map-music-area-unavailable", result.Failure!.Code);
        Assert.Equal(SessionFailureKind.UnsupportedCapability, result.Failure.Kind);
        Assert.Empty(result.Observations);
        Assert.Null(result.Snapshot.Story.Music);
        Assert.Null(result.Snapshot.Story.Wait);
        Assert.Equal(entry.Revision, result.Snapshot.Revision);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MusicWaitRejectsBothInvalidAndReplacedViews(bool replaced)
    {
        var session = Scene(false, 0);
        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        var sound = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Accept(session, new CompletePresentation(sound.Token, sound.Cue.Kind));
        var current = session.Current;
        var view = current.Story.LogicalView!;
        var area = replaced ? current.Exploration!.Definition.ViewAreas[0] : view.Area with { ForegroundY = 33 };
        var entry = current.WithStory(current.Story.Copy(current.Story.Cursor, current.Story.Wait,
            logicalView: view with { Area = area }));
        var wait = Assert.IsType<MusicWait>(entry.Story.Wait);
        foreach (var command in new SessionCommand[] { new AdvanceSimulation(wait.Token),
            new CompleteMusic(wait.Generation, entry.Story.Music!.Cue) })
        {
            var result = ExplorationDispatcher.Submit(session.Definition, entry, command);
            Assert.Equal(replaced ? "music-context-replaced" : "map-music-area-unavailable", result.Failure!.Code);
            Assert.Empty(result.Observations);
            Assert.Same(entry.Story.Music, result.Snapshot.Story.Music);
            Assert.Equal(entry.Story.SimulationTick, result.Snapshot.Story.SimulationTick);
        }
    }

    [Fact]
    public void OnlyUnboundViewUsesPlayerAreaAndMissingPlayerAreaIsTyped()
    {
        var session = Scene(false, 0);
        var world = session.Current.Exploration!;
        Assert.Equal(0, ExplorationViewContext.Resolve(world, null).Area);
        // Real unbound authored programs continue to establish map music from the player.
        var unbound = session.Current.WithStory(new StoryState([], new("music-scene", 4), textSettings: session.Current.Story.TextSettings));
        var requested = ProgramRunner.Run(session.Definition, unbound, []);
        Assert.Null(requested.Failure);
        Assert.Equal(0, requested.Snapshot.Story.Music!.Area);
        Assert.Equal(new[] { "area-a" }, requested.Snapshot.Story.Music.Previous);

        var offArea = Scene(true, 0);
        Accept(offArea, new AdvanceSimulation(offArea.Current.Story.Wait!.Token));
        var missing = offArea.Current.WithStory(new StoryState([], new("music-scene", 4), textSettings: session.Current.Story.TextSettings));
        var result = ProgramRunner.Run(offArea.Definition, missing, []);
        Assert.Equal("map-music-area-unavailable", result.Failure!.Code);
        Assert.Null(result.Snapshot.Story.Music);
        Assert.Empty(result.Observations);
    }

    [Fact]
    public void SaveObservationKeepsStableBoundaryBeforeResolvingMusic()
    {
        var session = Scene(true, 1);
        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        var before = session.Current;
        var observed = OpeningSave.ObserveMusic(session.Definition, before,
            new(before.Exploration!.Map, 1, new("area-b", [])));
        Assert.Equal("save-busy", observed.Failure!.Code);
        Assert.Same(before, observed.Snapshot);
        Assert.Null(observed.Snapshot.Story.Music);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SettledMusicObservationUsesViewButStillRejectsOffAreaPlayer(bool offArea)
    {
        var session = Scene(offArea, 0);
        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        var before = session.Current;
        var display = before.Story.Display!;
        var stable = new SessionSnapshot(before.SessionId, before.Revision, before.ObservationSequence,
            before.Active, before.Story.Copy(null, display: display with
                { Current = display.Base, Visibility = FullFadeVisibility.BaseRestored }), SessionStopReason.PlayerInput);
        Assert.True(stable.CanWaitAtInput);
        var observed = OpeningSave.ObserveMusic(session.Definition, stable,
            new(stable.Exploration!.Map, 1, new("area-b", [])));
        if (offArea)
        {
            Assert.Equal("save-player-unsettled", observed.Failure!.Code);
            Assert.Same(stable, observed.Snapshot);
        }
        else
        {
            Assert.Null(observed.Failure);
            Assert.Equal(1, observed.Snapshot.Story.Music!.Area);
            Assert.Equal("area-b", observed.Snapshot.Story.Music.Cue);
            var wrong = OpeningSave.ObserveMusic(session.Definition, stable,
                new(stable.Exploration.Map, 0, new("area-a", [])));
            Assert.Equal("save-music-observation", wrong.Failure!.Code);
            Assert.Same(stable, wrong.Snapshot);
        }
    }

    [Theory]
    [InlineData(ProgramContinuation.BeforeBattleFinished)]
    [InlineData(ProgramContinuation.VictoryProgramFinished)]
    public void BattleSceneCopiesItsRegionAndPreservesTheFieldLayoutAndAreaOrdinal(ProgramContinuation phase)
    {
        var session = Start("scene-music-context", document =>
            document["world"]!["maps"]![1]!["layout"]![8]![20] = 0xC000);
        var map = session.Definition.Exploration!.Maps[new("yard-map")];
        var battle = new BattleDefinition("encounter", map.Map, 22, 6, [], [], [],
            sourceMapRegion: new(map.Map, new(19, 7)));
        var definition = new ScenarioDefinition("scene", [battle], exploration: session.Definition.Exploration);
        var snapshot = session.Current;
        var active = snapshot.WithStory(snapshot.Story.Copy(snapshot.Story.Cursor, snapshot.Story.Wait,
            continuation: phase, enteringBattle: new("encounter", null, null, null, null, null)));
        var command = new LoadSceneMap(map.Map, new(18, 4));
        var scene = MapTransfer.LoadScene(definition, active, command);
        Assert.Equal(0xC000, scene.Layout[1, 1]);
        var view = ExplorationViewRunner.LoadScene(scene, command.Camera, snapshot.Story.LogicalView!);
        var declaredArea = map.ViewAreas[1];
        var expectedArea = phase == ProgramContinuation.VictoryProgramFinished
            ? declaredArea with { MinX = 0, MinY = 0, MaxX = 21, MaxY = 5 }
            : declaredArea;
        Assert.Equal(expectedArea, view.Area);
        Assert.Equal(1, ExplorationViewContext.Resolve(scene, view).Area);
        Assert.Equal(0, MapTransfer.LoadScene(definition, snapshot, command).Layout[1, 1]);
        Assert.Equal(16, map.ViewAreas[1].MinX);
    }

    private static GameSession Scene(bool offArea, int scroll) => Start("scene-music-context", document =>
    {
        var areas = document["world"]!["maps"]![1]!["areas"]!.AsArray();
        if (offArea) areas[0]!["minY"] = 4;
        document["world"]!["programs"]![0]!["instructions"]![2]!["value"] = scroll;
    });
}
