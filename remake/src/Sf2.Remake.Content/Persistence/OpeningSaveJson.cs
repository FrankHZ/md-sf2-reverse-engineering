using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Content.Persistence;

public sealed class SaveFormatException(string code) : Exception(code)
{ public string Code { get; } = code; }

public static class OpeningSaveJson
{
    public const int MaximumBytes = 1024 * 1024;
    private sealed record Envelope(string Payload, string Sha256);
    // Preserve the original v1 property order despite the shared in-memory record base.
    private sealed record NewGameRecord(int FormatVersion, int Slot, long Sequence, DateTimeOffset SavedAt, OpeningSaveData Data);
    private static readonly JsonSerializerOptions Options = new()
    {
        Converters = { new MithrilOrdersConverter() },
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { info =>
            {
                bool sparseStats = info.Type == typeof(BattleCurrentStats);
                foreach (var property in info.Properties)
                {
                    if (sparseStats) property.ShouldSerialize = (_, value) => value is not null;
                    property.IsRequired = !(sparseStats ||
                        info.Type == typeof(OpeningSaveData) && property.Name == "enemyTargeting" ||
                        info.Type == typeof(BattleSaveWire.Options) && property.Name == "enemyTargeting" ||
                        info.Type == typeof(BattleSaveWire.Player) && property.Name == "nextEnemyTargeting" ||
                        info.Type == typeof(BattleSaveWire.Actor) && property.Name is "lastRefreshCounters" or "superBase" ||
                        info.Type == typeof(BattleSaveWire.Data) && property.Name is "hasClassTerms" or "layoutWords" ||
                        info.Type == typeof(SavedAlly) && property.Name is "baseMove" or "currentStats" ||
                        info.Type == typeof(BattleSaveWire.Progress) && property.Name is "classId" or "baseMove" or "currentStats" ||
                        info.Type == typeof(BattleSaveWire.Custody) && property.Name is "depot" or "mithrilOrders" ||
                        info.Type == typeof(BattleSaveWire.Story) && property.Name is "raft" or "fairyWoodsBest" or "fairyWoodsSteps" ||
                        info.Type == typeof(BattleSaveWire.Player) && property.Name == "retainedEnemy143" ||
                        info.Type == typeof(BattleSaveWire.Data) && property.Name == "enemyDefinitions");
                }
                ConfigureCompatibility(info);
                RejectUnknownMembers(info);
            } } },
        MaxDepth = 32,
    };
    private static readonly JsonSerializerOptions BattleOptions = CreateBattleOptions(false);
    private static readonly JsonSerializerOptions SnapshotOptions = CreateSnapshotOptions(false);
    private static readonly JsonSerializerOptions LegacyBattleOptions = CreateBattleOptions(true);
    private static readonly JsonSerializerOptions LegacySnapshotOptions = CreateSnapshotOptions(true);

    private static void ConfigureCompatibility(JsonTypeInfo info)
    {
        if (info.Type != typeof(SaveCompatibility)) return;
        // CheckKeys rejects explicit null. Only a legacy record may omit the member.
        info.Properties.Single(p => p.Name == "composition").IsRequired = false;
        info.OnDeserialized = value =>
        {
            var compatibility = (SaveCompatibility)value;
            if (compatibility.Profile == SaveCompatibility.LegacyProfile && compatibility.Composition is null) return;
            if (compatibility.Profile is not (SaveCompatibility.LegacyProfile or SaveCompatibility.ComposedProfile))
                throw new SaveFormatException("save-version");
            if (compatibility.Profile != SaveCompatibility.ComposedProfile ||
                compatibility.Composition is not { } composition || !FieldModRelease.ValidId(composition.Base) ||
                composition.Mods.Count > FieldModSelection.MaxFiles)
                throw new SaveFormatException("save-composition");

            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var mod in composition.Mods)
                if (mod is null || !FieldModRelease.ValidId(mod.Id) || !ids.Add(mod.Id) || mod.Version < 1 ||
                    mod.Sha256 is not { Length: 64 } || !mod.Sha256.All(char.IsAsciiHexDigitUpper))
                    throw new SaveFormatException("save-composition");
        };
    }

    private static void RejectUnknownMembers(JsonTypeInfo info)
    {
        if (info.Kind != JsonTypeInfoKind.Object) return;
        // Reject unknown members as a compatibility failure, without binding by exception message.
        info.UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip;
        var unknown = info.CreateJsonPropertyInfo(typeof(Dictionary<string, JsonElement>), "unknown");
        unknown.IsExtensionData = true;
        unknown.Get = _ => null;
        unknown.Set = (_, _) => throw new SaveFormatException("save-shape");
        info.Properties.Add(unknown);
    }

    private static JsonSerializerOptions CreateSnapshotOptions(bool legacy)
    {
        var options = new JsonSerializerOptions(Options)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { FieldSnapshotWire.Configure, ConfigureCompatibility, RejectUnknownMembers } },
        };
        options.Converters.Add(new DepotConverter(legacy));
        options.Converters.Add(new BattlePositionConverter());
        options.Converters.Add(new FieldSnapshotWire.MapConverter());
        options.Converters.Add(new FieldSnapshotWire.SetupConverter());
        options.Converters.Add(new FieldSnapshotWire.EntityConverter());
        options.Converters.Add(new RetainedEnemyConverter());
        return options;
    }

    private static JsonSerializerOptions CreateBattleOptions(bool legacy)
    {
        var options = new JsonSerializerOptions(Options);
        options.Converters.Add(new DepotConverter(legacy));
        options.Converters.Add(new BattlePositionConverter());
        options.Converters.Add(new PresenceConverter<byte>());
        options.Converters.Add(new PresenceConverter<ushort>());
        options.Converters.Add(new PresenceConverter<int>());
        options.Converters.Add(new PresenceConverter<bool>());
        options.Converters.Add(new PresenceConverter<string>());
        options.Converters.Add(new PresenceConverter<Sf2.Remake.Domain.Maps.MapPosition>());
        options.Converters.Add(new PresenceConverter<Sf2.Remake.Domain.Battles.SavedBattleRegions>());
        options.Converters.Add(new PresenceConverter<BattleSaveWire.Credit>());
        options.Converters.Add(new PresenceConverter<BattleSaveWire.Visuals>());
        options.Converters.Add(new PresenceConverter<BattleSaveWire.Progress>());
        options.Converters.Add(new PresenceConverter<BattleSaveWire.Loadout>());
        options.Converters.Add(new PresenceConverter<BattleSaveWire.Anchor>());
        options.Converters.Add(new RetainedEnemyConverter());
        return options;
    }

    private sealed class MithrilOrdersConverter : JsonConverter<MithrilOrders>
    {
        public override MithrilOrders Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
        {
            var orders = new MithrilOrders(JsonSerializer.Deserialize<ushort[]>(ref reader, options) ?? throw new JsonException());
            return orders.IsEmpty ? throw new SaveFormatException("save-version") : orders;
        }

        public override void Write(Utf8JsonWriter writer, MithrilOrders value, JsonSerializerOptions options) =>
            JsonSerializer.Serialize(writer, value.ToArray(), options);
    }

    private sealed class DepotConverter(bool legacy) : JsonConverter<SavedDepot>
    {
        public override SavedDepot Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
        {
            if (!legacy)
                return new SavedDepot.Current(new(JsonSerializer.Deserialize<DepotStack[]>(ref reader, options)
                    ?? throw new JsonException()));
            // Preserve order and duplicates until restore checks the installed campaign.
            var items = JsonSerializer.Deserialize<List<byte>>(ref reader, options);
            if (items is null) throw new JsonException();
            if (items.Count > DepotStacks.Capacity || items.Any(item => item >= 127))
            {
                // Preserve v6 semantic rejection. A valid backup cannot repair this primary.
                if (options == LegacySnapshotOptions) throw new SaveFormatException("save-depot");
                throw new JsonException();
            }
            return new SavedDepot.Legacy(items.AsReadOnly());
        }

        public override void Write(Utf8JsonWriter writer, SavedDepot value, JsonSerializerOptions options)
        {
            if (value is not SavedDepot.Current current) throw new SaveFormatException("save-version");
            JsonSerializer.Serialize(writer, current.Stacks, options);
        }
    }

    // Field and battle recipes share the same finite actor wire representation.
    private sealed class RetainedEnemyConverter : JsonConverter<SavedRetainedEnemySlot>
    {
        public override SavedRetainedEnemySlot Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options) =>
            BattleSaveWire.DecodeCarry(JsonSerializer.Deserialize<BattleSaveWire.SlotCarry>(ref reader, BattleOptions)
                ?? throw new SaveFormatException("save-retained-enemy-shape"));
        public override void Write(Utf8JsonWriter writer, SavedRetainedEnemySlot value, JsonSerializerOptions options) =>
            JsonSerializer.Serialize(writer, BattleSaveWire.EncodeCarry(value), BattleOptions);
    }

    // One encoding: UTF-8 JSON record, base64 payload, SHA-256 over those exact decoded bytes.
    public static byte[] WriteRecord(SaveRecord record)
    {
        byte[] payload = record switch
        {
            OpeningSaveRecord opening when opening.IsCurrent => JsonSerializer.SerializeToUtf8Bytes(
                new NewGameRecord(opening.FormatVersion, opening.Slot, opening.Sequence, opening.SavedAt, opening.Data), Options),
            FieldSnapshotRecord snapshot when snapshot.IsCurrent =>
                JsonSerializer.SerializeToUtf8Bytes(FieldSnapshotWire.Encode(snapshot), SnapshotOptions),
            BattleSaveRecord battle when battle.IsCurrent =>
                JsonSerializer.SerializeToUtf8Bytes(BattleSaveWire.Encode(battle), BattleOptions),
            _ => throw new SaveFormatException("save-version"),
        };
        byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(new Envelope(Convert.ToBase64String(payload),
            Convert.ToHexString(SHA256.HashData(payload))), Options);
        if (bytes.Length > MaximumBytes) throw new SaveFormatException("save-too-large");
        _ = ReadRecord(bytes, record.Slot);
        return bytes;
    }

    public static SaveRecord ReadRecord(byte[] bytes, int slot) => ReadRecord(bytes, (int?)slot);

    public static SaveRecord ReadRecord(byte[] bytes, int? slot)
    {
        if (bytes.Length == 0 || bytes.Length > MaximumBytes) throw new SaveFormatException("save-size");
        try
        {
            var envelope = Bind<Envelope>(bytes, Options);
            byte[] payload = Convert.FromBase64String(envelope.Payload);
            if (!string.Equals(envelope.Sha256, Convert.ToHexString(SHA256.HashData(payload)), StringComparison.Ordinal))
                throw new SaveFormatException("save-checksum");
            // Classify the top-level version before visiting or binding its typed payload. A future
            // version's unfamiliar/null data must remain protected from corrupt-primary recovery.
            using var document = JsonDocument.Parse(payload, new JsonDocumentOptions { MaxDepth = 32 });
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw new SaveFormatException("save-malformed");
            var format = SingleMember(root, "formatVersion");
            if (format.ValueKind != JsonValueKind.Number || !format.TryGetInt32(out int version))
                throw new SaveFormatException("save-version");
            if (version is 1 or OpeningSaveRecord.TargetingVersion or OpeningSaveRecord.DifficultyVersion) RequireNewGamePayload(root);
            // An unsupported battle kind is also an unavailable reader, never a corrupt older save.
            else if (version is 2 or 4 or 5 or 7 or BattleSaveRecord.CurrentVersion or BattleSaveRecord.TargetingVersion or
                BattleSaveRecord.DifficultyVersion or BattleSaveRecord.MithrilVersion or BattleSaveRecord.FairyWoodsVersion)
            {
                var kind = SingleMember(root, "kind");
                if (kind.ValueKind != JsonValueKind.String || kind.GetString() != "battle-player-input")
                    throw new SaveFormatException("save-kind");
                if (version is 2 or 4 or 5 && root.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Object &&
                    data.TryGetProperty("layoutWords", out _)) throw new SaveFormatException("save-battle-layout");
            }
            else if (version is not (6 or FieldSnapshotRecord.CurrentVersion or FieldSnapshotRecord.TargetingVersion or
                FieldSnapshotRecord.DifficultyVersion or FieldSnapshotRecord.MithrilVersion or FieldSnapshotRecord.FairyWoodsVersion))
                throw new SaveFormatException("save-version");

            EnemyTargetingWire.RequireShape(root, version);
            SaveRecord record = version switch
            {
                1 or OpeningSaveRecord.TargetingVersion or OpeningSaveRecord.DifficultyVersion => Bind<OpeningSaveRecord>(payload, Options),
                6 or FieldSnapshotRecord.CurrentVersion or FieldSnapshotRecord.TargetingVersion or
                    FieldSnapshotRecord.DifficultyVersion or FieldSnapshotRecord.MithrilVersion or FieldSnapshotRecord.FairyWoodsVersion =>
                    FieldSnapshotWire.Decode(Bind<FieldSnapshotWire.Record>(payload, version == 6 ? LegacySnapshotOptions : SnapshotOptions)),
                _ => BattleSaveWire.Decode(Bind<BattleSaveWire.Record>(payload,
                    version is 2 or 4 or 5 or 7 ? LegacyBattleOptions : BattleOptions)),
            };
            if (record.Slot <= 0 || slot.HasValue && record.Slot != slot || record.Sequence < 1 || record.SavedAt.Offset != TimeSpan.Zero)
                throw new SaveFormatException("save-header");
            return record;
        }
        catch (Exception error) when (error is JsonException or FormatException or ArgumentException)
        { throw new SaveFormatException("save-malformed"); }
    }

    private static void RequireNewGamePayload(JsonElement root)
    {
        var data = SingleMember(root, "data");
        if (data.ValueKind != JsonValueKind.Object) throw new SaveFormatException("save-malformed");
        var recipe = SingleMember(data, "recipe");
        if (recipe.ValueKind != JsonValueKind.String || recipe.GetString() != OpeningSaveData.NewGameRecipe)
            throw new SaveFormatException("save-version");
        // Older v1 writers could omit these operands. Their absence must not make a slot recoverable as corrupt.
        if (!data.TryGetProperty("names", out _) || !data.TryGetProperty("depot", out _))
            throw new SaveFormatException("save-version");
    }

    private static JsonElement SingleMember(JsonElement element, string name)
    {
        var members = element.EnumerateObject().Where(property => property.NameEquals(name)).ToArray();
        if (members.Length != 1)
            throw new SaveFormatException(members.Length == 0 ? "save-malformed" : "save-duplicate-key");
        return members[0].Value;
    }

    private static T Bind<T>(byte[] bytes, JsonSerializerOptions options) where T : class
    {
        // Identify an unknown member even when its value is null. For known typed members keep
        // the original null diagnostic, including non-nullable numbers rejected by the binder.
        try { CheckKeys(bytes); }
        catch (SaveFormatException error) when (error.Code == "save-null-value")
        {
            try { JsonSerializer.Deserialize<T>(bytes, options); }
            catch (JsonException) { }
            catch (SaveFormatException known) when (known.Code != "save-shape") { }
            throw;
        }
        return JsonSerializer.Deserialize<T>(bytes, options) ?? throw new SaveFormatException("save-empty");
    }

    private static void CheckKeys(byte[] bytes)
    {
        using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 32 });
        Visit(document.RootElement);
        static void Visit(JsonElement value)
        {
            if (value.ValueKind == JsonValueKind.Null) throw new SaveFormatException("save-null-value");
            if (value.ValueKind == JsonValueKind.Object)
            {
                var keys = new HashSet<string>(StringComparer.Ordinal);
                foreach (var property in value.EnumerateObject())
                {
                    if (!keys.Add(property.Name)) throw new SaveFormatException("save-duplicate-key");
                    Visit(property.Value);
                }
            }
            else if (value.ValueKind == JsonValueKind.Array)
                foreach (var item in value.EnumerateArray())
                { if (item.ValueKind == JsonValueKind.Null) throw new SaveFormatException("save-null-value"); Visit(item); }
        }
    }
}
