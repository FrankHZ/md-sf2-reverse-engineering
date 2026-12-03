using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

// A small authored battle consumes the real private-definition binding. It is not
// the Battle34 placement, terrain, scene asset bundle or private file admission.
public sealed class Battle34ContentTests
{
    private static readonly ActorRef Player = new("ally-0"), Enemy = new("enemy-0");
    private const string Ordinary = "CRITICAL125_1IN16|DOUBLE_1IN32|COUNTER_1IN32";
    private const string Cameela = "CRITICAL125_1IN4|DOUBLE_1IN4|COUNTER_1IN4";

    private static ScenarioReadAccepted Authored(bool extraTurn = true, bool armed = true)
    {
        var source = new EncounterSource("authored", "authored", "authored", "authored");
        var range = new EncounterRange(0, 1, 1);
        var behavior = new EncounterBehavior("NONE", 15, "NONE", 15, 0, "STARTING");
        var encounter = new BattleEncounterDefinition(source, source, new(7, "AUTHORED_PROFILE"),
            range, new(1, 0, 0, 8, 8, 255, 255), new("NONE", false, false),
            [new(0, EncounterEntityKind.Ally, "HERO", new(2, 2), "ATTACKER1", "NOTHING", behavior),
             new(1, EncounterEntityKind.Enemy, "CAMEELA", new(3, 2), "ATTACKER1", "NOTHING", behavior)],
            [], [], range, "", "", Enumerable.Repeat((byte)2, 2304), new Dictionary<byte, int> { [2] = 2304 });
        SourceEnemyItem Item(string code, bool equipped = false) => new(code, code, equipped);
        var enemy = new SourceEnemyDefinition(92, "CAMEELA", "Authored opponent", "Authored opponent", 0, [], 0,
            "REGULAR", 2, 500, 0, 20, 10, extraTurn ? (byte)186 : (byte)58, 3, "0", Cameela,
            [Item(armed ? "IRON_BALL" : "NOTHING", armed), Item("NOTHING"), Item("NOTHING"), Item("NOTHING")],
            Enumerable.Repeat(new SourceEnemySpell("NOTHING", "NOTHING", 1), 4).ToArray(),
            "NONE", "REGULAR", "PRIORITYMOD_1");
        // Equipment strength, geometry and actor resources are authored. Only the
        // named prowess tuple, AGI high bit and cursed equipped identity are reused.
        var definitions = new PrivateBattleDefinitions(encounter, [source],
            [new(0, "SDMN", "Authored class", 4, "0", "REGULAR", Ordinary)],
            [new(127, "NOTHING", "", "", "NONE", [], 0, 0, 0, "NONE", "NOTHING", "NOTHING", 1, []),
             new(102, "IRON_BALL", "Authored weapon", "Authored weapon", "NONE", [], 1, 1, 1,
                 "WEAPON|CURSED", "NOTHING", "NOTHING", 1, [new("INCREASE_ATT", 5)])],
            [], [enemy], [new(92, 1, "authored", "authored", "authored", 0)]);
        var policy = new NewBattleStartPolicy("controlled", "engine behavior", "authored profile",
            0, true, true, true, false, false, 0);
        return PrivateBattleScenarioReader.Assemble(definitions, new(7, 0x03201234, 456, 0, policy,
            [new(0, 0, 1, 500, 500, 0, 0, 25, 10, 127, 4, 0,
                [127, 127, 127, 127], [63, 63, 63, 63], 0, 0, 0, 0)]));
    }

    private static GameSession StartProfile(bool extraTurn = true, bool armed = true)
    {
        var read = Authored(extraTurn, armed);
        return Assert.IsType<SessionStarted>(GameSession.Start(read.Definition, read.Start)).Session;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void QuarterCriticalUsesBoundProwessRegardlessOfAdditionalTurnRecord(bool extraTurn)
    {
        var session = StartProfile(extraTurn);
        var rule = session.Current.Battle.GetActor(Enemy).Definition.Physical!.Critical;
        var strike = PhysicalStrikeRules.Resolve(60, 20, 200, 256, 0x03200000, 32,
            rule.ChanceDenominator, rule.DamageBonusShift);
        Assert.True(strike.Critical); Assert.False(strike.Dodged);
        Assert.Equal(39, strike.Damage); Assert.Equal((ushort)161, strike.Hp);
        Assert.Equal(extraTurn ? 2 : 1, session.Current.Battle.TurnOrder.Count(turn => turn.Actor == Enemy));
        Assert.Equal(1, session.Current.Battle.TurnOrder.Count(turn => turn.Actor == Player));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EnemyAttackUsesQuarterDoubleRollAndWeaponWithoutAllyCurse(bool armed)
    {
        var session = StartProfile(armed: armed);
        var battle = session.Current.Battle;
        var enemy = battle.GetActor(Enemy);
        Assert.Equal(armed ? 30 : 25, enemy.Attack); // ordinary enemy refresh: floor(20*1.25), then weapon.
        Assert.Equal((ushort)0, enemy.Status);
        Assert.Equal(armed ? (ushort)(102 | 128) : (ushort)127, enemy.SourceLoadout!.Items[0]);
        var resolved = Sf2PhysicalAction.Resolve(battle, Enemy, enemy.Position!, Player);
        var twice = Assert.Single(resolved.Effects, effect => effect.Kind == "rng-double");
        Assert.Equal((ushort)4, twice.RandomRange);
        Assert.Contains(resolved.Effects, effect => effect.Kind == "rng-critical" && effect.RandomRange == 4);
        Assert.DoesNotContain(resolved.Effects, effect => effect.Kind.Contains("curse", StringComparison.Ordinal));
        Assert.True(resolved.Battle.GetActor(Player).Hp < battle.GetActor(Player).Hp);
        Assert.Equal(battle.Queue, resolved.Battle.Queue);
    }

    [Fact]
    public void OrdinaryPlayerAttackAndAiTurnsConsumeBoundCounterAndReturnControl()
    {
        var read = Authored();
        var started = Assert.IsType<SessionStarted>(GameSession.Start(read.Definition, read.Start));
        var session = started.Session;
        FinishBattleScenes(session, started.Result);
        Assert.Equal(Player, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Accept(session, new ChooseAction(SessionAction.PhysicalAttack));
        Accept(session, new SelectTarget(Enemy));
        var action = Accept(session, new Confirm());
        Assert.NotNull(session.Current.BattleScene);
        Assert.False(session.Current.HasBattleControl);
        Assert.Contains(ConstructionRolls(action), roll => roll.Kind == "rng-counter" && roll.RandomRange == 4);
        var completed = FinishBattleScenes(session, action);
        Assert.Contains(completed.Observations, observation => observation.Kind == "physical-first");
        Assert.Contains(completed.Observations, observation => observation.Kind == "action-committed");
        Assert.DoesNotContain(completed.Observations, observation => observation.Kind.Contains("curse", StringComparison.Ordinal));
        Assert.True(session.Current.HasBattleControl);
        Assert.Equal(Player, session.Current.Selection!.Actor);
        Assert.True(session.Current.Battle.GetActor(Player).Hp > 0);
        Assert.True(session.Current.Battle.GetActor(Enemy).Hp > 0);
        FinishBattleScenes(session, Stay(session));
        Assert.True(session.Current.HasBattleControl);
    }
}
