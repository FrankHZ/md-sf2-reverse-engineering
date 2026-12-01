using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.GodotAdapter.Maps;
using Sf2.Remake.GodotAdapter.UI;
using Sf2.Remake.GodotAdapter.Exploration;

namespace Sf2.Remake.GodotAdapter.Battles;

internal sealed partial class BattleMapViewport : Control
{
    private const int CellSize = WorldViewportLayout.CellSize;
    internal WorldViewportLayout WorldViewport { get; set; } = new();
    private MapId _map = null!;
    private bool _storyCamera;
    internal Action<Rect2>? SubjectChanged { get; set; }
    internal bool CameraSettled => WorldViewport.Settled;
    private readonly Control _board = new() { Name = "Board", MouseFilter = MouseFilterEnum.Ignore };
    private readonly Dictionary<ActorRef, ActorMarker> _markers = [];
    private readonly Dictionary<int, Label> _chests = [];
    private bool _largeText;
    private Theme? _markerTheme;
    private readonly Dictionary<ActorRef, Sprite2D> _sprites = [];
    private readonly Dictionary<ActorRef, int> _spriteIds = [];
    private readonly Dictionary<(int Sprite, int Direction, int Frame, bool Hd), ImageTexture> _textures = [];
    private bool _hd;
    private readonly Dictionary<ImageTexture, object> _resourceSelectors = [];
    // UpdateSpecialSprite alternates 16 and 15 animation counts, one per two VInts.
    private const int KrakenHeadSprite = 254;
    private const int TarosSprite = 255;
    private static bool SpecialSprite(int id) => id is KrakenHeadSprite or TarosSprite;
    private Sprite2D? _specialSprite;
    private readonly List<(NeutralBattleSprite Definition, Sprite2D Sprite)> _neutrals = [];
    private double _specialPoseTime;
    private int SpecialPose => _specialPoseTime * 30 >= 16 ? 1 : 0;
    private BattleMovementState? _movement;
    private BattleVisualState? _battleVisuals;
    private ActorRef PhysicalActor(ActorRef actor) => _battleVisuals is not null && _battleVisuals.Aliases.TryGetValue(actor, out int slot) &&
        _battleVisuals.Visuals.TryGetValue(slot, out var visual) ? visual.Appearance : actor;
    private double _movementElapsed;
    private double _movementProgress;
    private bool _movementDelivered;
    private ExplorationVisuals? _visuals;
    private BattleSceneDefinition? _sceneContent;
    private bool UsesActorMarkers => _sceneContent?.FieldDeath is null || _visuals is null;
    private BattleMovementRangeView _range = null!;
    private BattleActionRangeView _actionRange = null!;
    private BattleInspectionCursor _cursor = null!;
    private CursorRole _cursorRole;
    private enum CursorRole { None, Movement, Target, Inspection }
    private IReadOnlyList<MapPosition> _focus = [];
    private Vector2 _mapSize;
    private readonly MapBlockTextures _mapTextures = new();
    private readonly List<BattlefieldTerrain> _terrain = [];
    private ExplorationMapDefinition? _packedTerrainMap;
    private readonly HashSet<int> _packedLayoutFlags = [];
    private BattleMapRegion? _region;
    private int _builds;
    private MapPosition? _inspectionFocus;
    private Vector2? _inspectionPan;
    internal Rect2 CameraCells => new Rect2((WorldViewport.Origin - (_region is null ? Vector2.Zero :
        new Vector2(_region.Origin.X, _region.Origin.Y) * 24)) / 24, Size / CellSize)
        .Intersection(new(Vector2.Zero, _mapSize / CellSize));
    internal void Inspect(MapPosition? position, bool reveal = true, bool showCursor = true,
        BattleMovementRange? range = null, bool steady = false, bool enemy = false)
    {
        var changed = _inspectionFocus != position;
        if (reveal && changed || position is null) _inspectionPan = null;
        else if (!reveal) _inspectionPan ??= WorldViewport.Origin;
        _inspectionFocus = position;
        if (_cursor is null) return;
        if (position is not null && showCursor)
        {
            if (_cursorRole != CursorRole.Inspection) _actionRange.Clear();
            _range.Steady = steady;
            _range.Present(range, enemy);
            ShowCursor(CursorRole.Inspection, position);
        }
        else ClearDecision();
        if (changed) Frame();
    }

    internal void ClearDecision()
    {
        if (_cursor is null) return;
        _cursorRole = CursorRole.None;
        _cursor.Hide();
        _range.Present(null);
        _actionRange.Clear();
    }

    private void ShowCursor(CursorRole role, MapPosition position)
    {
        _cursorRole = role;
        _cursor.Position = new Vector2(position.X, position.Y) * CellSize;
        _cursor.Show();
    }

