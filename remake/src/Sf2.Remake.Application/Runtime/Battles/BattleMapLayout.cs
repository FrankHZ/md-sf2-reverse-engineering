using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Battles;

internal static class BattleMapLayout
{
    internal static ExplorationMapDefinition? Select(ScenarioDefinition content, BattleDefinition battle) =>
        battle.SourceMapRegion is not { } region ? null : content.Exploration is { } world
            ? world.Maps.GetValueOrDefault(region.Map) : content.Battlefield?.Map;

    internal static EngineBattleState Install(EngineBattleState battle, ExplorationMapDefinition? map,
        IReadOnlyList<int> flags)
    {
        if (map is null) return battle;
        var area = RequireArea(battle.Definition, map);
        var origin = battle.Definition.SourceMapRegion!.Origin;
        var layout = FieldLayout.Load(map.SelectSetup(flags), flags);
        if (origin.X != 0 || origin.Y != 0)
            layout = layout.ApplyBlockCopy(new(origin.X, origin.Y, 0, 0, battle.Definition.Width, battle.Definition.Height));
        var offset = map.OverlayOffsets[area.OneBasedRecordOrdinal - 1];
        var view = map.ViewAreas.ElementAtOrDefault(area.OneBasedRecordOrdinal - 1);
        if ((offset.X != 0 || offset.Y != 0) && view is { Layer: 0 } && map.LayoutEvents is { } events &&
            battle.Actors.FirstOrDefault(actor => actor.Deployment.Initialization?.AllyPartyMember == 0)?.Position is { } leader)
        {
            var roof = MapBlockCopyActionReducer.ActivateOnLoad(layout, MapBlockCopyLifecycleState.Inactive,
                new(false, false), (leader.X + view.ForegroundX) * 384, (leader.Y + view.ForegroundY) * 384, events.Roofs);
            layout = roof?.Layout ?? layout;
        }
        return battle.With(layout: layout);
    }

    internal static OriginalMapTraversalAreaSelection RequireArea(BattleDefinition battle, ExplorationMapDefinition map)
    {
        var region = battle.SourceMapRegion;
        if (region is null || region.Map != map.Map)
            throw new BattleRuleException("battlefield-map", "battle.layout");
        var origin = region.Origin;
        var area = map.Traversal.SelectActiveArea(origin);
        if (origin.X < 0 || origin.Y < 0 || origin.X + battle.Width > 64 || origin.Y + battle.Height > 64 ||
            area is null || !area.Area.Contains(new(origin.X + battle.Width - 1, origin.Y + battle.Height - 1)))
            throw new BattleRuleException("battlefield-map-region-bounds", "battle.layout");
        return area;
    }

    internal static ActiveBattle Copy(ActiveBattle active, WorkingMapBlockCopy copy)
    {
        var layout = active.Battle.Layout ?? throw new BattleRuleException("battle-layout-unavailable", "program.copy", true);
        return active with { Battle = active.Battle.With(layout: layout.ApplyBlockCopy(copy)) };
    }
}
