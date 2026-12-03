# Roft, Battle35 and a usable town return

## Agreement and accepted boundary

[Issue #2613](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2613) owns this
chapter under [the remaining campaign](remaining-campaign-risk-baseline.md). Chapter rigor is
**High** because scroll and fresh admission, conditional scenes, temporary followers, recruitment,
hidden enemies and saved refuges have different lifetimes. The private candidate connects a controlled
post-crash Map75 field start to the first ordinary Battle35 input. Separate sessions exercise
victory return on Map76 and paid EGRESS to the current refuge. The standalone encounter also
supports the bounded combat cases below.

The core outcome starts at the actually accepted post-crash Map75 return from
[#2604](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2604): ordinary west
scroll to Map76, first Battle35, independent entry to Roft/Map38, usable services,
Petro and eligible Zynk recruitment, saving and a usable return. A battle binding alone
does not complete the chapter. Preserve the predecessor's Map45 refuge and earlier
accepted refuges, the east return to Map75 and the town's ordinary exits. Stop at the
Map77 boundary; Battle36 and later Grans content are outside this slice.

The [Nazca and Dojo owner](battle34-nazca-voyage.md) supplies the accepted predecessor.
The [role selection](../content/metadata/selection.json) still selects the Battle31 gameplay
and display catalog. A natural Battle35 victory, Roft exploration, save/cold Continue, native projection
and continuous play from a real predecessor save remain **Unknown**.

## Standalone Battle35

**Confirmed:** The [producer](../../../src/sf2tool/remake_battle35_content.py) reads the
authenticated USA ROM, pinned disassembly, canonical map import and registered retail resources.
It uses the predecessor's Battle34 scene for compatible ally bodies, weapons and shared effects.
Placement, terrain, enemy bodies and animations, field walking sprites and scenery come from
Battle35's selected records. The OVERWORLD selector binds 16 terrain codes to prepared
ground/background pairs.

The [consumer cases](../../tests/Sf2.Remake.Engine.Tests/Battle35ContentTests.cs) exercise
`PrivateBattleScenarioReader` and `GameSession`. One pre-refreshed Bowie with an equipped Short
Sword starts at the first formation position (45,8). The reader admits 12 ally positions,
13 deployed enemies, five dormant Mud Men, four regions, point (23,25), and the Map76 crop
at (16,12) of size 48×32. All eight enemy species resolve their frames. Bow Rider, Chaos Wizard,
Purple Worm and Griffin supply the four new body/palette bindings. Shaman, Dragonewt, Mist Demon
and Mud Man use existing bindings. In controlled combat comparisons Purple Worm's prowess
poisoned a surviving target, permitted a second strike and produced an incoming-strike counter.

**Confirmed:** Bowie walks and waits while the session delivers enemy attacks and accepts their
result messages. From (32,22) he reaches (29,23) and trips region 3. Slots 141, 143, 144 and 145
appear. A Purple Worm occupies (29,21), so slot 142 remains dormant. All four appearance
deliveries complete and Bowie opens the next action menu. The engine advances its own RNG.

**Confirmed:** From the same start and first four destinations, Bowie ends turn five at (31,22),
then moves to (28,23) and waits. With region 0 active, the Chaos Wizard (slot 129) evaluates
its BLAZE 4 book. No attack reaches Bowie on that turn. The wizard chooses him as its movement
target and moves from (22,24) to (22,23) with full MP. The session completes the movement
presentation, commits the wizard's turn and accepts Bowie's next Confirm at the action menu.
This route previously stopped at `source-action-categories` in enemy loadout admission.
After that check admitted BLAZE 4, the enemy effect check still rejected it with
`attack-spell-definition`. Both checks now admit rank 4 with the existing single-target fire effect.

With a reachable target, the [enemy spell session cases](../../tests/Sf2.Remake.Engine.Tests/EnemySpellDecisionTests.cs)
exercise the same decision and effect consumers on an authored field. With 10 MP the caster
uses BLAZE 4 and pays 10 MP. With 7 MP it uses BLAZE 2 and pays 6 MP. Each spell damages the
target, completes its result message and returns player control. A cast on the private map,
later retry of slot 142, all five free starts, completed re-entry and an ordinary win remain
**Unknown** for this Battle35 run.

### Reproduce the standalone check

Supply the registered ROM, pinned disassembly, canonical map import, retained Battle34 scene-action
controlled start and Dojo candidate. Use fresh paths under the worktree's ignored task directory
for `$start35` and `$bundle`. The Battle34 controlled start supplies the tested Bowie's policy,
equipment, refreshed stats and two initial seeds.

```powershell
. ./local/private-inputs.ps1
uv run sf2 rom verify
$start = Get-Content -Raw -LiteralPath $battle34ControlledStart | ConvertFrom-Json
$start.battle = 35
$start.id = 'private-local-battle35-roft-v1'
$start.evidenceOwner = 'battle35-roft-return'
$start.bridgeBoundary = 'First Battle35, one pre-refreshed Bowie at the assigned formation slot.'
$start | ConvertTo-Json -Depth 15 | Set-Content -Encoding utf8 -LiteralPath $start35
uv run python -m sf2tool.remake_battle35_content --upstream $pinnedSource --rom $rom `
    --library "$env:SF2_PRODUCT_ASSET_ROOT/runtime/retail-v1" --canonical $canonicalMapImport `
    --donor "$dojoCandidate/inputs/battle34/battle-scenes.json" --controlled-start $start35 --output $bundle
$env:SF2_PRIVATE_BATTLE35_ROOT = (Resolve-Path -LiteralPath $bundle).Path
$env:SF2_PRIVATE_BATTLE35_OPENING_INPUTS = (Resolve-Path -LiteralPath "$dojoCandidate/opening-inputs").Path
```

With the [locked SDK environment](../development-and-verification.md#locked-net-workflow)
and a Release build, from `remake/` run
`& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests --no-restore --no-build -c Release --filter FullyQualifiedName~Battle35ContentTests`.
The three private cases must execute. To run the authored casting cases, select
`FullyQualifiedName~EnemySpellDecisionTests.EnemyWithBlazeFour`. The six-file bundle measured 7,335,132 bytes, including the
7,239,062-byte scene and 83,503-byte battlefield. Keep it paired with the opening static, enemy
and gold inputs for independent review and subsequent world composition.

## West from Nazca to the first Battle35 command

**Confirmed:** The [entry cases](../../tests/Sf2.Remake.Engine.Tests/Battle35EntryTests.cs)
use the paired private world and catalog, living Bowie and Peter, F65 Caravan, F70 Astral,
F76 following Zynk, post-crash F999 and the Map45 refuge. From Map75 (1,17), one West
crosses the x0 edge to Map76 (62,17). The party, physical follower slots and temporary
flag 256 survive the scroll. East returns to Map75 (1,17) with the next step available.
On the westbound route a second West reaches the actual zone marker (61,17). Clear F535
sets F435, requests CURRENT and selects the wildcard Battle35 row.

**Confirmed:** With F485 clear, `bbcs_35` loads the scene table `ce_4D832` and continues
through `cs_4D728`. The twelve lines 2934–2945 resolve in zh-CN with the source speakers
and no fallback. Geshp opens with portrait 45, camera speed 48, and later reappears at
(28,24). The scene ends with Peter at (43,11) and FOLLOWER_B at (43,8) after their
waiting moves. Living Zynk moves to (63,62) and keeps F76 without a join or active flag.
The load and empty start return battle control with F435 and F485 set. Confirm opens the
ordinary action menu. A local F485-held start reaches the same control without intro text.
With F535 held and F435 clear, the zone returns field control at (61,17) and East works.

Map76 has the prepared layout, blockset, area, indexed palette and Main Theme (1).
The world binds the admitted transport and terrain-dependent battle scenes. Program
selection starts at the actual Map76 callbacks and battle route. The two unavailable
warps expose the Map38 and Map77 boundaries. The compiler's unused generic Map76 setup
does not participate in this route. The preceding Map75 setup, terrain and Dojo entrance
retain their existing bindings.

### Reproduce the world entry

Supply the pinned inputs from the standalone recipe, that bundle, the accepted Dojo
candidate and the registered full-text `source.jsonl` and `names.zh-CN.jsonl`. Select a
fresh candidate directory under this worktree's ignored task directory.

```powershell
. ./local/private-inputs.ps1
uv run python -m sf2tool.remake_battle35_content --world-entry $bundle --base $dojoCandidate `
    --upstream $pinnedSource --library "$env:SF2_PRODUCT_ASSET_ROOT/runtime/retail-v1" `
    --canonical $canonicalMapImport --corpus $sourceCorpus --names $nameAuthority --output $candidate
$env:SF2_PRIVATE_BATTLE35_WORLD = (Resolve-Path -LiteralPath $candidate).Path
```

From `remake/`, after a [locked Release build](../development-and-verification.md#locked-net-workflow),
run `& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests --no-build --no-restore -c Release --filter FullyQualifiedName~Battle35EntryTests`.
All four private cases executed. The initial offline restore using only a source override
failed with NU1100 under package-source mapping. An isolated NuGet configuration naming
the same locked package source restored and built successfully. Normal verification passed
143 Python checks, contract traceability, the research index and the ROM identity check.
Its final toolchain check rejected the external pinned source path. Running that check
directly on a worktree-local checkout of the same commit passed.

## Battle35 victory and paid EGRESS

**Confirmed:** The [outcome cases](../../tests/Sf2.Remake.Engine.Tests/Battle35OutcomeTests.cs)
load the paired private world and catalog. Each starts at Map76 (62,17) with the intro flag
485 held, completion flag 535 clear, living Bowie and Peter active, and Zynk following.
A normal step west onto the zone enters Battle35. These are local field starts.

In the victory session Bowie moves one tile west of his formation position and ends his turn.
At ordinary player input, one `DebugWinBattle` dispatch starts the normal victory program.
The empty after hook and common join/flag tail return the party to Map76 at the first active
member's actual battle position plus (16,12), with his battle facing. Flag 435 clears, 535
sets and 485 stays set. The active and joined lists, Zynk's follower flag, refuge, carried
items, depot, Deals and drop flags survive. The party receives no Heat Axe. One step east
onto the marked zone keeps field control with 435 clear.

Two independent sessions select EGRESS level 1 in Bowie's normal battle menu, target Bowie,
and pay 8 MP before recovery. The retreat message carries the casting actor, spell and level.
Revealing and acknowledging it continues through the effect and map return. The current
Dojo refuge yields Map45 (12,25) facing up. A current Moun refuge yields Map31 (20,8)
facing up. In both cases 535 stays clear and South moves one tile. The
[original retreat](../../../docs/research/chapters/moun-nazca-grans/battle35-outcomes-and-roft-return.md#selected-text-identity-and-ordered-tokens)
requests text 274. The product uses `BattleRetreatState` and its spell payment, with
`battle.retreat-spell` in the view. The sessions exercised reveal and acknowledgement.

**Confirmed:** The [private campaign reader](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs)
binds enemy 5 to combatant 133 with item 40 (Heat Axe) and drop-once bit 13. The initial
campaign definition returned a null `ItemDrops`. An unconditional binding then rejected
the standalone controlled start with `drop-custody-unknown` because its inventory custody
is unspecified. The campaign binding consumes the carried custody at ordinary battle entry.
Both the actual campaign definition check and the existing standalone admission case pass.
Standalone action drops, a kill awarding the item, natural leader termination, an HP0 first
member, defeat and Angel Wing return remain **Unknown** for these Battle35 sessions.

### Reproduce the outcome cases

Use the retained world-entry candidate, its opening inputs, the pinned disassembly and
canonical map import. Supply a fresh directory under the worktree's ignored task directory.

```powershell
. ./local/private-inputs.ps1
uv run python -m sf2tool.remake_battle35_content --outcome $worldEntryCandidate `
    --upstream $pinnedSource --canonical $canonicalMapImport --output $outcomeCandidate
$env:SF2_PRIVATE_BATTLE35_OUTCOME = (Resolve-Path -LiteralPath $outcomeCandidate).Path
```

After a [locked Release build](../development-and-verification.md#locked-net-workflow), run
`& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests --no-build --no-restore -c Release --filter FullyQualifiedName~Battle35OutcomeTests`
from `remake/`. For a standalone compatibility check use the standalone inputs above and
select `FullyQualifiedName~PreparedRoftEncounterBindsInitialRosterEquipmentFieldAndTerrainScenes`.

## Evidence and actual consumer matrix

The original owners pin USA retail input identity and
[SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm).
Their commands and fixtures own the original-game observations used by the remake.

- [Admission](../../../docs/research/chapters/moun-nazca-grans/nazca-to-roft-and-battle35-admission.md): Map75/76, CURRENT request and independent Map38 entry.
- [Opening](../../../docs/research/chapters/moun-nazca-grans/battle35-initialization-and-opening.md): before/start wrappers, population and complete spriteset35.
- [Activation](../../../docs/research/chapters/moun-nazca-grans/battle35-activation-and-first-turn-dispatch.md): regions, five hidden slots, appearance and later resets.
- [Outcomes](../../../docs/research/chapters/moun-nazca-grans/battle35-outcomes-and-roft-return.md): terminal selection, Heat Axe, fresh76 and actual egress.
- [Town](../../../docs/research/chapters/moun-nazca-grans/roft-town-interactions-and-zynk-recruitment.md): Petro, Zynk, services, searches and nine warps.

Producer links: [maps](../../../src/sf2tool/remake_exploration_maps.py),
[programs](../../../src/sf2tool/remake_exploration_programs.py),
[scene operations](../../../src/sf2tool/remake_exploration_scene.py),
[services](../../../src/sf2tool/remake_exploration_services.py),
[battle preparation/routes](../../../src/sf2tool/remake_exploration_battles.py).
The actual typed program boundary is
[ExplorationContentReader](../../src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs)
to [ProgramRunner](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs).

| Source and ordinary trigger | Producer → reader/runtime consumer | Current reuse and real gap |
| --- | --- | --- |
| Map75 west row: x0 → Map76 x62, retained Y. Scroll skips setup/init and battle scan. | `compile_maps` scroll event → exploration reader → `MapTransfer.Scroll`. | **Confirmed:** ordinary steps on the post-crash map scroll both ways at y17 with retained population, party and temporary flag. |
| Map76 default zone: clear535 sets435 and writes CURRENT reload. Later scan selects35 with wildcard trigger, crop16,12/48×32. | `OriginalPrograms` emits `request-current-map` → reader → `RequestCurrentMap` → `SourceRandomBattleRunner.Consume` → `BattleEntry`. | **Confirmed:** stepping on the Map76 zone enters the admitted battle under clear535 and retains field input under held535. The unmatched CURRENT case remains conditional below. |
| Battle35 before/start:485 gates the opening independently; spriteset12/18/4/1,13 starting enemies and5 hidden. | `prepare_encounter`/`compile_routes`/`scene_entities` → private encounter and scene readers → `BattleEntry`, `SceneEntities`, `ProgramRunner`. | **Confirmed:** the complete world before/load/start and the independent485 guard reach ordinary battle selection. Shaman uses the accepted physical MP-drain rule. |
| Region3 admits hidden141–145 at five distinct starts; occupancy can refuse/reset later. | Spriteset placement/region content → `BattleActivationRules`/`BattleSpawnRules` → `BattleRoundContinuation`. | **Confirmed:** hidden spawn, region checked state, occupancy retry and presentation continuation have consumers and behavior tests. The standalone session triggered region 3, completed four appearances and preserved one occupied start. Completed re-entry has a separate upgrade sampling gap below. |
| Victory: empty after, common JoinForce0, clear435/set535; first active member position plus crop seeds fresh76. Defeat/Egress/Wing read actual refuge. | `compile_routes` → `Sf2OutcomeReturnPolicy` → `ProgramRunner`/`MapTransfer.Rebuild`. Action drops come from `PrivateBattleScenarioReader`. | **Confirmed:** controlled victory restores the moved first member's position and facing. Paid EGRESS reads both tested refuges. Campaign enemy5 has the Heat Axe/drop13 binding. |
| Map76(8,47) → fresh38(14,30)/Up; eight CURRENT interior warps, exit to76(8,48)/Down; shops13/28, chests190/191 and church38(21,27)/Right. | Map event/search/church-savepoint selections and service lowering → reader → service waits, `FieldEgress`, `Sf2OutcomeReturnPolicy`, `SettledFieldSnapshot`. | **Confirmed:** generic services, search and save/refuge consumers exist. **Unknown:** local complete bindings and usable Save/cold Continue. Visiting or opening church is not Record; preserve the saved refuge until its actual writer. Town entry does not require35 victory. |
| Map38 init/greeting, Petro zone(12,6), Zynk zone(12,8); join26, clear76 and three follows. | Local source callbacks → `OriginalPrograms`/`scene_operation` → reader → `ProgramRunner`, `MapPartyMembership`, `FollowerMotion`. | **Confirmed:** waiting `setDest`, newEntity, animation, camera, shiver, join and follow have consumers. Source follow now includes the Bowie high-byte HP guard. Complete local resources, call order, final control and persistence remain **Unknown**; do not reopen the old native setDest/services gaps. |

## Conditional gaps and local caller closure

### CURRENT request without a selected battle

**Confirmed:** stable clear535 at the ordinary Map76 zone sets435 before its wildcard scan.
That admitted path does not need the retained request coordinates to select35. Held535 makes
the zone return without manufacturing a reload. A no-battle CURRENT fallback therefore needs
an independently changed flag/request or another actual caller. The current consumer throws
`random-battle-request-route` if no route is selected. Original CURRENT fallback retains population,
temporary flags and working layout while running its common exploration/init work.

**Unknown:** a legal ordinary Roft path that reaches this unmatched request. First identify its
producer and carried state. If reachable, the smallest distinguishing behavior is a real source
request reaching no battle, retaining the visit and returning usable input. Do not broaden all
map-request handling, invent a queue or open a mechanism ticket solely from the conditional case.

### Completed re-entry and hidden upgrade sampling

**Confirmed:** at a later explicit76/CURRENT scan,435 held together with535 held still admits35
on that invocation and clears435. This is a valid source selector state; natural production after
ordinary victory is **Unknown**, because victory clears435 and the held535 zone does not set it.
Completion is not permission to prohibit re-entry. Preserve legal retry states and find the actual
predecessor/caller rather than injecting flags into production or treating first-battle coverage as full coverage.

Original hidden slots reach `InitializeEnemyStats` only on their later successful reset; that call
samples live535, level and RNG. **Confirmed:** current `BattleEntry` selects repeat replacements
for all enemy deployments at entry, including hidden rows; `BattleSpawnRules.Reset` uses the
already bound definition. Those sampling times differ. Existing airborne handling also cannot be
promoted to a new Battle35 original-runtime claim from the research's unresolved overread behavior.

The minimum future behavior is a controlled, legally justified completed-entry pre-state, then an
ordinary region trigger: check that dormant slots do not consume upgrade selection early, that
an occupied start defers initialization, and that the successful reset samples its required state
once before appearance. Supply deterministic inputs only through existing controlled test inputs;
ordinary acceptance does not require final seed equality. Actual reach and the required fidelity
scope must be resolved before assigning a correction. No upgrade change is authorized here.

### Scene population, HP guards and previous music

- **Confirmed:** the overworld map and Battle35 scene population read the overworld follower
  prefix before the ordinary table. At the first speech, F65 selects sprite62 at FOLLOWER_A
  (44,9). With F77 also held, the later Old Man (198) takes that alias and position. The
  physical Caravan slot still precedes him, and Bowie stays at (43,9) in both cases.
- **Confirmed:** original exploration `setPos`/`setFacing` skip HP0 real allies; their current
  exploration runner cases do not carry that skip. This affects opening/greeting placement and
  Zynk facing independently of waiting `setDest`, which has no original HP guard. Keep this a
  local caller closure candidate; use existing expression capabilities before extending a shared
  instruction. Do not reclassify dead Zynk, temporary following and joined membership as one state.
- **Confirmed:** Petro's `playSound` previous-music command still lowers through generic `Sound`;
  a typed `PreviousMusic` consumer already exists. Verify the local command binding and music
  history through it rather than inventing an audio framework. Preserve `stopEntity142` as animation
  control, not death, hiding or removal of Petro from the population.

Zynk admission retains both branches:911 is required;76 takes precedence, otherwise921 held,
joined26 clear and temp256 held are required. Temp257 from the other speaker is not256. Fresh38
clears256–383 before init; CURRENT retains them. Init's dynamic26 creation under921/26/260 is
not recruitment. Join26, capacity-dependent active58, clear76 and transient P→B/F→P/Z→F following
remain separate changes. Test the end of the scene and next ordinary action, not just the joined flag.

## Candidate ownership and dependency order

Roft town work consumes the Battle35 outcome candidate and its inherited Dojo return.
Recheck ownership before shared map, scene, outcome, reader or program changes.

| Candidate paths | Responsibility and dependency |
| --- | --- |
| `src/sf2tool/remake_battle35_content.py`; only if needed `src/sf2tool/remake_battle35_programs.py` (new) | Chapter composition and finite caller bindings under #2613, after #2604's accepted return. Configure local event/search/church selections here before changing generic map/services code. |
| `src/sf2tool/remake_exploration_battles.py`; `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs`; `remake/src/Sf2.Remake.Content/Scenarios/BattleSceneContentReader.cs` | Standalone admission, source identity, species and the campaign outcome route are bound. These owners are shared with preceding chapters. Acquire serial ownership for changes. |
| `src/sf2tool/remake_exploration_programs.py`; `src/sf2tool/remake_exploration_scene.py`; `remake/src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs`; `remake/src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs` | Only the local caller closures above that existing chapter expressions cannot carry. Any necessary `remake/src/Sf2.Remake.Application/Content/Scenarios/StoryProgram.cs` change requires a separate shared-path handoff. Do not grant these paths wholesale. |
| `remake/tests/Sf2.Remake.Engine.Tests/RoftFlowTests.cs` (candidate) and the existing `Battle35EntryTests.cs`; existing `HiddenSpawnTests.cs`/`HiddenSpawnSessionTests.cs` in that directory | Small actual engine behavior assertions; reuse hidden-spawn assertions. Real producer/reader/session runs are verification, not programs needing their own tests. |
| Conditional only: `remake/src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs`; `remake/src/Sf2.Remake.Domain/Gameplay/Sf2/RepeatEnemySelection.cs`; `remake/src/Sf2.Remake.Domain/Battles/Rules/BattleSpawnRules.cs` | Completed-entry sampling correction only after reachable pre-state and acceptance scope are resolved. No speculative save/schema rewrite. |

Reuse the accepted Nazca mechanisms, Shaman MP drain and enemy spell decisions.
The chapter producer owns local world routes and program bindings.
Formal selection and publication belong to main-gate.

## Minimum future acceptance

| Boundary | Smallest useful evidence, not yet run |
| --- | --- |
| Hidden units and outcomes | Region3 trigger with free starts yields five arrivals; an occupant at26,21 blocks141 while the other four appear, then allows retry. Preserve checked-region state, activation0201 and maximum-HP lifetime. Natural leader termination and Battle35 defeat/Wing returns remain open. |
| Roft caller closure | Full init/greeting/Petro/Zynk through real lowered programs; both recruit branches, active capacity12, dead Zynk, already joined, fresh versus CURRENT and final ordinary control. Check services13/28, both chests including full-inventory rollback, church Record and unchanged old refuge for ordinary Save. |
| Persistence | Product save plus actual codec/readers for field and necessary battle state, resources, joined/active/following, working layout and refuge. Validate the next action after restore. No arbitrary mid-scene saving is introduced. |
| Small product E2E | From #2604's accepted compatible return, ordinary75→76/zone, full35 opening, hidden appearance and legal victory to controllable fresh76; independent38 entry through required scenes/services, Save → new-process Continue → ordinary next action and usable exit. Controlled starts remain labeled controlled. Session coverage handles the branch matrix; native observation is reserved for actual adapter/input/save risks. |

Before native work, establish exact caller/API/readiness, source waits, legal navigation and victory
conditions together. Budget from those requirements, not a preset launch count. Observe state,
input, projection and errors; no gameplay screenshots. Preserve
[#2577](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577), ObjectDB warnings and
all completed failures in their owners. This chapter cannot silently repair or erase them.

## Resource planning for chapter composition

World-entry composition reads the 450,705,547-byte Dojo candidate and the 7,335,132-byte
standalone bundle. One pilot within the 458–470 MB estimate wrote 458,116,050 bytes across
216 files, including the entire 104,099,511-byte world and 295,809-byte catalog. Net growth
was 7,410,503 bytes. The world adds one map, one encounter, eight programs and walking
sprites 91, 113 and 128. The paired catalog adds twelve dialogue rows and five enemy names.
Existing portraits and audio cover the opening.

Outcome composition writes one 458,116,429-byte candidate. All 216 relative paths match
the entry candidate. Direct byte comparison found the other 215 files identical, including
the catalog, transport and scenes. The 104,099,890-byte world adds 379 bytes for the single
Map76 battle outcome. The existing shared programs and media cover the return. Budget the
complete candidate write separately from incremental resources and build artifacts for town work.
