using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Xunit;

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
    public void SpellInspectionReadsHealingAndFieldEgressWithoutMutatingSession()
    {
        var session = FieldInventoryTests.Session(preparation: new([], null,
            [new FieldSpellChoice(new("egress", 1), "EGRESS 1", 8, FieldRecoveryEffect.Egress)]));
        var before = session.Current;
        var egress = SpellDescriptionFacts.Inspect(session.Definition, before, new("egress", 1));
        Assert.Equal((byte)8, egress.MpCost);
        Assert.Equal(SpellEffect.ReturnToRefuge, egress.Effect);
        Assert.Null(egress.Target);

        var unknown = SpellDescriptionFacts.Inspect(session.Definition, before, new("unknown-spell", 1));
        Assert.Null(unknown.Effect);
        Assert.Same(before, session.Current);
    }
}
