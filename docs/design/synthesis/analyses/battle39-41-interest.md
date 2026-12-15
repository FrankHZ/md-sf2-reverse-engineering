# Battle39–41 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle39-41-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

**Can equipping the Force Sword end the fight before an ally falls?** Count the hits with the old sword against Hydra,
then see what the new one does against Odd Eye's 200 HP. At the tower even a possible two-hit finish depends on who can reach Kazin first.

With Bowie alive, defeating the leader can clear each field. These **inferences** assume fresh entry on US retail Normal
with Bowie, Jaha and Kazin deployed after ordinary promotion at Lv20. The [two levels](#comparison-setup) use
[specific equipment](#two-level-strength-comparison), full HP, ordinary hits, 0% effective land effect,
neutral spell resistance and no healing. Hits do not translate directly into rounds.

## Battle39 compared with Battle38

Still on Map66, the shrine approach narrows from 32 tiles to 23 and loses the nine Burst Rocks.
The only newcomer among 14 living enemies is the leader. Hydra has just 70 HP, 110 fewer than Geshp,
no spells and one turn entry per round. Yet against 62 DEF lower-level Bowie deals only 10–12
with the Great Sword. That still takes **6–7 hits**.

How much time can Jaha buy by taking a hit? Hydra's 120 ATT deals 35–45 to lower-level Jaha,
8–10 less at the endpoints than against Bowie. But Jaha has only 64 HP and two hits fell either ally.
Only at the higher level can Jaha survive a third hit on some rolls.
If Hydra can act again, sharing the damage is safer than asking one ally to absorb it all.

[Opening and terrain](../../../research/chapters/final-confrontations-ending/battle39-opening-and-first-control.md) ·
[Leader clear and drops](../../../research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md)

## Battle40 compared with Battle39

Among the 20 living enemies both Hydras are now ordinary foes. Odd Eye has 200 HP, 119 ATT and 54 DEF.
Check Bowie's equipment first. Once the party retrieves the Force Sword at the shrine,
selecting the held sword opens Devils Head without consuming or equipping it.

At the same lower Hero Lv18, switching swords raises ATT from 74 to 91.
The Great Sword takes **10–13 hits**. The Force Sword takes **6–7**, matching the Hydra fight.
The higher estimate drops from 7–9 to 5–6. But Odd Eye gets two turn entries per round,
possibly separated by other turns. Two ordinary hits fell lower-level Bowie.
If several allies close together, the zero-MP lightning beam `ODDEYE 1` (range 1–3, radius 1)
can cost several targets 19–25 HP apiece.

On the way north the first two regions can each trigger a scene that changes the map layout.
Movement and land effect still use separate battle terrain. A Counter Sword drop from Odd Eye requires
a qualifying kill and a roll of zero out of 32 possible results.

[Opening and roster](../../../research/chapters/final-confrontations-ending/battle40-initialization-and-opening.md) ·
[Regions, layout and turn queue](../../../research/chapters/final-confrontations-ending/battle40-regions-terrain-and-first-control.md) ·
[Leader clear and drops](../../../research/chapters/final-confrontations-ending/battle40-outcomes-and-odd-eye-aftermath.md)

## Battle41 compared with Battle40

Outside the tower there are still 20 living enemies. Reaper has only 82 HP, 110 ATT, 49 DEF and one turn entry per round.
Two lower-level Force Sword hits deal **68–88**. At the minimum that leaves 14 HP.
Can someone cover the gap if the party risks grouping up within reach of the confusing `MUDDLE 2` (range 1–2, radius 2)?

Check who is near Kazin first. Demon Masters increase from one to three.
`FREEZE 4` deals 48–62 at range 1–3. Lower-level Kazin has 53 HP in the previous fight and 56 here.
One hit can fell him in either. The higher 73 HP guarantees surviving one.
If the finish has to wait, get Kazin clear of the ice casters. Up front, two Chaos Dragons can use
`SNOW 2` (zero MP) at adjacency for 27–35 each against Bowie.
Should the Blue Shaman heal with radius-2 `AURA 3`, those two or three sword hits may no longer suffice.

[Opening, terrain and regions](../../../research/chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md) ·
[Leader clear and Holy Staff](../../../research/chapters/final-confrontations-ending/battle41-outcomes-and-ancient-tower-stairway.md)

## Comparison setup

**Confirmed.** Count living enemies including leaders on fresh US retail Normal entry. Enemy ATT and DEF include difficulty and equipment.
[Battle38 baseline](battle36-38-interest.md#battle38-compared-with-battle37)

**Inferred.** For the two comparison levels, take the lower median of the ordinary
opening enemies for `L_ref` and their highest stored level +6 for `L_grind`. The latter
is the last nonzero base kill-EXP bracket against that ordinary maximum. Keep the
three leaders out of both calculations.
[Level and EXP method](battle-growth-baseline.md#use-the-two-comparison-levels)

| Battle | Ordinary opening levels by count | Leader | Effective `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 39 | Lv35 ×3, Lv36 ×3, Lv38 ×7 | Lv39 Hydra | 38 / 44 |
| 40 | Lv36 ×5, Lv38 ×6, Lv39 ×2, Lv40 ×5, Lv42 ×1 | Lv80 Odd Eye | 38 / 48 |
| 41 | Lv39 ×5, Lv40 ×8, Lv41 ×2, Lv42 ×4 | Lv41 Reaper | 40 / 48 |

## Two-level strength comparison

**Inferred.** Use living, active Bowie, Jaha and Kazin, with ordinary Church
promotions at displayed Lv20 from `SDMN / WARR / MAGE` to `HERO / GLDT / WIZ`.
Carry forward projected HP / MP / base ATT / DEF of **42 / 14 / 28 / 25**,
**32 / 0 / 27 / 32** and **26 / 40 / 13 / 18** respectively. Add cumulative
promoted growth at displayed level (effective level −20). This rounds the
cumulative gain once and omits per-level randomness and its one-point
correction. Pacalon's regular stock supplies Great Sword (+29 ATT), Large Axe
(+25) and Indra Staff (+25). Keep Jaha's and Kazin's weapons throughout. For
Bowie use Great Sword in Battle39 and assume the party retrieves Force Sword
(+46) through Shrine Search and equips it on him for both levels in Battles40
and 41. Opening Devils Head uses the held sword without consuming it or
equipping it. The extra Battle40 row holds Great Sword fixed to show the
equipment difference at the same levels.
[Growth and promotion](battle-growth-baseline.md#cross-the-promotion-boundary) ·
[Jaha's recruitment](../../../research/chapters/grans-opening/battle01-to-battle02-content-route.md) ·
[Kazin's recruitment](../../../research/chapters/grans-opening/battle03-to-battle04-content-route.md#hawel-house-content-and-caller-state) ·
[Pacalon's stock](../../../research/chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md#shop-catalogs-and-priest-boundary) ·
[Force Sword receipt and use](../../../research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md#map42-attraction-extraction-and-mandatory-inventory)

| Battle | Displayed levels for `L_ref` / `L_grind` | Bowie HP / MP / ATT / DEF | Jaha HP / ATT / DEF | Kazin HP / MP / ATT / DEF |
| --- | --- | --- | --- | --- |
| 39 | 18 / 24 | 77 / 20 / 74 / 65 → 90 / 21 / 80 / 79 | 64 / 71 / 75 → 75 / 78 / 91 | 53 / 65 / 47 / 41 → 64 / 74 / 50 / 49 |
| 40 | 18 / 28 | 77 / 20 / 91 / 65 → 98 / 23 / 101 / 88 | 64 / 71 / 75 → 82 / 83 / 101 | 53 / 65 / 47 / 41 → 73 / 80 / 52 / 54 |
| 41 | 20 / 28 | 81 / 20 / 93 / 69 → 98 / 23 / 101 / 88 | 67 / 74 / 80 → 82 / 83 / 101 | 56 / 68 / 48 / 43 → 73 / 80 / 52 / 54 |

Bowie has `BOLT 2` at the lower level and `BOLT 3` at the upper
level in each comparison. Kazin has learned `BLAZE 4` throughout.

For a landed physical hit at effective 0% defender land effect, start at
`max(ATT − DEF, 1)`. For the listed enemy spell casts against neutral
resistance, start at `floor(power × 5/4)` from their enhanced spell power.
The beam, `FREEZE 4` and `SNOW 2` have base powers of 20, 50 and 28 respectively.
If this starting damage is `d`, two rolls each subtract up to
`floor(d/8)`. The table gives damage per hit and the best-to-worst count
of hits to exhaust full HP. Counts exclude healing, criticals, additional
attacks and counters. For example, Hydra against Lv18 Hero starts at
`120 − 65 = 55`, and the two rolls can take off 6 each.
[Physical math](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Spell math](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| Battle and matchup | `L_ref` damage · hits | `L_grind` damage · hits |
| --- | --- | --- |
| 39 Hydra → Bowie | 43–55 · 2 | 31–41 · 3 |
| 39 Hydra → Jaha | 35–45 · 2 | 23–29 · 3–4 |
| 39 Bowie → Hydra | 10–12 · 6–7 | 14–18 · 4–5 |
| 40 Odd Eye physical → Bowie | 42–54 · 2 | 25–31 · 4 |
| 40 Odd Eye beam → Bowie | 19–25 · 4–5 | 19–25 · 4–6 |
| 40 Bowie → Odd Eye, Force Sword | 29–37 · 6–7 | 37–47 · 5–6 |
| 40 Bowie → Odd Eye, Great Sword | 16–20 · 10–13 | 24–30 · 7–9 |
| 40/41 Demon Master `FREEZE 4` → Kazin | 48–62 · 1–2 | 48–62 · 2 |
| 41 Reaper → Bowie | 31–41 · 2–3 | 18–22 · 5–6 |
| 41 Bowie → Reaper | 34–44 · 2–3 | 40–52 · 2–3 |
| 41 Chaos Dragon `SNOW 2` → Bowie | 27–35 · 3 | 27–35 · 3–4 |

**Unknown.** Natural arrival levels and growth, equipment actually held or
equipped, contact land effect, actual AI choices and turn order, which regions
or drops players reach, and completed scene or presentation behavior.
[Remake capability status](../../../../remake/docs/capability-status.md)

## Source notes

The English research owners retain USA retail provenance. Fixed source is
SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.

| Check | Pinned source |
| --- | --- |
| Opening roster, layout and leaders | `spriteset38.asm`–`spriteset41.asm`, `enemydefs.asm`, `battlemapcoords.asm`, `terrainentries.asm`, `custombackgrounds.asm` and `enemyleaderpresence.asm`. |
| Skills, regions and drops | `spelldefs.asm`, `spellelements.asm`, `castspell.asm`, `AdjustSpellPower`, `GenerateBattleTurnOrder`, `regionactivatedcutscenes.asm` and `enemyitemdrops.asm`. |
| Party projections | `allystats00.asm`, `allystats03.asm`, `allystats04.asm`, `growthcurves.asm`, `promotions.asm`, `itemdefs.asm` and `shopinventories.asm` (zero-based index 10). |
