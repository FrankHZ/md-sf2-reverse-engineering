using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal sealed partial class EndingWitchView : Control
{
    internal EndingWitchDefinition Art { get; init; } = null!;
    internal Guid Session { get; init; }
    private EndingWitchState? _pending, _raster;
    private WaitToken? _token;
    private long _revision;
    private int? _text;
    private string _locale = "";
    private ImageTexture? _background, _overlay;
    private readonly byte[] _pixels = new byte[256 * 224 * 4];
    internal (WaitToken? Token, EndingPhase Phase) Drawn { get; private set; }
    internal object? Submitted { get; private set; }

    internal void Project(SessionSnapshot current, string locale)
    {
        var token = current.Story.Wait?.Token;
        if (_revision == current.Revision && _locale == locale) return;
        _pending = current.Story.Ending;
        _revision = current.Revision; _token = token; _locale = locale;
        _text = (current.Story.TextWindow as OpenTextWindow)?.Text;
        QueueRedraw();
    }

    private static ushort ColorAt(EndingWitchMaterial material, EndingWitchState state, int word, int x, int y, out bool ink)
    {
        int tile = word & 0x7ff, bank = (word >> 13) & 3;
        int index = 0;
        if (tile != 0)
        {
            if ((word & 0x800) != 0) x = 7 - x;
            if ((word & 0x1000) != 0) y = 7 - y;
            int pair = material.Tiles[(tile - 0x100) * 32 + y * 4 + x / 2];
            index = (x & 1) == 0 ? pair >> 4 : pair & 15;
        }
        ink = index != 0;
        int set = bank == 0 || material.Palette.Count == 16 ? 0 : 16;
        int offset = bank == 0 ? state.FirstOffset : state.SecondOffset;
        return ink ? ScenePaletteState.Offset(material.Palette[set + index], offset)
            : ScenePaletteState.Offset(material.Palette[0], state.FirstOffset);
    }

    private static void Pixel(byte[] raster, int at, ushort word, byte alpha)
    {
        raster[at] = (byte)((word & 14) * 255 / 14);
        raster[at+1] = (byte)(((word >> 4) & 14) * 255 / 14);
        raster[at+2] = (byte)(((word >> 8) & 14) * 255 / 14);
        raster[at+3] = alpha;
    }

    private static void Upload(ref ImageTexture? texture, byte[] data, int width, int height)
    {
        using var image = Image.CreateFromData(width, height, false, Image.Format.Rgba8, data);
        if (texture is null) texture = ImageTexture.CreateFromImage(image);
        else texture.Update(image);
    }

    private void Prepare(EndingWitchState state)
    {
        var material = state.Form switch { EndingForm.Old => Art.Old, EndingForm.Restored => Art.Restored, _ => Art.Jewels };
        if (_raster?.Plane != state.Plane || _raster.FirstOffset != state.FirstOffset || _raster.SecondOffset != state.SecondOffset)
        {
            for (int y = 0; y < 224; y++)
            for (int x = 0; x < 256; x++)
            {
                int word = state.Plane[(y / 8) * 32 + x / 8];
                Pixel(_pixels, (y * 256 + x) * 4, ColorAt(material, state, word, x & 7, y & 7, out _), 255);
            }
            Upload(ref _background, _pixels, 256, 224);
        }
        if (state.Form == EndingForm.Restored && (_overlay is null || _raster?.SecondOffset != state.SecondOffset))
        {
            byte[] pixels = new byte[16 * 16 * 4];
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                int word = (y < 8 ? 0x2138 : 0x2142) + x / 8;
                ushort color = ColorAt(material, state, word, x & 7, y & 7, out bool ink);
                Pixel(pixels, (y * 16 + x) * 4, color, ink ? (byte)255 : (byte)0);
            }
            Upload(ref _overlay, pixels, 16, 16);
        }
        _raster = state;
    }

    public override void _Draw()
    {
        if (_pending is not { } state) return;
        Prepare(state);
        DrawRect(new(Vector2.Zero, Size), Colors.Black);
        float scale = Math.Max(1, MathF.Floor(Math.Min(Size.X / 256, Size.Y / 224)));
        Vector2 origin = ((Size - new Vector2(256, 224) * scale) / 2).Floor();
        DrawTextureRect(_background!, new(origin, new Vector2(256, 224) * scale), false);
        bool overlay = state.Form == EndingForm.Restored;
        if (overlay) DrawTextureRect(_overlay!, new(origin + new Vector2(120, 64 - state.ForegroundV) * scale, new Vector2(16, 16) * scale), false);
        Drawn = (_token, state.Phase);
        Submitted = new { session = Session, revision = _revision, token = _token?.Value, frame = Engine.GetProcessFrames(),
            form = state.Form.ToString(), phase = state.Phase.ToString(), state.Age, background = _background!.GetInstanceId().ToString(),
            overlay, state.ForegroundV, state.FirstOffset, state.SecondOffset, state.EyesClosed, state.MouthOpen, state.Jewel,
            text = _text, locale = _locale, scale };
    }

    public override void _ExitTree()
    {
        _background?.Dispose(); _overlay?.Dispose();
        _background = _overlay = null;
    }
}
