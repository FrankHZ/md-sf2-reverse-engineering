using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

internal static class PrivateBattleDefinitionReader
{
    // Existing manifests/extractions/static-data.json and enemy-promotion-data.json own these pins.
    internal const string StaticDigest = "BCEB7EE6EC4AEF592A27EC1053CFBE547D45D8171CE6510343C80CC94D04235A";
    internal const string EnemyDigest = "8E77363833F31861DB23765E5BEE7263EA2BD2D09F5F4DA869C302A83C25BE06";

    internal static PrivateBattleDefinitions Read(string staticPath, string enemyPath, string goldPath,
        BattleEncounterDefinition encounter, PrivateBattleStart start, IReadOnlyList<SourceAllyDefinition>? initialAllies = null,
        IReadOnlyList<byte>? growthSpells = null, IReadOnlyList<byte>? fieldItems = null, IReadOnlyList<byte>? repeatEnemies = null,
        IReadOnlyList<byte>? growthClasses = null)
    {
        var coreBytes = PrivateBattleEncounterReader.ReadInput(staticPath, StaticDigest, "static-data", maximumLength: 1048576);
        var enemyBytes = PrivateBattleEncounterReader.ReadInput(enemyPath, EnemyDigest, "enemy-data", maximumLength: 1048576);
        using var core = JsonDocument.Parse(coreBytes, new JsonDocumentOptions { MaxDepth = 32 });
        using var enemy = JsonDocument.Parse(enemyBytes, new JsonDocumentOptions { MaxDepth = 32 });
        using var gold = JsonDocument.Parse(PrivateBattleEncounterReader.ReadInput(goldPath,
            "16607CA1AE0477BC22FE81BEA044B7711D8C1EA3A31F4A0064C0288C026AD3DF", "enemy-gold", maximumLength: 16384));
        return Decode(core.RootElement, enemy.RootElement, gold.RootElement, encounter, start, initialAllies, growthSpells, fieldItems, repeatEnemies, growthClasses);
    }

