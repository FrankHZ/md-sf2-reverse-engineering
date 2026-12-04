# Rain-state Pacalon, Frayja following and Battle31

[Issue #2583](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2583) ·
[Accepted predecessor](battle30-mitula-shrine.md) ·
[Campaign agreement](remaining-campaign-risk-baseline.md) ·
[Minimum feature verification](../development-and-verification.md#minimum-sufficient-feature-acceptance)

## Agreement and implementation boundary

**High:** encounter flags, temporary following, changed populations, battle outcomes and product
saves cross content and session boundaries. Phase B implements the accepted bounded preflight
on the Battle30 predecessor. The accepted implementation is paired by the
[publication below](#formal-selected-pair); independent publication acceptance and integration
remain main-gate responsibilities. This work adds no original-runtime evidence.

The player result starts in an actual, controllable rain-state Pacalon town/castle visit:
actively speak to Frayja, complete the offer, leave the castle normally, play Battle31, and return
to a real controllable and saveable visit. Preserve the complete opening, legal victories,
defeat and paid retreat, repeated admission and inherited state. Following Frayja is not her
formal recruitment. Moun, Jaro, Battle32/33, Nazca and generic resource-format changes are excluded.

The smallest independently playable B keeps the existing disclosed boundary at **Map2's real
south exit**, before the absent rain-state Map78. It removes the active Frayja boundary and
admits Battle31, but does not promise a walk from Pacalon to Tristan or a playable Battle32.
The actual subsequent route and scan are recorded below. No extra region is needed to preserve
Battle31 retreat: its original special destination is the already admitted castle36, irrespective
of the saved church. Do not clear F530/F811/F82, rewrite that saved church, force a save, remove
residents or trigger battle directly to evade the route. Keep Tristan's existing southern boundary.

Phase B starts from accepted `92de66f08310d77d66b42232b757723971a197dd` (#2586), tree
`3d83d74cb3e5f3f78b380df03545763bb616a93e`, with the exact paths in the ownership table below.
The isolated lane has sole ownership of those paths; there is no unmerged code dependency.
The accepted, unselected Battle30 package is a read-only predecessor. No selection, schema,
general AI, player-slot or maintenance changes belong to this slice.

## Formal selected pair

[Issue #2595](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2595) follows the
[Battle29 publication mechanism](battle29-mitula-exterior.md#formal-selected-pair). The
accepted Battle31 revision paired `media/gameplay/battle31-v1` with
`media/display-catalog/campaign-zh-cn-battle31-v1`; opening `hd-v1` and entry `witch-v1` retain
their existing versions. This section records that revision's selection, original save readback
and earlier Battle29 rollback. The [ending publication](campaign-ending-publication.md) owns
the successor selector, its Battle31 rollback and the cross-pair save check. Main-gate merge
activates the successor for consumers of the tracked selection.

The pair includes the accepted rain-return/Skreech, Battle30/Mitula/optional Taya and
Battle31/Frayja implementations (#2579, #2585 and #2587). Their conditional populations, offers,
services and legal results retain the implementation owners' evidence limits. Frayja follows
without formal recruitment. Map2's reversible southern stop and Tristan's existing southern
limit remain; rain-state Map78, Battle32, Jaro, Moun and formal Frayja recruitment are excluded.
This is admitted chapter content through Battle31, not a newly observed natural whole route.

**Confirmed:** all 197 gameplay members and the separate catalog match the accepted fresh
Battle31 candidate's 198 members, 426,783,358 bytes, by direct file comparison. The 187 unchanged
gameplay members reuse same-volume immutable canonical Battle29 files (309,295,861 logical
bytes), including the retained historical Fairy Woods catalog. The changed world, nine added
gameplay dependencies and selected catalog are independent regular files, totaling 117,487,497
newly allocated payload bytes. This includes the full 102,490,375-byte world rewrite; it is not
a measure of new story data. The logical publication is below 470 MiB and independent allocation
below 150 MiB. Both new role trees contain only real directories and regular files; no new
directory links or candidate-to-canonical hard links are introduced. The configured shared root
is real; its existing media junction resolves to the registered canonical entity.

**Confirmed:** all 12 Debug bindings and 224 Windows delivery inputs resolve inside canonical
media; delivery inputs total 464,718,963 bytes. Relative to Battle29 there are nine added delivery
keys; only the existing world and selected catalog change. The historical Fairy Woods catalog
is retained outside the delivery mapping, as in #2553. The exact public projection contains
2,930 data rows. All 2,509 predecessor texts and 211 names retain their values and order;
the new catalog has 2,686 texts and 216 names. The Battle29 files, modification metadata and
previous selection remain intact. The four-role dependency mapping and real readers establish
the canonical path closure without moving or hiding the candidate used by the next worker.

**Confirmed, published-input managed readback:** the actual `OpeningNewGameReader` admits 61
maps and 32 encounters (including the separate Battle01 root); `DisplayCatalogReader` admits
all 2,686 texts/216 names with zero diagnostics. `OpeningSaveJson.ReadRecord` and
`SaveRecordRestore.Restore` consume the original Battle31 product slot1 and slot3 from the
retained native chain. Battle slot1 restores to Battle31 player control with 15 living enemies,
recaptures to exactly the original wire bytes, and completes ordinary Confirm → Stay → Confirm
with control advancing from ally14 to ally0. Field slot3 recaptures to exactly the original v6
wire bytes, moves South from (21,5) to (21,6), and returns ordinary input with following F82 and
completion F531 retained and recruitment F22/F54 absent. Both source slots remain byte-identical.
The single readback took 3.47 seconds and peaked at 1,091,751,936 process bytes.

This check reused the three production DLLs whose identities match the original native launch
receipts at `365d6f75`; their tracked production sources have no diff from this publication's
accepted base. A small scratch-only reader references those DLLs without rebuilding the engine
or adapter. Its first offline restore failed NU1100 for four .NET 8 targeting/host packages;
118,185,045 bytes of the exact existing 8.0.27 cache were copied into task scratch, then locked
offline restore and the reader build passed. The failure log remains retained. No dependency
download, Godot/native launch, H3, screenshot, export or player-save access occurred. Managed
readback does not replace the native chain or repair #2577's original `0xC0000005`: cause and
stability remain **Unknown**. The older Battle30 cold-identity limit and observer errors, and
Battle31's failed third observer attempt, remain recorded in their owners below.

For a read-only repeat, load the checkout's private configuration and run
`python -m sf2tool.remake_media_selection` and `python -m sf2tool.remake_media_metadata` (then
`--public-check`) against the tracked pair. Use `package_arguments`/`remake_windows_package.inputs`
to enumerate the four-role closure without exporting. Pass the resolved world, six opening inputs
and main scene to `OpeningNewGameReader`, and the separate catalog bytes plus admitted definition
to `DisplayCatalogReader.Read`. Decode the original slot envelopes with
`OpeningSaveJson.ReadRecord(bytes, 1)` / `(bytes, 3)`; restore with the admitted definition and
`RuleCompositions.Sf2()`. Recapture with `CaptureBattleSave` / `CaptureFieldSnapshot`, preserving
each record's slot, sequence and timestamp for byte equality. The ordinary commands above own the
next-action check; presentation completion uses the actual session tokens. Source slot1 is the
unchanged copy of native entry's product battle publication; slot3 is native victory's field
publication. Do not substitute controlled synthesized saves. The retained task readback harness
and receipt supply exact local operands without publishing private content.

Rollback changes both roles to `battle29-v1` / `campaign-zh-cn-battle29-v1` and restores or
regenerates that pair's matching metadata. Those retained inputs do not support saves in the new
shrine/Battle30–31 or rain-state areas; use a compatible earlier save. New canonical revisions
are retained publication inputs pending main-gate acceptance, not disposable task scratch.
Original rain/Battle30/Battle31 candidates, native slots and failures remain available for
independent review and the next slice; this preparation authorizes no cleanup.

## B implementation and verification

The engine reuses existing source programs, map population selection, battle admission/outcomes,
AI scoring, spell actions, field following, services and persistence. The new mechanism admission
is ordinary-enemy FREEZE3: the packed-book gate, range3 and radius1 gates now agree. Higher enemy
FREEZE ranks and mismatched packed books remain rejected. There is no BOOST2 AI addition.

| Content/consumer | Current engineering state | Evidence boundary |
| --- | --- | --- |
| Rain castle offer and following | Implemented: actual callback and four new reached programs;811/82/431/433/434 retain their distinct roles | Private GameSession interaction and field codec; native active interaction. Held811 with82 clear is inert; neither22 nor54 is granted. |
| Normal exit and encounter | Implemented: Map36 south warp, Map2 scan, exact31 pin/header/terrain, all15 starting enemies and seven species | Actual reader and GameSession; native full before and all15 enemies. Held481 skips before; held531 still admits while consuming431. No hidden slot or battle31 drop row is invented. |
| Enemy abilities and presentation | Implemented: source books/commands/regions, two body mappings and two field sprites; existing effects and portraits reused | Authored FREEZE3 AI/action units cover MP, range, radius targets and rejection; private closure admits all actors; native Necromancer casts rank3 and pays42→30 MP. Other established abilities reuse prior evidence. |
| Legal results | Implemented through existing outcomes, empty hooks and join0 wrapper | Finite leader cleanup, ordinary exhaustion, last-enemy poison suffix and simultaneous-loss rule. A terminal attack victory precedes the later poison suffix, as in the source. Native ordinary leader victory returns full control. |
| Fixed retreat and church | Implemented: defeat/Egress/Wing return to Map36(40,5), Up; saved Map15 church remains independent | Finite real action payment, consumed Wing, defeat gold, field codec and next movement. Existing service/three-city evidence is reused. |
| Layout, population and later travel | Retained real rain town/castle layouts, people, shops and church; southern Map2 boundary remains reversible | Native first returned move, field save/cold visit and southern boundary. Map78/Battle32 remain unsupported; no population deletion or forced save. |
| English/Chinese content and guidance | Implemented:45 catalog texts,2 enemy names,6 modern keys and existing Pacalon save label | Source/token join, actual private reader and content-aware guidance tests. Native sample is Chinese1080p; prior language/viewport coverage is reused. The [paired publication](#formal-selected-pair) retains those limits. |

**Confirmed, bounded preparation:** producer commit `365d6f75` made one pilot and one fresh
candidate. Both have198 identical relative members, lengths and bytes. All192 unchanged predecessor
members, every donor ally binding and1,466 donor rasters compare equal. The pair is853,566,716 B;
each candidate is426,783,358 B, with7,182,820 B net growth. World/program/catalog metadata grows
37,640 B; the encounter JSON adds9,893 B, and counting all seven new-scene enemy bindings gives a
conservative6,764 B bound (including reused species), for54,297 B total metadata. Terrain adds406 B;
new image data is89,223 B. These are distinct from rewriting the102,490,375 B world and serializing a
7,096,494 B scene containing retained banks. Pilot/fresh took2.50/2.44s at308,432,896/308,412,416 B
peak working set. No third package, atlas export, audio acquisition or new dependency download ran.

**Confirmed, managed verification:** `Battle31RulesTests` uses only a tiny authored public encounter.
The separately labeled `Battle31ContentTests` uses actual `OpeningNewGameReader`, GameSession and
save codecs; it is finite integration, not a lightweight unit. The final Battle31/guidance filter
passed114 cases; the subsequently added last-enemy poison-suffix case passed separately. The single
full `verify engine` gate passed3,514 and skipped71 private cases, with no failures. Locked offline
Debug and Release adapter builds passed. The private filter uses the fresh candidate and requires
private tests, whereas the full engine gate deliberately does not substitute private integration.

**Confirmed, bounded native chain:** a controlled compatible field seed starts at castle(27,9),
with Bowie/Peter level40, HP200, base attack150, defense120, agility99 and move9. This is an explicit
legal-state operand, not evidence of natural progression or ordinary chapter difficulty. The first
process uses the existing direct debug seed entry and separate Save output. Its product battle save
is copied unchanged into the disposable numbered slot for formal cold Continue; no payload is edited.

| Process | Observed result | Exit, elapsed and peak process-family working set |
| --- | --- | --- |
|01 entry|Actual offer, following, ordinary castle exit, all34 before texts/15 enemies, real FREEZE3, product battle Save & Quit|0;83.70s;1,733,435,392 B. stderr reports2 ObjectDB leaks at exit; this is not an error-free shutdown claim.|
|02 victory|Original battle bytes; published BattleSessionView/host identity and state comparison; ordinary victory, complete return, first field move, product field Save & Quit|0;74.13s;1,878,532,096 B; stderr empty.|
|03 return, retained failure|Original field data and published identity match; first move and southern limit reached; observer wrongly compared returned tile against the approach tile with `!=`|1;7.51s;1,532,375,040 B. Diagnostic Quit, assertion error and2 ObjectDB warnings retained. This run did not establish product Quit.|
|04 authorized correction|Same unmodified slot3/candidate/production DLLs; cold field, first move, Map2(22,30)→(22,31)→(22,30), ordinary Quit|0;7.69s;1,538,293,760 B; stderr empty; original slot bytes unchanged. Same published session, null wait and released ordinary input at all three boundary samples.|

Total native time is173.03s across the four authorized processes. The first observer failure stopped
new launches; main-gate reviewed the faulty comparison and authorized only the reserved correction.
The generator and actual script now preserve separate approach/boundary coordinates. One required
import and two script parses ran. Import exited0 with a scan-thread-aborted warning; no parse errors.
There are no screenshots, H3 runs or new sound captures. The2 ObjectDB exit warnings remain unassigned;
they neither prove nor repair #2577. Its original cause/fix, and the older Battle30 cold identity and
observer exceptions, remain **Unknown** at their existing boundaries.

Reproduction uses the current ignored input configuration in the same process, this checkout's
`PYTHONPATH`, `PYTHONDONTWRITEBYTECODE=1`, task TEMP and the read-only borrowed locked interpreter.
Offline SDK restores use the task source-empty NuGet configuration and existing locked packages,
absolute `DOTNET_BIN`, shared `DOTNET_CLI_HOME` and `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`.
The owning commands are `python -m sf2tool verify engine`, `python -m sf2tool verify adapter`,
the `Battle31`/`PostVoyageGuidanceTests` filtered SDK invocation, and the clean committed planner.
The preparation and private-test operands are recorded below independently of disposable helpers.
Native generator/driver and immutable per-attempt receipts retain the bounded observation evidence;
the PR records final Git identity and actual CI scope.

The default plan includes `public-core` because the path policy file is shared. Its only change is
the exact Battle31 product-producer registration, with no research/harness semantics; the authorized
`--scope engine` plan therefore applies. It selects engine-unit, adapter-build, research-public,
private-admission-build, live-inspection-build and h4-comparison-build. Those direct local checks
passed; no H4 comparison or live attachment ran. Live-inspection initially failed offline restore
with NU1100 for `Microsoft.Diagnostics.Runtime`4.2.751201. All27 missing locked transitive packages
were found in an existing lane and copied independently (76,661,803 B), then that build alone passed.
The failed restore is retained. No normal/full research suite or additional full engine run followed.

Preparation failures before any candidate write (non-numeric voyage map selection and missing
`ms_Empty` registration), the corrected field-death allowlists, compile-time test/guidance mistakes,
and the wrong terminal-before-poison expectation remain in distinct task logs. They are not silently
reclassified as successful attempts. Only affected checks were rerun after correction.

### B preparation and private integration recipe

Run from the checkout root with the registered
[private inputs](../../../docs/operations/local-private-inputs.md#selections). `$Python` denotes the
existing locked interpreter, `$Battle30Predecessor` the retained accepted **unselected** Battle30
candidate, and `$Task` an absolute, authorized task directory under this checkout's `local/`.
These three operator-selected paths are inputs to the recipe; do not substitute the retained
`battle29-v1` package for the predecessor. The original task directory was
`local/issue2583-implementation`. Require the pinned upstream and USA ROM identities in Source evidence;
the maintained ROM check is included before extraction. Preserve existing outputs and failures:
reproduction needs fresh destinations and the same budget/release agreement, not an overwrite.

The executed function sequence was `prepare_encounter(..., 31, ...)`, `build(..., 31)`,
`add_field_death(...)`, then `remake_battle31_content.prepare(...)`. These are its maintained CLI
equivalents with the same operands. The corrected field-death result is the producer's scene input;
neither the intermediate scene nor the earlier failed field-death preparation substitutes for it.

```powershell
$ErrorActionPreference = 'Stop'
. ./local/private-inputs.ps1
$env:PYTHONDONTWRITEBYTECODE = '1'
$env:PYTHONPATH = Join-Path (Get-Location) 'src'
$env:TEMP = $Task
$env:TMP = $Task
$root = $env:SF2_SHARED_INPUT_ROOT
$upstream = Join-Path (Split-Path $root -Parent) 'upstream/SF2DISASM'
$rom = Join-Path $root 'roms/sf2-us.bin'
$encounter = Join-Path $Task 'encounter'
$scene = Join-Path $Task 'scene'
$fieldScene = Join-Path $Task 'scene-field-corrected'
$Candidate = Join-Path $Task 'candidate-pilot'

& $Python -m sf2tool rom verify --rom-path $rom
if ($LASTEXITCODE) { throw 'Registered ROM verification failed' }
& $Python -m sf2tool.remake_exploration_battles --battle 31 `
    --rom $rom --upstream $upstream --output $encounter
if ($LASTEXITCODE) { throw 'Encounter preparation failed' }
& $Python -m sf2tool.remake_battle_scene_content --battle 31 `
    --rom $rom --upstream $upstream --output $scene
if ($LASTEXITCODE) { throw 'Battle scene preparation failed' }
& $Python -m sf2tool.remake_battle_scene_content --rom $rom --upstream $upstream `
    --field-death-base (Join-Path $scene 'battle-scenes.json') --output $fieldScene
if ($LASTEXITCODE) { throw 'Field-death preparation failed' }
& $Python -m sf2tool.remake_battle31_content --base $Battle30Predecessor `
    --catalog (Join-Path $Battle30Predecessor 'world.zh-CN.json') `
    --upstream $upstream --rom $rom --canonical (Join-Path $root 'derived/canonical-map-import.json') `
    --encounter $encounter --scene (Join-Path $fieldScene 'battle-scenes.json') `
    --corpus (Join-Path $root 'sources/localization/v1/full-text/source.jsonl') `
    --names (Join-Path $root 'sources/localization/v1/full-text/names.zh-CN.jsonl') `
    --asset-root $env:SF2_PRODUCT_ASSET_ROOT --asset-manifest $env:SF2_PRODUCT_ASSET_MANIFEST_SHA256 `
    --output $Candidate
if ($LASTEXITCODE) { throw 'Battle31 candidate preparation failed' }
```

The pilot ran first. After the producer commit, the last producer invocation ran once more with
`$Candidate = Join-Path $Task 'candidate-final'`, which did not exist; it reused the same prepared
inputs. The two candidates were compared by member set, length and bytes, separately from the
predecessor-member/program/donor preservation checks reported above. Do not rerun all preparation
steps or create a third candidate to repeat that comparison.

For the finite private integration, use the same configured shell and set `$Candidate` to that
fresh candidate. Prerequisites are the existing SDK and completed offline locked restore for
`remake/tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj`, following the
[locked .NET workflow](../development-and-verification.md#locked-net-workflow). This task used
`--locked-mode`, a task source-empty NuGet configuration (`RestoreConfigFile`) and `NuGetAudit=false`,
with existing packages in worktree-local caches. No dependency download is part of this recipe.
The following inline body is the actual `sdk.py --private` environment mapping and test command,
expressed without depending on that ignored helper. It retains the selected non-campaign roles,
remaps campaign-contained inputs to the fresh candidate, and never writes formal selection.

```powershell
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:B31_REPLAY_CANDIDATE = $Candidate
@'
import os, subprocess
from pathlib import Path
from sf2tool.dotnet_environment import shared_dotnet_environment
from sf2tool.paths import REPO_ROOT
from sf2tool.remake_media_selection import (
    debug_environment, package_arguments, read_selection, shared_root,
)

env = shared_dotnet_environment(os.environ, REPO_ROOT)
root, roles = shared_root(), read_selection()
previous = package_arguments(roles, root)["campaign"]
candidate = Path(os.environ["B31_REPLAY_CANDIDATE"])
for key, value in debug_environment(roles, root).items():
    path = Path(value)
    env[key] = str(candidate / path.relative_to(previous)) if path.is_relative_to(previous) else value
env["SF2_DISPLAY_CATALOG"] = str(candidate / "world.zh-CN.json")
env["SF2_REQUIRE_PRIVATE_TESTS"] = "1"
raise SystemExit(subprocess.call([
    env["DOTNET_BIN"], "test", "tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj",
    "-c", "Release", "--no-restore", "--filter",
    "FullyQualifiedName~Battle31|FullyQualifiedName~PostVoyageGuidanceTests",
], cwd=REPO_ROOT / "remake", env=env))
'@ | & $Python -X utf8 -
if ($LASTEXITCODE) { throw 'Finite private integration failed' }
```

This filter produced the recorded114 passes before the last poison-suffix case was added. That case
then passed alone using `FullyQualifiedName~Battle31ContentTests.LastEnemyPoisonSuffix`; the current
broad filter includes it. The recorded evidence remains114 plus1, not a claimed later combined run.
These are private reader/GameSession integration checks, distinct from the small FREEZE3 rule tests
and from the four native processes. No helper receipt replaces process exit or stderr evidence.

## Source evidence and preflight inventory

The four original owners retain the detailed source operations, changed-state analysis and provenance:

- [Return, Frayja and admission](../../../docs/research/chapters/northern-travel-mitula/pacalon-return-frayja-and-battle31-admission.md).
- [Initialization and opening](../../../docs/research/chapters/northern-travel-mitula/battle31-initialization-and-opening.md).
- [Activation and first dispatch](../../../docs/research/chapters/northern-travel-mitula/battle31-activation-and-first-turn-dispatch.md).
- [Outcomes and Battle32 admission](../../../docs/research/chapters/northern-travel-mitula/battle31-outcomes-and-battle32-admission.md).

**Confirmed:** this audit reuses those original claims, checks the clean pinned SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6` and the existing `checked_canonical` identity guard,
and inspects current producers, Content, Domain, Application and adapter source at the base above.
Original ROM identity is the owners' USA SHA-256
`9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`; B verifies that identity
before bounded encounter/scene extraction. No old consumer-gap paragraph is treated as a current fact.

At the Phase A baseline, the formal selection was `battle29-v1` with its paired
Chinese catalog; [current publication](#formal-selected-pair) supersedes that selection boundary.
The separately retained **unselected** #2585 Battle30 `candidate-final` is read
only: 419,600,538 B, 61 maps, 1,483 programs, 4,276 English texts and 30 additional
encounters besides the root. It supplies the actual rain bodies and shrine continuation for this
preflight. B copies unchanged members into two independent candidates, never writable links.
Its package is not the selected player delivery. Formal pairing remains main-gate work.

The following inventory records the accepted A baseline; the B implementation and verification
section above supersedes its missing-binding states. **Supported** means an existing inspected mechanism or admitted predecessor
binding, **Missing binding** means new finite content/registration, and **Missing mechanism** means
the required current execution path rejects the behavior. These are engineering states, not evidence
labels. **Confirmed** applies to the inspected structure; **Inferred** to bounded consequences;
**Unknown** to unobserved execution. None of these rows claims a successful Battle31 run.

| Surface and required content | Actual consumer / engineering state | B action and limit |
| --- | --- | --- |
| Map2/36 F530 populations, shops, churches, Search, CURRENT stairs and first field operation | **Supported:** accepted rain-return package and current exploration/services/save consumers | Retain both complete setups, layout/search and prior receipts; only change the active offer callback and battle route. |
| Castle ally22 callback → `cs_5DA28` | **Missing binding:** candidate points to `frayja-journey-boundary`; actual compiler lowers the source wrapper and scene without native-call | Bind the real callback; held811 stays a no-op. Do not alter the shared init that hides already joined22. |
| Temporary following and membership | **Supported:** `follow`, flag followers, duplicate suppression, party flags and current save state | Follow22→31/offset2, then431/433/434, then wrapper811/82; no JoinForce22, active54, key grant or forced travel. |
| Map2 scan and Battle31 package | **Missing binding:** candidate has `battle-31`,431/531,`unavailable:true`; producer and encounter reader stop at30/44 | Admit exact PACALON31, header12/15/4/1, complete terrain/placements, source routes and live-party policy. |
| Full before scene and empty start/defeated/after bodies | **Supported mechanisms; missing program/resource closure** | Bind all reached records, aliases and token/wait controls; empty hooks still have wrapper behavior. |
| Regions, orders, ordinary AI, turn generation and no hidden spawns | **Supported:** current region/initialization/AI consumers | Preserve all15 rows/four regions/one point. No new scheduler, hidden-enemy system or exact-seed acceptance. |
| Necromancer FREEZE3 | **Missing mechanism:** `BattleEquipment.OrdinaryAiLoadout` excludes rank3 and `AttackSpellDefinition.RequireSupported(enemy:true)` rejects its range/radius | Extend only the evidenced enemy FREEZE3 admission. Existing AI scoring, spell action, cost and FreezeEffect remain owners. |
| Other spell/physical abilities | **Supported:** HEAL4/AURA1, BLAST3/FREEZE2, DISPEL1, status criticals and prowess patterns | Use real SourceEnemyAi selection. BOOST2 is retained in the book but original support AI does not cast it; do not invent a buff tactic. |
| Enemy action visuals | **Missing binding:** `BattleSceneContentReader.Body` lacks DEVIL_SOLDIER and NECROMANCER | Bind source Soldier2/palette2 and Necromancer39/palette0; prepare those bodies, retain existing five species. |
| Leader cleanup, exhaustion, defeat-first result ordering and after-join0 | **Supported:** `BattleOutcomeRules`, leader cleanup and `Sf2OutcomeReturnPolicy` | Configure source metadata; do not replace the result contract with a kill-boss-only objective. |
| Battle loss/Egress/Wing destination | **Supported mechanism; missing fixed route binding:** compiler's fixed-egress list currently covers13/16/17 only | Add31's source special-case binding to36(40,5),Up; preserve the independent saved church register. |
| New battle/field Save → cold Continue → next action | **Supported formats and consumers; Unknown for new closure** | Reuse current save codecs and return programs; verify the newly admitted encounter/follower state, not a new format. |
| Modern goals, Chinese catalog and battle save label | **Missing binding:** rain guidance suppresses431/531 and says Frayja is unavailable; battle save labels stop at30 | Add content-aware B goals/steps and Battle31→Pacalon label; old packages keep their old endpoints. |
| Beyond Pacalon / Battle32 | **Missing binding:** Map78 absent; Map74 has existing27 then unavailable32 and source811 callback | Keep the real southern city boundary in B. Do not present an unavailable encounter exception as recoverable gameplay. |
| Natural reach, exact hardware timing, audio/visual equivalence and native exit | **Unknown** | Static success is not runtime evidence; preserve predecessor exceptions and #2577. |

## Admission, companions and complete opening

**Confirmed (source and lowering):** Map36's rain setup selects logical ally22 at(27,8), Left.
Its active callback checks811 first. Clear811 calls the 19-record source scene, then writes811,
then82; held811 returns. The scene faces Peter7 and alias31 toward131, plays11 texts3323–3333,
follows22 behind31 at source offset2, and sets battle unlocks431/433/434. It contains no choice,
warp or recruitment. LEADER text tokens rebuild cached party lists from flags; they do not join22.
The source follow HP probe reads the high operand byte/Bowie; dead Frayja alone is not a reason
to suppress the offer. Existing follow handling owns that distinction.

The ordinary castle south warp is wildcard X/Y31 → town2(preserved X,1), Down. Map2's only battle
row is31 with wildcard trigger and crop(0,0,48,32). Clear431 explores; held431/clear531 admits;
held431/held531 clears431 **and still admits this scan**. Admission does not additionally require
F530/811/82/join22/active54. Preheld431 can divert an inbound town visit without the offer. Before
and start each check481; held481 skips their bodies while fresh roster/heal/load still occurs.
The start wrapper sets481 before its empty body. Product battle Continue restores its actual
saved battle; it is not a fabricated fresh field admission with original F88 set.

| Before-scene phase | Full retained content and existing mechanism |
| --- | --- |
| Construction | Explicit Map2/camera(16,2); main at21,4; Peter7, Frayja22, Geshp128, Cameela129, flame130 and four display soldiers131–134. Flag followers can preallocate7/22; aliases stay source-resolved. |
| Confrontation | Geshp/Cameela mosaics, flame animation acceleration, music34, fade, camera speed48, camera moves, actor moves/jumps/facings and complete texts2811–2844. Preserve C0 Geshp portrait modifiers and text2821's W2 despite its single-text macro. |
| Departures and deployment display | White flash operand2, timed waits, stop/start animation, custom Geshp speed48/48, shiver, four soldier placements/jumps, Cameela/Geshp mosaic-out and normal terminator. No key transfer or Frayja join. |
| Battle load | Rebuild physical entities from the actual combatants; no neutral31 table. Unjoined Frayja is not a battle member. Scene Death Monk131 differs from battle Master Monk135; Geshp/Cameela are not combat enemies. |
| Completion | Start, defeated and after bodies are `ms_Empty`. Keep their guards/tails; there is no omitted dramatic after scene to invent. |

Current `OriginalPrograms` lowering produces248 before instructions,62 offer instructions,5 wrapper
instructions and1 return instruction:316 total across four programs. Recursive inspection finds
no top-level or nested native-call. `cameraSpeed` now lowers to `camera-speed`; `ProgramRunner`
sets view speed and `ExplorationViewRunner` consumes it. `ac_animSpeedX2` lowers to FlagsB16 and
`EntityActionRunner` advances the stationary animation. `flashScreenWhite2` lowers to the supported
8-tick white-pulses cue. Mosaic/shiver, source movement/waits, text, portraits and terminal view-speed
reset also have consumers. These supersede the historical three refusal findings, but do not prove
this scene's runtime completion, actor capacity under arbitrary flags or exact original timing.

## All enemy slots, abilities and activation

**Confirmed:** all15 declared enemies are STARTING, with placement item NOTHING. Definitions retain
their equipped weapons. There are no hidden enemies, reinforcement rows or Battle31 region scripts.
Absent slots143–159 are not invented content. Commands/orders below are source operands, not promises
of a specific tactic. Region15 is the sentinel. FE means FOLLOW_ENEMY ordinal; FT means FOLLOW_TARGET;
MT0 uses the sole point(23,27).

| Ordinal / combatant | Species | Cell | Command | Primary / region; secondary / region |
| --- | --- | --- | --- | --- |
|0 /128|Devil Soldier23|23,27|LEADER|MT0 /2; NONE /15|
|1 /129|Dark Bishop81|21,19|ATTACKER3|FE0 /1; NONE /15|
|2 /130|Necromancer73|15,20|HEALER3|FE0 /1; NONE /15|
|3 /131|Harpy Queen47|23,26|SENTRY|NONE /15; NONE /15|
|4 /132|Harpy Queen47|32,23|ATTACKER1|FT0 /2; NONE /15|
|5 /133|Dark Knight21|25,20|SENTRY|NONE /15; NONE /15|
|6 /134|Orc Lord22|22,18|ATTACKER1|FT0 /1; NONE /15|
|7 /135|Master Monk82|19,18|HEALER4|FE6 /1; FE0 /15|
|8 /136|Harpy Queen47|10,16|ATTACKER1|FT0 /1; NONE /15|
|9 /137|Dark Knight21|17,11|ATTACKER1|NONE /15; NONE /15|
|10 /138|Orc Lord22|29,11|ATTACKER1|NONE /15; NONE /15|
|11 /139|Master Monk82|31,10|HEALER3|FE10 /15; NONE /15|
|12 /140|Orc Lord22|37,4|HEALER3|FE13 /0; FE13 /3|
|13 /141|Dark Knight21|39,2|ATTACKER2|NONE /0; NONE /3|
|14 /142|Harpy Queen47|23,15|SENTRY|NONE /15; NONE /15|

| Species | Definition ability/equipment | Existing execution and delta |
| --- | --- | --- |
|Devil Soldier|BOOST2; Great Axe; status-minor resistance; 1/8 half-bonus critical|Existing loadout/physical rules. Source `ai/command/support.asm` admits only MUDDLE2/DISPEL1, so its BOOST2 does not become an AI cast. New field/body/name bindings.|
|Dark Bishop|AURA1, BLAST3; Flail; 1/32 half-bonus critical/counter|Existing attack/healing AI and effects; preserve first-family and MP rules. Body42/1 already appears in Battle27.|
|Necromancer|FREEZE3; Flail; lightning-minor/status immunity; 1/32 half-bonus critical|Enemy rank3 admission is the new rule; existing freeze visual and AI family are reusable. New field/body/name bindings.|
|Harpy Queen|FREEZE2; unarmed; wind/fire weakness; silence critical|Existing flying movement, silence and enemy FREEZE2 from Battle30; body25/1.|
|Dark Knight|Chrome Lance; no spell; 1/4 half-bonus critical|Existing centaur movement and physical rule; body3/2.|
|Orc Lord|DISPEL1; Heavy Lance; 1/8 half-bonus critical|Existing ordinary DISPEL scoring/action and weapon rules; body10/2. HEALER3 on row12 does not add a healing spell.|
|Master Monk|HEAL4, DISPEL1; Brass Knuckles; 1/4 quarter-bonus critical,1/8 double|Existing HEAL4 selection, cost, full healing and MasterMonk prowess; body41/2.|

All seven use enhanced spell power, initial status NONE. Doubles are1/32 except Monk1/8;
counters1/16 except Bishop1/32. Preserve the raw definition values/difficulty/equipment ordering
from the initialization owner. No special drop-table row exists for31; do not convert the equipped
Great Axe into a guaranteed drop, erase equipment because placement says NOTHING, or add a Mithril
reward. Existing action rewards/custody and local town/castle Search remain separate.

Regions are rectangles encoded as ordered source quadrilaterals:0=(29,0)..(47,31),
1=(0,7)..(47,31),2=(0,14)..(47,31),3=(0,11)..(47,31). Reuse the integer triangle consumer,
not a substitute bounding-box test. The12 ally placement slots are
(21,4),(21,3),(22,3),(20,3),(22,4),(23,3),(20,4),(19,3),(21,2),(23,4),(20,2),(22,2),
filled from current living party membership rather than fixed names. Fresh placement lies outside
all four regions. F90–93 remain clear under that premise; no fresh spawn list is populated.
Rows1/7/11 initialize activation3000, the others2000. Relevant primary flags set active bit0;
rows12/13 can take secondary3 only when primary0 misses, retaining existing bit1 semantics.
SENTRY/NONE and inactive status do not imply exclusion from turns. The old source's extra slot160
RAM-alias observation is research evidence, not a reason to introduce a new shop-corruption rule here.

## Outcomes, real returns and persistence

**Confirmed:** `BattleOutcomeRules` counts placed living actors, gives leader/ally loss precedence,
and supports enemy exhaustion as well as the existing leader cleanup. Source31's nonzero leader
selector can remove remaining enemies when Bowie lives and enemy128 dies. A second-pass poison
death does not rerun the defeated hook in that suffix. Preserve both legal terminal routes and
simultaneous-loss precedence; the player goal must not say the leader must always be killed.

| Reached result/state | Required continuation |
| --- | --- |
|Victory, including held531|Heal eligible living/immortal allies; seed Map2 from actual first active member position/facing; empty after body (skip body when completed); JoinForce0 tail; clear431/set531; fresh town population and first operation. No Frayja join,432 write or fixed victory tile.|
|Defeat|Clear431 only when531 held; revive Bowie and halve gold; fixed castle36(40,5),Up. Preserve811/82/22/54/481/530 and the saved church register.|
|Battle EGRESS|Require/pay the real8 MP before the presentation/return suffix; no defeat gold loss; same fixed castle destination and completion-sensitive unlock update. Recovery after payment is not evidence that payment did not occur.|
|Battle Angel Wing|Consume the selected item slot before return; same destination/unlock rules, no defeat gold loss. Existing battle retreat mechanism is reused.|
|Town/castle rebuilt after outcome|Select live F530 setup, ordinary flag followers and current party; explicit entry clears temporary257 while CURRENT castle stairs preserve it. Joined22's existing hide rule remains.|
|Offer already completed / changed party|Held811 does not replay or rearm. F82 is independent of joined22/active54; preserve existing HP/MP/EXP/custody, including dead/unjoined22, and do not require a particular twelve-person party.|
|Product save|Keep current-format party, flags, custody, field visit or battle state and saved church. Battle save label is Pacalon. Independent cold Continue must restore the published slot and allow the next ordinary action.|

`Sf2OutcomeReturnPolicy.EgressDestination` already honors `FixedEgress`; the producer must emit it
for31 rather than merely setting `outcomeEgressMap[31]=36`, which otherwise yields to the live
church register. This is finite source binding, not a new return mechanism. Neither a castle visit
nor temporary following authorizes changing `EGRESS_MAP`. No new battle item-drop or save schema
is needed. Field Egress and the separate overworld Wing issue are not expanded by this local slice.

## Working layout, exits and subsequent travel

**Confirmed (direct candidate/canonical comparison):** Map2,36,74 base layouts equal the checked
canonical words. Each uses64×64 storage; town's active area/battle crop is48×32. Map2's layer0 main
plane is at0,0, other plane0,32, with256/256 parallax and no autoscroll. All20 F530 puddle copies,
doors, roofs and two pickup rows remain. Battle terrain is a separate48×48 dataset, not collision
bits from the town image. It still needs31's pinned encounter admission. Town music8 becomes33 in
battle; opening explicitly requests34. Source custom background is TOWN_0.

Castle36 retains its main0,0..47,31 area and upper50,0..61,15 area, four CURRENT stair transfers,
shared search/init and priest. Town northern source rows(19,0)/(23,0), then wildcard X/Y0 enter
castle(20,30)/(22,30)/preserved X,30. Castle wildcard X/Y31 returns to town preserved X,1. Town
south wildcard X/Y31 requests71(22,16), Down, with live F530 substitution to78.

**Inferred:** a finite breadth-first walk over the actual candidate layout, applying only F530
copies, the current stair direction rule and collision/active-area masks, connects town(21,1)
to both northern markers in3 steps and its south marker(22,31) in33. Castle(20,30) reaches the
interaction cell(27,9) in30 steps and its south marker in1. It ignores dynamic actors, doors not
yet opened, input timing and event interruptions. It does not prove a natural path or church
reach: the closed-door graph does not connect the castle nave and priest wing. Reuse accepted
castle services/stair evidence, then check the new returned state's first operation. Do not
mistake this deliberately restricted graph for a new collision defect or remove population to
make it pass. No full-world path survey or ROM geometry extraction was performed.

| Ordinary later seam | Source contract and actual current boundary |
| --- | --- |
|Town south →71/78|Candidate replaces F530 south with a recoverable bilingual step response; dry route remains real. Map78 has no prepared map. B retains this exact boundary and offers town/castle exploration and saving.|
|71/78 north →74|Source scroll at wildcard X/Y0 reaches74(preserved X,62), retaining the exploration lifetime.71 exists;78 does not. No Frayja scene warp supplies this journey.|
|Map74 zone Y61|Existing source callback: clear527 arms427 then428–430/reload; held527 requires811 and clear532 to arm432/reload. It does not test531,82,22 or54. The partial request's ordinary seed is CURRENT(0,61), not preserve-X.|
|Map74 scan|Existing candidate orders27 then unavailable32. Stale427 wins; held completion clears its unlock but still admits once. F531 alone does not admit32. `BattleEntry.Select` throws for unavailable32; that is not a bilingual return-to-control boundary.|
|Alternate frontier proposal|Opening78 would also require its real layout/media/travel/field-Egress, reverse scrolls, legal Battle32 interception and all newly reached exits. It is a separate wider scope, not a hidden prerequisite for fixed castle retreat.|

B must not enable the Map78 corridor, promise Battle32 travel in guidance, or silently convert the
existing Map74 exception into a successful encounter. If a later implementation discovers a
required accepted save or ordinary route that crosses that frontier, stop that expansion and give
main-gate the precise start/flags/request and choices: retain the bounded Pacalon result, or admit
the real corridor plus a recoverable boundary at its first unsupported interface. Never resolve
it with flag clearing, fixed fake reload coordinates or an invented battle trigger.

## Localization and resource delta

**Confirmed (candidate inspection):** all45 English IDs2811–2844 and3323–3333 exist; all45 are
absent from the paired Chinese catalog. Enemy names23/73 are absent. Required field sprites87
(Devil Soldier) and137 (Necromancer) are absent;51,85,86,111,141,145,146,156,159,171 already exist.
Frayja22, Cameela44 and Geshp45 portraits already exist. Existing audio includes town8/CB,
battle33/C0, opening34/BD and relevant existing effect cues81/82. Reuse exact selected cue/context
bindings; a matching command number alone does not establish the right timer/PCM. No audio capture
or new actor portrait is justified by this inventory.

The scene reader needs two new species mappings: DEVIL_SOLDIER→(2,2), NECROMANCER→(39,0), from
`data/stats/enemies/enemybattlesprites.asm` and enums at the source pin. Other required bodies are
already in retained Battle27–30 documents. Reuse the accepted scene donor and selected FreezeEffect,
HEAL/AURA/BLAST/DISPEL/physical assets; merge only missing actors/resources, preserving existing
ally/weapon bindings on name collisions. A new scene document may still serialize shared banks.

Use the existing source/translation `_world_row` join and token checks for the45 new catalog rows,
plus2 name rows. Do not write source dialogue into this owner or public fixtures. Modern guidance
needs three content-aware phases: speak to Frayja; depart the castle/finish the Pacalon encounter;
then explore/save in town and castle with the southern limit disclosed. Following is companionship,
not a recruitment objective. Use the existing `guidance.pacalon` save label. Example new modern
wording (not original dialogue):

| State | English | Simplified Chinese |
| --- | --- | --- |
|Offer available|Speak to Frayja in Pacalon Castle.|前往帕卡隆城堡，与弗雷亚交谈。|
|Offer complete, encounter pending|Leave the castle through its southern exit.|从南侧出口离开城堡。|
|Victory/return|Explore Pacalon's town and castle. You can save at church; the southern route remains unavailable in this chapter.|探索帕卡隆城镇与城堡。你可以在教堂保存；本章节尚未开放南方路线。|

Bind new guidance to actual31 content and relevant431/531/811/setup state; F530 alone must not
advertise B on the selected Battle29 pair. Cover held811 with82 clear without inventing membership,
and avoid telling a completed531 visit to repeat the offer. Existing old package text remains valid.

**Inferred B planning budget, not a measured build:** one encounter, four newly reached programs,
two field sprites, two scene bodies,45 Chinese rows/two names, and a few goal keys. Existing maps,
portraits/audio and effects are reused. Allow256 KiB for new compact gameplay/program/catalog
metadata,512 KiB for the two field sprites and changed scene imagery, and8 MiB total package growth
including the serialized scene. Pilot before enlarging these limits; missing source-matched resources
or further reached programs require a named delta, not automatic media regeneration.

The [package storage diagnosis](../content/presentation-assets.md#campaign-package-storage) separates
new content from whole-file rewrites. The predecessor world is102,418,244 B and its Battle30 scene
7,045,828 B; about5.85 MB of that scene was repeated banks in the accepted diagnosis. Rewriting the
world and a catalog while adding a similar scene can write roughly110–115 MB per reproduction even
when new scripts/images are much smaller. Do not call that amount new story or hide the complete
logical package size behind hardlinks. No shared-bank format, compression/cache layer or generic
asset repository is proposed here.

For B, propose one serial preparation pilot and one fresh committed reproduction, at most440 MiB
logical bytes each/880 MiB per retained pair and1.5 GiB total lane scratch, including temporary
assembly and logs. Reuse unchanged members by the existing safe mechanism. JSON handling is O(B)
time/space for the loaded document; compare old/new serialized fields and files directly rather than
add hashes for change detection. Budget1 GiB producer working set and60s per preparation based on
the predecessor's333 MB/3.12s, with measurement and a stop/replan on material excess. This is headroom,
not proof of memory or runtime. No network/model/media-generation expense is planned. Main-gate owns
retained candidates, selection, rollback and cleanup after review.

## B ownership and execution order

The authorized B write set is below; no blanket ownership of Application, schemas or rendering is
needed. Each addition resolves a concrete missing binding or rejection named in the preflight.
`GameText.Keys.cs` was unnecessary; the existing guidance registration owns the new keys.

| Order | Exact candidate paths | Purpose |
| --- | --- | --- |
|1|`src/sf2tool/remake_battle31_content.py` (new); `src/sf2tool/remake_exploration_battles.py`; `src/sf2tool/remake_battle_scene_content.py`; `src/sf2tool/verification_engine_paths.py`|Compose the accepted predecessor; register31/code/header/source inputs and fixed36 retreat; admit scene31; register the new remake producer. Keep earlier programs/media and all existing southern stops.|
|2|`remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs`; `remake/src/Sf2.Remake.Content/Scenarios/BattleSceneContentReader.cs`|Add exact source/ROM encounter pin through existing admission and the two species/body pairs. Existing scenario reader already derives regions, leader cleanup and no-drop default.|
|3|`remake/src/Sf2.Remake.Domain/Battles/Rules/BattleEquipment.cs`; `remake/src/Sf2.Remake.Domain/Gameplay/Sf2/AttackSpellDefinition.cs`|Admit source enemy FREEZE3 at actual loadout and range/radius gates. Keep spell-book agreement, actor, MP, targeting and higher-rank guards.|
|4|`remake/src/Sf2.Remake.Content/Scenarios/PrivatePostVoyageGuidance.cs`; `remake/game/src/Localization/GameText.Guidance.cs`; `remake/game/src/Localization/SaveLocationNames.cs`; `remake/game/localization/en.po`; `remake/game/localization/zh_CN.po`|Actual-content goals/next steps, bilingual frontier disclosure and battle save label. Catalog output is private/generated.|
|5|`remake/tests/Sf2.Remake.Engine.Tests/Battle31RulesTests.cs` (new); `remake/tests/Sf2.Remake.Engine.Tests/Battle31ContentTests.cs` (new); `remake/tests/Sf2.Remake.Engine.Tests/PostVoyageGuidanceTests.cs`|Small genuine rule tests; separately labeled finite private reader/GameSession observations; affected guidance behavior. No producer/observer/report tests.|
|6|This owner; `remake/docs/godot/objective-guidance.md`; `remake/docs/application/remaining-campaign-risk-baseline.md`; `remake/docs/capability-status.md`|Record actual current boundary, runtime evidence/remaining Unknowns and handoff. Serialize shared docs.|

No changes are presently justified in `OpeningLoadoutBindings`, save codecs, `BattleOutcome`,
`SourceEnemyAi`, scene action runners, GameRoot or schemas. Existing public guidance keys can be
registered by their existing mechanism; add `GameText.Keys.cs` only if the new keys actually require
it. An observed additional consumer rejection or oversized touched responsibility requires a precise
ownership amendment before editing, not suppressing the error. New handwritten files stay below
1,000 physical lines; extract an affected oversized responsibility if needed, without speculative APIs.

## Representative acceptance and stopping rules

1. **Small behavior units first.** Exercise an automatic ordinary enemy's legal packed FREEZE3
   book, real AI selection, action admission, range3/radius1, MP payment and affected targets; include
   low-MP fallback/no-MP and a rejected unsupported higher rank. Use tiny authored public data, not
   a private package. Do not duplicate already accepted HEAL/DISPEL/critical/region suites. Add a
   small unit for any other genuinely new rule only if implementation reveals one.
2. **One fresh candidate and finite integration.** Actual `OpeningNewGameReader`/GameSession admits
   it with its paired catalog and scene closure. Check all15 placements/books/bodies/four regions,
   real Frayja callback and full before→battle→empty after→field chain. Distinguish this from units.
   Cover a leader cleanup and ordinary exhaustion (including poison suffix), defeat-first precedence,
   held481/531 entry, held811 no-op and a changed living party. Use a few targeted cases, not a
   Cartesian product. Inspect first returned movement/services and source follower/member separation.
3. **Retreat and persistence at the real seam.** In finite integration, defeat/Egress/Wing each
   returns to36 with payment/gold/custody as applicable even when the saved church is elsewhere;
   verify the saved church remains unchanged. Check one meaningful ordinary field save with811/82
   and one battle save, actual codecs and restored next action. Existing Map2/15/36 rain service,
   Search, full-pack and localization evidence is reused; no three-city rerun.
4. **Small product E2E chain.** Propose three serial game processes, total at most600s: active
   Frayja interaction/ordinary south entry/full opening, one enemy FREEZE3 observation, battle Save
   & Quit; independent cold battle Continue→ordinary legal victory→complete return/first operation
   and field Save & Quit; independent cold field Continue→next action and the reversible southern
   boundary. A controlled progression start is labeled, not called a natural full-campaign journey.
   Native input/projection and process/error receipts are required, screenshots are prohibited.
   A finite managed comparison covers other outcome branches; no enemy×language×flag×viewport matrix.
5. **Reuse and stop.** Reuse the assigned installation/project/debug instance unless a concrete
   startup/import/persistence requirement needs a process boundary. Before observation, check current
   API signatures, input owner, published-session identity and quit completion. Stop at the first
   observer failure; preserve it and narrow the correction. Do not relaunch old Battle30 to repair
   its historical observer record. B may need its own cold comparison but cannot certify that old run.
6. **Scoped integration gates.** Use `uv run --offline sf2 verify engine` and
   `uv run --offline sf2 verify adapter` under the accepted environment selection, plus direct
   affected content checks and clean committed `uv run sf2 verify plan --base origin/main --head HEAD`.
   Interpret shared Python paths semantically before an authorized `--scope engine` override.
   No normal/full research suite follows merely from adding finite remake bindings. Preserve failing
   nodes and rerun only affected checks after correction. Independent main-gate reviews the exact
   head/CI, merges, pairs/selects and releases outputs; the worker does none of those acceptance acts.

The new B chain must separately report gameplay, observer exceptions, source/DLL identity, process
exit and resource use. #2577's original native shutdown cause/fix remains **Unknown**. Battle30's
limited cold-battle identity evidence, null-to-Dictionary observer errors and prior exit warnings
remain as recorded in its owner. This static audit neither repairs nor turns them green.

## Static reproduction and Phase A disposition

Use the lane's ignored private-input configuration in the launching process, the authorized existing
Python environment read-only, `PYTHONDONTWRITEBYTECODE=1`, this checkout's `src` as `PYTHONPATH`, and
task-local TEMP. A does not install/sync, start SDK/Godot/H3, build a candidate or create external runs.
Its total scratch allowance is2 MiB text,128 KiB per file. Read one world and small scene documents
sequentially; output only scalar IDs/counts and selected structural rows, never image/PCM banks.

The following bounded Python body reproduces the content/lowering claims; pass the registered
pinned source and retained Battle30 candidate directories as its two arguments. Existing guarded
canonical identity is reused. It does not read ROM bytes or create output content:

```python
import json, os, sys
from pathlib import Path
from sf2tool.remake_exploration_content import checked_canonical
from sf2tool.remake_exploration_programs import OriginalPrograms

up, candidate = map(Path, sys.argv[1:3])
root = Path(os.environ["SF2_SHARED_INPUT_ROOT"])
canonical = checked_canonical(root / "derived/canonical-map-import.json", up)
world = json.loads((candidate / "world.json").read_bytes())["world"]
catalog = json.loads((candidate / "world.zh-CN.json").read_bytes())
needed = set(range(2811, 2845)) | set(range(3323, 3334))
print("missing texts", sorted(needed - {r["id"] for r in world["texts"]}),
      sorted(needed - {r["id"] for r in catalog["texts"]}))
for kind, key, wanted in [("sprites", "sprite", {87, 137}),
                          ("portraits", "portrait", {22, 44, 45})]:
    print(kind, sorted(wanted - {r[key] for r in world["presentation"][kind]}))
print("Map78 present", any(r["id"] == "map-78" for r in world["maps"]))
compiler = OriginalPrograms(canonical, up, scene_maps=[2, 36])
compiler.register_file("disasm/data/battles/entries/battle31/cs_beforebattle.asm")
for f in (up / "disasm/data/maps/entries/map36/mapsetups").glob("*.asm"):
    compiler.register_file(f.relative_to(up).as_posix())
for symbol in ("bbcs_31", "cs_5DA28", "Map36_212_EntityEvent0"):
    compiler.compile(symbol)
def native_calls(value):
    if isinstance(value, dict):
        if value.get("op") == "native-call":
            yield value.get("symbol")
        for child in value.values():
            yield from native_calls(child)
    elif isinstance(value, list):
        for child in value:
            yield from native_calls(child)
for key, program in compiler.programs.items():
    print(key, len(program["instructions"]), list(native_calls(program)))
```

Direct checks cover the exact authorized paths, UTF-8, affected local links/anchors, tables,
balanced fences, private-path/content exclusion, Ruff and `git diff --check`. The clean committed
planner and exact-head CI are reported with the PR; the executable results are separated above.
The Phase A scratch import-name failure remains in its accepted owner history and was not replayed.

At handoff, immutable source, predecessor and borrowed-environment reads are released. No native
process or42583 listener remains. Task-local pilot/fresh candidates, input preparations, logs,
offline dependency copy and build outputs remain for main-gate review; the fresh candidate is also
held for independent admission and possible formal pairing. The external task run contains all four
process receipts and disposable saves, including the failed03 attempt. Main-gate is their sole
acceptance/cleanup consumer; cleanup follows review/merge and release of any pairing dependency.
The worker does not remove candidates, receipts, external runs or predecessor material. Exactly334
new untracked non-reparse UID files were moved intact to task `import-generated` and byte-compared;
five import-only tracked sidecars were archived and restored to their clean Git checkout bytes.
No generated sidecar enters the PR. The [publication section](#formal-selected-pair) owns the
later paired selection and rollback; natural whole-route play remains outstanding.
