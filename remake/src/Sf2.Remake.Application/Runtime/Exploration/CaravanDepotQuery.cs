using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Exploration;

public sealed record DepotAppraisal(byte Item, string Name, string Kind, uint? SaleValue,
    IReadOnlyList<ActorRef>? Eligible, bool WiderAppraisalUnavailable)
{
    public string? DescriptionKey { get; init; }
}

public enum DepotEntry { Available, Unsettled, Riding, Unavailable }

public static class CaravanDepotQuery
{
    public static bool Allows(this CaravanWait wait, DepotAction action) => Enum.IsDefined(action) && (!wait.FromAdventure ||
        action is DepotAction.Look or DepotAction.Deposit or DepotAction.Derive);

    internal static DepotEntry Entry(ScenarioDefinition definition, SessionSnapshot current)
    {
        if (!current.HasSettledFieldEntry) return DepotEntry.Unsettled;
        var world = current.Exploration!;
        if (world.TravelMode != FieldTravelMode.Walking) return DepotEntry.Riding;
        if (world.Party.ItemCustody is not { } custody || definition.Exploration?.PartyFlags is not { } layout ||
            (definition.PrivateDefinitions?.Items.Count ?? definition.FieldPreparation?.Items.Count ?? 0) == 0 ||
            custody.Depot.Any(stack => !Supported(definition, stack.Word)))
            return DepotEntry.Unavailable;

        var joined = MapPartyMembership.Rebuild(current.Story.Flags, layout).Joined.ToHashSet();
        var members = PartyDetailsQuery.Query(definition, current)!.Members;
        if (joined.Count == 0 || joined.Count != members.Count) return DepotEntry.Unavailable;
        foreach (var member in members)
        {
            if (member.Deployment?.Initialization?.AllyPartyMember is not { } index || !joined.Remove(index) ||
                member.Carried.Initialized == false) return DepotEntry.Unavailable;
            var pack = member.Carried.SourceLoadout ?? member.Carried.Progress?.SourceLoadout ?? member.Deployment.Definition.SourceLoadout;
            if (pack?.Items.Count != 4 || pack.Items.Any(word => word > 511 || word != 127 && !Supported(definition, word)))
                return DepotEntry.Unavailable;
        }
        return DepotEntry.Available;
    }

    public static string Name(ScenarioDefinition definition, byte item) => Terms(definition, item).Name;

    public static DepotAppraisal Look(ScenarioDefinition definition, SessionSnapshot current, byte item)
    {
        var terms = Terms(definition, item);
        var source = definition.PrivateDefinitions?.Items.GetValueOrDefault(item);
        var members = PartyDetailsQuery.Query(definition, current)!.Members;
        bool weapon = members.Any(member => member.Deployment?.Definition.Equipment?.Weapons.ContainsKey(item) == true);
        var ringDefinition = members.Select(member => member.Deployment?.Definition.Equipment?.Rings.GetValueOrDefault(item))
            .FirstOrDefault(ring => ring is not null);
        bool ring = ringDefinition is not null;
        var eligible = weapon || ring ? members.Where(member => member.Deployment is { } deployment &&
                BattleEquipment.IsEligible(deployment.Definition, item))
            .Select(member => member.Carried.Actor).ToArray() : null;
        bool consumable = source?.ItemTypeExpression == "CONSUMABLE";
        return new(item, terms.Name, weapon ? "weapon" : ring ? "ring" : consumable ? "consumable" : "other",
            source is null ? null : (uint)source.Price * 3 / 4, eligible, !weapon && !ring && !consumable)
            { DescriptionKey = ringDefinition?.DepotDescriptionKey };
    }

    internal static BattleDiscardItem Terms(ScenarioDefinition definition, byte item)
    {
        if (item < 127 && definition.PrivateDefinitions?.Items.TryGetValue(item, out var source) == true)
        {
            var flags = source.ItemTypeExpression.Split('|', StringSplitOptions.TrimEntries);
            return new(item, source.DisplayName, flags.Contains("RARE"), flags.Contains("UNSELLABLE"));
        }
        return definition.FieldPreparation?.Items.GetValueOrDefault(item)
            ?? throw new BattleRuleException("depot-item-unavailable", "depot.item", true);
    }

    internal static bool Supported(ScenarioDefinition definition, ushort word)
    {
        byte item = (byte)(word & 127);
        if (definition.PrivateDefinitions is { } source ? !source.Items.ContainsKey(item) :
            definition.FieldPreparation?.Items.ContainsKey(item) != true)
            return false;
        return (word & BattleInventory.Broken) == 0 || definition.Encounters.Values
            .SelectMany(encounter => encounter.Deployments)
            .Any(row => row.Faction == BattleFaction.Ally && BattleEquipment.CanBeDamaged(row.Definition, item));
    }

    internal static bool Cursed(ScenarioDefinition definition, ushort word) =>
        definition.PrivateDefinitions?.Items.GetValueOrDefault((byte)(word & 127))?.ItemTypeExpression
            .Split('|', StringSplitOptions.TrimEntries).Contains("CURSED") == true;
}
