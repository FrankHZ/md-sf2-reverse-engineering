using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Domain.Battles;

public enum BattleMover { Regular, Healer, Centaur, Hovering, Stealth, Flying, Archer, Mage, StealthArcher, CentaurArcher, Aquatic, BrassGunner }
public enum BattleRegionProgram { None, Required, Authored }
// Normal is the original two-choice host's wire value. USA Normal has different scoring.
public enum EnemyTargeting { Normal = 0, Focused = 1, UsaNormal = 2, Hard = 3, Super = 4, Ouch = 5 }
public enum BattleStartOrigin { Controlled, NewGame }
public sealed record BattleRegionProgramRow(byte Region, int PlayedFlag, string Program);

// Declared external controlled inputs; these values are not inferred from original entry.
public sealed record NewBattleStartPolicy(string Declaration, string EvidenceOwner, string BridgeBoundary,
    byte Difficulty, bool SkipIntro, bool AlreadyRefreshedAllies, bool RosterOnly,
    bool AllyAutoBattle, bool OpponentControl, ushort? MissingCandidateAllyWord)
{
    public BattleStartOrigin Origin { get; init; }
    public EnemyTargeting EnemyTargeting { get; internal init; }
    internal bool RefreshCarriedParty { get; init; }
    // Produced only by the common map/battle sequencer after the before-battle route returns.
    public bool BeforeBattleRouted { get; internal init; }
}

public sealed class BattleSourceLoadout
{
    internal BattleSourceLoadout(IEnumerable<ushort> items, IEnumerable<byte> spells)
    { Items = Array.AsReadOnly(items.ToArray()); Spells = Array.AsReadOnly(spells.ToArray()); }
    public IReadOnlyList<ushort> Items { get; }
    public IReadOnlyList<byte> Spells { get; }
}

public sealed record BattleDeploymentInitialization(ushort? EnemyBaseAiWord, byte SpawnMode,
    byte PrimaryRegion, byte SecondaryRegion, byte Filler, byte AiCommandset = 0,
    byte? PrimaryOrder = null, byte? SecondaryOrder = null, int? AllyPartyMember = null,
    byte? SwarmThreshold = null, bool KrakenPursuit = false);

public sealed class BattleActivationRegion
{
    internal BattleActivationRegion(byte id, IEnumerable<MapPosition> vertices)
    { Id = id; Vertices = Array.AsReadOnly(vertices.ToArray()); }
    public byte Id { get; }
    public IReadOnlyList<MapPosition> Vertices { get; }
}

public sealed class BattleInitializationDefinition
{
    internal BattleInitializationDefinition(IEnumerable<BattleActivationRegion> regions, BattleRegionProgram regionProgram,
        IEnumerable<MapPosition>? allyFormation = null, IEnumerable<MapPosition>? aiPoints = null,
        IReadOnlyDictionary<int, ActorRef>? sourceCombatants = null, int? enemyCount = null,
        IEnumerable<BattleRegionProgramRow>? regionPrograms = null, MapPosition? pointAfterTable = null)
    { EnemyCount = enemyCount; Regions = Array.AsReadOnly(regions.ToArray()); RegionProgram = regionProgram;
        RegionPrograms = Array.AsReadOnly((regionPrograms ?? []).ToArray());
        AllyFormation = allyFormation is null ? null : Array.AsReadOnly(allyFormation.ToArray());
        PointAfterTable = pointAfterTable;
        AiPoints = Array.AsReadOnly((aiPoints ?? []).ToArray());
        SourceCombatants = new System.Collections.ObjectModel.ReadOnlyDictionary<int, ActorRef>(
            (sourceCombatants ?? new Dictionary<int, ActorRef>()).ToDictionary(row => row.Key, row => row.Value)); }
    public int? EnemyCount { get; }
    public IReadOnlyList<BattleActivationRegion> Regions { get; }
    public BattleRegionProgram RegionProgram { get; }
    public IReadOnlyList<BattleRegionProgramRow> RegionPrograms { get; }
    public IReadOnlyList<MapPosition>? AllyFormation { get; }
    public IReadOnlyList<MapPosition> AiPoints { get; }
    private MapPosition? PointAfterTable { get; }
    internal MapPosition? ReadMoveOrderPoint(int index) => index < AiPoints.Count ? AiPoints[index] :
        index == AiPoints.Count ? PointAfterTable : null;
    public IReadOnlyDictionary<int, ActorRef> SourceCombatants { get; }

    internal BattleInitializationDefinition ForCombatants(IReadOnlySet<ActorRef> actors)
    {
        // A restored historical partition excludes retained party members. Keep genuine
        // slot identities; class/enemy-definition replacements keep the same mapping.
        if (SourceCombatants.Values.All(actors.Contains)) return this;
        return new(Regions, RegionProgram, AllyFormation, AiPoints,
            SourceCombatants.Where(row => actors.Contains(row.Value)).ToDictionary(row => row.Key, row => row.Value),
            EnemyCount, RegionPrograms, PointAfterTable);
    }
}

public sealed class BattleRegionState
{
    internal BattleRegionState(IEnumerable<bool> flags, ushort tested)
    { Flags = Array.AsReadOnly(flags.ToArray()); Tested = tested; }
    public IReadOnlyList<bool> Flags { get; }
    public ushort Tested { get; }
}
