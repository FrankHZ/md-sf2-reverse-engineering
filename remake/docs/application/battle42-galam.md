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

## From the stairway to the first action

**Confirmed:** In the paired private world a local party steps north from Map60 (8,52).
The Y51 exit normally targets Map58. Held F999 selects Map59 (13,36) facing up. With
F442 and F443 held, the scan selects Galam first. The party is still on the stairway
when Battle42 takes control of the map load. Its before script sets the scene camera
to (8,29). The ordinary Map59 initialization, its five Nazca scenes and its F543 setup
retain their own entry points. [Session cases](../../tests/Sf2.Remake.Engine.Tests/Battle42EntryTests.cs)

The party sees all 18 requests from 3088 through 3105 in Chinese. Peter moves forward
in the dark. Astral uses FOLLOWER_B and Zynk takes his F76 position at (63,62).
Bowie and Lemon jump, Galam restores full light from the half fade, and the camera
moves to (8,13). Scene Galam is entity 128. Scene Elis is entity 129, lying left
with animation stopped at (13,15). Galam's line 3095 resolves NAME 28 to 莱蒙.
The speakers, translation and name resolve through the paired session and catalog.
The managed opening requests MUSIC_WITCH (10, TimerB C1). When Galam starts quake
3, the cue selector resolves SFX_INTRO_LIGHTNING (118) to its registered C2 binding
under that music. A 30-tick white flash and a 20-tick wait precede the load.
[Original opening](../../../docs/research/chapters/final-confrontations-ending/battle42-initialization-and-opening.md)

