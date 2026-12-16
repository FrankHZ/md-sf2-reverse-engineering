using Sf2.Remake.Domain.Battles;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class DepotStackTests
{
    [Fact]
    public void WornDamagedRingMergesOnlyWithDamagedCopiesAndReturnsUnequipped()
    {
        var pack = new BattleSourceLoadout([403, 275, 7, 127], [5]);
        var depot = new DepotStacks([new(19, 1)]);
        var first = CaravanInventory.Deposit(pack, depot, 0, 403, false);
        Assert.Equal(new ushort[] { 275, 7, 127, 127 }, first.Pack.Items);
        Assert.Equal(new DepotStack[] { new(19, 1), new(275, 1) }, first.Depot);
        var second = CaravanInventory.Deposit(first.Pack, first.Depot, 0, 275, false);
        Assert.Equal(new DepotStack[] { new(19, 1), new(275, 2) }, second.Depot);
        var back = CaravanInventory.Derive(second.Pack, second.Depot, 1, new(275, 2));
        Assert.Equal(new ushort[] { 7, 275, 127, 127 }, back.Pack.Items);
        Assert.Equal(pack.Spells, back.Pack.Spells);
        Assert.Equal(first.Depot, back.Depot);
        Assert.Equal(new ushort[] { 403, 275, 7, 127 }, pack.Items);
    }

    private static DepotStacks Full(int quantity) =>
        new(Enumerable.Range(0, 64).Select(i => new DepotStack((ushort)i, i == 3 ? quantity : 1)));

    [Fact]
    public void LastCopyFreesARowForTheUnequippedReturnAtTheTail()
    {
        var depot = Full(1);
        var pack = new BattleSourceLoadout([1, 403, 2, 4], []);
        var swap = CaravanInventory.Derive(pack, depot, 3, depot[3], 1, 403);
        Assert.Equal(new ushort[] { 1, 2, 4, 3 }, swap.Pack.Items);
        Assert.Equal(depot.Where(row => row.Word != 3).Append(new DepotStack(275, 1)), swap.Depot);
        Assert.Equal(new DepotStack(3, 1), depot[3]);
    }

    [Fact]
    public void FullDepotAcceptsOnlyMatchingDepositsAndReturnsWhenAnotherCopyRemains()
    {
        var depot = Full(2);
        var pack = new BattleSourceLoadout([1, 403, 2, 4], []);
        Assert.Equal("depot-full", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Deposit(pack, depot, 1, 403, false)).Code);
        Assert.Equal("depot-full", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Derive(pack, depot, 3, depot[3], 1, 403)).Code);
        Assert.Equal(new ushort[] { 1, 403, 2, 4 }, pack.Items);
        Assert.Equal(Full(2), depot);

        var added = CaravanInventory.Deposit(pack, depot, 0, 1, true);
        Assert.Equal(new ushort[] { 403, 2, 4, 127 }, added.Pack.Items);
        Assert.Equal(new DepotStack(1, 2), added.Depot[1]);
        var swap = CaravanInventory.Derive(pack, depot, 3, depot[3], 0, 1);
        Assert.Equal(new ushort[] { 403, 2, 4, 3 }, swap.Pack.Items);
        Assert.Equal(Full(1).Select(row => row.Word == 1 ? new DepotStack(1, 2) : row), swap.Depot);
    }

    [Fact]
    public void ExchangeChecksOverflowAfterWithdrawal()
    {
        var depot = Full(int.MaxValue);
        var pack = new BattleSourceLoadout([3, 4, 5, 6], []);
        Assert.Equal("depot-overflow", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Deposit(pack, depot, 0, 3, false)).Code);
        Assert.Equal("depot-overflow", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Derive(pack, depot, 2, depot[2], 0, 3)).Code);
        Assert.Equal(Full(int.MaxValue), depot);
        Assert.Equal(new ushort[] { 3, 4, 5, 6 }, pack.Items);
        var swap = CaravanInventory.Derive(pack, depot, 3, depot[3], 0, 3);
        Assert.Equal(depot, swap.Depot);
        Assert.Equal(new ushort[] { 4, 5, 6, 3 }, swap.Pack.Items);
    }

    [Fact]
    public void StaleRowsSlotsAndWornCursesLeaveBothStoresAlone()
    {
        var depot = new DepotStacks([new(275, 2)]);
        var pack = new BattleSourceLoadout([178, 3, 4, 5], []);
        Assert.Equal("depot-stale-item", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Derive(pack, depot, 1, depot[0], 1, 3)).Code);
        Assert.Equal("depot-stale-item", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Derive(pack, depot, 0, new(19, 2), 1, 3)).Code);
        Assert.Equal("depot-stale-item", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Derive(pack, depot, 0, new(275, 1), 1, 3)).Code);
        Assert.Equal("depot-stale-slot", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Derive(pack, depot, 0, depot[0], 1, 4)).Code);
        Assert.Equal("depot-equipped-curse", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Deposit(pack, depot, 0, 178, true)).Code);
        Assert.Equal("depot-equipped-curse", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Derive(pack, depot, 0, depot[0], 0, 178, true)).Code);
        Assert.Equal("depot-exchange-required", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Derive(pack, depot, 0, depot[0])).Code);
        Assert.Equal(new DepotStack(275, 2), Assert.Single(depot));
        Assert.Equal(new ushort[] { 178, 3, 4, 5 }, pack.Items);
    }

    [Fact]
    public void DropChecksTermsAndCreditsOneRareCopyPerDiscardUpToTheDealsLimit()
    {
        var depot = new DepotStacks([new(275, 2), new(1, 1)]);
        var deals = new Dictionary<byte, byte> { [19] = 13, [4] = 1 };
        var rare = new BattleDiscardItem(19, "ring", true, false);
        Assert.Equal("depot-unsellable", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Drop(depot, deals, 0, depot[0], rare with { Unsellable = true })).Code);
        Assert.Equal("depot-item", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Drop(depot, deals, 1, depot[1], rare)).Code);
        var first = CaravanInventory.Drop(depot, deals, 0, depot[0], rare);
        Assert.Equal(new DepotStack(275, 1), first.Depot[0]);
        Assert.Equal(14, first.Deals[19]);
        Assert.Equal("depot-stale-item", Assert.Throws<BattleRuleException>(() =>
            CaravanInventory.Drop(first.Depot, first.Deals, 0, depot[0], rare)).Code);
        var last = CaravanInventory.Drop(first.Depot, first.Deals, 0, first.Depot[0], rare);
        Assert.Equal(new DepotStack(1, 1), Assert.Single(last.Depot));
        Assert.Equal(15, last.Deals[19]);
        Assert.Equal(1, last.Deals[4]);
        var ordinary = CaravanInventory.Drop(last.Depot, last.Deals, 0, last.Depot[0], new(1, "item", false, false));
        Assert.Empty(ordinary.Depot);
        Assert.Equal(last.Deals, ordinary.Deals);
        Assert.Equal(13, deals[19]);
        Assert.Equal(new DepotStack(275, 2), depot[0]);
    }

    [Fact]
    public void RowsAreCopiedAndRequireUniqueUnequippedWordsAndPositiveQuantities()
    {
        DepotStack[] rows = [new(275, 1)];
        var depot = new DepotStacks(rows);
        rows[0] = new(19, 1);
        Assert.Equal(new DepotStack(275, 1), depot[0]);
        Assert.Throws<ArgumentOutOfRangeException>(() => new DepotStacks([new(1, 1), new(1, 2)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new DepotStacks([new(1, 0)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new DepotStacks([new(403, 1)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new DepotStacks([new(127, 1)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new DepotStacks([new(512, 1)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new DepotStacks(Full(1).Append(new DepotStack(64, 1))));
    }
}
