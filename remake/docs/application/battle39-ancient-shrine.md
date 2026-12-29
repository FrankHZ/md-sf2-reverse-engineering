# The road to the Ancient Shrine

**Confirmed:** From a local start on Map66, a southward step onto Y28 selects Battle39,
plays its opening and reaches the first action menu. Controlled victory restores walking on
Map66. Paid EGRESS and leader defeat return the party to its recorded Roft refuge. A separate
standalone session exercises the Hydra's physical hit through Bowie's next menu. From local
field starts the party can now enter the shrine, take the Force Sword, open Devil's Head,
recruit Lemon and enter the labyrinth. From the south landing the party can cross either maze layout.
The northern door admits Battle40 when armed. An unarmed party can walk back to the exterior.
[Current campaign publication](campaign-ending-publication.md) ·
[Managed entry](../../tests/Sf2.Remake.Engine.Tests/Battle39EntryTests.cs) ·
[Standalone encounter](../../tests/Sf2.Remake.Engine.Tests/Battle39ContentTests.cs) ·
[Campaign agreement](remaining-campaign-risk-baseline.md)

## Map66 Y28 and the first menu

**Confirmed:** The managed party starts at (25,27) on the Battle38 outcome world with F538 held
and F439, F489 and F539 clear. South attempts the marked tile (25,28). Its zone program sets
F439 and requests the current map. The Map66 scan, ordered 2, 3, 4, 6, 38, 39, selects the
Ancient Shrine approach. With F538 clear, or F538 and F539 both held, the same step leaves
F439 clear. The party can walk south again to (25,29).
[Entry and guard cases](../../tests/Sf2.Remake.Engine.Tests/Battle39EntryTests.cs)

At the opening fade-in, Bowie stands at (8,9), Peter at (9,8), Astral (FOLLOWER_B) at (7,8)
and the F65 Caravan (FOLLOWER_A) at (8,8). With both follower flags held, Zynk (F76) stands
at (8,7) and Lemon (F71) at (63,62). The source positions are observable before follower
motion resumes. The five scene actors use the pinned sprites and positions. Hydra speaks
3029–3032, Dark Gunner speaks 3033–3034 and Hydra speaks 3035. All seven lines resolve in the
paired Chinese catalog with their source speakers and closed portrait windows.
[Pinned opening and population](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/battles/entries/battle39/cs_beforebattle.asm)

The camera reaches (3,18) at speed setting 48. Hydra moves from (8,20) to (8,21).
Chaos Wizard, Evil Bishop, Dark Gunner and Cyclops all move during the concurrent jumps.
After the wait on Cyclops, the script waits 50 ticks. Dark Gunner and Cyclops then each
move up one tile from their observed post-jump coordinates. The camera reaches (3,5),
waits 60 ticks and returns to (3,18). Hydra moves down three tiles and faces up at (8,24).
F489 stays clear through the before hook and load, then the start hook sets it. F539 stays
clear. Confirm opens ActionChoice. A second local start with F489 already held reaches the
same menu without opening a text window.

