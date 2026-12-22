using Godot;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Battles;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal readonly record struct WorkspaceChoiceItem(
    string Text,
    string? Icon,
    bool Available,
    string? Trailing = null,
    Color? TrailingColor = null);

// Measured, scrollable choices with an optional item/spell description reader.
// Supports both legacy corner-dock mode and #2551 centered multi-frame workspace mode.
internal sealed partial class FieldChoicePanel : Panel
{
    private static readonly StyleBoxEmpty TransparentPanel = new();
    private static readonly StyleBoxEmpty RowIdle = new()
    {
        ContentMarginLeft = 10, ContentMarginRight = 12, ContentMarginTop = 4, ContentMarginBottom = 4,
    };
    private static readonly StyleBoxFlat RowSelected = new()
    {
        BgColor = new(StoryTheme.ActionSelected),
        BorderColor = new("e8be4e"),
        BorderWidthLeft = 2, BorderWidthTop = 2, BorderWidthRight = 2, BorderWidthBottom = 2,
        ContentMarginLeft = 10, ContentMarginRight = 12, ContentMarginTop = 4, ContentMarginBottom = 4,
    };
    private static readonly StyleBoxFlat RowSelectedDisabled = new()
    {
        BgColor = new(StoryTheme.ActionDisabled),
        BorderColor = new("2d5291"),
        BorderWidthLeft = 1, BorderWidthTop = 1, BorderWidthRight = 1, BorderWidthBottom = 1,
        ContentMarginLeft = 10, ContentMarginRight = 12, ContentMarginTop = 4, ContentMarginBottom = 4,
    };

    private readonly PanelContainer _listFrame = new() { Name = "ListFrame", MouseFilter = MouseFilterEnum.Ignore };
    private readonly VBoxContainer _listColumn = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly HBoxContainer _headerRow = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly Label _title = FieldServiceMenu.ReadingLabel("Title");
    private readonly Label _headerMeta = new()
    {
        Name = "HeaderMeta",
        HorizontalAlignment = HorizontalAlignment.Right,
        VerticalAlignment = VerticalAlignment.Center,
        MouseFilter = MouseFilterEnum.Ignore,
        Visible = false,
    };
    private readonly MarginContainer _headerDivider = UiPrimitives.Divider(top: 6, bottom: 8, name: "HeaderDivider");
    private readonly Label _subtitle = FieldServiceMenu.ReadingLabel("Subtitle");
    private readonly Label _errorLabel = FieldServiceMenu.ReadingLabel("ErrorNotice");
    private readonly Control _subtitleSpacer = new() { CustomMinimumSize = new(0, 6), MouseFilter = MouseFilterEnum.Ignore, Visible = false };
    private readonly ScrollContainer _scroll = UiPrimitives.ReadingScroll("ChoicesScroll");
    private readonly VBoxContainer _body = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
    private readonly List<ChoiceRow> _rows = [];

    private readonly PanelContainer _detailFrame = new()
    {
        Name = "DetailFrame",
        MouseFilter = MouseFilterEnum.Ignore,
        Visible = false,
    };
    private readonly VBoxContainer _detailColumn = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly HBoxContainer _detailHeaderRow = new() { MouseFilter = MouseFilterEnum.Ignore, Visible = false };
    private readonly Control _detailIconSlot = new() { CustomMinimumSize = new(72, 72), MouseFilter = MouseFilterEnum.Ignore, Visible = false };
    private readonly IdentityIcon _detailIcon = new(3);
    private readonly VBoxContainer _detailHeadingCol = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
    private readonly Label _detailHeading = FieldServiceMenu.ReadingLabel("DetailHeading");
    private readonly Label _detailBadge = new()
    {
        Name = "DetailBadge",
        ThemeTypeVariation = StoryTheme.HintRole,
        MouseFilter = MouseFilterEnum.Ignore,
        Visible = false,
    };
    private readonly MarginContainer _detailDivider = UiPrimitives.Divider(top: 4, bottom: 6, name: "DetailDivider");
    private readonly ItemDescriptionView _description = new() { SizeFlagsVertical = SizeFlags.ExpandFill };