    internal static PrivateBattleDefinitions Decode(JsonElement core, JsonElement enemy, JsonElement gold,
        BattleEncounterDefinition encounter, PrivateBattleStart start, IReadOnlyList<SourceAllyDefinition>? initialAllies = null,
        IReadOnlyList<byte>? growthSpells = null, IReadOnlyList<byte>? fieldItems = null, IReadOnlyList<byte>? repeatEnemies = null,
        IReadOnlyList<byte>? growthClasses = null)
    {
        Object(core, "static-data", "schemaVersion", "provenance", "romRangeConvention", "romRanges", "allies", "classes", "items", "spellNames", "spellDefinitions");
        Object(enemy, "enemy-data", "schemaVersion", "provenance", "romRangeConvention", "romRanges", "promotions", "enemies");
        _ = Number(core, "schemaVersion", 1, 1); _ = Number(enemy, "schemaVersion", 1, 1);
        var sources = Sources(core).Concat(Sources(enemy)).Distinct().ToArray();
        var classes = start.Allies.Select(row => row.ClassId).Concat(growthClasses ?? []).Distinct().Select(id => Class(FindId(core, "classes", id))).ToArray();
        var enemies = encounter.Placements.Where(row => row.Kind == EncounterEntityKind.Enemy)
            .Select(row => row.IdentityExpression).Distinct().Select(code => Enemy(FindCode(enemy, "enemies", code)))
            .Concat((repeatEnemies ?? []).Select(id => Enemy(FindId(enemy, "enemies", id)))).DistinctBy(row => row.Id).ToArray();
        var itemIds = start.Allies.SelectMany(row => row.Items).Select(word => (byte)(word & 127)).ToHashSet();
        // Retain shared supplies before possession so carried Use is available after
        // drops, later purchases and Continue in any admitted encounter.
        foreach (string code in new[] { "MEDICAL_HERB", "HEALING_SEED", "HEALING_DROP", "ANTIDOTE", "ANGEL_WING", "MITHRIL",
            "HEALING_WATER", "FAIRY_TEAR", "HEALING_RAIN", "SHINING_BALL", "BLIZZARD", "POWER_RING", "PROTECT_RING",
            "SHORT_SWORD", "SHORT_SPEAR", "BRONZE_LANCE", "SHORT_AXE", "WOODEN_ROD", "SHORT_ROD", "SHORT_KNIFE" })
            itemIds.Add((byte)Number(FindCode(core, "items", code), "id", 0, 126));
        // A mounted world can supply Fairy Powder after the encounter catalog is built.
        if (fieldItems?.Contains((byte)5) == true) itemIds.Add(5);
        if (fieldItems?.Contains((byte)92) == true) itemIds.Add(92);
        foreach (var row in enemies.SelectMany(row => row.Items)) itemIds.Add((byte)Number(FindCode(core, "items", row.Item), "id", 0, 127));
        foreach (var row in encounter.Placements)
            itemIds.Add((byte)Number(FindCode(core, "items", row.ItemExpression.Split('|')[0]), "id", 0, 127));
        var items = itemIds.Order().Select(id => Item(FindId(core, "items", id))).ToArray();
        var spellKeys = new HashSet<(byte Id, byte Level)>();
        foreach (byte packed in start.Allies.SelectMany(row => row.Spells).Concat(growthSpells ?? []))
            if ((packed & 63) != 63)
                for (byte level = 1; level <= (packed >> 6) + 1; level++) spellKeys.Add(((byte)(packed & 63), level));
        foreach (var row in enemies.SelectMany(row => row.Spells))
            for (byte level = 1; level <= row.Level; level++) AddSpell(row.Spell, level);
        foreach (var row in items) AddSpell(row.UseSpell, row.UseSpellLevel);
        if (classes.Any(row => row.Id == 28))
            for (byte level = 1; level <= 4; level++) AddSpell("KIWI", level);
        // Buying or finding an item supplies its source terms, without selecting its Use spell.
        if (fieldItems is not null)
            items = items.Concat(fieldItems.Where(id => !itemIds.Contains(id)).Select(id => Item(FindId(core, "items", id)))).ToArray();
        if (fieldItems is not null)
        {
            // Keep every equipment identity and exact source class mask independent of current custody.
            // Passive admission remains with PrivateFieldPreparation; retaining metadata does not bind Use.
            items = items.Concat(Array(core, "items").Where(row => Text(row, "itemTypeExpression").Split('|')
                .Any(type => type is "WEAPON" or "RING")).Select(Item)).DistinctBy(item => item.Id).ToArray();
            classes = Array(core, "classes").Select(Class).ToArray();
            foreach (var item in items) AddSpell(item.UseSpell, item.UseSpellLevel);
        }
        var spells = spellKeys.OrderBy(key => key.Id).ThenBy(key => key.Level).Select(key =>
        {
            string code = Text(FindId(core, "spellNames", key.Id), "code");
            var rows = Array(core, "spellDefinitions").Where(row => Text(row, "spell") == code && Number(row, "level", 1, 4) == key.Level).ToArray();
            Require(rows.Length == 1, "missing-or-duplicate-spell-definition", "spellDefinitions");
            return Spell(rows[0], key.Id, code);
        }).ToArray();
        // The pinned export distinguishes used enemy IDs from its unused ROM tail.
        Require(Text(gold, "upstreamCommit") == PrivateBattleEncounterReader.UpstreamCommit, "source-provenance", "enemy-gold");
        var rewards = Array(gold, "usedGold").Select(value => value.GetUInt16()).ToArray();
        Require(rewards.Length == 103, "enemy-gold-count", "enemy-gold");
        var selectedGold = enemies.Select(row => new SourceEnemyGold(row.Id, rewards[row.Id],
            Text(gold, "upstreamCommit"), Text(gold, "romSha256"), Text(gold, "sourcePath"),
            Number(gold.GetProperty("romRange"), "start", 0, int.MaxValue) + row.Id * 2));
        return new(encounter, sources, classes, items, spells, enemies, selectedGold, initialAllies);

        void AddSpell(string code, byte level)
        {
            if (code == "NOTHING") return;
            spellKeys.Add(((byte)Number(FindCode(core, "spellNames", code), "id", 0, 43), level));
        }
    }

