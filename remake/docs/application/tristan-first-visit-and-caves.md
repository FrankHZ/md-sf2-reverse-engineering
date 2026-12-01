# Tristan first visit and caves

[Issue #2531](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2531) ·
[Phase A assignment](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2531#issuecomment-7290204061) ·
[Campaign scope](remaining-campaign-risk-baseline.md)

## Rain-return prerequisite

The separate [rain-return candidate](battle30-mitula-shrine.md#rain-return-implementation-and-acceptance-2573), accepted through [#2579](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2579) but unselected, implements Map15 F530 population, the complete Skreech scene, ordinary services and all four cave returns. Managed checks, native layer/membership, Church Save and independent cold Continue gameplay pass. The related original castle cold Quit failure [#2577](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577) remains open with cause **Unknown**. The [Battle30 candidate](battle30-mitula-shrine.md#shrine-implementation-and-verification-boundary-2566) adds Map1/Mitula/Taya while preserving these returns and F530. Its owner records the bounded southern-return acceptance. The F530-clear body and selected package remain intact; the formal selected shrine-entry endpoint is still Map0.

## Agreement and evidence

High rigor follows the Issue's scope agreement because one visit couples field programs,
commerce, carried battle capabilities, presentation and cold Continue. The accepted [formal pair](#formal-selected-pair)
starts at the selected Battle28 journey's east doorstep, covers F530-clear Tristan
services and ordinary walking through Map35, and ends on the cave side of the two shrine exits
with an explicit, localized chapter boundary and a way back. Rain-state Tristan, Skreech,
Map0 exploration, Battle29 and the shrine interior belong to later slices. Formal selection is separate from installation into a running player session.

**Confirmed:** the retained [predecessor pair](battle28-bridge.md#formal-selected-pair),
accepted at `1bbef1cbcc94c95eecbc227b9193ff507f4d6199`, is `battle28-v1` and `campaign-zh-cn-battle28-v1`. The format-2 world has gameplay revision 4,
57 map definitions, 1,412 programs, 4,271 English texts and 28 additional encounters. Its paired
catalog has 2,444 text rows and 207 names. Map74 row 2 is still a frontier. Maps 15, 35 and 0
and encounter 29 are absent. Retain Map74's accepted bridge rows 3/4, zone programs, search,
existing battle routes and every unrelated map and program.

**Confirmed:** checks use [pinned SF2DISASM c834c652](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm),
the registered canonical map import verified by `checked_canonical`, and the registered
2,097,152-byte USA retail ROM. `uv run --locked sf2 rom verify` returned PASS with header and
computed checksum 8921 and SHA-256
`9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`. Source symbol names
and ordinals below use the pinned tree. The [town evidence](../../../docs/research/chapters/northern-travel-mitula/tristan-entry-interactions-and-exits.md),
[cave evidence](../../../docs/research/chapters/northern-travel-mitula/tristan-caves-and-shrine-exterior-admission.md)
and [Map74 evidence](../../../docs/research/chapters/northern-travel-mitula/battle27-outcomes-through-tristan-admission.md)
own the original behavior.

**Unknown:** natural original transit, interrupted entry and hardware/service timing. Phase A
used static source and compiler inspection. The candidate observations below are remake
consumer evidence, not original runtime evidence or permission to distribute private content.

## Formal selected pair

The [selection](../content/metadata/selection.json) pairs `media/gameplay/tristan-v1` with
`media/display-catalog/campaign-zh-cn-tristan-v1`. Opening `hd-v1` and entry `witch-v1`
retain their prior selection. The reproduction recipe below deliberately consumes the retained
Battle28 predecessor, not this successor.

**Confirmed:** all 183 gameplay files and the separate catalog match the accepted fresh
candidate byte for byte. The 182 unchanged members reuse immutable canonical predecessor files;
the world and catalog are independent regular files, allocating 115,415,781 new bytes. The roles
have no directory links. All 12 Debug bindings and 210 Windows delivery inputs resolve within
canonical media. Delivery totals 444,852,655 bytes, with only the world/catalog payloads changed;
the public metadata projection has 2,884 rows. Repeating the read-only comparison requires no
new publication bytes. All 2,444 predecessor text rows and 207 names retain values and order.

With producing checkout scratch unavailable, the actual campaign and product readers accept
the published pair: 59 maps, 29 encounters, 2,466 texts / 209 names, zero catalog diagnostics.
Actual GameSession input enters Map15 from Map74(52,21); product-policy field capture is allowed.
The prior native cave slot restores on the published inputs with exact visit, party and register
recapture, returns Empty from Search and restores ordinary input; the slot bytes remain unchanged.
This is a published-input consumer check, not a new native run, Windows export or player install.
The earlier cold native displacement limitation below remains unchanged.

Rollback selects both `battle28-v1` and `campaign-zh-cn-battle28-v1` with their matching metadata
projection. Those retained roles lack Maps15/35 and cannot restore saves made there; use a compatible
earlier slot. Map0/Battle29, rainy Tristan/Skreech and overworld Wing #2542 remain outside acceptance.

## Phase B candidate and acceptance

The [Phase B dispatch](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2531#issuecomment-7290976687)
authorizes a private successor, not formal selection. The committed
[producer](../../../src/sf2tool/remake_tristan_content.py) adds Maps15/35 and seventeen programs,
replaces only Map74 event2, and appends one authored English boundary. Its paired catalog adds
21 source-matched translations, that boundary and names39/79. The candidate has 59 maps,
1,429 programs, 29 encounters including the root, and 2,466 catalog texts / 209 names.
Opening and entry roles remain the selected inputs. Battle29, F530-set/Skreech, overworld
Wing [#2542](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2542) remain outside this slice.
Publication is accepted separately in the formal pair section above.

**Confirmed:** `candidate-final-fresh` was made from a nonexistent directory by the producer
committed in `8458d271`, with no JSON patching. Its world is 115,169,697 bytes; the paired
catalog is 246,084 bytes; the directory is 406,917,050 logical bytes. Direct comparison
matches the corrected native pilot byte for byte, all 182 unchanged predecessor gameplay
members, all old program/text/visual prefixes and the old catalog's row order. The only old
map difference is Map74 event2. Unchanged files are read-only same-volume hardlinks; the
world and catalog are independently written.

The nine raw `txt` NPC bodies explicitly use the existing event-speaker binding. Pinned
`mapsetupsfunctions_1.asm:RunMapSetupEntityEvent` installs `CURRENT_SPEECH_SFX` from the
interacted entity before those calls; generic raw DisplayText lowering alone loses that
context. This bounded binding restores actual speech without changing shared compilation,
descriptions or the authored speakerless stop. Shop/church greetings retain the existing
`PrivateServicePrograms` wrapper.

| Boundary | Direct result |
| --- | --- |
| Admission and ordinary entry | The actual campaign reader, product `OpeningNewGameReader`, display reader and `GameSession` accept the final pair. Ordinary North from Map74(52,21) reaches Map15(31,30). Controlled campaign-start policy correctly refuses product field save; the separate product-policy fixture accepts it. |
| Town managed matrix | All nine two-text bodies, three descriptions, two stock lists, buy/sell/800-gold repair, Raise/Cure/ordinary Promote, church Record and next movement pass. F530 changes suppress stale church access; the default zone leaves F820 unchanged. |
| Travel and persistence | All fifteen ordinary warp rows (five town, four returns and six CURRENT), both cave stops with F429 clear/set, all three chests, full inventory, repeat and empty search pass. Actual v6 encode/read/restore retains visit/party/register values. A controlled changed flag distinguishes retained CURRENT working block D802 from Rebuild's D801, preserving population origins and aliases. |
| Item consumers | Both indoor Wings return NoEffect without consumption. Milk grows DEF within +2–4 and is consumed. All twelve stock weapons can be bought/equipped; 78 legal appearance keys resolve through all 29 merged scenes (2,262 lookups). Chrome79 allows distance1 and rejects2; Great Axe39/Guardian91 perform real attacks; Indra92 drains MP and damages its item word. Actual battle Seed heals. Field EGRESS and paid battle Wing return to the live Tristan refuge. |
| Walking recovery | Actual no-scroll walking markers heal eligible living allies before fade/load; Preserve and Rebuild retain the expected visit/custody state. Scroll and pure Validate remain unchanged. Real queued `ScriptWarp` and CURRENT script transfers preserve damaged parties because their existing `sourcePlacement` discriminator excludes them. Raft, FieldEgress and outcome recovery keep their owners. Throwing or invalid recovery policies return sanitized InvariantFailure through the existing dispatcher boundary, retaining committed movement/observations without publishing recovery, fade or destination state. |
| Native town | Hidden Dummy-audio run enters from the doorstep; Chinese adjustable NPC1981/1982 emits75 with requested CB, selected D2, Start/Playing and lawful same-slot replacement/finish. Both shops buy successfully; Raise/Cure/Promote return control. The town-only read-only seed refuses disk save as designed. A subsequent writable journey actually publishes the church record, F399 and Map15 anchor. |
| Native caves and cold Continue | Three chest awards and repeats, internal CURRENT legs, both cave-side Chinese notices, return to town and church save pass. Save & Quit publishes slot1. A fresh process uses title/Witch/slot selection and acknowledgement, preserves F177/F178/F203 and D802, reports the north chest Empty, returns control and quits normally. The saved and cold map/party/flags/position/layout contents match; the `cold-next-move` receipt remains at (21,5), so it does not prove displacement. The complete finite route matrix above is managed coverage, not a claim that every row was independently walked natively. |
| Native first use | A labeled controlled promoted Battle26 continuation uses Indra at an actual target: selector10/SPOIT, five MP drained, Damaged word476, mounted VICR body and weapon92. Ordinary Wing payment returns to Map15; the shop quotes800 and restores word220. The next movement and ordinary Quit succeed. |
| Map35 projection | The existing single-pass representation mounts Map35 terrain, actor and opened-chest state without adapter errors. Observed background/high/actor order is retained; no concrete priority failure justified the conditional renderer edit. No claim of original VDP equivalence follows from these observations. |

Native inputs are controlled disposable fixtures, not a natural full-campaign progression.
Five launches total were used: failed town, town retry, caves, cold Continue and stock. The
longest receipt span was about326 seconds; the conservative movement debit is489, including
200 reserved for early inputs before exact counting. Every run's compact outputs are below
2 MiB; combined external children occupy547,208 bytes. The final lane was about1.41 GiB
logical. Fresh producer peak working set was329,293,824 bytes (314.04 MiB); final actual
reader process peak was1,525,735,424 bytes (1.42 GiB). The first Godot process peaked at
1,513,299,968 bytes; later native peaks were not sampled, so no measured all-run memory
maximum is claimed. No screenshot, H3, full research suite or player data was used.

**Remaining limits:** the warrior's second caller of75, English native notice projection and
Original-mode native fallback were not independently observed in these runs. Their shared
bindings/texts and actual reader admission are covered; the native speech witness is the
beastman, using Chinese/HD settings. Hardware timing, listening fidelity and natural original
reach remain Unknown. Caves/cold/stock exit logs retain the existing two-ObjectDB warning
tracked by [#1716](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716).

Completed failures are preserved in checkout scratch: the full engine discovery finished
3,439 pass / 5 fail / 50 skip. Three failures were the new test's missed moving-step decrement;
two compared pre-entry injuries against intentionally recovered post-entry party state. The
[accepted correction](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2531#issuecomment-7291498874)
extracts only the white-onLoad theory from the oversized partial class and moves its baseline
to after walking recovery, before onLoad. Nine affected cases then pass; the full suite was
not repeated locally. Independent review then found a missing `BattlePolicyFault` dispatcher catch;
two actual ordinary-warp submissions reproduced the escaped exception before the correction.
Both throwing and invalid-result policies now return the existing failure result; all52 selected
field-visit, white-onLoad, transfer-policy and recovery-context cases pass. The original
failure receipts remain intact. A later script counterexample assertion was corrected to compare party
values rather than a seed-carrier object's identity. Production libraries and both adapter
configurations build without warnings.

The first native shop reached a healthy service window, but DebugPort's duplicate whitelist
rejected menu input. Main-gate authorized the thirteenth path; it now reuses `field.MenuBack`
and the existing `HandleAction`, preserving modal and playback guards. Ordinary shop behavior
was already valid. That failed process was stopped by verified PID; four later runs exited
normally. Early pilot48-pixel animation fallback failed the actual reader and was corrected
to the existing96-pixel HD contract. The initial native launch also used the predecessor
catalog; retry binds the new paired catalog. Observer-only failures (moving NPC/door route,
wait-boundary checks, Empty enum0, menu selection and retreat acknowledgement) retain their
logs; none is presented as an engine defect. No native restart beyond the five-launch budget.

### Reproduction and handoff

Load the lane's private configuration. Set `$upstream` to the registered read-only SF2DISASM
checkout at c834c652, and `$fresh` to a nonexistent directory under this checkout's `local/`.
The producer checks provenance and the bounded predecessor shape before writing:

```powershell
. ./local/private-inputs.ps1
uv run --locked --with pillow==13.0.0 python -m sf2tool.remake_tristan_content `
  --base "$env:SF2_SHARED_INPUT_ROOT/media/gameplay/battle28-v1" `
  --catalog "$env:SF2_SHARED_INPUT_ROOT/media/display-catalog/campaign-zh-cn-battle28-v1/world.zh-CN.json" `
  --upstream $upstream --canonical "$env:SF2_SHARED_INPUT_ROOT/derived/canonical-map-import.json" `
  --rom "$env:SF2_SHARED_INPUT_ROOT/roms/sf2-us.bin" `
  --corpus "$env:SF2_SHARED_INPUT_ROOT/sources/localization/v1/full-text/source.jsonl" `
  --names "$env:SF2_SHARED_INPUT_ROOT/sources/localization/v1/full-text/names.zh-CN.jsonl" `
  --asset-root $env:SF2_PRODUCT_ASSET_ROOT --asset-manifest $env:SF2_PRODUCT_ASSET_MANIFEST_SHA256 `
  --map-library "$env:SF2_SHARED_INPUT_ROOT/media/retail-preparation/v1/retail-v1/maps" --output $fresh
uv run --locked sf2 verify plan --scope engine --base origin/main --head HEAD
uv run --locked sf2 verify adapter
```

The engine scope is justified by the producer's exact registry-only planner edit and production
consumer changes; it does not change research semantics. The default research plan's always-run
normal verification is excluded by this dispatch. Direct public media/ruff/design-contract and
research-index checks pass. The committed plan selects private-admission-build, live-inspection-build,
h4-comparison-build, engine-unit, adapter-build and research-public. CI runs those six partitions plus
scope selection; the three standalone tool builds are CI checks, not additional local runtime
observations. Exact-head CI is recorded in the Draft PR, separately from local results.

The isolated acceptance driver exercised the `services`, `travel`, `persistence`, `equipment`,
`firstuse` and `closure` groups described above through actual consumer commands. Future checks
should use the published pair with `OpeningNewGameReader`, `DisplayCatalogReader` and
`GameSession.Start` / `RestoreField`, and reconstruct the bounded legal states from the matrices
below. The producer recipe is independent of retired implementation scratch.

All five native task children (`town`, `town-retry`, `caves`, `cold`, `stock`) and their consumers
are released. Cold reused only the caves journey's disposable save namespace. Main-gate removes
the accepted task scratch, import sidecars and released runs after publication review; no
long-term retention or player-data cleanup is requested. Completed failures and evidence limits
remain documented above and in the accepted implementation review.


## Tristan entry, setup and callbacks

**Confirmed:** take one North step from Map74 (52,21) to row 2 at (52,20). The no-scroll
request rebuilds Map15 at (31,30) Up. No map substitution or battle row matches 15. Town data
use palette 0, tilesets [1,17,45,54,59], area (0,0)–(36,31), foreground origin (0,32),
background (0,0), identity parallax, layer 0 and Town music 8. Four door block copies
at (21,17), (12,18), (3,27), (11,28) take one word each from (39,0). The respective roof
regions at (18,44), (10,45), (1,53), (8,55) clear 6×5, 5×5, 5×6, 6×5 words and restore on
exit. The flag-copy, chest and loose-item tables are empty. This visit has one animation
table with two phases, described below.

Map15 selects `ms_map15` when F530 is clear and `ms_map15_flag530` when set. Fresh entry
creates Bowie in physical slot 0, then ordered ordinary flag followers, then the 12 residents.
Copy their source actions and retain alias/action origins. For n follower declarations,
resident row j uses physical n+1+j and logical 128+j. Masks 1 and 3 both turn to the player,
and mask 3 restores facing on return. These are interaction masks. Moving NPC positions and
collisions remain live. Values below describe declared starts.

| Logical / callback | Position, facing, sprite and movement | Mask / service |
| --- | --- | --- |
| 128 / `Map15_EntityEvent0` | (27,27) Down, duck 218, walk radius 1 | 1, 1979→1980 |
| 129 / `Map15_EntityEvent1` | (15,27) Down, beastman 220, walk 1 | 1, 1981→1982 |
| 130 / `Map15_EntityEvent2` | (29,13) Left, beastman 222, Init | 3, 1983→1984 |
| 131 / `Map15_EntityEvent3` | (20,14) Down, dwarf 226, Init | 1, 1985→1986 |
| 132 / `Map15_EntityEvent4` | (26,15) Down, kappa 221, walk 2 | 1, 1987→1988 |
| 133 / `Map15_EntityEvent5` | (12,26) Up, elf 224, Init | 3, 1989→1990 |
| 134 / `Map15_EntityEvent6` | (6,16) Down, elf 223, walk 2 | 1, 1991→1992 |
| 135 / `Map15_EntityEvent7` | (28,6) Down, warrior 225, walk 2 | 1, 1993→1994 |
| 136 / `Map15_EntityEvent8` | (31,13) Up, fairy 219, walk 1 | 1, 1995→1996 |
| 137 / `Map15_EntityEvent9` | (3,23) Down, merchant 193, Init | 1, item shop 26 |
| 138 / `Map15_EntityEvent10` | (12,15) Down, priest 192, Init | 3, church |
| 139 / `Map15_EntityEvent11` | (2,23) Down, merchant 193, Init | 3, weapon shop 11 |

| Other setup callback or consumer | Source and selected behavior |
| --- | --- |
| Init | `ms_map15_InitFunction` is RTS. Ordinary entry still constructs the visit, applies entry flags F256–383 clear and F80 set, loads layout/roof/view and returns input after entry services. |
| Default entity | `Map15_DefaultEntityEvent` RTS, mask 0. The field interaction wrapper owns speaker/speech, facing, entity services and window closure. |
| Default zone | `Map15_DefaultZoneEvent` RTS. It is reached through the lone active $1400 marker (24,18). Preserve `eas_Init` and the typed zone arrival tail. Crossing the marker with F530 clear has no story mutation. |
| Descriptions | Search one tile ahead. (31,3) uses 432→4161, (2,27) uses 425→4162, (22,14) uses 427→4163. All are unconditional text rows. Shared Search first decides from the reached layout marker. The investigation lead uses member 0's live name. |
| Item event | `Map15_DefaultItemEvent0` RTS, shared across setups. The compiler validates the default and emits zero specific `use-item` rows. Preserve shared item effects, no-effect handling and custody. |
| F530 change | The source rereads setup on callbacks without rebuilding the loaded actors. For example, retained default logical 135 would call the alternate shop and 138 would drop to default RTS. In the current engine, a missing alternate callback table falls back to loaded events in `ExplorationInteractionQuery.LiveEvents`. Preserve the F530 route declaration, admit only the default body, and explicitly gate its interaction rows including the default on F530 clear. Guard the default zone as part of the admitted visit. Preserve shared descriptions and ordinary exits from a retained visit. Fresh F530-set entry remains outside the admitted body. No reached Phase B program writes F530. A controlled flag-change check must show that the next action neither exposes late callbacks nor silently dispatches the stale shop/church/dialogue. |
| Late zone boundary | Alternate (24,18) calls `cs_5D04E` only with F724 held and F820 clear, then sets F820 after return. Joined20 does not select the branch. Preserve the original distinction for the later [Skreech slice](../../../docs/research/chapters/northern-travel-mitula/mitula-return-and-skreech-recruitment.md). |

The in-memory lowering produced all nine dialogue programs with two text calls and End,
two exact shop stocks, the typed church with raise cost 10 per level plus 200 for promotion,
raise HP cap 200, poison/stun fees 10/20, and the default entity/zone/init End programs.
Two generated setup/input stubs are unreferenced. Keep the reached closure free of
`native-call`. Service exit must close its continuation and allow a fresh ordinary move.
Counter reach is from (3,25) and (2,25) Up through the respective $2800 words at Y24.
The church is approached at (12,16) Up. Opening church or cancelling leaves the live Egress
anchor alone. Ordinary Church Save commits Egress map 15/F399 and uses savepoint (12,16) Up
for later return. Normal Continue restores the saved live position.

## Directed travel and Search

**Confirmed:** the finite layout check uses only the selected first areas and a 64×64
layout per map. For each seed, BFS follows four direction inputs, including the east/west
stair diagonals of `OriginalMapTraversal`, applies Map15's single-word door copies when
testing candidate collision, checks first matching $1000 warp before collision and stops
at each warp edge. The graph omits live actor obstruction and retained roof state. There
are at most 4,096 cells and four candidate edges per cell per seed. Counts below include
the final step onto a warp marker where applicable. They are static input witnesses.

| Map15 row / marker | Destination | Bounded result from (31,30) |
| --- | --- | --- |
| 0 / (18,5) | Explicit35 (15,30) Up | 53 steps |
| 1 / (19,5) | Explicit35 (16,30) Up | 52 steps |
| 2 / (4,9) | Explicit35 (24,15) Up | 68 steps |
| 3 / (7,2) | Explicit35 (4,14) Up | 65 steps |
| 4 / (any X,31) | Explicit74 (52,21) Down | One South at X31, gated by $1000 |

The seed reaches 363 no-warp cells. At the three description targets, (31,4) Up,
(2,28) Up and (21,14) Right reach the appropriate tile ahead. All nine NPC origins have a
reachable adjacent approach and the 2/3 counter approaches are reachable through the shop
door. The four return seeds and church savepoint reach the same graph component. Static
movement to each source NPC origin remains subject to walking actors and wrapper selection.
Map74 (52,21) also reaches the accepted east bridge row after ten South steps. Returning
to Map74 selects its existing ordered entries 27 then 32 under F427/F432. For the ordinary
post-Battle28 return both are clear. A supplied completed-and-unlocked row still selects
once before the clear takes effect on a future scan. Preserve the existing Battle32 boundary.

Map35 has `ms_Void` (absent setup route, no fixed entities, no init call, and no setup
dialogue/zone/item/description body). Explicit entry still creates main and ordinary followers.
`compile_maps` creates that population and 129 entry flag writes via the existing
`outcomeEgressMap` selection, emits a no-op setup End and accepts `searchMaps=[35]`.
Map35 needs no invented setup pointer or default callback. It has no door, roof or flag
copies, no loose items and no animation. Palette 4 uses tilesets [8,255,255,255,42], with the
three 255 slots absent. Its sole area (0,0)–(63,35) uses zero offsets, identity parallax,
layer 255 and field music 34. The ROM palette check read base words $08A4/$0024 for Map35
and $0E84/$0024 for Map15.

| Map35 row / marker | Destination / facing and load mode | Static route witness |
| --- | --- | --- |
| 0 / (15,31) | 15 (18,6) Down, Rebuild | South from (15,30) |
| 1 / (16,31) | 15 (19,6) Down, Rebuild | South from (16,30) |
| 2 / (24,16) | 15 (4,10) Down, Rebuild | South from (24,15) |
| 3 / (4,15) | 15 (7,3) Down, Rebuild | South from (4,14) |
| 4 / (2,11) | CURRENT (2,24) Right, Preserve | NNNWW from (4,14) |
| 5 / (2,24) | CURRENT (2,11) Right, Preserve | 18 steps from (15,30), or East then West from (2,24) |
| 6 / (26,26) | CURRENT (58,12) Right, Preserve | 15 steps from (15,30) |
| 7 / (58,12) | CURRENT (26,26) Right, Preserve | West then East from its landing |
| 8 / (35,14) | CURRENT (39,30) Down, Preserve | 26 steps westward from (58,12), including stair/turn inputs |
| 9 / (42,30) | CURRENT (24,9) Down, Preserve | Three East from (39,30) |
| 10 / (15,22) | Explicit0 (14,34) Down | Eight North from (15,30), ends at the cave-side boundary in Phase B |
| 11 / (16,22) | Explicit0 (15,34) Down | Eight North from (16,30), same boundary |

The reverse stair inputs step off and back onto the landing marker. Merely landing on the marker
does not run it. Rows 8/9 form a directed connection through the east branch rather than a
reciprocal portal. All destinations through row 9 are passable and in the intended field area.
From the east branch, (39,27) Up is three North from (39,30) and reaches chest (39,26),
F178/Healing Seed. West upper (4,14) reaches (3,5) Up in 22 steps for (3,4), F177/Protect
Milk. West lower (24,15) reaches (21,5) Left in 21 steps for (20,5), F203/Healing Seed.
The latter approach also takes 15 steps from row 9's landing. The three targets have
raw word $D801, with opened word $D802. Empty Search needs a facing-valid ordinary
tile, for example (15,30) Up toward (15,29). Verify the actual Search contexts and
text on the candidate.

Use the existing `FieldSearch` transaction. It commits flag, block and item together on
success, returns Full without mutation, returns Empty on repeat, and restores set chest
markers on explicit entry. Search labels 403/408/412/423 are already paired in both languages.
A retained working block stays authoritative until Search changes it or a rebuilding call
reapplies flags. Exercise an opened chest across CURRENT and across cold Continue. In a
controlled case, change a chest flag independently from its block to prove Preserve retains
the block, then prove explicit re-entry restores it. Live recipient selection uses party
order and available custody. No chest-specific sequel or new grant operation is needed.
The original's source award uses music 27 and a different intermediate transaction order.
Phase B inherits the existing FieldSearch feedback/audio policy, including its current
omission of the original award fanfare. Music 27 is already present if that policy changes
in a separately scoped slice.

## Rebuild, CURRENT and chapter boundary

| Seam | Source contract and Phase B action |
| --- | --- |
| Ordinary no-scroll exploration | Original `ExplorationLoop` resets pending event type, subtracts 20,000 from the signed step register with floor zero, recovers eligible HP/MP/status, and fades. Explicit maps replace setup/actor/alias/action/layout origins, clear temp flags and set F80. `MapTransfer` already drives the fade, selected setup, layout, flags, control and step register. Its ordinary walking path currently carries the old party without the source recovery. Bind `OutcomeReturnRules.Heal(..., sourceEntry: true)` once in `MapTransfer`, only on the actual walking marker `BeginWarp` path through fade and field load, before fresh population uses the party. Keep `Validate` pure and leave its preview, scroll, existing raft recovery, `FieldEgress`, battle outcome returns and queued script warps unchanged. `LoadTick` also receives queued script warps, so an unconditional recovery there would exceed this boundary. Cover 74→15, 15↔35 and 15→74. If a common change affects existing walking entries, check an accepted prior return with a changed party instead of replaying the campaign. |
| CURRENT35 | All six source rows become same-map Preserve with the live visit as authority. No Map35 battle row or setup transition competes in the admitted state. `MapTransfer.Apply` validates target and landing, `FollowerMotion.Arrive` rebases main and linked current followers, and `RoofOnLoad` has no local work. Preserve keeps population/action identities, aliases and working layout, with fresh position/facing/view and ordinary input. It skips entry flags. Apply the same once-only source recovery during the walking marker `BeginWarp` fade continuation. Check health/status and step register over Preserve and Rebuild. Existing Preserve does not emulate arbitrary high coordinate bytes, independent current-map mutation in the pending slot or every raft branch. This agreement uses ordinary walking with a legal source visit. |
| Explicit15 return | Rebuild default town population using live flags and carried party. No cave actor or layout carries into town. Save-bound Egress map, party progress, gold, item/Depot custody and unrelated flags such as F429 stay live. |
| Actual Map0 admission | Only Battle29's wildcard row matches Map0. F429 clear selects exploration. F429 set selects 29 and crop (0,0,32,38), including F529 set, when the original also clears F429 on that admission. F429 originates on the accepted Map74 y61 zone before Battle27 when F527 is clear. Battle27 retains 428–430, and Battle28 consumes its own F428, not F429. Battle29's body belongs to the [next encounter](../../../docs/research/chapters/northern-travel-mitula/battle29-initialization-and-opening.md). |
| Phase B cave-side stop | Replace the two generated frontier events with `step` programs on the two passable $1000 marker cells and one shared authored dialogue with text close/return. The reader assigns every `warp-frontier` a generic notice which `Move` returns before dispatching its program. A `step` row uses the existing movement-arrival program path and admits the authored bilingual notice without an engine or schema change. Explain that the route beyond the caves leads to Mitula Shrine and the next encounter is unavailable in this chapter. Use a reviewed project-authored text ID in the authored range, paired in both languages, with the [existing authored dialogue convention](../../../src/sf2tool/remake_fairy_woods_content.py). Honor both markers, retain Map35 and all flags/items/party values, and return walking control so the player can turn back. The managed and native witnesses must prove notice and acknowledgement after the one ordinary step, settled motion, exit off the marker and repeat behavior under F429 clear and set. Keep acceptance independent of Modern Guidance. |
| Later exterior | Source `ms_map0` has empty population, default entity/item/description/init RTS, and (14,12)/(15,12) zone callbacks with F801 guard → `cs_5E3C2` → F801 on return. F840 copies 2×3 words from (0,38) to (14,10). Source F179/Shining Ball is at (5,19), two northern exits go to Map1 and two southern exits lead to Map35 (15,23)/(16,23). From either nominal Map0 arrival, South reaches its corresponding cave return. A bounded unmodified Map0 scan reached the south exits and neither temple marker. None of these exterior callbacks, pickup, animation, parallax/scroll or exterior render requirements is needed for the cave-side stop. |

The cave-side stop handles the known missing encounter without mounting Map0 or registering an
unavailable battle row. The current `BattleEntry.Select` rejects an unavailable route before
clearing flags and cannot supply the requested return-to-control explanation.

Use the v6 `SettledFieldSnapshot` / `FieldVisitSnapshot` path. Compare the exact saved map/setup
body, resident/follower and current-entity origins, alias bindings, action program/cursor,
working block deltas and roof state, party/loadout/progress and custody, and Egress anchor.
Capture at an ordinary ready point, with sprite, movement, window and fade work settled.
Verify real serialization, cold ordinary Continue and recapture, then move once and use a
retained actor or chest. Exercise Save in Tristan and Save & Quit with a changed cave visit.
An older selected package lacks the new field bodies and is unsuitable for these saves.
Keep gameplay revision 4 if candidate/predecessor saved identities remain compatible, and
check an existing settled Battle28 field save before freezing. No v6 schema or legacy recipe
is needed for the proposed additions.

## Stock, first use and scene coverage

**Confirmed:** all 19 relevant item IDs are already in authenticated static definitions and
retail normal/selected icons. The two shop selectors resolve to these exact ordered rows.
Prices, masks and basic effects come from `itemdefs.asm`. Existing `ShopService`,
`PrivateFieldPreparation` and battle rules cover custody, purchase, equip, sell, Deals,
repair and rejection. Purchase alone is a poor witness for new equipment.

| Weapon shop 11 in order | Price / class mask | First effect to bind or witness | Prepared selector / palette |
| --- | --- | --- | --- |
| Buster Sword 63 | 2,600 / HERO BRN BDBT NINJ RDBN | +26 ATT, range 1 | 7/13 |
| Great Sword 64 | 5,100 / same | +29 ATT, range 1 | 7/13 |
| Javelin 78 | 3,400 / PLDN PGNT | +26 ATT, range 1–2 | 13/27 |
| Chrome Lance 79 | 6,900 / PLDN PGNT | +31 ATT, range 1. Changing from Javelin removes the range-2 opportunity. | 11/23 |
| Large Axe 38 | 2,250 / GLDT BRN RDBN | +25 ATT, range 1 | 2/2 |
| Great Axe 39 | 4,600 / GLDT BRN RDBN | +28 ATT, range 1 | 2/2 |
| Assault Shell 49 | 2,500 / SNIP BRGN BWNT | +25 ATT, range 2–3 | 255, body-only |
| Great Shot 50 | 5,000 / SNIP BRGN BWNT | +29 ATT, range 2–3 | 255, body-only |
| Guardian Staff 91 | 2,380 / WIZ SORC VICR | +22 ATT and +5 DEF, range 1 | 16/31 |
| Indra Staff 92 | 3,200 / WIZ SORC VICR | +25 ATT, range 1. Item Use binds SPOIT 1 with 10 MP drain cap at range 1–2, equipment wear/break and ABSORB delivery. Repair damaged copy for 800. | 16/31 with item 92 identity |
| Power Glove 27 | 1,800 / MMNK | +33 ATT, range 1 | 255, body-only |
| Brass Knuckles 28 | 2,900 / MMNK | +39 ATT, range 1 | 255, body-only |

Item shop 26 is Medical Herb 0/10g, Healing Seed 1/200g, Healing Drop 2/300g,
Antidote 3/20g, Fairy Powder 5/100g and Angel Wing 4/40g. Herb/Seed/Drop use existing
battle heals 10/20/30 and field no-effect semantics. Antidote cures poison and Fairy
Powder cures poison/paralysis in their supported field/battle contexts. Angel Wing uses the existing paid battle retreat with the live saved refuge. Use a lawful
purchased copy in an admitted encounter and prove custody and movement after return. The
original field item caller consumes Wing on overworld maps 66–78 and follows @Egress, while
Map15's default item RTS and Map35's void guard produce no effect indoors. Current product
`OpeningLoadoutBindings` supplies Wing NoEffect only to its five opening maps. `FieldRecovery`
would reject it on Map15/35. Its `Prepare` Egress branch requires a spell and charges MP.
Bind Map15/35 to the existing NoEffect path and verify no consumption. Keep these maps separate
from the five-map `openingMaps` Search requirement. Close this visit against paid battle Wing
and existing legal field EGRESS. [FieldRecovery](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldRecovery.cs)

The shared overworld Wing gap includes Map74 and requires checking the original caller's
payment and route context. [Issue #2542](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2542)

The chest Milk 10 uses the existing field permanent-defense reducer, consumption and
carried stat projection, with the random +2–4 rule and stat cap. Use a legal target for deterministically bounded results.
The two Seeds use the same recovery item identity.

A direct join of `equipment_variants` and `legal_weapons` finds 78 member/class/item keys
for the twelve weapons. Each selected Battle26/27/28/44 scene file contains all 78.
`PrivateWorldEncounterReader.CampaignScenes` propagates exact actor/class/item bindings and
frame references to older selected scenes. No new scene file or equipment rules are needed.
Managed admission must resolve actual `TryAllyVisual` results, frame keys, and actor effects
after the world reader's merge, including a prior encounter and an unarmed break result.
Use the supported [Battle26 repeat](ordinary-promotion-classes.md) to witness acquisition
through action presentation before Battle29 exists. Existing [Indra behavior](../domain/equipment-use-repair-design.md#indra-staff-reproduction),
[ABSORB playback](../godot/spell-presentation.md#absorb-family-playback-2309) and
[shop/repair UI](../godot/field-and-shop.md) cover the mechanisms.

## Presentation closure

| Resource | Selected delta and existing consumer |
| --- | --- |
| English and Chinese | English 1979–1996, 425/427/432 and 4161–4163 already match reviewed corpus source rows byte for byte as text values. Append 21 Chinese `world.text` rows (1979–1996, 4161–4163) through the existing reflow/token checks. Keep 425/427/432 and all prior rows in order. Append `name.item` 39 and 79 from reviewed name authority. The other 17 names and all ally name rows exist. Verify actual item, spell, class and actor names in service UI via existing display binding. The authored stop adds its own bilingual row, distinct from the source-derived set. |
| Field terrain | Add only Map15/35 atlas, canonical 432/101 block rows, layouts, area, music and ROM base palettes. The prepared retail map bank already has both atlas files and identical layout identities. Map15 tile animation uses tileset 76 with 64 cached tiles and replaces 768–799 with offsets 0/32 for 20 ticks each. The target occurs in 38 active-area block identities. Reuse `phase_blocks` and the existing `tileAnimation` format. The current bulk animation entry expects an HD bank and a pre-voyage pilot, so give the new producer a two-phase map-local call using per-block fallback and the existing Original/HD dimensions. No bulk terrain upgrade. |
| Map35 layer | Layer 255 is a nonzero source Plane A selector, including OpenChest's plane-update bit. Godot's `hasForeground` currently tests distinct offsets/parallax or aperture. This exact equal-origin area has no A pass through that predicate and currently routes pickups to the sole B pass. Check tile/actor priority, palette and opened chest block in the existing layout/camera/resource projection. Map35 uses source block palette bank 0 in active cells; unchanged bank identity alone cannot establish equivalent layer output. If this concrete projection fails, bind the sole source main plane to the existing pass model, avoiding duplicated layers and preserving Map74's accepted overlapping geometry. |
| Walking sprites and portraits | The only new fixed-NPC directional sets are 218 and 223. The prepared retail walking bank contains all three sheets for each. Others already have Original and HD rows, with priest portrait 34 and merchant 33. Source sprite dialogue rows give 218→70, 219→69, 220/225→75, 221→76, 222/226→74, 223→72 and 224→70. These nine NPCs have no portrait. Priest uses 73 and merchant 74. Check the emitted population and carried class/HP/follower closure against the accepted visual bank. Use Original fallback in HD for new rows and for HD icon 39/79 unless matching reviewed material is provided. No missing Original icon. |
| Music and finite commands | Map74 uses Main Theme 1/C2, Tristan Town 8/CB, caves Battle Theme 1 (34/BD) in field mode. No battle selection follows from cue 34. Warp 89 selects exact incoming C2/CB/BD via `warp-started`. Door 92 at CB and text 70/72/73/74/76 at CB exist. Bleep 69 uses the accepted C4 default and 75 uses the selected D2 default under Town CB. Record requested versus selected timer in receipt. Finite defaults preserve the recorded PCM identity. Source `SetMoveSfx` leaves ordinary walking silent except equipped Chirrup Sandals 99, already bound. Church promotion can use retained finite music 25. |
| Confirmed adapter gap | `SessionAudio.SoundSlots` omits command 75, despite the selected `SFX_DIALOG_BLEEP_7_TIMER_D2` asset and declared default. Pinned `sounddriver.asm:sfx_0B` is type 1, with only PSG tone 3 active (`byte_17B5`). Add 75 to the existing tone-3 group. Adjusted text on the beastman and warrior must prove Start/Playing and finish or lawful replacement, with no `sfx-slots-unavailable`. No new recording or timing substitution is needed. Instant text alone cannot exercise this edge. |

## Phase B ownership, checks and budgets

The original Phase A write proposal below was accepted for Phase B. Main-gate subsequently
authorized the extracted white-onLoad test partial and the single DebugPort route correction
described above; the two conditional terrain/renderer files were not changed.

| Need | Exact proposed owner |
| --- | --- |
| One repeatable successor, one package/catalog pair | New [`src/sf2tool/remake_tristan_content.py`](../../../src/sf2tool/) and the exact registration in [`verification_engine_paths.py`](../../../src/sf2tool/verification_engine_paths.py). Follow [Battle28's bounded producer](../../../src/sf2tool/remake_battle28_content.py). Compile Map15 in event/search/item/church selections, Map35 in search with void population, and replace only Map74 row 2. Use the existing `selected_map_palette_bindings`, `compile_maps`, `prepare_visuals`, `relative_file` and catalog row helpers. Reuse the animation phase logic in [`remake_pre_voyage_terrain.py`](../../../src/sf2tool/remake_pre_voyage_terrain.py) within the budget. Modify that helper only if required to share the existing phase construction. |
| Ordinary source recovery | [`MapTransfer.cs`](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs), limited to the actual walking marker `BeginWarp` no-scroll fade continuation. Preserve pure `Validate` and the other transfer and recovery callers. Extend [`FieldVisitSnapshotTests.cs`](../../tests/Sf2.Remake.Engine.Tests/FieldVisitSnapshotTests.cs) only for the actual recovery/retained-visit behavior. Limit any second case to explicit rebuild, completed route or existing ordinary field regression affected by the change. |
| Indoor Wing use | [OpeningLoadoutBindings.cs](../../src/Sf2.Remake.Content/Persistence/OpeningLoadoutBindings.cs) for the existing no-effect map selection. Keep the five-map `openingMaps` Search requirement unchanged. Reuse `PrivateFieldPreparation` and the existing no-effect return. |
| Speech and conditional plane gap | [`SessionAudio.cs`](../../game/src/Audio/SessionAudio.cs) for 75. [`ExplorationPresentation.cs`](../../game/src/Exploration/ExplorationPresentation.cs) only for a demonstrated Map35 projection issue. The existing [asset reader](../../src/Sf2.Remake.Content/Scenarios/ExplorationAssetReader.cs) and [v6 visit](../../src/Sf2.Remake.Application/Runtime/Persistence/FieldVisitSnapshot.cs) are reused. |
| Durable acceptance and inventory | This file owns the new candidate and observations. [`asset-inventory.md`](../content/asset-inventory.md) owns changed visual/audio provenance if needed. Candidate publication, metadata/selection and capability-frontier updates remain a separately authorized selection slice. |

Build one candidate under the assigned checkout's `local/issue2531-implementation/`.
Keep all 183 predecessor gameplay members except the replaced world byte-identical by
read-only same-volume hardlink. Include an independently written paired catalog, no external
scene or battle assets, no duplicated WAV or previous bank. Compare semantic prefixes, existing
route ordinals and all existing relative dependencies, with direct byte comparison where the
outputs should match. Retain 29 encounters including the root, add exactly two map bodies, and
keep the world package/source identity compatible with the existing reader and saves. The
known-content budget includes 14 reached town programs, the town init, one void End and one
authored boundary program, with source validation stubs permitted only if unreachable.
Run the producer once directly into a new destination after final fixes and compare its output.

The predecessor is 405,763,898 logical gameplay bytes, including a 114,262,629-byte world,
and the separate catalog is 243,703 bytes. Actual reader ceilings are 128 MiB world,
256 KiB catalog and 8 MiB per battle scene. Target at most 122 MiB world, 250 KiB catalog
and 425 MiB logical package. Bound net new world content to 6 MiB pending the two-phase
terrain pilot and catalog delta to 4 KiB. Expect each candidate to allocate at most
130 MiB because unchanged members hardlink. Cap the lane at 512 MiB of new package/log
bytes across up to two retained candidates and build scratch separately under the configured
worktree paths. Plan one producer/reader at a time, 768 MiB producer peak, 3 GiB managed
reader, 4 GiB Godot and 32 MiB external observation output. These are budgets. Reassess if
the pilot exceeds its cap or adding an asset would replace a selected bank or require capture.
No new original media acquisition is needed for the proposed fallback policy.

**First managed gate.** Load registered configuration and verify ROM. Run the affected
`uv run --locked sf2 verify engine` and `uv run --locked sf2 verify adapter` with the locked
SDK route. Use an ignored, bounded real campaign session driver with
`PrivateExplorationReader.CampaignStart` and `GameSession.Start` against the exact finished
world, relative dependencies and catalog. Also read through the applicable product
New Game/Continue owners. The existing `Sf2.Remake.PrivateAdmission --package` probe is
restricted to an old single-encounter services world and cannot stand in for this load.
Check closure for the 19 items, 78 appearance keys, speech/timer/slot mapping and old save
compatibility before starting native input. Prove both indoor Wing uses return ordinary
no-effect feedback, consume nothing and leave movement available. Drive actual managed commands from legal controlled
seeds for full inventory, flagged return, different working layout and ordinary save/reload.
Use no candidate-only diagnostic branch in production.

| Native observation | Scenario and required end |
| --- | --- |
| Tristan from current predecessor | Begin at a legal settled Battle28 aftermath/doorstep state, identify controlled origin if used, and walk the accepted entrance. Exercise all nine talk bodies across the managed/native matrix, both masks, both counters, all three descriptions and the zone marker. In native mode use adjustable text over 75 and the original/HD fallback. Buy an item at each shop, cancel and return with a move. Raise/cure/promote through legal church slots as applicable, save, observe F399/map15 anchor and leave the church. Exercise cure, promotion eligibility, Equip, sell/repair and changed custody under real session rules. |
| Reverse cave legs and state | Walk the two center mouths and both west mouths, all six CURRENT rows and all four town returns across the matrix. Cover western milk, both Seeds, empty and repeat; use a legal full-packs run in the managed driver if repeating native motion adds no evidence. Record F177/F178/F203, actual slot words, working block, follower origin and room transition. Dismiss the chapter notice at both markers and walk back, with the route and flags retained. Compare the one-chest changed visit before and after an internal warp, explicit rebuild and ordinary cold Continue. |
| Stability and first use | Take the cave Save & Quit through the ordinary title/Witch Continue path on a fresh process. Use the actual slot prompt and its acknowledgement stage, walk one step, then recheck a chest or service actor. For new stock use controlled promoted carriers with real shop/custody and ordinary action in admitted Battle26: Chrome Lance from 1 versus forbidden 2, Great Axe's ATT, Guardian DEF/Indra Use and repair, and a native actor/weapon projection. Compare other masks/ranges through the managed matrix. Exercise Seed heal, Milk growth and a legal paid return to live Tristan refuge. End at a settled field or battle input boundary. |

Budget four planned owned native launches and one targeted recovery if a named check fails.
Allow 12 minutes per launch, 1,000 movement inputs total across the walked route, and at most
2 MiB of compact structured receipts/logs per launch. Check managed paths first, then one
adapter environment, reusing any owned instance where a cold load or settings change
does not require restart. Use the [live observation surface](../development-and-verification.md#general-live-observation-and-semantic-commands)
and `DebugPortHost` protocol. Read `hello`, `observe host/state/audio/slots` and targeted
`observe layout` rows (0–60 in multiples of four) around the affected cells. Send
`field`, `story` or `battle` commands only when their actual input window is ready.
Prevalidate the live `GameInput` defaults and `InputSettings` format 1, `graphicsMode`
`original`/`hd`, `textMode` `adjustable`/`instant` and `language` `en`/`zh-CN`.
One settings file and disposable save namespace per case, under a declared external run owner.
Check immediate/follow-up input, state, projection, audio and errors, then ordinary Quit.
Use no screenshots or frames. Preserve failed observations and retry only the faulted scenario.

## Phase A provenance

Phase A's bounded static inspection and matrices were accepted in #2541. Its private scratch
has been retired. The original input identities, source owners, route witnesses and resource
requirements above remain the durable basis; Phase B reuses them instead of rerunning the
static audit. New findings and actual consumer results are owned by the candidate section.
