using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

internal static class BattleSceneHdRasterReader
{
    internal static IReadOnlyDictionary<string, ExplorationRaster>? Read(string scenePath, JsonElement root,
        IReadOnlyDictionary<string, ExplorationRaster> originals)
    {
        bool inline = root.TryGetProperty("hdRasters", out var bank);
        bool external = root.TryGetProperty("hdRasterFile", out _);
        if (!inline && !external) return null;

        var variants = new Dictionary<string, ExplorationRaster>(StringComparer.Ordinal);
        if (inline) Add(bank, originals, variants);
        if (external)
        {
            const string field = "battleScenes.hdRasterFile";
            string name = Text(root, "hdRasterFile");
            Require(name == Path.GetFileNameWithoutExtension(scenePath) + ".hd.json", "scene-hd-raster-path", field);
            string path = Path.Combine(Path.GetDirectoryName(scenePath)!, name);
            try
            {
                Require(!File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint), "scene-hd-raster-path", field);
                using var stream = File.OpenRead(path);
                Require(stream.Length is > 0 and <= BattleSceneContentReader.MaxDocumentBytes, "document-size", field);
                var bytes = new byte[(int)stream.Length];
                stream.ReadExactly(bytes);
                using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 16 });
                var supplement = document.RootElement;
                Object(supplement, field, "encounter", "hdRasters");
                Require(Text(supplement, "encounter") == Text(root, "encounter"), "scene-hd-raster-encounter", field);
                int inlineCount = variants.Count;
                Add(supplement.GetProperty("hdRasters"), originals, variants);
                Require(variants.Count > inlineCount, "scene-hd-raster-empty", field);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                throw new AdmissionIssue(new(SessionFailureKind.ContentError, "scene-hd-raster-read", field,
                    "Battle scene HD raster bank is unavailable."));
            }
        }
        return variants.AsReadOnly();
    }

    private static void Add(JsonElement bank, IReadOnlyDictionary<string, ExplorationRaster> originals,
        Dictionary<string, ExplorationRaster> variants)
    {
        const string field = "battleScenes.hdRasters";
        Require(bank.ValueKind == JsonValueKind.Object, "object-required", field);
        foreach (var row in bank.EnumerateObject())
        {
            Require(!variants.ContainsKey(row.Name), "scene-duplicate-resource", field);
            Require(originals.TryGetValue(row.Name, out var original), "scene-hd-original", field);
            var variant = ExplorationAssetReader.Raster(row.Value);
            int factor = variant.Width / original!.Width;
            bool ui = row.Name.StartsWith("identity-icon.", StringComparison.Ordinal) ||
                row.Name.StartsWith("command-menu.", StringComparison.Ordinal) ||
                row.Name.StartsWith("battlefield-menu.", StringComparison.Ordinal) ||
                row.Name.StartsWith("battle-cursor.", StringComparison.Ordinal);
            Require(ui ? IdentityIconReader.IsHdShape(original, variant) :
                factor is 2 or 4 && variant.Width == original.Width * factor && variant.Height == original.Height * factor,
                "scene-hd-raster-shape", field);
            variants.Add(row.Name, variant);
        }
    }
}
