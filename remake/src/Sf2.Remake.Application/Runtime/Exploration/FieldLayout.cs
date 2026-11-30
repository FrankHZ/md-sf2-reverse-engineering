using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Application.Content.Scenarios;

namespace Sf2.Remake.Application.Runtime.Exploration;

// ConvertMapPixelCoordinatesToOffset: field layer != 0 selects the secondary
// plane's layout origin. Parallax affects drawing, not collision coordinates.
public static class FieldLayout
{
    // Explicit field and battlefield loads both apply the persistent copies before opening chests.
    public static WorkingMapLayout Load(ExplorationMapDefinition map, IReadOnlyList<int> flags)
    {
        var layout = map.Layout;
        foreach (var copy in map.LayoutEvents?.Flags ?? [])
            if (flags.Contains(copy.Flag)) layout = layout.ApplyBlockCopy(copy.Copy);
        return FieldSearch.RestoreChests(layout, map.Search, flags);
    }

    public static bool HasPackedVerticalRear(ExplorationViewArea? area) =>
        area is { Layer: 254 or 255, ForegroundX: 0, ForegroundY: 0, ParallaxBX: 16, ParallaxBY: 256,
            AutoscrollAX: 0, AutoscrollAY: 0, AutoscrollBX: 0, AutoscrollBY: 1, BackgroundY: 0 } &&
        area.BackgroundX > area.MaxX && area.BackgroundX < WorkingMapLayout.ColumnCount;

    internal static (int X, int Y) Offset(ExplorationState world, EntityMotionState motion, bool inBattle = false)
    {
        if (inBattle || motion.Layer == 0 || world.Definition.ViewAreas.Count == 0) return (0, 0);
        var position = world.PlayerEntity.Position;
        var area = world.Definition.ViewAreas.FirstOrDefault(row => position.X >= row.MinX && position.X <= row.MaxX &&
            position.Y >= row.MinY && position.Y <= row.MaxY);
        // An explicit scene may park the player off-map while its actors keep moving.
        if (area is null && world.Definition.ViewAreas.Count == 1) area = world.Definition.ViewAreas[0];
        if (area is null) throw new BattleRuleException("field-layer-area", "map.layout", true);
        return area.Layer == 0 ? (area.ForegroundX, area.ForegroundY) : (area.BackgroundX, area.BackgroundY);
    }

    internal static ushort? Word(ExplorationState world, EntityMotionState motion, int x, int y, bool inBattle = false)
    {
        var offset = Offset(world, motion, inBattle);
        x += offset.X; y += offset.Y;
        return x is >= 0 and < 64 && y is >= 0 and < 64 ? world.Layout[x, y] : null;
    }
}
