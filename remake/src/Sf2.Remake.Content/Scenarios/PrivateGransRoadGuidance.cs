using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Content.Scenarios;

internal static class PrivateGransRoadGuidance
{
    // Battle39 and beyond, including the sword passage which can be reached without winning 39.
    internal static readonly int[] LaterHistory = [439, 489, 539, 901, 902, 930, .. PrivateForceSwordGuidance.LaterHistory];

    internal static bool Bind(ExplorationDefinition world, List<FieldGuidanceRule> rules)
    {
        bool Warp(int from, int to, MapLoadMode mode = MapLoadMode.Rebuild, int? row = null) =>
            world.Maps.ContainsKey(new($"map-{to}")) && world.Maps.TryGetValue(new($"map-{from}"), out var map) &&
            map.Events.Any(e => e.Kind == ExplorationEventKind.Warp && e.Unavailable is null &&
                e.DestinationMap == new MapId($"map-{to}") && e.LoadMode == mode && (row is null || e.Y == row));
        bool Program(string id) => world.Programs.TryGetValue(id, out var program) &&
            program.Instructions[0] is not UnsupportedInstruction;
        bool Zone(int map, string id, int? row) => world.Maps[new($"map-{map}")].Events.Any(e =>
            e.Kind == ExplorationEventKind.SourceZone && e.Y == row && e.Unavailable is null &&
            e.Program?.Program == id && Program(id));
        ExplorationBattleRoute? Battle(int map, int number) =>
            world.Maps[new($"map-{map}")].Battles.SingleOrDefault(b => !b.Unavailable &&
                b.Encounter == $"battle-{number}" && b.BeforeProgram is { } p && Program(p.Program));
        bool After(ExplorationBattleRoute route, string id) =>
            route.Outcome?.AfterProgram.Program == id && Program(id);

        if (!Program("cs-5fabc") || !Warp(38, 76) || !Warp(76, 77, MapLoadMode.ScrollHorizontal) ||
            !Warp(77, 53, row: 33) || !Warp(77, 53, row: 34) ||
            !Warp(53, 77, row: 0) || !Warp(53, 77, row: 31) || Battle(53, 36) is not { } flowers)
            return false;

        bool dojo = Warp(45, 75) && Warp(75, 76, MapLoadMode.ScrollHorizontal);
        void Add(int map, int[] needs, int[] excludes, string goal, string destination, string next,
            OriginalMapTraversalArea? area = null, int[]? cutoff = null, (byte, bool)? item = null) =>
            PrivateFieldGuidance.AddRules(rules, world.Maps[new($"map-{map}")], [700, 999, .. needs],
                [.. cutoff ?? LaterHistory, .. excludes], goal, destination, next, area, null, item);

        // North of the flowers the Roft road ends at the top entrance. South of the field
        // the lower entrance is reached from below. Leave the village island and far eastern
        // spur outside these road samples; neither connects to the main southern crossing.
        void Road(int[] needs, int[] excludes, string goal, string destination, string south,
            string fieldExit, bool initial = false, int[]? cutoff = null, (byte, bool)? item = null)
        {
            void Leg(int map, string next, OriginalMapTraversalArea? area = null) =>
                Add(map, initial && map is 38 or 76 or 45 or 75 ? [535, .. needs] : needs,
                    excludes, goal, destination, next, area, cutoff, item);
            foreach (var area in world.Maps[new("map-38")].Traversal.ActiveAreas)
                Leg(38, area.Contains(new(14, 30)) ? "roft-west-departure" : "roft-room-return", area);
            // The small enclosed patch at (30..34,38..42) has no road exit.
            foreach (var area in RoftRoad)
                Leg(76, "roft-west-crossing", area);
            if (dojo)
            {
                Leg(45, "dojo-priest-or-west", new(0, 0, 31, 48));
                Leg(45, "dojo-inner-passage", new(0, 49, 17, 63));
                Leg(75, "continue-west", new(0, 13, 18, 33));
            }
            Leg(77, "flower-north-entrance", new(50, 17, 63, 33));
            Leg(77, south, new(42, 34, 59, 43));
            Leg(77, south, new(27, 44, 59, 50));
            Leg(77, south, new(27, 51, 54, 63));
            Leg(53, fieldExit);
        }

        int[] afterFlowers = [536, 487, 537, 488, 538];
        Road([], [486, .. afterFlowers], "follow-grans-road", "western-road",
            "flower-south-entrance", "flower-field-exits", initial: true);
        Road([486, 436], afterFlowers, "return-to-prism-flowers", "prism-field",
            "flower-south-entrance", "flower-field-exits");
        Road([486], [436, .. afterFlowers], "explore-flower-field", "prism-field",
            "flower-south-entrance", "flower-field-exits");

        if (!After(flowers, "abcs-battle36")) return true;
        int[] afterBaron = [537, 488, 538];
        if (Battle(77, 37) is not { } baron || !Zone(77, "map77-defaultzoneevent", null))
        {
            Add(53, [536], [487, .. afterBaron], "explore-flower-field", "prism-field", "flower-field-exits");
            return true;
        }

        Road([536], [487, .. afterBaron], "beyond-the-flowers", "galam-road",
            "beyond-flower-exit", "flower-field-south");
        Road([487], afterBaron, "return-to-red-baron", "galam-road",
            "beyond-flower-exit", "flower-field-south");
        if (!After(baron, "abcs-battle37") || !Warp(77, 66, MapLoadMode.ScrollVertical) ||
            !Warp(66, 77, MapLoadMode.ScrollVertical) || Battle(66, 38) is not { } geshp ||
            !Zone(66, "map66-zoneevent0", 9)) return true;

        var galam = GalamPassage(world);
        void SouthRoad(int[] needs, int[] excludes, string goal, string destination, string? local,
            int[]? cutoff = null, (byte, bool)? item = null)
        {
            Road(needs, excludes, goal, destination, "galam-south-crossing", "flower-field-south", cutoff: cutoff, item: item);
            var north = new OriginalMapTraversalArea(27, 0, 37, 5);
            void Boundary(int[] required, int[] forbidden) =>
                Add(66, required, forbidden, "explore-galam-approach", "galam-road", "galam-north-approach", north, cutoff, item);
            if (galam.Count == 0) Boundary(needs, excludes);
            else
            {
                Boundary(needs, [530, .. excludes]);
                Boundary([530, .. needs], [611, .. excludes]);
                Add(66, [530, 611, .. needs], excludes, goal, destination, "enter-galam-north", north, cutoff, item);
                var required = Array.AsReadOnly<int>([700, 999, 530, 611, .. needs]);
                var forbidden = Array.AsReadOnly<int>([.. cutoff ?? LaterHistory, .. excludes]);
                foreach (var (map, setup, area, route) in galam)
                    rules.Add(new(map, setup, required, forbidden, null, "guidance." + goal, null,
                        "guidance." + destination, "guidance." + route, area, item));
            }
            if (local is not null) Add(66, needs, excludes, goal, destination, local, new(19, 6, 37, 28));
        }
        if (galam.Count == 0)
            SouthRoad([537], [488, 538], "follow-southern-road", "galam-road", "drawbridge-road");
        else
        {
            SouthRoad([537], [920, 488, 538], "follow-southern-road", "galam-road", "drawbridge-road");
            SouthRoad([537, 920], [488, 538], "face-geshp", "galam-road", "drawbridge-road");
        }
        SouthRoad([537, 488], [538], "return-to-geshp", "galam-road", "drawbridge-road");

        if (!After(geshp, "abcs-battle38") || Battle(66, 39) is not { } shrine ||
            !Zone(66, "map66-zoneevent2", 28)) return true;
        if (After(shrine, "ms-empty") && PrivateForceSwordGuidance.Bind(world, rules,
            (needs, excludes, goal, dest, item) =>
                SouthRoad(needs, excludes, goal, dest, null, PrivateForceSwordGuidance.LaterHistory, item))) return true;

        // Kazin names the Ancient Shrine at Hawel's house. Geshp's farewell does not.
        SouthRoad([538, 4, 612], [], "ancient-shrine-goal", "ancient-shrine", "southern-shrine-road");
        SouthRoad([538], [612], "follow-southern-road", "galam-road", "continue-across-grans");
        SouthRoad([538, 612], [4], "follow-southern-road", "galam-road", "continue-across-grans");
        return true;
    }

