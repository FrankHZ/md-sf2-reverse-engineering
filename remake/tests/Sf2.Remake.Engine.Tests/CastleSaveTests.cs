using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class CastleSaveTests
{
    private static readonly MapId Castle = new("map-19");

    [Fact]
    public void PhysicalRebuildRetainsRetiredAllocationAndTheRoyalFollowerChain()
    {
        var session = Start();
        var live = FieldVisitSnapshotTests.Settle(session, session.Current);
        Assert.Equal("save-location-unavailable", session.QueryFieldSnapshot(church: true).Error);
        var capture = SettledFieldSnapshot.Capture(session.Definition, live, session.Rules, live.SessionId, live.Revision);
        Assert.Null(capture.Error);
        var rebuilt = Assert.IsType<SessionStarted>(GameSession.RestoreField(session.Definition, new(capture.Data!), session.Rules)).Session.Current;
        Assert.Equal("BOW", rebuilt.Story.Names["ally-0"]);
        var world = rebuilt.Exploration!;
        var retired = Assert.Single(world.AllEntities, actor => actor.Entity == new EntityRef("entity-131"));
        Assert.False(retired.Visible);
        Assert.False(world.TryResolveEntity(retired.Entity, out _));
        Assert.IsType<AllocatedEntityOrigin>(retired.Origin);
        Assert.IsType<ProgramEntityActions>(retired.ActionSource);
        Assert.True(retired.IsScriptIdle);
        Assert.Equal(0, world.Aliases[new("entity-132")]);

        var king = world.Entities[new("entity-130")];
        var minister = world.Entities[new("entity-129")];
        Assert.Equal(new[] { 0, king.Slot, minister.Slot }, world.CurrentEntities);
        Assert.Null(king.Actions);
        Assert.Equal(king.SpriteSlot, minister.SpriteSlot);
        Assert.Equal("royal-pose", world.SpriteGraphics[king.SpriteSlot]);
        Assert.Equal(22, king.RenderSize);
        Assert.Equal(19, world.SpriteSize);
        Assert.True(king.Priority);
        Assert.Equal((byte)255, king.Motion.AnimationCounter);
        Assert.Equal(king.SpriteRequest, king.ShadowRemovedAt);

        var east = new Move(ExplorationDirection.East);
        for (int i = 0; i < 3; i++)
        {
            live = FieldVisitSnapshotTests.Perform(session, live, east);
            rebuilt = FieldVisitSnapshotTests.Perform(session, rebuilt, east);
        }
        Assert.Equal(new MapPosition(7, 4), rebuilt.Exploration!.PlayerEntity.Position);
        foreach (var actor in new[] { king, minister })
        {
            var continued = rebuilt.Exploration.Entities[actor.Entity].Motion;
            Assert.True(continued.X > actor.Motion.X);
            Assert.Equal(live.Exploration!.Entities[actor.Entity].Motion, continued);
        }
    }

    private static GameSession Start()
    {
        var (basis, data) = OpeningFixture.Create();
        var rules = RuleCompositions.Sf2();
        var source = basis.Exploration!;
        var sample = source.Maps[new("map-3")];
        var population = sample.Population! with { Followers = [new(83, 30, 203), new(83, 159, 205)] };
        var words = sample.Layout.Words.ToArray();
        words[0] = 1;
        ExplorationEntityDefinition[] residents =
        [
            new(new("entity-128"), new(3, 2), 3, 32, Sprite: 202),
            new(new("entity-129"), new(2, 4), 3, 32, Sprite: 205),
            new(new("entity-130"), new(3, 4), 3, 32, Sprite: 203),
        ];
        var castle = new ExplorationMapDefinition(Castle, new(words), sample.Traversal, [], [],
            setup: new(new("ms-map19"), [new(new("506"), new("ms-map19-flag506")), new(new("543"), new("ms-map19-flag543"))]),
            population: population, entryFlags: [new(256, false)], basePalette: sample.BasePalette, viewAreas: sample.ViewAreas,
            setups: [new(new("ms-map19-flag506"), residents, [], new("occupied-castle", 0), null, population)]);
        StoryInstruction[] physicalScene =
        [
            new AddMapEntity(new("entity-131"), new(8, 8), 3, 202, new([new StopEntityActions()])),
            new StartEntityMotion(new("entity-131"), new([new IdleEntityAction()]), false),
            new HideMapEntity(new("entity-131"), true),
            new StartEntityMotion(new("entity-129"), new([new SetGlobalSpriteSize(19), new IdleEntityAction()]), true,
                Completion: EntityWaitCompletion.ScriptIdle),
            new ResizeEntity(new("entity-130"), 22),
            new RemoveEntityShadow(new("entity-130")),
            new SetMapEntityAnimation(new("entity-130"), 255),
            new SetEntityPriority(new("entity-130"), true),
            new CopyEntitySpriteSlot(new("entity-130"), new("entity-129")),
            new SetSharedSpriteGraphics(3, "royal-pose"),
        ];
        StoryProgram[] scenes =
        [
            new("occupied-castle", [new BranchFlag(621, true, new("revisit", 0)), new WaitProgramTicks(2),
                .. physicalScene, new HideMapEntity(new("entity-128"), true), new FollowEntity(new("entity-130"), new("entity-0"), -24, 0),
                new FollowEntity(new("entity-129"), new("entity-130"), -24, 0),
                new CopyMapLayout(new(0, 0, 7, 7, 1, 1)), new WriteFlag(620, true), new WriteFlag(621, true),
                new WriteFlag(83, true), new WriteFlag(256, true), new EndProgram()]),
            new("revisit", [new HideMapEntity(new("entity-128"), false), new HideMapEntity(new("entity-129"), false),
                new HideMapEntity(new("entity-130"), false), new WriteFlag(256, true), new EndProgram()]),
        ];
        var visuals = source.Visuals! with
        {
            Maps = new Dictionary<MapId, ExplorationMapVisual>(source.Visuals!.Maps)
                { [Castle] = source.Visuals.Maps[sample.Map] with { Map = Castle } },
            Sprites = new[] { 0, 202, 203, 205 }.ToDictionary(id => id, id => new ExplorationSpriteVisual(id, [], null, 0,
                Graphics: new Dictionary<string, IReadOnlyList<ExplorationRaster>> { ["royal-pose"] = [] })),
        };
        var world = new ExplorationDefinition(source.Maps.Values.Append(castle), scenes,
            provenance: source.Provenance, partyFlags: source.PartyFlags, visuals: visuals);
        var definition = new ScenarioDefinition(basis.Package, basis.Encounters.Values, exploration: world) { SaveRecipeRevision = basis.SaveRecipeRevision };
        int[] flags = [0, 32, 80, 130, 399, 506];
        var start = new ExplorationStartInput(Castle, new("entity-0"), new(4, 4), 3, 32,
            flags, data.Party, display: data.Display, textSettings: data.TextSettings,
            stepCounter: data.StepCounter, egressMap: new("map-3")) { Names = new Dictionary<string, string> { ["ally-0"] = "BOW" } };
        return Assert.IsType<SessionStarted>(GameSession.Start(definition, start, rules)).Session;
    }
}
