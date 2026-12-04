using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class EnemyFlameThreeTests
{
    private static readonly ActorRef Caster = EnemySpellDecisionTests.Mage;
    private static readonly ActorRef Target = EnemySpellDecisionTests.Scout;

    private static GameSession StartEncounter(bool silenced, ushort fireResistance)
    {
        var yard = Document("enemy-spells");
        yard["actors"]![0]!["resistance"] = fireResistance;
        yard["actors"]![1]!["maxHp"] = 89;
        yard["start"]!["actors"]![1]!["hp"] = 89;
        yard["start"]!["actors"]![1]!["mp"] = 0;
        yard["start"]!["actors"]![1]!["status"] = silenced ? "silence3" : "none";
        yard["start"]!["mainSeed"] = 0x00081234;
        yard["encounters"]![0]!["placements"]![1]!["x"] = 4;
        var read = Assert.IsType<ScenarioReadAccepted>(Reader(yard).Read());
        var arena = Assert.Single(read.Definition.Encounters.Values);

        // Source spell rows 44–46 and species 54's learned book on the authored yard's AI orders.
        var source = new PrivateBattleDefinitions(null!, [], [], [],
            [new(44, 17, "FLAME", "Flame", "FLAME", 1, 0, "FLAME_BREATH", "TYPE_ATTACK", 1, 1, 0, 16),
             new(45, 17, "FLAME", "Flame", "FLAME|LV2", 2, 0, "FLAME_BREATH|VARIATION2", "TYPE_ATTACK", 1, 1, 0, 24),
             new(46, 17, "FLAME", "Flame", "FLAME|LV3", 3, 0, "FLAME_BREATH|VARIATION3", "TYPE_ATTACK", 1, 1, 0, 34)],
            [], []);
        var spells = PrivateAttackSpellBindings.Spells(source).ToArray();
        var griffin = new BattleActorDefinition(Caster, BattleClassRule.Ordinary, 42, 89, 0, 96, 47, 59, false, 7,
            [new("flame", 1), new("flame", 2), new("flame", 3)], new(PhysicalCriticalRule.Ninja, false, false, 1120),
            BattleMover.Flying, new([127, 127, 127, 127], [145, 63, 63, 63]), resistance: 0xC0B3, enhancedSpellPower: true);
        var encounter = new BattleDefinition(arena.Encounter, arena.Map, arena.Width, arena.Height, arena.Terrain,
            arena.Deployments.Select(row => row.Actor == Caster ? row with { Definition = griffin } : row),
            arena.Spells.Values, arena.Rewards, arena.Initialization, attackSpells: spells);
        var scenario = new ScenarioDefinition(read.Definition.Package, [encounter]);
        return Assert.IsType<SessionStarted>(GameSession.Start(scenario, read.Start)).Session;
    }

    [Theory]
    [InlineData(false, 0, 35)]
    [InlineData(true, 2 << 6, 18)]
    public void OrdinaryEnemyCastsLearnedFlameThreeAndReturnsPlayerInput(bool silenced, ushort fireResistance, int damage)
    {
        var session = StartEncounter(silenced, fireResistance);
        var target = session.Current.Battle.GetActor(Target);
        var result = FinishMovement(session, Stay(session));
        var cast = Assert.IsType<BattleSceneState>(session.Current.BattleScene);
        Assert.Contains(result.Observations, e => e.Kind == "ai-spell-target" && e.Actor == Caster && e.Target == Target);
        Assert.Equal(Caster, cast.Actor);
        Assert.Equal(Target, Assert.Single(cast.AttackTargets));
        var origin = cast.Action.Destination;
        Assert.Equal(1, Math.Abs(origin.X - target.Position!.X) + Math.Abs(origin.Y - target.Position.Y));
        Assert.Equal(new SpellRef("flame", 3), cast.AttackSpell!.Spell);
        Assert.Equal<byte?>(76, cast.AttackAnimationSelector);
        Assert.True(cast.IsFlameBreath);
        Assert.False(cast.IsMonsterBreath);
        Assert.False(cast.Critical);
        Assert.Equal("attack-spell", cast.ActionKind);
        Assert.Contains(cast.Action.ConstructionEffects, e => e.Kind == "rng-spell-critical" && e.RandomRange == 16);
        Assert.DoesNotContain(cast.Action.ConstructionEffects, e => e.Kind == "rng-kiwi-conversion");

        foreach (var phase in new[] { BattleScenePhase.Initialize, BattleScenePhase.ActionMessage, BattleScenePhase.SpellCost,
            BattleScenePhase.ActionAnimation, BattleScenePhase.Reaction, BattleScenePhase.ResultMessage })
        {
            var scene = session.Current.BattleScene!;
            Assert.Equal(phase, scene.Phase);
            Assert.False(session.Current.HasBattleControl);
            Assert.Equal(silenced ? 0x300 : 0, session.Current.Battle.GetActor(Caster).Status);
            Assert.Equal(0, session.Current.Battle.GetActor(Caster).Mp);
            if (phase == BattleScenePhase.ActionAnimation)
            {
                Assert.Equal(Caster, scene.DisplayedEnemy);
                Assert.Equal(Target, scene.DisplayedAlly);
            }
            if (phase == BattleScenePhase.ResultMessage)
            {
                Assert.Equal(damage, scene.Amount);
                Assert.Equal(target.Hp - damage, session.Current.Battle.GetActor(Target).Hp);
            }
            result = phase is BattleScenePhase.ActionMessage or BattleScenePhase.ResultMessage
                ? Accept(session, new Acknowledge(scene.Token))
                : Accept(session, new CompletePresentation(scene.Token, scene.CompletionKind));
        }
        FinishBattleScenes(session, result);
        Assert.True(session.Current.HasBattleControl);
        Assert.Equal(Target, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }
}
