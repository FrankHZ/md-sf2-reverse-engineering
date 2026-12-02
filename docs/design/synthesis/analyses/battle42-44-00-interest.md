# Battle42–44 and Bonus Battle00 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle42-44-00-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

## Comparison setup

**Confirmed.** Use US retail Normal and fresh entry. Count the living opening
enemies, including the leader. A new opening placement uses a definition ID
absent from the comparison roster. List hidden placements separately.
HP / ATT / DEF uses current ATT and DEF after difficulty and equipment.
Compare 42 with 41 and 43 with 42 along the main route. Use Battle19 at the
Elven Village fork for the optional Fairy Woods trial. Victory in Battle19
is unnecessary to enter the village. Use Battle43 for Bonus Battle00 because
both field Zeon and two line attackers and the ending leads to the bonus fight.
[Battle41 baseline](battle39-41-interest.md#battle41-compared-with-battle40) ·
[Elven Village fork](../../../research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md#independent-map68-entrance-to-map23) ·
[Post-credits entry](../../../research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#battle0-admission-and-normal-return-reset)

**Inferred.** Use the lower weighted median for `L_ref` and the highest
ordinary level +6 for `L_grind`, the last nonzero base kill-EXP bracket
against that ordinary maximum. In Battle43 keep the two special ray units
separate. Battle44 has no ordinary live enemy at initialization. Use the
thirteen ordinary dormant declarations as a conditional comparison sample
and set aside its lone Lv42 Shaman. Battle00 has ten returning bosses and
two special Flowers. Carry over the Battle43 levels to hold the common Zeon
matchup fixed. This pair gives Battle00 no EXP taper of its own.
[Level and EXP method](battle-growth-baseline.md#use-the-two-comparison-levels)

| Battle | Level sample by count | Separate units | Effective `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 42 | Lv40 ×2, Lv41 ×6, Lv42 ×6 | Lv99 Galam, four hidden slots | 41 / 48 |
| 43 | Lv41 ×1, Lv42 ×5, Lv44 ×7 | Lv99 Zeon, Lv45 Zeon Guard ×2 | 44 / 50 |
| 44 | Dormant Lv11 ×1, Lv17 ×2, Lv22 ×3, Lv23 ×1, Lv27 ×1, Lv28 ×1, Lv36 ×4 | Lv21 Bubbling Ooze, dormant Lv42 Blue Shaman | 23 / 42 |
| 00 | Battle43 sample | Ten bosses and two Flowers | 44 / 50 (carried over) |

## Battle42 compared with Battle41

**Confirmed.** The opening falls from **20 to 15** live. Galam, one Devil
Griffin, two Evil Beasts and two Horsemen make **6/15** new placements.
Three Reapers return as ordinary foes. The Devil Griffin adds flying,
adjacent `FLAME 3` (0 MP, base power 34). Horsemen use Buster Shot at range
2–3, while the Blue Shaman and two `FREEZE 4` Demon Masters retain the
previous battle's healing and ice threats.

Galam shifts the leader's HP / ATT / DEF from Reaper's **82 / 110 / 49**
to **240 / 111 / 50**. His equipped Demon Rod raises ATT by 50 and lowers
AGI by 10. The refreshed AGI still gives two queue entries. His 0-MP neutral
breath `DEMON 1` reaches 1–2 with radius 1. While Bowie lives, Galam's death
can sweep the remaining enemies. Battle42 has no selected item-drop row.

Map59 replaces the tower exterior with a 28×38 battlefield at (0,0) and
terrain 42. Four sloped activation regions miss the twelve declared opening
ally positions. Four hidden slots start off-field and can appear once when
their region is held and their start square is clear. First-entry Elis is
a neutral scene presence with 0 HP and is outside the enemy tally.
[Opening and equipment](../../../research/chapters/final-confrontations-ending/battle42-initialization-and-opening.md) ·
[Regions, hidden units and queue](../../../research/chapters/final-confrontations-ending/battle42-activation-and-first-control.md) ·
[Leader clear and drops](../../../research/chapters/final-confrontations-ending/battle42-outcomes-and-zeon-admission.md#terminal-dispatcher-leader-sweep-and-no-selected-drops)

## Battle43 compared with Battle42

**Confirmed.** The opening rises from **15 to 16** live, without Battle42's
four hidden slots. Zeon, five Pyrohydras, two Zeon Guards, two Arch Demons
and the alternate Blue Shaman make **11/16** by definition ID. The Shaman
variant retains `AURA 3` and `BLAST 4`. The other five placements retain
their IDs. Pyrohydras have **80 / 126 / 53** and adjacent `FLAME 3`; the
Arch Demons add flying `BOLT 3` (20 MP, range 1–3, radius 2).

Zeon has **500 / 127 / 50**, MOV 0 and two turn-order records. His 0-MP
`DEMON 2` gains reach and spread over Galam's breath (range 1–3, radius
2). The two Guards have **130 / 136 / 54** each. Their fixed east and west
rays use current origins and do 12–16 damage per occupied target when
fired, bypassing ordinary DEF and terrain. The rays miss the opening ally
formation. Selection tests for an ally, and execution rebuilds targets
from both sides. A friendly unit on the line can be hit.

Both fights use the same Map59 crop and background. Battle43 uses terrain 43
and one activation region, which misses the fresh formation. With Bowie
alive, Zeon down can sweep the rest. The fresh defeated hook removes Zeon
from the death queue at 0 HP, leaving him positioned for the aftermath.
The alternate Shaman has a separate conditional Healing Rain drop.
[Opening and roster](../../../research/chapters/final-confrontations-ending/battle43-initialization.md) ·
[Region and turn queue](../../../research/chapters/final-confrontations-ending/battle43-activation-and-first-control.md) ·
[Guard rays](../../../research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md) ·
[Leader sweep and Healing Rain](../../../research/chapters/final-confrontations-ending/battle43-outcomes-and-ending-admission.md)

## Battle44 compared with Battle19

**Confirmed.** The east exit from Elven Village (Map23) leads to the Map24
invitation. Accepting requests the optional trial at a separate admission.
Battle19 begins with 15 live enemies on an outdoor 48×32 crop. The 18×32 forest
trial opens with **one** live enemy, the new Bubbling Ooze (**32 / 47 / 35**)
with adjacent, 0-MP `AQUA 2`. Of its 15 declared placements, only the dormant Dark Madam shares a
definition with Battle19. Four Mist Demons are Lv36 and field **68 / 100 / 41**
when initialized. The dormant Lv42 Blue Shaman has **72 / 109 / 54** and
`AURA 3` and `BLAST 4`. Those threats depend on appearance.

Each of the fourteen dormant placements has a region. Five can appear once
and nine can reappear after death at a later eligible round prefix. A held
flag and an unoccupied start are required. With Bowie alive, defeating the
Ooze through the usual action-side path can sweep remaining enemies, even
while dormant rows have yet to appear. The trial has no item-drop row.

The timer window copies the running seconds into a snapshot. Window closure
does not itself pause the counter. The victory result compares the last
snapshot with the saved best and writes only on a strictly smaller time.
The result route returns to Map23 and makes another attempt possible.
[Battle19 comparison](battle18-20-interest.md#battle19-compared-with-battle18) ·
[Trial admission, population, timer and record](../../../research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md)

## Bonus Battle00 compared with Battle43

**Confirmed.** The ending calls the hidden bonus battle at Magic Tunnel Hub,
Map63, after the credits and final screens. Its 32×36 crop starts at (0,12).
The opening falls from **16 to 12** live. Zeon is the only shared definition.
The eleven changed placements reprise nine former bosses (including Galam
and Odd Eye) and two Prism Flowers. All ten bosses offer two turn-order
records each. The Flowers' fixed rays again deal 12–16 per target and can
hit either side when fired. The entire opening starts on-field.

Battle00 disables leader cleanup. Downing Zeon alone leaves other enemies
in play. With Bowie alive, victory requires removing all counted enemies,
including the Flowers. Victory, defeat and admitted retreat each return to
the ending's software reset when the battle returns. The battle menu rejects
Suspend before the save prompt. There is no selected item-drop row.
[Ending admission](../../../research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#battle0-admission-and-normal-return-reset) ·
[Bonus roster, lasers and reset](../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md)

## Two-level strength comparison

**Inferred.** Assume Bowie, Jaha and Kazin are alive, joined and deployed.
All take ordinary Church promotion at displayed Lv20 into `HERO / GLDT / WIZ`.
Their assumed inherited HP / MP / base ATT / DEF are **42 / 14 / 28 / 25**,
**32 / 0 / 27 / 32** and **26 / 40 / 13 / 18**. Apply cumulative growth at
displayed level (effective level −20), rounded once, omitting per-level RNG
and its one-point correction. For 42, 43 and 00 retain the accepted Force
Sword (+46 ATT), Large Axe (+25) and Indra Staff (+25) setup. For 44 use the
earlier Achilles Sword (+19), Power Axe (+17) and Power Stick (+15) at both
levels. This assumes the Ribble sword and the early Hassan counter stock.
[Promotion and EXP](battle-growth-baseline.md#cross-the-promotion-boundary) ·
[Late loadout, recruitment and supply](battle39-41-interest.md#two-level-strength-comparison) ·
[Ribble sword](../../../research/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) ·
[Early Hassan gear](../../../research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md#fresh-hassan-population-init-and-conditional-control)

| Battle | Displayed levels | Bowie HP / MP / ATT / DEF | Jaha HP / ATT / DEF | Kazin HP / MP / ATT / DEF |
| --- | --- | --- | --- | --- |
| 42 | 21 / 28 | 83 / 21 / 94 / 72 → 98 / 23 / 101 / 88 | 69 / 75 / 83 → 82 / 83 / 101 | 58 / 70 / 48 / 45 → 73 / 80 / 52 / 54 |
| 43 / 00 | 24 / 30 | 90 / 21 / 97 / 79 → 102 / 23 / 103 / 93 | 75 / 78 / 91 → 86 / 85 / 106 | 64 / 74 / 50 / 49 → 77 / 83 / 53 / 57 |
| 44 | 3 / 22 | 46 / 15 / 49 / 30 → 85 / 21 / 68 / 74 | 36 / 46 / 37 → 71 / 68 / 85 | 29 / 43 / 29 / 21 → 60 / 71 / 39 / 46 |

Bowie's `BOLT` ranks are 2 → 3 for 42, 3 at both levels for 43/00,
and 1 → 3 for 44. Kazin has `BLAZE 4` in the late rows and ranks 3 → 4 in 44.

Physical hits assume effective 0% defender land effect and start at
`max(ATT − DEF, 1)`. The listed casts assume neutral targets. Start at
`floor(power × 5/4)` for enhanced casters and at base power for the regular
Ooze. Lasers start at 16. From starting damage `d`, two downward rolls can
each remove up to `floor(d/8)`. Counts start at full HP and omit recovery,
criticals, follow-up attacks and counters. For example, Zeon's `DEMON 2`
starts at `floor(38 × 5/4) = 47`, and each roll can subtract up to 5.
[Physical math](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Spell math](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| Battle and matchup | `L_ref` damage · hits | `L_grind` damage · hits |
| --- | --- | --- |
| 42 Bowie → Galam | 34–44 · 6–8 | 39–51 · 5–7 |
| 42 Galam physical → Bowie | 31–39 · 3 | 19–23 · 5–6 |
| 42 Galam `DEMON 1` → Bowie | 32–42 · 2–3 | 32–42 · 3–4 |
| 42 Devil Griffin → Jaha | 29–37 · 2–3 | 15–19 · 5–6 |
| 43 / 00 Bowie → Zeon | 37–47 · 11–14 | 41–53 · 10–13 |
| 43 / 00 Zeon `DEMON 2` → Bowie | 37–47 · 2–3 | 37–47 · 3 |
| 43 / 00 Guard or Flower laser → Bowie | 12–16 · 6–8 | 12–16 · 7–9 |
| 44 Bowie → Bubbling Ooze | 12–14 · 3 | 25–33 · 1–2 |
| 44 Bubbling Ooze `AQUA 2` → Bowie | 13–15 · 4 | 13–15 · 6–7 |
| 44 Mist Demon → Jaha | 49–63 · 1 | 13–15 · 5–6 |
| 44 Blue Shaman `BLAST 4` → Kazin | 29–37 · 1 | 29–37 · 2–3 |
| 00 Geshp `FREEZE 4` → Kazin | 48–62 · 2 | 48–62 · 2 |

At the lower levels, Bowie needs 11–14 hits against Zeon and 6–8 against Galam.
The breath and laser damage ranges hold across both levels. The bonus fight
keeps that Zeon comparison and changes which other units must fall. The
trial's strongest dormant enemies can take down a lower-level ally in one
hit, even though the Ooze itself falls to three ordinary sword hits.

**Unknown.** Natural arrival levels, growth and gear, actual AI choices and
turn order, reachable contact terrain and region timing, exact trial duration
and record persistence, drop outcomes and completed presentation or reset
behavior after the software transfer.
[Remake capability status](../../../../remake/docs/capability-status.md)

## Source notes

Pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.
The linked English research owners retain USA retail provenance.

| Check | Pinned source |
| --- | --- |
| Rosters, levels and crops | `spriteset00.asm`, `spriteset19.asm`, `spriteset41.asm`–`spriteset44.asm`, `enemydefs.asm`, `battlemapcoords.asm` and `terrainentries.asm`. |
| Spells, rays and outcomes | `spelldefs.asm`, `spellelements.asm`, `AdjustSpellPower`, `laserbattles.asm`, `enemyleaderpresence.asm` and `enemyitemdrops.asm`. |
| Trial and bonus lifecycle | Map23 warp table, Map24 init, `populateenemyspawns.asm`, `timerwindow.asm`, `battleloop_2.asm` and `EndGame`. |
| Party projections | `allystats00.asm`, `allystats03.asm`, `allystats04.asm`, `growthcurves.asm`, `promotions.asm`, `itemdefs.asm` and `shopinventories.asm`. |
