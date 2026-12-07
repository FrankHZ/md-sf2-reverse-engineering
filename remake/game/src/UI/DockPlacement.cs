using Godot;

namespace Sf2.Remake.GodotAdapter.UI;

internal readonly record struct SideDockResult(Vector2 Position, Rect2 Bounds, bool OnLeft);

// Shared side-column docking and subject/menu-reservation avoidance over PresentationCanvas bounds.
internal static class DockPlacement
{
    internal static Vector2 SideOrigin(Rect2 bounds, float width, float margin, float topOffset, bool onLeft) =>
        new(onLeft ? bounds.Position.X + margin : bounds.End.X - margin - width, bounds.Position.Y + topOffset);

    internal static Vector2 DockRight(Rect2 area, float width,
        float margin = StoryTheme.GameplayInset, float topOffset = StoryTheme.BelowMenu) =>
        SideOrigin(area, width, margin, topOffset, onLeft: false);

    internal static Vector2 BesideLeft(Vector2 anchor, float width, float gap = 24f) =>
        new(anchor.X - width - gap, anchor.Y);

    internal static bool Clears(Rect2 rect, Rect2 reservation, Rect2 protection) =>
        (!reservation.HasArea() || !rect.Intersects(reservation)) &&
        (!protection.HasArea() || !rect.Intersects(protection));

    internal static SideDockResult ResolveSideColumn(Rect2 ui, Rect2 area, float width,
        float margin, float topOffset, Func<Vector2, bool> fits)
    {
        var right = SideOrigin(area, width, margin, topOffset, onLeft: false);
        if (fits(right)) return new(right, area, OnLeft: false);

        var left = SideOrigin(area, width, margin, topOffset, onLeft: true);
        if (area != ui && !fits(left))
        {
            var edgeRight = SideOrigin(ui, width, margin, topOffset, onLeft: false);
            if (fits(edgeRight)) return new(edgeRight, ui, OnLeft: false);
            return new(SideOrigin(ui, width, margin, topOffset, onLeft: true), ui, OnLeft: true);
        }
        return new(left, area, OnLeft: true);
    }

    internal static Vector2 ResolveSidePanel(Rect2 ui, Rect2 area, Vector2 size,
        float margin, float topOffset, Rect2 reservation, Rect2 protection) =>
        ResolveSideColumn(ui, area, size.X, margin, topOffset,
            origin => Clears(new(origin, size), reservation, protection)).Position;

    internal static (Vector2 Position, bool OnLeft) ResolveHoverColumn(Rect2 ui, Rect2 area,
        float columnWidth, Vector2 occupiedSize, float margin, float topOffset, float footerTop,
        Rect2 protection, bool preferLeft)
    {
        float leftEdge = area.Position.X + margin;
        float rightEdge = area.End.X - margin - MathF.Max(columnWidth, occupiedSize.X);
        float top = area.Position.Y + topOffset;
        float x = preferLeft ? leftEdge : rightEdge;
        float other = preferLeft ? rightEdge : leftEdge;
        if (protection.HasArea() && new Rect2(new Vector2(x, top), occupiedSize).Intersects(protection))
            (x, other) = (other, x);

        var reservation = PresentationCanvas.MenuReservation(ui);
        var stack = new Rect2(new Vector2(x, top), occupiedSize);
        if (stack.Intersects(reservation))
        {
            stack.Position = new(x, reservation.End.Y);
            if ((protection.HasArea() && stack.Intersects(protection)) || stack.End.Y > footerTop)
            {
                var alternate = new Rect2(new Vector2(other, top), occupiedSize);
                alternate.Position = new(other, PresentationCanvas.ClearMenuTop(alternate, reservation));
                if ((!protection.HasArea() || !alternate.Intersects(protection)) && alternate.End.Y <= footerTop)
                    stack = alternate;
            }
        }
        return (stack.Position, Mathf.IsEqualApprox(stack.Position.X, leftEdge));
    }
}
