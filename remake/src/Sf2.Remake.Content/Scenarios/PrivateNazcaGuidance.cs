using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Content.Scenarios;

internal static class PrivateNazcaGuidance
{
    // The two Moun entrances land on opposite sides of town. The old Nazca site
    // and the crash landing likewise occupy disconnected parts of the same overworld map.
    private static readonly OriginalMapTraversalArea WestOfMoun = new(0, 20, 3, 29);
    private static readonly OriginalMapTraversalArea EastOfMoun = new(4, 0, 63, 63);
    private static readonly OriginalMapTraversalArea NazcaSiteRoad = new(42, 14, 63, 28);
    private static readonly OriginalMapTraversalArea CrashSiteRoad = new(0, 13, 18, 33);

    internal static bool Bind(ExplorationDefinition world, List<FieldGuidanceRule> rules, bool grans)
    {
        if (!HasWarp(world, 74, 75, MapLoadMode.ScrollHorizontal) || !HasWarp(world, 75, 55) ||
            !HasBattle(world, 55, "battle-34") || !HasProgram(world, "bbcs-34")) return false;

        bool boarding = HasWarp(world, 37, 55) && HasProgram(world, "abcs-battle34") &&
            HasProgram(world, "cs-5e27c") && world.Maps[new("map-55")].Events.Any(e =>
                e is { Kind: ExplorationEventKind.SourceZone, X: 7, Y: 7, Program: not null, Unavailable: null });
        bool cockpit = boarding && HasProgram(world, "cs-5fb6a") && world.Maps[new("map-37")].Events.Any(e =>
            e is { Kind: ExplorationEventKind.UseItem, Item: 113, Unavailable: null, Program: not null });

        void Add(int map, int[] required, int[] forbidden, string goal, string destination, string next,
            OriginalMapTraversalArea? area = null)
        {
            if (world.Maps.TryGetValue(new($"map-{map}"), out var definition))
                PrivateFieldGuidance.AddRules(rules, definition, [700, .. required], [999, .. forbidden],
                    goal, destination, next, area, null);
        }

        foreach (var (map, next, area) in new (int, string, OriginalMapTraversalArea?)[]
        {
            (2, "pacalon-leave-south", null), (36, "pacalon-castle-return", null),
            (78, "rain-road-north", null), (70, "rain-return-north", null),
            (72, "rain-return-east", null), (15, "tristan-return-south", null),
            (74, "cross-moun-west", EastOfMoun), (74, "follow-moun-west-road", WestOfMoun),
            (31, "leave-moun-west", null), (39, "moun-upstairs", null),
        })
        {
            int[] localPending = map is 31 or 39 ? [433] : [];
            Add(map, [533, 830], [534, .. localPending], "travel-to-nazca", "nazca", next, area);
            string goal = boarding ? "board-nazca" : "travel-to-nazca";
            if (cockpit && map is 31 or 39)
            {
                Add(map, [534, 836], localPending, goal, "nazca", next);
                Add(map, [534], [836, 830, .. localPending], "seek-ship-expert", "moun",
                    map == 31 ? "moun-basement" : "moun-survivors");
                Add(map, [534, 830], [836, .. localPending], "seek-ship-expert", "moun",
                    map == 31 ? "ask-below-moun" : "ask-ancient-soldier");
            }
            else Add(map, [534], localPending, goal, "nazca", next, area);
        }

        // Here the site is visible even if the party bypassed Moun's underground scene.
        Add(75, [434, 484], [], "return-to-nazca-fight", "nazca", "enter-nazca-site", NazcaSiteRoad);
        Add(75, [434], [484], "explore-nazca-site", "nazca", "enter-nazca-site", NazcaSiteRoad);
        Add(75, [], [434, 534], "explore-nazca-site", "nazca", "enter-nazca-site", NazcaSiteRoad);
        Add(75, [534], [434], boarding ? "board-nazca" : "explore-nazca-site", "nazca",
            "enter-nazca-site", NazcaSiteRoad);
        Add(55, [], [534], "explore-nazca-site", "nazca", "explore-site");
        Add(55, [534], [], boarding ? "board-nazca" : "explore-nazca-site", "nazca",
            boarding ? "board-northwest" : "explore-site");
        if (!boarding) return true;

        if (cockpit)
        {
            Add(37, [534, 836], [], "launch-nazca", "nazca-ship", "use-orb-at-cockpit");
            Add(37, [534], [836], "seek-ship-expert", "moun", "leave-ship-for-moun");
        }
        else Add(37, [534], [], "explore-nazca-ship", "nazca-ship", "explore-cabin");

        if (HasProgram(world, "cs-5fabc") && HasProgram(world, "cs-5e346") &&
            world.Maps[new("map-37")].Setups.Values.Any(s => s.Events.Any(e => e.Kind == ExplorationEventKind.Warp &&
                e.DestinationMap == new MapId("map-55") && e.Unavailable is null)))
            BindAfterCrash(world, rules, grans);
        return true;
    }

