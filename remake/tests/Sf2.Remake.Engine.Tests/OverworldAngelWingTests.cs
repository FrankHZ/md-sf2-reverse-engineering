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
        Reject(Start(2, raftUnlocked: true), new(Holder, 1, 4), "field-egress-context");
        Reject(Start(2, unboundRefuge: true), new(Holder, 1, 4), "egress-map");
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

    private static GameSession Start(byte mp, ushort word = 4, bool indoors = false,
        bool raftUnlocked = false, bool unboundRefuge = false)
    {
        var (basis, start) = OpeningFixture.Create();
        var world = basis.Exploration!;
        var visuals = world.Visuals!;
        var audio = visuals.Audio.ToDictionary();
        audio.Add("cast", new(77, 0, 44100, 1, [], "", null, null));
        var (bound, egress) = PrivateFieldEgress.Bind(new(world.Maps.Values, world.Programs.Values,
            provenance: world.Provenance, partyFlags: world.PartyFlags, visuals: visuals with { Audio = audio }));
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
        var flags = raftUnlocked ? start.Flags.Concat([399, 64]) : start.Flags.Append(399);
        var input = OpeningFixture.At(start, indoors ? Church : Field, new(16, 16), 3,
            flags, party, unboundRefuge ? new("map-57") : Church);
        var started = Assert.IsType<SessionStarted>(GameSession.Start(definition, input));
        Assert.Null(started.Result.Failure);
        FieldEgressTests.Settle(started.Session);
        return started.Session;
    }
}
