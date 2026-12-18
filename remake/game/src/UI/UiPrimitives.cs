using Godot;

namespace Sf2.Remake.GodotAdapter.UI;

internal readonly record struct ModalWindowShell(
    ColorRect? Shade,
    CenterContainer Center,
    PanelContainer Panel,
    VBoxContainer Body)
{
    internal Vector2 FitCentered(Vector2 hostSize, float maxWidth, float maxHeight,
        float edgeMargin = 64f, bool fixedHeight = true, float bottomReserve = StoryTheme.AboveActionBar)
    {
        Center.OffsetBottom = -bottomReserve;
        float availableHeight = Math.Max(1f, hostSize.Y - bottomReserve - edgeMargin);
        float width = Math.Min(maxWidth, Math.Max(1f, hostSize.X - edgeMargin));
        float height = Math.Min(maxHeight, availableHeight);
        Panel.CustomMinimumSize = new(width, fixedHeight ? height : 0f);
        Panel.CustomMaximumSize = new(width, height);
        return new(width, height);
    }
}

// Composable Godot Container and surface primitives layered over StoryTheme.
// Business views keep input, focus and observation contracts while sharing tree chrome.
internal static class UiPrimitives
{
    internal static ColorRect Shade(Color color, string? name = null,
        Control.MouseFilterEnum mouseFilter = Control.MouseFilterEnum.Ignore)
    {
        var shade = new ColorRect { Color = color, MouseFilter = mouseFilter };
        if (name is not null) shade.Name = name;
        shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        return shade;
    }

    internal static MarginContainer Inset(Control child, int left, int top, int right, int bottom,
        Control.MouseFilterEnum mouseFilter = Control.MouseFilterEnum.Ignore)
    {
        var margin = new MarginContainer { MouseFilter = mouseFilter };
        margin.AddThemeConstantOverride("margin_left", left);
        margin.AddThemeConstantOverride("margin_top", top);
        margin.AddThemeConstantOverride("margin_right", right);
        margin.AddThemeConstantOverride("margin_bottom", bottom);
        margin.AddChild(child);
        return margin;
    }

    internal static MarginContainer Inset(Control child, int horizontal, int vertical,
        Control.MouseFilterEnum mouseFilter = Control.MouseFilterEnum.Ignore) =>
        Inset(child, horizontal, vertical, horizontal, vertical, mouseFilter);

    internal static MarginContainer Inset(Control child, int all,
        Control.MouseFilterEnum mouseFilter = Control.MouseFilterEnum.Ignore) =>
        Inset(child, all, all, all, all, mouseFilter);

    internal static ModalWindowShell CreateModalShell(Control host, string windowName,
        Color? shadeColor = null, string? shadeName = null,
        Control.MouseFilterEnum shadeFilter = Control.MouseFilterEnum.Ignore,
        Control.MouseFilterEnum panelFilter = Control.MouseFilterEnum.Stop,
        int marginX = 0, int marginY = 0, int separation = 12)
    {
        ColorRect? shade = null;
        if (shadeColor is { } color)
        {
            shade = Shade(color, shadeName, shadeFilter);
            host.AddChild(shade);
        }
        var center = new CenterContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        host.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        center.OffsetBottom = -StoryTheme.AboveActionBar;
        var panel = new PanelContainer { Name = windowName, MouseFilter = panelFilter };
        center.AddChild(panel);
        var body = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        body.AddThemeConstantOverride("separation", separation);
        if (marginX > 0 || marginY > 0) panel.AddChild(Inset(body, marginX, marginY));
        else panel.AddChild(body);
        return new(shade, center, panel, body);
    }

    internal static PanelContainer SubCard(string name, Control? content = null,
        float horizontal = 14f, float vertical = 12f,
        Control.MouseFilterEnum mouseFilter = Control.MouseFilterEnum.Ignore)
    {
        var card = new PanelContainer { Name = name, MouseFilter = mouseFilter };
        card.AddThemeStyleboxOverride("panel", StoryTheme.SubCardStyle(horizontal, vertical));
        if (content is not null) card.AddChild(content);
        return card;
    }

    internal static MarginContainer Divider(int top = 4, int bottom = 4, string? name = null)
    {
        var line = new ColorRect
        {
            Color = StoryTheme.DividerColor,
            CustomMinimumSize = new(0, 1),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        var wrap = Inset(line, left: 0, top: top, right: 0, bottom: bottom);
        if (name is not null) wrap.Name = name;
        return wrap;
    }

    internal static Label SectionHeader(string name, string text = "",
        HorizontalAlignment alignment = HorizontalAlignment.Left)
    {
        var label = WrappingLabel(name, hint: true, alignment: alignment, expandHorizontal: true);
        label.Text = text;
        label.AddThemeColorOverride("font_color", StoryTheme.SectionHeaderColor);
        return label;
    }

    internal static ScrollContainer ReadingScroll(string name, bool followFocus = false,
        Control.MouseFilterEnum mouseFilter = Control.MouseFilterEnum.Pass,
        ScrollContainer.ScrollMode verticalMode = ScrollContainer.ScrollMode.Auto)
    {
        var scroll = new ScrollContainer
        {
            Name = name,
            FollowFocus = followFocus,
            MouseFilter = mouseFilter,
            FocusMode = Control.FocusModeEnum.None,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = verticalMode,
        };
        scroll.GetVScrollBar().FocusMode = Control.FocusModeEnum.None;
        return scroll;
    }

    internal static Label WrappingLabel(string name, bool hint = false,
        HorizontalAlignment alignment = HorizontalAlignment.Left, bool expandHorizontal = false)
    {
        var label = new Label
        {
            Name = name,
            HorizontalAlignment = alignment,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        if (hint) label.ThemeTypeVariation = StoryTheme.HintRole;
        if (expandHorizontal) label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        return label;
    }

    internal static Button ChoiceButton(string name, string text = "", float minHeight = 64f,
        bool ignoreMouse = false, bool focusable = false)
    {
        var button = new Button
        {
            Name = name,
            Text = text,
            CustomMinimumSize = new(0, minHeight),
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            FocusMode = focusable ? Control.FocusModeEnum.All : Control.FocusModeEnum.None,
            MouseFilter = ignoreMouse ? Control.MouseFilterEnum.Ignore : Control.MouseFilterEnum.Stop,
        };
        StoryTheme.EntryChoice(button);
        return button;
    }

    internal static Button ActionButton(string name, string text = "", float minHeight = 64f,
        bool expandHorizontal = false, bool focusable = false)
    {
        var button = new Button
        {
            Name = name,
            Text = text,
            CustomMinimumSize = new(0, minHeight),
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            FocusMode = focusable ? Control.FocusModeEnum.All : Control.FocusModeEnum.None,
        };
        if (expandHorizontal) button.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        return button;
    }
}
