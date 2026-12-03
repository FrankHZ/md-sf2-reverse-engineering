# Agent Guide

## Mission and Source of Truth

This repository reverse engineers the US Mega Drive/Genesis release of **Shining Force II**, turns
original behavior into reproducible evidence and implementation-neutral contracts, and uses those
contracts to build an independently maintained remake.

Tracked repository owners and exact Git objects are the durable source of truth. Chats, handoffs,
ignored reports, and external agent memory are coordination state, not project evidence. Record every
durable finding, decision, reproduction command, unresolved question, and acceptance boundary in its
owning tracked document or executable contract.

Research describes the original. Design contracts express accepted behavior without choosing an
engine. Remake code consumes those contracts and must not become evidence for claims about the
original game.

## Start and Route

1. Apply this file once. If the client already injected it, do not reread it.
2. Derive the live commit, tree, status, worktrees, branches, and recent history from Git before
   assuming any lane, artifact, counter, or directory exists.
3. Read the compact [agent resume route](./docs/operations/agent-resume.md), then the closest owning
   document and only the decisions or checklists required by the task.
4. Read the complete root README, documentation index, or source-coverage ledger only when changing
   or auditing their global scope, routing, counters, or frontier.
5. Reproduce a claim from its named command and fixture instead of copying an old progress summary.

