# Battle18–20 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle18-20-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

**When is it worth escorting Bowie past enemies the party could fight now?** At the shrine, taking a
hit for him can buy an attack nobody else can make. Outside Elven Village a companion could land the
finishing blow instead. At Harpy Pond every enemy left behind will still need attention.

These **Inferred** comparisons use first visits on US Normal. Bowie equips the Achilles Sword as an
unpromoted Swordsman or a Lv3 Hero after ordinary promotion at Lv20. Count landed hits from full HP,
with effective 0% defender land effect for physical singles, no healing or special effects and no
assumed turn order. [Route, equipment and growth assumptions](#comparison-setup)

## Battle18 compared with Battle17

The western road required a full clear. At the shrine, defeating just Taros out of fourteen enemies
can win if Bowie survives. To damage him with a normal attack, Bowie must equip the Achilles Sword
and select Attack. Carrying it, changing weapons or casting a spell fails that check. The
[three-battle comparison](battle-design-analysis-pilot.md) covers the approach. **How long will Bowie
need cover once he gets there?**

Taros has 49 HP, 43 ATT and 32 DEF. He cannot move but gets two turn entries per round. His physical
reach is 1–2 tiles. Even at 0 MP he can use his sword for `BOLT 2` (range 1–3, radius 2, power 16)
without spending MP or damaging the sword. Bowie is neutral to lightning here.

| Matchup | `L_ref` Bowie `SDMN` Lv15 (34 HP, 41 ATT, 19 DEF) | `L_grind` Bowie `HERO` Lv3 (46 HP, 49 ATT, 30 DEF) |
| --- | --- | --- |
| Bowie → Taros with Achilles Sword | 7–9 damage · 6–7 hits | 13–17 damage · 3–4 hits |
| Taros → Bowie, physical | 18–24 damage · 2 hits | 11–13 damage · 4–5 hits |
| Taros → Bowie, item `BOLT 2` | 12–16 damage per hit | 12–16 damage per hit |

Two physical hits deal at least 36 damage against the Swordsman’s 34 HP, yet he needs six or seven
hits of his own. If guards could cut off healing, clear a way for the healer first. The Hero takes at
most 39 damage in three physical hits and could win with three of his own. With healing in reach,
leaving guards alive becomes more attractive.

Three lightning hits can still deal 48 damage against the Hero’s 46 HP. A healer close beside Bowie
could be caught in the same cast. Look for a tile within healing reach that leaves them less exposed
together. Neither Taros nor the three closest guards wait for any of the five regions to activate.

[Formation, item attack and Achilles gate](../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md) ·
[Leader cleanup](../../../research/chapters/southern-travel-creed/battle18-outcomes-and-caravan-acquisition.md#outcome-selection-and-shared-battle-boundary)

## Battle19 compared with Battle18

Any ally can finish the leader now. Of fifteen enemies, three are Orcs. Only the one starting at
`(14,19)` can trigger cleanup on defeat with Bowie alive. If the only Orc in reach is a guard, **how
many hits would it cost to clear that path?**

| Matchup | `L_ref` Bowie `SDMN` Lv16 (43 ATT) | `L_grind` Bowie `HERO` Lv3 (49 ATT) |
| --- | --- | --- |
| Bowie → Soulsower (27 HP, 32 DEF) | 9–11 damage · 3 hits | 13–17 damage · 2–3 hits |
| Bowie → Orc (30 HP, 37 DEF) | 6 damage · 5 hits | 10–12 damage · 3 hits |

Orc and Soulsower both have 43 ATT. The Swordsman needs two extra hits against the Orc. If both
threaten a companion, removing the Soulsower could free up help sooner. If the leader is already
within reach, combine attacks before a High Priest can heal it. Leave room even when surrounding it.
The Dark Madam’s `FREEZE 2` shares the previous Master Mages’ `BLAZE 2` range of 1–2 and radius of 1,
but damage per neutral target rises from 8–10 to 10–12.

Both High Priests know `HEAL 3` (range 0–3, base healing power 30), enough to restore all the Orc's
lost HP. Reach, candidate and MP still constrain the cast and rank.

The Hero still needs three hits against an Orc. A return to Hassan to buy and equip a Broad Sword
would raise his ATT from 49 to 52 for 13–15 damage. Only two rolls of 15 would finish the job in two
hits. Keep another attacker ready. If the first High Priest's Shining Ball matters, secure the
qualifying kill first. Leader cleanup skips that drop.

[Formation, spells, regions and Shining Ball](../../../research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md) ·
[Leader cleanup and village fork](../../../research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md)

## Battle20 compared with Battle19

At the pond, Bowie must survive and all twelve enemies must fall. Elric is a neutral rescue character
with 0 combatant HP on the first visit, outside the living enemy count. He joins after the first
victory and becomes active if there is room. Now the attacker worth protecting may be Kazin with his
fire spells.

Two of five flying Harpies start north of the party. Hold Bowie at his pond stats against the
previous battle's Gargoyle to see the risk of chasing one alone. Kazin's damage is per fire-weak
Harpy. Both fire ranks have range 1–2 and radius 1.

| Matchup | `L_ref` Lv17 | `L_grind` effective Lv23 / displayed Lv3 |
| --- | --- | --- |
| Battle19 Gargoyle (38 ATT) → Bowie (`SDMN` 37 HP / 22 DEF or `HERO` 46 HP / 30 DEF) | 12–16 damage · 3–4 hits | 6–8 damage · 6–8 hits |
| Harpy (48 ATT) → same Bowie | 20–26 damage · 2 hits | 14–18 damage · 3–4 hits |
| Kazin → Harpy (32 HP) | `MAGE`, 36 MP · `BLAZE 2` (6 MP) · 10–12 damage · 3–4 hits · up to 6 casts | `WIZ`, 43 MP · `BLAZE 3` (10 MP) · 18–22 damage · 2 hits · up to 4 casts |

Even the Hero can fall in three hits. With his promotion bonus and higher fire rank, Wizard Kazin can
defeat a fresh Harpy in two casts. But full MP buys only four casts of `BLAZE 3`, enough for just two
Harpies if he hits one at a time. Allies can finish wounded targets to save MP. Before spreading
damage, check who else it might bring into the fight.

All twelve enemies start on the field. Two Harpies use ordinary orders. The other three wait at full
HP for 1, 2 and 3 defeats respectively. Damage bypasses waiting and full healing restores the check.
Only zero HP in the first 11 enemy slots counts. Defeating just the last Harpy, the one waiting for
1, advances neither other count. If an area spell would merely wound several waiting Harpies,
concentrating on one can limit the response. Give casters room too. A Harpy's `DISPEL 1` support
check needs at least two eligible casters in the area.

[Formation, Elric, Harpy waiting and support](../../../research/chapters/southern-travel-creed/battle20-initialization-and-first-control.md) ·
[Full clear and recruitment](../../../research/chapters/southern-travel-creed/battle20-outcomes-and-elric-recruitment.md)

## Comparison setup

These comparisons use first-visit US retail battles on Normal. They follow numbered slots from
17 to 20. The [Southwest Parmecia fork](../../../research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md#independent-map68-entrance-to-map23)
lets the party enter Elven Village independently of winning Battle19. Battle20 has its own entry
through Harpy Pond. [Harpy Pond admission](../../../research/chapters/southern-travel-creed/harpy-pond-approach-through-battle20-entry.md)

**Confirmed.** Counts refer to living enemy placements at fresh entry, including those waiting
to act. HP / ATT / DEF uses final Normal ATT after difficulty and equipment. Battle19 can substitute enemy definitions at completed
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

## Source notes

Original source is pinned to SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.
The linked research owners record the corresponding retail ROM evidence.

| Check | Pinned source |
| --- | --- |
| Roster, crop and victory | `spriteset17.asm` through `spriteset20.asm`, `enemydefs.asm`, `battlemapcoords.asm`, `custombackgrounds.asm`, `enemyleaderpresence.asm` and `CountRemainingCombatants`. |
| Equipment, class and MP | `Map9_EntityEvent5/7/11`, `shopinventories.asm` indices 6/7, `itemdefs.asm` records 61/62/89/110, `growthcurves.asm`, `allystats00.asm`, `allystats04.asm` and `spelldefs.asm`. Linear numerators are 123/132/141 at Lv15/16/17; early is 156 at Lv17. At promoted Lv3, linear/early/late are 17/22/13. |
| Special rules | `DetermineIneffectiveAttack`, `UseItem`, `GenerateBattleTurnOrder`, `table_SwarmAiEnemyCounts1`, `CountDefeatedEnemies` and `JoinForce`. |
