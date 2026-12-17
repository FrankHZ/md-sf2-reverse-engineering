using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

internal static class SmithInstructionReader
{
    internal static OpenSmith Read(JsonElement row, PrivateBattleDefinitions? source)
    {
        Object(row, "smith", "op", "material", "price", "eligible", "groups", "weapons");
        Require(source is not null && Number(row, "price", 0, 65535) == MithrilSmith.Price &&
            Number(row, "material", 0, 126) == MithrilSmith.Material &&
            source.Items.GetValueOrDefault((byte)MithrilSmith.Material)?.Code == "MITHRIL", "smith-terms", "smith");

        var classes = Enumerable.Range(0, 32).Select(id => (byte)id)
            .Where(id => MithrilSmith.ClassGroup(id).HasValue).ToArray();
        Require(Array(row, "eligible").Select(Class).SequenceEqual(classes), "smith-classes", "smith.eligible");
        var groups = Array(row, "groups").ToArray();
        var rows = Array(row, "weapons").ToArray();
        Require(rows.Length == MithrilSmith.RowCount && groups.Length == rows.Length + 1, "smith-table", "smith");
        // The last group takes a fallback draw instead of having its own weapon row.
        for (int i = 0; i < groups.Length; i++)
            Require(groups[i].ValueKind == JsonValueKind.Array && groups[i].EnumerateArray().Select(Class)
                .SequenceEqual(classes.Where(id => MithrilSmith.ClassGroup(id) == i)), "smith-group", "smith.groups");

        var weapons = PrivateFieldPreparation.Weapons(source!).Select(item => item.ItemId).ToHashSet();
        for (int i = 0; i < rows.Length; i++)
        {
            var expected = MithrilSmith.Row(i);
            Require(rows[i].ValueKind == JsonValueKind.Array && rows[i].GetArrayLength() == expected.Length,
                "smith-row", "smith.weapons");
            for (int j = 0; j < expected.Length; j++)
            {
                var choice = rows[i][j];
                Object(choice, "smith.choice", "range", "item");
                Require(Number(choice, "range", 1, 255) == MithrilSmith.Ranges[j] &&
                    Number(choice, "item", 0, 126) == expected[j] && weapons.Contains((byte)expected[j]),
                    "smith-choice", "smith.weapons");
            }
        }
        return new();
    }

    private static byte Class(JsonElement value)
    {
        Require(value.ValueKind == JsonValueKind.Number && value.TryGetByte(out _), "smith-class", "smith");
        return value.GetByte();
    }

    internal static void RequireService(bool party, IReadOnlyDictionary<int, string> texts)
    {
        int[] messages = [166, 167, 173, 174, 175, 176, .. Enumerable.Range(194, 19)];
        Require(party && messages.All(texts.ContainsKey) &&
            texts[202].Contains(MithrilSmith.Price.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal),
            "smith-service", "world.texts");
    }
}
