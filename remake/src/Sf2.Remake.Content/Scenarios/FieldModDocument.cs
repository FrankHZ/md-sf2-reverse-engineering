using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;
using static Sf2.Remake.Content.Scenarios.FieldModSelection;

namespace Sf2.Remake.Content.Scenarios;

internal sealed record FieldProgramReplacement(string Id, StoryInstruction[] Instructions);

internal sealed record FieldModDocument(FieldModRelease Release, FieldModRelease[] Requires, FieldProgramReplacement? Replacement)
{
    internal static FieldModDocument Parse(byte[] bytes, FieldModRelease expected)
        => Read(bytes, expected, "harbor-arrival-v1", (root, requires) => Harbor(root, expected, requires));

    private static FieldModDocument Harbor(JsonElement root, FieldModRelease expected, FieldModRelease[] requires)
    {
        var capabilities = Array(root, "capabilities").Take(2).ToArray();
        string? capability = capabilities.Length == 1 && capabilities[0].ValueKind == JsonValueKind.String
            ? capabilities[0].GetString() : null;
        Require(capability == "field-program-v1", "mod-capability",
            $"capabilities (expected field-program-v1, got {(FieldModRelease.ValidId(capability) ? capability : "invalid list")})", true);
        Require(!Array(root, "addPrograms").Any(), "unsupported-addition", "addPrograms", true);
        Require(!Array(root, "addMaps").Any(), "unsupported-addition", "addMaps", true);

        FieldProgramReplacement? replacement = null;
        foreach (var row in Array(root, "replacePrograms"))
        {
            Object(row, "replacePrograms", "id", "instructions");
            string target = Identifier(row, "id");
            Require(target == "ledger", "unexported-target", $"replacePrograms.{target}");
            Require(replacement is null, "target-conflict", "replacePrograms");
            var body = Array(row, "instructions").Select(Instruction).ToArray();
            Require(body.Length is >= 1 and <= 65536, "program-length", "instructions");
            replacement = new(target, body);
        }
        return new(expected, requires, replacement);
    }

    internal static T Read<T>(byte[] bytes, FieldModRelease expected, string expectedBase,
        Func<JsonElement, FieldModRelease[], T> admit)
    {
        string field = $"read.{expected}";
        try
        {
            var root = JsonElement.Parse(bytes, new JsonDocumentOptions
                { MaxDepth = 32, AllowDuplicateProperties = false });
            Object(root, "document", "format", "id", "version", "base", "requires", "capabilities",
                "replacePrograms", "addPrograms", "addMaps");
            int format = Number(root, "format", 1, int.MaxValue);
            Require(format == 1, "mod-format", $"format (expected 1, got {format})");
            var release = ReleaseOf(root);
            Require(release == expected, "release-mismatch", $"release (expected {expected}, got {release})");
            string basis = Identifier(root, "base");
            Require(basis == expectedBase, "base-mismatch", $"base (expected {expectedBase}, got {basis})");
            var requires = new List<FieldModRelease>();
            foreach (var row in Array(root, "requires"))
            {
                Require(requires.Count < 8, "dependency-count", "requires");
                Object(row, "requires", "id", "version");
                var dependency = ReleaseOf(row);
                Require(requires.All(r => r.Id != dependency.Id), "duplicate-dependency", $"requires.{dependency}");
                requires.Add(dependency);
            }

            return admit(root, requires.ToArray());
        }
        catch (AdmissionIssue issue)
        {
            throw Error(issue.Failure.Code, $"{field}.{issue.Failure.Field}",
                "Correct the Mod document or remove the selection.", issue.Failure.Kind);
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            throw Error("mod-json", field, "Supply valid UTF-8 JSON with unique keys and depth at most 32.");
        }
    }

    private static string Identifier(JsonElement row, string key)
    {
        string id = Text(row, key);
        Require(FieldModRelease.ValidId(id), "identifier", key);
        return id;
    }

    private static FieldModRelease ReleaseOf(JsonElement row) =>
        new(Identifier(row, "id"), Number(row, "version", 1, int.MaxValue));

    private static StoryInstruction Instruction(JsonElement row, int index)
    {
        try
        {
            Require(row.ValueKind == JsonValueKind.Object && row.TryGetProperty("op", out _), "missing-field", "op");
            Require(Text(row, "op") is "wait-ticks" or "set-flag" or "return", "mod-instruction", "op", true);
            return ExplorationContentReader.ReadInstruction(row);
        }
        catch (AdmissionIssue issue)
        {
            throw new AdmissionIssue(issue.Failure with { Field = $"ledger.instructions[{index}].{issue.Failure.Field}" });
        }
    }
}
