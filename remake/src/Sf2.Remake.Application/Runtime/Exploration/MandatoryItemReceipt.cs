using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Application.Runtime.Exploration;

public enum MandatoryItemPhase { Member, Slot, Confirm, Result }
public sealed record MandatoryItemWait(WaitToken Token, byte Item, MandatoryItemPhase Phase = MandatoryItemPhase.Member,
    ActorRef? Member = null, int? Slot = null, ushort? Word = null, bool Received = false) : ProgramWait(Token);
public abstract record MandatoryItemCommand(WaitToken Wait) : SessionCommand;
public sealed record SelectMandatoryItemMember(WaitToken Wait, ActorRef Member) : MandatoryItemCommand(Wait);
public sealed record SelectMandatoryItemSlot(WaitToken Wait, int Slot, ushort ExpectedWord) : MandatoryItemCommand(Wait);
public sealed record AnswerMandatoryItem(WaitToken Wait, bool Accept) : MandatoryItemCommand(Wait);
public sealed record BackMandatoryItem(WaitToken Wait) : MandatoryItemCommand(Wait);

public static class MandatoryItemQuery
{
    public static FieldActionChoices Query(ScenarioDefinition definition, SessionSnapshot current, ActorRef actor) =>
        FieldInventory.Query(definition, current, actor, FieldItemCaller.MandatoryReceipt);
}

// One story-owned service. Capacity is examined only on entry, never after a rare discard.
internal static class MandatoryItemReceipt
{
    internal static (ActiveSessionState Active, StoryState Story) Begin(ScenarioDefinition definition,
        SessionSnapshot current, byte item, WaitToken token)
    {
        if (current.Exploration is null || definition.FieldPreparation?.Items.ContainsKey(item) != true)
            throw new BattleRuleException("mandatory-item-unsupported", "program.item", true);
        var recipient = FieldStoryInventory.Recipient(definition, current);
        var wait = new MandatoryItemWait(token, item);
        if (recipient is null)
            return (current.Active, current.Story.Copy(current.Story.Cursor, wait, clearItemReceipt: true));
        int identity = Identity(recipient);
        return (FieldStoryInventory.Add(definition, current, recipient.Carried.Actor, item),
            current.Story.Copy(current.Story.Cursor,
                wait with { Phase = MandatoryItemPhase.Result, Member = recipient.Carried.Actor, Received = true },
                itemReceipt: new(identity, item)));
    }

    internal static SessionResult Submit(ScenarioDefinition definition, SessionSnapshot current,
        SessionCommand command, SessionRules rules)
    {
        var supplied = command switch { MandatoryItemCommand service => service.Wait, Acknowledge ack => ack.Wait, _ => (WaitToken?)null };
        if (current.Exploration is not { } field || current.Story.Wait is not MandatoryItemWait wait || supplied != wait.Token)
            return BattleCommandDispatcher.Reject(current, "stale-or-wrong-service", "wait");
        List<SessionObservation> observations = [];
        var next = wait with { Token = new(current.ObservationSequence + 1) };
        var party = field.Party;
        var receipt = current.Story.ItemReceipt;
        try
        {
            switch (command)
            {
                case SelectMandatoryItemMember selected when wait.Phase == MandatoryItemPhase.Member:
                    var member = FieldInventory.Member(definition, current, selected.Member, FieldItemCaller.MandatoryReceipt);
                    _ = Identity(member);
                    next = next with { Phase = MandatoryItemPhase.Slot, Member = selected.Member };
                    break;
                case SelectMandatoryItemSlot selected when wait.Phase == MandatoryItemPhase.Slot:
                    // Prepare validates protection, worn curse, the live word and custody, without publishing.
                    _ = FieldInventory.Prepare(definition, current,
                        new FieldDrop(wait.Member!.Value, selected.Slot, selected.ExpectedWord), FieldItemCaller.MandatoryReceipt);
                    next = next with { Phase = MandatoryItemPhase.Confirm, Slot = selected.Slot, Word = selected.ExpectedWord };
                    break;
                case AnswerMandatoryItem answer when wait.Phase == MandatoryItemPhase.Confirm:
                    if (!answer.Accept) { next = Selection(next); break; }
                    var owner = FieldInventory.Member(definition, current, wait.Member!.Value, FieldItemCaller.MandatoryReceipt);
                    int identity = Identity(owner);
                    party = FieldInventory.Prepare(definition, current,
                        new FieldDrop(wait.Member.Value, wait.Slot!.Value, wait.Word!.Value), FieldItemCaller.MandatoryReceipt);
                    bool rare = definition.FieldPreparation!.Items[(byte)(wait.Word.Value & 127)].Rare;
                    if (!rare)
                    {
                        var removed = party.Actors.Single(row => row.Actor == wait.Member.Value);
                        var loadout = removed.SourceLoadout ?? removed.Progress!.SourceLoadout!;
                        party = FieldInventory.Replace(party, [FieldInventory.WithLoadout(removed, BattleInventory.Add(loadout, wait.Item))]);
                        receipt = new(identity, wait.Item);
                    }
                    next = next with { Phase = MandatoryItemPhase.Result, Received = !rare };
                    break;
                case BackMandatoryItem when wait.Phase != MandatoryItemPhase.Result:
                    next = Selection(next);
                    break;
                case Acknowledge when wait.Phase == MandatoryItemPhase.Result:
                    if (!wait.Received) { next = Selection(next); break; }
                    var resumed = ProgramRunner.Commit(current, current.Active,
                        current.Story.Copy(ProgramRunner.Next(current.Story.Cursor!.Value)), observations, "mandatory-item-received");
                    return ProgramRunner.Run(definition, resumed, observations, rules);
                default:
                    return BattleCommandDispatcher.Reject(current, "invalid-service-selection", "item");
            }
            var changed = ProgramRunner.Commit(current, new ActiveExploration(field.WithParty(party)),
                current.Story.Copy(current.Story.Cursor, next, itemReceipt: receipt), observations,
                ReferenceEquals(party, field.Party) ? "mandatory-item-selection" : "mandatory-item-discard");
            return ProgramRunner.Result(changed, observations);
        }
        catch (BattleRuleException error)
        {
            return new(current, [], error.Unsupported ? SessionStopReason.Unsupported : SessionStopReason.Rejected,
                new(error.Unsupported ? SessionFailureKind.UnsupportedCapability : SessionFailureKind.IllegalCommand,
                    error.Code, error.Field, error.Code.Replace('-', ' ')));
        }
    }

    private static MandatoryItemWait Selection(MandatoryItemWait wait) =>
        new(wait.Token, wait.Item);

    private static int Identity(PartyMemberDetails member) =>
        member.Deployment?.Initialization?.AllyPartyMember
        ?? throw new BattleRuleException("field-recipient-identity", "program.item", true);
}
