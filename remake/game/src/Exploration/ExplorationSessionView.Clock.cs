using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Input;

namespace Sf2.Remake.GodotAdapter.Exploration;

public sealed partial class ExplorationSessionView
{
    internal bool IsOpeningSequence { get; init; }
    // A final span releases on reveal delivery. Input spans and overflowing pages need the reader.
    private bool AutomaticOpeningPlayback => IsOpeningSequence && _session is { } session &&
        session.Current.Story.Wait is not (DialogueWait or W1TextWait or ChoiceWait or FieldSearchWait or
            FieldTextWait { Phase: FieldTextPhase.Input }) && !_dialogueView.Panel.MoreBelow;
    internal string? OpeningFailure => PresentationFailure?.Code;
    private long _rateGeneration;
    internal bool CanAccelerate => _session is { } session && IsVisibleInTree() && CanProcess() && GetWindow().HasFocus() &&
        !MenuEntryPending && !PartyMenuOpen && !_handedOff && !_battleHandoffPending && PresentationFailure is null &&
        session.Current.StopReason is not (SessionStopReason.Unsupported or SessionStopReason.Faulted) &&
        session.Current.Story is { Ending: null, EntrySkip: null, SegmentSkip: null } && !SessionPresentationOwner.IsBattle(session.Current) &&
        !session.Current.CanWaitForText && !session.Current.CanWaitForChoice &&
        session.Current.Story.Wait is not (EndingCreditsWait or DialogueWait or W1TextWait or
            FieldSearchWait or ChurchWait or ShopWait or CaravanWait or MandatoryItemWait or ChoiceWait { Work: null } or ChoiceWait { Work.Automatic: false }) &&
        (session.Current.Story.Wait is not FieldTextWait { LogicalDone: true } || AutomaticOpeningPlayback);

    internal void SuspendPacing()
    {
        _guidance?.Hide();
        _dialogueView?.HideContextHint();
        _input?.AllowAcceleration(false);
        _tickTime = 0; _resumeAutomatic = true;
    }

    private void AdvanceProgramTime(double delta)
    {
        const double step = 1.0 / 60;
        _tickTime += delta;
        int ticks = (int)Math.Min(4, Math.Floor(_tickTime / step));
        // Keep only a fractional step. Mandatory work remains pending in the session.
        _tickTime %= step;
        if (ticks == 0) return;

        var token = _session!.Current.Story.Wait?.Token;
        Send(new AdvanceSimulation(token, ticks));
        var current = _session.Current;
        if (_handedOff || token != current.Story.Wait?.Token || !NeedsTicks(current) ||
            !current.NeedsFieldWindowService && (current.CanWaitAtInput || current.CanWaitForText || current.CanWaitForChoice))
            _tickTime = 0;
    }

    private static bool NeedsTicks(SessionSnapshot current) =>
        current.NeedsFieldWindowService || (current.Story.Wait switch
        {
            FieldSearchWait or SceneEndWait => false,
            EndingServiceWait => current.Story.Ending!.Running,
            EndingCreditsWait credits => credits.Running,
            EndingKissWait kiss => kiss.Phase == EndingKissPhase.Running,
            ScenePaletteWait palette => !palette.LogicalDone,
            MusicWait music => !music.LogicalDone,
            PresentationWait { Cue.Kind: PresentationCueKind.Sound or PresentationCueKind.PreviousMusic or
                PresentationCueKind.SoundFade or PresentationCueKind.SoundCut } when current.Story.TextSettings is not null => false,
            ChoiceWait { Work: { } choice } => choice.Automatic,
            NodWait nod => !nod.LogicalDone,
            FieldTextWait text => !text.LogicalDone,
            FullFadeWait fade => !fade.LogicalDone,
            _ => current.StopReason == SessionStopReason.SimulationWait ||
                current.Exploration?.AllEntities.Any(entity => entity.Busy || entity.Follower is not null) == true,
        });

    private double GameplayDelta(double delta)
    {
        _input.AllowAcceleration(CanAccelerate);
        if (_rateGeneration != _input.AccelerationGeneration)
        { _rateGeneration = _input.AccelerationGeneration; _tickTime = 0; }
        return delta * _input.AccelerationRate;
    }

    private Action<string?>? _menuEntry;
    private Guid _menuSession;
    private object? _menuMap;
    private int _menuSteps;
    internal bool MenuEntryPending => _menuEntry is not null;
    internal bool CanRequestFieldSave => _session?.Current.HasOrdinaryFieldTime == true && !PartyMenuOpen && !_battleMounted;

