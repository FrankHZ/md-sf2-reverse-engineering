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

public sealed class Battle37ContentTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE37_ROOT", Opening = "SF2_PRIVATE_BATTLE37_OPENING_INPUTS";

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
    public void RedBaronRosterEquipsItsSourceWeaponsAndLoadsTheGalamBattlefield()
    {
        var session = Open().Session;
        var battle = session.Current.Battle;
        var definitions = session.Definition.PrivateDefinitions!;
        var source = definitions.Encounter;
        Assert.Equal(new EncounterIdentity(37, "VERSUS_RED_BARON"), source.Battle);
        var init = battle.Definition.Initialization!;
        Assert.Equal(12, init.AllyFormation!.Count);
        Assert.Equal(source.Placements.Where(p => p.Kind == EncounterEntityKind.Ally)
            .Select(p => new MapPosition(p.Position.X, p.Position.Y)), init.AllyFormation);
        Assert.Equal(new MapPosition(19, 28), Assert.Single(init.AiPoints));
        Assert.Equal(3, init.Regions.Count);
        foreach (var region in init.Regions)
            Assert.Equal(source.Regions.Single(r => r.Id == region.Id).Vertices.Select(v => new MapPosition(v.X, v.Y)), region.Vertices);
        var crop = battle.Definition.SourceMapRegion!;
        Assert.Equal((new MapId("map-77"), new MapPosition(16, 32), 48, 32),
            (crop.Map, crop.Origin, battle.Definition.Width, battle.Definition.Height));
        var field = Assert.IsType<BattlefieldPresentation>(session.Definition.Battlefield);
        Assert.Equal(crop.Map, field.Map.Map);
        Assert.NotEmpty(field.Map.ViewAreas);
        Assert.NotEmpty(field.Visuals.Maps[crop.Map].Blocks);
        Assert.True(field.Visuals.Maps[crop.Map].Atlas.Width > 0);
        var scenes = session.Definition.ScenesFor(battle.Definition)!;
        Assert.Equal("battle-37", scenes.Encounter);
        Assert.Equal(source.Terrain.Count, scenes.TerrainScenes!.Count);
        foreach (var (type, index) in new[] { (1, 0), (3, 1), (4, 2), (7, 4), (8, 6) })
        {
            int cell = Enumerable.Range(0, source.Terrain.Count).First(i => source.Terrain[i] == type);
            var visual = scenes.TerrainScenes[cell];
            Assert.Equal(new BattleSceneTerrainVisual($"background{index}", $"ground{index}"), visual);
            Assert.True(scenes.Rasters.ContainsKey(visual.Background) && scenes.Rasters.ContainsKey(visual.Ground));
        }
        var bowie = battle.GetActor(init.SourceCombatants[0]);
        Assert.Equal(new MapPosition(39, 6), bowie.Position);
        Assert.True(scenes.TryAllyVisual(bowie, out var ally));
        Assert.Equal(57, ally.Item);

        var species = new Dictionary<byte, (int Sprite, int Palette, int Walking, byte? Weapon)> {
            [94] = (50, 0, 158, 70), [84] = (42, 2, 148, 95), [74] = (38, 1, 138, 95), [30] = (16, 1, 94, 41),
            [64] = (35, 0, 128, 53), [29] = (14, 1, 93, null), [50] = (22, 3, 114, null), [28] = (15, 1, 92, 66),
        };
        var placements = source.Placements.Where(p => p.Kind == EncounterEntityKind.Enemy).ToArray();
        Assert.Equal(18, placements.Length);
        Assert.Equal(18, scenes.Enemies.Count);
        Assert.Equal(species.Keys.Order(), definitions.Enemies.Values.Select(row => row.Id).Order());
        for (int i = 0; i < placements.Length; i++)
        {
            var row = placements[i];
            var actor = battle.GetActor(init.SourceCombatants[128 + i]);
            byte kind = definitions.Enemies[row.IdentityExpression].Id;
            Assert.Equal(kind, actor.Deployment.SourceEnemy);
            Assert.True(actor.Initialized && actor.Hp > 0);
            Assert.Equal(new MapPosition(row.Position.X, row.Position.Y), actor.Position);
            Assert.Equal("source-orders", actor.AiStrategy?.Value);
            var orders = actor.Deployment.Initialization!;
            Assert.Equal((row.Behavior.PrimaryRegion, row.Behavior.SecondaryRegion), (orders.PrimaryRegion, orders.SecondaryRegion));
            var visual = scenes.Enemies[actor.Actor];
            int walking = scenes.FieldDeath!.EnemySprites[actor.Actor];
            Assert.Equal(species[kind], (visual.Sprite, visual.Palette, walking, BattleEquipment.EquippedWeaponItem(actor)));
            Assert.NotEmpty(visual.Frames);
            Assert.All(visual.Frames, key => Assert.True(scenes.Rasters.ContainsKey(key)));
            Assert.NotEmpty(field.Visuals.Sprites[walking].Directions);
        }
        BattleActorState Enemy(int slot) => battle.GetActor(init.SourceCombatants[slot]);
        var leader = Enemy(128);
        Assert.Equal(190, definitions.Enemies["RED_BARON"].BaseAgility);
        Assert.Equal((102, 54, 62, true, 0), ((int)leader.Attack, (int)leader.Defense, (int)leader.Agility,
            leader.ExtraRoundAction, (int)leader.Status));
        Assert.Same(PhysicalCriticalRule.Cameela, leader.Definition.Physical!.Critical);
        Assert.Empty(leader.Spells);
        var sword = definitions.Items[70];
        Assert.Equal(("DARK_SWORD", "DESOUL", 1), (sword.Code, sword.UseSpell, (int)sword.UseSpellLevel));
        Assert.Contains("CURSED", sword.ItemTypeExpression);
        Assert.Equal(new SpellRef("desoul", 1), battle.Definition.AttackItems[70].Effect.Spell);
        Assert.Same(PhysicalCriticalRule.OneIn8WithFrequentDoubleAndCounter, Enemy(131).Definition.Physical!.Critical);
        Assert.Contains(new SpellRef("aura", 2), Enemy(129).Spells);
        Assert.Contains(new SpellRef("blast", 3), Enemy(129).Spells);
        Assert.Contains(new SpellRef("blaze", 4), Enemy(130).Spells);
        Assert.Contains(new SpellRef("flame", 2), Enemy(144).Spells);
        Assert.True(battle.Definition.Spells.ContainsKey(new("aura", 2)));
        Assert.True(battle.Definition.AttackSpells.ContainsKey(new("blast", 3)));
        Assert.True(battle.Definition.AttackSpells.ContainsKey(new("blaze", 4)));
        var flame = battle.Definition.AttackSpells[new("flame", 2)];
        Assert.Equal((0, 24, AttackSpellElement.Fire), ((int)flame.MpCost, (int)flame.Power, flame.Element));
        Assert.Equal((byte)144, Enemy(145).PrimaryOrder);
    }

    [PrivateInputFact(Bundle, Opening)]
    public void SouthernApproachActivatesRegionOneAndReturnsInputAfterTheHellHoundAttacks()
    {
        var started = Open();
        var session = started.Session;
        HiddenSpawnSessionTests.Settle(session, started.Result);
        var bowie = session.Current.Selection!.Actor;
        var init = session.Current.Battle.Definition.Initialization!;
        Assert.Equal(2, session.Current.Battle.TurnOrder.Count(slot => slot.Actor == init.SourceCombatants[128]));
        var hound = init.SourceCombatants[144];
        Assert.False(session.Current.Battle.Regions!.Flags[1]);

        void Walk(params ExplorationDirection[] steps)
        {
            foreach (var step in steps) FinishMovement(session, Accept(session, new Move(step)));
        }
        const ExplorationDirection west = ExplorationDirection.West, south = ExplorationDirection.South;
        Walk(west, west, south, west);
        HiddenSpawnSessionTests.Settle(session, Stay(session));
        Walk(south, south, south);
        HiddenSpawnSessionTests.Settle(session, Stay(session));
        Assert.False(session.Current.Battle.Regions!.Flags[1]);
        Walk(south, south);
        var result = Stay(session);
        Assert.Equal(new MapPosition(36, 12), session.Current.Battle.GetActor(bowie).Position);

        var events = result.Observations.ToList();
        var messages = new List<(BattleScenePhase Phase, ushort Hp)>();
        for (int step = 0; !session.Current.HasBattleControl; step++)
        {
            Assert.True(step < 500, "Enemy turns did not return player control.");
            var snapshot = session.Current;
            if (snapshot.BattleScene is { RequiresAcknowledgement: true } scene && scene.Actor == hound)
            {
                Assert.Equal(bowie, scene.Target);
                Assert.Equal("physical-first", scene.ActionKind);
                messages.Add((scene.Phase, snapshot.Battle.GetActor(bowie).Hp));
            }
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
        Assert.Equal(new[] { BattleScenePhase.ActionMessage, BattleScenePhase.ResultMessage }, messages.Select(m => m.Phase));
        Assert.True(messages[1].Hp < messages[0].Hp);
        Assert.Contains(events, e => e.Kind == "hp" && e.Actor == bowie && e.Before == messages[0].Hp && e.After == messages[1].Hp);
        Assert.Contains(events, e => e.Kind == "action-committed" && e.Actor == hound);
        Assert.True(session.Current.Battle.Regions!.Flags[1]);
        var minotaur = session.Current.Battle.GetActor(init.SourceCombatants[139]);
        Assert.Equal(1, minotaur.Deployment.Initialization!.PrimaryRegion);
        Assert.Equal(1, minotaur.ActivationWord!.Value & 1);
        Assert.Equal(bowie, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }
}
