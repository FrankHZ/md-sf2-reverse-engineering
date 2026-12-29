# Battle Save/Continue verification

The [High-rigor persistence agreement](../application/battle-save-and-continue.md) owns the
product boundary. These observations support #1638: explicit save at settled player Movement,
real process exit, fresh title Continue at that turn and equivalent later play. They consume A's
engine and B's codec/store evidence; they do not replace those checks with another comparator.
Independent integration belongs to main-gate.

## Paid Mithril orders

**Confirmed with public managed fixtures.** [Order cases](../../tests/Sf2.Remake.Engine.Tests/MithrilOrderSaveTests.cs)
start with three Mithril, equipped word 178, 16,234 G and main seed `0x0000BEEF`.
Three HERO payments leave 1,234 G, `0x0501BEEF` and slots `[69,69,69,0]`. The pending
start has F80 clear. A separate ready start takes slot 1, leaving `[69,0,69,0]`.
Field, Church Record and Movement reads keep F80, F900, pack, both seeds and targeting.
Recapture reproduces the bytes. South or Confirm takes input. Collecting all three
returns the tested Focused field and mixed Normal/Hard battle to v11 and v15.
[Battle32](../../tests/Sf2.Remake.Engine.Tests/Battle32RulesTests.cs) covers retained
143 through paid retreat, field restore and reentry, plus Movement with legacy and modern
choices. [Region activation](../../tests/Sf2.Remake.Engine.Tests/BattleSaveRegionTests.cs)
retains the changed layout. [Returns](../../tests/Sf2.Remake.Engine.Tests/BattleSaveReturnTests.cs)
keep orders through victory, defeat and paid escape.

