# Camera composition review

[Issue #2424](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2424) ·
[Selected content and observation record](../evidence/camera-composition-audit.md) ·
[Campaign feature trace](../capability-status.md#campaign-feature-trace)

## Agreement

**High rigor.** The opening role, campaign stages, persistence boundaries and shared renderer have
different owners. A change to a shared projection rule can affect several chapters even when the
reported scene is small. Stage A inventories the selected routes by camera behavior, verifies
representative seams, and chooses the first implementation slice. It ends with an independent
design review. Each implementation slice earns acceptance at its ordinary entry and control
handoff. Human judgment of readability, pacing and comfort remains **Unknown** until checked.

A scene should put the speaker, important action or landmark where the player can track it while
preserving intelligible screen geography. Stage actor placements, camera changes and dialogue
together in the scene program. Review their relation to the visible area and dialogue rectangle at
1080p and near 4K. An intentional cut should identify the outgoing and incoming event and its
attention target. A movement-to-control handoff should frame the actor who can take the next
input. Keep choices, ordered effects and settled state accurate on natural and supported skip
paths. [Modernizing campaign content](../architecture.md#modernizing-campaign-content)

## Coverage of the selected routes

The [four-role scan](../evidence/camera-composition-audit.md#selected-role-inventory) covers packaged
roots and their program references, then joins representative entry points with the chapter
owners. Authored starts, selected private chapters and historical comparisons have different reach
boundaries. A packaged callback or map reference establishes a candidate path for inspection;
active setup flags, event location, admission and ordinary input establish when it runs. Rows below
group equivalent responsibilities across the campaign through the ending and its admitted branches.

| Ordinary entry and owner | Composition and transition to check | Coverage |
| --- | --- | --- |
| Startup, Intro1, Map42, before Title. [Opening lifecycle](opening-session-lifecycle.md#pre-title-opening-title-and-witch-entry) | Slade follow, explicit room origins, black reload, palette reveal. Track the first populated draw and the handoff to Intro2. | Confirmed static; retained complete opening and cross-act first draw. |
| Startup, Intro2, Map65. [Opening lifecycle](opening-session-lifecycle.md#pre-title-opening-title-and-witch-entry) | Staged actors revealed on a reset layout, blank dialogue at 4202, second black cut to populated castle, later detached pan → guard follow → detached pan. Keep the speaker and storm actions in the intended view. | Confirmed this run through single-act entry, including natural completion and Skip. Ordinary Intro1 → Intro2 evidence is retained. |
| Startup, Intro3 and Intro4, Map42 and Map65. [Opening lifecycle](opening-session-lifecycle.md#pre-title-opening-title-and-witch-entry) | Intro3 opens on a reset layout for 4215, loads the jewel room, follows Slade and reloads for escape. Intro4 uses palette changes, named actor follows and detached pans. Validate the first populated draw after black and fresh input at Title. | Confirmed current Intro3 reset/reload and first populated draws. Retained full sequence and Intro3 → Intro4 first draw. Intro3 uses a different reset area and bypasses the cache. |
| Title, Witch New Game/Continue, and menus. [Opening lifecycle](opening-session-lifecycle.md#current-lifecycle-and-state-authority) | Dedicated entry canvas. First field camera belongs to the mounted field or restored board, after the entry owner releases input. | World camera inapplicable to Title, Witch and standalone Settings. This run reached Title and the Witch menu, and retained New Game/Continue checks own the field mount. |
| Walk, Talk/Search, setup callbacks, and rooms. [Pre-voyage](pre-voyage-campaign.md) · [Optional locations](pre-voyage-optional-locations.md) · [Tristan caves](tristan-first-visit-and-caves.md) · [Late Galam evidence](../verification/field-programs.md#late-galam-guidance) | Ordinary clamped player follow, door/interior area and layer selection, with trigger scripts allowed to take and return the camera. Examine first destination draw, settled actor visibility and a legal step. Search and services normally leave camera authority with the world. | Confirmed static; retained map/room and save/restore observations at named starts. Unlisted setups and natural whole-route timing remain Unknown. |
| Automatic events, scripted interactions and special field rooms. [Map20 exorcism](../evidence/map20-exorcism-composition.md) · [Dark Caves](dark-caves-bedoe.md#dark-cave-aperture-projection) · [Creed consultation](creed-restoration.md#shrine-plane-reproduction) | Source-coordinate pans or actor follow, blank narration with retained offscreen actors, roof/copy/reload, an aperture or bounded packed rear. Confirm the first visible actor or tile and read/choice windows. E.g. at Map20 text 2212 the narration needs black and no visible retained cast. | Confirmed static; retained native Map20, Dark Caves and Map34 seams. Map34 source-row fix is accepted. |
| Battle approach through ordinary movement/zone/choice; then board input. [Session and programs](session-and-programs.md#bound-before-battle-scene-and-windows) · [Campaign trace](../capability-status.md#campaign-feature-trace) | Field-staged actors and camera before load; scripted board camera, focus or inspection after mount. Check first board draw, action availability and supported fast entry separately from story skip. | Confirmed static from map hooks and encounter links; retained chapter samples, including Battle29. Tactical close-up owns a separate canvas and has no field camera. |
| Victory, defeat and paid escape through field return. [Battle08](battle08-new-granseal.md#acceptance-evidence) · [Battle21](battle21-devils-tail.md) · [Staged return](../godot/presentation.md#staged-battle-return) | A board-relative or declared map-space origin can be correct. Map74/Map47, the Mitula branch and other later chapter returns use their owning scene bounds; establish first return draw, player follow and next input with receipt/state changes applied once. | Confirmed static, retained native and managed examples. Accepted Battle08/21 coordinate distinction and Map00/Battle29 source-coverage fix are controls. |
| Raft, Kraken and Caravan. [First raft](polca-first-raft.md) · [Kraken/Hassan](kraken-hassan.md) · [Caravan travel](caravan-travel.md) | Board/unboard, park nontravel actors, follow the moving owner, transition between water/land and board. Check actual controlled actor and first step after dismount or return. | Confirmed static with bounded retained route evidence; broader vehicle services outside the admitted sample. |
| Captain's Yes/No at Map44 → sea chart → Map14. [Continuous voyage](continuous-voyage-design.md) | Landmarks and dialogue anchor the two endpoint dissolves; entity 132 drives the middle sea camera. Look at the Grans shore during the quake, open water before the opposite shore, the grounded hull, then the populated hold and first player step. | Confirmed retained technical landfall, Escape boundary and hold evidence. Latest human feedback on quake timing and early coast exposure belongs to [#2406](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406#issuecomment-7250789497). |
| Sky Orb cockpit Use → Nazca cutaways, Prism fire, crash and Map37/55/75. [Battle34 and Nazca](battle34-nazca-voyage.md) | Track scripted actors and composite ship across several map and palette changes. Check the decision to depart, important targets during the volley, first cabin draw and ordinary crash-site control. | Confirmed selected static. Retained chapter-segment observations cover staging and route; continuous native near-4K composition is Unknown. |
| Battle43 F543 → Map59/Map3 → castle invitation and council. [Granseal return](ending-granseal-return.md) | Camera follows the escape, then resets terrain for the time jump; city and council re-enter ordinary world ownership. Check first populated Map3 draw, choice/refusal and next movement. | Confirmed selected static and retained managed continuation. Wide native evacuation and narration composition remain Unknown. |
| Royal chamber bedside choice → picture and earlier-module credits. [Ending choice](ending-granseal-return.md#the-bedside-choice-and-picture) · [Credits](ending-credits-design.md) | Check field control on decline. On acceptance, check field and actor layer coverage during the picture and credits removal as the chamber zone resumes under black. | Retained named native and managed observations. Final-binary credits and natural all-campaign arrival remain **Unknown**. |
| Credits removal → Map20 castle finale. [Castle finale](ending-castle-finale.md#source-and-managed-behavior) · [Evidence boundary](../evidence/camera-composition-audit.md#ending-world-camera-between-special-screens) | The nonzero `PlayIntroOrEndCutscene` branch resumes field entity and camera services and loads the scene with a detached origin at (19,33). Review the first visible frame, cast staged at (63,63) and their entrances, the court and companions during walks and jumps, and the final handoff under black to `WitchEnd`. | **Confirmed** static and retained managed choreography and handoff. Native wide composition, including the first visible actor positions, remains **Unknown**. |
| `WitchEnd` farewell and jewels → Battle00 → Title. [Farewell](ending-witch-design.md#verified-remake-boundary) · [Bonus battle](battle00-terminal-design.md#connected-verification) | The farewell and jewels use dedicated screens. Check delivery and removal of those layers, then board camera ownership on Battle00 mount and entry input on return to Title. | **Confirmed** retained controlled native farewell projection and managed continuation. See the bonus battle owner for its connected route and Title handoff. |
| Admitted optional branches such as untimed Battle44, and deferred variants. [Campaign trace](../capability-status.md#campaign-feature-trace) · [Remaining risk](remaining-campaign-risk-baseline.md) | Untimed trial shares world-to-board and return families. Timed trial/records, unadmitted high-band repeat variants, raw Map44 displacement, later Map14 setup and unadmitted ending-era Map21 access require their own admission evidence before composition review. | Timed and unadmitted branches excluded. This review does not add chapter content. |

## Projection and ownership decisions

- **Opening fade cache.** `OpeningFadeView` records a detached stationary view while the display is
  settled black with a populated layout. During a same-map, same-area black fade-in on reset
  terrain, the cache can supply its previous origin even when logical A/B start at zero.
  Intro2 demonstrates the divergence and frame continuity at the reload. The analogous Intro3 prefix changes area and therefore bypasses the cache.
  Keep the accepted fallback for existing opening packages. Move the compose-before-reveal
  decision into the opening content and remove the cache only when its remaining consumers and
  supported previous-package launches are accounted for. The existing settled-black modulation
  across positive Map65 loads serves a separate first-draw requirement and retains its owner.
  [Opening camera](../../game/src/Exploration/ExplorationPresentation.Camera.cs) ·
  [Palette delivery](../../game/src/Exploration/ExplorationPresentation.Palette.cs)
- **Logical camera and palette.** `TargetSlot == null` selects direct logical planes wherever a
  bound view exists. An actor target keeps that projection when the map declares
  `ScenePalette`; other actor targets use the Godot field camera and legal clamping. The
  Map65 explicit-to-guard switch with unchanged first-frame A/B coordinates supplies an actual
  control for preserving the logical origin across target modes. Retained Map00 evidence
  exercises legal clamped input with no scene palette. The current resource test is a coupling
  point, with no accepted general change to all five campaign palette maps. Keep it for this
  slice. Consider moving the selection to an explicitly admitted camera policy only after a
  legal example needs the same script semantics with different palette resources. Define the
  first affected pair of projection and fallback paths before changing selection.
  [Camera logic](session-and-programs.md#source-bound-camera) ·
  [Retained Map00 evidence](../evidence/battle29-left-edge.md)
- **Source origin and viewport.** For a direct, non-autoscrolling plane in the sampled rooms,
  the output origin is the logical axis divided by 16 plus the source half-frame and the
  vertical 24-pixel framing offset, minus half the viewport divided by output scale. Layer,
  quake, parallax and bounds add their own rules. Derive the legal screen from the projected
  main plane. Opening has a fixed logical canvas that can scale to a larger physical client;
  connected gameplay may expose a wider logical view. Compare both sizes and their actual
  drawable bounds before treating a revealed packed edge as a content error.
  [Display composition](../godot/display-composition-contract.md) ·
  [Viewport implementation](../../game/src/Maps/WorldViewportLayout.cs)
- **Layout and actors.** Reset zeroes the working layout and block zero; ordinary current-map
  reload retains that work, while a positive scene load can install populated terrain. Blank
  layout alone does not hide the cast. A dormant actor parked outside ordinary framing can
  still have a valid physical slot. Review package-declared staging against the largest
  supported visible rectangle. Use the existing hide/retire operation when the actor should
  leave the active scene, preserving references and later reactivation as required. A legal
  crop sampling another packed room is a renderer source-bounds defect, as recorded for Map34
  and Battle29. [Field retirement](session-and-programs.md#field-entity-retirement) ·
  [Map20 evidence](../evidence/map20-exorcism-composition.md) ·
  [Map34 evidence](../evidence/map34-upper-edge.md)
- **Field and board handoff.** The field owns staging and waits through services; established
  board presentation owns the shared camera after mounting. Battle08/21 show why an explicit
  outcome origin must keep the correct coordinate space and source layout. A later legal
  counterexample should go to the transfer or projection owner. Verify visibility and next
  input independently of mere delivery of a battle-load or return completion.
  [Session handoff](session-and-programs.md#camera-nods-scenes-entity-retirement-and-connected-handoffs) ·
  [Presentation](../godot/presentation.md#staged-battle-return)
- **Voyage transition.** Keep the existing landmark dissolve, retained outgoing draw and
  finite cleanup. The authored chart and route carry the middle passage. The selected late
  campaign inherits the accepted voyage replacement and its two corrected landfall and
  pre-construction boundaries. Human feedback concerns a late quake viewed while tracking
  the departing ship and a too-early stationary east coast at near 4K. Preserve the feedback
  as two open observations with unknown report-build identity and source comparison. The
  voyage owner leads any further route, timing or map change. [Voyage owner](continuous-voyage-design.md#visible-handoff-and-player-input) ·
  [Reopened feedback](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406#issuecomment-7250789497)

## Implementation order

1. **Opening actor reveal.** Adopt the existing reload position before the first visible fade.
   This is a short opening-role change that removes the demonstrated need to reconstruct a
   prior camera for the revised sequence. The scene has no live campaign state.
2. **Target switches and visible staging elsewhere.** Triage through a speaker/landmark at an
   ordinary field or battle handoff and at two actual viewport sizes. Start with a legal visible
   mismatch. Prefer adjusting the map, actor staging or camera command. Use the known narrow
   room and packed-rear counterexamples to decide when existing projection semantics are wrong.
3. **Voyage and ending follow-up.** The Grans crossing already has a separate design review
   triggered by specific player feedback. Keep it with #2406. For Nazca and ending, sample
   an ordinary input handoff only if a safe framing or ownership gap is found; their
   current chapter admissions define the available starting states.

## First implementation slice

**Decision.** For Intro2, retain the actor-only reveal and use the current declared reload at
Map65 (7,2) before `FadeIn`. The observed prefix shows that this reload retains the blank working layout. Use the existing order
`reset → one black tick → reload at the staged pose → fade in → one tick → dialogue`.
The second cut and positive terrain load still occur under black at the current narrative
boundary. This keeps the actual projection derived from the newly staged view. If the probe
finds a different area, roof result, palette admission or camera target in the reordered
prefix, stop candidate promotion and check the difference at `MapTransfer.ReloadScene`.
The candidate needs a live pre-fade state and draw proof. Intro3 serves as a negative control
because its different reset area bypasses the cache. Moving its reload would change when Slade
first appears. A design decision about that beat belongs to separate content work.
[Observed seams](../evidence/camera-composition-audit.md#opening-actor-reveal-and-follow)

| Option | Consequence |
| --- | --- |
| Move the retained-layout reload ahead of the fade in the opening program | Chosen. Reuses existing typed operations and keeps a single authored pose for the reveal. Moving the operation under black avoids a timed pan from zero. The actor-only silhouette and the later terrain reveal keep their two beats. |
| Author a replacement black stage map or place a blank patch over the room | Can express a deliberate new set. It adds map/asset ownership and population/palette handoffs for a beat already supported by the current working layout. Revisit only if the visible aperture or actor placement needs a new set. |
| Generalize the cache or add an adapter transition parameter | Would duplicate knowledge of the outgoing pose to compensate for the current order. Existing reload and fade express the desired sequence. Retain the old cache where compatibility still needs it. |

**Entry and ownership.** `GameRoot.BeginOpening` binds the selected `opening` role through
`OpeningSequenceReader` and its four-act wrapper. `--opening-act 2` reuses that package
under a bounded start; normal boot still owns the cross-act tests. The offline
[scene producer](../../../src/sf2tool/remake_opening_scene.py) retains the source-order extraction.
Stage a modernized, closed candidate in the existing
[opening HD package producer](../../../src/sf2tool/remake_opening_hd.py), using the reviewed
selected HD role as read-only input. Prefer a local program-only composition step in that
producer which validates the exact Intro2 reset/fade/reload span and reuses the current map,
actor, audio, catalog and HD resources. Confirm that only the one program ordering changes
in the parsed world and that all unchanged package members match. Candidate preparation
requires a fresh ignored destination, no new assets and no campaign role rebuild.
[Preparation and selection](../content/asset-production-guide.md#7-validate-a-candidate-and-request-selection-cutover)

[#2841](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2841) owns the opening HD
producer, its reader-to-session test, the affected lifecycle and preparation contracts, and the
[private candidate evidence](../evidence/opening-camera-composition.md).
The `--stage-intro2-reveal` mode prepares the candidate over the selected closed HD role. Local
reader and native observations recorded the staged reveal and reached ordinary Title and Continue.
Independent relocation and readback gate the selection decision.
A later reviewed removal can own
`remake/game/src/Exploration/ExplorationPresentation.Camera.cs` and the call in
`remake/game/src/Exploration/ExplorationPresentation.cs`, with the corresponding camera
ownership paragraph in `remake/docs/application/session-and-programs.md`. Any selection and
projected metadata edit belongs to the publishing owner after candidate acceptance.
Record its exact files and check the resolver against the other three selected roles.
Output-only work stays in an owned, ignored run. No player save, installation or user session
needs to be changed.

**Acceptance before selection.**

1. Use a fresh ordinary `--entry` to see the Intro1 → Intro2 and Intro3 → Intro4 cuts and
   fresh input at Title; use individual acts for fast comparisons. In Original and HD,
   record Win32 client dimensions, logical viewport, DPI, intended visible subjects and
   dialogue/portrait rectangles. Cover an actual 1080p and a near-4K client plus one live
   resize on a visible wait. Pin the Intro2 staged origin through the first nonblack draw,
   actor-only wait and first populated draw. Compare layout counts, actor origin and clip,
   projection ownership, mounted resources and errors with the accepted run. The parked
   control slot and the future cast should stay outside the intended reveal. Explain any
   intended new cut in the content review.
2. Exercise natural completion and mapped Skip during one actor-only reveal and after the
   follow handoff. Confirm the opening audio and palette release, no pre-title slot writes,
   no live campaign mount, and a fresh Title gesture before Witch opens. Exercise held
   Accelerate once through the reordered prefix. Pause on focus loss with background
   playback off across one reveal or cut, then regain focus and show correct continuation
   without replay. The comparisons do not require old tick positions at each instruction.
3. With a disposable compatible field slot, finish the new opening or Skip, take ordinary
   Witch Continue and perform one legal movement. Use the same gameplay, Witch and display
   roles and the ordinary save reader. Opening state has no durable cursor. Check that the
   settled snapshot and its primary/backup bytes are unaffected before the next deliberate
   save. Adjacent installed or explicitly pinned packages retain their own role bindings.
4. Unwinding the cache is separately gated. Compare projection with the revised
   content and cache disabled in an isolated candidate. Cover the revised Intro2 prefix, the Intro3 area transition and
   ordinary four-act entry plus the normal/Skip title handoff. Any still-supported older
   opening role running the old order needs its fallback or an explicit compatibility
   decision before deletion. Stop if the changed projection reintroduces a visible jump
   or an early terrain flash. Keep the accepted build and role pair for rollback, or use
   the prior opening selection and matching metadata if the renderer still supports it.

**Minimum additional evidence.** Confirm closed windows, geometry and effective
`MapTransfer.ReloadScene` results immediately before the modified fade on the selected
prefix. A post-draw state read can distinguish true camera motion from an outgoing
frame still being projected. Current observations establish delivered geometry at sampled
draws. Record player judgment independently before calling the change visually accepted.
