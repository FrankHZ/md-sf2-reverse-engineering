using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Domain.Gameplay.Sf2;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

public sealed class PrivateBattleScenarioReader(string placementPath, string scenePath, string terrainPath,
    string staticPath, string enemyPath, string goldPath, string controlledStartPath, string? battleSceneContentPath = null,
    string? battlefieldContentPath = null) : IScenarioSource
{
    private static readonly BattleRegionProgramRow[] OddEyeRegions =
        [new(0, 387, "rbcs-battle40-1"), new(1, 388, "rbcs-battle40-2")];

    public ScenarioReadResult Read() => Read([]);

    internal ScenarioReadResult Read(IReadOnlyList<byte> fieldItems)
    {
        try
        {
            foreach (string path in new[] { placementPath, scenePath, terrainPath, staticPath, enemyPath, goldPath, controlledStartPath })
                Require(!string.IsNullOrWhiteSpace(path) && Path.IsPathFullyQualified(path), "private-input-selection", "private-inputs");
            var result = new PrivateBattleEncounterReader(placementPath, scenePath, terrainPath).Read();
            if (result is BattleEncounterReadRejected failed)
                return new ScenarioReadRejected(new(SessionFailureKind.ContentError, "private-encounter", failed.Diagnostic.Field, failed.Diagnostic.Message));
            var encounter = ((BattleEncounterReadAccepted)result).Definition;
            var start = ControlledBattleStartReader.Read(controlledStartPath);
            var definitions = PrivateBattleDefinitionReader.Read(staticPath, enemyPath, goldPath, encounter, start, fieldItems: fieldItems);
            var accepted = Assemble(definitions, start);
            if (battleSceneContentPath is null)
            {
                Require(battlefieldContentPath is null, "battlefield-scenes-required", "battlefield");
                return accepted;
            }
            var scenes = BattleSceneContentReader.Read(battleSceneContentPath, definitions, start.Allies.Select(ally => ally.Id),
                PrivateBattleDefinitionReader.SceneMembers(staticPath));
            (BattlefieldPresentation Field, BattleStoryDefinition? Story)? mounted = battlefieldContentPath is null ? null : PrivateBattlefieldReader.Read(
                battlefieldContentPath, accepted.Definition.Encounters[scenes.Encounter], scenes);
            return accepted with
            {
                Definition = new(accepted.Definition.Package, accepted.Definition.Encounters.Values,
                    definitions, battleScenes: scenes, battleStory: mounted?.Story ?? accepted.Definition.BattleStory) { Battlefield = mounted?.Field },
            };
        }
        catch (AdmissionIssue issue) { return new ScenarioReadRejected(issue.Failure); }
        catch (PrivateBattleEncounterReader.EncounterReadException issue)
        { return new ScenarioReadRejected(new(SessionFailureKind.ContentError, "private-definition-input", issue.Diagnostic.Field, issue.Diagnostic.Message)); }
        catch (BattleRuleException issue)
        { return new ScenarioReadRejected(new(issue.Unsupported ? SessionFailureKind.UnsupportedCapability : SessionFailureKind.ContentError,
            issue.Code, issue.Field, issue.Code.Replace('-', ' '))); }
        catch (JsonException) { return Rejected("invalid-json", "controlled-start"); }
        catch (InvalidOperationException) { return Rejected("invalid-definition", "definitions"); }
        catch (KeyNotFoundException) { return Rejected("missing-definition-field", "definitions"); }
        catch (FormatException) { return Rejected("invalid-definition-field", "definitions"); }
    }

    internal static ScenarioReadAccepted Assemble(PrivateBattleDefinitions definitions, PrivateBattleStart start, bool campaign = false,
        bool bindRepeatEnemies = false)
    {
        var encounter = definitions.Encounter;
        Require(start.Battle == encounter.Battle.Id, "controlled-encounter", "start.battle");
        // The pinned table_BattleRegionCutscenes has entries only for To Moun and Odd Eye.
        Require(campaign || encounter.Battle.Id != 32, "region-program-table", "encounter.regionProgram", true);
        Require(encounter.AllyCount <= 30 && encounter.EnemyCount <= 32, "roster-capacity", "encounter.placements");
        var deployments = new List<BattleDeploymentDefinition>(); var actorInputs = new List<BattleActorStartInput>();
        var formation = encounter.Placements.Where(row => row.Kind == EncounterEntityKind.Ally)
            .Select(row => new MapPosition(row.Position.X, row.Position.Y)).ToArray();
        Require(formation.Length > 0 && (campaign || start.Allies.Count <= formation.Length), "ally-formation", "encounter.placements");
        int index = 0;
        foreach (var input in start.Allies.OrderBy(ally => ally.Id))
        {
            // Controlled starts use their supplied lineup. Campaign entry assigns the actual
            // active, surviving party to formation positions after the before-battle program.
            var ally = Ally(definitions, input, campaign ? formation[0] : formation[index++]);
            deployments.Add(ally.Deployment);
            actorInputs.Add(ally.Start);
        }
        int enemyOrder = 128;
        foreach (var row in encounter.Placements.Where(row => row.Kind == EncounterEntityKind.Enemy))
        {
            int order = enemyOrder++;
            var enemy = definitions.Enemies[row.IdentityExpression];
            var deployment = Enemy(definitions, row, order, enemy);
            // Keep the base-roster candidates for older packages without an explicit candidate list.
            if (campaign && (bindRepeatEnemies || encounter.Battle.Id == 19))
            {
                var replacements = definitions.Enemies.Values.Where(other => other.Id > enemy.Id &&
                    RepeatEnemySelection.Admits(deployment.Definition.Mover, other.Id)).ToDictionary(other => other.Id, other => Enemy(definitions, row, order, other));
                deployment = deployment with { Replacements = replacements.AsReadOnly() };
            }
            deployments.Add(deployment);
            actorInputs.Add(new(deployment.Actor, enemy.MaxHp, enemy.MaxMp, null, null, null, 0, null));
        }
        var terrain = encounter.Terrain.Select(value => value switch
        {
            8 => new BattleTerrain(TerrainSurface.Water, TerrainProtection.None),
            0 => new BattleTerrain(TerrainSurface.Impassable, TerrainProtection.None),
            1 => new(TerrainSurface.Open, TerrainProtection.Light), 2 => new(TerrainSurface.Open, TerrainProtection.None),
            3 => new(TerrainSurface.Brush, TerrainProtection.Heavy), 4 => new(TerrainSurface.Deep, TerrainProtection.Heavy),
            5 => new(TerrainSurface.Rough, TerrainProtection.Heavy), 6 => new(TerrainSurface.Desert, TerrainProtection.Heavy),
            7 => new(TerrainSurface.HighSky, TerrainProtection.None),
            255 => new(TerrainSurface.Barrier, TerrainProtection.None),
            _ => throw Unsupported("source-terrain", "terrain"),
        }).ToArray();
        var regions = encounter.Regions.Select(region => new BattleActivationRegion(region.Id,
            region.Vertices.Select(point => new MapPosition(point.X, point.Y))));
        // The source reader already selects ranks from current books, admitted growth and encounter resources.
        var healing = definitions.Spells.Values
            .Where(spell => spell.PropertiesExpression == "TYPE_HEAL|TARGET_TEAMMATES|AFFECTEDBYSILENCE" &&
                spell is { Code: "HEAL", Radius: 0 } or { Code: "AURA", Level: >= 1 and <= 4 })
            .Select(spell => new HealingSpellDefinition(spell.Spell, spell.MpCost, spell.Power, spell.MinimumRange,
                spell.MaximumRange, spell.Code != "AURA" ? HealingTargets.Single :
                    spell.Level == 4 ? HealingTargets.AuraAllAllies : HealingTargets.AuraRadius, spell.Radius))
            .Concat(PrivateBattleActionBindings.PoisonCure(definitions));
        string encounterId = "battle-" + encounter.Battle.Id.ToString(CultureInfo.InvariantCulture);
        EnemyDropRow[] drops = encounter.Battle.Id switch
        {
            10 => [new(10, 129, 19, 4)],
            18 => [new(18, 128, 110, 24)],
            19 => [new(19, 129, 16, 6)],
            21 => [new(21, 135, 62, 7), new(21, 129, 20, 8)],
            26 => [new(26, 130, 24, 10)],
            30 => [new(30, 143, 123, 27)],
            25 => [new(25, 133, 0, 22), new(25, 142, 0, 23)],
            24 => [new(24, 135, 17, 9), new(24, 133, 0, 20), new(24, 140, 0, 21)],
            // These campaign entries carry drop custody. Their standalone starts leave it unknown.
            35 when campaign => [new(35, 133, 40, 13)],
            36 when campaign => [new(36, 128, 66, 25)],
            38 when campaign => [new(38, 137, 52, 14)],
            39 when campaign => [new(39, 130, 25, 15), new(39, 136, 18, 16)],
            40 when campaign => [new(40, 142, 7, 17), new(40, 128, 68, 28)],
            41 when campaign => [new(41, 129, 97, 18)],
            43 when campaign => [new(43, 143, 8, 19)],
            _ => [],
        };
        (BattleRegionProgramRow[] regionPrograms, bool requiresConversionVisuals) = encounter.Battle.Id switch
        {
            32 => (PrivateBattle32Bindings.Regions, true),
            40 => (OddEyeRegions, false),
            _ => ([], false),
        };
        var battle = new BattleDefinition(encounterId, new("map" + encounter.Area.MapId.ToString(CultureInfo.InvariantCulture)),
            encounter.Area.Width, encounter.Area.Height, terrain, deployments, healing, new BattleRewardDefinition(encounter.Scene.HalfExperience),
            initialization: new(regions, regionPrograms.Length > 0 ? BattleRegionProgram.Authored : BattleRegionProgram.None,
                formation,
                encounter.AiPoints.Select(point => new MapPosition(point.X, point.Y)),
                deployments.ToDictionary(row => row.ProcessingOrder, row => row.Actor), encounter.EnemyCount,
                // GetMoveOrderPosition reads the first two bytes of spriteset19 after the empty point table.
                regionPrograms: regionPrograms,
                pointAfterTable: encounter.Battle.Id == 18 ? new(12, 15) : null),
            healingItems: PrivateBattleActionBindings.HealingItems(definitions),
            sourceMapRegion: new(new("map-" + encounter.Area.MapId.ToString(CultureInfo.InvariantCulture)),
                new(encounter.Area.X, encounter.Area.Y)),
            retreatSpells: encounter.Battle.Id == 2 ? PrivateBattleActionBindings.RetreatSpells(definitions) : [],
            retreatItems: encounter.Battle.Id == 2 ? PrivateBattleActionBindings.RetreatItems(definitions) : [],
            tarosEffectiveness: encounter.Battle.Id == 18 ? new(new("ally-0"),
                encounter.Placements.Where(row => row.Kind == EncounterEntityKind.Enemy)
                    .Select((row, index) => (Actor: new ActorRef("enemy-" + index.ToString(CultureInfo.InvariantCulture)), definitions.Enemies[row.IdentityExpression].Id))
                    .ToDictionary(pair => pair.Actor, pair => pair.Id),
                definitions.Items.Values.Where(item => item.ItemTypeExpression.Split('|').Contains("WEAPON")).Select(item => item.Id)) : null,
            leaderCleanup: encounter.Scene.EnemyLeaderPresent ? new(new("ally-0"),
                deployments.Where(d => d.Faction == BattleFaction.Enemy).ToDictionary(d => d.Actor, d => (byte)d.ProcessingOrder)) : null,
            itemDrops: drops.Length == 0 ? null : new(encounter.Battle.Id,
                deployments.Where(d => d.Faction == BattleFaction.Enemy).ToDictionary(d => d.Actor, d => (byte)d.ProcessingOrder),
                drops, drops.Select(drop => drop.ItemId).Distinct().Select(id => definitions.Items[id])
                    .Select(item => new EnemyDropItem(item.Id, item.DisplayName, item.ItemTypeExpression.Split('|').Contains("RARE")))),
            prismLaser: encounter.Battle.Id is 0 or 36 or 43 ? new(deployments.ToDictionary(d => d.Actor,
                d => new PrismCombatantBinding((byte)d.ProcessingOrder, LaserDirection(encounter.Battle.Id, d.ProcessingOrder)))) : null,
            poison: encounter.Battle.Id >= 9 || campaign && encounter.Battle.Id == 0, attackSpells: PrivateAttackSpellBindings.Spells(definitions), supportSpells: PrivateSupportSpellBindings.Spells(definitions),
            attackItems: PrivateBattleActionBindings.AttackItems(definitions),
            supportItems: PrivateBattleActionBindings.SupportItems(definitions))
        {
            RequiresConversionVisuals = requiresConversionVisuals,
            GrowthItems = PrivateBattleActionBindings.GrowthItems(definitions).ToDictionary(item => item.ItemId).AsReadOnly(),
        };
        var inputStart = new BattleStartInput(encounterId, actorInputs, start.MainSeed, start.ThinkingSeed, start.Gold, start.Policy,
            deathCredit: battle.Poison ? new BattleDeathCredit(null) : null);
        // Product content is assembled before its ordinary before-battle program has run.
        // The actual battle entry still validates the routed policy through BattleTurnFlow.
        if (!campaign) BattleTurnFlow.ValidateStart(battle, inputStart);
        // Earlier standalone bundles retain their frontier when no compiled story is mounted.
        var story = !campaign && encounter.Battle.Id == 40 ? new BattleStoryDefinition(OddEyeRegions.Select(row =>
        {
            string source = $"disasm/data/battles/entries/battle40/cs_regiontriggered_{row.Region + 1}.asm:rbcs_battle40_{row.Region + 1}";
            return new StoryProgram(row.Program, [new UnsupportedInstruction(row.Program, source)], source);
        }), new Dictionary<int, string>()) : null;
        return new(new("private-encounter", [battle], definitions, battleStory: story), inputStart);
    }


    // The battle's source slot determines the laser direction independently of display facing.
    private static byte? LaserDirection(int battle, int slot) => (battle, slot) switch
    {
        (0, 138) => 0, (0, 139) => 2,
        (36, 129) => 3, (36, 130 or 131) => 0, (36, 132 or 134 or 136) => 1,
        (36, 133 or 135) => 2, (43, 132) => 0, (43, 135) => 2, _ => null,
    };

    private static BattleDeploymentDefinition Enemy(PrivateBattleDefinitions definitions, EncounterPlacement row,
        int order, SourceEnemyDefinition enemy)
    {
        byte spawnMode = row.Behavior.SpawnExpression switch
        {
            "STARTING" => 0,
            "HIDDEN" => 2,
            "3" => 3,
            _ => throw Unsupported("spawn-expression", "placements.spawn"),
        };
        Require(row.ItemExpression is "NOTHING" or "MITHRIL|UNUSED_ITEM_DROP" or "MEDICAL_HERB|USABLE_BY_AI|UNUSED_ITEM_DROP" or "POWER_RING|EQUIPPED|UNUSED_ITEM_DROP" ||
            row.ItemExpression is ("MEDICAL_HERB|USABLE_BY_AI" or "FAIRY_TEAR|USABLE_BY_AI" or "FAIRY_TEAR|USABLE_BY_AI|UNUSED_ITEM_DROP" or "PROTECT_RING|EQUIPPED|UNUSED_ITEM_DROP" or "BLACK_RING|EQUIPPED|USABLE_BY_AI|UNUSED_ITEM_DROP" or "POWER_WATER" or "SHINING_BALL|USABLE_BY_AI|UNUSED_ITEM_DROP" or "BLIZZARD|USABLE_BY_AI|UNUSED_ITEM_DROP" or
                "HEALING_RAIN|USABLE_BY_AI|UNUSED_ITEM_DROP" or "EVIL_RING|EQUIPPED|USABLE_BY_AI|UNUSED_ITEM_DROP" or "HOLY_THUNDER|USABLE_BY_AI|UNUSED_ITEM_DROP"),
            "placement-item-refresh", "placements.item", true);
        byte commandset = row.AiCommandsetExpression switch
        {
            "HEALER1" => 0, "HEALER3" => 2, "HEALER4" => 3, "HEALER5" => 4, "ATTACKER1" => 6, "ATTACKER2" => 7,
            "SENTRY" => 8, "ATTACKER3" => 9, "LEADER" => 14, "SWARM" => 15,
            _ => throw Unsupported("source-commandset", "placements.aiCommandset"),
        };
        var actor = new ActorRef("enemy-" + (order - 128).ToString(CultureInfo.InvariantCulture));
        Require(enemy.InitialStatusExpression == "NONE" && enemy.SpellPower is "REGULAR" or "ENHANCED",
            "enemy-derived-state", "enemy.initialStatus/spellPower", true);
        var match = Regex.Match(enemy.AiBitfieldExpression, "^PRIORITYMOD_([0-9]+)(\\|BIT4)?(\\|BIT5)?$", RegexOptions.CultureInvariant);
        Require(match.Success && byte.TryParse(match.Groups[1].Value, out byte _) && int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) <= 15,
            "source-ai-word", "enemy.aiBitfield", true);
        ushort enemyAi = (ushort)((int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) << 12) |
            (match.Groups[2].Success ? 16 : 0) | (match.Groups[3].Success ? 32 : 0));
        var items = enemy.Items.Select(item => (ushort)(definitions.Items.Values.Single(value => value.Code == item.Item).Id | (item.Equipped ? 128 : 0))).ToArray();
        if (row.ItemExpression != "NOTHING")
        {
            // InitializeEnemyItems -> AddItem masks with $807F. Source $6000 stores0.
            int empty = System.Array.FindIndex(items, word => (word & 127) == 127);
            if (empty >= 0)
            {
                string code = row.ItemExpression.Split('|')[0];
                items[empty] = definitions.Items.Values.Single(value => value.Code == code).Id;
            }
        }
        var spells = enemy.Spells.Select(spell => spell.Spell == "NOTHING" ? (byte)63 :
            (byte)(definitions.Spells.Values.Single(value => value.Code == spell.Spell && value.Level == spell.Level).BaseId | ((spell.Level - 1) << 6))).ToArray();
        var definition = new BattleActorDefinition(actor, BattleClassRule.Ordinary, enemy.Level, enemy.MaxHp, enemy.MaxMp, enemy.BaseAttack,
            enemy.BaseDefense, (byte)(enemy.BaseAgility & 127), (enemy.BaseAgility & 128) != 0, enemy.BaseMovement,
            enemy.Spells.Where(spell => spell.Spell != "NOTHING").SelectMany(spell => Enumerable.Range(1, spell.Level)
                .Select(level => new SpellRef(spell.Spell.ToLowerInvariant(), (byte)level))),
            physical: PrivateBattleActionBindings.Physical(definitions, enemy.ProwessExpression, items,
                leader: false, gold: definitions.EnemyGold[enemy.Id].Gold,
                unarmedMaximum: enemy.Code switch { "KRAKEN_ARM" => 2, "KRAKEN_HEAD" => 3, _ => 1 },
                cannotCounter: enemy.Code == "KRAKEN_HEAD"),
            mover: Mover(enemy.MovementType), sourceLoadout: new(items, spells),
            equipment: PrivateBattleActionBindings.EnemyEquipment(definitions, enemy.BaseAttack, items),
            resistance: PrivateAttackSpellBindings.Resistance(enemy.ResistanceExpression), enhancedSpellPower: enemy.SpellPower == "ENHANCED");
        var initialization = new BattleDeploymentInitialization(enemyAi, spawnMode, row.Behavior.PrimaryRegion,
            row.Behavior.SecondaryRegion, row.Behavior.Filler, commandset,
            Order(row.Behavior.PrimaryOrderExpression), Order(row.Behavior.SecondaryOrderExpression),
            SwarmThreshold: commandset == 15 ? SwarmThreshold(definitions.Encounter.Battle.Id, order - 128) : null,
            KrakenPursuit: row.IdentityExpression is ("KRAKEN_HEAD" or "KRAKEN_ARM" or "KRAKEN_LEG"));
        string strategy = (definitions.Encounter.Battle.Id, enemy.Id) is (0 or 36, 93) or (43, 38) ? "prism-laser" : "source-orders";
        return new(definition, BattleFaction.Enemy, order, BattleControl.Automatic, new BattleStrategyRef(strategy),
            new(row.Position.X, row.Position.Y), initialization) { SourceEnemy = enemy.Id };
    }

    private static (BattleDeploymentDefinition Deployment, BattleActorStartInput Start) Ally(
        PrivateBattleDefinitions definitions, PrivateAllyStart input, MapPosition position)
    {
        byte id = input.Id;
        var actor = new ActorRef($"ally-{id}");
        var classDefinition = definitions.Classes[input.ClassId];
        var classRule = Sf2ClassRules.FromSource(classDefinition.Id)
            ?? throw Unsupported("source-class", "actors.class");
        Require(input.Hp <= input.MaxHp && input.Mp <= input.MaxMp, "numeric-range", "allies.resources");
        foreach (ushort word in input.Items)
        {
            var item = definitions.Items[(byte)(word & 127)];
            if ((word & 128) != 0) Require(item.EquipFlags.Contains(classDefinition.Code), "incompatible-equipment", "allies.items", true);
        }
        var spells = input.Spells.Where(value => (value & 63) != 63).SelectMany(packed =>
            definitions.Spells.Values.Where(spell => spell.BaseId == (packed & 63) && spell.Level <= (packed >> 6) + 1)
                .OrderBy(spell => spell.Level).Select(spell => spell.Spell)).ToArray();
        var definition = new BattleActorDefinition(actor, classRule, input.Level, input.MaxHp, input.MaxMp, input.Attack, input.Defense,
            (byte)(input.Agility & 127), (input.Agility & 128) != 0, input.Move, spells,
            physical: PrivateBattleActionBindings.Physical(definitions, classDefinition.ProwessExpression, input.Items,
                leader: id == 0, gold: 0) with { Promoted = classDefinition.Id > 11 },
            mover: Mover(classDefinition.MovementType), sourceLoadout: new(input.Items, input.Spells),
            resistance: PrivateAttackSpellBindings.Resistance(classDefinition.ResistanceExpression));
        var actorInput = new BattleActorStartInput(actor, input.Hp, input.Mp, input.Exp, input.Kills, input.Defeats, input.Status, null, ActivationWord: input.ActivationWord);
        var initialization = new BattleDeploymentInitialization(null, 0, 15, 15, 0, 0, 255, 255, AllyPartyMember: id);
        return (new(definition, BattleFaction.Ally, id, BattleControl.Player,
            id is 7 or 23 ? new BattleStrategyRef("source-ally-physical") : null, position, initialization,
            SourceAllyControl: id is 7 or 23), actorInput);
    }

    // Each pinned table_SwarmAiEnemyCounts row is indexed by source enemy slot.
    internal static byte SwarmThreshold(int battle, int row)
    {
        ReadOnlySpan<byte> thresholds = battle switch
        {
            16 => [5, 4, 2, 2, 3, 0, 0, 4, 1, 3, 0],
            20 => [3, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 1],
            22 => [0, 0, 0, 6, 1, 3, 0, 1, 3, 6, 6, 1, 0, 3, 3, 0],
            _ => [],
        };
        if ((uint)row >= thresholds.Length) throw Unsupported("source-swarm-table", "placements.ai");
        return thresholds[row];
    }

    // Preserve unresolved source expressions in PrivateDefinitions; null never means NONE.
    private static byte? Order(string expression)
    {
        if (expression == "NONE") return 255;
        if (byte.TryParse(expression, NumberStyles.None, CultureInfo.InvariantCulture, out byte value)) return value;
        var parts = expression.Split('|');
        if (parts.Length != 2 || !byte.TryParse(parts[1], out byte index)) return null;
        return parts[0] switch
        {
            "MOVE_TO" when index < 16 => (byte)(64 | index),
            "FOLLOW_ENEMY" when index < 32 => (byte)(128 | index),
            "FOLLOW_TARGET" when index < 30 => index,
            // spriteset36 uses a numeric combatant operand, 144|0 (slot 144).
            _ when byte.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out byte operand)
                => (byte)(operand | index),
            _ => null,
        };
    }

    internal static BattleMover Mover(string source) => source switch
    {
        "REGULAR" => BattleMover.Regular, "HEALER" => BattleMover.Healer,
        "CENTAUR" => BattleMover.Centaur, "HOVERING" => BattleMover.Hovering, "STEALTH" => BattleMover.Stealth,
        "CENTAUR_ARCHER" => BattleMover.CentaurArcher, "STEALTH_ARCHER" => BattleMover.StealthArcher,
        "FLYING" => BattleMover.Flying, "ARCHER" => BattleMover.Archer, "MAGE" => BattleMover.Mage, "AQUATIC" => BattleMover.Aquatic,
        "BRASS_GUNNER" => BattleMover.BrassGunner,
        _ => throw Unsupported("source-mover", "actor.movementType"),
    };
    private static AdmissionIssue Unsupported(string code, string field) =>
        new(new(SessionFailureKind.UnsupportedCapability, code, field, code.Replace('-', ' ')));
}
