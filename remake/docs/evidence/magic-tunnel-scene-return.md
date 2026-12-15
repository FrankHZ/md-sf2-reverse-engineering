# Magic Tunnel native return

**Confirmed in the unselected [pipe candidate](../application/magic-tunnel-access.md#pipe-scene-candidate).**
Both crossings restored field control and kept shrine music playing. The
[original gap](#rear-plane-gap) affected both directions. The
[corrected adapter](#wrapped-rear-submissions) submitted the missing rows at the
same logical positions in [#2932](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2932).

## Reproduce

The baseline used clean `f48c106a404271ddc5cad62776182cb4febb502e` and the
[controlled Debug build](../development-and-verification.md#locked-net-workflow).
Each run built and imported an isolated archive of the tracked project with
SDK 10.0.405 and Godot 4.7.2 Mono. Use the registered [four roles](../content/metadata/selection.json)
with [debug_dev.py](../../tools/debug_dev.py), an unused port, a fresh run directory,
`--resolution 1920x1080` and `--campaign-field` with the
[Map66 start and flags](../application/magic-tunnel-access.md#reproduce-the-interruption)
(F29 clear). Use nine `--override` arguments for the retained #2929 world, main scenes,
six gameplay opening inputs and matching display catalog. Keep opening and entry
readers unchanged. Use the unshown desktop, Dummy driver and default flash settings.

Check [v2 identity](../verification/debug-port.md#verify-the-operating-connection)
on every connection. On the baseline the launcher and hello agreed on PID 28308 and verified launch
identity. The deployed Debug DLL and hello agreed on MVID
`9704ab47-c47d-4b3a-9253-572921a2ad12`. The host reported a 1920×1080 window client.
The mounted field viewport and sampled draws were also 1920×1080.

Use `observe state` before moving to enable camera observation. Read logical waits
and entities from state. The latest draw can lag state, so use the sequence, map,
tick, cue, actors and layers from the same
[`cameraProjection`](../../game/src/Exploration/ExplorationPresentation.cs).
Interleave `observe audio` and inspect both process logs.

## Field and playback

Send one `field up` per settled input for 18 moves, then nine `field left`.
The first and eighteenth Up landed at Map63 (37,57) and (17,2). Left reached
(8,6). Use Down, Down, Up, Up, waiting for control between commands.

| First circuit | Down through (8,7) | Up through (10,21) |
| --- | --- | --- |
| First sampled Map64 draw, white opacity 1 | 23622 | 27087 |
| First sampled Map63 return draw, white opacity 1 | 25547 | 29105 |
| Plane B Y speed in the draw's logical view | +87 to +127 by 4 | −87 to −127 by −4 |
| PlayerInput, then next ordinary step | (10,21) West → (10,22) South | (8,7) North → (8,6) North |
| Music position in seconds across the crossing | 19.79 → 29.54 | 30.65 → 40.41 |

Each leg had white FadeOut, FadeIn, FadeOut, FadeIn. The visible overlay's alpha
returned to zero between loads and on arrival. Completed fades advanced 4 → 8 → 12.
The two separate `flash-white` entity cues per leg do not measure individual sprite
pulses. On Map64 the camera detached, input stayed unavailable and a Right request
during a scrolling TickWait returned `action-unavailable` each way. Visible slot 0
cycled Left, Up, Right, Down repeatedly in draw receipts with the overlay clear.
Actors shared a position, so these receipts cannot establish final occlusion.

On both returns scroll was zero, target slot was 0 and four followers had landed
with the player. Neither landing bounced. The next step separated the player from
the followers. Arrival facing differed from the managed Down result. In the same
instance a repeat for layer inspection landed facing North both ways. The
[script](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#both-pipe64-scene-directions)
allocates facing Up before rotating. A fixed facing at input remains unverified.

Across the first circuit the audio receipt sequence stayed at 7 with one
`MUSIC_SHRINE` start (Timer B BD). Positions advanced without a sampled regression,
pause, fade or restart. No session, presentation or audio error appeared. System
menu Quit and its confirmation exited 0. The held process signaled, its Job had
zero active processes before cleanup and the PID was gone. Godot warned of two
leaked ObjectDB instances at exit. Dummy playback cannot establish audible continuity.

## Rear-plane gap

The first samples with zero overlay alpha and zero low-priority B draws were
25032 and 27327. Repeating the four moves in the same instance captured both
`background.draws` and `backgroundHigh.draws`.

The repeat also confirmed opposite screen motion. Low-priority tile 0 of cell
(15,9) moved up from Y 245.25 to 223.5 at draws 54754 → 54760. On the reverse
trip tile 0 of (15,33) moved down from Y 65 to 91.75 at draws 58475 → 58481.

Each pair below spans consecutive simulation ticks. Overlay alpha was zero,
the legal clip was 1056×1068 at (480,12) and the high foreground pass still
submitted 1089 tiles.

| Direction and ticks | Sampled draw sequences | Logical BY position | B origin Y in source pixels | Total B tile submissions |
| --- | --- | --- | --- | --- |
| South 8437 → 8438 | 55891 → 55894 | 24558 → 109 | 1531.875 → 3.8125 | 33 → 1155 |
| North 8945 → 8946 | 59051 → 59055 | 18 → 24467 | −1.875 → 1526.1875 | 1089 → 33 |

**Confirmed.** Each 33-tile sample had zero low and 33 high submissions.
The first high tile was in source row 63 at screen Y 12. The 64-row source
ends at 1536 pixels. At scale 4 the remaining height inside the clip was
`(1536 − originY) × 4 − 12`, just 4.5 and 27.25 pixels respectively.
The renderer submitted no wrapped B rows below that strip.

[Advance](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationViewRunner.cs)
wraps the axis modulo 24576. [HasPackedVerticalRear](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldLayout.cs)
requires horizontal parallax 16 and Y speed 1. Map64 has 256 and variable signed
speed, so on the baseline [SampleCell](../../game/src/Maps/WorldViewportLayout.cs)
received no vertical rear bounds. `LayerBlock` rejected rows beyond 63.

## Wrapped rear submissions

**Confirmed on adapter `8afac47020be04ffda52d9adf6bc30529b7d3e29`.** The same
start, twelve readers and moves ran in a fresh isolated build. Launcher and v2
hello agreed on PID 35796 and launch ID. The deployed module and hello agreed on
MVID `be89cb72-f813-4dc5-937c-a025d07d8a82`. The earlier redirected launch
receipt was unavailable until exit. That instance was stopped after read-only observation, before
input. Writing the receipt directly allowed independent verification on this run.

Map64 stores two 11-column strips with 64 rows each. Every B cell in columns
11–21 selects a nonzero block. Columns 22–63 are unused. Only Map64 in this
candidate pairs a full-height area starting at (0,0) with B immediately to its
right. The [sampling rule](../godot/display-composition-contract.md#field-world-priority-is-not-one-number)
keeps B at X 144 source pixels. Its Y origin is `BY / 16 − 3` at this viewport.

For per-tile evidence, use a temporary observer on the ordinary main scene like
the [shrine observer](../../game/probes/engine_shrine_plane_observation.gd).
Request `ObserveLayoutRegion(15,0,1,64)` before entering. Pair `ReadLayoutRegion`
with the same frame's camera projection, checking request, map, revision and
overflow. Retain background uses from passes 0 and 2. For each 8-pixel tile row
intersecting the legal clip, derive the unwrapped row from the B origin, then
look up its cell modulo 64, tile, block and priority bit in the candidate.
Clip the destination before comparing height and texture offset. Count those
intersections across columns 11–21 separately for each priority.

| Direction and ticks | Draws | BY | B origin Y | Low + high per draw | Y of tile 0 at (15,1) |
| --- | --- | --- | --- | --- | --- |
| South 4220 → 4221 | 23338 → 23340 | 24558 → 109 | 1531.875 → 3.8125 | 81 + 1074 | 112.5 → 80.75 |
| North 4781 → 4782 | 24659 → 24661 | 18 → 24467 | −1.875 → 1526.1875 | 81 + 1041 | 103.5 → 135.25 |

Both pairs had zero white opacity, the same (480,12) 1056×1068 clip and 1089
high A submissions. At draws 23338 and 24661 the last tile band of row 63 ended
at Y 16.5 and 39.25. Row 0 began exactly there. The candidate atlas gives
block 3 in (15,63) zero alpha and block 6 in (15,0) full alpha. Both were
submitted. At draw 23338 row 11 began at Y 1072.5 and supplied the last 7.5
pixels. Counting only whole viewport cells from the first cell would miss it.

All 51,834 submitted tile regions in column 15 matched across 504 sampled
Map64 draws, including 395 with clear overlay. Both priority totals matched
the clip and source words independently. Two initial draws under opaque white
had transient clips (1440 wide or empty). Both settled before white cleared.
At entry BY and speed were zero. After the ±87 through ±127 steps the speed
cleared under white while BY was still 7983 south and 16593 north. The sampler
continued using those positions. A Right request during each scroll was refused.

Both returns restored target 0 and PlayerInput with four followers at the
landing. South reached (10,21), then (10,22). North reached (8,7), then (8,6).
The audio sequence stayed at 7 with one shrine start. Sampled positions advanced
33.63 → 43.66 and 44.86 → 54.80 seconds without pause, fade or regression.
No session, presentation, audio or process error appeared. Confirmed menu Quit
exited 0 with zero active Job processes before cleanup.

**Static comparison.** [Map00](battle29-left-edge.md#draw-witnesses) retains
its 16/256 horizontal fit and existing vertical sampler. [Map34](map34-upper-edge.md)
has a fixed B origin at row 26 and retains the preceding-row exclusion. Neither
qualifies for the new bounds or row limit. These maps were not replayed.
Final pixels, audible continuity and hardware timing remain **Unknown**.
