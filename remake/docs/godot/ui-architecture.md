# Godot UI responsibilities

<a id="godot-ui-responsibilities-and-refactoring-design"></a>

**High rigor.** The Godot adapter owns mounted surfaces, local focus, hit geometry and resource
lifetimes. The host and session own admission, transactions and delivery. A change in one of
these boundaries can alter which command fires while a page opens, covers or remounts.
The [scene index](ui-scene-review.md#scenes-in-the-playable-demo) routes player behavior to
its page specification. The [shared visual language](ui-design-language.md) owns common design
rules. This page records implementation ownership and the limits of accepted changes.

## Current ownership and transition paths

### Gameplay phase and action admission

`GameSession` publishes the current snapshot. Battle selection, preview stop, action, target,
transaction and pending delivery belong to the session. `BattleCommandDispatcher` rechecks admission
for selection and confirmation. Field waits, source-text servicing and service commands belong to
the reached program. Delivery owners report actual completion with the matching token.
`SessionPresentationOwner.IsBattle` routes the battle snapshot to the field presenter through
before-battle/load/start delivery. A mounted or visible battlefield alone cannot decide who advances
the session. [Session contract](../application/session-and-programs.md#session-authority) ·
[Presentation routing](../../game/src/SessionPresentationOwner.cs) · [Battle
dispatch](../../src/Sf2.Remake.Application/Runtime/Battles/BattleCommandDispatcher.cs)

### Battle page and focus

`BattleSessionView` derives a `BattleDecision` from the live selection and offers, active
presentation and local navigation. Main versus a child list is local to ActionChoice. Target
and Commit derive from the returned selection stage. The presenter submits action selection
and its initial target in sequence, retaining both session/audio/observation deliveries.
It projects the resulting decision after resolving the local candidate and parent. Confirm
requires agreement between the attempted candidate and the enabled session selection.
Target Back submits through the session before returning to the retained parent and row.
A rejected transition retains the current admission boundary. The menu, board, pointer and mapped routes use the same
decision. Search, Stay and return to Movement keep their existing command boundaries.
[Decision](../../game/src/Battles/BattleDecision.cs) ·
[Transition owner](../../game/src/Battles/BattleSessionView.Decision.cs) ·
[Battle page contracts](battle-ui-composition.md#battle-decision-projection-2107)

### Inspection and field pages

`BattleInspectionView` owns local read-only inspection and its Member caller. The battle
presenter settles provisional motion through the actual movement delivery before admitting
inspection. It checks session, revision and actor identity, with a specific refresh when a
successful paused Save publishes a music revision. Read-only inspection and local Back publish
no gameplay command. In exploration, `ExplorationSessionView` owns menu admission, active
service/wait and step settling. `PartyStatusView` supplies the field roster, records, gold
and Prepare callback. `FieldActionView` owns local page and row state, parent return and
revision-bound commands. Both Member callers use the same native page.
[Inspection entry](../../game/src/Battles/BattleSessionView.Inspection.cs) ·
[Field entry](../../game/src/Exploration/ExplorationSessionView.Menu.cs) ·
[Prepare](../../game/src/Exploration/FieldActionView.cs) ·
[Inspection pages](battle-ui-composition.md#read-only-inspection-and-the-member-view) ·
[Field pages](field-and-shop.md#field-member-entry)

### Device, repeat and gesture

`GameInput.Resolve` resolves installed bindings, button/axis edges and neutral state.
`GameRoot._Input` (in `GameRoot.InputRouting.cs`) owns the ordered modal/active-surface stack
(`WindowQuit` → `WindowRecovery` → `Opening` → `Settings` → `NameEntry` → `SaveSlots` → `Entry` →
`SystemMenu` → `Members` → `Gameplay`), asks the battle presenter for its fresh direction policy,
and converts pointer events into logical UI space. Standard menu/list, native-button overlay, and
click-to-select browse views share `MenuInteraction` over `MenuPointer` for clipped button
hit-testing, cumulative hover-to-select vs browse hover highlight, wrap-around index stepping,
wheel scrolling, and right-click Back handling. Custom board/search/choice pointers (`BattleCommandMenu`,
`BattleInspectionView`, `BattleSessionView`, `ExplorationSessionView.Mouse`, `OpeningSequenceHost`)
consume `MenuPointer` directly. [Input mapping](../../game/src/Input/GameInput.cs) · [Modal
routing](../../game/src/Entry/GameRoot.InputRouting.cs) · [Shared menu interaction](../../game/src/Input/MenuInteraction.cs) ·
[Pointer contract](../../game/src/Input/MenuPointer.cs) · [Battle
repeat](../../game/src/Battles/BattleSessionView.Navigation.cs) · [Field
clock](../../game/src/Exploration/ExplorationSessionView.Clock.cs) · [Field choice
pointer](../../game/src/Exploration/ExplorationSessionView.Mouse.cs) · [Text
reading](../../game/src/Exploration/ExplorationSessionView.Reading.cs)

### Host cover and return

`GameRoot` owns entry, name, Menu, Settings, slots and recovery priority. Its native GUI handoff for
name/entry/slots is intentional. `BeginMenuEntry` can settle a field step before host mount.
`ApplyHostPause` disables presenter processing and pauses audio. Battle responds to process
notifications by hiding decision HUD, inspection and decision marks. On resume it retains inspection
focus or reprojects without restarting playback. The root disarms movement, wait and acceleration
and blocks held mapped input until neutral. Individual pointer owners also suspend press capture.
Ordinary Continue validates the candidate and its required presentation before releasing the
previous session. It reconstructs the presentation of the restored gameplay boundary. Same-session
modal Back retains a page. A replacement session starts with fresh UI focus. [Host input and
mount](../../game/src/GameRoot.cs) · [Pause and recovery](../../game/src/Entry/WindowSupportHost.cs)
· [Save/Continue contract](../application/battle-save-and-continue.md)

### Geometry and resources

`StoryTheme` and `StoryFrameArt` supply the shared font, body default, explicit reading hint type,
square action styles, modal/gameplay shade and divider/header tokens, the project-authored 96×96
SF2-inspired 4-way symmetric gold-and-white 9-slice frame (continuous gold wrap with hollow
black-and-amber corner triangle accents and reverse-45° white-and-amber inner chamfers) and calm
matte royal-cobalt backdrop (tiled 1:1 on both axes with a 2px recessed top/left shadow and HD
ultra-fine matte weave, live-switched in-place between `original` and `hd` variants via
`StoryTheme.ApplyGraphicsMode` without changing `ContentMargin` geometry), and secondary card/slot
surface styles (`SubCardStyle`, `SlotSurfaceStyle`) as the single skinning entry point. `UiPrimitives`
provides composable Godot `Container` and surface helpers (`ModalWindowShell`, `SubCard`, `Divider`,
`SectionHeader`, `ReadingScroll`, `Inset`, `Shade`, and standard choice/action button factories)
consumed across centered host modals (`SystemMenuView`, `SettingsView`, `ControlsHelpView`,
`SaveSlotView`, `WindowRecoveryView`) and structured panels (`PartyDetailsPanel`,
`FieldServiceMenu`/`FieldChoicePanel`/`FieldPackPanel`, `ChurchServiceView`, `MemberPageView`).
`DockPlacement` centralizes right/left side-column docking and subject/menu-reservation avoidance
over `PresentationCanvas` bounds for lightweight corner entry menus (`FieldServiceMenu`, Shop
root, Church root, Caravan root), `BattleMenuLayout`, `BattleInspectionPointer`, and
`BattleInspectionOptions`. `ServiceWorkspaceLayout` and `FieldWorkspacePanels` (`FieldChoicePanel`,
`FieldPackPanel`) own the centered content workspace inside `MenuArea` clearing `ActionHintBar`
(`1440px` two-column or `840px` single-column, showing the right-hand four-slot pack only when the
left list does not already display that member's inventory/spells, and a full-height item/spell
showcase otherwise) for `ShopServiceView`, `FieldActionView`, `CaravanServiceView`,
`SmithServiceView`, and expanded `ChurchServiceView` subpages. Presenters own their content insets
and observation contracts. [Theme](../../game/src/UI/StoryTheme.cs) ·
[Frame art](../../game/src/UI/StoryFrameArt.cs) ·
[UI primitives](../../game/src/UI/UiPrimitives.cs) ·
[Dock placement](../../game/src/UI/DockPlacement.cs) ·
[Workspace layout](../../game/src/Exploration/ServiceWorkspaceLayout.cs) ·
[Workspace panels](../../game/src/Exploration/FieldWorkspacePanels.cs) ·
[Design roles](ui-design-language.md#surfaces-and-hierarchy)

`WindowSupportHost` owns window fit and recovery and triggers `PresentationCanvas.SyncAll` when
toggling between `CanvasItems` and `Disabled`. `PresentationCanvas` scales its Battle, Field and
Host `CanvasLayer` roots by `UiScale` (`min(W/1920, H/1080)` above 1080p, `1.0` otherwise), sizes
each `Content` root to `UiRect`, sets `Viewport.OversamplingOverride` for crisp dynamic fonts, and
computes the horizontally capped `MenuArea` (`min(1920, uiWidth)`) and bottom `ActionBarRect`
(`ActionBarMaxWidth = 1440`, `ActionBarBottomInset = 26`, `AboveActionBar = 120`, `BelowMenu = 32`,
empty top-right `MenuReservation`). `GameRoot` hosts the split gold-framed `ActionHintBar`
(`ZIndex = 200`, last child of `HostUi`, containing `HintCapsule`, contextual `FieldMenuShortcut`,
and `SystemMenuEntry`), projects the active hint spec top-down via `ActiveInputLayer()` across
host modals (`WindowQuit`, `WindowRecovery`, `Settings`, `NameEntry`, `SaveSlots`, `Entry`,
`SystemMenu`) and gameplay (`ExplorationSessionView` / `BattleSessionView`) while hiding only for
`Opening` and `MemberPageView` (which mounts its own matching single-bar `PartyFooter`), converts
custom pointer events into logical UI space via `WithUiInput` / `ToUiPoint` (while battle board
picking stays in native world pixels), and invalidates old gestures when the viewport or client
transform changes. `ModalWindowShell` reserves `AboveActionBar` below centered modals,
`StoryDialoguePanel` applies `36×32px` padding (`28×24px` in compact `LayoutRegion`) with portrait
nod headroom, and panel-internal hint footers (`DialogueHint`, `SystemMenuHint`, `SettingsHint`,
`HelpHint`, `SlotHint`, `RecoveryHint`, `NameHint`, `InspectionFooter`, `ItemDescriptionView`
`ReadHint`, `BattleMenuLayout` `Help`, and `ChurchServiceView` hint) are retired completely rather
than left hidden. Field and service presenters convert world-space subject rectangles through
`WorldRectToUi` and arrange inside `UiRect` / `MenuArea`; `ActionHintBar` keeps one fixed bottom
rail across idle, movement, dialogue, menus, inspection and host modals.
[Shared geometry](../../game/src/UI/PresentationCanvas.cs) ·
[Host mount/resize](../../game/src/GameRoot.cs) ·
[Placement rule and scope](ui-design-language.md#relative-menu-placement-at-high-resolution-2457)

`BattleMenuLayout` arranges the decision stack, measures and clips visible row hits and
excludes covered board pixels. `BattleInspectionOptions` places its own panel.
`BattleInspectionView` fits the Map and marker conversion together.
`BattleInspectionPointer` and `BattleSceneView` resolve local card clearance.
Paused close-up reflow reads the live delivery. Gameplay board projection retains its
viewport extent. Field and battle refresh geometry while covered, without advancing the session.
[Battle layout](../../game/src/Battles/BattleMenuLayout.cs) ·
[Inspection](../../game/src/Battles/BattleInspectionView.cs) ·
[Playback](../../game/src/Battles/BattleSceneView.Compact.cs) ·
[Canvas order](display-composition-contract.md#viewport-and-visible-group-contract)

Row owners supply the portrait resources. The shared page borrows the selected row texture.
`IdentityIcons` prepares replacements before disposing the old set. `GameRoot.ReleaseSession`
releases old views before ending the replaced session's audio. Reparent can also remove a
retained battle view from the tree. See [lifetime boundaries](#hide-remount-and-disposal)
and [texture findings](#texture-borrowers-depend-on-projection-order).

## Native controls for members and Settings

**Confirmed — production Member and Settings.** Each open page owns native focus. Containers
arrange wrapped children and independent scroll regions. Native GUI dispatch picks the visible
control. The matched-gesture check vetoes stale clicks at the owning page. This applies the
[#2191 design](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2191); the
[original proposal](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/a4c923e7bffb2ac733662fd4c41472f1ecbef28c/remake/docs/godot/ui-architecture.md#native-controls-for-members-and-settings)
records the choice to compose native rows and preserve gameplay admission and host precedence.
The adapter pins [Godot .NET 4.7.2](../../game/Sf2.Remake.Godot.csproj). Its native
[Control](https://github.com/godotengine/godot/blob/ed1daf0bf001b61586d9930840f2f1394092c079/doc/classes/Control.xml),
[BaseButton](https://github.com/godotengine/godot/blob/ed1daf0bf001b61586d9930840f2f1394092c079/doc/classes/BaseButton.xml)
and [ScrollContainer](https://github.com/godotengine/godot/blob/ed1daf0bf001b61586d9930840f2f1394092c079/doc/classes/ScrollContainer.xml)
provide focus, release and clip geometry.

### Member page from either caller

`MemberPageView` composes SF2's flat multi-frame layout: an independent `RosterFrame` (header
counter, full-height native roster rows and pagination chips) paired with the tightly joined (`0px`
seam) character sheet—the middle `ProfileColumn` (zero-padding `4×` `PortraitFrame`, `RecordFrame`
with live `5×` animated walk sprite and optional stacked field kills/defeats, and optional field
`GoldFrame`) and `PartyDetailsPanel` (flat identity header, equal `50% / 50%` 2×4 attributes with
numeric HP/MP, aligned `50% / 50%` primary-level grouped four-spell `Magic` using `SpellLevelPips`
and four-slot `Items` with equipped/damaged tags, plus a floating hover/focus `DescriptionTooltip`
consuming `SpellDescriptions.ReadGroup` and `ItemDescriptions.Read`), and styled caller footer. It
owns selected actor, pane, numbered slot and reading state. The roster reconciles `ActorRef`
against the live projection, checking previous neighbors with a following-member tie break. An
empty roster focuses the header. The field and battle callers supply distinct queries, disclosure
and actions. Direct board Full shares the same flat sheet, grouped four-spell view and hover
tooltips through `BattleInspectionView`. An active Member page delegates visible controls and wheel
input to GUI picking while forwarding pointer hover to both roster and detail rows. Its
release-mode buttons validate actor, pane and clipped scroll context before activation. Prepare
retains the calling selection and scroll. The inspection caller also drains held input on return.
[Page](../../game/src/UI/MemberPageView.cs) ·
[Spell pips](../../game/src/UI/SpellLevelPips.cs) ·
[Layout](../../game/src/Exploration/PartyDetailsPanel.Member.cs) ·
[Pointer button](../../game/src/UI/MemberPageButton.cs) ·
[Shared page and observations](battle-ui-composition.md#shared-member-page-2154) ·
[Field caller](field-and-shop.md#field-member-entry)

### Settings and its children

`SettingsView` owns page-local choice IDs, actual control focus and reading scroll.
Page changes mount the appropriate controls. Value edits update the mounted captions and
details. Back restores the launching ID and scroll. GUI choices and the Help child use
native buttons and clipped regions. Raw binding capture and its release drain precede
ordinary navigation. The draft, validation and publication stay with their existing host
and preference-store owners. `InputSettings.Parse` handles the read-only legacy
`largeText` input for both cold load and `--input-settings`. The setter-only JSON binding
consumes either boolean while retaining validation for invalid types and unknown members.
[Settings](../../game/src/UI/SettingsView.cs) ·
[Binding editor](../../game/src/UI/SettingsView.Bindings.cs) ·
[Host publication](../../game/src/Entry/SettingsHost.cs) ·
[Preference format](../../game/src/Input/InputSettings.cs) ·
[Settings page contracts](host-ui.md#settings)

### One event from device to page and back

1. `GameRoot._Input` drains focus/release barriers and handles recovery and raw capture ahead
   of the ordinary page. On an active native Member or Settings page, resolve installed
   bindings once and consume mapped and unmapped key and pad edges there. This blocks
   unintended default `ui_*` activation alongside remapped actions. Resolve navigation
   through actual focus neighbors and send Confirm through the page operation. Pass the real
   key, button or axis event synchronously to Apply or capture when the transition needs its
   release. A mouse click has already released.
2. Yield the active native page's mouse input to GUI picking below root precedence and above
   covered presenters. Respect clip regions and a single Back route over child controls.
   Preserve the different ownership of field waits, battle movement repeat and fresh Target
   edges. Raw capture keeps its dedicated cancellation path.
3. Match button, visible bounds and caller context at release. Veto a stale release after
   drag-out/back-in, resize, wheel, scene cover, window exit or a changed actor or page.
   Use the same operation for native and mapped activation. Keep release barriers across
   page handoffs.
   [Root](../../game/src/GameRoot.cs) · [Device edges](../../game/src/Input/GameInput.cs) ·
   [Gesture contract](../../game/src/Input/MenuPointer.cs)

### Hide, remount and disposal

Build a node's owned children and connect their local signals once. When hidden or covered, clear
armed presses, remember the reading identity/scroll and withdraw focus from the covered subtree.
On same-session return, restore focus only after it is visible and still current. For subscriptions
to a longer-lived window, connect on each `_EnterTree` and disconnect on its matching `_ExitTree`.
Godot ordinarily calls `_Ready` once per instance. The #2152 command rows subscribed to
`Window.MouseExited` in `_Ready` and unsubscribed on tree exit. The retained menu then missed
window exit after remount. #2154 restored the pair on tree entry/exit. Settings subscribes to
window resize and mouse exit for its mounted lifetime. Help shares its parent’s gesture. Keep row-signal lifetimes tied to their row and
reject callbacks from a retired page. Clear the sheet's borrowed portrait before disposing the row
texture and rebind from the live actor on remount. A failed replacement keeps the current session
through the existing error path. An admitted replacement gets fresh UI state. Session
audio retains its own release authority.
[Observed failure and correction](battle-ui-composition.md#reproduce-registered-portraits) ·
[Command menu](../../game/src/Battles/BattleCommandMenu.cs) ·
[Node lifecycle](https://github.com/godotengine/godot/blob/ed1daf0bf001b61586d9930840f2f1394092c079/doc/classes/Node.xml)

### Finite implementation slices

The native [Member layout](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2198),
[Settings](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2203) and
[Member input](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2208) landed as
separate changes. Each includes its production consumers. See the
[Member observation](battle-ui-composition.md#native-member-input) and
[Settings observation](../verification/host.md#native-settings-focus-and-gui-picking).
Connected Prepare and the public F5 sample have distinct admission boundaries.
[Connected Member checks](battle-ui-composition.md#reproduce-registered-portraits) ·
[Preview routes](../../game/probes/previews/README.md#scene-ownership)

## Findings and limits

The pre-migration findings from [#2089](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2089)
refer to `3bff875d`. The implemented decisions and reading behavior have their own linked witnesses.
A static defect is actionable within that boundary. **Inferred** findings specify the maintenance or
runtime consequence that has yet to be witnessed. Prior native acceptance applies to its named paths.

### Pre-migration 1 Target Back ordering

P2. **Confirmed at the inspected base.** Whether the old intermediate projection reached a drawn
frame or changed an accepted gesture remains **Unknown**. Migration 1 derives the parent after the
session result and projects once.

Target/Commit Back in the inspected `BattleCommandMenu.Handle` called `Submit(ReturnToBattleActions)` before setting
Magic/Items/Main. The dispatcher publishes ActionChoice, and `BattleSessionView.Send` synchronously
calls `Present`. At that intermediate projection the menu still holds Target/Commit. The new snapshot
has no selected action, so the old footprint drops while the stale page can still drive Target hints and
input policy. The caller then restores the local page and the outer battle input path presents again.
The first target when entering an action has a similar nested presentation before the candidate is
installed. The accepted Back corridor reached the correct final page. [Inspected
menu](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/3bff875d994758c30b44086bebf57c64346a0dfd/remake/game/src/Battles/BattleCommandMenu.cs) ·
[Current submission and transition](../../game/src/Battles/BattleSessionView.Decision.cs)

### Pre-migration board pointer classification

P2. **Confirmed at the inspected base.** Migration 1 classifies these events before selecting.

With Target active, over a board cell outside menu chrome, a pressed wheel or middle button reached
`BoardTarget` before `MenuPointer.Read` filters it. On an admitted actor the path can submit
`SelectTarget`. On an empty or ineligible cell it clears the attempted candidate. Those paths change target focus or selection. Inspection's `BoardPointer` also sets its Cursor on a pressed non-right button before filtering.
The scoped reproduction compares candidate, inspection focus, revision and submissions.
[Battle HandlePointer](../../game/src/Battles/BattleSessionView.Decision.cs) · [Inspection
BoardPointer](../../game/src/Battles/BattleInspectionPointer.cs) ·
[MenuPointer.Read](../../game/src/Input/MenuPointer.cs)

### Decision reading and inspection return

**Confirmed — bounded production routes.** The earlier battle footer only accepted wheel input.
`ItemDescriptionView` now owns the clipped read region and exposes `CanScroll` so callers project
overflow scroll cues into the global `ActionHintBar`. Main, Magic,
Item and the field Prepare consumer route mapped reading to the active description. Selection
and transaction state stay with the caller. Host cover retains the reader state. Changing the
subject or text resets its scroll. The inspection renderer routes visible and mapped Back to
the same local return where that visible action is mounted.
[Reader](../../game/src/UI/ItemDescriptionView.cs) ·
[Inspection](../../game/src/Battles/BattleInspectionView.cs) ·
[Bounded records](battle-ui-composition.md#shared-description-reading-and-inspection-return)

### DesignPreview production entry

The F1–F10 preview mounts or reuses production `Main.tscn`. It owns the toolbar,
controlled startup, reset, in-memory preferences, fixed review viewport and one pointer
translation below the toolbar. Production entry, admission, state, rendering and return
stay with their normal owners. The
[preview routes](../../game/probes/previews/README.md#scene-ownership) give sample-specific
state sharing and reset boundaries. The
[functional index](ui-scene-review.md#scenes-in-the-playable-demo) routes each page.
Ordinary desktop recovery and physical-device acceptance have separate observations.

### Risk from parallel route eligibility

**Confirmed at #2089's inspected base.** Battle admission, pointer, repeat and projection had
independent wait, cover and stage checks. The accepted battle decision now supplies the
shared action surface, and the root queries the battle presenter's direction policy. Field
still routes mapped input, pointer and clock in the presenter. For example, the pointer route
checks open Party before the general field guard, with more checks in the Party/Prepare
consumer. The mapped route reaches Party after presenter failure and handoff checks.
Some distinctions protect real service and handoff boundaries. **Inferred:** more predicates
can drift when a page, shortcut or rejection is added. The old spell/item/target cycling
fallback belongs to the [#2089 snapshot](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/3bff875d994758c30b44086bebf57c64346a0dfd/remake/game/src/Battles/BattleSessionView.cs).
Trace live caller cases before combining any remaining checks.
[Root](../../game/src/GameRoot.cs) ·
[Battle navigation](../../game/src/Battles/BattleSessionView.Navigation.cs) ·
[Field mapped route](../../game/src/Exploration/ExplorationSessionView.cs) ·
[Field pointer route](../../game/src/Exploration/ExplorationSessionView.Mouse.cs)

### The action overlay reads the selected rule

**Implemented (#2258).** `BattleActionRangeView` draws Application's footprint for the live
selection. See [query and renderer ownership](#read-queries-and-renderer-responsibilities) and
the [targeting specification and evidence](battle-ui-composition.md#rule-backed-action-footprint).

### Texture borrowers depend on projection order

P3. **Confirmed** lifetime assumptions. **Inferred** stale-borrow and partial-publication risk.

Roster texture replacement clears the sheet's borrow before disposing the old row handle.
`PresentRoster` rebinds the selected live texture. Prepare hides the sheet and retains its reading
selection. `MemberRosterView._ExitTree` drops row textures. The registered field remount observation
checks the new borrow against its row after re-entry.
`BattleMenuLayout` retains its icon set across reparent, `BattleMapViewport` releases on
rebuild/predelete, and `BattleSceneView._ExitTree` clears its texture cache while retaining the mounted
overlay. Current handoff retains only the permissible board during return. Each owner distinguishes
tree exit and final destruction. The accepted registered portraits observation exercised both callers and
reported live textures and zero disposed-texture errors. Portrait leaks and failed reparent
remain **Unknown**. Name the exact borrow, remount and error boundary when changing a caller. [Roster](../../game/src/UI/MemberRosterView.cs) ·
[Summary](../../game/src/UI/MemberPageView.cs) · [Layout icon
lifetime](../../game/src/Battles/BattleMenuLayout.cs) · [Board
lifetime](../../game/src/Battles/BattleMapViewport.cs) · [Playback
lifetime](../../game/src/Battles/BattleSceneView.cs)

### Prepare command rows

`FieldActionView` supplies the shared `FieldServiceMenu` with offers and focus, maintains
its `FieldChoicePanel` pages and submits revision-bound commands. See the
[Prepare page](field-and-shop.md#prepare-commands) and [command observation](field-and-shop.md#prepare-command-icons).

Keep checks that guard a real boundary, including session/revision identity, wait tokens,
content preflight and node lifecycle. Preserve press and hold invalidation at their physical
and logical boundaries. Replace equivalent guards only when the higher owner guarantees
admission. The original audit identified repeated Party/inspection checks and the
battle `Present` coupling between eligibility, strings, view projection, scene advancement
and receipts. See the [original analysis](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/4825685f6666a291a0b3861d5683ecd55bfea19f/remake/docs/godot/ui-architecture.md#prepare-command-rows).

**Unknown.** The draws during the historical nested Target Back, physical device release and
reading comfort, and arbitrary detach or bad-raster replacement remain outside the retained
observations. The two retained WAV objects in #2082 are shutdown evidence owned by
`SessionAudio`. Their relationship to intermittent exit failure remains Unknown.
[#1716](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716) retains the paused
shutdown investigation. [#2577](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577)
owns the open Map36 cold Continue/Quit access violation. Physical input and human review
remain with [#2434](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434) and
[#1456](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1456). Original pixel and
timing parity remain Unknown.

## Read queries and renderer responsibilities

The following are current ownership boundaries.

- **Item descriptions.** `ItemDescriptionQuery` reads admitted item facts from the session
  snapshot and definition, with holder context where needed. `ItemDescriptions` formats
  those facts through localized UI phrases. The display catalog resolves identity. The reader
  owns wrapping and scroll, and its caller owns admission and any transaction. Field and
  battle effects share this projection. Empty slots or items without admitted facts supply
  an empty description.
  [Application query](../../src/Sf2.Remake.Application/Runtime/ItemDescriptionQuery.cs) ·
  [Formatter](../../game/src/Localization/ItemDescriptions.cs) ·
  [Design](ui-design-language.md#selected-item-descriptions)
- **Action geometry.** `QueryBattleActionFootprint` reads the live selection and an optional
  candidate. It shares `AtConfirmedStop`, action admission and target choices with `BattleChoices`.
  Application applies `BattleRange` and the display mask to the reach band. The Domain area query
  uses the typed admission and existing healing, attack and support recipient enumerators.
  Using the admitted effect covers both spell and item actions without adding a preview hook to
  every action rule or calculating effects through `Prepare`. The result separates selectable
  centers, reach tiles, nominal area and eligible recipients. An absent or rejected candidate
  leaves only reach and centers. Silence can leave nominal area with an empty recipient list.
  The query does not publish a revision, spend resources or draw RNG. The existing board painter
  owns clipping, layering, color, opacity and Reduced Flash. [Application query](../../src/Sf2.Remake.Application/Runtime/Battles/BattleActionFootprint.cs) ·
  [Domain area](../../src/Sf2.Remake.Domain/Gameplay/Sf2/BattleActionArea.cs)
- **Spell description.** `BattleChoices` and `FieldRecovery` project `SpellDescriptionFacts`
  for the exact `SpellRef`. The Godot formatter consumes typed effect operands and current
  restrictions in the shared reader. Field recovery owns free NoEffect and clamped MP.
  `SilenceRules` owns whether an otherwise eligible battle cast pays and loses its effect.
  [Shared facts](../../src/Sf2.Remake.Application/Runtime/SpellDescriptionFacts.cs) ·
  [Formatter](../../game/src/Localization/SpellDescriptions.cs) ·
  [Behavior and reproduction](battle-ui-composition.md#selected-spell-descriptions)
- **Current-round queue.** `BattleRoundOrderQuery` reads the stored queue/cursor through the
  sentinel or end. It shares current-state eligibility with `BattleAdvancer` and board disclosure
  with inspection. The dispatcher owns skip effects, AI and round generation. Repeated slots
  remain distinct. The production decision HUD leaves the action strip unmounted, including
  in the shared DesignPreview entry.
  [Queue contract](battle-ui-composition.md#current-round-order-2065) ·
  [Query](../../src/Sf2.Remake.Application/Runtime/Battles/BattleRoundOrderQuery.cs) ·
  [Advance and skip](../../src/Sf2.Remake.Application/Runtime/Battles/BattleAdvancer.cs) ·
  [Queue and cursor](../../src/Sf2.Remake.Domain/Battles/Rules/BattleTurnFlow.cs)

## Proposed responsibility changes

The [#2089 proposal as recorded before this consolidation](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/4825685f6666a291a0b3861d5683ecd55bfea19f/remake/docs/godot/ui-architecture.md#proposed-responsibility-changes)
chose presenter-local decisions and existing rule queries over a global navigator. Local
patches addressed individual failures but left related checks open to drift. A global
framework would mirror session state across waits, host pages, inspection and transactions.
The accepted implementation applies the narrower decision and query work to named paths
under [migration and acceptance](#migration-and-independent-acceptance).

### Active surface, input and Back

The original proposal also sketches sharing the root's active receiver across mapped input,
pointer and world cover. The current root still has explicit host precedence, native GUI
handoffs and scene-specific routing and pacing. The battle decision adoption establishes
a common decision for its own consumers. A broader route consolidation remains a
proposal. It requires tracing supported field, native capture and service callers and
preserving their valid fallback and release behavior.

The proposal's additional dedicated reading operation was conditional on demonstrated
overflow and a free mapped action, with a visible entry and exit instruction. The named
production paths use their current mapped and wheel readers. Wider portrait replacement
atomicity or a borrowing change was likewise conditional on a caller crossing the existing
synchronous publication boundary. The existing per-owner release and recovery rules apply.

## Migration and independent acceptance

The accepted decision, reader and footprint changes each pair an owner with its consumers.
Revert the decision routes together, without state conversion, if ordering regresses.
Revert the description reader and inspection Back with their direct consumers if their
shared input boundary regresses. Revert the footprint query and renderer together before
downstream use. See the
[pinned migration and recovery sequence](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/4825685f6666a291a0b3861d5683ecd55bfea19f/remake/docs/godot/ui-architecture.md#migration-and-independent-acceptance),
[decision checks](battle-ui-composition.md#reproduce-the-battle-decision),
[reader and Back checks](battle-ui-composition.md#shared-description-reading-and-inspection-return)
and [footprint checks](battle-ui-composition.md#rule-backed-action-footprint).

The accepted [#2079 review](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2084#issuecomment-7087838808)
covered final Target Back, legal and rejected gestures, wheel overflow, multiple recipients
and paused resize. Intermediate projection, unrelated mouse buttons, mapped overflow and
whole-party item preview were outside that review. The
[#2082 review](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2088) witnessed
retained focus and live textures on a bounded route. Arbitrary detach and partial decode
failure remain **Unknown**. Check a relevant adjacent path that can contradict the changed
ownership claim. See [independent UI review](ui-scene-review.md#review-changed-ui-responsibilities)
and [verification selection](../development-and-verification.md#repository-planner).
