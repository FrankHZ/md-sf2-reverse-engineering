using System.Text.Json;
using System.Text.Json.Serialization;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Content.Persistence;

// Finite battle wire recipe shared by all supported battle versions. No runtime types, paths, computed properties or constructor defaults.
internal static class BattleSaveWire
{
    internal sealed record Record(int FormatVersion, int Slot, long Sequence, DateTimeOffset SavedAt, string Kind, Data Data);
    internal sealed record Data(SaveCompatibility Compatibility, int BattleRecipeRevision, SavedBattleRoute Route, Battle Battle, Story Story,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<byte>? EnemyDefinitions = null,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? HasClassTerms = null,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<ushort>? LayoutWords = null);
    internal sealed record Battle(string Encounter, IReadOnlyList<Actor> Actors, uint MainSeed, uint ThinkingSeed,
        int Round, IReadOnlyList<Turn> Queue, int Cursor, uint Gold, Options Options,
        Presence<SavedBattleRegions> Regions, Presence<Credit> DeathCredit, Custody Custody, Presence<Visuals> Visuals);
    internal sealed record Actor(string ActorId, Presence<MapPosition> Position, MapPosition DeploymentPosition,
        byte Facing, ushort Hp, byte Mp, Presence<byte> Exp, Presence<ushort> Kills, Presence<ushort> Defeats,
        ushort Status, bool Initialized, byte Attack, Presence<ushort> ActivationWord, byte AiMemory,
        Presence<byte> PrimaryOrder, Presence<byte> SecondaryOrder, Presence<string> LastTarget,
        Presence<Progress> Progress, Presence<Loadout> Loadout,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ushort? LastRefreshCounters = null,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? SuperBase = null);
    internal sealed record Turn(Presence<string> Actor, byte AlteredAgility);
    internal sealed record Options(byte Difficulty, bool AllyAutoBattle, bool OpponentControl, Presence<ushort> MissingCandidateAllyWord,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] EnemyTargeting? EnemyTargeting);
    internal sealed record Credit(Presence<string> Ally);
    internal sealed record Custody(IReadOnlyList<byte> OnceFlags, IReadOnlyList<SavedDeal> Deals)
    {
        public SavedDepot? Depot { get; init; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public MithrilOrders? MithrilOrders { get; init; }
    }
    internal sealed record Visual(int Slot, string Appearance, MapPosition Position, byte Facing);
    internal sealed record Visuals(IReadOnlyDictionary<string, int> Aliases, IReadOnlyList<Visual> Records);
    internal sealed record Loadout(IReadOnlyList<ushort> Items, IReadOnlyList<byte> Spells);
    internal sealed record Progress(byte Level, ushort MaxHp, byte MaxMp, byte BaseAttack, byte Defense, byte Agility,
        IReadOnlyList<SpellRef> Spells, Presence<Loadout> SourceLoadout,
          [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] byte? ClassId = null,
          [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] byte? BaseMove = null,
          [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] BattleCurrentStats? CurrentStats = null);
    internal sealed record Retained(string Actor, ushort Hp, byte Mp, Presence<byte> Exp, Presence<ushort> Kills,
        Presence<ushort> Defeats, ushort Status, Presence<MapPosition> PositionOverride, Presence<Progress> Progress,
        Presence<Loadout> SourceLoadout, Presence<ushort> ActivationWord, Presence<bool> Initialized, bool Absent, bool RetainDeadPosition);
    internal sealed record Player(string Entity, ushort Speed, IReadOnlyList<Retained> RetainedAllies,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] SavedRetainedEnemySlot? RetainedEnemy143,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] EnemyTargeting? NextEnemyTargeting);
    internal sealed record SlotCarry(string Encounter, Presence<byte> EnemyDefinition, Actor Actor, bool Cleared);
    internal static SlotCarry EncodeCarry(SavedRetainedEnemySlot value) =>
        new(value.Encounter, Optional(value.EnemyDefinition), EncodeActor(value.Actor, true), value.Cleared);
    internal static SavedRetainedEnemySlot DecodeCarry(SlotCarry value) =>
        new(value.Encounter, Value(value.EnemyDefinition), DecodeActor(value.Actor), value.Cleared);
    internal sealed record Palette(ushort Color2, ushort Color3);
    internal sealed record Display(byte Period, Palette Base, Palette Current, FullFadeVisibility Visibility);
    internal sealed record Text(bool Open, byte X, byte Y, int Row, int AnimationLength, int AnimationCounter,
        bool Moving, int Indicator, bool IndicatorVisible, int OriginY, int DestinationY);
    internal sealed record Axis(int Position, Presence<int> Destination, int Speed);
    internal sealed record View(ExplorationViewArea Area, Presence<int> TargetSlot, Axis AX, Axis AY, Axis BX, Axis BY,
        int FollowCounter, bool HideWindows);
    internal sealed record Anchor(string Map, MapPosition Position, byte Facing);
    internal sealed record Story(IReadOnlyList<int> Flags, IReadOnlyDictionary<string, string> Names, short StepCounter,
        string EgressMap, int TextCursor, ExplorationTextSettings TextSettings, Display Display, Text LogicalText,
        View LogicalView, Presence<string> Speaker, Presence<bool> EntityServices, bool WindowFixPending,
        Presence<Anchor> SaveAnchor, SavedBattleMusic Music, Player Player,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] SavedRaft? Raft = null,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? FairyWoodsBest = null,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? FairyWoodsSteps = null);

    internal static Record Encode(BattleSaveRecord record) => new(record.FormatVersion, record.Slot, record.Sequence, record.SavedAt,
        "battle-player-input", new(record.Data.Compatibility, record.Data.BattleRecipeRevision, record.Data.Route,
            Encode(record.Data.Battle, record.Data.HasClassTerms, record.FormatVersion != BattleSaveRecord.CurrentVersion),
            Encode(record.Data.Story, record.Data.HasClassTerms, record.FormatVersion != BattleSaveRecord.CurrentVersion),
            record.Data.EnemyDefinitions,
            record.Data.HasClassTerms, record.Data.LayoutWords));
    internal static BattleSaveRecord Decode(Record record)
    {
        if (record.Kind != "battle-player-input") throw new SaveFormatException("save-kind");
        // These two strings become MapId values in A's restore admission. Apply that existing
        // scalar contract here, before handing untrusted bytes to the typed validator.
        _ = new MapId(record.Data.Route.Map);
        _ = new MapId(record.Data.Story.EgressMap);
        if (record.Data.Story.Player.RetainedAllies.Any(a => (a.Status & BattleStatCounters.Mask) != 0))
            throw new SaveFormatException("save-battle-retained-status");
        bool timed = record.Data.Battle.Actors.Any(a => (a.Status & BattleStatCounters.Mask) != 0 || a.LastRefreshCounters.HasValue);
        if (record.FormatVersion is 2 or 4 or 5 && timed != (record.FormatVersion == 5) ||
            (record.FormatVersion is 5 or 7 or BattleSaveRecord.CurrentVersion or BattleSaveRecord.TargetingVersion or
                BattleSaveRecord.DifficultyVersion or BattleSaveRecord.MithrilVersion or BattleSaveRecord.FairyWoodsVersion) != record.Data.HasClassTerms.HasValue ||
            record.Data.Battle.Actors.Any(a => !BattleStatCounters.ValidSavedOperand(a.Status, a.LastRefreshCounters)))
            throw new SaveFormatException("save-battle-stat-counters");
        if ((record.FormatVersion == 7 || record.Data.LayoutWords is not null) &&
            record.Data.LayoutWords?.Count != WorkingMapLayout.WordCount)
            throw new SaveFormatException("save-battle-layout");
        bool classes = record.Data.HasClassTerms ?? (record.FormatVersion == 4);
        var terms = record.Data.Battle.Actors.Select(a => a.Progress).Concat(record.Data.Story.Player.RetainedAllies.Select(a => a.Progress));
        if (terms.Where(p => p.Present).Any(p => p.Value.ClassId.HasValue != classes))
            throw new SaveFormatException("save-battle-class");
        var depot = record.Data.Battle.Custody.Depot;
        if (depot is null && record.FormatVersion is BattleSaveRecord.CurrentVersion or BattleSaveRecord.TargetingVersion or
                BattleSaveRecord.DifficultyVersion or BattleSaveRecord.MithrilVersion or BattleSaveRecord.FairyWoodsVersion)
            throw new SaveFormatException("save-battle-custody");
        return new(record.Slot, record.Sequence, record.SavedAt, new BattleSaveData(record.Data.Compatibility,
            record.Data.BattleRecipeRevision, record.Data.Route, Decode(record.Data.Battle, depot ?? new SavedDepot.Legacy([])),
            Decode(record.Data.Story), record.Data.EnemyDefinitions) { HasClassTerms = classes, LayoutWords = record.Data.LayoutWords })
            { FormatVersion = record.FormatVersion };
    }

    private static Presence<T> Optional<T>(T? value) where T : struct => value.HasValue ? new(value.Value) : default;
    private static Presence<TWire> Optional<T, TWire>(T? value, Func<T, TWire> encode) where T : class =>
        value is null ? default : new(encode(value));
    private static T? Value<T>(Presence<T> value) where T : struct => value.Present ? value.Value : null;
    private static T? Value<TWire, T>(Presence<TWire> value, Func<TWire, T> decode) where T : class =>
        value.Present ? decode(value.Value) : null;
    private static Presence<string> String(string? value) => value is null ? default : new(value);
    private static string? String(Presence<string> value) => value.Present ? value.Value : null;
    private static Loadout Encode(BattleSourceLoadout value) => new(value.Items, value.Spells);
    private static BattleSourceLoadout Decode(Loadout value) => new(value.Items, value.Spells);
    private static Progress Encode(BattleActorProgress p, bool classes) => new(p.Level, p.MaxHp, p.MaxMp, p.BaseAttack, p.Defense,
         p.Agility, p.Spells, Optional(p.SourceLoadout, Encode), classes ? p.ClassId : null, p.BaseMove, p.CurrentStats);
    private static BattleActorProgress Decode(Progress p) => new(p.Level, p.MaxHp, p.MaxMp, p.BaseAttack, p.Defense,
         p.Agility, p.Spells, Value(p.SourceLoadout, Decode), p.ClassId)
    { BaseMove = p.BaseMove, CurrentStats = p.CurrentStats };
    private static Axis Encode(LogicalViewAxis a) => new(a.Position, Optional(a.Destination), a.Speed);
    private static LogicalViewAxis Decode(Axis a) => new(a.Position, Value(a.Destination), a.Speed);
    private static Actor EncodeActor(SavedBattleActor a, bool classes) => new(a.Actor,
        Optional(a.Position, p => p), a.DeploymentPosition, a.Facing, a.Hp, a.Mp, Optional(a.Exp), Optional(a.Kills), Optional(a.Defeats),
        a.Status, a.Initialized, a.Attack, Optional(a.ActivationWord), a.AiMemory, Optional(a.PrimaryOrder), Optional(a.SecondaryOrder),
        String(a.LastTarget), Optional(a.Progress, p => Encode(p, classes)), Optional(a.Loadout, Encode), a.LastRefreshCounters, a.SuperBase);
    private static SavedBattleActor DecodeActor(Actor a) => new(a.ActorId, Value(a.Position, p => p),
        a.DeploymentPosition, a.Facing, a.Hp, a.Mp, Value(a.Exp), Value(a.Kills), Value(a.Defeats), a.Status,
        a.Initialized, a.Attack, Value(a.ActivationWord), a.AiMemory, Value(a.PrimaryOrder), Value(a.SecondaryOrder),
        String(a.LastTarget), Value(a.Progress, Decode), Value(a.Loadout, Decode), a.LastRefreshCounters, a.SuperBase);
    private static Battle Encode(BattleContinuationData b, bool classes, bool targeting) => new(b.Encounter, b.Actors.Select(a => EncodeActor(a, classes)).ToArray(),
        b.MainSeed, b.ThinkingSeed, b.Round, b.Queue.Select(t => new Turn(String(t.Actor), t.AlteredAgility)).ToArray(), b.Cursor, b.Gold,
        new(b.Options.Difficulty, b.Options.AllyAutoBattle, b.Options.OpponentControl, Optional(b.Options.MissingCandidateAllyWord),
            targeting ? b.Options.EnemyTargeting : null),
        Optional(b.Regions, r => r), Optional(b.DeathCredit, c => new Credit(String(c.Ally?.Value))),
        new(b.Custody.OnceFlags, b.Custody.Deals.Select(p => new SavedDeal(p.Key, p.Value)).ToArray())
        { Depot = b.Custody.Depot, MithrilOrders = b.Custody.MithrilOrders.IsEmpty ? null : b.Custody.MithrilOrders },
        Optional(b.Visuals, v => new Visuals(v.Aliases, v.Records.Select(r => new Visual(r.Slot, r.Appearance.Value, r.Position, r.Facing)).ToArray())));
    private static BattleContinuationData Decode(Battle b, SavedDepot depot)
    {
        if (b.Custody.OnceFlags.Any(flag => flag > 29) || b.Custody.Deals.Any(deal => deal.Item >= 127 || deal.Count > 15) ||
            !b.Custody.OnceFlags.SequenceEqual(b.Custody.OnceFlags.Distinct().Order()) ||
            b.Custody.Deals.Select(d => d.Item).Distinct().Count() != b.Custody.Deals.Count)
            throw new SaveFormatException("save-battle-custody");
        return new(b.Encounter, b.Actors.Select(DecodeActor).ToArray(),
            b.MainSeed, b.ThinkingSeed, b.Round, b.Queue.Select(t => new SavedBattleTurn(String(t.Actor), t.AlteredAgility)).ToArray(),
            b.Cursor, b.Gold, new(b.Options.Difficulty, b.Options.AllyAutoBattle, b.Options.OpponentControl, Value(b.Options.MissingCandidateAllyWord),
                b.Options.EnemyTargeting ?? EnemyTargeting.Normal),
            Value(b.Regions, r => r), Value(b.DeathCredit, c => new BattleDeathCredit(c.Ally.Present ? new ActorRef(c.Ally.Value) : null)),
            new(Array.AsReadOnly(b.Custody.OnceFlags.ToArray()), b.Custody.Deals.ToDictionary(d => d.Item, d => d.Count).AsReadOnly(), depot)
            { MithrilOrders = b.Custody.MithrilOrders ?? MithrilOrders.None },
            Value(b.Visuals, v => new SavedBattleVisuals(v.Aliases, v.Records.Select(r => new BattleVisual(r.Slot, new(r.Appearance), r.Position, r.Facing)).ToArray())));
    }
    private static Story Encode(SavedBattleStory s, bool classes, bool targeting) => new(s.Flags, s.Names, s.StepCounter, s.EgressMap, s.TextCursor,
        s.TextSettings, new(s.Display.Period, new(s.Display.Base.Color2, s.Display.Base.Color3),
            new(s.Display.Current.Color2, s.Display.Current.Color3), s.Display.Visibility),
        new(s.LogicalText.Open, s.LogicalText.X, s.LogicalText.Y, s.LogicalText.Row, s.LogicalText.AnimationLength,
            s.LogicalText.AnimationCounter, s.LogicalText.Moving, s.LogicalText.Indicator, s.LogicalText.IndicatorVisible,
            s.LogicalText.OriginY, s.LogicalText.DestinationY),
        new(s.LogicalView.Area, Optional(s.LogicalView.TargetSlot), Encode(s.LogicalView.AX), Encode(s.LogicalView.AY),
            Encode(s.LogicalView.BX), Encode(s.LogicalView.BY), s.LogicalView.FollowCounter, s.LogicalView.HideWindows),
        String(s.Speaker?.Value), Optional(s.EntityServices), s.WindowFixPending,
        Optional(s.SaveAnchor, a => new Anchor(a.Map.Value, a.Position, a.Facing)), s.Music,
        new(s.Player.Entity, s.Player.Speed, s.Player.RetainedAllies.Select(a => new Retained(a.Actor.Value, a.Hp, a.Mp,
            Optional(a.Exp), Optional(a.Kills), Optional(a.Defeats), a.Status, Optional(a.PositionOverride, p => p),
            Optional(a.Progress, p => Encode(p, classes)), Optional(a.SourceLoadout, Encode), Optional(a.ActivationWord), Optional(a.Initialized),
            a.Absent, a.RetainDeadPosition)).ToArray(), s.Player.RetainedEnemy143,
            targeting ? s.Player.NextEnemyTargeting : null), s.Raft, s.FairyWoodsBest, s.FairyWoodsSteps);
    private static SavedBattleStory Decode(Story s) => new(s.Flags, s.Names, s.StepCounter, s.EgressMap, s.TextCursor,
        s.TextSettings, new(s.Display.Period, new(s.Display.Base.Color2, s.Display.Base.Color3),
            new(s.Display.Current.Color2, s.Display.Current.Color3), s.Display.Visibility),
        new(s.LogicalText.Open, s.LogicalText.X, s.LogicalText.Y, s.LogicalText.Row, s.LogicalText.AnimationLength,
            s.LogicalText.AnimationCounter, s.LogicalText.Moving, s.LogicalText.Indicator, s.LogicalText.IndicatorVisible,
            s.LogicalText.OriginY, s.LogicalText.DestinationY),
        new(s.LogicalView.Area, Value(s.LogicalView.TargetSlot), Decode(s.LogicalView.AX), Decode(s.LogicalView.AY),
            Decode(s.LogicalView.BX), Decode(s.LogicalView.BY), s.LogicalView.FollowCounter, s.LogicalView.HideWindows),
        s.Speaker.Present ? new EntityRef(s.Speaker.Value) : null, Value(s.EntityServices), s.WindowFixPending,
        Value(s.SaveAnchor, a => new FieldReturnAnchor(new(a.Map), a.Position, a.Facing)), s.Music,
        new(s.Player.Entity, s.Player.Speed, s.Player.RetainedAllies.Select(a => new BattleActorStartInput(new(a.Actor), a.Hp, a.Mp,
            Value(a.Exp), Value(a.Kills), Value(a.Defeats), a.Status, Value(a.PositionOverride, p => p),
            Value(a.Progress, Decode), Value(a.SourceLoadout, Decode), Value(a.ActivationWord), Value(a.Initialized),
            a.Absent, a.RetainDeadPosition)).ToArray(), s.Player.RetainedEnemy143,
            s.Player.NextEnemyTargeting ?? EnemyTargeting.Normal), s.Raft, s.FairyWoodsBest, s.FairyWoodsSteps);
}

