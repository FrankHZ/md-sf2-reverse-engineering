using Godot;
using Sf2.Remake.GodotAdapter.Battles;

namespace Sf2.Remake.GodotAdapter.UI;

// Display geometry and reading position only: no session, tokens, waits, input or clock.
internal sealed partial class StoryDialoguePanel : Control
{
    private readonly Panel _frame = new() { Name = "Frame", MouseFilter = MouseFilterEnum.Ignore };
    private readonly Panel _portraitBacking = new() { Name = "PortraitBacking", MouseFilter = MouseFilterEnum.Ignore };
    private readonly ScrollContainer _scroll = new() { Name = "ReadingArea",
        HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
        VerticalScrollMode = ScrollContainer.ScrollMode.ShowNever, MouseFilter = MouseFilterEnum.Ignore,
        FocusMode = FocusModeEnum.None };
    internal Label Body { get; } = new() { Name = "Dialogue", AutowrapMode = TextServer.AutowrapMode.WordSmart,
        SizeFlagsHorizontal = SizeFlags.ExpandFill, VisibleCharactersBehavior = TextServer.VisibleCharactersBehavior.CharsAfterShaping,
        MouseFilter = MouseFilterEnum.Ignore };
    private readonly Label _status = new() { Name = "DialogueStatus", Visible = false,
        AutowrapMode = TextServer.AutowrapMode.WordSmart,
        MouseFilter = MouseFilterEnum.Ignore };
    private readonly Label _speaker = new() { Name = "SpeakerName", Visible = false,
        AutowrapMode = TextServer.AutowrapMode.WordSmart, MouseFilter = MouseFilterEnum.Ignore };
    internal void SetSpeaker(string? name, bool defeated)
    {
        _speaker.Text = name ?? "";
        _speaker.Visible = !string.IsNullOrWhiteSpace(name);
        _speaker.Modulate = defeated ? new Color(1, 0.45f, 0.45f) : Colors.White;
    }
    internal StoryChoiceRow Choices { get; } = new() { Name = "Choice" };
    internal TextureRect Portrait { get; } = new() { Name = "Portrait", ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
        StretchMode = TextureRect.StretchModeEnum.Scale, TextureFilter = TextureFilterEnum.Nearest,
        MouseFilter = MouseFilterEnum.Ignore };
    internal Rect2? LayoutRegion { get; init; }
    internal bool TopAligned { get; init; }
    internal bool JourneyChoices { get; init; }
    private bool _placed, _top, _portrait, _right;
    private float _portraitY, _readThrough;
    private Rect2 _subject;
    internal bool MoreBelow => _placed && _readThrough + 1 < Body.Size.Y;

