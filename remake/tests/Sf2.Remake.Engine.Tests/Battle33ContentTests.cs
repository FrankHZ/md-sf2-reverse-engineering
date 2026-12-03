using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

// Actual chapter consumers. Controlled field starts do not claim natural campaign reach.
public sealed class Battle33ContentTests
{
    private static readonly Lazy<ExplorationReadAccepted> Selected = new(ReadSelected);
    private static readonly int[] ArrivalFlags = [..Battle32ContentTests.Flags, 532];

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void TownSecondEntranceAndBottomExitReturnOrdinaryFieldControl()
    {
        var session = Field(74, new(5,25), ArrivalFlags, 2);
        Complete(session);
        Assert.DoesNotContain(433, session.Current.Story.Flags);
        Accept(session, new Move(ExplorationDirection.West)); Complete(session);
        Assert.Equal(new MapId("map-31"), session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(30,37), session.Current.Exploration.PlayerEntity.Position);
        Assert.Equal((byte)1, session.Current.Exploration.PlayerEntity.Motion.Facing);
        Accept(session, new Move(ExplorationDirection.South)); Complete(session);
        Assert.Equal(new MapId("map-74"), session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(5,25), session.Current.Exploration.PlayerEntity.Position);
        Assert.Equal((byte)3, session.Current.Exploration.PlayerEntity.Motion.Facing);
        Accept(session, new Move(ExplorationDirection.East)); Complete(session);
        Assert.Equal(new MapPosition(6,25), session.Current.Exploration!.PlayerEntity.Position);
        Assert.True(session.Current.CanWaitAtInput);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void TownGyanRecruitmentRestoresPopulationAndZynkFollowsWithoutJoining()
    {
        int[] members = [0,1,2,3,4,5,6,7,9,10,22];
        int[] flags = [..ArrivalFlags.Where(flag => flag >= 62 && flag != 82),
            ..members, ..members.Select(member => member + 32), 67,74,533,833];
        var session = Field(39, new(17,7), flags, 0); Complete(session);
        Assert.DoesNotContain(830, session.Current.Story.Flags);
        Assert.DoesNotContain(24, session.Current.Story.Flags);
        Accept(session, new Move(ExplorationDirection.East));
        Complete(session, until: current => current.Story.Wait is FieldTextWait { Text: 446 });
        var wait = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        Assert.Contains(wait.DisplayNames!, name => name.Member == 24 && name.ClassId == 15);
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), session.Definition);
        Assert.Null(catalog.Error);
        var display = catalog.Catalog!.Resolve(wait, session.Definition.Exploration!, reflow: true);
        Assert.Equal("zh-CN", display.EffectiveLocale); Assert.Null(display.Reason);
        Complete(session);
        Assert.Contains(24, session.Current.Story.Flags); Assert.Contains(56, session.Current.Story.Flags);
        Assert.Contains(830, session.Current.Story.Flags);
        Assert.Equal(12, MapPartyMembership.Rebuild(session.Current.Story.Flags,
            session.Definition.Exploration!.PartyFlags!).Active.Count);
        var joinedFlags = session.Current.Story.Flags.ToArray();
        var joinedParty = session.Current.Exploration!.Party;
        var surface = Field(31, new(30,37), joinedFlags, party: joinedParty); Complete(surface);
        Assert.Equal("ms-map31-flag830", surface.Current.Exploration!.Definition.Body.Setup!.Value);
        Assert.Contains(surface.Current.Exploration.AllEntities, entity => entity.Entity == new EntityRef("entity-136"));
        Accept(surface, new Move(ExplorationDirection.North)); Complete(surface);
        Assert.Equal(new MapPosition(30,36), surface.Current.Exploration!.PlayerEntity.Position);

