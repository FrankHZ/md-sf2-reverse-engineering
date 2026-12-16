using System.Collections.ObjectModel;

namespace Sf2.Remake.Domain.Battles;

public readonly record struct DepotStack(ushort Word, int Quantity);

public sealed class DepotStacks : ReadOnlyCollection<DepotStack>
{
    internal const int Capacity = 64;

    internal DepotStacks(IEnumerable<DepotStack> rows) : base(rows.ToArray())
    {
        if (Count > Capacity || this.Any(row => row.Quantity <= 0 || (row.Word & 127) == 127 ||
            row.Word != BattleInventory.Unequipped(row.Word)) || this.DistinctBy(row => row.Word).Count() != Count)
            throw new ArgumentOutOfRangeException(nameof(rows));
    }

    internal static DepotStacks FromIds(IReadOnlyList<byte> ids)
    {
        if (ids.Count > Capacity || ids.Any(item => item >= 127))
            throw new ArgumentOutOfRangeException(nameof(ids));
        return new(ids.GroupBy(item => item).Select(group => new DepotStack(group.Key, group.Count())));
    }

    internal ushort Selected(int index, DepotStack expected)
    {
        if (index < 0 || index >= Count || this[index] != expected)
            throw new BattleRuleException("depot-stale-item", "depot.index");
        return expected.Word;
    }

    internal DepotStacks Take(int index, DepotStack expected)
    {
        Selected(index, expected);
        var rows = this.ToList();
        if (expected.Quantity == 1)
            rows.RemoveAt(index);
        else
            rows[index] = expected with { Quantity = expected.Quantity - 1 };
        return new(rows);
    }

    internal DepotStacks Store(ushort word)
    {
        var rows = this.ToList();
        int index = rows.FindIndex(row => row.Word == word);
        if (index < 0)
        {
            if (Count == Capacity)
                throw new BattleRuleException("depot-full", "depot");
            rows.Add(new(word, 1));
        }
        else
        {
            if (rows[index].Quantity == int.MaxValue)
                throw new BattleRuleException("depot-overflow", "depot.quantity");
            rows[index] = new(word, rows[index].Quantity + 1);
        }
        return new(rows);
    }
}
