using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Battles;

public enum BattlePresentationKind { Healing, Physical, Item, None, Retreat, AttackSpell, SupportSpell }
public sealed record BattleTargetChoice(ActorRef Actor, bool Enabled, SessionFailure? Reason);
public sealed record BattleActionChoice(BattleActionRef Action, string Label, BattlePresentationKind Presentation,
    byte? MinimumRange, byte? MaximumRange, bool Empty, bool Enabled, SessionFailure? Reason,
    IReadOnlyList<BattleTargetChoice> Targets)
{
    public SpellDescriptionFacts? SpellDescription { get; init; }
}
public sealed record BattleSpellChoice(SpellRef Spell, string Label, BattlePresentationKind Presentation,
    byte? MinimumRange, byte? MaximumRange, bool Enabled, SessionFailure? Reason,
    IReadOnlyList<BattleTargetChoice> Targets)
{
    public SpellDescriptionFacts? Description { get; init; }
}
public sealed record BattleItemChoice(int Slot, string Label, bool Empty, bool Enabled, SessionFailure? Reason,
    IReadOnlyList<BattleTargetChoice> Targets);
public sealed record BattleChoicesSnapshot(Guid SessionId, long Revision, ActorRef? Actor,
    BattleSelectionStage? Stage, MapPosition? Origin, IReadOnlyList<BattleActionChoice> Actions,
    SessionFailure? Failure = null)
{
    public IReadOnlyList<BattleEquipmentChoice> Equipment { get; init; } = [];
    public SessionFailure? EquipmentFailure { get; init; }
    public BattleDiscardChoices Discard { get; init; } = new([]);
    public BattleChest? Search { get; init; }
    public BattleGiveChoices Give { get; init; } = new([], [], []);
    public IReadOnlyList<BattleSpellChoice> Spells => Array.AsReadOnly(Actions.Where(option => option.Action.Spell is not null)
        .Select(option => new BattleSpellChoice(option.Action.Spell!.Value, option.Label, option.Presentation,
            option.MinimumRange, option.MaximumRange, option.Enabled, option.Reason, option.Targets)
            { Description = option.SpellDescription }).ToArray());
    public IReadOnlyList<BattleItemChoice> Items => Array.AsReadOnly(Actions.Where(option => option.Action.ItemSlot is not null)
        .Select(option => new BattleItemChoice(option.Action.ItemSlot!.Value, option.Label, option.Empty,
            option.Enabled, option.Reason, option.Targets)).ToArray());
}

internal static class BattleChoices
{
    internal static SessionFailure Failure(BattlePolicyFault error) =>
        new(SessionFailureKind.InvariantFailure, "battle-policy-failure", "rules", $"{error.Identity}: {error.Operation}");

    internal static SessionFailure Failure(BattleRuleException error) =>
        new(error.Unsupported ? SessionFailureKind.UnsupportedCapability : SessionFailureKind.IllegalCommand,
            error.Code, error.Field, error.Code.Replace('-', ' '));

    internal static SessionFailure Failure(BattleActionRuleFault error) =>
        new(SessionFailureKind.InvariantFailure, error.Kind == BattleActionKind.Healing ? "healing-rule-invariant" : "action-rule-invariant",
            $"rules.{error.Kind.ToString().ToLowerInvariant()}.{error.Operation}",
            $"Action rule {error.Identity} failed at {error.Operation}.");

