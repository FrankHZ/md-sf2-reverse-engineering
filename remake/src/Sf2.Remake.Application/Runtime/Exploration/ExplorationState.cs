using System.Collections.ObjectModel;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Exploration;

public readonly record struct WaitToken(long Value);
public abstract record ProgramWait(WaitToken Token)
{
    public bool DeliverySkipped { get; init; }
}
public sealed record DialogueWait(WaitToken Token, int Text, TextDisplayMode Mode, EntityRef? Speaker, byte SpeakerFlags = 0,
    bool CloseOnAcknowledgement = true, bool? InputFirstEntityService = null) : ProgramWait(Token);
// EndToken excludes the next W1, or equals the stream length for trailing delivery.
public sealed record W1TextWait(WaitToken Token, int Text, int EndToken, bool AtInput, bool Revealed = false) : ProgramWait(Token);
public enum FieldTextPhase { ClearFirst, ClearSecond, Opening, Tokens, GlyphCursor, GlyphDelay, Scroll, Input, End, TextPause, ClearToken }
public sealed record FieldTextUnit(ExplorationTextTokenKind Kind, string Text, byte Symbol = 0, byte Advance = 0, int SourceToken = 0);
public sealed record DisplayNameBinding(int SourceToken, int? Member, string CanonicalName, string? CustomName,
    ActorRef? Actor = null, byte? ClassId = null, byte? ItemId = null);
public sealed record StoryItemReceipt(int Member, byte Item);
public sealed record FieldTextWait(WaitToken Token, int Text, IReadOnlyList<FieldTextUnit> Units,
    int Index, int End, string Projection, FieldTextPhase Phase, int Remaining = 0,
    bool FirstGlyph = true, bool Revealed = false, bool SavedTypewriting = false,
    int DisplayStart = 0, int SourceTokenCount = 0, IReadOnlyList<DisplayNameBinding>? DisplayNames = null) : ProgramWait(Token)
{
    public int DisplayEnd => End < Units.Count ? Units[End].SourceToken : SourceTokenCount;
    public bool LogicalDone => Phase is FieldTextPhase.Input or FieldTextPhase.End;
    public bool AutomaticDelay => Phase == FieldTextPhase.TextPause && Units[Index - 1].Kind == ExplorationTextTokenKind.Delay2;
    public bool InterruptibleDelay => Phase == FieldTextPhase.TextPause && Units[Index - 1].Kind == ExplorationTextTokenKind.Delay3;
    public bool Wait2 => End < Units.Count && Units[End].Kind == ExplorationTextTokenKind.Wait2;
}
public sealed record ViewWait(WaitToken Token, bool Recheck, bool FinalService = false, bool ScriptReturn = false) : ProgramWait(Token);
public sealed record TextCloseWait(WaitToken Token, bool CallerReturn = false) : ProgramWait(Token);
public sealed record PortraitMovementWait(WaitToken Token, bool Closing, bool CallerBoundary) : ProgramWait(Token);
public sealed record PortraitPoseWait(WaitToken Token) : ProgramWait(Token);
public sealed record LogicalTextWindow(bool Open = false, byte X = 2, byte Y = 0, int Row = 0,
    int AnimationLength = 0, int AnimationCounter = 0, bool Moving = false, int Indicator = 0, bool IndicatorVisible = false,
    int OriginY = 19, int DestinationY = 19)
{
    // X/Y above belong to the glyph cursor; these coordinates belong to the window.
    public int WindowY => AnimationLength == 0 ? DestinationY : OriginY + (DestinationY - OriginY) * AnimationCounter / AnimationLength;
}
public sealed record LogicalViewAxis(int Position, int? Destination = null, int Speed = 0)
{
    public bool Active => Destination is not null;
}
public sealed record LogicalView(ExplorationViewArea Area, int? TargetSlot,
    LogicalViewAxis AX, LogicalViewAxis AY, LogicalViewAxis BX, LogicalViewAxis BY,
    int FollowCounter = 0, bool HideWindows = false)
{
    // Bound for terrain projection during an active battle scene, outside save admission.
    [System.Text.Json.Serialization.JsonIgnore] public bool SceneFieldA { get; init; }
    [System.Text.Json.Serialization.JsonIgnore] public bool SceneFieldB { get; init; }

    [System.Text.Json.Serialization.JsonIgnore] internal ExplorationViewArea? SceneDisplayArea { get; init; }
    [System.Text.Json.Serialization.JsonIgnore] public ExplorationViewArea DisplayArea => SceneDisplayArea ?? Area;

    // IsMapScrollingToViewTarget excludes an automatically scrolled plane.
    public bool Scrolling => Area.AutoscrollAX == 0 && Area.AutoscrollAY == 0 && (AX.Active || AY.Active) ||
        Area.AutoscrollBX == 0 && Area.AutoscrollBY == 0 && (BX.Active || BY.Active);
}
public enum ChoicePhase { Entry, Opening, Release, Input, Closing, ReturnDelay }
public sealed record ChoiceWork(ChoicePhase Phase = ChoicePhase.Entry, bool Yes = true, bool EntryHeld = false,
    int Counter = 15, bool YesAlternate = false, bool NoAlternate = false,
    int OriginX = 32, int DestinationX = 12, int Movement = 0, int Length = 4, bool Moving = true, int Remaining = 0)
{
    public int X => OriginX + (DestinationX - OriginX) * Movement / Length;
    public bool Visible => Phase is not (ChoicePhase.Entry or ChoicePhase.ReturnDelay);
    public bool Automatic => Phase is ChoicePhase.Opening or ChoicePhase.Closing or ChoicePhase.ReturnDelay;
}
public sealed record NameWait(WaitToken Token, int Member) : ProgramWait(Token);
public sealed record ChoiceWait(WaitToken Token, int? ResultFlag, ChoiceWork? Work = null, ProgramLocation? NoTarget = null) : ProgramWait(Token);
public sealed record GestureRestore(byte AnimationCounter, ushort SpriteSize);
public sealed record NodWait(WaitToken Token, EntityRef Entity, int Elapsed = 0, bool ActualDone = false) : ProgramWait(Token)
{
    public bool LogicalDone => Elapsed == 40;
    public bool Lowered => Elapsed is >= 10 and < 30;
}
public sealed record PresentationWait(WaitToken Token, PresentCue Cue, GestureRestore? Restore = null) : ProgramWait(Token);
public sealed record MusicProgress(long Generation, string Cue, IReadOnlyList<string> Previous,
    MapId Map, int Area, int? EndStep, int Step = 0, bool ActualDone = false, bool PreviousEligible = false,
    bool Battle = false, bool HistoryBound = true, bool DeliverySkipped = false);
