# Camera composition audit

[Design decision, coverage and first slice](../application/camera-composition-review.md) ·
[Issue #2424](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2424)

## Selected role inventory

**Confirmed, static.** Selection and source were read at
`a0c6a36c4b98252010dc51cef5d52a26138518e9`, tree
`4d2984c9ccea571c9eba78f87b4efdfcb8b414b9`.
[Selection](../content/metadata/selection.json) resolves the following registered roles.
Names below are registry-relative. The original-side comparison uses the
[US retail baseline](../../../docs/operations/local-private-inputs.md) and the
[pinned opening contract](../../../docs/research/presentation/special-screens.md#boot-story-sequence)
at SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`. This audit used the accepted
original evidence without opening the ROM or launching an emulator.

| Role | Selected revision and scope |
| --- | --- |
| Opening | `media/opening/hd-v1`. `opening.json` starts the four-act wrapper, which calls Intro1–4 in order then closes the scene. `world.json` contains Map42 and Map65, seven program bodies and 1,174 instruction rows, including the wrapper and bounded starts. Both visual maps declare scene palettes. |
| Entry | `media/entry/witch-v1`. `entry.json` supplies Title/Witch resources, dialogue and HD variants. Its presentation has no world map table entries. |
| Gameplay | `media/gameplay/campaign-ending-late-search-v1`. `world.json` contains 77 world definitions, 76 visual map rows, 44 encounter records, and 1,968 program bodies with 30,480 instruction rows. The world includes `voyage-sea` and `grans-to-parmecia`, as well as the Nazca and ending programs. Palette visual bindings occur on Map54, 55, 59, 66 and 76. |
| Display catalog | `media/display-catalog/campaign-zh-cn-ending-late-search-v1`. Presentation text and names consumed by the selected campaign. Framing checks use the actual display windows and effective locale. The catalog contributes no map or camera instructions. |

**Reproduce the scan.** Load the checkout-local configuration in the same launcher process as
`uv run --locked python -m sf2tool.remake_media_selection`. Resolve the roles in place. Read the
opening manifest and its relative world, the Witch entry document and the gameplay world.
Use `world.maps`, `world.programs`, `world.presentation.maps` and the top-level encounter list.
Read the opening wrapper calls and the first 24 instructions of Intro2/3. For gameplay,
collect matching `program` references under each map's `events`, `onLoad`,
`setups`, `battle`, `battles` and `search`, then follow matching nested program references
in instruction operands using a visited set. Group by render and control handoff semantics.
Encounter records bind referenced assets and placement and had zero matching `program`
references in those records; the map hooks supply the scene program roots. The scan does
not execute native calls, resolve event admission or select an active flag branch.

The direct unique group counts were 530 events, 76 on-load, 600 setups, 41 single-battle hooks,
23 plural-battle hooks and 14 search roots. Walking the distinct program relationships,
including local references, found 1,196 directed links and a union of 1,844 packaged bodies
under those roots. Use the [capability and chapter trace](../capability-status.md#campaign-feature-trace)
for the meaningful reachable starts and deferred content. The other program bodies and
individual script branches have no independent reach or visual verdict from this walk.

The size preflight read 105,534,898 bytes of gameplay world, 7,162,097 bytes of opening world
and 10,735,200 bytes of entry, plus the opening manifest. The second pass followed the bounded
program graph in memory and read the two worlds once more. The reader's memory bound was
2 GiB, with linear traversal of map-root operands, program instructions and reference edges.
No raw dialogue, rasters, or package members were written to the audit output. At observation
close the task checkout scratch and generated import/build files totaled approximately 192 MiB,
and six native run directories including the size-fallback sample totaled approximately 1.55 MiB.
The budgets were 1 GiB and 128 MiB respectively. The second input pass and the extra launches
were bounded recovery or a focused check of Intro3's different area.

## Ending world camera between special screens

**Confirmed, static and retained managed.** Credits removal returns to the bedside zone.
The nonzero `PlayIntroOrEndCutscene` wrapper restores field services and starts
`EndCutscene` with the Map20 camera at (19,33) and no followed slot. In the relocated
castle candidate Bowie, Elis and five companions start at (63,63). The companions
then enter from (23,37) in sequence. The managed run reaches the court procession
and both jump rounds, fades the field to black, returns from the scene and wrapper,
and reaches `witchend:0` with an empty caller stack. The successor managed run also
reaches the farewell through that handoff. [Castle scene and managed reproduction](../application/ending-castle-finale.md#source-and-managed-behavior) ·
[Successor observations](../application/ending-witch-design.md#verified-remake-boundary)

**Unknown:** the first visible castle frame, actor clipping during the entrances,
and the actual final black draw and turnover to the farewell at near 4K. Check these
at the castle field projection when the ending is next reviewed. The retained native
farewell starts from a controlled black Map20 state and establishes delivery within the
dedicated screen. The castle finale has a separate world-camera boundary.

## Opening actor reveal and follow

**Confirmed, current remake.** The normal single-act entry mounts the ordinary
`GameRoot.BeginOpening` path, with the selected complete opening role, Original graphics,
the Dummy audio driver, and a hidden native Win32 window. Logical A/B positions in the tables
are fixed-point units. Origins are source pixels. Actor top-left positions are in the
live Godot viewport. All selected rows used scale 4 and quake 0. These are renderer
submissions joined to their live state by revision and wait token. The earliest reportable
draw is bounded by that join and the probe sampling.

| Phase | Current Intro2 logical B, target | Delivered plane-B origin / king `entity-128` | Basis |
| --- | --- | --- | --- |
| Reset, one black tick (instruction 8) | (0,0), detached | (−120,−3) / (1632,556) | Tick 3. Zero B draws, brightness 0. Screen coordinates can change here while the stage is black. |
| Actor-only fade (9) | (0,0), detached | (48,45) / (960,364) | Ticks 4–52. Zero B draws, brightness 0 → 1. The rendered origin differs from the logical fallback (−120,−3). |
| Working-layout reload at (7,2), first wait (11) and text 4202 (14) | (2688,768), detached | (48,45) / (960,364) | Tick 53 onward. Zero B draws and settled bright. The reload retains blank terrain and aligns the logical and delivered origins. |
| Positive Map65 load at (7,2), hold (21) and reveal (22) | (2688,768), detached | (48,45) / (960,364) | First populated draw at tick 291 submitted 1,614 B tiles while black. The next fade first joined at tick 292 with those tiles still black and reached brightness 1 by tick 340. |

Five staged actors (128, 129, 130, 131, 132) intersect the legal screen on the Intro2 fade
and the text wait. The parked slot 0 at (63,63) is outside that reveal. Actor rectangle
visibility in the draw facts means intersection with the clip, independently of the black
fade multiplier. The retained cache accounts for current actor continuity; this does
not identify a visible current Intro2 regression.

**Confirmed, current remake.** At Intro3's analogous prefix, the initial (21,1) scene
uses declared area (15,0)–(32,12). Its reset selects (0,0)–(14,15). The cache requires area
equality and does not apply. At instruction 8, ticks 4–52, B stays logical (0,0) and drawn
(−120,−3), zero terrain draws, and Slade's rectangle (2976,652) is outside the clip as
brightness goes from 0 to 1. At the tick-53 reload (10), B returns to (8064,384) and
drawn origin (384,21). The next delivered visible rectangle for Slade is (960,556)
on the blank layout, still before text 4215 at tick 61. The two prefixes therefore exercise different area behavior.
**Unknown:** the creative intent and player acceptance of the Intro3 timing. Stage A
preserves that ordering as an independent control. The later positive Map42 load first
submitted 1,704 B tiles while black, and the sequence then reached Slade follow.

### Separating target mode from palette projection

**Confirmed, current remake.** On the populated portion of Intro2, contrast the last
detached wait before instruction 89's `camera-entity` request with the first matching
draw for its follow wait. This holds the Map65 visual resource, cast, logical plane
origins, active area and pre-switch viewport constant. The historical no-unification
control moved X by 72 source pixels without changing the logical X axis.
[Prior camera comparison](opening-session-lifecycle-records.md#opening-hd-completion-2324)

| Intro2 stop | Target slot | Logical B | Delivered B origin | King rectangle top-left |
| --- | --- | --- | --- | --- |
| 88 detached wait | — | (2688,1536) | (48,93) | (960,172) |
| 90 first guard follow draw, tick 2301 | 3 (`entity-130`) | (2688,1536) | (48,93) | (960,172) |
| 93 detached after the guard has moved, tick 2458 | — | (0,1920) | (−120,117) | (1632,76) |
| 96 after the explicit pan to (7,2) settles | — | (2688,768) | (48,45) | (960,364) |

The matching initial projection rules out a branch-induced jump at that switch. Actual
logical plane positions change during guard follow and the later explicit pan. The
stable same-resource comparison establishes camera semantics on Map65. In the retained
[Battle29/Map00](battle29-left-edge.md#draw-witnesses) evidence, first door text 2731
follows slot 0, other beats detach, and the corrected ordinary return at native 3456×1944
takes Down to (14,13). Map00 has no palette visual binding in the selected campaign scan.
This is the complementary ordinary field/board control. It does not establish that
changing the resource on the same map would be safe. Map34 bounds, Map00
rear-strip sampling, and the [victory coordinate contract](../application/session-and-programs.md#bound-before-battle-scene-and-windows)
were reviewed from accepted sources and their named observations without rerunning them.

### Native reproduction and exits

Use the [locked Debug build](../development-and-verification.md#locked-net-workflow), the
[development launcher](../verification/debug-port.md#development-default), read-only selected
roles and a fresh external directory per process. Use registered Godot
`4.7.2.stable.mono.official.ed1daf0bf` and the GUI executable from that installation so the
assigned suspended root is the game. Bound each SDK/reader command at 2 GiB and each
native run at 4 GiB in a serial Windows Job. Keep NuGet, Python, TEMP, Godot imports
and build outputs in the checkout and save/settings copies in the external run.

```powershell
. ./local/private-inputs.ps1
# Use the registered GUI counterpart of GODOT_BIN and the locked task interpreter.
# Supply a new $run directory and inactive loopback port for each run.
python remake/tools/debug_dev.py --opening-act 2 --resolution 1920x1080 --port 42546 --run-dir $run --selection remake/docs/content/metadata/selection.json
```

Use 3456×1944 for the matching larger Intro2 client and a short Intro3 run.
The actual comparable client fit the hidden desktop work area. For the draw bridge,
the scratch driver used the existing launcher's hidden desktop path and appended
`--script` before the game arguments. In a SceneTree script outside the code paths under
review, load the normal `Main.tscn` with `change_scene_to_file`, wait for the
`OpeningScene` child and connect its `ResourceDrawObserved` signal to enable the existing
camera observations. This follows the
[opening probe's observation pattern](../../game/probes/engine_opening_scene_observation.gd).
Read `ReadCaptureState(false, false)` in the existing process loop. Retain the first and
last joined observations per relevant instruction/wait/target, with no clock grants
or program state changes. Include Intro2 instructions 0–24 and 65–105, and Intro3
0–30. Read the PID and MVID through wire-v2 `hello`. For that owned window, use per-monitor
v2 `GetClientRect` and `GetDpiForWindow` independently of Godot's viewport readings.
Read `observe host` for the startup/window and Title handoff receipts.

| Native result | Requested → physical client | Logical draw viewport | Outcome and native game PID |
| --- | --- | --- | --- |
| Intro2, 1080p | 1920×1080 → 1920×1080 | 1920×1080 | Natural completion at tick 4234; Title, fresh Confirm, Witch menu, Quit 0, PID 29780. |
| Intro2, work-area fallback | 3586×2115 → 1600×900 | 1920×1080 | Focused draw checks and semantic Skip; Title and Quit 0, PID 47536. Counts as a small-client sample. |
| Intro2, near 4K | 3456×1944 → 3456×1944 | 1920×1080 | Same prefix and follow checks, semantic Skip after the returning explicit pan; Title and Quit 0, PID 20364. |
| Intro3, near 4K | 3456×1944 → 3456×1944 | 1920×1080 | Reset-area negative control, then Skip after populated draw and follow; Title and Quit 0, PID 22000. |

All four physical clients reported DPI 216. The physical scaling ratio at 3456×1944
is 1.8 on both axes; the opening draws the same 1920×1080 geometry. During ordinary
connected gameplay the host can instead present a larger logical world extent.
[Host canvas route](../../game/src/Entry/WindowSupportHost.cs) · [Display composition](../godot/display-composition-contract.md)

For Skip, the observer signals readiness from the first joined draw at or beyond
Intro2 instruction 103 or Intro3 instruction 30. Send `opening skip` via the semantic
port, wait for Title and dispatch a separate `menu confirm`. Use `witch skip` during the
greeting, wait for menu selection NewGame, then two `menu down` requests and verify
the selection is Quit before `menu confirm`. This tests one semantic route, with a
fresh action across the Title boundary. Physical key hold/release and Accelerate are
outside this run. No run mounted a live campaign, entered a save screen or wrote a
save. All four owned GUI root processes exited normally with native code 0 and an
empty Job. The 1080p, fallback and Intro3 runs emitted the already documented
two-instance ObjectDB shutdown warning. The near-4K Intro2 run had empty stderr.
[Shutdown boundary](../quickstart.md#troubleshooting)

The clean Debug build before import used .NET 10.0.204, locked restore, single-node MSBuild
with node reuse and shared compilation disabled, and reported zero warnings and
errors. The PE module ID `abfad508-0db5-4f81-b7c4-eedbdb117e56` matched the four native
handshakes. PE CodeView GUID and portable PDB ID were both
`413ea110-7871-4c3b-b882-2b7a06346808` with matching stamp `3446464835`.
PE SHA-256 `e4fdc565ca4355a2a26710330d9ad1b4c501c852e1bb344b73c2e23cf9150b19`;
PDB SHA-256 `76f2087bdedd11f0b1af991085c80424a9661b8fd2a504f2b45f80a6bfa602bb`.
The headless resource import exited 0. It emitted generated sidecars and refreshed
five tracked import descriptors, which were excluded from the document delivery.

### Completed failures and limits

- The first Intro2 wire attempt collected geometry through the actor fade and second
  load, then `observe state` returned `dispatch-failed`, with `NotSupportedException`
  at the debug-port dispatch boundary. The exact serialized member is **Unknown**.
  The attempt stopped before the later follow control and did not have a normal Quit
  receipt. The owner confirmed that the old PID and port were gone before continuing.
  Using the existing structured capture in the native tree yielded the bounded
  observations above without extending the wire surface.
- A separate startup with the registered console executable reported a different PID
  in `hello` from the suspended root PID. The assigned Job returned clean after the
  failed attempt and had zero active processes. Per-child natural exits in that
  attempt are **Unknown**. The GUI binary in the same registration joined the PID
  and native exit evidence directly.
- Requested 3586×2115 failed as a large-client sample due to the decorated-window
  work-area fallback. Its correctly recorded 1600×900 result was retained. A
  fresh 3456×1944 window supplied the intended large-client comparison.
- Current ordinary four-act entry, current HD renderer geometry, exact visual
  comfort, live resize, pause/focus/Accelerate, mapped held-input release and cold
  Continue remain **Unknown** for this review. The retained ordinary-entry receipt
  covered Intro1 → Intro2, Intro3 → Intro4, natural completion, Shift and Skip on
  the earlier build. That is a separate evidence boundary.
  [Historical storm fade and reload](opening-session-lifecycle-records.md#storm-actor-fade-and-reload-2346)
- No screenshots or full-length per-frame artifacts were captured. The selected
  scene observations establish projection and handoff at these waits. They leave
  original hardware timing and player judgment open.
