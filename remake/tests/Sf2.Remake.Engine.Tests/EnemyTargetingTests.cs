using System.Text.Json.Nodes;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Xunit;
using static Sf2.Remake.Domain.Battles.EnemyTargeting;
using static Sf2.Remake.Engine.Tests.EnemySpellDecisionTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class EnemyTargetingTests
{
    internal static EngineBattleState Routed(EngineBattleState b, EnemyTargeting choice = EnemyTargeting.Focused) =>
        new(b.Definition, b.Actors, b.MainSeed, b.ThinkingSeed, b.Round, b.Queue, b.Cursor, b.Gold,
            new("journey", "", "", 0, false, true, true, false, false, null)
            { Origin = BattleStartOrigin.NewGame, BeforeBattleRouted = true, EnemyTargeting = choice },
            b.Regions, b.FirstAlly, b.ItemCustody, b.DeathCredit, b.Visuals, b.Layout);

    private static EngineBattleState Duel(bool spell, int command = 6, int enemyTargetMaxHp = 12) => Battle(d =>
    {
        var actors = d["actors"]!;
        var start = d["start"]!["actors"]!;
        var encounter = d["encounters"]![0]!;
        var placements = encounter["placements"]!;
        foreach (int i in new[] { 0, 3 })
        {
            actors[i]!["maxHp"] = i == 0 ? 12 : enemyTargetMaxHp;
            actors[i]!["defense"] = 4;
            start[i]!["hp"] = i == 0 ? 12 : 4;
            placements[i]!["y"] = 3;
        }
        actors[3]!["classRule"] = "unpromoted-warrior";
        placements[0]!["x"] = 3;
        actors[1]!["attack"] = 8;
        start[1]!["mp"] = spell ? 2 : 0;
        placements[1]!["x"] = 4;
        placements[1]!["y"] = 3;
        placements[1]!["initialization"]!["commandset"] = command;
        placements[2]!["initialization"]!["primaryOrder"] = 255;
        var reserve = placements[3]!;
        reserve["x"] = 7;
        reserve["faction"] = "ally"; reserve["control"] = "player"; reserve["aiStrategy"] = null;
        reserve["processingOrder"] = 1; reserve["initialization"]!["baseAiWord"] = null;
        start[3]!["initialization"]!["activationWord"] = 0;
        encounter["initialization"]!["sourceCombatants"]![3]!["slot"] = 1;
    }).With(mainSeed: 0x10000000, thinkingSeed: 0x00EF5678);

    [Theory]
    [InlineData(false, 6)]
    [InlineData(true, 6)]
    [InlineData(true, 9)]
    public void SameAttackChoosesTheNearOrLethalTargetBeforeResolution(bool spell, int command)
    {
        var battle = Duel(spell, command);
        var normal = Decide(Routed(battle, EnemyTargeting.Normal), Mage);
        var focused = Decide(Routed(battle), Mage);
        Assert.Equal(Scout, normal.Target);
        Assert.Equal(new(4, 3), normal.Destination);
        Assert.Equal(Wounded, focused.Target);
        Assert.Equal(new(spell ? 5 : 6, 3), focused.Destination);
        Assert.Equal(Wounded, focused.Battle.GetActor(Mage).LastTarget);
        Assert.Equal(4, focused.Battle.GetActor(Wounded).Hp);
        Assert.Equal(spell, focused.ChosenAction?.Kind == BattleActionKind.AttackSpell);
        Assert.Equal(normal.ChosenAction, focused.ChosenAction);
        Assert.Equal(normal.Battle.MainSeed, focused.Battle.MainSeed);
        Assert.Equal(battle.ThinkingSeed, focused.Battle.ThinkingSeed);
        var draws = normal.Effects.Where(e => e.Kind == "thinking-rng").ToArray();
        Assert.Equal(spell ? new ushort?[] { 1, 2, 0, 1 } : [1, 2], draws.Select(e => e.RandomValue));
        Assert.Equal(spell ? new ActorRef?[] { Wounded, Scout, Wounded, Scout } : [Wounded, Scout], draws.Select(e => e.Target));
        var kind = spell ? "ai-spell-candidate" : "ai-candidate";
        Assert.Equal(new long?[] { spell ? 15 : 11, 19 }, normal.Effects.Where(e => e.Kind == kind).Select(e => e.After));
        Assert.Equal(new long?[] { 18, 1 }, focused.Effects.Where(e => e.Kind == kind).Select(e => e.After));
        if (spell)
            Assert.Equal((ushort)4, Assert.Single(focused.Effects, e => e.Kind == "rng-ai-attack-category").RandomValue);
        else
        {
            Assert.Equal(0x02EF5678u, normal.Battle.ThinkingSeed);
            Assert.Equal(battle.MainSeed, normal.Battle.MainSeed);
        }
    }

    [Theory]
    [InlineData(0, 11)] [InlineData(1, 18)] [InlineData(2, 11)] [InlineData(3, 17)]
    public void NormalKeepsActivationScriptsAndFocusedReusesTheInclusiveTests(int column, int expected)
    {
        var b = Duel(false, enemyTargetMaxHp: 10);
        var actor = b.GetActor(Mage).With(activationWord: (ushort)((column << 12) | 1));
        b = b.With(actors: b.Actors.Select(a => a.Actor == Mage ? actor : a));
        long? Score(EnemyTargeting choice) => Assert.Single(Decide(Routed(b, choice), Mage).Effects,
            e => e.Kind == "ai-candidate" && e.Target == Wounded).After;
        Assert.Equal(expected, Score(EnemyTargeting.Normal));
        Assert.Equal(18, Score(EnemyTargeting.Focused));
        // 6 HP minus 4 gives exactly one third, and a fifth of the maximum 10.
        b = b.With(actors: b.Actors.Select(a => a.Actor == Mage ? a.With(lastTarget: Wounded) :
            a.Actor == Wounded ? a.With(hp: 6) : a));
        Assert.Equal(5, Score(EnemyTargeting.Focused));
    }

    [Theory]
    [InlineData(UsaNormal, 11, 15)]
    [InlineData(Hard, 16, 16)]
    [InlineData(Super, 18, 18)]
    [InlineData(Ouch, 18, 18)]
    public void FourRowsChooseBeforeResolutionAndOnlyScriptThreeDraws(EnemyTargeting choice, int melee, int spell)
    {
        foreach (var (magic, command) in new[] { (false, 6), (true, 6), (true, 9) })
        {
            var b = Routed(Duel(magic, command), choice);
            var action = Decide(b, Mage);
            bool near = choice == UsaNormal;
            Assert.Equal(near ? Scout : Wounded, action.Target);
            Assert.Equal(new(near ? 4 : magic ? 5 : 6, 3), action.Destination);
            Assert.Equal(magic, action.ChosenAction?.Kind == BattleActionKind.AttackSpell);
            string kind = magic ? "ai-spell-candidate" : "ai-candidate";
            Assert.Equal(new long?[] { magic ? spell : melee, near ? 19 : 1 },
                action.Effects.Where(e => e.Kind == kind).Select(e => e.After));
            Assert.Equal(near ? magic ? new ushort?[] { 1, 2, 0, 1 } : [1, 2] : [],
                action.Effects.Where(e => e.Kind == "thinking-rng").Select(e => e.RandomValue));
            if (!near) Assert.Equal(b.ThinkingSeed, action.Battle.ThinkingSeed);
            if (magic) Assert.Equal((ushort)4, Assert.Single(action.Effects, e => e.Kind == "rng-ai-attack-category").RandomValue);
            else Assert.Equal(b.MainSeed, action.Battle.MainSeed);
        }
    }

    [Theory]
    [InlineData(0, 16, 0)]
    [InlineData(3, 17, 0)]
    [InlineData(5, 18, 2)]
    public void NormalUsesLiveColumnAndMasksOnlySpells(int column, int expected, int draws)
    {
        var b = Duel(true);
        ushort word = (ushort)((column << 12) | 1);
        b = b.With(actors: b.Actors.Select(a => a.Actor == Mage ? a.With(activationWord: word) : a));
        var action = Decide(Routed(b, UsaNormal), Mage);
        Assert.Equal(expected, Assert.Single(action.Effects, e => e.Kind == "ai-spell-candidate" && e.Target == Wounded).After);
        Assert.Equal(draws, action.Effects.Count(e => e.Kind == "thinking-rng"));
        Assert.Equal(word, action.Battle.GetActor(Mage).ActivationWord);
        var legacy = Decide(Routed(b, Normal), Mage);
        Assert.Equal(column == 3 ? 0 : 4, legacy.Effects.Count(e => e.Kind == "thinking-rng"));
    }

    [Fact]
    public void HardAndOuchDistinguishMemoryFromBothInclusiveWoundTests()
    {
        var b = Duel(false, enemyTargetMaxHp: 10);
        b = b.With(actors: b.Actors.Select(a => a.Actor == Wounded ? a.With(hp: 6, position: new(3, 3)) :
            a.Actor == Scout ? a.With(position: new(7, 3)) : a));
        Assert.Equal(Scout, Decide(Routed(b, Hard), Mage).Target);
        Assert.Equal(Wounded, Decide(Routed(b, Ouch), Mage).Target);
        b = b.With(actors: b.Actors.Select(a => a.Actor == Mage ? a.With(lastTarget: Wounded) : a));
        long? Score(EnemyTargeting choice) => Assert.Single(Decide(Routed(b, choice), Mage).Effects,
            e => e.Kind == "ai-candidate" && e.Target == Wounded).After;
        Assert.Equal(3, Score(Hard));
        Assert.Equal(5, Score(Ouch));
    }

    [Fact]
    public void AllyUsesPairedEnemyMemoryAndSkipsInvalidClassLookups()
    {
        var b = Routed(Duel(false), Hard);
        var hero = b.GetActor(Scout).With(status: 0x10);
        var foe = b.GetActor(Mage);
        byte Score(ActorRef? previous, BattleActorState recipient, bool confused = false)
        {
            var current = b.With(actors: b.Actors.Select(a => a.Actor == Mage ? a.With(lastTarget: previous) : a));
            var actor = confused ? hero.With(status: 0x18) : hero;
            var scoring = PhysicalTargetRules.ForAttack(current, actor, BattleOffense.AutomaticSide(actor), spell: false);
            uint seed = b.ThinkingSeed;
            return PhysicalTargetRules.Score(actor, recipient, 0, 0, scoring, ref seed, []);
        }
        Assert.Equal(5, Score(null, foe));
        Assert.Equal(4, Score(Wounded, foe)); // Slot 1 selects Mage.
        Assert.Equal(7, Score(Mage, foe));
        Assert.Equal(1, Score(null, b.GetActor(Wounded), confused: true));
        var enhanced = new BattleActorState(foe.Deployment with
        {
            Definition = new(Mage, BattleClassRule.Ordinary, 1, 10, 0, 1, 1, 1, false, 1, [], enhancedSpellPower: true),
        }, 10, 0, null, foe.Position, null, null);
        Assert.Equal(1, Score(null, enhanced));
    }

    [Fact]
    public void AuthoredStayEnemyKeepsOrdinaryPhysicalScoring()
    {
        var b = Battle();
        b = Routed(b.With(actors: b.Actors.Select(a => a.Actor == Wounded ? a.With(position: new(3, 2)) : a)));
        var search = EnemyPhysicalDecision.Score(b, Wounded, new Sf2PhysicalAction(), OffensiveTargetSide.Opponents);
        Assert.Single(search.Effects, e => e.Kind == "thinking-rng");
    }

    [Theory]
    [InlineData(Focused)] [InlineData(Super)] [InlineData(Ouch)] [InlineData(Hard)]
    public void CrowdedBreathCenterSaturatesBeforeSignedSelection(EnemyTargeting difficulty)
    {
        var b = Battle(d =>
        {
            var demon = d["spells"]![0]!;
            demon["id"] = "demon"; demon["level"] = 2; demon["maximumRange"] = 3;
            demon["mpCost"] = 0; demon["effect"]!["power"] = 38;
            demon["effect"]!["element"] = "neutral"; demon["effect"]!["radius"] = 2;
            var mage = d["actors"]![1]!;
            mage["spells"]![0]!["id"] = "demon"; mage["spells"]![0]!["level"] = 2;
            var encounter = d["encounters"]![0]!;
            var placements = encounter["placements"]!.AsArray();
            var roster = d["start"]!["actors"]!.AsArray();
            roster[0]!["hp"] = 1;
            var slots = encounter["initialization"]!["sourceCombatants"]!.AsArray();
            int slot = 0;
            foreach (var (x, y) in new[] { (2, 1), (2, 3), (1, 2), (3, 2), (1, 1), (1, 3), (3, 1), (8, 7) })
            {
                string id = "ally-" + ++slot;
                var ally = d["actors"]![0]!.DeepClone(); ally["id"] = id;
                d["actors"]!.AsArray().Add(ally);
                var unit = roster[0]!.DeepClone(); unit["actor"] = id; roster.Add(unit);
                var place = placements[0]!.DeepClone(); place["actor"] = id;
                place["processingOrder"] = slot; place["x"] = x; place["y"] = y; placements.Add(place);
                slots.Add(new JsonObject { ["slot"] = slot, ["actor"] = id });
            }
        });
        var choice = Decide(Routed(b.With(mainSeed: 0x10000000), difficulty), Mage);
        var target = Assert.Single(choice.Effects, e => e.Kind == "ai-spell-target");
        Assert.Equal(127, target.Before);
        Assert.Equal(15, target.After);
        Assert.Equal(Scout, choice.Target);
    }
}