    private sealed record ChoiceRow(
        PanelContainer Surface,
        HBoxContainer Row,
        Label Marker,
        Control IconSlot,
        IdentityIcon Icon,
        Label Text,
        Label Trailing);

    internal Action InvalidatePointer { get; set; } = () => { };
    private int _focus = -1;
    private string _heading = "";
    private string _subheading = "";
    private bool _workspaceMode;
    private bool? _lastWorkspaceStyled;
    private Rect2 _listRect;
    private Rect2 _detailRect;

    public override void _Ready()
    {
        Theme = StoryTheme.Create();
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeStyleboxOverride("panel", TransparentPanel);

        _listFrame.AddThemeStyleboxOverride("panel", StoryTheme.PanelFrame(horizontal: 24, vertical: 20));
        _listColumn.AddThemeConstantOverride("separation", 6);
        _headerRow.AddThemeConstantOverride("separation", 16);
        _title.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _headerMeta.AddThemeColorOverride("font_color", StoryTheme.Selected);
        _headerRow.AddChild(_title);
        _headerRow.AddChild(_headerMeta);
        _subtitle.Visible = false;
        _subtitle.AddThemeColorOverride("font_color", new Color("d8e5fc"));
        _errorLabel.Visible = false;
        _errorLabel.AddThemeColorOverride("font_color", new Color("f7b874"));
        _body.AddThemeConstantOverride("separation", 6);
        _body.AddChild(_subtitle);
        _body.AddChild(_errorLabel);
        _body.AddChild(_subtitleSpacer);
        _scroll.AddChild(_body);
        // Returning from a short page changes the scroll range after PresentWorkspace.
        _body.Resized += RevealSelection;

        _listColumn.AddChild(_headerRow);
        _listColumn.AddChild(_headerDivider);
        _listColumn.AddChild(_scroll);
        _listFrame.AddChild(_listColumn);
        AddChild(_listFrame);

        _detailFrame.AddThemeStyleboxOverride("panel", StoryTheme.PanelFrame(horizontal: 22, vertical: 18));
        _detailColumn.AddThemeConstantOverride("separation", 6);
        _detailHeaderRow.AddThemeConstantOverride("separation", 14);
        _detailHeaderRow.CustomMinimumSize = new(0, 100);
        _detailIconSlot.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        _detailIconSlot.AddChild(_detailIcon);
        _detailHeadingCol.AddThemeConstantOverride("separation", 2);
        _detailHeadingCol.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        _detailHeading.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _detailBadge.AddThemeColorOverride("font_color", StoryTheme.SectionHeaderColor);
        _detailHeadingCol.AddChild(_detailHeading);
        _detailHeadingCol.AddChild(_detailBadge);
        _detailHeaderRow.AddChild(_detailIconSlot);
        _detailHeaderRow.AddChild(_detailHeadingCol);
        _detailDivider.Visible = false;
        _detailColumn.AddChild(_detailHeaderRow);
        _detailColumn.AddChild(_detailDivider);
        _detailColumn.AddChild(_description);
        _detailFrame.AddChild(_detailColumn);
        AddChild(_detailFrame);

        ItemRectChanged += () => InvalidatePointer();
        _scroll.GetVScrollBar().ValueChanged += _ => InvalidatePointer();
    }

    internal void Present(string title, IReadOnlyList<(string Text, string? Icon, bool Available)> choices,
        IdentityIcons icons, int focus, float width = 560, string? description = null,
        object? descriptionSubject = null)
    {
        var mapped = choices.Select(c => new WorkspaceChoiceItem(c.Text, c.Icon, c.Available)).ToArray();
        PresentLegacy(title, mapped, icons, focus, width, description, descriptionSubject);
    }

