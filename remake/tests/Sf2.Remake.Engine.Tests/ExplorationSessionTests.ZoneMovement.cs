using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed partial class ExplorationSessionTests
{
    [Theory]
    [InlineData(true, false, false)]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, false, true)]
    public void ZoneArrivalCarriesTheMoveOnlyForADirectReturn(bool skipBody, bool waits, bool blocked)
    {
        var (original, before) = ControlWorld();
        var world = before.Exploration!;
        var words = new ushort[WorkingMapLayout.WordCount];
        words[4 * 64 + 5] = (ushort)(blocked ? 0xD400 : 0x1400);
        var layout = new WorkingMapLayout(words);
        var map = new ExplorationMapDefinition(world.Map, layout, world.Definition.Traversal, [],
            [new(ExplorationEventKind.SourceZone, 5, 4, null, new("zone", 0), RequiredMarker: 0x1400,
                SourceInit: new([new SetEntitySpeed(64, 64), new IdleEntityAction()]))], population: world.Population);
        StoryInstruction body = waits ? new WaitProgramTicks(1) : new WriteFlag(14, true);
        var definition = new ScenarioDefinition("zone-movement", original.Encounters.Values, exploration: new([map],
            [new("zone", [new BranchFlag(9, true, new("zone", 2)), body, new EndProgram()])]));
        world = new(map, layout, world.Player, world.AllEntities, world.Party);
        before = new(before.SessionId, before.Revision, before.ObservationSequence, new ActiveExploration(world),
            before.Story.Copy(null, flags: skipBody ? [9] : []), before.StopReason);

        var requested = Step(definition, before, new Move(ExplorationDirection.East)).Snapshot;
        var move = Assert.IsType<EntityWait>(requested.Story.Wait);
        var current = Step(definition, requested, new AdvanceSimulation(move.Token)).Snapshot;
        if (waits)
        {
            var timer = Assert.IsType<TickWait>(current.Story.Wait);
            current = Step(definition, current, new AdvanceSimulation(timer.Token)).Snapshot;
        }
        var arrival = Assert.IsType<ZoneArrivalWait>(current.Story.Wait);
        Assert.Equal(skipBody && !blocked ? move.Token : (WaitToken?)null, arrival.FieldMoveToken);
        Assert.NotEqual(move.Token, arrival.Token);
        Assert.False(current.CanWaitAtInput);
        Assert.Equal(!waits && !skipBody, current.Story.Flags.Contains(14));
        for (int tick = 0; tick < 60 && !current.CanWaitAtInput; tick++)
            current = Step(definition, current, new AdvanceSimulation(arrival.Token)).Snapshot;
        Assert.True(current.CanWaitAtInput);
        Assert.Equal(new MapPosition(blocked ? 4 : 5, 4), current.Exploration!.PlayerEntity.Position);
    }

    [Theory]
    [InlineData(0x40000000u, (short)2, false)]
    [InlineData(0x40000000u, (short)1, false)]
    [InlineData(0u, (short)1, true)]
    public void RandomZoneArrivalKeepsTheMoveOnlyWhenAnEncounterIsDeferred(uint seed, short steps, bool requests)
    {
        var (original, before) = ControlWorld();
        var world = before.Exploration!;
        var words = new ushort[WorkingMapLayout.WordCount];
        words[4 * 64 + 5] = 0x1400;
        var layout = new WorkingMapLayout(words);
        var route = new ExplorationBattleRoute(world.Party.Encounter, 408, null, 458, new("battle-entry", 0), null);
        var map = new ExplorationMapDefinition(world.Map, layout, world.Definition.Traversal, [],
            [new(ExplorationEventKind.SourceZone, null, null, null, new("zone", 0), RequiredMarker: 0x1400,
                SourceInit: new([new SetEntitySpeed(64, 64), new IdleEntityAction()]))],
            battles: [route], population: world.Population);
        var definition = new ScenarioDefinition("random-zone-movement", original.Encounters.Values, exploration: new([map],
            [new("zone", [new SourceRandomBattle(8, new("request", 0)), new EndProgram()]),
                new("request", [new ReturnProgram()]),
                new("battle-entry", [new WaitProgramTicks(1), new EndProgram()])]));
        world = new(map, layout, world.Player, world.AllEntities, world.Party.WithSeeds(seed, world.Party.ThinkingSeed));
        before = new(before.SessionId, before.Revision, before.ObservationSequence, new ActiveExploration(world),
            before.Story.Copy(null, flags: [508], stepCounter: steps), before.StopReason);

        var moving = Step(definition, before, new Move(ExplorationDirection.East)).Snapshot;
        var move = Assert.IsType<EntityWait>(moving.Story.Wait);
        var current = Step(definition, moving, new AdvanceSimulation(move.Token)).Snapshot;
        var arrival = Assert.IsType<ZoneArrivalWait>(current.Story.Wait);

        var first = BattleRandom.NextMain(seed, 8);
        var second = BattleRandom.NextMain(first.After, 4);
        Assert.Equal(requests, current.Story.BattleRequest);
        Assert.Equal(steps == 2 ? seed : requests ? first.After : second.After, current.Exploration!.Party.MainSeed);
        Assert.Equal(steps == 2 ? (short)1 : requests ? (short)30000 : (short)(second.Value + 2), current.Story.StepCounter);
        Assert.Equal(requests ? null : (WaitToken?)move.Token, arrival.FieldMoveToken);

        current = Step(definition, current, new AdvanceSimulation(arrival.Token, 60)).Snapshot;
        Assert.Equal(!requests, current.CanWaitAtInput);
        Assert.Equal(requests ? route : null, current.Story.EnteringBattle);
        Assert.False(current.Story.BattleRequest);
        Assert.Equal(new MapPosition(5, 4), current.Exploration!.PlayerEntity.Position);
    }
}
