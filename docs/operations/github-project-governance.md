# GitHub Project Governance

This guide governs goal tracking, Issue dispatch and independent integration.

## Authority Boundary

Tracked repository documents and exact Git objects remain the durable source of truth for mission,
evidence, accepted behavior, and working rules, per `AGENTS.md` and the
[root README](../../README.md). The GitHub Project and Issues hold **coordination state only**:
what work exists, who owns it, its status, dependencies, and blockers. They never define original
evidence, accepted behavior, or engine semantics, and they are never evidence for a claim about the
original game.

| Information | Owning surface |
| --- | --- |
| What work exists, who owns it, status, dependencies, blockers | GitHub Issues and Project |
| Implementation diff, review, CI, merge result | Pull requests and exact Git objects |
| Original-game facts, contracts, architecture, decisions, reproduction | Tracked documents and executable contracts |
| Accepted behavior and Unknowns | Tracked documents and executable contracts |
| Transient discussion | Issue and PR comments; durable conclusions move to the owning document |

Issues and the Project are not evidence, and evidence documents do not schedule people. A repository
document must not be edited just to sync a task status; a Project status never validates an
original-game claim. This coordination-location rule supersedes older instructions
that require scheduling or session handoffs to live in tracked documents. It does not supersede
Git/worktree ownership, private-input protections, verification scope or independent acceptance.
Accepted capability matrices and coverage denominators remain technical knowledge, not task queues.

## Project

