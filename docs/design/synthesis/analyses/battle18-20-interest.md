# Battle18–20 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle18-20-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

## Comparison setup

These comparisons use first-visit US retail battles on Normal. They follow numbered slots from
17 to 20. The [Southwest Parmecia fork](../../../research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md#independent-map68-entrance-to-map23)
lets the party enter Elven Village independently of winning Battle19. Battle20 has its own entry
through Harpy Pond. [Harpy Pond admission](../../../research/chapters/southern-travel-creed/harpy-pond-approach-through-battle20-entry.md)

**Confirmed.** Counts refer to living enemy placements at fresh entry, including those waiting
to act. A new placement uses an enemy type absent in the preceding slot. HP / ATT / DEF uses final
Normal ATT after difficulty and equipment. Battle19 can substitute enemy definitions at completed
fresh re-entry. These comparisons use its original first-visit roster.
[Normal ATT and equipment](battle15-17-interest.md#comparison-setup) ·
[Battle19 repeat selection](../../../research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md#f519-and-level-dependent-repeat-selection)

**Inferred comparison levels.** Use the [growth baseline's lower weighted median and EXP taper](battle-growth-baseline.md#use-the-two-comparison-levels).
Exclude Taros and the Battle19 leader Orc from ordinary EXP samples. Count the two other Orcs
and all five Harpies as ordinary. At effective Lv23, the highest ordinary enemy in each row
(Lv17) gives 10 base kill EXP. Taros (Lv20) is still in the +3 bracket (40), and the leader Orc
(Lv17) is in the +6 bracket (10). The taper describes experience per qualifying kill.

| Battle | Ordinary enemy levels by count | Separate leader | Effective `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 17 | Lv12 ×2, Lv14 ×4, Lv15 ×4, Lv16 ×2, Lv17 ×2 | — | 15 / 23 |
| 18 | Lv12 ×3, Lv14 ×3, Lv15 ×3, Lv16 ×2, Lv17 ×2 | Lv20 Taros | 15 / 23 |
| 19 | Lv15 ×3, Lv16 ×4, Lv17 ×7 | Lv17 Orc | 16 / 23 |
| 20 | Lv17 ×12 | — | 17 / 23 |

For the lower samples use living, active Bowie as a Swordsman (`SDMN`) and Kazin as a Mage
(`MAGE`), where shown. Displayed and EXP-effective levels are the same. For the higher samples
assume each character shown takes their regular Church promotion at displayed Lv20 and grows to
displayed Lv3, effective Lv23. Use the baseline's [inherited Lv20 projection](battle-growth-baseline.md#two-ordinary-promotion-samples)
and add the promoted class's cumulative gain. The inherited values and later gains are
representative projections. Bowie's lower rows have `EGRESS` and the Hero (`HERO`) row also
knows `BOLT 1` (8 MP). Kazin's lower row knows `BLAZE 2`, `MUDDLE 1` and `DISPEL 1`.
The Wizard (`WIZ`) row retains the latter two, inherits `DESOUL 1` learned at Lv18 and has
`BLAZE 3` learned at effective Lv22.

Assume Bowie has obtained the Achilles Sword through the Ribble tree branch and keeps it
equipped in both brackets (+19 ATT, Swordsman/Hero). Kazin keeps the Power Stick (+15 ATT,
Mage/Wizard, no spell-power bonus), sold by the early Hassan counter (zero-based index 6).
The later Hassan counter (index 7) appears on a fresh town entry after Battle18 victory. Its
Broad Sword (+22 ATT) is an option for Hero Bowie in the Battle19 comparison if he visits and
buys it. Swordsman Bowie cannot equip it.
[Sword acquisition](../../../research/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) ·
[Hassan shop and Church](battle-growth-baseline.md#two-ordinary-promotion-samples) ·
[Later merchant](../../../research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md#fresh-hassan-population-init-and-conditional-control)

Physical examples use landed singles at effective 0% defender land effect. Spell examples assume
the named rank, full starting MP where relevant, and the specified elemental resistance.
Damage and full-HP hit counts omit criticals, doubles, counters, status and intervening heals.
Crop, placement and activation records establish the layout. Natural arrival levels, rolled
stats, purchases, exact reachable paths, land effect at contact and AI action order are **Unknown**.
[Physical resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Spell resolution](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

## Battle18 compared with Battle17

**Confirmed.** The same ordinary enemy types return around a new boss. The
[qualitative Taros pilot](battle-design-analysis-pilot.md)
describes the preparation and support problem. The comparison below adds a bounded numerical example.

| Change | First-visit facts |
| --- | --- |
| Roster | **14 → 14**. Taros is the sole new placement (**1/14**, 7%). All 13 ordinary placements retain previous types (3 Gargoyles, 3 Golems, 2 Arrow Launchers, 2 Master Mages, 2 Soulsowers, 1 Black Monk). Relative to Battle17 there is one more Golem and one fewer Gargoyle and Black Monk. Ordinary HP / ATT / DEF maxima stay **33 / 43 / 32**. |
| Magic | The two 14-MP Master Mages keep `BLAZE 2` (6 MP, range 1–2, radius 1). One 19-MP Black Monk remains with `HEAL 2` and `BLAST 1`. Taros has 0 MP and no learned spells. His equipped sword gives physical range 1–2 and can use `BOLT 2` as an item (range 1–3, radius 2, power 16, no MP spent). The enemy-use path leaves the sword intact. |
| Boss and clear | Taros has **49 / 43 / 32**, MOV 0 and two turn entries per round. In ordinary direct attacks against him, damage requires Bowie to select Attack with the Achilles Sword equipped. Carrying it, casting a spell at him or using another weapon fails the initial gate. The rule is specific to this battle's damage setup. With Bowie alive, Taros's death can clear the remaining enemies through leader cleanup. Battle17 required a full clear. |
| Terrain | The 26×32 shrine area (Map12, fixed shrine background) replaces the 30×32 overworld crop on Map69. The ally templates cluster at the south end, Taros and three guards occupy the north, and other enemies are spread across the intervening ground and flanks. Five regions gate selected groups. Taros and his nearest guards bypass region standby. |

[Formation, item attack and Achilles gate](../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md) ·
[Leader cleanup](../../../research/chapters/southern-travel-creed/battle18-outcomes-and-caravan-acquisition.md#outcome-selection-and-shared-battle-boundary)

| Matchup | `L_ref` Bowie `SDMN` Lv15 (34 HP, 41 ATT, 19 DEF) | `L_grind` Bowie `HERO` Lv3 (46 HP, 49 ATT, 30 DEF) |
| --- | --- | --- |
| Bowie → Taros with Achilles Sword | 7–9 damage · 6–7 hits | 13–17 damage · 3–4 hits |
| Taros → Bowie, physical | 18–24 damage · 2 hits | 11–13 damage · 4–5 hits |
| Taros → Bowie, item `BOLT 2` | 12–16 damage per hit | 12–16 damage per hit |

**Inferred.** Higher projected DEF reduces physical pressure while the item cast keeps its
damage against lightning-neutral Bowie. More ATT shortens the qualified sword matchup. Even a
stronger weapon leaves the direct-damage gate closed. The table gives landed-hit counts and no
turn schedule.

## Battle19 compared with Battle18

**Confirmed.** A tougher ordinary front and stronger learned spells replace Taros's special gate.
The leader is a regular Orc by stats and equipment, with a separate victory role.

| Change | First-visit facts |
| --- | --- |
| Roster | **14 → 15**. New **6/15** (40%): 3 Orcs, 2 High Priests and 1 Dark Madam. That is **5/14** among ordinary placements when the leader is separate. Retained **9/15**: 4 Soulsowers, 3 Gargoyles and 2 Arrow Launchers. Taros, the Golems, the Master Mages and the Black Monk leave. Orcs have **30 / 43 / 37**, matching Soulsower ATT with **+5 DEF**. The ordinary maximum DEF rises from 32 to 37. |
| Magic | One 17-MP Dark Madam's `FREEZE 2` (7 MP) replaces two Mages' `BLAZE 2` (6 MP), with the same range 1–2 and radius 1. Against a target neutral to the element, the ordinary damage moves from **8–10** fire to **10–12** ice per target. Two 29-MP High Priests replace one 19-MP Black Monk. `HEAL 3` (10 MP) increases nominal single-target healing power **15 → 30** and reach **0–2 → 0–3**. `BLAST 2` (5 MP) takes wind damage **6 → 6–8** on neutral targets and adds range 1–2 and radius 1 to the old adjacent single-target spell (2 MP). |
| Leader and loot | Defeating the leader Orc while Bowie lives can clear the rest. The first High Priest carries a Shining Ball. A qualifying action kill can release that one-time drop. Leader cleanup does not collect it. The placement's AI-use bit is stripped on the ordinary fresh inventory path, so the Ball is distinct from the Priest's learned attack. |
| Terrain | The 48×32 Map68 overworld crop is wider than the shrine. The ally templates lie near the east edge, the leader group west of center, and other enemies are spread between and around them. Three regions extend to different distances from the western edge and gate selected rows. The starting templates sit east of those regions. |

[Formation, spells, regions and Shining Ball](../../../research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md) ·
[Leader cleanup and village fork](../../../research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md)

Hold Bowie and his equipped Achilles Sword fixed across the two enemies at each level.

| Matchup | `L_ref` Bowie `SDMN` Lv16 (43 ATT) | `L_grind` Bowie `HERO` Lv3 (49 ATT) |
| --- | --- | --- |
| Bowie → Soulsower (27 HP, 32 DEF) | 9–11 damage · 3 hits | 13–17 damage · 2–3 hits |
| Bowie → Orc (30 HP, 37 DEF) | 6 damage · 5 hits | 10–12 damage · 3 hits |

**Inferred.** The Orc takes five hits at the lower level. At the higher level it always takes three where the Soulsower can fall in two. At the
higher level, Hero Bowie with the optional Broad Sword (52 ATT) deals 13–15 to an Orc and needs
2–3 hits. The higher healing rank is available, with the actual cast rank depending on MP and the healing candidate. That option and the wider wind attack add pressure even when the front line's
ATT ceiling stays at 43.

## Battle20 compared with Battle19

**Confirmed.** The pond trades the leader clear for a full clear. Harpies replace Gargoyles and
Soulsowers, adding a harder-hitting flying enemy with conditional waiting.

| Change | First-visit facts |
| --- | --- |
| Roster | **15 → 12**. Five Harpies are new (**5/12**, 42%) and seven placements retain types (2 Orcs, 2 Dark Madams, 2 High Priests, 1 Arrow Launcher). All four Soulsowers and three Gargoyles leave. The flying Harpy's **32 / 48 / 38** is **+3 HP / +10 ATT / +15 DEF** over the Gargoyle. Its critical can poison, and it is weak to fire and wind. |
| Magic | Two 17-MP Madams carry `FREEZE 2` (up from one). The two Priests retain `HEAL 3` and `BLAST 2`. Each 10-MP Harpy knows `DISPEL 1` (5 MP, range 1–2, radius 1). Its AI considers Silence through a support command whose area score requires at least two qualifying casters. Reaching that command and finding a viable cast both depend on the current turn. |
| Harpy waiting | All **12** enemy records start placed with positive HP. Three full-HP Harpies wait below thresholds of **1, 2 and 3** defeated enemies. The original counter checks HP0 in only the first **11** enemy slots. The threshold-1 Harpy occupies the omitted last slot, so beating it alone advances neither other threshold. Damage bypasses the wait. At full HP the threshold is checked again. The other two Harpies use ordinary attack AI. There are no region-triggered reinforcements. |
| Clear and Elric | All twelve enemies count toward the clear with Bowie alive. The first-visit Elric at the pond is a neutral rescue actor with 0 combatant HP and contributes no living-enemy count. The first-victory scene joins him to the force, with an active slot if there is room. |
| Terrain | The 18×26 Map51 crop uses the fixed valley backdrop. Elric's neutral scene is in the water near the northern ally templates. Two Harpies are placed north of those templates and most enemies are farther south. There are zero activation regions. The pond scene and formation leave actual walking paths and first contacts open. |

[Formation, Elric, Harpy waiting and support](../../../research/chapters/southern-travel-creed/battle20-initialization-and-first-control.md) ·
[Full clear and recruitment](../../../research/chapters/southern-travel-creed/battle20-outcomes-and-elric-recruitment.md)

The Gargoyle row uses Battle20 Bowie's same projected stats for an enemy-to-enemy comparison.
Kazin's spell damage is per Harpy with fire weakness applied.

| Matchup | `L_ref` Lv17 | `L_grind` effective Lv23 / displayed Lv3 |
| --- | --- | --- |
| Battle19 Gargoyle → Bowie (`SDMN` 37 HP / 22 DEF or `HERO` 46 HP / 30 DEF) | 12–16 damage · 3–4 hits | 6–8 damage · 6–8 hits |
| Harpy → same Bowie | 20–26 damage · 2 hits | 14–18 damage · 3–4 hits |
| Kazin → Harpy (32 HP) | `MAGE`, 36 MP · `BLAZE 2` (6 MP) · 10–12 damage · 3–4 hits · up to 6 casts | `WIZ`, 43 MP · `BLAZE 3` (10 MP) · 18–22 damage · 2 hits · up to 4 casts |

**Inferred.** The Harpy needs fewer landed attacks to bring down Bowie than the old Gargoyle
in either sample. Against a Harpy, Wizard Kazin's higher fire rank and promotion bonus
reduce the full-HP damage threshold to two casts, with fewer top-rank casts per full MP bar.
Natural timing of Harpy admission, spell selection and multi-target opportunities is **Unknown**.

## Source notes

Original source is pinned to SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.
The linked research owners record the corresponding retail ROM evidence.

| Check | Pinned source |
| --- | --- |
| Roster, crop and victory | `spriteset17.asm` through `spriteset20.asm`, `enemydefs.asm`, `battlemapcoords.asm`, `custombackgrounds.asm`, `enemyleaderpresence.asm` and `CountRemainingCombatants`. |
| Equipment, class and MP | `Map9_EntityEvent5/7/11`, `shopinventories.asm` indices 6/7, `itemdefs.asm` records 61/62/89/110, `growthcurves.asm`, `allystats00.asm`, `allystats04.asm` and `spelldefs.asm`. Linear numerators are 123/132/141 at Lv15/16/17; early is 156 at Lv17. At promoted Lv3, linear/early/late are 17/22/13. |
| Special rules | `DetermineIneffectiveAttack`, `UseItem`, `GenerateBattleTurnOrder`, `table_SwarmAiEnemyCounts1`, `CountDefeatedEnemies` and `JoinForce`. |
