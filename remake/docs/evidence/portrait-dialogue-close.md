# Field dialogue portrait close

[Issue #2805](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2805) ·
[Display composition](../godot/display-composition-contract.md#viewport-and-visible-group-contract) ·
[Original portrait window](../../../docs/design/contracts/interface/portrait-window-state.md#close)

Standard rigor for one adapter presentation boundary. The integrated field dialogue keeps
its portrait aligned with the panel through the logical close and retires the texture with
its text window. The game session still delivers the independent portrait and text close
waits. The source contract records the original independent window moving at speed 4,
then being removed after movement. The integrated Godot layout is a remake presentation
rule. Original display timing and the future layout in
[#2830](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2830) remain **Unknown** here.

## Ordinary confirmation and speaker handoff

**Confirmed** at 1920×1080 on the accepted four-role selection at
`3bf5273cd991949601831cc5917bdb1681321b17`. Both runs used the
`campaign-ending-late-search-v1` gameplay role and the
`campaign-zh-cn-ending-late-search-v1` display catalog alongside `hd-v1` opening and
`witch-v1` entry. The Map59 initializer follows the
[Nazca reflow witness](nazca-dialogue-reflow.md#reproduction).

The actual shared panel and its full-size frame occupy (240,744,1440,304) at text
3699. The portrait is 192×256 at X=264. The wire observed the following mounted
positions and waits after one ordinary Confirm. Coordinates are (X,Y,width,height)
in the 1080p client. The frame fills the panel by arrangement.

| Logical window and wait | Logical portrait Y | Baseline portrait Y | Fixed portrait Y |
| --- | --- | --- | --- |
| Both open, `FieldTextWait` 176 | 1 | 768 | 768 |
| Both open, `PortraitMovementWait` 321 | −1, −4, −7, −10 | 766, 760, 754, 748 | 768, 768, 768, 768 |
| Text open and portrait closed, `TextCloseWait` 329 | — | 748 | 768 |
| Both closed, automatic continuation | — | hidden, texture cleared | hidden, texture cleared |

The same visible texture persisted through token 329 within each run. In the baseline
the portrait moved from 24 px to 4 px below the frame top. The fixed distance was
24 px throughout the sampled close waits. The next reading used portrait 45
with right-side flags at (1464,768,192,256), after portrait 46 on the left. With
23 ordinary Confirms per run, both reached the portraitless Prism reading 3723 on Map53.
Its panel was visible with the portrait hidden and its texture cleared. The geometry
change is confined to the exploration draw caller. Side selection, mirroring, and
eye/mouth raster selection still use the existing flags and work state.

## Field control, skip, and paging

**Confirmed** in the same fixed Debug module and media selection. Start in the post-council
Map20 chamber at (21,52), facing west, as in the
[Elis Talk case](../../tests/Sf2.Remake.Engine.Tests/GransealChamberTests.cs). Use instant
text and the format-1 controlled start in the reproduction below. Ordinary Talk reaches
4015 with portrait 30, eyes closed, mouth closed and automatic animation off. One ordinary
Confirm took reading token 739 through portrait close token 804 and text close token 811.
The fixed-pose texture stayed at offset (24,24) through both waits. At ordinary field
input both windows were closed, the panel and portrait were hidden, and the texture
was null. A fresh Down moved Bowie to (21,53).

Up and a west-facing bump at Elis restored the adjacent Talk position. Reopening 4015
and pressing the mapped Escape while the displayed Skip dialogue hint was active
started a real segment skip on token 1630. The reading closed, the texture cleared,
and the release barrier cleared on key-up. A fresh Down again reached (21,53).

The supplemental 1080p authored `field-long-portrait-zh` witness exercised overflow
paging through the same production presenter. Scroll advanced from 0 to 1004 on
token 16 with the same mounted portrait. The next Confirm reached the appended
span on token 26042. Completing its reading returned field input with a hidden
portrait and null texture. The [existing reflow probe](../verification/field-programs.md#source-line-reflow-observation)
owns the authored input and mapped Confirm sequence.

## Reproduction and run identity

1. Load the checkout's private configuration, resolve the tracked
   [selection](../content/metadata/selection.json) in place, and use the
   [locked SDK workflow](../development-and-verification.md#locked-net-workflow)
   to restore and build the actual Debug adapter. Import resources on first use.
   Launch the [native debug host](../verification/debug-port.md#development-default)
   with the selected `--campaign-field` seed, a disposable profile, Dummy audio and
   a 1920×1080 client. Use instant text and Original graphics for the campaign cases.
2. For Map59, use the first-visit seed linked above. For Map20, use format version 1
   with a described `controlledBoundary`, map `map-20`, player `entity-0`,
   position (21,52), facing 2, speed 32, text settings (message speed 2, mouth
   control 0, view speed 0) and flags 0, 1, 2, 3, 4, 7, 8, 11, 28, 32, 33, 34,
   39, 80, 399, 543, 981 and 982. Use the ordinary initializer and `field interact`.
3. Read `hello` and `observe host`. At a revealed input wait, send one `story confirm`
   and poll `observe state` across the close and return. Compare `portraitWork.Y`,
   `portraitWindow`, `textWindow`, `wait`, `token`, and the panel and portrait
   global bounds, visibility and texture from `dialoguePanel`. Send a fresh directional
   action once `canWaitAtInput` holds. Repeat the Map20 Talk with a mapped Escape
   press and release while focused. `dialogueSkip` and `dialogueSkipRequiresRelease`
   distinguish real skip delivery from a reading Confirm. Quit through the normal
   confirmation dialog.
4. Run the existing reflow probe with `SF2_READING_CASE=field-long-portrait-zh`,
   `SF2_REFLOW_LOCALE=zh-CN` and adjustable text at 120 characters per second.
   Check the source-layout, last-page, append and return samples.

The baseline clean Debug build at `3bf5273cd991949601831cc5917bdb1681321b17`
had adapter MVID `1272c303-3257-4c84-8287-8eb9ea51e2e2`, matched by native hello
PID 37108. The clean Debug build at `1bac1b167aa2fcacd887230a47ae701e12e0d875`
had MVID `30445dde-86c3-48c0-a41e-4dac289de64c`, matched by native hello
PID 44900 (Map59) and 38672 (Map20). The authored paging probe ran from the
same fixed Debug build in a separate Job and did not retain a separate hello receipt.
Locked restore and Debug/Release adapter compilation succeeded with zero build
errors or warnings.

All three campaign runs completed ordinary Quit with launcher exit 0 and zero
active processes in their Jobs. The Job receipts identify the launcher exit code.
Each campaign run logged the existing two-instance ObjectDB shutdown warning.
The live observations showed no session or adapter errors.
The paging probe passed, exited 0 and had empty stderr. Initial attempts to target the
hidden window for the baseline Quit first matched helper windows, then needed the
correct DPI context and owning desktop before Windows accepted the close request. Quit
completed on the original instance after those observer corrections.

**Unknown:** original hardware close cadence and other layout sizes. The battle-story
caller, the user's separate UI worktree, and future layout work are outside the observed
behavior boundary.
