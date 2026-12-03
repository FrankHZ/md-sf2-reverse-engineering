# ADR 0018: Task Model Routing After the Astra Trial

- Status: **Accepted**; trial closed, task-based routing adopted
- Proposal date: 2026-09-05
- Decision date: 2026-09-06
- Routing update: 2026-11-20
- Scope: task model routing and handoffs after the bounded trial

## Context

The project has completed a bounded Astra migration trial across main-gate, remake implementation,
research, and a tooling investigation. The user authorized formal closeout and ordinary Astra work
for main-gate, godot-architect, and research. Model choice continues to preserve independent
integration, evidence boundaries, and proportional verification.

A role is a continuing responsibility; a lane identifies an area of work. An execution task hosts one
coherent Issue outcome, including its corrections, rather than all future work for a role. A slice is
one bounded change, normally one PR; a subagent is a temporary bounded worker. Main-gate retains
cross-Issue planning and independent integration; Issues and repository owners hold the durable state.

## Current Routing

| Responsibility | Default model / reasoning |
| --- | --- |
| Main-gate | `gpt-6.2-astra` / `high` |
| User-authorized dispatcher: preliminary investigation, Issue preparation and complete initial dispatch | `gpt-6.2-sol` / `xhigh` |
| Bounded design, implementation, research, documentation and audit workers | `gpt-6.2-sol` / `high` |
| Large redesign or cross-layer architectural refactoring | `gpt-6.2-astra` / `high` |

Select the model at dispatch from the actual engineering responsibility. Work that substantially
changes ownership, interfaces or a mechanism across layers starts with Astra; it need not first
fail on Sol. An audit that only inspects existing architecture, or bounded implementation against
an accepted design, retains the Sol default. An explicit user selection takes precedence.

