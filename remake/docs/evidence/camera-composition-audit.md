# Camera composition audit

[Design decision, coverage and first slice](../application/camera-composition-review.md) ·
[Issue #2424](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2424)

## Selected role inventory

**Confirmed, static** at `11fa514c883c411ce8617c6f0dd8b8697622be7a`, tree
`e99d06a93d36448bb7812c960f6e13714441f49e`. Resolve the [selection](../content/metadata/selection.json)
with [debug_identity.reader_environment](../../tools/debug_identity.py) after worktree setup.
Use the [same graph walk](#stage-a-inventory) and compare parsed rows by ID with the
registered Stage A world. Compare visual rows by map. Read in place in a 2 GiB Job.

- The 7,162,097 B `hd-staged-v1` world still has two maps and seven programs.
  Intro2 instructions 9/10 now reload before fading. Intro3 still fades before reloading.
  [Cache removal](opening-camera-cache-removal.md) owns the ordinary-entry, resize and Skip comparison.
  `witch-v1` has no presentation maps. `campaign-zh-cn-ending-tunnel-v1` supplies display text.
- `campaign-ending-tunnel-original-v1` (105,533,749 B world) has 77 map definitions,
  77 visual rows, 44 encounters and 1,993 programs with 30,371 instructions.
  Events/on-load/setups/battle/battles/search yield 535/76/608/41/23/14 unique references
  respectively. Their union of 1,015 roots reaches 1,871 bodies over 1,204 distinct edges.
  Encounter records again contributed no matching references. Admission is checked separately.
- Map64 was added and `voyage-sea` left the base. Map50/63/66 definitions changed.
  Map64 adds the only new visual binding. All common visual rows compare equal, including
  scene palettes on 54/55/59/66/76. The 26 added programs belong to the tunnel.
  `endcutscene` changes [Peter's staging](ending-castle-camera-composition.md#corrected-candidate-2849).
  `map44-1fb-entityevent7` and `ms-map73-initfunction` change the crossing.
  `grans-to-parmecia` is absent from the base. The [#3002 registered launch](voyage-mod-journey.md#registered-launches)
  and [route comparison](voyage-mod-journey.md#route-and-landing-evidence) separate empty and
  explicit Mod lists. The [#2942 tunnel publication](../application/campaign-ending-publication.md#tunnel-predecessor)
  precedes the default change. Neither Nazca nor the evacuation required a program substitution.

## Field returns on the selected build

Use the same source and roles above, no Mod or overrides. The
[locked Debug workflow](../development-and-verification.md#locked-net-workflow) ran in an
isolated Git archive of the tracked remake game, source and build inputs with SDK 10.0.405.
Locked restore, single-node build without reuse or shared compilation, and headless import
exited 0. Import log had no error or warning. Build console diagnostics were unavailable.
Use [debug_dev.py](../../tools/debug_dev.py) with `--campaign-field`, `--settings`,
`--resolution 3456x1944`, a fresh port and a separate disposable profile per launch.
Both used zh-CN, instant text, Original graphics, Dummy audio and the unshown desktop.
Launch the registered Godot 4.7.2 Mono GUI executable in a 4 GiB Job from suspension.
Check [v2 identity](../verification/debug-port.md#verify-the-operating-connection) before input.
The verified launch and PID matched each root and the PE MVID was
`8af305b5-d083-4d10-94cc-8f5bcd521ddb`. CodeView and portable PDB matched at
`c242f3f8-ed32-4aad-a5cd-f2e46521e6b9`, stamp 3531593454.

Prepare format 1 with a controlled boundary and the [field helper](../../tools/mid_late_showcase_routes.py).
Add `textSettings` (messageSpeed 2, mouthControl 0, viewSpeed 0). Party lists below are
joined and active unless noted. The controlled reader initializes stats, packs and display.
These starts test the initializer and its outgoing handoff. They do not reproduce a preceding
warp's black state, the incoming inventory or natural battle results.

In a temporary SceneTree script load the ordinary Main scene, attach to
`ExplorationSessionView.ResourceDrawObserved` on node addition and read
[`ReadCaptureState(false,false)`](../../game/src/Exploration/ExplorationSessionView.Observation.cs).
Keep compact samples on wait changes and at held inputs. Require matching map, revision,
tick and token with `cameraProjection`. Use the drawn main plane, legal screen, visible
actors, brightness and panel. Check the owned HWND on its own desktop with per-monitor-v2
`GetClientRect` and `GetDpiForWindow`. Resize to 1920×1080 on the named waits and at
control, then restore the larger window. Both physical clients matched the gameplay
viewport at DPI 216 with 4× world scale. Send ordinary `story confirm` on text waits.

Rectangles below use viewport pixels (x,y,width,height). Actor positions give the top left
of a 96×96 submission. For the bottom panel the observed UI rectangle (240,744,1440,304)
maps via [PresentationCanvas](../../game/src/UI/PresentationCanvas.cs) to
(432,1339.2,2592,547.2) at 1.8×. The second visit also read the transformed panel directly.
Check full subject containment and panel intersection separately. Neither proves final pixels,
subjective comfort or the exact first scanout.

### Nazca cabin

**Confirmed.** PID 32232. Start Map37 (8,12) Down with `NAZCA` and `CRASH` from the
helper, F256 clear. [Earlier Orb route](mid-late-showcase-e2e.md#nazca) owns approach,
crash and cold resume. [Source](../../../docs/research/chapters/moun-nazca-grans/post-crash-ship-and-nazca-overworld-return.md#first-post-crash-scene-and-return-to-event-waiting)
and [chapter](../application/battle34-nazca-voyage.md#post-crash-ship-and-nazca-overworld-return)
place the reload at (6,6) and follow on initializer return. The controlled mount submitted
bright terrain before its own fade. Draws 5/6 crossed zero to positive brightness at
unchanged A origin (−168,33). Peter spoke 3359–3363. The two dialogue resize pairs held
tokens 68 and 879. Both actors fit the clip and cleared the panel at both sizes.

| State | 3456×1944 | 1920×1080 |
| --- | --- | --- |
| Detached 3359 → 3363 | Draws 6623 → 7161. Clip (672,0,2784,1788). Bowie (1440,988), Peter (1920,988) → (1632,988). | 6712 → 7239. Full clip. Bowie (672,556), Peter (1152,556) → (864,556). |
| Input, slot 0 | 7317. Clip (192,12,3072,1920). Bowie (960,1132), Peter (1152,1132). | 7459. Full clip. Bowie (768,412), Peter (960,412). |
| Right, input again | 7565. Bowie (1056,1132), A (−48,−3). | 7657. Bowie (816,412), A (12,177). |

The near-4K cut shifts both actors by (−480,+144) after the dialogue closes. The whole
32×20 room now fits and centers. Both stay two cells apart until the step. Invert the
[actor projection](../../game/src/Exploration/ExplorationPresentation.cs) as
`(origin + topLeft / 4 + (0,8)) / 24`. Both sizes give (8,12) → (9,12).
**Inferred.** This is a distinct shot for handing control to Bowie. The evidence supports
keeping the cut. The 1080p control sample follows a resize, so it cannot measure the
instantaneous 1080p cut.

### Evacuation and Granseal

**Confirmed failure.** PID 9808. Start Map59 (12,11) Up with members
0,1,2,3,4,7,8,20,22,25,26,27 and extra flags 28,29,80,384,385,399,491–493,
541–543,902–904,910,930,999. F443 and F640 are clear. The F543 initializer calls
`cs-615e6`. Advance 3760–3909 with ordinary confirms. This exercises the two actual
mosaic removals before the time jump. Starting directly at the narration loses that history.
[Inherited party and admission](../application/ending-granseal-return.md#one-party-from-the-tower-through-credits)
· [Source sequence](../../../docs/research/chapters/final-confrontations-ending/zeon-aftermath-and-granseal-return.md)

- **Evacuation.** At 3907 (token 35840) Bowie carrying Elis, Astral and Peter drew at
  (1824,976), (1728,976), (1824,880) within (480,144,2592,1800) on draw 53659.
  At 1080p draw 53773 they drew at (1056,544), (960,544), (1056,448) in the full clip.
  All three cleared the bottom panel. Across detached → slot 0 on Map59 (53886 → 53889)
  B stayed (−120,−39) after subtracting quake −3 then +3. The carrying sprite 174 stayed
  at (1824,988) after the same correction. It moved south with both companions still
  in view at the fade (54142). The target switch on this palette map adds no sampled jump.
- **Scenery change.** The first sampled Map3 draw submitted populated B under black (54197).
  Reset reduced both plane counts to zero (54199). At the first sampled positive fade
  (54203), the sole intersecting actor was **Effect3**, entity 128, physical slot 1,
  sprite 178 at (10,8). It persisted through the reload and both bright waits below.
  3908 has no speaker. 3909 addresses retained Woman 136 offscreen. Neither requests
  this effect. F384/F385 were still set.

| Client | 3908 / 3909 draw | Legal clip | Effect rectangle | Dialogue rectangle |
| --- | --- | --- | --- | --- |
| 3456×1944 | 54342 / 54679 | (1248,444,2208,1500) | (2208,1180,96,96) | (432,1382.4,2592,504) |
| 1920×1080 | 54468 / 54819 | (480,12,1440,1068) | (1440,748,96,96) | (240,768,1440,280) |

Resize held tokens 36149 and 36405 respectively. Both waits had brightness 1, zero
white opacity and zero A/B draws. The entire sprite rectangle clears the wide panel.
At 1080p only its top 20 pixels clear the panel. This measures exposed geometry.
Actual 1080p ink above the panel is **Unknown**. As a negative check for a transparent
placeholder, count nonblack texels with positive alpha in each 24×24 half of sprite 178's
three Original `rgba8` direction strips in place. All six have ink (98–323 texels).

**Cause and controls.** In the selected script the last two requests for 128 are motion at
767 and `mosaic-out` at 771. The effect is absent from the Map59 draw list at 3836 and
3907. [MapTransfer.LoadScene](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs)
retains the actors across `cs-62658:6`. Reset and reload retain them too.
[CompleteEntityEffect and Draw at the failing revision](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/11fa514c883c411ce8617c6f0dd8b8697622be7a/remake/game/src/Exploration/ExplorationPresentation.cs)
keyed the completed blank by map, slot and sprite request. Changing scenery alone defeated
the lookup. The [Battle30 control](battle30-mosaic-disappearance.md) establishes why a
finished mosaic keeps the actor but drops the image. The later ordinary Granseal rebuild
legitimately replaces slot 1 with sprite 195, outside the clip. Hardware output is **Unknown**.

**Control recovered.** On draw 55341 the rebuilt room had 924 B submissions, F543 held,
F384/F385 clear and only Bowie in view. Slot 0 at (56,3) Down took `field down` to (56,4).
At 3456×1944 the clip was (1200,492,1056,960) and Bowie moved (1680,748) → (1680,844).
At 1080p the clip was (432,60,1056,960) and he moved (912,316) → (912,412).
Both sizes showed field input. The projection fault ends before this step.

### Diagnostics and limits

The first external window read returned Win32 1400 off the hidden desktop. Joining the
owned desktop resolved it. A Nazca `observe state` request returned `observation-too-large`.
The in-tree draw callback supplied the geometry in the same visit. Both system-menu Quit
requests ended with native exit 0 and zero active Job processes. Nazca stderr was empty.
The second exit warned of two leaked ObjectDB instances. No sampled presentation failure
or gameplay exception accompanied the extra draw. No screenshots, saves or media copies.
HD, mapped keys, Skip, Accelerate, pause/focus, Continue and full-route timing were outside
these two visits. The linked earlier observations retain their own coverage.

### Corrected Granseal return

**Confirmed on the native adapter for [#3015](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3015).**
Use the same four roles, no Mod, and the [F543 start](#evacuation-and-granseal) above.
The baseline for the repair was `89b7f6a2be8b6d3931da260099446689874e8ac7`.
Repeat the [draw observation](#field-returns-on-the-selected-build) through Down.
Also read slot 1 and Woman 136 from `entities`, the active cue, and each change of
`cameraProjection.actors[].mosaicBlock` around `cs-615e6` instructions 658–672 and 761–775.
Match map, revision, simulation tick and wait token before keeping a draw.

The ordinary zh-CN Original visit used PID 5932, verified v2 launch, PE module
`30454ee9-0b98-488b-a18f-b386889e1bc2` and matching CodeView and portable PDB
`7684c9b1-319b-4e57-9603-8b205d67ba5e` (stamp 2297944998).
Both entrances drew blocks 8, 6, 4, 2, 1 and both exits drew 1, 2, 4, 6, 8.
Slot 1 retained actor 128, sprite 178 and acknowledged request 1.

| Entrance | Exit | First sampled absence after exit |
| --- | --- | --- |
| 661, draws 21498–21543 | 668, draws 21920–21960 | 21973 at 669 |
| 764, draws 25397–25436 | 771, draws 25951–25990 | 26003 at 772 |

At 3836 and 3907 the draw list omitted 178. At 3907 the same three evacuation
subjects cleared the dialogue at the positions recorded above (draws 53055 and 53170).
Map3 loaded under black (53598). Reset cleared both planes (53600).
The first sampled positive brightness was 0.10 on draw 53605. Both planes still
had zero draws, no actor intersected the clip and slot 1 had no submission.
Through the reload and both waits, the simulation still held 128 at (10,8) with
visibility set. No sampled draw of the retained population on Map3 included 178.

| Actual client and viewport | 3908, token 36149 | 3909, token 36405 | Field input → Down |
| --- | --- | --- | --- |
| 3456×1944 | 53736 | 54090 | 54877 → 55188 |
| 1920×1080 | 53877 | 54233 | 54997 → 55301 |

At both sizes (DPI 216, world scale 4), the narration clips and panel rectangles
matched the failing visit. Brightness was 1, white opacity 0, both planes empty
and no actors in view. 3908 had no speaker. 3909 kept Woman 136 in slot 11 at
(63,63). At field input the new population had slot 1, sprite 195, request 1
back in the projection **outside** the clip. Only Bowie was in view. F543 held,
F384/F385 cleared and slot 0 took `field down` from (56,3) to (56,4) with the
same screen positions as before the repair.

The two additional offscreen speakers flagged in the dialogue samples also match
the failing visit. Galam speaks after disappearing (3843) and Mitula before entering
(3860). The overlaps at 3816 and 3819 pair Elis with the cloud and Lemon with the
flame. These agree with the [staging sequence](../../../docs/research/chapters/final-confrontations-ending/zeon-aftermath-and-granseal-return.md).

### Same-slot controls

**Confirmed at the presentation boundary.** The
[castle test](../../tests/Sf2.Remake.Engine.Tests/CastleSceneLifecycleTests.cs)
checks that same-map Preserve keeps the moving player's allocation and the guard's.
Rebuild replaces both even though the guard is value-equal.
[AllocationOf](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationState.cs)
uses the physical slot and the reference identity of its origin. Combat projections
lack an actor origin, so they use the population source created by
[Assemble](../../src/Sf2.Remake.Application/Runtime/Battles/BattleFieldProjection.cs).
The [adapter](../../game/src/Exploration/ExplorationPresentation.cs) also checks the
sprite request. Neither a copied pose nor an alias is a reliable allocation key.

For a visible control, use the [Map0 initializer](battle30-mosaic-disappearance.md#reproduce)
at (14,12) without Auto Victory. Stop at field input. A separate temporary Debug build
(PID 3572, verified module `b8667728-b059-4350-b682-0c52560149a5`) used an independent
`ExplorationPresentation` on a temporary Control at 1920×1080. Use the live definition,
viewport, settings and party. In the Control's draw callback, call `Draw` on separate
snapshots, then read slot 0 from `CameraCompactProjection.actors`. Deliver the stated
cues directly via `PrepareEntityEffect` and `CompleteEntityEffect` or
[SkipDelivery](../../game/src/Exploration/ExplorationPresentation.EntrySkip.cs).
These checks exercise terminal draws, without claiming a natural skip entry.

- Two calls to `MapTransfer.Build` produced value-equal players with sprite 0, request 0.
  The first drew, disappeared on mosaic-out and stayed absent across a facing change.
  The second drew in the same slot. Mosaic-in restored the first.
- Skipped slide-out and slide-in removed and restored the draw. Skipped mosaic-out
  removed it. Skipped wipe-out submitted a crop and wipe-in cleared the crop.
  Normal slide-out removed the draw. Servicing request 1 restored it.
  After another mosaic-out, `SceneEntities.Reload` and servicing request 8 also
  produced a visible submission.
- Use `BattleFieldProjection.Entity` with the same slot, position and sprite. Assemble
  two populations. Mosaic-out held across a motion copy in the first. The second drew.

Locked Debug and Release adapter builds, PrivateAdmission Release, the castle tests
and headless imports passed with SDK 10.0.405. The initial symbol check compared
checkout LF against archived CRLF for one file. All 168 adapter source checksums matched
the compiled archive. The checkout text matched after normalizing line endings.
A PowerShell sample read needed case-sensitive keys for `Visible` and `visible` before
the first confirm. The same instance continued. Both visits exited via Quit with code 0,
empty Jobs and a warning about two leaked ObjectDB instances each. Neither showed
a presentation failure or gameplay exception. No screenshots or subjective evaluation.

## Stage A inventory

The remaining sections record the earlier visit. **Confirmed, static** at
`a0c6a36c4b98252010dc51cef5d52a26138518e9`, tree
`4d2984c9ccea571c9eba78f87b4efdfcb8b414b9`.
[Stage A selection](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/a0c6a36c4b98252010dc51cef5d52a26138518e9/remake/docs/content/metadata/selection.json) resolved the following registered roles.
Names below are registry-relative. The original-side comparison uses the
[US retail baseline](../../../docs/operations/local-private-inputs.md) and the
[pinned opening contract](../../../docs/research/presentation/special-screens.md#boot-story-sequence)
at SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`. This audit used the accepted
original evidence without opening the ROM or launching an emulator.

| Role | Selected revision and scope |
| --- | --- |
| Opening | `media/opening/hd-v1`. `opening.json` starts the four-act wrapper, which calls Intro1–4 in order then closes the scene. `world.json` contains Map42 and Map65, seven program bodies and 1,174 instruction rows, including the wrapper and bounded starts. Both visual maps declare scene palettes. |
| Entry | `media/entry/witch-v1`. `entry.json` supplies Title/Witch resources, dialogue and HD variants. Its presentation has no world map table entries. |
| Gameplay | `media/gameplay/campaign-ending-late-search-v1`. `world.json` contains 77 world definitions, 76 visual map rows, 44 encounter records, and 1,968 program bodies with 30,480 instruction rows. The world includes `voyage-sea` and `grans-to-parmecia`, as well as the Nazca and ending programs. Palette visual bindings occur on Map54, 55, 59, 66 and 76. |
| Display catalog | `media/display-catalog/campaign-zh-cn-ending-late-search-v1`. Presentation text and names consumed by the selected campaign. Framing checks use the actual display windows and effective locale. The catalog contributes no map or camera instructions. |

**Reproduce the scan.** Load the checkout-local configuration in the same launcher process as
`uv run --locked python -m sf2tool.remake_media_selection`. Resolve the roles in place. Read the
opening manifest and its relative world, the Witch entry document and the gameplay world.
Use `world.maps`, `world.programs`, `world.presentation.maps` and the top-level encounter list.
Read the opening wrapper calls and the first 24 instructions of Intro2/3. For gameplay,
collect matching `program` references under each map's `events`, `onLoad`,
`setups`, `battle`, `battles` and `search`, then follow matching nested program references
in instruction operands using a visited set. Group by render and control handoff semantics.
Encounter records bind referenced assets and placement and had zero matching `program`
references in those records; the map hooks supply the scene program roots. The scan does
not execute native calls, resolve event admission or select an active flag branch.

The direct unique group counts were 530 events, 76 on-load, 600 setups, 41 single-battle hooks,
23 plural-battle hooks and 14 search roots. Walking the distinct program relationships,
including local references, found 1,196 directed links and a union of 1,844 packaged bodies
under those roots. Use the [capability and chapter trace](../capability-status.md#campaign-feature-trace)
for the meaningful reachable starts and deferred content. The other program bodies and
individual script branches have no independent reach or visual verdict from this walk.

The size preflight read 105,534,898 bytes of gameplay world, 7,162,097 bytes of opening world
and 10,735,200 bytes of entry, plus the opening manifest. The second pass followed the bounded
program graph in memory and read the two worlds once more. The reader's memory bound was
2 GiB, with linear traversal of map-root operands, program instructions and reference edges.
No raw dialogue, rasters, or package members were written to the audit output. At observation
close the task checkout scratch and generated import/build files totaled approximately 192 MiB,
and six native run directories including the size-fallback sample totaled approximately 1.55 MiB.
The budgets were 1 GiB and 128 MiB respectively. The second input pass and the extra launches
were bounded recovery or a focused check of Intro3's different area.

## Ending world camera between special screens

**Confirmed, static and retained managed.** Credits removal returns to the bedside zone.
The nonzero `PlayIntroOrEndCutscene` wrapper restores field services and starts
`EndCutscene` with the Map20 camera at (19,33) and no followed slot. In the relocated
castle candidate Bowie, Elis and five companions start at (63,63). The companions
then enter from (23,37) in sequence. The managed run reaches the court procession
and both jump rounds, fades the field to black, returns from the scene and wrapper,
and reaches `witchend:0` with an empty caller stack. The successor managed run also
reaches the farewell through that handoff. [Castle scene and managed reproduction](../application/ending-castle-finale.md#source-and-managed-behavior) ·
[Successor observations](../application/ending-witch-design.md#verified-remake-boundary)

**Unknown at Stage A:** the first visible castle frame, actor clipping during the entrances,
and the actual final black draw and turnover to the farewell at near 4K. Later [castle observations](ending-castle-camera-composition.md#native-composition-and-handoff)
and [Peter correction](ending-castle-camera-composition.md#corrected-candidate-2849) address these separately.
The retained native farewell starts from a controlled black Map20 state and establishes delivery within the
dedicated screen. The castle finale has a separate world-camera boundary.

## Opening actor reveal and follow

**Confirmed at Stage A.** The normal single-act entry mounts the ordinary
`GameRoot.BeginOpening` path, with the selected complete opening role, Original graphics,
the Dummy audio driver, and a hidden native Win32 window. Logical A/B positions in the tables
are fixed-point units. Origins are source pixels. Actor top-left positions are in the
live Godot viewport. All selected rows used scale 4 and quake 0. These are renderer
submissions joined to their live state by revision and wait token. The earliest reportable
draw is bounded by that join and the probe sampling.

| Phase | Stage A Intro2 logical B, target | Delivered plane-B origin / king `entity-128` | Basis |
| --- | --- | --- | --- |
| Reset, one black tick (instruction 8) | (0,0), detached | (−120,−3) / (1632,556) | Tick 3. Zero B draws, brightness 0. Screen coordinates can change here while the stage is black. |
| Actor-only fade (9) | (0,0), detached | (48,45) / (960,364) | Ticks 4–52. Zero B draws, brightness 0 → 1. The rendered origin differs from the logical fallback (−120,−3). |
| Working-layout reload at (7,2), first wait (11) and text 4202 (14) | (2688,768), detached | (48,45) / (960,364) | Tick 53 onward. Zero B draws and settled bright. The reload retains blank terrain and aligns the logical and delivered origins. |
| Positive Map65 load at (7,2), hold (21) and reveal (22) | (2688,768), detached | (48,45) / (960,364) | First populated draw at tick 291 submitted 1,614 B tiles while black. The next fade first joined at tick 292 with those tiles still black and reached brightness 1 by tick 340. |

Five staged actors (128, 129, 130, 131, 132) intersect the legal screen on the Intro2 fade
and the text wait. The parked slot 0 at (63,63) is outside that reveal. Actor rectangle
visibility in the draw facts means intersection with the clip, independently of the black
fade multiplier. The Stage A cache accounts for actor continuity; this does
not identify a visible Intro2 regression.

**Confirmed at Stage A.** At Intro3's analogous prefix, the initial (21,1) scene
uses declared area (15,0)–(32,12). Its reset selects (0,0)–(14,15). The cache requires area
equality and does not apply. At instruction 8, ticks 4–52, B stays logical (0,0) and drawn
(−120,−3), zero terrain draws, and Slade's rectangle (2976,652) is outside the clip as
brightness goes from 0 to 1. At the tick-53 reload (10), B returns to (8064,384) and
drawn origin (384,21). The next delivered visible rectangle for Slade is (960,556)
on the blank layout, still before text 4215 at tick 61. The two prefixes therefore exercise different area behavior.
**Unknown:** the creative intent and player acceptance of the Intro3 timing. Stage A
preserves that ordering as an independent control. The later positive Map42 load first
submitted 1,704 B tiles while black, and the sequence then reached Slade follow.

### Separating target mode from palette projection

**Confirmed at Stage A.** On the populated portion of Intro2, contrast the last
detached wait before instruction 89's `camera-entity` request with the first matching
draw for its follow wait. This holds the Map65 visual resource, cast, logical plane
origins, active area and pre-switch viewport constant. The historical no-unification
control moved X by 72 source pixels without changing the logical X axis.
[Prior camera comparison](opening-session-lifecycle-records.md#opening-hd-completion-2324)

| Intro2 stop | Target slot | Logical B | Delivered B origin | King rectangle top-left |
| --- | --- | --- | --- | --- |
| 88 detached wait | — | (2688,1536) | (48,93) | (960,172) |
| 90 first guard follow draw, tick 2301 | 3 (`entity-130`) | (2688,1536) | (48,93) | (960,172) |
| 93 detached after the guard has moved, tick 2458 | — | (0,1920) | (−120,117) | (1632,76) |
| 96 after the explicit pan to (7,2) settles | — | (2688,768) | (48,45) | (960,364) |

The matching initial projection rules out a branch-induced jump at that switch. Actual
logical plane positions change during guard follow and the later explicit pan. The
stable same-resource comparison establishes camera semantics on Map65. In the retained
[Battle29/Map00](battle29-left-edge.md#draw-witnesses) evidence, first door text 2731
follows slot 0, other beats detach, and the corrected ordinary return at native 3456×1944
takes Down to (14,13). Map00 has no palette visual binding in the selected campaign scan.
This is the complementary ordinary field/board control. It does not establish that
changing the resource on the same map would be safe. Map34 bounds, Map00
rear-strip sampling, and the [victory coordinate contract](../application/session-and-programs.md#bound-before-battle-scene-and-windows)
were reviewed from accepted sources and their named observations without rerunning them.

### Native reproduction and exits

Use the Stage A source and roles with SDK 10.0.204. Follow the
[locked Debug build](../development-and-verification.md#locked-net-workflow), the
[development launcher](../verification/debug-port.md#development-default), read-only selected
roles and a fresh external directory per process. Use registered Godot
`4.7.2.stable.mono.official.ed1daf0bf` and the GUI executable from that installation so the
assigned suspended root is the game. Bound each SDK/reader command at 2 GiB and each
native run at 4 GiB in a serial Windows Job. Keep NuGet, Python, TEMP, Godot imports
and build outputs in the checkout and save/settings copies in the external run.

```powershell
. ./local/private-inputs.ps1
# Use the registered GUI counterpart of GODOT_BIN and the locked task interpreter.
# Supply a new $run directory and inactive loopback port for each run.
python remake/tools/debug_dev.py --opening-act 2 --resolution 1920x1080 --port 42546 --run-dir $run --selection remake/docs/content/metadata/selection.json
```

Use 3456×1944 for the matching larger Intro2 client and a short Intro3 run.
The actual comparable client fit the hidden desktop work area. For the draw bridge,
the scratch driver used the existing launcher's hidden desktop path and appended
`--script` before the game arguments. In a SceneTree script outside the code paths under
review, load the normal `Main.tscn` with `change_scene_to_file`, wait for the
`OpeningScene` child and connect its `ResourceDrawObserved` signal to enable the existing
camera observations. This follows the
[opening probe's observation pattern](../../game/probes/engine_opening_scene_observation.gd).
Read `ReadCaptureState(false, false)` in the existing process loop. Retain the first and
last joined observations per relevant instruction/wait/target, with no clock grants
or program state changes. Include Intro2 instructions 0–24 and 65–105, and Intro3
0–30. Read the PID and MVID through wire-v2 `hello`. For that owned window, use per-monitor
v2 `GetClientRect` and `GetDpiForWindow` independently of Godot's viewport readings.
Read `observe host` for the startup/window and Title handoff receipts.

| Native result | Requested → physical client | Logical draw viewport | Outcome and native game PID |
| --- | --- | --- | --- |
| Intro2, 1080p | 1920×1080 → 1920×1080 | 1920×1080 | Natural completion at tick 4234; Title, fresh Confirm, Witch menu, Quit 0, PID 29780. |
| Intro2, work-area fallback | 3586×2115 → 1600×900 | 1920×1080 | Focused draw checks and semantic Skip; Title and Quit 0, PID 47536. Counts as a small-client sample. |
| Intro2, near 4K | 3456×1944 → 3456×1944 | 1920×1080 | Same prefix and follow checks, semantic Skip after the returning explicit pan; Title and Quit 0, PID 20364. |
| Intro3, near 4K | 3456×1944 → 3456×1944 | 1920×1080 | Reset-area negative control, then Skip after populated draw and follow; Title and Quit 0, PID 22000. |

All four physical clients reported DPI 216. The physical scaling ratio at 3456×1944
is 1.8 on both axes; the opening draws the same 1920×1080 geometry. During ordinary
connected gameplay the host can instead present a larger logical world extent.
[Host canvas route](../../game/src/Entry/WindowSupportHost.cs) · [Display composition](../godot/display-composition-contract.md)

For Skip, the observer signals readiness from the first joined draw at or beyond
Intro2 instruction 103 or Intro3 instruction 30. Send `opening skip` via the semantic
port, wait for Title and dispatch a separate `menu confirm`. Use `witch skip` during the
greeting, wait for menu selection NewGame, then two `menu down` requests and verify
the selection is Quit before `menu confirm`. This tests one semantic route, with a
fresh action across the Title boundary. Physical key hold/release and Accelerate are
outside this run. No run mounted a live campaign, entered a save screen or wrote a
save. All four owned GUI root processes exited normally with native code 0 and an
empty Job. The 1080p, fallback and Intro3 runs emitted the already documented
two-instance ObjectDB shutdown warning. The near-4K Intro2 run had empty stderr.
[Shutdown boundary](../quickstart.md#troubleshooting)

The clean Debug build before import used .NET 10.0.204, locked restore, single-node MSBuild
with node reuse and shared compilation disabled, and reported zero warnings and
errors. The PE module ID `abfad508-0db5-4f81-b7c4-eedbdb117e56` matched the four native
handshakes. PE CodeView GUID and portable PDB ID were both
`413ea110-7871-4c3b-b882-2b7a06346808` with matching stamp `3446464835`.
PE SHA-256 `e4fdc565ca4355a2a26710330d9ad1b4c501c852e1bb344b73c2e23cf9150b19`;
PDB SHA-256 `76f2087bdedd11f0b1af991085c80424a9661b8fd2a504f2b45f80a6bfa602bb`.
The headless resource import exited 0. It emitted generated sidecars and refreshed
five tracked import descriptors, which were excluded from the document delivery.

### Completed failures and limits

- The first Intro2 wire attempt collected geometry through the actor fade and second
  load, then `observe state` returned `dispatch-failed`, with `NotSupportedException`
  at the debug-port dispatch boundary. The exact serialized member is **Unknown**.
  The attempt stopped before the later follow control and did not have a normal Quit
  receipt. The owner confirmed that the old PID and port were gone before continuing.
  Using the existing structured capture in the native tree yielded the bounded
  observations above without extending the wire surface.
- A separate startup with the registered console executable reported a different PID
  in `hello` from the suspended root PID. The assigned Job returned clean after the
  failed attempt and had zero active processes. Per-child natural exits in that
  attempt are **Unknown**. The GUI binary in the same registration joined the PID
  and native exit evidence directly.
- Requested 3586×2115 failed as a large-client sample due to the decorated-window
  work-area fallback. Its correctly recorded 1600×900 result was retained. A
  fresh 3456×1944 window supplied the intended large-client comparison.
- At Stage A, ordinary four-act entry on that build, HD renderer geometry, exact visual
  comfort, live resize, pause/focus/Accelerate, mapped held-input release and cold
  Continue remained **Unknown** for that run. The retained ordinary-entry receipt
  covered Intro1 → Intro2, Intro3 → Intro4, natural completion, Shift and Skip on
  the earlier build. That is a separate evidence boundary.
  [Historical storm fade and reload](opening-session-lifecycle-records.md#storm-actor-fade-and-reload-2346)
- No screenshots or full-length per-frame artifacts were captured. The selected
  scene observations establish projection and handoff at these waits. They leave
  original hardware timing and player judgment open.
