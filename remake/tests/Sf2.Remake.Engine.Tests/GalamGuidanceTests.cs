using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class GalamGuidanceTests
{
    internal static readonly int[] AfterBaron = [0, 4, 7, 22, 24, 32, 39, 65, 67, 70, 80, 399, 440, 442, 443,
        484, 485, 486, 487, 505, 508, 530, 531, 532, 533, 534, 535, 536, 537, 611, 612, 660, 661, 662,
        663, 664, 700, 830, 833, 836, 999];
    private static readonly Lazy<ExplorationReadAccepted> Selected = new(ReadSelected);

    private static GameSession At(int map, int x, int y, params int[] history) =>
        StartAt(Selected.Value, map, new(x, y), [.. AfterBaron, .. history], facing: 1, egress: 38);

    internal static void Expect(GameSession s, string objective, string next, string destination = "galam-road")
    {
        var before = s.Current;
        var guidance = Assert.IsType<FieldGuidance>(s.QueryFieldGuidance());
        Assert.Equal(("guidance." + objective, "guidance." + destination, "guidance." + next),
            (guidance.ObjectiveKey, guidance.DestinationKey, guidance.RouteKey));
        Assert.Null(guidance.Companion);
        Assert.Equal(guidance, s.QueryFieldGuidance());
        Assert.Same(before, s.Current);
    }

    private static void Walk(GameSession s, ExplorationDirection direction, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            var before = s.Current.Exploration!;
            Accept(s, new Move(direction));
            Complete(s);
            var after = s.Current.Exploration!;
            Assert.NotEqual((before.Map, before.PlayerEntity.Position), (after.Map, after.PlayerEntity.Position));
        }
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void TheSouthernCrossingDisclosesGeshpOnlyAfterTheAudienceReturns()
    {
        var s = At(77, 31, 62, 76);
        Expect(s, "follow-southern-road", "galam-south-crossing");
        Walk(s, South);
        Expect(s, "follow-southern-road", "enter-galam-north");
        Walk(s, South);
        Walk(s, East);
        Walk(s, South, 3);
        Expect(s, "follow-southern-road", "south-galam-gate");
        Walk(s, South, 12);
        Walk(s, West, 3);
        Walk(s, South, 17);
        Walk(s, West, 16);
        Expect(s, "follow-southern-road", "south-galam-gate");
        Accept(s, new Move(South));
        Complete(s, until: st => st.Story.Wait is ScenePaletteWait { LogicalDone: true });
        Assert.Null(s.QueryFieldGuidance());
        var fade = Assert.IsType<ScenePaletteWait>(s.Current.Story.Wait);
        Accept(s, new CompletePresentation(fade.Token, PresentationCueKind.ScenePalette));
        Complete(s, until: st => st.Story.Wait is FieldTextWait { Text: 3681 });
        Assert.DoesNotContain(920, s.Current.Story.Flags);
        Assert.Null(s.QueryFieldGuidance());
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), s.Definition);
        Assert.Null(catalog.Error);
        NazcaPostCrashContentTests.ReadLine(s, catalog.Catalog!, 3681, new("entity-130"));
        Complete(s);
        Assert.Contains(920, s.Current.Story.Flags);
        Expect(s, "face-geshp", "south-drawbridge");
        Walk(s, South, 11);
        Accept(s, new Move(South));
        Complete(s, until: st => st.Story.Wait is FieldTextWait { Text: 879 });
        Assert.Null(s.QueryFieldGuidance());
        Complete(s);
        Assert.Contains(921, s.Current.Story.Flags);
        Assert.DoesNotContain(76, s.Current.Story.Flags);
        Assert.DoesNotContain(26, s.Current.Story.Flags);
        Expect(s, "face-geshp", "south-drawbridge");
        Walk(s, South, 7);
        Expect(s, "face-geshp", "drawbridge-road");
        Accept(s, new Move(South));
        Complete(s, until: st => st.CanDebugWinBattle);
        Assert.Equal("battle-38", s.Current.Battle.Definition.Encounter);
        Assert.Contains(488, s.Current.Story.Flags);
        Assert.Null(s.QueryFieldGuidance());
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void RepeatBridgeAndCastleVisitsKeepTheirOwnWayOut()
    {
        // A held audience can be revisited with neither a follower nor a recruit, or with a joined active Zynk.
        foreach (int[] history in new int[][] { [], [26, 58, 921] })
        {
            var s = At(16, 26, 30, [920, .. history]);
            Expect(s, "face-geshp", "south-galam-gate");
            Walk(s, South);
            Walk(s, South, 12);
            Assert.Equal(history.Contains(26), s.Current.Story.Flags.Contains(26));
            Assert.Equal(history.Contains(58), s.Current.Story.Flags.Contains(58));
            Assert.Equal(history.Contains(921), s.Current.Story.Flags.Contains(921));
            Expect(s, "face-geshp", "south-drawbridge");
        }

        var castle = At(16, 17, 15, 920, 488);
        Walk(castle, North);
        Expect(castle, "return-to-geshp", "castle-interior-exit");
        Walk(castle, South);
        Expect(castle, "return-to-geshp", "south-galam-gate");

        var cellar = At(17, 34, 3, 920);
        Expect(cellar, "face-geshp", "galam-cellar-stairs");
        Walk(cellar, East);
        Assert.Equal(new MapPosition(16, 9), cellar.Current.Exploration!.PlayerEntity.Position);
        Expect(cellar, "face-geshp", "leave-kitchen");

        var prison = At(17, 2, 25, 920);
        Expect(prison, "face-geshp", "galam-prison-ladder");
        Walk(prison, North);
        Assert.Equal(new MapPosition(32, 9), prison.Current.Exploration!.PlayerEntity.Position);
        Expect(prison, "face-geshp", "galam-cellar-stairs");

        var landing = At(16, 50, 3, 920);
        Expect(landing, "face-geshp", "galam-upper-return");
        Walk(landing, East);
        Expect(landing, "face-geshp", "castle-interior-exit");
        Walk(landing, West, 2);
        Walk(landing, South);
        Expect(landing, "face-geshp", "south-galam-gate");

        var stairs = At(18, 42, 55, 920, 538);
        Expect(stairs, "ancient-shrine-goal", "descend-to-drawbridge", "ancient-shrine");
        Walk(stairs, West);
        Expect(stairs, "ancient-shrine-goal", "south-drawbridge", "ancient-shrine");
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void PaidReturnsAndARecordedGalamVisitPreserveTheRetry()
    {
        var s = At(16, 27, 7, 488, 910);
        Expect(s, "return-to-geshp", "south-galam-gate");
        Accept(s, new Interact(new("entity-138")));
        Complete(s, until: st => st.Story.Wait is ChurchWait);
        Assert.Null(s.QueryFieldGuidance());
        Accept(s, new LeaveChurch(s.Current.Story.Wait!.Token, Save: true));
        Complete(s);
        for (int i = 0; i < 180 && !s.QueryFieldSnapshot(church: true).Allowed; i++)
        {
            foreach (var actor in s.Current.Exploration!.AllEntities.Where(e => e.WaitingForSprite && e.SpriteReady != e.SpriteRequest))
                Accept(s, new EntitySpriteReady(actor.Slot, actor.SpriteRequest));
            Accept(s, new AdvanceSimulation(Ticks: 1));
        }
        var record = s.RecordChurchSnapshot(s.Current.SessionId, s.Current.Revision, _ => true);
        Assert.Null(record.Error);
        Expect(s, "return-to-geshp", "south-galam-gate");
        Walk(s, South);
        s = ColdRestore(s);
        Expect(s, "return-to-geshp", "south-galam-gate");
        // Controlled battle approaches carry the published church anchor or the earlier Roft refuge.
        Assert.Equal(new MapId("map-16"), s.Current.Story.EgressMap);
        foreach (int refuge in new[] {16, 38})
        {
            var battle = StartAt(Selected.Value, 66, new(30, 8), s.Current.Story.Flags.ToArray(), egress: refuge);
            Expect(battle, "return-to-geshp", "drawbridge-road");
            Accept(battle, new Move(South));
            Complete(battle, until: st => st.CanDebugWinBattle);
            var bowie = new ActorRef("ally-0");
            for (int turn = 0; battle.Current.Selection!.Actor != bowie; turn++)
            {
                Assert.True(turn < 12);
                Stay(battle);
                Complete(battle, until: st => st.CanDebugWinBattle);
            }
            Accept(battle, new Confirm());
            Accept(battle, new SelectSpell(new("egress", 1)));
            Accept(battle, new SelectTarget(bowie));
            Accept(battle, new Confirm());
            var retreat = Assert.IsType<BattleRetreatState>(battle.Current.BattleRetreat);
            Assert.Equal(new SpellRetreatPayment(new("egress", 1), 8), retreat.Payment);
            Assert.Null(battle.QueryFieldGuidance());
            Complete(battle);
            Assert.Equal(new MapId($"map-{refuge}"), battle.Current.Exploration!.Map);
            Assert.Equal(battle.Current.Exploration.Definition.ChurchSavepoint!.Position, battle.Current.Exploration.PlayerEntity.Position);
            Expect(battle, "return-to-geshp", refuge == 16 ? "south-galam-gate" : "roft-west-departure");
        }
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void EarlierVisitsAndLaterProgressKeepSeparateObjectives()
    {
        var early = StartAt(Selected.Value, 16, new(26, 30), [0, 32, 505, 660, 661, 662, 663]);
        Expect(early, "return-granseal", "south-galam-gate", "granseal");
        var earlierBody = StartAt(Selected.Value, 16, new(26, 30),
            [.. AfterBaron.Where(f => f != 530), 920]);
        Assert.Equal("ms-map16-flag663", earlierBody.Current.Exploration!.Definition.Body.Setup!.Value);
        Assert.Null(earlierBody.QueryFieldGuidance());

        Expect(At(16, 26, 30, 920, 538, 439), "ancient-shrine-goal", "south-galam-gate", "ancient-shrine");
        Expect(At(16, 26, 30, 920, 538, 901), "follow-lit-passage", "south-galam-gate", "southern-ruins");
        Expect(At(16, 26, 30, 920, 538, 930), "enter-head-passage", "south-galam-gate", "devils-head");
        foreach (int later in new[] {541, 983, 500})
            Assert.Null(At(16, 26, 30, 920, 538, later).QueryFieldGuidance());
        var unknownShrine = StartAt(Selected.Value, 17, new(11, 8),
            [.. AfterBaron.Where(f => f != 4), 920, 488, 538]);
        Expect(unknownShrine, "follow-southern-road", "castle-interior-exit");
    }
}

public sealed class PreviousEndingGuidanceTests
{
    [PrivateInputFact("SF2_PREVIOUS_ENDING_GAMEPLAY", "SF2_PREVIOUS_ENDING_CATALOG")]
    public void TheEarlierEndingPairStopsAtTheNorthGateEvenWithLateHistory()
    {
        string root = PrivateInputFactAttribute.RequireInput("SF2_PREVIOUS_ENDING_GAMEPLAY");
        string Input(string key) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{key}.json");
        var read = new OpeningNewGameReader(Path.Combine(root, "world.json"), Input("BATTLE01_DATA"),
            Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"),
            Input("ENEMY_GOLD"), 123, 456, Path.Combine(root, "main-scenes.json")).Read();
        var admitted = Assert.IsType<ExplorationReadAccepted>(read);
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_PREVIOUS_ENDING_CATALOG")), admitted.Definition);
        Assert.Null(catalog.Error);
        var north = StartAt(admitted, 66, new(32, 4), [.. GalamGuidanceTests.AfterBaron, 920, 921]);
        GalamGuidanceTests.Expect(north, "explore-galam-approach", "galam-north-approach");
        var step = Send(north, new Move(South));
        for (int tick = 0; tick < 240 && step.Failure is null && !north.Current.CanWaitAtInput; tick++)
        {
            var wait = north.Current.Story.Wait;
            step = Send(north, wait is FullFadeWait { ActualDone: false } fade
                ? new CompletePresentation(fade.Token, fade.Kind) : new AdvanceSimulation(wait?.Token));
        }
        Assert.Equal((SessionFailureKind.UnsupportedCapability, "map-setup", "ms-map16-flag530"),
            (step.Failure?.Kind, step.Failure?.Code, step.Failure?.Field));
    }
}
