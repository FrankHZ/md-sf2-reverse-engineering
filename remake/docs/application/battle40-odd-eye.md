# Battle40 against Odd Eye

**Confirmed:** From a controlled start at the northern labyrinth door, one step opens the
door and selects Battle40 on Map54. After Odd Eye's ultimatum the player can open the first
action menu. A separate standalone start returns control to Bowie after a White Dragon attacks.
The formal campaign selection ends at Battle31.
[Managed opening](../../tests/Sf2.Remake.Engine.Tests/Battle40EntryTests.cs) ·
[Standalone combat](../../tests/Sf2.Remake.Engine.Tests/Battle40ContentTests.cs) ·
[Labyrinth and Map54 exit](battle39-ancient-shrine.md#inside-devils-head)

## From the labyrinth door to the first menu

The controlled campaign reader starts the party at Map28 (16,16) facing up. Bowie and Peter
are active, Lemon is in reserve and Peter carries the Force Sword. North opens the door and
reaches the Y15 warp to Map54 (16,41) facing up. With F440 held, battle selection runs before
ordinary field arrival. With F440 clear the party arrives at those coordinates and can walk
south through Y42 to Map28 (16,16) facing down. The Y0 exit toward Map56 is a frontier.
[Original admission and return](../../../docs/research/chapters/final-confrontations-ending/devils-head-labyrinth-and-battle40-admission.md#map54-admission-fallback-and-reentry-interface)

With F490 clear, `bbcs_40` loads the field and populates the opening. Bowie, Peter, Lemon
and follower 31 (Astral under F70) occupy their scripted positions. F76 supplies Zynk,
whom the scene parks at (63,62). Aliases 128, 129 and 130 bind the scene Caravan (sprite 62),
Odd Eye (160) and EFFECT3 (178). The 29 actual text windows, IDs 3036–3064, resolve in the
paired Simplified Chinese catalog with their speaker and name bindings. Odd Eye uses portrait
41. Lines 3051 and 3052 keep the window open for the ultimatum. At view speed 48 the camera
reaches (11,2), then (11,31). The prepared sound commands use STOP (32, Timer B C8)
and Battle Theme 3 (33, Timer B C0).
[Original opening order and text](../../../docs/research/chapters/final-confrontations-ending/battle40-initialization-and-opening.md#complete-opening-command-order)

The opening backs up 319 layout words at (44,0) and replaces the visible rectangle from
(32,0). Odd Eye requests a 32-tick white flash. The two tint/flicker pairs use Map54's
indexed palette. EFFECT3's second action replaces its unwaited animation-speed action
and clears autofacing. Its four passes and the following timed copies write 37 individual
tiles. The scene restores all 319 words before line 3061. These changes belong to the
opening's working layout. LoadBattle then reconstructs the encounter. F490 is still clear
during load and set by start. The first ordinary Confirm opens ActionChoice, with the
joined roster and Peter's sword retained.
[Managed session cases](../../tests/Sf2.Remake.Engine.Tests/Battle40EntryTests.cs)

With F490 already held, the player reaches the menu without the opening dialogue. In the
same case F540 consumes F440 during selection and the current admission still succeeds.
With F88 held the ordinary entry reports `suspended-battle-entry`. Both region dispatch
targets remain source-labelled unsupported operations. **Unknown:** Natural victory and
outcome, continuous traversal from the earlier chapters, save inheritance, native beam
presentation and original audiovisual timing.

### Reproduce world entry

Use the registered upstream, canonical import and retail-v1 library specified below.
Select the retained labyrinth candidate as `$maze`, the admitted standalone as `$bundle`
and the registered full-text locale directory as `$fullText`. Set `$scratch` to an existing
ignored task directory in this checkout. The producer creates a fresh candidate there and
copies the four selected encounter files from the standalone bundle.

```powershell
. ./local/private-inputs.ps1
$candidate = Join-Path $scratch 'candidate'
uv run --locked python -m sf2tool.remake_battle40_content --world-entry $bundle --base $maze `
    --upstream $pinnedSource --canonical $canonicalMapImport --library $library `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" `
    --output $candidate > "$scratch/producer.json"
```

The 237 files total 518,328,809 bytes, a net increase of 7,606,397 bytes. The rewritten
world is 104,711,860 bytes and the catalog is 314,238. Only those two predecessor files
change. The four added encounter members match the standalone byte-for-byte. Battle39 and
its outcomes remain mounted. Map28's northern warp is replaced, Map54 gains its visual
and indexed palette, and sprites 98, 116 and 139 join the inherited field sprites. The catalog
adds 29 texts and four enemy names. All scratch, including the locked build, fits in 2 GiB
of disk space. Use one SDK job at a time with a 2 GiB memory ceiling.

From `remake/`, run the cases in separate processes against the locked Release build. The
reader derives the starting display from the admitted field. The ordinary step starts the
opening. To compare the inherited members directly, enumerate the labyrinth files by
relative path, excluding `world.json` and `world.zh-CN.json`, and byte-compare each with
the same candidate member. Compare `inputs/battle40/{placement.json,scene.json,terrain.bin}`
with the bundle's `encounter/` files and `inputs/battle40/battle-scenes.json` with its
`scenes/battle-scenes.json`.

```powershell
$env:SF2_PRIVATE_BATTLE40_WORLD = (Resolve-Path $candidate).Path
$env:SF2_PRIVATE_DEVILS_HEAD_LABYRINTH = $env:SF2_PRIVATE_BATTLE40_WORLD
$env:SF2_PRIVATE_BATTLE40_ROOT = (Resolve-Path $bundle).Path
$env:SF2_PRIVATE_BATTLE40_OPENING_INPUTS = (Resolve-Path "$maze/opening-inputs").Path
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
foreach ($case in 'Battle40EntryTests', 'OddEyeRosterUsesTheMap54FieldOrdersAndSourceEquipment',
    'TheOpenedHeadAdmitsTheSwordAndFollowersAndRestoresWalkingOutside') {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter "FullyQualifiedName~$case"
    if ($LASTEXITCODE) { throw "Failed $case" }
}
```

## Battlefield and ordinary control

The private reader admits `VERSUS_ODD_EYE` with the Map54 crop at (0,0), 32×44, twelve
formation positions, twenty STARTING enemies, four activation polygons and point 0 at (16,5).
The 438 placement bytes in source macro order match retail `[0x1B6538,0x1B66EE)`.
The 346 compressed terrain bytes match `[0x1B0B46,0x1B0CA0)` and decode to a 48×48 grid.
The field reader binds the prepared Map54 atlas, blocks and view areas. The battle scenes
use fixed background and ground 25.
[Original initialization](../../../docs/research/chapters/final-confrontations-ending/battle40-initialization-and-opening.md) ·
[Transport pins](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs)

| Enemy | Battle body / palette | Walking sprite | Equipped weapon |
| --- | --- | ---: | --- |
| Odd Eye | 52 / 0 | 160 | Counter Sword |
| Demon Master | 39 / 1 | 139 | Mystery Staff |
| Evil Bishop | 42 / 2 | 148 | Great Rod |
| Dark Gunner | 34 / 2 | 129 | Buster Shot |
| Hydra | 19 / 0 | 97 | — |
| Chaos Warrior | 20 / 0 | 98 | — |
| Demon | 29 / 1 | 116 | — |
| White Dragon | 30 / 1 | 115 | — |
| Chaos Wizard | 38 / 1 | 138 | Great Rod |
| Cyclops | 17 / 0 | 95 | — |

All twenty actors start with full HP, their source positions, both orders, both region
assignments and initial activation words. Slot 142 keeps its equipped Great Rod. AddItem
masks placement word `0x6007` to Fairy Tear 7 in the second slot. Odd Eye's packed agility
195 gives agility 67 and two queue entries. His Counter Sword yields 119 attack. Each of the
three new critical profiles uses a 1/4 draw. Odd Eye inflicts sleep with a 1/8 double and
1/4 counter. Chaos Warrior inflicts stun with a 1/16 double and counter. Demon drains MP
with a 1/32 double and 1/16 counter. Separate controlled strikes with the bound actors
exercise sleep, stun and MP transfer.
[Source loadouts and refresh](../../../docs/research/chapters/final-confrontations-ending/battle40-initialization-and-opening.md#fresh-stats-holdings-and-reconstruction)

Bowie starts at (15,35), walks two tiles north and two east to (17,33) and chooses Stay.
He chooses Stay again in round 2. White Dragon 147's action message precedes its first
physical strike. Bowie goes from 220 to 215 HP. Result acknowledgement closes the scene
and the next Confirm opens ActionChoice. The four region flags are still clear.

A separate start walks three tiles north to (15,32). At the next round check the dispatcher
selects region 0, sets F387 and stops at the unsupported `rbcs_battle40_1` body with F388
clear. The second source row binds region 1 and F388 to `rbcs_battle40_2`. Both rows
remain mounted in the composed world. The [battle working layout design](battle-map-layout-design.md)
defines how both scenes will change the live board, survive waits and continue combat.
Active-battle execution and rendering of those copies are pending.
[Original regions and dispatcher](../../../docs/research/chapters/final-confrontations-ending/battle40-regions-terrain-and-first-control.md) ·
[Chapter flags](../content/campaign-flags-late-campaign.md#odd-eye)

## Odd Eye's beam

The private reader binds spell byte 43 to ODDEYE 1. It costs 0 MP, has base power 20,
center range 1–3, Manhattan radius 1, lightning element and selector 31 (`ODD_EYE_BEAM`).
Its sole property is TYPE_ATTACK. The pinned cast dispatcher jumps to `spellEffect_Bolt`,
which uses a 1/8 critical draw for each recipient.
[Spell record](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spelldefs.asm#L730) ·
[Element](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spellelements.asm#L51) ·
[Cast dispatch](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/castspell.asm#L68)

In the authored spell yard the source leader starts at (7,2) with zero MP and silence
`0x0300`. After the scout stays, ordinary enemy AI moves Odd Eye to (4,2) and chooses the
resistant ally at (1,2) as the center. The action hits the adjacent scout first for 25
damage, then the center for 12. Each target gets a range-eight critical draw, HP change
and result acknowledgement. MP stays zero. The session returns to a player action menu.
**Unknown:** An ODDEYE cast on the actual Map54 field, native graphics, audio and timing,
and display of original message 320.
[Source message selection](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/createbattlescenemessage.asm#L58)

## Reproduce the standalone encounter

Select the registered US ROM as `$rom`, SF2DISASM revision
`c834c652b6862bc5679fd7f69a38a7093206efc6` as `$pinnedSource`, the canonical map import
as `$canonicalMapImport` and retail-v1 from product-assets revision
`bae351a75fe36d1675877ef6af36e4b0ba6cc317` as `$library`. Use the retained Battle39
standalone as `$prior` and the Devil's Head labyrinth candidate's `opening-inputs` as
`$opening`. The reader takes only STATIC_DATA, ENEMY_DATA and ENEMY_GOLD from that directory.
Set `$scratch` to a new absolute path under this checkout's ignored `local/`. Allow 1 GiB for
the bundle, transport comparison and build scratch, with one 2 GiB SDK process tree at a time.
[Registered inputs](../../../docs/operations/local-private-inputs.md) ·
[Standalone producer](../../../src/sf2tool/remake_battle40_content.py)

```powershell
. ./local/private-inputs.ps1
uv run --locked sf2 rom verify
New-Item -ItemType Directory -Path $scratch | Out-Null
$start = Get-Content -Raw -LiteralPath "$prior/start/controlled-start.json" | ConvertFrom-Json
$start.id = 'private-local-battle40-odd-eye-v1'
$start.evidenceOwner = 'battle40-odd-eye'
$start.bridgeBoundary = 'Standalone Battle40 with pre-refreshed Bowie at source formation slot zero.'
$start.battle = 40
$start | ConvertTo-Json -Depth 15 | Set-Content -Encoding utf8 -LiteralPath "$scratch/start.json"
$bundle = Join-Path $scratch 'standalone'
uv run --locked python -m sf2tool.remake_battle40_content --upstream $pinnedSource --rom $rom `
    --canonical $canonicalMapImport --library $library --donor "$prior/scenes/battle-scenes.json" `
    --controlled-start "$scratch/start.json" --output $bundle > "$scratch/producer.json"
uv run --locked python -m sf2tool.remake_exploration_battles --battle 40 --upstream $pinnedSource `
    --rom $rom --output "$scratch/transport-check"
```

The six files occupy 7,530,626 bytes with the Windows controlled start (1,099 bytes).
The battle scenes occupy 7,449,696 bytes and the battlefield occupies 68,091. The placement,
scene and compressed terrain compare byte-for-byte with the independent transport run.
Retain the six-file directory and producer receipt together for the later world mount.

From `remake/`, run the cases against the locked Release build of Engine.Tests. The start
retains Bowie's 220 HP, defense 100, move 6 and seeds 123/456. Both roots and the shared
definitions can be selected again after relocation.
[Locked build](../development-and-verification.md#locked-net-workflow)

```powershell
$env:SF2_PRIVATE_BATTLE40_ROOT = (Resolve-Path -LiteralPath $bundle).Path
$env:SF2_PRIVATE_BATTLE39_ROOT = (Resolve-Path -LiteralPath $prior).Path
$env:SF2_PRIVATE_BATTLE40_OPENING_INPUTS = $env:SF2_PRIVATE_BATTLE39_OPENING_INPUTS = (Resolve-Path $opening).Path
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$filter = 'FullyQualifiedName~Battle40ContentTests|FullyQualifiedName~ShrineRosterCarriesPlacedItemsAndBindsTheMap66Battlefield'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
    --artifacts-path $artifacts --filter $filter
```

The first Battle40 read stopped at the prior unconditional `region-program-table` check.
The standalone carries both source trigger rows through dispatch. An early route stayed
at (15,33) for two rounds without taking damage. The eastward approach reaches the White
Dragon. The initial spell-yard check read the first recipient as the AI's center and then
counted the next turn's results in the first cast. The corrected case reads the AI choice
and acknowledges both recipients before settling the remaining turns.
