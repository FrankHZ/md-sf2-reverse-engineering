# Session and Resumable Programs

> - **Related runtime & UI owners:** [Architecture](../architecture.md) · [Capability Status](../capability-status.md) · [Opening Session Lifecycle](opening-session-lifecycle.md) · [Battle Save and Continue](battle-save-and-continue.md) · [Dialogue Segment Skip](dialogue-skip-design.md) · [Godot Presentation](../godot/presentation.md) · [Field & Program Verification](../verification/field-programs.md)
> - **Historical diagnoses, early route chronicles, and single-run observer logs:** [Session and Program Records](../evidence/session-and-program-records.md)

This document owns the **current** `GameSession` execution model across exploration, resumable story programs, ordinary field scheduling, distinct wait/input/music/scene contracts, skip policies, and field/battle continuations.

> **Maintenance convention:** Update current runtime rules and wait/continuation contracts here when Application or host-clock semantics change. Record historical route chronicles, baseline diagnoses, and single-run native observations in [Session and Program Records](../evidence/session-and-program-records.md) or the PR handoff.

---

## Session Authority

[GameSession](../../src/Sf2.Remake.Application/Runtime/GameSession.cs) is the sole snapshot publisher. `GameSession.Start` reads an `IScenarioSource` (or admitted definition/start pair) once and binds `SessionRules` before creating live actors. Every state transition enters through `Submit(CommandEnvelope)` (verifying `SessionId`, `ExpectedRevision`, and optional `Actor`) and dispatches to the active mode (`ActiveExploration` or `ActiveBattle`):

