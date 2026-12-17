using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.GodotAdapter.Localization;

// Player-facing landmarks for the selected campaign. See opening-session-lifecycle.md.
internal static class SaveLocationNames
{
    internal static string Field(ScenarioDefinition definition, FieldReturnAnchor landing) =>
        Field(definition, landing.Map.Value, landing.Position);

    internal static string Field(ScenarioDefinition definition, string map, MapPosition position) =>
        GameText.Get(definition.PrivateDefinitions is not null &&
            definition.Exploration?.Maps.GetValueOrDefault(new(map)) is { } mapDefinition
            ? FieldKey(mapDefinition, position) : "slot.place.unknown");

    private static string FieldKey(ExplorationMapDefinition map, MapPosition position) => map.Map.Value switch
    {
        "map-3" => "guidance.granseal",
        "map-4" => "slot.place.granseal-ruins",
        "map-6" => "guidance.new-granseal",
        "map-7" => "guidance.new-castle",
        "map-19" or "map-20" or "map-21" => "guidance.granseal-castle",
        "map-40" or "map-57" or "map-58" or "map-60" or "map-56" or "map-59" => "guidance.ancient-tower",
        "map-5" => "save.destination.yeel-field",
        "map-43" => "save.destination.hawel-field",
        "map-16" or "map-17" => "save.destination.galam-field",
        "map-18" => "slot.place.galam-drawbridge",
        "map-41" when position.X is >= 17 and <= 29 && position.Y is >= 0 and <= 15 => "slot.place.south-shrine",
        "map-41" when position.X is >= 0 and <= 12 && position.Y is >= 0 and <= 15 => "slot.place.devils-head",
        "map-42" => "slot.place.south-shrine",
        "map-44" => "guidance.granseal-docks",
        "map-14" => "slot.place.ship",
        "voyage-sea" => "slot.place.at-sea",
        "map-66" when NearEntrance(map, position, "map-3") || NearEntrance(map, position, "map-4") => "slot.place.outside-granseal",
        "map-66" when NearEntrance(map, position, "map-43") => "guidance.hawel-outside-yeel",
        "map-66" when NearEntrance(map, position, "map-18") => "slot.place.galam-drawbridge",
        "map-66" => "slot.place.grans-countryside",
        "map-73" when NearEntrance(map, position, "map-6") => "slot.place.outside-new-granseal",
        "map-73" when position.X >= 45 => "slot.place.east-of-new-granseal",
        "map-73" => "slot.place.western-parmecia",
        "map-69" when NearEntrance(map, position, "map-8") => "slot.place.outside-ribble",
        "map-69" when NearEntrance(map, position, "map-9") => "slot.place.outside-hassan",
        "map-69" => "slot.place.south-parmecia",
        "map-70" when NearEntrance(map, position, "map-62") => "slot.place.east-shrine-approach",
        "map-70" => "guidance.eastern-parmecia",
        "map-74" when NearEntrance(map, position, "map-31") => "guidance.moun-approach",
        "map-71" or "map-72" or "map-74" or "map-78" => "save.destination.north-parmecia",
        "map-68" when NearEntrance(map, position, "map-23") => "slot.place.outside-elven-village",
        "map-68" => "save.destination.southwest-parmecia",
        "map-8" => "guidance.ribble",
        "map-9" => "guidance.hassan",
        "map-10" => "guidance.bedoe",
        "map-11" => "guidance.volcanon-shrine",
        "map-12" => "guidance.taros-shrine",
        "map-13" => "guidance.polca",
        "map-48" when position.X is >= 0 and <= 26 => "guidance.dark-caves",
        "map-48" when position.X is >= 28 and <= 59 => "guidance.north-cave",
        "map-49" => "guidance.parmecia-river",
        "map-50" when position.X is >= 33 and <= 54 => "slot.place.ribble-tree-chamber",
        "map-50" when position.X is >= 0 and <= 31 => "guidance.ancient-hall",
        "map-51" => "save.destination.harpy-pond",
        "map-52" => "slot.place.mount-volcano",
        "map-61" => "slot.place.ancient-hall-approach",
        "map-62" => "guidance.east-shrine",
        "map-23" => "slot.place.elven-village",
        "map-24" => "slot.place.fairy-woods",
        "map-67" => "guidance.devils-tail",
        "map-32" => "guidance.fairy-cave",
        "map-33" => "guidance.creed-mansion",
        "map-34" => "guidance.evil-spirit-shrine",
        "map-22" => "guidance.desktop-kingdom",
        "map-26" => "guidance.floor-world",
        "map-27" => "save.destination.willard-burrow",
        "map-30" => "guidance.dwarven-mine",
        "map-25" => "save.destination.ketto",
        "map-2" => "guidance.pacalon",
        "map-36" => "save.destination.pacalon-castle",
        "map-46" => "slot.place.tactical-base",
        "map-47" => "guidance.northern-bridge",
        "map-35" => "guidance.tristan-caves",
        "map-15" => "guidance.tristan",
        "map-0" => "slot.place.mitula-shrine-exterior",
        "map-1" => "guidance.mitula-shrine",
        "map-31" or "map-39" => "guidance.moun",
        // PrivateNazcaGuidance separates the two shores of Map75.
        "map-75" when position.X is >= 42 and <= 63 && position.Y is >= 14 and <= 28 => "guidance.nazca",
        "map-75" when position.X is >= 0 and <= 18 && position.Y is >= 13 and <= 33 => "guidance.western-road",
        "map-55" => "guidance.nazca",
        "map-37" => "guidance.nazca-ship",
        "map-45" => "slot.place.dojo",
        "map-76" => "guidance.western-road",
        "map-38" => "guidance.roft",
        "map-53" => "guidance.prism-field",
        "map-77" => "slot.place.grans-countryside",
        "map-29" => "slot.place.dwarven-village",
        "map-28" => "slot.place.labyrinth",
        "map-54" => "slot.place.beyond-labyrinth",
        "map-63" => "slot.place.magic-tunnel",
        _ => "slot.place.unknown",
    };