    internal static IReadOnlyList<SourceAllyDefinition> OpeningAllies(string staticPath, JsonElement growth)
    {
        using var document = JsonDocument.Parse(PrivateBattleEncounterReader.ReadInput(staticPath, StaticDigest, "static-data", maximumLength: 1048576));
        var core = document.RootElement;
        _ = Sources(core).ToArray();
        Require(growth.ValueKind == JsonValueKind.Array, "initial-growth-required", "world.growth");
        var members = growth.EnumerateArray().Select(row => Text(row, "actor")).ToHashSet(StringComparer.Ordinal);
        Require(new[] { "ally-0", "ally-1", "ally-2" }.All(members.Contains), "initial-growth-members", "world.growth");
        var result = new List<SourceAllyDefinition>();
        foreach (var row in Array(core, "allies"))
        {
            byte id = (byte)Number(row, "id", 0, 255);
            if (id >= 30 || !members.Contains($"ally-{id}")) continue;
            var member = Ally(core, row);
            Require(growth.EnumerateArray().Count(g => Text(g, "actor") == "ally-" + id && Number(g, "classId", 0, 31) == member.ClassId) == 1,
                "initial-growth-required", "world.growth.ally-" + id);
            result.Add(member);
        }
        Require(result.Count == members.Count, "initial-growth-members", "world.growth");
        return result.AsReadOnly();
    }

    internal static IReadOnlyList<SourceAllyDefinition> SceneMembers(string staticPath)
    {
        using var document = JsonDocument.Parse(PrivateBattleEncounterReader.ReadInput(staticPath, StaticDigest, "static-data", maximumLength: 1048576));
        var core = document.RootElement;
        _ = Sources(core).ToArray();
        // These identities validate member-specific artwork, never gameplay initialization/growth.
        return Array(core, "allies").Where(row => Number(row, "id", 0, 255) < 30)
            .Select(row => Ally(core, row)).ToArray();
    }

    private static SourceAllyDefinition Ally(JsonElement core, JsonElement row)
    {
        Object(row, "ally", "id", "code", "displayName", "nameExpression", "startClass", "startLevel", "startItems");
        var sourceClass = Class(FindCode(core, "classes", Text(row, "startClass")));
        var items = Array(row, "startItems").Select(item =>
        {
            Object(item, "startItem", "expression", "item", "equipped");
            string code = Text(item, "item");
            bool equipped = Boolean(item, "equipped");
            Require(Text(item, "expression") == code + (equipped ? "|EQUIPPED" : ""), "initial-item-expression", "allies.startItems");
            // InitializeAllyCombatantEntry zero-extends each source byte into a runtime word.
            return (ushort)(Number(FindCode(core, "items", code), "id", 0, 127) | (equipped ? 128 : 0));
        }).ToArray();
        Require(items.Length == 4, "initial-item-slots", "allies.startItems");
        return new((byte)Number(row, "id", 0, 255), Text(row, "code"), Text(row, "displayName"), sourceClass.Id,
            (byte)Number(row, "startLevel", 1, 40), System.Array.AsReadOnly(items));
    }

