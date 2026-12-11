using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Content.Scenarios;

internal static class PrivatePostVoyageGuidance
{
    // Admitted travel and return maps shared with the journey through Pacalon.
    private static readonly int[] TravelMaps =
    [
        2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27,
        30, 32, 33, 34, 36, 40, 41, 42, 43, 44, 46, 48, 49, 50, 51, 52, 57, 58, 60, 61, 62, 66, 67, 68,
        69, 70, 71, 72, 73,
    ];

    // Only lasting disclosures or handoffs that supersede earlier goals belong here.
    // Local or independent branches (Ribble welcome, the early shrine visit, Battle19,
    // the Cannon/audience order and the cliff approach battle) are predicates within a phase.
    private static readonly int[] Boundaries =
    [
        700, 458, 508, 707, 701, 702, 509, 510, 511, 512, 720, 721, 722, 799, 513, 716, 516,
        515, 152, 731, 147, 725, 518, 520, 751, 521, 774, 777, 522, 212, 779, 523, 783, 784, 750, 525, 526, 527, 528, 529,
    ];

    internal static void Bind(ExplorationDefinition world, List<FieldGuidanceRule> rules)
    {
        BindMounApproach(world, rules);
        BindShrine(world, rules);
        BindRainReturns(world, rules);
        bool Admits(int map) => world.Maps.ContainsKey(new($"map-{map}"));

        void Guide(int reached, int target, string goal, string destination, string? detail = null,
            int[]? required = null, int[]? forbidden = null, int? companion = null, int[]? maps = null)
        {
            if (!Admits(target)) return;
            var later = Boundaries.Skip(Array.IndexOf(Boundaries, reached) + 1);
            int[] needs = [.. new[] { 700, reached }.Distinct(), .. required ?? []];
            int[] excludes = [.. later, 431, 530, 531, 532, 533, 534, 999, .. forbidden ?? []];
            foreach (int map in maps ?? TravelMaps)
                if (world.Maps.TryGetValue(new($"map-{map}"), out var definition))
                    PrivateFieldGuidance.AddRules(rules, definition, needs, excludes, goal, destination, detail, null, companion);
        }

        Guide(700, 14, "help-ship-crew", "damaged-ship", "bring-plank", maps: [14]);
        Guide(458, 14, "rescue-worker", "north-cliff", "retry-deck", maps: [14, 72, 73]);

        // Founding and the year-later assembly own the F508 to F707 handoff.
        Guide(707, 6, "visit-new-town", "new-granseal");
        Guide(701, 7, "peter-audience", "new-castle", companion: 7);
        Guide(702, 69, "travel-with-peter", "eastern-parmecia", companion: 7);
        Guide(509, 70, "travel-with-peter", "eastern-parmecia", companion: 7);
        Guide(510, 48, "cross-dark-caves", "dark-caves");
        Guide(511, 13, "continue-to-mountain", "mount-volcano");
        Guide(512, 10, "seek-bedoe-king", "bedoe");
        Guide(720, 10, "seek-bedoe-king", "bedoe");
        Guide(721, 11, "see-volcanon", "volcanon-shrine");
        Guide(722, 10, "return-bedoe-king", "bedoe");
        Guide(799, 13, "seek-raft", "polca");
        Guide(513, 13, "seek-raft", "polca", "talk-raft-mayor");
        Guide(716, 49, "travel-downriver", "parmecia-river");
        Guide(516, 70, "explore-southern-shore", "hassan", forbidden: [514, 729]);
        Guide(516, 62, "visit-east-shrine", "east-shrine", "speak-grandfather", required: [514], forbidden: [729]);
        Guide(516, 61, "open-ancient-hall", "ancient-hall", required: [729]);
        Guide(515, 50, "search-ancient-hall", "ancient-hall");
        Guide(152, 8, "open-ribble-tree", "ribble", "use-panel-tree");
        Guide(731, 50, "search-tree-chamber", "ribble");
        Guide(147, 9, "seek-sword-advice", "hassan", "show-sword", forbidden: [727]);
        Guide(147, 9, "seek-sword-advice", "hassan", "revisit-rohde-offer", required: [727]);
        Guide(725, 12, "seek-caravan", "taros-shrine", "prepare-taros");
        Guide(518, 67, "head-for-creed", "devils-tail", "cross-dry-riverbed");
        Guide(520, 32, "open-fairy-cave", "fairy-cave", "bring-elric-to-rock", companion: 13);
        Guide(751, 33, "head-for-creed", "creed-mansion");
        Guide(521, 33, "meet-creed", "creed-mansion");
        Guide(774, 22, "find-way-in-mansion", "creed-mansion");
        Guide(777, 22, "cross-chessboard", "desktop-kingdom");
        Guide(522, 22, "claim-desktop-reward", "desktop-kingdom", "hear-desktop-king", forbidden: [778]);
        Guide(522, 22, "claim-desktop-reward", "desktop-kingdom", required: [778]);
        Guide(212, 26, "reach-floor-world", "desktop-ledge", "use-balloon-ledge");
        Guide(779, 27, "cross-floor-world", "floor-world");
        Guide(523, 33, "return-full-size", "creed-mansion");
        Guide(783, 34, "consult-evil-spirit", "evil-spirit-shrine");
        Guide(784, 33, "prepare-creed-departure", "creed-mansion", forbidden: [786, 760, 761, 804]);
        Guide(784, 30, "help-dwarves", "dwarven-mine", required: [786], forbidden: [760, 761, 804]);
        Guide(784, 30, "collect-cannon", "dwarven-mine", "retry-dwarf-gift", required: [760], forbidden: [761, 804]);
        Guide(784, 7, "report-elis", "new-castle", required: [761], forbidden: [805, 804]);
        Guide(784, 6, "prepare-north", "new-granseal", "show-cannon-inventor", required: [761, 805], forbidden: [804]);
        Guide(784, 72, "open-north-cliff", "north-cliff", "bring-cliff-supplies", required: [804]);
        Guide(750, 48, "cross-north-cave", "north-cave");
        Guide(525, 72, "go-northeast", "northern-parmecia");

        // Executable edges distinguish the northern journey from earlier selections.
        bool Connects(int from, int to) => world.Maps.TryGetValue(new($"map-{from}"), out var map) &&
            Admits(to) && map.Events.Any(e => e.Kind == ExplorationEventKind.Warp &&
                e.DestinationMap == new MapId($"map-{to}") && e.Unavailable is null);
        bool northRoad = Connects(71, 74);
        int[] arrivedPacalon = [2, 36];
        Guide(526, 2, "go-pacalon", "pacalon", companion: 19,
            maps: TravelMaps.Except(arrivedPacalon).ToArray());
        if (!northRoad)
        {
            Guide(526, 36, "explore-pacalon", "pacalon", maps: arrivedPacalon);
            return;
        }

        Guide(526, 74, "find-north-road", "northern-parmecia", maps: [.. arrivedPacalon, 74]);
        int[] northernTravel = [.. TravelMaps, 74, 47];
        bool bridge = Connects(74, 47);
        bool tristan = Connects(74, 15) && Connects(15, 35);
        bool shrine = tristan && Connects(35, 0);
        bool interior = Connects(0, 1);
        if (!bridge)
            Guide(527, 74, "explore-northern-road", "northern-parmecia", "north-road-boundary", maps: northernTravel);
        else
            Guide(527, 47, "cross-northern-bridge", "northern-bridge", maps: northernTravel);
        if (!tristan)
        {
            if (bridge)
                Guide(528, 47, "explore-northern-road", "northern-parmecia", "tristan-route-boundary", maps: northernTravel);
            return;
        }

        Guide(528, 15, "go-tristan", "tristan", maps: northernTravel);

        // Arrival in Tristan is meaningful. Its connected town and cave rooms share one
        // investigation task until the party actually reaches or learns about the shrine.
        foreach (int reached in new[] { 527, 528 })
            Guide(reached, 35, "explore-tristan", "tristan", maps: [15, 35]);
        if (!shrine) return;

        string opened = interior ? "enter-mitula-shrine" : "reached-shrine-gate";
        string? endpoint = interior ? null : "shrine-boundary-revisit";
        foreach (int reached in new[] { 527, 528 })
        {
            Guide(reached, 0, "reach-shrine-gate", "mitula-shrine", forbidden: [801, 840], maps: [0]);
            Guide(reached, 0, "reach-shrine-gate", "mitula-shrine", "route-unavailable",
                required: [801], forbidden: [840], maps: [0]);
            Guide(reached, 0, opened, "mitula-shrine", endpoint, required: [840], maps: [0]);
        }

        int[] shrineJourney = [.. northernTravel, 15, 35, 0];
        // F801 is a return latch; F840 independently controls admission to the interior.
        Guide(529, 0, "reach-shrine-gate", "mitula-shrine", forbidden: [801, 840], maps: shrineJourney);
        Guide(529, 0, "reach-shrine-gate", "mitula-shrine", "route-unavailable",
            required: [801], forbidden: [840], maps: shrineJourney);
        Guide(529, 0, opened, "mitula-shrine", endpoint, required: [840], maps: shrineJourney);
    }

