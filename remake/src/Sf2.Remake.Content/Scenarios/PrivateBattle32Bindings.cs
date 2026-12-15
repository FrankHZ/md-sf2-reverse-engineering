using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

// The private encounter contributes rows; the exploration world owns their programs.
internal static class PrivateBattle32Bindings
{
    internal const string Region = "rbcs-battle32";
    internal static readonly BattleRegionProgramRow[] Regions = [new(0, 386, Region), new(1, 386, Region)];

    internal static void RequirePrograms(IReadOnlyList<BattleDefinition> encounters, IReadOnlyList<StoryProgram> programs,
        MapPartyFlagLayout? layout)
    {
        if (!encounters.Any(e => e.RequiresConversionVisuals)) return;
        Require(layout == new MapPartyFlagLayout(30, 0, 32, 12), "battle32-party-layout", "world.partyFlags");
        var region = programs.SingleOrDefault(p => p.Id == Region);
        var conversion = programs.SingleOrDefault(p => p.Id == "csub-jarojoinforce");
        Require(region?.Source == "disasm/data/battles/entries/battle32/cs_regiontriggered_1.asm:rbcs_battle32" &&
            conversion?.Source == "disasm/data/battles/entries/battle32/cs_regiontriggered_1.asm:csub_JaroJoinForce",
            "battle32-region-program", "world.programs");
        Require(conversion!.Instructions is [ConvertBattleActor { EnemySlot: 143, AllySlot: 23 }, ReturnProgram],
            "battle32-conversion", "world.programs");
        Require(region!.Instructions.OfType<JoinBattleForceAi>().SingleOrDefault() is { AllySlot: 23, Value: 65535 },
            "battle32-ally-control", "world.programs");
    }

    internal static bool OutcomeOperation(IReadOnlyList<StoryProgram> programs, OutcomePartyInstruction operation) =>
        operation.Member == 23 && programs.Any(program =>
            program.Source?.StartsWith("disasm/data/battles/entries/battle32/cs_afterbattle.asm:", StringComparison.Ordinal) == true &&
            program.Instructions.Any(instruction => ReferenceEquals(instruction, operation)));
}
