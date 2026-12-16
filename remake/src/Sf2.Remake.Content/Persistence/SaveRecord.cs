using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Content.Persistence;

// Closed disk variants for New Game, settled field visits, and battle player input.
public abstract record SaveRecord(int FormatVersion, int Slot, long Sequence, DateTimeOffset SavedAt);
public sealed record OpeningSaveRecord(int FormatVersion, int Slot, long Sequence, DateTimeOffset SavedAt, OpeningSaveData Data)
    : SaveRecord(FormatVersion, Slot, Sequence, SavedAt)
{
    public const int TargetingVersion = 10;
    public static int VersionFor(OpeningSaveData data) => data.EnemyTargeting == EnemyTargeting.Normal ? 1 : TargetingVersion;
    internal bool IsCurrent => Data is { Recipe: OpeningSaveData.NewGameRecipe } && FormatVersion == VersionFor(Data);
}
public sealed record FieldSnapshotRecord(int Slot, long Sequence, DateTimeOffset SavedAt, FieldSnapshotData Data)
    : SaveRecord(VersionFor(Data), Slot, Sequence, SavedAt)
{
    public const int CurrentVersion = 8;
    public const int TargetingVersion = 11;
    private static int VersionFor(FieldSnapshotData data) =>
        data.Snapshot.Party.EnemyTargeting == EnemyTargeting.Normal ? CurrentVersion : TargetingVersion;
    internal bool IsCurrent => FormatVersion == VersionFor(Data);
    internal bool CanRestore => IsCurrent || FormatVersion == 6 && VersionFor(Data) == CurrentVersion;
}
public sealed record BattleSaveRecord(int Slot, long Sequence, DateTimeOffset SavedAt, BattleSaveData Data)
    : SaveRecord(VersionFor(Data), Slot, Sequence, SavedAt)
{
    public const int CurrentVersion = 9;
    public const int TargetingVersion = 12;
    private static int VersionFor(BattleSaveData data) =>
        data.Battle.Options.EnemyTargeting == EnemyTargeting.Normal && data.Story.Player.NextEnemyTargeting == EnemyTargeting.Normal
            ? CurrentVersion : TargetingVersion;
    internal bool IsCurrent => FormatVersion == VersionFor(Data);
    internal bool CanRestore => IsCurrent || FormatVersion is 2 or 4 or 5 or 7 && VersionFor(Data) == CurrentVersion;
}

public static class SaveRecordRestore
{
    public static SessionStartOutcome Restore(ScenarioDefinition definition, SaveRecord record, SessionRules rules) => record switch
    {
        OpeningSaveRecord opening when opening.IsCurrent => GameSession.RestoreNewGame(definition, opening.Data, rules),
        FieldSnapshotRecord field when field.CanRestore => GameSession.RestoreField(definition, field.Data, rules),
        BattleSaveRecord battle when battle.CanRestore => GameSession.RestoreBattle(definition, battle.Data, rules),
        _ => new SessionStartFailed(new(SessionFailureKind.ContentError, "save-version", "save", "Unsupported save version.")),
    };

    // The source is configured by the caller; payloads never select files or initialize a new party.
    public static SessionStartOutcome Restore(IScenarioSource source, SaveRecord record, SessionRules rules) => source.Read() switch
    {
        ExplorationReadAccepted admitted => Restore(admitted.Definition, record, rules),
        ScenarioReadRejected rejected => new SessionStartFailed(rejected.Failure),
        _ => new SessionStartFailed(new(SessionFailureKind.ContentError, "save-content-required", "save", "Restore requires configured content.")),
    };
}