    internal bool TryCell(Vector2 screen, out MapPosition cell)
    {
        Vector2 p = _board.GetGlobalTransformWithCanvas().AffineInverse() * screen;
        if (!GetGlobalRect().HasPoint(screen) || p.X < 0 || p.Y < 0 || p.X >= _mapSize.X || p.Y >= _mapSize.Y)
        { cell = new(0, 0); return false; }
        cell = new((int)MathF.Floor(p.X / CellSize), (int)MathF.Floor(p.Y / CellSize));
        return true;
    }
    internal Rect2 CellRect(MapPosition cell) => _board.GetGlobalTransformWithCanvas() *
        new Rect2(new Vector2(cell.X, cell.Y) * CellSize, Vector2.One * CellSize);
    internal bool PanInspection(Vector2 velocity, double delta)
    {
        var before = WorldViewport.Origin;
        _inspectionPan = before + velocity * (float)Math.Min(delta, 0.05) / WorldViewportLayout.PixelScale;
        Frame(); WorldViewport.Advance(0, immediate: true);
        _inspectionPan = WorldViewport.Origin;
        ApplyCamera(_region is null ? Vector2.Zero : new Vector2(_region.Origin.X, _region.Origin.Y) * 24);
        return before != WorldViewport.Origin;
    }
    internal void PreviewAction(BattleActionFootprint? footprint, bool steady)
    { _range.Steady = steady; _actionRange.Present(footprint, steady); }

    public override void _Ready()
    {
        ClipContents = true;
        MouseFilter = MouseFilterEnum.Ignore;
        AddChild(_board);
        Resized += Frame;
        ReadingSize.Follow(this, large =>
        {
            _largeText = large;
            RefreshMarkerTheme();
            foreach (var chest in _chests.Values) SizeChestText(chest);
            foreach (var actor in _markers.Values) actor.SetReadingSize(large && UsesActorMarkers);
        });
    }

    internal void PrepareTerrain(string mode)
    {
        foreach (var layer in _terrain) layer.Prepare(mode == "hd");
        ExplorationRasterImages.PrepareActors(_visuals, mode == "hd");
    }

    internal void SelectTerrain(string mode)
    {
        _hd = mode == "hd";
        _cursor?.SelectGraphics(_hd);
        foreach (var layer in _terrain) layer.SelectMode(mode == "hd");
        foreach (var (neutral, sprite) in _neutrals)
        {
            int facing = neutral.WhirlsInWater ? NeutralFacing : neutral.Facing;
            SetSpriteTexture(sprite, neutral.Sprite, facing switch { 1 => 0, 3 => 2, _ => 1 });
        }
        foreach (var sprite in _sprites.Values.Where(sprite => sprite.Texture is not null))
            SetSpriteTexture(sprite, (int)sprite.GetMeta("mapsprite"),
                (int)sprite.GetMeta("facing") switch { 1 => 0, 3 => 2, _ => 1 }, (int)sprite.GetMeta("walkingFrame"));
    }