public sealed record MusicWait(WaitToken Token, long Generation, int Elapsed = 0,
    bool Armed = false, bool Cleared = false, bool LogicalDone = false) : ProgramWait(Token);
public enum FullFadeColor { Black, White }
public enum FullFadePurpose { WarpOut, WarpIn, Script }
public sealed record FullFadeWait(WaitToken Token, PresentationCueKind Kind, FullFadePurpose Purpose,
    byte Period, byte Countdown, int Entry = 0, int ExtraServices = 0, bool LogicalDone = false,
    bool ActualDone = false, byte? RestorePeriod = null, FullFadeColor Color = FullFadeColor.Black) : ProgramWait(Token);
public sealed record WarpLoadWait(WaitToken Token, int Remaining = 2) : ProgramWait(Token);
public sealed record OrdinaryWarp(MapId Map, MapPosition Position, byte Facing, MapLoadMode Mode, bool SourcePlacement = false);
public enum EntityWaitCompletion { NotBusy, ScriptIdle, MotionStopped }
public sealed record EntityWait(WaitToken Token, EntityRef Entity, ProgramLocation? AfterMotion = null,
    ExplorationDirection? PendingMove = null, EntityWaitCompletion Completion = EntityWaitCompletion.NotBusy) : ProgramWait(Token);
public sealed record EntitySpriteWait(WaitToken Token, int Slot, long Request) : ProgramWait(Token);
public sealed record EntitySetSpriteWait(WaitToken Token) : ProgramWait(Token);
// csc17 hides the actor for two VInts, then shows it for 2 * max(1, counter - 15).
public sealed record PositionFlashWait(WaitToken Token, EntityRef Entity, bool OriginallyVisible,
    int Counter = 30, bool Hidden = true, int Remaining = 2) : ProgramWait(Token);
