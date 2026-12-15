# Battle03–04 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle-interest-pilot.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

In [Battle02](battle02-first-contact.md), a better tile buys Jaha time to wait for healing.
**Inferred:** in Battle03 ask who can take the Bat's second hit if Sarah is late. In Battle04
turn that question around. How many attacks will it take to stop an Archer while the rest
of the enemy line can hit as hard as that Bat?

## Comparison setup

Compare first visits on Normal with the same three unpromoted allies at two displayed levels.
Bowie uses the Wooden Sword, Sarah the Wooden Rod, and Jaha the Short Axe at both levels.
These fixed starting weapons provide a conservative comparison of offense. The growth baseline
supplies cumulative-curve projections and the level anchors. `L_ref` is a representative
assumption, and `L_grind` is the last nonzero base kill-EXP bracket against the highest-level
ordinary enemy. Final EXP can stay positive beyond that level. Actual average party levels,
realized growth, and the availability and effect of ordinary equipment upgrades are **Unknown** here. [Growth and EXP assumptions](battle-growth-baseline.md#use-the-two-comparison-levels)

The tables assume a legal attack against a full-HP target on a tile with **effective 0% land
effect**. The game multiplies `max(ATT − DEF, 1)` by the defender's land-effect factor and
truncates to integer `d`. The factors for displayed 0%, 15%, and 30% are respectively
`256/256`, `230/256`, and `205/256`. The latter two correspond to about 10.2% and 19.9%
reduction before truncation. Each ordinary hit in these matchups subtracts two draws from
`0..floor(d/8)`. The hit counts round full HP divided by the damage endpoints up to whole hits.
They count landed single hits without healing, dodges, criticals, doubles, counters, Sleep, or
turn order. [Physical resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Displayed land effect](../themes/battle-numbers.md#2-physical-damage-terrain-land-effect-and-follow-ups)

## Battle03 compared with Battle02

**Inferred.** The first flier adds a concentrated threat. One of six opponents is new and hits
harder than the Battle02 Rat. The other five retain their earlier type and stats.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster and strength | **1/6 new** Huge Bat at **11/15/8** (HP/final ATT/DEF). **5/6 retained types**: 2 Huge Rats at **10/12/8** and 3 Oozes at **9/11/6**. Relative to Battle02, one Bat replaces one Ooze in the roster. The Bat has +1 HP and +3 ATT over the Rat, with the same DEF. |
| Flight, Sleep and clear | The Bat crosses rough ground without ground movement slowdowns. Its critical can inflict Sleep. All enemies attack at melee range and cast no spells. The party gains no spell on entry. Kazin joins combat later. Victory requires defeating all six enemies. |
| Terrain and placement | The Grans road fight has a 22×30 battle operating area, compared with 22×18 in Battle02. The party starts southeast. The Bat starts to the southwest and the ground group lies northwest. |

[Battle02 initialization and roster](../../../research/chapters/grans-opening/battle02-initialization-and-first-control.md) ·
[Battle03 analysis](battle03-first-flier.md)

**Bat → ally.** The Huge Bat has ATT 15. Each cell gives the ally's **HP/equipped ATT/DEF**,
followed by damage taken per ordinary hit and hits to defeat the ally at the stated land effect.

| Defender | `L_ref` 1 | `L_grind` 6 |
| --- | --- | --- |
| Bowie | 12/9/4 · 9–11 damage · 2 hits | 20/15/10 · 5 damage · 4 hits |
| Sarah | 11/9/5 · 8–10 damage · 2 hits | 16/12/8 · 7 damage · 3 hits |
| Jaha | 9/14/7 · 6–8 damage · 2 hits | 16/19/14 · 1 damage · 16 hits |

**Inferred.** The level-1 anchor puts all three within two ordinary Bat hits on 0% land effect.
It is a low-end comparison: the existing post-Battle02 controlled snapshot has Bowie/Sarah/Jaha
at levels 3/2/3, and its Jaha survives two such hits. Lv6 nearly removes the Bat's ordinary damage
against Jaha, while its flight and Sleep critical remain. At Lv1, line up a finishing
attack or healing before the second hit. As Jaha grows stronger, check whether the Bat can reach Sarah instead.
Even at Lv6 she takes 7 per hit to his 1. [Controlled party comparison](battle03-first-flier.md#3-decision-changing-numbers-why-the-bat-shifts-risk)

## Battle04 compared with Battle03

**Inferred.** The jump is broader. Galam troops replace the ground roster, the Bat count triples,
and every opponent now hits at the previous Bat's ATT. Higher DEF and a 15-HP ranged unit make
the new troops harder to remove by physical attacks.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster and strength | **5/8 new**: 3 Galam Soldiers at **11/15/10** and 2 Galam Archers at **15/15/10** (HP/final ATT/DEF). **3/8 retained type**: Huge Bats at **11/15/8**, up from one. Soldiers and Archers have +2 DEF over the toughest Battle03 enemy. Archers have +4 HP over the Battle03 maximum. |
| Reach, spells and leader | Soldiers are melee. Archers shoot at **exactly distance 2** and need a different position to shoot an adjacent target. Bats retain flight and Sleep criticals. Enemies still have no spells. Kazin debuts with `BLAZE 1`, a 2-MP, range 1–2 single-target spell that deals 6 noncritical damage to fire-neutral Galam troops without checking physical DEF. The deeper Archer has the leader AI role. Victory still requires all eight enemies, and Lemon appears in the cutscene only. |
| Shared terrain, new placement | The battle operating area is 22×30, as in Battle03. Both battles use the same terrain data, `BattleTerrain03`. The party now starts in the northwest, and the new enemy positions and activation regions put ranged and flying threats around that pocket. |

[Battle04 analysis](battle04-galam-ambush.md) ·
[Terrain and leader flag](../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md#selection-and-the-three-entry-lifetimes)

**Ally → Archer.** The Galam Archer has 15 HP and DEF 10. Each cell gives the ally's
**HP/equipped ATT/DEF**, followed by damage dealt per ordinary hit and hits to defeat the Archer
at the stated land effect.

| Attacker | `L_ref` 2 | `L_grind` 9 |
| --- | --- | --- |
| Bowie | 13/10/5 · 1 damage · 15 hits | 25/18/13 · 6–8 damage · 2–3 hits |
| Sarah | 12/10/6 · 1 damage · 15 hits | 19/14/10 · 4 damage · 4 hits |
| Jaha | 10/15/8 · 5 damage · 3 hits | 19/22/17 · 10–12 damage · 2 hits |

**Inferred.** At Lv2, the starting weapons leave Bowie and Sarah at 1 physical damage against
DEF 10 on a 0% tile, making Kazin's new spell a distinct source of damage. That advantage is
sensitive to ally ATT: by Lv9, Bowie reaches the spell's ordinary damage or higher with the
same weapon. Sarah also has `HEAL 2` at Lv9, so the physical table captures only part of the
change in party capability. If Kazin can cast, one 6-damage spell leaves 9 HP. With no other
damage or healing, Lv2 Jaha then needs two hits of 5. Lv9 Jaha needs just one hit of 10–12.
The bow still shoots at exactly distance 2. Check where the Archer can move and fire before
committing enough allies to finish it.