    internal static BattleActionAdmission RequireAction(SessionRules rules, EngineBattleState battle,
        ActorRef actor, BattleActionRef action)
    {
        if (!Enum.IsDefined(action.Kind)) throw new BattleRuleException("unknown-action", "action", true);
        var rule = rules.Action(action);
        return BattleActionRules.Invoke(rule, "action-admission", () =>
        {
            RequireReference(battle, actor, action);
            var admission = rule.RequireAction(battle, actor, action);
            if (action.Kind == BattleActionKind.Healing &&
                (admission.Spell is not { } spell || !battle.Definition.Spells.TryGetValue(action.Spell!.Value, out var known) || known != spell ||
                    admission.MinimumRange != spell.MinimumRange || admission.MaximumRange != spell.MaximumRange) ||
                action.Kind == BattleActionKind.AttackSpell &&
                (admission.AttackSpell is not { } attack || !battle.Definition.AttackSpells.TryGetValue(action.Spell!.Value, out var knownAttack) || attack != knownAttack ||
                    admission.MinimumRange != attack.MinimumRange || admission.MaximumRange != attack.MaximumRange) ||
                action.Kind != BattleActionKind.AttackSpell && admission.AttackSpell is not null ||
                action.Kind == BattleActionKind.SupportSpell && (admission.SupportSpell is not { } support ||
                    !battle.Definition.SupportSpells.TryGetValue(action.Spell!.Value, out var knownSupport) || support != knownSupport ||
                    admission.MinimumRange != support.MinimumRange || admission.MaximumRange != support.MaximumRange) ||
                action.Kind != BattleActionKind.SupportSpell && admission.SupportSpell is not null ||
                action.Kind == BattleActionKind.Item &&
                !ValidItemAdmission(battle, actor, action, admission) ||
                action.Kind == BattleActionKind.Stay && (admission.MinimumRange is not null || admission.MaximumRange is not null) ||
                action.Kind != BattleActionKind.Healing && admission.Spell is not null ||
                action.Kind != BattleActionKind.Item && (admission.Item is not null || admission.GrowthItem is not null) ||
                action.Kind != BattleActionKind.Item && (admission.RetreatItem is not null || admission.AttackItem is not null || admission.SupportItem is not null) ||
                action.Kind == BattleActionKind.Retreat && (admission.Retreat is not { } retreat ||
                    !battle.Definition.RetreatSpells.TryGetValue(action.Spell!.Value, out var knownRetreat) || retreat != knownRetreat ||
                    admission.MinimumRange != 0 || admission.MaximumRange != 0) ||
                action.Kind != BattleActionKind.Retreat && admission.Retreat is not null)
                throw new InvalidOperationException("Invalid action admission.");
            return admission;
        });
    }

    private static bool ValidItemAdmission(EngineBattleState battle, ActorRef actor, BattleActionRef action, BattleActionAdmission admission)
    {
        byte id = (byte)(battle.GetActor(actor).SourceLoadout!.Items[action.ItemSlot!.Value] & 127);
        if (admission.GrowthItem is { } growth)
            return admission is { Item: null, RetreatItem: null, AttackItem: null, SupportItem: null,
                MinimumRange: 0, MaximumRange: 0 } && growth.ItemId == id &&
                battle.Definition.GrowthItems.GetValueOrDefault(id) == growth;
        if (admission.SupportItem is { } support)
            return admission.Item is null && admission.RetreatItem is null && admission.AttackItem is null &&
                support.ItemId == id && battle.Definition.SupportItems.GetValueOrDefault(id) == support &&
                admission.MinimumRange == support.Effect.MinimumRange && admission.MaximumRange == support.Effect.MaximumRange;
        if (admission.AttackItem is { } attack)
            return admission.Item is null && admission.RetreatItem is null && attack.ItemId == id &&
                battle.Definition.AttackItems.TryGetValue(id, out var knownAttack) && attack == knownAttack &&
                admission.MinimumRange == attack.Effect.MinimumRange && admission.MaximumRange == attack.Effect.MaximumRange;
        if (admission.RetreatItem is { } wing)
            return admission.Item is null && wing.ItemId == id &&
                battle.Definition.RetreatItems.TryGetValue(id, out var known) && wing == known &&
                admission.MinimumRange == 0 && admission.MaximumRange == 0;
        return admission.Item is { } item && item.ItemId == id &&
            battle.Definition.HealingItems.TryGetValue(id, out var healing) && item == healing &&
            admission.MinimumRange == item.MinimumRange && admission.MaximumRange == item.MaximumRange;
    }

