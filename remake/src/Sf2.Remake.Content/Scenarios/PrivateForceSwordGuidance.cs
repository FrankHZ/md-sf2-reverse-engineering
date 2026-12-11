using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Content.Scenarios;

internal static class PrivateForceSwordGuidance
{
    internal static readonly int[] LaterHistory =
        [490, 540, 903, 441, 904, 491, 541, .. PrivateFinalTowerGuidance.GateHistory];
    private const byte Sword = 67;

    internal static bool Bind(ExplorationDefinition world, List<FieldGuidanceRule> rules,
        Action<int[], int[], string, string, (byte, bool)?> returnRoad,
        Action<int[], int[], string, string> towerReturnRoad)
    {
        var road = world.Maps[new("map-66")];
        if (!world.Maps.TryGetValue(new("map-41"), out var head) || head.Setup?.DefaultSetup.Value != "ms-map41" ||
            !world.Maps.TryGetValue(new("map-42"), out var shrine) || shrine.Setup?.DefaultSetup.Value != "ms-map42") return false;

        bool Ready(string id) => world.Programs.TryGetValue(id, out var p) &&
            p.Instructions.All(i => i is not UnsupportedInstruction);
        bool Calls(ProgramLocation? caller, string body) => caller is { Instruction: 0 } p && Ready(p.Program) &&
            world.Programs[p.Program].Instructions.OfType<CallProgram>().Any(c => c.Target == new ProgramLocation(body, 0)) && Ready(body);
        static bool Warp(ExplorationMapDefinition map, int x, int y, int to, int dx, int dy) =>
            map.Events.Any(e => e is { Kind: ExplorationEventKind.Warp, Unavailable: null, RequiredFlag: null } &&
                e.X == x && e.Y == y && e.DestinationMap == new MapId($"map-{to}") && e.Destination == new MapPosition(dx, dy));
        bool MenuSearch(ExplorationMapDefinition map, MapPosition target, string body) =>
            map.Search?.Descriptions.Any(d => d.MenuOnly && d.Position == target && Calls(d.Program, body)) == true;

        if (!Warp(road, 33, 43, 41, 23, 14) || !Warp(road, 35, 28, 41, 6, 14) ||
            !Warp(head, 23, 4, 42, 7, 14) || !Warp(head, 23, 15, 66, 33, 44) || !Warp(head, 6, 15, 66, 36, 28) ||
            !Warp(shrine, 7, 15, 41, 23, 5) || !Warp(shrine, 26, 18, 42, 39, 8) || !Warp(shrine, 39, 9, 42, 26, 19) ||
            !Warp(shrine, 2, 9, 42, 19, 17) || !Warp(shrine, 19, 16, 42, 2, 8) ||
            !shrine.Events.Any(e => e is { Kind: ExplorationEventKind.SourceZone, X: 19, Y: 21, Unavailable: null } &&
                Calls(e.Program, "cs-5fe9a")) ||
            !MenuSearch(shrine, new(39, 2), "map42-descfunc0") || !Calls(new("map42-descfunc0", 0), "cs-5ff06") ||
            !Calls(new("cs-5ff06", 0), "csub-5ff56") ||
            !world.Programs["csub-5ff56"].Instructions.OfType<ReceiveMandatoryItem>().Any(r => r.Item == Sword) ||
            !MenuSearch(head, new(6, 7), "map41-descfunc0") ||
            !world.Programs["map41-descfunc0"].Instructions.OfType<BranchHasItem>().Any(b => b.Item == Sword) ||
            !Calls(head.OnLoad, "cs-5f4ae") ||
            !head.Events.Any(e => e is { Kind: ExplorationEventKind.UseItem, Item: Sword, X: 6, Y: 8,
                ItemFacing: 1, RequiredFlag: 930, RequiredFlagValue: false, Unavailable: null } && Calls(e.Program, "cs-5f4b8")))
            return false;
        bool maze = world.Maps.ContainsKey(new("map-28")) && Warp(head, 6, 7, 28, 16, 30);

        void Add(ExplorationMapDefinition map, int[] needs, int[] excludes, string goal, string dest,
            OriginalMapTraversalArea area, string? detail = null, (byte, bool)? item = null) =>
            PrivateFieldGuidance.AddRules(rules, map, needs, [.. LaterHistory, .. excludes], goal, dest, detail, area, null, item);

        // The two approaches connect to the road below the drawbridge. Exclude
        // the north gate, the Yeel coast, the eastern spur and the island.
        var connectedRoad = new OriginalMapTraversalArea[]
        {
            new(19, 6, 37, 12), new(19, 13, 43, 27), new(19, 28, 40, 28), new(19, 29, 43, 41),
            new(19, 42, 33, 47), new(35, 42, 40, 43), new(28, 48, 32, 49),
        };
        void Roads(int[] needs, int[] excludes, string goal, string dest,
            (byte, bool)? item = null, bool toHead = false)
        {
            returnRoad(needs, excludes, goal, dest, item);
            int[] late = [700, 999, .. needs];
            foreach (var area in connectedRoad)
            {
                if (toHead)
                {
                    Add(road, [508, .. late], excludes, goal, dest, area, item: item);
                    Add(road, late, [508, .. excludes], goal, dest, area, "route-unavailable", item);
                }
                else Add(road, late, excludes, goal, dest, area, item: item);
            }
        }

        string openGoal = maze ? "enter-head-passage" : "explore-open-head";
        const string headDest = "devils-head", ruins = "southern-ruins", investigate = "explore-southern-ruins";
        Roads([930], [], openGoal, headDest, toHead: true);
        Roads([902], [930], "find-tower-door", headDest, (Sword, true), toHead: true);
        Roads([902], [930], "locate-force-sword", headDest, (Sword, false));

        int[] swordProgress = [901, 902, 930];
        Roads([901], [902, 930], "follow-lit-passage", ruins);
        Roads([489], [539, .. swordProgress], "return-to-hydra", "galam-road");

        void ShrineJourney(int reached, int[] excludes, string unknownGoal, string unknownDestination)
        {
            Roads([reached, 4, 612], excludes, "ancient-shrine-goal", "ancient-shrine");
            Roads([reached], [612, .. excludes], unknownGoal, unknownDestination);
            Roads([reached, 612], [4, .. excludes], unknownGoal, unknownDestination);
        }
        ShrineJourney(539, swordProgress, investigate, ruins);
        ShrineJourney(538, [489, 539, .. swordProgress], "follow-southern-road", "galam-road");

        var statue = new OriginalMapTraversalArea(0, 0, 12, 15);
        var shrineApproach = new OriginalMapTraversalArea(17, 0, 29, 15);
        void Shrine(int[] needs, int[] excludes, string goal, string destination, (byte, bool)? item = null)
        {
            Add(head, needs, excludes, goal, destination, shrineApproach, item: item);
            Add(shrine, needs, excludes, goal, destination, new(0, 0, 14, 15), item: item);
            Add(shrine, needs, excludes, goal, destination, new(16, 14, 32, 26), item: item);
            Add(shrine, needs, excludes, goal, destination, new(34, 0, 44, 9), item: item);
        }

        Shrine([930], [], openGoal, headDest);
        Add(head, [930], [], openGoal, headDest, statue);
        Shrine([902], [930], "find-tower-door", headDest, (Sword, true));
        Add(head, [902], [930], "find-tower-door", headDest, statue, "use-sword-at-head", (Sword, true));
        Shrine([902], [930], "locate-force-sword", headDest, (Sword, false));
        Add(head, [902], [930], "locate-force-sword", headDest, statue, "check-sword-custody", (Sword, false));

        Shrine([901], [902, 930], "follow-lit-passage", ruins);
        Add(head, [901], [902, 930], "follow-lit-passage", ruins, statue, item: (Sword, false));
        // A carried sword makes investigating the statue possible before the extraction
        // caller. Only the caller establishes the tower-door purpose and its use hint.
        Add(head, [], [902, 930], "investigate-with-sword", headDest, statue, item: (Sword, true));

        void Investigate(int[] needs, int[] excludes, string goal, string destination)
        {
            int[] later = [901, 902, 930, .. excludes];
            Shrine(needs, later, goal, destination);
            Add(head, needs, later, goal, destination, statue, item: (Sword, false));
        }
        Investigate([4, 612], [], "explore-ancient-shrine", "ancient-shrine");
        Investigate([], [612], investigate, ruins);
        Investigate([612], [4], investigate, ruins);
        if (maze)
        {
            void TowerReturn(int[] needs, int[] excludes, string goal, string destination)
            {
                towerReturnRoad([508, 930, .. needs], excludes, goal, destination);
                foreach (var area in connectedRoad)
                    PrivateFieldGuidance.AddRules(rules, road, [700, 999, 508, 930, .. needs], excludes, goal,
                        destination, null, area, null);
                PrivateFieldGuidance.AddRules(rules, head, [930, .. needs], excludes, goal, destination,
                    null, statue, null);
                PrivateFieldGuidance.AddRules(rules, head, [508, 930, .. needs], excludes, goal, destination,
                    null, shrineApproach, null);
            }

            PrivateFinalTowerGuidance.Bind(world, rules, TowerReturn);
        }
        return true;
    }
}
