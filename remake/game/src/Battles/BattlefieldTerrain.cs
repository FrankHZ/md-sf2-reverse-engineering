using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.GodotAdapter.Maps;

namespace Sf2.Remake.GodotAdapter.Battles;

// One retained tile-priority pass. The board applies the same transform to terrain,
// actors and previews; this node only translates source cells into local battle cells.
internal sealed partial class BattlefieldTerrain : Node2D
{
    private ExplorationMapDefinition _map = null!;
    private ExplorationMapVisual _visual = null!;
    private BattleMapRegion _region = null!;
    private bool _mainPlane;
    private bool _hd;
    private WorkingMapLayout _layout = null!;
    private MapBlockTextures _textures = null!;
    private Vector2I _sourceOrigin;
    private int _width, _height, _cellSize;
    private bool _high, _overlay, _followsTarget;
    private IReadOnlyList<int> _flags = [];
    internal Vector2 CameraShift { get; set; }
    private Rect2I? _verticalRear;
    private Vector2 _camera;
    private int _rearRow;
    private float _rearSubCell;
    private MapPosition _target = new(0, 0);
    private Node2D? _animated;
    private readonly List<Vector2I> _movingCells = [];
    private int _phase = -1;
    private int _draws, _animatedDraws;
    private object? _animatedFirst, _animatedContext;
    private long _drawSequence;
    private object? _first, _firstContext;

    internal void Configure(ExplorationMapDefinition map, ExplorationMapVisual visual, BattleMapRegion region, WorkingMapLayout layout,
        MapBlockTextures textures, int width, int height, int cellSize, Vector2I sourceOrigin, bool mainPlane, bool overlay, bool high, bool followsTarget,
        bool hd, Rect2I? verticalRear = null)
    {
        _map = map; _visual = visual; _region = region; _mainPlane = mainPlane; _layout = layout; _textures = textures;
        _width = width; _height = height; _cellSize = cellSize;
        _sourceOrigin = sourceOrigin; _overlay = overlay; _high = high; _followsTarget = followsTarget;
        _verticalRear = verticalRear;
        Name = (overlay ? "Foreground" : "Background") + (high ? "High" : "Low");
        ZIndex = high ? 2 : 0;
        TextureFilter = TextureFilterEnum.Nearest;
        _hd = hd;
        textures.PrepareAnimation(visual.TileAnimation);
        if (visual.TileAnimation is not null)
        {
            _animated = new Node2D { Name = "AnimatedTiles" };
            _animated.Draw += DrawAnimated;
            AddChild(_animated);
        }
        Prepare(hd);
        QueueRedraw();
    }

    internal void Prepare(bool hd)
    {
        if (hd) _textures.PrepareHd(_visual);
        // Decode before the host reports successful attachment. Missing blocks or
        // atlas bytes must reach its visible adapter failure, not a draw callback.
        for (int y = 0; y < (_verticalRear?.Size.Y ?? _height); y++)
            for (int x = 0; x < _width; x++)
            {
                var (sx, sy) = SourceCell(x, y);
                if (sx is < 0 or >= 64 || sy is < 0 or >= 64) continue;
                int block = _layout[sx, sy] & 0x3FF;
                if (!_overlay || block != 0) TextureAt(sx, sy, block, hd, out _);
            }
    }

    private ImageTexture TextureAt(int x, int y, int block, bool hd, out bool contextual)
    {
        var variant = MapBlockTextures.Variant(_visual, hd, _layout, x, y, Bounds, _phase, out contextual);
        return _textures.Block(_visual, block, variant);
    }

    private Rect2I Bounds => _verticalRear ?? new(_sourceOrigin, _followsTarget ? new(19, 19) : new(_width, _height));

    internal void SetCamera(Vector2 origin, Rect2 screen)
    {
        _camera = origin * CameraShift * WorldViewportLayout.PixelScale;
        if (_verticalRear is { } rear)
        {
            // Convert the translated strip to its source-space origin at viewport x=0.
            int first = _sourceOrigin.X;
            int columns = Math.Min(_width, rear.End.X - first);
            float sourceX = first * WorldViewportLayout.SourceCell + origin.X - _camera.X / WorldViewportLayout.PixelScale;
            float fittedX = WorldViewportLayout.FitPackedRearX(sourceX, screen, first, columns);
            _camera.X += (sourceX - fittedX) * WorldViewportLayout.PixelScale;
        }
        UpdatePosition();
    }

    private void UpdatePosition() => Position = _camera - new Vector2(0, _rearSubCell);

    internal void PresentTime(long tick)
    {
        if (_verticalRear is { } rear)
        {
            const int unitsPerCell = WorldViewportLayout.SourceCell * 16;
            int step = (int)(tick % (rear.Size.Y * unitsPerCell));
            int row = step / unitsPerCell;
            if (row != _rearRow)
            {
                _rearRow = row;
                QueueRedraw();
            }
            _rearSubCell = (step % unitsPerCell) * (WorldViewportLayout.PixelScale / 16f);
            UpdatePosition();
        }
        int phase = _visual.TileAnimation?.PhaseAt(tick) ?? -1;
        if (phase == _phase) return;
        _phase = phase;
        if (_movingCells.Count > 0) _animated!.QueueRedraw();
    }

    internal void SelectMode(bool hd)
    {
        if (_hd == hd) return;
        _hd = hd;
        QueueRedraw();
    }

