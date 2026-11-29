using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.GodotAdapter.Maps;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal sealed partial class ExplorationPresentation
{
    private readonly ExplorationDefinition _definition;
    private CanvasGroup? _outgoing;
    private Color _incomingTint;
    private MapBlockTextures? _retainedTerrain;
    private bool _drawingOutgoing;
    private Rid _heldCanvas;
    private Rid FieldCanvas => _drawingOutgoing ? _heldCanvas : _owner.GetCanvasItem();
    private SessionSnapshot? _captureField;
    private FieldDissolve? _dissolve;
    private Vector2 _projectionOrigin, _fromPoint, _captureSize;
    private bool _incomingPopulated;
    private readonly List<object> _transitionSamples = [];
    private bool _sampledBlend;
    private int _outgoingRedraws;
    internal IReadOnlyList<object> TransitionEvidence => _transitionSamples;

    internal void ObserveTransition(SessionSnapshot before, SessionResult result)
    {
        if (result.Failure is not null || result.Snapshot.SessionId != before.SessionId ||
            result.Snapshot.Exploration is null || result.Snapshot.CanWaitAtInput)
        {
            ReleaseTransition();
            return;
        }
        foreach (var row in result.Observations)
        {
            if (row.Kind != "program-instruction" || row.Program is not { } at) continue;
            if (row.Detail == nameof(FieldDissolve) &&
                _definition.Programs[at.Program].Instructions[at.Instruction] is FieldDissolve dissolve)
                BeginTransition(before, dissolve);
            if (_outgoing is not null && row.Detail == nameof(LoadSceneEntities))
                _incomingPopulated = true;
        }
    }

    private bool ProjectOutgoingOnly()
    {
        if (_drawingOutgoing || _outgoing is null || _incomingPopulated) return false;
        var viewport = _owner.GetViewportRect().Size;
        float scale = Mathf.Max(viewport.X / _captureSize.X, viewport.Y / _captureSize.Y);
        _outgoing.Scale = Vector2.One * scale;
        _outgoing.Position = ((viewport - _captureSize * scale) / 2).Round();
        return true;
    }

    private void BeginTransition(SessionSnapshot before, FieldDissolve dissolve)
    {
        ReleaseTransition();
        if (before.Exploration is null) return;
        _dissolve = dissolve;
        _captureField = before;
        _captureSize = _owner.GetViewportRect().Size;
        _incomingTint = _owner.SelfModulate;
        // Composite the retained terrain, actors and effects before applying one
        // opacity. Per-command alpha would accumulate where their ink overlaps.
        _outgoing = new CanvasGroup { Name = "OutgoingField", TopLevel = true, ZIndex = 1,
            ClearMargin = 0, FitMargin = 0,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        _owner.AddChild(_outgoing);
        _heldCanvas = RenderingServer.CanvasItemCreate();
        RenderingServer.CanvasItemSetParent(_heldCanvas, _outgoing.GetCanvasItem());
        _outgoing.Draw += DrawOutgoing;
        _owner.VisibilityChanged += SyncTransitionVisibility;
        SyncTransitionVisibility();
        _outgoing.QueueRedraw();
    }

    private void DrawOutgoing()
    {
        if (_captureField is not { Exploration: { } world } snapshot)
        {
            _outgoingRedraws++;
            return;
        }
        // Submit the outgoing world once into its own canvas, reusing the live
        // sprite and terrain textures. Godot retains those drawing commands.
        _drawingOutgoing = true;
        try
        {
            if (!Draw(world, snapshot)) Error ??= "field-transition-source";
            if (Error is not null) { ReleaseTransition(); return; }
            _fromPoint = Anchor(_dissolve!.From, _projectionOrigin);
            _retainedTerrain = _mapTextures;
            SampleTransition("outgoing", world.Map.Value, 0, _fromPoint);
        }
        finally { _drawingOutgoing = false; _captureField = null; }
    }

    private static Vector2 Anchor(Sf2.Remake.Domain.Maps.MapPosition cell, Vector2 origin) =>
        (new Vector2(cell.X * 24 + 12, cell.Y * 24 + 4) - origin) * WorldViewportLayout.PixelScale;

    private void FrameTransition(SessionSnapshot snapshot, Vector2 origin, Vector2 viewport)
    {
        _projectionOrigin = origin;
        if (_drawingOutgoing || _outgoing is null || _dissolve is null || !_incomingPopulated || _captureField is not null) return;
        float mix = Mathf.Clamp(_owner.Modulate.R, 0, 1);
        var to = Anchor(_dissolve.To, origin);
        var shift = (viewport - _captureSize) / 2;
        var contact = (_fromPoint + shift).Lerp(to, mix);
        var outgoingScale = CoverScale(_captureSize, viewport, _fromPoint, contact);
        _outgoing.Scale = Vector2.One * outgoingScale;
        _outgoing.Position = (contact - _fromPoint * outgoingScale).Round();
        _outgoing.SelfModulate = new Color(1, 1, 1, 1 - mix);
        // The host's black-fade modulation still serves its children and the
        // fade service. Neutralize just the incoming field's RGB multiplier:
        // source-over already gives it a weight of mix. At zero it is covered.
        float gain = mix > 0 ? 1 / mix : 1;
        _owner.SelfModulate = _incomingTint * new Color(gain, gain, gain);
        if (!_sampledBlend && mix is > 0 and < 1)
        {
            SampleTransition("blend", snapshot.Exploration!.Map.Value, mix, contact);
            _sampledBlend = true;
        }
        if (mix >= 1)
        {
            SampleTransition("arrived", snapshot.Exploration!.Map.Value, mix, to);
            ReleaseTransition();
        }
        else
        {
            float scale = CoverScale(viewport, viewport, to, contact);
            _owner.DrawSetTransform((contact - to * scale).Round(), 0, Vector2.One * scale);
        }
    }

    // Scale about the matched landmark just enough to keep the viewport covered
    // as the two origins exchange ownership. Both layers retain their aspect.
    private static float CoverScale(Vector2 size, Vector2 viewport, Vector2 anchor, Vector2 contact)
    {
        static float Edge(float extent, float span) => span > 0 ? extent / span : 1;
        return Mathf.Max(1, Mathf.Max(Mathf.Max(Edge(contact.X, anchor.X), Edge(contact.Y, anchor.Y)),
            Mathf.Max(Edge(viewport.X - contact.X, size.X - anchor.X),
                Edge(viewport.Y - contact.Y, size.Y - anchor.Y))));
    }

    private static long TerrainBytes(MapBlockTextures? cache) => cache?.Textures.Sum(texture =>
        (long)texture.GetWidth() * texture.GetHeight() * 4) ?? 0;

    private void SampleTransition(string draw, string map, float mix, Vector2 point)
    {
        if (_observeCamera && _transitionSamples.Count < 24)
            _transitionSamples.Add(new { draw, map, mix, frame = Engine.GetProcessFrames(),
                outgoingRedraws = _outgoingRedraws, visible = _outgoing?.IsVisibleInTree(),
                retainedTerrainBytes = TerrainBytes(_retainedTerrain),
                activeTerrainBytes = _retainedTerrain == _mapTextures ? 0 : TerrainBytes(_mapTextures),
                x = point.X, y = point.Y, width = _captureSize.X, height = _captureSize.Y });
    }

    private void SyncTransitionVisibility()
    {
        if (_outgoing is not null) _outgoing.Visible = _owner.IsVisibleInTree();
    }

    private void ReleaseTransition()
    {
        _captureField = null;
        _dissolve = null;
        _incomingPopulated = _sampledBlend = false;
        _outgoingRedraws = 0;
        if (_outgoing is null) return;
        _owner.SelfModulate = _incomingTint;
        _owner.VisibilityChanged -= SyncTransitionVisibility;
        _outgoing.Draw -= DrawOutgoing;
        _outgoing.Hide();
        // The host canvas is borrowed. Only this server item is ours to free;
        // release it before dropping the terrain cache and cached actor textures.
        RenderingServer.FreeRid(_heldCanvas);
        _heldCanvas = default;
        _outgoing.QueueFree();
        if (_retainedTerrain != _mapTextures) _retainedTerrain?.Dispose();
        _retainedTerrain = null;
        _outgoing = null;
    }
}