    private static IEnumerable<EncounterSource> Sources(JsonElement document)
    {
        var source = document.GetProperty("provenance");
        Object(source, "provenance", "repository", "commit", "sources");
        Require(Text(source, "repository") == PrivateBattleEncounterReader.Repository &&
            Text(source, "commit") == PrivateBattleEncounterReader.UpstreamCommit, "source-provenance", "provenance");
        return Array(source, "sources").Select(row =>
        {
            Object(row, "source", "path", "sha256");
            return new EncounterSource(Text(source, "repository"), Text(source, "commit"), Text(row, "path"), Text(row, "sha256"));
        }).ToArray();
    }
    private static JsonElement FindId(JsonElement root, string table, byte id)
    {
        var rows = Array(root, table).Where(row => Number(row, "id", 0, 255) == id).ToArray();
        Require(rows.Length == 1, "missing-or-duplicate-definition", table); return rows[0];
    }
    private static JsonElement FindCode(JsonElement root, string table, string code)
    {
        var rows = Array(root, table).Where(row => Text(row, "code") == code).ToArray();
        Require(rows.Length == 1, "missing-or-duplicate-definition", table); return rows[0];
    }
    private static SourceClassDefinition Class(JsonElement row)
    {
        Object(row, "class", "id", "code", "nameExpression", "movement", "resistanceExpression", "resistanceTokens", "movementType", "prowessExpression", "prowessTokens");
        return new(B(row, "id"), Text(row, "code"), Text(row, "nameExpression"), B(row, "movement"),
            Text(row, "resistanceExpression"), Text(row, "movementType"), Text(row, "prowessExpression"));
    }
    private static SourceItemDefinition Item(JsonElement row)
    {
        Object(row, "item", "id", "code", "displayName", "nameExpression", "equipFlagsExpression", "equipFlagTokens", "range", "price", "itemTypeExpression", "itemTypeTokens", "useSpellExpression", "useSpell", "useSpellLevel", "equipEffects");
        var range = row.GetProperty("range"); Object(range, "item.range", "min", "max");
        var effects = Array(row, "equipEffects").Select(effect =>
        { Object(effect, "effect", "type", "parameter"); return new SourceEquipEffect(Text(effect, "type"), Number(effect, "parameter", -65535, 65535)); }).ToArray();
        Require(effects.Length == 3, "equip-effect-count", "item.equipEffects");
        return new(B(row, "id"), Text(row, "code"), Text(row, "displayName"), Text(row, "nameExpression"), Text(row, "equipFlagsExpression"),
            Strings(row, "equipFlagTokens"), B(range, "min"), B(range, "max"), (ushort)Number(row, "price", 0, 65535),
            Text(row, "itemTypeExpression"), Text(row, "useSpellExpression"), Text(row, "useSpell"), (byte)Number(row, "useSpellLevel", 1, 4), System.Array.AsReadOnly(effects));
    }
    private static SourceSpellDefinition Spell(JsonElement row, byte baseId, string code)
    {
        Object(row, "spell-definition", "id", "displayName", "entryExpression", "spell", "level", "mpCost", "animationExpression", "animationTokens", "propertiesExpression", "propertyTokens", "range", "radius", "power");
        var range = row.GetProperty("range"); Object(range, "spell.range", "min", "max");
        return new(B(row, "id"), baseId, code, Text(row, "displayName"), Text(row, "entryExpression"), (byte)Number(row, "level", 1, 4),
            B(row, "mpCost"), Text(row, "animationExpression"), Text(row, "propertiesExpression"), B(range, "min"), B(range, "max"),
            B(row, "radius"), (ushort)Number(row, "power", 0, 65535));
    }
    private static SourceEnemyDefinition Enemy(JsonElement row)
    {
        Object(row, "enemy", "id", "code", "displayName", "nameExpression", "nameEncodedLength", "nameSuffixBytes", "unknownByte", "spellPower", "level", "maxHp", "maxMp", "baseAttack", "baseDefense", "baseAgility", "baseMovement", "resistanceExpression", "resistanceTokens", "prowessExpression", "prowessTokens", "items", "spells", "initialStatusExpression", "movementType", "aiBitfieldExpression", "aiBitfieldTokens");
        var items = Array(row, "items").Select(item =>
        { Object(item, "enemy.item", "expression", "item", "equipped"); return new SourceEnemyItem(Text(item, "expression"), Text(item, "item"), Boolean(item, "equipped")); }).ToArray();
        var spells = Array(row, "spells").Select(spell =>
        { Object(spell, "enemy.spell", "expression", "spell", "level"); return new SourceEnemySpell(Text(spell, "expression"), Text(spell, "spell"), (byte)Number(spell, "level", 1, 4)); }).ToArray();
        Require(items.Length == 4 && spells.Length == 4, "source-slot-count", "enemy");
        var suffix = Array(row, "nameSuffixBytes").Select(value => value.GetByte()).ToArray();
        return new(B(row, "id"), Text(row, "code"), Text(row, "displayName"), Text(row, "nameExpression"), B(row, "nameEncodedLength"),
            System.Array.AsReadOnly(suffix), B(row, "unknownByte"), Text(row, "spellPower"), B(row, "level"), (ushort)Number(row, "maxHp", 1, 65535),
            B(row, "maxMp"), B(row, "baseAttack"), B(row, "baseDefense"), B(row, "baseAgility"), B(row, "baseMovement"),
            Text(row, "resistanceExpression"), Text(row, "prowessExpression"), System.Array.AsReadOnly(items), System.Array.AsReadOnly(spells),
            Text(row, "initialStatusExpression"), Text(row, "movementType"), Text(row, "aiBitfieldExpression"));
    }
    private static byte B(JsonElement row, string key) => (byte)Number(row, key, 0, 255);
    private static IReadOnlyList<string> Strings(JsonElement row, string key) => System.Array.AsReadOnly(Array(row, key).Select(value =>
    { Require(value.ValueKind == JsonValueKind.String, "string-required", key); return value.GetString()!; }).ToArray());
}
