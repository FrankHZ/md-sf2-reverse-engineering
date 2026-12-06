using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Battles;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

// Field/service presentation only. The parent retains input, focus and transaction authority.
internal sealed partial class FieldServiceMenu : Panel
{
    private readonly DiamondCommandButton[] _icons;
    private readonly string[] _keys;
    private readonly IReadOnlyDictionary<string, DiamondCommandButton[]> _resourceGroups;
    private readonly Label _title = ReadingLabel("Title"), _reason = ReadingLabel("Reason");
    private readonly Label _hint = HintLabel("Hint");
    private readonly VBoxContainer _notes = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
    private readonly ScrollContainer _reading = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FocusMode = FocusModeEnum.None };
    private CompactCommandList _list = null!;
    internal Action InvalidatePointer { get; set; } = () => { };
    internal Rect2? ProtectedSubject { get; set; }
    internal bool UseMenuArea { get; init; }
    internal FieldServiceMenu(string owner, params (string Id, string Key)[] commands)
        : this(commands.Select(command => (owner, command.Id, command.Key)).ToArray()) { }
    internal FieldServiceMenu(params (string Owner, string Id, string Key)[] commands)
    {
        _keys = commands.Select(command => command.Key).ToArray();
        _icons = commands.Select(command => new DiamondCommandButton(command.Id, command.Key, command.Owner)).ToArray();
        _resourceGroups = _icons.Select((icon, i) => (commands[i].Owner, Icon: icon))
            .GroupBy(row => row.Owner).ToDictionary(group => group.Key, group => group.Select(row => row.Icon).ToArray());
    }
    public override void _Ready()
    {
        Theme = StoryTheme.Create();
        MouseFilter = MouseFilterEnum.Ignore;
        _list = new(_icons) { InvalidatePointer = () => InvalidatePointer() };
        AddChild(_title); AddChild(_list); AddChild(_reading); _reading.AddChild(_notes);
        _notes.AddThemeConstantOverride("separation", 12);
        _notes.AddChild(_reason); _notes.AddChild(_hint);
        ItemRectChanged += () => InvalidatePointer();
    }
    internal void Configure(IReadOnlyDictionary<string, ExplorationRaster>? rasters,
        IReadOnlyDictionary<string, ExplorationRaster>? hd) => Configure(_resourceGroups.Keys.Single(), rasters, hd);
    internal void Configure(string owner, IReadOnlyDictionary<string, ExplorationRaster>? rasters,
        IReadOnlyDictionary<string, ExplorationRaster>? hd) =>
        MenuRasterTextures.Configure(_resourceGroups[owner], rasters, "", owner, hd);
    internal void Present(GameInput input, int index, string title, string reason, string hint, IReadOnlyList<bool>? available = null)
    {
        _title.Text = title;
        for (int i = 0; i < _icons.Length; i++)
        { _icons[i].Available = available is null || available[i]; _icons[i].RefreshCaption(); _icons[i].SetSelection(i == index, input.Settings); }
        if (_reason.Text != reason || _hint.Text != hint) _reading.ScrollVertical = 0;
        _reason.Text = reason;
        _reason.Visible = reason.Length > 0;
        _hint.Text = hint;
        _list.Present(_keys.Select(key => GameText.Get(key)).ToArray());
        Arrange();
    }
    private void Arrange()
    {
        var ui = PresentationCanvas.UiRect(this);
        var area = UseMenuArea ? PresentationCanvas.MenuArea(ui) : ui;
        float margin = StoryTheme.GameplayInset;
        float width = Math.Min(560, area.Size.X - 2 * margin), inner = width - 32;
        _title.Position = new(16, 16); _title.Size = new(inner, 0);
        _list.Position = new(16, 40 + _title.GetMinimumSize().Y); _list.Arrange(inner);
        float top = _list.Position.Y + _list.RequestedHeight + 12;
        _notes.CustomMinimumSize = new(inner - 16, 0); _notes.CustomMaximumSize = new(inner - 16, -1);
        if (UseMenuArea)
        {
            // Measure at the reader's width before the container's deferred sort.
            _reason.Size = _hint.Size = new(inner - 16, 0);
        }
        float height = Math.Min(_notes.GetCombinedMinimumSize().Y,
            Math.Max(64, area.Size.Y - StoryTheme.BelowMenu - margin - top - 16));
        _reading.Position = new(16, top); _reading.Size = new(inner, height);
        Size = new(width, top + height + 16);

        Vector2 Dock(Rect2 bounds, bool left) => new(left ? bounds.Position.X + margin : bounds.End.X - margin - Size.X,
            bounds.Position.Y + StoryTheme.BelowMenu);
        var right = Dock(area, false);
        var left = Dock(area, true);
        var subject = ProtectedSubject.GetValueOrDefault();
        var reservation = UseMenuArea ? PresentationCanvas.MenuReservation(ui) : default;
        bool Clears(Vector2 position)
        {
            var bounds = new Rect2(position, Size);
            return (!subject.HasArea() || !bounds.Intersects(subject)) &&
                (!reservation.HasArea() || !bounds.Intersects(reservation));
        }
        var edgeRight = Dock(ui, false);
        var edgeLeft = Dock(ui, true);
        Position = Clears(right) ? right : Clears(left) ? left :
            Clears(edgeRight) ? edgeRight : edgeLeft;
    }
    internal int Hit(Vector2 p) => _list.Hit(p).Index;
    internal Rect2 RowRect(int index) => ((Control)_list.GetChild(index)).GetGlobalRect();
    internal void Wheel(int step) { _reading.ScrollVertical += step; InvalidatePointer(); }
    internal bool ReadingOverflow => _notes.GetCombinedMinimumSize().Y > _reading.Size.Y + 1;
    internal void Suspend() { foreach (var icon in _icons) icon.StopFocusEmphasis(); }
    public override void _Process(double delta) { if (IsVisibleInTree()) { Arrange(); foreach (var icon in _icons) icon.AdvanceFocus(delta); } }
    internal object Observe() => new { visible = IsVisibleInTree(), rect = Rect(this), title = _title.Text, list = _list.Observe(),
        titleRect = Rect(_title),
        reason = _reason.Text, hint = _hint.Text, readingRect = Rect(_reading), readingHeight = _notes.GetCombinedMinimumSize().Y, scroll = _reading.ScrollVertical,
        commands = _icons.Select((icon, i) => new { id = icon.Identity, selected = icon.Selected, enabled = icon.Available, rect = BattleMapViewport.Rectangle(RowRect(i)), art = icon.ObserveArt() }) };
    internal static object Rect(Control c) => BattleMapViewport.Rectangle(c.GetGlobalRect());
    private static Label WrappingLabel(string name) => new()
    { Name = name, AutowrapMode = TextServer.AutowrapMode.WordSmart, MouseFilter = MouseFilterEnum.Ignore };
    internal static Label ReadingLabel(string name) => WrappingLabel(name);
    internal static Label HintLabel(string name)
    { var label = WrappingLabel(name); label.ThemeTypeVariation = StoryTheme.HintRole; return label; }
}

