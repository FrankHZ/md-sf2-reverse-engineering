using System.Text.Json;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Domain.Gameplay.Sf2;

namespace Sf2.Remake.Content.Scenarios;

public sealed class AuthoredScenarioPackageReader : IScenarioSource
{
    private readonly Func<byte[]> _read;
    private readonly FieldModSelection? _selection;
    public AuthoredScenarioPackageReader(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        _read = () => File.ReadAllBytes(path);
    }
    private AuthoredScenarioPackageReader(byte[] bytes) { _read = () => bytes; }
    public static AuthoredScenarioPackageReader FromDocumentBytes(IEnumerable<byte> bytes) => new(bytes.ToArray());

    public static AuthoredScenarioPackageReader HarborArrival(string path, string modRoot, params FieldModRelease[] mods) =>
        mods.Length == 0 ? new(path) : new(path, new FieldModSelection(path, modRoot, mods));

    private AuthoredScenarioPackageReader(string path, FieldModSelection selection) : this(path) =>
        _selection = selection;

    public ScenarioReadResult Read()
    {
        try
        {
            byte[] bytes = _read();
            Require(bytes.Length <= 4 * 1024 * 1024, "document-size", "document");
            if (_selection is not null) return _selection.Read(bytes);
            using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 32 });
            var root = document.RootElement;
            return root.ValueKind == JsonValueKind.Object && root.TryGetProperty("formatVersion", out var version) &&
                version.ValueKind == JsonValueKind.Number && version.TryGetInt32(out int number) && number == 8 ? ExplorationContentReader.ReadAuthored(root) : DecodeBattle(root);
        }
        catch (AdmissionIssue issue) { return new ScenarioReadRejected(issue.Failure); }
        catch (BattleRuleException error)
        { return new ScenarioReadRejected(new(error.Unsupported ? SessionFailureKind.UnsupportedCapability : SessionFailureKind.ContentError,
            error.Code, error.Field, error.Code.Replace('-', ' '))); }
        catch (JsonException) { return Rejected("json-syntax", "document"); }
        catch (IOException) { return Rejected("content-read", "document"); }
        catch (UnauthorizedAccessException) { return Rejected("content-read", "document"); }
    }

    internal static ScenarioReadAccepted DecodeBattle(JsonElement root, bool allowLeaderCleanup = false)
    {
        ObjectOptional(root, "document", ["formatVersion", "package", "profile", "ruleProfile", "start", "terrains", "maps", "spells", "actors", "encounters"],
            "items", "battlePoison", "battleStory", "dropItems", "battleDiscard", "battleGive", "weapons", "growth");
        Require(Number(root, "formatVersion", 7, 7) == 7, "format-version", "formatVersion");
        Require(Text(root, "profile") == "public-authored", "profile", "profile");
        Require(Text(root, "ruleProfile") == "sf2-semantic-subset-v1", "rule-profile", "ruleProfile", true);
        bool poison = root.TryGetProperty("battlePoison", out _);
        if (poison) Require(Text(root, "battlePoison") == "fixed-two-after-turn",
            "poison-standalone-only", "battlePoison", true);
        string package = Id(root, "package");
        var start = root.GetProperty("start");
        ObjectOptional(start, "start", ["encounter", "initialVitals", "mainSeed", "thinkingSeed", "gold", "actors",
            .. poison ? new[] { "firstAlly" } : []], "itemCustody", "story");
        Require(Text(start, "initialVitals") == "authored-controlled", "initial-vitals-policy", "start.initialVitals");
        string selectedEncounter = Id(start, "encounter");
        uint mainSeed = WordImage(start, "mainSeed"), thinkingSeed = WordImage(start, "thinkingSeed");

        var terrains = new Dictionary<string, (int Width, int Height, BattleTerrain[] Cells)>(StringComparer.Ordinal);
        foreach (var terrain in Array(root, "terrains"))
        {
            Object(terrain, "terrain", "id", "legend", "rows");
            string id = Id(terrain, "id");
            var legendInput = terrain.GetProperty("legend");
            Require(legendInput.ValueKind == JsonValueKind.Object, "object-required", "terrain.legend");
            var legend = new Dictionary<char, BattleTerrain>();
            foreach (var entry in legendInput.EnumerateObject())
            {
                Require(entry.Name.Length == 1 && entry.Name[0] is >= '!' and <= '~', "terrain-symbol", "terrain.legend");
                Object(entry.Value, "terrain.definition", "surface", "protection");
                string surfaceName = Text(entry.Value, "surface"), protectionName = Text(entry.Value, "protection");
                Require(surfaceName is "open" or "brush" or "rough" or "deep" or "impassable" or "barrier",
                    "terrain-surface", "terrain.legend.surface", true);
                Require(protectionName is "none" or "light" or "heavy", "terrain-protection", "terrain.legend.protection", true);
                var surface = surfaceName switch {
                    "open" => TerrainSurface.Open, "brush" => TerrainSurface.Brush, "rough" => TerrainSurface.Rough,
                    "deep" => TerrainSurface.Deep, "impassable" => TerrainSurface.Impassable, _ => TerrainSurface.Barrier };
                var protection = protectionName switch {
                    "none" => TerrainProtection.None, "light" => TerrainProtection.Light, _ => TerrainProtection.Heavy };
                Require(legend.TryAdd(entry.Name[0], new(surface, protection)), "duplicate-terrain-symbol", "terrain.legend");
            }
            var rows = Array(terrain, "rows").Select(row =>
            {
                Require(row.ValueKind == JsonValueKind.String, "terrain-row", "terrain.rows");
                return row.GetString()!;
            }).ToArray();
            Require(rows.Length is >= 1 and <= 48, "terrain-height", "terrain.rows");
            int width = rows[0].Length;
            Require(width is >= 1 and <= 48 && rows.All(row => row.Length == width), "terrain-width", "terrain.rows");
            var cells = Enumerable.Repeat(new BattleTerrain(TerrainSurface.Barrier, TerrainProtection.None), 2304).ToArray();
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < width; x++)
                {
                    char entry = rows[y][x];
                    Require(legend.ContainsKey(entry), "missing-terrain-definition", "terrain.rows");
                    cells[y * 48 + x] = legend[entry];
                }
            Require(terrains.TryAdd(id, (width, rows.Length, cells)), "duplicate-terrain", "terrains.id");
        }
        var maps = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var map in Array(root, "maps"))
        {
            Object(map, "map", "id", "terrain");
            string id = Id(map, "id"), terrain = Id(map, "terrain");
            Require(terrains.ContainsKey(terrain), "missing-terrain", "maps.terrain");
            Require(maps.TryAdd(id, terrain), "duplicate-map", "maps.id");
        }
        var spells = new Dictionary<SpellRef, HealingSpellDefinition>();
        var retreats = new Dictionary<SpellRef, RetreatSpellDefinition>();
        var attacks = new Dictionary<SpellRef, AttackSpellDefinition>();
        var supports = new Dictionary<SpellRef, SupportSpellDefinition>();
        foreach (var spell in Array(root, "spells"))
        {
            Object(spell, "spell", "id", "level", "mpCost", "minimumRange", "maximumRange", "effect");
            var key = new SpellRef(Id(spell, "id"), (byte)Number(spell, "level", 1, 4));
            var effect = spell.GetProperty("effect");
            if (Text(effect, "kind") == "cure-poison")
            {
                Object(effect, "spell.effect", "kind");
                Require(key.Level == 1 && !retreats.ContainsKey(key) && !attacks.ContainsKey(key) && !supports.ContainsKey(key),
                    "poison-cure-definition", "spells", true);
                byte min = (byte)Number(spell, "minimumRange", 0, 3);
                Require(spells.TryAdd(key, new(key, (byte)Number(spell, "mpCost", 0, 255), 0,
                    min, (byte)Number(spell, "maximumRange", min, 3), CuresPoison: true)), "duplicate-spell", "spells.id/level");
                continue;
            }
            Require(!supports.ContainsKey(key), "duplicate-spell", "spells.id/level");
            if (Text(effect, "kind") is "dispel" or "slow" or "boost" or "sleep" or "muddle")
            {
                Object(effect, "spell.effect", "kind", "radius");
                var support = new SupportSpellDefinition(key, (byte)Number(spell, "mpCost", 0, 255),
                    (byte)Number(spell, "minimumRange", 0, 255), (byte)Number(spell, "maximumRange", 0, 255), (byte)Number(effect, "radius", 0, 255));
                Require(key.Value == Text(effect, "kind"), "support-spell-definition", "spell.effect");
                support.RequireSupported();
                Require(!spells.ContainsKey(key) && !retreats.ContainsKey(key) && !attacks.ContainsKey(key) && supports.TryAdd(key, support),
                    "duplicate-spell", "spells.id/level");
                continue;
            }
            if (Text(effect, "kind") is "attack" or "instant-death")
            {
                bool instantDeath = Text(effect, "kind") == "instant-death";
                if (instantDeath) Object(effect, "spell.effect", "kind", "radius");
                else Object(effect, "spell.effect", "kind", "power", "radius", "element");
                var element = instantDeath ? AttackSpellElement.Status : Text(effect, "element") switch
                {
                    "ice" => AttackSpellElement.Ice, "fire" => AttackSpellElement.Fire, "wind" => AttackSpellElement.Wind,
                    "neutral" => AttackSpellElement.Neutral,
                    _ => throw new BattleRuleException("attack-spell-element", "spell.effect.element", true),
                };
                var attack = new AttackSpellDefinition(key, (byte)Number(spell, "mpCost", 0, 255),
                    instantDeath ? (ushort)0 : (ushort)Number(effect, "power", 1, 255), (byte)Number(spell, "minimumRange", 1, 2),
                    (byte)Number(spell, "maximumRange", 1, 3), (byte)Number(effect, "radius", 0, 2), element);
                attack.RequireSupported();
                Require(!spells.ContainsKey(key) && !retreats.ContainsKey(key) && !supports.ContainsKey(key) && attacks.TryAdd(key, attack),
                    "duplicate-spell", "spells.id/level");
                continue;
            }
            Require(!attacks.ContainsKey(key), "duplicate-spell", "spells.id/level");
            if (Text(effect, "kind") == "retreat")
            {
                Object(effect, "spell.effect", "kind");
                Require(Number(spell, "minimumRange", 0, 0) == 0 && Number(spell, "maximumRange", 0, 0) == 0,
                    "retreat-range", "spell.range");
                Require(!spells.ContainsKey(key) && retreats.TryAdd(key, new(key, (byte)Number(spell, "mpCost", 0, 255))),
                    "duplicate-spell", "spells.id/level");
                continue;
            }
            if (Text(effect, "kind") == "aura")
            {
                Object(effect, "spell.effect", "kind", "adjustedPower", "fullRecovery", "radius");
                bool all = key.Level == 4;
                Require(Boolean(effect, "fullRecovery") == all, "aura-full-recovery", "spell.effect.fullRecovery", true);
                var aura = new HealingSpellDefinition(key, (byte)Number(spell, "mpCost", 0, 255),
                    (ushort)Number(effect, "adjustedPower", 0, 65535), (byte)Number(spell, "minimumRange", 0, 255),
                    (byte)Number(spell, "maximumRange", 0, 255), all ? HealingTargets.AuraAllAllies : HealingTargets.AuraRadius,
                    (byte)Number(effect, "radius", 0, 255));
                Require(!retreats.ContainsKey(key) && spells.TryAdd(key, aura), "duplicate-spell", "spells.id/level");
                continue;
            }
            Object(effect, "spell.effect", "kind", "adjustedPower", "fullRecovery");
            Require(Text(effect, "kind") == "heal", "spell-effect", "spell.effect.kind", true);
            Require(effect.GetProperty("fullRecovery").ValueKind is JsonValueKind.False or JsonValueKind.True,
                "boolean", "spell.effect.fullRecovery");
            Require(!effect.GetProperty("fullRecovery").GetBoolean(), "full-recovery", "spell.effect.fullRecovery", true);
            byte minimum = (byte)Number(spell, "minimumRange", 0, 255);
            byte maximum = (byte)Number(spell, "maximumRange", minimum, 255);
            var definition = new HealingSpellDefinition(key, (byte)Number(spell, "mpCost", 0, 255),
                (ushort)Number(effect, "adjustedPower", 0, 65535), minimum, maximum);
            Require(!retreats.ContainsKey(key) && spells.TryAdd(key, definition), "duplicate-spell", "spells.id/level");
        }
        var healingItems = new Dictionary<byte, HealingItemDefinition>();
        var retreatItems = new Dictionary<byte, RetreatItemDefinition>();
        if (root.TryGetProperty("items", out _))
            foreach (var item in Array(root, "items"))
            {
                Object(item, "item", "id", "name", "effect", "power", "minimumRange", "maximumRange");
                byte id = (byte)Number(item, "id", 0, 126);
                byte minimum = (byte)Number(item, "minimumRange", 0, 3);
                if (Text(item, "effect") == "consumable-retreat")
                {
                    Require(minimum == 0 && Number(item, "maximumRange", 0, 3) == 0 && Number(item, "power", 0, 254) == 0,
                        "retreat-item-range", "items", true);
                    Require(!healingItems.ContainsKey(id) && retreatItems.TryAdd(id, new(id, Text(item, "name"))), "duplicate-item", "items.id");
                    continue;
                }
                bool cure = Text(item, "effect") == "consumable-poison-cure";
                Require(cure || Text(item, "effect") == "consumable-healing", "item-effect", "items.effect", true);
                var definition = new HealingItemDefinition(id, Text(item, "name"), (ushort)Number(item, "power", cure ? 0 : 1, cure ? 0 : 254),
                    minimum, (byte)Number(item, "maximumRange", minimum, 3), cure);
                Require(!retreatItems.ContainsKey(id) && healingItems.TryAdd(id, definition), "duplicate-item", "items.id");
            }
        var weapons = BattleEquipmentReader.Weapons(root, allowLeaderCleanup);
        var weaponItems = Array(root, "encounters").SelectMany(encounter =>
        {
            Require(encounter.ValueKind == JsonValueKind.Object, "object-required", "encounter");
            return TarosEffectivenessReader.Weapons(encounter);
        })
            .Concat(weapons.Select(w => w.ItemId)).Distinct().ToArray();
        var dropItems = EnemyItemDropReader.Items(root);
        // In connected authored content the same admitted rows are field inventory metadata only.
        var discard = BattleDiscardReader.Read(root, false, dropItems, weapons, healingItems.Values, retreatItems.Values);
        if (allowLeaderCleanup && discard is not null)
            foreach (var item in discard.Items.Values)
            {
                var labels = healingItems.Values.Where(row => row.ItemId == item.ItemId).Select(row => row.Name)
                    .Concat(retreatItems.Values.Where(row => row.ItemId == item.ItemId).Select(row => row.Name))
                    .Concat(weapons.Where(row => row.ItemId == item.ItemId).Select(row => row.Name))
                    .Concat(dropItems.Values.Where(row => row.ItemId == item.ItemId).Select(row => row.Name));
                Require(labels.All(name => name == item.Name), "conflicting-field-item-name", "battleDiscard.items.name");
            }
        Require(dropItems.Keys.All(id => id == 0 ? !weaponItems.Contains(id) && !retreatItems.ContainsKey(id) :
            !healingItems.ContainsKey(id) && !retreatItems.ContainsKey(id)), "conflicting-item-type", "dropItems");
        Require(!weaponItems.Any(id => healingItems.ContainsKey(id) || retreatItems.ContainsKey(id)),
            "conflicting-item-type", "tarosEffectiveness.weaponItems");
        var actors = new Dictionary<ActorRef, BattleActorDefinition>();
        foreach (var actor in Array(root, "actors"))
        {
            ObjectOptional(actor, "actor", ["id", "classRule", "level", "maxHp", "maxMp",
                "attack", "defense", "agility", "extraRoundAction", "move", "items", "spells"], "physical", "equipment", "resistance");
            var id = new ActorRef(Id(actor, "id"));
            string className = Text(actor, "classRule");
            Require(className is "unpromoted-priest" or "ordinary" or "unpromoted-swordsman" or "unpromoted-warrior" or "unpromoted-knight" or "unpromoted-mage" or "unpromoted-archer" or "unpromoted-thief" or "unpromoted-tortoise",
                "class-rule", "actors.classRule", true);
            var items = Array(actor, "items").Select(value =>
            {
                Require(value.ValueKind == JsonValueKind.Number && value.TryGetUInt16(out _), "item-word", "actors.items");
                ushort word = value.GetUInt16();
                Require(word <= 511 && ((word & 127) == 127 || healingItems.ContainsKey((byte)(word & 127)) || retreatItems.ContainsKey((byte)(word & 127)) || weaponItems.Contains((byte)(word & 127)) || dropItems.ContainsKey((byte)(word & 127)) || discard?.Items.ContainsKey((byte)(word & 127)) == true),
                    "missing-item", "actors.items", true);
                return word;
            }).ToArray();
            Require(items.Length <= 4, "inventory-capacity", "actors.items");
            var loadout = new BattleSourceLoadout(items.Concat(Enumerable.Repeat((ushort)127, 4 - items.Length)), [63, 63, 63, 63]);
            PhysicalActorDefinition? physical = null;
            BattleMover mover = BattleMover.Regular;
            if (actor.TryGetProperty("physical", out var physicalInput))
            {
                Object(physicalInput, "actor.physical", "movementType", "critical", "promoted", "leader", "gold", "special");
                mover = Text(physicalInput, "movementType") switch
                {
                    "regular" => BattleMover.Regular, "healer" => BattleMover.Healer, "centaur" => BattleMover.Centaur,
                    "archer" => BattleMover.Archer, "stealth-archer" => BattleMover.StealthArcher, "mage" => BattleMover.Mage, "hovering" => BattleMover.Hovering,
                    _ => throw new BattleRuleException("physical-movement-type", "actors.physical.movementType", true),
                };
                Require(Text(physicalInput, "special") == "none", "physical-special-rule", "actors.physical.special", true);
                var criticalInput = physicalInput.GetProperty("critical");
                ObjectOptional(criticalInput, "actors.physical.critical", ["chance", "damageBonus"], "doubleChance", "counterChance");
                string chance = Text(criticalInput, "chance"), bonus = Text(criticalInput, "damageBonus");
                bool silence = (chance, bonus) == ("one-in-4", "silence");
                bool drain = (chance, bonus) == ("one-in-4", "mp-drain");
                Require(silence || drain || (chance, bonus) is ("one-in-32", "half") or ("one-in-16", "quarter"),
                    "physical-critical-rule", "actors.physical.critical", true);
                var critical = drain ? PhysicalCriticalRule.MagicDrain : silence ? PhysicalCriticalRule.Silence : chance == "one-in-32" ? PhysicalCriticalRule.OneIn32WithHalfBonus
                    : PhysicalCriticalRule.OneIn16WithQuarterBonus;
                if (!silence && !drain && criticalInput.TryGetProperty("doubleChance", out _))
                {
                    Require(Text(criticalInput, "doubleChance") == "one-in-16" && chance == "one-in-16" && bonus == "quarter",
                        "physical-double-rule", "actors.physical.critical", true);
                    critical = PhysicalCriticalRule.Thief;
                }
                if (!silence && !drain && criticalInput.TryGetProperty("counterChance", out _))
                {
                    Require(Text(criticalInput, "counterChance") == "one-in-16" && chance == "one-in-32" && bonus == "half" &&
                        !criticalInput.TryGetProperty("doubleChance", out _), "physical-counter-rule", "actors.physical.critical", true);
                    critical = PhysicalCriticalRule.Cleric;
                }
                if (silence) Require(Text(criticalInput, "doubleChance") == "one-in-16" &&
                    Text(criticalInput, "counterChance") == "one-in-16", "physical-silence-prowess", "actors.physical.critical", true);
                if (drain) Require(Text(criticalInput, "doubleChance") == "one-in-32" &&
                    Text(criticalInput, "counterChance") == "one-in-32", "physical-mp-drain-prowess", "actors.physical.critical", true);
                bool promoted = Boolean(physicalInput, "promoted");
                Require(className == "ordinary" || !promoted, "class-promotion", "actors.physical.promoted");
                physical = new(critical, promoted, Boolean(physicalInput, "leader"),
                    (ushort)Number(physicalInput, "gold", 0, 65535));
            }
            ushort maximumHp = (ushort)Number(actor, "maxHp", 1, 65535);
            byte maximumMp = (byte)Number(actor, "maxMp", 0, 255);
            var learned = new List<SpellRef>();
            foreach (var reference in Array(actor, "spells"))
            {
                Object(reference, "spell-reference", "id", "level");
                var key = new SpellRef(Id(reference, "id"), (byte)Number(reference, "level", 1, 4));
                Require(spells.ContainsKey(key) || retreats.ContainsKey(key) || attacks.ContainsKey(key) || supports.ContainsKey(key), "missing-spell", "actors.spells");
                Require(!learned.Contains(key), "duplicate-learned-spell", "actors.spells");
                learned.Add(key);
            }
            Require(learned.Count <= 4, "spellbook-capacity", "actors.spells");
            var definition = new BattleActorDefinition(id,
                className switch { "unpromoted-priest" => BattleClassRule.UnpromotedPriest,
                    "unpromoted-swordsman" => BattleClassRule.UnpromotedSwordsman,
                    "unpromoted-warrior" => BattleClassRule.UnpromotedWarrior,
                    "unpromoted-knight" => BattleClassRule.UnpromotedKnight,
                    "unpromoted-mage" => BattleClassRule.UnpromotedMage,
                    "unpromoted-archer" => BattleClassRule.UnpromotedArcher,
                    "unpromoted-tortoise" => BattleClassRule.UnpromotedTortoise,
                    "unpromoted-thief" => BattleClassRule.UnpromotedThief, _ => BattleClassRule.Ordinary },
                (byte)Number(actor, "level", 0, 99), maximumHp, maximumMp,
                (byte)Number(actor, "attack", 0, 255), (byte)Number(actor, "defense", 0, 255),
                (byte)Number(actor, "agility", 0, 127), Boolean(actor, "extraRoundAction"),
                (byte)Number(actor, "move", 1, 255), learned, physical, mover: mover, sourceLoadout: loadout,
                equipment: BattleEquipmentReader.Actor(actor, weapons, weaponItems),
                resistance: actor.TryGetProperty("resistance", out _) ? (ushort)Number(actor, "resistance", 0, 65535) : (ushort)0);
            BattleEquipmentReader.Validate(definition);
            BattleDiscardReader.Validate(definition, discard);
            Require(actors.TryAdd(id, definition), "duplicate-actor", "actors.id");
        }
        var encounters = new Dictionary<string, BattleDefinition>(StringComparer.Ordinal);
        foreach (var encounter in Array(root, "encounters"))
        {
            ObjectOptional(encounter, "encounter", ["id", "map", "placements",
                .. poison ? new[] { "outcome" } : []], "initialization", "rewards", "tarosEffectiveness", "prismLaser", "itemDrops", "leaderCleanup", "search");
            BattleRewardDefinition? rewards = null;
            if (encounter.TryGetProperty("rewards", out var rewardInput))
            {
                Object(rewardInput, "encounter.rewards", "halvedExperience");
                rewards = new(Boolean(rewardInput, "halvedExperience"));
            }
            string id = Id(encounter, "id"), map = Id(encounter, "map");
            Require(maps.ContainsKey(map), "missing-map", "encounters.map");
            var terrain = terrains[maps[map]];
            var placements = new List<BattleDeploymentDefinition>();
            foreach (var placement in Array(encounter, "placements"))
            {
                ObjectOptional(placement, "placement", ["actor", "faction", "processingOrder", "control", "aiStrategy", "x", "y"],
                    "initialization", "controlPolicy", "sourceEnemy");
                var actorRef = new ActorRef(Id(placement, "actor"));
                Require(actors.ContainsKey(actorRef), "missing-actor", "placements.actor");
                var actor = actors[actorRef];
                string factionName = Text(placement, "faction");
                Require(factionName is "ally" or "enemy", "battle-faction", "placements.faction", true);
                var faction = factionName == "ally" ? BattleFaction.Ally : BattleFaction.Enemy;
                if (faction == BattleFaction.Enemy && actor.Equipment is { } equipment)
                    actor = actor.WithEquipment(new(equipment.BaseAttack, equipment.Weapons.Values, allowChanges: false));
                int order = Number(placement, "processingOrder", 0, int.MaxValue);
                string controlName = Text(placement, "control");
                Require(controlName is "player" or "automatic", "control-mode", "placements.control", true);
                var control = controlName == "player" ? BattleControl.Player : BattleControl.Automatic;
                BattleStrategyRef? aiStrategy = null;
                if (placement.GetProperty("aiStrategy").ValueKind != JsonValueKind.Null)
                {
                    string strategyName = Text(placement, "aiStrategy");
                    aiStrategy = new BattleStrategyRef(strategyName);
                }
                Require(faction != BattleFaction.Ally || actor.Level >= 1, "numeric-range", "actors.level");
                var position = new MapPosition(Number(placement, "x", 0, terrain.Width - 1), Number(placement, "y", 0, terrain.Height - 1));
                var initialization = AuthoredBattleInitializationReader.Placement(placement);
                if (initialization?.SpawnMode is not (2 or 3))
                    Require(BattleTerrainRules.MovementCost(terrain.Cells[position.Y * 48 + position.X]) > 0,
                        "blocked-placement", "placements");
                Require(!placements.Any(a => a.Actor == actorRef), "duplicate-placement", "placements.actor");
                Require(!placements.Any(a => a.ProcessingOrder == order), "duplicate-processing-order", "placements.processingOrder");
                bool sourceControl = placement.TryGetProperty("controlPolicy", out _);
                if (sourceControl) Require(Text(placement, "controlPolicy") == "source-ally-activation", "control-policy", "placements.controlPolicy", true);
                var deployment = new BattleDeploymentDefinition(actor, faction, order, control, aiStrategy, position, initialization, sourceControl);
                if (placement.TryGetProperty("sourceEnemy", out _))
                {
                    Require(faction == BattleFaction.Enemy, "source-enemy-faction", "placements.sourceEnemy");
                    deployment = deployment with { SourceEnemy = (byte)Number(placement, "sourceEnemy", 0, 255) };
                }
                BattleTurnFlow.ValidateDeployment(deployment);
                placements.Add(deployment);
            }
            Require(placements.Count(p => p.Faction == BattleFaction.Ally) <= 30 &&
                placements.Count(p => p.Faction == BattleFaction.Enemy) <= 32, "faction-capacity", "encounters.placements");
            BattleOutcomeDefinition? outcome = null;
            if (poison)
            {
                var terminal = encounter.GetProperty("outcome");
                Object(terminal, "encounter.outcome", "leader", "defeatedGateEnemy");
                outcome = new(new(Id(terminal, "leader")), new(Id(terminal, "defeatedGateEnemy")));
                Require(placements.Any(p => p.Actor == outcome.Leader && p.Faction == BattleFaction.Ally) &&
                    placements.Any(p => p.Actor == outcome.DefeatedGateEnemy && p.Faction == BattleFaction.Enemy),
                    "poison-outcome-actors", "encounter.outcome");
            }
            Require(encounters.TryAdd(id, new(id, new MapId(map), terrain.Width, terrain.Height, terrain.Cells, placements, spells.Values, rewards, outcome: outcome, initialization: AuthoredBattleInitializationReader.Read(encounter, placements), healingItems: healingItems.Values, retreatSpells: retreats.Values, retreatItems: retreatItems.Values,
                tarosEffectiveness: TarosEffectivenessReader.Read(encounter, placements, weaponItems),
                leaderCleanup: LeaderCleanupReader.Read(encounter, placements, allowLeaderCleanup),
                itemDrops: EnemyItemDropReader.Read(encounter, placements, dropItems),
                prismLaser: PrismLaserReader.Read(encounter, placements),
                give: BattleGiveReader.Read(root, allowLeaderCleanup, placements, weapons, healingItems.Values, retreatItems.Values), discard: allowLeaderCleanup ? null : discard, poison: poison, attackSpells: attacks.Values, supportSpells: supports.Values, search: BattleSearchReader.Read(encounter, terrain.Width, terrain.Height, healingItems.Values, retreatItems.Values, weapons))),
                "duplicate-encounter", "encounters.id");
        }
        Require(encounters.ContainsKey(selectedEncounter), "missing-encounter", "start.encounter");
        var startActors = new List<BattleActorStartInput>();
        foreach (var input in Array(start, "actors"))
        {
            ObjectOptional(input, "start.actor", ["actor", "hp", "mp", "exp", "kills", "defeats", "status", "positionOverride"],
                "initialization", "absent", "retainDeadPosition");
            MapPosition? position = null;
            var overrideInput = input.GetProperty("positionOverride");
            if (overrideInput.ValueKind != JsonValueKind.Null)
            {
                Object(overrideInput, "start.actor.positionOverride", "x", "y");
                position = new(Number(overrideInput, "x", 0, 47), Number(overrideInput, "y", 0, 47));
            }
            var initialized = AuthoredBattleInitializationReader.Start(input);
            startActors.Add(new(new ActorRef(Id(input, "actor")), (ushort)Number(input, "hp", 0, 65535),
                (byte)Number(input, "mp", 0, 255), (byte)Number(input, "exp", 0, 99),
                (ushort)Number(input, "kills", 0, 9999), (ushort)Number(input, "defeats", 0, 9999), StartStatus(input, poison, allowLeaderCleanup), position, ActivationWord: initialized.Word, Initialized: initialized.Initialized,
                Absent: input.TryGetProperty("absent", out _) && Boolean(input, "absent"),
                RetainDeadPosition: input.TryGetProperty("retainDeadPosition", out _) && Boolean(input, "retainDeadPosition")));
        }
        if (root.TryGetProperty("growth", out var growthRows))
        {
            Require(!allowLeaderCleanup, "growth-standalone-only", "growth", true);
            encounters = BattleGrowthReader.BindAuthored(growthRows, new ScenarioDefinition(package, encounters.Values))
                .ToDictionary(encounter => encounter.Encounter, StringComparer.Ordinal);
        }
        var battleStory = BattleStoryReader.Read(root, encounters.Values);
        var storyStart = BattleStoryReader.Start(start, encounters[selectedEncounter]);
        var startInput = new BattleStartInput(selectedEncounter, startActors, mainSeed, thinkingSeed,
            (uint)Number(start, "gold", 0, 9999999), itemCustody: EnemyItemDropReader.Start(start, BattleDiscardReader.CustodyItems(dropItems, discard)), storyFlags: storyStart.Flags, visuals: storyStart.Visuals, retainedSourceSlots: storyStart.Retained, deathCredit: poison ? new(start.GetProperty("firstAlly").ValueKind == JsonValueKind.Null ? null : new ActorRef(Id(start, "firstAlly"))) : null);
        ValidateStart(encounters[selectedEncounter], startInput, allowLeaderCleanup);
        // Drop/initialization-enabled encounters need fresh enemies on each entry. Their
        // controlled start is a definition input, never a replacement for live allies.
        IEnumerable<BattleDefinition> freshEncounters = encounters.Values.Any(encounter => encounter.ItemDrops is not null || encounter.Initialization is not null)
            ? encounters.Values : [];
        var defaults = freshEncounters.Select(encounter =>
        {
            var input = new BattleStartInput(encounter.Encounter,
                startActors.Where(actor => encounter.Deployments.Any(row => row.Actor == actor.Actor)),
                mainSeed, thinkingSeed, startInput.Gold, itemCustody: startInput.ItemCustody, storyFlags: startInput.StoryFlags, visuals: startInput.Visuals, retainedSourceSlots: startInput.RetainedSourceSlots, deathCredit: startInput.DeathCredit);
            ValidateStart(encounter, input, allowLeaderCleanup);
            return input;
        }).ToArray();
        return new(new ScenarioDefinition(package, encounters.Values, encounterStarts: defaults, battleStory: battleStory)
        {
            FieldPreparation = allowLeaderCleanup && discard is not null ? new(discard.Items.Values) : null,
        }, startInput);
    }

    private static void ValidateStart(BattleDefinition encounter, BattleStartInput start, bool connected)
    {
        if (!connected)
        {
            if (start.Actors.Any(actor => MuddleRules.Present(actor.Status))) BattleTurnFlow.Start(encounter, start);
            else BattleTurnFlow.ValidateStart(encounter, start);
            return;
        }
        // Carried Church status is field state, not permission for new battle effects.
        Require(start.Actors.All(actor => actor.Status == 0 || encounter.Deployments.Any(row =>
            row.Actor == actor.Actor && row.Faction == BattleFaction.Ally)), "actor-status", "start.actors.status", true);
        var neutral = new BattleStartInput(start.Encounter, start.Actors.Select(actor => actor with { Status = 0 }),
            start.MainSeed, start.ThinkingSeed, start.Gold, start.NewBattle, start.ActiveAllies, start.ItemCustody,
            start.StoryFlags, start.Visuals, start.RetainedSourceSlots, start.DeathCredit);
        BattleTurnFlow.ValidateStart(encounter, neutral);
    }

    private static ushort StartStatus(JsonElement input, bool poison, bool connected)
    {
        string status = Text(input, "status");
        if (connected && status is "none" or "stun" or "poison" or "poison-stun" or "curse" or "stun-curse" or "poison-curse" or "poison-stun-curse") return status switch
        {
            "none" => 0, "stun" => 1, "poison" => 2, "poison-stun" => 3,
            "curse" => 4, "stun-curse" => 5, "poison-curse" => 6, "poison-stun-curse" => 7,
            _ => throw new BattleRuleException("actor-status", "start.actors.status", true),
        };
        if (status == "none") return 0;
        if (status == "curse") return CurseRules.Mask;
        ushort packed = 0;
        foreach (string part in status.Split('-'))
        {
            ushort bits = part switch
            {
                "poison" when poison => 2,
                "muddle1" => 0x10, "muddle2" => 0x20, "muddle3" => 0x30,
                "confusion1" => 0x18, "confusion2" => 0x28, "confusion3" => 0x38,
                "sleep1" => 0x40, "sleep2" => 0x80, "sleep3" => 0xC0,
                "silence1" => 0x100, "silence2" => 0x200, "silence3" => 0x300,
                _ => throw new BattleRuleException("actor-status", "start.actors.status", true),
            };
            ushort family = bits switch { 2 => 2, < 0x40 => MuddleRules.Mask, < 0x100 => 0xC0, _ => 0x300 };
            Require((packed & family) == 0, "actor-status", "start.actors.status", true);
            packed |= bits;
        }
        return packed;
    }

}
