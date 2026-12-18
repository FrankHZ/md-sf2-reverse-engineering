using Godot;

namespace Sf2.Remake.GodotAdapter.UI;

// Three viewport-sized composition boundaries, not an input or scene owner.
// World-local Z stays on canvas 0 (native viewport pixels); UI canvases 1..3 run in a
// decoupled logical UI coordinate space scaled cleanly for high-resolution clients.
internal sealed partial class PresentationCanvas : CanvasLayer
{
    internal const int Battle = 1, Field = 2, Host = 3;
    internal static readonly Vector2 DesignSize = new(1920, 1080);
    private Control? _owner;
    private Control _content = null!;
    private Viewport? _viewport;

    internal static Control Mount(Node owner, string name, int layer)
    {
        var canvas = new PresentationCanvas { Name = name, Layer = layer, _owner = owner as Control };
        var content = new Control { Name = "Content", MouseFilter = Control.MouseFilterEnum.Ignore };
        canvas._content = content;
        canvas.AddChild(content);
        owner.AddChild(canvas);
        canvas.SyncScale();
        return content;
    }

    internal static float UiScale(Rect2 viewport) =>
        viewport.Size.X > DesignSize.X && viewport.Size.Y > DesignSize.Y
            ? Mathf.Min(viewport.Size.X / DesignSize.X, viewport.Size.Y / DesignSize.Y)
            : 1f;

    internal static float UiScale(CanvasItem node) => UiScale(node.GetViewportRect());

    internal static float UiScale(Viewport viewport) => UiScale(viewport.GetVisibleRect());

    internal static Rect2 UiRect(Rect2 viewport)
    {
        float scale = UiScale(viewport);
        var size = viewport.Size / scale;
        if (scale > 1f) size = new(MathF.Max(DesignSize.X, size.X), MathF.Max(DesignSize.Y, size.Y));
        return new(Vector2.Zero, size);
    }

    internal static Rect2 UiRect(CanvasItem node) => UiRect(node.GetViewportRect());

    internal static Rect2 UiRect(Viewport viewport) => UiRect(viewport.GetVisibleRect());

    internal static Vector2 ToUiPoint(Rect2 viewport, Vector2 viewportPoint) =>
        viewportPoint / UiScale(viewport);

    internal static Rect2 WorldRectToUi(Rect2 viewport, Rect2 worldRect)
    {
        float scale = UiScale(viewport);
        return new(worldRect.Position / scale, worldRect.Size / scale);
    }

    internal static void WithUiInput(Rect2 viewport, InputEvent input, Action<InputEvent> handler)
    {
        float scale = UiScale(viewport);
        if (Mathf.IsEqualApprox(scale, 1f) || input is not InputEventMouse)
        {
            handler(input);
            return;
        }
        using var transformed = input.XformedBy(Transform2D.Identity.Scaled(new(1f / scale, 1f / scale)));
        handler(transformed);
    }

    internal static bool WithUiInput(Rect2 viewport, InputEvent input, Func<InputEvent, bool> handler)
    {
        float scale = UiScale(viewport);
        if (Mathf.IsEqualApprox(scale, 1f) || input is not InputEventMouse) return handler(input);
        using var transformed = input.XformedBy(Transform2D.Identity.Scaled(new(1f / scale, 1f / scale)));
        return handler(transformed);
    }

    // Horizontal safe zone caps ultrawide HUD reach at 1920 logical units while preserving full logical UI height.
    internal static Rect2 MenuArea(Rect2 uiRect)
    {
        float width = Mathf.Min(DesignSize.X, uiRect.Size.X);
        return new(uiRect.Position.X + (uiRect.Size.X - width) / 2f, uiRect.Position.Y, width, uiRect.Size.Y);
    }

    internal static Rect2 ActionBarRect(Rect2 uiRect, float height = StoryTheme.ActionBarHeight)
    {
        var area = MenuArea(uiRect);
        float width = Mathf.Min(StoryTheme.ActionBarMaxWidth, area.Size.X - 2 * StoryTheme.GameplayInset);
        return new(area.GetCenter().X - width / 2f, area.End.Y - StoryTheme.ActionBarBottomInset - height, width, height);
    }

    internal static Rect2 ActionBarReservation(Rect2 uiRect, float height = StoryTheme.ActionBarHeight) =>
        ActionBarRect(uiRect, height).GrowSide(Side.Top, StoryTheme.ActionBarGap);

    // Top-right persistent SystemMenuEntry has moved into the bottom ActionHintBar; no top-right tax remains.
    internal static Rect2 MenuReservation(Rect2 uiRect, Vector2? minimum = null) => default;

    internal static float ClearMenuTop(Rect2 bounds, Rect2 reservation) =>
        reservation.HasArea() && bounds.Intersects(reservation) ? reservation.End.Y : bounds.Position.Y;

    internal static void SyncAll(Node root)
    {
        foreach (var child in root.FindChildren("*", "CanvasLayer", true, false))
            if (child is PresentationCanvas layer) layer.SyncScale();
    }

    public override void _EnterTree()
    {
        if (_owner is not null) _owner.VisibilityChanged += SyncVisibility;
        _viewport = GetViewport();
        if (_viewport is not null) _viewport.SizeChanged += SyncScale;
        SyncVisibility();
        SyncScale();
    }

    public override void _Ready()
    {
        SyncVisibility();
        SyncScale();
    }

    private void SyncVisibility() => Visible = _owner?.IsVisibleInTree() ?? true;

    private void SyncScale()
    {
        var viewport = GetViewport();
        if (viewport is null || _content is null) return;
        var raw = viewport.GetVisibleRect();
        float scale = UiScale(raw);
        var nextScale = new Vector2(scale, scale);
        if (!Scale.IsEqualApprox(nextScale)) Scale = nextScale;
        var uiSize = UiRect(raw).Size;
        if (_content.Position != Vector2.Zero) _content.Position = Vector2.Zero;
        if (!_content.Size.IsEqualApprox(uiSize)) _content.Size = uiSize;
        // Rasterize dynamic fonts at physical viewport pixel density when UI layers are scaled up.
        float targetOversampling = scale > 1.001f ? scale : 0f;
        if (!Mathf.IsEqualApprox(viewport.OversamplingOverride, targetOversampling))
            viewport.OversamplingOverride = targetOversampling;
    }

    public override void _ExitTree()
    {
        if (_owner is not null) _owner.VisibilityChanged -= SyncVisibility;
        if (_viewport is not null && GodotObject.IsInstanceValid(_viewport)) _viewport.SizeChanged -= SyncScale;
        _viewport = null;
    }
}
