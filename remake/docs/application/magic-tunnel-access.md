# Magic Tunnel access from northern Grans

**Confirmed in the remake.** North at Map66 (40,8) offers unavailable-destination feedback.
The move stops before Map63 admission. Replacing the event alone would hit a second guard
because the selected Map63 serves only Battle00.

[Issue #2921](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2921) covers diagnosis
and design under the [campaign agreement](remaining-campaign-risk-baseline.md). High rigor applies
because field visits, saves and the ending share a map. Implementation and publication remain
separate decisions under [#2435](campaign-optional-area-coverage.md#transition-inventory).

## Reproduce the interruption

The [Galam play report](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2435#issuecomment-7506958786)
records the late position and F999 at `90b2226d`. The observer did not step north. At
`38f0807854637139117d1b89e92e9ef25f1dd205`, resolve [selection.json](../content/metadata/selection.json)
with [read_selection and debug_environment](../../../src/sf2tool/remake_media_selection.py).
All 12 files resolved across gameplay `campaign-ending-peter-staged-v1`, opening `hd-staged-v1`,
entry `witch-v1` and display catalog `campaign-zh-cn-ending-late-search-v1`. Only gameplay
(world, main scenes and six opening inputs) ran through the campaign reader. Gameplay revision is 4.

Use [PrivateExplorationReader.CampaignStart](../../src/Sf2.Remake.Content/Scenarios/PrivateExplorationReader.cs)
with a v1 controlled map load, a nonempty boundary, `map-66`, `entity-0`, (40,8), facing 1,
speed 32, message speed 2, mouth control and view speed 0. Supply only flags
`0,7,32,39,65,67,70,71,76,80,488,515,534,537,538,910,999`. This reduced party passed
reader and membership checks. It does not reconstruct the player's save. In one
[GameSession](../../src/Sf2.Remake.Application/Runtime/GameSession.cs), submit at the current
revision and service sprite requests and simulation waits through the next input.

| Command | Observed result on Map66 |
| --- | --- |
| Start | Revision 1, Walking, PlayerInput at (40,8) facing north |
| Move North | 2, same position and facing, PresentationWait, `field-search` with `FieldSearchWait(Unavailable)` |
| Acknowledge that token | 3, `field-search-closed`, PlayerInput at (40,8) |
| Move West | `movement-requested`, then 18, PlayerInput at (39,8) facing west |

F999 stayed set. No command failed. [Move](../../src/Sf2.Remake.Application/Runtime/Exploration/MapEventDispatcher.cs)
matches the candidate marker before resolving collision. Even on `0xD097`, mask `0x3C00`
gives `0x1000`. Row 0 is an unconditional `warp-frontier` (`map-66-warp-0`).
[ExplorationDispatcher](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationDispatcher.cs)
returns feedback during preview, before validation, fade or transfer. Map50 (27,3) also has
a frontier. Map63 has empty events and entities, null setup and `ms-empty` on load. Map64 is absent.

## What the first visit can reach

**Confirmed in SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.** The [hub tables](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#entrances-four-exits-and-battle-admission)
give six no-scroll rows. Neither entrance tests F999. [Early geography](pre-voyage-optional-locations.md#southern-shrine-and-excluded-connections)
excludes the southern and north-Yeel approaches even with F611. F999 opens Galam's north gate
in another component.

**Confirmed in selected data.** Map66 has the Y0 scroll to Map77. A passable layout path
connects (40,8) to the edge at X57. The [tested X31 scroll](battle38-geshp.md#map77-south-scroll-and-the-geshp-opening)
alone cannot establish that journey.

**Inferred walking routes.** The second column uses selected layouts with
[FieldLayout.Load](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldLayout.cs) and
[OriginalMapTraversal.TryMove](../../src/Sf2.Remake.Domain/Maps/OriginalMapTraversal.cs).
Search four directions from each landing, stopping each branch on the next warp or zone
marker. Ignore actors and scripts. These are candidate inputs for a field implementation.

| Original requests and facing on arrival | First markers and interaction limits |
| --- | --- |
| 66 (40,7) → 63 (37,57) Up. 63 (37,58) → 66 (40,8) Down. | South returns immediately. North 17 steps reaches (37,40). |
| 63 (37,40) → CURRENT (17,2) Left. (17,2) → CURRENT (37,40) Down. | West nine times then South reaches (8,7), the pipe zone. The first west step uses stairs. |
| 50 (27,3) → 63 (8,51) Right. 63 (8,51) → 50 (27,3) Down. | From (27,7), North four times reaches the frontier after the [F999 copy](../../../docs/research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#both-map50-admissions-and-shared-storage) changes (27,6) from `C444` to `0008`. F515 alone leaves it shut. From (8,51), East seven times reaches (15,55) via stairs. |

**Later source interactions.** [Pipe64](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#both-pipe64-scene-directions)
links (8,7) and (10,21) by scripted loads. From (10,21) the layout reaches the other
[bridge switch](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#bridge-toggle-and-layout-lifetime)
at (13,42) and the south side of Claude (21,25). Only this later component offers
[Talk or Arm use](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#talk-and-explicit-item-use-custody-and-result).
F29 clear supplies Claude and his pose. Talk without Arm shows 4177–4178. Talk with a
force-held Arm or Use 117 from (21,26) facing Up can consume it before awakening.
F29 held omits him on fresh entry. No local chest, loose item or description supplies this.
The [Moun pickup](battle33-moun-restoration.md#second-entrance-and-restored-town-managed-consumers)
does not implement recruitment.

## Decision for the next managed candidate

Keep one Map63 and one EndGame route. Derive field permission from a validated field binding.
Duplicating the map would split layout, music and save identity. Map ID, F999 or a battle
route alone would admit the inert board.

1. **Content.** In a successor producer under `src/sf2tool/`, retain the board and visual from
   [connect](../../../src/sf2tool/remake_battle00_content.py). Use [compile_maps](../../../src/sf2tool/remake_exploration_maps.py)
   for population, F29 setups, init, entry flags and four exits. Replace exactly the two
   matching source frontiers with [open_warps](../../../src/sf2tool/remake_battle36_content.py).
   First prove both entrance loops and CURRENT in an unselected candidate. Keep pipe and
   bridge callbacks explicit unsupported boundaries until implemented. No silent passage
   or publication with those stops.
2. **Admission.** In [ExplorationContentReader](../../src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs)
   keep `ReadBonus`, single-route and board-area checks. For a reset route accept either the
   existing inert board or a complete field binding. Require population, both linked setups with
   init and matching exits, zone bindings, entry flags and palette for the latter. Reject partial bindings.
   Carry that result through [ExplorationMapDefinition.BindSetup](../../src/Sf2.Remake.Application/Content/Scenarios/ExplorationDefinition.cs).
   Use the same predicate at start and [MapTransfer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs)
   `Build` and `Apply` (including preview). Today the reader rejects a start and
   `RequireField` rejects either path with `board-only-map` if any route has `ResetAfterBonus`.
   Retain that error for the old board. Check scroll destinations separately since `Scroll` bypasses both.
   Scene loads and battle board installation have their own callers.
3. **Restore.** Version 6 [settled visits](../../src/Sf2.Remake.Application/Runtime/Persistence/SettledFieldSnapshot.cs)
   rebuild through [FieldVisitSnapshot](../../src/Sf2.Remake.Application/Runtime/Persistence/FieldVisitSnapshot.cs)
   and [FieldVisitBindings.Map](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldVisitBindings.cs)
   without starting or transferring. Check the saved body and map population there, including
   the separate `ReloadDefaultEntities` lookup. Compatibility and landing checks alone cannot establish field permission.
   Preserve the wire format. Test with save-eligible New Game carry. Controlled origin fails
   the settled party contract.
4. **Battle authority.** Preserve [BattleEntry](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs)
   exclusions in `Selects` and `Continue(MapLoaded)`. Only [BonusBattleEntry](../../src/Sf2.Remake.Application/Runtime/Exploration/BonusBattleEntry.cs)
   consumes the ending request. [BattleMapLayout.Install](../../src/Sf2.Remake.Application/Runtime/Battles/BattleMapLayout.cs)
   loads the selected setup before cropping (0,12), 32×36. Keep field edits out of that board.
   Preserve [terminal returns](battle00-terminal-design.md#caller-and-return-authority), blocked
   suspend and [battle restore](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleSaveStory.cs)
   requiring a field outcome.

## Acceptance and counterexamples

Use focused private cases in `remake/tests/Sf2.Remake.Engine.Tests/MagicTunnelAccessTests.cs`.

- Drive the table in both directions. Require the next move after each arrival, including
  stepping off and back onto paired triggers without bouncing. Verify both F29 setups, party,
  custody, refuge, music and visible field control. Keep the Map50 door closed without F999.
  Fresh entry clears F256 and rebuilds.
  CURRENT retains population, F256 and working copies while running init. A later pipe load
  can replace the layout while retaining F256. Deriving bridge geometry from F256 fails here.
- Restore a settled visit and walk out without replaying init. Reject the same body against
  the old board, including direct start and transfer attempts. Reject an incomplete variant.
  Keep the existing ending request, crop, combat input and reset with either setup.
- Preserve Battle15 interception on F415 and [all six Map66 unlocks](../../../docs/research/chapters/moun-nazca-grans/granseal-overworld-return-and-battle38-admission.md#independent-ordered-checkbattle-and-stopping-interface),
  including F438/F439. The earlier hub list omits these two. Original CheckBattle can select
  even a completed row. Ordinary Map63 entry never sets F400. If supplied F400, original
  MainLoop can select Battle00 even with F500. Stop that unsupported field case explicitly
  in field admission before consuming the move, and reject that state on start or restore.
  A natural witness would require a separate field outcome design.
  Never attach the ending reset to it.

**Unknown.** Continuous natural access from earlier chapters, ordinary F400 reach, live tunnel
interactions, native presentation and cold Continue remain unverified. Only the Map66 interruption
and recovery above ran in a session.
