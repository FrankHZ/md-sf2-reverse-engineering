# Battle43 at Zeon's gate

## From Galam's victory to Zeon's first action

**Confirmed:** In the managed session, after the first controlled victory over Galam, Bowie returns to his
saved battle position on Map59. F442 is clear. F443, F542 and F999 are held. The
default initializer calls `cs_5EB26`. Its helper `csub_5EB34` clears BASE before
the script queues Map59 (13,34) facing up. CURRENT is already black on this return.
The equal palette pair retains the music and skips the automatic field reveal.
The queued warp selects Battle43. The empty before hook, battle load and empty start
hook run in order. The start hook sets F493. At movement input Confirm opens
ActionChoice with all 16 enemies initialized. The party keeps its joined and active
members, Peter's Force Sword, 61 gold, depot, deals, drop bit 18 and tower refuge.
[Galam session](../../tests/Sf2.Remake.Engine.Tests/Battle42OutcomeTests.cs) ·
[Original return](../../../docs/research/chapters/final-confrontations-ending/battle42-outcomes-and-zeon-admission.md#return-loop-and-conditional-battle43-handoff)

**Confirmed** in the [native tower run](../evidence/mid-late-showcase-e2e.md#galam-to-zeon).
This party started with F443 held and 1,778 gold. One Debug win on Bowie's
first Galam turn led through 41 Chinese panels and his nod. The return and battle
load both faded out with no field reveal between them. The field retained
music at the warp. SessionAudio switched from MUSIC_ZEON_ATTACK to
MUSIC_FINAL_BATTLE on battle entry. Both field palette values stayed black
while the battle view drew terrain and textured actors. F493 was set and
Confirm at (13,16) opened the first visible action menu. This did not test
[suspend at the handoff](../verification/battle-save.md#journey-targeting-and-rollback).

[Battle entry](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs)
keeps the field blackout through the battle load and its FadeIn wait. When that
program finishes, a black CURRENT already equal to the cleared BASE needs no
field reveal. The loader records the pair as BaseRestored with both colors still
black. A different base, a transition in progress or an active palette effect
keeps its own state. The start program and turn selection still run before
[saving at Movement](battle-save-and-continue.md).

With F493 already held, a local stairway entry skips both empty hooks, keeps F443
and reaches the same menu. With F543 held, the session selects 43 and consumes
F443 before installing the completed setup's battle layout. With F542 held the
7×4 rectangle at (10,3) comes from (12,54). The start sets F493 and Confirm opens
ActionChoice. With both unlocks held, Galam still wins the scan.
[Entry cases](../../tests/Sf2.Remake.Engine.Tests/Battle43EntryTests.cs) ·
[Precedence case](../../tests/Sf2.Remake.Engine.Tests/Battle42EntryTests.cs)

**Confirmed:** In the pinned source the helper clears 32 longwords starting at
`PALETTE_1_BASE`. The managed instruction writes the two base colors used in
ExplorationLoop's comparison. An authored session preserves a visible CURRENT pair
and reloads the map's own base on the next rebuild. The battle load uses its bound
field and encounter presentation. **Unknown:** physical 64-color output, native
timing and visibility of neutral Elis on the Battle43 board.
[Display state](../../src/Sf2.Remake.Application/Runtime/Exploration/ScenePaletteRunner.cs) ·
[Battle viewport](../../game/src/Battles/BattleMapViewport.cs)

The first authored palette check used a white start, outside the reader's accepted
black and base-restored start states. The corrected case starts with two visible,
restored colors. After the clear both current colors survive and the next map rebuild
restores the pair. On the actual Galam return the original unconditional field fade-in
also ran after the base and current colors matched. The outcome return now skips that
reveal. The ordinary F443-clear repeat still reveals Map59 and restores walking.

## Standalone combat

**Confirmed:** The pinned Zeon defeated program compiles to removal of source slot 128
from the pending death batch and a script return. In an authored encounter a lethal
attack keeps the zero-HP actor available to the after-program's Hide. A separate
controlled victory reaches the same identity. The connected case below uses this
instruction before Zeon's own after-program.
[Death-queue behavior and reproduction](../domain/defeated-death-queue.md)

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
bare item 8. The campaign binds the drop to Battle43, slot 143, item 8 and once
bit 19. Its four actual inventory words are 225, 8, 8 and 127. Standalone drop
custody remains unknown. [Enemy binding](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs)

With F543 clear the field binds neutral Elis (204) at (11,15), facing down and lying left.
Zeon's special sprite uses both SAT poses from the prepared tiles and palette, on a
96×48 sheet, with portrait 46 and speech 117. When Zeon is the displayed enemy, the scene
selector chooses background 27. Other enemies use 26. The ally keeps ground 26, and the
compiled view hides it for flying or hovering allies and scenes without an ally. The case
exercises the same selector the view calls. [Scene selector](../../src/Sf2.Remake.Application/Content/Scenarios/BattleSceneDefinition.cs) · [Adapter](../../game/src/Battles/BattleSceneView.cs)

### Blue Shaman using Healing Rain

**Confirmed in a controlled managed session** for [#3026](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3026).
On [the failing revision](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/0aa97e67aff8bbed68a891e5952dc9357fab14ff),
the automatic turn stopped at `action-rule-invariant` in `rules.item.prepare`.
The selected item's payment produced 64 + 29 = 93 ATT in the discarded preview.
[`ValidateItem` → `ValidateState`](../../src/Sf2.Remake.Domain/Battles/Rules/BattleActionResolution.cs)
expected the [initialized 80 plus 29](../../../docs/research/chapters/final-confrontations-ending/battle43-initialization.md#definition-copies-holdings-and-refreshed-current-values)
because the staff stayed equipped.

To reproduce with the [registered selection](../content/metadata/selection.json) and reviewed pins,
use [ReadCampaign](../../tests/Sf2.Remake.Engine.Tests/Ending/InheritedEndingJourneyTests.cs)
with no Mods and seeds 123/456. Use the [AtStairs](../../tests/Sf2.Remake.Engine.Tests/Battle42OutcomeTests.cs)
party with Bowie's agility set to 56 and extra flags 443, 493 and 542. Step north.
At Bowie's Movement, bind Map59 area 0 battle music, set Zeon to 250/500 HP
and activate slot 143 (word `0x3001`, status zero). Capture and restore this start
with the generated queue intact. Choose Stay and settle the ordinary turns.

With the [payment fix](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2ItemAction.cs) and Normal
targeting, the Shaman's `source-orders` AI chose Rain on self. One `item-consumed` removed
item 8 from zero-based slot 1. The action reached 16 enemies and restored Zeon to 500 HP.
The Shaman kept 109 ATT, 60 MP and words 225, 8, 127, 127. Drop bit 19 stayed clear.
`CaptureBattleSave` and `OpeningSaveJson` saved Peter's Movement at (14,16).
In a fresh process [OpeningRestoreReader](../../src/Sf2.Remake.Content/Persistence/OpeningRestoreReader.cs)
and `SaveRecordRestore` restored the v9 record. Recapture matched byte for byte
with the same envelope, and Confirm opened ActionChoice.
Natural reach and the actual drop award remain **Unknown**.

**Confirmed in the native host** for [#3174](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3174).
Use the same selection, no Mods and seeds 123/456 in Godot 4.7.2 Mono Debug, Original,
Simplified Chinese, instant text and full close-ups. For this separate controlled start,
initialize the full Battle43 enemy roster with only Bowie deployed (level 30, 120 HP,
100 DEF and AGI). Remount the initialized positions and loadouts as a direct battle start
with Bowie at (13,16), slot 143 active (`0x3001`, status zero) and Zeon at 250/500 HP.
Confirm and Stay, then acknowledge the scene messages.

The Shaman chose Rain. Confirming its message returned normally and displayed
[sequence 43](../godot/battle-scenes.md#enemy-item-gestures), frames 2 and 3.
One slot-1 payment left 225, 8, 127, 127 and 60 MP. All 16 recovery receipts matched
the displayed recipients in slots 128–143, including 15 already at full HP. Zeon reached 500.
Changing only his starting HP to 251 selected AURA 3, spent 15 MP, kept both items and
restored him to 288. Both scenes ended and committed once with no native errors.
On round two Confirm opened ActionChoice and Back returned to Movement.

In both direct starts the Shaman retained 93 ATT (64 + 29), 54 DEF and 51 AGI.
The direct roster has no new-battle policy. [Item removal](../../src/Sf2.Remake.Domain/Battles/Rules/BattleEquipment.cs)
uses that roster's base, whereas the campaign entry above retains the initialized 109 ATT.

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

The [native Debug check](../verification/battle-ui.md#campaign-prism-lasers) follows the
same four targets through the full-screen beam and individual confirmations. The 120 HP
start ends in defeat after later attacks. With 200 HP Bowie reaches the next menu.

**Unknown:** Natural victory, original DEMON message 276 and its graphics/audio remain open.
The [ending candidate](ending-granseal-return.md) starts at the managed return described below.
`MounEntrySkip` retains its separate scope.
[Campaign boundary](remaining-campaign-risk-baseline.md) · [Galam's return](battle42-galam.md#galams-outcome-and-the-map59-return)

## Zeon's aftermath and ending admission

**Confirmed:** From the local Map60 stair, Bowie enters Battle43, moves north and
chooses Stay. One `DebugWinBattle` at the next player input runs `edcs_battle43`.
The hook removes slot 128 from the pending deaths. Zeon has zero HP and keeps
his position and sprite 251 for the after-program. The debug command grants no
action rewards. The ordinary lethal-action witness is in the death-queue owner.
[Managed outcome cases](../../tests/Sf2.Remake.Engine.Tests/Battle43OutcomeTests.cs) ·
[Ordinary lethal action](../domain/defeated-death-queue.md)

The camera reaches (8,2) and the sound fades. The after-program has no dialogue.
Under music 36/CD the finite cue selector delivers eight rumble requests (93,
default BD) and nineteen blast requests (114, CB). Each blast is followed by
the managed 24-tick white-pulse presentation for source flash 20. After the
fifth flash, Hide removes the battle alias for 128. After flashes 8, 11, 14
and 17, the working layout at (10,3) contains the 7×4 words from (12,54),
(12,49), (12,44) and (12,39), respectively. Quake rises to 3 and then 5.
The three waits are 40, 120 and 40 ticks. White fade-out and fade-in bracket
the last wait. These checks consume the waits and inspect all 28 words at
each copy. Original audiovisual timing remains **Unknown**.
[Source scene](../../../docs/research/chapters/final-confrontations-ending/battle43-outcomes-and-ending-admission.md#complete-after43-and-retained-battle-identities)

The script posts Map59 (12,11) facing up, stops the quake and clears follower
flags 67, 70, 71 and 76. Join 0, clear F443 and set F543 follow in that order.
The return rebuilds Map59 once, reapplies F542's (12,54) copy and selects
`ms_map59_flag543`. All eleven fixed entities occupy their source positions.
Ordinary 128 is now Effect3 at (63,63). Peter stands at (14,11), Lemon at
(11,10) and Elis at (11,15). F493, party membership and active order, carried
items including Peter's Force Sword, gold, depot, deals, once bits and the
recorded tower refuge survive. The selected initializer checks F543 and calls
`cs_615E6`. In this admission candidate instruction zero reports `program-opcode`, before text 3760
or ordinary field input. The default Map59 initializer still serves Nazca.
[Original return and population](../../../docs/research/chapters/final-confrontations-ending/battle43-outcomes-and-ending-admission.md#return-parameters-and-ordinary-map59-reconstruction)

On repeat victory with F543 held, the defeated and after programs are both
skipped. The follower flags survive and the same initializer stops at the same
instruction, this time at the first active member's saved battle position and
facing. In a separate unfinished battle, Bowie pays 8 MP for EGRESS 1. After
the reveal and acknowledgement he returns to Map56 (42,38) facing down and
walks east to (43,38), with F443 held and F543 clear. Natural victory, a
Healing Rain award and credits remain **Unknown**. The [ending owner](ending-granseal-return.md) covers the subsequent local Map59 start, party reset and walkable Granseal return.
[Outcome sessions](../../tests/Sf2.Remake.Engine.Tests/Battle43OutcomeTests.cs)

### Elis's portrait during the examination

**Confirmed:** In the pinned Map59 source, the party's examination of Elis opens
entity 132's portrait on the right. Before text 3853, `csub_6269C` calls
`ClosePortraitEyes` with selection 1. The compiler lowers that call to
`hold-closed-portrait-pose`. The next portrait request keeps the same open window.
[Original examination](../../../docs/research/chapters/final-confrontations-ending/zeon-aftermath-and-granseal-return.md#checking-bowie-and-elis-mitulas-explanation)

**Confirmed:** In an authored field dialogue, the instruction pauses automatic
animation, allows one simulation service, then closes the eyes and mouth.
Text advances with the portrait registered and its blink and mouth counters held.
A normal close and open starts fresh counters and resumes blinking.
The [ending candidate](ending-granseal-return.md) observes that pose at text 3853. Actual rendered and native
presentation of the examination remain **Unknown**.
[Reproduce the portrait service](../verification/field-programs.md#fixed-portrait-pose)

### Reproduce the ending admission candidate

Use the connected entry below as `$entry` and its source, canonical map,
retail library and locale selections. Use a fresh task directory under the
worktree's ignored `local/`, at least 4 GiB of free disk and one 2 GiB process
tree at a time. Allow about 1.6 GB for the successor, one failed candidate if
necessary and isolated tools. The producer's growth limit is 16 MiB.

```powershell
. ./local/private-inputs.ps1
$candidate = Join-Path $scratch 'candidate'
uv run --locked python -m sf2tool.remake_battle43_content --outcome $entry `
    --upstream $pinnedSource --canonical $canonical --library $library `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" `
    --output $candidate > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Zeon outcome preparation failed' }
```

The 251 files total 580,802,143 bytes. Only the world grows, by 20,411 bytes.
Deep comparison retains all 43 encounters, existing programs, maps, presentation
resources and earlier provenance. Map59 gains the outcome on route 43 and its
F543 setup with closed events and input. Six program definitions are
added, including the ending and input frontiers. The newly recorded sources are
the two Battle43 scripts and the F543 fixed-entity list. The catalog and the
other 249 inherited files compare byte for byte. The eleven fixed entities use
ten previously mounted sprite identities.
[Producer](../../../src/sf2tool/remake_battle43_content.py)

From `remake/`, use the locked Release test build. Select the retained Battle43
standalone as `$bundle`. The standalone reads the successor's opening definitions
in its own test process.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_BATTLE43_WORLD = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_BATTLE43_ROOT = (Resolve-Path -LiteralPath $bundle).Path
$env:SF2_PRIVATE_BATTLE43_OPENING_INPUTS = Join-Path $candidate 'opening-inputs'
foreach ($filter in 'FullyQualifiedName~Battle43OutcomeTests|FullyQualifiedName~CompletedZeonInstalls|FullyQualifiedName~SeenOpeningKeepsTheUnlockDuringOrdinaryZeonEntry',
    'FullyQualifiedName~Map59LoadsTheFullZeonFormationAndItsSelectedVisuals') {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter $filter
    if ($LASTEXITCODE) { throw "Battle43 outcome check failed for $filter" }
}
```

The first settlement assertion expected the posted warp itself to set the
source-placement bit. Its payload carries the destination, facing and rebuild
mode. `ReturnBattleMap` selects source placement when it consumes that payload.
The corrected case observes the posted warp and the rebuilt field separately.

## Reproduce the connected entry

Use Galam's [outcome candidate](battle42-galam.md#reproduce-the-outcome-candidate)
as `$base` and the six-file standalone below as `$bundle`. Use the same pinned source,
canonical map and prepared library. Set `$fullText` to the registered locale directory
and `$scratch` to a fresh directory under the worktree's ignored `local/`.

```powershell
. ./local/private-inputs.ps1
New-Item -ItemType Directory -Path $scratch | Out-Null
$candidate = Join-Path $scratch 'candidate'
uv run --locked python -m sf2tool.remake_battle43_content --base $base --world-entry $bundle `
    --upstream $pinnedSource --canonical $canonical --library $library `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" `
    --output $candidate > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Zeon world preparation failed' }
```

The 251 files total 580,781,732 bytes. All 245 inherited files outside the world
and catalog match byte for byte. The four added encounter members match the standalone.
The world retains Map59, sprite 251, and the 36/CD and 7/CA music. It adds walking
sprites 101, 102 and 119. The catalog adds enemy names 37, 38, 55, 98 and 102.
Deep comparison preserves the five Nazca calls, Galam's outcome, all other routes,
setups, sources, text and resource bindings.

From `remake/`, use the locked Release build and its `$artifacts` directory. Run the
world cases in the groups below to bound memory.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_BATTLE43_WORLD = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_BATTLE42_OUTCOME = $env:SF2_PRIVATE_BATTLE43_WORLD
$env:SF2_PRIVATE_BATTLE42_WORLD = $env:SF2_PRIVATE_BATTLE43_WORLD
foreach ($filter in 'FullyQualifiedName~SeenOpeningKeepsTheUnlockDuringOrdinaryZeonEntry|FullyQualifiedName~GalamsAftermathSettles',
    'FullyQualifiedName~HeldCompletionSkipsTheSceneAndReturnsOrdinaryMap59Control',
    'FullyQualifiedName~CompletedGalamWinsThisAdmissionOverZeon') {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter $filter
    if ($LASTEXITCODE) { throw "Zeon world check failed for $filter" }
}
```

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
