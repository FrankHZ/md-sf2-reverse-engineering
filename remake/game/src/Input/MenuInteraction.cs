using Godot;

namespace Sf2.Remake.GodotAdapter.Input;

// Shared menu/list/browse interaction coordinator over MenuPointer.
// Unifies clipped hit-testing, cumulative hover-to-select vs click-to-select browse highlighting,
// keyboard/pad wrap-around stepping, wheel scrolling, and right-click Back handling.
internal sealed class MenuInteraction
{
    internal MenuPointer Pointer { get; } = new();

    internal void Cancel() => Pointer.Cancel();
    internal void ResetForAction() { Pointer.Cancel(); Pointer.ResetHover(); }
    internal void Suspend() => Pointer.Suspend();
    internal void ReleaseIfNeutral() => Pointer.ReleaseIfNeutral();

    internal static int StepIndex(int current, int count, int delta, Func<int, bool>? canSelect = null)
    {
        if (count <= 0 || delta == 0) return current;
        int next = current;
        for (int tried = 0; tried < count; tried++)
        {
            next = ((next + delta) % count + count) % count;
            if (canSelect is null || canSelect(next)) return next;
        }
        return current;
    }

    internal static int HitButton<TButton>(IReadOnlyList<TButton> buttons, Vector2 position,
        Func<TButton, Control?>? clipOf = null, Func<TButton, bool>? canSelect = null) where TButton : Button
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            var button = buttons[i];
            if (!button.IsVisibleInTree()) continue;
            if (canSelect is not null && !canSelect(button)) continue;
            var bounds = button.GetGlobalRect();
            if (clipOf?.Invoke(button) is { } clip) bounds = bounds.Intersection(clip.GetGlobalRect());
            if (bounds.HasPoint(position)) return i;
        }
        return -1;
    }

    internal void HandleListPointer(
        InputEvent input,
        int hit,
        Rect2 rowRect,
        Rect2 backBounds,
        object boundary,
        bool blocked,
        Action<int> onHover,
        Action<int> onActivate,
        Action? onBack = null,
        Action<Vector2, int>? onWheel = null,
        int wheelStep = 112)
    {
        if (input is InputEventMouseMotion motion)
        {
            if (Pointer.Moved(motion) && !blocked && hit >= 0) onHover(hit);
            return;
        }
        if (input is not InputEventMouseButton button) return;
        if (button.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
        {
            Pointer.Cancel();
            if (button.Pressed && onWheel is not null)
                onWheel(button.Position, button.ButtonIndex == MouseButton.WheelUp ? -wheelStep : wheelStep);
            return;
        }
        bool back = onBack is not null && button.ButtonIndex == MouseButton.Right;
        string? id = back ? "back" : button.ButtonIndex == MouseButton.Left && hit >= 0 ? hit.ToString() : null;
        Rect2 rect = back ? backBounds : id is not null ? rowRect : default;
        string? clicked = Pointer.Read(button, id, rect, boundary);
        if (blocked || clicked is null) return;
        if (clicked == "back") onBack!();
        else onActivate(hit);
    }

    // For native-Button modal overlays: routes _Input-side hover selection and right-click Back,
    // returning true only when the event should be consumed before Godot GUI picking.
    internal bool RouteButtonOverlay(
        InputEvent input,
        bool focused,
        bool canHover,
        Rect2 backBounds,
        object boundary,
        Action<Vector2> onHover,
        Action onBack)
    {
        if (input is InputEventMouseMotion { Device: >= 0 } motion)
        {
            if (!focused) { Pointer.Suspend(); return false; }
            if (Pointer.Moved(motion) && canHover && motion.ButtonMask == 0) onHover(motion.Position);
            return false;
        }
        if (input is not InputEventMouseButton button) return false;
        if (!focused)
        {
            Pointer.Suspend();
            return button.ButtonIndex == MouseButton.Right;
        }
        if (button.Pressed && button.ButtonMask.HasFlag(MouseButtonMask.Left | MouseButtonMask.Right))
            Pointer.Suspend();
        if (button.ButtonIndex == MouseButton.Right)
        {
            string? id = backBounds.HasPoint(button.Position) ? "back" : null;
            if (Pointer.Read(button, id, backBounds, boundary) is not null) onBack();
            return true;
        }
        if (button.ButtonIndex != MouseButton.Left) Pointer.Cancel();
        return false;
    }

    // For click-to-select browse surfaces (such as MemberPageView): displays hover highlight
    // without changing selection, clears highlight on drag/wheel/chord, and owns right-click Back.
    internal bool RouteBrowsePointer(
        InputEvent input,
        Rect2 backBounds,
        object boundary,
        Action<Vector2> onHover,
        Action clearHover,
        Action onBack)
    {
        if (input is InputEventMouseMotion motion)
        {
            Pointer.Moved(motion);
            if (motion.ButtonMask == 0) onHover(motion.Position);
            else clearHover();
            return false;
        }
        if (input is not InputEventMouseButton button) return false;
        if (button.Pressed && button.ButtonMask.HasFlag(MouseButtonMask.Left | MouseButtonMask.Right))
        {
            Pointer.Suspend();
            clearHover();
        }
        if (button.ButtonIndex == MouseButton.Right)
        {
            string? id = backBounds.HasPoint(button.Position) ? "back" : null;
            if (Pointer.Read(button, id, backBounds, boundary) is not null) onBack();
            return true;
        }
        if (button.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown) clearHover();
        if (button.ButtonIndex != MouseButton.Left) Pointer.Cancel();
        return false;
    }
}
