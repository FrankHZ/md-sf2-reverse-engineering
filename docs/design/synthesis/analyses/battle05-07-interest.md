# Battle05–07 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle05-07-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Battle03–04 pilot](battle-interest-pilot.md) ·
[Growth baseline](battle-growth-baseline.md)

**A Knight is almost down. Is finishing him worth leaving another enemy alone?**
In Galam Castle that last hit can end the fight. On the road a delay can cost
all the damage already dealt. In the Ancient Tower, check whether Sarah can
still heal the party before counting on another exchange.

**Inferred tactics** for first visits on Normal assume active, recruited
Bowie, Sarah and Jaha in starting classes with starting weapons.
The [two projections](#comparison-setup)
give ally HP / equipped ATT / DEF, damage and hits to defeat a full-HP target.
Count ordinary landed singles at effective 0% land effect, without healing or
special effects. These counts say nothing about who acts next.

## Battle05 compared with Battle04

**Can Bowie survive until the Knight falls?** In Battle04 killing the lead
Archer still left the rest to fight. Here, if the Knight in slot 128 is
down and Bowie is alive on return from the battle scene, the remaining
enemies are cleared and the victory check sees none left. Chasing a distant
Archer when someone can land the finishing blow gives the enemy another chance.

Getting close is the risk. Archers shoot at exactly two squares, but the
Knight's Short Spear reaches one or two. Against his ATT 17 all three Lv3
allies survive one hit and fall on the second. Lv9 Jaha takes just 1 damage.
Even with Jaha facing the Knight, a rush can still expose Bowie to two Mages
whose `BLAZE 1` bypasses physical DEF at range 1–2.

| Defender | `L_ref` Lv3 | `L_grind` Lv9 |
| --- | --- | --- |
| Bowie | 15/11/6 · 9–11 damage · 2 hits | 25/18/13 · 4 damage · 7 hits |
| Sarah | 13/10/6 · 9–11 damage · 2 hits | 19/14/10 · 7 damage · 3 hits |
| Jaha | 12/16/10 · 7 damage · 2 hits | 19/22/17 · 1 damage · 19 hits |

[Battle04 comparison](battle-interest-pilot.md#battle04-compared-with-battle03) ·
[Battle05 layout and roster](../../../research/chapters/grans-opening/battle05-initialization-and-first-control.md) ·
[Knight clear trigger](../../../research/chapters/grans-opening/battle05-to-battle06-content-route.md#battle05s-defeated-consumer-and-outcomes)

## Battle06 compared with Battle05

**On the road, when should everyone focus on one Knight?** Bowie must survive
all nine enemies. Both Knights still have 16 HP and DEF 11, but the Dark
Cleric to the south knows `HEAL 1`. Reverse the matchup and watch what each
5 damage from Lv3 Jaha does to the Cleric's options.

One hit leaves 11 HP, above the healing cutoff of two-thirds. Two leave 6 HP.
If the Cleric can act, reach a casting position and select the Knight, one
heal can restore all 10 missing HP (range 0–1, power 15, 3 MP from an initial 7).
If allies can supply the remaining 6 damage in time, concentrating attacks
protects the work of both hits. If the Cleric is out of reach, there may be
time to deal with another immediate threat.

Lv9 Jaha can finish in two hits if both land before healing. Buying and
equipping the Short Sword raises Lv3 Bowie's ATT from 11 to 13 and cuts
his solo count from 16 to 8. His single hit still leaves 4 of those 6 HP.

| Attacker | `L_ref` Lv3 | `L_grind` Lv9 |
| --- | --- | --- |
| Bowie | 15/11/6 · 1 damage · 16 hits | 25/18/13 · 7 damage · 3 hits |
| Sarah | 13/10/6 · 1 damage · 16 hits | 19/14/10 · 3 damage · 6 hits |
| Jaha | 12/16/10 · 5 damage · 4 hits | 19/22/17 · 9–11 damage · 2 hits |

[Battle06 layout and roster](../../../research/chapters/grans-opening/battle06-opening-and-first-control.md) ·
[Battle06 outcome check](../../../research/chapters/grans-opening/battle06-to-battle07-content-route.md#battle06-outcome-and-return-consumers)

## Battle07 compared with Battle06

**In the tower the party's own heal can fail.** The Cleric can still undo
damage, but if a Dark Smoke threatens Sarah, finishing it before it acts
again may matter more than pursuing a distant wounded Knight. Bowie must
still survive all ten enemies.

Each of the two Smokes can enter the queue twice per round. The entries need
not be consecutive. One Smoke's ordinary hit (ATT 22) can fell any Lv3 ally
here, and Lv9 Sarah falls on the second. Even if she lives to act, Silence
from a critical or `DISPEL 1` (range 1–2, radius 1, 5 MP from an initial 20)
can prevent her from healing.

Kazin's fire exploits their weakness, but one cast can silence both him and
Sarah if they share the area. Separating them where they can still support
the fight reduces that risk. The Smoke still needs to reach its support
choice and find a reachable area that scores high enough.
Jaha has no learned spell, so `DISPEL 1` cannot
affect him and his axe remains an option for the last hit. Actual actions,
targets and Silence outcomes are **Unknown**.

| Defender | `L_ref` Lv3 | `L_grind` Lv9 |
| --- | --- | --- |
| Bowie | 15/11/6 · 12–16 damage · 1–2 hits | 25/18/13 · 7–9 damage · 3–4 hits |
| Sarah | 13/10/6 · 12–16 damage · 1–2 hits | 19/14/10 · 10–12 damage · 2 hits |
| Jaha | 12/16/10 · 10–12 damage · 1–2 hits | 19/22/17 · 5 damage · 4 hits |

[Battle07 layout, roster and spell operands](../../../research/chapters/grans-opening/battle07-opening-and-first-control.md) ·
[DISPEL and Silence](../../contracts/battle/spell-resolution.md#confirmed-dispel-1-spell-gate-and-recast) ·
[Battle07 outcome check](../../../research/chapters/grans-opening/battle07-outcomes-and-aftermath-handoff.md#outcome-branches-and-caller-order)

## Comparison setup

Follow the first visits on Normal in campaign order, from the castle escape to
the road back to Granseal and then the Ancient Tower. Enemy entries give
**HP / final ATT / DEF**, with the enemy difficulty adjustment and equipment
already included in ATT. Counts describe the live enemy placements at entry.
[Pre-voyage coverage audit](pre-voyage-battle-model-coverage.md#coverage-by-encounter)

| Battle | **Confirmed** first-visit roster |
| --- | --- |
| 05 | **3/8 new**: 1 Galam Knight **16/17/11**, 2 Galam Mages **14/15/9**. **5/8 retained types**: 3 Soldiers **11/15/10** and 2 Archers **15/15/10**, both counts unchanged. All 3 Huge Bats leave. |
| 06 | **1/9 new**: 1 Dark Cleric **15/18/11**. **8/9 retained types**: 3 Soldiers **11/15/10**, 2 Knights **16/17/11**, 2 Mages **14/15/9**, 1 Archer **15/15/10**. |
| 07 | **2/10 new**: 2 Dark Smokes **18/22/13**. **8/10 retained types**: 3 Knights **16/17/11**, 3 Archers **15/15/10**, 1 Mage **14/15/9**, 1 Cleric **15/18/11**. All 3 Soldiers leave. Mage `BLAZE 1` and Cleric `HEAL 1` stay. |

### Two level references

The controlled starting parties used for the earlier comparisons precede this
sequence. Use the count-weighted median stored level of each ordinary enemy
roster for `L_ref` and its highest level plus six for `L_grind`. The lower
middle is used for an even count. All three battles give the same levels.

| Battle | Ordinary enemy levels by count | Separately considered | `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 05 | 3 at Lv2, 4 at Lv3 | 1 Lv3 Knight in the clear-trigger slot | 3 / 9 |
| 06 | 3 at Lv2, 6 at Lv3 | — | 3 / 9 |
| 07 | 8 at Lv3 | 2 Lv7 Dark Smokes | 3 / 9 |

Lv9 gives a difference of +6 against Lv3 for the last nonzero base kill-EXP
bracket (10). Against Lv2, the difference is +7 and the base kill award is zero.
Against a Lv7 Dark Smoke, the difference is only +2 and the base is still 50.
The final action award has a minimum of 1. The Lv9 taper describes the ordinary
roster. The Smokes retain a substantially higher base award at that level.
[Level selection and EXP rules](battle-growth-baseline.md#use-the-two-comparison-levels)

These anchors describe first-visit enemy data. Access to completed repeats and
the time needed to reach the higher level in ordinary play are **Unknown**.

### Legal party and weapons

Use living, joined and active Bowie (`SDMN`), Sarah (`PRST`) and Jaha
(`WARR`), who have Lv1 start records. Both sampled displayed levels are legal
in their joining classes without promotion and equal their EXP effective levels.
Lv3 is the same ordinary-roster comparison anchor for each battle. The table
assumes Jaha was recruited before this sequence.
[Growth and loadout records](battle-growth-baseline.md#equipment-and-learned-spells) ·
[Jaha's recruitment](../chapters/grans-opening/battle01-return-through-battle02.md)

Kazin joins before Battle04 as a Lv4 `MAGE`. Slade follows in the escape and
joins as a Lv5 `THIF` after the first Battle05 victory. Optional Kiwi can join
after Battle06 as a Lv7 `TORT`. Their joining levels come from
`allystartdefs.asm:table_AllyStartDefinitions`. Each sits outside the Lv3
stat comparison. Kazin learns `BLAZE 2` at Lv5 while unpromoted, per
`allystats04.asm`.
[Kazin's admission](../../../research/chapters/grans-opening/battle03-to-battle04-content-route.md) ·
[Slade's recruitment](../../../research/chapters/grans-opening/battle05-to-battle06-content-route.md#after-program-jewel-recruitment-and-return) ·
[Kiwi's recruitment](../../../research/chapters/grans-opening/battle06-to-battle07-content-route.md#granseal-content-recruitment-and-followers)

Keep the Wooden Sword (+3 ATT), Wooden Rod (+3) and Short Axe (+5) equipped.
Captivity changes who appears and follows in the field. The documented
captivity and guard scripts leave the force's equipment in place. Short Sword
and Short Rod are available at the Galam F663 weapon counter before Battle05,
each adding 5 ATT in place of 3. Shop stock comes from `shopinventories.asm`
at index 1 and the bonuses from `itemdefs.asm` entries 57 and 86. The Battle06
comparison shows how buying the sword changes one threshold. Actual purchases, party
levels and realized growth are **Unknown**.
[Captivity and inventory](../../../research/chapters/grans-opening/battle04-to-battle05-content-route.md#entities-and-persistent-state) ·
[Original shop selection](../../../../remake/docs/content/profiles-and-trust.md#finite-galam-shop-admission)

### Calculate the displayed stats and hits

The growth inputs below are `start → projected30`. The cumulative fractions
are `17/256` and `70/256` for LINEAR at Lv3 and Lv9, and `22/256` and
`82/256` for EARLY. Unmarked curves are LINEAR.

| Ally | HP | Base ATT | DEF | MP used here |
| --- | --- | --- | --- | --- |
| Bowie | 12 → 58 | 6 → 40 | 4 → 36 | — |
| Sarah | 11 → 41 | 6 → 26 | 5 → 25 | 10 → 42 EARLY |
| Jaha | 9 → 41 EARLY | 9 → 37 | 7 → 45 | — |

Calculate `start + floor(((projected30 − start) × cumulative + 128) / 256)`,
where `cumulative` is the numerator above. Add the weapon bonus to base ATT.
For example, Jaha's Lv3 DEF is `7 + floor((38 × 17 + 128) / 256) = 10`.
Sarah projects to 13 MP with `HEAL 1` at Lv3 and 20 MP with `HEAL 2` and
`DETOX 1` at Lv9. Cumulative targets are representative growth projections.
[Growth formula and pinned records](battle-growth-baseline.md#estimate-base-stats-from-the-cumulative-curve)

For a legal ordinary hit on a full-HP defender with **effective 0% land effect**,
use `d = floor(max(ATT − DEF, 1) × 256 / 256)`. The damage interval is
`max(d − 2 × floor(d / 8), 1)` through `max(d, 1)`. Round HP divided by
the high and low endpoints up for the fewest and most landed hits. The three
matchups use ordinary physical damage without an anti-air bonus. They assume
single landed hits with no critical, double, counter, healing or status changes.
The hit count measures the damage threshold for a full-HP defender.
[Integer resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Final damage floor](../themes/battle-numbers.md#2-physical-damage-terrain-land-effect-and-follow-ups)

Each map has a 48×48 decoded terrain payload.
Exact passable routes, tile effects for a particular exchange and natural AI
contact timing are **Unknown** in these comparisons.
