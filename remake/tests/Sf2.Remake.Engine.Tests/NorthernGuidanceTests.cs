using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class NorthernGuidanceTests
{
    private static readonly BattleStartInput Party = Admitted().Start;
    private static readonly ScenarioDefinition NorthernCampaign = PostVoyageGuidanceTests.CreateCampaign(4);

    [Theory]
    [InlineData(2, 22, 29, new[] { 526 }, "find-north-road", "pacalon-castle-or-south")]
    [InlineData(36, 40, 5, new[] { 526, 427, 477, 810 }, "find-north-road", "ask-pacalon-castle")]
    [InlineData(71, 22, 16, new[] { 526 }, "go-pacalon", "pacalon-or-north")]
    [InlineData(74, 17, 62, new[] { 526, 427, 477 }, "find-north-road", "continue-northern-road")]
    [InlineData(2, 41, 10, new[] { 526, 527, 428, 478 }, "cross-northern-bridge", "leave-pacalon-south")]
    [InlineData(47, 16, 30, new[] { 526, 527, 428, 478 }, "cross-northern-bridge", "cross-bridge-east")]
    [InlineData(47, 16, 30, new[] { 526, 527, 528 }, "go-tristan", "cross-bridge-east")]
    [InlineData(47, 5, 6, new[] { 526, 527, 528, 428 }, "go-tristan", "cross-bridge-east")]
    [InlineData(74, 49, 31, new[] { 526, 527, 528 }, "go-tristan", "approach-northern-bridge")]
    [InlineData(74, 53, 31, new[] { 526, 527, 528 }, "go-tristan", "tristan-north-of-bridge")]
    [InlineData(15, 31, 30, new[] { 526, 527 }, "explore-tristan", "ask-or-enter-caves")]
    [InlineData(15, 12, 16, new[] { 526, 527, 528, 429, 479 }, "explore-tristan", "ask-or-enter-caves")]
    [InlineData(2, 41, 10, new[] { 526, 527, 528, 429, 479 }, "go-tristan", "leave-pacalon-south")]
    [InlineData(35, 15, 30, new[] { 526, 527, 528 }, "cross-tristan-caves", "cave-main-north")]
    [InlineData(35, 4, 14, new[] { 526, 527, 528 }, "cross-tristan-caves", "cave-west-stairs")]
    [InlineData(35, 24, 15, new[] { 526, 527, 528 }, "cross-tristan-caves", "cave-return-town-mouth")]
    [InlineData(35, 58, 12, new[] { 526, 527, 528 }, "cross-tristan-caves", "cave-east-return-stairs")]
    [InlineData(35, 39, 30, new[] { 526, 527, 528 }, "cross-tristan-caves", "cave-east-exit")]
    [InlineData(0, 14, 34, new[] { 526, 527, 528, 479 }, "reach-shrine-gate", "approach-shrine-gate")]
    [InlineData(0, 14, 30, new[] { 526, 527, 528, 529 }, "reach-shrine-gate", "approach-shrine-gate")]
    [InlineData(0, 14, 13, new[] { 526, 527, 528, 529, 801 }, "reach-shrine-gate", "closed-shrine-south-return")]
    [InlineData(0, 14, 13, new[] { 526, 527, 528, 529, 840 }, "reached-shrine-gate", "shrine-exterior-boundary")]
    [InlineData(15, 12, 16, new[] { 526, 527, 528, 840 }, "explore-tristan", "ask-or-enter-caves")]
    [InlineData(35, 15, 23, new[] { 526, 527, 528, 529, 801, 840 }, "reached-shrine-gate", "cave-main-return")]
    [InlineData(2, 41, 10, new[] { 526, 527, 528, 529, 801, 840 }, "reached-shrine-gate", "shrine-boundary-revisit")]
    public void SelectsOneCurrentRouteFromProgressAndPlace(int map, int x, int y, int[] flags,
        string goal, string next)
    {
        var session = PostVoyageGuidanceTests.StartAt(NorthernCampaign, Party, map, flags, new(x, y));
        var snapshot = session.Current;
        var guide = Expect(session, goal, next);
        Assert.Equal(snapshot.Revision, guide.Revision);
        Assert.Equal(snapshot.SessionId, guide.SessionId);
        Assert.Equal(snapshot.Exploration!.Map, guide.Map);
        Assert.Equal(guide, session.QueryFieldGuidance());
        Assert.Same(snapshot, session.Current);
    }

    [Theory]
    [InlineData(0, 2, new[] { 526 }, "explore-pacalon", "pacalon-town-end", 22, 19)]
    [InlineData(1, 74, new[] { 526, 527 }, "explore-northern-road", "north-road-boundary", 16, 60)]
    [InlineData(2, 74, new[] { 526, 527, 528 }, "go-tristan", "tristan-route-boundary", 53, 31)]
    [InlineData(3, 35, new[] { 526, 527, 528 }, "cross-tristan-caves", "cave-route-boundary", 15, 23)]
    public void RetainedSelectionsStopAtTheirOwnRouteBoundary(int chapters, int map, int[] flags,
        string goal, string next, int x, int y) =>
        Expect(PostVoyageGuidanceTests.StartAt(PostVoyageGuidanceTests.CreateCampaign(chapters),
            Party, map, flags, new(x, y)), goal, next);

    [Theory]
    [InlineData(15, 530)]
    [InlineData(74, 530)]
    [InlineData(0, 999)]
    public void UnsupportedRainOrLaterHistoryHasNoNorthernGuide(int map, int flag) =>
        Assert.Null(PostVoyageGuidanceTests.StartAt(NorthernCampaign, Party, map,
            [526, 527, 528, 529, 801, 840, flag], new(14, 13)).QueryFieldGuidance());

    [PrivateInputFact("SF2_NORTHERN_GUIDANCE_FIXTURES")]
    public void SelectedCampaignAcceptsObservationStartsAndOrdinaryRoutes()
    {
        string Input(string key) => PrivateInputFactAttribute.RequireInput(key);
        var reader = new OpeningNewGameReader(Input("SF2_PRIVATE_EXPLORATION_CONTENT"),
            Input("SF2_PRIVATE_BATTLE01_DATA"), Input("SF2_PRIVATE_BATTLE01_SCENE"),
            Input("SF2_PRIVATE_BATTLE01_TERRAIN"), Input("SF2_PRIVATE_STATIC_DATA"),
            Input("SF2_PRIVATE_ENEMY_DATA"), Input("SF2_PRIVATE_ENEMY_GOLD"),
            305441741, 305397760, Input("SF2_PRIVATE_BATTLE_SCENE_CONTENT"));
        var admitted = Assert.IsType<ExplorationReadAccepted>(reader.Read());
        var fixtures = Input("SF2_NORTHERN_GUIDANCE_FIXTURES");

        var town = Start("tristan");
        Expect(town, "go-tristan", "tristan-north-of-bridge");
        Step(town, ExplorationDirection.North);
        Assert.Equal(new MapId("map-15"), town.Current.Exploration!.Map);
        Expect(town, "explore-tristan", "ask-or-enter-caves");

        var caves = Start("caves");
        Expect(caves, "cross-tristan-caves", "cave-west-stairs");
        foreach (var direction in new[] { ExplorationDirection.North, ExplorationDirection.North,
                     ExplorationDirection.North, ExplorationDirection.West, ExplorationDirection.West })
            Step(caves, direction);
        Assert.Equal(new MapId("map-35"), caves.Current.Exploration!.Map);
        Expect(caves, "cross-tristan-caves", "cave-main-north");

        var door = Start("door");
        Expect(door, "reach-shrine-gate", "approach-shrine-gate");
        var aliases = door.Current.Exploration!.Aliases;
        Assert.Contains(new EntityRef("entity-7"), aliases.Keys);
        Assert.Contains(new EntityRef("entity-31"), aliases.Keys);
        foreach (var direction in Enumerable.Repeat(ExplorationDirection.North, 5)
                     .Append(ExplorationDirection.West)
                     .Concat(Enumerable.Repeat(ExplorationDirection.North, 13)))
            Step(door, direction);
        Assert.Equal(new MapPosition(13, 12), door.Current.Exploration!.PlayerEntity.Position);
        Accept(door, new Move(ExplorationDirection.East));
        for (int tick = 0; tick < 600 && door.Current.Story.TextWindow is not OpenTextWindow; tick++)
        {
            foreach (var entity in door.Current.Exploration!.AllEntities.Where(entity =>
                         entity.WaitingForSprite && entity.SpriteReady != entity.SpriteRequest))
                Accept(door, new EntitySpriteReady(entity.Slot, entity.SpriteRequest));
            var wait = door.Current.Story.Wait;
            var command = wait switch
            {
                PresentationWait cue => (SessionCommand)new CompletePresentation(cue.Token, cue.Cue.Kind),
                _ => new AdvanceSimulation(wait?.Token),
            };
            Accept(door, command);
        }
        Assert.True(door.Current.Story.TextWindow is OpenTextWindow, door.Current.Story.Wait?.ToString());
        Assert.Equal(2731, Assert.IsType<OpenTextWindow>(door.Current.Story.TextWindow).Text);
        Assert.Null(door.QueryFieldGuidance());
        Assert.DoesNotContain(801, door.Current.Story.Flags);
        Assert.DoesNotContain(840, door.Current.Story.Flags);

        var returning = Start("save");
        Expect(returning, "reached-shrine-gate", "shrine-exterior-boundary");
        Step(returning, ExplorationDirection.South);
        Assert.Equal(new MapId("map-35"), returning.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(15, 23), returning.Current.Exploration.PlayerEntity.Position);
        Expect(returning, "reached-shrine-gate", "cave-main-return");
        Step(returning, ExplorationDirection.South);
        Assert.Equal(new MapPosition(15, 24), returning.Current.Exploration.PlayerEntity.Position);

        GameSession Start(string fixture)
        {
            using var document = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(fixtures, fixture + ".json")));
            var start = document.RootElement.GetProperty("start");
            var map = new MapId(start.GetProperty("map").GetString()!);
            var position = start.GetProperty("position");
            var flags = start.GetProperty("flags").EnumerateArray().Select(f => f.GetInt32()).ToArray();
            var active = flags.Where(f => f is >= 32 and < 62).Order().Select(f => new ActorRef($"ally-{f - 32}")).ToArray();
            var old = admitted.Start;
            var party = new BattleStartInput(old.Party.Encounter, old.Party.Actors, old.Party.MainSeed,
                old.Party.ThinkingSeed, 60, old.Party.NewBattle, active, old.Party.ItemCustody);
            var palette = admitted.Definition.Exploration!.Maps[map].BasePalette!;
            var input = new ExplorationStartInput(map, new("entity-0"),
                new(position.GetProperty("x").GetInt32(), position.GetProperty("y").GetInt32()),
                start.GetProperty("facing").GetByte(), 32, flags, party,
                display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
                textSettings: old.TextSettings, stepCounter: 0,
                egressMap: new(start.GetProperty("egressMap").GetString()!));
            var session = Assert.IsType<SessionStarted>(GameSession.Start(admitted.Definition, input, RuleCompositions.ForGame())).Session;
            Assert.Equal(map, session.Current.Exploration!.Map);
            if (session.Current.StopReason is not SessionStopReason.PlayerInput)
                Assert.Null(PrivateExplorationTests.RunUntilStop(session).Failure);
            return session;
        }
    }

    private static FieldGuidance Expect(GameSession session, string goal, string next)
    {
        var guide = Assert.IsType<FieldGuidance>(session.QueryFieldGuidance());
        Assert.Equal("guidance." + goal, guide.ObjectiveKey);
        Assert.Equal("guidance." + next, guide.RouteKey);
        return guide;
    }

    private static void Step(GameSession session, ExplorationDirection direction)
    {
        Accept(session, new Move(direction));
        Assert.Null(PrivateExplorationTests.RunUntilStop(session).Failure);
    }
}
