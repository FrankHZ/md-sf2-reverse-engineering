using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class PostVoyageGuidanceTests
{
    private static readonly ScenarioReadAccepted Basis = Admitted();
    private static readonly ScenarioDefinition Campaign = CreateCampaign();

    public static TheoryData<int, int[], string, string, int, int> FreeControlLegs() => new()
    {
        { 14, [], "help-ship-crew", "bring-plank", 40, 8 },
        { 14, [257], "help-ship-crew", "bring-plank", 45, 5 },
        { 14, [89], "help-ship-crew", "approach-deck", 13, 11 },
        { 14, [408, 458], "rescue-worker", "retry-deck", 13, 11 },
        { 14, [408, 458], "rescue-worker", "take-ship-stairs", 45, 35 },
        { 7, [508, 705, 707], "visit-new-town", "leave-castle-south", 11, 7 },
        { 6, [707, 706], "visit-new-town", "find-town-crowd", 11, 1 },
        { 6, [707, 701], "peter-audience", "new-castle-north", 11, 1 },
        { 7, [707, 701], "peter-audience", "approach-new-throne", 11, 22 },
        { 46, [701, 702, 409], "travel-with-peter", "leave-tactical-base", 19, 22 },
        { 6, [701, 702, 409], "travel-with-peter", "leave-new-town", 11, 1 },
        { 69, [702, 509], "travel-with-peter", "ribble-or-east", 44, 8 },
        { 8, [509, 258], "travel-with-peter", "ask-ribble-mayor", 15, 29 },
        { 8, [509, 708, 709], "travel-with-peter", "leave-ribble-eastbound", 15, 24 },
        { 70, [509, 410], "travel-with-peter", "travel-east", 17, 19 },
        { 8, [509, 510, 411], "cross-dark-caves", "leave-ribble-northbound", 15, 24 },
        { 72, [510, 411], "cross-dark-caves", "enter-dark-caves", 58, 50 },
        { 48, [510, 511], "continue-to-mountain", "leave-dark-caves", 12, 2 },
        { 13, [511, 710, 711], "continue-to-mountain", "leave-polca-east", 30, 6 },
        { 52, [512], "seek-bedoe-king", "enter-bedoe", 28, 7 },
        { 10, [512, 719, 720], "seek-bedoe-king", "seek-king-audience", 36, 54 },
        { 10, [512, 719, 721], "see-volcanon", "follow-shrine-invitation", 36, 54 },
        { 11, [721], "see-volcanon", "approach-volcanon-altar", 8, 33 },
        { 10, [719, 721, 722, 724], "return-bedoe-king", "speak-bedoe-king", 36, 54 },
        { 10, [722, 799, 413], "seek-raft", "leave-bedoe-south", 12, 30 },
        { 13, [799, 513, 75, 262], "seek-raft", "talk-raft-mayor", 16, 12 },
        { 13, [513, 716, 717, 64], "travel-downriver", "polca-oddler-south", 15, 12 },
        { 72, [716, 718, 416, 466, 64], "travel-downriver", "board-parked-raft", 43, 47 },
        { 49, [716, 516, 64], "explore-southern-shore", "land-near-hassan", 15, 16 },
        { 9, [516, 729], "open-ancient-hall", "return-hall-gate", 14, 1 },
        { 9, [516, 414], "explore-southern-shore", "take-eastern-strait", 14, 1 },
        { 62, [516, 514, 728], "visit-east-shrine", "speak-grandfather", 6, 18 },
        { 61, [516, 729, 77], "open-ancient-hall", "approach-hall-gate", 5, 15 },
        { 61, [516, 514, 729, 730, 415], "open-ancient-hall", "enter-ancient-hall", 5, 7 },
        { 50, [515, 732], "search-ancient-hall", "search-panel-chest", 14, 22 },
        { 8, [515, 152], "open-ribble-tree", "use-panel-tree", 15, 19 },
        { 50, [152, 731], "search-tree-chamber", "search-sword-chest", 42, 23 },
        { 50, [152, 731], "search-tree-chamber", "leave-panel-hall", 14, 22 },
        { 9, [731, 147, 798], "seek-sword-advice", "show-sword", 14, 1 },
        { 9, [147, 727], "seek-sword-advice", "revisit-rohde-offer", 14, 1 },
        { 9, [147, 725, 417, 467], "seek-caravan", "leave-hassan-west", 14, 1 },
        { 12, [725, 517, 418], "seek-caravan", "prepare-taros", 12, 30 },
        { 68, [518, 65], "head-for-creed", "cross-dry-riverbed", 56, 27 },
        { 68, [518, 65], "head-for-creed", "continue-devils-tail", 49, 30 },
        { 23, [518, 419, 65], "head-for-creed", "leave-elven-village", 22, 29 },
        { 24, [518, 444, 544], "head-for-creed", "leave-fairy-woods", 1, 27 },
        { 51, [518, 420, 470], "head-for-creed", "approach-pond-captive", 10, 24 },
        { 67, [518, 519, 520, 13], "open-fairy-cave", "bring-elric-to-rock", 57, 24 },
        { 32, [520, 13, 751], "head-for-creed", "leave-fairy-cave-west", 29, 3 },
        { 67, [520, 13, 751], "head-for-creed", "cross-fairy-cave", 57, 24 },
        { 67, [520, 13, 751], "head-for-creed", "continue-devils-tail", 51, 23 },
        { 33, [751, 521], "meet-creed", "approach-mansion-hall", 15, 30 },
        { 33, [521, 774], "find-way-in-mansion", "continue-mansion-hall", 15, 24 },
        { 22, [774, 776], "find-way-in-mansion", "seek-desktop-king", 15, 3 },
        { 22, [777, 422, 472], "cross-chessboard", "approach-chessboard", 15, 8 },
        { 22, [777, 522], "claim-desktop-reward", "hear-desktop-king", 15, 8 },
        { 22, [777, 522, 778], "claim-desktop-reward", "search-balloon-chest", 33, 25 },
        { 22, [522, 778, 212], "reach-floor-world", "use-balloon-ledge", 35, 24 },
        { 26, [212, 779, 780, 423], "cross-floor-world", "head-burrow-door", 14, 21 },
        { 27, [779, 523], "return-full-size", "leave-burrow", 20, 7 },
        { 33, [523, 783], "consult-evil-spirit", "take-creed-stairs", 16, 10 },
        { 34, [523, 783, 784, 802], "prepare-creed-departure", "leave-evil-shrine", 26, 28 },
        { 33, [784, 802, 787, 16], "prepare-creed-departure", "speak-creed-fairy", 17, 11 },
        { 33, [784, 802, 785, 762], "prepare-creed-departure", "choose-creed-companion", 17, 11 },
        { 33, [784, 802, 785, 787], "prepare-creed-departure", "leave-creed-south", 17, 11 },
        { 30, [784, 785, 786, 69, 802, 805], "help-dwarves", "approach-sick-dwarves", 8, 20 },
        { 30, [784, 785, 786, 760, 802, 805], "collect-cannon", "retry-dwarf-gift", 8, 20 },
        { 30, [784, 786, 760, 761, 802], "report-elis", "leave-dwarven-mine", 8, 20 },
        { 7, [784, 786, 760, 761, 802, 805], "prepare-north", "leave-castle-south", 11, 7 },
        { 6, [784, 786, 760, 761, 802, 805], "prepare-north", "show-cannon-inventor", 12, 19 },
        { 6, [784, 804, 805, 424, 474, 761], "open-north-cliff", "leave-new-town-south", 20, 30 },
        { 72, [784, 804, 805, 524, 256], "open-north-cliff", "bring-cliff-supplies", 27, 38 },
        { 48, [750, 425, 475, 511], "cross-north-cave", "follow-cave-passage", 55, 29 },
        { 48, [750, 425, 475, 511], "cross-north-cave", "return-north-cave", 15, 26 },
        { 48, [750, 525], "go-northeast", "take-north-mouth", 52, 12 },
        { 25, [750, 525, 426, 476], "go-northeast", "leave-ketto-eastbound", 12, 11 },
        { 9, [525, 426, 476], "go-northeast", "return-north-road", 14, 1 },
        { 71, [525, 526], "go-pacalon", "enter-pacalon", 22, 16 },
        { 2, [525, 526], "explore-pacalon", "pacalon-town-end", 22, 19 },
        { 36, [525, 526, 810], "explore-pacalon", "pacalon-castle-end", 40, 5 },
        { 8, [509, 708, 526], "go-pacalon", "return-pacalon", 15, 24 },
    };

    [Theory]
    [MemberData(nameof(FreeControlLegs))]
    public void SettledFieldUsesTheCurrentDisclosedLeg(int map, int[] flags, string objective, string next, int x, int y)
    {
        var session = StartAt(Campaign, Basis.Start, map, flags, new(x, y));
        var previous = session.Current;
        var guide = Assert.IsType<FieldGuidance>(session.QueryFieldGuidance());

        Assert.Equal("guidance." + objective, guide.ObjectiveKey);
        Assert.Equal("guidance." + next, guide.RouteKey);
        Assert.Equal(previous.SessionId, guide.SessionId);
        Assert.Equal(previous.Revision, guide.Revision);
        Assert.Equal(previous.Exploration!.Map, guide.Map);
        Assert.Equal(objective switch
        {
            "peter-audience" or "travel-with-peter" => 7,
            "open-fairy-cave" => 13,
            "go-pacalon" => 19,
            _ => (int?)null,
        }, guide.Companion);
        Assert.Equal(guide, session.QueryFieldGuidance());
        Assert.Same(previous, session.Current);
        Assert.Same(previous.Exploration.Party, session.Current.Exploration!.Party);
    }

    [Theory]
    [InlineData(14, new[] { 458, 508 })]
    [InlineData(44, new[] { 507, 640 })]
    [InlineData(71, new[] { 526, 527 })]
    [InlineData(2, new[] { 526, 530 })]
    public void ASceneHandoffOrUnsupportedLaterHistoryHasNoGoal(int map, int[] flags)
    {
        var session = StartAt(Campaign, Basis.Start, map, flags, new(13, 11));
        Assert.Null(session.QueryFieldGuidance());
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void SelectedCastleRecomputesTheDisclosedLegAfterContinue()
    {
        string Input(string key) => PrivateInputFactAttribute.RequireInput(key);
        var reader = new OpeningNewGameReader(Input("SF2_PRIVATE_EXPLORATION_CONTENT"), Input("SF2_PRIVATE_BATTLE01_DATA"),
            Input("SF2_PRIVATE_BATTLE01_SCENE"), Input("SF2_PRIVATE_BATTLE01_TERRAIN"), Input("SF2_PRIVATE_STATIC_DATA"),
            Input("SF2_PRIVATE_ENEMY_DATA"), Input("SF2_PRIVATE_ENEMY_GOLD"), 123, 456, Input("SF2_PRIVATE_BATTLE_SCENE_CONTENT"));
        var admitted = Assert.IsType<ExplorationReadAccepted>(reader.Read());
        var session = StartAt(admitted.Definition, admitted.Start.Party, 7, [0, 1, 2, 3, 4, 5, 32, 33, 34, 35, 36, 37, 80, 507, 508, 705, 707, 411], new(11, 7));
        if (session.Current.StopReason is not SessionStopReason.PlayerInput)
            Assert.Null(PrivateExplorationTests.RunUntilStop(session).Failure);
        Assert.Equal(SessionStopReason.PlayerInput, session.Current.StopReason);
        Assert.Contains(707, session.Current.Story.Flags);
        var guide = Assert.IsType<FieldGuidance>(session.QueryFieldGuidance());
        Assert.Equal("guidance.leave-castle-south", guide.RouteKey);

        for (int i = 0; i < 8 && session.QueryFieldSnapshot().Error is "field-visit-action-pending" or "field-visit-sprite-pending"; i++)
        {
            foreach (var entity in session.Current.Exploration!.AllEntities
                .Where(entity => entity.WaitingForSprite && entity.SpriteReady != entity.SpriteRequest))
                Accept(session, new EntitySpriteReady(entity.Slot, entity.SpriteRequest));
            if (session.QueryFieldSnapshot().Error is "field-visit-action-pending" or "field-visit-sprite-pending") Accept(session, new AdvanceSimulation(Ticks: 30));
        }

        var before = session.Current;
        var saved = session.CaptureFieldSnapshot(before.SessionId, before.Revision);
        Assert.Null(saved.Error);
        var restored = Assert.IsType<SessionStarted>(GameSession.RestoreField(session.Definition, saved.Data!, session.Rules)).Session;
        var after = Assert.IsType<FieldGuidance>(restored.QueryFieldGuidance());
        Assert.NotEqual(guide.SessionId, after.SessionId);
        Assert.Equal(guide.DestinationKey, after.DestinationKey);
        Assert.Equal(guide.ObjectiveKey, after.ObjectiveKey);
        Assert.Equal(guide.RouteKey, after.RouteKey);
        Assert.Equal(before.Exploration!.Party.MainSeed, restored.Current.Exploration!.Party.MainSeed);
        Assert.Equal(before.Exploration.Party.ThinkingSeed, restored.Current.Exploration.Party.ThinkingSeed);
    }

    [Theory]
    [InlineData(15, new[] { 530 }, "explore-rain-tristan", "rain-tristan-services")]
    [InlineData(15, new[] { 530, 724 }, "explore-rain-tristan", "rain-tristan-square")]
    [InlineData(15, new[] { 530, 724, 20 }, "explore-rain-tristan", "rain-tristan-square")]
    [InlineData(15, new[] { 530, 724, 820 }, "explore-rain-tristan", "rain-tristan-services")]
    [InlineData(2, new[] { 530, 529 }, "explore-rain-pacalon", "rain-pacalon-services")]
    [InlineData(36, new[] { 530, 811 }, "explore-rain-pacalon", "rain-pacalon-services")]
    public void RainVisitsUseAdmittedCapabilitiesAndSceneFlags(int map, int[] flags, string goal, string next)
    {
        var session = StartAt(CreateCampaign(5), Basis.Start, map, flags, new(12, 16));
        Assert.Equal("guidance." + goal, session.QueryFieldGuidance()!.ObjectiveKey);
        Assert.Equal("guidance." + next, session.QueryFieldGuidance()!.RouteKey);
        var old = StartAt(CreateCampaign(4), Basis.Start, map, flags, new(12, 16));
        Assert.Null(old.QueryFieldGuidance());
    }

    [Theory]
    [InlineData(0, 14, 12, new[] { 529, 840 }, "enter-shrine-north")]
    [InlineData(1, 10, 20, new[] { 530 }, "shrine-side-rooms")]
    [InlineData(1, 41, 9, new[] { 530 }, "shrine-lore-room")]
    [InlineData(1, 44, 27, new[] { 530 }, "shrine-taya")]
    [InlineData(1, 44, 27, new[] { 530, 21 }, "shrine-taya-return")]
    [InlineData(1, 44, 27, new[] { 530, 841 }, "shrine-taya-return")]
    [InlineData(0, 14, 12, new[] { 530, 529, 840 }, "shrine-south-return")]
    [InlineData(15, 12, 16, new[] { 530 }, "shrine-rain-tristan-services")]
    public void ShrineGuidanceUsesActualRoomsAndDoesNotOfferAnAbsentRecruit(int map, int x, int y, int[] flags, string next)
    {
        var definition = CreateCampaign(6);
        var session = StartAt(definition, Basis.Start, map, flags, new(x,y));
        Assert.Equal("guidance." + next, session.QueryFieldGuidance()!.RouteKey);
        foreach (int future in new[] { 431, 531, 532, 999 })
            Assert.Null(StartAt(definition, Basis.Start, map, [..flags, future], new(x,y)).QueryFieldGuidance());
        if (map == 0 && !flags.Contains(530))
            Assert.Equal("guidance.shrine-exterior-boundary",
                StartAt(CreateCampaign(5), Basis.Start, map, flags, new(x,y)).QueryFieldGuidance()!.RouteKey);
    }

    [Theory]
    [InlineData(new[] { 530 }, "hear-frayja-request", "frayja-talk")]
    [InlineData(new[] { 530, 431, 811 }, "pacalon-encounter", "leave-castle-south")]
    [InlineData(new[] { 530, 431, 531, 811 }, "pacalon-encounter", "leave-castle-south")]
    [InlineData(new[] { 530, 531, 811, 82 }, "explore-rain-pacalon", "pacalon-return-services")]
    [InlineData(new[] { 530, 811 }, "explore-rain-pacalon", "pacalon-return-services")]
    [InlineData(new[] { 530, 22 }, "explore-rain-pacalon", "pacalon-return-services")]
    public void FrayjaGuidanceRequiresActualBattleBindingAndRespectsHeldFlags(int[] flags, string goal, string next)
    {
        var session = StartAt(CreateCampaign(7), Basis.Start, 36, flags, new(27, 9));
        Assert.Equal("guidance." + goal, session.QueryFieldGuidance()!.ObjectiveKey);
        Assert.Equal("guidance." + next, session.QueryFieldGuidance()!.RouteKey);
        var predecessor = StartAt(CreateCampaign(6), Basis.Start, 36, [530], new(27, 9));
        Assert.Equal("guidance.rain-pacalon-services", predecessor.QueryFieldGuidance()!.RouteKey);
    }

    [Theory]
    [InlineData(2, false, "pacalon-leave-south")]
    [InlineData(36, false, "pacalon-castle-return")]
    [InlineData(78, false, "rain-road-north")]
    [InlineData(74, false, "moun-battle-road")]
    [InlineData(15, false, "tristan-return-south")]
    [InlineData(74, true, "moun-approach-boundary")]
    public void MounGuidanceRequiresActualContentAndPreservesThePriorPackage(int map, bool completed, string next)
    {
        var session = StartAt(CreateCampaign(8), Basis.Start, map,
            [530,531,811, ..completed ? new[] { 532 } : []], new(20,20));
        Assert.Equal("guidance." + next, session.QueryFieldGuidance()!.RouteKey);
        var old = StartAt(CreateCampaign(7), Basis.Start, 2, [530,531,811], new(20,20));
        Assert.Equal("guidance.pacalon-return-services", old.QueryFieldGuidance()!.RouteKey);
    }

    [Theory]
    [InlineData(74, new[] { 530,532 }, "enter-moun")]
    [InlineData(31, new[] { 433,533,830 }, "moun-square")]
    [InlineData(31, new[] { 533,833 }, "moun-basement")]
    [InlineData(39, new[] { 533 }, "moun-survivors")]
    [InlineData(31, new[] { 533,830 }, "moun-services-boundary")]
    [InlineData(39, new[] { 533,830,836 }, "moun-services-boundary")]
    public void MounChapterGuidanceUsesTheAdmittedRouteAndIndependentPopulationFlag(
        int map, int[] flags, string next)
    {
        var session = StartAt(CreateCampaign(9), Basis.Start, map, flags, new(20,20));
        Assert.Equal("guidance." + next, session.QueryFieldGuidance()!.RouteKey);
        var prior = StartAt(CreateCampaign(8), Basis.Start, 74, [530,532,533,830], new(20,20));
        Assert.Equal("guidance.moun-approach-boundary", prior.QueryFieldGuidance()!.RouteKey);
    }

    internal static GameSession StartAt(ScenarioDefinition definition, BattleStartInput party,
        int map, int[] flags, MapPosition position)
    {
        var id = new MapId($"map-{map}");
        var palette = definition.Exploration!.Maps[id].BasePalette;
        var start = new ExplorationStartInput(id, new("entity-0"), position, 1, 32, [700, .. flags], party,
            display: palette is null ? null : new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: palette is null ? null : new(2, 0, 0), stepCounter: 0, egressMap: new("map-6"));
        var result = GameSession.Start(definition, start);
        Assert.True(result is SessionStarted, (result as SessionStartFailed)?.Failure.ToString());
        var started = (SessionStarted)result;
        Assert.Null(started.Result.Failure);
        return started.Session;
    }

    internal static ScenarioDefinition CreateCampaign(int northernChapters = 0)
    {
        int[] maps = [2, 3, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 22, 23, 24, 25, 26, 27,
            30, 32, 33, 34, 36, 44, 46, 48, 49, 50, 51, 52, 61, 62, 66, 67, 68, 69, 70, 71, 72, 73];
        (int From, int To)[] routes = [(71, 74), (74, 47), (74, 15), (35, 0), (0, 1)];
        int routeCount = northernChapters >= 6 ? 5 : Math.Min(northernChapters, 4);
        int[] northernMaps = routes.Take(routeCount).Select(route => route.To)
            .Concat(northernChapters >= 3 ? [35] : Array.Empty<int>())
            .Concat(northernChapters >= 8 ? [78] : []).Concat(northernChapters >= 9 ? [31,39] : []).ToArray();
        ExplorationMapDefinition Map(int id)
        {
            var layout = new WorkingMapLayout(new ushort[WorkingMapLayout.WordCount]);
            int[] variants = id switch { 2 or 15 or 36 when northernChapters >= 5 => [530],
                7 => [701, 805], 8 => [708], 10 => [722], 13 => [513], 14 => [458], 22 => [522], 33 => [784, 786], _ => [] };
            var variantsByFlag = variants.Select(flag => new MapSetupFlagVariant(new(flag.ToString()), new($"ms-map{id}-flag{flag}")));
            var setup = id is 35 or 47 or 48 or 50 or 71 ? null : new MapSetupRoute(new($"ms-map{id}"), variantsByFlag);
            var population = new ExplorationPopulation(1, 128, 0, []);
            var events = routes.Take(routeCount).Append((From: 15, To: 35))
                .Concat(northernChapters >= 9 ? new[] { (From: 74, To: 31) } : [])
                .Where(route => route.From == id)
                .Select(route => new ExplorationEvent(ExplorationEventKind.Warp, 0, 0, null, null,
                    new($"map-{route.To}"), new(1, 1)));
            return new(new($"map-{id}"), layout, new([new(0, 0, 63, 63)]), [], events, setup: setup,
                battle: id == 2 && northernChapters >= 7 ? new("battle-31", 431, 531, 481, null, null) :
                    id == 74 && northernChapters >= 8 ? new("battle-32",432,532,482,null,null) :
                    id == 31 && northernChapters >= 9 ? new("battle-33",433,533,483,null,null,
                        TriggerX: 0, TriggerY: 0) : null,
                setups: variants.Select(flag => new ExplorationSetupDefinition(new($"ms-map{id}-flag{flag}"), [], [], null, null, population)));
        }

        StoryProgram[] programs = northernChapters >= 6
            ? [new("abcs-battle30", [new EndProgram()]), new("cs-5e772", [new EndProgram()])] : [];
        if (northernChapters >= 7) programs = [..programs,
            new("map36-212-entityevent0", [new EndProgram()]), new("bbcs-31", [new EndProgram()])];
        if (northernChapters >= 8) programs = [..programs,
            new("rbcs-battle32", [new EndProgram()]), new("abcs-battle32", [new EndProgram()])];
        if (northernChapters >= 9) programs = [..programs,
            new("bbcs-33", [new EndProgram()]), new("abcs-battle33", [new EndProgram()])];
        var world = new ExplorationDefinition(maps.Concat(northernMaps).Select(Map), programs,
            provenance: new("authored", "guidance-rules", "no-private-input", [], "Settled field selection."));
        world.Guidance = PrivateFieldGuidance.Bind(world);
        return new("post-voyage-guidance", Basis.Definition.Encounters.Values, exploration: world);
    }
}
