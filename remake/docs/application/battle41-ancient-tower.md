# Ancient Tower, Creed's church and standalone Battle41

**Confirmed** in the private candidate. From a controlled post-Odd Eye position on Map54,
the party walks north into the Ancient Tower. Separate local visits cover the internal
stairs, Creed's first conversation, repeat services and the zone that arms Battle41.
The player can leave the service, record a save and resume walking. A separate controlled
Battle41 start loads the tower exterior and returns control after a Demon hits Bowie. The formally selected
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
visit. The Y49 exit rebuilds Map54. Attempting the Y5 exit gives unavailable feedback
for the Map60 stairway. Acknowledgement returns control on Map56.

## Conversation, Record and the encounter guard

| Player action | Result in the session |
| --- | --- |
| Talk from (43,39) facing west with F903 clear | The seven lines 3604–3610 run with speakers Creed, Peter, Creed, Creed, Bowie, Creed and Creed. Creed faces east, Bowie and Peter face west. The paired Chinese catalog resolves NAME7 to Peter and LEADER to Bowie. F903 is clear through 3610. |
| Reach Creed's service offer | F903 is set. Both 3611 and 3612 resolve in Chinese with Creed as the event speaker. Leaving Church returns walking control with F441 and F904 clear and the Roft refuge still selected. A second Talk begins with 3611. |
| Request Record on the repeat visit | Roft remains selected while publication is pending. Successful publication through the field save codec selects Map56. The decoded record lands at (42,38) facing down. The player can immediately step east. |
| Approach the marked (43,40) from (43,39) | After Talk the zone arms F441 and latches F904 without repeating dialogue. On a zone-first visit it runs 3604–3610 before setting F903, F441 and F904 and returning to walking. The zone skips Church. Held F904 leaves missing F441 and F903 clear. |
| With only F441 of the three Creed flags held, move south from (42,40) | The CURRENT warp to Y24 reaches the explicit `battle-entry-unavailable` / `battle-41` boundary. The row has wildcard X, trigger Y24, unlock F441 and completion F541. |

The field candidate ends at the encounter selector. World entry, Battle41's opening and
outcome, and the path into Map60 remain open. **Unknown** for this visit are natural
continuous travel from Battle40 victory, inherited saves, cold Continue and native
presentation. [Session cases](../../tests/Sf2.Remake.Engine.Tests/AncientTowerExplorationTests.cs) ·
[Late campaign flags](../content/campaign-flags-late-campaign.md#ancient-tower)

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
match the ROM range in the receipt. Keep the six-file directory and its sibling
`producer.json` for the future world entry. For readback, point `$bundle` at the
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

Keep the candidate and its producer receipt together for the next chapter. For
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
