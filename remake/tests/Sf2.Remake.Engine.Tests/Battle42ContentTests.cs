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

public sealed class Battle42ContentTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE42_ROOT";
    private const string Opening = "SF2_PRIVATE_BATTLE42_OPENING_INPUTS";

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
    public void GalamFieldKeepsItsFullCropAndSourceRoster()
    {
        var session = Open().Session;
        var battle = session.Current.Battle;
        var definitions = session.Definition.PrivateDefinitions!;
        var source = definitions.Encounter;
        var init = battle.Definition.Initialization!;
        var field = Assert.IsType<BattlefieldPresentation>(session.Definition.Battlefield);
        var crop = battle.Definition.SourceMapRegion!;
        Assert.Equal(new EncounterIdentity(42, "VERSUS_GALAM"), source.Battle);
        Assert.Equal((new MapId("map-59"), new MapPosition(0, 0), 28, 38),
            (crop.Map, crop.Origin, battle.Definition.Width, battle.Definition.Height));
        Assert.Equal(crop.Map, field.Map.Map);
        Assert.Equal(new OriginalMapTraversalArea(0, 0, 26, 37),
            field.Map.Traversal.SelectActiveArea(crop.Origin)!.Area);
        Assert.True(battle.Definition.Contains(new(27, 37)));
        Assert.Equal(field.Map.Layout[27, 37], battle.Layout![27, 37]);
        Assert.NotEmpty(field.Visuals.Maps[crop.Map].Blocks);
        Assert.Equal(12, init.AllyFormation!.Count);
        Assert.Equal(source.Placements.Where(row => row.Kind == EncounterEntityKind.Ally)
            .Select(row => new MapPosition(row.Position.X, row.Position.Y)), init.AllyFormation);
        Assert.Equal(new MapPosition(13, 32), battle.GetActor(init.SourceCombatants[0]).Position);
        Assert.Equal(new MapPosition(13, 18), Assert.Single(init.AiPoints));
        Assert.Equal(4, init.Regions.Count);
        foreach (var region in init.Regions)
            Assert.Equal(source.Regions.Single(r => r.Id == region.Id).Vertices.Select(p => new MapPosition(p.X, p.Y)), region.Vertices);
        Assert.DoesNotContain(true, battle.Regions!.Flags);
        Assert.Equal(source.Terrain.Select(value => value switch {
            0 => new BattleTerrain(TerrainSurface.Impassable, TerrainProtection.None),
            1 => new(TerrainSurface.Open, TerrainProtection.Light), 4 => new(TerrainSurface.Deep, TerrainProtection.Heavy),
            6 => new(TerrainSurface.Desert, TerrainProtection.Heavy), 255 => new(TerrainSurface.Barrier, TerrainProtection.None),
            _ => throw new InvalidDataException("Unexpected Galam terrain")
        }), battle.Definition.Terrain);

        var scenes = session.Definition.ScenesFor(battle.Definition)!;
        Assert.Equal(("background26", "ground26"), (scenes.Background, scenes.Ground));
        Assert.True(scenes.Rasters.ContainsKey(scenes.Background) && scenes.Rasters.ContainsKey(scenes.Ground));
        var elis = Assert.Single(scenes.FieldDeath!.Neutrals!);
        Assert.Equal(new NeutralBattleSprite(204, 13, 15, 3, 542, LyingLeft: true), elis);
        Assert.DoesNotContain(elis.CompletedFlag, session.Current.Story.Flags);
        Assert.NotEmpty(field.Visuals.Sprites[elis.Sprite].Directions);

        var species = new Dictionary<byte, (int Body, int Palette, int Walk, byte? Weapon, byte Spell1, byte Spell2)> {
            [97] = (46, 0, 164, 101, 19, 63), [85] = (43, 1, 149, 97, 129, 206),
            [75] = (39, 1, 139, 100, 204, 63), [54] = (28, 1, 118, null, 145, 63),
            [35] = (15, 0, 99, 66, 71, 63), [36] = (21, 0, 100, null, 63, 63),
            [66] = (35, 1, 130, 52, 63, 63), [34] = (20, 0, 98, null, 5, 63),
            [53] = (30, 0, 117, null, 82, 63)
        };
        var rows = source.Placements.Where(row => row.Kind == EncounterEntityKind.Enemy).ToArray();
        Assert.Equal(19, rows.Length);
        Assert.Equal(19, battle.Actors.Count(a => !a.IsAlly));
        Assert.Equal(19, scenes.Enemies.Count);
        byte[] commands = [14, 4, 9, 6, 8, 0, 8, 8, 8, 8, 9, 9, 6, 9, 9, 6, 6, 6, 6];
        byte[] primary = [64, 128, 128, 255, 255, 255, 255, 255, 255, 255, 140, 140, 255, 143, 143, 255, 255, 255, 255];
        for (int i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            var enemy = battle.GetActor(init.SourceCombatants[128 + i]);
            var orders = enemy.Deployment.Initialization!;
            Assert.Equal(new MapPosition(row.Position.X, row.Position.Y), enemy.Deployment.Position);
            Assert.Equal((commands[i], primary[i], (byte)255), (orders.AiCommandset, orders.PrimaryOrder, orders.SecondaryOrder));
            Assert.Equal((row.Behavior.PrimaryRegion, row.Behavior.SecondaryRegion), (orders.PrimaryRegion, orders.SecondaryRegion));
            bool hidden = i is >= 4 and <= 7;
            Assert.Equal(hidden ? "HIDDEN" : "STARTING", row.Behavior.SpawnExpression);
            Assert.Equal(!hidden, enemy.Initialized);
            Assert.Equal(hidden ? null : enemy.Deployment.Position, enemy.Position);
            Assert.Equal(hidden ? 0 : enemy.Definition.MaxHp, enemy.Hp);
            var kind = definitions.Enemies[row.IdentityExpression].Id;
            Assert.Equal(kind, enemy.Deployment.SourceEnemy);
            var expected = species[kind];
            var visual = scenes.Enemies[enemy.Actor];
            int walking = scenes.FieldDeath.EnemySprites[enemy.Actor];
            Assert.Equal((expected.Body, expected.Palette, expected.Walk), (visual.Sprite, visual.Palette, walking));
            Assert.NotEmpty(visual.Frames);
            Assert.All(visual.Frames, key => Assert.True(scenes.Rasters.ContainsKey(key)));
            Assert.NotEmpty(field.Visuals.Sprites[walking].Directions);
            var loadout = enemy.Definition.SourceLoadout!;
            Assert.Equal(new ushort[] { (ushort)(expected.Weapon is byte weapon ? weapon | 128 : 127), 127, 127, 127 }, loadout.Items);
            Assert.Equal(new byte[] { expected.Spell1, expected.Spell2, 63, 63 }, loadout.Spells);
        }
        var beast = battle.GetActor(init.SourceCombatants[137]).Definition.Physical!.Critical;
        Assert.Equal((4, 0, true, 16, 16), ((int)beast.ChanceDenominator, beast.DamageBonusDenominator,
            beast.InflictsSleep, (int)beast.DoubleChanceDenominator, (int)beast.CounterChanceDenominator));
        var horseman = battle.GetActor(init.SourceCombatants[146]).Definition.Physical!.Critical;
        Assert.Equal((8, 2, false, 16, 32), ((int)horseman.ChanceDenominator, horseman.DamageBonusDenominator,
            horseman.InflictsSleep, (int)horseman.DoubleChanceDenominator, (int)horseman.CounterChanceDenominator));
        var galam = battle.GetActor(init.SourceCombatants[128]);
        Assert.Equal(208, definitions.Enemies["GALAM"].BaseAgility);
        Assert.Equal((190, 62, true), ((int)galam.PackedAgility, (int)galam.Agility, galam.ExtraRoundAction));
        Assert.Equal(2, battle.TurnOrder.Count(turn => turn.Actor == galam.Actor));
        Assert.Same(PhysicalCriticalRule.Zalbard, BattleEquipment.Physical(galam)!.Critical);
    }

    [PrivateInputFact(Bundle, Opening)]
    public void SouthernApproachReturnsToBowieAfterAnEnemyAction()
    {
        var opened = Open();
        var session = opened.Session;
        HiddenSpawnSessionTests.Settle(session, opened.Result);
        var bowie = session.Current.Selection!.Actor;
        FinishMovement(session, Accept(session, new Move(ExplorationDirection.North)));
        HiddenSpawnSessionTests.Settle(session, Stay(session));
        FinishMovement(session, Accept(session, new Move(ExplorationDirection.North)));
        var events = HiddenSpawnSessionTests.Settle(session, Stay(session)).Observations.ToList();
        var slots = session.Current.Battle.Definition.Initialization!.SourceCombatants;
        int previousEnd = -1;
        foreach (var (slot, before, after) in new[] { (145, 220, 208), (146, 208, 201) })
        {
            var enemy = slots[slot];
            int action = events.FindIndex(e => e.Actor == enemy && e.Kind == "scene-step-completed" && e.Detail == "ActionMessage");
            int hit = events.FindIndex(e => e.Actor == enemy && e.Target == bowie && e.Kind == "physical-first");
            int damage = events.FindIndex(e => e.Actor == bowie && e.Kind == "hp" && e.Before == before && e.After == after);
            int result = events.FindIndex(e => e.Actor == enemy && e.Kind == "scene-step-completed" && e.Detail == "ResultMessage");
            int end = events.FindIndex(e => e.Actor == enemy && e.Kind == "scene-ended");
            Assert.True(previousEnd < action && action < hit && hit < damage && damage < result && result < end);
            previousEnd = end;
        }
        Assert.Equal(new MapPosition(13, 30), session.Current.Battle.GetActor(bowie).Position);
        Assert.Equal(bowie, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle, Opening)]
    public void NearbyBowieActivatesTheWesternPairAtTheRoundScan()
    {
        var original = Open().Session;
        var live = original.Current.Battle;
        var slots = live.Definition.Initialization!.SourceCombatants;
        // A separate local start places Bowie inside region 2. Every enemy retains
        // its original deployment, inventory and initialized or dormant state.
        var actors = live.Actors.Select(a => new BattleActorStartInput(a.Actor, a.Hp, a.Mp, a.Exp ?? 0,
            a.Kills ?? 0, a.Defeats ?? 0, a.Status, a.IsAlly ? new(8, 17) : a.Position,
            a.Progress, a.SourceLoadout, a.ActivationWord ?? 0, a.Initialized));
        var start = new BattleStartInput(live.Definition.Encounter, actors, live.MainSeed, live.ThinkingSeed,
            live.Gold ?? 0, deathCredit: live.DeathCredit);
        var result = GameSession.Start(original.Definition, start);
        Assert.True(result is SessionStarted, result.ToString());
        var opened = Assert.IsType<SessionStarted>(result);
        var session = opened.Session;
        var shown = HiddenSpawnSessionTests.Settle(session, opened.Result, stopAtAppearance: true);
        var battle = session.Current.Battle;
        Assert.True(battle.Regions!.Flags[2]);
        Assert.False(battle.Regions.Flags[3]);
        var pair = new[] { slots[134], slots[135] };
        Assert.Equal(pair, session.Current.BattleRound!.Appearances);
        Assert.Equal(pair, shown.Observations.Where(e => e.Kind == "spawn-reset").Select(e => e.Actor!.Value));
        Assert.All(pair, actor =>
        {
            var enemy = battle.GetActor(actor);
            Assert.True(enemy.Initialized);
            Assert.Equal(enemy.Definition.MaxHp, enemy.Hp);
            Assert.Equal(enemy.Deployment.Position, enemy.Position);
        });
        Assert.Null(battle.GetActor(slots[132]).Position);
        Assert.Null(battle.GetActor(slots[133]).Position);
        var delivered = HiddenSpawnSessionTests.Settle(session, shown);
        Assert.Equal(pair, delivered.Observations.Where(e => e.Kind == "appearance-completed").Select(e => e.Actor!.Value));
        Assert.Equal(slots[0], session.Current.Selection!.Actor);
    }
}
