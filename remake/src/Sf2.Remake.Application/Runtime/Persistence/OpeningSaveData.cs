using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Persistence;

// Progress only. Definitions, interpreter continuations, resources and paths never cross this boundary.
public sealed record SaveCompatibility(string Profile, string Package, int GameplayRevision,
    string Rules, int RuleRevision, int RecipeRevision, string Repository, string Commit, string Rom)
{
    internal const string LegacyProfile = "sf2-opening";
    internal const string ComposedProfile = "sf2-opening-composed-v1";

    [System.Text.Json.Serialization.JsonInclude]
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    internal SaveComposition? Composition { get; init; }
}
public sealed record SavedAlly(string Actor, byte Class, ushort Hp, byte Mp, byte Exp, ushort Kills,
    ushort Defeats, ushort Status, ushort Activation, bool Initialized, bool Absent,
    byte Level, ushort MaxHp, byte MaxMp, byte BaseAttack, byte Defense, byte Agility,
    IReadOnlyList<ushort> Items, IReadOnlyList<byte> Spells)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public byte? BaseMove { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public BattleCurrentStats? CurrentStats { get; init; }
}
public sealed record SavedDeal(byte Item, byte Count);
public sealed record SavedMusic(string Cue, IReadOnlyList<string> Previous);
// Native playback knowledge, like a presentation completion; not a request to change the music.
public sealed record ObserveFieldMusic(MapId Map, int Area, SavedMusic Music) : SessionCommand;
public sealed record OpeningSaveData(SaveCompatibility Compatibility, string Recipe,
    string Map, int X, int Y, byte Facing, string Encounter,
    IReadOnlyList<SavedAlly> Allies, IReadOnlyList<string> ActiveAllies, uint MainSeed, uint ThinkingSeed,
    uint Gold, IReadOnlyList<byte> OnceFlags, IReadOnlyList<SavedDeal> Deals, IReadOnlyList<int> Flags,
    short StepCounter, string EgressMap, int TextCursor, ExplorationTextSettings TextSettings,
    byte FadePeriod, SavedMusic Music, byte Difficulty, bool AllyAutoBattle, bool OpponentControl)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public EnemyTargeting EnemyTargeting { get; init; }
    internal const string NewGameRecipe = "new-game";
    public IReadOnlyList<byte> Depot { get; init; } = [];
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
}
public sealed record SavedRaft(string Map, int X, int Y)
{
    internal static SavedRaft? Capture(RaftBerth? berth) =>
        berth is null ? null : new(berth.Map.Value, berth.Position.X, berth.Position.Y);

    internal RaftBerth Restore(ExplorationDefinition world)
    {
        if (string.IsNullOrWhiteSpace(Map) || !world.Maps.ContainsKey(new(Map)) ||
            X is < 0 or >= WorkingMapLayout.ColumnCount || Y is < 0 or >= WorkingMapLayout.RowCount)
            throw new BattleRuleException("save-raft-berth", "save.raft");
        return new(new(Map), new(X, Y));
    }
}
