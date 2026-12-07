using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;

namespace Sf2.Remake.GodotAdapter.Localization;

internal static class SpellDescriptions
{
    internal static string ReadGroup(ScenarioDefinition definition, SessionSnapshot snapshot,
        IReadOnlyList<SpellRef> spells, BattleDeploymentDefinition? caster = null)
    {
        if (spells.Count == 0) return "";
        List<string> rows = [];
        foreach (var spell in spells)
        {
            var facts = SpellDescriptionFacts.Inspect(definition, snapshot, spell, caster);
            string header = facts.MpCost is { } mp ? $"Lv.{spell.Level} ({mp} MP)" : $"Lv.{spell.Level}";
            string[] parts = Read(facts).Split('\n', StringSplitOptions.RemoveEmptyEntries);
            string summary = parts.Length == 0 ? "" : parts[0];
            for (int i = 1; i < parts.Length; i++)
                summary += (summary.EndsWith('。') ? "" : " ") + parts[i];
            rows.Add($"{header} · {summary}");
        }
        return string.Join("\n", rows);
    }

    internal static string Read(SpellDescriptionFacts facts)
    {
        List<string> lines = [Effect(facts)];
        string? target = facts.Target switch
        {
            SpellTarget.Self => GameText.Get("spell-description.self"),
            SpellTarget.AllAllies => GameText.Get("spell-description.all-allies"),
            SpellTarget.PartyMember => GameText.Get("spell-description.party-member"),
            SpellTarget.Ally => facts.Radius > 0 ? GameText.Get("spell-description.ally-area", facts.Radius) : GameText.Get("spell-description.ally"),
            SpellTarget.Enemy => facts.Radius > 0 ? GameText.Get("spell-description.enemy-area", facts.Radius) : GameText.Get("spell-description.enemy"),
            _ => null,
        };
        if (target is not null)
            lines.Add(facts.MinimumRange is { } minimum
                ? target + " " + GameText.Get("battle.range", minimum, facts.MaximumRange!)
                : target);
        if (facts.Effect is SpellEffect.CurePoison or SpellEffect.CurePoisonAndParalysis or SpellEffect.CurePoisonParalysisAndCurse && facts.FieldPayment is not null)
            lines.Add(GameText.Get("spell-description.cure-payment"));
        if (facts.Effect != SpellEffect.NoEffect && facts.FieldPayment is { } payment && payment != facts.MpCost)
            lines.Add(GameText.Get("spell-description.clamped-mp", payment));
        if (facts.SuppressedBySilence)
            lines.Add(GameText.Get("spell-description.silenced"));
        if (facts.Reason is { } reason && (facts.Effect is not null || reason.Kind != SessionFailureKind.UnsupportedCapability))
            lines.Add(Refusal(reason));
        return string.Join("\n", lines);
    }

    internal static string Refusal(SessionFailure reason) => reason.Code switch
    {
        "field-egress-context" or "egress-map" => GameText.Get("spell-description.no-refuge"),
        _ => GameText.BattleRecovery(reason),
    };

    internal static string Damage(AttackSpellElement element) =>
        GameText.Get("spell-description.damage." + element.ToString().ToLowerInvariant());

    private static string Effect(SpellDescriptionFacts facts) => facts.Effect switch
    {
        SpellEffect.RestoreHp when facts.HealingLimit is { } limit => GameText.Get("spell-description.hp-limit", limit),
        SpellEffect.RestoreHp => GameText.Get("spell-description.hp"),
        SpellEffect.FullHp => GameText.Get("spell-description.full-hp"),
        SpellEffect.CurePoison => GameText.Get("item-description.poison"),
        SpellEffect.CurePoisonAndParalysis => GameText.Get("item-description.poison-paralysis"),
        SpellEffect.CurePoisonParalysisAndCurse => GameText.Get("spell-description.curse"),
        SpellEffect.Damage when facts.Element is { } element => Damage(element),
        SpellEffect.InstantDeath => GameText.Get("spell-description.instant-death"),
        SpellEffect.Silence => GameText.Get("spell-description.inflict-silence"),
        SpellEffect.Sleep => GameText.Get("spell-description.sleep"),
        SpellEffect.Muddle => GameText.Get("spell-description.muddle"),
        SpellEffect.LowerDefenseAndAgility => GameText.Get("spell-description.slow"),
        SpellEffect.RaiseDefenseAndAgility => GameText.Get("spell-description.boost"),
        SpellEffect.RaiseAttack => GameText.Get("item-description.raise-attack"),
        SpellEffect.Retreat => GameText.Get("item-description.retreat"),
        SpellEffect.ReturnToRefuge => GameText.Get("spell-description.refuge"),
        SpellEffect.NoEffect => GameText.Get("spell-description.free"),
        _ => GameText.Get("spell-description.unsupported"),
    };
}
