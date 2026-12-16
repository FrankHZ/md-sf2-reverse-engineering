using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Xunit;
using static Sf2.Remake.Domain.Battles.EnemyTargeting;

namespace Sf2.Remake.Engine.Tests;

public sealed class EnemyTargetingSaveTests
{
    [Theory]
    [InlineData(Normal, Normal, 9)]
    [InlineData(Normal, Focused, 12)]
    [InlineData(Focused, Normal, 12)]
    [InlineData(Focused, Focused, 12)]
    public void BothChoicesSurviveAColdReadWithoutReplayingEntry(EnemyTargeting active, EnemyTargeting next, int version)
    {
        var (definition, current) = BattleSaveFixture.Create();
        var battle = EnemyTargetingTests.Routed(current.Battle, active);
        var story = current.Story.Copy(null, fieldPlayer: current.Story.FieldPlayer! with { NextEnemyTargeting = next });
        var live = BattleSaveFixture.At(battle, story);
        var data = BattleSaveFixture.Capture(definition, live);
        var bytes = OpeningSaveJson.WriteRecord(new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, data));
        var saved = OpeningSaveJson.ReadRecord(bytes, 1);
        Assert.Equal(version, saved.FormatVersion);
        var session = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(
            BattleSaveFixture.Create().Definition, saved, RuleCompositions.Sf2())).Session;
        Assert.NotEqual(live.SessionId, session.Current.SessionId);
        Assert.Equal(active, session.QueryEnemyTargeting().ThisBattle);
        Assert.Equal(next, session.QueryEnemyTargeting().NextBattle);
        Assert.Equal(live.Selection!.Actor, session.Current.Selection!.Actor);
        BattleSaveFixture.EqualBattle(battle, session.Current.Battle);
        Assert.Equal(bytes, OpeningSaveJson.WriteRecord(new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch,
            session.CaptureBattleSave(session.Current.SessionId, session.Current.Revision).Data!)));
        EngineTestContent.Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [Fact]
    public void FocusedHiddenSpawnAndWeaponDropKeepAdjustedAttackAndCustody()
    {
        var (_, current) = BattleSaveFixture.Create();
        var b = current.Battle;
        var d = b.Definition;
        ActorRef id = new("hidden"), hero = new("ally-0");
        var original = b.GetActor(id);
        var armed = original.Deployment with { Definition = new(id, BattleClassRule.Ordinary, 1, 10, 0, 11, 2, 3, false, 2, [],
            original.Definition.Physical, sourceLoadout: new([161, 127, 127, 127], [63, 63, 63, 63]),
            equipment: new(11, [new(33, "Spear", 0, 5, 1, 2)], false, [])) };
        var definition = new BattleDefinition(d.Encounter, d.Map, d.Width, d.Height, d.Terrain,
            d.Deployments.Select(row => row.Actor == id ? armed : row), [], d.Rewards, d.Initialization, d.Outcome,
            itemDrops: new(1, new Dictionary<ActorRef, byte> { [id] = 129 }, [new(1, 129, 33, 4)], [new(33, "Spear", true)]));
        var dormant = new BattleActorState(armed, 0, 0, null, null, null, null, activationWord: 0x201, initialized: false);
        var before = new EngineBattleState(definition, b.Actors.Select(a => a.Actor == id ? dormant : a),
            b.MainSeed, b.ThinkingSeed, b.Round, b.Queue, b.Cursor, b.Gold, b.StartPolicy! with { EnemyTargeting = Focused },
            b.Regions, itemCustody: b.ItemCustody, deathCredit: b.DeathCredit);
        var spawned = BattleSpawnRules.Reset(before, 129, dormant);
        Assert.Equal(18, spawned.Attack);
        var live = before.With(actors: before.Actors.Select(a => a.Actor == id ? spawned : a));
        var drop = EnemyItemDropRules.Prepare(live, hero, id, true);
        var rebuilt = BattleContinuationRestore.Build(definition, BattleContinuationValues.Capture(drop.Battle));
        Assert.Equal(Focused, rebuilt.StartPolicy!.EnemyTargeting);
        Assert.Equal(13, rebuilt.GetActor(id).Attack);
        Assert.Equal(33, rebuilt.GetActor(hero).SourceLoadout!.Items[0]);
        Assert.Equal(new byte[] { 2, 4 }, rebuilt.ItemCustody!.OnceFlags);
    }

    [Theory]
    [InlineData(1, 10)]
    [InlineData(8, 11)]
    [InlineData(9, 12)]
    public void ChoicePresenceAndVersionMustAgreeEvenWhenTheEnvelopeIsValid(int ordinary, int extended)
    {
        var record = CompositionSaveTests.Capture(extended, null);
        var envelope = JsonNode.Parse(OpeningSaveJson.WriteRecord(record))!;
        var original = JsonNode.Parse(Convert.FromBase64String(envelope["payload"]!.GetValue<string>()))!;
        JsonObject Owner(JsonNode root) => (ordinary switch
        {
            1 => root["data"],
            8 => root["data"]!["party"],
            _ => root["data"]!["battle"]!["options"],
        })!.AsObject();
        JsonObject Player(JsonNode root) => root["data"]!["story"]!["player"]!.AsObject();
        void Reject(Action<JsonNode> edit, string expected = "save-version")
        {
            var root = original.DeepClone();
            edit(root);
            var payload = JsonSerializer.SerializeToUtf8Bytes(root);
            envelope["payload"] = Convert.ToBase64String(payload);
            envelope["sha256"] = Convert.ToHexString(SHA256.HashData(payload));
            var error = Assert.Throws<SaveFormatException>(() =>
                OpeningSaveJson.ReadRecord(JsonSerializer.SerializeToUtf8Bytes(envelope), 1));
            Assert.Equal(expected, error.Code);
        }
        Reject(root => root["formatVersion"] = ordinary);
        Reject(root => Owner(root).Remove("enemyTargeting"));
        Reject(root => Owner(root)["enemyTargeting"] = 2);
        Reject(root => Owner(root)["enemyTargeting"] = "1");
        Reject(root =>
        {
            root["formatVersion"] = ordinary;
            Owner(root)["enemyTargeting"] = 0;
            if (ordinary == 9) Player(root).Remove("nextEnemyTargeting");
        });
        if (ordinary == 9)
        {
            Reject(root => Player(root).Remove("nextEnemyTargeting"));
            Reject(root => Player(root)["nextEnemyTargeting"] = -1);
            Reject(root => Player(root)["nextEnemyTargeting"] = 0);
            Reject(root => root["kind"] = "other", "save-kind");
            Reject(root => root["data"]!.AsObject().Remove("hasClassTerms"), "save-battle-stat-counters");
            Reject(root => root["data"]!["layoutWords"] = new JsonArray(0), "save-battle-layout");
            Reject(root => root["data"]!["battle"]!["custody"]!.AsObject().Remove("depot"), "save-battle-custody");
        }
        else Reject(root => Owner(root)["enemyTargeting"] = 0);
    }

    [Theory]
    [InlineData(6)] [InlineData(8)] [InlineData(11)]
    public void LegacyDifficultyAndControlBitsCannotEnterAFieldJourney(int version)
    {
        var record = Assert.IsType<FieldSnapshotRecord>(CompositionSaveTests.Capture(version == 6 ? 8 : version, null));
        var visit = record.Data.Snapshot;
        var party = visit.Party;
        foreach (var bad in new[] { party with { Difficulty = 1 }, party with { AllyAutoBattle = true },
            party with { OpponentControl = true } })
        {
            var candidate = record with { Data = new(visit with { Party = bad }) };
            var bytes = version == 6 ? CaravanDepotPersistenceTests.Rewrite(candidate, 6, "[]") :
                OpeningSaveJson.WriteRecord(candidate);
            var restored = SaveRecordRestore.Restore(OpeningFixture.Create().Definition,
                OpeningSaveJson.ReadRecord(bytes, 1), RuleCompositions.Sf2());
            Assert.Equal("field-snapshot-party-control", Assert.IsType<SessionStartFailed>(restored).Failure.Code);
        }
    }

    [Fact]
    public void TypedRestoresRejectUnsupportedChoices()
    {
        var (definition, current) = BattleSaveFixture.Create();
        var data = BattleSaveFixture.Capture(definition, current);
        var rules = RuleCompositions.Sf2();
        const EnemyTargeting invalid = (EnemyTargeting)2;
        Assert.IsType<SessionStartFailed>(GameSession.RestoreBattle(definition, data with
            { Battle = data.Battle with { Options = data.Battle.Options with { EnemyTargeting = invalid } } }, rules));
        Assert.IsType<SessionStartFailed>(GameSession.RestoreBattle(definition, data with
            { Story = data.Story with { Player = data.Story.Player with { NextEnemyTargeting = invalid } } }, rules));
        var (opening, initial) = NewGameSetupTests.InitialFixture();
        Assert.IsType<SessionStartFailed>(GameSession.RestoreNewGame(opening, initial with { EnemyTargeting = invalid }, rules));
        var field = Assert.IsType<FieldSnapshotRecord>(CompositionSaveTests.Capture(8, null)).Data.Snapshot;
        Assert.IsType<SessionStartFailed>(GameSession.RestoreField(OpeningFixture.Create().Definition,
            new(field with { Party = field.Party with { EnemyTargeting = invalid } }), rules));
    }
}
