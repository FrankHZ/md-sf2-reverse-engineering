using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.GodotAdapter.Battles;
using Sf2.Remake.GodotAdapter.Exploration;

namespace Sf2.Remake.GodotAdapter.UI;

internal sealed record MemberPortrait(int Id, ExplorationPortraitVisual Visual, bool Hd)
{
    internal static MemberPortrait? ForSprite(ExplorationVisuals? visuals, int? sprite, bool hd) =>
        sprite is { } id && visuals?.Sprites.GetValueOrDefault(id)?.Portrait is { } portrait &&
        visuals.Portraits.TryGetValue(portrait, out var visual)
            ? new(portrait, visual, hd && visual.HdRaster is not null)
            : null;
}

internal sealed record MemberWalkSprite(int SpriteId, ExplorationRaster Sheet, bool Hd)
{
    internal static MemberWalkSprite? ForSprite(ExplorationVisuals? visuals, int? sprite, bool hd)
    {
        if (sprite is not { } id || visuals?.Sprites.GetValueOrDefault(id) is not { } visual)
            return null;
        bool useHd = hd && visual.HdDirections is { Count: > 2 };
        var directions = useHd ? visual.HdDirections! : visual.Directions;
        return directions.Count > 2 ? new(id, directions[2], useHd) : null;
    }
}

internal sealed record MemberRosterEntry(ActorRef Actor, string Name, string Condition, bool Available,
    MemberPortrait? Portrait, MemberWalkSprite? WalkSprite = null);

// Local presentation state only. Callers decide membership and what opening a row can do.
internal sealed partial class MemberRosterView : ScrollContainer
{
    private sealed record Row(MarginContainer Control, MemberPageButton Button, Panel SelectedSurface, Panel HoverSurface, Panel PortraitHover, Label Marker, Label Text, TextureRect Image)
    {
        private MemberPortrait? _portrait;

        internal void PresentPortrait(MemberPortrait? portrait, Action? clearBorrower)
        {
            if (_portrait == portrait) return;
            clearBorrower?.Invoke();
            var previous = Image.Texture;
            Image.Texture = portrait is null ? null : ExplorationRasterImages.Portrait(portrait.Visual, hd: portrait.Hd);
            Image.Visible = Image.Texture is not null;
            previous?.Dispose();
            _portrait = portrait;
        }
    }

    private readonly VBoxContainer _column = new() { Name = "Members", SizeFlagsHorizontal = SizeFlags.ExpandFill };
    private readonly List<Row> _rows = [];
    private readonly StyleBoxFlat _rowSelectedStyle = CreateHoverStyle(StoryTheme.ActionSelected, "e8be4e", 2);
    private readonly StyleBoxFlat _rowHoverStyle = CreateHoverStyle(StoryTheme.ActionHover, "5c8cd6", 1);
    private readonly StyleBoxFlat _portraitHoverStyle = CreateHoverStyle("ffffff20", "a8d1ff", 2);
    private MemberRosterEntry[] _entries = [];
    private bool _revealPending;
    private int _hovered = -1;
    internal required Func<ScrollContainer, Action, MemberPageButton> ButtonFor { get; init; }
    internal required Action<int> FocusMember { get; init; }
    internal Action? BeforePortraitChange { get; set; }
    internal int Index { get; private set; }
    internal ActorRef? Actor => _entries.Length == 0 ? null : _entries[Index].Actor;
    internal Texture2D? Portrait => Actor is null ? null : _rows[Index].Image.Texture;

    public override void _Ready()
    {
        HorizontalScrollMode = ScrollMode.Disabled;
        VerticalScrollMode = ScrollMode.Auto;
        FocusMode = FocusModeEnum.None;
        MouseFilter = MouseFilterEnum.Stop;
        GetVScrollBar().FocusMode = FocusModeEnum.None;
        GetVScrollBar().ValueChanged += _ => ClearHover();
        _column.AddThemeConstantOverride("separation", 6);
        AddChild(_column);
    }