    private static void RequireReference(EngineBattleState battle, ActorRef actor, BattleActionRef action)
    {
        bool valid = action.Kind switch
        {
            BattleActionKind.AttackSpell when action.ItemSlot.HasValue => Sf2.Remake.Domain.Gameplay.Sf2.TarosEffectiveness.IsSwordUse(battle.GetActor(actor), action),
            BattleActionKind.Healing or BattleActionKind.Retreat or BattleActionKind.AttackSpell or BattleActionKind.SupportSpell => action.ItemSlot is null && action.Spell is { } spell &&
                battle.GetActor(actor).Spells.Contains(spell),
            BattleActionKind.Item => action.Spell is null && action.ItemSlot is { } slot && slot >= 0 &&
                slot < (battle.GetActor(actor).SourceLoadout?.Items.Count ?? 0),
            _ => action.Spell is null && action.ItemSlot is null,
        };
        if (!valid) throw new BattleRuleException(action.Kind == BattleActionKind.Item ? "item-slot" : "spell-not-known", "action");
    }

    internal static BattleActorState RequireTarget(SessionRules rules, EngineBattleState battle, ActorRef actor,
        MapPosition destination, BattleActionRef action, ActorRef target, BattleSceneDefinition? content,
        bool requireContent)
    {
        var admission = RequireAction(rules, battle, actor, action);
        var rule = rules.Action(action);
        return BattleActionRules.Invoke(rule, "target-admission", () =>
        {
            var patient = rule.RequireTarget(battle, actor, destination, action, target);
            if (!ReferenceEquals(patient, battle.GetActor(target))) throw new InvalidOperationException("Invalid admitted target.");
            if (admission.Spell is { } spell && !SilenceRules.Present(battle.GetActor(actor).Status))
            {
                if (spell.CuresPoison)
                {
                    if (content is not null || requireContent)
                        RequireCureContent(battle, actor, HealingTargetRules.Resolve(battle, actor, destination, spell, target), content);
                }
                else if (spell.IsAura)
                {
                    if (content is not null || requireContent)
                        foreach (var recipient in HealingTargetRules.Resolve(battle, actor, destination, spell, target))
                            HealingSceneCursor.RequireContent(battle, actor, recipient.Actor, content, requireContent);
                }
                else HealingSceneCursor.RequireContent(battle, actor, target, content, requireContent);
            }
            if (admission.Item is { } recovery && (recovery.Effect != HealingItemEffect.RestoreHp || recovery.EquipmentEffect is not null) && (content is not null || requireContent))
                RequireRecoveryItemContent(battle, actor, destination, recovery, target, content);
            if (admission.GrowthItem is not null && (content is not null || requireContent))
                RequireFriendlyItemContent(battle, actor, [patient], content, "growth-item-scene-content");
            if (admission.SupportItem is { } support && (content is not null || requireContent))
            {
                if (!support.Effect.TargetsTeammates) RequireAttackItemContent(battle, actor, target, content);
                else RequireFriendlyItemContent(battle, actor,
                    Sf2SupportSpellAction.Targets(battle, actor, destination, support.Effect, target), content);
            }
            if (admission.AttackItem is not null && (content is not null || requireContent))
                RequireAttackItemContent(battle, actor, target, content);
            return patient;
        });
    }

    private static void RequireRecoveryItemContent(EngineBattleState battle, ActorRef actor, MapPosition destination,
        HealingItemDefinition item, ActorRef target, BattleSceneDefinition? content)
    {
        RequireFriendlyItemContent(battle, actor, HealingTargetRules.ResolveItem(battle, actor, destination, item, target),
            content, "recovery-item-scene-content");
    }

    private static void RequireFriendlyItemContent(EngineBattleState battle, ActorRef actor,
        IReadOnlyList<BattleActorState> recipients, BattleSceneDefinition? content, string error = "equipment-item-scene-content")
    {
        if (content is null || content.Encounter != battle.Definition.Encounter ||
            !content.TryAllyVisual(battle.GetActor(actor), out var user) || !user.Sequences.ContainsKey("item") ||
            recipients.Any(recipient => !content.TryAllyVisual(recipient, out _)))
            throw new BattleRuleException(error, "battleScenes", true);
    }

