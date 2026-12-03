using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle35ContentTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE35_ROOT", Opening = "SF2_PRIVATE_BATTLE35_OPENING_INPUTS";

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
    public void PreparedRoftEncounterBindsInitialRosterEquipmentFieldAndTerrainScenes()
    {
        var session = Open().Session;
        var battle = session.Current.Battle;
        var source = session.Definition.PrivateDefinitions!.Encounter;
        Assert.Equal(new EncounterIdentity(35, "TO_ROFT"), source.Battle);
        Assert.Equal((12, 18, 4), (source.AllyCount, source.EnemyCount, source.Regions.Count));
        Assert.Equal(new EncounterPoint(23, 25), Assert.Single(source.AiPoints));
        var region = Assert.IsType<BattleMapRegion>(battle.Definition.SourceMapRegion);
        Assert.Equal((new MapId("map-76"), new MapPosition(16, 12), 48, 32),
            (region.Map, region.Origin, battle.Definition.Width, battle.Definition.Height));
        var field = Assert.IsType<BattlefieldPresentation>(session.Definition.Battlefield);
        Assert.Equal(region.Map, field.Map.Map);
        Assert.NotEmpty(field.Visuals.Maps[region.Map].Blocks);
        var enemies = battle.Actors.Where(a => !a.IsAlly).ToArray();
        Assert.Equal(13, enemies.Count(a => a.Initialized && a.Hp > 0 && a.Position is not null));
        var hidden = enemies.Where(a => !a.Initialized).ToArray();
        Assert.Equal(5, hidden.Length);
        Assert.All(hidden, a => { Assert.Equal((byte)25, a.Deployment.SourceEnemy); Assert.Null(a.Position); });
        var scenes = session.Definition.ScenesFor(battle.Definition)!;
        Assert.Equal("battle-35", scenes.Encounter);
        Assert.Equal(18, scenes.Enemies.Count);
        // Source species, body sprite/palette and equipped weapon (if any).
        var species = new Dictionary<int, (int Sprite, int Palette, byte? Weapon)> {
            [64] = (35, 0, 53), [74] = (38, 1, 95), [83] = (43, 0, 94), [26] = (12, 1, 40),
            [27] = (13, 2, null), [49] = (28, 0, null), [50] = (22, 3, null), [25] = (7, 1, null),
        };
        Assert.Equal(species.Keys.Order(), enemies.Select(a => (int)a.Deployment.SourceEnemy!.Value).Distinct().Order());
        foreach (var enemy in enemies)
        {
            var expected = species[enemy.Deployment.SourceEnemy!.Value];
            if (enemy.Deployment.SourceEnemy == 27)
                Assert.Same(PhysicalCriticalRule.PoisonWithFrequentDoubleAndCounter, enemy.Definition.Physical!.Critical);
            var body = scenes.Enemies[enemy.Actor];
            Assert.Equal((expected.Sprite, expected.Palette), (body.Sprite, body.Palette));
            Assert.Equal(expected.Weapon, BattleEquipment.EquippedWeaponItem(enemy));
            Assert.NotEmpty(body.Frames);
            Assert.All(body.Frames, key => Assert.True(scenes.Rasters.ContainsKey(key)));
            Assert.Equal(expected.Sprite, body.Sequences["attack"].Index);
            Assert.True(field.Visuals.Sprites.ContainsKey(scenes.FieldDeath!.EnemySprites[enemy.Actor]));
        }
        var bowie = Assert.Single(battle.Actors, a => a.IsAlly);
        Assert.Equal(new MapPosition(45, 8), bowie.Position);
        Assert.True(scenes.TryAllyVisual(bowie, out var ally));
        Assert.Equal(57, ally.Item);
        Assert.NotEmpty(ally.WeaponFrames);
        Assert.All(ally.WeaponFrames, key => Assert.True(scenes.Rasters.ContainsKey(key)));
        var terrain = scenes.TerrainScenes!;
        Assert.Equal(source.Terrain.Count, terrain.Count);
        // Open field and forest select different prepared ground/background pairs.
        foreach (var (type, index) in new[] { (1, 0), (3, 1), (4, 2), (6, 5) })
        {
            var cell = Enumerable.Range(0, source.Terrain.Count).First(i => source.Terrain[i] == type);
            Assert.Equal(new BattleSceneTerrainVisual($"background{index}", $"ground{index}"), terrain[cell]);
            Assert.True(scenes.Rasters.ContainsKey(terrain[cell].Background));
            Assert.True(scenes.Rasters.ContainsKey(terrain[cell].Ground));
        }
    }

    [PrivateInputFact(Bundle, Opening)]
    public void WalkingIntoRegionThreeRevealsMudMenAndReturnsControlAfterCombat()
    {
        var started = Open();
        var session = started.Session;
        var events = HiddenSpawnSessionTests.Settle(session, started.Result).Observations.ToList();
        var hidden = session.Current.Battle.Actors.Where(a => !a.Initialized).Select(a => a.Actor).ToArray();
        // Legal destinations from the eastern formation, approaching region 3 from outside region 0.
        MapPosition[] route = [new(43, 12), new(43, 17), new(40, 20), new(35, 21), new(32, 22), new(29, 23)];
        foreach (var destination in route)
        {
            var result = MoveAndStay(session, destination);
            events.AddRange(result.Observations);
            Assert.True(session.Current.HasBattleControl);
        }
        Assert.True(session.Current.Battle.Regions!.Flags[3]);
        var battle = session.Current.Battle;
        var refused = Assert.Single(hidden, id => !battle.GetActor(id).Initialized);
        var dormant = battle.GetActor(refused);
        Assert.Equal(new MapPosition(29, 21), dormant.Deployment.Position);
        Assert.Null(dormant.Position);
        Assert.Single(battle.Actors, a => a.Position == dormant.Deployment.Position);
        Assert.Contains(events, e => e.Kind == "spawn-refused" && e.Actor == refused);
        var appeared = events.Where(e => e.Kind == "appearance-completed").Select(e => e.Actor!.Value);
        Assert.Equal(hidden.Where(id => id != refused), appeared);
        Assert.All(appeared, id => Assert.True(battle.GetActor(id).Initialized));
        Assert.Contains(events, e => e.Kind == "physical-first");
        Assert.Contains(events, e => e.Kind == "scene-step-completed" && e.Detail == "ResultMessage");
        Assert.Contains(events, e => e.Kind == "scene-ended");
        Assert.Contains(events, e => e.Kind == "action-committed");
        Assert.True(session.Current.HasBattleControl);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    private static SessionResult MoveAndStay(GameSession session, MapPosition destination)
    {
        var range = session.QueryBattleMovementRange()!;
        Assert.Contains(destination, range.Destinations);
        var path = BattleMovement.Preview(session.Current.Battle, range.Actor, destination).Path;
        for (int i = 1; i < path.Count; i++)
        {
            var from = path[i - 1]; var to = path[i];
            var direction = to.Y > from.Y ? ExplorationDirection.South : to.Y < from.Y ? ExplorationDirection.North :
                to.X > from.X ? ExplorationDirection.East : ExplorationDirection.West;
            FinishMovement(session, Accept(session, new Move(direction)));
        }
        return HiddenSpawnSessionTests.Settle(session, Stay(session));
    }

    [PrivateInputFact(Bundle, Opening)]
    public void ChaosWizardPursuesBowieAndReturnsControlAfterRegionZeroActivates()
    {
        var started = Open();
        var session = started.Session;
        HiddenSpawnSessionTests.Settle(session, started.Result);
        var wizard = Assert.Single(session.Current.Battle.Actors, a => a.Deployment.SourceEnemy == 74);
        Assert.Contains(new SpellRef("blaze", 4), wizard.Spells);
        foreach (var destination in new MapPosition[] { new(43, 12), new(43, 17), new(40, 20), new(35, 21), new(31, 22) })
            MoveAndStay(session, destination);
        var result = MoveAndStay(session, new(28, 23));
        Assert.True(session.Current.Battle.Regions!.Flags[0]);
        Assert.Contains(result.Observations, e => e.Actor == wizard.Actor && e.Kind == "ai-move-target" && e.Target == new ActorRef("ally-0"));
        var movement = Assert.Single(result.Observations, e => e.Actor == wizard.Actor && e.Kind == "battle-movement-finished");
        Assert.Equal(new MapPosition(22, 24), movement.From);
        Assert.Equal(new MapPosition(22, 23), movement.To);
        Assert.Contains(result.Observations, e => e.Actor == wizard.Actor && e.Kind == "action-committed" && e.Sequence > movement.Sequence);
        var settled = session.Current.Battle.GetActor(wizard.Actor);
        Assert.Equal(movement.To, settled.Position);
        Assert.Equal(wizard.Mp, settled.Mp);
        Assert.True(session.Current.HasBattleControl);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [Fact]
    public void PurpleWormProwessPoisonsAndPermitsSecondStrikesAndCounters()
    {
        var battle = Start("battle-mp-drain").Current.Battle;
        var target = battle.GetActor(new("swordsman"));
        var original = battle.GetActor(new("raider"));
        var body = new BattleActorDefinition(original.Actor, BattleClassRule.Ordinary, 32, 58, 0, 20, 46, 43,
            false, 5, [], new(PhysicalCriticalRule.PoisonWithFrequentDoubleAndCounter, false, false, 0), BattleMover.Stealth);
        var worm = new BattleActorState(original.Deployment with { Definition = body }, 58, 0, null, original.Position, null, null);
        var map = battle.Definition;
        var encounter = new BattleDefinition("poison-strike", map.Map, map.Width, map.Height, map.Terrain,
            [target.Deployment, worm.Deployment], [], map.Rewards, poison: true);
        battle = new(encounter, [target, worm], 0, 0, 1, [], 0, 0);
        var poison = Sf2PhysicalAction.Resolve(battle.With(mainSeed: 0x20001234), worm.Actor, worm.Position!, target.Actor);
        Assert.Contains(poison.Effects, e => e.Kind == "rng-critical" && e.RandomRange == 4);
        Assert.Equal(2, poison.Battle.GetActor(target.Actor).Status & 2);

        var sample = battle.With(mainSeed: 0x00001234);
        var outgoing = Sf2PhysicalAction.Resolve(sample, worm.Actor, worm.Position!, target.Actor);
        Assert.Contains(outgoing.Effects, e => e.Kind == "rng-double" && e.RandomRange == 16);
        Assert.Contains(outgoing.Effects, e => e.Kind == "physical-second" && e.Actor == worm.Actor);
        var incoming = Sf2PhysicalAction.Resolve(sample, target.Actor, target.Position!, worm.Actor);
        Assert.Contains(incoming.Effects, e => e.Kind == "rng-counter" && e.RandomRange == 16);
        Assert.Contains(incoming.Effects, e => e.Kind == "physical-counter" && e.Actor == worm.Actor);
    }
}