public sealed record TickWait(WaitToken Token, int Remaining) : ProgramWait(Token);
public sealed record EntityEventFacingWait(WaitToken Token) : ProgramWait(Token);
public abstract record FieldEventContext(bool Returning);
public sealed record EntityEventContext(EntityRef Entity, byte OriginalFacing, byte Flags, bool Returning = false, byte InteractionFacing = 0, byte? SavedMessageSpeed = null) : FieldEventContext(Returning);
public sealed record ItemEventContext(bool Returning = false) : FieldEventContext(Returning);
public sealed record AreaDescriptionContext() : FieldEventContext(false);
public sealed record CaravanEntryContext() : FieldEventContext(false);
public sealed record ZoneEventContext(bool Returning = false) : FieldEventContext(Returning);
public sealed record ZoneArrivalWait(WaitToken Token, WaitToken? FieldMoveToken = null) : ProgramWait(Token);
public abstract record TextWindow;
public sealed record ClosedTextWindow : TextWindow;
public sealed record OpenTextWindow(int Text, TextDisplayMode Mode, EntityRef? Speaker, byte SpeakerFlags = 0,
    int? DisplayMemberName = null, bool DefeatedName = false) : TextWindow;
public abstract record PortraitWindow;
// Old content supplies a display hint, never evidence of the source service gate.
public sealed record UnknownPortraitWindow(EntityRef? LegacySpeaker = null, byte LegacyFlags = 0) : PortraitWindow;
public sealed record ClosedPortraitWindow : PortraitWindow;
public sealed record PortraitWork(short Blink = 20, short Mouth = 6, bool EyesClosed = false, bool MouthOpen = false,
    bool Registered = false, int Movement = 0, bool Moving = true, bool Closing = false,
    int OriginY = -10, int DestinationY = 1, int Length = 4, bool AutomaticAnimation = true)
{
    public int Y => OriginY + (DestinationY - OriginY) * Movement / Length;
}
public sealed record OpenPortraitWindow(int Portrait, byte Flags, PortraitWork? Work = null) : PortraitWindow;
public sealed record FieldReturnAnchor(MapId Map, MapPosition Position, byte Facing);
internal sealed record FieldPlayerBinding(EntityRef Player, ushort Speed, IReadOnlyList<BattleActorStartInput>? RetainedAllies = null,
    RetainedEnemySlot? RetainedEnemy143 = null, EnemyTargeting NextEnemyTargeting = EnemyTargeting.Normal);
public enum ProgramContinuation { FieldInput, MapLoaded, BeforeBattleFinished, BattleLoadFinished, BattleStartFinished, VictoryProgramFinished, DefeatProgramFinished, OutcomeMapLoaded, DefeatedProgramFinished, Ending, BonusVictory, BonusDefeat }

