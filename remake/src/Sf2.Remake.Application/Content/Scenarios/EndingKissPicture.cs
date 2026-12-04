namespace Sf2.Remake.Application.Content.Scenarios;

public sealed class EndingKissPicture
{
    public const int Width = 128, Height = 96, TileCount = 192;
    public IReadOnlyList<byte> Indices { get; }
    public IReadOnlyList<ushort> Colors { get; }
    public IReadOnlyList<byte> FillOrder { get; }

    public EndingKissPicture(byte[] indices, IReadOnlyList<ushort> colors, byte[] fillOrder)
    {
        Indices = Array.AsReadOnly<byte>([.. indices]);
        Colors = Array.AsReadOnly<ushort>([.. colors]);
        FillOrder = Array.AsReadOnly<byte>([.. fillOrder]);
    }

    public int PixelAt(int pass, int tile)
    {
        int k = FillOrder[(64 - pass + FillOrder[tile & 63]) & 63];
        return (8 * (tile / 16) + k / 8) * Width + 8 * (tile % 16) + k % 8;
    }
}
