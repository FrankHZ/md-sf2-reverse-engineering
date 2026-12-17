using System.Collections.ObjectModel;

namespace Sf2.Remake.Domain.Battles;

// Zero is a hole. Two orders for the same weapon remain independently collectible.
internal sealed class MithrilOrders : ReadOnlyCollection<ushort>
{
    internal const int Capacity = 4;
    internal static MithrilOrders None { get; } = new(new ushort[Capacity]);

    internal MithrilOrders(IEnumerable<ushort> slots) : base(slots.ToArray())
    {
        if (Count != Capacity || this.Any(word => word != 0 && !MithrilSmith.IsWeapon(word)))
            throw new ArgumentOutOfRangeException(nameof(slots));
    }

    internal bool IsEmpty => this.All(word => word == 0);
    internal int FirstOpenSlot => IndexOf(0);

    internal MithrilOrders WithSlot(int slot, ushort weapon)
    {
        var slots = this.ToArray();
        slots[slot] = weapon;
        return new(slots);
    }
}
