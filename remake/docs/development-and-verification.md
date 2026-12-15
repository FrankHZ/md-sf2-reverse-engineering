# Development and Verification

> - **Human onboarding & setup:** [Quickstart Guide](quickstart.md) ([中文上手指南](quickstart.zh-CN.md)) · [Player Guide](player-guide.md) ([中文操作手册](player-guide.zh-CN.md))
> - **Content-vs-code & Debug concepts (L2):** [Modern Engine, Content Collaboration, and Debug Support](../../docs/design/synthesis/themes/engine-content-and-debug.md)
> - **Historical slice observation logs:** [Historical Slice Observation Records](evidence/development-verification-records.md) · [Retained Comparisons](evidence/retained-comparisons.md)

This entry owns **current** remake build, debug, and verification commands and gate selection rules.
Do not copy human setup tutorials here, and do not append per-ticket observation logs or timing
receipts to this page.

> **Maintenance convention:** Update this file only when a shared command, SDK/import rule, planner
> scope, CI job, or verification policy changes. Record per-slice native results, measurements, and
> completed failures in the owning feature/mechanism document or PR handoff.

## Current Command Routes

| Task | Current command / rule | Authoritative owner |
| --- | --- | --- |
| **SDK & Godot automation** | Start with the [controlled launch](#locked-net-workflow) before the first restore, build, import or probe. Run the selected engine tests or adapter build in that shell. | [Fresh worktree setup](../../docs/operations/local-private-inputs.md#fresh-worktree-setup) |
| **Debug host build & Godot import** | Follow the [controlled build and import steps](#locked-net-workflow) before launching Godot or `debug_dev.py`. Neither builds C#. | [Host verification](verification/host.md) |
| **Ordinary human play (non-Debug)** | Public authored: `& $env:GODOT_BIN --path remake/game -- --authored-package <path>`. Private campaign: select an external manual save profile (`remake/tools/select_save_profile.ps1`), load `sf2tool.remake_media_selection`, launch `& $env:GODOT_BIN --path remake/game` (`SF2_DEBUG_PORT` unset, Debug Auto Victory Off). | [Quickstart Guide](quickstart.md) · [Player Guide](player-guide.md) |
| **Explicit Debug launch (`debug_dev.py`)** | `python remake/tools/debug_dev.py --port 42332 --run-dir '<fresh-dir-outside-git>' <target>` — defaults to hidden Windows desktop + silent `Dummy` audio + isolated run dir. Add `--foreground` / `--audio` for human review; never point at real player saves. | [Local Game Debug Port](verification/debug-port.md#development-default) |
| **Local Windows Release export** | `uv run python -m sf2tool.remake_windows_package --templates <godot-4.7.2-tpz> --output "$PWD/local/windows-candidate-<label>"` (fresh label, ~4.74 GB+ headroom, local-only). | [Private Local Windows Candidate](windows-local-candidate.md#build-and-run) |
| **Gate selection & planner** | Docs-only: direct link/anchor/format/scope checks + `git diff --check origin/main..HEAD`. Code/content: `uv run sf2 verify plan --base origin/main --head HEAD` (`--scope engine` only for declared engine-only CLI/harness wiring). Research lane: `uv run sf2 verify` (`--full` is exceptional). | [Repository Planner](#repository-planner) · [Proportional Gate Guide](#proportional-gate-guide) · [ADR 0012](../../docs/decisions/0012-dependency-aware-partitioned-verification.md) |

---

## General live observation and semantic commands

Use the [C# loopback debug port](verification/debug-port.md) for an explicitly enabled development
or exported game. Development runs use the [explicit debug launch entry](verification/debug-port.md#development-default):
select a save or E2E target, default to silent background launch, and opt into `--foreground` or
`--audio` only when needed. For actions supply the launcher’s native `--pid` and `--launch`
plus the deployed PE's `--module` per the [connection check](verification/debug-port.md#verify-the-operating-connection).
Use `--exported` for a relocated candidate.

Choose a focused subsystem verification recipe only for an affected behavior:
[host/input](verification/host.md), [battle/rules/scenes](verification/battles.md),
[battle save/continue](verification/battle-save.md), or
[field/programs](verification/field-programs.md). Historical journey recipes in evidence records
do not add prerequisites to an unrelated slice.

## Local Windows export

The [private Windows candidate recipe](windows-local-candidate.md) owns repeatable Release export,
explicit four-role content closure, relocated execution, and the local-only distribution boundary.
Use its narrow export/adapter checks for packaging work; it does not request a campaign replay.

---

## Scope

This document owns current remake commands and verification selection. The user's test policy,
recorded in [ADR 0019](../../docs/decisions/0019-state-and-content-driven-remake-engine.md), controls
over older blanket gate and test-preservation recipes:

- Add small unit tests of actual new-engine behavior, with independent expected values and meaningful
  state/configuration variation. A small session using real reducers is a useful unit boundary.
- Use the minimum legal in-memory state for a rule. Add a short integration case when the
  changed connection needs it. A private reader/GameSession traversal is an integration check.
- Reference comparisons, validation, probes, fixture drivers, planners, gates, reports, and test
  helpers are themselves verification. Use them directly when needed; do not add tests of those
  programs.
- Migrate useful behavior assertions or retire obsolete tests with their owning capability. Test
  counts, a replacement for every deletion, and a green old aggregate are not acceptance targets.
- Documentation-only changes use direct link/anchor/fence/table/example, scope, `git diff --check
  origin/main..HEAD`, and private-boundary checks. They do not require a new normal/full, .NET,
  Godot, or H3 run.

For new or changed Godot UI, first compose or extend native controls, containers, Theme, focus,
and signals, including for game-specific interactions. When retaining custom handling, identify
the player requirement and the specific gap in the native mechanism in the owning design or PR
([Member and Settings examples](godot/ui-architecture.md#native-controls-for-members-and-settings)).

Godot functional acceptance observes the actual running instance: Application snapshots, commands,
presenter projections, node geometry/visibility/focus where relevant, and process errors.
Checks that do not require a real foreground window run in the background/headless by default.
Use foreground only for evidence that requires actual focus, a physical window, or rendering;
explain the concrete need before launch and group the minimum necessary observations.
Screenshots, image comparison, and frame inspection are prohibited for ordinary game functional
verification and original-game research; existing completed images remain historical artifacts.
For a currently running session without a loaded observation channel, follow
[live managed inspection](../../docs/operations/godot-live-inspection.md) before considering a restart.

Reuse the same verified Godot installation, owning project, and running debug instance. A concrete
failure, necessary code/import restart, observed contamination, or test of startup/export/cleanup
can justify a bounded restart or isolated instance; record the reason. Main-gate owns required-check
configuration during integration; a candidate must report its actual CI outcome and that boundary
explicitly. [ADR 0012](../../docs/decisions/0012-dependency-aware-partitioned-verification.md)
continues to own affected research evidence selection.

### Dedicated UI preview visual review

For a changed player-facing layer, open the [dedicated production UI preview](../game/probes/previews/README.md)
and compare actual appearance with the linked [scene and subpage design](godot/ui-scene-review.md#scenes-in-the-playable-demo).
Select the affected page, supported size, language, and relevant states. Review legibility,
hierarchy, focus, clipping, contrast, and modal coverage. A necessary screenshot is permitted only
in this dedicated preview; keep it in ignored local scratch and keep images with private assets out
of Git and public attachments. Record the route and visual finding in the owning document or review
(or record a visual coverage gap if none exists). The [bulk frame workflow](#retired-bulk-frame-workflow)
remains retired.

### Retired bulk frame workflow

The user's 2026-10-04 decision retires the previous whole-route per-frame H4 capture, processing,
and audit workflow. Its [historical recipes](evidence/retained-comparisons.md) do not authorize
another bulk run, processing pass, or frame-by-frame audit. C was terminated by user retirement;
D was already cancelled. Large raw frame captures and reader-derived databases from `#534` C/D and
`#605` are authorized for disposal under `#615` (cleanup status belongs to that Issue). Small
failure/acceptance records, reproduction slices, published compact reports, and original ROMs/save
states/source/asset libraries remain retained.

Future work starts from the missing behavior or evidence relation, reuses accepted static rules and
bounded results, and applies the [scale-planning policy](#observation-and-comparison-planning)
before acquisition. Current product acceptance uses the
[explicit default-keyboard scope](evidence/retained-comparisons.md#current-keyboard-comparison-scope).
Retiring this workflow does not turn unresolved assertions into PASS or erase historical failures.

---

## Locked .NET Workflow

Use a fresh PowerShell 7 process at the repository root for automation. Choose an unused
absolute directory in the assigned operator [run namespace](../../docs/operations/github-project-governance.md#external-run-ownership-and-cleanup).
Run setup **before** the first restore, build, Godot import or probe. Use the same process
for its children. Exit it before manual play or GitHub operations. Never reuse a player profile.

```powershell
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$run = Join-Path $operatorRoot 'local/runs/issue-N/attempt-1'
& ./src/sf2tool/worktree.ps1 -RunDirectory $run
```

Set `$operatorRoot` to the absolute operator project directory first. For public-only work
add `-Public` after setting [tool paths](quickstart.md#path-b--develop-or-run-public-authored-scenarios).
Keep the shared absolute `DOTNET_CLI_HOME` and an absolute `DOTNET_BIN`. Setup selects
checkout-local NuGet caches, forces `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`, and isolates
AppData and saves. The launcher owns its own fresh child run, logs and save location.
Use the pinned SDK and Godot Mono from [tool selection](../../docs/operations/local-private-inputs.md#selections).
Leave user PATH and player settings alone.

If the configured host lacks the pinned SDK, select a separate installation in this shell
after setup. Keep the previous installation and checkout configuration intact.

```powershell
$env:DOTNET_ROOT = '<absolute-directory-containing-dotnet.exe>'
$env:DOTNET_BIN = Join-Path $env:DOTNET_ROOT 'dotnet.exe'
$env:PATH = $env:DOTNET_ROOT + [IO.Path]::PathSeparator + $env:PATH
```

From `remake/` or `tools/h4-comparison/`, check `& $env:DOTNET_BIN --version` against that
directory's `global.json` before restoring with `--locked-mode`. Both require exactly `10.0.405`.
Check `& $env:DOTNET_BIN --list-runtimes` for `Microsoft.NETCore.App` 10.0.x. The remake,
its tests and tools, and H4 target `net10.0`. Close the shell to drop the override. Use the previous
host with a revision that pins its SDK.

For framework changes, use fresh build and import outputs. Check the running adapter's
[module ID](verification/debug-port.md#verify-the-operating-connection) against the deployed DLL
and inspect the loaded `coreclr.dll` path and version. The Godot 4.7.2 Windows editor's
`GodotPlugins.runtimeconfig.json` requests .NET 8 with `LatestMajor`, so its declared version
alone cannot identify the running CLR. Check the [relocated Windows export](windows-local-candidate.md)
separately with developer paths removed.

Direct commands inherit TEMP/TMP at `$run/tmp`. For engine and adapter checks, the
[Python harness](../../src/sf2tool/harness.py) calls
[`shared_dotnet_environment`](../../src/sf2tool/dotnet_environment.py) for .NET children.
It keeps absolute paths under the checkout's `local/` and redirects missing or external values
to `local/tmp/dotnet`. Include both locations in the [handoff](#worktree-environment-and-run-evidence).

Run the selected check only. `uv run --locked sf2 verify engine` runs behavior tests and
`uv run --locked sf2 verify adapter` builds Release. Neither needs a private game package.
A native observation needs Debug. Build from `remake/` for the pinned SDK. Stop on a nonzero
exit. Run the last command only for first use or changed project resources, including PO files.

```powershell
Push-Location remake
try {
    & $env:DOTNET_BIN restore game/Sf2.Remake.Godot.csproj --locked-mode
    & $env:DOTNET_BIN build game/Sf2.Remake.Godot.csproj --configuration Debug --no-restore
} finally { Pop-Location }
& $env:GODOT_BIN --headless --path remake/game --editor --import --quit --log-file (Join-Path $run 'import.log')
```

Check import diagnostics even on exit zero. Reuse a valid build and an owned instance for
unchanged inputs. Confirm process, module and actual selection before sending commands.
A missing or failed import cannot be repaired by launching stale output.

## Repository Planner

On a clean committed head, inspect current gate selection without executing gates:

```powershell
uv run --locked sf2 verify plan --base origin/main --head HEAD
```

The [planner](../../src/sf2tool/verification_plan.py) automatically selects `engine-unit` and/or
`adapter-build` for ordinary product/test paths without the old solution or always-run `public-core`.
Ordinary documentation and retired engine-test paths add no execution. Controlled inputs under
`remake/reference/inputs/` select `engine-unit`. Shared product/build inputs select downstream builds.

The planner and the Actions `scope` job use the same [public path policy](../../src/sf2tool/verification_engine_paths.py).
The local planner can also select `public-core`, private evidence partitions, and focused tooling
commands. Those commands have their own inputs and do not expand the set of public jobs.
`public-core` is the local research commit gate, including registered input and toolchain checks.

| Changed input | Affected public checks |
| --- | --- |
| Game payload producers, including the shared candidate writer, ending stages and return visits | `engine-unit`, `adapter-build`, `research-public`. Game readers consume their programs, map and battle data, visuals or catalog bindings. |
| Presentation asset builder, pack definitions and `presentation-toolchain.json` | `engine-unit`, `adapter-build`, `research-public`. The local plan also selects `tests/python/test_remake_assets.py`. Editing only that test uses the ordinary Python test route. |
| Delivery, role resolution, relative media index and private inventory tooling | `research-public`. These paths package, select, or inspect existing payloads. |
| Application, Domain, Content, or product content inputs | `engine-unit`, `adapter-build`, `private-admission-build`. The standalone admission tool builds against Content. |
| Adapter sources / engine tests / standalone private admission or live inspector | Only the respective consumer job. |
| Workflow and public path policy | All six affected jobs. Both the dispatcher and its output contract can change. |
| Document index, research or contract docs, media metadata | `research-public` checks required links in `docs/README.md` via `sf2 design-contracts test`. Ordinary docs select no jobs. |
| `remake/tools/debug_dev.py` or `remake/tools/showcase_starts/*.json` alone | No managed build. Check the affected launch arguments or controlled start directly. |

For launcher options run `uv run --locked python remake/tools/debug_dev.py --help` and exercise
the changed argument or environment selection. For a start, parse the changed JSON and compare
its map, position, party and flags with the [scenario](application/pre-voyage-campaign.md#showcase-starts-and-continuity)
or [mid/late route](evidence/mid-late-showcase-e2e.md). A gameplay claim also needs the
[controlled Debug observation](verification/host.md).

Public checks use authored/public inputs. A passing build does not run the private producer,
validate a local package closure, or observe native gameplay. Follow the owning reproduction and
private acceptance instructions for those claims. For the four game payload examples, the first
consumer is the private world/battle/catalog reader. Their individual receipts remain in the
[Hassan](application/polca-optional-interactions.md), [Fairy Woods](application/fairy-woods.md),
[tactical base](application/tactical-base-design.md) and [voyage](application/continuous-voyage-design.md)
owners.

Shared CLI/harness/planner changes retain conservative research selection by default. For a declared
engine-only wiring change in those shared modules, inspect the actual diff and use:

```powershell
uv run --locked sf2 verify plan --scope engine --base origin/main --head HEAD
```

That explicit scope adds `research-public` lint/traceability/index checks for the wiring and rejects
research artifacts or other shared inputs. Path admission cannot detect a semantic research change
inside an allowed module: such a change must retain its research plan/dependency.

The normal `uv run sf2 verify` command remains the research lane's normal route—not a new-engine or
documentation-only default. `uv run sf2 verify --full` remains exceptional for an applicable
research milestone, materially shared evidence-harness change, release boundary, or explicit
full-parity request. Preserve completed stage results and failures rather than repeating suites to
erase red aggregates.

## GitHub Public

Current [public-checks.yml](../../.github/workflows/public-checks.yml) runs on every pull request
and `main` push. The scope job compares the two event commits directly (PR base/head or push
before/after). The local planner uses the merge base and a clean checked-out head. These path
sets can differ when the base branch has advanced. Both readers include deleted paths and use
`--no-renames` to classify both sides of a rename. Unavailable or invalid event commits fail the
scope job before it writes any outputs.

To inspect the same six booleans as Actions without running the jobs, pass the full event SHA
values to the dependency-free selector from the repository root:

```powershell
python -B src/sf2tool/verification_engine_paths.py -- $eventBaseSha $eventHeadSha
```

The jobs use the existing check names:

| Job | Current execution |
| --- | --- |
| `scope` | Compare the event Git range; emit engine, adapter, research, H4, private-admission, and live-inspection affected-path booleans. |
| `live-inspection-build` | Locked restore/build of the standalone [live inspector](../../docs/operations/godot-live-inspection.md); no game build or private input. |
| `private-admission-build` | Locked restore/build of [`Sf2.Remake.PrivateAdmission`](#private-world-mutation-probes) and its Content dependencies; no private execution. |
| `engine-unit` | Locked restore/build/test of `Engine.Tests` and production dependencies using pinned .NET SDK; no Python, native Godot, or private input. |
| `adapter-build` | Locked restore/build of the ordinary game C# project; no Godot tests or editor launch. |
| `research-public` | Locked Python/uv, Ruff, direct design-contract traceability, and research-index and public media metadata checks. |
| `h4-comparison-build` | Build standalone C# comparison executable with pinned SDK/runtime; no native game or original input. |

Path-irrelevant jobs report `skipped`; applicable jobs require a real pass. Non-research
documentation and legacy remake test edits select no product jobs. Main-gate owns required-check
configuration; the reference host job was retired at M5.

## Proportional Gate Guide

| Change | Required kind of evidence |
| --- | --- |
| New-engine rule/state/content behavior | Small meaningful engine unit tests; affected product build; direct reference comparison only for its affected claim |
| Godot input/presentation | Affected adapter build and needed actual-instance observation; review changed visual layers in [dedicated UI preview](#dedicated-ui-preview-visual-review) |
| Verification/probe/planner/report code | Execute and inspect the needed verification directly; add no tests of verification infrastructure |
| Documentation/instructions | Direct document, link/anchor, `git diff --check origin/main..HEAD`, and scope checks; committed planner inspection; honest CI outcome |
| Original research or genuinely shared evidence input | Owning research requirements and affected dependencies; keep original evidence/provenance intact |

Use [Bounded Inspection and Review](../../docs/operations/bounded-inspection-and-review.md) for
exact identity, semantic review, and completed-result handoffs.

### RNG in Acceptance

Ordinary feature, presentation and modernized-content acceptance does not require identical final
RNG seeds between old and new content, normal and skipped playback, or different reading tempos.
Check the requested behavior, story effects, resources and usable handoff. Do not add runs solely
to obtain or prove seed equality; changed logical service counts can naturally change shared seeds
and later random outcomes without changing the random rules.

When a comparison needs the same random conditions, inject the required seeds and other legal
starting state at the controlled scenario boundary using an existing fixture, start input or Debug
entry. Record the injected state and the scope of the result; it does not prove natural reachability.
Seed injection alone does not guarantee an identical trace when the semantic command stream differs.
The [determinism contract](../../docs/design/synthesis/themes/engine-content-and-debug.md#what-determinism-actually-requires)
explains that distinction; it is not a requirement to compare every gameplay run deterministically.

Production play keeps its natural RNG progression. Do not add artificial waits or rewrite live/save
seeds to match an old trace. If the change actually affects a random rule, seed persistence or an
observed unintended RNG consumption, verify that specific behavior with a focused controlled case.
Retain existing differences and failures honestly; this policy does not turn a gameplay-rule defect
into an acceptable presentation difference or authorize writes to real player saves.

## Process, Path, and Artifact Safety

### Worktree Environment and Run Evidence

Reuse a dedicated isolated worktree after its previous topic is merged, tracked state is clean, and
owned processes are settled; start the next topic at accepted `origin/main`.

After acceptance and merge, [main-gate clears](../../docs/operations/github-project-governance.md#worktree-selection-and-retirement)
only released task outputs with no consumers, including task-specific caches, temporary files and
external runs. Keep `local/private-inputs.ps1`, reusable caches, `local/tmp/` and `local/tmp/dotnet/`
themselves, and any contents of uncertain ownership.

| State | Lifetime |
| --- | --- |
| Python environment and `uv` cache | Reuse worktree-local `UV_PROJECT_ENVIRONMENT` and `UV_CACHE_DIR`; sync lock only when needed. |
| NuGet packages and HTTP cache | Reuse worktree-local selections; only SDK-owned CLI state is shared. |
| `.NET` CLI | Existing absolute `DOTNET_BIN`, shared absolute `DOTNET_CLI_HOME`, forced PATH opt-out at every launch. |
| Godot | Existing verified installation/project/debug instance unless a concrete exception applies. |
| Outputs | Separate logs, receipts, and failure evidence for new runs; reuse build/import state unless isolation is required. |

Use argument lists, bounded timeouts, and owned process-tree cleanup. Inspect actual errors as well
as exit status. Preserve the first failure and its node/command IDs, logs, and completion state;
after a correction rerun only affected engine behavior or directly invalidated verification. Keep
private/generated inputs, tools, `.godot/`, `bin/`, `obj/`, exports, and receipts out of Git.

---

## Observation and Comparison Planning

### Minimum sufficient feature acceptance

Choose the smallest check that distinguishes correct behavior from the reported failure.

| Change | Evidence |
| --- | --- |
| Rule or transition | A small real engine case at a controlled start. Exercise the transition itself. |
| Package or composition | Read the affected inputs through the production consumer. |
| Presentation, input, timing | Observe the relevant live state and next input in one short route. |
| Persistence | Check the affected save and restore. Use a new process for a cold-start claim. |
| Documentation | Check changed claims, links and commands directly. |

Use separate short starts for exploration and battle unless their handoff changed. Skip
unrelated journeys, seed comparisons, full victories and language or viewport matrices.
Retain completed failures and correct the affected case. Reuse valid evidence after unrelated
edits. Do not report unobserved behavior as passed.

### Collection cost

Routine work requires no estimates or sampling. Apply [scale planning](../../docs/operations/bounded-inspection-and-review.md#plan-before-scaling)
only for bulk or materially expanded captures. Preserve the specific events supporting the claim.

## Optional Private .NET Checks

Private engine checks use xUnit's `PrivateInputFact` (`PrivateBattleEncounterTests` and
`PrivateBattleInitializationTests` are ordinary in-memory facts and always run):

| Engine.Tests family | Required selections |
| --- | --- |
| `PrivateBattleScenarioTests`, `PrivateSourceAiTests`, `PrivateActionBindingTests` | `SF2_PRIVATE_BATTLE01_DATA`, `SF2_PRIVATE_BATTLE01_SCENE`, `SF2_PRIVATE_BATTLE01_TERRAIN`, `SF2_PRIVATE_STATIC_DATA`, `SF2_PRIVATE_ENEMY_DATA`, `SF2_PRIVATE_ENEMY_GOLD`, plus `SF2_PRIVATE_CONTROLLED_START` for scenario/source-AI checks |
| `PrivateExplorationTests`, `PrivateBattleEntryProgramTests`, `PrivateBattleOutcomeProgramTests` | Six battle inputs above plus `SF2_PRIVATE_EXPLORATION_CONTENT` |

`PrivatePresentationBytesAndRequiredSpriteLinksAreAdmittedBeforeStartup` additionally requires a
world prepared with `--rom-path` and `--presentation-root`. With no inputs selected, optional
checks report **skipped** (partial selection fails; set `SF2_REQUIRE_PRIVATE_TESTS=1` to fail on
missing inputs). Never interpret public success with private skips as private acceptance. Follow
[Local Private Inputs](../../docs/operations/local-private-inputs.md) for read-only selection and
`uv run sf2 rom verify`.

## Selected Battle01 Startup Inputs

`PrivateBattleEncounterReader` consumes selected Battle01 data/scene exports
([battle01-data](../../manifests/extractions/battle01-data.json),
[battle01-scene](../../manifests/extractions/battle01-scene.json)) plus H1 split
`disasm/data/battles/entries/battle01/terrain.bin`. Reuse accepted exports read-only after checking
identity; `scripts/Export-Battle01Data.ps1` and `Export-Battle01Scene.ps1` remain a frozen
compatibility surface (new tooling belongs in `src/sf2tool/`). Historical Map 3 reference details
remain pinned at [`1c4c786a`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/1c4c786a6e2c630e1cfadf4daa88dbd7687caa19/remake/docs/map03-playability-plan.md).

## Private world mutation probes

**Standard rigor:** [`Sf2.Remake.PrivateAdmission`](../tools/Sf2.Remake.PrivateAdmission/Program.cs)
owns reproducible private world admission checks (`private-admission-build` compiles it in public CI
without private inputs).

### Supported package and path contract

Supports the prepared services world (`world.json`) plus its eight fixed world-relative encounter/
input dependencies (`battle02/{placement.json,scene.json,terrain.bin}`, `battle02-party.json`,
`accepted-inputs/SF2_PRIVATE_{STATIC_DATA,ENEMY_DATA,ENEMY_GOLD}.json`,
`scene02-field-01/battle-scenes.json`). The package is read-only; the tool copies only those eight
files and one serialized `mutation.json` to an explicit non-existing `--scratch` beneath this
checkout's `local/` (no symlinks/junctions). Pass `--repository <checkout> --package <dir> --scratch <dir>`
with the seven `SF2_PRIVATE_` battle/static/enemy/gold/controlled-start variables loaded.

### Direct reproduction

From `remake/` after loading the locked SDK and private environment (choose a fresh `--scratch`
every run):

```powershell
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$project = 'tools/Sf2.Remake.PrivateAdmission/Sf2.Remake.PrivateAdmission.csproj'
& $env:DOTNET_BIN restore $project --locked-mode
& $env:DOTNET_BIN build $project --configuration Release --no-restore
& $env:DOTNET_BIN run --project $project --configuration Release --no-build --no-restore -- `
  --repository .. --package <accepted-package-dir> --scratch local/<fresh-scratch>
```

Valid JSON-only control must pass before negative controls run; all five controls passing exits 0.
Historical `#1569`/`#1576` run timings, byte counts, and preserved failure logs live in
[Historical Slice Observation Records](evidence/development-verification-records.md#private-world-mutation-probes--preserved-run-records).

## Retired Official Godot Gate

The former `sf2tool.remake_godot` import/export gate verified only the retired `public-synthetic`
reference host and is retired. Its bounded process runner now lives in `sf2tool.bounded_process`.
Local Windows export checks belong to [Private Local Windows Candidate](windows-local-candidate.md).

---

## Historical Observation Records (Moved)

Per-slice observation recipes, single-run measurements, and completed failure logs moved to
[`evidence/development-verification-records.md`](evidence/development-verification-records.md)
during `#2383` Phase A (pre-split verbatim archive pinned at
[`50e4c61e`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/50e4c61e0ceedff7502104b4fe8fab340a9c336c/remake/docs/development-and-verification.md)).
The table below preserves every existing inbound anchor:

| Preserved anchor | Moved evidence record |
| --- | --- |
| <a id="pre-voyage-chinese-consumer-observation"></a>`#pre-voyage-chinese-consumer-observation` | [Pre-voyage Chinese consumer observation](evidence/development-verification-records.md#pre-voyage-chinese-consumer-observation) |
| <a id="ordinary-clock-and-save-entry"></a><a id="native-reproduction"></a>`#ordinary-clock-and-save-entry` · `#native-reproduction` | [Ordinary clock and save entry](evidence/development-verification-records.md#ordinary-clock-and-save-entry) · [Native reproduction](evidence/development-verification-records.md#native-reproduction) |
| <a id="galam-shop-and-supply-observation"></a>`#galam-shop-and-supply-observation` | [Galam shop and supply observation](evidence/development-verification-records.md#galam-shop-and-supply-observation) |
| <a id="silence-observation"></a>`#silence-observation` | [Silence observation](evidence/development-verification-records.md#silence-observation) |
| <a id="enemy-spell-observation"></a>`#enemy-spell-observation` | [Enemy spell observation](evidence/development-verification-records.md#enemy-spell-observation) |
| <a id="player-attack-spell-observation"></a>`#player-attack-spell-observation` | [Player attack-spell observation](evidence/development-verification-records.md#player-attack-spell-observation) |
| <a id="high-rank-elemental-magic-observation"></a>`#high-rank-elemental-magic-observation` | [High-rank elemental Magic observation](evidence/development-verification-records.md#high-rank-elemental-magic-observation) |
| <a id="early-ranged-physical-observation"></a>`#early-ranged-physical-observation` | [Early ranged physical observation](evidence/development-verification-records.md#early-ranged-physical-observation) |
| <a id="typed-json-object-shape-observation"></a>`#typed-json-object-shape-observation` | [Typed JSON object-shape observation](evidence/development-verification-records.md#typed-json-object-shape-observation) |
| <a id="authored-field-player-return"></a>`#authored-field-player-return` | [Authored field-player return](evidence/development-verification-records.md#authored-field-player-return) |
| <a id="ordinary-host-lifecycle-observation"></a>`#ordinary-host-lifecycle-observation` | [Ordinary host lifecycle observation](evidence/development-verification-records.md#ordinary-host-lifecycle-observation) |
| <a id="jaro-victory-authored-observation"></a>`#jaro-victory-authored-observation` | [Jaro victory authored observation](evidence/development-verification-records.md#jaro-victory-authored-observation) |
| <a id="poison-authored-observation"></a>`#poison-authored-observation` | [Poison authored observation](evidence/development-verification-records.md#poison-authored-observation) |
| <a id="battle-discard-authored-observation"></a>`#battle-discard-authored-observation` | [Battle discard authored observation](evidence/development-verification-records.md#battle-discard-authored-observation) |
| <a id="battle-give-authored-observation"></a>`#battle-give-authored-observation` | [Battle Give authored observation](evidence/development-verification-records.md#battle-give-authored-observation) |
| <a id="connected-battle-give-observation"></a>`#connected-battle-give-observation` | [Connected battle Give observation](evidence/development-verification-records.md#connected-battle-give-observation) |
| <a id="connected-battle-discard-observation"></a>`#connected-battle-discard-observation` | [Connected battle discard observation](evidence/development-verification-records.md#connected-battle-discard-observation) |
| <a id="battle-equipment-authored-observation"></a>`#battle-equipment-authored-observation` | [Battle equipment authored observation](evidence/development-verification-records.md#battle-equipment-authored-observation) |
| <a id="connected-battle-equipment-observation"></a>`#connected-battle-equipment-observation` | [Connected battle equipment observation](evidence/development-verification-records.md#connected-battle-equipment-observation) |
| <a id="aura-authored-observation"></a>`#aura-authored-observation` | [AURA authored observation](evidence/development-verification-records.md#aura-authored-observation) |
| <a id="caravan-authored-observation"></a>`#caravan-authored-observation` | [Caravan authored observation](evidence/development-verification-records.md#caravan-authored-observation) |
| <a id="jaro-conversion-authored-observation"></a>`#jaro-conversion-authored-observation` | [Jaro conversion authored observation](evidence/development-verification-records.md#jaro-conversion-authored-observation) |
| <a id="hidden-spawn-authored-observation"></a>`#hidden-spawn-authored-observation` | [Hidden-spawn authored observation](evidence/development-verification-records.md#hidden-spawn-authored-observation) |
| <a id="prism-laser-authored-observation"></a>`#prism-laser-authored-observation` | [Prism laser authored observation](evidence/development-verification-records.md#prism-laser-authored-observation) |
| <a id="battle-item-drop-authored-observations"></a>`#battle-item-drop-authored-observations` | [Battle item-drop authored observations](evidence/development-verification-records.md#battle-item-drop-authored-observations) |
| <a id="leader-cleanup-authored-observation"></a>`#leader-cleanup-authored-observation` | [Leader cleanup authored observation](evidence/development-verification-records.md#leader-cleanup-authored-observation) |
| <a id="taros-authored-observation"></a>`#taros-authored-observation` | [Taros authored observation](evidence/development-verification-records.md#taros-authored-observation) |
| <a id="battle-search-observation"></a>`#battle-search-observation` | [Battle Search observation](evidence/development-verification-records.md#battle-search-observation) |
| <a id="weapon-composition-observation"></a>`#weapon-composition-observation` | [Weapon composition observation](evidence/development-verification-records.md#weapon-composition-observation) |
| <a id="battle-speed-and-message-observation"></a>`#battle-speed-and-message-observation` | [Battle Speed and message observation](evidence/development-verification-records.md#battle-speed-and-message-observation) |
