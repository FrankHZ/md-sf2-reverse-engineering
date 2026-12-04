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

public sealed class Battle41ContentTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE41_ROOT";
    private const string Opening = "SF2_PRIVATE_BATTLE41_OPENING_INPUTS";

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
    public void TowerExteriorLoadsItsBoardRosterOrdersAndEquipment()
    {
        var session = Open().Session;
        var battle = session.Current.Battle;
        var definitions = session.Definition.PrivateDefinitions!;
        var source = definitions.Encounter;
        var init = battle.Definition.Initialization!;
        Assert.Equal(new EncounterIdentity(41, "OUTSIDE_ANCIENT_TOWER"), source.Battle);
        Assert.Equal(12, init.AllyFormation!.Count);
        Assert.Equal(source.Placements.Where(p => p.Kind == EncounterEntityKind.Ally)
            .Select(p => new MapPosition(p.Position.X, p.Position.Y)), init.AllyFormation);
        Assert.Equal(new MapPosition(16, 26), battle.GetActor(init.SourceCombatants[0]).Position);
        Assert.Equal(new MapPosition(17, 7), Assert.Single(init.AiPoints));
        Assert.Equal(5, init.Regions.Count);
        foreach (var region in init.Regions)
        {
            Assert.Equal(4, region.Vertices.Count);
            Assert.Equal(source.Regions.Single(r => r.Id == region.Id).Vertices.Select(p => new MapPosition(p.X, p.Y)), region.Vertices);
        }
        Assert.DoesNotContain(true, battle.Regions!.Flags);
        var crop = battle.Definition.SourceMapRegion!;
        Assert.Equal((new MapId("map-56"), new MapPosition(0, 0), 32, 36),
            (crop.Map, crop.Origin, battle.Definition.Width, battle.Definition.Height));
        Assert.Equal(source.Terrain.Select(value => value switch {
            0 => new BattleTerrain(TerrainSurface.Impassable, TerrainProtection.None),
            1 => new(TerrainSurface.Open, TerrainProtection.Light), 2 => new(TerrainSurface.Open, TerrainProtection.None),
            3 => new(TerrainSurface.Brush, TerrainProtection.Heavy), 6 => new(TerrainSurface.Desert, TerrainProtection.Heavy),
            255 => new(TerrainSurface.Barrier, TerrainProtection.None),
            _ => throw new InvalidDataException("Unexpected tower terrain")
        }), battle.Definition.Terrain);
        var field = Assert.IsType<BattlefieldPresentation>(session.Definition.Battlefield);
        Assert.Equal(crop.Map, field.Map.Map);
        Assert.NotEmpty(field.Visuals.Maps[crop.Map].Blocks);
        Assert.True(field.Visuals.Maps[crop.Map].Atlas.Width > 0);
        var scenes = session.Definition.ScenesFor(battle.Definition)!;
        Assert.Equal(("battle-41", "background7", "ground7"), (scenes.Encounter, scenes.Background, scenes.Ground));
        Assert.True(scenes.Rasters.ContainsKey(scenes.Background) && scenes.Rasters.ContainsKey(scenes.Ground));

        var species = new Dictionary<byte, (int Body, int Palette, int Walking, byte? Weapon)> {
            [35] = (15, 0, 99, 66), [85] = (43, 1, 149, 97), [75] = (39, 1, 139, 100),
            [33] = (19, 0, 97, null), [34] = (20, 0, 98, null), [52] = (29, 1, 116, null),
            [53] = (30, 0, 117, null)
        };
        var enemies = source.Placements.Where(p => p.Kind == EncounterEntityKind.Enemy).ToArray();
        Assert.Equal(20, enemies.Length);
        Assert.Equal(20, scenes.Enemies.Count);
        Assert.Equal(species.Keys.Order(), definitions.Enemies.Values.Select(e => e.Id).Order());
        byte[] primary = [64, 128, 128, 132, 255, 255, 255, 133, 255, 255, 139, 255, 141, 255, 255, 144, 255, 255, 255, 255];
        byte[] commands = [14, 4, 9, 9, 8, 8, 8, 9, 8, 8, 9, 8, 9, 8, 8, 9, 8, 6, 6, 6];
        for (int i = 0; i < enemies.Length; i++)
        {
            var row = enemies[i];
            var enemy = battle.GetActor(init.SourceCombatants[128 + i]);
            var orders = enemy.Deployment.Initialization!;
            Assert.Equal("STARTING", row.Behavior.SpawnExpression);
            Assert.Equal("NOTHING", row.ItemExpression);
            Assert.True(enemy.Initialized && enemy.Hp == enemy.MaxHp && enemy.Hp > 0);
            Assert.Equal(new MapPosition(row.Position.X, row.Position.Y), enemy.Position);
            Assert.Equal("source-orders", enemy.AiStrategy?.Value);
            Assert.Equal((commands[i], primary[i], (byte)255), (orders.AiCommandset, enemy.PrimaryOrder, enemy.SecondaryOrder));
            Assert.Equal((row.Behavior.PrimaryRegion, row.Behavior.SecondaryRegion), (orders.PrimaryRegion, orders.SecondaryRegion));
            Assert.Equal((ushort)(orders.EnemyBaseAiWord!.Value & 0xf000), enemy.ActivationWord);
            byte kind = definitions.Enemies[row.IdentityExpression].Id;
            Assert.Equal(kind, enemy.Deployment.SourceEnemy);
            var visual = scenes.Enemies[enemy.Actor];
            int walking = scenes.FieldDeath!.EnemySprites[enemy.Actor];
            Assert.Equal(species[kind], (visual.Sprite, visual.Palette, walking, BattleEquipment.EquippedWeaponItem(enemy)));
            Assert.NotEmpty(visual.Frames);
            Assert.All(visual.Frames, key => Assert.True(scenes.Rasters.ContainsKey(key)));
            Assert.NotEmpty(field.Visuals.Sprites[walking].Directions);
        }
        var leader = battle.GetActor(init.SourceCombatants[128]);
        Assert.Equal(57, leader.Agility);
        Assert.Single(battle.TurnOrder, turn => turn.Actor == leader.Actor);
        Assert.True(BattleEquipment.Physical(leader)!.Critical.InflictsMuddle);
    }

    [PrivateInputFact(Bundle, Opening)]
    public void BowieApproachesFromTheSouthAndRegainsHisMenuAfterAnEnemyStrike()
    {
        var opened = Open();
        var session = opened.Session;
        HiddenSpawnSessionTests.Settle(session, opened.Result);
        var bowie = session.Current.Selection!.Actor;
        void Walk(ExplorationDirection direction, int steps)
        {
            for (int i = 0; i < steps; i++) FinishMovement(session, Accept(session, new Move(direction)));
        }
        Walk(ExplorationDirection.North, 2);
        Walk(ExplorationDirection.East, 3);
        HiddenSpawnSessionTests.Settle(session, Stay(session));
        Walk(ExplorationDirection.East, 3);
        Walk(ExplorationDirection.North, 2);
        var events = HiddenSpawnSessionTests.Settle(session, Stay(session)).Observations.ToList();
        var demon = session.Current.Battle.Definition.Initialization!.SourceCombatants[144];
        int action = events.FindIndex(e => e.Actor == demon && e.Kind == "scene-step-completed" && e.Detail == "ActionMessage");
        int hit = events.FindIndex(e => e.Actor == demon && e.Target == bowie && e.Kind == "physical-first");
        int hp = events.FindIndex(e => e.Actor == bowie && e.Kind == "hp" && e.Before == 220 && e.After == 211);
        int result = events.FindIndex(e => e.Actor == demon && e.Kind == "scene-step-completed" && e.Detail == "ResultMessage");
        int end = events.FindIndex(e => e.Actor == demon && e.Kind == "scene-ended");
        Assert.True(action >= 0 && action < hit && hit < hp && hp < result && result < end);
        Assert.Equal(new MapPosition(22, 22), session.Current.Battle.GetActor(bowie).Position);
        Assert.Equal(bowie, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle, Opening)]
    public void SourceDragonCastsSnowTwoWhileSilencedAtZeroMpAndIceResistanceReducesTheHit()
    {
        var original = Open().Session.Current.Battle.Definition;
        var caster = original.Deployments.Single(d => d.ProcessingOrder == 147) with { Position = new(4, 2) };
        Assert.Equal(new byte[] { 82, 63, 63, 63 }, caster.Definition.SourceLoadout!.Spells);
        var spell = original.AttackSpells[new("snow", 2)];
        Assert.Equal((0, 28, 1, 1, 0, AttackSpellElement.Ice, (byte?)87), ((int)spell.MpCost, (int)spell.Power,
            (int)spell.MinimumRange, (int)spell.MaximumRange, (int)spell.Radius, spell.Element, spell.SourceAnimationSelector));
        var first = original.AttackSpells[new("snow", 1)];
        Assert.Equal((20, (byte?)55), ((int)first.Power, first.SourceAnimationSelector));
        foreach (var invalid in new[] { spell with { Spell = new("snow", 3) }, spell with { MaximumRange = 2 },
            spell with { Radius = 1 }, spell with { Power = first.Power } })
            Assert.Throws<BattleRuleException>(() => invalid.RequireSupported(enemy: true));

        int Hit(ushort resistance)
        {
            var yard = Document("enemy-spells");
            yard["actors"]![0]!["resistance"] = resistance;
            var read = Assert.IsType<ScenarioReadAccepted>(Reader(yard).Read());
            var court = Assert.Single(read.Definition.Encounters.Values);
            var scout = court.Deployments.Single(d => d.Faction == BattleFaction.Ally);
            var region = original.Initialization!.Regions.Single(r => r.Id == caster.Initialization!.PrimaryRegion);
            var init = new BattleInitializationDefinition([region], BattleRegionProgram.None,
                sourceCombatants: new Dictionary<int, ActorRef> { [0] = scout.Actor, [147] = caster.Actor }, enemyCount: 1);
            var encounter = new BattleDefinition(court.Encounter, court.Map, court.Width, court.Height, court.Terrain,
                [scout, caster], [], court.Rewards, init, attackSpells: original.AttackSpells.Values);
            var ally = read.Start.Actors.Single(a => a.Actor == scout.Actor);
            var start = new BattleStartInput(court.Encounter, [ally, new(caster.Actor, caster.Definition.MaxHp,
                0, 0, 0, 0, 0x300, null, ActivationWord: caster.Initialization!.EnemyBaseAiWord, Initialized: true)],
                0x00021234, read.Start.ThinkingSeed, read.Start.Gold);
            var opened = GameSession.Start(new ScenarioDefinition("snow-yard", [encounter]), start);
            Assert.True(opened is SessionStarted, opened.ToString());
            var session = Assert.IsType<SessionStarted>(opened).Session;
            var result = FinishMovement(session, Stay(session));
            var cast = Assert.IsType<BattleSceneState>(session.Current.BattleScene);
            Assert.Equal(spell, cast.AttackSpell);
            Assert.Equal((byte?)87, cast.AttackAnimationSelector);
            Assert.Equal(caster.Actor, cast.Actor);
            Assert.Equal(scout.Actor, Assert.Single(cast.AttackTargets));
            Assert.Contains(result.Observations, e => e.Kind == "ai-spell-target" && e.Target == scout.Actor);
            Assert.Equal(1, Math.Abs(cast.Action.Destination.X - scout.Position.X) + Math.Abs(cast.Action.Destination.Y - scout.Position.Y));
            foreach (var phase in new[] { BattleScenePhase.Initialize, BattleScenePhase.ActionMessage, BattleScenePhase.SpellCost,
                BattleScenePhase.ActionAnimation, BattleScenePhase.Reaction, BattleScenePhase.ResultMessage })
            {
                var scene = session.Current.BattleScene!;
                Assert.Equal(phase, scene.Phase);
                Assert.Equal(0x300, session.Current.Battle.GetActor(caster.Actor).Status);
                Assert.Equal(0, session.Current.Battle.GetActor(caster.Actor).Mp);
                if (phase == BattleScenePhase.ResultMessage)
                {
                    Assert.True(scene.RequiresAcknowledgement && scene.Amount > 0);
                    Assert.Equal(ally.Hp - scene.Amount, session.Current.Battle.GetActor(scout.Actor).Hp);
                }
                result = Accept(session, AttackSpellSessionTests.Next(session.Current));
            }
            HiddenSpawnSessionTests.Settle(session, result);
            Assert.Equal(scout.Actor, session.Current.Selection!.Actor);
            Accept(session, new Confirm());
            Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
            return cast.Amount;
        }
        int neutral = Hit(0), resistant = Hit(2 << (int)AttackSpellElement.Ice);
        Assert.Equal((30, 15), (neutral, resistant));
    }
}
