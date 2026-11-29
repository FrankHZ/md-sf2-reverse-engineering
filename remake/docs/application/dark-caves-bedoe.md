# Dark Caves, Polca and Bedoe

The ordinary campaign starts with the [Battle10 field return](new-granseal-east-shrine.md). This slice owns Battles11 and 12, Bedoe and the first playable turn of Battle13. High rigor applies because encounter selection, script returns, party control and save compatibility share one campaign state. Acceptance requires ordinary Continue, movement, interactions and combat, then a replayable field save before the return confrontation. Continue with [Battle13 and the first raft crossing](polca-first-raft.md) for combat, the mayor, Oddler and Luke.

## Play in the prepared checkout

Run `./local/issue1737/play.ps1 zh-CN Cave` or `./local/issue1737/play.ps1 en Cave`, then choose Continue, slot 1. The four starting points use independent player slots per language.

| Start | Continue location | Route |
| --- | --- | --- |
| Cave | Eastern Parmecia, Map70 (17,19) Down | Walk north to Map71, west to Map72 and enter the cave north of (58,50). The cave's (15,26) entrance selects Battle11. |
| Polca | Dark Caves, Map48 (15,11) Down | Leave through (3,12), cross to Polca at Map72 (43,46) and walk east through town. The church offers paid individual resurrection. |
| Bedoe | Mount Volcano, Map52 (23,8) Left | Enter Bedoe at (28,6). Follow the stairways to the king's address and audience, then go to Volcanon Shrine. Return to the king and answer his proposal. |
| Battle13 | Polca, Map13 (30,6) Left | Walk west along the road to the x=24 zone. Advance the confrontation to Gerhalt's recruitment and battle admission. |

Run `./local/issue1737/check-route.ps1 zh-CN` for an independent fresh-slot replay of the six westward steps, confrontation, recruitment and first battle turn. The proof uses the running Godot main scene, its input bindings, projected state, dialogue and audio. The prepared checkout's `local/issue1737/HANDOFF.md` identifies the immutable starting records and private receipts.

## Dark cave aperture projection