// Measured, scrollable choices and a fixed input hint.
internal sealed partial class FieldChoicePanel : Panel
{
    private readonly ItemDescriptionView _description = new();
    private readonly ScrollContainer _scroll = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FocusMode = FocusModeEnum.None };
    private readonly VBoxContainer _body = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
    private readonly Label _title = FieldServiceMenu.ReadingLabel("Title"), _hint = FieldServiceMenu.HintLabel("Hint");
    private readonly List<(Control Row, Label Text, Label Marker, IdentityIcon Icon)> _rows = [];
    internal Action InvalidatePointer { get; set; } = () => { };
    private int _focus = -1;
    private string _heading = "";
    public override void _Ready()
    {
        Theme = StoryTheme.Create();
        MouseFilter = MouseFilterEnum.Ignore;
        AddChild(_scroll); _scroll.AddChild(_body); _body.AddChild(_title); _body.AddThemeConstantOverride("separation", 8);
        _title.SizeFlagsHorizontal = SizeFlags.ExpandFill; AddChild(_description); AddChild(_hint);
        ItemRectChanged += () => InvalidatePointer(); _scroll.GetVScrollBar().ValueChanged += _ => InvalidatePointer();
    }
    internal void Present(string title, string hint, IReadOnlyList<(string Text, string? Icon, bool Available)> choices,
        IdentityIcons icons, int focus, float width = 560, string? description = null,
        object? descriptionSubject = null, GameInput? input = null)
    {
        bool changed = _heading != title || _rows.Count < choices.Count;
        _heading = title; _title.Text = title;
        // Establish the wrap width before assigning the footer's first string.
        _hint.Size = new(width - 32, 0); _hint.Text = hint;
        while (_rows.Count < choices.Count)
        {
            var row = new Control { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill };
            var text = FieldServiceMenu.ReadingLabel("Choice" + _rows.Count); var marker = FieldServiceMenu.ReadingLabel("Marker"); var icon = new IdentityIcon(3);
            _body.AddChild(row); row.AddChild(marker); row.AddChild(icon); row.AddChild(text); _rows.Add((row, text, marker, icon));
            row.ItemRectChanged += () => InvalidatePointer();
        }
        float inner = width - 48;
        for (int i = 0; i < _rows.Count; i++)
        {
            var row = _rows[i]; row.Row.Visible = i < choices.Count; if (i >= choices.Count) continue;
            row.Text.Text = choices[i].Text; row.Text.Position = new(88, 0); row.Text.Size = new(inner - 88, 0);
            float height = Math.Max(80, row.Text.GetMinimumSize().Y);
            row.Row.CustomMinimumSize = new(0, height); row.Text.Size = new(inner - 88, height);
            row.Marker.Text = i == focus ? "›" : ""; row.Marker.Size = new(20, height);
            row.Icon.Position = new(24, 4); row.Icon.Present(icons, choices[i].Icon, i == focus);
            var color = !choices[i].Available ? StoryTheme.Unavailable : i == focus ? StoryTheme.Selected : Colors.White;
            row.Text.AddThemeColorOverride("font_color", color); row.Marker.AddThemeColorOverride("font_color", color);
        }
        _hint.Size = new(width - 32, _hint.GetMinimumSize().Y);
        _description.Present(description, descriptionSubject, input);
        float descriptionSpace = description is null ? 0 : _description.ReadingHeight + 24;
        float footer = _hint.GetMinimumSize().Y + 24;
        float desired = _title.GetMinimumSize().Y + choices.Select((_, i) => _rows[i].Row.CustomMinimumSize.Y + 8).Sum() + 48 + footer + descriptionSpace;
        var area = PresentationCanvas.MenuArea(PresentationCanvas.UiRect(this));
        Size = new(width, Math.Min(Math.Max(320, desired), area.Size.Y - StoryTheme.BelowMenu - StoryTheme.GameplayInset));
        Position = new(area.End.X - width - StoryTheme.GameplayInset, area.Position.Y + StoryTheme.BelowMenu);
        _scroll.Position = new(16, 16); _scroll.Size = new(width - 32, Math.Max(80, Size.Y - footer - descriptionSpace - 32));
        _description.Position = new(16, Size.Y - footer - descriptionSpace);
        _description.Size = new(width - 32, _description.ReadingHeight);
        _hint.Position = new(16, Size.Y - footer);
        if (changed) _scroll.ScrollVertical = 0;
        if ((changed || _focus != focus) && focus >= 0 && focus < choices.Count) _scroll.EnsureControlVisible(_rows[focus].Row);
        _focus = focus;
    }
    internal int Hit(Vector2 point) => _scroll.GetGlobalRect().HasPoint(point) ? _rows.FindIndex(r => r.Row.Visible && r.Row.GetGlobalRect().HasPoint(point)) : -1;
    internal Rect2 RowRect(int index) => _rows[index].Row.GetGlobalRect().Intersection(_scroll.GetGlobalRect());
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
    internal object Observe() => new { visible = IsVisibleInTree(), description = _description.Observe(), rect = FieldServiceMenu.Rect(this), title = _title.Text, titleRect = FieldServiceMenu.Rect(_title),
        readingRect = FieldServiceMenu.Rect(_scroll), scroll = _scroll.ScrollVertical, hint = _hint.Text, hintRect = FieldServiceMenu.Rect(_hint),
        rows = _rows.Where(r => r.Row.Visible).Select(r => new { text = r.Text.Text, rect = FieldServiceMenu.Rect(r.Row), textRect = FieldServiceMenu.Rect(r.Text), minimumHeight = r.Text.GetMinimumSize().Y, icon = r.Icon.Observe() }) };
}

