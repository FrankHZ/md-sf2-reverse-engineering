# Dry Stone crossing and Dwarven Village access

[Issue #3045](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3045) covers the
first playable part of the [smithing agreement](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/25f8ff0c885568f37ab78f718e5c4c60af715648/remake/docs/application/dwarven-village-smithing.md#next-candidate-for-the-crossing-and-village).
**Confirmed in an unselected private candidate.** From Map77 (43,42) Left, use the
carried Dry Stone, wait for input and walk West three times. The party enters Map29
at (15,20) Up with the Stone. The smith has dismissible feedback only. Orders, release
identity and selection remain with [#3042](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3042).

## What changed

The [registered predecessor](../application/campaign-ending-publication.md#resolved-content)
at [e04ec80e](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/e04ec80e1f950d03ae4b35a56624a64d5b31ca20)
committed Use and stopped at instruction zero. The next West returned `session-stopped`
([original failure and Depot control](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/25f8ff0c885568f37ab78f718e5c4c60af715648/remake/docs/application/dwarven-village-smithing.md#where-play-stops)).
The [item compiler](../../../src/sf2tool/remake_exploration_items.py) checks the
[USA caller](../../../docs/research/chapters/moun-nazca-grans/roft-to-galam-and-battle36-admission.md#dry-stone-caller-scene-and-changed-layout-lifetime)
including the shared handled return. It leaves F900 inside the program so both uses name item
115 and show 421. Existing commands check the joined carrier, slot and exact word.

The [producer](../../../src/sf2tool/remake_dwarven_village_content.py) replaces only
the Use row and first warp in Map77. It removes their two native stubs and adds 14
programs, Map29, its visual and nine Map29 source entries. The only new native stub is
the smith. The ordinary unavailable interaction intercepts it before program entry.
Reversing these edits in memory reproduced the predecessor world byte for byte, including
the other Map77 routes, zone, Search and Battle37. The separate display catalog was
unchanged except for world text 421, 422, 4175, 2125–2131 and item names 23 and 101.

| Logical member | Predecessor bytes | Candidate bytes | Difference |
| --- | ---: | ---: | ---: |
| Gameplay world | 105,533,749 | 105,609,077 | +75,328 |
| Display catalog, separate then bundled | 362,446 | 363,441 | +995 |
| Gameplay directory including bundled catalog only on candidate | 660,195,271 | 660,634,040 | +438,769 |

The candidate has 260 files. All 258 other gameplay members compared byte-equal with
different file identities. The writer stayed within the existing 16 MiB growth cap.

## Managed play

[Short controlled starts](../../tests/Sf2.Remake.Engine.Tests/DwarvenVillageAccessTests.cs)
use the production reader, New Game party data, seeds 123/456, 60 gold and joined
0/7/22/24 with 0/7 active. The tests supply flags, positions and inventory before starting
each session. The [USA village tables](../../../docs/research/chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md)
are the comparison source. Text checks cover English and zh-CN resolution. The candidate
catalog read without diagnostics.

- Reserve 22 slot 0 succeeded. Depot only, empty slot and stale word could not trigger
  the program. Wrong position or facing gave the shared `field-no-effect` and kept input.
  After 421, F900 preceded rumble, quake 1, wait 60, boost and two three-pulse flashes
  around the copy from (1,1) to (42,42). The block went from `C086` to `0004`.
  Wait 60, quake 0 and wait 60 returned control. Save was busy during speech and cues.
  Repeat gave 421 then 422 and kept the live layout. After settled restore the three
  steps entered the village and North moved to (15,19).
- Compared all 18 ordered warp rows against the checked canonical import, including
  coordinates, facing, destination, mode and 22 trigger tiles. The two areas play cue 37.
  The prepared tileset 77 has two 20-tick phases over 32 tiles starting at 768.
  Phase 0 replaces blocks 33/105 and phase 1 replaces 33/43/105 over the static atlas.
  The reader bound both and the phase clock wrapped at tick 42.
- Walking from (9,10) entered (40,10), stepped southwest to (39,11) and returned
  via (40,10) to (8,10). CURRENT kept population, working chest, F300 and clear F80.
  Both this transfer and fresh exits healed a wounded leader and took 25,000 steps to
  4,999 including the move. The next stair transfer floored the count at zero.
  Scrolling West from Map76 (1,22) reloaded the open crossing, kept the wound, F300
  and clear F80, and spent just one step.
- North from (28,1) and South from (15,20) reached Map77 (41,42) Down. Rebuild set F80,
  cleared temporary flags and loaded the open crossing. East worked and two West steps
  reentered with opened chests and held reward flags. F437 instead intercepted the exit
  for Battle37. The first visit reached dialogue. With F487/F537 the repeat consumed
  F437, skipped the intro and took Confirm at battle Movement.
- Talk reached 131–134 including both walkers, resolved 2125–2131 and returned movement.
  Feedback at 128 closed without changing packs, custody or gold. Map29 has no
  `2800` counter marker. The block west of 130 did not allow Talk through it.
  From (59,11) Up, shop 28 offered Roft's six items, charged for one Herb and returned
  walking input. At 129 failed Record kept Map38 and clear F399. Successful Record set
  F399 and Map29. After restore, walking out through the northeast stairs and using
  paid Egress landed back at (55,10) Up. West worked.
- Search facing (54,9) returned 427/4175. The White Ring (7,2), Healing Water (18,18)
  and Demon Rod (44,19) produced receipts with F193/194/195 respectively. All packs full
  kept each reward available until a drop. With only the leader full, ally 7 received
  each reward. Settled restore kept the opened chests and inventory. Search again
  returned empty and West worked.

Initial checks assumed cardinal facing on a diagonal step, one extra North before the
northeast transfer and party object identity across feedback acknowledgement. Corrected
the checks against [motion](../../src/Sf2.Remake.Domain/Maps/EntityMotion.cs), landing
coordinates and the actual resources. The affected cases passed on retry.

## Reproduction and save boundary

Use [controlled setup](../development-and-verification.md#locked-net-workflow) from the
checkout root with the four registered roles, clean SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`, the checked USA canonical import, retail
preparation and full-text source. Use a fresh absolute ignored task directory, an isolated
operator run and one 2 GiB Windows Job at a time. Use the
[Job launcher](../application/campaign-ending-publication.md#reproducing-the-readback)
with the locked worktree Python, setting `PYTHONPATH` to the absolute checkout `src`.
For the producer pass the following executable and argument list to the same suspended
process launcher in place of its SDK invocation. Save stdout as the sibling `producer.json`.

~~~powershell
$producer = @('uv', 'run', '--locked', '--with', 'pillow==11.3.0', 'python', '-X', 'utf8',
    '-m', 'sf2tool.remake_dwarven_village_content', '--upstream', $upstream,
    '--output', "$task/candidate")
$env:SF2_PRIVATE_DWARVEN_VILLAGE_WORLD = "$task/candidate"
~~~

Use SDK 10.0.405 from `remake/`, locked restore and Release build of
[engine tests](../../tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj)
with the same isolated artifacts path and one build node. Run `dotnet test` on that
project with `--no-restore --no-build -c Release`, the same artifacts path and
`--filter FullyQualifiedName~DwarvenVillageAccessTests`. Require no skips. Those
cases use in-process snapshot round trips.

**Separate cold check.** Use the [temporary managed caller setup](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/25f8ff0c885568f37ab78f718e5c4c60af715648/remake/docs/application/dwarven-village-smithing.md#repeat-the-entry-check)
and [composition test pattern](../../tests/Sf2.Remake.Engine.Tests/CompositionSaveTests.cs).
Read one world per process. For the predecessor use its registered pins, `CheckBase`
and empty Mod selection. For the closed candidate check the world against a separate
private digest frozen after direct comparison. Use the unselected reader, then bind a
test-only `village-3045-review-v1` composition with no Mods on the admitted provenance
in the temporary caller. Preserve all definitions, starts, scenes, rules, field services
and save recipe. The shipping selector always assigns the published base ID.

1. In separate writers capture settled slot 1 at the closed predecessor bank, the candidate
   bank after Use and the candidate ring chest after Search from (7,3) Up with F80
   clear and F300/F900 set. Encode `FieldSnapshotRecord` with sequence 1 and Unix epoch
   through `OpeningSaveJson`. Keep these disposable records isolated.
2. Fresh processes used `SaveRecordRestore` with matching definitions. Recapture was
   byte-identical for each. West stayed blocked on the predecessor. The restored candidate
   crossed into Map29. The ring visit retained F193/F300 and clear F80, returned empty
   on Search and stepped West. Each foreign pairing failed with `save-composition-mismatch`.

**Unknown** here are native playback, the continuous-voyage combination, natural progress
from the mine and player-profile migration. No UI, save format, installed selection or
Mod changed. The candidate remains private for independent review and the smith service.
