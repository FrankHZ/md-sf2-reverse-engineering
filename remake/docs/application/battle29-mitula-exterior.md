# Battle29 and Mitula shrine exterior

[Issue #2545](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2545) ·
[Phase B assignment](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2545#issuecomment-7294746759) ·
[Campaign scope](remaining-campaign-risk-baseline.md)

## Agreement and evidence

High rigor follows from the interaction between cave transfer, two presentation consumers of the
same area, ordinary battle and its result, field script state, and two forms of cold Continue.
The selected slice starts at either accepted Map35 cave-side stop, admits Map0 or Battle29
according to the live flags, and ends on the exterior side of the northern vestibule. After the
door scene, players should be able to walk and Search, attempt either northern exit and receive
a localized boundary message, or leave by either southern exit and continue into the caves.
Map1, Battle30, Taya, rain-state Tristan/Skreech, overworld Wing
[#2542](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2542), new UI and new HD art
remain outside this slice. The implementation and selected private pair are accepted within the bounded evidence below;
Map1/Battle30 remains the next mainline boundary.

**Confirmed:** the [accepted Tristan pair](tristan-first-visit-and-caves.md#formal-selected-pair)
at `523238d36e2d41f1748516939d00f7d3ee47c7b5` resolves `tristan-v1`,
`campaign-zh-cn-tristan-v1`, `hd-v1` and `witch-v1`. The production selection resolvers
resolve all 12 Debug bindings and 210 Windows delivery inputs (444,852,655 bytes).
That predecessor world has 59 maps, 1,429 programs, 4,272 English rows, and 29 encounters including the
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
Their then-current remake surveys predate several consumers used below. Original natural reach,
interrupted hardware sequences and exact hardware visuals/audio remain **Unknown**. The current
candidate admission and the bounded managed/native execution described below are **Confirmed**;
they do not close those original-hardware questions.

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
share a cell. The application and adapter compile using the existing package shapes. The actual
Map0 field and Battle29 board admit the same rear profile; the native field observation reports
B x at 1/16 tracking, autonomous B y, and `Scrolling=false` while the rear axis advances.
**Unknown:** original hardware equivalence and pixel-level fidelity. The running remake's actual
draw/source/frame projection across both animation phases and rear wrap is recorded below. The
[formal selected pair](#formal-selected-pair) now admits this exterior route.

The current packed-rear projection keeps the stored B columns under the legal
horizontal clip in field and battle. The Battle29 Search-selection replay checked
the before scene, board, post-victory door scene and ordinary follow at 1920×1080
and 3456×1944. It confirmed rear wrapping, animated tiles and the first ordinary
move after the door. The exact black area from the historical battle report remains
**Unknown**. [Battle29 left-edge evidence](../evidence/battle29-left-edge.md)

## Formal selected pair

The [selection](../content/metadata/selection.json) pairs `media/gameplay/battle29-v1` with
`media/display-catalog/campaign-zh-cn-battle29-v1`. Opening `hd-v1` and entry `witch-v1` are
unchanged. The producer recipe below deliberately starts from retained `tristan-v1` and
`campaign-zh-cn-tristan-v1`, not this successor.

**Confirmed:** all 188 gameplay members and the independent catalog match the accepted fresh
candidate byte for byte. The 182 unchanged members reuse immutable canonical predecessor files,
including the retained historical Fairy Woods catalog copy. The rewritten world, five added
dependencies and selected catalog are independent regular files: 133,911,001 newly allocated
bytes. No role directory contains a junction or symbolic link. All 12 Debug bindings and 215
Windows delivery inputs resolve within canonical media; delivery totals 463,347,875 bytes.
Relative to Tristan, five delivery keys are added and only the existing world/catalog payloads
change. The public role-relative projection has 2,896 data rows. All 2,466 predecessor texts and
209 names retain their values and order; the selected catalog contains 2,509 texts and 211 names.

With the producing task directory temporarily unavailable, `OpeningNewGameReader` and
`DisplayCatalogReader` accept the published inputs: 60 maps, 30 encounters including the separate
Battle01 root, and zero catalog diagnostics. `SaveRecordRestore` restores the original native
Battle29 product publication to battle control with 15 enemies. The original native field
publication restores and recaptures to exactly the same v6 wire bytes, then ordinary South moves
(14,30) to (14,31), Search returns 423/412 and ordinary input resumes. Both source save files
remain byte-identical. This is a published-input managed check, not a new native run or player
install; it does not supply the missing native population/projection observations recorded below.

For a read-only repeat, resolve the four roles with `python -m sf2tool.remake_media_selection`,
check their table with `python -m sf2tool.remake_media_metadata`, and supply the resolved world,
six opening inputs and main scene to `OpeningNewGameReader`. The existing
`Battle29RulesTests` own selected-world entry and current-format battle/field restore behaviors;
the retained native publication observations remain separately bounded below. Repeating these
checks does not allocate another media revision or change the selected files.

Rollback switches both roles to `tristan-v1` and `campaign-zh-cn-tristan-v1` with their matching
metadata table. Those retained inputs lack Map0/Battle29, so use a compatible earlier save;
rollback cannot restore a save made in this newly admitted area. Formal selection does not hot
update an already running host or constitute a Windows export, manual installation or human play
acceptance.

## Current private implementation and bounded evidence

The private producer mounts Map0, Battle29, Map35 route rows 10/11, seven new programs, 42 source
dialogue rows, two enemy names, one authored bilingual boundary row, animation 46 and prepared
music command 40 onto the selected Tristan package. It preserves the selected opening/entry and
all predecessor maps, setups, services, programs and scene-bank entries outside those explicit
mutations. The resulting candidate contains 60 maps, 29 numbered encounter rows plus the separate
Battle01 root, 2,509 texts, 211 names and no newly reached native-call program. `world.json` is
115,866,317 bytes, `world.zh-CN.json` is 250,092 bytes, `main-scenes.json` is 6,977,650 bytes, and
the complete candidate is 425,412,270 bytes. These remain below the 122 MiB world, 256 KiB
catalog, 8 MiB scene and 450 MiB candidate limits.

**Confirmed (managed actual consumers):** the production reader admits the real package and all
15 source enemy slots in order. `GameSession` executes the complete 148-instruction first scene,
reaches Battle29 Movement with 15 initialized enemy actors, applies the Dark Knight 3/2 body and
the 1/4 150% critical, 1/32 double, 1/16 counter profile, and writes F479. A controlled formal
victory returns to Map0(14,30), writes F529, clears F429, follows the legal door route, executes
the 222-instruction door body, sets F801/F840, delivers boundary text 60005, returns south, and
round-trips a settled natural-origin field snapshot through the current save wire with identical
working layout and story flags. The first ordinary South input and an empty Search with text
423/412 succeed after the detached restore. A separate actual-content case observes the live
battle music, captures the current Battle29 Movement state through the current battle-save wire,
detaches and restores it, then accepts an ordinary physical attack from an adjacent ally against
a one-HP Dark Knight. The mounted scene selects the Dark Knight 3/2 body, the leader dies while
the other 14 enemies remain alive, and the formal victory returns to Map0. Controlled
natural-origin setup and the one-HP enemy precondition only make the established persistence and
outcome gates finite; the capture/restore and action rules are not weakened.

**Confirmed (ten bounded native starts, independently accepted within the limits below):** a partial first start
observed the real first scene before its launcher lifetime ended. A full start reached Battle29
Movement with all 15 enemy slots. A controlled auto-victory followed the formal result path back
to Map0(14,30), with F479/F529 and without F429. Another start executed the door, delivered the
northern boundary, and followed the legal reverse route to Map35(15,23). A deliberately invalid
chest-adjacent start was rejected as `map-entry-position`, matching the finite collision result
rather than proving item acquisition. The final start performed legal empty Search at Map0(14,13):
it exposed `FieldSearchWait` with text 423/412, preserved F529/F801/F840 without writing F179, and
returned to ordinary field input. Actual audio receipts show shrine command40/timer `$C5`, battle
command34/timer `$BD`, and command40 restart, with loop [1,351,199, 2,701,662), no delivery skip and
no audio error. No screenshot or player/maintenance save was used.

Starts 7–9 close the two product persistence edges without describing the controlled setup as a
natural playthrough. Start 7 admitted a reader/restorer-validated NewGame-origin Battle29 Movement
seed with the Dark Knight at one HP, then the product host published a 49,698-byte battle save
(`ED6C9F...7295E`) and exited. Start 8 cold-loaded that exact publication, accepted Chester's
ordinary adjacent physical attack, and mounted the actual scene with Dark Knight body3/palette2.
The one-point hit killed enemy0 while the other 14 enemies remained alive; the ordinary result path
returned to settled Map0(14,30). Before the attack, the mounted board reported its real 1920×1080
draw/source/frame projection at phases 0 and 1, including animated block44/word370 selecting two
textures, and BackgroundLow crossed source row63→0 under the normal runtime clock. The product host
then published a 15,198-byte field save (`03FECB...E9AE`) and exited. Start 9 cold-loaded that exact
field publication; flags, 30 party records, gold, item custody, party lists, logical area and all
sixteen normalized layout chunks matched the pre-save field state. An ordinary South input moved
(14,30)→(14,31), empty Search exposed `FieldSearchWait` with texts423/412, and the field returned to
ordinary input before a normal Save and Quit. The product publication wire contains its map
population source, and the existing decoder plus managed restore boundary own that field, but the
native debug state does not expose it: both retained receipts have a null `populationSource`.
Likewise the pre-save receipt has a camera projection while the initial cold receipt has null, so
neither population-source equality nor cold camera-projection equality is a native observation.

The requested 3840×2160 start did not yield a near-4K client: the hidden host reported 1600×900 and
the legal internal board viewport remained 1920×1080. That exact failed request remains retained;
the supported representative large-viewport observation is recorded in start 10 below. A natural
unmodified full combat route to the leader kill, pixel-level fidelity and normal chest access remain
Unknown.
All ten starts, including failures, remain evidence for independent review rather than main-gate
acceptance.

The first tenth-start fit preflight used a DPI-unaware query and incorrectly reported logical usable
work areas of 1793×1080 and 960×1667. A main-gate reproduction changed only one temporary Python
thread to Per-Monitor-Aware-V2, then restored it; it reported the physical usable areas as
3586×2160 and 2160×3750. The requested 3456×1944 client plus the measured 26×71 decorations fits
the first physical area, explaining why 3840×2160 fell back while this request did not. No global
DPI context, display setting or product window rule changed.

Start 10 cold-loaded the same start-7 product battle publication and read back an actual 3456×1944
client and 3456×1944 mounted battle viewport before continuing. At the same saved board position,
the visible local region became (0,516,3072,1944); the BackgroundLow (B) and ForegroundLow (A)
layers reported 11,232 and 9,603 draws, and animated block44/word370 selected distinct textures at
phases 0 and 1. The already-proven ordinary attack killed enemy0 with the other 14 enemies alive and
returned to Map0(14,30). The actual large field projection used legal screen
(192,0,3072,1944), with 5,642 background, 4,875 foreground and 108 foreground-high draws. One
ordinary South input moved to (14,31), advancing draw sequence1609→1647 while the terrain phase
changed 1→0. The process exited through the ordinary Quit route and released port42545; no eleventh
start occurred. Its wall lifetime was 215.509 seconds, exceeding the authorized 180-second bound
because the first attack observer was started before the attack command and waited at Movement.
Preserve that execution-budget failure for independent acceptance; it does not become a passed
resource gate merely because the requested product observations completed.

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

**Confirmed:** the encounter and scene writers now include 29, including field-death selection;
the encounter reader pins the exact generated rows, and the scene reader admits Dark Knight3/2.
The physical binding maps only the witnessed
`CRITICAL150_1IN4|DOUBLE_1IN32|COUNTER_1IN16` expression to one exact existing-rule profile.
The other five source profiles and the declared move/spell/item expressions continue through
their existing readers. No shared AI expansion was needed. The actual package reader and
`GameSession` initialization exercise all six definitions over all 15 enemy slots; representative
Leader, Attacker and Healer legality remains owned by the existing Source AI behavior tests rather
than a replay of every possible decision.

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

## Phase B ownership and acceptance boundary

The implementation produces one private successor based on the formal Tristan pair. It leaves old media and all old world
rows byte-for-byte when transport permits, and compare decoded rows when the world container
changes. The expected mutations of predecessor rows are limited to Map35 warp rows10/11.
Keep a single selected gameplay/display pair for later independent release; rollback selects
both Tristan roles with their unchanged opening/entry and matching metadata. An exterior or
Battle29 slot needs the new pair.

| Exact write path | Responsibility |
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

The working-layout implementation reuses the existing field ordering and shares only its
flag-then-chest initialization; it does not add a second layout authority. No write to battle
Search, core AI, outcome, schema or save structure was required. Player-facing Map0 and battle-29
slot names use one existing-style exterior landmark through
`remake/game/src/Localization/SaveLocationNames.cs`,
`remake/game/src/Localization/GameText.Keys.cs`, `remake/game/localization/en.po`, and
`remake/game/localization/zh_CN.po`. Serialize ownership of the producer registry, scene and
projection owners, and locale keys against other topics.
No selection or publication writes belong to the implementation writer.

1. **Private producer and actual managed preflight.** Encounter, scene and successor production use
   registered read-only source/import/ROM/retail/corpus inputs and a previously nonexistent output.
   The actual reader, display catalog and `GameSession` admit the 60-map/30-root encounter closure,
   all 15 enemy slots, visuals and both locales. The final handoff requires a fresh output from the
   committed producer and exact per-file comparison with the first candidate.
2. **Managed playability.** Actual consumer checks own the complete intro, Battle29 initialization,
   formal win return, door callback, boundary, south input, working-layout flag order and settled
   field save-wire restore followed by movement and Search. The actual Battle29 Movement state also
   round-trips through the current battle-save wire before an ordinary controlled leader attack and
   formal result. Existing generic behavior tests continue to own paid loss/retreat, Source AI
   legality, busy-save rejection and persistence schema; this slice does not duplicate them.
3. **Focused native correction.** The six earlier starts remain preliminary receipts, including the
   retained invalid chest start. Authorized starts 7–9 completed both product Save → process exit →
   cold Continue edges, the controlled ordinary leader attack and scene, the other-14-enemies-live
   check, settled field publication, field-state comparison, movement and Search. Start 8 also
   sampled actual mounted-board draw/source/frame state at both runtime phases and across packed
   rear-row wrap. The authorized resolution option preserved the 1920×1080 default and rejected
   invalid dimensions, but the 3840×2160 request produced only a 1600×900 client with the same
   1920×1080 internal viewport, so it remains a retained negative result. Conditional start 10 used
   a DPI-aware physical-screen preflight and obtained the actual 3456×1944 battle and field
   projections, both battle phases and a field movement. Its 215.509-second wall lifetime exceeded
   the authorized 180 seconds, so the evidence and resource failure both remain for independent
   acceptance.
4. **Review and later selection.** Keep compact failed and successful receipts. On the frozen exact
   head run dependency-selected gates and hand off for independent review. Formal publication uses
   the final paired candidate and exact role resolution, verifies the real consumer after scratch
   is unavailable, and leaves a paired rollback. No phase here authorizes publishing ROM or private
   assets.

A single logical candidate should stay within 450 MiB from the 406,917,050-byte predecessor,
plus an existing 10.81 MB WAV, one scene within 8 MiB, map animation and small encounter/catalog
differences. Keep world production below 122 MiB against the 128 MiB reader cap, catalog below
256 KiB, and check actual closure sizes before any second fresh candidate. Allow 1.75 GiB
conservatively counted lane output including builds and two candidates and 64 MiB disposable
external saves/receipts, with 140 MiB independent allocation headroom for later publication.
The predecessor readers peaked at about 1.42 GiB; producer/managed work keeps the 2 GiB process
budget and native work keeps the 3 GiB process budget, with resource-heavy stages serialized.
Ten native starts have been consumed; no eleventh start is authorized. The tenth produced the actual
larger shared field/battle viewport evidence above but exceeded its 180-second wall-time allocation,
so independent review still owns whether that observation is acceptable. Evidence collection used
actions/states and compact receipt points.

## Reproduction and remaining limits

Load the checkout's `local/private-inputs.ps1` in the launching process. Run
`uv run --locked sf2 rom verify`, verify the pinned upstream HEAD, and resolve the selected
Tristan gameplay/catalog pair plus registered canonical, ROM, corpus, names, map library,
prepared asset/audio roots and asset manifest. Build the encounter and scene into isolated
directories, then run:

```powershell
uv run --locked --with pillow==11.3.0 python -m sf2tool.remake_battle29_content `
  --base <selected-tristan-package> --upstream <pinned-sf2disasm> `
  --canonical <registered-canonical-map-export> --rom <registered-usa-rom> `
  --encounter <battle29-encounter-output> --scene <battle29-scene-output> `
  --catalog <selected-zh-cn-catalog> --corpus <registered-corpus> `
  --names <registered-names> --output <new-output> `
  --asset-root <selected-assets> --audio-root <prepared-audio> `
  --map-library <registered-map-library> --asset-manifest <selected-asset-manifest>
```

The producer rejects an existing output, verifies registered identities and enforces the size and
native-call boundaries above. Admission uses the actual content reader and `GameSession`, not a
producer self-test. Native reproduction points `SF2_PRIVATE_EXPLORATION_CONTENT`,
`SF2_PRIVATE_BATTLE_SCENE_CONTENT` and `SF2_DISPLAY_CATALOG` at the isolated candidate and launches
`remake/tools/debug_dev.py --campaign-field` or `--save <publication>` on port 42545 with a fresh
external run directory.
The background launcher accepts `--resolution WIDTHxHEIGHT` (default 1920×1080). At a battle input,
`observe terrain` returns the existing mounted `BattleMapViewport.ReadTerrainJson()` draw/source/frame
state through the same opt-in localhost debug boundary as `observe scene`; it does not advance time or
alter the session.
No screenshot is part of acceptance. Exact-head planning and selected CI cover the tracked change.

**Unknown:** natural original timing and reach, a normal route to the chest, whether an unusual
first-active victory placement makes a reachable chest approach, exact VDP/audio fidelity, a
natural unmodified full-combat route to the leader kill, pixel-level fidelity, and
every possible party/alias state. Historical comparison failures and prior slices' acceptance
remain distinct.
