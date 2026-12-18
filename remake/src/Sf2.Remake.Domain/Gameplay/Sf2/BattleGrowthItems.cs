using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Domain.Gameplay.Sf2;

public enum GrowthItemEffect { Attack, Defense, Agility, Move, Hp, Mp, Level }
public sealed record GrowthItemDefinition(byte ItemId, string Name, GrowthItemEffect Effect);

internal static class BattleGrowthItems
{
    internal static BattleActionResolution Prepare(EngineBattleState battle, BattleActorState holder,
        MapPosition destination, int slot, GrowthItemDefinition item, IBattleProgressionRule progression)
    {
        uint seed = battle.MainSeed;
        List<BattleEffect> effects = [];
        var (paid, reaction, gains) = Resolve(holder, item, slot, ref seed, effects);
        paid = paid.With(position: destination);
        var prepared = battle.With(actors: battle.Actors.Select(a => a == holder ? paid : a),
            mainSeed: seed);
        // No EarnExp call, even for priests. GiveExpAndGold still randomizes from zero.
        var reward = BattleProgressionRules.Award(progression, prepared, paid, BattleActionKind.Item, []);
        effects.AddRange(reward.Effects);
        return new(prepared.With(mainSeed: reward.Seed), holder.Actor, destination, [reaction],
            new(holder.Actor, reward.Amount), effects.AsReadOnly(), []) { GrowthItem = item, AppleGains = gains };
    }

    // castspell.asm mutates the bases during scene construction. BreakUsedItem then
    // compacts the pack and refreshes current stats. Neither maximum restores points.
    internal static (BattleActorState Paid, BattleReaction Reaction, IReadOnlyList<int> Gains) Resolve(
        BattleActorState holder, GrowthItemDefinition item, int slot, ref uint seed, List<BattleEffect> effects)
    {
        var actor = holder.Actor;
        var grown = holder;
        var progress = holder.Progress!;
        int amount = 0;
        int[] gains = [];
        bool ineffective = item.Effect == GrowthItemEffect.Mp && holder.MaxMp == 0;
        if (item.Effect == GrowthItemEffect.Level)
        {
            effects.Add(new("exp", actor, holder.Exp, 0));
            grown = BattleGrowthRules.LevelUp(holder.With(exp: 0), ref seed, effects, out gains, inBattle: true);
            ineffective = grown.Level == holder.Level;
        }
        else if (!ineffective)
        {
            amount = item.Effect == GrowthItemEffect.Move ? holder.BaseMove switch { 9 => 0, 8 => 1, _ => 2 }
                : 2 + Draw(actor, ref seed, 3, "rng-growth-item", effects);
            byte Add(byte value, int cap = 200) => (byte)Math.Min(cap, value + amount);
            var changed = item.Effect switch
            {
                GrowthItemEffect.Attack => progress with { BaseAttack = Add(holder.BaseAttack) },
                GrowthItemEffect.Defense => progress with { Defense = Add(holder.BaseDefense) },
                GrowthItemEffect.Agility => progress with { Agility = Add(holder.BaseAgility, 100) },
                GrowthItemEffect.Move => progress with { BaseMove = Add(holder.BaseMove) == holder.Definition.Move
                    ? null : Add(holder.BaseMove) },
                GrowthItemEffect.Hp => progress with { MaxHp = (ushort)Math.Min(200, holder.MaxHp + amount) },
                GrowthItemEffect.Mp => progress with { MaxMp = Add(holder.MaxMp) },
                _ => throw new BattleRuleException("growth-item-effect", "item", true),
            };
            grown = holder.With(progress: changed, attack: BattleEquipment.Attack(holder.Definition,
                changed, holder.SourceLoadout, holder.Status));
        }
        // DetermineSpellEffectiveness with threshold 8 always fails after drawing once.
        if (ineffective) Draw(actor, ref seed, 8, "rng-growth-ineffective", effects);
        effects.Add(new("item-consumed", actor, holder.SourceLoadout!.Items[slot], slot));
        var reaction = new BattleReaction(actor, actor, "item-use",
            ineffective ? BattleReactionKind.Ineffective : BattleReactionKind.Growth,
            holder.Hp, holder.Hp, holder.Mp, holder.Mp, Amount: amount);
        return (BattleEquipment.RemoveItem(grown, slot), reaction, Array.AsReadOnly(gains));
    }

    private static int Draw(ActorRef actor, ref uint seed, ushort range, string kind, List<BattleEffect> effects)
    {
        var draw = BattleRandom.NextMain(seed, range);
        seed = draw.After;
        effects.Add(new(kind, actor, draw.Before, seed, range, draw.Value));
        return draw.Value;
    }
}
