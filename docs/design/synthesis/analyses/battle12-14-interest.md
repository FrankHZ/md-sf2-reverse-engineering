# Battle12–14 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle12-14-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Battle08–11](battle08-11-interest.md) ·
[Growth baseline](battle-growth-baseline.md)

**Can the front line hold until the leader falls?** At the volcano,
killing the Archer can end the fight. Chasing Archers in Polca can leave
the healer exposed to a Zombie. In the desert, even after killing the
previous leader type, someone still has to face four Golems.

These **Inferred** choices assume first visits on Normal with all three
allies active and promotion deferred at Lv20. Give Bowie a Long Sword, Sarah a Bronze Rod and Jaha a Hand
Axe at the volcano, then a Middle Axe. Cells show ally HP / equipped ATT /
DEF, damage and hits to defeat. The [two projections](#comparison-setup)
count ordinary landed singles from full HP at effective 0% land effect
without healing or special effects. Reach and turn order depend on play.

## Battle12 compared with Battle11

**Bypassing the guards pays off if the party can reach the Death Archer.**
The cave Hobgoblin and this Archer both use `LEADER` orders. Here, with
Bowie alive, killing Archer 128 queues the remaining enemies for removal
during death processing. That gives a reason to bypass five Hobgoblins,
but getting Bowie close can still cost the fight.

The Archer shoots at exactly two squares. Lv9 Bowie needs 4–5 hits to
remove its 27 HP and falls to two arrows. Avoiding that distance and
bringing help improves the odds of a rush.
Even keeping other enemies busy costs Jaha. Against the same
Lv9 Jaha, a cave Dwarf needed 2–3 hits at 8–10 damage each. An Evil Cloud
needs just two at 11–13.

**Watch the Death Monk assigned to follow the Archer.** At 18 HP or less
the living Archer meets the healing cutoff. The Monk knows `HEAL 2`, but
this AI branch requires at least 5 MP to pass the check and then positions
for `HEAL 1` (range 0–1, power 15). If the Monk can get adjacent and heal
the Archer, count the hits needed again.

| Matchup | `L_ref` Lv9 | `L_grind` Lv16 |
| --- | --- | --- |
| Bowie → Death Archer | 25/27/13 · 6–8 damage · 4–5 hits | 36/36/21 · 13–17 damage · 2–3 hits |
| Death Archer → Bowie | 25/27/13 · 13–15 damage · 2 hits | 36/36/21 · 7 damage · 6 hits |
| Evil Cloud → Jaha | 19/26/17 · 11–13 damage · 2 hits | 27/32/27 · 3 damage · 9 hits |

[Battle11 original roster](../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md#ten-enemies-base-definitions-and-no-repeat-substitution) ·
[Battle12 roster, spells and regions](../../../research/chapters/eastern-parmecia/battle12-initialization-and-first-control.md) ·
[Monk healing choice](../../../research/chapters/eastern-parmecia/battle12-initialization-and-first-control.md#all-twelve-enemies-and-complete-selected-definitions) ·
[Leader clear](../../../research/chapters/eastern-parmecia/battle12-outcomes-through-bedoe-entry.md#battle12-outcome-and-return-order)

## Battle13 compared with Battle12

**In Polca, give Sarah a chance to live until she can act again.** All
four Archers are ordinary enemies now. The same clear depends on Master
Mage 128 in the southwest, followed by an Archer and a Black Monk.
Lv10 Bowie needs only 3–4 hits to drop the Mage. If he breaks away,
who will keep the five Zombies off Sarah?
Gerhalt joins in the scene but needs to be alive and among the first twelve
active members to deploy. Peter can take orders on eligible turns if the
forced-AI flag has cleared and he is deployed. Neutral Luke has no turn on
the first visit.

A Zombie can deal 21 in a single ordinary hit, enough to fell full-HP
Lv10 Sarah. Let Jaha of the same level take that hit and ATT 32 meets
DEF 19 for 11–13 damage. With 21 HP he survives at least one, leaving a
chance for help if someone can act before the second. Closing ranks risks
sharing the Mage's `BLAZE 2` (range 1–2, radius 1). Even when Lv20 Jaha
takes only 1 from the Black Monk's ordinary attack, physical DEF cannot
stop area fire.

| Matchup | `L_ref` Lv10 | `L_grind` Lv20 |
| --- | --- | --- |
| Bowie → Master Mage | 26/28/14 · 8–10 damage · 3–4 hits | 42/40/25 · 18–22 damage · 2 hits |
| Zombie → Sarah | 20/20/11 · 17–21 damage · 1–2 hits | 31/27/18 · 12–14 damage · 3 hits |
| Black Monk → Jaha | 21/31/19 · 12–14 damage · 2 hits | 32/40/32 · 1 damage · 32 hits |

[Battle13 roster, control and terrain](../../../research/chapters/eastern-parmecia/battle13-initialization-and-first-control.md) ·
[Gerhalt's scene and admission](../../../research/chapters/eastern-parmecia/bedoe-return-through-battle13-admission.md) ·
[Leader clear](../../../research/chapters/eastern-parmecia/battle13-outcomes-through-polca-raft-grant.md#battle13-outcome-selection-and-return)

## Battle14 compared with Battle13

**Who takes the next Golem in the desert?** Neither the Master Mage nor
Golem 128 can trigger a sweep. Bowie must survive all fifteen enemies.
The four Golems are slow (MOV 4). If they can be drawn apart, there may
be time to switch defenders or heal before the next arrives. Actual routes
and any special movement penalty on sand are **Unknown**.

A Golem has only 24 HP, three fewer than a Zombie, but DEF rises from
20 to 24. Lv11 Bowie deals 8–10 per hit to a Zombie and needs 3–4 hits.
He needs four against a Golem and falls to two himself. Even Lv11 Jaha
with a Middle Axe needs 3–4. He too falls in two (ATT 35 against DEF 20 deals 13–15),
so check who can help before sending him in.
If both defer promotion to Lv20, each needs two hits against a Golem and
Bowie also needs two against a Zombie. Remaining HP and nearby support
then matter more in choosing a defender.

| Matchup | `L_ref` Lv11 | `L_grind` Lv20 |
| --- | --- | --- |
| Golem → Bowie | 28/30/15 · 16–20 damage · 2 hits | 42/40/25 · 8–10 damage · 5–6 hits |
| Bowie → Golem | 28/30/15 · 6 damage · 4 hits | 42/40/25 · 12–16 damage · 2 hits |
| Jaha → Golem | 22/32/20 · 6–8 damage · 3–4 hits | 32/40/32 · 12–16 damage · 2 hits |

[Battle14 region request, roster and terrain](../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) ·
[Battle10 terrain selection](../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md) ·
[Battle14 clear and drop](../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md#terminal-power-stick-victory-and-retreats)

**Confirmed repeat boundary.** Mage 131 holds an Iron Rod on first entry.
The Power Stick drop requires the enemy to carry it.
With Battle14 incomplete, the desert helper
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

## Comparison setup

Compare fresh first visits on Normal, from Mount Volcano to Polca and the
Southeast Desert. Enemy stats are **HP / final ATT / DEF**. Normal final ATT
uses `floor(base ATT × 5 / 4)` plus equipped ATT. Counts describe enemy
placements grouped by type. Each encounter's operating area uses a separate
terrain payload decoded into a 48×48 array. Exact routes, contact tile effects
and natural AI timing are **Unknown**.

| Battle | **Confirmed** first-visit roster |
| --- | --- |
| 12 | **5/12 placements of new types**: 1 Death Archer **27/28/19**, 1 Evil Cloud **22/30/18**, 3 Death Monks **23/27/14**. **7/12 retained types**: 5 Hobgoblins **21/25/19** (up from 1) and 2 Witches **21/19/12** (unchanged). The 2 Dark Dwarves, 2 Hunter Goblins and 3 Vampire Bats leave. |
| 13 | **7/16 placements of new types**: 1 Master Mage **28/25/18**, 1 Black Monk **30/33/18**, 5 Zombies **27/32/20**. **9/16 retained types** at unchanged stats: 4 Death Archers (up from 1), 2 Evil Clouds (up from 1), 3 Hobgoblins (down from 5). The Witches and Death Monks leave. |
| 14 | **4/15 placements of a new type**, all Golems **24/35/24**. **11/15 retained types** at unchanged stats: 4 Zombies (down from 5), 2 Death Archers (down from 4), 2 Evil Clouds, 1 Master Mage and 2 Black Monks (up from 1). All Hobgoblins leave. |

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
