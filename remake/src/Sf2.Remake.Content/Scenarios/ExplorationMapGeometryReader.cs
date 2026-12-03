using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Maps;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

internal static class ExplorationMapGeometryReader
{
    internal static (WorkingMapLayout Layout, OriginalMapTraversal Traversal,
        IEnumerable<MapOverlayOffset> Overlays, IEnumerable<ExplorationViewArea> Views) Read(JsonElement row)
    {
        var rows = Array(row, "layout").ToArray();
        Require(rows.Length is >= 1 and <= 64, "layout-height", "map.layout");
        Require(rows.All(line => line.ValueKind == JsonValueKind.Array), "layout-row", "map.layout");
        int width = rows[0].GetArrayLength();
        Require(width is >= 1 and <= 64 && rows.All(line => line.GetArrayLength() == width), "layout-width", "map.layout");
        var words = Enumerable.Repeat((ushort)0xC000, WorkingMapLayout.WordCount).ToArray();
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < width; x++)
            {
                var value = rows[y][x];
                Require(value.ValueKind == JsonValueKind.Number && value.TryGetUInt16(out _), "layout-word", "map.layout");
                words[y * 64 + x] = value.GetUInt16();
            }
        var records = Array(row, "areas").ToArray();
        var areas = records.Select(area =>
        {
            ObjectOptional(area, "area", ["minX", "minY", "maxX", "maxY"], "overlay", "view");
            int minX = Number(area, "minX", 0, width - 1), minY = Number(area, "minY", 0, rows.Length - 1);
            return new OriginalMapTraversalArea(minX, minY, Number(area, "maxX", minX, width - 1), Number(area, "maxY", minY, rows.Length - 1));
        }).ToArray();
        Require(areas.Length > 0 && areas.Distinct().Count() == areas.Length, "map-areas", "map.areas");
        var overlays = records.Select(area =>
        {
            if (!area.TryGetProperty("overlay", out var offset)) return new MapOverlayOffset(0, 0);
            Object(offset, "overlay", "x", "y");
            return new MapOverlayOffset(Number(offset, "x", -63, 63), Number(offset, "y", -63, 63));
        });
        var views = records.Where(area => area.TryGetProperty("view", out _)).Select(ReadViewArea);
        return (new(words), new(areas), overlays, views);
    }

    private static ExplorationViewArea ReadViewArea(JsonElement area)
    {
        var row = area.GetProperty("view");
        Object(row, "view", "foregroundX", "foregroundY", "backgroundX", "backgroundY", "parallaxAX", "parallaxAY",
            "parallaxBX", "parallaxBY", "autoscrollAX", "autoscrollAY", "autoscrollBX", "autoscrollBY", "layer");
        return new(Number(area, "minX", 0, 63), Number(area, "minY", 0, 63), Number(area, "maxX", 0, 63), Number(area, "maxY", 0, 63),
            Number(row, "foregroundX", 0, 63), Number(row, "foregroundY", 0, 63), Number(row, "backgroundX", 0, 63), Number(row, "backgroundY", 0, 63),
            Number(row, "parallaxAX", 0, 65535), Number(row, "parallaxAY", 0, 65535), Number(row, "parallaxBX", 0, 65535), Number(row, "parallaxBY", 0, 65535),
            Number(row, "autoscrollAX", -128, 255), Number(row, "autoscrollAY", -128, 255), Number(row, "autoscrollBX", -128, 255), Number(row, "autoscrollBY", -128, 255),
            Number(row, "layer", 0, 255));
    }
}