    internal void Build(EngineBattleState battle, ScenarioDefinition content, string graphicsMode)
    {
        var definition = battle.Definition;
        foreach (Node child in _board.GetChildren()) { _board.RemoveChild(child); child.QueueFree(); }
        _chests.Clear(); _markers.Clear(); _sprites.Clear(); _spriteIds.Clear(); _terrain.Clear(); _focus = [];
        _neutrals.Clear();
        _packedTerrainMap = null;
        _packedLayoutFlags.Clear();
        _boardTime = 0;
        _specialSprite = null; _specialPoseTime = 0;
        _movement = null; _movementElapsed = _movementProgress = 0; _movementDelivered = false;
        ReleaseTextures();
        _builds++;
        _visuals = content.Exploration?.Visuals;
        _sceneContent = content.ScenesFor(definition);
        RefreshMarkerTheme();
        _hd = graphicsMode == "hd";
        PrepareTerrain(graphicsMode);
        _map = definition.SourceMapRegion?.Map ?? definition.Map;
        _storyCamera = false;
        _board.ClipContents = true;
        _mapSize = new(definition.Width * CellSize, definition.Height * CellSize);
        _board.Size = _mapSize;
        _region = definition.SourceMapRegion;
        if (content.PrivateDefinitions is not null && _region is null)
            throw new InvalidOperationException("battlefield-map-region-unavailable");
        if (_region is not null) BuildTerrain(battle, content, graphicsMode == "hd");
        else BuildAuthoredTerrain(definition);
        foreach (var chest in content.PrivateDefinitions is null ? definition.Search?.Chests ?? [] : [])
        {
            var label = new Label { Name = "Chest_" + chest.Flag, Position = new Vector2(chest.Position.X, chest.Position.Y) * CellSize,
                Size = Vector2.One * CellSize, HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore, ZIndex = 1 };
            SizeChestText(label);
            _board.AddChild(label); _chests.Add(chest.Flag, label);
        }
        _range = new BattleMovementRangeView { Name = "MovementRange" };
        _board.AddChild(_range);
        _actionRange = new BattleActionRangeView { Name = "ActionRange" };
        _board.AddChild(_actionRange);
        _inspectionFocus = null; _inspectionPan = null;
        _cursorRole = CursorRole.None;
        _cursor = new BattleInspectionCursor { Name = "CellCursor", Size = Vector2.One * CellSize, ZIndex = 3, Visible = false };
        _board.AddChild(_cursor);
        _cursor.Configure(_sceneContent);
        _cursor.SelectGraphics(_hd);
        foreach (var neutral in _visuals is not null ? _sceneContent?.FieldDeath?.Neutrals ?? [] : [])
        {
            int direction = neutral.Facing switch { 1 => 0, 3 => 2, _ => 1 };
            var sprite = new Sprite2D { Name = "NeutralMapSprite" + _neutrals.Count, Texture = Texture(neutral.Sprite, direction),
                Position = new((neutral.X + 0.5f) * CellSize, (neutral.Y + 0.5f) * CellSize),
                Scale = Vector2.One * (CellSize / 24f),
                RotationDegrees = neutral.LyingLeft ? -90 : 0,
                TextureFilter = TextureFilterEnum.Nearest, FlipH = neutral.Facing == 0, Visible = false, ZIndex = 1 };
            SetSpriteTexture(sprite, neutral.Sprite, direction);
            _board.AddChild(sprite); _neutrals.Add((neutral, sprite));
        }
        foreach (var actor in definition.Deployments)
        {
            var marker = new ActorMarker(_markers.Count + 1) { Name = "Actor_" + actor.Actor.Value };
            marker.SetReadingSize(_largeText && UsesActorMarkers);
            _board.AddChild(marker);
            _markers.Add(actor.Actor, marker);
            if (_sceneContent?.FieldDeath is { } field && _visuals is not null)
            {
                int sprite = actor.Faction == BattleFaction.Ally
                    ? field.AllySprites[actor.Initialization?.AllyPartyMember ?? actor.ProcessingOrder]
                    : field.EnemySprites[actor.Actor];
                if (actor.Faction == BattleFaction.Ally && actor.Definition.Growth is { } growth &&
                    content.Exploration?.Maps.Values.SelectMany(map => map.Population?.AllySprites ?? [])
                        .Where(s => s.Character == actor.Initialization?.AllyPartyMember)
                        .Select(s => s.PromotedSprite(growth.ClassId)).FirstOrDefault(id => id is not null) is { } promoted)
                    sprite = promoted;
                if (sprite != KrakenHeadSprite && !_visuals.Sprites.ContainsKey(sprite)) throw new InvalidOperationException("field-actor-resource-unavailable");
                _spriteIds.Add(actor.Actor, sprite);
                var image = new Sprite2D { Name = "MapSprite_" + actor.Actor.Value, TextureFilter = TextureFilterEnum.Nearest,
                    Scale = Vector2.One * (CellSize / 24f), ZIndex = 1 };
                _board.AddChild(image); _sprites.Add(actor.Actor, image);
                if (SpecialSprite(sprite)) _specialSprite = image;
            }
        }
    }

    private void RefreshMarkerTheme() =>
        _board.Theme = _largeText && UsesActorMarkers ? _markerTheme ??= StoryTheme.Create() : null;

    private void SizeChestText(Label label) =>
        label.AddThemeFontSizeOverride("font_size", _largeText ? StoryTheme.LargeBodySize : 20);

