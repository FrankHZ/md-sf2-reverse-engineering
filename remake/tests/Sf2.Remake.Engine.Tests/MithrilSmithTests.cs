using Sf2.Remake.Domain.Battles;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class MithrilSmithTests
{
    private static readonly BattleSourceLoadout Holder = new([123, 403, 123, 275], [5, 66]);

    [Theory]
    [InlineData(12, 69, 68, 66, 65)]
    [InlineData(23, 69, 68, 66, 65)]
    [InlineData(13, 81, 83, 82, 80)]
    [InlineData(14, 81, 83, 82, 80)]
    [InlineData(15, 43, 42, 41, 40)]
    [InlineData(17, 100, 98, 95, 96)]
    [InlineData(18, 100, 98, 95, 96)]
    [InlineData(19, 100, 99, 95, 97)]
    [InlineData(21, 54, 54, 53, 52)]
    [InlineData(22, 54, 54, 53, 52)]
    [InlineData(25, 54, 54, 53, 52)]
    [InlineData(27, 109, 108, 107, 65)]
    [InlineData(20, 31, 31, 30, 30)]
    public void EachDirectClassUsesAllFourConditionalDrawsEvenForRepeatedWeapons(
        byte classId, ushort first, ushort second, ushort third, ushort last)
    {
        // The winning draw lands just below 1/16, 1/8 or 1/4. The fourth case narrowly misses 1/4.
        CheckPick(classId, 0xD9D8, first, 1);
        CheckPick(classId, 0xDBD5, second, 2);
        CheckPick(classId, 0x8986, third, 3);
        CheckPick(classId, 0x8F00, last, 4);
    }

    [Fact]
    public void JustMissingTheFirstOrSecondThresholdContinuesThroughTheGuaranteedDraw()
    {
        CheckPick(12, 0x289D, 65, 4); // first draw reaches 0x1000
        CheckPick(12, 0x7F6E, 65, 4); // second draw reaches 0x2000
        CheckPick(12, 0x022C, 65, 4); // fourth draw reaches 0x9000 and still succeeds
    }

    [Fact]
    public void HeroStartsOnSwordsAndOnlyBaronsDrawForAxesOrSwordsFirst()
    {
        CheckPick(12, 0, 69, 1);
        foreach (byte baron in new byte[] { 16, 31 })
        {
            CheckPick(baron, 0, 43, 2);
            CheckPick(baron, 0x09D8, 40, 5); // first draw reaches 0x7FFF
            CheckPick(baron, 0x589D, 65, 5); // first draw reaches 0x8000
            Assert.Equal(0x1E0BBEEFu, CheckPick(baron, 0x1000, 65, 5));
        }
    }

    private static uint CheckPick(byte classId, ushort high, ushort weapon, int draws)
    {
        uint seed = ((uint)high << 16) | 0xBEEF;
        var paid = MithrilSmith.Pay(MithrilOrders.None, Holder, 2, 123, classId, 5000, seed);
        Assert.Equal(new ushort[] { weapon, 0, 0, 0 }, paid.Orders);
        for (int i = 0; i < draws; i++)
            high = unchecked((ushort)(13 * high + 7));
        Assert.Equal(((uint)high << 16) | 0xBEEF, paid.MainSeed);
        return paid.MainSeed;
    }

    [Fact]
    public void PaymentCompactsOnlyTheSelectedCopyAndPreservesPriorOrders()
    {
        var orders = new MithrilOrders([69, 0, 43, 0]);
        var paid = MithrilSmith.Pay(orders, Holder, 2, 123, 12, 5000, 0);
        Assert.Equal(0u, paid.Gold);
        Assert.Equal(1, paid.OrderSlot);
        Assert.Equal(new ushort[] { 69, 69, 43, 0 }, paid.Orders);
        Assert.Equal(new ushort[] { 123, 403, 275, 127 }, paid.Pack.Items);
        Assert.Equal(Holder.Spells, paid.Pack.Spells);
        Assert.Equal(new ushort[] { 123, 403, 123, 275 }, Holder.Items);
        Assert.Equal(new ushort[] { 69, 0, 43, 0 }, orders);
    }

    [Fact]
    public void OnlyTheFifteenSmithClassesCanPay()
    {
        byte[] eligible = [12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 25, 27, 31];
        foreach (byte id in Enumerable.Range(0, 256).Select(i => (byte)i).Except(eligible))
            Assert.Equal("smith-class", Assert.Throws<BattleRuleException>(() =>
                MithrilSmith.Pay(MithrilOrders.None, Holder, 0, 123, id, 5000, 0)).Code);
        Assert.Equal("smith-class", Assert.Throws<BattleRuleException>(() =>
            MithrilSmith.Pay(MithrilOrders.None, Holder, 0, 123, null, 5000, 0)).Code);
    }

    [Fact]
    public void RejectedPaymentsLeaveMaterialAndOrdersAvailableForRetry()
    {
        var pack = new BattleSourceLoadout([123, 251, 379, 6], [5]);
        var full = new MithrilOrders([69, 69, 43, 31]);
        void Reject(string code, int slot, ushort word, uint gold = 5000, MithrilOrders? orders = null) =>
            Assert.Equal(code, Assert.Throws<BattleRuleException>(() =>
                MithrilSmith.Pay(orders ?? MithrilOrders.None, pack, slot, word, 16, gold, 0x1000BEEF)).Code);

        Reject("smith-gold", 0, 123, 4999);
        Reject("smith-stale-slot", -1, 123);
        Reject("smith-stale-slot", 4, 123);
        Reject("smith-stale-slot", 0, 6);
        Reject("smith-stale-slot", 1, 123);
        Reject("smith-material", 1, 251);
        Reject("smith-material", 2, 379);
        Reject("smith-material", 3, 6);
        Reject("smith-full", 0, 123, orders: full);
        Assert.Equal(new ushort[] { 69, 69, 43, 31 }, full);
        Assert.Equal(new ushort[] { 123, 251, 379, 6 }, pack.Items);
        var retry = MithrilSmith.Pay(MithrilOrders.None, pack, 0, 123, 16, 5001, 0x1000BEEF);
        Assert.Equal(1u, retry.Gold);
        Assert.Equal(0x1E0BBEEFu, retry.MainSeed);
        Assert.Equal(new ushort[] { 65, 0, 0, 0 }, retry.Orders);
    }

    [Fact]
    public void CollectionUsesTheActualHoleAndOnlyFreesTheOfferedDuplicate()
    {
        var orders = new MithrilOrders([69, 43, 69, 31]);
        var pack = new BattleSourceLoadout([403, 127, 69, 275], [5]);
        var delivery = MithrilSmith.Collect(orders, 2, 69, pack);
        Assert.Equal(1, delivery.ItemSlot);
        Assert.Equal(new ushort[] { 403, 69, 69, 275 }, delivery.Pack.Items);
        Assert.Equal(pack.Spells, delivery.Pack.Spells);
        Assert.Equal(new ushort[] { 69, 43, 0, 31 }, delivery.Orders);
        Assert.Equal(new ushort[] { 69, 43, 69, 31 }, orders);
        Assert.Equal(new ushort[] { 403, 127, 69, 275 }, pack.Items);
        Assert.Equal("smith-stale-order", Assert.Throws<BattleRuleException>(() =>
            MithrilSmith.Collect(delivery.Orders, 2, 69, pack)).Code);
        var paid = MithrilSmith.Pay(delivery.Orders, Holder, 0, 123, 15, 5000, 0);
        Assert.Equal(new ushort[] { 69, 43, 43, 31 }, paid.Orders);
    }

    [Fact]
    public void FullPackAndStaleOffersPreserveTheOrder()
    {
        var orders = new MithrilOrders([69, 0, 43, 0]);
        Assert.Equal("give-full", Assert.Throws<BattleRuleException>(() =>
            MithrilSmith.Collect(orders, 0, 69, Holder)).Code);
        var pack = new BattleSourceLoadout([127, 127, 127, 127], []);
        void Reject(int slot, ushort word) => Assert.Equal("smith-stale-order",
            Assert.Throws<BattleRuleException>(() => MithrilSmith.Collect(orders, slot, word, pack)).Code);
        Reject(-1, 69);
        Reject(4, 69);
        Reject(1, 0);
        Reject(1, 69);
        Reject(2, 69);
        Reject(0, 197);
        Assert.Equal(new ushort[] { 69, 0, 43, 0 }, orders);
        Assert.Equal(new ushort[] { 123, 403, 123, 275 }, Holder.Items);
        Assert.Equal(new ushort[] { 69, 127, 127, 127 }, MithrilSmith.Collect(orders, 0, 69, pack).Pack.Items);
    }

    [Fact]
    public void MalformedPacksCannotPayOrReceive()
    {
        var orders = new MithrilOrders([69, 0, 0, 0]);
        foreach (var items in new ushort[][] { [123, 127, 127], [123, 127, 127, 512] })
        {
            var pack = new BattleSourceLoadout(items, []);
            Assert.Equal("smith-loadout", Assert.Throws<BattleRuleException>(() =>
                MithrilSmith.Pay(orders, pack, 0, 123, 12, 5000, 0)).Code);
            Assert.Equal("smith-loadout", Assert.Throws<BattleRuleException>(() =>
                MithrilSmith.Collect(orders, 0, 69, pack)).Code);
        }
    }

    [Fact]
    public void OrdersCopyExactlyFourBareResultsOrZeroes()
    {
        ushort[] slots = [0, 69, 0, 69];
        var orders = new MithrilOrders(slots);
        slots[1] = 0;
        Assert.Equal(new ushort[] { 0, 69, 0, 69 }, orders);
        Assert.Throws<ArgumentOutOfRangeException>(() => new MithrilOrders([0, 0, 0]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new MithrilOrders([0, 0, 0, 0, 0]));
        foreach (ushort invalid in new ushort[] { 67, 123, 127, 197, 325, 581 })
            Assert.Throws<ArgumentOutOfRangeException>(() => new MithrilOrders([0, invalid, 0, 0]));
    }
}
