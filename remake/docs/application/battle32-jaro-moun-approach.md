# Battle32, Jaro and the Moun approach

[Issue #2594](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2594) ·
[Battle31 predecessor](battle31-pacalon-return.md) ·
[Campaign agreement](remaining-campaign-risk-baseline.md) ·
[Verification policy](../development-and-verification.md#minimum-sufficient-feature-acceptance)

## Agreement and decision

**High:** travel, encounter admission, two logical Jaro actors, physical aliases, party capacity,
script continuations and saves cross existing ownership boundaries. This is Phase A's static
implementation proposal, aligned to accepted `575830b9abd506a7933e0b9acc130f935a09e33a`.
It implements nothing and supplies no new original-runtime or remake-runtime evidence.

The proposed B result is ordinary departure from controllable rain-state Pacalon, reversible
Map78 travel, real Battle32 opening and region conversion, legal outcomes, and a controllable,
saveable Map74 return. Keep Frayja following until her actual later recruitment. Preserve the
existing towns, services, optional Search and inherited party. Use actual entry predicates,
not a prescribed party, battle round, final tile or edited save.

**Decision:** stop B at the two real Map74-to-Moun entrances and the existing Map75 western
edge, with dismissible, non-mutating chapter disclosures and returned input. Do not load a
partial Moun population, clear F433, delete an NPC, force a save, move the return anchor or
throw Unsupported to establish the boundary. Moun/Battle33/Nazca remain subsequent work.
Moun is not necessary to restore Battle32 control: victory explicitly reloads Map74; all
three retreat paths explicitly select Pacalon Map2. Main-gate accepts this boundary before B.

The directly inspected predecessor is the accepted Battle31 `candidate-final` retained by its
owner: 198 members, 426,783,358 B. Phase A only reads it. Accepted #2596 now formally selects
`battle31-v1` / `campaign-zh-cn-battle31-v1`; the predecessor's
[publication owner](battle31-pacalon-return.md#formal-selected-pair) records exact byte equality.
That main advance changes no inspected engine/producer mechanism. Main-gate names the definitive
paired operands at B dispatch. No package selection, registry/index edit, other lane write or
player-save write belongs to A.

A owns only this document. Scratch belongs to this lane's `local/issue2594-preflight/`, at most
4 MiB total and 256 KiB per text file; main-gate owns cleanup after review. No external runs,
SDK, Godot, H3, extraction, candidate assembly, download or installation are authorized in A.
Its read-only interpreter uses this checkout's `src`, no bytecode writes and task-local TEMP.

## Evidence and current consumer matrix

**Confirmed (static)** original facts below come from clean pinned SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6` and these accepted owners:

- [Battle31 return and Battle32 admission](../../../docs/research/chapters/northern-travel-mitula/battle31-outcomes-and-battle32-admission.md).
- [Battle32 initialization and opening](../../../docs/research/chapters/moun-nazca-grans/battle32-initialization-and-opening.md).
- [Activation and Jaro conversion](../../../docs/research/chapters/moun-nazca-grans/battle32-activation-jaro-and-first-turn-dispatch.md).
- [Outcomes and Moun entrance](../../../docs/research/chapters/moun-nazca-grans/battle32-outcomes-and-moun-entry.md).
- [Battle33 opening and Frayja](../../../docs/research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md),
  [Moun town](../../../docs/research/chapters/moun-nazca-grans/moun-town-painter-and-golem-arm.md),
  [underground](../../../docs/research/chapters/moun-nazca-grans/moun-underground-gyan-and-zynk.md).

The registered canonical-map identity was checked by `checked_canonical`, with the pinned source
HEAD and clean source status. USA ROM identity remains the existing
`9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`; A did not read ROM bytes
or assert a fresh ROM verification. Original paths below are relative to that checkout's `disasm/`.
Old research tables describe their then-current consumers, not today's gaps.

| Surface | Current support / missing binding / missing mechanism | Acceptance boundary |
| --- | --- | --- |
| Map2/71/78/74 travel | **Confirmed:** scroll, conditional F530 substitution, retained axes, current-map request and ordered battle scan already exist. Map78 is absent; Map2's rain south exit and Map74's rain return are boundaries. | Bind Map78 and affected reverse edges; no new travel subsystem. Geometry alone does not prove settled input. |
| Map74 zone and scans | **Confirmed:** current compiled `map74-zoneevent0` and `byte-509ac` use `request-current-map`, without native calls. Battle27 precedes unavailable32. | Replace only32's unavailable route, preserve27 precedence and no-write branches. No random-battle helper is needed. |
| Encounter initialization | **Confirmed:** reader pins/producer/header/scene admission omit32. `PrivateBattleScenarioReader.Assemble` explicitly rejects32/40 region programs. Current initialization has no joined-Jaro skip. | Exact32 admission plus narrowly bound region rows and retained143 behavior; removing the rejection alone is insufficient. |
| Region conversion | **Confirmed:** `BattleRoundContinuation`, `BattleStoryOperations`, typed conversion/AI operations, visual aliases and source ally commandset6 exist. | Bind real source slots23/143 and programs to the existing world program/text authority; avoid a second BattleStory authority alongside Exploration. |
| Source script delivery | **Confirmed:** before/after lowering has no direct native instruction, but called conversion helper has15 native instructions and after helper has one. Standard region lowering is a field script, incompatible with the battle-program allowlist. | Context-specific region lowering and exact helper bindings; inspect the complete call closure, not only top-level native counts. |
| Actual Jaro AI | **Confirmed:** private ally23 is player-only; only Peter7 selects `SourceAllyControl`. `SourceAllyAi.PhysicalOnly` rejects equipped Chrome Lance. | Bind23's existing activation-driven control and admit legal ordinary physical weapons through existing equipment rules. Do not remove Jaro's weapon. |
| After-scene party changes | **Confirmed:** authored clear-AI and leave-active operations already exist. Private `OutcomePartyInstruction` admission is currently `authored`-only. | Admit the exact private source-bound member and existing resources; retain join/music/text and source order. |
| Retreat/retry/save | **Confirmed:** fixed egress, costs, defeat recovery, field/battle saves exist. Campaign outcome discards enemies; field snapshot stores allies only; new entry uses enemy defaults. | Missing retained143 lifetime across return, cold field save and retry. A marker in `RetainedSourceSlots` alone is not the retained actor. |
| Ordinary enemy capabilities | **Confirmed:** current AI/books/equipment cover the six ordinary species' actions, including FREEZE3 from31. | Four new enemy scene pairs, three field sprites and JAR binding are missing; finite actual reader admission remains required. |
| Moun/Frayja | **Confirmed:** Map31 request with433 selects33 before town exploration. Formal22 join belongs to33 before-battle, not32. | Real reversible entrance disclosure; no Moun residents/services become newly available in B. |
| Product behavior | **Unknown:** actual32 reader/session/native route, save/cold read, alias projection and first returned operation. | B's small rules, finite integration and three short product runs decide these claims. A cannot call them passed. |

## Travel, scans and reachable side branches

**Confirmed:** source Map2 south `(FF,31)` requests71 `(22,16)` Down. MainLoop substitutes78
when F530 is held. Neither71 nor78 has a battle row or MapSetups record: fresh entry uses the
void fixed list/init, while normal follower/Caravan construction still applies. Both maps have
the same five warp declarations:

| Caller | Destination and mode | Required B work |
| --- | --- | --- |
|71/78 `(21,15)` or `(22,15)`|Map2 `(21,30)` Up, fresh|Preserve both town returns; ordinary town admission can still select31 if431 is held.|
|71/78 north `(FF,0)`|Map74 `(same X,62)` Up, scroll|Retain population/state; do not run fresh-entry resets or infer the zone already fired.|
|74 south `(FF,63)`, two source rows|71 `(same X,1)` Down, scroll; scroll consumer separately substitutes78 under530|Preserve duplicate source precedence; replace the rain frontier with the actual target.|
|71/78 south `(FF,63)`|Map70 `(same X,1)` Down, scroll|Keep the real exit and change70's north return to admit its existing530→78 branch.|
|71/78 west `(0,FF)`|Map72 `(62,same Y)` Left, scroll|Keep the real exit and change72's east return to admit its existing530→78 branch.|

Recompile the affected event rows using `compile_maps`, preserving the other maps' accepted
programs, layouts, setups and media. Do not rebuild the entire campaign from the older selection
recipe. Map78 has no flag copies, doors, roofs, chests or other-item rows and no fixed residents,
shop or church; no new optional interaction is hidden there.

**Confirmed (bounded canonical geometry):** after Map2's actual south request, Map78 `(22,16)`
has a collision-clear route Left2, Up16 to the north warp `(20,0)`. The retained-X destination
is Map74 `(20,62)`; Up targets the `$1400` marker `(20,61)`. This is a static candidate input
sequence, **not** a native traversal observation. Existing staircase/collision and event dispatch
remain authoritative. A failed geometric trial from arbitrary `(22,62)` is not a route blocker;
the actual retained X is20 on this witness.

The Map74 zone callback has four branches: clear527 sets427, requests current map and sets
428/429/430; held527 with clear811 does nothing; held527/811 with held532 does nothing; held527/811
with clear532 sets432 and requests current map. It does not test531,530,82,22 or55. The ordered
scan chooses27 when427 is held, otherwise32 when432 is held. A held completion flag clears that
route's unlock but still admits the selected battle now. Preserve these changed legal states;
never clear427 in a fixture merely to force32. Exact raw mutable pending-byte races remain at
the research owner's **Unknown** boundary, not a new engine requirement.

Map74 already binds empty fixed population, its default interaction, Search and the Mithril
row `(25,27,F169,item123)`. Preserve item custody, already-collected and full-pack behavior.
The cell is a blocked `$1C00` Search target (`DC0F`), not a tile to walk onto. Its actual faced
approach is for finite B integration; the straight walk probe used for A does not establish it.
All eight Map74 warp rows remain: two Moun entries, Tristan `(52,20)`, both bridge entries
`(50,31)/(52,31)`, duplicate southern rows, and west-to75. Existing Map47/Battle28 and town
services reuse accepted content. No whole-city/service census or repeat is required.

**Necessary closure correction:** Map15's rain south disclosure was safe at the previous
frontier. Once74 is reachable from Pacalon, it would make the Tristan visit one-way. Restore
the actual Map15 south return in the default/selected setup event lists while retaining the
accepted shrine, rain residents and Skreech bindings. Likewise repair70/72 reverse event rows.
These are travel bindings, not authority to change their towns or optional branches.

## All enemy slots and the Jaro lifetime

**Confirmed:** spriteset32 is12 ally templates,16 enemy declarations, two regions and one point;
all enemy placements are STARTING0/NOTHING. Definition equipment survives a NOTHING placement.
There are32 source enemy slots, not32 placed enemies:

| Slots | Definition and actual capabilities | Region/order boundary |
| --- | --- | --- |
|128|Bow Master63; Assault Shell, physical range2–3, leader commandset14|MOVE_TO point0 `(14,21)`,15/15. Leader-presence cleanup; no Battle32 drop row.|
|129,142|Necromancer73; Flail, ENHANCED FREEZE3|ATTACKER3; follow128 at15/15, follow140 at0/0. Existing31 rules.|
|130,137|Master Monk82; Brass Knuckles, HEAL4 and DISPEL1|HEALER3; follow128 at15/15; self-follow137 at0/1.|
|131,134,138,139|Pegasus Knight48; Chrome Lance, Flying, physical|SENTRY, ATTACKER1, ATTACKER1, ATTACKER2; first two15/15, last two FOLLOW_TARGET0 at0/15.|
|132,135,140|Devil Soldier23; Great Axe, BOOST2 book|ATTACKER1/2/1; first two15/15, last FOLLOW_TARGET0 at0/15. Source support command only handles DISPEL1/MUDDLE2: BOOST2 is retained but is not a new enemy casting requirement.|
|133,136,141|Cerberus24; no item, FLAME, Stealth, source critical/double/counter profile|ATTACKER3, follow132/135/140;15/15,15/15,0/0. Existing physical/breath rules.|
|143|JAR99; Chrome Lance, Flying, physical; distinct from ally23|ATTACKER1, NONE on0/1; initializer skips this entire slot when current joined list contains23.|
|144–159|No declared rows|Source clears activation/maxHP/HP/X and trigger, not every byte. No fresh appearance, enemy turn or hidden spawn is invented.|

Regions are source integer polygons0 `(0,0),(0,34),(31,34),(31,0)` and1
`(1,0),(1,47),(31,17),(31,0)`. Either dispatches `rbcs_battle32` under shared played flag386;
the wrapper sets386 **before** execution, selects one row and never rescans on resume. All fresh
spawn modes are0; Jaro conversion does not create a reinforcement. The extra original160/deals
RAM alias and malformed empty joined-list scan retain their research limits; do not emulate
unbounded memory scans or add a full raw-RAM bank to this product slice.

The existing [conversion rule](../domain/gameplay-rules.md#jaro-conversion-and-source-ally-commandset6)
already removes enemy143's HP/position, transfers only its position to ally23, joins23, explicitly
sets55 even at capacity, and copies the physical alias last. It does not copy enemy stats/items,
revive the ally or allocate another physical sprite. The later nonzero join-AI opcode sets bit2
and rebuilds membership. Thirteen active flags are possible with twelve other members; next fresh
formation applies the existing12-member rule. Do not evict a member during conversion to hide it.
This also reaches persistence after retreat: `FieldPartySnapshot` currently rejects more than12
active members and `SettledFieldSnapshot` limits cached active lists to normal capacity. Admit
the source-produced temporary13-member state at those owning save boundaries, without increasing
ordinary party-management capacity. Validate its flags, member identities and retained conversion
state; preserve the existing distinction between a cached list and current active flags.

Ally Jaro's source start is PGNT, level12, equipped Chrome Lance, no spells. His initial growth,
name, portrait and field sprite52 already exist in the predecessor. Bind slot23 to the existing
activation-driven strategy, then extend `PhysicalOnly` to validated ordinary physical equipment
using existing weapon/effect/range ownership. Cover actual equipped and legal changed equipment
states, not just one item ID. Preserve the physical-only strategy's other limits unless an actual
reachable command requires extension; do not route him through the enemy AI preprocessing.

**Missing mechanism, required before claiming retry:** current campaign outcomes keep only allies;
`BattleEntry` later supplies enemy defaults and constructs no battle visual aliases. `RetainedSourceSlots`
in an authored start is only an admission declaration. A successful conversion followed by Egress
therefore cannot be correctly composed merely by adding region rows: F23/386 survive,143 must stay
the retained removed slot, and the source initializer must skip it.

Use one explicit source-slot143 carry in the existing campaign state/save boundary, with its
source definition identity, live resources/loadout/status/activation and absent/position state.
Capture/update it at the existing battle initialization and return boundaries, including an
intervening admitted encounter that overwrites143 or takes the absent-row clear. Consume it only
for the source32 joined23 skip; otherwise ordinary initialization replaces it. This is a bounded
source-specific lifetime, not a parallel battle controller or save repository. Reuse the existing
actor/continuation values where they retain all required fields; do not flatten it into a boolean
"Jaro converted" flag. New field snapshots must preserve this value; earlier saves with unjoined23
need no fabricated retained slot. For a supplied already-joined save with missing provenance,
report the actual compatibility boundary rather than invent a living JAR or clear23/386.

Rebuild physical actors/aliases from the actual post-initialization battle population. Do not carry
the field scene's aliases as the battle population or keep old battle physical slots across a fresh
map rebuild. `BattleVisualState` and current projection already express shared23/143 aliases during
conversion. Battle save must preserve that current alias, actor resources and next input; field save
preserves the logical retained slot and rebuilds physical state on subsequent entry.

## Complete scripts, outcomes and Moun control interface

**Confirmed:** bounded lowering of the pinned files produced the following scalar closure. Counts
are generated instruction counts before the required B corrections, not original command counts.

| Source/program | Current lowering | Required composition |
| --- | --- | --- |
|`battle32/cs_beforebattle.asm:bbcs_32`|59 instructions,18,692 compact JSON bytes, no direct native|Full map74/crop, temporary cast, camera/text2845–2848, motion and jump waits; preserve class/follower aliases30/31/22.|
|`cs_regiontriggered_1.asm:rbcs_battle32`|38 instructions,1,730 B; calls conversion helper|All four texts2849–2852, camera/waits/facing and AI write. Current field `camera-speed`, explicit windows, `join-ai-party`, field entity IDs and source-map-script End do not fit the battle-program allowlist.|
|`csub_JaroJoinForce`|16 instructions,2,163 B;15 native|Bind existing `convert-battle-actor(143,23)` at this exact source helper.|
|`cs_afterbattle.asm:abcs_battle32`|125 instructions,16,879 B; calls leave helper|Entire2853–2865 plus join446, movements, nod/join, clear AI, both jumps, leave-active and complete follow chain.|
|`csub_4CEE4`|one native jump,254 B|Bind existing `leave-outcome-battle-party(23)`; lower the after-scene AI-zero to `clear-outcome-party-ai(23)`.|

Keep the field and battle program contexts explicit. World programs/texts remain the single
campaign authority (`ScenarioDefinition.Programs` selects Exploration when present). Bind region
rows to that dictionary and validate their reachable targets/actor slots through the existing
Content boundary. Do not remove `world-battle-story` rejection to install competing dictionaries.
Reuse the battle runner's semantic ShowText/camera/facing/wait/End operations; either lower the
source region scene into its existing shape or admit the specifically required presentation
operation with a real consumer. Do not silently discard camera-speed/window/end semantics merely
to satisfy its allowlist. The after scene is field/outcome context, where ordinary party/text/motion
services remain appropriate. The private authored-only guard needs a source-bound admission, not
a broad removal of validation. No new general script interpreter is justified.

**Confirmed:** victory saves first active member's actual final local position plus `(2,16)` and
physical facing **before** the after scene. Clear532 executes the full scene: join23, clear AI,
leave55, and temporary scene following. Held532 skips all of it. The common join0 tail still runs;
then432 clears and532 sets. Frayja82 is unchanged. Fresh74 has the full map, empty fixed cast and
ordinary flag followers; Jaro has no persistent follower row, so joined23 does not imply a field
Jaro entity. Restore movement and normal save eligibility before calling the outcome complete.

Defeat, paid EGRESS and consumed Angel Wing all use fixed Map2 `(41,10)` Up, ignoring but not
rewriting the saved church. Defeat restores Bowie and halves unsigned gold; escapes retain their
actual cost and do not run victory joins. Keep482/386/23/55 and reached writes; clear432 on retreat
only when532 was already held. Existing raft-reset rules apply. Confirm one usable church action
after return and changed saved-church independence; do not repeat the three-city service suite.

Moun is a concrete next encounter boundary. Map74 `(3,25)` requests31 `(1,12)` Right;
`(4,25)` requests31 `(30,37)` Up. Both are `$1000` markers with collision bits set (`D07C/D07D`):
ordinary warp dispatch examines the **candidate** before completed movement, so treating the marker
as an ordinary walkable destination gives a false negative. For example, static Map74 geometry
connects `(16,37)` to `(5,25)` by Up12, Left11; West targets the second entrance. `(16,37)` is an
illustrative legal return operand, not a forced victory location. B must use its actual saved seed.

With433 held, either Moun request admits33 even if533 is held (then clears433). With433 clear it
enters Map31 exploration: clear830 has an empty fixed cast/RTS init; held830 selects residents,
Arm/painter callbacks and conditional init. Gate copy F831 is separate from population830 and
rock copy833. Battle33 before-battle opens the gate via its actual block copy, joins22, explicitly
activates her, performs its party adjustment, sets831 and clears82. This requires full33 admission
and a subsequent usable result; moving that join into32 or loading a town with433 cleared is wrong.

The deferred Moun closure includes ordinary residents, weapon shop12, item shop27, church, painter
choice/revisit/picture F832, Arm appearance834 and Search/award835, both underground entrances,
Gyan24 recruitment, Zynk26 following via76/836, and underground Running Pimento/Angel Wing
rows183/184. These are inventoried dependencies of the next slice, not silently omitted newly
reachable interactions: B stops before either Moun transfer. Map75/Nazca remains at the real west
edge. Use the existing Warp event's program path for bilingual disclosure and normal End; this
path already returns control without transfer. It must work for blocked candidate markers too.

## Candidate ownership and implementation order

These are proposed B paths, **not A write authority**. Main-gate resolves ownership against live
topics and #2595 before dispatch. Each row fixes an observed rejection or lost lifetime above.
No whole-directory ownership, new schema family, resource format or general AI redesign is implied.

| Order | Exact candidate paths | Responsibility |
| --- | --- | --- |
|1|`src/sf2tool/remake_battle32_content.py` (new); `src/sf2tool/remake_exploration_battles.py`; `src/sf2tool/remake_battle_scene_content.py`; `src/sf2tool/verification_engine_paths.py`|Successor composer;32 pin/header/code/terrain/scene/field-death admission, fixed2 retreat; Map78 and only affected2/15/70/72/74 event rows; preserve existing media/programs. Register producer as engine scope.|
|2|`src/sf2tool/remake_battle32_programs.py` (new); `src/sf2tool/remake_exploration_programs.py`|Source-bound helper/region lowering; field before/after remains with OriginalPrograms. Extract affected recognition rather than grow the998-line dispatcher beyond the limit.|
|3|`remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs`; `PrivateBattleScenarioReader.cs`; `PrivateBattle32Bindings.cs` (new in same directory); `BattleSceneContentReader.cs`|Exact32 identity and real seven-species scene mapping, region rows and23 control; finite source-slot/program binding helper. Reuse existing equipment/attack/region/outcome types.|
|4|`remake/src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs`; `PrivateBattle32Bindings.cs`; `remake/src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs`|Validate region programs in world authority; admit exact private outcome member; only extend runner presentation where an actual lowered source operation requires it. Extract relevant validation into the new binding helper: reader is985 lines.|
|5|`remake/src/Sf2.Remake.Domain/Gameplay/Sf2/SourceAllyAi.cs`; `remake/src/Sf2.Remake.Domain/Battles/Rules/BattleInitializationRules.cs`; `BattleTurnFlow.cs` (same Rules directory); `remake/src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs`; `BattleOutcome.cs` (same directory)|Ordinary physical equipment, joined143 skip, source flags/retained state, initial physical aliases and capture on both outcome paths. Keep existing conversion implementation.|
|6|`remake/src/Sf2.Remake.Domain/Battles/State/BattleStartInput.cs`; `remake/src/Sf2.Remake.Application/Runtime/Persistence/FieldPartySnapshot.cs`; `SettledFieldSnapshot.cs` (same directory); `remake/src/Sf2.Remake.Content/Persistence/FieldSnapshotWire.cs`; `OpeningSaveJson.cs` (same directory)|Bounded retained-slot value and field persistence, including source-produced13-member carry. Reuse continuation values or a small `RetainedEnemySlot.cs` in Domain/Battles/State if existing values cannot carry the definition/state. Review construction sites to preserve it. Amend exact paths if the existing wire version requires another owner; no speculative codec rewrite.|
|7|`remake/src/Sf2.Remake.Content/Scenarios/PrivatePostVoyageGuidance.cs`; `remake/game/src/Localization/GameText.Guidance.cs`; `SaveLocationNames.cs` (same directory); `remake/game/localization/en.po`; `zh_CN.po` (same directory)|Content-aware Battle32 route, Jaro objective, real Moun/Nazca limit and Map78/save names. Keep guidance for older selected packages valid.|
|8|`remake/tests/Sf2.Remake.Engine.Tests/Battle32RulesTests.cs`; `Battle32ContentTests.cs` (new); affected existing `SourceAllyAiTests.cs`, `PostVoyageGuidanceTests.cs` in same directory|Small new behavior units and explicitly separate finite private reader/session observations. Do not add producer/report/observer unit tests.|
|9|This owner; `remake/docs/application/remaining-campaign-risk-baseline.md`; `remake/docs/capability-status.md`; `remake/docs/godot/objective-guidance.md`|Only after B, serialize actual capability/guidance updates and preserve limits. A edits none of these shared owners.|

Before row1 writes large outputs, settle rows3–6's concrete retained-slot and program binding design
with tiny authored states. The slot must survive field resource changes and snapshots without a
second mutable authority. Do not advertise B as content-only. A required ownership expansion is
reported before editing that path. All new handwritten files stay below1,000 physical lines;
`remake_battle_scene_content.py` is958, `ProgramRunner.cs`852. Put additional chapter composition
in its owner, not a long new conditional block in either shared dispatcher.

## Resource estimate and bounded verification

**Confirmed measured inputs:** one world parse in A; world102,490,375 B, catalog267,337 B,
Battle31 scene7,096,494 B. Existing English texts2845–2865 and Jaro portrait23/sprite52 are present;
all21 Chinese rows and enemy names24/48/63/99 are absent. Missing field sprites are88/112/127.
The Battle31 scene lacks Bow Master `(31,2)`, Cerberus `(14,0)`, Pegasus Knight `(27,0)` and JAR
`(27,1)` enemy body/palette pairs, from `data/stats/enemies/enemybattlesprites.asm`. Keep all
donor ally/equipment/effect resources. Map78 canonical layout and block records are about19 KiB
each; they are not an atlas or a claim of zero imagery. No new audio command is identified:
battle, dialogue and join cues reuse the accepted package, subject to real resource closure.

**Inferred B budget, to check in one preparation pilot:** at most256 KiB new compact gameplay,
program, encounter and catalog metadata; at most1 MiB new encoded image data for Map78 atlas,
three field sprites and four enemy sprite/palette bodies; terrain only a small compressed input.
Original encoded Battle32 scripts/native helpers total698 B plus112 B of temporary entity lists,
which is distinct from the roughly40 KiB current lowered program closure and its later binding
metadata. Do not report source script bytes as the whole resource cost.

Whole-file writes remain about103 MB world + catalog + approximately7–8 MB scene per candidate,
even when genuinely new bytes are small. The inherited426.8 MB package remains part of logical
storage. Allow440 MiB per candidate, two serial candidates (pilot and committed reproduction),
880 MiB logical retained candidates and1.5 GiB lane scratch including intermediates. Copy/reuse
unchanged members only through the existing safe mechanism; do not mutate or hardlink writable
predecessor files. No compression/cache/shared-bank migration is proposed.

Parsing/serialization is O(B) time and space in the largest loaded document; map checks are bounded
by4096 cells/map, scripts by the selected closure. Reuse31's2.50/2.44s preparation and about309 MB
peak working set as calibration, with1 GiB producer working set and60s per preparation headroom.
No API/media-generation/network cost is planned. Replan on a missing source-matched resource,
excess bytes, larger scene-reader limit, new ability, or retained-slot implementation spreading
beyond the stated lifetime. A's memory allowance is1 GiB (estimate, not a measured peak).

1. **New behavior units.** Exercise equipped Jaro's real automatic physical decision/payment-free
   action and legal changed equipment; conversion with12 active members and dead/absent23; source
   joined143 skip versus unjoined reinitialization and later overwrite/absent clear; stale completion
   cannot repeat conversion. Reuse existing Jaro alias/prefix/victory, HEAL4/DISPEL/FLAME/FREEZE3,
   party-capacity and ordinary save evidence. No enemy×flags×language×viewport matrix.
2. **Finite actual content/session integration.** Read the fresh package through
   `OpeningNewGameReader` and GameSession. Inspect16 declarations/32-slot boundary, seven books,
   two regions, all reached programs and resource references. Walk the actual south/north route,
   cover27 precedence and32 admission, both region alternatives/shared386 once, complete before/
   conversion/after and first returned operation. Check inherited Frayja82 without22/54, actual
   Jaro stats versus enemy resources, force-at-capacity and a held532 skip. Scope comparisons to
   these rules; a fixed final tile is not a validity condition.
3. **Outcomes and persistence.** Finite leader cleanup/ordinary exhaustion, defeat-first case,
   actual EGRESS and Wing costs, fixed2 retreat with a different saved church, and a usable existing
   church interaction. Crucially escape after conversion, save/cold restore through actual codecs,
   and re-enter without reconstructing live143; cover the13-active-member cold field case. Include an intervening supported battle's143
   write in the narrow state check. Check field save plus battle save after conversion, alias/control
   restoration and next action. Preserve the original retained failure if any of these fail.
4. **About three serial product E2Es, total600s launch/run budget.** First: controlled compatible
   Pacalon predecessor, ordinary departure/scroll/full opening, ordinary region contact/conversion,
   one actual Jaro AI action, product battle Save & Quit. Second: unchanged cold battle Continue,
   legal victory/full after/first field move, product field Save & Quit. Third: unchanged cold field
   Continue, next action, real Moun boundary dismissal/return and one reverse travel seam. Finite
   integration covers the other endings. This is a controlled chapter witness, not natural whole-
   campaign progression. Read running state/input/projection and errors; no screenshots or H3.
5. **Scoped checks.** Under the accepted locked environment, run affected behavior/private checks,
   `uv run --offline sf2 verify engine`, `uv run --offline sf2 verify adapter`, then clean committed
   `uv run sf2 verify plan --base origin/main --head HEAD` and actual exact-head CI. A uses only
   document/private-boundary/link checks and that planner. Engine-only producer registration in
   a shared policy file needs semantic review before `--scope engine`; no normal/full research
   suite follows automatically. Preserve completed failures and rerun only affected checks.

Reuse the assigned Godot project/installation/debug instance in B. The two cold Continuations
are concrete persistence reasons for process boundaries; they are not a reason to reopen old runs.
On an observer failure stop launches, preserve the receipt and fix the narrow failing observation.
Gameplay, observer, source/DLL identity, native exit and resource measurements are separate results.
#2577's original `0xC0000005` cause/fix remains **Unknown**. Battle30's limited cold-battle identity
and observer failures, and Battle31's failed third field observer followed by its authorized fourth
correction and separate ObjectDB warnings, remain exactly at their owners' boundaries.

## Reproduction and A handoff

Load ignored configuration in each launching process. Set `PYTHONDONTWRITEBYTECODE=1`, `PYTHONPATH`
to this checkout's `src`, and TEMP/TMP to `local/issue2594-preflight/tmp`. Use the authorized existing
locked Python read-only. The single world inspection reads `world.json`, paired catalog and selected
small scene metadata; it prints only map event/route IDs, counts, missing resource IDs and lengths.
Do not dump texts, image/PCM banks or private absolute input paths into public output.

Reproduce lowering without creating a package: call `checked_canonical` on the registered canonical
map input and pinned source; construct `OriginalPrograms(canonical, upstream, scene_maps=[2,71,78,74])`;
register Battle32's `cs_beforebattle.asm`, `cs_regiontriggered_1.asm`, `cs_afterbattle.asm` and Map74
setup files; compile `bbcs_32`, `rbcs_battle32`, `abcs_battle32`, `Map74_ZoneEvent0`; enumerate all
compiled programs' instruction count, compact UTF-8 length and native-call indices. The call closure
and existing source/current consumer paths above make the finding reproducible after scratch cleanup.

For geometry, use canonical `resources.layouts[*].words` at stride64; apply the current traversal's
collision maskC000/stair deltas `[-63,63,65,-65]`, stop at the named map warp and test the next map's
retained-coordinate cell. Test a blocked warp/Search target from its adjacent cell, because event
candidate/face processing differs from walking onto the target. This check establishes bounded
static geometry only; it is not a new traversal implementation or a test of a verification helper.

A retained two audit-helper failures: the initial filename `inspect.py` shadowed Python's standard
library before any world parse; renaming it allowed the one parse. A later canonical-only helper
used a nonexistent resource collection name; corrected lookup completed. Earlier geometric probes
that tried to walk onto blocked Moun/Search markers are negative probes, superseded by the actual
candidate-dispatch analysis above. None started a runtime or built a candidate.

Handoff requires only this owned tracked path, valid UTF-8/links/tables/fences, `git diff --check`,
private-path/content exclusion, clean committed planner and exact-head CI recorded in the Draft PR.
At freeze, source/predecessor/interpreter read leases are released; no owned runtime/listener remains.
Only small task-local inspection scripts/scalar receipts are retained for main-gate review and
cleanup after acceptance. No external output was created. Main-gate owns independent acceptance,
B dispatch, eventual selection/rollback and cleanup; the worker neither merges nor closes #2594.
