using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.EnemySpellDecisionTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle31RulesTests
{
    // Authored miniature: no ROM, campaign package, renderer, or private reader.
    private static EngineBattleState Freeze(byte mp, int distance = 3)
    {
        var document = Document("enemy-spells");
        var first = document["spells"]![0]!;
        first["id"] = "freeze"; first["mpCost"] = 3;
        first["effect"]!["element"] = "ice"; first["effect"]!["power"] = 10;
        document["actors"]![1]!["spells"]![0]!["id"] = "freeze";
        var ally = document["actors"]![0]!.DeepClone(); ally["id"] = "neighbor";
        document["actors"]!.AsArray().Add(ally);
        var state = document["start"]!["actors"]![0]!.DeepClone(); state["actor"] = "neighbor";
        document["start"]!["actors"]!.AsArray().Add(state);
        var placement = document["encounters"]![0]!["placements"]![0]!.DeepClone();
        placement["actor"] = "neighbor"; placement["processingOrder"] = 1; placement["y"] = 3;
        document["encounters"]![0]!["placements"]!.AsArray().Add(placement);
        document["encounters"]![0]!["initialization"]!["sourceCombatants"]!.AsArray()
            .Add(new JsonObject { ["slot"] = 1, ["actor"] = "neighbor" });
        foreach (var (rank, cost, power, range) in new[] { (2, 7, 12, 2), (3, 12, 18, 3) })
        {
            var spell = first.DeepClone();
            spell["level"] = rank; spell["mpCost"] = cost; spell["maximumRange"] = range;
            spell["effect"]!["power"] = power; spell["effect"]!["radius"] = 1;
            document["spells"]!.AsArray().Add(spell);
        }
        var admitted = Assert.IsType<ScenarioReadAccepted>(Reader(document).Read());
        var encounter = admitted.Definition.Encounters.Values.Single();
        var mage = encounter.Deployments.Single(row => row.Actor == Mage).Definition;
        var caster = new BattleActorDefinition(Mage, mage.ClassRule, mage.Level, mage.MaxHp, 42,
            mage.Attack, mage.Defense, mage.Agility, mage.ExtraRoundAction, 0,
            [new("freeze", 1), new("freeze", 2), new("freeze", 3)], mage.Physical, mage.Mover,
            new([127, 127, 127, 127], [0x8C, 63, 63, 63]));
        var battle = BattleTurnFlow.Start(encounter.WithDeployments(encounter.Deployments.Select(
            row => row.Actor == Mage ? row with { Definition = caster } : row)), admitted.Start);
        return battle.With(mainSeed: 0x07D00000, actors: battle.Actors.Select(a => a.Actor == Mage
            ? a.With(mp: mp, position: new(2 + distance, 2)) : a));
    }

    [Fact]
    public void PackedFreezeThreeSelectsRangeThreeAndCommitsAreaDamageAndMp()
    {
        var battle = Freeze(42);
        var spell = battle.Definition.AttackSpells[new("freeze", 3)];
        Assert.Equal((3, 1, 12), ((int)spell.MaximumRange, (int)spell.Radius, (int)spell.MpCost));
        var choice = Decide(battle, Mage);
        Assert.Equal(new BattleActionRef(BattleActionKind.AttackSpell, new("freeze", 3)), choice.ChosenAction);
        Assert.Equal(Scout, choice.Target);
        var prepared = BattleActionRules.Prepare(new Sf2AttackSpellAction(), choice.Battle, Mage,
            choice.Destination, choice.ChosenAction!.Value, Scout, RuleCompositions.Sf2().Progression);
        var paid = prepared.ApplySpellCost(prepared.Prepared);
        Assert.Equal((byte)30, paid.GetActor(Mage).Mp);
        var hit = Assert.Single(prepared.Reactions, r => r.Target == Scout && r.Kind == BattleReactionKind.Damage);
        Assert.True(hit.HpAfter < hit.HpBefore);
        Assert.Equal(hit.HpAfter, prepared.ApplyReaction(paid, hit).GetActor(Scout).Hp);
        Assert.Contains(prepared.Reactions, r => r.Target == new ActorRef("neighbor") && r.HpAfter < r.HpBefore);
        Assert.DoesNotContain(prepared.Reactions, r => r.Target == Cleric || r.Target == Wounded || r.Target == Mage);
    }

    [Theory]
    [InlineData(3, 1)]
    [InlineData(0, 0)]
    public void LowerMpFallsBackWithoutGrantingAnUnaffordableRank(byte mp, byte rank)
    {
        var choice = Decide(Freeze(mp, 2), Mage);
        if (rank == 0) Assert.NotEqual(BattleActionKind.AttackSpell, choice.ChosenAction?.Kind);
        else Assert.Equal(new BattleActionRef(BattleActionKind.AttackSpell, new("freeze", rank)), choice.ChosenAction);
        Assert.Equal(mp, choice.Battle.GetActor(Mage).Mp);
    }

    [Fact]
    public void EnemyFreezeRejectsMismatchedBooksAndUnsupportedGeometry()
    {
        var valid = Freeze(42).Definition.AttackSpells[new("freeze", 3)];
        valid.RequireSupported(enemy: true);
        var caster = Freeze(42).GetActor(Mage);
        Assert.True(BattleEquipment.OrdinaryAiLoadout(caster.Definition, caster.SourceLoadout, false, true));
        Assert.False(BattleEquipment.OrdinaryAiLoadout(caster.Definition,
            new([127, 127, 127, 127], [0xCC, 63, 63, 63]), false, true));
        foreach (var invalid in new[] { valid with { Spell = new("freeze", 5), Radius = 0 },
            valid with { Spell = new("freeze", 4), Radius = 1 },
            valid with { MaximumRange = 4 }, valid with { Radius = 2 } })
            Assert.Throws<BattleRuleException>(() => invalid.RequireSupported(enemy: true));
    }
}
