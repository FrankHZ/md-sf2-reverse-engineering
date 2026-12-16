# Camera composition review

[Issue #2424](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2424) ·
[Selected content and observation record](../evidence/camera-composition-audit.md) ·
[Campaign feature trace](../capability-status.md#campaign-feature-trace)

## Agreement

**High rigor.** The opening role, campaign stages, persistence boundaries and shared renderer have
different owners. A change to a shared projection rule can affect several chapters even when the
reported scene is small. The closeout checks the current selection against the campaign trace, accepted repairs and two native returns to field input.
[Scope and exclusions](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3013)
keep voyage design with #2406 and exclude new content, full playthroughs and screenshots.
Human judgment of readability, pacing and comfort remains **Unknown** until checked.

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
| Startup, Intro2, Map65. [Opening lifecycle](opening-session-lifecycle.md#pre-title-opening-title-and-witch-entry) | Staged actors revealed on a reset layout, blank dialogue at 4202, second black cut to populated castle, later detached pan → guard follow → detached pan. Keep the speaker and storm actions in the intended view. | Confirmed historical cached baseline and selected cache-free projection, including ordinary Intro1 → Intro2, near-4K resize, and Original Skip. [Native comparison](../evidence/opening-camera-cache-removal.md) |
| Startup, Intro3 and Intro4, Map42 and Map65. [Opening lifecycle](opening-session-lifecycle.md#pre-title-opening-title-and-witch-entry) | Intro3 opens on a reset layout for 4215, loads the jewel room, follows Slade and reloads for escape. Intro4 uses palette changes, named actor follows and detached pans. Validate the first populated draw after black and fresh input at Title. | Confirmed Stage A Intro3 reset/reload and first populated draws. Retained full sequence and Intro3 → Intro4 first draw. Intro3 uses a separate reset area and reveals Slade after its later reload. |
| Title, Witch New Game/Continue, and menus. [Opening lifecycle](opening-session-lifecycle.md#current-lifecycle-and-state-authority) | Dedicated entry canvas. First field camera belongs to the mounted field or restored board, after the entry owner releases input. | World camera inapplicable to Title, Witch and standalone Settings. Earlier visits reached Title and the Witch menu. [Registered launches](../evidence/voyage-mod-journey.md#registered-launches) cover New Game, restore and composition mismatch. |
| Walk, Talk/Search, setup callbacks, and rooms. [Pre-voyage](pre-voyage-campaign.md) · [Optional locations](pre-voyage-optional-locations.md) · [Tristan caves](tristan-first-visit-and-caves.md) · [Late Galam evidence](../verification/field-programs.md#late-galam-guidance) | Ordinary clamped player follow, door/interior area and layer selection, with trigger scripts allowed to take and return the camera. Examine first destination draw, settled actor visibility and a legal step. Search and services normally leave camera authority with the world. | Confirmed static; retained map/room and save/restore observations at named starts. Unlisted setups and natural whole-route timing remain Unknown. |
| Automatic events, scripted interactions and special field rooms. [Map20 exorcism](../evidence/map20-exorcism-composition.md) · [Dark Caves](dark-caves-bedoe.md#dark-cave-aperture-projection) · [Creed consultation](creed-restoration.md#shrine-plane-reproduction) | Source-coordinate pans or actor follow, blank narration with retained offscreen actors, roof/copy/reload, an aperture or bounded packed rear. Confirm the first visible actor or tile and read/choice windows. E.g. at Map20 text 2212 the narration needs black and no visible retained cast. | Confirmed static; retained native Map20, Dark Caves and Map34 seams. Map34 source-row fix is accepted. |
| Battle approach through ordinary movement/zone/choice; then board input. [Session and programs](session-and-programs.md#bound-before-battle-scene-and-windows) · [Campaign trace](../capability-status.md#campaign-feature-trace) | Field-staged actors and camera before load; scripted board camera, focus or inspection after mount. Check first board draw, action availability and supported fast entry separately from story skip. | Confirmed static from map hooks and encounter links; retained chapter samples, including Battle29. [Region camera and speaker fallback](../evidence/engine-script-boundary-review.md#p2--a-region-program-can-re-enable-fallback-labels-for-live-sprites) keeps one representation of a requested subject. Tactical close-up owns a separate canvas and has no field camera. |
| Victory, defeat and paid escape through field return. [Battle08](battle08-new-granseal.md#acceptance-evidence) · [Battle21](battle21-devils-tail.md) · [Staged return](../godot/presentation.md#staged-battle-return) | A board-relative or declared map-space origin can be correct. Map74/Map47, the Mitula branch and other later chapter returns use their owning scene bounds; establish first return draw, player follow and next input with receipt/state changes applied once. | Confirmed static, retained native and managed examples. Accepted Battle08/21 coordinate distinction and Map00/Battle29 source-coverage fix are controls. [Battle42](battle42-galam.md#return-reveal-and-script-fades) distinguishes the executed return reveal from a script fade. |
| Raft, Kraken and Caravan. [First raft](polca-first-raft.md) · [Kraken/Hassan](kraken-hassan.md) · [Caravan travel](caravan-travel.md) | Board/unboard, park nontravel actors, follow the moving owner, transition between water/land and board. Check actual controlled actor and first step after dismount or return. | Confirmed static with bounded retained route evidence; broader vehicle services outside the admitted sample. |
| Captain at Map44 (11,14) Left, **default**. [Route comparison](../evidence/voyage-mod-journey.md#what-the-session-did) | No/Back return to the dock. Yes calls `cs-54578`, stages Map66 and posts Map73. Ship 132 and scrolling scenery share the sea shot in `cs-503a6`. `cs-50426` loads Map14. | Retained ordinary and [mapped HD](../evidence/voyage-mod-journey.md#route-and-landing-evidence) visits. Fixed sampled camera with moving rear, no landmark dissolve. The hold restores control at (40,8), then Down to (40,9). |
| Same captain, **only with** `--mod continuous-voyage@1`. [Continuous voyage](continuous-voyage-design.md) | Yes calls `grans-to-parmecia`. Follow ship 132 across `voyage-sea`, dissolve at dock, landfall and hold. Skip Map73 and rejoin the hold program. | Retained [paired route evidence](../evidence/voyage-mod-journey.md#ordinary-input-and-handoff) and historical continuous-only sample. Same playable hold. Quake timing and early coast exposure stay with #2406. |
| Sky Orb cockpit Use → first Map59, Prism fire, crash and Map37/55/75. [Nazca](battle34-nazca-voyage.md#ship-crash-and-return-to-the-alternate-map37-setup) | Follow the composite ship into the Map75 impact. The posted Map37 visit runs the F999 crew setup, reloads at (6,6), brings Peter to Bowie and releases the detached view. | [Earlier connected route](../evidence/mid-late-showcase-e2e.md#nazca) plus [current two-size cabin check](../evidence/camera-composition-audit.md#nazca-cabin). Both actors remain in frame across the cut to walking. Exterior impact framing remains Unknown. |
| Map66 or open Map50 approach → Map63. [Magic Tunnel](magic-tunnel-access.md) | Field follow across bridge changes and Claude interaction. Pipe zones (8,7) and (10,21) take the party to scene-only Map64 under white. The camera detaches and the rear scrolls in either direction. Return to Map63, follow slot 0, then separate the followers on the next step. | [#2934 native 1080p wrap and return](../evidence/magic-tunnel-scene-return.md#wrapped-rear-submissions) and [both compositions](../evidence/voyage-mod-journey.md#tunnel-payment-and-restart). Wide pipe playback and exact arrival facing remain Unknown. Battle00 uses separate admission. |
| Battle43 F543 → Map59/Map3 → castle invitation and council. [Granseal return](ending-granseal-return.md) | Track Bowie carrying Elis, then detach under black and reset the terrain for 3908–3909. Check retained actors before the populated town, then the first step. | [Extra effect during narration](../evidence/camera-composition-audit.md#evacuation-and-granseal) and [managed tower party](ending-granseal-return.md#one-party-from-the-tower-through-credits). [Council visit](../evidence/mid-late-showcase-e2e.md#council) covers decline, acceptance and walking. |
| Royal chamber bedside choice → picture and earlier-module credits. [Ending choice](ending-granseal-return.md#the-bedside-choice-and-picture) · [Credits](ending-credits-design.md) | Check field control on decline. On acceptance, check field and actor layer coverage during the picture and credits removal as the chamber zone resumes under black. | Retained named native and managed observations. Final-binary credits and natural all-campaign arrival remain **Unknown**. |
| Credits removal → Map20 castle finale. [Castle finale](ending-castle-finale.md#selected-native-boundary) · [Native evidence](../evidence/ending-castle-camera-composition.md) | Detached origin (19,33) from credits removal through the first visible court, royal procession and companion jumps, then black return into `WitchEnd`. | **Confirmed** at 1920×1080 and 3456×1944 in the late-search baseline. The selected finale keeps the camera and legal clip and parks Peter until his fifth entrance to resolve the early F67 follower overlap. [Selected gameplay](campaign-ending-publication.md) · [Native staging evidence](../evidence/ending-castle-camera-composition.md#corrected-candidate-2849) The adjacent Piano-to-Castle replacement is resolved in the [finale music observation](../evidence/ending-castle-music.md#corrected-visit). |
| `WitchEnd` farewell and jewels → Battle00 → Title. [Farewell](ending-witch-design.md#verified-remake-boundary) · [Bonus battle](battle00-terminal-design.md#connected-verification) | The farewell and jewels use dedicated screens. Check delivery and removal of those layers, then board camera ownership on Battle00 mount and entry input on return to Title. | **Confirmed** retained controlled native farewell projection and managed continuation. See the bonus battle owner for its connected route and Title handoff. |
| Admitted optional branches such as untimed Battle44, and deferred variants. [Campaign trace](../capability-status.md#campaign-feature-trace) · [Remaining risk](remaining-campaign-risk-baseline.md) | Untimed trial shares world-to-board and return families. Timed trial/records, unadmitted high-band repeat variants, raw Map44 displacement, later Map14 setup and unadmitted ending-era Map21 access require their own admission evidence before composition review. | Timed and unadmitted branches excluded. This review does not add chapter content. |

## Projection and ownership decisions

- **Opening camera.** The selected program places the Intro2 camera before the actor-only fade.
  The renderer no longer caches `OpeningFadeView`. Both live logical planes remain authoritative
  through the later terrain load and the detached-to-follow switch. The existing settled-black modulation
  across positive Map65 loads serves a separate first-draw requirement and retains its owner.
  [Opening camera projection](../../game/src/Exploration/ExplorationPresentation.cs) ·
  [Palette delivery](../../game/src/Exploration/ExplorationPresentation.Palette.cs)
- **Logical camera and palette.** `TargetSlot == null` selects direct logical planes wherever a
  bound view exists. An actor target keeps that projection when the map declares
  `ScenePalette`; other actor targets use the Godot field camera and legal clamping. The
  Map65 explicit-to-guard switch with unchanged first-frame A/B coordinates supplies an actual
  control for preserving the logical origin across target modes. Retained Map00 evidence
  exercises legal clamped input with no scene palette. Keep this rule for the five
  campaign palette maps. Revisit the coupling only when a legal example needs the same
  script semantics with different palette resources. Define the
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
- **Voyage transition.** Keep the outgoing draw only for authored landmark transitions.
  The [registered selection](campaign-ending-publication.md#resolved-content) restores the
  original route by default. The [Mod](continuous-voyage-design.md#visible-handoff-and-player-input)
  owns its chart and timing. Leave the late quake and early stationary east coast with
  [#2406](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406#issuecomment-7250789497).
  Neither the historical report build nor player approval of those beats is established.

## Closeout decision

**Keep #2424 open for one repair.** The [two controlled returns](../evidence/camera-composition-audit.md#field-returns-on-the-selected-build)
both restored movement. At the time jump, however, a previously removed effect reappeared
over the blank stage at 3908 and 3909. Its full rectangle clears the near-4K dialogue panel.
The clean target switch on Map59 and the corresponding Map65 control provide no reason
to change `ScenePalette` selection. The failure follows retained sprite state across maps.

Repair [ExplorationPresentation](../../game/src/Exploration/ExplorationPresentation.cs).
Keep the sprite hidden after mosaic-out while the same actor and sprite request survive
a scenery-only load. Allow a new sprite or effect request to restore it. Check slot reuse
before dropping map identity from any key. Parking 128 in the ending script would mask
the lost state for one caller. Changing framing would leave the same draw in the scene.

For acceptance, repeat the [F543 initializer](../evidence/camera-composition-audit.md#evacuation-and-granseal)
through the first south step. Require both mosaic entrances and removals, no 178 draw
during the Map3 reveal or at either text wait, retained Woman 136 for 3909,
and the fresh population with slot 0 taking input. Check a replacement in the same slot
can still draw. Compare both sizes at the same waits. Preserve the working Nazca handoff and the selected opening and castle
repairs. No further blocker surfaced in the reviewed groups. #2406 remains separate.

## First implementation slice

**Implemented.** Intro2 reloads Map65 at (7,2) before `FadeIn` and retains the blank
working layout for the actor-only reveal. The program runs
`reset → one black tick → reload at the staged pose → fade in → one tick → dialogue`.
The second cut and positive terrain load still occur under black at the current narrative
boundary. The native comparison checks the pre-fade pose, area, roof, palette and draw.
Intro3 serves as a control because its different reset area bypassed the historical cache.
Its reload remains after the fade, which determines when Slade enters the visible clip.
[Native comparison](../evidence/opening-camera-cache-removal.md)

| Option | Consequence |
| --- | --- |
| Move the retained-layout reload ahead of the fade in the opening program | Chosen. Reuses existing typed operations and keeps a single authored pose for the reveal. Moving the operation under black avoids a timed pan from zero. The actor-only silhouette and the later terrain reveal keep their two beats. |
| Author a replacement black stage map or place a blank patch over the room | Can express a deliberate new set. It adds map/asset ownership and population/palette handoffs for a beat already supported by the current working layout. Revisit only if the visible aperture or actor placement needs a new set. |
| Generalize the cache or add an adapter transition parameter | Would duplicate knowledge of the outgoing pose to compensate for the current order. Existing reload and fade express the desired sequence. Historical source-order playback uses a version-paired renderer. |

**Entry and ownership.** `GameRoot.BeginOpening` binds the selected `opening` role through
`OpeningSequenceReader` and its four-act wrapper. `--opening-act 2` scopes that same package to
Intro2. The [scene producer](../../../src/sf2tool/remake_opening_scene.py) retains the source-order
extraction. The [program-only HD step](../content/asset-production-guide.md#program-only-opening-preparation)
takes the retained closed source-order role and validates the exact reset/fade/reload span before
moving the two instructions. It reuses the map, actor, audio, catalog and HD resources.

## Selected opening publication

**Confirmed at publication.** [#2843](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2843) publishes
the [accepted #2841 candidate](../evidence/opening-camera-composition.md) as the immutable
`media/opening/hd-staged-v1` role. The four-role selection supplies this revision to subsequent
ordinary launches and new Windows deliveries. Running sessions, installed deliveries and explicit
pins keep their own bindings.

The configured `media` entrance resolves to the registered real media directory. The new real
revision contains all 13 candidate members, 27,249,369 B, under its `opening/` subtree. Each
member was compared directly with the retained candidate. The 7,162,097 B `world.json` has
its own file identity. The other 12 members share their identities with the byte-equal
`hd-v1` canonical files. No new member shares the retained candidate's identity. The
predecessor and candidate kept their file identities, lengths and modification times. Reversing
the instruction swap restores equality with the entire parsed source-order world.

At publication both selections closed 12 Debug bindings and 285 Windows inputs, including all 13 opening
members. Both Windows input sets totaled 698,459,980 B. Gameplay, entry and display catalog
resolved to the same files in both selections. Private regeneration and the public metadata
check passed. The role-relative table has 3,218 data rows and compares byte for byte with
the predecessor table. [Selection](../content/metadata/selection.json) ·
[Media table](../content/metadata/current-media.tsv)

The production `OpeningSequenceReader` admitted the ordinary four-act wrapper in both
canonical packages. Intro2 has fade at 9 and reload at 10 in `hd-v1`, and reload at 9
and fade at 10 in `hd-staged-v1`. Each canonical opening catalog admitted 81 texts and 2
names with zero diagnostics. `OpeningCompositionTests` passed 1/1 with zero skips using
the staged canonical manifest. Both reader runs and the test exited 0 with clean 2 GiB Job
teardown. The original producer output was absent. During all three runs, actual read attempts
against the retained candidate's manifest, world and opening catalog failed with Windows
sharing violation 32 while the files existed.

The [candidate's native observations](../evidence/opening-camera-composition.md#native-geometry-and-renderer-resources)
cover the byte-identical selected package on the publication renderer. The
[cache-removal comparison](../evidence/opening-camera-cache-removal.md) verifies the current
renderer at the reveal and Title handoff. Player judgment of readability, pacing and comfort
remains **Unknown**.

### Reproduce the canonical checks

For the original publication counts use the [publication revision](https://github.com/FrankHZ/md-sf2-reverse-engineering/commit/cbe920af7824ffe195d938f3207ea1c2bf41a1b6)
and its SDK. For [current opening recovery](../content/asset-pipeline-workflow.md#isolated-opening-reconstruction)
use current sources and companion roles. In either case follow the
[controlled launch](../development-and-verification.md#locked-net-workflow) from the checkout
root with fresh task scratch before running the tools. Resolve the junction to the
registered real media directory before comparing inputs. Use `hd-v1/opening` and `hd-staged-v1/opening` under the real
canonical opening directory as the predecessor and successor. Compare exact relative file sets,
stream bytes with Python `filecmp.cmp(..., shallow=False)`, and verify identity with
`Path.samefile`. Verify the 12 inherited members against the predecessor and the entire
successor against the candidate while retained. A present but incomplete candidate or canonical
revision stops verification. An absent candidate requires a recorded main-gate release. After
authorized release, report the unavailable candidate comparison and sharing witness separately
and continue canonical admission. The [pinned producer recipe](../content/asset-production-guide.md#program-only-opening-preparation)
covers deterministic recovery from the predecessor if needed.

Generate the rollback selection with
`git show d279c7d7f147186df2fa9601b6dbcadfe8045904:remake/docs/content/metadata/selection.json`
into scratch. For either selection, compare `debug_environment` and
`inputs(**package_arguments(...))` from the [selection resolver](../../../src/sf2tool/remake_media_selection.py)
and [Windows resolver](../../../src/sf2tool/remake_windows_package.py). Resolve each binding
strictly under its single declared role and check it is a nonempty file. Require identical
binding keys and the counts above. Only opening source paths move to the successor revision. Run
`uv run --locked python -m sf2tool.remake_media_metadata --write --table <scratch-tsv>`
and compare the regenerated bytes with the tracked table. Run the same module without
`--write` against the tracked table and again with `--public-check`. Pass
`--selection <rollback-selection>` to repeat these checks for the predecessor.

Use the [locked SDK setup and bounded Job launcher](campaign-ending-publication.md#reproducing-the-readback)
with the checkout settings and scratch-local environment, NuGet caches and test artifacts.
From `remake/`, restore the test project in locked mode and compile only its Release output.

~~~powershell
$tests = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
$build = "$task/build"
$msbuild = @('-m:1', '-nr:false', '-p:UseSharedCompilation=false')
& $python "$task/job.py" restore $tests --locked-mode --artifacts-path $build @msbuild
& $python "$task/job.py" build $tests --no-restore -c Release --artifacts-path $build @msbuild
~~~

For isolated recovery of the opening alone, build only
`src/Sf2.Remake.Content/Sf2.Remake.Content.csproj` in place of the test project above.
For the ordinary wrapper readback, use a scratch console with implicit usings and
nullable enabled. Match `remake/Directory.Build.props` in both the project and the empty
lock group (`net10.0` now, `net8.0` at publication). Reference
`Sf2.Remake.Domain.dll`, `Sf2.Remake.Application.dll` and `Sf2.Remake.Content.dll`
from `$build/bin/Sf2.Remake.Content/release`. It has no NuGet package dependencies.
Restore in locked mode with `{"version":2,"dependencies":{"net10.0":{}}}` as the current
project's `packages.lock.json`, then compile with `--no-restore` inside the same Job
limit. In each canonical run, use the absolute manifest and a `source-order` or `staged`
argument, respectively.

~~~csharp
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;

var prepared = OpeningSequenceReader.Read(args[1]);
if (prepared.Outcome is not SessionStarted started || started.Result.Failure is not null)
    throw new InvalidOperationException("Opening admission failed.");
var definition = started.Session.Definition;
var field = definition.Exploration!;
var map = started.Session.Current.Exploration!.Map;
var entry = field.Maps[map].OnLoad;
if (entry != new ProgramLocation("opening-sequence", 0) ||
    field.Programs[entry.Value.Program].Instructions is not
        [PresentCue { Kind: PresentationCueKind.Sound },
         CallProgram first, CallProgram second, CallProgram third, CallProgram fourth,
         CloseText, EndScene] ||
    !new[] { first, second, third, fourth }.Select(call => call.Target).SequenceEqual(
        Enumerable.Range(1, 4).Select(act => new ProgramLocation($"introcutscene{act}", 0))))
    throw new InvalidOperationException("Unexpected ordinary wrapper.");

var (reload, fade) = args[0] switch
{
    "source-order" => (10, 9),
    "staged" => (9, 10),
    _ => throw new ArgumentException("Expected source-order or staged.")
};
var program = field.Programs[second.Target.Program].Instructions;
if (program[reload] is not ReloadSceneMap { ResetLayout: false, Camera: { X: 7, Y: 2 } } ||
    program[fade] is not PresentCue { Kind: PresentationCueKind.FadeIn })
    throw new InvalidOperationException("Unexpected Intro2 instruction order.");

var expectedCatalog = Path.Combine(Path.GetDirectoryName(args[1])!, "world.zh-CN.json");
if (Path.GetFullPath(prepared.Catalog) != expectedCatalog)
    throw new InvalidOperationException("Reader bound a different catalog.");
var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(prepared.Catalog), definition);
if (catalog.Error is not null ||
    catalog.Catalog is not { Locale: "zh-CN", MessageCount: 81, NameCount: 2 } accepted ||
    accepted.Diagnostics.Count != 0)
    throw new InvalidOperationException("Opening catalog admission failed.");
~~~

For first acceptance, resolve the retained candidate and original worker output from their
local custody records. Verify that the original output is absent. Use the
[exclusive read loop](campaign-ending-publication.md#reproducing-the-readback) with the
candidate's `opening.json`, `world.json` and `world.zh-CN.json`. Require error 32
from an attempted read of each file. With all three `FileShare.None` handles held, run the
scratch reader DLL in its 2 GiB Job once per canonical manifest. Still holding the handles,
run the staged test against the absolute canonical `hd-staged-v1/opening/opening.json`
as `$stagedManifest`. Release the handles in `finally`. Expect one pass and zero skips.

~~~powershell
$env:SF2_STAGED_OPENING_CONTENT = $stagedManifest
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
& $python "$task/job.py" test $tests --no-restore --no-build -c Release `
    --artifacts-path $build @msbuild --results-directory "$task/results" `
    --logger 'trx;LogFileName=opening-composition.trx' --filter 'FullyQualifiedName~OpeningCompositionTests'
~~~

### Opening rollback and cache comparison

Current source builds pair the renderer with the selected `hd-staged-v1` order. The canonical
`hd-v1` remains the source-order producer input and historical rollback role. To restore the
prior renderer, use accepted commit `cbe920af7824ffe195d938f3207ea1c2bf41a1b6` with its tracked
staged selection. To restore the historical source-order composition at that commit, change only
the opening role to `hd-v1` and regenerate the media table with the intended companion roles.
For a full historical selection rollback, use the corresponding renderer, selection and table.
Repeat Debug and Windows resolution, the private and public metadata checks and the source-order
wrapper and catalog readback. Installed deliveries and pinned checkouts retain their pairings.

The [cache-removal comparison](../evidence/opening-camera-cache-removal.md) covers the staged
Intro2 prefix and follow switch, the distinct Intro3 area, ordinary four-act entry and natural
and skipped Title handoffs. The historical composition guarantee applies to the paired
pre-removal renderer and source-order selection.
