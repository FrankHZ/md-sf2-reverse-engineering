# Ancient Tower, Creed's church and Battle41

**Confirmed** in the private candidate. From a controlled post-Odd Eye position on Map54,
the party walks north into the Ancient Tower. Separate local visits cover the internal
stairs, Creed's first conversation, repeat services and the zone that arms Battle41.
The player can leave the service, record a save and resume walking. From a local tower
stair, an armed party meets Reaper and reaches the first action menu. A separate standalone
start returns control after a Demon hits Bowie. Controlled Battle41 victories restore walking
on Map56. Paid EGRESS returns the party to its current church at the tower or Roft. From a local
Map56 start the party can also enter Map60, use its stairs and return to Creed's floor. The formally selected
package ends at Battle31. [Campaign boundary](remaining-campaign-risk-baseline.md) ·
[Original map, scripts and admission](../../../docs/research/chapters/final-confrontations-ending/ancient-tower-ascent-creed-and-battle41-admission.md)

## Entering and traversing the tower

The north step from Map54 (16,1) lands at Map56 (16,48) facing up. Peter retains the
Force Sword, Lemon remains joined, and the party retains its active list and 61 gold.
Creed occupies (42,39) facing up with sprite 212, alongside the normal follower population.
A west step followed by the southern marker returns to Map54 (16,1) facing down. The
party can walk south and return to the tower. Fresh entry clears temporary flag 257
and retains the supplied F903. Roft remains the recorded refuge on arrival.

The first view area has main-plane parallax (256,256) and rear-plane parallax (128,64).
The first paired session refused entry with `field-view-profile` because the logical
view's rear Y multiplier excluded 64. With that multiplier admitted, the landing has
logical main Y 15,360 and rear Y 3,840. The two side areas have unit parallax. These are
managed logical view coordinates. [View runner](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationViewRunner.cs)

| Ordinary movement from a local visit | Observed destination and return |
| --- | --- |
| East from the sloping tile at (40,48) | Arrives at (41,35) facing right. Step east and back west to reach (41,47) facing left. The actor slots, aliases, sprites and F257 survive. |
| North from (15,36) | Arrives at (42,62) facing up. South reaches (15,36) facing down. |
| North from (16,24) with F441 clear | Arrives at (43,40) facing up. All three Creed flags remain clear. South reaches (16,24) facing down. |

