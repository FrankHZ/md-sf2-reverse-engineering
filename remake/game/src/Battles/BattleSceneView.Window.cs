using Godot;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Battles;

internal sealed partial class BattleSceneView
{
    private Panel? _previewFrame;
    internal bool WindowedPreview => _previewFrame is not null;

    // Called once on a newly mounted authored preview. Clip only the world artwork.
    // The reader, cards and action hints keep their existing logical UI coordinates.
    internal void EnableWindowPreview()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.TopLeft);
        ZIndex = 5; // Above the board's markers and cursor, below the battle UI canvas.
        var border = StoryTheme.PanelFrame();
        border.DrawCenter = false;
        _previewFrame = new Panel { Name = "CloseUpFrame", MouseFilter = MouseFilterEnum.Ignore, ZIndex = 5 };
        _previewFrame.AddThemeStyleboxOverride("panel", border);
        _sceneBlack.AddChild(_previewFrame);
        ArrangeCanvas();
    }

    private void ArrangeCanvas()
    {
        var rawViewport = GetViewportRect();
        var viewport = rawViewport.Size;
        float uiScale = PresentationCanvas.UiScale(rawViewport);
        float scale = MathF.Min(viewport.X / 256, viewport.Y / 224);
        if (_previewFrame is { } frame)
        {
            // Fit AttackSpellView's public diagram band (y=44..166) between the cards.
            const float zoom = 2.5f;
            const int inset = StoryFrameArt.Margin;
            frame.Size = new(256 * zoom + 2 * inset, 122 * zoom + 2 * inset);
            frame.Scale = Vector2.One * uiScale;
            Size = frame.Size * uiScale;
            Position = new((viewport.X - Size.X) / 2, StoryTheme.GameplayInset * uiScale);
            scale = zoom * uiScale;
            _canvas.Position = new Vector2(inset, inset - 44 * zoom) * uiScale;
        }
        else
            _canvas.Position = (viewport - new Vector2(256, 224) * scale) / 2;
        _canvas.Scale = new(scale, scale);
        // Place captions in the logical UI canvas, aligned with the top of the diagram's artwork band.
        var position = (Position + _canvas.Position + new Vector2(0, 44 * scale + 8)) / uiScale;
        foreach (var caption in new[] { _aura.Caption, _laser.Caption })
        {
            caption.Position = position;
            caption.Size = new(256 * scale / uiScale, 0);
        }
    }
}