    private static void BindAfterCrash(ExplorationDefinition world, List<FieldGuidanceRule> rules, bool grans)
    {
        // F436/440/442/443 are armed by the crash itself. A reached later battle intro
        // or victory (including a retreat to an earlier refuge) retires this chapter.
        int[] later = [486, 487, 488, 536, 537, 538, 921, .. PrivateGransRoadGuidance.LaterHistory];
        void Add(int map, int[] required, int[] forbidden, string goal, string destination, string next,
            OriginalMapTraversalArea? area = null) =>
            PrivateFieldGuidance.AddRules(rules, world.Maps[new($"map-{map}")], [700, 999, .. required],
                [.. later, .. forbidden], goal, destination, next, area, null);

        Add(37, [], [257, 535, 910], "leave-crashed-ship", "nazca-ship", "check-crew-or-exit");
        Add(37, [257], [535, 910], "leave-crashed-ship", "nazca-ship", "take-cabin-exit");

        bool dojo = HasWarp(world, 75, 45) && HasWarp(world, 45, 75);
        bool road = HasWarp(world, 75, 76, MapLoadMode.ScrollHorizontal) &&
            HasBattle(world, 76, "battle-35") && HasProgram(world, "map76-defaultzoneevent") &&
            HasProgram(world, "bbcs-35");
        bool town = road && HasWarp(world, 76, 38) && HasWarp(world, 38, 76) &&
            HasProgram(world, "cs-5dd9c");

        void Road(int map, string next, OriginalMapTraversalArea? area = null)
        {
            Add(map, [], [535], road ? "follow-grans-road" : "explore-crash-site", "western-road", next, area);
            if (town && !grans) Add(map, [535], [910], "visit-roft", "roft", next, area);
        }
        if (road)
            Road(75, dojo ? "west-road-or-dojo" : "continue-west", CrashSiteRoad);
        else if (dojo)
            Road(75, "visit-dojo", CrashSiteRoad);
        if (dojo)
        {
            Road(45, road ? "dojo-priest-or-west" : "dojo-priest-or-exit", new(0, 0, 31, 48));
            Road(45, "dojo-inner-passage", new(0, 49, 17, 63));
        }
        if (!road) return;
        Add(76, [], [535], "follow-grans-road", "western-road", "follow-roft-road");
        if (!town) return;
        if (!grans) Add(76, [535], [910], "visit-roft", "roft", "enter-roft");
        var roft = world.Maps[new("map-38")];
        foreach (var area in roft.Traversal.ActiveAreas)
            Add(38, [], grans ? [535] : [], "explore-roft", "roft",
                area.Contains(new(14, 30)) ? "roft-services-exit" : "roft-room-return", area);
    }

    private static bool HasWarp(ExplorationDefinition world, int from, int to, MapLoadMode mode = MapLoadMode.Rebuild) =>
        world.Maps.ContainsKey(new($"map-{to}")) && world.Maps.TryGetValue(new($"map-{from}"), out var map) &&
        map.Events.Any(e => e.Kind == ExplorationEventKind.Warp && e.Unavailable is null &&
            e.DestinationMap == new MapId($"map-{to}") && e.LoadMode == mode);

    private static bool HasProgram(ExplorationDefinition world, string id) =>
        world.Programs.TryGetValue(id, out var program) && program.Instructions[0] is not UnsupportedInstruction;

    private static bool HasBattle(ExplorationDefinition world, int map, string encounter) =>
        world.Maps[new($"map-{map}")].Battles.Any(b => b.Encounter == encounter && !b.Unavailable);
}