        // Legal local return consumes the resulting flags/party through the real map init.
        var zynk = Field(39, new(4,13), joinedFlags, 1, joinedParty); Complete(zynk);
        Assert.Equal(new MapPosition(4,12), zynk.Current.Exploration!.Entities[new("entity-26")].Position);
        Accept(zynk, new Interact(new("entity-26"))); Complete(zynk);
        Assert.Contains(76, zynk.Current.Story.Flags); Assert.Contains(836, zynk.Current.Story.Flags);
        Assert.DoesNotContain(26, zynk.Current.Story.Flags); Assert.DoesNotContain(58, zynk.Current.Story.Flags);
        Assert.NotNull(zynk.Current.Exploration!.Entities[new("entity-26")].Follower);
        Accept(zynk, new Move(ExplorationDirection.South)); Complete(zynk);
        Assert.Equal(new MapPosition(4,14), zynk.Current.Exploration!.PlayerEntity.Position);
        Assert.True(zynk.Current.CanWaitAtInput);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void TownRestoredShopsOfferTheirRealStockAndPurchaseReturnsControl()
    {
        int[] flags = [..ArrivalFlags,22,54,533,833,830];
        foreach (var (entity, x, y, stock) in new[] {
            (129,27,16,new byte[] {63,64,78,79,38,39,49,50,91,92,28,29}),
            (138,26,16,new byte[] {0,1,2,3,5,4}) })
        {
            var initial = Selected.Value.Start.Party;
            var session = Field(31, new(x,y), flags, 1, initial.WithResources(initial.Actors, 100));
            Complete(session);
            Accept(session, new Interact(new($"entity-{entity}")));
            Complete(session, until: current => current.Story.Wait is ShopWait);
            var shop = ShopServiceTests.Wait(session);
            Assert.Equal(stock, shop.Definition.Stock);
            if (entity == 138)
            {
                var gold = session.Current.Exploration!.Party.Gold!.Value;
                var before = FieldInventory.Loadout(session.QueryPartyDetails()!.Members
                    .Single(row => row.Carried.Actor == new ActorRef("ally-0"))).Items.ToArray();
                ShopServiceTests.Buy(session, 0, new("ally-0"));
                var price = ShopServiceTests.Wait(session).Offer!.Price;
                ShopServiceTests.Pay(session);
                Assert.Equal(gold - price, session.Current.Exploration!.Party.Gold);
                var after = FieldInventory.Loadout(session.QueryPartyDetails()!.Members
                    .Single(row => row.Carried.Actor == new ActorRef("ally-0"))).Items;
                Assert.Equal(before.Count(item => item == 0) + 1, after.Count(item => item == 0));
                ShopServiceTests.Continue(session);
            }
            for (int i=0; i<4 && session.Current.Story.Wait is ShopWait menu; i++)
                Accept(session, new BackShop(menu.Token));
            Complete(session);
            Accept(session, new Move(ExplorationDirection.South)); Complete(session);
            Assert.Equal(new MapPosition(x,y+1), session.Current.Exploration!.PlayerEntity.Position);
            Assert.True(session.Current.CanWaitAtInput);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void TownPainterPictureAndIndependentArmSearchReturnControl()
    {
        int[] flags = [..ArrivalFlags,22,54,67,74,533,833,830];
        var painter = Field(31, new(29,7), flags, 1); Complete(painter);
        Accept(painter, new Interact(new("entity-136")));
        Complete(painter, until: current => current.Story.Wait is ChoiceWait);
        var choice = Assert.IsType<ChoiceWait>(painter.Current.Story.Wait);
        Accept(painter, new ChoiceHeldInput(choice.Token, false));
        Accept(painter, new AdvanceSimulation(choice.Token, 5));
        Accept(painter, new ChooseDialogue(choice.Token, true)); Complete(painter);
        Assert.Contains(832, painter.Current.Story.Flags);
        Assert.True(painter.Current.CanWaitAtInput);
        var picture = Field(31, new(29,6), painter.Current.Story.Flags.ToArray(), 1,
            painter.Current.Exploration!.Party); Complete(picture);
        Accept(picture, new Search(true));
        Complete(picture, until: current => current.Story.Wait is TickWait);
        var portrait = Assert.IsType<OpenPortraitWindow>(picture.Current.Story.PortraitWindow);
        Assert.Equal(52, portrait.Portrait); Assert.Equal(128, portrait.Flags);
        Complete(picture);
        Accept(picture, new Move(ExplorationDirection.South)); Complete(picture);
        Assert.Equal(new MapPosition(29,7), picture.Current.Exploration!.PlayerEntity.Position);

        var arm = Field(31, new(5,3), flags, 1); Complete(arm);
        Assert.DoesNotContain(832, arm.Current.Story.Flags);
        Assert.DoesNotContain(834, arm.Current.Story.Flags);
        Accept(arm, new Move(ExplorationDirection.North)); Complete(arm);
        Assert.Contains(834, arm.Current.Story.Flags); Assert.DoesNotContain(835, arm.Current.Story.Flags);
        Assert.Equal(new MapPosition(8,3), arm.Current.Exploration!.Entities[new("entity-137")].Position);
        // Keep this live visit: re-entering the town runs its ordinary reveal reset.
        var search = arm;
        Accept(search, new Move(ExplorationDirection.South)); Complete(search);
        Accept(search, new Move(ExplorationDirection.East)); Complete(search);
        Accept(search, new Move(ExplorationDirection.East)); Complete(search);
        Assert.Equal(new MapPosition(7,3), search.Current.Exploration!.PlayerEntity.Position);
        Accept(search, new Search(true));
        Complete(search, until: current => current.Story.Wait is ChoiceWait);
        choice = Assert.IsType<ChoiceWait>(search.Current.Story.Wait);
        Accept(search, new ChoiceHeldInput(choice.Token, false));
        Accept(search, new AdvanceSimulation(choice.Token, 5));
        Accept(search, new ChooseDialogue(choice.Token, true));
        Complete(search, until: current => current.Story.Wait is FieldTextWait { Text: 213 });
        Assert.Equal((byte)117, search.Current.Story.ItemReceipt!.Item);
        Assert.DoesNotContain(835, search.Current.Story.Flags);
        Complete(search); Assert.Contains(835, search.Current.Story.Flags);
        Assert.Contains(search.Current.Exploration!.Party.Actors,
            actor => actor.SourceLoadout?.Items.Contains((ushort)117) == true);
        Accept(search, new Move(ExplorationDirection.West)); Complete(search);
        Assert.Equal(new MapPosition(6,3), search.Current.Exploration!.PlayerEntity.Position);
        Assert.True(search.Current.CanWaitAtInput);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void RegionOnOrBeyondTheCropBoundaryActivatesWithoutAddingADeployableRow(int beyond)
    {
        var input = Admitted("hidden-spawns");
        var old = input.Definition.Encounters[input.Start.Encounter];
        var init = old.Initialization!;
        var region = new BattleActivationRegion(0,
            [new(0,0), new(0,old.Height + beyond), new(old.Width - 1,old.Height + beyond), new(old.Width - 1,0)]);
        var definition = new BattleDefinition(old.Encounter, old.Map, old.Width, old.Height,
            old.Terrain, old.Deployments, old.Spells.Values, old.Rewards,
            new([region], BattleRegionProgram.None, sourceCombatants: init.SourceCombatants,
                enemyCount: init.EnemyCount), outcome: old.Outcome);
        var before = BattleTurnFlow.Start(definition, input.Start);
        var after = BattleActivationRules.BeforeRound(before);
        Assert.True(after.Regions!.Flags[0]);
        Assert.Equal(old.Height, after.Definition.Height);
        Assert.All(after.Actors.Where(actor => actor.Position is not null),
            actor => Assert.True(actor.Position!.Y < old.Height));
        Assert.Equal(before.Actors.Select(actor => actor.Position), after.Actors.Select(actor => actor.Position));
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG",
        "SF2_OPENING_CONTENT", "SF2_ENTRY_CONTENT")]
    public void FourSelectedRolesReadAndMounCatalogResolvesWithoutFallback()
    {
        var admitted = Selected.Value;
        Assert.Contains("battle-33", admitted.Definition.Encounters.Keys);
        var mud = admitted.Definition.Encounters["battle-33"].Deployments
            .First(row => row.Definition.Physical?.Critical == PhysicalCriticalRule.OneIn8WithFrequentDoubleAndCounter);
        Assert.Equal(8, mud.Definition.Physical!.Critical.ChanceDenominator);
        Assert.Equal(2, mud.Definition.Physical.Critical.DamageBonusDenominator);
        Assert.Equal(16, mud.Definition.Physical.Critical.DoubleChanceDenominator);
        Assert.Equal(16, mud.Definition.Physical.Critical.CounterChanceDenominator);
        var world = admitted.Definition.Exploration!;
        Assert.Contains(new MapId("voyage-sea"), world.Maps.Keys);
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), admitted.Definition);
        Assert.Null(catalog.Error);
        foreach (int id in new[] { 2024, 2030, 2043, 2053, 2876, 4165 })
        {
            var names = world.TextTokens[id].Select((token, index) => (token, index))
                .Where(pair => pair.token.Kind == ExplorationTextTokenKind.MemberName && pair.token.Member is not null)
                .Select(pair => new DisplayNameBinding(pair.index, pair.token.Member!.Value,
                    world.MemberNames[pair.token.Member.Value], null)).ToArray();
            var resolved = catalog.Catalog!.Resolve(id, world, names, reflow: true);
            Assert.Null(resolved.Reason);
            Assert.Equal("zh-CN", resolved.EffectiveLocale);
        }
        var opening = OpeningSequenceReader.Read(PrivateInputFactAttribute.RequireInput("SF2_OPENING_CONTENT"));
        var openingSession = Assert.IsType<SessionStarted>(opening.Outcome).Session;
        Assert.Null(DisplayCatalogReader.Read(File.ReadAllBytes(opening.Catalog), openingSession.Definition).Error);
        var entry = EntryPresentationReader.Read(PrivateInputFactAttribute.RequireInput("SF2_ENTRY_CONTENT"));
        Assert.NotEmpty(entry.Images);
        Assert.NotEmpty(entry.Dialogue);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void OrdinaryMounDoorRunsTheBeforeSceneAndPaidEgressReturnsToThePriorChurch()
    {
        var session = Field(74, new(3,24), [..ArrivalFlags, 433]);
        Complete(session);
        Accept(session, new Move(ExplorationDirection.South));
        Complete(session, until: current => current.HasBattleControl);
        Assert.Equal("battle-33", session.Current.Battle.Definition.Encounter);
        Assert.Contains(483, session.Current.Story.Flags);
        Assert.Contains(831, session.Current.Story.Flags);
        Assert.Contains(22, session.Current.Story.Flags);
        Assert.DoesNotContain(82, session.Current.Story.Flags);
        Assert.DoesNotContain(533, session.Current.Story.Flags);
        Assert.Equal(new MapId("map-15"), session.Current.Story.EgressMap);
        for (int turn = 0; session.Current.Selection!.Actor != new ActorRef("ally-0"); turn++)
        {
            Assert.True(turn < 12);
            Accept(session, new Confirm()); Accept(session, new ChooseAction(SessionAction.Stay));
            Accept(session, new Confirm()); Complete(session, until: current => current.HasBattleControl);
        }
        var leader = session.Current.Battle.GetActor(new("ally-0"));
        Assert.True(leader.Mp >= 8);
        Accept(session, new Confirm()); Accept(session, new SelectSpell(new("egress",1)));
        Accept(session, new SelectTarget(leader.Actor)); Accept(session, new Confirm());
        Assert.Equal(leader.Mp - 8, session.Current.Battle.GetActor(leader.Actor).Mp);
        Complete(session);
        Assert.Equal(new MapId("map-15"), session.Current.Exploration!.Map);
        Assert.Contains(831, session.Current.Story.Flags);
        Assert.Contains(22, session.Current.Story.Flags);
        Assert.DoesNotContain(533, session.Current.Story.Flags);
        var cold = ColdRestore(session);
        Accept(cold, new Move(ExplorationDirection.South)); Complete(cold);
        Assert.True(cold.Current.CanWaitAtInput);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void SettledMounBasementReturnsSavesAndColdSessionAcceptsTheNextWalk()
    {
        var session = Field(39, new(3,21), [..ArrivalFlags, 22,54,533,833,830]);
        Complete(session);
        var flags = session.Current.Story.Flags.ToArray();
        var party = session.Current.Exploration!.Party;
        // The admitted arrival is on a diagonal staircase: horizontal input
        // follows its slope, then the reverse step reaches the original warp.
        Accept(session, new Move(ExplorationDirection.East)); Complete(session);
        Assert.Equal(new MapId("map-39"), session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(4,22), session.Current.Exploration.PlayerEntity.Position);
        Accept(session, new Move(ExplorationDirection.West)); Complete(session);
        Assert.Equal(new MapId("map-31"), session.Current.Exploration!.Map);
        Assert.Equal(flags, session.Current.Story.Flags);
        Assert.Equal(party.Gold, session.Current.Exploration.Party.Gold);
        Assert.Equal(party.Actors, session.Current.Exploration.Party.Actors);
        var cold = ColdRestore(session);
        Accept(cold, new Move(ExplorationDirection.South)); Complete(cold);
        Assert.Equal(new MapId("map-31"), cold.Current.Exploration!.Map);
        Assert.True(cold.Current.CanWaitAtInput);
        Assert.Equal(flags, cold.Current.Story.Flags);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void MounPriestUsesTheLocalChurchAnchorAndReturnsToSaveableFieldControl()
    {
        var anchor = Selected.Value.Definition.Exploration!.Maps[new("map-31")].ChurchSavepoint!;
        var session = Field(31, anchor.Position, [..ArrivalFlags,22,54,533,833,830], anchor.Facing);
        Complete(session);
        var party = session.Current.Exploration!.Party;
        Accept(session, new Interact(new("entity-135")));
        Complete(session, until: current => current.Story.Wait is ChurchWait);
        var menu = Assert.IsType<ChurchWait>(session.Current.Story.Wait);
        Assert.Equal(new MapId("map-15"), session.Current.Story.EgressMap);
        Accept(session, new LeaveChurch(menu.Token, Save: true)); Complete(session);
        Assert.Equal(party.Gold, session.Current.Exploration!.Party.Gold);
        Assert.Equal(party.Actors, session.Current.Exploration.Party.Actors);
        session = ColdRestore(session);
        byte[]? bytes = null;
        var saved = session.RecordChurchSnapshot(session.Current.SessionId, session.Current.Revision, data =>
        {
            bytes = OpeningSaveJson.WriteRecord(new FieldSnapshotRecord(1,1,DateTimeOffset.UnixEpoch,data));
            return true;
        });
        Assert.Null(saved.Error);
        Assert.NotNull(bytes);
        Assert.Equal(new MapId("map-31"), session.Current.Story.EgressMap);
        var record = Assert.IsType<FieldSnapshotRecord>(OpeningSaveJson.ReadRecord(bytes,1));
        var cold = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(session.Definition,record,session.Rules)).Session;
        Accept(cold, new Move(ExplorationDirection.South)); Complete(cold);
        Assert.NotEqual(anchor.Position, cold.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(new MapId("map-31"), cold.Current.Story.EgressMap);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void OrdinaryLeaderVictoryCompletesAfterPopulationAndColdFieldInput()
    {
        var admitted = Selected.Value;
        var old = admitted.Start.Party;
        // Declared legal controlled start, not a naturally levelled campaign: retain
        // source classes/equipment, initialize the declared force at supported level40.
        // After session creation, only ordinary commands change resources and seeds.
        int[] members = [0,1,4,7,9,10,11,19,20,21,23];
        var initialized = members.Append(22).Select(member => new ActorRef($"ally-{member}")).ToArray();
        uint seed = 123;
        var actors = old.Actors.Select(actor => initialized.Contains(actor.Actor)
            ? OpeningPartyInitialization.Initialize(admitted.Definition.Encounters["battle-33"].Deployments
                .First(row => row.Actor == actor.Actor), 40, ref seed) : actor).ToArray();
        var party = new BattleStartInput(old.Encounter, actors, seed, 456, old.Gold, old.NewBattle,
            members.Select(member => new ActorRef($"ally-{member}")), old.ItemCustody);
        int[] flags = [..ArrivalFlags.Where(flag => flag < 32 || flag >= 62),
            ..members, ..members.Select(member => member + 32), 526,724,820,841,433];
        var session = Field(74, new(3,24), flags, party: party);
        Complete(session);
        Accept(session, new Move(ExplorationDirection.South));
        Complete(session, until: current => current.HasBattleControl);
        Assert.DoesNotContain(533, session.Current.Story.Flags);
        var texts = new List<(int Id, int? Speaker)>();
        int attacks = 0;
        var route = new List<string>();
        for (int turn = 0; session.Current.Exploration is null; turn++)
        {
            Assert.True(turn < 256, $"bounded victory route exceeded: {string.Join(";", route.TakeLast(3))}; enemies=" + string.Join(";", session.Current.Battle.Actors.Where(a => !a.IsAlly && a.Hp > 0).Select(a => $"{a.Actor}:{a.Hp}@{a.Position}")));
            var battle = session.Current.Battle;
            var actor = session.Current.Selection!.Actor;
            route.Add($"{turn}:{actor}:" + string.Join(";", battle.Actors.Where(a => a.IsAlly && a.Position is not null).Select(a => $"{a.Actor}={a.Hp}/{a.MaxHp}@{a.Position},att{a.Attack},def{a.Defense}")));
            // Bowie, Sarah, Higins and Frayja hold the entrance; the other eight
            // advance through the ordinary range/path queries to clear the battle.
            if (actor.Value is not ("ally-0" or "ally-1" or "ally-19" or "ally-22"))
            {
                var enemies = battle.Actors.Where(enemy => enemy.ProcessingOrder >= 128 &&
                    enemy.Hp > 0 && enemy.Position is not null).ToArray();
                var range = session.QueryBattleMovementRange()!;
                var target = enemies.OrderBy(enemy => Distance(range.Origin, enemy.Position!))
                    .ThenBy(enemy => enemy.ProcessingOrder).First();
                var destination = range.Destinations.OrderBy(cell => Distance(cell, target.Position!))
                    .ThenBy(cell => Distance(cell, range.Origin)).ThenBy(cell => cell.Y).ThenBy(cell => cell.X).First();
                var path = BattleMovement.Preview(battle, actor, destination).Path;
                for (int step = 1; step < path.Count; step++)
                {
                    var from = path[step - 1]; var to = path[step];
                    Accept(session, new Move(to.X > from.X ? ExplorationDirection.East :
                        to.X < from.X ? ExplorationDirection.West :
                        to.Y > from.Y ? ExplorationDirection.South : ExplorationDirection.North));
                    Complete(session, until: current => current.BattleMovement is null && current.HasBattleControl);
                }
            }
            Accept(session, new Confirm());
            var choices = session.QueryBattleChoices().Actions;
            var healing = choices.Where(choice => choice.Enabled && choice.Action.Kind == BattleActionKind.Healing)
                .OrderByDescending(choice => choice.Action.Spell!.Value.Level)
                .SelectMany(choice => choice.Targets.Where(target => target.Enabled)
                    .Select(target => (choice, target)))
                .FirstOrDefault(pair => pair.choice.Action.Spell == new SpellRef("aura", 4)
                    ? battle.Actors.Any(a => a.IsAlly && a.Position is not null && a.Hp > 0 && a.Hp * 2 < a.MaxHp)
                    : battle.GetActor(pair.target.Actor).Hp * 2 < battle.GetActor(pair.target.Actor).MaxHp);
            var physical = choices.First(choice => choice.Action.Kind == BattleActionKind.Physical);
            var victim = physical.Targets.Where(target => target.Enabled)
                .OrderByDescending(target => target.Actor == new ActorRef("enemy-0")).FirstOrDefault();
            var spell = choices.Where(choice => choice.Enabled && choice.Action.Kind == BattleActionKind.AttackSpell)
                .OrderByDescending(choice => choice.Action.Spell!.Value.Level)
                .SelectMany(choice => choice.Targets.Where(target => target.Enabled)
                    .OrderByDescending(target => target.Actor == new ActorRef("enemy-0"))
                    .Select(target => (choice, target))).FirstOrDefault();
            if (healing.choice is not null)
            {
                Accept(session, new SelectBattleAction(healing.choice.Action));
                Accept(session, new SelectTarget(healing.target.Actor));
            }
            else if (spell.choice is not null)
            {
                Accept(session, new SelectBattleAction(spell.choice.Action));
                Accept(session, new SelectTarget(spell.target.Actor)); attacks++;
            }
            else if (physical.Enabled && victim is not null)
            {
                Accept(session, new ChooseAction(SessionAction.PhysicalAttack));
                Accept(session, new SelectTarget(victim.Actor)); attacks++;
            }
            else Accept(session, new ChooseAction(SessionAction.Stay));
            FinishBattleScenes(session, Accept(session, new Confirm()));
            Complete(session, texts, current => current.HasBattleControl || current.CanWaitAtInput);
        }
        Assert.True(attacks > 0);
        Assert.True(session.Current.Exploration!.Map == new MapId("map-31"), string.Join("\\n", route.TakeLast(5)));
        Assert.All(Enumerable.Range(2876,19), id => Assert.Contains(texts, row => row.Id == id));
        Assert.Contains(533, session.Current.Story.Flags); Assert.DoesNotContain(433, session.Current.Story.Flags);
        Assert.Contains(831, session.Current.Story.Flags); Assert.Contains(833, session.Current.Story.Flags);
        Assert.DoesNotContain(830, session.Current.Story.Flags); Assert.DoesNotContain(26, session.Current.Story.Flags);
        Assert.DoesNotContain(76, session.Current.Story.Flags);
        Assert.Contains(22, session.Current.Story.Flags); Assert.Contains(54, session.Current.Story.Flags);
        Assert.DoesNotContain(82, session.Current.Story.Flags);
        Assert.DoesNotContain(session.Current.Exploration.AllEntities, entity => entity.Origin is ResidentEntityOrigin);
        Assert.DoesNotContain(session.Current.Exploration.AllEntities, entity => entity.Entity.Value is "entity-128" or "entity-26");
        Assert.Equal(members.Append(22).Order(), MapPartyMembership.Rebuild(session.Current.Story.Flags,
            admitted.Definition.Exploration!.PartyFlags!).Active);
        Assert.True(session.Current.Exploration.Party.Actors.Single(actor => actor.Actor == new ActorRef("ally-0")).Hp > 0);
        var returned = session.Current.Exploration;
        Accept(session, new Move(ExplorationDirection.South)); Complete(session);
        Assert.NotEqual(returned.PlayerEntity.Position, session.Current.Exploration!.PlayerEntity.Position);
        var cold = ColdRestore(session);
        Assert.Equal(session.Current.Story.Flags, cold.Current.Story.Flags);
        // ColdRestore already requires identical re-encoded record bytes. Compare
        // values here too: restored loadouts/known-spell collections are new objects.
        Assert.Equal(session.Current.Exploration.Party.Actors.Count, cold.Current.Exploration!.Party.Actors.Count);
        foreach (var (before, after) in session.Current.Exploration.Party.Actors.Zip(cold.Current.Exploration.Party.Actors))
        {
            Assert.Equal(before with { Progress = null, SourceLoadout = null }, after with { Progress = null, SourceLoadout = null });
            var empty = Array.Empty<SpellRef>();
            Assert.Equal(before.Progress! with { Spells = empty, SourceLoadout = null },
                after.Progress! with { Spells = empty, SourceLoadout = null });
            Assert.Equal(before.Progress!.Spells, after.Progress!.Spells);
            Assert.Equal(before.SourceLoadout!.Items, after.SourceLoadout!.Items);
            Assert.Equal(before.SourceLoadout.Spells, after.SourceLoadout.Spells);
            Assert.Equal(before.Progress.SourceLoadout!.Items, after.Progress.SourceLoadout!.Items);
            Assert.Equal(before.Progress.SourceLoadout.Spells, after.Progress.SourceLoadout.Spells);
        }
        Accept(cold, new Move(ExplorationDirection.North)); Complete(cold);
        Assert.Equal(returned.PlayerEntity.Position, cold.Current.Exploration!.PlayerEntity.Position);
        Assert.True(cold.Current.CanWaitAtInput);

        static int Distance(MapPosition left, MapPosition right) => Math.Abs(left.X - right.X) + Math.Abs(left.Y - right.Y);
    }
    private static GameSession Field(int id, MapPosition position, int[] flags, byte facing = 3, BattleStartInput? party = null)
    {
        var admitted = Selected.Value;
        var map = admitted.Definition.Exploration!.Maps[new($"map-{id}")];
        var palette = map.BasePalette!;
        var start = new ExplorationStartInput(map.Map, new("entity-0"), position, facing, 32, flags,
            party ?? admitted.Start.Party, display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2,0,0), stepCounter: 0, egressMap: new("map-15"));
        var outcome = GameSession.Start(admitted.Definition, start);
        Assert.True(outcome is SessionStarted, (outcome as SessionStartFailed)?.Failure.ToString());
        var result = (SessionStarted)outcome;
        Assert.Null(result.Result.Failure);
        return result.Session;
    }
}
