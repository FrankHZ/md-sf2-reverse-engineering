using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle43ContentTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE43_ROOT";
    private const string Opening = "SF2_PRIVATE_BATTLE43_OPENING_INPUTS";

    private static SessionStarted Open()
    {
        string FileIn(string path) => Path.Combine(PrivateInputFactAttribute.RequireInput(Bundle), path);
        string Shared(string name) => Path.Combine(PrivateInputFactAttribute.RequireInput(Opening), $"SF2_PRIVATE_{name}.json");
        var reader = new PrivateBattleScenarioReader(FileIn("encounter/placement.json"), FileIn("encounter/scene.json"),
            FileIn("encounter/terrain.bin"), Shared("STATIC_DATA"), Shared("ENEMY_DATA"), Shared("ENEMY_GOLD"),
            FileIn("start/controlled-start.json"), FileIn("scenes/battle-scenes.json"), FileIn("field/battlefield.json"));
        var result = GameSession.Start(reader);
        Assert.True(result is SessionStarted, result.ToString());
        return Assert.IsType<SessionStarted>(result);
    }

    [PrivateInputFact(Bundle, Opening)]
    public void Map59LoadsTheFullZeonFormationAndItsSelectedVisuals()
    {
        var session = Open().Session;
        var battle = session.Current.Battle;
        var source = session.Definition.PrivateDefinitions!.Encounter;
        var init = battle.Definition.Initialization!;
        var field = Assert.IsType<BattlefieldPresentation>(session.Definition.Battlefield);
        var crop = battle.Definition.SourceMapRegion!;
        Assert.Equal(new EncounterIdentity(43, "VERSUS_ZEON"), source.Battle);
        Assert.Equal((new MapId("map-59"), new MapPosition(0, 0), 28, 38),
            (crop.Map, crop.Origin, battle.Definition.Width, battle.Definition.Height));
        Assert.Equal(crop.Map, field.Map.Map);
        Assert.Equal(new OriginalMapTraversalArea(0, 0, 26, 37), field.Map.Traversal.SelectActiveArea(crop.Origin)!.Area);
        Assert.Equal(field.Map.Layout[27, 37], battle.Layout![27, 37]);
        Assert.Equal(12, init.AllyFormation!.Count);
        Assert.Equal(source.Placements.Where(row => row.Kind == EncounterEntityKind.Ally)
            .Select(row => new MapPosition(row.Position.X, row.Position.Y)), init.AllyFormation);
        Assert.Equal(new MapPosition[] { new(16, 13), new(15, 8) }, init.AiPoints);
        Assert.Equal(new MapPosition[] { new(2, 4), new(10, 12), new(16, 12), new(19, 4) }, Assert.Single(init.Regions).Vertices);
        var bowie = battle.GetActor(init.SourceCombatants[0]);
        Assert.Equal(new MapPosition(13, 16), bowie.Position);
        var scenes = session.Definition.ScenesFor(battle.Definition)!;
        var elis = Assert.Single(scenes.FieldDeath!.Neutrals!);
        Assert.Equal(new NeutralBattleSprite(204, 11, 15, 3, 543, LyingLeft: true), elis);
        Assert.DoesNotContain(elis.CompletedFlag, session.Current.Story.Flags);
        Assert.NotEmpty(field.Visuals.Sprites[elis.Sprite].Directions);
        Assert.Equal(source.Terrain.Select(value => value switch {
            0 => new BattleTerrain(TerrainSurface.Impassable, TerrainProtection.None),
            1 => new(TerrainSurface.Open, TerrainProtection.Light), 4 => new(TerrainSurface.Deep, TerrainProtection.Heavy),
            6 => new(TerrainSurface.Desert, TerrainProtection.Heavy), 255 => new(TerrainSurface.Barrier, TerrainProtection.None),
            _ => throw new InvalidDataException("Unexpected Zeon terrain")
        }), battle.Definition.Terrain);

        var species = new Dictionary<byte, (int Body, int Palette, int Field, ushort FirstItem, byte Spell, byte Second)> {
            [98] = (53, 0, 251, 127, 83, 63), [75] = (39, 1, 139, 228, 204, 63),
            [37] = (19, 1, 101, 127, 145, 63), [66] = (35, 1, 130, 180, 63, 63),
            [38] = (49, 1, 102, 127, 19, 63), [55] = (29, 0, 119, 127, 141, 63),
            [54] = (28, 1, 118, 127, 145, 63), [102] = (43, 1, 149, 225, 129, 206),
        };
        var rows = source.Placements.Where(row => row.Kind == EncounterEntityKind.Enemy).ToArray();
        byte[] ids = [98, 75, 37, 66, 38, 75, 37, 38, 37, 55, 75, 37, 37, 55, 54, 102];
        byte[] commands = [14, 9, 9, 9, 14, 9, 9, 14, 9, 9, 14, 9, 6, 6, 6, 4];
        byte[] primary = [255, 128, 128, 132, 255, 132, 132, 255, 135, 135, 64, 138, 255, 255, 255, 65];
        Assert.Equal(16, rows.Length);
        Assert.Equal(16, battle.Actors.Count(a => !a.IsAlly));
        Assert.Equal(16, scenes.Enemies.Count);
        var bindings = battle.Definition.PrismLaser!.Combatants;
        Assert.Equal(new PrismCombatantBinding(0, null), bindings[bowie.Actor]);
        for (int i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            int slot = 128 + i;
            var enemy = battle.GetActor(init.SourceCombatants[slot]);
            var orders = enemy.Deployment.Initialization!;
            Assert.Equal("STARTING", row.Behavior.SpawnExpression);
            Assert.True(enemy.Initialized);
            Assert.Equal(new MapPosition(row.Position.X, row.Position.Y), enemy.Position);
            Assert.Equal(enemy.MaxHp, enemy.Hp);
            Assert.Equal((commands[i], primary[i], (byte)255), (orders.AiCommandset, orders.PrimaryOrder, orders.SecondaryOrder));
            Assert.Equal((row.Behavior.PrimaryRegion, row.Behavior.SecondaryRegion), (orders.PrimaryRegion, orders.SecondaryRegion));
            Assert.Equal(ids[i], enemy.Deployment.SourceEnemy);
            var expected = species[ids[i]];
            var visual = scenes.Enemies[enemy.Actor];
            int sprite = scenes.FieldDeath.EnemySprites[enemy.Actor];
            Assert.Equal((expected.Body, expected.Palette, expected.Field), (visual.Sprite, visual.Palette, sprite));
            Assert.NotEmpty(visual.Frames);
            if (ids[i] is 98 or 37 or 38 or 55)
                Assert.Equal(ids[i] switch { 98 => 3, 37 => 4, 38 => 2, _ => 5 }, visual.Frames.Count);
            Assert.All(visual.Frames, key => Assert.True(scenes.Rasters.ContainsKey(key)));
            Assert.NotEmpty(field.Visuals.Sprites[sprite].Directions);
            var loadout = enemy.Definition.SourceLoadout!;
            ushort rain = slot == 143 ? (ushort)8 : (ushort)127;
            Assert.Equal(new ushort[] { expected.FirstItem, rain, rain, 127 }, loadout.Items);
            Assert.Equal(new byte[] { expected.Spell, expected.Second, 63, 63 }, loadout.Spells);
            byte? direction = slot switch { 132 => 0, 135 => 2, _ => null };
            Assert.Equal(new PrismCombatantBinding((byte)slot, direction), bindings[enemy.Actor]);
            Assert.Equal(direction.HasValue ? "prism-laser" : "source-orders", enemy.Deployment.AiStrategy?.Value);
        }
        Assert.Null(battle.Definition.ItemDrops);
        var zeon = battle.GetActor(init.SourceCombatants[128]);
        Assert.Equal(203, session.Definition.PrivateDefinitions.Enemies["ZEON"].BaseAgility);
        Assert.Equal((500, 0, 200, 72, true), ((int)zeon.Hp, (int)zeon.Move, (int)zeon.PackedAgility, (int)zeon.Agility, zeon.ExtraRoundAction));
        Assert.Equal(2, battle.TurnOrder.Count(turn => turn.Actor == zeon.Actor));
        Assert.Same(PhysicalCriticalRule.Cameela, BattleEquipment.Physical(zeon)!.Critical);
        var pyro = BattleEquipment.Physical(battle.GetActor(init.SourceCombatants[130]))!.Critical;
        Assert.Equal((8, 2, 8, 8), ((int)pyro.ChanceDenominator, pyro.DamageBonusDenominator,
            (int)pyro.DoubleChanceDenominator, (int)pyro.CounterChanceDenominator));
        var pose = field.Visuals.Sprites[251];
        Assert.Equal((46, 117), (pose.Portrait, pose.Speech));
        Assert.True(field.Visuals.Portraits.ContainsKey(46));
        Assert.All(pose.Directions, raster => Assert.Equal((96, 48), (raster.Width, raster.Height)));
        Assert.Equal(new BattleSceneTerrainVisual("background27", "ground26"), scenes.SelectBackdrop(bowie, zeon));
        var ordinary = scenes.SelectBackdrop(bowie, battle.GetActor(init.SourceCombatants[131]));
        Assert.Equal(new BattleSceneTerrainVisual("background26", "ground26"), ordinary);
        Assert.All(new[] { "background27", ordinary.Background, ordinary.Ground }, key => Assert.True(scenes.Rasters.ContainsKey(key)));
    }

    [PrivateInputFact(Bundle, Opening)]
    public void BowieStepsNorthAndRegainsTheActionMenu()
    {
        var opened = Open();
        var session = opened.Session;
        HiddenSpawnSessionTests.Settle(session, opened.Result);
        var bowie = session.Current.Selection!.Actor;
        FinishMovement(session, Accept(session, new Move(ExplorationDirection.North)));
        HiddenSpawnSessionTests.Settle(session, Stay(session));
        FinishMovement(session, Accept(session, new Move(ExplorationDirection.North)));
        var events = HiddenSpawnSessionTests.Settle(session, Stay(session)).Observations;
        var slots = session.Current.Battle.Definition.Initialization!.SourceCombatants;
        Assert.Contains(events, e => e.Kind == "ai-spell-target" && e.Actor == slots[138] && e.Target == bowie);
        Assert.Contains(events, e => e.Kind == "mp" && e.Actor == slots[138] && (e.Before, e.After) == (68, 56));
        Assert.Contains(events, e => e.Kind == "physical-first" && e.Actor == slots[131] && e.Target == bowie);
        Assert.Equal(new long?[] { 159, 152 }, events.Where(e => e.Kind == "hp" && e.Actor == bowie).Select(e => e.After));
        Assert.Equal(new[] { (slots[138], "ActionMessage"), (slots[138], "ResultMessage"),
                (slots[131], "ActionMessage"), (slots[131], "ResultMessage") },
            events.Where(e => e.Kind == "scene-step-completed" && e.Detail is "ActionMessage" or "ResultMessage")
                .Select(e => (e.Actor!.Value, e.Detail!)));
        Assert.Equal(new MapPosition(13, 14), session.Current.Battle.GetActor(bowie).Position);
        Assert.Equal(bowie, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle, Opening)]
    public void WesternGuardStrikesBothSidesAndReturnsInput()
    {
        var original = Open().Session;
        var live = original.Current.Battle;
        var actors = live.Actors.Select(a => new BattleActorStartInput(a.Actor, a.Hp, a.Mp, a.Exp ?? 0,
            a.Kills ?? 0, a.Defeats ?? 0, a.Status, a.IsAlly ? new(12, 10) : a.Position,
            a.Progress, a.SourceLoadout, a.ActivationWord ?? 0, a.Initialized));
        var start = new BattleStartInput(live.Definition.Encounter, actors, live.MainSeed, live.ThinkingSeed,
            live.Gold ?? 0, deathCredit: live.DeathCredit);
        var opened = Assert.IsType<SessionStarted>(GameSession.Start(original.Definition, start));
        var session = opened.Session;
        HiddenSpawnSessionTests.Settle(session, opened.Result);
        var bowie = session.Current.Selection!.Actor;
        FinishMovement(session, Accept(session, new Move(ExplorationDirection.North)));
        var events = HiddenSpawnSessionTests.Settle(session, Stay(session)).Observations;
        var slots = live.Definition.Initialization!.SourceCombatants;
        var guard = slots[132];
        var targets = new[] { bowie, slots[131], slots[133], slots[137] };
        Assert.Equal(targets, events.Where(e => e.Kind == "rng-prism-damage" && e.Actor == guard)
            .Select(e => e.Target!.Value).Distinct());
        var laser = events.SkipWhile(e => e.Kind != "scene-step-completed" || e.Actor != guard)
            .TakeWhile(e => e.Kind != "scene-ended").ToList();
        Assert.Equal(new[] { (bowie, 78L, 64L), (slots[131], 67L, 51L), (slots[133], 73L, 57L),
                (slots[137], 99L, 87L) }, laser.Where(e => e.Kind == "hp")
                .Select(e => (e.Actor!.Value, e.Before!.Value, e.After!.Value)));
        Assert.Equal(new[] { "ActionMessage", "hp", "ResultMessage", "hp", "ResultMessage", "hp", "ResultMessage", "hp", "ResultMessage" },
            laser.Where(e => e.Kind == "hp" || e.Kind == "scene-step-completed" && e.Detail is "ActionMessage" or "ResultMessage")
                .Select(e => e.Detail ?? e.Kind));
        Assert.Equal(new MapPosition(12, 9), session.Current.Battle.GetActor(bowie).Position);
        Assert.Equal(bowie, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle, Opening)]
    public void SourceArchDemonCastsBoltThreeAcrossTwoTiles()
    {
        var original = Open().Session.Current.Battle.Definition;
        const int slot = 141;
        var caster = original.Deployments.Single(d => d.ProcessingOrder == slot) with { Position = new(7, 2) };
        var bolt = original.AttackSpells[new("bolt", 3)];
        Assert.Equal((20, 25, 1, 3, 2), ((int)bolt.MpCost, (int)bolt.Power, (int)bolt.MinimumRange, (int)bolt.MaximumRange, (int)bolt.Radius));
        Assert.Throws<BattleRuleException>(() => (bolt with { Spell = new("bolt", 4), Power = 60, Radius = 0 }).RequireSupported(enemy: true));
        Assert.Throws<BattleRuleException>(() => (bolt with { Radius = 3 }).RequireSupported(enemy: true));

        var yard = Assert.IsType<ScenarioReadAccepted>(Reader(Document("enemy-spells")).Read());
        var court = Assert.Single(yard.Definition.Encounters.Values);
        var scout = court.Deployments.Single(d => d.Faction == BattleFaction.Ally);
        var wing = scout with { Definition = new(new("wing"), scout.Definition.ClassRule, 5, 60, 0, 10, 5, 20, false,
            2, [], scout.Definition.Physical), ProcessingOrder = 1, Position = new(2, 4) };
        var slots = new Dictionary<int, ActorRef> { [0] = scout.Actor, [1] = wing.Actor, [slot] = caster.Actor };
        var encounter = new BattleDefinition(court.Encounter, court.Map, court.Width, court.Height, court.Terrain,
            [scout, wing, caster], [], court.Rewards, new([], BattleRegionProgram.None, sourceCombatants: slots, enemyCount: 1),
            attackSpells: original.AttackSpells.Values);
        var ally = yard.Start.Actors.Single(a => a.Actor == scout.Actor);
        var start = new BattleStartInput(court.Encounter, [ally, ally with { Actor = wing.Actor },
            new(caster.Actor, caster.Definition.MaxHp, 20, 0, 0, 0, 0, null,
                ActivationWord: caster.Initialization!.EnemyBaseAiWord, Initialized: true)],
            yard.Start.MainSeed, yard.Start.ThinkingSeed, yard.Start.Gold);
        var opened = GameSession.Start(new ScenarioDefinition("arch-demon-yard", [encounter]), start);
        Assert.True(opened is SessionStarted, opened.ToString());
        var session = Assert.IsType<SessionStarted>(opened).Session;
        var result = FinishMovement(session, Stay(session));
        var cast = Assert.IsType<BattleSceneState>(session.Current.BattleScene);
        Assert.Equal(caster.Actor, cast.Actor);
        Assert.Equal(bolt, cast.AttackSpell);
        Assert.Equal(new[] { scout.Actor, wing.Actor }, cast.AttackTargets);
        var events = HiddenSpawnSessionTests.Settle(session, result).Observations;
        Assert.Contains(events, e => e.Kind == "mp" && e.Actor == caster.Actor && (e.Before, e.After) == (20, 0));
        Assert.Equal(0, session.Current.Battle.GetActor(caster.Actor).Mp);
        Assert.All(cast.AttackTargets, target => Assert.Contains(events, e => e.Kind == "hp" && e.Actor == target && e.After < e.Before));
        Assert.Equal(2, events.Count(e => e.Kind == "scene-step-completed" && e.Detail == "ResultMessage" && e.Actor == caster.Actor));
        Assert.Equal(wing.Actor, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }
}