    private static void RequireAttackItemContent(EngineBattleState battle, ActorRef actor, ActorRef target,
        BattleSceneDefinition? content)
    {
        if (content is null || content.Encounter != battle.Definition.Encounter ||
            !content.TryAllyVisual(battle.GetActor(actor), out var user) || !user.Sequences.ContainsKey("item") ||
            !content.Enemies.ContainsKey(target))
            throw new BattleRuleException("attack-item-scene-content", "battleScenes", true);
    }

    // DETOX consumes ordinary cast/idle actors and scenery, never the HEAL fairy assets/cursor.
    private static void RequireCureContent(EngineBattleState battle, ActorRef actor,
        IReadOnlyList<BattleActorState> recipients, BattleSceneDefinition? content)
    {
        if (content is null) throw new BattleRuleException("cure-scene-content", "battleScenes", true);
        bool Visual(BattleActorState member, bool cast)
        {
            if (!content.TryAllyVisual(member, out var visual) ||
                visual.IdleTicks <= 0 || visual.Frames.Count == 0 ||
                !visual.Frames.All(content.Rasters.ContainsKey) || !visual.Sequences.ContainsKey("idle") ||
                cast && !visual.Sequences.ContainsKey("cast")) return false;
            byte? weapon = BattleEquipment.EquippedWeaponItem(member);
            return weapon is null || visual.Item == weapon;
        }
        if (content.Encounter != battle.Definition.Encounter || !content.Rasters.ContainsKey(content.Background) ||
            !content.Rasters.ContainsKey(content.Ground) || !Visual(battle.GetActor(actor), true) ||
            recipients.Any(recipient => !Visual(recipient, false)))
            throw new BattleRuleException("cure-scene-content", "battleScenes", true);
    }

    internal static BattleActionResolution Prepare(SessionRules rules, EngineBattleState battle, ActorRef actor,
        MapPosition destination, BattleActionRef action, ActorRef? target, BattleSceneDefinition? content = null,
        bool requireContent = false)
    {
        _ = RequireAction(rules, battle, actor, action);
        if (target is { } victim) _ = RequireTarget(rules, battle, actor, destination, action, victim, content, requireContent);
        return BattleActionRules.Prepare(rules.Action(action), battle, actor, destination, action, target, rules.Progression);
    }

    internal static IReadOnlyList<BattleTargetChoice> QueryTargets(SessionRules rules, EngineBattleState battle,
        ActorRef actor, MapPosition destination, BattleActionRef action, BattleSceneDefinition? content, bool requireContent)
    {
        var rule = rules.Action(action);
        var candidates = BattleActionRules.Invoke(rule, "target-query", () =>
        {
            var result = rule.QueryTargets(battle, actor, action).ToArray();
            if (result.Distinct().Count() != result.Length || result.Any(candidate => !battle.Actors.Any(row => row.Actor == candidate)))
                throw new InvalidOperationException("Invalid target query.");
            return result;
        });
        List<BattleTargetChoice> targets = [];
        foreach (var candidate in candidates)
        {
            SessionFailure? reason = null;
            try { _ = RequireTarget(rules, battle, actor, destination, action, candidate, content, requireContent); }
            catch (BattleRuleException error) { reason = Failure(error); }
            catch (BattleActionRuleFault error) { reason = Failure(error); }
            targets.Add(new(candidate, reason is null, reason));
        }
        return targets.AsReadOnly();
    }

