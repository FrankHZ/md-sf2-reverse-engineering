using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;

namespace Sf2.Remake.GodotAdapter.Exploration;

// Only these two delivery edges are host-owned. The script owns elapsed steps and the palette.
internal sealed class EndingKissWindow(Control fieldUi)
{
    private EndingKissView? _view;
    private Guid _session;
    internal object? DrawFacts { get; private set; }
    internal object? MountFacts { get; private set; }

    internal CompletePresentation? Update(SessionSnapshot current, EndingKissPicture? picture)
    {
        if (_session != current.SessionId) { Reset(); _session = current.SessionId; }
        if (current.Story.Wait is not EndingKissWait wait) return null;
        if (wait.Phase == EndingKissPhase.AwaitRemoval)
        {
            if (_view is null) return null;
            Detach();
            DrawFacts = new { token = wait.Token.Value, visible = false, textureAttached = false };
            return new(wait.Token, PresentationCueKind.EndingKiss);
        }
        if (_view is null)
        {
            _view = new EndingKissView { Name = "EndingKiss", Picture = picture! };
            fieldUi.AddChild(_view);
            fieldUi.MoveChild(_view, 0);
            _view.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        }
        _view.Project(wait);
        DrawFacts = _view.LastDraw;
        if (wait.Phase == EndingKissPhase.AwaitMount && _view.DrawnToken == wait.Token)
        {
            MountFacts = DrawFacts;
            return new(wait.Token, PresentationCueKind.EndingKiss);
        }
        return null;
    }

    private void Detach()
    {
        if (_view is null) return;
        fieldUi.RemoveChild(_view);
        _view.Free();
        _view = null;
    }

    internal void Reset() { Detach(); DrawFacts = MountFacts = null; }
}

internal sealed partial class EndingKissView : Control
{
    internal EndingKissPicture Picture { get; init; } = null!;
    private readonly byte[] _slots = new byte[EndingKissPicture.Width * EndingKissPicture.Height];
    private readonly ushort[] _colors = new ushort[16];
    private Image? _image;
    private ImageTexture? _texture;
    private EndingKissWait? _wait;
    private int _appliedPass, _submitted;
    internal WaitToken? DrawnToken { get; private set; }
    internal object? LastDraw { get; private set; }

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
        _image = Image.CreateEmpty(EndingKissPicture.Width, EndingKissPicture.Height, false, Image.Format.Rgba8);
        _image.Fill(Colors.Transparent);
        _texture = ImageTexture.CreateFromImage(_image);
    }

    internal void Project(EndingKissWait wait)
    {
        if (_wait == wait) return;
        _wait = wait;
        QueueRedraw();
    }

    internal static Color ColorWord(ushort color) =>
        new((color & 14) / 14f, ((color >> 4) & 14) / 14f, ((color >> 8) & 14) / 14f);

    private void Paint(int pixel)
    {
        int index = _slots[pixel];
        _image!.SetPixel(pixel % EndingKissPicture.Width, pixel / EndingKissPicture.Width,
            index == 0 ? Colors.Transparent : ColorWord(_colors[index]));
    }

    public override void _Draw()
    {
        if (_wait is not { } wait || _texture is null) return;
        bool paletteChanged = false;
        for (int i = 0; i < _colors.Length; i++)
        {
            ushort color = wait.PictureColor(Picture.Colors[i]);
            paletteChanged |= _colors[i] != color;
            _colors[i] = color;
        }
        if (paletteChanged && _submitted > 0)
            for (int i = 0; i < _slots.Length; i++)
                if (_slots[i] != 0) Paint(i);
        bool dirty = paletteChanged || _appliedPass < wait.FillPass;
        while (_appliedPass < wait.FillPass)
        {
            _appliedPass++;
            for (int tile = 0; tile < EndingKissPicture.TileCount; tile++)
            {
                int pixel = Picture.PixelAt(_appliedPass, tile);
                _slots[pixel] = Picture.Indices[pixel];
                Paint(pixel);
                _submitted++;
            }
        }
        if (dirty) _texture.Update(_image);
        float scale = Mathf.Min(Size.X / 256, Size.Y / 224);
        var origin = (Size - new Vector2(256, 224) * scale) / 2;
        var rect = new Rect2(origin + new Vector2(56, 56) * scale, new Vector2(144, 112) * scale);
        var frame = ColorWord(wait.ActorTint);
        // An inset outline confines the frame to the one-tile margin. Untouched
        // texels and source index zero continue to show the field underneath.
        DrawRect(rect.Grow(-4 * scale), new Color(0.16f, 0.13f, 0.10f) * frame, false, 8 * scale);
        DrawRect(rect.Grow(-2 * scale), new Color(0.88f, 0.76f, 0.53f) * frame, false, 2 * scale);
        DrawTextureRect(_texture, new Rect2(origin + new Vector2(64, 64) * scale, new Vector2(128, 96) * scale), false);
        DrawnToken = wait.Token;
        LastDraw = new { resource = "endingKiss", token = wait.Token.Value, elapsed = wait.Elapsed,
            visible = IsVisibleInTree(), x = rect.Position.X, y = rect.Position.Y, width = rect.Size.X, height = rect.Size.Y,
            appliedPass = _appliedPass, submittedTexels = _submitted, texture = _texture.GetInstanceId().ToString(),
            frameTint = frame.ToHtml(false), pictureColors = _colors.ToArray() };
    }

    public override void _ExitTree()
    {
        _texture?.Dispose(); _texture = null;
        _image?.Dispose(); _image = null;
    }
}
