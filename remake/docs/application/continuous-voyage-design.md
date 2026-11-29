# Continuous world-map voyage

The [#2406](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406) field presentation follows the
ship from the Grans dock to Parmecia and into the damaged hold. The captain's event and Map73's independent
arrival program still own every choice, movement, dialogue, sound and transfer. Two existing overworld terrain
banks and ship sprite 211 supply the chart in both graphics modes.

**Scope and decision.** High rigor applies because the camera, two scene loads, an independent map admission,
private media and first player control have different owners. This adapter slice ends at first player control in the hold. Story equivalence,
mode-correct full-viewport coverage and bounds on resource residency are its release conditions. Later plank
play, encounters and sailing under player control have separate owners.

## Logical scenes and their field presentation

**Confirmed:** The following combines the pinned
[dock script](../../../docs/research/chapters/grans-opening/earthquake-town-through-docks-departure.md),
[arrival script](../../../docs/research/chapters/grans-opening/voyage-through-damaged-ship-control.md), mounted
gameplay selection and
[carried remake observation](pre-voyage-campaign.md#tower-return-through-first-damaged-ship-control).
Coordinates are in the named map's cells. A load's view origin, a warp landing, a plane's source position and an
actor's position serve different purposes.

| Story boundary | Current picture, sound and effects |
| --- | --- |
| Map44 F507, before commitment | Map4 east exit → (1,25) Right. From (11,14) Left, Talk to captain 138 at (10,14). The dock is the (0,0)–(39,31) area, with A at the dock and B offset down 32 cells. Ordinary camera follows Bowie. F507 init requests Boss Attack (6) and fade-in. Text 1008/1009 leads to the real choice. No or Back gives 1010 and usable field control. No departure receipt. |
| Yes, still in the captain event | Nested `cs_54578` stages Bowie, two guards and the three royal followers. The eight 3×1 gangway copies and camera destinations (10,11), (13,12), (11,12), (11,13) follow their script. The party debates leaving Elis for Parmecia. F74 clears before the A/B planes scroll apart. Those existing actors survive the flag clear until population replacement. |
| Inline Map66 shore | A black load changes to the 64×64 Grans overworld at view (28,26). A separate list places entity 0 at (34,33) Right and the script sets its sprite to ship 211. Its authored right/up course totals (+6,−5), with an unjoined movement list. Quake 3/5, lightning 118/C2, two white flashes around the 10×15 layout copy (0,49) → (28,23), then diminishing quake. Area field music is Main Theme (1/C2). The script queues Map73 (26,13) Right, clears F640 and returns. No ordinary Map66 init or player input. |
| Map73 admission → first voyage reading | A new default init on F700 clear calls `cs_503A6`. Reset party battle stats, reload this map at view (0,0), detach camera and install a new list. Bowie and the speakers are staged offscreen at (63,63). Ship 132, sprite 211, is at (5,5) Right. This ship is a new entity. A uses the 11×10 room and B begins at (0,10). A 22×10 sea copy and explicit Town music (8/CB) precede the fade-in. The ordinary area field binding for Map73 is 1. Scripted selection, pending map music and area selection all remain with their existing consumers. |
| Crossing and grounding on Map73 | Astral, Bowie, Sarah, Minister and Jaha speak. B accelerates under the ship. The F6 branch adds Kiwi's land sighting and the royal exchange. Both branches direct the captain to land. B's position is explicitly rewritten to (0x1200,0x3F60) in sixteenth-source-pixel units, then its X scroll slows and stops. Quake, the awaited end of 132's one-cell Right action, impact dialogue and narration precede the next load. These plane writes depict travel without establishing geographic ship coordinates. |
| Map14 ashore → below deck, both inline in Map73 init | First load at view (18,25) selects (0,21)–(34,41), B offset +21 Y. Bowie is at (0,0), Minister 128 at (23,30) addresses townsfolk 129–140 about the ship's timber. Second load at (45,2) selects (35,0)–(55,12), A offset +13 Y, main plane B. Bowie is at (40,8) Left. 131–133 now denote objects. Jaha's plank gag uses working blocks, falling 88, door 92, quake and hide. Kiwi is hidden if F6 is clear. Final camera destination (34,4), priority changes and caller return precede the F700 write. Map14 area music is Town. Neither inline load runs ordinary Map14 init. |
| First control | In the carried 1920×1080 run the bound camera drew the textured player at (480,600), scale 4, with 1,821 background tile draws. F700 set, F74/F640 clear, no active script/wait, Down reached (40,9). First input is below deck. The separate [plank and deck exchange](map14-plank-deck.md) requires a later player action. |

**Confirmed:** [MapTransfer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs) binds scene
loads to a settled black logical display and the explicit origin.
[ExplorationViewRunner](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationViewRunner.cs) selects
the scene area. [WorldViewportLayout](../../game/src/Maps/WorldViewportLayout.cs) resets its clamped target when
the map or disjoint bounds change.
[ExplorationPresentation](../../game/src/Exploration/ExplorationPresentation.cs) draws explicit A/B positions,
offsets the logical half-frame for the client, then intersects the area with the viewport at the **drawn
main-plane origin**. Thus interpolating the ordinary follow camera alone would leave the explicit plane clip
intact. A map change also disposes the active terrain textures.
[SessionAudio](../../game/src/Audio/SessionAudio.cs) uses the logical view area, script deliveries and retained
music context.

At the [display baseline](../godot/presentation.md#presentation-policy-and-current-layout), a 24-source-pixel
cell covers 96 logical pixels in either graphics mode. The 11×10 voyage area can cover **at most 1056×960** of
the client at scale 4, even with HD textures. It covers at most 49% of 1920×1080 and 12.3% of 3840×2160 by area.
The shipped [terrain observation](../content/asset-inventory.md#static-terrain-native-replay) read actual 96px
terrain on Map66, Map73 B at (0,10) and (12,42), and a nonempty A draw at (11,0) beside the blank A room. The
observer reached HD Map14 control. The
[boarding observation](../evidence/opening-loop-acceptance.md#pre-voyage-showcase-e2e-2357) separately
establishes the ordinary cast, choice and successor step.

**Inferred:** The authored reload into a small room, independent plane shift and field fades explain a visible
break even with the HD bank selected. **Unknown:** Which draws the user saw on their build, mode and DPI, actual
size of the first visible clip there, and whether a distinct fallback or blank first draw also occurred. A
selected resource cannot establish the appearance of every draw. The existing route witnesses and direct lookup
below distinguish the design alternatives. The implementation observations below use the same story inputs.

## Route and camera

Use one eastward chart measured in overworld cells, positive Y south. These are art-direction coordinates. The
simulation keeps its existing map coordinates, walkability and encounter admission. For the Grans part use chart
coordinates directly as Map66 cells. For the Parmecia part read Map73 at **(chart X − 56, chart Y + 19)**. At
the splice, left through chart column 57 and right from 58, both sides have water on either side of the join
across the required travel band. Keep a one-cell donor margin for neighborhood sampling. Use one phase clock and
integer-aligned tile grid on both sides.

| Beat | What the player sees and what moves it |
| --- | --- |
| Embark and cast off | Keep the actual dock view, speakers, guards, plank and reading UI through explicit Yes and the royal debate. At the gangway's withdrawal retain the projected ship-side end of the gangway as the close-up landmark. During the existing cast-off scroll pull back from that landmark to the chart hull at (34,33), facing east. Match the same point on the near side of both hull representations during their overlap. The last 3×1 withdrawal copy ends at (12,15). Its middle block centre (13.5,15.5) on A meets the near gunwale. |
| Clear Grans | Follow the same hull through (35,33), (35,31), (36,31), (36,30), (37,30), (37,28), (40,28), using the live Map66 motion wherever it owns the ship. Use its facing on each turn. Preserve the coastline astern so the player can see the **live** quake copy land on Grans. Apply Reduced Flash to quake/flash as today. Lightning and the quake supply the storm beat here. |
| Open water and dialogue | Leave Grans toward (57,28), then (72,28), facing east. Keep position and velocity through the queued Map73 admission, its (0,0) reload and the replacement of slot 0 by reference 132. Deliver the ordinary dialogue and portraits over the same moving/holding world. Sarah's seasickness and the optional Kiwi exchange retain their place. The camera never visits the storage coordinates of offscreen speakers. |
| Landfall | Reveal the Parmecia coast ahead, approach (86,28) and ease the final Right movement to (87,28). These sample Map73 (30,47) water and the first adjacent non-water block at (31,47). Decelerate with the existing B-scroll slowdown and join of ship 132. Hold the grounded hull for the impact exchange and narration. Keep the shoreline fixed relative to it. |
| Shore, then hold | Move in from the grounded bow to the shore gathering around Minister (23,30). Use the moored hull as the exterior reference while directing attention from the crowd to the ship interior. Blend to the **live**, already populated Map14 hold with the plank group at (44–46,6). Use its current camera/facing/scale at the end of the move. The Jaha sequence and ordinary follow camera can then finish in the existing room. The exterior retires before the first playable draw. Small interiors resume their ordinary legal-area framing. |

- **Framing.** At sea keep the normal 96 logical pixels/cell. Track a point two cells ahead of the hull, with
  the existing vertical reading allowance. Ease from zero lead at the pier, reduce it to zero at impact. Only
  the two perspective changes at the dock and landing vary magnification. Match the transformed landmark and its
  screen velocity while exchanging local and chart layers. Round once in output pixels for nearest sampling.
  Resizing recomputes the visible world about that same tracked point at the same travel progress. Wider clients
  reveal additional coast/water.
- **Timing.** Assign travel distance to the existing motion and bounded automatic spans (cast-off, accelerating
  scroll, narration wait, long approach waits and final one-cell move). Interpolate within each span by its
  serviced simulation ticks or motion fraction. Hold at a reading bound when time is exhausted. A reader who
  lingers sees animated water without sailing past a story beat. An immediate Confirm or held Accelerate uses
  the same endpoints. Time spent paused, waiting for focus or resizing adds no nautical distance.
- **Handoffs.** Draw sufficient underlying coastline/water before exchanging views. Use the field fades during
  those specific loads to blend the outgoing close-up or incoming shore/hold over the continuous world. Maintain
  the reducer's black-load prerequisite, fade delivery/token checks and logical completion. A full opaque black
  modulation inherited from the field root would also blacken a child chart. Give the voyage its own world
  draw/modulation scope for these blends, below FieldUi and HostUi. Keep explicit lightning visible according to
  settings. No screenshot textures or second gameplay instance are needed.
- **Interface.** A field-view-owned voyage presenter consumes the admitted session, ordered program
  operations/results, current wait/tick, live layout, population, selected visuals and viewport. Activate on the
  committed departure call under the captain root. Continue across **only** its queued Map73 first init, release
  to Map14 when the live hold is ready. Use program identity plus typed operations (gangway copy, sea motion,
  quake copy, plane-position call, inline scene loads); split compiled labels such as `cs-50426` remain part of
  that caller. Read operation provenance from
  [ProgramRunner](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs) and
  [SessionResult](../../src/Sf2.Remake.Application/Runtime/SessionContract.cs). A single submit may cross
  several operations. Do not key the route to the visible text, a polled map number or every intermediate frame.
  Keep only the current visual leg, anchor and needed donor resources per session. It emits draw data, with no
  command, wait, save field, RNG call or audio request. Replacement, failure, exit or a different root drops the
  presentation. A direct Map14 Continue, Map66 battle or F700-set Map73 visit starts normally.

Simply replacing textures would keep the 11×10 clip. Enlarging the generic scene bounds would expose packed
rooms, offscreen speakers and the B-plane jump. A single new playable map would duplicate warp, collision, setup
and save responsibilities. A chart drawn by the field presenter confines the change to the voyage while allowing
dock and hold close-ups to retain their actors and layout edits.

## Media feasibility and cost

**Confirmed:** The [tracked bindings](../content/metadata/current-media.tsv) and
[selected gameplay role](../content/metadata/selection.json) agree on Original + HD terrain and tile animation
for 44/66/73/14, ship 211 and royal portraits 31/32. The read-only world is 99,370,095 bytes at the inspected
selection. Each of the ship's three directional sheets is 48×24 Original or 192×96 HD (two frames). The four HD
terrain bank files are respectively 560,262 / 3,606,612 / 928,581 / 586,275 bytes. Reuse the mutable quake
region and the existing lightning, palette, audio and motion services. The Map65 opening storm belongs to an
independently selected opening sequence. No separate ocean-storm bitmap or opening package is required.

The shared atlas identity, block-3 words and base HD block agree across 66/73. The first 20-tick animation phase
has identical Original and HD block-3 replacements across donors. In the second 20-tick phase both omit the
replacement and use the base. An initial lookup assumed a replacement in every phase and failed on phase two.
The comparison below checks absence explicitly. The static check reads one 95 MiB world and the two selected
banks, with linear time in their bytes and memory dominated by one parsed world. It writes no private payload.
The 3×3 all-water HD context also matches across donors in the static bank and the replacement phase. At the
splice retain those interior neighborhoods and validate the **drawn** context/phase at both edges; a phase
restart can still expose the join.

Reproduce the bounded checks from the checkout root. This reads the configured immutable gameplay selection and
emits only coordinates and summary facts. Source provenance is the USA retail SHA-256
`9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9` and SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`.

```powershell
. ./local/private-inputs.ps1
@'
import json, os
from pathlib import Path
selection = json.loads(Path("remake/docs/content/metadata/selection.json").read_bytes())
root = Path(os.environ["SF2_SHARED_INPUT_ROOT"]) / selection["gameplay"]
world = json.loads((root / "world.json").read_bytes())["world"]
maps = {m["id"]: m for m in world["maps"]}
visuals = {v["map"]: v for v in world["presentation"]["maps"]}
for key in ("map-44", "map-66", "map-73", "map-14"):
    areas = maps[key]["areas"]
    print(key, [tuple(a[k] for k in ("minX","minY","maxX","maxY")) for a in areas],
          visuals[key]["music"], (root / visuals[key]["hdTerrainFile"]).stat().st_size)
a, b = (visuals[k] for k in ("map-66","map-73"))
assert a["atlas"]["sha256"] == b["atlas"]["sha256"] and a["blocks"][3] == b["blocks"][3]
def bank(v):
    return json.loads((root / v["hdTerrainFile"]).read_bytes())
def all_water(rows):
    return next((row["raster"] for row in rows if [3] * 9 in row["neighbors"]), None)
left_bank, right_bank = bank(a), bank(b)
assert left_bank["hdBlocks"][3] == right_bank["hdBlocks"][3]
context = all_water(left_bank["hdBlockContexts"])
assert context is not None and context == all_water(right_bank["hdBlockContexts"])
for i, (left, right) in enumerate(zip(a["tileAnimation"]["phases"], b["tileAnimation"]["phases"], strict=True)):
    def water(phase):
        return next((r for r in phase["blocks"] if r["block"] == 3), None)
    assert left["ticks"] == right["ticks"] == 20 and water(left) == water(right)
    assert all_water(left["contexts"]) == all_water(right["contexts"])
    assert (water(left) is not None) == (all_water(left["contexts"]) is not None) == (i == 0)
    print("phase", i, "replacement", water(left) is not None)
def block(key, x, y):
    return maps[key]["layout"][y][x] & 1023
assert all(block("map-66", x, y) == 3 for x in (56,57,58) for y in range(14,47))
assert all(block("map-73", x, y) == 3 for x in (1,2,3) for y in range(32,63))
assert [block("map-73", x, 47) for x in (30,31)] == [3,4]
ship = next(s for s in world["presentation"]["sprites"] if s["sprite"] == 211)
print("ship sheets", [(ship[k][0]["width"],ship[k][0]["height"]) for k in ("directions","hdDirections")])
'@ | python -B -X utf8 -
if ($LASTEXITCODE) { throw 'Voyage donor comparison failed' }
```

**Resource budget.** The chart uses the two mounted terrain donors directly. Two donor windows plus a few
coordinates suffice. Cull to the viewport plus one cell per edge and use existing block/actor selection,
animation phase and context keys. At 3840×2160, 96px/cell, allow about 43×26 cells per visible plane (fractional
origin and margin), linear in visible cells. Reuse sampled textures across equal cells. One 96×96 RGBA texture
costs 36 KiB before overhead; 512 additional distinct HD cells would cost 18 MiB GPU plus up to 18 MiB for
simultaneous CPU pixels. These are sizing assumptions, not a measured peak. Allow 32 MiB extra texture memory
and 64 MiB additional process working set as pilot thresholds. Measure actual peak including decode, cache
retirement and overlap with the local scene. Avoid decoding every bank anew on each draw or uploading a 6144²
composite (144 MiB RGBA per plane).

**Art review.** The runtime observations measure registration and coverage. A player can assess the apparent scale
of the dock hull and the shore reveal on the production display. If
the existing dock/shore fails a measured overlap, first adjust the crop/pivot. If art is still missing, limit a
separate proposal to one transition trim of at most 2×2 cells in one source and one HD variant (48² + 192² RGBA
≈153 KiB decoded, budget 256 KiB encoded and 0.5 MiB including a CPU/GPU pair). The media owner identifies
private source/rights or supplies project-authored art, derives variants into fresh checkout scratch, stages
only the changed gameplay dependencies and regenerates selection plus current-media rows through the
[incremental publication workflow](../content/asset-pipeline-workflow.md#incremental-run). Budget any rewritten
world container separately at its actual size. Revert both tracked selections and rows together to the retained
previous role on failure. This design has no asset publication dependency.

## Implementation and release boundary

| Part | Owner and release check |
| --- | --- |
| Coast and ship | The field presenter samples the two terrain donors and draws sprite 211. Check the pre/post-quake shore and splice in both animation phases at the largest physical size. |
| Dock, landing and hold | The field presenter matches its live local geometry to the chart during the existing scroll and fades. Check that the overlap lasts across each change of camera ownership and that ordinary first control draws the real room. |
| Input and rollback | The existing dialogue-skip owner controls both root ends. Compare each with the lawful ordinary path. Reverting the adapter change restores the prior field projection on the same save and four selected media roles. The baseline runs below exercise that projection. |

The [voyage state](../../game/src/Exploration/VoyagePresentation.cs) consumes the ordered instructions in the
normal submit path. It retains the live Grans working layout through the west-to-east crossing. The
[chart renderer](../../game/src/Exploration/ExplorationPresentation.Voyage.cs) owns a nearest-filtered world
item below the white flash and dialogue UI. Its opacity follows the cast-off scroll and the two Map14
population fades. It scales and translates the live dock or room about the measured gangway, Minister or
middle plank. Releasing the west bank on Map73 admission bounds the cache. The hold fade hands the field back
before Jaha moves. A failed or replaced session releases its draw item and textures.

The at-sea grid is 96 logical pixels per cell. During an overlap, it grows toward 144 pixels at the local
close-up end. The local view scales from 1 toward 0.78 as the exterior takes over. The near gunwale is a
quarter hull height below centre, and the grounded bow is a third hull width forward. Easing uses serviced
simulation ticks. Cast-off takes 160 ticks, west-to-open-water travel 120, acceleration and the open-water
span 164. Approach covers the 240- and 205-tick waits, eleven one-tick scroll decrements and the final
48-tick wait. The live one-cell action of entity 132 then supplies grounding.

[PR #2419](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2419) supplies the accepted
[root-scoped skip](dialogue-skip-design.md#reproduce-the-field-slice). The chart consumes delivered operations
across the root change. Mapped Cancel at 1020 reaches a fresh 2213. A separate request in the arrival root
can reach the hold. Confirm, held Accelerate and the choice's Cancel/No retain their existing owners.

### Acceptance route

Start with the [boarding progression table](pre-voyage-campaign.md#showcase-starts-and-continuity). Copy the
registered `post-battle07-return/slot1.json` into a disposable namespace, verify its actual party and follow
Map58 → castle → quake → Map44. A legal shorter comparison can use the documented carried castle predecessor.
For a controlled F6 variation use ordinary setup loading with stated membership/flags and no injected cursor or
alias map. The #2329 dock snapshot maps the royal actors to Bowie and is unsuitable for a natural-cast
comparison.

Use the checkout's built Debug adapter,
[development launcher and semantic port](../verification/debug-port.md#development-default). For a direct
read-only fixture start point `$seedCopy` to the copy and `$run` to a fresh external run directory. Load the
same private-input configuration, then run:

```powershell
python remake/tools/debug_dev.py --port 42332 --run-dir "$run" --save "$seedCopy"
# From a second shell in this checkout, for the actual running instance:
python remake/tools/debug_client.py 42332 "observe host" "observe state" "observe audio"
```

Use the unshown desktop and Dummy audio. Store only bounded before/after fields at the named seams. No gameplay
images or movie acquisition. One process runs at a time. Each native sample has a 180 s, 3 GiB working-set and
10 MiB report ceiling. Total scratch has a 1 GiB ceiling. The paired pilot limits additional chart textures
to 32 MiB and additional process working set to 64 MiB.

| Check | Acceptance at the running instance |
| --- | --- |
| Cold size, mode, resize | For **each** of Original and HD, cold-enter at 1920×1080, 3586×2115 at 200% DPI and 3840×2160. Also exercise the supported 1600×900 window. In each mode resize from 1080p to the high-DPI window during open sea and from 4K back to 1080p during approach. Record actual physical client, logical viewport, canvas scale and mode so DPI cannot silently reduce the test. |
| First visible draw and approach | At cast-off, first Map66 draw, both sides of Map73 admission/reload and B shift, grounding, both Map14 loads and control, read actual draw sequence, terrain source/variant/phase, ship identity/rect/facing, camera origin, world clip and transformed shore/ship landmarks. At sea every viewport edge has legal chart content; a positive total draw count alone misses empty margins. No stale/empty first visible draw or fixed 11×10 island. Compare common landmarks after accounting for scripted motion, easing, viewport-center displacement and intentional quake. At the same progress the two projections must agree within one physical output pixel after rounding. In the hold, compare the ordinary room clip. |
| Choices, cast and sound | No and cancel both return to usable dock control. On a fresh Talk choose Yes. Royal aliases B/A/D resolve to Astral/King/Minister (sprites 209/203/205) separately from joined/deployed Slade and optional Kiwi. Validate actual speaker, texture or absent portrait at docking and first sea reading. F6 clear omits its eight lines and hides Kiwi in the hold. Compare ordered music/SFX requests, current cue/timer and starts at cuts; a donor switch or resize adds no restart. Exercise pause/focus, acceleration, reduced flash and fresh input after release. |
| One-time state and onward play | With identical predecessor, input opportunities and seeds compare flags, joined and active lists, HP/MP/status after the real party reset, names, equipment, inventory/custody, gold, egress, working copies, party and ambient RNG at semantic boundaries. No allows ordinary ambient draws. For differing reading times compare serviced RNG draws against the corresponding ordinary schedule. No new RNG draw belongs to the camera. F74 clears on boarding, F640 after queueing, F700 after scene return. Keep F703/F408/F508 clear on the first route. Jaha hides in the hold but remains a member. Final state is Map14 (40,8) Left with no active wait and no new init or plank transfer. A fresh Down reaches (40,9) once. Compare the first Map73 reading and first Map14 control separately under skip. Engine, audio and presentation errors must be clear. |

### Runtime observation

Use the registered #2357 `docks-ready.json` in its own disposable namespace for the carried seven-member
route. It resolves 31/30/159 to slots 1/2/3 and has F74 set and F700 clear. Walk to (11,14), face Left, and
Talk. Try No, Back and a fresh Yes. Subscribe with `observe state` before Yes. `voyage` is the last chart
draw and `voyageCuts` retains bounded first draws at changes of leg, reload, quake-copy state, blend or viewport.
After release the live draw is null. A cut names the logical map and area, frame, tick, actual edge textures,
donor coordinates and tile phase, ship texture/frame size, hull and origin. During a handoff the field draw's
plane origin or actor rectangle, local scale and offset can independently reconstruct the contact in the chart.

For the mapped controls, follow the [two-root native probe](dialogue-skip-design.md#reproduce-the-field-slice)
with the same seed and settings. `observe audio` gives the ordered commands and active music. At field control
`observe layout Y` reads each four-row strip. Verify the final actor and send one fresh Down. Use the game's
native window (PID from `hello`, Win32 class `Engine`) for physical resize on the private desktop. Check the
result against `observe host`'s client and the draw's logical viewport. A launch resolution by itself can be
overridden by the host's initial window policy. On Windows, select the launcher's `sf2-debug-<PID>` desktop
with `OpenDesktopW` and `SetThreadDesktop`, using per-monitor-v2 DPI awareness. Enumerate that desktop's
`Engine` window for the game PID. For `SetWindowPos`, add the difference between `GetWindowRect` and
`GetClientRect` to the requested client size. Verify both client readings before the captain accepts and
after each resize. The two resize points are reading 2213 and the first observed `Approach` leg.

At first control, read the retained checks from the repository root with the same debug port:

```powershell
$s = (python remake/tools/debug_client.py 42332 "observe state" | ConvertFrom-Json).data
$s.voyageCuts | Select-Object leg, frame, tick, map, reload, viewport, hull, shipPixels, coastBlock, texturePeak
$s.voyageCuts | Where-Object landmark | Select-Object landmark, coverage, localContact, chartContact
$s.cameraProjection | Select-Object map, scale, legalScreen, actors
```

**Confirmed:** The accepted adapter and the HD chart pilot ran the same ordinary route at physical 1920×1080.
Peak working sets were 1,449,254,912 and 1,457,209,344 bytes, a difference of 7.59 MiB. The fixed-size
3840×2160 comparison measured 1,277,485,056 bytes on the accepted adapter and 1,291,436,032 on the pilot.
The integrated 4K run with the corrected approach measured 1,319,886,848 bytes and
27,353,088 bytes of chart textures, respectively 40.44 MiB above the matched process baseline and 26.09 MiB
of uploaded chart pixels. All include
startup, both shores and the first step in the hold. The working-set samples include the native runtime and
allocator. Texture counts use the allocated width × height × four bytes of each resident chart texture.

**Confirmed:** The 4K draw crossed the splice with block 3 from (57,28) on Map66 and (2,47) on Map73,
in phases 0 and 1. At (28,23) the Grans working block changed from 97 to 424 across the quake copy. The
last west-root and first Map73 chart draws both held (57,28). The Map73 reload and its admission can commit
before a separate render frame. The first recorded sea draw then identifies Map73 with reload count 1.
The two Map14 loads first draw the anchored coast over the black-load state. Only their respective live
populations start the crowd and plank blends. A post-draw native sample read field brightness zero on
Map66 and Map73 with the chart visible, top-level, modulation 1 and opacity 1.

At the carried dock the three royal aliases drew sprites 209, 203 and 205. The Minister's 1015 drew no
portrait, the King's 1019 drew portrait 32 and Astral's first independent reading 2213 drew 31. Both
ordinary rejections returned to a usable dock with the original flags. The seven-person route delivered
Kiwi's 2221 and the King's 2228. In the ordinary No/Back/Yes schedule, the music starts were Boss Attack
(6), Main Theme (1) and Town (8). The resize during 2213 retained Town and timer 203.

The only opening transition is the committed captain call in Map44. Static inspection of the state transitions
excludes an ordinary Map66 battle and an F700-set Map73 init from acquiring this chart.

Mapped Cancel at boarding stopped with `warp-admission`. The first 2213 waited with the live ship before
a fresh Cancel stopped at `field-input`. At boarding, 2213, landing and the subsequent Down, the held
3× and skip runs matched flags, party/roster, item custody, gold, both RNG seeds and seed copy, logical
view and text, callers, ordered handoffs and all 4,096 layout words. The short controls advanced different
presentation deliveries. At both completions the actor stood at (40,8) Left, F700 set, F74/F640 clear.
Jaha was hidden and still joined. Slade rose from 0 to 14 HP, with 2,806 gold and Map16 egress retained.
Down reached (40,9). A staged save at that tile restored to the populated Map14 hold with F700 and an empty
voyage draw history. The earlier (480,600) player observation predates the eight-source-pixel sprite
alignment in `8931bb57`. The current 1080p hold draws the 96px actor at (480,568).

| Physical client on the 192-DPI desktop | Logical viewport and canvas scale | Original | HD |
| --- | --- | --- | --- |
| 1600×900 | 1920×1080, output scale 5/6 | Mapped Confirm and eligible held 3× | Six members and Reduced Flash |
| 1920×1080 | 1920×1080, scale 1 | Cold entry, resize to 3586×2115 at 2213 | Cold entry, held reading, same resize, staged save |
| 3586×2115 | 3586×2115, scale 1 | Cold entry through landing | Cold entry and both mapped root skips, ordinary coast and hold after resize from 1080p |
| 3840×2160 | 3840×2160, scale 1 | Full cold route and an approach resize | Full cold route and a separate approach resize |

For each mode the two splice phases and four drawn corners used 24px Original or 96px HD textures. During
partial blends, independent reconstruction from the foreground origin or drawn actor rectangle agreed with
the chart contact to within 0.001 output pixel at the sampled gangway, Minister and plank. At the scripted
holds, window resizing retained the camera lead and hull after accounting for the viewport centre. A
1.65-second dwell at 2213 left the hull at (57,28) while 86 simulation ticks elapsed.

Two earlier sizing attempts picked an auxiliary GPU window or lost the private desktop handle. A subsequent
sample resized that auxiliary window while the game remained at 1600×900. Those samples cannot establish
physical 4K coverage. The successful comparisons read the game HWND and the running Godot host independently.
The first approach reached (86,28) after 445 ticks, before the authored slowdown finished. The corrected
504-tick span still advances near ticks 445, 456 and 486 (approximately X 85.50, 85.67 and 85.96 in the HD
4K sample) before handing over to the live hull. One Original run ended at the dock when a semantic Confirm
was rejected after a polled FieldTextWait. The retry resampled after the rejected input in a fresh run.
An additional canvas observer tried an unexposed parent-item getter. Its script errors invalidate that
observer run. The corrected check reads the native item's public top-level flag, modulation, opacity
and visibility after a draw.

A controlled six-member run removed F6/F38 from the tracked castle-quake start, retained the royal followers,
played the Map4 quake, and entered the dock through (50,24). The eight F6-only readings were absent. Kiwi
was hidden in the hold, and Reduced Flash suppressed two white cues. The separate lifecycle sample kept
(57,28) and Town across a native focus transfer, hid and restored the chart with its owner, and held its
origin with the scene tree paused. Replacing that host at 2213 released the old chart and attached a fresh
Map44 session without a chart. Some baseline and candidate exits reported two ObjectDB instances. The
teardown warning remains open independently of the verified release of the voyage node.

**Unknown:** The player's judgment of the transitions at their own display and audible playback through their
hardware. These tests use native draw and playback observations with Dummy audio.
