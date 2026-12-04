using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime;

public enum SessionFailureKind { IllegalCommand, UnsupportedCapability, ContentError, InvariantFailure, AdapterError }
public sealed record SessionFailure(SessionFailureKind Kind, string Code, string Field, string Message);
public enum SessionStopReason { PlayerInput, PresentationWait, SimulationWait, BattleEnded, Rejected, Unsupported, Faulted }
public enum SessionMode { Exploration, Battle }
public enum BattleSelectionStage { Movement, ActionChoice, TargetChoice, CommitReady, EquipmentChoice, GiveItemChoice, GiveTargetChoice, GiveExchangeChoice, GiveCommitReady, DiscardItemChoice, DiscardCommitReady, SearchCommitReady }
public enum SessionAction { Stay, Heal, PhysicalAttack, Item, Retreat, AttackSpell, SupportSpell }

public abstract record SessionCommand;
public sealed record Move(ExplorationDirection Direction) : SessionCommand;
public sealed record ChooseAction(SessionAction Action) : SessionCommand;
public sealed record CommitBattleStay : SessionCommand;
public sealed record SelectBattleAction(BattleActionRef Action) : SessionCommand;
public sealed record SelectSpell(SpellRef Spell) : SessionCommand;
public sealed record SelectItem(int Slot) : SessionCommand;
public sealed record BeginDiscard : SessionCommand;
public sealed record SelectDiscardItem(int Slot) : SessionCommand;
public sealed record BeginGive : SessionCommand;
public sealed record SelectGiveItem(int Slot) : SessionCommand;
public sealed record SelectGiveReturn(int Slot) : SessionCommand;
public sealed record BeginEquipment : SessionCommand;
public sealed record SelectEquipment(int Slot) : SessionCommand;
public sealed record SelectTarget(ActorRef Target) : SessionCommand;
public sealed record Confirm : SessionCommand;
public sealed record Cancel : SessionCommand;
// Return from a provisional battle action without undoing the movement preview.
public sealed record ReturnToBattleActions : SessionCommand;
// Explicit operator action. Ordinary battle commands never request a debug outcome.
public sealed record DebugWinBattle : SessionCommand;
// One deliberate gameplay opportunity at an eligible settled field-input boundary.
public sealed record WaitAtInput : SessionCommand;
// One nonaccepting poll. W1 also polls on acceptance; the plain input-first helper does not.
public sealed record WaitForText(WaitToken Wait) : SessionCommand;
// The dedicated interrupt admits D3; an active reading Confirm also admits D1.
public sealed record InterruptTextDelay(WaitToken Wait) : SessionCommand
{
    public bool FromReadingConfirm { get; init; }
}
// Actual text delivery, independent of simulation opportunities and input polling.
public sealed record CompleteTextReveal(WaitToken Wait) : SessionCommand;
// A live healing-scene token advances one admitted source opportunity. Its cursor
// distinguishes mandatory work from an explicit neutral timed-input poll. Ordinary
// battle progression remains tokenless; field/plain-text eligibility is separate.
public sealed record AdvanceSimulation(WaitToken? Wait = null, int Ticks = 1) : SessionCommand;
public sealed record Interact(EntityRef Entity) : SessionCommand;
public sealed record Acknowledge(WaitToken Wait) : SessionCommand;
public sealed record CompletePresentation(WaitToken Wait, PresentationCueKind Kind) : SessionCommand;
public sealed record SubmitEndingDraw(WaitToken Wait, EndingPhase Phase) : SessionCommand;
public sealed record DeliverEndingCompletion(WaitToken Wait, CompletionResult Result) : SessionCommand;
public sealed record CompleteMusic(long Generation, string Cue) : SessionCommand;
public sealed record CompleteJoinMusicWait(WaitToken Wait) : SessionCommand
{
    // The next PreviousMusic cue owns stopping the finite stream and restoring the live stack.
    public static bool CanConfirm(SessionSnapshot current, ExplorationDefinition definition) =>
        current.Story.EntrySkip is null && current.Story.Wait is MusicWait helper &&
        current.Story.Music is { HistoryBound: true, EndStep: not null, DeliverySkipped: false } music &&
        helper.Generation == music.Generation &&
        definition.Visuals?.Audio.GetValueOrDefault(music.Cue)?.Command is 19 or 20 &&
        current.Story.Cursor is { } cursor && definition.Programs.TryGetValue(cursor.Program, out var program) &&
        program.Instructions.ElementAtOrDefault(cursor.Instruction + 1) is PresentCue { Kind: PresentationCueKind.PreviousMusic };
}
public sealed record EntitySpriteReady(int Slot, long Request) : SessionCommand;
// An explicit answer: authored direct choice, or a source choice's admitted Input phase.
public sealed record ChooseDialogue(WaitToken Wait, bool Yes) : SessionCommand;
public sealed record NameMember(WaitToken Wait, string Name) : SessionCommand;
// Held state gates entry/release only. PollChoice receives a fresh conditioned semantic mask.
public sealed record ChoiceHeldInput(WaitToken Wait, bool Held) : SessionCommand;
[Flags]
public enum ChoiceInput { None = 0, Up = 1, Down = 2, Left = 4, Right = 8, Cancel = 16, ConfirmC = 32, ConfirmA = 64 }
public sealed record PollChoice(WaitToken Wait, ChoiceInput Input = ChoiceInput.None) : SessionCommand;
public sealed record CommandEnvelope(Guid SessionId, long ExpectedRevision, ActorRef? Actor, SessionCommand Command);

