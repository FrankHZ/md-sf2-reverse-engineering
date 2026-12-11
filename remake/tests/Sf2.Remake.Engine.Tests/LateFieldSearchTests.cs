using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class LateFieldSearchTests
{
    private const string Bundle = "SF2_PRIVATE_LATE_FIELD_SEARCH";
    private static readonly Lazy<ExplorationReadAccepted> Candidate = new(() =>
    {
        var root = PrivateInputFactAttribute.RequireInput(Bundle);
        string Input(string key) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{key}.json");
        var read = new OpeningNewGameReader(Path.Combine(root, "world.json"), Input("BATTLE01_DATA"),
            Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"),
            Input("ENEMY_GOLD"), 123, 456, Path.Combine(root, "main-scenes.json")).Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        return (ExplorationReadAccepted)read;
    });
    private static readonly int[] AfterRoft = [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80, 399,
        440, 442, 443, 484, 485, 532, 533, 534, 535, 830, 833, 836, 999];

    [PrivateInputFact(Bundle)]
    public void FirstPrismVictoryReturnsToSearchAndBothSidesOfTheNorthEntrance()
    {
        var session = StartAt(Candidate.Value, 77, new(57, 32), [.. AfterRoft, 436], facing: 2, egress: 38);
        SearchEmpty(session);
        Step(session, West, 77, new(56, 32));
        Step(session, East, 77, new(57, 32));
        Accept(session, new Move(South));
        Complete(session, until: s => s.Story.Wait is FieldTextWait);
        AssertLocked(session);
        Complete(session, until: s => s.CanDebugWinBattle);
        Assert.Equal("battle-36", session.Current.Battle.Definition.Encounter);
        AssertLocked(session);
        Accept(session, new DebugWinBattle());
        Complete(session);
        Assert.Contains(536, session.Current.Story.Flags);
        At(session, 53, new(19, 5));
        SearchEmpty(session);

        for (int y = 4; y >= 1; y--) Step(session, North, 53, new(19, y));
        Step(session, North, 77, new(57, 32));
        SearchEmpty(session);
        Step(session, South, 53, new(19, 1));
        SearchEmpty(session);
        Step(session, South, 53, new(19, 2));
        var restored = RestoreField(session);
        At(restored, 53, new(19, 2));
        SearchEmpty(restored);
        Step(restored, South, 53, new(19, 3));
    }

    [PrivateInputFact(Bundle)]
    public void ExistingOverworldSearchStillReturnsEmptyFeedbackAtOrdinaryInput()
    {
        var session = StartAt(Candidate.Value, 66, new(19, 24), [.. AfterRoft, 486, 536], facing: 3, egress: 38);
        SearchEmpty(session);
        Step(session, South, 66, new(19, 25));
    }

    private static void At(GameSession session, int map, MapPosition position)
    {
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Equal(new MapId($"map-{map}"), session.Current.Exploration!.Map);
        Assert.Equal(position, session.Current.Exploration.PlayerEntity.Position);
    }

    private static void Step(GameSession session, ExplorationDirection direction, int map, MapPosition position)
    {
        Accept(session, new Move(direction));
        Complete(session);
        At(session, map, position);
    }

    private static GameSession RestoreField(GameSession session)
    {
        var capture = session.CaptureFieldSnapshot(session.Current.SessionId, session.Current.Revision);
        Assert.Null(capture.Error);
        var record = new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, capture.Data!);
        var read = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(record), 1);
        var restored = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(session.Definition, read, session.Rules)).Session;
        Complete(restored);
        return restored;
    }

    private static void AssertLocked(GameSession session)
    {
        Assert.False(session.CanSearch);
        Assert.NotNull(Send(session, new Search()).Failure);
    }

    private static FieldSearchResult Search(GameSession session)
    {
        Assert.True(session.CanSearch);
        Accept(session, new Search(FromMenu: true));
        Assert.False(session.Current.CanWaitAtInput);
        return Assert.IsType<FieldSearchWait>(session.Current.Story.Wait).Result;
    }

    private static void CloseSearch(GameSession session)
    {
        Accept(session, new Acknowledge(Assert.IsType<FieldSearchWait>(session.Current.Story.Wait).Token));
        Assert.True(session.Current.CanWaitAtInput);
    }

    private static void SearchEmpty(GameSession session)
    {
        var before = session.Current.Exploration!;
        var flags = session.Current.Story.Flags;
        for (int attempt = 0; attempt < 2; attempt++)
        {
            var result = Search(session);
            Assert.Equal(FieldSearchKind.Empty, result.Kind);
            Assert.Equal(new[] { 423, 412 }, result.Texts);
            Assert.Null(result.Receipt);
            CloseSearch(session);
            Assert.Equal(flags, session.Current.Story.Flags);
            var after = session.Current.Exploration!;
            Assert.Equal(before.Party.Gold, after.Party.Gold);
            Assert.Equal(before.Party.Actors, after.Party.Actors);
            Assert.Equal(before.Party.ActiveAllies, after.Party.ActiveAllies);
            Assert.Equal(before.Party.ItemCustody, after.Party.ItemCustody);
            Assert.Equal(before.PlayerEntity.Position, after.PlayerEntity.Position);
        }
    }
}