The private [Goals view](https://github.com/users/FrankHZ/projects/1/views/1) shows open
parent Issues with `Work Type = Epic`. It displays the title and status. Add a goal when it
becomes a project commitment and change its status when the goal itself changes:

| Status | When to use it |
| --- | --- |
| `Backlog` | Queued, paused, or waiting for playtest or another dependency. Record a material dependency on the Issue. |
| `In Progress` | The goal is a current focus. |
| `Done` | The goal's acceptance owner has accepted the outcome. Setting Done closes the Issue and removes it from the open Goals view. |

Child Issues carry scope, dependencies and blockers. Their linked PRs carry delivery and review.
Keep automatic sub-issue addition off and let executors work from Issues. No per-slice board
updates or extra fields are required. [All items](https://github.com/users/FrankHZ/projects/1/views/6)
retains the existing cards for lookup. Canceled or superseded goals keep their Issue close reason.

## Work Items

### Epic / Milestone

A milestone or epic parent records the target, linked evidence owners, and the explicit acceptance
boundary. Completing child slices does not by itself complete the milestone acceptance; only the
named acceptance owner closes it. Prefer the existing accepted targets, e.g. the ADR 0009/0010
Map 3–Battle 01 milestone; do not renumber the historical phases.

### Product Constraint Workflow

State the user outcome or decision, what stays unchanged and the smallest check that could
disprove the result. Use the existing Issue or owner. Routine work needs no effort, time,
token or disk estimates, cost reports or standalone plan.

Reuse the current agreement. Resolve risky migrations, conflicting contracts or irreversible
actions before touching that boundary. Estimate resources only for [large or materially
expanded processing](bounded-inspection-and-review.md#plan-before-scaling). Honor actual limits
and exclusive ownership. Expand verification when a dependency, failure or claim warrants it.

#### Defensive Code

During design and implementation, place validation at the boundary that owns the input or state.
Before adding a fallback, retry, compatibility branch or repeated check, identify the credible
failure, the guarantee already supplied by callers or types, and the observable failure behavior.
Reuse an existing error path when it covers that failure. Validate again when data can change or
crosses a new trust boundary. Keep external-input validation, supported old data, resource cleanup
and safe storage publication grounded in their accepted contracts.

If the proposed branch only compensates for an internal invariant violation, fix its owner or
surface the failure with useful context. Default values and catch-and-continue require an accepted
degraded behavior. Retries require a recoverable cause, a bound and safe repeated execution.
Review these choices in the existing diff and explanation, with detail proportional to the risk.
When simplifying existing defenses, trace callers and supported inputs before removing a check.

#### Audit and Design Assignments

Dispatch the decision to support, the evidence owner, constraints and the stopping condition.
The executor selects sources, competing explanations, representative legal states and the
smallest observation that distinguishes them. Reading a caller, consumer or adjacent contract
is within scope when it can change the answer. Declared write ownership still applies.

For an audit, report the trigger, consequence, evidence and remaining uncertainty. A bounded
search with no finding can close the question. For design, select and justify a workable
option within accepted product constraints, including the behavior by which it can be judged.
A recommendation for a product change stays a proposal until accepted. The executor can finish
either assignment without waiting for approval of intermediate investigative choices.

A chat review can deliver its answer directly. A durable project finding belongs in its tracked
owner through the usual reviewed change. Issue creation, implementation, runtime acquisition and
publication follow their existing authority and evidence rules. Ask for a product decision when
the available evidence leaves a material tradeoff outside the assignment.

#### Resolve Evidence Conflicts Before Product Choices

When a contract and observed behavior disagree, the executor and main-gate first locate the
assumption's evidence and scope. Trace the relevant initialization, final entry, caller and later
writers/readers of the value. Reuse pinned source, fixtures and retained observations appropriate
to that boundary; a reset helper's output alone cannot establish the value at gameplay entry.

- An implementation omission or incorrect factual contract within the authorized original-behavior
  scope is a correction. Fix its owning consumer and current contract together, record the evidence
  and superseded assumption, and verify actual behavior through the affected normal entry point.
  Preserve historical failures and supported-data compatibility; independent review owns acceptance.
- An explicit, accepted remake deviation retains its design authority. Evidence about the original
  informs any proposed change to that decision; it does not revoke the user's choice.
- Conflicting or insufficient evidence goes to main-gate with the smallest unresolved boundary and
  a focused way to resolve it. Apply the existing runtime-admission and resource rules.

Use the existing Issue and owning documents. A correction above needs no renewed user approval
merely because it changes accepted prose or a test expectation. Ask the user when an unresolved
product tradeoff changes the intended outcome, accepted fidelity, compatibility commitment or
explicit budget. Main-gate checks this classification before integration and before escalating.

### Issue Labels

Use labels for work classification and affected ownership. Apply them when opening or triaging an
Issue, and revise them when its agreed deliverable changes. Do not use `enhancement` as a default
for every task. For an executable Issue, select one primary work type:

| Label | Use for |
| --- | --- |
| `bug` | Incorrect or missing accepted behavior, including a reported defect still awaiting reproduction. State the evidence boundary in the Issue. |
| `enhancement` | A new player capability or an intentional extension of accepted behavior. |
| `maintenance` | Engineering upkeep, refactoring, retirement, reproducibility or operational improvements. |
| `documentation` | Writing, correcting or reorganizing documentation and navigation as the deliverable. |
| `research` | A bounded investigation or original-behavior evidence needed to answer a question. |
| `design` | A product/interaction decision or demo to approve before implementation. Change the type when the Issue advances to an agreed implementation deliverable. |

`epic` marks a long-lived coordinating parent, separately from work type. A mixed parent may omit a
primary type; its executable children carry their own types. It does not replace the Project's
existing `Work Type = Epic` field or automatically add cards to the Project.

Usually add one or two relevant area labels: `area:ui`, `area:gameplay`, `area:persistence`,
`area:media`, `area:tooling`, or `area:localization`. Use the directly affected owner, not every
transitive consumer. A cross-project parent may omit areas. The existing `duplicate`, `invalid`,
`question`, `wontfix`, `help wanted` and `good first issue` labels remain dispositions or assistance
markers; they are not substitutes for work type or an Issue's close reason.

Keep priority in the existing Issue priority statement and scheduling state in the Project/Issue
workflow. Do not create parallel priority, worker/model, dispatch-phase or review-status label sets.
A documentation edit accompanying a bug fix does not make that Issue `documentation`; a bilingual
page does not automatically need `area:localization` unless language maintenance is the task.
Backfill active Issues during triage; do not mass-relabel closed history. Inspect and preserve
unrelated existing labels when updating a classification.
### Issue Anatomy

One Issue covers one useful outcome. Link its parent and closest owner. Describe the trigger,
expected behavior and acceptance. Mention dependencies and exclusions where relevant. Add
paths and checks on assignment. Avoid repeating a template in the Issue, dispatch and PR.

#### Design-Driven Remake Issues

Link the [feature](../../remake/docs/capability-status.md#campaign-feature-trace),
[design](../design/documentation-roadmap.md) and applicable evidence. Compare relevant
variants of a rule and keep original behavior distinct from intended remake changes.
Reuse settled decisions. Resolve material design gaps before dependent implementation.

Use the [acceptance owner](../../remake/docs/development-and-verification.md#minimum-sufficient-feature-acceptance).
For timing or presentation, choose a short controlled start and a cue or input that distinguishes
the intended result from the reported failure. Full chapters and new tools need a specific reason.

### Task Lifecycle

Main-gate coordinates authorized work and serializes integration. Each outcome has one
executor through corrections. Main-gate-authored changes require another independent reviewer.

#### Mainline Stubs and the Dispatcher

Main-gate handles intake directly. A chapter stub under [#1818](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1818)
names the ordinary entry, intended return, predecessor and open questions. It permits scoped
preflight when assigned. Resolve dependencies before implementation. Search open and closed
Issues first. Link shared engine work under [#1369](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1369)
and the original special families under [#1370](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1370).

#### Dispatch and Execution

1. Check authorization, base, competing owners, [checkout](#worker-chat-placement) and
   [model](../decisions/0018-astra-role-routing-trial.md#current-routing). Assign one executable
   Issue per new sidebar chat. Give the outcome, paths, dependencies, checks, resource handoff,
   stopping point, human reporting authorization and designated main-gate.
2. Record the accountable branch and PR on the Issue. Keep the actual creation receipt,
   chat/host IDs, destination, private paths and any live instance in the local handoff.
   Queued creation is pending. Locate an uncertain creation before retrying.
3. Verify ownership before writing. Resolve routine details and same-scope retries locally.
   Coordinate conflicting files, public contract changes and scarce resources. Report blockers
   with the smallest needed decision.
4. Update against accepted main, inspect staged paths and private boundaries, then
   [freeze a Draft PR](bounded-inspection-and-review.md#handoff-contract). Use `Fixes` for
   complete outcomes and `Refs` for partial progress. Keep original failures.

#### Completion Intake

The user authorizes assigned workers to report readiness, failure, blockers or needed decisions
to the designated main-gate. Include that authorization and destination in dispatch. Send one
concise report with PR/head, decisive result, limits and writer/process state. Keep progress local.

Main-gate advances independent work or ends its turn. Avoid polling and monitoring automations.
A user request, concrete failure signal or resumption after a missed report justifies a targeted
snapshot. Delivery alone does not prove the client wakes an idle coordinator.

Review the exact candidate and record the decision, decisive check and limits once on the PR.
Consolidate findings for the same executor. On acceptance and authorization merge, update the
Issue, [clean released outputs](#worktree-selection-and-retirement) and continue eligible work.

#### Recovery

Reconcile live Git, current assignment, processes and completed commands before resuming.
Distinguish a mistaken restriction from a tool rejection or missing authority. Resolve the
former in place. Respect actual restrictions across tools, models and checkouts.
When replacement is necessary, stop the old writer first. Transfer the same Issue, candidate,
open failures, resources and next action once. Preserve completed results across compaction
and recovery. A coordinator change requires explicit assignment.

### Worktree Selection and Retirement

Keep **four to five checkouts total**, including main, maintenance and any pinned or detached
worktrees. Count every volume with `git worktree list` before dispatch. Reassign a clean,
merged slot whose writer has stopped. Transfer any retained idle instance explicitly. Start
from accepted `origin/main` on a new topic. Worktree names do not reserve roles.

At capacity, queue until a slot is free. An additional checkout requires a named concurrent
dependency or a reproduction that cannot share an existing slot, an owner and a retirement
condition. Check for a released slot again before creating it. Respect operator approval
for retirement. Never count a clean status as proof that ignored data is disposable.

Dispatch names the [output destination](local-private-inputs.md#single-volume-local-layout)
and cleanup owner. Use the assigned checkout's `local/` for worker scratch and the operator's
`local/runs/<owner>/<run>/` outside Git for main-gate review and cleanup scripts/receipts.
Keep both out of the integration checkout's `local/`.

After acceptance and merge, main-gate clears only released task outputs, including task-specific
caches, temporary files and [external runs](#external-run-ownership-and-cleanup). On reuse, keep
`local/private-inputs.ps1`, other configuration, `.venv`, reusable uv/NuGet caches, `local/tmp/`
and `local/tmp/dotnet/` themselves. Preserve retained, unrelated or unidentified contents.
Never wipe `local/`. Record durable findings in tracked owners. Verify published inputs work
without staging before retiring a staging path.

Main-gate keeps the cleanup script outside all targets. On Windows, use a standalone
`.ps1` in PowerShell 7. Never run recursive cleanup inline from chat. Preview the exact
resolved target list, reject path escapes, links and nested repositories, and confirm ownership,
release and absence of consumers. Run the checked script and verify each target is gone.
Protect player data, shared roots, selected inputs, private media and active evidence.
Resolve tool rejections within the applicable permission boundary.

For separately authorized retirement, check ignored data and uncommitted work, linked consumers,
active processes, accepted squash head and [cutover](local-private-inputs.md#cut-over-a-local-selection)
before Git worktree removal. Ref deletion needs separate authorization.

### External Run Ownership and Cleanup

The configured operator `local/runs/` is a shared parent with exclusive task namespaces, not a common
scratch pool. Dispatch names the absolute task root, writer, allowed purpose and main-gate as
cleanup owner. The worker may create separate child run directories within that assignment without
another approval. Reusing a journey's disposable saves is explicit; do not overwrite earlier evidence
or another writer's outputs. Main-gate review, dispatch and cleanup material follows the same lifetime.

1. Before a run, select output, save, log and TEMP/TMP paths in the assigned namespace and identify
   consumers. Account for [checkout-local .NET temporary files](../../remake/docs/development-and-verification.md#locked-net-workflow)
   separately. Respect assigned limits and keep private paths in local handoffs.
2. At handoff, list all owned run directories, including failed attempts. For each, report processes
   stopped and released after acceptance, or the named remaining consumer/reproduction and release
   condition. Do not self-clean evidence needed by independent review. A task or process finishing
   alone does not mean its material has been accepted.
3. On acceptance and merge, main-gate preserves durable findings, reproduction instructions, failures
   and limitations in the tracked owner/PR. Verify any publication no longer consumes task scratch.
   Then clean both checkout scratch and released external runs as part of the same closeout, without
   asking the user again. Include main-gate review/dispatch intermediates; successful cleanup receipts
   are not permanent evidence archives. A completed dispatch note can be discarded once its task/Issue
   handoff contains the needed information and no active consumer still reads the note.
4. Before deletion, use an explicit resolved target list beneath the configured runs root; reject the
   root itself, path escapes, reparse points and nested repositories. Verify acceptance, ownership and
   current consumers, including any live process commands and maintained configuration references.
   Age, an Issue number, a clean Git tree or absence of a process alone is insufficient. Missing
   ownership/release evidence means retain that directory and resolve its specific owner, not stop
   cleanup of independently cleared targets.
5. Main-gate runs the checked cleanup script, verifies targets are absent, and removes empty task
   parents only after confirming they contain nothing else. Keep one small current batch receipt
   outside the deletion targets, recording targets, result and retained exceptions. Retire an older
   receipt/script when its result is recorded in the accepted handoff and it has no remaining consumer;
   do not make an ever-growing chain of cleanup directories.

For a retained directory, record the consumer and next release event in the existing handoff and
revisit it when that event occurs. Explicit long-term diagnostic/reproduction retention belongs under
the operator's `local/retained/<owner>/<case>/`, separate from disposable `runs/`. Move it only after
checking consumers and updating maintained path references; do not change raw evidence. Pending
acceptance and currently running tasks stay in their assigned run namespaces. Retention requires a
named custodian, reason and release condition, not an automatic archive of every completed run.
An open parent epic does not retain every accepted child's runs.
Player/manual-play namespaces, registered fixtures, current publications and source material require
their own owner's release; never infer it from a nearby implementation PR. Transferring a run to
another task requires explicit consumer/write ownership transfer before the old owner releases it.

### Worker Chat Placement

Launch from the assigned checkout when supported. Otherwise use an explicit working directory
for every command. Check `git rev-parse --show-toplevel --absolute-git-dir --git-common-dir`
and the branch/status against the handoff. A linked checkout can write files yet lack permission
to update the separate index or shared refs. Check the execution chat's actual roots, approval mode
and network access. Neither a parent setting nor a change of cwd guarantees approval.

Run ordinary Git operations separately from unrelated setup. On a denial identify the failed
operation and path, then use the client's supported approval route for that specific need.
Preserve the candidate. Avoid test locks, changes to global permissions or blind retries.

### Migration and Backfill

Migrate coordination state into Issues when a lane owner confirms it; do not mass-import history.
Completed PRs may be summarized by linked references, not duplicated as cards. Unknowns stay in
their owning documents; only Unknowns that gate a current slice become Issues. A PR that documents
or re-runs a completed slice is history, not an open task. Accepted main remains the baseline for
new work regardless of import order.

### Maintenance

When an owning document changes a conclusion, update the affected open Issues the same way the
document update is reviewed, rather than leaving a stale queue. When a slice is superseded or
blocked, the Issue (not a side channel) records it with the named blocker. Update the goal on the Project when its priority as a current focus or its acceptance changes.
