using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;

namespace Sf2.Remake.Engine.Tests;

public sealed class NazcaGuidanceTests
{
    private static readonly Lazy<ExplorationReadAccepted> Selected = new(ReadSelected);
    // Controlled northern campaign history. Joined allies and their active slots are independent.
    private static readonly int[] Moun = [0, 7, 22, 32, 39, 65, 67, 70, 80, 530, 531, 532, 533, 700, 811, 831, 833];
    private static readonly int[] Crash = [.. Moun, 24, 76, 436, 440, 442, 443, 484, 534, 830, 836, 999];

    [Theory]
    [InlineData(true, "travel-to-nazca", "leave-moun-west")]
    [InlineData(false, "explore-moun", "moun-services-boundary")]
    public void RestoredTownNeedsAnExecutableWestScroll(bool connected, string goal, string next)
    {
        var old = PostVoyageGuidanceTests.CreateCampaign(9);
        var basis = old.Exploration!;
        var field = basis.Maps[new("map-74")];
        var scroll = new ExplorationEvent(ExplorationEventKind.Warp, 0, null, null, null,
            new("map-75"), new(62, 25), LoadMode: MapLoadMode.ScrollHorizontal,
            Unavailable: connected ? null : "frontier");
        var road = new ExplorationMapDefinition(field.Map, field.Layout, field.Traversal, [],
            [.. field.Events, scroll], battle: field.Battle, setup: field.Setup);
        var nazca = new ExplorationMapDefinition(new("map-75"), field.Layout, field.Traversal, [],
            [new(ExplorationEventKind.Warp, 47, 16, null, null, new("map-55"), new(30, 30))]);
        var site = new ExplorationMapDefinition(new("map-55"), field.Layout, field.Traversal, [], [],
            battle: new("battle-34", 434, 534, 484, null, null));
        var world = new ExplorationDefinition([.. basis.Maps.Values.Where(m => m.Map != road.Map), road, nazca, site],
            [.. basis.Programs.Values, new("bbcs-34", [new EndProgram()]), new("abcs-battle34", [new EndProgram()])],
            provenance: basis.Provenance);
        world.Guidance = PrivateFieldGuidance.Bind(world);
        var definition = new ScenarioDefinition("nazca-approach", old.Encounters.Values, exploration: world);
        var session = PostVoyageGuidanceTests.StartAt(definition, Admitted().Start, 31, [533, 830], new(1, 12));
        Expect(session, goal, next);
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void MounExitAndNazcaApproachRequeryOnTheCorrectSide()
    {
        // Same restored population with or without Gyan in the carried roster.
        foreach (int[] extra in new int[][] { [], [24] })
        {
            var town = StartAt(Selected.Value, 31, new(1, 12), [.. Moun, 830, 434, .. extra], 2, 31);
            Expect(town, "travel-to-nazca", "leave-moun-west");
            Step(town, West);
            Expect(town, "travel-to-nazca", "follow-moun-west-road");
        }
        Expect(StartAt(Selected.Value, 74, new(5, 25), [.. Moun, 830, 434], 3, 31),
            "travel-to-nazca", "cross-moun-west");
        var retreat = StartAt(Selected.Value, 31, new(1, 12), [.. Moun, 24, 76, 830, 434, 484, 836], 2, 31);
        Expect(retreat, "travel-to-nazca", "leave-moun-west");
        Expect(StartAt(Selected.Value, 75, new(46, 19), [.. Moun, 434], 3, 31),
            "explore-nazca-site", "enter-nazca-site");
        Expect(StartAt(Selected.Value, 75, new(46, 19), [.. Moun, 434, 484], 3, 31),
            "return-to-nazca-fight", "enter-nazca-site");
        var underground = StartAt(Selected.Value, 39, new(4, 13), [.. Moun, 24, 484, 830, 534], 1, 31);
        Expect(underground, "seek-ship-expert", "ask-ancient-soldier");
        Accept(underground, new Interact(new("entity-26")));
        Complete(underground);
        Expect(underground, "board-nazca", "moun-upstairs");
        Assert.DoesNotContain(26, underground.Current.Story.Flags);
        var site = StartAt(Selected.Value, 55, new(7, 8), [.. Moun, 24, 484, 830, 534], 1, 31);
        Expect(site, "board-nazca", "board-northwest");
        Step(site, North);
        Expect(site, "seek-ship-expert", "leave-ship-for-moun");
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void CockpitUsesTheCarriedOrbAndExpertiseBeforeFormalRecruitment()
    {
        var world = Selected.Value;
        var party = world.Start.Party;
        var bowie = party.Actors.Single(a => a.Actor == new ActorRef("ally-0"));
        party = FieldInventory.Replace(party,
            [FieldInventory.WithLoadout(bowie, BattleInventory.Add(bowie.SourceLoadout!, 113))]);
        var cabin = world.Definition.Exploration!.Maps[new("map-37")];
        var palette = cabin.BasePalette!;
        GameSession Cabin(params int[] help)
        {
            var start = new ExplorationStartInput(cabin.Map, new("entity-0"), new(8, 11), 2, 32,
                [.. Moun, 24, 484, 534, 830, .. help], party, display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
                textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-31"));
            var session = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
            Complete(session);
            return session;
        }
        var crew = Cabin(76, 836);
        Expect(crew, "launch-nazca", "use-orb-at-cockpit");
        Assert.DoesNotContain(26, crew.Current.Story.Flags);
        var advice = Cabin();
        Expect(advice, "seek-ship-expert", "leave-ship-for-moun");
        var slot = Array.IndexOf(advice.Current.Exploration!.Party.Actors.Single(a => a.Actor == bowie.Actor)
            .SourceLoadout!.Items.ToArray(), (ushort)113);
        Accept(advice, new FieldUseItem(bowie.Actor, slot, 113));
        Complete(advice, until: state => state.Story.Wait is FieldTextWait { Text: 3374 });
        Assert.Null(advice.QueryFieldGuidance());
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), world.Definition);
        Assert.Null(catalog.Error);
        var line = catalog.Catalog!.Resolve(Assert.IsType<FieldTextWait>(advice.Current.Story.Wait),
            world.Definition.Exploration!, reflow: true);
        Assert.Equal("zh-CN", line.EffectiveLocale);
        Assert.Null(line.Reason);
        Complete(advice);
        Expect(advice, "seek-ship-expert", "leave-ship-for-moun");
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void CrashExitAndOptionalDojoVisitUseTheWesternRoad()
    {
        var cabin = StartAt(Selected.Value, 37, new(28, 9), [.. Crash, 256], 0, 45);
        Expect(cabin, "leave-crashed-ship", "check-crew-or-exit");
        Step(cabin, East);
        Expect(cabin, "follow-grans-road", "west-road-or-dojo");
        var vacated = StartAt(Selected.Value, 37, new(28, 9), [.. Crash, 256, 257], 0, 45);
        Expect(vacated, "leave-crashed-ship", "take-cabin-exit");
        foreach (int[] joined in new int[][] { [], [25] })
        {
            var dojo = StartAt(Selected.Value, 75, new(3, 27), [.. Crash, .. joined], 2, 45);
            Step(dojo, West);
            Expect(dojo, "follow-grans-road", "dojo-priest-or-west");
            Step(dojo, South);
            Expect(dojo, "follow-grans-road", "west-road-or-dojo");
        }
        Assert.Null(StartAt(Selected.Value, 75, new(62, 25), Crash, 2, 45).QueryFieldGuidance());
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void RoftVisitEndsTheInvitationAndLaterRetreatsDoNotReviveIt()
    {
        foreach (int[] result in new int[][] { [], [535] })
        {
            var road = StartAt(Selected.Value, 76, new(8, 48), [.. Crash, .. result], 1, 45);
            bool won = result.Length != 0;
            Expect(road, "follow-grans-road", won ? "roft-west-crossing" : "follow-roft-road");
            Step(road, North);
            Expect(road, won ? "follow-grans-road" : "explore-roft", won ? "roft-west-departure" : "roft-services-exit");
            Assert.Contains(910, road.Current.Story.Flags);
            if (won)
            {
                var state = road.Current;
                var save = road.CaptureFieldSnapshot(state.SessionId, state.Revision);
                Assert.Null(save.Error);
                road = Assert.IsType<SessionStarted>(GameSession.RestoreField(road.Definition, save.Data!, road.Rules)).Session;
                Expect(road, "follow-grans-road", "roft-west-departure");
            }
            Step(road, South);
            Step(road, South);
            Step(road, South);
            Assert.Equal(new MapId("map-76"), road.Current.Exploration!.Map);
            Expect(road, "follow-grans-road", won ? "roft-west-crossing" : "follow-roft-road");
        }
        var room = StartAt(Selected.Value, 38, new(32, 4), [.. Crash.Where(f => f != 76), 535, 910, 911, 26], 2, 38);
        Expect(room, "follow-grans-road", "roft-room-return");
        foreach (var (flag, goal) in new[] { (486, "return-to-prism-flowers"), (536, "beyond-the-flowers"),
            (537, "follow-southern-road"), (921, "follow-grans-road") })
            Expect(StartAt(Selected.Value, 38, new(14, 30), [.. Crash, 535, 910, flag], 1, 38), goal, "roft-west-departure");
        Expect(StartAt(Selected.Value, 38, new(14, 30), [.. Crash, 535, 910, 489], 1, 38), "return-to-hydra", "roft-west-departure");
    }

    private static void Step(GameSession session, ExplorationDirection direction)
    {
        Accept(session, new Move(direction));
        Complete(session);
    }

    private static void Expect(GameSession session, string goal, string next)
    {
        var before = session.Current;
        var guide = Assert.IsType<FieldGuidance>(session.QueryFieldGuidance());
        Assert.Equal("guidance." + goal, guide.ObjectiveKey);
        Assert.Equal("guidance." + next, guide.RouteKey);
        Assert.Equal(guide, session.QueryFieldGuidance());
        Assert.Same(before, session.Current);
    }
}
