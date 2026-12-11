# Battle29 packed-rear coverage

[Issue #2801](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2801) ·
[Exterior route](../application/battle29-mitula-exterior.md) ·
[Composition contract](../godot/display-composition-contract.md)

## Scope and reproducible inputs

High rigor for this issue follows from the independent field and board projections,
the post-victory handoff, and the risk of exposing adjacent packed storage. Check one
legal cave-to-victory-to-door route and the ordinary field handoff at 1920×1080
and 3456×1944. The change is confined to packed
vertical rear-plane projection. The input, collision and script owners are read-only.

The controlled start was **Confirmed** to use the accepted Search selection at
`c086ec1c8dae7bb00f46d5a74948951853f72fc2`:
`campaign-ending-search-v1`, `hd-v1`, `witch-v1` and
`campaign-zh-cn-ending-search-v1`. The historical reported maintenance session used
`90b2226d` and a different selection. It is context for the report.

The original Map00 area row at `$94CF4` declares the main extent (0,0)–(31,37), A at (0,0), B at (32,0),
B horizontal ratio 16/256 and vertical autonomous step 1. Original view updates
use independent plane scroll state in `VInt_UpdateScrollingData` and
`VInt_UpdateMapPlanes`. The registered USA ROM passed `uv run --locked sf2 rom verify`
with header and computed checksum `8921` and the registered digest. The selected Map0
layout agrees with the area row. Its packed rear occupies columns 32–63 and rows
0–63. Every cell there selects a nonzero block. The horizontal source check and
vertical row wrap are part of the remake sampler. The projection of this strip onto
a modern legal clip is a remake presentation rule.
[Original Map00 area row](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map00/2-areas.asm)

## Draw witnesses

The debug wire supplied the actual mounted controls and draw receipts. Coordinates below
are output pixels except for A/B source origins. B's first draw is for its low pass.
The actor and screen use A coordinates. Both sampled clients matched their internal
viewport dimensions. The viewport clip and the board's own clip determine which portion
of the submitted board strip can contribute.

| Field boundary | Actual client and viewport | A origin | Legal horizontal interval | B origin X, before → after | First B draw X, before → after |
| --- | --- | --- | --- | --- | --- |
| Before, `bbcs-29:19`, text 2718 | 1920×1080 | (120,669) | [0,1920) | 663 → 775.5 | 420 → 0 |
| Before, same text | 3456×1944 | (−72,561) | [288,3360) | 471 → 696 | 1188 → 288 |
| Door, `cs-5e3c2:38`, text 2734 | 1920×1080 | (72,213) | [0,1920) | 660 → 772.5 | 432 → 0 |
| Door, same text | 3456×1944 | (−120,105) | [480,3456) | 468 → 672 | 1200 → 480 |

The scripted field draw **Confirmed** that the 1:1 horizontal framing offset put
B's origin before its first source column. For the before-scene witness at
A cell (6,29), the selected word is `$C000` (block zero) and the overlay skips it.
Its center lies at (144,156) at 1080p and (912,588) at the larger size. Both points
are inside the legal clip and before the recorded start of the B strip, exposing
the dark field backdrop (`#080A0F`). The
door scene exposes the same mechanism after its camera detaches from the actor.
The wait token survives each resize. The before-scene draw retains three visible actors
and Bowie at (14,33). The door witness retains one visible actor and Bowie at (16,12).
At the door, transparent A cell (3,14) has its center at (48,540) or (816,972).
Both sizes rejected B column 28 before the fix. In both scenes the B tile at each
corrected witness has alpha 255 in the registered Original atlas. The B cells are
(33,29) and (38,29) before battle, and (32,34) and (36,34) at the door.

The first door text 2731 still follows slot 0 and covers the left edge, which
distinguishes the scripted camera from a generic dialogue effect.

At the 1080p Movement sample the board was at X −532 and its B node at X 498.75.
Their sum is −33.25, so the rear strip covers the legal left edge. At 3456×1944
the corresponding positions were 192 and −180. The strip's submitted interval was
[12,3084), with only [192,3084) inside the legal board [192,3264). This reproduces
a 180-pixel shortfall on the right, with the extra left submission clipped. The
field's missing left columns and the board's shifted strip came through separate
projection paths. The exact visible black region in the historical user's board
state remains **Unknown**.

At 3456×1944 the fitted B node X was 0, so the submitted strip matched the
entire [192,3264) horizontal clip. The registered Original atlas has an
alpha-zero foreground point in cell (30,17) at screen (3084,404) in the
baseline. In the corrected board's Y framing the same local foreground point
is at (3084,368), within a submitted B tile with alpha 255. At 1080p the nominal
B translation stayed 498.75. Both corrected Movement samples used ally 7,
15 enemy actors, the ordinary Z0/Z2 terrain passes and visible Z1 actor sprites.

The correction applies B's horizontal ratio to the explicit field framing offset,
then fits the rear horizontal origin against the legal clip where the stored
columns can cover it. The board uses this same fitting step with the width of its
submitted strip. The sampler and its priority passes retain their existing source
limits, A transparency, Y scroll and animation. At 1080p the BackgroundLow pass
submitted source row 63 in draw 67 and source row 0 in draw 68. ForegroundLow
block 44, tile word 370, selected distinct textures in phases 0 and 1.

After Auto Victory, F529 was held and F429 was clear. The door returned
to ordinary follow with F801/F840 held and slot 0 tracked. At 1080p its first
rear draw still began at legal x=0 with nominal source x=774. At the larger size,
the origin moved from 765 to 720 and the first draw stayed at legal x=192. This
also closes the baseline right shortfall in wide follow. One ordinary Down reached
(14,13) at 3456×1944 and kept ordinary input available. The corrected 1080p follow
and the preceding Map35 ordinary approach serve as the nearby controls.

## Native replay

Load the checkout's ignored configuration in the launch process and build the
actual Debug adapter from clean source using the [locked workflow](../development-and-verification.md#locked-net-workflow).
Use an isolated hidden desktop, Dummy audio and a disposable save/preferences
namespace. The selection resolver reads the installed four roles in place. Use
`--campaign-field` in `debug_dev.py`, or its existing hidden-desktop
helper with Godot's `--private-campaign-start` when editable preferences are
needed. The seed has format version 1, Map35 (15,23), `entity-0`, facing 0,
speed 32, message speed 2, mouth and view speeds 0, joined flags 0–7, active
flags 32–39, and F429/F430. Select Original graphics and instant text.

1. Read `hello`, `observe host` and `observe state` using
   `python remake/tools/debug_client.py <port> ...`. Use `field up` to enter the
   ordinary cave warp. At text 2718 read the current field draw, resize that client,
   and read the same text token after the new viewport is active.
2. Return to 1920×1080. Advance ordinary waits with `story confirm` only when
   the current field exposes text input. At Battle29 Movement read `observe
   terrain` and the live battle state at both client sizes, then return to 1080p.
   Read two distinct animated phase receipts and the adjacent B rows 63 and 0
   from the normal board presentation clock.
3. At that Movement boundary, enable Auto Victory once through the isolated
   Settings → Debug → Apply workflow and close the System menu to allow normal
   pacing. The field must return to Map0 (14,30), F529 held and F429 clear.
4. Walk Up five, Left one, Up thirteen, Right one. This enters the door callback
   via its zone. Continue through the field text waits to the explicit camera at
   text 2734 and sample both sizes as before. After the remaining text waits,
   sample settled follow with F801/F840 and an ordinary Down input. Quit through
   the System menu. Preserve errors and the process exit.

Use the physical client dimensions returned by the running host. The hidden desktop
can be resized without touching the player's window using a temporary
per-monitor-v2 DPI context and a window handle matched to the debug hello PID.
Read both `observe host.window.client` and the mounted viewport after resizing.
Evidence consists of state, draw and exit receipts.

The baseline adapter module ID was `ea24ab51-bd78-4f35-abbb-4a53df035f57`,
observed in PIDs 10692 and 33984. The second baseline start used the same clean
module with Auto Victory preselected to extend the route to the door and follow.
It exited normally, as did the first start. A 45-second local driver deadline expired
at door instruction 165. Observation resumed from that same live wait with the
remaining route intact. Two baseline resize lookups failed on the console-wrapper
PID and a hidden helper window before the helper selected the visible Godot window.
The fixed Settings debug verb hit its scope guard. The same instance accepted mapped
keys at its owned hidden window and applied the setting through the regular menu.
A route wrapper omitted its walking-script argument and resumed at the verified
post-victory field input.

The fixed Debug build used clean source
`83abfb5f66c25eaf14cf16025758a20319489636`, module
`c9b39e6e-b68b-4f7f-b4fa-c3de685063bf` as read before launch and returned by PID 8460. Both
the adapter Debug build and
`uv run --locked sf2 verify adapter` Release build passed. The fixed instance
exited 0 through Quit. All three exits logged the same two-instance Godot ObjectDB
shutdown warning, which belongs to the existing shutdown boundary. The live
observations showed no session or adapter failure. The three debug listeners
closed and the Godot/SDK process check found no remaining owned children.
The fixed native peak working set sampled at the board and resize boundary was
1.89 GiB. [Known shutdown boundary](../quickstart.md#troubleshooting)

Natural full-battle play, other display aspect ratios, additional camera paths,
and original VDP pixel and timing equivalence remain **Unknown**.
