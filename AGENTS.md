# Agent Guide

## Mission and Source of Truth

Research the USA release of Shining Force II. Research owns original behavior, design contracts own
engine-independent rules, and the independently maintained remake consumes those contracts. Use
tracked owners and exact Git objects for durable decisions, evidence, reproduction and open questions.
Chat and ignored files coordinate work. Never infer original behavior from the remake.

## Start and Route

Apply this guide once. Check live Git, then follow the [resume route](docs/operations/agent-resume.md)
to the closest owner. Read global indexes only for changes to their scope, counts or navigation.
Reuse existing decisions and helpers. Choose the smallest maintainable change that meets the outcome.
Ordinary work needs no estimate, resource ledger, separate plan or repeated permission for retries.

## Agent and Session Routing

[Governance](docs/operations/github-project-governance.md#task-lifecycle) owns dispatch, recovery
and independent integration. Use [ADR 0018](docs/decisions/0018-astra-role-routing-trial.md#current-routing).
“派发 worker” means a new sidebar-visible independent Codex chat via `create_thread` for an authorized
formal slice. Confirm from the creation receipt or report the actual failure. Keep corrections in the
original chat. In-thread agents may do separately authorized bounded support only.

The user authorizes assigned workers to report readiness, failure, blockers or needed decisions to the
designated main-gate chat. Include the human authorization and destination in dispatch. Follow the
messaging tool's rules. Main-gate does independent work or ends its turn after dispatch. Use
[completion intake](docs/operations/github-project-governance.md#completion-intake), without polling.
Workers never merge their own delivery.

## Git, Ownership, and Integration

- Count all worktrees across volumes before dispatch. Share four to five including `main` and
  maintenance. Queue at capacity. Reserve `main` for integration. Reuse a released checkout. Start a short
  `codex/{research,design,tooling,remake,repo}-*` topic from accepted `origin/main`. Declare any stack.
  Check live worktrees and open topics before editing. State outcome, paths, dependencies and checks
  once. One writer per checkout and shared path.
- From the checkout root in PowerShell 7 run `& ./src/sf2tool/worktree.ps1` before local tools
  (`-Public` for public inputs only). Use the [controlled launch](remake/docs/development-and-verification.md#locked-net-workflow)
  before the first automated restore, build, import or probe. Use absolute `DOTNET_BIN` and shared
  `DOTNET_CLI_HOME`, force `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`. Never edit registry PATH.
- Keep worker scratch under its own ignored `local/`. Main-gate review and cleanup material, external
  runs and disposable saves belong in distinct assigned operator `local/runs/` directories outside Git.
  Preserve shared installations, local configuration and reusable caches. Transfer idle instances and
  record what can be released. On Windows, main-gate runs a checked standalone `.ps1` in PowerShell 7
  for [scoped cleanup](docs/operations/github-project-governance.md#worktree-selection-and-retirement)
  after acceptance and merge. Ref deletion needs separate authorization.

## Scale and Resource Planning

Only [bulk or materially expanded processing](docs/operations/bounded-inspection-and-review.md#plan-before-scaling)
needs scale planning. Honor actual limits, input custody and exclusive resource ownership throughout.

## Evidence and Provenance

Use **Confirmed** for directly supported findings, **Inferred** for evidence-backed interpretations,
**Unknown** for unverified claims. Cite applicable input identity, pinned source, symbol/address, tool,
command, fixture and result. Static structure does not prove natural reach, timing or presentation.
Use [evidence conflict resolution](docs/operations/github-project-governance.md#resolve-evidence-conflicts-before-product-choices)
and Phase 2's [runbook](docs/operations/phase2-lane-runbook.md) for research. H3 exceptions must
reach the status/exit contract. Apply ADRs 0003, 0014 and 0016 before new runtime research.

## Baseline and Private Boundary

Use the tracked USA ROM identity and pinned ShiningForceCentral/SF2DISASM revision. Verify registered
inputs via [local setup](docs/operations/local-private-inputs.md) before reporting missing inputs.
Keep canonical inputs read-only. Never commit, upload or expose private paths, ROMs, patches, saves,
extracted media, traces, generated exports or local binaries. Public fixtures contain minimal
redistributable facts. Require compatible licensing and provenance for public assets and dependencies.
Do not claim clean-room development after inspecting disassembly.

## Verification Rules

Prove the changed behavior once at the closest relevant boundary. Reuse valid results across rebases.
Preserve completed failures and rerun only failing or invalidated cases. Record limits honestly.

- Docs use direct scope, links and command checks. No runtime suite for prose.
- [Remake](remake/docs/development-and-verification.md#scope) uses small engine behavior tests.
  Run affected readers, comparisons or adapters directly. No tests of verification tools, legacy
  test-count targets or blanket suites. [RNG policy](remake/docs/development-and-verification.md#rng-in-acceptance)
  applies. Reuse an owned live instance. Observe state, input, projection and errors. No gameplay
  or research screenshots. Only dedicated UI demo review may retain necessary private local stills.
- Use locked uv. On a clean commit run `uv run --locked sf2 verify plan --base origin/main --head HEAD`.
  Follow the [planner](remake/docs/development-and-verification.md#repository-planner) and ADR 0012.
  Research uses `uv run --locked sf2 verify` plus its affected evidence. Reserve full runs for actual
  full-profile invalidation, explicit milestone requirements or a user request. Resolve unclassified
  paths. Never weaken checks to get a pass.

## Change Discipline

Follow [source size rules](docs/operations/bounded-inspection-and-review.md#source-size-and-responsibility)
under 1,000 handwritten lines. Extract touched responsibilities from oversized sources without net growth.
Keep legacy `scripts/*.ps1` frozen. Use `src/sf2tool/` for maintained tooling and the
[schema owner](schemas/README.md) for new schemas. Maintain bilingual design L0–L2 and English-only
L3 per [language policy](docs/design/documentation-roadmap.md#authoring-language-policy). Game i18n is separate.

## Definition of Done

Update against accepted main. Stage only owned paths, inspect the diff and private boundary, push a
clean commit and freeze a Draft PR. Link the outcome, decisive checks, CI and limits once for
[independent review](docs/operations/bounded-inspection-and-review.md#handoff-contract).
