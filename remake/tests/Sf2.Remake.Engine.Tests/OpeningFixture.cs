using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Engine.Tests;

internal static class OpeningFixture
{
    private static ushort[] MansionLayout()
    {
        var words = new ushort[WorkingMapLayout.WordCount];
        words[20 * 64 + 15] = words[11 * 64 + 17] = 0xC400;
        return words;
    }

    internal static (ScenarioDefinition Definition, ExplorationStartInput Start) Create(bool joined = false,
        FieldReturnAnchor? church = null)
    {
        var growth = new BattleGrowthDefinition(0, 0, [], [], new Dictionary<byte, SpellRef>());
        var deployments = Enumerable.Range(0, 2).Select(id => new BattleDeploymentDefinition(
            new(new("ally-" + id), BattleClassRule.UnpromotedSwordsman, 1, 20, 5, 8, 4, 6, false, 6, [],
                sourceLoadout: new([127, 127, 127, 127], [63, 63, 63, 63]), growth: growth), BattleFaction.Ally,
            id, BattleControl.Player, null, new(1 + id, 1), new(null, 0, 0, 0, 0, AllyPartyMember: id))).ToArray();
        var battle = new BattleDefinition("opening", new("battle"), 1, 1, [], deployments, []);
        var palette = new PalettePair(0x222, 0x444);
        var maps = new[] { "map-3", "map-57", "map-32", "map-67", "map-33", "map-22", "map-26" }.Select(id => new ExplorationMapDefinition(new(id),
            new WorkingMapLayout(id == "map-33" ? MansionLayout() : new ushort[WorkingMapLayout.WordCount]), new([new(0, 0, 63, 63)]),
            id == "map-3" ? [new(new("entity-1"), joined ? new(41, 10) : new(42, 8), joined ? (byte)1 : (byte)3, 32, Sprite: 1,
                Actions: new([new IdleEntityAction()])), new(new("entity-142"), new(54, 17), 1, 32, Visible: !joined, Sprite: 2)] : id == "map-33" ? [new(new("entity-128"), new(63, 63), 1, 32, Sprite: 202)] : id == "map-26" ? [new(new("entity-128"), new(10, 10), 1, 32, Sprite: 135), new(new("entity-129"), new(5, 24), 3, 32, Sprite: 131)] : [], [],
            population: new(30, 128, 0, [new(66, 1, 1)]),
            entryFlags: [new(256, false)], basePalette: palette,
            viewAreas: [new(0, 0, 63, 63, 0, 0, 0, 0, 256, 256, 256, 256, 0, 0, 0, 0, 0)])
            { ChurchSavepoint = id == church?.Map.Value ? church : id == "map-3" ? new(new(id), new(32, 13), 1) : null }).ToArray();
        var audio = new ExplorationAudio(1, 0, 44100, 1, [], "", 0, 1);
        var visuals = new ExplorationVisuals(maps.ToDictionary(map => map.Map, map => new ExplorationMapVisual(map.Map,
            new(1, 1, "rgba8", []), 1, [], [new(1, 1)])), Enumerable.Range(0, 220).ToDictionary(id => id, id => new ExplorationSpriteVisual(id, [], null, 0)),
            new Dictionary<int, ExplorationPortraitVisual>(), new Dictionary<string, ExplorationAudio> { ["field"] = audio,
                ["previous"] = new(2, 0, 44100, 1, [], "", 0, 1) });
        var world = new ExplorationDefinition(maps, [],
            provenance: new("project-test", "accepted", "test-rom", [], "engine behavior"), partyFlags: new(30, 0, 32, 12), visuals: visuals);
        var definition = new ScenarioDefinition("opening-test", [battle], exploration: world) { SaveRecipeRevision = 1 };
        var flags = new List<int> { 0, 32, 80 };
        if (joined) flags.AddRange([1, 33, 66, 600, 602, 603]);

        var loadout = new BattleSourceLoadout([127, 127, 127, 127], [63, 63, 63, 63]);
        var party = new BattleStartInput("opening", deployments.Select(row => new BattleActorStartInput(row.Actor,
                7, 2, 38, 4, 2, 2, null, new(3, 25, 8, 14, 9, 10, [], loadout, 0), loadout, 0, true)),
            0x1234abcdu, uint.MaxValue, 4321,
            new("opening-new-game", "source-initialization", "", 0, false, true, true, false, false, null)
                { Origin = BattleStartOrigin.NewGame },
            joined ? [new("ally-0"), new("ally-1")] : [new("ally-0")],
            new([2], new Dictionary<byte, byte> { [1] = 3 }));
        var input = new ExplorationStartInput(new("map-3"), new("entity-0"),
            joined ? new(32, 13) : new(56, 3), joined ? (byte)1 : (byte)3, 32,
            flags, party, display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 27, egressMap: new("map-3"));
        return (definition, input);
    }

    internal static ExplorationStartInput At(ExplorationStartInput start, MapId map, MapPosition position,
        byte facing, IEnumerable<int>? flags = null, BattleStartInput? party = null, MapId? egress = null) =>
        new(map, start.Player, position, facing, start.Speed, flags ?? start.Flags, party ?? start.Party,
            display: start.Display, textSettings: start.TextSettings, stepCounter: start.StepCounter, egressMap: egress ?? start.EgressMap)
        { Names = start.Names };
}
