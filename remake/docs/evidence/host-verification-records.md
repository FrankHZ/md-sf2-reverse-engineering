# Host and Input Verification — Historical Observation Records

> - **Current host & input verification routes:** [`../verification/host.md`](../verification/host.md)
> - **Current development commands & Debug port:** [`../development-and-verification.md`](../development-and-verification.md) · [`../verification/debug-port.md`](../verification/debug-port.md)
> - **Pre-split verbatim source:** [`remake/docs/verification/host.md` at `c517d819`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/c517d819934f0c42ce6d442b3777d93419f7ac07/remake/docs/verification/host.md)

This page preserves historical per-slice host, input, entry, localization, and audio-lifetime
observation recipes, single-run logs, and completed failures moved out of
[`verification/host.md`](../verification/host.md) during `#2383` Phase B1. **Do not append future
unrelated tickets here**—record new slice observations in their owning feature doc or PR handoff.

## Replay Guidance vs. Historical Provenance Boundary

- **Present-day replay guidance:** When replaying an active probe today, follow the current locked
  environment in [`../development-and-verification.md#locked-net-workflow`](../development-and-verification.md#locked-net-workflow):
  load `./local/private-inputs.ps1`, force `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`, build
  `game/Sf2.Remake.Godot.csproj --configuration Debug --no-restore` from `remake/` (or
  `remake/game/Sf2.Remake.Godot.csproj` from the repository root), run first-use
  `& $env:GODOT_BIN --headless --path remake/game --editor --import --quit` on a fresh checkout,
  and keep `APPDATA`/`LOCALAPPDATA`/`TEMP`/`TMP`, logs, and JSON output in a fresh ignored
  worktree-local directory. Functional probes prohibit screenshots (only the dedicated
  [production UI preview](../../game/probes/previews/README.md) permits local ignored visual-review
  stills).
- **Historical provenance (non-uniform across slices):** Records below were captured across
  different commits, layouts, and local launchers (such as `local/issue1408/run-native.ps1`,
  `local/issue1441/inputs.ps1`, `local/issue1517/run-native.ps1`, `local/issue1518/run-native.ps1`,
  `local/issue1570/run-native.ps1`, pre-`#1686` commit `83a5d47a`, pre-vertical-menu commit
  `6c2d0982`, and windowed vs. headless runs). **Do not equate older slice commands with today's
  replay guidance or assume uniform execution across slices**—verify exact original commands and
  failures in the owning document, linked Issue/PR, or the pre-split verbatim file at
  [`c517d819`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/c517d819934f0c42ce6d442b3777d93419f7ac07/remake/docs/verification/host.md).
- **Closed disposition boundaries:** `#1456` closed as `completed` with explicit gap dispositions;
  `#1716` closed as `not_planned` by user decision (intermittent ObjectDB exit warnings / shutdown
  crash boundary remains **Unknown**, not a confirmed fix).

---

## Shared visual menu pilot (#1453)

Owned by [`#1453`](presentation-agreement-records.md#shared-visual-rules-and-finite-consumers-1453).
Extended `engine_menu_mouse_observation.gd` over `local/issue1408/battle.json` (4 long spell
names, available/unavailable MP, empty items, out-of-range targets) and `emphasis-icons` at
1920×1080 (45 s bound, <=100 MiB under `local/issue1453`): confirmed `ffe19a`/`f4f5fc`/`8e9bab`
colors, `›` selection marker, 30px rows, 288×224 diamond icons at 4×, and no mutation on refused
Confirm.

### Finite consumer migration

Stage 2 (`local/issue1453/stage2`): verified New Game button style, Party/Prepare/Church muted
unavailable rows, `battle-give.json` (`hudPanel` reading geometry + long weapon-name wrap),
`battle-discard.json`, `battle-equipment.json`, and controlled Battle02 Egress Retreat text.
Earlier build/input-admission failures remained in the local handoff; `#1447` and `#1463` were
separate.

## Menu pointer observation

Owned by [`#1408`](presentation-agreement-records.md#menu-pointer-agreement).
Probe: `res://probes/engine_menu_mouse_observation.gd` (`local/issue1408/prepare-inputs.py` &
`run-native.ps1`, 75 s deadline; `keyboard-pointer.json` removing interfering movement axes while
retaining Drop axis). Covered `battle`, `physical`, `heal`, windowed `focus-battle`, `authored`,
`authored-clicks`, windowed `authored-focus`, and headless `private-no`/`private-yes` (Map3 Zone8
question on `world-route-13.json` + `battle01-player-ready.json`, ~47 s, 6 ObjectDB exit warnings).
- **Preserved failures (`local/issue1408`):** CS0266 notification constants; `pilot-01` hover
  failure (**Unknown**); `battle-01` external `Axis0=-0.51` and `battle-window-06` `Button1`
  interference (**Unavailable**); `battle-headless-02/-03` inadmissible 9-entry spellbook; `-04`
  clipped row click; `-05` stale container geometry; `-07` rejected Drop-axis preset;
  `authored-headless-01/-02` instant-text/missing `close-text`; `heal-resource-headless-01`
  baseline-shape error and 75 s timeout.

## Diamond focus emphasis observation

Owned by [`#1412`](presentation-agreement-records.md#diamond-focus-emphasis).
Extended `engine_menu_mouse_observation.gd` (`local/issue1412/run-native.ps1`, ~91 KiB/run):
windowed `emphasis` (2,732 ms, `-4->-2->0` draw offset), `emphasis-reduced` (2,089 ms, offset 0),
headless `battle` (4,815 ms), and `emphasis-icons` (4,633 ms, transferred `#689` `original-icons-02`
150,016-byte scene, 8 verified 24×24 RGBA8 digests, `mainmenutiles.bin` at `c834c652`). Preserved
initial input-selection failure (`icon-input-check.json`, `icon-preparation-check.json`: missing
`command-menu.*` and absent local H1 listing while ROM verifier passed).

## Audio resource lifetime — historical runs (#1410 & #1570)

Active probe commands live in [`../verification/host.md#audio-resource-lifetime-observation`](../verification/host.md#audio-resource-lifetime-observation).
Retained upstream attribution and historical run evidence (`Godot 4.7.2.stable.mono.official.ed1daf0bf`,
upstream [`ed1daf0bf`](https://github.com/godotengine/godot/blob/ed1daf0bf001b61586d9930840f2f1394092c079/servers/audio/audio_server.cpp)):
- **Confirmed upstream teardown behavior:** `AudioServer::stop_playback_stream` schedules deferred
  deletion via mixer + main-thread cleanup; shutdown stops drivers/clears buses without draining
  pending entries (`SafeList::maybe_cleanup`), explaining retained `AudioStreamWAV`/
  `AudioStreamPlaybackWAV` pairs (`refcount 1`) when exit outruns deferred deletion.
- **Confirmed diagnostic defect (`#1410`):** C# `GodotObject.IsInstanceIdValid` calls
  `InstanceFromId` and can recreate a managed `RefCounted` wrapper during pending native deletion;
  GDScript `is_instance_id_valid` avoids that observer-created reference.
- **`#1410` completed observations (`local/issue1410`):** menu-pointer Dummy (46,556 ms, 6 leaked
  instances) vs. WASAPI (46,625 ms, 0 warnings); backend `active`/`stop-quit` Dummy (2 leaked
  instances each); backend `runtime` & `SessionAudio` Dummy/WASAPI (4 cycles, 16 completions, 54
  released IDs, 0 exit warnings); manual Main window close WASAPI (timing-dependent 0 or 2
  instances). Preserved failures: `Playing == false` vs. `Finished`, C# polling disposal failures,
  nullable build error, console-target close attempts, and `..` shader-cache path error.
- **`#1570` six serial runs on `626eb627` (`local/issue1570/`, <0.25 MiB total):** `scene-01`
  (1,550 ms, 2 leaked last-restored areaB WAV/playback), `backend-stop-01` (247 ms, 2 leaked),
  `backend-runtime-01` (1,363 ms, 0 stderr), `session-01` (2,562 ms, 54 released IDs, 0 stderr),
  `scene-drain-01` (896 ms, all 16 IDs invalid, 0 stderr), `scene-immediate-final` (803 ms, same
  terminal pair). Native exit/crash attribution beyond these runs remains **Unknown** (`#1716`).

## Unified world viewport observation

Owned by [`#1386`/`#1389`](presentation-agreement-records.md#unified-world-viewport-agreement).
Probe: `res://probes/engine_world_viewport_observation.gd` over static-room, `battle01-to-battle02-start.json`,
and `engine-battle02-egress-start.json`. Verified 96px/4× baseline, 1600×900 5/6 scaling, and
larger-client native expansion; static-room runs retained 2-ObjectDB exit warnings; `#1386`
warning and `#1389` focus-release Unknown remained intact.

## Window boundary design observation (#1455)

Stage 1 design evidence at `c58d41ec` (`local/issue1455/run-native.ps1`): caught two baseline
default-binding containment failures (`PartyHint` x=2503, `PrepareHint` x=2208 at 1920×1080),
later fixed by wrapping compact hints. Stage 2 (`local/issue1455/stage2/run-native.ps1`): verified
1600×900 floor, recovery shell, Restore/Fullscreen/Quit, and modal preservation; exposed and fixed
a recovery container minimum-height failure (`availability-01/02` FAIL retained, `03` PASS).
Two-ObjectDB exit warnings remained **Unknown**.

### Later physical-focus human checklist (#1456)

Historical manual checklist reusing `#1451`/`#1455` secondary-window focus transfer, pad release
outside focused OS window (**Unknown**), and 1080p/DPI readability review. `#1456` subsequently
closed as `completed` with explicit gap dispositions; unverified hardware/OS combinations remain
**Unknown**.

## Shared story dialogue observation

Owned by [`#1393`](../godot/presentation.md#shared-story-dialogue-agreement).
Probe: `res://probes/engine_story_dialogue_observation.gd` over authored `control.json`,
`overflow.json`, `failure.json`, `harbor-arrival.json`, `jaro-conversion.json`, and private Zone8
portrait runs (<=60 s, <5 MiB/report). Verified reveal/all/instant, subject-aware top/bottom
placement, reading pages, choices, and `unavailable-dialogue-service` failure display. Private
runs retained 2-ObjectDB exit warnings (**Unknown**).

### Complete portrait raster observation

Owned by [`#1414`](../godot/presentation.md#shared-story-dialogue-agreement). Extended
`engine_story_dialogue_observation.gd` against `issue1414-world.json` and `expected.json` to
verify 48×64 source portraits mounted at 192×256 (fixing the earlier 48×56 crop that clipped Sarah
1, Chester 2, and Astral 40 bottom 8 rows). Retained 4 initial private-admission failures in
`local/issue1414` and 2/4-ObjectDB shutdown warnings.

## Party details observation

Owned by [`#1416`](presentation-agreement-records.md#party-details-agreement).
Probe: `res://probes/engine_party_details_observation.gd` (`local/issue1416/run-native.ps1`).
Engine check passed 1,651 / 31 private skips / 0 fail; 4 query-only correction tests passed with
prior failure preserved. Private runs retained 2-ObjectDB exit warnings.

## Battle return and Party Status observation

Owned by [`#1398`](presentation-agreement-records.md#battle-messages-return-and-party-status).
Probe: `res://probes/engine_battle_return_status_observation.gd` (`local/issue1398/run-native.ps1`
on `stone-court.json`, `leader-cleanup.json`, `battle-failure`, `startup-failed`, `private-heal-01`).
Final runs ~6 s / <1 MB each; preserved `defeat-01` 75 s fixture failure and `private-heal-01`
2-ObjectDB exit warning.

## Battle status-card observation

Historical pre-`#1686` E1 evidence pinned at
[`83a5d47a`](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/83a5d47adcabab295420ef15a54848529180cd2e).
Probe: `res://probes/engine_battle_status_observation.gd` over `stone-court.json`, `heal.json`,
`long.json`, `aura-healing.json`, `prism-laser.json`, and `battle02-outcome-party.json`.

### Independent E1 acceptance

Main-gate independently accepted E1 at `03f1e952` (`local/issue1397/main-gate-native-summary.json`),
preserving `local/issue1397` initial float/string expectation, unsupported action, and window
observer failures plus `#689`/`#1386`/`#1389`/`#1393`/`#1395` focus/release/ObjectDB Unknowns.

## Logical Input and Accessibility (ADR 0010 9A)

`GameRoot` loads one `InputSettings`/`GameInput` owner before session start, installing mapped
keyboard/pad actions, Confirm/Cancel swap, reduced flash, and instant/adjustable text.

### Diamond menu observation

First `#438` production iteration (`res://probes/engine_diamond_ui_observation.gd` on
`practice-yard.json`, `stone-court.json`, `battle01-to-battle02-start.json`, and missing-raster
`command-menu-resource-required` check). Later superseded by vertical battle Main (`#2090`).

### Native 9A observation

Probe: `res://probes/engine_input_accessibility_observation.gd` + `engine_battle_observation.gd`
(`EXPECT_FAILURE=invalid-input-settings`). Observed default/remapped/swapped keyboard & pad
events, reduced flash, adjustable/instant text, and continuous private return.

## Battle Movement Range Observation

Historical pre-`#1686` evidence pinned at `83a5d47a`. Probe:
`res://probes/engine_movement_range_observation.gd` on `practice-yard.json`, `corridor.json`,
`automatic.json`, `progression-outcome-victory.json`, and `#1047` world (engine 1,642 pass / 31
private skips / 0 fail). Retained `local/issue1395` failures (`movement-tests-01/02`,
`main-gate-corridor-01` Cancel-restoration failure) and 2-ObjectDB private shutdown warning.

## Title, Witch, New Game, Save/Continue, Preparation, Feedback & Church Observations

Historical opening-loop verification records (consolidated under
[`opening-loop-acceptance.md`](opening-loop-acceptance.md); current entry/save rules live in
[`opening-session-lifecycle.md`](../application/opening-session-lifecycle.md) and
[`battle-save-and-continue.md`](../application/battle-save-and-continue.md)):

- **Title and Witch entry observation (`#1441`):** `local/issue1441/run-native.ps1` / `entry.gd`
  (Title -> Witch greeting/motion/menu, replacement default Cancel, failed content admission).
- **Entry and Continue failure diagnostics:** `res://probes/host_ui_observation.gd` covering
  `entry-missing`, `entry-json`, `entry-shape`, `entry-image`, `entry-playback`, and
  `restore-fault`; headless ObjectDB warnings **Unknown**.
- **Title lifecycle investigation (`#1447`):** `local/issue1447/run-native.ps1` found no confirmed
  startup playback defect while retaining original fade/scroll timing Unknowns.
- **Witch slot, naming and initial save (`#1443`):** 7-char ASCII naming, slot selection,
  prepublication write failure/retry, `.bak` byte equality; preserved 6 initial engine equality
  failures (`NameProjectionProbe.cs` for authored names without member-name metadata).
- **Opening New Game observation (`#1420`):** `local/issue1420/newgame.gd` / `entry-controls.gd`
  (fresh Bowie-only New Game admission; driver failures separated from product failures).
- **Opening Save and Continue (`OpeningSaveTests`/`OpeningRestoreTests`):** Legacy Map3/Battle01
  slot anchors (`sf2-opening/slot1.json`, `slot2.json`); engine/storage controls recovered from
  initial 3 pass / 6 downstream fail to 9 pass / 0 fail after fixture/input correction.
- **Opening field preparation (`#1422`):** `local/issue1422/run-native.ps1` / `field-native.gd` /
  `compare-native.py` (Equip/Give/Use/Magic/Drop on carried party; preserved 1,692 pass / 20 fail /
  1 skip aggregate and 9 controlled-start full-fade-state failures).
- **Opening Church services (`#1424`):** `local/issue1424/run-native.ps1` / `church-native.gd`
  (ordered Raise/Cure, exact/insufficient funds, battle defeat -> Raise -> Save -> cold Continue).

### Finite gameplay feedback observation (#1454)

`local/issue1454/run-native.ps1` verified Church/Prepare/battle refusal wording and preserved the
`pilot-battle-01` string failure-code mismatch.

## Localization Observations (M1 and M2a–M2g)

Historical native verification slices for [`localization-design.md`](../application/localization-design.md):

### Localization pilot

M1 `remake/game/probes/localization_observation.gd` on `localization-pilot.json`,
`localization-pilot.zh-CN.json`, `healing-rule-demo.json`, plus failure cases (`ui-fallback`,
`required-ui`, `required-font`, `write-failure`, `read-only`); M2a (`search-full`,
`search-invalid`), M2b (`#1474`, `local/issue1474/run-native.ps1`), `#1486` Witch-entry pilot
(`local/issue1486/run-native.ps1`, 2-ObjectDB exit warning, 2 initial caller-assumption failures),
and M2c (`localization-pilot.json` callback/custody/redraw).

### Localized battle commands targets and status

M2d (`local/issue1478/run-native.ps1`, pre-`#1686` layout pinned at `83a5d47a`, `startup-zh`
missing-map recovery).

### Localized battle transactions and retreat

M2e (`local/issue1480/run-native.ps1`, `battle-give`/`discard`/`egress`/`angel-wing`; 2-ObjectDB
exit warning on Chinese Wing).

### Localized story controls, choices and return notices

M2f (`local/issue1481/run-native.ps1`, `engine_story_dialogue_observation.gd` on `control.json`/
`overflow.json`/`jaro-conversion.json`).

### Localized semantic battle feedback

M2g (`local/issue1483/run-native.ps1`, poison/action/reward Chinese templates; 8-ObjectDB exit
warning; initial stale-field pilot failure retained).

## Display layer, System Menu, Church & Exploration Menu Observations

- **Display layer boundary observation (`#1517`):** `local/issue1517/run-native.ps1` (`private`
  Battle01 HEAL overlap fix, `physical`/`aura`, `battleStory`, `story`, `field`, `return` EGRESS).
  Retained initial `SceneUi` `_ExitTree` premature-disposal failure, wrong return-world party,
  instant-vs-normal reading mismatch, 6/4 ObjectDB warnings, and `#1491` 1,801 PASS / 6 FAIL / 1
  SKIP.

### System menu observation

`#1518` (`local/issue1518/run-native.ps1`: `field`, `physical`, `product`, `story`/`battleStory`,
`prefs`, `bindings-*` with F10/RightX+ fallback and 1280×720 recovery). Fixed uninitialized
window-signal disconnect on invalid settings; 2-ObjectDB warnings retained.

### Church and shared Save calibration

`#1519` (`local/issue1519/run-native.ps1`: `field`, pause boundary fixing stuck mouse release,
`product`, `storage` lock-obstacle failure, `continue`, `raise`/`insufficient`/`cure`). Fixed
unsupported `▸` -> `>` glyph; 2/4-ObjectDB warnings retained.

### Church diamond observation

`#1587` (`res://probes/engine_church_diamond_observation.gd`: `public`, `private`, `low`, `bad-png`
`church-menu-resource-invalid`, `real` Map3 priest seam; <2 s/run; 8-ObjectDB warnings on real
seam).

### Exploration gameplay menu observation

`#1588` (`res://probes/engine_field_menu_observation.gd`: `public`, `remap`, `swapped`,
`transaction`/`shortcut` Drop equality, `real`, `bad-png`; fixed neutral-release reset below modal
early return; 2-ObjectDB warnings on private seam).

## Legacy battle startup observer (superseded)

Historical early-host startup checks used `res://probes/engine_battle_observation.gd`
(`SF2_OBSERVATION_CASE=startup`, `SF2_OBSERVATION_EXPECT_ORIGIN`, and
`SF2_OBSERVATION_EXPECT_FAILURE` for `unknown-startup-option`, `duplicate-startup-option`,
`conflicting-startup-options`, `missing-startup-path`, and `invalid-input-settings`). Both paths
are superseded under current `GameRoot` and `WindowSupportHost`:

- **Positive startup path (superseded viewport premise):** `engine_battle_observation.gd`
  unconditionally calls `_resize(Vector2i(960, 540))` (line 47) and asserts
  `initial.viewport.width == 960 and initial.viewport.height == 540` (line 54) before entering the
  `startup` branch. Current `project.godot` selects a 1920×1080 `CanvasItems` canvas,
  `WindowSupportHost.ApplyWindowCanvas` retains that canvas below design size,
  `RefreshWindowSupport` opens `WindowRecoveryView` below 1600×900, and `BattleSessionView`
  exposes `GetViewportRect()` (line 619) rather than physical `Window.Size`.
- **Negative startup path (superseded host error surface):** `engine_battle_observation.gd` checks
  `host.get_node_or_null("BattleSessionView")` (line 48) and exits on `null` before inspecting
  `initial.failure`, whereas current `GameRoot.Fail(...)` (`GameRoot.cs:510-515`) displays typed
  startup `ContentError` failures on `SessionEntryView` under `HostUi` without creating
  `BattleSessionView`.
- **Current startup verification route:** Use supported-size `debug_dev.py` + `debug_client.py`
  and direct `GameRoot` CLI rejection checks in
  [`../verification/host.md#ordinary-host-startup`](../verification/host.md#ordinary-host-startup).

## Battle system Settings — historical pre-`#2287` records

Historical `#2017` and `#2191` battle Settings evidence captured with
`res://probes/settings_battle_system_observation.gd` on `stone-court.json` (`issue2017-*`
namespace) **before** `#2287` made `Menu` act as hierarchical `Cancel` inside battle `Target` and
`Inspection`:

- **`transaction` (historical `Target -> Menu` path):** Selected a second attack target, opened
  shared Settings & Help via a single `menu` tap, verified Cancel draft preservation and Apply of
  language, text, flash, graphics, guidance, diagnostics, and Confirm swap (`Enter -> F5`),
  verifying unchanged paused battle state, disk preferences, and relocalized action message.
- **`native-root` (historical `Target -> Menu` path):** Seeded swapped D-pad Up/Down bindings,
  verified keyboard + installed pad focus, `Tab` details read, GUI click/drag-out/resize/focus-loss
  draft preservation, and retired Enter vs. fresh F5 across Apply.
- **`restart` (historical `Inspection Options -> Menu` path):** Cold process in the same namespace
  reloading edited preferences, opening shared Settings from Inspection `Options`, and verifying
  Battle Speed Cancel/Apply return to the same `Options` row.
- **Current boundary:** Because `#2287` routes `Menu` as `Cancel` whenever `BattleSessionView.MenuBack`
  is `true` (outside `Movement`), these three observer flows are superseded and **not** active
  present-day replay recipes. Present-day checks live in
  [`../verification/host.md#battle-system-settings-observation`](../verification/host.md#battle-system-settings-observation)
  (`Movement`-origin `large-text`, `large-text-restart`, `auto-win`, `layout-error`),
  [`../godot/input-remapping.md#bounded-ordinary-input-observation`](../godot/input-remapping.md#bounded-ordinary-input-observation)
  (`system_menu_input_observation.gd`), and
  [`../godot/input-remapping.md#reproduce-the-installed-controls`](../godot/input-remapping.md#reproduce-the-installed-controls)
  (`settings_remap_observation.gd` / `settings_binding_edges_observation.gd`).

## Held battle rate (#1619 B/C)

Probe: `res://probes/engine_battle_rate_observation.gd` (39 serial pilot launches including
failures, 45 s deadline, <100 KiB/report, <2 MiB total). Cases: `heal` (`healing-rule-demo.json`,
1× vs 1.5× at 30/60/120 fps matching all 208 mandatory HEAL ops, HP 30->40, MP 8->5, EXP 10, seeds
`247534132`/`3203334210`), `movement` & `reading` (`stone-court.json`, 212 ms vs 143 ms segment,
unscaled 15 cps reading), `appearance` (`hidden-spawns.json`), `story` (`jaro-conversion.json`
+60-tick wait: 1,000 ms vs 665 ms), and `private-egress` (Map3 -> Battle02 -> EGRESS -> Map3,
pitch-1 retreat cue 300 ms vs 335 ms). Retained failed pilot attempts (awaited HEAL on
RewardMessage, `encounter-selection-limit`, `numeric-range`, reading retired/null views, blocked
Map3 starts) and ObjectDB exit warnings (**Unknown**).
