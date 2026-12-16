using System.Security.Cryptography;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Application.Content.Scenarios;
using static Sf2.Remake.Content.Scenarios.FieldModSelection;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

// Display only. Keep file digests and the rest of a rejected record out of the UI.
public sealed class CampaignIdentity
{
    private readonly SaveComposition _composition;
    internal CampaignIdentity(SaveComposition composition) => _composition = composition;
    public string Base => _composition.Base;
    public IEnumerable<FieldModRelease> Mods => _composition.Mods.Select(mod => new FieldModRelease(mod.Id, mod.Version));

    public bool HasChangedFiles(CampaignIdentity current) => _composition.Mods.Any(saved =>
        current._composition.Mods.Any(mod => mod.Id == saved.Id && mod.Version == saved.Version && mod.Sha256 != saved.Sha256));

    public static CampaignIdentity? RequiredBy(SaveRecord record)
    {
        var compatibility = record switch
        {
            OpeningSaveRecord opening => opening.Data.Compatibility,
            FieldSnapshotRecord field => field.Data.Snapshot.Compatibility,
            BattleSaveRecord battle => battle.Data.Compatibility,
            _ => null,
        };
        return compatibility?.Composition is { } saved ? new(saved) : null;
    }
}

// Controlled host input. Only an independent review can supply the expected identities.
// A rejected request stays rejected for this launch, even if files subsequently appear.
public sealed class FrozenCampaignSelection
{
    private readonly string _gameplayPath;
    private readonly string _baseSha256;
    internal string BasePath { get; }
    internal PrivateVoyageMod? Admission { get; }
    public CampaignIdentity? Identity => Admission is null ? null : new(Admission.Composition);
    public ScenarioReadRejected? Rejection { get; }

    public FrozenCampaignSelection(string gameplayPath, string basePath, string baseSha256,
        string modRoot, string modSha256, params FieldModRelease[] selection)
    {
        _gameplayPath = gameplayPath;
        BasePath = basePath;
        _baseSha256 = baseSha256;
        try
        {
            if (!Path.IsPathFullyQualified(gameplayPath) || !Path.IsPathFullyQualified(basePath))
                throw Error("private-input-selection", "base.world", "Use absolute campaign and base paths.");
            Admission = PrivateVoyageMod.Freeze(gameplayPath, basePath, modRoot, modSha256,
                [.. selection.Take(MaxFiles + 1)]);
        }
        catch (AdmissionIssue issue) { Rejection = new(issue.Failure); }
    }

    internal void Verify(string gameplayPath, byte[] bytes)
    {
        Require(gameplayPath == _gameplayPath, "private-input-selection", "world");
        Require(bytes.Length + Admission!.Size <= 128 * 1024 * 1024, "document-size", "world");
        if (!Matches(bytes, _baseSha256)) throw Mismatch();
    }

    // Verify cache publication and reuse without allocating another world buffer.
    public ScenarioReadRejected? CheckBase()
    {
        if (Rejection is not null) return Rejection;
        try
        {
            using var stream = File.OpenRead(BasePath);
            if (stream.Length <= 128 * 1024 * 1024 &&
                Convert.ToHexString(SHA256.HashData(stream)).Equals(_baseSha256, StringComparison.OrdinalIgnoreCase))
                return null;
            return new(Mismatch().Failure);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        { return Rejected("content-read", "mods.base.world"); }
    }

    private static AdmissionIssue Mismatch() =>
        Error("base-mismatch", "base", $"Restore the reviewed {PrivateVoyageMod.Base} world.");
}
