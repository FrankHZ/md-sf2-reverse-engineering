using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class EnemyFlameTwoTests
{
    private static readonly ActorRef Caster = EnemySpellDecisionTests.Mage;
    private static readonly ActorRef Target = EnemySpellDecisionTests.Scout;

    private static GameSession StartEncounter(bool silenced, ushort resistance)
    {
        var yard = Document("enemy-spells");
        yard["encounters"]![0]!["placements"]![1]!["x"] = 4;
        yard["actors"]![0]!["resistance"] = resistance;
        yard["start"]!["mainSeed"] = 0x00081234;
        yard["start"]!["actors"]![1]!["status"] = silenced ? "silence3" : "none";
        yard["start"]!["actors"]![1]!["mp"] = 0;
        var read = Assert.IsType<ScenarioReadAccepted>(Reader(yard).Read());
        var arena = Assert.Single(read.Definition.Encounters.Values);

        // Authored terrain, Sentry orders and vitals. Bind the two source spell rows
        // before starting the session so its learned action carries the actual selector.
        var source = new PrivateBattleDefinitions(null!, [], [], [],
            [new(44, 17, "FLAME", "Flame", "FLAME", 1, 0, "FLAME_BREATH", "TYPE_ATTACK", 1, 1, 0, 16),
             new(45, 17, "FLAME", "Flame", "FLAME|LV2", 2, 0, "FLAME_BREATH|VARIATION2", "TYPE_ATTACK", 1, 1, 0, 24)],
            [], []);
        var spells = PrivateAttackSpellBindings.Spells(source).ToArray();
        var caster = new BattleActorDefinition(Caster, BattleClassRule.Ordinary, 35, 62, 0, 84, 49, 50, false, 6,
            [new("flame", 1), new("flame", 2)], new(PhysicalCriticalRule.OneIn32WithFrequentDoubleAndCounter, false, false, 7),
            BattleMover.Stealth, new([127, 127, 127, 127], [81, 63, 63, 63]), enhancedSpellPower: true);
        var encounter = new BattleDefinition(arena.Encounter, arena.Map, arena.Width, arena.Height, arena.Terrain,
            arena.Deployments.Select(row => row.Actor == Caster ? row with { Definition = caster } : row),
            arena.Spells.Values, arena.Rewards, arena.Initialization, attackSpells: spells);
        var scenario = new ScenarioDefinition(read.Definition.Package, [encounter]);
        return Assert.IsType<SessionStarted>(GameSession.Start(scenario, read.Start)).Session;
    }

    [Theory]
    [InlineData(false, 0, 26)]
    [InlineData(true, 2 << 6, 14)]
    public void LearnedFlameTwoDamagesOneOpponentAndReturnsControl(bool silenced, ushort fireResistance, int expectedDamage)
    {
        var session = StartEncounter(silenced, fireResistance);
        Assert.Equal(Target, session.Current.Selection!.Actor);
        var hp = session.Current.Battle.GetActor(Target).Hp;
        var result = FinishMovement(session, Stay(session));
        var cast = Assert.IsType<BattleSceneState>(session.Current.BattleScene);
        Assert.Equal(Caster, cast.Actor);
        Assert.Equal(Target, Assert.Single(cast.AttackTargets));
        Assert.Equal("attack-spell", cast.ActionKind);
        Assert.Equal(new SpellRef("flame", 2), cast.AttackSpell!.Spell);
        Assert.Equal<byte?>(44, cast.AttackAnimationSelector);
        Assert.True(cast.IsFlameBreath);
        Assert.False(cast.IsMonsterBreath);
        Assert.Contains(result.Observations, e => e.Kind == "rng-ai-attack-category" && e.Actor == Caster);
        Assert.DoesNotContain(cast.Action.ConstructionEffects, e => e.Kind == "rng-kiwi-conversion");
        foreach (var phase in new[] { BattleScenePhase.Initialize, BattleScenePhase.ActionMessage, BattleScenePhase.SpellCost,
            BattleScenePhase.ActionAnimation, BattleScenePhase.Reaction, BattleScenePhase.ResultMessage })
        {
            var scene = session.Current.BattleScene!;
            Assert.Equal(phase, scene.Phase);
            Assert.False(session.Current.HasBattleControl);
            Assert.Equal(silenced ? 0x300 : 0, session.Current.Battle.GetActor(Caster).Status);
            Assert.Equal(0, session.Current.Battle.GetActor(Caster).Mp);
            result = phase is BattleScenePhase.ActionMessage or BattleScenePhase.ResultMessage
                ? Accept(session, new Acknowledge(scene.Token))
                : Accept(session, new CompletePresentation(scene.Token, scene.CompletionKind));
        }
        var damage = hp - session.Current.Battle.GetActor(Target).Hp;
        // Power 24 becomes 30 for an enhanced caster. Major fire resistance halves it before variance.
        Assert.False(cast.Critical);
        Assert.Equal(expectedDamage, damage);
        Assert.Equal(damage, cast.Amount);
        FinishBattleScenes(session, result);
        Assert.True(session.Current.HasBattleControl);
        Assert.Equal(Target, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
    }
}