public sealed class StoryState
{
    internal StoryState(IEnumerable<int>? flags = null, ProgramLocation? cursor = null,
        IEnumerable<ProgramLocation>? callers = null, ProgramWait? wait = null, int textCursor = 0,
        ProgramContinuation continuation = ProgramContinuation.FieldInput,
        ExplorationBattleRoute? enteringBattle = null, FieldReturnAnchor? returnAnchor = null, TextWindow? textWindow = null, long simulationTick = 0,
        MapPartyLists? partyLists = null, EntityEventContext? entityEvent = null, EntityRef? speaker = null, MapPosition? cameraTarget = null,
        int? cameraEntitySlot = null, FieldReturnAnchor? outcomeReturn = null, PortraitWindow? portraitWindow = null,
        ExplorationDisplay? display = null, OrdinaryWarp? warp = null, byte? randomSeedCopy = null, ExplorationTextSettings? textSettings = null, LogicalTextWindow? logicalText = null, LogicalView? logicalView = null,
        bool? entityServices = null, bool typewriting = false, FieldEventContext? eventCaller = null, bool windowFixPending = false,
        MusicProgress? music = null, OrdinaryWarp? scriptWarp = null, short? stepCounter = null,
        bool battleRequest = false, MapId? egressMap = null, FieldPlayerBinding? fieldPlayer = null, BattleEntrySkipState? entrySkip = null, FieldReturnAnchor? saveAnchor = null,
        IReadOnlyDictionary<string, string>? names = null, Battles.DefeatedProgramState? defeatedScene = null, RaftBerth? raft = null, StoryItemReceipt? itemReceipt = null, byte? dialogueItem = null,
        int? mapMusicReturnDepth = null, DialogueSegmentSkipState? segmentSkip = null, Battles.BattleEntryProgramState? entryScene = null,
        int? removedPartyMember = null, EndingWitchState? ending = null, int? returnRevealDepth = null, FairyWoodsTrial fairyWoods = default)
    {
        FairyWoods = fairyWoods;
        Ending = ending;
        RemovedPartyMember = removedPartyMember;
        DialogueItem = dialogueItem;
        ItemReceipt = itemReceipt;
        Raft = raft;
        DefeatedScene = defeatedScene; EntryScene = entryScene;
        SaveAnchor = saveAnchor;
        Names = new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>((names ?? new Dictionary<string, string>()).ToDictionary(pair => pair.Key, pair => pair.Value));
        Flags = Array.AsReadOnly((flags ?? []).Distinct().Order().ToArray()); Cursor = cursor;
        Callers = Array.AsReadOnly((callers ?? []).ToArray()); Wait = wait; TextCursor = textCursor;
        Continuation = continuation; EnteringBattle = enteringBattle; ReturnAnchor = returnAnchor;
        TextWindow = textWindow ?? new ClosedTextWindow(); SimulationTick = simulationTick; PartyLists = partyLists; EventCaller = eventCaller ?? entityEvent;
        Speaker = speaker; CameraTarget = cameraTarget; CameraEntitySlot = cameraEntitySlot; OutcomeReturn = outcomeReturn;
        PortraitWindow = portraitWindow ?? new UnknownPortraitWindow();
        Display = display; Warp = warp; RandomSeedCopy = randomSeedCopy;
        TextSettings = textSettings; LogicalText = logicalText; LogicalView = logicalView;
        EntityServices = entityServices; Typewriting = typewriting; WindowFixPending = windowFixPending;
        Music = music;
        MapMusicReturnDepth = mapMusicReturnDepth;
        ReturnRevealDepth = returnRevealDepth;
        ScriptWarp = scriptWarp;
        StepCounter = stepCounter; BattleRequest = battleRequest; EgressMap = egressMap;
        FieldPlayer = fieldPlayer; EntrySkip = entrySkip; SegmentSkip = segmentSkip;
    }
    internal Battles.DefeatedProgramState? DefeatedScene { get; }
    internal Battles.BattleEntryProgramState? EntryScene { get; }
    public bool IsBattleEntryScene => EntryScene is not null;
    public BattleEntrySkipState? EntrySkip { get; }
    public DialogueSegmentSkipState? SegmentSkip { get; }
    public IReadOnlyDictionary<string, string> Names { get; }
    public IReadOnlyList<int> Flags { get; }
    public ProgramLocation? Cursor { get; }
    public IReadOnlyList<ProgramLocation> Callers { get; }
    public ProgramWait? Wait { get; }
    public int TextCursor { get; }
    public ProgramContinuation Continuation { get; }
    public ExplorationBattleRoute? EnteringBattle { get; }
    public bool ReturningFromBonus => Continuation is ProgramContinuation.BonusVictory or ProgramContinuation.BonusDefeat;
    internal FieldPlayerBinding? FieldPlayer { get; }
    // Before-scene dispatch retains the field map until the scene loads its map.
    // Battlefield music begins with battle load; the outcome retains only return bookkeeping.
    public bool SelectsBattleMusic => EnteringBattle is not null && Continuation is not
        (ProgramContinuation.BeforeBattleFinished or ProgramContinuation.VictoryProgramFinished or ProgramContinuation.DefeatProgramFinished or ProgramContinuation.OutcomeMapLoaded);
    public FieldReturnAnchor? ReturnAnchor { get; }
    public FieldReturnAnchor? OutcomeReturn { get; }
    public FieldReturnAnchor? SaveAnchor { get; }
    public TextWindow TextWindow { get; }
    public PortraitWindow PortraitWindow { get; }
    public long SimulationTick { get; }
    public MapPartyLists? PartyLists { get; }
    public FieldEventContext? EventCaller { get; }
    public EntityEventContext? EntityEvent => EventCaller as EntityEventContext;
    public EntityRef? Speaker { get; }
    public MapPosition? CameraTarget { get; }
    public int? CameraEntitySlot { get; }
    public ExplorationDisplay? Display { get; }
    public OrdinaryWarp? Warp { get; }
    public OrdinaryWarp? ScriptWarp { get; }
    // Null is unobserved initial storage; first admission does not read it. Signed source word.
    public short? StepCounter { get; }
    public bool BattleRequest { get; }
    public MapId? EgressMap { get; }
    // Last text-poll write only; null means no admitted text write. AI can change the live
    // ThinkingSeed afterwards. SessionSnapshot.CurrentRandomSeedCopy projects that live byte.
    public byte? RandomSeedCopy { get; }
    public ExplorationTextSettings? TextSettings { get; }
    public LogicalTextWindow? LogicalText { get; }
    public LogicalView? LogicalView { get; }
    // Bound when the source wrapper/Trap6 explicitly changes the live service flag.
    // Unbound legacy/authored programs retain their existing program selection.
    public bool? EntityServices { get; }
    public bool Typewriting { get; }
    // VInt_UpdateWindows retains this across empty-window passes and map initialization.
    public bool WindowFixPending { get; }
    public MusicProgress? Music { get; }
    // Destination setup owns music until it returns to this caller depth.
    // A root setup uses -1 and releases music when its cursor ends.
    internal int? MapMusicReturnDepth { get; }
    public bool MapMusicPending => MapMusicReturnDepth is not null;
    // Only the returning frame can consume its automatic reveal, never the destination's setup.
    internal int? ReturnRevealDepth { get; }
    public RaftBerth? Raft { get; }
    public byte? DialogueItem { get; }
    public StoryItemReceipt? ItemReceipt { get; }
    // Finite csc51 result, reset by every forced-participation instruction; not durable save state.
    public int? RemovedPartyMember { get; }
    public EndingWitchState? Ending { get; }
    public FairyWoodsTrial FairyWoods { get; private set; }

