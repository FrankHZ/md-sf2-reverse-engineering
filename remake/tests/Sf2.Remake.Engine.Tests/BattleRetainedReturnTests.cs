using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Content.Persistence;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class BattleRetainedReturnTests
{
    [Theory]
    [InlineData(true, "map-3", 34, 64)]
    [InlineData(true, "map-57", 35, 64)]
    [InlineData(false, "map-3", 34, 60)]
    [InlineData(true, "map-3", 34, 60)]
    public void QueuedOutcomeReturnPreservesOnlyTheExplicitCurrentVisit(bool preserve, string mapId, int x, int width)
    {
        var (basis, start) = OpeningFixture.Create(true);
        var map = new MapId(mapId);
        StoryInstruction queued = preserve ? new QueueCurrentMapWarp(new(x, 14), 0)
            : new QueueMapWarp(map, new(x, 14), 0);
        var world = basis.Exploration!;
        var definition = new ScenarioDefinition(basis.Package, basis.Encounters.Values,
            exploration: new(world.Maps.Values,
                [new("return", [queued, new ReturnBattleMap(), new EndProgram()])],
                provenance: world.Provenance, partyFlags: world.PartyFlags, visuals: world.Visuals)) { SaveRecipeRevision = basis.SaveRecipeRevision };
        var session = Assert.IsType<SessionStarted>(GameSession.Start(definition,
            OpeningFixture.At(start, map, new(32, 13), 0), RuleCompositions.Sf2())).Session;
        var before = FieldVisitSnapshotTests.Settle(session, session.Current);
        var originalField = before.Exploration!;
        var field = new ExplorationState(originalField.Definition.WithBattleSceneArea(new(0, 0), width, 64),
            originalField.Layout, originalField.Player, originalField.AllEntities, originalField.Party,
            originalField.SpriteSize, originalField.Aliases, population: originalField.Population,
            currentEntities: originalField.CurrentEntities, populationSource: originalField.PopulationSource);
        var words = Enumerable.Range(0, 4096).Select(field.Layout.GetWord).ToArray();
        words[8 * 64 + 8] = 17;
        field = field.WithLayout(field.Layout.WithWords(words));
        var story = before.Story.Copy(new("return", 0), continuation: ProgramContinuation.OutcomeMapLoaded,
            outcomeReturn: new(new("map-32"), new(2, 2), 1));
        var staged = new SessionSnapshot(before.SessionId, before.Revision, before.ObservationSequence,
            new ActiveExploration(field), story, SessionStopReason.SimulationWait);
        Assert.Throws<Sf2.Remake.Domain.Battles.BattleRuleException>(() => FieldVisitSnapshot.Capture(staged));
        var returned = ProgramRunner.Run(definition, staged, [], session.Rules);
        Assert.Null(returned.Failure);
        var settled = FieldVisitSnapshotTests.Settle(session, returned.Snapshot);
        Assert.Equal(map, settled.Exploration!.Map);
        Assert.Equal(new MapPosition(x, 14), settled.Exploration.PlayerEntity.Position);
        Assert.Equal(preserve ? 17 : 0, settled.Exploration.Layout[8, 8]);
        Assert.Null(settled.Story.ScriptWarp);
        Assert.Single(returned.Observations, row => row.Kind == "map-transferred");
        Assert.DoesNotContain(returned.Observations, row => row.Kind == "battle-selected");
        if (preserve)
        {
            Assert.Equal(field.Aliases, settled.Exploration.Aliases);
            Assert.Equal(field.PopulationSource, settled.Exploration.PopulationSource);
        }
        if (preserve && width != 64)
        {
            Assert.True(settled.Exploration.Definition.HasBattleSceneArea);
            var denied = SettledFieldSnapshot.Capture(definition, settled, session.Rules, settled.SessionId, settled.Revision);
            Assert.Equal("field-visit-mode", denied.Error);
            return;
        }
        Assert.False(settled.Exploration.Definition.HasBattleSceneArea);
        var captured = SettledFieldSnapshot.Capture(definition, settled, session.Rules, settled.SessionId, settled.Revision);
        Assert.Null(captured.Error);
        var bytes = OpeningSaveJson.WriteRecord(new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, new(captured.Data!)));
        var record = Assert.IsType<FieldSnapshotRecord>(OpeningSaveJson.ReadRecord(bytes, 1));
        var cold = Assert.IsType<SessionStarted>(GameSession.RestoreField(definition, record.Data, session.Rules)).Session;
        var restored = cold.Current;
        Assert.True(captured.Data!.Visit.SameValues(record.Data.Snapshot.Visit));
        var recaptured = cold.CaptureFieldSnapshot(restored.SessionId, restored.Revision);
        Assert.Null(recaptured.Error);
        Assert.True(captured.Data.Visit.SameValues(recaptured.Data!.Snapshot.Visit));
        Assert.Equal(settled.Exploration.Layout[8, 8], restored.Exploration!.Layout[8, 8]);
        Assert.Equal(settled.Exploration.Aliases, restored.Exploration.Aliases);
        var moved = FieldVisitSnapshotTests.Perform(session, restored, new Move(ExplorationDirection.East));
        Assert.Equal(new MapPosition(x + 1, 14), moved.Exploration!.PlayerEntity.Position);
        Assert.Null(moved.Story.ScriptWarp);
    }
}
