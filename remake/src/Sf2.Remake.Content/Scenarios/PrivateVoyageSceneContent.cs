using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Maps;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

// The private voyage package lays out both shores in a single block space.
// Bind already admitted art by reference. In particular, never decode another
// atlas or admit duplicate water-animation pixels just to give the map a name.
internal static class PrivateVoyageSceneContent
{
    internal static readonly MapId Chart = new("voyage-sea");
    private const int Water = 3;

    internal static ExplorationVisuals Bind(ExplorationVisuals visuals)
    {
        const string field = "voyage.terrain";
        var west = visuals.Maps.GetValueOrDefault(new("map-66"));
        var east = visuals.Maps.GetValueOrDefault(new("map-73"));
        Require(west is not null && east is not null && !visuals.Maps.ContainsKey(Chart), "voyage-donors", field);
        int offset = west!.Blocks.Count;
        Require(offset > Water && east!.Blocks.Count > Water && offset + east.Blocks.Count <= 1024 &&
            west.Blocks[Water].SequenceEqual(east.Blocks[Water]) && west.Scale == east.Scale &&
            west.Atlas.Width == east.Atlas.Width && west.Atlas.Height == east.Atlas.Height &&
            west.Atlas.Format == east.Atlas.Format && west.Atlas.CopyBytes().AsSpan().SequenceEqual(east.Atlas.CopyBytes()),
            "voyage-tile-bank", field);

        var right = east!;
        var chart = new ExplorationMapVisual(Chart, west.Atlas, west.Scale, [.. west.Blocks, .. right.Blocks], west.Music,
            west.HdBlocks is not null && right.HdBlocks is not null ? [.. west.HdBlocks, .. right.HdBlocks] : null,
            JoinContexts(west.HdBlockContexts, right.HdBlockContexts, offset), Animation(west.TileAnimation, right.TileAnimation, offset));
        return visuals with { Maps = new Dictionary<MapId, ExplorationMapVisual>(visuals.Maps) { [Chart] = chart } };
    }

    private static int East(int block, int offset) => block < 0 || block == Water ? block : block + offset;

    private static Dictionary<BlockNeighborhood, ExplorationRaster> JoinContexts(
        IReadOnlyDictionary<BlockNeighborhood, ExplorationRaster>? west,
        IReadOnlyDictionary<BlockNeighborhood, ExplorationRaster>? east, int offset)
    {
        var result = west is null ? [] : new Dictionary<BlockNeighborhood, ExplorationRaster>(west);
        if (east is null) return result;
        foreach (var (key, raster) in east)
        {
            var (nw, n, ne, w, center, e, sw, s, se) = key;
            result.TryAdd(new(East(nw, offset), East(n, offset), East(ne, offset),
                East(w, offset), East(center, offset), East(e, offset),
                East(sw, offset), East(s, offset), East(se, offset)), raster);
        }
        return result;
    }

    private static MapTileAnimation? Animation(MapTileAnimation? west, MapTileAnimation? east, int offset)
    {
        // One continuous area has one water clock. A static donor selects the
        // admitted base bank for the whole area, including the common sea block.
        if (west is null || east is null) return null;
        Require(west.Target == east.Target && west.Count == east.Count &&
                west.Phases.Select(p => (p.Source, p.Ticks)).SequenceEqual(east.Phases.Select(p => (p.Source, p.Ticks))),
                "voyage-animation-period", "voyage.terrain");
        var phases = new List<MapTilePhase>();
        for (int i = 0; i < west.Phases.Count; i++)
        {
            var left = west.Phases[i];
            var right = east.Phases[i];
            var blocks = new Dictionary<int, MapTileReplacement>(left.Blocks);
            foreach (var (block, replacement) in right.Blocks)
                if (block != Water) blocks.Add(offset + block, replacement);
            phases.Add(left with { Blocks = blocks, Contexts = JoinContexts(left.Contexts, right.Contexts, offset) });
        }
        return new(west.Target, west.Count, phases);
    }
}
