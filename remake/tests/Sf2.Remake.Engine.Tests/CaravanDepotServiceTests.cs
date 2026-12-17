using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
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
    private static GameSession Start(bool fail = false, BattleItemCustody? custody = null)
    {
        var s = CaravanServiceTests.Session(failReturn: fail, custody: custody, pack: i => i == 13 ? new([0, 0, 61, 127], []) : new([50, 0, 61, 1], []));
        Accept(s, new ChooseCaravan(Wait(s).Token, CaravanAction.Depot));
        return s;
    }

    [Fact]
    public void ReserveDepositDuplicateRetrieveExchangeAndDropPreserveUnrelatedState()
    {
        var orders = new MithrilOrders([0, 69, 0, 69]);
        var s = Start(custody: new([], new Dictionary<byte, byte>(), mithrilOrders: orders));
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
        Assert.Equal(orders, s.Current.Exploration.Party.ItemCustody.MithrilOrders);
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
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void WornDamagedRingLeavesWearerAndSurvivesServiceExitAndColdContinue(bool exchange, bool adventure)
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
        if (adventure) Accept(s, new OpenAdventureDepot());
        else
        {
            Accept(s, new Interact(new("entity-1")));
            Accept(s, new ChooseCaravan(Wait(s).Token, CaravanAction.Depot));
        }
        var before = Assert.Single(s.QueryPartyDetails()!.Members);
        Assert.Equal((byte)42, before.Defense);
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
        if (!adventure) Back(s);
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
    public void AdventureOwnsOnlyDepotAndReturnsOnceWithoutRunningTheNpc()
    {
        var s = CaravanServiceTests.Session(walking: true, pack: _ => new([0, 127, 127, 127], []));
        var field = s.Current;
        Assert.Equal(DepotEntry.Available, s.AdventureDepot);
        Accept(s, new OpenAdventureDepot());
        var token = Wait(s).Token;
        Assert.Null(s.Current.Story.Cursor);
        Assert.Empty(s.Current.Story.Callers);
        Assert.False(s.Current.HasOrdinaryFieldTime);
        Assert.NotNull(s.CaptureFieldSnapshot(s.Current.SessionId, s.Current.Revision).Error);
        foreach (var command in new SessionCommand[] { new OpenAdventureDepot(), new ChooseDepot(token, DepotAction.Drop),
            new ChooseCaravan(token, CaravanAction.Join), new ChooseCaravan(token, CaravanAction.Purge),
            new ChooseCaravanItem(token, CaravanItemAction.Drop), new ChooseShop(token, ShopAction.Buy),
            new ChooseChurch(token, ChurchAction.Raise), new AnswerCaravan(token, true),
            new Move(ExplorationDirection.South), new AdvanceSimulation(token), new Interact(new("keeper")), new Search() })
        {
            var pending = s.Current;
            Assert.NotNull(Send(s, command).Failure);
            Assert.Same(pending, s.Current);
        }
        Action(s, DepotAction.Look);
        Continue(s);
        Assert.True(Wait(s).FromAdventure);
        Assert.NotNull(Send(s, new ChooseDepot(Wait(s).Token, DepotAction.Drop)).Failure);
        Action(s, DepotAction.Deposit);
        Accept(s, new SelectCaravanMember(Wait(s).Token, 0));
        Back(s);
        Back(s);
        Assert.True(Wait(s).FromAdventure);
        Assert.NotNull(Send(s, new BackCaravan(token)).Failure);
        var leave = new BackCaravan(Wait(s).Token);
        var result = Send(s, leave);
        Assert.Equal(SessionStopReason.PlayerInput, result.StopReason);
        Assert.Equal("adventure-depot-closed", Assert.Single(result.Observations).Kind);
        Assert.True(s.Current.CanWaitAtInput);
        Assert.Same(field.Exploration!.Party, s.Current.Exploration!.Party);
        Assert.Equal(field.Story.Flags, s.Current.Story.Flags);
        Assert.Equal(field.Story.SimulationTick, s.Current.Story.SimulationTick);
        var exited = s.Current;
        Assert.NotNull(Send(s, leave).Failure);
        Assert.Same(exited, s.Current);

        Accept(s, new Interact(new("keeper")));
        Assert.False(Wait(s).FromAdventure);
        Accept(s, new ChooseCaravan(Wait(s).Token, CaravanAction.Depot));
        Back(s);
        Assert.Equal(CaravanPhase.Menu, Wait(s).Phase);
        Assert.DoesNotContain(999, s.Current.Story.Flags);
        Back(s);
        Assert.Contains(999, s.Current.Story.Flags);
        Assert.True(s.Current.CanWaitAtInput);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void AdventureChecksSwordOnBothOutgoingPaths(bool exchange, bool defeated)
    {
        var s = CaravanServiceTests.Session(walking: true, tarosDefeated: defeated,
            pack: _ => new([189, 0, 0, 0], []), custody: new([], new Dictionary<byte, byte>(), new([new(0, 1)])));
        Accept(s, new OpenAdventureDepot());
        Action(s, exchange ? DepotAction.Derive : DepotAction.Deposit);
        if (exchange) Accept(s, new SelectDepotItem(Wait(s).Token, 0, new(0, 1)));
        Accept(s, new SelectCaravanMember(Wait(s).Token, 0));
        var before = s.Current;
        var result = Send(s, new SelectDepotSlot(Wait(s).Token, 0, 189));
        if (!defeated)
        {
            Assert.Equal("depot-sword-needed", result.Failure!.Code);
            Assert.Same(before, s.Current);
            Accept(s, new SelectDepotSlot(Wait(s).Token, 1, 0));
        }
        else
        {
            Assert.Null(result.Failure);
            Assert.Equal(new DepotStack(61, 1), s.Current.Exploration!.Party.ItemCustody!.Depot[^1]);
        }
        Assert.True(Wait(s).FromAdventure);
    }

    [Fact]
    public void PreTarosRetrievalIsAllowedAndTheRealServiceKeepsItsRules()
    {
        var s = CaravanServiceTests.Session(walking: true, custody: new([], new Dictionary<byte, byte>(), new([new(61, 1)])));
        Accept(s, new OpenAdventureDepot());
        Action(s, DepotAction.Derive);
        Accept(s, new SelectDepotItem(Wait(s).Token, 0, new(61, 1)));
        Accept(s, new SelectCaravanMember(Wait(s).Token, 0));
        Continue(s);
        Continue(s);
        Back(s);
        Assert.Equal((ushort)61, s.Current.Exploration!.Party.Actors[0].SourceLoadout!.Items[0]);
        Accept(s, new Interact(new("keeper")));
        Accept(s, new ChooseCaravan(Wait(s).Token, CaravanAction.Depot));
        Action(s, DepotAction.Deposit);
        Accept(s, new SelectCaravanMember(Wait(s).Token, 0));
        Accept(s, new SelectDepotSlot(Wait(s).Token, 0, 61));
        Assert.Equal(new DepotStack(61, 1), Assert.Single(s.Current.Exploration.Party.ItemCustody!.Depot));
    }

    [Fact]
    public void EntryRechecksMotionTransportPendingPurchaseAndCombat()
    {
        var s = CaravanServiceTests.Session(walking: true);
        var field = s.Current;
        foreach (var mode in new[] { FieldTravelMode.Raft, FieldTravelMode.Caravan })
        {
            var riding = new SessionSnapshot(field.SessionId, field.Revision, field.ObservationSequence,
                new ActiveExploration(field.Exploration!.WithTravelMode(mode)), field.Story, field.StopReason);
            Assert.Equal(DepotEntry.Riding, CaravanDepotQuery.Entry(s.Definition, riding));
            Assert.NotNull(CaravanDepotService.Open(s.Definition, riding).Failure);
        }
        Accept(s, new Move(ExplorationDirection.South));
        var shop = ShopServiceTests.Session(items: [127, 127, 127, 127]);
        ShopServiceTests.Buy(shop, 0, ShopServiceTests.Buyer);
        Assert.NotNull(ShopServiceTests.Wait(shop).Offer);
        foreach (var busy in new[] { s, shop, Start() })
        {
            var before = busy.Current;
            Assert.Equal(DepotEntry.Unsettled, busy.AdventureDepot);
            Assert.NotNull(Send(busy, new OpenAdventureDepot()).Failure);
            Assert.Same(before, busy.Current);
        }
        var (definition, combat) = BattleSaveFixture.Create();
        Assert.NotNull(CaravanDepotService.Open(definition, combat).Failure);
    }

    [Fact]
    public void EntryRefusesDialogueMissingCustodyUninitializedMembersAndMissingTerms()
    {
        var s = CaravanServiceTests.Session(walking: true);
        var current = s.Current;
        var field = current.Exploration!;
        var party = field.Party;
        var dialogue = current.WithStory(current.Story.Copy(new("caller", 0), new DialogueWait(new(1), 1, TextDisplayMode.Single, null)));
        Assert.Equal(DepotEntry.Unsettled, CaravanDepotQuery.Entry(s.Definition, dialogue));
        Assert.NotNull(CaravanDepotService.Open(s.Definition, dialogue).Failure);
        var missing = new BattleStartInput(party.Encounter, party.Actors, party.MainSeed, party.ThinkingSeed,
            party.Gold, activeAllies: party.ActiveAllies);
        var incomplete = FieldInventory.Replace(party, [party.Actors[^1] with { Initialized = false }]);
        foreach (var unavailable in new[] { missing, incomplete })
        {
            var snapshot = new SessionSnapshot(current.SessionId, current.Revision, current.ObservationSequence,
                new ActiveExploration(field.WithParty(unavailable)), current.Story, current.StopReason);
            Assert.Equal(DepotEntry.Unavailable, CaravanDepotQuery.Entry(s.Definition, snapshot));
            Assert.NotNull(CaravanDepotService.Open(s.Definition, snapshot).Failure);
        }
        var unbound = CaravanServiceTests.Session(walking: true, preparation: new([]));
        Assert.Equal(DepotEntry.Unavailable, unbound.AdventureDepot);
        Assert.NotNull(Send(unbound, new OpenAdventureDepot()).Failure);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AdventureCannotRemoveAWornCurse(bool exchange)
    {
        var source = new PrivateBattleDefinitions(null!, [], [],
            [new(50, "TEST_CURSE", "Cursed ring", "", "NONE", [], 0, 0, 101,
                "CURSED|RARE", "NOTHING", "NOTHING", 0, [new("NONE", 0)])], [], [], []);
        var s = CaravanServiceTests.Session(walking: true, privateDefinitions: source,
            pack: _ => new([178, 50, 50, 50], []), custody: new([], new Dictionary<byte, byte>(), new([new(50, 1)])));
        Accept(s, new OpenAdventureDepot());
        Action(s, exchange ? DepotAction.Derive : DepotAction.Deposit);
        if (exchange) Accept(s, new SelectDepotItem(Wait(s).Token, 0, new(50, 1)));
        Accept(s, new SelectCaravanMember(Wait(s).Token, 0));
        var before = s.Current;
        Assert.Equal("depot-equipped-curse", Send(s, new SelectDepotSlot(Wait(s).Token, 0, 178)).Failure!.Code);
        Assert.Same(before, s.Current);
    }

    [Fact]
    public void OnlyAHeldPanelCanPayForTheTree()
    {
        var (basis, start) = OpeningFixture.Create();
        var source = basis.Exploration!;
        var map = source.Maps[start.Map];
        var visit = new ExplorationMapDefinition(map.Map, map.Layout, map.Traversal, map.Entities,
            [new(ExplorationEventKind.UseItem, 15, 19, null, new("tree", 0), Item: 112, ItemFacing: 1,
                RequiredFlag: 731, RequiredFlagValue: false) { RequiresPartyItem = true }]);
        var definition = new ScenarioDefinition(basis.Package, basis.Encounters.Values, exploration:
            new([visit], [new("tree", [new WriteFlag(731, true), new RemovePartyItem(112), new EndProgram()])],
                partyFlags: source.PartyFlags))
            { FieldPreparation = new([new(112, "Panel", false, true)],
                new Dictionary<byte, FieldRecoveryEffect> { [112] = FieldRecoveryEffect.MapEvent }) };
        var hero = start.Party.Actors[0];
        var party = start.Party.WithResources([hero with { SourceLoadout = new([112, 127, 127, 127], []) },
            start.Party.Actors[1]], start.Party.Gold, start.Party.ItemCustody);
        var s = Assert.IsType<SessionStarted>(GameSession.Start(definition,
            new ExplorationStartInput(map.Map, start.Player, new(15, 19), 1, 32, start.Flags, party))).Session;
        Accept(s, new OpenAdventureDepot());
        Action(s, DepotAction.Deposit);
        Accept(s, new SelectCaravanMember(Wait(s).Token, 0));
        Accept(s, new SelectDepotSlot(Wait(s).Token, 0, 112));
        Continue(s);
        Back(s);
        Back(s);
        var use = new FieldUseItem(hero.Actor, 0, 112);
        Assert.NotNull(Send(s, use).Failure);
        Assert.Null(FieldItemEvents.Find(definition, s.Current, 112));
        Assert.DoesNotContain(731, s.Current.Story.Flags);
        Accept(s, new OpenAdventureDepot());
        Action(s, DepotAction.Derive);
        Accept(s, new SelectDepotItem(Wait(s).Token, 0, new(112, 1)));
        Accept(s, new SelectCaravanMember(Wait(s).Token, 0));
        Continue(s);
        Continue(s);
        Back(s);
        Accept(s, use);
        Assert.Contains(731, s.Current.Story.Flags);
        Assert.Null(FieldItemEvents.Find(definition, s.Current, 112));
        Assert.Empty(s.Current.Exploration!.Party.ItemCustody!.Depot);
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
