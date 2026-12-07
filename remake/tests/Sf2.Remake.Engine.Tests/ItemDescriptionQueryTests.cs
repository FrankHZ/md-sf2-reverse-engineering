using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class ItemDescriptionQueryTests
{
    [Theory]
    [InlineData(118, 1, 14)]
    [InlineData(119, 2, 16)]
    [InlineData(120, 5, 22)]
    [InlineData(121, 3, 18)]
    [InlineData(122, 4, 20)]
    public void MaterialDescribesTheRiteWithoutRequiringAnEligibleHolder(byte item, byte source, byte destination)
    {
        var session = FieldInventoryTests.Session(document =>
        {
            var receiver = document["actors"]![1]!;
            receiver["classRule"] = "unpromoted-archer";
            receiver["items"]![0] = 61;
            receiver["attack"] = 15;
        });
        var before = session.Current;
        var party = session.QueryPartyDetails()!.Members;
        var leader = party.Single(member => member.Carried.Actor == FieldInventoryTests.Giver);
        var archer = party.Single(member => member.Carried.Actor == FieldInventoryTests.Recipient);
        Assert.True(archer.Level < 20);
        var expected = new ItemPromotionPurpose(source, destination, 20);
        foreach (var holder in new[] { leader.Deployment!.Definition, archer.Deployment!.Definition, null })
        {
            var facts = ItemDescriptionQuery.Read(session.Definition, before, item, holder);
            Assert.Equal(expected, facts.Promotion);
            Assert.Null(facts.FieldUse);
            Assert.Null(facts.StoryPurpose);
        }
        Assert.Same(before, session.Current);
    }

    [Theory]
    [InlineData(112, ItemStoryPurpose.RibbleTree)]
    [InlineData(125, ItemStoryPurpose.DesktopEdge)]
    [InlineData(61, null)]
    public void StoryPurposeUsesTheMountedFieldEffect(byte item, ItemStoryPurpose? expected)
    {
        var session = FieldInventoryTests.Session(preparation: new([],
            new Dictionary<byte, FieldRecoveryEffect> { [item] = FieldRecoveryEffect.MapEvent }));
        var before = session.Current;
        var facts = ItemDescriptionQuery.Read(session.Definition, before, item, null);
        Assert.Equal(FieldRecoveryEffect.MapEvent, facts.FieldUse);
        Assert.Equal(expected, facts.StoryPurpose);
        Assert.Null(facts.Promotion);
        Assert.Same(before, session.Current);

        var unbound = FieldInventoryTests.Session();
        Assert.Null(ItemDescriptionQuery.Read(unbound.Definition, unbound.Current, item, null).StoryPurpose);
    }

    [Fact]
    public void OrdinaryEffectsAndEmptySlotHaveNoSpecialPurpose()
    {
        var session = FieldInventoryTests.Session(preparation: new([],
            new Dictionary<byte, FieldRecoveryEffect> { [3] = FieldRecoveryEffect.CurePoison }));
        var holder = session.QueryPartyDetails()!.Members.Single(member => member.Carried.Actor == FieldInventoryTests.Giver)
            .Deployment!.Definition;
        ItemDescriptionFacts Read(byte item) => ItemDescriptionQuery.Read(session.Definition, session.Current, item, holder);

        var weapon = Read(50);
        Assert.NotNull(weapon.Weapon);
        Assert.True(weapon.EquipEligible);
        Assert.Equal(FieldRecoveryEffect.CurePoison, Read(3).FieldUse);
        Assert.All(new[] { weapon, Read(3), Read(127) }, facts =>
        {
            Assert.Null(facts.Promotion);
            Assert.Null(facts.StoryPurpose);
        });
    }

    [Fact]
    public void SpellInspectionReadsHealingAttackSupportRetreatAndFieldEgressWithoutMutatingSession()
    {
        var silenceRead = Assert.IsType<ScenarioReadAccepted>(new AuthoredScenarioPackageReader(PathFor("silence-watch")).Read());
        var silenceSession = Assert.IsType<SessionStarted>(GameSession.Start(silenceRead.Definition, silenceRead.Start)).Session;
        var silenceBefore = silenceSession.Current;

        var heal1 = SpellDescriptionFacts.Inspect(silenceSession.Definition, silenceBefore, new("heal", 1));
        Assert.Equal((byte)3, heal1.MpCost);
        Assert.Equal(SpellEffect.RestoreHp, heal1.Effect);
        Assert.Equal(SpellTarget.Ally, heal1.Target);
        Assert.True(heal1.HealingLimit > 0);
        var healSpec = silenceRead.Definition.Encounters[silenceRead.Start.Encounter].Spells[new("heal", 1)];
        var baseCaster = silenceRead.Definition.Encounters[silenceRead.Start.Encounter].Deployments[0];
        var vicar = baseCaster with
        {
            Definition = new BattleActorDefinition(baseCaster.Actor, BattleClassRule.Vicar, baseCaster.Definition.Level,
                baseCaster.Definition.MaxHp, baseCaster.Definition.MaxMp, baseCaster.Definition.Attack,
                baseCaster.Definition.Defense, baseCaster.Definition.Agility, false,
                baseCaster.Definition.Move, baseCaster.Definition.Spells, baseCaster.Definition.Physical)
        };
        var vicarHeal = SpellDescriptionFacts.Inspect(silenceSession.Definition, silenceBefore, new("heal", 1), vicar);
        Assert.Equal(vicar.Definition.CastPower(healSpec.Power), vicarHeal.HealingLimit);
        Assert.Equal(vicarHeal.HealingLimit, Sf2HealingRule.RecoveryLimit(vicar, healSpec));

        var blaze1 = SpellDescriptionFacts.Inspect(silenceSession.Definition, silenceBefore, new("blaze", 1));
        Assert.Equal((byte)2, blaze1.MpCost);
        Assert.Equal(SpellEffect.Damage, blaze1.Effect);
        Assert.Equal(SpellTarget.Enemy, blaze1.Target);
        Assert.Equal(AttackSpellElement.Fire, blaze1.Element);

        var dispel1 = SpellDescriptionFacts.Inspect(silenceSession.Definition, silenceBefore, new("dispel", 1));
        Assert.Equal((byte)5, dispel1.MpCost);
        Assert.Equal(SpellEffect.Silence, dispel1.Effect);
        Assert.Equal(SpellTarget.Enemy, dispel1.Target);
        Assert.Same(silenceBefore, silenceSession.Current);

        var auraRead = Assert.IsType<ScenarioReadAccepted>(new AuthoredScenarioPackageReader(PathFor("aura-healing")).Read());
        var auraSession = Assert.IsType<SessionStarted>(GameSession.Start(auraRead.Definition, auraRead.Start)).Session;
        var auraBefore = auraSession.Current;
        var aura4 = SpellDescriptionFacts.Inspect(auraSession.Definition, auraBefore, new("aura", 4));
        Assert.Equal(SpellEffect.FullHp, aura4.Effect);
        Assert.Equal(SpellTarget.AllAllies, aura4.Target);
        Assert.Null(aura4.HealingLimit);
        Assert.Same(auraBefore, auraSession.Current);

        var retreatDoc = Document();
        retreatDoc["spells"] = JsonNode.Parse("""[{"id":"egress","level":1,"mpCost":8,"minimumRange":0,"maximumRange":0,"effect":{"kind":"retreat"}}]""");
        retreatDoc["actors"]![0]!["spells"] = JsonNode.Parse("""[{"id":"egress","level":1}]""");
        var retreatRead = Assert.IsType<ScenarioReadAccepted>(Reader(retreatDoc).Read());
        var retreatSession = Assert.IsType<SessionStarted>(GameSession.Start(retreatRead.Definition, retreatRead.Start)).Session;
        var retreatBefore = retreatSession.Current;
        var battleEgress = SpellDescriptionFacts.Inspect(retreatSession.Definition, retreatBefore, new("egress", 1));
        Assert.Equal((byte)8, battleEgress.MpCost);
        Assert.Equal(SpellEffect.Retreat, battleEgress.Effect);
        Assert.Equal(SpellTarget.Self, battleEgress.Target);
        Assert.Same(retreatBefore, retreatSession.Current);

        var fieldSession = FieldInventoryTests.Session(preparation: new([], null,
            [new FieldSpellChoice(new("egress", 1), "EGRESS 1", 8, FieldRecoveryEffect.Egress)]));
        var fieldBefore = fieldSession.Current;
        var egressField = SpellDescriptionFacts.Inspect(fieldSession.Definition, fieldBefore, new("egress", 1));
        Assert.Equal((byte)8, egressField.MpCost);
        Assert.Equal(SpellEffect.ReturnToRefuge, egressField.Effect);
        Assert.Null(egressField.Target);

        var unknown = SpellDescriptionFacts.Inspect(fieldSession.Definition, fieldBefore, new("unknown-spell", 1));
        Assert.Null(unknown.Effect);
        Assert.Same(fieldBefore, fieldSession.Current);
    }
}
