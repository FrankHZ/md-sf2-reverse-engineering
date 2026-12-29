using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.SilenceSpellTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class SupportSpellAttackTests
{
    private static readonly SpellRef Heal = new("heal", 1), Attack = new("attack", 1);

    private static GameSession LearnAttack(byte initialMp)
    {
        var doc = Document("silence-watch");
        doc["encounters"]![0]!["placements"]![1]!["y"] = 5;
        doc["encounters"]![0]!["placements"]![2]!["aiStrategy"] = "stay";
        var read = Assert.IsType<ScenarioReadAccepted>(Reader(doc).Read());
        var yard = Assert.Single(read.Definition.Encounters.Values);
        var source = new PrivateBattleDefinitions(null!, [], [], [],
            [new(16, 5, "ATTACK", "Attack", "ATTACK", 1, 7, "BUFF1",
                "TYPE_SUPPORT|TARGET_TEAMMATES|AFFECTEDBYSILENCE", 1, 3, 0, 15)], [], []);

        // Keep only the HEAL needed to cross the VICR threshold and the new spell.
        var growth = new BattleGrowthDefinition(19, 0, Enumerable.Repeat(new StatGrowth(0, 0, []), 5).ToArray(),
            [new(1, 0), new(49, 5)], new Dictionary<byte, SpellRef> { [0] = Heal, [5] = Attack });
        var vicar = new BattleActorDefinition(Mage, BattleClassRule.Vicar, 28, 30, 20, 10, 5, 100, false, 2, [Heal],
            yard.Deployments.Single(d => d.Actor == Mage).Definition.Physical! with { Promoted = true },
            sourceLoadout: new([127, 127, 127, 127], [0, 63, 63, 63]), growth: growth);
        var battle = new BattleDefinition(yard.Encounter, yard.Map, yard.Width, yard.Height, yard.Terrain,
            yard.Deployments.Select(d => d.Actor == Mage ? d with { Definition = vicar } : d),
            yard.Spells.Values, yard.Rewards, yard.Initialization,
            supportSpells: yard.SupportSpells.Values.Concat(PrivateSupportSpellBindings.Spells(source)));
        var start = read.Start.WithResources(read.Start.Actors.Select(a => a.Actor == Mage
            ? a with { Hp = 10, Mp = initialMp, Exp = 99 } : a), read.Start.Gold);
        var session = Assert.IsType<SessionStarted>(GameSession.Start(new ScenarioDefinition(read.Definition.Package, [battle]), start)).Session;
        Assert.Equal(Heal, Assert.Single(session.QueryBattleChoices().Spells).Spell);
        Accept(session, new Confirm());
        Accept(session, new SelectSpell(Heal));
        Accept(session, new SelectTarget(Mage));
        FinishBattleScenes(session, Accept(session, new Confirm()));
        var grown = session.Current.Battle.GetActor(Mage);
        Assert.Equal(29, grown.Level);
        Assert.Equal(5, grown.SourceLoadout!.Spells[1]);
        Assert.Equal(initialMp - 3, grown.Mp);
        Assert.Equal(Priest, session.Current.Selection!.Actor);
        FinishBattleScenes(session, Stay(session));
        Assert.Equal(Mage, session.Current.Selection!.Actor);
        return session;
    }

    [Fact]
    public void LearnedAttackRejectsSixMpWithoutLosingTheHealingChoice()
    {
        var session = LearnAttack(9);
        var offer = Assert.Single(session.QueryBattleChoices().Spells, s => s.Spell == Attack);
        Assert.False(offer.Enabled);
        Assert.Equal("insufficient-mp", offer.Reason!.Code);
        Accept(session, new Confirm());
        var before = session.Current;
        Assert.Equal("insufficient-mp", Send(session, new SelectSpell(Attack)).Failure!.Code);
        Assert.Same(before, session.Current);
        Accept(session, new SelectSpell(Heal));
    }

    [Fact]
    public void LearnedAttackPaysOnceForOneOtherAllyAndExpiresOnTheirThirdTurn()
    {
        var session = LearnAttack(10);
        var before = session.Current.Battle;
        var offer = Assert.Single(session.QueryBattleChoices().Spells, s => s.Spell == Attack);
        Assert.True(offer.Enabled);
        Assert.True(offer.Description is { Effect: SpellEffect.RaiseAttack, Target: SpellTarget.Ally,
            MpCost: 7, MinimumRange: 1, MaximumRange: 3, Radius: 0 });
        Assert.Equal(Priest, Assert.Single(offer.Targets, t => t.Enabled).Actor);
        Accept(session, new Confirm());
        Accept(session, new SelectSpell(Attack));
        Assert.Equal("target-range", Send(session, new SelectTarget(Mage)).Failure!.Code);
        Assert.Equal("support-spell-target", Send(session, new SelectTarget(Smoke)).Failure!.Code);
        Accept(session, new SelectTarget(Priest));
        Accept(session, new Cancel());
        Assert.Same(before, session.Current.Battle);

        Accept(session, new Confirm());
        Accept(session, new SelectSpell(Attack));
        Accept(session, new SelectTarget(Priest));
        var cast = Accept(session, new Confirm());
        var scene = Assert.IsType<BattleSceneState>(session.Current.BattleScene);
        Assert.True(scene.RaisesAttack);
        Assert.Null(scene.Action.EquipmentUse);
        Assert.Equal("support-spell", Assert.Single(scene.Action.Reactions).Action);
        var result = FinishBattleScenes(session, cast);
        Assert.Single(result.Observations, e => e.Kind == "mp" && e.Actor == Mage && e.Before == 7 && e.After == 0);
        var caster = session.Current.Battle.GetActor(Mage);
        Assert.Equal(0, caster.Mp);
        Assert.Equal(before.GetActor(Mage).SourceLoadout, caster.SourceLoadout);
        Assert.InRange(caster.Exp!.Value - before.GetActor(Mage).Exp!.Value, 4, 6);

        foreach (var (word, attack) in new[] { (0xC000, 13), (0x8000, 12), (0x4000, 11) })
        {
            Assert.Equal(Priest, session.Current.Selection!.Actor);
            var target = session.Current.Battle.GetActor(Priest);
            Assert.Equal(word, target.Status);
            Assert.Equal(attack, target.Attack);
            FinishBattleScenes(session, Stay(session));
            Assert.Equal(Mage, session.Current.Selection!.Actor);
            if (word != 0x4000) FinishBattleScenes(session, Stay(session));
        }
        Assert.Equal(0, session.Current.Battle.GetActor(Priest).Status);
        Assert.Equal(10, session.Current.Battle.GetActor(Priest).Attack);
        Accept(session, new Confirm());
    }
}
