# Battle39–41 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle39-41-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

## Comparison setup

**Confirmed.** Compare first-entry opening rosters in US retail Normal. A new type
is absent from the preceding opening roster. Count living leaders in the roster
total and keep hidden placements separate. Enemy HP / ATT / DEF uses current
ATT and DEF after difficulty and equipment.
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

## Battle39 compared with Battle38

**Confirmed.** The opening grows **11 → 14** live. Hydra is the sole new type
(**1/14**). All 13 nonleaders are returning types. Dark Gunners and White Dragons
each increase from two to three, and Cyclopes and Minotaurs each from one to two.
The Chaos Wizard retains `BLAZE 4`; the nine hidden Burst Rocks are gone. Hydra
has **70 / 120 / 62** against Geshp's **180 / 116 / 51**. It has no spells,
uses ordinary leader AI and contributes one turn-order entry. More ATT and DEF
come with far less HP and without Geshp's `FREEZE 4`.

The Shrine approach stays on outdoor Map66 but shifts from the 32×32 crop at
(17,0) to 23×32 at (17,20), with its own terrain 39. Hydra starts at (8,24)
in crop coordinates. Battle39 defines zero activation regions and no normal
hidden spawns. With Bowie alive, defeating Hydra can sweep the remaining enemies.
Evil Ring and Holy Thunder have separate, conditional drops from the Bishop
(slot 2) and the Minotaur (slot 8). The placement ring is held unequipped in the
fresh inventory and adds no ATT.
[Opening and terrain](../../../research/chapters/final-confrontations-ending/battle39-opening-and-first-control.md) ·
[Leader clear and drops](../../../research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md)

## Battle40 compared with Battle39

**Confirmed.** The opening grows **14 → 20** live, with **7/20** of types absent
from Battle39. Odd Eye, one Demon Master, three Chaos Warriors and two Demons are
new to the opening. Both Hydras now occupy ordinary slots, with the same
**70 / 120 / 62**. The Demon Master restores a single-target `FREEZE 4`
threat (12 MP, range 1–3), the flying Demons add area `BOLT 2`
(15 MP, range 1–3, radius 2), and Chaos Warriors carry `ATTACK 1`.

Odd Eye has **200 / 119 / 54**, 160 MP and two separately scored turn-order
entries. They can be separated by other units' records. His 0-MP lightning
beam `ODDEYE 1` targets at range 1–3 with radius 1. It uses the normal
spell-damage path and can hit several targets.

Map54 uses a 32×44 crop at (0,0), terrain 40 and its own Odd Eye battle background.
The opening formation is south of the four activation regions. The first two
regions have separate scene guards. The round-start dispatcher can run a
guarded layout scene, and the scene copies map blocks while battle movement and
land effect continue to read the separate terrain array. A region flag,
a scene guard and an enemy taking a turn are distinct events. Odd Eye down with
Bowie alive can clear the remaining enemies. The Bishop's Fairy Tear and Odd
Eye's Counter Sword have separate conditional drop rows. The sword also needs a
zero result on a range-32 draw.
[Opening and roster](../../../research/chapters/final-confrontations-ending/battle40-initialization-and-opening.md) ·
[Regions, layout and turn queue](../../../research/chapters/final-confrontations-ending/battle40-regions-terrain-and-first-control.md) ·
[Leader clear and drops](../../../research/chapters/final-confrontations-ending/battle40-outcomes-and-odd-eye-aftermath.md)

## Battle41 compared with Battle40

**Confirmed.** The opening stays at **20** live. Reaper, one Blue Shaman and two
Chaos Dragons are new (**4/20**). Hydras rise from two to five and Demon Masters
from one to three. Chaos Dragons replace the two White Dragons. They bring
**83 / 116 / 48** and adjacent, 0-MP `SNOW 2`, up from the White Dragons'
**66 / 106 / 50** and `SNOW 1` (base spell power 20 → 28). The Blue Shaman
raises area healing from `AURA 2` to `AURA 3` (11 → 15 MP, both radius 2,
base healing 15 → 30) and trades `BLAST 3` for the single-target `BLAST 4`
(8 MP, range 1–2, base power 30).

Reaper has **82 / 110 / 49**, a single turn-order entry and `MUDDLE 2`
(11 MP, range 1–2, radius 2). It can inflict confusion. The Ancient Tower
exterior uses a 32×36 crop at (0,0) on Map56 and terrain 41. All twelve opening
formation positions miss the five rectangular activation regions. Only one
Demon and the two Chaos Dragons have region-linked orders. There is no
Battle41 region scene. Reaper down with Bowie alive can sweep the rest.
The Blue Shaman's equipped Holy Staff is a separate conditional drop.
[Opening, terrain and regions](../../../research/chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md) ·
[Leader clear and Holy Staff](../../../research/chapters/final-confrontations-ending/battle41-outcomes-and-ancient-tower-stairway.md)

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

Battle39 trades Geshp's high HP and ice magic for Hydra's harder physical hits.
Battle40 has the most leader HP of the three and a second queue entry, even
with a large player weapon upgrade available. Battle41 cuts leader durability
while fielding three
`FREEZE 4` casters and adding stronger breath and healing pressure.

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