// Four numbered positions remain visible even when empty or when another pack receives input.
internal sealed partial class FieldPackPanel : Panel
{
    private readonly Label _title = FieldServiceMenu.ReadingLabel("Owner");
    private readonly ScrollContainer _scroll = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FocusMode = FocusModeEnum.None };
    private readonly Control _body = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
    private readonly List<(Label Text, IdentityIcon Icon)> _rows = [];
    internal Action InvalidatePointer { get; set; } = () => { };
    public override void _Ready()
    {
        Theme = StoryTheme.Create();
        MouseFilter = MouseFilterEnum.Ignore; AddChild(_scroll); _scroll.AddChild(_body); _body.AddChild(_title);
        _scroll.GetVScrollBar().ValueChanged += _ => InvalidatePointer();
        for (int i = 0; i < 4; i++) { var text = FieldServiceMenu.ReadingLabel("Slot" + i); var icon = new IdentityIcon(3); _body.AddChild(text); _body.AddChild(icon); _rows.Add((text, icon)); }
    }
    internal void Present(PartyMemberDetails member, string name, IdentityIcons icons, Vector2 beside)
    {
        Show(); if (_title.Text != name) _scroll.ScrollVertical = 0;
        _title.Text = name; _title.Position = Vector2.Zero; _title.Size = new(480, 0);
        float y = 24 + _title.GetMinimumSize().Y;
        for (int i = 0; i < 4; i++)
        {
            var slot = member.Inventory.Single(row => row.Slot == i); var row = _rows[i];
            row.Text.Text = $"{i + 1}. " + (slot.Empty == true ? GameText.Get("party.empty") : slot.Empty is null ? GameText.Get("party.inventory-unavailable") : DisplayNames.Item(slot.ItemId, slot.Name ?? GameText.Get("party.item-unavailable"))) +
                (slot.Equipped ? " · " + GameText.Get("party.equipped") : "") + (slot.Broken ? " · " + GameText.Get("party.broken") : "");
            row.Text.Position = new(72, y); row.Text.Size = new(408, 0); float height = Math.Max(80, row.Text.GetMinimumSize().Y); row.Text.Size = new(408, height);
            row.Icon.Position = new(8, y + 4); row.Icon.Present(icons, slot.ItemId is { } id ? IdentityIcons.Item(id) : null, false); y += height + 8;
        }
        _body.CustomMinimumSize = new(480, y);
        var area = PresentationCanvas.MenuArea(PresentationCanvas.UiRect(this));
        Size = new(528, Math.Min(y + 32, area.Size.Y - StoryTheme.BelowMenu - StoryTheme.GameplayInset)); Position = new(beside.X - Size.X - 24, beside.Y);
        _scroll.Position = new(16, 16); _scroll.Size = new(496, Size.Y - 32);
    }
    internal void Wheel(int step) { _scroll.ScrollVertical += step; InvalidatePointer(); }
    internal object Observe() => new { visible = IsVisibleInTree(), title = _title.Text, rect = FieldServiceMenu.Rect(this), scroll = _scroll.ScrollVertical,
        rows = _rows.Select(r => new { text = r.Text.Text, rect = FieldServiceMenu.Rect(r.Text), icon = r.Icon.Observe() }) };
}
