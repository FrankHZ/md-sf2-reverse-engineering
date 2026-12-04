# Battle42 at Galam's gate

**Confirmed:** A managed standalone session opens the 28×38 Battle42 board on Map59. Bowie
starts at (13,32). He moves one cell north and chooses Stay on each of two turns. On the
first turn the enemies approach. After the second Stay at (13,30), Chaos Warrior in slot
145 hits Bowie for 12 HP and Horseman in slot 146 hits him for 7 HP. The player acknowledges
both action and result messages. Bowie has 201 of his starting 220 HP when his next
Confirm opens the action menu. [Session cases](../../tests/Sf2.Remake.Engine.Tests/Battle42ContentTests.cs)

## The board, roster and reinforcements

The battlefield starts at (0,0) and includes column 27. Its full 48×48 terrain table
is independent of the map art. The 64×64 layout contains the crop. The map area selected
at its origin ends at (26,37) and supplies the overlay and view. The battle scene uses
background and ground 26. The declared roster has 12 ally formation positions, 19 enemies,
four integer-coordinate regions and one AI point at (13,18).
[Original initialization and source tables](../../../docs/research/chapters/final-confrontations-ending/battle42-initialization-and-opening.md)

All nine enemy species retain their weapons, spell books, field sprites and battle frames.
Galam in slot 128 equips the Demon Rod and knows DEMON 1 with enhanced spell power.
Refresh caps his packed agility of 208 at 200, then the rod subtracts 10. The resulting
190 supplies agility 62 and two entries in the turn queue. Galam uses the same physical
probabilities as Zalbard. Evil Beast has a sleep critical with double and counter chances
of 1/16 each. Horseman's 1/8 critical adds half damage, with a 1/16 double chance
and a 1/32 counter chance. Both Devil Griffins carry FLAME 3.
[Enemy bindings](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleActionBindings.cs) ·
[Spell behavior](../domain/gameplay-rules.md#galam-and-zeons-demon-breath)

Fifteen enemies start on the field. Slots 132–135 have zero HP and no active position.
A second controlled start places Bowie on the legal tile (8,17) with all 19 enemy
deployments present. The opening round scan selects region 2. Evil Beast (134) and
Horseman (135) appear at (9,17) and (8,18) with full HP. Both appearance completions
precede Bowie's selection. Region 3 stays clear and its Devil Griffin (132) and Reaper
(133) stay dormant. With F542 clear the field also binds Elis as neutral sprite 204,
facing down and lying left at (13,15). Her visual is separate from the 19 combatants.
[Original activation and neutral lifetimes](../../../docs/research/chapters/final-confrontations-ending/battle42-activation-and-first-control.md)

**Unknown:** World travel from Map60 or Map58 to Map59, the 61-command opening beginning
at text 3088, repeat setup, natural victory, the aftermath, Zeon and save inheritance remain
outside standalone acceptance. Native battle presentation and Demon Breath's original
message 276, graphics and audio remain open. Formal selection ends at Battle31 and
`MounEntrySkip` retains its own scope. [Campaign boundary](remaining-campaign-risk-baseline.md)

## Prepare and read the standalone

Use the pinned SF2DISASM checkout as `$pinnedSource`, the registered canonical map import
as `$canonical`, and the prepared retail-v1 library at product-assets revision
`bae351a75fe36d1675877ef6af36e4b0ba6cc317` as `$library`. Set `$prior` to the
retained Battle41 standalone and `$opening` to the Ancient Tower stairway candidate's
`opening-inputs` directory. The three shared reader inputs are the static definitions,
enemy definitions and enemy gold. Select a fresh absolute directory under this checkout's
ignored `local/` as `$scratch`. From the repository root run

```powershell
. ./local/private-inputs.ps1
$rom = Join-Path $env:SF2_SHARED_INPUT_ROOT 'roms/sf2-us.bin'
uv run --locked sf2 rom verify --rom-path $rom
if ($LASTEXITCODE) { throw 'Retail ROM verification failed' }
New-Item -ItemType Directory -Path $scratch | Out-Null
$start = Get-Content -Raw -LiteralPath "$prior/start/controlled-start.json" | ConvertFrom-Json
$start.id = 'private-local-battle42-galam-v1'
$start.evidenceOwner = 'battle42-galam'
$start.bridgeBoundary = 'Standalone Battle42 with pre-refreshed Bowie at source formation slot zero.'
$start.battle = 42
$start | ConvertTo-Json -Depth 15 | Set-Content -Encoding utf8 -LiteralPath "$scratch/start.json"
$bundle = Join-Path $scratch 'standalone'
uv run --locked python -m sf2tool.remake_battle42_content --upstream $pinnedSource --rom $rom `
    --canonical $canonical --library $library --donor "$prior/scenes/battle-scenes.json" `
    --controlled-start "$scratch/start.json" --output $bundle > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Battle42 preparation failed' }
```

The retained bundle has six files totaling 7,644,428 bytes with its 1,095-byte controlled
start. The producer receipt records the placement, scene and compressed terrain pins.
Encoding the spriteset with the pinned macros and equates reproduces all 426 ROM bytes
at `$1B68B0..$1B6A5A` (end exclusive). The 376 compressed terrain bytes match
the receipt's ROM range. Direct comparison with the prepared library covers all 4,096
layout words, the map blocks and atlas, the selected enemy frames, walking directions,
portraits, ground and background. [Standalone producer](../../../src/sf2tool/remake_battle42_content.py)

From `remake/`, use the [locked Release build](../development-and-verification.md#locked-net-workflow)
of Engine.Tests. Set `$artifacts` to that build's output root.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_BATTLE42_ROOT = (Resolve-Path -LiteralPath $bundle).Path
$env:SF2_PRIVATE_BATTLE42_OPENING_INPUTS = (Resolve-Path -LiteralPath $opening).Path
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
    --artifacts-path $artifacts --filter 'FullyQualifiedName~Battle42ContentTests'
if ($LASTEXITCODE) { throw 'Battle42 session readback failed' }
```
