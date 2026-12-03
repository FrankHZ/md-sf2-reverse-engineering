# The road to the Ancient Shrine

**Confirmed:** A standalone managed session loads Battle39 on Map66. Bowie moves into range
of the Hydra, receives a physical hit, acknowledges the result and opens his action menu again.
The controlled start skips the before-battle scene. The selected campaign ends at Battle31.
[Managed cases](../../tests/Sf2.Remake.Engine.Tests/Battle39ContentTests.cs) ·
[Campaign agreement](remaining-campaign-risk-baseline.md)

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

**Unknown:** The managed world route from Geshp's return through the Map66 Y28 zone,
the Battle39 opening, natural victory, the outcome and Force Sword route, native presentation,
save/cold continuation and release readiness beyond Battle31. Enemy use or drops of the two
carried items also remain outside the observed action.
[Geshp return](battle38-geshp.md#geshps-aftermath-and-return-to-map66) ·
[Original outcomes and Force Sword route](../../../docs/research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md)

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
