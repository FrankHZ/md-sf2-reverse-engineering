using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Domain.Battles.EnemyTargeting;

namespace Sf2.Remake.Engine.Tests;

public sealed class MithrilOrderSaveTests
{
    // Controlled post-payment and post-return starts. Collect the middle duplicate first.
    private static (MithrilOrders Orders, BattleSourceLoadout Pack, uint Gold, uint Main) Start(int collected)
    {
        var pack = new BattleSourceLoadout([123, 123, 123, 178], [63, 63, 63, 63]);
        var orders = MithrilOrders.None;
        uint gold = 16_234, main = 0xBEEF;
        for (int i = 0; i < 3; i++)
        {
            var paid = MithrilSmith.Pay(orders, pack, 0, 123, 12, gold, main);
            (orders, pack, gold, main) = (paid.Orders, paid.Pack, paid.Gold, paid.MainSeed);
        }
        foreach (int slot in new[] { 1, 0, 2 }.Take(collected))
        {
            var delivery = MithrilSmith.Collect(orders, slot, 69, pack);
            (orders, pack) = (delivery.Orders, delivery.Pack);
        }
        return (orders, pack, gold, main);
    }

    private static IEnumerable<int> Flags(IEnumerable<int> flags, int collected) =>
        flags.Where(flag => flag != 80 || collected > 0).Append(900);

    internal static FieldSnapshotRecord Field(ScenarioDefinition definition, EnemyTargeting choice, int collected, bool church = false)
    {
        var start = OpeningFixture.Create().Start;
        var (orders, pack, gold, main) = Start(collected);
        var seed = start.Party;
        var party = FieldInventory.Replace(seed, [FieldInventory.WithLoadout(seed.Actors[0], pack)],
            seed.ItemCustody!.WithMithrilOrders(orders), gold).WithSeeds(main, seed.ThinkingSeed).WithEnemyTargeting(choice);
        var input = OpeningFixture.At(start, start.Map, start.Position, start.Facing, Flags(start.Flags, collected), party);
        var session = Assert.IsType<SessionStarted>(GameSession.Start(definition, input)).Session;
        var current = session.Current;
        if (!church)
        {
            var capture = session.CaptureFieldSnapshot(current.SessionId, current.Revision);
            Assert.Null(capture.Error);
            return new(1, 1, DateTimeOffset.UnixEpoch, capture.Data!);
        }
        FieldSnapshotRecord? written = null;
        var record = session.RecordChurchSnapshot(current.SessionId, current.Revision, data =>
        {
            written = new(1, 1, DateTimeOffset.UnixEpoch, data);
            return true;
        });
        Assert.Null(record.Error);
        return Assert.IsType<FieldSnapshotRecord>(written);
    }

    internal static BattleSaveRecord Battle(ScenarioDefinition definition, SessionSnapshot current,
        EnemyTargeting active, EnemyTargeting next, int collected)
    {
        var (orders, pack, gold, main) = Start(collected);
        var battle = EnemyTargetingTests.Routed(current.Battle, active);
        var actors = battle.Actors.Select(a => a.IsAlly
            ? a.With(sourceLoadout: pack, progress: a.Progress! with { SourceLoadout = pack })
            : active == Super && a.ProcessingOrder == 128 ? a.With(attack: 8) : a);
        battle = battle.With(actors: actors, mainSeed: main, gold: gold, itemCustody: battle.ItemCustody!.WithMithrilOrders(orders));
        var story = current.Story.Copy(null, flags: Flags(current.Story.Flags, collected),
            fieldPlayer: current.Story.FieldPlayer! with { NextEnemyTargeting = next });
        return new(1, 1, DateTimeOffset.UnixEpoch, BattleSaveFixture.Capture(definition, BattleSaveFixture.At(battle, story)));
    }

