# Battle36, the Prism Flowers and the road to Galam

## Chapter agreement

[Issue #2614](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2614) continues
from [Roft](battle35-roft-return.md) under the [campaign agreement](remaining-campaign-risk-baseline.md).
Chapter rigor is **High**. Overworld entry, the before-battle program, ordinary combat, outcome
routing and the usable field return each depend on different state. The private world now connects the
west road from Roft through Map77 to both Battle36 entrances. A controlled session plays the
complete opening and reaches the first ordinary battle action menu. The standalone encounter
supports a multi-target Prism laser through both acknowledgements. The private outcome candidate
plays Geshp's scene after a debug-triggered victory, restores walking on Map53 and supports
paid EGRESS to the recorded Roft church.

On the [published pair](campaign-ending-publication.md), the [late Galam visit](galam-late-return.md)
connects the post-Red-Baron south crossing to town, the drawbridge and Geshp’s first menu. Natural
victory, natural Battle Sword acquisition, ordinary defeat, Angel Wing retreat, inherited saves,
cold Continue, native chapter entry and return, and audio remain **Unknown** here.
The [native short case](../evidence/mid-late-showcase-e2e.md#battle36-prism-flowers)
starts directly in the selected campaign encounter with a prepared solo Bowie.
It covers flower 134 firing north, ordered hits on Bowie and Dragonewt 139 and the next
action menu with battle animations on and off. The campaign start retains opening gear.
The standalone rule case below uses a Short Sword.
The [entry evidence](../../../docs/research/chapters/moun-nazca-grans/roft-to-galam-and-battle36-admission.md)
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

## Western road and opening

**Confirmed:** The [world-entry cases](../../tests/Sf2.Remake.Engine.Tests/Battle36EntryTests.cs)
read the Roft-derived candidate with `OpeningNewGameReader` and its paired `DisplayCatalogReader`.
The starts select living Bowie and Peter as active, following Zynk (F76), Astral as FOLLOWER_B,
60 gold, the Dojo refuge and the post-crash F436 unlock. F535 is held. Each case uses ordinary
movement on the working layout.

| Route | Observed result |
| --- | --- |
| Map76 (1,32), West, then East | The west scroll places Bowie at (62,32) facing left on Map77. The east scroll returns him to (1,32) facing right on Map76. Entity slots, aliases, follower leaders, temporary F256, party resources and the refuge survive both scrolls. The next East reaches (2,32). |
| Map76 (1,32) to the northern entrance | West crosses to Map77. Five more West inputs reach (57,32). South enters the marked y33 row targeting Map53 (19,1) facing down. With F486 clear the session plays the before program, loads Battle36 and sets F486. F436 stays set. |
| Map77 (57,35) to the southern entrance | North enters the marked y34 row targeting Map53 (10,30) facing up. With F486 and F536 held, the session skips the opening, clears F436 and admits Battle36 on this scan. |

**Confirmed:** The opening loads the Map53 scene and its seven extra entities. On Geshp's first
line, Bowie, Peter, FOLLOWER_B and the Caravan have completed their four-tile approach. Following
Zynk stands at (63,62). Four Geshp lines precede the flower animations, the 40-tick wait, Peter's
question and Astral's two replies. All seven lines (2946–2952) resolve to zh-CN with their actual
speakers and no fallback or name diagnostic. The last line binds the current leader. Bowie's nod
runs before the ordinary battle load. Both entries reach a movement selection with the 20
initialized enemies, eight directional Prism bindings, active Bowie and Peter, 60 gold and the
Dojo refuge. Confirm opens the action menu. The continuous northern route also retains the active
members' carried items.

**Confirmed on the Battle36 build:** Map77's default zone tests F537, sets F437 and requests a CURRENT reload. The
Battle37 route retains its own unlock and completion flags and reports unavailable. The Dry Stone
item row retains its occupied position (43,42), left facing and item selector at a named frontier.
The Dwarven Village and southern regional exits also retain their frontier rows. Map53's north
and south exits bind back to Map77 (57,32) and (57,35), both facing down. Map53 already had a
null setup and an on-load program ending immediately in the Roft predecessor. The producer
preserves that binding and the Nazca shootdown resources. The outcome candidate below exercises
ordinary field arrival on Map53. Walking either exit from that return, Battle37, the Dry Stone
branch, hardware timing, native visuals and audio, and suspended F88 entry remain **Unknown** here.
See [later village access](../evidence/dwarven-village-publication.md#debug-and-save-locations).

## Reproduce the world entry

Use the pinned source, canonical import and prepared retail-v1 library described above.
Set `$roft` to the retained complete Roft town candidate (including its six `opening-inputs`),
`$bundle` to the standalone Battle36 directory, `$locale` to the full-text localization authority
and `$candidate` to a fresh ignored output directory under this worktree's `local/`.
The producer reads the accepted placement, scene, terrain and battle scene directly and compares
the standalone field sidecar with the existing Map53 geometry, atlas and blocks.

```powershell
. ./local/private-inputs.ps1
uv run --locked python -m sf2tool.remake_battle36_content --world-entry $bundle --base $roft `
    --upstream $pinnedSource --canonical $canonicalMapImport `
    --library "$env:SF2_PRODUCT_ASSET_ROOT/runtime/retail-v1" `
    --corpus "$locale/source.jsonl" --names "$locale/names.zh-CN.jsonl" --output $candidate
$env:SF2_PRIVATE_BATTLE36_WORLD = (Resolve-Path -LiteralPath $candidate).Path
```

From `remake/` after the locked Release build, run the three private sessions with the registered
SDK and `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`.

```powershell
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests --no-restore --no-build -c Release `
    --filter 'FullyQualifiedName~Battle36EntryTests'
```

The source candidate has 217 files totaling 480,963,454 bytes. Budget one complete candidate write,
roughly 489 MB, including the 104 MB world rewrite and 7–12 MB of growth. Reserve 2 GiB for the
reader process. The observed output is 221 files totaling 488,332,263 bytes (7,368,809 bytes of
growth), with 73 maps, 36 encounters and nine added programs. Direct member comparison found 215
byte-identical inherited files and four byte-identical Battle36 inputs. Only the inherited world
and catalog changed. The catalog adds the seven lines and two enemy names. Map77 adds one field
visual. Existing walking, portrait and audio records cover the scene.

All three private cases passed with zero skips. The first test build reported CS1503 on the
unsigned gold assertion, and the first producer lint check found two overlong lines. Both passed
after correction. An initial offline adapter restore rejected the installation's three runtime
package archives with NU1403. The task-local feed from the locked NuGet archives then restored
and compiled the same adapter. The outcome producer reads this world-entry candidate.

## Battle36 victory and paid retreat

**Confirmed:** The [outcome cases](../../tests/Sf2.Remake.Engine.Tests/Battle36OutcomeTests.cs)
enter from Map77 (57,35) with an ordinary step north. The controlled party has active Bowie
and Peter, following Zynk, a recorded Roft refuge, and F399, F486 and F910 held. Bowie's
80 HP and 100 defense allow him to finish a turn on the battlefield.

| Player path | Observed result |
| --- | --- |
| First victory with F536 clear | Bowie moves west from (19,5) to (18,5) and chooses Stay. At the next player input, one `DebugWinBattle` starts the normal victory program. The complete Geshp scene plays. The return restores the first active ally's pre-scene position (18,5) and facing on Map53. The display reaches its base palette and East reaches (19,5). |
| Victory on completed admission | Starting with F436 and F536 held admits the battle and clears F436. Victory enters the return program directly, displays no dialogue and leaves F536 held. Ordinary movement works on Map53. |
| Paid EGRESS | Bowie casts EGRESS 1 and spends 8 MP before field recovery. Reveal and acknowledgement complete the retreat text. The current refuge selects Map38 (21,27) facing right. West reaches (20,27) with F536 clear. |

**Confirmed:** The first victory runs `abcs_battle36` and `cs_4D9F0`. On Map53, Bowie stands at
(11,20), Peter at (10,19), Astral at (12,19), Geshp at (11,23) and the Caravan at (11,19).
F76 places Zynk at (63,62). Geshp's mosaic-out, fade-in and mosaic-in precede his jump and
five-tick wait. His left/right action runs during the 120-tick wait. Lines 2953–2955 resolve
through the paired Chinese catalog with speaker 128 and no name diagnostics. Geshp faces down
for the first two lines and up while addressing the active leader on the third. After his last
mosaic-out the Caravan follows Bowie at offset (−24,0). Peter and Astral follow the Caravan
at (0,−24) and (0,24). F436 clears and F536 is set. Membership, carried items, gold, refuge
and the separate flags F486, F76, F26, F58, F437 and F537 retain their values.

**Confirmed:** The campaign reader binds the Executioner's equipped Battle Sword to the action
drop row (battle 36, combatant 128 / enemy-0, item 66, once flag 25). The debug victory adds no
item and preserves the once flags, Deals and depot. The standalone reader still admits its
controlled start with unspecified drop custody. Natural kill, receipt and full-pack routing for
this sword remain **Unknown**. [Original outcome and drop evidence](../../../docs/research/chapters/moun-nazca-grans/battle36-outcomes-and-galam-return.md)

## Reproduce the outcome cases

Set `$entry` to the retained world-entry candidate with its six opening inputs. Use the same
pinned upstream, canonical map import and full-text localization authority as the world entry.
Choose a fresh output under this worktree's ignored `local/`. Budget one 489 MB candidate write,
including the 104 MB world, and 2 GiB for the reader.

```powershell
. ./local/private-inputs.ps1
uv run --locked python -m sf2tool.remake_battle36_content --outcome $entry --upstream $pinnedSource `
    --canonical $canonicalMapImport --corpus "$locale/source.jsonl" --names "$locale/names.zh-CN.jsonl" `
    --output $candidate
$env:SF2_PRIVATE_BATTLE36_OUTCOME = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_BATTLE36_ROOT = (Resolve-Path -LiteralPath $bundle).Path
$env:SF2_PRIVATE_BATTLE36_OPENING_INPUTS = (Resolve-Path -LiteralPath "$entry/opening-inputs").Path
```

After the locked Release build, run from `remake/` using the configured SDK.

```powershell
$filter = 'FullyQualifiedName~Battle36OutcomeTests|FullyQualifiedName~SourceRosterBindsOrdersLaserDirectionsAndSwampBattlefield'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests --no-restore --no-build -c Release --filter $filter
```

All four selected cases passed with zero skips. The candidate totals 488,345,714 bytes
across 221 files, a 13,451-byte increase. Direct
comparison found 219 byte-identical files. World changes comprise the after-scene provenance,
the Map53 battle outcome and two reachable programs. All 73 maps and 36 encounters
remain available. The catalog adds three dialogue rows and the name of item 66. The inherited
presentation, transport, shared return and defeat programs, and Map77 frontiers compare equal.

The initial victory fixture used opening-party defenses and reached the ordinary defeat program
before the next eligible victory input. The initial retreat fixture omitted F910 and Roft's
first-visit script moved Bowie to (14,28) after church arrival. The corrected cases use the
local party and visited-town state above. The producer lint correction wrapped two lines.
The Release test build required handling the optional reserve-party list (CS8602).
The normal verification run passed 143 Python cases, design traceability, the research index
and ROM identity before failing at the absent default upstream checkout. The toolchain check
requires a worktree-local checkout. Its targeted rerun passed with a task-owned copy of the
pinned source.
