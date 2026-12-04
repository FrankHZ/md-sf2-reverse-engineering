# Battle43 at Zeon's gate

**Confirmed:** Bowie starts at (13,16) on Map59. He moves north and chooses Stay twice.
At (13,14) Demon Master (slot 138) spends 12 MP on FREEZE 4 and reduces Bowie from 220
to 159 HP. Horseman (131) then hits him for 7. After both action and result messages,
Bowie's next Confirm opens the action menu at 152 HP. The managed session loads the private
standalone encounter with all 16 enemies. [Session cases](../../tests/Sf2.Remake.Engine.Tests/Battle43ContentTests.cs)

## Roster and field

The 28×38 crop starts at (0,0) in Map59's 64×64 layout. Its active map area ends at (26,37).
The battle uses a separate 48×48 terrain table. Twelve ally formation positions, sixteen
STARTING enemy placements, one four-vertex region and AI points (16,13) and (15,8) come
from the Battle43 transport. These eight species retain their own orders, equipment, spell
books and visuals. [Original initialization](../../../docs/research/chapters/final-confrontations-ending/battle43-initialization.md)

| Enemy | Source slots | Battle body / palette | Field sprite |
| --- | --- | --- | --- |
| Zeon | 128 | 53 / 0 | 251 |
| Demon Master | 129, 133, 138 | 39 / 1 | 139 |
| Pyrohydra | 130, 134, 136, 139, 140 | 19 / 1 | 101 |
| Horseman | 131 | 35 / 1 | 130 |
| Zeon Guard | 132, 135 | 49 / 1 | 102 |
| Arch Demon | 137, 141 | 29 / 0 | 119 |
| Devil Griffin | 142 | 28 / 1 | 118 |
| Blue Shaman | 143 | 43 / 1 | 149 |

Zeon begins with 500 HP, movement zero and DEMON 2. Refresh caps his packed agility of 203
at 200, giving agility 72 and two queue entries. His critical, double and counter chances
are each 1/4. Pyrohydra's critical adds half damage, with critical, double and counter
chances each 1/8. Blue Shaman equips Holy Staff (225) and starts with Healing Rain in
the next slot. The placement's flagged Healing Rain enters the first empty slot as another
bare item 8. This encounter has no drop row. [Enemy binding](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs)

With F543 clear the field binds neutral Elis (204) at (11,15), facing down and lying left.
Zeon's special sprite uses both SAT poses from the prepared tiles and palette, on a
96×48 sheet, with portrait 46 and speech 117. When Zeon is the displayed enemy, the scene
selector chooses background 27. Other enemies use 26. The ally keeps ground 26, and the
compiled view hides it for flying or hovering allies and scenes without an ally. The case
exercises the same selector the view calls. [Scene selector](../../src/Sf2.Remake.Application/Content/Scenarios/BattleSceneDefinition.cs) · [Adapter](../../game/src/Battles/BattleSceneView.cs)

## The Guard's line and Arch Demon's spell

**Confirmed:** A second local session preserves all enemy positions, stats and equipment
and starts Bowie at (12,10). He steps north to (12,9) and chooses Stay. The western Guard
(132) at (7,9) fires right. The other Guard (135) at (19,7) faces left for laser targeting.
After intervening enemy actions the western beam's four results arrive in source-slot order.
[Original laser](../../../docs/research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md)

| Target | Slot | HP before → after the beam |
| --- | ---: | ---: |
| Bowie | 0 | 78 → 64 |
| Horseman | 131 | 67 → 51 |
| Demon Master | 133 | 73 → 57 |
| Arch Demon | 137 | 99 → 87 |

Each result receives its own acknowledgement. The remaining turns complete, control
returns to Bowie and Confirm opens his action menu. In the authored spell yard the
production definition for Arch Demon (141) casts BOLT 3 through ordinary AI, spends
20 MP and damages both allies two tiles apart. Both results precede the next ally's
action menu. The spell has power 25, range 1–3 and radius 2. [Session cases](../../tests/Sf2.Remake.Engine.Tests/Battle43ContentTests.cs)

