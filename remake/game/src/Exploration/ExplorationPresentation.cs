using Godot;
using Sf2.Remake.GodotAdapter.Maps;
using Sf2.Remake.GodotAdapter.Observation;
using Sf2.Remake.GodotAdapter.Audio;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal sealed partial class ExplorationPresentation : IDisposable
{
    private readonly Control _owner;
    private readonly ExplorationPaletteView _palette;
    private IReadOnlyDictionary<int, string> _spriteGraphics = new Dictionary<int, string>();
    private MapId? _terrainMap;
    private WorkingMapLayout? _editedWorking, _editedField;

    private WorkingMapLayout PlaneLayout(WorkingMapLayout working, BattleSceneMapCopy? copy, bool usesField)
    {
        if (copy is null || !usesField || working.BlankBlockZero) return working;
        if (working == copy.Installed) return copy.Field;
        // Layouts are immutable. Recompose once per script mutation, across both priority passes.
        if (_editedWorking != working)
        {
            _editedField = copy.FieldWithSceneEdits(working);
            _editedWorking = working;
        }
        return _editedField!;
    }
    private long _terrainStart;
    private int _terrainPhase = -1;
    internal void ResetTerrainPhase(long tick) => _terrainStart = tick;
    internal void PrepareGraphicsRasters(MapId map, string mode)
    {
        if (_visuals is null) return;
        if (mode == "hd" && _visuals.Maps.TryGetValue(map, out var visual)) _mapTextures.PrepareHd(visual);
        ExplorationRasterImages.PrepareActors(_visuals, mode == "hd");
    }
    private bool Painted(MapId map) => _mapTextures.SupportsHdPalette && _settings.GraphicsMode == "hd" &&
        _visuals?.Maps.GetValueOrDefault(map)?.HdBlocks is not null;
    private bool UsesLogicalCamera(MapId map, LogicalView? view) => view is not null &&
        (view.TargetSlot is null || _visuals?.Maps.GetValueOrDefault(map)?.ScenePalette is not null);

    private (MapId Map, LogicalView View)? _openingBlackFrame;

    private LogicalView? OpeningFadeView(ExplorationState world, StoryState story)
    {
        var view = story.LogicalView;
        if (_owner is not ExplorationSessionView { IsOpeningSequence: true }) return view;
        if (story.Display?.Visibility == FullFadeVisibility.Black && !world.Layout.BlankBlockZero &&
            view is { TargetSlot: null, Scrolling: false })
            _openingBlackFrame = (world.Map, view);
        else if (world.Layout.BlankBlockZero &&
            story.Wait is FullFadeWait { Kind: PresentationCueKind.FadeIn, Color: FullFadeColor.Black } &&
            view is { TargetSlot: null, Scrolling: false } &&
            _openingBlackFrame is { } frame && frame.Map == world.Map && frame.View.Area == view.Area)
            // The blank-layout fade can reveal actors before the scripted reload. Keep
            // their staged composition through the fade while the logical view resets.
            return frame.View;
        else if (story.Display?.Visibility != FullFadeVisibility.Black || _openingBlackFrame?.Map != world.Map)
            _openingBlackFrame = null;
        return view;
    }
    internal UI.StoryDialoguePanel? DialoguePanel { get; set; }
    private readonly ExplorationVisuals? _visuals;
    private MapBlockTextures _mapTextures = new();
    private readonly Dictionary<(int Sprite, int Direction, int Half, bool Nod, int HeadShift, int Orientation, int Size, bool Hd, bool Shadowless, string? Graphics, int PaletteOffset), ImageTexture> _sprites = [];
    private readonly HashSet<(MapId Map, int Slot, long Request)> _blankSprites = [];
    private readonly HashSet<(MapId Map, int Slot, long Request)> _wipedSprites = [];
    private readonly Dictionary<(int Portrait, bool Mirror, bool Eyes, bool Mouth, bool Hd), ImageTexture> _portraits = [];
    private readonly Dictionary<ImageTexture, IReadOnlyList<Rect2>> _spriteInk = [];
    private readonly Dictionary<ImageTexture, object> _resourceSelectors = [];
    private readonly ObservationCapture? _capture;
    private bool Streaming => _observeResources && _capture?.IsAccepting() == true;
    private bool _observeResources;
    private bool _observeCamera;
    private readonly SessionAudio _audio;
    private readonly ColorRect _white;
    private readonly Action _prepareBattle;
    private readonly Input.InputSettings _settings;
    private bool _reducedFlash => _settings.ReducedFlash;
    private int _spriteMounts;
    private WaitToken? _cue;
    private string? _cueResource;
    private long _drawSequence;
    private Rect2I? _layoutRegion;
    private int _layoutRequest;
    private long _layoutDraw;
    private List<object>? _layoutUses;
    private bool _layoutOverflow;
    private const int LayoutUseLimit = 4096;
    internal object? LayoutDrawObservation { get; private set; }

    internal int ObserveLayoutRegion(Rect2I? region)
    {
        _layoutRegion = region;
        _layoutUses = null;
        LayoutDrawObservation = null;
        return ++_layoutRequest;
    }
    private double _cueAge;
    private float _fadeStart;
    private Color _flashRestore;
    private int _flashPulse = -1;
    private EntityRef? _gesture;
    private bool _nodding;
    private bool _shivering;
    private EntityRef? _mosaic;
    private bool _mosaicOut;
    private EntityRef? _storyEffect;
    private readonly WorldViewportLayout _viewport;
    private Vector2 _camera;
    private Rect2 _screen;
    private float _scale;
    private int ViewWidth => (int)Math.Ceiling(_owner.GetViewportRect().Size.X / WorldViewportLayout.PixelScale);
    private int ViewHeight => (int)Math.Ceiling(_owner.GetViewportRect().Size.Y / WorldViewportLayout.PixelScale);

    internal ExplorationPresentation(Control owner, ExplorationDefinition definition, Input.InputSettings settings, Action prepareBattle, SessionAudio audio, WorldViewportLayout viewport)
    {
        _definition = definition;
        _viewport = viewport;
        _owner = owner; _palette = new(owner); _visuals = definition.Visuals; _settings = settings; _prepareBattle = prepareBattle;
        _audio = audio; Error = audio.Error;
        _capture = ObservationCapture.Find(owner);
        _white = new ColorRect { Name = "WhiteFade", Color = new Color(1, 1, 1, 0),
            MouseFilter = Control.MouseFilterEnum.Ignore, ZIndex = 100 };
        owner.AddChild(_white);
        _white.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
    }

    private string? _error;
    internal string? Error { get => _error ?? _audio.Error; private set => _error = value; }
    internal int SpriteMounts => _spriteMounts;
    internal object? NodProjection { get; private set; }
    internal object? CameraProjection { get; private set; }
    internal object? CameraCompactProjection { get; private set; }
    internal void ObserveCamera(bool enabled)
    {
        _observeCamera = enabled;
        if (!enabled) { CameraProjection = null; CameraCompactProjection = null; NodProjection = null; }
    }
    internal object? PortraitResourceProjection { get; private set; }
    internal void ObserveResources(bool enabled)
    {
        if (_observeResources == enabled) return;
        _observeResources = enabled;
        // A subscription change invalidates its previous draw snapshot, not game state.
        CameraProjection = null;
        PortraitResourceProjection = null;
    }
    internal int GestureDraws { get; private set; }
    internal int NodDraws { get; private set; }
    internal int RestoredGestureDraws { get; private set; }
    internal int SoundStarts => _audio.Starts;
    internal int FlashPulses { get; private set; }
    internal int FlashRestorations { get; private set; }
    internal int SoundFades { get; private set; }
    internal int SoundCompletions => _audio.Completions;
    internal int SoundStops => _audio.Stops;
    internal string? MusicCue => _audio.MusicCue;
    internal bool MusicPlaying => _audio.MusicPlaying;
    internal bool MusicFinished => _audio.MusicFinished;
    internal double MusicPosition => _audio.MusicPosition;
    internal int PaletteFades { get; private set; }
    internal int ShiverDraws { get; private set; }
    internal int MosaicDraws { get; private set; }
    internal int MosaicOutDraws { get; private set; }
    internal int BattleLoads { get; private set; }
    internal float WhiteOpacity => _white.Color.A;
    internal int SuppressedWhiteCues { get; private set; }
    internal long? CompletedCueToken { get; private set; }
    internal string? CompletedCueKind { get; private set; }
    internal float PaletteBrightness => _owner.Modulate.R;
    internal Vector2 Camera => _camera;
    internal Rect2 Screen => _screen;
    internal string? ActiveCue { get; private set; }
    internal object CueProjection => new
    {
        token = _cue?.Value, kind = ActiveCue, resource = _cueResource, elapsed = _cueResource == "nod" ? (double?)null : _cueAge,
        gesture = _gesture?.Value, lowered = _nodding, shivering = _shivering,
        mosaic = _mosaic?.Value, mosaicOut = _mosaicOut,
        paletteBrightness = PaletteBrightness, whiteOpacity = WhiteOpacity, reducedFlash = _reducedFlash,
        paletteColors = _palette.Projection,
        terrainPalette = _mapTextures.PaletteProjection,
        scenePalette = _scenePalette is null ? null : new { actorOffset = SceneActorOffset, terrain = _scenePalette.Terrain, projectedTerrain = _sceneTerrain },
        whiteVisible = _white.IsVisibleInTree(), ownerVisible = _owner.IsVisibleInTree(),
        flashPulses = FlashPulses, flashRestorations = FlashRestorations, flashPulse = _flashPulse,
    };

    internal IReadOnlyList<SessionCommand> Update(double delta, SessionSnapshot current)
    {
        List<SessionCommand> completions = [];
        if (Error is not null) return completions;
        try
        {
            _palette.Project(current.Story.Display?.Scene is null ? current.Story.Display?.Colors : null, current.Story.SimulationTick);
            _spriteGraphics = current.Exploration?.SpriteGraphics ?? new Dictionary<int, string>();
            bool skipping = current.Story.EntrySkip is not null;
            if (!skipping && current.Story.Wait is MusicWait helper &&
                (_audio.MusicGeneration != helper.Generation || _audio.MusicCue != current.Story.Music?.Cue))
                throw new InvalidOperationException("music-helper-playback-replaced");
            if (skipping && current.Story.Music is { EndStep: not null, ActualDone: false, DeliverySkipped: false } omitted)
                completions.Add(new CompleteSkippedEntryMusic(omitted.Generation, omitted.Cue));
            if (!skipping && current.Story.Music is { EndStep: not null, ActualDone: false, DeliverySkipped: false } music && _audio.MusicGeneration == music.Generation &&
                _audio.FiniteMusicFinished(music.Generation, music.Cue))
                completions.Add(new CompleteMusic(music.Generation, music.Cue));
            // Ordinary time projects its final serviced snapshot in the clock callback.
            if (!current.HasOrdinaryFieldTime) UpdateCamera(delta, current);
            var target = _camera;
            if (current.Exploration is { } world)
            {
                foreach (var entity in world.AllEntities.Where(entity => entity.WaitingForSprite && entity.SpriteReady != entity.SpriteRequest &&
                    (_visuals is not null || world.Definition.Caravan is null)))
                {
                    _ = Sprite(entity, false, world.Map);
                    _blankSprites.RemoveWhere(key => key.Map == world.Map && key.Slot == entity.Slot);
                    _wipedSprites.RemoveWhere(key => key.Map == world.Map && key.Slot == entity.Slot);
                    _spriteMounts++;
                    completions.Add(new EntitySpriteReady(entity.Slot, entity.SpriteRequest));
                }
            }
            if (ProjectScenePalette(current, completions)) return completions;
            if (current.Story.Wait is NodWait nod)
            {
                _cue = nod.Token; _gesture = nod.Entity; _shivering = false; _mosaic = null;
                _cueResource = "nod";
                _nodding = nod.Lowered; ActiveCue = "Gesture";
                var actor = current.Exploration!.Entities[nod.Entity];
                // Mount the existing transformed/normal resources. Rendering never decides
                // source service progress, and no per-frame acknowledgement is needed.
                _ = Sprite(actor, true, current.Exploration.Map); _ = Sprite(actor, false, current.Exploration.Map);
                if ((nod.LogicalDone || skipping) && !nod.ActualDone && !nod.DeliverySkipped && CompletedCueToken != nod.Token.Value)
                {
                    completions.Add(skipping ? new CompleteSkippedEntryPresentation(nod.Token, PresentationCueKind.Gesture) :
                        new CompletePresentation(nod.Token, PresentationCueKind.Gesture));
                    CompletedCueToken = nod.Token.Value; CompletedCueKind = "Gesture";
                }
                return completions;
            }
            var wait = current.Story.Wait switch
            {
                FullFadeWait fade => new PresentationWait(fade.Token, new(fade.Kind, fade.Color == FullFadeColor.White ? "white" : "black")),
                PresentationWait presenting => presenting,
                _ => null,
            };
            if (wait is null)
            { _cue = null; _cueResource = null; _gesture = null; _mosaic = null; _storyEffect = null; _shivering = _nodding = false; ActiveCue = null; return completions; }
            if (CompletedCueToken == wait.Token.Value) return completions;
            if (skipping && wait.Cue.Kind != PresentationCueKind.BattleLoad)
            {
                SkipDelivery(current, wait, target);
                completions.Add(new CompleteSkippedEntryPresentation(wait.Token, wait.Cue.Kind));
                return completions;
            }
            if (current.Exploration is null && wait.Cue.Kind is PresentationCueKind.CameraWait or PresentationCueKind.Gesture or PresentationCueKind.EntityEffect)
                throw new InvalidOperationException("presentation-map-unavailable");
            if (_cue != wait.Token)
            {
                _cue = wait.Token; _cueAge = 0; _gesture = null; _mosaic = null; _storyEffect = null; _shivering = _nodding = false;
                _cueResource = wait.Cue.Resource;
                ActiveCue = wait.Cue.Kind.ToString();
                if (wait.Cue.Kind == PresentationCueKind.FlashWhite)
                {
                    if (wait.Cue.Resource is not ("white-four-pulses" or "white-pulses") || wait.Cue.DurationTicks is not (> 0 and <= 240))
                        throw new InvalidOperationException("flash-pulse-binding");
                    _flashRestore = _white.Color;
                    _flashPulse = -1;
                    _cueAge = -delta;
                    if (_reducedFlash) SuppressedWhiteCues++;
                }
                if (wait.Cue.Kind is PresentationCueKind.FadeIn or PresentationCueKind.FadeOut)
                {
                    if (wait.Cue.Resource is not ("black" or "white")) throw new InvalidOperationException("fade-binding");
                    if (wait.Cue.Resource == "black")
                    {
                        _white.Color = new Color(1, 1, 1, 0);
                        if (wait.Cue.Kind == PresentationCueKind.FadeIn) _owner.Modulate = Colors.Black;
                        _fadeStart = _owner.Modulate.R;
                    }
                    else
                    {
                        // White is an independent modern overlay. Clear inherited black modulation
                        // so both white directions can deliver and restore from a settled black state.
                        _owner.Modulate = Colors.White;
                        _white.Color = new Color(1, 1, 1, !_reducedFlash && wait.Cue.Kind == PresentationCueKind.FadeIn ? 1 : 0);
                        if (_reducedFlash) SuppressedWhiteCues++;
                    }
                    _cueAge = -delta; // Present the initial palette before advancing the modern half-second service.
                }
                if (wait.Cue.Kind == PresentationCueKind.Gesture)
                {
                    if (wait.Cue.Resource is not ("nod" or "shiver" or "shake-head") || wait.Cue.Entity is null) throw new InvalidOperationException("gesture-binding");
                    _gesture = wait.Cue.Entity;
                    _shivering = wait.Cue.Resource == "shiver";
                    _ = Sprite(current.Exploration!.Entities[_gesture.Value], wait.Cue.Resource == "nod", current.Exploration.Map);
                }
                else if (wait.Cue.Kind == PresentationCueKind.EntityEffect)
                {
                    if (wait.Cue.Resource is not ("mosaic-in" or "mosaic-out" or "slide-in" or "slide-out" or "wipe-in" or "wipe-out" or "flash-white") || wait.Cue.Entity is null) throw new InvalidOperationException("effect-binding");
                    if (wait.Cue.Resource is "slide-in" or "slide-out" or "wipe-in" or "wipe-out" or "flash-white") _storyEffect = wait.Cue.Entity;
                    else _mosaic = wait.Cue.Entity;
                    _mosaicOut = wait.Cue.Resource == "mosaic-out";
                    _ = Sprite(current.Exploration!.Entities[wait.Cue.Entity.Value], false, current.Exploration.Map);
                    if (wait.Cue.Resource == "slide-in") SetSpriteBlank(current.Exploration, wait.Cue.Entity.Value, false);
                    // Every csc22 transition starts from LoadMapsprite, including a different effect after a wipe.
                    SetSpriteWiped(current.Exploration, wait.Cue.Entity.Value, false);
                    if (wait.Cue.Resource is "wipe-in" or "wipe-out") SetSpriteBlank(current.Exploration, wait.Cue.Entity.Value, false);
                    _cueAge = -delta;
                }
                else if (wait.Cue.Kind == PresentationCueKind.BattleLoad)
                {
                    if (current.Active is not ActiveBattle) throw new InvalidOperationException("battle-load-state");
                    _prepareBattle(); BattleLoads++;
                    _cueAge = -delta;
                }
                else if (wait.Cue.Kind == PresentationCueKind.Sound)
                {
                    if (wait.Cue.SoundCommand is { } command) _audio.Play(command);
                    else _audio.Play(wait.Cue.Resource ?? throw new InvalidOperationException("sound-binding"));
                    if (current.Story.Music is { EndStep: not null } requested && requested.Cue == wait.Cue.Resource)
                        _audio.BindMusic(requested.Generation, requested.Cue);
                }
                else if (wait.Cue.Kind == PresentationCueKind.PreviousMusic)
                {
                    _audio.PlayPrevious();
                    if (current.Story.TextSettings is not null && current.Story.Music is { } restored &&
                        _audio.MusicCue != restored.Cue)
                        throw new InvalidOperationException("music-previous-binding");
                    if (current.Story.Music is { EndStep: not null } previous)
                        _audio.BindMusic(previous.Generation, previous.Cue);
                }
                else if (wait.Cue.Kind == PresentationCueKind.SoundCut) _audio.CutMusic();
                else if (wait.Cue.Kind == PresentationCueKind.SoundFade)
                {
                    _audio.BeginSceneEnd();
                }
            }
            _cueAge += delta;
            bool complete;
            switch (wait.Cue.Kind)
            {
                case PresentationCueKind.FlashWhite:
                    // csc41(30) requests four flashes. Modern time uses four short on/off
                    // pulses in one cue; palettes and black modulation remain authoritative.
                    double pulseDuration = wait.Cue.DurationTicks!.Value / 60.0;
                    complete = _cueAge >= pulseDuration;
                    int count = wait.Cue.Resource == "white-four-pulses" ? 4 : wait.Cue.DurationTicks.Value / 8;
                    int pulse = Math.Min(count - 1, (int)(_cueAge / pulseDuration * count));
                    if (pulse != _flashPulse) { _flashPulse = pulse; FlashPulses++; }
                    bool on = !complete && (_cueAge / pulseDuration * count * 2) % 2 < 1;
                    _white.Color = new Color(1, 1, 1, on && !_reducedFlash ? 1 : 0);
                    if (complete) { _white.Color = _flashRestore; _flashPulse = -1; FlashRestorations++; }
                    break;
                case PresentationCueKind.FadeIn:
                case PresentationCueKind.FadeOut:
                    float opacity = (float)Math.Clamp(_cueAge / 0.5, 0, 1);
                    if (wait.Cue.Kind == PresentationCueKind.FadeIn) opacity = 1 - opacity;
                    if (wait.Cue.Resource == "white") _white.Color = new Color(1, 1, 1, _reducedFlash ? 0 : opacity);
                    else
                    {
                        float brightness = (1 - opacity) * (wait.Cue.Kind == PresentationCueKind.FadeOut ? _fadeStart : 1);
                        _owner.Modulate = new Color(brightness, brightness, brightness);
                    }
                    complete = _cueAge >= 0.5;
                    if (complete) PaletteFades++;
                    break;
                case PresentationCueKind.CameraWait: complete = _viewport.Settled; break;
                case PresentationCueKind.Gesture:
                    _nodding = wait.Cue.Resource == "nod" && _cueAge is >= (10.0 / 60) and < (30.0 / 60);
                    // Rendering observes the timeline; culling or a missed phase cannot hold story control.
                    complete = _cueAge >= (wait.Cue.DurationTicks ?? (_shivering ? 30.0 : 40.0)) / 60; break;
                case PresentationCueKind.EntityEffect: complete = _cueAge >= (wait.Cue.DurationTicks is { } duration ? duration / 60.0 : 0.5); break;
                case PresentationCueKind.BattleLoad:
                    // The existing battle board and roster have been mounted for a frame; input is still program-owned.
                    complete = _cueAge > 0; break;
                case PresentationCueKind.Sound:
                case PresentationCueKind.SoundCut: complete = true; break;
                case PresentationCueKind.SoundWait: complete = _audio.FiniteMusicReady(); break;
                case PresentationCueKind.PreviousMusic: complete = true; break;
                case PresentationCueKind.SoundFade:
                    _audio.FadeOut(_cueAge / 0.5);
                    complete = _cueAge >= 0.5;
                    if (complete) SoundFades++;
                    break;
                default: throw new InvalidOperationException("presentation-binding-" + wait.Cue.Kind);
            }
            if (complete)
            {
                if (wait.Cue.Kind == PresentationCueKind.EntityEffect && wait.Cue.Resource == "slide-out")
                    SetSpriteBlank(current.Exploration!, wait.Cue.Entity!.Value, true);
                if (wait.Cue.Kind == PresentationCueKind.EntityEffect && wait.Cue.Resource == "wipe-out")
                    SetSpriteWiped(current.Exploration!, wait.Cue.Entity!.Value, true);
                completions.Add(new CompletePresentation(wait.Token, wait.Cue.Kind));
                CompletedCueToken = wait.Token.Value;
                CompletedCueKind = wait.Cue.Kind.ToString();
            }
        }
        catch (Exception error) when (error is InvalidOperationException or ArgumentException or KeyNotFoundException)
        { Error = error.Message; }
        return completions;
    }

    internal void UpdateCamera(double delta, SessionSnapshot current, bool reframe = false)
    {
        if (Error is not null || current.Exploration is not { } world) return;
        try
        {
            // Once mounted, battle owns the shared camera while field still delivers entry services.
            if (!(BattleLoads > 0 && current.Active is ActiveBattle))
            {
                var view = current.Story.LogicalView;
                bool explicitCamera = UsesLogicalCamera(world.Map, view) ||
                    view?.TargetSlot is { } followed && followed != world.PlayerEntity.Slot ||
                    current.Story.CameraEntitySlot is not null;
                var tracked = (view?.TargetSlot ?? current.Story.CameraEntitySlot) is { } slot
                    ? world.AllEntities.First(entity => entity.Slot == slot) : world.PlayerEntity;
                Vector2 point = new(tracked.Motion.X / 16f + 12, tracked.Motion.Y / 16f + 12);
                if (view is not null && UsesLogicalCamera(world.Map, view))
                    point = WorldViewportLayout.LogicalPlane(view, view.Area.Layer != 0) + WorldViewportLayout.LogicalHalfFrame;
                else if (view is null && current.Story.CameraEntitySlot is null &&
                    current.Story.Cursor is not null && current.Story.CameraTarget is { } destination)
                { point = new(destination.X * 24 + 12, destination.Y * 24 + 12); explicitCamera = true; }
                if (view is not null && view.DisplayArea != view.Area) view = view with { Area = view.DisplayArea };
                _viewport.Focus(world.Map, WorldViewportLayout.FieldBounds(world, view), point,
                    _owner.GetViewportRect().Size, explicitCamera);
                // After same-map battle return, the shared camera can still frame the board's last target.
                // At field input, keep the actor and their only source of light in the visible area.
                bool lightOffscreen = current.CanWaitAtInput && view?.TargetSlot is not null &&
                    WorldViewportLayout.ApertureBounds(view) is not null &&
                    !_viewport.Screen.HasPoint((point - _viewport.Origin) * WorldViewportLayout.PixelScale);
                _viewport.Advance(delta, immediate: reframe || current.Story.EntrySkip is not null || lightOffscreen);
                _camera = _viewport.Origin;
            }
        }
        catch (Exception error) when (error is InvalidOperationException or ArgumentException or KeyNotFoundException)
        { Error = error.Message; }
    }

    internal void PrepareSettledField(SessionSnapshot current)
    {
        if (Error is not null) return;
        var world = current.Exploration!;
        _palette.Project(current.Story.Display?.Colors, current.Story.SimulationTick);
        _spriteGraphics = world.SpriteGraphics;
        UpdateCamera(0, current);
        if (Error is null && !Draw(world, current, prepare: true)) Error = "map-visual-binding";
    }

    internal bool Draw(ExplorationState world, SessionSnapshot current,
        IReadOnlyList<MapPosition>? pickups = null, bool prepare = false)
    {
        if (!prepare && ProjectOutgoingOnly()) return true;
        PickupGlintProjection = null;
        if (_layoutRegion is not null)
        {
            _layoutUses = [];
            _layoutOverflow = false;
            LayoutDrawObservation = null;
        }
        var story = current.Story;
        SelectScenePalette(current);
        if (_visuals is null) return false;
        try
        {
            if (!_visuals.Maps.TryGetValue(world.Map, out var visual)) throw new InvalidOperationException("map-visual-binding");
            if (_terrainMap != world.Map)
            {
                foreach (var texture in _mapTextures.Textures) _resourceSelectors.Remove(texture);
                if (_retainedTerrain == _mapTextures) _mapTextures = new();
                else _mapTextures.Dispose();
                _mapTextures.PrepareAnimation(visual.TileAnimation);
                _terrainMap = world.Map;
            }
            if (_mapTextures.PaletteChanged(_scenePalette?.Resource, _sceneTerrain))
            {
                foreach (var texture in _mapTextures.Textures) _resourceSelectors.Remove(texture);
                if (_retainedTerrain == _mapTextures)
                {
                    _mapTextures = new();
                    _mapTextures.PrepareAnimation(visual.TileAnimation);
                }
                _mapTextures.SetPalette(_scenePalette?.Resource, _sceneTerrain);
            }
            _terrainPhase = _scenePalette is not null ? -1 : visual.TileAnimation?.PhaseAt(story.SimulationTick - _terrainStart) ?? -1;
            if (Painted(world.Map)) _mapTextures.PrepareHd(visual);
            var viewport = _owner.GetViewportRect().Size;
            _scale = WorldViewportLayout.PixelScale;
            _camera = _viewport.Origin;
            var view = story.LogicalView;
            var aperture = WorldViewportLayout.ApertureBounds(view);
            var background = view is null ? _camera : WorldViewportLayout.Plane(_camera, view.Area, false);
            var foreground = view is null ? _camera : WorldViewportLayout.Plane(_camera, view.Area, true);
            bool logicalCamera = UsesLogicalCamera(world.Map, view);
            if (logicalCamera)
            {
                // Scene planes keep the same logical frame when switching between
                // a script destination and actor following. Modern field clamping
                // would otherwise jump between two origins on that same switch.
                var framing = WorldViewportLayout.LogicalHalfFrame - viewport / (2 * _scale) + new Vector2(0, 24);
                var projected = OpeningFadeView(world, story)!;
                foreground = WorldViewportLayout.LogicalPlane(projected, true) + framing;
                background = WorldViewportLayout.LogicalPlane(projected, false) + framing;
            }
            if (aperture is { } mask && view?.TargetSlot is { } slot)
            {
                // Anchor the packed mask to the rendered actor, including fractional motion.
                // The logical B axis can still be catching up after a load or a change of target.
                var target = world.AllEntities.First(entity => entity.Slot == slot).Motion;
                background = foreground + WorldViewportLayout.ApertureOffset(mask, new Vector2(target.X, target.Y) / 16);
            }
            // A deterministic bounded displacement; no gameplay RNG or motion is consumed.
            float quake = world.Quake == 0 || _reducedFlash ? 0 : (story.SimulationTick % 2 == 0 ? world.Quake : -world.Quake);
            background.Y += quake; foreground.Y += quake;

            // VInt_UpdateSprites selects the area's main plane once before its entity loop.
            // ENTITYDEF_LAYER controls signed window priority, not coordinate selection.
            var actorOrigin = logicalCamera
                ? view!.Area.Layer == 0 ? background : foreground
                : _camera + new Vector2(0, quake);
            if (!prepare) FrameTransition(current, actorOrigin, viewport);
            // Clip in the same coordinate space as the actual main plane and actors.
            // The clamped modern camera can differ from an explicit source view;
            // using its screen rectangle exposes packed rooms beyond this area.
            _screen = _viewport.ScreenAt(actorOrigin);
            var backdrop = SceneBackdrop ?? (world.Layout.BlankBlockZero ? Colors.Black : new Color(0.03f, 0.04f, 0.06f));
            // Scene palette changes belong inside the scene; its exterior stays black.
            var exterior = visual.ScenePalette is not null ? Colors.Black : backdrop;
            if (!prepare) RenderingServer.CanvasItemAddRect(FieldCanvas, _screen, backdrop);
            var overlay = new MapOverlayOffset(0, 0);
            if (view is null)
            {
                var area = world.Definition.Traversal.SelectActiveArea(world.PlayerEntity.Position)!;
                overlay = world.Definition.OverlayOffsets[area.OneBasedRecordOrdinal - 1];
            }
            bool hasForeground = view is null ? overlay.X != 0 || overlay.Y != 0 :
                aperture is not null || view.Area.ForegroundX != view.Area.BackgroundX || view.Area.ForegroundY != view.Area.BackgroundY ||
                view.Area.ParallaxAX != view.Area.ParallaxBX || view.Area.ParallaxAY != view.Area.ParallaxBY;
            var offset = view is null ? overlay : new MapOverlayOffset(0, 0);
            var areaCells = new Rect2I((Vector2I)(_viewport.Bounds.Position / 24), (Vector2I)(_viewport.Bounds.Size / 24));
            var backgroundBounds = aperture ?? new Rect2I(areaCells.Position + new Vector2I(view?.Area.BackgroundX ?? 0, view?.Area.BackgroundY ?? 0), areaCells.Size);
            var foregroundBounds = new Rect2I(areaCells.Position + new Vector2I(view?.Area.ForegroundX ?? offset.X, view?.Area.ForegroundY ?? offset.Y), areaCells.Size);
            var copy = story.Continuation is ProgramContinuation.BeforeBattleFinished or ProgramContinuation.VictoryProgramFinished
                ? world.Definition.BattleSceneCopy : null;
            var backLayout = PlaneLayout(world.Layout, copy, view?.SceneFieldB == true);
            var frontLayout = hasForeground ? PlaneLayout(world.Layout, copy, view?.SceneFieldA == true) : backLayout;
            var backgroundDraw = DrawLayer(backLayout, visual, backgroundBounds, background, new(0, 0), false, view is null ? null : false, 0, prepare: prepare, repeatEdges: aperture);
            bool pickupsOnA = hasForeground && view is { Area.Layer: not 0 };
            bool PickupCovered(Rect2 star) =>
                (view is not null && LayerCoversPickup(star, world, visual, backgroundBounds, background, new(0, 0), false, true, aperture)) ||
                (hasForeground && LayerCoversPickup(star, world, visual, foregroundBounds, foreground, offset, true, pickupsOnA));
            if (!prepare && !pickupsOnA && pickups is { Count: > 0 }) DrawPickupGlints(pickups, background, _screen, PickupCovered);
            LayerDraw? foregroundDraw = view is not null && hasForeground
                ? DrawLayer(frontLayout, visual, foregroundBounds, foreground, offset, true, false, 1, prepare: prepare) : null;
            if (!prepare && pickupsOnA && pickups is { Count: > 0 }) DrawPickupGlints(pickups, foreground, _screen, PickupCovered);
            if (prepare)
            {
                foreach (var entity in world.AllEntities.Where(entity => entity.Visible)) _ = Sprite(entity, false, world.Map);
                return true;
            }
            List<object>? actors = _observeCamera ? [] : null;
            List<(ExplorationEntity Entity, ImageTexture Texture, bool Lowered)>? drawnActors = Streaming ? [] : null;
            List<object>? occlusionDraws = _observeCamera ? [] : null;
            LayerDraw? backgroundHigh = view is null ? null : DrawLayer(backLayout, visual, backgroundBounds, background, new(0, 0), false, true, 2, repeatEdges: aperture);
            LayerDraw? foregroundHigh = view is not null && hasForeground
                ? DrawLayer(frontLayout, visual, foregroundBounds, foreground, offset, true, true, 3) : null;
            int pass = 4;
            var sourceNod = story.Wait as NodWait;
            NodProjection = null;
            int windows = (story.TextWindow is OpenTextWindow ? 1 : 0) + (story.PortraitWindow is OpenPortraitWindow ? 1 : 0);
            // VDP sprite priority comes from the layer/window comparison. The separate
            // script Priority flag only orders sprites relative to one another.
            bool High(ExplorationEntity entity) => (sbyte)entity.Motion.Layer > windows;
            foreach (var entity in world.AllEntities.Where(entity => entity.Visible).OrderBy(entity => entity.Priority)
                .ThenBy(entity => entity.Motion.Y).ThenBy(entity => entity.Slot))
            {
                if (_blankSprites.Contains((world.Map, entity.Slot, entity.SpriteRequest))) continue;
                bool? highPriority = view is null ? null : High(entity);
                int actorPass = pass++;
                bool gesture = sourceNod is not null ? sourceNod.Entity == entity.Entity : _gesture == entity.Entity;
                bool lowered = gesture && (sourceNod?.Lowered ?? _nodding);
                int headShift = gesture && _cueResource == "shake-head" ? ExplorationStoryEffects.HeadShift(_cueAge) : 0;
                var texture = Sprite(entity, lowered, world.Map, headShift);
                // VInt_UpdateSprites places SAT Y at +112 (screen bias 128).
                // UpdateVdpPlane places the map row at counter Y - 8, so the
                // 24px sprite starts eight source pixels above its movement cell.
                var point = new Vector2(entity.Motion.X / 16f, entity.Motion.Y / 16f - 8);
                int frameSize = _visuals.Sprites[entity.Sprite!.Value].Directions[0].Height;
                if (frameSize == 48) point += new Vector2(-12, -20);
                int shiverOffsetX = sourceNod is null && gesture && _shivering ? ((int)(_cueAge * 60 / 5) % 2 == 0 ? 1 : -1) : 0;
                point.X += shiverOffsetX;
                double mosaicAge = _mosaicOut ? 0.5 - _cueAge : _cueAge;
                int? mosaicBlock = _mosaic == entity.Entity ? (mosaicAge < 0.1 ? 8 : mosaicAge < 0.2 ? 6 : mosaicAge < 0.3 ? 4 : mosaicAge < 0.4 ? 2 : 1) : null;
                var destination = new Rect2((point - actorOrigin) * _scale, Vector2.One * frameSize * _scale);
                bool blinking = (entity.Motion.FlagsB & 128) != 0;
                bool blinkHidden = blinking && !_reducedFlash && story.SimulationTick % 2 == 0;
                bool visible = _screen.Intersects(destination) && !blinkHidden;
                actors?.Add(new { entity = entity.Entity.Value, slot = entity.Slot, sprite = entity.Sprite,
                    spriteSlot = entity.SpriteSlot, graphics = _spriteGraphics.GetValueOrDefault(entity.SpriteSlot),
                    facing = entity.Motion.Facing, layer = entity.Motion.Layer, spritePriority = entity.Priority, highPriority, pass = actorPass,
                    x = destination.Position.X, y = destination.Position.Y,
                    width = destination.Size.X, height = destination.Size.Y, visible, blinking, blinkHidden,
                    originX = actorOrigin.X, originY = actorOrigin.Y,
                    gesture, lowered, shiverOffsetX, mosaicBlock,
                    resourceSelector = _resourceSelectors[texture],
                    texture = texture.GetInstanceId().ToString() });
                if (_observeCamera && gesture && sourceNod is not null)
                    NodProjection = new { simulationTick = story.SimulationTick, token = sourceNod.Token.Value,
                        entity = entity.Entity.Value, slot = entity.Slot, sprite = entity.Sprite,
                        facing = entity.Motion.Facing, animationCounter = entity.Motion.AnimationCounter,
                        elapsed = sourceNod.Elapsed, lowered, visible,
                        texture = texture.GetInstanceId().ToString(), normalTexture = Sprite(entity, false, world.Map).GetInstanceId().ToString(),
                        width = texture.GetWidth(), height = texture.GetHeight() };
                if (!visible) continue;
                drawnActors?.Add((entity, texture, lowered));
                var bounds = destination;
                bool mirror = frameSize == 24 && entity.Motion.Facing is 0 or 4 or 7;
                IReadOnlyList<Rect2> inkRuns = _spriteInk[texture];
                if (_mosaic == entity.Entity)
                {
                    List<Rect2> sampledInk = [];
                    int block = mosaicBlock!.Value;
                    for (int y = 0; y < 24; y += block)
                        for (int x = 0; x < 24; x += block)
                        {
                            texture.DrawRectRegion(FieldCanvas,
                                new(destination.Position + new Vector2(mirror ? 24 - x - block : x, y) * _scale,
                                    Vector2.One * block * _scale), ExplorationRasterImages.TextureRegion(new(x, y, 1, 1), texture));
                            if (inkRuns.Any(run => run.HasPoint(new(x, y)))) sampledInk.Add(new(x, y, block, block));
                        }
                    inkRuns = sampledInk;
                    MosaicDraws++;
                    if (_mosaicOut) MosaicOutDraws++;
                }
                else if (_storyEffect is { } effect && world.TryResolveEntity(effect, out var effectActor) && effectActor.SpriteSlot == entity.SpriteSlot)
                    inkRuns = ExplorationStoryEffects.Draw(FieldCanvas, texture, destination, inkRuns, mirror, _scale, _cueResource!, _cueAge, _reducedFlash);
                else if (_wipedSprites.Contains((world.Map, entity.Slot, entity.SpriteRequest)))
                    inkRuns = ExplorationStoryEffects.Draw(FieldCanvas, texture, destination, inkRuns, mirror, _scale, "wipe-out", 46.0 / 60, _reducedFlash);
                else
                {
                    // Godot flips a negative-width texture rect around its unchanged position.
                    if (mirror) destination.Size = new(-destination.Size.X, destination.Size.Y);
                    texture.DrawRect(FieldCanvas, destination, false);
                }
                if (highPriority == false)
                {
                    // Keep sprite-to-sprite order independent of display priority.
                    // Restore high-priority map pixels only under this sprite's ink;
                    // transparent sprite pixels must not erase an earlier high sprite.
                    var ink = inkRuns.Select(run => new Rect2(bounds.Position +
                        new Vector2(mirror ? 24 - run.End.X : run.Position.X, run.Position.Y) * _scale,
                        run.Size * _scale)).ToArray();
                    var actor = (entity.Entity, bounds, (IReadOnlyList<Rect2>)ink);
                    var restoredBackground = DrawLayer(backLayout, visual, backgroundBounds, background, new(0, 0), false, true, pass++, actor, repeatEdges: aperture);
                    if (restoredBackground is not null) occlusionDraws?.Add(restoredBackground);
                    if (hasForeground)
                    {
                        var restoredForeground = DrawLayer(frontLayout, visual, foregroundBounds, foreground, offset, true, true, pass++, actor);
                        if (restoredForeground is not null) occlusionDraws?.Add(restoredForeground);
                    }
                }
                if (gesture)
                {
                    GestureDraws++;
                    if (_shivering) ShiverDraws++;
                    if (lowered) NodDraws++;
                    else if (sourceNod is not null ? sourceNod.Elapsed >= 30 : _cueAge >= 30.0 / 60) RestoredGestureDraws++;
                }
            }
            // The bound A origin already includes the foreground layout offset.
            if (view is null && hasForeground) foregroundDraw = DrawLayer(frontLayout, visual, foregroundBounds, foreground, offset, true, null, pass++);
            if (_observeCamera)
            {
            CameraProjection = new { drawSequence = ++_drawSequence, processFrame = Engine.GetProcessFrames(), terrainPhase = _terrainPhase,
                sessionId = current.SessionId, revision = current.Revision, observationSequence = current.ObservationSequence,
                simulationTick = story.SimulationTick, token = story.Wait?.Token.Value, cue = CueProjection,
                map = world.Map.Value, targetSlot = view?.TargetSlot, bound = view is not null, logicalView = view, quake,
                x = 0, y = 0, width = viewport.X, height = viewport.Y, exteriorColor = exterior.ToHtml(),
                legalScreen = new { x = _screen.Position.X, y = _screen.Position.Y, width = _screen.Size.X, height = _screen.Size.Y },
                cameraX = _camera.X, cameraY = _camera.Y, legalBounds = Battles.BattleMapViewport.Rectangle(_viewport.Bounds),
                scale = _scale, windows, background = backgroundDraw, foreground = foregroundDraw, backgroundHigh, foregroundHigh, actors, occlusionDraws };
            CameraCompactProjection = new { drawSequence = _drawSequence, processFrame = Engine.GetProcessFrames(),
                sessionId = current.SessionId, revision = current.Revision, observationSequence = current.ObservationSequence,
                simulationTick = story.SimulationTick, token = story.Wait?.Token.Value, cue = CueProjection,
                map = world.Map.Value, targetSlot = view?.TargetSlot, bound = view is not null, logicalView = view, quake,
                x = 0, y = 0, width = viewport.X, height = viewport.Y, exteriorColor = exterior.ToHtml(),
                legalScreen = new { x = _screen.Position.X, y = _screen.Position.Y, width = _screen.Size.X, height = _screen.Size.Y },
                cameraX = _camera.X, cameraY = _camera.Y, legalBounds = Battles.BattleMapViewport.Rectangle(_viewport.Bounds),
                scale = _scale, windows, background = backgroundDraw?.Geometry(), foreground = foregroundDraw?.Geometry(),
                backgroundHigh = backgroundHigh?.Geometry(), foregroundHigh = foregroundHigh?.Geometry(), actors,
                occlusionDraws = occlusionDraws?.Cast<LayerDraw>().Select(layer => layer.Geometry()).ToArray() };
            }
            // Mask actor/effect fragments outside the legal room before drawing UI.
            // Plane draws are individually clipped; this also covers transformed effects.
            foreach (var border in new[] { new Rect2(0, 0, viewport.X, _screen.Position.Y),
                new Rect2(0, _screen.End.Y, viewport.X, viewport.Y - _screen.End.Y),
                new Rect2(0, _screen.Position.Y, _screen.Position.X, _screen.Size.Y),
                new Rect2(_screen.End.X, _screen.Position.Y, viewport.X - _screen.End.X, _screen.Size.Y) })
                if (border.Size.X > 0 && border.Size.Y > 0) RenderingServer.CanvasItemAddRect(FieldCanvas, border, exterior);
            if (!_drawingOutgoing && _outgoing is not null) _owner.DrawSetTransform(Vector2.Zero, 0, Vector2.One);
            int? portraitId = (story.PortraitWindow as OpenPortraitWindow)?.Portrait;
            PortraitResourceProjection = null;
            object? portraitUse = null;
            object? portraitExpected = null;
            string? portraitIdentity = null;
            byte flags = (story.PortraitWindow as OpenPortraitWindow)?.Flags ?? 0;
            // Preserve old content's display hint without admitting its unknown service gate.
            if (story.PortraitWindow is UnknownPortraitWindow { LegacySpeaker: { } speaking } legacy &&
                world.TryResolveEntity(speaking, out var speakingEntity) && speakingEntity.Sprite is { } sprite)
            { portraitId = _visuals.Sprites[sprite].Portrait; flags = legacy.LegacyFlags; }
            else if (ExplorationDialoguePortrait.ForSpecialPose(_visuals, world, story) is { } pose)
            { portraitId = pose.Portrait; flags = pose.Flags; }
            if (_observeCamera) _owner.SetMeta("portrait_projection", new Godot.Collections.Dictionary
                { ["id"] = portraitId is { } drawn ? drawn : -1, ["flags"] = flags });
            if (portraitId is { } portrait)
            {
                var work = (story.PortraitWindow as OpenPortraitWindow)?.Work;
                var visualPortrait = _visuals.Portraits[portrait];
                var tiles = Enumerable.Range(0, 64).ToArray();
                foreach (var change in work?.EyesClosed == true ? visualPortrait.Eyes! : [])
                    tiles[change.Y * 8 + change.X] = change.AlternateY * 8 + change.AlternateX;
                foreach (var change in work?.MouthOpen == true ? visualPortrait.Mouth! : [])
                    tiles[change.Y * 8 + change.X] = change.AlternateY * 8 + change.AlternateX;
                var key = (portrait, (flags & 0x40) != 0, work?.EyesClosed == true, work?.MouthOpen == true,
                    _settings.GraphicsMode == "hd" && visualPortrait.HdRaster is not null);
                if (!_portraits.TryGetValue(key, out var texture))
                {
                    _portraits[key] = texture = ExplorationRasterImages.Portrait(visualPortrait, tiles, key.Item2, key.Item5);
                    _resourceSelectors[texture] = new
                    { kind = "portrait", portrait, mirror = key.Item2, eyes = key.Item3, mouth = key.Item4, tiles };
                }
                var destination = DialoguePanel!.MountPortrait(texture, work?.Y ?? 0);
                if (_observeCamera) _owner.SetMeta("portrait_projection", new Godot.Collections.Dictionary
                {
                    ["id"] = portrait, ["flags"] = flags, ["eyesClosed"] = key.Item3, ["mouthOpen"] = key.Item4,
                    ["tiles"] = new Godot.Collections.Array<int>(tiles), ["mirrored"] = key.Item2,
                    ["x"] = destination.Position.X, ["y"] = destination.Position.Y,
                    ["width"] = destination.Size.X, ["height"] = destination.Size.Y,
                    ["simulationTick"] = story.SimulationTick,
                });

                if (Streaming)
                {
                    portraitIdentity = texture.GetInstanceId().ToString();
                    portraitExpected = new { portrait, mirror = key.Item2, eyes = key.Item3, mouth = key.Item4, tiles };
                    portraitUse = new { selector = _capture!.Descriptor(portraitIdentity, _resourceSelectors[texture]), texturePresent = true,
                        width = texture.GetWidth(), height = texture.GetHeight(), sessionId = current.SessionId,
                        revision = current.Revision, observationSequence = current.ObservationSequence,
                        simulationTick = story.SimulationTick, token = story.Wait?.Token.Value };
                }
                if (_observeResources) PortraitResourceProjection = new { resourceIdentity = texture.GetInstanceId().ToString(), selector = _resourceSelectors[texture], texturePresent = true,
                    width = texture.GetWidth(), height = texture.GetHeight(), sessionId = current.SessionId,
                    revision = current.Revision, observationSequence = current.ObservationSequence,
                    simulationTick = story.SimulationTick, token = story.Wait?.Token.Value };
            }
            if (Streaming)
                CaptureResources(world, current, backgroundDraw, foregroundDraw, backgroundHigh, foregroundHigh,
                    occlusionDraws!, drawnActors!, portraitIdentity, portraitExpected, portraitUse);
            if (_layoutRegion is { } region)
                LayoutDrawObservation = new { request = _layoutRequest, drawSequence = ++_layoutDraw,
                    phase = _terrainPhase, enabledTicks = story.SimulationTick - _terrainStart,
                    sessionId = current.SessionId, revision = current.Revision, observationSequence = current.ObservationSequence,
                    map = world.Map.Value, x = region.Position.X, y = region.Position.Y,
                    width = region.Size.X, height = region.Size.Y, overflow = _layoutOverflow, limit = LayoutUseLimit,
                    foreground = new { x = foreground.X, y = foreground.Y, offsetX = view is null ? offset.X : 0,
                        offsetY = view is null ? offset.Y : 0, enabled = hasForeground, width = ViewWidth, height = ViewHeight },
                    uses = _layoutUses };
            return true;
        }
        catch (Exception error) when (error is InvalidOperationException or ArgumentException or KeyNotFoundException)
        { Error = error.Message; ReleaseTransition(); return true; }
    }

    private void CaptureResources(ExplorationState world, SessionSnapshot current, LayerDraw? background,
        LayerDraw? foreground, LayerDraw? backgroundHigh, LayerDraw? foregroundHigh, List<object> occlusions,
        List<(ExplorationEntity Entity, ImageTexture Texture, bool Lowered)> actors,
        string? portraitIdentity, object? portraitExpected, object? portraitUse)
    {
        var capture = _capture!;
        var identity = new { sessionId = current.SessionId, revision = current.Revision,
            observationSequence = current.ObservationSequence, simulationTick = current.Story.SimulationTick,
            token = current.Story.Wait?.Token.Value, drawSequence = _drawSequence, visit = capture.ResourceVisit,
            map = world.Map.Value, phase = ActiveCue ?? "<null>" };
        capture.ResourceLifetime($"{identity.visit}:{identity.map}:{identity.phase}");
        List<object> uses = [];
        void Flush()
        {
            if (uses.Count == 0 || !capture.IsAccepting()) return;
            capture.RecordFrozenFacts("drawUses", new { identity, uses = uses.ToArray() });
            uses.Clear();
        }
        void Use(object row) { uses.Add(row); if (uses.Count == 64) Flush(); }
        void Layer(string name, LayerDraw? layer)
        {
            if (layer is null || !capture.IsAccepting()) return;
            string prefix = $"map:{name}:{layer.highPriority}:{layer.subject}:";
            foreach (var expected in layer.required ?? [])
                if (capture.NewRequirement($"{prefix}{expected.block}:{expected.tile}:{expected.word}"))
                    capture.RecordFrozenFacts("resourceRequirements", new { identity, kind = "map", layer = name,
                        layer.highPriority, layer.pass, layer.subject, expected });
            foreach (var use in layer.resources ?? [])
            {
                if (!capture.IsAccepting()) return;
                var selector = capture.Descriptor(use.resourceIdentity, use.selector);
                Use(new { kind = "map", layer = name, layer.highPriority, layer.pass, layer.subject,
                    use.resourceIdentity, used = new { selector, use.block, use.tile, use.word } });
            }
        }
        Layer("background", background); Layer("foreground", foreground);
        Layer("backgroundHigh", backgroundHigh); Layer("foregroundHigh", foregroundHigh);
        foreach (LayerDraw layer in occlusions) Layer("occlusion", layer);
        foreach (var (entity, texture, lowered) in actors)
        {
            if (!capture.IsAccepting()) return;
            var expected = new { sprite = entity.Sprite, direction = entity.Motion.Facing switch { 1 => 0, 3 => 2, _ => 1 },
                half = AnimationHalf(entity), nod = lowered };
            string key = $"entity:{entity.Slot}:{entity.Entity.Value}:{expected.sprite}:{expected.direction}:{expected.half}:{lowered}";
            if (capture.NewRequirement(key)) capture.RecordFrozenFacts("resourceRequirements", new
                { identity, kind = "entity", subject = entity.Entity.Value, slot = entity.Slot, expected });
            string resourceIdentity = texture.GetInstanceId().ToString();
            Use(new { kind = "entity", subject = entity.Entity.Value, slot = entity.Slot, expected,
                resourceIdentity, used = capture.Descriptor(resourceIdentity, _resourceSelectors[texture]) });
        }
        if (portraitUse is not null && capture.IsAccepting())
        {
            if (capture.NewRequirement("portrait:" + portraitIdentity))
                capture.RecordFrozenFacts("resourceRequirements", new { identity, kind = "portrait", expected = portraitExpected });
            Use(new { kind = "portrait", expected = portraitExpected, resourceIdentity = portraitIdentity, used = portraitUse });
        }
        Flush();
    }

    private LayerDraw? DrawLayer(WorkingMapLayout layout, ExplorationMapVisual visual, Rect2I bounds, Vector2 origin, MapOverlayOffset offset,
        bool overlay, bool? highPriority, int pass, (EntityRef Entity, Rect2 Bounds, IReadOnlyList<Rect2> Ink)? actor = null,
        bool prepare = false, Rect2I? repeatEdges = null)
    {
        int left = (int)Math.Floor(origin.X / 24), top = (int)Math.Floor(origin.Y / 24);
        int draws = 0;
        object? first = null;
        List<object>? overlaps = _observeCamera ? [] : null;
        List<MapUse>? resources = _observeResources ? [] : null;
        List<MapRequirement>? required = _observeResources ? [] : null;
        HashSet<(int Block, int Tile, int Word)>? expected = _observeResources ? [] : null;
        HashSet<(int Block, int Tile, int Word)>? used = _observeResources ? [] : null;
        for (int y = top; y <= top + ViewHeight / 24; y++)
            for (int x = left; x <= left + ViewWidth / 24 + 1; x++)
            {
                var (sourceX, sourceY) = WorldViewportLayout.SampleCell(x, y, offset, repeatEdges);
                if (LayerBlock(layout, sourceX, sourceY, overlay) is not { } block) continue;
                var rectangle = new Rect2((new Vector2(x * 24, y * 24) - origin) * _scale, new Vector2(24, 24) * _scale);
                if (!rectangle.Intersects(_screen) || actor is { } masked && !rectangle.Intersects(masked.Bounds)) continue;
                var texture = Block(visual, block, layout, sourceX, sourceY, bounds);
                if (prepare) continue;
                // Reuse the existing block resource; split its nine tile regions by the
                // retained VDP priority bit instead of lifting an entire plane above actors.
                int count = highPriority is null ? 1 : 9;
                for (int tile = 0; tile < count; tile++)
                {
                    int word = visual.Blocks[block][tile];
                    if (highPriority is { } high && ((word & 0x8000) != 0) != high) continue;
                    var tileOffset = highPriority is null ? Vector2.Zero : new Vector2(tile % 3 * 8, tile / 3 * 8);
                    var region = new Rect2(rectangle.Position + tileOffset * _scale,
                        Vector2.One * (highPriority is null ? 24 : 8) * _scale);
                    var clipped = region.Intersection(_screen);
                    if (clipped.Size.X <= 0 || clipped.Size.Y <= 0) continue;
                    foreach (var mask in actor?.Ink ?? [_screen])
                    {
                        if (!clipped.Intersects(mask)) continue;
                        var covered = clipped.Intersection(mask);
                        if (expected?.Add((block, tile, word)) == true)
                            required!.Add(new(visual.Map.Value, block, tile, word, sourceX, sourceY));
                        // The map uses nearest filtering. A screen or actor clip crops the
                        // destination but must preserve the tile's texel coordinates. Godot's
                        // half-texel UV clamp would shift samples at fractional clip edges.
                        const bool clipUv = false;
                        texture.DrawRectRegion(FieldCanvas, covered,
                            ExplorationRasterImages.TextureRegion(new(tileOffset + (covered.Position - region.Position) / _scale, covered.Size / _scale), texture),
                            clipUV: clipUv);
                        if (_layoutRegion is { } requested && requested.HasPoint(new(sourceX, sourceY)))
                        {
                            if (_layoutUses!.Count >= LayoutUseLimit) _layoutOverflow = true;
                            else _layoutUses.Add(new { sourceX, sourceY, block, tile = highPriority is null ? (int?)null : tile,
                                words = highPriority is null ? visual.Blocks[block].Select(value => (int)value).ToArray() : [word],
                                resourceIdentity = texture.GetInstanceId().ToString(), selector = _resourceSelectors[texture],
                                pass, overlay, clipUv, layer = actor is not null ? "occlusion" : overlay ? "foreground" : "background",
                                highPriority, subject = actor?.Entity.Value, offsetX = offset.X, offsetY = offset.Y,
                                x = covered.Position.X, y = covered.Position.Y, width = covered.Size.X, height = covered.Size.Y,
                                textureX = tileOffset.X + (covered.Position.X - region.Position.X) / _scale,
                                textureY = tileOffset.Y + (covered.Position.Y - region.Position.Y) / _scale,
                                textureWidth = covered.Size.X / _scale, textureHeight = covered.Size.Y / _scale });
                        }
                        draws++;
                        if (used?.Add((block, tile, word)) == true)
                            resources!.Add(new(_resourceSelectors[texture], texture.GetInstanceId().ToString(), block, tile, word));
                        if (_observeCamera) first ??= new { sourceX, sourceY, block, tile, word,
                            texture = texture.GetInstanceId().ToString(), selector = _resourceSelectors[texture],
                            x = covered.Position.X, y = covered.Position.Y,
                            width = covered.Size.X, height = covered.Size.Y };
                        if (actor is { } painted)
                            overlaps?.Add(new { entity = painted.Entity.Value, sourceX, sourceY, block, tile, word,
                                texture = texture.GetInstanceId().ToString(), x = covered.Position.X, y = covered.Position.Y,
                                width = covered.Size.X, height = covered.Size.Y });
                    }
                }
            }
        return _observeCamera ? new(origin.X, origin.Y, offset.X, offset.Y, highPriority, pass,
            actor?.Entity.Value, draws, first, overlaps!, required, resources) : null;
    }

    private sealed record MapRequirement(string map, int block, int tile, int word, int sourceX, int sourceY);
    private sealed record MapUse(object selector, string resourceIdentity, int block, int tile, int word);
    private sealed record LayerDraw(float x, float y, int offsetX, int offsetY, bool? highPriority, int pass,
        string? subject, int draws, object? first, List<object> overlaps, List<MapRequirement>? required, List<MapUse>? resources)
    {
        internal object Geometry() => new { x, y, offsetX, offsetY, highPriority, pass, subject, draws, first, overlaps };
    }

    private ImageTexture Block(ExplorationMapVisual visual, int block, WorkingMapLayout layout, int x, int y, Rect2I bounds)
    {
        var variant = BlockVariant(visual, layout, x, y, bounds, out bool contextual);
        var texture = _mapTextures.Block(visual, block, variant);
        _resourceSelectors.TryAdd(texture, new { kind = "map-block", map = visual.Map.Value, block, contextual, pixels = texture.GetWidth() });
        return texture;
    }

    private static int? LayerBlock(WorkingMapLayout layout, int x, int y, bool overlay)
    {
        if (x is < 0 or > 63 || y is < 0 or > 63) return null;
        int block = layout[x, y] & 0x3FF;
        return block == 0 && (overlay || layout.BlankBlockZero) ? null : block;
    }

    private ExplorationRaster? BlockVariant(ExplorationMapVisual visual, WorkingMapLayout layout,
        int x, int y, Rect2I bounds, out bool contextual) =>
        MapBlockTextures.Variant(visual, Painted(visual.Map), layout, x, y, bounds, _terrainPhase, out contextual,
            _mapTextures.HdPaletteBank);

    private static int AnimationHalf(ExplorationEntity entity) =>
        (sbyte)entity.Motion.AnimationCounter >= (entity.Sprite is 252 or 254 or 255 ? 16 : 15) ? 1 : 0;

    private ImageTexture Sprite(ExplorationEntity entity, bool nod, MapId map, int headShift = 0)
    {
        if (_visuals is null || entity.Sprite is not { } sprite || !_visuals.Sprites.TryGetValue(sprite, out var visual))
            throw new InvalidOperationException("entity-sprite-binding");
        int direction = entity.Motion.Facing switch { 1 => 0, 3 => 2, _ => 1 };
        int frameSize = visual.Directions[0].Height;
        int half = AnimationHalf(entity);
        int orientation = entity.Motion.FlagsB & 3;
        int size = entity.RenderSize;
        bool shadowless = entity.ShadowRemovedAt == entity.SpriteRequest;
        string? graphics = _spriteGraphics.GetValueOrDefault(entity.SpriteSlot);
        var original = graphics is null ? visual.Directions :
            visual.Graphics?.GetValueOrDefault(graphics) ?? throw new InvalidOperationException("shared-sprite-graphics-binding");
        var variant = graphics is null ? visual.HdDirections : visual.HdGraphics?.GetValueOrDefault(graphics);
        bool hd = _settings.GraphicsMode == "hd" && variant is not null;
        var key = (sprite, direction, half, nod, headShift, orientation, size, hd, shadowless, graphics, SceneActorOffset);
        if (_sprites.TryGetValue(key, out var texture)) return texture;
        var directions = hd ? variant! : original;
        using var sheet = ExplorationRasterImages.Open(directions[direction]);
        int density = sheet.GetHeight() / frameSize;
        using var image = sheet.GetRegion(new(half * sheet.GetHeight(), 0, sheet.GetHeight(), sheet.GetHeight()));
        if (shadowless)
        {
            using var originalSheet = ExplorationRasterImages.Open(original[direction]);
            using var originalFrame = originalSheet.GetRegion(new(half * frameSize, 0, frameSize, frameSize));
            ExplorationStoryEffects.RemoveShadow(image, originalFrame);
        }
        ExplorationStoryEffects.Transform(image, orientation, size);
        ExplorationStoryEffects.ShiftHead(image, headShift);
        if (nod)
        {
            // sub_45D70 moves the central head band down one pixel and clears the top tile row.
            using var head = image.GetRegion(new(7 * density, 0, 10 * density, 12 * density));
            image.BlitRect(head, new(0, 0, head.GetWidth(), head.GetHeight()), new(7 * density, density));
            image.FillRect(new(0, 0, 24 * density, density), Colors.Transparent);
        }
        OffsetSprite(image, SceneActorOffset);
        _sprites[key] = texture = ImageTexture.CreateFromImage(image);
        _resourceSelectors[texture] = new { kind = "entity", sprite, graphics, direction, half, nod, orientation, size, hd,
            paletteOffset = SceneActorOffset, pixels = image.GetWidth() };
        List<Rect2> ink = [];
        for (int y = 0; y < frameSize; y++)
            for (int x = 0; x < frameSize;)
            {
                if (image.GetPixel(x * density + density / 2, y * density + density / 2).A == 0) { x++; continue; }
                int start = x++;
                while (x < frameSize && image.GetPixel(x * density + density / 2, y * density + density / 2).A != 0) x++;
                ink.Add(new(start, y, x - start, 1));
            }
        _spriteInk[texture] = ink;
        return texture;
    }

    public void Dispose()
    {
        ReleaseTransition();
        _palette.Dispose();
        foreach (var texture in _sprites.Values.Concat(_portraits.Values)) texture.Dispose();
        _mapTextures.Dispose();
    }
}
