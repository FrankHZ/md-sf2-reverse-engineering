using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Application.Runtime.Exploration;

public sealed record OpenAdventureDepot : SessionCommand;
public enum DepotAction { Look, Deposit, Derive, Drop }
public sealed record ChooseDepot(WaitToken Wait, DepotAction Action) : CaravanCommand(Wait);
public sealed record SelectDepotItem(WaitToken Wait, int Index, DepotStack Expected) : CaravanCommand(Wait);
public sealed record SelectDepotSlot(WaitToken Wait, int Slot, ushort ExpectedWord) : CaravanCommand(Wait);

internal static class CaravanDepotService
{
    internal static SessionResult Open(ScenarioDefinition definition, SessionSnapshot current)
    {
        if (CaravanDepotQuery.Entry(definition, current) != DepotEntry.Available)
            return BattleCommandDispatcher.Reject(current, "depot-unavailable", "field");
        List<SessionObservation> observations = [];
        var wait = new CaravanWait(new(current.ObservationSequence + 1), CaravanPhase.DepotMenu,
            CaravanAction.Depot) { FromAdventure = true };
        var opened = ProgramRunner.Commit(current, current.Active, current.Story.Copy(null, wait),
            observations, "adventure-depot-opened");
        return ProgramRunner.Result(opened, observations);
    }

    internal static SessionResult Submit(ScenarioDefinition definition, SessionSnapshot current,
        CaravanCommand command, CaravanWait wait)
    {
        var field = current.Exploration!;
        var party = field.Party;
        var next = wait with { Token = new(current.ObservationSequence + 1) };
        if (command is BackCaravan && wait.Phase == CaravanPhase.DepotMenu)
        {
            List<SessionObservation> returned = [];
            if (wait.FromAdventure)
            {
                var exited = ProgramRunner.Commit(current, current.Active, current.Story.Copy(null),
                    returned, "adventure-depot-closed");
                return ProgramRunner.Result(ProgramRunner.Stop(exited, SessionStopReason.PlayerInput), returned);
            }
            var closed = ProgramRunner.Commit(current, current.Active,
                current.Story.Copy(current.Story.Cursor, new CaravanWait(next.Token)), returned, "caravan-selection");
            return ProgramRunner.Result(closed, returned);
        }
        try
        {
            var custody = party.ItemCustody ?? throw new BattleRuleException("depot-unavailable", "party.itemCustody", true);
            switch (command)
            {
                case ChooseDepot choose when wait.Phase == CaravanPhase.DepotMenu && wait.Allows(choose.Action):
                    next = Start(next, choose.Action, custody);
                    break;
                case SelectCaravanMember selected when wait.Phase == CaravanPhase.DepotMember:
                    var donor = Member(definition, current, selected.Member);
                    next = next with { Member = selected.Member, Phase = CaravanPhase.DepotSlot };
                    if (Loadout(donor).Items.All(word => (word & 127) == 127))
                        next = next with { Phase = CaravanPhase.DepotResult, DepotResult = "empty-pack" };
                    break;
                case SelectDepotSlot selected when wait.Phase == CaravanPhase.DepotSlot:
                    var member = Member(definition, current, wait.Member!.Value);
                    CheckOutgoing(selected.ExpectedWord);
                    var deposited = CaravanInventory.Deposit(Loadout(member), custody.Depot, selected.Slot,
                        selected.ExpectedWord, CaravanDepotQuery.Cursed(definition, selected.ExpectedWord));
                    party = FieldInventory.Replace(party, [FieldInventory.WithLoadout(member, deposited.Pack, refresh: true)],
                        custody.WithDepot(deposited.Depot));
                    next = next with { Phase = CaravanPhase.DepotResult, DepotResult = "deposited",
                        Stack = new(BattleInventory.Unequipped(selected.ExpectedWord), 1) };
                    break;
                case SelectDepotItem selected when wait.Phase == CaravanPhase.DepotIndex:
                    ushort stored = custody.Depot.Selected(selected.Index, selected.Expected);
                    var terms = CheckItem(stored);
                    next = next with { DepotIndex = selected.Index, Stack = selected.Expected };
                    next = wait.DepotAction switch
                    {
                        DepotAction.Look => next with { Phase = CaravanPhase.DepotLook },
                        DepotAction.Derive => next with { Phase = CaravanPhase.DepotRecipient },
                        DepotAction.Drop when terms.Unsellable => next with { Phase = CaravanPhase.DepotResult, DepotResult = "unsellable" },
                        DepotAction.Drop => next with { Phase = CaravanPhase.DepotConfirm },
                        _ => throw new BattleRuleException("depot-action", "depot"),
                    };
                    break;
                case SelectCaravanMember selected when wait.Phase == CaravanPhase.DepotRecipient:
                    var recipient = Member(definition, current, selected.Member);
                    next = next with { Member = selected.Member };
                    if (Loadout(recipient).Items.All(word => (word & 127) != 127))
                        next = next with { Phase = CaravanPhase.DepotExchange };
                    else
                        Retrieve(recipient);
                    break;
                case SelectDepotSlot selected when wait.Phase == CaravanPhase.DepotExchange:
                    Retrieve(Member(definition, current, wait.Member!.Value), selected.Slot, selected.ExpectedWord);
                    break;
                case AnswerCaravan answer when wait.Phase == CaravanPhase.DepotConfirm:
                    if (answer.Accept)
                    {
                        var stack = wait.Stack!.Value;
                        var removed = CaravanInventory.Drop(custody.Depot, custody.Deals, wait.DepotIndex!.Value, stack,
                            CaravanDepotQuery.Terms(definition, (byte)(stack.Word & 127)));
                        party = FieldInventory.Replace(party, [], new(custody.OnceFlags, removed.Deals, removed.Depot));
                        next = next with { Phase = CaravanPhase.DepotResult, DepotResult = "dropped" };
                    }
                    else
                        next = Start(next, DepotAction.Drop, custody);
                    break;
                case ContinueCaravan when wait.Phase is CaravanPhase.DepotResult or CaravanPhase.DepotLook:
                    next = wait.DepotResult == "empty"
                        ? Menu(next) : Start(next, wait.DepotAction!.Value, custody);
                    break;
                case BackCaravan:
                    next = wait.Phase switch
                    {
                        CaravanPhase.DepotSlot => Start(next, DepotAction.Deposit, custody),
                        CaravanPhase.DepotRecipient or CaravanPhase.DepotConfirm or CaravanPhase.DepotLook => Start(next, wait.DepotAction!.Value, custody),
                        CaravanPhase.DepotExchange => next with { Phase = CaravanPhase.DepotRecipient, Member = null },
                        CaravanPhase.DepotResult => wait.DepotResult == "empty"
                            ? Menu(next) : Start(next, wait.DepotAction!.Value, custody),
                        _ => Menu(next),
                    };
                    break;
                default:
                    return BattleCommandDispatcher.Reject(current, "invalid-service-selection", "depot");
            }
            List<SessionObservation> observations = [];
            var changed = ProgramRunner.Commit(current, new ActiveExploration(field.WithParty(party)),
                current.Story.Copy(current.Story.Cursor, next), observations,
                ReferenceEquals(party, field.Party) ? "caravan-selection" : "caravan-depot");
            return ProgramRunner.Result(changed, observations);

            void CheckOutgoing(ushort word)
            {
                CheckItem(word);
                if (wait.FromAdventure && (word & 127) == 61 && !current.Story.Flags.Contains(518))
                    throw new BattleRuleException("depot-sword-needed", "item.word");
            }

            BattleDiscardItem CheckItem(ushort word)
            {
                var terms = CaravanDepotQuery.Terms(definition, (byte)(word & 127));
                if (!CaravanDepotQuery.Supported(definition, word))
                    throw new BattleRuleException("depot-item", "item.word");
                return terms;
            }

            void Retrieve(PartyMemberDetails recipient, int? slot = null, ushort? word = null)
            {
                var stack = wait.Stack!.Value;
                _ = CaravanDepotQuery.Terms(definition, (byte)(stack.Word & 127));
                if (word is { } returned)
                    CheckOutgoing(returned);
                var retrieved = CaravanInventory.Derive(Loadout(recipient), custody.Depot, wait.DepotIndex!.Value,
                    stack, slot, word, word is { } outgoing && CaravanDepotQuery.Cursed(definition, outgoing));
                party = FieldInventory.Replace(party, [FieldInventory.WithLoadout(recipient, retrieved.Pack, refresh: slot.HasValue)],
                    custody.WithDepot(retrieved.Depot));
                next = next with { Phase = CaravanPhase.DepotResult, DepotResult = "derived", ItemWord = word };
            }
        }
        catch (BattleRuleException error)
        {
            return new(current, [], error.Unsupported ? SessionStopReason.Unsupported : SessionStopReason.Rejected,
                new(error.Unsupported ? SessionFailureKind.UnsupportedCapability : SessionFailureKind.IllegalCommand,
                    error.Code, error.Field, error.Code.Replace('-', ' ')));
        }
    }