    private void BuildTerrain(EngineBattleState battle, ScenarioDefinition content, bool hd)
    {
        var definition = battle.Definition;
        var region = _region!;
        if (content.Exploration is not { } exploration || _visuals is null ||
            !exploration.Maps.TryGetValue(region.Map, out var map) || !_visuals.Maps.TryGetValue(region.Map, out var visual))
            throw new InvalidOperationException("battlefield-map-resource-unavailable");
        if (region.Origin.X + definition.Width > 64 || region.Origin.Y + definition.Height > 64)
            throw new InvalidOperationException("battlefield-map-region-bounds");
        var area = map.Traversal.SelectActiveArea(region.Origin)
            ?? throw new InvalidOperationException("battlefield-map-area-unavailable");
        var offset = map.OverlayOffsets[area.OneBasedRecordOrdinal - 1];
        var view = map.ViewAreas.ElementAtOrDefault(area.OneBasedRecordOrdinal - 1);
        var verticalRear = WorldViewportLayout.PackedVerticalRear(view);
        bool followsTarget = view is { Layer: not 0, AutoscrollBX: 128, AutoscrollBY: 128 };
        if (view is not null && (view.ParallaxAX != 256 || view.ParallaxAY != 256 ||
            view.AutoscrollAX != 0 || view.AutoscrollAY != 0 || verticalRear is null &&
            (view.ParallaxBX is not (128 or 192 or 256) || view.ParallaxBY is not (128 or 192 or 256) ||
                (view.Layer == 0 || followsTarget) && (view.ParallaxBX != 256 || view.ParallaxBY != 256) ||
                !followsTarget && (view.AutoscrollBX != 0 || view.AutoscrollBY != 0))))
            throw new InvalidOperationException("battlefield-map-plane-motion-unsupported");
        if (verticalRear is not null)
            _packedTerrainMap = map;
        // A shared plane uses the encounter crop for both priority passes.
        // Only separate planes use the layer type to assign the main and packed starts.
        var main = new Vector2I(region.Origin.X, region.Origin.Y);
        bool separatePlanes = offset.X != 0 || offset.Y != 0;
        bool mainOnForeground = separatePlanes && view is { Layer: not 0 };
        var background = mainOnForeground ? new Vector2I(view!.BackgroundX, view.BackgroundY) : main;
        var foreground = mainOnForeground ? main : view is null
            ? main + new Vector2I(offset.X, offset.Y)
            : new Vector2I(view.ForegroundX, view.ForegroundY);

        var foregroundLayout = map.Layout;
        if (separatePlanes && !mainOnForeground && view is not null && map.LayoutEvents is { } events &&
            battle.Actors.FirstOrDefault(actor => actor.Deployment.Initialization?.AllyPartyMember == 0)?.Position is { } leader)
        {
            var roof = MapBlockCopyActionReducer.ActivateOnLoad(map.Layout, MapBlockCopyLifecycleState.Inactive,
                new(false, false), (leader.X + foreground.X) * 384, (leader.Y + foreground.Y) * 384, events.Roofs);
            foregroundLayout = roof?.Layout ?? map.Layout;
        }
        foreach (bool high in new[] { false, true })
        {
            Add(background, map.Layout, false, high);
            if (separatePlanes) Add(foreground, foregroundLayout, true, high);
        }
        void Add(Vector2I sourceOrigin, WorkingMapLayout layout, bool overlay, bool high)
        {
            var layer = new BattlefieldTerrain();
            bool rearPlane = separatePlanes && !overlay;
            try
            {
                layer.Configure(map, visual, region, layout, _mapTextures, definition.Width, definition.Height,
                    CellSize, sourceOrigin, overlay, high, rearPlane && followsTarget, hd, rearPlane ? verticalRear : null);
            }
            catch { layer.Free(); throw; }
            if (rearPlane && view is not null)
                layer.CameraShift = new(1f - view.ParallaxBX / 256f, verticalRear is null ? 1f - view.ParallaxBY / 256f : 1f);
            _board.AddChild(layer); _terrain.Add(layer);
        }
    }

    private void BuildAuthoredTerrain(BattleDefinition definition)
    {
        for (int y = 0; y < definition.Height; y++)
            for (int x = 0; x < definition.Width; x++)
            {
                var surface = definition.Terrain[y * 48 + x].Surface;
                _board.AddChild(new ColorRect { Position = new(x * CellSize, y * CellSize), Size = new(CellSize - 2, CellSize - 2),
                    Color = surface == TerrainSurface.Barrier ? new(0.12f, 0.14f, 0.18f) : surface == TerrainSurface.Brush ? new(0.19f, 0.34f, 0.24f) : new(0.25f, 0.29f, 0.35f),
                    MouseFilter = MouseFilterEnum.Ignore });
            }
    }

    internal void PresentAppearance(BattleRoundState round, EngineBattleState battle, float progress, bool reducedMotion)
    {
        foreach (var pending in round.Appearances.Skip(round.Cursor + 1))
        { _markers[pending].Hide(); if (_sprites.TryGetValue(pending, out var sprite)) sprite.Hide(); }
        if (round.Actor is not { } actor) return;
        var marker = _markers[actor];
        marker.PivotOffset = marker.Size / 2;
        marker.Rotation = reducedMotion ? 0 : Mathf.Tau * 2 * progress;
        marker.Modulate = new Color(Colors.LightCoral, progress);
        _focus = [battle.GetActor(actor).Position!]; Frame();
    }

    private double _boardTime;
    private int NeutralFacing => (int)((_boardTime % (40.0 / 60)) * 6);
    public override void _Process(double delta)
    {
        if (!IsVisibleInTree()) return;
        _boardTime += delta;
        long tick = (long)Math.Floor(_boardTime * 60 + 1e-8);
        foreach (var layer in _terrain) layer.PresentTime(tick);
        int facing = NeutralFacing;
        foreach (var (neutral, sprite) in _neutrals)
            if (sprite.Visible && neutral.WhirlsInWater)
            {
                SetSpriteTexture(sprite, neutral.Sprite, facing switch { 1 => 0, 3 => 2, _ => 1 });
                sprite.FlipH = facing == 0;
            }
    }

    private void ReleaseTextures()
    {
        foreach (var texture in _textures.Values) texture.Dispose();
        _textures.Clear(); _resourceSelectors.Clear();
        _mapTextures.Dispose();
    }

    public override void _Notification(int what)
    {
        if (what == NotificationPredelete) ReleaseTextures();
    }

