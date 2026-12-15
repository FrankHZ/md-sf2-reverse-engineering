using System.Collections.ObjectModel;
using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

internal static class ExplorationPopulationReader
{
    internal static ExplorationPopulation Read(JsonElement row)
    {
        ObjectOptional(row, "population", "allySprites", "allyCount", "nonAllyStart", "playerSprite", "followers");
        var followers = Array(row, "followers").Select(follower =>
        {
            Object(follower, "follower", "flag", "character", "sprite");
            return new ExplorationFollowerDefinition(Number(follower, "flag", 0, 65535),
                Number(follower, "character", 0, 255), Number(follower, "sprite", 0, 255));
        }).ToArray();
        var allies = row.TryGetProperty("allySprites", out _)
            ? System.Array.AsReadOnly(Array(row, "allySprites").Select(Ally).ToArray()) : null;
        return new(Number(row, "allyCount", 1, 128), Number(row, "nonAllyStart", 128, 255),
            Number(row, "playerSprite", 0, 255), System.Array.AsReadOnly(followers), allies);
    }

    internal static ExplorationMapDefinition BindBonusField(ExplorationMapDefinition map, IEnumerable<StoryProgram> programs)
    {
        if (map.Population is null && map.Setup is null && map.Entities.Count == 0 && map.Events.Count == 0 &&
            map.OnLoad == new ProgramLocation("ms-empty", 0) && map.InputProgram is null &&
            map.LayoutEvents is null && map.EntryFlags.Count == 0 && map.Search is null &&
            map.Caravan is null && map.ChurchSavepoint is null) return map;

        static bool Population(ExplorationPopulation? value) => value is
            { AllyCount: 30, AllySprites.Count: 30, Followers.Count: 19, PlayerSprite: 0, NonAllyStart: 128 };
        var init = new ProgramLocation("ms-map63-initfunction", 0);
        var toggle = programs.SingleOrDefault(p => p.Id == "map63-zoneevent0")?.Instructions;
        bool bridge = toggle is [BranchFlag { Flag: 256, WhenSet: true }, ..];
        Require(bridge || toggle is [UnsupportedInstruction], "bonus-field-binding", "map.setup");
        Require(map.Caravan is null && map.ChurchSavepoint is null && map.BasePalette is { Valid: true } && map.LayoutEvents is
                { Flags.Count: 0, Doors.Count: 0, Roofs.Records.Count: 0 } &&
            map.EntryFlags.SequenceEqual(Enumerable.Range(256, 128).Select(id => new WriteFlag(id, false)).Append(new(80, true))) &&
            map.Setup is { DefaultSetup.Value: "ms-map63", FlagAlternatives: [{ Flag.Value: "29", Setup.Value: "ms-map63-flag29" }] } &&
            map.Entities is [{ Entity.Value: "entity-29", Sprite: 29, Position: { X: 21, Y: 25 }, Actions: not null }] &&
            Population(map.Population) && map.OnLoad == init && map.InputProgram is null &&
            map.Setups.Values.SingleOrDefault() is { Entities.Count: 0, InputProgram: null } alternate &&
            alternate.OnLoad == init && Population(alternate.Population) &&
            Exits(map.Events) && Exits(alternate.Events), "bonus-field-binding", "map.setup");
        return map.WithBonusField();

        bool Exits(IReadOnlyList<ExplorationEvent> events)
        {
            bool Warp(int x, int y, string map, int dx, int dy, byte facing, MapLoadMode mode = MapLoadMode.Rebuild) =>
                events.Contains(new(ExplorationEventKind.Warp, x, y, null, null, new(map), new(dx, dy), facing, 0x1000, LoadMode: mode));
            bool Stop(int x, int y, int callback) => events.Any(e => e is
                { Kind: ExplorationEventKind.Warp, RequiredMarker: 0x1400, RequiredFlag: null, Unavailable: not null } &&
                e.X == x && e.Y == y && e.Program == new ProgramLocation($"map63-zoneevent{callback}", 0));
            bool Switch(int x, int y) => !bridge ? Stop(x, y, 0) : events.Any(e => e is
                { Kind: ExplorationEventKind.SourceZone, RequiredMarker: 0x1400, RequiredFlag: null, Unavailable: null,
                    Program: { Program: "map63-zoneevent0", Instruction: 0 }, SourceInit: { } init } &&
                e.X == x && e.Y == y && events[^1].SourceInit is { } standard && init.Actions.SequenceEqual(standard.Actions));
            return events.Count == 11 && Warp(37, 58, "map-66", 40, 8, 3) && Warp(8, 51, "map-50", 27, 3, 3) &&
                Warp(17, 2, "map-63", 37, 40, 3, MapLoadMode.Preserve) && Warp(37, 40, "map-63", 17, 2, 2, MapLoadMode.Preserve) &&
                Switch(15, 55) && Switch(13, 42) && Stop(10, 21, 2) && Stop(8, 7, 3) &&
                events[4] is { Kind: ExplorationEventKind.Interact, Entity.Value: "entity-29", RequiredFlag: null,
                    Program: { Program: "map63-entityevent0", Instruction: 0 }, Unavailable: not null } &&
                events[5] is { Kind: ExplorationEventKind.Interact, Entity: null, RequiredFlag: null,
                    Program: { Program: "map63-defaultentityevent", Instruction: 0 } } &&
                events[^1] is { Kind: ExplorationEventKind.SourceZone, X: null, Y: null, RequiredMarker: 0x1400,
                    RequiredFlag: null, Program: { Program: "map63-defaultzoneevent", Instruction: 0 } };
        }
    }

    private static ExplorationAllySprite Ally(JsonElement appearance)
    {
        ObjectOptional(appearance, "allySprite", ["character", "sprite", "joinedFlag", "unjoinedSprite"],
            "promotionClass", "promotionSprite", "promotionSprites");
        int? joined = NullableNumber("joinedFlag", 65535), unjoined = NullableNumber("unjoinedSprite", 255);
        Require((joined is null) == (unjoined is null), "ally-sprite-override", "population.allySprites");
        bool scalar = appearance.TryGetProperty("promotionClass", out _);
        bool variants = appearance.TryGetProperty("promotionSprites", out _);
        Require(scalar == appearance.TryGetProperty("promotionSprite", out _) && !(scalar && variants),
            "ally-promotion-sprite", "population.allySprites");
        Dictionary<byte, int> sprites = [];
        if (scalar) sprites.Add((byte)Number(appearance, "promotionClass", 0, 31), Number(appearance, "promotionSprite", 0, 255));
        if (variants)
            foreach (var variant in Array(appearance, "promotionSprites"))
            {
                Object(variant, "promotionSprite", "classId", "sprite");
                Require(sprites.TryAdd((byte)Number(variant, "classId", 0, 31), Number(variant, "sprite", 0, 255)),
                    "ally-promotion-sprite", "population.allySprites");
            }
        return new(Number(appearance, "character", 0, 255), Number(appearance, "sprite", 0, 255), joined, unjoined,
            sprites.Count == 0 ? null : new ReadOnlyDictionary<byte, int>(sprites));

        int? NullableNumber(string key, int maximum) =>
            appearance.GetProperty(key).ValueKind == JsonValueKind.Null ? null : Number(appearance, key, 0, maximum);
    }
}
