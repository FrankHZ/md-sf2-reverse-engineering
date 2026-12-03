using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle38ContentTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE38_ROOT", Opening = "SF2_PRIVATE_BATTLE38_OPENING_INPUTS";

    private static PrivateBattleScenarioReader Reader38()
    {
        string FileIn(string path) => Path.Combine(PrivateInputFactAttribute.RequireInput(Bundle), path);
        string Shared(string name) => Path.Combine(PrivateInputFactAttribute.RequireInput(Opening), $"SF2_PRIVATE_{name}.json");
        return new(FileIn("encounter/placement.json"), FileIn("encounter/scene.json"), FileIn("encounter/terrain.bin"),
            Shared("STATIC_DATA"), Shared("ENEMY_DATA"), Shared("ENEMY_GOLD"), FileIn("start/controlled-start.json"),
            FileIn("scenes/battle-scenes.json"), FileIn("field/battlefield.json"));
    }

    private static SessionStarted Open()
    {
        var result = GameSession.Start(Reader38());
        Assert.True(result is SessionStarted, result.ToString());
        return Assert.IsType<SessionStarted>(result);
    }

    [PrivateInputFact(Bundle, Opening)]
    public void GeshpRosterBindsSourceOrdersEquipmentAndMap66Visuals()
    {
        var session = Open().Session;
        var battle = session.Current.Battle;
        var definitions = session.Definition.PrivateDefinitions!;
        var source = definitions.Encounter;
        var init = battle.Definition.Initialization!;
        Assert.Equal(new EncounterIdentity(38, "VERSUS_GESHP"), source.Battle);
        Assert.Equal(12, init.AllyFormation!.Count);
        Assert.Equal(source.Placements.Where(p => p.Kind == EncounterEntityKind.Ally)
            .Select(p => new MapPosition(p.Position.X, p.Position.Y)), init.AllyFormation);
        Assert.Equal(new MapPosition(13, 11), battle.GetActor(init.SourceCombatants[0]).Position);
        Assert.Equal(new MapPosition(7, 27), Assert.Single(init.AiPoints));
        Assert.Equal(3, init.Regions.Count);
        foreach (var region in init.Regions)
            Assert.Equal(source.Regions.Single(r => r.Id == region.Id).Vertices.Select(v => new MapPosition(v.X, v.Y)), region.Vertices);
        var crop = battle.Definition.SourceMapRegion!;
        Assert.Equal((new MapId("map-66"), new MapPosition(17, 0), 32, 32),
            (crop.Map, crop.Origin, battle.Definition.Width, battle.Definition.Height));
        var field = Assert.IsType<BattlefieldPresentation>(session.Definition.Battlefield);
        Assert.Equal(crop.Map, field.Map.Map);
        Assert.NotEmpty(field.Map.ViewAreas);
        Assert.NotEmpty(field.Visuals.Maps[crop.Map].Blocks);
        Assert.True(field.Visuals.Maps[crop.Map].Atlas.Width > 0);
        var scenes = session.Definition.ScenesFor(battle.Definition)!;
        Assert.Equal("battle-38", scenes.Encounter);
        Assert.Equal(source.Terrain.Count, scenes.TerrainScenes!.Count);
        Assert.Equal(TerrainSurface.Water, battle.Definition.Terrain[source.Terrain.ToList().IndexOf(8)].Surface);
        foreach (var (type, index) in new[] { (0, 4), (1, 0), (2, 0), (3, 1), (4, 2), (5, 3), (7, 4), (8, 6) })
        {
            int cell = Enumerable.Range(0, source.Terrain.Count).First(i => source.Terrain[i] == type);
            var visual = scenes.TerrainScenes[cell];
            Assert.Equal(new BattleSceneTerrainVisual($"background{index}", $"ground{index}"), visual);
            Assert.True(scenes.Rasters.ContainsKey(visual.Background) && scenes.Rasters.ContainsKey(visual.Ground));
        }

        var species = new Dictionary<byte, (int Body, int Palette, int Walking, byte? Weapon)> {
            [95] = (51, 0, 159, 90), [65] = (34, 2, 129, 52), [51] = (30, 1, 115, null), [31] = (17, 0, 95, null),
            [50] = (22, 3, 114, null), [74] = (38, 1, 138, 95), [84] = (42, 2, 148, 95),
            [29] = (14, 1, 93, null), [30] = (16, 1, 94, 41), [32] = (18, 0, 96, null),
        };
        var placements = source.Placements.Where(p => p.Kind == EncounterEntityKind.Enemy).ToArray();
        Assert.Equal(20, placements.Length);
        Assert.Equal(20, scenes.Enemies.Count);
        Assert.Equal(species.Keys.Order(), definitions.Enemies.Values.Select(enemy => enemy.Id).Order());
        byte[] primary = [64, 128, 128, 128, 133, 255, 133, 255, 255, 255, 255, 0, 0, 0, 0, 0, 0, 0, 0, 0];
        BattleActorState Enemy(int slot) => battle.GetActor(init.SourceCombatants[slot]);
        for (int i = 0; i < placements.Length; i++)
        {
            var row = placements[i];
            var actor = Enemy(128 + i);
            var orders = actor.Deployment.Initialization!;
            byte kind = definitions.Enemies[row.IdentityExpression].Id;
            Assert.Equal(kind, actor.Deployment.SourceEnemy);
            Assert.Equal("source-orders", actor.AiStrategy?.Value);
            Assert.Equal(new MapPosition(row.Position.X, row.Position.Y), actor.Deployment.Position);
            Assert.Equal(primary[i], orders.PrimaryOrder);
            Assert.Equal((byte)(i == 6 ? 128 : 255), orders.SecondaryOrder);
            Assert.Equal((byte)(i < 11 ? 15 : (i - 11) / 3), orders.PrimaryRegion);
            Assert.Equal((byte)15, orders.SecondaryRegion);
            if (i < 11)
            {
                Assert.Equal("STARTING", row.Behavior.SpawnExpression);
                Assert.True(actor.Initialized && actor.Hp > 0);
                Assert.Equal(actor.Deployment.Position, actor.Position);
            }
            else
            {
                Assert.Equal("HIDDEN", row.Behavior.SpawnExpression);
                Assert.Equal(32, kind);
                Assert.Equal((0, 0, 0x0200), ((int)actor.Hp, (int)actor.MaxHp, (int)actor.ActivationWord!.Value));
                Assert.False(actor.Initialized);
                Assert.Null(actor.Position);
            }
            var visual = scenes.Enemies[actor.Actor];
            int walking = scenes.FieldDeath!.EnemySprites[actor.Actor];
            Assert.Equal(species[kind], (visual.Sprite, visual.Palette, walking, BattleEquipment.EquippedWeaponItem(actor)));
            Assert.NotEmpty(visual.Frames);
            Assert.All(visual.Frames, key => Assert.True(scenes.Rasters.ContainsKey(key)));
            Assert.NotEmpty(field.Visuals.Sprites[walking].Directions);
        }
        Assert.Equal(new ushort[] { 223, 7, 127, 127 }, Enemy(134).SourceLoadout!.Items);
        var geshp = Enemy(128);
        Assert.Equal(191, definitions.Enemies["GESHP"].BaseAgility);
        Assert.Equal((63, true, 116), ((int)geshp.Agility, geshp.ExtraRoundAction, (int)geshp.Attack));
        Assert.Equal(2, battle.TurnOrder.Count(slot => slot.Actor == geshp.Actor));
        var prowess = geshp.Definition.Physical!.Critical;
        Assert.Same(PhysicalCriticalRule.Geshp, prowess);
        Assert.Equal((4, 4, 8, 8), ((int)prowess.ChanceDenominator, prowess.DamageBonusDenominator,
            (int)prowess.DoubleChanceDenominator, (int)prowess.CounterChanceDenominator));
        Assert.Equal(new byte[] { 204, 63, 63, 63 }, geshp.SourceLoadout!.Spells);
        var freeze = battle.Definition.AttackSpells[new("freeze", 4)];
        Assert.Equal((12, 50, 1, 3, 0, AttackSpellElement.Ice),
            ((int)freeze.MpCost, (int)freeze.Power, (int)freeze.MinimumRange, (int)freeze.MaximumRange, (int)freeze.Radius, freeze.Element));
    }

    [PrivateInputFact(Bundle, Opening)]
    public void BoundGeshpCastsFreezeFourAtRangeThreeInTheSpellYard()
    {
        // Five cells apart: the leader's two-cell point leash permits magic at range three.
        Assert.Equal(48, CastInYard(128, 7, 12, 0, 0, 0x12341234, new("freeze", 4), 98, 3));
    }

    [PrivateInputFact(Bundle, Opening)]
    public void SilencedWhiteDragonCastsSnowAtZeroMpAgainstNeutralAndIceResistantTargets()
    {
        int Hit(ushort resistance) => CastInYard(138, 4, 0, 0x300, resistance, 0x00021234, new("snow", 1), 55, 1);
        int neutral = Hit(0);
        int resistant = Hit(2 << (int)AttackSpellElement.Ice);
        Assert.Equal((21, 11), (neutral, resistant));
    }

    private static int CastInYard(int slot, int x, byte mp, ushort status, ushort resistance, uint seed,
        SpellRef spell, byte selector, int distance)
    {
        var privateBattle = Open().Session.Current.Battle.Definition;
        var source = privateBattle.Deployments.Single(d => d.ProcessingOrder == slot);
        var caster = source with { Position = new(x, 2) };
        var yard = Document("enemy-spells");
        yard["actors"]![0]!["maxHp"] = 200;
        yard["actors"]![0]!["resistance"] = resistance;
        yard["start"]!["actors"]![0]!["hp"] = 200;
        var read = Assert.IsType<ScenarioReadAccepted>(Reader(yard).Read());
        var court = Assert.Single(read.Definition.Encounters.Values);
        var scout = court.Deployments.Single(d => d.Faction == BattleFaction.Ally);
        var encounter = new BattleDefinition(court.Encounter, court.Map, court.Width, court.Height, court.Terrain,
            [scout, caster], [], court.Rewards, new([], BattleRegionProgram.None, aiPoints: [caster.Position],
                sourceCombatants: new Dictionary<int, ActorRef> { [0] = scout.Actor, [slot] = caster.Actor }, enemyCount: 1),
            attackSpells: privateBattle.AttackSpells.Values);
        var start = new BattleStartInput(court.Encounter,
            [read.Start.Actors.Single(a => a.Actor == scout.Actor),
             new(caster.Actor, caster.Definition.MaxHp, mp, 0, 0, 0, status, null,
                 ActivationWord: caster.Initialization!.EnemyBaseAiWord, Initialized: true)],
            seed, read.Start.ThinkingSeed, read.Start.Gold);
        var opened = GameSession.Start(new ScenarioDefinition("spell-yard", [encounter]), start);
        Assert.True(opened is SessionStarted, opened.ToString());
        var session = Assert.IsType<SessionStarted>(opened).Session;
        Assert.Equal(scout.Actor, session.Current.Selection!.Actor);
        var result = FinishMovement(session, Stay(session));
        var cast = Assert.IsType<BattleSceneState>(session.Current.BattleScene);
        Assert.Equal(caster.Actor, cast.Actor);
        Assert.Equal(spell, cast.AttackSpell?.Spell);
        Assert.Equal(scout.Actor, Assert.Single(cast.AttackTargets));
        Assert.Equal(selector, cast.AttackAnimationSelector);
        Assert.Equal(distance, Math.Abs(cast.Action.Destination.X - scout.Position.X) + Math.Abs(cast.Action.Destination.Y - scout.Position.Y));
        int hp = session.Current.Battle.GetActor(scout.Actor).Hp;
        Assert.Equal(mp, session.Current.Battle.GetActor(caster.Actor).Mp);
        foreach (var phase in new[] { BattleScenePhase.Initialize, BattleScenePhase.ActionMessage, BattleScenePhase.SpellCost,
            BattleScenePhase.ActionAnimation, BattleScenePhase.Reaction, BattleScenePhase.ResultMessage })
        {
            var scene = session.Current.BattleScene!;
            Assert.Equal(phase, scene.Phase);
            Assert.Equal(status, session.Current.Battle.GetActor(caster.Actor).Status);
            if (phase == BattleScenePhase.ResultMessage)
            {
                Assert.True(scene.Amount > 0);
                Assert.Equal(hp - scene.Amount, session.Current.Battle.GetActor(scout.Actor).Hp);
                Assert.Equal(0, session.Current.Battle.GetActor(caster.Actor).Mp);
            }
            result = Accept(session, AttackSpellSessionTests.Next(session.Current));
        }
        HiddenSpawnSessionTests.Settle(session, result);
        Assert.Equal(scout.Actor, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
        return cast.Amount;
    }

    [PrivateInputFact(Bundle, Opening)]
    public void SouthernApproachRevealsThreeRocksAndDeliversAnExplosion()
    {
        var started = Open();
        var session = started.Session;
        HiddenSpawnSessionTests.Settle(session, started.Result);
        var bowie = session.Current.Selection!.Actor;
        var slots = session.Current.Battle.Definition.Initialization!.SourceCombatants;
        for (int step = 0; step < 3; step++)
            FinishMovement(session, Accept(session, new Move(ExplorationDirection.South)));
        var appeared = HiddenSpawnSessionTests.Settle(session, Stay(session), stopAtAppearance: true);
        Assert.Equal(new[] { slots[139], slots[140], slots[141] }, session.Current.BattleRound!.Appearances);
        Assert.True(session.Current.Battle.Regions!.Flags[0]);
        Assert.False(session.Current.Battle.Regions.Flags[1]);
        Assert.Equal(new MapPosition(13, 14), session.Current.Battle.GetActor(bowie).Position);
        Assert.All(session.Current.BattleRound.Appearances, rock =>
        {
            var actor = session.Current.Battle.GetActor(rock);
            Assert.True(actor.Initialized);
            Assert.Equal(45, actor.Hp);
            Assert.Equal(actor.Deployment.Position, actor.Position);
        });
        var delivered = HiddenSpawnSessionTests.Settle(session, appeared);
        Assert.Equal(new[] { slots[139], slots[140], slots[141] },
            delivered.Observations.Where(e => e.Kind == "appearance-completed").Select(e => e.Actor!.Value));
        var settled = HiddenSpawnSessionTests.Settle(session, Stay(session));
        var rock = slots[139];
        var events = settled.Observations.ToList();
        Assert.Contains(appeared.Observations, e => e.Kind == "ai-command-move3" && e.Actor == slots[128]);
        int message = events.FindIndex(e => e.Kind == "burst-rock" && e.Actor == rock);
        int self = events.FindIndex(e => e.Kind == "hp" && e.Actor == rock && e.Before == 45 && e.After == 0);
        int damage = events.FindIndex(e => e.Kind == "hp" && e.Actor == bowie && e.Before == 143 && e.After == 128);
        int result = events.FindIndex(e => e.Kind == "scene-step-started" && e.Actor == rock && e.Detail == "ResultMessage");
        int ended = events.FindIndex(e => e.Kind == "scene-ended" && e.Actor == rock);
        Assert.True(message >= 0 && message < self && self < damage && damage < result && result < ended);
        Assert.Null(session.Current.Battle.GetActor(rock).Position);
        Assert.Equal(bowie, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }
}