    // Bind local directions to the selected visit itself. The predecessor declares the
    // same flag selectors and base warps, but does not mount the three late bodies.
    private static List<(MapId Map, MapSetupId Setup, OriginalMapTraversalArea Area, string Route)>
        GalamPassage(ExplorationDefinition world)
    {
        var legs = new List<(MapId, MapSetupId, OriginalMapTraversalArea, string)>();
        bool Ready(ProgramLocation? location) => location is { Instruction: 0 } p &&
            world.Programs.TryGetValue(p.Program, out var program) && program.Instructions.All(i => i is not UnsupportedInstruction);
        ExplorationSetupDefinition? Late(int n)
        {
            if (!world.Maps.TryGetValue(new($"map-{n}"), out var map)) return null;
            var selected = map.SelectedSetup([530]);
            if (selected?.Value != $"ms-map{n}-flag530" || !map.Setups.TryGetValue(selected, out var visit) ||
                !Ready(visit.OnLoad)) return null;
            return visit;
        }
        bool Calls(ProgramLocation? caller, string callee) => Ready(caller) &&
            world.Programs[caller!.Value.Program].Instructions.OfType<CallProgram>()
                .Any(call => call.Target.Program == callee && Ready(call.Target));
        bool Branch(ProgramLocation? caller, int flag, bool whenSet) => Ready(caller) &&
            world.Programs[caller!.Value.Program].Instructions.OfType<BranchFlag>()
                .Any(branch => branch.Flag == flag && branch.WhenSet == whenSet && Ready(branch.Target));
        static bool Exit(IReadOnlyList<ExplorationEvent> events, int? x, int y, int to, int dx, int dy,
            MapLoadMode mode = MapLoadMode.Rebuild) =>
            events.Any(e => e is { Kind: ExplorationEventKind.Warp, Unavailable: null, RequiredFlag: null } &&
                e.LoadMode == mode && e.X == x && e.Y == y && e.DestinationMap == new MapId($"map-{to}") && e.Destination == new MapPosition(dx, dy));

        var town = Late(16);
        var bridge = Late(18);
        if (town is null || bridge is null ||
            !Exit(world.Maps[new("map-66")].Events, 32, 5, 16, 45, 1) ||
            !Exit(town.Events, null, 31, 18, 9, 10) || !Exit(bridge.Events, null, 29, 66, 31, 9) ||
            !Calls(bridge.OnLoad, "cs-612be") || !Branch(bridge.OnLoad, 920, true) ||
            !world.Programs["cs-612be"].Instructions.OfType<LoadSceneMap>().Any(load =>
                load.Map == new MapId("map-59") && world.Maps.ContainsKey(load.Map)) ||
            !world.Programs["cs-612be"].Instructions.OfType<QueueMapWarp>().Any(w =>
                w.Map == new MapId("map-18") && w.Position == new MapPosition(9, 10)) ||
            !bridge.Events.Any(e => e is { Kind: ExplorationEventKind.SourceZone, Y: 22, Unavailable: null } &&
                Branch(e.Program, 76, false) && Calls(e.Program, "cs-6143c"))) return legs;

        void Town(OriginalMapTraversalArea area, string next) => legs.Add((new("map-16"), town.Id, area, next));
        Town(new(0, 8, 53, 31), "south-galam-gate");
        Town(new(22, 0, 38, 7), "south-galam-gate"); // Church and street.
        Town(new(44, 0, 47, 7), "south-galam-gate"); // Between the two tower landings.
        legs.Add((new("map-18"), bridge.Id, new(0, 0, 17, 29), "south-drawbridge"));
        if (Exit(bridge.Events, 41, 55, 18, 2, 8, MapLoadMode.Preserve))
            legs.Add((new("map-18"), bridge.Id, new(39, 52, 56, 62), "descend-to-drawbridge"));

        if (Late(17) is not { } castle || !Exit(town.Events, 17, 14, 17, 11, 8)) return legs;
        void Castle(OriginalMapTraversalArea area, string next) => legs.Add((new("map-17"), castle.Id, area, next));
        if (Exit(castle.Events, 11, 9, 16, 17, 15))
        {
            Castle(new(7, 0, 15, 10), "castle-interior-exit");
            if (Exit(town.Events, 21, 3, 17, 15, 1)) Town(new(13, 3, 21, 7), "galam-upper-return");
        }
        if (Exit(castle.Events, 5, 10, 16, 10, 16))
        {
            Castle(new(0, 0, 6, 10), "castle-interior-exit");
            if (Exit(town.Events, 8, 5, 17, 2, 3)) Town(new(8, 5, 11, 7), "galam-upper-return");
        }
        if (Exit(castle.Events, 17, 3, 16, 23, 5))
        {
            Castle(new(16, 0, 25, 10), "leave-kitchen");
            if (Exit(castle.Events, 35, 2, 17, 16, 9, MapLoadMode.Preserve))
            {
                Castle(new(26, 0, 37, 12), "galam-cellar-stairs");
                if (Exit(castle.Events, 2, 24, 17, 32, 9, MapLoadMode.Preserve))
                    Castle(new(0, 14, 31, 30), "galam-prison-ladder");
            }
        }
        // Only the eastern tower landing connects to the ground door. The western
        // staircase returns to a separate wall pocket with no demonstrated road exit.
        if (Exit(castle.Events, 51, 31, 16, 49, 10))
        {
            Castle(new(50, 26, 55, 35), "castle-interior-exit");
            if (Exit(town.Events, 51, 3, 17, 53, 29)) Town(new(48, 3, 51, 5), "galam-upper-return");
        }
        return legs;
    }

    private static readonly OriginalMapTraversalArea[] RoftRoad =
    [
        new(0, 12, 63, 37), new(0, 38, 29, 42), new(35, 38, 63, 42), new(0, 43, 63, 55),
    ];
}