// Every absence is explicit: {"present":false} or {"present":true,"value":...}.
internal readonly record struct Presence<T>
{
    internal Presence(T value) { Present = true; Value = value; }
    internal bool Present { get; }
    internal T Value { get; } = default!;
}

internal sealed class PresenceConverter<T> : JsonConverter<Presence<T>>
{
    public override Presence<T> Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        if (root.ValueKind == JsonValueKind.Object && root.EnumerateObject().Any(p => p.Name is not ("present" or "value")))
            throw new SaveFormatException("save-shape");
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("present", out var present) ||
            present.ValueKind is not (JsonValueKind.True or JsonValueKind.False)) throw new SaveFormatException("save-presence");
        bool has = present.GetBoolean();
        if (root.EnumerateObject().Count() != (has ? 2 : 1) || has && !root.TryGetProperty("value", out _))
            throw new SaveFormatException("save-presence");
        return has ? new(root.GetProperty("value").Deserialize<T>(options) ?? throw new SaveFormatException("save-null-value")) : default;
    }
    public override void Write(Utf8JsonWriter writer, Presence<T> value, JsonSerializerOptions options)
    {
        writer.WriteStartObject(); writer.WriteBoolean("present", value.Present);
        if (value.Present) { writer.WritePropertyName("value"); JsonSerializer.Serialize(writer, value.Value, options); }
        writer.WriteEndObject();
    }
}

internal sealed class BattlePositionConverter : JsonConverter<MapPosition>
{
    private sealed record Position(int X, int Y);
    public override MapPosition Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        var value = JsonSerializer.Deserialize<Position>(ref reader, options) ?? throw new SaveFormatException("save-null-value");
        return new(value.X, value.Y);
    }
    public override void Write(Utf8JsonWriter writer, MapPosition value, JsonSerializerOptions options) =>
        JsonSerializer.Serialize(writer, new Position(value.X, value.Y), options);
}