- **Immutable reducers & mode handoff:** `ExplorationDispatcher`, `ProgramRunner`, `EntityActionRunner`, `SceneEntities`, `MapTransfer`, `BattleEntry`, `BattleAdvancer`, `BattleOutcome`, and mode-specific continuations compute immutable results. Story flags, program PC/call stack, typed `ProgramWait`, text/portrait windows, simulation tick, and observations survive exploration <-> battle switches under one session.
- **Failures and retained prefixes:** `SessionFailure` distinguishes `IllegalCommand`, `UnsupportedCapability`, `ContentError`, `InvariantFailure`, and `AdapterError`. A rejected preparation retains the prior snapshot; a later mid-program failure retains already published effects, the reached cursor/callers, and the exact pending wait (never rolling back committed work or fabricating completion).
- **Determinism boundary:** State and RNG transitions are deterministic only for identical admitted content, rule build, full initial state and seeds, and **accepted semantic command stream**—including logical simulation ticks, text polls, and presentation/music delivery completion ordering. Equal seeds and physical button order alone do not imply equal state when ordinary, accelerated, skipped, or debug-driven sessions differ in service counts, text polls, or delivery ordering; see [What determinism actually requires](../../../docs/design/synthesis/themes/engine-content-and-debug.md#what-determinism-actually-requires).
- **Party membership chronology:** Before battle entry, `ExplorationState.Party` owns carried ally resources, loadouts, custody, and seeds, while joined/active membership is owned by story flags and source-order counted lists (`Story.PartyLists`). `JoinForce` refreshes counted lists before its active-flag write (intentional source chronology); battle entry and field-control return derive gameplay `ActiveAllies` from live flags while preserving `Story.PartyLists`, and `{LEADER}` rebuilds counted lists before resolving its name. For the full current playable roster, mutable names, field Prepare, Search, Church, Shops, Caravan, and Battle01–Battle26/Pacalon frontier, see [Capability Status](../capability-status.md) and [Opening Session Lifecycle](opening-session-lifecycle.md).

---

## Ordinary Exploration Clock and Save Boundary

<a id="proposed-ordinary-exploration-clock-and-save-boundary"></a>

Ordinary exploration advances at **60 fixed logical steps/second** without requiring a player Wait (`V`) key, while keeping free walking, hidden-window geometry settlement, menu/save entry settlement, and strict save eligibility as **separate contracts** ([SessionContract.cs](../../src/Sf2.Remake.Application/Runtime/SessionContract.cs), [ExplorationSessionView.Clock.cs](../../game/src/Exploration/ExplorationSessionView.Clock.cs), [WindowSupportHost.cs](../../game/src/Entry/WindowSupportHost.cs)):

| State / host condition | Scheduling and pause policy |
| --- | --- |
| **Ordinary walking & neutral time** (`HasOrdinaryFieldTime`, plus directly returned `ZoneArrivalWait { FieldMoveToken: not null }` for walking-clock stepping) | Runs up to **4 steps per callback** (`_tickTime %= 1/60`, dropping excess whole-step backlog—no catch-up bursts). Applies available physical Move/Interact/menu intent before a neutral opportunity; dispatches `WaitAtInput` at settled input or `AdvanceSimulation` for committed player/follower motion. Includes the normal standing sprite-counter pass (`255` fixed, `+1` normal / `+3` at `2x`, wrap `>30`, frame 2 at `>=15`, off-camera visible actors included). `V`/Pad Wait is neither required nor allowed to double-step ordinary time (kept for deterministic stepping and separately admitted text/choice waits). |
| **Focus loss vs. background execution** (`SettingsHost.HostFocusLost` / `WindowSupportHost.RunsInBackground` / `ExplorationSessionView`) | On OS focus loss, the host always disarms physical input, releases mapped holds, clears `_tickTime` pacing debt, cancels pending menu settlement (`save-entry-paused`), and clears ordinary physical reading/recruitment intent (`SuspendPhysicalClock`). When `RunInBackground == false` and no debug background override is active (default), `ApplyHostPause` disables gameplay processing and pauses audio until focus returns with fresh input. When Settings -> **Run in background** is enabled (`InputSettings.RunInBackground`), or `SF2_DEBUG_BACKGROUND_CLOCK=1` / active debug dispatch/frame stepping is active, gameplay and audio continue while unfocused at **`1×`** (`CanAccelerate` still requires `GetWindow().HasFocus()`). **Window-recovery/window-quit covers and mounted host modals** (`_entry`, `_settings`, `_slots`, `_nameEntry`, `_systemMenu`) always pause gameplay and audio. |
| **Hidden window handoff** (`NeedsFieldWindowService`) | `FieldSearchWait` or logically complete `FieldTextWait` while `HideWindows == true` advances **only** logical camera/window geometry (`WindowFixPending`) until visible—entities, portrait RNG, text polls, cursor, and Search custody stay paused ([below](#field-windows-hidden-at-input)). |
| **Menu / Save entry settlement** (`BeginMenuEntry` / `HasSettledFieldEntry`) | System Menu, direct Save, and returned Church Save from ordinary field control stop new moves/interactions and advance normal enabled steps until committed player motion, visible follower motion/`WaitingForMotion`, and visible sprite readiness settle (bounded to **120 steps**, never waiting for ambient NPC scripts). Cancel, OS pause, Quit, budget exhaustion (`save-entry-budget`), or unexpected transition (`save-entry-transition`) cancels settlement without saving (Quit bypasses settlement and uses conservative `_savedRevision != Current.Revision` unsaved-progress confirmation). After settlement, the host freezes dispatch, runs `ObserveFieldMusic`, and queries `SettledFieldSnapshot` (stricter than `HasSettledFieldEntry` and `CanWaitAtInput`). |
| **Story waits, text, choices, services, music, battles** | Ordinary walking scheduling yields; each consumer enforces its own token, logical-work, delivery-receipt, and input contract (never flattened into one generic "press a key to continue" rule). |

### Field Windows Hidden at Input

While `FieldSearchWait` or a logically complete `FieldTextWait` has `Story.LogicalView.HideWindows == true` (`NeedsFieldWindowService`), the exploration clock submits `AdvanceSimulation(wait.Token)` to advance only logical camera/window geometry and consume `WindowFixPending` until the first unhidden step. Entity updates, portrait RNG, text polls, script cursor, and Search custody remain paused; Confirm while hidden creates no reading intent (Cancel can still dismiss a `FieldSearchWait` during handoff). Historical Map17 (`#2066`) and Map43 incident receipts live in [Session and Program Records](../evidence/session-and-program-records.md#hidden-window-and-search-after-movement-incidents-2066).

---

## Definitions and Execution

Format-v7 battle packages and format-v8 exploration packages (embedding a format-v7 battle, `world`, and `start`) link all call/jump/branch targets (including untaken branches) at admission time; runtime-populated entity references are validated when reached. Known unimplemented source operations retain source-attributed stop instructions.

- **Blocking waits & batching:** A blocking instruction keeps its PC until its exact `WaitToken` completes; stale or wrong tokens/revisions reject. Elapsed 60 Hz batches stop at newly reached wait/input boundaries and never drain a new dialogue or choice automatically.
- **Entity motion & timers:** `OriginalMapTraversal` owns area, collision, and stair rules (`384` fixed units/tile, movement before action dispatch). `ac_moveRel` redispatches immediately; directional shorthands wait for arrival. Source `wait-timer` compares signed low bytes (`esc00_wait`), while legacy `wait`/`ticks` keep unsigned comparisons. True source jump-to-idle compiles to terminal `idle` (no active-script Busy); source cutscene waits check script-idle whereas ordinary field movement checks physical completion.

[ExplorationPresentationReader](../../src/Sf2.Remake.Content/Scenarios/ExplorationPresentationReader.cs)
decodes each `present` row into a `PresentCue`. When the program reaches the cue,
[PresentationCueRunner](../../src/Sf2.Remake.Application/Runtime/Exploration/PresentationCueRunner.cs)
resolves live entities, music and display state and selects the wait or full fade.
[ProgramRunner](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs)
owns the cursor, callers, observations and failure prefix. A full fade enters through
`MapTransfer.BeginFade`, which commits its own wait once and bypasses the ordinary instruction commit.

### Exploration Start Setup

`MapTransfer.Build` selects the map setup from start flags in declaration order (last set flag wins, including an alias back to default), and `ExplorationDispatcher.Initialize` uses that exact selected setup for default `OnLoad` (including setups with no `OnLoad`). An explicit `EntryProgram` replaces default entry at instruction zero without replacing population (`FieldInput` continuation vs. `MapLoaded` for omitted entry). Ordinary New Game captures its initial `new-game` bootstrap before running `OnLoad`; `SettledFieldSnapshot.Build` (v6 Continue) restores the exact captured visit without running `OnLoad`.

### Authoring Conditional Programs

Public v8 authored packages (`world.programs[].instructions`) branch, call, and return purely from external data targets (`{program, instruction}`) without C# package-name dispatch; see `story-rule-demo-a.json` / `story-rule-demo-b.json` and [Rule Author Workflow](../domain/gameplay-rules.md#rule-author-workflow-and-diagnostics).

---

## Source Story Policy

[`SourceStoryInstruction`](../../src/Sf2.Remake.Application/Content/Scenarios/StoryProgram.cs) delegates source-only compatibility operations to [`ISourceStoryPolicy`](../../src/Sf2.Remake.Application/Runtime/Exploration/ISourceStoryPolicy.cs). [`Sf2StoryPolicy`](../../src/Sf2.Remake.Application/Gameplay/Sf2/Sf2StoryPolicy.cs) owns the bounded Map3 `byte-513a8:1` inactive-scratch hide guard (returning only a `SourceStoryCandidate` validated by `SourceStoryRules` while `ProgramRunner` retains PC/stack/commit authority). Explicitly authored compositions select [`AuthoredStoryPolicy`](../../src/Sf2.Remake.Application/Gameplay/Authored/AuthoredStoryPolicy.cs), which rejects source-only instructions at the reached PC.

### Selected Rules During Map Transfer

`TransferToMap`, queued warps, delayed map loads, and battle returns explicitly propagate the session's bound `SessionRules` through `MapTransfer` and `BattleEntry` without silently falling back to SF2 rules. When `NewBattle != null`, a completed/unlocked destination consults `EnterCompletedBattle` before map rebuild or `OnLoad` (unexpected policy exceptions report `InvariantFailure` / `battle-policy-failure` while retaining committed flags and transfer PC for clean retry).

---

## Bound Field Text, Portraits, Choices, and Confirm Rules

Field reading has **distinct consumers** governed by `SessionContract.CanWaitForText`, `CanWaitForChoice`, and `StoryState.TextSettings` (`messageSpeed`, `mouthControl`, `viewSpeed`):

### Portrait Lifecycle and Plain Current-Input Wait

`StoryState.PortraitWindow` is persistent `Unknown`, `Closed`, or `Open`. `open-portrait` preserves `Open`/`Unknown` and resolves sprite metadata only from `Closed`; only executed `close-portrait` establishes `Closed`. Source lowering emits `explicitWindows: true` (`nextSingleText` = portrait lookup -> DisplayText -> portrait close -> text close -> `Sleep(10)`; `nextText` leaves windows open; `FFFF` skips lookup without closing).

`WaitForTextInput` (plain input-first consumer, e.g. post-JOIN) admits `WaitForText(token)` when open text + proven `Closed` portrait + field continuation + settled player/sprites hold (executing enabled entity service once), whereas `Acknowledge` returns **immediately with no accepting-poll tick**. Generic `AdvanceSimulation` is rejected at this consumer.

### W1 in a Suppressed Entity Event

Admitted with explicit windows, `EntityEventContext`, `Closed` portrait, portrait-less speaker metadata, and `EntitiesRunning=false`. `W1TextWait` separates `CompleteTextReveal` (actual host delivery receipt, zero tick/RNG) from input polling: every optional `WaitForText` and the accepting `Acknowledge` run the 4-stage preamble (main-seed draw256, copy into bits `31..24` of `Party.ThinkingSeed`, one suppressed service, input decision). Trailing spans complete automatically after delivery without inventing an Ack or SFX67.

### Bound Field Text Work

When `start.textSettings` is present (`FieldTextWait`), Application executes source font widths (`world.textFont`), 29×8 window open/scroll/close geometry, speed-dependent glyph delays (`4/2/1/0` opportunities), and `wait-view` camera settlement (`LogicalView`, deadbands `1536`/`2304`, speeds `24`/`32`) in exact order (`entity -> view/scroll/window -> registered portrait`). `CompleteTextReveal` never supplies ticks or polls; optional `WaitForText` and accepting `Acknowledge` run the ordered poll/copy/service preamble (`W2` adds the 20-step indicator and SFX67; `W1` adds no SFX67).

### Bound Entity-Event Portrait

The bound wrapper opens the actor's portrait before its facing service, suppresses entity service for the handler, and registers `OpenPortraitWindow.Work` (4-step move, SFX65, blink/mouth counters driven by main RNG after entity/view/window services, gated by typewriting). `call.activateEntities` preserves Trap6 activation through close; `end-map-script` runs `wait-view` when text is open before restoring facing and closing portrait then dialogue.

### Source Zone Caller

Source-produced `source-zone` events compile `eas_Init`, run the producing entity pass before handler entry, and track caller ownership in `StoryState.EventCaller` (`ZoneEventContext` vs. `EntityEventContext`). On return, the zone closes portrait and dialogue and owns `ZoneArrivalWait` until physical-coordinate arrival (script-idle/Busy is not the zone return condition).

### Bound Map-Initialization Lifecycle

Bound text/view settings admit `MapLoaded` initialization with live portraits, `D1` (22 neutral services, skipped when mouth control is nonzero, interruptible by fresh reading Confirm), and speakerless `FF` narration. The field camera profile admits layer `0`/`254`/`255` with independent secondary `128`/`192`/`256` parallax and `0–63` offsets. Only the outer init return restores field following.

### Source-Bound Yes/No Lifecycle

`ChooseYesNo` (`ChoiceWait`) runs opening geometry -> `ChoiceHeldInput` genuine held-input release -> conditioned `PollChoice` (`Left`/`Right`/`Cancel`/`ConfirmC`/`ConfirmA`, SFX65/66, no generic SFX67) -> closing geometry -> 10-service return delay, leaving dialogue/portrait open. `StoryState.WindowFixPending` propagates hidden-pass window refreshes across map init and waits.

### Raw Field Display

Bound explicit-window `ShowText` with `WaitForAcknowledgement=false` still uses `FieldTextWait` and `FinishDelivery` without inventing an Ack or closing the window. Bound `PresentCue(SoundWait)` without a finite music profile stops cleanly as `UnsupportedCapability` (`field-music-progress-unbound`) at `program.presentation` rather than releasing on audio playback.

## Confirm During Field Story Waits

Confirm never bypasses required logical work, delivery receipts, or distinct wait gates; OS focus loss clears ordinary physical reading/recruitment intent and pacing debt (while pausing processing unless background execution is enabled), and loss of visibility or tree pause clears reading/recruitment intent with zero elapsed debt:

- **D1 vs. D3 delays:** A fresh reading Confirm can end `D1` pauses within the active displayed span (resuming saved typewriting and remaining glyph/window work, then acknowledging once visible, fully read, and at logical input; bounded by page reading, `CLEAR`, owner loss, or a new token). Without Confirm, `D1` keeps its 22 neutral services. `D3` (120 VInts) uses its separate held-input interrupt path (`InterruptTextDelay`), leaving subsequent acknowledgement pending.
- **Eligible finite join music (`CompleteJoinMusicWait`):** When `MusicWait` matches active generation for sound command `19` or `20` and the next instruction is `PreviousMusic` (`EntrySkip == null`), a fresh mapped Confirm batches remaining logical services through the final group and records an explicit skipped-delivery receipt so `PreviousMusic` restores the earlier track; the following plain acknowledgement still requires release and a fresh press.
- **Other waits:** Camera, actor motion, fades, ordinary tick waits, choices, and non-eligible music keep their own completion contracts.

---

## Modern Finite Music

[ExplorationMusicRunner](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationMusicRunner.cs) tracks `MusicProgress` (cue, semantic generation, previous stack, derived `ExplorationViewContext` map/area, logical step toward optional non-looping `modernEndStep`, actual completion, and previous-track eligibility) before each bound common service, independent of entity enablement and PCM duration:

- **`MusicWait` completion:** Samples logical end in 3-service groups and requires **both** logical completion and a matching delivery receipt (`CompleteMusic(generation, cue)` for natural finish, or `CompleteJoinMusicWait` skipped-delivery receipt for eligible command 19/20 join cues). Wrong, stale, or duplicate receipts reject; context drift reports Unsupported.
- **Implicit context invalidation:** Intermediate map/area changes outside a helper invalidate `HistoryBound` so stale stacks cannot silently revive; subsequent ordinary field input on a changed map/area binds the current map cue via `SessionAudio.Observe` without advancing time or RNG.

### Map Initialization Music

On a bound black-palette field load (including preserve warps across areas), map setup owns music (`MapMusicPending`) through nested calls/waits until return, carrying known `MusicProgress` into the destination and deciding on return—from base/current palette words—whether to request destination field music before reveal or keep setup playback. See [Audio](../godot/audio.md#map-initialization-and-field-music).

---

## Camera, Nods, Scenes, Entity Retirement, and Connected Handoffs

### Source-Bound Camera

- **Application logical contract (`LogicalView`):** `SetCameraTarget` installs logical plane destinations in `LogicalView` (`TargetSlot = null` for `FF` detach, preserving positions and follow counter); `CameraWait` reuses `ViewWait` settlement with no wall-clock duration. `ExplorationViewRunner` advances scrolling and actor follow deadbands deterministically from logical state alone.
- **Godot projection branches ([ExplorationPresentation.cs](../../game/src/Exploration/ExplorationPresentation.cs)):**
  - *Direct logical projection (`UsesLogicalCamera`):* Selected when `LogicalView` is present **and** either `TargetSlot == null` or the map declares `ScenePalette`. Draws project foreground from `A/16` and background from `B/16` (with centered modern viewport framing and 8 px tile-priority occlusion passes recorded in `cameraProjection.occlusionDraws`). The opening program supplies the live pose before the actor reveal, including during the blank-layout fade. [Opening camera and version pairing](opening-session-lifecycle.md#pre-title-opening-title-and-witch-entry)
  - *Clamped actor-follow projection (otherwise):* When `LogicalView` follows a live `TargetSlot` on a non-`ScenePalette` map (or when `LogicalView` is absent), `UpdateCamera` tracks the live actor through `WorldViewportLayout.Focus` / `Advance`, and drawing applies plane parallax and area clamping from that resulting camera; see [Godot Presentation](../godot/presentation.md#current-presentation-ownership-and-routes) and [Display Composition Contract](../godot/display-composition-contract.md). The [dual-axis target-following rear plane](dark-caves-bedoe.md#dark-cave-aperture-projection) anchors its aperture to the rendered target.

### Source-Bound Nod

`NodWait` runs 40 common services (animation `FF`, transformed sprite at 10..29, normal at 30..39) joined with actual presentation completion; early receipts cannot skip services and late receipts add no ticks.

### Bound Before-Battle Scene and Windows

`BeforeBattleFinished`/`EnteringBattle` programs with bound text/view admit explicit portrait/text/view services, black and white `FullFadeWait` (white uses period 1 + 7 base-derived positive offsets + extra service; reduced-flash holds alpha 0 while completing logical work), `camera-entity` physical tracking (`TargetSlot`), and `scene-map`/`scene-entities`/`setup-entities` replacements.

- **Victory scene map-space camera (`#2414`, accepted at `fcac6b25`):** For a victory scene on the encounter's source map, the camera operand selects the declared map area before installing encounter local follow bounds. Map-space origins beyond the displaced battle rectangle clip against the declared area and draw the source layout with later script edits, while local origins retain encounter clipping and draw the working layout (e.g. [Battle08](battle08-new-granseal.md) full-map camera vs. [Battle21](battle21-devils-tail.md) local camera). Plane binding survives pans and layout-retaining reloads and clears on layout reset.
- **Battle loader handoff:** After `BeforeBattleFinished`, `BattleEntry` initializes `ActiveBattle` and runs `BattleLoad`/`BattleStart` under `PresentationWait` (preserving frozen field Display/view/settings without adding field ticks) before `BattleTurnFlow` generates round 1.

### Field Entity Retirement

- **Alias-removing Hide (`HideEntity`):** Parks current and destination coordinates at `$7000`, removes every alias to the slot, removes the slot from `CurrentEntities`, and clears inbound/outbound `Follower` links while retaining the dormant physical record (repeat alias-removing Hide safely retires that same hidden, unlisted, unaliased record; slot reallocation clears prior inbound links).
- **Hide with aliases retained:** Parks and unlists the record while keeping script identity available.
- **Retained-population arrivals:** Scrolls and same-map `Preserve` use `FollowerMotion.Arrive` to place the player and current-list members of the player-rooted physical chain at the entrance. Both structured `Follower` links and vehicle-installed follower action loops qualify. Vehicle loops resume from their existing action cursor with local motion, while scene-owned actors and parked or detached records remain where their callers put them.

### Field-Player Binding Across Connected Battles

`BattleEntry` captures `FieldPlayerBinding` (live player ID and speed) at battle initialization commit and clears it with `EnteringBattle` only after the complete outcome/return program finishes. Authored non-source-population fields retain live `XSpeed`; source-population fields retain logical `entity-0` / slot 0 and reset outcome projection speed to `32`.

### Finite Defeated-Scene Staging

`BattleDefeatedProgram` projects suspended combat onto the field interpreter under `DefeatedProgramFinished` as a bounded staging context (not a second resource authority). Reached instructions are allowlisted (control flow, flags, text/choices/waits, camera/presentation except battle-load, actor pose/motion/following, visibility, local layout); resource/membership/service/warp/scene-replacement instructions stop as `UnsupportedCapability` (`defeated-program-instruction`). Completion transfers only RNG seeds back to combat while preserving suspended battle HP/MP, custody, gold, queue, and death credit.

---

## Skip Policies

## Field Dialogue Segment Skip

A fresh mapped Cancel starts `SkipDialogueSegment(token)` at scripted field or outcome reading,
or at a battle round program’s `DialogueWait`. Ordinary field, item-triggered story, defeated-actor
staging, victory, defeat and return each keep their actual caller. A retained battle route in an
outcome is valid. The active receiver advances text and neutral ticks in bounded batches and yields
for actual camera, scene, sprite, fade and music delivery. [DialogueSegmentSkip.cs](../../src/Sf2.Remake.Application/Runtime/Exploration/DialogueSegmentSkip.cs)

The interpreter clears the request at a decision, service, authored boundary, independent map,
warp or battle admission, field input, outcome return, staged actor’s return to combat, and
round-program return before appearance or queue work. The host requires neutral input before
held Cancel can reach the next owner. Faults, timeout and the operation limit retain the committed
prefix. The [coverage matrix](dialogue-skip-design.md#current-coverage) identifies the owner for
entry, services, receipts, host modals and combat commands.

## Battle-Entry Skip Agreement

Separate bounded UX policy (`BattleEntrySkip`) for `EnteringBattle` continuations (`BeforeBattleFinished`, `BattleLoadFinished`, `BattleStartFinished`, excluding decisions, services and stopped failures):

- One `SkipBattleEntry` request drives `ProgramRunner` and normal wait reducers in bounded batches—executing every mandatory entity, camera, text, fade, music, and RNG step without setting `IntroFlag` or fabricating outcomes.
- Real sprite readiness and `BattleLoad` mounts remain required; suppressed visuals/audio carry an explicit entry-skip disposition.
- Disarms automatically on choice, naming or service admission, entry exit before `BattleAdvancer` (including enemy-first rounds), focus loss, or acceleration budget exhaustion, with input release barriers guarding choice and combat handoff. See [Battle-Entry Skip Presentation](../godot/battle-entry-skip.md).

---

## Field and Battle Transaction Continuations

Each gameplay transaction runs through `GameSession` with revision-checked commands, immutable wait tokens, and no second state authority.

### Field Search and Revisit State

`FieldSearch` commits item grant, source placement flag, and opened chest block in one revision (`FieldSearchWait` owns dismissal; unavailable warps check before movement/fades; `ExplorationInteractionQuery` scans past desk/counter markers matching `GetActivatedEntity`). See [Opening Search](opening-session-lifecycle.md#implemented-opening-search) and [Campaign Field Search](campaign-field-search.md#map-and-setup-inventory).

Field preparation (`FieldCommands`) and Church (`ChurchWait`) share the same revision-checked envelope (queries/previews/Cancel leave state and RNG untouched; `ChurchWait` preserves the call stack, rechecks live offers before single-revision payment/effect publication, and defers Church Record until settled field return); see [Field Preparation](opening-session-lifecycle.md#implemented-field-preparation) and [Opening & Shared Church](opening-session-lifecycle.md#implemented-opening-church).

### Rare Stock and Deals Repurchase

`ShopService` (`ShopWait`, Buy/Sell/Repair/Deals) shares `BattleItemCustody` with Drop and undelivered rewards. Deals lists catalogued positive-count items excluded from the shop's regular stock (list price, atomic gold/grant/decrement); rare Sell credits `floor(price * 3/4)` and increments Deals up to 15 while refusing unsellable, equipped cursed, unsupported, or broken items. See [Field & Shop UI](../godot/field-and-shop.md#hassan-deals-and-cold-continue) and [Campaign Shops](../content/profiles-and-trust.md#ordinary-campaign-shops).

### Caravan Boarding, Travel and Landing

`CaravanPrograms` executes typed numeric events `2` (board on `0x3800` with `F65`) and `4` (land on admitted `< 0xC000` terrain) using `ExplorationState.TravelMode`, unshrunk vehicle bounds, `0x6000` parking, `PhysicalEntityWait` on the last suffix actor, and source follower-script reinstall before committing `mode 0`. See [Caravan Travel](caravan-travel.md) and [Caravan Services](caravan-services-design.md).

### Battle Search and Chest Return

`BattleSearchContinuation` reads settled preview destination and delivered facing (replacing Down Stay with Search on registered `0x1800` chests), commits actor-only item/gold + durable receipt flag atomically, and resumes Stay/after-turn/queue (or enemy counter-reset on private Battle15) only after reveal and acknowledgement; full/occupied/Cancel return free. See [Battle15 Chest](east-shrine-panel.md#optional-battle-chest).

### Battle Discard Selection and Completion

`BattleDiscardContinuation` (`BeginDiscard` -> `SelectDiscardItem` -> confirm) publishes loadout/Deals once while retaining `ActionChoice` and movement preview behind `BattleDiscardState` (free interaction: no scene, Stay, or turn consumption; outer Cancel keeps committed drop). Other battle action continuations—`BattleGiveContinuation` (movement + transfer -> no-scene Stay), `BeginEquipment` (free equip returning to `ActionChoice`), ordered `AURA` recovery (`ValidateHealing`), `DISPEL`/silence (`BattleAfterTurnContinuation`), `BattleRoundContinuation` (activation -> first eligible region program via `BattleStoryOperations` -> whole-list spawn/appearance -> `GenerateQueue`), `PrismLaserShot` (known-none `BattleDeathCredit`), and Taros `Ineffective` (`amount 0`, withheld until reaction entry)—share the same single-publisher contract; full rule provenance lives in [Gameplay Rules](../domain/gameplay-rules.md).

### Paid Retreat and Field Return

`BattleRetreatContinuation` owns both `EGRESS` (`SpellRetreatPayment`, MP paid before text) and `Angel Wing` (`ItemRetreatPayment`, slot compacted before text; zero MP/EXP/RNG). After reveal/ack/effect/close, clears unlock only if completion is set, resolves admitted `StoryState.EgressMap` savepoint, heals living/immortal allies (7/28 exception), and runs `ReturnProgram` under `OutcomeMapLoaded`.

### Battle Item Custody and Receipt Playback

`BattleItemCustody` (drop-once bits + Deals counts; `null` = unknown, rejected by drop-enabled admission) is owned by `EngineBattleState` in battle and `Party` in field and preserved across all party reconstructions. Physical construction commits inventory/once/Deals once; `ItemDroppedMessage` / `ItemReceivedMessage` play after death messages without re-mutating custody.

### Ordered Leader Cleanup and Retained Accounting

`BattleActionCommitter` evaluates the defeated hook and launches `BattleFieldDeathContinuation` (12 spin -> 3 exit -> 1 settle; single accounting commit at last exit) using `EngineBattleState.DeathCredit` (`FirstAlly` or known-none laser; missing context fails `death-first-ally-context`) before defeat-first outcome selection.

### Poison After-Turn Continuation

`BattlePoisonContinuation` runs after normal action/sleep/silence when battle is unresolved and the acting actor is alive/placed: `PoisonDamageMessage` publishes clamped HP; lethal damage plays `PoisonExhaustedMessage` -> field-death batch -> `AfterTurn` direct return to second outcome/queue pass.

### Jaro Victory Program Continuation

`OutcomePartyOperations` executes authored post-victory recruitment (`join 23` -> AI-bit clear -> `leave 23` -> clear `432` / set `532` -> return program) through per-instruction commits under `VictoryProgramFinished`, preserving committed prefix on retry.

---

## Remaining Source Boundaries

- **Static source & code inspection boundary:** Pinned SF2DISASM (`c834c652`) static structure and C# contract audits establish remake rules and source call structure—never new original-hardware timing, DMA/VInt frame equivalence, natural original reach, or unchecked-memory parity.
- **Retained Unknowns:** Settlement-budget adequacy for every legal follower configuration, original offscreen/standing cadence, future text-idle policy, complete enabled VInt tables, original audio waveforms/tempos, and uninspected optional branches remain **Unknown** or **Unsupported** until explicitly admitted by their owning issues.

---

## Historical Session and Program Records (Moved)

Baseline diagnoses, pre-v6 clock receipts, incident replays, M3–M5 reference-retirement history, and historical single-slice route chronicles moved to [Session and Program Records](../evidence/session-and-program-records.md) (verbatim pre-split archive pinned at [`b78c9514`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b78c9514aeb1dc7ab1a02b900a736e264744dcdf/remake/docs/application/session-and-programs.md)):

| Historical anchor | Archived record |
| --- | --- |
| <a id="finite-galam-shop-transactions"></a>`#finite-galam-shop-transactions` | [Finite Galam shop transactions](../evidence/session-and-program-records.md#finite-galam-shop-transactions) |
| <a id="yeel-guide-zone-request-and-sleep-continuation"></a>`#yeel-guide-zone-request-and-sleep-continuation` | [Yeel guide, zone request and sleep continuation](../evidence/session-and-program-records.md#yeel-guide-zone-request-and-sleep-continuation) |
| <a id="battle02-outcomes-and-live-facing"></a>`#battle02-outcomes-and-live-facing` | [Battle02 outcomes and live facing](../evidence/session-and-program-records.md#battle02-outcomes-and-live-facing) |
| <a id="original-map-3-opening"></a>`#original-map-3-opening` | [Original Map 3 opening](../evidence/session-and-program-records.md#original-map-3-opening) |
| <a id="castle-palace-astral-and-tower"></a>`#castle-palace-astral-and-tower` | [Castle, palace, Astral and tower](../evidence/session-and-program-records.md#castle-palace-astral-and-tower) |
| <a id="battle01-admission-and-first-input"></a>`#battle01-admission-and-first-input` | [Battle01 admission and first input](../evidence/session-and-program-records.md#battle01-admission-and-first-input) |
| <a id="battle01-outcome-after-program-and-return"></a>`#battle01-outcome-after-program-and-return` | [Battle01 outcome, after-program and return](../evidence/session-and-program-records.md#battle01-outcome-after-program-and-return) |
| <a id="continuous-second-encounter-boundary"></a>`#continuous-second-encounter-boundary` | [Continuous second-encounter boundary](../evidence/session-and-program-records.md#continuous-second-encounter-boundary) |