    // Pacing changes no command, wait or collection. Share the immutable story operands.
    internal StoryState AdvanceTrial(int steps)
    {
        var copy = (StoryState)MemberwiseClone();
        copy.FairyWoods = FairyWoods with { Steps = steps };
        return copy;
    }

    internal StoryState Copy(ProgramLocation? cursor, ProgramWait? wait = null,
        IEnumerable<int>? flags = null, IEnumerable<ProgramLocation>? callers = null, int? textCursor = null,
        ProgramContinuation? continuation = null, ExplorationBattleRoute? enteringBattle = null,
        FieldReturnAnchor? returnAnchor = null, TextWindow? textWindow = null, long? simulationTick = null, MapPartyLists? partyLists = null,
        EntityEventContext? entityEvent = null, bool clearEntityEvent = false, EntityRef? speaker = null, MapPosition? cameraTarget = null,
        bool clearSpeaker = false, bool clearCameraTarget = false, int? cameraEntitySlot = null, bool clearCameraEntity = false,
        FieldReturnAnchor? outcomeReturn = null, bool clearEnteringBattle = false, PortraitWindow? portraitWindow = null,
        ExplorationDisplay? display = null, OrdinaryWarp? warp = null, bool clearWarp = false, byte? randomSeedCopy = null, ExplorationTextSettings? textSettings = null, LogicalTextWindow? logicalText = null, LogicalView? logicalView = null,
        bool? entityServices = null, bool clearEntityServices = false, bool? typewriting = null,
        FieldEventContext? eventCaller = null, bool clearEventCaller = false, bool? windowFixPending = null,
        MusicProgress? music = null, OrdinaryWarp? scriptWarp = null, bool clearScriptWarp = false,
        short? stepCounter = null, bool? battleRequest = null, MapId? egressMap = null, FieldPlayerBinding? fieldPlayer = null, BattleEntrySkipState? entrySkip = null, bool clearEntrySkip = false, FieldReturnAnchor? saveAnchor = null,
        Battles.DefeatedProgramState? defeatedScene = null, bool clearDefeatedScene = false, IReadOnlyDictionary<string, string>? names = null, RaftBerth? raft = null, StoryItemReceipt? itemReceipt = null, bool clearItemReceipt = false, byte? dialogueItem = null,
        int? mapMusicReturnDepth = null, bool clearMapMusicPending = false,
        DialogueSegmentSkipState? segmentSkip = null, bool clearSegmentSkip = false,
        Battles.BattleEntryProgramState? entryScene = null, bool clearEntryScene = false, bool clearLogicalView = false,
        int? removedPartyMember = null, bool clearRemovedPartyMember = false, EndingWitchState? ending = null, bool clearEnding = false, bool clearFieldPlayer = false,
        int? returnRevealDepth = null, bool clearReturnReveal = false, FairyWoodsTrial? fairyWoods = null) =>
        new(flags ?? Flags, cursor, callers ?? Callers, wait, textCursor ?? TextCursor,
            continuation ?? Continuation, clearEnteringBattle ? null : enteringBattle ?? EnteringBattle, returnAnchor ?? ReturnAnchor,
            textWindow ?? TextWindow, simulationTick ?? SimulationTick, partyLists ?? PartyLists, null,
            clearSpeaker ? null : speaker ?? Speaker, clearCameraTarget ? null : cameraTarget ?? CameraTarget,
            clearCameraEntity ? null : cameraEntitySlot ?? CameraEntitySlot, outcomeReturn ?? OutcomeReturn, portraitWindow ?? PortraitWindow,
            display ?? Display, clearWarp ? null : warp ?? Warp, randomSeedCopy ?? RandomSeedCopy, textSettings ?? TextSettings, logicalText ?? LogicalText, clearLogicalView ? null : logicalView ?? LogicalView,
            clearEntityServices ? null : entityServices ?? EntityServices, typewriting ?? Typewriting,
            clearEntityEvent || clearEventCaller ? null : eventCaller ?? entityEvent ?? EventCaller, windowFixPending ?? WindowFixPending, music ?? Music,
            clearScriptWarp ? null : scriptWarp ?? ScriptWarp, stepCounter ?? StepCounter,
            battleRequest ?? BattleRequest, egressMap ?? EgressMap,
            clearEnteringBattle || clearFieldPlayer ? null : fieldPlayer ?? FieldPlayer, clearEntrySkip ? null : entrySkip ?? EntrySkip, saveAnchor ?? SaveAnchor, names ?? Names, clearDefeatedScene ? null : defeatedScene ?? DefeatedScene, raft ?? Raft, clearItemReceipt ? null : itemReceipt ?? ItemReceipt, dialogueItem ?? DialogueItem,
            clearMapMusicPending ? null : mapMusicReturnDepth ?? MapMusicReturnDepth,
            clearSegmentSkip ? null : segmentSkip ?? SegmentSkip, clearEntryScene ? null : entryScene ?? EntryScene,
            clearRemovedPartyMember ? null : removedPartyMember ?? RemovedPartyMember, clearEnding ? null : ending ?? Ending,
            clearReturnReveal || clearEnteringBattle ? null : returnRevealDepth ?? ReturnRevealDepth, fairyWoods ?? FairyWoods);
}