The field supplies active allies 0 and 7 and reserves 22 and 24. Their HP, MP, items and
active formation positions carry into Battle39 with the party's gold, depot, deals, once
flags and Roft refuge. Zynk and Lemon remain physical followers during the opening with
their join and active flags clear. The encounter mounts all fourteen enemies and their
field and battle-scene resources.
[Formation and inventory](#encounter-and-equipment) · [Geshp return](battle38-geshp.md#geshps-aftermath-and-return-to-map66)

### Reproduce the paired world

Select the pins in [private inputs](#reproduce-with-private-inputs). Set `$battle38Outcome` to
the retained outcome directory including its catalog, main scenes and opening inputs. Set
`$bundle` to the retained Battle39 standalone directory and `$fullText` to the registered
`localization/v1/full-text` directory. Choose a fresh `$candidate` under this checkout's
ignored scratch. Allow 1.5 GiB for two candidates and build files, 2 GiB per process tree
and at least 4 GiB free. Run one reader at a time.

```powershell
. ./local/private-inputs.ps1
uv run --locked sf2 rom verify
uv run --locked python -m sf2tool.remake_battle39_content --world-entry $bundle --base $battle38Outcome `
    --upstream $pinnedSource --canonical $canonicalMapImport --library $library `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" `
    --output $candidate > "$scratch/world-producer.json"
$env:SF2_PRIVATE_BATTLE39_WORLD = $env:SF2_PRIVATE_BATTLE38_WORLD = (Resolve-Path $candidate).Path
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
# From remake/, after the locked Release build of the engine tests.
foreach ($case in 'Battle39EntryTests', 'MarkedSouthernStepArmsGeshpAndPlaysTheOpeningBeforeFirstControl') {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter "FullyQualifiedName~$case"
    if ($LASTEXITCODE) { throw "Failed private case $case" }
}
```

The candidate occupies 510,651,467 bytes in 233 files. Its world is 104,501,066 bytes and
its catalog is 309,126 bytes. Direct comparison found 227 byte-identical inherited files
and four files identical to the standalone placement, scene, terrain and battle scenes.
Within the rewritten pair, the predecessor maps, Battle38 outcome, population and frontiers
compare equal after removing the appended Battle39 route. The additions comprise one
encounter, its source record, three programs (13, 3 and 58 instructions), walking sprite 97,
the Holy Thunder field icon pair, seven translated lines and the Hydra name (enemy 33).
[World producer](../../../src/sf2tool/remake_battle39_content.py)

The first world failed all three cases during admission at `identity-icon.item.18`. The world
reader also checks the merged item definitions. Mounting both existing Holy Thunder rasters
from the Battle39 scene into the field icon table satisfied that reader. The first offline
restore needed a task-local NuGet source mapping to select the fifteen locked archives.
During session verification the guard case passed. The fresh-entry observation initially
sampled Zynk at line 3029, after following had moved him to (9,8). The seen-intro observation
initially read the field after battle load. Sampling at the request itself still saw (25,27).
The final cases check the fresh-entry tile at encounter selection and the conditional positions
at fade-in. The three Battle39 cases and the neighboring Battle38 opening passed on this pair.

## Encounter and equipment

The production private reader admits `TO_ANCIENT_SHRINE` with twelve ally formation positions,
fourteen STARTING enemies, zero AI regions and one point at (8,24). Bowie occupies the first
formation position at (8,9). All fourteen enemies start at their source positions with full HP,
primary and secondary triggers 15, and their source orders. The field reader binds Map66 at
(17,20), width 23 and height 32, to the prepared atlas, blocks, view areas and walking sprites.
The paired scenes resolve body frames and terrain-selected backgrounds and grounds.
[Original initialization](../../../docs/research/chapters/final-confrontations-ending/battle39-opening-and-first-control.md)

| Enemy kind | Body / palette | Walking sprite | Equipped weapon |
| --- | --- | ---: | --- |
| Hydra (33) | 19 / 0 | 97 | — |
| Chaos Wizard (74) | 38 / 1 | 138 | Great Rod |
| Evil Bishop (84) | 42 / 2 | 148 | Great Rod |
| Dark Gunner (65) | 34 / 2 | 129 | Buster Shot |
| Cyclops (31) | 17 / 0 | 95 | — |
| White Dragon (51) | 30 / 1 | 115 | — |
| Hell Hound (29) | 14 / 1 | 93 | — |
| Minotaur (30) | 16 / 1 | 94 | Atlas Axe |

**Confirmed:** Evil Bishop 130 receives bare item 25 from placement word `0x6099`.
Its Great Rod stays equipped, attack is 95 and status is zero. Minotaur 136 receives bare
item 18 from `0x6012`, keeps its Atlas Axe and has 98 attack. The existing AddItem path
strips the placement flags. Both items occupy the second slot. The first reader run stopped
at `identity-icon-binding` for item 18. The producer mounts Holy Thunder's normal and selected
icons from retail-v1. The Battle38 donor supplies both Evil Ring icons.
[Producer](../../../src/sf2tool/remake_battle39_content.py) ·
[Source placements](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/battles/spritesets/spriteset39.asm)

## Hydra's turn

**Confirmed:** Hydra 128 uses the LEADER command set, the ordinary source-order strategy and
MOVE_TO point 0. Its agility of 50 creates one turn entry. Its physical rule grants a
one-in-32 critical with a half-damage bonus and one-in-eight double and counter chances.
Bowie walks six steps south to (8,15) and chooses Stay. The Hydra advances from (8,24)
to (8,22). Bowie goes east once, south four steps and west once, then chooses Stay at (8,19).
During the enemy turns the Hydra strikes Bowie, taking him from 121 to 106 HP. The action
message, physical hit, HP change, result acknowledgement and end of scene occur in order.
The remaining turns settle and Bowie's next Confirm opens ActionChoice.
[Managed actions](../../tests/Sf2.Remake.Engine.Tests/Battle39ContentTests.cs)

**Unknown:** Continuous travel from Geshp's return to Y28, natural victory, natural action
drops or enemy item use, native presentation, previous-chapter save inheritance, save/cold
continuation beyond the tested records and full-campaign release readiness.
[Current publication and save boundary](campaign-ending-publication.md) ·
[Geshp return](battle38-geshp.md#geshps-aftermath-and-return-to-map66) ·
[Original outcomes and Force Sword route](../../../docs/research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md)

## Battle39 settlement and walking control

**Confirmed:** The paired world reader admits a local start at Map66 (25,27) with F538,
the seen opening F489 and the Roft visit F910 held. F439 and F539 start clear. Stepping south
arms F439 and selects Battle39. The party carries 61 gold, a prior drop bit (14), one Evil
Ring in Deals and item 0 in the depot. Active members are Bowie and Peter, with members
22 and 24 in reserve. Each observation starts a separate session.
[Managed outcome cases](../../tests/Sf2.Remake.Engine.Tests/Battle39OutcomeTests.cs)

Bowie moves east from (8,9) and selects Stay at (9,9). On his next turn he steps west and back
east to face right on that tile. One `DebugWinBattle` enters the ordinary victory path.
The after hook is `ms-empty`. The tail rejoins member 0, clears F439 and sets F539 in that order,
then runs the field return without dialogue. Map66 restores the first active member's actual
position plus (17,20) and facing, placing Bowie at (26,29) facing right. An ordinary south
step reaches (26,30). F489, other story flags, joined and active lists, equipment, custody,
gold and the recorded refuge retain their pre-victory values.
[Original outcome, drops and return](../../../docs/research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md)

EGRESS level 1 spends 8 MP at confirmation. Bowie's cast message reveals and is acknowledged
before the return. F439 clears with F539 still clear. The party keeps its gold, recovers MP and
walks west from the recorded Roft church at (21,27), facing right, to (20,27). On the separate
defeat route, Bowie enters with 12 HP. Ordinary turns take him to zero, text 363 plays and
the party recovers at the same church with Bowie at full HP and 30 of its 61 gold. It takes
the same west step. Both returns preserve F489, membership, equipment and item custody.
[Retreat policy counterexamples](../../tests/Sf2.Remake.Engine.Tests/BattleRetreatTests.cs)

The campaign action-drop table binds Evil Bishop 130 to Evil Ring 25 and once bit 15, and
Minotaur 136 to Holy Thunder 18 and once bit 16. Neither the debug victory nor its empty
after grants either item. The standalone encounter still admits its controlled start with
unknown drop custody. Natural Hydra defeat and acquisition of the Evil Ring remain **Unknown**.
[Source drop conditions](../../../docs/research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md#two-conditional-drops-and-actual-inventory)

### Holy Thunder custody

**Confirmed in a controlled managed session.** From the same Map66 approach, Bowie carried
`[199,0,4,127]`. With Minotaur 136 at (9,9) on 1 HP, main seed 123 and Bowie queued before
Peter, Bowie's ordinary physical attack killed the Minotaur, removed its Holy Thunder and
filled slot 3 with bare item 18. Bit 16 was set alongside the earlier bit 14. With Bowie's
pack already full, a separate kill sent one copy to Deals instead.

Both battle Give and Discard listed all four slots after receipt. After two battle record
round trips, a controlled next Bowie turn at (8,9) allowed an exchange with Peter at (7,9).
One branch discarded the herb and traded the Angel Wing while keeping Holy Thunder.
Another traded Holy Thunder for a herb from Peter's full pack. Peter received the next
input, discarded Holy Thunder and retained one copy in Deals through reload.

On a separate branch Bowie used the Wing to retreat to Roft. Field Give exchanged Holy
Thunder with Peter. Field Drop added one copy to Deals. Repeated field restores and a
controlled return to the shrine battle with that party preserved bit 16. Killing the same
Minotaur again added nothing to the party or Deals and returned control to Peter.

Separate file checks used New Game and a fresh restore process. Both the v9/v8 and
v15/v14 battle/field pairs kept bit 16 and one Holy Thunder. The battle record restored
Bowie's full pack. In Roft, Bowie gave Peter the herb and Holy Thunder in turn. The field
record restored both in Peter's pack. Dropping Holy Thunder sent it to Deals and walking
resumed. Active `THUNDR` use remains unavailable.
[Drop and inventory rules](../../tests/Sf2.Remake.Engine.Tests/EnemyItemDropTests.cs)

### Reproduce the outcome

Use the private pins below and the same registered `$fullText` as world entry. Set `$entry`
to the retained Battle39 Y28 candidate and `$bundle` to the Battle39 standalone. Select a
fresh `$candidate` under ignored worktree scratch. Allow 1.5 GiB for two candidate copies
and build files, 2 GiB per SDK process tree and at least 4 GiB free.

```powershell
. ./local/private-inputs.ps1
uv run --locked sf2 rom verify
uv run --locked python -m sf2tool.remake_battle39_content --outcome $entry `
    --upstream $pinnedSource --canonical $canonicalMapImport --library $library `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" `
    --output $candidate > "$scratch/producer.json"
```

For readback after relocation, set `$candidate` and `$bundle` to their current directories.
From `remake/`, use the locked Release build of the engine tests and its artifact directory.

```powershell
$env:SF2_PRIVATE_BATTLE39_OUTCOME = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_BATTLE39_ROOT = (Resolve-Path -LiteralPath $bundle).Path
$env:SF2_PRIVATE_BATTLE39_OPENING_INPUTS = Join-Path $env:SF2_PRIVATE_BATTLE39_OUTCOME 'opening-inputs'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
foreach ($case in 'Battle39OutcomeTests', 'ShrineRosterCarriesPlacedItemsAndBindsTheMap66Battlefield',
    'ReturnFailureRetainsPaymentClosureAndSelectedUnlockChange') {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter "FullyQualifiedName~$case"
    if ($LASTEXITCODE) { throw "Failed $case" }
}
```

The candidate has 233 files totaling 510,651,964 bytes, a net increase of 497 bytes.
231 files compare byte-for-byte equal to the predecessor, including every battle input and all
media. The world (104,501,445 bytes) differs only in the new Battle39 outcome on Map66. It
reuses the existing programs. The catalog (309,244 bytes) adds only the two item names.

The initial three tests stopped at `controlled-initialization` because their local party
omitted the predecessor's new-battle policy. Carrying the policy through entry exposed two
fixture assumptions. Map entry restored a 1/80 HP Bowie to 80, and intervening battle turns
left Bowie facing down after his eastward Stay. The defeat case now enters with a 12 HP
maximum and observes zero HP before recovery. The victory case establishes a right-facing
return through ordinary movement on Bowie's next turn.

## The Force Sword and Devil's Head

On the selected Galam pair, [Modern guidance](../godot/objective-guidance.md#the-ancient-shrine-and-devils-head)
follows the Battle39 approach, shrine passage, actual sword custody and open head through
the ordinary Map28 landing. The next guidance boundary is inside the labyrinth.

**Confirmed:** A managed party walks north from Map66 (33,44) to the shrine exterior on Map41.
It walks through the door at (23,4) into Map42 at (7,14), returns at (23,5) facing south and
takes the next step. The other Map66 entrance at (35,28) depends on the block underfoot.
With F508 clear the westward step lands on that tile. With F508 held, the original layout
copy supplies the warp marker and the same step reaches Map41 (6,14) facing up. Both warp
rows have unconditional selectors. The exit at (6,7) leads into the labyrinth on the extended candidate.
[Original map and event conditions](../../../docs/research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md#map-connections-and-complete-local-data)

On Map42 a local start at (19,20) steps south with F999 held and F901 clear. The four
attraction lines and scripted movement lead to (26,19). The live copy opens (26,18) before
the caller writes F901. Stepping onto that tile uses CURRENT and places Bowie at (39,8)
facing up. He walks to (39,3). Shortcut investigation describes the embedded sword. Menu
Search removes it from the rock and the mandatory-item service places one unequipped item
67 in the recipient's pack. At its acknowledgement prompt F902 is still clear. Two further
lines play before F902 is written and walking resumes. Repeat Search gives lines 424 and
434. A separate extraction at the same target succeeds with F999 and F901 both clear.

The working layout records three distinct changes. Attraction copies the passage tile.
Extraction copies the sword tile before receipt and the 7×6 entrance after acknowledgement.
A fresh load applies the two entrance and passage copies for F901 and only the sword tile
for F902. The changed chest block at (4,3) distinguishes those entrance layouts.
[Managed route and layout comparisons](../../tests/Sf2.Remake.Engine.Tests/ForceSwordRouteTests.cs)

Bowie gives the received sword to Peter. A local head approach carries that party with
F902 and F539 clear. From (6,8) facing up, shortcut investigation gives line 3511 and
menu Search finds the sword in the joined force and gives 3512. Using Peter's actual slot
plays the two-stage opening. F930 is set when Lemon speaks his first line. The paired
Chinese catalog renders 3513–3521, the join message 446 with Lemon's NAME and RDBN CLASS,
and 3522. Joining sets F28 and F60 with room in the active force. Its counted list includes
the new joined member before the active-bit write. F71 is clear during 3522 and held after
the scene. The party takes a westward step with the sword still in Peter's pack, leaves
for Map66 and reenters with the open layout and one Lemon. Wrong facing leaves the head
closed. A previously joined Lemon skips the conversation and the F71 write. An F930-only
reentry also restores the open layout while F28 and F71 stay clear.
[Opening and recruitment order](../../../docs/research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md#map41-opening-and-lemon-recruitment)

At the actual sound waits the managed selector binds battlefield death (116) to Timer B
`BD` under both Intro (9/`C4`, prepared default) and Shrine (35/`BD`, exact match).
Under Witch (10/`C1`) the eight door rumbles select 93/`C1` and the two blasts select
the available 114/`CB`. The join selects 19/`C0`. The mandatory receipt exposes its
result and acknowledgement through the field item service. Item music 27/`C4` is present
in the predecessor. This run observed no separate item-music request.

**Unknown:** Continuous travel from a previous chapter or a natural Battle39 victory,
save/cold inheritance, native playback and audiovisual timing. The labyrinth and the Map54 entrance are described below.

### Reproduce the Force Sword route

Use the registered pins below and the Battle39 outcome candidate as `$outcome`. Provide
a fresh ignored `$candidate` and the registered localization directory `$fullText`. Allow
1.5 GiB for two candidate copies and build inputs, with at least 4 GiB free. The producer
compares the mounted event and program bodies and reuses their prepared map art and audio.

```powershell
. ./local/private-inputs.ps1
uv run --locked sf2 rom verify
uv run --locked python -m sf2tool.remake_battle39_content --force-sword $outcome `
    --upstream $pinnedSource --canonical $canonicalMapImport --library $library `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" `
    --output $candidate > "$scratch/producer.json"
```

From `remake/`, use the locked Release build of the engine tests. After relocation,
set the single bundle variable to the new candidate directory.

```powershell
$env:SF2_PRIVATE_FORCE_SWORD_ROUTE = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
    --artifacts-path $artifacts --filter 'FullyQualifiedName~ForceSwordRouteTests'
```

The 233 files total 510,675,937 bytes, up 23,973 from the outcome. The world is
104,523,315 bytes. It adds the Map41 item event, seven reachable programs and the two
s5 item table provenance entries. Three scene frontiers and the Map41 joined-inventory
lookup gain executable bodies. All 73 maps retain their prepared layouts and population.
The 311,347-byte catalog adds 19 scene/description rows and four names (class 31 and
items 44, 67, 84). The other 231 files compare byte-for-byte equal. All encounter and
presentation members are preserved.

## Inside Devil's Head

**Confirmed:** From a local start at the opened head, the party walks north onto (6,7)
and enters Map28 at (16,30) facing up. Peter and Lemon follow Bowie under F67 and F71.
The party moves west and takes the southern exit back to Map41 (6,8) facing down, then
walks south again. The joined and active lists, story flags and the holder's received
Force Sword survive the trip. [Managed labyrinth cases](../../tests/Sf2.Remake.Engine.Tests/DevilsHeadLabyrinthTests.cs)

Two local starts exercise the actual working-layout zone markers. Walking east from
(27,23) triggers the right-down fall. Walking west from (24,11) triggers the left-down
fall. At callback entry physical slot 0 is still moving. The callback enables entity
updates, waits for X and Y to reach their destinations, then reads the slot's live
facing. Zero selects the right branch. A nonzero byte selects the left branch and its
extra two-tick delay before the jump. Both scenes initialize Bowie by alias, wait for
the jump, delay two ticks, request the falling sound, move diagonally one tile and wait
two more ticks before returning control. In the managed sessions Bowie moves upward during
the jump. The field selector binds sound 88 to Timer B `BD` under Battle Theme 1.
Each landing accepts another step. An authored interaction separately puts alias 0 in
slot 1, keeps the saved interaction facing at zero and changes physical slot 0's facing
to 6 on arrival while its script is still busy. The nonzero branch runs at that point.
[Original callback and scenes](../../../docs/research/chapters/final-confrontations-ending/devils-head-labyrinth-and-battle40-admission.md#default-zone-callback-and-the-two-direction-scripts)

Approaching either (15,15) or (16,15) from the south copies the same 2×2 door from
(34,0) to (15,14). The new block under the attempted step carries the northern warp
marker. On the labyrinth-only candidate the player can dismiss the unavailable-destination
message and walk away. On the Odd Eye candidate this same input reaches the Map54 entrance
at (16,41) facing up. F440 selects Battle40. With F440 clear, the player can walk south
back to Map28. The opened door lasts for this visit. A fresh load restores
the door and applies the separate 4×6 copy from (33,8) to (10,16) if F100 is held.
Opening the door preserves both a held and a clear F100.
[Battle40 opening and first menu](battle40-odd-eye.md#from-the-labyrinth-door-to-the-first-menu)

### Crossing from the south landing

**Confirmed:** On the [selected Galam pair](campaign-ending-publication.md), each session starts
at the open head on Map41 (6,8) with Peter carrying the Force Sword, Lemon in the active force,
and Roft recorded as refuge. North loads Map28 (16,30). All subsequent positions below follow
from ordinary moves, entity updates and scene completions in that session. The shrine visit and
Give have their own [session witness](#the-force-sword-and-devils-head).

With F100 clear, walk north to the broad east–west passage at (16,24). Go east across the
slope and turn north at the crossing (25,23). The western approach via (17,24) and (13,21)
ends at a wall when moving north. The table follows the east route. Each count is a directional
input. On a stair, a horizontal input can also change height.

| Leg | Inputs from the previous endpoint | Settled endpoint |
| --- | --- | --- |
| South landing to east crossing | N6 E9 | (25,23), layer 2 |
| Eastern ascent to north rim | N5 E3 N3 W2 N13 W9 | (17,2), layer 2 |
| Across the upper passages | S6 W1 S4 W2 N7 W6 | (8,6), layer 0 |
| Around the northwest bend to the western lip | N4 W3 S9 E2 S3 W3 S10 | (4,23), layer 2 |
| First west fall | W1 | The marker at (3,23) drops the party to (2,24), layer 0. |
| West side to the inner lip | W1 N4 E5 S1 E5 N5 E1 N3 | (12,12), layer 2 |
| Second west fall and the door | W1, then W1 S5 E6 N1 | The fall lands at (10,13), layer 0. The last north step reaches (15,16) in front of the door. |

At (25,23) three more steps east take the party over the lip at (28,23) and down
to (29,24), layer 0. One step east, five south, five west and five north rejoin the
same (25,23) crossing on layer 2. The witness takes this detour and then finishes the maze.
At (4,20) the outbound party walks south on layer 2. After the first west fall it crosses
the very same coordinates heading east on layer 0.

With F100 held on entry, take N6 E1 N3 W4 from the south landing. At (13,21) walk north
four steps through the copied passage, east three and north one to (16,16). Neither route
requires a flag write inside the maze. From the clear route, north at (15,16) with F440
held opens the door, plays the first Battle40 opening and leads through Confirm to ActionChoice.
Peter retains item 67 and the joined and active rosters survive. From the held route, north
at (16,16) with F440 clear opens the same door and lands at Map54 (16,41). South returns
to Map28 (16,16), with the closed door and held-F100 passage rebuilt. To leave from there,
go S3 E3 S7 and step west off the lip to (17,27). W1 S4 returns to Map41 (6,8), with the
sword, refuge and flags intact. From the south landing itself the Y31 exit is one row below.
[Route and reentry tests](../../tests/Sf2.Remake.Engine.Tests/DevilsHeadLabyrinthTests.cs)

The pinned SF2DISASM movement source reads the selected plane in
`ConvertMapPixelCoordinatesToOffset`. Arrival markers `0x2000` and `0x2400` select
entity layers 2 and 0. Map28's secondary plane is stored 32 rows below the primary plane.
The original step and flag tables own the copies, and `Map28_DefaultZoneEvent` reads
physical slot 0 after arrival. The remake's `FieldLayout.Offset`, `MapEventDispatcher.Move`
and `EntityMotion.Tick` consume the working layout, together with the two admitted fall scenes.
The table records their GameSession result. **Unknown:** The uninterrupted route from an
inherited earlier save, original hardware traversal and timing, and native readability.
[Original callback, tables and transfers](../../../docs/research/chapters/final-confrontations-ending/devils-head-labyrinth-and-battle40-admission.md) ·
[Original layer selection](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/scripting/entity/entityscriptengine_2.asm#L2176) ·
[Selected-pair reproduction](../verification/field-programs.md#devils-head-through-route)

### Reproduce the labyrinth

Use the private pins below, the retained Force Sword candidate as `$forceSword` and a
fresh `$candidate` in this worktree's ignored task directory. Create its parent
`$scratch` first. Budget 3 GiB of scratch for two builds of the candidate, a local
source checkout and locked build inputs. Run one SDK job at a time with a 2 GiB limit.

```powershell
. ./local/private-inputs.ps1
uv run --locked sf2 rom verify
uv run --locked python -m sf2tool.remake_battle39_content --labyrinth $forceSword `
    --upstream $pinnedSource --canonical $canonicalMapImport --library $library `
    --output $candidate > "$scratch/producer.json"
```

The 233 members total 510,722,412 bytes. Only the world changes, growing by 46,475
bytes to 104,569,790. The maps gain Map28 and its prepared visual. Map41's entrance
replaces its old frontier. Eight new programs cover the two branches, common return,
map callbacks and northern frontier. The other maps, shared program bodies, encounters,
catalog and media members match the predecessor.

For relocated readback, set `$candidate` to its current directory. From `remake/`,
use the locked Release build of Engine.Tests at `$artifacts`. Run the private reader
classes in separate processes.

```powershell
$env:SF2_PRIVATE_DEVILS_HEAD_LABYRINTH = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_FORCE_SWORD_ROUTE = $env:SF2_PRIVATE_DEVILS_HEAD_LABYRINTH
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
foreach ($case in 'DevilsHeadLabyrinthTests', 'ThePartyCarriesTheExtractedSwordIntoTheHeadOpeningAndLemonsJoin',
    'FinalListWaitObservesOnlyLastActorAndLogicalAliasDoesNotReplaceRawOne',
    'UnavailableWarpDoesNotCommitFacingMotionFlagsOrRngAndCanBeDismissed') {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter "FullyQualifiedName~$case"
    if ($LASTEXITCODE) { throw "Failed $case" }
}
```

## Reproduce with private inputs

Select the registered US ROM as `$rom`, SF2DISASM at `c834c652b6862bc5679fd7f69a38a7093206efc6`
as `$pinnedSource`, the canonical map import as `$canonicalMapImport`, and retail-v1 at
product-assets revision `bae351a75fe36d1675877ef6af36e4b0ba6cc317` as `$library`.
Set `$battle38` to the retained standalone bundle and `$opening` to the Battle38 outcome
candidate's `opening-inputs`. Only its STATIC_DATA, ENEMY_DATA and ENEMY_GOLD files are read.
Choose a new absolute `$scratch` under this checkout's ignored `local/`.
[Input registration](../../../docs/operations/local-private-inputs.md)

```powershell
. ./local/private-inputs.ps1
uv run --locked sf2 rom verify
New-Item -ItemType Directory -Path $scratch | Out-Null
$start = Get-Content -Raw -LiteralPath "$battle38/start/controlled-start.json" | ConvertFrom-Json
$start.battle = 39
$start.id = 'private-local-battle39-shrine-v1'
$start.evidenceOwner = 'battle39-ancient-shrine'
$start.bridgeBoundary = 'Standalone Battle39 with pre-refreshed Bowie at source formation slot zero.'
$start | ConvertTo-Json -Depth 15 | Set-Content -Encoding utf8 -LiteralPath "$scratch/start.json"
$bundle = Join-Path $scratch 'standalone'
uv run --locked python -m sf2tool.remake_battle39_content --upstream $pinnedSource --rom $rom `
    --canonical $canonicalMapImport --library $library --donor "$battle38/scenes/battle-scenes.json" `
    --controlled-start "$scratch/start.json" --output $bundle > "$scratch/producer.json"
uv run --locked python -m sf2tool.remake_exploration_battles --battle 39 --upstream $pinnedSource `
    --rom $rom --output "$scratch/transport-check" > "$scratch/transport.json"
```

The start retains Bowie's 220 HP, 100 defense, move 6 and seeds 123/456. The six-file bundle
uses 7,483,578 bytes with this Windows start. The separate transport run produced identical
placement, scene and compressed terrain files. In source macro order the 318 placement bytes
match retail `[0x1B63FA,0x1B6538)`. The terrain table selects `[1771940,1772358)`, which
decodes to 2,304 bytes. Keep the standalone directory and producer receipt for world entry.
[Encounter pins](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs)

From `remake/`, use the [locked Release build](../development-and-verification.md#locked-net-workflow)
of the engine tests and its artifact directory. The public run skips these private-input cases.
The three-case private check requires both bundle selections and the shared definitions.

```powershell
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_BATTLE39_ROOT = $bundle
$env:SF2_PRIVATE_BATTLE38_ROOT = $battle38
$env:SF2_PRIVATE_BATTLE39_OPENING_INPUTS = $env:SF2_PRIVATE_BATTLE38_OPENING_INPUTS = $opening
$filter = 'FullyQualifiedName~Battle39ContentTests|FullyQualifiedName~GeshpRosterBindsSourceOrdersEquipmentAndMap66Visuals'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
    --artifacts-path $artifacts --filter $filter
```