    internal void Present(BattlePresentation projection, SessionSnapshot current, bool movementFocus, ActorRef? candidate)
    {
        foreach (var (neutral, sprite) in _neutrals)
            sprite.Visible = !current.Story.Flags.Contains(neutral.CompletedFlag);
        if (_packedTerrainMap is { } map)
        {
            var flags = current.Story.Flags;
            var relevant = (map.LayoutEvents?.Flags.Select(row => row.Flag) ?? [])
                .Concat(map.Search?.Chests.Select(row => row.Flag) ?? []).Where(flags.Contains);
            if (!_packedLayoutFlags.SetEquals(relevant))
            {
                _packedLayoutFlags.Clear();
                _packedLayoutFlags.UnionWith(relevant);
                var layout = FieldLayout.Load(map, flags);
                foreach (var layer in _terrain) layer.PresentLayout(layout);
            }
        }
        else if (current.Battle.Definition.Search is not null)
            foreach (var layer in _terrain) layer.PresentChests(current.Story.Flags);
        foreach (var chest in _chests)
        {
            bool opened = current.Story.Flags.Contains(chest.Key);
            chest.Value.Text = Localization.GameText.Get(opened ? "battle.chest-open" : "battle.chest-closed");
            chest.Value.Modulate = opened ? Colors.LightGray : Colors.Gold;
        }
        ClearDecision();
        if (movementFocus && projection.MovementRange is { } range)
            _range.Present(range, enemy: !current.Battle.GetActor(range.Actor).IsAlly);
        _battleVisuals = current.Battle.Visuals;
        if (_movement?.Token != projection.Movement?.Token)
        { _movementElapsed = _movementProgress = 0; _movementDelivered = false; }
        _movement = projection.Movement;
        foreach (var marker in _markers.Values) marker.Visible = false;
        foreach (var sprite in _sprites.Values) sprite.Hide();
        foreach (var actor in projection.Markers)
        {
            var physical = PhysicalActor(actor.Actor);
            var node = _markers[physical];
            node.SetMeta("logicalActor", actor.Actor.Value);
            node.SetMeta("physicalAppearance", physical.Value);
            node.Visible = true; node.Rotation = 0;
            node.Position = new(actor.Position.X * CellSize + 2, actor.Position.Y * CellSize + 4);
            int? shownFacing = current.BattleFieldScene is null && _battleVisuals is not null && _battleVisuals.Aliases.TryGetValue(actor.Actor, out int slot) &&
                _battleVisuals.Visuals.TryGetValue(slot, out var visual) ? visual.Facing : actor.Facing;
            node.PresentText(actor.Text, shownFacing);
            node.Modulate = actor.Ally ? Colors.LightSkyBlue : Colors.LightCoral;
            if (movementFocus && actor.Actor == current.Selection?.Actor)
                ShowCursor(CursorRole.Movement, actor.Position);
            else if (actor.Actor == candidate)
                ShowCursor(CursorRole.Target, actor.Position);
            if (_sprites.TryGetValue(physical, out var sprite))
            {
                node.Hide(); sprite.Show();
                sprite.Position = new((actor.Position.X + 0.5f) * CellSize, (actor.Position.Y + 0.5f) * CellSize);
                int id = actor.DeathEffect ? 63 : _spriteIds[physical];
                int facing = shownFacing ?? (int)sprite.GetMeta("facing", 3);
                int direction = facing switch { 1 => 0, 3 => 2, _ => 1 };
                int frame = SpecialSprite(id) ? SpecialPose : 0;
                SetSpriteTexture(sprite, id, direction, frame);
                sprite.FlipH = !SpecialSprite(id) && facing == 0;
                sprite.Modulate = Colors.White;
                sprite.SetMeta("mapsprite", id); sprite.SetMeta("facing", facing); sprite.SetMeta("walkingFrame", frame);
            }
        }
        // A dead converted ally can still be the source camera/text subject. Preserve
        // the existing physical slot throughout the scene, without a gameplay revival.
        if (current.BattleRound is { Program: true } && _battleVisuals is not null)
            foreach (var visual in _battleVisuals.Visuals.Values)
                if (_markers.TryGetValue(visual.Appearance, out var retained) && !retained.Visible)
                {
                    retained.Visible = true; retained.Position = new(visual.Position.X * CellSize + 2, visual.Position.Y * CellSize + 4);
                    retained.PresentText(visual.Appearance.Value, visual.Facing); retained.Modulate = Colors.LightCoral;
                    retained.SetMeta("physicalAppearance", visual.Appearance.Value);
                }
        _storyCamera = false;
        var target = candidate;
        var targetMarker = target is null ? null : projection.Markers.FirstOrDefault(marker => marker.Actor == target);
        _focus = projection.Movement is { } moving ? [moving.To] :
            targetMarker is not null && current.Selection?.Stage is BattleSelectionStage.TargetChoice or BattleSelectionStage.CommitReady
                ? [targetMarker.Position] : current.Selection is { } selection ? [selection.Preview.Destination] : projection.Focus;
        ProjectMovement();
        Frame();
    }

