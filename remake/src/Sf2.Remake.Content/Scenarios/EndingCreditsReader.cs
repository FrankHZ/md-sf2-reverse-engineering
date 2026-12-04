using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

internal static class EndingCreditsReader
{
    private static byte[] Bytes(JsonElement row, string field)
    {
        var value = row.GetProperty(field);
        byte[]? bytes = null;
        Require(value.ValueKind == JsonValueKind.String && value.TryGetBytesFromBase64(out bytes),
            "credits-encoding", "endingCredits." + field);
        return bytes!;
    }

    internal static EndingCreditsDefinition? Read(JsonElement presentation,
        IReadOnlyDictionary<int, ExplorationPortraitVisual> portraits)
    {
        if (!presentation.TryGetProperty("endingCredits", out var row)) return null;
        Object(row, "endingCredits", "staff", "fontIndices", "fontColors", "memberPortraits", "classPortraits");
        var stream = Bytes(row, "staff");
        List<CreditsLine> lines = [];
        int i = 0;
        while (i < stream.Length && stream[i] != 255)
        {
            int column = stream[i++];
            Require(column <= 31, "credits-column", "endingCredits.staff");
            int start = i;
            if (column != 0)
            {
                while (i < stream.Length && stream[i] is >= 0x20 and <= 0x5f) i++;
                Require(i < stream.Length && stream[i] == 0 && column + i - start <= 32,
                    "credits-text", "endingCredits.staff");
            }
            lines.Add(new(column, Encoding.ASCII.GetString(stream, start, i - start)));
            if (column != 0) i++;
        }
        Require(i == stream.Length - 1, "credits-terminator", "endingCredits.staff");
        var font = Bytes(row, "fontIndices");
        Require(font.Length == 8192 && font.All(pixel => pixel < 16), "credits-font", "endingCredits.fontIndices");
        var members = Array(row, "memberPortraits").Select(value =>
        {
            Require(value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out _), "credits-member", "endingCredits.memberPortraits");
            return value.GetInt32();
        }).ToArray();
        var classes = new Dictionary<int, int>();
        foreach (var entry in Array(row, "classPortraits"))
        {
            Object(entry, "classPortrait", "classId", "portrait");
            Require(classes.TryAdd(Number(entry, "classId", 0, 255), Number(entry, "portrait", 0, 255)),
                "credits-duplicate-class", "endingCredits.classPortraits");
        }
        Require(members.Concat(classes.Values).All(portraits.ContainsKey), "credits-portrait", "endingCredits");
        return new(lines.AsReadOnly(), System.Array.AsReadOnly(font), ScenePaletteReader.Colors(row, "fontColors"),
            System.Array.AsReadOnly(members), new ReadOnlyDictionary<int, int>(classes));
    }
}
