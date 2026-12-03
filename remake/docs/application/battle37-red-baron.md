# Battle37 and the Red Baron

## Standalone battle admission

This slice of [Issue #2615](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2615)
uses **Standard** rigor. The encounter joins three pinned transports, prepared scene and field
resources, shared definitions and one controlled party. Acceptance ends when ordinary movement
draws a real enemy action, the player acknowledges its result and can open the next action menu.
The next milestone is ordinary Map77 entry into Battle37. The [Battle36 chapter](battle36-prism-galam.md) owns the preceding road and field return.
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

**Unknown:** An actual Battle37 FLAME 2 cast or Dark Sword DESOUL use, natural victory and drops,
native pixels and audio, ordinary world entry, outcome and Lemon scenes, and save continuation.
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