public sealed class BattleSelection
{
    internal BattleSelection(ActorRef actor, BattleMovementPreview preview, BattleSelectionStage stage,
        SessionAction? action = null, SpellRef? spell = null, ActorRef? target = null, int? itemSlot = null, ushort? itemWord = null, int? equipmentSlot = null, int? returnSlot = null, ushort? returnWord = null)
    { Actor = actor; Preview = preview; Stage = stage; Action = action; Spell = spell; Target = target; ItemSlot = itemSlot; ItemWord = itemWord; EquipmentSlot = equipmentSlot; ReturnSlot = returnSlot; ReturnWord = returnWord; }
    public ActorRef Actor { get; }
    public BattleMovementPreview Preview { get; }
    public BattleSelectionStage Stage { get; }
    public SessionAction? Action { get; }
    public int? ItemSlot { get; }
    public ushort? ItemWord { get; }
    public int? EquipmentSlot { get; }
    public int? ReturnSlot { get; }
    public ushort? ReturnWord { get; }
    public SpellRef? Spell { get; }
    public ActorRef? Target { get; }
    // Confirm checks this preview against the movement grid. Gear can change at the
    // action menu without moving the actor back to the turn origin.
    internal bool StopExceedsCurrentMove(BattleActorState actor) =>
        Stage != BattleSelectionStage.Movement && Preview.Cost > actor.Move * 2;

    internal EngineBattleState AtConfirmedStop(EngineBattleState battle)
    {
        var actor = battle.GetActor(Actor);
        if (!StopExceedsCurrentMove(actor)) return battle;
        return battle.With(actors: battle.Actors.Select(member => member.Actor == Actor
            ? member.With(position: Preview.Destination) : member));
    }

    public BattleActionRef? ActionReference => Action switch
    {
        SessionAction.SupportSpell when Spell is { } support => new(BattleActionKind.SupportSpell, support),
        SessionAction.AttackSpell when Spell is { } damage => new(BattleActionKind.AttackSpell, damage),
        SessionAction.Heal when Spell is { } spell => new(BattleActionKind.Healing, spell),
        SessionAction.Retreat when Spell is { } retreat => new(BattleActionKind.Retreat, retreat),
        SessionAction.Item when ItemSlot is { } slot => new(BattleActionKind.Item, ItemSlot: slot),
        SessionAction.PhysicalAttack => new(BattleActionKind.Physical),
        SessionAction.Stay => new(BattleActionKind.Stay),
        _ => null,
    };
}

public abstract record ActiveSessionState;
public sealed record ActiveBattle(EngineBattleState Battle, BattleSelection? Selection, BattleSceneState? Scene = null,
    BattleMovementState? Movement = null, BattleRetreatState? Retreat = null, BattleRoundState? Round = null, BattleGiveState? Give = null, BattleDiscardState? Discard = null, BattleOutcomeKind? Outcome = null, BattleSearchState? Search = null) : ActiveSessionState;
public sealed record ActiveExploration(ExplorationState World) : ActiveSessionState;