    internal void PresentLayout(WorkingMapLayout layout)
    {
        _layout = layout;
        Prepare(_hd);
        QueueRedraw();
    }

    internal void PresentChestFlags(IReadOnlyList<int> flags) => _flags = flags;

    internal void Follow(MapPosition target)
    {
        if (!_followsTarget || target == _target) return;
        _target = target;
        QueueRedraw();
    }

    private (int X, int Y) SourceCell(int x, int y)
    {
        // Target-following planes store their aperture around secondary cell (9,9).
        // Extend its opaque edge over the larger presentation viewport.
        if (_followsTarget) return (_sourceOrigin.X + Math.Clamp(9 + x - _target.X, 0, 18),
            _sourceOrigin.Y + Math.Clamp(9 + y - _target.Y, 0, 18));
        if (_verticalRear is { } rear) return WorldViewportLayout.SampleCell(_sourceOrigin.X + x,
            _sourceOrigin.Y + y + _rearRow, new(0, 0), null, rear);
        return (_sourceOrigin.X + x, _sourceOrigin.Y + y);
    }

    public override void _Draw()
    {
        _draws = 0; _first = _firstContext = null; _drawSequence++;
        _movingCells.Clear();
        // The next row remains partially visible while the strip moves one cell.
        for (int y = 0; y < _height + (_verticalRear is null ? 0 : 1); y++)
            for (int x = 0; x < _width; x++)
            {
                var (sx, sy) = SourceCell(x, y);
                if (sx is < 0 or >= 64 || sy is < 0 or >= 64) continue;
                int block = _layout[sx, sy] & 1023;
                if (_overlay && block == 0) continue;
                if (_visual.TileAnimation is { } table)
                {
                    var key = _hd ? MapBlockTextures.Neighborhood(_layout, sx, sy, Bounds) : default;
                    if (table.Phases.Any(p => p.Blocks.ContainsKey(block) || _hd && p.Contexts.ContainsKey(key)))
                    {
                        _movingCells.Add(new(x, y));
                        continue;
                    }
                }
                DrawCell(this, x, y, sx, sy, block, ref _draws, ref _first, ref _firstContext);
            }
        _animated?.QueueRedraw();
    }

    private void DrawAnimated()
    {
        _animatedDraws = 0;
        _animatedFirst = _animatedContext = null;
        foreach (var cell in _movingCells)
        {
            var (sx, sy) = SourceCell(cell.X, cell.Y);
            DrawCell(_animated!, cell.X, cell.Y, sx, sy, _layout[sx, sy] & 1023,
                ref _animatedDraws, ref _animatedFirst, ref _animatedContext);
        }
    }

    private void DrawCell(Node2D canvas, int x, int y, int sourceX, int sourceY, int block,
        ref int draws, ref object? first, ref object? firstContext)
    {
        float scale = _cellSize / 24f;
        var texture = TextureAt(sourceX, sourceY, block, _hd, out bool contextual);
        for (int tile = 0; tile < 9; tile++)
        {
            int word = _visual.Blocks[block][tile];
            if (((word & 0x8000) != 0) != _high) continue;
            var tileOrigin = new Vector2(tile % 3 * 8, tile / 3 * 8);
            var destination = new Rect2(new Vector2(x, y) * _cellSize + tileOrigin * scale, Vector2.One * 8 * scale);
            var source = Exploration.ExplorationRasterImages.TextureRegion(new(tileOrigin, Vector2.One * 8), texture);
            canvas.DrawTextureRectRegion(texture, destination, source);
            draws++;
            if (first is null || contextual && firstContext is null)
            {
                var sample = new { sourceX = sourceX + (_mainPlane ? _region.Origin.X : 0),
                    sourceY = sourceY + (_mainPlane ? _region.Origin.Y : 0), block, tile, word, phase = _phase, texture = texture.GetInstanceId().ToString(),
                    pixels = texture.GetWidth(), contextual, source = BattleMapViewport.Rectangle(source),
                    rect = BattleMapViewport.Rectangle(destination) };
                first ??= sample;
                if (contextual) firstContext ??= sample;
            }
        }
    }

    internal object Observe() => new
    {
        name = Name.ToString(), map = _map.Map.Value, origin = _region.Origin,
        openedChests = (_map.Search?.Chests ?? []).Where(c => _flags.Contains(c.Flag)).Select(c => new { c.Position.X, c.Position.Y, block = _map.Search!.OpenChest & 0x3FF }),
        width = _width, height = _height, offsetX = _mainPlane ? 0 : _sourceOrigin.X - _region.Origin.X, offsetY = _mainPlane ? 0 : _sourceOrigin.Y - _region.Origin.Y,
        positionX = Position.X, positionY = Position.Y, target = _followsTarget ? _target : null, overlay = _overlay, highPriority = _high, z = ZIndex, draws = _draws + _animatedDraws, drawSequence = _drawSequence, first = _first ?? _animatedFirst, firstContext = _firstContext ?? _animatedContext,
        animatedFirst = _animatedFirst, animatedDraws = _animatedDraws, phase = _phase,
        visualMap = _visual.Map.Value, atlasWidth = _visual.Atlas.Width, atlasHeight = _visual.Atlas.Height,
        atlasScale = _visual.Scale, blocks = _visual.Blocks.Count,
    };
}
