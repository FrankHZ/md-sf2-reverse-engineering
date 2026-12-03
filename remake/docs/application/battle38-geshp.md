# Geshp and the hidden rocks on Map66

**Standard rigor.** This chapter admits an independent Battle38 from a declared local force.
Its acceptance boundary is ordinary battle input after a region-triggered Burst Rock explosion,
with separate action checks for Geshp and the White Dragon. The selected campaign still ends
at Battle31. The Battle37 return, Map66 walking zone, Geshp opening and outcome have separate
callers. [Campaign boundary](remaining-campaign-risk-baseline.md) ·
[Map66 admission research](../../../docs/research/chapters/moun-nazca-grans/granseal-overworld-return-and-battle38-admission.md)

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

**Unknown:** Travel from the returned Battle37 force, ordinary Map66 admission and opening,
the Geshp aftermath, natural victory, save/cold continuation, native presentation and original
animation/audio timing. The party, vitals and seeds below are controlled starts.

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
