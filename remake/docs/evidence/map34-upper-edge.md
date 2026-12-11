# Map34 consultation upper edge

[Issue #2548](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2548) ·
[Creed chapter](../application/creed-restoration.md#shrine-plane-reproduction) ·
[Field composition](../godot/display-composition-contract.md#field-world-priority-is-not-one-number)

## Scope

High rigor covers the shared field source boundary, the existing packed-room
exclusion and the ordinary handoff. The comparison uses the initial Map34 visit
in the accepted four-role Late Search selection and the detached consultation
camera at `cs-5b6c0:5`, text 3207. It exercises the two reported sizes, the Map34
passage and one ordinary input in Map33.

## Baseline draw

**Confirmed.** With ordinary input from the controlled Map34 (13,18) start,
Bowie reaches (7,13). At both sizes the same first consultation wait uses logical
origins A (48,96) and B (24,672) in source pixels, with no target slot and
F784/F802 clear. The native Windows clients and the mounted field viewports
matched the requested dimensions. Godot reported display DPI 216 separately.

| Client and viewport | Projected A origin | Projected B origin | Legal clip (x, y, width, height) | B tile draws before row 26 in observed columns 0–23 |
| --- | --- | --- | --- | ---: |
| 1920×1080 | (−72,93) | (−96,669) | (288,0,1632,1080) | 0 |
| 3586×2115 | (−280.25,−36.375) | (−304.25,539.625) | (1121,145.5,2465,1969.5) | 387 |

The clip uses A coordinates at output scale 4. At the large clip's upper edge,
B samples source y = 539.625 + 145.5 / 4 = 576, the start of row 24. The observed
B draws came from 43 cells in rows 24–25. For example, block 49 at (0,24)
submitted tile 0, word 265, at (1217,145.5) with size 32×32. The first A draw
started at y337.5 and the A high pass was empty. The selected area declares A
over rows 0–25 and starts the fixed, half-speed B plane at (0,26). The previous
corridor exclusion covers a separate room at (19,25)–(29,34). The 1080p upper
edge samples B at y669, already inside its rear storage.
[Pinned Map34 areas](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map34/2-areas.asm)

**Inferred.** These B submissions account for the new background fragment seen
at the same camera and size. **Unknown:** the exact pixels the player saw and
the naturally visible edges of the original hardware frame.

## Corrected draw and route

**Confirmed.** The early B draws dropped from 387 to zero in the 3586×2115
sample. The entire low B pass dropped from 4110 to 3714 submissions. Its first
tile now comes from (0,26), block 118, at (1217,337.5). Legitimate B block 132
at (1,30) still draws at both sizes. All sampled draws outside the excluded
rows, both projected origins and the legal clip matched the baseline. Both
1080p and wide settled-exploration draw samples matched the baseline. Each
consultation run retained its active text token through resize and reached
ordinary input at (7,9) with F784/F802 held after normal confirmations.

In the separate ordinary route, the corridor still drew block 128 on its B at
(26,28). Returning from the corridor to (24,2) showed block 4 on main-room A.
The route recovered visible Map33 control at (9,5) and Right reached (10,5).
F784/F802 stayed clear on this route. A first ordinary-route attempt chose Down
at (9,5) and timed out waiting for movement. The layout and the subsequent
Right input resolved the route assumption.

The stationary-rear source rule admitted Map34's vertical separation among
the selected map definitions. The Map00 packed vertical rear has nonzero
autoscroll and follows its existing horizontal fitting and vertical wrapping
paths. That distinction was checked in source against the
[Battle29 evidence](battle29-left-edge.md).

### Build and exit receipts

The clean baseline `dfc610039e4bc3ca54a41751eeb8c5e259a45877` returned module
`7cd8b0e9-d11b-42fa-af77-0bffb6586612` from native PID 40380. The corrected
adapter was built from clean `409e7d158ae6b1dca65c6fef488cbdd50fc6156a`.
Its PE module ID `e9066218-d2b3-46f8-8451-3f0544fcc1fb` matched the live
handshakes for consultation PID 28852 and ordinary route PID 9940. The local
build receipts retain the PE and PDB identities. Subsequent observer-only
corrections exercised the same compiled adapter.

The two consultation runs exited 0 through Quit with empty stderr. The
completed ordinary route exited 0 and logged the known two-instance ObjectDB
shutdown warning. All three successful draw receipts reported no field or
observer failure, and the native Jobs returned clean. Two earlier fixed-adapter
launches exited 1 at the same GDScript parse error. The corrected predicate
passed `--headless --check-only` before gameplay resumed. The failed Down
observation retained its route failure and separate Quit exit 0.
[Known shutdown boundary](../quickstart.md#troubleshooting)

## Replay

Use the [shrine plane reproduction](../application/creed-restoration.md#shrine-plane-reproduction)
with the registered gameplay, opening, entry and display-catalog roles resolved
in place. Build the pinned .NET adapter in Debug, use the registered Godot
4.7.2 mono GUI executable on the hidden desktop and assign the process to a
4 GiB Windows Job before resuming it. Use a fresh save root and loopback port
for each launch. Record native exit and stderr alongside the draw receipt.

- Run the observer in `upper-edge-baseline` with the baseline adapter and
  `upper-edge-fixed` with the corrected adapter. Each reaches the first
  consultation text through ordinary field input, captures both client sizes
  before advancing that wait, then completes the consultation with ordinary
  confirms. The B observation requests source columns 0–23 and rows 23–31.
- Run `fixed` with the corrected adapter from the same controlled start for the
  ordinary room draws, separate corridor, main-room A staircase and return
  through Map33's ordinary input. All successful runs use the product Quit flow.
