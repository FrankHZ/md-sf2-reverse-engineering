using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Content.Scenarios;

public readonly record struct EntityRef(string Value);
public readonly record struct ProgramLocation(string Program, int Instruction);
public enum TextDisplayMode { Continued, Single }
public enum PresentationCueKind { FadeIn, FadeOut, FlashWhite, RestorePalette, CameraPosition, CameraEntity, Sound, Gesture, EntityEffect, CameraWait, SoundFade, BattleLoad, SoundWait, PreviousMusic, SoundCut, ScenePalette, EndingKiss, EndingCredits }
public enum MapLoadMode { Rebuild, Preserve, ScrollHorizontal, ScrollVertical }

public sealed record RaftBerth(MapId Map, MapPosition Position);
public sealed record ParkRaft(RaftBerth Berth) : StoryInstruction;
public abstract record StoryInstruction;
public enum EndingOperation { EnterFarewell, LeaveOldWitch, RecordCompletion, RevealRestoredWitch,
    PlayJewels, HoldJewels, RemoveScreen }
public sealed record EndingInstruction(EndingOperation Operation) : StoryInstruction;
public sealed record RequestBonusBattle(int Map, int X, int Y, int Width, int Height) : StoryInstruction;
public sealed record PlayEndingCredits : StoryInstruction;
public sealed record PlayEndingKiss : StoryInstruction;
public abstract record SourceStoryInstruction : StoryInstruction;
public sealed record ConvertBattleActor(int EnemySlot, int AllySlot) : StoryInstruction;
public sealed record RemovePendingDeath(int SourceSlot) : StoryInstruction;
public sealed record JoinBattleForceAi(int AllySlot, ushort Value) : StoryInstruction;
public sealed record EndProgram(bool SourceMapScript = false) : StoryInstruction;
public sealed record JumpProgram(ProgramLocation Target) : StoryInstruction;
public sealed record BranchInteractionFacing(byte Facing, bool WhenEqual, ProgramLocation Target) : StoryInstruction;
public sealed record BranchPhysicalFacing(int Slot, byte Facing, bool WhenEqual, ProgramLocation Target) : StoryInstruction;
public sealed record ActivateEntityUpdates : StoryInstruction;
public sealed record WaitForPhysicalMotion(int Slot) : StoryInstruction;
public sealed record BranchHasItem(byte Item, ProgramLocation Target, bool WhenPresent = true) : StoryInstruction;
public sealed record ResizeEntity(EntityRef Entity, ushort Size) : StoryInstruction;
public sealed record NameDialogueItem(byte Item) : StoryInstruction;
public sealed record BranchPackSpace(ActorRef Actor, ProgramLocation Target) : StoryInstruction;
public sealed record TryAddActorItem(ActorRef Actor, byte Item) : StoryInstruction;
public sealed record TryAddPartyItem(byte Item, ProgramLocation FullTarget) : StoryInstruction;
public sealed record ReceiveMandatoryItem(byte Item) : StoryInstruction;
public sealed record RemovePartyItem(byte Item) : StoryInstruction;
public sealed record FaceInteraction(EntityRef Entity) : StoryInstruction;
public sealed record BranchAlive(ActorRef Actor, bool WhenAlive, ProgramLocation Target) : StoryInstruction;
public sealed record BranchFlag(int Flag, bool WhenSet, ProgramLocation Target) : StoryInstruction;
public sealed record BranchEntityCoordinates(EntityRef Entity, short X, short Y, bool WhenEqual, ProgramLocation Target) : StoryInstruction;
public sealed record CallProgram(ProgramLocation Target, bool ActivateEntities = false) : StoryInstruction;
public sealed record ReturnProgram : StoryInstruction;
public sealed record ResetPartyBattleStats(bool LivingOnly = false) : StoryInstruction
{
    internal bool SourceEntry { get; init; }
}
public sealed record ReturnBattleMap : StoryInstruction;
public sealed record SetEgressMap(MapId Map) : StoryInstruction;
public sealed record SourceRandomBattle(int Battle, ProgramLocation OnRequest) : StoryInstruction;
public sealed record WriteFlag(int Flag, bool Value) : StoryInstruction;
public sealed record SetTextCursor(int Text) : StoryInstruction;
public sealed record InitializeTacticalBase(IReadOnlyList<MapPosition> ActivePositions, int DeadSprite) : StoryInstruction;
public sealed record InitializeNazcaCrew : StoryInstruction;
public sealed record RandomTextCursor(int First, int Count) : StoryInstruction;
public sealed record ShowText(TextDisplayMode Mode, EntityRef? Speaker, byte SpeakerFlags = 0, bool UseEventSpeaker = false,
    bool WaitForAcknowledgement = true, bool ExplicitWindows = false, int? NameMember = null, int? TextId = null,
    bool Narration = false, bool UseItemReceipt = false, int? DisplayMemberName = null,
    bool UseRemovedPartyMember = false) : StoryInstruction;
