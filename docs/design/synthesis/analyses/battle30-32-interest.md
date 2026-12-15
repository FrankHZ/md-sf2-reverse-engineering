# Battle30–32 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle30-32-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

**Who can advance with Bowie, and who can cover him?** At the shrine, a healer close behind him can take the same lightning strike.
In Pacalon, different ice casters can still reach allies who spread out. On the road to Moun, even the list of allies can change mid-fight.

In all three fights, defeating the leader can clear the field if Bowie survives.
These **inferences** assume fresh entry on US retail Normal, ordinary promotion at Swordsman Lv20
and a purchased, equipped Great Sword. The [two levels](#comparison-setup) compare the cost of the same choice.
[Hit counts](#two-level-strength-comparison) start at full HP with ordinary hits, 0% effective land effect,
neutral spell resistance and no healing. Turn order depends on play.

## Battle30 compared with Battle29

Outside the shrine, the danger was enemies healing away your progress. Inside, can your own healer act safely?
There are still 15 living enemies. The force starts south of Zalbard's group.
Zalbard (80 HP, 91 ATT, 50 DEF) gets two turn entries per round.
He can aim `BOLT 2` at range 1–3 and catch allies within radius 2.
Even leaving a tile between the lead fighter and the healer can expose both.

At the lower level Bowie has 54 HP. Lightning alone costs 16–20 HP, but an adjacent physical hit costs 40–52.
If both land before a heal, they deal **at least 56**. At the higher level Bowie has 69 HP and that pair
deals **at most 56**. Surviving both can free an ally to attack first.
Other turns may intervene and Zalbard need never choose that sequence.

Watch the two flying Harpy Queens too. Their `FREEZE 2` has range 1–2, radius 1 and deals 13–15.
Their physical criticals can silence. A third Queen listed with Mithril starts off-field at zero HP
with neither region trigger set, so the normal fresh spawn check fails.
A drop would still require actual possession and a qualifying action kill.

[Formation, Zalbard and shrine](../../../research/chapters/northern-travel-mitula/battle30-initialization-and-opening.md) ·
[Hidden spawn and turns](../../../research/chapters/northern-travel-mitula/battle30-activation-and-first-turn-dispatch.md) ·
[Victory and Mithril](../../../research/chapters/northern-travel-mitula/battle30-outcomes-and-mitula-scene.md)

## Battle31 compared with Battle30

After Mitula's rescue, return to rain-soaked Pacalon. Among the 15 living enemies the Harpy Queens double to four.
A Necromancer adds `FREEZE 3` at range 1–3, radius 1 for 18–22.
If three of the four fliers can each land `FREEZE 2` on the same target and the Necromancer follows,
even spells that hit nobody else add up to **57–67**, enough to fell lower-level Bowie.
After spreading out, count how many casters can still reach the lead fighter.

If you can avoid that overlap, go straight for the Great Axe wielder.
With 60 HP and 48 DEF, the Devil Soldier takes 4–5 sword hits from lower-level Bowie against Zalbard's 7–8.
If you need healing on the way, check the active party.
Frayja follows from the castle and appears in the opening. He cannot fight here and joins only at the start of Battle33.

[Pacalon and enemy formation](../../../research/chapters/northern-travel-mitula/battle31-initialization-and-opening.md) ·
[Clear and return](../../../research/chapters/northern-travel-mitula/battle31-outcomes-and-battle32-admission.md) ·
[Frayja following](../../../research/chapters/northern-travel-mitula/pacalon-return-frayja-and-battle31-admission.md#independent-state-lifetimes-and-interrupted-prefixes) ·
[Later recruitment](../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md)

## Battle32 compared with Battle31

The axe needed adjacency. Bow Master's Assault Shell reaches 2–3 tiles.
With only 46 HP but 87 ATT and 53 DEF the leader still takes 4–5 lower-level sword hits while two arrows can fell Bowie.
Even if you slip inside the weapon's minimum range, check whether four Chrome Lance Pegasus Knights can close
or two Necromancers can cover the archer with `FREEZE 3`.

Battle27's Map74 field and terrain return. Here the two regions govern Jaro's defection.
The fresh formation starts outside both, with Jaro among 16 living enemies.
Either region can trigger the scene while its shared flag is clear.
After conversion, allied Jaro takes the enemy's place with his own HP and stats and fights under AI control.
That leaves 15 enemies if the others survive. You cannot order him to land the finishing hit.

If Bow Master is within reach, the leader clear works even without the defection.
Completing the first victory scene recruits Jaro, releases AI control and moves him to reserve.

[Enemy definitions and shared terrain](../../../research/chapters/moun-nazca-grans/battle32-initialization-and-opening.md) ·
[Region admission and conversion](../../../research/chapters/moun-nazca-grans/battle32-activation-jaro-and-first-turn-dispatch.md) ·
[Victory and Jaro's join](../../../research/chapters/moun-nazca-grans/battle32-outcomes-and-moun-entry.md)

## Comparison setup

**Confirmed.** Count living enemies before scripted changes on fresh US retail Normal entry, keeping hidden slots separate. Jaro starts unjoined in Battle32. Enemy ATT includes difficulty and equipment.
[Normal ATT and roster convention](battle27-29-interest.md#comparison-setup)

**Inferred comparison levels.** Use the [lower weighted median and EXP taper](battle-growth-baseline.md#use-the-two-comparison-levels).
List the leaders separately. Keep Battle30's lone Lv28 Master Monk in the ordinary group,
just one level above the nine Lv27 enemies. List Battle31's lone Lv30 Necromancer separately,
two levels above the group's Lv28 ceiling. In Battle32, the two Lv30 Necromancers are part
of the nine Lv30 ordinary enemies. Jaro is separate because of his scripted side change.
The highest ordinary enemy in each row gives 10 base kill EXP at the higher sample.
Battle31's Necromancer gives 30 there and reaches the 10 bracket at effective Lv36.

| Battle | Ordinary enemy levels by count | Separate enemies | Effective `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 30 | Lv15 ×1, Lv26 ×3, Lv27 ×9, Lv28 ×1 | Lv40 Zalbard (leader) | 27 / 34 |
| 31 | Lv23 ×1, Lv27 ×10, Lv28 ×2 | Lv29 Devil Soldier (leader), Lv30 Necromancer | 27 / 34 |
| 32 | Lv28 ×2, Lv29 ×3, Lv30 ×9 | Lv30 Bow Master (leader), Lv12 enemy Jaro | 30 / 36 |

Use active, living Hero Bowie with an ordinary Church promotion at Swordsman displayed
Lv20 and the baseline's projected inherited stats. Add cumulative Hero growth at displayed
Lv7/14 for effective Lv27/34 and Lv10/16 for effective Lv30/36. Keep the Great Sword
(+29 ATT, Hero eligible) purchased from Pacalon's weapon counter, zero-based index 10.
The counter sells it on the drought-state visit and after the rain returns. This is an
assumed purchase. The lower samples know `EGRESS` and `BOLT 1`, and the higher samples
have `BOLT 2` from effective Lv31.
[Promotion and spell learning](battle-growth-baseline.md#two-ordinary-promotion-samples) ·
[Pacalon stock](../../../research/chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md#shop-catalogs-and-priest-boundary)

## Two-level strength comparison

**Inferred.** Physical rows use landed ordinary singles at effective 0% defender land
effect. Spell damage uses the named rank and elemental resistance. Bow Master’s 87 ATT against lower-level Bowie’s 46 DEF starts at 41 damage. Two rolls can each subtract up to 5.
Hit counts start at
full HP and omit criticals, follow-ups, status and healing.
[Physical resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Spell resolution](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| Battle and matchup | `L_ref` | `L_grind` |
| --- | --- | --- |
| 30–31 Bowie (HP / ATT / DEF) | `HERO` Lv7 · 54 / 63 / 39 | `HERO` Lv14 · 69 / 70 / 55 |
| 30 Bowie → Zalbard | 11–13 damage · 7–8 hits | 16–20 damage · 4–5 hits |
| 30 Zalbard → Bowie, physical | 40–52 damage · 2 hits | 28–36 damage · 2–3 hits |
| 30 Zalbard `BOLT 2` → lightning-neutral Bowie | 16–20 per hit · 3–4 hits | 16–20 per hit · 4–5 hits |
| 31 Bowie → Devil Soldier | 13–15 damage · 4–5 hits | 18–22 damage · 3–4 hits |
| 32 Bowie (HP / ATT / DEF) | `HERO` Lv10 · 61 / 66 / 46 | `HERO` Lv16 · 73 / 72 / 60 |
| 32 Bow Master → Bowie | 31–41 damage · 2 hits | 21–27 damage · 3–4 hits |
| 32 Bowie → Bow Master | 11–13 damage · 4–5 hits | 15–19 damage · 3–4 hits |

Zalbard has 65 MP. Even spending it all on `BOLT 2` at 15 MP per cast allows only four casts. Four hits of 16 leave higher-level Bowie with 5 HP. The fifth hit in the table would require extra MP.

**Unknown.** Natural arrival levels, rolled growth, purchases, routes through each
field, terrain at contact, actual casts and turn order remain open. In Battle32, these
samples precede conversion and say nothing about a particular playthrough's trigger timing.

## Source notes

Original source is pinned to SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.
The linked research owners retain USA retail provenance.

| Check | Pinned source |
| --- | --- |
| Roster, terrain and victory | `spriteset30.asm` through `spriteset32.asm`, `enemydefs.asm`, `battlemapcoords.asm`, `terrainentries.asm`, `custombackgrounds.asm`, `enemyleaderpresence.asm` and `CountRemainingCombatants`. |
| Special actors and spells | `PopulateEnemySpawns`, `GenerateBattleTurnOrder`, `regionactivatedcutscenes.asm`, `rbcs_battle32`, `csub_JaroJoinForce`, `abcs_battle32`, `spelldefs.asm` and `AdjustSpellPower`. |
| Equipment and growth | `Map2_EntityEvent7`, `shopinventories.asm` index 10, `itemdefs.asm` 28/39/49/64/79, `allystats00.asm` and `growthcurves.asm`. Hero Lv7/10/14/16 linear numerators are 52/79/114/132. |
