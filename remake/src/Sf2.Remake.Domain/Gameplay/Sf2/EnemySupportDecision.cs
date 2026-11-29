using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Domain.Gameplay.Sf2;

// support.asm chooses a center before its final all-combatant station check; no RNG/LastTarget write.
internal static class EnemySupportDecision
{
    internal static BattleAutomaticAction? Resolve(EngineBattleState battle, ActorRef actorRef,
        IReadOnlyList<IBattleActionRule> actions, WeightedMovementGrid? selectedGrid = null)
    {
        var actor = battle.GetActor(actorRef);
        if (actor.IsAlly || MuddleRules.Confused(actor.Status)) return null;
        // The getter returns the first stored support entry, including unsupported entries.
        var family = actor.Spells.FirstOrDefault(s => battle.Definition.SupportSpells.ContainsKey(s) &&
            !battle.Definition.SupportSpells[s].AbsorbsMp).Value;
        var key = actor.Spells.Where(s => s.Value == family).OrderByDescending(s => s.Level).FirstOrDefault();
        if (key is not ({ Value: "dispel", Level: 1 } or { Value: "muddle", Level: 2 })) return null;
        if (!battle.Definition.SupportSpells.TryGetValue(key, out var spell)) throw new BattleRuleException("spell-effect", "spell", true);
        spell.RequireSupported();
        if (actor.Mp < spell.MpCost) return null;
        var rule = actions.Single(r => r.Kind == BattleActionKind.SupportSpell);
        var action = new BattleActionRef(BattleActionKind.SupportSpell, key);
        var centers = BattleActionRules.Invoke(rule, "ai-targets", () => rule.QueryTargets(battle, actorRef, action)).ToHashSet();
        var grid = selectedGrid ?? BattleMovement.Grid(battle, actorRef);
        bool muddle = key.Value == "muddle";
        int threshold = muddle ? 3 : 2;
        List<BattleEffect> effects = []; BattleActorState? chosen = null; int best = threshold - 1;
        foreach (var center in battle.Actors.Where(a => centers.Contains(a.Actor)).OrderBy(a => a.ProcessingOrder))
        {
            var position = AiMovementRules.AttackPosition(grid, center.Position!, spell.MinimumRange, spell.MaximumRange,
                p => battle.Actors.Any(a => a.Hp > 0 && a.Faction != actor.Faction && a.Position == p));
            if (position is null) continue;
            var targets = Sf2SupportSpellAction.Targets(battle, actorRef, position, spell, center.Actor);
            int score = muddle ? targets.Count : targets.Count(Contributes);
            effects.Add(new("ai-support-candidate", actorRef, After: score, Target: center.Actor));
            if (score < threshold || score < best) continue;
            best = score; chosen = center;
        }
        if (chosen is null) return null;
        var station = AiMovementRules.AttackPosition(grid, chosen.Position!, spell.MinimumRange, spell.MaximumRange,
            p => battle.Actors.Any(a => a.Hp > 0 && a.Position == p));
        if (station is null) return null;
        effects.Add(new("ai-support-target", actorRef, After: best, Target: chosen.Actor));
        return new(battle, effects.AsReadOnly(), station!, BattleMovement.Route(actor.Position!,
            BattleMovement.MoveString(grid, actor.Position!, station!, battle.Definition.Width, battle.Definition.Height)),
            chosen.Actor, ChosenAction: action);

        bool Contributes(BattleActorState target)
        {
            // DISPEL scores opposing allies. The source attack getter filters their books
            // before selecting one family and checking its ranks for MP. Healing's getter ignores MP.
            var first = target.Spells.FirstOrDefault(s =>
                EnemySpellDecision.AllyAttackFamily(s) &&
                battle.Definition.AttackSpells.ContainsKey(s));
            return first != default && target.Spells.Any(s => s.Value == first.Value &&
                battle.Definition.AttackSpells.TryGetValue(s, out var attack) && target.Mp >= attack.MpCost) ||
                target.Spells.Any(battle.Definition.Spells.ContainsKey);
        }
    }
}
