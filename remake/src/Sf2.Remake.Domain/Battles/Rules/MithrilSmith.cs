namespace Sf2.Remake.Domain.Battles;

internal readonly record struct MithrilPayment(
    MithrilOrders Orders, int OrderSlot, BattleSourceLoadout Pack, uint Gold, uint MainSeed);

internal readonly record struct MithrilDelivery(MithrilOrders Orders, BattleSourceLoadout Pack, int ItemSlot);

internal static class MithrilSmith
{
    internal const ushort Material = 123;
    internal const uint Price = 5000;

    // USA table_MithrilWeapons, in conditional draw order. Equal entries still take separate draws.
    internal static ReadOnlySpan<ushort> Ranges => [16, 8, 4, 1];
    private static readonly ushort[][] Weapons =
    [
        [69, 68, 66, 65],  // HERO, BDBT
        [81, 83, 82, 80],  // PLDN, PGNT
        [43, 42, 41, 40],  // GLDT
        [100, 98, 95, 96], // WIZ, SORC
        [100, 99, 95, 97], // VICR
        [54, 54, 53, 52],  // SNIP, BRGN, BWNT
        [109, 108, 107, 65], // NINJ
        [31, 31, 30, 30],  // MMNK
    ];

    internal static int RowCount => Weapons.Length;
    internal static ReadOnlySpan<ushort> Row(int group) => Weapons[group];

    internal static bool IsWeapon(ushort word) => Weapons.Any(row => row.Contains(word));

    internal static int? ClassGroup(byte? classId) => classId switch
    {
        12 or 23 => 0,
        13 or 14 => 1,
        15 => 2,
        17 or 18 => 3,
        19 => 4,
        21 or 22 or 25 => 5,
        27 => 6,
        20 => 7,
        16 or 31 => 8, // BRN and RDBN fall beyond the direct row scan.
        _ => null
    };

    internal static MithrilPayment Pay(MithrilOrders orders, BattleSourceLoadout pack, int slot,
        ushort expectedWord, byte? classId, uint gold, uint mainSeed)
    {
        CheckPack(pack);
        if (slot < 0 || slot >= pack.Items.Count || pack.Items[slot] != expectedWord)
            throw new BattleRuleException("smith-stale-slot", "pack.slot");
        if (expectedWord != Material)
            throw new BattleRuleException("smith-material", "pack.slot");
        if (ClassGroup(classId) is not int group)
            throw new BattleRuleException("smith-class", "customer.class");
        if (gold < Price)
            throw new BattleRuleException("smith-gold", "gold");
        int orderSlot = orders.FirstOpenSlot;
        if (orderSlot < 0)
            throw new BattleRuleException("smith-full", "orders");

        var remaining = BattleInventory.Remove(pack, slot);
        ushort weapon = Pick(group, ref mainSeed);
        return new(orders.WithSlot(orderSlot, weapon), orderSlot, remaining, gold - Price, mainSeed);
    }

    private static ushort Pick(int group, ref uint seed)
    {
        if (group == 8)
        {
            var choice = BattleRandom.NextMain(seed, 2);
            seed = choice.After;
            group = choice.Value == 0 ? 2 : 0;
        }

        var row = Weapons[group];
        for (int i = 0; i < row.Length; i++)
        {
            var draw = BattleRandom.NextMain(seed, Ranges[i]);
            seed = draw.After;
            if (draw.Value == 0) return row[i];
        }
        throw new InvalidOperationException("The final range-one draw must select a weapon.");
    }

    internal static MithrilDelivery Collect(MithrilOrders orders, int orderSlot, ushort expectedWeapon,
        BattleSourceLoadout pack)
    {
        if (orderSlot < 0 || orderSlot >= orders.Count || expectedWeapon == 0 || orders[orderSlot] != expectedWeapon)
            throw new BattleRuleException("smith-stale-order", "orders.slot");
        CheckPack(pack);
        var received = BattleInventory.Add(pack, expectedWeapon, out int itemSlot);
        return new(orders.WithSlot(orderSlot, 0), received, itemSlot);
    }

    private static void CheckPack(BattleSourceLoadout pack)
    {
        if (pack.Items.Count != 4 || pack.Items.Any(word => word > 511))
            throw new BattleRuleException("smith-loadout", "member.items");
    }
}