    private static void BindRainReturns(ExplorationDefinition world, List<FieldGuidanceRule> rules)
    {
        // A flag alone does not admit a return capability in an older content package.
        bool AdmitsReturn(int id) => world.Maps.TryGetValue(new($"map-{id}"), out var map) &&
            map.Setups.ContainsKey(new($"ms-map{id}-flag530"));
        void Add(int id, string goal, string destination)
        {
            if (world.Maps.TryGetValue(new($"map-{id}"), out var map))
                PrivateFieldGuidance.AddRules(rules, map, [700, 530],
                    [431, 531, 532, 533, 534, 999], goal, destination, null, null, null);
        }
        if (AdmitsReturn(15))
            foreach (int id in new[] { 15, 35, 0 })
                Add(id, "explore-rain-tristan", "tristan");

        if (AdmitsReturn(2) && AdmitsReturn(36) && !BindPacalonReturn(world, rules))
            foreach (int id in new[] { 2, 36 })
                Add(id, "explore-rain-pacalon", "pacalon");
    }

    private static bool BindPacalonReturn(ExplorationDefinition world, List<FieldGuidanceRule> rules)
    {
        if (world.Maps[new("map-2")].Battle is not { Encounter: "battle-31", Unavailable: false } ||
            !world.Programs.ContainsKey("map36-212-entityevent0") || !world.Programs.ContainsKey("bbcs-31")) return false;
        bool approach = AdmitsMounApproach(world);
        foreach (int id in new[] { 2, 36 })
        {
            var map = world.Maps[new($"map-{id}")];
            void Add(int[] required, int[] forbidden, string goal) =>
                PrivateFieldGuidance.AddRules(rules, map, [700, 530, .. required],
                    [532, 533, 534, 999, .. forbidden], goal, "pacalon", null, null, null);
            Add([], [431, 531, 811, 22], "hear-frayja-request");
            Add([431], [], "pacalon-encounter");
            Add([531], approach ? [431, 811] : [431], "explore-rain-pacalon");
            Add([811], [431, 531], "explore-rain-pacalon");
            // A supplied joined flag hides the original offer actor.
            Add([22], [431, 531, 811], "explore-rain-pacalon");
        }
        return true;
    }