public sealed class SessionSnapshot
{
    internal SessionSnapshot(Guid sessionId, long revision, long observationSequence,
        EngineBattleState battle, BattleSelection? selection, SessionStopReason stopReason)
        : this(sessionId, revision, observationSequence, new ActiveBattle(battle, selection), new StoryState(), stopReason) { }
    internal SessionSnapshot(Guid sessionId, long revision, long observationSequence,
        ActiveSessionState active, StoryState story, SessionStopReason stopReason)
    {
        SessionId = sessionId; Revision = revision; ObservationSequence = observationSequence;
        Active = active; Story = story; StopReason = stopReason;
    }
    public Guid SessionId { get; }
    public long Revision { get; }
    public long ObservationSequence { get; }
    public ActiveSessionState Active { get; }
    public StoryState Story { get; }
    public SessionMode Mode => Active is ActiveBattle ? SessionMode.Battle : SessionMode.Exploration;
    public bool ForbidsBattleSuspend => Active is ActiveBattle { Battle.Definition.Encounter: "battle-0" };
    public BattleOutcomeKind? BattleResult => (Active as ActiveBattle)?.Outcome;
    public bool HasBattleControl => Story.DefeatedScene is not { CompletedWorld: null } && BattleResult is null && Mode == SessionMode.Battle && Story.Cursor is null && Story.Wait is null && BattleScene is null && BattleMovement is null && BattleRetreat is null && BattleRound is null && BattleGive is null && BattleDiscard is null && BattleSearch is null;
    public bool CanDebugWinBattle => HasBattleControl && StopReason == SessionStopReason.PlayerInput &&
        Selection?.Stage == BattleSelectionStage.Movement;
    public BattleSearchState? BattleSearch => (Active as ActiveBattle)?.Search;
    public BattleDiscardState? BattleDiscard => (Active as ActiveBattle)?.Discard;
    public BattleGiveState? BattleGive => (Active as ActiveBattle)?.Give;
    public BattleRoundState? BattleRound => (Active as ActiveBattle)?.Round;
    public BattleRetreatState? BattleRetreat => (Active as ActiveBattle)?.Retreat;
    public BattleSceneState? BattleScene => (Active as ActiveBattle)?.Scene;
    // Scene entities retain their finished poses while the battle owns death/accounting work.
    public ExplorationState? BattleFieldScene => BattleScene is { IsFieldDeath: true }
        ? Story.DefeatedScene?.CompletedWorld : null;
    public BattleMovementState? BattleMovement => (Active as ActiveBattle)?.Movement;
    public EngineBattleState Battle => Active is ActiveBattle battle ? battle.Battle :
        throw new InvalidOperationException("The active mode is exploration.");
    public ExplorationState? Exploration => (Active as ActiveExploration)?.World;
    public byte CurrentRandomSeedCopy => (byte)((Active is ActiveBattle battle
        ? battle.Battle.ThinkingSeed : ((ActiveExploration)Active).World.Party.ThinkingSeed) >> 24);
    public BattleSelection? Selection => (Active as ActiveBattle)?.Selection;
    public SessionStopReason StopReason { get; }
    // Ordinary control includes a committed player step, but never a story/service caller.
    public bool HasOrdinaryFieldTime => Active is ActiveExploration field &&
        StopReason is SessionStopReason.PlayerInput or SessionStopReason.SimulationWait &&
        Story.Cursor is null && Story.Callers.Count == 0 && Story.EventCaller is null &&
        Story.Continuation == ProgramContinuation.FieldInput && Story.EnteringBattle is null &&
        Story.FieldPlayer is null && Story.EntrySkip is null && Story.Warp is null &&
        Story.ScriptWarp is null && !Story.BattleRequest && Story.TextWindow is ClosedTextWindow &&
        Story.PortraitWindow is not OpenPortraitWindow &&
        (Story.Wait is null || Story.Wait is EntityWait { AfterMotion: null } move && move.Entity == field.World.Player);

    public bool NeedsFieldWindowService => Story.Wait is (FieldSearchWait or FieldTextWait { LogicalDone: true }) &&
        Story.TextSettings is not null && Story.LogicalView is { HideWindows: true };

