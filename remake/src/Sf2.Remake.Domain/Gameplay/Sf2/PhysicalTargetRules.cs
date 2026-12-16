using Sf2.Remake.Domain.Battles;
namespace Sf2.Remake.Domain.Gameplay.Sf2;

internal enum PhysicalPriorityTable { Regular, Flying, Archer, Mage }
internal readonly record struct PhysicalTargetPriority(byte Movement, byte Priority, byte? ClassId);
internal readonly record struct PhysicalTargetSelection(int Index, byte RawPriority, byte CappedPriority);

internal static class PhysicalTargetRules
{
    internal static PhysicalPriorityTable Table(BattleMover mover) => mover switch
    {
        BattleMover.Flying or BattleMover.Hovering => PhysicalPriorityTable.Flying,
        BattleMover.Archer or BattleMover.CentaurArcher => PhysicalPriorityTable.Archer,
        BattleMover.StealthArcher or BattleMover.Mage => PhysicalPriorityTable.Mage,
        _ => PhysicalPriorityTable.Regular,
    };

    internal static byte ScriptThree(byte movement, int remainingHp, byte thinkingResult)
    {
        byte doubled = unchecked((byte)(movement * 2));
        return thinkingResult == 0 ? (remainingHp == 0 ? (byte)16 : (byte)1)
            : doubled <= 18 ? (byte)(19 - doubled) : (byte)1;
    }

    internal static bool Focused(EngineBattleState battle, BattleActorState actor, OffensiveTargetSide side) =>
        side == OffensiveTargetSide.Opponents && !actor.IsAlly && actor.Control == BattleControl.Automatic &&
        actor.AiStrategy == SourceEnemyAi.Strategy && battle.StartPolicy is
            { Origin: BattleStartOrigin.NewGame, BeforeBattleRouted: true, EnemyTargeting: EnemyTargeting.Focused };

    internal static byte Score(BattleActorState actor, BattleActorState target, byte movement,
        int potentialDamage, bool focused, ref uint thinking, List<BattleEffect> effects)
    {
        int remaining = Math.Max(0, target.Hp - potentialDamage);
        var column = focused ? 1 : actor.ActivationWord >> 12;
        // Normal PRIORITYMOD_3 selects script4. Its lethality/one-fifth test
        // draws neither channel. Existing ordinary script3 uses thinking only.
        if (!actor.IsAlly && column == 3)
            return (byte)(1 + (remaining == 0 ? 15 : 0) + (unchecked((ushort)(5 * remaining)) <= target.MaxHp ? 1 : 0));
        if (!actor.IsAlly && column == 1)
            return (byte)(1 + (remaining == 0 ? 15 : 0) + (unchecked((ushort)(3 * remaining)) <= target.Hp ? 1 : 0)
                + (unchecked((ushort)(5 * remaining)) <= target.MaxHp ? 1 : 0) + (actor.LastTarget == target.Actor ? 2 : 0));
        var draw = BattleRandom.NextThinkingWord((ushort)(thinking >> 16), 3);
        uint after = ((uint)draw.After << 16) | (thinking & 65535);
        effects.Add(new("thinking-rng", actor.Actor, thinking, after, 3, draw.Value, target.Actor));
        thinking = after;
        return ScriptThree(movement, remaining, draw.Value);
    }

    // Input is the reachable-target array order, not the reverse order of RNG calls.
    // determinebattleaction.asm keeps the raw maximum for collection before capping output.
    internal static PhysicalTargetSelection? Select(IReadOnlyList<PhysicalTargetPriority> targets, PhysicalPriorityTable table,
        bool preferTargetClass = true, bool hasTargetClasses = true)
    {
        int maximum = 0;
        for (int i = targets.Count - 1; i >= 0; i--)
            maximum = Math.Max(maximum, unchecked((sbyte)targets[i].Priority));
        var cohort = Enumerable.Range(0, targets.Count).Reverse()
            .Where(i => unchecked((sbyte)targets[i].Priority) == maximum).ToArray();
        if (cohort.Length == 0) return null;
        if (preferTargetClass && cohort.Length > 1 && maximum >= 15)
        {
            if (!hasTargetClasses) return null; // Source class scan skips every enemy in this cohort.
            var ranked = cohort.Select(i => (Index: i, Rank: ClassRank(targets[i].ClassId, table))).ToArray();
            int firstClass = ranked.Min(t => t.Rank);
            cohort = ranked.Where(t => t.Rank == firstClass).Select(t => t.Index).ToArray();
        }
        int selected = cohort[0];
        if (cohort.Length > 1)
        {
            int movement = -1;
            foreach (int index in cohort)
            {
                int value = unchecked((sbyte)targets[index].Movement);
                if (value < movement) continue;
                movement = value; selected = index;
            }
            if (movement == -1) return null;
        }
        return new(selected, (byte)maximum, (byte)Math.Min(15, maximum));
    }

