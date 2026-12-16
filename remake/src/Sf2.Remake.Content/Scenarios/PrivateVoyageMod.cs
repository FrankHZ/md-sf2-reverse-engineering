using System.Text.Json;
using Sf2.Remake.Application.Runtime.Persistence;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;
using static Sf2.Remake.Content.Scenarios.FieldModSelection;

namespace Sf2.Remake.Content.Scenarios;

// Internal review only. Both pins come from independent review of the offline
// round trip, never from the selected files, their headers or a save.
internal sealed record PrivateVoyageMod(JsonElement? Delta, int Size, SaveComposition Composition)
{
    internal const string Base = "campaign-ending-tunnel-original-v1";
    internal static readonly FieldModRelease Voyage = new("continuous-voyage", 1);

    internal static PrivateVoyageMod Freeze(string gameplayPath, string basePath, string modRoot,
        string modSha256, FieldModRelease[] selected)
    {
        Validate(selected);
        if (selected.Length == 0) return new(null, 0, new(Base, []));
        if (selected.Length != 1 || selected[0] != Voyage)
            throw Error("unsupported-release", "selection", $"Select only {Voyage} or clear the selection.");
        byte[] data = FieldModFiles.Read(modRoot, basePath, Voyage, 1024 * 1024, gameplayPath);
        // This pin covers every nested action, map cell and operand, including the
        // shared hold entry. Typed instruction support alone grants no authority.
        if (!Matches(data, modSha256))
            throw Error("mod-mismatch", $"read.{Voyage}.file", $"Restore the reviewed {Voyage} or clear the selection.");
        // Matches verified this exact digest against the same bytes passed to Parse.
        return new(Parse(data), data.Length, new(Base, [new(Voyage.Id, Voyage.Version, modSha256.ToUpperInvariant())]));
    }

    internal static JsonElement Parse(byte[] data) =>
        FieldModDocument.Read(data, Voyage, Base, (root, requires) =>
        {
            Require(requires.Length == 0, "mod-dependencies", "requires");
            Require(Array(root, "capabilities").Select(c => c.GetString())
                .SequenceEqual(["field-program-v1", "paired-terrain-v1"]), "mod-capability", "capabilities", true);
            return root;
        });

    internal static void Apply(EffectiveFieldRows rows, JsonElement mod)
    {
        const string captain = "map44-1fb-entityevent7", init = "ms-map73-initfunction", passage = "grans-to-parmecia";
        int count = 0;
        foreach (var row in Array(mod, "replacePrograms"))
        {
            Object(row, "replacePrograms", "id", "instructions");
            string id = Id(row, "id");
            Require(id is captain or init, "unexported-target", "replacePrograms.id");
            Require(rows.Programs.TryGetValue(id, out var original), "missing-target", id);
            Require(original.Replacement is null, "target-conflict", id);
            rows.Programs[id] = original with { Replacement = row };
            count++;
        }
        Require(count == 2, "missing-target", "replacePrograms");
        var program = Addition(mod, "addPrograms", passage);
        Object(program, passage, "id", "instructions");
        Require(rows.Programs.TryAdd(passage, new(program)), "target-conflict", passage);
        var chart = PrivateVoyageSceneContent.Chart;
        var map = Addition(mod, "addMaps", chart.Value);
        Require(rows.Maps.TryAdd(chart, map), "target-conflict", chart.Value);
    }

    private static JsonElement Addition(JsonElement mod, string key, string id)
    {
        var additions = Array(mod, key).Take(2).ToArray();
        Require(additions.Length == 1 && Id(additions[0], "id") == id, "mod-addition", key);
        return additions[0];
    }
}
