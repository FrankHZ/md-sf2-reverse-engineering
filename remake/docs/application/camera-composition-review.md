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
| Startup, Intro2, Map65. [Opening lifecycle](opening-session-lifecycle.md#pre-title-opening-title-and-witch-entry) | Staged actors revealed on a reset layout, blank dialogue at 4202, second black cut to populated castle, later detached pan → guard follow → detached pan. Keep the speaker and storm actions in the intended view. | Confirmed cached baseline and live projection, including ordinary Intro1 → Intro2, near-4K resize, and Original Skip. [Native comparison](../evidence/opening-camera-cache-removal.md) |
| Startup, Intro3 and Intro4, Map42 and Map65. [Opening lifecycle](opening-session-lifecycle.md#pre-title-opening-title-and-witch-entry) | Intro3 opens on a reset layout for 4215, loads the jewel room, follows Slade and reloads for escape. Intro4 uses palette changes, named actor follows and detached pans. Validate the first populated draw after black and fresh input at Title. | Confirmed current Intro3 reset/reload and first populated draws. Retained full sequence and Intro3 → Intro4 first draw. Intro3 uses a separate reset area and reveals Slade after its later reload. |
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
| Credits removal → Map20 castle finale. [Castle finale](ending-castle-finale.md#selected-native-boundary) · [Native evidence](../evidence/ending-castle-camera-composition.md) | Detached origin (19,33) from credits removal through the first visible court, royal procession and companion jumps, then black return into `WitchEnd`. | **Confirmed** at 1920×1080 and 3456×1944 in the late-search baseline. The selected finale keeps the camera and legal clip and parks Peter until his fifth entrance to resolve the early F67 follower overlap. [Selected gameplay](campaign-ending-publication.md) · [Native staging evidence](../evidence/ending-castle-camera-composition.md#corrected-candidate-2849) The adjacent Piano-to-Castle replacement is resolved in the [finale music observation](../evidence/ending-castle-music.md#corrected-visit). |
| `WitchEnd` farewell and jewels → Battle00 → Title. [Farewell](ending-witch-design.md#verified-remake-boundary) · [Bonus battle](battle00-terminal-design.md#connected-verification) | The farewell and jewels use dedicated screens. Check delivery and removal of those layers, then board camera ownership on Battle00 mount and entry input on return to Title. | **Confirmed** retained controlled native farewell projection and managed continuation. See the bonus battle owner for its connected route and Title handoff. |
| Admitted optional branches such as untimed Battle44, and deferred variants. [Campaign trace](../capability-status.md#campaign-feature-trace) · [Remaining risk](remaining-campaign-risk-baseline.md) | Untimed trial shares world-to-board and return families. Timed trial/records, unadmitted high-band repeat variants, raw Map44 displacement, later Map14 setup and unadmitted ending-era Map21 access require their own admission evidence before composition review. | Timed and unadmitted branches excluded. This review does not add chapter content. |

## Projection and ownership decisions

- **Opening camera.** The selected program places the Intro2 camera before the actor-only fade.
  The renderer now projects both live logical planes through
  the later terrain load and the detached-to-follow switch. The existing settled-black modulation
  across positive Map65 loads serves a separate first-draw requirement and retains its owner.
  [Opening camera projection](../../game/src/Exploration/ExplorationPresentation.cs) ·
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

1. **Opening actor reveal.** The selected opening reloads before the first visible fade,
   and the renderer projects the live pose. [Native comparison](../evidence/opening-camera-cache-removal.md)
2. **Target switches and visible staging elsewhere.** Triage through a speaker/landmark at an
   ordinary field or battle handoff and at two actual viewport sizes. Start with a legal visible
   mismatch. Prefer adjusting the map, actor staging or camera command. Use the known narrow
   room and packed-rear counterexamples to decide when existing projection semantics are wrong.
3. **Voyage and ending follow-up.** The Grans crossing already has a separate design review
   triggered by specific player feedback. Keep it with #2406. For Nazca and the other
   ending scenes, sample an ordinary input handoff only if a safe framing or ownership gap
   is found. Their current chapter admissions define the available starting states. For the
   castle, the selected gameplay applies F67 staging within the existing finale program.
   [Castle staging](ending-castle-finale.md#peter-staging-candidate)

## First implementation slice

**Decision.** For Intro2, retain the actor-only reveal and use the current declared reload at
Map65 (7,2) before `FadeIn`. The observed prefix shows that this reload retains the blank working layout. Use the existing order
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

**Confirmed.** [#2843](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2843) publishes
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

Both selections close 12 Debug bindings and 285 Windows inputs, including all 13 opening
members. Both Windows input sets total 698,459,980 B. Gameplay, entry and display catalog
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
