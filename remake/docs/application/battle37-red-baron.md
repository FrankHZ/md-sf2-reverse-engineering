# Battle37 and the Red Baron

## Lemon's departure and return to Map77

This **Standard** slice extends the accepted Battle37 entry. After winning, the player sees
Astral unmask Lemon, watches him leave, then regains control on the Galam road. The acceptance
boundary is the next ordinary field step. The outcome depends on the admitted encounter, the
overworld population, the paired Chinese catalog and the common battle return policy.
[Issue #2615](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2615) ·
[Original outcome and scene](../../../docs/research/chapters/moun-nazca-grans/battle37-outcomes-and-lemon-aftermath.md)

**Confirmed:** The private reader opens the world-entry package extended with the after scene.
The first-victory case starts on Map77 with F487 held, the Prism Flowers defeated, the Roft
visit complete and Roft recorded as the church. Bowie uses the admitted controlled 80 HP and
100 defense. The South step enters Battle37. Bowie moves west and chooses Stay. At the next
eligible player input, one `DebugWinBattle` starts the ordinary victory program. The session
retains the first active member's actual position and facing for the return.
[Private outcome cases](../../tests/Sf2.Remake.Engine.Tests/Battle37OutcomeTests.cs)

The overworld profile for `ce_4DD8C` supplies the F65 Caravan and the F76 follower Zynk.
During setup, Caravan stands at (37,59), Astral at (34,57) and Zynk at (63,62).
Ally 28 uses walking sprite 57. Lemon starts at (35,59) with animation stopped and the left
pose selected. The session advances all 31 lines from 2972 through 3002, including the
speakerless mask removal, with the source speakers and zh-CN display text. Each NAME 28
binding resolves to Lemon and the closing LEADER binding resolves to Bowie. The session
observes Astral's two jump waits, Peter and Lemon shivering, Lemon's 60-tick white flash,
his recovery and facing changes, the 5- and 120-tick waits, and his jump. Lemon reaches
(35,61), then finishes his last three southward tiles before Astral speaks again.
[Pinned after scene](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/battles/entries/battle37/cs_afterbattle.asm)

The first private run with the corrected scene assertions stopped with
`entity-motion-boundary` during the final departure. A separate authored session reproduced
the same error when its ferryman stepped past the northern edge. The source
`esc04_moveToRelativeDest` adds scaled deltas to word coordinates. The runner now uses that
calculation and keeps the existing obstruction and wait handling. At line 2998 Lemon's
physical coordinates are (35 × 384, 64 × 384) with travel complete. The authored ferryman
finishes at y = −384, executes the following action and releases control. At the same map
edge a northward player input is blocked and a southward step succeeds.
[Relative action case](../../tests/Sf2.Remake.Engine.Tests/RelativeEntityActionTests.cs) ·
[Entity script source](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/scripting/entity/entityscriptengine_2.asm)

| Session outcome | Observed return |
| --- | --- |
| First victory | The after-join selects Bowie (member 0). F437 clears, F537 sets and F487 remains held. The joined and active lists, carried equipment, item custody, gold and church remain intact. Bowie recovers to full HP and MP. F28, F60 and F71 remain clear. Lemon leaves the population and Zynk resumes following. Red Baron's equipped Dark Sword yields no party award. Map77 restores the moved first member at the battle position plus (16,32), with the battle facing. West moves one tile. |
| Victory with F537 held | The after dialogue is skipped. The return runs the join-0 tail and restores field control with the same party and custody checks. West moves one tile. |
| EGRESS 1 | Bowie spends 8 MP. The session reveals and acknowledges his spell retreat message. F537 stays clear. Roft's recorded church returns him to Map38 (21,27) facing Right. West reaches (20,27). |

**Unknown:** Natural carry from Battle36, a full manual victory, native pixels and audio,
save continuation, and Lemon's later recruitment. Formal package selection belongs to integration.
The producer keeps the preceding route's Map45 fallback for an unspecified church. The
EGRESS observation covers the live Map38 register on a visited Roft.

### Reproduce the outcome

Use the pins and registered inputs under [world entry](#reproduce-world-entry).
Set `$entry` to the complete accepted Battle37 world-entry candidate, including its
`opening-inputs` directory and `main-scenes.json`. Select a fresh ignored output.
The producer and private reader each run under the 2 GiB process-tree limit. Run private
test classes in separate invocations when they each read the full world.

```powershell
. ./local/private-inputs.ps1
$outcome = Join-Path $scratch 'candidate-final'
uv run --locked python -m sf2tool.remake_battle37_content --outcome $entry `
    --upstream $pinnedSource --canonical $canonicalMapImport `
    --library "$env:SF2_PRODUCT_ASSET_ROOT/runtime/retail-v1" `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" --output $outcome
$env:SF2_PRIVATE_BATTLE37_OUTCOME = (Resolve-Path -LiteralPath $outcome).Path
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
# From remake/, after a locked Release build in $artifacts
$project = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
& $env:DOTNET_BIN test $project --no-build --no-restore -c Release --artifacts-path $artifacts `
    --filter 'FullyQualifiedName~Battle37OutcomeTests|FullyQualifiedName~RelativeEntityActionTests'
```

Direct comparison found 225 files totaling 495,722,056 bytes, up 29,469 bytes. Of these,
223 are byte-identical to the entry candidate. The world adds the after-scene source,
the Map77 outcome, and two programs of 17 and 223 instructions. The catalog adds 31 lines.
The required names, sprite and portrait are already present. All 73 maps, 37 encounter
bindings, previous programs, media and frontier rows otherwise compare equal. All three
private Battle37 cases, the authored edge case, two adjacent absolute-wait cases and the
Battle36 completed-return case passed with zero skips.

The initial fixture omitted F910 and triggered Roft's first-visit scene at (14,28).
Two initial assertions used the ordinary facing code for the lying pose and treated an
unused alias as a physical actor. The corrected checks read the orientation bits and
the allocated population. After fixing the runner, a test tried to express y64 as a
bounded map tile. Reading the actor's physical motion confirmed arrival beyond the layout.

## From the Prism Flowers field to the Red Baron

This **Standard** slice connects the Battle36 return world to the admitted Battle37 encounter.
The player can leave Map53, watch Geshp introduce the Red Baron on Map77, and open the first
battle action menu.
[Issue #2615](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2615) ·
[Battle36 field return](battle36-prism-galam.md)

**Confirmed:** In the private world session, Bowie starts at (10,30) on Map53. One South input
crosses the y31 exit and puts him on Map77 at (57,35) facing Down. F437 is still clear.
The next South input reaches (57,36). With F537 clear, the zone sets F437 and requests the
current map. The reload selects Battle37 and consumes the request. These coordinates give
a short playable route through the source markers. The selected source table also has a
separate northern exit. [Map53 exits](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map53/6-warp-events.asm) ·
[Map77 zone](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map77/mapsetups/s3_zoneevents.asm)

**Confirmed:** The scene allocates the overworld followers. With F65 and F76 held, Caravan
occupies FOLLOWER_A at (56,36), Bowie stands at (55,36), Peter at (56,37), Astral at
(56,35), and unjoined Zynk at (63,62). Geshp uses scene entity 128 and Red Baron uses 129.
The session advances all sixteen lines, 2956–2971, with their speakers and paired zh-CN
text. On the final line the leader resolves to Bowie. The logical camera visits (50,33),
(40,44), (30,54), (40,44) and (50,33). Geshp mosaics out, reappears at (45,47) and later
mosaics out again. Red Baron completes two successive jump waits. Bowie nods before battle
initialization. [Opening source](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/battles/entries/battle37/cs_beforebattle.asm) ·
[Population rules](../../../docs/research/chapters/moun-nazca-grans/battle37-initialization-and-opening.md)

**Confirmed:** F487 stays clear through the before program and battle load, then is set as
the existing start hook runs. Battle slot 128 now holds Red Baron, enemy 94. The encounter
initializes eighteen living enemies. Bowie and Peter take the two active ally positions.
The controlled team's joined members keep their HP, MP and carried equipment, including the
two reserves. The party retains 60 gold, depot contents and the Roft church egress map.
Confirm opens the action menu. A second local start holds F437, F487 and F537 with F536
clear. Entering Map77 through the same Map53 warp consumes F437 on that scan, skips the
dialogue and reaches the same first command with eighteen living enemies. F536 is
independent of this admission. [Private world cases](../../tests/Sf2.Remake.Engine.Tests/Battle37EntryTests.cs)

**Unknown:** A natural playthrough from the previous battle, native presentation and save
continuation. The entry observation starts from controlled field state.

### Reproduce world entry

Use the registered pinned source, canonical map import, retail-v1 library and full-text
localization directory. Set `$battle36World` to the retained Battle36 **outcome** candidate
and `$battle37` to the retained standalone directory described below. Use a fresh output
under the current worktree's ignored `local/`. The producer copies the predecessor once,
rewrites its 104 MB world and adds about 7.35 MB. Allow 2 GiB for task files with at least
3 GiB free before starting. Run the producer and each private reader within a 2 GiB process
tree limit. The largest measured private reader used 1.35 GB.

```powershell
. ./local/private-inputs.ps1
$candidate = Join-Path $scratch 'world-entry'
uv run --locked python -m sf2tool.remake_battle37_content --world-entry $battle37 `
    --base $battle36World --upstream $pinnedSource --canonical $canonicalMapImport `
    --library "$env:SF2_PRODUCT_ASSET_ROOT/runtime/retail-v1" `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" --output $candidate
$env:SF2_PRIVATE_BATTLE37_WORLD = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
# From remake/, after the locked Release build, use its artifacts directory.
$project = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
& $env:DOTNET_BIN test $project --no-build --no-restore -c Release --artifacts-path $artifacts `
    --filter 'FullyQualifiedName~Battle37EntryTests'
```

The candidate has 225 files and occupies 495,692,587 bytes. Direct comparison with the
predecessor found 219 identical inherited files. The four added Battle37 placement, scene
transport, terrain and battle presentation files match the standalone bytes. Within the world,
the Map77 battle route, two before programs, their source provenance, three walking sprites
(93, 148 and 158) and one encounter binding account for the changes. All 73 maps retain
their layout and events, including both Map53 return rows, the Map77 zone and Dry Stone
frontier. The paired catalog adds sixteen texts and four enemy names. Both Battle37 cases
and the individual Battle35 and Battle36 opening neighbors passed locally with zero skips.
Public CI skips these cases without private inputs.

The first candidate reached line 2956 with Bowie at (56,36). Its scene omitted the F65
overworld follower prefix, so the unset FOLLOWER_A alias moved Bowie. Selecting the
existing overworld population for `ce_4DB74` restored Caravan's slot. The second candidate
passed both the position check and the complete opening. [Scene population selector](../../../src/sf2tool/remake_exploration_scene.py)

## Standalone battle admission

This slice of [Issue #2615](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2615)
uses **Standard** rigor. The encounter joins three pinned transports, prepared scene and field
resources, shared definitions and one controlled party. Acceptance ends when ordinary movement
draws a real enemy action, the player acknowledges its result and can open the next action menu.
The [Battle36 chapter](battle36-prism-galam.md) owns the preceding road and field return.
The [battle control contract](../../../docs/design/contracts/battle/battle-control-lifecycle.md)
owns the handoff between player and enemy actions.

**Confirmed:** The [standalone producer](../../../src/sf2tool/remake_battle37_content.py)
mounts the Red Baron encounter on the Battle36 scene donor. The 402-byte spriteset at
`0x1B60BE..0x1B6250` and the 510-byte compressed terrain at `1770936..1771446`
were checked against the registered USA ROM. Encoding the header, 30 combatant records,
three quadrilaterals and one point with the pinned `sf2macros.asm` layouts reproduced the
entire spriteset span (SHA-256 `1545efb8a67c5d8291c2efb7da6b85b9a8ddf1baafa65313a55fb7a43954c53e`).
The [encounter reader](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs)
pins both exported documents, the compressed terrain, the source file and both ranges.

**Confirmed:** `GameSession.Start` through `PrivateBattleScenarioReader` loads 12 ally
positions, 18 living enemies, three regions and point (19,28). Map77's battle crop starts at
(16,32) and spans 48×32. The field reader resolves its areas, atlas, blockset and walking
sprites. The scene reader resolves each enemy's body, palette and frames. Open ground, forest
and the other terrain types use the encounter's per-cell background and ground selectors.

| Source enemy | Body / palette | Walking sprite | Equipped item |
| --- | --- | ---: | --- |
| Red Baron (94) | 50 / 0 | 158 | Dark Sword |
| Evil Bishop (84) | 42 / 2 | 148 | Great Rod |
| Chaos Wizard (74) | 38 / 1 | 138 | Great Rod |
| Minotaur (30) | 16 / 1 | 94 | Atlas Axe |
| Bow Rider (64) | 35 / 0 | 128 | Hyper Cannon |
| Hell Hound (29) | 14 / 1 | 93 | — |
| Mist Demon (50) | 22 / 3 | 114 | — |
| Executioner (28) | 15 / 1 | 92 | Battle Sword |

**Confirmed:** Red Baron's raw agility 190 gives him agility 62 and two entries in the first
turn order. His equipped Dark Sword gives him 102 attack and 54 defense on ordinary difficulty.
His status is clear and his learned spell list is empty. The weapon retains its curse metadata
and DESOUL 1 item effect. Red Baron and Minotaur bind their existing prowess rules. The Evil
Bishop's AURA 2 and BLAST 3, Chaos Wizard's BLAZE 4 and Hell Hound's zero-cost, power-24 FLAME 2
resolve to battle actions. The last Bow Rider retains primary order 144. Original operands
and call order are documented in the [initialization](../../../docs/research/chapters/moun-nazca-grans/battle37-initialization-and-opening.md)
and [activation research](../../../docs/research/chapters/moun-nazca-grans/battle37-activation-and-first-turn-dispatch.md).

**Confirmed:** The [private session cases](../../tests/Sf2.Remake.Engine.Tests/Battle37ContentTests.cs)
start Bowie with 80 HP, 100 defense and an equipped Short Sword at formation position (39,6).
With initial seeds 123 and 456, he moves west, west, south, west and chooses Stay at (36,7).
A Bow Rider attacks. Bowie moves three tiles south to (36,10) and chooses Stay, then two more
south to (36,12) and chooses Stay again. On this last turn the Hell Hound in slot 144 uses its
physical attack. Bowie has 72 HP at the action message and 68 at the result message. Both messages
receive acknowledgement and the action commits. Region 1 has activated and Minotaur 139 has its
primary activation bit. Control returns to Bowie and Confirm opens the action menu.

**Unknown:** An actual Battle37 FLAME 2 cast or Dark Sword DESOUL use, natural victory and
action-side drops, native pixels and audio, and save continuation.
The [outcome research](../../../docs/research/chapters/moun-nazca-grans/battle37-outcomes-and-lemon-aftermath.md)
owns the original return. Formal world-package selection remains with integration.

## Reproduce with registered private inputs

Use the USA retail ROM, SF2DISASM at `c834c652b6862bc5679fd7f69a38a7093206efc6`, the
canonical map import and retail-v1 library at product-assets commit
`bae351a75fe36d1675877ef6af36e4b0ba6cc317`. Set `$battle36` to the retained standalone
Battle36 directory and `$opening` to the Battle36 outcome candidate's `opening-inputs`.
Set `$scratch` to a fresh absolute directory under this worktree's ignored `local/` and
supply the registered `$rom`, `$pinnedSource` and `$canonicalMapImport` paths.

```powershell
. ./local/private-inputs.ps1
uv run --locked sf2 rom verify
New-Item -ItemType Directory -Path $scratch | Out-Null
$start = Get-Content -Raw -LiteralPath "$battle36/start/controlled-start.json" | ConvertFrom-Json
$start.battle = 37
$start.id = 'private-local-battle37-red-baron-v1'
$start.evidenceOwner = 'battle37-red-baron'
$start.bridgeBoundary = 'Standalone Battle37 with pre-refreshed Bowie in his assigned formation.'
$start | ConvertTo-Json -Depth 15 | Set-Content -Encoding utf8 -LiteralPath "$scratch/start.json"
$bundle = Join-Path $scratch 'standalone'
uv run --locked python -m sf2tool.remake_battle37_content --upstream $pinnedSource --rom $rom `
    --library "$env:SF2_PRODUCT_ASSET_ROOT/runtime/retail-v1" --canonical $canonicalMapImport `
    --donor "$battle36/scenes/battle-scenes.json" --controlled-start "$scratch/start.json" `
    --output $bundle > "$scratch/producer.json"
$env:SF2_PRIVATE_BATTLE37_ROOT = (Resolve-Path -LiteralPath $bundle).Path
$env:SF2_PRIVATE_BATTLE36_ROOT = (Resolve-Path -LiteralPath $battle36).Path
$env:SF2_PRIVATE_BATTLE37_OPENING_INPUTS = (Resolve-Path -LiteralPath $opening).Path
$env:SF2_PRIVATE_BATTLE36_OPENING_INPUTS = $env:SF2_PRIVATE_BATTLE37_OPENING_INPUTS
```

After a [locked Release build](../development-and-verification.md#locked-net-workflow), use the
same artifact location for the test. Run from `remake/` with the registered SDK.

```powershell
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$filter = 'FullyQualifiedName~Battle37ContentTests|FullyQualifiedName~SourceRosterBindsOrdersLaserDirectionsAndSwampBattlefield'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests --no-build --no-restore -c Release --filter $filter
```

Both Battle37 cases and the neighboring Battle36 reader case passed with zero skips. Public CI
skips private cases when their inputs are absent. The six-file bundle totals 7,403,660 bytes
with this start, including 7,310,037 bytes for scenes and 81,307 for the battlefield. Independent
review and later world entry need this bundle and its producer receipt. The three shared
definition files remain under the registered opening input selection.

The first normal research check passed 138 Python cases. Five cases failed during fixture setup
because pytest parsed backslashes in its temporary path as escapes. Those five passed on a
targeted rerun with forward slashes. Design traceability, research index, ROM identity and
toolchain provenance then passed individually against a task-owned checkout of the pinned source.

## Hell Hound’s learned FLAME 2

**Confirmed:** The pinned US source gives Hell Hound (enemy 29) enhanced spell power, zero MP and
a rank-2 FLAME book (packed byte 81). Spell 17 rank 2 has power 24, costs 0 MP, targets one
opponent at range 1 and checks fire resistance. Its attack properties allow casting under SILENCE.
`spellEffect_FlameBreath` takes the common spell-damage path with a 1-in-16 critical chance.
The source selector is `FLAME_BREATH|VARIATION2` (44).
[Enemy definition](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/enemies/enemydefs.asm) ·
[Spell table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spelldefs.asm) ·
[Elements](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spellelements.asm) ·
[Damage routine](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/castspell.asm)

**Confirmed:** The managed test reads the authored `enemy-spells` yard and its controlled start.
Before session initialization it assigns the Sentry a two-rank learned book, packed byte 81 and the
offensive definitions from the private spell binder. With start seed `0x00081234`, the player's
Stay lets the ordinary AI choose FLAME 2 over the physical attack. The caster pays 0 MP and the
scene publishes one target and selector 44. Enhanced power raises 24 to 30 before resistance and
variance. The neutral target loses 26 HP. With major fire resistance the target loses 14 HP while
the caster retains SILENCE through the cast. Both cases acknowledge the action message, complete
the animation, acknowledge damage and accept the next player command. Kiwi's physical conversion
uses its existing selector 76. [Engine cases](../../tests/Sf2.Remake.Engine.Tests/EnemyFlameTwoTests.cs) ·
[Spell presentation](../godot/spell-presentation.md#learned-enemy-flame-breath)

Run the focused cases from `remake/` with the configured SDK and CLI home.
[Locked .NET environment](../development-and-verification.md#locked-net-workflow)

```powershell
$project = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
& $env:DOTNET_BIN restore $project --locked-mode
& $env:DOTNET_BIN test $project --no-restore --filter 'FullyQualifiedName~EnemyFlameTwoTests|FullyQualifiedName~Battle27EnemyActionsTests.Flame|FullyQualifiedName~Battle27EnemyActionsTests.ZeroMpFlame|FullyQualifiedName~MonsterBreathTests.BreathSceneFlows'
```

**Unknown:** Natural Battle37 reach, a cast in the private Battle37 encounter, native Hell Hound pixels and audio,
and hardware timing remain unobserved for this action. The adapter compiles against the existing
six-frame group. The enemy battle sprite selects the source mouth and the adapter approximates
the particle trajectory. [Enemy sprite table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/enemies/enemybattlesprites.asm) ·
[Flame setup](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlescenes/animation/flamebreath.asm) ·
[Particle update and origins](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlescenes/animation/update/flamebreath.asm)
