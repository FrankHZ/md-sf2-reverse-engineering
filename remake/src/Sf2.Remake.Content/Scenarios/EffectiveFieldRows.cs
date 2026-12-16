using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Maps;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

// Borrow rows for one admission. The original row owns settings and provenance even
// when a separate instruction body is selected before the item scan.
internal sealed class EffectiveFieldRows
{
    internal readonly record struct ProgramRow(JsonElement Definition, JsonElement? Replacement = null)
    {
        internal JsonElement Body => Replacement ?? Definition;
    }

    internal Dictionary<string, ProgramRow> Programs { get; } = new(StringComparer.Ordinal);
    internal Dictionary<MapId, JsonElement> Maps { get; } = [];

    internal EffectiveFieldRows(JsonElement world)
    {
        foreach (var row in Array(world, "programs"))
        {
            ObjectOptional(row, "program", ["id", "instructions"], "source", "entitiesRunning");
            Require(Programs.TryAdd(Id(row, "id"), new(row)), "duplicate-program", "program.id");
        }
        foreach (var row in Array(world, "maps"))
            Require(Maps.TryAdd(new(Id(row, "id")), row), "duplicate-map", "world.maps");
    }

    internal List<StoryProgram> ReadPrograms(PrivateBattleDefinitions? definitions, bool authored,
        FieldProgramReplacement? replacement = null)
    {
        var programs = new List<StoryProgram>(Programs.Count);
        foreach (var (id, program) in Programs)
        {
            var row = program.Definition;
            var body = replacement?.Id == id ? replacement.Instructions : null;
            var instructions = body ?? Array(program.Body, "instructions")
                .Select(instruction => ExplorationContentReader.ReadInstruction(instruction, definitions)).ToArray();
            Require(instructions.Length is >= 1 and <= 65536, "program-length", "program.instructions");
            string? source = body is null && program.Replacement is null && row.TryGetProperty("source", out _) ? Text(row, "source") : null;
            // Earlier pre-voyage exports encoded both source commands as reloads.
            // In these pinned bodies the first map reload is csc36, subsequent ones are csc46.
            if (!authored && source is ("disasm/data/maps/entries/map20/mapsetups/scripts_1.asm:cs_53C42" or
                "disasm/data/maps/entries/map17/mapsetups/s6_initfunction.asm:cs_5249E"))
            {
                int first = System.Array.FindIndex(instructions, instruction => instruction is ReloadSceneMap);
                if (first >= 0 && instructions[first] is ReloadSceneMap { ResetLayout: false, Camera: { X: 0, Y: 0 } } legacy)
                    instructions[first] = legacy with { ResetLayout = true };
            }
            programs.Add(new(id, instructions, source,
                !row.TryGetProperty("entitiesRunning", out _) || Boolean(row, "entitiesRunning")));
        }
        return programs;
    }
}
