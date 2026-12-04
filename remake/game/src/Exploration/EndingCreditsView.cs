using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal sealed class EndingCreditsWindow(Control fieldUi)
{
    private EndingCreditsView? _view;
    private Guid _session;
    internal object? Mount { get; private set; }
    internal object? Removal { get; private set; }
    internal object? Draw => _view?.Submitted;

    internal CompletePresentation? Update(SessionSnapshot current, ExplorationVisuals? visuals)
    {
        if (_session != current.SessionId) { Reset(); _session = current.SessionId; }
        if (current.Story.Wait is not EndingCreditsWait wait) return null;
        if (_view is null)
        {
            if (wait.Phase != EndingCreditsPhase.AwaitMount) return null;
            _view = new() { Name = "EndingCredits", Visuals = visuals! };
            fieldUi.AddChild(_view);
            fieldUi.MoveChild(_view, fieldUi.GetNode<Control>("FailurePanel").GetIndex());
            _view.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        }
        _view.Project(current, wait);
        if (_view.DrawnToken != wait.Token) return null;
        if (wait.Phase == EndingCreditsPhase.AwaitMount)
        {
            Mount = _view.Submitted;
            return new(wait.Token, PresentationCueKind.EndingCredits);
        }
        if (wait.Phase == EndingCreditsPhase.AwaitRemoval)
        {
            var final = _view.Submitted;
            Detach();
            Removal = new { session = _session, current.Revision, token = wait.Token.Value, final, attached = false };
            return new(wait.Token, PresentationCueKind.EndingCredits);
        }
        return null;
    }

    internal void Detach()
    {
        if (_view is null) return;
        fieldUi.RemoveChild(_view);
        _view.Free();
        _view = null;
    }

    internal void Reset() { Detach(); Mount = Removal = null; }
}

