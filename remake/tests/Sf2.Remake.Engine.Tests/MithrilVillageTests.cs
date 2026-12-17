using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;
using static Sf2.Remake.Engine.Tests.MagicTunnelAccessTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class MithrilVillageTests
{
    private const string Bundle = "SF2_PRIVATE_MITHRIL_WORLD";
    private static readonly ActorRef Carrier = new("ally-22"), Customer = new("ally-24");
    private static readonly EntityRef Smith = new("entity-128");

    // The unselected reader has no campaign mark. Keep every save under a review-only identity.
    private static ScenarioDefinition Review(ScenarioDefinition basis)
    {
        var world = basis.Exploration!;
        var source = world.Provenance!;
        Assert.Null(source.Composition);
        var provenance = new ExplorationProvenance(source.Repository, source.Commit, source.RomSha256,
            source.Sources, source.ControlledBoundary) { Composition = new("mithril-3051-review-v1", []) };
        var field = new ExplorationDefinition(world.Maps.Values, world.Programs.Values, world.Texts, provenance,
            world.PartyFlags, world.Visuals, world.MemberNames, world.TextTokens, world.TextFont)
            { GameplayRevision = world.GameplayRevision, Guidance = world.Guidance };
        return new(basis.Package, basis.Encounters.Values, basis.PrivateDefinitions, field, basis.BattleScenes,
            basis.EncounterStarts.Values, basis.EncounterScenes.Values, basis.BattleStory, basis.StartOrigin)
        {
            FieldPreparation = basis.FieldPreparation, SaveRecipeRevision = basis.SaveRecipeRevision,
            DefeatFallback = basis.DefeatFallback, Battlefield = basis.Battlefield,
        };
    }

    private static GameSession StartVisit(ExplorationReadAccepted read)
    {
        var definition = Review(read.Definition);
        var map = definition.Exploration!.Maps[new("map-29")];
        var party = read.Start.Party.WithActiveAllies([new("ally-0"), new("ally-7")])
            .WithEnemyTargeting(EnemyTargeting.Normal);
        var actors = party.Actors.Select(actor => actor.Actor == Carrier
            ? FieldInventory.WithLoadout(actor with { Hp = 0 }, new([0, 123, 8, 127], actor.SourceLoadout!.Spells))
            : actor.Actor == Customer ? FieldInventory.WithLoadout(actor, new([127, 127, 127, 127], actor.SourceLoadout!.Spells))
            : actor);
        int[] flags = [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80, 156, 399, 440, 442, 443, 484, 485,
            486, 487, 508, 532, 533, 534, 535, 536, 537, 611, 830, 833, 836, 900, 910, 999];
        var input = new ExplorationStartInput(map.Map, new("entity-0"), new(37, 5), 0, 32, flags,
            party.WithResources(actors, 5000, party.ItemCustody!.WithMithrilOrders(new([69, 0, 69, 0]))),
            textSettings: new(2, 0, 0), stepCounter: 0,
            display: new(3, map.BasePalette!, map.BasePalette!, FullFadeVisibility.BaseRestored), egressMap: new("map-38"));
        var s = Assert.IsType<SessionStarted>(GameSession.Start(definition, input)).Session;
        Complete(s);
        return s;
    }

    [PrivateInputFact(Bundle)]
    public void PayRestoreLeaveReturnCollectAndWalk()
    {
        var (world, catalog) = Battle42OutcomeTests.ReadWorld(Bundle);
        Assert.Empty(catalog.Diagnostics);
        var s = StartVisit(world);
        var field = s.Definition.Exploration!;
        for (byte id = 0; id < 127; id++)
            if (MithrilSmith.IsWeapon(id) || id == MithrilSmith.Material)
            {
                string name = world.Definition.PrivateDefinitions!.Items[id].DisplayName;
                Assert.False(string.IsNullOrWhiteSpace(name));
                Assert.Null(catalog.ResolveName("name.item", id, name).Reason);
            }
        var originalFacing = Here().Entities[Smith].Motion.Facing;
        ExplorationState Here() => s.Current.Exploration!;
        BattleStartInput Party() => Here().Party;
        BattleActorStartInput Owner(ActorRef actor) => Party().Actors.Single(m => m.Actor == actor);
        SmithWait At(SmithPhase phase)
        {
            var wait = Assert.IsType<SmithWait>(s.Current.Story.Wait);
            Assert.Equal(phase, wait.Phase);
            Assert.Equal("field-snapshot-busy", s.CaptureFieldSnapshot(s.Current.SessionId, s.Current.Revision).Error);
            foreach (var line in wait.Messages)
            {
                var en = DisplayCatalog.Canonical(line.Text, field, line.Names, reflow: true);
                var zh = catalog.Resolve(line.Text, field, line.Names, reflow: true);
                Assert.Null(en.Reason);
                Assert.Null(zh.Reason);
                Assert.NotEmpty(en.Text);
                Assert.NotEmpty(zh.Text);
                Assert.Equal("zh-CN", zh.EffectiveLocale);
                if (phase == SmithPhase.Confirm)
                {
                    Assert.Contains("5000", en.Text);
                    Assert.Contains("5000", zh.Text);
                }
            }
            return wait;
        }
        void Talk()
        {
            Assert.Equal(Smith, s.QueryExplorationInteraction());
            Accept(s, new Interact(Smith));
            List<(int Id, int? Speaker)> lines = [];
            Complete(s, lines, c => c.Story.Wait is SmithWait);
            Assert.Contains(lines, l => l.Id == 194);
        }
        void Leave()
        {
            List<(int Id, int? Speaker)> lines = [];
            Complete(s, lines);
            Assert.Contains(lines, l => l.Id == 198);
            Assert.Null(s.Current.Story.EventCaller);
            Assert.IsType<ClosedTextWindow>(s.Current.Story.TextWindow);
            Assert.IsType<ClosedPortraitWindow>(s.Current.Story.PortraitWindow);
            Assert.Equal(originalFacing, Here().Entities[Smith].Motion.Facing);
        }
        void Next(SmithPhase phase) => Accept(s, new ContinueSmith(At(phase).Token));
        void Choose(SmithPhase phase, ActorRef member)
        {
            var w = At(phase);
            Accept(s, new SelectSmithMember(w.Token, w.Offer, member));
        }
        void Answer(SmithPhase phase, bool yes)
        {
            var w = At(phase);
            Accept(s, new AnswerSmith(w.Token, w.Offer, yes));
        }

        Step(s, East);
        Talk();
        var first = At(SmithPhase.Recipient);
        Assert.Equal(0, first.Offer.OrderSlot);
        Accept(s, new BackSmith(first.Token));
        Next(SmithPhase.Declined);
        Assert.Equal(2, At(SmithPhase.Recipient).Offer.OrderSlot);
        Choose(SmithPhase.Recipient, new("ally-7"));
        Answer(SmithPhase.Carry, true);
        Next(SmithPhase.Carried);
        Next(SmithPhase.MoreWork);
        Assert.Equal(new ushort[] { 69, 0, 0, 0 }, Party().ItemCustody!.MithrilOrders);
        Assert.Contains(80, s.Current.Story.Flags);
        Assert.Equal(0, Owner(Carrier).Hp);
        Choose(SmithPhase.Holder, Carrier);
        var material = At(SmithPhase.Material);
        Assert.Equal(new ushort[] { 0, 123, 8, 127 }, material.MaterialPack);
        Accept(s, new SelectSmithMaterial(material.Token, 1, material.MaterialPack[1]));
        Assert.Equal(new ActorRef[] { new("ally-0"), new("ally-7"), Carrier, Customer }, At(SmithPhase.Customer).Members);
        Choose(SmithPhase.Customer, Customer);
        var before = Party();
        var expected = MithrilSmith.Pay(before.ItemCustody!.MithrilOrders, Owner(Carrier).SourceLoadout!,
            1, 123, 15, 5000, before.MainSeed);
        Assert.Equal(1, expected.OrderSlot);
        Answer(SmithPhase.Confirm, true);
        Assert.Null(At(SmithPhase.Paid).Offer.Weapon);
        Assert.Equal(expected.MainSeed, Party().MainSeed);
        Assert.Equal(before.ThinkingSeed, Party().ThinkingSeed);
        Assert.Equal(expected.Orders, Party().ItemCustody!.MithrilOrders);
        Assert.Equal(0u, Party().Gold);
        Assert.Equal(new ushort[] { 0, 8, 127, 127 }, Owner(Carrier).SourceLoadout!.Items);
        Assert.DoesNotContain(80, s.Current.Story.Flags);
        Next(SmithPhase.Paid);
        Answer(SmithPhase.Another, false);
        Next(SmithPhase.Declined);
        Leave();

        s = ColdRestore(s, 16);
        Assert.Equal(expected.Orders, Party().ItemCustody!.MithrilOrders);
        Assert.DoesNotContain(80, s.Current.Story.Flags);
        Assert.Equal(0u, Party().Gold);
        Assert.Contains((ushort)69, Owner(new("ally-7")).SourceLoadout!.Items);
        Talk();
        Assert.Null(At(SmithPhase.Pending).Offer.Weapon);
        Next(SmithPhase.Pending);
        Next(SmithPhase.MoreWork);
        Accept(s, new BackSmith(At(SmithPhase.Holder).Token));
        Leave();
        Step(s, West, 2);
        Step(s, North);
        Step(s, West);
        Assert.Equal(new MapPosition(3, 3), Here().PlayerEntity.Position);
        Assert.DoesNotContain(80, s.Current.Story.Flags);
        Step(s, North, 3);
        Assert.Equal(new MapId("map-77"), Here().Map);
        Assert.Contains(80, s.Current.Story.Flags);
        Step(s, West);
        Assert.Equal(new MapPosition(15, 20), Here().PlayerEntity.Position);
        Assert.Equal(new MapId("map-29"), Here().Map);
        // Reenter via the southern gate and use three CURRENT stairs to the workshop.
        const string toWorkshop = "NNNNENENNNNNWNNWWWWWSWWSW" + "WWWWSSSSSEE" + "WWWWNNNNNNNNNNENN" + "EESE";
        foreach (char step in toWorkshop)
            Step(s, step switch { 'N' => North, 'W' => West, 'S' => South, _ => East });
        Talk();
        var ready = At(SmithPhase.Recipient);
        Assert.Equal(first.Offer, ready.Offer);
        var current = s.Current;
        Assert.NotNull(Send(s, new SelectSmithMember(first.Token, first.Offer, Carrier)).Failure);
        Assert.Same(current, s.Current);
        Choose(SmithPhase.Recipient, Carrier);
        Answer(SmithPhase.Carry, true);
        Next(SmithPhase.Carried);
        var next = At(SmithPhase.Recipient);
        Assert.Equal(1, next.Offer.OrderSlot);
        Assert.Equal((byte)expected.Orders[1], next.Offer.Weapon);
        Choose(SmithPhase.Recipient, Customer);
        Assert.True(Party().ItemCustody!.MithrilOrders.IsEmpty);
        Assert.Equal(expected.Orders[1], Owner(Customer).SourceLoadout!.Items[0]);
        Answer(SmithPhase.Equip, true);
        Next(SmithPhase.Equipped);
        Next(SmithPhase.MoreWork);
        Accept(s, new BackSmith(At(SmithPhase.Holder).Token));
        Leave();
        s = ColdRestore(s, 8);
        Assert.Equal(new ushort[] { 0, 8, 69, 127 }, Owner(Carrier).SourceLoadout!.Items);
        Assert.Equal((ushort)(expected.Orders[1] | 128), Owner(Customer).SourceLoadout!.Items[0]);
        Talk();
        Next(SmithPhase.Introduction);
        Accept(s, new BackSmith(At(SmithPhase.Holder).Token));
        Leave();
        Step(s, West);
        Assert.Equal(new MapPosition(37, 5), Here().PlayerEntity.Position);
    }
}
