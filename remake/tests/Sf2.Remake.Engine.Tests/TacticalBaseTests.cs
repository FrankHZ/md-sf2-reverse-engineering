using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay.Sf2;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class TacticalBaseTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void JoinedForceControlsSeatsWhileResourcesAndReserveActionsSurvive(bool secondFormation)
    {
        var basis = EngineTestContent.Admitted();
        var actor = basis.Start.Actors[0];
        var party = basis.Start.WithResources(Enumerable.Range(0, 5).Select(member => actor with
            { Actor = new("ally-" + member), Hp = member == 3 ? (ushort)0 : (ushort)5 }), 50);
        var ambient = new EntityActionProgram([new WaitEntityTicks(7), new JumpEntityAction(0)]);
        var residents = Enumerable.Range(1, 4).Select(member => new ExplorationEntityDefinition(new("entity-" + member),
            new(member, 4), 0, 32, Sprite: member, Actions: ambient)).ToArray();
        var map = new ExplorationMapDefinition(new("headquarters"), new(new ushort[4096]), new([new(0, 0, 63, 63)]), residents, [],
            population: new(5, 128, 0, [], [new(1, 80, null, null), new(2, 81, null, null), new(3, 82, null, null)]));
        int[] flags = secondFormation ? [0, 1, 2, 3, 32, 34, 35, 36] : [0, 1, 2, 3, 32, 33, 35, 36];
        var world = MapTransfer.Build(map, new("entity-0"), new(10, 10), 1, 32, party, flags);
        var result = TacticalBase.Initialize(world, flags, new(5, 0, 32, 3), new([new(8, 8), new(9, 8)], 190), 10);
        Assert.Same(party, result.Party);
        Assert.Equal(new MapPosition(10, 10), result.PlayerEntity.Position);
        Assert.Equal(new MapPosition(8, 8), result.Entities[new(secondFormation ? "entity-2" : "entity-1")].Position);
        Assert.Equal(new MapPosition(9, 8), result.Entities[new("entity-3")].Position);
        Assert.Equal(190, result.Entities[new("entity-3")].Sprite);
        Assert.Equal(world.Entities[new("entity-3")].Motion.FlagsA, result.Entities[new("entity-3")].Motion.FlagsA);
        Assert.Null(result.Entities[new("entity-3")].Actions);
        Assert.Null(result.Entities[new("entity-3")].ActionSource);
        var reserve = result.Entities[new(secondFormation ? "entity-1" : "entity-2")];
        Assert.Same(ambient, reserve.Actions);
        Assert.Equal(new MapPosition(secondFormation ? 1 : 2, 4), reserve.Position);
        Assert.False(result.Entities[new("entity-4")].Visible);
        Assert.Null(result.Entities[new("entity-4")].Actions);
        Assert.Null(result.Entities[new("entity-4")].ActionSource);
        Assert.Equal(world.Aliases, result.Aliases);
        Assert.All(result.AllEntities, entity => Assert.Null(entity.Follower));
    }

    [Fact]
    public void LegacyCastleAnchorAndLaterReturnRecipeRemainDistinct()
    {
        var (basis, _) = OpeningRestoreTests.Fixture();
        var map = new ExplorationMapDefinition(new("map-7"), new(new ushort[4096]), new([new(0, 0, 31, 31)]), [], []);
        var definition = new ScenarioDefinition(basis.Package, basis.Encounters.Values, exploration: new([map], []));
        var policy = new Sf2OpeningRestore();
        var anchor = new FieldReturnAnchor(map.Map, new(19, 3), 3);
        Assert.Equal(new MapPosition(11, 7), policy.Select(definition, anchor, [707], null, "new-granseal-castle").Anchor.Position);
        Assert.Equal(anchor, policy.Select(definition, anchor, [707, 802], null, "new-granseal-return").Anchor);
        Assert.Throws<BattleRuleException>(() => policy.Select(definition, anchor, [701, 702], null));
        Assert.Throws<BattleRuleException>(() => policy.Select(definition, anchor with { Position = new(40, 40) }, [802], null, "new-granseal-return"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OptionalMemberNameTracksDefeatAndUnnamedReplacementClearsIt(bool dead)
    {
        var session = ExplorationTextWaitTests.StartFieldText("A{W1}", speed: 3);
        var (basis, save) = OpeningRestoreTests.Fixture(joined: true);
        var baseline = Assert.IsType<SessionStarted>(GameSession.Restore(basis, save, RuleCompositions.Sf2())).Session.Current;
        var party = baseline.Exploration!.Party;
        party = party.WithResources(party.Actors.Select(actor => actor.Actor.Value == "ally-1" ? actor with { Hp = dead ? (ushort)0 : (ushort)5 } : actor), party.Gold);
        var before = session.Current;
        var current = new SessionSnapshot(before.SessionId, before.Revision, before.ObservationSequence,
            new ActiveExploration(before.Exploration!.WithParty(party)), before.Story, before.StopReason);
        var definition = new ScenarioDefinition(basis.Package, basis.Encounters.Values, exploration: session.Definition.Exploration);
        var text = new ShowText(TextDisplayMode.Single, new("ferryman"), ExplicitWindows: true, TextId: 100, DisplayMemberName: 1);
        var named = ExplorationTextRunner.Begin(definition.Exploration!, current, text, new(900), definition);
        var window = Assert.IsType<OpenTextWindow>(named.TextWindow);
        Assert.Equal(1, window.DisplayMemberName);
        Assert.Equal(dead, window.DefeatedName);
        var replaced = ExplorationTextRunner.Begin(definition.Exploration!, current.WithStory(named), text with { DisplayMemberName = null }, new(901), definition);
        Assert.Null(Assert.IsType<OpenTextWindow>(replaced.TextWindow).DisplayMemberName);
        Assert.False(Assert.IsType<OpenTextWindow>(replaced.TextWindow).DefeatedName);
    }
    [Theory]
    [InlineData(13, 142)]
    [InlineData(119, 143)]
    public void SharedSearchReceiptRefusesFullPacksThenSurvivesAnotherMap(int item, int receipt)
    {
        // Two marked authored locations test shared custody, not natural source reach.
        var source = FieldInventoryTests.Session().Definition;
        var battle = source.Encounters.Values.Single();
        var actors = battle.Deployments.Where(row => row.Faction == BattleFaction.Ally).ToArray();
        var words = new ushort[4096]; words[66] = 0xDC00;
        var search = new FieldSearchDefinition([], [new(new(2, 1), receipt, (ushort)item, null)], [], 0xD801, 0xD802);
        var maps = new[] { "first", "second" }.Select(id => new ExplorationMapDefinition(new(id), new(words),
            new([new(0, 0, 63, 63)]), [], [], search: search)).ToArray();
        var definition = new ScenarioDefinition("shared-search", [battle], exploration: new(maps, [],
            new[] { 408, 409, 410, 412, 423 }.Select(id => new KeyValuePair<int, string>(id, "authored"))))
        { FieldPreparation = new([new(0, "Herb", false, false), new((byte)item, "Gift", false, false)]) };
        var party = new BattleStartInput(battle.Encounter, actors.Select((actor, index) => new BattleActorStartInput(
            actor.Actor, index == 0 ? (ushort)5 : (ushort)0, 0, null, null, null, 0, null, Initialized: true,
            SourceLoadout: new([0, 0, 0, 0], [63, 63, 63, 63]))), 123, 456, 0);
        SessionSnapshot Start(ExplorationMapDefinition map, BattleStartInput carry, IReadOnlyList<int> flags) =>
            Assert.IsType<SessionStarted>(GameSession.Start(definition, new ExplorationStartInput(map.Map,
                new("player"), new(1, 1), 0, 32, flags, carry))).Session.Current;
        SessionResult SearchAt(SessionSnapshot at) => FieldSearch.Submit(definition, at, new Search(), RuleCompositions.Sf2());
        var full = SearchAt(Start(maps[0], party, []));
        Assert.Null(full.Failure);
        Assert.Equal(FieldSearchKind.Full, Assert.IsType<FieldSearchWait>(full.Snapshot.Story.Wait).Result.Kind);
        Assert.DoesNotContain(receipt, full.Snapshot.Story.Flags);
        Assert.Same(party, full.Snapshot.Exploration!.Party);
        var receiver = party.Actors.Last();
        var freed = party.WithResources(party.Actors.Select(actor => actor.Actor == receiver.Actor ? actor with
            { SourceLoadout = new([0, 0, 0, 127], [63, 63, 63, 63]) } : actor), party.Gold);
        var granted = SearchAt(Start(maps[0], freed, full.Snapshot.Story.Flags));
        Assert.Null(granted.Failure);
        var received = Assert.IsType<FieldSearchWait>(granted.Snapshot.Story.Wait).Result;
        Assert.Equal(FieldSearchKind.Item, received.Kind);
        Assert.Equal(receiver.Actor, received.Recipient);
        Assert.Contains(receipt, granted.Snapshot.Story.Flags);
        Assert.Equal(0, granted.Snapshot.Exploration!.Party.Actors.Last().Hp);
        var repeated = SearchAt(Start(maps[1], granted.Snapshot.Exploration.Party, granted.Snapshot.Story.Flags));
        Assert.Null(repeated.Failure);
        Assert.Equal(FieldSearchKind.Empty, Assert.IsType<FieldSearchWait>(repeated.Snapshot.Story.Wait).Result.Kind);
        Assert.Equal(1, repeated.Snapshot.Exploration!.Party.Actors.Sum(actor => actor.SourceLoadout!.Items.Count(word => (word & 127) == item)));
    }

}
