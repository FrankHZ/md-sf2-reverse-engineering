using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class CaravanDepotPersistenceTests
{
    [Theory]
    [InlineData(null, true)]
    [InlineData("[61,0,61]", true)]
    [InlineData("null", false)]
    [InlineData("[127]", false)]
    [InlineData("[126]", false)]
    public void AuthoredInitialCustodyAdmitsOnlyKnownOrderedIdentities(string? depot, bool accepted)
    {
        var document = EngineTestContent.Document("battle-drops");
        if (depot is not null)
            document["battle"]!["start"]!["itemCustody"]!["depot"] = JsonNode.Parse(depot);
        var read = EngineTestContent.Reader(document).Read();
        if (accepted)
        {
            var input = Assert.IsType<ExplorationReadAccepted>(read);
            Assert.Equal(depot is null ? Array.Empty<DepotStack>() : [new(61, 2), new(0, 1)], input.Start.Party.ItemCustody!.Depot);
        }
        else
            Assert.IsType<ScenarioReadRejected>(read);
    }

    internal static readonly FieldPreparationDefinition Items = new(
        [new(0, "Herb", false, false), new(1, "Seed", false, false), new(19, "Ring", true, false)]);

    private static readonly DepotStacks Stock = new([new(0, 2), new(19, 1), new(275, int.MaxValue)]);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ColdContinueAndNextCaptureKeepOrderedWordsAndQuantities(bool battle)
    {
        var (definition, record) = Record(battle);
        byte[] bytes = OpeningSaveJson.WriteRecord(record);
        var decoded = OpeningSaveJson.ReadRecord(bytes, 1);
        Assert.Equal(battle ? 9 : 8, decoded.FormatVersion);
        var session = Restore(definition, decoded);
        var custody = battle ? session.Current.Battle.ItemCustody! : session.Current.Exploration!.Party.ItemCustody!;
        Assert.Equal(Stock, custody.Depot);
        Assert.Equal((byte)2, Assert.Single(custody.OnceFlags));
        Assert.Equal((byte)3, custody.Deals[1]);
        var depot = battle
            ? BattleSaveFixture.Capture(definition, BattleSaveFixture.Stay(session.Current)).Battle.Custody.Depot
            : session.CaptureFieldSnapshot(session.Current.SessionId, session.Current.Revision).Data!.Snapshot.Party.Depot;
        Assert.Equal(Stock, Assert.IsType<SavedDepot.Current>(depot).Stacks);
        Assert.Equal(bytes, OpeningSaveJson.WriteRecord(decoded));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(6)]
    public void LegacyIdsAreValidatedBeforeMergingAndNeverWrittenBack(int version)
    {
        bool battle = version == 2;
        var (definition, record) = Record(battle);
        byte[] Legacy(string? ids) => Rewrite(record, version, ids);
        var old = OpeningSaveJson.ReadRecord(Legacy("[0,19,0]"), 1);
        Assert.Equal(version, old.FormatVersion);
        var session = Restore(definition, old);
        var rewritten = battle
            ? (SaveRecord)new BattleSaveRecord(1, 2, DateTimeOffset.UnixEpoch, BattleSaveFixture.Capture(definition, session.Current))
            : new FieldSnapshotRecord(1, 2, DateTimeOffset.UnixEpoch,
                session.CaptureFieldSnapshot(session.Current.SessionId, session.Current.Revision).Data!);
        var next = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(rewritten), 1);
        Assert.Equal(battle ? 9 : 8, next.FormatVersion);
        var cold = Restore(definition, next);
        Assert.Equal(new DepotStack[] { new(0, 2), new(19, 1) },
            battle ? cold.Current.Battle.ItemCustody!.Depot : cold.Current.Exploration!.Party.ItemCustody!.Depot);
        Assert.Equal(new DepotStack[] { new(0, 2), new(19, 1) },
            battle ? session.Current.Battle.ItemCustody!.Depot : session.Current.Exploration!.Party.ItemCustody!.Depot);
        Assert.Throws<SaveFormatException>(() => OpeningSaveJson.WriteRecord(old));
        foreach (string ids in new[] { "null", "[127]", "[275]", "[-1]", "[1.5]", "{}", "[{\"word\":0,\"quantity\":1}]",
            "[" + string.Join(',', Enumerable.Repeat(0, 65)) + "]" })
            Assert.Throws<SaveFormatException>(() => OpeningSaveJson.ReadRecord(Legacy(ids), 1));
        if (battle)
            Assert.Empty(Restore(definition, OpeningSaveJson.ReadRecord(Legacy(null), 1)).Current.Battle.ItemCustody!.Depot);
        else
        {
            Assert.Throws<SaveFormatException>(() => OpeningSaveJson.ReadRecord(Legacy(null), 1));
            Assert.Equal("save-depot", Assert.Throws<SaveFormatException>(() =>
                OpeningSaveJson.ReadRecord(Legacy("[127]"), 1)).Code);
        }
        var unknown = OpeningSaveJson.ReadRecord(Legacy("[126]"), 1);
        Assert.IsType<SessionStartFailed>(SaveRecordRestore.Restore(definition, unknown, RuleCompositions.Sf2()));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InvalidStackRecordsNeverDefaultOrMerge(bool battle)
    {
        var (definition, record) = Record(battle);
        SaveRecord Read(string? payload) => OpeningSaveJson.ReadRecord(Rewrite(record, record.FormatVersion, payload), 1);
        static string Rows(params int[] words) => JsonSerializer.Serialize(words.Select(word => new { word, quantity = 1 }));
        foreach (string? rows in new[] { null, "null", "[0]", "[{}]", "[{\"word\":0}]", "[{\"quantity\":1}]",
            "[{\"word\":19,\"quantity\":0}]", "[{\"word\":0,\"quantity\":-1}]", "[{\"word\":0,\"quantity\":2147483648}]",
            Rows(19, 19), Rows(403), Rows(127), Rows(512), Rows(Enumerable.Range(0, 65).ToArray()) })
            Assert.Throws<SaveFormatException>(() => Read(rows));
        foreach (int word in new[] { 126, 256 })
            Assert.IsType<SessionStartFailed>(SaveRecordRestore.Restore(definition, Read(Rows(word)), RuleCompositions.Sf2()));
        Assert.Equal("save-shape", Assert.Throws<SaveFormatException>(() =>
            Read("[{\"word\":0,\"quantity\":1,\"extra\":null}]")).Code);
    }

    private static GameSession Restore(ScenarioDefinition definition, SaveRecord record) =>
        Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, record, RuleCompositions.Sf2())).Session;

    private static (ScenarioDefinition Definition, SaveRecord Record) Record(bool battle)
    {
        static ScenarioDefinition Bind(ScenarioDefinition basis) => new(basis.Package,
            basis.Encounters.Values.Select(e => e.Encounter == "opening" ? PrivateFieldPreparation.Equipment(e, RingEquipmentTests.Source()) : e),
            exploration: basis.Exploration, encounterStarts: basis.EncounterStarts.Values)
            { SaveRecipeRevision = basis.SaveRecipeRevision, FieldPreparation = Items };
        if (battle)
        {
            var (definition, current) = BattleSaveFixture.Create();
            definition = Bind(definition);
            var state = current.Battle.With(itemCustody: current.Battle.ItemCustody!.WithDepot(Stock));
            var data = BattleSaveFixture.Capture(definition, BattleSaveFixture.At(state, current.Story));
            return (definition, new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, data));
        }
        var (field, start) = OpeningFixture.Create();
        field = Bind(field);
        var seed = start.Party;
        var party = seed.WithResources(seed.Actors, seed.Gold, seed.ItemCustody!.WithDepot(Stock));
        var session = Assert.IsType<SessionStarted>(GameSession.Start(field,
            OpeningFixture.At(start, start.Map, start.Position, start.Facing, party: party))).Session;
        var save = session.CaptureFieldSnapshot(session.Current.SessionId, session.Current.Revision);
        Assert.Null(save.Error);
        return (field, new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, save.Data!));
    }

    internal static SaveRecord LegacyBattle(BattleSaveData data, int version) =>
        OpeningSaveJson.ReadRecord(Rewrite(new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, data), version, null), 1);

    internal static byte[] Rewrite(SaveRecord record, int version, string? rows)
    {
        var envelope = JsonNode.Parse(OpeningSaveJson.WriteRecord(record))!;
        var root = JsonNode.Parse(Convert.FromBase64String(envelope["payload"]!.GetValue<string>()))!;
        root["formatVersion"] = version;
        var data = root["data"]!.AsObject();
        if (version is 2 or 4) data.Remove("hasClassTerms");
        var owner = record switch
        {
            OpeningSaveRecord => data,
            BattleSaveRecord => data["battle"]!["custody"]!,
            _ => data["party"]!,
        };
        if (rows is null) owner.AsObject().Remove("depot");
        else owner["depot"] = JsonNode.Parse(rows);
        byte[] payload = JsonSerializer.SerializeToUtf8Bytes(root);
        envelope["payload"] = Convert.ToBase64String(payload);
        envelope["sha256"] = Convert.ToHexString(SHA256.HashData(payload));
        return JsonSerializer.SerializeToUtf8Bytes(envelope);
    }
}
