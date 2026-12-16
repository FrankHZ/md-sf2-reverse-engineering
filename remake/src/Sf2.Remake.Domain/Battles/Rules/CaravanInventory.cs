namespace Sf2.Remake.Domain.Battles;

// Prepare both immutable stores before the caller publishes either one.
internal static class CaravanInventory
{
    internal static (BattleSourceLoadout Pack, DepotStacks Depot) Deposit(
        BattleSourceLoadout pack, DepotStacks depot, int slot, ushort expectedWord, bool cursed)
    {
        ushort word = Outgoing(pack, slot, expectedWord, cursed);
        return (BattleInventory.Remove(pack, slot), depot.Store(word));
    }

    internal static (BattleSourceLoadout Pack, DepotStacks Depot) Derive(
        BattleSourceLoadout pack, DepotStacks depot, int index, DepotStack expected,
        int? returnSlot = null, ushort? expectedReturn = null, bool cursed = false)
    {
        var remaining = depot.Take(index, expected);
        var (received, returned) = Receive(pack, expected.Word, returnSlot, expectedReturn, cursed);
        return (received, returned is { } word ? remaining.Store(word) : remaining);
    }

    internal static (DepotStacks Depot, IReadOnlyDictionary<byte, byte> Deals) Drop(
        DepotStacks depot, IReadOnlyDictionary<byte, byte> deals, int index, DepotStack expected,
        BattleDiscardItem terms)
    {
        var remaining = depot.Take(index, expected);
        byte item = (byte)(expected.Word & 127);
        CheckDrop(item, terms);
        return (remaining, terms.Rare ? BattleItemCustody.AddDeal(deals, item) : deals.ToDictionary().AsReadOnly());
    }

    // Live custody still stores individual IDs until the service and save formats switch together.
    internal static (BattleSourceLoadout Pack, BattleItemCustody Custody) Deposit(
        BattleSourceLoadout pack, BattleItemCustody custody, int slot, ushort expectedWord, bool cursed)
    {
        if (custody.Depot.Count == 64)
            throw new BattleRuleException("depot-full", "depot");
        ushort word = Outgoing(pack, slot, expectedWord, cursed);
        var stored = custody.WithDepot(custody.Depot.Append((byte)(word & 127)));
        return (BattleInventory.Remove(pack, slot), stored);
    }

    internal static (BattleSourceLoadout Pack, BattleItemCustody Custody) Derive(
        BattleSourceLoadout pack, BattleItemCustody custody, int index, byte expectedItem,
        int? returnSlot = null, ushort? expectedReturn = null, bool cursed = false)
    {
        byte item = Selected(custody, index, expectedItem);
        var (received, returned) = Receive(pack, item, returnSlot, expectedReturn, cursed);
        var stored = custody.Depot.ToList();
        stored.RemoveAt(index);
        if (returned is { } word)
            stored.Add((byte)(word & 127));
        return (received, custody.WithDepot(stored));
    }

    internal static BattleItemCustody Drop(BattleItemCustody custody, int index, byte expectedItem,
        BattleDiscardItem terms)
    {
        byte item = Selected(custody, index, expectedItem);
        CheckDrop(item, terms);
        var stored = custody.Depot.ToList();
        stored.RemoveAt(index);
        var changed = custody.WithDepot(stored);
        return terms.Rare ? changed.AddDeal(item) : changed;
    }

    internal static byte Selected(BattleItemCustody custody, int index, byte expectedItem)
    {
        if (index < 0 || index >= custody.Depot.Count || custody.Depot[index] != expectedItem)
            throw new BattleRuleException("depot-stale-item", "depot.index");
        return expectedItem;
    }

    private static void CheckDrop(byte item, BattleDiscardItem terms)
    {
        if (terms.ItemId != item)
            throw new BattleRuleException("depot-item", "item");
        if (terms.Unsellable)
            throw new BattleRuleException("depot-unsellable", "item");
    }

    private static (BattleSourceLoadout Pack, ushort? Returned) Receive(
        BattleSourceLoadout pack, ushort word, int? returnSlot, ushort? expectedReturn, bool cursed)
    {
        if (!ValidPack(pack))
            throw new BattleRuleException("depot-loadout", "member.items");
        bool full = pack.Items.All(value => (value & 127) != 127);
        if (full != returnSlot.HasValue || returnSlot.HasValue != expectedReturn.HasValue)
            throw new BattleRuleException("depot-exchange-required", "pack");
        ushort? returned = null;
        if (returnSlot is { } slot)
        {
            returned = Outgoing(pack, slot, expectedReturn!.Value, cursed);
            pack = BattleInventory.Remove(pack, slot);
        }
        return (BattleInventory.Add(pack, word), returned);
    }

    private static bool ValidPack(BattleSourceLoadout pack) =>
        pack.Items.Count == 4 && pack.Items.All(word => word <= 511);

    private static ushort Outgoing(BattleSourceLoadout pack, int slot, ushort expectedWord, bool cursed)
    {
        if (!ValidPack(pack) || slot is < 0 or >= 4 || pack.Items[slot] != expectedWord || (expectedWord & 127) == 127)
            throw new BattleRuleException("depot-stale-slot", "pack.slot");
        if (cursed && (expectedWord & 128) != 0)
            throw new BattleRuleException("depot-equipped-curse", "pack.slot");
        return BattleInventory.Unequipped(expectedWord);
    }
}
