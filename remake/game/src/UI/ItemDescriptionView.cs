using Godot;
using Sf2.Remake.GodotAdapter.Battles;

namespace Sf2.Remake.GodotAdapter.UI;

// The viewport size is independent of the selected body.
internal sealed partial class ItemDescriptionView : VBoxContainer
{
    private readonly ScrollContainer _scroll = new()
    {
        Name = "ReadingArea", MouseFilter = MouseFilterEnum.Ignore, FocusMode = FocusModeEnum.None,
        HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, SizeFlagsVertical = SizeFlags.ExpandFill,
    };
    private readonly VBoxContainer _body = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
    internal readonly Label Body = new()
    {
        Name = "Body", AutowrapMode = TextServer.AutowrapMode.WordSmart,
        SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore,
    };
    private object? _subject;

    internal int ReadingHeight { get; init; } = 196;
    internal bool CanScroll => IsVisibleInTree() && Maximum > 0;
    private double Maximum => _scroll.GetVScrollBar().MaxValue - _scroll.GetVScrollBar().Page;

    public override void _Ready()
    {
        if (Name.ToString().StartsWith('@')) Name = "ItemDescription";
        MouseFilter = MouseFilterEnum.Ignore;
        CustomMinimumSize = new(0, ReadingHeight);
        AddThemeConstantOverride("separation", 0);
        _body.AddThemeConstantOverride("separation", 8);
        AddChild(_scroll); _scroll.AddChild(_body); _body.AddChild(Body);
        var bar = _scroll.GetVScrollBar();
        bar.FocusMode = FocusModeEnum.None;
        bar.MouseFilter = MouseFilterEnum.Ignore;
    }

    internal void AddContext(Label heading)
    {
        _body.AddChild(heading); _body.MoveChild(heading, 0);
    }

    internal void Present(string? text, object? subject = null)
    {
        Visible = text is not null;
        if (!Equals(_subject, subject) || Body.Text != (text ?? ""))
        {
            _subject = subject;
            Body.Text = text ?? "";
            _scroll.ScrollVertical = 0;
        }
        Body.Visible = !string.IsNullOrWhiteSpace(text);
    }

    internal void Read(int step)
    {
        if (IsVisibleInTree() && Maximum > 0) _scroll.ScrollVertical += step;
    }

    internal void EnableGuiScroll() => _scroll.MouseFilter = MouseFilterEnum.Stop;

    internal bool Wheel(Vector2 point, int step)
    {
        if (!IsVisibleInTree() || !_scroll.GetGlobalRect().HasPoint(point)) return false;
        Read(step);
        return true;
    }

    internal object Observe() => new
    {
        visible = IsVisibleInTree(), text = Body.Text, fontSize = Body.GetThemeFontSize("font_size"),
        rect = BattleMapViewport.Rectangle(_scroll.GetGlobalRect()), minimumHeight = Body.GetMinimumSize().Y,
        scroll = _scroll.ScrollVertical, maximum = Maximum,
    };
}