Direct comparison covers all fourteen authored warp rows, including the paired side
stairs and both columns of each central stair. Twelve use CURRENT and preserve the
visit. The Y49 exit rebuilds Map54. The exploration-only predecessor stops at the Y5
exit. The [stairway candidate](#the-map60-stairway) connects it to Map60.

## Conversation, Record and the encounter guard

| Player action | Result in the session |
| --- | --- |
| Talk from (43,39) facing west with F903 clear | The seven lines 3604–3610 run with speakers Creed, Peter, Creed, Creed, Bowie, Creed and Creed. Creed faces east, Bowie and Peter face west. The paired Chinese catalog resolves NAME7 to Peter and LEADER to Bowie. F903 is clear through 3610. |
| Reach Creed's service offer | F903 is set. Both 3611 and 3612 resolve in Chinese with Creed as the event speaker. Leaving Church returns walking control with F441 and F904 clear and the Roft refuge still selected. A second Talk begins with 3611. |
| Request Record on the repeat visit | Roft remains selected while publication is pending. Successful publication through the field save codec selects Map56. The decoded record lands at (42,38) facing down. The player can immediately step east. |
| Approach the marked (43,40) from (43,39) | After Talk the zone arms F441 and latches F904 without repeating dialogue. On a zone-first visit it runs 3604–3610 before setting F903, F441 and F904 and returning to walking. The zone skips Church. Held F904 leaves missing F441 and F903 clear. |
| With only F441 of the three Creed flags held, move south from (42,40) | The CURRENT warp targets (15,24). The connected candidate selects Battle41. The earlier exploration-only package reports `battle-entry-unavailable` here. |

**Unknown** for this visit are continuous travel from Battle40 victory, inherited saves, cold Continue and native
presentation. [Tower exploration cases](../../tests/Sf2.Remake.Engine.Tests/AncientTowerExplorationTests.cs) ·
[Late campaign flags](../content/campaign-flags-late-campaign.md#ancient-tower)

## From the tower stair to the first action menu

**Confirmed** in the pinned source. The CURRENT stairs at (42,41) and (43,41) target
(15,24) and (16,24) respectively. The Map56 row matches Y24 at any X when F441 is
held. F541 consumes F441 on that selection. F491 independently guards the before
and start hooks. The before program loads Map56 and the source scene population.
The start wrapper sets F491 before dispatching the empty start. [Original opening and guard order](../../../docs/research/chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md)

**Confirmed** in managed sessions reading the connected world and its Chinese catalog.
The local starts supply Bowie and Peter as active, Lemon as joined, a Force Sword in
Peter's pack, 61 gold and Map56 as the church refuge. The tests supply F441 independently
of F903 and F904. A separate Church session on this same candidate obtains the refuge
through Record.

| Ordinary input or opening cue | Observed session state |
| --- | --- |
| South from (42,40), armed and unseen | The Y24 destination selects Battle41 before the exploration landing is installed. The scene places Bowie at (17,24), Peter at (16,24), FOLLOWER_B at (15,24), Lemon at (14,24) and the F76 follower Zynk at (13,24), all facing right. Reaper uses sprite 99 at (16,6) facing down. |
| Line 3083 | The camera is at (12,21) and battle theme 3 is selected. All five FieldTextWaits 3083–3087 resolve in zh-CN without fallback. All use speaker 128 with flags 0. The window modes are single, single, continued, continued and single. The portrait window stays closed and sprite 99 selects speech 74. |
| Between lines 3083 and 3085 | Bowie faces up. The session waits for the scrolling camera and reaches (12,4) by 3084. Reaper moves south while the script waits on Reaper's own slot. At 3085 he stands at (16,8) facing down. |
| Finish 3087, then Confirm at movement input | F491 stays clear through the before scene and into the battle load. At first control F491 is set, F441 remains held and F541 is clear. Confirm opens ActionChoice. Joined and active members, follower flags, carried items, gold and the refuge survive entry. |
| South from (43,40) with F441 and F491 | The (16,24) destination admits Battle41 and reaches its first menu without dialogue. A completed repeat with F541 also held selects the same battle, preserves F541 and consumes F441. |
| South from (43,40) with F441 clear | The party lands at (16,24) and can walk south to (16,25). |

Natural victory, predecessor-save inheritance, cold Continue and native
opening presentation remain **Unknown**. [World entry cases](../../tests/Sf2.Remake.Engine.Tests/Battle41EntryTests.cs)

## Victory and church return

**Confirmed** in the pinned source. The defeated and after hooks both select
`ms_Empty`. Victory selects join member 0, clears F441 and sets F541. With a
battle origin of (0,0), the first active member supplies the field return
position and facing. The action-drop table lists one Battle41 row, source slot
129, Holy Staff 97 and once bit 18. [Original outcome and drop evidence](../../../docs/research/chapters/final-confrontations-ending/battle41-outcomes-and-ancient-tower-stairway.md)

**Confirmed** in separate managed sessions. Each starts on Map56 at (43,40)
with F441 and F491 held and enters through the ordinary south stair. The party
carries Peter's Force Sword, 61 gold, prior drop custody and the selected church.

| Player action | Result and next input |
| --- | --- |
| Bowie moves one tile north to (16,25) and chooses Stay | Demon Master slot 135 moves from (19,12) to (17,12). Slot 130 completes its action at (16,7). After enemy movement finishes, Peter can confirm his position and open the action menu. |
| First victory | Bowie moves two tiles north and three east from (16,26), then chooses Stay. At the next player movement input, one `DebugWinBattle` runs the empty after program and join 0. The party returns to (19,24) with its first active member's battle facing and steps east to (20,24). F441 clears and F541 sets. |
| Repeat with F541 held | Entry consumes F441. One controlled victory skips the after program, processes join 0 and returns the party to its first active member at (16,26). An east step reaches (17,26). |
| EGRESS 1 with the tower refuge | Bowie spends 8 MP before the message reveal. Acknowledgement and effect completion return control at Map56 (42,38) facing down. An east step reaches (43,38). |
| EGRESS 1 with the Roft refuge | With the visited-Roft flag F910 held, the same spell and payment return the party to Map38 (21,27) facing right. A west step reaches (20,27). Both unfinished retreats retain F441 and leave F541 clear. |

Both victories preserve F491, F903, F904, joined and active membership, ally
inventories, gold, the current refuge, drop bits, Deals and depot contents.
The campaign definition binds slot 129 to Blue Shaman carrying equipped item
word 225. Rare Holy Staff 97 resolves through the paired Chinese catalog.
The controlled victory grants no staff and leaves once bit 18 clear. The
standalone roster still loads with its original start and unspecified custody.
[Outcome cases](../../tests/Sf2.Remake.Engine.Tests/Battle41OutcomeTests.cs) ·
[Standalone roster](../../tests/Sf2.Remake.Engine.Tests/Battle41ContentTests.cs)

The original outcome candidate and the later Battle00 terminal candidate reproduce
this north step with their own opening inputs and seeds 123/456. Before the fix,
both stopped at `AiMovementRules.Approach` with `ai-move-path`. Slot 130
(Demon Master, Mage MOV 6) follows slot 128 at (17,7) with commandset 9 and
orders 128/255. After its earlier commands fail, MOVE2 scores both Bowie and
Peter at 255 on the restricted grid and selects Bowie. On the unrestricted
budget-128 grid built from Bowie, the mover and its four neighbors read `FFFF`.
Its legal stop grid still has cost zero at (16,7). Slot 135 also scores Bowie
at 255, but its reverse cost is 97 and its legal move costs four. Both candidates
now reach Peter's menu through the ordinary turn. [Enemy pursuit rule](../domain/gameplay-rules.md#source-enemy-pursuit)

The repeat return's southern
neighbor (16,27) is blocked in the field layout. The eastward steps above
exercise walking on legal tiles. Natural full victory, natural drop delivery,
Battle41-specific defeat and Wing, inherited saves, cold
Continue and native outcome presentation remain **Unknown**.

## The Map60 stairway

**Confirmed** with the paired private reader and ordinary movement in managed sessions.
At Map56 (16,6), a north step onto the Y5 marker brings Bowie, Peter and Lemon to Map60
(57,24) facing up. South reaches (57,25). The next south step crosses the Y26 marker
and returns to Map56 (15,6) facing down. Creed is back at (42,39) facing up, and Bowie
can walk south to (15,7). Both fresh entries preserve the joined and active lists,
Peter's Force Sword, 61 gold and the tower refuge. The north crossing clears visit flag
F257 and keeps the persistent flags. A separate Creed visit on this candidate reaches Record.

| Ordinary movement from a local Map60 start | Result |
| --- | --- |
| From (62,9), south onto (62,10), then north onto (14,1) | The first stair lands at (14,2) facing down. The return lands one column west of the start at (61,9) facing up. North reaches (61,8). |
| From (1,8), north onto (1,7), then south onto (1,30) | The background-floor stairs land at (1,29) facing up and (1,8) facing down. South reaches (1,9). Both floor visits retain F257 and the party. |
| From (4,53), west with F999 clear | (3,53) is ordinary floor. Bowie steps onto it and back east. |
| From (4,53), west with F999 held | (3,53) now sends Bowie to (39,26) facing left. West descends diagonally to (38,27) facing down-left. East re-enters (39,26) and the exact stair wins before the wildcard Y26 exit. Bowie arrives at (3,53) facing right and walks east. |

Fresh Map60 entry was exercised with F999 both clear and held. The two destination
rectangles at (12,52) and (1,52) contain the base words when clear and the words from
(12,57), 4×4, and (1,57), 4×3, when held. All 28 destination words were checked.
The exact CURRENT round trip keeps the working layout, F257, F999 and the party.
[Session cases](../../tests/Sf2.Remake.Engine.Tests/AncientTowerStairwayTests.cs)

Direct comparison with the pinned source accounts for all 23 Map60 warp rows. There
are 24 runtime events because the Map58 request has two flag branches. The clear
branch still targets 58, the held branch still reaches `map-60-switched-58`, and
the Map57 exit remains in place. The only new Map60 transfer is source row 22,
runtime event 23. Event 22 still takes (53,17) to (47,19) on the current map.
The seven areas, twenty CURRENT rows, setup and prepared presentation are inherited.
**Unknown** at this boundary are continuous traversal from a natural Battle41 victory,
native stairway presentation, inherited saves and final-chapter play in the 57/58/59
receivers through Battle42/43. [Original rows, copies and receivers](../../../docs/research/chapters/final-confrontations-ending/battle41-outcomes-and-ancient-tower-stairway.md#all23-warps-and-direct-receiving-interfaces)

## Reaper's attack

**Confirmed** in a controlled authored encounter. After the player chooses Stay, a
Reaper-profile hit deals damage, shows the confusion notice and writes MUDDLE 2.
The surviving ally takes its confused turn and the player regains control. The standalone
reader binds this profile to slot 128. Native presentation remains **Unknown**.
[Physical rule, source and session evidence](../domain/gameplay-rules.md#reapers-physical-muddle)

## Standalone Battle41

**Confirmed** in a managed session with one pre-refreshed Bowie. The reader admits
`OUTSIDE_ANCIENT_TOWER` with the Map56 crop at (0,0), size 32×36, and the complete
48×48 terrain table. It binds 12 formation positions, 20 starting enemies, five
rectangular regions and the AI point (17,7). All regions start clear. The first 17
enemies use region pair 15/15. Slots 145–147 use 0/4, 2/3 and 1/15 respectively.
Slot 143 follows slot 144. Seven species have battle frames and field sprites. Reaper,
Blue Shaman and Demon Master equip the Battle Sword, Holy Staff and Mystery Staff.
Reaper's agility of 57 gives it one entry in the round. The tower exterior uses
background and ground 7. [Source roster and activation](../../../docs/research/chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md)

From (16,26), Bowie moves north twice, east three times and chooses Stay. Next he
moves east three times, north twice and chooses Stay at (22,22). The Demon in slot
144 lands a physical hit for 9 HP. After the action and result messages, Bowie has
211 HP and Confirm opens his action menu. In the authored spell yard, the admitted
Chaos Dragon casts SNOW 2 and returns control after the damage result.
Natural victory, inherited saves and native Battle41 presentation
remain **Unknown**. [Session cases](../../tests/Sf2.Remake.Engine.Tests/Battle41ContentTests.cs) ·
[SNOW ranks and resistance](../domain/gameplay-rules.md#chaos-dragons-snow-2)

### Prepare and read the standalone

Use the retained Battle40 standalone as `$prior` and the Ancient Tower exploration
candidate's `opening-inputs` directory as `$opening`. The session reads only its
STATIC_DATA, ENEMY_DATA and ENEMY_GOLD documents. Select the pinned source, canonical
map import and prepared library described below. Use a fresh absolute directory under
this checkout's ignored `local/` for `$scratch`. From the repository root run

```powershell
. ./local/private-inputs.ps1
$rom = Join-Path $env:SF2_SHARED_INPUT_ROOT 'roms/sf2-us.bin'
uv run --locked sf2 rom verify --rom-path $rom
if ($LASTEXITCODE) { throw 'Retail ROM verification failed' }
New-Item -ItemType Directory -Path $scratch | Out-Null
$start = Get-Content -Raw -LiteralPath "$prior/start/controlled-start.json" | ConvertFrom-Json
$start.id = 'private-local-battle41-ancient-tower-v1'
$start.evidenceOwner = 'battle41-ancient-tower'
$start.bridgeBoundary = 'Standalone Battle41 with pre-refreshed Bowie at source formation slot zero.'
$start.battle = 41
$start | ConvertTo-Json -Depth 15 | Set-Content -Encoding utf8 -LiteralPath "$scratch/start.json"
$bundle = Join-Path $scratch 'standalone'
uv run --locked python -m sf2tool.remake_battle41_content --upstream $pinnedSource --rom $rom `
    --canonical $canonical --library $library --donor "$prior/scenes/battle-scenes.json" `
    --controlled-start "$scratch/start.json" --output $bundle > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Battle41 preparation failed' }
```

The six files total 7,571,345 bytes with the 1,111-byte Windows start. The producer
receipt pins the placement and scene exports. Encoding the header, all entity rows,
regions and point using the pinned `sf2macros.asm` and `sf2enums.asm` reproduces
ROM bytes `$1B66EE..$1B68B0` (end exclusive). The 318 compressed terrain bytes
match the ROM range in the receipt. The six-file directory and its sibling
`producer.json` supply the encounter used by the connected world. For readback, point `$bundle` at the
retained directory. This step uses the [locked Release build](../development-and-verification.md#locked-net-workflow)
of Engine.Tests, with `$artifacts` set to its build root. From `remake/` run

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_BATTLE41_ROOT = (Resolve-Path -LiteralPath $bundle).Path
$env:SF2_PRIVATE_BATTLE41_OPENING_INPUTS = (Resolve-Path -LiteralPath $opening).Path
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
    --artifacts-path $artifacts --filter 'FullyQualifiedName~Battle41ContentTests'
if ($LASTEXITCODE) { throw 'Battle41 session readback failed' }
```

## Prepare and read the paired candidate

Use the retained [Odd Eye outcome](battle40-odd-eye.md#reproduce-the-outcome-candidate)
as `$base`, including its own `opening-inputs`. Select SF2DISASM at
`c834c652b6862bc5679fd7f69a38a7093206efc6` as `$pinnedSource`, the registered map
import as `$canonical`, and the prepared retail-v1 library from product-assets
`bae351a75fe36d1675877ef6af36e4b0ba6cc317` as `$library`. Use the registered
full-text locale as `$fullText`. Choose an absolute, fresh `$scratch` under the
current checkout's ignored `local/`. Budget about 520 MB per candidate and 2 GiB for
two candidates and verification outputs. [Private input selection](../../../docs/operations/local-private-inputs.md)

```powershell
# From the worktree root
. ./local/private-inputs.ps1
New-Item -ItemType Directory -Path $scratch | Out-Null
$candidate = Join-Path $scratch 'candidate'
uv run --locked python -m sf2tool.remake_battle41_content --base $base `
    --upstream $pinnedSource --canonical $canonical --library $library `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" `
    --output $candidate > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Ancient Tower preparation failed' }
```

The candidate has 237 files totaling 518,420,307 bytes, a net addition of 57,870 bytes.
The world rewrite is 104,800,566 bytes and its paired catalog is 317,030 bytes. The
other 235 files compare byte-for-byte. Direct world comparison preserves all 40
encounter bindings, earlier outcomes, other map data and existing media. The delta
opens the Map54 north exit, retires its obsolete frontier program and adds Map56, its
view resource, ten pinned source references and nine programs with 61 top-level
instructions. The sole new native call belongs to the Y5 frontier. Music uses the
existing 33/C0 and 34/BD bindings, and Creed uses the existing portrait 37. The
catalog adds exactly the nine reached lines. [Producer](../../../src/sf2tool/remake_battle41_content.py)

Keep the exploration-only candidate and its producer receipt together for world entry. For
readback, `$candidate` can point to a relocated copy of the whole directory. From
`remake/`, use the [locked Release build](../development-and-verification.md#locked-net-workflow)
of Engine.Tests with `$artifacts` pointing to its build root.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_PRIVATE_ANCIENT_TOWER = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
    --artifacts-path $artifacts --filter 'FullyQualifiedName~AncientTowerExplorationTests'
if ($LASTEXITCODE) { throw 'Ancient Tower session readback failed' }
```

## Prepare and read Battle41 world entry

Use the exploration-only tower candidate as `$base` and the standalone directory as
`$bundle`. Select the same pinned source, canonical import, prepared library and locale
as above. From the worktree root, choose a fresh ignored `$scratch` and run

```powershell
. ./local/private-inputs.ps1
New-Item -ItemType Directory -Path $scratch | Out-Null
$candidate = Join-Path $scratch 'candidate'
uv run --locked python -m sf2tool.remake_battle41_content --base $base --world-entry $bundle `
    --upstream $pinnedSource --canonical $canonical --library $library `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" `
    --output $candidate > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Battle41 world entry preparation failed' }
```

The 241 files total 525,945,893 bytes, a net gain of 7,525,586 bytes. The 235 inherited
files outside world/catalog compare byte-for-byte with the base. The four new encounter
members match the standalone placement, scene, terrain and battle scenes. All 40 earlier
encounters and their outcomes, Map56 layout, entry flags, Church, fourteen warps and
the Map60 frontier compare equal. The world adds the Map56 route's before/start/load
bindings, two new programs with 44 top-level instructions, one source and walking
sprites 99 and 117. The Chinese catalog adds the five lines and three missing names
(35, 53, 85). All seven species names match the registered names.

Keep the complete candidate and its sibling receipt for Battle41 outcome work.
To read a relocated pair, set `$candidate` to its new directory. From `remake/`,
use the locked Release build above. Run the three consumers separately.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_BATTLE41_WORLD = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_ANCIENT_TOWER = $env:SF2_PRIVATE_BATTLE41_WORLD
$env:SF2_PRIVATE_BATTLE41_ROOT = (Resolve-Path -LiteralPath $bundle).Path
$env:SF2_PRIVATE_BATTLE41_OPENING_INPUTS = Join-Path $candidate 'opening-inputs'
foreach ($case in @('Battle41EntryTests',
    'AncientTowerExplorationTests.TalkTurnsTheActorsAndOffersChurchWhileOnlyRecordChangesTheRefuge',
    'Battle41ContentTests.TowerExteriorLoadsItsBoardRosterOrdersAndEquipment')) {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter "FullyQualifiedName~$case"
    if ($LASTEXITCODE) { throw "Battle41 readback failed for $case" }
}
```

## Prepare and read the Battle41 outcome

Use the retained world-entry candidate as `$base` together with its sibling
producer receipt. Select the same pinned source, canonical import and full-text
locale as for world entry. From the worktree root, choose a fresh, absolute
`$scratch` under this checkout's ignored `local/` and run

```powershell
. ./local/private-inputs.ps1
New-Item -ItemType Directory -Path $scratch | Out-Null
$candidate = Join-Path $scratch 'candidate'
uv run --locked python -m sf2tool.remake_battle41_content --outcome $base `
    --upstream $pinnedSource --canonical $canonical `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" `
    --output $candidate > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Battle41 outcome preparation failed' }
```

The 241 files total 525,946,329 bytes, a net increase of 436 bytes. Direct
comparison of all 239 inherited files outside the world and catalog includes
the opening inputs, media and Battle41 encounter transport. The 104,814,972-byte
world differs only in Map56's added outcome. It reuses the empty hook, ordinary
defeat and field return programs. The 317,722-byte catalog adds only the
registered `name.item/97` row.

Retain the complete candidate and sibling receipt for the Map60 stairway.
For independent readback after migration, point `$candidate` at the relocated
directory with the producer's candidate path unavailable. Use its own
`opening-inputs` and point `$bundle` at the retained six-file standalone.
From `remake/`, use the locked Release Engine.Tests build described above
and run the connected sessions and standalone neighbor separately.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_BATTLE41_OUTCOME = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_BATTLE41_ROOT = (Resolve-Path -LiteralPath $bundle).Path
$env:SF2_PRIVATE_BATTLE41_OPENING_INPUTS = Join-Path $env:SF2_PRIVATE_BATTLE41_OUTCOME 'opening-inputs'
foreach ($case in @('Battle41OutcomeTests',
    'Battle41ContentTests.TowerExteriorLoadsItsBoardRosterOrdersAndEquipment')) {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter "FullyQualifiedName~$case"
    if ($LASTEXITCODE) { throw "Battle41 readback failed for $case" }
}
```

To reproduce just the north-step turn, select the outcome candidate and then the
composed terminal candidate as `SF2_PRIVATE_BATTLE41_OUTCOME`. Run the same
test command above in a separate process for each, with
`$case = 'Battle41OutcomeTests.StayingOneTileNorthReturnsPetersActionMenuAfterTheDemonMastersMove'`.
The reader uses each candidate's own `opening-inputs` directory.

## Prepare and read the stairway candidate

Use the complete Battle41 outcome candidate as `$base`, with its own opening inputs
and sibling producer receipt. Select the pinned SF2DISASM checkout and registered
canonical map import as above. From the worktree root run

```powershell
. ./local/private-inputs.ps1
New-Item -ItemType Directory -Path $scratch | Out-Null
$candidate = Join-Path $scratch 'candidate'
uv run --locked python -m sf2tool.remake_battle41_content --stairway $base `
    --upstream $pinnedSource --canonical $canonical --output $candidate > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Stairway preparation failed' }
```

Keep the whole candidate and its sibling receipt together for the Battle42/43 receiver
work. The 241 files total 525,946,313 bytes. All 240 files outside `world.json`,
including the 317,722-byte catalog, compare byte-for-byte with the outcome package.
The 104,814,956-byte world replaces the two frontier events, removes their two
single-native programs and records the two warp source files. Direct comparison
preserves the remaining world data, including all 76 maps and 41 encounter bindings.

For portable readback, relocate the pair and point `$candidate` at its new directory
with the original producer output path unavailable. From `remake/`, use the locked
Release Engine.Tests build and run the private cases separately

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_ANCIENT_TOWER_STAIRWAY = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_ANCIENT_TOWER = $env:SF2_PRIVATE_ANCIENT_TOWER_STAIRWAY
foreach ($case in @('AncientTowerStairwayTests',
    'AncientTowerExplorationTests.TalkTurnsTheActorsAndOffersChurchWhileOnlyRecordChangesTheRefuge')) {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter "FullyQualifiedName~$case"
    if ($LASTEXITCODE) { throw "Stairway readback failed for $case" }
}
```
