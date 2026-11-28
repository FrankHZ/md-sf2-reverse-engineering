# Continuous world-map voyage

**Recommendation for [#2406](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406).** Keep the
captain and the two story roots in charge of the trip. Give the player one view of the ship leaving Grans,
crossing water and running aground on Parmecia. The same hull and coastline stay in view as the camera pulls out
from the dock or moves in for the landing. The shipped Map66 and Map73 media already meet in matching animated
water. Start with those two shores and no new artwork.

**Scope and decision.** High rigor applies because the camera, two scene loads, an independent map admission,
private media and first player control have different owners. This is a proposed remake presentation change. The
milestone is design review. Free sailing, a navigable continent map, new plot, later plank play and a general
cutscene system have separate scope. The first implementation decision is whether the existing donors make a
convincing coast-to-coast trip at the largest supported target size. Story equivalence and the handoff to
ordinary play are release conditions.

## Where the current picture changes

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
below distinguish the design alternatives. No new native sample was needed for this decision.

## Proposed route and camera

Use one eastward chart measured in overworld cells, positive Y south. These are art-direction coordinates. The
simulation keeps its existing map coordinates, walkability and encounter admission. For the Grans part use chart
coordinates directly as Map66 cells. For the Parmecia part read Map73 at **(chart X − 56, chart Y + 19)**. At
the splice, left through chart column 57 and right from 58, both sides have water on either side of the join
across the required travel band. Keep a one-cell donor margin for neighborhood sampling. Use one phase clock and
integer-aligned tile grid on both sides.

| Beat | What the player sees and what moves it |
| --- | --- |
| Embark and cast off | Keep the actual dock view, speakers, guards, plank and reading UI through explicit Yes and the royal debate. At the gangway's withdrawal retain the projected ship-side end of the gangway as the close-up landmark. During the existing cast-off scroll pull back from that landmark to the chart hull at (34,33), facing east. Match the same point on the near side of both hull representations during their overlap. A draw sample on each side fixes the local pivot during implementation. |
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

**Proposed budget.** New private raster files and copies of the world: zero. Two donor windows plus a few
coordinates suffice. Cull to the viewport plus one cell per edge and use existing block/actor selection,
animation phase and context keys. At 3840×2160, 96px/cell, allow about 43×26 cells per visible plane (fractional
origin and margin), linear in visible cells. Reuse sampled textures across equal cells. One 96×96 RGBA texture
costs 36 KiB before overhead; 512 additional distinct HD cells would cost 18 MiB GPU plus up to 18 MiB for
simultaneous CPU pixels. These are sizing assumptions, not a measured peak. Allow 32 MiB extra texture memory
and 64 MiB additional process working set as pilot thresholds. Measure actual peak including decode, cache
retirement and overlap with the local scene. Avoid decoding every bank anew on each draw or uploading a 6144²
composite (144 MiB RGBA per plane).

**Remaining art question.** Check the dock-hull pivot, shoreline contact and close-up reveal at native size. If
the existing dock/shore fails a measured overlap, first adjust the crop/pivot. If art is still missing, limit a
separate proposal to one transition trim of at most 2×2 cells in one source and one HD variant (48² + 192² RGBA
≈153 KiB decoded, budget 256 KiB encoded and 0.5 MiB including a CPU/GPU pair). The media owner identifies
private source/rights or supplies project-authored art, derives variants into fresh checkout scratch, stages
only the changed gameplay dependencies and regenerates selection plus current-media rows through the
[incremental publication workflow](../content/asset-pipeline-workflow.md#incremental-run). Budget any rewritten
world container separately at its actual size. Revert both tracked selections and rows together to the retained
previous role on failure. This design has no asset publication dependency.

## Serial implementation and release checks

| Order and expected write ownership | Smallest reviewable outcome | Counterexample, acceptance and rollback |
| --- | --- | --- |
| 1. Chart and voyage projection after design acceptance. Under `remake/game/src/Exploration/`: new `VoyagePresentation.cs` and `ExplorationPresentation.Voyage.cs`, existing `ExplorationPresentation.cs` and `ExplorationSessionView.cs`. Use existing `Maps/MapBlockTextures.cs` as a consumer. | One vertical slice draws the two-shore chart, animated mode-correct water, quake change and hull from the real departure and through the Map73 root change. Pass live submit results to the presenter independent of debug subscriptions. Reuse field texture/geometry routines through the partial class, with scoped donor lifetime. Keep the ordinary landing presentation until slice 2. | Capture ordinary pre-change comparison, then HD at 1080p and cold 4K. Check splice in both animation phases and resize during the Map73 reading. F700-set reentry, declining and unrelated overworld scenes never activate it. Profile one high-density edge; stop for missing bindings, excess resource residency or exposed packed cells. Revert the adapter slice to restore the original voyage. |
| 2. Dock and Map14 match moves, after 1. Same four adapter paths, plus `ExplorationPresentation.Palette.cs` only if required for scoped modulation. | Integrate the cast-off, landfall, crowd and hold transforms; retain first-control framing and release the route textures with the session. Use the existing camera/draw observation in those adapter paths for a bounded landmark, resource selector, clip, phase and draw sequence if absent. | Instant Confirm, leisurely reading, absent Kiwi, Reduced Flash, resize and focus recovery must land at the same scene with the right actor. Both draws of a blend must share the point of contact. Retire a covered/replaced session without a stale overlay. Revert 2 then 1 if either seam fails the release matrix. |
| 3. Independent integration after 1/2 and the accepted #2405 delivery, if available. Verification and results in this design owner; reserve the same adapter paths only for a demonstrated voyage defect. | Compare normal Confirm, held Accelerate and each **separate** root skip with the legal baseline. A presentation-only implementation should need no change in Domain, reducers, content readers, skip semantics or saves. | A skip ending on Map73's first reading cannot suppress it or carry through to Map14. A fresh skip in Map73 may reach ordinary Map14 control. If the delivery contract changes, return that defect to its owning issue before claiming compatibility. Hold release or revert the voyage commits in reverse order; retain old saves/media and failed observations. |

Expected paths are reservations for future slices, subject to live writer checks. Serialize the shared presenter
after any concurrent field-input changes. #2383 spell inventory work supplies no voyage dependency. At the
inspected base ordinary Confirm advances reading, held Accelerate speeds eligible automatic work and the open
prompt owns Cancel/No. The [#2405 design](dialogue-skip-design.md) is accepted;
[PR #2419](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2419) is a separate implementation under
review. The chart bridges the physical voyage across roots; a skip request ends at the next decision, new root
or input boundary. Preserve the existing release barrier and reconcile the visual leg to the actual new snapshot
if many operations are omitted in one update. The first new-root reading and first controllable hold must
immediately have their correct live composition.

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
images or movie acquisition. For the initial design the new native run count, external runs and generated media
are all zero. A future representative diagnostic under the dispatch budget uses one process, ≤180 s, ≤3 GiB
peak, ≤10 MiB report and ≤1 GiB total scratch; stop and retain the observed boundary if exceeded. The full
release matrix is later implementation work.

| Check | Acceptance at the running instance |
| --- | --- |
| Cold size, mode, resize | For **each** of Original and HD, cold-enter at 1920×1080, 3586×2115 at 200% DPI and 3840×2160. Also exercise the supported 1600×900 window. In each mode resize from 1080p to the high-DPI window during open sea and from 4K back to 1080p during approach. Record actual physical client, logical viewport, canvas scale and mode so DPI cannot silently reduce the test. |
| First visible draw and approach | At cast-off, first Map66 draw, both sides of Map73 admission/reload and B shift, grounding, both Map14 loads and control, read actual draw sequence, terrain source/variant/phase, ship identity/rect/facing, camera origin, world clip and transformed shore/ship landmarks. At sea every viewport edge has legal chart content; a positive total draw count alone misses empty margins. No stale/empty first visible draw or fixed 11×10 island. Compare common landmarks after accounting for scripted motion, easing, viewport-center displacement and intentional quake. At the same progress the two projections must agree within one physical output pixel after rounding. In the hold, compare the ordinary room clip. |
| Choices, cast and sound | No and cancel both return to usable dock control. On a fresh Talk choose Yes. Royal aliases B/A/D resolve to Astral/King/Minister (sprites 209/203/205) separately from joined/deployed Slade and optional Kiwi. Validate actual speaker, texture or absent portrait at docking and first sea reading. F6 clear omits its eight lines and hides Kiwi in the hold. Compare ordered music/SFX requests, current cue/timer and starts at cuts; a donor switch or resize adds no restart. Exercise pause/focus, acceleration, reduced flash and fresh input after release. |
| One-time state and onward play | With identical predecessor, input opportunities and seeds compare flags, joined and active lists, HP/MP/status after the real party reset, names, equipment, inventory/custody, gold, egress, working copies, party and ambient RNG at semantic boundaries. No allows ordinary ambient draws. For differing reading times compare serviced RNG draws against the corresponding ordinary schedule. No new RNG draw belongs to the camera. F74 clears on boarding, F640 after queueing, F700 after scene return. Keep F703/F408/F508 clear on the first route. Jaha hides in the hold but remains a member. Final state is Map14 (40,8) Left with no active wait and no new init or plank transfer. A fresh Down reaches (40,9) once. Compare the first Map73 reading and first Map14 control separately under skip. Engine, audio and presentation errors must be clear. |

The retained evidence establishes the present story and selected HD draws. The continuous camera, enlarged sea
coverage, landmark tolerances, peak memory, skip compatibility and the player's judgment of the transition
remain **Unknown** until the implementation is exercised.
