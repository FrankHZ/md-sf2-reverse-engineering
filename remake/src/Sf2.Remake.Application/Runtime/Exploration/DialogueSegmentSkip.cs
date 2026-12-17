using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Battles;

namespace Sf2.Remake.Application.Runtime.Exploration;

public sealed record DialogueSegmentSkipState(int Operations = 0);

// The session drives existing reducers. The host still delivers animation, resources and audio.
public static class DialogueSegmentSkip
{
    public static bool Eligible(SessionSnapshot current) =>
        current.Story is { Cursor: not null, EntrySkip: null, SegmentSkip: null } &&
        current.StopReason is SessionStopReason.PresentationWait or SessionStopReason.SimulationWait &&
        (current.BattleRound is { Program: true } && current.Story.Wait is DialogueWait ||
         current.Exploration is not null && current.Story.Wait is (DialogueWait or W1TextWait or FieldTextWait) &&
         current.Story.Continuation switch
         {
             ProgramContinuation.FieldInput or ProgramContinuation.MapLoaded =>
                 current.Story.EnteringBattle is null && current.Story.EventCaller is not CaravanEntryContext,
             ProgramContinuation.VictoryProgramFinished or ProgramContinuation.DefeatProgramFinished or
                 ProgramContinuation.DefeatedProgramFinished or ProgramContinuation.OutcomeMapLoaded =>
                 current.Story.EnteringBattle?.Outcome is not null && current.Story.OutcomeReturn is not null,
             _ => false,
         });

    internal static bool IsDecision(ProgramWait? wait) =>
        wait is ChoiceWait or NameWait or ChurchWait or ShopWait or SmithWait or CaravanWait or MandatoryItemWait;

    public static bool RequiresDelivery(SessionSnapshot current) =>
        current.Story.Wait is PresentationWait or MusicWait or FullFadeWait or NodWait or
            ScenePaletteWait or EntitySpriteWait or EntitySetSpriteWait ||
        current.Exploration?.AllEntities.Any(actor => actor.WaitingForSprite && actor.SpriteReady != actor.SpriteRequest) == true;

    internal static SessionSnapshot Stop(SessionSnapshot current, List<SessionObservation> observations, string reason) =>
        current.Story.SegmentSkip is null ? current : ProgramRunner.Stop(ProgramRunner.Commit(current, current.Active,
            current.Story.Copy(current.Story.Cursor, current.Story.Wait, clearSegmentSkip: true), observations,
            "dialogue-skip-stopped", reason), current.StopReason);

    internal static SessionResult Progress(SessionSnapshot before, SessionResult result)
    {
        var current = result.Snapshot;
        if (current.Story.SegmentSkip is not { } skip) return result;
        string? stop = result.Failure is { Kind: not SessionFailureKind.IllegalCommand } failure ? failure.Code
            : IsDecision(current.Story.Wait) ? "decision"
            : result.Failure is null && current.Revision != before.Revision && skip.Operations + 1 >= BattleEntrySkip.RequestOperations
                ? "operation-budget" : null;
        if (stop is not null)
        {
            var observations = result.Observations.ToList();
            return result with { Snapshot = Stop(current, observations, stop), Observations = observations.AsReadOnly() };
        }
        if (result.Failure is null && current.Revision != before.Revision)
            return result with { Snapshot = current.WithStory(current.Story.Copy(current.Story.Cursor, current.Story.Wait,
                segmentSkip: skip with { Operations = skip.Operations + 1 })) };
        return result;
    }

    internal static SessionResult Submit(ScenarioDefinition definition, SessionSnapshot current,
        DialogueSegmentSkipCommand command, SessionRules rules)
    {
        List<SessionObservation> observations = [];
        if (command is SkipDialogueSegment start)
        {
            if (!Eligible(current) || current.Story.Wait?.Token != start.Wait)
                return Reject(current, "dialogue-skip-unavailable");
            var story = current.Story.Copy(current.Story.Cursor, current.Story.Wait, segmentSkip: new());
            return ProgramRunner.Result(ProgramRunner.Stop(ProgramRunner.Commit(current, current.Active, story,
                observations, "dialogue-skip-requested"), current.StopReason), observations);
        }
        if (current.Story.SegmentSkip is null) return Reject(current, "dialogue-skip-inactive");
        if (command is CancelDialogueSegmentSkip cancel)
            return ProgramRunner.Result(Stop(current, observations, cancel.DeliveryTimedOut ? "delivery-timeout" : "cancelled"), observations);
        if (command is not AdvanceDialogueSegmentSkip) return Reject(current, "dialogue-skip-command");

        List<ProgramControlRead> reads = [];
        for (int index = 0; index < BattleEntrySkip.BatchOperations && current.Story.SegmentSkip is not null; index++)
        {
            if (RequiresDelivery(current)) break;
            var next = NextCommand(current);
            if (next is null)
            {
                current = Stop(current, observations, "unhandled-wait");
                break;
            }
            var result = Progress(current, ExplorationDispatcher.Submit(definition, current, next, rules, skippedDelivery: true));
            observations.AddRange(result.Observations);
            reads.AddRange(result.ProgramControlReads ?? []);
            if (result.Failure is { } failure)
                return result with { Snapshot = Stop(result.Snapshot, observations, failure.Code),
                    Observations = observations.AsReadOnly(), ProgramControlReads = reads.AsReadOnly() };
            if (result.Snapshot.Revision == current.Revision)
            {
                current = Stop(current, observations, "no-progress");
                break;
            }
            current = result.Snapshot;
        }
        return ProgramRunner.Result(current, observations) with { ProgramControlReads = reads.AsReadOnly() };
    }

    private static SessionCommand? NextCommand(SessionSnapshot current)
    {
        var wait = current.Story.Wait;
        if (current.NeedsFieldWindowService) return new AdvanceSimulation(wait!.Token);
        return wait switch
        {
            DialogueWait text => new Acknowledge(text.Token),
            W1TextWait { Revealed: false } text => new CompleteTextReveal(text.Token),
            W1TextWait { AtInput: true } text when current.CanWaitForText => new Acknowledge(text.Token),
            FieldTextWait { LogicalDone: true, Revealed: false } text => new CompleteTextReveal(text.Token),
            FieldTextWait { LogicalDone: true } text when current.CanWaitForText => new Acknowledge(text.Token),
            FieldTextWait { LogicalDone: false } or ViewWait or TextCloseWait or PortraitMovementWait or PortraitPoseWait or
                TickWait or EntityWait { PendingMove: null } or PhysicalEntityWait or PositionFlashWait or
                EntityEventFacingWait or ZoneArrivalWait => new AdvanceSimulation(wait.Token),
            null when current.Story.Cursor is not null => new AdvanceSimulation(),
            _ => null,
        };
    }

    private static SessionResult Reject(SessionSnapshot current, string code) =>
        BattleCommandDispatcher.Reject(current, code, "command");
}