    // aipriority.asm: admitted source classes. Physical callers select
    // by mover; CAST_SPELL overrides it with Mage. Geometry and class are separate inputs.
    internal static int ClassRank(byte? classId, PhysicalPriorityTable table) => classId switch
    {
        0 => table == PhysicalPriorityTable.Archer ? 11 : 0,
        1 => table == PhysicalPriorityTable.Mage ? 10 : table == PhysicalPriorityTable.Flying ? 15 : 22,
        2 => table == PhysicalPriorityTable.Mage ? 5 : table == PhysicalPriorityTable.Flying ? 8 : 25,
        3 => table == PhysicalPriorityTable.Mage ? 21 : table == PhysicalPriorityTable.Archer ? 5 : 2,
        4 => table == PhysicalPriorityTable.Mage ? 24 : table == PhysicalPriorityTable.Archer ? 8 : 5,
        5 => table == PhysicalPriorityTable.Flying ? 27 : 15,
        6 => table == PhysicalPriorityTable.Archer ? 0 : table == PhysicalPriorityTable.Flying ? 20 : table == PhysicalPriorityTable.Mage ? 28 : 8,
        7 => table == PhysicalPriorityTable.Mage ? 12 : table == PhysicalPriorityTable.Flying ? 13 : 20,
        8 => table == PhysicalPriorityTable.Mage ? 14 : table == PhysicalPriorityTable.Flying ? 28 : 16,
        9 => table == PhysicalPriorityTable.Mage ? 27 : table == PhysicalPriorityTable.Flying ? 21 : table == PhysicalPriorityTable.Archer ? 1 : 9,
        10 => table == PhysicalPriorityTable.Flying ? 25 : table == PhysicalPriorityTable.Mage ? 19 : 13,
        11 => table == PhysicalPriorityTable.Flying ? 18 : table == PhysicalPriorityTable.Mage ? 2 : 30,
        12 => table == PhysicalPriorityTable.Archer ? 12 : 1,
        13 => table == PhysicalPriorityTable.Mage ? 11 : table == PhysicalPriorityTable.Flying ? 16 : 23,
        14 => table switch { PhysicalPriorityTable.Regular => 11, PhysicalPriorityTable.Flying => 23,
            PhysicalPriorityTable.Archer => 3, _ => 30 },
        15 => table == PhysicalPriorityTable.Mage ? 6 : table == PhysicalPriorityTable.Flying ? 11 : 28,
        16 => table == PhysicalPriorityTable.Mage ? 7 : table == PhysicalPriorityTable.Flying ? 10 : 27,
        17 => table == PhysicalPriorityTable.Mage ? 22 : table == PhysicalPriorityTable.Archer ? 7 : 4,
        18 => table == PhysicalPriorityTable.Mage ? 23 : table == PhysicalPriorityTable.Archer ? 6 : 3,
        19 => table == PhysicalPriorityTable.Mage ? 26 : table == PhysicalPriorityTable.Archer ? 9 : 6,
        20 => table == PhysicalPriorityTable.Mage ? 25 : table == PhysicalPriorityTable.Archer ? 10 : 7,
        21 => table == PhysicalPriorityTable.Mage ? 18 : table == PhysicalPriorityTable.Flying ? 29 : 17,
        22 => table == PhysicalPriorityTable.Flying ? 31 : table == PhysicalPriorityTable.Mage ? 16 : 19,
        23 => table == PhysicalPriorityTable.Mage ? 31 : table == PhysicalPriorityTable.Flying ? 22 : table == PhysicalPriorityTable.Archer ? 2 : 10,
        24 => table == PhysicalPriorityTable.Mage ? 13 : table == PhysicalPriorityTable.Flying ? 14 : 21,
        25 => table == PhysicalPriorityTable.Mage ? 17 : table == PhysicalPriorityTable.Flying ? 30 : 18,
        26 => table == PhysicalPriorityTable.Mage ? 29 : table == PhysicalPriorityTable.Flying ? 24 : table == PhysicalPriorityTable.Archer ? 4 : 12,
        27 => table == PhysicalPriorityTable.Mage ? 20 : table == PhysicalPriorityTable.Flying ? 26 : 14,
        28 => table == PhysicalPriorityTable.Mage ? 3 : table == PhysicalPriorityTable.Flying ? 19 : 31,
        29 => table == PhysicalPriorityTable.Mage ? 9 : table == PhysicalPriorityTable.Flying ? 17 : 24,
        30 => table == PhysicalPriorityTable.Mage ? 4 : table == PhysicalPriorityTable.Flying ? 12 : 29,
        31 => table == PhysicalPriorityTable.Mage ? 8 : table == PhysicalPriorityTable.Flying ? 9 : 26,
        _ => throw new BattleRuleException("ai-target-class", "target.classRule", true),
    };
}
