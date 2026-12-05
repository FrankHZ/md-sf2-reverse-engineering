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

    private static readonly OriginalMapTraversalArea UpperDeck = new(0, 0, 34, 41);
    private static readonly OriginalMapTraversalArea BelowDeck = new(35, 0, 55, 39);
    private static readonly OriginalMapTraversalArea WesternCave = new(0, 0, 26, 31);
    private static readonly OriginalMapTraversalArea NorthernCave = new(28, 0, 59, 31);

    private sealed record LocalStep(int Map, string Next, int? Flag = null, bool Value = true,
        OriginalMapTraversalArea? Area = null);

    internal static void Bind(ExplorationDefinition world, List<FieldGuidanceRule> rules)
    {
        BindMounApproach(world, rules);
        BindShrine(world, rules);
        BindRainReturns(world, rules);
        bool Admits(int map) => world.Maps.ContainsKey(new($"map-{map}"));

        void Guide(int reached, int target, string goal, string destination, string elsewhere,
            LocalStep[]? steps = null, int[]? required = null, int[]? forbidden = null,
            int? companion = null, int[]? maps = null)
        {
            if (!Admits(target)) return;
            var later = Boundaries.Skip(Array.IndexOf(Boundaries, reached) + 1);
            int[] needs = [.. new[] { 700, reached }.Distinct(), .. required ?? []];
            int[] excludes = [.. later, 431, 530, 531, 532, 533, 534, 999, .. forbidden ?? []];
            foreach (int map in maps ?? TravelMaps)
            {
                if (!world.Maps.TryGetValue(new($"map-{map}"), out var definition)) continue;
                var local = (steps ?? []).Where(step => step.Map == map).ToArray();
                if (local.Length == 0)
                {
                    PrivateFieldGuidance.AddRules(rules, definition, needs, excludes, goal, destination, elsewhere, null, companion);
                    continue;
                }

                foreach (var step in local)
                {
                    int[] stepNeeds = step.Flag is { } needed && step.Value ? [.. needs, needed] : needs;
                    int[] stepExcludes = step.Flag is { } blocked && !step.Value ? [.. excludes, blocked] : excludes;
                    PrivateFieldGuidance.AddRules(rules, definition, stepNeeds, stepExcludes, goal, destination,
                        step.Next, step.Area, companion);
                }
            }
        }

        Guide(700, 14, "help-ship-crew", "damaged-ship", "bring-plank",
            [new(14, "bring-plank", Area: BelowDeck), new(14, "approach-deck", Area: UpperDeck)], maps: [14]);
        Guide(458, 14, "rescue-worker", "north-cliff", "return-ship",
            [new(14, "take-ship-stairs", Area: BelowDeck), new(14, "retry-deck", Area: UpperDeck)], maps: [14, 72, 73]);

        // Founding and the year-later assembly own the otherwise uncovered F508 to F707 handoff.
        Guide(707, 6, "visit-new-town", "new-granseal", "return-new-town",
            [new(7, "leave-castle-south"), new(6, "find-town-crowd"), new(46, "leave-tactical-base")]);
        Guide(701, 7, "peter-audience", "new-castle", "return-new-castle",
            [new(6, "new-castle-north"), new(7, "approach-new-throne"), new(46, "leave-tactical-base")], companion: 7);
        Guide(702, 69, "travel-with-peter", "eastern-parmecia", "travel-east",
            [new(6, "leave-new-town"), new(7, "leave-castle-south"), new(46, "leave-tactical-base"),
             new(73, "follow-east-road"), new(72, "follow-south-road")], companion: 7);
        Guide(509, 70, "travel-with-peter", "eastern-parmecia", "travel-east",
            [new(8, "ask-ribble-mayor", 708, false), new(8, "leave-ribble-eastbound", 708),
             new(69, "ribble-or-east"), new(6, "leave-new-town")], companion: 7);
        Guide(510, 48, "cross-dark-caves", "dark-caves", "return-cave-road",
            [new(8, "leave-ribble-northbound"), new(70, "follow-north-road"), new(71, "follow-west-road"),
             new(72, "enter-dark-caves"), new(48, "follow-cave-passage", Area: WesternCave),
             new(48, "return-cave-road", Area: NorthernCave)]);
        Guide(511, 13, "continue-to-mountain", "mount-volcano", "head-for-polca",
            [new(48, "leave-dark-caves", Area: WesternCave), new(48, "head-for-polca", Area: NorthernCave),
             new(13, "leave-polca-east"), new(52, "climb-mountain")]);
        Guide(512, 10, "seek-bedoe-king", "bedoe", "head-for-bedoe",
            [new(10, "climb-throne-tiers"), new(52, "enter-bedoe"), new(13, "leave-polca-east")]);
        Guide(720, 10, "seek-bedoe-king", "bedoe", "head-for-bedoe",
            [new(10, "seek-king-audience"), new(52, "enter-bedoe")]);
        Guide(721, 11, "see-volcanon", "volcanon-shrine", "head-for-bedoe",
            [new(10, "follow-shrine-invitation"), new(11, "approach-volcanon-altar"), new(52, "enter-bedoe")]);
        Guide(722, 10, "return-bedoe-king", "bedoe", "head-for-bedoe",
            [new(10, "speak-bedoe-king"), new(11, "leave-volcanon"), new(52, "enter-bedoe")]);
        Guide(799, 13, "seek-raft", "polca", "head-for-polca",
            [new(10, "leave-bedoe-south"), new(11, "leave-volcanon"), new(52, "return-polca-west"),
             new(13, "find-polca-people")]);
        Guide(513, 13, "seek-raft", "polca", "head-for-polca",
            [new(13, "talk-raft-mayor"), new(10, "leave-bedoe-south"), new(52, "return-polca-west")]);
        Guide(716, 49, "travel-downriver", "parmecia-river", "return-raft",
            [new(13, "polca-oddler-south", 718, false), new(13, "leave-polca-south", 718),
             new(72, "board-parked-raft"), new(69, "sail-south"), new(49, "sail-south")]);
        Guide(516, 70, "explore-southern-shore", "hassan", "return-hassan",
            [new(49, "land-near-hassan"), new(69, "hassan-or-strait"), new(9, "take-eastern-strait"),
             new(70, "cross-desert"), new(13, "leave-polca-south"), new(72, "board-parked-raft")],
            forbidden: [514, 729]);
        Guide(516, 62, "visit-east-shrine", "east-shrine", "return-east-shrine",
            [new(70, "enter-east-shrine"), new(62, "speak-grandfather"), new(9, "take-eastern-strait")],
            required: [514], forbidden: [729]);
        Guide(516, 61, "open-ancient-hall", "ancient-hall", "return-hall-gate",
            [new(62, "leave-east-shrine"), new(69, "reach-hall-gate"), new(61, "approach-hall-gate", 730, false),
             new(61, "enter-ancient-hall", 730)], required: [729]);
        Guide(515, 50, "search-ancient-hall", "ancient-hall", "return-hall-gate",
            [new(50, "search-panel-chest", Area: new(0, 0, 31, 23)),
             new(50, "leave-ribble-chamber", Area: new(33, 0, 54, 24)), new(61, "enter-ancient-hall")]);
        Guide(152, 8, "open-ribble-tree", "ribble", "return-ribble",
            [new(8, "use-panel-tree"), new(50, "leave-panel-hall", Area: new(0, 0, 31, 23)),
             new(50, "leave-ribble-chamber", Area: new(33, 0, 54, 24))]);
        Guide(731, 50, "search-tree-chamber", "ribble", "return-ribble",
            [new(8, "enter-ribble-tree"), new(50, "leave-panel-hall", Area: new(0, 0, 31, 23)),
             new(50, "search-sword-chest", Area: new(33, 0, 54, 24))]);
        Guide(147, 9, "seek-sword-advice", "hassan", "return-hassan",
            [new(9, "show-sword", 727, false), new(9, "revisit-rohde-offer", 727),
             new(50, "leave-panel-hall", Area: new(0, 0, 31, 23)),
             new(50, "leave-ribble-chamber", Area: new(33, 0, 54, 24))]);
        Guide(725, 12, "seek-caravan", "taros-shrine", "head-taros",
            [new(9, "leave-hassan-west"), new(69, "follow-western-road"), new(68, "prepare-taros"),
             new(12, "prepare-taros")]);
        Guide(518, 67, "head-for-creed", "devils-tail", "reach-western-road",
            [new(12, "leave-taros"), new(9, "leave-hassan-west"), new(68, "cross-dry-riverbed", Area: new(51, 0, 63, 63)),
             new(68, "continue-devils-tail", Area: new(0, 0, 50, 63)), new(23, "leave-elven-village"), new(24, "leave-fairy-woods"),
             new(67, "investigate-pond-road"), new(51, "approach-pond-captive")]);
        Guide(520, 32, "open-fairy-cave", "fairy-cave", "return-pond-road",
            [new(51, "leave-pond-south"), new(67, "bring-elric-to-rock")], companion: 13);
        Guide(751, 33, "head-for-creed", "creed-mansion", "return-fairy-cave",
            [new(51, "leave-pond-south"), new(67, "cross-fairy-cave", Area: new(52, 0, 63, 63)),
             new(67, "continue-devils-tail", Area: new(0, 0, 51, 63)), new(32, "leave-fairy-cave-west")]);
        Guide(521, 33, "meet-creed", "creed-mansion", "reach-creed-mansion",
            [new(33, "approach-mansion-hall"), new(67, "enter-creed-mansion")]);
        Guide(774, 22, "find-way-in-mansion", "creed-mansion", "reach-creed-mansion",
            [new(33, "continue-mansion-hall"), new(22, "seek-desktop-king")]);
        Guide(777, 22, "cross-chessboard", "desktop-kingdom", "seek-desktop-king",
            [new(22, "approach-chessboard")]);
        Guide(522, 22, "claim-desktop-reward", "desktop-kingdom", "return-desktop",
            [new(22, "hear-desktop-king")], forbidden: [778]);
        Guide(522, 22, "claim-desktop-reward", "desktop-kingdom", "return-desktop",
            [new(22, "search-balloon-chest")], required: [778]);
        Guide(212, 26, "reach-floor-world", "desktop-ledge", "return-desktop",
            [new(22, "use-balloon-ledge")]);
        Guide(779, 27, "cross-floor-world", "floor-world", "return-burrow",
            [new(26, "head-burrow-door"), new(27, "enter-willard-burrow")]);
        Guide(523, 33, "return-full-size", "creed-mansion", "reach-creed-mansion",
            [new(27, "leave-burrow"), new(33, "meet-creed-upstairs")]);
        Guide(783, 34, "consult-evil-spirit", "evil-spirit-shrine", "return-creed-basement",
            [new(33, "take-creed-stairs"), new(34, "follow-shrine-passage")]);
        Guide(784, 33, "prepare-creed-departure", "creed-mansion", "reach-creed-mansion",
            [new(33, "speak-creed-fairy"), new(34, "leave-evil-shrine")], forbidden: [785, 786, 760, 761, 804]);
        Guide(784, 33, "prepare-creed-departure", "creed-mansion", "reach-creed-mansion",
            [new(33, "choose-creed-companion"), new(34, "leave-evil-shrine")], required: [785],
            forbidden: [787, 786, 760, 761, 804]);
        Guide(784, 33, "prepare-creed-departure", "creed-mansion", "reach-creed-mansion",
            [new(33, "leave-creed-south"), new(34, "leave-evil-shrine")], required: [785, 787],
            forbidden: [786, 760, 761, 804]);
        Guide(784, 30, "help-dwarves", "dwarven-mine", "head-for-dwarven-mine",
            [new(30, "approach-sick-dwarves"), new(67, "north-with-fairy"), new(33, "leave-creed-south")],
            required: [786], forbidden: [760, 761, 804]);
        Guide(784, 30, "collect-cannon", "dwarven-mine", "head-for-dwarven-mine",
            [new(30, "retry-dwarf-gift")], required: [760], forbidden: [761, 804]);
        Guide(784, 7, "report-elis", "new-castle", "return-new-castle",
            [new(6, "new-castle-north"), new(7, "approach-new-throne"), new(46, "leave-tactical-base"),
             new(30, "leave-dwarven-mine"), new(73, "enter-new-town")], required: [761], forbidden: [805, 804]);
        Guide(784, 6, "prepare-north", "new-granseal", "return-new-town",
            [new(6, "show-cannon-inventor"), new(7, "leave-castle-south"), new(46, "leave-tactical-base"),
             new(73, "enter-new-town")], required: [761, 805], forbidden: [804]);
        Guide(784, 72, "open-north-cliff", "north-cliff", "head-north-cliff",
            [new(6, "leave-new-town-south"), new(73, "follow-east-road"), new(72, "bring-cliff-supplies")],
            required: [804]);
        Guide(750, 48, "cross-north-cave", "north-cave", "return-north-cave",
            [new(72, "enter-open-north-cave"), new(48, "follow-cave-passage", Area: NorthernCave),
             new(48, "return-north-cave", Area: WesternCave)]);
        Guide(525, 72, "go-northeast", "northern-parmecia", "return-north-road",
            [new(48, "take-north-mouth", Area: NorthernCave), new(48, "return-north-road", Area: WesternCave),
             new(72, "ketto-or-east"), new(25, "leave-ketto-eastbound")]);
        // Route edges distinguish the formal northern journey from retained earlier selections.
        bool Connects(int from, int to) => world.Maps.TryGetValue(new($"map-{from}"), out var map) &&
            Admits(to) && map.Events.Any(e => e.Kind == ExplorationEventKind.Warp &&
                e.DestinationMap == new MapId($"map-{to}") && e.Unavailable is null);
        bool northRoad = Connects(71, 74);
        int[] travelToPacalon = TravelMaps.Where(map => map is not (2 or 36 or 71)).ToArray();
        Guide(526, 2, "go-pacalon", "pacalon", "return-pacalon",
            [new(72, "follow-east-road")], companion: 19, maps: travelToPacalon);
        Guide(526, 2, "go-pacalon", "pacalon", northRoad ? "pacalon-or-north" : "enter-pacalon",
            companion: 19, maps: [71]);
        if (!northRoad)
        {
            Guide(526, 36, "explore-pacalon", "pacalon", "pacalon-town-end",
                [new(36, "pacalon-castle-end")], maps: [2, 36]);
            return;
        }

        Guide(526, 74, "find-north-road", "northern-parmecia", "continue-northern-road",
            [new(2, "pacalon-castle-or-south"), new(36, "ask-pacalon-castle")], maps: [2, 36, 74]);

        int[] northernTravel = [.. TravelMaps, 74, 47];
        bool bridge = Connects(74, 47);
        bool tristan = Connects(74, 15) && Connects(15, 35);
        bool shrine = tristan && Connects(35, 0);
        bool interior = Connects(0, 1);
        LocalStep[] leavePacalon = [new(2, "leave-pacalon-south"), new(36, "leave-castle-south")];

        if (bridge)
            Guide(527, 47, "cross-northern-bridge", "northern-bridge", "return-northern-road",
                [.. leavePacalon, new(71, "continue-northern-road"), new(74, "approach-northern-bridge"),
                 new(47, "cross-bridge-east")], maps: northernTravel);
        else
            Guide(527, 74, "explore-northern-road", "northern-parmecia", "north-road-boundary", maps: northernTravel);

        LocalStep[] throughBridge =
        [
            .. leavePacalon, new(71, "continue-northern-road"), new(47, "cross-bridge-east"),
            new(74, "approach-northern-bridge", Area: new(0, 0, 50, 63)),
            new(74, "tristan-north-of-bridge", Area: new(51, 0, 63, 63)),
        ];
        if (!tristan)
        {
            if (bridge)
                Guide(528, 47, "go-tristan", "tristan", "tristan-route-boundary",
                    [new(47, "cross-bridge-east")], maps: northernTravel);
            return;
        }

        Guide(528, 15, "go-tristan", "tristan", "return-tristan-road", throughBridge, maps: northernTravel);

        // All five walking compartments of the packed cave layout have disjoint bounds.
        var mainPassage = new OriginalMapTraversalArea(0, 22, 28, 35);
        LocalStep[] caveBranches =
        [
            new(35, "cave-west-stairs", Area: new(0, 0, 13, 15)),
            new(35, "cave-return-town-mouth", Area: new(21, 0, 28, 16)),
            new(35, "cave-east-return-stairs", Area: new(33, 0, 63, 15)),
            new(35, "cave-east-exit", Area: new(38, 25, 44, 35)),
        ];

        // Reaching Tristan or the caves supplies local knowledge independently of the bridge result.
        foreach (int reached in new[] { 527, 528 })
        {
            Guide(reached, 35, "explore-tristan", "tristan", "ask-or-enter-caves", maps: [15]);
            Guide(reached, 35, "cross-tristan-caves", "tristan-caves", "cave-main-north",
                [.. caveBranches, new(35, shrine ? "cave-main-north" : "cave-route-boundary", Area: mainPassage)],
                maps: [35]);
        }

        if (!shrine) return;

        // F801 records the scene return. F840 independently determines whether the entrance opened.
        foreach (int reached in new[] { 527, 528, 529 })
        {
            Guide(reached, 0, "reach-shrine-gate", "mitula-shrine", "approach-shrine-gate",
                forbidden: [801, 840], maps: [0]);
            Guide(reached, 0, "reach-shrine-gate", "mitula-shrine", "closed-shrine-south-return",
                required: [801], forbidden: [840], maps: [0]);
            Guide(reached, 0, interior ? "enter-mitula-shrine" : "reached-shrine-gate", "mitula-shrine",
                interior ? "enter-shrine-north" : "shrine-exterior-boundary",
                required: [840], maps: [0]);
        }

        Guide(529, 0, "reach-shrine-gate", "mitula-shrine", "return-tristan-road",
            [.. throughBridge, .. caveBranches, new(15, "enter-main-caves"),
             new(35, "cave-main-north", Area: mainPassage)],
            forbidden: [840], maps: [.. northernTravel, 15, 35]);
        Guide(529, 0, interior ? "enter-mitula-shrine" : "reached-shrine-gate", "mitula-shrine",
            interior ? "return-shrine-entrance" : "shrine-boundary-revisit",
            [.. caveBranches, new(35, "cave-main-return", Area: mainPassage)],
            required: [840], maps: [.. northernTravel, 15, 35]);
    }
    private static void BindRainReturns(ExplorationDefinition world, List<FieldGuidanceRule> rules)
    {
        bool interior = world.Maps.ContainsKey(new("map-1"));
        // A flag alone does not admit a return capability in an older content package.
        bool AdmitsReturn(int id) => world.Maps.TryGetValue(new($"map-{id}"), out var map) &&
            map.Setups.ContainsKey(new($"ms-map{id}-flag530"));
        void Add(int id, string goal, string destination, string next,
            int[]? required = null, int[]? forbidden = null, OriginalMapTraversalArea? area = null)
        {
            if (!world.Maps.TryGetValue(new($"map-{id}"), out var map)) return;
            PrivateFieldGuidance.AddRules(rules, map, [700, 530, .. required ?? []],
                [431, 531, 532, 533, 534, 999, .. forbidden ?? []], goal, destination, next, area, null);
        }
        if (AdmitsReturn(15))
        {
            string services = interior ? "shrine-rain-tristan-services" : "rain-tristan-services";
            string square = interior ? "shrine-rain-tristan-square" : "rain-tristan-square";
            Add(15, "explore-rain-tristan", "tristan", services, forbidden: [724]);
            Add(15, "explore-rain-tristan", "tristan", services, required: [724, 820]);
            Add(15, "explore-rain-tristan", "tristan", square, required: [724], forbidden: [820]);
            foreach (var (area, next) in new (OriginalMapTraversalArea, string)[]
            {
                (new(0, 0, 13, 15), "cave-west-stairs"),
                (new(21, 0, 28, 16), "cave-return-town-mouth"),
                (new(33, 0, 63, 15), "cave-east-return-stairs"),
                (new(38, 25, 44, 35), "cave-east-exit"),
                (new(0, 22, 28, 35), "cave-main-return"),
            }) Add(35, "return-rain-tristan", "tristan", next, area: area);
            Add(0, "return-rain-tristan", "tristan", interior ? "shrine-south-return" : "shrine-exterior-boundary");
        }
        if (AdmitsReturn(2) && AdmitsReturn(36) && !BindPacalonReturn(world, rules))
            foreach (int id in new[] { 2, 36 })
                Add(id, "explore-rain-pacalon", "pacalon", "rain-pacalon-services");
    }

    private static bool BindPacalonReturn(ExplorationDefinition world, List<FieldGuidanceRule> rules)
    {
        if (world.Maps[new("map-2")].Battle is not { Encounter: "battle-31", Unavailable: false } ||
            !world.Programs.ContainsKey("map36-212-entityevent0") || !world.Programs.ContainsKey("bbcs-31")) return false;
        foreach (int id in new[] { 2, 36 })
        {
            var map = world.Maps[new($"map-{id}")];
            void Add(int[] required, int[] forbidden, string goal, string next) =>
                PrivateFieldGuidance.AddRules(rules, map, [700, 530, .. required],
                    [532, 533, 534, 999, .. forbidden], goal, "pacalon", next, null, null);
            Add([], [431, 531, 811, 22], "hear-frayja-request", id == 2 ? "frayja-castle" : "frayja-talk");
            Add([431], [], "pacalon-encounter", id == 36 ? "leave-castle-south" : "pacalon-castle-return");
            bool approach = AdmitsMounApproach(world);
            Add([531], approach ? [431, 811] : [431], "explore-rain-pacalon",
                approach ? "pacalon-open-services" : "pacalon-return-services");
            Add([811], [431, 531], "explore-rain-pacalon", approach ? "pacalon-open-services" : "pacalon-return-services");
            // A supplied joined flag hides the original offer actor; do not advertise that interaction.
            Add([22], [431, 531, 811], "explore-rain-pacalon", "pacalon-return-services");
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
            string next = id switch { 2 => "pacalon-leave-south", 36 => "pacalon-castle-return",
                78 => "rain-road-north", 74 => "moun-battle-road", 70 => "rain-return-north",
                72 => "rain-return-east", _ => "tristan-return-south" };
            PrivateFieldGuidance.AddRules(rules, map, [700,530,531,811], [431,532,533,534,999],
                "follow-frayja-road", "moun-approach", next, null, null);
            void Approach(int[] required, int[] forbidden) =>
                PrivateFieldGuidance.AddRules(rules, map, [700,530,532, .. required], [999, .. forbidden],
                    chapter ? "visit-moun" : "explore-moun-approach", chapter ? "moun" : "moun-approach",
                    chapter ? id == 74 ? "enter-moun" : next : "moun-approach-boundary", null, null);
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
            void Add(int[] required, int[] forbidden, string goal, string next) =>
                PrivateFieldGuidance.AddRules(rules, map, [700, .. required], [999, .. forbidden],
                    goal, "moun", next, null, null);
            Add([433], [], "free-moun", id == 31 ? "moun-square" : "moun-upstairs");
            Add([], nazca ? [433,533,534] : [433,533], "visit-moun", id == 31 ? "moun-square" : "moun-upstairs");
            Add([533], nazca ? [433,830,534] : [433,830], "explore-moun", id == 31 ? "moun-basement" : "moun-survivors");
            if (!nazca) Add([533,830], [433], "explore-moun", "moun-services-boundary");
        }
    }

    private static void BindShrine(ExplorationDefinition world, List<FieldGuidanceRule> rules)
    {
        if (!world.Maps.TryGetValue(new("map-1"), out var map) ||
            !world.Programs.ContainsKey("abcs-battle30") || !world.Programs.ContainsKey("cs-5e772")) return;
        void Add(string next, OriginalMapTraversalArea area, int[]? required = null, int[]? forbidden = null) =>
            PrivateFieldGuidance.AddRules(rules, map, [700, .. required ?? []],
                [430, 431, 531, 532, 533, 534, 999, .. forbidden ?? []], "explore-mitula-shrine", "mitula-shrine",
                next, area, null);
        Add("shrine-side-rooms", new(0, 0, 23, 33));
        Add("shrine-lore-room", new(25, 0, 50, 20));
        Add("shrine-taya", new(25, 22, 50, 42), forbidden: [21, 841]);
        Add("shrine-taya-return", new(25, 22, 50, 42), required: [21]);
        Add("shrine-taya-return", new(25, 22, 50, 42), required: [841], forbidden: [21]);
    }
}