After the load the start wrapper sets F492. Confirm opens ActionChoice on the
28×38 board with the complete roster. Combat slots 128 and 129 now hold Galam and
Blue Shaman. Peter retains the Force Sword, and the party keeps its tower refuge,
gold, depot, deals and drop bit 18. A second local entry with F492 and F542 held
clears F442 during admission, still selects Battle42 and reaches the menu with no
opening dialogue. The live battle layout contains the 7×4 copy from (12,54) to (10,3).
With F542 clear the destination retains the original words. The Galam-only entry
bundle reports unavailable Battle43 when F443 is the sole unlock. The connected
Zeon candidate mounts that route at the same exit.
[Entry and guard cases](../../tests/Sf2.Remake.Engine.Tests/Battle42EntryTests.cs) ·
[Connected Zeon entry](battle43-zeon.md#from-galams-victory-to-zeons-first-action)

Both managed starts read neutral Elis with completed flag 542. The menu snapshots
contain the clear and held flag respectively. The adapter creates a neutral sprite
from that definition and sets its visibility from the live flag in `Present`. That
last step is supported by the [viewport source](../../game/src/Battles/BattleMapViewport.cs).

**Confirmed** in a separate [native first entry](../evidence/mid-late-showcase-e2e.md#battle42-galam-opening)
with the prepared tower party. The draw moved from the stairs to Galam and Elis.
All 18 Chinese panels, lightning playback, white pulses, neutral Elis with F542
clear and the first action menu were observed. Bowie advanced to (13,29) and
chose Stay. Horseman hit him for 8 HP before Higins opened the next menu.

**Unknown** for this native case are the F542-held repeat, audible output, uninterrupted
travel from Battle41, natural Galam victory and save inheritance. Formal selection ends at Battle31 and `MounEntrySkip` retains its own scope.
[Campaign boundary](remaining-campaign-risk-baseline.md)

### Reproduce the paired world

Use the retained [stairway candidate](battle41-ancient-tower.md#the-map60-stairway)
as `$base`, the six-file standalone below as `$bundle`, and the registered full-text
locale directory as `$fullText`. Select the pinned source, canonical import and
prepared library described below. Choose a fresh candidate directory under the
checkout's ignored scratch. Budget one 534 MB candidate plus isolated build and
cache space within 2 GiB.

```powershell
. ./local/private-inputs.ps1
New-Item -ItemType Directory -Force -Path $scratch | Out-Null
$candidate = Join-Path $scratch 'candidate'
uv run --locked python -m sf2tool.remake_battle42_content --base $base --world-entry $bundle `
    --upstream $pinnedSource --canonical $canonical --library $library `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" `
    --output $candidate > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Battle42 world preparation failed' }
```

The candidate contains 245 files totaling 533,546,060 bytes. All 239 inherited files
outside the world and catalog match byte for byte. The four new encounter files match
the standalone placement, scene, terrain and battle presentation. The world reuses the
Map59 map and existing load/start programs, adds the two before programs and mounts
walking sprites 100, 118 and 130. The catalog adds 18 lines and the approved enemy
names 36, 54, 66 and 97. Lemon's ally name is already present. The sole new pinned
source is Battle42's before script. [World producer](../../../src/sf2tool/remake_battle42_content.py)

From `remake/`, use the locked Release build described below. The existing stairway
case checks the neighboring F999 marker and return on this same candidate.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_BATTLE42_WORLD = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_ANCIENT_TOWER_STAIRWAY = $env:SF2_PRIVATE_BATTLE42_WORLD
foreach ($filter in 'FullyQualifiedName~Battle42EntryTests',
    'FullyQualifiedName~FlagCopyOpensTheMarkedStepAndTheExactReturnWinsOnRow26') {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter $filter
    if ($LASTEXITCODE) { throw "World session failed for $filter" }
}
```

## Galam's outcome and the Map59 return

**Confirmed:** With F999, F442 and F492 held and F443, F542 and F543 clear,
the north stair admits the seen Battle42. Bowie moves north and chooses Stay.
At the next player input a single `DebugWinBattle` starts normal victory.
The game saves the first active member's battlefield position and facing.
Here it saves Map59 (13,31) facing down before placing scene Bowie at (13,17)
under a camera at (8,13).
[Outcome sessions](../../tests/Sf2.Remake.Engine.Tests/Battle42OutcomeTests.cs)

All 41 Chinese requests from 3106 through 3146 open with their scene speakers.
Peter's name resolves to 彼得 and LEADER resolves to 鲍伊. Galam is scene 128,
Elis is 129 and Zeon is 130. Blue Shaman occupies combat slot 129, and the
battlefield's neutral Elis has its own binding. In the aftermath Elis wakes,
changes to pose 216 and walks south. Four successive 7×4 copies from (12,39),
(12,44), (12,49) and (12,54) open the ground at (10,3). The camera moves to
(8,3) and the quake rises to 4. Zeon appears at (13,6) using the existing
96×48 directional resource 251, portrait 46 and speech 117. The camera tracks
Galam moving north as effect 178 before his mosaic. Two 30-tick white flash
requests each precede a terrain palette tint. By the final exchange Elis has
collapsed at (12,16) and the camera is at (8,12).
[Original scene and operands](../../../docs/research/chapters/final-confrontations-ending/battle42-outcomes-and-zeon-admission.md#complete-aftermath-in-narrative-order)

Map59 selects `MUSIC_FINAL_BATTLE` (36, TimerB CD) on victory. During the
rupture the three battlefield-death requests select 116/BD, Demon Breath
selects 117/BD and lightning selects 118/C2. After the sound fade,
`MUSIC_ZEON_ATTACK` selects 7/CA. The following lightning again selects
118/C2. These are the managed selections against the mounted cues.
[Music selection](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationMusicRunner.cs)

After Bowie's last nod the scene sets F443. The normal tail rejoins member 0,
clears F442 and sets F542 in order. F492 stays held and F493/F543 stay clear.
Joined and active membership, the Force Sword, ally inventories, gold, depot,
deals, drop bits and the tower refuge survive. Battle42 has no drop row and
the controlled victory awards no Demon Rod. Map59
rebuilds at the saved battle anchor. With F999 and F443 held the connected initializer
clears the base palette and queues Map59 (13,34) facing up. Zeon's battle loads,
its start hook sets F493 and Confirm opens the action menu.
[Connected world and reproduction](battle43-zeon.md#reproduce-the-connected-entry) ·
[Outcome and return contract](../../../docs/research/chapters/final-confrontations-ending/battle42-outcomes-and-zeon-admission.md#return-loop-and-conditional-battle43-handoff)

With F542 already held and F443 clear, repeat victory skips the 41 lines,
runs join 0 and leaves F443 clear. The F542 copy from (12,54) is present in
battle and on the rebuilt field, where the next north step succeeds. From
unfinished Battle42, Bowie can instead select EGRESS 1, target himself, pay
8 MP, reveal the retreat message and acknowledge it. With the tower as the
current church, the party returns to Map56 (42,38) facing down and steps east
to (43,38). F442 and F492 stay held and F443/F542 stay clear.
[Managed cases](../../tests/Sf2.Remake.Engine.Tests/Battle42OutcomeTests.cs)

### Return reveal and script fades

**Confirmed.** At `e24b79bf`, renaming the return program and all its references or
inserting `wait-ticks 0` after `battle-return-map` made the first victory start a full
black fade in immediately after `field-map-music-retained`. Both changes delayed the
queued warp. The original reached Battle43 in the same completion command.

Executing `ReturnBattleMap` during an outcome now reserves one reveal for the returning
frame. Destination setup can run its own fades. Back in the caller, zero waits and
jumps preserve the opportunity. A real wait or another effect ends it. The
[return wrapper](../../../src/sf2tool/remake_exploration_battles.py) uses a bare black
fade in, which runs only when the initialized base and current pair differ. A bare cue
at that boundary cannot also encode an unconditional fade. Use the existing
[script form](../../../src/sf2tool/remake_exploration_programs.py) with
`"fullBlack":{"period":null}` for an explicit fade at the live period.
[Engine controls](../../tests/Sf2.Remake.Engine.Tests/BattleReturnFadeTests.cs)

For #2877 the two [outcome cases](../../tests/Sf2.Remake.Engine.Tests/Battle42OutcomeTests.cs)
used an isolated copy of the [selected gameplay package and display catalog](../content/metadata/selection.json)
with both bundle variables pointing to that copy. On fresh reader loads of the original
and both variants, first victory retained music and reached Zeon's action menu without
an extra reveal. Repeat victory selected field music, completed one reveal and allowed
the next north step. **Unknown.** Natural victory timing and native presentation.

### Reproduce the outcome candidate

Use the [connected world entry](#reproduce-the-paired-world) as `$entry` and
a fresh ignored directory as `$scratch`. Allow 2 GiB for preparation and the
serial SDK jobs. The final candidate has 247 files and 573,149,796 bytes,
a growth of 39,603,736 bytes within the 40 MiB allowance. All 243 inherited
files outside the world and catalog compare byte for byte. The two added WAVs
match the prepared 7/CA and 36/CD files. The world adds the outcome, the two
after programs (17 and 399 instructions), ordinary sprite 216 and both music
bindings. The sole new pinned source is Battle42's after script. The catalog
adds lines 3106–3146 and reuses the approved ally names.
[World producer](../../../src/sf2tool/remake_battle42_content.py)

The initial candidate omitted Elis's pose 216. All three sessions stopped in
the reader with `missing-sprite-visual` for `program.sprite`. Mounting the
prepared walking sprite admitted the world. The next first and repeat victories
both stopped at `map-music-binding` for `story.music` before the after program.
Map59's single area specifies `MUSIC_FINAL_BATTLE` and victory selects its
field music. Mounting the registered 32,688,960-byte 36/CD WAV supplied that
selection alongside the 6,868,516-byte 7/CA WAV.

```powershell
. ./local/private-inputs.ps1
New-Item -ItemType Directory -Force -Path $scratch | Out-Null
$candidate = Join-Path $scratch 'candidate'
uv run --locked python -m sf2tool.remake_battle42_content --outcome $entry `
    --upstream $pinnedSource --canonical $canonical --library $library `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" `
    --output $candidate > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Battle42 outcome preparation failed' }
```

From `remake/`, run each private class in its own process after the locked
Release build. Both readers use the candidate's own `opening-inputs` directory.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_BATTLE42_OUTCOME = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_BATTLE42_WORLD = $env:SF2_PRIVATE_BATTLE42_OUTCOME
foreach ($filter in 'FullyQualifiedName~HeldCompletionSkipsTheScene|FullyQualifiedName~UnfinishedEgressPaysEightMpAndReturnsToTheTowerChurch',
    'FullyQualifiedName~Battle42EntryTests') {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter $filter
    if ($LASTEXITCODE) { throw "Battle42 session failed for $filter" }
}
```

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
