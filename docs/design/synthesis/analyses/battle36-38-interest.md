# Battle36–38 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle36-38-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

**What can Bowie afford to take on the way to the leader?** Among the Prism Flowers, check where he will stop.
Against Red Baron, check who can help before the next blow. Against Geshp, add a possible explosion to the cost of an ice spell.

Battle37 has its own entrance and can open before victory in Battle36. The Battle38 approach checks Battle37 completion.
These **inferences** assume fresh entry on US retail Normal, ordinary promotion at Swordsman Lv20 and a purchased,
equipped Great Sword unless specified. [Both levels](#comparison-setup) use [damage estimates](#two-level-strength-comparison)
from full HP with ordinary hits, 0% effective land effect for physical attacks, neutral ice resistance and no healing.
Bowie must survive for the leader clear in all three fights.

## Battle36 compared with Battle35

On the road to Roft five Mud Men waited for a region trigger. Here eight Prism Flowers are already among the 20 living enemies.
All twelve starting positions miss the rays. Each flower is stationary and fires in one fixed direction.
An ally on the line can draw fire that hits either side when the beam goes off. Neither terrain nor another unit blocks it.

Four Bow Riders (95 ATT) threaten tiles at range 2–3. Check their reach before taking a detour. At the lower level he has 67 HP.
One arrow and one laser cost **at most 42 + 16 = 58**. Two arrows on the detour could be fatal at **64–84**.
At the higher level an arrow costs just 17–21, while the laser still deals 12–16.
A chance to finish the Executioner can clear the flowers too. Geshp appears only in the scene here.

[Opening roster and terrain](../../../research/chapters/moun-nazca-grans/battle36-initialization-and-opening.md) ·
[Laser decision and damage](../../../research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md) ·
[Executioner clear and return](../../../research/chapters/moun-nazca-grans/battle36-outcomes-and-galam-return.md)

## Battle37 compared with Battle36

The Executioner returns as an ordinary enemy. The leader among the 18 living enemies is Red Baron,
with 102 ATT, 54 DEF and 150 HP against the Executioner's 64 HP. The rays are gone, but closing now exposes Bowie to a leader with two turns per round.
Two ordinary hits can exhaust his lower 71 HP. Red Baron can also land criticals, double attacks or counters,
and can use the Dark Sword to cast `DESOUL 1` when eligible.

If Battle36 yielded the conditional Battle Sword drop and Bowie equipped it, the lower estimate falls
from **9–12** Great Sword hits to **7–8**. Even then, it can pay to wait for allies to strike together.
The first victory scene reveals Lemon's identity. Recruitment takes a separate event such as the Yeel route after Chaz joins.

[Opening roster and equipment](../../../research/chapters/moun-nazca-grans/battle37-initialization-and-opening.md) ·
[Regions and extra turn](../../../research/chapters/moun-nazca-grans/battle37-activation-and-first-turn-dispatch.md) ·
[Leader clear, drops and scene](../../../research/chapters/moun-nazca-grans/battle37-outcomes-and-lemon-aftermath.md) ·
[Yeel recruitment](../../../research/chapters/moun-nazca-grans/late-yeel-chaz-and-lemon-recruitment.md#chaz-join-lemon-join-and-changed-party-states)

## Battle38 compared with Battle37

Only 11 enemies start alive, but Geshp has 180 HP, 120 MP and two turn entries per round.
His single-target `FREEZE 4` (12 MP, range 1–3) deals 48–62. Two hits fell Bowie at either level.
Even one plus an ordinary Burst Rock explosion totals **62–80**. That can exhaust the lower 73 HP but leaves the higher 90 HP standing.

Checking straight lines alone would miss the danger. Nine rocks come in groups of three, each group tied to a region.
Each rock needs an uninitialized slot and an empty starting tile. With 4 MOV it can shift position,
and units on either side can prompt an explosion. Count 1–2 steps horizontally and vertically combined, excluding the center.
An ordinary non-counter explosion deals 14–18 to regular targets and exactly 18 to other rocks.
Only a rock killed as the last sorted target can trigger an immediate follow-up, at most one per explosion.

Finish Geshp and there is no need to wait for off-field rocks. For a Buster Shot, first secure a qualifying drop
from the eligible Dark Gunner (slot 9) among the two. Leader cleanup yields no drop from him.

[Opening roster and terrain](../../../research/chapters/moun-nazca-grans/battle38-initialization-and-opening.md) ·
[Rock activation and Geshp's turns](../../../research/chapters/moun-nazca-grans/battle38-activation-and-first-turn-dispatch.md) ·
[Explosion geometry and reaction](../../../research/chapters/moun-nazca-grans/battle38-burst-rock-explosion.md) ·
[Leader clear and Buster Shot drop](../../../research/chapters/moun-nazca-grans/battle38-outcomes-and-geshp-aftermath.md)

## Comparison setup

**Confirmed.** Count living enemies on fresh US retail Normal entry, keeping hidden slots separate. Enemy ATT and DEF include difficulty and equipment.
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

## Two-level strength comparison

**Inferred.** One landed physical hit uses effective 0% defender land effect.
Spell and special-action rows use ordinary damage, with neutral ice resistance
for `FREEZE 4`. Hit counts start at full HP and omit healing, criticals, extra
attacks and counters. For example, Red Baron against Lv15 Hero starts at
102 − 58 = 44 damage, and each of two rolls can subtract up to 5.
Lasers, ordinary explosions and enhanced `FREEZE 4` start at 16, 18 and 62 respectively.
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
