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

public sealed class Battle36ContentTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE36_ROOT", Opening = "SF2_PRIVATE_BATTLE36_OPENING_INPUTS";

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
    public void SourceRosterBindsOrdersLaserDirectionsAndSwampBattlefield()
    {
        var session = Open().Session;
        var battle = session.Current.Battle;
        var source = session.Definition.PrivateDefinitions!.Encounter;
        Assert.Equal(new EncounterIdentity(36, "VERSUS_PRISM_FLOWERS"), source.Battle);
        var init = battle.Definition.Initialization!;
        Assert.Equal(12, init.AllyFormation!.Count);
        Assert.Equal(source.Placements.Where(p => p.Kind == EncounterEntityKind.Ally)
            .Select(p => new MapPosition(p.Position.X, p.Position.Y)), init.AllyFormation);
        Assert.Equal(new MapPosition(8, 27), Assert.Single(init.AiPoints));
        Assert.Equal(3, init.Regions.Count);
        foreach (var region in init.Regions)
            Assert.Equal(source.Regions.Single(r => r.Id == region.Id).Vertices.Select(v => new MapPosition(v.X, v.Y)), region.Vertices);

        var regionMap = battle.Definition.SourceMapRegion!;
        Assert.Equal((new MapId("map-53"), new MapPosition(0, 0), 28, 32),
            (regionMap.Map, regionMap.Origin, battle.Definition.Width, battle.Definition.Height));
        var field = Assert.IsType<BattlefieldPresentation>(session.Definition.Battlefield);
        Assert.Equal(regionMap.Map, field.Map.Map);
        var visual = field.Visuals.Maps[regionMap.Map];
        Assert.NotEmpty(visual.Blocks);
        Assert.True(visual.Atlas.Width > 0);
        Assert.NotEmpty(field.Map.ViewAreas);
        var scenes = session.Definition.ScenesFor(battle.Definition)!;
        Assert.Equal(("battle-36", "background24", "ground24"), (scenes.Encounter, scenes.Background, scenes.Ground));
        Assert.True(scenes.Rasters.ContainsKey(scenes.Background) && scenes.Rasters.ContainsKey(scenes.Ground));
        var bowie = battle.GetActor(new("ally-0"));
        Assert.Equal(new MapPosition(19, 5), bowie.Position);
        Assert.True(scenes.TryAllyVisual(bowie, out var ally));
        Assert.Equal(57, ally.Item);
        Assert.True(field.Visuals.Sprites.ContainsKey(scenes.FieldDeath!.AllySprites[0]));

        var prism = battle.Definition.PrismLaser!;
        Assert.Equal(21, prism.Combatants.Count);
        Assert.Equal(new PrismCombatantBinding(0, null), prism.Combatants[bowie.Actor]);
        var species = new Dictionary<byte, (int Sprite, int Palette, int Walking)> {
            [28] = (15, 1, 92), [93] = (49, 0, 157), [74] = (38, 1, 138), [83] = (43, 0, 147),
            [26] = (12, 1, 90), [49] = (28, 0, 113), [64] = (35, 0, 128), [27] = (13, 2, 91), [50] = (22, 3, 114),
        };
        byte[] directions = [3, 0, 0, 1, 2, 1, 2, 1];
        var enemies = source.Placements.Where(p => p.Kind == EncounterEntityKind.Enemy).ToArray();
        Assert.Equal(20, enemies.Length);
        for (int i = 0; i < enemies.Length; i++)
        {
            byte slot = (byte)(128 + i);
            var enemy = battle.GetActor(init.SourceCombatants[slot]);
            var row = enemies[i];
            var kind = session.Definition.PrivateDefinitions.Enemies[row.IdentityExpression].Id;
            Assert.Equal(kind, enemy.Deployment.SourceEnemy);
            Assert.True(enemy.Initialized && enemy.Hp > 0);
            Assert.Equal(new MapPosition(row.Position.X, row.Position.Y), enemy.Position);
            var orders = enemy.Deployment.Initialization!;
            Assert.Equal((row.Behavior.PrimaryRegion, row.Behavior.SecondaryRegion), (orders.PrimaryRegion, orders.SecondaryRegion));
            byte? direction = i is >= 1 and <= 8 ? directions[i - 1] : null;
            Assert.Equal(new PrismCombatantBinding(slot, direction), prism.Combatants[enemy.Actor]);
            Assert.Equal(direction.HasValue ? "prism-laser" : "source-orders", enemy.Deployment.AiStrategy?.Value);
            var body = scenes.Enemies[enemy.Actor];
            int walking = scenes.FieldDeath.EnemySprites[enemy.Actor];
            Assert.Equal(species[kind], (body.Sprite, body.Palette, walking));
            Assert.NotEmpty(body.Frames);
            Assert.All(body.Frames, frame => Assert.True(scenes.Rasters.ContainsKey(frame)));
            Assert.NotEmpty(field.Visuals.Sprites[walking].Directions);
            if (direction.HasValue)
            {
                Assert.Equal((0, 0, 15, 15, 0), ((int)orders.SpawnMode, (int)orders.AiCommandset,
                    (int)orders.PrimaryRegion, (int)orders.SecondaryRegion, (int)enemy.Move));
                Assert.Equal<ushort?>(0x1000, enemy.ActivationWord);
                Assert.Contains(new SpellRef("laser", 1), enemy.Spells);
                Assert.Equal(2, body.Frames.Count);
            }
        }
        Assert.False(battle.Definition.AttackSpells.ContainsKey(new("laser", 1)));
        var leader = battle.GetActor(init.SourceCombatants[128]);
        Assert.Same(PhysicalCriticalRule.Silence, leader.Definition.Physical!.Critical);
        Assert.Equal(5, scenes.Enemies[leader.Actor].Frames.Count);
        Assert.Equal((byte)144, battle.GetActor(init.SourceCombatants[145]).PrimaryOrder);
    }

    [PrivateInputFact(Bundle, Opening)]
    public void WalkingIntoFlowerRayDeliversDamageAndReturnsOrdinaryInput()
    {
        var started = Open();
        var session = started.Session;
        HiddenSpawnSessionTests.Settle(session, started.Result);
        for (int i = 0; i < 4; i++)
            FinishMovement(session, Accept(session, new Move(ExplorationDirection.West)));
        var result = Stay(session);
        var bowie = new ActorRef("ally-0");
        Assert.Equal(new MapPosition(15, 5), session.Current.Battle.GetActor(bowie).Position);
        var events = result.Observations.ToList();
        // Deliver the intervening ordinary enemy turns until the flower starts its scene.
        for (int step = 0; session.Current.BattleScene?.Laser is null; step++)
        {
            Assert.True(step < 500, "The enemy turns did not reach the laser scene.");
            var snapshot = session.Current;
            Assert.Null(snapshot.Selection);
            SessionCommand command = snapshot switch
            {
                { BattleMovement: { } move } => new CompletePresentation(move.Token, move.CompletionKind),
                { BattleScene: not null } => AttackSpellSessionTests.Next(snapshot),
                { BattleRound: { } round } => new CompletePresentation(round.Token, round.CompletionKind),
                _ => new AdvanceSimulation(),
            };
            result = Accept(session, command);
            events.AddRange(result.Observations);
        }
        var shooter = session.Current.Battle.Definition.Initialization!.SourceCombatants[134];
        Assert.Equal(shooter, session.Current.BattleScene.Actor);
        var shot = Assert.IsType<PrismLaserShot>(session.Current.BattleScene.Laser);
        Assert.Equal((new MapPosition(15, 20), (byte)1), (shot.Origin, shot.Direction));
        Assert.Equal(bowie, shot.Focus);
        var dragonewt = session.Current.Battle.Definition.Initialization.SourceCombatants[139];
        Assert.Equal(new[] { bowie, dragonewt }, shot.Targets);

        // Slot 139 is on its own side's ray. Each HP write precedes that target's acknowledgement.
        var deliveries = new List<(string Kind, ActorRef Target)>();
        while (session.Current.BattleScene is { } scene && scene.Laser == shot)
        {
            if (scene.Phase == BattleScenePhase.ResultMessage)
            {
                Assert.True(scene.RequiresAcknowledgement);
                deliveries.Add(("ack", scene.Target!.Value));
            }
            result = Accept(session, AttackSpellSessionTests.Next(session.Current));
            deliveries.AddRange(result.Observations.Where(e => e.Kind == "hp" && e.After < e.Before)
                .Select(e => ("damage", e.Actor!.Value)));
            events.AddRange(result.Observations);
        }
        Assert.Equal(new[] { ("damage", bowie), ("ack", bowie), ("damage", dragonewt), ("ack", dragonewt) }, deliveries);
        Assert.Contains(events, e => e.Kind == "action-committed" && e.Actor == dragonewt);
        var settled = HiddenSpawnSessionTests.Settle(session, result);
        Assert.Contains(events.Concat(settled.Observations), e => e.Kind == "action-committed" && e.Actor == shooter);
        Assert.True(session.Current.HasBattleControl);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }
}
