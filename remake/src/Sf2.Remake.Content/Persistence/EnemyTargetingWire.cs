using System.Text.Json;

namespace Sf2.Remake.Content.Persistence;

// Check before binding. A missing mixed-pair zero must never turn into a Normal default,
// and unsupported progress must remain protected when an older backup is available.
internal static class EnemyTargetingWire
{
    internal static void RequireShape(JsonElement root, int version)
    {
        var data = Member(root, "data");
        var party = Member(data, "party");
        var battle = Member(data, "battle");
        var story = Member(data, "story");
        var player = Member(story, "player");
        bool fieldTrial = version == FieldSnapshotRecord.FairyWoodsVersion;
        bool battleTrial = version == BattleSaveRecord.FairyWoodsVersion;
        int? best = Choice(Member(data, "registers"), "fairyWoodsBest");
        int? retained = Choice(story, "fairyWoodsBest");
        int? steps = Choice(story, "fairyWoodsSteps");
        if (best.HasValue != fieldTrial || (retained.HasValue || steps.HasValue) != battleTrial ||
            best < 0 || retained < 0 || steps < 0 ||
            battleTrial && steps.HasValue != (Member(battle, "encounter") is { ValueKind: JsonValueKind.String } id && id.GetString() == "battle-44"))
            throw new SaveFormatException("save-version");

        static bool HasOrders(JsonElement owner) => Member(owner, "mithrilOrders").ValueKind != JsonValueKind.Undefined;
        if (!fieldTrial && HasOrders(party) != (version == FieldSnapshotRecord.MithrilVersion) ||
            !battleTrial && HasOrders(Member(battle, "custody")) != (version == BattleSaveRecord.MithrilVersion))
            throw new SaveFormatException("save-version");

        var next = party.ValueKind == JsonValueKind.Object ? Choice(party) : Choice(player, "nextEnemyTargeting");
        bool valid = version switch
        {
            1 => Choice(data) is null,
            OpeningSaveRecord.TargetingVersion => Choice(data) == 1,
            OpeningSaveRecord.DifficultyVersion => Choice(data) is >= 2 and <= 5,
            6 or FieldSnapshotRecord.CurrentVersion => next is null,
            FieldSnapshotRecord.TargetingVersion => next == 1,
            FieldSnapshotRecord.DifficultyVersion => next is >= 2 and <= 5,
            FieldSnapshotRecord.FairyWoodsVersion => HasOrders(party) ? next is >= 0 and <= 5 : next is null or >= 1 and <= 5,
            FieldSnapshotRecord.MithrilVersion => next is >= 0 and <= 5,
            _ => (Choice(Member(battle, "options")), next) switch
            {
                (null, null) => version is 2 or 4 or 5 or 7 or BattleSaveRecord.CurrentVersion,
                (1, 0 or 1) or (0, 1) => version is BattleSaveRecord.TargetingVersion or BattleSaveRecord.MithrilVersion or BattleSaveRecord.FairyWoodsVersion,
                (0, 0) => version is BattleSaveRecord.MithrilVersion or BattleSaveRecord.FairyWoodsVersion,
                (>= 0 and <= 5, >= 2 and <= 5) => version is BattleSaveRecord.DifficultyVersion or BattleSaveRecord.MithrilVersion or BattleSaveRecord.FairyWoodsVersion,
                _ => false,
            },
        };
        if (!valid) throw new SaveFormatException("save-version");

        var carry = Member(Member(party.ValueKind == JsonValueKind.Object ? party : player, "retainedEnemy143"), "actor");
        bool modern = next >= 2;
        if (carry.ValueKind == JsonValueKind.Object) RequireOrigin(carry, modern, required: modern);
        // The bound deployment identifies board slot 143 during detached restore.
        if (Member(battle, "actors") is { ValueKind: JsonValueKind.Array } actors)
            foreach (var actor in actors.EnumerateArray()) RequireOrigin(actor, modern, required: false);
    }

    private static void RequireOrigin(JsonElement actor, bool modern, bool required)
    {
        var value = Member(actor, "superBase");
        if (value.ValueKind == JsonValueKind.Null) throw new SaveFormatException("save-null-value");
        if (value.ValueKind == JsonValueKind.Undefined && !required) return;
        if (!modern || value.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
            throw new SaveFormatException("save-version");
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
