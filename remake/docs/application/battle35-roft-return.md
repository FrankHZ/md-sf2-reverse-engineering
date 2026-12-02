# Roft, Battle35 and a usable town return

## Agreement and accepted boundary

[Issue #2613](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2613) owns this
chapter under [the remaining campaign](remaining-campaign-risk-baseline.md). This is a
**Stage A preflight, not implementation or publication acceptance**. Rigor is **High**:
scroll versus fresh admission, conditional scenes, temporary followers, recruitment,
hidden enemies and saved refuges have different lifetimes and coupled consumers.

The core outcome starts at the actually accepted post-crash Map75 return from
[#2604](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2604): ordinary west
scroll to Map76, first Battle35, independent entry to Roft/Map38, usable services,
Petro and eligible Zynk recruitment, saving and a usable return. A battle binding alone
does not complete the chapter. Preserve the predecessor's Map45 refuge and earlier
accepted refuges, the east return to Map75 and the town's ordinary exits. Stop at the
Map77 boundary; Battle36 and later Grans content are outside this slice.

The static review base is `7dd27ab65a698fb4a4b59bedcf879f992eb065cb`, tree
`17af4d2840d5c2a24a5519ceb4891ae504d99165`. At that base the
[role selection](../content/metadata/selection.json) remains `media/gameplay/battle31-v1`
paired with `media/display-catalog/campaign-zh-cn-battle31-v1`. The
[Battle32 candidate](battle32-jaro-moun-approach.md) is accepted within its own bounds
but unpublished. Full Moun and #2604's actual return are implementation prerequisites;
neither an unmerged design nor a prepared candidate supplies an accepted playable entry.
[#2611](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2611) is not used as
accepted product evidence here. Necessary capabilities must reach accepted `main`
before this chapter consumes them. This preflight grants no implementation or runtime budget.

**Confirmed** below means an accepted original-game source finding or a directly inspected
current code shape, as stated. It does not mean new runtime reproduction. **Inferred** marks
proposed reuse or estimates. **Unknown** includes natural reach, actual resources and complete
reader/session/native results for this chapter. Historical compiler observations remain evidence
of their original revision; their native-emission lists are not a current implementation backlog.

## Evidence and actual consumer matrix

The original owners pin USA retail input identity and
[SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm).
Their commands and fixtures remain the reproduction authority; this preflight did not rerun them:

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
| Map75 west row: x0 → Map76 x62, retained Y. Scroll skips setup/init and battle scan. | `compile_maps` scroll event → exploration reader → `MapTransfer.Scroll`. | **Confirmed:** retained scroll has a consumer; map preparation adds the overworld Caravan prefix. **Unknown:** actual post-crash approach, resource closure and ordinary reverse travel. Consume #2604's accepted Map75 state; do not substitute a fresh warp. |
| Map76 default zone: clear535 sets435 and writes CURRENT reload. Later scan selects35 with wildcard trigger, crop16,12/48×32. | `OriginalPrograms` emits `request-current-map` → reader → `RequestCurrentMap` → `SourceRandomBattleRunner.Consume` → `BattleEntry`. | **Confirmed:** typed request and wildcard selection exist. `SUPPORTED_ENCOUNTERS` admits only2–32/44 and `PrivateBattleEncounterReader` has no35 pin. The request consumer directly selects a battle; it does not carry original X0/Y/stale-facing operands or a no-battle CURRENT fallback. See the conditional boundary below. |
| Battle35 before/start:485 gates the opening independently; spriteset12/18/4/1,13 starting enemies and5 hidden. | `prepare_encounter`/`compile_routes`/`scene_entities` → private encounter and scene readers → `BattleEntry`, `SceneEntities`, `ProgramRunner`. | **Confirmed:** cameraSpeed is now typed. Selection/header/code/pin/terrain/routes still need35 binding. Of this battle's eight species, `BattleSceneContentReader.Body` admits only MIST_DEMON; seven other mappings need content admission. Shaman's physical MP drain depends on accepted #2610. Scene population still omits the F65 prefix; see caller closure below. |
| Region3 admits hidden141–145 at five distinct starts; occupancy can refuse/reset later. | Spriteset placement/region content → `BattleActivationRules`/`BattleSpawnRules` → `BattleRoundContinuation`. | **Confirmed:** hidden spawn, region checked state, occupancy retry and presentation continuation have consumers and behavior tests. **Inferred:** first-battle content should reuse them. Real35 reader/session coverage is **Unknown**. Completed re-entry has a separate upgrade sampling gap below. |
| Victory: empty after, common JoinForce0, clear435/set535; first active member position plus crop seeds fresh76. Defeat/Egress/Wing read actual refuge. | `compile_routes` outcome/drop content → `Sf2OutcomeReturnPolicy` → `ProgramRunner`/`MapTransfer.Rebuild`. | **Confirmed:** common outcome and return consumers exist. Bind35, enemy5 Heat Axe/drop13 and the inherited refuge set. Do not replace victory coordinates with the opening or church point. Battle35 has no fixed Roft retreat override. |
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

- **Confirmed:** `compile_maps` adds the overworld F65/Caravan prefix, but `scene_entities`
  calls `population()` containing only ordinary followers. Battle35 unconditionally initializes
  and places FOLLOWER_A. Reuse the existing population selection; do not repair an absent alias
  by teleporting or deleting a named actor. Check F65 with later alias-producing flags clear,
  then a later alias overwrite, through the actual scene population consumer.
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

Only this document is authorized for the current Stage A change. The following paths are candidates
for a later explicit dispatch, not current write grants. Recheck live owners and accepted `main`
before editing. Serialize shared paths; consume accepted mechanisms rather than copying unmerged work.

| Candidate paths | Responsibility and dependency |
| --- | --- |
| `src/sf2tool/remake_battle35_content.py` (new); only if needed `src/sf2tool/remake_battle35_programs.py` (new) | Chapter composition and finite caller bindings under #2613, after #2604's accepted return. Configure local event/search/church selections here before changing generic map/services code. |
| `src/sf2tool/remake_exploration_battles.py`; `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs`; `remake/src/Sf2.Remake.Content/Scenarios/BattleSceneContentReader.cs` | Exact35 admission, source identity, scene species and outcome binding. Shared with preceding chapter content; acquire serial ownership. Keep canonical private inputs immutable. |
| `src/sf2tool/remake_exploration_programs.py`; `src/sf2tool/remake_exploration_scene.py`; `remake/src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs`; `remake/src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs` | Only the local caller closures above that existing chapter expressions cannot carry. Any necessary `remake/src/Sf2.Remake.Application/Content/Scenarios/StoryProgram.cs` change requires a separate shared-path handoff. Do not grant these paths wholesale. |
| `remake/tests/Sf2.Remake.Engine.Tests/RoftFlowTests.cs` and `Battle35EntryTests.cs` (new candidates); existing `HiddenSpawnTests.cs`/`HiddenSpawnSessionTests.cs` in that directory | Small actual engine behavior assertions; reuse hidden-spawn assertions. Real producer/reader/session runs are verification, not programs needing their own tests. |
| Conditional only: `remake/src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs`; `remake/src/Sf2.Remake.Domain/Gameplay/Sf2/RepeatEnemySelection.cs`; `remake/src/Sf2.Remake.Domain/Battles/Rules/BattleSpawnRules.cs` | Completed-entry sampling correction only after reachable pre-state and acceptance scope are resolved. No speculative save/schema rewrite. |

[#2610](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2610) supplies the proposed
Shaman physical MP-drain capability. Its limited observation acceptance does not make its unmerged
implementation part of this base or establish complete Moun. Preserve its original failed observations.

Nazca M1 [#2622](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2622),
M2 [#2623](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2623),
M3 [#2624](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2624) and
M4 [#2625](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2625) are predecessor
mechanism dependencies and competing candidate owners, not accepted capabilities at this base.
Roft's local stream does not itself require a mandatory prize selector, nonblocking absolute-action
extension, composite ship projection or ship-crew default Talk. Do not implement them again here.
All four share StoryProgram/exploration reader; M1/M3/M4 share ProgramRunner, and M3 shares scene
production. Recheck their final path sets before a serial handoff. General mechanism corrections
belong under [#1369](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1369) only after
deduplication if existing expression cannot close the caller. Reuse hidden-spawn capability under
[#1370](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1370); do not create a parallel system.

Formal metadata selection, catalog publication and shared indexes remain main-gate responsibilities
outside this document's write grant. Scratch is task-owned under `local/issue2613-preflight/`,
limited to 256 KiB total and 128 KiB per evidence file. Main-gate consumes it and clears it after
independent acceptance. Original authors' scratch and frozen candidates remain untouched.

## Minimum future acceptance

| Boundary | Smallest useful evidence, not yet run |
| --- | --- |
| Entry and first battle | Actual prepared content through reader/GameSession: west scroll retains state and skips scan; ordinary zone →35;435/535 and independent485 cases; full before/init/start → first ordinary action. Compare changed legal party/follower states, not only one fixed cast. |
| Hidden units and outcomes | Region3 trigger with free starts yields five arrivals; an occupant at26,21 blocks141 while the other four appear, then allows retry. Preserve checked-region state, activation0201 and maximum-HP lifetime. Exercise leader termination, first-active victory coordinates, fresh76, and real refuge on defeat/paid Egress/Wing. Bind enemy5 Heat Axe/drop13 independently of victory. |
| Roft caller closure | Full init/greeting/Petro/Zynk through real lowered programs; both recruit branches, active capacity12, dead Zynk, already joined, fresh versus CURRENT and final ordinary control. Check services13/28, both chests including full-inventory rollback, church Record and unchanged old refuge for ordinary Save. |
| Persistence | Product save plus actual codec/readers for field and necessary battle state, resources, joined/active/following, working layout and refuge. Validate the next action after restore. No arbitrary mid-scene saving is introduced. |
| Small product E2E | From #2604's accepted compatible return, ordinary75→76/zone, full35 opening, hidden appearance and legal victory to controllable fresh76; independent38 entry through required scenes/services, Save → new-process Continue → ordinary next action and usable exit. Controlled starts remain labeled controlled. Session coverage handles the branch matrix; native observation is reserved for actual adapter/input/save risks. |

Before native work, establish exact caller/API/readiness, source waits, legal navigation and victory
conditions together. Budget from those requirements, not a preset launch count. Observe state,
input, projection and errors; no gameplay screenshots. Preserve
[#2577](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577), ObjectDB warnings and
all completed failures in their owners. This chapter cannot silently repair or erase them.

## Resource estimate and stopping rules

No resource package or world was parsed, copied, built or extracted for this preflight.
**Inferred**, assuming existing music and most textures are reusable: the new scope is two 64×64
maps, one encounter with 18 enemies, four regions and one point, and finite town/battle programs. Initial sizing
allowances for a future pilot are at most 512 KiB compact metadata and 2–16 MiB encoded image
contribution. These are planning estimates, not measurements or authorized run limits. New audio
requirements and actual selected resources remain **Unknown**; inventory existing resources first.

Let W34 be the finally accepted predecessor world size, P34 its complete package size and S35
the new battle-scene output. All are **Unknown** here. Each candidate may rewrite the complete
W34+delta-world, S35 and catalog even when chapter net growth is small. Two retained complete
candidates cost `2 * (P34 + delta-package)` logical bytes, plus temporary world/scene files and
build/import state. Account for those separately; do not copy frozen predecessor outputs or assume
a third full package. No historical lane budget transfers to this task.

The [Battle32 measurement](battle32-jaro-moun-approach.md#measured-candidate-and-reproduction)
is calibration only: world 102,855,261 B, complete pair 434,337,763 B, scene 7,176,391 B;
no-copy recomposition 4.927s with actual Python peak 315,658,240 B. Those are not #2604 or Roft
measurements. Preparation is O(world + scene + copied asset bytes) in total work; JSON materialization
is O(world + scene) memory, with interpreter overhead. Source script size does not bound package cost.
Use one bounded preparation pilot after authorization to set cumulative storage, memory, elapsed
time and native limits. Replan if new audio is needed, estimates are exceeded, reader limits change,
or completed-entry correction expands the semantic scope. No downloads, environments or acquisition
are authorized by these estimates.

## Stage A verification and handoff

This change is documentation-only. Direct checks cover UTF-8, local links/anchors, exact single-file
scope, private boundary and whitespace. On the clean committed head run the existing planner
(`sf2 verify plan --base origin/main --head HEAD`) using the authorized existing maintenance Python
with this lane's source; load the existing private configuration in that same process, then isolate
TEMP/UV cache to task scratch and disable bytecode writes. No sync or environment creation is needed.
Keep exact commands/results and commit/tree/base in the Draft PR handoff rather than accumulating
commit history here. Dispatcher owns exact-head CI follow-up; untriggered CI stays unverified.

Original-source reproductions, compiler execution, real chapter reader/session tests, planner-selected
executable suites, SDK, Godot, H3, resources, natural travel and Save/cold Continue have not been
run by this Stage A review. No gameplay acceptance is implied by direct document checks or a
docs-only planner. Freeze the Draft after those authorized checks and report once to the dispatcher;
main-gate independently reviews, integrates and decides subsequent scope, resources and publication.