    internal void PresentWorkspace(
        string title,
        IReadOnlyList<WorkspaceChoiceItem> choices,
        IdentityIcons icons,
        int focus,
        bool hasCompanionPack = false,
        string? headerMeta = null,
        string? subtitle = null,
        string? errorNotice = null,
        string? description = null,
        object? descriptionSubject = null,
        string? detailHeading = null,
        string? detailIcon = null,
        string? detailBadge = null,
        bool reserveIcons = false)
    {
        bool changed = !_workspaceMode || _heading != title || _subheading != (subtitle ?? "") || _rows.Count < choices.Count;
        _workspaceMode = true;
        EnsureOuterStyle(workspace: true);
        _heading = title;
        _subheading = subtitle ?? "";

        bool hasDetail = description is not null;
        bool twoColumn = hasCompanionPack || hasDetail;
        var layout = ServiceWorkspaceLayout.Compute(this);

        _title.Text = title;
        _headerMeta.Text = headerMeta ?? "";
        _headerMeta.Visible = !string.IsNullOrWhiteSpace(headerMeta);
        _headerDivider.Visible = true;
        _subtitle.Text = subtitle ?? "";
        _subtitle.Visible = !string.IsNullOrWhiteSpace(subtitle);
        _errorLabel.Text = errorNotice ?? "";
        _errorLabel.Visible = !string.IsNullOrWhiteSpace(errorNotice);
        _subtitleSpacer.Visible = _subtitle.Visible || _errorLabel.Visible;

        bool showIconCol = reserveIcons || choices.Any(c => !string.IsNullOrWhiteSpace(c.Icon));
        EnsureRows(choices.Count);

        float panelWidth = twoColumn ? layout.Left.Size.X : MathF.Min(ServiceWorkspaceLayout.MaxSingleWidth, layout.Area.Size.X - 2f * StoryTheme.GameplayInset);
        float innerWidth = MathF.Max(1f, panelWidth - 48f);
        float scrollInner = MathF.Max(1f, innerWidth - 16f);

        float titleMaxW = MathF.Max(1f, innerWidth - (_headerMeta.Visible ? _headerMeta.GetMinimumSize().X + 16f : 0f));
        _title.CustomMaximumSize = new(titleMaxW, -1);
        _title.Size = new(titleMaxW, 0);
        if (_subtitle.Visible) { _subtitle.CustomMaximumSize = new(scrollInner, -1); _subtitle.Size = new(scrollInner, 0); }
        if (_errorLabel.Visible) { _errorLabel.CustomMaximumSize = new(scrollInner, -1); _errorLabel.Size = new(scrollInner, 0); }

        float rowsHeight = 0f;
        for (int i = 0; i < _rows.Count; i++)
        {
            var row = _rows[i];
            row.Surface.Visible = i < choices.Count;
            if (i >= choices.Count) continue;

            var choice = choices[i];
            bool selected = i == focus;
            row.Surface.AddThemeStyleboxOverride("panel", !selected ? RowIdle : choice.Available ? RowSelected : RowSelectedDisabled);
            row.IconSlot.Visible = showIconCol;

            bool hasTrailing = !string.IsNullOrWhiteSpace(choice.Trailing);
            row.Trailing.Visible = hasTrailing;
            row.Trailing.Text = choice.Trailing ?? "";
            float trailingW = hasTrailing ? row.Trailing.GetMinimumSize().X + 12f : 0f;

            float textWidth = MathF.Max(1f, scrollInner - 22f - 30f - (showIconCol ? 78f : 0f) - trailingW);
            row.Text.CustomMaximumSize = new(textWidth, -1);
            row.Text.Text = choice.Text;
            row.Text.Size = new(textWidth, 0);

            float minRowH = showIconCol ? 76f : 60f;
            float height = MathF.Max(minRowH, row.Text.GetMinimumSize().Y);
            row.Row.CustomMinimumSize = new(0, height);
            row.Text.CustomMinimumSize = new(0, height);
            row.Marker.CustomMinimumSize = new(24, height);
            row.Marker.Text = selected ? "›" : "";
            row.Icon.Present(icons, showIconCol ? choice.Icon : null, selected);

            var color = !choice.Available ? StoryTheme.Unavailable : selected ? StoryTheme.Selected : new Color("f4f5fc");
            row.Text.AddThemeColorOverride("font_color", color);
            row.Marker.AddThemeColorOverride("font_color", color);
            row.Trailing.AddThemeColorOverride("font_color",
                !choice.Available ? StoryTheme.Unavailable : choice.TrailingColor ?? StoryTheme.Selected);
            rowsHeight += height + 10f + 6f;
        }

        float headerHeight = MathF.Max(_title.GetMinimumSize().Y, _headerMeta.Visible ? _headerMeta.GetMinimumSize().Y : 0f);
        float headerBlock = headerHeight + 15f + (_subtitle.Visible ? _subtitle.GetMinimumSize().Y + 6f : 0f)
            + (_errorLabel.Visible ? _errorLabel.GetMinimumSize().Y + 6f : 0f)
            + (_subtitleSpacer.Visible ? 12f : 0f) + 12f;
        float desiredHeight = 40f + headerBlock + rowsHeight + 16f;

        Rect2 listRect;
        Rect2 detailRect = default;
        if (twoColumn && hasCompanionPack && hasDetail)
        {
            // Stacked 3-frame workspace: keep full steady height so Pack + Detail never shift across focus changes.
            listRect = layout.Left;
            detailRect = layout.RightBottom;
        }
        else if (twoColumn)
        {
            // Balanced 2-frame workspace (Shop Stock, Shop Confirm, Prepare Give-Target): fit cleanly with matched top/bottom.
            float minH = hasDetail ? 520f : ServiceWorkspaceLayout.PackHeight;
            var (fittedLeft, fittedRight) = layout.TwoColumnFitted(desiredHeight, minH);
            listRect = fittedLeft;
            if (hasDetail) detailRect = fittedRight;
        }
        else
        {
            listRect = layout.SingleCentered(desiredHeight);
        }

        _description.Present(description, descriptionSubject);
        _detailFrame.Visible = hasDetail;
        if (hasDetail)
        {
            bool showShowcaseHeader = !string.IsNullOrWhiteSpace(detailHeading);
            _detailHeaderRow.Visible = showShowcaseHeader;
            _detailDivider.Visible = showShowcaseHeader;
            if (showShowcaseHeader)
            {
                // Keep header height steady across items with/without badges (36px heading + 2px gap + 29px badge ~= 97px).
                _detailHeaderRow.CustomMinimumSize = new(0, hasCompanionPack ? 44f : 100f);
                bool hasIcon = !string.IsNullOrWhiteSpace(detailIcon);
                _detailIconSlot.Visible = hasIcon;
                _detailIcon.Present(icons, hasIcon ? detailIcon : null, false);
                _detailHeading.Text = detailHeading!;
                if (hasIcon)
                {
                    _detailHeading.ThemeTypeVariation = "";
                    _detailHeading.AddThemeColorOverride("font_color", StoryTheme.Selected);
                }
                else
                {
                    _detailHeading.ThemeTypeVariation = StoryTheme.HintRole;
                    _detailHeading.AddThemeColorOverride("font_color", StoryTheme.SectionHeaderColor);
                }
                _detailBadge.Text = detailBadge ?? "";
                _detailBadge.Visible = !string.IsNullOrWhiteSpace(detailBadge);
            }
            _description.CustomMinimumSize = new(0, 80);
        }

        Rect2 outerRect = hasDetail ? listRect.Merge(detailRect) : listRect;
        Position = outerRect.Position;
        Size = outerRect.Size;

        _listRect = listRect;
        _listFrame.Position = listRect.Position - outerRect.Position;
        _listFrame.Size = listRect.Size;

        _detailRect = detailRect;
        if (hasDetail)
        {
            _detailFrame.Position = detailRect.Position - outerRect.Position;
            _detailFrame.Size = detailRect.Size;
        }

        if (changed) _scroll.ScrollVertical = 0;
        if ((changed || _focus != focus) && focus >= 0 && focus < choices.Count)
            _scroll.EnsureControlVisible(_rows[focus].Surface);
        _focus = focus;
    }

