using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Application.Runtime.Exploration;

public enum SmithPhase
{
    Introduction, Pending, MoreWork, Holder, Material, WrongMaterial, Customer, Unpromoted, Ineligible,
    Confirm, Declined, InsufficientGold, Paid, Another, Limit, Recipient, Full, Carry, Equip,
    Carried, Equipped, Cursed, Blocked
}

// Member is the customer during placement and the recipient during delivery.
// Only an already mature delivery has an order slot and weapon.
public sealed record SmithOffer(SmithPhase Phase, ActorRef? Holder = null, int? MaterialSlot = null,
    ActorRef? Member = null, byte? ClassId = null, int? OrderSlot = null, byte? Weapon = null, int? ItemSlot = null)
{
    public uint Price => MithrilSmith.Price;
}

public sealed record SmithMessage(int Text, IReadOnlyList<DisplayNameBinding> Names);

public sealed record SmithWait(WaitToken Token, SmithOffer Offer, IReadOnlyList<ActorRef> Members,
    IReadOnlyList<SmithMessage> Messages) : ProgramWait(Token)
{
    internal MithrilOrders Ready { get; init; } = MithrilOrders.None;
    public SmithPhase Phase => Offer.Phase;
    // Keep the four raw words, including holes and flags, for SelectSmithMaterial.
    public IReadOnlyList<ushort> MaterialPack { get; internal init; } = [];

    internal static SmithWait Project(ScenarioDefinition definition, SessionSnapshot current, WaitToken token,
        SmithOffer offer, MithrilOrders ready, IReadOnlyList<PartyMemberDetails> members)
    {
        var choices = offer.Phase switch
        {
            SmithPhase.Holder => members.Where(m => FieldInventory.Loadout(m).Items.Any(word => (word & 127) != 127)),
            SmithPhase.Customer or SmithPhase.Recipient => members,
            _ => [],
        };
        int[] texts = offer.Phase switch
        {
            SmithPhase.Introduction => [195],
            SmithPhase.Pending => [206],
            SmithPhase.MoreWork or SmithPhase.Another => [196],
            SmithPhase.Holder or SmithPhase.Material => [199],
            SmithPhase.WrongMaterial => [200],
            SmithPhase.Customer => [201],
            SmithPhase.Unpromoted => [211],
            SmithPhase.Ineligible => [212],
            SmithPhase.Confirm => [202],
            SmithPhase.Declined => [197],
            SmithPhase.InsufficientGold => [203],
            SmithPhase.Paid => [204, 205],
            SmithPhase.Limit => [210],
            SmithPhase.Recipient when current.Story.Wait is SmithWait { Phase: SmithPhase.Full or SmithPhase.Carry } => [166],
            SmithPhase.Recipient => [207, 166],
            SmithPhase.Full => [208],
            SmithPhase.Carry => [167],
            SmithPhase.Equip => [173],
            SmithPhase.Carried => [209],
            SmithPhase.Equipped => [174],
            SmithPhase.Cursed => [175],
            SmithPhase.Blocked => [176, 209],
            _ => throw new ArgumentOutOfRangeException(nameof(offer)),
        };
        return new(token, offer, Array.AsReadOnly(choices.Select(m => m.Carried.Actor).ToArray()),
            Array.AsReadOnly(texts.Select(Message).ToArray()))
        {
            Ready = ready,
            MaterialPack = offer.Phase == SmithPhase.Material
                ? FieldInventory.Loadout(members.Single(m => m.Carried.Actor == offer.Holder)).Items : [],
        };

        SmithMessage Message(int text)
        {
            List<DisplayNameBinding> names = [];
            if (definition.Exploration!.TextTokens.TryGetValue(text, out var tokens))
                for (int i = 0; i < tokens.Count; i++)
                {
                    if (tokens[i].Kind == ExplorationTextTokenKind.ItemName && offer.Weapon is { } item)
                        names.Add(new(i, null, definition.PrivateDefinitions!.Items[item].DisplayName, null, ItemId: item));
                    if (tokens[i].Kind == ExplorationTextTokenKind.MemberName && offer.Member is { } actor &&
                        members.Single(m => m.Carried.Actor == actor).Deployment!.Initialization?.AllyPartyMember is { } id)
                        names.Add(new(i, id, CharacterNames.Member(definition, new Dictionary<string, string>(), id),
                            current.Story.Names.GetValueOrDefault(actor.Value), actor));
                }
            return new(text, names.AsReadOnly());
        }
    }
}

public abstract record SmithCommand(WaitToken Wait) : SessionCommand;
public sealed record SelectSmithMember(WaitToken Wait, SmithOffer Offer, ActorRef Member) : SmithCommand(Wait);
public sealed record SelectSmithMaterial(WaitToken Wait, int Slot, ushort Word) : SmithCommand(Wait);
public sealed record AnswerSmith(WaitToken Wait, SmithOffer Offer, bool Accept) : SmithCommand(Wait);
public sealed record BackSmith(WaitToken Wait) : SmithCommand(Wait);
public sealed record ContinueSmith(WaitToken Wait) : SmithCommand(Wait);