**Unknown:** The connected transfer into Battle43, its opening, natural victory, ending,
save continuation and native presentation remain open. The private laser renderer retains
`prism-private-presentation-unsupported`. Original DEMON message 276 and its graphics/audio
remain open. Galam's first world victory still stops at `nazca-future-zeon-entry`. Formal
selection ends at Battle31, and `MounEntrySkip` retains its separate scope.
[Campaign boundary](remaining-campaign-risk-baseline.md) · [Galam's return](battle42-galam.md#galams-outcome-and-the-map59-return)

## Reproduce the standalone

Select the pinned SF2DISASM checkout at `c834c652b6862bc5679fd7f69a38a7093206efc6` as
`$pinnedSource`, the registered canonical map import as `$canonical`, and the prepared
retail-v1 library at product-assets revision `bae351a75fe36d1675877ef6af36e4b0ba6cc317`
as `$library`. Set `$prior` to the retained Battle42 standalone and `$opening` to Galam's
outcome candidate's `opening-inputs`. Only its STATIC_DATA, ENEMY_DATA and ENEMY_GOLD files
are consumed. Select a fresh absolute `$scratch` under the worktree's ignored `local/`.
Use task-local caches, TEMP and build outputs with a serial 2 GiB process budget.
[Producer](../../../src/sf2tool/remake_battle43_content.py)

```powershell
. ./local/private-inputs.ps1
$rom = Join-Path $env:SF2_SHARED_INPUT_ROOT 'roms/sf2-us.bin'
uv run --locked sf2 rom verify --rom-path $rom
if ($LASTEXITCODE) { throw 'Retail ROM verification failed' }
New-Item -ItemType Directory -Path $scratch | Out-Null
$start = Get-Content -Raw -LiteralPath "$prior/start/controlled-start.json" | ConvertFrom-Json
$start.id = 'private-local-battle43-zeon-v1'
$start.battle = 43
$start.evidenceOwner = 'battle43-zeon'
$start.bridgeBoundary = 'Standalone Battle43 with pre-refreshed Bowie at source formation slot zero.'
$start | ConvertTo-Json -Depth 15 | Set-Content -Encoding utf8 -LiteralPath "$scratch/start.json"
$bundle = Join-Path $scratch 'standalone'
uv run --locked python -m sf2tool.remake_battle43_content --upstream $pinnedSource --rom $rom `
    --canonical $canonical --library $library --donor "$prior/scenes/battle-scenes.json" `
    --controlled-start "$scratch/start.json" --output $bundle > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Battle43 preparation failed' }
```

The six files total 7,767,122 bytes with the 1,093-byte controlled start. Encoding the
transport's counts, combatants, region and points with the pinned macros and equates
matched all 356 ROM bytes in `$1B6A5A..$1B6BBE` (end exclusive). The 376 compressed
terrain bytes matched the receipt's range. Direct prepared-resource comparison covered the
4,096 layout words, blocks, atlas, selected body frames, ordinary walking sheets, portraits,
special Zeon poses, both backgrounds and ground 26.

From `remake/`, use the [locked Release build](../development-and-verification.md#locked-net-workflow)
of Engine.Tests. Select `$artifacts` for this worktree. The Battle43 reader needs only the
six-file bundle and three opening definitions. The neighboring roster check also uses `$prior`.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_BATTLE43_ROOT = (Resolve-Path -LiteralPath $bundle).Path
$env:SF2_PRIVATE_BATTLE42_ROOT = (Resolve-Path -LiteralPath $prior).Path
$env:SF2_PRIVATE_BATTLE43_OPENING_INPUTS = (Resolve-Path -LiteralPath $opening).Path
$env:SF2_PRIVATE_BATTLE42_OPENING_INPUTS = $env:SF2_PRIVATE_BATTLE43_OPENING_INPUTS
$filter = 'FullyQualifiedName~Battle43ContentTests|FullyQualifiedName~GalamFieldKeepsItsFullCropAndSourceRoster|FullyQualifiedName~FlowerTurnReopensRegionChecksAfterPlayerEntersAPreviouslyMissedRegion'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-restore --no-build `
    --artifacts-path $artifacts --filter $filter
if ($LASTEXITCODE) { throw 'Battle43 session readback failed' }
```

In the first private run one northward Stay fell short of contact, and the Pyrohydra
check found a quarter-damage bonus. A second step reached the enemies. Correcting the
critical damage shift reproduced the source's half bonus. All four Battle43 cases,
the Galam roster and both cases of the existing Prism region consumer passed.
The Release adapter and private admission tool compiled. The first adapter restore
rejected three install-feed package hashes (NU1403). The registered NuGet packages
matching the project lock supplied the successful restore.
