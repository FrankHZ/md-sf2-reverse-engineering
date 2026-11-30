# Godot Host and Presentation

> - **Human play & setup:** [Quickstart Guide](../quickstart.md) ([中文上手指南](../quickstart.zh-CN.md)) · [Player Guide](../player-guide.md) ([中文操作手册](../player-guide.zh-CN.md))
> - **Host verification & Debug port:** [Host and Input Verification](../verification/host.md) · [Local Game Debug Port](../verification/debug-port.md) · [Development and Verification](../development-and-verification.md)
> - **Historical agreements & superseded layouts:** [Historical Presentation Agreements](../evidence/presentation-agreement-records.md)

Godot (`remake/game/`) is the outer composition, semantic input, and presentation adapter.
Application (`GameSession`) owns gameplay state, program/scene continuation, and completion tokens;
Godot submits semantic inputs and projects current state.

> **Maintenance convention:** Keep this page limited to current presenter ownership, canvas/window
> boundaries, CLI startup, and owner routing. Update the specific UI or mechanism owner when a
> surface changes, and record single-run receipts in that owner or PR—do not append per-slice
> acceptance logs here.

## Current Presentation Ownership and Routes

| Surface / concern | What runs today (current accepted `main`) | Authoritative owner |
| --- | --- | --- |
| **Viewport, Canvas Layers (0–3) & Window Recovery** | `PresentationCanvas` isolates `World (0)`, `BattleUi (1)`, `FieldUi (2)`, and `HostUi (3)`. 1920×1080 / 96px baseline, 1600×900 minimum (5/6 scale), native expansion on larger clients, `WindowSupportHost` / `WindowRecoveryView` below minimum. | [Display Composition Contract](display-composition-contract.md) · [Display Layers](#display-layer-boundaries-1517) · [Window Recovery](#window-support-and-recovery-1455) |
| **Visual Language, Theme, Large Text & UI Preview** | `StoryTheme` double-gold frames with corner accents (`ffe19a` selected, `8e9bab` unavailable), square journey theme for Entry/Host/slots, default-on **Large text mode** (36px body / 29px captions; Off restores 30px/24px; service lists proposed follow-up). Dedicated `DesignPreview` is the sole surface permitting local ignored review stills. | [Shared Visual Language](ui-design-language.md) · [UI Along the Player's Journey](ui-scene-review.md) · [DesignPreview](../../game/probes/previews/README.md) |
| **Entry, Opening, System Menu, Save/Load & Settings** | 4-scene disposable pre-title opening (`#2252`/`#2324`), Title -> Witch -> New Game/Continue, numbered save history (slot #, full name, level, local date/time, `.bak` recovery), System Menu (`Save`, `Load`, `Settings` [initial focus], `New Game`, `Quit`), native-focus/GUI Settings (`Display & text`, `Gameplay aids`, `Controls`, `Audio`, `Debug & diagnostics`) & Controls Help. | [Host UI & Settings](host-ui.md) · [UI Architecture](ui-architecture.md) · [Opening Lifecycle](../application/opening-session-lifecycle.md) · [Battle Save/Continue](../application/battle-save-and-continue.md) |
| **Input Routing, Remapping, Hints & Acceleration** | `GameInput` (17 actions, `Escape`/`Start` Menu, Cancel-only `X`/East, dynamic KB/pad hints, `MenuPointer` press/release), battle fresh-edge Target vs. repeating menus/inspection, held Accelerate (`Shift`, `1.5×`–`3×` Hold speed), focus-loss pause & `Run in background`. | [Input Remapping](input-remapping.md) · [UI Architecture](ui-architecture.md#device-repeat-and-gesture) · [Player Guide](../player-guide.md) |
| **Exploration, Dialogue, Shared Members & Town Services** | Continuous walking/Talk, `StoryDialoguePanel` (source reflow `#1583`, Confirm `#1461`, coordinated exit `#1613`, `POSE1` portraits `#2070`), compact Field Action list (`F5`–`F7`), shared native-focus `MemberPageView`/`MemberRosterView` (Field Party + Battle Member), Prepare, Shops, Church lists, Caravan, default-on Modern guidance & pickup glints. | [Field, Party & Shop UI](field-and-shop.md) · [Shared Member Page](battle-ui-composition.md#shared-member-page-2154) · [Objective Guidance](objective-guidance.md) · [Dialogue](#shared-story-dialogue-agreement) |
| **Battle UI, Inspection, Scenes & Spells** | Vertical Battle Main (`#2090`, superseding early cardinal diamonds), compact HP/MP cards (`#1686`/`#2079`), rule-backed Target preview, withdrawn current-round strip (`#2065`), Inspection / Map / Options / Battle Speed (`#1633`/`#1650`), fixed backdrops, physical/weapon-layer (`#1620`)/HEAL/Herb/death scenes, prepared spell playback (incl. `#2409` multi-recipient flame lifetime). | [Battle UI Composition](battle-ui-composition.md) · [Battle Interaction Baseline](battle-interaction-baseline.md) · [Battle Scenes](battle-scenes.md) · [Spell Presentation](spell-presentation.md) |
| **Audio & Bilingual Localization** | `SessionAudio` (3-bus Settings → Audio `#2361`, finite/loop PCM, modern fade/JOIN policy), bundled Noto Sans CJK SC font (system fallback disabled), EN/`zh-CN` UI & display catalogs. | [Audio](audio.md) · [Localization Design](../application/localization-design.md) |

- **Current open boundaries & retained Unknowns:**
  - **Accepted narrow regressions vs. open work:** `#2414` (`fcac6b25`) closed `#2411` by fixing
    Battle08 ordinary-victory scene coordinates and widescreen terrain within its controlled
    ordinary-victory regression boundary
    ([Battle08 acceptance evidence](../application/battle08-new-granseal.md#acceptance-evidence);
    full natural Battle08 campaign progression remains outside that controlled regression).
    Admitted in-game scripted dialogue segment skip (`#2405`, implemented via `#2438`) is owned by
    [Dialogue Skip Design](../application/dialogue-skip-design.md#current-coverage) and
    [Session and Programs](../application/session-and-programs.md#field-dialogue-segment-skip),
    stopping before choices, naming, services, direct receipts/battle HUD, and keeping
    pre-title/Witch skip separate.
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

## Shared story dialogue agreement

`ExplorationDialogueView` and `BattleStoryView` share `StoryDialoguePanel`, `StoryChoiceRow`, and
`ContextHint` (`StoryTheme`). Panels measure shaped text before reveal, place once per window
lifetime (top only if bottom covers subject and top is clear), mount 48×64 source portraits at
192×256 nearest, and use Confirm-driven reading pages on overflow. Mapped Cancel finishes the
active admitted in-game scripted dialogue segment while stopping before choices, naming, services,
transactions, and direct receipts/battle HUD, keeping pre-title/Witch input isolated
([Dialogue Skip Design](../application/dialogue-skip-design.md#current-coverage) ·
[Field Dialogue Segment Skip](../application/session-and-programs.md#field-dialogue-segment-skip)).

### Source line reflow (#1583)

The field, Search and known battle-source projections share the reviewed US break policy.
Interior layout marks wrap at the shared panel's available width. Reviewed paragraph, title
and signature breaks remain visible, and separate Search rows and rewards retain their own
boundary. The Witch and Continue body uses the existing format-1 LF projection. Typed controls
and their read or confirm ownership stay with each caller. [Current consumer audit](../evidence/dialogue-corpus-layout.md#current-source-consumers-2496) ·
[Earlier observation](../verification/field-programs.md#source-line-reflow-observation)

### Ordinary dialogue Confirm

One mapped Confirm on ordinary exploration `DialogueWait`/`W1TextWait`/`FieldTextWait` advances a
single-screen segment directly (even while revealing), steps through overflow pages without
double-dismissing the final page, can finish D1 pauses or eligible finite JOIN music waits
([field story waits](../application/session-and-programs.md#confirm-during-field-story-waits)),
and keeps choice/entry/battle/Search reveal-first rules intact
([observation](../verification/field-programs.md#ordinary-dialogue-confirm-observation)).

### Coordinated dialogue exit (#1613)

`ExplorationDialogueView` keeps a closed logical portrait mounted until its open text window ends,
then clears the texture so subsequent portraitless windows never inherit it.

### Special-pose dialogue portraits (#2070)

Intentional remake presentation rule displaying an explicit ally's ordinary static portrait when
using `POSE1` (sprite 59) with a closed source portrait window (e.g., Galam prison Slade 919–945,
damaged ship Jaha 2250–2251; observed via `res://probes/engine_pose_dialogue_observation.gd`).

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
| <a id="production-entry-and-field-dialogue-1606"></a>`#production-entry-and-field-dialogue-1606` | [Production entry and field dialogue (#1606)](../evidence/presentation-agreement-records.md#production-entry-and-field-dialogue-1606) · [UI Scene Review](ui-scene-review.md#1-title-and-the-witch) |
| <a id="pre-title-story-presentation-2247"></a>`#pre-title-story-presentation-2247` | [Pre-title story presentation (#2247)](../evidence/presentation-agreement-records.md#pre-title-story-presentation-2247) |
| <a id="entry-confirmation-observation"></a>`#entry-confirmation-observation` | [Entry confirmation observation](../evidence/presentation-agreement-records.md#entry-confirmation-observation) |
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
