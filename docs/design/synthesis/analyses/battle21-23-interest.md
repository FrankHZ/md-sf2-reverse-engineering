# Battle21–23 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle21-23-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

**Who gets safer when one enemy falls?** At Devil's Tail two Skeletons hit equally hard, but only one
defeat can save the entire party. On the Chessboard, relieving the front line could expose the healer
to an arrow. In the Burrow, count who can get next to Bowie.

These **Inferred** comparisons use first visits on US Normal. In each fight the leader's defeat can
clear the field if Bowie survives. The [levels and equipment](#comparison-setup) are separate samples
for each encounter. [Damage and hit counts](#two-level-strength-comparison) assume full HP, ordinary
singles, effective 0% defender land effect and no healing. A hit count gives no turn schedule.

## Battle21 compared with Battle20

At the pond some Harpies waited on defeats. Here both Harpies depend on regions. The party starts to
the east outside all four regions. Before passing a nearby enemy to reach the western Skeleton, check
who might respond to that advance.

The Skeleton starting at `(7,23)` is the leader. The one at `(21,17)` can drop a Broad Sword. Both
have 30 HP, 54 ATT and 40 DEF, weaknesses to fire and wind and strong ice resistance. What does it
cost to leave the second one in reach of Bowie?

At 37 HP Bowie falls to two hits from either a Skeleton or a Harpy. At 54 HP four Harpy hits cost at
most 36 HP, while four Skeleton hits deal 52–60 damage. If the leader is distant, removing the
Skeleton threatening Bowie also gives the party a chance at the sword. If the leader is in reach,
defeating it could skip that fight. Cleanup skips both the other Skeleton's sword and a Dark Madam's
Protect Ring. Each requires its own qualifying kill for the one-time drop.

[Formation, region gates and drops](../../../research/chapters/southern-travel-creed/battle21-initialization-and-first-control.md) ·
[Leader clear](../../../research/chapters/southern-travel-creed/battle21-outcomes-and-devils-tail-return.md#actual-outcome-routing)

## Battle22 compared with Battle21

The [three-battle comparison](battle-design-analysis-pilot.md) explains why even wounding a waiting
piece can bring it into play. Try a closer choice. **If the count is zero and either Pawn can be
finished, which goes first?** Coordinates identify pieces by their opening squares only.

- Finish the Pawn from `(11,6)` and the front line loses one adjacent attacker. The count stays at zero.
- Finish the Pawn from `(13,6)` for the same immediate relief and the count reaches 1. The Knight from `(11,5)`, Rook from `(23,5)` and Pawn from `(19,6)` can now act even at full HP if still alive. The Knight reaches 1–2 tiles and the Rook shoots 2–3. If the Rook can find a firing square on its turn, a healer behind the front line may be exposed.

All sixteen pieces start on the board with no activation regions. Only defeats in slots 128–138
count. The other five Pawns occupy 139–143. Of the nine waiting pieces, three wait for 1 defeat, four
for 3 and two for 6. Damage bypasses the wait and full healing restores the check. Crossing a
threshold grants no extra attack. A piece still needs its turn and a reachable target.

Can Bowie take out the Rook first? At Hero Lv6 he spends all 16 MP on two casts of `BOLT 1` against
its lightning weakness for 34–42 damage. A fresh 40 HP Rook could have 6 HP left, and the first hit
alone can free a waiting Rook. Without someone to finish it, moving the healer out of reach may be
safer.

Bunching up to avoid arrows can expose several allies to a Queen’s `FREEZE 2`. Its enhanced damage
per ice-neutral target is 13–15 against the previous Dark Madam’s 10–12.

Sustained pressure on the King can end all those exchanges. But he has 55 HP, 40 DEF and two turn
entries per round, with Bishops able to heal. The Swordsman alone needs ten hits against him versus
four or five against a Knight (48 HP, 34 DEF). The Hero needs five or six against the King with the
Achilles Sword (52 ATT), four or five with a Broad Sword (55 ATT). Check who can follow up before
sending the first attacker in.

[Pieces, spell adjustment and waiting](../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md) ·
[Leader clear](../../../research/chapters/southern-travel-creed/battle22-outcomes-and-desktop-return.md#outcome-selection-and-actual-wrapper-returns)

## Battle23 compared with Battle22

Finishing a nearby Rat releases no new wave. Chasing it could cross the one region governing six Rats
or Bubbling Oozes. Willard and his two Rat escorts already bypass that check. Willard has two turn
entries per round.

At 42 HP even one hit each from a Rat and Willard is lethal to Bowie, at least 25 plus 29 damage. If
allies cannot finish Willard in time, remove a Rat that can get adjacent. At 56 HP the same pair
costs at most 36 HP, making it easier to concentrate attacks on Willard.

Leave space for healing too. An Ooze can choose a physical attack or `AQUA 2`, a single adjacent ice
breath with power 15 that costs no MP and bypasses the usual Silence check. Against ice-neutral Bowie
it deals 13–15 in either sample. Extra HP buys the additional margin. Keeping the Ooze away from a
wounded ally could free an attack for the leader.

[Formation, region and AQUA decision](../../../research/chapters/southern-travel-creed/battle23-initialization-and-first-control.md) ·
[Willard cleanup](../../../research/chapters/southern-travel-creed/battle23-outcomes-and-burrow-return.md#post-action-checks-and-leader-cleanup)

## Two-level strength comparison

**Inferred.** Stats and damage use the [comparison setup](#comparison-setup). Each physical hit is a
landed
ordinary single at effective 0% defender land effect. Each spell uses the named rank and
target's elemental resistance. Hit counts start at full HP and omit criticals, follow-ups,
status and healing. The Battle20 Harpy row uses Battle21 Bowie to isolate the enemy change.
[Physical resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Spell resolution](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| Battle and matchup | `L_ref` | `L_grind` |
| --- | --- | --- |
| 21 Bowie (HP / DEF) | `SDMN` Lv17 · 37 / 22 | `HERO` Lv7 · 54 / 39 |
| Battle20 Harpy (48 ATT) → Bowie | 20–26 damage · 2 hits | 7–9 damage · 6–8 hits |
| Skeleton → Bowie | 24–32 damage · 2 hits | 13–15 damage · 4–5 hits |
| 22 Bowie (equipped ATT / MP) | `SDMN` Lv19 · 46 / 13 | `HERO` Lv6 · 55 / 16 |
| Bowie → Knight | 10–12 damage · 4–5 hits | 17–21 damage · 3 hits |
| Bowie → King | 6 damage · 10 hits | 13–15 damage · 4–5 hits |
| Bowie `BOLT 1` → lightning-weak Rook | Unlearned | 17–21 damage · 2–3 hits · 16 MP allows up to 2 casts |
| 23 Bowie (HP / DEF) | `HERO` Lv1 · 42 / 25 | `HERO` Lv8 · 56 / 41 |
| Rat (56 ATT) → Bowie | 25–31 damage · 2 hits | 13–15 damage · 4–5 hits |
| Willard (62 ATT) → Bowie | 29–37 damage · 2 hits | 17–21 damage · 3–4 hits |
| Bubbling Ooze `AQUA 2` → ice-neutral Bowie | 13–15 damage · 3–4 hits | 13–15 damage · 4–5 hits |

**Unknown.** Natural arrival levels, promotion timing, rolled stats, purchases, reachable
paths, contact land effect, AI decisions and actual turn order remain open. The crops,
combat background modes and formations describe the initial field.

## Comparison setup

The comparisons follow numbered slots 20 through 23 on first-visit US retail Normal.
Battle21 follows the Fairy Cave exit. The Chessboard and Willard's Burrow have separate
admissions, with the Cotton Balloon route between them.
[Fairy Cave exit](../../../research/chapters/southern-travel-creed/fairy-cave-exploration-and-devils-tail-return.md) ·
[Desktop through Burrow](../chapters/southern-travel-creed/chapter-overview.md)

**Confirmed.** Roster counts use living placements at fresh entry, including units that wait
to act. HP / ATT / DEF uses final Normal ATT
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

## Source notes

The linked research owners use the USA retail baseline and pinned SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`.

| Check | Pinned source |
| --- | --- |
| Rosters, terrain and clear | `spriteset20.asm` through `spriteset23.asm`, `enemydefs.asm`, `battlemapcoords.asm`, `terrainentries.asm`, `custombackgrounds.asm`, `enemyleaderpresence.asm`, and `CountRemainingCombatants`. |
| Waiting and turns | `table_SwarmAiEnemyCounts2`, `CountDefeatedEnemies` and `GenerateBattleTurnOrder`. |
| Equipment, growth and spells | Hassan `Map9_EntityEvent11`, `shopinventories.asm` index 7, `itemdefs.asm` records 61/62, `allystats00.asm`, `growthcurves.asm`, `spelldefs.asm`, `spellelements.asm` and `AdjustSpellPower`. Linear numerators at Lv17/19 and promoted Lv6/7/8 are 141/158 and 44/52/61. |
