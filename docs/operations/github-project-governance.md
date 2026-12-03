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

Before choosing tools or splitting work, name the product, research or operational decision the
result will support. A request to verify fidelity does not by itself authorize a general comparison
platform or complete-trajectory acquisition. Apply this workflow through the existing Issue,
dispatch and independent review; a small change needs only a short paragraph, not a separate plan.

Cost control serves sound software design and total engineering time, including implementation,
review, debugging, rework and maintenance. Do not minimize one model call or local task at the expense
of those outcomes. Estimates are reassessment signals, not acceptance targets or reasons to omit
necessary design. Reuse the current agreement until scope, risk or complexity materially changes;
do not add routine cost ledgers, repeated budget reports or generic benchmarks. Measure performance
for a concrete credible regression, preferably using information from necessary checks or consumers.

1. **Constrain the outcome.** Main-gate records the decision or user-visible behavior, minimum
   sufficient evidence, non-goals and Unknowns that can remain without blocking that decision.
   Link the accepted contract rather than inventing a broader completeness target. Research may
   deliver a bounded finding; it need not manufacture a gameplay change to justify its value.
2. **Choose and budget the method.** Prefer existing evidence, small actual-engine behavior tests
   and focused observations appropriate to the claim. Explain why a simpler method is insufficient
   before adding acquisition or verification infrastructure. Budget implementation, execution,
   storage, review, debugging, integration and maintenance together, including supporting work.
   For costly or uncertain expansion, estimate cumulative effort and name reassessment triggers;
   distinguish revisable estimates from explicit user budgets and physical resource limits.
   Splitting slices or replacing a task does not erase prior work or reset actual limits. Use the existing
   [scale-planning owner](./bounded-inspection-and-review.md#plan-before-scaling) for estimates.
3. **Prove a materially expanded method.** For costly acquisition or a new verification method,
   use a representative pilot of its difficult boundary and diagnostic behavior. Ordinary local
   checks and small caller corrections need no separate pilot ceremony. Check whether the output
   changes the intended decision, diagnoses failures and can
   be rerun affordably after an implementation change. Main-gate records a continue, narrow,
   replace or stop decision before expanding; a successful happy path alone is insufficient.
4. **Reassess cumulative value.** At slice review, compare the product/research result with total
   effort and new interfaces, state owners, protocols and maintenance obligations. Smaller files,
   more passing checks or more captured data do not establish reduced complexity or useful progress.
   A material estimate change prompts routine engineering reassessment, including extra work that
   prevents rework; it does not automatically stop sound design or require user approval. Stop the
   affected expansion for an explicit budget/resource limit, an unplanned cross-system platform, or
   repeated verification repair without useful progress. Replan rather than justify sunk cost.
5. **Close the bounded outcome.** Report delivered behavior/findings, remaining uncertainty and
   supporting-system cost separately. Main-gate chooses and explains the smallest sufficient next
   step within authorization; it does not delegate routine engineering decisions back to the user.
   A change to the user's requested outcome, accepted fidelity or explicit budget needs the user's
   decision. Retain failures and required evidence: narrower scope cannot turn missing evidence into
   PASS or silently weaken a contract. Deferred work is explicit and is not an automatic future queue.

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

Every executable Issue carries, in its body:

```text
Goal
Product constraint (decision, minimum evidence, non-goals; estimates/limits and replan triggers where relevant)
Accepted base / Context
Owned paths and shared-path needs
Acceptance criteria and commands
Dependencies
Relevant owners (design, English evidence and configuration tables, implementation, ADRs)
Known failures / Unknowns affecting this slice
Out of scope
Stopping condition
```

Sections may be brief but must stay explicit; `gh issue view <n>` should be sufficient to start a
slice once Git, worktree, and ownership state are checked. Keep the private-boundary and
evidence-label rules of `AGENTS.md` applying verbatim to issue bodies and comments: no private
inputs, absolute private paths, generated artifacts, or redistribution rights; state reproduction
commands and fixture identity instead of pasted dumps.

#### Design-Driven Remake Issues

Start with the affected [design owners](../design/documentation-roadmap.md). Use the relevant levels
from L0 vision, L1 overall gameplay, L2 system design and L3 mechanism or behavior specification.
Name the specific behavior or decision needed, then link the English original-game evidence and applicable
configuration tables. Use those links to define the remake implementation boundary and proportional
acceptance. Independent review follows the same chain from design through evidence and data to
implemented behavior. Reuse accepted links for bounded fixes or translations. Add design work only
where a missing or conflicting decision materially affects the slice, and resolve it before
dispatching the dependent implementation.

For playtest feedback, link the affected [feature row](../../remake/docs/capability-status.md#campaign-feature-trace),
the reported or reproduced evidence and the owning mechanism design section in the Issue.
Identify other callers or variants of the same mechanism and group them in one reviewable
outcome where they share a decision. The executor updates or completes the owning mechanism
section as part of that outcome. A small, clear correction can use the existing section and Issue.
When a design decision is missing or conflicts with another owner, resolve it before dispatching
dependent implementation. Keep original source and observed behavior distinct from the intended
remake change. Independent review follows the links from feedback to feature, evidence and design.
Check the changed behavior and include a representative variant when it helps distinguish the rule.
Reuse accepted evidence or static inspection where they answer the question. A focused runtime
check is needed when the claim depends on an observation the existing evidence cannot supply.

Before setting a chapter slice's implementation boundary, compare the affected designs and source
inventory with the [four roles the runtime will select](../../remake/docs/content/asset-pipeline-workflow.md#tracked-metadata-and-private-records).
In the chapter owner, trace the in-scope ordinary and optional callers through their maps, setups,
story conditions, programs and callbacks. For an encounter, check the actual roster's AI, effects,
spells, items, equipment, spawn/reset and outcomes, including saves where affected. Follow the
referenced resources and Chinese catalog to their consumers. Mark existing support, limited
bindings, new mechanisms and Unknowns. Check binding with the actual reader and, where admission
alone cannot resolve a branch, the relevant production session before committing native time.
If a mechanism gap changes the slice materially, bring main-gate the remaining dependencies and
proposed stopping point together so it can update the Issue or link a separately scoped dependency.

For example, a church-promotion Issue starts with [the class and promotion design](../design/synthesis/themes/progression-and-economy.md#definitions-current-class-and-promotion).
It checks the [English church evidence](../design/contracts/party/service-interactions.md#church-source-boundary)
and [class and promotion tables](../design/contracts/party/ally-definition-data.md#class-and-promotion-definition-topology).
The [playable HERO boundary](../../remake/docs/application/church-promotion-design.md#playable-hero-and-reproduction)
gives the current implementation and acceptance reference. A slice for that rite can exercise
ordinary selection, class change and Continue while placing further destinations in their own scope.

For a player-facing remake change, put a link to the affected [campaign feature row](../../remake/docs/capability-status.md#campaign-feature-trace) or battle row and its detailed owner in the Issue. Name the player action, affected chapter/map/setup and expected result or return. A chapter extension includes newly reachable optional interactions even when their engine rule stays the same. During review, compare the published callers or placements with the owner's inventory and distinguish ordinary input from static or controlled evidence. Update the affected row or linked owner in the implementation PR where its claim changes. Link a remaining actionable gap to its existing Issue, or open one for a distinct outcome. Group equivalent variants in the owner; the linked Issues track work and dependencies.

When a remake Issue changes a resource, its selection or its consumer, link the affected
[asset family or command](../../remake/docs/content/asset-inventory.md#resource-families-and-owners).
Update that row or its detailed owner with the prepared version, matching role selection, caller
and bounded verification. For a package change, use the existing producers and retained inputs
to prepare the smallest reproducible successor from the current four-role selection. Compare the
permitted changes and check that the rest of the world, catalogs and media carry forward,
including previously accepted conditional setups, services and optional callers. Record static
completeness, actual reader/session results, native observations and selection status as distinct
acceptance boundaries. Main-gate owns formal selection.

For a chapter change that affects a flag writer, reader, lifetime or acceptance, link the relevant [campaign flag row](../../remake/docs/content/campaign-flags.md) in the feature Issue and update that row or its linked evidence owner in the same PR. Review the changed branch and its entry, retry or save boundary through the existing feature review.

When a newly reachable player state relies on a changed or separately admitted consumer, name its next ordinary use and the visible result or return required for acceptance. For example, after a new weapon can be bought and equipped, check its first use in a supported encounter. Compare the newly reachable class/weapon pairs with the encounter artwork; one live route can exercise a shared implementation. If a missing binding stops ordinary play, fix and verify it or link the blocker and keep that route marked blocked.

After a story or battle handoff, exercise the first affected ordinary input after control returns.
Where a changed flag or transition can select a different response, check the distinguishing action
at the relevant boundary. This may be a Talk, Search or service in the same visit, a first move on
return, or an exit and reentry. Check follower, actor alias and animation waits where they can
change that result. Choose representative cases with a causal link to the change.

For covered prerequisites such as leveling or traversal, use a compatible predecessor or a
[legal controlled start](../../remake/docs/verification/debug-port.md#preparing-a-progression-start)
and exercise the changed behavior through ordinary input. Exploration and battle may use separate
authored initial parties, flags, resources and positions; neither requires a real save or inherited
state from the previous chapter. Label that preparation. Use a short transition check when the
transition itself changes. Require a product Save/cold Continue only for an explicitly affected
persistence or startup contract, not as a default chapter gate. The
[feature acceptance owner](../../remake/docs/development-and-verification.md#minimum-sufficient-feature-acceptance)
controls verification scope over older chapter recipes.

Where similar inputs can preserve or transfer player control, check the cases that distinguish those outcomes. For example, an event tile that returns immediately should preserve a held direction; a scene that takes control should consume it. For a timing claim, observe the named transition (such as step completion to the next step) with a short input sequence. Reuse existing evidence for unchanged behavior. Record a newly requested feel or timing target as a product decision and retain the scope of earlier observations.

Select presentation observations for changed bindings or plausible player-visible failures.
Choose a discriminating case for the affected music, palette, layer, viewport, or displayed text
and control codes. Reuse applicable evidence for unchanged variants. Before a native route,
check that the observer parses and can resolve its start inputs. Verify the actual input mapping,
normalization of numbers decoded from JSON and control ownership for the selected entry, menu or
field. Give distinct scenarios such as an initial visit and a cold continuation their own compact
receipts. Preserve failures. At the run budget or after repeated observer failures, consolidate
the known issues and the smallest remaining observation before spending another native slot.

### Task Lifecycle

Main-gate plans, dispatches, independently reviews, integrates and tracks work. Within the user's
authorized scope, it may create a fresh execution task for each bounded, executable Issue without
requiring the user to create that task manually. An epic supplies a target; dispatch its scoped child Issues rather than assign an
unbounded epic to a permanent role session. No task may select unrelated Backlog work for itself.

Roles and lanes describe responsibilities, not permanent conversations. One execution task owns one
coherent Issue outcome through implementation and review corrections. A new independent outcome gets
a fresh task; a test rerun, correction, PR update or compaction does not. Main-gate can be longer-lived,
but its planning and acceptance state must be recoverable from Issues, PRs and repository owners.
Main-gate-authored changes still require another independent reviewer.

For a newly dispatched Issue, prefer a new independent worker chat over an in-thread subagent
or a continuing role chat. Reuse an available isolated checkout after its previous writer has stopped
and post-merge cleanup has completed; a fresh chat does not require a fresh worktree or installation.
Keep corrections for the same outcome with its executor. Use an in-thread subagent for a bounded
supporting task when authorized, not as an unannounced substitute for the accountable worker chat.
Existing assigned executors may finish their current slices without migration solely for this rule.
Choose a supported completion-reporting route at dispatch. A child-to-ancestor chat-tool rejection
must be reported through the supported agent channel; do not retry it or treat a queued agent message
as proof that an idle main-gate was resumed. Apply the completion-intake limitation below.

#### Mainline Stubs and the Dispatcher

Main-gate defines the campaign sequence and creates chapter stubs under
[#1818](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1818). A stub names the
ordinary entry, intended playable return, predecessor, source owners and unresolved dependencies.
It authorizes bounded preflight when dispatched, not implementation, resource acquisition or
opening the next frontier. Refine it into an executable scope before assigning a writer.

The user-authorized dispatcher owns preliminary investigation, Issue preparation and the complete
initial dispatch. Its standing goal includes necessary mechanism child Issues and ready-to-execute
work, not continuous supervision of an active executor. It may collect completion events and track
required CI to route a frozen PR; this does not authorize implementation coaching or progress queries.
Main-gate retains independent PR review, acceptance, merge,
publication, cleanup and material scope/resource decisions. The dispatcher does not review its
own preparations as accepted contracts or bypass missing required checks.

Before opening a mechanism Issue, search existing open and closed work and inspect the accepted
consumer. Describe one missing behavior, its original evidence or accepted design, next ordinary
consumer, dependencies, non-goals and minimum sufficient acceptance. General engine extensions
belong under [#1369](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1369); the original
six special-mechanic families remain under
[#1370](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1370). Cross-link the dependent
chapter Issue instead of creating a second implementation ticket there. Reuse accepted mechanisms;
an Epic or speculative future need does not authorize a broad platform or all deferred capabilities.

The dispatcher may create and dispatch bounded mechanism children within the approved campaign
outcome without another human confirmation. Main-gate and the dispatcher settle each ticket's
player outcome, included and excluded behavior, dependencies and minimum acceptance before handing
it to a worker. Group a coherent behavior rather than making one ticket per opcode, assertion or
run. Workers choose implementation details within that agreement; they do not expand the outcome,
add a defensive verification matrix or redefine completion. Declare owned paths and the isolated
checkout. Shared writer conflicts, changed product contracts or changed acceptance boundaries
return to main-gate. Parallelize genuinely
independent mechanisms and content preflight; serialize shared paths and consume accepted main.
Keep same-outcome corrections with their executor. A new independent outcome gets its own worker.

Before the worker starts, settle one complete Issue packet: outcome and non-goals, known inputs and
dependencies, owned paths and shared owners, minimum acceptance, routine correction authority and
the delivery boundary. If an unresolved question determines implementation or acceptance, finish
that investigation first or assign an explicitly investigation-only task. Do not start implementation
with a partial packet and send the remaining requirements as they are discovered.

Once execution starts, both main-gate and dispatcher leave the agreed packet stable. Do not send
additional acceptance cases, budgets, path restrictions, implementation suggestions or status prompts
mid-slice. Record nonblocking ideas for review or the next ticket. The executor owns local choices
and same-outcome corrections. On an executor-reported blocker, main-gate resolves any scope decision
and sends one consolidated answer through the designated route; do not separately coach from two
chats. A new user requirement, an actual shared-writer conflict or a credible safety/data-loss risk
may require an interruption. Identify that reason, preserve completed work and replace the affected
packet once before resuming; ordinary planning incompleteness is not an emergency.

Routine execution is delegated with the ticket. Workers may reuse or obtain the small exact locked
dependencies needed for its checks, correct task-local paths, fixtures, accounting and callers, and
rerun the affected check without a fresh approval for each package, file or attempt. The dispatcher
resolves nonconflicting path handoffs within the agreed outcome. Agent estimates for per-command
seconds, receipt sizes or attempt counts are planning aids, not independent stop/approval gates;
adjust them together within practical host capacity and report material actual use at handoff.
Explicit user limits, canonical-input protection, shared-installation ownership and existing
bounded process cleanup still apply. Escalate a material resource risk, a shared-path conflict or
an outcome change. Preserve completed failures, but do not manufacture repeated permissions or
new verification tooling merely to satisfy an agent-created micro-budget. After repeated caller
failures, consolidate and repair the local method before the next focused check; do not replay the
whole chapter to rediscover the same boundary.

Workers report frozen delivery or a blocker they cannot resolve within the agreed authority to the
named dispatcher, with the human reporting authorization and destination in the dispatch. Routine
failed attempts stay with the executor until correction or delivery. The dispatcher sends main-gate
only (1) a PR/delivery blocker needing a decision, with evidence and the proposed resolution, or
(2) a frozen delivery ready for independent review, with its exact head, scope and decisive checks.
Required CI pending at review readiness is stated once; its terminal result may complete that handoff.
Do not forward preliminary findings, individual passing checks, intermediate CI states or repeated
unchanged reports. Urgent safety or data-loss risks may go directly to main-gate.
Use completion events, compact cursor-based waits
and proportionate CI checks; do not repeatedly read full chats, poll unchanged state, repeat gates
or forward routine progress. Main-gate remains event-driven rather than a second monitoring loop.
Record current Issue/worker/PR dependencies in existing handoffs, not another tracking framework.

#### Dispatch and Execution

Before dispatch, main-gate or its authorized dispatcher checks the Issue's [product constraint](#product-constraint-workflow),
scope, dependencies, authorization and competing owners. Apply the [model routing](../decisions/0018-astra-role-routing-trial.md#current-routing)
and select an available isolated worktree under [the environment rules below](#worktree-selection-and-retirement).
Create the task with the Issue number and outcome in its title. The initial message names the Issue,
selected checkout, accepted base, local ownership constraints, stopping condition, main-gate
identity and the designated intake task/thread and host IDs. Intake is the dispatcher when enabled,
otherwise main-gate; urgent safety/data-loss risks may go directly to main-gate. Include the human authorization source for reporting, not only an
orchestrator's request to reply. Link stable rules and relevant results. The core instruction is:

> Work on #NNN following the current lane runbook and repository rules; stop at the declared
> stopping condition. On a frozen, reviewable delivery or a blocker outside your delegated authority, send
> one concise report to the designated intake <dispatcher or main-gate thread ID, host ID> using the user's reporting authorization
> <source chat/message>. Include the Issue/PR, exact head, decisive result, material limits and
> writer/process state; link the detailed handoff. Keep ordinary progress in your own chat.
> Main-gate will not remain in a wait loop. Do not merge your own delivery.

For continuation after a blocked or completed slice, send one consolidated objective, any changed
ownership or base, remaining failures and stopping condition. Link the existing handoff. This is
not permission to add instructions while an executor is already implementing the agreed slice.

Record the returned task identity in the Issue's current handoff. Queued creation is pending, not a
running executor; report execution started only after the task's read-only ownership check confirms it.
This distinction does not require main-gate to wait for an acknowledgement.
If the creation result is uncertain, locate the existing task before retrying so one Issue does not
gain two writers. Fresh tasks normally start without a fork of the old controller or role history.

The executor:

1. Reads the Issue, its parent/dependencies, and the linked necessary owners.
2. Performs the read-only Git/worktree/ownership check required by `AGENTS.md`, checking other
    active Issues and PRs as well. Confirm the assignment, selected checkout and ownership before writing.
3. Resolves engineering details within the assigned scope and runs the selected checks. Reports
   concrete blockers, shared-path conflicts or material environment handoffs as they arise. Record
   blockers on the Issue with the evidence, what was tried and the decision or dependency needed.
4. Delivers a committed, pushed Draft PR at the declared handoff. Use `Fixes #NNN` when merge
   satisfies the whole Issue. Otherwise use `Refs #NNN` and keep the unmet criteria open.

An explicitly investigation-only assignment may instead deliver its agreed frozen findings and
decision packet; it does not need a PR merely to satisfy this implementation handoff format.

At completion, freeze the Draft PR and record the Issue/PR handoff. The final answer identifies
the Issue and PR, exact head, decisive checks and CI, completed failures, material limits and
stopped writer/process state. Send a concise notification linking that handoff to the designated
intake (dispatcher when enabled, otherwise main-gate). Report an unresolved blocker, ownership
conflict or needed decision when it arises; correct routine failures locally and include them in the
delivery. Do not send periodic progress or repeat an unchanged report.

Include every owned external run directory, including failed attempts, and mark it released after
acceptance or retained for a named consumer with a release condition. Report no external outputs
when none were created. This compact handoff list also covers main-gate's own review/dispatch runs
under the [external-run lifecycle](#external-run-ownership-and-cleanup).

The user's project instruction authorizes assigned workers to make these reports. Its source is
the human request in main-gate chat `01a0bb6b-fe8f-7541-aa9f-3340a18f5bb7` on 2026-11-26:
“修改一下agents.md和对应指令，优先你不等待由worker汇报”. Dispatch carries that source and the
actual destination/host. A repository statement or another agent's request alone is not proof of
human authorization: follow the messaging tool's requirements and consult the referenced human
message when needed. Do not broaden this permission to unrelated chats, ordinary progress or
external recipients. If messaging is unavailable or rejected, retain the frozen handoff and report
the delivery limitation in the worker's final answer; do not bypass the rejection or repeatedly retry.

For Antigravity Desktop audits and user-selected documentation execution, use the short
[collaboration guide](antigravity-collaboration.md). Audit access alone does not grant worktree write ownership; an explicit dispatch defines the execution boundary.

#### Completion Intake

Development/debug dispatches name the compatible controlled start or, when needed, save predecessor, alongside
the configured content and acceptance boundary. Use the [debug development entry](../../remake/docs/verification/debug-port.md#development-default),
silent and in the background by default; use `--foreground` for visual/input review and enable
audio explicitly only when listening or device behavior is needed. Background launch uses
isolated launch settings so passive gameplay can run without focus; it does not change player preferences.
Do not route routine checks through the opening/title/Witch. Those flows require an explicitly
selected entry scenario. These defaults apply to development verification, not human play or
ordinary product startup. Keep each run's writable saves and logs in its isolated disposable directory outside Git, as required by the save store.

Main-gate owns dependency order, shared resource ownership and independent acceptance. The default
is worker-initiated reporting, not a continuously active coordinating turn. This replaces routine
renewal of bounded waits; an authorized end-to-end batch does not itself require a wait loop.

1. Retain the Issue, actual task and host IDs, reporting destination and next action in the existing
   handoff. Queued creation remains pending; resolve ambiguous creation before retrying it.
2. After dispatch, advance independent useful work if available, then end the turn with the task
   pending. Do not call `wait_threads`, sleep/retry, repeatedly read chats or poll GitHub solely to
   keep main-gate alive until a worker finishes. Do not substitute an automation or monitor service.
3. On a readiness or attention report, read only the relevant handoff and evidence. Route blockers
   to their owner and same-outcome corrections to the same executor. Independently review the exact
   PR head against scope and acceptance. When authorized and accepted, merge, update tracking and
   dispatch the next eligible slice; then apply the same no-wait default.
4. A user-requested status check, an explicit current request to wait, or concrete evidence of a
   failed/stalled task permits a targeted compact snapshot or bounded wait. Use known task IDs and
   the latest cursor where supported. Silence alone is not evidence of failure and a timeout does
   not justify repeatedly renewing the wait. On manual resumption, one compact snapshot can recover
   a missed report; do not reread full histories or require the user to reconfirm accepted work.

Message delivery and automatic resumption of an idle main-gate are separate capabilities. Confirm
both during the next ordinary worker delivery before claiming unattended continuation works in this
client. Until observed, keep the limitation explicit; do not create a separate smoke task, polling
fallback or promise a guaranteed wake-up. A worker that crashes may never send a report; recover
when a failure event, targeted status request or resumed coordination reveals it.

Record the independent decision, decisive check and material limit in a short PR review or comment
that identifies the reviewed head. The PR holds the review record.

#### Recovery

When a worker reports an instruction-based restriction, first distinguish its interpretation from
an actual tool/approval rejection or confirmed permission limit. Check the current user authorization,
task outcome and applicable constraints. For an unresolved interpretation with no actual rejection,
continue the same task with `gpt-6-astra` / `high` for reassessment under those constraints. This is
the user-selected routing exception in [ADR 0018](../decisions/0018-astra-role-routing-trial.md#current-routing).
Keep the checkout, candidate, completed checks and failures; record the model change and reason on
the Issue. Do not open a replacement task, repeat completed suites or substitute a different product
outcome merely to make progress. Resume the authorized work only when the reassessment establishes
that it is permitted. If the constraint is confirmed or remains unresolved, retain the blocker and
report the unmet outcome. Model changes must not bypass a tool/approval rejection, permission limit
or applicable prohibition. Missing inputs and engineering failures keep their existing recovery paths.

If an execution task cannot continue, main-gate first confirms its writer and active commands have
stopped and accounts for any retained idle instance, then creates one replacement for the same Issue
within the original authorization. The Issue
handoff names the old and new task identities and one compact current-state anchor: selected checkout, excluded paths, owned files, base, branch,
candidate commit, dirt/process/gate state, preserved failures and Unknowns, and stopping condition.
Keep private checkout and input locations in the local handoff. Preserve the candidate and local
results; recovery is not a new slice or a reset of runtime budgets.

Require a read-only state check before mutation. The current assignment and anchor supersede stale
or replayed instructions from old history. Reconcile them with live Git and completed commands;
preserve failing node IDs and process completion rather than rerunning a completed suite to discover
its state. Do not replace the accountable executor with an unannounced in-thread subagent. A change
of main-gate itself needs an explicit coordinator assignment and exclusive integration ownership.

This unit-of-work policy follows the official
[Codex best practices](https://learn.chatgpt.com/guides/best-practices#organize-long-running-chats):
keep the same task for the same problem, without a fixed duration or compaction-count limit.

### Worktree Selection and Retirement

Task lifetime and environment lifetime are separate. Prefer an available existing isolated worktree
for the next Issue after the previous topic is accepted/merged, tracked state is clean, its owned
processes are settled and exclusive ownership is transferred. Start the new topic from accepted
`origin/main` after the previous slice's post-merge cleanup.
Record any retained idle Godot/debug instance and transfer its control to the new executor rather
than restarting it solely because the task changed, including during recovery.
A new task alone does not justify a new SDK, Godot installation, cache or worktree.
Load the retained worktree's ignored shared installation selections under the
[local input/tool owner](./local-private-inputs.md). JDK, H1, .NET and Godot installations are shared;
BizHawk executes its registered installation under serial ownership with explicit local
configuration/save/movie paths; follow the local-input owner for executable-base exceptions. Keep
source/build checkouts and Python/NuGet caches owned by one worktree during its use.

Choose output destinations before execution using the
[directory responsibilities](local-private-inputs.md#single-volume-local-layout). Worker scratch
belongs in the assigned isolated checkout's `local/`. Main-gate review and cleanup scripts/receipts
belong under the configured operator root's `local/runs/<owner>/<run>/`, outside Git. Do not write
either category into the integration checkout's `local/`. Dispatches name the selected destination
and cleanup owner; no new manifest or inventory system is required.

Treat an execution checkout's top-level ignored `local/` as disposable. During review it can hold
scratch, failed runs and handoffs. Before merge, put durable findings and reproduction commands in their Git
owners and record the acceptance result on the PR. Keep canonical private inputs, player saves and
any package needed by a current consumer under their operator-owned roots outside all worktrees.
For a delivery that uses local material, make the producing scratch unavailable and exercise the
affected entry point with the published inputs. A changed build recipe also needs a clean build.

After every accepted merge, main-gate removes the slice's `local/` before handing the checkout on,
including on a reused worktree. Check the exact checkout path and that writers and consumers have
finished. If the clean check fails, repair the dependency and rerun that check before deleting.
Use [fresh setup](./local-private-inputs.md#fresh-worktree-setup) for the next slice. Discard raw
runs, caches and old handoffs together. Recollect historical observations if needed. This requires
neither a file inventory nor an archive. That automatic scope is the assigned checkout's scratch,
not the whole operator `local/` tree.

External disposable runs follow [the ownership and cleanup procedure below](#external-run-ownership-and-cleanup).
Being outside Git is not a retention reason. Preserve player data, registered fixtures, shared inputs,
current publications and designated media projects under their own policies. Never recursively clear
the operator root or move an entire scratch tree there as a substitute for cleanup.

Main-gate creates the cleanup script for the authorized scope, or reuses a suitable existing one.
It checks resolved targets and consumers, runs the script directly if execution is permitted,
and verifies its exit result and the target directories. Script preparation and execution are
main-gate responsibilities, not a default handoff to the user.
Do not hand the script back to the user merely because an earlier command was rejected; report a
blocker only if the current execution is actually blocked. This does not authorize bypassing a
rejection by rewriting the command or switching tools.

Keep the integration checkout and a small pool of reusable environments on the configured
project volume. The Windows operator target is three or four linked worktrees, including the
operator-owned maintenance checkout when it is used for manual play. The remaining slots serve
active development, independent review or a named reproduction. Reassign an idle slot before adding
one. Retain an extra environment only while a concrete consumer or concurrent ownership requires it.

For storage consolidation, inventory registered worktrees and other Git roots, then check tracked
and untracked state, ignored operator data, task ownership and processes. For squash merges,
verify that the accepted PR includes the checkout's tip. Check current consumers of shared
publications and external disposable namespaces, including configuration outside the code repo.
A clean Git status only describes tracked and visible untracked state. Keep protected saves,
independent repositories, source media and still-selected package dependencies outside every
retirement target. Exclude the canonical checkout's ignored `private-media/` from checkout
cleanup. Shared-root cleanup skips reparse points and must verify resolved targets. Retiring the
`shared/media` junction removes only the entry. A decision to delete its entity is separate.
[Media layout](local-private-inputs.md#single-volume-local-layout)

Base retirement on the dependencies of supported Debug and Release builds,
ordinary launch and required material preparation. Keep historical outcomes in their owning
documents or accepted Git and PR records. A path recorded by a past run alone does not keep its
scratch, intermediate package or runner active. Update maintained recipes before removing their
inputs. Use the [local cutover checks](local-private-inputs.md#cut-over-a-local-selection) before
retiring any moved selection.

For an accepted idle checkout selected for retirement, resolve uncommitted work and nested Git
ownership, then use Git's worktree removal command. The operator authorizes this removal after
the same checks. Keep reusable checkouts that still have a consumer.

### External Run Ownership and Cleanup

The configured operator `local/runs/` is a shared parent with exclusive task namespaces, not a common
scratch pool. Dispatch names the absolute task root, writer, allowed purpose/budget and main-gate as
cleanup owner. The worker may create separate child run directories within that assignment without
another approval. Reusing a journey's disposable saves is explicit; do not overwrite earlier evidence
or another writer's outputs. Main-gate review, dispatch and cleanup material follows the same lifetime.

1. Before a run, select explicit output/save/log/TEMP paths and identify its consumer. Stay within
   the assigned namespace and budget. Keep private paths only in local handoffs, not public Issues.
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

Select the execution worktree before calling the task-creation tool. Chat project membership and
execution ownership are separate: a worker chat may belong to the main repository's saved project
while all task commands and writes use the assigned isolated worktree. Registering each worktree as
a separate saved project is optional; an app permanent worktree also supports reuse.

The dispatch must name the absolute worktree path, topic branch, accepted base and owned paths.
The worker's first commands explicitly target that worktree and verify its Git root, branch, status
and ownership before any mutation. Every later command must also specify that execution directory
or use an equivalent explicit repository/path argument; never rely on the chat's initial directory.
Resolve edits, builds, imports, caches and scratch from the assigned worktree, with only the existing
configured shared-input/tool and external-run exceptions. Project membership grants no write
ownership in the integration checkout or another lane. If a tool cannot target the assigned worktree,
report that concrete limitation before using it; do not silently switch checkout or create another
environment. New isolation still follows ADR 0006's concurrency or concrete reproduction requirement.

After the Issue's own acceptance and merge, its execution task is eligible for archival. Main-gate
may use the app's archive tool when the user has authorized that retirement or a policy covering it;
eligibility alone is not permission to archive every old role task or delete its environment. Check
that its handoff is recorded, no writer remains and required local material has a verified retention
location before archiving. Declined or superseded work retains its close reason and unfinished state.

The app distinguishes [managed and permanent worktrees](https://learn.chatgpt.com/docs/environments/git-worktrees#codex-managed-and-permanent-worktrees).
Archiving a managed task can trigger worktree cleanup; permanent worktrees are not automatically
removed by task archival. If a current consumer still depends on the checkout, leave the task idle
and record the specific active dependency. Ref deletion requires separate authorization.

When retiring old role sessions, first reconcile their active work and retained results with Issues.
Do not revive completed slices, copy entire chat histories, or reset a runtime budget during migration.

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