    private static bool AdmitsMounApproach(ExplorationDefinition world) =>
        world.Maps.ContainsKey(new("map-78")) && world.Maps.TryGetValue(new("map-74"), out var field) &&
        field.Battles.Any(route => route is { Encounter: "battle-32", Unavailable: false }) &&
        world.Programs.ContainsKey("rbcs-battle32") && world.Programs.ContainsKey("abcs-battle32");

    private static void BindMounApproach(ExplorationDefinition world, List<FieldGuidanceRule> rules)
    {
        if (!AdmitsMounApproach(world)) return;
        bool chapter = world.Maps.TryGetValue(new("map-31"), out var town) &&
            world.Maps.ContainsKey(new("map-39")) &&
            town.Battles.Any(route => route is { Encounter: "battle-33", Unavailable: false }) &&
            world.Programs.ContainsKey("bbcs-33") && world.Programs.ContainsKey("abcs-battle33") &&
            world.Maps[new("map-74")].Events.Any(e => e.Kind == ExplorationEventKind.Warp &&
                e.DestinationMap == new MapId("map-31") && e.Unavailable is null);
        bool grans = chapter && PrivateGransRoadGuidance.Bind(world, rules);
        bool nazca = chapter && PrivateNazcaGuidance.Bind(world, rules, grans);
        foreach (int id in new[] { 2, 36, 78, 74, 70, 72, 15 })
        {
            if (!world.Maps.TryGetValue(new($"map-{id}"), out var map)) continue;
            PrivateFieldGuidance.AddRules(rules, map, [700,530,531,811], [431,532,533,534,999],
                "follow-frayja-road", "moun-approach", null, null, null);
            void Approach(int[] required, int[] forbidden) =>
                PrivateFieldGuidance.AddRules(rules, map, [700,530,532, .. required], [999, .. forbidden],
                    chapter ? "visit-moun" : "explore-moun-approach", chapter ? "moun" : "moun-approach",
                    chapter ? null : "moun-approach-boundary", null, null);
            if (nazca)
            {
                Approach([], [533,534]);
                Approach([533], [830,534]);
            }
            else Approach([], []);
        }
        if (!chapter) return;
        foreach (int id in new[] { 31, 39 })
        {
            var map = world.Maps[new($"map-{id}")];
            void Add(int[] required, int[] forbidden, string goal) =>
                PrivateFieldGuidance.AddRules(rules, map, [700, .. required], [999, .. forbidden],
                    goal, "moun", null, null, null);
            Add([433], [], "free-moun");
            Add([], nazca ? [433,533,534] : [433,533], "visit-moun");
            Add([533], nazca ? [433,830,534] : [433,830], "explore-moun");
            if (!nazca) Add([533,830], [433], "explore-moun");
        }
    }

    private static void BindShrine(ExplorationDefinition world, List<FieldGuidanceRule> rules)
    {
        if (!world.Maps.TryGetValue(new("map-1"), out var map) ||
            !world.Programs.ContainsKey("abcs-battle30") || !world.Programs.ContainsKey("cs-5e772")) return;
        PrivateFieldGuidance.AddRules(rules, map, [700],
            [430, 431, 531, 532, 533, 534, 999], "explore-mitula-shrine", "mitula-shrine", null, null, null);
    }
}