    private void PresentLegacy(string title, IReadOnlyList<WorkspaceChoiceItem> choices,
        IdentityIcons icons, int focus, float width, string? description, object? descriptionSubject)
    {
        bool changed = _workspaceMode || _heading != title || _subheading.Length > 0 || _rows.Count < choices.Count;
        _workspaceMode = false;
        EnsureOuterStyle(workspace: false);
        _heading = title;
        _subheading = "";

        _title.Text = title;
        _headerMeta.Visible = false;
        _headerDivider.Visible = false;
        _subtitle.Visible = false;
        _errorLabel.Visible = false;
        _subtitleSpacer.Visible = false;
        float legacyTitleW = MathF.Max(1f, width - 32f);
        _title.CustomMaximumSize = new(legacyTitleW, -1);
        _title.Size = new(legacyTitleW, 0);
        EnsureRows(choices.Count);

        bool showIconCol = choices.Any(c => !string.IsNullOrWhiteSpace(c.Icon));
        float inner = width - 48;
        float textWidth = MathF.Max(1f, inner - (showIconCol ? 130f : 52f));
        float rowsHeight = 0f;
        for (int i = 0; i < _rows.Count; i++)
        {
            var row = _rows[i];
            row.Surface.Visible = i < choices.Count;
            if (i >= choices.Count) continue;
            var choice = choices[i];
            bool selected = i == focus;
            row.Surface.AddThemeStyleboxOverride("panel", !selected ? RowIdle : choice.Available ? RowSelected : RowSelectedDisabled);
            row.IconSlot.Visible = showIconCol;
            row.Trailing.Visible = false;
            row.Text.CustomMaximumSize = new(textWidth, -1);
            row.Text.Text = choice.Text;
            row.Text.Size = new(textWidth, 0);
            float height = MathF.Max(showIconCol ? 76f : 60f, row.Text.GetMinimumSize().Y);
            row.Row.CustomMinimumSize = new(0, height);
            row.Text.CustomMinimumSize = new(0, height);
            row.Marker.CustomMinimumSize = new(24, height);
            row.Marker.Text = selected ? "›" : "";
            row.Icon.Present(icons, showIconCol ? choice.Icon : null, selected);
            var color = !choice.Available ? StoryTheme.Unavailable : selected ? StoryTheme.Selected : new Color("f4f5fc");
            row.Text.AddThemeColorOverride("font_color", color);
            row.Marker.AddThemeColorOverride("font_color", color);
            rowsHeight += height + 10f + 6f;
        }

        _description.Present(description, descriptionSubject);
        bool hasDesc = description is not null;
        _detailFrame.Visible = hasDesc;
        _detailHeaderRow.Visible = false;
        _detailDivider.Visible = false;
        if (hasDesc) _description.CustomMinimumSize = new(0, _description.ReadingHeight);
        float descriptionSpace = !hasDesc ? 0f : _description.ReadingHeight + 16f;
        float desired = _title.GetMinimumSize().Y + rowsHeight + 48f + descriptionSpace;
        var area = PresentationCanvas.MenuArea(PresentationCanvas.UiRect(this));
        Size = new(width, MathF.Min(MathF.Max(280, desired), area.Size.Y - StoryTheme.BelowMenu - StoryTheme.AboveActionBar));
        Position = DockPlacement.DockRight(area, width);

        _listFrame.Position = Vector2.Zero;
        _listFrame.Size = new(width, MathF.Max(120f, Size.Y - descriptionSpace));
        _listRect = new(Position, _listFrame.Size);
        if (hasDesc)
        {
            _detailFrame.Position = new(0, Size.Y - descriptionSpace);
            _detailFrame.Size = new(width, descriptionSpace);
            _detailRect = new(Position + _detailFrame.Position, _detailFrame.Size);
        }
        else _detailRect = default;

        if (changed) _scroll.ScrollVertical = 0;
        if ((changed || _focus != focus) && focus >= 0 && focus < choices.Count)
            _scroll.EnsureControlVisible(_rows[focus].Surface);
        _focus = focus;
    }

