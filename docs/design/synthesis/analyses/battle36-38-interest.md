# Battle36–38 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle36-38-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

## Comparison setup

**Confirmed.** Compare the first-entry rosters in US retail Normal. “New” means a
type absent from the preceding opening roster. Counts include leaders and living
special units, with hidden placements listed separately. Enemy HP / ATT / DEF
uses current ATT and DEF after difficulty and equipment. Battle37 has its own
admission and can open before Battle36 is cleared, so 37 versus 36 compares the
numbered encounters. The Battle38 approach checks Battle37 completion.
[Battle35 baseline](battle33-35-interest.md#battle35-compared-with-battle34) ·
[Battle36 and separate Battle37 admission](../../../research/chapters/moun-nazca-grans/roft-to-galam-and-battle36-admission.md#default-zone-request-widths-and-independent-battle37-admission) ·
[Battle38 admission](../../../research/chapters/moun-nazca-grans/granseal-overworld-return-and-battle38-admission.md)

**Inferred.** For the comparison, use the lower median of the ordinary living
enemies for `L_ref` and their highest level +6 for `L_grind`. This gives the last
nonzero base kill-EXP bracket against that ordinary maximum. Battle36's eight
stationary, Lv40 laser units are kept separate so that the levels describe the
mobile opposition. The flowers still count toward the opening roster.
[Level and EXP method](battle-growth-baseline.md#use-the-two-comparison-levels)

| Battle | Ordinary opening levels by count | Separate enemies | Effective `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 36 | Lv32 ×4, Lv33 ×4, Lv36 ×3 | Lv33 Executioner, Lv40 Prism Flower ×8 | 33 / 42 |
| 37 | Lv33 ×5, Lv35 ×6, Lv36 ×4, Lv38 ×2 | Lv60 Red Baron | 35 / 44 |
| 38 | Lv35 ×2, Lv36 ×3, Lv38 ×5 | Lv70 Geshp, Lv38 Burst Rock ×9 (hidden) | 36 / 44 |

Use living, active Bowie with ordinary Church promotion from Swordsman Lv20 to
Hero. The inherited HP / MP / ATT / DEF projection is 42 / 14 / 28 / 25. Add
cumulative Hero growth at the displayed level. Effective EXP level is displayed
level +20. Hold an equipped Great Sword (+29 ATT) across both levels and all
three encounters. Pacalon's weapon counter sells it before these battles.
An optional Battle Sword (+35 ATT) comparison for Battle37 assumes Bowie has
obtained and equipped it after Battle36's conditional drop.
[Promotion and spell learning](battle-growth-baseline.md#two-ordinary-promotion-samples) ·
[Pacalon weapon stock](../../../research/chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md#shop-catalogs-and-priest-boundary) ·
[Battle Sword drop](../../../research/chapters/moun-nazca-grans/battle36-outcomes-and-galam-return.md#battle-sword-actual-inventory-drop-bit-and-delivery)

## Battle36 compared with Battle35

**Confirmed.** The opening goes **13 → 20** live. The eight Prism Flowers and
the Executioner are new (**9/20**). All eleven mobile nonleaders are returning
types. Bow Riders increase from one to four, with the same **61 / 95 / 55**
and range 2–3. Chaos Wizard keeps `BLAZE 4`. The five hidden Mud Men from
Battle35 give way to eight flowers already on the field, each with
**62 / 20 / 55**, 0 MP and 0 MOV.

Each flower has a fixed cardinal direction keyed to its battle slot. The firing
decision checks for an eligible ally on that ray. When the laser actually
executes, it rebuilds the ray with eligible units of both sides, so an enemy
can be hit too. Occupied squares and terrain do not stop it. Its line uses the
48×48 battlefield grid beyond the visible crop. Base 16 becomes **12–16** with
ordinary variance. None of the twelve declared opening ally positions is on a
ray. That setup says where the lines start, before any units move.

Map53 uses a 28×32 crop at (0,0), terrain 36 and a swamp battle background.
Battle35 had a 48×32 outdoor crop and region-gated Mud Men. Bowie alive and
the Executioner down can clear the remaining enemies. Geshp appears in the
scene. The Executioner's Battle Sword has a separate action-side drop check.
[Opening roster and terrain](../../../research/chapters/moun-nazca-grans/battle36-initialization-and-opening.md) ·
[Laser decision and damage](../../../research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md) ·
[Executioner clear and return](../../../research/chapters/moun-nazca-grans/battle36-outcomes-and-galam-return.md)

## Battle37 compared with Battle36

**Confirmed.** The opening goes **20 → 18** live. Red Baron, two Evil Bishops,
four Hell Hounds and two Minotaurs are new (**9/18**, or **8/17** among
nonleaders). The Executioner returns as a regular enemy. The four Bow Riders
and the Chaos Wizard's `BLAZE 4` threat carry over, with two Chaos Wizards now
on the field. The bishops have `AURA 2` (11 MP, radius 2) and `BLAST 3`
(8 MP) in their spell lists. The Hell Hounds add adjacent, 0-MP `FLAME 2`.

Lv60 Red Baron has **150 / 102 / 54**, compared with the Executioner's
**64 / 92 / 46**. His equipped Dark Sword adds 50 ATT, subtracts 5 DEF and
can supply `DESOUL 1` as an attack item when the AI finds a valid use. His
learned spell slots are empty. The speed byte gives him two turn-order entries.
His separate prowess has eligible 1/4 rolls for a +25% physical critical,
double attack and counter.

Map77 has a 48×32 crop at (16,32) with terrain 37 and an outdoor battle
background. The spread-out formation uses activation regions, with Red Baron
at the far end from the opening allies. Red Baron down and Bowie alive can
clear the remaining enemies. The battle has no entry in the item-drop table.
The first victory reveals Lemon in a scene. Recruitment happens through a
separate later event such as the Yeel route after Chaz joins.
[Opening roster and equipment](../../../research/chapters/moun-nazca-grans/battle37-initialization-and-opening.md) ·
[Regions and extra turn](../../../research/chapters/moun-nazca-grans/battle37-activation-and-first-turn-dispatch.md) ·
[Leader clear, drops and scene](../../../research/chapters/moun-nazca-grans/battle37-outcomes-and-lemon-aftermath.md) ·
[Yeel recruitment](../../../research/chapters/moun-nazca-grans/late-yeel-chaz-and-lemon-recruitment.md#chaz-join-lemon-join-and-changed-party-states)

## Battle38 compared with Battle37

**Confirmed.** The opening goes **18 → 11** live. Geshp, two Dark Gunners,
two White Dragons and a Cyclops are new (**6/11**, or **5/10** among
nonleaders). Dark Gunners have **60 / 97 / 56** with Buster Shot at range
2–3. White Dragons have **66 / 106 / 50** and adjacent, 0-MP `SNOW 1`.
Lv70 Geshp has **180 / 116 / 51**, two turn-order entries and 120 MP.
His learned `FREEZE 4` costs 12 MP and reaches one target at range 1–3.

Map66 uses a 32×32 crop at (17,0), terrain 38 and an outdoor battle background.
Nine Burst Rocks start off-field at 0 HP. Three region flags can each admit a
group of three when the slots are still uninitialized and their spawn squares
are clear. An occupied square can delay a rock into a later check. Once placed
it has **45 / 0 / 60** and 4 MOV, with a special explosion decision in place of
its listed ordinary commandset. Either side can supply a target for the
decision. The explosion hits occupied squares at Manhattan distance 1–2 from
the rock, excluding the center. It deals **14–18** to ordinary targets and
**18** to other rocks on the ordinary non-counter path. A lethal rock hit can
register an immediate explosion only if the rock is last in the sorted target
list. A crowded blast can kill more than one rock with only one further
explosion registered.

Geshp down and Bowie alive can sweep remaining enemies. Hidden rocks still
off-field at 0 HP do not hold the battle open. Buster Shot has a conditional
drop from one of the two Dark Gunners (slot 9, enemy ID 137). Leader cleanup
can sweep it off the field without a drop.
[Opening roster and terrain](../../../research/chapters/moun-nazca-grans/battle38-initialization-and-opening.md) ·
[Rock activation and Geshp's turns](../../../research/chapters/moun-nazca-grans/battle38-activation-and-first-turn-dispatch.md) ·
[Explosion geometry and reaction](../../../research/chapters/moun-nazca-grans/battle38-burst-rock-explosion.md) ·
[Leader clear and Buster Shot drop](../../../research/chapters/moun-nazca-grans/battle38-outcomes-and-geshp-aftermath.md)

## Two-level strength comparison

**Inferred.** One landed physical hit uses effective 0% defender land effect.
Spell and special-action rows use ordinary damage, with neutral ice resistance
for `FREEZE 4`. Hit counts start at full HP and omit healing, criticals, extra
attacks and counters. For example, Red Baron against Lv15 Hero starts at
102 − 58 = 44 damage, and each of two rolls can subtract up to 5.
[Physical math](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Spell math](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| Battle and matchup | `L_ref` | `L_grind` |
| --- | --- | --- |
| 36 Bowie (HP / MP / ATT / DEF, learned BOLT) | `HERO` Lv13 · 67 / 18 / 69 / 53 · `BOLT 2` | `HERO` Lv22 · 85 / 21 / 78 / 74 · `BOLT 3` |
| 36 Bow Rider → Bowie | 32–42 damage · 2–3 hits | 17–21 damage · 5 hits |
| 36 Prism Flower laser → Bowie | 12–16 damage · 5–6 hits | 12–16 damage · 6–8 hits |
| 37 Bowie (HP / MP / ATT / DEF, learned BOLT) | `HERO` Lv15 · 71 / 19 / 71 / 58 · `BOLT 2` | `HERO` Lv24 · 90 / 21 / 80 / 79 · `BOLT 3` |
| 37 Red Baron → Bowie | 34–44 damage · 2–3 hits | 19–23 damage · 4–5 hits |
| 37 Bowie → Red Baron, Great Sword | 13–17 damage · 9–12 hits | 20–26 damage · 6–8 hits |
| 37 Bowie → Red Baron, optional Battle Sword | 19–23 damage · 7–8 hits | 24–32 damage · 5–7 hits |
| 38 Bowie (HP / MP / ATT / DEF, learned BOLT) | `HERO` Lv16 · 73 / 19 / 72 / 60 · `BOLT 2` | `HERO` Lv24 · 90 / 21 / 80 / 79 · `BOLT 3` |
| 38 Geshp `FREEZE 4` → Bowie | 48–62 damage · 2 hits | 48–62 damage · 2 hits |
| 38 Burst Rock explosion → Bowie | 14–18 damage · 5–6 hits | 14–18 damage · 5–7 hits |

Higher DEF reduces Bow Rider and Red Baron damage. The laser and Burst Rock
ranges stay the same, and higher HP absorbs more hits in some rolls. Geshp's
`FREEZE 4` still takes two hits at both levels. These per-target counts leave
out simultaneous targets and the boss's second turn.

**Unknown.** Natural arrival levels and growth, promotion timing, purchases
and drop ownership, exact land effect at contact, first actual AI choices
and turn order, rock appearances and chains, and reached service or
presentation behavior. The comparisons describe original rules and supplied
states. Remake acceptance is tracked separately.
[Remake capability status](../../../../remake/docs/capability-status.md)

## Source notes

Original source is pinned to SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.
The linked research owners retain USA retail provenance.

| Check | Pinned source |
| --- | --- |
| Opening roster, levels and terrain | `spriteset35.asm` through `spriteset38.asm`, `enemydefs.asm`, `battlemapcoords.asm`, `terrainentries.asm` and `custombackgrounds.asm`. |
| Laser and rock targeting | `ProcessLineAttackerAi`, `GetLaserFacing`, `laserbattles.asm`, `ProcessExploderAi`, `PopulateTargetsListForSpell`, `spellranges.asm` and `InflictDamage`. |
| Equipment, spells, turns and victory | `itemdefs.asm`, `GetNextUsableAttackItem`, `spelldefs.asm`, `GenerateBattleTurnOrder`, `enemyleaderpresence.asm` and `enemyitemdrops.asm`. |
| Hero projection | `allystats00.asm`, `growthcurves.asm` and `shopinventories.asm` (zero-based index 10). |
