# Battle30, Mitula Shrine and Taya

[Issue #2566](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2566) ·
[Campaign agreement](remaining-campaign-risk-baseline.md) ·
[Accepted predecessor](battle29-mitula-exterior.md) ·
[Objective guidance](../godot/objective-guidance.md)

## Agreement and decision boundary

**High:** battle admission, leader outcomes, three map areas, two recruitment entry points,
temporary followers, return population and saved progression share flags and production consumers.
A locally successful boss scene would not establish a usable campaign continuation.

The Phase A matrix below retains the source contract and implementation preflight. The
[rain-return prerequisite](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2579)
is accepted on main. The separate Battle30 candidate now adds Map1, Battle30, Mitula and
Taya; its bounded verification is recorded below. Neither candidate is formally selected.
The selected Battle29 pair still ends at the Map0 northern vestibule. Registered inputs,
formal selection, Windows delivery and player instances remain main-gate responsibilities.

The accepted implementation scope is both real Map0 northern entrances → Battle30 → the entire
Mitula scene → ordinary Map1 exploration, including lore, Search, chests, optional Taya and ordinary
return to Tristan. It also preserves legal F530-held Battle30 requests and outcome return to the
actual saved church/refuge. F530 remains set after victory. Real F530 populations in Map15 and the
already visited Pacalon town/castle are necessary return capabilities, not permission to start
Frayja's journey, Battle31/32 or later chapters.

The [main-gate scope decision](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2569#pullrequestreview-6135990248)
chooses the real return dependency. Do not implement cave-side stops at the four Map35→Map15
entrances or suppress repeated Battle30 to avoid that dependency. Do not clear F530, change a
saved anchor, force a Tristan save, or substitute first-visit population. Implement the real
return capabilities before enabling the shrine entrance, with explicit recoverable boundaries
only at the next unimplemented southern route and Frayja's active interaction. The additional
Map2/36 review is limited to saved-anchor arrival, population, existing services, local travel,
first ordinary operation and persistence; it is not a future-chapter survey.

## Mitula's disappearance

At the end of Mitula's directions, `MOSAIC_OUT` leaves her current sprite image
blank through the companions' dialogue. The actor remains in the scene at the
same position until the normal field population reloads. The reload can use the
same physical slot for a new sprite. The [Battle30 draw evidence](../evidence/battle30-mosaic-disappearance.md)
records the animation, dialogue and return to exploration.

## Shrine implementation and verification boundary (#2566)

The bounded [`remake_battle30_content.py`](../../../src/sf2tool/remake_battle30_content.py)
consumes the accepted rain-return candidate read-only. It replaces only Map0's two northern
boundary rows, appends Map1 and Battle30, and retains the three rain setups. All 187 old
resource members compare byte-for-byte; old program, text, catalog and name order is retained.
New content is 20 reached programs, one map/encounter, three sprites, two portraits, 84 Chinese
dialogue rows, two enemy names and the correctly sourced lightning cue. The scene donor keeps
existing ally/weapon rasters when names collide. No Ground Orb inventory reward or hidden
Harpy activation is invented.

Production admission adds the source `VERSUS_ZALBARD` encounter30 and ROM-confirmed header
`[12,16,4,1]`, Zalbard47/0 and Harpy Queen25/1 bodies, the retained hidden Mithril definition,
and Zalbard's quarter critical bonus with 1/4 critical,1/8 double and1/4 counter. The existing
extra-turn mechanism supplies both boss actions. Ordinary enemy spell books now admit packed
BOLT id13, levels1/2, through equipment, AI selection and the shared attack action. All other
caster, known-spell, MP, range/target and Taros sword checks remain. No boss scheduler, schema,
renderer, GameRoot or audio-player mechanism was added.

**Confirmed (rule unit):** `Battle30RulesTests.ZalbardCriticalAddsOneQuarterBeforeDownwardVariance`
uses the real strike rule without private inputs. The other seven Battle30 methods are
**bounded content integration checks**, not lightweight unit tests: they load the actual
private reader and exercise GameSession, production save codecs and real rules. They cover
both northern entrances and first/repeat programs; ordinary leader death while other enemies
live; complete before/after and first field operation; six warps/three areas; eight repeatable
lore callbacks; both Taya wrappers, capacity and already-joined/completed combinations; four
chests including full packs, actual slot release and repeats; and Battle30 EGRESS, Wing and
poison defeat to each real Map2/15/36 rain anchor. Payment is observed before church recovery.
Actual SourceEnemyAi `ChosenAction` drives BOLT2/FREEZE2 preparation, MP payment and damage;
low MP selects rank1 and zero MP does not cast. The existing zero-MP enemy sword check passes.

Material discoveries remain explicit: the first enemy-AI checks failed at equipment spell
admission, then the old BOLT caster gate. The earlier hand-constructed spell did not prove AI
selection. Corrections were verified only at the affected nodes. Full-pack retry compacts
inventory slots; return recovery restores MP after its earlier debit. Those are consumer
semantics, not reasons to weaken payment or duplicate-reward assertions.

The maintained public `uv run --offline sf2 verify engine` gate passes: 3504 passed,
66 private-input cases skipped, no failures. Those skips do not replace the bounded private
integration results above. `uv run --offline sf2 verify adapter` restores locked dependencies
and builds the Release adapter with no warnings or errors. Neither command starts Godot.
The committed automatic plan still classifies the shared Python paths as research. Semantic
review finds only finite remake encounter/scene admission and exact producer registration,
with no parser, schema, research or classification-algorithm change; the authorized
`verify plan --scope engine --base origin/main --head HEAD` retains engine, adapter and public
source/metadata checks. Metadata, design-contract and research-index checks pass. The first
Ruff run found only import wrapping and long lines in the new producer; the corrected file
passes its narrow rerun with an identical AST (including import order) to the fresh-build
commit. The original lint failures are retained; formatting does not invalidate the candidates.

**Reproducibility:** producer commit `2c644b8f` generated the final candidate in a previously
absent task-local directory in 3.12s, with 333,406,208B process peak working set. All 194 relative
members match the exercised pilot by file set, sizes and streaming bytes. Each complete
candidate is 419,600,538B: world 102,418,244B, catalog 263,441B and Battle30 scene 7,045,828B.
There is no hand-edited output. The two retained candidates total 839,201,076 logical bytes;
190 shared hardlinked files account for 309,306,353B, leaving 529,894,723B unique file data.
The agreed pair allowance is 930 MiB, with 465 MiB per closure and 2 GiB for all lane outputs.
Hardlinks do not reduce the stated logical package size. No third candidate is required.

**Storage interpretation:** the chapter adds 8,100,442 B; the additional reproduction copy
writes 110,294,185 B because it rewrites existing world/scene/catalog data and copies the new
WAV. The accepted [campaign package storage audit](../content/presentation-assets.md#campaign-package-storage)
owns the inline-audio/raster decomposition, direct comparison method and future runtime-WAV
reuse/shared-bank evaluation. This slice does not change that format or regenerate either candidate.

Reproduction uses the existing ROM/source-pinned encounter and scene builders, followed by
`python -m sf2tool.remake_battle30_content` with explicit `--base`, paired `--catalog`,
`--canonical`, `--upstream`, `--rom`, `--encounter`, `--scene`, registered `--asset-root` /
`--asset-manifest`, `--map-library`, `--corpus`, `--names`, the admitted `--lightning` preparation
and a new `--output`. Load the lane's private configuration, retain the lock, and use the
already available Pillow 11.3.0 environment offline. The registered original inputs and
accepted predecessor are read-only; the private candidate is not distributable.

**Resource exceptions:** an initial scene command omitted offline mode and downloaded 6.7 MiB
of Pillow 11.3.0. The original log/cache remain retained; subsequent offline reuse was explicitly
allowed and does not retroactively satisfy the no-download constraint. One initial pilot log
accidentally included private PCM and remains ignored, never an attachment or tracked evidence.
The separately authorized single 118/BD/context34 capture exited 0 in 10.32s with the expected
dispatch/inactive/tail boundaries and installation check. Its monitoring helper failed before
sampling: family-memory and sampled storage peaks remain **Unknown**. The two retained audio
directories total 13,662,282B, which is finite storage evidence, not a sampled peak. Main-gate
authorized consumption of that correct-source artifact and released BizHawk ownership; there
was no recapture. These exceptions prevent a claim that every resource gate passed.

**Bounded native chain completed, with the observer exception below.** The minimum chain is:
ordinary north entry/before/AI and product battle Save & Quit (180s); unchanged cold battle,
ordinary leader victory/full after/Taya and product field Save & Quit (300s); unchanged cold
field, first operation and actual southern return to Tristan (180s). Existing UI, rain-return,
language and viewport evidence is reused; no enemy×language×viewport or outcome×anchor native
matrix is required. The first observer attempt passed one argument to the field capture API
that requires two; repeated errors were explicitly stopped after 38.54s, exit 1. It is a known
observer failure and deliberate termination, not evidence for an unexplained #2577 exit.
The corrected entry process passed in 106.84s/exit 0 with native BOLT2, FREEZE2,118/BD and
product battle slot publication; its two ObjectDB exit warnings remain retained. The
victory process exited 0 in 98.16s and reached the complete after/Taya scenes, first operation
and product field slot. Its scratch observer emitted two null-to-Dictionary errors while
reading save progress on generic attach callbacks: the first is the unpublished PreparedBattle,
the second is the later field scene. The gameplay receipt reported success,
but does not override those errors or establish a clean cold-battle comparison. Further
native launches stopped for concentrated diagnosis. Source inspection identifies a successful
comparison on the intervening published BattleSessionView attach, but the receipt lacks
per-callback identity: this remains limited cold-battle evidence, not an error-free observation.
Only the originally reserved cold-field/southern-return process was then authorized; no repeat
boss battle or fifth process is required. The final process passes in 22.02s, exit0, empty stderr:
the published field attachment has matching host/session identity and full saved-data equality,
the original slot bytes remain unchanged, first movement works, and ordinary travel reaches
Map1 → Map0 → Map35 → rain-state Map15 with F530/Taya retained and another ordinary move.
The original errors,
slots and exit warnings are retained without rewriting the receipt. The private
initial party is a labeled controlled progression, not a natural campaign or original-runtime
witness. Source/DLL identities, native PID/window/input ownership and process status remain
separate from each gameplay receipt.

The four game processes consumed 265.56s in total. Their observed family peaks are
1,424,396,288 / 1,750,966,272 / 1,620,447,232 / 1,578,844,160 B, respectively. All owned
game processes have exited and port42566 is released. One necessary import and three syntax
checks were used; none was added to replay the final chain. The external run directories and
disposable battle/field slots are retained for main-gate review and formal pairing, with no
active runtime consumer. Main-gate owns their release after acceptance and subsequent cleanup.

The exact write agreement has 27 paths: the new producer and Battle30 test; the existing scene
producer, encounter registration and exact engine-path registration; Content
`OpeningLoadoutBindings`, `PrivateBattleEncounterReader`, `PrivateBattleScenarioReader`,
`PrivateBattleActionBindings`, `BattleSceneContentReader`, `PrivatePostVoyageGuidance`; Domain
`EngineBattleState`, `BattleEquipment`, `Sf2AttackSpellAction`, `EnemySpellDecision`; game
`GameText.Guidance`, `SaveLocationNames`, `GameText.Keys`, `en.po`, `zh_CN.po`; existing
`PostVoyageGuidanceTests`; and this owner, objective guidance, remaining-campaign risk,
capability status, Pacalon and Tristan owners. `GameText.Keys` needs no change because the
existing shrine label is reused. The additional equipment/action/AI paths address observed
real consumer gaps and do not change AI ranking, RNG order or sword priority.

**Unknown / release boundary:** natural full-route travel, original hidden-Harpy activation,
hardware/audio equivalence and #2577's original nonzero exit remain open. The three accepted
future boundaries stay in place; Battle31/32 and Frayja's journey are not part of this slice.
Implementation review, formal pairing/selection, Windows publication, rollback and retained
output cleanup belong to main-gate. A merge alone does not select this package.

## Rain-return implementation and acceptance (#2573)

The bounded producer [`remake_mitula_return_content.py`](../../../src/sf2tool/remake_mitula_return_content.py)
adds the source F530 bodies for Map2/15/36 to the selected Battle29 package. It preserves all
old bodies, services, working-layout definitions and media. It adds 27 programs and three
English boundary rows; 45 source-matched Chinese rows plus the three boundary translations
and the BDBT class name extend the paired catalog. `fly` becomes the existing entity motion
layer 16/0; it does not change position, movement class or membership, and creates no new
flight system. The actual reader and runner reject other values.

Only three later-route requests return a readable notice and ordinary control: Tristan's
F530 south exit, Pacalon's F530 south exit and Frayja's active interaction with F811 clear.
Held F811 remains a no-op. The four Tristan cave entrances and Pacalon town/castle transfers
remain real routes. A remote Pacalon return permits local services and saving; it does not
promise a walk to Tristan. F530 and old church anchors remain intact. Map5/16's finite
exclusion remains **Inferred**, not a broadened return policy.

**Confirmed (managed):** the actual `OpeningNewGameReader` admits the candidate, and
`MitulaReturnTests` runs the complete Skreech scene under eight combinations of F724/F820,
joined20/active52 and 11/12-member capacity. Dead Skreech's carried HP/MP/EXP, other actors,
gold and custody survive; first movement and current-format save/restore/recapture pass.
Actual field EGRESS pays before returning to each Map2/15/36 anchor. The already admitted
Battle29 retreat consumer also reaches each rain body and restores its field record. These
are explicitly controlled return inputs, **not** Battle30 outcome or natural reach evidence.
The item merchants accept payment and return to a persistable visit.

Direct reader/GameSession observations also cover 23 finite resident callbacks (including
Frayja's boundary), 24 Search rows and repeats, four cave round trips with displacement,
two southern boundaries with reversal, and four castle CURRENT stair legs retaining257.
Actual town-to-castle entry clears257. A direct controlled start that supplies257 is not an
explicit re-entry and must not be substituted for that test. The temporary callback emits
3314 only before257 and3315 on repeat. Unchanged stock, layout, source programs and assets
are compared directly with the predecessor, not merely by file hashes.

Modern guidance uses the existing query and bilingual PO keys. Rain rules require the
actual alternate setup plus F700/F530; old Battle29 packages keep their existing endpoint.
Tristan's square is suggested only while724 is held and820 clear. Town services, the five
cave compartments, the shrine exterior and Pacalon's local loop have bounded next steps.
F431/531/532 and debug999 suppress these rules. No rule promises the shrine interior.

**Confirmed (admission):** gameplay catalog input accepts512KiB in both
`DisplayCatalogReader` and the compiled adapter's actual `GameText.Bind`;512KiB+1 rejects.
Entry stays256KiB. Direct reader checks retain strict UTF-8, source identity, namespace,
token, row/name shape and duplicate guards. These are direct observations, not a new
validator test suite. The producer's independent catalog budget remains260KiB.

The final fresh candidate from committed producer `6bbd877e` contains60 maps,1,463 programs,
4,276 English texts,30 encounters including the root,2,557 catalog texts and212 names.
Its compact world is101,949,377B, catalog254,858B and total411,500,096B. Comparing both
predecessor and candidate using the same compact serialization gives **70,325B added
metadata**, below128KiB; compacting the old world is not counted as negative new content.
All1,436 old programs,4,273 old texts,2,509 old catalog rows,211 old names and187 retained
resource files compare equal. The first indented pilot's197,309B delta exceeded the budget;
that failed candidate and receipt are retained. Producer measured peak working set is
320,110,592B (3.13s); the initial pilot's failed zero-valued memory measurement is not evidence.

**Confirmed (native gameplay, controlled inputs):** each Map15/2/36 rain visit completes
ordinary Church Save, then an independent title/Witch Continue restores the actual v6 slot,
visit, party and registers, permits first displacement and leaves the published file unchanged.
The fresh visits also exercise Skreech and merchant exit, Pacalon's changed well and merchant,
and castle CURRENT stairs and Frayja's boundary respectively. Each cold receipt has11 passing
checks. Slots are discovered from actual publication, not assumed to be slot1: all three are
slot3, with14/12/14 actors and24,510/24,558/63,062 bytes for Map15/2/36.
These starts use controlled F530 inputs; they do not prove natural Battle30 completion.

**Failed (native shutdown):** Map36 cold Continue passes its11 gameplay checks, then exits
with3221225477 (`0xC0000005`) after ordinary System → Quit → confirmation. The receipt is
written before the final Confirm, so `passed: true` does not establish process success.
The stderr stack is `godotsharp_internal_object_get_associated_gchandle` →
`GodotObject.Dispose(Boolean)` → `GodotObject.Finalize()` → `GC.RunFinalizers()`.
Attribution remains **Unknown**; it is not an ObjectDB warning or an accepted clean exit.
[Issue #2577](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577) owns this
reproduced shutdown failure and remains open. Following the
[initial independent HOLD review](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2579#pullrequestreview-6138080911),
main-gate reviewed the bounded [#2581 shutdown investigation](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2581)
and explicitly accepted this slice's finite content capability. The retained intermittent host
failure no longer blocks this content merge; formal package selection remains a separate
main-gate action. This decision does not identify the cause, prove a repair or turn the original
failed run into a pass. No host repair, debugger, dump or extra native launch belongs to this
content slice.

**Confirmed (independent current-adapter observation):** #2581 used an isolated Debug build
source-equal to `aaabfe5a16139567b3fac090466627744fd8b136`. Its ordinary Main semantic-control
case and original synthetic-input/attach-reader case both completed cold Map36 Continue,
first displacement and ordinary Quit with actual process exit0; the synthetic receipt retained
all11 gameplay checks. Main-gate checked647 source files, DLL/hello identity, both processes,
key stages and unchanged original/disposable slot bytes. These binaries share this slice's
production content dependencies and include the accepted adapter changes absent from the old
`6bbd877e` run below. They supply the missing current-adapter exit observation, not a successful
rerun of the original old binaries. Root cause and a fix remain **Unknown**. #2581 also retained
an unmet resource gate: its semantic receipt was3,027,772B, exceeding its1MiB per-file limit;
the separate6,971B review summary does not erase that violation. Its owner retains that failure.

The native binaries are retained before integration/rebuild. All four actual
`Sf2.Remake.*.dll` files carry informational version
`1.0.0+6bbd877ea7a34e698828e9314e47f1e6f3cecaeb`; their production source has no working-tree
delta from that object. The later uncommitted changes at execution were tests/documentation.
The retained Debug build uses Godot.NET.Sdk4.7.2/net8.0, production Main, `DesignPreview` and
the existing `debug_desktop.run_background` launcher, a hidden desktop and Dummy audio.
This source is based on accepted `cb796c48`; it does **not** include subsequently accepted
menu/host changes in `f4681a97` (#2575). In particular that later commit changes GameRoot,
service views, PresentationCanvas and menu placement. A rebased reporting HEAD must not be
substituted for the executed build. The final candidate's189 member names and file bytes
are identical to the native candidate; world/catalog objects also compare equal. The native
candidate was freshly produced by `fd1db0f8`; the later producer change is formatting only.

Minimal shutdown reproduction uses the retained Map36 fresh ordinary Church Save and the
retained binaries/launcher. Bind the same four roles, replace gameplay/catalog with the
retained candidate, and use a task-owned save root/namespace containing that exact published
slot. Start production Main with the existing debug desktop launcher and Dummy audio;
choose Witch Continue, select the actually listed slot3, wait for settled map36 body,
compare visit/party/registers, move South from(40,5) to(40,6), then use ordinary System →
Quit and Confirm. Capture the process exit and stderr separately from the gameplay receipt.
The saved source is the preceding native Church Save, not a hand-authored slot or a player
save. Original slot bytes, launcher, build files and logs remain private in task scratch/runs.
This method records the observed sequence; repeatability and root cause beyond this one
failure remain **Unknown**, and another execution requires main-gate's native allocation.

Earlier failures remain available rather than being replaced by green receipts:

| Observation | Result and bounded interpretation |
| --- | --- |
| First two Tristan launches | Full Skreech/service observations, then `no-live-layout-path`; exact input timing remains **Unknown**. First catalog exposed missing BDBT localization; the final catalog corrects that name. |
| Third launch | Shop Back releases field input; actual movement(3,25)→(3,26) succeeds before the same observer planning failure. No service/layout product failure is established. |
| Fourth diagnostic | Full4,096-word layout plus14 entities reproduces no path with243 reachable cells at(5,28). Moving NPC134 temporarily occupies remote(17,8); actual `EntityMotion.Tick` changesY2827→2813 and reopens a68-step path with the same NPC present. No actual move was refused. The observer froze transient occupancy into a permanent wall. |
| Fifth launch | First obstacle resolves, then a second independent event hits an incorrectly shared observer deadline. This is a confirmed scratch-driver error, not a product failure. |

The corrected observer waits only at ordinary field control with a moving source NPC, using
normal actual frames and rereading existing layout/entity APIs. Each obstruction event has
one120-frame/2-second limit, whichever expires first. A briefly found path without actual
movement does not reset it; only successful displacement ends the event. The offline actual
Tick and two-event budget checks precede the six final fresh/cold launches. No NPC, route,
seed, engine clock or population was changed to make navigation pass.

The11 authorized starts total485.43s (largest77.91s). Main-gate explicitly increased the
original8-start ceiling to11 through bounded corrections; the original failures still count.
Known observed peak working set is2,628,530,176B, below3GiB; the first run's memory sample
is **Unknown**. Sampling covers the actual Godot PID, not a separately instrumented process
family sum. Native clients were1920×1080 and3840×2160 at192DPI; the latter actual viewport
was3552×2160. Full Skreech layer16→0,11 Chinese lines, flags and ordinary/large presentation
were observed. No screenshot, foreground window or actual audio was used. All owned native
processes have exited and42566 is released. There is no12th-launch authority.

Reproduce production content with the registered immutable inputs and a fresh ignored output:

```powershell
. ./local/private-inputs.ps1
uv run python -m sf2tool.remake_mitula_return_content `
  --base <selected-battle29-gameplay> --catalog <selected-battle29-catalog> `
  --upstream <registered-pinned-disassembly> --canonical <registered-canonical-map-import> `
  --corpus <registered-full-text-source> --names <registered-reviewed-names> `
  --output local/issue2573-mitula-return/<fresh-candidate>
uv run sf2 verify engine
uv run sf2 verify adapter
```

Resolve the four current roles through `remake_media_selection.read_selection`, `shared_root`
and `debug_environment`; point only the test process's gameplay/catalog bindings at the
candidate. Run the engine test project with the filter
`FullyQualifiedName~MitulaReturnTests|FullyQualifiedName~PostVoyageGuidanceTests` for private
behavior. The public engine gate passed3,495 and skipped58 private-input cases; the affected
private run passed99, then one additional Frayja case failed because its test supplied the
joined-follower placement flag to an unjoined actor. Correcting only that controlled test
prestate passes the narrow case; the original99-pass/1-fail receipt is retained. Release
adapter compilation passed after integrating #2575. Final-candidate actual reader and
`GameText.Bind` checks pass again with all four role bindings. The initial repeat omitted
the entry-role binding and failed `entry-content-selection`; its receipt is retained, and
correcting the launcher environment requires no product change. Do not rerun the full suite merely
to replace the retained observer failures. Scratch under `local/issue2573-mitula-return`
retains direct reader, callback/Search/route and semantic-comparison receipts, original failures
and the bounded observation drivers. It is coordination material, not original-game evidence.
The clean committed planner uses `--scope engine` for the explicitly bounded producer
registration: only its exact path is added to `REMAKE_PRODUCER_PATHS`; research semantics,
classification and old rules are unchanged. Its automatic conservative plan is also retained.
Selected CI jobs are engine-unit, adapter-build, private-admission-build,
live-inspection-build, h4-comparison-build and research-public, plus scope. The public media
metadata, Ruff, design-contract and research-index checks pass directly; the three standalone
builds pass without native execution. No normal/full research or original H3 run is claimed.
Final CI must match this selection at the exact Draft head.

Generated import UIDs are not part of the change. All334 manifest entries (6,604B) were
untracked regular files under this game's directory; they were moved byte-for-byte into
ignored task scratch after native shutdown. Tracked and other untracked files are unchanged.
Every candidate and original failure remains retained. The worker owns external task runs
until handoff; main-gate owns cleanup after acceptance.
The final candidate must remain available for independent review and a separately authorized
successor/publication. No formal selection or player save was changed.

## Evidence and reproducibility

The original evidence owners are
[initialization/opening](../../../docs/research/chapters/northern-travel-mitula/battle30-initialization-and-opening.md),
[activation/turn dispatch](../../../docs/research/chapters/northern-travel-mitula/battle30-activation-and-first-turn-dispatch.md),
[outcomes/Mitula](../../../docs/research/chapters/northern-travel-mitula/battle30-outcomes-and-mitula-scene.md),
[exploration/Taya](../../../docs/research/chapters/northern-travel-mitula/mitula-shrine-exploration-and-taya-recruitment.md)
and [return/Skreech](../../../docs/research/chapters/northern-travel-mitula/mitula-return-and-skreech-recruitment.md).
They own original provenance and detailed command listings. Their historical remake-gap tables
are not current consumer inventories.

**Confirmed:** this preflight uses accepted repository base
`5ff9ba4f29ac32c612b229e4e69af421e8c8c5bd`, its selected four roles, fixed SF2DISASM
[`c834c652b6862bc5679fd7f69a38a7093206efc6`](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6),
the verified canonical map import, and the USA ROM: 2,097,152 bytes, SHA-256
`9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`, header/computed checksum
`8921`. The pinned source checkout is clean. The canonical import is 12,000,595 bytes and passes
the existing `checked_canonical` identity check. No extracted asset or private absolute path belongs
in this document or its PR.

**Confirmed** below means named source, ROM data or directly inspected consumer/data structure.
**Inferred** means a bounded static consequence, especially geometric reach. **Unknown** covers
unexecuted production behavior, original natural timing/reach and hardware presentation. No static
lowering success is reported as game execution or natural recruitment.

Before any local repeat, load the checkout's ignored `local/private-inputs.ps1` in the same process,
select an existing task-owned TEMP, and run `uv sync --locked` and `uv run sf2 rom verify`.
Use the registered source checkout at the exact commit above, not a floating download. The selected
roles are resolved by `sf2tool.remake_media_selection.read_selection`, `shared_root` and
`package_arguments`; Debug/Windows dependencies use the existing resolvers, not guessed filenames.
The following bounded Python body, run through `uv run python -X utf8` with the source checkout
as its sole argument, reproduces the principal inventory and lowering checks without writing media:

```python
import json, sys
from pathlib import Path
from sf2tool.remake_media_selection import read_selection, shared_root, package_arguments
from sf2tool.remake_exploration_content import checked_canonical
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.h2.map_layouts import decode_map_blocks, decode_map_layout

up = Path(sys.argv[1])
root = shared_root()
a = package_arguments(read_selection(), root)
canonical = checked_canonical(root / "derived/canonical-map-import.json", up)
p = json.loads((a["campaign"] / "world.json").read_bytes())
w = p["world"]
c = json.loads(a["catalog"].read_bytes())
print("world", len(w["maps"]), len(w["programs"]), len(w["texts"]))
print("catalog", len(c["texts"]), len(c["names"]), a["catalog"].stat().st_size)
needed = set(range(2760, 2811)) | set(range(3649, 3681)) | {4164}
print("missing English", sorted(needed - {r["id"] for r in w["texts"]}))
print("missing Chinese", sorted(needed - {r["id"] for r in c["texts"]}))
for key, idkey, wanted in [("sprites", "sprite", {63, 111, 155, 215}),
                           ("portraits", "portrait", {21, 31, 36, 43})]:
    print(key, sorted(wanted - {r[idkey] for r in w["presentation"][key]}))
for row in w["presentation"]["audio"]:
    if row["command"] in {19, 34, 35, 81, 82, 116, 118}:
        print("audio", row["command"], row["timerB"])
rom = (root / "roms/sf2-us.bin").read_bytes()
u32 = lambda offset: int.from_bytes(rom[offset:offset + 4], "big")
layouts = {r["id"]: r for r in canonical["resources"]["layouts"]}
for n in (0, 1, 35):
    h = u32(0x94B8A + n * 4)
    ba, la = u32(h + 6), u32(h + 10)
    blocks, _, _ = decode_map_blocks(rom[ba:ba + 8192])
    words, _, _, _ = decode_map_layout(rom[la:la + 4096], len(blocks) // 9)
    m = next(r for r in canonical["maps"] if r["id"] == n)
    assert words == layouts[m["references"]["layout"]]["words"]
    selected = next((r for r in w["maps"] if r["id"] == f"map-{n}"), None)
    if selected:
        assert words == [v for row in selected["layout"] for v in row]
    print("map", n, len(blocks) // 9, len(words), selected is not None)
compiler = OriginalPrograms(canonical, up, scene_maps=[0, 1, 15, 35])
for name in ("cs_beforebattle.asm", "cs_afterbattle.asm"):
    compiler.register_file("disasm/data/battles/entries/battle30/" + name)
for n in (1, 15):
    for f in (up / f"disasm/data/maps/entries/map{n:02}/mapsetups").glob("*.asm"):
        compiler.register_file(f.relative_to(up).as_posix())
for symbol in ("bbcs_30", "abcs_battle30", "cs_5E772", "cs_5D04E"):
    compiler.compile(symbol)
for name, program in compiler.programs.items():
    calls = [r["symbol"] for r in program["instructions"] if r["op"] == "native-call"]
    print(name, len(program["instructions"]), calls)
```

Keep projections to IDs/counts and missing sets, not entire `presentation`, atlas, audio or actor
objects. Initial reading budget was approximately 0.2 MiB of core prose plus selected source sections;
actual media inspections read the 110.5 MiB world and 85.7 MiB of scene files sequentially. JSON parsing
is O(input bytes) time/space per loaded document; do not claim streaming or measured peak memory.
An initial diagnostic accidentally serialized an 83,342,500-byte atlas-bearing JSON, exceeding the
16 MiB scratch budget. It was reduced to scalar evidence; subsequent projection has a 1 MiB guard.
This is an audit-output failure, not a game failure or reason to repeat a gameplay suite.

## Current selected consumer boundary

**Confirmed:** `selection.json` selects `media/gameplay/battle29-v1`,
`media/display-catalog/campaign-zh-cn-battle29-v1`, opening `hd-v1` and entry `witch-v1`.
All 12 Debug bindings and 215 Windows input keys resolve; delivery inputs total 463,347,875 bytes.
The world is 115,866,317 bytes: 60 maps, 1,436 programs, 4,273 English texts, 30 members,
59 growth records and 30 encounters including the separate root. The 250,092-byte Chinese catalog
has 2,509 texts and 211 names. Map1/Battle30 is absent.

Map0 northern steps at (14,11)/(15,11) still invoke `mitula-interior-chapter-boundary`, matching the
source warp cells. Its southern exits to Map35 remain live. Map15 declares a F530 setup reference
but the alternate body is not admitted. `MapTransfer.ValidateSetup` rejects that unresolved setup;
current code does not legally supply a rain-state town. Fourteen first-visit interaction/source-zone
events are F530-clear guarded. Existing English rows alone do not implement their future consumers.

`PrivateWorldEncounterReader.CampaignScenes` combines admitted ally appearance/equipment resources
and selected reusable spell families. It is not an arbitrary missing-enemy/scene fallback.
The root `main-scenes.json` is 1,772,101 bytes; the Battle29 encounter scene is 6,977,650 bytes
(Battle28: 6,918,479). Distinguish these files when estimating the 8 MiB per-scene reader bound.

## Admission, placement and complete enemy inventory

**Confirmed:** source Battle30 uses Map1, crop (0,0,24,34), trigger FF/FF. Map0's two requests land
at Map1 (10,31)/(12,31), facing Up. The accepted Map74 Y61 callback produces F430 together with
F429 only in its F527-clear arm. Battle29 victory and its door scene do not set F430. Do not
repair an entry fixture by inventing a flag write in Map0.

| State | Required original consequence / implementation implication |
| --- | --- |
| F430 clear | Ordinary Map1 exploration; no forced battle |
| F430 set, F530 clear | Admit Battle30; heal/initialize fresh party and enemies |
| F430 and F530 set | Clear F430, but admit this scan's Battle30; not a rearm loop |
| F480 clear | Run `bbcs_30`; then empty start script sets F480 before normal dispatch |
| F480 set | Skip opening; retain fresh battle initialization |
| Fresh activation | Clear region flags 90–105; no neutral group or random enemy upgrades |

The twelve ally slot positions are (11,28), (11,29), (10,29), (12,29), (11,30), (10,30),
(12,30), (11,31), (9,30), (13,30), (12,31), (10,31). Resolve live active force membership and
dead/empty slots through existing initialization; a named comparison party is not gameplay legality.

The enemy slot is 128 + ordinal. Every secondary order is NONE, every filler is zero. Regions
are primary/secondary; 15 is the sentinel, not a fifteenth geometric region. All rows start
normally with no item except the hidden final row.

| Ordinal | Enemy ID/name | Position | AI | Primary order | Regions | Start/item |
| --- | --- | --- | --- | --- | --- | --- |
| 0 | 91 Zalbard | 11,7 | LEADER | MOVE_TO 0 | 3/15 | STARTING |
| 1 | 82 Master Monk | 12,6 | HEALER3 | FOLLOW_ENEMY 0 | 3/15 | STARTING |
| 2 | 21 Dark Knight | 12,8 | ATTACKER3 | FOLLOW_ENEMY 0 | 3/3 | STARTING |
| 3 | 43 Gargoyle | 8,7 | ATTACKER3 | FOLLOW_ENEMY 4 | 3/15 | STARTING |
| 4 | 21 Dark Knight | 9,10 | ATTACKER3 | FOLLOW_ENEMY 5 | 3/15 | STARTING |
| 5 | 22 Orc Lord | 7,12 | SENTRY | NONE | 15/15 | STARTING |
| 6 | 47 Harpy Queen | 11,11 | ATTACKER3 | MOVE_TO 0 | 15/15 | STARTING |
| 7 | 72 Wizard | 17,10 | ATTACKER3 | FOLLOW_ENEMY 8 | 15/15 | STARTING |
| 8 | 21 Dark Knight | 16,12 | SENTRY | NONE | 15/15 | STARTING |
| 9 | 47 Harpy Queen | 2,14 | ATTACKER1 | FOLLOW_TARGET 0 | 1/15 | STARTING |
| 10 | 46 Wyvern | 18,16 | ATTACKER1 | FOLLOW_TARGET 0 | 0/15 | STARTING |
| 11 | 21 Dark Knight | 7,18 | SENTRY | NONE | 15/15 | STARTING |
| 12 | 21 Dark Knight | 17,21 | SENTRY | NONE | 15/15 | STARTING |
| 13 | 22 Orc Lord | 5,22 | SENTRY | NONE | 15/15 | STARTING |
| 14 | 72 Wizard | 16,21 | ATTACKER3 | FOLLOW_ENEMY 12 | 15/15 | STARTING |
| 15 | 47 Harpy Queen | 19,15 | ATTACKER1 | NONE | 15/15 | HIDDEN; MITHRIL with unused drop bit |

Four ordered polygons use vertices: region 0 (0,0),(0,21),(23,30),(23,0); region 1
(0,0),(0,29),(23,20),(23,0); region 2 the rectangle from (0,0) to (23,18); region 3 the
rectangle to (23,16). Point 0 is (11,13). Fresh allies are outside them: flags 90–93 initially
clear. Inactive AI regions do not remove actors from turn order.

Hidden slot 143 initializes HP/maxHP=0, X=-1, trigger bytes FF and activation 0200. The ordinary
spawn path needs a non-sentinel region; Battle30 has no region script that supplies it. **Confirmed:**
do not synthesize a natural reinforcement from this row. A legal controlled reset/spawn state can
exercise generic behavior, but **Unknown** natural original activation remains separate.
Its Mithril drop is (battle 30, target 143, item 123, once-bit 27), not story flag 27. An eligible
ordinary ally lethal hit and item-bearing target are required. It is a qualifying once-only drop,
not a 1/32 random reward. Full/dead attacker inventory follows the existing rare-item/deals route.
Leader cleanup supplies no enemy drops. The shrine's Mithril chest is independent.

### Ability families and finite rules

Values below are source bases, before difficulty/equipment; A is numeric agility unless packed.
Difficulty applies floor(base ATT × 5/4), with SUPER applying that scaling again, then equipment.

| Kind | Level; HP/MP; ATT/DEF/A/MOV | Movement; equipment | Spells | Critical; double; counter |
| --- | --- | --- | --- | --- |
| Zalbard | 40; 80/65; 73/50/180/5 | MAGE; none | BOLT2 | 125% at 1/4; 1/8; 1/4 |
| Master Monk | 28; 47/39; 22/45/31/6 | HEALER; Brass Knuckles +39 | HEAL4, DISPEL1 | 125% at 1/4; 1/8; 1/16 |
| Dark Knight | 27; 50/0; 36/48/40/7 | CENTAUR; Chrome Lance +31 | none | 150% at 1/4; 1/32; 1/16 |
| Gargoyle | 15; 29/0; 31/23/21/6 | FLYING; none | none | 150% at 1/32; 1/32; 1/32 |
| Orc Lord | 27; 46/13; 40/44/37/5 | REGULAR; Heavy Lance +23 | DISPEL1 | 150% at 1/8; 1/32; 1/16 |
| Harpy Queen | 27; 53/20; 65/39/43/7 | FLYING; none | FREEZE2 | silence at 1/4; 1/32; 1/16 |
| Wizard | 26; 37/37; 32/40/44/5 | MAGE; Flail +19 | BLAZE3 | 150% at 1/32; 1/32; 1/32 |
| Wyvern | 26; 46/0; 58/39/36/7 | FLYING; none | FLAME1 | poison at 1/4; 1/32; 1/16 |

All equipped weapons here have range 1 and no item-use spell. Spell power is ENHANCED except
Gargoyle's REGULAR. Zalbard has minor wind/lightning, major fire resistance and status immunity;
Harpy Queen is weak to wind/fire; Wizard has minor fire resistance; Wyvern is weak to ice and has
major fire resistance. Retain source gold and all packed fields through `PrivateBattleDefinitionReader`.

**Confirmed:** Zalbard's raw agility 180 is 52 plus the extra-round-action bit. `PrivateBattleScenarioReader`
already splits these, and `TurnOrderRules` generates two entries: 52 + R6 − R6 + R3 − 1 and
floor(52×5/6) + R5 − R5, using five draws and stable signed-score sorting. This is distinct from
the 1/8 double attack and does not guarantee Zalbard acts first. Do not introduce a boss scheduler.
`PhysicalCriticalRule` lacks this exact 125%/1⁄4 critical, 1⁄8 double, 1⁄4 counter combination;
add the finite profile and its binding, reusing existing reaction arithmetic.

`SourceEnemyAi` supports the actual movement/leader/healer/attacker command sets. Existing spell
bindings cover BOLT2 (MP15, power 16, range 1–3, radius 2, animation 39), FREEZE2 (7,12,1–2,1,34),
BLAZE3 (10,15,1–2,1,65), FLAME1 (0,16,1,0,12; silence-independent), full HEAL4 and DISPEL1.
Existing status criticals, resistances, equipment and healing rules are reusable. No new spell family
is identified by this preflight. `createbattlesceneanimation.asm` only special-cases Hell Hound,
Cerberus, Devil Griffin and Odd Eye for enemy casting; the eight Battle30 kinds use ordinary attack
animation for casting, matching the current producer. Resource admission still needs actual B checks.

## Complete scene and result seam

**Confirmed:** direct in-memory lowering by the current `OriginalPrograms` yields 55 instructions
for `bbcs_30`, 341 for `abcs_battle30` and 140 for Taya `cs_5E772`, with zero `native-call`
instructions. Each lore callback lowers to five instructions; each Taya wrapper to four. Initialization
and its return lower normally. The referenced Init/Jump/DeactivateAutoFacing/Die/UpDown action
streams are recognized. These are compiler facts; playback, placement collisions and timing are
**Unknown** until the actual session consumes them.

| Stage | Full required action flow | Existing consumer / remaining binding |
| --- | --- | --- |
| Before | Five texts 2760–2764; main 11,26, Peter11,28, Zalbard 13,4; camera 7,21→7,0/follow boss; dialogue, movements/jumps, lightning 118 and white flash 40; finish boss 11,7, main 11,24, Peter11,26, Astral 12,24 | Existing scene interpreter/actions; use live followers. Bind scene and audio 118/BD, then rebuild combat placement |
| Start | Empty map script; set 480 before first ordinary dispatch | Existing pending entry/start lifecycle; do not run before twice on repeat |
| After: confrontation | Main10,13, Peter12,13, boss 128 at 11,10; Mitula129 and Orb 130 initially 63,63; approach, dialogue, shiver/quake | Bind full source program and all actor resources |
| After: defeat effect | Orb moves, entity flashes/white fades; boss Die action; Mitula arrival and camera changes | Generic entity motions/effects; Orb sprite 172 is scene presentation, not an inventory reward |
| After: explanation | Identity, Zeon and jewels; all texts 2765–2810 across the complete scene; W1/W2 waits and portrait commands, including Mitula mirrored after 2774 | Existing dialogue operations; missing Chinese rows and portraits 36/43 |
| After: instructions/tail | Storytellers and Holy Sword instructions; mosaic departure; restore follower chain/calls and return | Existing mosaic/slide effects; do not cut at apparent dialogue ending or replace captured return seed |

`flashScreenWhite` already lowers to `white-pulses`; operand 40 means 48 scene ticks, and each Taya
operand 30 means 32. Entity flash 60/50/30 means 16/13/8 cycles respectively. The historical assertion
that white-screen flashing is wholly unsupported is obsolete. These are remake interpreter timings,
not measured original wall-clock equivalence. Mosaic/slide visual transforms do not move logical cells.

| Result | Required state and next consumer |
| --- | --- |
| Boss killed with Bowie alive and other enemies alive | Source leader cleanup removes remaining eligible enemies from the battlefield; counters ignore removed X. Do not require every enemy HP to become zero, award cleanup loot or finish by force-clearing the roster |
| Ordinary victory | Heal living/immortal members; capture the first active member by ID, without a source HP/placement check, plus crop/facing before the after scene; execute full after scene when 530 clear; tail JoinForce0; clear 430/set 530, preserve 480 |
| Victory return | Fresh Map1 working layout/population and ordinary followers; use captured seed, not scripted 10,13; no scene Orb/boss/Mitula remnants. First ordinary Move/Search/Interact must resume |
| Defeat | Halve gold, revive Bowie, use actual Egress/church anchor; no new 530, Mitula scene or recruitment tail |
| Egress / Angel Wing | Pay spell MP8 / consume Wing before return; no victory tail. Retain actual church anchor and correct field state |
| Repeat victory with 530 held | Preserve source admission/result distinction and suppress one-shot after scene; ensure return restrictions remain coherent |

`Sf2OutcomeReturnPolicy`, `BattleOutcome` and the existing field return/program lifecycle are the
reuse points. The private outcome policy already chooses the first active member by ID, rather than
its initial generic living-actor fallback. It rejects a missing position; the source performs an
unchecked mapping/facing read for an unplaced member. Preserve that explicit unsupported-state
boundary rather than claiming equivalence for arbitrary corrupted/empty active lists. The usual
current Tristan anchor is Map15 (12,16) Up; a carried legal church anchor
can instead be Map2 (41,10) or Map36 (40,5). Source fallback (1,1) for Map1/0/35 is not permission
to invent a safe playable church. Validate the actual session's anchor. F530-held repeat battle
can expose alternate town/castle setups through outcome return as well as walking; the return
prerequisite below is mandatory before enabling that battle. Repeated admission and defeat/paid
retreat stay legal; an unavailable destination must not be hidden by suppressing the request.

## Map1 resources, working layout and reach

**Confirmed:** this is one 64×64 layout containing three areas, not three interchangeable copies
of Map0. ROM map header 0x95E9C selects palette 0 and tilesets [5,255,40,41,42]. Blocks at 0x95F92
decode from 1,620 bytes into 241 blocks; layout at 0x965E6 consumes 732 bytes for 4,096 words.
Map0/Map35 selected layouts, after flattening their 64 rows, equal both canonical and ROM words.
Map1 canonical words also equal the ROM. No missing split `.bin` file is needed for this bounded check.

| Area/resource | Source layout / consumer consequence |
| --- | --- |
| Main shrine | Bounds (0,0)–(23,33); battle uses only crop 24×34 and separate 48×48 terrain grid |
| Lore room | Bounds (25,0)–(50,20); accessed by CURRENT warp, not an explicit map reload |
| Taya room | Bounds (25,22)–(50,42); independent camera clamp and search targets |
| All three areas | Foreground/background origins 0; parallax 256; no autoscroll; layer 255 selects Plane A; SHRINE music 35 |
| Animated tiles | Animation 46, cache 64 tiles, rows (32,16,0x370,20) and (48,16,0x370,20); Map0's 32-tile phase is insufficient despite shared tilesets |
| Priority/palette | 57 high-priority tile words across 11 blocks; retain per-tile flags and palette 0, camera clipping and overlays |
| F430 copies | (2,12)→(2,13): C08B→C014; (20,12)→(20,13): C08E→C086. Blocked collision stays, graphics differ; these are not no-ops |
| Doors | (2,14)/(20,14) initially C48F; copy source (0,34)=10E9 produces an open warp marker. Existing door-before-collision/warp order is required |
| Other tables | No other-items or roof-copy rows; ordinary Search and chest handling still apply |

`OriginalMapTraversal.SelectActiveArea` currently returns no area outside all three bounds, whereas
the original has first-area fallback. Ordinary finite paths below stay inside defined areas. Keep
off-area malformed/forced positions **Unknown**; they do not justify a global camera rewrite now.

The finite geometry review follows current stair candidate selection, door opening before collision,
source warp order and area bounds, with state (x,y,two opened-door bits), starting (10,31).
It visits 1,422 such states /452 cells and reaches all three south-marker cells and at least one
adjacent cell for every listed interaction. **Inferred:** there is no static layout barrier in this
closure. The graph ignores actor occupancy, facing, dynamic followers, script timing and player
input; it does not prove natural accessibility. Reproduce it by applying the existing traversal
and door rules to the verified words, with the six ordered warp rows below; B must walk the routes.

| Source cell / order | Destination | Lifecycle |
| --- | --- | --- |
| 2,14 | CURRENT48,30 Up | Retain working layout/population/temp flags; rerun init |
| 20,14 | CURRENT27,8 Up | Same-map lifecycle |
| 48,31 | CURRENT2,15 Down | Same-map return |
| 27,9 | CURRENT20,15 Down | Same-map return |
| 10,32 | Map0 14,12 Down | Explicit fresh-map lifecycle |
| FF,32 | Map0 15,12 Down | Wildcard X after exact row; actual marker cells 11/12 use this row |

Explicit map entry clears temporary 256–383 and sets 80. CURRENT warps preserve temporary followers;
do not implement them by full reload. Fresh post-victory return rebuilds the map without re-admitting
the just-finished battle. Both entry columns, door sides and all three map areas need coverage.

## Lore, Search, Taya and membership

The setup has Taya 21 hidden at (63,63), eight BLANK lore entities 128–135 and object 136 at(44,26),
sprite 181. An invisible sprite does not erase the entity's motion/callback. The interaction operand
UP is face-on-interact flag 1, not an Up-only permission. The normal interaction query and source
counter reach should be reused.

| Entity | Cell | Texts | One geometry-only approach |
| --- | --- | --- | --- |
| 128 | 41,8 | 3665–3666 | 41,9 |
| 129 | 43,8 | 3667–3668 | 43,9 |
| 130 | 45,10 | 3669–3670 | 44,10 |
| 131 | 45,13 | 3671–3672 | 44,13 |
| 132 | 43,15 | 3673–3674 | 43,16 |
| 133 | 41,15 | 3675–3676 | 41,16 |
| 134 | 39,13 | 3677–3678 | 40,13 |
| 135 | 39,10 | 3679–3680 | 40,10 |

Each lore callback is repeatable with no flag guard. Statue description at(11,3) uses 432 and 4164;
an approach is(11,4). Taya's entity 136 callback and the description at(44,26) both check 841,
run `cs_5E772`, then set 841 only after return. Approach(44,27) is geometrically available. Neither
wrapper checks 530,21 or 53. Initialization checks membership flag 21 and hides object 136 far off-map
if already joined; this is independent of scene-completion 841. Do not collapse these flags.

The full Taya scene reveals her through three white flashes 30, moves object 136 to(63,62) and
Taya to(44,26), stages Peter/Astral, delivers 16 texts 3649–3664 and join service 446, joins member 21,
then restores Peter→Bowie and Astral 31→Peter and appends Taya to the actual follower tail.
Member21 is SORC level 11 with equipped Indra Staff92. The selected party/growth corpus, Taya field
sprite 50, portrait 21, name and class/weapon systems already exist.

JoinForce21 sets force membership 21; active membership 53 is set only when there is room below 12.
A full active force recruits her to reserve; a pre-held 53 is not silently normalized. Joining does
not reset her stats/inventory. Test both wrapper entry points, already joined vs 841 combinations,
capacity and interrupted/resumed scene state through actual supported save boundaries. Temporary
following and permanent force membership are different: CURRENT preserves the temporary chain;
explicit re-entry rebuilds it. Replay must not give a second member or starter inventory.

| Chest | Flag | Item | Geometry-only approach |
| --- | --- | --- | --- |
| 3,15 | 180 | Critical Sword65 | 3,16 or 2,15 |
| 19,15 | 204 | Mithril123 | 19,16 or 20,15 |
| 32,34 | 181 | Power Water9 | 32,35 |
| 34,34 | 182 | Healing Seed1 | 34,35 |

Reuse the source Search transaction: opened layout/flag and reward are coordinated, full-party
inventory failure restores closed state/clears the flag, and available joined-party capacity receives
the item. Empty/repeat Search uses existing services 397/417/423/412. Do not treat Orb dialogue,
hidden Harpy inventory and chest reward as one reward mechanism.

### Critical Sword name (#2802)

**Confirmed, static.** The shrine's accepted chest at (3,15) awards item 65. The Battle30
catalog assembly appended the two newly used enemy names while the selected name set lacked
`name.item/65`. The Galam predecessor also lacked that key. The selected catalog includes the registered
`names.zh-CN.jsonl` row for 65 while retaining the original item word and chest data.
[Catalog correction](localization-design.md#campaign-catalog-omissions-2802-2806) ·
[Selected pair](campaign-ending-publication.md)

**Confirmed, native Debug host.** Start on Map1 at (3,16) facing Up with F0/F32/F530
held, F430/F180 clear and the source initial loadout. Ordinary Search produces grant text
403 with chest flag 180, recipient ally 0 and item word 65. In zh-CN the baseline
shows `Critical Sword` in the Chinese award sentence, the field Item list and the
Member → Prepare → Equip page. The candidate shows `致命之剑` in all three places.
The award body is zh-CN with no body fallback in both runs. The incorrect baseline name
was the substituted operand. Confirm closes the award and returns field input.

Use the ordinary system menu's Settings → Display → Language and Apply in a disposable
profile. After the switch, the Item and Prepare views display `Critical Sword` for the
same third inventory slot. A fresh English start using that preference displays grant text
403 with `Critical Sword` and the same flag, recipient and item word. A start with F430
held entered Battle30. A facing value of zero at (3,16) searched the wrong direction. Use
Up (1) and let the map settle before Search.

## Return closure

**Confirmed:** F530 has no alternate Map0 or Map35 population. Walking south through them is
structurally supported. The four Map35→Map15 exits are (15,31)→(18,6), (16,31)→(19,6),
(24,16)→(4,10) and (4,15)→(7,3), facing Down. All four remain ordinary arrivals into the real
F530-selected `ms-map15-flag530` body. They are not campaign cutoffs.

The bounded extension reuses the preceding shrine audit. Its additional evidence is the pinned
Map2/15/36 setup files, the existing selected world/catalog, the
[Tristan population/service owner](../../../docs/research/chapters/northern-travel-mitula/tristan-entry-interactions-and-exits.md#f530-alternate-population-and-event-frontier),
[Skreech owner](../../../docs/research/chapters/northern-travel-mitula/mitula-return-and-skreech-recruitment.md)
and [Pacalon return owner](../../../docs/research/chapters/northern-travel-mitula/pacalon-return-frayja-and-battle31-admission.md).
The extra setup sources are small text inputs (approximately 50 KiB across the three maps).
In-memory `compile_maps` with `selected_setups={15: 'ms_map15_flag530'}` and then
`{2: 'ms_map2_flag530', 36: 'ms_map36_flag530'}` reproduces the population/event projections.
It does not generate a candidate, interpret gameplay or make unreachable compiled registry entries
part of the proposed closure. All three projected layouts equal their currently selected layouts.

### Finite church and refuge inventory

**Confirmed:** selected map definitions declare eight `churchSavepoint` values. The sixteen distinct
outcome `egress` values below add nine other refuge maps, giving seventeen destination identities
in their union. `FieldEgress.RecordAtChurch` changes the anchor only on a successful publication
at a declared church (with its existing Granseal conditions); an outcome refuge row is not proof
that any Save menu can select it. Cancellation, write refusal and merely opening church preserve
the prior register. `Sf2OutcomeReturnPolicy.FindEgress` first uses the live map's declared church,
then an applicable outcome refuge. Preserve this precedence and the actual saved `EgressMap`.

| Destination | Anchor / facing | Current role | Effect of adding F530 |
| --- | --- | --- | --- |
| Map3 | 32,13 Up | Church, outcome refuge | No530 setup; existing609/506/543 ordering and Record restrictions remain |
| Map5 | 11,6 Up | Earlier Grans church/refuge | Missing530 body; late28 also unadmitted. Earlier650 does **not** override530 |
| Map16 | 27,7 Up | Earlier Galam church/refuge | Missing530 body; earlier663 does **not** override530 |
| Map23 | 61,4 Up | Church/refuge | Existing762 body; no530 delta |
| Map25 | 12,11 Up | Church/refuge | No530 delta |
| Map2 | 41,10 Up | Pacalon church/refuge | Missing530 body: required addition |
| Map36 | 40,5 Up | Castle church | Missing530 body: required addition |
| Map15 | 12,16 Up | Tristan church/refuge | Missing530 body: required addition |
| Map6 | 11,22 Up | Refuge | Existing701/702 bodies; no530 delta |
| Map8 | 22,22 Up | Refuge | Existing708 body; no530 delta |
| Map9 | 8,9 Up | Refuge | Existing518 body; no530 delta |
| Map10 | 27,35 Up | Refuge | Existing722 body; no530 delta |
| Map13 | 18,25 Up | Refuge | Existing710/799/513 bodies; no530 delta |
| Map14 | 45,7 Down | Ship refuge | Existing458 body; no530 delta |
| Map22 | 5,8 Up | Desktop refuge | Existing522 body; no530 delta |
| Map26 | 4,36 Up | Floor World refuge | No530 delta |
| Map43 | 7,5 Down | Hawel refuge | Existing612 body; no530 delta |

The selected entry-program closures for the other fourteen destinations contain no F530 test.
`MapSetupSelector` uses **last held alternative wins**, matching the source loop. Therefore Map5/16
cannot be declared safe merely because650/663 are held. Those are real late-Grans gaps, but are not
ordinary carried anchors at this accepted post-Creed frontier: selected `ms-map14-initfunction`
writes14, `ms-map7-initfunction` writes6, Floor World writes26, and the mandatory accepted
[Creed restoration](creed-restoration.md) writes9 in `ms-map33-initfunction` after its scene and783.
The current campaign has no admitted return voyage to select a Grans church again. **Inferred:**
ordinary continuation of that accepted route cannot carry the old5/16 register into Battle30.
This is a progression-bound conclusion, not acceptance of arbitrary injected old anchors; a supplied
F530+Map5/16 state still reaches a missing setup and is not a passed return case. Later Grans travel
must admit those real bodies in its owning slice. Do not alter the existing register to hide such a
state, or claim that this preflight closes every synthetic combination of the seventeen rows.

For the current reachable return capability, Map2/36/15 are the additional F530 dependencies.
Their first ordinary movement is geometrically available without an entry cutscene: from15(12,16),
East/South/West are passable and initially resident-free; from2(41,10), East/South/West are likewise
available; from36(40,5), South/West are available. This is a finite word/population check, not observed
input. The facing priests are at15(12,15),2(41,8) across its existing counter, and36(40,4).

### Tristan population, callbacks and services

**Confirmed:** the F530 pointer table changes entities, entity events and zones; descriptions, item
events and RTS init are shared. There are eleven source rows: fixed ally20 plus ten NPCs. Ally20
does not consume NPC128; allocation deduplicates an existing ally mapping. The old twelve-NPC body
loses the elf male and fairy. Logical service indices shift and the item merchant becomes a walker.
The numbers below are logical identities, not fixed physical slots. W1/W2 here describe walking
radius, not dialogue controls; F means fixed `eas_Init`.

| Identity | Cell / facing; sprite | Motion | Callback / interaction mask; text or service |
| --- | --- | --- | --- |
| Ally20 | 63,63 Up; actual Skreech class sprite49 | F | Default RTS; no membership/820 guard suppresses allocation |
| 128 | 27,28 Down; Duck218 | W1 | Event0 /1;1979–1980, already selected |
| 129 | 14,28 Down; Beastman220 | W1 | 212_Event1 /1;1997–1998 |
| 130 | 31,12 Left; Beastman222 | F | 212_Event2 /3;1999–2000 |
| 131 | 20,14 Down; Dwarf226 | F | 212_Event3 /1;2001–2002 |
| 132 | 22,19 Down; Kappa221 | W1 | 212_Event4 /1;2003 |
| 133 | 10,25 Down; Elf224 | F | 212_Event5 /3;2004 |
| 134 | 15,6 Down; Warrior225 | W2 | 212_Event6 /1;2005 |
| 135 | 3,23 Down; Merchant193 | W1 | Event9 /1; item shop26 |
| 136 | 12,15 Down; Priest192 | F | Event10 /1; church, unlike old138/mask3 |
| 137 | 2,23 Down; Merchant193 | F | Event11 /3; weapon shop11 |

Mask1 faces the speaker; mask3 also restores the prior facing afterward. Preserve all five walking
origins/radii, the default callback and existing stock/prices/service transaction rules. Shared
descriptions remain (31,3)→432/4161, (2,27)→425/4162 and (22,14)→427/4163. Chest/other-item tables
are empty; the item callback is RTS. Four door and roof groups are unchanged. No rain-specific new
palette, atlas, animation, portrait or music is declared by this alternate setup.

The source zone row is exactly(24,18), before the default RTS. Its selected layout word is147D,
kind1400. Merely landing at an entry coordinate does not run it. The callback checks724, then820,
calls `cs_5D04E`, then sets820 only after return. Neither membership20 nor active52 nor841 is a gate.
For the new body, use the actual F530 event table; keep the old F530-clear body/table. The current
interaction query already selects a live table without rebuilding loaded actors. Source-zone
dispatch uses the loaded body's events: include the two flag-guarded zone tables in both bodies
if preserving a live530 change is required, using existing `requiredFlag`/ordered rows. This is a
finite content composition, not a second population authority or a generic dispatcher rewrite.
Patch the six new plain-dialogue programs with the same `useEventSpeaker` convention as the accepted
Tristan producer; reuse the existing Duck/service programs rather than overwriting them unreviewed.

### Skreech: the two missing operations and independent lifetimes

**Confirmed:** `cs_5D04E` currently lowers to130 instructions, with `fly` native calls at raw source
operations13 and93; both `setDest` calls and all inline motion/camera operations already lower.
The complete scene stages Bowie/Peter/follower31, places Skreech at31,33, sets layer16, runs nine
non-waited flight legs interleaved with awaited camera moves, then awaits destination26,18. Eleven
texts2006–2016, Peter's shiver/two jumps/three waited movement blocks and service446 lead to join20;
follow7→0/2,31→7/2,20→0/5 precede layer0 and return. Camera waits do not prove each replaced actor
leg finished. Skreech follows Bowie at the source diagonal offset, not Taya or the last follower.

`mapscriptengine_2.asm` csc2F reads actor/state words, writes layer16 for nonzero and0 for zero,
without an own-HP precheck. It does not change movement class, altitude, coordinates, collision
flags, shadows or membership. Minimum implementation: route `fly` through
`remake_exploration_scene.scene_operation`, admit a finite entity-layer instruction in
`ExplorationContentReader`/`StoryProgram`, and have `ProgramRunner` update only `Motion.Layer`
through its existing entity resolution. Do not reuse `SetEntityPriority`, which is a different bit.
The dispatch list in `remake_exploration_programs.py` needs the opcode; at997 lines it has room for
a one-line dispatch addition, not new inline semantics. No new flight engine is justified.

`EntityMotionState.Layer` already exists. `FieldLayout.Word/Offset` uses a nonzero field layer to
sample the secondary layout origin (Map15 offset0,32); `EntityActionRunner` already calls it.
`ExplorationPresentation` compares signed layer with window priority. Its actor coordinate origin
comes from the area's main plane, as in `VInt_UpdateSprites`; do not shift the rendered actor into
the roof plane merely because collision sampling changes. This separates two source consumers.
Existing state/renderer consumers are reusable; their combined scene playback remains unexecuted.

| Admission/state | Expected behavior and acceptance boundary |
| --- | --- |
|530 clear|No alternate zone or Skreech source row; old town remains usable |
|530 set,724 clear|No scene or820 write, even if20 already joined |
|530 set,724 set,820 set|No replay or follower/layer repair; keep actual party |
|530 set,724 set,820 clear|Run full scene even with20 prejoined; latch820 after return |
|Active count below12|Set joined20; rebuild lists; set active52; later rebuild reflects it |
|Full active count12|Join reserve20; do not clear a preheld52 or reset stats/items |
|Prejoined20,820 clear|No duplicate starter resources; source may activate52 if room exists |
|Prefix interrupted before join / after join / before820|Keep the reached prefix distinct; no false completion. Current product Save is unavailable while script/input ownership is busy |
|Fresh explicit re-entry|Rebuild ordinary followers and fixed20 at63,63; no ordinary20 follower row; preserve20/52/820 |
|CURRENT re-entry|Keep loaded actors/actions/temp followers and rerun shared RTS init; no automatic replay |
|Settled product Save/Continue|Preserve the actual bound setup, aliases, source action/follower bindings, party and flags; next ordinary action must work without scene replay |

Join20 is BDBT level11 with Great Sword in the existing initial definitions; it does not initialize,
heal or reset a preexisting member. The selected growth, name, sprite49, portrait20, battle ally
appearances/equipment and class rules already exist. Source own-HP checks differ among position,
action-install, destination and follow operations; use the existing scene semantics rather than
skipping the whole scene for a dead member. Field snapshots currently admit settled layers0/2 only;
the full scene resets20 to0 before ordinary control, so this task does not require mid-flight saves
or a save-wire change. `FieldVisitBindings` already restores the saved body by setup ID instead of
re-running entry; `FieldVisitSnapshot` must consume the new body on cold read.

### Pacalon town and castle: true anchor destinations

**Confirmed:** Map2 F530 selects nine NPC rows and a different description table. All event masks
are1, followed by default RTS. All named sprites are already selected. The two merchants and priest
keep their existing service programs, stock and prices, at new logical indices.

| Map2 identity | Cell/facing; motion | Sprite | Callback / content |
| --- | --- | --- | --- |
|128|22,25 Down; walk1|233|212_Event0;3595–3596 |
|129|41,26 Up; fixed|233|212_Event1;3597 |
|130|30,17 Right; fixed|233|212_Event2;3598 |
|131|8,21 Right; fixed|234|212_Event3;3599–3600 |
|132|34,7 Down; walk1|234|212_Event4;3601–3602 |
|133|21,7 Down; fixed|233|212_Event5;3603 |
|134|9,8 Down; fixed|193|Event7; existing weapon shop |
|135|15,5 Down; fixed|193|Event8; existing item shop |
|136|41,8 Down; fixed|192|Event9; church |

The shared init and default zone are RTS. Seven descriptions retain their coordinates; the well
at(6,5) changes description4149 to4150 with investigation428. This extra translated row is required,
not just the nine conversation rows. Other descriptions4144–4148/4151, items13/0 at(33,6)/(27,24)
and flags172/173 are retained. There are no chests. Northern rows19,0 and23,0 enter Map36 at20,30
and22,30 Up; the following wildcard-X row retains X. These remain real town/castle transitions.

Map36 F530 has fixed ally22 plus ten NPCs. Every event mask is1, followed by default RTS.

| Map36 identity | Cell/facing; motion | Sprite | Callback / content |
| --- | --- | --- | --- |
|Ally22|27,8 Left; fixed|actual Frayja sprite51|212_Event0; proposed interaction boundary below |
|128|25,24 Left; fixed|233|212_Event1;3308 |
|129|12,25 Down; walk1|233|212_Event2;3309–3310 |
|130|21,16 Down; walk1|233|212_Event3;3311–3312 |
|131|8,3 Down; fixed|233|212_Event4;3313 |
|132|5,22 Left; fixed|233|212_Event5; when257 clear,3314 then set257;3315 on each call |
|133|40,17 Down; fixed|233|212_Event6;3316–3317 |
|134|29,3 Down; fixed|231|212_Event7;3318–3319 |
|135|31,5 Left; fixed|233|Reused Event6;3291–3293 |
|136|31,11 Left; fixed|233|212_Event9;3320–3322 |
|137|40,4 Down; fixed|192|Reused Event12; church |

The real shared `ms_map36_InitFunction` checks joined22 and hides that mapped actor if set; it
does not run Frayja's offer or set811/82. The only zone callback is RTS. The offer is isolated in
the **active interaction** on ally22: when811 is clear, it calls `cs_5DA28`, then sets811 and82;
the scene would set431/433/434. Therefore a finite authored response at that interaction can return
control before calling the scene, without skipping any automatic entry/zone suffix. Preserve held
811's original no-op and all existing flags, including22/54/82; never fabricate their reset. This is
an explicit product frontier, not a claim that Frayja is implemented.

Castle descriptions, chest at(56,4)/flag176/Mithril123 and all other search rows are unchanged.
Temporary257 must clear on explicit entry and persist across CURRENT stairs. Four CURRENT stair
rows remain live: (2,4)→(52,3) Right, (52,3)→(2,4) Left, (55,11)→(5,12) Right,
(5,12)→(55,11) Right. Wildcard-X/y31 returns to Map2 at retained X,1 Down. Keep existing
Battle31-unavailable admission when431 is supplied; this slice does not produce431 or claim an
arbitrary future431-held save is supported. Normal anchor arrivals have no automatic Frayja offer.

### Exact future frontier and payment boundaries

Only three finite authored responses are proposed, while retaining original first-visit routes:

- Map15 F530 south wildcard-X/y31 request toward Map74(52,21): remain in town and allow reversal.
  Crossing farther would expose27/32 scanning, the Y61 condition527/811/not532→432, and71→78.
- Map2 F530 south wildcard-X/y31: replace current `map-2-switched-71` raw frontier with a readable
  return-to-control response. Keep its F530-clear Map71(22,16) route. Map78 is not selected.
- Map36 ally22 interaction while811 is clear: the response described above, before the offer.

Pacalon town/castle remain a usable local loop with shops, churches, Search, movement and saving;
this does **not** promise an F530 walking corridor from Pacalon back to Tristan. That southern
overworld continuation is the explicit next-chapter boundary. This limitation must be disclosed
by guidance after a legitimate remote church return; do not point back through an unimplemented
Map78 route. No boundary on Map35 or on repeated Battle30 replaces these return capabilities.

Battle defeat still revives Bowie and halves gold; B30 Egress requires8 MP, and battle Wing consumes
the actual selected item. `BattleRetreatContinuation` owns payment before its presentation/return
suffix; a later failure must not be mislabeled as unpaid. The return policy uses the saved church,
not the most recently visited city. On F530-held repeat admission the source clears430 but admits
that scan; loss/escape preserves530, while victory skips the one-shot Mitula scene and uses its
pre-scene return seed. Verify all three actual new church bodies, not only the usual Tristan anchor.

Field Egress is a different consumer: the selected eligible maps are66,67,68,69,70,71,72,73,74.
It requires399, walking mode and neither64 nor640; its spell payment clamps to min(MP,8), unlike
battle Egress's sufficient-MP admission. `FieldEgress.Begin` validates the real selected destination
before publishing payment. It is not enabled on Map1/2/15/35/36 by this task. Field Angel Wing is
currently a no-effect item on the explicitly bound indoor visits; it is not an implemented
overworld retreat capability ([separate #2542](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2542)).
The new Map1 default item callback is RTS; add Map1 to the existing indoor no-effect Wing binding
so its retained item/ordinary response is defined. Do not silently turn it into a teleport or
pretend the separate overworld-Wing work passed here.

## Cumulative return localization and resource budget

**Confirmed:** return content reuses all existing map visuals/animations/audio and field sprites,
including Skreech49/portrait20 and Frayja51/portrait22. No new return enemy, class, item or member
name is needed. Shared TOWN8/timerCB and JOIN19/timerC0 are selected. Only shrine media deltas in
the next section remain. Preserve all old media paths and setups; add alternate setup bodies,
new callback programs and translations rather than re-running the first-visit producers.

The complete new source-text set beyond the shrine is1997–2016,3308–3322,3595–3603 and4150:
**45 rows**. Source program traversal (excluding the explicitly stopped Frayja scene) plus direct
description rows also references3291–3293,4144–4148/4151–4163 and service/investigation rows already
translated. `_world_row` verifies exact source equality and token topology against the registered
corpus. All original English IDs already exist. Do not include untranslated original assets in Git.

| Compact UTF-8 serialization, `ensure_ascii=False`, separators comma/colon, no BOM/newline | Bytes |
| --- | --- |
| Selected Battle29 catalog:2509 texts/211 names | 250092 |
| Selected + all45 return rows | 254390 |
| Selected + return +84 shrine rows +2 enemy names | 262973 |
| Above + the three proposed frontier rows below:2641 texts/213 names | 263384 |
| Existing256 KiB limit / overflow | 262144 /1240 |
| This slice's producer output budget260 KiB / remaining headroom | 266240 /2856 |

These include complete proposed text, not an assumed reserve or shortened translations. IDs60006–60008
are free in the inspected selection; reserve them only after checking the implementation base.

| ID | English | Simplified Chinese |
| --- | --- | --- |
|60006|The southern route is not available{N}in this chapter. You can return{N}to town or Mitula Shrine.{W1}|本章节尚未开放南方路线。{N}你可以返回镇上{N}或密图拉神殿。{W1}|
|60007|The route beyond Pacalon is not{N}available in this chapter. You can{N}still explore the town and castle.{W1}|本章节尚未开放{N}帕卡隆外的路线。{N}你仍可探索镇上和城堡。{W1}|
|60008|Frayja's journey is not available{N}in this chapter. You can continue{N}exploring the town and castle.{W1}|本章节尚未开放{N}弗雷亚的旅程。{N}你仍可继续探索镇上和城堡。{W1}|

To reproduce the exact size, load the selected catalog, append the45 return IDs in ascending order,
then the84 shrine IDs listed earlier, then `name.enemy`47/91 from registered `names.zh-CN.jsonl`,
then these three authored `world.text` rows. Use `sf2tool.remake_localization._world_row` for every
source/translated row and `len(json.dumps(catalog, ensure_ascii=False, separators=(',', ':')).encode('utf8'))`.
Keep existing values and order. Frayja's unopened scene dialogue is not part of this stopped closure.

### Fixed admission capacity versus this slice's output budget

**Confirmed:** a bounded streaming pass over the registered complete `source.jsonl` (2858848 bytes)
and `names.zh-CN.jsonl` (105738 bytes) finds4267 unique `world.text` rows and337 unique names:
30 allies,32 classes,128 items,44 spells and103 enemies. Only identifiers and serialized-row byte
counts are retained; no complete catalog, asset or new candidate is emitted. Work is linear in the
approximately2.83 MiB input; memory is O(4604 identity/size entries plus the existing250092-byte
selected catalog), with a few bounded merge dictionaries. The scalar report is6641 bytes, below1 MiB.

Using the current reader's row shapes and the selected291-byte empty-array envelope gives the
following compact UTF-8 projections. This deliberately bounds **all registered rows**, including
unused/earlier content, rather than claiming an exact remaining-mainline dialogue selection.

| Full registered-content capacity projection | Bytes / count |
| --- | --- |
| All4267 registered translations +337 registered names | 412108 bytes |
| Union with selected values, six existing authored rows60000–60005 and three proposed rows60006–60008 | 413163 bytes;4276 texts/337 names |
| Conservative same-ID variant bound, taking the larger registered/selected serialized row | 413163 bytes |
| Additional bytes beyond this slice's263384-byte projection | 149779 bytes |
| 260 KiB admission compared with full bound | 146923 bytes short |
| 384 KiB admission compared with full bound | 19947 bytes short |
| 512 KiB admission compared with full bound | 111125 bytes free (21.2% of cap) |

Reproduce without writing the expanded catalog: stream each JSONL row into
`{"namespace": "world.text", "id": id, "text": translation}` or
`{"namespace": namespace, "index": index, "text": translation}`; count its compact UTF-8 size
using the serialization above. Reject duplicate identities. For overlap with selected values,
take the larger size for the conservative bound; include the nine distinct authored IDs. Sum
`291 + sum(textRowBytes) + (textCount - 1) + sum(nameRowBytes) + (nameCount - 1)`.
The selected envelope already includes empty-array brackets; commas are the only extra separators.
This counts all names, not only currently known classes/enemies, without making them admissible.

The existing `_world_row` conversion also reports81 `unsupported token` refusals in the full
registered set. They are retained diagnostic limits, not removed from the byte estimate or fixed
by this task. The bound includes their raw translated row sizes. Maximum registered text is147
UTF-16 units (largest serialized row372 bytes); maximum name is6 units. These measurements do
not prove whole-corpus source/token validity or actual reader admission, nor bound unregistered
future rewrites. New corpus or authored growth must be measured under its owning slice.

**Decision:** use a fixed **512 KiB gameplay/world.text admission cap** in both
`DisplayCatalogReader` and Godot `GameText.Bind`, retaining the entry catalog's256 KiB cap.
260 KiB fixes only this chapter;384 KiB cannot hold even this conservative registered-content
projection.512 KiB is the next power-of-two bound above it and leaves measured room for future
authored content, avoiding repeated reader/adapter edits at each chapter. A1 MiB admission is not
justified. The raw input bound doubles from256 to512 KiB; parsing remains bounded by bytes before
strict UTF-8 decoding/JSON parsing. Preserve source identity, namespace, duplicate, token topology,
row count tied to loaded originals,8192-unit text,337-name,128-unit name and known-name guards.
The larger byte cap does not admit unknown source rows or future gameplay by itself.

Keep this producer's output budget at **260 KiB**, independent of the512 KiB admission ceiling:
the263384-byte slice has2856 bytes of production margin. Growth beyond that budget requires a
measured content/resource review, not automatically consuming the full admission allowance.
Earlier fixed-scope producers and old `remake_localization.py` catalog-building commands keep their
own256 KiB budgets; this composition reuses `_world_row`, not those historical whole-catalog commands.
No blanket producer-limit rewrite or new configuration/format is needed.

During B, read the actual slice catalog through both production reader and `GameText.Bind`; the
latter has its own pre-read size check. Verify Debug/Windows selected-path resolution, Chinese
dialogue/names and language switching without `overlay-unavailable`. Directly check the512 KiB
gameplay and unchanged256 KiB entry refusal edges, malformed UTF-8/source/row failures and recovery;
do not add a test suite for the validator. No SDK/reader execution occurred in this capacity audit.

## Resource delta and predecessor preservation

**Confirmed:** the current field presentation contains 59 map payloads, 185 sprites, 47 portraits and
124 audio records. The following missing sets come from actual selected IDs, not historical research.

| Surface | Reuse | Required delta / acceptance |
| --- | --- | --- |
| English | All 51 opening/after rows 2760–2810,32 Taya/lore rows 3649–3680 and 4164 already present | Bind real programs; rows alone are not coverage |
| Chinese | Existing generic services, Taya/Skreech/Frayja names | Add 84 shrine and 45 return rows from registered corpus, three frontier rows and enemy names91 Zalbard/47 Harpy Queen; preserve existing rows/order |
| Field sprites | Main party, Astral, Taya 50, EFFECT1 sprite 63, Orb 172, object 181 and the six other enemy kinds’ field sprites are present | Add 111 Harpy Queen, 155 Zalbard, 215 Mitula; no invented sprite 240 requirement |
| Portraits | Taya 21, Astral 31 and ordinary party | Add 36 Mitula and 43 Zalbard, including orientation |
| Battle bodies | Gargoyle 24/palette 0, Knight 3/2, Orc 10/2, Wizard 38/0, Monk 41/2, Wyvern 26/0 already occur in selected scenes | Add Zalbard 47/0 and Harpy 25/1; compose their actual frames/sequences, not substitute recolors |
| Battle scene | Existing ally appearances, equipment, spell icons and bolt/freeze/blaze/flame/heal/debuff families | Bind backdrop/ground 20, all live force combinations and actual enemy casting/impact; verify scene reader cap |
| Map1 | Shared tileset/palette family and existing map/area/priority readers | Own 241-block atlas, layout, three areas, animation 46 phases, flag/door/chest tables and population |
| Music | SHRINE35 and BATTLE_THEME_1 34 at timer BD; JOIN19 at C0 present | Preserve source transitions; battle area retains shrine music after before scene as specified by consumer lifecycle |
| Effects audio | Lightning 81/82 and battlefield death 116 at BD present | Intro lightning 118 is selected only at C2; before switches music 34 to BD, so 118/BD is missing. Do not substitute the wrong timer recording |
| Fonts/names/save label | Existing bilingual renderer and all 30 force definitions | Add authored shrine/guidance/save-location labels; currently map 1/battle 30 falls through to unknown location |

The cumulative catalog above is263384 bytes, within the260 KiB producer budget and the proposed
512 KiB fixed gameplay admission. Keep product guidance/save labels in their existing localization owners; those
PO/C# strings do not enlarge the world catalog. Correct-timer118 availability outside the selected
package is **Unknown**: inspect registered audio provenance before a separate bounded preparation/
capture decision. Phase A did not capture audio or judge listening quality.

`remake_battle29_content.py` expects the Tristan predecessor shape (59 maps and its older catalog).
It must not be rerun against the selected successor or used to recreate an earlier world and append
Map1, losing later services/setups. A finite `remake_mitula_return_content.py` should compose the
three real return bodies into the accepted Battle29 world. Then `remake_battle30_content.py` should
consume that accepted composition, preserving existing map/program/catalog values and order except
the declared additions and boundaries. Reuse existing map/scene/audio helpers; do not copy a complete
old candidate and call that a fresh build. Retain first-visit bodies, service callbacks and old-package
guidance. The two implementation steps may share one final publication; an inactive return-only
intermediate does not need selection merely to prove its implementation.

`remake_battle_scene_content.py` currently permits battles 1–29 and 44; extend that finite admission.
`PrivateBattleEncounterReader` likewise lacks 30. `PrivateBattleScenarioReader` needs the private
drop tuple above; its private source-backed construction does not use the authored
`EnemyItemDropReader` whitelist, so adding 123 to that separate whitelist is not justified here.

## Proposed B ownership and acceptance

These are candidate paths, **not Phase A write authorization**. Main-gate must reserve shared paths
against current worktrees before implementation. All production changes consume accepted main;
publication/selection remains a later, separately authorized action.

| Candidate path, repository-relative | Purpose / credible failure addressed |
| --- | --- |
| `src/sf2tool/remake_mitula_return_content.py` (new) | Add real Map2/15/36 F530 bodies, callbacks/Search, full return translations and three next-chapter responses; preserve predecessor bodies/services |
| `src/sf2tool/remake_battle30_content.py` (new) | Consume accepted return composition; add Map1 scenes/setup/search/warps and full battle/media/catalog closure, with all four cave returns and legal repeated Battle30 |
| `src/sf2tool/remake_exploration_programs.py`; `src/sf2tool/remake_exploration_scene.py` | Dispatch/lower the two source fly calls to a finite layer write; keep semantics out of the997-line dispatch owner |
| `remake/src/Sf2.Remake.Application/Content/Scenarios/StoryProgram.cs`; `remake/src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs`; `remake/src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs` | Declare, admit and execute the entity-layer operation through existing entity resolution; reader is980 lines, so keep addition bounded below1000 or extract its affected responsibility |
| `remake/src/Sf2.Remake.Content/Localization/DisplayCatalogReader.cs` | Set fixed world.text admission cap512 KiB; preserve entry cap and existing per-row/source validation |
| `remake/game/src/Localization/GameText.cs` | Match gameplay Bind's pre-read cap512 KiB; preserve EntryCatalog's256 KiB cap and overlay recovery behavior |
| `remake/src/Sf2.Remake.Content/Persistence/OpeningLoadoutBindings.cs` | Include new indoor Map1 in the existing no-effect Wing binding; no overworld Wing feature |
| `src/sf2tool/remake_battle_scene_content.py` | Admit30 and compose actual enemy/ground resources through existing machinery |
| `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs` | Register pinned Battle30 inputs and geometry |
| `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs` | Bind hidden-row drop without inventing spawn or changing authored format |
| `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleActionBindings.cs` | Zalbard's exact physical prowess selection |
| `remake/src/Sf2.Remake.Domain/Battles/State/EngineBattleState.cs` | Finite missing critical/double/counter profile; reuse existing arithmetic |
| `remake/src/Sf2.Remake.Content/Scenarios/PrivatePostVoyageGuidance.cs` | Capability-aware shrine, lore/Taya and current boundary targets, including 530-set south travel |
| `remake/game/src/Localization/GameText.Guidance.cs` | Paired English/Chinese objectives and next steps |
| `remake/game/src/Localization/SaveLocationNames.cs`; `remake/game/src/Localization/GameText.Keys.cs`; `remake/game/localization/en.po`; `remake/game/localization/zh_CN.po` | Map1/Battle30 product-save location and paired authored labels; retain existing PO conventions |
| `remake/tests/Sf2.Remake.Engine.Tests/Battle30RulesTests.cs` (new, bounded) | Actual rule/session behavior for missing prowess and coupled outcomes/join; no producer/report tests |
| `remake/tests/Sf2.Remake.Engine.Tests/MitulaReturnTests.cs` (new, bounded) | Actual layer-only mutation, Skreech conditional join/capacity, real anchor return/payment and settled snapshot behavior; no tests of producer/planner/validator programs |
| `remake/tests/Sf2.Remake.Engine.Tests/PostVoyageGuidanceTests.cs` | Actual guidance query across old/new capabilities and live flags |
| This owner; `remake/docs/godot/objective-guidance.md`; `remake/docs/application/remaining-campaign-risk-baseline.md`; `remake/docs/capability-status.md`; `remake/docs/application/pacalon-first-visit.md`; `remake/docs/application/tristan-first-visit-and-caves.md` | Update affected current capability/boundary statements only after implementation acceptance; serialize shared owners |

The inspected base is `5ff9ba4f`; the preflight was subsequently updated onto accepted
`1f2df8ba23f5844ad33b9bd927491ae023f8ef0d`. The accepted UI changes do not change the selected pair,
source or gameplay rules inspected here. The shared `GameText.cs` change removes a small-text
settings label, leaving both catalog admission guards unchanged; B must use the current UI owners.

Implement in causal order, with separate reviewable commits or two dependent Issues:

1. **Real return capability:** admit Map2/15/36 bodies, services, Skreech layer operation and complete
   localization/capacity, plus the three finite future boundaries. Independently verify controlled
   legal F530 anchor arrivals, first operations, payment through existing admitted return consumers
   and current-format persistence. Actual Battle30 repeat/outcome cases belong to step2; this step
   does not claim ordinary new F530 progression before the shrine entrance exists.
2. **Shrine entrance and Battle30:** consume the accepted return capability, add the existing full
   shrine/battle/Taya matrix and guidance, then enable both real Map0 entrances. Independently
   accept the ordinary predecessor-to-victory-to-return chain and combined package closure.

Do not enable the entrance between these dependencies or split tickets by individual enemy. No
generic movement system, save schema, return-policy or renderer change is currently required.
Existing `EntityMotionState`, `FieldLayout`, `EntityActionRunner`, `ExplorationPresentation`,
`FieldVisitBindings` and `FieldVisitSnapshot` remain reuse surfaces. If an actual failing state
requires another path, name that state and coordinate ownership before editing it.

Guidance must keep old `battle29-v1` at its real northern stop. For the new pair, derive targets
from admitted maps/programs and live 430/530/841/21, not a second quest-state store. Hide during
battle/script, recompute after control resumes and after cold Continue. After victory, north-bound
old goals must not reappear during south travel. Taya and Skreech are conditional/optional; do not
point at an unavailable zone, completed recruit or invisible actor. After a Pacalon church return,
describe the usable town/castle and southern boundary rather than claim a route back to Tristan.
Use the existing query and localization mechanisms; no new UI mode is required.

### Independent acceptance sequence

1. **Fresh candidate and actual readers:** generate once into new ignored output from registered
   inputs; load the candidate itself with production map/scene/catalog/session readers. Compare all
   predecessor dependencies and only declared changes; retain failures. Read all 16 enemy rows,
   three areas, script/action closure,129 source translations plus three authored rows, two names
   and actual resource references. Read the263384-byte catalog through the production reader and
   directly check unchanged malformed/source/oversize refusal boundaries. Preserve
   prior encounters, services, current saves and four-role selection independence.
2. **Real engine behavior:** run the dedicated affected unit project and adapter compile. Exercise
   legal active/dead/reserve party states; all ability families, AI commands and region transitions;
   packed two-turn boss ordering separate from doubles; hidden slot remains hidden in fresh state.
   Test the missing prowess combination rather than testing the reader's switch statement.
3. **Production GameSession controlled seams:** ordinary admissions from both Map0 cells; first/repeat
   480 arms; actual legal boss lethal action with living other enemies; defeat/Egress/consumed Wing;
   source return seed vs scene positions; fresh layout/population and first ordinary action. Use
   existing controlled scenario inputs for legal random conditions only where comparison needs them.
4. **Shrine behavior:** walk both doors/CURRENT loops and three areas; all eight lore callbacks,
   statue, both Taya entrances, four chest outcomes including full inventory/repeat; active-capacity
   and already-joined states; leave/re-enter to distinguish permanent members from temporary followers.
   Cover all four ordinary cave-to-Tristan arrivals and F530-held repeated Battle30. No assertion of
   natural hidden reinforcement or Ground Orb reward is allowed.
5. **Product persistence:** current-format actual product Save → terminate that owned process →
   independent new-process Continue → next ordinary action, for battle and post-victory field/Taya
   state, and settled Map15/2/36 actual church saves. Cold read must select the saved body, preserve
   530/724/820/20/52 and actual follower bindings, then admit the next ordinary action without replay.
   Do not substitute JSON roundtrip or managed-only restore for this product evidence.
6. **Return behavior:** test724 clear/set,820 clear/set,20 already joined/unjoined and legal active
   capacity below/full12; join must not duplicate/heal/reset resources or silently clear52. Run the
   entire Skreech scene and first move/interaction; show that Save is busy during layer16 and settled
   layer0 restores. Cover explicit entry vs CURRENT. For each real saved church2/15/36, exercise
   Battle30 loss,8-MP Egress and consumed Wing, flag530 preservation and first lawful arrival action;
   field Egress uses its separate min(MP,8) path from an eligible overworld. Verify payment failure
   prefixes at their real commit boundary, not a fabricated refund. In Map2/36 exercise actual
   merchant/priest services, changed well4150, castle stairs/local loop, fresh-vs-CURRENT257 and
   save/cold-read/next operation. Frayja has no onLoad/zone activation; the explicit interaction
   boundary returns control with811/82/431/433/434 unchanged. Keep existing future431 admission
   unavailable. Indoor Map1 Wing is retained/no-effect; overworld Wing is not acceptance here.
7. **Native representative scenes:** inspect running state/input/projection/errors; no screenshots.
   Separate natural predecessor entry from injected legal midbattle controls, and state playback from
   listening. Observe full Mitula conclusion and its first ordinary action, not only scene enqueue.
   Verify normal and near 4K actual client projection where area/palette/priority/camera changes matter.

**Historical Phase A suggestion, superseded for #2566:** the following ten-scenario/91-minute
reservation is not a current execution requirement. The minimum three-process chain and
180/300/180-second bounds above replace it; existing rain/UI evidence is reused. The current
lane allowance is2GiB, each complete candidate465MiB, the two-candidate reproduction pair930MiB
logical bytes, external task outputs32MiB, each receipt1MiB and native process family3GiB.
No third candidate or automatic corrective launch is authorized.

The earlier suggested reservation was **ten bounded scenarios**, scheduled after the other lane released its
owned instance/port. (1) ordinary Map0 entry/opening/first turn ≤8 min; (2) controlled representative
boss BOLT2/two actions and Harpy silence/FREEZE2 ≤6 min; (3) lawful boss finish with survivors,
complete after scene/first move+interaction ≤15 min; (4) room loops/Taya/Search/cave return ≤12 min;
(5) battle Save/new-process Continue/next action ≤6 min; (6) field Save/new-process Continue/next
action and alternate viewport projection ≤8 min; (7) Tristan full Skreech/ordinary service/settled
Save and cold Continue ≤12 min; (8) repeated Battle30 outcome/payment representatives ≤8 min;
(9) real Pacalon town anchor/shops/well/church Save and cold Continue ≤8 min; (10) castle anchor,
stairs/Frayja boundary/church Save and cold Continue ≤8 min. Total ceiling91 min, not ten installations.
Reuse the owned instance except the persistence-required process boundaries. Managed checks
carry exhaustive ability/flag combinations; do not create an enemy×language×viewport native matrix.
If an observation fails, retain its exact state/error and rerun the affected seam after correction,
not the whole reservation. A new coupled dependency requires scope review before more runs.

### Resource and publication plan

These are **Inferred planning bounds**, not a generated candidate or measured peak. Current Windows
closure is 441.9 MiB. Map1's 241 blocks versus Map0's 505, two new enemy palettes/bodies, two portraits,
three field sprites, scene programs and correct-timer audio suggest roughly 5–15 MiB additional
delivery payload. Target a new closure ≤465 MiB, world ≤124 MiB (reader 128 MiB), each scene <8 MiB,
and producer catalog ≤260 KiB with exact projection263384 bytes and2856 bytes output headroom.
The separately planned fixed gameplay admission is512 KiB; it is not this slice's output allowance. Return
content adds no raster/audio assets: the compact scalar compiled-instruction inventories are15130
bytes for Map15 and10270 bytes for Map2/36, including reused/unreachable programs, not a candidate
closure. Three alternate bodies/programs/frontiers are budgeted ≤128 KiB of metadata (Inferred,
including composition overhead). Keep world below124 MiB with at least4 MiB reader margin; the
selected world is115866317 bytes. Measure actual compact
serialization before further additions. Exceeding a bound triggers a resource review, not silent
cap growth or asset omission. The catalog adjustment above is the sole measured capacity proposal.

Pilot the new map/scene scalar size inventory before the full candidate. Fresh generation is
O(retained bytes + new decoded pixels); base 64/JSON RGBA expansion and Python object overhead dominate
peak, not ROM size. Reserve2 GiB working memory initially and stop/replan above that measured peak.
Reserve at least 2 GiB free disk before generation/publication: one ≤465 MiB candidate, a second
published copy or staging copy, ≤465 MiB Windows staging, and ≥0.5 GiB margin. Existing canonical
predecessors remain outside that budget and immutable; do not count hardlinks as guaranteed savings.
One producer and one native owner at a time; no new downloaded tools or model/API generation costs
are required by this plan. Correct-timer audio preparation, if unavailable, gets its own measured
bounded budget before execution. CPU runtime is unmeasured; use the initial finite producer pilot
to set its ceiling before a full run rather than promising a fabricated duration.

Publication must retain a rollback-capable old four-role pair, verify new members through actual
Debug and Windows resolvers, and test from an output location independent of task scratch. A save
created in Map1/Battle30 cannot be promised to load in the older pair that lacks that content.
Selection is not changed by Phase A or by a merely passing private candidate.

## Phase A acceptance boundary

The static source/consumer/resource matrix is complete enough to dispatch the two causally ordered
implementation steps under the accepted real-return scope and proposed next-chapter boundaries.
The finite anchor audit closes the additional current-route Map2/15/36 dependency; older Map5/16
F530 bodies remain an explicitly excluded later-Grans combination, with the progression inference
and unsupported supplied-state boundary above. Remaining **Unknown** items are production execution
of the new composition, original natural hidden-enemy reach, exact hardware visuals/timing/audio,
peak resources of the combined composition and correct-timer118 beyond the selected pair.
They are not automatic H3 or full-research work queues.

Phase A checks are direct UTF-8/LF, links/anchors, table structure, scope/private-boundary and diff
inspection; the clean committed dependency planner must select zero executable partitions. Actual
exact-head CI belongs in the PR/handoff. Phase B not having run is the agreed boundary, not a failed
Phase A gate. Source identities and reproduction above are durable; local diagnostic reports are
review scratch and are retained only until main-gate accepts and owns their cleanup.
