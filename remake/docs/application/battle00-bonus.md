# Battle00 on Map63

**Confirmed:** An independent managed GameSession loads Versus All Bosses and gives Bowie control after enemy attacks and a Prism Flower shot. The connected campaign consumes the typed `ResetAfterBonus` request on the same session. The ending-only predecessor retains its explicit frontier. Formal campaign selection remains Battle31. Standard rigor applies because the encounter uses the existing transport, private readers and combat rules. Acceptance covers the complete field and roster, both source laser directions and the return to usable input. [Ending caller](ending-witch-design.md#verified-remake-boundary) · [Session cases](../../tests/Sf2.Remake.Engine.Tests/Battle00ContentTests.cs)

## Field and combatants

**Confirmed:** The pinned spriteset declares twelve ally positions, twelve starting enemies, two quadrilateral regions and two AI points, (18,5) and (15,22). The 32×36 battle crop starts at (0,12) in Map63’s 64×64 layout. The active map area extends from (0,12) through (31,63). The session compares every cropped block at battle (x,y) with map (x,y+12). Movement uses a separate 48×48 terrain table. Bowie occupies the first ally placement at battle (15,27). [Original formation and map contract](../../../docs/research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md)

| Source slot | Enemy | Battle position | Equipped item | Learned spell |
| --- | --- | --- | --- | --- |
| 128 | Zeon | 18,5 | — | DEMON 2 |
| 129 | Dark Smoke | 12,17 | — | DISPEL 1 |
| 130 | King | 22,19 | Flail | BLAZE 2 |
| 131 | Willard | 10,18 | — | — |
| 132 | Zalbard | 15,14 | — | BOLT 2 |
| 133 | Cameela | 19,15 | Iron Ball | — |
| 134 | Red Baron | 20,6 | Dark Sword | — |
| 135 | Geshp | 21,11 | Flail | FREEZE 4 |
| 136 | Odd Eye | 12,11 | Counter Sword | ODDEYE 1 |
| 137 | Galam | 15,7 | Demon Rod | DEMON 1 |
| 138 | Prism Flower | 5,20 | — | LASER 1, fires right |
| 139 | Prism Flower | 27,13 | — | LASER 1, fires left |

The ten bosses each receive two queue entries and each flower receives one. Primary orders include both move-to points and follow-enemy orders. Cameela and Geshp read region 1, Odd Eye and Galam read region 0. Each secondary order is NONE with region 15. Battle00 has no leader sweep, action drop or neutral placement. In the original, victory requires clearing the countable enemies. Defeating Zeon alone leaves the battle running while another countable enemy survives. [Source contract](../../../docs/research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md)

The Battle43 scene supplies common presentation. The producer mounts the Battle00 actors, walking sprites, bodies and palettes and removes the donor’s neutral Elis. Ordinary combat uses Underground Shrine background 29 and ground 29. The original `GetBattlesceneBackground` checks enemy identity before the battle selector, so Zeon selects background 27 and retains ground 29. The laser table binds direction by logical enemy slot, independently of walking-sprite facing. [Scene producer](../../../src/sf2tool/remake_battle00_content.py) · [Encounter bindings](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs)

## Player input

| Controlled managed start | Observed play |
| --- | --- |
| One pre-refreshed Bowie at (15,27), level 30, 220 HP, defense 100, agility 100, movement 6, main/thinking seeds 123/456 | Three north steps and Stay at (15,24) let Willard hit Bowie for 1 HP, then Dark Smoke for 1 HP. Each attack delivered its action and result messages. At 218 HP Bowie’s next Confirm opened ActionChoice. |
| Same reader and full roster, with Bowie at (11,21), zero gold, initialized combatants and the live seeds from the opened package | One north step and Stay at (11,20) placed Bowie on slot 138’s eastward ray. Region 0 activated. The flower cleared Tested, the action message completed, Bowie fell from 220 to 205 HP and the result message completed. Ordinary enemy turns followed. Bowie’s next Confirm opened ActionChoice. |

The formation, field, ordered actions and both next menus are exercised through the real reader and session. The eastern flower’s left direction is checked directly in the admitted definition. **Unknown:** natural arrival and victory, all-boss action coverage, continuation of a finished bonus session after restart, a full native ending and original post-reset SRAM retention. A local cold store read already confirms the independent remake completion record. [Behavior cases](../../tests/Sf2.Remake.Engine.Tests/Battle00ContentTests.cs) · [Completion store observation](ending-witch-design.md#verified-remake-boundary)

The connected farewell carries the live roster, both seeds and storage into this board. Ordinary last-enemy victory, leader defeat and both paid exits finish the EndGame caller. In Godot, the fourth inspection option refuses Suspend, and a paid EGRESS returns to the title. Cancelling New Game and continuing the existing primary restores a new playable session on Map3. [Connected implementation, commands and measured boundaries](battle00-terminal-design.md#connected-verification)

## Reproduce the standalone visit

Use the registered USA ROM, pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`, canonical map import, the registered `runtime/retail-v1` library, the retained Battle43 standalone directory (`$donor`) and a fresh ignored worktree-local task directory (`$scratch`). The retained Battle00 start can be supplied verbatim. To reconstruct it from the neighbor, keep the Battle43 ally, seeds and policy and change the declaration as below.

```powershell
. ./local/private-inputs.ps1
$start = Get-Content -Raw -LiteralPath "$donor/start/controlled-start.json" | ConvertFrom-Json
$start.id = 'private-local-battle00-bonus-v1'
$start.evidenceOwner = 'battle00-bonus'
$start.bridgeBoundary = 'Standalone Battle00 with pre-refreshed Bowie at source formation slot zero.'
$start.battle = 0
$start | ConvertTo-Json -Depth 8 | Set-Content -Encoding utf8 -LiteralPath "$scratch/start.json"
uv run --locked python -m sf2tool.remake_battle00_content --upstream $pinnedSource --rom $registeredRom `
    --library $library --canonical $canonical --donor "$donor/scenes/battle-scenes.json" `
    --controlled-start "$scratch/start.json" --output "$scratch/produced" > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Battle00 preparation failed' }
Rename-Item -LiteralPath "$scratch/produced" -NewName standalone
```

**Confirmed:** The relocated six files total 7,821,705 bytes, including the 7,656,875-byte scene and 154,635-byte field. An independent invocation of `python -m sf2tool.remake_exploration_battles --battle 0 --upstream $pinnedSource --rom $registeredRom --output $secondTransport` produced three byte-identical encounter files. Re-encoding the four counts, 24 combatant records, two 12-byte regions and two byte-pair points with the pinned `sf2macros.asm` and `sf2enums.asm` matched ROM [0x1B31A2, 0x1B32E2). The 396 stored terrain bytes matched ROM [0x1AD1B8, 0x1AD344), and both streams decoded to the same 2,304 bytes. The production C# decoder also verified the decoded identity at admission. [Transport](../../../src/sf2tool/remake_exploration_battles.py) · [Pinned reader](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs)

The direct prepared-resource comparison covered all 4,096 layout words, the block set, atlas, three selected backdrop rasters, 52 enemy body frames, 33 ordinary walking directions and seven portraits. Zeon’s reconstructed special sheet matched the retained Battle43 field. The producer checks the prepared map area, blocks and layout against the canonical import. [Field producer](../../../src/sf2tool/remake_battle34_content.py)

Read the relocated directory with the three registered opening definitions for static data, enemies and enemy gold. In the [locked SDK environment](../development-and-verification.md#locked-net-workflow), from `remake/`, select the task-local restored and built Release artifacts. The narrow filter includes the affected Battle43 ordinary control case.

```powershell
$env:SF2_PRIVATE_BATTLE00_ROOT = $relocatedBattle00
$env:SF2_PRIVATE_BATTLE00_OPENING_INPUTS = $openingInputs
$env:SF2_PRIVATE_BATTLE43_ROOT = $donor
$env:SF2_PRIVATE_BATTLE43_OPENING_INPUTS = $openingInputs
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$filter = 'FullyQualifiedName~Battle00ContentTests|FullyQualifiedName~Battle43ContentTests.BowieStepsNorthAndRegainsTheActionMenu'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests --artifacts-path $artifacts -c Release `
    --no-restore --no-build --filter $filter --results-directory "$scratch/results"
```
