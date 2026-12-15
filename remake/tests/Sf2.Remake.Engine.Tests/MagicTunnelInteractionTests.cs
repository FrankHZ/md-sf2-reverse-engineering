using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MagicTunnelAccessTests;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class MagicTunnelInteractionTests
{
    private const string Bundle = "SF2_PRIVATE_MAGIC_TUNNEL_INTERACTION";
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate =
        new(() => Battle42OutcomeTests.ReadWorld(Bundle));
    private static readonly ActorRef Carrier = new("ally-22"), Earlier = new("ally-7"), Recruit = new("ally-29");
    private static readonly EntityRef Resident = new("entity-29");

    private static GameSession Start(ushort[] pack, int map = 63, int y = 26, byte facing = 1,
        bool full = false, bool duplicates = false, bool joinedCarrier = true, bool depot = false, int[]? extra = null, bool skipInit = false)
    {
        var world = Candidate.Value.World;
        var field = world.Definition.Exploration!.Maps[new($"map-{map}")];
        var original = world.Start.Party;
        var actors = original.Actors.Select(a => a.Actor == Carrier
            ? FieldInventory.WithLoadout(a with { Hp = 0 }, new(pack, a.SourceLoadout!.Spells))
            : duplicates && a.Actor == Earlier
                ? FieldInventory.WithLoadout(a, new([117, 0, 117, 1], a.SourceLoadout!.Spells)) : a);
        var party = original.WithResources(actors, 60, depot ? original.ItemCustody!.WithDepot([117]) : original.ItemCustody);
        List<int> flags = [.. NorthFlags, .. extra ?? []];
        if (joinedCarrier) flags.Add(22);
        if (full)
            foreach (int id in Enumerable.Range(1, 11).Where(i => i != 7)) flags.AddRange([id, id + 32]);
        var start = new ExplorationStartInput(field.Map, new("entity-0"), map == 66 ? new(40, 8) : new(21, y), facing,
            32, flags, party, entryProgram: skipInit ? new("ms-empty", 0) : null,
            display: new(3, field.BasePalette!, field.BasePalette!, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-56"));
        var started = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start));
        Assert.Null(started.Result.Failure);
        Complete(started.Session);
        return started.Session;
    }

    private static void WalkToResident(GameSession s)
    {
        Step(s, North, 18);
        Step(s, West, 9);
        Step(s, South);
        At(s, 63, 10, 21, 3);
        Step(s, East, 2);
        Step(s, South, 3);
        Step(s, East, 7);
        Step(s, South, 3);
        Step(s, East, 2);
        Step(s, North);
        At(s, 63, 21, 26, 1);
        Assert.Equal(Resident, s.QueryExplorationInteraction());
    }

    private static FieldUseItem MenuUse(GameSession s)
    {
        var item = Assert.Single(s.QueryFieldActions(Carrier).Items, i => i.Word == 117);
        Assert.Equal(FieldRecoveryEffect.MapEvent, item.Use);
        return new(Carrier, item.Slot, item.Word);
    }

    private static void NoEffect(GameSession s)
    {
        var before = s.Current;
        var result = Accept(s, MenuUse(s));
        Assert.Equal("field-no-effect", Assert.Single(result.Observations).Kind);
        Assert.Same(before.Exploration!.Party, s.Current.Exploration!.Party);
        Assert.Equal(before.Story.Flags, s.Current.Story.Flags);
        Assert.True(s.Current.CanWaitAtInput);
    }

    private static void Line(GameSession s, int id)
    {
        Complete(s, until: c => c.Story.Wait is FieldTextWait w && w.Text == id);
        var wait = Assert.IsType<FieldTextWait>(s.Current.Story.Wait);
        var source = s.Definition.Exploration!;
        var en = DisplayCatalog.Canonical(wait, source);
        Assert.Null(en.Reason);
        Assert.NotEmpty(en.Text);
        var zh = Candidate.Value.Catalog.Resolve(wait, source, reflow: true);
        Assert.Equal("zh-CN", zh.EffectiveLocale);
        Assert.Null(zh.Reason);
        Assert.Empty(zh.NameDiagnostics ?? []);
        if (id == 446)
        {
            Assert.Contains(wait.DisplayNames!, n => n.Member == 29 && n.ClassId is null);
            Assert.Contains(wait.DisplayNames!, n => n.ClassId == 30);
        }
    }

    private static void Returned(GameSession s)
    {
        Complete(s);
        Assert.Null(s.Current.Story.EventCaller);
        Assert.IsType<ClosedTextWindow>(s.Current.Story.TextWindow);
        Assert.IsType<ClosedPortraitWindow>(s.Current.Story.PortraitWindow);
        Assert.True(s.Current.CanWaitAtInput);
        Assert.Equal(new MapPosition(21, 26), s.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(1, s.Current.Exploration.PlayerEntity.Motion.Facing);
    }

    private static void WithoutPayment(GameSession s)
    {
        var field = s.Current.Exploration!;
        Assert.Equal(Resident, s.QueryExplorationInteraction());
        Accept(s, new Interact(Resident));
        Line(s, 4177);
        Assert.Equal(Resident, s.Current.Story.Speaker);
        if (field.Entities[Resident].Sprite == 176) Assert.IsType<ClosedPortraitWindow>(s.Current.Story.PortraitWindow);
        else Assert.Equal(29, Assert.IsType<OpenPortraitWindow>(s.Current.Story.PortraitWindow).Portrait);
        Line(s, 4178);
        Returned(s);
        Assert.DoesNotContain(29, s.Current.Story.Flags);
        Assert.DoesNotContain(61, s.Current.Story.Flags);
        Assert.Equal(field.Party.Actors, s.Current.Exploration!.Party.Actors);
        Assert.Same(field.Party.ItemCustody, s.Current.Exploration.Party.ItemCustody);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OnlyAnOptedInItemEventRequiresASearchableSlotAndFailureDoesNotFallThrough(bool required)
    {
        var sample = FieldInventoryTests.Session(carried: a => a with { SourceLoadout = new([127, 61, 127, 127], []) });
        var first = new ExplorationEvent(ExplorationEventKind.UseItem, 1, 1, null, new("first", 0), Item: 61)
            { RequiresPartyItem = required };
        var map = new ExplorationMapDefinition(new("field"), new(new ushort[WorkingMapLayout.WordCount]),
            new([new(0, 0, 63, 63)]), [], [first, first with { RequiresPartyItem = false, Program = new("second", 0) }]);
        var definition = new ScenarioDefinition("use", sample.Definition.Encounters.Values,
            exploration: new([map], [new("first", [new WriteFlag(1, true), new EndProgram()]),
                new("second", [new WriteFlag(2, true), new EndProgram()])]))
        {
            FieldPreparation = new(sample.Definition.FieldPreparation!.Items.Values,
                new Dictionary<byte, FieldRecoveryEffect> { [61] = FieldRecoveryEffect.MapEvent })
        };
        var session = Assert.IsType<SessionStarted>(GameSession.Start(definition, new ExplorationStartInput(
            map.Map, new("hero"), new(1, 1), 1, 32, [], sample.Current.Exploration!.Party))).Session;
        var result = Accept(session, new FieldUseItem(FieldInventoryTests.Giver, 1, 61));
        Assert.Contains(result.Observations, o => o.Kind == (required ? "field-no-effect" : "field-item-event"));
        Assert.Equal(!required, session.Current.Story.Flags.Contains(1));
        Assert.DoesNotContain(2, session.Current.Story.Flags);
    }

    [PrivateInputFact(Bundle)]
    public void AcquisitionFlagDepotAndUnjoinedPacksCannotPay()
    {
        var s = Start([127, 127, 127, 127], map: 66, extra: [835]);
        WalkToResident(s);
        WithoutPayment(s);
        Assert.Contains(835, s.Current.Story.Flags);
        Assert.Equal("field-item-slot", Send(s, new FieldUseItem(Carrier, 0, 117)).Failure?.Code);
        // Controlled class sprite in the interaction pocket, without Map63's pose init.
        var stored = Start([127, 127, 127, 127], depot: true, skipInit: true);
        Assert.Equal(58, stored.Current.Exploration!.Entities[Resident].Sprite);
        WithoutPayment(stored);
        var unjoined = Start([117, 127, 127, 127], joinedCarrier: false);
        WithoutPayment(unjoined);
        Assert.Equal("field-member-unavailable", Send(unjoined, new FieldUseItem(Carrier, 0, 117)).Failure?.Code);
    }

    [PrivateInputFact(Bundle)]
    public void UseChecksLiveTileFacingMembershipAndExactSlotBeforeStartingTheEvent()
    {
        ushort[] arm = [117, 127, 127, 127];
        NoEffect(Start(arm, map: 66));
        NoEffect(Start(arm, y: 27));
        NoEffect(Start(arm, facing: 3));
        var joined = Start(arm, extra: [29]);
        Assert.Null(joined.QueryExplorationInteraction());
        NoEffect(joined);
        var sparse = Start([127, 117, 127, 127]);
        var before = sparse.Current;
        Assert.Equal("field-stale-item", Send(sparse, new FieldUseItem(Carrier, 1, 117 | 256)).Failure?.Code);
        Assert.Equal("field-item-slot", Send(sparse, new FieldUseItem(Carrier, 0, 117)).Failure?.Code);
        Assert.Same(before, sparse.Current);
        NoEffect(sparse);
        WithoutPayment(sparse);
    }

    [PrivateInputFact(Bundle)]
    public void TalkRemovesOneArmFromADeadReserveAndRebuildsOnReturnThroughThePipe()
    {
        var s = Start([117, 127, 127, 127], map: 66);
        WalkToResident(s);
        Assert.DoesNotContain(Carrier, s.Current.Exploration!.Party.ActiveAllies!);
        Assert.Equal(0, Actor(s, Carrier).Hp);
        s = Join(s, use: false, duplicates: false);
        // The CURRENT marker is disconnected. Check its transfer boundary separately.
        var field = s.Current.Exploration!;
        var warp = field.Definition.Events.Single(e => e.X == 37 && e.Y == 40);
        var kept = MapTransfer.Apply(s.Definition, s.Current, warp.DestinationMap!, warp.Destination!,
            warp.Facing, warp.LoadMode, s.Current.Story, [], s.Rules).Exploration!;
        Assert.Equal(field.CurrentEntities, kept.CurrentEntities);
        Assert.Equal(field.Entities[Resident].Follower, kept.Entities[Resident].Follower);
        Step(s, South);
        Step(s, West, 2);
        Step(s, North, 3);
        Step(s, West, 7);
        Step(s, North, 3);
        Step(s, West, 2);
        var rebuilt = At(s, 63, 8, 7, 3);
        Assert.Equal("ms-map63-flag29", rebuilt.Definition.Body.Setup!.Value);
        Assert.DoesNotContain(rebuilt.AllEntities, e => e.Entity == Resident);
        Assert.Contains(29, s.Current.Story.Flags);
        Assert.Contains(61, s.Current.Story.Flags);
        Step(ColdRestore(s), North);
    }

    [PrivateInputFact(Bundle)]
    public void MenuUsePaysFromTheFirstHolderAndFollowsEvenWithTwelveActive()
    {
        var s = Start([117, 127, 127, 127], full: true, duplicates: true);
        Assert.Equal(12, s.Current.Exploration!.Party.ActiveAllies!.Count);
        s = Join(s, use: true, duplicates: true);
        NoEffect(s);
        Step(s, South);
    }

    private static BattleActorStartInput Actor(GameSession s, ActorRef actor) =>
        s.Current.Exploration!.Party.Actors.Single(a => a.Actor == actor);

    [PrivateInputFact(Bundle)]
    public void OrdinaryUseFromTheNorthernApproachCanPayWithTheSelectedReserveSlot()
    {
        var s = Start([117, 127, 127, 127], map: 66);
        WalkToResident(s);
        Step(Join(s, use: true, duplicates: false), South);
    }

    private static GameSession Join(GameSession s, bool use, bool duplicates)
    {
        bool full = s.Current.Exploration!.Party.ActiveAllies!.Count == 12;
        var before = s.Current.Exploration!;
        var hp = Actor(s, Recruit).Hp;
        int slot = before.Aliases[Resident];
        Assert.Empty(Candidate.Value.Catalog.Diagnostics);
        Assert.Equal("zh-CN", Candidate.Value.Catalog.ResolveName("name.item", 117, "").EffectiveLocale);
        Accept(s, use ? MenuUse(s) : new Interact(Resident));
        Line(s, 4179);
        Assert.Equal("field-snapshot-busy", s.QueryFieldSnapshot().Error);
        var paid = Actor(s, duplicates ? Earlier : Carrier);
        Assert.Equal(duplicates ? new ushort[] { 117, 0, 1, 127 } : [127, 127, 127, 127], paid.SourceLoadout!.Items);
        if (duplicates) Assert.Equal((ushort)117, Actor(s, Carrier).SourceLoadout!.Items[0]);
        for (int id = 4180; id <= 4183; id++) Line(s, id);
        Assert.DoesNotContain(29, s.Current.Story.Flags);
        Line(s, 446);
        Assert.Equal("field-snapshot-busy", s.QueryFieldSnapshot().Error);
        Assert.Contains(29, s.Current.Story.Flags);
        Assert.Equal(!full, s.Current.Story.Flags.Contains(61));
        Assert.Contains(29, s.Current.Story.PartyLists!.Joined);
        Assert.DoesNotContain(29, s.Current.Story.PartyLists.Active);
        Assert.Null(s.Current.Exploration!.Entities[Resident].Follower);
        if (use)
        {
            Complete(s, until: c => c.Story.Wait is ZoneArrivalWait);
            Assert.NotNull(s.Current.Exploration!.Entities[Resident].Follower);
            Assert.Equal("field-snapshot-busy", s.QueryFieldSnapshot().Error);
        }
        Returned(s);
        Check(s);
        if (duplicates)
        {
            NoEffect(s);
            var snapshot = s.Current;
            Assert.NotNull(Send(s, new Interact(Resident)).Failure);
            Assert.Same(snapshot, s.Current);
        }
        var restored = ColdRestore(s);
        Check(restored);
        return restored;

        void Check(GameSession session)
        {
            var field = At(session, 63, 21, 26, 1);
            Assert.Equal("ms-map63", field.Definition.Body.Setup!.Value);
            Assert.Equal(slot, field.Aliases[Resident]);
            Assert.Equal(before.CurrentEntities.Append(slot), field.CurrentEntities);
            Assert.Equal(before.CurrentEntities.LastOrDefault(), field.Entities[Resident].Follower?.LeaderSlot);
            Assert.Null(session.QueryExplorationInteraction());
            Assert.Equal(!full, field.Party.ActiveAllies!.Contains(Recruit));
            Assert.Equal(hp, Actor(session, Recruit).Hp);
            Assert.DoesNotContain(835, session.Current.Story.Flags);
            Assert.Equal(paid.SourceLoadout.Items, Actor(session, paid.Actor).SourceLoadout!.Items);
            if (duplicates) Assert.Equal((ushort)117, Actor(session, Carrier).SourceLoadout!.Items[0]);
        }
    }
}
