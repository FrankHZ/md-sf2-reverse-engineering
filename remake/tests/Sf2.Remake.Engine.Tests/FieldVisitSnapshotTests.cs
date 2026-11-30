using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Gameplay.Sf2;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class FieldVisitSnapshotTests
{
    private static readonly PalettePair Palette = new(0xEEE, 0x888);
    private static readonly OriginalMapTraversal Traversal = new([new(0, 0, 63, 63)]);
    private static readonly ExplorationViewArea View = new(0, 0, 63, 63, 0, 0, 0, 0, 256, 256, 256, 256, 0, 0, 0, 0, 0);
    private static readonly ExplorationPopulation Population = new(30, 128, 0, []);
    private static readonly EntityRef Player = new("entity-0");

    [Fact]
    public void WalkingOffTheRoofRestoresTheWordsThatWereThereBeforeActivation()
    {
        var words = new ushort[WorkingMapLayout.WordCount];
        words[4 * 64 + 5] = 0x0800;
        words[4 * 64 + 6] = 0x0C00;
        words[8 * 64 + 8] = 0x007;
        words[0] = 0x123;
        words[1] = 0x456;
        var roof = MapBlockRegionMutation.CopyFrom(new(1, 0, 8, 8, 1, 1));
        var map = new ExplorationMapDefinition(new("roof"), new(words), Traversal, [], [],
            onLoad: new("change-ground", 0), basePalette: Palette,
            layoutEvents: new([], [], new([new(new(5, 4), roof)])));
        var session = Start(map, [map],
            [new("change-ground", [new CopyMapLayout(new(0, 0, 8, 8, 1, 1)), new EndProgram()])]);
        var underRoof = Perform(session, session.Current, new Move(ExplorationDirection.East));
        Assert.Equal(new MapPosition(5, 4), underRoof.Exploration!.PlayerEntity.Position);
        Assert.Equal(0x456, underRoof.Exploration.Layout[8, 8]);

        var visit = FieldVisitSnapshot.Capture(underRoof);
        Assert.Throws<BattleRuleException>(() => (visit with { Roof = visit.Roof! with { RecordOrdinal = 2 } })
            .Rebuild(session.Definition.Exploration!, underRoof.Exploration.Party));
        var rebuilt = Rebuild(session, underRoof);
        var exit = new Move(ExplorationDirection.East);
        foreach (var before in new[] { underRoof, rebuilt })
        {
            var after = Perform(session, before, exit);
            Assert.Equal(new MapPosition(6, 4), after.Exploration!.PlayerEntity.Position);
            Assert.Same(MapBlockCopyLifecycleState.Inactive, after.Exploration.RoofState);
            Assert.Equal(0x123, after.Exploration.Layout[8, 8]);
        }
    }

    [Fact]
    public void CurrentKeepsTheReloadedCastAndBindingsWhileFreshTransferAndScrollChangeTheirOwnState()
    {
        var a = new MapId("a");
        var b = new MapId("b");
        var c = new MapId("c");
        var departure = new RaftBerth(b, new(12, 12));
        var changedBerth = new RaftBerth(b, new(11, 11));
        var aWords = new ushort[4096];
        aWords[4 * 64 + 5] = aWords[8 * 64 + 7] = 0x1000;
        var bWords = new ushort[4096];
        bWords[3 * 64 + 2] = 0x1000;
        ExplorationEntityDefinition Loner(int sprite) => new(new("entity-128"), new(10, 10), 0, 32, Sprite: sprite);
        var first = new ExplorationMapDefinition(a, new(aWords), Traversal, [Loner(191)],
            [Warp(5, 4, a, 6, 8, MapLoadMode.Preserve), Warp(7, 8, b, 2, 4, MapLoadMode.Rebuild)],
            onLoad: new("change-cast", 0), population: Population, basePalette: Palette, viewAreas: [View],
            setup: new(new("usual"), [new(new("15"), new("later"))]),
            setups: [new(new("later"), [], [], null, null, Population)]);
        var second = new ExplorationMapDefinition(b, new(bWords), Traversal, [], [],
            setup: new(new("usual"), [new(new("15"), new("later"))]),
            setups: [new(new("later"), [Loner(193)], [Warp(2, 3, c, 2, 5, MapLoadMode.ScrollVertical)],
                new("change-berth", 0), null, Population)],
            population: Population, entryFlags: [new(64, true)], basePalette: Palette, viewAreas: [View]);
        var third = new ExplorationMapDefinition(c, new(new ushort[4096]), Traversal, [], [], basePalette: Palette, viewAreas: [View]);
        StoryProgram[] programs =
        [
            new("change-cast", [new LoadSceneEntities(Population, new(4, 4), 0,
                [Loner(192) with { Actions = new([new IdleEntityAction()]) }]),
                new ParkRaft(departure), new WriteFlag(15, true), new EndProgram()]),
            new("change-berth", [new ParkRaft(changedBerth), new EndProgram()]),
        ];
        var session = Start(first, [first, second, third], programs);
        var loaded = Settle(session, session.Current);
        var current = Perform(session, loaded, new Move(ExplorationDirection.East));
        Assert.Equal(new MapPosition(6, 8), current.Exploration!.PlayerEntity.Position);
        var rebuilt = Rebuild(session, current);
        Assert.Equal(new FieldMapBody(a, new("usual")), rebuilt.Exploration!.Definition.Body);
        var idle = rebuilt.Exploration.Entities[new("entity-128")];
        Assert.Equal(192, idle.Sprite);
        Assert.True(idle.IsScriptIdle);
        var tick = Perform(session, rebuilt, new WaitAtInput());
        Assert.True(tick.Exploration!.Entities[idle.Entity].IsScriptIdle);

        var enter = new Move(ExplorationDirection.East);
        var fresh = Perform(session, current, enter);
        var freshFromRebuild = Perform(session, rebuilt, enter);
        Assert.Equal(b, fresh.Exploration!.Map);
        Assert.Equal(new MapPosition(2, 4), freshFromRebuild.Exploration!.PlayerEntity.Position);
        Assert.Equal(new FieldMapBody(b, new("later")), freshFromRebuild.Exploration.Definition.Body);
        Assert.Equal(193, freshFromRebuild.Exploration.Entities[new("entity-128")].Sprite);

        var visit = FieldVisitSnapshot.Capture(freshFromRebuild);
        Assert.Equal(changedBerth, visit.Berth);
        var restoredFresh = Rebuild(session, freshFromRebuild);
        var raft = restoredFresh.Exploration!.Entities[new("entity-159")];
        Assert.Equal(31, raft.Slot);
        Assert.Equal(departure.Position, raft.Position);

        var north = new Move(ExplorationDirection.North);
        foreach (var before in new[] { fresh, restoredFresh })
        {
            var scrolled = Perform(session, before, north);
            Assert.Equal(c, scrolled.Exploration!.Map);
            Assert.Equal(new MapPosition(2, 5), scrolled.Exploration.PlayerEntity.Position);
            var restoredScroll = Rebuild(session, scrolled);
            var world = restoredScroll.Exploration!;
            Assert.Equal(new MapPopulationSource(new(b, new("later"))), world.PopulationSource);
            Assert.Equal(193, world.Entities[new("entity-128")].Sprite);
            Assert.Equal(0, world.Aliases[new("entity-159")]);
            Assert.DoesNotContain(world.AllEntities, actor => actor.Slot == 31);
            var east = new Move(ExplorationDirection.East);
            var control = Perform(session, scrolled, east);
            var replay = Perform(session, restoredScroll, east);
            Assert.Equal(new MapPosition(3, 5), replay.Exploration!.PlayerEntity.Position);
            Assert.Equal(control.Exploration!.PlayerEntity.Motion, replay.Exploration.PlayerEntity.Motion);
        }
    }

    [Theory]
    [InlineData(MapLoadMode.Preserve)]
    [InlineData(MapLoadMode.Rebuild)]
    [InlineData(MapLoadMode.ScrollHorizontal)]
    public void OnlyWalkingNoScrollEntryRecoversLivingAlliesBeforeLoading(MapLoadMode mode)
    {
        var words = new ushort[4096];
        words[4 * 64 + 5] = 0x1000;
        var destination = new MapId(mode == MapLoadMode.Preserve ? "first" : "second");
        var warp = Warp(5, 4, destination, 8, 4, mode);
        var first = new ExplorationMapDefinition(new("first"), new(words), Traversal, [], [warp],
            basePalette: Palette, viewAreas: [View]);
        var second = new ExplorationMapDefinition(new("second"), new(new ushort[4096]), Traversal, [], [],
            basePalette: Palette, viewAreas: [View]);
        var session = Start(first, [first, second], []);
        var world = session.Current.Exploration!;
        var party = world.Party.WithResources(world.Party.Actors.Select(actor => actor.Actor.Value switch
        {
            "medic-a" => actor with { Hp = 5, Mp = 1, Status = 0x0133 }, // poison/stun, silence and muddle
            "guard-a" => actor with { Hp = 0, Status = 2 },
            _ => actor with { Hp = 1 },
        }), 123);
        words[10 * 64 + 10] = 7;
        world = world.WithParty(party).WithLayout(new(words));
        var before = new SessionSnapshot(session.Current.SessionId, 0, 0, new ActiveExploration(world),
            session.Current.Story.Copy(null, flags: [177, 429], stepCounter: 25000), SessionStopReason.PlayerInput);

        MapTransfer.Validate(session.Definition, before, world, warp, session.Rules);
        Assert.Same(party, before.Exploration!.Party);
        Assert.Equal((ushort)5, party.Actors.Single(row => row.Actor.Value == "medic-a").Hp);
        var moving = Submit(session, before, new Move(ExplorationDirection.East));
        var arrived = Settle(session, moving);
        var after = arrived.Exploration!;
        var medic = after.Party.Actors.Single(row => row.Actor.Value == "medic-a");
        bool recovers = mode != MapLoadMode.ScrollHorizontal;
        Assert.Equal(recovers ? 100 : 5, medic.Hp);
        Assert.Equal(recovers ? 20 : 1, medic.Mp);
        Assert.Equal(recovers ? 3 : 0x0133, medic.Status);
        Assert.Equal(party.Actors.Single(row => row.Actor.Value == "guard-a"),
            after.Party.Actors.Single(row => row.Actor.Value == "guard-a"));
        Assert.Equal(party.Actors.Single(row => row.Actor.Value == "dummy-a"),
            after.Party.Actors.Single(row => row.Actor.Value == "dummy-a"));
        Assert.Equal(party.Gold, after.Party.Gold);
        Assert.Same(party.ItemCustody, after.Party.ItemCustody);
        Assert.Equal(party.MainSeed, after.Party.MainSeed);
        Assert.Equal(party.ThinkingSeed, after.Party.ThinkingSeed);
        Assert.Equal(new[] { 177, 429 }, arrived.Story.Flags);
        Assert.Equal(mode == MapLoadMode.Preserve ? 7 : 0, after.Layout[10, 10]);
        Assert.Equal((short)(recovers ? 4999 : 24999), arrived.Story.StepCounter);
        Assert.Equal(new MapPosition(8, 4), after.PlayerEntity.Position);
        var again = Perform(session, arrived, new Move(ExplorationDirection.East));
        Assert.Equal(new MapPosition(9, 4), again.Exploration!.PlayerEntity.Position);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void QueuedScriptWarpPreservesTheDamagedParty(bool currentMap)
    {
        var first = new ExplorationMapDefinition(new("first"), new(new ushort[4096]), Traversal, [],
            [new(ExplorationEventKind.Step, 5, 4, null, new("queued-warp", 0))],
            basePalette: Palette, viewAreas: [View]);
        var second = new ExplorationMapDefinition(new("second"), new(new ushort[4096]), Traversal, [], [],
            basePalette: Palette, viewAreas: [View]);
        StoryInstruction warp = currentMap ? new QueueCurrentMapWarp(new(8, 4), 0) : new QueueMapWarp(second.Map, new(8, 4), 0);
        var session = Start(first, [first, second], [new("queued-warp", [warp, new EndProgram()])]);
        var party = session.Current.Exploration!.Party;
        party = party.WithResources(party.Actors.Select(actor => actor.Actor.Value == "medic-a"
            ? actor with { Hp = 5, Mp = 1, Status = 0x0133 } : actor), party.Gold);
        var before = new SessionSnapshot(session.Current.SessionId, 0, 0,
            new ActiveExploration(session.Current.Exploration.WithParty(party)), session.Current.Story, SessionStopReason.PlayerInput);
        var after = Perform(session, before, new Move(ExplorationDirection.East));
        Assert.Equal(currentMap ? first.Map : second.Map, after.Exploration!.Map);
        Assert.Equal(new MapPosition(8, 4), after.Exploration.PlayerEntity.Position);
        Assert.Equal(party.Actors, after.Exploration.Party.Actors);
        Assert.Equal(party.Gold, after.Exploration.Party.Gold);
        Assert.Same(party.ItemCustody, after.Exploration.Party.ItemCustody);
        Assert.Equal((ushort)5, after.Exploration.Party.Actors.Single(actor => actor.Actor.Value == "medic-a").Hp);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OrdinaryWarpRecoveryFaultRetainsCommittedMovementWithoutPublishingTransfer(bool invalidResult)
    {
        var words = new ushort[4096];
        words[4 * 64 + 5] = 0x1000;
        var first = new ExplorationMapDefinition(new("first"), new(words), Traversal, [],
            [Warp(5, 4, new("second"), 8, 4, MapLoadMode.Rebuild)], basePalette: Palette, viewAreas: [View]);
        var second = new ExplorationMapDefinition(new("second"), new(new ushort[4096]), Traversal, [], [],
            basePalette: Palette, viewAreas: [View]);
        var basis = Start(first, [first, second], []);
        var party = basis.Current.Exploration!.Party;
        party = party.WithResources(party.Actors.Select(actor => actor.Actor.Value == "medic-a"
            ? actor with { Hp = 5, Mp = 1, Status = 0x0133 } : actor), 123);
        var policy = new FaultyEntryRecovery(invalidResult);
        var rules = new SessionRules("faulty-entry", basis.Rules.Healing, basis.Rules.Physical,
            RuleCompositions.SourceItem(), RuleCompositions.SourceStay(), outcomeReturn: policy);
        var started = Assert.IsType<SessionStarted>(GameSession.Start(basis.Definition,
            new ExplorationStartInput(first.Map, Player, new(4, 4), 0, 32, [], party,
                display: new(1, Palette, Palette, FullFadeVisibility.BaseRestored)), rules));
        Assert.Null(started.Result.Failure);
        var session = started.Session;
        var initial = session.Current;
        var moving = session.Submit(new(initial.SessionId, initial.Revision, null, new Move(ExplorationDirection.East)));
        Assert.Null(moving.Failure);
        Assert.Equal(0, policy.Calls); // Pure admission cannot invoke recovery.
        var result = session.Submit(new(session.Current.SessionId, session.Current.Revision, null,
            new AdvanceSimulation(session.Current.Story.Wait!.Token)));

        Assert.Equal(SessionFailureKind.InvariantFailure, result.Failure!.Kind);
        Assert.Equal("battle-policy-failure", result.Failure.Code);
        Assert.Equal("rules", result.Failure.Field);
        Assert.Equal("faulty-entry-recovery: party-recovery", result.Failure.Message);
        Assert.Equal(SessionStopReason.Faulted, result.StopReason);
        Assert.Equal(1, policy.Calls);
        Assert.Same(result.Snapshot, session.Current);
        Assert.Equal(first.Map, session.Current.Exploration!.Map);
        Assert.Equal(5 * 384, session.Current.Exploration.PlayerEntity.Motion.XDestination);
        Assert.NotEqual(initial.Exploration!.PlayerEntity.Motion, session.Current.Exploration.PlayerEntity.Motion);
        Assert.Equal(party.Actors, session.Current.Exploration.Party.Actors);
        Assert.Equal(party.Gold, session.Current.Exploration.Party.Gold);
        Assert.Same(party.ItemCustody, session.Current.Exploration.Party.ItemCustody);
        Assert.Null(session.Current.Story.Warp);
        Assert.Equal(initial.Story.Display, session.Current.Story.Display);
        Assert.True(session.Current.Revision > moving.Snapshot.Revision);
        Assert.Equal(moving.Snapshot.ObservationSequence + result.Observations.Count, session.Current.ObservationSequence);
        Assert.Contains(result.Observations, row => row.Kind == "simulation-tick");
        Assert.Contains(result.Observations, row => row.Kind == "warp-started"); // Attempt, before Heal.
        Assert.DoesNotContain(result.Observations, row => row.Kind is "full-fade-started" or "map-transferred" or "warp-visible");
    }

    private sealed class FaultyEntryRecovery(bool invalidResult) : IOutcomeReturnPolicy
    {
        private readonly Sf2OutcomeReturnPolicy _source = new();
        public string Identity => "faulty-entry-recovery";
        internal int Calls { get; private set; }
        public bool CanRecover(BattleDeploymentDefinition deployment, BattleActorStartInput actor, bool all) =>
            _source.CanRecover(deployment, actor, all);
        public OutcomeStart Start(ScenarioDefinition definition, EngineBattleState battle, StoryState story,
            BattleOutcomeKind kind, BattleStartInput party) => _source.Start(definition, battle, story, kind, party);
        public OutcomeFinish Finish(ScenarioDefinition definition, StoryState story, BattleStartInput party) =>
            _source.Finish(definition, story, party);
        public BattleStartInput Heal(ScenarioDefinition definition, BattleStartInput party, bool all, bool sourceEntry)
        {
            Calls++;
            if (!invalidResult) throw new InvalidOperationException("private policy detail");
            var healed = _source.Heal(definition, party, all, sourceEntry);
            return healed.WithResources(healed.Actors, 0); // Recovery cannot change gold.
        }
    }

    private static ExplorationEvent Warp(int x, int y, MapId map, int dx, int dy, MapLoadMode mode) =>
        new(ExplorationEventKind.Warp, x, y, null, null, map, new(dx, dy), LoadMode: mode, RequiredMarker: 0x1000);

    private static GameSession Start(ExplorationMapDefinition map, ExplorationMapDefinition[] maps, StoryProgram[] programs)
    {
        var basis = EngineTestContent.Start("harbor-arrival");
        var definition = new ScenarioDefinition("field-visit", basis.Definition.Encounters.Values, exploration: new(maps, programs));
        var start = new ExplorationStartInput(map.Map, Player, new(4, 4), 0, 32, [], basis.Current.Exploration!.Party,
            display: new(1, Palette, Palette, FullFadeVisibility.BaseRestored));
        var started = Assert.IsType<SessionStarted>(GameSession.Start(definition, start));
        Assert.Null(started.Result.Failure);
        return started.Session;
    }

    // Supply equivalent story controls to exercise this slice's physical reconstruction.
    internal static SessionSnapshot Rebuild(GameSession session, SessionSnapshot before)
    {
        var visit = FieldVisitSnapshot.Capture(before);
        var field = visit.Rebuild(session.Definition.Exploration!, before.Exploration!.Party);
        return new(Guid.NewGuid(), 0, before.ObservationSequence, new ActiveExploration(field),
            before.Story, SessionStopReason.PlayerInput);
    }

    internal static SessionSnapshot Perform(GameSession session, SessionSnapshot before, SessionCommand command) =>
        Settle(session, Submit(session, before, command));

    internal static SessionSnapshot Settle(GameSession session, SessionSnapshot current)
    {
        for (int i = 0; i < 400 && !current.CanWaitAtInput; i++)
        {
            SessionCommand command = current.Story.Wait switch
            {
                EntitySetSpriteWait => Ready(current.Exploration!.AllEntities.First(actor => actor.WaitingForSprite)),
                EntitySpriteWait sprite => new EntitySpriteReady(sprite.Slot, sprite.Request),
                FullFadeWait { LogicalDone: true } fade => new CompletePresentation(fade.Token, fade.Kind),
                PresentationWait wait => new CompletePresentation(wait.Token, wait.Cue.Kind),
                var wait => new AdvanceSimulation(wait?.Token),
            };
            current = Submit(session, current, command);
        }
        Assert.True(current.CanWaitAtInput, current.Story.Wait?.ToString());
        return current;
    }

    private static EntitySpriteReady Ready(ExplorationEntity actor) => new(actor.Slot, actor.SpriteRequest);

    private static SessionSnapshot Submit(GameSession session, SessionSnapshot current, SessionCommand command)
    {
        var result = ExplorationDispatcher.Submit(session.Definition, current, command, session.Rules);
        Assert.Null(result.Failure);
        return result.Snapshot;
    }
}