    private static CaravanWait Menu(CaravanWait next) =>
        new(next.Token, CaravanPhase.DepotMenu, CaravanAction.Depot) { FromAdventure = next.FromAdventure };

    private static CaravanWait Start(CaravanWait next, DepotAction action, BattleItemCustody custody)
    {
        var wait = Menu(next) with { DepotAction = action };
        if (action == DepotAction.Deposit)
            return wait with { Phase = CaravanPhase.DepotMember };
        return custody.Depot.Count == 0
            ? wait with { Phase = CaravanPhase.DepotResult, DepotResult = "empty" }
            : wait with { Phase = CaravanPhase.DepotIndex };
    }

    private static PartyMemberDetails Member(ScenarioDefinition definition, SessionSnapshot current, int member) =>
        PartyDetailsQuery.Query(definition, current)!.Members.SingleOrDefault(row =>
            row.Deployment?.Initialization?.AllyPartyMember == member && row.Carried.Initialized != false)
        ?? throw new BattleRuleException("caravan-member-unavailable", "party.member");

    private static BattleSourceLoadout Loadout(PartyMemberDetails member)
    {
        var pack = FieldInventory.Loadout(member);
        if (pack.Items.Count != 4 || pack.Items.Any(word => word > 511))
            throw new BattleRuleException("depot-loadout", "member.items");
        return pack;
    }
}
