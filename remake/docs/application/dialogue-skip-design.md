# Dialogue segment skip design

[Issue #2405](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2405) uses mapped
Cancel (default Esc) to finish the current scripted dialogue segment. **High** rigor applies
because one input can also open a menu or answer a choice, and a program can change the active
map, renderer and input owner inside one command.

## Current coverage

Mapped Confirm still reveals, pages or acknowledges one reading. Mapped Cancel requests the
rest of the active in-game story segment. Held Accelerate (default Shift) services eligible
automatic work. Each input belongs to the currently projected owner. [GameRoot] · [Reading]

| Dialogue owner | Delivered input and boundary |
| --- | --- |
| Talk and scripted Search | Cancel finishes nested lines, window close and facing cleanup. Interacting or searching again requires a new action. A direct chest, full-pack or empty-search receipt retains its Confirm/Cancel dismissal. [ExplorationDispatcher] · [FieldSearch] |
| Zone, map init and area description | Cancel finishes the admitted script, including layout, entity and flag updates. Ordinary control, a newly dispatched event, map admission or battle selection ends the request. [MapEventDispatcher] · [MapTransfer] · [bound initialization] |
| Multi-line field scenes and voyage | Calls and inline scene loads keep the request. The selected voyage explicitly ends the boarding segment at the common landing order (2230). The earlier voyage ends it at independent Map73 admission. Both require fresh input for the new reading. [ProgramRunner] · [continuous voyage](continuous-voyage-design.md) |
| Quest item use and recruitment | Item, slot, member and use confirmation stay explicit. Once an item event owns a scripted reading, Cancel advances its script through ordinary item and flag reducers. Recruitment skips to the Yes/No or name editor. After the player decides, later reading can start a new request. Join music keeps its actual delivery. [ProgramRunner] · [SessionAudioSkip] |
| Before battle, load and start | The existing battle-entry Cancel policy handles all three continuations. Actual board mount stays mandatory. Choice, naming and service admission disarm it. A fresh request can start after the decision. [BattleEntrySkip] · [entry skip agreement] |
| Victory and defeat | Cancel finishes the current field-presented outcome script. The request clears before the return policy publishes joining, flags or recovery and starts the return program. That policy runs once on either route. A retained battlefield underneath the field panel can still be visible. [BattleOutcome] · [SessionPresentationOwner] |
| Return from victory, defeat or paid retreat | Cancel can start at reading in the return continuation, including destination initialization. A map admission or completion of the battle return clears it before any queued warp or new control. Retreat selection, expenditure and its combat receipt precede this owner. [MapTransfer] · [BattleOutcome] |
| Defeated-actor script | The ordinary field interpreter stages the suspended battle. Cancel finishes the script up to combat resumption. Death delivery, reward accounting and the following victory program each keep their own lifetime. [BattleDefeatedProgram] |
| In-battle region story | Cancel finishes the selected round program, including nested calls, camera delivery, conversion and AI/membership writes. The request clears before population, appearance delivery, queue generation and combat control. [BattleStoryView] · [BattleClock] · [battle region agreement] |
| Action scenes, results and HUD | Damage, death, reward, Give, Discard, Search and paid-retreat receipts use ordinary battle acknowledgement. HUD paging and battle commands stay explicit. [BattleSessionView] · [BattleSceneView] |
| Church, Shop, Caravan and party menu | Earlier scripted reading may run to service admission. Service greetings, payment, promotion, equipment, stock, custody and transaction results belong to the modal. The dedicated Caravan interaction opens its service. [ChurchServiceView] · [ShopServiceView] · [CaravanServiceView] · [FieldActionView] |
| Decisions and host modals | At choice admission, including its automatic entry, skip disarms. Yes/No, names, settings, slot selection, overwrite, recovery and quit retain their existing actions. [PartyNameHost] · [SaveSlotView] · [GameRoot] |
| Opening, title and Witch | The opening has its own displayed Equipment binding and Skip button to title. Equipment finishes the initial Witch greeting at the action menu. Title activation and Continue dialogue (slot selection or farewell callback attaching the prepared session) remain explicit. Start defaults to Menu. Older or remapped bindings follow the displayed hint. [OpeningSequenceHost] · [SessionEntryView] · [opening lifecycle] |

The shared panel inventory covers field dialogue, entry, battle story, action scenes, Search,
Give, Discard and Retreat results, and the auxiliary battle HUD. The field presentation's panel
reference projects the field owner. Service controls, system menus, naming, diagnostics,
localization readers, debug observers and previews either have separate input ownership or
submit no production acknowledgement.

## Segment and delivery contract

Run the bounded delivery policy over the current scripted continuation. Start from a focused, projected
`DialogueWait`, `W1TextWait` or admitted `FieldTextWait` under a live field or battle-region program and without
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
branch. Battle08 victory finishes its Map72 root, then hands off to normal accounting, return and destination init. Live
battle receipts remain under battle input.

For the original multi-map voyage selection, any eligible lead-in can end at the prompt. Cancel at the open prompt retains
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

Scripted field, outcome and battle-region readings use `SkipDialogueSegment(wait)` and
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
| Other handoffs, faults and bounds | Zone/warp to battle disarms before entry; fresh entry skip still mounts real board. Verify displayed Equipment takes opening to title and the Witch greeting to its action menu, and that the opening Skip button still takes opening to title. Preserve missing resource, unsupported command and cycle outcomes, and reject stale callbacks. Compare ordinary victory, leader defeat and controlled auto-victory, including the combat receipt before outcome ownership. |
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
| `dock-normal`, `dock-hold`, `dock-skip` | `--load-save` with the registered #2357 `docks-ready.json` record. Use the earlier multi-map gameplay role for these historical dock cases. For the selected voyage-v2 role use the cases in the [continuous voyage agreement](continuous-voyage-design.md). Resolve roles with `debug_dev.launch_environment`. Enable an explicit debug port and use `pre_voyage_showcase_field.walk(client, (11, 14))` for the legal approach. The observer then drives the native keys. Use `accelerationMultiplier: 3` for `dock-hold`. It still acknowledges text normally and holds Shift only during eligible post-handoff automatic work. |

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
output on a real audio driver, and unsampled campaign paths.

### Outcome and region comparison

**Confirmed (remake).** On the selected voyage-v2 package, use the controlled roster and Map72
(14,37) Up start in [Battle08 acceptance evidence](battle08-new-granseal.md#acceptance-evidence).
Use restored map defaults (no explicit display), speed 32, message speed 2, mouth control and
view speed 0, F408/F700/F703, and the joined and active flags for that roster. Both native runs
used the same controlled campaign start, Dummy audio, DebugAutoVictory and actual mapped input.
Use the same observer and launch setup as the field cases above, with
`--private-campaign-start <start>`. Select `battle08-normal` (Confirm plus 3× Shift in eligible
automatic spans) or `battle08-skip`. The opening and Witch are bypassed by this explicit start.

- Map72 text 2470 at `cs-4aab6` displayed the mapped skip. Both runs reached Map73 text 2288
  with F408 clear and F508 set. Holding and echoing Esc preserved that token. Fresh Cancel in
  Map73 stopped at battle return before the queued Map7 warp. Both runs reached first control
  at (11,7) Up with F705 set and took one legal Up step to (11,6).
- At the sampled handoffs the runs agreed on flags, roster, resources, gold, item custody,
  RNG seeds/copy, actors' game positions, logical view and music cue/history. Native clocks
  sampled two ticks apart at 2288 and eight at castle control. Sprite receipt and music
  generation IDs also differed. A separate same-service-schedule engine pair finished on the
  same logical tick. Native wall-time or frame-by-frame equivalence remains **Unknown**.
- From the same Map72 start, the engine pair won through 67 player actions each, using legal
  movement, physical attacks or Stay and ordinary AI and combat receipts. To reproduce the
  action schedule, enumerate legal unoccupied destinations in row-major order. Among reachable
  attacks prefer the lowest current enemy HP, then lowest movement cost, retaining actor order
  for ties. Without a target the leader stays. Other members minimize Manhattan distance to a
  living enemy and then movement cost. Submit the ordinary preview path, action, target when
  needed, and confirmation. Both runs recorded eleven
  kill and gold awards, 1,070 final gold, a single join, F408 clear and F508 set before the Map73
  transfer. They agreed through the Map7 step on the carried actors, custody, flags, tick and
  RNG. The auto-victory pair kept zero gold and the original kill counts.
- The public outcome comparison starts `progression-outcome-victory` or `progression-outcome-defeat`
  through actual combat. It rejects story skip at the combat receipt and compares normal and
  skipped victory accounting or defeat recovery. The staging test ends the defeated-actor
  request before a second victory reading. At a before-battle shop, an earlier entry skip
  reached `service-owns-control`. The regression requires clean disarm, explicit Back, then a
  fresh request at the following reading.
- For `region-remap`, copy the authored `jaro-conversion` package into a disposable run and
  give the starting leader the existing controlled region position (0,5). Bind Cancel to Q
  as in `remap`. The native Jaro pledge advertised Q, executed both lines and the join through
  the round program, and yielded at the first movement selection. Held/echoed Q kept it there.
  After release, fresh Confirm opened the action menu. The engine test also holds a required
  camera completion and compares the ordinary and skipped appearance handoffs.

The first native pilot sampled an unmounted map, then a probe revision subscribed twice when
the retained board was reparented. Corrected passes reached all four samples without script or
adapter errors. Both private runs reported two ObjectDB instances at process exit. Initial
public outcome comparisons compared nested actor objects by reference. The corrected check
compares their serialized values. Explicit device unplug, audible hardware output and exhaustive
playthrough of all dialogue IDs remain **Unknown**.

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
