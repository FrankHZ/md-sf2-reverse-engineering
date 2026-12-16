using System.Collections.ObjectModel;

namespace Sf2.Remake.Domain.Battles;

// One immutable session value: the active battle owns it, then transfers it to the
// exploration party. Null at either boundary means unobserved, never an empty store.
public sealed class BattleItemCustody
{
    internal BattleItemCustody(IEnumerable<byte> onceFlags, IReadOnlyDictionary<byte, byte> deals, IEnumerable<byte>? depot = null)
    {
        Depot = Array.AsReadOnly((depot ?? []).ToArray());
        if (Depot.Count > 64 || Depot.Any(item => item >= 127))
            throw new ArgumentOutOfRangeException(nameof(depot));
        OnceFlags = Array.AsReadOnly(onceFlags.Distinct().Order().ToArray());
        Deals = new ReadOnlyDictionary<byte, byte>(deals.ToDictionary(pair => pair.Key, pair => pair.Value));
        if (OnceFlags.Any(flag => flag > 29) || Deals.Any(pair => pair.Key >= 127 || pair.Value > 15))
            throw new ArgumentOutOfRangeException(nameof(deals));
    }
    public IReadOnlyList<byte> Depot { get; }
    internal BattleItemCustody WithDepot(IEnumerable<byte> depot) => new(OnceFlags, Deals, depot);
    public IReadOnlyList<byte> OnceFlags { get; }
    public IReadOnlyDictionary<byte, byte> Deals { get; }
    internal BattleItemCustody Mark(byte flag) => new(OnceFlags.Append(flag), Deals, Depot);
    internal BattleItemCustody AddDeal(byte item) => new(OnceFlags, AddDeal(Deals, item), Depot);

    internal static IReadOnlyDictionary<byte, byte> AddDeal(IReadOnlyDictionary<byte, byte> deals, byte item)
    {
        byte count = (byte)Math.Min(15, deals.GetValueOrDefault(item) + 1);
        return deals.Where(pair => pair.Key != item).Append(new KeyValuePair<byte, byte>(item, count))
            .ToDictionary().AsReadOnly();
    }

    internal BattleItemCustody RemoveDeal(byte item)
    {
        byte count = Deals.GetValueOrDefault(item);
        if (count == 0) return this;
        var deals = Deals.ToDictionary();
        if (count == 1) deals.Remove(item);
        else deals[item] = (byte)(count - 1);
        return new(OnceFlags, deals, Depot);
    }
}

public sealed record EnemyDropItem(byte ItemId, string Name, bool Rare);
public sealed record EnemyDropRow(byte Battle, byte EnemySlot, byte ItemId, byte OnceFlag);

public sealed class EnemyItemDropDefinition
{
    internal EnemyItemDropDefinition(byte battle, IReadOnlyDictionary<ActorRef, byte> enemySlots,
        IEnumerable<EnemyDropRow> rows, IEnumerable<EnemyDropItem> items)
    {
        Battle = battle;
        EnemySlots = new ReadOnlyDictionary<ActorRef, byte>(enemySlots.ToDictionary());
        Rows = Array.AsReadOnly(rows.ToArray());
        Items = new ReadOnlyDictionary<byte, EnemyDropItem>(items.ToDictionary(item => item.ItemId));
    }
    public byte Battle { get; }
    public IReadOnlyDictionary<ActorRef, byte> EnemySlots { get; }
    public IReadOnlyList<EnemyDropRow> Rows { get; }
    public IReadOnlyDictionary<byte, EnemyDropItem> Items { get; }
}

public sealed record BattleItemReceipt(ActorRef Recipient, ActorRef Enemy, EnemyDropItem Item);
