# Castle finale music delivery

## Baseline and cause

**Confirmed.** Both accepted bedside visits at the late-search selection retained logical
Piano while the Dummy backend played Castle after the area change and through the first
WitchEnd draw. The readback reported no audio error.
[Two baseline observations](ending-castle-camera-composition.md#native-composition-and-handoff)

The wrapper's explicit Sound wait delivers Piano before acknowledging the cue. The
subsequent LoadSceneMap changes the Map20 view from area 2 to area 1 without requesting
music. On the baseline, the generic commit invalidated the outgoing history and finite
progress binding while retaining the cue name. SessionAudio then saw a changed context and
issued the area 1 default, Castle. A field scene load now rebinds known music to the new
view. When the delivered cue matches that binding, the adapter updates its context without
issuing a playback command. Implicit area selection and explicit field selections continue
through their existing paths. [Audio policy](../godot/audio.md#scene-music-context-observation)

## Corrected visit

**Confirmed.** The locked Debug module mounted the selected
`campaign-ending-peter-staged-v1` gameplay and the existing catalog, opening and entry roles
in place. From the Map20 bedside at (19,53), ordinary North and default Yes led to the kiss
picture and removal of the credits after all 222 staff records. The adapter reported no
audio or session error in the sampled boundaries.

| Boundary | Logical state | Dummy playback and receipts |
| --- | --- | --- |
| Kiss picture and credits | Ending in area 2 | Ending played during the picture and credits and emitted its native Finished receipt before credits removal. |
| Wrapper Sound at revision and token 18574 | Piano, generation 18574, bound to area 2 | One Piano start at the same revision and token, command 17 / Timer B C9. |
| First post-load sample at revision 18579, `endcutscene:2` | Piano, generation 18574, rebound to area 1 | Piano playing about 0.003 s into its stream. |
| First old Witch draw at revision 21374, `witchend:0` | Same Piano generation and area, empty caller stack | Piano still playing at 36.13 s. No Piano restart or stop and no Castle start after the wrapper request. |

The ordered music starts were Castle, Town, Ending and Piano. The last three outgoing
cues match Piano's logical previous stack in reverse order. The selected Piano asset
already declares the 44,100 Hz loop [4,256,210, 7,093,288). The observed stream used that
loop point and had reached only the initial playback segment at the last sample.

**Confirmed, bounded counterexamples.** The authored scene test loads the new view with
finite music requested on the old view. It checks both orderings of completion
acknowledgement relative to the load, carries the same generation and previous stack,
and restores the prior cue in the new context. The unchanged headless Dummy
scene-music observation also selected area B when no bound music carried, with both
retained-player variants. Each finite cue emitted one Finished receipt, stayed silent
on a duplicate request and returned to area B. The focused engine run also included
map initialization, field music and battle/save neighbors. [Direct probe reproduction](../godot/audio.md#scene-music-context-observation)

## Reproduction and run boundary

Use the [bedside input and four-role launch](ending-castle-camera-composition.md#reproduce-the-selected-visit)
with the current selection. Build the actual Debug adapter with the locked SDK and
check PE CodeView against the portable PDB. Run the GUI executable from the registered
Godot installation on an owned desktop with Dummy audio and a fresh external profile.
Verify the debug hello PID and module against the owned root and the built PE. Use
`field up` from ordinary field control and `story confirm` once the visible Yes marker
(`›`) is selected. Keep the ordinary background clock. On post-draw, use
`ReadCapturePrefix`, `ReadCaptureState(false, false)` and
`ReadAudioObservationJson` for the picture, credits, wrapper Sound, loaded castle
view and first `endingWitch.draw`. Match audio receipts by sequence, revision and wait
token. Compare the last credits staff cursor, music context and the first Witch draw's
revision. Stop after that draw via controlled `SceneTree.Quit(0)`.

The native run used Godot 4.7.2 on the clean code commit
`dc2ac6aea05c24443a61e0bc33b30233e2e705a5`. Hello returned PID 42556 and MVID
`1f7f2e63-b9f4-42b2-ba05-d674debd2d5a`. The adapter CodeView and PDB matched GUID
`365cfc88-8b48-4710-b185-f7ed1a1d1ebf` and stamp 4052547147. The checksum readback
matched all 179 tracked adapter documents and 134 tracked Application documents
against the compiled PDBs. The visit lasted 199.83 s, peaked at 2,065,764,352 bytes in
the 4 GiB Job, and reaped with exit 0 and zero active processes. Stderr retained a
two-instance ObjectDB exit warning. The identity of those instances is **Unknown**.

Two setup attempts ended before Yes and reaped to zero active processes. The first
started the registered console wrapper, whose child emitted hello. The second used
the GUI root and waited on a text-color flag instead of the visible selection marker.
The fresh resource import exited 0 with safe-save errors on guarded tracked import
descriptors. Those descriptors kept their committed bytes, and the generated imports
loaded for both observations.

The initial headless resource import and scene-music adapter probe used the default
AppData. A file timestamp check over those runs found writes to Godot editor settings
and SF2 Remake logs and showed no player save changes in that window. The adapter probe
passed on rerun with isolated AppData, and the final native visit passed with an
isolated profile and save root from launch. Default AppData is outside task cleanup.
The task left the observed default files as written.

That visit stops at the first WitchEnd draw. Original hardware acoustics and timing
remain **Unknown**.

## Farewell to Battle00

**Confirmed.** The [#2859](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2859)
bedside visit on `d1a32b4d` (PID 9640, module `b57440fb-6de5-4210-bf86-c252e106d47f`)
published completion and reached text 465. Delivery of the final black draw repeatedly
threw `KeyNotFoundException` for `entity-0` at `BonusBattleEntry.Consume` →
`ProgramRunner.Commit` → `ExplorationMusicRunner.InvalidateContext` →
`ExplorationViewContext.Resolve`. The stopped instance left zero Job processes.
That failure provides no evidence of board or title access.

`RequestBonus` retires the actors while the logical view still identifies the castle.
`Consume` then clears the view and selects the bonus route. Until initialization,
`ActiveExploration` supplies the party and `BeforeBattleFinished` still selects field
music. With bound field music on that map, area lookup fell back to the retired
player. Direct `witchend:0` starts never requested Piano and skipped that lookup.
The fade clears finite completion state but leaves the binding intact.

Selection of the reset-after-bonus route ends the field context. The existing
invalidation path releases the binding, and the board uses its own music area.
The [caller contract](../application/battle00-terminal-design.md#caller-and-return-authority)
keeps the same party and session across this transition.

### Controlled reproduction

Load the registered environment and select all four roles in
[`selection.json`](../content/metadata/selection.json) in place with
`sf2tool.remake_media_selection.debug_environment(read_selection(), shared_root())`.
Use the [locked SDK](../development-and-verification.md#locked-net-workflow).
From `remake/`, with the restored Release test project, run

```powershell
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-restore `
    --filter 'FullyQualifiedName~CastleMusicRetiresWhenTheFarewellHandsControlToTheBoard'
```

**Confirmed.** This node on `1ca9fe6fe0fbfc34a77365b2cab8b7a6a82e297c`
failed on the final draw with the same missing key and stack. The corrected run
passed. The selected test also exercises the direct farewell and its party and
resource checks. The held F88 branch keeps the actorless request, view and bound
music. The admitted branch retires the binding, moves west and accepts Confirm.
The authored `SceneMusicContextTests` check ordinary carry, both completion orders,
and refusal of both service and completion on invalid or replaced wait contexts.

For native observation use the [disposable profile and probe](../application/battle00-terminal-design.md#reproduce-the-connected-visit)
with the current four roles, a 1600×900 window, Dummy audio, a fresh debug port and
`SF2_DEBUG_BACKGROUND_CLOCK=1`. After `hello` and `opening skip`, wait for title
before calling `Prepare`. The managed start at black Map20 (19,53) restores only
the zone return address at the wrapper's Piano Sound wait. The castle script loads
the new area, returns to the zone and jumps to WitchEnd. The probe advances the
farewell, publishes completion through the real isolated store and mounts the
session **before** the final draw delivery. Read the field's `ReadCaptureState`,
`SessionResultObserved`, `observe state` and `observe audio`. At Movement use
`battle left`, wait for movement to settle, then `battle confirm`. Compare
`CheckProfile()` at mount and ActionChoice and quit the SceneTree.

**Confirmed.** Debug code `e733f3c6cb078423ffd4d993b72a2bd8535f775d`, Godot
4.7.2, PID 12888, adapter MVID `fae89abe-20cc-4593-a3de-efbe8576aa16`,
Application MVID `b59033e8-d3d9-452a-91be-ea28484e7d64`. Both PE CodeView records
matched their portable PDBs and all 179 adapter and 134 Application source checksums
matched. Session `cf39410f-78d1-4c9e-a966-a6f300d0ae29` crossed these boundaries.

| Revision | Observation |
| --- | --- |
| 28182 | BlackDraw, completion Confirmed. Piano generation 2 was bound to Map20 area 1 with Castle as its previous cue, Battle false and no finite end. The newly mounted Dummy player selected Castle. This short setup omits the earlier bedside stack and makes no claim of uninterrupted playback. |
| 28184–28188 | The adapter delivered removal and published the request, selection of battle-0 and initialization. The mounted Map63 board had the reset-after-bonus caller and played Shrine. |
| 28201–28204 | Ally 0 moved from (15,27) to (14,27) and reached ActionChoice with 61 gold. Shrine continued. Session and audio errors were absent. |

The version-1 completion marker remained true. Numbered save, backup, settings
and completion files retained their bytes and modification times. The 4 GiB Job
peaked at 3,252,436,992 bytes and exited 0 with zero active processes. Godot
reported six ObjectDB instances at exit. Their identities are **Unknown**.
The initial 1280×720 startup timed out before the probe (exit 4, empty Job).
The one-time import exited 0 with safe-save and dialog diagnostics while the five
tracked import descriptors were guarded. Their bytes remained unchanged.

### Bedside to Battle00 in one native session

**Confirmed.** The [#3027 visit](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3027)
started at the [#2859 bedside](mid-late-showcase-e2e.md#bedside-and-witch) after the
music correction. Godot 4.7.2 Mono Debug ran code `0605d112a6be510cf40d85a461e0812dc2c887c2`.
The v2 hello matched native PID 28192, adapter MVID `5b2979f4-9073-46d1-94fb-2875a9bcfa7a`
and the launch bound to the twelve selected readers. All four PE CodeView records matched
their portable PDBs. The PDB checksums matched the tracked sources.
Session `4b30f8bb-b6ea-43e5-bae7-d19355e3f811` kept the same host through the
first action menu.

| Revision | Input, script and audio observations |
| --- | --- |
| 6–2521 | Castle started and gave way to Town in Map20 area 2. Up from (19,53) facing Right faded Town and opened Chinese 4014 at (19,52). Confirm accepted the visible default Yes. |
| 2609–5873 | Ending started at the Sound request (token 2609). The kiss picture was visible in the draw readback. Ending continued into the credits. |
| 20505–20805 | Ending emitted `finished` during the roll. The detached credits reported staff cursor 222 and a final portrait of member 27. |
| 20810–20815 | The wrapper requested Piano in area 2. Audio receipt 16 started command 17 / Timer B C9 at revision and token 20810. At `endcutscene:2` Piano was playing in area 1 with generation 20810 and previous cues Ending, Town, Castle. |
| 23490–24740 | After the castle entity and nod waits, `witchend:0` had no callers. Piano was playing at 36.41 s on the old Witch draw. Chinese 238 and the white draw preceded `ending-completion` (Confirmed at 24739) and the restored Witch. |
| 24944–27480 | Chinese 239 and seven jewel patch draws led to the fade request at `endgame:5`. Receipt 17 began the fade at 83.69 s. Receipt 18 stopped Piano during LongHold. |
| 27420–49120 | LongHold began at simulation tick 16597. Chinese 465 appeared at tick 27397 after 10,800 services. After playback stopped, the logical Piano binding persisted in area 1 through BlackDraw. |
| 49120–49133 | `endgame:9` reached BlackDraw. Submission (49121), bonus request (49122), selection of `battle-0` (49123) and initialization (49125) led to Map63 with F400 and `ResetAfterBonus`. Shrine started at 49126, before `battle-loaded`. |
| 49163–49166 | Round 1 gave ally 27 Movement at (18,30). Up moved the unit to (18,29). Movement finished at 49165. Confirm emitted `action-choice` (sequence 49228) with the Main menu visible and Shrine playing. |

The board reported Normal targeting, difficulty 0, twelve allies and twelve enemies.
The two bonus request observations shared sequence 49122.
Audio receipts 1–29 were contiguous. Piano started once and Castle never restarted.
No session failure, audio error or native exception appeared. The profile gained only
the version-1 completion marker with `endingCompleted` true. Its bytes and modification
time matched from publication through exit. The numbered slot and backup sentinels
and settings retained their pre-launch bytes and modification times.

Controlled `SceneTree.Quit(0)` returned 0 with empty stderr and zero Job processes.
The 4 GiB Job peaked at 2,216,726,528 bytes. The move was still a preview at
ActionChoice. The player did not spend the turn. The [three outcomes and title return](../application/battle00-terminal-design.md#connected-verification)
retain their separate starts. Natural arrival, victory and audio fidelity remain **Unknown**.

#### Reproduce the bedside handoff

Use the [controlled launch](../development-and-verification.md#locked-net-workflow)
and the [background desktop](../verification/debug-port.md#development-default)
with a fresh external profile. Build a clean source copy if existing Debug outputs
are reserved. Select the [four roles](../content/metadata/selection.json) in place,
with the registered original crossing and no `--mod`. Use the
[bedside start](../../tools/mid_late_showcase_routes.py) from `STARTS["bedside"]`
as the input for `--campaign-field`. Add `formatVersion: 1` and a nonempty
`controlledBoundary` at the root. Set `start.textSettings` to messageSpeed 2,
mouthControl 0 and viewSpeed 0. The campaign reader starts this twelve-member
party with zero gold. The earlier showcase used a different entry with 60 gold.

Use zh-CN, instant text, original graphics, `SF2_DEBUG_BACKGROUND_CLOCK=1`,
Dummy audio and a 1600×900 window. Place distinct disposable sentinels in
`sf2-opening/slot1.json` and `slot1.bak` before launch. Leave the completion
record absent. On the normal `Main.tscn` host, [observe post-draw state](#reproduction-and-run-boundary)
and subscribe to both views' `SessionResultObserved`. Verify hello and the
bedside session before `field up`. Use `story confirm` for Yes and reading
prompts. Let the ending clock run. Collect `observe audio` by receipt sequence
and check `observe state` through the transfer. At Movement, use `battle up`
from (18,30) or choose a legal adjacent tile for the current actor. Wait for
movement to finish, then use `battle confirm`.
Compare the session ID and profile again. No mid-session mount, skip or assisted victory.