The dispatcher follows the [mainline stub and mechanism Issue division](../operations/github-project-governance.md#mainline-stubs-and-the-dispatcher).
Its persistent goal includes necessary mechanism-ticket creation and complete, investigated worker
assignments. After execution starts, it does not add requirements or coach implementation; it routes
only an unresolved delivery blocker or a frozen reviewable delivery to main-gate. Completion/required-CI
intake follows governance, without intermediate progress forwarding. Main-gate follows the same
stable-dispatch boundary and retains independent acceptance and merge authority.

If a running Sol slice grows into substantial redesign or architectural refactoring, continue the
same task with Astra at a safe boundary. Preserve its checkout, code, decisions, completed checks
and failures; do not restart the investigation. Judge the choice by total engineering and review
time, not model-call cost alone. A model change does not expand the approved scope.

For other work, escalate a worker to `gpt-6.2-astra` / `high` for a specific reasoning problem the worker
could not resolve. Give main-gate the unresolved question, relevant evidence and approaches
already tried. Report a missing input, unaccepted dependency or permission limit as a blocker to
its owner. Use the evidence already available to justify escalation.

For an unresolved instruction-restriction interpretation without an actual tool/approval rejection,
the user-selected reassessment model is `gpt-6-astra` / `high`, in the same task. Follow the
[operations recovery boundary](../operations/github-project-governance.md#recovery), preserving
applicable constraints and the current result. This exception does not change the ordinary worker
default or the engineering-reasoning escalation above.

At dispatch, use the preferred model and reasoning level only when the callable tool and human
authorization permit that selection. If the tool requires an explicit human model choice and none
was supplied, omit the model override and use the user's configured application default. Repository
defaults are routing preferences, not permission to bypass tool constraints. An unavailable override
or unobservable host setting alone does not block an otherwise authorized dispatch. Record the
requested setting, actual setting when observable, and any selection limit in the existing handoff;
do not claim that a prompt asking for a model proves which model ran.
Apply an escalation through a supported continuation of the same task. Preserve the checkout,
commits, completed checks and failures. Repeat a check or acquisition only when its evidence needs
renewing under the existing verification rules. Confirm the requested setting with tool or host
evidence when available, and report any selection or verification limit in the handoff.

The project-specific Terra reverse-engineering role and model fallback are retired. Bounded research
subtasks follow the worker default above. The accountable owner may execute a slice directly.
Where older ADR 0004 or Phase 2 wording prescribes a model or mandatory worker, this routing controls.
ADR 0004's evidence, Worker Acceptance Checklist, handoff, and independent acceptance requirements
remain binding for Phase 2 work. Main-gate-authored changes also require independent review before integration.

## Task Lifecycle and Recovery

The user-authorized Issue-based workflow replaces the former manual creation of replacement role
sessions. Main-gate may create an execution task for an authorized, scoped Issue under
[GitHub Project Governance](../operations/github-project-governance.md#task-lifecycle), which owns
dispatch, recovery, worktree selection and retirement. This does not authorize arbitrary new work,
bulk archival or cleanup. Model defaults above are independent of task lifetime.

Keep same-outcome implementation and review corrections in the same task. Recover a failed task with
the compact current-state anchor required by `AGENTS.md`, after its old writer has stopped. Require a
read-only Git/ownership check before mutation. New work starts from accepted `main`; recovery preserves
the existing candidate and results instead of discarding them or replaying completed instructions.

After compaction or a progress-report interruption, reconcile the latest instruction with live Git,
completed command results, and owned process state before resuming. The current-state anchor
supersedes replayed history. Use read-only checks to distinguish completed, pending, and superseded
work; do not execute an operation again to discover whether it already finished. A completed status
report does not pause or replace an unfinished slice. Repeated old instructions and a same-tree merge
commit do not invalidate completed gates. Preserve failures and use the existing dependency-based
verification rules for actual new changes.

### Closed Smoke Experiment

The requested startup/rename smoke is complete. Ordinary Issue dispatch does not require another
startup/rename experiment. A future task-management smoke requires a new explicit
user request. For that smoke, create one read-only Astra task, record the returned task identity and
requested model/reasoning, wait for its bounded acknowledgement, rename
that same identity, and read back the title. Treat queued creation as pending, not successful startup.
Verify model selection from tool or host configuration evidence when available; an agent's claim
about its own model is not proof. Leave the test task idle and report any unavailable verification.
Smoke creation alone does not replace a product owner, resume development, or authorize old-task cleanup.

## Evaluation and Outcome

Use existing PRs, corrections, and task handoffs to judge evidence completeness, scope mistakes,
review severity and rework, unnecessary clarification, and repeated or overly broad verification.
Elapsed time and account usage are optional operational impressions, not per-role cost measurements.
Under ADR 0013, add no telemetry, benchmark harness, copied prompts, usage ledger, or extra test runs.
API token prices do not establish Codex account quota consumption or project cost savings.

At the 2026-09-06 trial closeout, the accepted work supported Astra as the main-gate,
godot-architect, and research default. This is the trial's historical outcome, superseded for new
tasks by Current Routing above:

| Evaluated responsibility | Accepted evidence and limit |
| --- | --- |
| Main-gate and remake implementation | [Map 19 royal exit](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/305), [controlled palace first visit](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/306), and [royal return](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/308) reached independent acceptance within their declared ownership and evidence boundaries. Corrections and unavailable checks remain in the owning PR records. |
| Research | [Original warp-record facing](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/309) and [warp-facing source guard](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/311) support adopting Astra for complete research slices. Source, fixture and regression checks passed independent acceptance without promoting source structure to natural runtime behavior. |
| Bounded investigation | [BizHawk debug bridge](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/310) exercised a separately requested Astra task and retained unsuccessful experiments and runtime limitations. It supports the existing investigator default but did not migrate the old investigator task. |

Design-doc remained on Sol at trial closeout because this trial did not exercise that role. Terra
retained its bounded reverse-engineering role. Existing accepted work and frozen tasks remained
valid; the trial decision did not require recreating tasks, repeating completed slices, or adding a
benchmark program.

The user also observed old instructions being replayed after compaction and had to request a reminder.
Current-state anchors and explicit continuation instructions allowed work to proceed, but this trial
does not establish that the underlying context-replay problem is fixed. The resumption rule above
remains an operating requirement.

The bridge investigation also exposed a main-gate scope error: its follow-up expanded into a large
legacy regression queue that did not use the bridge. The user had to redirect the gate. Main-gate
must reconcile broad planner selections with the actual change before launching an expensive queue,
keep direct experiment evidence distinct from surrounding regression results, and record any
explicitly authorized acceptance exception without changing the planner or relabeling unexecuted
checks. The [bridge owner](../operations/bizhawk-debug-bridge.md#bounded-merge-acceptance-for-pr-310)
retains that PR's failed full-suite discovery, separate corrections, and 47 paused H3 commands.
Those commands remain **NOT RUN**; trial closeout does not resume them or generalize that exception.

This is a small project-local acceptance sample with no matched Sol comparison, per-role cost
measurement, or design-doc trial. It does not establish general Astra superiority or quota savings.
Future routing changes use a concrete observed need and independent review. If a role regresses,
correct the affected slice and reconsider its model without automatically undoing accepted code or
evidence.

Verification remains governed by ADR 0012: normal public core and affected gates, retained failure
history, targeted retries, and no full-suite rerun solely for a new model or task. Role migration alone
does not resume game development; a separate user instruction does. This trial changes no product scope, original-game claim,
private-input rule, runtime launch budget, or H4 acceptance requirement. The trial closeout did not
start a new product slice or authorize worktree/ref cleanup.

## References

- [GPT-6.1 Sol](https://developers.openai.com/api/docs/models/gpt-6.1-sol), accessed 2026-10-01, informed the earlier Sol selection.
- [Codex Sol and Luna selection guidance](https://learn.chatgpt.com/docs/whats-new#choose-gpt-6-sol-and-luna),
  accessed 2026-09-22: recommends Sol Medium for everyday coding and Luna High for focused,
  repeatable tasks, subject to plan, client and workspace availability.
- [GPT-6 Sol](https://developers.openai.com/api/docs/models/gpt-6-sol) and
  [GPT-6 Luna](https://developers.openai.com/api/docs/models/gpt-6-luna), accessed 2026-09-22:
  describe their intended workloads; API prices do not measure this project's Codex account usage.
- [OpenAI Astra guidance](https://developers.openai.com/api/docs/guides/latest-model), accessed
  2026-09-05: instruction sensitivity, clarification, delegation, and proportional testing motivate
  explicit task boundaries; this is guidance, not project benchmark evidence.
- [OpenAI reasoning-effort guidance](https://developers.openai.com/api/docs/guides/reasoning#reasoning-effort),
  accessed 2026-09-19: Medium balances ordinary workloads, High targets difficult reasoning, and
  XHigh needs a benefit that justifies its additional cost. This informs task selection, not a
  measured Codex quota multiplier or a new project benchmark requirement.
- [ADR 0012: Partitioned verification](./0012-dependency-aware-partitioned-verification.md).
- [ADR 0013: Agent workflow without a benchmark program](./0013-token-efficient-agent-research-workflow.md).
- [Phase 2 lane runbook](../operations/phase2-lane-runbook.md).
