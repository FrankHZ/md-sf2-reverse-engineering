using System.Text.Json;

namespace Sf2.Remake.Content.Persistence;

// Check before binding. A missing mixed-pair zero must never turn into a Normal default,
// and unsupported progress must remain protected when an older backup is available.
internal static class EnemyTargetingWire
{
    internal static void RequireShape(JsonElement root, int version)
    {
        var data = Member(root, "data");
        bool valid = version switch
        {
            1 or OpeningSaveRecord.TargetingVersion =>
                Choice(data) == (version == 1 ? null : 1),
            6 or FieldSnapshotRecord.CurrentVersion or FieldSnapshotRecord.TargetingVersion =>
                Choice(Member(data, "party")) == (version == FieldSnapshotRecord.TargetingVersion ? 1 : null),
            _ => (Choice(Member(Member(data, "battle"), "options")),
                  Choice(Member(Member(data, "story"), "player"), "nextEnemyTargeting")) switch
            {
                (null, null) => version != BattleSaveRecord.TargetingVersion,
                (1, 0 or 1) or (0, 1) => version == BattleSaveRecord.TargetingVersion,
                _ => false,
            },
        };
        if (!valid) throw new SaveFormatException("save-version");
    }

    private static JsonElement Member(JsonElement owner, string key) =>
        owner.ValueKind == JsonValueKind.Object && owner.TryGetProperty(key, out var value) ? value : default;

    private static int? Choice(JsonElement owner, string key = "enemyTargeting")
    {
        var value = Member(owner, key);
        if (value.ValueKind == JsonValueKind.Undefined) return null;
        if (value.ValueKind == JsonValueKind.Null) throw new SaveFormatException("save-null-value");
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out int code))
            throw new SaveFormatException("save-version");
        return code;
    }
}
