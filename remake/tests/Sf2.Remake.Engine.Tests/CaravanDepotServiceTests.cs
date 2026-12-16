using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class CaravanDepotServiceTests
{
    [Fact]
    public void SourceTermsDriveCurseGuardPriceAndUnknownAppraisalWithoutInventingRingEligibility()
    {
        var s = CaravanServiceTests.Session(pack: _ => new([178, 127, 127, 127], []));
        var source = new PrivateBattleDefinitions(null!, [], [],
            [new(50, "TEST_CURSE", "Cursed ring", "", "NONE", [], 0, 0, 101,
                "CURSED|RARE", "NOTHING", "NOTHING", 0, [new("NONE", 0)])], [], [], []);
        var definition = new ScenarioDefinition(s.Definition.Package, s.Definition.Encounters.Values,
            source, s.Definition.Exploration);
        Accept(s, new ChooseCaravan(Wait(s).Token, CaravanAction.Depot));
        Action(s, DepotAction.Deposit);
        Accept(s, new SelectCaravanMember(Wait(s).Token, 13));
        var before = s.Current;
        var result = CaravanService.Submit(definition, before, new SelectDepotSlot(Wait(s).Token, 0, 178), s.Rules);
        Assert.Equal("depot-equipped-curse", result.Failure!.Code);
        Assert.Same(before, result.Snapshot);
        var appraisal = CaravanDepotQuery.Look(definition, before, 50);
        Assert.Equal(75u, appraisal.SaleValue);
        Assert.Null(appraisal.Eligible);
        Assert.True(appraisal.WiderAppraisalUnavailable);
    }

    [Fact]
    public void UnknownCustodyRefusesOperationsButAllowsLeavingDepot()
    {
        var s = Start();
        var field = s.Current.Exploration!;
        var p = field.Party;
        var unknown = new BattleStartInput(p.Encounter, p.Actors, p.MainSeed, p.ThinkingSeed,
            p.Gold, p.NewBattle, p.ActiveAllies, null, p.StoryFlags, p.Visuals, p.RetainedSourceSlots, p.DeathCredit);
        var current = new SessionSnapshot(s.Current.SessionId, s.Current.Revision, s.Current.ObservationSequence,
            new ActiveExploration(field.WithParty(unknown)), s.Current.Story, s.Current.StopReason);
        var rejected = CaravanService.Submit(s.Definition, current,
            new ChooseDepot(Wait(s).Token, DepotAction.Deposit), s.Rules);
        Assert.Equal("depot-unavailable", rejected.Failure!.Code);
        Assert.Same(current, rejected.Snapshot);
        var returned = CaravanService.Submit(s.Definition, current, new BackCaravan(Wait(s).Token), s.Rules);
        Assert.Null(returned.Failure);
        Assert.Equal(CaravanPhase.Menu, Assert.IsType<CaravanWait>(returned.Snapshot.Story.Wait).Phase);
        Assert.Null(returned.Snapshot.Exploration!.Party.ItemCustody);
    }

    private static CaravanWait Wait(GameSession s) => Assert.IsType<CaravanWait>(s.Current.Story.Wait);
    private static SessionResult Send(GameSession s, SessionCommand c) => s.Submit(new(s.Current.SessionId, s.Current.Revision, null, c));
    private static void Accept(GameSession s, SessionCommand c) => Assert.Null(Send(s, c).Failure);
    private static void Action(GameSession s, DepotAction a) => Accept(s, new ChooseDepot(Wait(s).Token, a));
    private static void Back(GameSession s) => Accept(s, new BackCaravan(Wait(s).Token));
    private static void Continue(GameSession s) => Accept(s, new ContinueCaravan(Wait(s).Token));
    private static GameSession Start(bool fail = false)
    {
        var s = CaravanServiceTests.Session(failReturn: fail, pack: i => i == 13 ? new([0, 0, 61, 127], []) : new([50, 0, 61, 1], []));
        Accept(s, new ChooseCaravan(Wait(s).Token, CaravanAction.Depot));
        return s;
    }

    [Fact]
    public void ReserveDepositDuplicateRetrieveExchangeAndDropPreserveUnrelatedState()
    {
        var s = Start();
        var before = s.Current;
        Action(s, DepotAction.Deposit);
        Accept(s, new SelectCaravanMember(Wait(s).Token, 13));
        Accept(s, new SelectDepotSlot(Wait(s).Token, 1, 0));
        Assert.Equal(new DepotStack(0, 1), Assert.Single(s.Current.Exploration!.Party.ItemCustody!.Depot));
        Assert.Equal(new ushort[] { 0, 61, 127, 127 }, s.Current.Exploration.Party.Actors[13].SourceLoadout!.Items);
        Continue(s);
        Back(s);
        Action(s, DepotAction.Derive);
        Accept(s, new SelectDepotItem(Wait(s).Token, 0, new(0, 1)));
        Accept(s, new SelectCaravanMember(Wait(s).Token, 2));
        Assert.Equal(CaravanPhase.DepotExchange, Wait(s).Phase);
        var unchanged = s.Current.Exploration.Party;
        Back(s);
        Assert.Same(unchanged, s.Current.Exploration.Party);
        Accept(s, new SelectCaravanMember(Wait(s).Token, 2));
        Accept(s, new SelectDepotSlot(Wait(s).Token, 2, 61));
        Assert.Equal(new DepotStack(61, 1), Assert.Single(s.Current.Exploration.Party.ItemCustody!.Depot));
        Assert.Equal(new ushort[] { 50, 0, 1, 0 }, s.Current.Exploration.Party.Actors[2].SourceLoadout!.Items);
        Continue(s);
        Back(s);
        Action(s, DepotAction.Drop);
        Accept(s, new SelectDepotItem(Wait(s).Token, 0, new(61, 1)));
        var unconfirmed = s.Current.Exploration.Party;
        Accept(s, new AnswerCaravan(Wait(s).Token, false));
        Assert.Same(unconfirmed, s.Current.Exploration.Party);
        Accept(s, new SelectDepotItem(Wait(s).Token, 0, new(61, 1)));
        Accept(s, new AnswerCaravan(Wait(s).Token, true));
        Assert.Empty(s.Current.Exploration.Party.ItemCustody!.Depot);
        Assert.Equal(1, s.Current.Exploration.Party.ItemCustody.Deals[61]);
        Assert.Equal(before.Story.Flags, s.Current.Story.Flags);
        Assert.Equal(before.Exploration!.Party.MainSeed, s.Current.Exploration.Party.MainSeed);
        Assert.Equal(before.Exploration.Party.ThinkingSeed, s.Current.Exploration.Party.ThinkingSeed);
        Assert.Equal(before.Exploration.Party.Gold, s.Current.Exploration.Party.Gold);
        Assert.Equal(before.Exploration.Party.ActiveAllies, s.Current.Exploration.Party.ActiveAllies);
        Assert.Equal(before.Story.Raft, s.Current.Story.Raft);
    }

    [Fact]
    public void StaleCommandsFailAndLaterCallbackFailureDoesNotRollbackDeposit()
    {
        var s = Start(true);
        Action(s, DepotAction.Deposit);
        Accept(s, new SelectCaravanMember(Wait(s).Token, 13));
        var stale = new SelectDepotSlot(Wait(s).Token, 0, 0);
        Accept(s, stale);
        var accepted = s.Current;
        Assert.NotNull(Send(s, stale).Failure);
        Assert.Same(accepted, s.Current);
        Continue(s);
        Back(s);
        Back(s);
        Assert.NotNull(Send(s, new BackCaravan(Wait(s).Token)).Failure);
        Assert.Equal(new DepotStack(0, 1), Assert.Single(s.Current.Exploration!.Party.ItemCustody!.Depot));
    }

    [Fact]
    public void EmptyUnsellableAndLookReturnWithoutInventoryMutation()
    {
        var s = Start();
        var before = s.Current.Exploration!.Party;
        Action(s, DepotAction.Look);
        Assert.Equal("empty", Wait(s).DepotResult);
        Continue(s);
        Assert.Same(before, s.Current.Exploration.Party);
        Action(s, DepotAction.Deposit);
        Accept(s, new SelectCaravanMember(Wait(s).Token, 0));
        Accept(s, new SelectDepotSlot(Wait(s).Token, 0, 50));
        Continue(s);
        Back(s);
        var stored = s.Current.Exploration.Party;
        Action(s, DepotAction.Drop);
        Accept(s, new SelectDepotItem(Wait(s).Token, 0, new(50, 1)));
        Assert.Equal("unsellable", Wait(s).DepotResult);
        Assert.Same(stored, s.Current.Exploration.Party);
        Continue(s);
        Back(s);
        Action(s, DepotAction.Look);
        Accept(s, new SelectDepotItem(Wait(s).Token, 0, new(50, 1)));
        var appraisal = CaravanDepotQuery.Look(s.Definition, s.Current, 50);
        Assert.Null(appraisal.SaleValue);
        Assert.True(appraisal.WiderAppraisalUnavailable);
        Assert.Same(stored, s.Current.Exploration.Party);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WornDamagedRingLeavesWearerAndSurvivesServiceExitAndColdContinue(bool exchange)
    {
        var (basis, start) = OpeningFixture.Create();
        var source = basis.Exploration!;
        var map = source.Maps[start.Map];
        var visit = new ExplorationMapDefinition(map.Map, map.Layout, map.Traversal, map.Entities,
            [new(ExplorationEventKind.Interact, null, null, new("entity-1"), new("service", 0))],
            population: map.Population, basePalette: map.BasePalette, viewAreas: map.ViewAreas)
            { ChurchSavepoint = map.ChurchSavepoint };
        var battle = PrivateFieldPreparation.Equipment(basis.Encounters["opening"], RingEquipmentTests.Source());
        var definition = new ScenarioDefinition(basis.Package, [battle], exploration:
            new([visit], [new("service", [new OpenCaravan(), new EndProgram()])], provenance: source.Provenance,
                partyFlags: source.PartyFlags, visuals: source.Visuals))
            { SaveRecipeRevision = 1, FieldPreparation = CaravanDepotPersistenceTests.Items };
        var hero = start.Party.Actors[0];
        var worn = new BattleSourceLoadout(exchange ? [403, 0, 0, 0] : [403, 127, 127, 127], hero.SourceLoadout!.Spells);
        var actor = hero with { SourceLoadout = worn, Progress = hero.Progress! with
            { SourceLoadout = worn, CurrentStats = new(42, null, null) } };
        var party = start.Party.WithResources([actor, start.Party.Actors[1]], start.Party.Gold,
            start.Party.ItemCustody!.WithDepot(new([new(0, 2), new(19, 1)])));
        var s = Assert.IsType<SessionStarted>(GameSession.Start(definition,
            OpeningFixture.At(start, map.Map, new(42, 9), 1, party: party))).Session;
        Accept(s, new Interact(new("entity-1")));
        var before = Assert.Single(s.QueryPartyDetails()!.Members);
        Assert.Equal((byte)42, before.Defense);
        Accept(s, new ChooseCaravan(Wait(s).Token, CaravanAction.Depot));
        Action(s, exchange ? DepotAction.Derive : DepotAction.Deposit);
        if (exchange) Accept(s, new SelectDepotItem(Wait(s).Token, 0, new(0, 2)));
        Accept(s, new SelectCaravanMember(Wait(s).Token, 0));
        Accept(s, new SelectDepotSlot(Wait(s).Token, 0, 403));
        var after = Assert.Single(s.QueryPartyDetails()!.Members);
        Assert.Equal(before.Attack!.Value - 5, after.Attack!.Value);
        Assert.Equal(hero.Progress.Defense, after.Defense);
        Assert.Null(after.Carried.Progress!.CurrentStats);
        var stored = new DepotStack[] { new(0, exchange ? 1 : 2), new(19, 1), new(275, 1) };
        Assert.Equal(stored, s.Current.Exploration!.Party.ItemCustody!.Depot);
        Continue(s);
        Back(s);
        Back(s);
        Back(s);
        Assert.True(s.Current.CanWaitAtInput);
        var save = s.CaptureFieldSnapshot(s.Current.SessionId, s.Current.Revision);
        Assert.Null(save.Error);
        var bytes = OpeningSaveJson.WriteRecord(new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, save.Data!));
        var cold = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, OpeningSaveJson.ReadRecord(bytes, 1),
            RuleCompositions.Sf2())).Session;
        Assert.Equal(stored, cold.Current.Exploration!.Party.ItemCustody!.Depot);
        Assert.Equal(party.Gold, cold.Current.Exploration.Party.Gold);
        Assert.Equal(after.Attack, Assert.Single(cold.QueryPartyDetails()!.Members).Attack);
        if (exchange) return;
        Accept(cold, new Interact(new("entity-1")));
        Accept(cold, new ChooseCaravan(Wait(cold).Token, CaravanAction.Depot));
        Action(cold, DepotAction.Derive);
        Accept(cold, new SelectDepotItem(Wait(cold).Token, 2, new(275, 1)));
        Accept(cold, new SelectCaravanMember(Wait(cold).Token, 0));
        Assert.Equal((ushort)275, cold.Current.Exploration.Party.Actors[0].SourceLoadout!.Items[0]);
    }

    [Fact]
    public void FullDepotChecksTheChosenSlotAndAllowsMerging()
    {
        var rows = new DepotStacks(Enumerable.Range(0, 64).Select(i => new DepotStack((ushort)(i == 61 ? 64 : i), 1)));
        var s = CaravanServiceTests.Session(custody: new([3], new Dictionary<byte, byte>(), rows),
            pack: _ => new([61, 0, 127, 127], []));
        Accept(s, new ChooseCaravan(Wait(s).Token, CaravanAction.Depot));
        Action(s, DepotAction.Deposit);
        Accept(s, new SelectCaravanMember(Wait(s).Token, 0));
        var before = s.Current;
        Assert.Equal("depot-full", Send(s, new SelectDepotSlot(Wait(s).Token, 0, 61)).Failure!.Code);
        Assert.Same(before, s.Current);
        Accept(s, new SelectDepotSlot(Wait(s).Token, 1, 0));
        var custody = s.Current.Exploration!.Party.ItemCustody!;
        Assert.Equal(64, custody.Depot.Count);
        Assert.Equal(new DepotStack(0, 2), custody.Depot[0]);
        Assert.Equal((byte)3, Assert.Single(custody.OnceFlags));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void FullExchangeRechecksCapacityWithoutLosingTheSelection(int quantity)
    {
        var rows = new DepotStacks(Enumerable.Range(0, 64)
            .Select(i => new DepotStack((ushort)(i == 61 ? 64 : i), i == 0 ? quantity : 1)));
        var s = CaravanServiceTests.Session(custody: new([], new Dictionary<byte, byte>(), rows),
            pack: _ => new([61, 50, 0, 0], []));
        Accept(s, new ChooseCaravan(Wait(s).Token, CaravanAction.Depot));
        Action(s, DepotAction.Derive);
        Accept(s, new SelectDepotItem(Wait(s).Token, 0, rows[0]));
        Accept(s, new SelectCaravanMember(Wait(s).Token, 0));
        var pending = s.Current;
        var exchange = new SelectDepotSlot(Wait(s).Token, 0, 61);
        if (quantity == 1)
        {
            Accept(s, exchange);
            Assert.Equal(new DepotStack(61, 1), s.Current.Exploration!.Party.ItemCustody!.Depot[^1]);
        }
        else
        {
            Assert.Equal("depot-full", Send(s, exchange).Failure!.Code);
            Assert.Same(pending, s.Current);
            Accept(s, new SelectDepotSlot(Wait(s).Token, 1, 50));
            Assert.Equal(new DepotStack(50, 2), s.Current.Exploration!.Party.ItemCustody!.Depot[50]);
        }
        Assert.Equal(64, s.Current.Exploration.Party.ItemCustody.Depot.Count);
        Assert.Equal((ushort)0, s.Current.Exploration.Party.Actors[0].SourceLoadout!.Items[3]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ImpossibleDamageCannotMoveInEitherDirection(bool deposit)
    {
        var s = CaravanServiceTests.Session(custody: new([], new Dictionary<byte, byte>(), new([new(256, 1)])),
            pack: _ => new([256, 127, 127, 127], []));
        Accept(s, new ChooseCaravan(Wait(s).Token, CaravanAction.Depot));
        Action(s, deposit ? DepotAction.Deposit : DepotAction.Derive);
        if (deposit) Accept(s, new SelectCaravanMember(Wait(s).Token, 0));
        var before = s.Current;
        var result = Send(s, deposit ? new SelectDepotSlot(Wait(s).Token, 0, 256)
            : new SelectDepotItem(Wait(s).Token, 0, new(256, 1)));
        Assert.Equal("depot-item", result.Failure!.Code);
        Assert.Same(before, s.Current);
    }

    [Fact]
    public void DropRequiresTheWholeRowAndCreditsOneRareItem()
    {
        var s = CaravanServiceTests.Session(custody: new([3], new Dictionary<byte, byte>(), new([new(61, 2)])));
        Accept(s, new ChooseCaravan(Wait(s).Token, CaravanAction.Depot));
        Action(s, DepotAction.Drop);
        var before = s.Current;
        foreach (var stale in new DepotStack[] { new(61, 1), new(317, 2) })
        {
            Assert.Equal("depot-stale-item", Send(s, new SelectDepotItem(Wait(s).Token, 0, stale)).Failure!.Code);
            Assert.Same(before, s.Current);
        }
        Accept(s, new SelectDepotItem(Wait(s).Token, 0, new(61, 2)));
        Accept(s, new AnswerCaravan(Wait(s).Token, true));
        var custody = s.Current.Exploration!.Party.ItemCustody!;
        Assert.Equal(new DepotStack(61, 1), Assert.Single(custody.Depot));
        Assert.Equal(1, custody.Deals[61]);
        Assert.Equal((byte)3, Assert.Single(custody.OnceFlags));
    }
}
