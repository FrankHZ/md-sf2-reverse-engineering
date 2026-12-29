# Battle34, the Sky Orb and the Nazca voyage

[Issue #2604](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2604) ·
[Moun prerequisite](battle33-moun-restoration.md) ·
[Campaign agreement](remaining-campaign-risk-baseline.md) ·
[Feature acceptance](../development-and-verification.md#minimum-sufficient-feature-acceptance)

## Agreement and decision

**Standard:** separate battle content, exploration/voyage and specifically changed transitions
into coherent tickets before dispatch. Use independent controlled starts and the
[current feature acceptance policy](../development-and-verification.md#minimum-sufficient-feature-acceptance);
a real Moun save, complete preceding victory and chained cold runs are not implementation
prerequisites. Inventory custody, scene-map lifetime and saved-refuge behavior still need their
affected checks when changed. The Phase A decision originally inspected code
`96ba67b6d180f6940125693377143d7c893f93fd`, tree
`80ded46ac3c6327671b7b381f4af323c3ae20150`. Formal media selection is Battle31.
The accepted Moun mechanisms and bounded chapter implementation can be reused. Its remaining
native/display observations do not block an independent Nazca mechanism or controlled content
check. Actual chapter composition requires compatible inputs, not a naturally produced Moun save.

The accepted private managed chapter reaches the [first ship visit](#first-nazca-ship-visit-and-ordinary-return)
and supplies [prepared sprite 253](#prepared-nazca-ship-for-voyage-content).
The [cockpit candidate](#sky-orb-cockpit-use-and-map59-handoff) plays the departure and
enters the original transfer to Map59. The [first-visit candidate](#map59-first-visit-through-the-prism-firing-handoff)
plays the audience with Zeon, the Prism deployment and the ship cutaways. The
[Prism volley candidate](#prism-volley-and-fifth-scene-handoff) continues through five rounds
of firing on Map53. The [crash candidate](#ship-crash-and-return-to-the-alternate-map37-setup)
plays the fifth scene and returns to Map37 (8,12) Down. The [post-crash candidate](#post-crash-ship-and-nazca-overworld-return)
restores cabin control, admits Astral's departure and returns to ordinary movement on Map75.
Both F999 terrain copies are present on the playable overworld. The
[Dojo candidate](#dojo-refuge-and-sheela-recruitment) opens Map45 from that overworld.
Its church records the new refuge, and the optional Sheela scene returns the player to field control.

The player outcome is ordinary Map74 → Map75 → Map55/Battle34, a complete victory/Orb award,
boarding, exact cockpit Item Use, the complete voyage and five shootdown scenes, alternate
Map37, Map55's initializer and usable Map75 control. The product must retain inventory,
membership and follower state across its transitions. Verification may initialize each affected
segment independently; save/cold checks belong to changed persistence contracts. Paid
escape and defeat must reach their actual refuge. The new Map45 refuge must provide its real
church and usable exit; a bare EgressMap assignment is insufficient.
Legal battle and settled post-crash states must remain saveable and continuable, with the next
ordinary action available. This product requirement does not prescribe a chained validation run.

**Selected design:** reuse accepted mechanisms and compatible Moun content when composing the
chapter; do not wait for Moun's unrelated native or cold-chain checks. Prioritize mandatory item receipt, asynchronous absolute movement,
Nazca special presentation, and ship crew visits as the four coherent mechanism slices below.
They need no Moun candidate, but shared files require main-gate's serial ownership handoff.
Dojo's reachable visit, including Sheela, belongs to content closure because the voyage makes
it the refuge. Keep Roft/Map76 and Battle35 outside this chapter with a disclosed reversible
stop at the real west edge of Map75. Do not block inside the Dojo, remove its inhabitants,
move its savepoint, clear flags, force saves, fake the Orb or skip long scenes.

This document is the sole tracked write owner for Phase A. Future paths below are proposed
ownership, not permission to edit them. B2 owns physical MP/scene/progression surfaces;
B3 will own Moun composition. #2467 owns the separate bilingual battle synthesis/index work.
No research L3, shared index, registry, schema or AGENTS changes belong to this delivery.

## Evidence and reproduction boundary

Original claims are **Confirmed (static)** at the clean registered SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`. The registered canonical map input is
12,000,595 bytes and passes `checked_canonical`; no ROM extraction, emulator observation,
SDK/Godot launch, image/audio decoding or download occurred. Source paths below are relative
to that checkout's `disasm/`. The accepted research owners retain ROM identity, addresses,
source provenance and complete command orders:

| Owner | Boundary used here |
| --- | --- |
| [Moun to Nazca](../../../docs/research/chapters/moun-nazca-grans/moun-to-nazca-and-battle34-admission.md) | Retained scroll, four entrances, ordered battle selection |
| [Battle34 opening](../../../docs/research/chapters/moun-nazca-grans/battle34-initialization-and-opening.md) | Entire before scene, population and equipped roster |
| [Battle34 activation](../../../docs/research/chapters/moun-nazca-grans/battle34-activation-and-first-turn-dispatch.md) | Regions, ordinary Mud Men, Cameela's turn records |
| [Outcomes and Orb](../../../docs/research/chapters/moun-nazca-grans/battle34-outcomes-and-sky-orb-handoff.md) | Return seed, award/discard and completion order |
| [Boarding and Item Use](../../../docs/research/chapters/moun-nazca-grans/nazca-ship-boarding-and-departure-admission.md) | Crew, chest185, exact item callback and exit |
| [Voyage](../../../docs/research/chapters/moun-nazca-grans/nazca-voyage-and-map59-arrival.md) | Full cs_5FB6A and special sprite/scroll/palette helpers |
| [Shootdown](../../../docs/research/chapters/moun-nazca-grans/nazca-ship-shootdown-and-crash-handoff.md) | Five scenes, request-before-flag tail, new refuge |
| [Post-crash return](../../../docs/research/chapters/moun-nazca-grans/post-crash-ship-and-nazca-overworld-return.md) | Alternate37, temporary latches, live Map75 event context |
| [Dojo](../../../docs/research/chapters/moun-nazca-grans/dojo-exploration-and-sheela-recruitment.md) | Church, local action loops, searches, Sheela and internal/external exits |
| [Roft admission](../../../docs/research/chapters/moun-nazca-grans/nazca-to-roft-and-battle35-admission.md) | Real west-edge boundary only; no Battle35 implementation |

Current consumer findings are **Confirmed (static)** by direct source reads and bounded
in-memory lowering against the accepted code. Successful lowering is not execution. Reproduce:

1. Load this checkout's ignored private configuration in the launching process. Verify pinned
   upstream `git rev-parse HEAD` and clean status. Use the registered canonical input; do not
   create a second source checkout or silently substitute a ROM.
2. Call `checked_canonical`, then `OriginalPrograms(canonical, upstream,
   scene_maps=[37,45,53,55,59,73,74,75])`. Register the selected maps' `mapsetups/*.asm`,
   Battle34 `cs_beforebattle.asm`/`cs_afterbattle.asm`, and `ms_empty.asm`.
3. Use a **fresh compiler per root**. Inspect complete emitted instructions and nested actions,
   plus exceptions; a partially populated `programs` dictionary is not a closed program.
   Compile the roots and helper symbols named in the matrices below. Keep unselected ending
   branches out of the chapter's executable claim; Map59's flag543 setup is not this itinerary.
4. For map conversion, call `compile_maps` with the needed event/search/item-event maps, both
   Map37 setups and `churchSavepointMaps=[45]`. Its generic `map-N-setup`/input frontiers are
   composition placeholders requiring actual init attachment, not new engine mechanisms.
   The ordinary `map_compiler` import list omits `s1_entities`; register Dojo's local action
   owner explicitly before diagnosing it. Neither import success nor absence of native calls
   proves that an action stream retained its fallthrough and backward branch.
5. For geometry only, project canonical layout words, apply held flag copies in source order,
   then use `OriginalMapTraversal`'s area/collision/stair rules on at most 4,096 cells per map.
   Do not treat this as a legal input driver: it omits NPC occupancy, vehicles and event execution.

The assigned existing Python interpreter was used read-only, with this lane's `src` on
PYTHONPATH, bytecode disabled and TEMP/TMP inside `local/issue2604-preflight`. No new environment
or external run exists. That directory contains only bounded audit scripts/scalar receipts;
main-gate owns cleanup after acceptance. One permitted formal Battle31 world parse succeeded,
but its scalar inventory projection failed on the existing `voyage-sea` map ID before writing
a result. **No second world read was made.** Preserve that failure; media availability below
is limited to tracked consumer/owner evidence and small manifests, not a successful whole-world
inventory. Future composition must handle both named and numeric map IDs.

## State and return contract

| Ordinary boundary | Required state, operation and resulting lifetime |
| --- | --- |
| Moun →74→75 | Compose against compatible accepted content; a local check may initialize the necessary Frayja, F434, F76 and independent F836 state. West scroll retains population, loads75/layout copies and skips fresh setup/init/battle scan. Reverse scroll must remain valid on the eastern component. Fresh74 still has ordered27 before32 admission; production transitions must not clear unrelated unlocks. |
| Four75 entrances →55 | (47,16), (46,17), (46,18), (45,19) request55 (30,30) Up. Held434 admits34 even if534 held; completed admission clears434 but still selects34 on that call. Clear434 admits exploration. |
| Battle34 entry/play | 12 placement templates, 17 STARTING enemies, six regions, one AI point. F484 first-start, F434 unlock, F534 completion remain separate. F76 creates a temporary Zynk follower; it neither joins26 nor reserves a battle formation slot. Scene aliases129/130 become ordinary enemy aliases after reconstruction. |
| Victory | Capture first active member's final local position/facing plus crop origin before after-scene movement. Complete before/after programs, including Cameela/Geshp/Orb, actual item receipt and following, then ordinary completion/return. Hiding Orb sprite172 is independent of item113. Held534 skips the after scene; it is not an item-repair trigger. |
| Loss / EGRESS / Wing | Preserve the source outcome rules, actual paid MP or item slot and defeat gold/Bowie revival. Battle34 uses live refuge selection, not Battle31/32's fixed Pacalon override. Return with incomplete unlock/completion state and permit legal retry. Do not infer success merely from a posted warp. |
| Boarding | A later real Map55 zone at (7,7) plus F534 invokes cs_5E27C. Each selected actor runs eas_5E2C4: absolute destination, shrinking while moving, wait-destination, blank sprite, idle. F76 controls Zynk's boarding call. Request37 (29,8) Left only after the required waits. Spawn at the zone or exit tile is not itself another movement event. |
| First37 | Rebuild 29 fixed ally records plus Astral128/physical30 and Caravan129/physical31, suppress ordinary followers, then hide unjoined crew by the named helper. Joined, active, HP, visibility and alias are distinct. F836 can position living26 despite no formal join. First-visit quotes reuse tactical-base alive/deployed selection; chest185 awards Nazca Cannon51 with ordinary full-pack rollback. |
| Orb use | A real joined carrier's selected slot supplies113; player must be at (8,11), facing Left. F999 held gives ordinary no-effect. F999 clear/F836 clear gives advice; F836 held enters cs_5FB6A. F534 and F836 are not possession. No selected voyage/crash operation consumes113. Nonmatching tile/facing/item must not launch. |
| Departure | Complete cs_5FB6A, including37→75→37→75 **scene loads**. `loadEntitiesFromMapSetup` alone does not call the crew initializer. Finally request59 (63,63) Right. Scene loads neither fresh-heal nor run battle scans. |
| Map59 and five scenes | Fresh59 still has normal battle/setup selection: ordinary inputs must have no admitted42/43 and clear543/999. Do not forcibly repair them. Execute cs_5EB44, cs_5EBFC, cs_5ED06, cs_5EDB8, cs_5EF60 in order, including53/73/37/75 cutaways. Prism volley actors are scene effects, not Battle36 combat. |
| Crash tail | Fifth scene posts37 (8,12) Down; only after its return does the initializer set999, EGRESS_MAP45, then436/440/442/443. No join, Orb removal or battle-completion write accompanies these flags. Ship hits do not deal party HP damage; subsequent fresh entry healing is separate. |
| Alternate37 | Fresh entry clears temporary256/257. Initialize crew, run full cs_5FABC, then set256. Astral Talk runs cs_5FB30/hide128 then sets257; talking is not an exit prerequisite. These scenes may replay after a later fresh37 entry. Shared chest and Item Use remain; F999 blocks relaunch without removing Orb. |
| 37→55→75 | Ordinary exit29,8 requests55 (7,7) Up. With clear434/F999 held, fresh55 initializes once, then cs_5E320/cs_5E346 scene-load75 and nominally finish Bowie (10,19) Right. No second fresh heal/temp clear/battle scan occurs. Subsequent event/lookups must use live75, not55. Ordinary65/67/70/76 recreate Caravan/Peter/Astral/Zynk; hiding old128 did not delete follower31. |

These are source contracts; **Unknown** remains actual natural traversal, complete device
presentation and native/cold continuation for this chapter. Do not emulate invalid empty-force
memory walks, force arbitrary missing aliases into valid states, or silently repair save data.
Use legal changed states: joined reserve/dead carriers, full packs, F76/F836 distinction,
ordinary retry, different active formations and independently held completion flags.

### Map45 and the preserved refuge set

Source `data/maps/global/savepointmapcoords.asm` gives45 **(12,25) Up**, immediately below
priest131 at (12,24). His callback delivers2081/2082 then `ChurchMenu`; `FieldEgress.RecordAtChurch`
and `Sf2OutcomeReturnPolicy.FindEgress` already consume `ChurchSavepoint` and live `Story.EgressMap`.
The new map requires the actual anchor, population, church, Record, service return and cold
restoration. Do not add a second refuge registry or change shared return policy to force45.
Field Egress/Wing also needs the existing map capability admission, F399 and normal walking
conditions; flag64/640 exclusions are not evidence that a spell is usable everywhere.

Dojo includes monk Talk, well description4170, chest189/Mithril123, other186/Vigor Ball122 and
187/Brave Apple15, real all-full pickup rollback, both CURRENT passages (22,23)↔(15,52), the
F25-dependent initializer and full Y17 Sheela scene. Sheela's join/deployment and temporary
following are independent; fresh75 drops that temporary following because its table has no25.
Exits at Y44, X4 and X27 request75 (2,27) Down. Church interaction/Record may change refuge;
ordinary menu Save must preserve the existing refuge instead of silently recording a church.

The canonical geometric projection is **Inferred**, not natural play: from post-crash75 (10,19),
Dojo's entrance is 16 cardinal/stair steps away and a west76 boundary is 10; the eastern74
component and old Nazca entrance component are disconnected. Held999 changes the four old
Nazca entrance markers from0x1000 to0. Therefore walking back to Moun after the crash is not
an acceptance requirement fabricated from the earlier scroll route. From45's refuge the south
boundary and internal passage are geometrically reachable; the upper region is connected in
the layout projection. This supports full reachable Dojo scope, not a guarantee that the
projected path survives NPC/event handling. From37 (8,12), the ordinary exit, cockpit and chest
approach are geometrically reachable; finite consumers must resolve real crew obstruction.

Preserve **every inherited admitted refuge**, including its outcome-route fallback, in successor
composition. Source earlier refuge rows are2,3,4,5,6,8,9,10,13,14,15,16,22,23,25,26,29,36 and43;
do not blindly enable all those rows as modern Church Record locations. Existing settled-visit
exclusions (including43), conditional3 and fixed-retreat routes remain owned by their consumers.
The predecessor explicitly registers3,5,16,23,25,2,36 and the Tristan/rain composition adds15;
accepted Moun must add its31 (20,8) Up. Preserve older route-owned anchors as well as these map
properties. Preserve the actual inherited set and reuse its accepted evidence. Check a changed
anchor/setup with a representative current service and exit; do not rerun every old refuge or
substitute an older population to pass. Static inventory alone does not prove runtime behavior.

After the source crash overwrites the live refuge with45, Egress/Wing must select45; an earlier
save whose live refuge is another admitted town must continue to use that town. Reuse the older
anchor checks and verify Record45 with a representative save/restore and paid return. Add cold
startup only if the changed contract requires it. Roft38 and late56 are
not admitted merely because the source savepoint table contains them. No Battle35 defeat run
is needed: exercise the existing return resolver with legal controlled inputs and Battle34's
real outcome consumers, without opening later combat or moving the actual crash refuge.

## Source to consumer matrix

Paths in this section name current owners, not proof of a successful chapter run.

| Source need | Actual consumer and inspected result | Classification / deciding check |
| --- | --- | --- |
| Scroll versus scene/fresh/CURRENT loads | `MapTransfer.cs`, `ExplorationViewRunner.cs`, `SceneEntities.cs`, `ExplorationContentReader.cs`; existing `scene-map`, setup-entities, reload and layout-copy instructions | Reuse. Read actual state after each load;75 event context after55 init, area73 selection and fresh versus retained temp/heal behavior require chapter consumers. |
| Mandatory113 / option1 | `remake_exploration_items.py` only binds the earlier Map06 option0 call. `TryAddPartyItem`/`FieldStoryInventory` can choose first joined pack; `FieldInventory.FieldDrop` owns removal/curse/deals, but ordinary access requires `CanWaitAtInput`. No forced story receipt selector exists. | **New mechanism M1.** Capacity, protected/cursed choices, rare removal loop, same selected recipient, acknowledgement/resume. |
| eas_5E2C4 ac_moveAbs | Lowerer emits native `ac_moveAbs`. `MoveEntityAbsolute` already exists, but `EntityActionRunner` always sets WaitingForMotion and yields. Source esc05→loc_55C8 clears timer and proceeds to the next command while motion continues. | **New admitted asynchronous behavior M2**, extending existing motion action. A waiting alias would delay shrink until arrival. Existing resize, blank, sprite wait and wait-destination are reusable. |
| Nazca253 / Zeon251 | Allocator already reserves physical47 for special sprites. `scene_entities` admits only Kraken/Taros; visuals have Kraken/Taros/Evil Spirit, not native253/251 binding. Ordinary projection assumes square two-frame/direction sheets; layer only affects priority. | **New ship projection M3**, plus finite Zeon resource admission using existing battle-style special raster extraction. Preserve physical/alias and camera behavior; do not put a ship into a 24px actor sheet. |
| Special layer and palette4 | Ship source draws two groups of nine SAT records; unsigned layer offsets first group's Y, second group's X, with parity hiding the second group. Layer ramps0→24→0 and palette4 replacements are required. Reader/runner allow entity-layer only0/16. `ScenePaletteRunner` supplies terrain-bank0 pulse or terrain/all-bank offsets, not a persistent special-sprite palette4 replacement. | M3 owns actual layer byte/palette resource lifetime and projection. Existing allocation, motion, clocks, fade and presentation acknowledgement remain. No universal hardware-register interpreter. |
| Map37 crew | `InitializeTacticalBase` has seating/dead-sprite changes not present here. `HideMapEntity` moves to0x7000 and changes current entity membership; source ship helper writes0x5E80, Down and idle to fixed unjoined1..29, retains aliases and does no HP test. Map compiler suppresses followers only for Tactical Base. | **New finite crew behavior M4**, plus content-level follower exclusion for37 in both profiles/rebuild callers. Do not invoke Tactical Base init or general Hide as a substitute. |
| Crew Talk/default | First-visit `DisplayTacticalBaseQuote` already lowers alive/deployed selection. Map37 default uses GenerateRandomNumber(4), then3756..3759; no random-text instruction exists. Main RNG/state and text delivery do exist. | M4 admits this small random text selection through the existing RNG and dialogue path. No separate generator or dialogue-state authority. |
| Camera, quake, flash, tint | Current camera-speed, wait-idle, quake, palette fade, and `flashScreenWhite` consumers exist.2/20/60 lower to1/3/8 pulses (8/24/64 modern cue ticks). Battle34 before compiles133 instructions with only flickerOnce native; after compiles192 with flickerOnce and mandatory-item JMP native. | Mostly reuse. Bind flickerOnce to the existing finite bank1 fade offsets/period6 from FLICKER_ONCE; preserve its source sequence. Do not invent another flash subsystem or confuse operand20 with20 elapsed VInts. |
| Plane helper loops | csub_5FD3A/sub_5FD4C/sub_5FD66 compile18/18/38 instructions without native calls; sub_5F32E compiles2. `ExplorationViewRunner` handles byte wrap, zero and128 mode. sub_5F338's NOP-containing loop still emits native Sleep/dbf. | Finite lowering correction, existing scroll engine. Preserve all8/8/12/16 iterations and final waits. Native names alone are not proof of missing view infrastructure. |
| Dojo local actions | After explicit import, eas_5FFC4 emits only its wait16; eas_5FFC8 emits14 actions and loses continuation at byte_60000/backward branch. cs_600CE emits339 instructions without native calls. | **Confirmed silent truncation**, a lowering defect. Preserve fallthrough into the shared loop and both phase entries using existing action jumps. Do not add a new entity scheduler or accept the partial idle animation. |
| Callback glue | Map37 init roots reject local `@Return`; item callback has unbound item-name write; finite ship palette helpers remain native; setup/init attachment is still required. | Chapter-owned finite helper lowering, not generic register emulation. Validate selected source shape; use existing item-name, return, flag, text and call instructions. |
| Return/persistence | `FieldEgress`, `Sf2OutcomeReturnPolicy`, field/battle codecs, `SetEgressMap`, Church service already own this behavior. | Register45 and new map admissions, retain inherited anchors. Check the changed anchor with one actual save/restore consumer; add fresh-process Continue only for an affected startup contract. No new save-format or anchor framework is presently justified. |
| Audio/text | `prepare_visuals` binds cue plus command/timer; `ExplorationAudio` and `SessionAudio` select against current TimerB. Existing text/token/portrait and matching Chinese catalog consumers remain authoritative. | Content/resources. Inventory presence alone is not a valid pair or completed playback; no new audio engine or translation framework. |

### Battle34 is content plus the Moun physical dependency

All17 enemies start present. The Mud Men here are ordinary defined enemies; do not import
Battle35's conditional Mud Man spawning or later Prism Flower beam rules. Cameela's raw AGI186
uses the existing high-bit two-turn mechanism:17 enemies contribute18 turn records. Leader
defeat/exhaustion, regions/point/follow orders and enemy equipment already have consumers.

| Enemy family | Necessary binding / behavior |
| --- | --- |
| Cameela | New species/body and Iron Ball102. Existing physical arithmetic suffices, but add the exact prowess tuple critical1/4 with quarter bonus, double1/4, counter1/4: the current finite switch lacks it; Zalbard's double1/8 is not equivalent. Existing turn/critical/counter rules need no new boss framework. |
| Shaman | Consume **accepted B2** physical magic drain, plus Moun's Shaman43/0 appearance. AURA2/BLAST3 are existing spell behaviors. Do not fake SPOIT or implement drain concurrently. |
| Necromancer | Existing39/0 body, Flail and FREEZE3. |
| Cerberus | Existing14/0 body and FLAME; reuse breath action and fire/ice resistance. |
| Pegasus Knight / Bow Master | Existing27/0 and31/2 bodies; Chrome Lance and Assault Shell (range2–3). |
| Mud Man / Dragonewt | Consume Moun's Mud Man7/1 admission; add Dragonewt species/body/Heat Axe40 as needed. Ordinary physical rules; no conditional reinforcements. |

Current `SUPPORTED_ENCOUNTERS` ends at32 plus44, and the scene/name/encounter readers have finite
species admissions. Extend these for34 only after prerequisites. Keep default inventories:
placement NOTHING does not remove equipped items. Original source refresh leaves Cameela's
fresh status0 despite cursed Iron Ball; do not impose ally curse behavior on her. Verify legal
equipment/status/formation variants and first-turn ordering through current rules, not a fixed
roster, exact seed or a selected receipt count. The additional prowess constant belongs to
chapter binding after B2 releases `EngineBattleState.cs`/`PrivateBattleActionBindings.cs`.

## Queue 1: mechanisms independent of complete Moun

Main-gate may dispatch these after accepting A and checking then-current ownership. Each
delivery is a separate behavior outcome with small engine unit tests, actual reader/session
consumption and only its necessary adapter observation. Do not run a chapter candidate to
prove an isolated mechanism. Use the selected engine scope and compile the actual adapter
when its code changes; the implementation owner records exact finite commands at dispatch.

For path precision, `App` below means `remake/src/Sf2.Remake.Application`, `Content` means
`remake/src/Sf2.Remake.Content`, `Game` means `remake/game/src`, and `Tests` means
`remake/tests/Sf2.Remake.Engine.Tests`. New files are candidate names, not precreated scaffolding.

### M1 — a mandatory story item can finish with full joined inventories

Implementation ownership for [#2622](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2622):
new `App/Runtime/Exploration/MandatoryItemReceipt.cs`,
`App/Content/Scenarios/StoryProgram.cs`, `App/Runtime/Exploration/ProgramRunner.cs`,
`ExplorationDispatcher.cs`, `FieldInventory.cs`, `DialogueSegmentSkip.cs`
in that same runtime directory,
`Content/Scenarios/ExplorationContentReader.cs`, and new
`Game/Exploration/MandatoryItemReceiptView.cs` attached through
`Game/Exploration/ExplorationSessionView.cs` and its `.Mouse.cs`, `.Menu.cs`, `.Clock.cs`
and new `.Services.cs` partials; `Tests/MandatoryItemReceiptTests.cs`; this M1 section.
The native member/pack page and existing English/Chinese item, confirmation and service keys
are reused. `ExplorationState`, `SessionContract`, `FieldStoryInventory`, persistence and both
catalogs require no changes. The new typed wait/commands extend the existing story/session
protocol: ordinary field preparation cannot own a locked story cursor. There is no parallel
menu business state. The services partial extracts the touched mount/presentation responsibility
to keep the handwritten view below 1,000 lines.
Finite source-call lowering belongs later in `src/sf2tool/remake_battle34_programs.py`.

Choose a typed story receipt with a resumable selection/confirmation wait. It owns the story
cursor while reusing joined-member order, inventory removal/refresh and deals custody. Do not
call the ordinary field menu while it is disabled, or grant at the first free slot discovered
after a rare discard: source DiscardItem continues selection until a non-rare removal returns.
Then grant113 to that selected member, in the first empty slot after compaction; it need not
be the discarded slot. Option0 callers retain their current full-pack result.

Small behavior cases: first available joined reserve/dead member; all full; cancellation/No
stays in selection; unsellable and equipped cursed refusal; unequipped cursed eligibility;
rare removal enters deals and loops even with new space; non-rare removal/grant when an
acceptable non-rare choice exists; only rare items discardable → rare enters deals → space is
free but no grant or story resumption, including after all remaining slots become empty;
stale selection cannot duplicate receipt; message acknowledgement resumes exactly once.
Protected/rare-only choices, or no remaining selectable non-rare item, can keep the service
waiting indefinitely. Freed capacity is not rescanned after a rare discard. Do not require
eventual success or invent a cancellation exit that completes the reward. Saving mid-service
remains unavailable; settled inventory,
deals and flags use existing persistence. Native risk is real selector/confirmation input and
locked scene resumption, tested once on a small authored legal scenario, without original media.

Merge dependency: accepted A; no Moun content dependency. Shared story/reader/dispatcher/UI
paths require release from any active B2/B3 owner. Do not overlap a B3 writer simply because
the new helper file is distinct.

#### M1 implementation and verification boundary

**Confirmed:** `receive-mandatory-item` reads an item ID through the real exploration reader
and starts `ReceiveMandatoryItem` in the actual `GameSession`. The project-authored small
fixture covers joined order (including dead/reserve), full packs, rare custody/continued
selection, same-holder compaction, protected-only/empty waiting, stale revision/token/word,
acknowledgement and nested caller resumption. Ordinary full-pack behavior and Field/Caravan
admission remain separate. Connected authored content still rejects equipment; equipped and
unequipped curse rules use separate small legal typed states carrying the parsed program.
The settled save check uses the existing save-admissible typed opening fixture and existing
codec/restore. These do not claim a playable Battle34 or authored equipment admission.

Reproduce the finite engine behavior from `remake/` with the registered absolute SDK and
shared CLI home selected by the [locked workflow](../development-and-verification.md#locked-net-workflow),
`DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`, task-local TEMP/caches, an explicit offline source
configuration and task-local artifacts. Run locked restore of
`tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj`, then Release `dotnet test`
on that project with `--no-restore`, `--artifacts-path <task-build>`,
`-p:UseSharedCompilation=false -m:1 -nr:false` and this filter:

```text
FullyQualifiedName~MandatoryItemReceiptTests|FullyQualifiedName~FieldInventoryTests|FullyQualifiedName~CaravanItemTests|FullyQualifiedName~NewGransealReturnTests.GiftUsesFirstJoinedCapacityIncludingDeadReserveAndFailureCanRetry
```

The completed initial filtered run had 44 passing regressions and 12 new fixture failures.
Retained failures also include missing WindowsDesktop reference-pack restore, the nullable
cursor compile correction, and reader fixture rejection for equipment, conflicting item names
and missing deployment initialization. After correcting only those causes, the 12 new cases
passed; the subsequently added same-holder compaction and protected-only cases passed in a
separate two-case run. The 44 passing regressions were not repeated. Failed attempts and
exact commands remain in the task-local review evidence; no original media were used.

**Confirmed:** the earlier local adapter restore failed with `NU1403` using the authorized
offline packages. [Hosted CI](https://github.com/FrankHZ/md-sf2-reverse-engineering/actions/runs/46957514968/job/143736165062)
for head `b42d15ac2938f61ebaea8f33f7861b49dc0012cf` restored successfully
but failed compilation with `CS1061`: the view accessed internal `FieldPreparation`. The view now
uses the existing public `CaravanDepotQuery.Name` projection: private definitions supply
`DisplayName`, while authored content falls back to the same field-item name. It needs no Caravan
service state; `DisplayNames.Item` retains existing localization. This one-line adapter correction
does not change Application behavior. Corrected head `b4758daf8484c5a932194e3e397f2eb6ae3abf7b`
was independently accepted with hosted adapter compilation in
[#2630](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2630); both prior failures remain
evidence. The follow-up also completed one local Debug locked restore/build successfully; neither
compile result proves native input behavior. No lock, version, SDK or product change was made.

The official package preparation first stopped after comparing the retained 58,771-byte
`Godot.SourceGenerators/4.7.2` nupkg's whole-file SHA-512 to `lock.contentHash`. That comparison
standard was wrong for this signed package: the two hashes do not have equivalent semantics.
It was a preparation-tool error, not evidence of package corruption or another restore failure.
The original download/comparison receipt remains preserved. Using SDK 10.0.204's existing
`NuGet.Packaging.PackageArchiveReader.GetIdentity()` and
`GetContentHash(CancellationToken.None, null)` confirmed the retained first package against the
lock. The remaining `GodotSharp` and `GodotSharpEditor` 4.7.2 packages were each fetched once
from the official NuGet flat-container service selected by `remake/NuGet.Config`; all three
identities and NuGet content hashes matched. Total download was 3,484,792 bytes. The first
package was not downloaded again. This correction does not erase the earlier actual `NU1403`.

After byte-preserving moves of the three conflicting task-cache directories, the real locked
restore consumed the verified local package source and succeeded. Debug build succeeded with
zero warnings/errors. Reproduction uses the registered absolute SDK/CLI home, PATH opt-out,
task-local TEMP/NuGet state, the game project, `--locked-mode`, then
`build -c Debug --no-restore -p:UseSharedCompilation=false -m:1 -nr:false`. A task-local
`DirectoryBuildPropsPath` imports the original props and assigns distinct per-project output
and intermediate paths. This is necessary because Godot's SDK defaults to the project's
`.godot/mono/temp` even when ordinary artifact-path isolation is requested. The five prior
failed-restore metadata files were backed up byte-for-byte and remain unchanged in place.
Only four newly built product DLLs and the game deps JSON (5,394,347 bytes total) were deployed
to `.godot/mono/temp/bin/Debug`; no prior DLL substituted for this build.

Before the native follow-up below, mandatory-receipt presentation remained **Unknown**. The initial first-use command,
`Godot --headless --path remake/game --editor --import --quit`, was interrupted after 21.095
seconds by the caller's preselected 16 KiB stdout guard. The retained stdout is 16,559 bytes of
ordinary initial scan/script-registration progress; stderr is empty. This is an incomplete
import, not a completed engine-error result or a successful import. It generated 336 untracked
UID sidecars (6,637 bytes), individually
listed in the ignored cleanup manifest. They were retained unstaged for main-gate review;
no pre-existing tracked sidecar changed. The held-process/Job cleanup reported clean and zero
active processes. Restore/build used 11.250 additional SDK seconds; their largest recorded Job
peak was 574,152,704 bytes; import peaked at 716,435,456 bytes, all below the 2 GiB cap.

The separately authorized `import-02` reused the verified Debug deployment without another
restore/build and added `--quiet` to the same import command. On execution head
`ad8305effb62ccab8503ccfb7702d38c63b95def`, it failed after 3.119 seconds:
the existing suspended-process launcher reported
`owned desktop exit: residual=True, cleanup=clean`. Its root process had signaled exit, but
the launcher's immediate Job/held-descendant check still observed a residual. Cleanup then
reported zero active Job processes; the targeted post-run process inventory was empty.
The helper read the root's exit code before that check, but the caller did not retain its value
when the helper threw. Residual identities and exit ordering were not recorded. Exit 0 and
successful import are **Unknown**; cleanup only establishes process reclamation.
Both retained logs are empty, not affirmative evidence of a successful import. The recorded
Job peak was 745,684,992 bytes under the 2 GiB limit; cumulative import time was 24.214 seconds.
No game launch followed this failure; the later separately authorized attempt is recorded below.

Post-failure checks retained all 336 UID bytes, added no UID, and verified the five old
restore metadata files and five deployed runtime files byte-for-byte. Git then reported five tracked
`.import` files modified: the four `assets/ui/battle-status` textures (`frame`, `hp-fill`,
`mp-fill`, `track`) and `fonts/localization/NotoSansCJKsc-Regular.otf`, all under `remake/game`.
Their content diff was empty and both index/worktree reported LF; their pre-import worktree bytes
were not captured. This Git status blocked the initial final rebase. Main-gate subsequently
moved the 336 UID files byte-for-byte into the same task's `main-gate-import-preserved`
directory, preserved the five observed `.import` files there, and restored only those five
worktree files. Independent checks confirmed the UID bytes, the preserved imports' semantic
equivalence to HEAD, and a clean checkout. Other task evidence and `.godot` remain retained.
Task, generated/runtime and UID storage measured 327,596,692 bytes before the small closing
receipts, below 384 MiB; Debug build plus deployment was 29,295,913 bytes below 32 MiB.

The prepared but unexecuted one-scene input chain is the authored full-pack fixture → protected refusal →
rare into Deals with selection retained → non-rare same-holder receipt → one acknowledgement →
ordinary movement → ordinary Quit confirmation. It uses the existing semantic `menu`/`field`
port through the real view/session, checking actual phase/token/revision and inventory after each
request; a `dispatched` reply alone is insufficient. Physical focus, real key-down/up and mixed
DPI remain outside this bounded observation. The fixture/caller are ignored task-local preparation,
not a new product or verification framework; neither was run in a game instance. No external run
or player save was created. The SDK/installation window was released after the bounded
build/import work completed, before the Girl slice took the window. The execution
of restore/build and `import-01` used head `8fbd8449c23f4945ee31e29d3a9a2fdff729c5ed`;
the separate `import-02` head is identified above. Documentation changes do not claim new
execution. No engine suite, chapter lowering, M2–M4 or publication is included.
All failures, generated files and process/resource receipts remain for independent review;
main-gate owns cleanup. Any further import or game launch requires a new explicit decision.

The owned path in `remake/tools/debug_desktop.py` now waits after the root exits until the
Job is empty and every already-held process handle is signaled, within the original total
deadline and in at most 50 ms intervals. Its optional caller-owned `exit_evidence` dictionary
keeps natural exit codes separately from before/after-cleanup snapshots, including API errors.
Unheld children remain unidentified with unknown exit codes; Job counts do not supply per-PID
evidence. Timeout, stop and API failure retain the existing forced cleanup and independent
root-handle guard. Suspended assignment, membership, memory limits, kill-on-close and handle
closure are unchanged. The non-owned path and integer root-code return remain compatible.
Callers must opt into the dictionary to retain these snapshots outside the helper; the old
native caller has not been changed or rerun.

**Confirmed, bounded non-game observation:** two authored Python process families consumed
the actual helper and existing Job owner. Each child inherited the output pipes and its real
creation handle was duplicated into the observer, checked against the same Job and registered
Python image, then retained by the owner; there was no process enumeration or PID reopening.
With a 3 s deadline, the first root exited with 23, its child completed 1.015 s later with 0,
and the helper returned 23 after natural completion (1.185 s total). With a 2 s deadline,
the second root exited with 29 while its child remained alive: `TimeoutError` retained 29,
the pre-cleanup child code was unknown, and forced cleanup produced child code 1. The second
family took 2.048 s. Both ended with all held handles signaled, cleanup clean and Job active 0;
no handle-close error was reported. Combined wall time was 3.234 s, with Job peaks
18,055,168 and 17,899,520 bytes below the separate 256 MiB limits.

The one-use ignored reproduction is `local/issue2622-exit-drain/observe.py`, launched with the
registered real Python image using `-B -X utf8`; it calls the existing suspended launcher with
the authored `family.py` and stops at the first unexpected failure. Its receipts and small logs
are retained for independent review. This was exactly two non-game families, not another Godot
import or game launch. Stop/API-failure branches, console-wrapper identity/exit ordering and
mandatory-item UI remain unobserved by this follow-up. SDK and native gameplay remain on hold;
the prior incomplete imports and unknown exit codes are not retroactively accepted.

The separately authorized `import-03` used the registered
installation's actual engine executable, not its console entry, with
`--quiet --headless --path remake/game --editor --import --quit`. Execution head was
`820cd521abbe1dc0788ada601b19cc949ed9fd9f` (tree
`45f122f17a2f94fe7bc5a6e5e59a202c54ceace2`). Direct comparison found no changed production
C# / game-project / package-lock inputs from the earlier successful Debug build. All four
deployed DLLs and deps JSON matched their retained build bytes; the actual PE metadata MVID
remained `6d271760-3cd7-4a8e-9820-c7e668b9f454`. No restore/build was repeated.

The new caller isolated `APPDATA`/`LOCALAPPDATA` under the task, following the existing
package tool's profile-location convention. Its output guard incorrectly counted the entire
generated profile against the 128 KiB text allowance. A 3,268,029-byte binary editor cache
(`editor_doc_cache-4.7.res`, `RSCC` header) and a 2,569-byte keystore triggered that guard.
This was a caller accounting error, not an observed text-budget violation or engine error.
Actual new top-level text was 36,340 bytes; retained task plus `.godot` totalled 330,909,977
bytes, below 384 MiB. Both stdout and stderr were empty.

The attempt stopped after 3.018 s. The accepted helper retained the actual engine root as
unsignaled, exit code unknown and Job active 1 before cleanup; after forced cleanup the root
was signaled with code 1, cleanup clean and Job active 0. No natural exit 0 was observed.
The Job peak was 690,475,008 bytes under 2 GiB, and cumulative import time was 27.233 s.
The caller failure, profile files and original receipt remain unchanged for independent review.
The 03 script and receipt were not edited or rerun, and no game launch followed that attempt.
All five tracked import sidecars retained their pre-attempt bytes; old failed-restore metadata and Debug deployment also matched. Post-attempt
inspection found no live UID, external game run or player save. The earlier 336 UID files remain preserved.
At that boundary, the prepared caller's readiness/menu/Quit waits and mandatory-item chain
were unexecuted. Subsequent authorized results follow below; acceptance remains with main-gate.

The separately authorized `import-04` corrected only task-local
artifact accounting. Explicit script/log/receipt paths count toward the text limit; profile,
TEMP and other generated artifacts count toward generation and the shared total, without
extension-based text guessing or duplicate directory totals. Static classification retained
all 03 evidence: 36,340 bytes of text and 3,270,598 bytes of profile output. Before running,
the classified shared total was 330,950,887 bytes, generated output 23,207,784 bytes and Debug
build/deployment 29,295,913 bytes; no artifact had an unknown role. New stage paths used 04,
and the registered engine, production inputs and Debug identity still matched.

On actual execution head `9aacb90ede13febd4983a9cdd9ab5e146a2fa76c` (tree
`ddda25bb237b41286a675a3f025b2a7a8296f084`), the one import-04 attempt stopped after 23.541 s
at the 64 KiB stderr guard. The complete retained stderr is 66,781 bytes: exactly 336 missing
UID warnings saying the files were recreated from cache, with their source-location lines;
there are no other nonempty lines or `ERROR`/`SCRIPT ERROR`/unhandled-exception matches.
Stdout is empty. Quiet mode did not suppress these warnings. No log was truncated and no
game followed that failed attempt; warning-only output is not proof of successful import.
Before cleanup the actual engine root was unsignaled with unknown exit code and Job active 1;
after forced cleanup it was signaled with code 1, cleanup clean and Job active 0. Natural exit
0 was not observed. Peak Job memory was 731,934,720 bytes below 2 GiB.

Post-failure accounting was 334,297,831 bytes shared total, 26,485,123 bytes generated output,
110,515 bytes of declared new text and the unchanged 29,295,913-byte Debug allocation, within
the respective 384 MiB / 64 MiB / 128 KiB / 32 MiB limits. The separate stderr cap was exceeded.
All 336 live UID files (6,637 bytes) match the preserved originals. The tracked
`remake/game/fonts/localization/NotoSansCJKsc-Regular.otf.import` has an empty content diff
but modified Git status; it and the live UIDs remain unstaged for main-gate cleanup. Old
restore metadata and the five build/runtime deployment files still match. The generated
state prevented a clean committed planner claim pending main-gate handling. No external game
run, save, SDK/build or download occurred during that attempt.

**Confirmed — current M1 native boundary:** the separately authorized `import-05` and sole
`game-01` completed on the same execution head/tree identified for import-04 above, consuming
the unchanged Debug deployment and MVID. The 05 static caller initially compared Windows
manifest separators with Git separators and failed before any engine launch. Its failure is
retained separately; the corrected comparison normalizes only path keys, rejects duplicate
normalized keys, and requires all 336 live UID paths and bytes to equal the preserved files.
The original manifests and live files were not changed. The cumulative text allowance was
raised prospectively to 224 KiB; the complete earlier 66,781-byte stderr remains counted,
and each new stdout/stderr stream still has its own 64 KiB cap.

Reproduction uses the retained one-use `native-stage-05.py import-05`, followed only on
actual import success by `native-stage-05.py game-01`, under the same ignored M1 task.
It calls the accepted suspended owned-process helper with the registered actual engine
executable, a 2 GiB Job limit and isolated profile/TEMP. No restore, build or download was
repeated. Import took 3.614 s with empty stdout/stderr and a 687,665,152-byte Job peak.
The actual held root naturally exited 0, the Job was already empty before cleanup, all held
handles were signaled, and cleanup was clean without API errors. Earlier forced exits and
unknown import outcomes remain failures; this result does not reinterpret them.

The single game launch took 2.507 s, with a 314,753,024-byte Job peak. Its hello PID matched
the held engine root and its module matched the verified deployment MVID. The existing
DebugPortHost semantic menu/field inputs traversed the real view/session chain; 83 observations
and 20 actions completed in 1.958 s within the 85 s / 140 observation / 40 action caller bounds.
Published state, host menu and Quit slots were awaited across distinct frames, without fixed
presentation sleeps or action resubmission. The retained compact sequence establishes:

- Full joined packs entered visible `MandatoryItemWait`; protected slot 2 was refused without
  changing revision/token 3 or inventory.
- Rare word 61 moved into Deals (14 to 15), compacting the holder to `[0,113,0,127]`.
  Its acknowledgement returned to selection at revision/token 6, with no story completion
  flags despite the new empty slot.
- Discarding nonrare word 0 delivered item 113 to the same holder's first compacted empty slot:
  `[113,0,113,127]`; the other holder and Deals remained unchanged. One result acknowledgement
  resumed the caller, cleared the wait, hid the service and settled flags 900/901. An additional
  old menu-context confirm returned `action-unavailable` and did not issue another item.
- The next ordinary right input moved the actor from `(384,384)` to `(768,384)` and settled.
  One menu-open reached the system menu; normal selection reached Quit, its confirmation page
  and the affirmative choice. The actual held engine root then naturally exited 0, with Job 0,
  all held handles signaled and clean cleanup. EOF or dispatch replies were not exit evidence.

The visible service release-barrier projection was false while selecting and true after
acknowledgement hid the service. **Unknown:** physical focus, real key-down/up and held-release
behavior, mixed DPI, and transitions shorter than the sampled frames. Semantic dispatch does
not prove those physical-input boundaries. The extra confirm tested an obsolete menu context,
not an injected stale token. Initial free-space, reserve/dead-party and other legal variants
remain covered by the existing small behavior cases, not a new native matrix. No screenshots,
Save/cold-read, original assets or full chapter were exercised.

After both receipts were fully written, shared task/runtime/external storage was 338,665,636
bytes under 384 MiB; cumulative text was 175,191 bytes under 224 KiB. Generated output was
30,788,651 bytes under 64 MiB and Debug build/deployment remained 29,295,913 bytes under
32 MiB. New receipts were at most 10,780 bytes. Game stdout contained 180 bytes of engine/
renderer identification, stderr was empty, and the 177-byte runtime log contained no engine
error. No player save was created. All 336 live UID files still matched preservation; the five
registered `.import` sidecars had only allowed newline normalization, with unchanged old
restore metadata and deployed assemblies. Processes are released; retained task, live generated
files and the exclusive external run remain for independent review/archive and main-gate cleanup.
Issue #2622 remains open for independent acceptance; there is no further runtime authorization.
After the runtime consumer released the files, main-gate separately preserved the live UID
and sidecar bytes, moved only those UIDs and restored only the five sidecars. The resulting
clean checkout permits final documentation planning; execution evidence and Debug/cache remain
retained. Final alignment to #2639 does not claim that the earlier deployed MVID ran its changes.

Keep generated UID/import sidecars in their live project paths while the import cache,
runtime or evidence-archival consumer still needs them. Main-gate cleans them only after
those consumers release them; moving or restoring them merely to obtain clean Git/planner
status during that interval is not part of runtime acceptance.

### M2 — boarding movement continues while its action script shrinks the actor

**Current accepted boundary:** #2639 adds the trailing `Wait` option to absolute destination
moves, defaulting to blocking for legacy content. Explicit nonblocking moves continue the
following actions after destination admission; obstruction still retries before continuation,
and `wait-destination` waits for actual arrival. The accepted small behavior cases exercise
these paths through the real reader/session, including sprite-request acknowledgement and
subsequent ordinary movement. Full Nazca ship presentation remains **Unknown**; this accepted
mechanism and the M1 observation do not establish a complete chapter. No M2 runtime or tests
were rerun for this documentation update.

Minimum ownership: `App/Content/Scenarios/StoryProgram.cs`,
`App/Runtime/Exploration/EntityActionRunner.cs`, `Content/Scenarios/ExplorationContentReader.cs`,
`src/sf2tool/remake_exploration_actions.py`, and `Tests/EntityMotionTests.cs` or one small new
`Tests/AbsoluteEntityActionTests.cs`. Reuse `Domain/Maps/EntityMotion.cs`; change that file only
if the actual admitted Start/Tick behavior fails the named source semantics.

Extend the existing absolute action with explicit waiting behavior, retaining existing waiting
callers' semantics. Source `esc05_moveToAbsoluteDest` → `loc_55C8` proceeds to the next command,
with normal obstruction retry before installation. The later ac_waitDest supplies the wait.
Tests must demonstrate size/sprite commands reached while position still differs from destination,
blocked destination retry, no teleport and final wait/idle ordering; retain existing absolute
movement behavior. Current resizable flag/global size/sprite-refresh consumers already support
the22→12 sequence. A native observation is needed only for the actual shrinking presentation
while moving, using ordinary input/projection; no new graphics system is implied.

The Dojo action-loop repair can accompany finite lowering in content, using existing jumps;
it is not another movement mechanism. Directly inspect both complete emitted streams and run
their actual engine actions across loop wrap. Do not add tests of the compiler itself.

### M3 — special ship layer, palette and projection survive scene changes

Current mechanism: authored sprite253 uses an explicitly indexed `composite` resource with
eighteen bounded rectangles, divided into two groups of nine. It has no ordinary `directions`
sheet. The first group subtracts the unsigned layer from Y; the second subtracts it from X and
is hidden on even logical service parity. Geometry and palette indices are data; the existing
actor, physical47/alias128 allocation, motion, camera, declaration reset and sprite-ready
acknowledgement remain authoritative. Ordinary actors retain layer0/16 admission. Sprite251
can use the existing48px battle-style shape; this does not bind its original private resource.

`entity-layer` accepts a byte for the admitted composite actor; `adjust-special-layer` accepts
only delta−1/+1 and wraps that byte. `special-palette` selects sixteen indexed colors and a
`return` boolean; `restore-special-palette` requests the resource's base colors with return
disabled. Both continue their caller immediately. `ExplorationDisplay.Special` owns the
transition independently of terrain and RGB remaps. Replacement snapshots current colors;
the established32-service component interpolation applies, and return=true exchanges the
target/copy roles every32 services until superseded. Return=false stays at its selected target.
Scene-map loading preserves this bank; ordinary rebuilding and scene termination release it.
Same-body ordinary field return requires explicit base restoration to settle first, then drops
this transient state. A queued ordinary Rebuild instead consumes the bank with the actual map
replacement, before destination initialization; its admission checks that pure replacement's
state, without exempting preserved visits or changing unrelated display checks. There is no new
save field or actor model.

The timing/parity facts consume the already pinned `c834c652b6862bc5679fd7f69a38a7093206efc6`
procedural symbols `UpdateFadingPalette`, `UpdateBasePalettesAndBackupCurrent` and
`specialSpriteUpdate_Exploration`; the narrow inspection read12,484 bytes across those two
source files. No original geometry, palette words or image payload was used. Low timer byte1
is not cleared by the exchange, so a single automatic return would be incomplete. Logical
services here are not evidence of hardware frames or DMA completion.

Managed reproduction: run `dotnet test` on `remake/tests/Sf2.Remake.Engine.Tests` in Release
with filter `FullyQualifiedName~NazcaShipPresentationTests`, under the locked workflow.
Eight new actual authored-reader/session cases cover declaration, byte wrap, the shared
state-to-projection function, palette slot identity/replacement/return across a scene map,
restoration and field input, queued Rebuild/arrival/on-load release, normal layer admission,
and existing motion/camera/sprite refresh.
Fourteen affected existing palette/shared-graphics cases passed. Nonblocking palette commands
advance the caller immediately; scene continuity preserves actor identity and retained resources,
not frozen animation counters or RNG object identity. Corrections used the affected cases and
retain their original failure evidence for independent review.

The adapter uses the same finite projection, one indexed texture updated in place, and existing
presentation/resource observations. Ordinary sprite preparation was extracted into
`ExplorationPresentation.Sprites.cs`; preheat, sprite-ready preparation and drawing all accept
the composite. Engine behavior and actual adapter compilation are accepted with #2641.

**Confirmed — finite actual adapter observation.** The existing imported product at
`b55b56cdb72ee91cbe9cbe6ae02102bed8d76f59`, Godot4.7.2 and live module
`e210cb48-7340-4428-8131-5588fe4c7b78` consumed a self-authored v8 package through
`--authored-package`. The documentation checkout was
`9f4aae7ec7b9f8407de9fe016b75c4df9ea99338`; it was not rebuilt into that module.
The five deployed product files matched before and after observation. No build, import,
original resource read or capture was needed.

Reproduction uses the `NazcaShipPresentationTests`4×3 indexed resource and eighteen2×3
rectangles, three small self-authored fields, and the existing owned non-console launch and
DebugPortHost interfaces. Start in an ordinary published field with a matching camera draw;
`field interact` invokes the canonical population alias128 callback. Declare the composite,
set layer24 and low1 palette, wait180 services, FadeOut→scene-map→FadeIn and wait180,
restore the base bank, wait32 then120, replace with low1 again, wait120, and queue an ordinary
Rebuild to a destination onLoad. Poll existing `observe state`; do not add an observer or
replace actual draw readiness with a dispatch reply. A normal `field right` after arrival
checks the next ordinary consumer. Inputs use the fixture's authored positions/colors, not
the original ship layout, map or palette. The source scene has no battle/asset binding.

In the accepted run, actual DrawShip samples had eighteen parts at slot47/entity128/sprite253.
Each sample's camera session, revision, observation sequence and simulation tick matched its
current state. At scale4, the2×3 parts drew8×12 rectangles; all eighteen positions matched
group0's Y−24 and group1's X−24 relative to the observed actor/camera origin. Odd/even samples
showed18/9 visible parts and the second group's `hiddenByParity` changed accordingly.
Palette slots2/3 began at equal0x444, then diverged in the actual texture selector, including
0x666/0x222. The scene-map retained the actor and live bank. Explicit restoration produced
0x444/0x444 in matching draws before the later low1 request. The queued Rebuild reached the
destination onLoad with the old composite and special bank released; ordinary control returned,
then one Move changed player X1152→1536 at Y768 and settled. These coordinates are logical
fixed-point state; the draw samples separately record pixel coordinates.

The accepted observation lasted15.011 seconds with peak owned Job310,026,240 bytes and no
stderr. It ended by the requested protected stop: the live root was terminated and reaped,
Job0/held-signaled/cleanup-clean verified. This is not a natural Quit result. Earlier bounded
attempts retain an unavailable action before full draw readiness, one engine exit0 before
publishing a session (cause **Unknown**), and an unavailable action from the authored event's
noncanonical alias; correcting the fixture to entity128 enabled the ordinary trigger. No
product change was made to obtain the observation.

This confirms finite composite draw/state, indexed palette progression, scene retention and
usable ordinary return through the actual adapter. It does not prove every pixel, physical
focus/key-down/up, hardware frame/DMA timing, natural Quit, original253/251 resource bindings,
Battle34 transport/scene admission, Orb, save inheritance, or the complete voyage/crash.
The [prepared resource check](#prepared-nazca-ship-for-voyage-content) below covers the
original sprite 253 binding in the managed consumer. Native display of that resource is **Unknown**.

Current ownership: `Game/Exploration/NazcaShipProjection.cs` and the presentation's main,
Sprites and Palette partials; Application scenario definitions and existing ProgramRunner,
ScenePaletteRunner and MapTransfer; Content's asset, instruction and palette readers; and
`Tests/NazcaShipPresentationTests.cs`. Allocation and persistence remain unchanged. The small
Application projection value is consumed by the actual adapter, not a parallel actor model.
Later C1/C2 source lowering and private resource binding remain separately scoped work.

Admit253's finite special geometry and its palette resource explicitly. Reuse physical47/alias128,
existing motion/camera and presentation clocks. The layer is an unsigned offset, not a height
or z-order replacement. Support source explicit24 and modulo-byte increments/decrements, including
0→24 and24→0; preserve the two nine-record groups and parity behavior. New declaration resets
layer0; a scene-map load resets area scroll but does not itself recreate actors. Bind Zeon251
as a finite existing battle-style special asset, distinct from the Evil Spirit252 graphics swap.

Palette helpers replace16 words of base bank4 and preserve their selected timer-low-byte1/0
meaning; existing bank0 pulses/offsets cannot express that lifetime. Add the narrow special
palette transition/resource selection to the existing presentation state, including the final
Nazca palette restoration, without a general RAM/register model. Source helpers remain finite
lowering; raw palette words stay private. FlickerOnce should use the existing bank1 fading
mechanism, not this new special-sprite state.

Small tests cover declaration/reset, live layer wrap, group offsets/parity, palette replacement
and restore across a scene-map boundary, and normal actor projection remaining intact. Native
risk is non-square composite projection, palette change, camera-follow and eventual wait completion;
observe actual resources/state/input/errors, not screenshots. Mechanism acceptance can use
authored synthetic tiles. The private sprite 253 binding is recorded below. Any further real asset
preparation must get an explicit bounded implementation budget, not inherit permission from A.

### M4 — both ship visits retain fixed crew identity and ordinary Talk

Current mechanism ownership is `App/Runtime/Exploration/NazcaCrew.cs`, `StoryProgram.cs`,
`ProgramRunner.cs`, `FieldVisitBindings.cs`, `Content/Scenarios/ExplorationContentReader.cs`,
and `Tests/NazcaCrewTests.cs`. The named `initialize-nazca-crew` instruction requires the fixed
physical slots 1..29 / characters 1..29 bindings and a follower-free population. Unjoined records receive
the four 0x5E80 coordinates, Down and the real idle action; joined records retain their positions,
sprites and action state regardless of active membership or HP. Visibility, aliases, current
entity membership and party resources are unchanged. In particular, a later living unjoined character 26
can be positioned by its caller; copying Tactical Base's `Visible=false` would break that case.
F76 does not join character 26 or append an ordinary follower. The initializer is explicit;
`setup-entities` rebuilds the selected population without invoking it.

`random-text-cursor` draws once through `BattleRandom.NextMain`, updates the carried main seed
and selects a bounded text range. The finite default-Talk caller selects 3756..3759 and then uses
ordinary `ShowText` and entity-event cleanup. Text acknowledgement does not rerun the selector;
normal text-service RNG consumption still follows the existing rules. The four documented word
seeds 0/1260/2521/3781 are injected only for this random-selection rule, in the high word of the
existing main-seed image. First-visit alive/deployed quotes retain the existing branch/text path.

`src/sf2tool/remake_battle34_programs.py` validates the complete named crew procedure and shared
default-Talk shape, including its return. The main compiler delegates only the two named Map37
initializer call sites and the named default callback; unknown shapes remain explicit failures.
The module is registered in `REMAKE_PRODUCER_PATHS`. Map37's common map compiler population
construction suppresses ordinary followers for both profiles and their setup rebuilds. Full
initializer continuations and chapter assembly remain Queue 2 work; this finite lowering does
not claim the alternate cinematics or every init-local branch already closes.

**Confirmed at the authored mechanism boundary:** seventeen new cases use the actual authored
reader/session for fixed identity, active/reserve/dead distinctions, living/unjoined repositioning,
both setup profiles, bare rebuild, default Talk, existing quote selection and ordinary return.
Four existing Tactical Base cases also passed. Stable-visit cases reuse the existing lawful
opening party/provenance, implicit music and refuge with the parsed authored world; the public
authored start itself does not claim an opening save profile. They capture through the actual
codec, read unchanged bytes into a new session, compare recaptured bytes, then Talk and Move.
The installed idle is resolved by a finite `ProgramEntityActions` binding to the initializer,
without a new source kind, save field or wire format.

The single finite pinned-source run emitted two programs/five instructions equal to the two
authored test instruction constants, with no native operation. Reproduction uses the registered
pin and the existing `OriginalPrograms` on only `headquartersfunctions.asm` and Map37's
`s2_entityevents_999.asm`, plus enums; it does not read a world or original media. Run
`dotnet test remake/tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj -c Release --no-build --no-restore --filter FullyQualifiedName~NazcaCrewTests`
against the selected locked Release build for the mechanism consumers. Normal verification
selection remains the clean committed repository planner; hosted adapter compilation is separate.

Retained local failures are two test-source compilation errors (raw-string braces and a setup-ID
access), then the two cold fixtures' missing music and refuge prerequisites. The first behavior
run completed 19 pass / 2 fail; only the two cold nodes were rerun after each fixture correction,
ending 2 pass. No production save rule was relaxed, no accepted passing matrix was rerun, and no
local aggregate or adapter build was substituted for the selected hosted checks.

**Unknown:** natural visits, actual ship obstruction, conditional chapter callbacks, all original
text/catalog/resource bindings, native presentation/input, and full Nazca progression. The small
world uses project-authored coordinates, prose and visuals; it is not original map evidence.
Native crew obstruction and Talk remain chapter risks, without a separate process matrix.

## Queue 2: content composition and independent checks

| Order | Concrete composition and acceptance dependency |
| --- | --- |
| C1 finite lowering | The existing `remake_battle34_programs.py` owns named local init branches, mandatory tail call, Orb callback and ship palette/layer/scroll procedures. Scene lowering admits the named special sprites and bank1/period6 flicker; action lowering preserves both Dojo entries and their shared backward loop. The main compiler and reader are unchanged. The finite managed boundary below is implemented; chapter composition still requires predicate-closed programs and real resource/caller admission. |
| C2 encounter and resources | New `src/sf2tool/remake_battle34_content.py`; finite34 registration in `remake_exploration_battles.py`; `PrivateBattleEncounterReader.cs`, `PrivateBattleActionBindings.cs`, `BattleSceneContentReader.cs`; selected existing scene producer helpers only as needed. Reuse accepted rules for independent local checks; compatible accepted Moun content is needed only for successor package assembly. Add Cameela tuple/species and Dragonewt, retain33 Shaman/Mud Man. Reuse scene/media families and exact source audio pairs. |
| C3 full map/callback surface |37 default/999,45 full visit,55 init/boarding,75 copied layouts and scroll, scene53/59/73. On59 admit only the itinerary through the five scenes under its actual predicates; no late battle/ending capability claim. Use compatible controlled F76/F836/434 state; no real Moun save is required. Preserve74 eastern return and all previous maps/profiles/anchors. Register45 church and new field-Egress map capability. |
| C4 text, guidance, boundary | Resolve every reached text/token/name/portrait, including mandatory214/215, crew default3756..3759 and Dojo2081..2112/4170 as actually called. Use matching English/Chinese catalog with `world.text` namespace. `PrivatePostVoyageGuidance.cs`, `Game/Localization/GameText.Guidance.cs`, both PO files and `objective-guidance.md` need serialized ownership. Put the reversible Roft stop on75's source west-scroll event, with ordinary movement back available. |
| C5 actual consumers | New finite `Tests/Battle34ContentTests.cs` and/or `Battle34RulesTests.cs` exercise real readers/GameSession/rules/codec, not producer/probe tests. Register genuinely new engine-only producer paths in `src/sf2tool/verification_engine_paths.py` only at this handoff. Current document records results. No formal selection edit belongs to these implementation slices. |

This order prevents a reader from accepting a beautiful but unfinishable ship scene. Scene53/59
are cutaway resources in this itinerary, not new free-exploration destinations. Retain old
capabilities and unsupported future boundaries explicitly; do not open all maps merely to
silence transfer validation. A change to this player outcome or a genuine shared-path conflict
returns to main-gate before implementation, while independent mechanisms may proceed.

### C1 current finite closure and managed return boundary

**Confirmed:** the bounded existing `OriginalPrograms` audit at the registered
`c834c652b6862bc5679fd7f69a38a7093206efc6` pin completed 57 program roots and two Dojo action
entries. Its roots cover Battle34 before/after, Map37 first/alternate init and Talk/item
callbacks, boarding/departure, the five Map59 itinerary scenes, and Dojo entry/action calls.
The two action entries emit 24 and 23 operations, respectively: the first wait16 occurs once,
then both share the complete two-half cycle and backward jump. A direct normalized comparison
matches those actions to the authored behavior input. Source-shape rejection remains strict;
no generic register or branch interpreter was added.

The result is predicate-closed for the early itinerary, not all Map59 states. Map59 with
F999 clear calls the five scenes before writing its flags/refuge. With F999 held, F443 clear
returns; F443 held retains an explicit `nazca-future-zeon-entry` unsupported operation.
That future branch is neither removed nor made reachable by an invented early flag write.
The audit's other roots have no emitted native operation; this is not evidence of natural
arrival, resource availability, complete original presentation, or an assembled chapter.

`NazcaProgramClosureTests` uses project-authored prose, rectangles, positions and small audio
buffers through the real authored reader and `GameSession`. Its 19 small cases cover init
branch/flag behavior, the held-item Orb caller's item/position/facing/possession guards and
advice/departure returns, mandatory receipt acknowledgement before continuation, both Dojo
cycles with blocked-movement retry, cross-scene-map actor/special-bank retention, named loop
waits, queued arrival/onLoad, and subsequent ordinary input. The settled arrival consumer
uses the existing opening provenance/music/refuge bindings, writes the real codec, restores
unchanged bytes into a new session, compares recaptured bytes, then moves. It adds no save
field, alternate serializer, media binding or original map fixture.

The after-scene consumer exposed a real return defect: a completed bank1 `[-1,0]` flicker
retained its map-bound `Display.Scene` through the existing outcome tail
`FadeOut → battle-return-map → FadeIn`, rejecting ordinary field input. Rebuild now releases
that old Scene together with its old map palette binding. Preserve, scroll, scene-map special
bank retention, ordinary display admission and fade ordering are unchanged. The test uses
the actual `ReturnBattleMap` operation with an authored return anchor, waits for the mandatory
item's acknowledgement, checks the target Base/onLoad and Scene release, then moves. It does
not add an absent source scene-map or terminal EndScene to conceal the failure. This proves
the controlled return seam, not actual Battle34 victory or its full after-scene content.

Audio commands, SoundWait and PreviousMusic keep their existing semantics and TimerB identity.
The small authored audio case exercises distinct 116/CC, 111/CC and 118/CC bindings; it does
not replace them with BD, nor replace command32 with SoundCut. **Unknown:** the real initial
context of command93, command32's silent-slot resource binding, original audio preparation
and listening results. These remain C2 resource dependencies, not a reason to omit commands.

Reproduce the finite source audit with the existing compiler over the named before/after,
Map37/45/55/59 setup/script roots and required registered text-source dependencies only;
do not read a world, ROM or media for this check. Managed reproduction after a locked Release
build is `dotnet test remake/tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj -c Release --no-build --no-restore --filter FullyQualifiedName~NazcaProgramClosureTests`.
The retained local run first completed 11 pass / 8 fail; seven fixture corrections passed
the targeted rerun, and the real return defect remained red until the Rebuild fix. The final
return node and three adjacent existing full-fade/queued-bank cases passed. Initial raw-string
compilation, fixture binding/map-ID, membership and Ruff failures remain retained; no completed
aggregate was rerun. The clean committed planner and exact hosted adapter check remain separate
gates. No candidate, native instance, chapter resources, physical input or C2–C5 acceptance is
claimed by C1.

### C2 current physical-profile and independent encounter boundary

**Confirmed:** the exact Cameela source prowess tuple
`CRITICAL125_1IN4|DOUBLE_1IN4|COUNTER_1IN4` now binds to one named
`PhysicalCriticalRule` with critical denominator4, bonus shift2, double denominator4 and
counter denominator4. The private constructor, combat algorithms and other profiles are
unchanged. The AGI high bit still creates a separate turn-order entry; it is not the physical
action's double-attack roll. An enemy's equipped Iron Ball retains ordinary enemy attack
binding without applying the ally equipment curse lifecycle.

The five authored cases in `Battle34ContentTests` assemble definitions through the existing
`PrivateBattleScenarioReader.Assemble` binding and `GameSession`. They exercise
quarter critical damage, the AGI extra-entry variant, armed/unarmed enemy attack and double
rolls, and ordinary player attack/counter/AI presentation acknowledgements followed by
renewed battle control. The small arena, actor resources, weapon strength and prose are
authored; this is neither the original Battle34 map nor authenticated private file admission.
The two existing narrow Zalbard-critical and ally-curse behaviors remain passing.

Reproduce after a locked Release build with
`dotnet test remake/tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj -c Release --no-build --no-restore --filter FullyQualifiedName~Battle34ContentTests`.
The first local selection completed six passes and one fixture failure: it read Selection
before consuming the initial AI presentation. The corrected consumer explicitly completes
the actual `SessionStarted.Result` through existing scene commands; only that failed node
was rerun and passed. No production input or combat rule was changed to fix the fixture.

**Confirmed:** independent Battle34 private file admission now reuses
`remake_exploration_battles.prepare_encounter` and the existing
`PrivateBattleEncounterReader` pin table. The unchanged preparation checks the registered
USA ROM identity, upstream commit `c834c652b6862bc5679fd7f69a38a7093206efc6`, and selected
source files against that Git object before producing ignored private transport. Placement
uses `data/battles/spritesets/spriteset34.asm`, ROM `[0x1B5BCC,0x1B5D76)` (426 bytes);
compressed terrain uses `data/battles/entries/battle34/terrain.bin`,
`[0x1B002E,0x1B0214)` (486 bytes). The pin retains the checkout source's actual bytes,
including its line endings, and the generated placement/scene digests. It does not substitute
an unverified export, alter the canonical inputs, or rebuild a world/media package.

`ActualBattle34ControlledStartAdmitsItsRosterAndReturnsControlAfterAnOrdinaryTurn` starts
the real `PrivateBattleScenarioReader` through `GameSession.Start`, using those three files
and the existing authenticated static/enemy/gold inputs. It consumes the 32-by-32 Map55
battle, 12 formation templates and 17 live placed enemies, six regions (including region3's
three effective vertices) and one AI point. Cameela's admitted source identity92 uses the
quarter-critical profile and two turn records. The one-member controlled party completes
ordinary Confirm → Stay → Confirm, actual enemy/scene processing, and reaches its next
round's player control alive at the same position. Formation and region data are admitted;
this check does not claim that region3 was activated by a player crossing.

Reproduce in an isolated checkout after loading its private-input configuration:

```powershell
python -B -X utf8 -m sf2tool.remake_exploration_battles --battle 34 `
  --upstream $upstream --rom $rom --output $newIgnoredEncounterDirectory
```

Use a new ignored output directory. Select the resulting `placement.json`, `scene.json`
and `terrain.bin` through the existing `SF2_PRIVATE_BATTLE01_DATA`,
`SF2_PRIVATE_BATTLE01_SCENE`, and `SF2_PRIVATE_BATTLE01_TERRAIN` variables (the names are
legacy shared selectors). Supply `SF2_PRIVATE_STATIC_DATA`, `SF2_PRIVATE_ENEMY_DATA`,
`SF2_PRIVATE_ENEMY_GOLD`, and `SF2_PRIVATE_CONTROLLED_START`. The exercised start is v1,
battle34, controlled-skip/already-refreshed-and-equipped/roster-only, Normal, seeds123/456,
one Bowie/class0/level30 with HP80, MP16, ATT65, DEF55, AGI100, MOV6, status0, empty
item/spell slots and missing-candidate word0. These are explicit legal controlled values,
not a claim about natural growth, recruitment, or preceding campaign continuity. Run the
filtered `Battle34ContentTests` command above after a locked Release build. The actual
private case and all five retained authored cases passed; the build had no warnings/errors.

**Confirmed:** `remake_battle34_content` now mounts a separate `battle-scenes.json` from
the admitted Battle33 scene and the registered prepared retail library. Its 7,213,352-byte
output is below the existing 8 MiB reader limit. It reads the selected transport and two
pinned source files (enums and enemy map-sprite identities), without reading a chapter world,
decoding media or rebuilding a candidate. Cameela48/0 and Dragonewt12/1 join the six reused
enemy bodies; their attack/dodge sequences are48/108 and12/72. NAZCA background/ground23,
the donor ally equipment and three FieldDeath exit frames are retained. Enemy four-byte
sequences have no independent weapon overlay; Iron Ball and Heat Axe do not acquire one.
The shared mount's default32→33 result was compared directly against its accepted version:
all7,180,200 output bytes, enemy identities and recorded source dependencies were identical.

```powershell
python -B -X utf8 -m sf2tool.remake_battle34_content `
  --upstream $upstream --library $preparedRetailLibrary --donor $battle33Scene `
  --encounter $battle34EncounterDirectory --output $newIgnoredSceneDirectory
```

Select that output with `SF2_PRIVATE_BATTLE_SCENE_CONTENT` as the eighth input to the actual
`PrivateBattleScenarioReader`. Scene validation receives static member identities from the
already authenticated static file, using the same parser as `OpeningAllies`. Those identities
remain local to `BattleSceneContentReader`; returned gameplay `PrivateBattleDefinitions.Allies`
stays unchanged. Otherwise an attached controlled-world encounter could make opening/growth
logic apply source initial prowess to controlled members. The scene and no-scene consumers
check that this gameplay collection remains empty. Opening growth checks remain in place;
non-scene and chapter call paths keep their existing selection. The initial actual scene read
failed `scene-ally-member` because the independent reader previously supplied no member
identities; the failed results are retained.

`ActualBattle34ScenesPresentAnOrdinaryAttackAndReturnControl` passes with the same one-Bowie
controlled start above, except DEF100, explicit EXP/kills/defeats0 and equipped Short Sword57
(item word185); ATT65 remains the supplied already-refreshed value. It admits all17 enemy
bindings, including four Dragonewts, resolves Bowie's inherited weapon frames, moves through
ordinary legal path inputs, performs a physical attack, consumes its real scene completion
and acknowledgement commands, and returns to player control with Bowie alive. This proves
managed scene consumption, not rendered pixels or natural growth. The unarmed variant also
passed. The existing no-scene admission/turn case passed separately. Earlier fixture failures
remain recorded: unspecified EXP blocked an action; the lower-defense lone participant
reached the unsupported standalone leader-defeat program; an xUnit assertion spelling failed
the analyzer. Only affected nodes were rerun after correction, without changing combat rules.

### C2 native startup failure before Map55 binding

**Confirmed:** the native `--private-battle-start` for Battle34 reaches a logical battle state
and fails to mount its battlefield. The protected Windows Godot 4.7.2 Mono run used the
retained encounter and 7,213,352-byte scene file above, the authenticated static/enemy/gold
inputs, and the DEF100/Short Sword controlled start. The Debug build used locked SDK 10.0.204
from `792e090a1b046a25732f4444c249a77e3f0c2115`. The previously imported project was based on
`b55b56cdb72ee91cbe9cbe6ae02102bed8d76f59` with identical tracked `remake/game` source
between the two commits. The deployed Debug adapter's
`5f0112c9-742a-4948-9d8a-08dfcead60fd` module ID and the held native process PID both
matched `hello`. The run used English, Original graphics, Dummy audio and a disposable
profile with background playback.

Select the eight inputs above. Launch the normal Debug project with
`-- --private-battle-start <controlled-start.json> --input-settings <run-settings.json>`
using the [protected background launcher](../../tools/debug_desktop.py) and an explicit
`SF2_DEBUG_PORT`. Issue `hello`, then `observe scene` with
[the existing client](../../tools/debug_client.py). The first scene observation showed
round 1, revision 5, `ally-0`, and `failure: battlefield-map-resource-unavailable` with
no scene phase or wait token, the close-up hidden and zero scene textures. The same reply
reported logical `hasBattleControl: true`. The adapter failure blocks its input route, so
that Boolean alone cannot establish usable combat control. The run stopped before sending
battle input. Forced Job cleanup signaled the root with exit code 1 and left zero active Job
members. The native stderr was empty.

GameRoot passes the eight arguments to PrivateBattleScenarioReader.
The reader binds the close-up scene while leaving `ScenarioDefinition.Exploration` absent.
The encounter declares a Map55 source region.
The battlefield viewport builds that region
from the exploration map and its visual resources before the adapter can route ordinary input.
`SF2_PRIVATE_EXPLORATION_CONTENT` is consumed by the other launch routes. Selecting it on
`--private-battle-start` could not supply the missing Map55 binding at that product head.
[Host selector](../../game/src/GameRoot.cs) ·
[Independent reader](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs) ·
[Battlefield viewport](../../game/src/Battles/BattleMapViewport.cs)

### C2 independent battlefield presentation

**Confirmed:** the standalone reader accepts a version-1 `battlefield.json` for the selected
encounter. The adapter selects it through `SF2_PRIVATE_BATTLEFIELD_CONTENT` on
`--private-battle-start`. The sidecar binds a single map definition and its visuals. The
reader preserves the admitted start and its private definitions, and the resulting session
has no exploration definition or opening/growth inputs. The battlefield viewport continues
to take its map and visuals from the world when an exploration definition is present.

The 41,044-byte Battle34 sidecar uses canonical Map55 layout and area data compared directly
with the registered prepared Map55 layout, areas and 70-block bank. The original atlas is
128×320. The shared source plane has zero overlay offset. The sidecar carries walking
sprites 0, 88, 89, 90, 112, 127, 137, 147 and 156 for the selected roster and preserves the
two referenced portraits 0 and 44. Existing prepared files supply these resources. The
producer emits one fresh sidecar while reading encounter metadata from `scene.json` and the
paired close-up resources from `battle-scenes.json`.

```powershell
python -B -X utf8 -m sf2tool.remake_battle34_content `
  --upstream $upstream --library $preparedRetailLibrary --canonical $canonicalMapImport `
  --encounter $battle34EncounterDirectory --battle-scenes $battle34Scene `
  --controlled-start $battle34ControlledStart --output $newIgnoredBattlefieldDirectory
$env:SF2_PRIVATE_BATTLEFIELD_CONTENT = Join-Path $newIgnoredBattlefieldDirectory 'battlefield.json'
```

After a locked Debug build, the filtered `Battle34ContentTests.ActualBattle34` nodes passed
with the retained inputs and this sidecar. The new node exercises the real reader and
session start, including the original 32×32 crop, controlled Bowie and 17 enemy deployments.
The existing scene-only and encounter-only nodes passed. The shared geometry extraction
also passed `SceneReplacementWaitsForEveryPhysicalSpriteAndCameraAndGestureUseTheNewAlias`.

**Confirmed:** the protected Windows Godot 4.7.2 Mono run on the updated Debug adapter
matched held PID 16328 and `hello` MVID `692a5c65-101d-41b1-9104-b7e5d5d434c6`.
It reused the already imported project described above with this slice's Debug assemblies.
With the original eight inputs plus the sidecar, the native `observe terrain` reply showed
the Map55 crop at (0,0), the 70-block visual, a populated background draw pass and visible
walking textures for Bowie and the enemies. It used English, Original graphics and Dummy
audio.

From (28,29), move to (28,23) and Stay, then move to (25,20) and Stay, settling each step
against the published movement range. The movement inputs were Up six, then Up three
and Left three in the second round. In round 2, Bow Master (`enemy-5`) attacked Bowie.
`observe scene` reported visible `physical-first` with control suspended, Bowie's
`equipment/ally0-palette0/frame0` and Short Sword `equipment/weapon57/frame1`, enemy
`enemy31-palette2/frame0`, and textured `background23` and `ground23`. Confirm consumed
the observed ActionMessage and ResultMessage tokens 349 and 381. The scene passed through
End, then the same session published the board and `hasBattleControl: true` at revision
141, round 3. Bowie had 79 HP at (25,20). The next ordinary Confirm opened ActionChoice
at revision 142. The run stopped at that boundary after about 12.5 seconds. Forced cleanup
recorded root exit 1 with zero Job members remaining and empty stderr.

**Unknown:** broader native action coverage, pixel and audio fidelity, held input and
physical focus behavior, natural Quit, before/after sequences, chapter exploration,
victory, predecessor inheritance, cold continuation and formal selection.

### Nazca approach and first Battle34 entry

The private `remake_battle34_content --approach` mode mounts Map75, Map55 and the
already-admitted Battle34 encounter and scenes on the accepted Moun candidate. It
changes only the west-edge disclosure among the inherited Map74 events. Other Map74
events and ordered battle routes retain their predecessor definitions. The Map75
eastern scroll returns to Map74 using the current population and Y coordinate.
The two remaining unadmitted Map75 exits give a reversible disclosure at their
original triggers. Map55 retains the source guards on the later boarding and
post-voyage calls. The victory extension below consumes this approach candidate.

The two map layouts, areas and blocksets agree with the registered canonical and
prepared inputs. Map55 also binds the prepared 16-color palette and the five-slot
indexed scene atlas from prepared tileset 20, with empty slots kept zero. This
preserves index identity for the source tint and flicker. The before scene uses the
prepared Cameela and Geshp walking sprites and portraits, and the inherited battle
theme command 34 at TimerB 189. The paired Chinese catalog adds reached before
dialogue and newly needed enemy names, preserving inherited rows. The independent
close-up and battlefield preparation modes remain available.

**Confirmed** through the actual private opening/world reader and GameSession in
`Battle34ContentTests`:

- From Map74 (1,25), ordinary West reached Map75 (62,25). East returned to Map74
  (1,25). Both transfers kept the population, including followers, and the next
  ordinary East reached (2,25).
- From Map75 (48,16) with F434 set and F484/F534 clear, ordinary West entered the
  Map55 Battle34 route. The first before scene reached texts 2895–2910 in order
  through their normal waits. The actual catalog resolver returned `zh-CN` with no
  fallback on each line, including dynamic leader references. The managed scene
  consumed the Cameela/Geshp portraits, battle theme cue, tint and flicker. F484
  stayed clear through the last dialogue and was set at battle handoff. F434 stayed
  set and F534 stayed clear. Bowie and Peter deployed in the 32×32 encounter with
  17 living enemies. Frayja and Gyan stayed in reserve. Zynk remained a follower
  with party membership and formation flags clear. Ordinary Confirm, Stay and
  Confirm committed a turn.

To reproduce, use the selected local Python environment and run
`python -m sf2tool.remake_battle34_content --approach <battle-scenes> --upstream <pinned-source> --library <prepared-library> --encounter <admitted-transport> --canonical <registered-map-import> --base <Moun-candidate> --catalog <paired-Moun-catalog> --corpus <registered-text-authority> --names <registered-name-authority> --output <fresh-local-candidate>`.
Use its world and paired catalog plus the unchanged opening-role inputs for the
`Battle34ContentTests.Nazca` engine filter. The bounded producer wrote one local
candidate of 449,316,445 bytes, a net addition of 7,397,925 bytes, including the
unchanged prepared Battle34 scene. Its initial world write was 103,262,461 bytes
and the catalog 280,463 bytes. Locked restore first rejected the local source
mapping and passed with an isolated configuration for the same exact packages.
The first before test attempted the tint acknowledgement before the logical wait
completed. It passed on a targeted rerun after using the real completion boundary.

**Unknown** here are natural preceding travel, the other three Map55 entrances
through actual input, already-seen and already-completed battle entry, native
before presentation and audio delivery, natural Battle34 victory, boarding,
voyage, Dojo, Roft, and save continuity. Formal selection is unchanged.

### Battle34 victory, Sky Orb and Map55 return

**Confirmed** with the paired private candidate, `PrivateExplorationReader` and the
managed session. With F434, F484 and F76 held, ordinary Map75 movement admitted
Battle34. At battle input, the existing `DebugWinBattle` command supplied the
controlled victory to `BattleOutcome.Begin`. The route captured the first active
member's position and facing before the scene moved Bowie.

- The source after program played Cameela, Geshp and Zynk through texts 2911–2933.
  All 23 reached waits resolved from the paired Chinese catalog, including their
  name operands. Managed presentation selected the Cameela/Geshp portraits,
  Object3, Caravan and the Orb, the indexed Map55 tint and flicker, and the death
  action's sound command 116 at TimerB 189.
- After showing entity 131 at (7,10), the scene hid it and called
  `ReceiveMandatoryItem(113)`. At the receipt wait Bowie had one Sky Orb in his
  pack. The item name resolved from the catalog. F434 was still held, F534 was
  clear, and the stored return position differed from the scene actor's position.
- One acknowledgement resumed the source follow commands and return program.
  The wrapper cleared F434 and set F534. The fresh Map55 entry set its own F80.
  Membership, other inventory words, F76, F484 and F999 retained their values.
  The rebuilt field restored the base palette, released the scene palette and
  placed the visible player at the saved position and facing. Ordinary West moved
  one tile. A separate completed-entry variant with F534 held returned without
  awarding a missing Orb.

From the configured checkout, run
`python -m sf2tool.remake_battle34_content --outcome <approach-candidate> --upstream <pinned-source> --canonical <registered-map-import> --library <prepared-library> --corpus <registered-text-authority> --names <registered-name-authority> --output <fresh-local-candidate>`.
Select its world, paired catalog, opening inputs and main scene for the locked
Release engine test filter `FullyQualifiedName~Battle34ContentTests.NazcaVictory`.
The producer attaches seven source programs to Map55's existing battle route and
binds the prepared item icon pair in the field and retained battle scenes. The
candidate is 449,504,793 bytes, including a 103,294,039-byte world and
282,603-byte catalog. Net growth over the approach is 188,348 bytes.

The first run returned `overlay-unavailable` on the catalog. The static item
table held 113, but the private item selector and field preparation omitted
mandatory receipts from their pickup dependencies. The completed-entry
variant passed in that run. After binding the instruction in both selectors,
the first-victory test reached Map55 and exposed an incorrect expected flag
set. The source Map55 entry sets F80. The targeted rerun passed with that
entry effect included. Natural battle victory, native rendering and audio,
and save continuity remain **Unknown**. The boarding extension below consumes
this victory candidate.

### Battle34 paid retreat

The [source return rules](../../../docs/research/chapters/moun-nazca-grans/battle34-outcomes-and-sky-orb-handoff.md#defeat-egress-and-angel-wing-returns)
charge EGRESS or Angel Wing before the shared return. With F534 clear, F434 stays
set. The current church determines the landing. Moun (20,8) Up is the route fallback.

The [outcome producer](../../../src/sf2tool/remake_battle34_content.py) enables
`paidRetreat` on the Map55 battle route. The [reviewed world](campaign-ending-publication.md#resolved-content)
omits that field. The [reader](../../src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs)
defaults it to true only for private Battle34 on Map55, before binding either action.
Explicit values take precedence. Battle01 retains its separate restriction.
Battle saves resolve the same map and route ordinal on restore. Both crossings
retain their existing campaign and Mod identities.

**Confirmed** with the reviewed HD selection and [managed cases](../../tests/Sf2.Remake.Engine.Tests/Battle34ContentTests.cs)
`NazcaEgressReturnsToMounAndAllowsRetry` and `NazcaWingHonorsTheRecordedChurchAndAllowsRetry`.
Enter from Map75 (48,16) West with F484 set. Cancel preserves both resources.
Seven MP and an empty slot are rejected. Confirm charges eight MP or removes
the selected Wing once, even on repeated input. Field recovery restores MP.
The default crossing returned to Moun and continuous voyage @4 to the recorded
Pacalon church (41,10) Up. Both kept gold, F434 and F484, left F534 clear,
restored a field save and accepted South. A controlled restart at the entrance
with the restored party and flags admitted Battle34 and accepted Stay.

A separate default-crossing check captured a v9 battle record at Bowie's turn
with the reader from `7c6bca38` and both choices disabled. The corrected reader
restored the unchanged record twice. Each choice returned to Moun and a v8
field record reopened for the next step. These checks cover controlled engine
sessions. Natural travel back from church and native presentation remain **Unknown**.

### First Nazca ship visit and ordinary return

**Confirmed** in the managed opening/world reader and GameSession from a controlled
Map55 field start with F534 held, F999 clear and the Sky Orb in Bowie's pack.
Ordinary movement reached (7,7) and invoked the source zone handler. Bowie, Peter,
FOLLOWER_B (Astral under F70) and the F76 Zynk follower ran their boarding actions
in sequence. The three followers first completed the full-size refresh in
`eas_Init`. Each actor refreshed at sizes 22, 20, 18, 16, 14 and 12. A reduced
size was visible in the managed state during travel. Each blank-sprite refresh
occurred at (7,7) with motion stopped and the warp still pending issuance.

- After the final wait, the session rebuilt Map37 at (29,8) facing Left, selected
  its first setup and shrine music, and accepted field input on the exit tile.
  The player and 31 declared crew/NPC slots had no ordinary followers. Peter
  occupied his fixed position. Unjoined Sarah remained at (63,63) with her alias
  and idle action. Astral and Caravan retained aliases 128/129 to slots 30/31.
  The F836 initializer placed living Zynk at (8,10) facing Right. His joined
  and active flags stayed clear. F76 selects his earlier boarding actions.
- In the same visit the player walked down the entrance stair to (17,11).
  Ordinary Talk selected Peter. His active-member quote 3530 resolved through
  the paired Chinese catalog and acknowledgement returned control.
- Walking back up the stair and onto (29,8) rebuilt Map55 at (7,7) facing Up.
  One ordinary South step reached (7,8). The carried actors, inventory words,
  Sky Orb 113 and story flags survived the round trip.

Run `python -m sf2tool.remake_battle34_content --boarding <victory-candidate> --upstream <pinned-source> --canonical <registered-map-import> --library <prepared-library> --corpus <registered-text-authority> --names <registered-name-authority> --output <fresh-local-candidate>`.
Select its world, catalog, opening inputs and main scene for the locked Release
engine filter `FullyQualifiedName~Battle34ContentTests.NazcaBoarding`.
The producer replaces the guarded `cs_5E27C` frontier and binds the source
boarding, exit, first initializer and Talk programs, the prepared ship atlas,
area and blocks, and four additional catalog rows (3756–3759). The inherited
catalog supplied the member names and other reached lines. The candidate totals 449,610,691
bytes, including a 103,399,664-byte world and a 282,876-byte catalog. Net growth
over the victory candidate is 105,898 bytes.

**Planned** chapter content includes ship chest Search, the crash scenes, the F999 setup, the later Map55 calls
(`cs_5E320` and `cs_5E346`), and Dojo. **Unknown** for this visit are the
remaining crew/state variants in actual play, native presentation, natural
campaign inheritance and save continuity.

### Prepared Nazca ship for voyage content

**Confirmed.** The first-boarding candidate can supply the ship's hull and shadow to a
sprite 253 scene declaration. The prepared library at `bae351a75fe36d1675877ef6af36e4b0ba6cc317`
provides `walking/index.json` under `runtime/retail-v1`. Its `records.special` entry for
`data/graphics/specialsprites/nazcaship.bin` selects `nazcaship.4bpp` (5,184 bytes)
and the 16 big-endian base palette words. The cockpit script's palette targets belong to
the scene instructions.

At the pinned SF2DISASM commit above, `specialSprite_Exploration` in
`code/common/tech/graphics/specialsprites.asm` loads the tile data at VRAM $A3C0.
In the adjacent `specialspritesanims.asm`, record *i* of `SpecialSpriteData_NazcaShip`
(zero-based) starts at tile $51E + 9×*i*. Size $A selects three columns of three tiles
each, numbered down the column. The two groups of nine occupy separate 216×24 pixel
rows of an indexed atlas. Each record keeps its source rectangle, including the two
right-column parts per group with the same destination. `VInt_UpdateSprites` in
`code/common/scripting/entity/entityscriptengine_1.asm` uses (+128,+112) for the ordinary
sprite origin. Relative to the same origin in `DrawShip`, each part therefore uses
the table's (X−128,Y−112) in source pixels, before layer, camera and display scale.

From the configured worktree, set `$boardingCandidate` to the
[first-visit candidate](#first-nazca-ship-visit-and-ordinary-return), `$upstream` to the
pinned SF2DISASM checkout and `$output` to a fresh candidate directory under `local/`.

```powershell
$library = Join-Path $env:SF2_PRODUCT_ASSET_ROOT 'runtime/retail-v1'
python -m sf2tool.remake_battle34_content --ship-resource $boardingCandidate `
    --upstream $upstream --library $library --output $output
```

Direct comparison against the boarding input found a single new sprite in the world
document. Its existing provenance already covered all three source files. All 209 other
files matched byte for byte, including the paired catalog. The candidate totals
449,625,841 bytes. Its 103,414,814-byte world grew by 15,150 bytes. To check the atlas,
read each part's rectangle at `sourceX,sourceY` and compare each 8×8 cell (column *c*,
row *r*) with `decode_md_4bpp_tile` on prepared tile
`(recordTile - 0x51E) + 3*c + r`. All 162 tiles (10,368 indices), the 18 source
positions and the 16 base words matched.

Select the output's `world.json`, `opening-inputs` and `main-scenes.json` for the locked
Release engine filter `FullyQualifiedName~NazcaPreparedShipTests`. The test adds one
controlled scene caller in memory to the field content admitted by `OpeningNewGameReader`.
GameSession acknowledged the declared ship in slot 47. At layer 24, the hull shifted up
and the shadow left. The shadow was visible only on odd service parity. Transparent
slot 0 and opaque shadow slot 8 shared a black base word and responded independently to
the controlled palette change. A scene load of Map75 retained the ship and live bank.
Ordinary Map55 rebuild released both, then a South step moved the player from (7,7) to
(7,8). The cockpit candidate below consumes this resource in the two source exteriors.

### Sky Orb cockpit use and Map59 handoff

**Confirmed.** From a local Map37 field start at (8,11) Left, Bowie's ordinary
`FieldUseItem` dispatches the source callback for his held Sky Orb (113). With F836
clear, 3373 and Astral's portrait line 3374 resolve through the paired Chinese catalog.
Both windows close, the caller returns, and an East step reaches (9,11) with the same
carried party and flags. Use from (9,11) has no effect. An unowned 113 submitted at the
cockpit fails with `field-stale-item`. The item table retains its F999-clear predicate.

With F836 and F76 held, F999 clear, Peter joined and Zynk still outside the force,
3375 starts `cs_5FB6A`. All eleven lines 3377–3387 resolve through the same catalog.
The camera moves to (11,6), Zynk reaches (16,10), and the quake rises from 1 to 3.
The two rumble requests around CUT_OUT use command 93 with the deck's TimerB $BD in
the production cue selector. The shrine music request selects 40/$C5. These are
managed requests and asset selections. Playback was outside this check.

On the first Map75 exterior, logical 128 selects physical 47, sprite 253 at (45,17).
Its live bank uses the prepared indexed ship. The bank reaches the script target after
32 services and the ship reaches layer 24. On the return to Map37, the rebuilt setup
places Astral at (9,12) and Peter at (10,12). The second exterior sets the ship to
layer 24 and moves it west. Both horizontal scroll registers reach −12 before the
last 120-service wait. The source warp and script return enter `WarpOut` with
`Story.Warp` set to Map59 (63,63) Right, rebuild, source placement. The check stops at
`WarpLoad` while Map75 is still displayed. The party and flags match their cockpit
values and the player has no field control. The candidate retains Map59's default
initializer as a native frontier. Its five shootdown scenes, F999 aftermath and Dojo
remain outside the playable boundary.

Map59 has a 64×64 layout and a single area (0,0)–(26,37). At the pinned source,
`code/common/maps/mapload.asm:LoadMap` scans the area records. At the terminator
(`@loc_8`) it reloads the first area's bounds and calls `LoadMapArea` at `@loc_14`.
Its camera clamp preserves the entity's script position. The remake uses this first
area for a script-requested rebuild when the placement lies outside every area.
`MapPosition` enforces the layout bounds. The selected area supplies the roof offset
and logical view while the initializer receives the original player coordinates.

An authored session in `MapTransferPolicyTests` finishes a transfer with (63,63)
outside both areas and observes its first view at (4,21) in map cells. Placing the
player at (26,30) selects the containing second area and a view at (20,21). Each
initializer then positions the player inside its area and an ordinary East step
succeeds. Ordinary start, door and raft admission retain their existing bounds.

From the configured worktree, run
`python -m sf2tool.remake_battle34_content --departure <ship-resource-candidate> --upstream <pinned-source> --canonical <registered-map-import> --library <prepared-library> --corpus <registered-text-authority> --names <registered-name-authority> --output <fresh-local-candidate>`.
Select its `world.json`, `world.zh-CN.json`, `opening-inputs` and `main-scenes.json`
for the locked Release filter `FullyQualifiedName~NazcaDepartureContentTests`.
The candidate has 68 maps, 34 encounters and 14 additional programs. Its only new
native frontier is `ms-map59-initfunction`. The scene retains its final
`queue-warp` and `end-map-script`. The world is 103,498,436 bytes and the catalog
284,146 bytes. All 208 other files match the predecessor. Total size is
449,710,733 bytes, a net increase of 84,892.

The first controlled start requested a black display and failed
`field-display-not-visible` before Use. Starting from the settled visible cockpit
resolved that caller error. The first composition pilot omitted the existing Map60
from the destination set and exposed an extra southern exit frontier. Compiling
against the mounted maps preserves that source exit.

On `aebe70abbd847b72ffb3a6ca0826be4471185f2f`, two cockpit tests passed and
`CockpitDepartureFliesBothExteriorsAndHandsOffTheOriginalMap59Warp` failed.
The transfer preview rejected (63,63) with `map-entry-position`, leaving only
`Story.ScriptWarp` on Map75. The placement correction passed this same test with
the same private candidate and its original WarpOut/WarpLoad assertions. The locked
Release filter also passed `MapTransferPolicyTests`, `RaftTravelTests`,
`OrdinaryWarpPublishesOriginOnlyAfterItsDestinationIsAdmitted` and
`ScriptedPlacementCanLandOnBlockedLayoutButOrdinaryEntryAndAreaBoundsStayStrict`
(26 cases including the private departure).

### Cockpit prompt localization (#2806)

**Confirmed, static.** Map37's `map37-entityevent24` sets its cursor to `world.text/3376`
and then shows text from that cursor. Boarding admission selected explicit `show-text` IDs and
random cursor ranges. The Galam predecessor has the Sky Orb name `name.item/113`, the installation feedback 3375
and the first departure line 3377. The selected catalog also includes 3376 from the registered
`source.jsonl`. [Catalog correction](localization-design.md#campaign-catalog-omissions-2802-2806) ·
[Selected pair](campaign-ending-publication.md)

**Confirmed, native Debug host.** With zh-CN selected, start at (8,11) Up on Map37
with F76 and F836 set, F999 clear, Peter joined and Zynk outside the force. Ordinary
Talk with entity 26 shows 3376 in English with `missing-translation` on the baseline.
On the candidate it shows 3376 in zh-CN with no fallback. Confirm finishes Talk and
restores field input.

To acquire the Orb through the real receipt, start on Map55 at (7,8) facing Up, with
F0/6/7, F32/38/39, F65/67/70/76, F434/484 and F836 held. Use the existing debug
auto-victory setting once before the Battle34 outcome. Acknowledge the outcome and the
mandatory receipt for item 113. The field returns at (28,29) with F534 set, F434 clear
and the Orb in Bowie's third slot. Walk North to y7, West to (7,7) to board, then West
from (29,8) on the deck to (8,11) Left. Up faces Zynk without leaving the square. After
Talk, Right then Left restores the cockpit pose.

Choose the Orb through field Item → Bowie → Use and confirm. The menu and feedback
resolve the registered name `天空宝珠`. The native dialogue shows 3375 under the item
callback, then 3377 from `cs-5fb6a`, then 3378 after Confirm. All three are zh-CN with
no fallback. In a second visit, switch to English through the ordinary Settings menu
after boarding and repeat Talk and Use. The item menu displays `Sky Orb`, and the
same IDs 3376, 3375, 3377 and 3378 appear in English with no fallback. Confirm at
3378 is the next reading action at the acceptance boundary. The Chinese launch reached
its deadline during a subsequent attempt to reach normal Quit after the target observations.
The English launch stops at 3378. Both Jobs verified zero active processes after cleanup.

### Map59 first visit through the Prism firing handoff

**Confirmed.** The private reader and GameSession consumed the F999-clear branch of
`ms_map59_InitFunction` from the pinned Map59 `mapsetups/s6_initfunction.asm`.
The controlled Map75 entry jumps to the mounted cockpit program's final source warp
and script return. WarpLoad carries (63,63) Right with source placement. The candidate
uses the existing Map59 on-load route. F67, F70 and F76 supply the Peter, Astral and
Zynk follower selectors. The party carries the Orb and Zynk has yet to join.

| Source scene | Managed observations |
| --- | --- |
| `cs_5EB44` | On Map59, music 10/$C1 precedes the six-service-period half fade. The terrain bank is bound and the final actor color offset is −2. Zeon at (13,4) has the transparency flag, sprite 251, portrait 46 and speech selector 117. Geshp uses portrait 45. The mosaic-out and mosaic-in requests target Geshp and Odd Eye respectively. Odd Eye reaches (13,8) and uses portrait 41. All lines 3699–3722 resolve in the paired catalog. |
| `cs_5EBFC` | On Map53, music 34/$BD accompanies the Executioner and the Prism position. At 3723 the flower is moving east at speed 4 toward (12,16). By 3728 it occupies that tile. Geshp appears by mosaic, walks to (17,14) and becomes the camera target. All six lines 3723–3728 resolve. |
| `cs_5ED06` | The scene alternates Map73 → Map53 → Map73. The two ship views each use 40/$C5, ship 253 at (5,5) in physical slot 47, layer 24 and horizontal plane-B autoscroll −16. The first palette request uses the existing indexed resource, starts with its copy colors and reaches the target after 32 services. The intervening Prism view uses 34/$BD with a fresh deployment. All eight lines 3729–3736 resolve. |

In the opening-only candidate, after line 3736 and the final wait, ordinary advance returns from the third scene and
reports `UnsupportedCapability / program-opcode` at
`map59/mapsetups/s6_initfunction.asm:cs_5EDB8:cs_5EDB8`. At this boundary the player
has no field input, EgressMap is still Map31 and F999/436/440/442/443 are clear.
The initializer retains the fourth and fifth calls followed by the original flag
and Map45 egress writes. Both `cs_5EDB8` and `cs_5EF60` have named native frontiers.
The F999/F443 return visit retains the C1 `nazca-future-zeon-entry` frontier for
`cs_5EB26`. The volley extension below consumes the fourth call.
**Unknown** for this prefix are natural campaign inheritance, native rendering and audio playback.

The later [native dialogue observation](../evidence/nazca-dialogue-reflow.md)
covers the first Map59 council and the opening Prism commands in English and Simplified Chinese.
It distinguishes the field label's reflow from the retained terminal break at 3705.

From the configured worktree, run
`python -m sf2tool.remake_battle34_content --shootdown-opening <departure-candidate> --upstream <pinned-source> --canonical <registered-map-import> --library <prepared-library> --corpus <registered-text-authority> --names <registered-name-authority> --output <fresh-local-candidate>`.
Use this output as the input to the volley extension. The current locked Release filter
`FullyQualifiedName~NazcaShootdownContentTests` consumes the extended world and paired catalog.

The candidate totals 450,004,736 bytes across 70 maps and 34 encounters, up 294,003
bytes over departure. The world is 103,789,180 bytes and the catalog is 287,405 bytes.
The 208 other files compare byte for byte. The world adds 12 programs and replaces
the one Map59 initializer frontier. Map53 uses its prepared atlas, layout and blocks.
Map45 supplies the statically required egress target with its source map and existing
compiler setup/input frontiers. Its services and approach remain unadmitted.
The sole addition to earlier map visuals is Map59's indexed terrain for the half fade.
All 40,960 indices and 16 palette words match the registered map inputs. Map73 uses
its existing exploration definition. No extra audio or names were required.

The new walking and special bindings are 92, 157, 160 and 251, with portraits 41
and 46. For 251, use the prepared walking family's `zeon.4bpp` and palette words.
At the upstream pin, `specialspritesanims.asm` supplies the four 3×3 pieces of
each frame in order `table_2786C`, `table_2784C`. All 4,608 RGBA pixels in the
two frames matched the prepared tile nibbles and palette, with slot zero transparent.
All three directions use that sheet. `table_MapspriteDialogueProperties` supplies
Zeon's portrait and speech selector.

The private test first failed reader admission at `missing-map / program.egressMap`
because the dormant tail references Map45. The real target and its map visual resolve
that reference. A nonzero controlled entry instruction then failed start admission.
A one-instruction caller now enters at zero and jumps to the real source warp.
The first half fade exposed `scene-palette-resource / map.scenePalette` on Map59,
resolved by binding its prepared terrain indices. The first deployment assertion
expected the flower to have completed its asynchronous movement at 3723. Checking
its in-flight destination there and its settled tile at 3728 passed on the same
candidate. The focused run reached only the declared fourth-scene frontier.

### Prism volley and fifth-scene handoff

**Confirmed:** From the cockpit's final source warp, the private reader and GameSession
run the first three scenes, then enter `cs_5EDB8` on Map53 with music 5/$CC. The
`ce_5F28E` actors include eight EFFECT5 beams (sprite 186, entities 133–140).
Geshp delivers lines 3737 and 3738 at (16,18) and (17,18). Both resolve through the
paired zh-CN catalog with portrait 45 and without fallback. Each of five rounds requests
116 followed by 111. The production audio selector resolves each live command against
the current music TimerB. Each primary beam starts at its source position and requests
the eight-tick white pulse. The fifth round reuses 139/140. While waiting for 140 the
session observes it moving up-right from (13,15) toward (23,5). At release it is idle
and stationary at (23,5). The control read then records the initializer entering
`cs_5EF60`, which returns `UnsupportedCapability / program-opcode` at its named native
frontier. Field input stays locked, EgressMap remains Map31 and F999/436/440/442/443 are clear.

**Confirmed:** The final candidate is 450,135,819 bytes across 211 files (+131,083 bytes).
Direct comparison with the opening candidate found one changed program in its original
slot, one prepared walking binding, one extra audio binding and two new catalog lines.
All five initializer calls, their tail, other programs, maps, prior media, encounters and
catalog names compare equal. The world is 103,817,312 bytes, the catalog is 287,540 bytes,
and 208 other predecessor files are byte-identical. The only new file is the 102,816-byte
116/$CC WAV.

#### Retail audio observations

The registered US ROM and pinned BizHawk 2.11.1/Genplus-gx supplied both 1,400-frame
captures under exclusive installation ownership. `music_header(rom, 5)[3]` is $CC.
The driver consumed each command, reached all-inactive and completed its 60-frame tail.
Both exports returned zero, passed the PCM onset/quiet-tail checks and retained their
source WAV, crop receipt and driver boundaries. The installation inventory matched after
each run. PCM is 44,100 Hz stereo signed 16-bit. Interval ends below are exclusive.

| Command at TimerB $CC | Dispatch frame | All-inactive frame | Tail frame | PCM interval | Frames used |
| --- | ---: | ---: | ---: | --- | ---: |
| 111 Prism firing | 243 | 297 | 357 | [179621, 221372) | 41,751 |
| 116 battlefield death | 243 | 279 | 339 | [179509, 205202) | 25,693 |

The first composition failed with `conflicting audio binding 111`. A WAV filename search
had missed the predecessor's inline 111/$CC recording. Direct comparison with the new
capture matched every PCM byte. The producer retains that recording and its existing
default binding, checks the capture when supplied, and mounts 116/$CC through the existing
prepared-audio owner. The other TimerB variants of 116 retain their exact previous rows.

#### Private reproduction

Load the worktree's private-input configuration in the launching shell. Verify the ROM with
`python -m sf2tool rom verify` and follow the [serial BizHawk launch procedure](../../../docs/operations/local-private-inputs.md#bizhawk-direct-launch-state).
Reuse the reviewed prepared directories when available. To reproduce a missing recording,
use the existing capture in a configured project Python process with a fresh output path
under an existing worktree-local task directory. Supply the selected command, source symbol
and output directory as the three arguments to this snippet.

```python
import os
import sys
from pathlib import Path
from sf2tool.remake_retail_audio import capture, music_header

command, symbol, destination = sys.argv[1:]
rom_path = Path(os.environ["SF2_SHARED_INPUT_ROOT"]) / "roms/sf2-us.bin"
rom = rom_path.read_bytes()
timer = music_header(rom, 5)[3]
assert timer == 0xCC
capture(rom_path, rom, Path(destination).resolve(), int(command), f"{symbol}_TIMER_{timer:02X}", context=5)
```

Use `116 SFX_BATTLEFIELD_DEATH` for the missing death variant. The optional independent
firing comparison uses `111 SFX_PRISM_LASER_CUTSCENE_FIRING`. Each capture owns a fresh
worktree-local `retail-audio-<command>-*` scratch directory until review.

```powershell
python -m sf2tool.remake_battle34_content --prism-volley $openingCandidate `
    --upstream $pinnedSource --canonical $canonicalMapImport --library $preparedLibrary `
    --corpus $sourceCorpus --names $nameAuthority --death-audio $prepared116 `
    --firing-audio $prepared111 --output $freshVolleyCandidate
```

The firing argument can be omitted when reusing the opening candidate's verified inline
recording. Select the final world, catalog, main scene and six opening inputs for
`FullyQualifiedName~NazcaShootdownContentTests` in the locked Release engine test project.
The initial offline restore rejected the unmapped package source (NU1100). A task-local
NuGet configuration selecting the 15 original offline packages resolved it. The test passed
with one executed case and zero skips.

### Ship crash and return to the alternate Map37 setup

**Confirmed:** The private reader and GameSession run from the cockpit warp through
all five calls of `ms_map59_InitFunction`. In `cs_5EF60` the crew loads on Map37.
Astral shivers at (9,12), Peter stands at (10,12) and Zynk at (10,11). All 17 lines
3739–3755 select paired zh-CN text with the source speaker and resolved names. On
3750 Zynk speaks while Astral's portrait remains open from the preceding continued line.
The seven impacts request 116/$CC, full white pulses and the following quake waits.
Peter's movement and jump, Astral's advance and shiver, and the cabin scroll from
−8 to −24 run before the exterior cut.

On Map75 sprite 253 moves from (25,19) toward (13,19) under the tracked camera at
layer 24. After the 150-tick wait and SoundFade, the layer decreases to zero and
the lightning request resolves to 118/$CC under music 5. The session flashes white,
finishes the ship action and copies all 20 layout words from (56,59) to (12,17).
Two 120-tick waits bracket `csub_5F14C`. At the end of the second wait the 16 live
colors equal the pinned `palette_NazcaShip`.

The executed instruction locations show the fifth scene posting the original warp and
returning to its caller, then F999, EgressMap 45 and flags 436/440/442/443 being set in
source order. Before that return the flags are clear and EgressMap is 31. The load wait
still shows Map75. Servicing it publishes the Map37 transfer with the leader at (8,12)
Down and Astral at the alternate setup's (16,12). The crash-only candidate stops at instruction zero
of `ms_map37_flag999_InitFunction` with `UnsupportedCapability / program-opcode`
and field input locked. Party actors and carried Orb match the controlled entry.
The alternate declaration supplies its own entity list and population. Its initializer
and input both point to the named frontier. The ordinary setup remains available for the
earlier cabin scene. The post-crash candidate below extends this input.

The retained volley candidate already supplies every sprite, portrait and the 116/$CC
recording. Its 118 rows select $C2 and $BD. One 1,400-frame capture of command 118
under music 5 used the registered US ROM and the serial BizHawk procedure above.
Dispatch occurred at frame 243, all-inactive at 389, tail and PASS at 449. Native exit
was zero and the installation inventory matched. The reviewed stereo PCM interval
[179509, 289305) produced 109,796 frames and a 439,228-byte WAV.

Direct comparison with the volley candidate found 209 byte-identical files. The
world replaces the fifth frontier, adds its five helpers and the alternate initializer
frontier, binds the F999 population, appends one audio row and records the alternate
entity source. The catalog adds only lines 3739–3755. The lightning WAV is the only
new file. Total size is 450,627,011 bytes in 212 files, up 491,192 bytes.

For private reproduction, select the volley candidate and its pinned inputs. Reuse the
reviewed lightning directory. If missing, use the capture snippet above with
`118 SFX_INTRO_LIGHTNING` and a fresh private output directory.

```powershell
python -m sf2tool.remake_battle34_content --crash $volleyCandidate `
    --upstream $pinnedSource --canonical $canonicalMapImport --library $preparedLibrary `
    --corpus $sourceCorpus --names $nameAuthority --lightning-audio $prepared118 --output $freshCrashCandidate
```

Use the resulting world, zh-CN catalog, main scene and six opening inputs with
`dotnet test tests/Sf2.Remake.Engine.Tests --no-restore -c Release --filter FullyQualifiedName~NazcaShootdownContentTests`
from the configured remake directory after locked restore. The focused Release run
passed one case with zero skips. An initial compilation exposed incompatible numeric
tuple types in the flash assertion. A portrait check expected Zynk's portrait on
3750, and a palette check expected the prepared sprite's initial colors after the
crash. The source selects the continued window and the named crash palette respectively.
A jump check that compared sub-tile motion against a moving tile coordinate missed
the jump. Sampling from Peter's pre-jump Y observes the motion. The initial candidate
hit `map-setup / ms-map37-flag999` during warp validation on Map75. The source-backed
alternate population and explicit initializer frontier allow the transfer itself to run.

**Unknown:** Native rendering and audible playback, natural campaign continuity, the later
Zeon branch and Map45 services.

### Post-crash ship and Nazca overworld return

**Confirmed:** The private crash extension completes the F999 Map37 initializer. The five-scene
session enters at (8,12) Down, initializes the crew and runs `cs_5FABC`. The scene retains
the working map during its reload at (6,6). Peter speaks 3359–3363 through the paired zh-CN
catalog. F256 stays clear through his last line. On return, Peter is at (10,12) Left,
Bowie is at (8,12) Up, and an ordinary east step reaches (9,12). The crew and carried Orb
match the controlled departure. [Original post-crash behavior](../../../docs/research/chapters/moun-nazca-grans/post-crash-ship-and-nazca-overworld-return.md)

The script requests `MUSIC_STOP` as ordinary music 32/C8. Its ten source channels terminate
immediately. The remake supplies one zero stereo frame in the existing PCM schema and leaves
logical duration unspecified. The reader admits the resource, and the session selects it
and continues through the fade and dialogue. This representation records no original audio
or hardware duration. [Music command inventory](../content/music-command-inventory.md#silent-slots-and-the-modern-encounter-cue)

The alternate Talk table continues at `byte_5F9D6` after its first entry. The candidate
binds the continuation against the canonical records, with the source callbacks for Zynk,
Astral, Caravan, Peter and the shared four-line random default. Ordinary Talk with Astral
plays 3365–3369, moves actor 128 toward (18,10), then hides the physical actor and removes
its alias. F257 is clear during the last movement and set on return. Peter's next Talk
selects 3370. The two interactions preserve party actors and the Orb.

A separate post-victory start holds F256/F534/F999 with F257/F434 clear. A normal east
step from the entrance stair (28,9) reaches (29,8) and posts Map55 (7,7) Up. The original
Map55 initializer calls `cs_5E320` and `cs_5E346`. On Map75 the ce_5E33E player starts
at (12,19) Down. The source overworld population recreates Caravan, Peter, Astral
(FOLLOWER_B) and Zynk when F65/67/70/76 are held. The scene requests Main Theme,
and Astral speaks 3371–3372 in zh-CN. Bowie ends at (10,19) Right and can walk west
to (9,19). Fresh entry clears F256. The late flags, party actors, Orb and EgressMap 45
survive. The exit uses the existing battle admission and shared ship item/zone bindings.

**Confirmed:** The first overworld scene-load comparison found base word 22 at (13,17)
where the source block at (57,59) contains 162. Both 4×5 copies were already in the map.
Ordinary positive scene loads now obtain the layout from `FieldLayout.Load`, which applies
held-flag copies and restores opened chests. The actual return matches all 40 destination
words after control resumes. Battle loads still apply their region copy after overlays.
Negative reloads retain the working layout. [Map transfer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs)

To reproduce from the crash candidate and the pinned inputs above, run:

```powershell
python -m sf2tool.remake_battle34_content --post-crash $crashCandidate `
    --upstream $pinnedSource --canonical $canonicalMapImport --library $preparedLibrary `
    --corpus $sourceCorpus --names $nameAuthority --output $freshPostCrashCandidate
```

Select its `world.json`, `world.zh-CN.json`, `main-scenes.json` and six `opening-inputs`
under the same private test environment used for the crash. From `remake/` after locked
restore, run the following managed checks:

```powershell
dotnet test tests/Sf2.Remake.Engine.Tests --no-restore -c Release `
    --filter 'FullyQualifiedName~NazcaShootdownContentTests|FullyQualifiedName~NazcaPostCrashContentTests'
```

The candidate is 450,645,164 bytes in 212 files, up 18,153 bytes. Direct comparison found
210 byte-identical files. The world and catalog carry the changes, including 14 new text
rows. The existing catalog covers 3756–3759 and the required names.
The focused runs preserve an initial nullable test compilation error, a rejected fixture
on blocked (28,8) and a first return with the three indoor followers. The five-scene
arrival and Astral interaction passed. After the corrected stair start and Map75
population binding exposed the layout mismatch, the same return test passed with the
consumer fix. Twelve existing roof, battle-scene area/crop and negative-reload cases
passed alongside it, with zero skips.

**Unknown:** Natural campaign travel, native display/audio, hardware timing and ship chest
behavior on this visit. The successor below owns Dojo services, Sheela and the refuge save.

### Dojo refuge and Sheela recruitment

**Confirmed:** The managed session walks west from Map75 (3,27) onto the (2,27) entrance.
Map45 loads at (13,43) Up with Peter, Astral, Zynk, Sheela and the eight residents.
The three exterior rows at Y44, X4 and X27 target Map75 (2,27) Down.
The south exit and the western exit near the training pool both return control, and an east
step on Map75 reaches (3,27). Inside the Dojo a normal stair step from (21,24) reaches
(22,23) and transfers to (15,52) Left. Stepping away and back returns to (22,23) Left.
Both transfers retain the working layout, slot identities and a live temporary flag.
The separate Map75 west-edge disclosure towards Roft remains in place.
[Original Dojo source and tables](../../../docs/research/chapters/moun-nazca-grans/dojo-exploration-and-sheela-recruitment.md)

Ordinary Talk with resident 129 reaches 2079 and returns input. Both training residents
move under their mounted local programs. Search grants Mithril (123) at (26,42),
Vigor Ball (122) at (5,19) and Brave Apple (15) at (22,26). The selected recipient carries
the item and F189, F186 or F187 is set respectively. Searching the well at (21,33)
delivers 428 and 4170. Each search accepts acknowledgement and returns field input.

Talking to priest 131 from (12,25) Up delivers 2081 and 2082 before the Church menu.
Accepting Record and publishing its bytes changes the previous Map31 refuge to Map45 and
sets F399. The production codec reads those same bytes into a new session at (12,25) Up.
Both training residents rebind their original actions at the saved cursors with their motion
and wait state intact. The player steps south, and both residents continue moving. A separate
controlled walking start on Map75 carries the restored party, flags and refuge. Bowie's
ordinary EGRESS pays the spell cost and returns to the Map45 church anchor with a usable
next step.

The original Record run returned `field-visit-action-pending` even after 180 field ticks
and outstanding sprite acknowledgements. The snapshot consumer now recognizes a resident's
initial timed round trip with two opposite relative moves, equal waits and a stop after each
leg. It restores the existing motion, timer and cursor from the visit record. Capture and
restore use the same action check. The focused rerun passed the Record case together with
four existing snapshot cases for wandering, patrolling, turning, sprite requests and busy
input. [Field visit binding](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldVisitBindings.cs)

With F25 clear, the ordinary north step from (6,18) crosses the Y17 marker and runs
`cs_600CE`. All lines 2083–2124 and the intervening join announcement 446 reach the
managed text window in order. The session resolves the source speakers, continued/single
windows and English and zh-CN spans, including Sheela's name and carried class 20 (MMNK).
Sheela moves in pose 217 and returns to her walking sprite 54. The source installs
`eas_Transparent` without waiting and immediately replaces it with her next movement.
No serviced wait exposed the transparency bit in this run. Whether the original displays a
blink at that seam remains **Unknown**.

Recruitment sets F25 and F57, preserves Sheela's carried actor including HP and inventory,
and attaches her temporarily to Bowie at offset (−24,−24). The same session walks out to
Map75, where fresh population restores Caravan, Peter, Astral and Zynk as ordinary followers.
Reentry moves Sheela off map. A held-F25 start crossing Y17 receives no recruitment message
and can immediately step back.

Run the Dojo extension with the pinned inputs used above and a fresh worktree-local destination.

```powershell
python -m sf2tool.remake_battle34_content --dojo $postCrashCandidate `
    --upstream $pinnedSource --canonical $canonicalMapImport --library $preparedLibrary `
    --corpus $sourceCorpus --names $nameAuthority --output $freshDojoCandidate
```

Select the resulting world, paired catalog, main scenes and six opening inputs as in the
post-crash recipe. After the locked Release build, the private cases run with
`dotnet test tests/Sf2.Remake.Engine.Tests --no-build --no-restore -c Release --filter FullyQualifiedName~DojoContentTests`
from `remake/`. Supply `SF2_REQUIRE_PRIVATE_TESTS=1`.
[Dojo session cases](../../tests/Sf2.Remake.Engine.Tests/DojoContentTests.cs)

A direct comparison found 210 of 212 files byte-identical. The candidate grew by 60,383
bytes to 450,705,547 bytes. The world keeps all 70 map identities, 34 encounters and earlier
refuge bindings. It changes the Dojo setup and one Map75 event. Its 13 newly reached programs
contain 373 instructions. The Map45 setup/input frontier programs from the physical-map
predecessor have no reference from the new visit. Walking resources 184, 185 and 217 are new.
The paired catalog adds 49 rows and reuses the existing ally, class and item names. Both
map areas use the existing theme 33. The prepared portraits, icons, atlas and audio are
inherited.

The first six-case run passed entry/exit, both CURRENT passages and Search. Its resident
Talk assertions looked for an explicit speaker in a raw text window. The Talk caller retains
the selected entity. Its recruitment assertion also expected a visible transparency interval
between consecutive script installations. Correcting these observations exposed the Record
failure above. The six private cases passed across the original and affected reruns.
**Unknown:** Natural end-to-end campaign travel, optional branch coverage, native display,
audio, held input and DPI, plus Roft, Battle35 and public release.

## Resource and observation plan

Phase A only read bounded text/source and canonical metadata, with scratch capped at2 MiB and
each scalar at128 KiB. The one world projection failure is retained above; peak interpreter memory
was not sampled and is **Unknown**. No external output, installed dependency, extracted pixels,
PCM, candidate or production process was created.

Metadata-only measurement of formal Battle31 is197 files /426,516,021 bytes,
world102,490,375 bytes. The accepted Battle32 owner records202 files /434,337,763 bytes,
world102,855,261 bytes and catalog269,899 bytes. The accepted Moun candidate used for
the approach pilot is 441,918,520 bytes with a 103,091,117-byte world.
[Package-storage policy](../content/presentation-assets.md#campaign-package-storage)
requires separate delta, rewrite, publication and temporary-copy accounting.

| Quantity | Inferred implementation planning bound; revise from first necessary pilot |
| --- | --- |
| Chapter net growth | Start with12–30 MiB over accepted Moun, provisional48 MiB ceiling. Covers one34 scene, new/changed map resources, special ship/Zeon assets, programs/catalog and missing sound pairs. It is not a claim that a100 MB world rewrite adds100 MB of new content. |
| Finite non-media data | Up to512 KiB new programs/map callbacks/scene bindings/catalog additions; split counts by owner. Many source texts already exist in the corpus, which does not establish Chinese coverage. No duplicate full text collection. |
| Rewritten files | Budget roughly105–130 MB world and8–12 MiB new34 scene. Reuse unchanged map banks/scene families. Inspect embedded resource repetition if growth exceeds the semantic inventory; do not add caches/manifests or raise limits solely to accommodate duplication. |
| Full gameplay/catalog publication | Roughly460–500 MB conditional on Moun; provisional520 MiB per complete candidate. Opening/entry roles remain referenced unchanged; report their complete delivery size separately if assembling an installation. Formal selection is a later main-gate operation. |
| Two necessary candidates and staging | Pilot plus clean committed candidate ≤1,040 MiB logical, plus one publication copy up to520 MiB if authorized. Plan3 GiB lane storage for dependencies/builds/staging/receipts and ≥4 GiB free headroom. Immutable hardlinks reduce unique bytes only; do not claim allocated-space savings. Preserve predecessor and required failure material. |
| Compute and memory | Sequential bounded producer, initially≤120 s /1.5 GiB peak; complexity O(source + selected pixels + selected audio samples + rewritten package bytes), not O(chapter delta). Copying/serialization and native import add separate time/space. A first pilot validates these estimates before another full write. No paid API/model batch or network asset download is part of this plan. |
| Native evidence | Small state/error observations for a changed adapter seam, using controlled starts and existing process protection. No frames/screenshots or mandatory1,800-second chapter replay. Set practical task-level estimates; routine same-outcome caller corrections do not need per-attempt permission. |

Audio is a specific dependency, not an automatic acquisition queue. Source requires Main Theme,
Mitula Shrine, Witch, Battle Theme1, Enemy Attack, Item/Join where called, big-door rumble,
battlefield-death, Prism-laser firing, intro-lightning and normal text/service sounds. Existing
small presentation manifest confirms some pairs (for example Battle Theme1 command34/timer189,
Enemy Attack5/204 and battlefield-death116/189), not every timer reached by the voyage. The
retail metadata points to an existing prepared library; no audio was opened here. Before content
production, join selected source commands to that library's metadata and active music TimerB,
including cut/fade/previous-music behavior. Bind only the required pairs through existing
`ExplorationAudio.SelectCue`/`SessionAudio`; preserve any missing pair as a named resource
dependency. Never reuse a wrong-timer sample, infer PCM availability from a coverage row, or
capture/render new audio under Phase A permission.

Escalate material resource risk, a new product mechanism or missing necessary media. Small package,
path, accounting and caller corrections stay with the executor under the agreed ticket. Consolidate
repeated uninformative checks instead of replaying the whole route. Preserve actual failures.

## Minimum acceptance for the assembled chapter

Consume the affected real reader/catalog or engine behavior for each agreed ticket. Exploration,
battle, ship scenes and the post-crash visit may have separate compatible authored starts. Reuse
accepted M1–M4, C1 and physical-profile results. Check the changed caller and its next ordinary
input; do not turn every inventory row into a cross-layer matrix or require all dependencies to
complete one uninterrupted campaign. Do not require the retired aggregate or equal final RNG seeds.

| Necessary consumer | Decisive observations |
| --- | --- |
| Entry and independent battle | Use a controlled field start to check the changed74→75→55 admission and return. Use a separate battle start for34's new configuration and ordinary actions. Neither needs Moun's real save or a full prior victory. Repeat/retreat variants are selected only for an affected branch. |
| Outcome and inventory | Start the after scene at a compatible outcome boundary to check113 ownership and the affected callback. If battle-result dispatch changes, use a short controlled battle for that transition. Reuse accepted M1 capacity/rare-loop behavior; no seed prediction or long boss strategy is a prerequisite. |
| Ship visit/launch | Actual boarding resize/wait, fixed crew/default/999 selection, one representative crew Talk, chest185 full/room state, exact Orb Use and nonmatching/no-possession/clear836/held999 cases. No member teleport or fake receipt may replace a missing caller. |
| Complete travel/return | Full37→75→37→75→59 five-scene chain, special projection/palette/scroll/audio, source flag/refuge tail, alternate37 scene and optional Astral Talk. Real37 exit then55 init ends with75 event context, ordinary next step, input restored and no Unsupported. |
| Dojo and old refuges | Actual45 church/services/search/Sheela/exit/CURRENT passage, inherited refuge set under compatible flags, real MP/item payment and defeat policy. Post-crash45 must be usable, not only resolvable. Roft stop returns control and allows backing away. |
| Affected persistence | For the new45 anchor or an actually changed persistence contract, select one representative save/restore and next action. Use a new process only for a cold-start claim. Reuse unchanged inventory/party/carry codec results; do not chain battle and field saves or require real inherited143 by default. |

The old three-chain native journey is not an implementation gate. Observe only a changed adapter
connection or a concrete unresolved display/input defect, using the local controlled state that
reaches it. A complete voyage can be its own coherent scene check without replaying Moun, a battle
or save/cold chains. Keep product behavior intact; untested natural campaign travel stays explicit.
Reuse the owned project/install/debug process and accepted observations where applicable.

Before a focused native check, review the caller's actual session identity, readiness, coordinate
units, window/portrait semantics and input acknowledgements. Save-slot interfaces and a victory
route need review only when that check uses them. The inherited launcher
must protect the child/process family and deadline before diagnostics/hello. Separate recipe
result, process completion, stderr and actual exit. Background debug is the default; screenshots
are prohibited for this gameplay check. Do not repeat Battle32's incremental caller guessing.

## Phase A completion boundary and remaining uncertainty

Phase A ends at independent review of this decision and its bounded direct checks. Its acceptance
commands are `git diff --check`, a direct UTF-8/local-link/table/scope/private-content check, and,
on a clean committed head, `sf2 verify plan --base origin/main --head HEAD` through the assigned
existing Python environment (equivalent CLI planner to `uv run sf2 verify plan`, without creating
an environment). No product/research/full suite is justified for this document. Record actual
exact-head CI and any absent workflow on the Draft PR; do not reopen it or add empty commits
to manufacture a trigger. Main-gate owns integration and later implementation dispatch.

**Unknown:** natural full-route play, final Moun inheritance, final resource/catalog closure,
native ship/crew/refuge behavior and cold continuation. A does not fix #2577's original Quit
failure, existing ObjectDB exit warnings, Battle30's limited cold-battle observation, Battle31's
observer failure or Battle32's unsuccessful native attempts and limited controlled acceptance.
The dispatched B2 launcher failures remain with B2; their diagnosis/result is not established
by this source-only audit. They are not erased by documentation CI. The single world-inventory
projection failure and partial/truncated lowering findings above also remain explicit.

The mechanism and finite-lowering results above are accepted within their recorded boundaries.
Main-gate and the dispatcher define the next content ticket before handing over a writer.
Compatible accepted Moun content is a dependency of actual successor packaging, not of every
independent C1–C5 implementation or controlled behavior check. Cleanup follows named consumers.
