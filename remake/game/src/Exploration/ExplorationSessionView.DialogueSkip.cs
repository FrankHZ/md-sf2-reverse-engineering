using Godot;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;

namespace Sf2.Remake.GodotAdapter.Exploration;

public sealed partial class ExplorationSessionView
{
    private bool _dialogueSkipRequiresRelease;
    private WaitToken? _dialogueDeliveryWait;
    private ulong _dialogueDeliveryDeadline;

    internal bool BlocksDialogueSkipInput =>
        _dialogueSkipRequiresRelease || OwnsDialogueSkip;

    private bool OwnsDialogueSkip => _session?.Current is { Exploration: not null, Story.SegmentSkip: not null };

    internal void ReleaseDialogueSkipInput()
    {
        if (_input is not null && GetWindow().HasFocus() && !ChoiceButtonsHeld)
            _dialogueSkipRequiresRelease = false;
    }

    private bool CanRequestDialogueSkip => _session is not null && !IsOpeningSequence && !_handedOff &&
        !_battleHandoffPending && !PartyMenuOpen && !MenuEntryPending && PresentationFailure is null &&
        IsVisibleInTree() && CanProcess() && GetWindow().HasFocus() && !_dialogueSkipRequiresRelease &&
        DialogueSegmentSkip.Eligible(_session.Current);

    private void BeginDialogueSkip(WaitToken token)
    {
        _dialogueSkipRequiresRelease = true;
        _skipRequiresRelease = true;
        _choiceRequiresRelease = true;
        _readingConfirmation = null;
        _joinMusicConfirmation = null;
        _choicePointer.Suspend();
        _movementHold.Clear(_input);
        CancelFieldWait();
        _input.DisarmAcceleration();
        _tickTime = 0;
        Send(new SkipDialogueSegment(token));
    }

    internal void SuspendDialogueSkip()
    {
        if (!OwnsDialogueSkip) return;
        _dialogueSkipRequiresRelease = true;
        Send(new CancelDialogueSegmentSkip());
    }

    private bool DriveDialogueSkip(double delta)
    {
        var current = _session!.Current;
        if (current.Story.SegmentSkip is null) return false;
        if (!GetWindow().HasFocus())
        {
            SuspendDialogueSkip();
            return true;
        }

        if (DialogueSegmentSkip.RequiresDelivery(current))
        {
            ulong now = Time.GetTicksMsec();
            if (_dialogueDeliveryDeadline == 0 || _dialogueDeliveryWait != current.Story.Wait?.Token)
            {
                _dialogueDeliveryWait = current.Story.Wait?.Token;
                _dialogueDeliveryDeadline = now + 60_000;
            }
            if (now < _dialogueDeliveryDeadline)
            {
                if (NeedsTicks(current) && current.Story.Wait is not (DialogueWait or W1TextWait or FieldTextWait))
                    AdvanceProgramTime(delta);
                return true;
            }
            Send(new CancelDialogueSegmentSkip(DeliveryTimedOut: true));
        }
        else Send(new AdvanceDialogueSegmentSkip());
        _tickTime = 0;
        return true;
    }

    private void ObserveDialogueSkipEnd(SessionSnapshot before, SessionSnapshot after)
    {
        bool ended = before.Story.SegmentSkip is not null && after.Story.SegmentSkip is null ||
            before.Story.EntrySkip is not null && after.Story.EntrySkip is null;
        if (!ended) return;
        _dialogueDeliveryDeadline = 0;
        if (ChoiceButtonsHeld)
        {
            _dialogueSkipRequiresRelease = true;
            _skipRequiresRelease = true;
            _choiceRequiresRelease = true;
        }
    }
}
