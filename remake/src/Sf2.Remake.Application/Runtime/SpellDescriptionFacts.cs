using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;

namespace Sf2.Remake.Application.Runtime;

public enum SpellEffect
{
    RestoreHp, FullHp, CurePoison, CurePoisonAndParalysis, Damage,
    Silence, Sleep, LowerDefenseAndAgility, RaiseDefenseAndAgility, RaiseAttack,
    Retreat, ReturnToRefuge, NoEffect, CurePoisonParalysisAndCurse, InstantDeath, Muddle,
}

public enum SpellTarget { Self, Ally, Enemy, AllAllies, PartyMember }

// A read of one offered level in its current caller. Selection and payment stay with the rules.
public sealed record SpellDescriptionFacts(SpellRef Spell, byte? MpCost, SpellEffect? Effect = null,
    SpellTarget? Target = null, byte? MinimumRange = null, byte? MaximumRange = null, byte Radius = 0,
    AttackSpellElement? Element = null, int? HealingLimit = null, byte? FieldPayment = null,
    bool SuppressedBySilence = false, SessionFailure? Reason = null)
{
    internal static SpellEffect DescribeCure(byte rank) => PoisonCureRules.SpellMask(rank) switch
    {
        PoisonCureRules.Poison => SpellEffect.CurePoison,
        PoisonCureRules.PoisonAndStun => SpellEffect.CurePoisonAndParalysis,
        _ => SpellEffect.CurePoisonParalysisAndCurse,
    };

    public static SpellDescriptionFacts Inspect(ScenarioDefinition definition, SessionSnapshot snapshot,
        SpellRef spell, BattleDeploymentDefinition? caster = null)
    {
        BattleDefinition? encounter = snapshot.Mode == SessionMode.Battle ? snapshot.Battle.Definition :
            snapshot.Exploration is { } field ? definition.Encounters.GetValueOrDefault(field.Party.Encounter) : null;
        var healing = encounter?.Spells.GetValueOrDefault(spell) ??
            definition.Encounters.Values.Select(e => e.Spells.GetValueOrDefault(spell)).FirstOrDefault(s => s is not null);
        var attack = encounter?.AttackSpells.GetValueOrDefault(spell) ??
            definition.Encounters.Values.Select(e => e.AttackSpells.GetValueOrDefault(spell)).FirstOrDefault(s => s is not null);
        var support = encounter?.SupportSpells.GetValueOrDefault(spell) ??
            definition.Encounters.Values.Select(e => e.SupportSpells.GetValueOrDefault(spell)).FirstOrDefault(s => s is not null);
        var retreat = encounter?.RetreatSpells.GetValueOrDefault(spell) ??
            definition.Encounters.Values.Select(e => e.RetreatSpells.GetValueOrDefault(spell)).FirstOrDefault(s => s is not null);
        var fieldSpell = snapshot.Mode == SessionMode.Exploration
            ? definition.FieldPreparation?.Spells.GetValueOrDefault(spell) : null;

        if (healing is not null)
        {
            var effect = healing.CuresPoison ? DescribeCure(spell.Level) : SpellEffect.RestoreHp;
            int? limit = null;
            if (!healing.CuresPoison)
            {
                if (healing.Targets == HealingTargets.AuraAllAllies ||
                    (spell is { Value: "heal", Level: 4 } && healing.Power == 255))
                    effect = SpellEffect.FullHp;
                else
                    limit = caster is not null && (caster.Definition.ClassRule is BattleClassRule.Vicar or BattleClassRule.MasterMonk || caster.SourceEnemy.HasValue)
                        ? caster.Definition.CastPower(healing.Power) : healing.Power;
            }
            bool all = healing.Targets == HealingTargets.AuraAllAllies;
            return new(spell, healing.MpCost, effect, all ? SpellTarget.AllAllies : SpellTarget.Ally,
                healing.MinimumRange, healing.MaximumRange, healing.Radius, HealingLimit: limit);
        }
        if (attack is not null)
            return new(spell, attack.MpCost, attack.IsInstantDeath ? SpellEffect.InstantDeath : SpellEffect.Damage,
                SpellTarget.Enemy, attack.MinimumRange, attack.MaximumRange, attack.Radius,
                attack.IsInstantDeath ? null : attack.Element);
        if (support is not null)
            return new(spell, support.MpCost, SupportEffect(support.Effect),
                support.TargetsTeammates ? SpellTarget.Ally : SpellTarget.Enemy,
                support.MinimumRange, support.MaximumRange, support.Radius);
        if (fieldSpell is { Effect: FieldRecoveryEffect.Egress })
            return new(spell, fieldSpell.MpCost, SpellEffect.ReturnToRefuge);
        if (retreat is not null)
            return new(spell, retreat.MpCost, SpellEffect.Retreat, SpellTarget.Self);
        if (fieldSpell is not null)
        {
            SpellEffect? effect = fieldSpell.Effect switch
            {
                FieldRecoveryEffect.NoEffect => SpellEffect.NoEffect,
                FieldRecoveryEffect.CurePoison => SpellEffect.CurePoison,
                FieldRecoveryEffect.CurePoisonAndParalysis => DescribeCure(spell.Level),
                FieldRecoveryEffect.Egress => SpellEffect.ReturnToRefuge,
                _ => null,
            };
            SpellTarget? target = effect is SpellEffect.CurePoison or SpellEffect.CurePoisonAndParalysis or SpellEffect.CurePoisonParalysisAndCurse
                ? SpellTarget.PartyMember : null;
            return new(spell, fieldSpell.MpCost, effect, target);
        }
        return new(spell, definition.PrivateDefinitions?.Spells.GetValueOrDefault(spell)?.MpCost);
    }

    internal static SpellDescriptionFacts Battle(EngineBattleState battle, BattleActorState caster,
        BattleActionRef action, BattleActionAdmission? admission, IHealingRule healingRule, SessionFailure? reason)
    {
        var spell = action.Spell!.Value;
        var definition = battle.Definition;
        var healing = admission?.Spell ?? (action.Kind == BattleActionKind.Healing ? definition.Spells.GetValueOrDefault(spell) : null);
        var attack = admission?.AttackSpell ?? (action.Kind == BattleActionKind.AttackSpell ? definition.AttackSpells.GetValueOrDefault(spell) : null);
        var support = admission?.SupportSpell ?? (action.Kind == BattleActionKind.SupportSpell ? definition.SupportSpells.GetValueOrDefault(spell) : null);
        var retreat = admission?.Retreat ?? (action.Kind == BattleActionKind.Retreat ? definition.RetreatSpells.GetValueOrDefault(spell) : null);
        byte? mpCost = healing?.MpCost ?? attack?.MpCost ?? support?.MpCost ?? retreat?.MpCost;
        var facts = new SpellDescriptionFacts(spell, mpCost, Reason: reason);
        // MP refusal follows effect validation. Read its operands even though this caster cannot pay.
        if (admission is null && reason?.Code != "insufficient-mp") return facts;
        if (healing is not null)
        {
            var effect = healing.CuresPoison ? DescribeCure(spell.Level) : SpellEffect.RestoreHp;
            int? limit = null;
            if (!healing.CuresPoison && healingRule is Sf2HealingRule)
            {
                limit = Sf2HealingRule.RecoveryLimit(caster, healing);
                if (limit is null) effect = SpellEffect.FullHp;
            }
            bool all = healing.Targets == HealingTargets.AuraAllAllies;
            facts = facts with { Effect = effect, Target = all ? SpellTarget.AllAllies : SpellTarget.Ally,
                MinimumRange = healing.MinimumRange, MaximumRange = healing.MaximumRange,
                Radius = healing.Radius, HealingLimit = limit };
        }
        else if (attack is not null)
            facts = facts with { Effect = attack.IsInstantDeath ? SpellEffect.InstantDeath : SpellEffect.Damage, Target = SpellTarget.Enemy,
                MinimumRange = attack.MinimumRange, MaximumRange = attack.MaximumRange,
                Radius = attack.Radius, Element = attack.IsInstantDeath ? null : attack.Element };
        else if (support is not null)
            facts = facts with { Effect = SupportEffect(support.Effect),
                Target = support.TargetsTeammates ? SpellTarget.Ally : SpellTarget.Enemy,
                MinimumRange = support.MinimumRange, MaximumRange = support.MaximumRange, Radius = support.Radius };
        else if (retreat is not null)
            facts = facts with { Effect = SpellEffect.Retreat, Target = SpellTarget.Self };
        return facts with { SuppressedBySilence = reason is null && admission is not null &&
            SilenceRules.Present(caster.Status) && SilenceRules.Cost(action, admission) is not null };
    }

    private static SpellEffect? SupportEffect(SupportSpellEffect effect) => effect switch
    {
        SupportSpellEffect.Silence => SpellEffect.Silence,
        SupportSpellEffect.Sleep => SpellEffect.Sleep,
        SupportSpellEffect.Muddle => SpellEffect.Muddle,
        SupportSpellEffect.Slow => SpellEffect.LowerDefenseAndAgility,
        SupportSpellEffect.Boost => SpellEffect.RaiseDefenseAndAgility,
        SupportSpellEffect.Attack => SpellEffect.RaiseAttack,
        _ => null,
    };
}