public sealed record OpenPortrait(EntityRef? Entity, byte Flags = 0, bool UseEventSpeaker = false, bool UseCurrentSpeaker = false) : StoryInstruction;
public sealed record ClosePortrait : StoryInstruction;
public sealed record HoldClosedPortraitPose : StoryInstruction;
public sealed record WaitForTextInput : StoryInstruction;
public sealed record CloseText : StoryInstruction;
public sealed record WaitForView : StoryInstruction;
public sealed record ChooseYesNo(int? ResultFlag, ProgramLocation? NoTarget = null) : StoryInstruction;
public sealed record NamePartyMember(int Member) : StoryInstruction;
public sealed record SetPlaneAutoscroll(int Axis, int Value, bool Relative = false) : StoryInstruction;
public sealed record AlignBackgroundToViewTarget : StoryInstruction;
public sealed record SetPlanePosition(int Axis, int Value) : StoryInstruction;
public sealed record SaveMessageSpeed : StoryInstruction;
public sealed record SetMessageSpeed(byte Speed) : StoryInstruction;
public sealed record RestoreMessageSpeed : StoryInstruction;
public sealed record SetCameraSpeed(ushort Speed) : StoryInstruction;
public sealed record ClearCurrentEntities : StoryInstruction;
public sealed record AddExplorationFollower(EntityRef Entity) : StoryInstruction;
public sealed record SetEntityFacing(EntityRef Entity, byte Facing, bool RefreshSprite = false, ActorRef? AliveGuard = null) : StoryInstruction;
public sealed record RemoveEntityShadow(EntityRef Entity) : StoryInstruction;
public sealed record SetEntitySprite(EntityRef Entity, int Sprite, bool Ally = false) : StoryInstruction;
public sealed record SetEntityDestination(EntityRef Entity, MapPosition Position, bool Wait) : StoryInstruction;
public sealed record CopyMapLayout(WorkingMapBlockCopy Copy) : StoryInstruction;
public sealed record SetEntityPriority(EntityRef Entity, bool Value) : StoryInstruction;
public sealed record SetEntityLayer(EntityRef Entity, byte Layer) : StoryInstruction;
public sealed record AdjustSpecialEntityLayer(EntityRef Entity, int Delta) : StoryInstruction;
public sealed record SetMapEntityAnimation(EntityRef Entity, byte Counter, ActorRef? AliveGuard = null) : StoryInstruction;
public sealed record AddMapEntity(EntityRef Entity, MapPosition Position, byte Facing, int Sprite,
    EntityActionProgram Actions) : StoryInstruction;
public sealed record RestoreMemberResource(int Member, bool Hp) : StoryInstruction;
public sealed record SetMapQuake(byte Amount) : StoryInstruction;
public sealed record CopyEntitySpriteSlot(EntityRef Source, EntityRef Target) : StoryInstruction;
public sealed record SetSharedSpriteGraphics(int Slot, string Resource) : StoryInstruction;
public sealed record RemapPaletteColors(IReadOnlyList<ushort>? Lookup) : StoryInstruction;
public sealed record ReloadSceneMap(MapPosition Camera, bool ResetLayout = false) : StoryInstruction;
public sealed record MoveEntityNextToPlayer(EntityRef Entity, byte Direction) : StoryInstruction;
public sealed record WaitForEntityMotion(EntityRef Entity) : StoryInstruction;
public sealed record ApplyMapLayoutEvent(MapPosition Position, bool Roof) : StoryInstruction;
public sealed record FlashEntityPosition(EntityRef Entity) : StoryInstruction;
public sealed record SetEntityPosition(EntityRef Entity, MapPosition Position, byte Facing, ActorRef? AliveGuard = null) : StoryInstruction;
public sealed record SetEntityVisibility(EntityRef Entity, bool Visible) : StoryInstruction;
public sealed record HideMapEntity(EntityRef Entity, bool RemoveAliases) : StoryInstruction;
public sealed record MoveEntityOffMap(EntityRef Entity) : StoryInstruction;
public sealed record SetDialogueSpeaker(EntityRef? Entity) : StoryInstruction;
public sealed record SetCameraTarget(MapPosition Position) : StoryInstruction;
public sealed record SetCameraEntity(EntityRef? Entity) : StoryInstruction;
public sealed record LoadSceneMap(MapId Map, MapPosition Camera) : StoryInstruction;
public sealed record LoadSetupEntities(MapPosition Position, byte Facing) : StoryInstruction;
public sealed record LoadSceneEntities(ExplorationPopulation Population, MapPosition PlayerPosition, byte Facing,
    IReadOnlyList<ExplorationEntityDefinition> Entities) : StoryInstruction;
