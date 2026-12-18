using Godot;

namespace Sf2.Remake.GodotAdapter.UI;

internal sealed partial class ContextHint : PanelContainer
{
    internal Label Text { get; } = new() { Name = "Help", AutowrapMode = TextServer.AutowrapMode.WordSmart,
        MouseFilter = MouseFilterEnum.Ignore };
    internal bool UseMenuArea { get; init; }

    public override void _Ready()
    {
        Theme = StoryTheme.Create();
        MouseFilter = MouseFilterEnum.Ignore;
        AddChild(Text);
        if (Visible) Arrange(PresentationCanvas.UiRect(this).Size);
    }

    internal void Arrange(Vector2 size)
    {
        var ui = new Rect2(Vector2.Zero, size);
        var area = UseMenuArea ? PresentationCanvas.MenuArea(ui) : ui;
        float width = Mathf.Min(1440, area.Size.X - 2 * StoryTheme.GameplayInset);
        var frame = GetThemeStylebox("panel");
        float copyWidth = width - frame.GetMinimumSize().X;
        Text.Visible = !string.IsNullOrWhiteSpace(Text.Text);
        float height = Measure(Text, copyWidth) + frame.GetMinimumSize().Y;
        Size = new(width, Mathf.Max(64, height));
        Position = new(area.GetCenter().X - Size.X / 2, area.End.Y - StoryTheme.AboveActionBar - Size.Y);
        Visible = Text.Visible;
    }

    private static float Measure(Label label, float width)
    {
        if (!label.Visible) return 0;
        label.CustomMaximumSize = new(width, -1);
        label.Size = new(width, 0);
        return label.GetMinimumSize().Y;
    }
}