    internal static BattleChoicesSnapshot Query(SessionSnapshot current, SessionRules rules,
        BattleSceneDefinition? content, bool requireContent)
    {
        var selection = current.Selection;
        if (!current.HasBattleControl || selection is null)
            return new(current.SessionId, current.Revision, null, null, null, [],
                new(SessionFailureKind.IllegalCommand, "not-player-control", "phase", "not player control"));
        var battle = selection.AtConfirmedStop(current.Battle);
        var caster = battle.GetActor(selection.Actor);
        List<BattleActionChoice> options = [];
        foreach (var rule in rules.Actions)
        {
            BattleActionOffer[] offers;
            try
            {
                offers = BattleActionRules.Invoke(rule, "action-query", () =>
                {
                    var result = rule.QueryActions(battle, selection.Actor).ToArray();
                    if (result.Select(offer => offer.Action).Distinct().Count() != result.Length ||
                        result.Any(offer => offer.Action.Kind != rule.Kind))
                        throw new InvalidOperationException("Invalid action query.");
                    foreach (var offer in result) RequireReference(battle, selection.Actor, offer.Action);
                    return result;
                });
            }
            catch (BattleRuleException error) { return Failed(Failure(error)); }
            catch (BattleActionRuleFault error) { return Failed(Failure(error)); }
            foreach (var offer in offers)
            {
                SessionFailure? failure = null;
                BattleActionAdmission? admission = null;
                IReadOnlyList<BattleTargetChoice> targets = [];
                try
                {
                    BattleMovement.RequireStop(battle, selection.Actor, selection.Preview.Destination);
                    admission = RequireAction(rules, battle, selection.Actor, offer.Action);
                    targets = QueryTargets(rules, battle, selection.Actor, selection.Preview.Destination,
                        offer.Action, content, requireContent);
                    if (offer.Action.Kind != BattleActionKind.Stay && !targets.Any(target => target.Enabled))
                        failure = targets.FirstOrDefault(target => target.Reason?.Kind == SessionFailureKind.UnsupportedCapability)?.Reason
                            ?? targets.FirstOrDefault(target => target.Reason?.Kind == SessionFailureKind.InvariantFailure)?.Reason
                            ?? new(SessionFailureKind.IllegalCommand, offer.Action.Kind == BattleActionKind.Healing ? "no-healing-target" : "no-action-target", "target", "no action target");
                }
                catch (BattleRuleException error) { failure = Failure(error); }
                catch (BattleActionRuleFault error) { failure = Failure(error); }
                var presentation = rule.Kind switch
                {
                    BattleActionKind.Healing => BattlePresentationKind.Healing,
                    BattleActionKind.SupportSpell => BattlePresentationKind.SupportSpell,
                    BattleActionKind.AttackSpell => BattlePresentationKind.AttackSpell,
                    BattleActionKind.Physical => BattlePresentationKind.Physical,
                    BattleActionKind.Item => BattlePresentationKind.Item,
                    BattleActionKind.Retreat => BattlePresentationKind.Retreat,
                    _ => BattlePresentationKind.None,
                };
                options.Add(new(offer.Action, offer.Label, presentation, admission?.MinimumRange, admission?.MaximumRange,
                    offer.Empty, failure is null, failure, targets)
                {
                    SpellDescription = offer.Action.Spell is null ? null :
                        SpellDescriptionFacts.Battle(battle, caster, offer.Action, admission, rules.Healing, failure),
                });
            }
        }
        // Finite spell effects have different rules, but retain the actor's learned ordering.
        var learned = caster.Spells.ToList();
        var spells = options.Where(option => option.Action.Spell is not null)
            .OrderBy(option => learned.IndexOf(option.Action.Spell!.Value)).ToArray();
        int spellIndex = 0;
        var ordered = options.Select(option => option.Action.Spell is null ? option : spells[spellIndex++]).ToArray();
        IReadOnlyList<BattleEquipmentChoice> equipment = [];
        SessionFailure? equipmentFailure = null;
        try { equipment = BattleEquipment.Choices(battle.GetActor(selection.Actor)); }
        catch (BattleRuleException error) { equipmentFailure = Failure(error); }
        return new(current.SessionId, current.Revision, selection.Actor, selection.Stage,
            selection.Preview.Destination, Array.AsReadOnly(ordered)) { Search = BattleSearchContinuation.Query(current), Equipment = equipment, EquipmentFailure = equipmentFailure, Give = BattleGiveSelection.Query(current), Discard = BattleDiscardSelection.Query(current) };

        BattleChoicesSnapshot Failed(SessionFailure failure) => new(current.SessionId, current.Revision,
            selection.Actor, selection.Stage, selection.Preview.Destination, options.AsReadOnly(), failure);
    }
}
