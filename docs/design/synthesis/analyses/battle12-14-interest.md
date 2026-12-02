# Battle12–14 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle12-14-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Battle08–11](battle08-11-interest.md) ·
[Growth baseline](battle-growth-baseline.md)

## Comparison setup

Compare fresh first visits on Normal, from Mount Volcano to Polca and the
Southeast Desert. Enemy stats are **HP / final ATT / DEF**. Normal final ATT
uses `floor(base ATT × 5 / 4)` plus equipped ATT. Counts describe enemy
placements grouped by type. Each encounter's operating area uses a separate
terrain payload decoded into a 48×48 array. Exact routes, contact tile effects
and natural AI timing are **Unknown**.

### Two legal levels and ordinary equipment

Use the lower spawn-weighted median of ordinary enemy stored levels for
`L_ref` and their highest level plus six for `L_grind`. Exclude the
scripted clear targets in 12 and 13. At +6 the base kill award is 10, from +7
it is zero, and the final action award has a minimum of 1. The two levels
are comparison assumptions. Actual player levels and time to reach them
are **Unknown**. [Level selection and EXP rules](battle-growth-baseline.md#use-the-two-comparison-levels)

| Battle | Ordinary levels by count | Boss excluded | `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 12 | Lv7 ×2, Lv8 ×3, Lv9 ×5, Lv10 ×1 | Lv10 Death Archer ×1 | 9 / 16 |
| 13 | Lv9 ×3, Lv10 ×6, Lv11 ×5, Lv14 ×1 | Lv14 Master Mage ×1 | 10 / 20 |
| 14 | Lv10 ×4, Lv11 ×4, Lv12 ×4, Lv14 ×3 | — | 11 / 20 |

Use joined, active and living Bowie (`SDMN`), Sarah (`PRST`) and Jaha
(`WARR`, if recruited), all with Lv1 start records. They stay unpromoted, so
displayed and EXP effective levels coincide. At Lv20 church promotion becomes
available. The high samples for 13 and 14 assume it is deferred. Gerhalt
joins as Lv13 `WFMN` via the Polca scene, above both later low samples.
Battle12–14 use the same three earlier allies for both levels.
[Promotion threshold](../../../research/party/enemy-promotions.md#confirmed-promotion-table-and-church-mapping) ·
[Jaha's recruitment](../chapters/grans-opening/battle01-return-through-battle02.md)

Assume ordinary purchases. The Polca counter before Battle12 sells the Long
Sword and Bronze Rod and still stocks the Hand Axe. A Bedoe stop after 12
adds the Middle Axe to the available stock. Hold each weapon fixed across
the two levels. Actual purchases and gold allocation are **Unknown**.

| Ally | Battle12 weapon / ATT bonus | Battle13–14 weapon / ATT bonus |
| --- | --- | --- |
| Bowie | Long Sword / +12 | Long Sword / +12 |
| Sarah | Bronze Rod / +8 | Bronze Rod / +8 |
| Jaha | Hand Axe / +9 | Middle Axe / +13 |

Original stock bindings come from SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`. Use
`Map13_EntityEvent4` and
`Map10_EntityEvent9` in the maps' `s2_entityevents.asm`.
`shopinventories.asm` indices 4/5 and `itemdefs.asm` records 34/35/59/87
supply stock and equip effects. Start levels come from
`allystartdefs.asm:table_AllyStartDefinitions` records 0/1/3/9.
[Polca before the volcano](../../../research/chapters/eastern-parmecia/polca-fairy-through-battle12-admission.md) ·
[Bedoe before the village defense](../../../research/chapters/eastern-parmecia/battle12-outcomes-through-bedoe-entry.md)

### Stats and landed hits

Use the [cumulative projection](battle-growth-baseline.md#estimate-base-stats-from-the-cumulative-curve)
and [the same Lv1 and Lv30 inputs](battle05-07-interest.md#calculate-the-displayed-stats-and-hits).
The pinned `growthcurves.asm` LINEAR numerators for Lv9/10/11/16/20 are
70/79/88/132/167, and the EARLY numerators are 82/92/102/147/181, over 256.
For example, Lv11 Bowie's equipped ATT is
`6 + floor((34 × 88 + 128) / 256) + 12 = 30`. These are representative
growth targets. Realized stats vary.

For ordinary landed singles with effective 0% defender land effect, let
`d = max(1, ATT − DEF)`. Damage runs from `max(1, d − 2 × floor(d / 8))`
through `d`. Divide the defender's full HP by the high and low endpoints
and round up for the fewest and most hits. Each cell gives ally
**HP / equipped ATT / DEF**, damage per hit, and hits to defeat the
defender. The calculation uses legal attack range, with healing, status,
criticals, doubles and counters held out. [Integer resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Damage floor and land effects](../themes/battle-numbers.md#2-physical-damage-terrain-land-effect-and-follow-ups)

## Battle12 compared with Battle11

**Inferred.** The volcano makes the cave's solitary Hobgoblin a regular
formation member and puts a higher-HP ranged enemy in the clear slot. The
new Cloud pushes ordinary ATT higher, while enemy healing and a leader
clear can change which enemies need to be fought.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster | **5/12 placements of new types**: 1 Death Archer **27/28/19**, 1 Evil Cloud **22/30/18**, 3 Death Monks **23/27/14**. **7/12 retained types**: 5 Hobgoblins **21/25/19** (up from 1) and 2 Witches **21/19/12** (unchanged). The 2 Dark Dwarves, 2 Hunter Goblins and 3 Vampire Bats leave. |
| Stat step and special enemy | Battle11's maxima were **24/27/19**, from different enemies. Battle12's ordinary maxima are **23/30/19**, and the Death Archer raises overall HP to 27. The Archer keeps the Hunters' exact distance-2 attack and adds 6 ATT. The spell-free Evil Cloud hovers, resists ice strongly and is weak to fire and wind. |
| Magic | Two Witches keep `FREEZE 1`. Three Death Monks add `HEAL 2` (5 MP, range 0–2, radius 0, power 15) and `BLAST 1` (2 MP, range 1, radius 0, power 6). Each has 13 MP. The Bats' `BLAZE 2` and poison critical leave with them. |
| Clear | Death Archer 128 has the `LEADER` AI commandset. Battle11 already used that commandset but required all ten enemies. Here, with Bowie alive, the defeated wrapper and nonzero leader row queue the surviving enemies for death processing. Their removal from the count permits victory. |
| Map and terrain | Map52 uses a 32×32 mountain area and a fixed mountain background, replacing Map48's 27×32 cave area and cave background. The four activation regions now include paired primary and secondary gates for the Cloud, one Witch and one Hobgoblin. One Monk follows the living Archer slot. Special movement restrictions and actual approaches are **Unknown**. |

[Battle11 original roster](../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md#ten-enemies-base-definitions-and-no-repeat-substitution) ·
[Battle12 roster, spells and regions](../../../research/chapters/eastern-parmecia/battle12-initialization-and-first-control.md) ·
[Leader clear](../../../research/chapters/eastern-parmecia/battle12-outcomes-through-bedoe-entry.md#battle12-outcome-and-return-order)

| Matchup | `L_ref` Lv9 | `L_grind` Lv16 |
| --- | --- | --- |
| Bowie → Death Archer | 25/27/13 · 6–8 damage · 4–5 hits | 36/36/21 · 13–17 damage · 2–3 hits |
| Death Archer → Bowie | 25/27/13 · 13–15 damage · 2 hits | 36/36/21 · 7 damage · 6 hits |
| Evil Cloud → Jaha | 19/26/17 · 11–13 damage · 2 hits | 27/32/27 · 3 damage · 9 hits |

**Inferred.** At the low sample, the Archer reaches Bowie's full-HP threshold
in two landed shots. Against the same Lv9 Jaha, the former Dark Dwarf's ATT 27
takes 2–3 hits (8–10 damage) versus exactly two for the Cloud. Death Monk
healing can change the number of actions needed to defeat the Archer.

## Battle13 compared with Battle12

**Inferred.** The village keeps the mountain's archers and hovering Clouds,
adds five hard-hitting Zombies, and moves the leader clear to a fire caster.
The scene also changes which allies can take orders from the player.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster | **7/16 placements of new types**: 1 Master Mage **28/25/18**, 1 Black Monk **30/33/18**, 5 Zombies **27/32/20**. **9/16 retained types** at unchanged stats: 4 Death Archers (up from 1), 2 Evil Clouds (up from 1), 3 Hobgoblins (down from 5). The Witches and Death Monks leave. |
| Stat step and special enemy | Ordinary maxima rise from **23/30/19** to **30/33/20**. The five Zombies carry ATT 32, a poison critical and a status-immunity flag. The Black Monk replaces the Death Monk's **23/27/14** with **30/33/18** and MP 13 → 19. |
| Magic | The Black Monk keeps `HEAL 2` and `BLAST 1`. The 14-MP Master Mage reintroduces `BLAZE 2` after its absence in 12 (6 MP, range 1–2, radius 1, power 10), replacing the Witches' single-target `FREEZE 1` with area fire. |
| Clear and party | Master Mage 128 has `LEADER` AI and its defeat can trigger the same Bowie-alive leader cleanup as 12. The Polca confrontation joins Gerhalt. He can be placed if active, alive and within the twelve member iterations. The earlier Volcanon script clears Peter's forced-AI bit. An active, placed Peter can take manual orders on eligible turns after that write. Luke is neutral and takes no combat turn on the first visit. Defeat and Egress return to Bedoe. |
| Map and terrain | Map13 switches to a 32×32 village area, a fixed town background and three activation regions. The ally templates are in the northeast and the Mage is southwest with an Archer and Monk following its slot. Those are formation and order facts. A path through the town or a special obstacle remains **Unknown**. |

[Battle13 roster, control and terrain](../../../research/chapters/eastern-parmecia/battle13-initialization-and-first-control.md) ·
[Gerhalt's scene and admission](../../../research/chapters/eastern-parmecia/bedoe-return-through-battle13-admission.md) ·
[Leader clear](../../../research/chapters/eastern-parmecia/battle13-outcomes-through-polca-raft-grant.md#battle13-outcome-selection-and-return)

| Matchup | `L_ref` Lv10 | `L_grind` Lv20 |
| --- | --- | --- |
| Bowie → Master Mage | 26/28/14 · 8–10 damage · 3–4 hits | 42/40/25 · 18–22 damage · 2 hits |
| Zombie → Sarah | 20/20/11 · 17–21 damage · 1–2 hits | 31/27/18 · 12–14 damage · 3 hits |
| Black Monk → Jaha | 21/31/19 · 12–14 damage · 2 hits | 32/40/32 · 1 damage · 32 hits |

**Inferred.** At Lv10 Sarah can fall to one ordinary Zombie hit at full HP. At Lv20
Jaha reaches the 1-damage floor against the
Monk's ordinary hit. The Monk's critical and attack spell and the Mage's
area spell still use additional resolution rules.

## Battle14 compared with Battle13

**Inferred.** The desert mostly reuses the village roster and adds a slower,
harder physical opponent. The full clear gives all four Golems a role in the
victory condition. Later encounters can change enemy types and loadouts.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster | **4/15 placements of a new type**, all Golems **24/35/24**. **11/15 retained types** at unchanged stats: 4 Zombies (down from 5), 2 Death Archers (down from 4), 2 Evil Clouds, 1 Master Mage and 2 Black Monks (up from 1). All Hobgoblins leave. |
| Stat step and magic | Against the prior ordinary maxima **30/33/20**, this field reaches **30/35/24**. The Golem has MOV 4 and 3 less HP than the Zombie, with shorter movement and higher ATT and DEF. The second Black Monk adds another source of `HEAL 2`/`BLAST 1`. The ordinary Master Mage keeps `BLAZE 2`. |
| Clear and item | Golem 128 uses `ATTACKER2`. The leader-presence row is zero, so victory requires clearing all counted enemies with Bowie alive and surviving allies. The Power Stick drop rule names slot 131, whose first-visit Master Mage holds an Iron Rod. The rule requires the named item in the actual enemy inventory. |
| Map and terrain | The desert reuses overworld Map70 from Battle10. Its 32×32 operating area at map offset (15,26) overlaps Battle10's area at (0,0) and selects its own terrain payload. It has three activation regions and no fixed movement points. Two Golems and a Cloud check the paired regions 0/1. A special sand movement penalty and actual routes are **Unknown** here. |

[Battle14 region request, roster and terrain](../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) ·
[Battle10 terrain selection](../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md) ·
[Battle14 clear and drop](../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md#terminal-power-stick-victory-and-retreats)

**Confirmed repeat boundary.** With Battle14 incomplete, the desert helper
requests it without a random draw. The ordered Map70 admission still selects
Battle10 first if its unlock is held. After Battle14 completion, a request
depends on the step counter and a random draw. If admitted with completion
set, fresh initialization can substitute definitions by Bowie's effective
level, the base enemy's movement category and RNG. At ordinary effective
levels below 24 the selector keeps base types, including both samples here.
At 24+ it can change the stats, spells and items while keeping placement
orders and regions. A replacement at slot 131 can supply the Power Stick.
The airborne exclusion overread leaves the set of Cloud replacements in
natural play **Unknown**. Battles12 and 13 are outside the upgrade list.
[Completed repeat selection](../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md#completed-repeats-and-actual-enemy-upgrade-selection)

| Matchup | `L_ref` Lv11 | `L_grind` Lv20 |
| --- | --- | --- |
| Golem → Bowie | 28/30/15 · 16–20 damage · 2 hits | 42/40/25 · 8–10 damage · 5–6 hits |
| Bowie → Golem | 28/30/15 · 6 damage · 4 hits | 42/40/25 · 12–16 damage · 2 hits |
| Jaha → Golem | 22/32/20 · 6–8 damage · 3–4 hits | 32/40/32 · 12–16 damage · 2 hits |

**Inferred.** At Lv11 the Golem takes Bowie four ordinary hits despite its
lower HP. The same Bowie takes 3–4 against a Zombie (8–10 damage). At Lv20
the two targets both take two hits at effective 0% land effect. The low
sample makes the Golem's DEF increase more visible.
