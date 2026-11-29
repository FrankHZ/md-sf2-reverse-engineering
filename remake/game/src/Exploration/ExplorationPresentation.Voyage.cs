using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.GodotAdapter.Maps;
using Leg = Sf2.Remake.GodotAdapter.Exploration.VoyagePresentation.Leg;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal sealed partial class ExplorationPresentation
{
    private readonly VoyagePresentation _voyage;
    private Node2D? _chart;
    private SessionSnapshot? _chartSnapshot;
    private readonly MapBlockTextures _chartTiles = new();
    private readonly Dictionary<ExplorationRaster, ImageTexture> _chartShips = [];
    private Vector2 _hull, _origin, _localPivot, _localOffset;
    private byte _facing;
    private float _cellSize, _localScale, _coverage;
    private string? _landmark;
    private long _texturePeak;
    private readonly List<object> _cuts = [];
    private (Leg, int, bool, bool, Vector2) _lastCut;
    internal IReadOnlyList<object> VoyageCuts => _cuts;
    internal object? VoyageDraw { get; private set; }

    internal void ObserveVoyage(SessionSnapshot before, SessionResult result)
    {
        var previous = _voyage.Stage;
        _voyage.Consume(before, result);
        if (previous == Leg.Inactive && _voyage.Stage != Leg.Inactive)
        {
            _cuts.Clear();
            _lastCut = default;
            _texturePeak = 0;
        }
        // The Grans loading bank includes the pre-quake coast. At the open-water
        // admission only a small part of its eastern edge is still in view.
        if (previous != Leg.Inactive && before.Exploration?.Map == VoyagePresentation.Grans && result.Snapshot.Exploration?.Map == VoyagePresentation.Parmecia)
            _chartTiles.Dispose();
        if (_voyage.Stage == Leg.Inactive && _chart is not null) ReleaseChart();
    }

    private void PrepareChart(SessionSnapshot snapshot, Vector2 foreground, Vector2 actors, Vector2 viewport)
    {
        var stage = _voyage.Stage;
        bool sailing = stage >= Leg.CastOff && Error is null;
        if (!sailing)
        {
            if (_chart is not null) ReleaseChart();
            VoyageDraw = null;
            return;
        }
        if (_chart is null)
        {
            // Top-level world item keeps its modulation independent of logical black
            // map loads. The field white flash and the dialogue canvas stay above it.
            _chart = new Node2D { Name = "VoyageChart", TopLevel = true, ZIndex = 1,
                TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
            _owner.AddChild(_chart);
            _chart.Draw += DrawVoyage;
            _owner.VisibilityChanged += SyncChartVisibility;
        }
        _chartSnapshot = snapshot;
        (_hull, _facing) = _voyage.Hull(snapshot);
        var world = snapshot.Exploration!;
        var elapsed = snapshot.Story.SimulationTick - _voyage.LegTick;
        _coverage = stage switch
        {
            Leg.CastOff => Mathf.SmoothStep(0, 1, Mathf.Clamp(elapsed / 160f, 0, 1)),
            Leg.Crowd or Leg.BelowDeck => 1 - _owner.Modulate.R,
            _ => 1
        };
        // The authored cast-off scrolling planes and the two populated rooms supply
        // the close-up images. Their own projected landmarks determine the match.
        _landmark = null;
        _localPivot = Vector2.Zero;
        if (stage == Leg.CastOff)
        {
            _localPivot = (new Vector2(13.5f, 15.5f) * 24 - foreground) * _scale;
            _landmark = "gangway";
        }
        else if (stage is Leg.Crowd or Leg.BelowDeck)
        {
            bool ashore = stage == Leg.Crowd;
            if (world.TryResolveEntity(new(ashore ? "entity-128" : "entity-132"), out var actor))
            {
                _localPivot = (new Vector2(actor.Motion.X, actor.Motion.Y) / 16 +
                    new Vector2(12, 4) - actors) * _scale;
                _landmark = ashore ? "minister" : "plank";
            }
            else _coverage = 1;
        }
        _cellSize = WorldViewportLayout.CellSize * (1 + 0.5f * (1 - _coverage));
        float lead = stage switch
        {
            Leg.CastOff => _coverage,
            Leg.Approach => 1 - Mathf.SmoothStep(0, 1, Mathf.Clamp((_hull.X - 72) / 14, 0, 1)),
            >= Leg.Grounding => 0,
            _ => 1
        };
        float quake = _reducedFlash ? 0 : world.Quake * (snapshot.Story.SimulationTick % 2 == 0 ? 4 : -4);
        var seaPivot = viewport / 2 - new Vector2(2 * _cellSize * lead, 128 + quake);
        var pivot = _landmark is null ? seaPivot : (_localPivot - ContactOffset(_cellSize)).Lerp(seaPivot, _coverage);
        // A movement cell is 24 source pixels. Its sprite starts 8 pixels above
        // the cell, so its centre lies 4 pixels below the top of the cell.
        _origin = (_hull + new Vector2(0.5f, 1f / 6)) * _cellSize - pivot;
        _origin = _origin.Round();
        _localScale = 1 - 0.22f * _coverage;
        var drawnShip = ShipRect();
        _localOffset = drawnShip.GetCenter() + ContactOffset(drawnShip.Size.X) - _localPivot * _localScale;
        if (_landmark is not null && _coverage > 0)
            _owner.DrawSetTransform(_localOffset, 0, Vector2.One * _localScale);
        else { _localScale = 1; _localOffset = Vector2.Zero; }
        _chart.SelfModulate = new Color(1, 1, 1, _coverage);
        SyncChartVisibility();
        _chart.QueueRedraw();
    }

    private void SyncChartVisibility()
    {
        if (_chart is not null) _chart.Visible = _owner.IsVisibleInTree() && _coverage > 0;
    }

    // At the dock use the near gunwale. On the eastern shore follow the bow.
    private Vector2 ContactOffset(float width) => _landmark switch
    {
        "gangway" => new Vector2(0, width / 4),
        "minister" or "plank" => new Vector2(width / 3, 0),
        _ => Vector2.Zero
    };

    private Rect2 ShipRect()
    {
        var position = (_hull * _cellSize - _origin - new Vector2(0, _cellSize / 3)).Round();
        return new(position, Vector2.One * Mathf.Round(_cellSize));
    }

    private sealed record Point(float X, float Y)
    {
        internal Point(Vector2 v) : this(v.X, v.Y) { }
    }
    private sealed record TileUse(string map, int x, int y, int block, int phase, bool contextual,
        int pixels, string resource, Point screen);

    private void DrawVoyage()
    {
        if (_chart is null || _chartSnapshot is not { } snapshot || _visuals is null) return;
        try
        {
            var (cell, facing) = (_hull, _facing);
            var viewport = _owner.GetViewportRect().Size;
            var (size, origin) = (_cellSize, _origin);
            var low = (Vector2I)(origin / size).Floor();
            var high = (Vector2I)((origin + viewport) / size).Ceil() - Vector2I.One;
            var hd = _settings.GraphicsMode == "hd";
            var age = snapshot.Story.SimulationTick - _voyage.StartTick;
            List<TileUse>? edges = _observeCamera ? [] : null;
            for (int x = low.X; x <= high.X; x++)
            {
                bool western = x < 58;
                var visual = _visuals.Maps[western ? VoyagePresentation.Grans : VoyagePresentation.Parmecia];
                var layout = western ? _voyage.GransLayout : _voyage.CoastLayout;
                int phase = visual.TileAnimation!.PhaseAt(age);
                for (int y = low.Y; y <= high.Y; y++)
                {
                    int sx = western ? x : x - 56, sy = western ? y : y + 19;
                    // Outside the two donor layouts only open ocean extends the chart.
                    if (sx is < 0 or > 63 || sy is < 0 or > 63) { sx = western ? 57 : 2; sy = western ? 28 : 47; }
                    int block = layout[sx, sy] & 1023;
                    var raster = MapBlockTextures.Variant(visual, hd, layout, sx, sy, new(0, 0, 64, 64), phase, out bool context);
                    var texture = _chartTiles.Block(visual, block, raster);
                    var pos = (new Vector2(x * size, y * size) - origin).Round();
                    var end = (new Vector2((x + 1) * size, (y + 1) * size) - origin).Round();
                    _chart.DrawTextureRect(texture, new(pos, end - pos), false);
                    if (edges is not null && ((x == low.X || x == high.X) && (y == low.Y || y == high.Y) ||
                        x is 57 or 58 && y == 28))
                        edges.Add(new(visual.Map.Value, sx, sy, block, phase, context, texture.GetWidth(),
                            texture.GetInstanceId().ToString(), new(pos)));
                }
            }
            var sprite = _visuals.Sprites[211];
            var rasterSheet = (hd ? sprite.HdDirections! : sprite.Directions)[facing == 1 ? 0 : facing == 3 ? 2 : 1];
            if (!_chartShips.TryGetValue(rasterSheet, out var hull))
            {
                using var image = ExplorationRasterImages.Open(rasterSheet);
                _chartShips[rasterSheet] = hull = ImageTexture.CreateFromImage(image);
            }
            int frame = hull.GetHeight();
            var shipRect = ShipRect();
            var shipPosition = shipRect.Position;
            var contact = shipRect.GetCenter() + ContactOffset(shipRect.Size.X);
            if (facing == 0) shipRect.Size *= new Vector2(-1, 1);
            _chart.DrawTextureRectRegion(hull, shipRect, new((age / 16 % 2) * frame, 0, frame, frame));
            if (_observeCamera)
            {
                long bytes = _chartTiles.Textures.Concat(_chartShips.Values).Sum(t => (long)t.GetWidth() * t.GetHeight() * 4);
                _texturePeak = Math.Max(bytes, _texturePeak);
                VoyageDraw = new { leg = _voyage.Stage.ToString(), tick = snapshot.Story.SimulationTick,
                    frame = Engine.GetProcessFrames(), map = snapshot.Exploration!.Map.Value, reload = _voyage.SeaReload,
                    area = snapshot.Story.LogicalView?.Area.MinX, coastBlock = _voyage.GransLayout[28, 23] & 1023,
                    mode = _settings.GraphicsMode, viewport = new Point(viewport),
                    origin = new Point(origin), hull = new Point(cell), ship = new Point(shipPosition), facing,
                    shipPixels = frame, shipResource = hull.GetInstanceId().ToString(), edges,
                    textureBytes = bytes, texturePeak = _texturePeak, cellSize = size, coverage = _coverage, landmark = _landmark,
                    localScale = _localScale, localPivot = new Point(_localPivot), localOffset = new Point(_localOffset),
                    localContact = _landmark is null ? null : new Point(_localPivot * _localScale + _localOffset),
                    chartContact = new Point(contact) };
                var cut = (_voyage.Stage, _voyage.SeaReload, _coverage < 1, _voyage.AfterQuake, viewport);
                if (cut != _lastCut && _cuts.Count < 48)
                {
                    _cuts.Add(VoyageDraw);
                    _lastCut = cut;
                }
            }
        }
        catch (Exception e) when (e is InvalidOperationException or ArgumentException or KeyNotFoundException)
        {
            Error = e.Message;
            ReleaseChart();
        }
    }

    private void ReleaseChart()
    {
        if (_chart is not null)
        {
            _owner.VisibilityChanged -= SyncChartVisibility;
            _chart.Draw -= DrawVoyage;
            _chart.Hide();
            _chart.QueueFree();
            _chart = null;
        }
        foreach (var t in _chartShips.Values) t.Dispose();
        _chartShips.Clear();
        _chartTiles.Dispose();
        _chartSnapshot = null;
        VoyageDraw = null;
    }
}
