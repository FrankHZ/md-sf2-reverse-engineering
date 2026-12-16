using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Domain.Battles;

// External controlled/session input. Each start is validated against admitted definitions before use.
public sealed record BattleActorStartInput(ActorRef Actor, ushort Hp, byte Mp, byte? Exp,
    ushort? Kills, ushort? Defeats, ushort Status, MapPosition? PositionOverride, BattleActorProgress? Progress = null,
    BattleSourceLoadout? SourceLoadout = null, ushort? ActivationWord = null, bool? Initialized = null, bool Absent = false, bool RetainDeadPosition = false)
{
    internal BattleActorStartInput RefreshStats(BattleActorDefinition? definition = null)
    {
        ushort status = definition is null ? Status :
            BattleEquipment.RefreshCurse(definition, SourceLoadout ?? Progress?.SourceLoadout ?? definition.SourceLoadout, Status);
        return Progress?.CurrentStats is null && status == Status ? this : this with
        {
            Status = status,
            Progress = Progress?.CurrentStats is null ? Progress : Progress with { CurrentStats = null },
        };
    }
}

public sealed class BattleStartInput
{
    public BattleStartInput(string encounter, IEnumerable<BattleActorStartInput> actors,
        uint mainSeed, uint thinkingSeed, uint? gold, NewBattleStartPolicy? newBattle = null,
        IEnumerable<ActorRef>? activeAllies = null, BattleItemCustody? itemCustody = null,
        IEnumerable<int>? storyFlags = null, BattleVisualState? visuals = null, IEnumerable<int>? retainedSourceSlots = null, BattleDeathCredit? deathCredit = null,
        RetainedEnemySlot? retainedEnemy143 = null)
    {
        ArgumentNullException.ThrowIfNull(actors);
        RetainedEnemy143 = retainedEnemy143;
        DeathCredit = deathCredit; Visuals = visuals; RetainedSourceSlots = Array.AsReadOnly((retainedSourceSlots ?? []).ToArray());
        Encounter = encounter; Actors = Array.AsReadOnly(actors.ToArray());
        MainSeed = mainSeed; ThinkingSeed = thinkingSeed; Gold = gold; NewBattle = newBattle; ItemCustody = itemCustody;
        ActiveAllies = activeAllies is null ? null : Array.AsReadOnly(activeAllies.ToArray());
        StoryFlags = Array.AsReadOnly((storyFlags ?? []).Distinct().Order().ToArray());
    }

    // Same carried party only. Supplied values replace even when null (unknown).
    private BattleStartInput Copy(IEnumerable<BattleActorStartInput> actors, uint mainSeed, uint thinkingSeed,
        uint? gold, IEnumerable<ActorRef>? activeAllies, BattleItemCustody? custody, NewBattleStartPolicy? policy = null) =>
        new(Encounter, actors, mainSeed, thinkingSeed, gold, policy ?? NewBattle, activeAllies, custody,
            StoryFlags, Visuals, RetainedSourceSlots, DeathCredit, RetainedEnemy143);

    internal BattleStartInput WithEnemyTargeting(EnemyTargeting choice) =>
        Copy(Actors, MainSeed, ThinkingSeed, Gold, ActiveAllies, ItemCustody, NewBattle! with { EnemyTargeting = choice });

    internal BattleStartInput WithSeeds(uint mainSeed, uint thinkingSeed) =>
        Copy(Actors, mainSeed, thinkingSeed, Gold, ActiveAllies, ItemCustody);

    internal BattleStartInput WithActiveAllies(IEnumerable<ActorRef> activeAllies) =>
        Copy(Actors, MainSeed, ThinkingSeed, Gold, activeAllies, ItemCustody);

    internal BattleStartInput WithResources(IEnumerable<BattleActorStartInput> actors, uint? gold) =>
        WithResources(actors, gold, ItemCustody);

    internal BattleStartInput WithResources(IEnumerable<BattleActorStartInput> actors, uint? gold, BattleItemCustody? custody) =>
        Copy(actors, MainSeed, ThinkingSeed, gold, ActiveAllies, custody);

    public string Encounter { get; }
    public IReadOnlyList<BattleActorStartInput> Actors { get; }
    public uint MainSeed { get; }
    public uint ThinkingSeed { get; }
    public uint? Gold { get; }
    public NewBattleStartPolicy? NewBattle { get; }
    public IReadOnlyList<ActorRef>? ActiveAllies { get; }
    public BattleItemCustody? ItemCustody { get; }
    public IReadOnlyList<int> StoryFlags { get; }
    public BattleVisualState? Visuals { get; }
    public BattleDeathCredit? DeathCredit { get; }
    public IReadOnlyList<int> RetainedSourceSlots { get; }
    public RetainedEnemySlot? RetainedEnemy143 { get; }
}
