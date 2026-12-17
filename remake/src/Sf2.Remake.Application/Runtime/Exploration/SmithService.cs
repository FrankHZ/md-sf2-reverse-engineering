using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using static Sf2.Remake.Application.Runtime.Exploration.SmithPhase;

namespace Sf2.Remake.Application.Runtime.Exploration;

internal static class SmithService
{
    private const int ReadyFlag = 80;

    internal static SmithWait Open(ScenarioDefinition definition, SessionSnapshot current, WaitToken token)
    {
        var orders = Custody(current.Exploration!.Party).MithrilOrders;
        var ready = current.Story.Flags.Contains(ReadyFlag) ? orders : MithrilOrders.None;
        var members = Members(definition, current);
        if (members.Length == 0) throw new BattleRuleException("smith-empty-party", "party");
        var first = ready.IsEmpty ? new SmithOffer(orders.IsEmpty ? Introduction : Pending)
            : NextOrder(ready, -1, orders)!;
        return SmithWait.Project(definition, current, token, first, ready, members);
    }

    private static BattleItemCustody Custody(BattleStartInput party) => party.ItemCustody ??
        throw new BattleRuleException("smith-custody-unavailable", "party.itemCustody", true);

    private static PartyMemberDetails[] Members(ScenarioDefinition definition, SessionSnapshot current) =>
        PartyDetailsQuery.Query(definition, current)!.Members
            .Where(m => m.Deployment is not null && m.Carried.Initialized != false)
            .OrderBy(m => m.Deployment!.Initialization?.AllyPartyMember ?? int.MaxValue).ToArray();

    private static BattleSourceLoadout Pack(PartyMemberDetails member)
    {
        var pack = FieldInventory.Loadout(member);
        if (pack.Items.Count != 4 || pack.Items.Any(word => word > 511))
            throw new BattleRuleException("smith-loadout", "member.items");
        return pack;
    }

    private static byte? Class(PartyMemberDetails member) =>
        member.Carried.Progress?.ClassId ?? Sf2ClassRules.SourceClass(member.Deployment!.Definition.ClassRule);

    // Iterate the visit's occupied slots only. No retry of a declined slot in this conversation.
    private static SmithOffer? NextOrder(MithrilOrders ready, int after, MithrilOrders live)
    {
        for (int i = after + 1; i < ready.Count; i++)
            if (ready[i] != 0) return new(Recipient, OrderSlot: i, Weapon: (byte)ready[i]);
        return live.FirstOpenSlot < 0 ? null : new(MoreWork);
    }

