using static Sf2.Remake.GodotAdapter.Previews.DesignPreview;
using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.GodotAdapter;

internal sealed partial class PreviewAssetPreloader
{
    private readonly object _mockSaveLock = new();
    private bool _mockSavesClosed;
    private string? _previewSaveRoot;
    private string? _previewSaveNamespace;

    internal (string Root, string Namespace)? PreviewSaveStore =>
        _previewSaveRoot is not null && _previewSaveNamespace is not null
            ? (_previewSaveRoot, _previewSaveNamespace)
            : null;

    internal IScenarioSource? CreateCampaignRestoreSource() =>
        _campaignBaseTask is { } task ? new DeferredPreviewScenarioSource(task) : null;

    internal void CleanupMockSaves()
    {
        // Wait only for an in-flight write. A late campaign read cannot recreate the directory.
        lock (_mockSaveLock) _mockSavesClosed = true;
        if (_previewSaveRoot is null || _previewSaveNamespace is null) return;
        string path = Path.Combine(_previewSaveRoot, _previewSaveNamespace);
        try
        {
            if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            GD.PushWarning($"DesignPreview: failed to clean mock saves: {error.Message}");
        }
    }

    private void EnsureMockSaveStorePath()
    {
        if (_previewSaveRoot is not null) return;
        _previewSaveRoot = ProjectSettings.GlobalizePath("user://design-preview");
        _previewSaveNamespace = "mock-" + Guid.NewGuid().ToString("N")[..10];
    }

    private void SeedMockSaves(ExplorationReadAccepted world)
    {
        if (_previewSaveRoot is null || _previewSaveNamespace is null) return;
        string openingDir = Path.Combine(_previewSaveRoot, _previewSaveNamespace, "sf2-opening");
        try
        {
            var now = DateTimeOffset.UtcNow;
            (int Slot, string Map, int X, int Y, byte Facing, int[] Flags, byte Level, uint Gold,
                TimeSpan Age, bool CorruptPrimaryWithBackup)[] specs =
            [
                (1, "map-3", 8, 20, 1, GransealFlags, 1, 120, TimeSpan.FromDays(3), false),
                (2, "map-19", 16, 6, 1, Map19DialogueFlags, 4, 480, TimeSpan.FromDays(2), false),
                (3, "map-26", 11, 36, 1, Map26Flags, 7, 1350, TimeSpan.FromHours(18), false),
                (4, "map-26", 4, 36, 1, Map26Flags, 10, 2240, TimeSpan.FromHours(9), false),
                (5, "map-3", 12, 22, 2, GransealFlags, 13, 3860, TimeSpan.FromHours(4), false),
                (6, "map-19", 16, 6, 0, Map19DialogueFlags, 16, 5120, TimeSpan.FromHours(2), false),
                (7, "map-26", 11, 36, 1, Map26Flags, 18, 6400, TimeSpan.FromMinutes(45), true),
                (8, "map-3", 8, 20, 1, GransealFlags, 20, 8950, TimeSpan.FromMinutes(12), false),
            ];

            foreach (var spec in specs)
            {
                var snapshot = CaptureMockSlot(world, spec.Map, spec.X, spec.Y, spec.Facing, spec.Flags,
                    spec.Level, spec.Gold);
                var record = new FieldSnapshotRecord(spec.Slot, 1, now - spec.Age, snapshot);
                byte[] bytes = OpeningSaveJson.WriteRecord(record);
                lock (_mockSaveLock)
                {
                    if (_mockSavesClosed) return;
                    Directory.CreateDirectory(openingDir);
                    string primaryPath = Path.Combine(openingDir, $"slot{spec.Slot}.json");
                    if (spec.CorruptPrimaryWithBackup)
                    {
                        File.WriteAllBytes(Path.ChangeExtension(primaryPath, ".bak"), bytes);
                        bytes = "{ \"corrupt\": "u8.ToArray();
                    }
                    File.WriteAllBytes(primaryPath, bytes);
                }
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidOperationException or KeyNotFoundException)
        {
            GD.PushWarning($"DesignPreview: mock save seeding failed: {error.GetType().Name}: {error.Message}");
        }
    }

    private static FieldSnapshotData CaptureMockSlot(
        ExplorationReadAccepted world, string map, int x, int y, byte facing, int[] flags,
        byte level, uint gold)
    {
        var baseParty = world.Start.Party;
        var actors = baseParty.Actors.Select(actor =>
            actor.Actor.Value == "ally-0" && actor.Progress is { } progress
                ? actor with { Progress = progress with { Level = level } }
                : actor).ToArray();
        var party = new BattleStartInput(baseParty.Encounter, actors, baseParty.MainSeed,
            baseParty.ThinkingSeed, gold, baseParty.NewBattle, baseParty.ActiveAllies, baseParty.ItemCustody);
        var derived = DeriveCampaignStart(world, map, x, y, facing, flags, party);
        var session = Start(derived);
        Advance(session, _ => session.QueryFieldSnapshot().Error is not
            ("field-visit-action-pending" or "field-visit-sprite-pending"));
        var capture = session.CaptureFieldSnapshot(session.Current.SessionId, session.Current.Revision);
        return capture.Data ?? throw new InvalidOperationException(capture.Error);
    }

    private sealed class DeferredPreviewScenarioSource(Task<ScenarioReadResult> task) : IScenarioSource
    {
        public ScenarioReadResult Read() => task.GetAwaiter().GetResult();
    }
}