    internal void PresentStoryCamera(SessionSnapshot current)
    {
        var position = current.Story.CameraEntitySlot is { } slot && current.Battle.Visuals is { } visuals &&
            visuals.Visuals.TryGetValue(slot, out var visual) ? visual.Position : current.Story.CameraTarget;
        if (position is null) return;
        _storyCamera = true; _focus = [position]; Frame(); QueueRedraw();
    }

    internal CompletePresentation? ConsumeMovement(double delta, bool reduced)
    {
        if (_movement is not { } movement || _movementDelivered) return null;
        _movementElapsed += delta;
        // Delivery duration is modern presentation, not a VInt/RNG opportunity count.
        _movementProgress = Math.Min(1, _movementElapsed / (reduced ? 0.10 : 0.20));
        ProjectMovement();
        if (_movementProgress < 1) return null;
        _movementDelivered = true;
        return new(movement.Token, movement.CompletionKind);
    }

    private void ProjectMovement()
    {
        if (_movement is not { } movement) return;
        var from = new Vector2(movement.From.X, movement.From.Y);
        var to = new Vector2(movement.To.X, movement.To.Y);
        var position = from.Lerp(to, (float)_movementProgress) * CellSize;
        if (_cursorRole == CursorRole.Movement && movement.Purpose is BattleMovementPurpose.Player or BattleMovementPurpose.Return)
            _cursor.Position = position;
        var physical = PhysicalActor(movement.Actor);
        _markers[physical].Position = position + new Vector2(2, 4);
        if (_sprites.TryGetValue(physical, out var sprite))
        {
            int direction = movement.Facing switch { 1 => 0, 3 => 2, _ => 1 };
            int frame = _movementProgress is > 0 and < 1 ? (int)(_movementProgress * 4) % 2 : 0;
            sprite.Position = position + Vector2.One * (CellSize / 2f);
            if (SpecialSprite(_spriteIds[physical])) frame = SpecialPose;
            SetSpriteTexture(sprite, _spriteIds[physical], direction, frame);
            sprite.FlipH = !SpecialSprite(_spriteIds[physical]) && movement.Facing == 0;
            sprite.SetMeta("facing", movement.Facing); sprite.SetMeta("walkingFrame", frame);
        }
    }

    internal object? ObserveMovement() => _movement is not { } movement ? null : new
    {
        actor = movement.Actor.Value, purpose = movement.Purpose.ToString(), token = movement.Token.Value,
        segment = movement.Segment, from = movement.From, to = movement.To, facing = movement.Facing,
        progress = _movementProgress, delivered = _movementDelivered, path = movement.Path,
    };

    internal MemberPortrait? RosterPortrait(ActorRef actor, bool hd) =>
        _spriteIds.TryGetValue(actor, out int sprite)
            ? MemberPortrait.ForSprite(_visuals, sprite, hd)
            : null;

    private ImageTexture Texture(int sprite, int direction, int walkingFrame = 0)
    {
        if (SpecialSprite(sprite)) direction = 0; // Both special poses are direction-independent.
        var exit = sprite == 63 ? _sceneContent!.FieldDeath!.ExitFrames : null;
        var variant = sprite is 63 or KrakenHeadSprite ? null : _visuals?.Sprites[sprite].HdDirections;
        bool hd = _hd && (exit is not null ? BattleSceneRaster.HasHdGroup(_sceneContent!, exit) : variant is not null);
        var key = (sprite, direction, walkingFrame, hd);
        if (_textures.TryGetValue(key, out var texture)) return texture;
        var raster = sprite == KrakenHeadSprite ? _sceneContent!.Rasters["field-kraken-head/frame" + walkingFrame]
            : exit is not null ? (hd ? _sceneContent!.HdRasters! : _sceneContent!.Rasters)[exit[direction]]
            : (hd ? variant! : _visuals!.Sprites[sprite].Directions)[direction];
        using var sheet = ExplorationRasterImages.Open(raster);
        // Death and idle poses use frame0; movement consumes both admitted halves.
        if (sprite == KrakenHeadSprite)
        {
            sheet.Resize(48, 48, Image.Interpolation.Nearest);
            texture = ImageTexture.CreateFromImage(sheet);
        }
        else
        {
            int size = sheet.GetHeight();
            using var frame = sheet.GetRegion(new Rect2I(walkingFrame * size, 0, size, size));
            texture = ImageTexture.CreateFromImage(frame);
        }
        _textures[key] = texture;
        _resourceSelectors[texture] = new { sprite, direction, frame = walkingFrame, hd,
            raster = sprite == KrakenHeadSprite ? "field-kraken-head/frame" + walkingFrame : exit?[direction] };
        return texture;
    }

    private void SetSpriteTexture(Sprite2D node, int sprite, int direction, int frame = 0)
    {
        node.Texture = Texture(sprite, direction, frame);
        int logicalSize = SpecialSprite(sprite) ? 48 : sprite == 63 ? 24 : _visuals!.Sprites[sprite].Directions[0].Height;
        float density = node.Texture.GetWidth() / (float)logicalSize;
        node.Scale = Vector2.One * (CellSize / 24f / density);
        node.Offset = SpecialSprite(sprite) ? new Vector2(0, -24 * density) : Vector2.Zero;
    }

