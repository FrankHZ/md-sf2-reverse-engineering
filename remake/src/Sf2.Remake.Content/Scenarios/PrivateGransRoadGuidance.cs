using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Content.Scenarios;

internal static class PrivateGransRoadGuidance
{
    // Battle39 and beyond, including the sword passage which can be reached without winning 39.
    internal static readonly int[] LaterHistory = [439, 489, 539, 901, 902, 930, 490, 540,
        903, 441, 904, 491, 541, 492, 542, 493, 543, 981, 982, 983, 984, 400, 450, 500];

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
            OriginalMapTraversalArea? area = null) =>
            PrivateFieldGuidance.AddRules(rules, world.Maps[new($"map-{map}")], [700, 999, .. needs],
                [.. LaterHistory, .. excludes], goal, destination, next, area, null);

        // North of the flowers the Roft road ends at the top entrance. South of the field
        // the lower entrance is reached from below. Leave the village island and far eastern
        // spur outside these road samples; neither connects to the main southern crossing.
        void Road(int[] needs, int[] excludes, string goal, string destination, string south,
            string fieldExit, bool initial = false)
        {
            int[] fromRoft = initial ? [535, .. needs] : needs;
            foreach (var area in world.Maps[new("map-38")].Traversal.ActiveAreas)
                Add(38, fromRoft, excludes, goal, destination,
                    area.Contains(new(14, 30)) ? "roft-west-departure" : "roft-room-return", area);
            // The small enclosed patch at (30..34,38..42) has no road exit.
            foreach (var area in RoftRoad)
                Add(76, fromRoft, excludes, goal, destination, "roft-west-crossing", area);
            if (dojo)
            {
                Add(45, fromRoft, excludes, goal, destination, "dojo-priest-or-west", new(0, 0, 31, 48));
                Add(45, fromRoft, excludes, goal, destination, "dojo-inner-passage", new(0, 49, 17, 63));
                Add(75, fromRoft, excludes, goal, destination, "continue-west", new(0, 13, 18, 33));
            }
            Add(77, needs, excludes, goal, destination, "flower-north-entrance", new(50, 17, 63, 33));
            Add(77, needs, excludes, goal, destination, south, new(42, 34, 59, 43));
            Add(77, needs, excludes, goal, destination, south, new(27, 44, 59, 50));
            Add(77, needs, excludes, goal, destination, south, new(27, 51, 54, 63));
            Add(53, needs, excludes, goal, destination, fieldExit);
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

        void SouthRoad(int[] needs, int[] excludes, string goal, string destination, string local)
        {
            Road(needs, excludes, goal, destination, "galam-south-crossing", "flower-field-south");
            Add(66, needs, excludes, "explore-galam-approach", "galam-road", "galam-north-approach", new(27, 0, 37, 5));
            Add(66, needs, excludes, goal, destination, local, new(19, 6, 37, 28));
        }
        SouthRoad([537], [488, 538], "follow-southern-road", "galam-road", "drawbridge-road");
        SouthRoad([537, 488], [538], "return-to-geshp", "galam-road", "drawbridge-road");

        if (!After(geshp, "abcs-battle38") || Battle(66, 39) is null ||
            !Zone(66, "map66-zoneevent2", 28)) return true;
        // Kazin names the Ancient Shrine at Hawel's house. Geshp's farewell does not.
        SouthRoad([538, 4, 612], [], "ancient-shrine-goal", "ancient-shrine", "southern-shrine-road");
        SouthRoad([538], [612], "follow-southern-road", "galam-road", "continue-across-grans");
        SouthRoad([538, 612], [4], "follow-southern-road", "galam-road", "continue-across-grans");
        return true;
    }

    private static readonly OriginalMapTraversalArea[] RoftRoad =
    [
        new(0, 12, 63, 37), new(0, 38, 29, 42), new(35, 38, 63, 42), new(0, 43, 63, 55),
    ];
}
