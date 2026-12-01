using Godot;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Battles;

// On-demand schematic of admitted semantic terrain, never a second gameplay board.
internal sealed partial class BattleOverviewView : Panel
{
    private BattleInspectionSnapshot? _snapshot;
    private Rect2 _camera, _mapRect;
    private int _selected, _drawnCells;
    private Vector2I _lastCell;
    private readonly Dictionary<TerrainSurface, int> _drawnClasses = [];
    private readonly Dictionary<TerrainSurface, Label> _terrainLabels = [];
    private readonly Dictionary<TerrainSurface, HBoxContainer> _terrainEntries = [];
    private readonly HFlowContainer _terrainLegend = new() { Name = "TerrainLegend", MouseFilter = MouseFilterEnum.Ignore };
    private readonly Label _terrainTitle = new() { Name = "TerrainTitle" };
    private readonly VBoxContainer _sidebar = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly Label _known = new() { Name = "KnownUnits", AutowrapMode = TextServer.AutowrapMode.WordSmart };
    private readonly ScrollContainer _knownScroll = new() { Name = "KnownScroll", MouseFilter = MouseFilterEnum.Ignore,
        FocusMode = FocusModeEnum.None, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
        SizeFlagsVertical = SizeFlags.ExpandFill };
    private readonly VBoxContainer _knownList = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
    private readonly List<Label> _knownRows = [];
    private readonly Label _legend = new() { Name = "Legend", AutowrapMode = TextServer.AutowrapMode.WordSmart };
    private bool _largeText;
    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        AddChild(_legend); AddChild(_terrainLegend); AddChild(_sidebar);
        _sidebar.AddChild(_known); _sidebar.AddChild(_knownScroll); _knownScroll.AddChild(_knownList);
        var scrollbar = _knownScroll.GetVScrollBar();
        scrollbar.FocusMode = FocusModeEnum.None;
        scrollbar.MouseFilter = MouseFilterEnum.Ignore;
        _terrainLegend.AddThemeConstantOverride("h_separation", 16);
        _terrainLegend.AddChild(_terrainTitle);
        foreach (var surface in Enum.GetValues<TerrainSurface>())
        {
            var entry = new HBoxContainer { Name = surface.ToString() };
            var swatch = new ColorRect { Color = TerrainColor(surface), CustomMinimumSize = new(16, 16),
                SizeFlagsVertical = SizeFlags.ShrinkCenter, MouseFilter = MouseFilterEnum.Ignore };
            var label = new Label { Name = "Class" };
            entry.AddChild(swatch); entry.AddChild(label); _terrainEntries.Add(surface, entry);
            _terrainLabels.Add(surface, label); _terrainLegend.AddChild(entry);
        }
        ReadingSize.Follow(this, large =>
        {
            _largeText = large;
            SetStandardSize(_known, 25);
            SetStandardSize(_legend, 22);
            SetStandardSize(_terrainTitle, 20);
            foreach (var label in _terrainLabels.Values) SetStandardSize(label, 20);
            foreach (var row in _knownRows) SetStandardSize(row, 25);
            var legendParent = large ? (Control)_sidebar : this;
            if (_terrainLegend.GetParent() != legendParent)
            {
                _terrainLegend.Reparent(legendParent, false);
                if (large) _sidebar.MoveChild(_terrainLegend, 0);
            }
        });
    }

    private void SetStandardSize(Label label, int standard)
    {
        if (_largeText) label.RemoveThemeFontSizeOverride("font_size");
        else label.AddThemeFontSizeOverride("font_size", standard);
    }

    internal void Present(BattleInspectionSnapshot snapshot, Rect2 camera, int selected)
    {
        _snapshot = snapshot; _camera = camera; _selected = selected;
        float scale = Mathf.Min((Size.X * 0.62f - 48) / snapshot.Width, (Size.Y - 152) / snapshot.Height);
        _mapRect = new(new Vector2(24, 128), new Vector2(snapshot.Width, snapshot.Height) * scale);
        _legend.Text = GameText.Get("battle.inspect.legend");
        _legend.Position = new(24, 12); _legend.Size = new(Size.X - 48, _largeText ? 112 : 60);
        // Reflow the legend into the reading column while keeping the map's exact bounds and hit geometry.
        if (!_largeText)
        {
            _terrainLegend.Position = new(24, 78);
            _terrainLegend.Size = new(Size.X - 48, 40);
        }
        _sidebar.Position = new(Size.X * 0.64f, 128);
        _sidebar.Size = new(Size.X * 0.36f - 24, Size.Y - 152);
        _terrainTitle.Text = GameText.Get("battle.inspect.terrain", "");
        foreach (var (surface, label) in _terrainLabels)
        {
            _terrainEntries[surface].Visible = snapshot.Terrain.Contains(surface);
            label.Text = GameText.Get("battle.inspect.terrain." + surface.ToString().ToLowerInvariant());
        }
        _known.Text = GameText.Get("battle.inspect.known-count", snapshot.Units.Count);
        while (_knownRows.Count < snapshot.Units.Count)
        {
            var label = new Label { Name = "Unit" + _knownRows.Count, AutowrapMode = TextServer.AutowrapMode.WordSmart };
            SetStandardSize(label, 25);
            _knownRows.Add(label);
            _knownList.AddChild(label);
        }
        for (int i = 0; i < _knownRows.Count; i++)
        {
            var label = _knownRows[i];
            label.Visible = i < snapshot.Units.Count;
            if (!label.Visible) continue;
            var unit = snapshot.Units[i];
            label.Text = (i == selected ? "> " : "  ") + GameText.Get(unit.Ally ? "battle.inspect.ally" : "battle.inspect.enemy") + " · " +
                DisplayNames.InspectionName(unit.Ally, unit.NameIndex, unit.Name, unit.CustomName) + $" ({unit.Position.X},{unit.Position.Y})";
        }
        Callable.From(ScrollToSelected).CallDeferred();
        QueueRedraw();
    }

    private void ScrollToSelected()
    {
        if (IsVisibleInTree() && _selected < _knownRows.Count)
            _knownScroll.EnsureControlVisible(_knownRows[_selected]);
    }
    public override void _Draw()
    {
        if (_snapshot is not { } s) return;
        Vector2 scale = _mapRect.Size / new Vector2(s.Width, s.Height);
        _drawnCells = 0; _drawnClasses.Clear();
        for (int y = 0; y < s.Height; y++)
            for (int x = 0; x < s.Width; x++)
            {
                var surface = s.Terrain[y * s.Width + x];
                DrawRect(new(_mapRect.Position + new Vector2(x, y) * scale, scale), TerrainColor(surface));
                _drawnCells++; _lastCell = new(x, y);
                _drawnClasses[surface] = _drawnClasses.GetValueOrDefault(surface) + 1;
            }
        DrawRect(_mapRect, Colors.White, false, 1);
        DrawRect(new(_mapRect.Position + _camera.Position * scale, _camera.Size * scale), Colors.White, false, 2);
        for (int i = 0; i < s.Units.Count; i++)
        {
            var u = s.Units[i]; Vector2 p = _mapRect.Position + new Vector2(u.Position.X + 0.5f, u.Position.Y + 0.5f) * scale;
            if (u.Ally) DrawCircle(p, 6, Colors.LightSkyBlue);
            else DrawColoredPolygon([p + new Vector2(0, -7), p + new Vector2(7, 0), p + new Vector2(0, 7), p + new Vector2(-7, 0)], Colors.LightCoral);
            if (u.Actor == s.ActiveActor) DrawArc(p, 10, 0, Mathf.Tau, 24, Colors.White, 2);
            if (i == _selected) DrawRect(new Rect2(p - Vector2.One * 13, Vector2.One * 26), Colors.Yellow, false, 2);
        }
    }
    private static Color TerrainColor(TerrainSurface surface) => new(surface switch
    {
        TerrainSurface.Open => "#568a69", TerrainSurface.Brush => "#2b6c48", TerrainSurface.Rough => "#a78c6b",
        TerrainSurface.Deep => "#507fac", TerrainSurface.Desert => "#d2b371", TerrainSurface.Impassable => "#7e7a91",
        TerrainSurface.Water => "#376b9a", TerrainSurface.HighSky => "#a1cbdf", TerrainSurface.Barrier => "#404756", _ => throw new InvalidOperationException(),
    });
    internal int Hit(Vector2 screen)
    {
        if (_snapshot is null) return -1;
        var p = GetGlobalTransformWithCanvas().AffineInverse() * screen;
        var scale = _mapRect.Size / new Vector2(_snapshot.Width, _snapshot.Height);
        return _snapshot.Units.ToList().FindIndex(u => new Rect2(_mapRect.Position +
            new Vector2(u.Position.X, u.Position.Y) * scale, scale).Grow(5).HasPoint(p));
    }
    internal object Observe() => new { units = _snapshot?.Units, camera = BattleMapViewport.Rectangle(_camera),
        map = BattleMapViewport.Rectangle(_mapRect), selected = _selected, knownText = _known.Text + "\n" +
            string.Join("\n", _knownRows.Where(row => row.Visible).Select(row => row.Text)),
        legend = _legend.Text, terrainTitle = _terrainTitle.Text, terrainCellCount = _drawnCells,
        lastTerrainCell = new { x = _lastCell.X, y = _lastCell.Y },
        terrainClasses = _drawnClasses.Select(pair => new { surface = pair.Key.ToString(), value = (int)pair.Key,
            color = TerrainColor(pair.Key).ToHtml(), cells = pair.Value, label = _terrainLabels[pair.Key].Text }), pointerActions = true };
}
