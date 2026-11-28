using Sf2.Remake.Application.Runtime.Exploration;

namespace Sf2.Remake.Application.Runtime;

public abstract record DialogueSegmentSkipCommand : SessionCommand;
public sealed record SkipDialogueSegment(WaitToken Wait) : DialogueSegmentSkipCommand;
public sealed record AdvanceDialogueSegmentSkip : DialogueSegmentSkipCommand;
public sealed record CancelDialogueSegmentSkip(bool DeliveryTimedOut = false) : DialogueSegmentSkipCommand;