**Confirmed** in the pinned source. On the selected Map48 area, plane A positions the actors and
terrain. Plane B starts at (28,33) with target-following mode `$80` on both axes. `LoadMap` uses
`sub_38C0` to position the secondary plane relative to the selected actor, and `csub_458E` refreshes
it after the pre-battle population and follow target change. The original composited pixels and
frame timing remain **Unknown**. [Battle11 admission and plane helper](../../../docs/research/chapters/eastern-parmecia/east-shrine-return-through-battle11-admission.md#plane-b-helper-and-darkness-evidence-boundary)

**Confirmed** in the remake. The old field projection used the modern camera's origin plus the
packed plane offset. At pre-battle text 2483 it sampled B(43,57), block 0, under the target cell.
At the supplied post-victory visit (12,2) it sampled B(40,35), dark block 82. The packed mask centers
on B(37,42), block 128. All 72 cells around the 19×19 mask use the same dark edge block.

For the dual-axis target-following rear plane, the field renderer now places the mask's center cell
at the current rendered target, including motion between tiles. It extends the mask's edge without
changing the area clip, planes' priority passes or main camera. Terrain and pickup-glint occlusion
use the same source cell. Detached scene cameras use their logical plane origins. Once field input
returns, an offscreen target triggers the existing immediate camera reframe. The mounted battle uses
its existing target-relative board projection, and ordinary half-speed parallax still uses the
modern camera.

### Reproduce the aperture check

Use the registered `fairy-woods-v1` gameplay selection with its paired catalog and the unchanged
opening and Witch roles. Build the Debug adapter and load the registered worktree inputs. Prepare a
controlled campaign definition, for example with this start for the south cave entrance.
[Private configuration](../../../docs/operations/local-private-inputs.md#fresh-worktree-setup) ·
[Debug start and commands](../verification/debug-port.md#preparing-a-progression-start)

```json
{
  "formatVersion": 1,
  "controlledBoundary": "Battle11 entrance with supplied campaign flags and initialized party",
  "start": {
    "map": "map-72",
    "player": "entity-0",
    "position": {"x": 58, "y": 50},
    "facing": 1,
    "speed": 32,
    "textSettings": {"messageSpeed": 2, "mouthControl": 0, "viewSpeed": 0},
    "flags": [0, 1, 2, 3, 4, 5, 6, 7, 10, 11, 12, 13, 32, 33, 34, 35, 36,
      37, 38, 39, 42, 43, 44, 45, 74, 80, 384, 385, 411, 501, 502, 503, 504, 505,
      506, 507, 508, 509, 510, 700, 701, 702, 707, 708, 709]
  }
}
```

```powershell
uv run --locked python -B remake/tools/debug_dev.py --port 42476 --run-dir $Run `
  --campaign-field $Start --settings $Preferences
```

- Walk Up into the cave. Sample text 2483 before acknowledging it, then 2486 and 2489. Use the
  ordinary reading and battle actions to reach the first movement decision. On the field, read
  `ReadCaptureState(false, true)` and use `ObserveLayoutRegion`/`ReadLayoutRegion` for a small source
  region around the projected target cell. Compare the target's cell center to the real B pass's
  destination and source texel. At the first battle input, read `MapViewport.ReadTerrainJson` for
  the board's target, source offset, layer priorities and geometry.
- For the post-victory visit, change the start to Map48 (12,2), remove F411 and add F461/F511. Route
  the 19 ordinary moves `Down ×5, Left ×5, Down, Left, Down, Left, Down, Left ×2, Down ×2`.
  Sample at the start and during the walk. The last step enters the west exit and returns field
  input at Map72 (56,46), Down. For the actual outcome boundary, use the south entrance again with
  `debugAutoVictory` enabled only in the disposable preferences and sample the first restored field
  input after F511 is set.
- For ordinary parallax, use Map52 (23,8) with F411 clear and F461/F462/F511/F512 set. Compare the
  same positioned field draw before and after the change. Repeat the cave checks with the actual
  client and draw viewport at 1920×1080 and at maximized size. Use Original at 1080p and HD preference
  at the larger size. These are supplied test states and regular input paths.

**Confirmed** on Godot 4.7.2 Compatibility, in background silent instances. The actual client and
world draw were 1920×1080 or 3586×2115. At texts 2483, 2486 and 2489, the target's center sampled
block 128 at B(37,42) with source alpha 0. The aperture followed the change from target slot 0 to
slot 5 while block 82 continued to draw at the dark edge. The first Battle11 movement decision kept
the baseline 40 actor records, terrain layer offsets and priorities, and the four terrain draw
counts. From the supplied post-victory visit both sizes drew the opening at (12,2) and during the
19-step west exit route. The real Debug Auto Victory result restored field input at (15,23), with
the target cell at y=492 and the same clear source texel. Map52's half-speed plane origin and the
block under the target matched the baseline.

The first entrance attempt omitted F411 and returned ordinary cave input without starting Battle11.
The first wide launch supplied a startup size that the window host restored to 1600×900. The wide
checks use native maximization and measure the client and draw viewport. An intermediate candidate
used the logical B/A position difference. It passed the pre-battle readings, but the first settled
(12,2) sample still drew block 82 while B caught up after loading. On an actual victory, the first
field-input sample placed the target cell center at y=1436 in the 1080p viewport, while the shared
camera was still framed for battle. The final runs exited normally with the same two-object
ObjectDB cleanup warning seen in baseline samples. Original hardware composition, other renderer
backends and the player's visual judgment remain **Unknown**.

## Campaign state

**Confirmed** in the remake. The originating party held 5,033 gold with four dead allies, F510 set and F77 clear. Battle11 defeat returned to its carried New Granseal egress with 2,976 gold after battle earnings and halving. The winning continuation returned to (15,11) Down with 6,233 gold and five dead. The Polca priest charged 10, 140, 120, 100 and 110 gold for their individual resurrections. Battle12's winning return held 7,413 gold with Chester and Slade dead. Its after-script warped to (23,8) Left. The leader's dialogue set F714, and the field init delivered Peter's two lines and set F712.

Peter's activation word remained 4 through Battle12 and arrival at the shrine. The Volcanon scene's zero AI selector cleared bit 2 on the existing party record. The scene caller then set F722 and F711. The king's affirmative answer set F799 on return. Initial Bedoe entry, the king's address and the audience separately set F719, F720 and F721.

On a separate continuation, rescuing the fairy set F711 before the Oddler event. The winning main route left the fairy alone. An independent Battle12 leader defeat after the Polca resurrections returned to New Granseal (11,22) with 2,876 gold. F512, F712 and F714 remained clear. Refusing the king showed his refusal reply with F799 clear. Speaking to him again and accepting set F799. F711 alone cannot distinguish fairy rescue from speaking to Volcanon. At the recorded Battle13 start, Sarah had the first player turn in round 1. Gerhalt was a player-controlled level 13 wolfman with 25 HP at (23,7), and Peter was player-controlled at (21,9). Chester and Slade remained dead. F715 and F413 were set, while F513, F716 and F718 were clear. A different movement or dialogue sequence can advance RNG and change the first actor. The field presentation and battle resources come from the local private package. Exact original presentation timing and hardware parity remain **Unknown**.

## Bedoe king-floor exit

[Issue #2489](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2489) is a Standard
correction at the shared field-entity lifecycle. It covers the same-map exit after the first
address and audience, before Volcanon changes the setup. Map transfer and content selection
reuse their existing rules.

**Confirmed, source.** In the pinned SF2DISASM source, the warp at Map10 (36,55) uses
`MAP_CURRENT` and arrives at (12,6) Down. `ProcessMapEventType1_Warp` returns to the main loop.
`ExplorationLoop` preserves population for map index FF and still calls
`RunMapSetupInitFunction`. The F720 arm of `ms_map10_InitFunction` calls
`MoveEntityOutOfMap` for guards 150–156, which writes the position and destination to
`$7000,$7000`. The earlier address's `HideEntity` also removes the physical slot from the
source identity and follower tables. The original hardware effect of passing an already
removed identity to the position helper remains **Unknown**.
[Source guards and mapping lifecycles](../../../docs/research/chapters/eastern-parmecia/bedoe-king-address-through-first-audience.md#population-and-shared-actor-identities)

**Confirmed, remake.** At the reported exit and in the controlled baseline, F719/F720/F721 were
set and F722 clear. Transfer reached Map10 (12,6) Down and the initializer stopped with
`UnsupportedCapability / program.entity / program-entity` at `byte-57040:1`. The seven
guards still occupied physical records 25–31 with coordinates and destinations at `$7000`.
The address had already removed the mappings the position-only hide would normally resolve.

For a source population, the position-only hide now completes immediately if an exact retained
record is already invisible and off-map, with its slot absent from both the current list and
alias values. A live mapped actor still follows the normal position-only branch and retains its
aliases. Missing identities and slots that have been reused still fail. The focused behavior cases
exercise preserve and rebuild, the admitted selector alias, missing identity and slot reuse in
[`MapEntityLifecycleTests`](../../tests/Sf2.Remake.Engine.Tests/MapEntityLifecycleTests.cs).

### Reproduce the exit check

Use the selected `fairy-woods-v1` gameplay and current display catalog with the
[controlled campaign Debug entry](../verification/debug-port.md#preparing-a-progression-start).
The supplied predecessor uses the ordinary initialized party after Mount Volcano. Peter is
available through F67 and F719 records the completed initial Bedoe entry. F720, F721 and F722
are clear. [Campaign flag sources](../content/campaign-flags-parmecia.md)

```json
{
  "formatVersion": 1,
  "controlledBoundary": "Bedoe before the king's address and audience",
  "start": {
    "map": "map-10",
    "player": "entity-0",
    "position": {"x": 12, "y": 6},
    "facing": 1,
    "speed": 32,
    "textSettings": {"messageSpeed": 3, "mouthControl": 0, "viewSpeed": 0},
    "flags": [0, 1, 2, 3, 4, 5, 6, 7, 8, 32, 33, 34, 35, 36, 37, 38, 39, 40,
      67, 80, 501, 502, 503, 504, 505, 506, 507, 508, 509, 510, 511, 512,
      700, 701, 702, 703, 705, 706, 707, 708, 709, 710, 712, 713, 714, 719]
  }
}
```

For the baseline failing tail, begin at the west stair arrival (26,47) Down with the same flags.
Walk to (29,49) and acknowledge the address 1641–1650. Walk into the marked X33 strip and
acknowledge the audience 1651–1679. After both callers return, approach (36,54) and step Down
onto (36,55). Read the live stop status, program cursor, physical guard projection and story bits.

**Confirmed, native, after the correction.** The same background silent Godot instance observed
all four boundaries below. Source setup and the supplied predecessor select the physical
population. Alias assertions use the engine behavior cases.

| Ordinary input | Observed result |
| --- | --- |
| From the (12,6) predecessor, step Up then Down | The center door enters at (36,54) and exits at (12,6) with F719 alone. Guard records remain visible and field input returns. |
| Walk `Left ×4, Up, Left, Up, Left, Up ×4, Left`, then enter the X33 strip | Reach (29,49) for the address, with F720 set after 1641–1650. The audience reads 1651–1679, sets F721 on return and ends at (36,53). F722 stays clear. |
| From the audience return, step Down to (36,54), then Down again | The same center exit settles at (12,6) Down with F719/F720/F721. All seven retired guard records retain their slots and off-map position. Right reaches (13,6) in ordinary field control. |
| Return by the ordinary stairways to (12,30), step Down then Up | The south exit reaches Mount Volcano (28,7), then rebuilds Bedoe at (12,30). The seven newly populated guard records are hidden by the F720 initializer and no address or audience repeats. Ten Up steps reach (36,15). Down returns to (12,21) and the next Down settles at (12,22). |

The corrected instance exited through ordinary Quit with code 0 and the existing two-object
ObjectDB cleanup warning. The blocked baseline refused the system menu and its owned process
was terminated after the stop was recorded. This check covers the default setup through the
first audience. Later F722 behavior and original hardware timing remain separate.

## Bedoe hatchling observation

**Confirmed** in the remake. The registered #1797 `before-raft.json` slot begins at
Map72 (43,47) with F722/F799 set and F13/F723/F724 clear. Ordinary English Continue can
backtrack through Polca and Mount Volcano to Bedoe at (12,30). The first visit and an
unrescued return both show actors 152 and 153.

- **Flight.** The initial observation used #1966. Talk from (15,6) facing Right delivers
  texts 1680–1685, restores field control and sets F723. Repeat Talk delivers text 1685.
  F724 stays clear through both interactions.
- **Rescue.** With the mounted priority package, move Down from (6,22) onto the $1400 marker
  at (6,23). With F13/F723/F724 clear, the caller enters `cs-5779c`. The adapter starts
  `SFX_JUMP_TIMER_D2` three times at the castle music's Timer B 210. Texts 1686–1689 follow.
  F724 is clear at the last dialogue and set at ordinary input return, with Bowie at (5,22).
  F723 stays clear. Actor 152 is hidden and the hatchling is visible at (16,6).
- **Repeat and fresh entry.** Approach the same marker from (6,22) again. The step settles
  at (6,23) without rescue dialogue. Leave for Mount Volcano and re-enter Bedoe. F724 remains
  set, actor 152 is hidden and the hatchling is visible.
- **Save and Continue.** Backtrack to the established raft-landing checkpoint at Map72
  (43,47) and use ordinary Save. A new host continues that slot with F724 set and accepts
  one Right movement to (44,47).

The previous #1966 rescue run stopped at compiled instruction 12 with
`presentation-unavailable` / `audio-content-unavailable`. The registered priority package
supplies the reviewed command 87 recording. The shared audio adapter resolves the source
name `SFX_JUMP` through the existing command/Timer B selector and groups the two active
PSG slots, tone 3 and noise. Their source is the pinned driver's type-1 `sfx_17` row.
Ordinary playback observations cover the mounted D2 recording and scene return.
[Private audio package](../content/presentation-assets.md#bedoe-audio-package) · [Asset preparation #2001](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2001)

The F13/F724 guards, caller write and fresh population follow the
[source contract](../../../docs/design/synthesis/chapters/eastern-parmecia/bedoe-hatchling-flight-and-rescue.md).
The [later Skreech offer](../../../docs/research/chapters/northern-travel-mitula/mitula-return-and-skreech-recruitment.md)
is a separate F724 consumer.

**Confirmed in a controlled engine start.** Read the same package with `OpeningNewGameReader`
and start Map10 at (6,22), facing Down, with the reader's starting party and F722/F799 supplied.
Submit one south `Move` and service simulation and pending `EntitySpriteReady` requests. With
both guards clear, the first camera wait in `cs-5779c` retains control. With F13 supplied, actor
152 is visible and the move settles at (6,23) without calling rescue or setting F724. With F724
supplied instead, the fresh initializer hides actor 152 and the same move settles at (6,23)
without a rescue call. These starts exercise the flag consumers with supplied state.

### Reproduce the optional routes

Load the [registered private configuration](../../../docs/operations/local-private-inputs.md#fresh-worktree-setup).
Use the existing Debug host and the [registered Bedoe audio package](../content/presentation-assets.md#bedoe-audio-package)
with a disposable external player namespace. Use the existing English input settings and
[catalog selection](pacalon-first-visit.md#continue-after-worktree-cleanup). Copy the registered
`handoffs/issue1797/before-raft.json` into its slot 1. Continue normally and step north into
Polca. Leave Polca east at (31,6) and take the Mount Volcano entrance at (28,6).

For the original #1966 seed cleanup check, load the checkout configuration first and make the
whole existing `local/` temporarily unavailable. Launch the existing Debug build from
`remake/game` with the #1966 package, catalog and seed copy, using an external save namespace and temporary
profile. Continue to Map72 (43,47), press Right once and inspect settled field input at (44,47).
This completed with F64/F722/F799 carried, F13/F723/F724 clear, and the seed copy unchanged.
The build uses the existing assembly under `remake/game/.godot/`; the run created no replacement
`local/`. Restore the original scratch after the process exits.

For rescue, walk eight tiles north and six west from the Bedoe entrance at (12,30) to (6,22).
Press Down once. Advance the four dialogue panels and inspect the audio starts, scene return
and flags. From the return position, press Right then Down to repeat the marker. Leave south
at (12,31) and re-enter from the mountain to inspect the fresh population. Backtrack through
Polca to the raft-landing checkpoint for Save and cold Continue.

For flight, use a fresh Continue from the same seed. In Bedoe use the internal transitions at
(12,20), (45,12), (39,24), (2,46) and (39,55) in order. Approach the fourth transition
from (3,47) via the lower stair. The last transition arrives at (15,6). Face the hatchling,
Talk and advance the dialogue to field control, then Talk again. Read the text IDs, flags
and restored input after each interaction.

## Source and reproduction

Use the [cave admission](../../../docs/research/chapters/eastern-parmecia/east-shrine-return-through-battle11-admission.md), [cave outcome and Polca approach](../../../docs/research/chapters/eastern-parmecia/battle11-outcomes-through-polca-arrival.md), [fairy and mountain admission](../../../docs/research/chapters/eastern-parmecia/polca-fairy-through-battle12-admission.md), [mountain combat](../../../docs/research/chapters/eastern-parmecia/battle12-initialization-and-first-control.md) and [mountain outcomes](../../../docs/research/chapters/eastern-parmecia/battle12-outcomes-through-bedoe-entry.md) for original predicates, source symbols and table operands. The [audience](../../../docs/research/chapters/eastern-parmecia/bedoe-king-address-through-first-audience.md), [Volcanon](../../../docs/research/chapters/eastern-parmecia/bedoe-to-volcanon-audience.md), [king choice](../../../docs/research/chapters/eastern-parmecia/volcanon-return-through-bedoe-king-choice.md) and [return to Polca](../../../docs/research/chapters/eastern-parmecia/bedoe-return-through-battle13-admission.md) own the subsequent contracts.

Extend the preceding chapter's encounter and scene preparation with ordered battle rows 11–13. Regenerate the world, identity icons and both localization catalogs. The private publication has 31 maps, 903 programs and 1,277 selected world messages, 77 names and six entry aliases. The 126,378,910-byte world fits the 128 MiB reader limit. External command 33 uses the reviewed original-driver loop at timer 192. The dark cave follows the target with the secondary plane's aperture, and the mountain scrolls its secondary plane at half speed.

Field recipe 3 on gameplay revision 4 admits ten actor records. Older seven- and nine-member field saves initialize only missing, unjoined members. Existing inventory, names, HP, MP, activation, gold and the two saved RNG words are carried forward. Each prepared replay entry uses an ordinary game save.