    // Keep fine labels local to the named entrance. Beyond its immediate
    // neighborhood the wider region is all the summary needs to claim.
    private static bool NearEntrance(ExplorationMapDefinition map, MapPosition position, string destination) =>
        map.Events.Any(entry => entry.Kind == ExplorationEventKind.Warp && entry.DestinationMap?.Value == destination &&
            entry.X is int x && entry.Y is int y && Math.Abs(position.X - x) + Math.Abs(position.Y - y) <= 4);

    internal static string Battle(ScenarioDefinition definition, string encounter) =>
        GameText.Get(definition.PrivateDefinitions is null || !definition.Encounters.ContainsKey(encounter)
            ? "slot.place.unknown" : encounter switch
        {
            "battle-1" or "battle-7" => "guidance.ancient-tower",
            "battle-2" => "slot.place.road-to-yeel",
            "battle-3" or "battle-4" => "guidance.hawel-outside-yeel",
            "battle-5" => "slot.place.galam-castle",
            "battle-6" => "slot.place.road-to-granseal",
            "battle-8" => "guidance.north-cliff",
            "battle-9" => "slot.place.road-to-ribble",
            "battle-10" => "slot.place.east-of-ribble",
            "battle-11" => "guidance.dark-caves",
            "battle-12" => "slot.place.mount-volcano",
            "battle-13" => "guidance.polca",
            "battle-14" => "slot.place.southeast-desert",
            "battle-15" => "guidance.ancient-hall",
            "battle-16" => "guidance.parmecia-river",
            "battle-17" => "slot.place.road-from-hassan",
            "battle-18" => "guidance.taros-shrine",
            "battle-19" => "slot.place.outside-elven-village",
            "battle-20" => "save.destination.harpy-pond",
            "battle-21" => "guidance.devils-tail",
            "battle-22" => "guidance.desktop-kingdom",
            "battle-23" => "save.destination.willard-burrow",
            "battle-24" => "save.destination.north-parmecia",
            "battle-25" => "guidance.north-cave",
            "battle-26" => "save.destination.north-parmecia",
            "battle-27" => "slot.place.north-of-pacalon",
            "battle-28" => "guidance.northern-bridge",
            "battle-29" => "slot.place.mitula-shrine-exterior",
            "battle-30" => "guidance.mitula-shrine",
            "battle-31" => "guidance.pacalon",
            "battle-32" => "guidance.moun-approach",
            "battle-33" => "guidance.moun",
            "battle-34" => "guidance.nazca",
            "battle-35" => "slot.place.road-to-roft",
            "battle-36" => "guidance.prism-field",
            "battle-37" => "guidance.galam-road",
            "battle-38" => "slot.place.grans-countryside",
            "battle-39" => "slot.place.southern-approach",
            "battle-40" => "slot.place.beyond-labyrinth",
            "battle-41" or "battle-42" or "battle-43" => "guidance.ancient-tower",
            "battle-44" => "slot.place.fairy-woods",
            _ => "slot.place.unknown",
        });
}
