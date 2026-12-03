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

public sealed class Battle39ContentTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE39_ROOT", Opening = "SF2_PRIVATE_BATTLE39_OPENING_INPUTS";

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
    public void ShrineRosterCarriesPlacedItemsAndBindsTheMap66Battlefield()
    {
        var session = Open().Session;
        var battle = session.Current.Battle;
        var definitions = session.Definition.PrivateDefinitions!;
        var source = definitions.Encounter;
        var init = battle.Definition.Initialization!;
        Assert.Equal(new EncounterIdentity(39, "TO_ANCIENT_SHRINE"), source.Battle);
        Assert.Equal(12, init.AllyFormation!.Count);
        Assert.Equal(source.Placements.Where(p => p.Kind == EncounterEntityKind.Ally)
            .Select(p => new MapPosition(p.Position.X, p.Position.Y)), init.AllyFormation);
        Assert.Equal(new MapPosition(8, 9), battle.GetActor(init.SourceCombatants[0]).Position);
        Assert.Empty(init.Regions);
        Assert.Equal(new MapPosition(8, 24), Assert.Single(init.AiPoints));

        var crop = battle.Definition.SourceMapRegion!;
        Assert.Equal((new MapId("map-66"), new MapPosition(17, 20), 23, 32),
            (crop.Map, crop.Origin, battle.Definition.Width, battle.Definition.Height));
        var field = Assert.IsType<BattlefieldPresentation>(session.Definition.Battlefield);
        Assert.Equal(crop.Map, field.Map.Map);
        Assert.NotEmpty(field.Map.ViewAreas);
        Assert.NotEmpty(field.Visuals.Maps[crop.Map].Blocks);
        Assert.True(field.Visuals.Maps[crop.Map].Atlas.Width > 0);
        var scenes = session.Definition.ScenesFor(battle.Definition)!;
        Assert.Equal("battle-39", scenes.Encounter);
        Assert.Equal(source.Terrain.Count, scenes.TerrainScenes!.Count);
        foreach (var (type, surface, index) in new[] {
            (0, TerrainSurface.Impassable, 4), (1, TerrainSurface.Open, 0), (2, TerrainSurface.Open, 0),
            (3, TerrainSurface.Brush, 1), (4, TerrainSurface.Deep, 2),
            (7, TerrainSurface.HighSky, 4), (8, TerrainSurface.Water, 6) })
        {
            int cell = source.Terrain.ToList().IndexOf((byte)type);
            Assert.Equal(surface, battle.Definition.Terrain[cell].Surface);
            var visual = scenes.TerrainScenes[cell];
            Assert.Equal(new BattleSceneTerrainVisual($"background{index}", $"ground{index}"), visual);
            Assert.True(scenes.Rasters.ContainsKey(visual.Background) && scenes.Rasters.ContainsKey(visual.Ground));
        }

        var species = new Dictionary<byte, (int Body, int Palette, int Walking, byte? Weapon)> {
            [33] = (19, 0, 97, null), [74] = (38, 1, 138, 95), [84] = (42, 2, 148, 95),
            [65] = (34, 2, 129, 52), [31] = (17, 0, 95, null), [51] = (30, 1, 115, null),
            [29] = (14, 1, 93, null), [30] = (16, 1, 94, 41),
        };
        byte[] kinds = [33, 74, 84, 65, 31, 51, 51, 29, 30, 65, 65, 30, 31, 51];
        byte[] orders = [64, 128, 128, 255, 255, 255, 255, 136, 0, 0, 255, 140, 255, 255];
        var rows = source.Placements.Where(p => p.Kind == EncounterEntityKind.Enemy).ToArray();
        Assert.Equal(kinds.Length, rows.Length);
        Assert.Equal(kinds.Length, scenes.Enemies.Count);
        BattleActorState Enemy(int slot) => battle.GetActor(init.SourceCombatants[slot]);
        for (int i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            var enemy = Enemy(128 + i);
            var binding = enemy.Deployment.Initialization!;
            Assert.Equal(kinds[i], enemy.Deployment.SourceEnemy);
            Assert.Equal(kinds[i], definitions.Enemies[row.IdentityExpression].Id);
            Assert.Equal("STARTING", row.Behavior.SpawnExpression);
            Assert.True(enemy.Initialized && enemy.Hp == enemy.MaxHp && enemy.Hp > 0);
            Assert.Equal(new MapPosition(row.Position.X, row.Position.Y), enemy.Position);
            Assert.Equal("source-orders", enemy.AiStrategy?.Value);
            Assert.Equal(orders[i], enemy.PrimaryOrder);
            Assert.Equal((byte)255, enemy.SecondaryOrder);
            Assert.Equal((15, 15), ((int)binding.PrimaryRegion, (int)binding.SecondaryRegion));
            var visual = scenes.Enemies[enemy.Actor];
            int walking = scenes.FieldDeath!.EnemySprites[enemy.Actor];
            Assert.Equal(species[kinds[i]], (visual.Sprite, visual.Palette, walking, BattleEquipment.EquippedWeaponItem(enemy)));
            Assert.NotEmpty(visual.Frames);
            Assert.All(visual.Frames, key => Assert.True(scenes.Rasters.ContainsKey(key)));
            Assert.NotEmpty(field.Visuals.Sprites[walking].Directions);
        }
        Assert.Equal(new ushort[] { 223, 25, 127, 127 }, Enemy(130).SourceLoadout!.Items);
        Assert.Equal(new ushort[] { 169, 18, 127, 127 }, Enemy(136).SourceLoadout!.Items);
        Assert.Equal((95, 0, 98), ((int)Enemy(130).Attack, (int)Enemy(130).Status, (int)Enemy(136).Attack));

        var hydra = Enemy(128);
        Assert.Equal(14, hydra.Deployment.Initialization!.AiCommandset);
        Assert.Equal((ushort)0x2020, hydra.Deployment.Initialization.EnemyBaseAiWord);
        Assert.Equal((ushort)0x2000, hydra.ActivationWord);
        Assert.Equal((50, false), ((int)hydra.Agility, hydra.ExtraRoundAction));
        Assert.Single(battle.TurnOrder, turn => turn.Actor == hydra.Actor);
        var prowess = hydra.Definition.Physical!.Critical;
        Assert.Same(PhysicalCriticalRule.Hydra, prowess);
        Assert.Equal((32, 2, 8, 8), ((int)prowess.ChanceDenominator, prowess.DamageBonusDenominator,
            (int)prowess.DoubleChanceDenominator, (int)prowess.CounterChanceDenominator));
    }

    [PrivateInputFact(Bundle, Opening)]
    public void HydraAttacksOnTheShrineApproachAndReturnsControl()
    {
        var started = Open();
        var session = started.Session;
        HiddenSpawnSessionTests.Settle(session, started.Result);
        var slots = session.Current.Battle.Definition.Initialization!.SourceCombatants;
        var bowie = slots[0];
        var hydra = slots[128];

        void Walk(ExplorationDirection direction, int steps)
        {
            for (int step = 0; step < steps; step++)
                FinishMovement(session, Accept(session, new Move(direction)));
        }

        Walk(ExplorationDirection.South, 6);
        HiddenSpawnSessionTests.Settle(session, Stay(session));
        Assert.Equal(new MapPosition(8, 15), session.Current.Battle.GetActor(bowie).Position);
        Walk(ExplorationDirection.East, 1);
        Walk(ExplorationDirection.South, 4);
        Walk(ExplorationDirection.West, 1);
        var events = HiddenSpawnSessionTests.Settle(session, Stay(session)).Observations.ToList();
        int message = events.FindIndex(e => e.Actor == hydra && e.Kind == "scene-step-completed" && e.Detail == "ActionMessage");
        int strike = events.FindIndex(e => e.Actor == hydra && e.Target == bowie && e.Kind == "physical-first");
        int damage = events.FindIndex(e => e.Actor == bowie && e.Kind == "hp" && e.Before == 121 && e.After == 106);
        int result = events.FindIndex(e => e.Actor == hydra && e.Kind == "scene-step-completed" && e.Detail == "ResultMessage");
        int end = events.FindIndex(e => e.Actor == hydra && e.Kind == "scene-ended");
        Assert.True(message >= 0 && message < strike && strike < damage && damage < result && result < end);
        Assert.Equal(new MapPosition(8, 19), session.Current.Battle.GetActor(bowie).Position);
        Assert.True(session.Current.Battle.GetActor(hydra).Hp > 0);
        Assert.Equal(bowie, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }
}
