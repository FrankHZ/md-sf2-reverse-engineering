using System.Text.Json;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Gameplay.Sf2;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

internal static class ExplorationContentReader
{
    internal static ExplorationReadAccepted ReadAuthored(JsonElement root)
    {
        Object(root, "document", "formatVersion", "package", "battle", "world", "start");
        _ = Number(root, "formatVersion", 8, 8);
        var battle = AuthoredScenarioPackageReader.DecodeBattle(root.GetProperty("battle"), allowLeaderCleanup: true);
        Require(battle.Definition.BattleStory is null, "world-battle-story", "battle.battleStory", true);
        return Read(Id(root, "package"), root.GetProperty("world"), root.GetProperty("start"), battle, authored: true);
    }

    internal static ExplorationReadAccepted Read(string package, JsonElement world, JsonElement start, ScenarioReadAccepted battle, ExplorationProvenance? provenance = null, bool authored = false, string? worldDirectory = null)
    {
        ObjectOptional(world, "world", ["maps", "programs", "texts"], "partyFlags", "textFont", "growth", "memberNames", "presentation", "gameplayRevision");
        MapPartyFlagLayout? partyFlags = null;
        if (world.TryGetProperty("partyFlags", out var membership))
        {
            Object(membership, "partyFlags", "memberCount", "joinedStart", "activeStart", "capacity");
            partyFlags = new(Number(membership, "memberCount", 1, 256), Number(membership, "joinedStart", 0, 65280),
                Number(membership, "activeStart", 0, 65280), Number(membership, "capacity", 1, 256));
            Require(partyFlags.Capacity <= partyFlags.MemberCount, "party-capacity", "partyFlags");
        }
        var texts = new Dictionary<int, string>();
        foreach (var text in Array(world, "texts"))
        {
            Object(text, "text", "id", "text");
            string value = Text(text, "text");
            Require(value.Length is > 0 and <= 8192, "text-length", "world.texts");
            Require(texts.TryAdd(Number(text, "id", 0, 65535), value), "duplicate-text", "world.texts");
        }
        var programs = new List<StoryProgram>();
        var programIds = new HashSet<string>();
        foreach (var row in Array(world, "programs"))
        {
            ObjectOptional(row, "program", ["id", "instructions"], "source", "entitiesRunning");
            string id = Id(row, "id");
            Require(programIds.Add(id), "duplicate-program", "program.id");
            var instructions = Array(row, "instructions").Select(instruction => ReadInstruction(instruction, battle.Definition.PrivateDefinitions)).ToArray();
            Require(instructions.Length is >= 1 and <= 65536, "program-length", "program.instructions");
            Require(instructions[^1] is EndProgram or EndScene or ReturnProgram or JumpProgram or UnsupportedInstruction,
                "unresolved-program-fallthrough", "program.instructions");
            string? source = row.TryGetProperty("source", out _) ? Text(row, "source") : null;
            // Earlier pre-voyage exports encoded both source commands as reloads.
            // In these pinned bodies the first map reload is csc36, subsequent ones are csc46.
            if (!authored && source is ("disasm/data/maps/entries/map20/mapsetups/scripts_1.asm:cs_53C42" or
                "disasm/data/maps/entries/map17/mapsetups/s6_initfunction.asm:cs_5249E"))
            {
                int first = System.Array.FindIndex(instructions, instruction => instruction is ReloadSceneMap);
                if (first >= 0 && instructions[first] is ReloadSceneMap { ResetLayout: false, Camera: { X: 0, Y: 0 } } legacy)
                    instructions[first] = legacy with { ResetLayout = true };
            }
            programs.Add(new(id, instructions, source,
                !row.TryGetProperty("entitiesRunning", out _) || Boolean(row, "entitiesRunning")));
        }
        Require(start.ValueKind == JsonValueKind.Object, "object-required", "exploration-start");
        var paletteBindings = new Dictionary<MapId, PalettePair>();
        if (start.TryGetProperty("mapPalettes", out _))
            foreach (var binding in Array(start, "mapPalettes"))
            {
                Object(binding, "mapPalette", "map", "base");
                Require(paletteBindings.TryAdd(new(Id(binding, "map")), ReadPair(binding.GetProperty("base"))),
                    "duplicate-map-palette", "start.mapPalettes");
            }
        var maps = new List<ExplorationMapDefinition>();
        var mapIds = new HashSet<MapId>();
        foreach (var row in Array(world, "maps"))
        {
            ObjectOptional(row, "map", ["id", "layout", "areas", "entities", "events", "onLoad", "battle", "setup"],
                "input", "setups", "caravan", "battles", "basePalette", "population", "entryFlags", "layoutEvents", "search", "churchSavepoint");
            var id = new MapId(Id(row, "id"));
            Require(mapIds.Add(id), "duplicate-map", "world.maps");
            PalettePair? palette = null;
            if (row.TryGetProperty("basePalette", out var embedded)) palette = ReadPair(embedded);
            if (paletteBindings.TryGetValue(id, out var bound))
            {
                Require(palette is null, "duplicate-map-palette", "map.basePalette");
                palette = bound;
            }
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
            var areas = Array(row, "areas").Select(area =>
            {
                ObjectOptional(area, "area", ["minX", "minY", "maxX", "maxY"], "overlay", "view");
                int minX = Number(area, "minX", 0, width - 1), minY = Number(area, "minY", 0, rows.Length - 1);
                return new OriginalMapTraversalArea(minX, minY, Number(area, "maxX", minX, width - 1), Number(area, "maxY", minY, rows.Length - 1));
            }).ToArray();
            Require(areas.Length > 0 && areas.Distinct().Count() == areas.Length, "map-areas", "map.areas");
            var entities = ReadEntities(row);
            var events = Array(row, "events").Select(ReadEvent).ToArray();
            var routes = row.TryGetProperty("battles", out _)
                ? Array(row, "battles").Select(route => ReadBattleRoute(route, battle, id)).ToArray()
                : row.GetProperty("battle").ValueKind == JsonValueKind.Null ? [] : new[] { ReadBattleRoute(row.GetProperty("battle"), battle, id) };
            Require(!row.TryGetProperty("battles", out _) || row.GetProperty("battle").ValueKind == JsonValueKind.Null && routes.Length > 0,
                "battle-route-authority", "map.battles");
            Require(routes.Select(route => route.Encounter).Distinct().Count() == routes.Length, "duplicate-route", "map.battles");
            ExplorationBattleRoute? encounter = routes.FirstOrDefault();
            MapSetupRoute? setupRoute = null;
            var setup = row.GetProperty("setup");
            if (setup.ValueKind != JsonValueKind.Null)
            {
                Object(setup, "map.setup", "default", "variants");
                setupRoute = new(new MapSetupId(Id(setup, "default")), Array(setup, "variants").Select(variant =>
                {
                    Object(variant, "map.setup.variant", "flag", "setup");
                    return new MapSetupFlagVariant(new FlagId(Number(variant, "flag", 0, 65535).ToString(System.Globalization.CultureInfo.InvariantCulture)),
                        new MapSetupId(Id(variant, "setup")));
                }));
            }
            ExplorationPopulation? population = null;
            if (row.TryGetProperty("population", out var populationRow))
            {
                population = ExplorationPopulationReader.Read(populationRow);
                Require(entities.All(entity => entity.Sprite is not null), "population-sprites", "map.entities");
            }
            var setups = new List<ExplorationSetupDefinition>();
            if (row.TryGetProperty("setups", out _))
                foreach (var variant in Array(row, "setups"))
                {
                    ObjectOptional(variant, "map.setup.content", ["id", "entities", "events", "onLoad", "input", "population"], "search");
                    var key = new MapSetupId(Id(variant, "id"));
                    Require(setupRoute is not null && setupRoute.FlagAlternatives.Any(value => value.Setup == key),
                        "unknown-setup", "map.setups");
                    Require(setups.All(value => value.Id != key), "duplicate-setup", "map.setups");
                    setups.Add(new(key, ReadEntities(variant), Array(variant, "events").Select(ReadEvent).ToArray(),
                        Location(variant.GetProperty("onLoad")), Location(variant.GetProperty("input")),
                        ExplorationPopulationReader.Read(variant.GetProperty("population")), variant.TryGetProperty("search", out var variantSearch) ? FieldSearchReader.Read(variantSearch, texts) : null));
                }
            FieldReturnAnchor? savepoint = null;
            if (row.TryGetProperty("churchSavepoint", out var point))
            {
                Object(point, "churchSavepoint", "map", "position", "facing");
                Require(Id(point, "map") == id.Value, "church-savepoint-map", "churchSavepoint.map");
                savepoint = new(id, Position(point.GetProperty("position")), (byte)Number(point, "facing", 0, 3));
            }
            maps.Add(new(id, new(words), new(areas), entities, events, Location(row.GetProperty("onLoad")), encounter, row.TryGetProperty("input", out var input) ? Location(input) : null, setupRoute, population, row.TryGetProperty("layoutEvents", out var layoutEvents) ? ReadLayoutEvents(layoutEvents) : null, Array(row, "areas").Select(area =>
                {
                    if (!area.TryGetProperty("overlay", out var offset)) return new MapOverlayOffset(0, 0);
                    Object(offset, "overlay", "x", "y");
                    return new MapOverlayOffset(Number(offset, "x", -63, 63), Number(offset, "y", -63, 63));
                }), row.TryGetProperty("entryFlags", out _) ? Array(row, "entryFlags").Select(flag =>
                {
                    Object(flag, "entryFlag", "flag", "value");
                    return new WriteFlag(Number(flag, "flag", 0, 65535), Boolean(flag, "value"));
                }) : null, palette, Array(row, "areas").Where(area => area.TryGetProperty("view", out _)).Select(ReadViewArea), setups, routes, row.TryGetProperty("caravan", out var caravan)
                    ? CaravanContentReader.Read(caravan, entities, new(Id(start, "player")), battle) : null,
                search: row.TryGetProperty("search", out var search) ? FieldSearchReader.Read(search, texts) : null) { ChurchSavepoint = savepoint });
        }
        Require(paletteBindings.Keys.All(mapIds.Contains), "unknown-map-palette", "start.mapPalettes");
        Require(maps.Count > 0, "empty-world", "world.maps");
        CaravanContentReader.Bind(maps, programs, new(Id(start, "player")), authored);
        if (!authored)
        {
            PrivateCastleSceneContent.Bind(maps, programs);
            // Legacy controlled starts without field text services retain their direct menu.
            if (start.TryGetProperty("textSettings", out _)) PrivateServicePrograms.Bind(programs, texts);
        }
        if (programs.Any(program => program.Instructions.Any(op => op is ParkRaft)))
            programs.AddRange(RaftRuntime.Programs(new(Id(start, "player"))));
        Require(partyFlags is not null || !programs.Any(program => program.Instructions.Any(op => op is OpenCaravan)),
            "caravan-party-layout", "world.partyFlags");
        var visuals = world.TryGetProperty("presentation", out var presentation)
            ? ExplorationAssetReader.Read(presentation, worldDirectory) : null;
        if (!authored && visuals is not null && mapIds.Contains(PrivateVoyageSceneContent.Chart))
            visuals = PrivateVoyageSceneContent.Bind(visuals);
        var definition = new ExplorationDefinition(maps, programs, texts, provenance, partyFlags, visuals,
            world.TryGetProperty("memberNames", out _) ? Array(world, "memberNames").Select(name =>
            {
                Require(name.ValueKind == JsonValueKind.String && name.GetString()!.Length is > 0 and <= 32, "member-name", "world.memberNames");
                return name.GetString()!;
            }) : null, texts.Select(pair => new KeyValuePair<int, IReadOnlyList<ExplorationTextToken>>(pair.Key, ExplorationTextTokens.Read(pair.Value))),
            world.TryGetProperty("textFont", out var font) ? ReadFont(font) : null)
        { GameplayRevision = world.TryGetProperty("gameplayRevision", out _) ? Number(world, "gameplayRevision", 1, int.MaxValue) : 1 };
        Link(definition);
        if (!authored) definition.Guidance = PrivateFieldGuidance.Bind(definition);
        ObjectOptional(start, "exploration-start", ["map", "player", "position", "facing", "speed", "flags"],
            "textSettings", "display", "mapPalettes", "program", "entityPhases");
        var selectedMap = new MapId(Id(start, "map"));
        Require(definition.Maps.ContainsKey(selectedMap), "missing-map", "start.map");
        var entityPhases = start.TryGetProperty("entityPhases", out _) ? Array(start, "entityPhases").Select(phase =>
        {
            Object(phase, "start.entityPhases", "entity", "slot", "actionCursor", "nextWaitTicks", "waitingForMotion", "motion");
            return new ExplorationEntityStartPhase(new(Id(phase, "entity")), Number(phase, "slot", 0, 48),
                Number(phase, "actionCursor", 0, 4095), (byte)Number(phase, "nextWaitTicks", 0, 255),
                Boolean(phase, "waitingForMotion"), ReadStartMotion(phase.GetProperty("motion")));
        }).ToArray() : [];
        Require(entityPhases.Select(phase => phase.Entity).Distinct().Count() == entityPhases.Length &&
            entityPhases.Select(phase => phase.Slot).Distinct().Count() == entityPhases.Length,
            "duplicate-entity-phase", "start.entityPhases");
        var flags = Array(start, "flags").Select(flag =>
        {
            Require(flag.ValueKind == JsonValueKind.Number && flag.TryGetInt32(out int _) &&
                flag.GetInt32() is >= 0 and <= 65535, "flag-range", "start.flags");
            return flag.GetInt32();
        }).ToArray();
        Require(flags.Distinct().Count() == flags.Length, "duplicate-flag", "start.flags");
        ProgramLocation? entryProgram = start.TryGetProperty("program", out var entry) ? Location(entry) : null;
        if (entryProgram is { } programEntry)
            Require(programEntry.Instruction == 0 && definition.Programs.ContainsKey(programEntry.Program) &&
                programEntry.Program is not (Application.Runtime.Exploration.CaravanPrograms.Boarding or Application.Runtime.Exploration.CaravanPrograms.Landing),
                "program-entry", "start.program");
        var encounters = (world.TryGetProperty("growth", out var growth)
            ? authored ? BattleGrowthReader.BindAuthored(growth, battle.Definition) : BattleGrowthReader.Bind(growth, battle.Definition)
            : battle.Definition.Encounters.Values).ToArray();
        foreach (var route in maps.SelectMany(map => map.Battles).Where(route => route.Outcome is not null))
        {
            Require(authored ? provenance is null && battle.Definition.PrivateDefinitions is null :
                battle.Definition.PrivateDefinitions is not null,
                "outcome-source", "map.battle.outcome", true);
            Require(route.Outcome!.DefeatedScene || definition.Programs[route.Outcome.DefeatedProgram.Program].Instructions.All(instruction => instruction is EndProgram or ReturnProgram),
                "defeated-program", "map.battle.outcome.defeated", true);
            int index = System.Array.FindIndex(encounters, encounter => encounter.Encounter == route.Encounter);
            var encounter = encounters[index];
            var leaders = encounter.Deployments.Where(row => row.Faction == BattleFaction.Ally && row.Definition.Physical?.Leader == true).ToArray();
            Require(leaders.Length == 1, "outcome-roster", "map.battle.outcome");
            var leader = leaders[0];
            var firstEnemy = encounter.Deployments.FirstOrDefault(row => row.Faction == BattleFaction.Enemy);
            Require(leader is not null && firstEnemy is not null, "outcome-roster", "map.battle.outcome");
            if (authored)
            {
                Require(encounter.LeaderCleanup is not null || encounter.Deployments.All(row => row.Faction != BattleFaction.Enemy || row.Definition.Physical?.Leader != true),
                    "outcome-enemy-leader", "map.battle.outcome", true);
                Require(partyFlags is not null && route.Outcome.JoinMember < partyFlags.MemberCount,
                    "outcome-join-member", "map.battle.outcome.joinMember");
                var egress = definition.Maps[route.Outcome.EgressMap];
                Require(egress.Traversal.IsWithinActiveArea(route.Outcome.EgressPosition) &&
                    !OriginalMapTraversal.IsBlocked(egress.Layout, route.Outcome.EgressPosition),
                    "outcome-egress", "map.battle.outcome.egress");
            }
            var outcome = new BattleOutcomeDefinition(leader!.Actor, encounter.LeaderCleanup?.Gate ?? firstEnemy!.Actor, route.Outcome.DeathPositions);
            var source = battle.Definition.PrivateDefinitions;
            Require(!route.Outcome.PaidRetreat || source is not null, "private-retreat-definition", "map.battle.outcome.paidRetreat");
            encounters[index] = route.Outcome.PaidRetreat
                ? encounter.WithOutcome(outcome, PrivateBattleActionBindings.RetreatSpells(source!), PrivateBattleActionBindings.RetreatItems(source!))
                : encounter.WithOutcome(outcome);
        }
        if (!authored && battle.Definition.PrivateDefinitions is { } privateContent)
        {
            int shrine = System.Array.FindIndex(encounters, encounter => encounter.Encounter == "battle-15");
            if (shrine >= 0) encounters[shrine] = BattleSearchReader.BindShrine(encounters[shrine], definition, privateContent);
        }
        if (!authored) PrivateBattle32Bindings.RequirePrograms(encounters, programs, partyFlags);
        foreach (var operation in programs.SelectMany(p => p.Instructions).OfType<OutcomePartyInstruction>())
        {
            Require((authored || encounters.Any(e => e.Encounter == "battle-32") && PrivateBattle32Bindings.OutcomeOperation(programs, operation)) && partyFlags == new MapPartyFlagLayout(30, 0, 32, 12),
                "outcome-party-layout", "world.partyFlags", true);
            var bindings = encounters.SelectMany(e => e.Deployments)
                .Where(d => d.Faction == BattleFaction.Ally && d.Initialization?.AllyPartyMember == operation.Member)
                .Select(d => d.Actor).Distinct().ToArray();
            Require(bindings.Length == 1, "outcome-party-member", "program.member");
            Require(battle.Start.Actors.Any(a => a.Actor == bindings[0] && a.ActivationWord is not null),
                "outcome-party-start", "battle.start.actors");
        }
        Require(!authored || encounters.All(encounter => encounter.LeaderCleanup is null || encounter.Outcome is not null),
            "leader-cleanup-outcome", "encounter.leaderCleanup", true);
        if (!authored && battle.Definition.PrivateDefinitions is { } iconDefinitions)
            IdentityIconReader.Bindings(definition.Visuals?.IdentityIcons, iconDefinitions);
        bool shops = battle.Definition.PrivateDefinitions is not null && programs.Any(program => program.Instructions.Any(instruction => instruction is OpenShop));
        return new(new(package, shops ? encounters.Select(encounter => PrivateFieldPreparation.Equipment(encounter, battle.Definition.PrivateDefinitions!)) : encounters,
                battle.Definition.PrivateDefinitions, definition, battle.Definition.BattleScenes,
                battle.Definition.EncounterStarts.Values, battle.Definition.EncounterScenes.Values)
            { FieldPreparation = authored ? battle.Definition.FieldPreparation : shops ? PrivateFieldPreparation.Read(battle.Definition.PrivateDefinitions!, definition) : null },
            new(selectedMap, new(Id(start, "player")), Position(start.GetProperty("position")),
                (byte)Number(start, "facing", 0, 3), (ushort)Number(start, "speed", 1, 384), flags, battle.Start, entryProgram, entityPhases,
                start.TryGetProperty("display", out var display) ? ReadDisplay(display) : null,
                start.TryGetProperty("textSettings", out var settings) ? ReadTextSettings(settings) : null));
    }

