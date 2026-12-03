# Geshp and the hidden rocks on Map66

**Standard rigor.** The Battle37 outcome world supplies the field, party definitions and paired
catalog for the Map77 south scroll and the Map66 admission to Geshp's opening and first action
menu. An independent encounter covers the first Burst Rock explosion, Geshp and the White Dragon.
The formal campaign selection ends at Battle31. [Campaign boundary](remaining-campaign-risk-baseline.md) ·
[Map66 admission research](../../../docs/research/chapters/moun-nazca-grans/granseal-overworld-return-and-battle38-admission.md)

## Map77 south scroll and the Geshp opening

**Confirmed:** A managed session starts at (31,62) on Map77 with F537 held. South crosses
the marked Y63 edge and arrives at Map66 (31,1) facing Down. North crosses Y0
and returns to Map77 (31,62) facing Up. The next North reaches (31,61). Both scrolls carry
the physical slots, aliases and follower links, including Zynk. The party, inventory,
gold, flags and Roft church refuge survive both transfers. The Map77 battle route and Dry Stone
frontier retain their predecessor definitions. [Managed entry cases](../../tests/Sf2.Remake.Engine.Tests/Battle38EntryTests.cs)

**Confirmed:** A second local start places the party at Map66 (30,8), on the drawbridge side
of Galam. South steps onto the marked (30,9). With F537 held and F538 clear, the zone sets
F438 and requests the current map. Its battle scan visits 2, 3, 4, 6 and 38 in source order.
The earlier unlocks are clear here. The first four routes and the Y28/default zone definitions
match the Battle37 outcome world. The scroll and zone were exercised from separate starts.
[Original route and scan](../../../docs/research/chapters/moun-nazca-grans/granseal-overworld-return-and-battle38-admission.md) ·
[Northern Grans and the Galam approaches](pre-voyage-optional-locations.md#southern-shrine-and-excluded-connections)

The scene loads Map66 with its overworld followers. At line 3003 Bowie stands at (14,11),
Peter at (13,10), the F65 Caravan at (14,10), and Astral at (15,10). The F76 branch
places Zynk at (63,63). Geshp starts at (13,23). The camera moves from (9,6) to (9,19)
at speed setting 48, and Geshp moves to (13,21). All nine lines 3003–3011
resolve in the paired zh-CN catalog. Geshp speaks as entity 128, Astral as entity 31,
and line 3008 resolves LEADER to Bowie. [Pinned opening](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/battles/entries/battle38/cs_beforebattle.asm)

Battle Theme 1 selects command 34, Timer B BD. With quake amplitude 4, the opening requests
Bolt Spell and a four-pulse white flash (30 logical ticks), then Battlefield Death and a
seven-pulse white flash (56 logical ticks for source operand 50). The sound waits carry source
names. The finite command 119 recording uses CB under the requested BD through the existing
selector. Command 116 resolves to BD. After both acknowledgements the program clears the
quake and finishes. F488 is clear at battle initialization and held at first control.
An ordinary Confirm opens ActionChoice. The world start supplies members 0 and 7 active,
22 and 24 in reserve, their HP/MP and equipment, 60 gold, item custody and the Roft refuge.
Zynk's F26/F58 stay clear. [Finite sound selection](../godot/audio.md#explicit-finite-defaults)

With F537 clear, or with F537 and F538 both held, the same zone leaves F438 clear and accepts
the next field step to (30,10). With F537 and F488 held and F538 clear, the step admits Battle38,
skips all nine lines and reaches the first action menu. **Unknown:** Continuous traversal from
Lemon's return through Galam, the Geshp outcome and subsequent route, natural victory, save/cold
continuation, native presentation and hardware timing.

### Reproduce world entry

Use the registered source, canonical map, retail-v1 library and full-text localization root.
Set `$battle37World` to the retained Battle37 **outcome** candidate with its paired catalog
and opening inputs. Set `$battle38` to the admitted standalone package. Select a fresh
`$candidate` under this worktree's ignored `local/`. Budget 2 GiB for task files and each
producer or reader process tree, with at least 3 GiB free. The producer copies the predecessor
once, rewrites the world and catalog, and copies four encounter files from the standalone.
The world reader uses the field party supplied at session start.

```powershell
. ./local/private-inputs.ps1
uv run --locked sf2 rom verify
uv run --locked python -m sf2tool.remake_battle38_content --world-entry $battle38 `
    --base $battle37World --upstream $pinnedSource --canonical $canonicalMapImport `
    --library "$env:SF2_PRODUCT_ASSET_ROOT/runtime/retail-v1" `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" --output $candidate
$env:SF2_PRIVATE_BATTLE38_WORLD = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_BATTLE37_WORLD = $env:SF2_PRIVATE_BATTLE38_WORLD
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
# From remake/, after the locked Release build, use its artifact location.
$project = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
foreach ($filter in 'Battle38EntryTests','SouthernWarpAndZonePlayTheRedBaronOpeningBeforeFirstControl') {
    & $env:DOTNET_BIN test $project --no-build --no-restore -c Release --artifacts-path $artifacts `
        --filter "FullyQualifiedName~$filter"
    if ($LASTEXITCODE) { throw "Test failed for $filter" }
}
```

The candidate contains 229 files and occupies 503,130,314 bytes, a net increase of
7,408,258 bytes. The rewritten world occupies 104,375,765 bytes and the catalog 306,988.
Direct comparison found 223 byte-identical inherited files and four additions identical to
their standalone inputs. The two new programs have 17 and 59 instructions. Field sprites
95, 96, 115 and 129, nine catalog lines and five enemy names were added.

The first producer attempt revealed that an earlier flag-switched Map66 exit expands to two
runtime rows. The north scroll resolves its original row 9 by its frontier identifier
at runtime index 10. The first managed run passed the scrolls, the zone guards and the
seen-opening case. The opening observation expected a numeric sound operand and stopped at
the named Bolt Spell wait. After checking the named resource and finite selection, that case
passed through the final flash and first menu. The seen-opening case with the shared custody
and walking-resource assertions and the neighboring Red Baron opening also passed.

## Standalone encounter

**Confirmed:** The [producer](../../../src/sf2tool/remake_battle38_content.py) joins the pinned
US spriteset at `[0x1B6250, 0x1B63FA)` and compressed terrain at
`[1771446, 1771940)` to the canonical map import and retail-v1 prepared assets. The Battle37
scene supplies existing common resources. The selected enemy bodies, palettes, animations,
walking records and terrain backdrops come from Battle38's own selection. The production
[encounter reader](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs)
pins both exported documents, source identity, terrain bytes and ROM ranges.
[Original initialization](../../../docs/research/chapters/moun-nazca-grans/battle38-initialization-and-opening.md)

**Confirmed:** `PrivateBattleScenarioReader` and `GameSession.Start` load the Map66 crop at
(17,0), 32×32, with twelve formation positions, twenty enemies, three regions and one AI point
at (7,27). The field sidecar resolves the atlas, blocks, view areas and walking resources.
The battle scene resolves frames for all twenty slots and per-cell background/ground pairs.
The eleven starting enemies occupy their source positions. Slots 139–147 are Burst Rocks
with zero current and maximum HP and no field position until their regions activate.

| Source species | Body / palette | Walking sprite | Equipped |
| --- | --- | ---: | --- |
| Geshp (95) | 51 / 0 | 159 | Flail |
| Dark Gunner (65) | 34 / 2 | 129 | Buster Shot |
| White Dragon (51) | 30 / 1 | 115 | — |
| Cyclops (31) | 17 / 0 | 95 | — |
| Mist Demon (50) | 22 / 3 | 114 | — |
| Chaos Wizard (74) | 38 / 1 | 138 | Great Rod |
| Evil Bishop (84) | 42 / 2 | 148 | Great Rod |
| Hell Hound (29) | 14 / 1 | 93 | — |
| Minotaur (30) | 16 / 1 | 94 | Atlas Axe |
| Burst Rock (32) | 18 / 0 | 96 | — |

Geshp's raw agility 191 gives 63 agility and two first-round entries. His equipped attack
is 116. His prowess gives a one-in-four critical with a quarter damage bonus, a one-in-eight
double and a one-in-eight counter. Evil Bishop 134 carries its placed Fairy Tear as item 7 in
the slot after its equipped rod. [Original equipment and item initialization](../../../docs/research/chapters/moun-nazca-grans/battle38-initialization-and-opening.md#placed-fairy-tear-versus-copied-equipment)

## Managed battle actions

**Confirmed:** With initial seeds 123 and 456, a 220-HP Bowie walks south three steps from
(13,11) and chooses Stay at (13,14). Region 0 activates. Rocks 139, 140 and 141 appear in
source order with 45 HP each. Bowie chooses Stay again. Rock 139 announces its explosion
and consumes its own 45 HP. Bowie falls from 143 HP to 128. The blast also hits the Chaos
Wizard, Evil Bishop and Hell Hound. The result messages, scene end and field cleanup complete,
and Bowie's next Confirm opens his action menu. Geshp took his move/pursuit branch on this
route. [Managed cases](../../tests/Sf2.Remake.Engine.Tests/Battle38ContentTests.cs) ·
[Activation research](../../../docs/research/chapters/moun-nazca-grans/battle38-activation-and-first-turn-dispatch.md) ·
[Burst Rock settlement and project-authored presentation](../domain/burst-rock-design.md)

**Confirmed:** Two action checks reuse the admitted enemy deployments and spell definitions
on the authored spell yard. Local starting vitals and seeds precede ordinary Stay. Geshp's
point order lets him reach a range-three shot. He casts FREEZE 4 (ice, power 50, radius 0,
selector 98), spends his 12 MP and deals 48 damage. The White Dragon's SNOW 1 is source spell
18, power 20, range one, radius zero and selector 55. It uses the ice resistance field and the
one-in-32 critical rule. Under SILENCE with zero MP it deals 21 damage to a neutral opponent
and 11 with major ice resistance under the same seed. Both actions complete their messages,
damage and next player input. [Spell rows](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spelldefs.asm) ·
[Elements](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spellelements.asm) ·
[Effect dispatch](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/castspell.asm)

The standalone party, vitals and seeds below are controlled starts. Its 220-HP Bowie belongs
to the rock encounter check. The world-entry cases use the field party.

## Reproduce with registered inputs

Use SF2DISASM at `c834c652b6862bc5679fd7f69a38a7093206efc6` and the retail-v1 library from
product-assets `bae351a75fe36d1675877ef6af36e4b0ba6cc317`. Set `$pinnedSource`, `$rom` and
`$canonicalMapImport` to their registered inputs, `$battle37` to the retained standalone
Battle37 directory, and `$opening` to the retained Battle37 candidate's `opening-inputs`.
Only its static, enemy and gold JSON files are needed. Select a new absolute `$scratch`
under this worktree's ignored `local/`.

```powershell
. ./local/private-inputs.ps1
uv run --locked sf2 rom verify
New-Item -ItemType Directory -Path $scratch | Out-Null
$start = Get-Content -Raw -LiteralPath "$battle37/start/controlled-start.json" | ConvertFrom-Json
$start.battle = 38
$start.id = 'private-local-battle38-geshp-v1'
$start.evidenceOwner = 'battle38-geshp'
$start.bridgeBoundary = 'Standalone Battle38 with pre-refreshed Bowie at source formation slot zero.'
$start.allies[0].hp = $start.allies[0].maxHp = 220
$start | ConvertTo-Json -Depth 15 | Set-Content -Encoding utf8 -LiteralPath "$scratch/start.json"
$bundle = Join-Path $scratch 'standalone'
uv run --locked python -m sf2tool.remake_battle38_content --upstream $pinnedSource --rom $rom `
    --library "$env:SF2_PRODUCT_ASSET_ROOT/runtime/retail-v1" --canonical $canonicalMapImport `
    --donor "$battle37/scenes/battle-scenes.json" --controlled-start "$scratch/start.json" `
    --output $bundle > "$scratch/producer.json"
$env:SF2_PRIVATE_BATTLE38_ROOT = $bundle
$env:SF2_PRIVATE_BATTLE37_ROOT = $battle37
$env:SF2_PRIVATE_BATTLE38_OPENING_INPUTS = $opening
$env:SF2_PRIVATE_BATTLE37_OPENING_INPUTS = $opening
```

Run from `remake/` after the [locked Release build](../development-and-verification.md#locked-net-workflow),
using its artifact directory if redirected.

```powershell
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$filter = 'FullyQualifiedName~Battle38ContentTests|FullyQualifiedName~RedBaronRosterEquips|FullyQualifiedName~EnemyFreezeRejects'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-restore --no-build --filter $filter
```

The six-file package uses 7,480,655 bytes with this start. Keep the package and its producer
receipt for the world-entry caller. The initial 80-HP approach exposed the White Dragon's
unsupported packed SNOW book. After binding SNOW, that start reached the unsupported
leader-defeat program. The surviving 220-HP route exercises the same source placements
and orders through the next input. The spell-yard pilot required explicit accounting in its
authored start. Its first White Dragon seed selected a physical attack. The damage comparison
uses seed `0x00021234` for both resistance values.
