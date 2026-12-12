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

The evidence stops at the first WitchEnd draw. Later WitchEnd music and original
hardware acoustics or timing remain **Unknown** here.