    private static ExplorationTextFont ReadFont(JsonElement row)
    {
        Object(row, "textFont", "asciiToSymbol", "advances");
        byte[] Bytes(string key, int length, int minimum, int maximum)
        {
            var values = Array(row, key).ToArray();
            Require(values.Length == length, "text-font-length", key);
            return values.Select(value =>
            {
                Require(value.TryGetInt32(out int n) && n >= minimum && n <= maximum, "text-font-value", key);
                return (byte)value.GetInt32();
            }).ToArray();
        }
        return new(System.Array.AsReadOnly(Bytes("asciiToSymbol", 256, 1, 80)), System.Array.AsReadOnly(Bytes("advances", 80, 0, 16)));
    }

    private static ExplorationTextSettings ReadTextSettings(JsonElement row)
    {
        Object(row, "textSettings", "messageSpeed", "mouthControl", "viewSpeed");
        return new((byte)Number(row, "messageSpeed", 0, 3), (byte)Number(row, "mouthControl", 0, 255),
            (ushort)Number(row, "viewSpeed", 0, 65535));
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

    private static PalettePair ReadPair(JsonElement row)
    {
        Object(row, "palettePair", "color2", "color3");
        var pair = new PalettePair((ushort)Number(row, "color2", 0, 0xEEE), (ushort)Number(row, "color3", 0, 0xEEE));
        Require(pair.Valid, "palette-word", "palettePair");
        return pair;
    }

    private static ExplorationDisplay ReadDisplay(JsonElement row)
    {
        Object(row, "display", "period", "base", "current", "visibility");
        string visibility = Text(row, "visibility");
        Require(visibility is "black" or "base-restored", "display-visibility", "start.display");
        var display = new ExplorationDisplay((byte)Number(row, "period", 1, 255), ReadPair(row.GetProperty("base")),
            ReadPair(row.GetProperty("current")), visibility == "black" ? FullFadeVisibility.Black : FullFadeVisibility.BaseRestored);
        Require(display.Visibility == FullFadeVisibility.Black ? display.Current.Black : display.Current == display.Base,
            "display-palette-state", "start.display");
        return display;
    }

    private static EntityMotionState ReadStartMotion(JsonElement row)
    {
        Object(row, "start.entityPhases.motion", "x", "y", "xDestination", "yDestination", "xVelocity", "yVelocity",
            "xTravel", "yTravel", "xSpeed", "ySpeed", "xAcceleration", "yAcceleration", "flagsA", "flagsB",
            "facing", "layer", "animationCounter", "waitTimer");
        return new((short)Number(row, "x", short.MinValue, short.MaxValue), (short)Number(row, "y", short.MinValue, short.MaxValue),
            (short)Number(row, "xDestination", short.MinValue, short.MaxValue),
            (short)Number(row, "yDestination", short.MinValue, short.MaxValue),
            (short)Number(row, "xVelocity", short.MinValue, short.MaxValue),
            (short)Number(row, "yVelocity", short.MinValue, short.MaxValue),
            (ushort)Number(row, "xTravel", 0, ushort.MaxValue), (ushort)Number(row, "yTravel", 0, ushort.MaxValue),
            (ushort)Number(row, "xSpeed", 0, 255), (ushort)Number(row, "ySpeed", 0, 255),
            (byte)Number(row, "xAcceleration", 0, 255), (byte)Number(row, "yAcceleration", 0, 255),
            (byte)Number(row, "flagsA", 0, 255), (byte)Number(row, "flagsB", 0, 255),
            (byte)Number(row, "facing", 0, 7), (byte)Number(row, "layer", 0, 255),
            (byte)Number(row, "animationCounter", 0, 255), (byte)Number(row, "waitTimer", 0, 255));
    }

    private static ExplorationBattleRoute ReadBattleRoute(JsonElement route, ScenarioReadAccepted battle, MapId map)
    {
        if (route.TryGetProperty("unavailable", out _))
        {
            ObjectOptional(route, "unavailable-battle-route", ["encounter", "unavailable", "unlockedFlag", "completedFlag"], "triggerX", "triggerY");
            string missing = Id(route, "encounter");
            Require(Boolean(route, "unavailable") && !battle.Definition.Encounters.ContainsKey(missing),
                "unavailable-encounter", "map.battle");
            return new(missing, NullableNumber(route, "unlockedFlag", 65535), NullableNumber(route, "completedFlag", 65535),
                null, null, null, TriggerX: route.TryGetProperty("triggerX", out _) ? Number(route, "triggerX", 0, 63) : null,
                TriggerY: route.TryGetProperty("triggerY", out _) ? Number(route, "triggerY", 0, 63) : null, Unavailable: true);
        }
        ObjectOptional(route, "battle-route", ["encounter", "unlockedFlag", "completedFlag", "introFlag", "before", "start"],
            "load", "outcome", "triggerX", "triggerY", "repeatUpgradeLevel");
        string encounter = Id(route, "encounter");
        Require(battle.Definition.Encounters.ContainsKey(encounter), "missing-encounter", "map.battle");
        int? completed = NullableNumber(route, "completedFlag", 65535);
        byte? repeatUpgradeLevel = null;
        if (route.TryGetProperty("repeatUpgradeLevel", out _))
        {
            Require(battle.Definition.PrivateDefinitions is not null && completed.HasValue,
                "repeat-upgrade-route", "map.battle.repeatUpgradeLevel");
            repeatUpgradeLevel = (byte)Number(route, "repeatUpgradeLevel", 1, byte.MaxValue);
        }
        return new(encounter, NullableNumber(route, "unlockedFlag", 65535), completed,
            NullableNumber(route, "introFlag", 65535), Location(route.GetProperty("before")), Location(route.GetProperty("start")),
            route.TryGetProperty("load", out var load) ? Location(load) : null,
            route.TryGetProperty("outcome", out var outcome) ? ReadOutcome(outcome, map) : null,
            route.TryGetProperty("triggerX", out _) ? Number(route, "triggerX", 0, 63) : null,
            route.TryGetProperty("triggerY", out _) ? Number(route, "triggerY", 0, 63) : null,
            // Older private packages predate the explicit route field.
            RepeatUpgradeLevel: repeatUpgradeLevel ?? (battle.Definition.PrivateDefinitions is null ? null : encounter switch
            {
                "battle-14" => 24,
                "battle-17" => 27,
                "battle-19" => 29,
                "battle-21" => 31,
                _ => null,
            }));
    }

    private static ExplorationOutcomeRoute ReadOutcome(JsonElement row, MapId battleMap)
    {
        ObjectOptional(row, "outcome", ["after", "joinMember", "defeated", "defeat", "return", "victoryFacing", "egress"],
            "battleOrigin", "paidRetreat", "completedDefeatMap", "deathPositions", "defeatedScene", "fixedEgress");
        IReadOnlyDictionary<int, MapPosition>? positions = null;
        if (row.TryGetProperty("deathPositions", out var positionRows))
        {
            var parsed = new Dictionary<int, MapPosition>();
            foreach (var entry in positionRows.EnumerateArray())
            {
                Object(entry, "deathPosition", "slot", "position");
                int slot = Number(entry, "slot", 0, 159);
                Require((slot < 30 || slot >= 128) && parsed.TryAdd(slot, Position(entry.GetProperty("position"))),
                    "death-position-slot", "outcome.deathPositions");
            }
            Require(parsed.Count > 0, "death-position-required", "outcome.deathPositions");
            positions = new System.Collections.ObjectModel.ReadOnlyDictionary<int, MapPosition>(parsed);
        }
        var egress = row.GetProperty("egress");
        Object(egress, "egress", "map", "position", "facing");
        return new(Required("after"), Number(row, "joinMember", 0, 29),
            Required("defeated"), Required("defeat"), Required("return"), battleMap,
            (byte)Number(row, "victoryFacing", 0, 3), new(Id(egress, "map")), Position(egress.GetProperty("position")), (byte)Number(egress, "facing", 0, 3),
            row.TryGetProperty("battleOrigin", out var origin) ? Position(origin) : null,
            row.TryGetProperty("paidRetreat", out _) && Boolean(row, "paidRetreat"),
            row.TryGetProperty("completedDefeatMap", out _) ? new MapId(Id(row, "completedDefeatMap")) : null,
            positions, row.TryGetProperty("defeatedScene", out _) && Boolean(row, "defeatedScene"),
            row.TryGetProperty("fixedEgress", out _) && Boolean(row, "fixedEgress"));
        ProgramLocation Required(string name)
        {
            var value = Location(row.GetProperty(name));
            Require(value is not null, "outcome-program", "map.battle.outcome." + name);
            return value!.Value;
        }
    }

    private static ExplorationEntityDefinition[] ReadEntities(JsonElement row)
    {
        var entities = Array(row, "entities").Select(entity =>
        {
            ObjectOptional(entity, "entity", ["id", "position", "facing", "speed", "visible", "obstruction"], "sprite", "actions");
            return new ExplorationEntityDefinition(new(Id(entity, "id")), Position(entity.GetProperty("position")),
                (byte)Number(entity, "facing", 0, 7), (ushort)Number(entity, "speed", 1, 384),
                Boolean(entity, "visible"), Boolean(entity, "obstruction"), entity.TryGetProperty("sprite", out _) ? Number(entity, "sprite", 0, 255) : null,
                entity.TryGetProperty("actions", out _) ? Actions(entity) : null);
        }).ToArray();
        Require(entities.Select(entity => entity.Entity).Distinct().Count() == entities.Length, "duplicate-entity", "map.entities");
        return entities;
    }

    private static WorkingMapBlockCopy ReadCopy(JsonElement copy)
    {
        Object(copy, "blockCopy", "source", "destination", "width", "height");
        var source = Position(copy.GetProperty("source"));
        var destination = Position(copy.GetProperty("destination"));
        int width = Number(copy, "width", 1, 64), height = Number(copy, "height", 1, 64);
        Require(source.X + width <= 64 && source.Y + height <= 64 && destination.X + width <= 64 && destination.Y + height <= 64,
            "block-copy-bounds", "layoutEvents");
        return new(source.X, source.Y, destination.X, destination.Y, width, height);
    }

    private static ExplorationLayoutEvents ReadLayoutEvents(JsonElement row)
    {
        Object(row, "layoutEvents", "doors", "flags", "roofs");
        var doors = Array(row, "doors").Select(door =>
        {
            Object(door, "door", "trigger", "copy");
            return new ExplorationDoor(Position(door.GetProperty("trigger")), ReadCopy(door.GetProperty("copy")));
        }).ToArray();
        var flags = Array(row, "flags").Select(flag =>
        {
            Object(flag, "flagCopy", "flag", "copy");
            return new ExplorationFlagCopy(Number(flag, "flag", 0, 65535), ReadCopy(flag.GetProperty("copy")));
        }).ToArray();
        var roofs = Array(row, "roofs").Select(roof =>
        {
            Object(roof, "roof", "trigger", "copy", "clear");
            var trigger = Position(roof.GetProperty("trigger"));
            var copy = ReadCopy(roof.GetProperty("copy"));
            return new MapBlockCopyActionRecord(new(trigger.X, trigger.Y), Boolean(roof, "clear")
                ? MapBlockRegionMutation.Clear(copy.DestinationX, copy.DestinationY, copy.Width, copy.Height)
                : MapBlockRegionMutation.CopyFrom(copy));
        }).ToArray();
        return new(System.Array.AsReadOnly(doors), System.Array.AsReadOnly(flags), new(roofs));
    }

    private static ExplorationEvent ReadEvent(JsonElement row)
    {
        string kind = Text(row, "kind");
        if (kind == "use-item")
        {
            Object(row, "event", "kind", "item", "x", "y", "facing", "requiredFlag", "requiredValue", "program");
            return new(ExplorationEventKind.UseItem, Number(row, "x", 0, 63), Number(row, "y", 0, 63), null,
                RequiredLocation(row.GetProperty("program")), RequiredFlag: NullableNumber(row, "requiredFlag", 65535),
                RequiredFlagValue: Boolean(row, "requiredValue"), Item: (byte)Number(row, "item", 0, 126),
                ItemFacing: (byte?)NullableNumber(row, "facing", 3));
        }
        if (kind == "interact")
        {
            ObjectOptional(row, "event", ["kind", "entity", "program", "requiredFlag", "requiredValue"], "entityFlags", "unavailable");
            return new(ExplorationEventKind.Interact, null, null, row.GetProperty("entity").ValueKind == JsonValueKind.Null ? null : new EntityRef(Id(row, "entity")), RequiredLocation(row.GetProperty("program")),
                RequiredFlag: NullableNumber(row, "requiredFlag", 65535), RequiredFlagValue: Boolean(row, "requiredValue"),
                EntityFlags: row.TryGetProperty("entityFlags", out _) ? (byte)Number(row, "entityFlags", 0, 255) : null,
                Unavailable: row.TryGetProperty("unavailable", out _) ? Text(row, "unavailable") : null);
        }
        if (kind is "step" or "warp-frontier" or "warp-program" or "source-zone")
        {
            Object(row, "event", ["kind", "x", "y", "program", "marker", "requiredFlag", "requiredValue",
                .. kind == "source-zone" ? new[] { "actions" } : System.Array.Empty<string>()]);
            return new(kind == "source-zone" ? ExplorationEventKind.SourceZone : kind == "step" ? ExplorationEventKind.Step : ExplorationEventKind.Warp,
                NullableNumber(row, "x", 255), NullableNumber(row, "y", 255), null,
                RequiredLocation(row.GetProperty("program")), RequiredMarker: (ushort?)NullableNumber(row, "marker", 0x3C00),
                RequiredFlag: NullableNumber(row, "requiredFlag", 65535), RequiredFlagValue: Boolean(row, "requiredValue"),
                SourceInit: kind == "source-zone" ? Actions(row) : null,
                Unavailable: kind == "warp-frontier" ? "This destination is beyond the available opening. You can continue exploring here." : null);
        }
        Require(kind == "warp", "event-kind", "event.kind", true);
        ObjectOptional(row, "event", "loadMode", "kind", "x", "y", "map", "position", "facing", "marker", "requiredFlag", "requiredValue");
        string mode = row.TryGetProperty("loadMode", out _) ? Text(row, "loadMode") : "rebuild";
        MapPosition position;
        MapLoadMode loadMode;
        var target = row.GetProperty("position");
        Object(target, "position", "x", "y");
        var x = NullableNumber(target, "x", 63);
        var y = NullableNumber(target, "y", 63);
        if (mode == "scroll")
        {
            Require(x.HasValue != y.HasValue, "scroll-retained-axis", "event.position");
            loadMode = x.HasValue ? MapLoadMode.ScrollHorizontal : MapLoadMode.ScrollVertical;
            position = new(x ?? 0, y ?? 0);
        }
        else
        {
            Require(mode is "rebuild" or "preserve", "map-load-mode", "event.loadMode");
            loadMode = mode == "preserve" ? MapLoadMode.Preserve : MapLoadMode.Rebuild;
            position = new(x ?? 0, y ?? 0);
        }
        return new(ExplorationEventKind.Warp, NullableNumber(row, "x", 63), NullableNumber(row, "y", 63), null, null,
            new MapId(Id(row, "map")), position, (byte)Number(row, "facing", 0, 3),
            (ushort?)NullableNumber(row, "marker", 0x3C00), NullableNumber(row, "requiredFlag", 65535), Boolean(row, "requiredValue"),
            LoadMode: loadMode, RetainDestinationX: !x.HasValue, RetainDestinationY: !y.HasValue);
    }

    internal static StoryInstruction ReadInstruction(JsonElement row) => ReadInstruction(row, null);

    private static StoryInstruction ReadInstruction(JsonElement row, PrivateBattleDefinitions? source)
    {
        string opcode = Text(row, "op");
        if (ScenePaletteReader.Instruction(row, opcode) is { } palette) return palette;
        if (ExplorationPartyInstructionReader.Read(row, opcode) is { } party) return party;
        switch (opcode)
        {
            case "caravan": Object(row, opcode, "op"); return new OpenCaravan();
            case "shop": return ShopInstructionReader.Read(row, source);
            case "church":
                Object(row, opcode, "op", "raisePerLevel", "promotedExtra", "raisedHpCap", "poisonCost", "stunCost");
                return new OpenChurch(new((ushort)Number(row, "raisePerLevel", 1, 65535),
                    (ushort)Number(row, "promotedExtra", 0, 65535), (ushort)Number(row, "raisedHpCap", 1, 65535),
                    (ushort)Number(row, "poisonCost", 1, 65535), (ushort)Number(row, "stunCost", 1, 65535)));
            case "end": Object(row, opcode, "op"); return new EndProgram();
            case "end-map-script": Object(row, opcode, "op"); return new EndProgram(true);
            case "return": Object(row, opcode, "op"); return new ReturnProgram();
            case "egress-map": Object(row, opcode, "op", "map"); return new SetEgressMap(new(Id(row, "map")));
            case "source-random-battle": Object(row, opcode, "op", "battle", "onRequest");
                return new SourceRandomBattle(Number(row, "battle", 0, 43), RequiredLocation(row.GetProperty("onRequest")));
            case "battle-return-map": Object(row, opcode, "op"); return new ReturnBattleMap();
            case "retired-map3-entity-scratch": Object(row, opcode, "op"); return new RetiredMap3EntityScratch();
            case "jump": Object(row, opcode, "op", "target"); return new JumpProgram(RequiredLocation(row.GetProperty("target")));
            case "call":
                ObjectOptional(row, opcode, "activateEntities", ["op", "target"]);
                return new CallProgram(RequiredLocation(row.GetProperty("target")),
                    row.TryGetProperty("activateEntities", out _) && Boolean(row, "activateEntities"));
            case "resize-entity":
                Object(row, opcode, "op", "entity", "size");
                return new ResizeEntity(new(Id(row, "entity")), (ushort)Number(row, "size", 0, 24));
            case "name-dialogue-item":
                Object(row, opcode, "op", "item");
                return new NameDialogueItem((byte)Number(row, "item", 0, 126));
            case "branch-missing-item":
            case "branch-has-item":
                Object(row, opcode, "op", "item", "target");
                return new BranchHasItem((byte)Number(row, "item", 0, 126), RequiredLocation(row.GetProperty("target")), opcode == "branch-has-item");
            case "branch-pack-space":
                Object(row, opcode, "op", "actor", "target");
                return new BranchPackSpace(new(Id(row, "actor")), RequiredLocation(row.GetProperty("target")));
            case "try-add-party-item":
                Object(row, opcode, "op", "item", "fullTarget");
                return new TryAddPartyItem((byte)Number(row, "item", 0, 126), RequiredLocation(row.GetProperty("fullTarget")));
            case "receive-mandatory-item":
                Object(row, opcode, "op", "item");
                return new ReceiveMandatoryItem((byte)Number(row, "item", 0, 126));
            case "try-add-actor-item":
                Object(row, opcode, "op", "actor", "item");
                return new TryAddActorItem(new(Id(row, "actor")), (byte)Number(row, "item", 0, 126));
            case "remove-party-item":
                Object(row, opcode, "op", "item");
                return new RemovePartyItem((byte)Number(row, "item", 0, 126));
            case "face-interaction":
                Object(row, opcode, "op", "entity");
                return new FaceInteraction(new(Id(row, "entity")));
            case "branch-alive":
                Object(row, opcode, "op", "actor", "whenAlive", "target");
                return new BranchAlive(new(Id(row, "actor")), Boolean(row, "whenAlive"), RequiredLocation(row.GetProperty("target")));
            case "open-speaker-portrait":
                Object(row, opcode, "op");
                return new OpenPortrait(null, UseCurrentSpeaker: true);
            case "branch-flag":
                Object(row, opcode, "op", "flag", "whenSet", "target");
                return new BranchFlag(Number(row, "flag", 0, 65535), Boolean(row, "whenSet"), RequiredLocation(row.GetProperty("target")));
            case "set-flag": Object(row, opcode, "op", "flag", "value"); return new WriteFlag(Number(row, "flag", 0, 65535), Boolean(row, "value"));
            case "branch-interaction-facing":
                Object(row, opcode, "op", "facing", "whenEqual", "target");
                return new BranchInteractionFacing((byte)Number(row, "facing", 0, 3), Boolean(row, "whenEqual"), RequiredLocation(row.GetProperty("target")));
            case "branch-coordinates":
                Object(row, opcode, "op", "entity", "x", "y", "whenEqual", "target");
                return new BranchEntityCoordinates(new(Id(row, "entity")), (short)Number(row, "x", short.MinValue, short.MaxValue),
                    (short)Number(row, "y", short.MinValue, short.MaxValue), Boolean(row, "whenEqual"), RequiredLocation(row.GetProperty("target")));
            case "initialize-tactical-base":
                Object(row, opcode, "op", "activePositions", "deadSprite");
                return new InitializeTacticalBase(System.Array.AsReadOnly(Array(row, "activePositions").Select(Position).ToArray()),
                    Number(row, "deadSprite", 0, 255));
            case "text-cursor": Object(row, opcode, "op", "text"); return new SetTextCursor(Number(row, "text", 0, 65534));
            case "initialize-nazca-crew": Object(row, opcode, "op"); return new InitializeNazcaCrew();
            case "random-text-cursor":
                Object(row, opcode, "op", "first", "count");
                return new RandomTextCursor(Number(row, "first", 0, 65534), Number(row, "count", 1, 256));
            case "show-text":
                ObjectOptional(row, opcode, ["op", "mode", "speaker"],
                    "speakerFlags", "nameMember", "text", "explicitWindows", "waitForAcknowledgement", "narration", "useEventSpeaker", "useItemReceipt", "displayMemberName", "useRemovedPartyMember");
                string mode = Text(row, "mode"); Require(mode is "single" or "continued", "text-mode", "program.mode");
                bool narration = row.TryGetProperty("narration", out _) && Boolean(row, "narration");
                Require(!narration || row.GetProperty("speaker").ValueKind == JsonValueKind.Null &&
                    (!row.TryGetProperty("useEventSpeaker", out _) || !Boolean(row, "useEventSpeaker")), "narration-speaker", "program.text");
                return new ShowText(mode == "single" ? TextDisplayMode.Single : TextDisplayMode.Continued,
                    row.GetProperty("speaker").ValueKind == JsonValueKind.Null ? null : new EntityRef(Id(row, "speaker")),
                    row.TryGetProperty("speakerFlags", out _) ? (byte)Number(row, "speakerFlags", 0, 255) : (byte)0,
                    row.TryGetProperty("useEventSpeaker", out _) && Boolean(row, "useEventSpeaker"),
                    !row.TryGetProperty("waitForAcknowledgement", out _) || Boolean(row, "waitForAcknowledgement"),
                    row.TryGetProperty("explicitWindows", out _) && Boolean(row, "explicitWindows"),
                    row.TryGetProperty("nameMember", out _) ? Number(row, "nameMember", 0, 29) : null,
                    row.TryGetProperty("text", out _) ? Number(row, "text", 0, 65535) : null, narration, row.TryGetProperty("useItemReceipt", out _) && Boolean(row, "useItemReceipt"),
                    row.TryGetProperty("displayMemberName", out _) ? Number(row, "displayMemberName", 0, 29) : null,
                    row.TryGetProperty("useRemovedPartyMember", out _) && Boolean(row, "useRemovedPartyMember"));
            case "open-service-portrait":
                Object(row, opcode, "op", "portrait", "flags");
                return new OpenServicePortrait(Number(row, "portrait", 0, 55), (byte)Number(row, "flags", 0, 255));
            case "open-portrait":
                ObjectOptional(row, opcode, ["op", "entity", "flags"], "useEventSpeaker");
                return new OpenPortrait(row.GetProperty("entity").ValueKind == JsonValueKind.Null ? null : new EntityRef(Id(row, "entity")),
                    (byte)Number(row, "flags", 0, 255), row.TryGetProperty("useEventSpeaker", out _) && Boolean(row, "useEventSpeaker"));
            case "close-portrait": Object(row, opcode, "op"); return new ClosePortrait();
            case "wait-text-input": Object(row, opcode, "op"); return new WaitForTextInput();
            case "close-text": Object(row, opcode, "op"); return new CloseText();
            case "wait-view": Object(row, opcode, "op"); return new WaitForView();
            case "yes-no": Object(row, opcode, "op", "flag"); return new ChooseYesNo(Number(row, "flag", 0, 65535));
            case "prompt-yes-no": Object(row, opcode, "op", "noTarget"); return new ChooseYesNo(null, Location(row.GetProperty("noTarget")));
            case "plane-autoscroll":
                Object(row, opcode, "op", "axis", "value", "relative");
                return new SetPlaneAutoscroll(Number(row,"axis",0,3), Number(row,"value",-127,255), Boolean(row,"relative"));
            case "align-background-to-view-target": Object(row, opcode, "op"); return new AlignBackgroundToViewTarget();
            case "plane-position":
                Object(row, opcode, "op", "axis", "value");
                return new SetPlanePosition(Number(row,"axis",0,3), Number(row,"value",0,24575));
            case "save-message-speed": Object(row, opcode, "op"); return new SaveMessageSpeed();
            case "message-speed": Object(row, opcode, "op", "speed"); return new SetMessageSpeed((byte)Number(row, "speed", 0, 3));
            case "restore-message-speed": Object(row, opcode, "op"); return new RestoreMessageSpeed();
            case "camera-speed": Object(row, opcode, "op", "speed"); return new SetCameraSpeed((ushort)Number(row, "speed", 0, 32767));
            case "add-follower": Object(row, opcode, "op", "entity"); return new AddExplorationFollower(new(Text(row, "entity")));
            case "wait-idle": Object(row, opcode, "op", "entity"); return new WaitForEntity(new(Text(row, "entity")), true);
            case "sprite":
            case "ally-sprite":
                Object(row, opcode, "op", "entity", "sprite");
                return new SetEntitySprite(new(Text(row, "entity")), Number(row, "sprite", opcode == "sprite" ? 30 : 0, opcode == "sprite" ? 255 : 29), opcode == "ally-sprite");
            case "entity-destination":
                Object(row, opcode, "op", "entity", "position", "wait");
                return new SetEntityDestination(new(Id(row, "entity")), Position(row.GetProperty("position")), Boolean(row, "wait"));
            case "copy-layout":
                Object(row, opcode, "op", "copy");
                return new CopyMapLayout(ReadCopy(row.GetProperty("copy")));
            case "face":
                ObjectOptional(row, opcode, "refreshSprite", "op", "entity", "facing");
                return new SetEntityFacing(new(Id(row, "entity")), (byte)Number(row, "facing", 0, 7),
                    row.TryGetProperty("refreshSprite", out _) && Boolean(row, "refreshSprite"));
            case "priority": Object(row, opcode, "op", "entity", "value"); return new SetEntityPriority(new(Id(row, "entity")), Boolean(row, "value"));
            case "entity-layer":
                Object(row, opcode, "op", "entity", "layer");
                int layer = Number(row, "layer", 0, 255);
                return new SetEntityLayer(new(Id(row, "entity")), (byte)layer);
            case "adjust-special-layer":
                Object(row, opcode, "op", "entity", "delta");
                int delta = Number(row, "delta", -1, 1);
                Require(delta != 0, "special-layer-delta", "program.delta");
                return new AdjustSpecialEntityLayer(new(Id(row, "entity")), delta);
            case "entity-animation":
                Object(row, opcode, "op", "entity", "counter");
                return new SetMapEntityAnimation(new(Id(row, "entity")), (byte)Number(row, "counter", 0, 255));
            case "remove-shadow":
                Object(row, opcode, "op", "entity");
                return new RemoveEntityShadow(new(Id(row, "entity")));
            case "park-raft":
                Object(row, opcode, "op", "map", "position");
                return new ParkRaft(new(new(Id(row, "map")), Position(row.GetProperty("position"))));
            case "travel-mode":
                Object(row, opcode, "op", "mode");
                var travelMode = Text(row, "mode");
                Require(travelMode is "walking" or "raft", "travel-mode", "program.mode");
                return new SetFieldTravelMode(travelMode == "raft" ? FieldTravelMode.Raft : FieldTravelMode.Walking);
            case "copy-sprite-slot":
                Object(row, opcode, "op", "source", "target");
                return new CopyEntitySpriteSlot(new(Id(row, "source")), new(Id(row, "target")));
            case "shared-sprite-graphics":
                Object(row, opcode, "op", "slot", "resource");
                return new SetSharedSpriteGraphics(Number(row, "slot", 0, 48), Id(row, "resource"));
            case "restore-palette-copy":
                Object(row, opcode, "op");
                return new RemapPaletteColors(null);
            case "remap-palette":
                Object(row, opcode, "op", "lookup");
                var colorLookup = Array(row, "lookup").Select(value =>
                {
                    Require(value.TryGetUInt16(out ushort color) && PaletteColorTransition.Valid(color), "palette-word", "program.lookup");
                    return color;
                }).ToArray();
                Require(colorLookup.Length == 512, "palette-lookup-size", "program.lookup");
                return new RemapPaletteColors(System.Array.AsReadOnly(colorLookup));
            case "new-entity":
                Object(row, opcode, "op", "entity", "position", "facing", "sprite", "actions");
                return new AddMapEntity(new(Id(row, "entity")), Position(row.GetProperty("position")),
                    (byte)Number(row, "facing", 0, 3), Number(row, "sprite", 0, 255), Actions(row));
            case "quake": Object(row, opcode, "op", "amount"); return new SetMapQuake((byte)Number(row, "amount", 0, 255));
            case "reset-scene-map": Object(row, opcode, "op"); return new ReloadSceneMap(new(0, 0), ResetLayout: true);
            case "reload-scene-map": Object(row, opcode, "op", "camera"); return new ReloadSceneMap(Position(row.GetProperty("camera")));
            case "move-next-to-player":
                Object(row, opcode, "op", "entity", "direction");
                return new MoveEntityNextToPlayer(new(Id(row, "entity")), (byte)Number(row, "direction", 0, 3));
            case "wait-motion": Object(row, opcode, "op", "entity"); return new WaitForEntityMotion(new(Id(row, "entity")));
            case "roof-at":
            case "door-at":
                Object(row, opcode, "op", "position");
                return new ApplyMapLayoutEvent(Position(row.GetProperty("position")), opcode == "roof-at");
            case "flash-entity-position":
                Object(row, opcode, "op", "entity");
                return new FlashEntityPosition(new(Id(row, "entity")));
            case "position":
                Object(row, opcode, "op", "entity", "position", "facing");
                return new SetEntityPosition(new(Id(row, "entity")), Position(row.GetProperty("position")), (byte)Number(row, "facing", 0, 7));
            case "hide": Object(row, opcode, "op", "entity", "removeAliases"); return new HideMapEntity(new(Id(row, "entity")), Boolean(row, "removeAliases"));
            case "move-off-map": Object(row, opcode, "op", "entity"); return new MoveEntityOffMap(new(Id(row, "entity")));
            case "speaker": Object(row, opcode, "op", "entity"); return new SetDialogueSpeaker(row.GetProperty("entity").ValueKind == JsonValueKind.Null ? null : new EntityRef(Id(row, "entity")));
            case "camera-target": Object(row, opcode, "op", "position"); return new SetCameraTarget(Position(row.GetProperty("position")));
            case "camera-entity": Object(row, opcode, "op", "entity"); return new SetCameraEntity(row.GetProperty("entity").ValueKind == JsonValueKind.Null ? null : new EntityRef(Id(row, "entity")));
            case "scene-map": Object(row, opcode, "op", "map", "camera"); return new LoadSceneMap(new(Id(row, "map")), Position(row.GetProperty("camera")));
            case "setup-entities":
                Object(row, opcode, "op", "position", "facing");
                return new LoadSetupEntities(Position(row.GetProperty("position")), (byte)Number(row, "facing", 0, 3));
            case "scene-entities":
                Object(row, opcode, "op", "population", "position", "facing", "entities");
                var entities = ReadEntities(row);
                Require(entities.Length <= 48 && entities.All(entity => entity.Sprite is not null), "scene-entities", "program.entities");
                return new LoadSceneEntities(ExplorationPopulationReader.Read(row.GetProperty("population")), Position(row.GetProperty("position")),
                    (byte)Number(row, "facing", 0, 3), System.Array.AsReadOnly(entities));
            case "visibility": Object(row, opcode, "op", "entity", "visible"); return new SetEntityVisibility(new(Id(row, "entity")), Boolean(row, "visible"));
            case "motion":
                ObjectOptional(row, opcode, "installation", "op", "entity", "actions", "wait");
                var installation = EntityScriptInstallation.Preserve;
                if (row.TryGetProperty("installation", out _))
                {
                    Require(Enum.GetNames<EntityScriptInstallation>().Contains(Text(row, "installation")),
                        "entity-script-installation", "program.installation");
                    installation = Enum.Parse<EntityScriptInstallation>(Text(row, "installation"));
                }
                return new StartEntityMotion(new(Id(row, "entity")), Actions(row), Boolean(row, "wait"), installation);
            case "request-current-map": Object(row, opcode, "op"); return new RequestCurrentMap();
            case "restore-cached-roof": Object(row, opcode, "op"); return new RestoreCachedRoof();
            case "reload-default-entities": Object(row, opcode, "op", "map"); return new ReloadDefaultEntities(new(Id(row, "map")));
            case "face-entity": Object(row, opcode, "op", "entity", "target"); return new FaceOtherEntity(new(Id(row, "entity")), new(Id(row, "target")));
            case "reload-setup-entities":
                Object(row, opcode, "op", "map", "setup");
                return new ReloadDefaultEntities(new(Id(row, "map")), new MapSetupId(Id(row, "setup")));
            case "follow":
                Object(row, opcode, "op", "entity", "leader", "x", "y");
                var follower = new EntityRef(Id(row, "entity"));
                ActorRef? guard = null;
                if (source is not null)
                {
                    // csc2C tests the high byte of the follower word before either entity lookup.
                    ushort operand = 0;
                    Require(follower.Value.StartsWith("entity-", StringComparison.Ordinal) &&
                        ushort.TryParse(follower.Value.AsSpan(7), System.Globalization.NumberStyles.None,
                            System.Globalization.CultureInfo.InvariantCulture, out operand), "source-follow-operand", "follow.entity");
                    int member = operand >> 8;
                    if (member < 30) guard = new("ally-" + member.ToString(System.Globalization.CultureInfo.InvariantCulture));
                }
                return new FollowEntity(follower, new(Id(row, "leader")), Number(row, "x", -127, 127), Number(row, "y", -127, 127), guard);
            case "wait-entity": Object(row, opcode, "op", "entity"); return new WaitForEntity(new(Id(row, "entity")));
            case "field-dissolve":
                Object(row, opcode, "op", "from", "to");
                return new FieldDissolve(Position(row.GetProperty("from")), Position(row.GetProperty("to")));
            case "segment-boundary": Object(row, opcode, "op"); return new DialogueSegmentBoundary();
            case "wait-ticks": Object(row, opcode, "op", "ticks"); return new WaitProgramTicks(Number(row, "ticks", 0, 65535));
            case "present":
                ObjectOptional(row, opcode, ["op", "kind", "resource", "entity", "position"], "fullBlack", "durationTicks", "soundCommand");
                Require(Enum.GetNames<PresentationCueKind>().Contains(Text(row, "kind")), "presentation-cue", "program.kind", true);
                FullBlackFade? fullBlack = null;
                int? soundCommand = row.TryGetProperty("soundCommand", out _) ? Number(row, "soundCommand", 65, 120) : null;
                if (soundCommand is not null)
                    Require(Text(row, "kind") == "Sound" && row.GetProperty("resource").ValueKind == JsonValueKind.Null,
                        "sound-command-binding", "program.soundCommand", true);
                if (row.TryGetProperty("fullBlack", out var full))
                {
                    Object(full, "fullBlack", "period");
                    Require(Text(row, "kind") is "FadeIn" or "FadeOut" && Text(row, "resource") == "black",
                        "full-black-fade-binding", "program.fullBlack", true);
                    fullBlack = new(full.GetProperty("period").ValueKind == JsonValueKind.Null ? null : (byte)Number(full, "period", 1, 255));
                }
                return new PresentCue(Enum.Parse<PresentationCueKind>(Text(row, "kind")), row.GetProperty("resource").ValueKind == JsonValueKind.Null ? null : Text(row, "resource"),
                    row.GetProperty("entity").ValueKind == JsonValueKind.Null ? null : new EntityRef(Id(row, "entity")),
                    row.GetProperty("position").ValueKind == JsonValueKind.Null ? null : Position(row.GetProperty("position")), fullBlack,
                    row.TryGetProperty("durationTicks", out _) ? Number(row, "durationTicks", 1, 65535) : null, soundCommand);
            case "queue-warp":
                Object(row, opcode, "op", "map", "position", "facing");
                return new QueueMapWarp(new(Id(row, "map")), Position(row.GetProperty("position")), (byte)Number(row, "facing", 0, 3));
            case "queue-current-map":
                Object(row, opcode, "op", "position", "facing");
                return new QueueCurrentMapWarp(Position(row.GetProperty("position")), (byte)Number(row, "facing", 0, 3));
            case "transfer":
                Object(row, opcode, "op", "map", "position", "facing", "loadMode");
                string loadMode = Text(row, "loadMode"); Require(loadMode is "rebuild" or "preserve", "map-load-mode", "program.loadMode", true);
                return new TransferToMap(new(Id(row, "map")), Position(row.GetProperty("position")), (byte)Number(row, "facing", 0, 3),
                    loadMode == "rebuild" ? MapLoadMode.Rebuild : MapLoadMode.Preserve);
            case "native-call":
                Object(row, opcode, "op", "symbol", "source"); return new UnsupportedInstruction(Text(row, "symbol"), Text(row, "source"));
            default: throw new AdmissionIssue(new(Application.Runtime.SessionFailureKind.ContentError, "unknown-instruction", "program.op", "unknown instruction"));
        }
    }

    private static EntityActionProgram Actions(JsonElement row)
    {
        var actions = new List<EntityAction>();
        foreach (var action in Array(row, "actions"))
        {
            string opcode = Text(action, "op");
            switch (opcode)
            {
                case "move":
                    ObjectOptional(action, opcode, "wait", "op", "x", "y");
                    actions.Add(new MoveEntityRelative(Number(action, "x", -63, 63), Number(action, "y", -63, 63),
                        !action.TryGetProperty("wait", out _) || Boolean(action, "wait"))); break;
                case "random-walk": Object(action, opcode, "op", "x", "y", "radius"); actions.Add(new RandomWalkEntity(new(Number(action, "x", 0, 63), Number(action, "y", 0, 63)), Number(action, "radius", 0, 63))); break;
                case "destination":
                    ObjectOptional(action, opcode, "wait", "op", "position");
                    actions.Add(new MoveEntityAbsolute(Position(action.GetProperty("position")),
                        Wait: !action.TryGetProperty("wait", out _) || Boolean(action, "wait"))); break;
                case "position": Object(action, opcode, "op", "position"); actions.Add(new PositionEntity(Position(action.GetProperty("position")))); break;
                case "face": Object(action, opcode, "op", "facing"); actions.Add(new FaceEntity((byte)Number(action, "facing", 0, 7))); break;
                case "wait": Object(action, opcode, "op", "ticks"); actions.Add(new WaitEntityTicks((byte)Number(action, "ticks", 0, 255))); break;
                case "wait-timer":
                    Object(action, opcode, "op", "operand");
                    actions.Add(new WaitEntityTimer(unchecked((byte)Number(action, "operand", 0, 65535)))); break;
                case "speed": Object(action, opcode, "op", "x", "y"); actions.Add(new SetEntitySpeed((ushort)Number(action, "x", 0, 384), (ushort)Number(action, "y", 0, 384))); break;
                case "animation-counter": Object(action, opcode, "op", "counter"); actions.Add(new SetEntityAnimationCounter((byte)Number(action, "counter", 0, 255))); break;
                case "acceleration": Object(action, opcode, "op", "x", "y"); actions.Add(new SetEntityAcceleration((byte)Number(action, "x", 0, 255), (byte)Number(action, "y", 0, 255))); break;
                case "flags":
                    Object(action, opcode, "op", "field", "mask", "value");
                    string field = Text(action, "field"); Require(field is "a" or "b", "entity-flag-field", "program.actions");
                    actions.Add(new ChangeEntityFlags(field == "b", (byte)Number(action, "mask", 0, 255), (byte)Number(action, "value", 0, 255))); break;
                case "clone-physical-position": Object(action, opcode, "op", "slot"); actions.Add(new ClonePhysicalPosition(Number(action, "slot", 0, 62))); break;
                case "move-own-facing": Object(action, opcode, "op", "distance"); actions.Add(new MoveOwnFacing(Number(action, "distance", -128, 127))); break;
                case "follow-physical": Object(action, opcode, "op", "slot", "x", "y"); actions.Add(new FollowPhysical(Number(action,"slot",0,62), Number(action,"x",-128,127), Number(action,"y",-128,127))); break;
                case "wait-destination": Object(action, opcode, "op"); actions.Add(new WaitEntityDestination()); break;
                case "sound": Object(action, opcode, "op", "command"); actions.Add(new EntitySound(Number(action,"command",0,255))); break;
                case "sprite": Object(action, opcode, "op", "sprite"); actions.Add(new SetActionSprite(Number(action, "sprite", 0, 255))); break;
                case "sprite-size": Object(action, opcode, "op", "size"); actions.Add(new SetGlobalSpriteSize((ushort)Number(action, "size", 0, 65535))); break;
                case "refresh-sprite": Object(action, opcode, "op", "source"); actions.Add(new RefreshEntitySprite(Text(action, "source"))); break;
                case "jump": Object(action, opcode, "op", "instruction"); actions.Add(new JumpEntityAction(Number(action, "instruction", 0, 4096))); break;
                case "idle": Object(action, opcode, "op"); actions.Add(new IdleEntityAction()); break;
                case "native-call": Object(action, opcode, "op", "symbol", "source"); actions.Add(new UnsupportedEntityAction(Text(action, "symbol"), Text(action, "source"))); break;
                default: Require(false, "entity-action", "program.actions.op", true); break;
            }
        }
        Require(actions.Count is >= 1 and <= 4096, "entity-action-length", "program.actions");
        actions.Add(new StopEntityActions());
        Require(actions.OfType<JumpEntityAction>().All(jump => jump.Instruction < actions.Count), "unresolved-entity-target", "program.actions");
        return new(actions);
    }

    private static void Link(ExplorationDefinition definition)
    {
        void Target(ProgramLocation? location)
        {
            if (location is not { } target) return;
            Require(definition.Programs.TryGetValue(target.Program, out var program) && target.Instruction >= 0 &&
                target.Instruction < program.Instructions.Count, "unresolved-program-target", "program.target");
        }
        foreach (var map in definition.Maps.Values.SelectMany(map => new[] { map }.Concat(map.Setups.Values.Select(setup =>
            new ExplorationMapDefinition(map.Map, map.Layout, map.Traversal, setup.Entities, setup.Events, setup.OnLoad,
                inputProgram: setup.InputProgram, population: setup.Population, search: setup.Search)))))
        {
            if (definition.Visuals is { } visuals)
            {
                Require(visuals.Maps.TryGetValue(map.Map, out var visual), "missing-map-visual", "presentation.maps");
                Require(map.Layout.Words.All(word => (word & 0x3FF) < visual!.Blocks.Count), "map-block-binding", "presentation.blocks");
                Require(map.Search is not { Chests.Count: > 0 } search ||
                    new[] { search.ClosedChest, search.OpenChest }.All(word => (word & 0x3FF) < visual!.Blocks.Count),
                    "search-chest-block-binding", "presentation.blocks");
                var sprites = map.Population is { } population
                    ? map.Entities.Where(entity => entity.Sprite >= population.AllyCount).Select(entity => entity.Sprite)
                        .Concat(population.Followers.Where(follower => follower.Character >= population.AllyCount).Select(follower => (int?)follower.Sprite))
                        .Concat((population.AllySprites ?? []).SelectMany(sprite => sprite.ReferencedSprites())).Append(population.PlayerSprite)
                    : map.Entities.Select(entity => entity.Sprite);
                Require(sprites.All(sprite => sprite is null || visuals.Sprites.ContainsKey(sprite.Value)), "missing-sprite-visual", "presentation.sprites");
            }
            Target(map.OnLoad); Target(map.InputProgram);
            foreach (var description in map.Search?.Descriptions ?? []) Target(description.Program);
            foreach (var route in map.Battles)
            {
                Target(route.BeforeProgram); Target(route.StartProgram); Target(route.LoadProgram);
                if (route.Outcome is not { } outcome) continue;
                Target(outcome.AfterProgram); Target(outcome.DefeatedProgram); Target(outcome.DefeatProgram); Target(outcome.ReturnProgram);
                Require(definition.Maps.ContainsKey(outcome.EgressMap), "missing-map", "map.battle.outcome.egress");
                if (outcome.CompletedDefeatMap is { } handoff)
                    Require(definition.Maps.ContainsKey(handoff) && route.UnlockedFlag is not null && route.CompletedFlag is not null,
                        "completed-defeat-route", "map.battle.outcome.completedDefeatMap");
            }
            foreach (var entry in map.Events)
            {
                Target(entry.Program);
                if (entry.DestinationMap is { } destination) Require(definition.Maps.ContainsKey(destination), "missing-map", "event.map");
                if (entry.Entity is { } entity)
                    Require(map.Entities.Any(row => row.Entity == entity) || (map.Population is not null &&
                        entity.Value.StartsWith("entity-", StringComparison.Ordinal) && int.TryParse(entity.Value.AsSpan(7), out int identity) &&
                        identity is >= 0 and < 32 or >= 128 and < 160), "missing-entity", "event.entity");
            }
        }
        foreach (var program in definition.Programs.Values)
            foreach (var instruction in program.Instructions)
                switch (instruction)
                {
                    case JumpProgram jump: Target(jump.Target); break;
                    case BranchHasItem branch: Target(branch.Target); break;
                    case BranchPackSpace branch: Target(branch.Target); break;
                    case TryAddPartyItem add: Target(add.FullTarget); break;
                    case BranchRemovedPartyMember branch: Target(branch.Target); break;
                    case BranchAlive branch: Target(branch.Target); break;
                    case BranchFlag branch: Target(branch.Target); break;
                    case BranchInteractionFacing branch: Target(branch.Target); break;
                    case ChooseYesNo choice: Target(choice.NoTarget); break;
                    case BranchEntityCoordinates branch: Target(branch.Target); break;
                    case CallProgram call: Target(call.Target); break;
                    case SourceRandomBattle random: Target(random.OnRequest); break;
                    case SetEgressMap egress: Require(definition.Maps.ContainsKey(egress.Map), "missing-map", "program.egressMap"); break;
                    case RandomTextCursor random:
                        Require(random.First + random.Count <= 65535 && Enumerable.Range(random.First, random.Count).All(definition.Texts.ContainsKey),
                            "missing-dialogue-text", "program.text"); break;
                    case TransferToMap transfer: Require(definition.Maps.ContainsKey(transfer.Map), "missing-map", "program.map"); break;
                    case QueueMapWarp warp: Require(definition.Maps.ContainsKey(warp.Map), "missing-map", "program.map"); break;
                    case ParkRaft park:
                        Require(definition.Maps.ContainsKey(park.Berth.Map) && (definition.Visuals is null || definition.Visuals.Sprites.ContainsKey(61)),
                            "raft-berth-binding", "program.raft"); break;
                    case LoadSceneMap load: Require(definition.Maps.ContainsKey(load.Map), "missing-map", "program.map"); break;
                    case InitializeTacticalBase headquarters when definition.Visuals is { } visuals:
                        Require(visuals.Sprites.ContainsKey(headquarters.DeadSprite), "missing-sprite-visual", "program.deadSprite"); break;
                    case SetEntitySprite { Ally: false } sprite when definition.Visuals is { } visuals:
                        Require(visuals.Sprites.ContainsKey(sprite.Sprite), "missing-sprite-visual", "program.sprite"); break;
                    case AddMapEntity add when definition.Visuals is { } visuals:
                        Require(add.Sprite == 255 && add.Entity.Value.StartsWith("entity-", StringComparison.Ordinal) &&
                            int.TryParse(add.Entity.Value.AsSpan("entity-".Length), out int member) && member is >= 0 and < 30
                            ? visuals.Sprites.ContainsKey(190) : visuals.Sprites.ContainsKey(add.Sprite), "missing-sprite-visual", "program.sprite"); break;
                    case LoadSceneEntities load when definition.Visuals is { } visuals:
                        var sprites = load.Entities.Where(entity => entity.Sprite >= load.Population.AllyCount).Select(entity => entity.Sprite)
                            .Concat((load.Population.AllySprites ?? []).SelectMany(sprite => sprite.ReferencedSprites()))
                            .Concat(load.Population.Followers.Where(follower => follower.Character >= load.Population.AllyCount).Select(follower => (int?)follower.Sprite))
                            .Append(load.Population.PlayerSprite);
                        Require(sprites.All(sprite => sprite is null || visuals.Sprites.ContainsKey(sprite.Value)), "missing-sprite-visual", "presentation.sprites"); break;
                }
    }
    internal static ProgramLocation RequiredLocation(JsonElement value) => Location(value) ?? throw new AdmissionIssue(
        new(Application.Runtime.SessionFailureKind.ContentError, "program-target-required", "program.target", "program target required"));
    private static ProgramLocation? Location(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Null) return null;
        Object(value, "program-location", "program", "instruction");
        return new(Id(value, "program"), Number(value, "instruction", 0, 65535));
    }
    internal static MapPosition Position(JsonElement value)
    { Object(value, "position", "x", "y"); return new(Number(value, "x", 0, 63), Number(value, "y", 0, 63)); }
    private static int? NullableNumber(JsonElement row, string key, int maximum) =>
        row.GetProperty(key).ValueKind == JsonValueKind.Null ? null : Number(row, key, 0, maximum);
}
