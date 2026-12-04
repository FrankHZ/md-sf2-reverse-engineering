using System.Buffers.Binary;
using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

internal static class EndingWitchReader
{
    internal static EndingWitchDefinition? Read(JsonElement presentation)
    {
        if (!presentation.TryGetProperty("endingWitch", out var row)) return null;
        Object(row, "endingWitch", "old", "restored", "jewels");
        return new(Material(row.GetProperty("old"), 13568, 1926, 64, 3),
            Material(row.GetProperty("restored"), 7808, 1864, 32, 0),
            Material(row.GetProperty("jewels"), 1856, 2002, 64, 1));
    }

    private static EndingWitchMaterial Material(JsonElement row, int tileBytes, int layoutBytes, int paletteBytes, int secondBank)
    {
        Object(row, "endingWitch.material", "tiles", "layout", "palette");
        byte[] Bytes(string key, int size)
        {
            var bytes = new byte[size];
            Require(Convert.TryFromBase64String(Text(row, key), bytes, out int count) && count == size,
                "ending-witch-size", "endingWitch." + key);
            return bytes;
        }
        ushort[] Words(string key, int size)
        {
            byte[] bytes = Bytes(key, size);
            ushort[] words = new ushort[size / 2];
            for (int i = 0; i < words.Length; i++)
                words[i] = BinaryPrimitives.ReadUInt16BigEndian(bytes.AsSpan(i * 2));
            return words;
        }
        var layout = Words("layout", layoutBytes);
        var palette = Words("palette", paletteBytes);
        Require(layout.All(word =>
        {
            int tile = word & 0x7ff, bank = (word >> 13) & 3;
            return (tile == 0 || tile >= 0x100 && tile < 0x100 + tileBytes / 32) && (bank == 0 || bank == secondBank);
        }), "ending-witch-layout", "endingWitch.layout");
        Require(palette.All(word => (word & ~0x0eee) == 0), "ending-witch-color", "endingWitch.palette");
        return new(System.Array.AsReadOnly(Bytes("tiles", tileBytes)), System.Array.AsReadOnly(layout), System.Array.AsReadOnly(palette));
    }

    internal static RequestBonusBattle Bonus(JsonElement row)
    {
        Object(row, "request-bonus-battle", "op", "row");
        var cells = Array(row, "row").Select(value => value.TryGetByte(out byte cell) ? (int)cell : -1).ToArray();
        Require(cells.SequenceEqual(new[] { 63, 0, 12, 32, 36, 255, 255 }), "ending-bonus-row", "program.row");
        return new(cells[0], cells[1], cells[2], cells[3], cells[4]);
    }
}
