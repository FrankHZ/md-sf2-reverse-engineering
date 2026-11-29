using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Gameplay.Sf2;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Content.Persistence;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class ExplorationInteractionTests
{
    [Theory]
    [InlineData(0, false)] [InlineData(1, true)] [InlineData(2, true)]
    public void CounterScanOffersAndCommitsTheSameFirstTarget(int counters, bool offered)
    {
        var session = Start("harbor-arrival", document =>
        {
            var map = document["world"]!["maps"]![0]!;
            map["entities"]![0]!["position"]!["x"] = counters == 0 ? 3 : 2 + counters;
            for (int x = 2; x < 2 + counters; x++) map["layout"]![1]![x] = 0xE800;
        });
        Assert.Equal(offered ? new EntityRef("ferryman") : (EntityRef?)null, session.QueryExplorationInteraction());
        Assert.Equal(offered ? null : "interaction-range-or-facing", Send(session, new Interact(new("ferryman"))).Failure?.Code);
        if (offered) Assert.IsType<DialogueWait>(session.Current.Story.Wait);
    }

    [Fact]
    public void ARegularWallEndsCounterScanAndInstalledFollowersAreExcluded()
    {
        var session = Start("harbor-arrival", document =>
        {
            var map = document["world"]!["maps"]![0]!;
            map["entities"]![0]!["position"]!["x"] = 4;
            map["layout"]![1]![2] = 0xE800;
            map["layout"]![1]![3] = 0xC000;
        });
        Assert.Null(session.QueryExplorationInteraction());
        session = Start("harbor-arrival");
        var before = session.Current;
        var world = before.Exploration!;
        var npc = world.Entities[new("ferryman")];
        world = world.WithEntity(npc with { Follower = new(world.PlayerEntity.Slot, 0, 0) });
        var followed = new SessionSnapshot(before.SessionId, before.Revision, before.ObservationSequence,
            new ActiveExploration(world), before.Story, before.StopReason);
        Assert.Null(ExplorationInteractionQuery.Query(followed, session.Definition));
        Assert.False(ExplorationInteractionQuery.InReach(followed, npc.Entity));
    }

    [Fact]
    public void QueryIsReadOnlyAndInteractionUsesTheOfferedTarget()
    {
        var session = Start("harbor-arrival");
        var before = session.Current;
        Assert.Equal(new EntityRef("ferryman"), session.QueryExplorationInteraction());
        Assert.Same(before, session.Current);
        var result = Accept(session, new Interact(session.QueryExplorationInteraction()!.Value));
        Assert.IsType<DialogueWait>(result.Snapshot.Story.Wait);
        Assert.Null(session.QueryExplorationInteraction());
        Accept(session, new Acknowledge(session.Current.Story.Wait!.Token));
        Assert.Null(session.QueryExplorationInteraction());
        Accept(session, new ChooseDialogue(session.Current.Story.Wait!.Token, false));
        Assert.Equal(new EntityRef("ferryman"), session.QueryExplorationInteraction());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FlagEligibilityMatchesCommitAndIsRecheckedAfterInteraction(bool enabled)
    {
        var session = Start("harbor-arrival", document =>
        {
            document["world"]!["maps"]![0]!["events"]![0]!["requiredFlag"] = 77;
            if (enabled) document["start"]!["flags"]!.AsArray().Add(77);
            document["world"]!["programs"]![0]!["instructions"] = JsonNode.Parse("""
                [{"op":"set-flag","flag":77,"value":false},{"op":"end"}]
                """);
        });
        var target = new EntityRef("ferryman");
        Assert.Equal(enabled ? target : (EntityRef?)null, session.QueryExplorationInteraction());
        var result = Send(session, new Interact(target));
        Assert.Equal(enabled ? null : "no-interaction", result.Failure?.Code);
        Assert.Null(session.QueryExplorationInteraction());
        Assert.Equal("no-interaction", Send(session, new Interact(target)).Failure?.Code);
    }

    [Theory]
    [InlineData("hidden", "missing-interaction-entity")]
    [InlineData("far", "interaction-range-or-facing")]
    [InlineData("behind", "interaction-range-or-facing")]
    [InlineData("no-event", "no-interaction")]
    public void QueryDoesNotAdvertiseAnUnavailableInteraction(string change, string rejection)
    {
        var session = Start("harbor-arrival", document =>
        {
            var npc = document["world"]!["maps"]![0]!["entities"]![0]!;
            if (change == "hidden") npc["visible"] = false;
            if (change == "far") npc["position"]!["x"] = 4;
            if (change == "behind") document["start"]!["facing"] = 2;
            if (change == "no-event") document["world"]!["maps"]![0]!["events"] = new JsonArray();
        });
        Assert.Null(session.QueryExplorationInteraction());
        Assert.Equal(rejection, Send(session, new Interact(new("ferryman"))).Failure?.Code);
    }

    [Fact]
    public void FacingAndMotionUseLiveStateRatherThanTheLastHint()
    {
        var session = Start("harbor-arrival");
        var target = session.QueryExplorationInteraction()!.Value;
        Accept(session, new Move(ExplorationDirection.South));
        Assert.Null(session.QueryExplorationInteraction());
        for (int tick = 0; !session.Current.CanWaitAtInput && tick < 40; tick++)
            Accept(session, new AdvanceSimulation(session.Current.Story.Wait?.Token));
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Null(session.QueryExplorationInteraction());
        Assert.Equal("interaction-range-or-facing", Send(session, new Interact(target)).Failure?.Code);
    }

    [Theory]
    [InlineData("unrelated", 103)]
    [InlineData("changed", 101)]
    [InlineData("default", 102)]
    [InlineData("empty", null)]
    [InlineData("alias", 103)]
    [InlineData("unavailable", 103)]
    public void LiveTalkTableFollowsTheCallerFlagAfterAnExplicitPopulationReload(string stage, int? callbackFlag)
    {
        var mapId = new MapId("map-3");
        var player = new EntityRef("entity-0");
        var resident = new EntityRef("entity-128");
        var baseTable = new MapSetupId("base");
        var nextTable = new MapSetupId("next");
        ExplorationEvent Talk(EntityRef? target, string program) =>
            new(ExplorationEventKind.Interact, null, null, target, new(program, 0));

        var (basis, seed) = OpeningRestoreTests.Fixture();
        var source = basis.Exploration!;
        var template = source.Maps[mapId];
        var palette = template.BasePalette!;
        var party = Assert.IsType<SessionStarted>(GameSession.Restore(basis, seed, RuleCompositions.Sf2())).Session.Current.Exploration!.Party;
        var words = new ushort[WorkingMapLayout.WordCount];
        words[0] = 37;
        var layout = new WorkingMapLayout(words);
        var population = new ExplorationPopulation(30, 128, 199, []);
        ExplorationEvent[] nextEvents = stage switch
        {
            "empty" => [],
            "alias" => [Talk(resident, "welcome")],
            "default" => [Talk(null, "default-talk")],
            _ => [Talk(resident, "next-talk"), Talk(null, "default-talk")],
        };
        var map = new ExplorationMapDefinition(mapId, layout, template.Traversal,
            [new(resident, new(2, 1), 2, 32, Sprite: 200)], [Talk(resident, "welcome")],
            population: population, setup: new(baseTable, [new(new("70"), nextTable),
                new(new("72"), baseTable), new(new("73"), new("unavailable"))]),
            basePalette: palette, viewAreas: template.ViewAreas,
            setups: [new(nextTable, [new(resident, new(stage == "alias" ? 2 : 3, 1), 2, 32, Sprite: 201)], nextEvents,
                new("variant-entry", 0), null, population)])
            { ChurchSavepoint = new(mapId, new(1, 1), 0) };
        var visuals = source.Visuals! with
        {
            Sprites = new[] { 199, 200, 201 }.ToDictionary(id => id, id => new ExplorationSpriteVisual(id, [], null, 0)),
        };
        var definition = new ScenarioDefinition("live-interaction", basis.Encounters.Values,
            exploration: new([map],
            [
                new("welcome", [new BranchFlag(100, true, new("base-talk", 0)),
                    new ReloadDefaultEntities(mapId, nextTable),
                    new SetEntityPosition(resident, new(2, 1), 2),
                    new CopyMapLayout(new(0, 0, 4, 4, 1, 1)),
                    new WriteFlag(stage switch { "unrelated" => 71, "alias" => 72, "unavailable" => 73, _ => 70 }, true),
                    new WriteFlag(100, true), new ReturnProgram()]),
                new("base-talk", [new WriteFlag(103, true), new ReturnProgram()]),
                new("next-talk", [new WriteFlag(101, true), new ReturnProgram()]),
                new("default-talk", [new WriteFlag(102, true), new ReturnProgram()]),
                new("variant-entry", [new WriteFlag(104, true), new ReturnProgram()]),
            ], provenance: source.Provenance, partyFlags: source.PartyFlags, visuals: visuals), encounterStarts: [party])
            { Persistence = new Sf2OpeningRestore() };
        int[] flags = stage == "alias" ? [0, 32, 70] : [0, 32];
        var session = Assert.IsType<SessionStarted>(GameSession.Start(definition,
            new ExplorationStartInput(mapId, player, new(1, 1), 0, 32, flags, party,
                display: new(3, palette, palette, FullFadeVisibility.BaseRestored), textSettings: new(3, 0, 0),
                stepCounter: 0, egressMap: mapId))).Session;

        Assert.Equal(resident, session.QueryExplorationInteraction());
        Accept(session, new Interact(resident));
        Assert.IsType<EntitySetSpriteWait>(session.Current.Story.Wait);
        Assert.Equal(stage == "alias", session.Current.Story.Flags.Contains(70));
        foreach (var entity in session.Current.Exploration!.AllEntities.Where(entity => entity.WaitingForSprite).ToArray())
            Accept(session, new EntitySpriteReady(entity.Slot, entity.SpriteRequest));
        Assert.True(session.Current.CanWaitAtInput);
        var visit = session.Current.Exploration!;
        Assert.Equal(stage == "alias" ? nextTable : baseTable, visit.Definition.Body.Setup);
        Assert.Equal(201, visit.Entities[resident].Sprite);
        Assert.Equal(new MapPosition(2, 1), visit.Entities[resident].Position);
        Assert.Equal(37, visit.Layout[4, 4]);
        Assert.Equal(stage == "alias", session.Current.Story.Flags.Contains(104));

        var captured = session.CaptureFieldSnapshot(session.Current.SessionId, session.Current.Revision);
        Assert.Null(captured.Error);
        var record = new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, captured.Data!);
        var read = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(record), 1);
        var restored = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, read, session.Rules)).Session;
        Assert.Equal(visit.Definition.Body, restored.Current.Exploration!.Definition.Body);
        Assert.Equal(visit.PopulationSource, restored.Current.Exploration.PopulationSource);
        Assert.Equal(37, restored.Current.Exploration.Layout[4, 4]);

        foreach (var visitSession in new[] { session, restored })
        {
            var before = visitSession.Current.Exploration!;
            Assert.Equal(callbackFlag is null ? (EntityRef?)null : resident, visitSession.QueryExplorationInteraction());
            Assert.Same(before, visitSession.Current.Exploration);
            var result = Send(visitSession, new Interact(resident));
            Assert.Equal(callbackFlag is null ? "no-interaction" : null, result.Failure?.Code);
            Assert.Equal(callbackFlag is { } flag ? new[] { flag } : [],
                visitSession.Current.Story.Flags.Where(flag => flag is >= 101 and <= 103).ToArray());
            Assert.Equal(before.PopulationSource, visitSession.Current.Exploration!.PopulationSource);
            Assert.Same(before.Layout, visitSession.Current.Exploration.Layout);
            Assert.Equal(before.PlayerEntity.Position, visitSession.Current.Exploration.PlayerEntity.Position);
        }
    }
}