    [Theory]
    [InlineData(false, 0, Normal, Normal, 16)]
    [InlineData(true, 1, Normal, Focused, 16)]
    [InlineData(false, 1, Normal, UsaNormal, 16)]
    [InlineData(true, 0, Normal, Hard, 16)]
    [InlineData(false, 0, Normal, Super, 16)]
    [InlineData(false, 1, Normal, Ouch, 16)]
    [InlineData(false, 3, Normal, Focused, 11)]
    [InlineData(false, 0, Normal, Normal, 17)]
    [InlineData(false, 1, Focused, Normal, 17)]
    [InlineData(false, 0, Normal, Focused, 17)]
    [InlineData(false, 1, Focused, Focused, 17)]
    [InlineData(false, 1, Normal, UsaNormal, 17)]
    [InlineData(false, 0, Focused, Hard, 17)]
    [InlineData(false, 1, Super, Ouch, 17)]
    [InlineData(false, 0, Hard, Super, 17)]
    [InlineData(false, 3, Normal, Hard, 15)]
    public void RestoreKeepsExactlyThePaidResultsAndTakesInput(bool church, int collected,
        EnemyTargeting active, EnemyTargeting next, int version)
    {
        bool battle = version is 15 or 17;
        ScenarioDefinition Definition() => battle ? BattleSaveFixture.Create().Definition : OpeningFixture.Create().Definition;
        SaveRecord saved;
        if (battle)
        {
            var (definition, live) = BattleSaveFixture.Create();
            saved = Battle(definition, live, active, next, collected);
        }
        else saved = Field(Definition(), next, collected, church);
        var bytes = OpeningSaveJson.WriteRecord(saved);
        var decoded = OpeningSaveJson.ReadRecord(bytes, 1);
        Assert.Equal(version, decoded.FormatVersion);
        var session = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(Definition(), decoded, RuleCompositions.Sf2())).Session;
        var current = session.Current;
        Assert.Contains(900, current.Story.Flags);
        Assert.Equal(collected > 0, current.Story.Flags.Contains(80));
        if (church) Assert.Contains(399, current.Story.Flags);
        Assert.Equal(next, session.QueryEnemyTargeting().NextBattle);
        var party = current.Exploration?.Party;
        var custody = party?.ItemCustody ?? current.Battle.ItemCustody!;
        var pack = party?.Actors[0].SourceLoadout ?? current.Battle.GetActor(new("ally-0")).SourceLoadout!;
        Assert.Equal(1234u, party?.Gold ?? current.Battle.Gold);
        Assert.Equal(0x0501BEEFu, party?.MainSeed ?? current.Battle.MainSeed);
        Assert.Equal(battle ? 0x80ABCDEFu : uint.MaxValue, party?.ThinkingSeed ?? current.Battle.ThinkingSeed);
        ushort[] expected = collected switch { 0 => [69, 69, 69, 0], 1 => [69, 0, 69, 0], _ => [0, 0, 0, 0] };
        Assert.Equal(expected, custody.MithrilOrders);
        Assert.Equal(new ushort[] { 178 }.Concat(Enumerable.Repeat((ushort)69, collected))
            .Concat(Enumerable.Repeat((ushort)127, 3 - collected)), pack.Items);
        if (battle)
        {
            Assert.Equal(active, session.QueryEnemyTargeting().ThisBattle);
            var capture = session.CaptureBattleSave(current.SessionId, current.Revision);
            Assert.Equal(bytes, OpeningSaveJson.WriteRecord(new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, capture.Data!)));
            EngineTestContent.Accept(session, new Confirm());
            Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
        }
        else
        {
            var capture = session.CaptureFieldSnapshot(current.SessionId, current.Revision);
            Assert.Equal(bytes, OpeningSaveJson.WriteRecord(new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, capture.Data!)));
            EngineTestContent.Accept(session, new Move(ExplorationDirection.South));
            Assert.False(session.Current.CanWaitAtInput);
        }
    }

    [Theory]
    [InlineData(16)]
    [InlineData(17)]
    public void PaidRecordsRequireTheirOwnSlotsAndExplicitChoices(int version)
    {
        bool battle = version == 17;
        var saved = CompositionSaveTests.Capture(version, null);
        var original = Payload(saved);
        JsonObject Owner(JsonNode data) => (battle ? data["battle"]!["custody"] : data["party"])!.AsObject();
        JsonObject Choice(JsonNode data) => (battle ? data["battle"]!["options"] : data["party"])!.AsObject();
        void Reject(Action<JsonNode> edit)
        {
            var root = original.DeepClone();
            edit(root["data"]!);
            RejectPayload(root.ToJsonString());
        }

        Assert.Equal(0, Choice(original["data"]!)["enemyTargeting"]!.GetValue<int>());
        Reject(data => Owner(data).Remove("mithrilOrders"));
        Reject(data => Choice(data).Remove("enemyTargeting"));
        Reject(data => Choice(data)["enemyTargeting"] = 6);
        Reject(data => data["mithrilOrders"] = new JsonArray(69, 0, 0, 0));
        Reject(data => Owner(data)["ready"] = true);
        RejectPayload(original.ToJsonString().Replace("\"mithrilOrders\":", "\"mithrilOrders\":[69,0,0,0],\"mithrilOrders\":"));
        foreach (string bad in new[] { "null", "{}", "[]", "[0,0,0,0]", "[69,0,0]", "[69,0,0,0,0]",
            "[69,null,0,0]", "[123,0,0,0]", "[197,0,0,0]", "[325,0,0,0]", "[-1,0,0,0]", "[\"69\",0,0,0]" })
            Reject(data => Owner(data)["mithrilOrders"] = JsonNode.Parse(bad));
        if (battle)
        {
            Reject(data => data["story"]!["player"]!.AsObject().Remove("nextEnemyTargeting"));
            Reject(data => data["story"]!["player"]!["nextEnemyTargeting"] = 6);
            Reject(data => Choice(data)["enemyTargeting"] = 2);
            Reject(data => data["battle"]!["actors"]![0]!["superBase"] = false);
            Reject(data => Owner(data).Remove("depot"));
            Reject(data => data.AsObject().Remove("hasClassTerms"));
            Reject(data => data["layoutWords"] = new JsonArray(0));
        }
        original["formatVersion"] = battle ? 16 : 17;
        RejectPayload(original.ToJsonString());
    }

    [Theory]
    [InlineData(1)] [InlineData(8)] [InlineData(9)]
    [InlineData(10)] [InlineData(11)] [InlineData(12)]
    [InlineData(13)] [InlineData(14)] [InlineData(15)]
    public void EmptyWritersOmitOrdersAndRejectInjectedSlots(int version)
    {
        var root = Payload(CompositionSaveTests.Capture(version, null));
        var data = root["data"]!;
        var owner = data["party"] ?? data["battle"]?["custody"] ?? data;
        Assert.False(owner.AsObject().ContainsKey("mithrilOrders"));
        owner["mithrilOrders"] = new JsonArray(69, 0, 0, 0);
        RejectPayload(root.ToJsonString());
    }

    private static JsonNode Payload(SaveRecord record)
    {
        var envelope = JsonNode.Parse(OpeningSaveJson.WriteRecord(record))!;
        return JsonNode.Parse(Convert.FromBase64String(envelope["payload"]!.GetValue<string>()))!;
    }

    private static void RejectPayload(string json)
    {
        var bytes = Encoding.UTF8.GetBytes(json);
        var envelope = JsonSerializer.SerializeToUtf8Bytes(new
        {
            payload = Convert.ToBase64String(bytes), sha256 = Convert.ToHexString(SHA256.HashData(bytes)),
        });
        Assert.Throws<SaveFormatException>(() => OpeningSaveJson.ReadRecord(envelope, 1));
    }
}
