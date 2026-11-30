# Battle29 and Mitula shrine exterior preflight

[Issue #2545](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2545) ·
[Phase A assignment](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2545#issuecomment-7293229015) ·
[Campaign scope](remaining-campaign-risk-baseline.md)

## Agreement and evidence

High rigor follows from the interaction between cave transfer, two presentation consumers of the
same area, ordinary battle and its result, field script state, and two forms of cold Continue.
The proposed slice starts at either accepted Map35 cave-side stop, admits Map0 or Battle29
according to the live flags, and ends on the exterior side of the northern vestibule. After the
door scene, players should be able to walk and Search, attempt either northern exit and receive
a localized boundary message, or leave by either southern exit and continue into the caves.
Map1, Battle30, Taya, rain-state Tristan/Skreech, overworld Wing
[#2542](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2542), new UI and new HD art
remain outside this slice. Phase B needs a separate dispatch after acceptance of this preflight.

**Confirmed:** the [accepted Tristan pair](tristan-first-visit-and-caves.md#formal-selected-pair)
at `523238d36e2d41f1748516939d00f7d3ee47c7b5` resolves `tristan-v1`,
`campaign-zh-cn-tristan-v1`, `hd-v1` and `witch-v1`. The production selection resolvers
resolve all 12 Debug bindings and 210 Windows delivery inputs (444,852,655 bytes).
The selected world has 59 maps, 1,429 programs, 4,272 English rows, and 29 encounters including the
separate root. The display catalog has 2,466 texts and 209 names. Map35's two boundary entries are
steps at the source warp markers. Map0 and Battle29 are absent.

Evidence uses the [fixed c834c652 source](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm),
the registered USA ROM (2,097,152 bytes, SHA-256
`9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`, checksum `8921`),
verified canonical map import, and the registered retail preparation and localization inputs.
The original owners hold [cave admission](../../../docs/research/chapters/northern-travel-mitula/tristan-caves-and-shrine-exterior-admission.md),
[initialization](../../../docs/research/chapters/northern-travel-mitula/battle29-initialization-and-opening.md),
[activation](../../../docs/research/chapters/northern-travel-mitula/battle29-activation-and-first-turn-dispatch.md)
and [outcome and door behavior](../../../docs/research/chapters/northern-travel-mitula/battle29-outcomes-and-shrine-exterior-route.md).
Their then-current remake surveys predate several consumers used below. **Unknown:** original
natural reach, interrupted hardware sequences, exact visuals/audio, and actual candidate admission
or execution. The source and in-memory checks below leave those boundaries open.

## Engine support

The engine slice admits a packed, vertically scrolling rear plane alongside a fixed foreground.
The field and board share the rear sampling bounds and vertical wrap. Field drawing and pickup
occlusion sample the same rear cells. Actual collision and combat coordinates still come from
the foreground geometry. The board uses the existing presentation clock for its scrolling
strip. The shared map-layout loader applies flag copies before opened chest markers; the board
uses those words for projection and keeps the encounter's own Search capability.

The scene lowerer accepts either parenthesized placement of the destination word's bit-15
operand and keeps the wait behavior of an unflagged destination. The physical rules define the
confirmed 150% critical profile with 1/4 critical, 1/32 double and 1/16 counter rates using the
existing reaction logic.

**Confirmed:** an authored test exercises rear-axis step, wrap, finite camera wait and packed
storage admission. Another authored test checks precedence when a flag copy and opened chest
share a cell. The application and adapter compile using the existing package shapes.
**Unknown:** original hardware equivalence, visual observations of the new rear projection, and
the encounter, content package, route, story and persistence acceptance described below.
The published Tristan pair remains the accepted campaign boundary.

## Admission, population and bounded routes

**Confirmed:** Map35 rows 10 and 11 use no-scroll Rebuild at (15,22)/(16,22), arriving at
Map0(14,34)/(15,34) facing Down. The accepted Map74 Y61 callback already carries F429 and
F430 writes in the F527-clear arm. The F527-set branch follows its other conditions and does not
unconditionally re-arm either fight. Preserve that callback and existing cave CURRENT rows,
town services, cave pickup/support and walking-recovery ordering. Map0's sole matching
`battleMapCoordinates` row is 29 with crop (0,0,32,38) and two wildcard trigger bytes.

| Supplied/reached state | Result at the next selector |
| --- | --- |
| F429 clear, either F529 value | Explicit Map0 field load. F479 does not authorize a battle. |
| F429 set, F529 clear, F479 clear | Select 29, first before scene, then ordinary fresh deployment. Start dispatch sets F479. |
| F429 set, F479 set | Fresh construction still occurs. The before and start hook bodies are skipped. |
| F429 and F529 set | Clear F429 and still admit on this scan. F479 independently decides the intro. No repeat enemy upgrade is selected by the source row. |
| Victory under the ordinary tail | Set F529 and clear F429. A subsequent cave entry with F429 clear explores; after-battle return bypasses this scan. |

The complete Map0 setup table has one `ms_map0` default and no flag variant. The six-pointer
table supplies a single fixed Chaos Wizard (logical128, sprite138) at (63,63), default entity and
item callbacks returning immediately, two exact door-zone rows plus an empty default, and
empty description/init callbacks. This qualifies the predecessor's shorthand
[Map0 row](tristan-first-visit-and-caves.md) about empty population. There are no walk-up fixed
residents in the active area. The off-area actor is a real dialogue mapping. Fresh Map0
allocates live ordinary followers, Bowie, and that fixed record. F67 supplies Peter7; F74, F68,
and F70 are ordered sources of logical31, so later enabled rows can replace that alias. The
normal accepted journey preflight must supply the legitimate Peter and Astral bindings. Do not
create them from scene text or treat missing actors as successful instructions. Ordinary Talk
has no local authored response; normal empty Search retains 423/412.

**Confirmed (finite geometry):** the canonical serialized 64×64 Map35 equals the accepted
layout, and the prepared Map0 layout/block words match the canonical import. Search the layouts
using the existing cardinal/stair candidate, inclusive active areas, `$C000` impassable mask,
and terminal marker requests. The table gives examples; it excludes transient actor obstruction
and scripted in-flight movement. Direction sequences count input steps, including the terminal
event-producing step.

| Leg | Direct bounded result |
| --- | --- |
| Cave approach | From (15,30) or (16,30), eight North requests reach the corresponding cave warp. From returned (15,23)/(16,23), North re-enters the exterior and eight South requests reach town rows 0/1. Other cave compartments still use the accepted CURRENT links. |
| Arrival and southern return | Each nominal Map0 arrival can take one South request to the matching (14,35)/(15,35) row and return to Map35(15,23)/(16,23) Down. Nearby (13,35)/(16,35) have warp markers but no table row. |
| Victory sample | Formation ordinal 0 starts (14,30); all twelve initial placement points have legal paths to both door triggers and both southern rows without an intervening warp. From (14,30), five South reach the west south exit; five North, West, thirteen North, East reach (14,12). The actual victory seed comes from the first active member and live battle position/facing. These static paths cover representative locations, not arbitrary battle placements. |
| Door closed | Both (14,12)/(15,12) are `$1400` zones. Northern (14,11)/(15,11) are `$C0C4/$C0C5`: blocked and no warp marker. |
| Door open | Copy (0,38), size 2×3, to (14,10). The zone cells become `$01E9/$01EA`; the northern cells become `$11E6/$11E7`. From either corresponding (x,13), two North reach the original Map1 warp request and (x,12) provides an exterior doorstep. Southern return remains reachable. |
| Chest approach | At (5,19) the `$D801` marker and F179/item16 row agree. All four cardinal standing cells have collision bits `$C000` both before and after the door copy. From nominal entry or any initial battle placement used as a field seed, ordinary walking reaches none of them. |

The northern source rows request Map1(10,31)/(12,31) Up. F430 would select Battle30 there, F530
would clear the unlock while still admitting on that scan, and F430 clear would explore Map1.
The proposed stop uses the [Tristan boundary mechanism](tristan-first-visit-and-caves.md) with an
ordinary step on the two newly exposed markers and a new bilingual notice. After acknowledgement,
return field control and allow immediate South movement. A frontier warp would stop the field
dispatcher before it can deliver the notice. Preserve F430/F530 in all branches. Only the two old
Map35 step rows are replaced; retain the prior boundary program/text as unchanged existing rows.

The chest is a genuine search binding, but a guaranteed walking reward is **Unknown**.
`CheckArea` and [FieldSearch](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldSearch.cs)
read one tile ahead of the actual viewed actor. Battle terrain is a different 48×48 grid. The
ROM bytes at the four approaches give terrain3 at (4,19)/(5,18), and impassable0 at (6,19)/(5,20).
The terrain3 cells form an isolated patch for an ordinary ground mover from (14,30). Victory can
seed a field visit from a real combat position even on a blocked field word; the fixed source
record and a supplied placement do not prove a normal way to get the first active member there.
Keep the exact marker and item. Test acquisition, full pack, held F179 and no duplicate via a
labeled controlled search seam, and separately test normal walking can't reach these cells.
F179 on rebuild opens the working block to `$D802`. No marker, item relocation or collision
change is warranted by this check.

## Battle29 encounter and actual consumers

**Confirmed:** pinned `spriteset29.asm` at `$1B5480..$1B55FC` declares 12/15/4/2
ally/enemy/region/point records. All 15 enemy placements carry item NOTHING, spawn STARTING,
initial activation filler 0 and secondary NONE / region15. Primary orders and commandsets
remain independent. Point0=(14,13), point1=(15,13); FollowEnemy uses a local enemy ordinal.
FollowTarget0 uses the live target. Regions0–3 are the four ordered source quadrilaterals,
not four spawns; sentinel15 leaves the individual actor unconditional when both regions are15.

| Ordinal / slot | Type | Position | Commandset | Primary / region |
| --- | --- | --- | --- | --- |
| 0 / 128 | Dark Knight21 | 14,13 | Leader14 | MoveTo0 / 15 |
| 1 / 129 | Orc Lord22 | 15,13 | Attacker3 (9) | MoveTo1 / 15 |
| 2 / 130 | Master Monk82 | 14,12 | Healer3 (2) | FollowEnemy0 / 15 |
| 3 / 131 | Worm20 | 11,14 | Attacker1 (6) | FollowTarget0 / 1 |
| 4 / 132 | Wizard72 | 15,14 | Attacker1 (6) | FollowTarget0 / 1 |
| 5 / 133 | Wyvern46 | 6,16 | Attacker1 (6) | FollowTarget0 / 2 |
| 6 / 134 | Wyvern46 | 25,17 | Attacker1 (6) | None / 3 |
| 7 / 135 | Orc Lord22 | 18,19 | Attacker1 (6) | FollowTarget0 / 3 |
| 8 / 136 | Master Monk82 | 19,19 | Healer3 (2) | FollowEnemy7 / 3 |
| 9 / 137 | Wizard72 | 11,21 | Attacker3 (9) | FollowEnemy11 / 0 |
| 10 / 138 | Master Monk82 | 11,22 | Healer3 (2) | FollowEnemy9 / 0 |
| 11 / 139 | Worm20 | 10,22 | Attacker1 (6) | FollowTarget0 / 0 |
| 12 / 140 | Worm20 | 19,27 | Attacker1 (6) | None / 15 |
| 13 / 141 | Worm20 | 20,27 | Attacker1 (6) | None / 15 |
| 14 / 142 | Wyvern46 | 6,29 | Attacker1 (6) | None / 15 |

Source commands are ordered as follows. Leader: point move5, attack2, heal3, support, move order2,
move3, Stay. Attacker3: move order3, attack3, heal2, support, move order4, move2, Stay.
Healer3: heal2, move order4, support, attack3, move2, Stay. Attacker1: attack1, heal1,
support, move1, Stay. The source-owned fallback/HP checks remain in
[SourceEnemyAi](../../src/Sf2.Remake.Domain/Gameplay/Sf2/SourceEnemyAi.cs),
[SourceMoveOrderAi](../../src/Sf2.Remake.Domain/Gameplay/Sf2/SourceMoveOrderAi.cs) and
[BattleActivationRules](../../src/Sf2.Remake.Domain/Battles/Rules/BattleActivationRules.cs).
The active implementation uses integer-projection SourceRegionGeometry and existing stand-by
and FollowEnemy liveness paths. This supersedes assuming the older geometry limitation from the research page.
A source activation row establishes neither the actual turn permutation nor a selected spell.

| Type / movement | HP/MP and loadout | AI bits / resistance | Physical critical, double, counter | Battle body/palette / field sprite |
| --- | --- | --- | --- | --- |
| Worm20 / stealth | 45/0, empty | priority2 / none | Poison 1/4, 1/32, 1/16 | 13/1 / 84 |
| Dark Knight21 / centaur | 50/0, Chrome Lance79 +31 ATT, empty spell slots | priority2 / none | 150% 1/4, 1/32, 1/16 | **3/2** / **85** |
| Orc Lord22 / regular | 46/13, Heavy Lance77 +23 ATT, Dispel1 | priority2, bit5 / none | 150% 1/8, 1/32, 1/16 | 10/2 / 86 |
| Wyvern46 / flying | 46/0, empty items, Flame1 | priority2, bits4+5 / ice weakness, major fire | Poison 1/4, 1/32, 1/16 | 26/0 / 110 |
| Wizard72 / mage | 37/37, Flail90 +19 ATT, Blaze1–3 | priority2, bit4 / minor fire | 150% 1/32, 1/32, 1/32 | 38/0 / 136 |
| Master Monk82 / healer | 47/39, Brass Knuckles28 +39 ATT, Heal1–4 and Dispel1 | priority3 / none | 125% 1/4, 1/8, 1/16 | 41/2 / 146 |

All four equipped weapons have range1 and no use spell. All six definitions use ENHANCED
spell power and initial status NONE. Packed maximum ranks are Flame17, Dispel6, Blaze139
and Heal192. The costs by rank are Flame0, Dispel5, Blaze2/6/10, Heal3/5/10/20.
Flame1 is fire, range1, radius0, power16, original effect selector12 and not silenced.
Blaze1–3 have range1–2, radii0/1/1, powers6/10/15. Heal has maximum ranges1/2/3/1,
radius0, powers15/15/30/full. Dispel is range1–2/radius1 and inflicts silence only through
the admitted status rules. No consumable is carried by these enemies. The pinned gold rows for Worm, Dark Knight, Orc
Lord, Wyvern, Wizard and Master Monk are 440/500/480/450/430/460. Ordinary action
rewards remain separate from leader cleanup. Spell books/MP,
equipment/stat refresh, poison, silence, reactions, and drop/kill/XP policy have existing
consumers exercised on previous admitted battles. A rank being available in a spell book
does not imply the AI will choose it from every legal position.

**Confirmed gaps:** [encounter writer](../../../src/sf2tool/remake_exploration_battles.py) and
[scene writer](../../../src/sf2tool/remake_battle_scene_content.py), including the field-death
selection, exclude 29. [Encounter pin](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs)
lacks its row. [BattleSceneContentReader](../../src/Sf2.Remake.Content/Scenarios/BattleSceneContentReader.cs)
lacks Dark Knight3/2; the other five pairs are admitted. The ROM table at `$1F914` verifies all
six. [PrivateBattleActionBindings](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleActionBindings.cs)
does not map the Dark Knight prowess expression
`CRITICAL150_1IN4|DOUBLE_1IN32|COUNTER_1IN16`; the existing Monk variant uses 1/16 double.
Add one finite binding and one exact profile to the current physical rule owner.
The other five source profiles and the declared move/spell/item expressions already have readers.
No checked source operand justifies a shared AI expansion. Managed preflight still needs to exercise
each commandset and the six initialized profiles with actual rules.

**Confirmed:** Battle29 has no neutral roster, no enemy-drop row, no half-EXP rule, and
`enemyleaderpresence` selects -1. Field-death and result cleanup must distinguish the 15 admitted
actors from the original 32-slot scan. The existing leader cleanup selects enemy0 and credits the
defined ally; leader death and terminal counts still need a real turn through action and field
result, including defeat priority on simultaneous exhaustion. Terrain data is the ROM range
`$1AFA74..$1AFBCA` and decodes to 2,304 cells of values 0,1,2,3,255 under current terrain reader
rules. These are neither the 32×38 display crop nor the 64×64 working layout.

## Scene, result and save boundaries

| Boundary | Current fit and remaining work |
| --- | --- |
| First before scene | Pinned `bbcs_29` loads Map0 with camera (10,28), rebuilds temporary scene entities, moves Bowie/Peter/Astral, loads shrine music, pans and uses three out/in mosaic cycles plus a local flash. The priest (128, sprite192) changes via Effect2 to Dark Knight85; four initially off-area actors move onstage. Dialogue2718–2730 has 13 speaker commands. Existing motion, portrait/text, camera, fade and effect operations lower this whole hook to 148 instructions, with zero native-call fallback. Verify replacement by actual LoadBattle, never reuse the temporary story slots as combatants. |
| Start and battle result | Start, defeated and after hooks all select `ms_Empty`. Fresh start sets F479 even on the empty hook. Leader death cleanup and the ordinary result tail still run. Victory heals eligible allies, returns to the live first active member's position/facing, processes the source join index0 and writes F429/F529. A held F529 skips the after body but still runs the return and join tail. Only actual case outcomes verify reward/custody and no duplicate join or drop. |
| Victory return | Reuse the default Rebuild through `ReturnBattleMap`, with battle scanning suppressed. Battle29 supplies no same-map CURRENT override. Rebuild replaces pre-battle/battle aliases with Map0 physical actors and applies held F840/F179 on the full source layout. Do not retain Battle28's equivalent-area preservation or introduce a second population source. An actual settled field visit can then record its updated working layout and established followers. |
| Defeat and paid retreat | Defeat restores Bowie and halves gold. Egress pays the selected spell cost and Wing consumes the selected item before return. Preserve F429 with F529 clear; clear it on completed entry, do not award completion or change F479. The registered live refuge normally supplies Map15(12,16) Up after its church record; an earlier valid refuge such as Map2 stays live. Use Map15 as the explicit route fallback when no live selection exists. Source also defines default coordinates for unmatched supplied map bytes, outside ordinary accepted refuge custody. |
| Door event | The first zone uses F801-clear wrapper → `cs_5E3C2` → F801 after script return. It calls live128/31/7/0, waits on movement/gestures and text2731–2759, reinstalls the 31→0 and 7→31 chain, copies six words, writes F840, then returns. The dialogue's Zalbard identity uses the off-area Chaos Wizard binding, with no Zalbard actor/portrait substitution. Most of this is already typed; one parenthesized flag-first expression `($8000+FOLLOWER_B)` fails numeric parsing. The existing actor-first form and waiting Peter form already lower; adapt the two exact forms at the existing scene operand owner, preserving moving versus waiting semantics. With that isolated operand resolved in memory, the complete scene lowers to 222 instructions, wrapper four, zero native-call fallback. |
| Changed flag pairs | Held801 skips even with840 clear. Held840 already copies away the two natural entry zone marks on Rebuild, so a held840/clear801 field visit can pass the opening without naturally posting the door event. An already-posted callback with clear801 would still run; it does not test840. Copy, F840, F801 and actual return to input remain distinct. Do not set801 on reload or normalize mismatched flags. |
| Save and Continue | Save only at current eligible field or battle boundaries, by existing product capture. V6 records layout delta, actor origins/aliases/action sources and logical view axes. It rejects in-flight scripts and non-equivalent battle-scene projection. Ordinary Rebuild should leave Map0's definition and actors admissible; continuous B scroll is excluded from finite view-wait predicates and stored in the existing axes. Verify real cold restore and recapture from open, settled field; compare layout words, followers and all register/custody state. Battle save uses the existing encounter/deployment snapshots, NewGame origin and Movement gate. F88 original suspension and old area recipes are outside scope. |

Reuse [BattleEntry](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs),
[BattleOutcome](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleOutcome.cs),
[MapTransfer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs),
[ProgramRunner](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs),
[FieldVisitSnapshot](../../src/Sf2.Remake.Application/Runtime/Persistence/FieldVisitSnapshot.cs),
[SettledFieldSnapshot](../../src/Sf2.Remake.Application/Runtime/Persistence/SettledFieldSnapshot.cs)
and [BattleSaveStory](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleSaveStory.cs).
Managed confirmation must also include save rejection while the door/win is still in flight
and field control after first Search, chapter notice, return to caves, and repeat/no-op paths.

## Presentation and catalog closure

**Confirmed at the Phase A baseline:** the sole Map0 area has main plane A, inclusive (0,0)..(31,37),
background start (32,0), x parallax B16/256, y parallax B256/256, y autoscroll B+1 and
layer255. [ExplorationViewRunner](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationViewRunner.cs)
rejects the 16 parallax multiplier (`field-view-profile`), even though its existing per-axis
scroll step already represents signed-byte +1. Allow this finite motion shape using the existing
fixed-point view. Scripted camera pan keeps B x tracked at 1/16 rate and B y autonomous.
For ordinary follow, [ExplorationPresentation](../../game/src/Exploration/ExplorationPresentation.cs)
currently selects logical origin only on a limited subset of views. Consume the actual rear
scroll without jumping the main view, breaking sprite/priority alignment or changing other
regions. The packed rear occupies x32–63 across all 64 source rows; when y crosses the storage
limit, sample the wrapped rear cell in both priority and pickup-occlusion paths. Keep the
foreground/collision source separate. Near 4K framing must not reveal the neighboring stored
plane or jump the rear by a row at wrap.

[BattleMapViewport](../../game/src/Battles/BattleMapViewport.cs) independently rejects the
same profile (`battlefield-map-plane-motion-unsupported`). It currently offsets fixed rear
layers by camera shift and does not advance rear source rows. Reuse existing battlefield tile
passes and frame/animation ticks for this profile's translated B origin and packed row wrap.
Keep battle targeting and main A crop unaffected. Battle origin is (0,0), so there is no relocated
crop, but F840's six field-copy words still need to reach the battle layout when that flag is
held. Current board uses immutable map.Layout, and applies chest render state only when the
battle search binding exists. Bind the **layout** effects of F840 and F179 through the existing
map-layout initialization semantics. The exterior chest title or field Search must not become
a battle Search action. Treat field/board scroll cadence as presentation, never an input wait
or reason to change a save format.

| Resource | Exact delta and reuse |
| --- | --- |
| Terrain and animation | Registered Map0 atlas and 505 blocks already exist. Palette0 with tilesets [5,255,40,41,42]; slot255 is absent. Canonical animation46 caches 32 tiles and alternates sources0/16 into target368–383 every20 ticks. 62 block identities reference that range, with 212 main-plane cells and no affected cells in the packed rear. Reuse the typed tile animation and nearest-neighbor Original fallback used by Tristan; no separate HD bank. Verify load palette and both animation phases. |
| Battle scene bank | Use existing complete donor ally/weapon/effect banks and preserve every bound entry by value. The source background19 and ground19 prepared files exist; new row selects it, not a bridge background. Dark Knight3/2 has a prepared body. Assemble six source enemy representations plus the existing field-death frame set. Knight and Orc use their own equipped attack values; enemy overlays are distinct from ally weapon frames. Flame, Blaze, Heal and Dispel already have effect families; keep any distinct selector/rank timings. Inspect actual body/animation bindings for all six and an Original fallback in HD settings. |
| Field sprites and portrait | Existing selected bindings include 84,86,110,136,141,146,175,192,209 and accepted party class sprites. Only85 (Dark Knight) and138 (Chaos Wizard) are missing for these bodies. Both use no portrait and dialogue bleep74; Priest192 uses portrait34 and bleep73, Astral209 portrait31 and bleep74. Peter's current sprite determines portrait7/48 and bleep72/73. Profiles permit the priest-to-devil speaker transition without a fictitious portrait43. |
| Music and SFX | The new cue is shrine music40; prepared looping command40/timer `$C5` WAV is 10,806,692 bytes and includes valid loop metadata. Reuse the current prepared mount and select it explicitly so the generic shrine→34 fallback cannot replace it. Battle Theme1 command34, warp89 (PSG noise), and dialogue72–74 (PSG tone3) have current bindings; fade-out `$FD` is control, not a sound bank. Verify real requested timer versus bound variant, fade/restart, migration from shrine→battle→shrine, and same-slot replacement on actual text. A source cue and prepared WAV do not establish playback or hearing fidelity. |
| EN / zh-CN | All 42 original IDs2718–2759 match registered translation sources and are absent from the selected zh-CN catalog. 423/412 and defeat363 are present; escape source274/275 also match the registered corpus and are absent from the selected field catalog. Determine their effective scope through the actual retreat panels (existing localized semantic UI versus source-raw replay) and append the pair only if the changed consumer requires it. Add the two missing enemy names21/22, retain20/46/72/82, item16 and ally names0/7, and check leader and NAME7 dynamic substitutions in both locales with an actual custom name. Add one deliberate bilingual doorstep notice using an unoccupied authored ID. Preserve every old catalog row/order and the separate opening/entry pair. |

## Proposed Phase B ownership and staged acceptance

Prefer one private successor based on the formal Tristan pair. Leave old media and all old world
rows byte-for-byte when transport permits, and compare decoded rows when the world container
changes. The expected mutations of predecessor rows are limited to Map35 warp rows10/11.
Keep a single selected gameplay/display pair for later independent release; rollback selects
both Tristan roles with their unchanged opening/entry and matching metadata. An exterior or
Battle29 slot needs the new pair.

| Exact proposed write path | Responsibility |
| --- | --- |
| `remake/docs/application/battle29-mitula-exterior.md` | Acceptance, fresh command, verified limits and eventual publication readback. |
| `src/sf2tool/remake_battle29_content.py` | One new bounded mount of the registered inputs, Map0, battle, Map35 rows and catalog closure. Reuse existing route, map, scene/animation and prepared audio helpers. |
| `src/sf2tool/remake_exploration_battles.py` | Add the exact Battle29 producer case, source count/identity, no new transport. |
| `src/sf2tool/remake_battle_scene_content.py` | Add Battle29 to existing build and field-death producer selection, preserve donor banks. |
| `src/sf2tool/remake_exploration_scene.py` | Bind the witnessed flag-first setDest expression at the existing operand boundary. |
| `src/sf2tool/verification_engine_paths.py` | Register the new private engine producer as one exact path in the current scope. |
| `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs` | Exact identity pins from verified producer outputs. |
| `remake/src/Sf2.Remake.Content/Scenarios/BattleSceneContentReader.cs` | Add Dark Knight3/2 to the existing body table. |
| `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleActionBindings.cs` and `remake/src/Sf2.Remake.Domain/Battles/State/EngineBattleState.cs` | One Dark Knight critical/double/counter binding and rule. |
| `remake/src/Sf2.Remake.Application/Runtime/Exploration/ExplorationViewRunner.cs` | Admit and test the bounded rear motion profile without widening validation to unrelated shapes. |
| `remake/game/src/Maps/WorldViewportLayout.cs`, `remake/game/src/Exploration/ExplorationPresentation.cs` and `remake/game/src/Exploration/ExplorationPresentation.Pickups.cs` | Share the rear layout sampling rule with foreground/sprite projection and occlusion. If touching the oversized presentation source, extract the affected sampling/draw responsibility without net growth under the source review rule. |
| `remake/game/src/Battles/BattleMapViewport.cs` and `remake/game/src/Battles/BattlefieldTerrain.cs` | Same motion profile and initial working layout on battle projection, preserving board tracking and existing target-following aperture. |
| `remake/tests/Sf2.Remake.Engine.Tests/Battle29RulesTests.cs` | Small behavior cases for the actual rule additions and regressions at engine boundaries; use actual consumer commands for the complete selected content. |

Two follow-on path decisions should be settled before allocating the Phase B writer. For the
working-layout path, reserve `remake/src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs`
only if needed to share flag-then-chest initialization with the adapter; it already owns the field
ordering. No write to battle Search, core AI, outcome, schema or save structure is currently
justified. For player-facing slot names, current Map0 and battle-29 would both return the generic
unknown place. To apply the accepted #2477 natural-landmark behavior through existing controls,
include `remake/game/src/Localization/SaveLocationNames.cs`,
`remake/game/src/Localization/GameText.Keys.cs`, `remake/game/localization/en.po`, and
`remake/game/localization/zh_CN.po` for one existing-style exterior key. Serialize ownership of
the producer registry, scene and projection owners, and locale keys against other topics.
No selection or publication writes belong to the implementation writer.

1. **Private producer and actual managed preflight.** Produce encounter, scene, and the successor
   once into a nonexistent directory with the registered source/import/ROM/retail/corpus inputs.
   Actual `OpeningNewGameReader`, display reader, and `GameSession` should admit all 30 encounters,
   all 60 maps, six enemy definitions over all 15 slots, map visuals and both languages. Make any
   required final fresh run from the committed producer. Preserve the prior candidate and classify
   exact changes before deciding what previous runtime receipts can still support.
2. **Managed playability.** Drive both cave rows, both F429 entry conditions, F479/529 changes,
   real Leader/Attacker/Healer decisions, region contact and true paid losses/retreats. Verify
   outcome resource receipts, first moved victory seed, independent F801/F840 pairs, Search and
   chest boundary, existing cave/town departures, and full v6/battle JSON capture/restore/recapture.
   Check the before-field cutscene, sprite waits, door callback return, continuous view stepping,
   and finite camera waits under ordinary/skip. Sample a protected save rejection while busy.
3. **Focused native evidence.** Use a disposable current product start admitted in advance.
   Group the runs by dependency: cave/before/first Movement and Battle Save; cold Battle Continue
   with real movement/attack/visible effects; one true leader-win return with enemies still alive;
   door, boundary, south return and field Save; cold field Continue with first successful step and
   Search. Pair default/played intro and representative normal/skip checks without a full replay
   matrix. Candidate projection checks read the actual two planes at standard and near-4K sizes,
   rear wrap, both animation phases, battle-to-field handoff, English/Chinese and fallback body,
   and actual audio starts/replacements. Use managed checks for independent loss/paid Wing/Egress
   unless a specific visual or input discrepancy needs a native witness.
4. **Review and later selection.** Keep compact failed and successful receipts. On the frozen
   exact head run the affected planner gates, compare selected input closures and scoped CI,
   and hand off for independent review. Formal publication uses the final paired candidate and
   exact role resolution, verifies the resulting real consumer after scratch is unavailable,
   and leaves a paired rollback. No phase here authorizes publishing ROM or private assets.

A single logical candidate should stay within 450 MiB from the 406,917,050-byte predecessor,
plus an existing 10.81 MB WAV, one scene within 8 MiB, map animation and small encounter/catalog
differences. Keep world production below 122 MiB against the 128 MiB reader cap, catalog below
256 KiB, and check actual closure sizes before any second fresh candidate. Allow 1.75 GiB
conservatively counted lane output including builds and two candidates and 64 MiB disposable
external saves/receipts, with 140 MiB independent allocation headroom for later publication.
The predecessor readers peaked at about 1.42 GiB; plan 2 GiB per producer/managed process and
3 GiB per native process, serial resource-heavy stages. Plan up to six ordinary native game
starts and two explicit recovery starts, last only with the coordinator's accepted failure
resolution. Freeze for reassessment if the first actual reader/board fails outside these
owners, the fixture cannot reach its declared state, or any size, memory or launch bound is
threatened. Evidence collection uses actions/states and compact receipt points.

## Reproduction and remaining limits

Load the checkout's `local/private-inputs.ps1` in the launching process. Run
`uv run --locked sf2 rom verify`, verify the pinned upstream HEAD, resolve the four selection
roles with `read_selection`, `debug_environment` and the Windows package's `inputs` with the
configured shared root, then check real paths within canonical media. Use `checked_canonical`,
`map_compiler`, `compile_routes` and `compile_maps` only in memory for Map0/35 and source
slot29. Register the existing shared program sources and `cs_beforebattle.asm`. Repeat the
door lowering with precisely the isolated operand substitution described above to expose
following instructions without changing either source. For the asset/terrain checks, join the
prepared Map0 layout/block index against canonical, decode the named Battle29 terrain range in
memory, and resolve body/speech rows from the fixed ROM/source tables. For finite routes, use
the active map area, original stair transition and collision predicates, stop on a matching
zone/warp, and compare the six-word door rectangle before/after the explicit copy. These checks
read the same finite data summarized in this owner without creating production content or a new
maintained verifier. Exact-head planner and selected CI cover this documentation change.

**Unknown:** natural original timing and reach, a normal route to the chest, whether any
unusual first-active victory placement makes a reachable chest approach, exact VDP/audio
behavior, all changed live party/alias states, and observed product scene, result, saved-board,
cold-visit, visual and first-use behavior. Phase A neither builds the candidate nor launches
the runtime. Historical comparison failures and prior slices' acceptance remain distinct.
