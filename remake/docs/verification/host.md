# Host and Input Verification

> - **Development & gate selection:** [Development and Verification](../development-and-verification.md) · [Quickstart Guide](../quickstart.md)
> - **Debug port & presentation owners:** [Local Game Debug Port](debug-port.md) · [Godot Host and Presentation](../godot/presentation.md)
> - **Historical host verification logs & failures:** [Historical Host Verification Records](../evidence/host-verification-records.md)

Use this entry to pick the **smallest active host/input check** for an affected Godot behavior.
This is not a blanket acceptance checklist.

- Before the first SDK command or import use the [controlled Debug shell](../development-and-verification.md#locked-net-workflow).
  Keep its isolated environment through the probe. Stop on failed restore, build or import.
- **Background default & save isolation:** Use `remake/tools/debug_dev.py` (hidden Windows desktop,
  silent `Dummy` audio, fresh `--run-dir` outside Git) or headless probes by default; opt into
  `--foreground` / `--audio` only when physical focus, visible rendering, saved `Run in background = Off`
  pause behavior, or audio is the subject. Never point probes at real player saves.
- **Screenshots:** Prohibited in functional host/gameplay probes; necessary local ignored stills
  are permitted **only** in the [dedicated production UI preview](../../game/probes/previews/README.md)
  ([visual review policy](../development-and-verification.md#dedicated-ui-preview-visual-review)).
- **Maintenance convention:** Keep only active reusable verification routes here; record per-slice
  completed host runs and failures in the [historical records](../evidence/host-verification-records.md).

## Choose Verification by Changed Host Behavior

| Changed host / input behavior | Minimal current check / probe | Authoritative owner |
| --- | --- | --- |
| **CLI startup flags & entry rejection** | `debug_dev.py --scenario remake/content/authored/stone-court.json` (1920×1080) + `debug_client.py <port> "observe host" "observe state"`; direct `--path remake/game --resolution 1920x1080 -- <invalid-args>` checking `SessionEntryView` / `observe host` | [Ordinary Host Startup](#ordinary-host-startup) · [Debug Port](debug-port.md#launch-and-operate) |
| **Focus transfer & `Run in background`** | `debug_dev.py --foreground` wire v2 (`observe state` / `observe host` / `observe audio`; verify `host.backgroundClockForced == false` for `Off`) across real Windows foreground transfer (Debug + Release candidate) | [Native background playback](#native-background-playback) · [Debug Port](debug-port.md#launch-and-operate) |
| **Settings (battle/field/title), fixed reading sizes, native focus & GUI picking** | `res://probes/settings_remap_observation.gd` (`native-field`), `res://probes/settings_binding_edges_observation.gd`, `res://probes/settings_battle_system_observation.gd` (`Movement`-origin `fixed-reading` / `fixed-reading-restart` / `auto-win` / `layout-error`), `DesignPreview` F10 | [Battle system Settings](#battle-system-settings-observation) · [Native Settings focus](#native-settings-focus-and-gui-picking) |
| **Input remapping, Menu `Escape`/`Start` precedence & dynamic hints** | `res://probes/system_menu_input_observation.gd`, `res://probes/settings_remap_observation.gd`, `res://probes/engine_active_hints_observation.gd` | [Input Remapping](../godot/input-remapping.md#reproduce-the-installed-controls) |
| **Hold speed & battle acceleration** | `res://probes/engine_hold_speed_observation.gd`, `res://probes/engine_battle_rate_observation.gd` | [Hold speed preference](#hold-speed-preference-2168) · [Battle rate record](../evidence/host-verification-records.md#held-battle-rate-1619-bc) |
| **Opening, Title, Witch and naming** | [Ordinary entry](#ordinary-opening-title-and-witch) · [Name and final Start](#new-game-name-and-final-start) | [Entry pages](../godot/presentation.md#opening-title-and-witch) |
| **Save/Load, backups & window recovery** | [Numbered saves and recovery](#numbered-save-main-state-and-input-checks) · [In-game Load](#in-game-load-cases) · [Battle Save](battle-save.md) | [Host UI](../godot/host-ui.md) |
| **Localization & CJK font rendering** | `res://probes/localization_observation.gd` (`localization-pilot.json`) | [Localization Design](../application/localization-design.md) |
| **Audio resource lifetime & shutdown attribution** | `res://probes/engine_audio_lifetime_observation.gd`, `res://probes/engine_audio_backend_observation.gd`, `res://probes/engine_scene_music_context_observation.gd` | [Audio resource lifetime](#audio-resource-lifetime-observation) · [Audio](../godot/audio.md#resource-lifetime-and-shutdown) |
| **Production UI visual review (local stills permitted)** | `DesignPreview` (`F1`–`F10` at 1600×900 / 1920×1080 / 2560×1440, `L` language) | [DesignPreview](../../game/probes/previews/README.md) · [UI Scene Review](../godot/ui-scene-review.md#scenes-in-the-playable-demo) |

---

## Ordinary Host Startup

After loading the locked environment and building the **Debug** adapter from `remake/`, ordinary
launches from the repository root are:

```powershell
# Ordinary Opening -> Title -> Witch entry (requires manual save profile & 4-role media for private New Game):
& $env:GODOT_BIN --path remake/game

# Public authored scenario (no private inputs required):
& $env:GODOT_BIN --path remake/game -- --authored-package (Resolve-Path -LiteralPath 'remake/content/authored/garden-watch.json').Path
```

`GameRoot` accepts mutually exclusive diagnostic entries (`--authored-package`,
`--private-battle-start`, `--private-exploration-start`, `--private-campaign-start`), optional
`--input-settings <path>`, and ordinary save/opening flags (`--load-save`, `--save-output`,
`--opening-act <1|2|3|4>`). Unknown, duplicate, conflicting, or missing-path flags report typed
startup `ContentError` before creating a session.

Active supported-size diagnostic startup observation uses `remake/tools/debug_dev.py` (which
launches Godot at `--resolution 1920x1080` with a fresh disposable `--run-dir` **outside Git
checkouts**) paired with `remake/tools/debug_client.py`:

```powershell
# Terminal 1 (from repository root; $runs must be outside Git checkouts):
python remake/tools/debug_dev.py --port 42332 --run-dir "$runs/startup-stone-court" `
  --scenario remake/content/authored/stone-court.json

# Terminal 2 (read live host and battle/field state on the running instance):
python remake/tools/debug_client.py 42332 "observe host" "observe state"
```

Use `--battle`, `--field`, `--campaign-field`, `--save`, `--entry`, or `--opening-act` with
`debug_dev.py` for private or opening starts, and exit cleanly through ordinary system-menu Quit
([Launch and operate](debug-port.md#launch-and-operate)). Because `debug_dev.py` pre-validates its
own options before starting Godot, verify `GameRoot` CLI flag rejection directly against Godot at a
supported window size (`& $env:GODOT_BIN --path remake/game --resolution 1920x1080 -- <invalid-args>`,
optionally with `SF2_DEBUG_PORT` set on a fresh port) and check that `GameRoot.Fail(...)` displays
the typed `ContentError` on `SessionEntryView` under `HostUi` (`observe host` entry state and run
logs) with no gameplay session mounted.

- **Superseded legacy startup observer (do not use as an active startup check):**
  `res://probes/engine_battle_observation.gd` (`SF2_OBSERVATION_CASE=startup`) is historical on
  both its positive and negative paths—it unconditionally resizes to `960×540` and asserts a
  `960×540` viewport (superseded by the 1920×1080 `CanvasItems` canvas, 1600×900 `WindowRecoveryView`
  floor, and `BattleSessionView` reporting `GetViewportRect()`), and its `EXPECT_FAILURE` branch
  checks `BattleSessionView` before `GameRoot.Fail(...)`'s `SessionEntryView` path; provenance is
  preserved in
  [Historical Host Verification Records](../evidence/host-verification-records.md#legacy-battle-startup-observer-superseded).

Export presets exclude `probes/*`; repeatable local Windows Release packaging is owned by
[Private Local Windows Candidate](../windows-local-candidate.md#build-and-run) (untouched
second-machine execution remains **Unknown**).

## Native background playback

Verify `Settings → Gameplay aids → Run in background` across real Windows foreground transfers at
1600×900 using the [Debug port client](debug-port.md#launch-and-operate) (`observe state`,
`observe host`, `observe audio`) on both the Debug build and a relocated
[Windows Release candidate](../windows-local-candidate.md#build-and-run) with disposable save
namespaces. Launch `debug_dev.py` with **`--foreground`** when verifying saved
`Run in background = Off` pause behavior and confirm `observe host.backgroundClockForced` is `false`
with no active background clock grant—default background `debug_dev.py` sessions run off-desktop
and enable `runInBackground` in a per-run settings copy (or force `backgroundClockForced` on
`--continue-journey`), so they cannot prove the unfocused `Off` pause boundary.

Observe opening tick/music and pause/resume across focus transfers. Use authored
`harbor-arrival.json` for field ticks and a pending choice, `scene-music-context.json`
for audio loop position, and `early-ranged.json` for held movement/acceleration and the
enemy turn stopping at ActionMessage. Verify Toggle, Cancel, Reset, Apply and restart,
including the missing-field format 1 default. Cross the client floor while playback is
On. See the [record and setup limits](../evidence/host-verification-records.md#background-playback-observation).

## Paused exploration resize

Run the Debug adapter in a dedicated native window with a fresh disposable save namespace.
Use a desktop where maximizing 1600×900 changes the logical viewport from 1920×1080.
Select a separate external `$freshRun` directory per case, load the checkout configuration
in the launching shell and use the project’s normal Debug build and import.

```powershell
$env:SF2_SAVE_ROOT = Join-Path $freshRun 'saves'
$env:SF2_SAVE_NAMESPACE = 'issue2440-viewport'
$env:SF2_VIEWPORT_CASE = 'resize-paused-field'
$env:SF2_VIEWPORT_OUTPUT = Join-Path $freshRun 'viewport.json'
$env:SF2_VIEWPORT_RESIZE_PACKAGE = Join-Path $freshRun 'resize-package.json'
& $env:GODOT_BIN --audio-driver Dummy --max-fps 60 --path remake/game `
  --script res://probes/engine_world_viewport_observation.gd `
  --log-file (Join-Path $freshRun 'godot.log') -- --authored-package $env:SF2_VIEWPORT_RESIZE_PACKAGE
```

Use `resize-paused-member`, `resize-paused-system` and `resize-paused-settings` for the other
menu owners. `resize-paused-small` checks legal exterior around a centered room. The probe
compares the first resized authored draw and a later draw with the cached viewport and the
legal area, checks that the caller and snapshot stay fixed and then exercises fresh movement
after returning.

For the private renderer, load the registered runtime media and use
`SF2_VIEWPORT_CASE=resize-paused-private`. Replace the authored startup argument with
`--private-campaign-start` and the resolved `remake/tools/showcase_starts/slade-join.json`
path. The probe checks actual background and foreground projection, actor order, the
paused snapshot, and player visibility when the window is restored at a map edge.

See the [first-frame result](../evidence/host-verification-records.md#paused-exploration-resize-observation).

## Settings, Focus, and GUI Picking

### Battle system Settings observation

Under current `#2287` hierarchical input precedence
([Input Remapping](../godot/input-remapping.md#system-menu-defaults-and-input-precedence-2287)),
pressing `Menu` inside battle `Target` or `Inspection` acts as `Cancel` (backing out one level)
rather than opening `SystemMenu` directly; `Menu` opens `SystemMenu` from settled battle
`Movement`.

Accordingly, [`settings_battle_system_observation.gd`](../../game/probes/settings_battle_system_observation.gd)
with [`stone-court.json`](../../content/authored/stone-court.json) and a fresh disposable external
`SF2_SAVE_ROOT` remains active only for its **`Movement`-origin** cases:

```powershell
# Movement-origin debug auto-win / storage refusal (use issue2017-* namespace):
$env:SF2_HOST_UI_CASE = 'auto-win' # or: layout-error
$env:SF2_HOST_UI_OUTPUT = Join-Path $freshRun 'auto-win.json'
$package = (Resolve-Path -LiteralPath 'remake/content/authored/stone-court.json').Path
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --resolution 1920x1080 `
  --path remake/game --script res://probes/settings_battle_system_observation.gd `
  --log-file (Join-Path $freshRun 'auto-win.log') -- --authored-package $package
```

- `auto-win` / `layout-error` (`issue2017-*`): paused Apply -> resumed debug auto-victory and
  concurrent external preference-edit Apply refusal keeping draft/focus/scroll intact.
- **Superseded pre-`#2287` probe cases (do not use as active replay recipes):** `transaction`,
  `native-root` (which enter `Target` then tap `Menu` once expecting `SystemMenu`), and `restart`
  (which taps `Menu` once from Inspection `Options`) reflect pre-`#2287` direct `Menu` behavior;
  their historical `#2017` / `#2191` evidence is preserved in
  [Historical Host Verification Records](../evidence/host-verification-records.md#battle-system-settings--historical-pre-2287-records).
  Use [`system_menu_input_observation.gd`](../godot/input-remapping.md#bounded-ordinary-input-observation)
  to verify current battle/field/story/shop hierarchical `Menu` / `Cancel` precedence.

#### Fixed reading preference (#2457)

Run the Movement-origin observer with the locked Debug adapter on the Windows renderer, using
Dummy audio, the [unshown desktop runner](../../tools/debug_desktop.py) and a fresh external
`SF2_SAVE_ROOT`/`SF2_SAVE_NAMESPACE` beginning with `issue2457-`. Set `SF2_HOST_UI_OUTPUT` and
the Godot log to separate files for each process. Start `stone-court.json` with `--authored-package`.
Put this format-1 file in the disposable namespace under `sf2-preferences/input.json`.

```json
{"formatVersion":1,"largeText":false,"runInBackground":true,"musicVolume":57,"bindings":{"accelerate":{"keys":["Q"],"buttons":[],"axes":[]}}}
```

Run `SF2_HOST_UI_CASE=fixed-reading`. The observer reads the installed preferences, opens System
from battle Movement and opens Display & text. It checks 36 for the language row and 29 for the
footer. It resizes the open page to 1600×900, the usable near-4K size and 1920×1080, and reads focus,
Windows client size, DPI and panel containment. It stages Display and whole-settings reset,
uses the Cancel-only X binding, then changes Reduced Flash and applies through the normal UI.
The write must omit the retired key while preserving volume, background playback and bindings.
Run `fixed-reading-restart` in a new process with the same save namespace. It must read the canonical
file and preserve its bytes through Cancel. Both cases return through System and move Down to a
legal preview cell in the same battle.

**Confirmed.** The corrected first case passed 20 checks and the restart passed 11. The native
clients were 1600×900, 3560×2089 and 1920×1080 at 192 DPI. Display kept the language row focused
through the sampled first and settled frames. The down step changed preview y from 3 to 4
without an adapter or scene error. Peak working sets were 323 MiB and 301 MiB. The first pilot
passed the persistence assertions and exited 1 on the fresh-input and adapter assertions after
attempting the cell to the right, which Stone Court reserves for an enemy.

A direct .NET 8 check of the same `InputSettings` source accepted an absent key, both legacy
booleans, UTF-8 BOM and fresh defaults. It rejected five malformed legacy value types, a wrong-case
member, an unknown top-level and binding member, a malformed duplicate value and format 2.

The [production preview record](../godot/ui-scene-review.md#fixed-reading-preview-2457)
covers entry, field and battle labels, the earlier System Menu clipping and its verified
correction. Earlier dual-size results remain in the
[historical host record](../evidence/host-verification-records.md#entry-and-host-reading-sizes-2457).

### Native System Menu overflow (#2457)

Use the locked Debug adapter and [native desktop runner](../../tools/debug_desktop.py).
Select the registered entry bank and catalog for the preview's return to title. Use Dummy
audio, fresh external app data and an isolated save root with an `issue2457-` namespace.
Set `SF2_HOST_UI_CASE=reading-system-overflow` and `SF2_HOST_UI_OUTPUT` to the receipt. Pass
`--script res://probes/host_ui_observation.gd -- --system` to open the production F10 sample.

The observer extends the authored field's Save and Load refusal with sixteen copies of its
own translated text so the deduplicated `SystemMenuNotice` overflows the 920-unit panel cap.
It reads the first renderer pre-draw and settled geometry at 1600×900 (960-unit panel width),
then repeats the measurement after resizing the open menu to 2560×1440. It checks both
languages, measures complete refusal lines after mapped scrolling and wheel input, and checks
an off-clip scrolled Settings button against an actual pointer click. Keyboard selection must scroll
the selected button into view. A click inside the reading viewport opens Settings. Back
restores System and ordinary Quit leaves the active session for the preview's title.
Read the explicit native client, DPI, geometry and shutdown log alongside the receipt.
[Earlier failure and corrected result](../godot/ui-scene-review.md#fixed-reading-preview-2457)

### Native Settings focus and GUI picking

- **Hierarchical Menu & Battle/Field/Story/Shop precedence (`system_menu_input_observation.gd`):**
  Current `#2287` observer verifying `Escape`/`Start` back-out precedence in battle `Target` /
  `Inspection` and `SystemMenu` entry from settled `Movement` and exploration
  ([bounded ordinary input observation](../godot/input-remapping.md#bounded-ordinary-input-observation)).
- **Field Settings, Help & GUI picking (`settings_remap_observation.gd`):** Same Godot flags with
  `SF2_HOST_UI_CASE=native-field`, a fresh `issue1774-*` namespace, and
  `--authored-package (Resolve-Path -LiteralPath 'remake/content/authored/shop-supplies.json').Path`
  (verifies keyboard/pad focus, Help paging, mouse Apply, and resumed field clock).
- **Title Settings & remapping edges (`input-remapping.md#reproduce-the-installed-controls`):**
  `settings_remap_observation.gd` and `settings_binding_edges_observation.gd` (`edges`, `reader`, and
  `override` for read-only settings file and scroll-offset restoration `0 -> 603` on return from
  device picker).
- **Battle `Movement`-origin Settings (`settings_battle_system_observation.gd`):** `fixed-reading`,
  `fixed-reading-restart`, `auto-win`, and `layout-error` above (historical pre-`#2287` `native-root` /
  `transaction` / `restart` evidence is archived in
  [Historical Host Verification Records](../evidence/host-verification-records.md#battle-system-settings--historical-pre-2287-records)).
- **Visual review.** Open `DesignPreview` at 1600×900, press `F10` and open Settings.
  Use `L` to switch locale outside Settings. See the [preview observations](../evidence/host-verification-records.md#standalone-buttons-and-grouped-rows).

### Relative menu placement (#2457)

Build the [locked Debug adapter](../development-and-verification.md#locked-net-workflow).
Run each case on the registered native Windows Godot installation with Dummy audio and distinct
disposable saves, app-data, log and receipt paths. To keep the player's desktop free, use
[`run_background`](../../tools/debug_desktop.py) with the game directory, command, environment and
separate stdout/stderr files. Give Godot `--path <game> --audio-driver Dummy --resolution 1920x1080
--script res://probes/<script> -- <user arguments>`. Set the named output variable to an absolute
receipt path. The authored packages are under [remake/content/authored](../../content/authored).

| Case | Production entry and observer | Scene and checks |
| --- | --- | --- |
| Reference composition | `host_ui_observation.gd`, `SF2_HOST_UI_CASE=reading-relative-preview`, `SF2_HOST_UI_OUTPUT`, `--system` | F10 System and Settings in EN and zh-CN, F7 Adventure and F3 Church root, quote and return. The preview's internal canvas stays 1920×1080 as its outer window changes. |
| Field and services | `engine_field_service_ui_observation.gd`, `SF2_FIELD_MENU_CASE=relative-anchors`, `SF2_FIELD_UI_LONG=1`, `SF2_FIELD_MENU_OUTPUT`, `--authored-package <shop-supplies.json>` | Adventure, field commands, Shop root, covered recovery and Back. Check the fit at 1600×900 and 2560×900, ultrawide field, near-4K Shop, stale and fresh Menu input, and retained focus, reader and inventory. |
| Shop exit follow-up | Same field observer and `shop-supplies.json`, `SF2_FIELD_MENU_CASE=shop-exit-followup` | At 1920×1080 open Shop, cover it with System, enter Recovery and restore System. Back, use a fresh Buy click, then Back from Stock and from the root. Record the wait and token, input release, exact resources and flag 999. Send one ordinary Down step and use mapped Quit. |
| Battle command stack | `gameplay_menu_clearance.gd`, `SF2_DEMO_BATTLE_CASE=relative-decision`, `SF2_BATTLE_READING_CASE=relative-anchors`, `SF2_VIEWPORT_OUTPUT`, `--authored-package <practice-yard.json>` | Main at 1600×900, 1920×1080 and 3560×2089, row gap and held press, Magic/Target, cover and Back. |
| Inspection and close-up | Same script and output variable, `SF2_DEMO_BATTLE_CASE=relative-inspection`, `--authored-package <stone-court.json>` | Cursor, Options, Map, relocated marker click and close-up card, with 2560×1440 and 1920×1080. |

Use a save namespace starting with `issue2457-` for the preview. For the field and battle cases,
a launch-only format-1 preferences file can set `runInBackground: true`, locale, and Reduced Flash.
Record HWND, PID, native client, production viewport, window transform and DPI separately. The
observers send Godot input events to the native instance. Use the separate desktop-pointer route
below to observe OS mouse delivery, and the scene review for reading comfort. The
[relative placement receipts](../evidence/host-verification-records.md#relative-menu-placement-2457)
record the measured sizes and incomplete cases.

### Native system Menu button hit area

Use a fresh disposable save namespace beginning with `issue2440-`, set
`SF2_HOST_UI_OUTPUT` to an external run file and launch a dedicated native instance with
`res://probes/system_menu_input_observation.gd`. Set `SF2_HOST_UI_CASE` to
`native-pointer-field` with `--authored-package` pointing to `harbor-arrival.json`, or
`native-pointer-battle` with `stone-court.json`. Use the ordinary Debug adapter and `--audio-driver Dummy`.

Each `POINTER_TARGET` log line names a client-space point in the probe process. Measure the
actual client rectangle, screen origin and DPI in the same per-monitor-aware coordinate system.
Check foreground ownership against the reported PID, then deliver a desktop mouse move and
left press/release at that client point. The run samples the center and two pixels inside and
outside each edge in windowed, maximized and restored modes. The probe compares the native
window event, viewport hover, button GUI event and resulting Menu state, then checks
Settings return and the gameplay caller. Record physical dimensions and DPI with the run.

<a id="formal-map14-observation"></a>

See the [authored pointer result](../evidence/host-verification-records.md#native-system-menu-button-hit-area).
The [Formal Map14 record](../evidence/host-verification-records.md#formal-map14-observation)
includes the captured geometry and unresolved player report.

#### Reproduce the Map14 pointer scan

Create a version 1 controlled start under the current worktree's ignored scratch. Select
`map-14`, player `entity-0`, position (45,7), facing 3, speed 32 and text settings 2/0/0
(`messageSpeed`, `mouthControl`, `viewSpeed`). Include an explicit `controlledBoundary`.
The `flags` array contains every integer in F0–F6, F32–F38, F501–F507, F622–F624 and
F660–F664, plus F80/F384/F385/F408/F458/F700/F703. Select a read-only input-settings
file containing `{"formatVersion":1,"language":"zh-CN"}`. [Progression start format](debug-port.md#preparing-a-progression-start)

Set `SF2_HOST_UI_CASE=native-pointer-map14` and mount the ordinary Debug adapter using
the tracked `system_menu_input_observation.gd` as the Godot script. Use the four-role
environment selected by the Debug launcher, Dummy audio, and a fresh external
`issue2434/<run>` directory. Set `SF2_SAVE_ROOT` to its `saves` child,
`SF2_SAVE_NAMESPACE` to `debug-dev`, and point `SF2_HOST_UI_OUTPUT` and
`SF2_HOST_UI_FOREGROUND` to fresh files in the run directory. For the Stone Court
subset, use `native-pointer-style-battle` and `--authored-package` with
`remake/content/authored/stone-court.json` in place of the campaign start.
[Debug launcher](debug-port.md#development-default) · [Tracked probe](../../game/probes/system_menu_input_observation.gd)

With the selected environment and receipt paths in that process, the Godot child command
uses the direct native executable from the registered installation. Here `$start` and
`$settings` resolve to the two controlled inputs.

```powershell
$godot = $env:GODOT_BIN -replace '_console\.exe$', '.exe'
& $godot --path remake/game --audio-driver Dummy --max-fps 60 --resolution 1920x1080 `
    --script res://probes/system_menu_input_observation.gd --log-file (Join-Path $freshRun 'godot.log') `
    -- --private-campaign-start $start --input-settings $settings
```

When `NATIVE_WINDOW` appears, compare the HWND and PID with Win32. Write
`{"accepted":true}` atomically to `SF2_HOST_UI_FOREGROUND` after the verified window
owns foreground. Before each move and click, confirm the same HWND owns foreground and
the point resolves to its client. For each `POINTER_TARGET`, add the reported client
point to the Win32 client origin, move the OS cursor and send the left press and release.
Record Win32 size, DPI, screen hotspot and cursor hotspot offset alongside Godot's receipt.
Keep a longer hover at a target marked `dwell` to include the tooltip delay. The probe
uses current InputMap bindings for ancillary modal navigation and Quit. Mouse acceptance
comes from the window, viewport and GUI event records.

## Hold speed preference (#2168)

Use [`engine_hold_speed_observation.gd`](../../game/probes/engine_hold_speed_observation.gd) with
the Debug adapter, external disposable `SF2_SAVE_ROOT`, fresh `issue2168-*` namespace, and seeded
`accelerate` binding (`Q` / `RightY-`):

```powershell
$probe = @('--audio-driver','Dummy','--max-fps','60','--resolution','1920x1080',
    '--path','remake/game','--script','res://probes/engine_hold_speed_observation.gd')
$env:SF2_HOLD_SPEED_CASE = 'field'; & $env:GODOT_BIN --headless @probe
$env:SF2_HOLD_SPEED_CASE = 'battle'
& $env:GODOT_BIN @probe -- --authored-package (Resolve-Path 'remake/content/authored/stone-court.json').Path
# Fresh empty issue2168-* namespace for default Shift 1.5x check:
$env:SF2_HOLD_SPEED_CASE = 'default-shift'; & $env:GODOT_BIN --headless @probe
```

Confirms 1.5× default on missing field, `1.5×/2×/2.5×/3×` cycling, Cancel/Apply/restart, multi-
source hold (`Q` + `RightY-`), focus-transfer disarm (windowed `battle`), and Chinese Controls
Help display. Retained failure: initial field observer assumed unchanged root focus after Display
& Gameplay aids (fixed to seek Apply). Field runs reported 2 ObjectDB exit warnings (**Unknown**);
physical controllers and sustained wall-time ratios remain **Unknown**.

## Map36 ordinary Quit investigation (#2577)

**Standard rigor:** a bounded host-shutdown audit with a frozen content dependency. The outcome is
an evidenced ownership correction or an explicit unresolved boundary, not another campaign/save
matrix. The writable owners are this reproduction route and
[the incident record](../evidence/host-verification-records.md#map36-ordinary-quit-2577).
Production, probe and fixture code remain read-only until a concrete defect receives ownership.
The observed dependency was #2579 at `aaabfe5a16139567b3fac090466627744fd8b136`, based on
`4825685f6666a291a0b3861d5683ecd55bfea19f`. Main-gate independently accepted this bounded audit
and the two current-source routes as the missing final-adapter ordinary Quit observations for
#2579. The original intermittent crash no longer blocks that content acceptance; #2577 remains
OPEN with root cause **Unknown**, no fix or general shutdown-safety claim. The single-receipt
resource gate remains failed, without a retrospective budget exception.
[Independent disposition](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2581).
The content implementation is accepted on main through #2579's squash commit
`b8bb31b5c61686ee4bc68e60c3cc13bfe33dd110`; formal media selection is a separate decision.

First inspect the retained failing native process, its actual assemblies and observer, the
[input-binding investigation](map3-commission-save.md#ordinary-quit-and-input-binding-ownership),
and [audio lifetime](../godot/audio.md#resource-lifetime-and-shutdown). A common finalizer stack
does not identify the same allocating owner. Build the frozen stack's Debug adapter in an isolated
resource tree before attributing a new observation to it. Record assembly informational versions,
module IDs, native executable, command, port, PID, complete stderr and actual process exit.
Project state checkpoints to map, player position, admission/failure and the relevant menu fields;
enforce the 1 MiB receipt limit before each write. Do not retain full entity/action-program arrays.

The discriminating first case uses ordinary Main and the existing semantic debug port, without
the old GDScript synthetic-input driver or its attach-time `OpeningStartupControl` reader.
Read the original Map36 Church Save slot, copy only that slot into a fresh disposable namespace,
then follow Title/Witch Continue, one downward field step and ordinary System Menu Quit. Preserve
the four selected media roles, replacing only gameplay/catalog with the frozen candidate in this
process. Compare source and copied slot bytes before and after. If successful, the same build and
slot may run the original synthetic observer's cold branch as a contrast. This changes observer
participation, not gameplay content. Neither finite non-reproduction nor an exit-zero receipt
establishes a fix; a difference between these paths alone does not isolate a specific wrapper.

Use the registered Godot with the accepted hidden Windows desktop launcher and Dummy audio.
The completed audit's bound was three game processes, each at most 90 seconds, 270 seconds total
and 3 GiB per process family; stop new starts at the first product failure or repeated driver error.
Allow at most one necessary resource import and two parse-only checks. Do not replay navigation, publish a Church
Save, capture images, attach a debugger, add GC/delays, force a successful exit or skip cleanup.
Two game starts were used. Main-gate requires no further native start under the current hypothesis;
the unused third start is not continuing authorization.
Local investigation output belongs in `local/issue2577-shutdown` (32 MiB), isolated build/dependency
output there is bounded to 512 MiB; the operator's separate `local/runs/issue2577-shutdown` owns
slots/logs/observations (16 MiB, each receipt at most 1 MiB). Require 2 GiB free before preparation.
The worker owns these outputs until handoff; main-gate owns accepted cleanup. Existing #2573
evidence stays read-only and retained until its consumers release it. Document-only acceptance
checks links, scope, private boundary, diff and the planner against the frozen stack base; a
production correction would additionally require its affected compilation and native contrast.

## Audio resource lifetime observation

Active diagnostic probes isolating Godot `4.7.2.stable.mono` (`ed1daf0bf`) `AudioServer` deferred
deletion from `SessionAudio` disposal (scope owned by [audio resource lifetime](../godot/audio.md#resource-lifetime-and-shutdown)):

| Case | Script under `res://probes/` | Environment |
| --- | --- | --- |
| `SessionAudio` repeated cycles | `engine_audio_lifetime_observation.gd` | `SF2_AUDIO_OUTPUT=<fresh>/native.json` |
| Backend immediate / runtime | `engine_audio_backend_observation.gd` | `SF2_AUDIO_CASE=stop-quit` (or `runtime`, `active`) |
| F8 scene music immediate / drain contrast | `engine_scene_music_context_observation.gd` | `SF2_SCENE_MUSIC_OUTPUT=<fresh>/native.json` (`SF2_AUDIO_DRAIN_EXIT=1` for drain contrast) |

Launch the actual Godot `.exe` (not `_console.exe`) with `--verbose --headless --audio-driver Dummy`
(omit `--headless` for WASAPI) and inspect both stderr and native exit code.

### Current exit attribution (#1570)

Confirmed on pinned Godot `4.7.2.stable.mono.official.ed1daf0bf`: `AudioServer::stop_playback_stream`
schedules deferred deletion via mixer + main-thread cleanup, and shutdown clears buses without
draining pending entries (`SafeList::maybe_cleanup`), explaining timing-dependent `AudioStreamWAV`/
`AudioStreamPlaybackWAV` ObjectDB warnings (`refcount 1`) on immediate exit even when project
disposal completes cleanly. C# `GodotObject.IsInstanceIdValid` also recreates managed wrappers
during pending native deletion (use GDScript `is_instance_id_valid` in probes). Broader native
shutdown warnings/crashes remain **Unknown** (`#1716` closed `not_planned`, not a confirmed fix).
Full `#1410` and `#1570` run tables and retained failures live in
[Historical Host Verification Records](../evidence/host-verification-records.md#audio-resource-lifetime--historical-runs-1410--1570).

### Native 9A observation

Historical ADR 0010 9A native input/accessibility witness (`engine_input_accessibility_observation.gd`)
moved to [Historical Host Verification Records](../evidence/host-verification-records.md#native-9a-observation);
current remapping and Menu precedence checks live in [Input Remapping](../godot/input-remapping.md#reproduce-the-installed-controls).

---

## Ordinary Opening, Title and Witch

Use the current [four-role media selection](../content/metadata/selection.json), the manual save
profile and the [isolated Debug entry launcher](debug-port.md#launch-and-operate). From the
repository root, use a fresh external `$runs` child and an unused port:

```powershell
python remake/tools/debug_dev.py --entry --journey --foreground --port 42332 --run-dir "$runs/entry-review"
python remake/tools/debug_client.py 42332 "observe host" "observe slots" "observe name"
```

Use the installed bindings and a complete mouse gesture. Read the state after each transition,
including the page, selection, held input and release barrier. Collect only the state, input,
projection and errors needed for the case.

| Case | Sequence and checks |
| --- | --- |
| Ordinary opening and return | With the registered Opening package, let it complete once or use the shown Skip binding/button, according to the changed path. Require Title to wait for a fresh activation. Start the Witch greeting and return with Back. Compare the opening outcome and confirm the same process stays at Title. |
| Witch greeting and Settings | Read the greeting using Confirm. In a separate pass use the shown Equipment binding to reach the Witch actions. Observe that reading and action phases are distinct. Open Settings from its action, use Back, and check the same caller owns the next fresh input. |
| Witch save-check default and Continue | Compare a fresh namespace and one with an admitted primary. Seed the latter with `--fixture-slot` and `--entry --journey` as described in the [launcher owner](debug-port.md#launch-and-operate), or reuse an exited disposable journey. Check default focus after the save check, prompt, selected row, hero recognition and farewell, then restored play. Back from the prompt or history must return to its documented parent. Use the [history and recovery method](#numbered-save-main-state-and-input-checks) for damaged or backup-only history. |
| Entry diagnostics and locale | Use the cold [reading-size case](#entry-and-host-reading-size-cases) for a malformed Opening selection. Compare English and Simplified Chinese through ordinary Settings. For missing entry translation, use a disposable catalog selection or omit the overlay in the affected run. Check the readable English line and the diagnostic on the enabled route. The [entry media owner](../content/presentation-assets.md#witch-continue-entry-bank-2255) identifies the separate catalog. |

F1 in [DesignPreview](../../game/probes/previews/README.md#scene-ownership) starts at Title and
uses a single disposable preview file. Use it for the right-column review and use ordinary Main
for pre-title playback or numbered history. Opening and Continue observations are retained in the
[opening records](../evidence/opening-session-lifecycle-records.md) and the
[composed route](../evidence/opening-loop-acceptance.md).

## New Game name and final Start

Use the [ordinary entry launch](#ordinary-opening-title-and-witch) with an empty disposable history.
At the Witch, select New Game and a writable destination. Read `observe slots` and `observe name`
at the transitions. For the bounded native typography and storage sample, use `reading-entry` or
`reading-slot-history` under [Entry and host reading-size cases](#entry-and-host-reading-size-cases).

| Check | Input and expected observation |
| --- | --- |
| Selection and name | Choose an empty row. Confirm the picker has published nothing. Observe the visible default for a blank draft. Type an unsupported character or an overlength draft. Enter must leave the inline refusal and the editable draft. Test the same boundary with Simplified Chinese installed. |
| Back and fresh Start | Type a valid name, Escape to history, choose the same destination and read the draft. Enter opens Difficulty. Confirm a row to open Final Start with Back selected. Confirm Back to verify the difficulty draft, then return to naming and verify the name and slot bytes. Return to the prompt and use a fresh input to select Start and save. Verify the saved name and one mounted Map3 session with usable input. |
| Overwrite or refusal | Use the registered disposable occupant from the history method. Check the named destination, planned consequence, and unchanged bytes after Back. Follow the [protection and recovery method](#slot-protection-and-recovery) for protected occupants. |
| Entry work and cover | Observe the loading projection and ownership during a detached read. Exercise Back only while cancellable. On the write route, watch for continued ownership during publication and the typed refusal if the selected case fails. Compare the old session identity on an aborted replacement and check that a returning held gesture cannot advance the next page. |

[Initial Save lifecycle](../application/opening-session-lifecycle.md#slot-name-and-initial-save-design-1443) ·
[Earlier entry drivers and their limits](../evidence/host-verification-records.md#earlier-entry-observers) ·
[Confirmation timing record](../evidence/presentation-agreement-records.md#entry-confirmation-observation)

## Difficulty trial

Use the [isolated Debug setup](../development-and-verification.md#locked-net-workflow) and
[entry journey launcher](debug-port.md#launch-and-operate) with the registered four roles and
no Mods. Set `$runs` to the assigned external task root. Quit each instance before starting the next.
For a hands-on trial from the checkout root use a fresh pair of directories.

```powershell
& python -X utf8 remake/tools/debug_dev.py --entry --journey --foreground --port 42336 --run-dir "$runs/strategy"
& python -X utf8 remake/tools/debug_dev.py --entry --continue-journey "$runs/strategy" --foreground --port 42336 --run-dir "$runs/resume"
```

1. Skip the opening with E. Press Enter at Title, then E to reach the Witch menu.
   Choose New Game, a slot and a name. Enter opens **Difficulty** with Normal selected.
   Up wraps to Super. Confirm, then confirm Back to review the draft.
   Confirm again, then Down, Enter starts and saves. In the second process Continue
   that slot. At free movement press Escape. Settings starts selected and the next
   row shows **Next battle** Super. A replacement New Game starts on Normal again.
2. For a one-step battle trial, add `--fixture-slot $fixture` to a fresh first launch.
   Prepare `slot1.json` at the [tower approach](#numbered-save-location-and-activity-2477)
   **before** stepping north. Use the registered empty-Mod `FrozenCampaignSelection`
   and reviewed pins for `OpeningNewGameReader` and `OpeningRestoreReader`.
   Use seeds 305441741 and 305397760, initialized party and custody, 60 gold, Map3
   refuge, Map40 (14,13), facing 0, speed 32 and the slot 7 flags. In the fixture only,
   use a copy of the initial party policy with `EnemyTargeting.Focused` (1). Write
   `CaptureFieldSnapshot` as a v11 `FieldSnapshotRecord` via `OpeningSaveJson.WriteRecord`.
   Continue, open Difficulty and check that no row is marked. Down twice moves from Normal
   to Ouch. Confirm, Down and Apply. Resume and step north. Check Ouch in Battle01.
3. Load the original slot. Repeat the proposal but Back twice to cancel. Step north.
   At Movement check Focused (test) for both values. Choose Hard and Apply. Save
   separately in slot 2. In a fresh process Continue slot 2. Check **This battle**
   Focused (test) and **Next battle** Hard. Resume and press Enter to open ActionChoice.

**Confirmed in native Debug for #3033.** Registered four roles, no Mods, isolated saves,
1600×900 and 1920×1080, English and Simplified Chinese. Synthetic keys, mouse and remapped
pad (East Confirm, South Back) exercised four-row wrap, draft retention, Back, right-click,
Apply, held Confirm, focus-loss signal and resize during a click. English Super wrote
v13/4 and resumed at Map3. Ouch then wrote v14/5. Chinese replacement defaulted to
Normal, kept its draft through slot Back and started Hard in a separate slot (v13/3).
The one-step comparison gave Ouch versus Focused. The original v11 bytes stayed intact.
Cold v15 (1/3) resumed round 1, ally-2 at (7,18), queue cursor 0. Enter opened ActionChoice.
Inspection and move preview disabled editing. A changed or locked slot left the mounted
session, revision and choices intact. Backup Cancel preserved play, explicit recovery
restored the mixed battle. The English v8 field showed Normal (legacy) until explicit Apply.
See [preview findings](../godot/ui-scene-review.md#2-new-game-name-and-slot-choice).
Two runs reported 2 or 4 ObjectDB instances at exit. Their cause, physical controller feel
and natural campaign frequency are unverified.

### Earlier two-choice trial

**Confirmed in native Debug** with a 1600×900 client, English and Simplified Chinese,
synthetic keyboard, mouse and pad input (East Confirm, South Back). In this controlled
start both runs restored Focused active and legacy Normal next, round 1, ally-2 at (7,18), queue cursor 0 and the captured
battle data. Inspection and movement preview disabled the row. Controlled campaign
startup was also read-only. The [dedicated preview](../../game/probes/previews/README.md)
showed the Witch column with distinct selected and focused rows and the disabled strategy
below Settings over the F4 battle via F10. After adjusting Chinese line breaks the picker
fit seven lines above both buttons and the mapped footer at the fixed 36/29 sizes.
The connected journey supplies the editable battle example. Physical controller feel,
player preference and natural battle frequency remain unverified.

## Entry and host reading-size cases

Use the Debug adapter, the current game's four-role private-media selection, and the
existing unshown Windows desktop runner with Dummy audio. Select a distinct, external
disposable save location and a fresh ignored output file for each observation. The production
probe uses ordinary InputMap actions and reports size from the native display server and the
current viewport. Pass it as the Godot script. [Debug environment](debug-port.md#development-default) · [Tracked probe](../../game/probes/host_ui_observation.gd)

```powershell
& $env:GODOT_BIN --path remake/game --audio-driver Dummy --max-fps 120 --script res://probes/host_ui_observation.gd --log-file $godotLog @startArgs
```

Set `SF2_HOST_UI_OUTPUT` to the ignored JSON receipt and `SF2_HOST_UI_CASE` to one of the
cases below. `SF2_SAVE_ROOT` selects the external save directory. `SF2_SAVE_NAMESPACE` starts with
`issue2457-`. Preferences are ordinary editable `input.json` files with `formatVersion` 1,
language en or zh-CN, `musicVolume` 57, `runInBackground` true, `reducedFlash` true, `textMode`
instant and `charactersPerSecond` 77. Turn on `showDebugDiagnostics` for the System case.

| Case | Fixture and exercised boundary |
| --- | --- |
| `reading-entry` | English and empty slots. Use ordinary startup with no custom arguments. Skip to title, read the Witch greeting and choose New Game. Back from the editor and confirm a new disposable slot. |
| `reading-slot-history` | Simplified Chinese. Copy the English case's production-written slot 1 into a fresh namespace and write a malformed disposable `slot2.json` beside it. Use ordinary startup. Cancel the named slot 1 overwrite, open the protected slot 2 refusal, then open the corrupt slot from Witch Continue. Compare both files before and after. |
| `reading-host` | Use the English diagnostics preference and pass the `--private-campaign-start` option with the tracked showcase fixture. Enter System through the persistent Menu button. Visit diagnostics, Help, keyboard binding capture and review, and root Reset. Cancel the staged reset draft, Apply a Reduced Flash change, and open undersized-window recovery and its Quit panel before restoring Settings. Read the live Save offer and its reason if unavailable. |
| `reading-cold` | Reuse the System namespace after Apply. Point `SF2_PRIVATE_OPENING_CONTENT` at an ignored file containing an empty JSON object to trigger the production opening diagnostic. Enter the Witch's Settings normally and read the cold-loaded preference. |

For the System case pass the user-argument delimiter before the startup option. The
controlled start is [slade-join.json](../../tools/showcase_starts/slade-join.json).

See the [four case results and failures](../evidence/host-verification-records.md#entry-and-host-reading-sizes-2457).
For format-1 compatibility use the [fixed reading preference cases](#fixed-reading-preference-2457).

## Numbered-save Main state and input checks

Use [ordinary Main](../../game/Main.tscn) in a dedicated native root window to check paging,
protected writes, backup repair and recovery under an actual client resize. The
[page contract](../godot/host-ui.md#numbered-save-history) defines the actions. Keep the
functional run free of screenshots.

### Sample setup and reset

Use the [ordinary startup environment](#ordinary-host-startup), matching four-role media
and the Debug adapter. For slot 2 follow the [marked campaign method](#difficulty-trial)
with the original crossing, default party policy, 60 gold, Map3 (32,13), facing 1, speed 32,
Map3 refuge and flags 0–2, 32–34, 66, 67, 80, 600, 602, 603. Settle sprites and simulation
before capture. The older observer's `seed` produces an unmarked record.

Give each run a fresh external `ui-host-review-*` save namespace, format 1 preference
(`en` or `zh-CN`, default Escape menu), isolated app data, TEMP, logs and receipts.
Launch Main without direct-start arguments. Use a visible client for physical picking.
For automated input on the [hidden desktop](../../tools/debug_desktop.py), set
`SF2_HOST_UI_OUTPUT` to a fresh absolute JSON path, select `SF2_HOST_UI_CASE` below and append
`--script res://probes/numbered_save_review.gd` to this repository-root command. Leave stills off.

```powershell
& $env:GODOT_BIN --path remake/game --resolution 1600x900 --max-fps 120 `
    --audio-driver Dummy --log-file $godotLog
```

- `stage` (English) cold Continues 2 through the Witch. Menu → Save creates 3–7 and
  overwrites 7 once. Preserve this healthy baseline with its backup. Slot 1 remains empty.
- `paging` uses healthy copies ending at 2, 6, 7 and 8 (create 8 through Menu → Save).
  Repeat in both languages for Continue, New Game and Save. Check hidden arrows on 1/1.
  From 6 hold Right to 7. Check the last-page boundary and select 8 when present.
  Back from naming or Cancel from overwrite restores 7. Return with D-pad Left to 6
  and click both arrows. Verify visible selection, fixed number, hints and unchanged bytes.
- `continue` and `save` use separate copies of the seven-slot baseline. Replace only
  primary 7 with the single UTF-8 byte `{`. Close each owned window before the next run.

### Routes and acceptance

| Production route | State and input acceptance |
| --- | --- |
| Title → Witch → Continue → Right → slot 7 | Read the second page and Previous action. Verify the actual damaged-primary reason, backup identity and Cancel-first prompt. Cancel restores slot 7 with both files unchanged. Go left to 6, right to 7, reopen the prompt and explicitly recover. Compare the installed primary and retained backup to the original backup bytes, then check the restored field progress and usable control. Use a fresh copy for the write review. |
| Continue slot 2 → field → Menu → Save → Right → slot 7 | Read the protected-write reason and fresh-slot action. Back restores slot 7 on page 2, then the Save row in Menu, then field control. File bytes stay unchanged. On page 1, slot 6 shows the separate Cancel-first overwrite and its backup consequence. Cancel preserves bytes and selection. Confirm Save and Return on the reopened prompt and check that the previous slot 6 primary becomes its backup and the saved acknowledgement returns to the field. |
| Continued field → Menu → Save, with page 2 selected | On a desktop that can fit a decorated 1600×900 client, shrink the actual window to an undersized client such as 1280×720. Read actual client/mode, pause and visibility from the running host. Only recovery owns input. Open Quit, verify Cancel starts selected, then cancel and choose Restore Window. Require actual supported readback, the same session, Save page and row, unchanged revision and files, and fresh input before activation. A pointer press started before resize must expire. |

Use the existing host readback and check the running client, paused state, selection and
save bytes at the relevant transition. For visual review, use the
[dedicated preview](../../game/probes/previews/README.md) and
[preview visual rules](../development-and-verification.md#dedicated-ui-preview-visual-review).
The [completed Main observations](../evidence/host-verification-records.md#numbered-save-main-state-and-input-checks)
retain the original driver and its old page-order assumptions.

#### Earlier sample package selections

Several pinned observers use the package selections from the older numbered-save sample.
After loading local configuration at the repository root, select the exact matching inputs
for the source revision. When a downstream recipe specifies a different world/scenes package,
substitute that package for `$package` and retain the paired entry/opening selections it names.

```powershell
$ErrorActionPreference = 'Stop'
. ./local/private-inputs.ps1
$package = Join-Path $env:SF2_SHARED_INPUT_ROOT 'derived/issue2282/buff-v1'
$env:SF2_PRIVATE_EXPLORATION_CONTENT = Join-Path $package 'world.json'
$env:SF2_PRIVATE_BATTLE_SCENE_CONTENT = Join-Path $package 'main-scenes.json'
$env:SF2_PRIVATE_ENTRY_CONTENT = Join-Path $env:SF2_SHARED_INPUT_ROOT 'derived/issue2255/witch-entry-v1/entry.json'
$env:SF2_PRIVATE_OPENING_CONTENT = Join-Path $env:SF2_SHARED_INPUT_ROOT 'derived/issue2252/pre-voyage-opening-v1/opening/opening.json'
$env:SF2_ENTRY_DISPLAY_CATALOG = Join-Path $env:SF2_SHARED_INPUT_ROOT 'derived/issue2255/witch-entry-v1/entry.zh-CN.json'
foreach ($file in Get-ChildItem -LiteralPath "$package/opening-inputs" -Filter 'SF2_PRIVATE_*.json' -File) {
    [Environment]::SetEnvironmentVariable($file.BaseName, $file.FullName, 'Process')
}
$env:SF2_DISPLAY_CATALOG = Join-Path $env:SF2_SHARED_INPUT_ROOT 'derived/issue2266/catalogs-v1/world.zh-CN.json'
if (![IO.Path]::IsPathFullyQualified($disposableSaveRoot) -or
    !(Test-Path -LiteralPath $disposableSaveRoot -PathType Container)) { throw 'Select an external disposable save root' }
$env:SF2_SAVE_ROOT = $disposableSaveRoot
```

## Numbered save location and activity (#2477)

The [historical probe](../../game/probes/engine_save_slot_summary_observation.gd) assumes the earlier More/Previous rows. It opens the normal
opening, title, Witch Continue and numbered Save views in the Windows background desktop.
It uses two disposable `issue2477-*` namespaces with the same eight production-readable
records and the corresponding language preference. The English session exercises publishing and the Chinese session
continues the battle. Both measure the normal and near-4K clients without capturing images.

For fixture preparation, use the selected `OpeningNewGameReader` and `OpeningRestoreReader` with
game rules. For these historical fixtures use the prepared
opening data with legacy choice 0 for v1. A fresh player Start writes v13. Prepare v8 using settled legacy field starts,
ordinary presentation acknowledgements as needed, and `CaptureFieldSnapshot`. Capture the battle
from the tower exterior at (14,13) by stepping north with Battle01 armed and its opening already
seen. Advance to eligible player input and observe the looped battle music history. Serialize
with `OpeningSaveJson.WriteRecord` and preflight each file through the production record reader
and `SaveRecordRestore.Restore`.
Use a named protagonist `WWWWWWW`, level 1 and `2026-01-01T02:30:00Z` for all eight files.

| Slot | Production record and controlled landing |
| --- | --- |
| 1 | v1 New Game, ordinary start |
| 2 | v8 Granseal (32,13), F0/F32/F501/F600/F603/F609 |
| 3 | v8 outside Granseal (29,32), slot 2 flags plus F502 |
| 4 | v8 near Hawel (6,6), slot 3 flags plus F503/F612 |
| 5–6 | v8 New Granseal overworld (29,53) and (62,49), F0/F32/F508/F700/F701/F702/F705/F706/F707 |
| 7 | Battle01 continuation from the Map40 approach, F0–2/F32–34/F401/F451/F600–605/F607/F608 |
| 8 | v8 inside New Granseal (11,22), same flags as slots 5–6 |

Prepare `issue2477-en` and `issue2477-zh` under the same disposable save root with their
respective saved language preferences. Set `SF2_2477_LOCAL_TIME` to the OS local rendering of
the fixture timestamp. `SF2_HOST_UI_OUTPUT` selects the bounded JSON receipt. Keep the save
root, explicit preferences and outputs in disposable run storage and use the project's normal
private-media selection. Pass the probe as the Godot main script and use the existing
[background desktop runner](../../tools/debug_desktop.py). Keyboard, gamepad and pointer events
target that task window. The observer compares the displayed rows, session identity and revision,
as well as the actual primary and backup file bytes.

See the [completed location witnesses](../evidence/host-verification-records.md#numbered-save-location-observation-2477).

## Tristan save location (#2804)

Use the locked Debug adapter and the
[four-role selection](../quickstart.md#1-restore-checkout-configuration-read-only-private-media).
Follow the [numbered-record recipe](#numbered-save-location-and-activity-2477) with the selected `OpeningNewGameReader`, game rules, and settled field starts. Use the New Game
party, Bowie, F0/F32/F399/F700, facing Up, field speed 32, the default map palette, and
Tristan as the refuge. Use sequence 1 and the Unix epoch timestamp. Add the route flags below.

| Slot | Landing | Additional flags |
| --- | --- | --- |
| 1 | Map15 (31,30), first visit | — |
| 2 | Map15 (12,16), rainy revisit | F479/F480/F529/F530 |
| 3 | Map0 (14,30), shrine exterior | F479/F529 |
| 4 | Map1 (10,31), shrine interior | F479/F480/F529/F530 |
| 5 | Map35 (4,14), Tristan caves (unknown in the original #2804 observation) | — |

Capture the v8 records with `CaptureFieldSnapshot`, serialize with `OpeningSaveJson.WriteRecord`,
and read and restore them with `OpeningSaveJson.ReadRecord`, `OpeningRestoreReader` and
`SaveRecordRestore.Restore`. Check the restored landing and byte-identical recapture. The
first two slots use `ms-map15` and `ms-map15-flag530`, respectively.
Use separate serial processes for creation and cold restore under a 2 GiB Job limit.

Place the same bytes into the `issue2804-en` and `issue2804-zh` profiles in an external disposable
`SF2_SAVE_ROOT`. Set their format-1 preferences to en and zh-CN, respectively, with
`runInBackground: true` and `textMode: "instant"`. Set `SF2_HOST_UI_CASE=tristan` and
`SF2_HOST_UI_OUTPUT` to a fresh receipt. Under the [native background launcher](field-programs.md#native-guidance-launcher),
launch Godot with these arguments and no direct-start operands.

```text
--resolution 1920x1080 --audio-driver Dummy --max-fps 90 --script res://probes/engine_save_slot_summary_observation.gd
```

The probe reads the live row buttons in Witch Continue and field Menu → Save. It continues
slot 1 in English and slot 2 in Simplified Chinese, checks both landings, and compares primary
and backup bytes before and after each language. Run against the baseline and the repaired
adapter with the same files. See the [observed results](../evidence/host-verification-records.md#tristan-save-location-observation-2804).

## Late save locations (#3028)

**Confirmed in native Debug.** With the [registered roles](../content/metadata/selection.json),
reviewed pins and no Mods, the Save heading, saved message and numbered rows in Save,
Witch Continue and System Load used the following names. The intervening overwrite prompt
identified the slot. Battle headings and saved messages also kept round 1 and Peter.

| Controlled record | English | Simplified Chinese | Independent readback |
| --- | --- | --- | --- |
| v8 legacy Normal, post-crash Map37 | Nazca Ship | 纳斯卡飞船 | (8,12), then (9,12) after Right and another Save |
| v14 Hard, Map63 | Magic Tunnel | 魔法隧道 | (37,57), Exploring |
| v15 Super, Battle43 | Ancient Tower | 古代之塔 | Map59, Movement at (14,16), player input |

Use the [isolated launch](../development-and-verification.md#locked-net-workflow) and
[verify each connection](debug-port.md#verify-the-operating-connection) before input.
Prepare disposable slots 1–3 with the reader, pins and seeds from the [difficulty trial](#difficulty-trial).
Use the initialized party, 60 gold, speed 32, Up, text settings (2,0,0), base palette restored,
step counter zero and the indicated party policy. Settle presentations before capture.

1. Start Map37 (9,12), Map45 refuge, F0/32/399/436/440/442/443/534/700/999.
   The initializer places Bowie at (8,12).
2. Start Map66 (40,8), Map56 refuge with
   [NorthFlags](../../tests/Sf2.Remake.Engine.Tests/MagicTunnelAccessTests.cs). Step north once.
3. Use the [tower stairs](../../tests/Sf2.Remake.Engine.Tests/Battle42OutcomeTests.cs)
   at Map60 (8,52) with extra flags 443/493/542, Bowie at 80 HP and 100 Defense,
   Map56 refuge. Step north once, reach player Movement and observe the area 0 battle music.
   Keep Super for both the active and next battle.

Serialize the field or battle capture with `OpeningSaveJson.WriteRecord` at sequence 1
and Unix epoch. Check `ReadRecord` and `SaveRecordRestore.Restore`. In the 1920×1080
background client use Continue or Load, System → Save → same slot → Save and Return.
Read the English writes in fresh Chinese processes and the Chinese writes in a fresh English
process. Check `observe slots` for the actual message and button text and `observe state`
for the new session and landing. The final read kept all three primary files byte-identical.

**Limits and retries.** Direct tunnel initialization left an action pending. The one-step entry
settled it. One Load observation sampled the prior session. Two immediate ship menu attempts
could not select Save. Waiting for the replacement session and an allowed field offer after
movement resolved these checks. One clean exit warned of two leaked ObjectDB instances.
The cause is **Unknown**.

**Projection coverage.** A separate managed check used the
[location selector](../../game/src/Localization/SaveLocationNames.cs) against the selected
definitions and checked the keys in both PO files. It sampled every map and encounter.
Only scene-only Map64 and unsavable Battle00 returned the unknown key in that sample.
The same fallback applied to missing IDs, unbound campaign data, a missing encounter binding
and unassigned Map41/75 coordinates. Map63 (17,2), (21,26) and (37,57) all read Magic Tunnel.
On Map75, `OriginalMapTraversal.TryMove` from (48,16) and (3,27), stopping at warp tiles,
kept the two regions separate. These checks cover name selection. Native saves at every
location and a continuous campaign remain **Unknown**.

## Slot protection and recovery

Use the [numbered-save sample](#numbered-save-main-state-and-input-checks) to check backup
identity, return and byte preservation. A fresh production pair in disposable storage
supports the missing-primary control. Copy it before removing the disposable primary.
For a corrupt-primary control, replace only the copied primary with `{`. Record the original
backup and secondary slot bytes, the actual diagnostic, reading and action bounds, then
Cancel and compare. Reopen and recover explicitly. Compare the repaired primary and retained
backup to the original backup and the attachment to a separate healthy Continue of the same
record. Use the [historical #1769 recipe](../evidence/host-verification-records.md#slot-recovery-and-overwrite-at-1080p)
for the earlier standard-size stress assertions.

Use the registered Galam town world with its paired entry, scene and opening inputs, the Debug
adapter and a fresh disposable save namespace. Use instant text in English or Simplified Chinese.
Create one v1 `new-game` record through ordinary Witch New Game and keep it as the seed. To build
the cases below, copy that record, set the header slot to the destination number, and recompute
the envelope checksum after editing the decoded payload. For damage, write the single UTF-8
byte `{` in the synthetic primary. Drive the following choices through ordinary Main.

| Slot | Primary / backup | Expected selection |
| --- | --- | --- |
| 1 | Decodable record with differing rule identity / matching seed | Continue reports `save-incompatible` and has Back. Save shows the incompatible overwrite with Cancel first. New Game shows the consequence at final Start with Back first. |
| 2 | Absent / absent | Continue shows Empty and Back. New Game and Save can select it. |
| 3 | Format version 99 / matching seed | Continue reports `save-version` with Back. Write entry also offers a fresh numbered slot. |
| 4 | Damaged / decodable record with differing rule identity | Continue and write entry report `save-malformed`. Write entry offers Back and a fresh numbered slot. |
| 5 | Damaged / matching seed | Continue offers explicit Recover Backup, with Cancel first. Recovery restores playable progress and replaces only the primary with the exact backup bytes. |
| 6 | Matching seed / format version 99 | Continue can load the primary. Write entry shows the backup's diagnostic and a fresh-slot action. |

Use the registered controlled Galam `return-writer` start copied into worktree-local scratch
to reach a settled field without replaying the route. Open Menu → Save. Compare primary and backup
bytes before and after canceling slot 1. Confirm an overwrite and compare the displaced file to
the original primary byte-for-byte. Save to slot 1 again and check that the displaced copy
survives ordinary backup rotation. In a fresh copy, put a directory at `slot1.lock` to force an
early storage failure. Confirm the overwrite and verify the storage diagnostic and unmodified
primary and backup. For the New Game path, choose Create a New Save from the format error,
check the name entry, cancel, then overwrite slot 1 through the final Start confirmation.

## In-game Load cases

Reproduce the current Load decision by settling the controlled start below with matching
private content. Save a disposable destination, move and enter System → Load. Cancel the
dirty warning, then revisit and cancel in history. Compare session and selection. On
isolated copies exercise changed file, unsupported version, incompatibility, corruption,
backup Cancel/recovery and a healthy replacement. Check fresh input after release.
For battle, make the slot at actual player Movement, cover ActionChoice by clicking the
top-right Menu for refusal, and compare the restored battle snapshot at the saved boundary.
For story, face and Talk to the NPC and use the visible Menu to cover the reader. Confirm
the Load reason and release before resuming text.

### Inspect after an uncertain write

Use the Windows Debug [Design Preview](../../game/probes/previews/DesignPreview.tscn)
with the registered four roles and no Mods on a hidden desktop. Give it fresh isolated
AppData, TEMP and saves per case. Set `SF2_HOST_UI_CASE` as below and `SF2_HOST_UI_OUTPUT`
to a new absolute JSON file in the run directory above AppData. Launch with
`--resolution 1600x900 --audio-driver Dummy --max-fps 60 --script res://probes/ingame_load_observation.gd -- --campaign-assets --lang en`.
Script mode needs the campaign opt-in to seed mock slots. For blocked writes the
[observer](../../game/probes/ingame_load_observation.gd) holds a mock primary open
for reading during replacement, then releases it at `save-uncertain`.

- `inspect` compares ordinary Load with Inspect on Map3. Leave 8 and 1 pending. Inspect 1 and turn
  the page. Choosing 8 must still require its own inspection. Check default Cancel on
  recoverable 7 and valid 2, then explicit Load of 2 to Map19 against session, revision,
  progress and the original primary and backup bytes. Leave another write pending, talk
  to the NPC and use Menu → Quit. Inspect must allow review, refuse replacement and
  release Quit without advancing the dialogue.
- `inspect-witch` blocks recovery of 7 from Witch Continue. Inspect and load 2 without a
  discard prompt. Check Map19 and byte-identical originals.
- `inspect-witch-success` recovers 7 directly. `inspect-witch-retry` blocks 7 twice,
  inspecting it after each failure, then recovers it. Both must reach Map26 and
  replace only the primary with the exact backup bytes.

For each blocked Witch recovery, check that orphan nodes do not increase and the Witch
still has no session. Capture stdout and stderr through exit. Use `--verbose` before
`--script` to identify orphan names. Check for CanvasItem, texture, font, ObjectDB
and off-tree path errors independently of the JSON report and exit code. A rejected
field restore can free the battle view before it enters the tree, so the view creates
its auxiliary HUD and icons in `_Ready()`.

### Trial progress

Use the Windows Debug setup and [observer](#inspect-after-an-uncertain-write) above with
`SF2_HOST_UI_CASE=trial-progress`. Launch Main without the preview's `-- --lang en` arguments.
Under the report directory, select a fresh `SF2_SAVE_ROOT` and an `issue3135-*` namespace.
Set `{"formatVersion":1,"language":"en","runInBackground":true}` in the namespace's
`sf2-preferences/input.json`. Prepare three disposable numbered records under `sf2-opening`
with the registered campaign, its reviewed pins and no Mods. Use `OpeningNewGameReader` with
seeds 305441741 and 305397760 and the initialized party. At each first player Movement,
submit the matching battle music observation and require a successful `QueryBattleSave`
and `CaptureBattleSave`. Write each `BattleSaveRecord` with `OpeningSaveJson` and check restore.

1. Start on Map23 (30,24) with the [early flags](../application/battle19-village.md#check-ordinary-entry-and-the-v6-record),
   walk Right and accept the invitation. Capture Battle44 before servicing any clock steps.
2. Encode the same detached data with `FairyWoodsSteps = null` for an untimed legacy attempt.
3. Use the [Map57 approach](battle-save.md) at (8,14) for an ordinary Battle01 turn.

Continue slot 1. Check the complete saved turn before and after clock steps, including the
unchanged revision. Compare Quit wording and Load's default Cancel. Block one overwrite,
Inspect slot 2 and cancel. Save twice, reopening Menu before another step on each return,
then Load the second save. Check both untimed controls and ordinary action selection.
Keep all saves, reports and logs private.

**Confirmed on controlled records** in Windows Debug for [#3135](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3135).
Witch Continue mounted v19 at zero. At revision 0, steps alone changed the prompts at 15, 26
and 37 steps, all within the first displayed second. Inspect defaulted to Cancel and preserved
the original records. The second publication left 26 steps in the primary and 15 in the backup.
Load restored the 26-step turn exactly. Both v9 controls stayed clean until ordinary input.
This check starts from prepared records and makes no claim about a continuous campaign run.

### Historical Load driver and fixture

The script below preserves the #2286 case inputs. The pinned driver expects the earlier
Menu routing. A legacy F10 preference restores its base-level key, while the current
ActionChoice and text cover checks use the pointer as above. For verbatim executable replay
select the [accepted #2286 revision](../evidence/host-verification-records.md#in-game-load-observation-2286)
and its packages.

For historical replay, use the SDK/Godot and immutable `issue2282/buff-v1`, `opening2252`,
`witch2255` and `catalog2266` inputs from [Earlier sample package selections](#earlier-sample-package-selections).
The observer creates a production slot in its disposable namespace and modifies only that copy.
Build the Debug adapter with `UseSharedCompilation=false` and `nodeReuse:false` after loading
`local/private-inputs.ps1`; use the [locked SDK workflow](../development-and-verification.md#locked-net-workflow).
Import the changed PO resources with the selected editor only when stale. Start from the repository
root and use the historical package selection through `$env:SF2_SAVE_ROOT`.
Set `$disposableSaveRoot` to an external validation directory, never player storage. Then run:

```powershell
function Invoke-InGameLoadObservation {
    param([ValidateSet('field','battle','story')][string]$Case='field',
          [ValidateSet('en','zh-CN')][string]$Language='en')
    $space = "issue2286-$Case-$Language-$([guid]::NewGuid())"
    $run = (New-Item -ItemType Directory -Path "local/issue2286/$space" -Force).FullName
    $env:SF2_SAVE_NAMESPACE = $space
    $save = Join-Path $env:SF2_SAVE_ROOT $space
    New-Item -ItemType Directory -Path "$save/sf2-opening" -Force | Out-Null
    $prefs = (New-Item -ItemType Directory -Path "$save/sf2-preferences").FullName
    @{formatVersion=1; language=$Language} | ConvertTo-Json |
        Set-Content -LiteralPath "$prefs/input.json" -Encoding utf8NoBOM
    foreach ($name in @('APPDATA','LOCALAPPDATA','TEMP')) {
        [Environment]::SetEnvironmentVariable($name,
            (New-Item -ItemType Directory -Path "$run/$name").FullName, 'Process')
    }
    $env:TMP = $env:TEMP
    $env:SF2_HOST_UI_CASE = $Case
    $env:SF2_HOST_UI_OUTPUT = Join-Path $run 'native.json'
    $env:SF2_HOST_UI_STILLS = ''
    $env:SF2_HOST_UI_START = Join-Path $run 'start.json'
    $start = @{map='map-3'; player='entity-0'; position=@{x=32;y=13}; facing=1; speed=32;
        flags=@(0,1,2,32,33,34,66,67,80,600,602,603,609,610)}
    if ($Case -eq 'story') { $start.position.x=28 }
    if ($Case -eq 'battle') {
        $start=@{map='map-57';player='entity-0';position=@{x=8;y=14};facing=3;speed=32;
            flags=@(0,1,2,32,33,34,66,80,401,451)}
    }
    @{start=$start} | ConvertTo-Json -Depth 8 |
        Set-Content -LiteralPath $env:SF2_HOST_UI_START -Encoding utf8NoBOM
    & $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --path remake/game `
        --script res://probes/ingame_load_observation.gd --log-file "$run/godot.log"
    if ($LASTEXITCODE) { throw "Load observation failed: $Case / $Language" }
}
Invoke-InGameLoadObservation -Case field
Invoke-InGameLoadObservation -Case field -Language zh-CN
Invoke-InGameLoadObservation -Case battle
Invoke-InGameLoadObservation -Case battle -Language zh-CN
Invoke-InGameLoadObservation -Case story
```

Run serially in the owned project; each process has a 55-second deadline and exits itself. One
existing content admission per process, a few small save copies and selected state samples suffice.
There is no acquisition, image capture or frame-history export. Keep reports/logs below 64 MiB and
reassess on unexpected growth; no large processing run is required.

See [completed Load observations and failures](../evidence/host-verification-records.md#in-game-load-observation-2286).

## Finite host Menu cases

Choose [Menu precedence](../godot/input-remapping.md#bounded-ordinary-input-observation)
for current default entry and child Back, [native Settings](#native-settings-focus-and-gui-picking)
for the current draft and Help checks, and the [Main sample](#numbered-save-main-state-and-input-checks)
or [location observation](#numbered-save-location-and-activity-2477) for current slots.
The ordinary production state and byte checks are the acceptance boundary for these routes.

### Historical host driver

The following preserves the finite #1688 arguments and fixtures for the
[recorded implementation](../evidence/host-verification-records.md#finite-host-menu-observation-1688).
The older cases send F10 and expect their contemporary page and typography shapes.
The targeted routes above use current input and presenters.

Use the existing selected SDK/Godot installation and product content, worktree-local runtime/cache
state and a fresh external disposable `issue1688-*` namespace. Never select player slots. Run
`uv run sf2 verify adapter`; native observation also needs the existing Debug adapter build under
the [protected SDK workflow](../development-and-verification.md#locked-net-workflow).
Import the two changed PO resources with the existing editor only when their imports are stale.

The tracked [`host_ui_observation.gd`](../../game/probes/host_ui_observation.gd) mounts ordinary
`Main.tscn`, submits actual keyboard/pad/mouse events, changes the actual client dimensions and
reads existing host/session projections and control geometry. It does not set a live session,
manufacture receipts, collect frames or take screenshots. Private setup uses the existing
`StartPreVoyageLocalizationObservation` admission before any session exists, then production hosts.

After loading the checkout's ignored tool/input configuration and the current complete product-art
world/entry selections, choose a new ignored report directory and these explicit values:

```powershell
$env:SF2_SAVE_NAMESPACE = 'issue1688-fresh-run'
# SF2_SAVE_ROOT is the configured external disposable validation root.
$env:SF2_HOST_UI_CASE = 'field'
$env:SF2_HOST_UI_OUTPUT = Join-Path $runRoot 'native.json'
$env:SF2_HOST_UI_START = Join-Path $runRoot 'start.json'
# Explicit detached initial input; no active game state is edited.
@{ start = @{ map='map-3'; player='entity-0'; position=@{x=32;y=13}; facing=1; speed=32;
    flags=@(0,1,2,32,33,34,66,67,80,600,602,603) } } |
    ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $env:SF2_HOST_UI_START -Encoding utf8
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --path remake/game `
    --script res://probes/host_ui_observation.gd
```

`field` performs real slot2 writes, overwrite Cancel with direct byte equality, backup publication,
Settings Cancel/Apply, Help, Quit Cancel, recovery and retained focus. `continue` uses the resulting
namespace in a fresh ordinary title process and compares every saved progress field at attach.
`backup` uses a fresh disposable copy with a deliberately corrupt primary and the actual generated
backup. `failure` holds only that namespace's `slot2.lock` externally during publication. `title`
checks the ordinary Settings/help route; add the existing `--input-settings` override for read-only
coverage. `battle` uses a fresh local copy of the accepted Map57 Battle01 approach from the
[battle save owner](../application/battle-save-and-continue.md); it reaches battle through the real
field program and observes Movement/ActionChoice, not a fabricated direct battle profile.
`SF2_HOST_UI_STRESS=1` changes only in-memory Translation resources before admission to exercise
long reasons, descriptions, help, slot records and Quit warnings. It never changes PO files or saves.

See the [finite host records](../evidence/host-verification-records.md#finite-host-menu-observation-1688).

## Historical Host Verification Records (Moved)

Per-slice host, input, entry, localization, and pre-`#1686`/pre-vertical-menu verification logs
moved to [`../evidence/host-verification-records.md`](../evidence/host-verification-records.md)
during `#2383` Phase B1 (pre-split verbatim archive pinned at
[`c517d819`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/c517d819934f0c42ce6d442b3777d93419f7ac07/remake/docs/verification/host.md)).
All existing inbound anchors remain preserved below:

| Preserved anchor | Moved record |
| --- | --- |
| <a id="shared-visual-menu-pilot-1453"></a><a id="finite-consumer-migration"></a>`#shared-visual-menu-pilot-1453` · `#finite-consumer-migration` | [Shared visual menu pilot (#1453)](../evidence/host-verification-records.md#shared-visual-menu-pilot-1453) · [Finite consumer migration](../evidence/host-verification-records.md#finite-consumer-migration) |
| <a id="menu-pointer-observation"></a>`#menu-pointer-observation` | [Menu pointer observation](../evidence/host-verification-records.md#menu-pointer-observation) |
| <a id="diamond-focus-emphasis-observation"></a>`#diamond-focus-emphasis-observation` | [Diamond focus emphasis observation](../evidence/host-verification-records.md#diamond-focus-emphasis-observation) |
| <a id="unified-world-viewport-observation"></a>`#unified-world-viewport-observation` | [Unified world viewport observation](../evidence/host-verification-records.md#unified-world-viewport-observation) |
| <a id="window-boundary-design-observation-1455"></a><a id="later-physical-focus-human-checklist-1456"></a>`#window-boundary-design-observation-1455` · `#later-physical-focus-human-checklist-1456` | [Window boundary design observation (#1455)](../evidence/host-verification-records.md#window-boundary-design-observation-1455) · [Physical-focus checklist (#1456)](../evidence/host-verification-records.md#later-physical-focus-human-checklist-1456) |
| <a id="shared-story-dialogue-observation"></a><a id="complete-portrait-raster-observation"></a>`#shared-story-dialogue-observation` · `#complete-portrait-raster-observation` | [Shared story dialogue observation](../evidence/host-verification-records.md#shared-story-dialogue-observation) · [Complete portrait raster observation](../evidence/host-verification-records.md#complete-portrait-raster-observation) |
| <a id="party-details-observation"></a>`#party-details-observation` | [Party details observation](../evidence/host-verification-records.md#party-details-observation) |
| <a id="battle-return-and-party-status-observation"></a>`#battle-return-and-party-status-observation` | [Battle return and Party Status observation](../evidence/host-verification-records.md#battle-return-and-party-status-observation) |
| <a id="battle-status-card-observation"></a>`#battle-status-card-observation` | [Battle status-card observation](../evidence/host-verification-records.md#battle-status-card-observation) |
| <a id="logical-input-and-accessibility-adr-0010-9a"></a><a id="diamond-menu-observation"></a>`#logical-input-and-accessibility-adr-0010-9a` · `#diamond-menu-observation` | [Logical Input and Accessibility (ADR 0010 9A)](../evidence/host-verification-records.md#logical-input-and-accessibility-adr-0010-9a) · [Diamond menu](../evidence/host-verification-records.md#diamond-menu-observation) |
| <a id="battle-movement-range-observation"></a>`#battle-movement-range-observation` | [Battle Movement Range Observation](../evidence/host-verification-records.md#battle-movement-range-observation) |
| <a id="title-and-witch-entry-observation"></a><a id="title-lifecycle-investigation-1447"></a><a id="opening-new-game-observation"></a><a id="opening-save-and-continue"></a><a id="opening-field-preparation"></a><a id="finite-gameplay-feedback-observation-1454"></a><a id="opening-church-services"></a>Opening Title/Witch, `#1447`, New Game, Save/Continue, Preparation, Feedback & Church anchors | [Title, Witch, New Game, Save/Continue, Preparation, Feedback & Church Observations](../evidence/host-verification-records.md#title-witch-new-game-savecontinue-preparation-feedback--church-observations) |
| <a id="localization-pilot"></a><a id="localized-church-and-search"></a><a id="localized-entry-and-save"></a><a id="private-witch-entry-translation-pilot"></a><a id="localized-party-and-field-prepare"></a><a id="localized-battle-commands-targets-and-status"></a><a id="localized-battle-transactions-and-retreat"></a><a id="localized-story-controls-choices-and-return-notices"></a><a id="localized-semantic-battle-feedback"></a>Localization M1 & M2a–M2g observation anchors | [Localization Observations (M1 and M2a–M2g)](../evidence/host-verification-records.md#localization-observations-m1-and-m2am2g) |
| <a id="display-layer-boundary-observation"></a><a id="system-menu-observation"></a><a id="church-and-shared-save-calibration"></a><a id="church-diamond-observation"></a><a id="exploration-gameplay-menu-observation"></a>Display layer, System Menu, Church & Exploration menu observation anchors | [Display layer, System Menu, Church & Exploration Menu Observations](../evidence/host-verification-records.md#display-layer-system-menu-church--exploration-menu-observations) |
| <a id="held-battle-rate-1619-bc"></a>`#held-battle-rate-1619-bc` | [Held battle rate (#1619 B/C)](../evidence/host-verification-records.md#held-battle-rate-1619-bc) |
