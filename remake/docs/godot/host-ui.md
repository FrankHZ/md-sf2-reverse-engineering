# Host Menu, preferences and save return

## Scope and ownership

This is the player-facing specification for the host family in the [UI index](ui-scene-review.md#7-host-menu-settings-save-and-recovery).
Use the [shared visual language](ui-design-language.md#components) for controls, spacing,
[reading roles](ui-design-language.md#large-text-mode), [focus and return](ui-design-language.md#focus-action-and-return),
and [overflow](ui-design-language.md#reading-without-shrinking). Entry artwork and dialogue stay with
[Opening, Title and Witch](presentation.md#ordinary-godot-host). The
[field lifecycle](../application/opening-session-lifecycle.md#state-authority-unified-field-snapshots-and-saveload)
and [battle persistence](../application/battle-save-and-continue.md#implemented-ordinary-host-boundary-c)
own gameplay eligibility, storage and reconstruction.

[Verification routes](../verification/host.md#choose-verification-by-changed-host-behavior) and
[historical records](../evidence/host-verification-records.md#system-settings-and-numbered-save-records)
state the fixtures, samples and limits. Confirmed below identifies the accepted contract with its
code or bounded observation. The cited native runs cover the paths they exercised. Human review,
physical input and desktop/DPI behavior beyond the named samples remain **Unknown**.

<a id="persistent-menu-entry"></a>

## Persistent Menu entry and bottom ActionHintBar

- **Callers / entry.** From ordinary field or battle play, use the **Menu** button (`SystemMenuEntry`)
  inside the host-owned bottom [`ActionHintBar`](../../game/src/UI/ActionHintBar.cs) or the installed
  Menu binding (`#2787`). Fresh preferences use Escape / Start. Gameplay children consume contextual
  Back before a fresh base-level Menu press can enter. The pointer button can cover eligible
  children directly. Party/preparation must close before host entry. Field motion uses the
  existing bounded menu-entry settlement.
- **Regions & fields.** `ActionHintBar` (`ZIndex = 200`, last child of `HostUi`) retires the
  floating top-right 180×72 Menu button, releases the top-right `BelowMenu = 128` avoidance tax
  (`BelowMenu = 32 = GameplayInset`), and consolidates operation hints across gameplay, dialogue,
  services, battle and host modals (`#2787` / `#2793`), anchoring a split bottom dock aligned
  horizontally to `StoryDialoguePanel`'s 1440-unit rail (`ActionBarMaxWidth = 1440`, centered
  inside the [decoupled gameplay placement area](ui-design-language.md#relative-menu-placement-at-high-resolution-2457))
  with bottom edge at `ui_h - 26` (`ActionBarBottomInset = 26`, `ActionBarHeight = 82`,
  `ActionBarGap = 12`, `AboveActionBar = 120`). Both capsules use the shared SF2 9-slice gold
  frame (`StoryTheme.PanelFrame`): the bottom-left `HintCapsule` hugs its content width and
  renders live paradigm keycap badges + verbs (`KeyboardMouse`, `KeyboardOnly`, `Gamepad`) plus
  ephemeral status notices; the open center stays completely transparent and click-through to the
  world/battlefield; the bottom-right `ActionCapsule` hugs the active contextual action button
  (`FieldMenuShortcut` — field Adventure, battle inspection Back, discard Cancel, or modal
  Back/Close) and `SystemMenuEntry` (`29px` gold badge + `36px` title). `ActionHintBar.Covers(uiPos)`
  shields only the visible left and right capsules from gameplay pointer routing so clicks on
  controls never leak while clicks in the open center reach gameplay. The binding tooltip stays on
  `SystemMenuEntry` and shows the installed binding plus the pad-unavailable reason when
  applicable. `GameRoot.RefreshActionBar()` switches `ActionHintBar` to the top-most active modal
  layer (`WindowQuit`, `WindowRecovery`, `Settings`, `NameEntry`, `SaveSlots`, `Entry`,
  `SystemMenu`) rather than hiding it under host cover; only `Opening` and `MemberPageView`
  (which mounts its own matching single-bar `PartyFooter`) hide `ActionHintBar`.
- **Actions.** A complete pointer activation or admitted mapped press opens [System](#system-menu).
  A viewport or client-transform change expires the old press. Back during pending field
  settlement cancels that request. A child back-out consumes that input.
- **Service lists.** Scrolling a list or reading item details keeps the selected row.
  In Shop, Caravan, Prepare and Smith, mapped Confirm first brings a clipped selection
  back into view. A fresh Confirm chooses it. Back from a provisional page restores
  the caller's row, including a declined Church promotion. Empty Deals stock offers
  only Back. An unavailable Deals service explains the refusal at the Shop menu.
- **States.** Custom and legacy bindings retain their assigned rows. A child, settlement failure
  or missing pad alternative can limit entry. The [input owner](input-remapping.md#system-menu-defaults-and-input-precedence-2287)
  defines precedence and keyboard fallback.
- **Status & evidence.** Implemented. **Confirmed** for bounded input, paradigm switching, bottom-bar
  containment, and pointer isolation paths (`#2787`). See
  [Menu precedence](input-remapping.md#bounded-ordinary-input-observation) and
  [desktop picking](../verification/host.md#native-system-menu-button-hit-area). The separate
  [#2434](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434) top-right button
  picking report is superseded in geometry by retiring the floating top-right button; physical
  desktop mouse picking on scaled near-4K clients remains **Unknown** until desktop-verified.

<a id="access-through-the-finite-demo"></a>

## System Menu

- **Callers / entry.** The persistent entry covers a live field or battle caller. Settings is
  selected on each new opening. Opening the pointer cover can retain a battle choice or story
  reader while denying commands whose underlying boundary is busy.
- **Regions & fields.** The centered panel widens to 960 logical units (matching Settings) and
  fits its content vertically up to 920 logical units. Save, Load, Settings and
  [Difficulty](#difficulty) sit above a divider separating New Game and Quit.
  Unavailable commands remain visibly disabled. The difficulty row carries its own reason.
  When other commands are unavailable or no controller Menu binding is free, a deduplicated
  36-unit notice block (`SystemMenuNotice`) explains why below the actions (sharing one line for
  Save/Load and merging simultaneous Settings/New Game notices) and hides completely when all
  actions are available and a controller Menu binding is free. Only genuinely long overflow activates the bounded scroll region. The
  36-unit title stays outside the scroll region, while mapped navigation, scroll-reading (when the
  scrollbar is visible), and Close cues live in the global bottom `ActionHintBar` (replacing the
  retired internal `SystemMenuHint` footer).
- **Actions.** Up/Down selects enabled rows. Left/Right and the wheel read long notices when the
  scroll region overflows. Confirm or a completed pointer click invokes the enabled row inside the
  reading viewport.
  [Save and Load](#access-by-caller) share the live save-offer gate. [Settings](#settings)
  requires an admitted Settings caller. New Game requires the live session to be waiting at
  input with Party closed. It opens [Session replacement](#session-replacement).
  [Quit](#quit) is available on the root. Cancel, right-click or Menu resumes the covered caller.
- **States.** A covered command restores its originating row where its child specifies Back.
  Resume preserves pending phases and candidates and requires fresh input. Failed field entry
  or save validation exposes the deduplicated reason in `SystemMenuNotice` while disabling both
  Save and Load. The offer is evaluated against the current session. A paused picture or completed
  animation alone confers no eligibility.
- **Status & evidence.** Implemented. **Confirmed** for bounded entry, refusal and return paths.
  See [native System Menu overflow](../verification/host.md#native-system-menu-overflow-2457),
  [host cases](../verification/host.md#finite-host-menu-cases) and
  [#2554](../evidence/host-verification-records.md#entry-and-host-reading-sizes-2457).

### Difficulty

[EnemyTargetingHost](../../game/src/Entry/EnemyTargetingHost.cs) uses the same
`SaveSlotView` choices in [New Game](presentation.md#difficulty) and System.
The four buttons are Normal, Hard, Ouch and Super. Up/Down or pointer movement changes
focus and the explanation above the buttons. The selected label stays on the draft.
Confirm or a completed click chooses. For **Normal (legacy)** or **Focused (test)**,
System shows the stored label. The picker focuses Normal without marking a row.
Cancel preserves the old value. Only Apply can replace it for future battles.
Left/Right and wheel read overflow. Cancel or right-click returns one page.

System shows **Next battle** and, during combat, **This battle**. It queries the
[session offer](../application/enemy-difficulty.md#when-a-choice-takes-effect) after
the usual music observation. Enable only at settled field control or player Movement
at origin in a routed journey. Inspection also blocks edits. The terminal battle only
shows its active difficulty.

The confirmation shows the proposed next value and save reminder, with Back selected.
Back reopens that draft. Apply submits the original offer once and leaves the saved
revision alone. A refusal shows its reason. Dismissal, list Cancel and successful
Apply refresh the System row from the session. Resume restores the underlying cursor.
[Short trial](../verification/host.md#difficulty-trial)

### Session replacement

- **Callers / entry.** System → New Game when the current session can wait at input.
- **Regions & fields.** The replacement message, New Game and Settings. Settings starts
  selected on first entry. Canceling the write picker restores New Game.
- **Actions.** New Game enters the [write picker](#numbered-save-history). Settings opens
  its draft and returns to this entry. Back restores System's New Game row.
- **States.** The live caller stays paused until a new journey successfully replaces it.
  Entry or save refusal leaves that caller available. Back out of naming or final Start
  through the New Game path in the [caller table](#access-by-caller).
- **Status & evidence.** Implemented. **Confirmed** by the accepted
  [entry lifecycle](../application/opening-session-lifecycle.md#new-game-construction) and
  [replacement entry](../../game/src/Entry/SessionEntryView.cs).

### Who owns an asynchronous request

**Decision.** Keep [GameRoot](../../game/src/GameRoot.cs) responsible for the live session and
use [LoadEntry](../../game/src/Entry/EntryLoadingHost.cs) for one read or publication at a time.
A request object could group the captured references, Back action and cancellation flags. It
would still need the root to check the current panel, arbitrate close and recovery, and dispatch
the next input. One Continue spans several such requests, and an uncertain write can outlive
even the session. Keeping those checks together avoids a second owner for the handoff.

**Confirmed in source.** The Godot thread owns panel callbacks, deferred actions and mounting.

- **Read or cancel.** `LoadEntry` sets `_entryLoading`, captures the slot panel, entry, session
  and panel Back action, then runs the work via `Task.Run`. It collects the result on the Godot
  thread through `ProcessFrame`. `Current()` rejects delivery after root exit, removal or queued
  deletion of the root or panel, or replacement of the panel, entry or session.
  [Cancel](../../game/src/Entry/SaveSlotView.cs) lets the work finish and discards the read.
  In `finally` the host drops the exit subscription and clears busy state. Only a current owner
  finishes loading and disarms input. Deferred Back rechecks ownership before invoking the
  captured [caller](#access-by-caller), which can itself start another read.
- **Publish.** [PublishSlot](../../game/src/Entry/OpeningPersistenceHost.cs) disables Cancel
  for Save, New Game and backup recovery. The worker runs capture or recovery and the
  [store](../../game/src/Persistence/LocalSaveStore.cs) verifies the installed bytes. For a
  current request, `publicationObserved` records uncertainty on the Godot thread in
  `_pendingInspections` by primary path and slot **before** acting on close. On
  delivered success, Save marks the live revision clean and offers [Return](#saved-acknowledgement)
  or calls `FinishConfirmedQuit`. [New Game](../../game/src/Entry/NewGameSetupHost.cs) holds its
  candidate and audio until success transfers them to `MountSession`. Uncertainty clears them
  and offers Inspect or Cancel.
- **Cover.** [WindowSupportHost](../../game/src/Entry/WindowSupportHost.cs) routes input to
  window Quit first, then [recovery](#window-recovery). `LoadEntry` holds the result behind
  either cover and rechecks ownership and close each frame. With window Quit dismissed and
  the client supported, `RefreshWindowSupport` restores surviving views and disarms input.
- **Close.** [SettingsNotification](../../game/src/Entry/SettingsHost.cs) closes Settings and
  calls `RequestQuit`. During loading this sets `_entryQuitRequested`. Close takes priority over
  Back and discards the handoff even if the write succeeded. The current owner clears the
  flag and defers `FinishEntryQuit`, which runs only after another ownership check.
  It clears prepared resources, naming, slots and entry, then requests [Quit](#quit) for the
  original session. Pending inspection takes precedence over terminal Quit, direct exit and
  the ordinary clean or dirty prompt.
- **Mount.** `ContinueSlot` rechecks the selected pair. `RestoreRecord` prepares a detached
  session against the same definition. For [settled saves](../application/opening-session-lifecycle.md#reader-and-writer-cutover),
  `MountSession` preflights audio and a disabled battle or field view before any explicit
  [backup promotion](#recover-backup). A Witch farewell requires acknowledgement from the
  same live entry and both covers gone. If preflight fails, promotion stops or the farewell
  loses its owner, the root frees candidate resources and keeps the old session. On success it
  calls `ReleaseSession` to detach old views and dispose audio, installs the replacement and
  marks the mounted identity clean. [Input routing](ui-architecture.md#host-cover-and-return)
  drains held mapped controls before a fresh action at the restored boundary.
  [Entry attachment](../../game/src/Entry/SessionEntryView.cs) and
  [audio restoration](../../game/src/Audio/SessionAudio.cs) retain localized failures and log
  the operation, exception type and reason.

**Bonus return.** [ProcessBonusTerminal](../../game/src/Entry/BonusBattleTerminalHost.cs)
defers one Return to title with `_returnPending`. It awaits `Task.Run(source.Read)` directly,
relying on the Godot context to resume validation and prepare assets. `Owns()` checks a live root,
the same session, terminal snapshot and panel, and no terminal Quit. It rechecks after the read
and across both covers. A handled preparation failure leaves Quit available. The preparation
`finally` disposes untransferred assets and clears `_returnPending`. Success removes the panel,
clears session bookkeeping, releases the session and world text, then calls `ShowEntry` without
a write. Held mapped controls must drain before a fresh mapped action. Title clicks wait for
[pointer release](../../game/src/Entry/OpeningSequenceHost.cs).
See [Battle00 admission and return](../application/battle00-terminal-design.md#same-process-title-and-storage).

Changing choices on the same panel alone does not invalidate `Owns()`. Native callback
timing when close, resize and return overlap remains **Unknown** beyond the
[slot checks](../verification/battle-save.md#slot-inspection) and
[connected return](../application/battle00-terminal-design.md#connected-verification).

<a id="implemented-composition-and-return"></a>
<a id="settings-and-save-slots"></a>

## Settings

- **Callers / entry.** System → Settings or the settled Witch action menu, outside reading,
  setup and loading. The settled replacement entry also offers Settings. The launch override
  `--input-settings` opens read-only values and Help. Battle inspection's [Speed](#battle-speed)
  is a separate caller.
- **Regions & fields.** Display & text, Gameplay aids, Controls, Debug & diagnostics and Audio
  each open a subpage. Values show the draft. The details pane holds descriptions, validation
  or storage messages. The root footer holds Apply and Reset all settings; mapped navigation,
  details-scroll, and Back/Close cues live in the global bottom `ActionHintBar` (replacing the
  retired internal `SettingsHint` / `SettingsDetailsHint` footers) and remain usable for read-only
  Close.
- **Actions.** Use mapped Confirm or an eligible pointer release to activate a row. On category
  values, Left/Right edits and Confirm cycles or toggles. Elsewhere Left/Right can scroll the
  choices. Use the displayed Read details binding or wheel on that pane when it overflows.
  Category Back or completed right-click restores its launching row and scroll, with edits
  staged. Root Cancel discards the draft. Apply prepares and saves the entire draft, then
  returns to the same Witch/replacement phase or the Settings row in System. Reset all stages defaults,
  including controls. The displayed Magic / Spell shortcut stages the same reset as the footer.
- **States.** Installed bindings drive the open pages until Apply. Read-only values, editor,
  reset and Apply cannot be activated. An incomplete binding draft disables Apply. Validation,
  graphics preparation or storage refusal keeps the draft and presents its reason. Only a
  whole-settings reset followed by successful Apply can recover invalid preferences and preserve
  the invalid bytes in the preference backup. The preference store is independent of progress.
  A held activating input stays consumed through release, including across a binding change.
  Reading details keeps the choice focus and action positions. Resize or focus loss expires a
  pending click, including a proportional native resize with unchanged logical dimensions.
- **Status & evidence.** Implemented. **Confirmed** for bounded navigation, transaction and GUI
  picking. See [Settings verification](../verification/host.md#settings-focus-and-gui-picking),
  [input ownership](ui-architecture.md#settings-and-its-children) and
  [Reset footer](input-remapping.md#reset-footer-2290).

### Display & text

- **Callers / entry.** Select Display & text in Settings.
- **Regions & fields.** Language (English or Simplified Chinese), graphics (Original or HD),
  text mode (Gradual or Instant) and characters per second.
- **Actions.** Edit the draft with the Settings controls. The rate changes in steps of 10,
  bounded to 1–240. Reset this page stages defaults for these four values. Back retains
  the draft and restores Display & text on the root. Apply on the root publishes the changes.
- **States.** The page uses the fixed body and hint roles. Read-only values remain visible.
  A format-1 `largeText` boolean is accepted on read and omitted by ordinary Apply.
  [Reading roles and compatibility](ui-design-language.md#large-text-mode)
- **Status & evidence.** The native cases cover legacy preference load, open-page resize,
  Cancel, Apply and cold restart. Human reading comfort remains **Unknown**.
  [Fixed reading verification](../verification/host.md#fixed-reading-preference-2457)

### Gameplay aids

- **Callers / entry.** Select Gameplay aids in Settings.
- **Regions & fields.** Reduced flash, Modern guidance, Hold speed and
  Run in background. Hold speed shows its draft multiplier and the installed Accelerate binding
  in details. Help shows the installed multiplier.
- **Actions.** Toggle the three switches and cycle Hold speed through 1.5×, 2×, 2.5× and 3×.
  Reset this page stages defaults for these four values. Back restores the category row.
  Apply on the root publishes the changes for their eligible consumers.
- **States.** Reduced flash affects supported flashes and cues. Modern guidance applies in the
  field. Hold speed applies to eligible automatic opening, exploration and battle.
  Format 1 files lacking `accelerationMultiplier` load as 1.5×, also the reset value.
- **Status & evidence.** Implemented. **Confirmed** for bounded preference paths and
  [Hold speed](../verification/host.md#hold-speed-preference-2168). Subjective speed and
  readability comfort remain **Unknown**.

#### Run in background

Gameplay aids stages whether automatic opening, story, exploration and battle playback,
including audio, can continue off focus. Player actions require focus. A dialogue
acknowledgement or decision waits for fresh input. Loading, recovery and other host modal
boundaries retain their pause and admission rules. Defaults and a missing format 1
`runInBackground` field select Off. An enabled debug client can dispatch contextual commands
in either focus state and grant up to 120 ordinary frames with passive playback Off.
See [debug completion](../verification/debug-port.md#wire-contract-version-2) and
[native focus verification](../verification/host.md#native-background-playback).

#### Battle animations

[Action close-ups](battle-ui-composition.md#action-playback) always use the full screen.
Format 1 accepts a legacy boolean `battleAnimations` in ordinary preferences and read-only
`--input-settings` overrides. Neither value changes playback. Loading and Cancel leave the
file intact. Apply writes current settings without this key.
[Compatibility checks](../verification/battle-ui.md#full-screen-battle-playback)

### Controls

- **Callers / entry.** Select Controls in Settings.
- **Regions & fields.** Confirm/Cancel convention, Change controls, Help and Reset this page.
  The convention row shows the draft. Help describes the installed map.
- **Actions.** Toggle Standard or Swapped, enter [Change controls](#change-controls),
  or open [Help](#controls-help). Reset this page stages the default convention and removes
  custom binding overrides. Back restores the Controls row. Apply on the root installs the
  convention and any valid binding changes together.
- **States.** With a read-only override, Help remains openable and editing/reset stay disabled.
  Pending changes never take over navigation, hint selection or the current input edge.
- **Status & evidence.** Implemented. **Confirmed** for bounded remap, convention, reset and
  read-only paths. See [installed-controls verification](input-remapping.md#reproduce-the-installed-controls).

### Debug & diagnostics

- **Callers / entry.** Select Debug & diagnostics in Settings.
- **Regions & fields.** Diagnostics and debug auto-victory toggles. The details pane displays
  statistics when installed diagnostics are enabled. In battle the auto-victory description
  explains its admission.
- **Actions.** Change either value or reset both on this page. Back restores the category row.
  Apply publishes the values. At admitted player Movement, auto-win can act after play resumes.
- **States.** The details reader handles overflow independently of focus and footer.
  Read-only launch permits browsing. The auto-win rule retains its battle gate.
- **Status & evidence.** Implemented. **Confirmed** at the authored Movement origin and
  sampled field diagnostics. See [Movement cases](../verification/host.md#battle-system-settings-observation)
  and [#2554](../evidence/host-verification-records.md#entry-and-host-reading-sizes-2457).

### Audio

- **Callers / entry.** Select Audio in Settings.
- **Regions & fields.** Music, system and exploration effects, and battle effects, each with
  a percentage. The details pane explains adjustments or the read-only state.
  See [Audio routing](audio.md#volume-preferences).
- **Actions.** Left/Right changes the focused row by 10 points within 0–100%. Confirm or an
  eligible click increases it by 10 and cycles from 100% to 0%. Reset this page stages all
  three defaults. Back restores Audio. Apply on the root publishes and saves the mix.
- **States.** The installed mix remains active while editing. Read-only launch permits browsing.
- **Status & evidence.** Implemented. **Confirmed** by the accepted
  [volume preference owner](audio.md#volume-preferences). This pilot checked the rows and
  adjustment logic statically.


<a id="settings-from-the-battle-system-menu"></a>

### Settings applied during battle

System Settings pauses the current battle while the draft is open. Apply returns to Settings in
System. Resume restores the same phase, actor and candidate after release. A fresh Accelerate
press uses the new Hold speed. Language refreshes the current close-up and the menu, command and
inspection projections. Already-open Give, Discard, Search and Retreat result lines retain their
text. Subsequent lines use the applied language where translated content exists. A line keeps
the text mode chosen at opening, while gradual text resumes at the new rate. Acknowledgement
and presentation tokens stay in place. HD uses installed artwork where available and Original
elsewhere. Reduced flash affects later projections and cues. Apply changes the installed input
hints and diagnostics. **Confirmed** for the bounded paused-Apply boundary. See
[Movement verification](../verification/host.md#battle-system-settings-observation) and
[earlier battle Settings observations](../evidence/host-verification-records.md#battle-system-settings--historical-pre-2287-records)
for their input-version limits.

### Battle Speed

- **Callers / entry.** Settled battle inspection → empty-ground Options → Speed.
- **Regions & fields.** Two value rows show the text preset or existing custom rate and whether
  ordinary hit/coin messages are shown. Apply and Reset this page share a fixed footer.
  The bottom `ActionHintBar` follows the focused row and input device.
- **Actions.** Left/Right adjusts a value. Clicking a value cycles it in the draft.
  Choose Apply, press Confirm on a value or press Attack to save both values.
  Clicking Reset this page, confirming it or pressing Spell only stages the two defaults.
  Cancel or a completed right-click discards edits. Both Apply and Cancel return to Speed
  in Options with the inspection cursor unchanged.
- **States.** The text setting is shared with Display & text. Held input drains before return.
  Read-only launch allows reading and closing. Required messages follow the battle reader.
- **Status & evidence.** Implemented. **Confirmed** for the accepted selective message and input
  witnesses. See [Speed agreement](presentation.md#battle-speed-and-selective-messages-1650) and
  [observation](../evidence/development-verification-records.md#battle-speed-and-message-observation).

## Controls Help

- **Callers / entry.** Controls → Help from general Settings, including the read-only override.
- **Regions & fields.** Topic and page count, explanatory text, installed action alternatives,
  installed acceleration multiplier where relevant, and Previous/Next navigation; mapped paging,
  scroll and Back cues live in the global bottom `ActionHintBar` (replacing the retired internal
  `HelpHint` footer). The Adventure row lists the Cancel alternatives that can actually open it.
  Gestures use the hint role on their own lines under the corresponding descriptions.
- **Actions.** Left or Previous moves back one topic. Right, Confirm or Next advances.
  Pages wrap. Up/Down and wheel read overflow. Cancel or completed right-click returns to the
  Help row in Controls with the Settings draft retained.
- **States.** A topic change restarts its reader. Refreshing hints retains the topic and scroll.
  Unapplied remaps and convention changes leave Help on the installed map.
- **Status & evidence.** Implemented. **Confirmed** for the sampled mapped and pointer routes.
  See [Settings focus verification](../verification/host.md#native-settings-focus-and-gui-picking)
  and [reading-size records](../evidence/host-verification-records.md#entry-and-host-reading-sizes-2457).

## Change controls

- **Callers / entry.** Controls → Change controls in writable general Settings.
- **Regions & fields.** The action list shows effective Confirm/Cancel under the draft convention
  and flags missing required bindings.
- **Actions.** Confirm or click an action to open [Binding device](#binding-device).
  Cancel returns to Change controls in Controls with accepted edits staged.
- **States.** Installed bindings drive this list. Pending changes use base rows.
  An incomplete assignment is flagged and keeps root Apply disabled until repaired.
- **Status & evidence.** Implemented. **Confirmed** for the sampled remap workflow and return.
  See [alternate admission and limits](input-remapping.md#admission-and-format-1-compatibility)
  and [installed-controls verification](input-remapping.md#reproduce-the-installed-controls).

### Binding device

- **Callers / entry.** Select an action in Change controls.
- **Regions & fields.** Action name, Keyboard and Pad choices, installed and pending alternatives.
- **Actions.** Choose Keyboard or Pad to open that family's list. Back restores the action row
  and scroll.
- **States.** Editing device and the active hint family are independent.
- **Status & evidence.** Implemented. **Confirmed** for bounded device and Back paths.
  See [Settings focus](../verification/host.md#native-settings-focus-and-gui-picking).

### Binding alternatives

- **Callers / entry.** Select a device for the chosen action, or return from its child page.
- **Regions & fields.** Ordered keyboard keys or pad buttons and signed axes, installed and
  pending alternatives, Add, and the named Escape or pad Back option for that family.
- **Actions.** Open an existing alternative to choose Replace or Remove. Add opens
  [Capture](#binding-capture). The named Escape/pad Back option proposes that binding for
  [Review](#binding-review). Back restores the chosen device.
- **States.** Same-kind replacement keeps its position. A replacement that moves between
  buttons and axes appends to the destination list. Installed hints keep their current order
  until Apply.
- **Status & evidence.** Implemented. **Confirmed** for the bounded editor workflow.
  See [alternative editing](input-remapping.md#editing-a-binding).

### Replace or remove a binding

- **Callers / entry.** Select an existing entry in Binding alternatives.
- **Regions & fields.** Selected action and installed/pending alternatives, Replace,
  Remove and the named Escape or pad Back option.
- **Actions.** Replace opens Capture. Remove or the named binding opens Review.
  Back restores the selected alternative.
- **States.** The proposal is staged only after review acceptance. A proposed removal can
  leave the draft incomplete.
- **Status & evidence.** Implemented. **Confirmed** for the bounded edit workflow.
  See [installed-controls verification](input-remapping.md#reproduce-the-installed-controls).

### Binding capture

- **Callers / entry.** Add from the keyboard/pad alternatives or Replace from its operation page.
- **Regions & fields.** The selected action, listening instruction for the device, Back and
  refusal detail showing the offending input and reason when rejected. During raw capture, the
  global `ActionHintBar` displays only the physical abort cue (`Esc` on keyboard or controller
  `Back` on gamepad — never `Start`/Menu, which is captured as a binding) in the left capsule and
  omits right-capsule buttons so pointer clicks cannot interfere with capture.
- **Actions.** After the opener releases, the first eligible fresh key, pad button or signed
  stick deflection proposes a candidate and opens Review. Stick capture requires neutral first.
  Physical Escape, pad Back, the visible Back control or right-click aborts to the launching page.
  Use the named choices in the editor to propose Escape or pad Back themselves.
- **States.** Held, unrelated and duplicate input is consumed while listening. Unsupported or
  conflicting candidates stay on the editor with feedback. The captured, refused or aborting
  edge drains through release or stick neutral. Focus loss or capture-device loss abandons the
  in-flight edit. Window close unwinds Settings into the existing Quit path.
- **Status & evidence.** Implemented. **Confirmed** for bounded capture and release paths.
  See [capture rules](input-remapping.md#editing-a-binding), [edge cases](input-remapping.md#reproduce-the-installed-controls)
  and [#2554 keyboard capture](../evidence/host-verification-records.md#entry-and-host-reading-sizes-2457).
  Unusual device and binding combinations beyond those samples remain **Unknown**.

### Binding Review

- **Callers / entry.** Successful capture, a named Escape/pad Back candidate or Remove.
- **Regions & fields.** Installed controls, proposed alternatives and resulting first compact
  hint. Changed inherited Menu or Equipment alternatives appear when affected.
- **Actions.** After the input drains, use Confirm or click **Use this change** to stage the
  proposal and return to the alternatives list. Mapped Cancel or completed right-click discards
  it and backs to the launching editor page. Apply on the Settings root installs a valid draft.
- **States.** A removal can leave the draft incomplete and block Apply until repaired.
  Changes to inherited alternatives are shown before acceptance. Help continues to show
  installed bindings. The capture press cannot accept its own review.
- **Status & evidence.** Implemented. **Confirmed** for the sampled keyboard Review and
  transaction rules. See [binding editor verification](input-remapping.md#reproduce-the-installed-controls)
  and [#2554](../evidence/host-verification-records.md#entry-and-host-reading-sizes-2457).

## Numbered save history

- **Callers / entry.** Witch Continue or New Game, System Save or Load, direct field Save,
  Church Record, and battle inspection Options Quit. See [access by caller](#access-by-caller)
  for admission, Back and successful return.
- **Regions & fields.** The heading describes the purpose and, for Save, its current destination.
  A valid row displays slot number, full protagonist name, saved level, local date/time and a
  separate activity/place line. Distinct empty, damaged, incompatible, unsupported, unreadable
  and missing-primary labels identify other rows. Recoverable-backup and applicable backup
  failure information stays visible. The fixed strip below the scroll area shows page/count,
  selected number and action. Its arrows sit outside the choices. The global `ActionHintBar`
  follows the active mappings.
- **Actions.** Up/Down selects a row and Confirm or a completed click opens it. Each page
  holds up to six numbered rows. Left/Right or a click on an enabled arrow moves to the
  previous page's last numbered row or the next page's first. Ends never wrap. On one page
  the arrows hide and Left/Right scrolls overflow. The wheel scrolls throughout.
  Save opens on Create when available. New Game lists Create last. Continue and Load have
  no Create. A page turn never selects Create. Returning to a missing destination reports
  the change, even if Create now offers the same number. Back from history returns to its caller.
- **States.** Slots 1 and 2 stay discoverable, including as empty rows. Backup-only entries
  participate in ordinary paging. A selectable row can lead to a refusal or backup offer
  when opened. Create selects a fresh numbered destination and follows the write caller's
  confirmation path. A selected destination or an opened prompt has made no write.
  An explicit output-file launch uses a single row with its chosen filename and no Create.
  Missing battle level or an unadmitted place name uses the corresponding localized unknown label.
- **Status & evidence.** Implemented. **Confirmed** for bounded bilingual paging, names,
  places, selection, writes and cancellation. See [slot methods](../verification/host.md#numbered-save-main-state-and-input-checks),
  [#2477 result](../evidence/host-verification-records.md#numbered-save-location-observation-2477) and
  [place-name rules](../application/opening-session-lifecycle.md#numbered-slot-location-and-activity).
  **Unknown** covers physical pointer behavior and human reading comfort beyond the witnesses.

### Access by caller

| Caller | Eligibility and entry | Cancel / Back and successful outcome |
| --- | --- | --- |
| Title → Witch → Continue | The Witch initially focuses Continue when a primary is admitted, or New Game otherwise. Continue enters history through the Witch's reading sequence where supplied. A missing or invalid primary can still be examined from Continue. | Refusal Back or recovery Cancel restores the numbered row. Back from the Continue prompt or history returns to Continue on the Witch menu. A valid primary or explicit recovery follows the remaining Witch dialogue where present, then mounts the saved field or battle. |
| Witch New Game or System → New Game → replacement entry | The settled Witch or admitted replacement entry opens the write picker. Select a writable destination, choose the name and difficulty, then confirm Start. The replacement entry also offers Settings and keeps the live caller paused. | Name Back retains the draft and returns to the selected destination. Final confirmation Back returns to difficulty, then to the editor. Cancel from the picker restores New Game on the Witch or replacement menu. Back from replacement restores New Game in System. Successful Start creates the new journey. |
| Settled field → System Save / Load, or mapped direct field Save | The live field offer checks the admitted visit, representable state/bindings and settled leader/followers, story, display and music. Menu-entry settlement may complete a moving field before admission. Busy text, choices, service, transition or story work retain their reasons. Safe Settings can be available separately. | System history Back or terminal error Back restores Save or Load. Direct Save Back returns to the field. Save and return acknowledges success then resumes walking. Load mounts the selected session. |
| Church Record | The explicit service caller completes its existing parent sequence before using field Save admission. | Back or Save and return goes to the field from the completed service. Save and Quit exits only after publication. |
| Battle → System Save / Load | The live battle offer requires an admitted journey at settled player Movement at the acting unit's origin. Provenance, encounter/return route, actor/queue, story and music predicates still apply. Movement preview, ActionChoice, list/target, confirmation, playback and enemy/round/outcome work can be covered but refuse Save and Load. | System child Back restores its command. Resume retains the phase, actor and candidate. Save and return resumes that battle. Load mounts the selected snapshot at its own entry boundary. |
| Settled battle inspection → empty-ground Options → Quit | The dedicated caller uses the shared save flow and checks the live battle offer. | Back, terminal error Back and Save and return restore the original Options selection and inspection cursor. Save and Quit publishes before exiting. |
| Controlled or explicit-file launch | A controlled direct battle can expose Settings without an ordinary saveable journey. A direct seed-only launch reads its seed and refuses writes. | When direct seed startup has no prior page, error Back is Quit. A separate explicit output enables its own file flow. |

The current offer uses state and bindings across supported field visits, including Map14.
Historical anchored recipes remain reader inputs, and initial New Game retains its bootstrap.
Unfinished story work, unsupported visit modes and unrepresentable bindings retain their
refusals. See [field eligibility](../application/opening-session-lifecycle.md#eligibility-and-return-semantics),
[explicit developer files](../application/battle-save-and-continue.md#manual-save-history-and-developer-files)
and [battle Options Quit](../application/battle-save-and-continue.md#empty-ground-options-quit-caller-1651).

### Save confirmation and overwrite

- **Callers / entry.** An admitted Save, Record or battle Options Quit opens confirmation
  after selecting a writable numbered destination or Create. New Game confirms its destination
  after naming and difficulty selection through the same slot presenter.
- **Regions & fields.** Slot number and write consequence, separate actions and mapped footer.
  A compatible overwrite identifies the previous primary as the backup. An explicitly
  incompatible primary shows the preserved-copy consequence. New Game names the protagonist
  and slot at final Start, shows the chosen difficulty and explains the first save and overwrite
  consequence. The existing journey remains until successful replacement.
- **Actions.** Save confirmation starts on Cancel. Cancel restores the chosen slot and page.
  Save and return or Save and Quit rechecks and publishes. On success, Save and return opens
  the [saved acknowledgement](#saved-acknowledgement). Save and Quit exits unless another
  slot requires [inspection](#quit). Final New Game confirmation starts on Back to the
  strategy picker. Start publishes a new journey only after successful admission.
- **States.** Held Confirm drains across the transition. A changed slot, stale capture or
  storage failure shows a diagnostic. Publication uncertainty blocks [that destination](#protected-slot-and-storage-error)
  and Quit. The existing backup is kept when a compatible reader classifies the
  displaced primary as explicitly incompatible and the overwrite succeeds. See
  [incompatible-primary preservation](../application/battle-save-and-continue.md#overwriting-an-incompatible-primary).
- **Status & evidence.** Implemented. **Confirmed** for bounded compatible and incompatible
  overwrites, Cancel, early storage refusal and readback. See [file-protection records](../evidence/host-verification-records.md#incompatible-and-protected-slots)
  and [native numbered saves](../evidence/host-verification-records.md#numbered-save-main-state-and-input-checks).

### Saved acknowledgement

- **Callers / entry.** Successful Save and return from the write confirmation.
- **Regions & fields.** Saved slot and destination, Return, and the mapped footer.
- **Actions.** Select Return, or use mapped Cancel or completed right-click after release.
  Return closes the Save panels to the originating field, battle or Options caller.
- **States.** The saved revision becomes the clean point. The acknowledgement does not
  repeat publication.
- **Status & evidence.** Implemented. **Confirmed** for the bounded
  [recorded Main](../evidence/host-verification-records.md#numbered-save-main-state-and-input-checks)
  and [battle Options](../application/battle-save-and-continue.md#empty-ground-options-quit-caller-1651) paths.

### Protected slot and storage error

- **Callers / entry.** A write caller opens a protected slot, or entry, load or publication
  reports a failure. Continue selects empty or invalid rows to see the actual refusal.
- **Regions & fields.** Readable reason, diagnostic detail, translation coverage notice when
  applicable and the available return or recovery actions. For an overflowed protected-slot
  explanation, scroll the reading region separately from its actions.
- **Actions.** Protected-write Back restores the selected history row and page. When a fresh
  destination is offered, Create selects it and opens Save confirmation or New Game naming.
  Witch row refusal Back restores history. In-game Load and terminal Save errors return to
  their callers. A failed history read has no selectable result.
  New Game error offers Back to slot selection, Retry as the error permits and Cancel to entry.
  An uncertain publication exposes Inspect to reopen Continue history. Inspection stays
  available during a busy action. Choosing a primary or recoverable backup with a live
  session uses the [in-game Load warning](#in-game-load-warning) and its admission rules.
- **States.** Damaged, unknown format/shape and unreadable primaries stay protected. An
  invalid or unreadable backup blocks writes. An explicitly incompatible primary with
  an admissible backup state can reach overwrite confirmation. Reading a protected slot,
  cancellation or a pre-publication refusal leaves the original pair intact. Only `ShowHistory`
  publishing the affected row on Continue entry or explicit Inspect after reading both paths
  clears its guard, even for an empty pair. Paging, Back, Save or New Game listing, a storage
  error, a default-focus check or a cancelled read leaves it pending. Other slots stay usable.
  Quit waits for all guards.
  [Ending completion](../../game/src/Entry/EndingCompletionHost.cs) separately keys its result
  by session and wait token. Back from slot inspection restores the localized failure choices
  without repeating the completion write.
- **Status & evidence.** Implemented. **Confirmed** for bounded refusal paths and file
  preservation. See [protected-slot and recovery verification](../verification/host.md#slot-protection-and-recovery)
  and [historical file checks](../evidence/host-verification-records.md#incompatible-and-protected-slots).

## In-game Load warning

- **Callers / entry.** System → Load at the shared settled save boundary. Clean progress
  opens [history](#numbered-save-history) directly. Unsaved progress opens the warning.
  From Inspect, the same check happens on selection. A busy session shows the Save/Load
  refusal. Without a live session there is no progress to discard.
- **Regions & fields.** Replacement consequence with Cancel and Load.
- **Actions.** Cancel starts selected and returns to Load in System. Load opens history.
  From Inspect, Cancel returns to the caller and Load rechecks the selected file and
  content before continuing. Backup recovery still requires its own confirmation.
  Activating a valid record in history prepares its replacement before switching. Back
  or a refusal returns to the same live session and caller.
- **States.** File and content checks can refuse a changed selection. Successful Load closes
  the host directly to the selected field/battle snapshot. Fresh input is required after
  replacement. It resumes directly into field or battle.
- **Status & evidence.** Implemented. **Confirmed** for bounded English and Chinese field
  and Battle01 replacement plus story refusal. See [Load record](../evidence/host-verification-records.md#in-game-load-observation-2286)
  and [lifecycle](../application/opening-session-lifecycle.md#in-game-load-2286).

## Recover Backup

- **Callers / entry.** Witch Continue or in-game Load selects a missing or recoverably
  damaged primary with a compatible, readable backup.
- **Regions & fields.** The backup identity, primary failure detail, translation notice
  when applicable, separate Cancel and Recover Backup actions and mapped footer.
- **Actions.** Read overflow with Left/Right or wheel, select an action with Up/Down and
  activate with Confirm or pointer. Cancel starts selected and restores the same page and
  numbered row in Witch Continue and in-game Load. Inspect returns to its caller.
  Recover Backup preflights restoration and explicitly repairs the primary from
  the backup before attaching the saved session.
- **States.** Cancel preserves both files. Successful recovery retains the backup bytes.
  Unsupported format, incompatible rules or unavailable backup retain their own refusal
  paths. A healthy primary can still open if only its backup is invalid. Recovery is an explicit write.
- **Status & evidence.** Implemented. **Confirmed** for bounded missing/damaged primary
  and explicit recovery paths. See [#1769](../evidence/host-verification-records.md#slot-recovery-and-overwrite-at-1080p),
  [#2224](../evidence/host-verification-records.md#numbered-save-main-state-and-input-checks)
  and [in-game Load](../evidence/host-verification-records.md#in-game-load-observation-2286).
  **Unknown** includes physical display/DPI comfort.

## Quit

- **Callers / entry.** System → Quit, an admitted window close or recovery Quit with an
  active session. Entry without an attached session can quit directly. Battle Options Quit
  uses the [Save confirmation path](#access-by-caller).
- **Regions & fields.** The clean or dirty progress consequence, Cancel and Quit.
  Recovery uses its own instance of the confirmation panel.
- **Actions.** Cancel is initially selected. Mapped Cancel, completed right-click or selecting
  Cancel backs to the originating System row or active caller. Recovery Cancel returns to
  recovery, or to its retained page if the client became supported. Confirming Quit exits.
- **States.** The warning reflects the current session and its saved revision. Ordinary Quit
  exits without saving. Publication in progress can defer a close request. Uncertain prior
  publication surfaces inspection in place of ordinary Quit.
- **Status & evidence.** Implemented. **Confirmed** for bounded Cancel-first and return
  paths. See [finite host result](../evidence/host-verification-records.md#finite-host-menu-observation-1688)
  and [numbered-save recovery result](../evidence/host-verification-records.md#numbered-save-main-state-and-input-checks).

## Window recovery

- **Callers / entry.** The host covers active gameplay or opening when the physical client
  becomes unsupported. Entry forms may remain readable before play and final New Game,
  Continue or recovery checks native admission again. The
  [window contract](presentation.md#window-support-and-recovery-1455) defines the client floor.
- **Regions & fields.** Current and required client dimensions, placement explanation,
  unavailable-action reasons, Restore window size, Use fullscreen and Quit; mapped navigation and
  Quit cues live in the global bottom `ActionHintBar` (replacing the retired internal
  `RecoveryHint` footer).
- **Actions.** Up/Down selects available actions. Left/Right and the wheel read the
  explanation. Confirm or a completed click invokes a choice. Restore is gated on decorated
  work-area fit. Fullscreen is gated on the current screen's fit. The accepted physical
  readback or a manual supported resize restores the retained page. Cancel invokes Quit.
  Back from its Cancel-first panel follows [Quit](#quit).
- **States.** Recovery owns input, hides the covered pages and pauses processing and audio.
  Fit refusal keeps recovery visible. Returning restores the session, draft, selection and
  retained name-editor focus. The underlay reframes to the resized gameplay viewport before
  its next draw, even while paused. An unfinished click expires on relayout or actual resize,
  and return requires fresh input.
- **Status & evidence.** Implemented. **Confirmed** for sampled native restore, retention and
  paused resize. See [Main record](../evidence/host-verification-records.md#numbered-save-main-state-and-input-checks)
  and [paused resize verification](../verification/host.md#paused-exploration-resize).
  Small work-area fit, mixed DPI and off-focus pad release remain **Unknown** beyond the
  sampled conditions. Dedicated preview coverage for actual native resize stays **Unknown**.

## Earlier observation links

- <a id="entry-and-host-reading-sizes-2457"></a>[Entry and host reading sizes (#2457)](../evidence/host-verification-records.md#entry-and-host-reading-sizes-2457)
- <a id="reproduce-the-native-observations"></a>[Reading-size method and preferences fixture](../verification/host.md#entry-and-host-reading-size-cases)
- <a id="observed-and-remaining-coverage"></a>[Observed and remaining reading-size coverage](../evidence/host-verification-records.md#entry-and-host-reading-sizes-2457)
- <a id="slot-recovery-and-overwrite-at-1080p"></a>[Recovery and overwrite at 1080p](../evidence/host-verification-records.md#slot-recovery-and-overwrite-at-1080p)
- <a id="incompatible-and-protected-slots"></a>[Incompatible and protected slot checks](../verification/host.md#slot-protection-and-recovery)
- <a id="dedicated-numbered-save-and-native-recovery-demo"></a><a id="numbered-save-main-state-and-input-checks"></a>[Numbered-save Main sample](../verification/host.md#numbered-save-main-state-and-input-checks)
- <a id="sample-setup-and-reset"></a>[Sample setup](../verification/host.md#sample-setup-and-reset) · [Earlier package selections](../verification/host.md#earlier-sample-package-selections)
- <a id="routes-and-acceptance"></a>[Numbered-save routes and acceptance](../verification/host.md#routes-and-acceptance)
- <a id="slot-summary-observation"></a>[Slot summary formatter record and historical controls](../evidence/host-verification-records.md#slot-summary-observation)
- <a id="numbered-save-location-observation-2477"></a>[Numbered save location observation (#2477)](../evidence/host-verification-records.md#numbered-save-location-observation-2477)
- <a id="in-game-load-observation-2286"></a>[In-game Load record](../evidence/host-verification-records.md#in-game-load-observation-2286) · [Load method](../verification/host.md#in-game-load-cases)
- <a id="reproduction-and-finite-evidence"></a>[Finite host cases](../verification/host.md#finite-host-menu-cases) · [Results and retained failures](../evidence/host-verification-records.md#finite-host-menu-observation-1688)