    private void EnsureOuterStyle(bool workspace)
    {
        if (_lastWorkspaceStyled == workspace && _listFrame.HasThemeStyleboxOverride("panel")) return;
        _lastWorkspaceStyled = workspace;
        AddThemeStyleboxOverride("panel", TransparentPanel);
        _listFrame.AddThemeStyleboxOverride("panel",
            workspace ? StoryTheme.PanelFrame(horizontal: 24, vertical: 20) : StoryTheme.PanelFrame(horizontal: 16, vertical: 16));
        _detailFrame.AddThemeStyleboxOverride("panel",
            workspace ? StoryTheme.PanelFrame(horizontal: 22, vertical: 18) : StoryTheme.PanelFrame(horizontal: 16, vertical: 12));
    }

    private void EnsureRows(int count)
    {
        while (_rows.Count < count)
        {
            var surface = new PanelContainer { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill };
            surface.AddThemeStyleboxOverride("panel", RowIdle);
            var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill };
            row.AddThemeConstantOverride("separation", 6);
            var marker = FieldServiceMenu.ReadingLabel("Marker");
            marker.VerticalAlignment = VerticalAlignment.Center;
            marker.CustomMinimumSize = new(24, 76);
            var iconSlot = new Control { CustomMinimumSize = new(72, 72), SizeFlagsVertical = SizeFlags.ShrinkCenter, MouseFilter = MouseFilterEnum.Ignore };
            var icon = new IdentityIcon(3) { Position = Vector2.Zero };
            iconSlot.AddChild(icon);
            var text = FieldServiceMenu.ReadingLabel("Choice" + _rows.Count);
            text.VerticalAlignment = VerticalAlignment.Center;
            text.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            var trailing = new Label
            {
                Name = "Trailing" + _rows.Count,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                MouseFilter = MouseFilterEnum.Ignore,
                Visible = false,
            };
            row.AddChild(marker);
            row.AddChild(iconSlot);
            row.AddChild(text);
            row.AddChild(trailing);
            surface.AddChild(row);
            _body.AddChild(surface);
            _rows.Add(new(surface, row, marker, iconSlot, icon, text, trailing));
            surface.ItemRectChanged += () => InvalidatePointer();
        }
    }

    internal Rect2 ListFrameRect => _listRect;
    internal bool DescriptionCanScroll => _description.CanScroll;
    internal void RevealSelection()
    {
        if (IsInstanceValid(this) && IsVisibleInTree() && _focus >= 0 && _focus < _rows.Count)
            _scroll.EnsureControlVisible(_rows[_focus].Surface);
    }
    // Reading can move a list away from its selection. The first mapped press
    // restores that row without submitting the choice or changing its owner.
    internal bool RevealIfClipped()
    {
        if (!Visible) return false;
        var row = _rows[_focus].Surface.GetGlobalRect();
        var clip = _scroll.GetGlobalRect();
        if (clip.Intersection(row).Size.Y >= MathF.Min(row.Size.Y, clip.Size.Y)) return false;
        RevealSelection();
        return true;
    }
    internal int Hit(Vector2 point) => _scroll.GetGlobalRect().HasPoint(point)
        ? _rows.FindIndex(r => r.Surface.Visible && r.Surface.GetGlobalRect().HasPoint(point))
        : -1;
    internal Rect2 RowRect(int index) => _rows[index].Surface.GetGlobalRect().Intersection(_scroll.GetGlobalRect());
    internal void Wheel(int step) { _scroll.ScrollVertical += step; InvalidatePointer(); }
    internal void Read(int step)
    {
        if (_description.Visible) _description.Read(step);
        else Wheel(step);
    }
    internal void Wheel(Vector2 point, int step)
    {
        if (!_description.Wheel(point, step) && _scroll.GetGlobalRect().HasPoint(point))
            _scroll.ScrollVertical += step;
    }
    internal object Observe() => new
    {
        visible = IsVisibleInTree(),
        centered = _workspaceMode,
        description = _description.Observe(),
        rect = FieldServiceMenu.Rect(this),
        listRect = BattleMapViewport.Rectangle(_listRect),
        detailRect = _detailFrame.Visible ? BattleMapViewport.Rectangle(_detailRect) : (object?)null,
        title = _title.Text,
        headerMeta = _headerMeta.Visible ? _headerMeta.Text : "",
        subtitle = _subtitle.Visible ? _subtitle.Text : "",
        titleRect = FieldServiceMenu.Rect(_title),
        readingRect = FieldServiceMenu.Rect(_scroll),
        scroll = _scroll.ScrollVertical,
        rows = _rows.Where(r => r.Surface.Visible).Select(r => new
        {
            text = r.Trailing.Visible ? $"{r.Text.Text} · {r.Trailing.Text}" : r.Text.Text,
            label = r.Text.Text,
            trailing = r.Trailing.Visible ? r.Trailing.Text : "",
            rect = FieldServiceMenu.Rect(r.Surface),
            textRect = FieldServiceMenu.Rect(r.Text),
            minimumHeight = r.Text.GetMinimumSize().Y,
            icon = r.Icon.Observe(),
        }),
    };
}

