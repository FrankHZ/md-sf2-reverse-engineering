using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Application.Runtime.Persistence;

internal static class DepotRestore
{
    // Both callers have checked the installed composition before resolving identities.
    internal static SavedDepot.Current Admit(ScenarioDefinition definition, SavedDepot depot)
    {
        if (depot is SavedDepot.Legacy legacy)
        {
            if (!legacy.Items.All(item => CaravanDepotQuery.Supported(definition, item)))
                throw new BattleRuleException("save-item-identity", "save.depot");
            return new(DepotStacks.FromIds(legacy.Items));
        }
        if (depot is not SavedDepot.Current current ||
            !current.Stacks.All(row => CaravanDepotQuery.Supported(definition, row.Word)))
            throw new BattleRuleException("save-depot", "save.depot");
        return current;
    }
}
