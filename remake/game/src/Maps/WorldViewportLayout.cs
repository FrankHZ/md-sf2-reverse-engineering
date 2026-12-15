using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.GodotAdapter.Maps;

// Disposable presentation geometry, shared across view lifetimes; no session mutation.
internal sealed class WorldViewportLayout
{
    internal const int SourceCell = 24, PixelScale = 4, CellSize = SourceCell * PixelScale;
    internal static readonly Vector2 LogicalHalfFrame = new(120, 108);
    private MapId? _map;
    private Vector2 _target;
    private Rect2 _bounds;
    internal Vector2 ViewportSize { get; private set; }
    internal Vector2 Origin { get; private set; }
    internal bool Settled => Origin.DistanceTo(_target) < 0.26f;
    internal Rect2 Bounds => _bounds;
    internal Rect2 Screen => ScreenAt(Origin);
    // Explicit scene planes retain their source origin even when the modern
    // camera's framing is clamped. Project the display area with the drawn origin.
    internal Rect2 ScreenAt(Vector2 origin) => new Rect2((_bounds.Position - origin) * PixelScale,
        _bounds.Size * PixelScale).Intersection(new(Vector2.Zero, ViewportSize));

    internal static Rect2 FieldBounds(ExplorationState world, LogicalView? view = null)
    {
        // LoadScene selects its area from an explicit origin independently of the
        // retained player. Never clamp that story camera to the player's old room.
        if (view is not null)
            return new(view.Area.MinX * SourceCell, view.Area.MinY * SourceCell,
                (view.Area.MaxX - view.Area.MinX + 1) * SourceCell,
                (view.Area.MaxY - view.Area.MinY + 1) * SourceCell);
        var area = world.Definition.Traversal.SelectActiveArea(world.PlayerEntity.Position)!.Area;
        return new(area.MinimumX * SourceCell, area.MinimumY * SourceCell,
            (area.MaximumX - area.MinimumX + 1) * SourceCell,
            (area.MaximumY - area.MinimumY + 1) * SourceCell);
    }

    internal void Focus(MapId map, Rect2 bounds, Vector2 point, Vector2 viewport, bool story = false)
    {
        // Packed rooms on one map are separate display spaces. Their ordinary warp
        // transition must not pan through the intervening unopened storage.
        bool changed = _map != map || _bounds.HasArea() && !_bounds.Intersects(bounds);
        // Preserve the current center anchor before applying ordinary follow/dead-zone rules.
        // Explicit story framing and new display spaces remain authoritative.
        if (!changed && !story)
            Origin += (ViewportSize - viewport) / (2 * PixelScale);
        _map = map; _bounds = bounds; ViewportSize = viewport;
        Vector2 extent = viewport / PixelScale;
        // Keep the subject clear of bottom overlays without reserving world space for UI.
        Vector2 center = extent / 2 - new Vector2(0, 24);
        Vector2 desired = point - center;
        if (!story && !changed)
        {
            var displacement = point - (Origin + center);
            Vector2 dead = new(24, 12);
            desired = Origin + new Vector2(
                displacement.X - Mathf.Clamp(displacement.X, -dead.X, dead.X),
                displacement.Y - Mathf.Clamp(displacement.Y, -dead.Y, dead.Y));
        }
        _target = Clamp(desired, extent);
        Origin = changed ? _target : Clamp(Origin, extent);
    }

    private Vector2 Clamp(Vector2 desired, Vector2 extent) => new(
        Axis(desired.X, _bounds.Position.X, _bounds.Size.X, extent.X),
        Axis(desired.Y, _bounds.Position.Y, _bounds.Size.Y, extent.Y));
    private static float Axis(float desired, float low, float size, float extent) =>
        size <= extent ? low + (size - extent) / 2 : Mathf.Clamp(desired, low, low + size - extent);

    internal void Advance(double delta, bool immediate = false, ushort? storySpeed = null)
    {
        Origin = immediate ? _target : Origin.MoveToward(_target, (float)(Math.Min(delta, 0.05) * (storySpeed is > 0 ? storySpeed.Value * 60.0 / 16 : 180)));
        // Integral output pixels retain nearest sampling while panning.
        Origin = (Origin * PixelScale).Round() / PixelScale;
    }

    internal static Vector2 Plane(Vector2 origin, ExplorationViewArea area, bool foreground) => foreground
        ? origin * new Vector2(area.ParallaxAX, area.ParallaxAY) / 256 + new Vector2(area.ForegroundX, area.ForegroundY) * SourceCell
        : origin * new Vector2(area.ParallaxBX, area.ParallaxBY) / 256 + new Vector2(area.BackgroundX, area.BackgroundY) * SourceCell;

