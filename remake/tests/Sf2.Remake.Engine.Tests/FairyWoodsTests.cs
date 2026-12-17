using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using System.Text.Json.Nodes;
using Sf2.Remake.Domain.Maps;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class FairyWoodsTests
{
    [Theory]
    [InlineData(EnemyTargeting.Normal, 35)]
    [InlineData(EnemyTargeting.Super, 41)]
    [InlineData(EnemyTargeting.Super, 41, true)]
    public void DormantEquipmentSaveRestoresFreshAndFailedResetStatesAndRejectsMixedOperands(
        EnemyTargeting choice, int expected, bool carried = false)
    {
        var input = EngineTestContent.Admitted("hidden-spawns");
        var original = input.Definition.Encounters[input.Start.Encounter];
        var row = original.Deployments.Single(d => d.Actor == HiddenSpawnTests.Returner);
        var actor = new BattleActorDefinition(row.Actor, BattleClassRule.Ordinary, 10, 40, 20, 20, 15, 12,
            false, 5, [], physical: row.Definition.Physical,
            sourceLoadout: new([163, 127, 127, 127], [63, 63, 63, 63]),
            equipment: new(20, [new(35, "Test staff", 0, 10, 1, 1)], allowChanges: false));
        var definition = original.WithDeployments(original.Deployments.Select(d => d.Actor == row.Actor ? d with { Definition = actor } : d));
        var start = new BattleStartInput(input.Start.Encounter,
            input.Start.Actors.Select(a => a.Actor == row.Actor ? a with
            {
                Mp = 20, SourceLoadout = carried ? actor.SourceLoadout : a.SourceLoadout,
            } : a), 0, 0, 0,
            new("fresh", "tests", "", 0, false, true, true, false, false, 0)
            { Origin = BattleStartOrigin.NewGame, BeforeBattleRouted = true, EnemyTargeting = choice }, itemCustody: new([], new Dictionary<byte, byte>()));
        var battle = HiddenSpawnTests.Held(BattleTurnFlow.GenerateRound(BattleTurnFlow.Start(definition, start)));
        Assert.Equal(30, battle.GetActor(row.Actor).Attack);
        Assert.Equal(carried ? 163 : 127, battle.GetActor(row.Actor).SourceLoadout!.Items[0]);
        Check(battle);
        var saved = BattleContinuationValues.Capture(battle);
        foreach (var changed in new[] { saved.Actors.Single(a => a.Actor == row.Actor.Value) with { Attack = 31 },
            saved.Actors.Single(a => a.Actor == row.Actor.Value) with { Mp = 0 } })
        {
            var bad = saved with { Actors = saved.Actors.Select(a => a.Actor == row.Actor.Value ? changed : a).ToArray() };
            Assert.Equal("save-battle-attack", Assert.Throws<BattleRuleException>(() => BattleContinuationRestore.Build(definition, bad)).Code);
        }
        for (int cycle = 0; cycle < 2; cycle++)
        {
            battle = battle.With(actors: battle.Actors.Select(a => a.Actor == HiddenSpawnTests.Sentry
                ? a.With(position: row.Position) : a.Actor == row.Actor ? a.With(hp: 0, clearPosition: true) : a));
            battle = BattleSpawnRules.Populate(battle).Battle;
            Assert.False(battle.GetActor(row.Actor).Initialized);
            Assert.Equal(cycle == 0 ? 30 : expected, battle.GetActor(row.Actor).Attack);
            Check(battle);
            battle = battle.With(actors: battle.Actors.Select(a => a.Actor == HiddenSpawnTests.Sentry
                ? a.With(position: new(7, 7)) : a));
            battle = BattleSpawnRules.Populate(battle).Battle;
            Assert.True(battle.GetActor(row.Actor).Initialized); Assert.Equal(expected, battle.GetActor(row.Actor).Attack); Check(battle);
        }
        void Check(EngineBattleState state)
        {
            var data = BattleContinuationValues.Capture(state);
            var restored = BattleContinuationRestore.Build(state.Definition, data);
            Assert.True(BattleContinuationValues.Same(data, BattleContinuationValues.Capture(restored)));
        }
    }

    [Fact]
    public void SupportDoesNotReplaceAnUnreachableWinningCenterWithAnEarlierOne()
    {
        var basis = SilenceSpellTests.Battle();
        var caster = basis.GetActor(SilenceSpellTests.Smoke);
        var blockerId = new ActorRef("station-blocker");
        var blocker = caster.Deployment with
        {
            Definition = new(blockerId, BattleClassRule.Ordinary, 1, 20, 0, 5, 5, 5, false, 0, []),
            Position = new(4, 2), ProcessingOrder = 129,
        };
        var definition = basis.Definition.WithDeployments(basis.Definition.Deployments.Append(blocker));
        var battle = new EngineBattleState(definition,
            basis.Actors.Append(new BattleActorState(blocker, 20, 0, null, blocker.Position, null, null, activationWord: 1)),
            basis.MainSeed, basis.ThinkingSeed, 1, [], 0, 0);
        var costs = Enumerable.Repeat((sbyte)-1, 2304).ToArray();
        costs[2 * 48 + 5] = 2; costs[2 * 48 + 4] = 2;
        var grid = WeightedMovement.Build(costs, 2 * 48 + 5, 4);
        var rules = RuleCompositions.Sf2();
        // Mage remains castable from the origin; Priest wins the tie but its only station is occupied.
        Assert.Null(EnemySupportDecision.Resolve(battle, caster.Actor, rules.Actions, grid));
        var freed = battle.With(actors: battle.Actors.Select(a => a.Actor == blockerId ? a.With(clearPosition: true) : a));
        Assert.Equal(SilenceSpellTests.Priest, EnemySupportDecision.Resolve(freed, caster.Actor, rules.Actions, grid)!.Target);
    }

    private static EngineBattleState MuddleSupport(int mp = 11, bool third = true, string? first = null)
    {
        return SilenceSpellTests.Battle(doc =>
        {
            doc["terrains"]![0]!["rows"]![2] = "pppppppppp";
            var spells = doc["spells"]!.AsArray();
            spells.Add(new JsonObject { ["id"] = "muddle", ["level"] = 2, ["mpCost"] = 11,
                ["minimumRange"] = 1, ["maximumRange"] = 2,
                ["effect"] = new JsonObject { ["kind"] = "muddle", ["radius"] = 2 } });
            var book = new JsonArray();
            if (first is not null)
            {
                bool boost = first == "boost";
                spells.Add(new JsonObject { ["id"] = first, ["level"] = 1, ["mpCost"] = boost ? 2 : 6,
                    ["minimumRange"] = boost ? 0 : 1, ["maximumRange"] = boost ? 1 : 2,
                    ["effect"] = new JsonObject { ["kind"] = first, ["radius"] = 1 } });
                book.Add(new JsonObject { ["id"] = first, ["level"] = 1 });
            }
            book.Add(new JsonObject { ["id"] = first == "muddle" ? "dispel" : "muddle", ["level"] = first == "muddle" ? 1 : 2 });
            doc["actors"]![2]!["spells"] = book;
            doc["actors"]![2]!["maxMp"] = 20; doc["start"]!["actors"]![2]!["mp"] = mp;
            if (!third) return;
            var actor = doc["actors"]![0]!.DeepClone(); actor["id"] = "third";
            doc["actors"]!.AsArray().Add(actor);
            var start = doc["start"]!["actors"]![0]!.DeepClone(); start["actor"] = "third";
            doc["start"]!["actors"]!.AsArray().Add(start);
            var encounter = doc["encounters"]![0]!;
            var placement = encounter["placements"]![0]!.DeepClone();
            placement["actor"] = "third"; placement["processingOrder"] = 2; placement["x"] = 2; placement["y"] = 2;
            encounter["placements"]!.AsArray().Add(placement);
            encounter["initialization"]!["sourceCombatants"]!.AsArray().Add(new JsonObject { ["slot"] = 2, ["actor"] = "third" });
        });
    }

    [Theory]
    [InlineData(10, true, null, false)]
    [InlineData(11, false, null, false)]
    [InlineData(11, true, "boost", false)]
    [InlineData(11, true, "muddle", false)]
    [InlineData(11, true, null, true)]
    public void SupportUsesFirstStoredEntryThreeTargetsAndMpBeforeLastTiedCenter(int mp, bool third, string? first, bool casts)
    {
        var battle = MuddleSupport(mp, third, first);
        var rules = RuleCompositions.Sf2();
        var chosen = EnemySupportDecision.Resolve(battle, SilenceSpellTests.Smoke, rules.Actions);
        Assert.Equal(casts, chosen is not null);
        if (!casts) return;
        Assert.Equal(new ActorRef("third"), chosen!.Target);
        chosen.Validate(battle, SilenceSpellTests.Smoke);
        var resolved = BattleActionRules.Prepare(rules.Action(chosen.ChosenAction!.Value), battle,
            SilenceSpellTests.Smoke, chosen.Destination, chosen.ChosenAction.Value, chosen.Target, rules.Progression);
        Assert.Equal(3, resolved.Reactions.Count); Assert.Null(resolved.Reward);
        var paid = resolved.ApplySpellCost(resolved.Prepared);
        Assert.Equal(mp - 11, paid.GetActor(SilenceSpellTests.Smoke).Mp);
        foreach (var reaction in resolved.Reactions)
        {
            paid = resolved.ApplyReaction(paid, reaction);
            Assert.Equal(reaction.StatusWrite ?? 0, paid.GetActor(reaction.Target).Status);
        }
        Assert.Contains(resolved.Reactions, r => r.StatusWrite == MuddleRules.Mask);
    }

    [Theory]
    [InlineData(15, 30, 7, true)]
    [InlineData(16, 30, 7, false)]
    [InlineData(30, 20, 0, true)]
    [InlineData(30, 21, 0, false)]
    public void EnemyRainUsesFirstEnemyThresholdThenSelfFallbackAndConsumesOnce(ushort firstHp, ushort casterHp, byte mp, bool rain)
    {
        var basis = EnemyAura(1, mp, 0, false);
        var rows = basis.Definition.Deployments.Select(d => d.Actor == AuraCaster ? d with
        {
            Definition = new(AuraCaster, BattleClassRule.Ordinary, 1, 30, 60, 10, 10, 10, false, 5,
                [new("aura", 1)], physical: d.Definition.Physical,
                sourceLoadout: new([8, 127, 127, 127], [1, 63, 63, 63])),
        } : d).ToArray();
        var slots = new Dictionary<int, ActorRef> { [128] = AuraPatient, [129] = AuraCaster,
            [130] = new("edge"), [0] = new("opponent") };
        var definition = new BattleDefinition("rain", basis.Definition.Map, basis.Definition.Width,
            basis.Definition.Height, basis.Definition.Terrain, rows, basis.Definition.Spells.Values,
            initialization: new([], BattleRegionProgram.None, sourceCombatants: slots),
            healingItems: [new(8, "Healing Rain", 255, 0, 0, Effect: HealingItemEffect.FullPartyHp)]);
        var battle = new EngineBattleState(definition, rows.Select(d => new BattleActorState(d,
            d.Actor == AuraPatient ? firstHp : d.Actor == AuraCaster ? casterHp : (ushort)30,
            d.Actor == AuraCaster ? mp : (byte)0, null, d.Position, null, null, activationWord: 1)),
            basis.MainSeed, basis.ThinkingSeed, 1, [], 0, 0);
        var rules = RuleCompositions.Sf2();
        var chosen = EnemySpellDecision.Heal(battle, AuraCaster, rules.Actions);
        Assert.Equal(rain, chosen?.ChosenAction?.Kind == BattleActionKind.Item);
        if (!rain) return;
        chosen!.Validate(battle, AuraCaster);
        var resolved = BattleActionRules.Prepare(rules.Action(chosen.ChosenAction!.Value), battle,
            AuraCaster, chosen.Destination, chosen.ChosenAction.Value, chosen.Target, rules.Progression);
        Assert.Null(resolved.Reward); Assert.Equal(battle.MainSeed, resolved.Prepared.MainSeed);
        Assert.Single(resolved.ConstructionEffects, e => e.Kind == "item-consumed");
        Assert.All(resolved.Prepared.GetActor(AuraCaster).SourceLoadout!.Items, word => Assert.Equal(127, word));
        Assert.Equal(3, resolved.Reactions.Count);
        var replayed = resolved.Prepared;
        foreach (var reaction in resolved.Reactions)
        {
            Assert.False(battle.GetActor(reaction.Target).IsAlly);
            replayed = resolved.ApplyReaction(replayed, reaction);
            Assert.Equal(30, replayed.GetActor(reaction.Target).Hp);
        }
        Assert.Equal(mp, replayed.GetActor(AuraCaster).Mp);
    }

    [Theory]
    [InlineData(8, false, false)]
    [InlineData(8, true, false)]
    [InlineData(0, true, true)]
    public void EnemyRainRejectsMissingWrongBindingAndOtherItems(ushort item, bool bound, bool fullParty)
    {
        var basis = EnemyAura(1, 0, 20, true);
        var rows = basis.Definition.Deployments.Select(d => d.Actor == AuraCaster ? d with
        {
            Definition = new(AuraCaster, BattleClassRule.Ordinary, 1, 30, 60, 10, 10, 10, false, 5,
                [new("aura", 1)], physical: d.Definition.Physical,
                sourceLoadout: new([item, 127, 127, 127], [1, 63, 63, 63])),
        } : d).ToArray();
        var definition = new BattleDefinition("invalid-enemy-item", basis.Definition.Map,
            basis.Definition.Width, basis.Definition.Height, basis.Definition.Terrain, rows,
            basis.Definition.Spells.Values, initialization: basis.Definition.Initialization,
            healingItems: bound ? [new((byte)item, "Supply", 10, 0, 0,
                Effect: fullParty ? HealingItemEffect.FullPartyHp : HealingItemEffect.RestoreHp)] : []);
        var battle = new EngineBattleState(definition, rows.Select(d => new BattleActorState(d,
            10, 0, null, d.Position, null, null, activationWord: 1)),
            basis.MainSeed, basis.ThinkingSeed, 1, [], 0, 0);
        var rules = RuleCompositions.Sf2();
        var chosen = EnemySpellDecision.Heal(battle, AuraCaster, rules.Actions);
        Assert.NotEqual(BattleActionKind.Item, chosen?.ChosenAction?.Kind);
        var action = new BattleActionRef(BattleActionKind.Item, ItemSlot: 0);
        Assert.Throws<BattleRuleException>(() => BattleActionRules.Prepare(rules.Action(action), battle,
            AuraCaster, battle.GetActor(AuraCaster).Position!, action, AuraCaster, rules.Progression));
        Assert.Throws<InvalidOperationException>(() => new BattleAutomaticAction(battle, [],
            battle.GetActor(AuraCaster).Position!, [battle.GetActor(AuraCaster).Position!],
            AuraCaster, ChosenAction: action).Validate(battle, AuraCaster));
        Assert.Equal(item, battle.GetActor(AuraCaster).SourceLoadout!.Items[0]);
        Assert.Equal(10, battle.GetActor(AuraCaster).Hp);
    }

    [Fact]
    public void ReturningCasterRestoresItsBaselineBookEquipmentAndVitalsWithoutStackingAttack()
    {
        var input = EngineTestContent.Admitted("hidden-spawns");
        var original = input.Definition.Encounters[input.Start.Encounter];
        var row = original.Deployments.Single(d => d.Actor == HiddenSpawnTests.Returner);
        var definition = new BattleActorDefinition(row.Actor, BattleClassRule.Ordinary, 10,
            40, 20, 20, 15, 12, false, 5, [new("heal", 1)], physical: row.Definition.Physical,
            sourceLoadout: new([128 + 35, 127, 127, 127], [0, 63, 63, 63]),
            equipment: new(20, [new(35, "Test staff", 0, 10, 1, 1)], allowChanges: false));
        var encounter = original.WithDeployments(original.Deployments.Select(d => d.Actor == row.Actor
            ? d with { Definition = definition } : d));
        var battle = HiddenSpawnTests.Held(BattleTurnFlow.Start(encounter, input.Start));
        for (int cycle = 0; cycle < 2; cycle++)
        {
            battle = battle.With(actors: battle.Actors.Select(a => a.Actor == row.Actor
                ? a.With(hp: 0, mp: 0, attack: 99, status: 7, clearPosition: true,
                    aiMemory: 9, lastTarget: HiddenSpawnTests.Leader,
                    sourceLoadout: new([127, 127, 127, 127], [63, 63, 63, 63])) : a));
            var before = battle;
            var batch = BattleSpawnRules.Populate(battle);
            Assert.Contains(row.Actor, batch.Appearances);
            battle = batch.Battle;
            var restored = battle.GetActor(row.Actor);
            Assert.Equal(40, restored.Hp); Assert.Equal(20, restored.Mp);
            Assert.Equal(BattleInitializationRules.EnemyAttack(20, 0) + 10, restored.Attack);
            Assert.Equal(0, restored.Status); Assert.Equal(row.Position, restored.Position);
            Assert.Same(definition.SourceLoadout, restored.SourceLoadout);
            Assert.Equal(definition.Spells, restored.Spells);
            Assert.Equal(9, restored.AiMemory); Assert.Equal(HiddenSpawnTests.Leader, restored.LastTarget);
            Assert.Equal(before.GetActor(row.Actor).Kills, restored.Kills);
            Assert.Equal(before.GetActor(row.Actor).Defeats, restored.Defeats);
            Assert.Same(before.Regions, battle.Regions); Assert.Equal(before.MainSeed, battle.MainSeed);
        }
    }

    private static readonly ActorRef AuraCaster = new("trial-healer"), AuraPatient = new("trial-patient");

    private static EngineBattleState EnemyAura(byte known, byte mp, ushort missing, bool self)
    {
        var template = AuraHealingTests.Battle();
        ActorRef[] ids = [AuraCaster, AuraPatient, new("edge"), new("opponent")];
        MapPosition[] positions = [new(4, 4), new(5, 4), new(7, 4), new(5, 5)];
        var rows = ids.Select((id, i) => new BattleDeploymentDefinition(
            new(id, BattleClassRule.Ordinary, 1, 30, 60, 10, 10, 10, false, 5,
                i == 0 ? Enumerable.Range(1, known).Select(rank => new SpellRef("aura", (byte)rank)) : [],
                physical: new(PhysicalCriticalRule.OneIn32WithHalfBonus, false, false, 0)),
            i == 3 ? BattleFaction.Ally : BattleFaction.Enemy, i == 3 ? 0 : 128 + i,
            i == 3 ? BattleControl.Player : BattleControl.Automatic, null, positions[i])
            { SourceEnemy = i == 3 ? null : (byte)(100 + i) }).ToArray();
        var init = new BattleInitializationDefinition([], BattleRegionProgram.None,
            sourceCombatants: ids.Select((id, i) => (id, i)).ToDictionary(r => r.i == 3 ? 0 : 128 + r.i, r => r.id));
        var definition = new BattleDefinition("trial-healing", template.Definition.Map, template.Definition.Width,
            template.Definition.Height, template.Definition.Terrain, rows,
            template.Definition.Spells.Values, initialization: init);
        var actors = rows.Select((r, i) => new BattleActorState(r,
            i == (self ? 0 : 1) ? (ushort)(30 - missing) : (ushort)30,
            i == 0 ? mp : (byte)0, null, r.Position, null, null, activationWord: 1));
        return new(definition, actors, 0x12340000, 0x56780000, 1, [], 0, 0);
    }

    [Theory]
    [InlineData(1, 7, 10, false, 1)]
    [InlineData(2, 10, 10, false, 0)]
    [InlineData(2, 11, 10, false, 1)]
    [InlineData(3, 14, 10, false, 0)]
    [InlineData(3, 15, 10, false, 2)]
    [InlineData(3, 15, 10, true, 1)]
    [InlineData(3, 7, 15, false, 1)]
    [InlineData(3, 11, 15, false, 2)]
    [InlineData(3, 20, 15, false, 3)]
    [InlineData(3, 6, 15, false, 0)]
    public void EnemyAuraUsesPackedRankCostsWithoutOverspending(byte known, byte mp, ushort missing, bool self, byte rank)
    {
        var battle = EnemyAura(known, mp, missing, self);
        var rules = RuleCompositions.Sf2();
        var decision = EnemySpellDecision.Heal(battle, AuraCaster, rules.Actions);
        if (rank == 0) { Assert.Null(decision); return; }
        Assert.NotNull(decision);
        Assert.Equal(new BattleActionRef(BattleActionKind.Healing, new("aura", rank)), decision.ChosenAction);
        Assert.Equal(self ? AuraCaster : AuraPatient, decision.Target);
        var action = BattleActionRules.Prepare(rules.Action(decision.ChosenAction!.Value), battle,
            AuraCaster, decision.Destination, decision.ChosenAction.Value, decision.Target, rules.Progression);
        Assert.All(action.Reactions, r => Assert.Equal(BattleFaction.Enemy, battle.GetActor(r.Target).Faction));
        Assert.Null(action.Reward);
        var result = BattleSceneContinuation.Begin(new SessionSnapshot(Guid.NewGuid(), 0, 0,
            battle, null, SessionStopReason.PresentationWait), action, []);
        var effects = result.Observations.ToList();
        for (int i = 0; result.Snapshot.BattleScene is { Phase: not BattleScenePhase.End } scene; i++)
        {
            Assert.True(i < 10000);
            var healing = scene.Healing;
            result = BattleSceneContinuation.Submit(result.Snapshot,
                healing is { LogicalComplete: false, AtTimedInput: false } ? new AdvanceSimulation(scene.Token) :
                scene.RequiresAcknowledgement ? new Acknowledge(scene.Token) : new CompletePresentation(scene.Token, scene.CompletionKind));
            Assert.Null(result.Failure); effects.AddRange(result.Observations);
        }
        Assert.Single(effects, e => e.Kind == "mp");
        Assert.Equal(mp - action.Spell!.MpCost, result.Snapshot.Battle.GetActor(AuraCaster).Mp);
        Assert.Equal(30, result.Snapshot.Battle.GetActor(self ? AuraCaster : AuraPatient).Hp);
        Assert.Equal(rank == 1 || self ? 2 : 3, action.Reactions.Count);
    }

    [Fact]
    public void EnemyAuraFourRemainsOutsideAdmission()
        => Assert.Equal("aura-caster", Assert.Throws<BattleRuleException>(() =>
            HealingTargetRules.ValidateAura(EnemyAura(4, 60, 15, false).Definition)).Code);

    [Theory]
    [InlineData(true, 388u, true)]
    [InlineData(false, 388u, false)]
    [InlineData(true, 0u, false)]
    public void RareDoubleSilencerAppliesOnlyToSpellKnowingTargetsAtDelivery(bool knowsSpells, uint seed, bool applies)
    {
        var battle = SilenceSpellTests.Battle(d =>
        {
            if (!knowsSpells) d["actors"]![0]!["spells"] = new JsonArray();
        });
        var actor = battle.GetActor(SilenceSpellTests.Smoke);
        var d = actor.Definition;
        var rule = PhysicalCriticalRule.SilenceWithRareDoubleAndCounter;
        var definition = new BattleActorDefinition(d.Actor, d.ClassRule, d.Level, d.MaxHp, d.MaxMp,
            d.Attack, d.Defense, d.Agility, d.ExtraRoundAction, d.Move, d.Spells,
            d.Physical! with { Critical = rule }, d.Mover, d.SourceLoadout);
        var silencer = new BattleActorState(actor.Deployment with { Definition = definition }, actor.Hp,
            actor.Mp, actor.Exp, new(4, 2), actor.Kills, actor.Defeats, activationWord: actor.ActivationWord);
        battle = battle.With(mainSeed: seed << 16, actors: battle.Actors.Select(a => a.Actor == actor.Actor ? silencer : a));
        var action = PhysicalBattleAction.PrepareSourceDefault(battle, actor.Actor, new(4, 2), SilenceSpellTests.Mage);
        Assert.Equal(32, rule.DoubleChanceDenominator); Assert.Equal(32, rule.CounterChanceDenominator);
        Assert.False(action.Reactions[0].Critical);
        Assert.Equal(applies ? (ushort?)0x300 : null, action.Reactions[0].InflictedSilence);
        var snapshot = new SessionSnapshot(Guid.NewGuid(), 0, 0, new ActiveBattle(battle, null),
            new StoryState([]), SessionStopReason.SimulationWait);
        var result = BattleSceneContinuation.Begin(snapshot, action, []);
        for (int i = 0; i < 30 && result.Snapshot.BattleScene is { } scene; i++)
        {
            if (!applies && scene.Phase == BattleScenePhase.End) break;
            result = BattleSceneContinuation.Submit(result.Snapshot, scene.RequiresAcknowledgement
                ? new Acknowledge(scene.Token) : new CompletePresentation(scene.Token, scene.CompletionKind));
            Assert.Null(result.Failure);
            if (applies && result.Snapshot.Battle.GetActor(SilenceSpellTests.Mage).Status == 0x300) break;
        }
        Assert.Equal(applies ? 0x300 : 0, result.Snapshot.Battle.GetActor(SilenceSpellTests.Mage).Status);
    }

    [Fact]
    public void HealerFivePointOrderPrecedesPursuitAndFailedPursuitStays()
    {
        var before = SourceEnemyAiTests.State(active: true, commandset: 4, primaryRegion: 15,
            peer: false, blockSouth: false, allyPosition: new(5, 15));
        var source = before.Definition;
        var owner = before.Actors[0].Actor;
        var definition = new BattleDefinition(source.Encounter, source.Map, source.Width, source.Height,
            source.Terrain, source.Deployments, source.Spells.Values,
            initialization: new([], BattleRegionProgram.None, aiPoints: [new(9, 5)]));
        var ordered = new EngineBattleState(definition, before.Actors.Select(a => a.Actor == owner
            ? a.With(primaryOrder: 64) : a), before.MainSeed, before.ThinkingSeed, before.Round,
            before.Queue, before.Cursor, before.Gold, regions: before.Regions);
        var move = SourceEnemyAi.Resolve(ordered, owner);
        Assert.Equal(new MapPosition(7, 5), move.Destination);
        Assert.Equal(new[] { "ai-command-heal3", "ai-command-move-order5" },
            move.Effects.Where(e => e.Kind.StartsWith("ai-command-")).Select(e => e.Kind));
        var empty = before.With(actors: before.Actors.Select(a => a.Actor == owner ? a : a.With(hp: 0)));
        var stay = SourceEnemyAi.Resolve(empty, owner);
        Assert.Equal(empty.GetActor(owner).Position, stay.Destination);
        Assert.Contains(stay.Effects, e => e.Kind == "ai-command-move3" && e.After == -1);
        Assert.Contains(stay.Effects, e => e.Kind == "ai-stay");
        Assert.DoesNotContain(stay.Effects, e => e.Kind == "ai-command-move-order2");
    }

    [Fact]
    public void HealerFiveChoosesSupportBeforeAttacking()
    {
        var before = SilenceSpellTests.Battle(document =>
            document["encounters"]![0]!["placements"]![2]!["initialization"]!["commandset"] = 4);
        var chosen = EnemySpellDecisionTests.Decide(before, SilenceSpellTests.Smoke);
        Assert.Equal(BattleActionKind.SupportSpell, chosen.ChosenAction!.Value.Kind);
        Assert.Contains(chosen.Effects, effect => effect.Kind == "ai-command-support" && effect.After == 0);
        Assert.DoesNotContain(chosen.Effects, effect => effect.Kind == "ai-command-attack2");
    }

    [Fact]
    public void HealerFiveAttacksAfterFailedHealingAndSupport()
    {
        var before = EnemySpellDecisionTests.Battle(document =>
        {
            document["encounters"]![0]!["placements"]![2]!["initialization"]!["commandset"] = 4;
            document["encounters"]![0]!["placements"]![2]!["initialization"]!["primaryOrder"] = 255;
            document["start"]!["actors"]![3]!["hp"] = 30;
        });
        before = before.With(actors: before.Actors.Select(actor => actor.Actor == EnemySpellDecisionTests.Scout
            ? actor.With(position: new(6, 4)) : actor));
        var chosen = EnemySpellDecisionTests.Decide(before, EnemySpellDecisionTests.Cleric);
        Assert.Equal(EnemySpellDecisionTests.Scout, chosen.Target);
        Assert.Equal(new[] { "ai-command-heal3", "ai-command-move-order5", "ai-command-support", "ai-command-attack2" },
            chosen.Effects.Where(effect => effect.Kind.StartsWith("ai-command-")).Select(effect => effect.Kind));
    }

    [Fact]
    public void HealerFiveHealsBeforeAnAvailableAttack()
    {
        var before = EnemySpellDecisionTests.Battle(document =>
            document["encounters"]![0]!["placements"]![2]!["initialization"]!["commandset"] = 4);
        before = before.With(actors: before.Actors.Select(actor => actor.Actor == EnemySpellDecisionTests.Scout
            ? actor.With(position: new(6, 4)) : actor));
        var chosen = EnemySpellDecisionTests.Decide(before, EnemySpellDecisionTests.Cleric);
        Assert.Equal(EnemySpellDecisionTests.Wounded, chosen.Target);
        Assert.Equal(BattleActionKind.Healing, chosen.ChosenAction!.Value.Kind);
        Assert.Contains(chosen.Effects, effect => effect.Kind == "ai-command-heal3" && effect.After == 0);
        Assert.DoesNotContain(chosen.Effects, effect => effect.Kind.StartsWith("ai-command-move-order"));
    }

    [Fact]
    public void HealerFivePursuesWithoutTheLeaderFollowFallback()
    {
        var before = SourceEnemyAiTests.State(active: true, commandset: 4,
            primaryRegion: 15, peer: false, blockSouth: false, allyPosition: new(5, 15));
        var actor = before.Actors[0].Actor;
        var chosen = SourceEnemyAi.Resolve(before, actor);
        Assert.NotEqual(before.GetActor(actor).Position, chosen.Destination);
        Assert.Null(chosen.ChosenAction);
        Assert.Equal(new[] { "ai-command-heal3", "ai-command-move-order5", "ai-command-support",
            "ai-command-attack2", "ai-command-move3" },
            chosen.Effects.Where(effect => effect.Kind.StartsWith("ai-command-")).Select(effect => effect.Kind));
        Assert.DoesNotContain(chosen.Effects, effect => effect.Kind == "ai-command-move-order2");
    }
}
