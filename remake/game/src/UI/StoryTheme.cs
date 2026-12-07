using System.Text;
using Godot;

namespace Sf2.Remake.GodotAdapter.UI;

internal static class StoryTheme
{
    private static FontFile? _font;
    private static ImageTexture? _frameTexture;
    private static bool _hdFrame;
    internal static string ActiveGraphicsMode => _hdFrame ? "hd" : "original";

    internal static void ApplyGraphicsMode(string? graphicsMode)
    {
        bool hd = string.Equals(graphicsMode, "hd", StringComparison.OrdinalIgnoreCase);
        if (_frameTexture is null)
        {
            _hdFrame = hd;
            return;
        }
        if (_hdFrame == hd) return;
        _hdFrame = hd;
        using var image = StoryFrameArt.CreateImage(_hdFrame);
        _frameTexture.SetImage(image);
    }
    internal static void PrepareFont(string required)
    {
        var font = _font ?? GD.Load<FontFile>("res://fonts/localization/NotoSansCJKsc-Regular.otf");
        if (font is null) throw new ArgumentException();
        font.AllowSystemFallback = false;
        if (required.EnumerateRunes().Any(rune => !char.IsControl((char)rune.Value) && !font.HasChar(rune.Value)))
            throw new ArgumentException();
        _font = font;
    }
    internal const int GameplayInset = 32, MenuMinWidth = 180, MenuHeight = 72, MenuClearance = 24;
    internal const int BelowMenu = GameplayInset + MenuHeight + MenuClearance;
    internal const int BodySize = 36, HintSize = 29;
    internal const string HintRole = "ReadingHint";
    internal const string ActionNormal = "102c50", ActionPressed = "354c64",
        ActionDisabled = "142235";
    internal static readonly Color Selected = new("ffe19a");
    internal static readonly Color Unavailable = new("8e9bab");
    internal static readonly Color ShadeModal = new("051225b8");
    internal static readonly Color ShadeOpaque = new("051225");
    internal static readonly Color ShadeGameplay = new(0, 0, 0, 0.35f);
    internal static readonly Color ShadeSheet = new(0, 0, 0, 0.7f);
    internal static readonly Color DividerColor = new("2d4766");
    internal static readonly Color SectionHeaderColor = new("b9cce2");
    internal static Theme CreateEntry(bool journey = false, bool groupedRows = false, int verticalPadding = 10, bool? hoverHighlight = null)
    {
        var theme = Create();
        theme.SetFontSize("font_size", "TooltipLabel", HintSize);
        theme.SetColor("font_color", "TooltipLabel", theme.GetColor("font_color", "Label"));
        theme.SetTypeVariation("EntrySelectedButton", "Button");
        const string focusGold = "d9b76f";
        string edge = groupedRows ? "273e56" : "756345";
        bool highlight = hoverHighlight ?? !journey;
        StyleBoxFlat Surface(string fill, string border, int width = 1)
        {
            var box = Box(fill, border, journey ? 40 : 14, verticalPadding, borderWidth: width);
            box.ContentMarginRight = journey ? 20 : 14;
            return box;
        }
        var normal = Surface(ActionNormal, edge);
        theme.SetStylebox("normal", "Button", normal);
        theme.SetStylebox("hover", "Button", highlight ? Surface("19395a", edge) : normal);
        var pressed = Surface("0a2039", edge);
        theme.SetStylebox("pressed", "Button", pressed);
        theme.SetStylebox("hover_pressed", "Button", pressed);
        theme.SetStylebox("disabled", "Button", Surface("152333", "46505a"));
        theme.SetStylebox("focus", "Button", Box("00000000", focusGold, borderWidth: 2));
        theme.SetColor("font_color", "Button", new("f4f5fc"));
        theme.SetColor("font_hover_color", "Button", highlight ? Colors.White : new("f4f5fc"));
        theme.SetColor("font_pressed_color", "Button", Selected);
        theme.SetColor("font_hover_pressed_color", "Button", Selected);
        theme.SetColor("font_disabled_color", "Button", Unavailable);
        var selectedNormal = Surface(ActionNormal, focusGold, 2);
        theme.SetStylebox("normal", "EntrySelectedButton", selectedNormal);
        theme.SetStylebox("hover", "EntrySelectedButton", highlight ? Surface("19395a", focusGold, 2) : selectedNormal);
        var selectedPress = Surface("0a2039", focusGold, 2);
        theme.SetStylebox("pressed", "EntrySelectedButton", selectedPress);
        theme.SetStylebox("hover_pressed", "EntrySelectedButton", selectedPress);
        theme.SetColor("font_color", "EntrySelectedButton", Selected);
        theme.SetColor("font_hover_color", "EntrySelectedButton", Selected);
        theme.SetStylebox("normal", "LineEdit", Box("081b35", "607d9f"));
        theme.SetStylebox("focus", "LineEdit", Focus());
        theme.SetColor("font_color", "LineEdit", Colors.White);
        theme.SetColor("font_placeholder_color", "LineEdit", new("a7b9cf"));
        return theme;
    }
    internal static void Select(Button button, bool selected)
    {
        button.ThemeTypeVariation = selected ? "EntrySelectedButton" : "";
        if (button.GetNodeOrNull<Label>("FocusMarker") is { } marker) marker.Visible = selected;
    }
    internal static void EntryChoice(Button button)
    {
        button.Alignment = HorizontalAlignment.Left;
        // CreateEntry(journey: true) reserves the same marker column in every state.
        var marker = new Label { Name = "FocusMarker", Text = "›", MouseFilter = Control.MouseFilterEnum.Ignore,
            VerticalAlignment = VerticalAlignment.Center, Visible = false };
        button.AddChild(marker);
        marker.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.LeftWide);
        marker.OffsetLeft = 12; marker.OffsetRight = 36;
        marker.AddThemeColorOverride("font_color", Selected);
    }
    private static StyleBoxFlat Box(string background, string border, float horizontal = 12, float vertical = 10,
        int borderWidth = 2) => new()
    {
        BgColor = new(background), BorderColor = new(border),
        BorderWidthLeft = borderWidth, BorderWidthTop = borderWidth, BorderWidthRight = borderWidth, BorderWidthBottom = borderWidth,
        ContentMarginLeft = horizontal, ContentMarginRight = horizontal, ContentMarginTop = vertical, ContentMarginBottom = vertical,
    };
    private static StyleBoxFlat Focus() => new()
    {
        BgColor = Colors.Transparent, BorderColor = Selected,
        BorderWidthLeft = 3, BorderWidthTop = 3, BorderWidthRight = 3, BorderWidthBottom = 3,
    };
    internal static Theme Create()
    {
        var theme = new Theme { DefaultFont = _font, DefaultFontSize = BodySize };
        theme.SetTypeVariation(HintRole, "Label");
        theme.SetFontSize("font_size", HintRole, HintSize);
        theme.SetColor("font_color", "Label", new Color("f4f5fc"));
        var frame = PanelFrame();
        foreach (string type in new[] { "PanelContainer", "Panel", "PopupMenu", "PopupPanel", "TooltipPanel" })
            theme.SetStylebox("panel", type, frame);
        return theme;
    }

    internal static StyleBoxTexture PanelFrame(float horizontal = 14, float vertical = 12) => new()
    {
        Texture = FrameTexture(),
        TextureMarginLeft = StoryFrameArt.Margin, TextureMarginRight = StoryFrameArt.Margin,
        TextureMarginTop = StoryFrameArt.Margin, TextureMarginBottom = StoryFrameArt.Margin,
        AxisStretchHorizontal = StyleBoxTexture.AxisStretchMode.Stretch,
        AxisStretchVertical = StyleBoxTexture.AxisStretchMode.Stretch,
        ContentMarginLeft = horizontal, ContentMarginRight = horizontal,
        ContentMarginTop = vertical, ContentMarginBottom = vertical,
    };

    // Single skinning entry points for secondary card and slot tiers (#2789 / #2790).
    internal static StyleBoxFlat SubCardStyle(float horizontal = 14, float vertical = 12) =>
        Box("071a38d8", "3d5f8a", horizontal, vertical, borderWidth: 1);

    internal static StyleBoxFlat SlotSurfaceStyle(bool selected = false, float horizontal = 12, float vertical = 8) =>
        Box(selected ? "16365ef0" : "0b2244e6", selected ? "d9b76f" : "2f4f75",
            horizontal, vertical, borderWidth: selected ? 2 : 1);

    private static ImageTexture FrameTexture()
    {
        if (_frameTexture is not null) return _frameTexture;
        using var image = StoryFrameArt.CreateImage(_hdFrame);
        return _frameTexture = ImageTexture.CreateFromImage(image);
    }
}
