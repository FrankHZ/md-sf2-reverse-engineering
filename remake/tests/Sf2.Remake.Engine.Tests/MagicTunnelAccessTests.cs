using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class MagicTunnelAccessTests
{
    internal static (ExplorationReadAccepted World, DisplayCatalog Catalog) ReadTunnel(string variable) =>
        Battle42OutcomeTests.ReadWorld(variable, Environment.GetEnvironmentVariable(variable + "_CATALOG"));

    private const string Bundle = "SF2_PRIVATE_MAGIC_TUNNEL";
    private static readonly Lazy<ExplorationReadAccepted> Candidate =
        new(() => ReadTunnel(Bundle).World);
    private static readonly MapId Tunnel = new("map-63");
    private static readonly EntityRef Resident = new("entity-29");
    internal static readonly int[] NorthFlags = [0, 7, 32, 39, 65, 67, 70, 71, 76, 80, 488, 515, 534, 537, 538, 910, 999];

    [PrivateInputFact(Bundle)]
    public void EndingAloneInstallsTheUneditedBonusCropWithEitherSetup()
    {
        BonusBattleJourneyTests.ExerciseDirectFarewell(Candidate.Value, joined: false);
        BonusBattleJourneyTests.ExerciseDirectFarewell(Candidate.Value, joined: true);
    }

    [PrivateInputFact(Bundle)]
    public void BothSetupsNeedCompleteBindingsAndExistingBattlesStillInterceptReturns()
    {
        var world = Candidate.Value;
        var exploration = world.Definition.Exploration!;
        var map = exploration.Maps[Tunnel];
        var other = map.Setups.Values.Single();
        var pipe = exploration.Maps.Values.SingleOrDefault(m => m.SceneOnly);
        List<ExplorationSetupDefinition[]> incomplete =
        [
            [], [other with { OnLoad = null }], [other with { Events = other.Events.Skip(1).ToArray() }],
            [other with { Events = other.Events.Where(e => e.X != 8 || e.Y != 7).ToArray() }],
            [other with { Events = other.Events.Select(e => e is { X: 13, Y: 42 } ? e with
                { Kind = ExplorationEventKind.SourceZone, SourceInit = null, Unavailable = null } : e).ToArray() }],
            [other with { Events = other.Events.Select(e => e is { X: 10, Y: 21 } ? e with
                { Kind = ExplorationEventKind.SourceZone, SourceInit = pipe is null ? other.Events[^1].SourceInit : null, Unavailable = null } : e).ToArray() }]
        ];
        if (other.Events[4].Kind == ExplorationEventKind.UseItem)
        {
            var use = other.Events[4];
            foreach (var broken in new[] { use with { RequiresPartyItem = false }, use with { RequiredFlag = null },
                use with { RequiredFlagValue = true }, use with { ItemFacing = null }, use with { Item = 116 },
                use with { X = 20 }, use with { Program = other.Events[5].Program } })
                incomplete.Add([other with { Events = other.Events.Select(e => e == use ? broken : e).ToArray() }]);
            incomplete.Add([other with { Events = other.Events.Where(e => e != use).ToArray() }]);
            incomplete.Add([other with { Events = other.Events.Select(e => e == other.Events[5]
                ? e with { Unavailable = "Unavailable" } : e).ToArray() }]);
        }
        foreach (var setups in incomplete)
        {
            var partial = new ExplorationMapDefinition(Tunnel, map.Layout, map.Traversal, map.Entities, map.Events,
                map.OnLoad, map.Battle, setup: map.Setup, population: map.Population, layoutEvents: map.LayoutEvents,
                entryFlags: map.EntryFlags, basePalette: map.BasePalette, setups: setups);
            Assert.Equal("bonus-field-binding", Assert.Throws<ScenarioJson.AdmissionIssue>(() =>
                ExplorationPopulationReader.BindBonusField(partial, exploration.Programs.Values, pipe)).Failure.Code);
        }
        foreach (int flag in new[] { 402, 403, 404, 406, 438, 439, 415 })
        {
            var s = StartAt(world, 63, new(37, 57), [.. NorthFlags, flag], 1, 56);
            var warp = map.Events.Single(e => e.DestinationMap?.Value == (flag == 415 ? "map-50" : "map-66"));
            var next = MapTransfer.BeginWarp(s.Definition, s.Current, warp, [], s.Rules);
            Assert.Equal(flag, next.Story.EnteringBattle?.UnlockedFlag);
            Assert.Same(s.Current.Exploration, next.Exploration);
        }
    }

    [PrivateInputFact(Bundle, "SF2_PRIVATE_MAGIC_TUNNEL_BOARD")]
    public void OldBoardStillRejectsStartsTransfersVisitsAndPopulationReferences()
    {
        // Retain only a detached record while the predecessor's media is loaded.
        static SaveRecord TunnelRecord()
        {
            var world = ReadTunnel(Bundle).World;
            var visit = ColdRestore(StartAt(world, 63, new(37, 57), NorthFlags, 1, 56));
            var capture = visit.CaptureFieldSnapshot(visit.Current.SessionId, visit.Current.Revision);
            Assert.Null(capture.Error);
            return OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(
                new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, capture.Data!)), 1);
        }
        var saved = TunnelRecord();
        var old = Battle42OutcomeTests.ReadWorld("SF2_PRIVATE_MAGIC_TUNNEL_BOARD",
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")).World;
        var s = StartAt(old, 66, new(40, 8), NorthFlags, 1, 56);
        Assert.Equal("board-only-map", Assert.IsType<SessionStartFailed>(GameSession.Start(old.Definition,
            new ExplorationStartInput(Tunnel, new("entity-0"), new(37, 57), 1, 32, NorthFlags, old.Start.Party))).Failure.Code);
        Assert.Equal("board-only-map", Assert.Throws<BattleRuleException>(() => MapTransfer.Apply(old.Definition,
            s.Current, Tunnel, new(37, 57), 1, MapLoadMode.Rebuild, s.Current.Story, [], s.Rules)).Code);
        var scroll = new ExplorationEvent(ExplorationEventKind.Warp, 40, 7, null, null, Tunnel, new(37, 0),
            LoadMode: MapLoadMode.ScrollHorizontal, RetainDestinationY: true);
        Assert.Equal("board-only-map", Assert.Throws<BattleRuleException>(() =>
            MapTransfer.Validate(old.Definition, s.Current, s.Current.Exploration!, scroll, s.Rules)).Code);
        Assert.Equal("board-only-map", Assert.IsType<SessionStartFailed>(
            SaveRecordRestore.Restore(s.Definition, saved, s.Rules)).Failure.Code);
        var board = old.Definition.Exploration!.Maps[Tunnel];
        var references = new FieldVisitBindings(new([board], [new("reload", [new ReloadDefaultEntities(Tunnel)])]), NorthFlags);
        Assert.Equal("board-only-map", Assert.Throws<BattleRuleException>(() =>
            references.Population(new MapPopulationSource(board.Body))).Code);
        Assert.Equal("board-only-map", Assert.Throws<BattleRuleException>(() =>
            references.Population(new ProgramPopulationSource(new("reload", 0)))).Code);
        BonusBattleJourneyTests.ExerciseDirectFarewell(old, boardOnly: true);
    }

    internal static void Step(GameSession s, ExplorationDirection direction, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            Accept(s, new Move(direction));
            Complete(s);
        }
    }

    internal static ExplorationState At(GameSession s, int id, int x, int y, byte facing)
    {
        var field = s.Current.Exploration!;
        Assert.Equal((new MapId($"map-{id}"), new MapPosition(x, y), facing),
            (field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        Assert.True(s.Current.CanWaitAtInput);
        Assert.Equal(FullFadeVisibility.BaseRestored, s.Current.Story.Display!.Visibility);
        Assert.NotNull(s.Current.Story.Music);
        Assert.Equal(new MapId("map-56"), s.Current.Story.EgressMap);
        Assert.DoesNotContain(400, s.Current.Story.Flags);
        return field;
    }

    private static void Stop(GameSession s, ExplorationDirection direction)
    {
        var before = s.Current.Exploration!.PlayerEntity.Position;
        var wait = Assert.IsType<FieldSearchWait>(Accept(s, new Move(direction)).Snapshot.Story.Wait);
        Assert.Equal(FieldSearchKind.Unavailable, wait.Result.Kind);
        Accept(s, new Acknowledge(wait.Token));
        Assert.Equal(before, s.Current.Exploration!.PlayerEntity.Position);
        Assert.True(s.Current.CanWaitAtInput);
    }

    [PrivateInputFact(Bundle)]
    public void NorthernVisitKeepsItsWorkingStateAcrossBothCurrentWarpsAndRestoresBeforeExit()
    {
        foreach (bool joined in new[] { false, true })
        {
            var s = StartAt(Candidate.Value, 66, new(40, 8), [.. NorthFlags, .. joined ? new[] { 29 } : []], 1, 56);
            var party = s.Current.Exploration!.Party;
            Step(s, North);
            var field = At(s, 63, 37, 57, 1);
            Assert.Equal(joined ? "ms-map63-flag29" : "ms-map63", field.Definition.Body.Setup!.Value);
            Assert.Equal(!joined, field.AllEntities.Any(e => e.Entity == Resident && e.Origin is ResidentEntityOrigin));
            if (!joined) Assert.Equal(176, field.Entities[Resident].Sprite);
            Assert.Equal(party.Gold, field.Party.Gold);
            Assert.Same(party.ItemCustody, field.Party.ItemCustody);
            Assert.Equal(party.ActiveAllies, field.Party.ActiveAllies);
            s = ColdRestore(s);
            var saved = SettledFieldSnapshotTests.Capture(s.Definition, s.Current);
            // Seed a distinguishable working cell away from the route, without simulating a bridge.
            ushort original = field.Layout[0, 0];
            var changed = saved with
            {
                Registers = saved.Registers with { Flags = saved.Registers.Flags.Append(256).Order().ToArray() },
                Visit = saved.Visit with
                {
                    Layout = [new(0, (ushort)(original ^ 1))],
                    Actors = saved.Visit.Actors.Select(a => a.Entity == Resident ? a with { Sprite = 29 } : a).ToArray()
                }
            };
            s = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(s.Definition,
                new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, new FieldSnapshotData(changed)), s.Rules)).Session;
            // Restore does not replay init. CURRENT does.
            if (!joined) Assert.Equal(29, s.Current.Exploration!.Entities[Resident].Sprite);
            var population = s.Current.Exploration!.Population;
            Step(s, North, 17);
            Assert.Same(population, At(s, 63, 17, 2, 2).Population);
            if (!joined) Assert.Equal(176, s.Current.Exploration!.Entities[Resident].Sprite);
            Step(s, West, 9);
            if (!s.Definition.Exploration!.Maps.ContainsKey(new("map-64"))) Stop(s, South);
            Step(s, East, 9);
            Assert.Same(population, At(s, 63, 37, 40, 3).Population);
            Assert.Contains(256, s.Current.Story.Flags);
            Assert.Equal(original ^ 1, s.Current.Exploration!.Layout[0, 0]);
            Step(s, South, 18);
            At(s, 66, 40, 8, 3);
            Assert.DoesNotContain(256, s.Current.Story.Flags);
            Step(s, North);
            Assert.Equal(original, At(s, 63, 37, 57, 1).Layout[0, 0]);
            Step(s, South);
            Step(s, West);
            At(s, 66, 39, 8, 2);
        }
    }

    [PrivateInputFact(Bundle)]
    public void SouthernDoorNeedsTheGateCopyAndTheReturnDoesNotBounce()
    {
        var north = StartAt(Candidate.Value, 66, new(40, 8), [0, 32, 80], 1, 56);
        Step(north, North);
        At(north, 63, 37, 57, 1);
        var shut = StartAt(Candidate.Value, 50, new(27, 7), [0, 32, 80, 515], 1, 56);
        Step(shut, North);
        Assert.Equal(new MapPosition(27, 7), shut.Current.Exploration!.PlayerEntity.Position);
        var s = StartAt(Candidate.Value, 50, new(27, 7), NorthFlags, 1, 56);
        Step(s, North, 4);
        At(s, 63, 8, 51, 0);
        Step(s, East, 6);
        Stop(s, East);
        Step(s, West, 6);
        At(s, 50, 27, 3, 3);
        Step(s, South);
        At(s, 50, 27, 4, 3);
    }

    [PrivateInputFact(Bundle)]
    public void ControlledTalkBeyondThePipeDoesNotRecruit()
    {
        var s = StartAt(Candidate.Value, 63, new(21, 26), NorthFlags, 1, 56);
        var party = s.Current.Exploration!.Party;
        var wait = Assert.IsType<FieldSearchWait>(Accept(s, new Interact(Resident)).Snapshot.Story.Wait);
        Assert.Equal(FieldSearchKind.Unavailable, wait.Result.Kind);
        Accept(s, new Acknowledge(wait.Token));
        Assert.True(s.Current.CanWaitAtInput);
        Assert.DoesNotContain(29, s.Current.Story.Flags);
        var after = s.Current.Exploration!.Party;
        Assert.Equal(party.ActiveAllies, after.ActiveAllies);
        Assert.Equal(party.Actors, after.Actors);
        Assert.Same(party.ItemCustody, after.ItemCustody);

        var holder = new ActorRef("ally-7");
        var world = Candidate.Value;
        var actors = party.Actors.Select(a => a.Actor == holder
            ? FieldInventory.WithLoadout(a, new([117, 127, 127, 127], a.SourceLoadout!.Spells)) : a);
        var start = new ExplorationStartInput(Tunnel, new("entity-0"), new(21, 26), 1, 32,
            NorthFlags, party.WithResources(actors, 60));
        var old = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
        Complete(old);
        Assert.Null(Assert.Single(old.QueryFieldActions(holder).Items).Use);
        var before = old.Current;
        Assert.Equal("field-item-effect-unsupported", Send(old, new FieldUseItem(holder, 0, 117)).Failure?.Code);
        Assert.Same(before, old.Current);
    }

    [PrivateInputFact(Bundle)]
    public void UnsupportedBonusDoesNotConsumeTheNorthMoveOrPermitAFieldRestore()
    {
        var world = Candidate.Value;
        var s = StartAt(world, 66, new(40, 8), [.. NorthFlags, 400, 500], 1, 56);
        var before = s.Current;
        Assert.Equal("unsupported-field-bonus", Assert.IsType<SessionStartFailed>(GameSession.Start(world.Definition,
            new ExplorationStartInput(Tunnel, new("entity-0"), new(37, 57), 1, 32, [.. NorthFlags, 400], world.Start.Party))).Failure.Code);
        Assert.Equal("unsupported-field-bonus", Send(s, new Move(North)).Failure?.Code);
        Assert.Same(before, s.Current);
        Assert.Equal(SessionStopReason.PlayerInput, s.Current.StopReason);
        Assert.Equal(before.Revision, s.Current.Revision);
        Assert.Same(before.Exploration, s.Current.Exploration);
        Step(s, West);
        Assert.Equal(new MapPosition(39, 8), s.Current.Exploration!.PlayerEntity.Position);
        var visit = ColdRestore(StartAt(world, 63, new(37, 57), NorthFlags, 1, 56));
        var saved = SettledFieldSnapshotTests.Capture(visit.Definition, visit.Current);
        var invalid = saved with { Registers = saved.Registers with { Flags = [.. NorthFlags, 400, 500] } };
        Assert.Equal("unsupported-field-bonus", Assert.Throws<BattleRuleException>(() =>
            invalid.Build(visit.Definition, visit.Rules)).Code);
    }
}