    internal static SessionResult Submit(ScenarioDefinition definition, SessionSnapshot current, SmithCommand command, SessionRules rules)
    {
        if (current.Exploration is not { } field || current.Story.Wait is not SmithWait wait || command.Wait != wait.Token)
            return BattleCommandDispatcher.Reject(current, "stale-or-wrong-service", "wait");
        try
        {
            var party = field.Party;
            var custody = Custody(party);
            var orders = custody.MithrilOrders;
            var members = Members(definition, current);
            var offer = wait.Offer;
            var phase = offer.Phase;
            var next = command switch
            {
                SelectSmithMember choice when choice.Offer == offer && wait.Members.Contains(choice.Member)
                    => Select(Member(choice.Member)),
                SelectSmithMaterial item when phase == Material => MaterialSlot(item),
                AnswerSmith answer when answer.Offer == offer => Answer(answer.Accept),
                BackSmith => phase switch
                {
                    Holder => null,
                    Material or Customer => new SmithOffer(Holder),
                    Recipient => offer with { Phase = Declined },
                    _ => Answer(false),
                },
                ContinueSmith => Continue(),
                _ => throw Invalid(),
            };

            List<SessionObservation> observations = [];
            if (next is null)
            {
                var closed = ProgramRunner.Commit(current, current.Active, current.Story.Copy(current.Story.Cursor),
                    observations, "smith-closed");
                return ProgramRunner.Run(definition, closed, observations, rules);
            }
            var projected = SmithWait.Project(definition, current, new(current.ObservationSequence + 1), next, wait.Ready, members);
            var story = current.Story.Copy(current.Story.Cursor, projected,
                flags: next.Phase == Paid ? ProgramRunner.Flags(current.Story, ReadyFlag, false) : null);
            var updated = ProgramRunner.Commit(current, new ActiveExploration(field.WithParty(party)), story,
                observations, "smith-" + next.Phase.ToString().ToLowerInvariant());
            return ProgramRunner.Result(updated, observations);

            PartyMemberDetails Member(ActorRef actor) => members.SingleOrDefault(m => m.Carried.Actor == actor)
                ?? throw new BattleRuleException("smith-member", "member");

            SmithOffer Select(PartyMemberDetails member)
            {
                var actor = member.Carried.Actor;
                if (phase == Holder && Pack(member).Items.Any(word => (word & 127) != 127))
                    return new(Material, Holder: actor);
                if (phase == Customer)
                {
                    byte? id = Class(member);
                    var result = id is < 12 ? Unpromoted : MithrilSmith.ClassGroup(id) is null ? Ineligible : SmithPhase.Confirm;
                    return offer with { Phase = result, Member = actor, ClassId = id };
                }
                if (phase != Recipient) throw Invalid();
                var recipient = offer with { Member = actor };
                if (Pack(member).Items.All(word => (word & 127) != 127)) return recipient with { Phase = Full };
                if (!BattleEquipment.IsEligible(member.Deployment!.Definition, offer.Weapon!.Value))
                    return recipient with { Phase = Carry };
                return Deliver(recipient);
            }

            SmithOffer MaterialSlot(SelectSmithMaterial item)
            {
                var pack = Pack(Member(offer.Holder!.Value));
                if (item.Slot is < 0 or >= 4 || pack.Items[item.Slot] != item.Word || (item.Word & 127) == 127)
                    throw new BattleRuleException("smith-stale-slot", "pack.slot");
                return item.Word == MithrilSmith.Material
                    ? offer with { Phase = Customer, MaterialSlot = item.Slot }
                    : new(WrongMaterial);
            }

            SmithOffer Answer(bool yes) => phase switch
            {
                SmithPhase.Confirm => yes ? Pay() : offer with { Phase = Declined },
                Another => new(yes ? Holder : Declined),
                Full => offer with { Phase = yes ? Recipient : Declined, Member = null },
                Carry => yes ? Deliver(offer) : offer with { Phase = Recipient, Member = null },
                Equip => yes ? Wear() : offer with { Phase = Carried },
                _ => throw Invalid(),
            };

            SmithOffer? Continue() => phase switch
            {
                Introduction or MoreWork or WrongMaterial => new(Holder),
                Pending => orders.FirstOpenSlot < 0 ? null : new(MoreWork),
                Unpromoted or Ineligible => new(Customer, offer.Holder, offer.MaterialSlot),
                Declined when offer.MaterialSlot.HasValue => new(Customer, offer.Holder, offer.MaterialSlot),
                Paid => new(orders.FirstOpenSlot < 0 ? Limit : Another),
                Carried or Equipped or Cursed or Blocked or Declined when offer.OrderSlot is { } slot =>
                    NextOrder(wait.Ready, slot, orders),
                Declined or Limit or InsufficientGold => null,
                _ => throw Invalid(),
            };

            SmithOffer Pay()
            {
                var holder = Member(offer.Holder!.Value);
                var customer = Member(offer.Member!.Value);
                uint gold = party.Gold ?? throw new BattleRuleException("service-gold-unavailable", "party.gold", true);
                if (Class(customer) != offer.ClassId || orders.FirstOpenSlot < 0) throw Invalid();
                if (gold < offer.Price) return offer with { Phase = InsufficientGold };
                var payment = MithrilSmith.Pay(orders, Pack(holder), offer.MaterialSlot!.Value,
                    MithrilSmith.Material, offer.ClassId, gold, party.MainSeed);
                party = FieldInventory.Replace(party, [FieldInventory.WithLoadout(holder, payment.Pack, refresh: true)],
                    custody.WithMithrilOrders(payment.Orders), payment.Gold).WithSeeds(payment.MainSeed, party.ThinkingSeed);
                return offer with { Phase = Paid };
            }

            SmithOffer Deliver(SmithOffer delivery)
            {
                int index = delivery.OrderSlot!.Value;
                byte weapon = delivery.Weapon!.Value;
                if (!current.Story.Flags.Contains(ReadyFlag) || wait.Ready[index] != weapon) throw Invalid();
                var member = Member(delivery.Member!.Value);
                var received = MithrilSmith.Collect(orders, index, weapon, Pack(member));
                party = FieldInventory.Replace(party, [FieldInventory.WithLoadout(member, received.Pack)],
                    custody.WithMithrilOrders(received.Orders));
                return delivery with { Phase = BattleEquipment.IsEligible(member.Deployment!.Definition, weapon)
                    ? Equip : Carried, ItemSlot = received.ItemSlot };
            }

            SmithOffer Wear()
            {
                var member = Member(offer.Member!.Value);
                var actor = member.Deployment!.Definition;
                var pack = Pack(member);
                int slot = offer.ItemSlot!.Value;
                if (pack.Items[slot] != offer.Weapon || !BattleEquipment.IsEligible(actor, offer.Weapon!.Value))
                    throw new BattleRuleException("smith-stale-slot", "pack.slot");
                BattleEquipment.ValidateLoadout(actor, pack);
                int old = BattleEquipment.EquippedSlot(actor, pack);
                bool blocked = old is >= 0 and < 4 && BattleEquipment.WornCurse(actor, pack.Items[old]);
                var worn = blocked ? pack : BattleEquipment.Equip(actor, pack, slot);
                party = FieldInventory.Replace(party, [FieldInventory.WithLoadout(member, worn, refresh: true)]);
                return offer with { Phase = blocked ? Blocked :
                    BattleEquipment.WornCurse(actor, worn.Items[slot]) ? Cursed : Equipped };
            }
        }
        catch (BattleRuleException error)
        {
            return BattleCommandDispatcher.Reject(current, error.Code, error.Field, error.Unsupported);
        }
    }

    private static BattleRuleException Invalid() => new("invalid-service-selection", "service");
}