internal sealed partial class EndingCreditsView : Control
{
    internal ExplorationVisuals Visuals { get; init; } = null!;
    private EndingCreditsDefinition Credits => Visuals.EndingCredits!;
    private EndingCreditsWait? _wait;
    private Guid _session;
    private long _revision, _tick;
    private ImageTexture? _atlas, _portrait;
    private Image? _source;
    private int _atlasOffset = 1, _portraitOffset = 1, _portraitId = -1;
    internal object? Submitted { get; private set; }
    internal WaitToken? DrawnToken { get; private set; }
    private static readonly Rect2 Screen = new(0, 0, 256, 224);

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
    }

    internal void Project(SessionSnapshot current, EndingCreditsWait wait)
    {
        if (_revision == current.Revision && _wait is not null) return;
        _session = current.SessionId;
        _revision = current.Revision;
        _tick = current.Story.SimulationTick;
        _wait = wait;
        QueueRedraw();
    }

    private void PrepareAtlas(int offset)
    {
        if (_atlasOffset == offset) return;
        using var image = Image.CreateEmpty(128, 64, false, Image.Format.Rgba8);
        var colors = Credits.FontColors.Select(word => EndingKissView.ColorWord(ScenePaletteState.Offset(word, offset))).ToArray();
        colors[0] = Colors.Transparent;
        for (int g = 0; g < 64; g++)
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 8; x++)
                    image.SetPixel((g % 16) * 8 + x, (g / 16) * 16 + y, colors[Credits.FontIndices[g * 128 + y * 8 + x]]);
        if (_atlas is null) _atlas = ImageTexture.CreateFromImage(image);
        else _atlas.Update(image);
        _atlasOffset = offset;
    }

    private void PreparePortrait(int id, int offset)
    {
        if (_portraitId != id)
        {
            _source?.Dispose();
            using var raster = ExplorationRasterImages.Open(Visuals.Portraits[id].Raster);
            _source = raster.GetRegion(new Rect2I(0, 0, 48, 64));
            _source.Convert(Image.Format.Rgba8);
            _portraitId = id;
            _portraitOffset = 1;
        }
        if (_portraitOffset == offset) return;
        using var image = _source!.GetRegion(new Rect2I(0, 0, 48, 64));
        if (offset < 0)
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 48; x++)
                {
                    var pixel = image.GetPixel(x, y);
                    ushort word = (ushort)(Md(pixel.R) | Md(pixel.G) << 4 | Md(pixel.B) << 8);
                    var faded = EndingKissView.ColorWord(ScenePaletteState.Offset(word, offset));
                    image.SetPixel(x, y, new Color(faded, pixel.A));
                }
        if (_portrait is null) _portrait = ImageTexture.CreateFromImage(image);
        else _portrait.Update(image);
        _portraitOffset = offset;
    }

    private static int Md(float channel) => 2 * Mathf.RoundToInt(channel * 7);

    // Clip in logical coordinates, including the part wrapped across the 256-pixel plane.
    private bool Piece(Texture2D texture, Rect2 source, Vector2 at, Vector2 origin, float scale)
    {
        var clipped = Screen.Intersection(new Rect2(at, source.Size));
        if (!clipped.HasArea()) return false;
        DrawTextureRectRegion(texture, new(origin + clipped.Position * scale, clipped.Size * scale),
            new(source.Position + clipped.Position - at, clipped.Size));
        return true;
    }

    private bool Wrapped(Texture2D texture, Rect2 source, int x, int y, Vector2 origin, float scale)
    {
        bool drawn = Piece(texture, source, new(x, y), origin, scale);
        if (x + source.Size.X > 256) drawn |= Piece(texture, source, new(x - 256, y), origin, scale);
        if (y + source.Size.Y > 256)
        {
            drawn |= Piece(texture, source, new(x, y - 256), origin, scale);
            if (x + source.Size.X > 256) drawn |= Piece(texture, source, new(x - 256, y - 256), origin, scale);
        }
        return drawn;
    }

    public override void _Draw()
    {
        if (_wait is not { } wait) return;
        DrawRect(new(Vector2.Zero, Size), Colors.Black);
        float scale = Mathf.Min(Size.X / 256, Size.Y / 224);
        var origin = (Size - Screen.Size * scale) / 2;
        PrepareAtlas(wait.DisplayOffset);
        int px = wait.BackgroundH & 255, py = -wait.BackgroundV & 255;
        bool portraitDrawn = false;
        if (wait.Portrait is { } member)
        {
            PreparePortrait(member.Portrait, Math.Max(-7, wait.PortraitOffset + wait.DisplayOffset));
            portraitDrawn = Wrapped(_portrait!, new(0, 0, 48, 64), px, py, origin, scale);
        }
        int glyphs = 0;
        object? first = null;
        for (int slot = 0; slot < wait.Rows.Count; slot++)
        {
            if (wait.Rows[slot] is not { } line) continue;
            int y = (16 * slot - wait.ForegroundV) & 255;
            for (int c = 0; c < line.Text.Length; c++)
            {
                int glyph = line.Text[c] - 0x20, x = (c + line.Column) * 8;
                if (!Wrapped(_atlas!, new(glyph % 16 * 8, glyph / 16 * 16, 8, 16), x, y, origin, scale)) continue;
                first ??= new { row = slot * 2, line.Column, glyph, x, y };
                glyphs++;
            }
        }
        DrawnToken = wait.Token;
        Submitted = new { session = _session, revision = _revision, tick = _tick, phase = wait.Phase.ToString(),
            token = wait.Token.Value, frame = Engine.GetProcessFrames(), wait.Age, wait.DisplayOffset,
            wait.StaffCursor, wait.ForegroundV, glyphs, first, atlas = _atlas!.GetInstanceId().ToString(),
            wait.BackgroundH, wait.BackgroundV, portrait = wait.Portrait, wait.PortraitOffset,
            px, py, portraitDrawn, width = _portrait?.GetWidth(), height = _portrait?.GetHeight(),
            texture = _portrait?.GetInstanceId().ToString() };
    }

    public override void _ExitTree()
    {
        _source?.Dispose(); _atlas?.Dispose(); _portrait?.Dispose();
    }
}
