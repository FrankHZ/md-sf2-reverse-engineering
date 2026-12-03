using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle35EntryTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE35_WORLD";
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

    private static GameSession At(int mapId, int x, params int[] extraFlags)
    {
        var admitted = Candidate.Value;
        var map = admitted.Definition.Exploration!.Maps[new($"map-{mapId}")];
        var palette = map.BasePalette!;
        // Living Bowie/Peter active, Zynk follows without membership, Dojo refuge, post-crash terrain.
        int[] flags = [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80, 436, 440, 442, 443, 484,
            532, 533, 534, 830, 833, 836, 999, .. extraFlags];
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(x, 17), 2, 32, flags,
            admitted.Start.Party, display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-45"));
        var launch = GameSession.Start(admitted.Definition, start);
        Assert.True(launch is SessionStarted, (launch as SessionStartFailed)?.Failure.ToString());
        var started = (SessionStarted)launch;
        Assert.Null(started.Result.Failure);
        Complete(started.Session);
        return started.Session;
    }

    private static void Walk(GameSession session, ExplorationDirection direction)
    {
        Accept(session, new Move(direction));
        Complete(session);
    }

    [PrivateInputFact(Bundle)]
    public void NazcaScrollRetainsTheVisitAndReturnsEastWithWalkingControl()
    {
        var session = At(75, 1, 256);
        var initial = session.Current.Exploration!;
        var cast = initial.AllEntities.Select(e => (e.Entity, e.Slot, e.Sprite, e.Follower?.LeaderSlot));
        var flags = session.Current.Story.Flags;
        void Check(int map, int x, byte facing)
        {
            var field = session.Current.Exploration!;
            Assert.True(session.Current.CanWaitAtInput);
            Assert.Equal(new MapId($"map-{map}"), field.Map);
            Assert.Equal(new MapPosition(x, 17), field.PlayerEntity.Position);
            Assert.Equal(facing, field.PlayerEntity.Motion.Facing);
            Assert.Equal(cast, field.AllEntities.Select(e => (e.Entity, e.Slot, e.Sprite, e.Follower?.LeaderSlot)));
            Assert.Equal(initial.Party.Actors, field.Party.Actors);
            Assert.Equal(flags, session.Current.Story.Flags);
            Assert.Null(session.Current.Story.EnteringBattle);
        }

        Assert.Contains(256, flags);
        Walk(session, ExplorationDirection.West);
        Check(76, 62, 2);
        Walk(session, ExplorationDirection.East);
        Check(75, 1, 0);
        Walk(session, ExplorationDirection.East);
        Assert.Equal(new MapPosition(2, 17), session.Current.Exploration!.PlayerEntity.Position);
    }

    private static void ConfirmFirstTurn(GameSession session)
    {
        Assert.Equal(SessionStopReason.PlayerInput, session.Current.StopReason);
        Assert.True(session.Current.HasBattleControl);
        Assert.Equal("battle-35", session.Current.Battle.Definition.Encounter);
        Assert.Equal(BattleSelectionStage.Movement, session.Current.Selection!.Stage);
        Assert.Contains(435, session.Current.Story.Flags);
        Assert.Contains(485, session.Current.Story.Flags);
        Assert.DoesNotContain(535, session.Current.Story.Flags);
        Assert.Contains(76, session.Current.Story.Flags);
        Assert.DoesNotContain(26, session.Current.Story.Flags);
        Assert.DoesNotContain(58, session.Current.Story.Flags);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle)]
    public void WestScrollAndZonePlayGeshpsOpeningThroughOrdinaryBattleInput()
    {
        var session = At(75, 1);
        Walk(session, ExplorationDirection.West);
        Assert.Equal(new MapId("map-76"), session.Current.Exploration!.Map);
        Assert.DoesNotContain(435, session.Current.Story.Flags);
        Assert.DoesNotContain(485, session.Current.Story.Flags);
        Assert.NotNull(session.Current.Exploration.Entities[new("entity-26")].Follower);
        var read = DisplayCatalogReader.Read(File.ReadAllBytes(Path.Combine(
            PrivateInputFactAttribute.RequireInput(Bundle), "world.zh-CN.json")), session.Definition);
        Assert.Null(read.Error);
        Accept(session, new Move(ExplorationDirection.West));
        int[] speakers = [128, 31, 128, 7, 7, 31, 31, 128, 128, 7, 31, 31];
        for (int i = 0; i < speakers.Length; i++)
        {
            int id = 2934 + i;
            NazcaPostCrashContentTests.ReadLine(session, read.Catalog!, id, new($"entity-{speakers[i]}"));
            var field = session.Current.Exploration!;
            Assert.Contains(435, session.Current.Story.Flags);
            Assert.DoesNotContain(485, session.Current.Story.Flags);
            if (id == 2934)
            {
                Assert.Equal(48, (int)session.Current.Story.TextSettings!.ViewSpeed);
                Assert.Equal(new MapPosition(43, 9), field.PlayerEntity.Position);
                Assert.Equal((62, new MapPosition(44, 9)),
                    (field.Entities[new("entity-30")].Sprite, field.Entities[new("entity-30")].Position));
                Assert.Equal(new MapPosition(44, 8), field.Entities[new("entity-31")].Position);
                Assert.Equal(new MapPosition(63, 62), field.Entities[new("entity-26")].Position);
                Assert.Equal(45, Assert.IsType<OpenPortraitWindow>(session.Current.Story.PortraitWindow).Portrait);
            }
            if (id == 2942)
                Assert.Equal(new MapPosition(28, 24), field.Entities[new("entity-128")].Position);
            if (id == 2945)
            {
                Assert.Equal(new MapPosition(43, 11), field.Entities[new("entity-7")].Position);
                Assert.Equal(new MapPosition(43, 8), field.Entities[new("entity-31")].Position);
            }
        }
        Complete(session, until: s => s.HasBattleControl && s.StopReason == SessionStopReason.PlayerInput);
        ConfirmFirstTurn(session);
    }

    [PrivateInputFact(Bundle)]
    public void LaterFollowerAOwnsScenePlacementWhileTheCaravanKeepsItsPhysicalSlot()
    {
        var session = At(76, 62, 77);
        Accept(session, new Move(ExplorationDirection.West));
        Complete(session, until: s => s.Story.Wait is FieldTextWait { Text: 2934 });
        var field = session.Current.Exploration!;
        var alias = new EntityRef("entity-30");
        var caravan = Assert.Single(field.AllEntities, e => e.Entity == alias && e.Sprite == 62);
        var oldMan = field.Entities[alias];
        Assert.True(caravan.Slot < oldMan.Slot);
        Assert.Equal(198, oldMan.Sprite);
        Assert.Equal(new MapPosition(44, 9), oldMan.Position);
        Assert.Equal(new MapPosition(43, 9), field.PlayerEntity.Position);
    }

    [PrivateInputFact(Bundle)]
    public void SeenIntroAdmitsBattleWhileCompletedZoneLeavesOrdinaryFieldInput()
    {
        var seen = At(76, 62, 485);
        Accept(seen, new Move(ExplorationDirection.West));
        var texts = new List<(int Id, int? Speaker)>();
        Complete(seen, texts, s => s.HasBattleControl && s.StopReason == SessionStopReason.PlayerInput);
        Assert.Empty(texts);
        ConfirmFirstTurn(seen);

        var completed = At(76, 62, 485, 535);
        Walk(completed, ExplorationDirection.West);
        Assert.Equal(new MapPosition(61, 17), completed.Current.Exploration!.PlayerEntity.Position);
        Assert.False(completed.Current.Story.BattleRequest);
        Assert.DoesNotContain(435, completed.Current.Story.Flags);
        Assert.Null(completed.Current.Story.EnteringBattle);
        Walk(completed, ExplorationDirection.East);
        Assert.Equal(new MapPosition(62, 17), completed.Current.Exploration!.PlayerEntity.Position);
    }
}
