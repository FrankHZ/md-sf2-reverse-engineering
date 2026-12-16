using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

public readonly record struct FieldModRelease(string Id, int Version)
{
    internal static bool ValidId(string? id) => id is not null && Regex.IsMatch(id, @"\A[a-z][a-z0-9-]{0,63}\z");

    public override string ToString() => $"{Id}@{Version}";
}

internal sealed class FieldModSelection(string basePath, string root, FieldModRelease[] mods)
{
    // Authority for the ledger export is the reviewed format-8 file, never an input's package name.
    private const string HarborSha256 = "034D41E528536D57D741C64BEA28C34BAB55DC91256DDB827F57A51F26E9FFD8";

    internal const int MaxFiles = 8;
    private readonly FieldModRelease[] _selected = [.. mods.Take(MaxFiles + 1)];

    internal static Dictionary<string, int> Validate(FieldModRelease[] selected)
    {
        if (selected.Length > MaxFiles)
            throw Error("selection-size", "selection", "Select at most eight releases.");

        var versions = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var mod in selected)
        {
            if (!FieldModRelease.ValidId(mod.Id) || mod.Version < 1)
                throw Error("invalid-release", "selection", "Use a valid ID and a positive release number.");
            if (!versions.TryAdd(mod.Id, mod.Version))
                throw Error("duplicate-selection", "selection", $"Select only one of {mod.Id}@{versions[mod.Id]} and {mod}.");
        }

        return versions;
    }

    internal ExplorationReadAccepted Read(byte[] bytes)
    {
        if (!Matches(bytes, HarborSha256))
            throw Error("base-mismatch", "base", "Restore the reviewed harbor-arrival-v1 file.");
        var versions = Validate(_selected);
        int remaining = 1024 * 1024;
        var pending = new List<FieldModDocument>();
        foreach (var mod in _selected.OrderBy(m => m.Id, StringComparer.Ordinal))
        {
            byte[] data = FieldModFiles.Read(root, basePath, mod, remaining);
            remaining -= data.Length;
            var document = FieldModDocument.Parse(data, mod);
            foreach (var dependency in document.Requires)
                if (!versions.TryGetValue(dependency.Id, out int actual) || actual != dependency.Version)
                    throw Error("missing-dependency", $"{mod}.requires",
                        $"Select {dependency} (selected version {(actual == 0 ? "absent" : actual)}).");
            pending.Add(document);
        }

        // The first ready row in ordinal order wins the tie, never a conflicting target.
        FieldModDocument? writer = null;
        var resolved = new HashSet<FieldModRelease>();
        while (pending.Count > 0)
        {
            var next = pending.Find(row => row.Requires.All(resolved.Contains));
            if (next is null)
                throw Error("dependency-cycle", "selection.requires",
                    $"Break the cycle among {string.Join(", ", pending.Select(p => p.Release))}.");
            pending.Remove(next);
            resolved.Add(next.Release);
            if (next.Replacement is null) continue;
            if (writer is not null)
                throw Error("target-conflict", "program.ledger", $"Disable either {writer.Release} or {next.Release}.");
            writer = next;
        }

        using var documentBase = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 32 });
        try { return ExplorationContentReader.ReadAuthored(documentBase.RootElement, writer?.Replacement); }
        catch (AdmissionIssue issue) when (writer is not null)
        {
            throw Error(issue.Failure.Code, $"link.{writer.Release}.ledger.{issue.Failure.Field}",
                "Correct the replacement and reload.", issue.Failure.Kind);
        }
    }

    internal static bool Matches(byte[] bytes, string reviewedSha256) =>
        Convert.ToHexString(SHA256.HashData(bytes)).Equals(reviewedSha256, StringComparison.OrdinalIgnoreCase);

    internal static AdmissionIssue Error(string code, string field, string repair,
        SessionFailureKind kind = SessionFailureKind.ContentError) =>
        new(new(kind, code, $"mods.{field}", repair));
}