public enum EntityScriptInstallation { Preserve, SlotTimer, SlotTimerClearCollision }
public sealed record StartEntityMotion(EntityRef Entity, EntityActionProgram Actions, bool Wait,
    EntityScriptInstallation Installation = EntityScriptInstallation.Preserve,
    Runtime.Exploration.EntityWaitCompletion? Completion = null) : StoryInstruction;
public sealed record WaitForEntity(EntityRef Entity, bool ScriptIdle = false) : StoryInstruction;
public sealed record RequestCurrentMap : StoryInstruction;
public sealed record RestoreCachedRoof : StoryInstruction;
public sealed record ReloadDefaultEntities(MapId Map, MapSetupId? Setup = null) : StoryInstruction;
public sealed record FaceOtherEntity(EntityRef Entity, EntityRef Target) : StoryInstruction;
public sealed record JoinPartyMember(int Member, bool? AiControlled = null) : StoryInstruction;
public sealed record ForcePartyParticipation(int Member) : StoryInstruction;
public sealed record BranchRemovedPartyMember(bool WhenPresent, ProgramLocation Target) : StoryInstruction;
public abstract record OutcomePartyInstruction(int Member) : StoryInstruction;
public sealed record ClearOutcomePartyAi(int Member) : OutcomePartyInstruction(Member);
public sealed record LeaveOutcomeBattleParty(int Member) : OutcomePartyInstruction(Member);
public sealed record FollowEntity(EntityRef Entity, EntityRef Leader, int OffsetX, int OffsetY, ActorRef? AliveGuard = null) : StoryInstruction;
public sealed record DialogueSegmentBoundary : StoryInstruction;
public sealed record FieldDissolve(MapPosition From, MapPosition To) : StoryInstruction;
public sealed record WaitProgramTicks(int Ticks) : StoryInstruction;
public sealed record PresentCue(PresentationCueKind Kind, string? Resource = null,
    EntityRef? Entity = null, MapPosition? Position = null, FullBlackFade? FullBlack = null, int? DurationTicks = null,
    int? SoundCommand = null) : StoryInstruction;
// ExecuteFading is synchronous, full-mask black, with one final VInt service.
// A supplied period is temporary; null consumes the live period.
public sealed record FullBlackFade(byte? Period = null);
public sealed record TransferToMap(MapId Map, MapPosition Position, byte Facing, MapLoadMode Mode) : StoryInstruction;
public sealed record QueueMapWarp(MapId Map, MapPosition Position, byte Facing) : StoryInstruction;
public sealed record QueueCurrentMapWarp(MapPosition Position, byte Facing) : StoryInstruction;
public sealed record UnsupportedInstruction(string Opcode, string Source) : StoryInstruction;

public abstract record EntityAction;
public sealed record MoveEntityRelative(int X, int Y, bool Wait = true) : EntityAction;
public sealed record MoveEntityAbsolute(MapPosition Position, bool FieldInput = false, bool Wait = true) : EntityAction;
public sealed record PositionEntity(MapPosition Position) : EntityAction;
public sealed record RandomWalkEntity(MapPosition Origin, int Radius) : EntityAction;
public sealed record FaceEntity(byte Facing) : EntityAction;
public record WaitEntityTicks(byte Ticks) : EntityAction
{
    internal virtual bool IsPending(byte timer) => timer < Ticks;
}
public sealed record WaitEntityTimer(byte Ticks) : WaitEntityTicks(Ticks)
{
    internal override bool IsPending(byte timer) => unchecked((sbyte)timer) < unchecked((sbyte)Ticks);
}
public sealed record StopEntityActions : EntityAction;
public sealed record IdleEntityAction : EntityAction;
public sealed record SetEntitySpeed(ushort X, ushort Y) : EntityAction;
public sealed record SetEntityAnimationCounter(byte Counter) : EntityAction;
public sealed record SetEntityAcceleration(byte X, byte Y) : EntityAction;
public sealed record ChangeEntityFlags(bool FlagsB, byte Mask, byte Value) : EntityAction;
public sealed record SetGlobalSpriteSize(ushort Size) : EntityAction;
public sealed record RefreshEntitySprite(string Source) : EntityAction;
public sealed record JumpEntityAction(int Instruction) : EntityAction;
public sealed record UnsupportedEntityAction(string Opcode, string Source) : EntityAction;
public sealed record EntityActionProgram
{
    internal EntityActionProgram(IEnumerable<EntityAction> actions) => Actions = Array.AsReadOnly(actions.ToArray());
    public IReadOnlyList<EntityAction> Actions { get; }
}

public sealed class StoryProgram
{
    internal StoryProgram(string id, IEnumerable<StoryInstruction> instructions, string? source = null, bool entitiesRunning = true)
    { Id = id; Instructions = Array.AsReadOnly(instructions.ToArray()); Source = source; EntitiesRunning = entitiesRunning; }
    public string Id { get; }
    public IReadOnlyList<StoryInstruction> Instructions { get; }
    public string? Source { get; }
    public bool EntitiesRunning { get; }
}
