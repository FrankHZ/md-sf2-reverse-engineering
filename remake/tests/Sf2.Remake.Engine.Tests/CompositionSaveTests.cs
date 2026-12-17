using System.Security.Cryptography;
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

namespace Sf2.Remake.Engine.Tests;

public sealed class CompositionSaveTests
{
    private static readonly SavedMod Pause = new("pause", 1, new string('A', 64));
    private static readonly SaveComposition Original = new("test-v1", []);
    private static readonly SaveComposition Enabled = new("test-v1", [Pause]);
    private static readonly SessionRules Rules = RuleCompositions.Sf2();

    [Theory]
    [InlineData(1)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(14)]
    [InlineData(15)]
    [InlineData(16)]
    [InlineData(17)]
    public void OnlyTheAdmittedCompositionCanResumeAndTakeInput(int format)
    {
        SaveComposition?[] choices = [null, Original, Enabled];
        foreach (var choice in choices)
        {
            var record = Capture(format, choice);
            byte[] bytes = OpeningSaveJson.WriteRecord(record);
            var saved = OpeningSaveJson.ReadRecord(bytes, 1);
            Assert.Equal(format, saved.FormatVersion);
            Assert.Equal(bytes, OpeningSaveJson.WriteRecord(saved));
            foreach (var installed in choices)
            {
                var outcome = SaveRecordRestore.Restore(Definition(format, installed), saved, Rules);
                if (choice != installed)
                {
                    Assert.Equal("save-composition-mismatch", Assert.IsType<SessionStartFailed>(outcome).Failure.Code);
                    continue;
                }
                var session = Assert.IsType<SessionStarted>(outcome).Session;
                var expected = Choice(format);
                Assert.Equal(expected, session.QueryEnemyTargeting().NextBattle);
                switch (format)
                {
                    case 1 or 10 or 13:
                        Assert.Equal("field-snapshot-busy", session.QueryFieldSnapshot().Error);
                        var wait = Assert.IsType<TickWait>(session.Current.Story.Wait);
                        EngineTestContent.Accept(session, new AdvanceSimulation(wait.Token));
                        Assert.Equal(wait.Remaining - 1, Assert.IsType<TickWait>(session.Current.Story.Wait).Remaining);
                        break;
                    case 8 or 11 or 14 or 16:
                        EngineTestContent.Accept(session, new Move(ExplorationDirection.South));
                        Assert.False(session.Current.CanWaitAtInput);
                        break;
                    default:
                        EngineTestContent.Accept(session, new Confirm());
                        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
                        break;
                }
            }
        }
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(8, 6)]
    [InlineData(9, 2)]
    public void LegacyDepotAdmissionKeepsBootstrapAndCompositionGuards(int format, int legacy)
    {
        var original = Capture(format, Enabled);
        SaveRecord Read(string? rows) => OpeningSaveJson.ReadRecord(
            CaravanDepotPersistenceTests.Rewrite(original, legacy, rows), 1);
        Assert.Equal("save-null-value", Assert.Throws<SaveFormatException>(() => Read("null")).Code);
        if (format == 1)
        {
            Assert.Equal("save-version", Assert.Throws<SaveFormatException>(() => Read(null)).Code);
            Assert.Equal("save-initial-boundary", Assert.IsType<SessionStartFailed>(
                SaveRecordRestore.Restore(Definition(format, Enabled), Read("[0]"), Rules)).Failure.Code);
        }
        var saved = Read(format == 1 ? "[]" : "[0,19,0]");
        Assert.Equal("save-composition-mismatch", Assert.IsType<SessionStartFailed>(
            SaveRecordRestore.Restore(Definition(format, Original), saved, Rules)).Failure.Code);
    }

    [Fact]
    public void ChangedBytesReleaseBaseOrOrderBlockEvenBeforeInvalidLandingIsRebuilt()
    {
        var second = new SavedMod("second", 2, new string('B', 64));
        SavedMod[] selected = [Pause, second];
        var composition = new SaveComposition("test-v1", selected);
        selected[0] = second;
        var record = Assert.IsType<OpeningSaveRecord>(Capture(1, composition));
        var saved = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(record with
            { Data = record.Data with { Map = "absent" } }), 1);
        foreach (var installed in new SaveComposition[] {
            new("test-v1", [Pause with { Sha256 = second.Sha256 }, second]),
            new("test-v1", [Pause with { Version = 2 }, second]),
            new("other", [Pause, second]), new("test-v1", [second, Pause]), Enabled, composition })
        {
            var failure = Assert.IsType<SessionStartFailed>(SaveRecordRestore.Restore(Definition(1, installed), saved, Rules));
            Assert.Equal(installed == composition ? "save-initial-boundary" : "save-composition-mismatch", failure.Failure.Code);
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(8)]
    [InlineData(9)]
    public void ChecksummedButIncompleteOrMixedIdentitiesCannotBeMounted(int format)
    {
        var envelope = JsonNode.Parse(OpeningSaveJson.WriteRecord(Capture(format, Enabled)))!;
        var payload = JsonNode.Parse(Convert.FromBase64String(envelope["payload"]!.GetValue<string>()))!;
        void Reject(Action<JsonObject> change)
        {
            var copy = payload.DeepClone();
            change(copy["data"]!["compatibility"]!.AsObject());
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(copy);
            envelope["payload"] = Convert.ToBase64String(bytes);
            envelope["sha256"] = Convert.ToHexString(SHA256.HashData(bytes));
            var error = Assert.Throws<SaveFormatException>(() =>
                OpeningSaveJson.ReadRecord(JsonSerializer.SerializeToUtf8Bytes(envelope), 1));
            Assert.Contains(error.Code, new[] { "save-composition", "save-null-value", "save-malformed", "save-shape" });
        }
        Reject(c => c.Remove("composition"));
        Reject(c => c["composition"] = null);
        Reject(c => c["profile"] = "sf2-opening");
        Reject(c => { c["profile"] = "sf2-opening"; c["composition"] = null; });
        Reject(c => c["composition"]!.AsObject().Remove("base"));
        Reject(c => c["composition"]!.AsObject().Remove("mods"));
        Reject(c => c["composition"]!["mods"] = null);
        Reject(c => c["composition"]!["base"] = "../other");
        Reject(c => c["composition"]!["mods"]![0] = null);
        Reject(c => c["composition"]!["mods"]![0]!["path"] = "other");
        Reject(c => c["composition"]!["mods"]![0]!["version"] = 0);
        Reject(c => c["composition"]!["mods"]![0]!["sha256"] = new string('G', 64));
        Reject(c => c["composition"]!["mods"]![0]!.AsObject().Remove("sha256"));
        Reject(c => c["composition"]!["mods"]!.AsArray().Add(c["composition"]!["mods"]![0]!.DeepClone()));
    }

