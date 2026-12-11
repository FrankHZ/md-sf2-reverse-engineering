using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Battles;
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

    [PrivateInputFact(Bundle)]
    public void NewOrdinarySetupsSearchTwiceAndResumeWalking()
    {
        var cases = new (int Map, MapPosition Start, byte Facing, ExplorationDirection Move, MapPosition Next, int[] Flags)[]
        {
            (47, new(5, 6), 0, East, new(6, 6), [.. AfterRoft, 478]),
            (54, new(16, 41), 2, West, new(15, 41), [.. AfterRoft.Where(flag => flag != 440), 490]),
            (55, new(7, 8), 0, East, new(8, 8), [.. AfterRoft.Where(flag => flag != 999), 534]),
            (75, new(46, 19), 0, East, new(47, 19), [.. AfterRoft, 434]),
            (76, new(8, 48), 0, East, new(9, 48), [.. AfterRoft, 436]),
            (78, new(22, 16), 0, East, new(23, 16), [.. AfterRoft, 530]),
        };
        foreach (var (map, start, facing, move, next, flags) in cases)
        {
            var session = StartAt(Candidate.Value, map, start, flags, facing, egress: 38);
            At(session, map, start);
            Assert.True(session.CanSearch, $"Search unavailable on map {map}");
            SearchEmpty(session);
            Step(session, move, map, next);
        }
    }

    [PrivateInputFact(Bundle)]
    public void GalamRepeatReturnEnablesSearchAfterBattleControlEnds()
    {
        var session = Battle42OutcomeTests.AtStairs(Candidate.Value, 442, 542);
        Accept(session, new Move(North));
        Complete(session, until: state => state.CanDebugWinBattle);
        Assert.Equal("battle-42", session.Current.Battle.Definition.Encounter);
        AssertLocked(session);
        Accept(session, new DebugWinBattle());
        Complete(session);
        var position = session.Current.Exploration!.PlayerEntity.Position;
        At(session, 59, position);
        Assert.DoesNotContain(443, session.Current.Story.Flags);
        Assert.DoesNotContain(543, session.Current.Story.Flags);
        SearchEmpty(session);
        Step(session, North, 59, new(position.X, position.Y - 1));
    }

    [PrivateInputFact(Bundle)]
    public void CabinChestUsesTheSameRewardOnBothVisitsAndSurvivesFieldRestore()
    {
        var home = new MapId("map-37");
        MapPosition chest = new(25, 8);
        foreach (bool returned in new[] { false, true })
        {
            int[] flags = returned ? [.. AfterRoft, 256, 836] : [.. AfterRoft.Where(flag => flag != 999), 836];
            var session = StartAt(Candidate.Value, 37, new(29, 8), flags, facing: 2, egress: 45);
            Assert.Equal(returned ? "ms-map37-flag999" : "ms-map37", session.Current.Exploration!.Definition.Body.Setup!.Value);

            var stand = WalkToCabinChest(session);

            var field = session.Current.Exploration!;
            var search = Assert.IsType<FieldSearchDefinition>(field.Definition.Search);
            Assert.Equal(search.ClosedChest, field.Layout[chest.X, chest.Y]);
            Assert.DoesNotContain(185, session.Current.Story.Flags);
            Assert.Equal(0, CannonCount(session));
            var reward = Search(session);
            Assert.Equal(FieldSearchKind.Item, reward.Kind);
            Assert.Equal(new FieldItemReceipt(home, chest, 185, true), reward.Receipt);
            Assert.Equal((ushort)51, reward.ItemWord);
            Assert.Contains((ushort)51, session.Current.Exploration!.Party.Actors
                .Single(actor => actor.Actor == reward.Recipient).SourceLoadout!.Items);
            AssertOpened(session);
            CloseSearch(session);
            SearchOpenedChest(session);

            var restored = RestoreField(session);
            At(restored, 37, stand);
            AssertOpened(restored);
            SearchOpenedChest(restored);

            void SearchOpenedChest(GameSession current)
            {
                var repeat = Search(current);
                Assert.Equal(FieldSearchKind.Empty, repeat.Kind);
                Assert.Equal(new[] { 403, 408 }, repeat.Texts);
                Assert.Equal(reward.Receipt, repeat.Receipt);
                Assert.Null(repeat.ItemWord);
                AssertOpened(current);
                CloseSearch(current);
            }

            void AssertOpened(GameSession current)
            {
                Assert.Contains(185, current.Current.Story.Flags);
                Assert.Equal(search.OpenChest, current.Current.Exploration!.Layout[chest.X, chest.Y]);
                Assert.Equal(1, CannonCount(current));
            }
        }

        static int CannonCount(GameSession session) => session.Current.Exploration!.Party.Actors
            .SelectMany(actor => actor.SourceLoadout!.Items).Count(word => (word & 127) == 51);
    }

    [PrivateInputFact(Bundle)]
    public void FullPacksLeaveTheCabinChestClosedAndUnclaimed()
    {
        var admitted = Candidate.Value;
        var start = admitted.Start;
        var party = start.Party.WithResources(start.Party.Actors.Select(actor => actor with
            { SourceLoadout = new([0, 0, 0, 0], actor.SourceLoadout!.Spells) }).ToArray(), start.Party.Gold);
        var full = admitted with
        {
            Start = new(start.Map, start.Player, start.Position, start.Facing, start.Speed, start.Flags, party)
        };
        var session = StartAt(full, 37, new(29, 8), [.. AfterRoft.Where(flag => flag != 999), 836], facing: 2, egress: 45);
        WalkToCabinChest(session);
        var before = session.Current.Exploration!;
        Assert.Equal(FieldSearchKind.Full, Search(session).Kind);
        Assert.DoesNotContain(185, session.Current.Story.Flags);
        Assert.Same(before.Layout, session.Current.Exploration!.Layout);
        Assert.Same(before.Party, session.Current.Exploration!.Party);
        CloseSearch(session);
    }

    private static MapPosition WalkToCabinChest(GameSession session)
    {
        // Walk from the cabin landing to the south side of the chest.
        foreach (var (direction, position) in new (ExplorationDirection, MapPosition)[]
        {
            (West, new(28, 9)), (West, new(27, 10)), (West, new(26, 10)),
            (North, new(26, 9)), (West, new(25, 9)),
        })
            Step(session, direction, 37, position);
        Accept(session, new Move(North));
        Complete(session);
        var stand = new MapPosition(25, 9);
        At(session, 37, stand);
        return stand;
    }

    [PrivateInputFact(Bundle)]
    public void OpenedSearchDoesNotAdmitTheEndingInputVariant()
    {
        var map = Candidate.Value.Definition.Exploration!.Maps[new("map-59")];
        var ending = map.SelectSetup([543]);
        Assert.NotNull(ending.InputProgram);
        Assert.Null(ending.Search);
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
