using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.GodotAdapter.Battles;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

// Field/service presentation only. The parent retains input, focus and transaction authority.
// Supports lightweight right-corner entry menus (Adventure, Shop root) and centered workspace left column (Prepare).
internal sealed partial class FieldServiceMenu : Panel
{
    private readonly DiamondCommandButton[] _icons;
    private readonly string[] _keys;
    private readonly IReadOnlyDictionary<string, DiamondCommandButton[]> _resourceGroups;
    private readonly Label _title = ReadingLabel("Title"), _reason = ReadingLabel("Reason");
    private readonly ColorRect _divider = new() { Name = "TitleDivider", Color = StoryTheme.DividerColor, MouseFilter = MouseFilterEnum.Ignore, Visible = false };
    private readonly VBoxContainer _notes = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
    private readonly ScrollContainer _reading = UiPrimitives.ReadingScroll("Reading");
    private CompactCommandList _list = null!;
    internal Action InvalidatePointer { get; set; } = () => { };
    internal Rect2? ProtectedSubject { get; set; }
    internal bool UseMenuArea { get; init; }
    internal bool CenteredWorkspace { get; init; }
    internal bool SingleColumnWorkspace { get; init; }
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
        if (CenteredWorkspace)
            AddThemeStyleboxOverride("panel", StoryTheme.PanelFrame(horizontal: 24, vertical: 20));
        _list = new(_icons) { InvalidatePointer = () => InvalidatePointer() };
        AddChild(_title); AddChild(_divider); AddChild(_list); AddChild(_reading); _reading.AddChild(_notes);
        _notes.AddThemeConstantOverride("separation", 12);
        _notes.AddChild(_reason);
        ItemRectChanged += () => InvalidatePointer();
    }
    internal void Configure(IReadOnlyDictionary<string, ExplorationRaster>? rasters,
        IReadOnlyDictionary<string, ExplorationRaster>? hd) => Configure(_resourceGroups.Keys.Single(), rasters, hd);
    internal void Configure(string owner, IReadOnlyDictionary<string, ExplorationRaster>? rasters,
        IReadOnlyDictionary<string, ExplorationRaster>? hd) =>
        MenuRasterTextures.Configure(_resourceGroups[owner], rasters, "", owner, hd);
    internal void Present(GameInput input, int index, string title, string reason, IReadOnlyList<bool>? available = null)
    {
        _title.Text = title;
        for (int i = 0; i < _icons.Length; i++)
        { _icons[i].Available = available is null || available[i]; _icons[i].RefreshCaption(); _icons[i].SetSelection(i == index, input.Settings); }
        if (_reason.Text != reason) _reading.ScrollVertical = 0;
        _reason.Text = reason;
        _reason.Visible = reason.Length > 0;
        _list.Present(_keys.Select(key => GameText.Get(key)).ToArray());
        Arrange();
    }
    private void Arrange()
    {
        var ui = PresentationCanvas.UiRect(this);
        var area = UseMenuArea ? PresentationCanvas.MenuArea(ui) : ui;
        if (CenteredWorkspace)
        {
            var layout = ServiceWorkspaceLayout.Compute(this);
            float padX = 24f, padY = 20f;
            float width = SingleColumnWorkspace
                ? MathF.Min(ServiceWorkspaceLayout.MaxSingleWidth, layout.Area.Size.X - 2f * StoryTheme.GameplayInset)
                : layout.Left.Size.X;
            float inner = MathF.Max(1f, width - padX * 2f);
            _title.CustomMaximumSize = new(inner, -1);
            _title.Position = new(padX, padY);
            _title.Size = new(inner, 0);
            float titleBottom = padY + _title.GetMinimumSize().Y;
            _divider.Visible = true;
            _divider.Position = new(padX, titleBottom + 8f);
            _divider.Size = new(inner, 1f);
            _list.Position = new(padX, titleBottom + 20f);
            _list.Arrange(inner);
            float top = _list.Position.Y + _list.RequestedHeight + 12f;
            if (_reason.Visible)
            {
                _reading.Visible = true;
                _notes.CustomMinimumSize = new(inner - 16f, 0);
                _notes.CustomMaximumSize = new(inner - 16f, -1);
                _reason.Size = new(inner - 16f, 0);
                float maxNoteH = MathF.Max(64f, (SingleColumnWorkspace ? MathF.Min(700f, layout.BandHeight) : layout.Left.Size.Y) - top - padY);
                float height = MathF.Min(_notes.GetCombinedMinimumSize().Y, maxNoteH);
                _reading.Position = new(padX, top);
                _reading.Size = new(inner, height);
            }
            else
            {
                _reading.Visible = false;
                _reading.Position = new(padX, top);
                _reading.Size = Vector2.Zero;
            }
            float contentHeight = top + (_reason.Visible ? _reading.Size.Y : 0f) + padY;
            Rect2 placed = SingleColumnWorkspace
                ? layout.SingleCentered(contentHeight)
                : layout.TwoColumnFitted(contentHeight, ServiceWorkspaceLayout.PackHeight).Left;
            Position = placed.Position;
            Size = placed.Size;
            return;
        }

        _divider.Visible = false;
        float margin = StoryTheme.GameplayInset;
        float cornerWidth = Math.Min(560, area.Size.X - 2 * margin), cornerInner = cornerWidth - 32;
        _title.Position = new(16, 16); _title.Size = new(cornerInner, 0);
        _list.Position = new(16, 40 + _title.GetMinimumSize().Y); _list.Arrange(cornerInner);
        float cornerTop = _list.Position.Y + _list.RequestedHeight + 12;
        if (_reason.Visible)
        {
            _reading.Visible = true;
            _notes.CustomMinimumSize = new(cornerInner - 16, 0); _notes.CustomMaximumSize = new(cornerInner - 16, -1);
            if (UseMenuArea)
            {
                // Measure at the reader's width before the container's deferred sort.
                _reason.Size = new(cornerInner - 16, 0);
            }
            float height = Math.Min(_notes.GetCombinedMinimumSize().Y,
                Math.Max(64, area.Size.Y - StoryTheme.BelowMenu - StoryTheme.AboveActionBar - cornerTop - 16));
            _reading.Position = new(16, cornerTop); _reading.Size = new(cornerInner, height);
            Size = new(cornerWidth, cornerTop + height + 16);
        }
        else
        {
            _reading.Visible = false;
            _reading.Position = new(16, cornerTop); _reading.Size = Vector2.Zero;
            Size = new(cornerWidth, _list.Position.Y + _list.RequestedHeight + 16);
        }

        var subject = ProtectedSubject.GetValueOrDefault();
        var reservation = UseMenuArea ? PresentationCanvas.MenuReservation(ui) : default;
        Position = DockPlacement.ResolveSidePanel(ui, area, Size, margin, StoryTheme.BelowMenu, reservation, subject);
    }
    internal int Hit(Vector2 p) => _list.Hit(p).Index;
    internal Rect2 RowRect(int index) => ((Control)_list.GetChild(index)).GetGlobalRect();
    internal void Wheel(int step) { _reading.ScrollVertical += step; InvalidatePointer(); }
    internal bool ReadingOverflow => _reading.Visible && _notes.GetCombinedMinimumSize().Y > _reading.Size.Y + 1;
    internal void Suspend() { foreach (var icon in _icons) icon.StopFocusEmphasis(); }
    public override void _Process(double delta) { if (IsVisibleInTree()) { Arrange(); foreach (var icon in _icons) icon.AdvanceFocus(delta); } }
    internal object Observe() => new { visible = IsVisibleInTree(), centered = CenteredWorkspace, singleColumn = SingleColumnWorkspace, rect = Rect(this), title = _title.Text, list = _list.Observe(),
        titleRect = Rect(_title),
        reason = _reason.Text, readingRect = Rect(_reading), readingHeight = _notes.GetCombinedMinimumSize().Y, scroll = _reading.ScrollVertical,
        commands = _icons.Select((icon, i) => new { id = icon.Identity, selected = icon.Selected, enabled = icon.Available, rect = BattleMapViewport.Rectangle(RowRect(i)), art = icon.ObserveArt() }) };
    internal static object Rect(Control c) => BattleMapViewport.Rectangle(c.GetGlobalRect());
    internal static Label ReadingLabel(string name) => UiPrimitives.WrappingLabel(name);
}
