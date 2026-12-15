# Battle42–44 and Bonus Battle00 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle42-44-00-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

**Who still needs to fall after Zeon?** On the main route, fight King Galam and then Zeon.
With Bowie alive, each leader's defeat can clear the field. The optional timed trial at Elven Village
also rewards a quick finish against its leader. In the post-credits battle, every remaining enemy still counts after the same Zeon falls.

These **inferences** assume fresh entry on US retail Normal with Bowie, Jaha and Kazin deployed after ordinary promotion at Lv20.
Bowie equips the Force Sword on the main route and in the bonus battle, the Achilles Sword in the trial.
At [both levels](#comparison-setup), [hit counts](#two-level-strength-comparison) start at full HP with ordinary hits,
0% effective land effect, neutral spell resistance and no healing. Turn order depends on play.

## Battle42 compared with Battle41

Three Reapers return as ordinary enemies. Lower-level Bowie needed 2–3 hits against the tower leader.
On Map59 against Galam's 240 HP, 111 ATT and 50 DEF he needs **6–8**. The opening count falls from 20 to 15,
but four more enemies can each appear once if their region triggers and their starting tile is empty.
Elis appears in the scene as a neutral character with zero HP and does not count.

Before committing several attackers, consider Galam's two turn entries.
Two ordinary melee hits cost at most 78 HP, leaving lower-level Bowie at 5 HP or more out of 83.
Two zero-MP `DEMON 1` breaths (range 1–2, radius 1) total **64–84** and can fell him.
Keep a healer outside the same blast for a chance to intervene.

[Opening and equipment](../../../research/chapters/final-confrontations-ending/battle42-initialization-and-opening.md) ·
[Regions, hidden units and queue](../../../research/chapters/final-confrontations-ending/battle42-activation-and-first-control.md) ·
[Leader clear and drops](../../../research/chapters/final-confrontations-ending/battle42-outcomes-and-zeon-admission.md#terminal-dispatcher-leader-sweep-and-no-selected-drops)

## Battle43 compared with Battle42

The field covers the same part of Map59 with different battle terrain. All 16 enemies are present.
Zeon cannot move and still has 50 DEF, but HP rises to 500.
Lower-level Bowie improves from 34–44 to 37–47 per hit and still needs **11–14 hits**.
If the party can sustain an attack outside the guards' rays, those hits can all go to Zeon.

If you must stop on a line, count the guards too. The two 130 HP Zeon Guards fire east and west respectively.
Both lines miss the opening formation. An ally can draw fire that costs either side 12–16 HP per target regardless of DEF or terrain.
Zeon also has two turn entries per round. His zero-MP `DEMON 2` reaches range 1–3 and radius 2.
Even two minimum breaths cost 74 of lower-level Bowie's 90 HP. One 16-point laser takes exactly the rest.
If a quick finish is out of reach, reposition or remove the guard covering the approach.

[Opening and roster](../../../research/chapters/final-confrontations-ending/battle43-initialization.md) ·
[Region and turn queue](../../../research/chapters/final-confrontations-ending/battle43-activation-and-first-control.md) ·
[Guard rays](../../../research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md) ·
[Leader sweep and Healing Rain](../../../research/chapters/final-confrontations-ending/battle43-outcomes-and-ending-admission.md)

## Battle44 compared with Battle19

For a timed attempt at a quick finish, take the east exit of Elven Village (Map23) to Map24,
accept the invitation and pass the subsequent entry check. The village is accessible without winning Battle19 at the fork.
That fight opens with 15 living enemies. The trial opens with just Bubbling Ooze (32 HP, 47 ATT, 35 DEF).
Two lower-level sword hits deal at most 28, three at least 36.
With Bowie alive, defeating the Ooze in ordinary action processing can clear the field before all fourteen others appear.

Hunting them down can mean facing the same foe repeatedly. Five dormant slots can appear just once.
Nine can respawn after death at the start of a later round. Both require the corresponding region flag and a clear starting tile.
If a Mist Demon or Blue Shaman appears, one ordinary hit from the former can fell lower-level Jaha,
and one `BLAST 4` from the latter can fell lower-level Kazin.

Seconds keep accumulating while the timer window is closed. Victory compares the window's last snapshot,
which may differ from the instant the Ooze fell. Only a strictly faster time updates the record.
Return to the village after results and you can try again.

[Battle19 comparison](battle18-20-interest.md#battle19-compared-with-battle18) ·
[Trial admission, population, timer and record](../../../research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md)

## Bonus Battle00 compared with Battle43

After the credits and finale, the bonus fight opens on Map63.
At the same lower level with the same gear, Bowie still needs 11–14 hits against Zeon.
If the others survive, that leaves nine returning bosses and two Prism Flowers. **Leader cleanup is disabled.**
Bowie must survive and every counted enemy must go, including the flowers firing fixed rays.

That makes the most dangerous enemy within reach a reasonable first target. Each of the ten bosses has two turn entries.
If Geshp can land two `FREEZE 4` casts on Kazin, even the minimum 96 damage fells him at either level.
If a flower covers the route for reinforcements, removing it eliminates a 12–16 damage ray and a required target together.

The menu refuses Suspend before the save prompt. Victory, defeat and permitted escape all lead to a software reset
on normal return to the ending sequence.

[Ending admission](../../../research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#battle0-admission-and-normal-return-reset) ·
[Bonus roster, lasers and reset](../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md)

## Comparison setup

**Confirmed.** Enemy ATT and DEF include difficulty and equipment on fresh US retail Normal entry. Compare the trial with Battle19 at the fork and the bonus fight with the main Zeon battle.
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

## Two-level strength comparison

**Inferred.** Assume Bowie, Jaha and Kazin are alive, joined and deployed.
All take ordinary Church promotion at displayed Lv20 into `HERO / GLDT / WIZ`.
Their assumed inherited HP / MP / base ATT / DEF are **42 / 14 / 28 / 25**,
**32 / 0 / 27 / 32** and **26 / 40 / 13 / 18**. Apply cumulative growth at
displayed level (effective level −20), rounded once, omitting per-level RNG
and its one-point correction. For 42, 43 and 00 assume the party equipped the Force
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
Ooze. Devil Griffin and Mist Demon have 120 and 100 ATT respectively. Lasers start at 16. From starting damage `d`, two downward rolls can
each remove up to `floor(d/8)`. Counts start at full HP and omit recovery,
criticals, follow-up attacks and counters. Base powers for `DEMON 1`, `DEMON 2`, `AQUA 2`, `BLAST 4` and `FREEZE 4` are 34, 38, 15, 30 and 50 respectively.
For example, Zeon's `DEMON 2`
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