public sealed record ExplorationEntity(EntityRef Entity, EntityMotionState Motion, bool Visible,
    EntityActionProgram? Actions = null, int ActionCursor = 0, bool WaitingForMotion = false,
    int Slot = -1, int? Sprite = null, EntityFollower? Follower = null,
    long SpriteRequest = 0, long SpriteReady = 0, bool WaitingForSprite = false, bool Priority = false, ushort RenderSize = 24, long? ShadowRemovedAt = null,
    int? SharedSpriteSlot = null)
{
    internal FieldEntityOrigin? Origin { get; init; }
    internal FieldActionSource? ActionSource { get; init; }
    public int SpriteSlot => SharedSpriteSlot ?? Slot;
    public MapPosition Position => new(Motion.X / 384, Motion.Y / 384);
    public bool IsScriptIdle => Actions is { } program && ActionCursor >= 0 &&
        ActionCursor < program.Actions.Count && program.Actions[ActionCursor] is IdleEntityAction;
    public bool Busy => Motion.IsMoving || (Actions is not null && !IsScriptIdle);
}
public sealed record EntityFollower(int LeaderSlot, int OffsetX, int OffsetY, bool WaitForDestination = true);

// Live session identity only. A new allocation can repeat every value of a prior actor.
public readonly record struct EntityAllocation
{
    private readonly object _source;
    private readonly int _slot;

    internal EntityAllocation(object source, int slot) => (_source, _slot) = (source, slot);

    public bool Equals(EntityAllocation other) => _slot == other._slot && ReferenceEquals(_source, other._source);
    public override int GetHashCode() =>
        HashCode.Combine(_slot, System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(_source));
}

