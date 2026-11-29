# Continuous world-map voyage

**Decision.** Replace the multi-map voyage sequence at the ordinary captain interaction with one authored voyage
map and one remake story program. The player sees the gangway recede, sails away from Grans, sees the Parmecian
coast come into view, and regains control below deck. The ship and camera follow the route written in that
program. This is the proposed content for
[issue #2406](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406). Implementation and player
visual acceptance are **Unknown**.

High rigor applies at the two location handoffs, where a visible transition, a persistent story effect and a
change in input ownership can coincide. The first implementation decision is whether the authored composition
fits the ordinary field renderer. The preceding
[architecture decision about content replacement](../architecture.md#modernizing-campaign-content) applies
throughout.

## A voyage map that fits the field

Use one 64×64 working layout with one continuous sea-level display area. Compose the coastlines around a shorter
route. The following are proposed **new map** cells that a content author may tune together.

| Site | Composition and camera |
| --- | --- |
| Western shore, columns 0–10 | Frame the dock and nearby headland on the left. Begin with ship 211 alongside the gangway around (10,33), facing east. Match the end of the live dock gangway to the ship's near side as the view opens. |
| Clearing Grans | Move the same ship toward (19,29). Use a small script-owned layout copy or swap of damaged coastal blocks for the quake while the coast is still visible. Give reserved copy-source cells sufficient distance from the camera strip. |
| Open water | Track the ship through (32,30). Use ordinary water across columns 11–52 outside the headland. The ship can hold position while readers linger. The water keeps animating independently of the distance travelled. |
| Eastern shore, columns 53–63 | Once the land sighting begins, approach the shore around (54,30), slow and ground the ship. Hold that position through the impact exchange. Match the bow to the shore gathering, then follow the action into the damaged hold. |

At the ordinary 96 output pixels per cell a 1920×1080 view spans 20×11.25 cells, and 3840×2160 spans 40×22.5.
Both fit inside 64×64. At the midpoint the wider view can cover roughly columns 12–51 with water at both edges.
Near the ends, fill the entire visible coast and sea up to the map boundary and let the field camera clamp. This
makes the west, open sea and east independently legible even at the wider extent. Check the *actual* projected
bounds, including field reading offset, fractional origin and the transition's widest footprint. Reserving a
hidden strip for copy sources only works if the camera never exposes it.
[Working layout](../../src/Sf2.Remake.Domain/Maps/WorkingMapLayout.cs) ·
[Field viewport](../../game/src/Maps/WorldViewportLayout.cs)

Give the map one admitted visual bank. First select already bound western and eastern coastline blocks, water
frames and ship 211. Build a compact local block index in content preparation, remapping used tile references,
palette/priority, water phases and HD neighborhood keys together. An equal numeric block ID from two banks does
not establish equal art. Use a common water neighborhood at each join. Keep the ordinary optional-resource
policy: absent ship HD uses the original ship at the same logical size, and absent tile animation uses the base
block. Validate actual drawn variants in each mode. If an existing bank can supply both shores recognizably, use
it directly. Donor suitability, unique remapped block count (10-bit limit) and private package size are
**Unknown** until a small crop is bound. Reuse existing asset provenance and publication ownership.
[Presentation assets](../content/presentation-assets.md) ·
[Asset workflow](../content/asset-pipeline-workflow.md#incremental-run)

## Entry, program and return to play

| Player-visible boundary | Content and execution |
| --- | --- |
| Talk to the captain in the F507 dock setup | Keep the ordinary Map44 entry, captain, prompt and Yes/No/Back. No or Back gives the refusal response and returns control at the dock. Bind the Yes continuation in Content to the new voyage program. Only this path commits departure. |
| Boarding and cast-off | Stage the party, guards and royal followers at the dock. Retain the debate about Elis, the order to depart and the gangway withdrawal. The program moves the surviving company into the voyage composition, assigns the ship actor its route and transfers the camera to it. Keep the royal dismissal and flag changes at their causal beats. |
| Quake, crossing and land sighting | Run the quake, flash and coastal damage, then the party's shipboard conversation in order. Apply the existing party battle-stat reset at its story beat. Respect F6 for Kiwi's sighting and the royal exchange. Both paths reach the captain's order to land. Each authored movement has a destination and speed. Use the existing motion/view waits for synchronization. Keep music and impact cues with their beats. |
| Grounding and refuge | The ship reaches the coast before the impact and narration. The Minister addresses the townsfolk about timber. Hand the picture to the populated shore and hold, with the existing occupants, Kiwi visibility and Jaha's plank gag. Return ordinary control in the Map14 hold at (40,8) Left, with F700 set and F74/F640 clear. The next Down step reaches (40,9). The later plank/deck interaction remains player-initiated. |

Bind the replacement through the campaign Content assembly before session creation. Existing story instructions
cover calls and flag branches, sprite and population selection, entity motion and joins, camera
target/follow/speed, view waits, plane changes, same-map layout copies, text, cues and scene loads. Keep the
script's movement, timing and camera targets together. A nested helper may share ordinary dialogue or room
setup. A renderer must be able to draw the result without seeing program names. The ordinary entry should select
only the replacement for this event, preserving unrelated uses of the donor maps.
[Program vocabulary](../../src/Sf2.Remake.Application/Content/Scenarios/StoryProgram.cs) ·
[Program execution](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs) ·
[Campaign content binding precedent](../../src/Sf2.Remake.Content/Scenarios/PrivateCastleSceneContent.cs)

**Seamless handoff.** Movement on the voyage map needs one camera and one ship. The material gap is at its
entrance and exit. Inline scene binding currently requires a settled black display and replaces its logical
view. Ordinary field rendering uses one active map and a fixed scale. A matching camera target alone cannot keep
the final dock draw visible until the first ship draw is ready. Prototype the two endpoint compositions with
ordinary drawing first. If the load shows black, exposes an empty frame or breaks landmark registration, the
minimum addition is a content-directed field transition. Name the two landmark positions and the transition span
in the script, hold the outgoing drawable world until the incoming field is prepared, then blend about the
common landmark below dialogue and flash. Add endpoint scales only where matching the close-up requires them.
Application owns cue completion, cancellation and input ownership; Godot owns the two projections and bounded
texture lifetime. Keep logical load validation and drive the transition from serviced story time. The acceptance
target includes continuous visible scenery even while a logical load is black.
[Scene load](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs) ·
[Field projection](../../game/src/Exploration/ExplorationPresentation.cs)

## Skip and save boundaries

Use the existing field skip executor, its current wait token and release guard. Protect the captain's choice.
After commitment, a skip during the departure or crossing may finish that passage and stop at the first shared
landing-order reading, including on the F6 path. Keep that reading visible until fresh input. A fresh skip
during the landing passage may finish the scripted shore and hold events up to the first player-controlled step.
Ordinary Confirm advances reading. Neither path consumes the next movement or triggers the later plank
interaction. If an ordinary location admission ends a request earlier, leave the next reading live. Specify
these stops by story meaning, independent of how many times a player presses Cancel.

A nested call, a fresh text token or an inline scene load within a root does not currently stop a skip. If the
landing-order reading remains inside the same root, add a single authored segment boundary there. The
Application interpreter clears the active skip at that instruction, then reaches the normal reading wait;
Content admits the instruction. The Godot input path keeps its existing release guard. This handles normal play,
held Cancel and both F6 branches without splitting the voyage into artificial map transfers.
[Dialogue skip execution and guards](dialogue-skip-design.md#implementation-and-acceptance)

Ordinary field saves capture settled visits. An eligible pre-departure record must restore its dock population
and unspent event so Talk selects the replacement. An eligible post-arrival record must restore its populated
hold and consumed event without rerunning arrival. Stage old legal records before rollout and check format,
profile, gameplay revision and saved action bindings under the real restore path. If an identity or action
binding differs, use an explicit narrowly admitted compatibility for those settled endpoints or keep the old
compatible profile available. Keep the slot intact on rejection. An old in-flight program cursor has no mapping
into the new program. Ordinary field Save does not offer that checkpoint. Any independently supported persisted
in-flight format needs an explicit versioned continuation decision before enabling the replacement for it.
Runtime-only debug starts carry no save compatibility promise.
[Settled save admission and restore](opening-session-lifecycle.md#unified-settled-field-snapshots)

## Pilot and acceptance

1. **Content pilot.** From a legal dock predecessor, use normal Talk and Yes to enter the proposed map, travel
   on one scripted ship and reach the shore. Check No/Back independently. Count the blocks and variants actually
   needed, fit the widest frame, and measure crop preparation and two-view residency before expanding artwork.
   Use 32 MiB of additional uploaded textures and 64 MiB of additional working set as pilot review thresholds. A
   64×64 layout contains 4,096 words. The cost to measure is the referenced art and any overlap during the
   transition.
2. **Representative native checks.** Start with 1080p and near-4K physical clients. Observe the first and last
   actual field draws at both location handoffs, ship position/facing/size, live camera origin, shoreline, water
   phase, viewport coverage, absence of blank or cropped frames, and the next mapped input at each skip
   boundary. Check the first playable hold draw and one legal step. Use background muted runs and
   state/projection observations. Preserve failures. A wide shot with a seam, hard cut or full-screen black
   fails even if the story state is correct.
3. **Story and compatibility.** Compare natural and skipped runs at commitment, landfall and settled control.
   Check ordered dialogue/speaker and choice branches, unique effects, permanent and temporary party membership,
   HP/MP/status, item/equipment custody, gold, flags, egress and the restored hold. Verify deliberate music
   changes, quake/impact cues and lack of accidental restarts. Additional RNG use must have a named owner and
   preserve gameplay outcomes. Use matched F6 cases, staged saves, both graphics modes and missing optional
   variants. Expand to resize, pause and accelerate where they can invalidate framing or input. Internal map
   IDs, source tick counts, purely visual RNG and exact audio finish ticks are free to change with the
   composition.

If the replacement fails its content or handoff checks, retain the accepted ordinary campaign binding and its
compatible media selection. Publish or revert any later content selection and corresponding media references
together after checking which save revisions they admit. The prior adapter candidate has no role in that
fallback.

## Historical evidence

**Confirmed:** The accepted original-route account, carried dock precursor and later plank interaction document
story consequences and valid start/end points.
[Dock departure](../../../docs/research/chapters/grans-opening/earthquake-town-through-docks-departure.md) ·
[Voyage and damaged ship](../../../docs/research/chapters/grans-opening/voyage-through-damaged-ship-control.md)
· [Campaign handoff](pre-voyage-campaign.md) · [Map14 plank and deck](map14-plank-deck.md)

The earlier [design PR #2420](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2420) and the
[frozen candidate record at c0cc0256](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/c0cc0256dbfa917f0b07dd0f7d5913ba005f980d/remake/docs/application/continuous-voyage-design.md)
preserve its donor analysis, 36 native samples, completed failures and resource measurements. The candidate used
the original multi-map sequence and a separate adapter voyage clock.
[Draft PR #2423](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2423) retains that code for review.
Its [two open findings](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2423#issuecomment-7248464377)
cover missing optional art and an obsolete Escape probe recipe. Recheck the actual replacement path and
verification routing when retiring the candidate. The new map, script, transitions and save compatibility still
require their own implementation and evidence.
