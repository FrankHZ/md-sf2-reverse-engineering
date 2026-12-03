# Battle36, the Prism Flowers and the road to Galam

## Chapter agreement

[Issue #2614](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2614) continues
from [Roft](battle35-roft-return.md) under the [campaign agreement](remaining-campaign-risk-baseline.md).
Chapter rigor is **High**. Overworld entry, the before-battle program, ordinary combat, outcome
routing and the usable field return each depend on different state. The current milestone admits
the private standalone Battle36 encounter and returns the player to ordinary input after a laser
hits multiple combatants. The existing Prism rule and managed scene delivery own its execution.

Future chapter acceptance requires ordinary western travel from Roft into Battle36, the opening,
victory and paid retreat or defeat at their respective destinations, and usable Galam control.
Natural victory, continuity from an inherited save, save/cold Continue, native projection, audio
and bilingual presentation remain **Unknown** here. Formal package selection is a separate
integration decision. The [entry evidence](../../../docs/research/chapters/moun-nazca-grans/roft-to-galam-and-battle36-admission.md)
and [outcome and Galam evidence](../../../docs/research/chapters/moun-nazca-grans/battle36-outcomes-and-galam-return.md)
own the original routes.

## Standalone encounter

**Confirmed:** The [producer](../../../src/sf2tool/remake_battle36_content.py) authenticates the
USA ROM and pinned SF2DISASM checkout through the shared encounter producer. The
[encounter reader](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs)
pins the actual exports, the 426-byte spriteset36 source range and the 350-byte compressed terrain
range. The 12 ally positions, 20 starting enemies, three regions and AI point (8,27) enter
`PrivateBattleScenarioReader`. The battlefield reader resolves the 28×32 crop at (0,0) on Map53,
its layout, area, atlas and blocks. The battle scene uses the fixed SWAMP background and ground
(pair 24). All nine enemy species resolve their scene bodies, frame rasters and walking sprites.
Executioner uses body 15, palette 1, five frames and walking sprite 92. Prism Flower uses body 49,
palette 0, two frames and walking sprite 157. The Battle35 donor supplies the compatible ally,
weapon and shared scene resources.

**Confirmed:** The [scenario reader](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs)
binds every participating actor to the same source slot used for ordinary initialization.
Enemy kind 93 selects the existing Prism strategy. Source slots 129 through 136 respectively
fire down, right, right, up, left, up, left and up. Each starts with HEALER1, both regions 15,
zero movement and activation word `0x1000`. LASER remains in the flower's spellbook. The twelve
ordinary enemies use source orders, including slot 145's numeric `144|0` operand targeting
combatant 144. The Executioner retains its Silence prowess. Original provenance belongs to the
[formation and opening](../../../docs/research/chapters/moun-nazca-grans/battle36-initialization-and-opening.md),
[activation](../../../docs/research/chapters/moun-nazca-grans/battle36-activation-and-first-turn-dispatch.md)
and [laser direction and target rules](../../../docs/research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md).

**Confirmed:** The [private session cases](../../tests/Sf2.Remake.Engine.Tests/Battle36ContentTests.cs)
start a pre-refreshed Bowie on his assigned square (19,5) with 80 HP, 100 DEF and the Short Sword.
He walks four tiles west to (15,5) and chooses Stay. Ordinary enemies take their turns and the
Dragonewt moves onto the line of fire. Flower 134 at (15,20) shoots north. The session applies
damage to Bowie (slot 0, 78 → 65 HP) and delivers his result message. After acknowledgement it
damages the Dragonewt (slot 139, 60 → 44 HP) and delivers the second result message. The action
commits, Bowie regains control and Confirm opens the next action menu. The initial seeds are
controlled and the running session draws its own rolls.

## Reproduce the two Battle36 cases and the Battle35 reader check

Use the registered USA ROM, the pinned SF2DISASM commit
`c834c652b6862bc5679fd7f69a38a7093206efc6`, the canonical map import and the retail-v1
prepared asset library at product-assets commit `bae351a75fe36d1675877ef6af36e4b0ba6cc317`.
Supply the retained standalone Battle35 directory as `$battle35` and the Roft candidate's
`opening-inputs` as `$opening` (static, enemy and gold definitions). Use a fresh output
directory under the current worktree's ignored `local/`. The consumer accepts absolute paths.

```powershell
. ./local/private-inputs.ps1
uv run sf2 rom verify
$start = Get-Content -Raw -LiteralPath "$battle35/start/controlled-start.json" | ConvertFrom-Json
$start.battle = 36
$start.id = 'private-local-battle36-prism-v1'
$start.evidenceOwner = 'battle36-prism-galam'
$start.bridgeBoundary = 'Standalone Battle36 with pre-refreshed Bowie in his assigned formation.'
$start | ConvertTo-Json -Depth 15 | Set-Content -Encoding utf8 -LiteralPath $start36
uv run python -m sf2tool.remake_battle36_content --upstream $pinnedSource --rom $rom `
    --library "$env:SF2_PRODUCT_ASSET_ROOT/runtime/retail-v1" --canonical $canonicalMapImport `
    --donor "$battle35/scenes/battle-scenes.json" --controlled-start $start36 --output $bundle
$env:SF2_PRIVATE_BATTLE36_ROOT = (Resolve-Path -LiteralPath $bundle).Path
$env:SF2_PRIVATE_BATTLE35_ROOT = (Resolve-Path -LiteralPath $battle35).Path
$env:SF2_PRIVATE_BATTLE36_OPENING_INPUTS = (Resolve-Path -LiteralPath $opening).Path
$env:SF2_PRIVATE_BATTLE35_OPENING_INPUTS = $env:SF2_PRIVATE_BATTLE36_OPENING_INPUTS
```

After a [locked Release build](../development-and-verification.md#locked-net-workflow),
run from `remake/` with the registered SDK and `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`.

```powershell
$filter = 'FullyQualifiedName~Battle36ContentTests|FullyQualifiedName~PreparedRoftEncounterBindsInitialRosterEquipmentFieldAndTerrainScenes'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests --no-restore --no-build -c Release --filter $filter
```

All three private cases must execute with their inputs selected. The six Battle36 files total
7,335,885 bytes with this start, including the 7,268,539-byte scene and 54,687-byte battlefield.
Keep the six-file package and its opening-input selection available for independent review and
world-entry composition. The private build used a task-local feed from the registered package
archives. An initial locked restore failed with NU1100 because the feed lacked a matching
source-mapping entry. The corrected feed configuration restored the same locked versions. A
test assertion initially failed to compile (CS1503 on the nullable strategy); the corrected
assertion compared its string value. The first producer lint check also found one overlong line.
