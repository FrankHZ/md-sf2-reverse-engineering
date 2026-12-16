using Sf2.Remake.Domain.Battles;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class CaravanInventoryTests
{
    [Fact]
    public void MarkAndDealUpdatesPreserveOrderedStockAndPriorCustody()
    {
        var depot = new DepotStacks([new(61, 2), new(275, 1)]);
        var custody = new BattleItemCustody([2], new Dictionary<byte, byte> { [61] = 14 }, depot);
        var marked = custody.Mark(4).AddDeal(61);
        var removed = marked.RemoveDeal(61);
        Assert.Equal(new byte[] { 2, 4 }, marked.OnceFlags);
        Assert.Equal(15, marked.Deals[61]);
        Assert.Equal(14, removed.Deals[61]);
        Assert.Equal(depot, marked.Depot);
        Assert.Equal(depot, removed.Depot);
        Assert.Equal(14, custody.Deals[61]);
        Assert.Equal(new byte[] { 2 }, custody.OnceFlags);
    }
}
