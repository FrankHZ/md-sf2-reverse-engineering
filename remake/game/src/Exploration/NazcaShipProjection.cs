using Godot;
using Sf2.Remake.Application.Content.Scenarios;

namespace Sf2.Remake.GodotAdapter.Exploration;

// One indexed texture for this finite resource, updated in place as its bank changes.
// Geometry comes from the same projection consumed by the engine behavior tests.
internal sealed class NazcaShipProjection : IDisposable
{
    private readonly NazcaShipVisual _resource;
    private readonly Image _image;
    private ushort[]? _colors;
    internal ImageTexture Texture { get; }
    internal NazcaShipProjection(NazcaShipVisual resource)
    {
        _resource = resource;
        _image = Image.CreateEmpty(resource.Width, resource.Height, false, Image.Format.Rgba8);
        Texture = ImageTexture.CreateFromImage(_image);
    }
    internal ImageTexture Project(IReadOnlyList<ushort> colors, int offset)
    {
        var effective = colors.Select(color => Sf2.Remake.Application.Runtime.Exploration.ScenePaletteState.Offset(color, offset)).ToArray();
        if (_colors?.SequenceEqual(effective) == true) return Texture;
        for (int y = 0; y < _resource.Height; y++)
            for (int x = 0; x < _resource.Width; x++)
            {
                int index = _resource.Index(x, y), word = effective[index];
                _image.SetPixel(x, y, new((word & 14) / 14f, ((word >> 4) & 14) / 14f,
                    ((word >> 8) & 14) / 14f, index == 0 ? 0 : 1));
            }
        Texture.Update(_image);
        _colors = effective;
        return Texture;
    }
    public void Dispose() { Texture.Dispose(); _image.Dispose(); }
}
