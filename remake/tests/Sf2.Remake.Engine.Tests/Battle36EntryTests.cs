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
using static Sf2.Remake.Domain.Maps.ExplorationDirection;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle36EntryTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE36_WORLD";
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate = new(() =>
    {
        var root = PrivateInputFactAttribute.RequireInput(Bundle);
        string Input(string key) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{key}.json");
        var read = new OpeningNewGameReader(Path.Combine(root, "world.json"), Input("BATTLE01_DATA"),
            Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"),
            Input("ENEMY_GOLD"), 123, 456, Path.Combine(root, "main-scenes.json")).Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        var world = (ExplorationReadAccepted)read;
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(Path.Combine(root, "world.zh-CN.json")), world.Definition);
        Assert.Null(catalog.Error);
        return (world, catalog.Catalog!);
    });

    // Post-Roft battle, living Bowie and Peter active, Astral and unjoined Zynk following.
    private static GameSession At(int map, int x, int y, byte facing, params int[] flags) =>
        StartAt(Candidate.Value.World, map, new(x, y), [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80, 399,
            436, 440, 442, 443, 484, 485, 532, 533, 534, 535, 830, 833, 836, 999, .. flags], facing, egress: 45);

    private static void Walk(GameSession session, ExplorationDirection direction, int map, int x, int y)
    {
        Accept(session, new Move(direction));
        Complete(session);
        Assert.Equal(new MapId($"map-{map}"), session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(x, y), session.Current.Exploration.PlayerEntity.Position);
    }

    [PrivateInputFact(Bundle)]
    public void WestAndEastScrollRetainTheRoftVisitAndItsFollowers()
    {
        var session = At(76, 1, 32, 2, 256);
        var entry = session.Current.Exploration!;
        var flags = session.Current.Story.Flags;
        Assert.Contains(256, flags);
        Assert.NotNull(entry.Entities[new("entity-26")].Follower);

        void CheckVisit(byte facing)
        {
            var field = session.Current.Exploration!;
            Assert.Equal(facing, field.PlayerEntity.Motion.Facing);
            Assert.Equal(entry.Aliases.OrderBy(a => a.Key.Value), field.Aliases.OrderBy(a => a.Key.Value));
            Assert.Equal(entry.AllEntities.Select(e => (e.Entity, e.Slot, e.Sprite, e.Follower?.LeaderSlot)),
                field.AllEntities.Select(e => (e.Entity, e.Slot, e.Sprite, e.Follower?.LeaderSlot)));
            Assert.Equal(entry.Party.Actors, field.Party.Actors);
            Assert.Equal(entry.Party.Gold, field.Party.Gold);
            Assert.Same(entry.Party.ItemCustody, field.Party.ItemCustody);
            Assert.Equal(flags, session.Current.Story.Flags);
            Assert.Equal(new MapId("map-45"), session.Current.Story.EgressMap);
            Assert.Null(session.Current.Story.EnteringBattle);
        }

        Walk(session, West, 77, 62, 32);
        CheckVisit(2);
        Walk(session, East, 76, 1, 32);
        CheckVisit(0);
        Walk(session, East, 76, 2, 32);
    }

    private static void ConfirmFirstTurn(GameSession session, bool completed)
    {
        var state = session.Current;
        Assert.True(state.HasBattleControl);
        Assert.Equal(SessionStopReason.PlayerInput, state.StopReason);
        Assert.Equal("battle-36", state.Battle.Definition.Encounter);
        Assert.Equal(new MapId("map-53"), state.Battle.Definition.SourceMapRegion!.Map);
        Assert.Equal(20, state.Battle.Actors.Count(a => !a.IsAlly && a.Initialized));
        Assert.Equal(8, state.Battle.Definition.PrismLaser!.Combatants.Values.Count(c => c.Direction.HasValue));
        Assert.Equal(new[] { 0, 7 }, state.Story.PartyLists!.Active);
        Assert.Contains(486, state.Story.Flags);
        Assert.Equal(completed, state.Story.Flags.Contains(536));
        Assert.Equal(!completed, state.Story.Flags.Contains(436));
        Assert.Contains(76, state.Story.Flags);
        Assert.DoesNotContain(26, state.Story.Flags);
        Assert.Equal(new MapId("map-45"), state.Story.EgressMap);
        Assert.Equal(60u, state.Battle.Gold);
        Assert.Equal(BattleSelectionStage.Movement, state.Selection!.Stage);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle)]
    public void RoftWestRoadAndNorthernEntrancePlayTheSevenLinesBeforeBattleControl()
    {
        var session = At(76, 1, 32, 2);
        Walk(session, West, 77, 62, 32);
        for (int x = 61; x >= 57; x--) Walk(session, West, 77, x, 32);
        var party = session.Current.Exploration!.Party;
        Accept(session, new Move(South));
        int[] speakers = [128, 128, 128, 128, 7, 31, 31];
        for (int i = 0; i < speakers.Length; i++)
        {
            int id = 2946 + i;
            NazcaPostCrashContentTests.ReadLine(session, Candidate.Value.Catalog, id, new($"entity-{speakers[i]}"));
            var field = session.Current.Exploration!;
            Assert.Equal(new MapId("map-53"), field.Map);
            Assert.DoesNotContain(486, session.Current.Story.Flags);
            if (id == 2946)
            {
                Assert.Equal(party.Actors, field.Party.Actors);
                Assert.Equal(48, (int)session.Current.Story.TextSettings!.ViewSpeed);
                Assert.Equal(new MapPosition(19, 5), field.PlayerEntity.Position);
                Assert.Equal(new MapPosition(18, 4), field.Entities[new("entity-7")].Position);
                Assert.Equal(new MapPosition(20, 4), field.Entities[new("entity-31")].Position);
                Assert.Equal(new MapPosition(19, 4), field.Entities[new("entity-129")].Position);
                Assert.Equal(new MapPosition(63, 62), field.Entities[new("entity-26")].Position);
                Assert.Equal(new MapPosition(16, 16), field.Entities[new("entity-128")].Position);
            }
            if (id == 2949)
                Complete(session, until: s => s.Story.Wait is TickWait { Remaining: 40 });
            if (id == 2950)
                Assert.All(Enumerable.Range(130, 4), actor =>
                    Assert.NotEqual(0, field.Entities[new($"entity-{actor}")].Motion.FlagsB & 16));
            if (id == 2952)
                Assert.Equal(0, Assert.Single(Assert.IsType<FieldTextWait>(session.Current.Story.Wait).DisplayNames!).Member);
        }
        Complete(session, until: s => s.Story.Wait is NodWait { Entity.Value: "entity-0" });
        Complete(session, until: s => s.HasBattleControl && s.StopReason == SessionStopReason.PlayerInput);
        var battle = session.Current.Battle;
        foreach (var member in party.Actors.Where(a => a.Actor.Value is "ally-0" or "ally-7"))
            Assert.Equal(member.SourceLoadout!.Items, battle.GetActor(member.Actor).SourceLoadout!.Items);
        ConfirmFirstTurn(session, completed: false);
    }

    [PrivateInputFact(Bundle)]
    public void SouthernEntranceSkipsSeenIntroAndConsumesUnlockOnCompletedAdmission()
    {
        var session = At(77, 57, 35, 1, 486, 536);
        Assert.Contains(436, session.Current.Story.Flags);
        var texts = new List<(int Id, int? Speaker)>();
        Accept(session, new Move(North));
        Complete(session, texts, s => s.HasBattleControl && s.StopReason == SessionStopReason.PlayerInput);
        Assert.Empty(texts);
        ConfirmFirstTurn(session, completed: true);
    }
}