    // The view is reparented during exploration/battle handoff. Cached resources
    // must outlive ExitTree; ref-counted textures are released with this owner.

    private void Frame()
    {
        if (_mapSize == Vector2.Zero || Size.X <= 0 || Size.Y <= 0) return;
        Vector2 offset = _region is null ? Vector2.Zero : new Vector2(_region.Origin.X, _region.Origin.Y) * 24;
        var positions = _inspectionFocus is { } inspecting ? new[] { inspecting } : _focus;
        var focus = positions.Count == 0 ? _mapSize / (2 * WorldViewportLayout.PixelScale)
            : new Vector2(positions[^1].X + 0.5f, positions[^1].Y + 0.5f) * 24;
        if (positions.Count > 0)
            foreach (var layer in _terrain) layer.Follow(positions[^1]);
        if (_inspectionFocus is not null && _inspectionPan is { } pan)
            focus = pan - offset + Size / (2 * WorldViewportLayout.PixelScale) - new Vector2(0, 24);
        WorldViewport.Focus(_map, new(offset, _mapSize / WorldViewportLayout.PixelScale), offset + focus, Size,
            _storyCamera || _inspectionFocus is not null && _inspectionPan is not null);
        ApplyCamera(offset);
    }

    private void ApplyCamera(Vector2 offset)
    {
        _board.Scale = Vector2.One;
        _board.Position = (offset - WorldViewport.Origin) * WorldViewportLayout.PixelScale;
        foreach (var layer in _terrain)
            layer.SetCamera(WorldViewport.Origin - offset);
        var subject = _inspectionFocus ?? _focus.LastOrDefault();
        SubjectChanged?.Invoke(_cursorRole == CursorRole.Movement ? _cursor.GetGlobalRect() :
            subject is null ? default : CellRect(subject));
    }

    // BattleSessionView owns the one gameplay budget; inspection supplies real time.
    internal void AdvanceCamera(double delta)
    {
        if (!IsVisibleInTree() || _mapSize == Vector2.Zero) return;
        if (_specialSprite is { Visible: true } head && SpecialSprite((int)head.GetMeta("mapsprite", -1)))
        {
            _specialPoseTime = (_specialPoseTime + delta) % (31.0 / 30);
            SetSpriteTexture(head, (int)head.GetMeta("mapsprite"), 0, SpecialPose);
            head.SetMeta("walkingFrame", SpecialPose);
        }
        Frame();
        WorldViewport.Advance(delta);
        ApplyCamera(_region is null ? Vector2.Zero : new Vector2(_region.Origin.X, _region.Origin.Y) * 24);
    }

