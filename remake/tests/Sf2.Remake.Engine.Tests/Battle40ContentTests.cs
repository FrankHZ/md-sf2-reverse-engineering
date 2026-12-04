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

public sealed class Battle40ContentTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE40_ROOT", Opening = "SF2_PRIVATE_BATTLE40_OPENING_INPUTS";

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
    public void OddEyeRosterUsesTheMap54FieldOrdersAndSourceEquipment()
    {
        var session = Open().Session;
        var battle = session.Current.Battle;
        var definitions = session.Definition.PrivateDefinitions!;
        var source = definitions.Encounter;
        var init = battle.Definition.Initialization!;
        Assert.Equal(new EncounterIdentity(40, "VERSUS_ODD_EYE"), source.Battle);
        Assert.Equal(12, init.AllyFormation!.Count);
        Assert.Equal(source.Placements.Where(p => p.Kind == EncounterEntityKind.Ally)
            .Select(p => new MapPosition(p.Position.X, p.Position.Y)), init.AllyFormation);
        Assert.Equal(new MapPosition(15, 35), battle.GetActor(init.SourceCombatants[0]).Position);
        Assert.Equal(new MapPosition(16, 5), Assert.Single(init.AiPoints));
        Assert.Equal(4, init.Regions.Count);
        foreach (var region in init.Regions)
            Assert.Equal(source.Regions.Single(r => r.Id == region.Id).Vertices.Select(p => new MapPosition(p.X, p.Y)), region.Vertices);
        Assert.DoesNotContain(true, battle.Regions!.Flags);
        var crop = battle.Definition.SourceMapRegion!;
        Assert.Equal((new MapId("map-54"), new MapPosition(0, 0), 32, 44),
            (crop.Map, crop.Origin, battle.Definition.Width, battle.Definition.Height));
        var field = Assert.IsType<BattlefieldPresentation>(session.Definition.Battlefield);
        Assert.Equal(crop.Map, field.Map.Map);
        Assert.NotEmpty(field.Map.ViewAreas);
        Assert.NotEmpty(field.Visuals.Maps[crop.Map].Blocks);
        Assert.True(field.Visuals.Maps[crop.Map].Atlas.Width > 0);
        var scenes = session.Definition.ScenesFor(battle.Definition)!;
        Assert.Equal(("battle-40", "background25", "ground25"), (scenes.Encounter, scenes.Background, scenes.Ground));
        Assert.True(scenes.Rasters.ContainsKey(scenes.Background) && scenes.Rasters.ContainsKey(scenes.Ground));
        Assert.Equal(source.Terrain.Select(t => t switch {
            0 => TerrainSurface.Impassable, 1 or 2 => TerrainSurface.Open, 255 => TerrainSurface.Barrier,
            _ => throw new InvalidDataException("Unexpected Map54 terrain")
        }), battle.Definition.Terrain.Select(t => t.Surface));

        var species = new Dictionary<byte, (int Body, int Palette, int Walking, byte? Weapon)> {
            [96] = (52, 0, 160, 68), [75] = (39, 1, 139, 100), [84] = (42, 2, 148, 95),
            [65] = (34, 2, 129, 52), [33] = (19, 0, 97, null), [34] = (20, 0, 98, null),
            [52] = (29, 1, 116, null), [51] = (30, 1, 115, null), [74] = (38, 1, 138, 95),
            [31] = (17, 0, 95, null),
        };
        var rows = source.Placements.Where(p => p.Kind == EncounterEntityKind.Enemy).ToArray();
        Assert.Equal(20, rows.Length);
        Assert.Equal(20, scenes.Enemies.Count);
        Assert.Equal(species.Keys.Order(), definitions.Enemies.Values.Select(e => e.Id).Order());
        byte[] primary = [64, 128, 128, 133, 133, 255, 255, 255, 255, 138, 139, 255, 255, 143, 143, 0, 0, 0, 255, 255];
        BattleActorState Enemy(int slot) => battle.GetActor(init.SourceCombatants[slot]);
        for (int i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            var enemy = Enemy(128 + i);
            var orders = enemy.Deployment.Initialization!;
            byte kind = definitions.Enemies[row.IdentityExpression].Id;
            Assert.Equal(kind, enemy.Deployment.SourceEnemy);
            Assert.Equal("STARTING", row.Behavior.SpawnExpression);
            Assert.True(enemy.Initialized && enemy.Hp == enemy.MaxHp && enemy.Hp > 0);
            Assert.Equal(new MapPosition(row.Position.X, row.Position.Y), enemy.Position);
            Assert.Equal("source-orders", enemy.AiStrategy?.Value);
            Assert.Equal(primary[i], enemy.PrimaryOrder);
            Assert.Equal((byte)255, enemy.SecondaryOrder);
            Assert.Equal((row.Behavior.PrimaryRegion, row.Behavior.SecondaryRegion), (orders.PrimaryRegion, orders.SecondaryRegion));
            Assert.Equal((ushort)(orders.EnemyBaseAiWord!.Value & 0xf000), enemy.ActivationWord);
            var visual = scenes.Enemies[enemy.Actor];
            int walking = scenes.FieldDeath!.EnemySprites[enemy.Actor];
            Assert.Equal(species[kind], (visual.Sprite, visual.Palette, walking, BattleEquipment.EquippedWeaponItem(enemy)));
            Assert.NotEmpty(visual.Frames);
            Assert.All(visual.Frames, key => Assert.True(scenes.Rasters.ContainsKey(key)));
            Assert.NotEmpty(field.Visuals.Sprites[walking].Directions);
        }
        var oddEye = Enemy(128);
        Assert.Equal(195, definitions.Enemies["ODD_EYE"].BaseAgility);
        Assert.Equal((67, true, 119), ((int)oddEye.Agility, oddEye.ExtraRoundAction, (int)oddEye.Attack));
        Assert.Equal(2, battle.TurnOrder.Count(turn => turn.Actor == oddEye.Actor));
        Assert.Equal(new byte[] { 43, 63, 63, 63 }, oddEye.SourceLoadout!.Spells);
        Assert.Equal("FAIRY_TEAR|USABLE_BY_AI|UNUSED_ITEM_DROP", rows[14].ItemExpression);
        Assert.Equal(new ushort[] { 223, 7, 127, 127 }, Enemy(142).SourceLoadout!.Items);
        foreach (var (slot, twice, counter, sleep, stun, drain) in new[] {
            (128, 8, 4, true, false, false), (133, 16, 16, false, true, false), (134, 32, 16, false, false, true) })
        {
            var p = BattleEquipment.Physical(Enemy(slot))!.Critical;
            Assert.Equal((4, 0, twice, counter, sleep, stun, drain), ((int)p.ChanceDenominator, p.DamageBonusDenominator,
                (int)p.DoubleChanceDenominator, (int)p.CounterChanceDenominator, p.InflictsSleep, p.InflictsStun, p.DrainsMp));
        }
    }

    [PrivateInputFact(Bundle, Opening)]
    public void BoundPhysicalCriticalsApplySleepStunAndMpDrain()
    {
        var source = Open().Session.Current.Battle;
        var slots = source.Definition.Initialization!.SourceCombatants;
        var map = Admitted("enemy-spells").Definition.Encounters.Values.Single();
        var bowie = source.GetActor(slots[0]);
        var ally = bowie.Deployment with { Position = new(2, 2) };
        var target = new BattleActorState(ally, bowie.MaxHp, 16, 0, ally.Position, 0, 0, activationWord: 0);
        foreach (int slot in new[] { 128, 133, 134 })
        {
            var row = source.GetActor(slots[slot]).Deployment with { Position = new(3, 2) };
            var enemy = new BattleActorState(row, row.Definition.MaxHp, 0, null, row.Position, null, null,
                activationWord: row.Initialization!.EnemyBaseAiWord);
            var court = new BattleDefinition("physical-yard", map.Map, map.Width, map.Height, map.Terrain,
                [ally, row], [], map.Rewards);
            var battle = new EngineBattleState(court, [target, enemy], 0x20001234, 0, 1, [], 0, 0);
            var strike = Sf2PhysicalAction.Resolve(battle, enemy.Actor, row.Position, target.Actor);
            Assert.Contains(strike.Effects, e => e.Kind == "rng-critical" && e.RandomRange == 4 && e.RandomValue == 0);
            var struck = strike.Battle.GetActor(target.Actor);
            if (slot == 134)
            {
                Assert.True(struck.Mp < target.Mp);
                Assert.Equal(target.Mp - struck.Mp, strike.Battle.GetActor(enemy.Actor).Mp);
            }
            else Assert.Equal(slot == 128 ? 0xc0 : 1, struck.Status);
        }
    }

    [PrivateInputFact(Bundle, Opening)]
    public void NorthernMovementReceivesAnEnemyActionAndAnotherMenu()
    {
        var started = Open();
        var session = started.Session;
        HiddenSpawnSessionTests.Settle(session, started.Result);
        var bowie = session.Current.Selection!.Actor;
        for (int step = 0; step < 2; step++)
            FinishMovement(session, Accept(session, new Move(ExplorationDirection.North)));
        for (int step = 0; step < 2; step++)
            FinishMovement(session, Accept(session, new Move(ExplorationDirection.East)));
        HiddenSpawnSessionTests.Settle(session, Stay(session));
        var events = HiddenSpawnSessionTests.Settle(session, Stay(session)).Observations.ToList();
        var dragon = session.Current.Battle.Definition.Initialization!.SourceCombatants[147];
        int message = events.FindIndex(e => e.Actor == dragon && e.Kind == "scene-step-completed" && e.Detail == "ActionMessage");
        int strike = events.FindIndex(e => e.Actor == dragon && e.Target == bowie && e.Kind == "physical-first");
        int hp = events.FindIndex(e => e.Actor == bowie && e.Kind == "hp" && e.Before == 220 && e.After == 215);
        int result = events.FindIndex(e => e.Actor == dragon && e.Kind == "scene-step-completed" && e.Detail == "ResultMessage");
        int end = events.FindIndex(e => e.Actor == dragon && e.Kind == "scene-ended");
        Assert.True(message >= 0 && message < strike && strike < hp && hp < result && result < end);
        Assert.DoesNotContain(true, session.Current.Battle.Regions!.Flags);
        Assert.Equal(new MapPosition(17, 33), session.Current.Battle.GetActor(bowie).Position);
        Assert.Equal(bowie, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle, Opening)]
    public void EnteringTheFirstRegionAnimatesTheBoardAndReturnsPlayerControl()
    {
        var started = Open();
        var session = started.Session;
        HiddenSpawnSessionTests.Settle(session, started.Result);
        for (int i = 0; i < 3; i++)
            FinishMovement(session, Accept(session, new Move(ExplorationDirection.North)));
        Accept(session, new Confirm());
        Accept(session, new ChooseAction(SessionAction.Stay));
        Accept(session, new Confirm());
        MitulaReturnTests.Complete(session, until: s => s.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.CameraWait });
        CheckRegion(session, session.Definition.BattleStory!.Programs["rbcs-battle40-1"], 1);
    }

    internal static void CheckRegion(GameSession session, StoryProgram program, int index)
    {
        var camera = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Assert.Equal(PresentationCueKind.CameraWait, camera.Cue.Kind);
        Assert.Equal(48, (int)session.Current.BattleRound!.CameraSpeed!);
        Assert.Equal(index == 1 ? new MapPosition(10, 17) : new(13, 8), session.Current.Story.CameraTarget);
        Assert.Contains(386 + index, session.Current.Story.Flags);
        if (index == 1) Assert.DoesNotContain(388, session.Current.Story.Flags);
        var before = session.Current.Battle.Layout!;
        var map = session.Definition.Exploration?.Maps[new("map-54")] ?? session.Definition.Battlefield!.Map;
        var loadFlags = session.Current.Story.Flags.Where(f => f != 386 + index).ToArray();
        Assert.Equal(FieldLayout.Load(map, loadFlags).Words, before.Words);
        var copies = program.Instructions.OfType<CopyMapLayout>().Select(op => op.Copy).ToArray();
        Assert.Equal(index == 1 ? 25 : 21, copies.Length);
        Assert.Equal(index == 1 ? (15, 21) : (19, 10), (copies[0].DestinationX, copies[0].DestinationY));
        Assert.Equal(index == 1 ? (19, 22) : (13, 14), (copies[^1].DestinationX, copies[^1].DestinationY));
        Assert.Equal(copies.Length - 1, program.Instructions.OfType<WaitProgramTicks>().Count());
        Assert.EndsWith($"/cs_regiontriggered_{index}.asm:rbcs_battle40_{index}", program.Source);
        Accept(session, new CompletePresentation(camera.Token, camera.Cue.Kind));
        var prefix = Assert.IsType<TickWait>(session.Current.Story.Wait);
        Assert.Equal(5, prefix.Remaining);
        var expected = before;
        foreach (var copy in copies)
        {
            Assert.Equal((11, 11, 1, 1), (copy.SourceX, copy.SourceY, copy.Width, copy.Height));
            expected = expected.ApplyBlockCopy(copy);
            if (copy == copies[0]) Assert.Equal(expected.Words, session.Current.Battle.Layout!.Words);
        }
        MitulaReturnTests.Complete(session, until: s => s.Selection?.Stage == BattleSelectionStage.Movement);
        Assert.Equal(expected.Words, session.Current.Battle.Layout!.Words);
        Assert.Null(session.Current.Story.CameraTarget);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle, Opening)]
    public void SilencedOddEyeCastsAtRangeThreeAndHitsBothAlliesAtZeroMp()
    {
        var original = Open().Session.Current.Battle.Definition;
        var caster = original.Deployments.Single(d => d.ProcessingOrder == 128) with { Position = new(7, 2) };
        var spell = original.AttackSpells[new("oddeye", 1)];
        Assert.Equal((0, 20, 1, 3, 1, AttackSpellElement.Lightning, (byte?)31), ((int)spell.MpCost, (int)spell.Power,
            (int)spell.MinimumRange, (int)spell.MaximumRange, (int)spell.Radius, spell.Element, spell.SourceAnimationSelector));

        var yard = Document("enemy-spells");
        yard["actors"]![0]!["maxHp"] = 200;
        yard["start"]!["actors"]![0]!["hp"] = 200;
        var read = Assert.IsType<ScenarioReadAccepted>(Reader(yard).Read());
        var court = Assert.Single(read.Definition.Encounters.Values);
        var scout = court.Deployments.Single(d => d.Faction == BattleFaction.Ally);
        ActorRef wingId = new("wing");
        var wing = scout with { Definition = new(wingId, scout.Definition.ClassRule, 5, 200, 0, 10, 5, 20, false,
            2, [], scout.Definition.Physical, resistance: 2 << (int)AttackSpellElement.Lightning),
            ProcessingOrder = 1, Position = new(1, 2) };
        var slots = new Dictionary<int, ActorRef> { [0] = scout.Actor, [1] = wingId, [128] = caster.Actor };
        var encounter = new BattleDefinition(court.Encounter, court.Map, court.Width, court.Height, court.Terrain,
            [scout, wing, caster], [], court.Rewards, new([new(2, [new(0, 0), new(0, 8), new(8, 8), new(8, 0)])],
                BattleRegionProgram.None, aiPoints: [caster.Position], sourceCombatants: slots, enemyCount: 1), attackSpells: [spell]);
        var ally = read.Start.Actors.Single(a => a.Actor == scout.Actor);
        var start = new BattleStartInput(court.Encounter, [ally, ally with { Actor = wingId },
            new(caster.Actor, caster.Definition.MaxHp, 0, 0, 0, 0, 0x300, null,
                ActivationWord: caster.Initialization!.EnemyBaseAiWord, Initialized: true)],
            read.Start.MainSeed, read.Start.ThinkingSeed, read.Start.Gold);
        var opened = GameSession.Start(new ScenarioDefinition("odd-eye-yard", [encounter]), start);
        Assert.True(opened is SessionStarted, opened.ToString());
        var session = Assert.IsType<SessionStarted>(opened).Session;
        Assert.Equal(scout.Actor, session.Current.Selection!.Actor);
        var result = FinishMovement(session, Stay(session));
        var cast = Assert.IsType<BattleSceneState>(session.Current.BattleScene);
        Assert.Equal(caster.Actor, cast.Actor);
        Assert.Equal(spell, cast.AttackSpell);
        Assert.Equal((byte?)31, cast.AttackAnimationSelector);
        var chosen = Assert.Single(result.Observations, e => e.Kind == "ai-spell-target");
        Assert.Equal(wingId, chosen.Target);
        var center = session.Current.Battle.GetActor(wingId).Position!;
        Assert.Equal(3, Math.Abs(center.X - cast.Action.Destination.X) + Math.Abs(center.Y - cast.Action.Destination.Y));
        Assert.Equal(new[] { scout.Actor, wingId }, cast.AttackTargets);
        Assert.Equal(0x300, session.Current.Battle.GetActor(caster.Actor).Status);
        var rolls = result.Observations.Where(e => e.Kind == "rng-spell-critical").ToArray();
        Assert.Equal(2, rolls.Length);
        Assert.All(rolls, r => Assert.Equal((ushort?)8, r.RandomRange));
        var hits = new Dictionary<ActorRef, int>();
        while (hits.Count < 2)
        {
            var scene = Assert.IsType<BattleSceneState>(session.Current.BattleScene);
            if (scene.Phase == BattleScenePhase.ResultMessage)
            {
                Assert.True(scene.RequiresAcknowledgement);
                var target = scene.Target!.Value;
                hits.Add(target, scene.Amount);
                Assert.Equal(200 - scene.Amount, session.Current.Battle.GetActor(target).Hp);
            }
            result = Accept(session, AttackSpellSessionTests.Next(session.Current));
        }
        Assert.Equal((25, 12), (hits[scout.Actor], hits[wingId]));
        Assert.Equal(0, session.Current.Battle.GetActor(caster.Actor).Mp);
        HiddenSpawnSessionTests.Settle(session, result);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }
}
