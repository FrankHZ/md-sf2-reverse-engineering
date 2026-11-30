# Host and Input Verification

> - **Development & gate selection:** [Development and Verification](../development-and-verification.md) · [Quickstart Guide](../quickstart.md)
> - **Debug port & presentation owners:** [Local Game Debug Port](debug-port.md) · [Godot Host and Presentation](../godot/presentation.md)
> - **Historical host verification logs & failures:** [Historical Host Verification Records](../evidence/host-verification-records.md)

Use this entry to pick the **smallest active host/input check** for an affected Godot behavior.
This is not a blanket acceptance checklist.

- **Environment, `cwd` & Debug build:** From the **repository root**, load `./local/private-inputs.ps1`
  (or set public tool paths per [Quickstart Path B](../quickstart.md#path-b--develop-or-run-public-authored-scenarios))
  and force `$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'`. Build the Debug adapter from **`remake/`**
  (`Push-Location remake; & $env:DOTNET_BIN build game/Sf2.Remake.Godot.csproj --configuration Debug --no-restore; Pop-Location`,
  or pass `remake/game/Sf2.Remake.Godot.csproj` from the repository root). On a fresh checkout, run
  first-use Godot import from the **repository root**:
  `& $env:GODOT_BIN --headless --path remake/game --editor --import --quit`
  ([Locked .NET Workflow](../development-and-verification.md#locked-net-workflow)).
- **Background default & save isolation:** Use `remake/tools/debug_dev.py` (hidden Windows desktop,
  silent `Dummy` audio, fresh `--run-dir` outside Git) or headless probes by default; opt into
  `--foreground` / `--audio` only when physical focus, visible rendering, saved `Run in background = Off`
  pause behavior, or audio is the subject. Never point probes at real player saves.
- **Screenshots:** Prohibited in functional host/gameplay probes; necessary local ignored stills
  are permitted **only** in the [dedicated production UI preview](../../game/probes/previews/README.md)
  ([visual review policy](../development-and-verification.md#dedicated-ui-preview-visual-review)).
- **Maintenance convention:** Keep only active reusable verification routes here; record per-slice
  run logs and completed failures in the owning feature document or PR handoff.

## Choose Verification by Changed Host Behavior

| Changed host / input behavior | Minimal current check / probe | Authoritative owner |
| --- | --- | --- |
| **CLI startup flags & entry rejection** | `debug_dev.py --scenario remake/content/authored/stone-court.json` (1920×1080) + `debug_client.py <port> "observe host" "observe state"`; direct `--path remake/game --resolution 1920x1080 -- <invalid-args>` checking `SessionEntryView` / `observe host` | [Ordinary Host Startup](#ordinary-host-startup) · [Debug Port](debug-port.md#launch-and-operate) |
| **Focus transfer & `Run in background`** | `debug_dev.py --foreground` wire v2 (`observe state` / `observe host` / `observe audio`; verify `host.backgroundClockForced == false` for `Off`) across real Windows foreground transfer (Debug + Release candidate) | [Native background playback](#native-background-playback) · [Debug Port](debug-port.md#launch-and-operate) |
| **Settings (battle/field/title), Large text, native focus & GUI picking** | `res://probes/settings_remap_observation.gd` (`native-field`), `res://probes/settings_binding_edges_observation.gd`, `res://probes/settings_battle_system_observation.gd` (`Movement`-origin `large-text` / `large-text-restart` / `auto-win` / `layout-error`), `DesignPreview` F10 (`U` toggles Large text) | [Battle system Settings](#battle-system-settings-observation) · [Native Settings focus](#native-settings-focus-and-gui-picking) |
| **Input remapping, Menu `Escape`/`Start` precedence & dynamic hints** | `res://probes/system_menu_input_observation.gd`, `res://probes/settings_remap_observation.gd`, `res://probes/engine_active_hints_observation.gd` | [Input Remapping](../godot/input-remapping.md#reproduce-the-installed-controls) |
| **Hold speed & battle acceleration** | `res://probes/engine_hold_speed_observation.gd`, `res://probes/engine_battle_rate_observation.gd` | [Hold speed preference](#hold-speed-preference-2168) · [Battle rate record](../evidence/host-verification-records.md#held-battle-rate-1619-bc) |
| **Entry, Witch, Save/Load, backups & window recovery** | `res://probes/entry_ui_observation.gd`, `res://probes/entry_confirmation_observation.gd`, [Host UI cases](../godot/host-ui.md#reproduction-and-finite-evidence), [Battle Save](battle-save.md) | [Host UI](../godot/host-ui.md) · [Opening Loop Acceptance](../evidence/opening-loop-acceptance.md) |
| **Localization & CJK font rendering** | `res://probes/localization_observation.gd` (`localization-pilot.json`) | [Localization Design](../application/localization-design.md) |
| **Audio resource lifetime & shutdown attribution** | `res://probes/engine_audio_lifetime_observation.gd`, `res://probes/engine_audio_backend_observation.gd`, `res://probes/engine_scene_music_context_observation.gd` | [Audio resource lifetime](#audio-resource-lifetime-observation) · [Audio](../godot/audio.md#resource-lifetime-and-shutdown) |
| **Production UI visual review (local stills permitted)** | `DesignPreview` (`F1`–`F10` at 1600×900 / 1920×1080 / 2560×1440; `U` Large text, `L` language) | [DesignPreview](../../game/probes/previews/README.md) · [UI Scene Review](../godot/ui-scene-review.md#scenes-in-the-playable-demo) |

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
`--continue-journey`), so they cannot prove the unfocused `Off` pause boundary:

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

On Windows with Godot 4.7.2 and 192 DPI, the physical client went from 1600×900 to
3586×2115 and back. The baseline first maximized draw clipped to the old 1920×1080
logical viewport. The corrected first draw and settled draw used 3586×2115 with the
four menus above, then 1920×1080 after restore. The small room kept its centered
1056×960 map area. On the private Map16 start, the restored first draw kept the player
visible at logical x = 384 and the paused simulation tick stayed at 25.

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
# Large text mode (use issue2391-* namespace; see host-ui.md#settings-and-save-slots):
#   SF2_HOST_UI_CASE = 'large-text' then 'large-text-restart' in the same namespace
# Movement-origin debug auto-win / storage refusal (use issue2017-* namespace):
$env:SF2_HOST_UI_CASE = 'auto-win' # or: layout-error
$env:SF2_HOST_UI_OUTPUT = Join-Path $freshRun 'auto-win.json'
$package = (Resolve-Path -LiteralPath 'remake/content/authored/stone-court.json').Path
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --resolution 1920x1080 `
  --path remake/game --script res://probes/settings_battle_system_observation.gd `
  --log-file (Join-Path $freshRun 'auto-win.log') -- --authored-package $package
```

- `large-text` / `large-text-restart` (`issue2391-*`): default-on Large text mode (36px -> 30px),
  Cancel/Reset/Apply, cold restart persistence, and live battle actor-card reflow.
- `auto-win` / `layout-error` (`issue2017-*`): paused Apply -> resumed debug auto-victory and
  concurrent external preference-edit Apply refusal keeping draft/focus/scroll intact.
- **Superseded pre-`#2287` probe cases (do not use as active replay recipes):** `transaction`,
  `native-root` (which enter `Target` then tap `Menu` once expecting `SystemMenu`), and `restart`
  (which taps `Menu` once from Inspection `Options`) reflect pre-`#2287` direct `Menu` behavior;
  their historical `#2017` / `#2191` evidence is preserved in
  [Historical Host Verification Records](../evidence/host-verification-records.md#battle-system-settings--historical-pre-2287-records).
  Use [`system_menu_input_observation.gd`](../godot/input-remapping.md#bounded-ordinary-input-observation)
  to verify current battle/field/story/shop hierarchical `Menu` / `Cancel` precedence.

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
- **Battle `Movement`-origin Settings (`settings_battle_system_observation.gd`):** `large-text`,
  `large-text-restart`, `auto-win`, and `layout-error` above (historical pre-`#2287` `native-root` /
  `transaction` / `restart` evidence is archived in
  [Historical Host Verification Records](../evidence/host-verification-records.md#battle-system-settings--historical-pre-2287-records)).
- **Visual review:** Open `DesignPreview` at 1600×900 -> `F10` -> Settings (`L` language, `U`
  Large text). Physical controller drivers, desktop focus transfers on other drivers, and title
  WAV ObjectDB exit warnings remain **Unknown**.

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
In the bounded #2434 observation, both authored callers passed 27 native points each
at 192 DPI (200%). The 3586×2115 maximized client had screen origin (254, 45), and the
button occupied client rectangle (3394, 32, 160, 56). Its center at screen (3728, 105)
reached button-local (80, 28) on both edges of the click. The reported offset remains
unreproduced in these callers. [#2434](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434)

#### Formal Map14 observation

**Confirmed, remake.** The production reader and GameSession admitted the controlled F458 Map14
retreat return at (45,7), facing Down, with Map14 egress and seven source-initialized allies.
It reached free exploration with no pending wait, cursor, or presentation error. Use the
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

The style projection composes the local stylebox bounds with its canvas and the root
stretch. Godot's CanvasItem `get_screen_transform()` exposes the popup-base transform
and yielded logical coordinates in the windowed case. An early probe treated it as the
physical desktop transform and emitted an off-client target. [Godot Button draw](https://github.com/godotengine/godot/blob/ed1daf0bf/scene/gui/button.cpp#L209-L216) · [Godot CanvasItem transform](https://github.com/godotengine/godot/blob/ed1daf0bf/scene/main/canvas_item.cpp#L182-L186)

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