    // The packed layout can contain another area's main plane beside stationary
    // rear-plane art. A sibling outside the source camera's reach belongs to its
    // own room even when the wider presentation can address those layout cells.
    internal static Rect2I[] PackedRearExclusions(ExplorationState world, LogicalView? view)
    {
        if (view is not { Area: { Layer: not 0, AutoscrollBX: 0, AutoscrollBY: 0 } area } ||
            view.DisplayArea != area || world.Definition.ViewAreas.Count < 2 ||
            (area.ParallaxBX == 256 && area.ParallaxBY == 256))
            return [];

        Vector2 frame = LogicalHalfFrame * 2;
        Vector2 first = new Vector2(area.MinX, area.MinY) * SourceCell;
        Vector2 last = (new Vector2(area.MaxX, area.MaxY) * SourceCell - frame).Max(first);
        Vector2 begin = (Plane(first, area, false) / SourceCell).Floor();
        Vector2 end = ((Plane(last, area, false) + frame) / SourceCell).Ceil();
        Rect2I sourceReach = new((Vector2I)begin, (Vector2I)(end - begin));
        var rooms = world.Definition.ViewAreas.Where(other => other != area)
            .Select(other => new Rect2I(other.MinX, other.MinY, other.MaxX - other.MinX + 1, other.MaxY - other.MinY + 1))
            .Where(other => !other.Intersects(sourceReach))
            .ToArray();

        // A rear plane packed entirely below the main area starts at its first reachable row.
        // Screen expansion can otherwise sample preceding rows from the shared layout.
        int firstRow = sourceReach.Position.Y;
        return firstRow <= area.MaxY ? rooms :
            [.. rooms, new Rect2I(0, 0, WorkingMapLayout.ColumnCount, Math.Min(firstRow, WorkingMapLayout.RowCount))];
    }

    internal static Vector2 LogicalPlane(LogicalView view, bool foreground) => foreground
        ? new Vector2(view.AX.Position, view.AY.Position) / 16
        : new Vector2(view.BX.Position, view.BY.Position) / 16;

    // The target-following rear plane stores the aperture in a packed 19-cell square.
    // Use the same opaque edge extension as the battle viewport for wider framing.
    internal static Rect2I? ApertureBounds(LogicalView? view) =>
        view?.Area is { Layer: not 0, AutoscrollBX: 128, AutoscrollBY: 128 } area
            ? new Rect2I(area.BackgroundX, area.BackgroundY, 19, 19) : null;

    internal static Vector2 ApertureOffset(Rect2I bounds, Vector2 target) =>
        (Vector2)(bounds.Position + bounds.Size / 2) * SourceCell - target;

    internal static Rect2I? PackedVerticalRear(ExplorationViewArea? area) =>
        FieldLayout.HasPackedVerticalRear(area)
            ? new Rect2I(area!.BackgroundX, 0, WorkingMapLayout.ColumnCount - area.BackgroundX, WorkingMapLayout.RowCount)
            : null;

    // Detached scenes can pair two equal, full-height strips side by side.
    // The rear storage persists through signed speed changes and the final stop.
    internal static Rect2I? AdjacentSceneRear(LogicalView? view)
    {
        if (view is not { TargetSlot: null, Area: { Layer: 255, MinX: 0, MinY: 0,
            ForegroundX: 0, ForegroundY: 0, BackgroundY: 0,
            ParallaxAX: 256, ParallaxAY: 256, ParallaxBX: 256, ParallaxBY: 256,
            AutoscrollAX: 0, AutoscrollAY: 0, AutoscrollBX: 0, AutoscrollBY: not (128 or -128) } area } ||
            area.MaxY + 1 != WorkingMapLayout.RowCount || area.BackgroundX != area.MaxX + 1 ||
            area.BackgroundX * 2 > WorkingMapLayout.ColumnCount)
            return null;

        return new Rect2I(area.BackgroundX, 0, area.MaxX + 1, WorkingMapLayout.RowCount);
    }

    // Keep the legal horizontal clip within the rear storage when it fits.
    // The plane still uses the nominal parallax origin through the interior.
    internal static float FitPackedRearX(float origin, Rect2 screen, int firstColumn, int columnCount)
    {
        float first = firstColumn * SourceCell - screen.Position.X / PixelScale;
        float last = (firstColumn + columnCount) * SourceCell - screen.End.X / PixelScale;
        return screen.HasArea() && first <= last ? Mathf.Clamp(origin, first, last) : origin;
    }

    internal static (int X, int Y) SampleCell(int x, int y, MapOverlayOffset offset, Rect2I? repeatEdges,
        Rect2I? verticalRear = null)
    {
        x += offset.X;
        y += offset.Y;
        if (verticalRear is { } rear)
            return x < rear.Position.X || x >= rear.End.X ? (-1, -1) :
                (x, ((y % rear.Size.Y) + rear.Size.Y) % rear.Size.Y);
        return repeatEdges is { } bounds
            ? (Math.Clamp(x, bounds.Position.X, bounds.End.X - 1), Math.Clamp(y, bounds.Position.Y, bounds.End.Y - 1))
            : (x, y);
    }
}