    internal bool BeginMenuEntry(Action<string?> completed)
    {
        if (PresentationFailure is { } failure) { completed(failure.Code); return true; }
        if (!CanRequestFieldSave || MenuEntryPending) return false;
        SuspendPacing();
        _movementHold.Clear(_input); CancelFieldWait();
        _menuSession = _session!.Current.SessionId;
        _menuMap = _session.Current.Exploration!.Definition;
        _menuSteps = 0; _menuEntry = completed;
        CheckMenuEntry();
        return true;
    }

    internal void CancelMenuEntry(string reason = "save-entry-cancelled") => FinishMenuEntry(reason);

    private void FinishMenuEntry(string? error)
    {
        var completed = _menuEntry;
        _menuEntry = null; _menuMap = null; _tickTime = 0;
        completed?.Invoke(error);
    }

    private void CheckMenuEntry()
    {
        if (!MenuEntryPending) return;
        var current = _session!.Current;
        if (PresentationFailure is { } failure) FinishMenuEntry(failure.Code);
        else if (current.SessionId != _menuSession || current.Exploration?.Definition != _menuMap || !current.HasOrdinaryFieldTime)
            FinishMenuEntry("save-entry-transition");
        else if (current.HasSettledFieldEntry) FinishMenuEntry(null);
        else if (_menuSteps >= 120) FinishMenuEntry("save-entry-budget");
    }

    // A directly returned zone still owns its arrival service. Only the walking clock
    // treats it as a step; interaction and save admission keep their session predicates.
    private static bool UsesWalkingClock(SessionSnapshot current) => current.HasOrdinaryFieldTime ||
        current.Story.Wait is ZoneArrivalWait { FieldMoveToken: not null };

    private void AdvanceOrdinaryTime(double delta)
    {
        try { ServiceOrdinaryTime(delta); }
        finally
        {
            // A final service can open a pausing menu or enter a scene. Project its
            // actors and camera together even when service exits at that boundary.
            // A retired field must never move the newly mounted battle camera.
            if (!_handedOff && !_battleHandoffPending && PresentationFailure is null)
                _presentation?.UpdateCamera(delta, _session!.Current);
        }
    }

    private void ServiceOrdinaryTime(double delta)
    {
        CheckMenuEntry();
        if (!CanProcess()) return;
        const double step = 1.0 / 60;
        _tickTime += delta;
        int due = (int)Math.Min(4, Math.Floor(_tickTime / step));
        // Keep only fractional debt: never catch up missed whole steps after a slow callback.
        _tickTime %= step;
        for (int i = 0; i < due; i++)
        {
            var before = _session!.Current;
            if (!UsesWalkingClock(before) || PresentationFailure is not null || !CanProcess() || _handedOff || _battleHandoffPending)
            { _tickTime = 0; return; }
            if (!MenuEntryPending && before.CanWaitAtInput &&
                _movementHold.Repeat(_input, before, Time.GetTicksUsec()) is { } direction)
                HandleAction(direction, repeating: true);
            // An action may publish a failure or hand off before its next service opportunity.
            // Never overwrite that result with a neutral step from the same callback.
            var afterAction = _session.Current;
            if (PresentationFailure is not null || _handedOff || _battleHandoffPending || !CanProcess() ||
                afterAction.SessionId != before.SessionId ||
                afterAction.Exploration?.Definition != before.Exploration?.Definition || !UsesWalkingClock(afterAction))
            { _tickTime = 0; return; }
            bool settling = MenuEntryPending;
            var result = Send(afterAction.CanWaitAtInput ? new WaitAtInput() :
                new AdvanceSimulation(afterAction.Story.Wait?.Token));
            if (settling) _menuSteps++;
            CheckMenuEntry();
            if (result.Failure is not null || _session.Current.SessionId != before.SessionId ||
                _session.Current.Exploration?.Definition != before.Exploration?.Definition ||
                !UsesWalkingClock(_session.Current) || !CanProcess() || _handedOff || _battleHandoffPending)
            { _tickTime = 0; return; }
            // A completed step may hand straight to the next held direction. Read live input
            // only after Observe has rejected story/transfer ownership; retain no queued Move.
            if (!MenuEntryPending && !afterAction.CanWaitAtInput && _session.Current.CanWaitAtInput &&
                _movementHold.Repeat(_input, _session.Current, Time.GetTicksUsec()) is { } nextDirection)
                HandleAction(nextDirection, repeating: true);
        }
    }
}