The [resume route](./docs/operations/agent-resume.md#route-by-task-ownership) indexes the owners.
For Phase 2 use the runbook and ADR 0004 acceptance checklist. H3 callback exceptions must reach
the status/exit contract. Place new schemas according to [schema ownership](./schemas/README.md).

Design-language maintenance follows the [authoring language policy](./docs/design/documentation-roadmap.md#authoring-language-policy):
maintain high-quality English and Chinese L0–L2; link directly from L2 to English L3 and maintain
L3 only in English. Do not dispatch Chinese L3 translations, summaries or glossary-drift review.
Legacy Chinese L3 pages remain frozen until their navigation/inventory retirement. Game i18n is separate.

## Agent and Session Routing

Use [ADR 0018](./docs/decisions/0018-astra-role-routing-trial.md#current-routing) for task models.
[Project governance](./docs/operations/github-project-governance.md#task-lifecycle) owns dispatch,
completion intake, recovery and independent integration. Keep same-outcome corrections with the
executor. Delegate only bounded independent subtasks when authorized.

In this project, a user request to "派发 worker" explicitly requests a new, sidebar-visible
independent Codex chat for a new formal mainline slice. Main-gate uses `create_thread` and
confirms dispatch from its returned creation receipt. In-thread subagents only handle separately
authorized supporting work; they do not substitute for that execution chat. If independent chat
creation fails, report the actual failure. Corrections for the same slice continue in its original
execution chat.

Default to worker-initiated completion intake: after dispatch, main-gate does independent work or
ends its turn; do not keep it alive with repeated waits or status reads. The user authorizes assigned
workers to report readiness, failure, blockers or needed decisions to the designated main-gate chat.
Include the human authorization source and destination in dispatch; follow the messaging tool's
requirements. Ordinary progress stays with the worker. See [completion intake](./docs/operations/github-project-governance.md#completion-intake)
for delivery, exceptions and independent review; reporting does not authorize self-merge.

For an [audit or design assignment](./docs/operations/github-project-governance.md#audit-and-design-assignments),
follow the evidence within the agreed decision boundary. Before editing, apply the ownership rules below.

## Git, Ownership, and Integration

`main` is the serialized integration branch, not an ordinary write worktree. Start a new slice from
current accepted `origin/main` in an isolated worktree and a short-lived topic branch whose prefix
matches the lane: `codex/research-*`, `codex/design-*`, `codex/tooling-*`, `codex/remake-*`, or
`codex/repo-*`.

Prefer reusing a dedicated isolated worktree across sequential Issue tasks. After the previous slice
is merged, tracked changes are clean and the old writer has stopped, start the next topic branch from
current accepted `origin/main` in that worktree and explicitly transfer ownership to the new executor.
Record any retained idle Godot/debug instance and transfer its control with the environment; a task
boundary alone does not require restarting it. Task creation or archival does not itself authorize
environment creation or cleanup. Keep results and failures available through review. After acceptance
and merge, clear checkout scratch under the [post-merge rules](./docs/operations/github-project-governance.md#worktree-selection-and-retirement).
Main-gate owns creating (or reusing), checking and running the authorized cleanup script, then
verifying its result. Do not default to asking the user to create or execute it; report an actual
permission/tool blocker without bypassing it. The linked rules own cleanup scope and exclusions.
Use separate ignored outputs for new runs and dependency-based gate invalidation. Create another worktree when concurrent
work or preserving a required reproduction environment needs separate isolation. Reuse never permits
ordinary writes on `main` or multiple active writers in one worktree.

Before editing, declare the exact owned paths, shared-path needs, dependencies, semantic boundary,
and acceptance commands. Check all live worktrees and open topics for competing ownership. One path
has one active writer; never run parallel writers in one worktree. Serialize shared registries,
indexes, routing documents, schemas, fixtures, and aggregate tests.

Consume accepted `main` only. If a slice truly depends on unmerged work, declare the stacked
dependency and merge order. Never cite an unmerged conclusion as a repository fact or silently copy
another topic's code.

Keep worker scratch in the assigned isolated worktree's `local/`; never use the integration
checkout's `local/` for worker outputs or main-gate review scripts, reports and intermediates.
Main-gate review/cleanup material belongs in a task-owned directory under the configured operator
root's `local/runs/`. Runs and disposable saves that require a location outside Git also use a
separate owned directory there; this is not a shared worker scratch pool. Other writable state
stays isolated to its owning worktree. Registered immutable inputs remain read-only. Follow the
[directory responsibilities](./docs/operations/local-private-inputs.md#single-volume-local-layout)
and [cleanup lifecycle](./docs/operations/github-project-governance.md#worktree-selection-and-retirement);
record the output destination and cleanup owner before running a task.

The operator's `local/runs/` is a shared parent, not shared writable scratch. Each external run has
one assigned owner and a distinct directory. Workers report every owned run as released or retained
with a named consumer and release condition at handoff; main-gate clears accepted released runs,
its own review/dispatch intermediates and empty task parents under the
[external-run lifecycle](./docs/operations/github-project-governance.md#external-run-ownership-and-cleanup).

Managed JDK, H1 binaries, .NET and Godot installations are shared through ignored machine
configuration; maintained research tool consumers require `SF2_TOOLCHAIN_ROOT`. BizHawk executes the verified registered installation with explicit worktree-local configuration,
cwd, TEMP and writable paths under serial installation ownership. Follow the local input/tool
owner for the executable-base controller-default/user-database exceptions; cwd is not a sandbox. Follow the
[local input/tool owner](./docs/operations/local-private-inputs.md) for selection and verification.

The writable-state exception is one explicitly configured
`DOTNET_CLI_HOME` for this project's worktrees on the same host. Use absolute `DOTNET_BIN` and
`DOTNET_CLI_HOME` selections and force `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false` before every controlled
SDK launch, including informational commands. Only SDK-owned CLI state belongs in the shared home;
NuGet/Python environments and caches, TEMP, builds, imports, exports and evidence remain worktree-local.
Never change user or machine registry PATH as part of a gate. Follow the
[remake environment route](./remake/docs/development-and-verification.md#locked-net-workflow) for
selection and verification; do not replay historical per-run CLI-home launchers.

Before handoff, update onto current `origin/main`, resolve ownership conflicts semantically, run the
selected gates, stage only the declared paths, inspect the cached diff and private boundary, commit,
push, and leave a Draft PR for independent integration. An unmerged branch is collaboration state,
not a second source of truth. For an accepted worktree selected for retirement, follow
[the retirement procedure](docs/operations/github-project-governance.md#worktree-selection-and-retirement).
Ref deletion requires separate authorization.

## Scale and Resource Planning

Before a large or materially expanded acquisition or processing run, select the minimum sufficient
evidence granularity and estimate input, intermediate and output volumes, time/space complexity and
resource costs. Record assumptions, budgets, publication headroom, concurrency and replan conditions
in the owning plan. Reuse measurements or a representative small pilot to validate uncertain
estimates before scaling. Streaming, indexing and bounded queues do not bound total work.
Follow [the scale-planning owner](./docs/operations/bounded-inspection-and-review.md#plan-before-scaling)
for project details; keep small tasks proportional and use existing ownership/review rather than a
new permission procedure. Preserve required events, failures and existing cleanup boundaries.

## Evidence and Provenance

Use exactly these evidence labels:

- **Confirmed:** reproduced by a project-owned command/test or directly supported by named source,
  ROM, and runtime observations appropriate to the claim.
- **Inferred:** strongly supported but not independently reproduced at the required boundary.
- **Unknown:** an explicit open question; never fill it with a convenient assumption.

For non-trivial original-game claims, retain enough provenance to reproduce the result: private input
identity, pinned upstream repository and commit, source symbol or ROM/RAM address, tool version,
command, fixture, and observed result as applicable. Preserve disagreements and design a focused test
instead of selecting the convenient source.
Before escalating a contract mismatch as a product choice, follow the
[evidence-conflict workflow](docs/operations/github-project-governance.md#resolve-evidence-conflicts-before-product-choices).

Static source shape proves structure, not natural reach, caller state, timing, presentation, or
hardware behavior. A bounded H3 observation proves only its named seam. Apply the static-first and
three-part runtime-admission rules in ADRs 0003, 0014, and 0016; an Unknown register is not an
automatic emulator-work queue.

Do not claim strict clean-room development when implementers have inspected disassembly. Preserve the
practical boundary: research owns provenance and behavior; remake code consumes accepted contracts
and uses project-authored, properly licensed, or explicitly local private content.

## Baseline and Private Boundary

The original baseline is the USA retail ROM identified by tracked manifests and the root README, plus
the pinned `ShiningForceCentral/SF2DISASM` `master` revision. Never rely on a floating default branch,
substitute a community feature branch for the original, or modify the only canonical private input to
match a tool's filename convention. Copy required inputs into ignored scratch and verify their exact
identity before use.

ROMs, patches, rebuilt ROMs, SRAM, save states, traces, movies, memory dumps, extracted game content,
downloaded executables, ignored upstream checkouts, and generated exports are private or generated by
default. Do not commit, upload, attach, redistribute, or leak their absolute paths. Public fixtures
contain only the minimum redistributable facts needed to express a contract. Public remake builds use
project-authored or properly licensed assets; a successful local/private gate grants no distribution
right.

Third-party source or binaries require pinned provenance and an explicit compatible license before
vendoring. A public repository is not itself permission to copy or relicense its contents.

## Verification Rules

Apply the [RNG acceptance policy](./remake/docs/development-and-verification.md#rng-in-acceptance):
ordinary feature/content acceptance does not require matching final seeds or extra runs for seed
equality. For a comparison that needs identical random conditions, inject seeds and necessary legal
state through existing controlled scenario inputs; keep production RNG natural. Test random rules
or seed persistence directly only when the change or an observed failure makes them relevant.

Choose verification by the kind of change. The user's new-engine test policy controls over older
blanket gate or test-preservation wording in this guide, ADRs, runbooks, and historical slice recipes:

- Add small unit tests of actual engine behavior. Validation, reference replay, probes, fixture
  drivers, planners, gates, reports, and test helpers are already verification; do not add tests of
  those programs or rename them as engine behavior.
- Migrate useful old behavior assertions or retire obsolete tests with their owning capability.
  There is no test-count target, replacement-per-deletion rule, or requirement for the old aggregate
  suite to remain green. Preserve original evidence and completed failures.
- Run an affected reference comparison or adapter observation directly when its claim needs it.
  Godot acceptance reads the running instance's state/input/projection and errors. Gameplay and research checks prohibit
  screenshots. Only dedicated production UI demo review may capture necessary stills locally in ignored
  output. Never collect frames in bulk or publish private content. Reuse the owned Godot installation, project, and running debug instance. Name the
  concrete failure or necessary startup/import/export/cleanup check before restarting or isolating it.
- Documentation-only work uses direct document/scope checks. Do not launch normal/full Python,
  .NET, Godot, or H3 suites solely because guidance changed or an earlier run was incomplete in inputs.

[ADR 0019](./docs/decisions/0019-state-and-content-driven-remake-engine.md) owns the adopted direction
and current M0/M1 boundaries. `uv run sf2 verify engine` runs the dedicated Domain/Application/Content
behavior unit project; `uv run sf2 verify adapter` compiles the actual adapter. M5 retired the
transitional reference runtime, host and legacy test projects; `remake/reference/inputs` holds only
external controlled comparison inputs. Production projects must not depend on reference data. Main-gate owns remote
required-check configuration and independent integration. Research and genuinely shared changes
retain their affected evidence requirements; an engine-only slice does not inherit Phase 2's profile.

`uv` owns the Python environment and lock. Use `uv sync --locked`; do not create a parallel
requirements workflow or install project dependencies into the system interpreter.

Before local verification, load the current ignored private-input configuration in the same process
that launches the command; follow [Local Private Inputs](./docs/operations/local-private-inputs.md).
An absent worktree-default ROM does not establish that the registered shared ROM is unavailable.
Check input selection and run the narrow ROM verifier before reporting a ROM blocker. Keep missing
configuration, missing input, identity mismatch, and later toolchain failures distinct in handoffs.

For research/evidence work, the existing normal local verification command is:

```powershell
uv run sf2 verify
```

Pair it with the narrow test or H2/H3 command that owns that research slice. On a clean committed
head, use `uv run sf2 verify plan --base origin/main --head HEAD` to obtain the dependency-aware gate
selection. Interpret the plan under the scope rules above and the
[verification owner](./remake/docs/development-and-verification.md#repository-planner). An unclassified
research path requires resolving its evidence dependency. The planner automatically scopes remake
changes and excludes retired engine tests. For declared engine-only CLI/harness/planner wiring, use
`verify plan --scope engine` only after reviewing its semantic boundary; research changes in those
shared files still require their research selection. Do not reinstate the old aggregate for retirement.

`uv run sf2 verify --full` is exceptional. Run it only for a phase milestone, release/merge readiness,
shared harness or legacy-rail semantics, an upstream change that invalidates the full profile, or an
explicit full-parity request. It is not the default for ordinary research, design, documentation, or
bounded remake work. Follow ADR 0012 and the owning runbook for exact invalidation rules.

Treat a completed long-running suite that reports failures as discovery evidence, not as a reason to
repeat the whole suite after every correction. Preserve its exact failing node IDs and result. Verify
the correction by rerunning those nodes, or their owning test files when node IDs are unavailable,
plus the narrow gates selected by the changed paths. Do not rerun the complete slow suite in the same
slice merely to replace a red aggregate result with a green one. Repeat it only when the user
explicitly requests that rerun or the authoritative planner or runbook requires it because the
correction itself broadened invalidation.

Carry completed suite results, failing nodes, and process completion state in replacement-session
handoffs. Never describe a completed failing run as interrupted or unknown and restart it from
scratch.

Gate invalidation is path- and dependency-based, not commit-SHA-based. A `main` advance limited to
accepted, non-registered Layer B design-synthesis documents does not invalidate an already passing
research full gate; after rebase, run the owning narrow command plus the normal `uv run sf2 verify`.
A design-synthesis branch or a design-only advance of `main` never triggers it.

Never weaken a golden, schema, fixture, digest, or accepted comparison merely to make a change pass.
First determine whether evidence, extraction, documentation, or implementation is wrong, then update
the owning surface with preserved failure history.

Tools must treat canonical inputs as read-only and write reproducible output only to an explicit
ignored destination. Do not overwrite, normalize, or mutate source evidence as a side effect of
verification. Keep private/generated artifacts out of Git and public CI.

## Change Discipline

Keep new or extracted handwritten source below 1,000 physical lines, with responsibilities small
enough to review independently. When touching oversized source, extract the affected responsibility
without adding net growth; apply the [source review rules](docs/operations/bounded-inspection-and-review.md#source-size-and-responsibility)
for thresholds, exclusions and direct checks.

- Make one narrow, reviewable change with one clear owner and acceptance boundary.
- Size engine slices around a coherent rule or user behavior. A reference case, exact round, receipt
  count, character sequence, or named scenario endpoint does not define gameplay legality. Review
  changed valid states/content as well as the fixed comparison; preserve true source-specific rules.
- The smallest maintainable solution may replace a coupled mechanism. Do not preserve a known design
  defect merely to minimize changed lines or satisfy tests of its internal structure. Declare any
  required scope expansion and resolve competing ownership before editing it.
- Search for an existing owner, parser, schema, fixture, port, or reducer before creating another.
- Do not add empty scaffolding, speculative abstractions, or duplicate state authorities.
- Keep original-fidelity facts separate from remake design and intentional deviations.
- Do not report a subsystem complete while its unsupported capabilities and Unknowns are hidden.
- Route ordinary Phase 2 delegation, correction, recovery, and blockers through the complete Phase 2
  lane runbook instead of recreating its mechanics here.
- Keep the legacy `scripts/*.ps1` compatibility surface frozen; new maintained logic belongs in
  `src/sf2tool/` unless an accepted owner says otherwise.

## Definition of Done

A slice is done when its exact diff matches declared ownership, relevant docs and executable contracts
agree about current versus planned behavior, provenance and Unknowns are explicit, outputs are
reproducible, private/generated artifacts remain untracked, and the applicable checks required for
its scope pass. Record the committed plan and actual CI behavior, preserve completed failures,
leave a clean worktree and freeze a Draft PR for independent review. A pending executable-policy
cutover or unavailable required observation stays explicit in the handoff and is not a passed gate;
do not claim acceptance or restore a superseded blanket gate to hide that boundary.