// Four numbered positions remain visible even when empty or when another pack receives input.
internal sealed partial class FieldPackPanel : Panel
{
    private static readonly Color EquippedTagColor = new("f3c168");
    private static readonly Color BrokenTagColor = new("f28b82");
    private static readonly StyleBoxEmpty SlotIdle = new()
    {
        ContentMarginLeft = 8, ContentMarginRight = 8, ContentMarginTop = 2, ContentMarginBottom = 2,
    };
    private static readonly StyleBoxFlat SlotHighlight = new()
    {
        BgColor = new("133478"),
        BorderColor = new("5c88d6"),
        BorderWidthLeft = 1, BorderWidthTop = 1, BorderWidthRight = 1, BorderWidthBottom = 1,
        ContentMarginLeft = 8, ContentMarginRight = 8, ContentMarginTop = 2, ContentMarginBottom = 2,
    };

    private readonly VBoxContainer _root = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly HBoxContainer _headerRow = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly Label _title = FieldServiceMenu.ReadingLabel("Owner");
    private readonly Label _count = new()
    {
        Name = "SlotCount",
        ThemeTypeVariation = StoryTheme.HintRole,
        HorizontalAlignment = HorizontalAlignment.Right,
        VerticalAlignment = VerticalAlignment.Center,
        MouseFilter = MouseFilterEnum.Ignore,
    };
    private readonly MarginContainer _divider = UiPrimitives.Divider(top: 4, bottom: 6, name: "PackDivider");
    private readonly ScrollContainer _scroll = UiPrimitives.ReadingScroll("PackScroll");
    private readonly VBoxContainer _body = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
    private readonly List<(PanelContainer Surface, HBoxContainer Row, Label Text, Label Tag, IdentityIcon Icon)> _rows = [];
    internal Action InvalidatePointer { get; set; } = () => { };
    private bool _workspaceMode;

