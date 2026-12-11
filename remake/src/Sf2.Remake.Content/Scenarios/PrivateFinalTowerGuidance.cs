using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Content.Scenarios;

internal static class PrivateFinalTowerGuidance
{
    internal static readonly int[] GateHistory = [492, 542, 493, .. PrivateEndingGuidance.EndingHistory];

    internal static void Bind(ExplorationDefinition world, List<FieldGuidanceRule> rules,
        Action<int[], int[], string, string> returnRoad)
    {
        ExplorationMapDefinition? Map(int n) => world.Maps.GetValueOrDefault(new($"map-{n}"));
        bool Warp(int from, int to, int? flag = null, bool set = true) =>
            Map(to) is { } destination && Map(from)?.Events.Any(e => e is
                { Kind: ExplorationEventKind.Warp, Unavailable: null } && e.DestinationMap == destination.Map &&
                e.RequiredFlag == flag && e.RequiredFlagValue == set) == true;
        bool Ready(ProgramLocation? location) => location is { Instruction: 0 } p &&
            world.Programs.TryGetValue(p.Program, out var program) &&
            program.Instructions.All(i => i is not UnsupportedInstruction);
        ExplorationBattleRoute? Battle(int map, int battle, int armed, int seen, int done) =>
            Map(map)?.Battles.SingleOrDefault(b => !b.Unavailable && b.Encounter == $"battle-{battle}" &&
                b.UnlockedFlag == armed && b.IntroFlag == seen && b.CompletedFlag == done &&
                Ready(b.BeforeProgram) && Ready(b.StartProgram) && Ready(b.LoadProgram));

        if (!Warp(28, 54) || !Warp(54, 28)) return;
        bool oddEye = Battle(54, 40, 440, 490, 540) is not null;
        bool tower = Warp(54, 56) && Warp(56, 54);
        bool stairs = tower && Warp(56, 60) && Warp(60, 56);
        bool westTower = stairs && Warp(60, 57) && Warp(57, 60);
        bool oldGate = stairs && Warp(60, 58, 999, false) && Warp(58, 60);
        bool finalGate = stairs && Warp(60, 59, 999) && Warp(59, 60);
        int[] firstTower = [491, 541, .. GateHistory];
        int[] beforeTower = [540, .. firstTower];
        void Add(int n, int[] needs, int[] excludes, string goal, string destination, string? detail = null) =>
            PrivateFieldGuidance.AddRules(rules, Map(n)!, needs, excludes, goal, destination, detail, null, null);

        // The landmark stays the same on both working maze layouts. F440 can be
        // set before ever visiting this map, so it carries no disclosure on its own.
        Add(28, [], [490, .. beforeTower], "find-beyond-head", "devils-head", "north-labyrinth-door");
        Add(54, [], [490, .. beforeTower], "explore-beyond-head", "devils-head");

        void TowerMaps(int[] needs, int[] excludes, string goal, string destination)
        {
            if (!tower) return;
            Add(56, needs, excludes, goal, destination);
            if (stairs) Add(60, needs, excludes, goal, destination);
            if (westTower) Add(57, needs, excludes, goal, destination);
            if (oldGate) Add(58, needs, [999, .. excludes], goal, destination);
            if (finalGate) Add(59, needs.Contains(999) ? needs : [999, .. needs], excludes, goal, destination);
        }
        void Journey(int[] needs, int[] excludes, string goal, string destination)
        {
            Add(28, needs, excludes, goal, destination);
            Add(54, needs, excludes, goal, destination);
            TowerMaps(needs, excludes, goal, destination);
            returnRoad(needs, excludes, goal, destination);
        }

        if (oddEye) Journey([440, 490], beforeTower, "return-to-odd-eye", "devils-head");
        if (!tower) return;

        const string towerDestination = "ancient-tower", ascent = "climb-final-tower";
        Journey([540], firstTower, ascent, towerDestination);
        // A local unarmed visit is possible before Odd Eye's victory. Maps shared
        // with the early campaign need the post-crash switch or actual late progress.
        Add(56, [], [490, .. beforeTower], ascent, towerDestination);
        Add(56, [490], [440, .. beforeTower], ascent, towerDestination);
        if (stairs)
        {
            LocalAscent(60);
            if (westTower) LocalAscent(57);

            void LocalAscent(int map)
            {
                Add(map, [999], [490, .. beforeTower], ascent, towerDestination);
                Add(map, [999, 490], [440, .. beforeTower], ascent, towerDestination);
            }
        }

        bool reaper = Battle(56, 41, 441, 491, 541) is not null &&
            Map(56)!.Events.Any(e => e is { Kind: ExplorationEventKind.Warp, Unavailable: null,
                LoadMode: MapLoadMode.Preserve, Destination.Y: 24 } && e.DestinationMap == Map(56)!.Map);
        if (reaper)
            Journey([441, 491], [541, .. GateHistory], "return-to-reaper", towerDestination);
        if (!finalGate) return;

        var galam = Battle(59, 42, 442, 492, 542);
        var zeon = Battle(59, 43, 443, 493, 543);
        int[] ending = PrivateEndingGuidance.EndingHistory;
        // F999 switches the route at the stairway. The two encounters may already
        // be armed, but only the opening/aftermath can reveal which foe awaits.
        if (galam is not null)
        {
            Journey([999, 442, 492], [542, .. ending], "return-to-final-galam", towerDestination);
            Journey([999, 541, 442], GateHistory, "continue-final-tower", towerDestination);
        }
        if (zeon is null) return;

        int[] otherAdmission = galam is null ? [] : [442];
        Journey([999, 541, 443], [.. otherAdmission, .. GateHistory], "continue-final-tower", towerDestination);
        Journey([999, 443, 493], [542, .. otherAdmission, .. ending], "return-to-zeon", towerDestination);
        if (galam is not null)
            Journey([999, 442, 443, 493], [492, 542, .. ending], "return-to-zeon", towerDestination);

        // The actual Galam aftermath reveals Zeon before his own start hook.
        // A seen Zeon also works on any pair that supplies his independent route.
        if (galam?.Outcome is { } outcome && Ready(outcome.AfterProgram) && Ready(new("cs-4ef5e", 0)))
            Journey([999, 443, 542], ending, "return-to-zeon", towerDestination);
        else
            Journey([999, 443, 542, 493], ending, "return-to-zeon", towerDestination);
    }
}