    internal IReadOnlyList<MapPosition> CameraFocus => _inspectionFocus is { } position ? [position] : _focus;
    internal int BoardChildren => _board.GetChildCount();
    public string ReadTerrainJson() => System.Text.Json.JsonSerializer.Serialize(new
    {
        region = _region, builds = _builds, textures = _mapTextures.Count, cellSize = CellSize,
        cameraX = WorldViewport.Origin.X, cameraY = WorldViewport.Origin.Y, settled = CameraSettled, pixelScale = WorldViewportLayout.PixelScale,
        legalScreen = Rectangle(WorldViewport.Screen),
        board = Rectangle(new Rect2(_board.Position, _board.Size)), scale = _board.Scale.X,
        viewport = Rectangle(GetGlobalRect()), clip = ClipContents,
        visibleLocal = Rectangle(new Rect2(-_board.Position / _board.Scale, Size / _board.Scale).Intersection(new(Vector2.Zero, _mapSize))),
        layers = _terrain.Select(layer => layer.Observe()).ToArray(),
        children = _board.GetChildren().Select(child => new { name = child.Name.ToString(), id = child.GetInstanceId().ToString(), z = (child as CanvasItem)?.ZIndex }),
        actors = _sprites.Select(pair => new { id = pair.Key.Value, x = pair.Value.Position.X, y = pair.Value.Position.Y,
            z = pair.Value.ZIndex, texture = pair.Value.Texture?.GetInstanceId().ToString(),
            validTexture = pair.Value.Texture is not null && GodotObject.IsInstanceValid(pair.Value.Texture),
            visible = pair.Value.IsVisibleInTree(), scale = pair.Value.Scale.X,
            outputWidth = (pair.Value.Texture?.GetWidth() ?? 0) * pair.Value.Scale.X,
            outputHeight = (pair.Value.Texture?.GetHeight() ?? 0) * pair.Value.Scale.Y }),
        cellCursor = _cursor.Observe(),
        cursorRole = _cursorRole.ToString(),
        movementRange = _range.Observe(),
        actionRange = _actionRange.Observe(),
    });
    internal int PreviewCount => _cursorRole == CursorRole.Movement && _cursor.IsVisibleInTree() ? 1 : 0;
    internal float Zoom => _board.Scale.X;
    internal object? PreviewRectangle => PreviewCount > 0 ? Rectangle(_cursor.GetGlobalRect()) : null;
    internal bool PreviewInsideMap => PreviewCount > 0 && GetGlobalRect().Encloses(_cursor.GetGlobalRect());
    internal IEnumerable<object> ObserveActors(IEnumerable<BattleActorState> actors) => actors.Select(a =>
    {
        var physical = PhysicalActor(a.Actor);
        var node = _markers[physical];
        return new { id = a.Actor.Value, physicalAppearance = physical.Value, control = a.Control.ToString(), facing = a.Facing, hp = a.Hp, mp = a.Mp, exp = a.Exp, kills = a.Kills, defeats = a.Defeats, x = a.Position?.X, y = a.Position?.Y,
            initialized = a.Initialized, maxHp = a.MaxHp, maxMp = a.MaxMp, level = a.Level, defense = a.Defense, agility = a.Agility, extraRoundAction = a.ExtraRoundAction, move = a.Move,
            learned = a.Spells, leader = a.Definition.Physical?.Leader == true,
            attack = a.Attack, sourceAttack = a.Definition.Attack, mover = a.Definition.Mover.ToString(),
            status = a.Status, activationWord = a.ActivationWord, aiMemory = a.AiMemory, lastTarget = a.LastTarget?.Value,
            anchorX = a.Deployment.Position?.X, anchorY = a.Deployment.Position?.Y,
            primaryOrder = a.Deployment.Initialization?.PrimaryOrder, secondaryOrder = a.Deployment.Initialization?.SecondaryOrder,
            commandset = a.Deployment.Initialization?.AiCommandset,
            items = a.SourceLoadout?.Items, spells = a.SourceLoadout?.Spells,
            nodeX = node.Position.X, nodeY = node.Position.Y, nodeRotation = node.Rotation, nodeAlpha = node.Modulate.A, nodeColor = node.Modulate.ToHtml(), visible = _sprites.TryGetValue(physical, out var image) ? image.Visible : node.Visible, text = node.Text,
            sprite = _sprites.TryGetValue(physical, out var sprite) ? new { visible = sprite.Visible, resource = (int)sprite.GetMeta("mapsprite", -1),
                resourceSelector = sprite.Texture is ImageTexture bound && _resourceSelectors.TryGetValue(bound, out var selector)
                    ? selector : null,
                texturePresent = sprite.Texture is not null, visibleInTree = sprite.IsVisibleInTree(), modulate = sprite.Modulate.ToHtml(),
                facing = (int)sprite.GetMeta("facing", -1), walkingFrame = (int)sprite.GetMeta("walkingFrame", 0), flipH = sprite.FlipH, x = sprite.Position.X, y = sprite.Position.Y,
                width = sprite.Texture?.GetWidth(), height = sprite.Texture?.GetHeight() } : null,
            markerDrawnFacing = node.DrawnFacing,
            globalRect = Rectangle(node.GetGlobalRect()), insideMap = GetGlobalRect().Encloses(node.GetGlobalRect()) };
    });
    internal static object Rectangle(Rect2 rect) => new
    { x = rect.Position.X, y = rect.Position.Y, width = rect.Size.X, height = rect.Size.Y };

    // Keep the numbered identity and heading in the actor's cell. Inspection owns full names and vitals.
    private sealed partial class ActorMarker : Label
    {
        private readonly string _number;
        private string _detail = "";
        private int? _facing;
        private bool _large;
        internal int? DrawnFacing { get; private set; }

        internal ActorMarker(int number)
        {
            _number = number.ToString(System.Globalization.CultureInfo.InvariantCulture);
            Size = new(CellSize - 8, CellSize - 16);
            MouseFilter = MouseFilterEnum.Ignore;
            ZIndex = 1;
        }

        internal void SetReadingSize(bool large)
        {
            _large = large;
            AddThemeFontSizeOverride("font_size", large ? StoryTheme.LargeBodySize : 24);
            HorizontalAlignment = large ? HorizontalAlignment.Center : HorizontalAlignment.Left;
            ClipText = !large;
            RefreshText();
        }

        internal void PresentText(string detail, int? facing)
        {
            _detail = detail;
            _facing = facing;
            RefreshText();
        }

        private void RefreshText()
        {
            Text = _large ? _number : _detail + (_facing switch
            { 0 => " >", 1 => " ^", 2 => " <", 3 => " v", _ => "" });
            QueueRedraw();
        }

        public override void _Draw()
        {
            DrawnFacing = null;
            if (!_large || _facing is null) return;
            Vector2 direction = _facing switch
            { 0 => Vector2.Right, 1 => Vector2.Up, 2 => Vector2.Left, _ => Vector2.Down };
            Vector2 center = new(Size.X / 2, CellSize - 28);
            Vector2 tail = center - direction * 7;
            Vector2 side = direction.Orthogonal() * 7;
            DrawColoredPolygon([center + direction * 7, tail + side, tail - side], Colors.White);
            DrawnFacing = _facing;
        }
    }
}
