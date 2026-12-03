using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Domain.Gameplay.Sf2;

internal sealed record BurstRockPass(ActorRef Actor, MapPosition Origin, IReadOnlyList<BattleReaction> Hits)
{
    internal EngineBattleState RemoveActor(EngineBattleState battle) =>
        battle.With(actors: battle.Actors.Select(unit => unit.Actor == Actor ? unit.With(hp: 0) : unit));
}

internal static class BurstRockResolution
{
    // d7.w is zero at the final target of the primary loop, including a one-target
    // initial physical strike. Separately dispatched second/counter strikes enter at FFFF.
    internal static bool Registers(BattleActorState victim, BattleReaction hit, bool lastInLoop) =>
        lastInLoop && hit.Kind == BattleReactionKind.Damage && hit.HpAfter == 0 && BurstRock.IsRock(victim);

    internal static ActorRef? Pending(IReadOnlyList<BattleReaction> prefix) =>
        prefix.LastOrDefault(hit => hit.DeferredRemoval)?.Target;

    internal static bool Survives(BattleActorState unit, IReadOnlyList<BattleReaction> prefix,
        IReadOnlyList<BurstRockPass> passes) => BattleOffense.Survives(unit, prefix) &&
        !passes.Any(pass => pass.Actor == unit.Actor || pass.Hits.Any(hit => hit.Target == unit.Actor && hit.HpAfter == 0));

    internal static IReadOnlyList<BurstRockPass> Build(EngineBattleState positioned, IReadOnlyList<BattleReaction> prefix,
        ActorRef? pending, bool counter, ref uint seed, List<BattleEffect> effects)
    {
        if (pending is null) return [];
        Dictionary<ActorRef, ushort> hp = [];
        foreach (var hit in prefix) hp[hit.Target] = hit.HpAfter;
        ushort ReadHp(BattleActorState unit) => hp.GetValueOrDefault(unit.Actor, unit.Hp);
        List<BurstRockPass> passes = [];
        while (pending is { } exploder)
        {
            pending = null;
            var origin = positioned.GetActor(exploder).Position!;
            var targets = BurstRock.Ring(positioned, origin, ReadHp);
            hp[exploder] = 0;
            List<BattleReaction> hits = [];
            foreach (var target in targets)
            {
                int damage = counter ? 9 : 18;
                if (!BurstRock.IsRock(target))
                {
                    ushort range = (ushort)((damage >> 3) + 1);
                    for (int i = 0; i < 2; i++)
                    {
                        var draw = BattleRandom.NextMain(seed, range);
                        effects.Add(new("rng-burst-variance", exploder, seed, draw.After, range, draw.Value, target.Actor));
                        seed = draw.After;
                        damage -= draw.Value;
                    }
                }
                ushort before = ReadHp(target);
                ushort after = (ushort)Math.Max(0, before - damage);
                var hit = new BattleReaction(exploder, target.Actor, "burst-rock", BattleReactionKind.Damage,
                    before, after, target.Mp, target.Mp, Amount: damage);
                if (Registers(target, hit, target == targets[^1]))
                {
                    pending = target.Actor;
                    hit = hit with { DeferredRemoval = true };
                }
                hp[target.Actor] = after;
                hits.Add(hit);
                BattleOffense.RequireDeathAccounting(positioned, hit);
            }
            passes.Add(new(exploder, origin, hits.AsReadOnly()));
        }
        return passes.AsReadOnly();
    }

    internal static int Validate(BattleActionResolution plan, EngineBattleState before, int cursor, bool active = false)
    {
        var prefix = plan.Reactions;
        for (int i = 0; i < prefix.Count; i++)
        {
            var hit = prefix[i];
            bool eligible = hit.Action == "physical-first" ||
                hit.Action is "attack-item" or "attack-spell" && i == prefix.Count - 1;
            Require(hit.DeferredRemoval == Registers(before.GetActor(hit.Target), hit, eligible));
        }
        uint seed = (uint)(plan.ConstructionEffects.Take(cursor).LastOrDefault(e => e.RandomRange.HasValue)?.After ?? before.MainSeed);
        List<BattleEffect> draws = [];
        var expected = Build(plan.Prepared, prefix, active ? plan.Actor : Pending(prefix),
            prefix.Any(hit => hit.Action == "physical-counter"), ref seed, draws);
        Require(plan.Explosions.Count == expected.Count);
        for (int i = 0; i < expected.Count; i++)
        {
            var pass = plan.Explosions[i];
            Require(pass.Actor == expected[i].Actor && pass.Origin == expected[i].Origin &&
                pass.Hits.SequenceEqual(expected[i].Hits));
        }
        Require(plan.ConstructionEffects.Skip(cursor).Take(draws.Count).SequenceEqual(draws) &&
            plan.ConstructionEffects.Count(effect => effect.Kind == "rng-burst-variance") == draws.Count);
        return cursor + draws.Count;

        static void Require(bool condition)
        {
            if (!condition) throw new InvalidOperationException("Invalid prepared Burst Rock pass.");
        }
    }
}
