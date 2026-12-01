using Godot;

namespace Sf2.Remake.GodotAdapter.UI;

internal sealed partial class ContextHint : PanelContainer
{
    internal Label Text { get; } = new() { Name = "Help", AutowrapMode = TextServer.AutowrapMode.WordSmart,
        MouseFilter = MouseFilterEnum.Ignore };
    internal Label? OperationHint { get; init; }
    internal Control? Action { get; init; }
    internal bool UseMenuArea { get; init; }

    public override void _Ready()
    {
        Theme = StoryTheme.Create();
        MouseFilter = MouseFilterEnum.Ignore;
        if (Action is null && OperationHint is null) AddChild(Text);
        else
        {
            var copy = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
            copy.AddThemeConstantOverride("separation", 0);
            copy.AddChild(Text);
            if (OperationHint is not null) copy.AddChild(OperationHint);
            if (Action is null) AddChild(copy);
            else
            {
                var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
                row.AddThemeConstantOverride("separation", 24);
                AddChild(row); row.AddChild(copy); row.AddChild(Action);
                Action.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            }
        }
        if (Visible) Arrange(GetViewportRect().Size);
    }

    internal void Arrange(Vector2 size)
    {
        var viewport = new Rect2(GetViewportRect().Position, size);
        var area = UseMenuArea && Action?.Visible == true ? PresentationCanvas.MenuArea(viewport) : viewport;
        float width = Mathf.Min(1440, area.Size.X - 2 * StoryTheme.GameplayInset);
        var frame = GetThemeStylebox("panel");
        float copyWidth = width - frame.GetMinimumSize().X;
        if (Action?.Visible == true) copyWidth -= Action.GetCombinedMinimumSize().X + 24;
        Text.Visible = !string.IsNullOrWhiteSpace(Text.Text);
        float copyHeight = Measure(Text, copyWidth);
        if (OperationHint is not null)
        {
            OperationHint.Visible = !string.IsNullOrWhiteSpace(OperationHint.Text);
            copyHeight += Measure(OperationHint, copyWidth);
        }
        float height = Mathf.Max(copyHeight,
            Action?.Visible == true ? Action.GetCombinedMinimumSize().Y : 0) + frame.GetMinimumSize().Y;
        Size = new(width, Mathf.Max(64, height));
        Position = new(area.GetCenter().X - Size.X / 2, area.End.Y - StoryTheme.GameplayInset - Size.Y);
        Visible = Text.Visible || OperationHint?.Visible == true || Action?.Visible == true;
    }

    private static float Measure(Label label, float width)
    {
        if (!label.Visible) return 0;
        label.CustomMaximumSize = new(width, -1);
        label.Size = new(width, 0);
        return label.GetMinimumSize().Y;
    }
}