    // Transient entry readiness is independent of save recipes and discardable ambient scripts.
    public bool HasSettledFieldEntry => HasOrdinaryFieldTime && CanWaitAtInput &&
        !Exploration!.AllEntities.Any(entity => entity.Visible && (entity.WaitingForSprite ||
            entity.Follower is not null && (entity.Motion.IsMoving || entity.WaitingForMotion)));
    public bool CanWaitAtInput => Active is ActiveExploration field && StopReason == SessionStopReason.PlayerInput &&
        Story.Cursor is null && Story.Wait is null && Story.Callers.Count == 0 &&
        Story.Continuation == ProgramContinuation.FieldInput && Story.EnteringBattle is null &&
        Story.EventCaller is null && Story.TextWindow is ClosedTextWindow &&
        !field.World.PlayerEntity.Busy && !field.World.PlayerEntity.WaitingForSprite;
    public bool CanWaitForText => Story.ReturningFromBonus && StopReason == SessionStopReason.PresentationWait &&
        Story.Wait is FieldTextWait { Phase: FieldTextPhase.Input, Revealed: true } || Active is ActiveExploration field && StopReason == SessionStopReason.PresentationWait &&
        Story.Cursor is not null && Story.Wait is (DialogueWait { InputFirstEntityService: not null } or W1TextWait { AtInput: true, Revealed: true } or FieldTextWait { Phase: FieldTextPhase.Input, Revealed: true }) &&
        (Story.PortraitWindow is ClosedPortraitWindow || Story.Wait is FieldTextWait && ExplorationPortraitRunner.Admitted(Story)) && Story.TextWindow is OpenTextWindow &&
        (Story is { Continuation: ProgramContinuation.FieldInput, EnteringBattle: null } ||
            Story.Wait is FieldTextWait && (Story.Ending is { Mounted: true } || ExplorationTextRunner.MapInitialization(Story) || ExplorationTextRunner.BeforeBattle(Story) || ExplorationTextRunner.BattleReturn(Story))) &&
        (Story.Wait is W1TextWait or FieldTextWait || !field.World.PlayerEntity.Busy && !field.World.AllEntities.Any(entity => entity.WaitingForSprite));
    public bool CanWaitForChoice => Active is ActiveExploration && Story.Wait is ChoiceWait { Work.Phase: ChoicePhase.Input };
    internal SessionSnapshot WithStory(StoryState story) => new(SessionId, Revision, ObservationSequence, Active, story, StopReason);
}

public sealed record EntityWaitRelease(WaitToken Token, EntityRef Subject, EntityWaitCompletion Completion,
    bool IsScriptIdle, bool Busy, bool Moving, int ActionCursor, ProgramLocation? Caller, ProgramLocation? AfterMotion);

// Completed generation facts, copied from the actual generator result. No replay or state history.
public sealed record BattleTurnCandidate(ActorRef Actor, int ProcessingOrder, bool Placed, ushort Hp,
    byte Agility, bool ExtraRoundAction);
public sealed record BattleTurnDraw(ActorRef Actor, int Turn, int Index, ushort Range,
    ushort Before, ushort After, ushort Value);
public sealed record BattleTurnSlot(ActorRef? Actor, byte Score);
public sealed record BattleTurnGeneration(Guid SessionId, int Round, uint Before, uint After,
    IReadOnlyList<BattleTurnCandidate> Candidates, IReadOnlyList<BattleTurnDraw> Draws,
    IReadOnlyList<BattleTurnSlot> Unsorted, IReadOnlyList<BattleTurnSlot> Sorted);

public sealed record SessionObservation(long Sequence, long Revision, string Kind,
    ActorRef? Actor = null, long? Before = null, long? After = null,
    MapPosition? From = null, MapPosition? To = null, ushort? RandomRange = null, ushort? RandomValue = null,
    ActorRef? Target = null, string? Detail = null, EntityRef? Entity = null, ProgramLocation? Program = null,
    EntityWaitRelease? EntityWaitRelease = null, BattleTurnGeneration? TurnGeneration = null)
{
    public FieldGrowthResult? FieldGrowth { get; init; }
    public ushort FieldCuredStatus { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public ExplorationViewContext? RetainedFieldMusicContext { get; init; }
}
public sealed record ProgramControlRead(Guid SessionId, long Sequence, long Revision,
    ProgramLocation Source, string Operation, ProgramLocation? Cursor,
    IReadOnlyList<ProgramLocation> CallersBefore, IReadOnlyList<ProgramLocation> Callers);
public sealed record SessionResult(SessionSnapshot Snapshot, IReadOnlyList<SessionObservation> Observations,
    SessionStopReason StopReason, SessionFailure? Failure = null,
    IReadOnlyList<ProgramControlRead>? ProgramControlReads = null);
public abstract record SessionStartOutcome;
public sealed record SessionStarted(GameSession Session, SessionResult Result) : SessionStartOutcome;
public sealed record SessionStartFailed(SessionFailure Failure) : SessionStartOutcome;
