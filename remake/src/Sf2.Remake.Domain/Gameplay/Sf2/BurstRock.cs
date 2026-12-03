using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Domain.Gameplay.Sf2;

internal sealed class BurstRock : IBattleActionRule
{
    internal static bool IsRock(BattleDeploymentDefinition unit) =>
        unit.Faction == BattleFaction.Enemy && unit.SourceEnemy == 32;
    internal static bool IsRock(BattleActorState unit) => IsRock(unit.Deployment);

    internal static void RequireDefinition(BattleDefinition battle)
    {
        if (!battle.Deployments.Any(IsRock)) return;
        BattleSpawnRules.RequireSourceSlots(battle);
        if (battle.Deployments.Where(IsRock).Any(d => d.Control != BattleControl.Automatic ||
            d.AiStrategy != SourceEnemyAi.Strategy || d.Initialization is null))
            throw new BattleRuleException("burst-rock-orders", "placements.initialization", true);
    }

    internal static BattleActorState[] Order(BattleDefinition definition, IEnumerable<BattleActorState> targets,
        Func<BattleActorState, ushort> hp)
    {
        var chosen = targets.ToDictionary(t => t.Actor);
        var ordered = definition.Initialization!.SourceCombatants.OrderBy(pair => pair.Key)
            .Where(pair => chosen.ContainsKey(pair.Value)).Select(pair => chosen[pair.Value])
            .OrderBy(IsRock).ToArray();
        // One adjacent pass over the rock suffix. Equal HP keeps source-slot order.
        for (int i = 1; i < ordered.Length; i++)
            if (IsRock(ordered[i - 1]) && hp(ordered[i - 1]) < hp(ordered[i]))
                (ordered[i - 1], ordered[i]) = (ordered[i], ordered[i - 1]);
        return ordered;
    }

    internal static BattleActorState[] Ring(EngineBattleState battle, MapPosition center,
        Func<BattleActorState, ushort> hp)
    {
        Dictionary<MapPosition, BattleActorState> occupied = [];
        foreach (var row in battle.Definition.Initialization!.SourceCombatants.OrderBy(row => row.Key))
        {
            var unit = battle.GetActor(row.Value);
            if (hp(unit) > 0 && (unit.ActivationWord & 8) != 8 && unit.Position is { X: >= 0 and < 48, Y: >= 0 and < 48 } tile &&
                BattleRange.Contains(center, tile, 1, 2))
                occupied[tile] = unit;
        }
        return Order(battle.Definition, occupied.Values, hp);
    }

    internal static BattleAutomaticAction Decide(EngineBattleState battle, BattleActorState actor, List<BattleEffect> effects)
    {
        var origin = actor.Position!;
        if (Ring(battle, origin, unit => unit.Hp).Length != 0)
        {
            var draw = BattleRandom.NextThinkingWord((ushort)(battle.ThinkingSeed >> 16), 6);
            uint next = ((uint)draw.After << 16) | (battle.ThinkingSeed & 65535);
            effects.Add(new("thinking-rng", actor.Actor, battle.ThinkingSeed, next, 6, draw.Value));
            battle = battle.With(thinkingSeed: next);
            if (draw.Value == 4)
                return new(battle, effects.AsReadOnly(), origin, [origin], ChosenAction: new(BattleActionKind.BurstRock));
        }
        return SourceEnemyAi.MoveOne(battle, actor, SourceEnemyAi.PursuitCandidates(battle, actor), effects);
    }

    public string Identity => "sf2-burst-rock";
    public BattleActionKind Kind => BattleActionKind.BurstRock;
    public IReadOnlyList<BattleActionOffer> QueryActions(EngineBattleState battle, ActorRef actor) => [];
    public IReadOnlyList<ActorRef> QueryTargets(EngineBattleState battle, ActorRef actor, BattleActionRef action) => [];
    public BattleActorState RequireTarget(EngineBattleState battle, ActorRef actor, MapPosition destination,
        BattleActionRef action, ActorRef target) => throw new BattleRuleException("burst-rock-center", "target");

    public BattleActionAdmission RequireAction(EngineBattleState battle, ActorRef actor, BattleActionRef action)
    {
        var unit = battle.GetActor(actor);
        if (action != new BattleActionRef(Kind) || !IsRock(unit) || unit.Control != BattleControl.Automatic ||
            unit.Position is null || unit.Hp == 0)
            throw new BattleRuleException("burst-rock-actor", "actor");
        return new();
    }

    public BattleActionResolution Prepare(EngineBattleState battle, ActorRef actor, MapPosition destination,
        BattleActionRef action, ActorRef? target, IBattleProgressionRule progression)
    {
        RequireAction(battle, actor, action);
        if (destination != battle.GetActor(actor).Position || target is not null)
            throw new BattleRuleException("burst-rock-center", "destination");
        uint seed = battle.MainSeed;
        List<BattleEffect> effects = [];
        var passes = BurstRockResolution.Build(battle, [], actor, false, ref seed, effects);
        return new(battle.With(mainSeed: seed), actor, destination, [], null, effects.AsReadOnly(), [])
            { Explosions = passes };
    }
}
