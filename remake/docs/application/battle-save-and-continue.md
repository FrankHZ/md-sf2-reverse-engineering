# Battle Save and Continue / 战斗保存与继续

## Agreement and delivery boundary

**High rigor; [#1618](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1618).**
The authorized outcome is explicit Save during a battle, process exit, then Continue in that same
battle with equivalent subsequent gameplay. Silent loss, duplicate payment/rewards and a plausible
but different RNG continuation are unacceptable. High rigor controls recovery and staged acceptance;
it does not require a snapshot platform. This document owns the accepted staged implementation
contract. A implements finite in-memory continuation, B the versioned codec/shared store, and C
connects ordinary host Save/Continue with the bounded native observations below. Independent
integration remains main-gate's responsibility. The current
[opening lifecycle](opening-session-lifecycle.md#implemented-savepoint-boundary)
continues to own delivered field savepoints and the common storage/entry rules.

The admitted boundary is **an unfinished battle at settled player Movement input, at the actor's
committed origin, after all prior work has completed**. Save preserves the current queue entry;
Continue returns to that actor's Movement input, not battle entry or the beginning of the round.
Use the shared manual save history. Offer Save and return to play, or explicitly Save and Quit;
Continue is reusable, not a consumable suspend file. This is a remake UX choice within the user's
authorization. There is no save during arbitrary animation, autosave, cloud, original SRAM import,
event log, predictive simulation, or later campaign admission.

The implementation target is the currently admitted connected campaign's battle/return routes.
Stage the first vertical proof in Battle01, then admit the remaining existing routes after the same
restoration checks; do not hardcode a particular round, actor or reference sequence as eligibility.
Standalone diagnostic battles with unknown progress or no field return are not silently converted
to product saves. Additional gameplay capabilities remain owned by their existing issues.

Design acceptance requires the boundary, reader-backed state disposition, compatibility/failure
policy, fresh-process acceptance matrix and bounded implementation ownership below. Implementation
acceptance requires the checks below to pass; serializing successfully is insufficient. Main-gate
owns review, implementation dispatch and integration. No unresolved product choice blocks this design.

## Implemented Domain/Application boundary (A)

**Confirmed in the remake; [#1636](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1636).**
`GameSession.QueryBattleSave`, revision-bound `CaptureBattleSave` and detached `RestoreBattle`
consume [BattleSaveData](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleSaveData.cs) and
[BattleContinuationData](../../src/Sf2.Remake.Domain/Battles/State/BattleContinuationData.cs).
The settled field API remains separate. Battle recipe revision1 uses the existing package,
gameplay, rules and field-compatibility identity plus a distinct battle recipe revision.
The immutable admitted scenario owns encounter definitions and the map/ordinal return route;
the payload carries live actors, queue/cursor, both seeds, AI/region state, death credit, custody,
semantic physical aliases and the retained party/story/music context needed by future readers.
Nullable typed operands distinguish absence or unknown from zero. B must encode explicit presence
without relaxing the disk contract's prohibition on JSON null.

Query/capture validate a detached candidate without consuming input, RNG, region work or rewards.
Restore validates the saved finite values against admitted definitions, reconstructs them directly,
and compares them against the reconstructed values to reject implicit constructor normalization.
Only pure movement preview is recomputed. No new-battle initializer, queue generation, story entry,
reward replay or speculative next action runs during restore. A fresh session ID, revision and
observation sequence replace process-local identities; the saved current queue entry remains current.
The reconstruction and comparison are specific to this contract, not a general snapshot system.

Admission requires a connected New Game route, complete active/retained roster and accounting,
known required AI/return resources, completed prior work and known ordinary looping battle music.
The saved player binding must support the intermediate battle map, resolved live egress (including
the declared defeat fallback) and special defeat destination. Population allocation requires
`entity-0`; plain authored return maps retain their supplied player ID. Only these destination maps
and their declared setup alternatives constrain the binding, because outcome programs and entry
can change setup flags before rebuilding. Admission does not execute those programs or inspect
unrelated maps. Invalid bindings reject before a replacement session is published.
Unknown death credit stays distinct from known-no-ally; a poison-capable encounter requires known
credit. Semantic visual aliases/old physical slots are retained when present; absence is not
replaced with actor projections. The [defeated field staging consumer](pre-voyage-campaign.md#galam-escape-through-battle06-first-control)
builds its own entities from combatants/population and permits absent battle-story visual tables;
supplied tables and actual battle-story alias readers retain their validation.

Reproduce actual behavior with `uv run sf2 verify engine`, or the narrow engine-test filter
`FullyQualifiedName~BattleSave|FullyQualifiedName~BattleEndPositionTests|FullyQualifiedName~DefeatedContextTests`
using the [locked SDK/environment workflow](../development-and-verification.md#locked-net-workflow).
`BattleSaveContinuationTests`, `BattleSaveEligibilityTests`, `BattleSaveProgressTests`,
`BattleSaveRegionTests` and `BattleSaveReturnTests` cover pure/stale/busy admission, real movement
return/undo delivery, changed actor/order, duplicate/dead queue entries, zero/high-bit seeds,
next AI/round draws, promoted orders, paid healing/items, committed equipment/discard, kill/drop/EXP,
poison credit, region-script once flags, visual aliases and repeated restore. Focused legal victory,
defeat and Angel Wing suffixes compare carried resources/return operands and use the settled field
snapshot after return. `BattleEndPositionTests` runs defeated
Begin/Resume/death/outcome with and without a battle visual table; invalid supplied aliases still fail.

With registered private inputs, `BattleSaveProfileTests` reads the existing seven-encounter world
once, uses actual initialized definitions and explicitly known settled story/music context, then
compares the next legal turn. This is engine admission/continuation evidence, not natural campaign
reach or native restart. The local representative run covers 9–17 actors and 0–4 retained allies;
capture plus detached restore measured 24.72 ms for the first case and 0.39–0.83 ms thereafter,
excluding content admission, encoding and disk/host work. No media copies, traces or new acquisition
are needed; the existing world reader dominates memory. B records measured encoded size and peak memory
with the real codec/store under the resource limits below.

Entering a region script invalidates music history. `BattleSaveRegionTests` submits C's typed
`ObserveBattleMusic` only after actual program completion, then saves/restores and continues the
next round without replaying the region. Unknown history still rejects. Finite music/interpreter
continuation, later campaign content and arbitrary saves remain outside admission.

### Shared snapshot boundary

The [field snapshot path](opening-session-lifecycle.md#unified-settled-field-snapshots) uses the
same durable recovery policy as battle. Both modes capture one stable revision, validate admitted
content and reconstruct detached state before attachment. They share the strict envelope, slot
publication and readback, knownness rules for carried progress and the title history. Reuse the
compare-after-reconstruction approach of `BattleRestore.Build` in the new field path.

`BattleSave.RequireStable` specifically requires the current queued actor at the committed origin,
an empty Movement selection and completed prior work. Its route context stays live in
`SavedBattleStory` and the map/ordinal in `SavedBattleRoute`. Queue/cursor, tactics/regions, timed
stats, death credit and battlefield visual slots belong to `BattleContinuationData`. The next legal
battle input consumes this state. The field visit instead owns working map cells, the loaded
bindings, physical cast and ambient work. The
[settled field candidate](opening-session-lifecycle.md#implemented-settled-field-candidate)
admits the visit after outcome control returns. The
[engine victory controls](../../tests/Sf2.Remake.Engine.Tests/BattleSaveReturnTests.cs) compare
the next ordinary movement after detaching the returned visit, including berth-bearing walking,
and verify the current landing remains independent of the prior return anchor and the Egress
register.

A battle stores the frozen [enemy targeting](enemy-difficulty.md#continue-and-rollback)
in `battle.options` and the return choice in `story.player`. A next choice of 2–5 requires
v15 with both operands, even for active legacy Normal (0) or Focused (1). Legacy pairs
containing Focused use v12 and two legacy Normal choices use v9 with both members omitted.
Restore rebuilds the queue and policy directly. Only a fresh entry consumes the return choice.

In v14 and v15 the retained enemy and live board enemy at slot 143 each carry `superBase`.
Older records imply false. Validate the entry binding and current actor separately. Joined
Battle32 can inherit a different base rule until a successful reset. Use the recorded rule
after a drop even if the equipment cap made the initial ATT identical.

Versions 9, 12 and 15 require a [stack list](caravan-services-design.md#save-compatibility-for-stacks) and
an explicit `hasClassTerms` flag. It keeps the existing timed status and refresh operands.
Readers still accept the base-class v2, explicit-class v4, timed v5 and layout-bearing v7 shapes. Continue checks the installed save identity
and exact roster before publishing the saved actor partition and retained allies. Return routes and
the battle's optional prior field `SaveAnchor` remain part of the current battle contract.

A settled map-backed battle compares all 4,096 live words with a fresh layout built from
the saved map, flags, crop and placed leader. Equal words omit `layoutWords` in v9, v12 and v15. Otherwise
the writer stores the unsigned word array. Continue installs these words directly and returns
the saved queued actor to Movement. A region wait is busy. Stored layouts require a bound map
and exactly 4,096 valid words. V7 requires this field and earlier versions exclude it.
The connected region test reads v2, applies a live copy, verifies both v7 and v9 layouts and
compares the next Stay in detached and uninterrupted sessions.
[Region save case](../../tests/Sf2.Remake.Engine.Tests/BattleSaveRegionTests.cs)

## Continuing across historical opening rosters

**Historical through [the pre-retirement tree](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/43ada325c14b860cb10aa219e4d6179986b36f44).**
The section records the prior behavior and its observations. Current Continue refuses a lower
roster revision with otherwise matching save identity as `save-version` before restoring actors.
An unrelated identity mismatch retains its existing incompatible-content diagnostic. An older
record with the complete current identity and operands is indistinguishable and retains ordinary
validation.

Gameplay revision 4 of the private SF2 opening uses `Compatibility.RecipeRevision` for the
roster in field and battle records. The record format version is separate.
The battle continuation itself still uses `BattleRecipeRevision = 1`.

| Roster revision | Complete member IDs | Last encounter in that package |
| --- | --- | --- |
| 1 | 0–6 | Battle08 |
| 2 | 0–8 | Battle10 |
| 3 | 0–9 | Battle13 |
| 4 | 0–10 | Battle19 |
| 5 | Previous plus Elric (13) | Battle23 |
| 6 | Previous plus the Creed offers (14–17) | Battle23 |
| 7 | Previous plus Janet (18) | Battle24 |
| 8 | Previous plus Rohde (11) | Battle25 |
| 9 | Previous plus Higins (19) | Battle26 |
| 10 | Previous plus Rick (12) | Battle26 |

Legacy battle v2 writers stamped the first five roster shapes as revision 1. For those records,
Continue recognizes the exact union of deployed and retained IDs and checks the encounter against
the historical package. A legacy eleven-member record is limited to Battle13. A valid checksum, matching provenance, rules and gameplay identity are
still required. A record with a hole, unknown shape, or a missing member claimed by a joined
flag, active flag or custom name fails. Field saves also check their explicit active list.
An old v2 record with an exact historical prefix can be indistinguishable
from a later legacy record whose entire unclaimed suffix was removed and checksum recomputed.
New captures bind the actual roster revision and reject that truncation.

Continue appends missing members to the field party or to the battle's retained party. Each
expansion runs the ordinary starting growth of just its new members using a fresh copy of
the saved main seed. This reproduces the historical one-step upgrades. A restored revision 9 slot
gains Rick's initialized record without setting F12 or F44. The [Rick chapter](hassan-rick-recruitment.md)
covers pre-upgrade Battle26 and Pacalon field slots through native title Continue.
Existing members retain all progress. Both gameplay RNG words and the live battle queue carry
through the restore.

**Confirmed** with the real Battle01 and Map58 slots identified in the
[historical audit](../evidence/polca-raft-engine-save-audit.md#save-and-restore-observations).
In the same v2 slot, the seven- and eleven-member worlds resumed ally 2 in round 1 at cursor 0.
Confirm, Stay and Confirm through `GameSession.Submit`, followed by the pending presentations
and automatic turns, both reached ally 0 at cursor 3. The full queue, actors, inventory, gold
(60), original four retained records and story matched before and after. Main RNG stayed
804498381 and thinking RNG advanced from 305397760 to 20185088 in both worlds. The four new
records stayed off the battlefield. For Map58, restoring and recapturing through each world in
the table gave the same final encoded record as a single 7→11 upgrade, including all eleven
members, 2,806 gold and RNG words 1507850002 and 1508940441. The current Battle13 return
and pre-boarding field slots also round-tripped byte for byte.

To reproduce with the pinned historical implementation, use the audit's sample and world selections with `OpeningRestoreReader.Read`,
`OpeningSaveJson.ReadRecord` and `SaveRecordRestore.Restore`, the title Continue reader path.
Keep slot, sequence and timestamp fixed when comparing recaptures. Use the engine test filter
`FullyQualifiedName~HistoricalSaveRosterTests|FullyQualifiedName~BattleSave` for public behavior
checks. The private comparison exercises the command and persistence entry points in a separate
.NET process. The native title UI and disk replacement observations belong to the
[battle save verification owner](../verification/battle-save.md).

### Historical battle source-slot partition

**High rigor; [#2295](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2295).**
The supported historical roster must restore a usable battle, including ordinary area healing,
without moving retained members onto the board. Scope is the immutable deployment/source-slot
copy and its existing restore consumer. No save version, source-slot validator, roster growth,
spell rules, scene content or host lifecycle changes are needed. Acceptance covers the original
failure, source faction/order, unchanged saved values and both RNG words, current records,
ordinary recovery and cold Continue/resave. Independent integration remains required.

**Confirmed in the remake:** the published #2291 `old-aura.json` (the #2273 recipe10 Battle26
record) reproduces `aura-source-slots` on accepted base `ae2fe1b8`. Continue succeeds, but the
White Ring choice is disabled before commit. The record has20 allies/15 enemies; the current
complete buff-v1 definition has45 deployments. `BattleRestore.Build` correctly retains the
saved35-actor battle and upgrades the other10 allies into retained party. Its `WithDeployments`
copy formerly kept all45 source mappings. The baseline observation contains only the
`action-choice` event, with no payment, wear or recovery. The existing
[presentation finding](../godot/spell-presentation.md#supported-historical-aura-partition-defect)
retains that discovery; this section owns the compatibility correction.

`BattleDefinition.WithDeployments` now materializes its replacement rows once and asks
`BattleInitializationDefinition.ForCombatants` to retain only source mappings whose actors
remain in the partition. It preserves the original slot keys, values and enumeration order,
regions/programs, formation, AI points (including the point after the table) and source enemy
count. It never synthesizes a mapping for an added actor or renumbers a retained one.
Unchanged membership reuses the original initialization. The audited production callers—class
resolution in turn start/restore, repeat enemy binding, growth and field equipment preparation—
replace definitions under the same actor identities, so retain their complete mapping.
`BattleRestore.Build` continues to own partition selection and all saved-value validation.
Area AURA, party recovery items and radius cure share `HealingTargetRules` source-slot checks;
those checks remain unchanged. Source mappings are encounter metadata, not an extra saved roster.

**Confirmed:** `BattlePartitionTests` covers a reduced partition's original keys and ordered
AURA/cure recipients, unchanged-membership copies and refusal of a new unmapped actor.
`HistoricalSaveRosterTests.ExpandedContentRestoresSavedBattleSlotsAndKeepsNewMembersRetained`
restores an old record against a larger encounter, compares the complete battle continuation
(including both seeds/queue) and every existing retained record, and checks new members remain
retained. Existing historical and healing behavior tests cover the surrounding consumers.

**Confirmed by bounded native input/state observation:** with the published complete buff-v1,
`engine_battle_partition_observation.gd` continues the unmodified old record from numbered history,
saves it, selects White Ring normally, delivers AURA2 in slot order
`0,1,4,7,9,11,15`, returns to ordinary control and saves again. There is one `rng-item-wear`
draw and zero MP payment; Sarah's action recovery is10→25 before later end-turn recovery.
Initial resave preserves the entire decoded `battle` object exactly; the only story difference
is the existing roster upgrade's retained-player list. The saved partition stays35 actors with
10 retained allies. A second process continues the post-action slot, compares the complete
captured progress, saves again, and produces identical decoded `data` (header sequence/time
excluded). The published current recipe11 `aura.json` independently passes the same ordinary
action/save route with45 actors and no retained allies. No player save was read or written.

The observer reuses the existing recovery probe and persistence read API. Save preparation
records actual audio history through `ObserveSaveMusic`; the probe permits only that field to
change before publication and compares the entire synchronized progress after publication.
It does not weaken battle/party/RNG comparison. Cold Continue compares the whole saved progress.
The observations claim remake state/input behavior, not original hardware timing or aesthetic
acceptance. Some successful processes retain2–6 ObjectDB shutdown warnings under #1716.

Reproduce the baseline on the named accepted base with the published #2291 `Boot.ps1`
(`-Case aura -Seed old-aura.json`) as described in the presentation owner. For the corrected
native route, build the adapter Debug configuration with the
[locked SDK workflow](../development-and-verification.md#locked-net-workflow), then stage that
published review into this checkout's ignored `local/issue2291-reproduction` using Boot. Its
`Run.ps1` is the input-selection authority: complete buff-v1, opening2252, witch2255 and
catalog2266 remain separate. Make a local copy of Run for this observation with these exact
changes; do not modify the published review:

1. Replace script `engine_equipment_recovery_observation.gd` with
   `engine_battle_partition_observation.gd`. In Run's generated settings object, explicitly add
   `bindings = @{ menu = @{ keys = @('F10'); buttons = @(); axes = @('RightX+') };
   cancel = @{ keys = @('Escape','X'); buttons = @('East'); axes = @() } }`.
   Use `ConvertTo-Json -Depth 8` when writing this nested settings object.
   These are the installed bindings used by the original observation, now independent of
   changing defaults under #2287. The probe checks the installed Menu/Cancel keys before Save;
   this is a review configuration, not a production input change.
2. Before process launch, copy the selected seed to a fresh disposable
   `$SaveRoot/$Sample/sf2-opening/slot1.json`, refusing an existing namespace. Remove the
   `--load-save` option and its value from the Godot arguments. This exercises title Continue
   against that numbered slot. Preserve the script's60-second process bound, settings,
   environment selection, explicit working directory and isolated logs/TEMP.
3. Run `-Case aura -Seed old-aura.json`, then separately `-Case aura -Seed aura.json` with fresh
   sample names. Both must report `passed: true`; retain `native.json`, `console.log`, `exit.txt`
   and the disposable slots. The probe's `restoredProgressSaved` and `afterActionProgressSaved`
   samples contain the exact comparison values.
4. Copy the first run's post-action `slot1.json` into local review scratch as `cold-aura.json`.
   Write its `afterActionProgressSaved` sample as a JSON file and set `SF2_PARTITION_EXPECTED`
   to that absolute path, plus `SF2_PARTITION_SAVE_ONLY=1`. Run with `-Seed cold-aura.json`
   in a fresh namespace. Compare the original and cold-resaved envelopes' decoded `data`.
   Clear both environment switches before another action run.

Budget each native case at60 seconds with one copied record and bounded JSON observations;
no content production or broad campaign replay is required. All private inputs are available
from the registered published review even when the producer's scratch is absent.

Completed failures are retained: `old-baseline-2295` refused ordinary target selection;
`ReducedPartitionKeepsOriginalSlotsAndOrderedAuraRecipients` failed8 expected versus9 source
slots before the correction. `old-fixed-2295` completed the action but its first observer compared
pre-synchronization audio history against the saved history; `old-fixed-b-2295`, `cold-2295`
and `current-2295` passed the corrected boundary. The first added historical test compile used
the nonexistent `ScenarioDefinition.Id`; using its actual `Package` property fixed that error.
These are distinct from the original compatibility failure. The explicit-binding follow-up's
`bound-old-2295` first wrote truncated nested settings with PowerShell's default JSON depth and
failed startup (the inherited probe also reported a null panel). `-Depth 8` corrects the launcher;
`bound-old-b-2295` and `bound-cold-2295` pass, with complete restored/action progress identical
to the prior successful observations. Reproduction outputs remain ignored.

## Implemented versioned codec and shared storage (B)

The [original store acceptance](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1637)
introduced the shared codec and transaction boundary. The current [SaveRecord](../../src/Sf2.Remake.Content/Persistence/SaveRecord.cs)
variants are New Game bootstrap, field visit and battle. Use `OpeningSaveJson.ReadRecord` and
`WriteRecord`. The bootstrap retains its property order and checksummed payload.
The [reader and writer cutover](opening-session-lifecycle.md#reader-and-writer-cutover) lists
currently supported formats. Reading never rewrites a file.

Version2 has required
`formatVersion`, `slot`, `sequence`, `savedAt`, `kind: "battle-player-input"` and `data` keys.
[BattleSaveWire](../../src/Sf2.Remake.Content/Persistence/BattleSaveWire.cs) maps only A's finite
battle/story progress, with no CLR type discriminator, path, definitions or computed view property.
Version 2 requires all keys, including names. Every nullable operand is explicitly
`{"present":false}` or `{"present":true,"value":...}`; unknown death credit, known-no-ally credit,
zero and absence remain distinct. No JSON null is admitted. Custody flags must already be distinct
and sorted; duplicate deal identities reject before their constructor could normalize them.

The existing base64/SHA-256 envelope checks the exact decoded payload bytes. The 1 MiB encoded-file
and depth32 limits, duplicate/unknown/missing-key rejection and UTC/slot/positive-sequence header
checks also apply to [field v6/v8/v11/v14](opening-session-lifecycle.md#reader-and-writer-cutover). After envelope/checksum validation, the untyped top-level version
and the battle kind or v1/v10/v13 bootstrap recipe are classified before typed payload binding or null/key inspection of that payload.
Unknown versions/kinds produce `save-version`/`save-kind`, even with unfamiliar/null payload data;
they do not become a malformed old payload eligible for downgrade. Invalid JSON or excessive depth
still rejects at the common bounded JSON reader.

`SaveRecordRestore.Restore` dispatches to the New Game, field or battle restore, using
only the caller's admitted definitions/rules. Reuse `OpeningRestoreReader` for configured private
content: its `initializeParty:false` path calls the existing `PrivateBattleContentReader.Definitions`,
not growth initialization. No battle entry, AI, round generation or route program runs. The payload
selects no input file or rule implementation. Failed admission returns no mountable session.

[LocalSaveStore](../../game/src/Persistence/LocalSaveStore.cs) accepts v1/v10/v13 New Game bootstrap, settled field
and battle records with one validator. All use one slot lock, sequence calculation, same-directory temp,
WriteThrough/flush, validated temp readback, atomic Move/Replace and validated final readback.
Readbacks also compare exact bytes, in addition to sequence; this is an inexpensive transaction
check. Recovery rereads the selected pair under the lock and uses the validated backup bytes.
`SlotRead.CanRecover` is shared by store and host: only missing or structurally corrupt primary
permits explicit repair from a valid backup. Semantic/content rejection, unknown versions/kinds
and unavailable readers cannot trigger backup recovery. Repair preserves the good backup
byte-for-byte. No operation promotes an interrupted `.tmp` residue. A failure after publication is
attempted returns `save-publication-uncertain`, including failed final validation after bytes were
published; callers must inspect the slot before deciding on a later operation, never retry or exit
as though the attempt certainly failed. Only the operation's own unpublished temp is disposable.

`OpeningPersistenceHost` consumes these typed records. The shared recovery decision still forbids
downgrade behind unsupported versions/kinds or semantic/content rejection. Valid battle records
use their own labels and restore path; they are never converted to v1 field progress.

### Manual save history and developer files

**High rigor.** [#1903](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1903) shares the
publication boundary across New Game, field/battle Save, Continue and explicit developer files.
Each player slot has a positive numeric identity in its filename and record header. Slots 1 and 2
keep their original paths. The list also discovers backup-only slots. Each page validates at most
six pairs. New Game and Save offer a fresh number, even when the existing slots are occupied.

Ordinary rows show only slot number, protagonist name, saved protagonist level and local save
time (`yyyy-MM-dd HH:mm`). The shared Witch/New Game/field/battle history resolves party member 0
to its actor identity, then reads the record's `SavedAlly.Level` (New Game bootstrap), saved party
(field snapshot), or actor `Progress.Level` (battle). A protagonist outside the battle actor list
uses the saved retained-allies list. Content definitions identify the protagonist; their default
level is never a progress fallback. Missing battle progress displays “Level unknown” / “等级未知”.
Legacy field level is required by the existing codec; an omitted field remains a malformed record.
`SavedAt.ToLocalTime()` converts the stored instant using the host's local time-zone rules at that
instant, including date changes and DST. It does not reinterpret UTC as a local wall time or alter
the persisted format. Map, encounter, round and acting-unit details remain in save-offer context,
not ordinary history rows. Empty, damaged, incompatible and recoverable-backup states keep their
separate labels, refusal/recovery explanation and diagnostic details.

[#2285](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2285) is a bounded presentation
change under this agreement: no storage, cache, snapshot, game-rule or restore-policy change.
Acceptance covers both languages, maximum-length and ordinary names, typed record variants,
known local-time boundaries, paging/focus, cancellation and one ordinary Continue.
[Native summary reproduction](../godot/host-ui.md#slot-summary-observation) owns the direct checks.

The listing and each player publication enumerate the directory once. Listing sorts numeric IDs
and decodes only the selected page. A write checks the observed primary and backup under the slot
lock, validates the candidate, flushes and verifies a sibling temp, then atomically publishes and
verifies the installed record. The comparison uses bounded original bytes and presence/error
status. An oversized corrupt file is identified by length and modification time for recovery.
Any unreadable or incompatible backup blocks publication. The directory scan rejects linked children.
Each actual open checks its ancestor chain and leaf, and replacement rechecks its named operands
after validation. The lock coordinates participating writers. A process that replaces a path
between filesystem calls is outside this guarantee. Write latency was not measured.

Godot user arguments after `--` accept absolute paths for `--load-save` and `--save-output`.
Startup mounts the named seed directly through the ordinary configured content/restore path.
Its filename can differ from its embedded positive slot. Seed-only launches refuse writes.
With output selected, New Game, Save and subsequent Continue use that file and sibling
`.bak` and `.lock` suffixes. Seed and writable names must be distinct, outside the player
namespace. Settings retain their existing location or explicit read-only override. An unavailable
seed produces its read/compatibility diagnostic.

#### Overwriting an incompatible primary

**Standard rigor.** [#2063](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2063)
covers the slot selection, confirmation and file protection shared by Save, Record and New Game.
Continue distinguishes a content/rule mismatch, unsupported format, damage and an unreadable file.
It offers recovery only when the existing store can repair the primary from a compatible backup.
Save and New Game show the source diagnostic and offer a fresh numbered slot immediately when the
selected pair blocks publication.

A primary that decodes successfully and fails the explicit compatibility check
(`save-incompatible`, `field-snapshot-incompatible` or `save-battle-incompatible`) can be
overwritten after the usual confirmation. The confirmation explains the mismatch and preservation
of the old save. Under the existing lock, the same atomic replacement puts the previous primary at
`slot<N>.incompatible-<id>` beside the slot (or appends `.incompatible-<id>` to an explicit output).
This preserves its exact bytes and the existing backup. Subsequent saves rotate the ordinary
`.bak` sidecar. These copies are outside slot discovery and recovery. To open a preserved copy,
copy it to a separate scratch file and use `--load-save` with the matching build and content.
Automatic migration and an in-game archive browser are outside this slice.

Unknown versions, kinds, shapes and other rejected primaries retain the write protection. An
incompatible or unreadable backup also retains its protection. Cancel leaves both files intact.
A failed pre-publication write leaves both files intact. A failure during or after replacement
retains the existing uncertain-publication result. See the
[slot input and file checks](../godot/host-ui.md#incompatible-and-protected-slots).

**Confirmed in disposable storage.** The private review bundle is `handoffs/issue1903` under
the registered shared-input root. Its handoff gives the runnable host, input selections, commands
and receipts. Ordinary title Continue loaded both legacy slots, including a second slot encoded by
the earlier writer. Chinese field Save created slot 3, a fresh process resumed its stored progress,
and New Game created slot 4. Both legacy files remained byte-identical. The native confirmation
race rejected Save and Quit after an independent writer committed. Repeated launches of one
non-slot filename restored the same field progress. Seed-only Save refused publication, a separate
output cold-restored, and output-only New Game and Continue mounted successfully with the disposable
player path unavailable. A battle seed also mounted. Some headless processes reported the existing
ObjectDB shutdown warning. Leak attribution remains **Unknown**.

Run `uv run sf2 verify engine`, `uv run sf2 verify adapter` and build the Debug host for native
input. For the storage matrix, use the production store and configured restore validator against
a fresh namespace. Keep the selection from instance A, publish different progress through B,
then try the original selection twice in A. For the compatibility samples, recompute the envelope
checksum after changing the version or adding the unknown member. The bundle retains this driver.

### Future shape protection and binary rollback

The Creed and regional-format comparisons below are historical. Current early dispatch accepts
v1/v10/v13 `new-game`, v6/v8/v11/v14 settled field and v2/v4/v5/v7/v9/v12/v15 battle. Retired regional v1 tags and v3 versions
report `save-version`. The bootstrap requires names and depot. Removed regional keys report
`save-shape` through strict binding. Both diagnostics protect the primary even with a valid
backup. An unsupported backup also blocks ordinary slot writes.
See the [targeting rollback check](../verification/battle-save.md#journey-targeting-and-rollback).

**Confirmed** with the reader and `LocalSaveStore` at `ab64d26ba530db6ccc63d2a328f32c0176af8a0c`
on disposable slots. The v8 field primary with a v6 backup and the v9 battle primary with
a v2 backup each returned `save-version`. Recovery and ordinary replacement both refused.
The four files retained their exact bytes. Continue with a reader that supports the newer
record. There is no downgrade writer.

The historical [#1889](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1889)
correction used High rigor because [A3](../evidence/creed-stage1-engine-save-audit.md#a3--p2-older-readers-classify-a-new-optional-save-field-as-corruption)
could expose a newer primary to destructive backup recovery. The Creed writer used v3 for
populated `FieldScene` and v1 without that member for scene-free outside/mine records.
It accepted older scene-bearing v1 files without rewriting them. The pre-Creed reader rejected
v3 before binding. Recipe revisions alone cannot protect a new shape from an older reader.
See the [current cutover](opening-session-lifecycle.md#reader-and-writer-cutover).

For a supported version, unknown members in the envelope or typed payload now raise `save-shape`,
including nested records and battle presence values/wrappers. The serializer's existing metadata
binds known fields; its extension-member sink rejects unknown fields without discarding them or
relying on exception message text. Known missing/type-invalid fields, duplicate keys, prohibited
nulls and checksum failures retain corruption rejection. This does not prove that an unsupported
payload is semantically valid; it preserves bytes when the maintained reader cannot decide.
`SlotRead.CanRecover` excludes `save-shape`, just as it excludes versions/kinds and semantic/content
failures. Explicit `Recover` returns `save-recovery-unavailable`, and ordinary Write refuses an
unreadable primary. Host slot/error text requests a matching build/content using the existing
localized compatibility labels. No automatic fallback or file rewrite occurs on read.

**Confirmed by direct disposable-slot observation.** The retained pre-Creed package from accepted
`8b559f14` (PR1884 candidate `7d8ced58`) uses its actual Content/Application/Domain assemblies and
the production store source at `8b559f14`. The maintained build uses its production assemblies/store.
Both validators use `OpeningRestoreReader` and `SaveRecordRestore` with their respective configured
content. Every case pairs the primary with the same actually readable pre-Creed v1 backup; explicit
Recover is invoked even when unavailable. The results distinguish wire decoding from restore policy:

| Disposable primary | Pre-Creed reader: diagnostic / CanRecover / Recover | Maintained reader: diagnostic / CanRecover / Recover |
| --- | --- | --- |
| Actual Fairy and recruited Creed v1, populated scene | `save-malformed` / yes / replaces primary with backup | accepted / no / unavailable, primary preserved |
| Same progress newly written as field-v3 | `save-version` / no / unavailable, primary preserved | accepted / no / unavailable, primary preserved |
| Actual outside Map67 and mine-approach Map68 v1, scene omitted | wire accepted, `save-roster` / no / unavailable, primary preserved | accepted / no / unavailable, primary preserved |
| Synthetic non-null future field, including nested ally and battle presence value | `save-malformed` / yes / replaces primary with backup | `save-shape` / no / unavailable, primary preserved |
| Synthetic extra battle presence-wrapper member | `save-presence` / yes / replaces primary with backup | `save-shape` / no / unavailable, primary preserved |
| Synthetic future format99 or battle kind, unfamiliar/null data | `save-version` or `save-kind` / no / unavailable, primary preserved | same diagnostic / no / unavailable, primary preserved |
| Real checksum mismatch over otherwise readable old progress | `save-checksum` / yes / exact backup repair | same diagnostic / yes / exact backup repair |
| Known-wire unsupported recipe | wire accepted, `save-egress-map` / no / unavailable, primary preserved | same diagnostic / no / unavailable, primary preserved |

All reads preserve primary bytes, all backups remain byte-identical, and every refused write to an
invalid primary preserves it. The old readable control restores in both readers. Current battle-v2
restores normally; the older configured content rejects that newer campaign battle semantically
with `save-battle-incompatible`, without recovery. Actual scene-bearing inputs were not edited to
simulate a future field. Synthetic cases recompute the envelope checksum, except the deliberate
checksum-corruption case. Four direct store publications also preserve decoded progress: Fairy and
recruited produce v3, outside and mine produce v1, and final readback accepts the published version.
No user save directory or world copy was used, and no Godot/UI/lifecycle
acceptance is claimed. The existing Creed cold-restore engine behavior test now crosses the real
v3 codec/record restore and retains the scene-bearing v1 restore path.

Reproduce with a small console consumer of `OpeningSaveJson`, `OpeningRestoreReader`,
`SaveRecordRestore` and the linked production `LocalSaveStore`; use configured read-only package
inputs and a fresh external root/namespace. Copy only the selected small records. Read each primary,
record codec and semantic diagnostics plus `CanRecover`, call Recover, compare primary/backup bytes,
then inspect refused Write on an invalid primary. The executor's ignored `local/issue1889/HANDOFF.md`
locates the exact driver, old package, inputs, commands and result matrix. Run affected Creed/field
and battle persistence behavior checks and `uv run sf2 verify adapter`; no observer-test suite,
full research aggregate, new capture or native startup is needed for this storage boundary.

**Rollback/release constraint.** Already shipped binaries cannot receive this reader fix retroactively.
Existing scene-bearing v1 bytes remain exposed if opened with an old binary and an old readable
backup. Forward-only isolated namespaces remain supported; shared-namespace backward loading is not
promised. Use a separate `SF2_SAVE_NAMESPACE` for an older executable. Before any operator-directed
rollback or package replacement, preserve both original primary and backup outside the working
namespace and leave that preserved copy untouched. Seed a separate old namespace only with a record
that its matching build/content can read. Do not use the old corruption-recovery action on newer
progress, copy only its backup over the original, or infer that a late recipe revision protects it.
The maintained nonrecoverable diagnostic preserves progress; it does not downgrade or make old
executables compatible.

### Codec and publication acceptance

Direct acceptance invokes the real codec, `SaveRecordRestore` and linked production store from a
disposable console driver, with A's small `BattleSaveFixture.Create`/`Capture` and the [Depot fixtures](../../tests/Sf2.Remake.Engine.Tests/CaravanDepotPersistenceTests.cs)
supplying inputs. Reproduce a deterministic roundtrip by writing
`new BattleSaveRecord(1, 2, DateTimeOffset.UnixEpoch, data)`, reading with `ReadRecord`, restoring
against the fixture's definition, recapturing through the returned `GameSession`, and requiring
identical encoded bytes with the same header. Envelope mutations recompute the existing checksum
so missing/duplicate/unknown keys, malformed presence, bad coordinates/queue/roles/loadout,
required unknown accounting, wrong compatibility/route and size/depth failures reach their real
owners. No codec/probe test suite or production fault platform is added.

Under an explicitly configured **new external disposable root/namespace**, directly call store
Write(v1), Write(v9), Write(v8), inspect sequences and both bytes, corrupt/remove primary and call
Recover. Open `slot1.lock` with FileShare.None for lock contention; hold primary with FileShare.Read
without Delete sharing to reach a real Windows replacement-attempt failure. The existing validator
delegate can admit the temp, then use an incompatible configured definition at final readback to
exercise uncertain publication after commit; rejecting at temp validation proves pre-publication
preservation. Both mixed-version backup directions, exact backup repair, interrupted-temp residue,
future version/kind, unavailable content and the field-only host policy were checked. These are
bounded direct consumers, not evidence of physical power-loss durability. Local reproduction commands,
driver source, disposable namespace and all completed failures/results belong in the executor's
ignored `local/issue1637/HANDOFF.md`; this document owns the API recipe and acceptance boundary.

The representative run reused the existing seven-encounter input read-only, following the same
initialized encounter/known settled context construction as `BattleSaveProfileTests`, then restored
through separately admitted no-init definitions. It copied no world/music. For 9–17 actors and 0–4
retained allies, encoded records measured 18,386–22,358 bytes. No-init content admission took 834 ms;
codec + detached restore + recapture/re-encode took 68 ms cold and 2.8–4.5 ms afterward; actual store
writes including flush/readbacks took 9.9–11.5 ms. Combined per-case managed allocation (codec cycle
and store) was 2.75–4.00 MB, process peak working set 644 MB including content, within the existing
3 GiB admission budget. These are small local samples, not latency guarantees. The cold metadata/JIT
cost merits C's ordinary-input observation and use of the existing detached `LoadEntry` work where
needed; there is no size pressure, new cache, checksum scheme or limit increase. Fresh-process native
equivalence, loading feedback, music and outcome mounting use C's native verification below.

Validation uses `uv run sf2 verify engine`, `uv run sf2 verify adapter`, selected consumer builds,
and clean committed `uv run sf2 verify plan --base origin/main --head HEAD` under the locked
environment workflow. No normal/full research suite or Godot restart is selected solely for B.

## Implemented ordinary host boundary (C)

System Menu → Load also enters this shared restoration path directly from an admitted settled
player Movement boundary. The Save offer remains the replacement admission authority: nonzero
preview, movement delivery, action selection, story and playback refuse Load without cancelling
their work. Dirty progress requires Cancel-first confirmation; cancelling history or a failed
record retains the original battle and the Load row. A valid field or battle record can replace
either eligible caller; the destination comes from the record, not the caller's mode. Continue's
fresh file/version checks, explicit backup recovery, candidate preparation and input-release barrier
remain shared. The [in-game observation](../godot/host-ui.md#in-game-load-observation-2286) confirms
ordinary battle save/load payload equality, old-view disposal and the first fresh Confirm after
held-key release. There is no new snapshot format, mid-action capture or title/Witch round trip.

**Confirmed in bounded remake observations; [#1638](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1638).**
The system menu offers the shared save history at admitted player Movement, with localized
encounter/round/actor/time labels and explicit overwrite consent. Confirmation offers Save and
return or Save and Quit; only verified publication marks the captured revision clean or exits.
The saved acknowledgement returns directly to play. Nonzero preview, pending movement/scene,
selection and story work refuse without cancellation or a queued save. Closing the menu resumes
the real pending consumer. Existing modal pause, ownership and release barriers remain shared.

`SessionAudio.ObserveBattleHistory` reads its actual battle map/area/current cue and bounded history,
including native attack/defence scene pushes. `ObserveBattleMusic` validates stable battle input,
route and admitted looping resources; it never calls the field-only observation. A changed native
previous stack replaces the last observation because battle scenes push music between player inputs;
a known current cue cannot disagree, and an existing logical generation/clock is retained. Finite,
fading, skipped, unknown or incomplete helper contexts do not become saveable by this observation.

Continue reuses asynchronous `LoadEntry`, the no-init definition reader and `SaveRecordRestore`.
Battle audio and the actual disabled candidate battle view prepare before releasing the old session;
failed preparation disposes the candidate and retains the previous owner. Mount does not Start or
Advance. Saved music starts at its beginning with a new generation and reconstructed history.
Cancel rebinds the old session's display catalog. Capture/store work runs detached while gameplay
callbacks remain frozen. Publication uncertainty survives a close request even if that request
discards the completed entry operation's result.

Save, New Game and explicit recovery protect each uncertain destination by its primary path and
slot for the lifetime of the host. Other slots remain usable. Exit waits for all pending inspections.
Inspect opens Continue on the target page and selects the actual row, including an empty row if
neither file exists. Only presenting that pair after a successful storage read clears its guard.
Cancellation before presentation, other pages, Save or New Game lists and unreadable files leave
it pending. Inspection never retries or restores. Ordinary compatibility, backup and overwrite
checks still apply. See [slot inspection evidence](../verification/battle-save.md#slot-inspection).

The [native verification owner](../verification/battle-save.md) records real Save/return, owned
process exit/new PID Continue, exact pre-input semantic/RNG comparisons and matched subsequent
AI/round draws. All seven existing battle shapes mount/save/continue by the same mechanism.
Controlled focused Battle01 victory/defeat and admitted Battle02 Egress return to usable field,
save v1 and Continue repeatedly without repeating outcomes. Engine A/B evidence remains authoritative
for the wider state/codec/storage matrix; this is not a seven-battle natural campaign replay.
Physical focus/OS-close device acceptance and arbitrary candidate resource corruption are not newly
claimed by these headless observations. Exit warnings remain explicit in the verification owner.

## Save, restore and first consumer review

**Confirmed in the remake.** The sixth mechanism review found no defect in the admitted path
from settled Save to the first resumed action. The existing High-rigor agreement governs
save admission and recovery. [#2211](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2211) ·
[Mechanism order](../domain/gameplay-rules.md#battle-mechanism-review-order)

- Capture binds the live session and revision and requires Movement at the committed origin
  with prior work complete. It copies the packed status, initialized/position fields, queue,
  both RNG words and story operands. [Capture](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleSave.cs)
- Detached restore binds the saved actors to admitted definitions, checks MUDDLE admission against
  its reconstructed slot state, builds the zero-distance movement preview and compares the
  reconstructed values. It preserves the current queue entry. Fresh-start healing, refresh and
  queue generation have their own entry path. [Restore](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleRestore.cs)
- The wire reader preserves explicit absence, including the casualty's position. The store
  validates before and after publication. The title host reads the chosen record again and mounts
  the prepared projection and audio at PlayerInput. The next Stay enters the ordinary turn and
  scene continuations. [Wire](../../src/Sf2.Remake.Content/Persistence/BattleSaveWire.cs) ·
  [Store](../../game/src/Persistence/LocalSaveStore.cs) · [Host](../../game/src/Entry/OpeningPersistenceHost.cs)

In the controlled Battle25 case, Kazin paid 11 MP and earned 5 EXP once. Save at Gerhalt's
round-25 Movement carried cursor 3, the Bishop's word 56 and an initialized enemy-0 at HP 0
with absent position. The distinct Godot processes produced v2 slot sequences 3 and 4 with equal
complete decoded `data`, including the queue, actors, story, gold, custody, music and RNG words
1928591122 and 15768217. The complete live capture at the new session's attach also equaled the
control's post-Save capture.

Both processes used one Stay and acknowledged only pending presentation. They reached Bowie's
Movement at cursor 5 with equal complete gameplay state and ordered effects. The main stream
drew range/value 2/1 for self-guard, 16/14 for the inaction message and 48/24 for expiry, ending at
2221995794. The thinking word stayed 15768217. The Bishop kept 39 HP and its word became 40. The
casualty stayed unplaced and invisible. Kazin stayed at 3 MP and 72 EXP. During the resumed guard
message, Save was disabled with `save-battle-busy`, and revision stood still while the menu was
open. Closing it resumed the same scene.

### Reproduce the first resumed action

Prepare the disposable slot from the registered #1918 seed using the
[Battle25 recipe](../domain/hostile-spells-design.md#controlled-muddle-2-and-cold-continue-in-battle25).
Use its #2001 priority-v1 package, #2001/#1941 Chinese catalogs and #1955
`runner/settings-zh-CN.json`. Mount these read-only. Select a fresh external disposable save root
and namespace with one prepared `sf2-opening/slot1.json`. After loading the owning worktree's
configuration, build the Debug adapter with the [locked SDK workflow](../development-and-verification.md#locked-net-workflow)
and import the local project if needed. Set `$runRoot` to a new ignored checkout-local directory
and `$inputSettings` to the registered Chinese settings. Run the observer twice in serial against
the same disposable namespace.

```powershell
foreach ($case in 'control', 'cold') {
    $env:SF2_SAVE_CASE = $case
    $env:SF2_SAVE_REPORT = Join-Path $runRoot "$case.json"
    & $env:GODOT_BIN --headless --path remake/game --audio-driver Dummy --max-fps 120 `
        --resolution 1920x1080 --log-file (Join-Path $runRoot "$case.log") `
        --script res://probes/engine_battle_save_first_action_observation.gd -- --input-settings $inputSettings
    if ($LASTEXITCODE) { throw "First-action observation failed in $case" }
}
```

`control` takes the ordinary Magic action, then Save and Return and one Stay. `cold` uses ordinary
title Continue, re-saves before a turn, then takes the same Stay with the busy Save check. Compare
the decoded `data` from disposable `slot1.bak` (sequence 3) and `slot1.json` (sequence 4) after
verifying both envelopes. In the receipts, compare `persistence.progress` at control `save-return`
and cold `before-first-input`. Compare both `first-action-settled` captures and the
`first-action-effects` arrays, allowing only process-local observation sequence and revision to
differ. Verify distinct PIDs and inspect the process logs for session and presentation errors.

From `remake/`, after loading the same SDK configuration, reproduce the actual-engine continuation,
busy movement and fixed-slot MOVE cases:

```powershell
$filter = 'FullyQualifiedName~BattleSaveContinuationTests|FullyQualifiedName~BattleSaveEligibilityTests|FullyQualifiedName~ConfusedEnemyStaysAndTicksAfterTheFixedSlotIsKilledAndCleaned'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj `
    -c Release -p:RestoreLockedMode=true -p:UseSharedCompilation=false -nodeReuse:false --filter $filter
```

All 45 selected engine cases passed. The first native observer used a fallback Confirm after the
guarded message, played into Bowie's action and exited 1. The final observer sends Confirm only
when the scene requests acknowledgement. Both final processes exited 0 without session or
presentation errors. A fresh run of the tracked probe from a disposable copy of sequence 3
reproduced the same cold result. The uninterrupted process and tracked-probe repeat each reported
two ObjectDB instances at exit. Shutdown ownership remains with
[#1716](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716).

**Unknown:** natural campaign reach of this exact rank-2/queue combination and its original
timing. This review ends at Bowie's next stable input. The separately accepted EGRESS follow-up
and recovery evidence retain their own boundaries.

## Empty-ground Options Quit caller (#1651)

**Standard rigor for the bounded adapter entry; existing High persistence contract unchanged.**
`BattleInspectionView` now exposes Quit from empty-ground Options after ordinary Movement B/undo
and actual return delivery. `GameRoot.ShowBattleQuit` requires that current safe Options caller,
then opens the existing two-slot Save flow. Availability, real music publication, strict capture,
explicit overwrite, Save/return, Save and Quit, codec and store remain their existing owners.
No stable-origin rule, save format, supported campaign or second save authority is added.

Cancel, error Back and successful Save/return restore the same Options selection and inspection
cursor. Only this paused save caller may requery the same session/actor at the current revision:
explicit Save can publish real music and advance revision before any file is written. An unavailable
or replaced session/actor closes inspection; ordinary refresh still rejects stale revisions. Continue
mounts a new session and uses its normal actor focus, without reviving the previous caller.

Overwrite Cancel returns to the slot list with its ordinary Cancel handler restored. Uncertain
publication retains the write guard on Back; Inspect reuses the covered panel for read-only Continue
inspection, then Cancel returns to Options. It never resumes gameplay between the covered panels.
Existing host Menu Save remains available with its established return contract. Pause and held-input
release barriers are shared. [Bounded native evidence](../verification/battle-save.md#options-quit-caller-1651)
owns the actual entry, two-slot files, refusal, return, exit and failure observations. No new engine
rule or A/B/C seven-shape/restart acquisition is required by this entry change.

## Evidence boundary and current consumers

**Confirmed, accepted original evidence:** the [battle interaction baseline](../godot/battle-interaction-baseline.md#one-player-decision-from-entry-through-return)
records the USA manual and pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`:
player Movement B returns the preview before free inspection; empty-ground options include Quit;
`BattlefieldMenu` excludes Battle00, confirms suspension, records elapsed seconds, sets flag88,
saves the selected slot and normally transfers to `WitchSuspend`. The battle loop has suspended
entry. Battle saving is an original feature. This design consumes that accepted evidence without
claiming a new original observation, physical power-loss guarantee or arbitrary-action snapshot.
The modern two-slot UI and the serialization/restoration boundaries here are separate decisions.

The original plan below is historical. At that milestone, field v1 remained
owned by `OpeningSave`/`OpeningRestore`; battle v2 by `BattleSave`/`BattleRestore`. Both use the same
strict envelope, typed record dispatch and atomic `LocalSaveStore`. The host consumes their
admission results rather than weakening a field predicate or inventing a last-safe snapshot.
## Stable commit and request UX

For read-only inspection, `QueryBattleSave` may assess an actual `ObserveBattleMusic` value without
publishing it. This uses the existing music admission and complete capture/restore validation on a
detached candidate and returns the live session/revision identity; it grants no writable capture.
Default query and `CaptureBattleSave` still reject unbound music. The host uses the assessed offer
only to reach explicit Save, which publishes the actual observation and rechecks strict eligibility
before slot selection/write. Inspection Menu open/close therefore stays pure without disabling a
fresh otherwise eligible Save. [Inspection acceptance](../godot/presentation.md#battle-inspection-and-on-demand-map-1633)
records the focused native entry/publication/return check.

Application owns eligibility. The host may explain it and pause input; it cannot declare a safe
snapshot from an animation frame. Reuse session ID/revision checking for query → confirmation →
capture. All copied arrays/maps must be detached. Query/capture/validation must not advance gameplay,
RNG, region tests, simulation opportunities, actions or receipts.

| Live phase | Required request behavior |
| --- | --- |
| Settled Movement at committed origin | Allow only the predicate below; slot confirmation says “Continue resumes this actor's turn here.” Display encounter, round, actor, slot, character and timestamp. Save success resumes the same boundary; Save and Quit exits only after verified publication. |
| Nonzero movement preview | Refuse with “Cancel movement before saving.” Do not discard a preview as a side effect of Save. The ordinary Cancel path must finish its actual return delivery; then the player requests Save again. Moving back to origin is also eligible once the current preview is canonical zero-move and delivery has ended; no movement-history flag is needed. |
| Action, spell/item/equipment/Give/Discard or target/commit selection | Refuse with “Return to movement and cancel the move before saving.” Existing Back/Cancel semantics remain authoritative. Already committed equipment/discard changes survive cancellation; they are not an undo transaction. |
| Preview or undo delivery in flight | Refuse with “Wait for movement to finish.” A delivered final position is required, not just an empty command queue in the host. |
| Committed attack/heal/item, result/growth/drop/death, after-turn poison/sleep/silence | Refuse with “Finish this action before saving.” HP/payment/RNG/reward publications can precede the final delivery; never capture a partial scene or rerun it on load. |
| Automatic actor, round construction, appearance/region program, battle entry, retreat, victory/defeat return, story choice/wait, fault/Unsupported | Refuse with the specific busy/unavailable reason. No deferred save intent, timeout fast-forward or “save last safe state” fallback. Resume normally and request again at player input (or an existing eligible field savepoint). |
| Read-only inspection/options over eligible Movement | May open the same Save flow after ordinary undo has completed. The inspection cursor/map is not durable. Cancel returns through the real menu parent; Continue closes menus and focuses the acting unit. |
| Window-close or ordinary Quit | Keep explicit unsaved-progress warning and Cancel. A requested Save and Quit uses this eligibility and write result; failure stays in game. Explicit Quit without saving remains possible. Closing during an active publication waits for its result, as current entry operations do. |

The first implementation deliberately has **no pending-save queue**. Rejection leaves the same live
snapshot and choices intact, and dismissing its message does not deliver a gameplay confirmation.
Busy menus must allow returning to play; they cannot pause a scene forever while waiting for its
completion. Repeated Save, focus recovery, held controls and session replacement follow the existing
input-release and owner-lifetime rules. Only one save operation is active. Freeze simulation and
presentation callbacks that could mutate semantic state throughout the captured revision's flow.

The stable predicate extends, rather than reuses unchanged, `SessionSnapshot.HasBattleControl` in
[SessionContract](../../src/Sf2.Remake.Application/Runtime/SessionContract.cs):

1. ActiveBattle, `StopReason.PlayerInput`, no outcome, and the current queue entry is a living,
   placed, player-controlled actor that agrees with `Selection.Actor`. No terminal outcome already
   follows from the state. Automatic control and sleeping skipped entries are not player boundaries.
2. Selection is Movement with a fresh zero-move preview at that actor's authoritative position;
   no chosen action/target/item/equipment/exchange operands. Verify the preview/path, not just equality
   of endpoints. No Scene, Movement, Retreat, Round, Give or Discard continuation is retained.
3. Story has no cursor/callers/wait/event caller, defeated program, warp/script warp, entry skip,
   battle request or pending outcome return. A retained old `OutcomeReturn` value alone is not
   pending work: the current continuation determines that. Entry completed to `ProgramContinuation.FieldInput`;
   retain the connected `EnteringBattle` route and `FieldPlayer` binding (unlike field saves).
   Text/portrait windows and logical text are closed, no typewriting/scroll/fade work remains, and
   semantic display state is settled and admitted. Unknown required context is an error.
4. The current profile supports restoring the encounter, party, region/AI state, content resources
   and future outcome route without executing entry. This includes all state in the next section.
   Native motion and sprite delivery must have acknowledged their actual owned work before capture.

`BattleActionCommitter.Publish` is **not** itself this boundary. It can start defeated/death and
status continuations before `BattleTurnFlow.ConsumeEntry`; `BattleRoundContinuation` can publish
region flags and appearances before generating its queue. Inspect the actual final snapshot.

## State ownership and reconstruction proof

The DTO is a finite value contract, not serialization of `SessionSnapshot`/Godot objects. The table
identifies durable groups and their consuming code; implementation should reuse existing value
owners and avoid maintaining a second field-by-field schema inventory in prose.

| Authority and real later reader | Durable treatment / reconstruction obligation |
| --- | --- |
| [EngineBattleState](../../src/Sf2.Remake.Domain/Battles/State/EngineBattleState.cs); [BattleTurnFlow](../../src/Sf2.Remake.Domain/Battles/Rules/BattleTurnFlow.cs) `QueuedActor`, `ConsumeEntry`, `GenerateQueue` | Save encounter, round, the entire ordered queue including nullable-actor sentinel slots and altered agility, and cursor. Extra entries and dead entries are legal; do not deduplicate, AGI-sort, remove consumed entries or regenerate the round. Current actor is derived from queue/cursor and cross-checked, not a second authority. |
| BattleActorState; [BattleMovement](../../src/Sf2.Remake.Domain/Battles/Rules/BattleMovement.cs), [Sf2PhysicalAction](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2PhysicalAction.cs), growth/status rules | Preserve every current encounter actor, including dead, unplaced, hidden/uninitialized and converted records: identity, position presence and coordinates, facing, current HP/MP/status, initialization, progress/accounting and full loadout. Live `Attack` must be retained/validated; difficulty initialization and growth/equipment can distinguish it from the immutable definition. Restore cannot respawn a dead enemy, refill MP, refresh status or rebuild from encounter starts. |
| [SourceEnemyAi.Resolve](../../src/Sf2.Remake.Domain/Gameplay/Sf2/SourceEnemyAi.cs), [SourceMoveOrderAi](../../src/Sf2.Remake.Domain/Gameplay/Sf2/SourceMoveOrderAi.cs) | Preserve ActivationWord, AiMemory, PrimaryOrder, SecondaryOrder and LastTarget with their present/absent meanings. Standby consumes ThinkingSeed and memory; dead-follow promotion changes orders; LastTarget affects pursuit radius. Immutable strategy/control/deployment/processing order rebind from the compatible content; SourceAllyControl also reads the live activation word. No AI decision is run during restore. |
| [BattleActivationRules](../../src/Sf2.Remake.Domain/Battles/Rules/BattleActivationRules.cs), [BattleSpawnRules](../../src/Sf2.Remake.Domain/Battles/Rules/BattleSpawnRules.cs), [BattleRoundContinuation](../../src/Sf2.Remake.Application/Runtime/Battles/BattleRoundContinuation.cs) | Retain region Flags and Tested, activation/spawn state and story region-program once flags. Rebind region geometry/program definitions; do not re-test regions, populate, display appearances or set played flags while loading. |
| EngineBattleState seeds; turn generation, SourceEnemyAi, action/growth and [BattleAfterTurnContinuation](../../src/Sf2.Remake.Application/Runtime/Battles/BattleAfterTurnContinuation.cs) | Preserve both complete uint MainSeed and ThinkingSeed, including zero/high/low bits. They are the gameplay RNG authority. No wall-clock reseed, startup growth, AI preflight or idle simulation on restore; historical observations/draw receipts are not state to replay. |
| [Sf2BattleProgressionRule](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2BattleProgressionRule.cs), [BattleActionCommitter](../../src/Sf2.Remake.Application/Runtime/Battles/BattleActionCommitter.cs), [BattleItemCustody](../../src/Sf2.Remake.Domain/Battles/State/BattleItemCustody.cs) | Save attained EXP/level/stats/spells, kills/defeats, gold, item words (including equipped/broken bits), drop once-flags and Deals counts as already committed. Preserve DeathCredit's unknown versus known-no-ally versus known-ally distinction: it survives turns without a scene and controls later death accounting. Do not infer it from the acting unit. Completed reward messages are not pending rewards. |
| [BattleEntry](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs), [BattleOutcome](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleOutcome.cs), [Sf2OutcomeReturnPolicy](../../src/Sf2.Remake.Application/Gameplay/Sf2/Sf2OutcomeReturnPolicy.cs) | Retain connected route identity, FieldPlayer identity/speed and encounter-excluded RetainedAllies, story flags/names, egress register, step counter and live start-policy gameplay options. Rebind route programs, battle origin and return definitions from admitted content. BattleOutcome concatenates retained allies; return selects live flags/egress and first active member's position/facing. Do not choose a route by encounter alone where ambiguous, recompute player identity, discard nondeployed members or perform healing/gold-halving/join/completion on load. |
| [StoryState](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationState.cs), ProgramRunner and text/music consumers | Retain TextCursor, TextSettings, settled display/palette operands, semantic speaker/service/window-fix state and known music cue/history/context where later commands read them. Preserve explicit unknown/presence states when legal; refuse a required unknown rather than turning it into zero/false/empty. PartyLists may rebuild from flags only after equality with the live lists is checked; a mismatch rejects capture. SaveAnchor remains an optional durable prior field anchor; ReturnAnchor/OutcomeReturn may be omitted only under the admitted no-pending-return invariant and their overwrite-before-read recipe. |
| [BattleVisualState](../../src/Sf2.Remake.Domain/Battles/State/BattleVisualState.cs), [BattleStoryOperations.Visual/Convert](../../src/Sf2.Remake.Application/Runtime/Battles/BattleStoryOperations.cs) | These are semantic physical-slot identities, not disposable nodes. Preserve admitted aliases and visual records (appearance/position/facing); conversion can share a slot and leave an old physical record. Rebuilding every alias or pose from logical actor position is invalid. Definitions/resources rebind; Godot nodes, sprite handles and animation clocks rebuild. A recipe without such state must prove it is unneeded rather than fabricate mappings. |
| [BattleMovementContinuation](../../src/Sf2.Remake.Application/Runtime/Battles/BattleMovementContinuation.cs), selection queries, host view | Provisional selection, target lists, movement grid/path, camera, menu focus, inspection cursor and input latches are rebuilt at the saved actor's origin. Preserve committed equipment/discard effects. Use the pure selection/range construction, not `BattleAdvancer.Start/Advance` to arrive at a convenient boundary. |

Retained nondeployed allies use the existing complete carried-party representation, including absence
and initialization; the battle actor set is not the entire campaign party. Reuse existing loadout,
item identity and learned-spell validators where their assumptions apply. The field `SavedAlly`
validator requires initialized growth-bearing allies; applying it unchanged to enemies or hidden
actors would reject valid states or invent defaults. New battle admission must validate those actual
roles, negative/out-of-board coordinates, permitted absence and accounting knowledge explicitly.

Session ID, revision, observation sequence, wait tokens, process/native resource handles and input
state are fresh after restore. They authorize one process, not saved gameplay. No pending wait/token
is allowed in this profile. `SimulationTick` and the old text-poll `RandomSeedCopy` have no independent
future gameplay authority at this seam (live seed copy projects ThinkingSeed); keep them out of
semantic equality and never use them to seed RNG. Later consumer changes must revisit that claim.

Music is not automatically disposable: [ExplorationMusicRunner](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationMusicRunner.cs)
reads history, context and finite completion state. First battle admission permits a known ordinary
looping battle cue/history and no pending finite music helper; bind native knowledge through a
battle-context counterpart of the existing observation, without drawing RNG. Rebuild native playback
at its beginning with a fresh generation. Do not call field-only `ObserveFieldMusic` on ActiveBattle.
A finite cue whose logical step/completion can affect future waits is outside this first stable
profile and rejects explicitly; admitting it requires preservation of those semantic operands and
an equivalence check, not copying the field-save policy of resetting all clocks. PCM position and
cosmetic phase are not promised. Post-battle field cue selection remains its existing owner.

## Format and detached restoration

Historical format design. See the [current reader and writer cutover](opening-session-lifecycle.md#reader-and-writer-cutover).

Recommend a **version2 battle record**, with an explicit kind `battle-player-input`, under the
existing checksum envelope and slot directory. Keep the v1 field record/parser/writer unchanged;
new code reads both supported versions, dispatches to one typed payload, and validates before use.
Do not add nullable battle fields to `OpeningSaveData`, export arbitrary CLR type names, or store
content paths. Share reusable party values/validation only where semantics match. Proposed names
here describe responsibilities; no JSON schema or production file is created by this design.

Version2 retains format/slot/sequence/UTC timestamp plus the existing profile/package, gameplay,
rule and recipe compatibility identities and pinned source identities. Add a battle restoration
recipe revision, separate from v1 field recipe interpretation. The configured source supplies
trusted content and rules; a save cannot select an executable, file, private root or alternate rule.
Use the existing revision mechanisms, not a new manifest or content hashes for change detection.
Adding the battle format alone must not change v1's `SaveCompatibility` values. A genuine shared
gameplay/content change still follows explicit compatibility rejection outside the [four admitted opening rosters](#continuing-across-historical-opening-rosters).
Do not set original suspend flag88 to route through `BattleEntry`: that entry currently rejects it,
and executing it would initialize a new battle rather than restore this one.

Use explicit finite presence variants for nullable/sentinel values (position, queue actor,
DeathCredit and legitimately unknown optional operands). The strict JSON reader rejects null today;
these variants must preserve meaning without relaxing v1 or accepting arbitrary missing keys.
Unknown required transaction/return/AI data rejects. Reject unsupported version/kind, incompatible
content/rules, missing or extra keys, duplicate identities, bad bounds and cross-field conflicts.
The checksum detects accidental corruption, not authenticity or semantic validity.

A complete restoration transaction is:

1. Read the selected slot under current byte/depth limits; validate envelope, version and header.
   Admit independently configured content with `OpeningRestoreReader`'s no-party-initialization
   approach. Resolve exact encounter and route by stable content-owned identity (e.g. owning map
   plus route key/ordinal under gameplay revision); require uniqueness and encounter agreement.
2. Validate actor identity/roles, legal progress/loadout/status, positions, region arrays, queue
   shape/sentinel/cursor and the actual current actor. Allow repeated extra-turn actors and consumed
   dead entries. Validate membership, retained-party partition, custody, options and return resources.
   Rebind immutable definitions/rules without invoking start initialization. Restore StartPolicy's
   gameplay operands needed by future spawn/control; diagnostic provenance is not a gameplay default.
3. Construct a detached EngineBattleState and connected StoryState, with the saved queue/seeds and
   a fresh Movement selection. Build visual/audio resources and validate the same stable predicate.
   Compare the captured semantic values with the reconstructed candidate before offering Save.
   No entry/start/load program, round generator, `BattleOutcome.Begin`, action preparation, region
   test or reward consumer runs merely to mount. In particular, no `GameSession.Start(saved start)`.
4. Publish the candidate session/view only after validation and required resource preparation pass.
   [GameRoot.MountSession](../../game/src/GameRoot.cs) already prepares candidate audio before
   releasing the old session; extend the correct battle mount path and its failure cleanup. Until
   success the old session remains paused and usable. Discard old intents/callbacks and require
   input release. Initial rendering must not tick automatic work past the saved actor.

Neither a valid checksum nor data that could produce a *new* battle proves valid continuation.
Check saved invariants without executing future actions speculatively. If valid original-live state
cannot pass the proposed restore validator, correct the owning validator/contract; do not normalize
the save until it resembles a favored test case.

## Publication, failure, compatibility and rollback

Reuse the existing per-slot lock, detached validation, bounded serialization, flush, temporary
readback, atomic replace/move and final readback. Generalize only the record/validator boundary in
LocalSaveStore so v1 field and v2 battle records share it, including backups of a different supported
kind/version. Sequence remains monotonically selected from compatible primary/backup under the lock.
Do not duplicate the filesystem transaction in a battle-specific store.

| Failure or compatibility case | Required behavior |
| --- | --- |
| Busy/stale/unknown or candidate validation/resource failure | No disk publication and no live-session replacement. Explain reason; preserve current battle, preview and last good files. |
| Write/flush/temp reread failure before publication | Keep primary/backup intact; permit an explicit later retry from a freshly checked revision. No success/clean marker and no automatic exit. |
| Replacement attempted, exception or failed final readback | Preserve `save-publication-uncertain`; no blind retry or claim that the old primary survived. Keep session paused, offer read-only Continue/slot inspection and Cancel; reconcile the actual slot before writing it again or quitting. |
| Process interruption | Before publication: last good primary wins; leftover temp is never Continue input. After publication: validate actual primary; if missing/corrupt offer the compatible backup explicitly. Do not infer commit from temp/mtime alone. No universal disk-controller/power-loss guarantee is claimed. |
| Corrupt primary, valid compatible backup | Show backup kind/destination/actor/time and require explicit recovery. Reuse Recover's temp/replace path preserving backup bytes; never rotate corrupt primary over the last good backup. |
| Primary or backup changed since selection | Refuse stale publication or recovery under the writer lock. Keep both files and require a fresh selection. |
| Readable primary and checksum-valid future backup | Refuse Save and show the backup's `save-version` diagnostic. Continue can still load the readable primary. |
| Supported version with a constructed unknown numeric or null-valued member | Both variants report `save-shape`. Explicit recovery keeps the original primary and backup bytes. A truncated primary still repairs from the valid backup. |
| Known content/rule mismatch in a decoded primary | Continue explains the mismatch. A confirmed write keeps the previous primary's exact bytes in a sibling copy and preserves the existing backup. |
| Unknown-version/kind/shape primary or unavailable required content | Preserve files and report the primary diagnostic. Choose a different slot. |
| Existing v1 field/new-game save, including absent names | Continue through unchanged v1 semantics; do not reinterpret it as a battle or rewrite on read. Scene-free new field saves stay v1; populated scene writes use protected field-v3. |
| Old executable sees v2 primary | It rejects the unsupported record; supported new code can still read the prior v1 backup. The existing reader deserializes v1 before checking version, so a differently shaped v2 can report `save-malformed` and expose old backup recovery instead of `save-version`. Do not use that old recovery to overwrite v2 during rollback. Preserve user-owned bytes locally before operator-directed rollback; no automatic downgrade. New version dispatch must classify unsupported versions before typed payload parsing. |

Overwrite consent remains explicit, including replacing a field save with a battle save. After
verified publication or a successful Continue mount, the host remembers the live session ID,
decision revision and nullable [Fairy Woods step count](fairy-woods.md#timing-and-records).
A single serviced step changes the next snapshot even within the same displayed second and decision.
Zero starts a timed attempt. An absent clock stays absent on older Battle44 saves and other battles.
[Load and Inspect](../verification/host.md#trial-progress) check save eligibility first, then use
the same comparison as Quit. Cancel and failed writes leave the last saved values intact.
If capture succeeds but host mount fails, report the mount failure separately from the disk result.
Repeated Continue restores the same progress without appending rewards, charges or new save
sequences. Cancel closes the save UI without rolling back game state.

## Minimum implementation acceptance

Use small tests of actual Domain/Application behavior and direct codec/store invocations. Do not
add tests of probes, comparison drivers or report generators. Native checks read state/input/view
projection/errors, never screenshots. Use disposable slot namespaces outside removable worktrees;
registered immutable content is read-only. Existing user primary/backup and retained diagnostic
processes are not test inputs. The following is the integrated required acceptance matrix.
A/B engine and direct-store checks are recorded above; C's actual native coverage and explicit
limits are recorded in the linked verification owner. This matrix remains the acceptance boundary,
not a claim that every failure was observed on physical hardware.

| Group / minimum representative seam | Pass condition |
| --- | --- |
| Eligibility and purity | Engine behavior: query/capture at ordinary Movement; nonzero preview versus moving back to a canonical origin preview; Action/Target/Commit; undo in flight; scene/reward/status; AI; appearance/region program; outcome/retreat; fault; stale ID/revision. Only the stable predicate succeeds; rejected requests preserve all state and seeds. Capture is detached and repeatable. Include already committed non-turn equipment/discard where that capability is admitted. |
| Exact continuation in a new process | Save after at least one committed action, with a partially consumed queue, damaged units and consumed MP/item. Terminate the owned disposable process, launch the same configured content in a genuinely fresh process and Continue through the normal slot UI. Before first input compare semantic state and both uint seeds. Apply the same legal command sequence and presentation completions to live-control and restored branches: compare next AI decision/action/resource results, queue consumption and next-round draws. Session IDs/revisions/tokens and cosmetic clocks are intentionally different. |
| Alternate valid state | Repeat a small engine continuation with a different actor/order and zero/high-bit seed values, status/AI memory/promoted order changes and an absent/dead actor. Exercise a region activation/appearance once-flag and semantic visual alias state with an existing small authored case where admitted; this does not claim those diagnostics are product save profiles. No fixed reference trajectory as legality. |
| Rewards and accounting | Save at the next stable player input after a kill/drop/EXP or growth award, then Continue twice independently. Each restore starts with exactly the saved amounts/flags/items/kills/defeats; later actions award only new rewards. Include poison/death-credit continuation after a no-scene turn and a retained nondeployed ally. No completed message/action is replayed. |
| Victory, defeat and retreat return | From one saved connected boundary, run separate short legal endings for victory, ordinary defeat and admitted Egress/Angel Wing. Compare positions/facing/map, leader recovery, gold payment/halving, roster/join/once flags, carried inventory and next field usability with the corresponding uninterrupted branch. Save/Continue the resulting supported field recipe and confirm no duplicate outcome processing. Use a focused suffix, not the whole campaign. |
| Strict data and old files | Directly invoke real codec/store/restore with disposable v1 field/new-game (with/without names), valid v2, wrong version/profile/revision/route, checksum corruption, truncated/oversize data, missing/duplicate/unknown keys, bad queue/cursor, mismatched membership, invalid loadout and required unknown. No failed candidate is mounted or silently defaulted; mixed v1/v2 backup rotation remains valid. |
| Storage and cancellation | Direct bounded failures at pre-publication and post-attempt/readback, lock contention and missing/corrupt primary with valid backup. Inspect actual bytes/sequence and recovery through the real consumer. Use a temporary path/controlled I/O seam only if needed to reach the particular failure; no general fault platform. Test Cancel, rejected overwrite, duplicate confirmation, focus loss, window-close and session replacement; exit only after the selected successful Save and Quit. |
| Actual host mounting | Native ordinary input → Save and return; Save and Quit → fresh Continue. Correct encounter/round/actor slot label, matching board/resources, usable Movement, music, no stale token/held-input action and no engine/presentation/audio errors. After busy refusal, closing the message resumes the pending action normally. |

Acceptance evidence names the saved boundary, content/rule identity, semantic differences, actual
process termination/restart and command results. Same-process DTO roundtrip cannot substitute for
fresh-process proof. Original hardware timing, exact PCM resume and full-game coverage remain
Unknown/outside the claim. A required failure case not reached is recorded as unavailable, not PASS.

## Bounded implementation ownership and resources

The serial slices follow; main-gate creates implementation Issues after design review.
Every slice starts from accepted main. Do not dispatch overlapping writers in the shared session,
store, entry or battle input files. Consume the accepted movement/camera and handoff boundary in
[#1607's presentation owner](../godot/presentation.md#ordinary-movement-camera-continuity-1607).
That accepted change does not alter persistence semantics; no in-flight #1607 dependency remains.
Inspection implementation [#1633](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1633)
consumes the accepted #1622 baseline and depends on #1615/#1617. Its options surface can later host
Quit, but inspection is not a persistence dependency: host Menu can expose the same safe Save/Save
and Quit first. No unrelated shared navigation expansion is needed.

| Slice / accountable code owner | Bounded output and stopping acceptance | Estimate |
| --- | --- | --- |
| A: Domain/Application continuation | Existing `Domain/Battles/State`, narrow restore admission beside it, `Application/Runtime/Persistence`, `GameSession` facade and actual engine behavior tests. Add typed battle progress, stable eligibility and detached reconstruction with reader-backed party/route/AI/queue/visual invariants. Reuse pure movement selection. No disk/UI availability yet. Stop at equivalent next actions/RNG and connected return behavior on small engine cases. | 2–4 engineer-days |
| B: Content and shared store | `Content/Persistence/OpeningSaveJson` dispatch plus a bounded battle codec, existing Content compatibility admission and `game/src/Persistence/LocalSaveStore`. Preserve v1 and generalize the existing store's record boundary. Directly validate strict/mixed-version/corrupt/interrupted files. No ordinary Save option until host integration passes. Depends on accepted A. | 1–2 days |
| C: Host and integrated acceptance | `game/src/Entry/OpeningPersistenceHost`, existing entry loading/mount/audio and system/battle-menu consumers, localized save labels; narrow Application music-observation hook if needed. Preserve the accepted movement/handoff boundary and serialize ownership with active inspection/input work. Native safe/busy UX, fresh-process Continue, outcome suffixes, disposable failure checks; update only affected capability/evidence owners when implemented. Depends on accepted A/B. | 2–3 days |

The inferred total is **5–9 engineer-days**, including focused verification and independent review;
this is an estimate, not an approved spending cap or a reason to omit a correctness boundary. Highest
risk is return/retained-party completeness, unknown AI/death/visual state, then mixed-version storage
and host callback lifetime. Reassess after A's first Battle01 continuation and before exposing C.
If a required reader needs a live interpreter stack, an unsupported finite music continuation or
new gameplay content, stop that profile's admission, record the precise dependency and replan;
do not expand to arbitrary snapshots or hide a gap behind another default.

Expected state is tens of actors, one 64-slot queue and small region/custody/story sets. Payload
copy/encoding is O(actors + queue + flags + retained progress); current cross-reference checks can
scan the bounded actor/content sets repeatedly. Reuse existing lookups and measure rather than
claim linear end-to-end validation. Content admission/resource preparation is additional work;
no history/frames/traces are retained. Keep the 1 MiB encoded-file
cap. One save uses at most primary + backup + one unpublished temp (at most 3 MiB per active slot),
with bounded encoded/decoded/candidate copies in memory; configured content dominates memory.
Disk use grows with the number of player-created slots. No new network/model/API
cost or content duplication is required. Measure one representative serialized battle and fresh
restore latency/memory in A/B; target comfortably below the cap (review if over 256 KiB or if saving
visibly blocks input). Use existing detached entry work if resource preparation needs it, never a
background mutation of the live session. A cap increase or repeated resource failures require
review of actual payload/consumer costs, not a new compression/cache subsystem by default.

Release only when v1 compatibility and the vertical restart/return matrix pass. If a later slice
fails, keep battle saving unavailable while field v1 remains usable, and preserve evidence/files.
Reverting code must not delete or reinterpret v2 files; the compatibility row above governs recovery.
Keep new handwritten responsibilities below the repository's source-size limit, extracting only a
touched oversized responsibility where necessary. A uses scoped engine behavior verification,
adapter compilation for the shared facade/return consumer, direct private profile admission, a clean
committed planner and actual CI disposition. Documentation-only corrections use direct source/link,
scope and private-boundary inspection; they do not select research or native suites by themselves.
