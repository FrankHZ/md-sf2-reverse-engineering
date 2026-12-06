using Godot;

namespace Sf2.Remake.GodotAdapter.Input;

// A menu-local gesture, never a mapped Confirm. Owners supply the live control and boundary.
internal sealed class MenuPointer
{
    internal const float HoverThreshold = 4f;
    private (string Id, Rect2 Rect, object Boundary, MouseButton Button)? _press;
    private readonly HashSet<MouseButton> _held = [];
    private bool _blocked;
    private Vector2? _position;
    private Vector2? _hoverAnchor;
    private bool _hoverActive;

    internal string? PressedId => _press?.Id;
    internal void Cancel() => _press = null;
    internal void ResetHover() { _hoverActive = false; _hoverAnchor = null; }
    internal void ReleaseIfNeutral()
    {
        if (Godot.Input.IsMouseButtonPressed(MouseButton.Left) || Godot.Input.IsMouseButtonPressed(MouseButton.Right)) return;
        Cancel(); _held.Clear(); _blocked = false;
    }
    internal void Suspend()
    {
        Cancel();
        ResetHover();
        _blocked = _held.Count > 0 || Godot.Input.IsMouseButtonPressed(MouseButton.Left) || Godot.Input.IsMouseButtonPressed(MouseButton.Right);
    }
    internal bool Moved(InputEventMouseMotion motion)
    {
        // Leaving the original control permanently cancels this gesture, even on re-entry.
        if (_press is { } press && !press.Rect.HasPoint(motion.Position)) Cancel();
        bool changed = _position != motion.Position;
        _position = motion.Position;
        if (!changed) return false;
        if (motion.Relative == Vector2.Zero)
        {
            _hoverActive = false;
            _hoverAnchor = motion.Position;
            return false;
        }
        if (!_hoverActive)
        {
            if (motion.Relative.Length() >= HoverThreshold)
            {
                _hoverActive = true;
                _hoverAnchor = motion.Position;
                return true;
            }
            if (_hoverAnchor is not { } anchor)
            {
                _hoverAnchor = motion.Position - motion.Relative;
                return false;
            }
            if ((motion.Position - anchor).Length() < HoverThreshold) return false;
            _hoverActive = true;
        }
        return true;
    }

    internal string? Read(InputEventMouseButton button, string? id, Rect2 rect, object boundary)
    {
        if (button.ButtonIndex is not (MouseButton.Left or MouseButton.Right)) { Cancel(); return null; }
        if (button.Pressed)
        {
            bool fresh = _held.Add(button.ButtonIndex);
            if (fresh && _held.Count == 1 && !_blocked && !button.DoubleClick && id is not null)
                _press = (id, rect, boundary, button.ButtonIndex);
            else Cancel();
            return null;
        }
        var captured = _press;
        Cancel(); _held.Remove(button.ButtonIndex);
        if (!Godot.Input.IsMouseButtonPressed(MouseButton.Left) && !Godot.Input.IsMouseButtonPressed(MouseButton.Right))
        { _held.Clear(); _blocked = false; }
        return captured is { } value && value.Id == id && value.Rect == rect &&
            Equals(value.Boundary, boundary) && value.Button == button.ButtonIndex ? id : null;
    }
}
