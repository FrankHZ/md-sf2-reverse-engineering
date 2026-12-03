using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.PrismLaserTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class PrismLaserInitializationTests
{
    [Theory]
    [InlineData(0, 15, 0x2010, 0x2001)]
    [InlineData(15, 0, 0x3000, 0x3003)]
    public void InitializedFlowerStaysFiresAndReturnsControl(int primary, int secondary, int sentryBase, int activated)
    {
        var document = Encounter(primary, secondary, sentryBase);
        var session = FreshBattle(document);
        var opening = session.Current.Battle;
        Assert.Equal<ushort?>(0x1000, opening.GetActor(Flower).ActivationWord);
        Assert.Equal<ushort?>((ushort)activated, opening.GetActor(Sentry).ActivationWord);
        Assert.True(opening.Regions!.Flags[0]);

        // Only the enemy and the neutral companion start on the rightward ray.
        Stay(session);
        var offRay = Stay(session);
        Assert.Equal(2, session.Current.Battle.Round);
        Assert.DoesNotContain(offRay.Observations, e => e.Kind == "rng-prism-damage");

        FinishMovement(session, Accept(session, new Move(ExplorationDirection.North)));
        Stay(session);
        Stay(session);
        var shot = Assert.IsType<PrismLaserShot>(session.Current.BattleScene?.Laser);
        Assert.Equal(0, shot.Direction);
        Assert.Equal(Leader, shot.Focus);
        Assert.Equal(new[] { Leader, Sentry }, shot.Targets);

        var damaged = new List<ActorRef>();
        var acknowledged = new List<ActorRef>();
        while (session.Current.BattleScene is { } scene)
        {
            if (scene.Phase == BattleScenePhase.ResultMessage)
            {
                Assert.True(scene.RequiresAcknowledgement);
                acknowledged.Add(scene.Target!.Value);
            }
            var result = Accept(session, scene.RequiresAcknowledgement
                ? new Acknowledge(scene.Token) : new CompletePresentation(scene.Token, scene.CompletionKind));
            damaged.AddRange(result.Observations.Where(e => e.Kind == "hp" && e.After < e.Before)
                .Select(e => e.Actor!.Value));
        }
        Assert.Equal(new[] { Leader, Sentry }, damaged);
        Assert.Equal(damaged, acknowledged);
        Assert.InRange((int)session.Current.Battle.GetActor(Leader).Hp, 44, 48);
        Assert.Equal(0, session.Current.Battle.GetActor(Sentry).Hp);
        Assert.Equal(1, session.Current.Battle.GetActor(Companion).Hp);
        Assert.Equal<ushort?>(0x1000, session.Current.Battle.GetActor(Flower).ActivationWord);

        Assert.Equal(Leader, session.Current.Selection!.Actor);
        FinishMovement(session, Accept(session, new Move(ExplorationDirection.South)));
        Stay(session);
        var leftRay = Stay(session);
        Assert.Equal(4, session.Current.Battle.Round);
        Assert.DoesNotContain(leftRay.Observations, e => e.Kind == "rng-prism-damage");
        Assert.True(session.Current.HasBattleControl);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FlowerTurnReopensRegionChecksAfterPlayerEntersAPreviouslyMissedRegion(bool fires)
    {
        var document = Encounter(1, 15, 0x2000);
        var encounter = document["encounters"]![0]!;
        encounter["initialization"]!["regions"]!.AsArray().Add(JsonNode.Parse("""
            {"id":1,"vertices":[{"x":4,"y":4},{"x":3,"y":4},{"x":4,"y":3}]}
            """));
        encounter["prismLaser"]!["combatants"]![2]!["direction"] = fires ? 0 : 2;
        encounter["placements"]![3]!["y"] = 3; // The sentry only stays and survives either ray.
        var session = FreshBattle(document);
        var opening = session.Current.Battle;
        Assert.Equal(3, opening.Regions!.Tested);
        Assert.True(opening.Regions.Flags[0]);
        Assert.False(opening.Regions.Flags[1]);
        Assert.Equal<ushort?>(0x2000, opening.GetActor(Sentry).ActivationWord);

        FinishMovement(session, Accept(session, new Move(ExplorationDirection.North)));
        Stay(session);
        var turn = Stay(session);
        Assert.Equal(fires, session.Current.BattleScene?.Laser is not null);
        var finished = FinishBattleScenes(session, turn);

        var next = session.Current.Battle;
        Assert.Equal(2, next.Round);
        Assert.True(next.Regions!.Flags[1]);
        Assert.True(next.Regions.Flags[0]);
        Assert.Equal<ushort?>(0x2001, next.GetActor(Sentry).ActivationWord);
        var reset = Assert.Single(finished.Observations, e => e.Kind == "regions-tested-cleared");
        Assert.Equal(Flower, reset.Actor);
        Assert.Equal(3, reset.Before);
        Assert.Equal(0, reset.After);
        Assert.Equal(Leader, session.Current.Selection!.Actor);
        FinishMovement(session, Accept(session, new Move(ExplorationDirection.South)));
    }

    [Theory]
    [InlineData("primaryRegion", 0)]
    [InlineData("secondaryRegion", 0)]
    [InlineData("commandset", 15)]
    public void FlowerWithConditionalActivationOrSwarmCannotEnter(string field, int value)
    {
        var document = Encounter(0, 15, 0x2000);
        document["encounters"]![0]!["placements"]![2]!["initialization"]![field] = value;
        var failed = Assert.IsType<SessionStartFailed>(GameSession.Start(Reader(document)));
        Assert.Equal("prism-definition", failed.Failure.Code);
    }

    [Fact]
    public void SpecialControlBitOnAnActivatedOccupantStillStopsTheFlowerTurn()
    {
        var document = Encounter(0, 15, 0x2000);
        document["encounters"]![0]!["placements"]![3]!["initialization"]!["filler"] = 4;
        var session = FreshBattle(document);
        Assert.Equal<ushort?>(0x2005, session.Current.Battle.GetActor(Sentry).ActivationWord);
        Stay(session);
        Accept(session, new Confirm());
        Accept(session, new ChooseAction(SessionAction.Stay));
        Assert.Equal("prism-target-state", Send(session, new Confirm()).Failure?.Code);
    }

    private static GameSession FreshBattle(JsonNode document)
    {
        var admitted = Assert.IsType<ScenarioReadAccepted>(Reader(document).Read());
        var input = admitted.Start;
        var fresh = new NewBattleStartPolicy("controlled", nameof(PrismLaserInitializationTests),
            "authored battle entry", 0, true, true, true, false, false, 0);
        var started = Assert.IsType<SessionStarted>(GameSession.Start(admitted.Definition,
            new BattleStartInput(input.Encounter, input.Actors, input.MainSeed, input.ThinkingSeed, input.Gold, fresh)));
        Assert.Null(started.Result.Failure);
        return started.Session;
    }

    private static JsonNode Encounter(int primary, int secondary, int sentryBase)
    {
        var document = Document("prism-laser");
        var encounter = document["encounters"]![0]!;
        var placements = encounter["placements"]!.AsArray();
        placements[1]!["y"] = 4;
        placements[3]!["x"] = 3; // The sentry is closer than the leader, but its source slot is later.
        var combatants = encounter["prismLaser"]!["combatants"]!.AsArray();
        combatants[2]!["slot"] = 129;
        combatants[3]!["slot"] = 128;
        var slots = new JsonArray();
        foreach (var row in combatants)
            slots.Add(new JsonObject { ["slot"] = row!["slot"]!.DeepClone(), ["actor"] = row["actor"]!.DeepClone() });
        encounter["initialization"] = JsonNode.Parse("""
            {"regionProgram":"none","enemyCount":2,"regions":[{"id":0,
             "vertices":[{"x":4,"y":5},{"x":5,"y":5},{"x":4,"y":6}]}]}
            """);
        encounter["initialization"]!["sourceCombatants"] = slots;

        foreach (var placement in placements)
        {
            var actor = new ActorRef((string)placement!["actor"]!);
            placement["initialization"] = new JsonObject
            {
                ["baseAiWord"] = actor == Flower ? 0x1000 : actor == Sentry ? sentryBase : (int?)null,
                ["spawnMode"] = 0,
                ["primaryRegion"] = actor == Sentry ? primary : 15,
                ["secondaryRegion"] = actor == Sentry ? secondary : 15,
                ["filler"] = 0, ["commandset"] = actor == Sentry ? 8 : 0,
                ["primaryOrder"] = 255, ["secondaryOrder"] = 255
            };
        }
        foreach (var row in document["start"]!["actors"]!.AsArray())
            row!["initialization"] = new JsonObject { ["initialized"] = true,
                ["activationWord"] = (string)row["actor"]! == Companion.Value ? 8 : 0 };
        return document;
    }
}
