using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.GalamGuidanceTests;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class FinalTowerGuidanceTests
{
    private const string Labyrinth = "SF2_PRIVATE_DEVILS_HEAD_LABYRINTH";
    private static readonly Lazy<ExplorationReadAccepted> Selected = new(ReadSelected);
    private static readonly ActorRef Bowie = new("ally-0");
    private static readonly int[] Party = [0, 7, 32, 39, 80];

    private static GameSession At(int map, int x, int y, int[] flags, byte facing = 1, int egress = 56) =>
        StartAt(Selected.Value, map, new(x, y), [.. Party, .. flags], facing, egress);

    private static void Walk(GameSession s, ExplorationDirection direction, int map, int x, int y)
    {
        Accept(s, new Move(direction));
        Complete(s);
        Assert.Equal((new MapId($"map-{map}"), new MapPosition(x, y)),
            (s.Current.Exploration!.Map, s.Current.Exploration.PlayerEntity.Position));
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void BothMazeLayoutsKeepTheSameLandmarkAndOnlyASeenEncounterNamesOddEye()
    {
        foreach (int[] layout in new int[][] { [], [100] })
        {
            // F440 already arms the encounter. Neither crossing nor layout selection discloses it.
            var maze = At(28, 16, 30, [440, .. layout]);
            Expect(maze, "find-beyond-head", "north-labyrinth-door", "devils-head");
            Walk(maze, North, 28, 16, 29);
            Expect(maze, "find-beyond-head", "north-labyrinth-door", "devils-head");
        }

        var beyond = At(54, 16, 41, []);
        Expect(beyond, "explore-beyond-head", null, "devils-head");
        Walk(beyond, South, 28, 16, 16);
        Expect(beyond, "find-beyond-head", "north-labyrinth-door", "devils-head");

        int[] refuge = [700, 999, 508, 930, 440, 490, 910];
        Expect(At(38, 21, 27, refuge, facing: 0), "return-to-odd-eye", null, "devils-head");
        Expect(At(16, 26, 30, [530, 611, 920, .. refuge]), "return-to-odd-eye", null, "devils-head");
        Assert.Null(At(28, 16, 30, [490]).QueryFieldGuidance());

        // A still-armed repeat cannot bring the finished retry back.
        Expect(At(28, 16, 16, [440, 490, 540]), "climb-final-tower", null, "ancient-tower");
        var ascent = At(54, 16, 1, [490, 540]);
        Expect(ascent, "climb-final-tower", null, "ancient-tower");
        Walk(ascent, North, 56, 16, 48);
        Expect(ascent, "climb-final-tower", null, "ancient-tower");
    }

    [PrivateInputFact(Labyrinth)]
    public void TheLabyrinthOnlyPairLeavesTheUnadmittedNorthRouteUnprompted()
    {
        var (world, _) = Battle42OutcomeTests.ReadWorld(Labyrinth);
        var s = StartAt(world, 28, new(16, 30), Party, facing: 1, egress: 38);
        Assert.True(s.Current.HasOrdinaryFieldTime);
        Assert.Null(s.QueryFieldGuidance());
        Walk(s, North, 28, 16, 29);
        Assert.Null(s.QueryFieldGuidance());
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void TheAscentStaysAcrossTheStairwayAndCreedsService()
    {
        var stairs = At(56, 16, 6, [540]);
        Expect(stairs, "climb-final-tower", null, "ancient-tower");
        Walk(stairs, North, 60, 57, 24);
        Expect(stairs, "climb-final-tower", null, "ancient-tower");
        Walk(stairs, South, 60, 57, 25);
        Walk(stairs, South, 56, 15, 6);
        Expect(stairs, "climb-final-tower", null, "ancient-tower");

        var church = At(56, 43, 39, [540, 904], facing: 2);
        Expect(church, "climb-final-tower", null, "ancient-tower");
        Accept(church, new Interact(new("entity-128")));
        Complete(church, until: x => x.Story.Wait is ChurchWait);
        Assert.Null(church.QueryFieldGuidance());
        Assert.Contains(903, church.Current.Story.Flags);
        Assert.DoesNotContain(441, church.Current.Story.Flags);
        Accept(church, new LeaveChurch(church.Current.Story.Wait!.Token, Save: false));
        Complete(church);
        Expect(church, "climb-final-tower", null, "ancient-tower");
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void PaidRetreatRetainsTheReaperTaskWithoutRequiringCreedsTwoFlags()
    {
        var s = At(56, 43, 40, [441, 491], facing: 3);
        Expect(s, "return-to-reaper", null, "ancient-tower");
        Accept(s, new Move(South));
        Complete(s, until: x => x.CanDebugWinBattle);
        Assert.Equal("battle-41", s.Current.Battle.Definition.Encounter);
        Assert.Null(s.QueryFieldGuidance());

        for (int turn = 0; s.Current.Selection!.Actor != Bowie; turn++)
        {
            Assert.True(turn < 12, "Bowie did not reach movement input.");
            Stay(s);
            Complete(s, until: x => x.CanDebugWinBattle);
        }
        var spell = new SpellRef("egress", 1);
        int mp = s.Current.Battle.GetActor(Bowie).Mp;
        Accept(s, new Confirm());
        Accept(s, new SelectSpell(spell));
        Accept(s, new SelectTarget(Bowie));
        Accept(s, new Confirm());
        Assert.Equal(new SpellRetreatPayment(spell, 8), s.Current.BattleRetreat!.Payment);
        Assert.Equal(mp - 8, s.Current.Battle.GetActor(Bowie).Mp);
        Assert.Null(s.QueryFieldGuidance());
        Complete(s);
        Assert.Equal(new MapId("map-56"), s.Current.Exploration!.Map);
        Expect(s, "return-to-reaper", null, "ancient-tower");
        Walk(s, East, 56, 43, 38);
        Expect(s, "return-to-reaper", null, "ancient-tower");
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void TheFinalGateSeparatesTheArmedSeenAndCompletedEncounters()
    {
        GameSession Stair(params int[] flags) => At(60, 8, 52, [999, .. flags]);
        Expect(Stair(541, 442, 443), "continue-final-tower", null, "ancient-tower");
        Assert.Null(Stair(541).QueryFieldGuidance());
        Expect(Stair(442, 492, 443, 493), "return-to-final-galam", null, "ancient-tower");
        Expect(Stair(442, 443, 493), "return-to-zeon", null, "ancient-tower");
        Expect(Stair(443, 542), "return-to-zeon", null, "ancient-tower");
        Assert.Null(Stair(442, 492, 542).QueryFieldGuidance());
        Assert.Null(Stair(443, 542, 493, 543).QueryFieldGuidance());

        var gate = Stair(443, 493);
        Expect(gate, "return-to-zeon", null, "ancient-tower");
        Accept(gate, new Move(North));
        Complete(gate, until: x => x.Story.EnteringBattle?.Encounter == "battle-43" || x.CanDebugWinBattle);
        Assert.Null(gate.QueryFieldGuidance());
        Complete(gate, until: x => x.CanDebugWinBattle);
        Assert.Equal("battle-43", gate.Current.Battle.Definition.Encounter);
        Assert.Null(gate.QueryFieldGuidance());
    }
}
