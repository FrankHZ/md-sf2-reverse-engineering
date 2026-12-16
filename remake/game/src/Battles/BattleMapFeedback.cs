using Godot;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Battles;

// One noninteractive projection of the active reaction. BattleSceneView owns its token and clock.
internal sealed partial class BattleMapFeedback : Control
{
    internal const double Duration = 0.7;
    private const float Lift = 18, Margin = 10;
    private readonly Label _number = new()
    {
        Name = "Amount", MouseFilter = MouseFilterEnum.Ignore, AutoTranslateMode = AutoTranslateModeEnum.Disabled,
    };
    private Color _ink;
    private float _mark;
    private bool _clearMenu;
    private bool _aboveOccupied, _belowOccupied;
    internal MapPosition? Cell { get; private set; }
    internal Rect2 Bounds { get; private set; }

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        Hide();
        AddChild(_number);
        _number.AddThemeFontSizeOverride("font_size", StoryTheme.BodySize);
        _number.AddThemeColorOverride("font_outline_color", StoryTheme.ShadeOpaque);
        _number.AddThemeConstantOverride("outline_size", 10);
        _number.AddThemeColorOverride("font_shadow_color", StoryTheme.ShadeOpaque);
        _number.AddThemeConstantOverride("shadow_offset_y", 3);
        _number.AddThemeConstantOverride("shadow_outline_size", 8);
    }

    internal void Begin(MapPosition cell, int amount, bool recovery, bool aboveOccupied, bool belowOccupied)
    {
        Cell = cell;
        _aboveOccupied = aboveOccupied;
        _belowOccupied = belowOccupied;
        _ink = new(recovery ? "83ffea" : "ffba72");
        _number.AddThemeColorOverride("font_color", _ink);
        _number.Text = (recovery ? "+" : "−") + amount;
        _number.ResetSize();
    }

    internal void Clear()
    {
        Cell = null;
        Hide();
    }

    internal void Project(Rect2 cell, Rect2 ui, double elapsed, bool steady)
    {
        Visible = ui.Grow(1).Encloses(cell);
        if (!Visible) return;
        Position = cell.Position;
        Size = cell.Size;
        float t = (float)(elapsed / Duration);
        float lift = steady ? 0 : Lift * Mathf.SmoothStep(0.24f, 1, t);
        float alpha = steady ? 1 : 1 - Mathf.SmoothStep(0.72f, 1, t);
        _number.Modulate = new Color(1, 1, 1, alpha);

        // Reserve the whole travel path, so neither the label nor a card swaps sides mid-lift.
        var size = _number.Size;
        float x = Mathf.Clamp(cell.GetCenter().X - size.X / 2, Margin, ui.End.X - size.X - Margin);
        float y = cell.Position.Y - size.Y + 12;
        var menu = PresentationCanvas.MenuReservation(ui);
        Rect2 Travel() => new Rect2(x, y - Lift, size.X, size.Y + Lift).Grow(Margin);
        _clearMenu = cell.Intersects(menu);
        if (_clearMenu || _aboveOccupied || Travel().Position.Y < 0 || Travel().Intersects(menu))
        {
            y = cell.End.Y + Lift - 12;
            if (!_clearMenu && (_belowOccupied || Travel().End.Y > ui.End.Y))
            {
                // A packed column can put the number on the next recipient. Hug the side instead.
                x = cell.End.X;
                y = Mathf.Clamp(cell.GetCenter().Y - (size.Y - Lift) / 2, Margin + Lift, ui.End.Y - size.Y - Margin);
                if (Travel().End.X > ui.End.X || Travel().Intersects(menu)) x = cell.Position.X - size.X;
            }
            if (Travel().Intersects(menu)) y = menu.End.Y + Margin + Lift;
        }
        _number.Position = (new Vector2(x, y - lift) - Position).Round();
        Bounds = cell.Grow(Margin).Merge(Travel());
        _mark = steady ? 1 : 1 - Mathf.SmoothStep(0.18f, 0.52f, t);
        QueueRedraw();
    }

    // Paired notches point to the cell even when the number has to move inward at a corner.
    public override void _Draw()
    {
        if (_clearMenu)
        {
            // The host button can cover the upper corner of the board. Keep a pointer
            // from the displaced amount back to that cell for the full reading interval.
            var start = _number.Position + new Vector2(_number.Size.X / 2, 3);
            var end = Size / 2;
            DrawLine(start, end, new Color(StoryTheme.ShadeOpaque, _number.Modulate.A), 6, true);
            DrawLine(start, end, new Color(_ink, _number.Modulate.A), 2, true);
        }
        if (_mark <= 0) return;
        for (int side = -1; side <= 1; side += 2)
        {
            float length = Mathf.Min(10, Size.X / 5);
            Vector2 tail = Size / 2 + Vector2.Right * side * (Size.X * 0.5f - 4);
            Vector2 tip = tail - Vector2.Right * side * length;
            Vector2[] stroke = [tail + Vector2.Up * (length + 3), tip, tail + Vector2.Down * (length + 3)];
            DrawPolyline(stroke, new Color(StoryTheme.ShadeOpaque, _mark), 10, true);
            DrawPolyline(stroke, new Color(_ink, _mark), 4, true);
        }
    }

    internal object? Observe() => Cell is null ? null : new
    {
        cell = Cell, visible = IsVisibleInTree(), text = _number.Text,
        target = BattleMapViewport.Rectangle(GetRect()), label = BattleMapViewport.Rectangle(_number.GetGlobalRect()),
        alpha = _number.Modulate.A, mark = _mark,
    };
}
