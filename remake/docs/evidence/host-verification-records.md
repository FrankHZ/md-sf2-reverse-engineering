# Host and Input Verification — Historical Observation Records

> - **Current host & input verification routes:** [`../verification/host.md`](../verification/host.md)
> - **Current development commands & Debug port:** [`../development-and-verification.md`](../development-and-verification.md) · [`../verification/debug-port.md`](../verification/debug-port.md)
> - **Pre-split verbatim source:** [`remake/docs/verification/host.md` at `c517d819`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/c517d819934f0c42ce6d442b3777d93419f7ac07/remake/docs/verification/host.md)

This page preserves historical per-slice host, input, entry, localization, and audio-lifetime
observation recipes, single-run logs, and completed failures moved out of
[`verification/host.md`](../verification/host.md) during `#2383` Phase B1, and the system-family records moved from the UI specification
and verification route by the #2556 pilot.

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

## Map36 ordinary Quit (#2577)

[Current reproduction and budget](../verification/host.md#map36-ordinary-quit-investigation-2577).
**Confirmed independent disposition:** main-gate accepted the bounded 2026-12-01 audit after
checking 647 copied build inputs, the five documented import-sidecar newline changes, actual
DLL/runtime identities, both native exits, cold Continue/first-step/Quit stages, the synthetic
11-check result and source/disposable slot equality. The two current-source routes supply the
specific final-adapter ordinary Quit observations missing from #2579. Main-gate accepts that
bounded content implementation; the original intermittent shutdown defect no longer blocks it.
The oversized receipt remains an actual resource-gate failure, without retrospective relaxation;
it does not invalidate the separately corroborated process and slot observations.
[Independent review and decision](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2581).
The bounded content implementation subsequently entered accepted main as #2579 squash commit
`b8bb31b5c61686ee4bc68e60c3cc13bfe33dd110`. Formal media selection remains separate.

**Unknown:** the wrapper and allocating owner behind the original access violation. No production
correction is proposed and no fix or general shutdown safety is claimed. The old #1716 remains
closed `not_planned`; [#2577](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577)
remains OPEN. No further native run is warranted by the current hypothesis.

### Retained failure and construction boundary

**Confirmed:** the original #2573 `map36-cold/process.json` reports Windows exit `3221225477`
(`0xC0000005`), 4.27 seconds and sampled peak working set 1,422,991,360 bytes. Its complete stderr
contains `Fatal error`, then `godotsharp_internal_object_get_associated_gchandle`,
`GodotObject.Dispose(Boolean)`, `GodotObject.Finalize()` and `GC.RunFinalizers()`. The 11-check
receipt was written before the last Confirm. It proves its gameplay assertions, not successful
process termination. The other five fresh/cold processes exiting zero do not establish a failure
rate or explain this crash. Original records and all eleven #2573 executions remain unchanged.

The retained four DLLs identify `1.0.0+6bbd877ea7a34e698828e9314e47f1e6f3cecaeb`; the adapter's
MVID is `8c77f01c-7855-4474-9b0e-009ba42df932`. They are not the final #2579 adapter. The producer,
Domain/Application/Content source boundary is unchanged at the frozen stack, but accepted #2575
changed adapter layout, pointer handling and GameRoot signal subscription/release. In particular,
the final adapter disconnects the added viewport/window size, DPI and focus handlers in
`GameRoot._ExitTree`. These source differences prevent reclassifying the old execution as a
final-head host check. They do not show that #2575 fixed the access violation.
[Independent dependency review](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2579#pullrequestreview-6138080911).

### Static ownership inspection

- **Confirmed:** the original `native.gd` matches its retained `native-build/native.gd` bytes.
  Its inherited `host_ui_observation.gd.edge` allocates GDScript `InputEventKey` objects and
  dispatches them through `Input.parse_input_event`; the adapter receives those callbacks through
  Godot's managed wrapper machinery. Its attach handler also creates an `OpeningStartupControl`
  node, reads `CaptureSettledField`, and queues that reader for deletion. The capture reads the
  managed session and serializes the snapshot; it does not use `InstanceFromId`, playback-object
  lookup or the previously defective C# instance-ID validity observer. The common edge and cold
  helpers are unchanged by #2575; changes in the inherited host script concern other preview cases.
- **Confirmed:** ordinary System Quit selects `QuitFromMenu` / `RequestQuit`, presents Cancel
  and Quit, then reaches `QuitGame` / `SceneTree.Quit` outside preview mode. It does not publish
  a save. `GameRoot._ExitTree` closes the debug endpoint, disposes preparation, releases opening,
  disconnects window/input signals and disposes session/prepared audio. The debug worker exchanges
  strings, cancels pending I/O/replies and joins on disposal without waiting on scene work.
- **Confirmed:** `ExplorationSessionView._ExitTree` detaches observation, clears input/pacing,
  disconnects signals and disposes presentation textures/palette/map resources. Entry exit clears
  its backdrop reference and disposes its assets. `SessionAudio.Dispose` is guarded, disconnects
  completion callbacks, removes sound voices, stops players, clears/disposes their streams and
  queues their nodes for deletion. Existing audio observations establish deferred native playback
  deletion, not an identified access-violation object. There is no new evidence to replace that
  mechanism with GC, an arbitrary delay or suppressed cleanup.
- **Unknown:** the crashing wrapper type, allocation site and relationship to observer-created
  input wrappers, application resources or native binding teardown. The earlier #1882 InputEventKey
  empty-owner assertion was `0xC000001D`; #1883's asset-free reduction and #2402's input-template
  ownership correction did not close the intermittent `0xC0000005`. This inspection did not
  establish a concrete double-release/use-after-release defect in the named product paths.
  It is not an exhaustive lifetime proof for all Godot objects.

Source owners: [debug endpoint](../../game/src/Observation/DebugPort.cs),
[ordinary Quit](../../game/src/Entry/OpeningPersistenceHost.cs),
[host exit](../../game/src/GameRoot.cs), [field exit](../../game/src/Exploration/ExplorationSessionView.cs),
[audio release](../../game/src/Audio/SessionAudio.cs),
[prior input investigation](../verification/map3-commission-save.md#ordinary-quit-and-input-binding-ownership)
and [audio boundary](../godot/audio.md#resource-lifetime-and-shutdown).

### Two current-stack native observations

**Confirmed:** the isolated source tree copied 22,660,327 bytes of tracked adapter, production
projects and build configuration from `aaabfe5a16139567b3fac090466627744fd8b136`; direct comparison
recorded all source bytes equal before building. Locked restore and Debug build passed with zero
warnings/errors. One necessary first-use resource import and one parse-only check passed with
empty stderr. No package locks or tracked sources were changed. All four new DLLs report
`1.0.0+aaabfe5a16139567b3fac090466627744fd8b136`:

| Assembly | MVID |
| --- | --- |
| Application | `f5986d0e-6798-4d3d-b06d-52bf6393b292` |
| Content | `88bae806-de90-4c8f-b845-222221b2766d` |
| Domain | `4044a7ab-5fcd-4d7f-870b-5de0708b5ce4` |
| Godot adapter | `8c326dcc-f08f-47eb-a88e-0a6b14067dba` |

Post-import comparison found only CRLF-to-LF normalization in the isolated copies of four
battle-status PNG `.import` sidecars and the localization font `.import` sidecar; their normalized
contents match. All other copied tracked bytes, including executable source, remain equal. The
checkout originals were not modified. A first strict byte-equality output check rejected these
five line-ending changes; the follow-up classified the actual differences rather than rebuilding.

Both serial game processes used the registered native `Godot_v4.7.2-stable_mono_win64.exe`
(the console executable was used for import/parse), Godot
`4.7.2.stable.mono.official.ed1daf0bf`, OpenGL Compatibility, a hidden Windows desktop, 1920×1080
and Dummy audio. The existing `debug_desktop.run_background` collected the actual native process
exit. `hello` independently returned each PID and the above adapter MVID; the OS process-image
query matched the selected native executable. The assigned port was 42577.

Each process received its own single copy of the actual Map36 Church Save `slot3.json`
(63,062 bytes, v6, `egressMap=map-36`), English/run-in-background preferences and separate save
namespace. Both used the original four-role pairing, with only gameplay/catalog redirected to
the frozen #2573 candidate. No media tree was copied. The origin slot and both run-local copies
were byte-equal before and after execution. The original save records were read only.

| Case | Route and observer difference | Native result |
| --- | --- | --- |
| `semantic`, PID 3888 | Ordinary Main, no `--script`, no synthetic key driver or attach reader. Existing semantic endpoint: Opening Skip, Title, Witch greeting skip, Continue texts 225/226/224, slot 3, Map36 `(40,5)` → `(40,6)`, System Quit row 4, dialog Cancel row 0 → Quit row 1. Field/presentation had no reported error. | Exit 0; 4.739 s; sampled peak 1,523,712,000 bytes. Complete stderr contains one warning of two ObjectDB instances leaked at exit; their types in this run are **Unknown**. |
| `synthetic`, PID 26376 | Same build/content/slot, original `native.gd` cold branch with synthetic keys and attach reader. Only the copied diagnostic timer changed from 175 to 85 seconds to respect this ticket's bound. `hello` read identity but supplied no control input. All 11 original checks passed, including exact attach visit/party/registers and first movement. | Exit 0; 4.622 s; sampled peak 1,393,147,904 bytes; complete stderr empty. |

Neither process was forcibly terminated. The first route's pre-Quit receipt and the second's
11-check receipt were assessed separately from their process results. There was no new product
failure or driver error. Total native game time was 9.361 seconds; two of three authorized starts
were used. The unused third start was not consumed for repetition without a new discriminating
hypothesis. No old-binary run, direct-seed bypass, screenshot, dump, debugger, H3, full suite or
save/navigation replay was performed. No new tracked test was added for the observer.

**Confirmed execution limit failure:** the semantic driver retained full state in its stage
records, producing a 3,027,772-byte `receipt.json`, above the authorized 1 MiB per-receipt bound.
The original oversized file is retained unchanged; a separate compact review summary does not
erase this violation. The external run's total remained below 16 MiB. This was found during output
audit and reported to main-gate; no further game start was made. Budget compliance is therefore
not a passed gate, despite the successful process outcomes. Future reproduction must project
only the required fields and enforce the receipt size before writing each checkpoint.
Main-gate requested retention of the original and a review derivative no larger than 64 KiB;
`semantic/receipt-summary.json` is 6,971 bytes and includes only the necessary phases, process
result, input/build identity and historical-run distinction. It does not replace the original.

**Unknown:** these two non-reproductions cannot attribute the old crash to either observer or
product, rule out a race, certify general shutdown safety or prove that an adapter change fixed
it. The different ObjectDB warning results likewise do not identify the crash. The new samples
support only the named current-stack routes. Main-gate's independent disposition above supersedes
the pending-content HOLD; it does not close the intermittent defect or convert the receipt resource
failure into a pass. The shared stack itself is not independent review of its own content.

### Reproduction artifacts and handoff

The worker's `local/issue2577-shutdown` retains `prepare.py`, `run.py`, the copied `native.gd`,
source equality inventory, old/new assembly identities, locked-build/import/parse logs and isolated
build/dependencies. Its operator run of the same name retains separate `semantic` and `synthetic`
directories with `launch.json`, `receipt.json`, `process.json`, stdout/stderr and disposable slots;
the synthetic directory also retains `observer.json`. These private artifacts are not public
fixtures. The tracked current route supplies the protocol and bounded acceptance independently
of a chat summary. Both native PIDs ended and the assigned port had no listener at completion.
The worker retains no active process or service. Main-gate is the named review consumer for these
artifacts; they remain retained pending its minimal-evidence retention and cleanup decision.
The worker releases
its own read dependency on the older #2573 evidence at handoff; main-gate's existing hold remains
and no old evidence is deleted or released on its behalf.

Accepted main advanced to `fcdd568ced23a92509cc828b360b079349a896dc` during the audit. Its six
#2580 documentation changes do not touch these two owners, executable source or native inputs.
The initial audit handoff integrated them without dropping the frozen #2579 dependency. The two native
samples still describe the exact recorded `aaabfe5a` build; there was no rebuild or claim of a
new-head execution for this documentation advance. Initial local scope checks covered the two owned
additions, preserved existing text/anchors, relative links, private boundary and the clean-head
planner against the stack base. At that handoff, the PR's overall main diff included the unmerged
#2579 implementation; those dependency changes were not this audit's independent change or approval.
The final audit topic is based on accepted `b8bb31b5` and contains only the two host documentation
owners. Its production source is unchanged from the recorded `aaabfe5a` build; the accepted merge's
additional content-acceptance prose does not create a new execution identity. Final verification
uses direct document/scope checks and the committed planner, with no rebuild or native rerun.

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

### Earlier entry observers

For current Main and F1 boundaries see [Ordinary Opening, Title and Witch](../verification/host.md#ordinary-opening-title-and-witch)
and [New Game name and final Start](../verification/host.md#new-game-name-and-final-start).

- [Entry UI driver at `83a5d47a`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/83a5d47adcabab295420ef15a54848529180cd2e/remake/game/probes/entry_ui_observation.gd)
  expected Title immediately after mounting Main and used `issue1606-*`. Its
  `SF2_ENTRY_UI_CHOICE` branch staged Map3 independently from `SF2_ENTRY_UI_START`. The EN/zh-CN
  dimensions, invalid-name and storage witnesses, and ObjectDB warnings remain in the
  [#1606 record](presentation-agreement-records.md#production-entry-and-field-dialogue-1606).
- [Confirmation driver at `a18aee04`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/a18aee0402874864fd61feb24c639d907141600e/remake/game/probes/entry_confirmation_observation.gd)
  used a pre-opening, pre-Menu-remapping Title/replacement route. Its active Quit case used
  F10. The detached-read and synchronous mount timings, swallowed Quit failure and observation
  limits remain in the [#1605 record](presentation-agreement-records.md#entry-confirmation-observation).
- The legacy `host_ui_observation.gd` cases `entry-missing`, `entry-json`, `entry-shape`,
  `entry-image`, `entry-playback` and `restore-fault` belong to the diagnostic record above.
  The [current reading cases](../verification/host.md#entry-and-host-reading-size-cases) are the
  ordinary startup probes for this family.

### Entry copy observation (#1789)

**Confirmed, bounded.** The earlier production copy run at 1920×1080 used English and
Simplified Chinese, instant text, and the default keyboard bindings. It covered the focused
New Game difficulty caption, English fallback and the diagnostics-enabled reason, the blank-name
default, overlength refusal, long slot scrolling and final Start's named consequences and safe
Back. Its observations used mounted controls and state. Human reading comfort, physical
controller use, cross-resolution coverage and storage-fault injection were outside this run. The
aggregate result, fixture failures and retained exit warnings are in [PR #1794](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1794).

[Historical `player_copy_observation.gd`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/5adfd1b1f49fe172db524e4fee4efb595424d277/remake/game/probes/player_copy_observation.gd)
used `SF2_COPY_OUTPUT`, an `issue1789-*` namespace, `SF2_COPY_LANG` matching the read-only
settings and `SF2_COPY_CASE` set to `entry`, `entry-long`, `entry-fallback` or `entry-debug`.
The long case varied the Chinese slot prompt before launch. Fallback and debug used a
missing entry catalog with diagnostics Off and On respectively. The driver assumes a direct
Title mount and earlier entry defaults. For the installed selection use the
[current ordinary entry and naming methods](../verification/host.md#ordinary-opening-title-and-witch).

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

## System, Settings and numbered-save records

The [functional pages](../godot/host-ui.md) describe the current player contract.
The [verification owner](../verification/host.md#choose-verification-by-changed-host-behavior)
holds current methods. The results below retain the observed versions and scope. The
[pilot base](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/7e1a5d2753eb792f0ec88bc0ceb963095fc9de88/remake/docs/godot/host-ui.md)
records the earlier combined form.

### Entry and host reading sizes (#2457)

[PR #2554](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2554) merged as [tracked snapshot at ca9ae116](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/ca9ae11663ee17cb3ac6c93477aebbbf7f638ba6/remake/docs/godot/host-ui.md).

Historical case counts from #2554 were 26 passing English entry checks, 41 passing Chinese
slot/entry checks and 15 passing cold-start checks. The System case retained 83 passes
and two failed expectations. Four processes reported the known two-instance ObjectDB
exit warning. Debug/Release build and GDScript check-only results are in that PR.

**Confirmed, bounded native.** English New Game published a disposable slot. Simplified
Chinese named the existing slot and showed its overwrite consequence, then exposed the
protected write and damaged Continue details without changing either file. The malformed
opening selection showed the diagnostic at 36 and allowed entry to Settings with the saved
On preference. The System receipt records the disabled Save reason at 36, 36-unit menu
actions, 29-unit Help gestures, Help Next pointer picking, Back to its launching row and
keyboard capture through Review. Cancel preserved the preferences byte for byte. Held Apply
published one draft and returned to System. Off yielded 30 on the System action and the
remounted Settings read Off. Apply On and the next cold launch read On. Recovery and Quit
preserved Settings focus on return.

| Actual native client | Internal viewport | Settings panel on first process frame after resize |
| --- | --- | --- |
| 1920×1080 | 1920×1080 | (480, 80), 960×920 |
| 1600×900 | 1920×1080 | (480, 80), 960×920 |
| 3800×2100 | 3800×2100 | (1420, 590), 960×920 |
| 2560×1080 | 2560×1080 | (800, 80), 960×920 |

Display & text retained focus across the resizes and the final window transformed the
synthetic pointer to the actual row. The resolved fonts covered the glyphs in all sampled nonempty captions and the controls
met their measured minimum sizes. Settings and Help readers and action/hint regions
remained disjoint in the sampled layouts. The 1280×720 recovery client used a 1920×1080
logical viewport.

The first Chinese check stopped after the observer sent a key press without its release.
The focused rerun passed with a balanced input. The first System case used a controlled
start missing its version, boundary and text settings. The declared showcase fixture
reached the loaded field. That receipt passed the System, Settings, Help and recovery
assertions and recorded two failures from the additional assumption that this field was
eligible for Save. The refusal was visible and used body typography. Gameplay Save and
overwrite handling use the established numbered-save observation and the same slot
presenter. Backup recovery, additional settings and binding subpages, non-default tooltip
reasons and unusual rebindings are statically routed to the roles. Human readability,
physical pointer input and hardware DPI behavior remain **Unknown**. [Numbered-save observation](#numbered-save-location-observation-2477)

See the [reading-size method](../verification/host.md#entry-and-host-reading-size-cases).
For the separate #2555 field/Search work, see the [Search evidence and remaining Unknowns](../godot/field-and-shop.md#field-guidance-and-shared-footer-2457).
The corrected lookup still lacks native resolved hint-size and full glyph-fit measurement.

### Slot recovery and overwrite at 1080p

The [#1769-era tracked snapshot](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/179b3b07fde84fd3c23f856371822b1319bfbd07/remake/docs/godot/host-ui.md) records the earlier standard-size layout.
The #1769 observations below used the then-current destination and UTC time format. See the
[later #2285 formatter observation](#slot-summary-observation).
The primary failure detail follows at 24px, then any translation fallback
notice at 24px. The reading region starts at its first line. Cancel and Recover Backup sit below
it, followed by the mapped footer. Left/Right scroll the explanation while Up/Down selects an
action. The field Menu's **Save** uses the same order for an error or overwrite. The overwrite
consequence stays at 30px and names the slot and what becomes its backup.

| Production input path | Observed result at 1920×1080 |
| --- | --- |
| Continue → corrupt slot 1 with valid backup | The Chinese backup offer occupied four lines. The primary detail showed `save-malformed`. Cancel returned to the Witch menu with both files byte-identical. Reopening and explicitly choosing Recover repaired the primary from the backup, preserved the backup bytes and attached its full saved field progress. |
| Continue → corrupt or missing primary, valid backup, long Chinese detail | The detail retained the actual primary failure. The deliberately extended 24px text wrapped to 12 lines. The bundled font supplied every glyph. Scrolling the 612×631 reading region reached the final translation notice and returned to the first line. Both 612×76 buttons stayed fully visible above the footer. |
| Continue → empty slot or corrupt slot without backup | An empty slot showed `save-slot-empty`. The invalid slot showed `save-malformed`. Each offered Back and returned to the Witch. The invalid primary remained intact. |
| Restored Ribble field → Menu → Save | The corrupt slot displays its `save-malformed` reason with Back and Create a New Save. Back returns to the selected slot. The occupied valid slot displays its overwrite consequence and all three actions. Cancel returns to that slot, Back restores Save, then Back returns to walking. A fresh Down input moves the leader one tile. |

For historical replay at the linked version, run the [slot reading observation](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/179b3b07fde84fd3c23f856371822b1319bfbd07/remake/game/probes/save_recovery_reading_observation.gd)
with the existing Debug adapter, matched product content, default bindings and instant zh-CN text.
Set `largeText` to `false` for this probe's historical standard-size assertions.
Prepare the source in a disposable validation namespace by saving twice to slot 1 on the settled
Ribble field. This produces a current-recipe primary and backup through the actual Save host.
Use a **new** `issue1769-*` namespace beneath the configured external validation root for each case.
Copy the validation preferences and `sf2-opening/slot1.bak` there. For `corrupt`, also copy the
primary and replace only that copy with the single UTF-8 byte `{`, leaving slot 2 empty.
For `corrupt-stress`, prepare the same damaged primary and put that byte in `slot2.json` with
no slot 2 backup. For `missing-stress`, omit the slot 1 primary and use the same invalid slot 2.
Both stress cases extend `save.details` and remove `slot.matching` from the in-memory Chinese
translation, exercising the actual fallback notice. The `corrupt` case uses the shipped catalog.
Put the exact backup bytes in slot 1 as a healthy primary in a separate disposable namespace.
Continue it normally with the same configuration and capture `ReadPersistenceObservationJson`'s
`progress` object at the on-attach boundary, using `host_ui_observation.gd`'s `observe_node`.
Keep the object in a local JSON file for the recovered-attachment comparison. Set the case,
namespace, isolated app data/TEMP and a fresh ignored output path before each headless launch.

```powershell
$env:SF2_HOST_UI_CASE = $case  # corrupt, corrupt-stress or missing-stress
$env:SF2_SAVE_NAMESPACE = $freshValidationNamespace
$env:SF2_HOST_UI_OUTPUT = Join-Path $runRoot 'native.json'
$env:SF2_HOST_UI_EXPECTED_PROGRESS = $healthyContinueProgress
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --resolution 1920x1080 `
    --path remake/game --script res://probes/save_recovery_reading_observation.gd `
    --log-file (Join-Path $runRoot 'godot.log')
```

The native JSON records shaped label bounds, line counts, action rectangles and outcomes.
The direct byte comparison includes the untouched second slot. The original 20px projection put
the primary detail after the actions. An early full-progress comparison used an older recipe-2
Ribble record that recaptures at revision 4 with two additional allies. The current-recipe fixture compares complete progress between two attachment observations.
The disk check compares exact bytes separately. The headless runs retain the known two-instance
ObjectDB exit warning. Physical display/DPI reading comfort remains **Unknown**.

See [current review steps](../verification/host.md#slot-protection-and-recovery).

### Incompatible and protected slots

[tracked snapshot at 277cb0da](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/277cb0dad2ce7dc7a6f34a7443426d422d48e25f/remake/docs/godot/host-ui.md) retains the #2063 implementation record.

**Confirmed** in short headless sessions on the production host. Continue, New Game and field
Save showed the slot and file diagnostics below. Cancel and writer-lock failure kept the files
byte-identical. Explicit recovery left the compatible backup intact. An ordinary Save after the
incompatible overwrite preserved the old primary copy through normal backup rotation.

See the [fixture matrix and input steps](../verification/host.md#slot-protection-and-recovery).

### Numbered-save Main state and input checks

Design #2215 / #2223, implementation #2224 and [recorded Main sample #2226](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2226).
The accepted PR head was `f66ba42fe4933ed5be9c036fd9d0c2796ecd78cd`.

**Historical completed observation:** on a native Windows desktop with a 3586×2160 usable area,
the following was **Confirmed**. Retained stills are past evidence, not authorization for new
ordinary-Main screenshots. Chinese Continue at
1920×1080 kept the damaged status, Previous, backup identity, primary detail and both actions
readable. English Save at 1600×900 kept the protected-write reason, fresh slot and overwrite
consequence above the fixed actions. The actual 1280×720 recovery cover hid Save and field,
kept Restore/Fullscreen/Quit visible, and scrolled the last explanation line independently of
the actions. Quit Cancel and Restore returned to the 1600×900 decorated client with the same
session, revision, slot, page and files. The pre-resize press reached the selected row and its
release after Restore left the row unchanged. A fresh Confirm opened slot 7's protected prompt.

The two runs changed only their expected slot pairs. The frozen source bytes stayed identical.
The first controlled start lacked a saveable boundary. The working seed uses the settled
F609/F610 setup. Earlier observations also retain a script parse error, an attempted comparison
between the field wire record and its narrower public progress projection, and a resize check
that compared JSON numbers as dictionary variants. Fullscreen startup entered the actual
3840×2160 mode. The 1920×1080 stills use a decorated client. Successful native
processes returned 0. Some retained the existing two-instance ObjectDB exit warning. Physical
fit on smaller work areas, DPI variations and display reading comfort remain **Unknown**.

The [original fixture generator and observer commands](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b14764ba48b8d5f5907add4a21eea2b1e95a75a8/remake/docs/godot/host-ui.md#sample-setup-and-reset)
are version-specific. The old Save observer expects Slot 7 first on page 2. #2477 puts Create
first. See the [numbered-save fixture and review routes](../verification/host.md#numbered-save-main-state-and-input-checks).

### Slot summary observation

[tracked snapshot at bc72d800](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/bc72d800b8ba65c87840eac3ba27d6c2d6e78d9c/remake/docs/godot/host-ui.md) retains the #2285 formatter provenance.

**Confirmed** by the `numbered_save_review.gd` `summary` case in English and Simplified Chinese,
using the #2285 package selections and a disposable Map3 seed. It observes production
`Label`/`SavedTime`, native button text/width, ordinary keyboard selection, refusal/recovery panels,
page changes, Witch Continue, gameplay Save and overwrite Cancel. No screenshot or real player save
is used. The two native runs each passed 89 checks. Ordinary `Bowie` and maximum-length `WWWWWWW`
names remain complete; labels fit the reading width. All copied files remain byte-identical.

These historical formatter controls require the pre-retirement executable. Current probes use a fresh v6 or New Game record through the parameterized observer. Typed formatter controls deliberately differ from content defaults: field v6 level 41, legacy
field v1 level 42, battle actor level 43 and retained ally level 44. They test display extraction,
not gameplay admission or reach. An absent battle progress value gives the localized unknown-level
label; an omitted legacy level fails the existing codec with `save-malformed`. Only the v6 Map3
slot is continued through the ordinary reader. The synthetic battle rows are never mounted.

On a host with `TimeZoneInfo.Local.Id == "Central Standard Time"`, the known instant
`2026-01-01T02:30:00Z` displays `2025-12-31 20:30`. A direct typed `+08:00` representation of that
instant gives the same result. This does not relax the disk codec's existing UTC-offset requirement.
Spring inputs `2026-03-08T07:59Z` and `08:00Z` display `01:59` and `03:00`; autumn inputs
`2026-11-01T06:30Z` and `07:30Z` both display `01:30`. These checks use the operating system's zone
without changing machine configuration. On another host, supply independently calculated expected
local values in the case file rather than changing the user's timezone.

The historical read-only C# observation `ReadSaveSummaryObservationJson(path, savedAt)` accepts bounded
worktree-local records. `savedAt` is an optional typed formatter control, not a write or a new load
path. `SF2_SLOT_SUMMARY_CASES` selects a local JSON object with `language`, six expected `choices`
and `records` entries (`id`, absolute local `path`, optional `savedAt`, and `expected` fields among
`kind`, `label`, `level`, `time`, `zone`, `error`). The fixture recipe below builds these controls from
one disposable seed using the existing codec shapes; its checksums are required save-envelope data.

For the exact historical fixture generator and runner, use the [#2285 recipe at its accepted revision](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/bc72d800b8ba65c87840eac3ba27d6c2d6e78d9c/remake/docs/godot/host-ui.md#slot-summary-observation). The current display check is [#2477](../verification/host.md#numbered-save-location-and-activity-2477).

The probe skips the opening with ordinary input, waits for the Witch's save check and acknowledges
Continue's question/recognition/farewell. Earlier attempts omitted those newer entry phases and
failed before opening Menu or reaching the Witch menu; they did not establish a production prefetch
failure. An initial synthetic battle fixture also used the wrong view-area/axis JSON shape and was
rejected before formatting. The pinned fixture generator above uses the corrected typed shape. Completed failures are
retained in the Issue/PR handoff, not reclassified as interrupted runs. Passing native exits still
report two `ObjectDB` instances leaked at shutdown; no adapter exception, game error or save mutation
was observed. This slice does not claim to fix that shutdown warning or certify broader startup,
performance, story progression or human aesthetic acceptance.

### Numbered save location observation (#2477)

[tracked snapshot at 04d17368](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/04d1736841497173c20f83926a82cad204fdd433/remake/docs/godot/host-ui.md) retains the #2477 implementation and observer.

**Confirmed** in a silent background desktop at 1920×1080 and 3800×2100. Both languages showed
the eight admitted records with 36-pixel button text. English Save put Create first on both
pages and kept the numbered rows in order. A keyboard and gamepad selection followed by a
viewport pointer event opened slot 2's overwrite prompt. Cancel restored the slot and retained
the session revision and every file byte. Back restored the system Save row. Creating slot 9
preserved the eight prior slots. Overwriting slot 2 retained its previous primary as the backup.
Ordinary English Continue attached the field landing, and Chinese Continue reached Battle01
player input. Both kept the source history bytes. The combined process returned 0 with 89 checks
and a peak working set of 1,627,123,712 bytes.

An earlier English process passed the Continue display and field attachment, then stopped when
the probe sent the historical F10 binding. The combined observation used the current default
Escape mapping. The pointer witness uses a synthetic event sent to the hidden task window.
Human reading comfort and physical mouse input remain **Unknown**.

See [location fixture and probe](../verification/host.md#numbered-save-location-and-activity-2477).

### Tristan save location observation (#2804)

**Confirmed:** The [five-record Tristan probe](../verification/host.md#tristan-save-location-2804)
read the visible slot rows in ordinary Witch Continue and field Menu → Save, in English and
Simplified Chinese. All v6 fixtures passed the selected production reader, restore and
byte-identical recapture before running either adapter.

With the `90b2226d` baseline adapter, the two Map15 records displayed `Location unknown` /
`地点未知` in both views. The process exited 1 with exactly eight label failures in 44 checks.
With the repaired adapter and the same fixture bytes, both Map15 rows displayed `Tristan` /
`特里斯坦` in both views, and all 44 checks passed. The shrine exterior and interior retained their
localized labels, and Map35 retained the unknown fallback. Continue attached the English
first-visit landing and the Chinese rainy landing. The reads preserved every primary and
backup byte. The repaired run exited 0 with empty stderr and a peak working set of
2,186,207,232 bytes. Both native Jobs reached zero active processes.

During fixture preparation, a scratch build failed when its diagnostic tried to read a
non-public map-body member. The combined creation and restore process then hit the 2 GiB Job
limit. Removing that diagnostic and running creation and restore serially in separate processes
passed. Locked Release adapter restore and compilation passed with zero build warnings or errors.

### In-game Load observation (#2286)

[tracked snapshot at ae2fe1b8](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/ae2fe1b8b9cf202b6bc5ec2c8f869b88907e9fd9/remake/docs/godot/host-ui.md) retains the #2286 implementation and historical input routing.

**Confirmed, bounded remake host behavior:** English and Chinese field and Battle01 ordinary
input load through the top-right Menu without title/Witch. Field witnesses cover dirty confirmation
and history cancellation, changed-file refusal, unsupported future version, incompatible rules,
corrupt primary, backup Cancel and explicit recovery, valid primary and held Confirm. The battle
witness saves the actual player turn, rejects ActionChoice, cancels history without mutation,
compares the complete captured/restored battle payload and accepts a fresh Confirm only after release.
A separate ordinary NPC Talk witness checks the unavailable Load reason and held Cancel at story text.
Old field/battle nodes are freed after replacement preflight. Field snapshots compare landing,
names, map and gold; this is not a new exhaustive field-codec proof. Headless state/input checks
establish no physical controller, OS focus, human visual/audio or whole-campaign acceptance.

Completed failures remain discovery evidence: first menu navigation ran before movement settlement;
new localization keys initially lacked their required key-registry entries; preparing a field beside
its old namesake exposed a stable-node-name collision. Those were corrected before passing runs.
Early observer assertions compared changing presentation/ordinary field-clock revisions, expected a
clean field after resumed clock ticks, or used an English slot prefix in Chinese. The battle approach
has no text wait, so it cannot prove story refusal; an initial Map3 story coordinate was rejected.
The corrected story start above uses ordinary Talk to the adjacent NPC. Final error-classification review also found that Godot JSON reserialization changed integer wire spelling in the incompatibility control; the observer now edits only the original rules string and checks the specific compatibility message in both languages. Existing two/four ObjectDB
shutdown warnings remain #1716. No production exception or save mutation outside the disposable
selected namespace was observed. Local reports retain each completed failure; no slow aggregate
suite or full campaign was rerun to replace them.

See the [Load case inputs](../verification/host.md#in-game-load-cases).

### Finite host Menu observation (#1688)

[tracked snapshot at fcd8d427](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/fcd8d427e7e23232d22572ac2133c811fffea4b8/remake/docs/godot/host-ui.md) retains the host layout acceptance record.

**Confirmed:** the finite English/zh-CN field, title/read-only help, real Continue, explicit backup
recovery and locked-slot refusal cases pass. Field settings geometry is checked at 1920×1080,
2560×1440, 3840×2160 and 2560×1080. English/Chinese connected Battle01 Movement/ActionChoice and
English long-reason battle cases retain exact pause/save predicates and release behavior. The
Chinese source-story reading case also verifies unavailable actions, long-reason keyboard reading,
recovery and held Resume at an actual settled text boundary. Real connected Battle01 save and
ordinary fresh-process battle Continue retain the saved actor's Movement boundary. The
existing accepted [system-menu observations](../verification/host.md#system-menu-observation) and
the save/entry owners retain the other unchanged host semantics.

Preserve failed attempts: an initial observer parse error; the reproduced settings click surviving
proportional resize (fixed by actual-window subscriptions); an invalid direct-battle eligibility
assumption (corrected to ordinary field admission); and the fresh-Continue observer initially
omitting the reveal input after persisted gradual text. Provisional story starts that missed the real source event, and a Resume assertion taken before
text had settled, are not host-pause evidence. The corrected approach stops at actual text input.
The battle-Continue observer also initially compared a wire actor object with its string value;
its failed run and deadline are retained before the corrected actor comparison. Individual native reports and exact
commands belong in the ignored execution handoff; failures are not replaced by later successes.

**Unknown / remaining demo gaps:** physical OS Restore/Fullscreen and focus delivery, physical
controller hardware and final human/aesthetic acceptance remain outside headless evidence. Headless
recovery measures real Window size events but cannot certify desktop fit. Native private/title
shutdowns retain the existing two/four ObjectDB warnings; no leak closure is claimed. No full
Battle01–07 or first-Map14 playthrough is repeated for this layout change. Sibling battle/Party/shop
coverage and their own remaining visual gaps remain with #1686/#1687. New save recipes and later
campaign admission remain outside this slice.

See the [finite host cases](../verification/host.md#finite-host-menu-cases).

### Battle animation preference (#2439)

[tracked snapshot at 173225d3](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/173225d3b1ef70b676fa8ccec4c295299ac9deb9/remake/docs/godot/host-ui.md) retains the #2439 production change.

Separate Godot processes loaded Off from the ordinary store after Apply.
With HEAL and DISPEL each used as the first action, the host returned control
to the next player, accepted a fresh action-menu selection and exited through Quit.

See [battle action and field return](../godot/battle-ui-composition.md#verify-the-action-and-field-return).

### Background playback observation

- **Covered checks (confirmed on `db849450`):** Opening tick/music pause (Off) vs. advance (On)
  while unfocused; Settings toggle/Cancel/Reset/Apply/restart (`失焦后继续运行：开启`) and missing-field
  format-1 default Off; authored `harbor-arrival.json` field ticks and pending choice token;
  `scene-music-context.json` audio loop position; `early-ranged.json` held `Right`+`Shift` disarm
  on focus loss and unfocused enemy automatic turn pausing at ActionMessage until fresh Confirm;
  orphaned pointer Skip release and below-minimum window recovery pausing playback even when On.
- **Retained pilot discoveries & limits:** Initial helper failed foreground transfer (fixed with
  checked click); DPI-aware client coordinates required under scaling; `practice-yard` lacked
  physical attack AI definition (`early-ranged.json` supplies it); clean export launcher must run
  in its own process so Python `PATH` stays intact. Physical controller hardware and other Windows
  display/audio devices remain **Unknown**.

See the [focus-transfer reproduction](../verification/host.md#native-background-playback).

### Paused exploration resize observation

[tracked snapshot at 729b3c9d](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/729b3c9d5b4118b79df4ea1447197dc3bd07100c/remake/docs/godot/host-ui.md) retains the paused resize correction.

On Windows with Godot 4.7.2 and 192 DPI, the physical client went from 1600×900 to
3586×2115 and back. The baseline first maximized draw clipped to the old 1920×1080
logical viewport. The corrected first draw and settled draw used 3586×2115 with the
four menus above, then 1920×1080 after restore. The small room kept its centered
1056×960 map area. On the private Map16 start, the restored first draw kept the player
visible at logical x = 384 and the paused simulation tick stayed at 25.

See [paused resize verification](../verification/host.md#paused-exploration-resize).

### Relative menu placement (#2457)

Use the [relative placement runs](../verification/host.md#relative-menu-placement-2457).
The Windows observations used Godot `4.7.2.stable.mono.official.ed1daf0bf`, an unshown desktop,
Dummy audio and separate disposable save roots. Godot recorded actual HWNDs and clients at
192 DPI. The observers injected mapped keys and pointer events into those instances. Physical
desktop mouse delivery, mixed-DPI behavior and reading comfort remain **Unknown**.

| Case | Observed result and limit |
| --- | --- |
| Reference composition, F7/F3/F10 | **Confirmed.** The first run measured the Menu at 160×73 in all three F7 field, F3 root and F3 quote samples. The caption and the generic button padding exceeded the reserved height. With 1-unit vertical Menu content margins, the rerun passed 50 checks. Menu was 160×56 at (1728, 32), and both docks and the quote began at (1328, 112). The production viewport stayed 1920×1080 at actual outer clients 1600×900 and 2560×1440. The English and Chinese System panel measured 800×920 before the first draw and supported the clipped reader, Settings and Back. Ordinary preview Quit returned to the title, where the authored-only run logged the missing private entry-content warning. |
| Main, Adventure and Shop | **Confirmed through covered return and fresh Buy.** The 1600×900 and 2560×900 clients both used a 1920×1080 viewport. The latter moved the fitted picture 480 client units right and discarded the earlier press. At 3440×1440 the field column began at (2088, 292). At 3560×2089 Shop began at (2148, 616.5), and Menu at (2548, 536.5). The first and settled samples agreed at each resize. The second run clipped 2888 units of English field notes inside a 471-unit reader, retaining offset 192 on wide resize. Both runs rejected the outside Menu click and the stale release, restored the Shop token, focus, reader and resources after recovery and Back, and accepted a fresh Buy click. Both ended with a failed composite assertion on exiting Shop to the field. The exit components were absent from those receipts and the cause remains **Unknown**. The [narrow follow-up](#shop-exit-follow-up) observed the complete exit on the same authored scenario. |
| Main, battle decisions | **Confirmed through decision Back.** At 3560×2089 first draw, the actor card began at (2148, 616.5), four live 528×80 rows fit the command frame, and the reader clip was 528×184. The board filled the native viewport at 96 units per cell. A row gap and a press carried across resize were inert. Fresh Magic and Target input worked, and cover and Back kept the command and resources. The run ended red when the System Quit row center click did not open its confirmation. Inspection used the corrected mapped Quit route. The decision case's ordinary Quit receipt remains **Unknown**. |
| Main, F8 inspection and close-up | **Confirmed.** At 2560×1440 first draw, Cursor kept its projected unit clear, Options began at (1652, 340) and Map began at (32, 292). A click at the relocated marker returned to its unit. The right close-up card cleared Menu at (1968, 292) and returned to its 1080p rect with the same wait token. Mapped Quit confirmed and the process exited normally. |

Three affected probe entry points passed the Godot parser before the original six game runs.
The first preview ran with the original padding. The remaining five used the corrected
production layout. The seven game runs, including the follow-up, took about 36 seconds total.
The largest sampled Godot working-set peak was 391 MiB. All seven process trees exited.

#### Shop exit follow-up

**Confirmed.** The affected field observer passed a separate Godot parser check and one
`shop-exit-followup` run on the unchanged `shop-supplies.json` fixture and corrected Debug
adapter. At 192 DPI the actual client went from 1920×1080 to 1400×800 for Recovery and back to
1920×1080. System cover and Recovery retained Shop token 11, focus, reading offset, resources
and both seeds. Back restored Shop with input released. A fresh Buy click reached Stock with
token 12. Stock Back reached Shop root with token 13 and the same resources. Root Back cleared
the Shop wait and token and restored ordinary field input in the same session at (1, 1).
Party, gold and item custody matched the root sample, and the only flag added was 999.
A new Down press reached (1, 2), and the mapped Quit confirmation exited normally.

The observer records ticks and seeds separately once ordinary field time resumes. The two
earlier Shop exit receipts and the battle decision Quit click remain as recorded above.
The follow-up took 3.34 seconds, with an empty stderr and a 340 MiB sampled Godot working-set peak.

### Native system Menu button hit area

See [PR #2528](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2528) for the Map14 addition to #2434.

In the bounded #2434 observation, both authored callers passed 27 native points each
at 192 DPI (200%). The 3586×2115 maximized client had screen origin (254, 45), and the
button occupied client rectangle (3394, 32, 160, 56). Its center at screen (3728, 105)
reached button-local (80, 28) on both edges of the click. The reported offset remains
unreproduced in these callers. [#2434](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434)

#### Formal Map14 observation

**Confirmed, remake.** The production reader and GameSession admitted the controlled F458 Map14
retreat return at (45,7), facing Down, with Map14 egress and seven source-initialized allies.
It reached free exploration with no pending wait, cursor, or presentation error. The run used the
formal media selection and Chinese with default large text. [Media selection](../content/metadata/selection.json) · [Battle08 retreat return](../application/battle08-new-granseal.md)

The Debug adapter ran against accepted base `470ae623` with Godot
`4.7.2.stable.mono.official.ed1daf0bf`. The same window completed 36 Menu hit/miss points and
one Adventure click at 216 DPI. Win32 and Godot agreed on client size, origin and DPI at
every point.

| Window phase | Physical client | Screen client origin | Menu stylebox in client space |
| --- | --- | --- | --- |
| Windowed | 1600×900 | (1263,655) | (1440,26.67,133.33,46.67) |
| Maximized | 3554×2109 | (286,51) | (3362,32,160,56) |
| Restored | 1600×900 | (1263,655) | (1440,26.67,133.33,46.67) |
| Maximized again after paused resize | 3554×2109 | (286,51) | (3362,32,160,56) |

The normal, hover, pressed and hover-pressed styles projected to the same footprint.
On the maximized center X, the hotspot reached client (3442,4), (3442,60), and (3442,74).
The first point was half a button height above the top and missed. The middle and lower
points opened only the host Menu and reached GUI-local (80,28) and (80,42) on both edges.
For each of the four edges, the points 2 px inside and outside the style footprint agreed
with native window events, viewport input, hover and GUI delivery. Settings returned to
the same Menu selection. The first resized world draw under the paused Menu used the
3554×2109 viewport and cached extent at the same simulation tick (451). After resuming,
the Adventure button opened its ordinary field menu and Back restored free input.
Ordinary Quit exited 0.

**Unknown.** The player's intermittent upward shift and exact trigger sequence remain
unresolved. Earlier launches stopped at the foreground guard before sending any mouse
input. The corrected Map14 launch already owned foreground when attested. In the new
Stone Court attempt, Windows returned zero from one normal `SetForegroundWindow` call
and the original foreground window remained active. That left the earlier 27-point
authored battle observation above as the available native battle comparison.
[Player report](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434#issuecomment-7269450375)

The style projection composes the local stylebox bounds with its canvas and the root
stretch. Godot's CanvasItem `get_screen_transform()` exposes the popup-base transform
and yielded logical coordinates in the windowed case. An early probe treated it as the
physical desktop transform and emitted an off-client target. [Godot Button draw](https://github.com/godotengine/godot/blob/ed1daf0bf/scene/gui/button.cpp#L209-L216) · [Godot CanvasItem transform](https://github.com/godotengine/godot/blob/ed1daf0bf/scene/main/canvas_item.cpp#L182-L186)

See [the native pointer scans](../verification/host.md#native-system-menu-button-hit-area).

### Standalone buttons and grouped rows

The [accepted scene review at the pilot base](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/7e1a5d2753eb792f0ec88bc0ceb963095fc9de88/remake/docs/godot/ui-scene-review.md#standalone-buttons-and-grouped-rows) retains the layout agreement for the sampled versions.

**Confirmed:** in the dedicated [DesignPreview](../../game/probes/previews/README.md) at
1600×900, F1 → Start → skip greeting showed thin individual outlines on the Witch actions.
Hovering Settings brightened its blue fill. Holding the left button darkened it and turned its text
gold. Release opened Settings. With longer English and Chinese New Game captions supplied
in memory, both wrapped to two lines inside the outline, clear of the selection marker.
New Game → empty slot → type eight Latin letters showed a dimmed Use Name beside an enabled Back
and the seven-character limit above them. F10 on the authored field showed muted Save/Load
rows and reasons inside one outer frame. The selected Settings row uses the same 2px focus outline as the footer actions.

At 1920×1080 the English and Chinese Settings root and Controls pages kept the selected
reset footer's outline and marker clear of the label and hints. The [Settings preview route](../verification/host.md#native-settings-focus-and-gui-picking)
selects these pages. A separate ordinary-window input check skipped the opening, opened Witch Settings
and returned to the Witch. **Unknown:** player approval and physical-controller reading comfort.

#### Earlier production controls audit

The [production controls audit](../godot/ui-scene-review.md#production-controls-audit) sampled an earlier host. Menu opens on Resume and Back restores the caller. Field cues retire during host cover. Church Record and title Continue exercise the shared slots. The 24px primary failure and translation notice scroll above fixed Cancel/Recover Backup buttons.
