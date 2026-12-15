# Magic Tunnel native return

**Confirmed in the unselected [pipe candidate](../application/magic-tunnel-access.md#pipe-scene-candidate).**
Both crossings restored field control and kept shrine music playing. **Continuous
rear-plane coverage failed** where Map64's vertical scroll wrapped. The field kept
running without a presentation error. [#2932](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2932)
tracks the missing background submissions in both directions.

## Reproduce

Use clean `f48c106a404271ddc5cad62776182cb4febb502e` and the
[controlled Debug build](../development-and-verification.md#locked-net-workflow).
This run built and imported an isolated archive of the tracked project with
SDK 10.0.405 and Godot 4.7.2 Mono. Use the registered [four roles](../content/metadata/selection.json)
with [debug_dev.py](../../tools/debug_dev.py), an unused port, a fresh run directory,
`--resolution 1920x1080` and `--campaign-field` with the
[Map66 start and flags](../application/magic-tunnel-access.md#reproduce-the-interruption)
(F29 clear). Use nine `--override` arguments for the retained #2929 world, main scenes,
six gameplay opening inputs and matching display catalog. Keep opening and entry
readers unchanged. Use the unshown desktop, Dummy driver and default flash settings.

Check [v2 identity](../verification/debug-port.md#verify-the-operating-connection)
on every connection. The launcher and hello agreed on PID 28308 and verified launch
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
speed, so [SampleCell](../../game/src/Maps/WorldViewportLayout.cs) receives no
vertical rear bounds. `LayerBlock` then rejects rows beyond 63. Check the
[vertical sampling rule](../godot/display-composition-contract.md#field-world-priority-is-not-one-number)
at this boundary before accepting continuous coverage. Final pixels, perceptibility
and hardware fidelity remain unknown.