    public override void _Ready()
    {
        Theme = StoryTheme.Create();
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeStyleboxOverride("panel", StoryTheme.PanelFrame(horizontal: 22, vertical: 18));

        _root.AddThemeConstantOverride("separation", 4);
        _headerRow.AddThemeConstantOverride("separation", 12);
        _title.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _title.AddThemeColorOverride("font_color", StoryTheme.Selected);
        _count.AddThemeColorOverride("font_color", StoryTheme.SectionHeaderColor);
        _headerRow.AddChild(_title);
        _headerRow.AddChild(_count);
        _root.AddChild(_headerRow);
        _root.AddChild(_divider);
        _root.AddChild(_scroll);

        var inset = UiPrimitives.Inset(_root, horizontal: 22, vertical: 18);
        AddChild(inset);
        inset.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _scroll.AddChild(_body);
        _body.AddThemeConstantOverride("separation", 6);
        _scroll.GetVScrollBar().ValueChanged += _ => InvalidatePointer();

        for (int i = 0; i < 4; i++)
        {
            var surface = new PanelContainer { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill };
            surface.AddThemeStyleboxOverride("panel", SlotIdle);
            var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill };
            row.AddThemeConstantOverride("separation", 8);
            var iconSlot = new Control { CustomMinimumSize = new(72, 72), MouseFilter = MouseFilterEnum.Ignore };
            var icon = new IdentityIcon(3) { Position = new(0, 0) };
            iconSlot.AddChild(icon);
            var text = FieldServiceMenu.ReadingLabel("Slot" + i);
            text.VerticalAlignment = VerticalAlignment.Center;
            text.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            var tag = new Label
            {
                Name = "SlotTag" + i,
                ThemeTypeVariation = StoryTheme.HintRole,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                MouseFilter = MouseFilterEnum.Ignore,
                Visible = false,
            };
            row.AddChild(iconSlot);
            row.AddChild(text);
            row.AddChild(tag);
            surface.AddChild(row);
            _body.AddChild(surface);
            _rows.Add((surface, row, text, tag, icon));
        }
    }

    internal void PresentWorkspace(PartyMemberDetails member, string name, IdentityIcons icons, Rect2 rect, int highlightedSlot = -1)
    {
        _workspaceMode = true;
        Populate(member, name, icons, rect.Size.X - 44f, highlightedSlot);
        Position = rect.Position;
        Size = rect.Size;
    }

    internal void Present(PartyMemberDetails member, string name, IdentityIcons icons, Vector2 beside)
    {
        _workspaceMode = false;
        float y = Populate(member, name, icons, 480f, highlightedSlot: -1);
        var area = PresentationCanvas.MenuArea(PresentationCanvas.UiRect(this));
        Size = new(528, MathF.Min(y + 44f, area.Size.Y - StoryTheme.BelowMenu - StoryTheme.AboveActionBar));
        Position = DockPlacement.BesideLeft(beside, Size.X);
    }

    private float Populate(PartyMemberDetails member, string name, IdentityIcons icons, float innerWidth, int highlightedSlot)
    {
        Show();
        if (_title.Text != name) _scroll.ScrollVertical = 0;
        int occupied = member.Inventory.Count(slot => slot.Empty == false);
        _count.Text = $"{occupied} / 4";
        float titleMax = MathF.Max(1f, innerWidth - _count.GetMinimumSize().X - 16f);
        _title.CustomMaximumSize = new(titleMax, -1);
        _title.Text = name;
        _title.Size = new(titleMax, 0);

        float y = MathF.Max(_title.GetMinimumSize().Y, _count.GetMinimumSize().Y) + 18f;
        for (int i = 0; i < 4; i++)
        {
            var slot = member.Inventory.Single(row => row.Slot == i);
            var row = _rows[i];
            row.Surface.AddThemeStyleboxOverride("panel", i == highlightedSlot ? SlotHighlight : SlotIdle);

            bool empty = slot.Empty == true;
            string itemName = empty
                ? GameText.Get("party.empty")
                : slot.Empty is null
                    ? GameText.Get("party.inventory-unavailable")
                    : DisplayNames.Item(slot.ItemId, slot.Name ?? GameText.Get("party.item-unavailable"));

            string tagText = string.Join(" · ", new[]
            {
                slot.Equipped ? GameText.Get("party.equipped") : null,
                slot.Broken ? GameText.Get("party.broken") : null,
            }.Where(t => !string.IsNullOrEmpty(t)));
            row.Tag.Text = tagText;
            row.Tag.Visible = tagText.Length > 0;
            if (row.Tag.Visible)
                row.Tag.AddThemeColorOverride("font_color", slot.Broken ? BrokenTagColor : EquippedTagColor);

            float tagW = row.Tag.Visible ? row.Tag.GetMinimumSize().X + 12f : 0f;
            float textWidth = MathF.Max(1f, innerWidth - 16f - 88f - tagW);
            row.Text.CustomMaximumSize = new(textWidth, -1);
            row.Text.Text = $"{i + 1}. {itemName}";
            row.Text.Size = new(textWidth, 0);
            row.Text.AddThemeColorOverride("font_color", empty ? StoryTheme.Unavailable : new Color("f4f5fc"));

            float height = MathF.Max(72f, row.Text.GetMinimumSize().Y);
            row.Row.CustomMinimumSize = new(0, height);
            row.Text.CustomMinimumSize = new(0, height);
            row.Icon.Present(icons, slot.ItemId is { } id ? IdentityIcons.Item(id) : null, false);
            y += height + 10f;
        }
        return y;
    }

    internal void Wheel(int step) { _scroll.ScrollVertical += step; InvalidatePointer(); }
    internal object Observe() => new
    {
        visible = IsVisibleInTree(),
        centered = _workspaceMode,
        title = _title.Text,
        count = _count.Text,
        rect = FieldServiceMenu.Rect(this),
        scroll = _scroll.ScrollVertical,
        rows = _rows.Select(r => new
        {
            text = r.Tag.Visible ? $"{r.Text.Text} · {r.Tag.Text}" : r.Text.Text,
            rect = FieldServiceMenu.Rect(r.Text),
            icon = r.Icon.Observe(),
        }),
    };
}
