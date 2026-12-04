using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class EnemyDemonBreathTests
{
    private static readonly ActorRef Mage = new("mage"), Scout = new("scout"), Edge = new("cleric"), Outside = new("wounded");

    private static GameSession EnemyTurn(byte rank, byte packed)
    {
        var yard = Document("enemy-spells");
        var encounter = yard["encounters"]![0]!;
        var placements = encounter["placements"]!;
        var starts = yard["start"]!["actors"]!;
        // Only Scout is in casting range after a one-tile move. The second ally is on the area boundary.
        placements[1]!["x"] = 4 + rank;
        starts[1]!["mp"] = 0;
        starts[1]!["status"] = rank == 2 ? "silence3" : "none";
        encounter["initialization"]!["enemyCount"] = 1;
        for (int i = 2; i <= 3; i++)
        {
            var ally = placements[i]!;
            ally["x"] = i == 2 ? 2 - rank : 2;
            ally["y"] = i == 2 ? 2 : 3 + rank;
            ally["faction"] = "ally";
            ally["control"] = "player";
            ally["aiStrategy"] = null;
            ally["processingOrder"] = i - 1;
            ally["initialization"]!["baseAiWord"] = null;
            starts[i]!["initialization"]!["activationWord"] = 0;
            encounter["initialization"]!["sourceCombatants"]![i]!["slot"] = i - 1;
            yard["actors"]![i]!["maxHp"] = 60;
            starts[i]!["hp"] = 60;
        }
        yard["actors"]![2]!["resistance"] = 2 << 8;
        var read = Assert.IsType<ScenarioReadAccepted>(Reader(yard).Read());
        var arena = Assert.Single(read.Definition.Encounters.Values);

        var source = new PrivateBattleDefinitions(null!, [], [], [],
            [new(50, 19, "DEMON", "DEMON", "DEMON", 1, 0, "DEMON_BREATH", "TYPE_ATTACK", 1, 2, 1, 34),
             new(51, 19, "DEMON", "DEMON", "DEMON|LV2", 2, 0, "DEMON_BREATH|VARIATION2", "TYPE_ATTACK", 1, 3, 2, 38)],
            [], []);
        var spells = PrivateAttackSpellBindings.Spells(source).ToArray();
        var mage = arena.Deployments.Single(unit => unit.Actor == Mage).Definition;
        var caster = new BattleActorDefinition(Mage, mage.ClassRule, mage.Level, mage.MaxHp, mage.MaxMp,
            mage.Attack, mage.Defense, mage.Agility, false, 1, spells.Where(s => s.Spell.Level <= rank).Select(s => s.Spell),
            mage.Physical, mage.Mover, new([127, 127, 127, 127], [packed, 63, 63, 63]), enhancedSpellPower: true);
        var battle = new BattleDefinition(arena.Encounter, arena.Map, arena.Width, arena.Height, arena.Terrain,
            arena.Deployments.Select(row => row.Actor == Mage ? row with { Definition = caster } : row),
            arena.Spells.Values, arena.Rewards, arena.Initialization, attackSpells: spells);
        return Assert.IsType<SessionStarted>(GameSession.Start(new ScenarioDefinition(read.Definition.Package, [battle]), read.Start)).Session;
    }

    [Theory]
    [InlineData(1, 19, 11, 41, 20)]
    [InlineData(2, 83, 43, 46, 22)]
    public void LearnedAreaBreathReturnsControlAfterBothResults(byte rank, byte packed, byte selector, int centerDamage, int edgeDamage)
    {
        var session = EnemyTurn(rank, packed);
        Assert.Equal(Scout, session.Current.Selection!.Actor);
        var step = FinishMovement(session, Stay(session));
        Assert.Contains(step.Observations, e => e.Kind == "ai-spell-target" && e.Actor == Mage && e.Target == Scout);
        var cast = Assert.IsType<BattleSceneState>(session.Current.BattleScene);
        Assert.Equal(new MapPosition(3 + rank, 2), cast.Action.Destination);
        Assert.Equal(new MapPosition(2, 2), session.Current.Battle.GetActor(Scout).Position);
        Assert.Equal(new SpellRef("demon", rank), cast.AttackSpell!.Spell);
        Assert.Equal(selector, cast.AttackAnimationSelector);
        Assert.Equal(new[] { Scout, Edge }, cast.AttackTargets);
        Assert.All(cast.Action.Reactions, hit => Assert.False(hit.Critical));
        var draws = cast.Action.ConstructionEffects;
        Assert.Equal(new[] { Scout, Scout, Edge, Edge }, draws.Select(d => d.Target!.Value));
        Assert.All(draws, d => Assert.Equal("rng-spell-variance", d.Kind));

        List<ActorRef> results = [];
        int announcements = 0;
        while (session.Current.BattleScene is { AttackSpell: not null } scene)
        {
            Assert.False(session.Current.HasBattleControl);
            Assert.Equal(0, session.Current.Battle.GetActor(Mage).Mp);
            Assert.Equal(rank == 2 ? 0x300 : 0, session.Current.Battle.GetActor(Mage).Status);
            if (scene.Phase == BattleScenePhase.ActionMessage) announcements++;
            if (scene.Phase == BattleScenePhase.ResultMessage)
            {
                var target = scene.Target!.Value;
                results.Add(target);
                Assert.Equal(target == Scout ? centerDamage : edgeDamage, scene.Amount);
                Assert.Equal(60 - scene.Amount, session.Current.Battle.GetActor(target).Hp);
                Assert.True(scene.RequiresAcknowledgement);
            }
            step = Accept(session, scene.RequiresAcknowledgement ? new Acknowledge(scene.Token) :
                new CompletePresentation(scene.Token, scene.CompletionKind));
        }
        Assert.Equal(1, announcements);
        Assert.Equal(new[] { Scout, Edge }, results);
        Assert.Equal(60, session.Current.Battle.GetActor(Outside).Hp);
        FinishBattleScenes(session, step);
        Assert.True(session.Current.HasBattleControl);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [Fact]
    public void RockOnlyBreathTransfersHerbBeforeDetonationAndAwardsTheCaster()
    {
        var fuse = new ActorRef("fuse");
        var session = Start("burst-rock", yard =>
        {
            var breath = yard["spells"]![0]!;
            breath["id"] = "demon";
            breath["mpCost"] = 0;
            breath["effect"]!["element"] = "neutral";
            breath["effect"]!["power"] = 34;
            breath["effect"]!["radius"] = 1;
            yard["actors"]![0]!["spells"]![0]!["id"] = "demon";
            yard["actors"]![1]!["agility"] = 1;
            yard["encounters"]![0]!["placements"]![2]!["y"] = 10;
        });
        Accept(session, new Confirm());
        Accept(session, new SelectSpell(new("demon", 1)));
        Accept(session, new SelectTarget(fuse));
        uint seed = session.Current.Battle.MainSeed;
        var step = Accept(session, new Confirm());
        var action = session.Current.BattleScene!.Action;
        var hit = Assert.Single(action.Reactions);
        Assert.Equal(fuse, hit.Target);
        Assert.Equal(34, hit.Amount);
        Assert.False(hit.Critical);
        Assert.DoesNotContain(action.ConstructionEffects, e => e.Kind.StartsWith("rng-spell-"));
        var firstDraw = action.ConstructionEffects.First(e => e.RandomRange.HasValue);
        Assert.Equal("rng-burst-variance", firstDraw.Kind);
        Assert.Equal((long)seed, firstDraw.Before);
        Assert.Contains(action.ConstructionEffects.TakeWhile(e => e != firstDraw), e => e.Kind == "item-received");
        var completed = FinishBattleScenes(session, step);
        var battle = session.Current.Battle;
        Assert.Equal(new[] { fuse, new ActorRef("east"), new ActorRef("far") }, action.Explosions.Select(pass => pass.Actor));
        Assert.Equal(0, battle.GetActor(Mage).SourceLoadout!.Items[0]);
        Assert.Contains((byte)1, battle.ItemCustody!.OnceFlags);
        Assert.Equal(77u, battle.Gold);
        Assert.True(battle.GetActor(Mage).Exp > 0);
        Assert.Single(completed.Observations, e => e.Kind == "exp" && e.Actor == Mage);
        Assert.Equal(Mage, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }
}
