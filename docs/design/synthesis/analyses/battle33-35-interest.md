# Battle33–35 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle33-35-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

**Who should you hit first to make the next attack count?** At Moun the leader can heal away damage.
At the ship the leader may strike again before help arrives. On the road to Roft a supporting caster may deserve the first attack.

Defeating the leader can clear each field if Bowie survives. These **inferences** assume fresh entry on US retail Normal,
ordinary promotion at Swordsman Lv20 and a purchased, equipped Great Sword.
At [both levels](#comparison-setup), [hit counts](#two-level-strength-comparison) start at full HP with ordinary hits,
0% effective land effect, neutral spell resistance and no healing. Reach and turn order depend on play.

## Battle33 compared with Battle32

The previous fight opened with 16 living enemies before Jaro defected. The battle proper at Moun gate also starts with 16.
Attack the two Mud Men (95 ATT) first and the Shaman leader can heal several wounded enemies with `AURA 2` (11 MP, radius 2).
Bypass them and a Mud Man can take 37–49 of lower-level Bowie's 61 HP in one hit. Two will fell him.

Can the party finish the Shaman in one push? Against 56 HP and 42 DEF, lower-level Bowie with 66 ATT deals **18–24**.
Three minimum hits total 54, leaving just 2 HP. If someone can cover that gap in time, aim for the leader first.
In a prolonged melee the Shaman's eligible physical hits have a 1/4 chance to drain 3–5 MP, capped by the target's remaining MP.
It can also cast `BLAST 3`. Farther back, watch for two Necromancers with `FREEZE 3`.

Count available attackers after the opening scene. Frayja joins before the opening heal.
If still outside the active party, he replaces the first fallen member before the last in ID order, otherwise the last member.
If already active, he skips the swap even on a list of 13. Deployment checks only the first 12, counting fallen allies,
and removes overflow from the active party.

[Moun formation and Frayja](../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md) ·
[Shaman clear](../../../research/chapters/moun-nazca-grans/battle33-outcomes-and-zynk-handoff.md) ·
[Battle32 victory and Jaro](../../../research/chapters/moun-nazca-grans/battle32-outcomes-and-moun-entry.md)

## Battle34 compared with Battle33

At the Nazca ship entrance, 17 living enemies get 18 turn entries. Cameela takes two per round,
with room for other turns between them. She has 99 HP, 96 ATT and 52 DEF.
Three lower-level sword hits take **at most 42**. Two ordinary Iron Ball hits in melee deal **at least 76**,
enough to fell Bowie. Unless several allies can strike together, let support catch up first.
Higher-level Bowie survives two ordinary hits, though criticals, double attacks and counters remain possible.

Stepping back still leaves attack items in play. Even at zero MP Cameela's Iron Ball can cast `BLAZE 3`
and four Dragonewts' Heat Axes can cast `BLAZE 2`, subject to action and target selection.
For the Wish Staff, target the Shaman carrying it first. Both the staff and Cameela’s Iron Ball require qualifying action kills.
The ball also requires a roll of zero out of 32 possible results. For the Sky Orb alone, concentrate on Cameela.
The victory scene awards it automatically, looking for space among joined members and prompting a discard only if all packs are full.

[Formation and terrain](../../../research/chapters/moun-nazca-grans/battle34-initialization-and-opening.md) ·
[Extra turn and regions](../../../research/chapters/moun-nazca-grans/battle34-activation-and-first-turn-dispatch.md) ·
[Victory, drops and Sky Orb](../../../research/chapters/moun-nazca-grans/battle34-outcomes-and-sky-orb-handoff.md)

## Battle35 compared with Battle34

Geshp appears before battle, but the leader among the 13 opening enemies is the Hyper Cannon Bow Rider
(61 HP, 95 ATT, 55 DEF, range 2–3). Before passing the Chaos Wizard, check whether its single-target
`BLAZE 4` (10 MP, range 1–2) can reach Bowie. At the higher level he survives seven ordinary hits from the caster,
yet two spells total **76–100** and can exhaust all 85 HP. If the archer cannot fall in time, evade or stop the caster first.

A detour can bring more enemies. Five Mud Men start off-field at zero HP.
Once region 3 triggers, each can appear if still uninitialized and its starting tile is clear.
Blocking the tile delays entry while the flag still allows retries. A Mud Man killed after entering cannot respawn this way.

[Opening, formation and terrain](../../../research/chapters/moun-nazca-grans/battle35-initialization-and-opening.md) ·
[Hidden Mud Men](../../../research/chapters/moun-nazca-grans/battle35-activation-and-first-turn-dispatch.md#bounded-changed-state-that-reaches-all-five-rows) ·
[Bow Rider clear](../../../research/chapters/moun-nazca-grans/battle35-outcomes-and-roft-return.md)

## Comparison setup

**Confirmed.** Count living enemies on fresh US retail Normal entry. Separate leaders and hidden slots. Enemy ATT includes difficulty and equipment.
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

## Two-level strength comparison

**Inferred.** Physical damage is from one landed, ordinary hit at effective 0%
defender land effect. The Chaos Wizard has 86 ATT and 49 MP. Enhanced `BLAZE 4` starts at 50 with two rolls subtracting up to 6 each.
Spell damage assumes neutral resistance and no critical.
Hit counts start at full HP with no healing or extra attacks.
[Physical resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Spell resolution](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| Battle and matchup | `L_ref` | `L_grind` |
| --- | --- | --- |
| 33 Bowie (HP / MP / ATT / DEF, learned BOLT) | `HERO` Lv10 · 61 / 17 / 66 / 46 · `BOLT 1` | `HERO` Lv17 · 75 / 19 / 73 / 62 · `BOLT 2` |
| 33 Bowie → Shaman | 18–24 damage · 3–4 hits | 25–31 damage · 2–3 hits |
| 33 Mud Man → Bowie | 37–49 damage · 2 hits | 25–33 damage · 3 hits |
| 34 Bowie (HP / MP / ATT / DEF, learned BOLT) | `HERO` Lv10 · 61 / 17 / 66 / 46 · `BOLT 1` | `HERO` Lv18 · 77 / 20 / 74 / 65 · `BOLT 2` |
| 34 Cameela → Bowie | 38–50 damage · 2 hits | 25–31 damage · 3–4 hits |
| 34 Bowie → Cameela | 12–14 damage · 8–9 hits | 18–22 damage · 5–6 hits |
| 35 Bowie (HP / MP / ATT / DEF, learned BOLT) | `HERO` Lv12 · 65 / 18 / 68 / 51 · `BOLT 2` | `HERO` Lv22 · 85 / 21 / 78 / 74 · `BOLT 3` |
| 35 Chaos Wizard → Bowie, physical | 27–35 damage · 2–3 hits | 10–12 damage · 8–9 hits |
| 35 Chaos Wizard `BLAZE 4` → fire-neutral Bowie | 38–50 damage · 2 hits | 38–50 damage · 2–3 hits |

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
