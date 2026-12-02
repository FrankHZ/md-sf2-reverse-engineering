# Battle21–23 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle21-23-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

## Comparison setup

The comparisons follow numbered slots 20 through 23 on first-visit US retail Normal.
Battle21 follows the Fairy Cave exit. The Chessboard and Willard's Burrow have separate
admissions, with the Cotton Balloon route between them.
[Fairy Cave exit](../../../research/chapters/southern-travel-creed/fairy-cave-exploration-and-devils-tail-return.md) ·
[Desktop through Burrow](../chapters/southern-travel-creed/chapter-overview.md)

**Confirmed.** Roster counts use living placements at fresh entry, including units that wait
to act. “New” means a type absent from the previous slot. HP / ATT / DEF uses final Normal ATT
after difficulty and equipment. Battle21 can substitute enemies on completed fresh re-entry.
[Normal ATT and roster convention](battle18-20-interest.md#comparison-setup) ·
[Battle21 repeat selection](../../../research/chapters/southern-travel-creed/battle21-initialization-and-first-control.md#f521-and-conditional-repeat-selection)

**Inferred comparison levels.** The [growth baseline](battle-growth-baseline.md#use-the-two-comparison-levels)
uses the lower spawn-weighted median and the highest ordinary enemy level plus six.
Separate the leader instances from the ordinary EXP sample. The second Skeleton counts as
ordinary. Effective `L_grind` puts the highest ordinary enemy in the 10-base-kill-EXP bracket.
At each battle's higher level, the leader Skeleton, King and Willard give 10, 50 and 40 base
kill EXP respectively. These are EXP taper references.

| Battle | Ordinary enemy levels by count | Separate leader | Effective `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 20 | Lv17 ×12 | — | 17 / 23 |
| 21 | Lv17 ×10, Lv21 ×1 | Lv21 Skeleton | 17 / 27 |
| 22 | Lv19 ×10, Lv20 ×5 | Lv24 King | 19 / 26 |
| 23 | Lv21 ×6, Lv22 ×5 | Lv25 Willard | 21 / 28 |

Use active, living Bowie. The lower samples for Battle21 and Battle22 are Swordsman
(`SDMN`) displayed Lv17 and Lv19, equal to their EXP levels. Every row above effective Lv20
uses ordinary Church promotion at displayed Lv20. The promoted Hero (`HERO`) inherits the
baseline's projected Lv20 stats and adds cumulative Hero growth. Battle23's low row is
already promoted at displayed Lv1. Bowie keeps `EGRESS` (8 MP) throughout and learns
`BOLT 1` (8 MP) at effective Lv22.
[Promotion and spell learning](battle-growth-baseline.md#two-ordinary-promotion-samples)

Assume Bowie equips the Ribble branch's Achilles Sword (+19 ATT, Swordsman/Hero) as
Swordsman and a purchased Broad Sword (+22 ATT, Hero eligible) as Hero. Broad Sword
comes from Hassan's later counter, zero-based index 7, on a fresh town entry after clearing
Battle18. This comparison assumes that visit and purchase by the sampled encounter.
Battle21's conditional Broad Sword drop is a separate source for subsequent fights.
[Sword acquisition](../../../research/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) ·
[Hassan and weapon eligibility](battle18-20-interest.md#comparison-setup)

## Battle21 compared with Battle20

**Confirmed.** Devil's Tail keeps most enemy types and changes the objective from full clear
to leader clear.

| Change | First-visit facts |
| --- | --- |
| Roster | **12 → 12**. Two Skeletons are new (**2/12**, 17%), one as leader. The other is **1/11** of the ordinary roster. Ten placements retain types: 3 Orcs, 2 Harpies, 2 Dark Madams, 2 High Priests and 1 Arrow Launcher. There is one more Orc and there are three fewer Harpies. At **30 / 54 / 40**, a Skeleton has 6 more ATT and 2 more DEF than a Harpy, with 2 less HP. It is weak to fire and wind and strongly resists ice. |
| Magic | The two 17-MP Madams keep `FREEZE 2`, and the two 29-MP Priests keep `HEAL 3` and `BLAST 2`. Two 10-MP Harpies retain `DISPEL 1` (5 MP), now with region-based standby in place of the pond's defeat-count waiting. Skeletons have no learned spells. |
| Leader and drops | Defeating the first Skeleton while Bowie lives can clear the field. The second Skeleton's Broad Sword and one Dark Madam's Protect Ring have separate one-time action drops. Leader cleanup does not award them. The ring starts unequipped after inventory insertion, so that Madam keeps DEF 31. |
| Terrain | The 32×42 Map67 overworld crop replaces the 18×26 pond with its fixed valley background. The fight uses map-dependent combat backgrounds. The party templates lie to the east, with the leader group farther west. Four regions gate selected enemies. The starting templates are outside all four. |

[Formation, region gates and drops](../../../research/chapters/southern-travel-creed/battle21-initialization-and-first-control.md) ·
[Leader clear](../../../research/chapters/southern-travel-creed/battle21-outcomes-and-devils-tail-return.md#actual-outcome-routing)

## Battle22 compared with Battle21

**Confirmed.** The chess army replaces the whole enemy roster. Longer physical reach
and stronger attack spells arrive alongside defeat-count waiting. The
[qualitative Chessboard pilot](battle-design-analysis-pilot.md) covers its setup and
conditional responses.

| Change | First-visit facts |
| --- | --- |
| Roster | **12 → 16**, all new (**16/16**, 100%): 6 Pawns, 3 Queens, 2 each of Knights, Rooks and Bishops, and the King. Pawns have **36 / 53 / 37**. Knights have **48 / 51 / 34** and Power Spear range 1–2. Rooks have **40 / 48 / 31** and Robin Arrow range 2–3, up from the old Launcher's fixed distance 2. |
| Magic | Three 26-MP Queens and two 36-MP Bishops carry the same ranks as Madams and Priests. Their enhanced attack magic raises neutral noncritical `FREEZE 2` from **10–12** to **13–15** per target and `BLAST 2` from **6–8** to **8–10**. The King adds enhanced `BLAZE 2` (6 MP, range 1–2, radius 1) for **10–12** on a fire-neutral target. Bishops know `HEAL 3`. Their actual healing rank depends on MP and the candidate. |
| Waiting | All **16** pieces start alive and placed. Nine full-HP pieces can wait below **1, 3 or 6** defeats (3, 4 and 2 pieces respectively). The original counter checks HP0 only in slots **128–138**. The five placed enemies in **139–143** do not increase the count when defeated. Damage bypasses the wait. Full healing restores the check. Seven pieces use other orders. All waiting pieces already have round entries. |
| Leader and terrain | The King has **55 / 55 / 40**, 28 MP and two turn entries per round. His defeat with Bowie alive can trigger leader cleanup. The 30×30 Map22 crop has a fixed Chessboard background and no activation regions. Two enemy rows face the party's broad line across the board. The observing Ponpei and maid have 0 combatant HP and do not enter the enemy count. |

[Pieces, spell adjustment and waiting](../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md) ·
[Leader clear](../../../research/chapters/southern-travel-creed/battle22-outcomes-and-desktop-return.md#outcome-selection-and-actual-wrapper-returns)

## Battle23 compared with Battle22

**Confirmed.** Rats and Willard raise the physical attack ceiling in the Burrow. The
chess army's area spells give way to an adjacent ice-element breath.

| Change | First-visit facts |
| --- | --- |
| Roster | **16 → 12**, all new (**12/12**, 100%): five Rats **41 / 56 / 32**, six Bubbling Oozes **32 / 47 / 35** and Willard **50 / 62 / 36**. Rats exceed the Pawns' ATT by 3 but have 5 less DEF. Willard has 7 more ATT than the King, with 5 less HP and 4 less DEF. |
| Magic | Oozes learn `AQUA 2` (0 MP, range 1, radius 0, power 15, ice element). They can cast it with empty MP, and its cast bypasses the ordinary spell-silence check. The attack AI can pick a physical attack when both are available. Their physical critical can inflict Silence. Willard and Rats have no learned spells. |
| Leader and terrain | Willard has two turn entries per round and no defeat-count wait. With Bowie alive, Willard's defeat can trigger the battle's leader cleanup. The 27×16 Map27 crop uses the fixed Burrow background. The party starts from the west templates and Willard is east of center. One region gates six Rats or Oozes. Willard and his two adjacent Rat escorts bypass that region gate. |

[Formation, region and AQUA decision](../../../research/chapters/southern-travel-creed/battle23-initialization-and-first-control.md) ·
[Willard cleanup](../../../research/chapters/southern-travel-creed/battle23-outcomes-and-burrow-return.md#post-action-checks-and-leader-cleanup)

## Two-level strength comparison

**Inferred.** Stats and damage use the assumptions above. Each physical hit is a landed
ordinary single at effective 0% defender land effect. Each spell uses the named rank and
target's elemental resistance. Hit counts start at full HP and omit criticals, follow-ups,
status and healing. The Battle20 Harpy row uses Battle21 Bowie to isolate the enemy change.
[Physical resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Spell resolution](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| Battle and matchup | `L_ref` | `L_grind` |
| --- | --- | --- |
| 21 Bowie (HP / DEF) | `SDMN` Lv17 · 37 / 22 | `HERO` Lv7 · 54 / 39 |
| Battle20 Harpy → Bowie | 20–26 damage · 2 hits | 7–9 damage · 6–8 hits |
| Skeleton → Bowie | 24–32 damage · 2 hits | 13–15 damage · 4–5 hits |
| 22 Bowie (equipped ATT / MP) | `SDMN` Lv19 · 46 / 13 | `HERO` Lv6 · 55 / 16 |
| Bowie → Knight | 10–12 damage · 4–5 hits | 17–21 damage · 3 hits |
| Bowie → King | 6 damage · 10 hits | 13–15 damage · 4–5 hits |
| Bowie `BOLT 1` → lightning-weak Rook | Unlearned | 17–21 damage · 2–3 hits · 16 MP allows up to 2 casts |
| 23 Bowie (HP / DEF) | `HERO` Lv1 · 42 / 25 | `HERO` Lv8 · 56 / 41 |
| Rat → Bowie | 25–31 damage · 2 hits | 13–15 damage · 4–5 hits |
| Willard → Bowie | 29–37 damage · 2 hits | 17–21 damage · 3–4 hits |
| Bubbling Ooze `AQUA 2` → ice-neutral Bowie | 13–15 damage · 3–4 hits | 13–15 damage · 4–5 hits |

At the higher Battle21 reference, the Skeleton needs 4–5 landed blows to fell Bowie, where
the Harpy needs 6–8. In Battle22, Hero Bowie keeping Achilles Sword would need 5–6
landed hits on the King. Broad Sword lowers that to 4–5. In the Burrow, higher DEF
reduces Rat and Willard damage. Extra HP is what raises the hit count against `AQUA 2`.

**Unknown.** Natural arrival levels, promotion timing, rolled stats, purchases, reachable
paths, contact land effect, AI decisions and actual turn order remain open. The crops,
combat background modes and formations describe the initial field.

## Source notes

The linked research owners use the USA retail baseline and pinned SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`.

| Check | Pinned source |
| --- | --- |
| Rosters, terrain and clear | `spriteset20.asm` through `spriteset23.asm`, `enemydefs.asm`, `battlemapcoords.asm`, `terrainentries.asm`, `custombackgrounds.asm`, `enemyleaderpresence.asm`, and `CountRemainingCombatants`. |
| Waiting and turns | `table_SwarmAiEnemyCounts2`, `CountDefeatedEnemies` and `GenerateBattleTurnOrder`. |
| Equipment, growth and spells | Hassan `Map9_EntityEvent11`, `shopinventories.asm` index 7, `itemdefs.asm` records 61/62, `allystats00.asm`, `growthcurves.asm`, `spelldefs.asm`, `spellelements.asm` and `AdjustSpellPower`. Linear numerators at Lv17/19 and promoted Lv6/7/8 are 141/158 and 44/52/61. |
