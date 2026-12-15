# Map20 castle finale camera composition

[Issue #2847](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2847) ·
[Camera agreement](../application/camera-composition-review.md) ·
[Castle scene](../application/ending-castle-finale.md)

## Selected entry and bounds

**Confirmed, static.** The observed source base was
`f05d0621dc79cbf582962c2303555c72f2c6c644`, tree
`17ae8010346cf9861ecef738017637acb0d82b96`. The immutable selection resolves
`media/gameplay/campaign-ending-late-search-v1`,
`media/display-catalog/campaign-zh-cn-ending-late-search-v1`,
`media/opening/hd-staged-v1` and `media/entry/witch-v1`. The gameplay world is
105,534,898 bytes. Its Map20 (19,52) zone runs `map20-21f-zoneevent0`. Text 4014
and its choice precede the calls to `cs-endingkiss:0`, `playendingcredits:0` and
`playintroorendcutscene-end:0` at zone instructions 6–8. The wrapper activates entity
updates, requests Piano 17/C9 and calls `endcutscene:0`. It returns to the zone's
instruction 9 tail jump to `witchend:0`. The controlled entry uses the ordinary map
load at (19,53), then North and the default Yes. The separate reader exception for a
black special-screen start admits `EnterFarewell` at instruction zero.
[Selected roles](../content/metadata/selection.json) ·
[Campaign start reader](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleContentReader.cs) ·
[Original source owner](../../../docs/research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#finale-setup-and-entity-identities)

The 121-instruction castle program detaches, loads Map20 with origin (19,33), waits one
service, and installs the finale cast. This selects the inclusive (0,33)–(41,45) area.
The outgoing chamber uses (14,47)–(41,60). The scene load retains the old population
under black until the separate replacement. Raw A and B origins are both (7296,12672) in
1/16-source-pixel units. Both planes use 256/256 parallax, zero offsets and no autoscroll.
Map20 has no scene palette and its area selects foreground A as the main plane.
The missing target selects direct logical projection. Legal source bounds are
(0,792) with extent 1008×312 source pixels.
[Scene load](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationViewRunner.cs) ·
[Camera choice](../../game/src/Exploration/ExplorationPresentation.Camera.cs) ·
[Renderer](../../game/src/Exploration/ExplorationPresentation.cs) ·
[Viewport bounds](../../game/src/Maps/WorldViewportLayout.cs)

At scale 4 the submitted origin is (456,792) plus (120,108), plus the 24-pixel
vertical framing offset, less half the logical viewport in source pixels. Project
the declared area against that origin and intersect with the viewport to get the legal
screen. The table gives the predictions for full-size logical gameplay canvases.
Actor top-left uses the motion point minus eight source pixels in Y for the selected
24×24 frames. Their logical output size is 96×96.

| Gameplay viewport | Predicted A/B origin, source pixels | Predicted legal screen, (x,y,w,h) | Parked 24px actor top-left | Bowie or Elis at (25,35) |
| --- | --- | --- | --- | --- |
| 1920×1080 | (336,789) | (0,12,1920,1068) | (4704,2860) | (1056,172) |
| 3456×1944 | (144,681) | (0,444,3456,1248) | (5472,3292) | (1824,604) |

The castle begins with Astral (21,40), King (21,39) and Minister (22,38). Bowie,
Elis and five companions occupy (63,63). Instruction 11 reveals the court. Bowie
and Elis enter later at instruction 13 and 28, respectively, from (25,35).
Companions enter from (23,37) at instructions 74, 77, 80, 83 and 86. The awaited
court streams and both sets of companion jumps run without a camera request.
The second set overlaps the black fade at 119.
[Managed and original choreography](../application/ending-castle-finale.md#source-and-managed-behavior)

## Native composition and handoff

**Confirmed.** Two ordinary bedside Yes visits ran with native clients of 1920×1080 and
3456×1944, both at Windows DPI 216. Win32 client size matched the Godot gameplay viewport
in both visits, including at WitchEnd. At scale 4 both sizes matched the predicted origin
and clip. The larger frame exposes more of the declared scene and leaves exterior above
and below the legal terrain band. The populated samples drew B at the origin in the
prediction table, with 1,818 low and 162 high tile submissions at 1080p and 4,005 low
and 207 high at near 4K. The first terrain cells were (14,33) and (6,33), respectively.

At tick 9437, credits submitted its terminal black with display offset −7, staff cursor
222 and a fresh removal receipt with `attached=false`. The wrapper resumed under black
with closed windows. The first castle load drew the new detached origin while the renderer
still held the old chamber clip. At 1080p it produced no terrain draws. At near 4K it
submitted 420 low tiles starting at chamber cell (14,47), all under zero field modulation.
By the black population draw at tick 9438 the clip had switched to the castle area. Both
first positive draws used the populated castle clip and the new cast.

In the table, ticks and logical rectangle top-left coordinates are from joined submissions.
Instruction numbers refer to the selected castle program.

| Boundary | 1920×1080 | 3456×1944 |
| --- | --- | --- |
| First positive field draw, instruction 11 | Tick 9446, revision 18620, token 18619, modulation 0.0223. Minister (768,460), King (672,556), Astral (672,652). | Tick 9447, revision 18622, token 18620, modulation 0.0381. Minister (1536,892), King (1440,988), Astral (1440,1084). |
| Settled reveal and royal entrances | At tick 9486 the same court is visible and seven actors are parked outside the clip. Bowie and Elis later enter at (1056,172). | Same settled cast at tick 9486. Bowie and Elis enter at (1824,604). |
| Concurrent walks and court hop setup | Bowie's descent overlaps Elis's walk at 34. At 39 the court's three northward destinations are live. At 64 the pair has concurrent leftward destinations. | Same source motion and fixed camera at 34, 39 and 64. |
| Peter before his scripted entrance | At 25, tick 9957, Peter is already inside at (1424,268), moving on the follow link. At 39 and 64 Peter and Elis each submit the same 96×96 rectangle at (1248,556). | Same movement at 25, with Peter at (2192,700). The shared rectangle at 39 and 64 is (2016,988,96,96). |
| Companion entrances and jumps | Rohde, Chester, Luke and Jaha each enter at (864,364) in order. At 89 Peter uses this entrance with his follow link cleared. In both jump rounds his rectangle moves from y=460 to y=452 while all five have active upward movement. | Same entrance order at (1632,796). In both jump rounds Peter moves from y=892 to y=884 with the other four moving upward. |
| Last castle black and WitchEnd | At 119, tick 11506, revision 21239, token 21208, the castle submission reaches zero modulation. | At 119, tick 11507, revision 21241, token 21209, the castle submission reaches zero modulation. |

At each size, all visible actor rectangles in the 24 named positive castle samples fit
entirely within the submitted legal clip. All sampled actors still at (63,63) were outside
it. The visible rectangles span (672,172)–(1520,748) at 1080p and
(1440,604)–(2288,1180) at near 4K, using exclusive lower-right coordinates.
The companion jumps also have brief sprite-rectangle overlap, for example Jaha with
the Minister. This is distinct from world clipping and the earlier exact Peter/Elis overlap.

Both runs enter the `witchend:0` black `CastleHold` at tick 11517 with an empty caller
stack and no field input. The first `MountOld` submission at tick 11577 belongs to the
same session, with both bank offsets at −7 and a matching token/revision of 21375 and
21376, respectively. The field Up request is refused during credits, the castle and
the WitchEnd handoff. The two active allies and eight reserves, actor records, flags,
gold, item custody and the initialized egress map compare equal across the visit.
The body of the farewell, completion write and bonus battle are beyond the stop boundary.

**Confirmed, adjacent playback readback.** The logical story retains Piano from the
wrapper. With Dummy audio, the adapter playback readback changes from Ending to Castle on
the area change and remains Castle through the first WitchEnd draw, with no playback
error. **Inferred:** the map-area default in `SessionAudio.Observe` replaced the
scripted cue. Its area re-selection runs independently of the logical cue. Any
follow-up on delivery belongs to the field audio owner.
[Field audio consumer](../../game/src/Audio/SessionAudio.cs)

## Disposition

Keep the current castle camera, viewport and black handoff. Route the early Peter draw
to the finale content owner. **Confirmed:** with F67 set, scene allocation puts
Peter in physical slot 1 as Bowie's follower and reuses that slot for the declared ally
row. The follow service starts carrying him out of the parking position once Bowie
moves, and Peter is visible by instruction 25. At instruction 87 the existing entrance
stream clears his live follow link. The source allocates enabled followers before
fixed rows and preserves the reused row's position and script. The early draw follows
from the live actor motion inside an unchanged clip.
[Source allocation](../../../docs/research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#finale-setup-and-entity-identities) ·
[Scene allocation](../../src/Sf2.Remake.Application/Runtime/Exploration/SceneEntities.cs) ·
[Follower service](../../src/Sf2.Remake.Application/Runtime/Exploration/FollowerMotion.cs) ·
[Motion install](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs)

The smallest candidate if the intended staging is a single later entrance is to use
the existing motion install before the castle reveal to idle F67's already-parked
Peter. Keep his slot and party flag. Check that he enters at 86, the Peter/Elis
overlap at 39 and 64 disappears, and the five entrances and jumps still run in order.
The scene program and its reversible content preparation own that change. The common
follower allocator should continue mirroring the source. **Unknown:** original runtime
timing of this follower approach, natural campaign arrival with its inherited state,
other follower combinations, HD sprite composition and human judgment of the staging.
[Finale producer](../../../src/sf2tool/remake_ending_finale.py)

## Build identity, resources and exits

The clean locked Debug build used SDK 10.0.204 and succeeded with zero warnings and
errors. The PE MVID `c188d636-54c8-41df-aaec-661624a2be91` matched both wire-v2
handshakes. PE CodeView and portable PDB share GUID
`8677d930-de54-48f4-a6a2-3fd4bbdec914` and stamp `3150973641`. All 179 tracked
adapter source documents in the PDB matched their compiled checksums. PE SHA-256
`37d3d8fb15465e2a59cfe32e355364c2da0bff16f02bd2e959f06db23f58c3a3` and PDB SHA-256
`d9325d50d2c0832b2f5b63f437155d28550bb5834acd324256a7f809338f8fe8`.
Godot was `4.7.2.stable.mono.official.ed1daf0bf`, with its real compatibility renderer.
The headless import exited 0. The write guard on five tracked import descriptors rejected
the editor's safe saves and emitted parent-dialog errors. Tracked descriptors remained
byte-identical and the native launches mounted the resources. Generated sidecars were
retained under the task scratch.

| Native client | Owned root and matching hello PID | Wall time | Job peak | Orderly host exit and active Job count |
| --- | --- | --- | --- | --- |
| 1920×1080 | 29344 | 203.69 s | 2,078,777,344 B | 0 / 0 |
| 3456×1944 | 24020 | 204.53 s | 2,209,349,632 B | 0 / 0 |

Both stops were requested immediately after first WitchEnd draw and readback. The
process handles signaled before cleanup. Native stderr in both contained
`2 ObjectDB instances were leaked at exit`. The instances are **Unknown**.
The preliminary native visits stopped before Yes. PID 26876 failed the client
identity check because the Win32 reader was still on its calling desktop.
PID 32996 was admitted at 1920×1080 and reached the choice. Its driver then looked
for the wrong highlight flag. Reading the selected Yes marker and querying the
window on the owned desktop corrected both problems. These two stopped jobs
had root code 1 on reap, active count 0 and empty stderr.

The prior credits timing suggested roughly four minutes per connected visit,
including the castle. The reader scales with one selected world document, and
the native observer keeps only named submissions. The two successful visits each
kept 35 observations. Total checkout scratch, local caches and builds measured
267 MiB, and all four external run directories totaled about 11.4 MiB. The limits
were 750 MiB and 128 MiB, respectively. No media copies or screenshots were made.

## Reproduce the selected visit

Load the checkout's registered private-input configuration in the launch process.
Use the four roles in `remake/docs/content/metadata/selection.json` in place. Resolve
`world.json` using `sf2tool.remake_media_selection.debug_environment` and read Map20
`areas` and the programs above in a 2 GiB reader Job. Check `world.presentation.maps`
for Map20's visual binding. Reuse the registered installations. The
[locked Debug build](../development-and-verification.md#locked-net-workflow) restores
the actual adapter with `--locked-mode --disable-parallel -p:NuGetAudit=false`, then builds
Debug with `--no-restore --disable-build-servers`. Both SDK calls use
`-m:1 -nodeReuse:false -p:UseSharedCompilation=false`.
Set `MSBUILDDISABLENODEREUSE=1` and `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false` before
starting the SDK. Keep package caches, TEMP and build/import outputs worktree-local.
Use serial 2 GiB Jobs for SDK, reader and initial headless import commands. Match the PE
CodeView GUID and stamp to the portable PDB and check its tracked adapter source
checksums against the clean source checkout. Read the module MVID from the built PE.

Use an ignored format-1 `--campaign-field` declaration with a nonempty
`controlledBoundary` and the following `start` value.

```json
{
  "map": "map-20",
  "player": "entity-0",
  "position": {"x": 19, "y": 53},
  "facing": 1,
  "speed": 32,
  "flags": [0, 1, 2, 3, 4, 7, 8, 10, 11, 28, 32, 39, 67, 80, 89, 399, 543, 981, 982],
  "textSettings": {"messageSpeed": 2, "mouthControl": 0, "viewSpeed": 0}
}
```

This selects the accepted membership flags with the campaign reader's existing actor
initialization and ordinary map palette. It uses the initialized party's accounting
as the comparison baseline. Use format-1 settings with `language: zh-CN`,
`textMode: adjustable`, `graphicsMode: original` and `runInBackground: true`.
Use the [background development entry](../verification/debug-port.md#development-default)
with Dummy audio and the registered GUI executable. Supply a fresh `$run` outside Git,
a free loopback port, and the ignored `$bedside` and `$settings` paths.

```powershell
. ./local/private-inputs.ps1
python remake/tools/debug_dev.py --campaign-field $bedside --settings $settings `
    --resolution $size --port $port --run-dir $run `
    --selection remake/docs/content/metadata/selection.json
python remake/tools/debug_client.py $port hello 'observe host'
# After the mounted field accepts movement
python remake/tools/debug_client.py $port 'field up'
# After 4014's default Yes is visibly selected and the choice is ready
python remake/tools/debug_client.py $port 'story confirm'
```

For draw readback, wrap that launch using the existing
[`run_background`](../../tools/debug_desktop.py) suspended-root owner with a 4 GiB
Windows Job. Insert `--script <ignored observer.gd>` before the game arguments.
Use a scratch `SceneTree` script to load the ordinary `res://Main.tscn` and resolve
`ExplorationSessionView` after mount. At credits, connect `ResourceDrawObserved`. On
each named castle boundary in the callback read `ReadCaptureState(false, true)` and
require the draw to match the state revision and wait token. Read `ReadCapturePrefix`
for the active program and the instruction before sampling. Read the field's
`Modulate` with the draw to distinguish positive visibility from a black submission.
Retain the legal screen, plane records, actor rectangles, actor motion and error,
including the first positive modulation at 11–12, a settled reveal, procession waits
14/29/34/39/64, entrance waits 76/79/82/85/89, motion during both jump rounds and
settled black. The per-process host window and logical viewport come from separate
measurements. In the owning Win32 desktop, verify the Godot window handle belongs to
the `hello` PID and use per-monitor-v2 `GetClientRect` and `GetDpiForWindow`.

Use the natural background clock. Check movement refusal during credits, castle and
WitchEnd. Record the post-removal receipt, black hold with an empty script stack and
the first `endingWitch.draw` in `RenderingServer.frame_post_draw`. Keep the same
session and compare initial/final flags and party accounting directly. After the first
WitchEnd submission and final readback, stop through the observer's orderly
`SceneTree.Quit(0)`, retain its native process exit and require zero active processes
before releasing the Job. Retain named facts at the ordinary host clock and input boundaries.

## Corrected candidate (#2849)

**Confirmed, closed pair.** The candidate inserts the F67-clear branch and the idle
installation at `endcutscene:4–5`. The existing wrapper call still targets 0.
The branch resumes at 6. Original instructions from 4 onward move two places.
Local action-stream jumps retain their original action indices. After relocating
the candidate and removing the two inserted instructions in memory, the full world
compared equal across 77 maps, 1,968 programs and 44 encounters. All 258 other
files, including the paired catalog, compared byte for byte. Total size is
660,524,548 bytes. The independently written compact world grew by 173 bytes.
Reapplying to the staged world failed its unstaged span check before creating
an output directory.

**Confirmed, managed readback.** Both healthy bedside visits run the actual paired
reader and GameSession. With F67 set, Peter keeps slot 1 and the same ally alias.
The scene installs idle under black. With F67 clear, Peter runs the resident stream
in slot 5. Both visits keep Peter parked through the procession, run the ordered
entrances and both jump rounds, and reach the black `CastleHold`. With HP0 and F67
set, the fifth placement skips position and facing. The entrance action still
installs on slot 1 and services the move from the parking point. The visits retain
party records, flags and accounting.
[Candidate recipe](../application/ending-castle-finale.md#peter-staging-candidate) ·
[Engine cases](../../tests/Sf2.Remake.Engine.Tests/Ending/EndingFinaleTests.cs)

The first two runs of the healthy nodes failed with `ending-awaiting-delivery`.
`StagedPeterPausesTheLiveFollowerUntilTheFifthEntrance` and
`StagedFinaleLeavesResidentPeterOnHisInitialActionsWithFollowerFlagClear` first
asked for a wait the driver had already passed. After ordering the observations,
the jump check needed to sample live motion before yielding its presentation
receipt. Both nodes passed after the driver serviced the active jump wait with its
current token. The fallen and three guarded-position cases passed on the first run.

Use the [selected visit](#reproduce-the-selected-visit) with the relocated
candidate's world, main scenes, six opening inputs and paired catalog. Keep the
selected opening and entry roots. Under black, record the map load and population
at 2–3. Read the first positive court draw at 13–14. Check Peter at 27, 41 and 66,
then the five entrance waits at 78, 81, 84, 87 and 91. For the first jump,
record the installation at 111 and follow the actor draw through 112–114 as the
nod advances. For the second jump, sample the five upward rectangles and then
settled black at 121. Verify the handoff through the first `MountOld` submission
with the ordinary background clock.

**Confirmed, native visit.** The ordinary North and default Yes from the bedside
reached the kiss picture, all 222 staff entries and the detached castle. The
PID-owned Win32 client and Godot viewport both measured 3456×1944 at DPI 216.
At scale 4 the field origin was (144,681) and the legal screen was
(0,444,3456,1248). Credits delivered terminal black and their removal receipt
at tick 9435, with display offset −7 and `attached=false`.

| Candidate boundary | Joined native draw |
| --- | --- |
| Black population and first positive court | Population at tick 9436, then Astral, King and Minister at tick 9443. The parked Peter rectangle is (5472,3292,96,96), outside the legal screen. |
| Earlier follower approach and overlaps | At 27, 41 and 66 Peter is idle in slot 1 at (63,63), with the draw still outside the screen. At 41 and 66 Elis submits (2016,988,96,96). |
| Ordered entrances | Rohde, Chester, Luke, Jaha and Peter submit at (1632,796), 20 services apart. The fifth begins at 91, tick 11214, with Peter's guarded placement at (23,37). |
| Two jumps | All five have upward travel and rising rectangles at ticks 11346 and 11476, following installation at ticks 11344 and 11474. |
| Handoff | Field modulation reaches zero at tick 11504. Black `CastleHold` starts at 11515 with an empty stack. The first `MountOld` draw at 11575 matches revision and token 21375, with both bank offsets at −7. |

The debug port refused field movement during the roll, castle and `CastleHold`.
The initialized party records, membership lists, flags, gold, item custody and
egress map compared equal across the visit. The observer requested an orderly
`SceneTree.Quit(0)` after the first Witch draw. PID 33148 exited 0 in 199.82 s,
the 4 GiB Job peaked at 2,261,397,504 bytes and had zero active processes at reap.
Native stderr was empty. The rest of the farewell and Battle00 are outside this
observation boundary.

The registered Godot 4.7.2 compatibility host reported wire-v2 PID 33148 and
module `d23e282e-fd82-42a4-bec8-ef09e7f14380`. The clean locked Debug build
had zero warnings and errors. The PE and portable PDB match on CodeView GUID
`9b45d397-9678-4bac-b35f-2b57fa8341c4` and stamp 4084647208. All 179 tracked
adapter source checksums match the PDB. The PE SHA-256 is
`6e1a03bf131f65062ea472d5f6543824dfb713f0e4a4a3e2528ccc7e88333b45` and the
PDB SHA-256 is `58714255f3791d5fce4ffe87905d4ae7c4a1e0d1e6ece83d1e1dafb617f72b1d`.
Headless import completed with code 0. The write guard blocked safe saves of
five tracked descriptors while the generated imports still mounted in the host.
The candidate, worktree-local builds and scratch allocated 1,091,957,952 bytes.
External runs allocated 295,936 bytes. The observations retained named draws
without screenshots or frame recording.

Two preliminary drives stopped before confirming Yes. The window reader first
counted auxiliary windows beside the main client. The next drive checked the color
flag instead of the visible choice selection marker. Their roots had exit code 1
on controlled termination and zero survivors. The first complete visit reached
`MountOld` and exited 0 with the early draw corrected. It captured only the
installation at the first jump because its movement sampler stopped at instruction
111. It also emitted the existing two-instance ObjectDB exit warning. The repeated
candidate visit widened only that sampler and captured both rounds. The selected
baseline visits above were retained from their accepted record.
