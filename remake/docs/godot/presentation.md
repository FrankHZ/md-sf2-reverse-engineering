# Godot Host and Presentation

> - **Human play & setup:** [Quickstart Guide](../quickstart.md) ([中文上手指南](../quickstart.zh-CN.md)) · [Player Guide](../player-guide.md) ([中文操作手册](../player-guide.zh-CN.md))
> - **Host verification & Debug port:** [Host and Input Verification](../verification/host.md) · [Local Game Debug Port](../verification/debug-port.md) · [Development and Verification](../development-and-verification.md)
> - **Historical agreements & superseded layouts:** [Historical Presentation Agreements](../evidence/presentation-agreement-records.md)

Godot (`remake/game/`) is the outer composition, semantic input, and presentation adapter.
Application (`GameSession`) owns gameplay state, program/scene continuation, and completion tokens;
Godot submits semantic inputs and projects current state.

> **Maintenance convention:** Keep current presenter ownership, canvas/window boundaries, CLI
> startup, and the player-facing entry and shared dialogue pages here. Use the linked method
> and evidence owners for reproductions and completed observations.

## Current Presentation Ownership and Routes

| Surface / concern | What runs today (current accepted `main`) | Authoritative owner |
| --- | --- | --- |
| **Viewport, Canvas Layers (0–3) & Window Recovery** | `PresentationCanvas` isolates `World (0)`, `BattleUi (1)`, `FieldUi (2)`, and `HostUi (3)`. 1920×1080 / 96px baseline, 1600×900 minimum (5/6 scale), native expansion on larger clients, `WindowSupportHost` / `WindowRecoveryView` below minimum. | [Display Composition Contract](display-composition-contract.md) · [Display Layers](#display-layer-boundaries-1517) · [Window Recovery](#window-support-and-recovery-1455) |
| **Visual Language, Theme, Reading Sizes & UI Preview** | `StoryTheme` and the shared visual language set the typography and component rules. Dedicated `DesignPreview` is the sole surface permitting local ignored review stills. | [Shared Visual Language](ui-design-language.md) · [UI Along the Player's Journey](ui-scene-review.md) · [DesignPreview](../../game/probes/previews/README.md) |
| **Entry, Opening & shared dialogue** | `SessionEntryView`, `NameEntryView` and `StoryDialoguePanel` project the entry and reading phases. | [Opening, Title and Witch](#opening-title-and-witch) · [New Game setup](#new-game-setup) · [Shared reader and choices](#shared-story-dialogue-agreement) |
| **System Menu, Save/Load & Settings** | Host modals share admission and pause ownership. | [Host UI & Settings](host-ui.md) · [UI Architecture](ui-architecture.md) · [Battle Save/Continue](../application/battle-save-and-continue.md) |
| **Input Routing, Remapping, Hints & Acceleration** | `GameInput` (17 actions, `Escape`/`Start` Menu, Cancel-only `X`/East, dynamic KB/pad hints, `MenuPointer` press/release), battle fresh-edge Target vs. repeating menus/inspection, held Accelerate (`Shift`, `1.5×`–`3×` Hold speed), focus-loss pause & `Run in background`. | [Input Remapping](input-remapping.md) · [UI Architecture](ui-architecture.md#device-repeat-and-gesture) · [Player Guide](../player-guide.md) |
| **Exploration, Shared Members & Town Services** | Continuous walking/Talk, compact Field Action list (`F5`–`F7`), shared native-focus `MemberPageView`/`MemberRosterView` (Field Party + Battle Member), Prepare, Shops, Church lists, Caravan, default-on Modern guidance & pickup glints. | [Field, Party & Shop UI](field-and-shop.md) · [Shared Member Page](battle-ui-composition.md#shared-member-page-2154) · [Objective Guidance](objective-guidance.md) |
| **Battle UI, Inspection, Scenes & Spells** | Vertical Battle Main (`#2090`, superseding early cardinal diamonds), compact HP/MP cards (`#1686`/`#2079`), rule-backed Target preview, withdrawn current-round strip (`#2065`), Inspection / Map / Options / Battle Speed (`#1633`/`#1650`), fixed backdrops, physical/weapon-layer (`#1620`)/HEAL/Herb/death scenes, prepared spell playback (incl. `#2409` multi-recipient flame lifetime). | [Battle UI Composition](battle-ui-composition.md) · [Battle Interaction Baseline](battle-interaction-baseline.md) · [Battle Scenes](battle-scenes.md) · [Spell Presentation](spell-presentation.md) |
| **Audio & Bilingual Localization** | `SessionAudio` (3-bus Settings → Audio `#2361`, finite/loop PCM, modern fade/JOIN policy), bundled Noto Sans CJK SC font (system fallback disabled), EN/`zh-CN` UI & display catalogs. | [Audio](audio.md) · [Localization Design](../application/localization-design.md) |

- **Current open boundaries & retained Unknowns:**
  - **Accepted narrow regressions vs. open work:** `#2414` (`fcac6b25`) closed `#2411` by fixing
    Battle08 ordinary-victory scene coordinates and widescreen terrain within its controlled
    ordinary-victory regression boundary
    ([Battle08 acceptance evidence](../application/battle08-new-granseal.md#acceptance-evidence);
    full natural Battle08 campaign progression remains outside that controlled regression).
    Remote near-town services and a read-only overview in
    [modernization design](modernization-design.md) remain unimplemented proposals.
  - **Closed dispositions (do not treat as open queues or confirmed fixes):** `#1456` closed as
    `completed` with explicit gap dispositions (broader `#438` and unreviewed physical-device /
    human visual comfort remain open/**Unknown**); `#1716` closed as `not_planned` by user decision
    (intermittent ObjectDB exit warnings / shutdown crash boundary remains **Unknown**).
  - **Hardware / original parity:** Original CRAM/pixel/hardware timing and physical controller
    driver behavior remain **Unknown**.

---

## Ordinary Godot Host

[`Main.tscn`](../../game/Main.tscn) instantiates [`GameRoot`](../../game/src/GameRoot.cs). The
project references only Application, Content, and Domain (`PackagedStartup.Configure()` runs first
for exported builds). Supported user CLI flags (`OS.GetCmdlineUserArgs()`):

- **Diagnostic session entries (mutually exclusive; at most one alongside `--input-settings`):**
  `--authored-package <path>`, `--private-battle-start <path>`, `--private-exploration-start <path>`,
  `--private-campaign-start <path>`.
- **Ordinary entry & save/opening flags:** `--input-settings <path>` (read-only settings override),
  `--load-save <path>` (read-only save seed), `--save-output <path>` (explicit separate write file),
  `--opening-act <1|2|3|4>` (sole startup target, incompatible with `--load-save`/`--save-output`).
- **Default launch (no diagnostic entry flag):** Runs `StartEntryPreparation()` and launches either
  `ShowContinue(loadSeed: true)` (when `--load-save` is set) or `BeginOpening()` (the ordinary
  4-scene Opening -> Title -> Witch flow). Unknown, duplicate, conflicting, or missing-path flags
  fail explicitly before creating a session (`unknown-startup-option`, `duplicate-startup-option`,
  `missing-startup-path`, `conflicting-startup-options`, `invalid-opening-act`,
  `invalid-save-paths`, `invalid-input-settings`).

`SessionPresentationOwner` selects the active presenter from the session mode and entry
continuation (Field owns exploration plus before/load/start programs even while `ActiveBattle` is
set; Battle owns all post-entry battle snapshots). `GameRoot._Input` routes each event once with
focus, release-barrier, host-modal, capture, and native-member guards. External scripts under
`remake/game/probes/` drive ordinary input and read live state; export presets exclude `probes/*`,
and local Windows Release packaging is owned by [Private Local Windows Candidate](../windows-local-candidate.md)
(clean second-machine execution remains **Unknown**).

## Semantic Interface

Application/adapter contract consumed by [`BattleSessionView`](../../game/src/Battles/BattleSessionView.cs)
and field presenters:

| Surface | Consumer obligation |
| --- | --- |
| `QueryBattleChoices()` | Consume immutable `BattleChoicesSnapshot` (session/revision/actor/stage/origin and ordered `Actions`/`Spells`/`Items` with typed refs, `Empty`, `Enabled`, `Reason`, and targets). |
| Inventory | Present returned slot/label/`Empty`/reason without masking raw item bits or inferring legality; slot identity is rechecked at commit. |
| Selection and confirmation | Submit semantic `SelectBattleAction`/`SelectSpell`/`SelectItem`, `SelectTarget`, Move/Confirm/Cancel through `CommandEnvelope`; engine owns live legality and preparation. |
| State and effect projection | Render single-session snapshots and ordered scene/program requests; never choose gameplay rules by package/strategy name or calculate target legality in Godot. |
| Completion/input | Submit matching token/kind delivery, acknowledgement, text reveal, and eligible Wait separately; displaying text never auto-acknowledges it. |
| Diagnostics | Display typed failure and context while preserving reached pending state. |

## Presentation Policy and Current Layout

Design baseline is **1920×1080** (16:9), with one map cell / 24×24 sprite occupying **96×96**
logical pixels (nearest sampling; 480×270 source pixels at 1080p). Larger native clients reveal
more world; at **1600×900**, the shared canvas scales to 5/6 (80 physical px/cell). UI overlays
never resize or zoom the world.

### Exploration terrain and actor occlusion

In a bound logical field view,
[ExplorationPresentation](../../game/src/Exploration/ExplorationPresentation.cs) draws the low- and
high-priority terrain passes before the ordered actors. After each low-priority actor,
it restores high-priority tiles where the actor's ink intersects the legal screen. Transparent
actor areas leave earlier actors visible, and high-priority actors can cover the terrain.
The baseline and restoration select the same block, tile and texture for each plane. Their
destination clips preserve the same nearest-sample texel coordinates. Map draws disable Godot's
half-texel UV clamp so a fractional clip at a moving sprite edge cannot shift the roof sample.
[Godot 4.7.2 Compatibility shader](https://github.com/godotengine/godot/blob/4.7.2-stable/drivers/gles3/shaders/canvas.glsl#L543-L548)

For the [#2437](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2437) moving witness,
build the Debug adapter and load the tracked four-role selection (`voyage-v2` gameplay).
Use the [controlled campaign start](../verification/debug-port.md#preparing-a-progression-start)
on Map6 with entity-0 at (11,22) Down, speed 32 and text settings (2,0,0). Supply joined and
active IDs 0–7 via F0–7/F32–39 and carry F67, F80, F384, F385, F411, F501–508, F700–702,
F706 and F707. The audience caller establishes F702 and the F67 follower before the town
transfer. The F702 setup supplies the town cast and F706 selects `cs-54e78` on load.
The scenario uses initialized party records for this field observation.
[Audience caller and Map6 setup](../../../docs/research/chapters/eastern-parmecia/peter-castle-audience-through-town-return.md#warp-caller-writes-and-the-destination-control-read)

Launch the controlled start on the isolated desktop with Dummy audio, `runInBackground: true`
and `--script res://probes/engine_world_viewport_observation.gd`. Set
`SF2_VIEWPORT_CASE=roof-occlusion` and `SF2_VIEWPORT_OUTPUT` to the disposable receipt path.
Use Original at 1920×1080 and HD with `SF2_VIEWPORT_ROOF_NEAR_4K=1` at 3586×2040.
The probe reports the actual native window and draw extent, then follows entity-134 crossing
the foreground roof with a fixed camera and unchanged layout words. It compares the base pass,
actor pass and restoration, including fractional edge intersections and several facings.
The HD run must select a 96px actor texture and a 24px Original terrain block.

To check source color, use the captured logical texture coordinates and the same tile word
for the baseline and repaint. At a pixel center, add the offset from the draw origin divided
by four to the source origin on each axis. With `clipUv: false`, flooring these coordinates
selects the same Original texel for both commands. Apply the word's flips when reading the
selected Original atlas. On the affected path, Map6 foreground cell (21,49), block 248 tile 6,
has a bounded pre-fix example at screen center (1895.5,0.5). Before and after the actor mask
covers the sample, the baseline selects block texel (5,21). While the mask covers it, the old
clamp shifts the repaint to (6,21), a different opaque color. The observation computes source
samples from actual submitted geometry. For the separate Map7 load, use the
[year-later assembly display check](../application/new-granseal-east-shrine.md#year-later-assembly-display).

### Window support and recovery (#1455)

**Standard rigor.** [`WindowSupportHost`](../../game/src/Entry/WindowSupportHost.cs) and
[`WindowRecoveryView`](../../game/src/UI/WindowRecoveryView.cs) enforce a minimum physical gameplay
client of **1600×900**:

| Boundary | Current behavior / limit |
| --- | --- |
| Supported clients | 1600×900 scales uniformly to 5/6; 1920×1080+ uses native coordinates and reveals more world. |
| Either gameplay dimension below minimum | Suspends processing/audio and shows `WindowRecoveryView` (`Restore window`, `Use fullscreen`, `Quit`). 720p gameplay is unsupported. |
| Entry/slot/name forms below minimum | Retains logical canvas and form; final New Game/Continue/recovery rechecks native admission before writing/mounting. |
| Modal & state preservation | Shares `ApplyHostPause` with Entry/Settings/Menu/slots; hides covered modals, cancels unfinished pointer presses, and restores exact selection/draft when valid size returns. |
| Smaller physical desktop / mixed DPI / off-focus pad release | Physical desktop/DPI/multi-monitor comfort and off-focus pad release remain **Unknown** (`#1456` closed with explicit gap dispositions). |

## Display layer boundaries (#1517)

`PresentationCanvas` mounts at most one live `CanvasLayer` per role
([Display Composition Contract](display-composition-contract.md)):

| Canvas | Owner and responsibility | Local ordering |
| --- | --- | --- |
| `0` (viewport default) | Field draw/planes/entities/world fades; battle board and close-up visuals | Map actors 1, foreground 2, markers 3; close-up ally/weapon/fairy/effects 1–4. World Z never overtakes UI; world fades exclude readable UI. |
| `1` (`BattleUi`) | `BattleSessionView`: command/HUD, `SceneUi` cards/messages, Give/Discard/Retreat, battle story/appearance, feedback | `SceneUi` mirrors close-up visibility and survives battle reparenting. |
| `2` (`FieldUi`) | `ExplorationSessionView`: dialogue/context, field action list, Party/Prepare, Church, Shop, failure feedback | Phase/visibility rules select active panel; later sibling order is not modality. |
| `3` (`HostUi`) | `GameRoot`: entry/name/slots, System Menu, Settings, Save/Load/Quit, window recovery | Explicit cover and `ApplyHostPause` own modality, not canvas number. |

## Opening, Title and Witch

### Pre-title Opening

- **Callers / entry.** A fresh ordinary launch with an installed [Opening selection](../content/presentation-assets.md#four-scene-startup-package-2252)
  plays four scripted scenes. A direct save seed or diagnostic start has its own
  [startup route](#ordinary-godot-host). Returning from the Witch to Title stays in the entry flow.
- **Regions & fields.** The scene and its timed story reader occupy the gameplay canvas.
  The entry layer shows loading and a Skip button with the installed Equipment binding.
- **Actions.**

  | Input | Available when | Result and return |
  | --- | --- | --- |
  | Mapped Equipment or a completed click on Skip | Opening owns focused input, including while it loads | Releases the whole opening, including its audio and waits. Title needs fresh input. |
  | Confirm | A reading owner accepts it | Routes to the reader. Timed opening lines retain their own delay. |
  | Hold mapped Accelerate | Eligible automatic opening work | Uses the applied Hold speed. Release or focus loss restores ordinary pacing. |

- **States.** Without the selection, launch reaches Title directly. A failed selection shows an
  opening diagnostic and still offers Title with an admitted entry package. Natural completion
  also goes to Title. Playback and Skip leave the journey and save files alone. Focus and Reduced
  Flash follow the [opening lifecycle](../application/opening-session-lifecycle.md#ordinary-opening-sequence-2247-2252).
- **Status & evidence.** Implemented. **Confirmed** for the selected route and its bounded skip,
  completion and focus checks. Original timing and human audiovisual approval remain **Unknown**.
  [Current entry method](../verification/host.md#ordinary-opening-title-and-witch) ·
  [Opening records](../evidence/opening-session-lifecycle-records.md#bounded-scene-implementation-2250)

### Title

- **Callers / entry.** Opening completion or Skip, a direct Title startup, or Back from the Witch.
- **Regions & fields.** The selected title logo and numeral are artwork. The localized Start
  action is a native control. The [selected entry role](../content/metadata/selection.json) and its [package contract](../content/presentation-assets.md#witch-continue-entry-bank-2255)
  supplies title/Witch images and audio. Graphics selects admitted Original or HD layers. Native labels
  and hints use the [entry typography and layout rules](ui-design-language.md#large-text-mode).
- **Actions.** With entry assets loaded and Title active, fresh mapped Confirm, mapped Equipment
  or a completed Start click opens the Witch greeting. The physical controller Start button
  defaults to Menu. Follow the installed controls. Back from the Witch returns here.
- **States.** The brief numeral entrance settles on the idle title with a finite music cue.
  Reduced Flash settles the numeral immediately. An unavailable title/Witch package gives the
  entry diagnostic and relaunch instructions in place of Start. The original idle attract
  sequence remains deferred.
- **Status & evidence.** Implemented within the abbreviated title lifecycle. **Confirmed**
  for the bounded activation and return path. Source choreography and hardware timing remain
  **Unknown**. [Current method](../verification/host.md#ordinary-opening-title-and-witch) ·
  [Title investigation](../evidence/opening-session-lifecycle-records.md#title-lifecycle-investigation-1447)

### Witch greeting and actions

- **Callers / entry.** Start on Title enters the initial greeting. Back from setup or Continue
  history returns to the action page. In-game New Game has a separate
  [replacement entry](host-ui.md#session-replacement).
- **Regions & fields.** The Witch artwork stays clear of the right-column reader, actions and
  mapped hints. The selected entry story bank and locale overlay supply the greeting and Continue
  text. Labels, controls and text stay native. Missing translation uses the English story row.
  With diagnostics enabled, the entry footer can show the fallback reason. The reading phase
  owns the right column before the actions are available.
- **Actions.**

  | Input | Available when | Result and return |
  | --- | --- | --- |
  | Confirm or the reading button | Greeting or Continue text is active | Reveals, pages or advances that reading. |
  | Mapped Equipment | Initial greeting | Finishes the greeting at the Witch menu. |
  | Up/Down, Confirm or a completed action click | Action page has finished its save check and required reading | New Game opens its write picker. Continue opens its prompt or history. Settings and Quit open their [Settings](host-ui.md#settings) and [Quit](host-ui.md#quit) pages. |
  | Cancel or a completed right click | Initial greeting, normal action page, or Continue prompt | Greeting and normal actions return to Title. The Continue prompt returns to the Witch actions. Continue history and recovery have their own [Back rules](host-ui.md#access-by-caller). |

- **States.** The save check initially focuses Continue if there is a compatible primary, and
  New Game otherwise. Continue still permits inspecting diagnostic and recovery rows. New Game
  explains the Normal default and when to choose a difficulty. Settings returns to its
  Witch caller. A held input or an unfinished pointer gesture cannot activate the next page.
- **Status & evidence.** Implemented. **Confirmed** for bounded English/Chinese presentation,
  default focus and the named Continue sequence. Human reading comfort remains **Unknown**.
  [Current method](../verification/host.md#ordinary-opening-title-and-witch) ·
  [Continue record](../content/presentation-assets.md#witch-continue-entry-bank-2255) ·
  [Entry copy record](../evidence/host-verification-records.md#entry-copy-observation-1789)

### Witch Continue

- **Callers / entry.** Continue from the Witch. Explicit seed starts and in-game Load have their
  own [caller rules](host-ui.md#access-by-caller).
- **Regions & fields.** The installed entry bank shows prompt 225 before the
  [shared history](host-ui.md#numbered-save-history), then recognition 226 with the admitted hero
  name and farewell 224 after a successful selection or recovery. An older bank without the
  Continue prompt goes directly to history.
- **Actions.** Use the reader to reach history, then select an admitted primary or explicitly
  [recover a backup](host-ui.md#recover-backup). Confirm through the remaining reading before the
  saved journey mounts. Cancel on the backup recovery prompt restores the selected numbered
  row on its history page. Back from history returns to the Witch.
- **States.** A cancelled, empty, incompatible, damaged-unrecovered or externally changed record
  stays on its cancel or refusal route. The recognition and farewell require a prepared journey.
- **Status & evidence.** Implemented. **Confirmed** for bounded ordinary Continue and direct
  seed comparison. [Lifecycle and validation](../application/opening-session-lifecycle.md#witch-continue-dialogue-and-default-selection) ·
  [Current method](../verification/host.md#ordinary-opening-title-and-witch)

## New Game setup

### Destination and name

- **Callers / entry.** New Game at the Witch or from the
  [System replacement entry](host-ui.md#session-replacement) opens the shared history as a write
  picker. Choose a writable destination or Create to reach naming.
- **Regions & fields.** Slot fields, protection and pagination follow
  [numbered save history](host-ui.md#numbered-save-history). The right-column name page has the
  focused draft, default or validation message, Back, Use name and the editing keys.
- **Actions.**

  | Input | Available when | Result and return |
  | --- | --- | --- |
  | Choose a destination | An empty or writable row, or Create, is offered | Opens naming without writing. A protected row follows the host [refusal path](host-ui.md#protected-slot-and-storage-error). Picker Back returns to the Witch or replacement page. |
  | Physical keyboard editing | Name page is active | Edits the draft. Controller events cannot edit or submit it. |
  | Enter or Use name click | Draft passes validation | Opens Difficulty with the same destination and chosen name. |
  | Escape or Back click | Name page is active | Returns to history with the draft and destination selection retained where available. |

- **States.** Empty uses the displayed default. Up to seven characters from the supported ASCII
  alphabet, including spaces, are accepted in both languages. Unsupported or overlength drafts
  stay editable with the reason beside the editor. Returning focus restores editing. Window
  recovery follows the [host cover rules](host-ui.md#window-recovery).
- **Status & evidence.** Implemented. **Confirmed** for bounded editing, inline refusal and Back.
  [Current naming method](../verification/host.md#new-game-name-and-final-start) ·
  [Earlier layout and input record](../evidence/presentation-agreement-records.md#production-entry-and-field-dialogue-1606)

### Difficulty

After naming, the [shared picker](host-ui.md#difficulty) occupies the Witch column.
Normal starts selected, followed by Hard, Ouch and Super. Focus changes the explanation.
Back returns to naming. Confirm opens Final Start without writing the slot. The picker remembers the draft until setup ends.

### Final Start

- **Callers / entry.** Choose a difficulty after naming.
- **Regions & fields.** The final prompt names the hero, destination and difficulty
  and describes the opening return or incompatible-copy consequence and when unsaved progress
  is lost. The write protections are shared with [Save confirmation](host-ui.md#save-confirmation-and-overwrite).
- **Actions.** Confirm on initially selected Back, mapped Cancel or the Back button returns to
  the chosen difficulty. Selecting Start and save checks the window and detached content,
  then writes the initial save. Only confirmed publication mounts ordinary Map3 play. The
  previous session stays paused during replacement.
- **States.** Loading accepts one operation. A detached read can return after it drains, while
  publication must finish before the host can leave it. A safe failure offers history Back, Retry or
  Cancel as applicable. Uncertain publication offers Inspect via Continue or Cancel. The host
  retains the actual diagnostic and applies the [entry loading and close rules](../application/opening-session-lifecycle.md#entry-confirmation-responsiveness).
- **Status & evidence.** Implemented. **Confirmed** for bounded final Start, initial publication,
  refusal and retry. Human timing and physical input comfort remain **Unknown**.
  [Current method](../verification/host.md#new-game-name-and-final-start) ·
  [Initial-save and response records](../evidence/host-verification-records.md#title-witch-new-game-savecontinue-preparation-feedback--church-observations) ·
  [Entry loading observation](../evidence/presentation-agreement-records.md#entry-confirmation-observation)

## Shared story dialogue agreement

### Reading and pagination

- **Callers / entry.** Field speech, scripted Search, before-battle and field-presented outcome
  programs use the field reader. The in-battle region program uses the battle story reader.
  Entry uses the same reading component in its fixed column. Direct field Search and battle
  notices use their respective receipt controls. [Field callers](field-and-shop.md) ·
  [Battle handoff](battle-ui-composition.md#phase-focus-and-return)
- **Regions & fields.** The reader measures the shaped text, optional portrait or explicitly
  supplied name, choices and hint before placing the window. The usual field/battle position
  moves to the top if the bottom covers the subject and the top is clear, then stays fixed for
  that window. A supplied portrait occupies a 192×256 slot with an 8-unit recessed surround
  on the caller's side. Body text starts at the top inset so appending a line does not
  recenter earlier lines. A supplied name has a separate wrapping heading above the text.
  Portraitless field speech uses the full text column and a 180-unit minimum height.
  Field Yes/No shares the text column's left edge and spans up to 560 units.
  [F2 preview](../../game/probes/previews/README.md#review-dialogue-and-choices) ·
  [shared reading rules](ui-design-language.md#reading-without-shrinking).
- **Actions.**

  | Input and caller | Available when | Result and return |
  | --- | --- | --- |
  | Confirm on ordinary field speech | The current DialogueWait, FieldTextWait or W1 wait is ready | Advances one single-screen span even while revealing. An overflowing span displays its pages before the final acknowledgement. Eligible D1 and finite JOIN waits can also advance. |
  | Confirm on battle region story or entry | The appropriate story or entry reading owns input | Reveals first, then pages, then acknowledges the active wait or entry step. |
  | Confirm or click on a field Search reader | The receipt is visible and owns input | Reveals or pages before dismissal. Cancel or right click dismisses directly. Dismissal leaves any granted reward applied. |
  | Mapped Cancel on admitted scripted reading | The active segment offers Skip | See [scripted skip and handoff](#scripted-skip-and-input-handoff). Choices and receipts use their own actions. |

- **States.** More text uses measured expansion or pages with a separate reading cue. A new
  window or span resets reading as its presenter requires. A continuing span or attached
  question can keep its resolved text. Modal cover and a stopped presentation retain the
  live phase or its failure. The stopped field panel shows the typed diagnostic and the
  available Menu → Quit route. Confirm and Cancel leave the scene stopped.
- **Reading sizes.** Body, speaker, options and visible status use 36 logical units. Input
  bindings and continuation or paging hints use 29.
- **Status & evidence.** **Confirmed** for the named field reading, portrait and acknowledgement
  witnesses, for the active school Search body and dismissal hint, and for the sampled stopped
  field diagnostic and Quit route.
  [Field Confirm method](../verification/field-programs.md#ordinary-dialogue-confirm-observation) ·
  [Native reading size method](../verification/field-programs.md#field-reader-reading-sizes-2457) ·
  [Native reading size records](../evidence/field-program-verification-records.md#field-reader-reading-size-observations-2457)

### Source line reflow (#1583)

Reviewed interior source layout breaks wrap to the available width. Paragraph, title and
signature breaks, independent Search rows and reward boundaries remain. The format-1 entry
bank reflows interior single LFs. Known battle-source messages follow the source break policy
where the source identity resolves. Authored battle region dialogue has its own text.
[Consumer audit](../evidence/dialogue-corpus-layout.md#current-source-consumers-2496) ·
[Current layout method](../verification/field-programs.md#source-line-reflow-observation)

### Ordinary dialogue Confirm

See the [reader actions](#reading-and-pagination), [field wait rules](../application/session-and-programs.md#confirm-during-field-story-waits)
and [Confirm method](../verification/field-programs.md#ordinary-dialogue-confirm-observation).

### Coordinated dialogue exit (#1613)

During logical portrait close the field portrait stays in its settled slot. Its last texture
and recessed surround remain with the open text window, then leave with the frame and text
without a separate exit animation. The next portraitless window starts without them.
The [two logical waits](../evidence/portrait-dialogue-close.md) remain independent.

### Special-pose dialogue portraits (#2070)

An explicit ally in POSE1 (sprite 59) can use the ordinary ally portrait with a closed source
portrait window. The observed examples are Galam prison Slade (919–945) and damaged ship Jaha
(2250–2251). [Portrait observation](../evidence/field-program-verification-records.md#special-pose-dialogue-portrait-observation-2070)

### Scripted Yes/No choice

- **Callers / entry.** A field-presented script admits a ChoiceWait, including on a route to or
  from battle. The Witch actions and battle command, service and transaction confirmations use
  their own controls.
- **Regions & fields.** The shared window retains the question and its resolved locale. Yes and
  No appear when projected by the wait. The ready authored and source-bound choices show their
  installed Choose and No binding hint. The question and answer rows use
  36 and the hint uses 29. The existing authored default is Yes. A source-bound default comes
  from the live choice state.
- **Actions.** On a ready choice, directions move selection. Fresh Confirm or a completed click
  chooses the focused or clicked answer. Mapped Cancel or a completed right click chooses No
  under the choice's reading and input rules. Yes and No resume their own script branch.
- **States.** Confirm first reveals or pages any unread question. A pointer answer needs a
  visible, ready row and a live matching gesture. Automatic choice entry and input release
  can delay activation. The acknowledgement or branch must finish before walking or battle
  commands become available.
- **Status & evidence.** **Confirmed** for bounded localized question retention, fresh decline
  and named source-bound Yes/No observations. The native authored sample measures the question,
  both rows and hint across resize and verifies both answer branches through return to field input.
  The native Map 3 messenger sample measures those same four regions on a source-owned choice
  with a retained portrait. It verifies held release, the same token through resize and fresh input
  to the next reading on both branches.
  [Current choice method](../verification/field-programs.md#scripted-yesno-choice) ·
  [Authored typography and handoff observation](../evidence/field-program-verification-records.md#field-reader-reading-size-observations-2457) ·
  [Native source-bound typography](../evidence/field-program-verification-records.md#source-bound-choice-reading-size-observations-2457) ·
  [Earlier source-bound records](../evidence/field-program-verification-records.md#consumer-boundary-choice-raw-text--modern-finite-music-records)

### Scripted skip and input handoff

- **Callers / entry.** Admitted scripted field reading or in-battle region story. Before-battle,
  load and start programs have the existing battle-entry skip route.
- **Regions & fields.** The active reading offers the installed Cancel hint while eligible.
  Processing projects skip status until the owner hands input back.
- **Actions.** Fresh mapped Cancel requests the rest of the admitted segment. The script still
  runs its work and reaches its next required input or handoff. Choice, naming, service admission,
  new control and a newly dispatched event retain their own input boundaries. Opening and
  the Witch greeting use their separate Equipment actions.
- **States.** The old reading, held-input and pointer state must clear before the next owner
  accepts a fresh action. Allowed host covers preserve the reading's wait. Failure stays
  visible. Direct receipts, battle HUD and paid decisions keep their own acknowledgement.
- **Status & evidence.** Implemented. **Confirmed** within the admitted field, before-battle,
  outcome and region witnesses. See [coverage and stops](../application/dialogue-skip-design.md#current-coverage)
  and [current field observation route](../verification/field-programs.md#skip-and-input-handoff).

## Battle presentation routes

### Battle inspection and on-demand Map (#1633)

Current inspection, hover cards, movement-range overlay, labeled vertical Options, and on-demand
Map (`BattleInspectionView` / `BattleOverviewView`) are owned by
[Battle UI Composition](battle-ui-composition.md#read-only-inspection-and-the-member-view) and
[Battle Interaction Baseline](battle-interaction-baseline.md); pre-`#1686` historical records live
in [Historical Presentation Agreements](../evidence/presentation-agreement-records.md#battle-movement-selection-inspection-member-navigation--camera-records).

### Battle Speed and selective messages (#1650)

Settled empty-ground Options → Speed provides two-row text speed presets (`15/30/60 cps/instant`,
preserving custom `cps`) and optional noncritical hit/coin message suppression while keeping
EXP/growth/items/status/story required; historical `#1650` records live in
[Historical Presentation Agreements](../evidence/presentation-agreement-records.md#battle-speed-and-selective-messages-1650)
and [Battle Speed observation](../evidence/development-verification-records.md#battle-speed-and-message-observation).

### Staged battle return

`#2093` governs the Godot handoff across battle entry, defeated programs, and staged field death
([scene handoff rules](../application/pre-voyage-campaign.md#scene-handoff-across-battle)):
field presenter owns before-programs and frozen loader facade; `BattleLoad` binds board/planes/
encounter origin/roof copies (`battle-scenes.md#battlefield-maps`); when the session publishes the
defeated program or finishes staged field death (`FieldSpin`/`FieldExit`/`FieldSettle`), `GameRoot`
hides the battle view before attaching the field presenter, which draws staged actors/camera and
mounts or clears portraits explicitly. Battle05 controlled witnesses live in
[Historical Presentation Agreements](../evidence/presentation-agreement-records.md#battle-messages-return-and-party-status).

---

## Historical Presentation Agreements (Moved)

Per-slice presentation agreements, superseded diamond/legacy-menu milestones, and single-slice
observations moved to [`../evidence/presentation-agreement-records.md`](../evidence/presentation-agreement-records.md)
during `#2383` Phase B1 (pre-split verbatim archive pinned at
[`c517d819`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/c517d819934f0c42ce6d442b3777d93419f7ac07/remake/docs/godot/presentation.md)).
All existing inbound anchors remain preserved below:

| Preserved anchor | Moved record / current owner |
| --- | --- |
| <a id="production-entry-and-field-dialogue-1606"></a>`#production-entry-and-field-dialogue-1606` | [Production entry and field dialogue (#1606)](../evidence/presentation-agreement-records.md#production-entry-and-field-dialogue-1606) · [Current entry](#opening-title-and-witch) · [Shared reader](#reading-and-pagination) |
| <a id="pre-title-story-presentation-2247"></a>`#pre-title-story-presentation-2247` | [Current Opening](#pre-title-opening) · [Pre-title story presentation (#2247)](../evidence/presentation-agreement-records.md#pre-title-story-presentation-2247) |
| <a id="entry-confirmation-observation"></a>`#entry-confirmation-observation` | [Final Start](#final-start) · [Entry confirmation observation](../evidence/presentation-agreement-records.md#entry-confirmation-observation) |
| <a id="system-menu-agreement-1518"></a>`#system-menu-agreement-1518` | [System menu agreement (#1518)](../evidence/presentation-agreement-records.md#system-menu-agreement-1518) · [Host UI](host-ui.md) |
| <a id="ordinary-menu-resource-acceptance-1666"></a>`#ordinary-menu-resource-acceptance-1666` | [Ordinary menu resource acceptance (#1666)](../evidence/presentation-agreement-records.md#ordinary-menu-resource-acceptance-1666) · [Field & Shop UI](field-and-shop.md) |
| <a id="exploration-gameplay-diamond-agreement-1588"></a>`#exploration-gameplay-diamond-agreement-1588` | [Exploration gameplay diamond agreement (#1588)](../evidence/presentation-agreement-records.md#exploration-gameplay-diamond-agreement-1588) · [Field & Shop UI](field-and-shop.md) |
| <a id="church-and-shared-save-agreement-1519"></a>`#church-and-shared-save-agreement-1519` | [Church and shared Save agreement (#1519)](../evidence/presentation-agreement-records.md#church-and-shared-save-agreement-1519) · [UI Scene Review](ui-scene-review.md#10-production-church-and-battle-command-lists) |
| <a id="shared-visual-rules-and-finite-consumers-1453"></a>`#shared-visual-rules-and-finite-consumers-1453` | [Shared visual rules and finite consumers (#1453)](../evidence/presentation-agreement-records.md#shared-visual-rules-and-finite-consumers-1453) · [Visual Language](ui-design-language.md) |
| <a id="gameplay-feedback-and-recovery-wording-1454"></a>`#gameplay-feedback-and-recovery-wording-1454` | [Gameplay feedback and recovery wording (#1454)](../evidence/presentation-agreement-records.md#gameplay-feedback-and-recovery-wording-1454) |
| <a id="basic-preferences-agreement"></a>`#basic-preferences-agreement` | [Basic preferences agreement](../evidence/presentation-agreement-records.md#basic-preferences-agreement) · [Host UI](host-ui.md) |
| <a id="minimal-contextual-hints-1544"></a><a id="mappings-first-use-and-reading-limits"></a>`#minimal-contextual-hints-1544` · `#mappings-first-use-and-reading-limits` | [Minimal contextual hints (#1544)](../evidence/presentation-agreement-records.md#minimal-contextual-hints-1544) · [Mappings & reading limits](../evidence/presentation-agreement-records.md#mappings-first-use-and-reading-limits) |
| <a id="grouped-controls-help-and-remapping-boundary"></a><a id="deferred-per-action-remapping-design"></a>`#grouped-controls-help-and-remapping-boundary` · `#deferred-per-action-remapping-design` | [Grouped controls help and remapping boundary](../evidence/presentation-agreement-records.md#grouped-controls-help-and-remapping-boundary) · [Input Remapping](input-remapping.md) |
| <a id="menu-pointer-agreement"></a>`#menu-pointer-agreement` | [Menu pointer agreement](../evidence/presentation-agreement-records.md#menu-pointer-agreement) |
| <a id="diamond-focus-emphasis"></a>`#diamond-focus-emphasis` | [Diamond focus emphasis](../evidence/presentation-agreement-records.md#diamond-focus-emphasis) |
| <a id="battle-messages-return-and-party-status"></a>`#battle-messages-return-and-party-status` | [Battle messages, return and Party Status](../evidence/presentation-agreement-records.md#battle-messages-return-and-party-status) |
| <a id="party-details-agreement"></a>`#party-details-agreement` | [Party details agreement](../evidence/presentation-agreement-records.md#party-details-agreement) · [Shared Member Page](battle-ui-composition.md#shared-member-page-2154) |
| <a id="localized-battle-command-and-equipment-display"></a><a id="localized-battle-transactions-and-retreat-display"></a><a id="localized-story-controls-and-return-notices"></a><a id="localized-semantic-battle-feedback"></a>Localized M2d–M2g display anchors | [Localized battle, story, and bilingual pilot presentation](../evidence/presentation-agreement-records.md#localized-battle-story-and-bilingual-pilot-presentation) · [Localization Design](../application/localization-design.md) |
| <a id="battle-status-card-agreement"></a><a id="ordinary-acting-card-information-1655"></a>`#battle-status-card-agreement` · `#ordinary-acting-card-information-1655` | [Battle status-card agreement](../evidence/presentation-agreement-records.md#battle-status-card-agreement) · [Battle UI Composition](battle-ui-composition.md#readable-battle-status-cards) |
| <a id="authored-enemy-appearance"></a>`#authored-enemy-appearance` | [Authored battle and exploration presenter records](../evidence/presentation-agreement-records.md#authored-battle-and-exploration-presenter-records) |
| <a id="initial-battle-command-focus-1644"></a>`#initial-battle-command-focus-1644` | [Initial battle command focus (#1644)](../evidence/presentation-agreement-records.md#initial-battle-command-focus-1644) |
| <a id="unified-world-viewport-agreement"></a><a id="scene-visibility-coordinates-1589"></a>`#unified-world-viewport-agreement` · `#scene-visibility-coordinates-1589` | [Unified world viewport agreement](../evidence/presentation-agreement-records.md#unified-world-viewport-agreement) |
| <a id="battle-movement-range-agreement"></a><a id="battle-selection-and-preview-feedback-1617"></a><a id="battle-member-roster-and-read-only-details-1645"></a><a id="battle-directional-hold-and-mode-isolation-1615"></a><a id="ordinary-movement-camera-continuity-1607"></a>Battle movement, selection, Member, hold & camera anchors | [Battle movement, selection, inspection, Member, navigation & camera records](../evidence/presentation-agreement-records.md#battle-movement-selection-inspection-member-navigation--camera-records) · [Battle UI Composition](battle-ui-composition.md) |
| <a id="entry-windows-and-hints-1445"></a><a id="battle-options-quit-1651"></a><a id="gameplay-save-and-quit-windows-1450"></a><a id="field-projection"></a><a id="bound-before-battle-scene-presentation"></a><a id="bounded-working-layout-and-draw-operands"></a><a id="identity-art-acceptance-1667"></a><a id="member-inventory-art-acceptance-1668"></a><a id="shop-and-options-art-acceptance-1669"></a>Entry, Save/Quit, Field Projection & `#1667`–`#1669` art anchors | [Entry windows, Battle Options Quit, Save/Quit windows, Field Projection & Art Acceptance](../evidence/presentation-agreement-records.md#entry-windows-battle-options-quit-savequit-windows-field-projection--art-acceptance) |
| <a id="held-exploration-acceleration-1619-a"></a><a id="held-battle-acceleration-1619-bc"></a>`#held-exploration-acceleration-1619-a` · `#held-battle-acceleration-1619-bc` | [Held acceleration agreements (#1619 A and #1619 B/C)](../evidence/presentation-agreement-records.md#held-acceleration-agreements-1619-a-and-1619-bc) |
