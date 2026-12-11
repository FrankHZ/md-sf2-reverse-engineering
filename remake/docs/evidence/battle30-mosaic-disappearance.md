# Battle30 Mitula disappearance

[Issue #2803](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2803) ·
[Battle30 gameplay](../application/battle30-mitula-shrine.md#mitulas-disappearance) ·
[Display composition](../godot/display-composition-contract.md#field-world-priority-is-not-one-number)

## Source and scope

**Confirmed (pinned source).** At SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`abcs_battle30` calls `MOSAIC_OUT` on actor 129, waits 50, then continues with the
companions. `csc22_animateEntityFadeInOrOut` resolves the actor and reloads its
sprite before applying and transferring each of 16 masks. The out mask starts
at 1 and grows by `2n+1` to `$FFFF`. At that last mask, `sub_45E10` clears all
nibbles in the two alternating raster words. The effect changes the submitted
image and leaves the actor's simulation state intact.
[After script](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/battles/entries/battle30/cs_afterbattle.asm#L141) ·
[Effect](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/scripting/map/mapscriptengine_1.asm#L1109) ·
[Mask routine](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/scripting/entity/entityfunctions_4.asm#L727)

The checked slice uses the selected Search four-role media at baseline
`0a704ba2d782b2eaeb5e6aca405a348f092d9e3f`, with Original graphics at 1920×1080.
The ordinary northern threshold admits Battle30. Auto Victory supplies one
controlled win per replay and the regular victory program continues from there.

## Draw and input observations

**Confirmed (native adapter).** The wire reported Map1, actor `entity-129`,
physical slot 3, sprite 215 and fixed-point position (3456,4224) at each of
these three boundaries. Each replay retained its own sprite request through
the effect and subsequent dialogue.

| Boundary | Baseline | Corrected normal playback |
| --- | --- | --- |
| Mitula text 2806 | Visible normal drawing | Visible normal drawing |
| Effect wait | Visible mosaic drawing | Visible mosaic drawing, blocks 1, 2, 4, 6 and 8 sampled |
| Companions' dialogue | Ordinary Mitula image submitted at text 2807 after the mosaic cue cleared | Actor absent from the draw list at the next tick wait and text 2807. The simulation slot, sprite, request and position were still held. |

At baseline the renderer returned to the default draw branch when the adapter
cleared the transient cue. The correction records an empty projection when
the effect completes. Ordinary delivery and the battle-entry delivery shortcut
use the same terminal projection function.

The earlier SLIDE_OUT on actor 130 submitted its image during the effect and
dropped slot 4 from the draw list at text 2774. Its actor and sprite request
were still present. At ordinary Map1 input, the population reload replaced
slot 3 with sprite 60, acknowledged request 1, and included it in the actor
projection again. The replacement was outside the camera in the sampled view.
One ordinary Down changed Bowie from (11,28) to (11,29).

**Confirmed (dialogue skip).** At victory text 2765, the mapped Cancel key
started the existing dialogue segment skip. The adapter still delivered the
mosaic animation. The skip remained active when the cue completed and the
next tick wait had no Mitula draw. Slot 3 retained sprite 215, the same
request and position. The skip finished at ordinary Map1 input, and Down
again reached (11,29). Battle-entry skip is a separate delivery shortcut
whose admission covers battle setup. Its shared finish call was checked in
source.

The clean Debug DLL's module ID was
`552c767b-6bda-4cd3-946e-05f14c241421`; both the normal replay (PID 15756)
and the skip replay (PID 33012) reported that module. The baseline used
PID 16816 and module `0f149847-6e76-4777-9a23-fe9e361bc78e`. Both adapter
configurations compiled with zero warnings and errors. All three native runs
exited through Quit with code 0 and empty stderr.

The skip replay initially stopped at text 2765 because the scratch input
driver found three windows under the same PID. A physical-size filter also
failed because an external Win32 thread saw the main window at 960×540
logical pixels. A direct cross-desktop post then failed with Win32 error
1400. The driver selected the Engine window and attached its input thread
to that isolated desktop, then delivered Cancel to the same paused game
instance. The initial Quit observer also misread the slot-state field on
the baseline. Reading `state` confirmed the existing Quit dialog, which
exited normally after selection. No replay was restarted for these errors.

## Reproduce

1. Load the ignored worktree configuration in the launching process. Use the
   [locked adapter workflow](../development-and-verification.md#locked-net-workflow)
   for a clean Debug build and initial resource import. Resolve the four
   selected roles using `remake/docs/content/metadata/selection.json`.
2. Launch the normal game on an isolated Windows desktop with Dummy audio and a
   disposable settings/save namespace. Use the
   [debug launcher](../verification/debug-port.md#development-default) with
   `--campaign-field`, a format-1 start at Map0 (14,12), player `entity-0`,
   facing 0, speed 32, text settings (2,0,0), joined 0–7, active 32–39, and
   flags 430, 529, 801 and 840. Enable `debugAutoVictory` and instant text in
   the isolated settings. Read the native hello and match its module ID to
   the built Debug DLL.
3. Send `field up`. Send `story confirm` only at exposed reading waits.
   Compare `observe state` entity identities and `cameraProjection.actors`
   at text 2806, during `mosaic-out`, at the following tick wait and at text
   2807. The actual draw list is built by the exploration renderer. Check
   both the presentation error and the native error log.
4. Continue the companions' dialogue to ordinary Map1 input. Read the new
   slot 3 request and projection, then send `field down` and check Bowie's
   settled position. Exit through the system menu.
5. For dialogue skip, replay from the same controlled start and press mapped
   Cancel (X with the default bindings) at victory text 2765. Use the native
   input path on the game's desktop. Read `dialogueSkip`, the same effect
   completion and draw list, then check the first ordinary input.

**Inferred:** the baseline reappearance is consistent with the historical
report.

**Unknown:** the historical player's exact stale-image duration and layer,
original runtime timing, and other display modes.
