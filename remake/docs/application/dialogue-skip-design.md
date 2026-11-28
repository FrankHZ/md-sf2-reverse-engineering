# Dialogue segment skip design

[Issue #2405](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2405) uses mapped
Cancel (default Esc) to finish the current scripted dialogue segment. **High** rigor applies
because one input can also open a menu or answer a choice, and a program can change the active
map, renderer and input owner inside one command. The implementation covers the active field
script root. Outcome scripts and more audio delivery policies are separate decisions.

## Coverage at design acceptance

**Confirmed** denotes static tracing at accepted remake commit
`c517d819934f0c42ce6d442b3777d93419f7ac07` unless a retained observation is cited. The last column
is proposed. Field reading uses mapped Confirm for reveal, overflow and acknowledgement, plus
separate explicit Wait at admitted bound input. Held Accelerate (default Shift) applies to
admitted automatic work and is gated at reading. The field routes through [GameRoot],
[ExplorationSessionView], [FieldClock] and [Reading].

| Production entry and counterexample | Current behavior | Proposed scope and stop |
| --- | --- | --- |
| Talk/Interact and entity events via [ExplorationDispatcher], [MapEventDispatcher], [ProgramRunner]. A plain NPC can face the player, open a portrait, wait on W1 and restore facing/message speed. Talk can also reach a choice or merchant. | Field reading. No general Cancel skip. | Include scripted reading and finish the caller's normal window, facing and return cleanup. Stop at field control or the next decision/owner. Interacting again is a new event. |
| Search via [ExplorationDispatcher], [FieldSearch], [ExplorationSessionView]. A script or a direct chest/full-pack/no-result receipt can follow Search. | Scripted reading follows field rules. Direct `FieldSearchWait` has its own window service and Confirm/Cancel dismissal. | Include scripted Search once reading owns control. Keep receipt dismissal with Search. Preserve reward, chest and custody checks; never submit a new Search. |
| Zone and init via [MapEventDispatcher], [MapTransfer], [ProgramRunner], [bound initialization]. The first quake copies layout and parks guards; repeat entry dispatches differently. | Actual Move/arrival starts the event. Field reading and eligible automatic holds. Normal init can keep control after the last text. | Include the active zone or init root. Preserve arrival, layout and flags. Stop at ordinary input return or independent root admission. |
| Multi-line story and voyage via [ProgramRunner], [MapTransfer], [departure agreement]. Nested return, window close and inline scene loads can all be mid-segment. | Field reading. Automatic work can accelerate; no ordinary Cancel segment skip. A queued warp is consumed after outgoing program exhaustion. | Include nested calls, branches, window cleanup and inline scene loads in one root. Map44 → inline Map66 stays in boarding. Admission of Map73 init ends the request even without field input between them. |
| Before-battle, load and start via [BattleEntrySkip], [entry skip agreement]. Real BattleLoad must mount and the first actor can be an enemy. | Mapped Cancel skips at eligible `EnteringBattle` waits in the three entry continuations. Choice and failure exclude skip. Confirm and Hold keep their ordinary contracts. | Preserve the accepted entry policy. Field skip expires before entry owns input. An eligible fresh Cancel can activate entry skip. |
| Post-battle victory/defeat via [BattleOutcome], [BattleDefeatedProgram], [SessionPresentationOwner]. Battle08 victory has field scene work; a defeated-unit program can stage in the battle-origin scene. | Field-owned outcome reading uses field Confirm and eligible holds. Battle-owned staging follows its own reducer and renderer. Entry skip does not cover either outcome continuation. | Later admit the field-owned story subset after comparing accounting, recovery and destination handoff. Stop at the next root, decision or field input. Battle-owned staging needs its own review. |
| Recruitment via [ProgramRunner], [ExplorationDispatcher], [Reading], [SessionAudioSkip]. Kiwi can decline or reach naming. Joining can use a finite SoundWait followed by PreviousMusic. | Choice Cancel retains choice semantics and naming has a separate editor. Confirm can shorten eligible join music delivery after required logical service. Holds apply only to eligible automatic phases. | Include scripted reading and the selected path's normal joins. Stop before Yes/No and naming. Require a new Cancel at later eligible reading. Keep actual music playback where safe delivery omission is unproven. |
| Church, Shop, Caravan and party actions via [ProgramRunner], [ExplorationSessionView], [ChurchServiceView], [ShopServiceView], [CaravanServiceView], [FieldActionView]. A service greeting can precede payment or saving. | Service and party/menu waits own Confirm/Back, their receipts and their own navigation. Field story hold is gated during these modal waits. | Stop on service admission, even on a text-shaped greeting. Pre-service story can finish up to the modal. Payment, promotion, party action, choice, item/recipient selection and receipts keep their current owners. |
| Pre-title automatic story via [OpeningSequenceHost], [FieldClock], [opening lifecycle]. Loading can itself be skipped. | The displayed Equipment binding or the Skip button releases the opening owner to title. [GameInput] assigns Start to Menu by default and moves inherited Equipment off Start. Older or explicitly remapped configurations can display a different binding. Shift applies to eligible automatic spans; Confirm remains at required readings. | Preserve the existing lifecycle exit and diagnostics. Releasing a boot-only owner has different state obligations from finishing an in-game program. |
| Title, Witch and history via [SessionEntryView], [SaveSlotView], [opening lifecycle]. A farewell callback can mount a prepared Continue candidate. | Confirm reveals/advances. The displayed Equipment binding skips the initial greeting to the Witch action menu. Cancel returns from the greeting or backs out in its current contexts. Slot, preparation and restore use host state. | Keep these host workflows. No automatic callback, slot choice, overwrite, recovery dismissal or session attachment. |
| Field decisions and host modals via [ExplorationSessionView], [PartyNameHost], [GameRoot]. Source choice entry runs automatic window work before real selection. | Confirm and Cancel (No or Back) belong to the choice context. NameWait opens the name editor. Settings, load, save and quit have host-specific input. | Stop at decision admission, including automatic choice entry. Ordinary handlers supply reveal, entry service, selection, Back, name and persistence. |
| In-battle story, action scenes, receipt and HUD via [BattleSessionView], [BattleClock], [BattleStoryView], [BattleSceneView], [battle region agreement]. A message can gate damage, rewards, paid retreat or return. | The battle owner routes Confirm/More/Acknowledge for round story and action scenes and Search/Give/Discard/Retreat results. Held speed excludes reading boundaries. The auxiliary HUD supports guidance paging. | Keep combat acknowledgements, decisions and hints with their owners. A future battle-specific review can consider non-decision region story separately from receipts that gate accounting or a turn. |

The shared panel inventory covers field dialogue, entry, battle story, action scenes, Search,
Give, Discard and Retreat results, and the auxiliary battle HUD. The field presentation's panel
reference projects the field owner. Service controls, system menus, naming, diagnostics,
localization readers, debug observers and previews either have separate input ownership or
submit no production acknowledgement.

## Segment and delivery contract

Run a bounded delivery policy over existing field continuations. Start from a focused, projected
`DialogueWait`, `W1TextWait` or admitted `FieldTextWait` under a live field program and without
a higher-priority owner or fault. The **segment** is the remaining execution of the admitted
root up to its next control handoff. Preserve the request across nested calls, branches, inline
scene replacement, window close/reopen and successive wait tokens. Session plus admitted root
defines the request lifetime. Individual completions still validate the live wait token or
delivery generation. Map ID, text ID, call depth and window closure alone cannot identify it.

Stop at the earliest of these events.

- A choice, name editor, service, transaction or other decision takes ownership. Stop at
  choice admission, including automatic entry. The ordinary handler presents and services
  the prompt. An explicit selection may lead to another eligible reading and a new Cancel.
- The root returns control through ordinary cleanup or a different root takes ownership,
  including a newly dispatched pending event, queued warp/destination init or battle-entry
  admission. One reducer call can
  advance across that seam. End omission at the seam before consuming any new-root wait or
  suppressing its delivery. A before/after map test or result-wide audio flag cannot identify
  which observations belong to which side. Use the existing interpreter transitions as the
  authority, including automatic continuations reached without field input.
- Focus/owner is lost, the session is replaced, or a reducer or resource faults. Clear the
  request, retain committed progress and surface the ordinary error. If a wait requires actual
  delivery, yield to that consumer. If its transition lacks an admitted advancement path,
  stop at the wait with a reason. Budget expiry is observable and leaves the current state
  available to ordinary handling.

For ordinary Talk, a nested return or portrait close within the event does not end the request.
Return to field input through the event's normal close and facing restoration. For Kiwi, stop
at the join decision and let explicit Yes reach naming. A later eligible reading can start a
new request. Membership, capacity, follower and music updates belong to the real selected
branch. For future field-owned Battle08 victory coverage, finish the outcome root including
normal accounting and staging, then hand off before any independent destination init. Live
battle receipts remain under battle input.

For the captain, any eligible lead-in can end at the prompt. Cancel at the open prompt retains
its ordinary No/Back meaning. After explicit Yes, compare from Map44 reading around text 1020
through `cs_54578`: outgoing F74 clear, inline Map66 load and remaining scene work, F640 clear
and queued Map73 admission. Compare normal and skip when Map73 init reaches its first ordinary
reading; that reading is outside the first skip. Text 2217 in `cs-503a6` is a reported later
reading. A fresh Cancel in eligible Map73 reading can finish its root through the inline Map14
load(s) and F700 write to initial Map14 control. The plank decision is a later player action.
**Confirmed source structure:** the pinned [docks source] and [voyage source] establish the load
and flag order. **Confirmed remake observation:** the [retained route][departure agreement]
reaches Map14 after explicit Yes and ordinary acknowledgement. The
[paired field observation](#observed-field-boundary) confirms that the skip stops before Map73's
first reading, text 2213.

| Option | Tradeoff |
| --- | --- |
| Root-scoped request with typed wait and delivery admission | Reuses field continuation, follows data-selected paths and has explicit stops. Requires locating the true admission seams and checking per-wait semantics. **Recommended.** Begin with an allowlist of wait behaviors across field roots. |
| Explicit segment annotations or content opt-in | Can express a curated sequence across independent roots or roll out content individually. Requires maintaining metadata and validating admitted branches. Reserve for a separately agreed cross-root skip that needs editorial grouping. |
| Repeated host Confirm | Reuses page actions, which also select choices or invoke callbacks and cannot own script wait, mount or audio settlement. Keep Confirm for individual reading actions. |

### Services, timing and input

- Reuse `AdvanceSimulation`, reveal/Acknowledge and typed completion reducers. Borrow batching
  and progress accounting from [BattleEntrySkip]; share wait selection only where preconditions
  agree. Avoid a catch-all simulation command for unclassified waits or free field input.
- Preserve glyph/control cursor, mandatory ticks and accepting W1/W2 service, including RNG,
  explicit closes and caller return. Bound text delays (D1/D2/D3) have different interruption
  and service semantics. Do not introduce implicit delay interruptions or optional input draws.
  Pair comparisons with equal optional Wait schedules (zero first). A timing difference that
  changes NPC movement, seeds or later legality requires its own rule or ordinary delivery.
- Run flag, movement, population/layout, camera, fade, party/item, outcome and warp work exactly
  once through normal reducers. Keep readiness checks for sprites, maps and audio. Tag omitted
  delivery explicitly and validate completion tokens. Preserve settled view, fade/palette and
  window projection and mount necessary resources. A resource fault stays a fault.
- Retain logical audio cue/generation, finite services and previous-music history. The existing
  [SessionAudioSkip] reconciles bound history or adapter-kept history, validates finite assets
  and retains already-playing short tails. Use equivalent completion/reconciliation only where
  proved; otherwise retain actual playback. Check final cue, history and fade/silence at handoff.
- Resolve a fresh effective Cancel through [GameInput] and [input remapping], including swapped
  Confirm/Cancel, keyboard and pad alternatives and shared Escape/Menu routing. Consume the
  initiating edge once. Extend the existing release/neutral guards to protect menus, services,
  naming, battle and choice entry before another handler or held-choice poll can see it.
  Clear old reading/join acknowledgements, Wait repeat, movement and pointer capture.
  Disarm on focus/owner loss, require observed neutral and a fresh edge on return, and cover key
  echo, held buttons, axis jitter, disconnect and remap. Keep Shift and Confirm semantics.
  Advertise the effective binding only when eligible, with localized EN/zh-CN and large-text
  checks on the current dialogue control.
- Use the accepted entry ceilings as provisional pilot limits: 32 advancing commands per host
  frame, 32,768 per request, and the runner's 256-instruction bound per invocation. Count retained
  advancing completions, yield between batches and bound waits for actual delivery. An unchanged
  wait/revision yields or stops; a cycle that advances revision still exhausts the total budget.
  Record stop reason, owner and wait. Resume from the committed prefix.

<a id="next-implementation-and-acceptance"></a>

## Implementation and acceptance

The shared Talk/Search, zone and init path uses `SkipDialogueSegment(wait)` and
`AdvanceDialogueSegmentSkip` in the application session. The host supplies mapped Cancel and a
neutral/release guard across the handoff. Presentation still owns resources, nods, fades, palette
effects and audio while the request waits. Text delivery and eligible logical work (including
script ticks, entity movement and view/text-window service) advance through existing reducers
with current tokens. The interpreter clears the transient request at queued warp, ordinary map
transfer, a decision or ordinary player control. Battle selection also clears it before the
before-battle program takes ownership, including when map init unlocks that map's encounter. Inline scene-map
replacement stays inside the active root. Failures retain their original code and committed
prefix. An unhandled wait, stalled batch, operation limit or delivery timeout records a stop
observation and leaves normal ownership in place.

| Comparison | Acceptance boundary |
| --- | --- |
| Small authored root with varied IDs/flags, repeated text ID, nested calls and a window close/reopen | Same field control after caller cleanup. Exercise W1/W2 where admitted and track accepting service/RNG. Distinguish scripted Search from direct reward/full-pack receipt. |
| Retained legal dock predecessor, same world/settings/start | Follow real Talk. Verify No/Back and fresh Talk with explicit Yes. Compare Map44 reading to first Map73 ordinary reading, then compare a fresh Map73 skip to normal through Map14 (40,8) Left. Map66 scene and Map73 admission once, F74/F640 cleared, F700 set only after voyage, matching party reset, population, flags and music. One legal Down step, then stop before the plank. [Boarding observation] |
| Recruitment and service negative | Skip to decision without selecting. Fresh Back/No preserves membership; explicit Yes reaches naming. Exercise fresh skip at a later reading where available; compare name, membership, capacity and finite music restoration. A service opens with payment/action uncommitted. |
| Other handoffs, faults and bounds | Zone/warp to battle disarms before entry; fresh entry skip still mounts real board. Verify displayed Equipment takes opening to title and the Witch greeting to its action menu, and that the opening Skip button still takes opening to title. Preserve missing resource, unsupported command and cycle outcomes, and reject stale callbacks. A later outcome slice compares one field-owned victory plus a battle receipt negative. |
| Actual input/projection on the two short field routes | Exercise default Esc, remapped key and mapped pad Cancel, including shared Menu binding and swap. Hold through handoff, inject no synthetic acknowledgements, and exercise repeats, focus loss, release and a fresh edge. Verify no No, menu open or next reading until allowed. Read state, errors, projected window/hint and audio. |

Use identical admitted start, seeds and optional input schedule. Compare location/setup/facing,
owner, entity population and motion, layout, story flags, party/stats/roster, custody/gold,
RNG seeds/copy, wait/caller state, logical camera/fade/window and settled audio cue/history.
Check ordered effects in addition to final values. Delivery-specific receipts and revisions,
reveal animation, transient audio, reconciled sample position and elapsed wall time may differ.
Simulation and neutral services must agree where gameplay observes them.

Run small actual-engine behavior checks with `uv run sf2 verify engine`, compile the adapter
with `uv run sf2 verify adapter`, and inspect the committed planner in the implementation
slice. Start with an authored pair. Reuse the documented staged dock start or its named legal
predecessor with prepared read-only inputs and an owned configured Godot. For each short
comparison use one process at a time and two passes, up to 60 seconds for startup and 60 seconds
per reached segment before reassessment, under 100 boundary records and 1 MiB logs per pass.
Allow up to 3 GiB peak admission RAM per the existing roughly 118 MB world recipe. Use a retained
legal dock copy if reaching the predecessor exceeds the budget. Use isolated settings/saves
and state observations, without media, the live instance or real save writes.

### Reproduce the field slice

Load the owning checkout's private-input configuration in the launching shell and set
`DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`. Run the engine/adapter gates above. For the targeted
engine comparison, use the locked restored test project with
`--filter 'FullyQualifiedName~DialogueSegmentSkipTests|FullyQualifiedName~BattleEntrySkipTests|FullyQualifiedName~BattleOutcomeProgramTests'`.
The authored tests exercise nested Talk and choice, W1/W2 and neutral RNG, direct/queued transfer
with an inline scene and protected fade completion, scripted Search versus a chest receipt, zone
return, Shop admission, independent battle entry (including a map init that unlocks the encounter),
fault, stale/cancel and the operation budget.

The [mapped-input observer](../../game/probes/engine_dialogue_segment_skip_observation.gd) starts
ordinary Main in Godot Debug. Launch with the Windows `remake/tools/debug_desktop.py`
`run_background` entry used by `debug_dev.py`. Point `SF2_EXPLORATION_OBSERVATION_OUTPUT` at
an output JSON in a fresh external run directory and set a disposable `SF2_SAVE_ROOT` and
`SF2_SAVE_NAMESPACE`. Use Godot arguments:

```text
--path remake/game --resolution 1920x1080 --audio-driver Dummy --max-fps 60
--script res://probes/engine_dialogue_segment_skip_observation.gd -- <start> --input-settings <file>
```

Resolve the project/start/settings paths before launch. Enable `runInBackground` in the disposable
input settings. Select the scenario with `SF2_DIALOGUE_SKIP_CASE`:

| Case | Start and required settings |
| --- | --- |
| `normal`, `default`, `remap`, `swap`, `pad`, `zh` | `--authored-package` with `remake/content/authored/harbor-arrival.json`. For `remap`, set the Cancel row to keys Q, buttons East and empty axes. For `swap`, set `confirmCancel` to `swapped`. The `pad` case uses East. For `zh`, set `language` to `zh-CN` and `largeText` to true. |
| `focus`, `disconnect` | Copy the same authored package into the disposable run and insert `{"op":"wait-ticks","ticks":600}` before the first program's Yes/No. Use that package and default bindings. A secondary native window supplies the focus change. The device-loss case sends the normal Godot notification into the host while East is held. |
| `dock-normal`, `dock-hold`, `dock-skip` | `--load-save` with the registered #2357 `docks-ready.json` record. Resolve the accepted media selection with `debug_dev.launch_environment`. Enable an explicit debug port and use `pre_voyage_showcase_field.walk(client, (11, 14))` for the legal approach. The observer then drives the native keys. Use `accelerationMultiplier: 3` for `dock-hold`. It still acknowledges text normally and holds Shift only during eligible post-handoff automatic work. |

Use one native process per run. Keep the scripted observer's own 60-second boundary deadlines
and the external startup deadline. The observer's reports contain compact state samples and
event receipts. Compare each pass at the same semantic stop, allowing differences in presentation
identity counters, process time and unrelated ordinary field ticks before the initial reading.

### Observed field boundary

**Confirmed:** the native Map44 pair used the read-only #2357 staged dock record and the
selected approximately 99 MB world. Both passes took the ordinary path to the captain, declined
once and explicitly accepted on a new Talk. From Map44 text 1020, both executed the inline Map66
scene and admitted Map73 once. Ordinary Confirm and field skip reached the same first Map73
reading (2213, `cs-503a6:13`) after 1,064 logical ticks from the sampled reading. F74/F640
were clear and F700 was still clear. A second Cancel then ended at Map14 (40,8) Left with F700
set. Down settled at (40,9), before the plank.

The 1× normal pass reached text 2213 but exhausted 60 seconds later at an entity wait in
`cs-50426:71`. It establishes the first comparison only. The narrower completion comparison
used ordinary Confirm plus 3× Shift during admitted automatic voyage work, reaching Map14 about
47 seconds after 2213. Fresh Cancel reached it in about 7 seconds. Both paths used 5,945 logical
ticks from 2213 to first Map14 control. The final paired records compare flags, actor motions,
party/roster/gold and item custody, both RNG seeds and seed copy, camera/window state, logical
music cue/history, callers, ordered map handoffs, and all 4,096 working layout words at each
sample. They agree from boarding to the ship step after accounting for sprite receipts, audio
generation, presentation animation counters and a 13-tick offset from ordinary field approach.
Each final native report was under 600 KB.

**Confirmed:** the authored native cases exercise default Escape, a Q remap, swapped
Confirm/Cancel, mapped pad East, English and Chinese hints, a held/echo choice handoff,
release and a new Back, a native focus transfer, and the device-loss notification. The skip and
ordinary Back both leave the invitation unaccepted. A first dock skip run stopped with a probe assertion on F700
because the observer tested integer membership against parsed JSON floats. The retained
sample already records F700 at landing. The corrected run verifies all three flags and passes.
Some dock runs report two ObjectDB instances at exit. The first authored
transfer test setup needed projections for its added maps, black-before-load, a bound speaker
and nonzero palettes before it could exercise either admission. The first device-loss probe
assumed the batch had already reached the timer. The request was cancelled at the original
reading. The corrected probe follows the preserved reading normally and checks fresh Back.

**Unknown:** physical pad hot-unplug and hardware key state across OS focus changes, audible
output on a real audio driver, and broader outcome and campaign-path parity.

### Map-init battle admission regression

The initial implementation could acknowledge new battle-entry dialogue from the same batch after
a `MapLoaded` script unlocked that map's encounter. The authored
`MapInitUnlockingBattleStopsFieldSkipBeforeBeforeBattleDialogue` test reproduces that route through
the actual session. The corrected battle-selection seam logs the field skip stop before
`battle-selected`, leaves text 101 pending, and requires a fresh battle-entry skip command.

[GameRoot]: ../../game/src/GameRoot.cs
[GameInput]: ../../game/src/Input/GameInput.cs
[OpeningSequenceHost]: ../../game/src/Entry/OpeningSequenceHost.cs
[SessionEntryView]: ../../game/src/Entry/SessionEntryView.cs
[SaveSlotView]: ../../game/src/Entry/SaveSlotView.cs
[PartyNameHost]: ../../game/src/Entry/PartyNameHost.cs
[ExplorationSessionView]: ../../game/src/Exploration/ExplorationSessionView.cs
[FieldClock]: ../../game/src/Exploration/ExplorationSessionView.Clock.cs
[Reading]: ../../game/src/Exploration/ExplorationSessionView.Reading.cs
[ChurchServiceView]: ../../game/src/Exploration/ChurchServiceView.cs
[ShopServiceView]: ../../game/src/Exploration/ShopServiceView.cs
[CaravanServiceView]: ../../game/src/Exploration/CaravanServiceView.cs
[FieldActionView]: ../../game/src/Exploration/FieldActionView.cs
[SessionAudioSkip]: ../../game/src/Audio/SessionAudio.EntrySkip.cs
[BattleSessionView]: ../../game/src/Battles/BattleSessionView.cs
[BattleClock]: ../../game/src/Battles/BattleSessionView.Clock.cs
[BattleStoryView]: ../../game/src/Battles/BattleStoryView.cs
[BattleSceneView]: ../../game/src/Battles/BattleSceneView.cs
[SessionPresentationOwner]: ../../game/src/SessionPresentationOwner.cs
[ProgramRunner]: ../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs
[MapEventDispatcher]: ../../src/Sf2.Remake.Application/Runtime/Exploration/MapEventDispatcher.cs
[MapTransfer]: ../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs
[ExplorationDispatcher]: ../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationDispatcher.cs
[FieldSearch]: ../../src/Sf2.Remake.Application/Runtime/Exploration/FieldSearch.cs
[BattleEntrySkip]: ../../src/Sf2.Remake.Application/Runtime/Exploration/BattleEntrySkip.cs
[BattleOutcome]: ../../src/Sf2.Remake.Application/Runtime/Exploration/BattleOutcome.cs
[BattleDefeatedProgram]: ../../src/Sf2.Remake.Application/Runtime/Battles/BattleDefeatedProgram.cs
[bound initialization]: session-and-programs.md#bound-map-initialization-lifecycle
[battle region agreement]: session-and-programs.md#battle-context-region-programs
[opening lifecycle]: opening-session-lifecycle.md
[entry skip agreement]: ../godot/battle-entry-skip.md#accepted-delivery-contract
[input remapping]: ../godot/input-remapping.md#current-production-boundary
[departure agreement]: pre-voyage-campaign.md#tower-return-through-first-damaged-ship-control
[Boarding observation]: ../evidence/opening-loop-acceptance.md#pre-voyage-showcase-e2e-2357
[docks source]: ../../../docs/design/synthesis/chapters/grans-opening/earthquake-town-through-docks-departure.md
[voyage source]: ../../../docs/design/synthesis/chapters/grans-opening/voyage-through-damaged-ship-control.md
