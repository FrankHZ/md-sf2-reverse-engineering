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

        void Add(int map, int[] required, int[] forbidden, string goal, string destination,
            OriginalMapTraversalArea? area = null, string? detail = null, (byte, bool)? item = null)
        {
            if (world.Maps.TryGetValue(new($"map-{map}"), out var definition))
                PrivateFieldGuidance.AddRules(rules, definition, [700, .. required], [999, .. forbidden],
                    goal, destination, detail, area, null, item);
        }

        string board = boarding ? "board-nazca" : "travel-to-nazca";
        void AfterBattle(int map, OriginalMapTraversalArea? area = null, int[]? blocked = null)
        {
            int[] forbidden = blocked ?? [];
            if (cockpit)
            {
                Add(map, [534], [836, .. forbidden], "seek-ship-expert", "moun", area);
                Add(map, [534, 836], forbidden, board, "nazca", area);
            }
            else Add(map, [534], forbidden, board, "nazca", area);
        }
        foreach (var (map, area) in new (int, OriginalMapTraversalArea?)[]
        {
            (2, null), (36, null), (78, null), (70, null), (72, null), (15, null),
            (74, EastOfMoun), (74, WestOfMoun), (31, null), (39, null),
        })
        {
            int[] localPending = map is 31 or 39 ? [433] : [];
            Add(map, [533, 830], [484, 534, .. localPending], "travel-to-nazca", "nazca", area);
            Add(map, [533, 830, 484], [534, .. localPending], "return-to-nazca-fight", "nazca", area);
            AfterBattle(map, area, localPending);
        }

        // The site can be reached without Moun's underground scene. Only a reached
        // encounter can establish a retry, and a completed fight retires that retry.
        Add(75, [434, 484], [534], "return-to-nazca-fight", "nazca", NazcaSiteRoad);
        Add(75, [], [434, 534], "explore-nazca-site", "nazca", NazcaSiteRoad);
        Add(75, [434], [484, 534], "explore-nazca-site", "nazca", NazcaSiteRoad);
        Add(55, [], [434, 534], "explore-nazca-site", "nazca");
        Add(55, [434], [484, 534], "explore-nazca-site", "nazca");
        Add(55, [434, 484], [534], "return-to-nazca-fight", "nazca");
        AfterBattle(75, NazcaSiteRoad);
        AfterBattle(55);
        if (!boarding) return true;

        if (cockpit)
        {
            Add(37, [534, 836], [], "launch-nazca", "nazca-ship", detail: "use-orb-at-cockpit", item: (113, true));
            Add(37, [534, 836], [], "launch-nazca", "nazca-ship", item: (113, false));
            Add(37, [534], [836], "seek-ship-expert", "moun");
        }
        else Add(37, [534], [], "explore-nazca-ship", "nazca-ship");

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
        void Add(int map, int[] required, int[] forbidden, string goal, string destination,
            OriginalMapTraversalArea? area = null) =>
            PrivateFieldGuidance.AddRules(rules, world.Maps[new($"map-{map}")], [700, 999, .. required],
                [.. later, .. forbidden], goal, destination, null, area, null);

        Add(37, [], [535, 910], "leave-crashed-ship", "nazca-ship");

        bool dojo = HasWarp(world, 75, 45) && HasWarp(world, 45, 75);
        bool road = HasWarp(world, 75, 76, MapLoadMode.ScrollHorizontal) &&
            HasBattle(world, 76, "battle-35") && HasProgram(world, "map76-defaultzoneevent") &&
            HasProgram(world, "bbcs-35");
        bool town = road && HasWarp(world, 76, 38) && HasWarp(world, 38, 76) &&
            HasProgram(world, "cs-5dd9c");

        void Road(int map, OriginalMapTraversalArea? area = null)
        {
            Add(map, [], [535], road ? "follow-grans-road" : "explore-crash-site", "western-road", area);
            if (town && !grans) Add(map, [535], [910], "visit-roft", "roft", area);
        }
        if (road || dojo) Road(75, CrashSiteRoad);
        if (dojo) Road(45);
        if (!road) return;
        Road(76);
        if (!town) return;

        // An optional Roft visit keeps the western objective while the road task is pending.
        Add(38, [], [535], "follow-grans-road", "western-road");
        if (!grans) Add(38, [535], [], "explore-roft", "roft");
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
