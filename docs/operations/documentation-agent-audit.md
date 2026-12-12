# Documentation and Agent Instruction Audit

## Which decisions can a fresh checkout support?

[Audit #2857](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2857) under
[#1881](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1881) · accepted
`d1a32b4daa3c4c6d2ca44c962cd87d59013a7da6`, tree `e286f753b15f4d073501e9763460dde20932537e`.
Line references and measurements below belong to that tree. The integration check at
`7adf9560` covers the three changed design pages separately. [The earlier audit](#scope-and-evidence)
retains its own baseline, anchors and findings.

**Decision.** Keep scoped verification, independent review and immutable selection. They caught
real distinctions in the sampled deliveries. Fix the launch instructions first. An operator
following them can write to the host profile or accept observations from a different build or
content set. Before the next Wiki update, repair the source link that stops rendering. Before
retiring a production input, require a demonstrated successor or an explicit custodian.

**High rigor** applies because verification, publication and cleanup share inputs across worktrees.
The question is whether a reader can choose, prove, recover and release the right result. This is
an audit of accepted work. It changes no operating rule, product behavior, selection, model
default or release authorization. **Confirmed** denotes inspected text, code, Git objects,
recorded observations attributed to their owners, or direct read-only results below.
**Inferred** identifies consequences without a reproduced incident. **Unknown** marks a limit.
P1 concerns host state or acceptance of the wrong target, P2 a blocked or misleading delivery
decision, and P3 coordination friction. No destructive incident was established.

### What was checked and where authority stops

| Reader decision | Current authority and coverage | Counterexample or limit |
| --- | --- | --- |
| Where to start | Root README and supplied AGENTS, [resume](agent-resume.md), [English](../README.md) and [Chinese](../README.zh-CN.md) indexes, remake entry, all operations paths and [19 ADR dispositions](../decisions/README.md). Deep checks focused on identity, dispatch, verification, publication and retirement. | ADR 0018 lines 21–73 gives an explicit user choice precedence, including this assignment. ADR 0004 retains evidence checklist item 23. Its old role name creates no worker requirement. |
| What the original establishes | [Source coverage](../research/source-coverage.md) lines 37–79, story ledger, Phase 2 runbook lines 10–14 and 53–85, ADRs 0003/0014/0016 and the retained Map3 milestone. | Index checks returned 1,627 records, 103 H2 and 96 H3 fixtures and 3,111 address bindings. Upstream and H1 listing checks were false. Static ending coverage cannot extend observed original play. No H3 or replay request follows from an Unknown. |
| Which decision belongs in design | [Roadmap](../design/documentation-roadmap.md) lines 16–41 and 184–229, both design maps, tactical and engine themes, chapter and encounter samples. Contract check passed for 68 registered documents and 204 fixture references. | The check iterates its registry (`design_contracts.py:662–695`). The separate continuous milestone scenario is outside those 68. A passing index cannot validate a remake decision or translation. |
| What to implement and verify | [Governance](github-project-governance.md) lines 209–291, [architecture](../../remake/docs/architecture.md), ADR 0019 M5, [verification](../../remake/docs/development-and-verification.md) lines 50–105, 170–264 and 321–353, CLI, harness, planner and Actions. | M5 retired the reference runtime and old projects. Keep controlled comparison inputs, completed failures and the UI-only still-image exception. A controlled start may isolate a changed action. It cannot prove cold startup or continuous travel. |
| What to keep | [Input custody](local-private-inputs.md) lines 280–345 and 378–445, [publication](../../remake/docs/application/campaign-ending-publication.md), media selection, projection and Windows packager, governance lines 528–647. | Ordinary standalone player storage is deliberate. A new checkout, a moved candidate, a rollback pair, a retained compatibility reader and a real player profile each have different consumers. A clean Git tree releases none of them. |

**Navigation census.** `git ls-tree -rl HEAD -- docs remake/docs` gives 718 blobs, 20,768,647
bytes. Of 715 Markdown files there, 265 are research, 232 design, 20 decisions, 10 operations,
two indexes and 186 remake docs. The other three are Wiki mapping, role selection and media
projection. Across all 726 tracked Markdown files, a line scan found 19,873 local inline link
occurrences. Following Markdown targets from README and AGENTS reached 723 pages. The PR template
has its own entry mechanism. `remake/docs/evidence/{birdman-target-priority,controlled-start-display-audit}.md`
were outside that graph. Neither fact establishes a broken current procedure.

To repeat on the audited tree, enumerate `git ls-files '*.md'`, skip fenced blocks, collect
`\]\(([^)\s]+)\)`, omit scheme/colon and network targets, URL-decode, split at the fragment,
resolve from each source directory and traverse local Markdown edges. Check fragments against
headings and explicit IDs, then inspect candidates manually. This screen excludes reference-style,
dynamic and remote links. Examples for local repair when those owners change include the deleted
`OpeningSaveTests.cs` at `pacalon-first-visit.md:93` (retirement `47578fdb`) and the old budget
fragment at `hostile-spells-design.md:876` (see `detox-ranks-design.md:347`). Neither justifies
restoring a test. Renderer-specific failures are assessed separately below.

### What actually passed from dispatch to cleanup

**Confirmed.** For each row compare the Issue, merged diff, PR decision and Actions jobs for the
final PR head. The run IDs point to PR events. Scope passed in every row. Listed jobs passed,
the remaining jobs skipped. E = engine-unit, A = adapter-build, R = research-public,
P = private-admission-build. No private observation is inferred from a build.

| Decision and PR | PR head → accepted commit | Actions run and jobs | Decisive evidence and retained limits |
| --- | --- | --- | --- |
| Late Yeel #2809 → [#2816](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2816) | `30601eed` → `dded9605` | [48685191803](https://github.com/FrankHZ/md-sf2-reverse-engineering/actions/runs/48685191803) E A R | Independent relocated reader passed 11/11 with the producing path absent. Final correction was documentation. Cleanup released nine roots and kept the candidate for #2818. |
| Field return #2542 → [#2835](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2835) | `e1b59bf7` → `316c4289` | [48800273817](https://github.com/FrankHZ/md-sf2-reverse-engineering/actions/runs/48800273817) E A P | [Source and decision](../../remake/docs/application/field-angel-wing.md) lines 56–68 and 109–138 separate unknown original MP debit from remake payment. Review checked walking, boarded and refused destinations and next movement. The PR records resolved-target cleanup. |
| Opening staging #2841 → [#2842](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2842) | `bf2dceda` → `d279c7d7` | [48885124307](https://github.com/FrankHZ/md-sf2-reverse-engineering/actions/runs/48885124307) E A R | Reviewer corrected the role-root versus opening-subdirectory operand. Relocated 13-member readback passed. Earlier observer failures remain. Seven external runs were cleared while the candidate survived for #2844. |
| Camera audit #2847 → [#2848](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2848) | `d50ee8e4` → `57f5b978` | [48895453768](https://github.com/FrankHZ/md-sf2-reverse-engineering/actions/runs/48895453768) scope only | Two bounded native visits found follower overlap and a logical versus delivered cue mismatch. The camera was retained. Review checked existing draw receipts and binary identity without another native run. |
| Content #2849 → [#2851](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2851) | `875864f7` → `a666d649` | [48898978939](https://github.com/FrankHZ/md-sf2-reverse-engineering/actions/runs/48898978939) E R | The two-instruction inverse restored the full prior world. Held, clear and fallen cases passed independently after relocation. Local adapter evidence exists despite the CI skip. Publication remained separate. |
| Selection #2852 → [#2853](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2853) | `c16043e8` → `711ff05b` | [48901063837](https://github.com/FrankHZ/md-sf2-reverse-engineering/actions/runs/48901063837) R | Both pairs passed production readback with retained JSONs locked. Two controlled Battle31 records per pair recaptured and took their next action. Candidate release became possible. The #2766 reader and records remain required. |
| Native fix #2850 → [#2854](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2854) | `9fe2418f` → `d1a32b4d` | [48904476252](https://github.com/FrankHZ/md-sf2-reverse-engineering/actions/runs/48904476252) E A P | Review matched loaded PID/module to PE, PDB and compiled sources, checked the cue through the first Witch draw and retained both early stops and the ObjectDB warning. The evidence correction matters for W1. |

### W1 · P1 · Isolate the first import as well as the game

**Confirmed. Existing incident #2850, new shared workflow gap.** The [music evidence](../../remake/docs/evidence/ending-castle-music.md)
lines 72–84 records editor settings and game log writes in default AppData during initial import
and a probe. The timestamp check found no save changes in that window. Isolated reruns passed.
This establishes neither player damage nor a general absence of damage. Leave those default
files outside cleanup.

A fresh operator follows `quickstart.md:65–110,159–169` or its Chinese counterpart lines 54–87
and 135. The [Debug build recipe](../../remake/docs/development-and-verification.md#locked-net-workflow)
lines 151–165 launches raw restore, build and editor import. The NuGet/TEMP settings in
`src/sf2tool/dotnet_environment.py:19–60` are a child environment. An earlier Release check
cannot configure the next PowerShell command. The raw examples also lack immediate exit checks
between restore and build. `remake/tools/debug_dev.py:19–42,186–219` sets saves and redirects
stdout/stderr but inherits profile and temporary locations. The direct export example
`verification/debug-port.md:129–138` even chooses LocalApplicationData/Temp for saves, outside
the assigned run. **Inferred** risks include shared cache writes and launching stale output
after a failed build. Actual NuGet writes in those sessions are **Unknown**.

**Owner and check.** Put one controlled process setup before the first SDK/import/probe command
in the verification owner. Link it from both quickstarts, host and direct endpoint examples.
Use the existing cache selections, fresh task-owned profile and TEMP, explicit external run saves
and logs, and stop on each failed native command. Keep manual play and the standalone default
(`PackagedStartup.cs:27–32`) separate. On the next necessary fresh import inspect the child
paths, import errors and output destinations, then the first probe and actual module. Include
binary editor cache in the budget (`battle34-nazca-voyage.md:443–456`). No player cleanup or
routine extra import is needed.

### W2 · P1 · Bind commands to the process and the intended role set

**Confirmed. New acceptance gap.** The [endpoint guide](../../remake/docs/verification/debug-port.md)
lines 32–42 and 141–167 reuses an example port across launches. A second bind can fail with
a warning while the game continues (`remake/game/src/Observation/DebugPortHost.cs:17–30`).
Hello supplies PID, module and export mode at lines 55–57. `debug_client.py:27–36` checks
only protocol version. `debug_title_round_trip.py:37–60` can then issue input to an older v2
listener in a compatible state. A previous read-only hello in another connection does not
identify the new connection. **Inferred** consequence is wrong-instance input or a false pass.
No misdirected run was established.

There is a separate selection risk even with the right binary. The ordinary shell in
`quickstart.md:179–186` sets process variables. After a switch, the implicit Debug path uses
`setdefault` (`debug_dev.py:19–42`). In a path-only replay of the #2853 switch, **eight of twelve**
reader paths still named the rollback gameplay. Inheriting just the old world left one mismatched
path. Explicit selection replaced all twelve in both cases. This is intentional for specialist
overrides such as [voyage preparation](../../remake/docs/application/continuous-voyage-design.md)
lines 53–65. It contradicts an unconditional reading of `asset-pipeline-workflow.md:65,135–142`.
A Windows export can follow the tracked selection while an implicit Debug session reads older
inputs. Reader admission of an arbitrary mixture remains **Unknown**.

**Owner and check.** In the Debug guide and verification callers require a fresh owned port,
check bind errors, and compare hello on the operating connection with the owned native PID,
start/build record, module and export mode before input. A PID or MVID alone cannot prove HEAD.
Use explicit `--selection` for a selected-content claim and compare effective reader paths.
Name intentional overrides separately. Existing good examples include
[inspection identity](godot-live-inspection.md#identify-and-preserve-the-target) and #2854.
Verify an identity mismatch stops before input using an owned disposable start when next needed,
and replay the path-only comparison below. Preserve the opt-in candidate path.

### W3 · P2 · Make the selected publication reproducible on the assigned volume

**Confirmed. New prerequisite, existing successful acceptance #2853.** The
[publication recipe](../../remake/docs/application/campaign-ending-publication.md) lines 82–100
requires a task immediately under checkout `local/`. Lines 265–273 unconditionally call
`os.link` for every published member and require `samefile`. Both selected gameplay and catalog
directories resolved to a different device from this audit checkout. A hard-link view cannot
span those volumes. No link was attempted. The 660,524,548-byte union alone is about 630 MiB
against 650 MiB including builds and scratch (lines 34–52). Copying it would also violate the
identity assertion. The [pipeline](../../remake/docs/content/asset-pipeline-workflow.md) lines
39–44 and 127–148 limits immutable file reuse to the canonical entity. A scratch alias has the
same contents as the published file, so any in-place write would affect both. No such write
was observed.

**Owner and check.** Publication and dispatch should select an eligible same-volume lane or
reserve an explicitly read-only same-volume view with the custodian and state the exception,
consumer and release point. Prefer passing the two canonical paths directly where supported.
Preflight the resolved device before allocation. On a foreign volume stop before materialization
and replan, without a silent copy. On an eligible publication repeat the inverse delta, unchanged
members, protected identities, both readers, staged cases and rollback. A missing unreleased
candidate must still fail (`campaign-ending-publication.md:231–236,345–375`).

### W4 · P2 · Keep recovery open beyond the last proved checkpoint

**Confirmed. Known residual from closed #2484, with later dependencies.** The Issue closed as
completed, while its [pilot PR](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2497)
and [recovery owner](../../remake/docs/content/asset-pipeline-workflow.md#campaign-recovery-and-reconstruction)
lines 181–206, 217–248 and 376–402 leave retail-to-Atlas, early catalog custody and downstream
fresh composition open. The proof starts at retained Atlas. Its 168 gameplay members exclude
13 entry members. The proposed sequence ends at Fairy Woods/post-voyage catalog and the earlier
opening. `git log --oneline 9e78a7a5..d1a32b4d -- remake/docs/content/metadata/selection.json`
shows subsequent switches. A complete restore now also needs the staged opening and the
gameplay/catalog predecessors through late Search and Peter. For example,
`campaign-field-search.md:456–474` uses `c086ec1c` and
`ending-castle-finale.md:46–69` uses `cbe920af`. Neither consumes its own successor.

**Inferred** risk arises if a successful cold read or a closed Issue releases the only checkpoint.
**Unknown** whether every current role can be rebuilt from registered sources alone. No outage
or lost source was established. The #2766 controlled records cannot recreate the absent old native
slot (`battle31-pacalon-return.md:110–115`). Keep the compatibility reader with its records.
The previous pair for the assessed publication is `cbe920af`, including matching metadata
(`campaign-ending-publication.md:428–437`). An older chapter's rollback can exclude later saves
(`battle27-tristan-approach.md:407–411`).

**Owner and check.** Main-gate should reconcile #1881's pending list with #2484–2486 and assign
the remaining recovery outcome once. Extend the existing asset workflow backwards from the four
selected roles to the first missing edge or named durable input. Keep unique masters, private Git
pins, approved prepared libraries, predecessors and current rollback under their respective owners.
Before retiring one, budget and rebuild just that edge without the old output, then compare unchanged
bytes, admitted changes, catalog, projection and both resolvers. Recovery of an installed binary or
newer player progress requires its own disposable-copy check under [profile recovery](local-private-inputs.md#player-profiles-fixtures-and-runs).
No bulk regeneration or extra manifest follows.

### W5 · P2 · Select checks by the real consumer

**Confirmed. New omissions in the shared policy, old #2485 fixed.** Workflow lines 36–46
and `src/sf2tool/verification_plan.py:631–638,681–702` call the same
[policy](../../src/sf2tool/verification_engine_paths.py). The Hassan/Fairy Woods examples
select E A R in both. The local merge-base range and direct event range intentionally differ
when the base moves. The shared selector includes deletions and both sides of renames
(lines 221–267). The following differences persist on identical paths.

| Trigger | Direct result at this base | Consequence and smallest correction |
| --- | --- | --- |
| Edit `remake_ending_finale.py` or `remake_yeel_return_content.py` under `src/sf2tool/` | R only. Automatic local plan adds `public-core` and `tooling-python`, returns zero unclassified and rejects explicit engine scope. The registered `remake_ending_content.py` imports the finale at lines 270–273 and selects E A R. | The child writes actual gameplay. In #2851 the test file added E, A was skipped, and normal verification initially failed at missing upstream before pinned checks passed. In #2816 an adapter edit masked the omission. Classify the actual producers and their sibling outputs together under the existing policy. |
| Edit only `docs/README.md` | Zero partitions, but `design_contracts.py:663–672` requires each registered index reference. | Removing a required link can escape scope until unrelated research CI. Route this index to direct `sf2 design-contracts test` in its review instructions or the public check, without a private gate. |
| Edit only `remake/tools/debug_dev.py` or `remake/tools/showcase_starts/slade-join.json` | E A P and live-inspection-build via lines 216–217. No job launches that script or consumes that start as a Debug request. | Check the affected launch or start directly. Remove unrelated builds where no project consumes the file. Keep shared SDK/build inputs conservative. |
| Edit only `src/sf2tool/remake_assets.py` | `verification_plan.py:258–265,726–734` emits bare whole-solution dotnet commands from the repo root alongside focused tooling. | These bypass the controlled launcher and `remake/global.json` working directory. Replace the stale recipe with affected controlled commands after reviewing the asset consumers. Keep genuine research tests. |

**Owner and check.** Verification policy and CLI owners should replay these paths, registered
producer and delivery controls, then compare affected consumer jobs on the actual PR. Explain a
local-only gate decision once. #2842 excluded automatic `public-core` under reviewed scope.
#2497 retained its failed normal result after the missing-upstream diagnosis. Neither precedent
waives evidence for a research change. No tests of the planner or blanket suite are needed.

### W6 · P2 · Restore the accepted-source Wiki render

**Confirmed. Known #2717 checker failure, newly reproduced publication blocker.** Both tactical
themes link to `#main-back-and-movement-reselection` (English line 105, Chinese line 51).
`remake/docs/godot/battle-ui-composition.md:269–273` contains two explicit IDs and the heading
“Main Back”. `zh_translation.py:100–127,142–148` reads headings only.
`sf2 zh-meta test` exited 1 at this fragment. More importantly,
`wiki_preview.py:80–87,107,215–216` uses the same lookup. In-memory rendering of this accepted
source stopped with `missing source anchor` before Wiki checkout or patch processing. The other
eight mapped bodies rendered individually. No claim about the live Wiki was tested.

**Owner and check.** The UI and bilingual design owners can point both links to the real
`#main-back` heading or restore a meaningful matching heading, preserving one old ID for inbound
links. Re-run the existing check and render from the accepted fix. Keep missing-target rejection.
Do not treat a subsequent drift failure as the same problem. `zh-meta list --json` reports 35
indexed mirrors, two source and two mirror changes (design map and UI theme), and 16 glossary
flags. `documentation-roadmap.md:83,131,212` still says 17. Link the inventory instead. Review
only changed meanings under #1468/#2811. The nine Wiki bodies are a subset. Both design maps link
directly to English L3. No Chinese L3 backfill or automatic reanchoring is warranted.

### W7 · P2 · Stop using chapter snapshots to choose a build or commission assets

**Confirmed. New drift in active entry points.** A player is sent to North Cliff as the next
chapter (`README.md:22–28`), the research table stops its remake row at early Battle03
(`docs/research/story-content-coverage.md:62–69`), and `remake/README.md:7–12` and
`windows-local-candidate.md:73–78` say Battle26. Both quickstarts explicitly exclude Battle27
and later (`quickstart.md:40–43`, Chinese line 31). The [Battle27 reader](../../remake/docs/application/battle27-tristan-approach.md#formal-selected-pair)
already consumed that chapter. The [capability owner](../../remake/docs/capability-status.md)
lines 7–29 and 43–51 distinguishes selected content through Battle00 from observed segments.
Continuous late travel is still open in `remaining-campaign-risk-baseline.md:110`. No installed
build is upgraded by changing the selection.

A maintainer encounters a related conflict. `asset-inventory.md:76–85,202` identifies Kiwi and
`hd-v1`, while `asset-production-guide.md:69–80` calls `voyage-v2` current, counts 26 indexed
scenes and excludes FLAME. The tracked projection has 45 battle-scene rows, including Battles
41–44 at lines 2265–2268. `godot/spell-presentation.md:138–142` records controlled FLAME 1
playback and narrower evidence for other ranks. Counting a binding cannot prove playback.
**Inferred** consequences include rejecting a valid report or commissioning already bound work.

**Owner and check.** Route play questions to capability and installed version, and production
questions to selection, projection and the specific consumer. Date or pin older evidence in
place. Use the four-frontier separation in `docs/research/source-coverage.md:72–79`. Walk from
each language to Battle27 and the later limits, then trace one FLAME row. Keep the gap between
a staged role, a new export and a public release under #1825. #2486 is fixed by `a512d984`.
The Peter switch changed only selection in metadata. The offline check validates shape, while
the recorded private projection established equal rows (`remake_media_metadata.py:348–374`).

### W8 · P2 · Explain when a save is eligible before enumerating formats

**Confirmed. New bilingual drift after #2487.** The English engine theme lines 170–181 and
its Chinese counterpart line 75 list v2/v4/v5 and describe settled movement. A reader can
misdiagnose a valid v7 record or expect suspension at the bonus terminal.
`remake/src/Sf2.Remake.Application/Runtime/Persistence/BattleSave.cs:17,38,67–78` rejects bonus suspension and captures
changed live layout. `remake/src/Sf2.Remake.Content/Persistence/SaveRecord.cs:14–31` selects v7 for layout words.
The [codec owner](../../remake/docs/application/battle-save-and-continue.md#future-shape-protection-and-binary-rollback)
lines 437–443 distinguishes the New Game bootstrap, regional retirement and v6 field records.
The old Creed examples are explicitly historical.

**Owner and check.** In the bilingual theme and player guide (`player-guide.md:143–155`),
explain which action can resume and the bonus exception. Link format details to the codec owner.
Trace `BattleSaveRegionTests.cs:64` and `BonusBattleJourneyTests.cs:147–148` directly. No migration
or restoration of obsolete tests. In contrast, the [Taros analysis](../design/synthesis/analyses/battle-design-analysis-pilot.md)
lines 84–154 organizes support choices around the equipped attacker, with assumptions beside
the tactical advice. A reference table serves lookup. The gameplay explanation needs the
consequence of a choice. Apply #2811 by reader question, without imposing one article template.

### W9 · P2 · Separate research setup from read-only planning

**Confirmed. New entry failure.** Following `README.md:186–194` with only an explicit ROM path
does not configure the toolchain. `toolchain.py:130–137,201–202,237–259` resolves shared tools
before verifying that argument and initializes the writable upstream, without registering
the argument for the next command. `cli.py:263–271,369–370,1456–1491` chooses a new default
for normal verification. Conversely, even a planner invocation can fail before dispatch when a
configured shared root exists but lacks the registered ROM. Building the parser with an empty
temporary root raised `FileNotFoundError`. Both the unconfigured fallback and the valid registered
configuration parsed the plan. `private_inputs.py:85–114` explains this asymmetry.

**Owner and check.** Link the [fresh setup](local-private-inputs.md#fresh-worktree-setup) before
the research commands, select the same ROM throughout and show the first-use upstream step.
The CLI owner can defer private default resolution to commands that consume it. Check help and
read-only plan in the three configurations, keeping the narrow ROM verifier strict for research.
Do not fetch a research checkout just to review documents.

### W10 · P3 · Make recovery possible without duplicating the review

**Confirmed. New coordination discrepancy.** Governance lines 324–330 and ADR 0018 lines 34–39
assign intake to main-gate, while `development-and-verification.md:323` still calls for a dispatcher.
Governance lines 413–417 and 471–475 expect a recoverable task identity. At inspection #2847 had
no Issue comments, and its body did not identify the execution chat. Its PR #2848 does have
an independent review. A public review can recover the accepted diff but cannot locate a
still-running writer after uncertain creation. **Unknown** whether every local dispatch receipt
is recoverable. The sample does not demonstrate a duplicate writer or missing independent review.

**Owner and check.** Keep one public Issue pointer to the accountable assignment and PR, and the
actual routing IDs and private locations in the existing local handoff. Clarify that split and
remove the stale second dispatcher from the verification owner. On the next ordinary resumption
verify that the coordinator can find the existing task and head without redispatch, then read
the decision on the PR. Keep the [freeze checks](bounded-inspection-and-review.md#handoff-contract)
and consolidate corrections. Do not copy the same gate transcript into Issue, chat and README.

### W11 · P2 · Can the assigned chat finish a Git delivery?

**Confirmed. New dispatch gap.** [Worker placement](github-project-governance.md#worker-chat-placement)
lines 649–664 correctly requires explicit targeting. The receipt and read-only check at lines
392–417 establish who started. In this assignment the initial directory was the integration
checkout. The assigned linked checkout was outside the session's writable roots. Explicitly
targeted reads worked. Creating the task directory failed with access denied. Twice,
`git fetch origin main` failed opening the linked checkout's `FETCH_HEAD` for writing, including
after a reported change to Full access. Scoped elevation succeeded. No automatic review denial
was observed. These failures can interrupt an authorized handoff even with correct Git ownership.

The exposed `create_thread` project-local target accepted a project and environment, with no
per-chat sandbox, reviewer or existing checkout path field. The assignment text could identify
the lane. It could not set those controls. The [protected-path rules](https://learn.chatgpt.com/docs/agent-approvals-security#protected-paths-in-writable-roots)
also protect the Git directory resolved through a worktree's `.git` file under `workspace-write`.
Here `git rev-parse --git-path FETCH_HEAD` resolved under the common repository's protected
metadata. Merely adding the checkout to writable roots would leave that boundary in place.
**Unknown** which chat received the reported setting change or how other sessions inherited it.

**Owner and check.** At the next dispatch, extend the existing governance placement example.
Target the assigned checkout where supported. Compare `git rev-parse --show-toplevel`,
`--absolute-git-dir` and `--git-common-dir` with the effective roots locally. Keep paths private.
If prompts recur, check the [mode in the execution chat](https://learn.chatgpt.com/docs/permission-modes).
The Auto preset can still request approval. Approve for me routes eligible requests to automatic
review within the same sandbox. Full access broadens filesystem and network access and remains
the user's choice. Neither a global preference nor a dispatch instruction proves the active mode.
Use the next required Git operation to distinguish a denial, review or successful completion.
Keep the existing writer and report any remaining blocker. No probe write or extra approval gate.

### Reproducing the discriminating checks

Use the audited Git tree, the checkout configuration and locked Python environment. The following
are direct read-only inspections. From the repository root run `sf2 design-contracts test`,
`sf2 research-index test`, `python -m sf2tool.remake_media_metadata --public-check`,
`sf2 zh-meta list --json` and `sf2 zh-meta test` in that environment. For an Actions comparison
pass the full event base and head to `python -B src/sf2tool/verification_engine_paths.py -- BASE HEAD`.
The local committed planner requires the checked-out clean head. To isolate individual dependencies
without checking out a historical PR, use the following in the configured interpreter.

```python
import json, os, subprocess, sys
from pathlib import Path
from types import SimpleNamespace
from sf2tool.remake_media_selection import DEFAULT_SELECTION, debug_environment, read_selection
from sf2tool.verification_plan import plan_paths
from sf2tool.wiki_preview import Source, render

sys.path.insert(0, "remake/tools")
from debug_dev import launch_environment

for path in ("src/sf2tool/remake_ending_finale.py", "src/sf2tool/remake_ending_content.py",
             "docs/README.md", "remake/tools/debug_dev.py"):
    for scope in ("auto", "engine"):
        try:
            result = plan_paths((path,), scope=scope)
            print(path, scope, [p["id"] for p in result["partitions"]])
        except ValueError as error:
            print(path, scope, error)

root = Path(os.environ["TEMP"]).resolve(strict=True)  # existing, isolated, no media reads
old = json.loads(subprocess.check_output(
    ["git", "show", "cbe920af:remake/docs/content/metadata/selection.json"]))
expected = debug_environment(read_selection(), root)
rollback = debug_environment(old, root)
world = "SF2_PRIVATE_EXPLORATION_CONTENT"
os.environ["SF2_SHARED_INPUT_ROOT"] = str(root)  # this short-lived Python process only
for previous in ({}, rollback, {world: rollback[world]}):
    for key in expected:
        os.environ.pop(key, None)
    os.environ.update(previous)
    for selection in (None, DEFAULT_SELECTION):
        args = SimpleNamespace(selection=selection, shared_root=None, scenario=None)
        actual = launch_environment(args)
        print(bool(selection), [k for k in expected if expected[k] != actual[k]])

render(Source("d1a32b4daa3c4c6d2ca44c962cd87d59013a7da6"))  # W6 fails before Wiki I/O
```

For W3 compare `Path(task).stat().st_dev` with each resolved role directory's device under
the configured shared root. Do not create a link. For W9 use the same process-only environment
substitution and call `sf2tool.cli.build_parser()` with no shared root, an empty existing root
and the original configuration. Do not invoke init or change the machine configuration.

### Repair order and stopping boundary

1. **At dispatch**, apply W11 within the existing ownership check. **Before native work**,
   close W1 and W2 at the launch and observation owners. Preserve
   applicable focused evidence. A normal exit cannot erase earlier failures. #2577 remains
   open and #1716 closed by choice. Neither proves the cause of the two-instance warning.
2. **Before the next publication or retirement**, settle W3 and W4 with the custodian. Keep
   preparation, selection, rollback and public distribution separate. On integration, #2860
   linked the [Mod design](../../remake/docs/content/modding-design.md) from architecture and
   the voyage recipe. It separates today's continuous route from the proposed original default
   and explicit replacement. The W2 override example moved to lines 55–67. The launcher,
   selection and W7 guides did not change. Mechanism correctness belongs to #2858.
3. **Before relying on the affected gates**, address W5 and W9 at their existing owners and
   W6 before Wiki publication. Preserve historical skips and scope decisions. No restored legacy
   aggregate, daily native replay, new registry or verification-helper tests.
4. **With the next entry and design edits**, address W7–W8 by moving changing detail to the
   deciding owner, and W10 at the next governance edit. Keep the existing evidence records.

The path scan was linear in input plus links, with a link graph and one file at a time.
Follow-up work used bounded Git comparisons, job lookups across seven PRs and serial read-only commands.
The locked runtime environment and cache were under 10 MiB logical at inspection against a
200 MiB scratch limit. No external run, SDK, emulator, game, candidate generation, host-profile
inspection, live Wiki change, release or cleanup. Remote required-check settings, all historical
disassembly prose, every translated paragraph, actual private rebuilds and current player machines
were outside this audit. The sampled PR decisions are recorded evidence, not fresh runtime results.

## Historical audit at 9fb9727e

The sections below preserve the earlier audit and its follow-up through M1. Their “current”
and “pending” labels refer to that period. For present execution use the
[ADR index](../decisions/README.md) and [verification scope](../../remake/docs/development-and-verification.md#scope).

## Scope and evidence

Audited accepted base: `9fb9727e260416a54aeb3421454e610e00884ed5`, tree
`27c21094f15deb9b449b7951d6d69d908a4f8f39`. This audit follows the
[engine architecture findings](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/1c4c786a6e2c630e1cfadf4daa88dbd7687caa19/remake/docs/architecture-audit.md) and the merged
[ADR 0019 design proposal](../decisions/0019-state-and-content-driven-remake-engine.md).

The audit covers the task-entry graph: root guidance/README, both documentation indexes, operation
routes, relevant workflow/runtime/test ADRs, remake architecture/verification/profile/capability
owners, and the legacy Map 3/native recipes reached from them. It also reads the tracked bounded
Terra instructions/configuration and actual CI/planner/harness selection. Original research corpora
and contract contents are consumed as authorities, not re-audited or rewritten here. Personal agent
configuration, runtime code, tests, schemas, CI and planner implementation are outside this change.

**Confirmed** below means directly observable wording or code at that base. **Inferred** explains a
plausible engineering effect; it does not establish why a particular model generated a particular
patch. Model attribution and the relative causal contribution of each instruction remain **Unknown**.

## Findings and disposition

| Finding | Confirmed evidence at the audited base | Correction and remaining boundary |
| --- | --- | --- |
| D1 — P1: scope-independent gates override the new test policy | `AGENTS.md` Verification Rules/Definition of Done; ADR 0012 Decision/Test Changes; review runbook correction rule; development guide's final gate table all prescribe public-core or broad legacy gates. ADR 0019 explicitly requires engine behavior unit tests and direct verification, with no tests of verification infrastructure. | Current entry/ADR/runbook rules distinguish engine, documentation and research scopes. They explicitly identify current legacy selection and the unimplemented M0/M1 cutover. Executable CI/harness/planner changes remain separately owned. |
| D2 — P1: old-test preservation can prevent the intended migration | ADR 0017's characterization-only sequence and architecture Refactor Sequence require preserved commands/snapshots/markers before accepting refactors. The older test audit contains positive recommendations to retain those checks. | Preserve actual behavior/trust and useful independent observations; retire obsolete structure/tool/trace-refusal tests by capability. No test-count parity, replacement per deletion or old green aggregate. Historical audit recommendations are explicitly scoped. Existing tests are unchanged. |
| D3 — P1: the reference path also acts as a feature queue | Map 3 plan says `Status: Active`, names a receipt-specific next stopping point and contains an Ordered Queue; README, architecture and verification duplicate the same character/round trajectories. Architecture audit A1–A7 identifies corresponding runtime coupling. | ADR 0009 now states the engine/reference boundary explicitly. The Map 3 document is a legacy implementation/reference catalog, not dispatch authority. Entry/architecture/verification link to it for exact cases instead of repeating them. Production trace guards remain open A1–A7 work. |
| D4 — P1: a screenshot prohibition is followed by runnable screenshot recipes | Development Scope prohibits screenshots and asks for instance reuse, while later sections prescribe large frame totals, image comparisons, archived source copies and repeated official gates. Presentation includes a source-copy/editor-launch/image recipe. | Remove obsolete image-launch and mode-by-mode inspection recipes from the current presentation/verification route; retain their exact prior version in Git and completed artifacts in their existing local owners. Actual state/input observation and Godot reuse control. The old probe still emits images; its separately owned change is required before another needed run. No new debug transport is claimed. |
| D5 — P2: entry documents duplicate changing detail and conflict on reading order | The English index contains copied coverage percentages and long source-corpus summaries. The Chinese index asks a fresh task to read global README/coverage before inspecting Git. Remake README and architecture repeat detailed trajectory and asset transaction data. | Compact both indexes and remake entry; retain primary owner links and move no original evidence. Chinese navigation follows Git → resume → closest owner. Scope/capability/input identities remain with their existing owners. |
| D6 — P2: environment rules mix reusable state with per-run copies | Root guidance already prefers worktree reuse, but README/ADR wording can be read as a new worktree per topic. Development's output table gives each run another source/build/import/export workspace; the official runner actually extracts editor/template/project scratch. | Make reuse explicit in README/ADR 0006 and the verification lifetime table. Separate new logs/results from reusable build/import state. Document the existing scratch-producing runner accurately and select it only for its actual lifecycle boundary. No environment/tool implementation changes. |
| D7 — P2: superseded role wording remains on an ordinary route | The audit found a mandatory Terra-worker instruction despite direct owner execution being allowed. | ADR 0006 follows ADR 0018. The custom Terra role is retired; current task-based routing and independent integration apply without an agent benchmark. |
| D8 — P1: architectural principles exist, but the review can accept local conformity | ADR 0011 already calls for authoritative state, typed programs, semantic commands and thin adapters; ADR 0017 already rejects per-helper public protocol growth and change amplification. The architecture audit nevertheless finds history-gated rules and Godot scheduling. | Add capability-relevant review questions to the existing review owner: another valid history/configuration, genuine legality versus trace predicates, actual program/control execution, one state authority and change amplification. This is a semantic review using relevant engine assertions/direct observations, not another acceptance framework or test inventory. |

## Interpretation

**Inferred:** fixed-slice acceptance and blanket characterization rules can reward a small local patch
that preserves an existing transcript, while making removal of an architectural defect look like a
scope violation. Repeated trajectory detail in entry documents makes the current implementation easy
to mistake for the intended design. These mechanisms plausibly contributed to the observed coupling.

That is not an excuse for the implementing or reviewing model. The relevant architecture principles
were already present. A model should identify when a requested local change needs a coherent rule-level
scope instead of another special case, preserve the real source boundary, and raise the specific
ownership/design conflict. Passing existing tests alone does not establish that judgment.

The audit does not recommend another general SOLID checklist, generic framework, rule-count target,
model benchmark or mandatory agent. It removes conflicting obligations and asks the existing reviewer
to judge the actual behavior/responsibility boundary.

## Current policy versus pending implementation

- **Binding now:** engine behavior unit tests only for new automated tests; verification programs are
  used directly without tests of those programs; old tests migrate or retire by behavior; direct
  documentation checks; no screenshot acceptance; reuse the owning worktree/environment/Godot.
- **Current executable behavior:** [ADR 0019's M0 boundary](../decisions/0019-state-and-content-driven-remake-engine.md#current-m0-implementation)
  now records consumed mechanics, the engine unit project, retired verification tests and scoped
  workflow/planner/local commands. This implementation is separate from the audited-base findings
  above; their evidence remains historical. Research selection retains its owning dependencies.
- **Current M1:** common-session authored battles, independent dispatch/advancement/projection owners,
  and a separate transitional reference assembly. Production projects cannot consume reference code.
  M0 is accepted and main-gate has configured the scoped required checks.
- **Pending, separately owned:** M2 private battle/content migration and M3 actual program execution,
  removing old classes/data with their last caller; M5 is remaining cleanup only.
- **Still incomplete:** architecture findings A1–A8, natural Map 3/Battle 01 continuity and the accepted
  8C/H4 target. Documentation approval or semantic unit success does not complete product/fidelity work.

## Reproduction and review

Read the named sections at the audited base with `git show <base>:<path>`, and compare the owning
document diff. Read `.github/workflows/public-checks.yml`, `src/sf2tool/harness.py` and
`src/sf2tool/verification_plan.py` directly for current execution; no runtime launch or test of those
tools is necessary to establish their selection behavior.

Walk these representative routes when reviewing the guidance:

1. **Engine HEAL change:** resume → remake entry → architecture/ADR 0019 → consumed spell contract.
   State/resources/capability determine legality; a second valid history/package is a useful engine
   assertion. No receipt-specific production gate, test of the replay driver or automatic old suite.
2. **Documentation correction:** resume → closest owner → direct document/scope checks → committed
   planner inspection and actual CI report. Record pending legacy selection without launching another
   .NET/Godot/H3/normal/full suite or retrying a completed unavailable-input result.
3. **Research evidence change:** resume → Phase 2 runbook → exact source/fixture owner. Original
   provenance, affected evidence checks and independent acceptance remain in force. The engine policy
   does not silently erase shared research ownership or evidence.
4. **Godot input/projection problem:** verification Scope → existing actual-instance observation.
   Inspect the relevant snapshot/node/input/errors, reuse the owning installation/project/instance,
   and record an unavailable observation honestly. The legacy image-emitting probe cannot be replayed
   unchanged to obtain a fresh pass.

For this documentation slice, check relative links/anchors, fences, changed examples, table shape,
preserved primary index entries, exact owned paths/private boundary and `git diff --check`; inspect
the plan on the committed clean candidate and the naturally triggered CI outcome. No new tests of
documentation validators or guidance wording are added. Exact command results and any failures belong
in the frozen PR/commit handoff; this report does not duplicate changing gate totals.