    public override void _ExitTree()
    {
        ClearHover();
        foreach (var row in _rows) row.PresentPortrait(null, BeforePortraitChange);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _rowSelectedStyle.Dispose();
            _rowHoverStyle.Dispose();
            _portraitHoverStyle.Dispose();
        }
        base.Dispose(disposing);
    }

    internal void Reset()
    {
        _entries = [];
        Index = 0;
        _revealPending = false;
        ClearHover();
        ScrollVertical = 0;
    }

    internal void Present(MemberRosterEntry[] entries)
    {
        var previous = Actor;
        int previousIndex = Index;
        int index = previous is { } actor ? Find(entries, actor) : 0;
        bool removed = index < 0;
        if (removed) index = NearestSurvivor(entries);
        bool countChanged = entries.Length != _entries.Length;
        _entries = entries;
        Index = index;
        while (_rows.Count < entries.Length) AddRow();
        if (countChanged)
        {
            for (int i = 0; i < entries.Length; i++)
            {
                var control = _rows[i].Control;
                control.FocusNeighborTop = control.GetPathTo(_rows[(i + entries.Length - 1) % entries.Length].Control);
                control.FocusNeighborBottom = control.GetPathTo(_rows[(i + 1) % entries.Length].Control);
            }
        }
        for (int i = 0; i < _rows.Count; i++)
        {
            var row = _rows[i];
            bool visible = i < entries.Length;
            row.Control.Visible = visible;
            row.Button.Subject = visible ? entries[i].Actor : null;
            row.PresentPortrait(visible ? entries[i].Portrait : null, BeforePortraitChange);
            if (!visible) continue;
            var entry = entries[i];
            row.Text.Text = entry.Condition.Length == 0 ? entry.Name : entry.Name + " · " + entry.Condition;
        }
        ShowFocus();
        if (_hovered >= entries.Length) _hovered = -1;
        PaintHover();
        if (removed || index != previousIndex) Reveal();
    }

    // Preserve the old order when finding a neighboring survivor. Prefer the following row on a tie.
    private int NearestSurvivor(MemberRosterEntry[] entries)
    {
        for (int distance = 1; distance < _entries.Length; distance++)
        {
            int next = Index + distance, prior = Index - distance;
            if (next < _entries.Length && Find(entries, _entries[next].Actor) is >= 0 and var after) return after;
            if (prior >= 0 && Find(entries, _entries[prior].Actor) is >= 0 and var before) return before;
        }
        return Math.Min(Index, Math.Max(0, entries.Length - 1));
    }

    private static int Find(MemberRosterEntry[] entries, ActorRef actor) => Array.FindIndex(entries, entry => entry.Actor == actor);

    internal void Select(int index)
    {
        if (_entries.Length == 0) return;
        Index = index;
        ShowFocus();
        Reveal();
    }

    internal Control? SelectedRow => Actor is null ? null : _rows[Index].Control;

    internal void MoveFocus(int step)
    {
        SelectedRow?.FindValidFocusNeighbor(step < 0 ? Side.Top : Side.Bottom)?.GrabFocus();
    }

    private void Reveal()
    {
        if (_revealPending) return;
        _revealPending = true;
        // Container layout for wrapped text and membership changes settles before revealing the row.
        Callable.From(() =>
        {
            if (!_revealPending) return;
            _revealPending = false;
            if (IsVisibleInTree() && Actor is not null) EnsureControlVisible(_rows[Index].Control);
        }).CallDeferred();
    }

    private void ShowFocus()
    {
        for (int i = 0; i < _entries.Length; i++)
        {
            bool active = i == Index;
            bool focused = _rows[i].Control.HasFocus();
            _rows[i].SelectedSurface.Visible = active;
            _rows[i].Marker.Text = active || focused ? "›" : "";
            _rows[i].Text.Modulate = !_entries[i].Available ? StoryTheme.Unavailable :
                active || focused ? StoryTheme.Selected : Colors.White;
        }
    }

    internal void UpdateHover(Vector2 position)
    {
        int next = -1;
        if (IsVisibleInTree())
        {
            var clip = GetGlobalRect();
            if (clip.HasPoint(position))
            {
                for (int i = 0; i < _entries.Length; i++)
                {
                    if (_rows[i].Control.IsVisibleInTree() &&
                        clip.Intersection(_rows[i].Control.GetGlobalRect()).HasPoint(position))
                    { next = i; break; }
                }
            }
        }
        SetHover(next);
    }

    internal void ClearHover() => SetHover(-1);

    private void SetHover(int index)
    {
        if (index < 0 || index >= _entries.Length) index = -1;
        if (_hovered == index) return;
        _hovered = index;
        PaintHover();
    }

    private void PaintHover()
    {
        for (int i = 0; i < _rows.Count; i++)
        {
            bool hovered = i == _hovered && i < _entries.Length;
            _rows[i].HoverSurface.Visible = hovered;
            _rows[i].PortraitHover.Visible = hovered;
        }
    }

    private static StyleBoxFlat CreateHoverStyle(string background, string border, int borderWidth) => new()
    {
        BgColor = new(background),
        BorderColor = new(border),
        BorderWidthLeft = borderWidth,
        BorderWidthTop = borderWidth,
        BorderWidthRight = borderWidth,
        BorderWidthBottom = borderWidth,
    };

    private void AddRow()
    {
        var row = new HBoxContainer { CustomMinimumSize = new(0, 72),
            MouseFilter = MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 8);
        var marker = new Label { CustomMinimumSize = new(18, 0), MouseFilter = MouseFilterEnum.Ignore,
            VerticalAlignment = VerticalAlignment.Center };
        marker.AddThemeColorOverride("font_color", StoryTheme.Selected);
        var image = new TextureRect { CustomMinimumSize = new(48, 64), Visible = false,
            MouseFilter = MouseFilterEnum.Ignore, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, TextureFilter = TextureFilterEnum.Nearest };
        var portraitHover = new Panel { Name = "PortraitHover", Visible = false, MouseFilter = MouseFilterEnum.Ignore };
        portraitHover.AddThemeStyleboxOverride("panel", _portraitHoverStyle);
        portraitHover.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        image.AddChild(portraitHover);
        var label = new Label { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        row.AddChild(marker); row.AddChild(image); row.AddChild(label);
        int index = _rows.Count;
        var padded = UiPrimitives.Inset(row, left: 8, top: 4, right: 8, bottom: 4);
        var frame = MemberPageButton.Stack(padded);
        frame.Name = "Member" + index;
        frame.FocusMode = FocusModeEnum.All;
        frame.FocusEntered += () => FocusMember(index);
        var selectedSurface = new Panel { Name = "SelectedSurface", Visible = false, MouseFilter = MouseFilterEnum.Ignore };
        selectedSurface.AddThemeStyleboxOverride("panel", _rowSelectedStyle);
        var hoverSurface = new Panel { Name = "HoverSurface", Visible = false, MouseFilter = MouseFilterEnum.Ignore };
        hoverSurface.AddThemeStyleboxOverride("panel", _rowHoverStyle);
        frame.AddChild(selectedSurface);
        frame.MoveChild(selectedSurface, 0);
        frame.AddChild(hoverSurface);
        frame.MoveChild(hoverSurface, 1);
        var button = ButtonFor(this, () => frame.GrabFocus());
        frame.AddChild(button);
        _column.AddChild(frame);
        _rows.Add(new(frame, button, selectedSurface, hoverSurface, portraitHover, marker, label, image));
    }

    internal IEnumerable<object> ObserveRows() => _entries.Select((entry, i) => new
    {
        actor = entry.Actor.Value, name = entry.Name, condition = entry.Condition, available = entry.Available,
        focused = _rows[i].Marker.Text.Length != 0, hovered = i == _hovered, portrait = _rows[i].Image.IsVisibleInTree(),
        text = _rows[i].Text.Text, lines = _rows[i].Text.GetLineCount(),
        rect = BattleMapViewport.Rectangle(_rows[i].Control.GetGlobalRect()),
    });
}
