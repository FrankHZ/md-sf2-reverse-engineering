using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;

namespace Sf2.Remake.Application.Runtime;

public sealed record ItemPromotionPurpose(byte SourceClass, byte DestinationClass, byte MinimumLevel);

public enum ItemStoryPurpose { RibbleTree, DesktopEdge }

public sealed record ItemDescriptionFacts(BattleWeaponDefinition? Weapon, RingStat? RingStat, byte RingBonus,
    bool HasMovementSound, bool? EquipEligible, bool CanBreakOnUse,
    FieldRecoveryEffect? FieldUse, HealingItemDefinition? Recovery, AttackItemDefinition? Attack,
    SupportItemDefinition? Support, bool Retreat, ItemPromotionPurpose? Promotion, ItemStoryPurpose? StoryPurpose)
{
    public GrowthItemEffect? BattleGrowth { get; init; }
}

// Read only. Equipment eligibility belongs to the holder. Promotion describes the material.
public static class ItemDescriptionQuery
{
    public static ItemDescriptionFacts Read(ScenarioDefinition definition, SessionSnapshot snapshot, byte item,
        BattleActorDefinition? holder)
    {
        var field = snapshot.Exploration;
        var encounter = snapshot.Mode == SessionMode.Battle ? snapshot.Battle.Definition :
            field is null ? null : definition.Encounters.GetValueOrDefault(field.Party.Encounter);
        var equipment = holder?.Equipment;
        if (equipment?.ClassMask(item) is null)
            equipment = encounter?.Deployments.Select(row => row.Definition.Equipment)
                .FirstOrDefault(candidate => candidate?.ClassMask(item) is not null);
        var ring = equipment?.Rings.GetValueOrDefault(item);
        var weapon = equipment?.Weapons.GetValueOrDefault(item);
        var fieldUse = field is null || snapshot.Mode != SessionMode.Exploration
            ? null : definition.FieldPreparation?.Effect(item, field.Map);
        var promotion = Sf2ClassRules.PromotionForItem(item) is { } rule &&
            Sf2ClassRules.SourceClass(rule.Destination) is { } destination
            ? new ItemPromotionPurpose(rule.Source, destination, Sf2ClassRules.MinimumPromotionLevel) : null;
        var storyPurpose = (fieldUse, item) switch
        {
            (FieldRecoveryEffect.MapEvent, 112) => ItemStoryPurpose.RibbleTree,
            (FieldRecoveryEffect.MapEvent, 125) => ItemStoryPurpose.DesktopEdge,
            _ => (ItemStoryPurpose?)null,
        };
        return new(weapon, ring?.Stat, ring?.Bonus ?? 0,
            ring?.MovementSound is not null,
            holder?.Equipment?.ClassMask(item) is null ? null : BattleEquipment.IsEligible(holder, item),
            ring?.DamageOnUse == true || weapon?.DamageOnUse == true,
            fieldUse,
            encounter?.HealingItems.GetValueOrDefault(item), encounter?.AttackItems.GetValueOrDefault(item),
            encounter?.SupportItems.GetValueOrDefault(item), encounter?.RetreatItems.ContainsKey(item) == true,
            promotion, storyPurpose) { BattleGrowth = encounter?.GrowthItems.GetValueOrDefault(item)?.Effect };
    }
}