    public override void _Ready()
    {
        Theme = StoryTheme.Create(); MouseFilter = MouseFilterEnum.Ignore;
        AddChild(_frame); AddChild(_scroll); _scroll.AddChild(Body);
        _portraitBacking.AddThemeStyleboxOverride("panel", StoryTheme.SubCardStyle());
        _speaker.AddThemeColorOverride("font_color", StoryTheme.SectionHeaderColor);
        AddChild(_portraitBacking); AddChild(Portrait); AddChild(Choices); AddChild(_status); AddChild(_speaker);
        Choices.JourneyStyle = JourneyChoices;
        Hide();
        if (LayoutRegion is null)
            Body.AddThemeConstantOverride("line_spacing", Body.GetThemeConstant("line_spacing") + 4);
    }
    internal void Present(bool visible, bool portrait, bool right, Rect2 subject, bool lifetimeOpen = true)
    {
        Visible = visible; _portrait = portrait; _right = right;
        if (!lifetimeOpen) { _placed = false; ResetReading(); Portrait.Texture = null; SetSpeaker(null, false); SetStatus(""); }
        if (!visible) return;
        if (!_placed) _subject = subject;
        Arrange();
    }
    public override void _Process(double delta) { if (IsVisibleInTree()) Arrange(); }
    internal void Arrange()
    {
        if (!IsVisibleInTree()) return;
        var region = LayoutRegion ?? PresentationCanvas.MenuArea(PresentationCanvas.UiRect(this));
        Vector2 viewport = region.Size;
        bool compactRegion = LayoutRegion is not null;
        float padX = compactRegion ? 28f : 36f;
        float padY = compactRegion ? 24f : 32f;
        float inset = compactRegion ? 0 : StoryTheme.GameplayInset;
        float bottomInset = compactRegion ? 0 : StoryTheme.AboveActionBar;
        float width = Mathf.Min(1440, viewport.X - inset * 2);
        const float portraitWidth = 192f, portraitHeight = 256f, backingInset = 8f;
        float portraitColumn = portraitWidth + 24f;
        float bodyWidth = Mathf.Max(1f, width - padX * 2f - (_portrait ? portraitColumn : 0f));
        Body.CustomMinimumSize = new(bodyWidth, 0); Body.CustomMaximumSize = new(bodyWidth, -1);
        Body.Size = new(bodyWidth, 0);
        float bodyHeight = Body.GetMinimumSize().Y;
        _status.CustomMaximumSize = new(bodyWidth, -1); _status.Size = new(bodyWidth, 0);
        float statusHeight = _status.Visible ? _status.GetMinimumSize().Y : 0f;
        float choiceHeight = Choices.Visible ? Mathf.Max(JourneyChoices ? 64 : 48, Choices.GetCombinedMinimumSize().Y) : 0f;
        _speaker.CustomMaximumSize = new(bodyWidth, -1); _speaker.Size = new(bodyWidth, 0);
        float nameHeight = _speaker.Visible ? _speaker.GetMinimumSize().Y + 12f : 0f;
        float footer = 0f;
        if (statusHeight > 0f) footer += statusHeight + 12f;
        if (Choices.Visible) footer += choiceHeight + 16f;
        float minHeight = compactRegion ? 200f : JourneyChoices ? 180f : 224f;
        if (_portrait) minHeight = portraitHeight + padY * 2f;
        float maxHeight = Mathf.Max(minHeight, viewport.Y - inset - bottomInset);
        float naturalHeight = bodyHeight + padY * 2f + footer + nameHeight;
        float height = Mathf.Clamp(naturalHeight, minHeight, maxHeight);
        Size = new(width, height);
        if (!_placed)
        {
            var bottom = new Rect2(region.Position + new Vector2((viewport.X - width) / 2, viewport.Y - bottomInset - height), Size);
            var top = new Rect2(region.Position + new Vector2((viewport.X - width) / 2, inset), Size);
            _top = _subject.HasArea() && bottom.Intersects(_subject.Grow(16)) && !top.Intersects(_subject.Grow(16));
            _placed = true;
        }
        Position = region.Position + new Vector2((viewport.X - width) / 2, TopAligned || _top ? inset : viewport.Y - bottomInset - height);
        _frame.Size = Size;
        float bodyX = _portrait && !_right ? padX + portraitColumn : padX;
        _speaker.Position = new(bodyX, padY);
        _speaker.Size = new(bodyWidth, nameHeight);
        _scroll.Position = new(bodyX, padY + nameHeight);
        _scroll.Size = new(bodyWidth, Mathf.Max(1f, height - padY * 2f - footer - nameHeight));
        float bottomY = height - padY;
        if (_status.Visible)
        {
            _status.Position = new(bodyX, bottomY - statusHeight);
            _status.Size = new(bodyWidth, statusHeight);
            bottomY = _status.Position.Y - 10f;
        }
        else
        {
            _status.Position = new(bodyX, bottomY);
            _status.Size = new(bodyWidth, 0f);
        }
        Choices.Position = new(bodyX, bottomY - choiceHeight);
        Choices.Size = new(JourneyChoices ? Mathf.Min(bodyWidth, 560f) : bodyWidth, choiceHeight);
        _readThrough = Mathf.Max(_readThrough, _scroll.ScrollVertical + _scroll.Size.Y);
        Portrait.Visible = _portrait && Portrait.Texture is not null;
        _portraitBacking.Visible = Portrait.Visible;
        // Keep the inset stationary during a nod. The full 20px rise still clears the outer frame.
        var slot = new Vector2(_right ? width - padX - portraitWidth : padX, padY);
        _portraitBacking.Position = slot - Vector2.One * backingInset;
        _portraitBacking.Size = new(portraitWidth + backingInset * 2, portraitHeight + backingInset * 2);
        Portrait.Position = slot + new Vector2(0, Mathf.Clamp(_portraitY, -10, 0) * 2);
        Portrait.Size = new(portraitWidth, portraitHeight);
    }
    internal Rect2 MountPortrait(Texture2D texture, float sourceY)
    {
        Portrait.Texture = texture; _portraitY = sourceY; if (IsVisibleInTree()) Arrange();
        return Portrait.GetGlobalRect();
    }
    internal void SetStatus(string status)
    {
        bool changed = _status.Text != status || _status.Visible != (status.Length > 0);
        _status.Text = status; _status.Visible = status.Length > 0;
        if (changed && IsVisibleInTree()) Arrange();
    }
    internal void ResetReading() { _scroll.ScrollVertical = 0; _readThrough = 0; }
    internal bool ReadMore()
    {
        if (!MoreBelow) return false;
        _scroll.ScrollVertical += (int)Mathf.Max(1, _scroll.Size.Y - Body.GetLineHeight() - Mathf.Max(0, Body.GetThemeConstant("line_spacing")));
        return true;
    }
    internal object Observe() => new
    {
        visible = IsVisibleInTree(), placement = _top ? "top" : "bottom",
        panel = BattleMapViewport.Rectangle(GetGlobalRect()), body = BattleMapViewport.Rectangle(_scroll.GetGlobalRect()),
        content = BattleMapViewport.Rectangle(Body.GetGlobalRect()), lines = Body.GetLineCount(), lineHeight = Body.GetLineHeight(),
        fontSize = Body.GetThemeFontSize("font_size"), scroll = _scroll.ScrollVertical, readThrough = _readThrough, moreBelow = MoreBelow,
        portrait = BattleMapViewport.Rectangle(Portrait.GetGlobalRect()), portraitVisible = Portrait.IsVisibleInTree(),
        portraitAboveFrame = Portrait.GetIndex() > _frame.GetIndex(), portraitTexture = Portrait.Texture?.GetInstanceId().ToString(),
        choice = BattleMapViewport.Rectangle(Choices.GetGlobalRect()), choicesVisible = Choices.IsVisibleInTree(),
        status = _status.IsVisibleInTree() ? _status.Text : "",
        statusRect = _status.IsVisibleInTree() ? BattleMapViewport.Rectangle(_status.GetGlobalRect()) : (object?)null,
        speakerName = _speaker.Visible ? _speaker.Text : null,
        speakerDefeated = _speaker.Visible && _speaker.Modulate != Colors.White,
        speakerRect = BattleMapViewport.Rectangle(_speaker.GetGlobalRect()),
    };
}
