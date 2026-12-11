using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Content.Scenarios;

// Finite modern disclosure rules for the admitted opening through departure.
internal static class PrivateFieldGuidance
{
    private static readonly int[] TravelMaps = [3, 19, 20, 21, 40, 57, 66, 5, 43, 17, 16, 18, 60, 58];
    private static readonly int[] AfterOpening = [501, 502, 612, 504, 505, 506, 507];
    private static readonly int[] AfterTower = [502, 612, 504, 505, 506, 507];
    private static readonly int[] AfterCommission = [612, 504, 505, 506, 507];

    internal static IReadOnlyList<FieldGuidanceRule> Bind(ExplorationDefinition world)
    {
        if (world.Provenance is null || !world.Maps.TryGetValue(new("map-3"), out var home) ||
            !world.Maps.TryGetValue(new("map-5"), out var town) || !world.Maps.TryGetValue(new("map-66"), out var field)) return [];
        if (home.Setup?.DefaultSetup.Value != "ms-map3" || town.Setup?.DefaultSetup.Value != "ms-map5" ||
            field.Setup?.DefaultSetup.Value != "ms-map66") return [];
        var rules = new List<FieldGuidanceRule>();

        void Add(int map, int[] required, int[] forbidden, string goal, string destination,
            string? detail = null, OriginalMapTraversalArea? area = null, int? companion = null)
        {
            if (!world.Maps.TryGetValue(new($"map-{map}"), out var content)) return;
            AddRules(rules, content, required, forbidden.Concat([700, 999, .. PrivateForceSwordGuidance.LaterHistory]).Distinct().ToArray(),
                goal, destination, detail, area, companion);
        }
        void Travel(int[] required, int[] forbidden, string goal, string destination, string? detail = null)
        {
            foreach (int map in TravelMaps) Add(map, required, forbidden, goal, destination, detail);
        }

        // Only reached disclosures establish the school, castle and messenger tasks.
        int[] opening = [603, .. AfterOpening];
        Add(3, [], [601, 602, .. opening], "start-day", "home");
        Add(3, [601], [602, .. opening], "attend-school", "school");
        Add(3, [602], opening, "join-lesson", "school");

        Travel([603], [605, 608, 401, .. AfterOpening], "visit-castle", "granseal-castle");
        Travel([603, 605], [608, 401, .. AfterOpening], "join-astral", "castle-hall");
        Travel([603, 605, 608], [401, .. AfterOpening], "follow-astral", "ancient-tower");
        Travel([603, 605, 608, 401], AfterOpening, "enter-tower", "ancient-tower");

        Travel([501], [609, 610, .. AfterTower], "return-king", "royal-quarters");
        Travel([501, 609], [610, .. AfterTower], "hear-commission", "castle-hall");
        Travel([610], [502, 72, .. AfterCommission], "fetch-hawel", "yeel-area");
        Travel([502, 610], [72, 4, .. AfterCommission], "find-hawel", "yeel-area");

        // F72 is the completed guide caller; the route can still be unavailable on Map66.
        foreach (int map in TravelMaps.Where(id => id != 66))
            Add(map, [72], [4, .. AfterCommission], "visit-hawel", "hawel-outside-yeel", companion: 4);
        Add(66, [72], [4, 503, .. AfterCommission], "visit-hawel", "hawel-outside-yeel", "route-unavailable", companion: 4);
        Add(66, [72, 503], [4, .. AfterCommission], "visit-hawel", "hawel-outside-yeel", companion: 4);

        // Last house line834 names the Ancient Shrine, without revealing the ambush.
        Travel([4, 612], [504, 505, 506, 507], "ancient-shrine-goal", "ancient-shrine");

        int[] captivityEnd = [505, 506, 507];
        foreach (int map in TravelMaps.Where(id => id != 17))
            Add(map, [504], captivityEnd, "escape-galam", "galam-exit");
        Add(17, [504], [661, 662, 73, .. captivityEnd], "leave-cells", "prison-cells");
        Add(17, [504, 661], [662, 73, .. captivityEnd], "escape-galam", "galam-exit");
        Add(17, [504, 662], [73, .. captivityEnd], "escape-galam", "galam-exit", "use-shortcut");
        foreach (var area in new OriginalMapTraversalArea[]
        {
            new(0, 14, 31, 30), new(26, 0, 37, 12), new(38, 0, 62, 12),
            new(0, 0, 25, 10), new(38, 26, 55, 35),
        })
            Add(17, [504, 73], captivityEnd, "escape-galam", "galam-exit", area: area);

        Travel([505], [506, 457, 507], "return-granseal", "granseal");
        Travel([506], [620, 621, 457, 507], "check-castle", "granseal-castle");
        // The royal follower is unnecessary after a paid return.
        Travel([620], [621, 457, 507], "rescue-at-tower", "ancient-tower");
        Travel([621], [457, 507], "rescue-at-tower", "ancient-tower");
        Travel([457], [507], "rescue-at-tower", "ancient-tower");

        // F74/640 describe the reached first-victory aftermath. Boarding clears F74.
        Travel([507, 74, 640], [622, 624], "return-from-tower", "granseal-castle");
        Travel([507, 74, 640, 622], [624], "escape-earthquake", "granseal");
        Travel([507, 74, 640, 624], [], "reach-docks", "granseal-docks");
        Add(4, [507, 74, 640, 624], [], "reach-docks", "granseal-docks");
        Add(44, [507, 74, 640, 624], [], "board-ship", "granseal-docks", "dock-man");
        PrivatePostVoyageGuidance.Bind(world, rules);
        PrivateEndingGuidance.Bind(world, rules);
        return rules.AsReadOnly();
    }

    internal static void AddRules(List<FieldGuidanceRule> rules, ExplorationMapDefinition map,
        int[] required, int[] forbidden, string goal, string destination, string? detail,
        OriginalMapTraversalArea? area, int? companion, (byte Item, bool Present)? heldItem = null)
    {
        var setups = map.Setup is null ? new MapSetupId?[] { null } :
            new MapSetupId?[] { map.Setup.DefaultSetup }.Concat(map.Setups.Keys.Select(id => (MapSetupId?)id));
        var needs = Array.AsReadOnly(required);
        var excludes = Array.AsReadOnly(forbidden);
        foreach (var setup in setups)
            rules.Add(new(map.Map, setup, needs, excludes, null, "guidance." + goal, companion,
                "guidance." + destination, detail is null ? null : "guidance." + detail, area, heldItem));
    }
}