**Windows rollback check.** Under the [locked workflow](../development-and-verification.md#locked-net-workflow),
build the tests and a temporary console linking [LocalSaveStore](../../game/src/Persistence/LocalSaveStore.cs)
separately for the candidate and [predecessor](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/db1a22de44d70a30d98c8150b455525d7fc331de).
Use [CompositionSaveTests](../../tests/Sf2.Remake.Engine.Tests/CompositionSaveTests.cs)
`Capture` and `Definition` with `Original` via nonpublic static reflection. Validate
with `SaveRecordRestore.Restore`.
For slot 1, sequence 1 and Unix epoch, v1 and v8–15 matched the predecessor byte for byte.
In disposable stores write v8 then v16 and v9 then v17. A fresh candidate process loaded
each newer primary, reproduced the same bytes using the original header and accepted
South or Confirm with unchanged files. Use the selected actor for battle Confirm.

Pair each newer record with a matching older one in both file orders. The predecessor
reported `save-version` for the newer file. With the candidate, repeat using `Enabled`
for the newer record against `Original`. This gave `save-composition-mismatch`. In both
checks the matching primary remained readable when the other record was the backup.
Recovery and all three writes failed and both files stayed byte-identical. These checks
exclude native input, live smith conversations and selection of a new campaign.

## Journey targeting and rollback

[Session offers](../../tests/Sf2.Remake.Engine.Tests/EnemyTargetingSessionTests.cs) and
[save pairs](../../tests/Sf2.Remake.Engine.Tests/EnemyTargetingSaveTests.cs) cover the
[engine option](../application/enemy-difficulty.md#continue-and-rollback). Run those cases
with `CompositionSaveTests`, `NewGameSetupTests`, `SettledFieldSnapshotTests` and
`BattleSaveReturnTests`. Compare the next command after detached restore and the field
choice after victory, defeat or a paid exit.

**Four-difficulty managed check (#3032).** Build the managed reader and `LocalSaveStore`
separately at `d48e081af791077968d22a3070a28a96d909e17e` and the candidate. Use the
[Map40 preparation](host.md#difficulty-trial) with the registered pins and no mods.
Keep disposable v10/13, v11/14 and v12/15 pairs with identical slot and UTC header values.
In separate processes use each newer member as primary, then backup. The two-choice reader
reported `save-version` in all six cases and refused repair and all three write operations.
Both files stayed byte-identical. The current validator also protected an unknown next
choice and a mismatched mod list. Explicit checksum repair restored the valid v12 bytes.

A fresh configured `OpeningRestoreReader` accepted all six records. Advance succeeded
on the initial saves. A north step from Focused and Super entered Battle01 with the first
enemy's ATT 8 and 10 respectively from base 7. At Movement the v12 pair 1/0 and v15 pair
1/3 restored ally-2 at cursor 0, reproduced the bytes on capture and accepted Confirm.
The first probe expected a bound music cue before observation. The working route submits
`ObserveBattleMusic` with the battle map's looped cue before Apply and capture.
The [native trial](host.md#difficulty-trial) covers v13 Start, v14 field Save and a mixed v15 battle Continue.

**[Galam's return](../application/battle43-zeon.md#from-galams-victory-to-zeons-first-action).**
The [#3172 reproduction](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3172)
recorded `save-battle-story-busy` at Movement. For both original and continuous-voyage@4
use [AtStairs](../../tests/Sf2.Remake.Engine.Tests/Battle42OutcomeTests.cs) with F442,
Normal and a north step. In a controlled Battle42 v15 start put Bowie first at
(12,18), Galam at (13,18) with 1 HP and main seed 123. Restore in a new process,
choose Physical Attack on enemy-0 and confirm. Both scene palette waits rejected
capture. Deliver their matching presentations after logical completion.

Peter reached Battle43 Movement with 3,561 G and both field colors still black.
Query with MUSIC_FINAL_BATTLE, submit the observation and set Hard next. Normal
stayed active. The action menu refused saving. Cancel restored eligibility and
Stay passed control to Bowie. Separate configured `OpeningRestoreReader` processes
reproduced both actors' v15 saves byte for byte and accepted Confirm. EGRESS cost
8 MP and returned to Map56 with the same gold, F542 set and F543 clear. Field
capture first reported `field-visit-action-pending`. After [field services](../../tests/Sf2.Remake.Engine.Tests/MitulaReturnTests.cs)
settled, the field record round-tripped with Hard pending. Original selection
refused the @4 record with unchanged bytes.

The [connected and direct F443/F493/F542 cases](../../tests/Sf2.Remake.Engine.Tests/Battle42OutcomeTests.cs)
also check Super, the Blue Shaman's 129 ATT and pending Hard on Continue. The
[public loader cases](../../tests/Sf2.Remake.Engine.Tests/Battle43EntryTests.cs) keep
unfinished delivery, unequal colors, an ongoing transition and a stored blackout
ineligible. These are managed short starts. Native input and a continuous playthrough
remain outside this check.

**Two-choice baseline.** Build the three managed projects and
[`LocalSaveStore`](../../game/src/Persistence/LocalSaveStore.cs) from the current checkout
and separately from `c64fa04ad40edf75ed07617840f7eb4529e30819`. Keep the two readers in
different processes. With the same slot, sequence, UTC date, content and seeds, Normal
bootstrap, field and battle records matched byte for byte. On disposable outputs write
v1 then v10, v8 then v11 and v9 then v12. The older reader reported `save-version`,
refused recovery and all three replacement operations, and preserved both files in each
pair. Moving the extended record into the backup position also blocked replacement.

The current reader mounted each extended primary. An unsupported strategy or mismatched
campaign composition blocked recovery and replacement with unchanged files. Checksum
damage allowed explicit recovery of the original backup bytes. A separate configured
`OpeningRestoreReader` process continued a Focused v10 bootstrap and accepted
`AdvanceSimulation`. A separate process loaded two field choices and four battle
pairs from authored fixtures. A field step or battle Confirm succeeded with unchanged
slot bytes. These checks cover managed storage and session behavior. Host interaction remains with #3021.

## Method and reproduction

Reuse the owning worktree, configured private inputs, existing imported Debug project and registered
Godot installation. Load private/tool configuration in the launching PowerShell process and apply
the [locked SDK workflow](../development-and-verification.md#locked-net-workflow). Required inputs
are the accepted eighteen-map/seven-encounter world, six battle/static inputs, first encounter's
accepted battle-scene resources and title presentation. `OpeningRestoreReader` admits immutable
definitions without initializing party/growth. No world, WAV, installation or player save is copied.

Select a **new external disposable** `SF2_SAVE_ROOT` and namespace. Never use a player's files.
The bounded [native observer](../../game/probes/engine_battle_save_observation.gd) instantiates the
ordinary host and sends mapped keyboard events through `Input.parse_input_event`. Normal title
Continue, menu Save, confirmation and actual presentation consumers do the work. The observer does
not install a live snapshot or submit synthetic presentation/audio completion. Synchronous attach
observation captures `ReadPersistenceObservationJson` before the first input or automatic callback.
It reads actual input/state/projection/audio/error observations; no screenshots are used.

After the current configuration and protected Debug build, use a fresh ignored output directory:

```powershell
$env:SF2_SAVE_CASE = 'resume'
$env:SF2_SAVE_REPORT = Join-Path $runRoot 'native.json'
# For pilot/vertical/boundaries only: an explicitly controlled field approach file.
$env:SF2_BATTLE_SAVE_START = $controlledFieldInput
& $env:GODOT_BIN --headless --path remake/game --audio-driver Dummy `
  --fixed-fps 60 --resolution 1920x1080 --log-file (Join-Path $runRoot 'godot.log') `
  --script res://probes/engine_battle_save_observation.gd -- --input-settings $inputSettings
```

Select English, instant text and reduced flash for indexed input steps; `shape` also runs with
Chinese UI keys. Headless checks do not take the user's foreground. The observer uses bounded wall
time while waiting for detached work/native audio; fixed simulation frames alone can expire before
a real worker or mixer completes. Each owned process is bounded to 55 seconds and launched serially.
All stdout/stderr and explicit Godot logs remain worktree-local. Before rerunning, inspect completion
and preserve failed results. Do not kill unrelated native processes or shared services.

Controlled preconditions are distinct from the ordinary input proof:

- `pilot`, `vertical`, `boundaries`: the existing `StartPreVoyageLocalizationObservation` admits
  a New Game party at Map57 `(8,14)`, facing3, speed32, flags
  `0,1,2,32,33,34,66,80,401,451`. Ordinary battle admission, waits, native audio and player input
  follow. This is a controlled field approach, not natural title-to-tower reach.
- Seven `shape` slots: use the accepted `BattleSaveProfileTests` construction with the actual
  initialized encounter/route, complete active and retained roster and known settled context.
  Capture with the real finite API, validate with no-init restore, then publish through the shared
  store before startup. Each native process uses normal Continue, Save/return and its next action.
- `resources`: on the same admitted Battle01 definition, set Sarah's initial HP1, Bowie's HP6 and a legal queue
  starting Sarah, Chester, Bowie, then the remaining enemy entries. Preserve immutable deployment
  order, accounting, source loadouts, seeds, regions, flags and retained party. The native UI casts
  HEAL on Sarah, uses Chester's herb and saves after those real payments and queue consumption.
- `victory`/`defeat`: validated detached Battle01 inputs put the final live enemy adjacent to the
  current player at HP1, or put a live enemy next to HP1 Bowie with the other allies defeated and
  the enemy next in the queue. Actual attack/AI, death, award/outcome programs and return consumers
  run normally. `retreat` uses the admitted Battle02 Egress capability with Bowie acting first.
  These are focused controlled endings, not natural whole-battle reach or new capability admission.

Other cases are `busy-scene`, `native-history`, `overwrite-cancel`, `storage-fail`, `uncertain`,
`uncertain-close`, `unknown`, `backup-cancel`, `backup-recover`, `save-quit`, and `field-continue`.
For recovery/failure cases, prepare only new disposable namespaces with production-valid records.
Keep a valid backup, replace primary with invalid bytes or a checksum-valid future-version payload,
then drive the real menu. Hold `slot1.lock` with FileShare.None for a pre-publication error; hold
primary read-only without Delete sharing for a real Windows Replace-attempt uncertainty. Release
only this observer's file handle after the owned process exits. `uncertain-close` calls the existing
WM-close notification handler during publication; it is not a physical OS-close claim.

Resource scope is bounded: one existing approximately125 MB world per content admission, serial
processes, no acquisition/network/model cost or content cloning. B's seven payloads are18–22 KB,
no-init admission834 ms and process peak644 MB, within the existing3 GiB content budget. The native
cases retain selected samples only. Including failed runs, the initial C JSON evidence measured
35.7 MB; keep the slice's observation/log headroom within64 MiB and reassess before adding more
cases. No frame history, full-campaign replay, cache or compression platform is needed.

## Confirmed observations and limits

| Boundary | Actual result |
| --- | --- |
| Ordinary Save/return | Battle01 controlled field approach enters the real battle. Menu binds actual battle-context history, labels encounter/round/actor/time, confirms the selected slot and returns to the same usable Movement boundary. No forced cancellation or queued save. |
| Paid resources and restart | Native HEAL changes Sarah HP1→11 and MP10→7; Chester's herb changes inventory `[184,0,127,127]`→`[184,127,127,127]`. Save occurs with queue cursor2 at Bowie's Movement, Bowie still damaged at HP6, and earned EXP22/1 for Sarah/Chester. The uninterrupted suffix and genuinely fresh Continue have exactly equal finite payloads before first input and after eight legal Stay turns, including AI, resources, queue and next-round seeds. |
| Real termination | The resource control process PID36116 performs Save/return. A separate ordinary Continue process PID14408 chooses Save and Quit, verifies publication and exits0. New PID41776 uses normal title Continue. Its pre-input and suffix payloads match the control; final seeds are1449438157 and44813807. Repeated independent Continue produces the same state without another payment or award. These are native PIDs, not console-wrapper PIDs. |
| Existing seven shapes | Battles01–07 all mount, save/return and reach their next player input through the same code. Controlled admission retains9–17 actors and0–4 nondeployed members. This does not claim a natural continuous seven-battle replay. |
| Return and v1 | Focused actual Battle01 victory and defeat, and admitted Battle02 Egress, finish in usable field. Each writes v1 and is Continued in two fresh processes with identical pre-input field payloads, including party, position/facing, gold, flags and resources. No outcome replays on mount. Wider kill/drop/growth/poison and Angel Wing assertions remain A's engine evidence. |
| Real music history | An actual enemy attack changes Bowie's HP12→9 and pushes `MUSIC_ENEMY_ATTACK` over battlefield music and the prior attack history. The next real menu binds and saves that native stack. Region completion uses the new typed engine command in `BattleSaveRegionTests`; finite helpers remain refused. |
| Busy/preview/input | Nonzero preview refusal preserves revision/preview; real undo remains frozen while covered and completes only after closing. A committed HEAL scene freezes under the menu and completes naturally after return. Held Menu blocks a Confirm until release. Overwrite Cancel preserves progress and file sequence. |
| Failure/recovery | Real lock and Replace denial do not exit or mark new progress clean. Uncertainty blocks another write until read-only inspection and allows cancellation to the same live session. This also holds after cancelling the deferred close during publication. Future-version primary does not offer an older backup; corrupt primary offers explicit backup recovery. Cancel preserves bad primary bytes; recovery preserves good backup bytes and mounts the battle. |
| Localization/latency | English and Chinese save labels/choices use UI keys. Loading feedback is published before detached admission/publication; it remains cancellable for reads. No private content/cache or synchronous world admission was added to a gameplay input callback. These samples do not establish a latency guarantee on other hosts. |

The selected engine gate passes2220 tests with43 optional private skips; adapter and affected
PrivateAdmission/LiveInspection builds pass without warnings/errors. Exact clean-head planner,
CI, commands, bytes, PIDs, failure ledger and process state belong to the frozen slice handoff.
Earlier compile/probe failures remain retained: an invalid test API call, paused `Playing=false`
misclassification, overly short fixed-frame worker/mixer waits, and unsupported Battle01 discard/
Egress attempts. Those attempts were not counted as successful product input or expanded into new
gameplay capabilities. Battle02 supplies the existing admitted retreat proof.

**Unknown / not newly exercised:** physical focus/device and OS-close behavior on this save flow,
arbitrary resource corruption during candidate-view preparation, original timing/PCM position,
unbounded sessions, later campaign admission and public redistribution. Existing shared modal/input
and A/B rejection evidence is retained; it does not turn these unavailable native observations into PASS.

## Slot inspection

For the current [numbered history](host.md#numbered-save-main-state-and-input-checks),
hold a disposable primary 7 with `FileShare.Read` during a confirmed overwrite. After
uncertainty, Back → Load → Right → Back must leave 7 protected. Reopen Save, turn to 7
and confirm that Inspect is required. Deny reads on 7 during Inspect. Check its unreadable
row on 2/2 and the retained guard. Release the lock, explicitly inspect 7 and compare both
files to the baseline before retrying. Only a new, confirmed retry may rotate the primary.
Separately, move both disposable files aside during overwrite confirmation. Cancel must
report a changed selection and never switch to Create 7.

**Confirmed under controlled conditions ([#2876](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2876)).**
Use the [numbered save observer](../../game/probes/numbered_save_review.gd) helpers with a disposable
Map3 start, English and explicit F10 Menu. Save slots 1–7. On Windows keep slot 7 open for reading
with `FileShare.Read` during overwrite. At `7600d3a4`, Back → close request → Inspect showed only
1–6. Back → close then offered ordinary Quit.

With the fix, Back → Load → 1–6 → Back still blocked exit and retry of 7. Slot 6 could save.
Inspect selected 7. A `FileShare.None` read denial showed an unreadable row and retained protection.
After release, inspection showed the original record. Explicit retry rotated its exact bytes.
A held writer lock allowed explicit retry without inspection. Denied New Game and backup promotion
kept the live session. Only explicit recovery installed the intact backup. A close notification
during explicit-file publication retained the guard, including with a different embedded slot.

A short controlled mount stopped the castle caller at the completion wait after a denied
explicit-file overwrite. At `5f252f4f`, close → Back lost the NoDestination choices. The corrected
menu guards Quit and restores Inspect and Quit after Back, denied read and successful inspection.
The same session, wait and revision survived each return. Only explicit completion inspection
advanced the revision. Quit exited after reconciliation and in the no-pending control.

In a disposable Debug build only, failing final readback after Move showed the new record on
inspection. Throwing at the attempted Move before installation showed Empty. Neither case retried.
These headless Godot observations use host input and close notifications. Physical OS close and
natural disk failure frequency remain **Unknown**.

**Confirmed in a disposable Debug build ([#2899](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2899)).**
At `24174b4f`, all six `completion.*` lookups returned the resource fallback in both languages.
In headless Godot, prepare and publish `en` and `zh-CN` in turn. For each completion result except
Pending and Confirmed, compare the zero-argument `GameText.Get` result with the loaded PO message.
After registration all twelve matched, with the requested locale and no fallback reason.

For the panel check, use a disposable `--save-output` and the controlled Map3 start. In the temporary
observer, set an ending completion wait and mark the output pending inspection. Let the host deliver
NoDestination. In both languages, close request → Back and close request → Inspect → release Confirm
→ Cancel during loading restored the same localized message and Inspect/Quit buttons. Session, wait,
revision and pending protection stayed unchanged. Explicit Inspect on the completion panel advanced
the revision once and retained the message. The other five results were checked at lookup only.

### Campaign composition

The #2985 and #2999 checks below use the historical tunnel pair and its v1 script.
For the village build see [both crossings and foreign slots](../evidence/dwarven-village-voyage.md#rollback-and-slot-protection)
and [native mismatches](../evidence/dwarven-village-publication.md#debug-and-save-locations).

**Confirmed on Windows ([#2985](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2985)).**
Use a disposable directory outside Git for each [controlled read](../content/modding-design.md#read-the-private-pair-internally).
Run the Release adapter's managed methods with one `OpeningRestoreReader` definition per process.
Use the reviewed empty list, the enabled voyage and the ordinary installed world. Bind each definition
to [GameRoot.ValidateRecord](../../game/src/Entry/OpeningPersistenceHost.cs) and give that validator to
[LocalSaveStore](../../game/src/Persistence/LocalSaveStore.cs). Cross the two composed New Game
records with an unmarked control made by encoding the enabled data with the legacy profile and no
composition. Repeat with numbered slot 7 and an explicit output (embedded slot 11). For a direct
seed, decode with `ReadSeed` and restore against the independently admitted definition.

| Files or action | Observed result |
| --- | --- |
| Mismatched primary, matching backup | Page and read returned `save-composition-mismatch`. No continuable primary, overwrite, displaced copy or recovery. |
| Mismatched backup | A matching primary remained readable. Missing, damaged and normally replaceable primaries remained protected. No rotation or promotion. |
| Matching pair | Empty-slot write and second write succeeded. Sequence advanced to 2 and the backup held the exact first record. A foreign candidate failed validation. |
| Replace the backup after inspection | The old choice failed comparison. Write and recovery returned `save-record-changed` for a foreign replacement. A different valid matching backup also stopped a stale write. |
| Missing or malformed primary, matching backup | Inspection left both paths untouched. Explicit recovery copied the exact backup, preserved it and restored a session accepting `WaitAtInput` at revision 4 → 5. |
| Same composition, changed rule revision | Only the ordinary `save-incompatible` control qualified for confirmed replacement. Publication preserved the displaced bytes separately and retained the backup. |

Compare directory names and every file byte before and after each refusal. With the normal lock from
the first save, all 144 refused writes and recoveries left identical directories. On a separate
explicit pair without a lock, inspection created nothing. Calling Write directly despite the block
created only the empty `.lock` used to serialize writers.

For English and Simplified Chinese, supply the tracked PO rows to the managed `GameText` lookup.
The real mismatch reached `Label`, `SlotStatus` and `Explain`. Both languages identified incompatible
content or rules, confirmed file retention and formatted the backup and protected-slot messages.
In the host source, `ShowHistory` checks `WriteError` before Save confirmation or New Game naming.
The mismatch reaches `ShowBlockedWrite` and never qualifies as an incompatible-primary overwrite.
Native UI, launch selection and historical player files were outside this check.

#### Entry and mismatch text

**Confirmed on Windows ([#2999](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2999)).**
Use the [isolated Debug factory](../evidence/voyage-mod-journey.md#reproduce-the-controlled-entry)
with the reviewed pair, the four registered roles and a fresh disposable profile per launch.
Import both PO files. In the temporary observer, verify the loaded module and readers in process,
leave the debug port off, skip the opening and start at the entry menu. Inspect the visible
`EntryHint`, slot message, buttons and detail in Original at 1080p with Dummy audio.

Encode a prepared New Game with seeds 1 and 2. For each disposable variant set its embedded slot,
change only the compatibility fields below and rebuild the envelope checksum. Keep normal lock
files. Run with the empty selection in English and the enabled selection in Simplified Chinese.

- Entry and Continue showed the reviewed base with “No Mods” or `continuous-voyage@1`. A separate
  uncomposed English launch retained “Normal difficulty” and the ordinary Continue prompt.
- Swap the two compositions. Slot 1 had a foreign primary and matching backup. Slot 2 reversed
  them. Slot 3 had only the foreign backup. Continue attributed each mismatch to its file.
  Slot 2 restored through `SaveRecordRestore`. New Game identified its protected backup.
- Slot 4 used the legacy profile without a marker. Slot 5 used a changed digest at version 1
  or an explicit version 2. The rows distinguished these cases. Slot 6 combined an invalid
  ID with an unknown backup profile and showed only the existing safe errors.
- Write and recovery refused all six pairs in each run. File names and bytes matched before
  and after. With `--load-save` (slot 11), both directions showed current and required content.
  Changed bytes produced “Same Mod version, different file.” The legacy control advised
  “请用存档时的游戏版本和内容重新打开。” The invalid ID stayed hidden. Each seed was unchanged.

Entry runs logged two ObjectDB instances at exit, including the uncomposed control. No screenshot,
physical input, exported build or story replay was used for this text check.

## Exit warning attribution

**Confirmed, bounded current comparison:** verbose Save and Quit exits0 with exactly one
`AudioStreamWAV`/`AudioStreamPlaybackWAV` pair, each refcount1. The same `resume` input in separate
processes gives three such pairs both when retaining observer references (PID3088) and when clearing
`view`, immediately freeing the actual host and clearing `host` before Quit (PID44772).
Pre-input and suffix semantic payloads are identical in that pair. No Node is listed as leaked.
There is no GC, mixer delay, log filtering or delayed gameplay completion in this diagnostic.

**Inferred:** these current WAV/playback warnings are consistent with the existing
[F8 native audio teardown boundary](../godot/audio.md#resource-lifetime-and-shutdown), and do not
depend on the observer retaining host/view references. This narrow comparison did not establish a
new host-node lifecycle leak. It does not identify the native mixer ownership of every pair.
Earlier non-verbose2/6-instance logs and later variable4–12 counts retain **Unknown** per-object
attribution; do not retrospectively relabel them. All original logs remain. Exit0/semantic success
does not mean clean shutdown or leak-free long-term play; no broader cleanup audit was performed.

## Options Quit caller (#1651)

The bounded adapter addition uses the existing High A/B/C persistence contract with Standard entry
scope. The actual-input observer is
[`engine_battle_quit_observation.gd`](../../game/probes/engine_battle_quit_observation.gd), extending the
existing save observer's input/persistence helpers. It waits for the actual attach signal before
reading a battle projection. No new fixture generator, store, gameplay setter, screenshot or
seven-battle replay is used.

After the same private/tool configuration and affected Debug adapter build, select a fresh external
disposable namespace under the configured save root and fresh ignored output. Reuse the registered
world/scene/entry and the existing controlled Map57 approach described above. Set `SF2_QUIT_CASE`
and `SF2_SAVE_CASE` to `entry`, `unavailable`, `storage-fail`, `uncertain`, `save-quit` or `resume`,
`SF2_SAVE_REPORT` to the output JSON, and `SF2_BATTLE_SAVE_START` to that controlled field input.
Launch the same installed project headless with Dummy audio, `--max-fps 120`, 1920×1080, explicit
`--log-file`, `--script res://probes/engine_battle_quit_observation.gd` and the existing English,
instant/reduced-flash `--input-settings`. `unavailable` adds the existing authored `stone-court.json`
package. Remaining cases use ordinary title Continue from a disposable copy of `entry`'s actual
slot1 record; `resume` uses the actual `save-quit` output. No player profile is read or written.

For `storage-fail`, hold this new namespace's slot1 lock with FileShare.None. For `uncertain`, hold
its existing primary read-only without Delete sharing to deny actual Windows Replace. Keep each
handle until that owned process exits. These reuse the existing failure mechanism, not new fault
machinery. Each process has a50-second observation/55-second wrapper budget; six passing finite
cases take approximately2–5 seconds each on this host. Retain selected samples only, with16MiB
headroom for this caller slice and the existing3GiB content-admission budget; no acquisition or
world copies are required.

**Confirmed bounded remake observations:**

- Actual Movement B → free cursor → empty-ground C → Options Quit opens both existing slots.
  Inspection browsing remains pure until explicit Save publishes real native music. Slot Cancel
  returns to the same Quit focus/cursor/actor with the updated revision, without staling inspection.
- Both slots publish real v2 files. Each Save/return preserves the complete finite progress payload;
  held Return confirmation blocks a second action until released. Occupied-slot overwrite Cancel
  returns through slots to Options, preserving exact bytes. B then restores cursor and Movement.
  Existing host Menu inspection pause stays pure; nonzero preview still refuses Save.
- Real lock failure reports error/Back; real denied replacement reports uncertain Inspect/Back.
  Neither exits nor changes primary bytes. Back restores the same live Options and both RNG seeds;
  another Quit cannot retry uncertain publication. Inspect reads Continue slots and Cancel returns
  to that same caller. Read-only inspection does not publish or mount a replacement.
- Actual Options Save and Quit increments sequence1→2 and exits0 only after publication, with exact
  prior bytes retained as backup. A fresh PID uses ordinary title Continue; its complete pre-input
  finite progress equals the saved-and-returned control. Wider matched gameplay suffix and seven
  battle-shape/restart evidence remain C's accepted observations above.
- Standalone authored content remains unavailable for product saving. Quit shows the real existing
  error, Back restores Options, and gameplay revision is unchanged. No admission guard was relaxed.

Exact heads, local commands, PIDs, byte/payload comparisons, selected committed plan/CI, failed
attempts and process completion belong to `local/issue1651/HANDOFF.md`. The first entry observation
completed failing because the reused slot page retained overwrite's Cancel callback; restoring its
ordinary handler fixed the return. A later observation's gameplay assertions passed but reading a
not-yet-attached battle projection emitted errors, so that run is not acceptance. Waiting for actual
attach fixed the observer; all six final runs completed without script/native errors.

Some connected private runs emit the existing2–4 ObjectDB-instance warning on exit. Per-object
attribution for these new nonverbose logs remains **Unknown**, under the retained exit-warning
boundary above; exit0 is not clean-shutdown acceptance. Physical OS focus/device/close, exact original
option ordering/pixels/timing and human/aesthetic acceptance are not newly claimed.
