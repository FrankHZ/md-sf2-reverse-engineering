# Battle05–07 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle05-07-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Battle03–04 pilot](battle-interest-pilot.md) ·
[Growth baseline](battle-growth-baseline.md)

## Comparison setup

Follow the first visits on Normal in campaign order, from the castle escape to
the road back to Granseal and then the Ancient Tower. Enemy entries give
**HP / final ATT / DEF**, with the enemy difficulty adjustment and equipment
already included in ATT. Counts describe the live enemy placements at entry.
[Pre-voyage coverage audit](pre-voyage-battle-model-coverage.md#coverage-by-encounter)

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

Each section gives the selected map's operating dimensions, separately from its
48×48 decoded terrain payload. The placement notes describe the formation.
Exact passable routes, tile effects for a particular exchange and natural AI
contact timing are **Unknown** in these comparisons.

## Battle05 compared with Battle04

**Inferred.** The castle keeps five Galam troops and trades the three flying
Bats for two ranged casters and a harder-hitting Knight. The most consequential
change is the Knight's role in the clear, alongside the Mages' ability to
deal damage that bypasses physical DEF.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster | **3/8 new**: 1 Galam Knight **16/17/11**, 2 Galam Mages **14/15/9**. **5/8 retained types**: 3 Soldiers **11/15/10** and 2 Archers **15/15/10**, both counts unchanged. All 3 Huge Bats leave. |
| Strength and reach | The Knight raises the previous roster maxima by +1 HP, +2 ATT and +1 DEF. Its Short Spear reaches 1–2, while the retained Archers still shoot at exactly 2. |
| New magic | Each Mage starts with 5 MP and `BLAZE 1` (2 MP, range 1–2, radius 0, power 6). Two casts fit the starting budget if eligible targets and turns are available. |
| Boss and clear | The slot 128 Knight is the clear target on the battlescene return path. If Bowie is alive and that Knight is down, the special position/HP reset clears the remaining live enemy slots. The regular victory check then sees zero enemies. The trigger depends on that caller. |
| Map and terrain | Castle interior, Map16. The party starts west of the Knight and its followers in a 24×14 area. The selected payload is `BattleTerrain05`, with a fixed castle background. There is one activation region. |

[Battle04 comparison](battle-interest-pilot.md#battle04-compared-with-battle03) ·
[Battle05 layout and roster](../../../research/chapters/grans-opening/battle05-initialization-and-first-control.md) ·
[Knight clear trigger](../../../research/chapters/grans-opening/battle05-to-battle06-content-route.md#battle05s-defeated-consumer-and-outcomes)

**Knight → ally.** The Knight has ATT 17. Cells give the ally's
**HP / equipped ATT / DEF**, followed by damage per hit and hits to defeat.

| Defender | `L_ref` Lv3 | `L_grind` Lv9 |
| --- | --- | --- |
| Bowie | 15/11/6 · 9–11 damage · 2 hits | 25/18/13 · 4 damage · 7 hits |
| Sarah | 13/10/6 · 9–11 damage · 2 hits | 19/14/10 · 7 damage · 3 hits |
| Jaha | 12/16/10 · 7 damage · 2 hits | 19/22/17 · 1 damage · 19 hits |

**Inferred.** The Knight drops all three Lv3 projections in two ordinary hits;
the Lv9 Jaha projection takes only 1 damage per hit, while the Mages' fire
damage and the Knight's clear trigger remain distinct from that physical margin.

## Battle06 compared with Battle05

**Inferred.** The same Galam core returns outside with one extra Knight and
one fewer Archer. The new Dark Cleric changes the value of leaving an enemy
wounded. The Knight counts like any other enemy in the victory check.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster | **1/9 new**: 1 Dark Cleric **15/18/11**. **8/9 retained types**: 3 Soldiers **11/15/10**, 2 Knights **16/17/11**, 2 Mages **14/15/9**, 1 Archer **15/15/10**. |
| Strength and new magic | The Cleric adds +1 to the previous ATT maximum, with the same roster maxima for HP and DEF. It has 7 MP and `HEAL 1` (3 MP, range 0–1, radius 0, power 15), enough MP for two casts. The healing command needs a reachable living target at or below two-thirds HP. Both Mages retain `BLAZE 1`. |
| Clear | Defeat all nine enemies with Bowie alive. The Cleric in slot 128 does not trigger a boss clear. |
| Map and terrain | The road returns to the Map66 overworld used in Battle04, with a different 20×32 operating area and its own `BattleTerrain06` payload. The party starts in the north. The Cleric and one Mage are in the far southern group, with one activation region for that group. |

[Battle06 layout and roster](../../../research/chapters/grans-opening/battle06-opening-and-first-control.md) ·
[Battle06 outcome check](../../../research/chapters/grans-opening/battle06-to-battle07-content-route.md#battle06-outcome-and-return-consumers)

**Ally → Knight.** The Knight has 16 HP and DEF 11. Cells give the ally's
**HP / equipped ATT / DEF**, then damage per hit and hits to defeat the Knight.

| Attacker | `L_ref` Lv3 | `L_grind` Lv9 |
| --- | --- | --- |
| Bowie | 15/11/6 · 1 damage · 16 hits | 25/18/13 · 7 damage · 3 hits |
| Sarah | 13/10/6 · 1 damage · 16 hits | 19/14/10 · 3 damage · 6 hits |
| Jaha | 12/16/10 · 5 damage · 4 hits | 19/22/17 · 9–11 damage · 2 hits |

**Inferred.** Two Lv3 Jaha hits leave the Knight at 6 of 16 HP, eligible for a
reachable `HEAL 1` that can undo both hits. Two Lv9 Jaha hits finish the
Knight if both land before healing. If Bowie buys and equips the Short Sword,
his Lv3 attack rises from 11 to 13, changing 16 hits to 8. The Cleric adds a
conditional recovery window whose timing the two-level table leaves open.

## Battle07 compared with Battle06

**Inferred.** Galam troops still make up most of the encounter. The two Dark
Smokes account for the numerical jump and also threaten another action in the
same round and Silence on the party's casters. Sarah's healing and Kazin's
fire spells are exposed to `DISPEL 1`. Jaha has no learned spell, so the
spell's target gate makes him immune to it.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster | **2/10 new**: 2 Dark Smokes **18/22/13**. **8/10 retained types**: 3 Knights **16/17/11**, 3 Archers **15/15/10**, 1 Mage **14/15/9**, 1 Cleric **15/18/11**. All 3 Soldiers leave. Mage `BLAZE 1` and Cleric `HEAL 1` stay. |
| Strength and movement | The Smokes raise the previous HP/ATT/DEF maxima by +2/+4/+2. They hover, have a Silence critical and can each enter the round queue twice. The ten enemies can supply twelve queue entries before play changes the state. |
| New magic | Each Smoke has 20 MP and `DISPEL 1` (5 MP, range 1–2, radius 1). It can inflict Silence on targets with known spells. The Smokes also have fire weakness, relevant to Kazin's `BLAZE`. At Lv5 he gains radius 1 with `BLAZE 2` (6 MP, range 1–2, power 10). |
| Clear | Defeat all ten enemies with Bowie alive. Neither Smoke alone ends the battle. Galam and the other first-visit neutral actors have zero HP and no turns in the fight. |
| Map and terrain | Ancient Tower interior, Map58, with a fixed tower background. The 28×38 area selects `BattleTerrain07`. The party starts at the south end, with enemies distributed at several depths and four activation regions. |

[Battle07 layout, roster and spell operands](../../../research/chapters/grans-opening/battle07-opening-and-first-control.md) ·
[DISPEL and Silence](../../contracts/battle/spell-resolution.md#confirmed-dispel-1-spell-gate-and-recast) ·
[Battle07 outcome check](../../../research/chapters/grans-opening/battle07-outcomes-and-aftermath-handoff.md#outcome-branches-and-caller-order)

**Smoke → ally.** Each Smoke has ATT 22. Cells give the ally's
**HP / equipped ATT / DEF**, then damage per hit and hits to defeat.

| Defender | `L_ref` Lv3 | `L_grind` Lv9 |
| --- | --- | --- |
| Bowie | 15/11/6 · 12–16 damage · 1–2 hits | 25/18/13 · 7–9 damage · 3–4 hits |
| Sarah | 13/10/6 · 12–16 damage · 1–2 hits | 19/14/10 · 10–12 damage · 2 hits |
| Jaha | 12/16/10 · 10–12 damage · 1–2 hits | 19/22/17 · 5 damage · 4 hits |

**Inferred.** One high-damage hit can fell any Lv3 representative. Lv9 Sarah
still falls in two ordinary hits. Even the larger Lv9 margins omit the Smokes'
extra turns and both routes to Silence. Their actual action choices, reachable
casts and status outcomes remain **Unknown**.
