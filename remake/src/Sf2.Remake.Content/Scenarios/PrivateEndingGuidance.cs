using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Content.Scenarios;

internal static class PrivateEndingGuidance
{
    private static readonly int[] BonusHistory = [400, 450, 500];
    internal static readonly int[] EndingHistory = [543, 981, 982, 983, 984, .. BonusHistory];

    internal static void Bind(ExplorationDefinition world, List<FieldGuidanceRule> rules)
    {
        bool Ready(ProgramLocation? location) => location is { Instruction: 0 } p &&
            world.Programs.TryGetValue(p.Program, out var program) &&
            program.Instructions.All(i => i is not UnsupportedInstruction);

        ExplorationSetupDefinition? Visit(int map, int flag) =>
            world.Maps.GetValueOrDefault(new($"map-{map}"))?.Setups.GetValueOrDefault(new($"ms-map{map}-flag{flag}"))
                is { } body && Ready(body.OnLoad) ? body : null;

        static bool Warp(ExplorationSetupDefinition visit, int to) => visit.Events.Any(e =>
            e is { Kind: ExplorationEventKind.Warp, Unavailable: null } && e.DestinationMap == new MapId($"map-{to}"));

        if (Visit(3, 543) is not { } town) return;
        var castle = Visit(19, 543);
        var councilReturn = Visit(19, 982);
        var chamber = Visit(20, 543);
        var visits = new List<(int Map, MapSetupId Setup)> { (3, town.Id) };
        if (castle is not null && Warp(castle, 3)) visits.Add((19, castle.Id));
        if (councilReturn is not null && Warp(councilReturn, 3)) visits.Add((19, councilReturn.Id));
        if (chamber is not null && Warp(chamber, 19) &&
            (castle is not null && Warp(castle, 20) || councilReturn is not null && Warp(councilReturn, 20)))
            visits.Add((20, chamber.Id));

        void Task(int[] needs, int[] excludes, string goal, string destination, string? detail = null)
        {
            var required = Array.AsReadOnly<int>([543, .. needs]);
            var forbidden = Array.AsReadOnly<int>([.. BonusHistory, .. excludes]);
            foreach (var (map, setup) in visits)
                rules.Add(new(new($"map-{map}"), setup, required, forbidden, null, "guidance." + goal,
                    null, "guidance." + destination, detail is null ? null : "guidance." + detail));
        }

        Task([], [981, 982, 983, 984], "visit-epilogue-granseal", "granseal");
        bool invitation = town.Events.Any(e => e is { Kind: ExplorationEventKind.Interact, Entity.Value: "entity-138" } &&
            Ready(e.Program) && world.Programs[e.Program!.Value.Program].Instructions.OfType<WriteFlag>()
                .Any(f => f is { Flag: 981, Value: true }));
        bool council = castle is not null && Ready(new ProgramLocation("cs-62d0e", 0));
        if (invitation && council &&
            Ready(new ProgramLocation("cs-6290c", 0)) && world.Programs["cs-6290c"].Instructions
                .OfType<QueueMapWarp>().Any(w => w.Map == new MapId("map-19")))
            Task([981], [982, 983, 984], "visit-granseal-king", "granseal-castle");

        if (chamber is null || !visits.Contains((20, chamber.Id))) return;
        bool bedside = chamber.Events.Any(e => e is { Kind: ExplorationEventKind.SourceZone, Unavailable: null } &&
            Ready(e.Program) && world.Programs[e.Program!.Value.Program].Instructions.OfType<SetTextCursor>()
                .Any(text => text.Text == 4014)) && world.Texts.ContainsKey(4014);

        const string elis = "visit-royal-chamber", royalChamber = "royal-chamber";
        Task([982], [984], elis, royalChamber);
        Task([983], [982, 984], elis, royalChamber);
        Task([984], [], elis, royalChamber, bedside ? "minister-bedside-hint" : null);
    }
}
