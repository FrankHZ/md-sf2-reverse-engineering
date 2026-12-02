# Battle30–32 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle30-32-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

## Comparison setup

Compare numbered slots 29 through 32 at first fresh entry in US retail Normal.
The shrine interior follows the exterior, restored Pacalon follows Mitula's rescue,
and the road to Moun follows Pacalon. Actual entry depends on the story and map
conditions in the linked research owners.

**Confirmed.** Count living enemy placements before scene-driven changes. “New” means
a type absent from the previous slot's living roster. HP / ATT / DEF uses final Normal
ATT after difficulty and equipment. Battle30's hidden row is separate. Battle32 uses
the coherent fresh case in which Jaro is still unjoined.
[Normal ATT and roster convention](battle27-29-interest.md#comparison-setup)

**Inferred comparison levels.** Use the [lower weighted median and EXP taper](battle-growth-baseline.md#use-the-two-comparison-levels).
List the leaders separately. Keep Battle30's lone Lv28 Master Monk in the ordinary group,
just one level above the nine Lv27 enemies. List Battle31's lone Lv30 Necromancer separately,
two levels above the group's Lv28 ceiling. In Battle32, the two Lv30 Necromancers are part
of the nine Lv30 ordinary enemies. Jaro is separate because of his scripted side change.
The highest ordinary enemy in each row gives 10 base kill EXP at the higher sample.
Battle31's Necromancer gives 30 there and reaches the 10 bracket at effective Lv36.

| Battle | Ordinary enemy levels by count | Separate enemies | Effective `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 30 | Lv15 ×1, Lv26 ×3, Lv27 ×9, Lv28 ×1 | Lv40 Zalbard (leader) | 27 / 34 |
| 31 | Lv23 ×1, Lv27 ×10, Lv28 ×2 | Lv29 Devil Soldier (leader), Lv30 Necromancer | 27 / 34 |
| 32 | Lv28 ×2, Lv29 ×3, Lv30 ×9 | Lv30 Bow Master (leader), Lv12 enemy Jaro | 30 / 36 |

Use active, living Hero Bowie with an ordinary Church promotion at Swordsman displayed
Lv20 and the baseline's projected inherited stats. Add cumulative Hero growth at displayed
Lv7/14 for effective Lv27/34 and Lv10/16 for effective Lv30/36. Keep the Great Sword
(+29 ATT, Hero eligible) purchased from Pacalon's weapon counter, zero-based index 10.
The counter sells it on the drought-state visit and after the rain returns. This is an
assumed purchase. The lower samples know `EGRESS` and `BOLT 1`, and the higher samples
have `BOLT 2` from effective Lv31.
[Promotion and spell learning](battle-growth-baseline.md#two-ordinary-promotion-samples) ·
[Pacalon stock](../../../research/chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md#shop-catalogs-and-priest-boundary)

## Battle30 compared with Battle29

**Confirmed.** Mitula's inner shrine replaces the exterior leader with Zalbard and
introduces flying ice casters while keeping the leader-clear rule.

| Change | First-visit facts |
| --- | --- |
| Roster | **15 → 15** live enemies. New **4/15** (27%): Zalbard, one Gargoyle and two Harpy Queens. The other eleven are five Dark Knights, two Orc Lords, two Wizards, one Master Monk and one Wyvern. Worms leave. Harpy Queens have **53 / 81 / 39** and a silence critical. |
| Magic and boss | Zalbard has **80 / 91 / 50**, 65 MP and two turn entries per round. He learns enhanced `BOLT 2` (15 MP, range 1–3, radius 2). It can deal **16–20** noncritical damage per lightning-neutral target. The attack selector can admit it with enough MP and a reachable target. Each 20-MP Harpy Queen learns enhanced `FREEZE 2` (7 MP, range 1–2, radius 1), for **13–15** noncritical damage per ice-neutral target. |
| Hidden row and victory | A third Harpy Queen is declared in a hidden slot with a Mithril operand. It starts off-field with 0 HP. Both region triggers are absent, so normal spawn admission rejects it in the unchanged fresh state. The Mithril drop needs that enemy to actually hold it and a qualifying action kill. Zalbard's defeat with Bowie alive can clear the remaining living enemies. |
| Terrain | The 24×34 Map1 crop uses the fixed shrine-interior background and its own battle terrain. The party templates start south of Zalbard's group. Four regions gate selected enemies. |

[Formation, Zalbard and shrine](../../../research/chapters/northern-travel-mitula/battle30-initialization-and-opening.md) ·
[Hidden spawn and turns](../../../research/chapters/northern-travel-mitula/battle30-activation-and-first-turn-dispatch.md) ·
[Victory and Mithril](../../../research/chapters/northern-travel-mitula/battle30-outcomes-and-mitula-scene.md)

## Battle31 compared with Battle30

**Confirmed.** Restored Pacalon replaces the boss's wide lightning attack with more
ice casters and a heavily armed Devil Soldier.

| Change | First-visit facts |
| --- | --- |
| Roster | **15 → 15**, all initially alive. New **3/15** (20%): Devil Soldier, Dark Bishop and Necromancer. The other twelve are four Harpy Queens, three Dark Knights, three Orc Lords and two Master Monks. The Devil Soldier has **60 / 84 / 48** with a Great Axe. Zalbard, the Gargoyle, Wizards and Wyvern leave. |
| Magic | Four Harpy Queens carry `FREEZE 2`. The Necromancer has **47 / 75 / 44**, 42 MP and enhanced `FREEZE 3` (12 MP, range 1–3, radius 1), for **18–22** noncritical damage per ice-neutral target. The Dark Bishop restores `AURA 1` and `BLAST 3`. The Devil Soldier's learned `BOOST 2` fails the ordinary support filter. |
| Clear and Frayja | Defeating the Devil Soldier with Bowie alive can clear the field. Victory also follows when the living on-field enemy count reaches zero with Bowie alive. Frayja follows from the castle sequence and appears in the opening. This grants neither combat membership nor a new join on victory. His formal join is in the later Battle33 opening. |
| Terrain | Map2 uses a 48×32 crop, town background and separate terrain, with four activation regions. The fresh party formation is separate from the temporary opening scene. |

[Pacalon and enemy formation](../../../research/chapters/northern-travel-mitula/battle31-initialization-and-opening.md) ·
[Clear and return](../../../research/chapters/northern-travel-mitula/battle31-outcomes-and-battle32-admission.md) ·
[Frayja following](../../../research/chapters/northern-travel-mitula/pacalon-return-frayja-and-battle31-admission.md#independent-state-lifetimes-and-interrupted-prefixes) ·
[Later recruitment](../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md)

## Battle32 compared with Battle31

**Confirmed.** The road trades Harpy Queens for Pegasus Knights and adds a ranged leader
and a region-triggered defection.

| Change | First-visit facts |
| --- | --- |
| Roster | **15 → 16** enemies before conversion. New **9/16** (56%): Bow Master, four Pegasus Knights, three Cerberus and enemy Jaro. The other seven are three Devil Soldiers, two Necromancers and two Master Monks. Bow Master is **46 / 87 / 53** with Assault Shell range 2–3. Pegasus Knight is **65 / 81 / 37** with an adjacent Chrome Lance. |
| Magic | The two Necromancers retain `FREEZE 3`. Master Monks keep `HEAL 4` and `DISPEL 1`. Cerberus has **51 / 87 / 44** and the same enhanced 0-MP `FLAME 1` used by the earlier Wyverns. |
| Jaro and victory | With the shared scene latch clear, either activated region 0 or 1 can admit the defection. When the fresh conversion completes, enemy Jaro leaves the counted field and ally Jaro takes the position with his own HP and stats. He joins and becomes active under AI control. The other fifteen original enemies remain if otherwise untouched. Defeating Bow Master with Bowie alive can trigger leader cleanup even without the conversion. The complete first-victory scene formally joins Jaro, clears his AI control and leaves him in reserve. |
| Terrain | Map74 uses the same 32×48 crop at (2,16) as Battle27, and slot32's terrain pointer also selects BattleTerrain27. Battle32 has a different formation, two region shapes and the defection scene. The fresh ally templates start outside both regions. Already-joined or resumed states can retain the old enemy slot, so they do not imply the fresh count. |

[Enemy definitions and shared terrain](../../../research/chapters/moun-nazca-grans/battle32-initialization-and-opening.md) ·
[Region admission and conversion](../../../research/chapters/moun-nazca-grans/battle32-activation-jaro-and-first-turn-dispatch.md) ·
[Victory and Jaro's join](../../../research/chapters/moun-nazca-grans/battle32-outcomes-and-moun-entry.md)

## Two-level strength comparison

**Inferred.** Physical rows use landed ordinary singles at effective 0% defender land
effect. Spell damage uses the named rank and elemental resistance. Hit counts start at
full HP and omit criticals, follow-ups, status and healing.
[Physical resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Spell resolution](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| Battle and matchup | `L_ref` | `L_grind` |
| --- | --- | --- |
| 30–31 Bowie (HP / ATT / DEF) | `HERO` Lv7 · 54 / 63 / 39 | `HERO` Lv14 · 69 / 70 / 55 |
| 30 Bowie → Zalbard | 11–13 damage · 7–8 hits | 16–20 damage · 4–5 hits |
| 30 Zalbard → Bowie, physical | 40–52 damage · 2 hits | 28–36 damage · 2–3 hits |
| 30 Zalbard `BOLT 2` → lightning-neutral Bowie | 16–20 per hit · 3–4 hits | 16–20 per hit · 4–5 hits |
| 31 Bowie → Devil Soldier | 13–15 damage · 4–5 hits | 18–22 damage · 3–4 hits |
| 32 Bowie (HP / ATT / DEF) | `HERO` Lv10 · 61 / 66 / 46 | `HERO` Lv16 · 73 / 72 / 60 |
| 32 Bow Master → Bowie | 31–41 damage · 2 hits | 21–27 damage · 3–4 hits |
| 32 Bowie → Bow Master | 11–13 damage · 4–5 hits | 15–19 damage · 3–4 hits |

Higher DEF reduces Zalbard's physical damage while his lightning keeps the same damage
range. At the higher sample, Bow Master still needs only 3–4 landed shots to fell Bowie.
Its range 2–3 reaches farther than the Devil Soldier's adjacent axe.

**Unknown.** Natural arrival levels, rolled growth, purchases, routes through each
field, terrain at contact, actual casts and turn order remain open. In Battle32, these
samples precede conversion and say nothing about a particular playthrough's trigger timing.

## Source notes

Original source is pinned to SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.
The linked research owners retain USA retail provenance.

| Check | Pinned source |
| --- | --- |
| Roster, terrain and victory | `spriteset30.asm` through `spriteset32.asm`, `enemydefs.asm`, `battlemapcoords.asm`, `terrainentries.asm`, `custombackgrounds.asm`, `enemyleaderpresence.asm` and `CountRemainingCombatants`. |
| Special actors and spells | `PopulateEnemySpawns`, `GenerateBattleTurnOrder`, `regionactivatedcutscenes.asm`, `rbcs_battle32`, `csub_JaroJoinForce`, `abcs_battle32`, `spelldefs.asm` and `AdjustSpellPower`. |
| Equipment and growth | `Map2_EntityEvent7`, `shopinventories.asm` index 10, `itemdefs.asm` 28/39/49/64/79, `allystats00.asm` and `growthcurves.asm`. Hero Lv7/10/14/16 linear numerators are 52/79/114/132. |
