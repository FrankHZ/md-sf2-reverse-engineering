using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.JaroConversionTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle32RulesTests
{
    [Fact]
    public void InterveningEncounterOverwritesOrClearsTheSingleRetainedSlot()
    {
        var (_, context, source, target, prior) = CarryContext();
        var absent = target.WithDeployments(target.Deployments.Where(row => row.ProcessingOrder != 143));
        var empty = new EngineBattleState(absent, context.Battle.Actors.Where(a => a.ProcessingOrder != 143),
            0, 0, 0, [], 0, 0);
        var cleared = RetainedEnemySlot.Capture(empty, prior)!;
        Assert.True(RetainedEnemySlot.Same(prior.Clear(), cleared));
        Assert.Equal(prior.Actor.PrimaryOrder, cleared.Actor.PrimaryOrder);
        Assert.Equal(prior.Actor.Attack, cleared.Actor.Attack);
        var replacement = source with { Definition = target.Deployments.First(d => d.Faction == BattleFaction.Enemy).Definition };
        var replacementBattle = new BattleDefinition("intervening", target.Map, 20, 20, target.Terrain, [replacement], []);
        var live = new BattleActorState(replacement, 3, 0, null, new(3, 4), null, null, activationWord: 1);
        var overwritten = RetainedEnemySlot.Capture(new(replacementBattle, [live], 0, 0, 0, [], 0, 0), cleared)!;
        Assert.Equal("intervening", overwritten.Encounter);
        Assert.Equal(3, overwritten.Actor.Hp);
        Assert.False(overwritten.Cleared);
        var bound = prior.Bind(target);
        var inputs = context.Battle.Actors.Select(a => new BattleActorStartInput(a.Actor, a.Hp, a.Mp,
            a.Exp, a.Kills, a.Defeats, a.Status, null, a.Progress, a.SourceLoadout)).ToArray();
        Assert.Equal("retained-enemy-context", Assert.Throws<BattleRuleException>(() => BattleTurnFlow.Start(bound,
            new(target.Encounter, inputs, 0, 0, 0, context.Battle.StartPolicy))).Code);
    }

    private static readonly EntityRef Keeper = new("entity-128");

    private static GameSession RetreatWithThirteen()
    {
        var (basis, context, _, target, _) = CarryContext(full: true);
        target = target.WithOutcome(target.Outcome!, retreatItems: [new(115, "Authored escape item")]);
        var defaults = target.Deployments.Select(d => new BattleActorStartInput(d.Actor, d.Definition.MaxHp, d.Definition.MaxMp,
            null, null, null, 0, null)).ToArray();
        // Give the authored retreat map a Caravan caller directly in front of the player.
        var world = basis.Exploration!;
        var maps = world.Maps.Values.Select(m => m.Map.Value != "map-3" ? m :
            new ExplorationMapDefinition(m.Map, m.Layout, m.Traversal,
                [new(Keeper, new(32, 12), 3, 32, Sprite: 135)],
                [new(ExplorationEventKind.Interact, null, null, Keeper, new("caravan", 0))],
                population: m.Population, basePalette: m.BasePalette, viewAreas: m.ViewAreas));
        var exploration = new ExplorationDefinition(maps, [.. world.Programs.Values,
            new("caravan", [new OpenCaravan(), new EndProgram()])],
            provenance: world.Provenance, partyFlags: world.PartyFlags, visuals: world.Visuals);
        var definition = new ScenarioDefinition(basis.Package, basis.Encounters.Values.Select(e => e.Encounter == target.Encounter ? target : e),
            exploration: exploration, encounterStarts: [new(target.Encounter, defaults, 0, 0, 0)])
        {
            SaveRecipeRevision = 1,
            FieldPreparation = new([new(61, "Rare item", true, false)]),
        };
        var flags = Enumerable.Range(0, 12).Append(13).Concat(Enumerable.Range(32, 12)).Concat(context.Story.Flags.Where(f => f >= 64)).Append(386).ToArray();
        var inputs = context.Battle.Actors.Select(a => a.ProcessingOrder == 143 ? defaults.Single(d => d.Actor == a.Actor) :
            new BattleActorStartInput(a.Actor, a.Hp, a.Mp, a.Exp, a.Kills, a.Defeats, a.Status, null, a.Progress,
                a.Actor.Value == "ally-0" ? new([115, 61, 127, 127], [63, 63, 63, 63]) : a.SourceLoadout, a.ActivationWord, a.Initialized)).ToArray();
        var battle = BattleTurnFlow.Start(target, new(target.Encounter, inputs, 1, 2, 400, context.Battle.StartPolicy,
            Enumerable.Range(0, 12).Select(i => new ActorRef("ally-" + i)), context.Battle.ItemCustody, storyFlags: flags));
        var initial = new SessionSnapshot(Guid.NewGuid(), 0, 0, new ActiveBattle(battle, null),
            context.Story.Copy(null, flags: flags, partyLists: MapPartyMembership.Rebuild(flags, definition.Exploration!.PartyFlags!),
                fieldPlayer: context.Story.FieldPlayer! with { RetainedAllies = [], RetainedEnemy143 = RetainedEnemySlot.Capture(battle, null) }),
            SessionStopReason.SimulationWait);
        var converted = BattleStoryOperations.JoinAi(BattleStoryOperations.Convert(initial, new(143, 23), []), new(23, 1), []);
        var slots = target.Initialization!.SourceCombatants;
        Assert.Equal(battle.Visuals!.Resolve(slots[143]), converted.Battle.Visuals!.Resolve(slots[23]));
        Assert.Equal(13, converted.Story.PartyLists!.Active.Count);
        var ready = BattleSaveFixture.At(converted.Battle.With(round: 1, queue: [new(new("ally-0"), 20), new(null, 255)], cursor: 0), converted.Story);
        var returned = BattleSaveReturnTests.End(definition, ready, BattleOutcomeKind.Retreat);
        Assert.Equal(13, returned.Exploration!.Party.ActiveAllies!.Count);
        var captured = SettledFieldSnapshotTests.Capture(definition, returned);
        var record = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, new(captured))), 1);
        var cold = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, record, RuleCompositions.Sf2())).Session;
        Assert.Equal(13, cold.Current.Exploration!.Party.ActiveAllies!.Count);
        Assert.Equal(12, definition.Exploration.PartyFlags!.Capacity);
        Assert.Contains(23, cold.Current.Story.Flags);
        Assert.Contains(55, cold.Current.Story.Flags);
        Assert.DoesNotContain(45, cold.Current.Story.Flags);
        Assert.Contains(13, cold.Current.Story.PartyLists!.Reserve);
        Assert.True(RetainedEnemySlot.Converted(cold.Current.Exploration.Party.RetainedEnemy143, cold.Current.Story.Flags));
        Assert.Contains(cold.Current.Exploration.Party.Actors, a => a.Actor.Value == "ally-13" && a.Initialized == true && a.Hp > 0);
        return cold;
    }

    private static CaravanWait Wait(GameSession session) => Assert.IsType<CaravanWait>(session.Current.Story.Wait);
    private static void Select(GameSession session, int member) =>
        Accept(session, new SelectCaravanMember(Wait(session).Token, member));
    private static void Back(GameSession session) => Accept(session, new BackCaravan(Wait(session).Token));

    [Fact]
    public void CaravanCannotReplaceConvertedMemberAtThirteenAndReliefStillCancels()
    {
        var session = RetreatWithThirteen();
        var original = session.Current.Exploration!.Party;
        Accept(session, new Interact(Keeper));
        Accept(session, new ChooseCaravan(Wait(session).Token, CaravanAction.Join));
        Select(session, 13);
        Assert.Equal(CaravanPhase.Relief, Wait(session).Phase);
        var before = session.Current;
        var rejected = Send(session, new SelectCaravanMember(Wait(session).Token, 23));
        Assert.Equal(SessionStopReason.Rejected, rejected.StopReason);
        Assert.Equal("caravan-member-selection", rejected.Failure!.Code);
        Assert.Empty(rejected.Observations);
        Assert.Same(before, session.Current);
        Assert.Same(before, rejected.Snapshot);
        Back(session);
        Assert.Equal(CaravanPhase.Member, Wait(session).Phase);
        Assert.Null(Wait(session).Member);
        Select(session, 13);
        Select(session, 0);
        Assert.Equal(CaravanResult.LeaderRequired, Wait(session).Result);
        Assert.Same(original, session.Current.Exploration!.Party);
        var cold = CloseAndRecord(session, original, original.ActiveAllies!);
        Assert.Contains(55, cold.Current.Story.Flags);
        Assert.DoesNotContain(45, cold.Current.Story.Flags);
        AssertRetry(cold);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CaravanCanExchangeAnotherMemberAtThirteenOrRelieveJaroAfterPurge(bool purgeFirst)
    {
        var session = RetreatWithThirteen();
        var original = session.Current.Exploration!.Party;
        Accept(session, new Interact(Keeper));
        if (purgeFirst)
        {
            Accept(session, new ChooseCaravan(Wait(session).Token, CaravanAction.Purge));
            Select(session, 7);
            Accept(session, new ContinueCaravan(Wait(session).Token));
            Back(session);
        }
        Accept(session, new ChooseCaravan(Wait(session).Token, CaravanAction.Join));
        Select(session, 13);
        Select(session, purgeFirst ? 23 : 7);
        Assert.Equal(CaravanResult.Joined, Wait(session).Result);
        var active = Enumerable.Range(0, 12).Except([7]).Append(13);
        if (!purgeFirst) active = active.Append(23);
        var cold = CloseAndRecord(session, original, active.Select(i => new ActorRef("ally-" + i)));
        Assert.Contains(7, cold.Current.Story.PartyLists!.Reserve);
        Assert.Equal(!purgeFirst, cold.Current.Story.Flags.Contains(55));
        Assert.Contains(45, cold.Current.Story.Flags);
        AssertRetry(cold);
    }

    [Fact]
    public void CaravanCanPurgeConvertedMemberDirectlyToTwelve()
    {
        var session = RetreatWithThirteen();
        var original = session.Current.Exploration!.Party;
        Accept(session, new Interact(Keeper));
        Accept(session, new ChooseCaravan(Wait(session).Token, CaravanAction.Purge));
        Select(session, 23);
        Assert.Equal(CaravanResult.Purged, Wait(session).Result);
        var cold = CloseAndRecord(session, original, original.ActiveAllies!.Take(12));
        Assert.Contains(23, cold.Current.Story.PartyLists!.Reserve);
        Assert.DoesNotContain(55, cold.Current.Story.Flags);
        AssertRetry(cold);
    }

    private static GameSession CloseAndRecord(GameSession session, BattleStartInput original, IEnumerable<ActorRef> expected)
    {
        Accept(session, new ContinueCaravan(Wait(session).Token));
        Back(session);
        Back(session);
        Assert.True(session.Current.CanWaitAtInput);
        var cold = SettledFieldSnapshotTests.RecordAndContinue(session);
        Assert.Contains(23, cold.Current.Story.Flags);
        Assert.Equal(session.Current.Story.Flags, cold.Current.Story.Flags);
        var party = cold.Current.Exploration!.Party;
        Assert.Equal(expected, party.ActiveAllies);
        var before = FieldPartySnapshot.Capture(session.Definition, original);
        var after = FieldPartySnapshot.Capture(session.Definition, party);
        Assert.True((before with { ActiveAllies = after.ActiveAllies }).SameValues(after));
        return cold;
    }

    [Fact]
    public void ActualConversionCanRetreatAndColdSaveThirteenBeforeRetryTrimsTheFormation() =>
        AssertRetry(RetreatWithThirteen());

    [Fact]
    public void RareDropAfterConversionCarriesOneDealThroughFieldSaveAndRetry()
    {
        var session = RetreatWithThirteen();
        var before = session.Current;
        var party = before.Exploration!.Party;
        var leader = new ActorRef("ally-0");
        Assert.Equal("field-stale-item", Send(session, new FieldDrop(leader, 0, 115)).Failure!.Code);
        Assert.Same(before, session.Current);

        Accept(session, new FieldDrop(leader, 0, 61));
        var changed = session.Current.Exploration!.Party;
        Assert.Same(before.Story, session.Current.Story);
        Assert.Same(party.RetainedEnemy143, changed.RetainedEnemy143);
        Assert.Equal(party.Gold, changed.Gold);
        Assert.Equal(party.ItemCustody!.OnceFlags, changed.ItemCustody!.OnceFlags);
        Assert.Equal(party.ItemCustody.Deals[1], changed.ItemCustody.Deals[1]);
        Assert.Equal(1, changed.ItemCustody.Deals[61]);
        Assert.DoesNotContain((ushort)61, changed.Actors.Single(a => a.Actor == leader).SourceLoadout!.Items);

        var cold = SettledFieldSnapshotTests.RecordAndContinue(session);
        Assert.True(FieldPartySnapshot.Capture(session.Definition, changed).SameValues(
            FieldPartySnapshot.Capture(session.Definition, cold.Current.Exploration!.Party)));
        var retry = AssertRetry(cold);
        Assert.Equal(1, retry.ItemCustody!.Deals[61]);
        Assert.DoesNotContain((ushort)61, retry.GetActor(leader).SourceLoadout!.Items);
    }

    private static EngineBattleState AssertRetry(GameSession cold)
    {
        var definition = cold.Definition;
        var route = definition.Exploration!.Maps.Values.SelectMany(m => m.Battles).Single();
        var entering = cold.Current.WithStory(cold.Current.Story.Copy(null, enteringBattle: route, continuation: ProgramContinuation.BattleStartFinished));
        var retry = BattleEntry.Continue(definition, entering, [], RuleCompositions.Sf2());
        Assert.Contains(23, retry.Story.Flags);
        Assert.DoesNotContain(55, retry.Story.Flags);
        Assert.Equal(cold.Current.Story.PartyLists!.Active.Take(12), retry.Story.PartyLists!.Active);
        Assert.Equal(0, retry.Battle.Actors.Single(a => a.ProcessingOrder == 143).Hp);
        Assert.Null(retry.Battle.Actors.Single(a => a.ProcessingOrder == 143).Position);
        return retry.Battle;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(true, true, EnemyTargeting.Super, EnemyTargeting.Ouch)]
    [InlineData(false, false, EnemyTargeting.Hard, EnemyTargeting.Super)]
    [InlineData(false, false, EnemyTargeting.Super, EnemyTargeting.Hard, true)]
    [InlineData(false, false, EnemyTargeting.Normal, EnemyTargeting.Normal, true)]
    public void PaidRetreatFieldColdReadResourceChangeAndFormationPreserveTheSourceSlot(bool muddled, bool clear,
        EnemyTargeting origin = EnemyTargeting.Normal, EnemyTargeting next = EnemyTargeting.Normal, bool orders = false)
    {
        var (basis, context, _, target, carry) = CarryContext(origin: origin);
        if (muddled)
        {
            // Produce the carried status through the actual spell effect, not a save edit.
            var spell = new SpellRef("muddle", 1);
            var caster = new BattleDeploymentDefinition(new(new("caster"), BattleClassRule.Ordinary,
                1, 20, 10, 5, 5, 5, false, 5, [spell]), BattleFaction.Ally, 0,
                BattleControl.Player, null, new(6, 7));
            var source = new BattleDefinition(carry.Encounter, target.Map, 20, 20, target.Terrain,
                [caster, carry.Deployment], [], target.Rewards, supportSpells: [new(spell, 6, 1, 2, 1)]);
            var before = new EngineBattleState(source,
                [new(caster, 20, 10, 0, caster.Position, 0, 0), carry.Rebuild(carry.Deployment)],
                4010u << 16, 0, 1, [], 0, 400);
            var action = BattleActionRules.Prepare(new Sf2SupportSpellAction(), before, caster.Actor, caster.Position,
                new(BattleActionKind.SupportSpell, spell), carry.Deployment.Actor, new Sf2BattleProgressionRule());
            var reaction = Assert.Single(action.Reactions);
            Assert.Equal(BattleReactionKind.Status, reaction.Kind);
            var affected = action.ApplyReaction(action.ApplySpellCost(action.Prepared), reaction);
            Assert.Equal(4, affected.GetActor(caster.Actor).Mp);
            carry = RetainedEnemySlot.Capture(affected, null)!;
            Assert.Equal(0x30, carry.Actor.Status);
            if (clear)
            {
                var absent = source.WithDeployments([caster]);
                carry = RetainedEnemySlot.Capture(new(absent, [affected.GetActor(caster.Actor)],
                    affected.MainSeed, 0, 1, [], 0, 400), carry)!;
                Assert.True(carry.Cleared);
                Assert.Equal(0x30, carry.Actor.Status);
            }
        }
        var encounter = carry.Bind(target).WithOutcome(target.Outcome!, retreatItems: [new(115, "Authored escape item")]);
        var definition = new ScenarioDefinition(basis.Package,
            basis.Encounters.Values.Select(e => e.Encounter == target.Encounter ? target.WithOutcome(target.Outcome!, retreatItems: [new(115, "Authored escape item")]) : e),
            exploration: basis.Exploration, encounterStarts: [new(target.Encounter, target.Deployments.Select(d =>
                new BattleActorStartInput(d.Actor, d.Definition.MaxHp, d.Definition.MaxMp, null, null, null, 0, null)), 0, 0, 0)]) { SaveRecipeRevision = 1 };
        var leader = context.Battle.Actors.First(a => a.IsAlly);
        var actors = context.Battle.Actors.Select(a => a.Actor == leader.Actor
            ? a.With(sourceLoadout: new([115, 127, 127, 127], [63, 63, 63, 63]), status: 0)
            : a.ProcessingOrder == 143 ? carry.Rebuild(encounter.Deployments.Single(d => d.ProcessingOrder == 143)) : a).ToArray();
        var battle = new EngineBattleState(encounter, actors, 1, 2, 1, [new(leader.Actor, 20), new(null, 255)], 0, 400,
            context.Battle.StartPolicy, new(new bool[16], 0), itemCustody: context.Battle.ItemCustody);
        if (orders) battle = battle.With(itemCustody: battle.ItemCustody!.WithMithrilOrders(new([69, 0, 43, 0])));
        var flags = context.Story.Flags.Concat([23, 386]).ToArray();
        var story = context.Story.Copy(null, flags: flags, partyLists: MapPartyMembership.Rebuild(flags, definition.Exploration!.PartyFlags!),
            fieldPlayer: context.Story.FieldPlayer! with { RetainedEnemy143 = carry, NextEnemyTargeting = next });
        var returned = BattleSaveReturnTests.End(definition, BattleSaveFixture.At(battle, story), BattleOutcomeKind.Retreat);
        Assert.DoesNotContain((ushort)115, returned.Exploration!.Party.Actors.Single(a => a.Actor == leader.Actor).SourceLoadout!.Items);
        Assert.True(RetainedEnemySlot.Same(carry, returned.Exploration.Party.RetainedEnemy143));
        var captured = SettledFieldSnapshotTests.Capture(definition, returned);
        var record = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, new(captured))), 1);
        var cold = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, record, RuleCompositions.Sf2())).Session;
        Assert.True(RetainedEnemySlot.Same(carry, cold.Current.Exploration!.Party.RetainedEnemy143));
        var party = cold.Current.Exploration.Party;
        var changed = FieldInventory.Replace(party, [party.Actors.Single(a => a.Actor == leader.Actor) with { Mp = 1 }]);
        Assert.Same(party.RetainedEnemy143, changed.RetainedEnemy143);
        var service = new SessionSnapshot(cold.Current.SessionId, 0, 0, new ActiveExploration(cold.Current.Exploration.WithParty(changed)),
            cold.Current.Story.Copy(null, new CaravanWait(new(1))), SessionStopReason.PlayerInput);
        var menu = CaravanService.Submit(definition, service, new ChooseCaravan(new(1), CaravanAction.Join), RuleCompositions.Sf2());
        Assert.Null(menu.Failure);
        var joined = CaravanService.Submit(definition, menu.Snapshot,
            new SelectCaravanMember(menu.Snapshot.Story.Wait!.Token, 23), RuleCompositions.Sf2());
        Assert.Null(joined.Failure);
        Assert.Contains(55, joined.Snapshot.Story.Flags);
        Assert.Same(changed.RetainedEnemy143, joined.Snapshot.Exploration!.Party.RetainedEnemy143);
        var route = definition.Exploration.Maps.Values.SelectMany(m => m.Battles).Single();
        var entering = cold.Current.WithStory(cold.Current.Story.Copy(null, enteringBattle: route, continuation: ProgramContinuation.BattleStartFinished));
        var retry = BattleEntry.Continue(definition, entering, [], RuleCompositions.Sf2());
        var retained = retry.Battle.Actors.Single(a => a.ProcessingOrder == 143);
        Assert.Equal(battle.ItemCustody!.MithrilOrders, retry.Battle.ItemCustody!.MithrilOrders);
        Assert.Equal(next, retry.Battle.StartPolicy!.EnemyTargeting);
        Assert.Equal(origin == EnemyTargeting.Super, retained.SuperBase);
        Assert.Equal(carry.Actor.Attack, retained.Attack);
        Assert.Equal(clear ? 0 : 5, retained.Hp);
        Assert.Equal(clear ? 15 : 2, retained.Deployment.Initialization!.PrimaryRegion);
        Assert.Equal(muddled ? 0x30 : 0, retained.Status);
        Assert.Equal(clear ? null : new MapPosition(7, 7), retained.Position);
        var missing = captured with { Party = captured.Party with { RetainedEnemy143 = null } };
        Assert.Equal("save-retained-enemy-missing", Assert.Throws<BattleRuleException>(() => missing.Build(definition, RuleCompositions.Sf2())).Code);
    }

    [Theory]
    [InlineData(EnemyTargeting.Super, EnemyTargeting.Ouch, 200)]
    [InlineData(EnemyTargeting.Hard, EnemyTargeting.Super, 190)]
    public void CappedWeaponRemovalRevealsTheRetainedBaseUntilSuccessfulReset(
        EnemyTargeting origin, EnemyTargeting active, int expected)
    {
        var (_, context, source, target, _) = CarryContext();
        var armed = source with
        {
            Initialization = source.Initialization! with { SpawnMode = 3 },
            Definition = new(source.Actor, BattleClassRule.Ordinary, 1, 10, 0, 152, 2, 3, false, 2, [],
                source.Definition.Physical, sourceLoadout: new([161, 127, 127, 127], [63, 63, 63, 63]),
                equipment: new(152, [new(33, "Spear", 0, 10, 1, 2)], false)),
        };
        var hidden = new BattleActorState(armed, 0, 0, null, null, null, null, activationWord: 0x301, initialized: false);
        hidden = hidden.With(sourceLoadout: new([127, 127, 127, 127], [63, 63, 63, 63]));
        var prior = EnemyTargetingTests.Routed(context.Battle.With(actors: [hidden]), origin);
        var cleared = RetainedEnemySlot.Capture(prior, null)!.Clear();
        Assert.Equal(162, cleared.Actor.Attack);
        Assert.False(cleared.Actor.SuperBase);
        cleared.Validate();
        var appeared = BattleSpawnRules.Reset(prior, 143, hidden);
        Assert.Equal(200, appeared.Attack);
        var carry = RetainedEnemySlot.Capture(prior.With(actors: [appeared]), null)!;
        var bound = carry.Bind(target).Deployments.Single(d => d.ProcessingOrder == 143);
        var skipped = carry.Rebuild(bound);
        var battle = EnemyTargetingTests.Routed(context.Battle.With(actors: [skipped]), active);
        var bare = BattleEquipment.RemoveItem(skipped, 0, battle.StartPolicy);
        Assert.Equal(expected, bare.Attack);
        var blocked = BattleSpawnRules.Reset(battle, 143, bare);
        Assert.False(blocked.Initialized);
        Assert.Equal(expected, blocked.Attack);
        Assert.Equal(origin == EnemyTargeting.Super, blocked.SuperBase);
        var reset = BattleSpawnRules.Reset(battle.With(actors: [blocked]), 143, blocked);
        Assert.True(reset.Initialized);
        Assert.Equal(active == EnemyTargeting.Super, reset.SuperBase);
        Assert.Equal(active == EnemyTargeting.Super ? 200 : 190, BattleEquipment.RemoveItem(reset, 0, battle.StartPolicy).Attack);
    }

    [Fact]
    public void OrdinaryNewEnemyStillRejectsMuddleWithoutRetainedBinding()
    {
        var (_, context, _, target, _) = CarryContext();
        var inputs = context.Battle.Actors.Select(actor => new BattleActorStartInput(actor.Actor,
            actor.Hp, actor.Mp, actor.Exp, actor.Kills, actor.Defeats,
            actor.ProcessingOrder == 143 ? (ushort)0x30 : actor.Status, null, actor.Progress,
            actor.SourceLoadout, actor.ActivationWord, actor.Initialized)).ToArray();
        var start = new BattleStartInput(target.Encounter, inputs, 1, 2, 400, context.Battle.StartPolicy,
            [context.Battle.Actors.First(a => a.IsAlly).Actor], context.Battle.ItemCustody);
        Assert.Equal("new-battle-status-refresh", Assert.Throws<BattleRuleException>(() => BattleTurnFlow.Start(target, start)).Code);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [InlineData(false, EnemyTargeting.Super, EnemyTargeting.Hard)]
    [InlineData(true, EnemyTargeting.Super, EnemyTargeting.Hard)]
    [InlineData(false, EnemyTargeting.UsaNormal, EnemyTargeting.Super)]
    [InlineData(true, EnemyTargeting.UsaNormal, EnemyTargeting.Super)]
    [InlineData(false, EnemyTargeting.Super, EnemyTargeting.Hard, true)]
    [InlineData(false, EnemyTargeting.Normal, EnemyTargeting.Normal, true)]
    [InlineData(false, EnemyTargeting.Normal, EnemyTargeting.Focused, true, EnemyTargeting.Ouch)]
    public void JoinedRetryRetainsOverwrittenOrClearedSlotThroughBattleCodec(bool clear,
        EnemyTargeting origin = EnemyTargeting.Normal, EnemyTargeting active = EnemyTargeting.Normal,
        bool orders = false, EnemyTargeting? next = null)
    {
        var (definition, context, source, target, carry) = CarryContext(origin: origin);
        if (clear) carry = carry.Clear();
        var inputs = context.Battle.Actors.Select(actor => actor.ProcessingOrder == 143 ? carry.Start() :
            new BattleActorStartInput(actor.Actor, actor.Hp, actor.Mp, actor.Exp, actor.Kills, actor.Defeats,
                actor.Status, null, actor.Progress, actor.SourceLoadout, actor.ActivationWord, actor.Initialized)).ToArray();
        var start = new BattleStartInput("battle-32", inputs, 1, 2, 400,
            context.Battle.StartPolicy! with { EnemyTargeting = active },
            [context.Battle.Actors.First(a => a.IsAlly).Actor], context.Battle.ItemCustody, storyFlags: [23, 386], retainedEnemy143: carry);
        var initialized = BattleTurnFlow.Start(target, start);
        var actor = initialized.Actors.Single(a => a.ProcessingOrder == 143);
        Assert.Equal(clear ? 0 : 5, actor.Hp);
        Assert.Equal(clear ? 0 : 10, actor.MaxHp);
        Assert.Equal(carry.Actor.Mp, actor.Mp);
        Assert.Equal(carry.Actor.Attack, actor.Attack);
        Assert.Equal(carry.Actor.Status, actor.Status);
        Assert.Equal(clear ? null : new MapPosition(7, 7), actor.Position);
        Assert.Equal(clear ? 15 : 2, actor.Deployment.Initialization!.PrimaryRegion);
        var scanned = BattleActivationRules.BeforeRound(initialized);
        Assert.False(scanned.Regions!.Flags[2]);
        var leader = initialized.Actors.First(a => a.IsAlly);
        var ready = initialized.With(round: 1, queue: [new(leader.Actor, 20), new(null, 255)], cursor: 0);
        if (orders) ready = ready.With(itemCustody: ready.ItemCustody!.WithMithrilOrders(new([0, 43, 0, 69])));
        var savedFlags = context.Story.Flags.Concat([23, 386]).ToArray();
        var story = context.Story.Copy(null, flags: savedFlags, partyLists: MapPartyMembership.Rebuild(savedFlags, definition.Exploration!.PartyFlags!),
            fieldPlayer: context.Story.FieldPlayer! with { RetainedEnemy143 = carry, NextEnemyTargeting = next ?? active });
        var before = BattleSaveFixture.At(ready, story);
        var saved = BattleSaveFixture.Capture(definition, before);
        Assert.Equal(3, saved.BattleRecipeRevision);
        Assert.Null(saved.EnemyDefinitions);
        var record = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, saved)), 1);
        var cold = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, record, RuleCompositions.Sf2())).Session;
        var restored = cold.Current.Battle.GetActor(actor.Actor);
        Assert.Equal(origin == EnemyTargeting.Super, restored.SuperBase);
        Assert.Equal(origin == EnemyTargeting.Super ? 6 : 5, restored.Attack);
        Assert.Equal(active, cold.QueryEnemyTargeting().ThisBattle);
        Assert.Equal(next ?? active, cold.QueryEnemyTargeting().NextBattle);
        Assert.Equal(orders ? 17 : active == EnemyTargeting.Normal ? 9 : 15, record.FormatVersion);
        Assert.Equal(ready.ItemCustody!.MithrilOrders, cold.Current.Battle.ItemCustody!.MithrilOrders);
        if ((next ?? active) >= EnemyTargeting.UsaNormal)
        {
            var entry = saved.Story.Player.RetainedEnemy143!;
            var board = saved.Battle.Actors.Single(a => a.Actor == actor.Actor.Value);
            Assert.Equal(restored.SuperBase, board.SuperBase);
            Assert.Equal(board.SuperBase, entry.Actor.SuperBase);
            void Reject(SavedBattleActor unit, SavedBattleActor copy)
            {
                var altered = saved with
                {
                    Battle = saved.Battle with { Actors = saved.Battle.Actors.Select(a => a == board ? unit : a).ToArray() },
                    Story = saved.Story with { Player = saved.Story.Player with { RetainedEnemy143 = entry with { Actor = copy } } },
                };
                Assert.IsType<SessionStartFailed>(GameSession.RestoreBattle(definition, altered, RuleCompositions.Sf2()));
            }
            byte other = (byte)(restored.SuperBase ? 5 : 6);
            Reject(board with { Attack = other }, entry.Actor);
            Reject(board, entry.Actor with { Attack = other });
            Reject(board with { SuperBase = null }, entry.Actor);
            Reject(board, entry.Actor with { SuperBase = null });
            Reject(board with { Attack = other, SuperBase = !restored.SuperBase }, entry.Actor);
        }
        Assert.Equal(clear ? 0 : 5, cold.Current.Battle.Actors.Single(a => a.ProcessingOrder == 143).Hp);
        Assert.Equal(carry.Deployment.SourceEnemy, cold.Current.Battle.Actors.Single(a => a.ProcessingOrder == 143).Deployment.SourceEnemy);
        Assert.Null(Send(cold, new Confirm()).Failure);
        Assert.Equal(BattleSelectionStage.ActionChoice, cold.Current.Selection!.Stage);
        var malformed = carry.Save(active) with { Encounter = "missing" };
        Assert.Throws<BattleRuleException>(() => RetainedEnemySlot.Restore(malformed, definition.Encounters));
        Assert.Throws<BattleRuleException>(() => RetainedEnemySlot.Restore(carry.Save(active) with { EnemyDefinition = 100 }, definition.Encounters));
        Assert.Throws<BattleRuleException>(() => (carry.Clear() with { Actor = carry.Actor with { Hp = 1 } }).Validate());
        // Ordinary malformed content cannot acquire the retained-region exception.
        var unbound = target.WithDeployments(target.Deployments.Select(row => row.ProcessingOrder == 143 ? source : row));
        Assert.Equal("missing-activation-region", Assert.Throws<BattleRuleException>(() => BattleActivationRules.Validate(unbound)).Code);
    }

    private static (ScenarioDefinition, SessionSnapshot, BattleDeploymentDefinition, BattleDefinition, RetainedEnemySlot) CarryContext(
        bool full = false, EnemyTargeting origin = EnemyTargeting.Normal)
    {
        var (basis, context) = BattleSaveFixture.Create(encounterId: "battle-32");
        var original = basis.Encounters["battle-32"];
        var allyBase = original.Deployments.First(row => row.Faction == BattleFaction.Ally);
        var d = allyBase.Definition;
        var jaro = allyBase with { Definition = new(new("ally-23"), d.ClassRule, d.Level, d.MaxHp, d.MaxMp,
            d.Attack, d.Defense, d.Agility, d.ExtraRoundAction, d.Move, d.Spells, d.Physical, d.Mover, d.SourceLoadout, d.Growth, d.Equipment),
            ProcessingOrder = 23, Initialization = allyBase.Initialization! with { AllyPartyMember = 23, PrimaryOrder = 255, SecondaryOrder = 255 },
            SourceAllyControl = true, AiStrategy = new("source-ally-physical") };
        var additions = full ? Enumerable.Range(1, 11).Append(13).Select(i => allyBase with {
            Definition = new(new("ally-" + i), d.ClassRule, d.Level, d.MaxHp, d.MaxMp, d.Attack, d.Defense,
                d.Agility, d.ExtraRoundAction, d.Move, d.Spells, d.Physical, d.Mover, d.SourceLoadout, d.Growth, d.Equipment),
            ProcessingOrder = i, Initialization = allyBase.Initialization! with { AllyPartyMember = i } }).Append(jaro).ToArray() : [jaro];
        var rows = original.Deployments.Select(row => row.ProcessingOrder == 129
            ? row with { ProcessingOrder = 143, SourceEnemy = 99, Initialization = row.Initialization! with { SpawnMode = 0, PrimaryRegion = 0, SecondaryRegion = 1 } }
            : row.Faction == BattleFaction.Enemy ? row with { Initialization = row.Initialization! with { PrimaryRegion = 15 } } : row).Concat(additions).ToArray();
        var target = new BattleDefinition("battle-32", original.Map, 20, 20, original.Terrain, rows, [], original.Rewards,
            new([new(0, [new(0, 0), new(19, 0), new(19, 19)]), new(1, [new(0, 0), new(0, 19), new(19, 19)])],
                BattleRegionProgram.None, full ? Enumerable.Range(0, 12).Select(i => new MapPosition(i % 6 + 1, i / 6 + 1)) : original.Initialization!.AllyFormation,
                sourceCombatants: rows.ToDictionary(row => row.ProcessingOrder, row => row.Actor), enemyCount: 16), original.Outcome)
        {
            RequiresConversionVisuals = true,
        };
        var sourceRow = rows.Single(row => row.ProcessingOrder == 143) with { SourceEnemy = 63,
            Initialization = rows.Single(row => row.ProcessingOrder == 143).Initialization! with { PrimaryRegion = 2, SecondaryRegion = 2 } };
        var source = new BattleDefinition("battle-27", original.Map, 20, 20, original.Terrain, [sourceRow], []);
        var sourceActor = new BattleActorState(sourceRow, 5, 0, null, new(7, 7), null, null, attack: origin == EnemyTargeting.Super ? (byte)6 : (byte)5, activationWord: 1, superBase: origin == EnemyTargeting.Super);
        var sourceBattle = new EngineBattleState(source, [sourceActor], 0, 0, 0, [], 0, 0);
        var carry = RetainedEnemySlot.Capture(sourceBattle, null)!;
        var actors = context.Battle.Actors.Select(actor => actor.ProcessingOrder == 129 ? sourceActor :
            actor.IsAlly ? actor : new BattleActorState(rows.Single(row => row.Actor == actor.Actor), actor.Hp, actor.Mp,
                actor.Exp, actor.Position, actor.Kills, actor.Defeats, activationWord: actor.ActivationWord))
            .Concat(additions.Select(row => new BattleActorState(row, d.MaxHp, d.MaxMp, 0, null, 0, 0, activationWord: 0,
                progress: context.Battle.Actors.First(a => a.IsAlly).Progress))).ToArray();
        var current = new EngineBattleState(target, actors, context.Battle.MainSeed, context.Battle.ThinkingSeed,
            0, [], 0, context.Battle.Gold, context.Battle.StartPolicy, new(new bool[16], 0), itemCustody: context.Battle.ItemCustody);
        var definition = new ScenarioDefinition(basis.Package, [target, source, basis.Encounters["opening"]],
            exploration: basis.Exploration, encounterStarts: basis.EncounterStarts.Values) { SaveRecipeRevision = 1 };
        return (definition, new(context.SessionId, 0, 0, new ActiveBattle(current, null), context.Story, SessionStopReason.SimulationWait), sourceRow, target, carry);
    }

    [Fact]
    public void RegionProgramUsesWorldAuthorityWithFieldSettingsAndResumesTheSameRound()
    {
        var input = Admitted("jaro-conversion");
        var source = input.Definition.BattleStory!;
        var world = new ExplorationDefinition([], source.Programs.Values, source.Texts,
            partyFlags: BattleStoryDefinition.PartyFlags);
        var definition = new ScenarioDefinition("world-region", input.Definition.Encounters.Values, exploration: world);
        var battle = BattleTurnFlow.Start(input.Definition.Encounters[input.Start.Encounter], input.Start);
        battle = battle.With(actors: battle.Actors.Select(a => a.Actor == Leader ? a.With(position: new(0, 5)) : a));
        var flags = input.Start.StoryFlags;
        var story = new StoryState(flags, textSettings: new(2, 0, 32),
            partyLists: MapPartyMembership.Rebuild(flags, BattleStoryDefinition.PartyFlags));
        var initial = new SessionSnapshot(Guid.NewGuid(), 0, 0, new ActiveBattle(battle, null), story, SessionStopReason.SimulationWait);
        var selected = BattleRoundContinuation.Begin(initial, []);
        Assert.Contains(386, selected.Snapshot.Story.Flags);
        Assert.Null(definition.BattleStory);
        var rules = RuleCompositions.Sf2().Bind(definition.Encounters.Values);
        var result = ProgramRunner.Run(definition, selected.Snapshot, [], rules);
        Assert.Null(result.Failure);
        Assert.IsType<PresentationWait>(result.Snapshot.Story.Wait);
        for (int step = 0; result.Snapshot.BattleRound is { Program: true }; step++)
        {
            Assert.True(step < 20);
            var wait = result.Snapshot.Story.Wait!;
            SessionCommand command = wait switch
            {
                PresentationWait cue => new CompletePresentation(cue.Token, cue.Cue.Kind),
                DialogueWait text => new Acknowledge(text.Token),
                _ => new AdvanceSimulation(wait.Token),
            };
            result = ExplorationDispatcher.Submit(definition, result.Snapshot, command, rules);
            Assert.Null(result.Failure);
        }
        Assert.Equal(initial.SessionId, result.Snapshot.SessionId);
        Assert.Contains(23, result.Snapshot.Story.Flags);
        Assert.Contains(55, result.Snapshot.Story.Flags);
        Assert.Equal(BattleControl.Automatic, result.Snapshot.Battle.GetActor(Ally).Control);
        Assert.Equal(result.Snapshot.Battle.Visuals!.Resolve(Enemy), result.Snapshot.Battle.Visuals.Resolve(Ally));
        Assert.Equal(1, result.Snapshot.Battle.Round);
        Assert.Null(result.Snapshot.Story.Cursor);
        var next = BattleRoundContinuation.Begin(result.Snapshot, []);
        Assert.DoesNotContain(next.Observations, row => row.Kind == "region-program-started");
    }
}
