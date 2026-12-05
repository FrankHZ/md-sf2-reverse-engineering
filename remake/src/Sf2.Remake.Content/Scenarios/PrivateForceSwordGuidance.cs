using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Content.Scenarios;

internal static class PrivateForceSwordGuidance
{
    internal static readonly int[] LaterHistory = [490, 540, 903, 441, 904, 491, 541, 492, 542, 493, 543,
        981, 982, 983, 984, 400, 450, 500];
    private const byte Sword = 67;

    internal static bool Bind(ExplorationDefinition world, List<FieldGuidanceRule> rules,
        Action<int[], int[], string, string, (byte, bool)?> returnRoad)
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

        void Add(ExplorationMapDefinition map, int[] needs, int[] excludes, string goal, string dest, string next,
            OriginalMapTraversalArea area, (byte, bool)? item = null) =>
            PrivateFieldGuidance.AddRules(rules, map, needs, [.. LaterHistory, .. excludes], goal, dest, next, area, null, item);

        // Both the southern shrine and the eastern approach to the head connect to the road below
        // the drawbridge. Exclude the north gate, the Yeel coast, the eastern spur and the island.
        void Roads(int[] needs, int[] excludes, string goal, string dest, string north, string south,
            (byte, bool)? item = null, bool toHead = false)
        {
            returnRoad(needs, excludes, goal, dest, item);
            int[] late = [700, 999, .. needs];
            void Leg(OriginalMapTraversalArea area, string next)
            {
                if (toHead)
                {
                    Add(road, [508, .. late], excludes, goal, dest, next, area, item);
                    Add(road, late, [508, .. excludes], goal, dest, "head-road-closed", area, item);
                }
                else Add(road, late, excludes, goal, dest, next, area, item);
            }
            Leg(new(19, 6, 37, 12), north);
            Leg(new(19, 13, 43, 27), north);
            Leg(new(19, 28, 30, 28), north);
            Leg(new(31, 28, 40, 28), south);
            Leg(new(19, 29, 43, 41), south);
            Leg(new(19, 42, 33, 47), south);
            Leg(new(35, 42, 40, 43), south);
            Leg(new(28, 48, 32, 49), south);
        }

        string openGoal = maze ? "enter-head-passage" : "explore-open-head";
        const string headDest = "devils-head", ruins = "southern-ruins", investigate = "explore-southern-ruins";
        Roads([930], [], openGoal, headDest, "approach-stone-head", "approach-stone-head", toHead: true);
        Roads([902], [930], "find-tower-door", headDest, "approach-stone-head", "approach-stone-head", (Sword, true), true);
        Roads([902], [930], "locate-force-sword", headDest, "check-sword-custody", "check-sword-custody", (Sword, false));
        // Each landmark can be reached independently. A sword in the joined force already works
        // when the extraction caller has never completed. Only that caller discloses the tower door.
        int[] advanced = [930, 902];
        foreach (int flag in new[] {901, 539, 489, 538})
        {
            Roads([flag], advanced, "investigate-with-sword", headDest, "approach-stone-head", "approach-stone-head", (Sword, true), true);
            if (flag == 901)
                Roads([flag], advanced, "follow-lit-passage", ruins, "southern-ruins-road", "southern-ruins-road", (Sword, false));
            else if (flag == 489)
                Roads([flag], advanced, "return-to-hydra", "galam-road", "hydra-road", "hydra-road", (Sword, false));
            else
            {
                bool approachingBattle = flag == 538;
                Roads([flag, 4, 612], advanced, "ancient-shrine-goal", "ancient-shrine",
                    approachingBattle ? "southern-shrine-road" : "southern-ruins-road", "southern-ruins-road", (Sword, false));
                void Unnamed(int[] needs, int[] excludes) =>
                    Roads([flag, .. needs], [.. advanced, .. excludes], approachingBattle ? "follow-southern-road" : investigate,
                        approachingBattle ? "galam-road" : ruins, approachingBattle ? "continue-across-grans" : "southern-ruins-road",
                        "southern-ruins-road", (Sword, false));
                Unnamed([], [612]);
                Unnamed([612], [4]);
            }
            advanced = [flag, .. advanced];
        }

        var statue = new OriginalMapTraversalArea(0, 0, 12, 15);
        var outside = new OriginalMapTraversalArea(17, 0, 29, 15);
        var hall = new OriginalMapTraversalArea(0, 0, 14, 15);
        var passage = new OriginalMapTraversalArea(16, 14, 32, 26);
        var chamber = new OriginalMapTraversalArea(34, 0, 44, 9);
        void Local(int[] needs, int[] excludes, string goal, string destination, string atHead,
            string exterior, string entrance, string inner, string rock, (byte, bool)? item)
        {
            Add(head, needs, excludes, goal, destination, atHead, statue, item);
            Add(head, needs, excludes, goal, destination, exterior, outside, item);
            Add(shrine, needs, excludes, goal, destination, entrance, hall, item);
            Add(shrine, needs, excludes, goal, destination, inner, passage, item);
            Add(shrine, needs, excludes, goal, destination, rock, chamber, item);
        }
        void Return(int[] needs, int[] excludes, string goal, string atHead, (byte, bool)? item) =>
            Local(needs, excludes, goal, headDest, atHead, "leave-shrine-grounds", "leave-shrine-hall",
                "return-shrine-stairs", "leave-rock-chamber", item);
        Return([930], [], openGoal, maze ? "walk-through-head" : "inspect-open-head", null);
        Return([902], [930], "find-tower-door", "use-sword-at-head", (Sword, true));
        Return([], [930, 902], "investigate-with-sword", "use-sword-at-head", (Sword, true));
        Return([902], [930], "locate-force-sword", "check-sword-custody", (Sword, false));
        Local([901], [930, 902], "follow-lit-passage", ruins, "inspect-closed-statue", "enter-shrine-door",
            "shrine-west-stairs", "enter-lit-passage", "search-north-rock", (Sword, false));
        void Investigate(int[] needs, int[] excludes, bool named) =>
            Local(needs, [901, 902, 930, .. excludes], named ? "explore-ancient-shrine" : investigate,
                named ? "ancient-shrine" : ruins, "inspect-closed-statue", "enter-shrine-door",
                "shrine-west-stairs", "explore-shrine-aisle", "search-north-rock", (Sword, false));
        Investigate([4, 612], [], true);
        Investigate([], [612], false);
        Investigate([612], [4], false);
        return true;
    }
}
