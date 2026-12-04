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

public sealed class Battle00ContentTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE00_ROOT";
    private const string Opening = "SF2_PRIVATE_BATTLE00_OPENING_INPUTS";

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
    public void Map63MountsItsCropFormationOrdersEquipmentAndVisuals()
    {
        var session = Open().Session;
        var battle = session.Current.Battle;
        var source = session.Definition.PrivateDefinitions!.Encounter;
        Assert.Equal(new EncounterIdentity(0, "VERSUS_ALL_BOSSES"), source.Battle);
        var init = battle.Definition.Initialization!;
        var field = Assert.IsType<BattlefieldPresentation>(session.Definition.Battlefield);
        var crop = battle.Definition.SourceMapRegion!;
        Assert.Equal((new MapId("map-63"), new MapPosition(0, 12), 32, 36),
            (crop.Map, crop.Origin, battle.Definition.Width, battle.Definition.Height));
        Assert.Equal(crop.Map, field.Map.Map);
        Assert.Equal(new OriginalMapTraversalArea(0, 12, 31, 63), field.Map.Traversal.SelectActiveArea(crop.Origin)!.Area);
        for (int y = 0; y < battle.Definition.Height; y++)
            for (int x = 0; x < battle.Definition.Width; x++)
                Assert.Equal(field.Map.Layout[x, y + 12], battle.Layout![x, y]);
        Assert.Equal(new MapPosition[] { new(15,27), new(15,28), new(14,29), new(16,29), new(13,30), new(17,30),
            new(13,29), new(17,29), new(14,28), new(16,28), new(12,30), new(18,30) }, init.AllyFormation);
        Assert.Equal(new MapPosition[] { new(18,5), new(15,22) }, init.AiPoints);
        Assert.Collection(init.Regions,
            r => Assert.Equal(new MapPosition[] { new(0,4), new(0,22), new(13,22), new(30,4) }, r.Vertices),
            r => Assert.Equal(new MapPosition[] { new(0,4), new(19,24), new(30,24), new(30,4) }, r.Vertices));
        var scenes = session.Definition.ScenesFor(battle.Definition)!;
        Assert.Empty(scenes.FieldDeath!.Neutrals ?? []);
        Assert.Null(battle.Definition.ItemDrops);
        Assert.Null(battle.Definition.LeaderCleanup);
        Assert.False(source.Scene.EnemyLeaderPresent);
        var bowie = battle.GetActor(init.SourceCombatants[0]);
        Assert.Equal(new MapPosition(15,27), bowie.Position);
        Assert.NotEmpty(field.Visuals.Sprites[scenes.FieldDeath.AllySprites[0]].Directions);

        // Each row is in source slot order, including the two separately directed flowers.
        (byte Species, int X, int Y, byte Command, byte Primary, byte Region, ushort Item, byte Spell,
            int Body, int Palette, int Walking)[] enemies = [
            (98,18,5,  8,64,15,  127,83,  53,0,251), // Zeon
            (86,12,17, 9,65,15,  127,6,   22,0,150), // Dark Smoke
            (89,22,19, 6,255,15, 218,75,  46,1,153), // King
            (90,10,18, 9,130,15, 127,63,   1,2,154), // Willard
            (91,15,14, 8,255,15, 127,77,  47,0,155), // Zalbard
            (92,19,15, 9,135,1,  230,63,  48,0,156), // Cameela
            (94,20,6,  9,128,15, 198,63,  50,0,158), // Red Baron
            (95,21,11, 8,255,1,  218,204, 51,0,159), // Geshp
            (96,12,11, 9,137,0,  196,43,  52,0,160), // Odd Eye
            (97,15,7,  8,255,0,  229,19,  46,0,164), // Galam
            (93,5,20,  8,255,15, 127,26,  49,0,157), // Western flower
            (93,27,13, 8,255,15, 127,26,  49,0,157), // Eastern flower
        ];
        Assert.Equal(enemies.Length, battle.Actors.Count(a => !a.IsAlly));
        Assert.Equal(enemies.Length, scenes.Enemies.Count);
        for (int i = 0; i < enemies.Length; i++)
        {
            var row = enemies[i];
            int slot = 128 + i;
            var enemy = battle.GetActor(init.SourceCombatants[slot]);
            Assert.True(enemy.Initialized);
            Assert.Equal(row.Species, enemy.Deployment.SourceEnemy);
            Assert.Equal(new MapPosition(row.X, row.Y), enemy.Position);
            var ai = enemy.Deployment.Initialization!;
            Assert.Equal((row.Command, (byte?)row.Primary, row.Region, (byte?)255, (byte)15, (byte)0),
                (ai.AiCommandset, ai.PrimaryOrder, ai.PrimaryRegion, ai.SecondaryOrder, ai.SecondaryRegion, ai.SpawnMode));
            var loadout = enemy.Definition.SourceLoadout!;
            Assert.Equal(new ushort[] { row.Item, 127, 127, 127 }, loadout.Items);
            Assert.Equal(new byte[] { row.Spell, 63, 63, 63 }, loadout.Spells);
            Assert.Equal(row.Species != 93, enemy.ExtraRoundAction);
            Assert.Equal(row.Species == 93 ? 1 : 2, battle.TurnOrder.Count(turn => turn.Actor == enemy.Actor));
            byte? direction = slot switch { 138 => 0, 139 => 2, _ => null };
            Assert.Equal(new PrismCombatantBinding((byte)slot, direction), battle.Definition.PrismLaser!.Combatants[enemy.Actor]);
            Assert.Equal(direction.HasValue ? "prism-laser" : "source-orders", enemy.Deployment.AiStrategy?.Value);
            var body = scenes.Enemies[enemy.Actor];
            Assert.Equal((row.Body, row.Palette, row.Walking), (body.Sprite, body.Palette, scenes.FieldDeath.EnemySprites[enemy.Actor]));
            Assert.NotEmpty(body.Frames);
            Assert.All(body.Frames, key => Assert.True(scenes.Rasters.ContainsKey(key)));
            Assert.NotEmpty(field.Visuals.Sprites[row.Walking].Directions);
            var expected = new BattleSceneTerrainVisual(row.Species == 98 ? "background27" : "background29", "ground29");
            Assert.Equal(expected, scenes.SelectBackdrop(bowie, enemy));
        }
    }

    [PrivateInputFact(Bundle, Opening)]
    public void BowieAdvancesFromFormationAndRegainsHisActionMenu()
    {
        var opened = Open();
        var session = opened.Session;
        HiddenSpawnSessionTests.Settle(session, opened.Result);
        var bowie = session.Current.Selection!.Actor;
        for (int step = 0; step < 3; step++)
            FinishMovement(session, Accept(session, new Move(ExplorationDirection.North)));
        var events = HiddenSpawnSessionTests.Settle(session, Stay(session)).Observations;
        var slots = session.Current.Battle.Definition.Initialization!.SourceCombatants;
        Assert.Equal(new[] { slots[131], slots[129] }, events.Where(e => e.Kind == "physical-first" && e.Target == bowie)
            .Select(e => e.Actor!.Value));
        Assert.Equal(new[] { (slots[131], "ActionMessage"), (slots[131], "ResultMessage"),
                (slots[129], "ActionMessage"), (slots[129], "ResultMessage") },
            events.Where(e => e.Kind == "scene-step-completed" && e.Detail is "ActionMessage" or "ResultMessage")
                .Select(e => (e.Actor!.Value, e.Detail!)));
        Assert.Equal(new long?[] { 219, 218 }, events.Where(e => e.Kind == "hp" && e.Actor == bowie).Select(e => e.After));
        Assert.Equal(new MapPosition(15, 24), session.Current.Battle.GetActor(bowie).Position);
        Assert.Equal(bowie, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle, Opening)]
    public void WesternFlowerHitsBowieAndReturnsInput()
    {
        var original = Open().Session;
        var live = original.Current.Battle;
        var actors = live.Actors.Select(a => new BattleActorStartInput(a.Actor, a.Hp, a.Mp, a.Exp ?? 0,
            a.Kills ?? 0, a.Defeats ?? 0, a.Status, a.IsAlly ? new(11, 21) : a.Position,
            a.Progress, a.SourceLoadout, a.ActivationWord ?? 0, a.Initialized));
        var start = new BattleStartInput(live.Definition.Encounter, actors, live.MainSeed, live.ThinkingSeed,
            live.Gold ?? 0, deathCredit: live.DeathCredit);
        var result = GameSession.Start(original.Definition, start);
        Assert.True(result is SessionStarted, result.ToString());
        var opened = Assert.IsType<SessionStarted>(result);
        var session = opened.Session;
        HiddenSpawnSessionTests.Settle(session, opened.Result);
        var bowie = session.Current.Selection!.Actor;
        FinishMovement(session, Accept(session, new Move(ExplorationDirection.North)));
        var events = HiddenSpawnSessionTests.Settle(session, Stay(session)).Observations;
        var flower = live.Definition.Initialization!.SourceCombatants[138];
        Assert.True(session.Current.Battle.Regions!.Flags[0]);
        Assert.Contains(events, e => e.Kind == "regions-tested-cleared" && e.Actor == flower && e.After == 0);
        Assert.Contains(events, e => e.Kind == "rng-prism-damage" && e.Actor == flower && e.Target == bowie);
        var shot = events.SkipWhile(e => e.Kind != "scene-step-completed" || e.Actor != flower)
            .TakeWhile(e => e.Kind != "scene-ended").ToArray();
        Assert.Equal(new[] { "ActionMessage", "hp", "ResultMessage" }, shot
            .Where(e => e.Kind == "hp" || e.Kind == "scene-step-completed" && e.Detail is "ActionMessage" or "ResultMessage")
            .Select(e => e.Detail ?? e.Kind));
        Assert.Contains(shot, e => e.Kind == "hp" && e.Actor == bowie && (e.Before, e.After) == (220, 205));
        Assert.Equal(new MapPosition(11, 20), session.Current.Battle.GetActor(bowie).Position);
        Assert.Equal(bowie, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }
}