public sealed class ExplorationState
{
    internal ExplorationState(ExplorationMapDefinition definition, WorkingMapLayout layout, EntityRef player,
        IEnumerable<ExplorationEntity> entities, BattleStartInput party, ushort spriteSize = 16,
        IReadOnlyDictionary<EntityRef, int>? aliases = null, MapBlockCopyLifecycleState? roofState = null,
        ExplorationPopulation? population = null, byte quake = 0,
        FieldTravelMode travelMode = FieldTravelMode.Walking, IReadOnlyList<int>? currentEntities = null,
        IReadOnlyDictionary<int, FieldSpriteGraphic>? spriteGraphics = null, FieldPopulationSource? populationSource = null)
    {
        Definition = definition; Layout = layout; Player = player; Party = party; SpriteSize = spriteSize; RoofState = roofState ?? MapBlockCopyLifecycleState.Inactive;
        Population = populationSource is null ? population ?? definition.Population : population;
        PopulationSource = populationSource ?? new MapPopulationSource(definition.Body);
        Quake = quake; TravelMode = travelMode;
        GraphicBindings = new ReadOnlyDictionary<int, FieldSpriteGraphic>((spriteGraphics ?? new Dictionary<int, FieldSpriteGraphic>()).ToDictionary());
        SpriteGraphics = new ReadOnlyDictionary<int, string>(GraphicBindings.ToDictionary(pair => pair.Key, pair => pair.Value.Resource));
        CurrentEntities = Array.AsReadOnly((currentEntities ?? definition.Caravan?.CurrentEntities ?? []).ToArray());
        AllEntities = Array.AsReadOnly(entities.Select((entity, index) => entity.Slot < 0 ? entity with { Slot = index } : entity)
            .OrderBy(entity => entity.Slot).ToArray());
        Aliases = new ReadOnlyDictionary<EntityRef, int>((aliases ?? AllEntities.ToDictionary(entity => entity.Entity, entity => entity.Slot))
            .ToDictionary(pair => pair.Key, pair => pair.Value));
        var slots = AllEntities.ToDictionary(entity => entity.Slot);
        Entities = new ReadOnlyDictionary<EntityRef, ExplorationEntity>(Aliases.ToDictionary(pair => pair.Key, pair => slots[pair.Value]));
    }
    public ExplorationMapDefinition Definition { get; }
    public ExplorationPopulation? Population { get; }
    internal FieldPopulationSource PopulationSource { get; }
    // Copies retain the origin. Projected combatants have no origin and share their field population's lifetime.
    public EntityAllocation AllocationOf(ExplorationEntity entity) => new((object?)entity.Origin ?? PopulationSource, entity.Slot);
    public MapId Map => Definition.Map;
    public WorkingMapLayout Layout { get; }
    public MapBlockCopyLifecycleState RoofState { get; }
    public EntityRef Player { get; }
    public IReadOnlyDictionary<EntityRef, ExplorationEntity> Entities { get; }
    public IReadOnlyList<ExplorationEntity> AllEntities { get; }
    public IReadOnlyDictionary<EntityRef, int> Aliases { get; }
    // Before encounter entry these are the only live vitals/RNG/accounting. Entry consumes this mode.
    public BattleStartInput Party { get; }
    public ushort SpriteSize { get; }
    public byte Quake { get; }
    public FieldTravelMode TravelMode { get; }
    public IReadOnlyList<int> CurrentEntities { get; }
    public IReadOnlyDictionary<int, string> SpriteGraphics { get; }
    internal IReadOnlyDictionary<int, FieldSpriteGraphic> GraphicBindings { get; }
    internal ExplorationState WithSpriteGraphics(int slot, string resource, ProgramLocation source) => new(Definition, Layout, Player,
        AllEntities, Party, SpriteSize, Aliases, RoofState, Population, Quake, TravelMode, CurrentEntities,
        GraphicBindings.Where(pair => pair.Key != slot).Append(new(slot, new(resource, source))).ToDictionary(), PopulationSource);
    internal ExplorationState WithTravelMode(FieldTravelMode mode) => new(Definition, Layout, Player, AllEntities, Party, SpriteSize, Aliases, RoofState, Population, Quake, mode, CurrentEntities, GraphicBindings, PopulationSource);
    internal ExplorationState WithoutCurrentEntities() => new(Definition, Layout, Player, AllEntities, Party,
        SpriteSize, Aliases, RoofState, Population, Quake, TravelMode, [], GraphicBindings, PopulationSource);
    internal ExplorationState WithFollower(ExplorationEntity entity) => new(Definition, Layout, Player,
        AllEntities.Select(row => row.Slot == entity.Slot ? entity : row), Party, SpriteSize, Aliases, RoofState,
        Population, Quake, TravelMode, CurrentEntities.Contains(entity.Slot) ? CurrentEntities : CurrentEntities.Append(entity.Slot).ToArray(), GraphicBindings, PopulationSource);
    public ExplorationEntity PlayerEntity => Entities[Player];
    public bool TryResolveEntity(EntityRef reference, out ExplorationEntity entity)
    {
        entity = null!;
        if (Population is not null)
        {
            if (!reference.Value.StartsWith("entity-", StringComparison.Ordinal) ||
                !int.TryParse(reference.Value.AsSpan(7), System.Globalization.NumberStyles.Integer,
                    System.Globalization.CultureInfo.InvariantCulture, out int selector)) return false;
            int encoded = selector & 255;
            int index = encoded < 128 ? encoded : encoded - 96;
            // The accepted source contract covers the 64 identity entries and 49 normal records.
            // Out-of-table selectors and removed (FF) identities cannot become player fallbacks.
            if (index >= 64) return false;
            reference = new("entity-" + (index < 32 ? index : index + 96).ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (!Aliases.TryGetValue(reference, out int slot) || slot >= 49) return false;
        }
        return Entities.TryGetValue(reference, out entity!);
    }
    internal ExplorationState WithEntities(IEnumerable<ExplorationEntity> entities, ushort? spriteSize = null) => new(Definition, Layout, Player, entities, Party, spriteSize ?? SpriteSize, Aliases, RoofState, Population, Quake, TravelMode, CurrentEntities, GraphicBindings, PopulationSource);
    internal ExplorationState WithLayout(WorkingMapLayout layout, MapBlockCopyLifecycleState? roofState = null) =>
        new(Definition, layout, Player, AllEntities, Party, SpriteSize, Aliases, roofState ?? RoofState, Population, Quake, TravelMode, CurrentEntities, GraphicBindings, PopulationSource);
    internal ExplorationState WithParty(BattleStartInput party) => new(Definition, Layout, Player, AllEntities, party, SpriteSize, Aliases, RoofState, Population, Quake, TravelMode, CurrentEntities, GraphicBindings, PopulationSource);
    internal ExplorationState WithQuake(byte amount) => new(Definition, Layout, Player, AllEntities, Party, SpriteSize, Aliases, RoofState, Population, amount, TravelMode, CurrentEntities, GraphicBindings, PopulationSource);
    internal ExplorationState MoveOffMap(EntityRef reference)
    {
        if (!TryResolveEntity(reference, out var entity)) throw new BattleRuleException("missing-entity", "program.entity", true);
        return WithEntity(entity with { Motion = entity.Motion with
            { X = 0x7000, Y = 0x7000, XDestination = 0x7000, YDestination = 0x7000 } });
    }
    internal ExplorationState Hide(EntityRef reference, bool removeAliases)
    {
        if (TryResolveEntity(reference, out var entity)) return Hide(entity, removeAliases);
        // A preserved population can run a position-only initializer after a source hide removed the aliases.
        // An unclaimed, already hidden record proves the requested position is already established.
        if (Population is not null && AllEntities.FirstOrDefault(row => row.Entity == reference &&
            !row.Visible && row.Motion.X == 0x7000 && row.Motion.Y == 0x7000 &&
            row.Motion.XDestination == 0x7000 && row.Motion.YDestination == 0x7000 &&
            !CurrentEntities.Contains(row.Slot) && !Aliases.Values.Contains(row.Slot)) is { } retired)
            return removeAliases ? Hide(retired, removeAliases: true) : this;
        throw new BattleRuleException("program-entity", "program.entity", true);
    }
    internal ExplorationState Hide(ExplorationEntity entity, bool removeAliases)
    {
        var hidden = entity with
        {
            Visible = false, WaitingForSprite = false,
            Follower = removeAliases ? null : entity.Follower,
            Motion = entity.Motion with { X = 0x7000, Y = 0x7000, XDestination = 0x7000, YDestination = 0x7000 },
        };
        var entities = AllEntities.Select(row => row.Slot == hidden.Slot ? hidden :
            removeAliases && row.Follower?.LeaderSlot == hidden.Slot ? row with { Follower = null } : row);
        // For source populations an absent reference represents FF, distinct from a fresh zero mapping.
        return new(Definition, Layout, Player, entities, Party, SpriteSize,
            Aliases.Where(pair => !removeAliases || pair.Value != hidden.Slot).ToDictionary(pair => pair.Key, pair => pair.Value), RoofState, Population, Quake, TravelMode, CurrentEntities.Where(slot => slot != hidden.Slot).ToArray(), GraphicBindings, PopulationSource);
    }
    internal ExplorationState WithEntity(ExplorationEntity entity) =>
        WithEntities(AllEntities.Select(current => current.Slot == entity.Slot ? entity : current));
}
