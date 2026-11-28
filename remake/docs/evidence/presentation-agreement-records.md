# Godot Presentation — Historical Agreements and Acceptance Records

> - **Current presentation responsibilities & owner routes:** [`../godot/presentation.md`](../godot/presentation.md)
> - **Current UI visual language, scene review & architecture:** [`../godot/ui-design-language.md`](../godot/ui-design-language.md) · [`../godot/ui-scene-review.md`](../godot/ui-scene-review.md) · [`../godot/ui-architecture.md`](../godot/ui-architecture.md)
> - **Pre-split verbatim source:** [`remake/docs/godot/presentation.md` at `c517d819`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/c517d819934f0c42ce6d442b3777d93419f7ac07/remake/docs/godot/presentation.md)

This page preserves historical per-slice presentation agreements, superseded layout milestones,
and single-slice acceptance chronicles moved out of [`presentation.md`](../godot/presentation.md)
during `#2383` Phase B1. **Do not append future unrelated tickets here**—update the owning UI/
mechanism document or PR handoff. Retaining historical records below never upgrades an Unknown,
erases a failure, or restores a superseded layout (such as cardinal battle/field/Church diamonds,
separate E2/E7 member pages, or pre-Load System Menu defaults).

## Historical Supersession Guide

Several early agreements preserved below were intentionally replaced by later accepted UI slices:

- **Cardinal diamonds (`#1588`, `#1587`/`#1519`, `#1412`, `#1666`, `#1644`)** -> replaced in
  current production UI by compact labeled vertical lists for field/Church/shop
  ([`field-and-shop.md`](../godot/field-and-shop.md)) and vertical Battle Main
  ([`battle-ui-composition.md#vertical-battle-main-2090`](../godot/battle-ui-composition.md#vertical-battle-main-2090));
  source-mapping provenance and older pinned probes remain valid for their pinned commits.
- **Separate Party/Battle Member pages (`#1398`, `#1416`, `#1645`)** -> replaced by the shared
  native-focus `MemberPageView` / `MemberRosterView`
  ([`battle-ui-composition.md#shared-member-page-2154`](../godot/battle-ui-composition.md#shared-member-page-2154),
  [`ui-architecture.md`](../godot/ui-architecture.md)).
- **Old single-size / non-native Settings & System Menu (`#1518`, `#1450`, `#1451`, `#1453`)** ->
  replaced by double-gold `StoryTheme` with corner accents, default-on **Large text mode** (36px/
  29px), native-focus/GUI Settings, numbered save history with local date/time, in-game **Load**,
  and `Settings` as the initial System Menu focus ([`ui-design-language.md`](../godot/ui-design-language.md),
  [`host-ui.md`](../godot/host-ui.md)).
- **Closed `#1456` / `#1716`:** `#1456` closed as `completed` with explicit gap dispositions
  (broader `#438` and physical-device/human visual comfort remain open/Unknown where unreviewed);
  `#1716` closed as `not_planned` by user decision (intermittent native shutdown warnings/crashes
  remain **Unknown**, not a confirmed fix).

---

## Production entry and field dialogue (#1606)

Standard-rigor migration applying F1/F2 square blue journey actions, reserved focus marker column,
gold selection, internal scrolling for long name/slot/greeting text, unchanged Witch bounds, and
square 64px field Yes/No choices (`StoryDialoguePanel`). Verified via
`res://probes/entry_ui_observation.gd` in EN and `#1602` `zh-CN` at 1920×1080 and 2560×1440
(including Map3 text 531 portrait question, 1,450-char entry stress, corrupt-slot `.bak` recovery,
and in-checkout save-root refusal). Retained ObjectDB shutdown warnings (2 entry / 6 controlled
question instances) remain **Unknown**.

## Pre-title story presentation (#2247)

Bounded `#2250` scene renderer (`ExplorationPresentation.Palette`, `MapBlockTextures`, sprites
183/187, pure-black exterior mask) and `#2252` 4-scene disposable startup opening (23.75 MiB
startup selection; 81 EN/`zh-CN` rows; Map42 Original/HD, Map65 Original only; `SessionAudio`
cmd 9 across cuts -> title cmd 28; Skip/completion single teardown handoff; focus loss pauses
unless `Run in background` is On; Reduced Flash suppresses white flashes/shake). Source CRAM
fidelity, hardware timing, and human visual/listening approval remain **Unknown**.
[Scene agreement](../application/opening-session-lifecycle.md#bounded-scene-implementation-2250) ·
[Four-scene package](../content/presentation-assets.md#four-scene-startup-package-2252).

## Entry confirmation observation

Owned by `#1605` ([entry responsiveness](../application/opening-session-lifecycle.md#entry-confirmation-responsiveness)).
On accepted base `cba8bb41`, synchronous New Game / Continue blocked the host frame for
~1,016/974/647 ms (source admission 642–1,035 ms) and disabling the entry node paused music. With
detached admission and explicit audio pause ownership, WASAPI headless runs (`entry_confirmation_observation.gd`)
measured readiness at ~1,263/850/766 ms with max host frame gaps 46/21/21 ms and continuous
music; synchronous `MountSession` tail remained ~190–210 ms (first-world gap 238–256 ms).
Discovered failure (loading panel swallowed deferred quit) was fixed and retained. Human listening
and ObjectDB exit warnings remain **Unknown**.

## System menu agreement (#1518)

Historical consolidation of `NewGameEntry`/`SaveEntry`/`QuitEntry`/`SettingsEntry` into one
`SystemMenuEntry` in `HostUi` (160×56 at 1080p) and centered 800px `SystemMenuView` with
`ApplyHostPause`, `MenuPointer`, and `GameAction.Menu` (later updated to `Escape`/`Start` under
`#2287`, with `Load` added and initial selection changed from `Resume Game` to `Settings` under
[`host-ui.md`](../godot/host-ui.md)). Fixed uninitialized window-signal disconnect on invalid
settings early exit. [Observation](host-verification-records.md#system-menu-observation).

## Ordinary menu resource acceptance (#1666)

Repaired private field/church/battle diamond command art by assembling 24×24 normal/selected
rasters at nearest 4× alongside ordinary worlds/scenes. Historical `engine_menu_assets_observation.gd`
reproduces the earlier 4×/cardinal composition only at pinned commit
[`6c2d0982`](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/6c2d098212efebb26d026d335eb45c369914cff4);
current F5–F7 checks live in [`field-and-shop.md`](../godot/field-and-shop.md#reproduce-the-bounded-observations).
Completed setup/route failures (`local/issue1666/HANDOFF.md`) and 2–4 ObjectDB exit warnings
remain preserved. [Publication](../content/presentation-assets.md#ordinary-menu-publication-and-coverage-1666).

## Exploration gameplay diamond agreement (#1588)

Superseded in layout by compact lists in [`field-and-shop.md`](../godot/field-and-shop.md);
retains pinned `SF2DISASM` `c834c652b6862bc5679fd7f69a38a7093206efc6` static provenance
(`pt_FieldMenuNames`, `ExecuteDiamondMenu`, `pt_tiles_Menu`, packed entry `0x85010204` -> Up
Member / Left Magic / Right Item / Down Search; `FieldMenu` flow) and field-menu clock/pause/
admission rules (`QueryFieldActions`, `CanSearch`, Cancel-only `X`/East opener).
[Observation](host-verification-records.md#exploration-gameplay-menu-observation).

## Church and shared Save agreement (#1519)

Historical `#1587` four-service Church diamond (Raise/Cure/Promotion/Record + independent Leave,
8 private 24px rasters at 4×, `LeaveChurch(Save: true)` -> shared `SaveSlotView`). Later
superseded in layout by compact labeled lists ([`ui-scene-review.md#10-production-church-and-battle-command-lists`](../godot/ui-scene-review.md#10-production-church-and-battle-command-lists))
and Promotion admission (`church-promotion-design.md`). ObjectDB shutdown warnings remain **Unknown**.
[Calibration](host-verification-records.md#church-and-shared-save-calibration) ·
[Diamond observation](host-verification-records.md#church-diamond-observation).

## Shared visual rules and finite consumers (#1453)

Independently accepted in [PR #1462](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1462)
and [PR #1464](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1464): harmonized dark-blue
frames, `StoryTheme.Selected` (`ffe19a`), `Unavailable` (`8e9bab`), focus vs. availability
separation (`›` + muted text + reason), and shared `StoryDialoguePanel` results for Give/Discard/
Retreat and auxiliary HUD. Later extended by `StoryTheme` double-gold frames, Large text mode, and
native Member/Settings controls. [Pilot & migration](host-verification-records.md#shared-visual-menu-pilot-1453).

## Gameplay feedback and recovery wording (#1454)

Bounded wording/transient-refusal correction for Church/Prepare/battle feedback (preserving typed
failure codes for diagnostics while showing player-readable explanations without inventing a Retry
or mutating state). [Observation](host-verification-records.md#finite-gameplay-feedback-observation-1454).

## Human opening review boundary (#1456)

Historical review boundary joining `#689` and `#1451`–`#1455` opening-loop checks into
[`opening-loop-acceptance.md#current-human-play-preparation-1456`](opening-loop-acceptance.md#current-human-play-preparation-1456)
and [physical-focus checklist](host-verification-records.md#later-physical-focus-human-checklist-1456).
`#1456` later closed as `completed` with explicit gap dispositions; broader `#438` and unreviewed
physical-device/human visual comfort remain open/**Unknown**.

## Battle Speed and selective messages (#1650)

Bounded Options → Speed two-row caller (presets 0–3 = `15/30/60 cps/instant`, preserving custom
`cps`, optional suppression of ordinary noncritical hit/coin messages while keeping EXP/growth/
items/status/story required, B rollback / A-C Apply, write-failure draft retention).
[Observation](development-verification-records.md#battle-speed-and-message-observation).

## Basic preferences agreement

Owned by `#1451`: format-1 `sf2-preferences/input.json`, draft/Apply/Cancel/Reset semantics,
read-only `--input-settings` override, atomic same-directory temp write, and refusal on read/write
error without overwriting live files. Extended by:
- **Optional Settings diagnostics (`#1709`):** `ShowDebugDiagnostics` (default Off; observed via
  `res://probes/engine_settings_diagnostics_observation.gd`).
- **Debug auto-win battles (`#1720`):** `DebugAutoVictory` (default Off; observed via
  `res://probes/engine_debug_victory_observation.gd` on `battle02-outcome-{start,party}.json`).
Current Settings categories, native focus, Audio 3-bus volume (`#2361`), Large text, Hold speed,
and `Run in background` are owned by [`host-ui.md`](../godot/host-ui.md).

## Minimal contextual hints (#1544)

High-rigor active-device hint projection in `GameInput.Hints.cs`: both keyboard and gamepad stay
active simultaneously while HUD hints reflect the most recently used family (Xbox/PS/Nintendo/
generic labels, compact first alternative, keyboard fallback when pad unbound, drift/echo guards).
Observed via `res://probes/engine_active_hints_observation.gd` (`local/issue1544` failures
preserved). Physical multi-controller replacement and ObjectDB exit warnings remain **Unknown**.

### Mappings, first use and reading limits

Exact active-family switching, pad layout detection, first-use defaults, and reading-hint bounds
retained in [`presentation.md` at `c517d819` (L781–L870)](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/c517d819934f0c42ce6d442b3777d93419f7ac07/remake/docs/godot/presentation.md#L781-L870)
and current production rules in [`input-remapping.md`](../godot/input-remapping.md).

## Grouped controls help and remapping boundary

Owned by `#1452`: grouped `ControlsHelpView` reading installed bindings after Confirm/Cancel swap,
32-event row cap (preserving `#1452` oversized-binding failure log), and read-only `--input-settings`
refusal. Superseded for live interactive remapping by [`input-remapping.md`](../godot/input-remapping.md)
(`#1774` / `#2287`).

## Menu pointer agreement

Owned by `#1408`: `MenuPointer` shared deliberate press/release matching (same button, action ID,
clipped rect, and caller boundary; drag-out/resize/focus-loss/modal-cover cancellation; right-click
Back; wheel scrolling; stationary pointer cannot steal keyboard focus).
[Observation](host-verification-records.md#menu-pointer-observation).

## Diamond focus emphasis

Owned by `#1412` (B7): short draw-offset emphasis (`-4 -> -2 -> 0`, suppressed under Reduced Flash)
on cardinal diamond buttons without shifting hit rectangles. Superseded in layout by vertical lists.
[Observation](host-verification-records.md#diamond-focus-emphasis-observation).

## Battle messages, return and Party Status

Owned by `#1398` (E2, [PR #1400](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1400)):
battle messages, “The battle has stopped” error feedback, staged battle return, and initial
read-only Party Status (later replaced by shared `MemberPageView`).
[Observation](host-verification-records.md#battle-return-and-party-status-observation).
- **Staged battle return (`#2093`) witnesses:** Controlled Battle05 Debug auto-win witness
  (texts 2323–2326 portrait mount/clear, jewel/join after-program) and controlled Battle05 BLAZE 1
  kill witness (`FieldSpin`/`FieldExit`/`FieldSettle`, knight removal, text 2332 portrait, living
  MP restore); current handoff rules stay in [`presentation.md#staged-battle-return`](../godot/presentation.md#staged-battle-return).

## Party details agreement

Owned by `#1416` (E7): grouped read-only Party details (`PartyDetailsPanel`, portrait/stats/spells/
4-slot pack/gold). Layout and native controls later superseded by [`field-and-shop.md`](../godot/field-and-shop.md)
and [`battle-ui-composition.md#shared-member-page-2154`](../godot/battle-ui-composition.md#shared-member-page-2154).
[Observation](host-verification-records.md#party-details-observation).

## Localized battle, story, and bilingual pilot presentation

Historical M1 and M2a–M2g presenter records (current localization owner:
[`localization-design.md`](../application/localization-design.md)):
- **Bilingual pilot (M1/M2a/M2b):** Noto Sans CJK SC bundled font (system fallback disabled),
  Settings Apply language refresh, `SF2_ENTRY_DISPLAY_CATALOG` for IDs 216–221.
  [Pilot](host-verification-records.md#localization-pilot).
- **Localized battle command and equipment display (M2d):** EN/`zh-CN` movement/command/target/
  equipment labels and stop recovery. [Observation](host-verification-records.md#localized-battle-commands-targets-and-status).
- **Localized battle transactions and retreat display (M2e):** Connected Battles01–07 Equip/Give/
  Discard and EGRESS/Angel Wing templates. [Observation](host-verification-records.md#localized-battle-transactions-and-retreat).
- **Localized story controls and return notices (M2f):** Reading hints, Yes/No labels, ephemeral
  return notices, English fallback notice. [Observation](host-verification-records.md#localized-story-controls-choices-and-return-notices).
- **Localized semantic battle feedback (M2g):** Action/result/drop/death/reward/growth/status
  Chinese templates. [Observation](host-verification-records.md#localized-semantic-battle-feedback).

## Battle status-card agreement

Owned by `#1397` (E1) and `#1655` (acting-card info): full-card / acting-card bounds, 96px cell
clearance, and undisclosed enemy class/level (`engine_battle_acting_status_observation.gd`; initial
engine run had 4 new-test setup failures, preserved). Later superseded in layout by compact `#1686`/
`#2079` cards and 30px/Large-text [`battle-ui-composition.md#readable-battle-status-cards`](../godot/battle-ui-composition.md#readable-battle-status-cards).
[Observation](host-verification-records.md#battle-status-card-observation).

## Authored battle and exploration presenter records

Concise provenance for early authored presenters (detailed native observations live in
[`development-verification-records.md`](development-verification-records.md)):
- **Authored battle discard (`BattleDiscardView`):** `R` / Right Stick Down Drop, Sky Orb refusal,
  `CompleteTextReveal` before ack, free return to ActionChoice.
- **Authored battle Give (`BattleGiveView`):** `G` / Left Stick Click Give, adjacent target &
  full-pack exchange, reveal before ack, Stay suffix.
- **Authored Caravan projection:** Geometric markers (`authoredDraws` readback), off-map clipping,
  no audio assets.
- **Authored battle-region scene (`BattleStoryView` / `BattleMapViewport`):** Shared `StoryState`
  dialogue/camera/tick waits in Battle mode; alias retention on conversion.
- **Authored enemy appearance (`BattleAppearanceView`):** 0.6 s spin/fade (omitted in Reduced
  Flash), 0.2 s settle, 0.7 s `ContextHint` notice (`battle.appearance`), `EntityEffect` token.

## Initial battle command focus (#1644)

Fresh entry to Battle Main selects Attack only when `BattleChoicesSnapshot` has no query failure
and offers an enabled Physical action with an enabled target; otherwise selects Stay (pinned
`SF2DISASM` `c834c652b6862bc5679fd7f69a38a7093206efc6` `ProcessBattleEntityControlPlayerInput` /
`BuildAttackRangeGrid` / `BuildTargetsArray`). Observed via
`res://probes/engine_battle_initial_focus_observation.gd` on `battle-equipment.json` and Map57
Battle01. Child Back retains manual focus; Search substitution stays separate (`#1649`).

## Unified world viewport agreement

1920×1080 (16:9) / 96px cell baseline, 5/6 scaling at 1600×900, and native world expansion on
larger clients ([observation](host-verification-records.md#unified-world-viewport-observation)).
- **Scene visibility coordinates (`#1589`):** `ScreenAt` projects inclusive area using the actual
  main-plane/actor origin (including quake displacement) when a detached source view extends beyond
  the modern camera clamp ([`display-composition-contract.md`](../godot/display-composition-contract.md),
  [`field-programs.md`](../verification/field-programs.md)).

## Battle movement, selection, inspection, Member, navigation & camera records

Historical pre-`#1686`/`#2079` and foundational battle/field records (current production layouts
live in [`battle-ui-composition.md`](../godot/battle-ui-composition.md) and
[`battle-interaction-baseline.md`](../godot/battle-interaction-baseline.md)):
- **Battle movement range agreement:** Cyan board overlay for traversable weighted budget;
  occupied cell refuses confirm ([observation](host-verification-records.md#battle-movement-range-observation)).
- **Battle selection and preview feedback (`#1617`):** Superseded by `#2079` phase composition;
  observed via `res://probes/engine_battle_selection_observation.gd` (`local/issue1617/HANDOFF.md`
  failures & 4–6 ObjectDB warnings retained).
- **Battle inspection and on-demand Map (`#1633`):** `BattleInspectionView` / `BattleOverviewView`
  (pinned `UNKNOWN_STAT_VALUE_THRESHOLD = $64`); `#1686` added hover cards, pointer blocking, edge
  scrolling, and vertical Options; pre-`#1686` driver pinned at
  [`83a5d47a`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/83a5d47adcabab295420ef15a54848529180cd2e/remake/game/probes/engine_battle_inspection_observation.gd).
- **Battle Member roster and read-only details (`#1645`):** Initial battle Member view
  (`engine_battle_member_observation.gd`; initial failure read nonexistent `ally` field; 2 ObjectDB
  warnings retained); superseded by shared [`MemberPageView` (`#2154`)](../godot/battle-ui-composition.md#shared-member-page-2154).
- **Modern UI experiment:** Earlier `#438` experiment (`src/remaster/vector_ui.py`) superseded by
  `#1616` visual language.
- **Battle directional hold and mode isolation (`#1615`):** `BattleSessionView.Navigation.cs` repeat
  on preview-step arrival / 120 ms deadline in menus & inspection vs. fresh edge in Target/Commit;
  pre-`#1686` driver pinned at
  [`83a5d47a`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/83a5d47adcabab295420ef15a54848529180cd2e/remake/game/probes/engine_battle_navigation_observation.gd).
- **Ordinary movement camera continuity (`#1607`):** Fixed reproduced ordinary-field camera/actor
  phase mismatch while keeping retired/battle-handoff/failed fields isolated.

## Entry windows, Battle Options Quit, Save/Quit windows, Field Projection & Art Acceptance

- **Entry windows and hints (`#1445` / `#1446`):** Initial Title/Witch/naming/slot layouts and
  `#1447` title lifecycle findings (`local/issue1445/run-native.ps1`, `local/issue1446/run-native.ps1`).
- **Battle Options Quit (`#1651`):** Quit confirmation from battle Options with Cancel-first
  dirty warning; Cancel unwinds Options -> cursor -> Movement.
- **Gameplay Save and Quit windows (`#1450`):** Early two-slot / UTC `SaveSlotView` layout
  (`local/issue1450/run-native.ps1`); later superseded by numbered history pages, local time, and
  in-game Load ([`host-ui.md`](../godot/host-ui.md)).
- **Field Projection & bound scene lifecycles:** Map-init foreground parallax (0/255, 128/192/256),
  bound before-battle black fade, white palette (`FullFadeWait.Color`), mosaic/shiver/loader
  facade, outcome projection lifecycle, `BattleSceneView.Bind` resource readback, and
  `ExplorationSessionView.ObserveLayoutRegion` (`engine_private_exploration_observation.gd`), plus
  initial Exploration Search and Opening Church panels.
- **Art acceptance slices (`#1667`, `#1668`, `#1669`):** Identity icons
  (`engine_identity_icons_observation.gd`), Member inventory & Give/Drop icons
  (`engine_inventory_art_observation.gd`, `engine_inventory_exchange_art_observation.gd`), and Shop/
  Options icons (`engine_shop_observation.gd`); older field subroutes pinned to `6c2d0982`;
  ObjectDB exit warnings and human visual approval remain **Unknown**.

## Held acceleration agreements (#1619 A and #1619 B/C)

- **Held exploration acceleration (`#1619 A`):** `GameInput.Acceleration.cs` /
  `ExplorationSessionView.Clock.cs` (default `Shift`, `1.5×`–`3×` Hold speed; focus/hide/pause/
  menu/failure disarm and discard debt; [recipe](../verification/field-programs.md#held-exploration-rate-1619-a)).
- **Held battle acceleration (`#1619 B/C`):** `BattleSessionView.Clock.cs` 60 Hz budget (capped
  4 opportunities/frame, unscaled text reading, pitch-1 audio, focus/pause/modal disarm;
  [observation](host-verification-records.md#held-battle-rate-1619-bc)).
