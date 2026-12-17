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
    [InlineData(Normal, UsaNormal, 15)]
    [InlineData(Focused, Hard, 15)]
    [InlineData(UsaNormal, Super, 15)]
    [InlineData(Hard, Ouch, 15)]
    [InlineData(Super, Hard, 15)]
    [InlineData(Ouch, UsaNormal, 15)]
    public void BothChoicesSurviveAColdReadWithoutReplayingEntry(EnemyTargeting active, EnemyTargeting next, int version)
    {
        var (definition, current) = BattleSaveFixture.Create();
        var battle = EnemyTargetingTests.Routed(current.Battle, active);
        if (active == Super)
            battle = battle.With(actors: battle.Actors.Select(a => a.ProcessingOrder == 128 ? a.With(attack: 8) : a));
        var story = current.Story.Copy(null, fieldPlayer: current.Story.FieldPlayer! with { NextEnemyTargeting = next });
        var live = BattleSaveFixture.At(battle, story);
        var data = BattleSaveFixture.Capture(definition, live);
        var bytes = OpeningSaveJson.WriteRecord(new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, data));
        var saved = OpeningSaveJson.ReadRecord(bytes, 1);
        Assert.Equal(version, saved.FormatVersion);
        if (version == 15)
        {
            var wrong = data.Battle.Actors.Select(actor => actor.Actor == "enemy"
                ? actor with { Attack = active == Super ? (byte)7 : (byte)8, Hp = 0 } : actor).ToArray();
            var changed = data with { Battle = data.Battle with { Actors = wrong } };
            Assert.Equal("save-battle-attack", Assert.IsType<SessionStartFailed>(
                GameSession.RestoreBattle(definition, changed, RuleCompositions.Sf2())).Failure.Code);
        }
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
    public void LegacyMixedJourneyAppliesHardWithoutChangingTheCurrentTurn()
    {
        var (definition, current) = BattleSaveFixture.Create();
        var battle = EnemyTargetingTests.Routed(current.Battle);
        var data = BattleSaveFixture.Capture(definition, BattleSaveFixture.At(battle, current.Story));
        var legacy = new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, data);
        Assert.Equal(12, legacy.FormatVersion);
        var session = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition,
            OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(legacy), 1), RuleCompositions.Sf2())).Session;
        var before = session.Current;
        var offer = session.QueryEnemyTargeting();
        Assert.Equal(Focused, offer.ThisBattle);
        Assert.Equal(Normal, offer.NextBattle);
        Assert.Same(before, session.Current);
        EngineTestContent.Accept(session, new SetEnemyTargeting(Hard));
        Assert.Same(before.Active, session.Current.Active);
        var saved = session.CaptureBattleSave(session.Current.SessionId, session.Current.Revision);
        var updated = new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, saved.Data!);
        Assert.Equal(15, updated.FormatVersion);
        Assert.Equal(Focused, updated.Data.Battle.Options.EnemyTargeting);
        Assert.Equal(Hard, updated.Data.Story.Player.NextEnemyTargeting);
    }

    [Theory]
    [InlineData(Focused, 18, 13)]
    [InlineData(Super, 21, 16)]
    public void HiddenSpawnAndWeaponDropKeepAdjustedAttackAndCustody(EnemyTargeting choice, byte equipped, byte bare)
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
        var before = new EngineBattleState(definition, b.Actors.Select(a => a.Actor == id ? dormant :
            choice == Super && a.ProcessingOrder == 128 ? a.With(attack: 8) : a),
            b.MainSeed, b.ThinkingSeed, b.Round, b.Queue, b.Cursor, b.Gold, b.StartPolicy! with { EnemyTargeting = choice },
            b.Regions, itemCustody: b.ItemCustody!.WithMithrilOrders(new([0, 43, 0, 69])), deathCredit: b.DeathCredit);
        var spawned = BattleSpawnRules.Reset(before, 129, dormant);
        Assert.Equal(equipped, spawned.Attack);
        var live = before.With(actors: before.Actors.Select(a => a.Actor == id ? spawned : a));
        var drop = EnemyItemDropRules.Prepare(live, hero, id, true);
        var rebuilt = BattleContinuationRestore.Build(definition, BattleContinuationValues.Capture(drop.Battle));
        Assert.Equal(choice, rebuilt.StartPolicy!.EnemyTargeting);
        Assert.Equal(bare, rebuilt.GetActor(id).Attack);
        Assert.Equal(33, rebuilt.GetActor(hero).SourceLoadout!.Items[0]);
        Assert.Equal(new byte[] { 2, 4 }, rebuilt.ItemCustody!.OnceFlags);
        Assert.Equal(before.ItemCustody!.MithrilOrders, rebuilt.ItemCustody.MithrilOrders);
    }

    [Theory]
    [InlineData(1, 10)]
    [InlineData(8, 11)]
    [InlineData(9, 12)]
    [InlineData(1, 13)]
    [InlineData(8, 14)]
    [InlineData(9, 15)]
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
        Reject(root => Owner(root)["enemyTargeting"] = extended >= 13 ? 6 : 2);
        Reject(root => Owner(root)["enemyTargeting"] = null, "save-null-value");
        if (extended >= 13)
        {
            Reject(root => root["formatVersion"] = extended - 3);
            if (ordinary != 9) Reject(root => Owner(root)["enemyTargeting"] = 1);
            else Reject(root => Player(root)["nextEnemyTargeting"] = 1);
        }
        Reject(root => Owner(root)["enemyTargeting"] = "1");
        Reject(root =>
        {
            root["formatVersion"] = ordinary;
            Owner(root)["enemyTargeting"] = 0;
            if (ordinary == 9) Player(root).Remove("nextEnemyTargeting");
        });
        if (ordinary == 9)
        {
            if (extended == 12)
                Reject(root => root["data"]!["battle"]!["actors"]![0]!["superBase"] = false);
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
    [InlineData(6)] [InlineData(8)] [InlineData(11)] [InlineData(14)]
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
        var impossible = data with { Battle = data.Battle with { Options = data.Battle.Options with { EnemyTargeting = Hard } } };
        Assert.IsType<SessionStartFailed>(GameSession.RestoreBattle(definition, impossible, rules));
        Assert.Equal("save-version", Assert.Throws<SaveFormatException>(() => OpeningSaveJson.WriteRecord(
            new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, impossible))).Code);
        const EnemyTargeting invalid = (EnemyTargeting)6;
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