    private static ScenarioDefinition Definition(int format, SaveComposition? composition) =>
        Bind(format is 9 or 12 or 15 or 17 ? BattleSaveFixture.Create().Definition : OpeningFixture.Create().Definition, format, composition);

    private static ScenarioDefinition Bind(ScenarioDefinition basis, int format, SaveComposition? composition)
    {
        var world = basis.Exploration!;
        var source = world.Provenance!;
        var provenance = new ExplorationProvenance(source.Repository, source.Commit, source.RomSha256,
            source.Sources, source.ControlledBoundary) { Composition = composition };
        var map = world.Maps[new("map-3")];
        var field = format is 1 or 10 or 13
            ? new ExplorationDefinition([new(map.Map, map.Layout, map.Traversal, map.Entities, map.Events,
                onLoad: new("opening", 0), population: map.Population, basePalette: map.BasePalette, viewAreas: map.ViewAreas)],
                [new("opening", [new WaitProgramTicks(4), new EndProgram()])],
                provenance: provenance, partyFlags: world.PartyFlags, visuals: world.Visuals)
            : new ExplorationDefinition(world.Maps.Values, world.Programs.Values, provenance: provenance,
                partyFlags: world.PartyFlags, visuals: world.Visuals);
        return new(basis.Package, basis.Encounters.Values, exploration: field, encounterStarts: basis.EncounterStarts.Values)
            { SaveRecipeRevision = basis.SaveRecipeRevision };
    }

    private static EnemyTargeting Choice(int format) => format switch
    {
        16 or 17 => EnemyTargeting.Normal,
        >= 13 => EnemyTargeting.Super,
        >= 10 => EnemyTargeting.Focused,
        _ => EnemyTargeting.Normal,
    };

    internal static SaveRecord Capture(int format, SaveComposition? composition)
    {
        if (format == 16) return MithrilOrderSaveTests.Field(Definition(format, composition), Choice(format), 0);
        if (format is 9 or 12 or 15 or 17)
        {
            var (battle, current) = BattleSaveFixture.Create();
            if (format == 17)
                return MithrilOrderSaveTests.Battle(Bind(battle, format, composition), current, Choice(format), Choice(format), 1);
            if (format is 12 or 15)
                current = current.WithStory(current.Story.Copy(null, fieldPlayer:
                    current.Story.FieldPlayer! with { NextEnemyTargeting = Choice(format) }));
            return new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch,
                BattleSaveFixture.Capture(Bind(battle, format, composition), current));
        }
        var (basis, start) = OpeningFixture.Create();
        var definition = Bind(basis, format, composition);
        if (format is 8 or 11 or 14)
        {
            var field = OpeningFixture.At(start, start.Map, start.Position, start.Facing,
                party: start.Party.WithEnemyTargeting(Choice(format)));
            var session = Assert.IsType<SessionStarted>(GameSession.Start(definition, field, Rules)).Session;
            var capture = session.CaptureFieldSnapshot(session.Current.SessionId, session.Current.Revision);
            Assert.Null(capture.Error);
            return new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, capture.Data!);
        }

        var party = start.Party.WithResources(start.Party.Actors.Select(actor => actor with
        {
            Hp = actor.Progress!.MaxHp, Mp = actor.Progress.MaxMp, Exp = 0, Kills = 0, Defeats = 0, Status = 0,
        }), 0);
        party = new(party.Encounter, party.Actors, party.MainSeed, party.ThinkingSeed, 0, party.NewBattle, party.ActiveAllies,
            new([], new Dictionary<byte, byte>()));
        var input = new ExplorationStartInput(start.Map, start.Player, start.Position, start.Facing, start.Speed,
            start.Flags, party, display: start.Display, textSettings: start.TextSettings, stepCounter: 0, egressMap: start.Map);
        var prepared = GameSession.PrepareNewGame(new Source(new(definition, input)),
            new("Nova", format == 13 ? Choice(format) : EnemyTargeting.UsaNormal), Rules);
        Assert.Null(prepared.Failure);
        // Legacy opening records are restore inputs only.
        var data = format == 13 ? prepared.Save! : prepared.Save! with { EnemyTargeting = Choice(format) };
        return new OpeningSaveRecord(OpeningSaveRecord.VersionFor(data), 1, 1, DateTimeOffset.UnixEpoch, data);
    }

    private sealed class Source(ExplorationReadAccepted admitted) : IScenarioSource
    { public ScenarioReadResult Read() => admitted; }
}
