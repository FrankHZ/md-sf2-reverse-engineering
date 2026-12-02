# Battle33–35 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle33-35-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

## Comparison setup

**Confirmed.** Compare numbered slots on first entry in US retail Normal. Battle32 begins
with 16 living enemies when Jaro is unjoined and has 15 original enemies left if he
changes sides before any other deaths. A new type is one absent from the previous
opening roster. The two Necromancer loadouts count as one type. The roster fractions
include the leader, with the ordinary-enemy fractions given separately. Enemy HP / ATT /
DEF uses final Normal ATT after difficulty and equipment.
[Battle32 opening and Jaro](../../../research/chapters/moun-nazca-grans/battle32-activation-jaro-and-first-turn-dispatch.md) ·
[Normal ATT and roster convention](battle27-29-interest.md#comparison-setup)

**Inferred.** Set `L_ref` to the lower median across ordinary starting enemies and
`L_grind` to six levels above the highest ordinary starting enemy, the last nonzero
base kill-EXP bracket against that enemy. List leaders and hidden slots separately.
Battle35 keeps all three Lv36 casters in its group of twelve ordinary enemies.
[Comparison levels and EXP](battle-growth-baseline.md#use-the-two-comparison-levels)

| Battle | Ordinary enemy levels by count | Effective `L_ref` / `L_grind` |
| --- | --- | --- |
| 33 | Lv29 ×3, Lv30 ×10, Lv31 ×2 | 30 / 37 |
| 34 | Lv30 ×8, Lv31 ×3, Lv32 ×5 | 30 / 38 |
| 35 | Lv32 ×9, Lv36 ×3 | 32 / 42 |

Use living, active Bowie, promoted from displayed Swordsman Lv20 to Hero in the Church.
His projected inherited HP / MP / ATT / DEF is 42 / 14 / 28 / 25. Add cumulative Hero
growth at the displayed level, with effective EXP level equal to displayed level plus 20.
Assume he bought and equipped a Great Sword (+29 ATT), which Hero can equip. Pacalon's
weapon counter at zero-based index 10 sells it before these battles. Moun's weapon counter
depends on the restored town setup, and Roft's belongs to a separate town visit.
[Promotion and spell learning](battle-growth-baseline.md#two-ordinary-promotion-samples) ·
[Pacalon stock](../../../research/chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md#shop-catalogs-and-priest-boundary) ·
[Moun stock](../../../research/chapters/moun-nazca-grans/moun-town-painter-and-golem-arm.md) ·
[Roft entry](../../../research/chapters/moun-nazca-grans/nazca-to-roft-and-battle35-admission.md#the-separate-roft-warp-and-fresh-population)

## Battle33 compared with Battle32

**Confirmed.** The Moun gate fight keeps **16 → 16** living enemies. New **3/16**
are the Lv32 Shaman leader and two Mud Men. Mud Men account for **2/15** ordinary
slots and reach **55 / 95 / 51**. One Necromancer's Mage Staff raises ATT from 75
to 83 and adds a `BLAZE 2` attack-item candidate. Both Necromancers retain 42 MP
and learned `FREEZE 3`.

Shaman has **56 / 82 / 42** and 46 MP. Its commands admit `AURA 2` healing
(11 MP, radius 2) and `BLAST 3` offense (8 MP, 13–15 noncritical damage against
wind-neutral targets). The Wish Staff carries an `ATTACK` use effect. The learned
support selector admits `MUDDLE 2` and `DISPEL`, and the staff effect is support type,
outside the attack-item selector. The Shaman's eligible physical hit has a 1/4
MP-drain roll, with 3–5 MP capped by the target's remaining MP. It shares the
drain effect with `SPOIT`, which the Shaman does not learn. Defeating the Shaman
with Bowie alive can clear the field.

Frayja formally joins and is assigned to the fighting party before fresh healing.
If he is still inactive after joining, the scene replaces the first fallen member
among the entries before the last in the ID-ordered active list, or the last
member if none qualifies. If Frayja is already active, the replacement is skipped
even with 13 active members. The later formation pass checks up to 12 entries
and removes the excess from the active party. Dead members within the first 12
still use a check. Jaro can temporarily bring Battle32 to 13 active, and the
completed Battle32 victory scene takes him out of the active party before Moun.

The Map31 crop is 32×38 with a town battle background and its own terrain 33.
Battle32 used outdoor terrain 27. The opening scene and deployed party use
separate placements.
[Moun formation and Frayja](../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md) ·
[Shaman clear](../../../research/chapters/moun-nazca-grans/battle33-outcomes-and-zynk-handoff.md) ·
[Battle32 victory and Jaro](../../../research/chapters/moun-nazca-grans/battle32-outcomes-and-moun-entry.md)

## Battle34 compared with Battle33

**Confirmed.** The Nazca approach goes **16 → 17** live. New **5/17** are Cameela
and four Dragonewts, which account for **4/16** ordinary slots. Dragonewts have
**60 / 87 / 42**, 0 MP and an equipped Heat Axe with `BLAZE 2` as an attack-item
candidate. An equipped attack item can qualify without a separate placement
permission. Actual use still depends on the action selector and target.

Lv50 Cameela has **99 / 96 / 52**, 0 MP and an adjacent Iron Ball attack. The
equipped ball can also supply `BLAZE 3` as an attack item. Her normal prowess
rolls are each 1/4 for a +25% physical critical, a double attack and a counter
when eligible. Separately, the extra-turn bit in her current agility (186,
numerical 58) gives the seventeen fresh enemies eighteen total entries in the
round order. That second entry can come apart from her first in the order.
Defeating her with Bowie alive can clear the field. The victory scene awards the
Sky Orb through the mandatory item service, which searches the joined force for
space and opens a discard prompt if all inventories are full. The Iron Ball and
Wish Staff are conditional battle drops.

Map55 has a 32×32 crop with a Nazca battle background and its own terrain 34.
Six activation areas are declared and the fresh formation starts outside them.
[Formation and terrain](../../../research/chapters/moun-nazca-grans/battle34-initialization-and-opening.md) ·
[Extra turn and regions](../../../research/chapters/moun-nazca-grans/battle34-activation-and-first-turn-dispatch.md) ·
[Victory, drops and Sky Orb](../../../research/chapters/moun-nazca-grans/battle34-outcomes-and-sky-orb-handoff.md)

## Battle35 compared with Battle34

**Confirmed.** The road to Roft goes **17 → 13** live. New **9/13** are Bow Rider,
Chaos Wizard, three Purple Worms, two Griffins and two Mist Demons. These occupy
**8/12** ordinary slots after removing Bow Rider. Purple Worms and Griffins have
97 and 96 ATT. A Mist Demon has 100 ATT, 28 MP and learned `MUDDLE 2` (11 MP),
which its support command can select. The Chaos Wizard's 49 MP supports learned
`BLAZE 4` (10 MP, range 1–2, one target). Its enhanced cast deals **38–50**
noncritical damage against a fire-neutral target.

Lv33 Bow Rider leads with **61 / 95 / 55** and a Hyper Cannon at range 2–3.
Geshp appears in the before-battle scene. The battle-start, leader-defeated and
after-battle scene slots are empty. The shared leader rule still clears the
remaining enemies when Bow Rider falls with Bowie alive.

Five declared Mud Men start off-field at 0 HP. Initial ally positions leave
their activation region untouched. Region 3 can later admit them when the
slots are still uninitialized and their spawn tiles are clear. An occupied
tile can delay the appearance while the flag stays set. A slot initialized
this way keeps its maximum HP after defeat, so the same rule cannot spawn
it again. The 48×32 Map76 crop at (16,12) uses outdoor terrain 35 and an outdoor
battle background. The close-set enemy formation is separate from the northeast
ally placement.
[Opening, formation and terrain](../../../research/chapters/moun-nazca-grans/battle35-initialization-and-opening.md) ·
[Hidden Mud Men](../../../research/chapters/moun-nazca-grans/battle35-activation-and-first-turn-dispatch.md#bounded-changed-state-that-reaches-all-five-rows) ·
[Bow Rider clear](../../../research/chapters/moun-nazca-grans/battle35-outcomes-and-roft-return.md)

## Two-level strength comparison

**Inferred.** Physical damage is from one landed, ordinary hit at effective 0%
defender land effect. Spell damage assumes neutral resistance and no critical.
Hit counts start at full HP with no healing or extra attacks.
[Physical resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Spell resolution](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| Battle and matchup | `L_ref` | `L_grind` |
| --- | --- | --- |
| 33 Bowie (HP / MP / ATT / DEF, learned BOLT) | `HERO` Lv10 · 61 / 17 / 66 / 46 · `BOLT 1` | `HERO` Lv17 · 75 / 19 / 73 / 62 · `BOLT 2` |
| 33 Mud Man → Bowie | 37–49 damage · 2 hits | 25–33 damage · 3 hits |
| 34 Bowie (HP / MP / ATT / DEF, learned BOLT) | `HERO` Lv10 · 61 / 17 / 66 / 46 · `BOLT 1` | `HERO` Lv18 · 77 / 20 / 74 / 65 · `BOLT 2` |
| 34 Cameela → Bowie | 38–50 damage · 2 hits | 25–31 damage · 3–4 hits |
| 34 Bowie → Cameela | 12–14 damage · 8–9 hits | 18–22 damage · 5–6 hits |
| 35 Bowie (HP / MP / ATT / DEF, learned BOLT) | `HERO` Lv12 · 65 / 18 / 68 / 51 · `BOLT 2` | `HERO` Lv22 · 85 / 21 / 78 / 74 · `BOLT 3` |
| 35 Chaos Wizard → Bowie, physical | 27–35 damage · 2–3 hits | 10–12 damage · 8–9 hits |
| 35 Chaos Wizard `BLAZE 4` → fire-neutral Bowie | 38–50 damage · 2 hits | 38–50 damage · 2–3 hits |

Cameela's extra entries and prowess can change how many rounds those hits take.
Higher DEF cuts the Chaos Wizard's physical damage, while `BLAZE 4` keeps its
damage range against the same resistance.

**Unknown.** Natural arrival levels, promotion and rolled growth, purchases, exact
walkability and land effect at contact, actual AI choices and turn order, and
whether or when Mud Men appear in a particular playthrough.

## Source notes

Original source is pinned to SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.
The linked research owners retain USA retail provenance.

| Check | Pinned source |
| --- | --- |
| Roster and terrain | `spriteset32.asm` through `spriteset35.asm`, `enemydefs.asm`, `battlemapcoords.asm`, `terrainentries.asm` and `custombackgrounds.asm`. |
| Party and victory | Battle33 `cs_beforebattle.asm`, `csc51_joinBattleParty`, `InitializeAllAlliesBattlePositions`, `PopulateEnemySpawns`, `enemyleaderpresence.asm`, Battle34 `cs_afterbattle.asm` and `ReceiveMandatoryItem`. |
| Attacks, magic and turns | `criticalhitdefs.asm`, `inflictAilment_AbsorbMp`, `GenerateBattleTurnOrder`, `aicommandsets.asm`, `GetNextUsableAttackItem`, `spelldefs.asm` and `AdjustSpellPower`. |
| Growth and equipment | `allystats00.asm`, `growthcurves.asm`, `Map2_EntityEvent7`, `shopinventories.asm` index 10 and `itemdefs.asm`. |
