using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class OverworldAngelWingTests
{
    private static readonly ActorRef Holder = new("ally-0");
    private static readonly MapId Field = new("map-67"), Church = new("map-3");

    [Theory]
    [InlineData(2)]
    [InlineData(0)]
    public void TargetlessWingPaysOnlyTheSelectedSlotThroughReturnAndRestore(byte mp)
    {
        var session = Start(mp);
        var before = session.Current;
        var choices = session.QueryFieldActions(Holder);
        Assert.Empty(choices.Spells);
        var selected = choices.Items.Single(row => row.Slot == 1);
        Assert.Equal(FieldRecoveryEffect.Egress, selected.Use);
        Assert.Equal((ushort)4, selected.Word);
        Assert.Same(before, session.Current);

        var use = new FieldUseItem(Holder, selected.Slot, selected.Word);
        var paid = Accept(session, use);
        Assert.Single(paid.Observations, row => row.Kind == "field-egress-paid");
        Assert.Equal(Field, session.Current.Exploration!.Map);
        Assert.Equal(mp, Member(session).Mp);
        AssertPaidPack(session);
        Assert.Equal("stale-input", session.Submit(new(before.SessionId, before.Revision, null, use)).Failure!.Code);
        Assert.NotNull(Send(session, use).Failure);
        AssertPaidPack(session);

        var sound = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Assert.Equal(PresentationCueKind.Sound, sound.Cue.Kind);
        Accept(session, new CompletePresentation(sound.Token, sound.Cue.Kind));
        var flash = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Assert.Equal(PresentationCueKind.FlashWhite, flash.Cue.Kind);
        Assert.Equal(mp, Member(session).Mp);
        Accept(session, new CompletePresentation(flash.Token, flash.Cue.Kind));
        Assert.NotNull(Send(session, new CompletePresentation(flash.Token, flash.Cue.Kind)).Failure);
        FieldEgressTests.Settle(session);

        Assert.Equal(Church, session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(32, 13), session.Current.Exploration.PlayerEntity.Position);
        Assert.Equal(1, session.Current.Exploration.PlayerEntity.Motion.Facing);
        Assert.Equal((byte)8, Member(session).Mp);
        Assert.Equal(before.Exploration!.Party.Gold, session.Current.Exploration.Party.Gold);
        Assert.Same(before.Exploration.Party.ItemCustody, session.Current.Exploration.Party.ItemCustody);
        AssertPaidPack(session);

        var capture = session.CaptureFieldSnapshot(session.Current.SessionId, session.Current.Revision);
        Assert.Null(capture.Error);
        var record = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(
            new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, capture.Data!)), 1);
        var restored = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(session.Definition, record, session.Rules)).Session;
        FieldEgressTests.Settle(restored);
        Assert.Equal(Church, restored.Current.Story.EgressMap);
        AssertPaidPack(restored);
        Accept(restored, new Move(ExplorationDirection.West));
        FieldEgressTests.Settle(restored);
        Assert.Equal(new MapPosition(31, 13), restored.Current.Exploration!.PlayerEntity.Position);
    }

    [Fact]
    public void RefusedSelectionAndRoutePreserveCustody()
    {
        var field = Start(2, word: 260);
        Reject(field, new(Holder, 4, 4), "field-item-slot");
        Reject(field, new(Holder, 1, 0), "field-stale-item");
        Reject(field, new(Holder, 0, 4, Holder), "field-egress-target");
        Reject(field, new(Holder, 1, 260), "field-item-effect-unsupported");
        Reject(Start(2, raftUnlocked: true, admitBerth: false), new(Holder, 1, 4), "field-egress-raft-berth");
        Reject(Start(2, "map-0"), new(Holder, 1, 4), "egress-map");
        Reject(Start(2, earthquake: true, blockedEarthquakeLanding: true), new(Holder, 1, 4), "map-entry-position");
    }

    [Theory]
    [InlineData("map-57", false, false, "map-3", 56, 3, 3, false)]
    [InlineData("map-57", true, false, "map-57", 1, 1, 1, true)]
    [InlineData("map-3", true, true, "map-4", 32, 13, 1, true)]
    [InlineData("map-57", true, true, "map-57", 1, 1, 1, true)]
    public void ReturnResolvesFallbackAndMapSubstitutionBeforeRebuilding(
        string live, bool recorded, bool earthquake, string destination, int x, int y, byte facing, bool resetsRaft)
    {
        var session = Start(2, live, raftUnlocked: true, recorded: recorded, earthquake: earthquake);
        var oldBerth = session.Current.Story.Raft;
        Assert.Equal(new RaftBerth(new("map-69"), new(28, 55)), oldBerth);
        var paid = Accept(session, new FieldUseItem(Holder, 1, 4));
        Assert.Single(paid.Observations, row => row.Kind == "field-egress-paid");
        Assert.Equal((byte)2, Member(session).Mp);
        Assert.Equal(oldBerth, session.Current.Story.Raft);
        FieldEgressTests.Settle(session);

        var field = session.Current.Exploration!;
        Assert.Equal(new MapId(destination), field.Map);
        Assert.Equal(new MapPosition(x, y), field.PlayerEntity.Position);
        Assert.Equal(facing, field.PlayerEntity.Motion.Facing);
        Assert.Equal(FieldTravelMode.Walking, field.TravelMode);
        Assert.Equal(new MapId(live), session.Current.Story.EgressMap);
        Assert.Equal(earthquake, session.Current.Story.Flags.Contains(640));
        Assert.Equal(resetsRaft ? new RaftBerth(new("map-69"), new(42, 15)) : oldBerth, session.Current.Story.Raft);
        AssertPaidPack(session);
    }

    [Theory]
    [InlineData(FieldTravelMode.Raft)]
    [InlineData(FieldTravelMode.Caravan)]
    public void MountedUseKeepsTheOldModeThroughPaymentAndRebuildsWalking(FieldTravelMode travel)
    {
        var session = Start(2, raftUnlocked: true, initialTravel: travel);
        Assert.Equal(travel, session.Current.Exploration!.TravelMode);
        var before = session.Current;
        var paid = Accept(session, new FieldUseItem(Holder, 1, 4));
        Assert.Single(paid.Observations, row => row.Kind == "field-egress-paid");
        Assert.Equal(travel, session.Current.Exploration!.TravelMode);
        Assert.Equal(before.Story.Raft, session.Current.Story.Raft);
        Assert.Equal((byte)2, Member(session).Mp);
        AssertPaidPack(session);
        FieldEgressTests.Settle(session);

        Assert.Equal(Church, session.Current.Exploration!.Map);
        Assert.Equal(FieldTravelMode.Walking, session.Current.Exploration.TravelMode);
        Assert.Equal(new RaftBerth(new("map-69"), new(42, 15)), session.Current.Story.Raft);
        Accept(session, new Move(ExplorationDirection.West));
        FieldEgressTests.Settle(session);
        Assert.Equal(new MapPosition(31, 13), session.Current.Exploration.PlayerEntity.Position);
        AssertPaidPack(session);
    }

    [Fact]
    public void IndoorUseKeepsTheWingAndTheCurrentParty()
    {
        var session = Start(2, indoors: true);
        var before = session.Current;
        Assert.Equal(FieldRecoveryEffect.NoEffect, session.QueryFieldActions(Holder).Items.Single(row => row.Slot == 1).Use);
        var result = Accept(session, new FieldUseItem(Holder, 1, 4));
        Assert.Contains(result.Observations, row => row.Kind == "field-no-effect");
        Assert.Same(before.Exploration!.Party, session.Current.Exploration!.Party);
    }

    private static void Reject(GameSession session, FieldUseItem command, string code)
    {
        var before = session.Current;
        var result = Send(session, command);
        Assert.Equal(code, result.Failure!.Code);
        Assert.Empty(result.Observations);
        Assert.Same(before, session.Current);
    }

    private static BattleActorStartInput Member(GameSession session) =>
        session.Current.Exploration!.Party.Actors.Single(actor => actor.Actor == Holder);

    private static void AssertPaidPack(GameSession session)
    {
        var member = Member(session);
        Assert.Equal(new ushort[] { 4, 0, 0, 127 }, member.SourceLoadout!.Items);
        Assert.Same(member.SourceLoadout, member.Progress!.SourceLoadout);
    }

    private static GameSession Start(byte mp, string live = "map-3", ushort word = 4, bool indoors = false,
        bool raftUnlocked = false, bool admitBerth = true, bool recorded = true, bool earthquake = false,
        bool blockedEarthquakeLanding = false, FieldTravelMode initialTravel = FieldTravelMode.Walking)
    {
        var (basis, start) = OpeningFixture.Create();
        var world = basis.Exploration!;
        var visuals = world.Visuals!;
        var audio = visuals.Audio.ToDictionary();
        audio.Add("cast", new(77, 0, 44100, 1, [], "", null, null));
        var palette = world.Maps[Church].BasePalette;
        var area = world.Maps[Church].Traversal;
        var words = new ushort[WorkingMapLayout.WordCount];
        if (blockedEarthquakeLanding) words[13 * 64 + 32] = 0xC000;
        var maps = world.Maps.Values.Append(new(new("map-4"), new(words), area, [], [], basePalette: palette, viewAreas: world.Maps[Church].ViewAreas));
        if (admitBerth)
            maps = maps.Append(new(new("map-69"), world.Maps[Church].Layout, area, [], [], basePalette: palette));
        var mapVisuals = visuals.Maps.ToDictionary();
        mapVisuals.Add(new("map-4"), visuals.Maps[Church] with { Map = new("map-4") });
        const string controlledTravel = "controlled-travel";
        List<StoryInstruction> instructions = [];
        if (raftUnlocked && admitBerth) instructions.Add(new ParkRaft(new(new("map-69"), new(28, 55))));
        instructions.Add(new SetFieldTravelMode(initialTravel));
        instructions.Add(new EndProgram());
        var programs = world.Programs.Values.Append(new StoryProgram(controlledTravel, instructions));
        var (bound, egress) = PrivateFieldEgress.Bind(new(maps, programs,
            provenance: world.Provenance, partyFlags: world.PartyFlags, visuals: visuals with { Audio = audio, Maps = mapVisuals }));
        var definition = new ScenarioDefinition(basis.Package, basis.Encounters.Values, exploration: bound)
        {
            SaveRecipeRevision = basis.SaveRecipeRevision,
            FieldPreparation = new([new(4, "Angel Wing", false, false), new(0, "Herb", false, false)],
                mapEffects: [new(4, FieldRecoveryEffect.Egress, [Field]), new(4, FieldRecoveryEffect.NoEffect, [Church])],
                egress: egress),
        };
        var pack = new BattleSourceLoadout([4, word, 0, 0], [63, 63, 63, 63]);
        var party = start.Party.WithResources(start.Party.Actors.Select(actor => actor.Actor == Holder
            ? actor with { Mp = mp, SourceLoadout = pack, Progress = actor.Progress! with { SourceLoadout = pack } } : actor), start.Party.Gold);
        var flags = start.Flags.ToList();
        if (recorded) flags.Add(399);
        if (raftUnlocked) flags.Add(64);
        if (earthquake) flags.Add(640);
        var input = new ExplorationStartInput(indoors ? Church : Field, start.Player, new(16, 16), 3,
            start.Speed, flags, party, new(controlledTravel, 0), display: start.Display, textSettings: start.TextSettings,
            stepCounter: start.StepCounter, egressMap: new(live));
        var started = Assert.IsType<SessionStarted>(GameSession.Start(definition, input));
        Assert.Null(started.Result.Failure);
        FieldEgressTests.Settle(started.Session);
        return started.Session;
    }
}
