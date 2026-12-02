# Battle24–26 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle24-26-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

## Comparison setup

Compare numbered slots 23 through 26 at first fresh entry in US retail Normal.
The northbound route returns to New Granseal before Battle24, opens North Cave for
Battle25 and passes the Ketto area before the Battle26 ambush.
[Chapter route](../chapters/northern-travel-mitula/chapter-overview.md)

**Confirmed.** Counts use living enemy placements at entry. “New” means an enemy type
absent from the previous slot. HP / ATT / DEF includes difficulty and equipment in ATT.
Completed fresh repeats can substitute enemies in 24 and 26. Battle25 keeps its base roster.
[Battle24 repeat selection](../../../research/chapters/northern-travel-mitula/battle24-initialization-and-first-control.md#f524-and-actual-repeat-selection) ·
[Battle26 repeat selection](../../../research/chapters/northern-travel-mitula/battle26-initialization-and-roster.md#completion-held-upgrade-alternative)

**Inferred comparison levels.** Use the [lower weighted median and EXP taper](battle-growth-baseline.md#use-the-two-comparison-levels).
Exclude the leader instances and list Battle26's lone Lv26 Wizard separately from the
main group, which tops out at Lv24. At effective Lv30, the highest level in that group
and the Lv24 Lizardman are in the 10-base-kill-EXP bracket. The Wizard still gives 30 base
kill EXP and reaches the 10 bracket at effective Lv32. The reference levels describe the
selected opposition and per-kill taper.

| Battle | Ordinary enemy levels by count | Separate enemies | Effective `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 23 | Lv21 ×6, Lv22 ×5 | Lv25 Willard (leader) | 21 / 28 |
| 24 | Lv21 ×6, Lv22 ×5, Lv23 ×2, Lv24 ×3 | — | 22 / 30 |
| 25 | Lv21 ×5, Lv22 ×3, Lv23 ×3, Lv24 ×4 | — | 22 / 30 |
| 26 | Lv22 ×4, Lv23 ×6, Lv24 ×3 | Lv24 Lizardman (leader), Lv26 Wizard | 23 / 30 |

Use active, living Hero Bowie. Both brackets assume ordinary Church promotion at
Swordsman Lv20 and carry forward the [growth baseline's projected inheritance](battle-growth-baseline.md#two-ordinary-promotion-samples).
Add cumulative Hero growth at displayed Lv2, 3 or 10 for the corresponding effective
Lv22, 23 or 30. These rows know `EGRESS` and `BOLT 1` (8 MP each). The `BOLT 2` threshold
is effective Lv31, beyond the table's samples.

Assume Bowie bought a Buster Sword (+26 ATT, Hero eligible) at New Granseal upon the
post-Creed return. The proper weapon counter after the basement event uses zero-based
index 8, which stocks it before Battle24. The older New Granseal counter uses index 2.
Ketto's optional counter (index 9 after merchant relocation) also sells it before Battle26.
The examples use the same purchase across both brackets and all three battles.
[New Granseal return](../../../research/chapters/northern-travel-mitula/new-granseal-return-and-astral-following.md) ·
[Ketto merchant](../../../research/chapters/northern-travel-mitula/ketto-interactions-and-merchant-relocation.md)

## Battle24 compared with Battle23

**Confirmed.** The Burrow's leader and adjacent breath give way to an army with area spells,
longer ranged weapons and a full-clear objective.

| Change | First-visit facts |
| --- | --- |
| Roster | **12 → 16**, all new (**16/16**, 100%): 6 Skeletons, 5 flying Lesser Demons, 3 Dark Snipers and 2 Dark Bishops. A Demon has **40 / 61 / 37**, 5 more ATT and 5 more DEF than a Rat with 1 less HP. Dark Snipers have **38 / 53 / 37** and Hyper Cannon range 2–3. |
| Learned magic | The two 38-MP Bishops learn `AURA 1` (7 MP, range 0–3, radius 1) and `BLAST 3` (8 MP, range 1–2, radius 1). The healing AI can consider living allies at or below two-thirds HP and look for a reachable cast. Enhanced `AURA 1` has power 18 before the missing-HP cap. The five 21-MP Demons learn `BLAZE 3` (10 MP, range 1–2, radius 1) and `BOOST 2` (5 MP). The attack selector can use `BLAST 3` and `BLAZE 3` for **13–15** wind and **14–18** fire damage per neutral target without criticals. The ordinary support command accepts only `DISPEL 1` and `MUDDLE 2`, so the learned `BOOST 2` fails that check. |
| Held Blizzard | The second Bishop carries Blizzard, which can drop from a qualifying action kill. Fresh inventory insertion strips its AI-use bit. The equipped Flail also ends the ordinary attack-item scan before Blizzard's slot. When independently usable, Blizzard spends no MP, is consumed, and uses adjacent single-target ice damage with power 33. It is separate from the Bishop's learned spells. |
| Clear and terrain | The first Bishop uses leader AI, but victory with Bowie alive requires clearing all 16 enemies. Map72 uses a 32×30 crop at (1,32), its own battle terrain and terrain-based combat backgrounds. The ally templates cluster in the west, with the first Bishop northeast of them. Three regions gate selected enemies. |

[Formation, spells and item rules](../../../research/chapters/northern-travel-mitula/battle24-initialization-and-first-control.md) ·
[Full clear](../../../research/chapters/northern-travel-mitula/battle24-outcomes-through-north-cliff-preparation.md#actual-end-checks-and-battle24-discriminators)

## Battle25 compared with Battle24

**Confirmed.** North Cave keeps the caster ranks and full-clear objective. A single
Dark Soldier raises the physical stat ceiling, and one additional Dark Sniper carries a long-range gun.

| Change | First-visit facts |
| --- | --- |
| Roster | **16 → 15**. The Dark Soldier is the only new type (**1/15**, 7%). The other 14 are 5 Skeletons, 4 Dark Snipers, 3 Lesser Demons and 2 Dark Bishops. The Soldier's **35 / 63 / 46** exceeds a Skeleton by **5 / 9 / 6**. Its Large Axe attacks adjacent targets. |
| Magic | Bishops and Demons retain the road's attack and healing ranks. The 17-MP Soldier learns `ATTACK 1`. The same support-command filter that rejects `BOOST 2` also rejects `ATTACK 1`. The cave roster carries no Blizzard. |
| Clear and terrain | All 15 enemies count toward victory with Bowie alive. Defeating the Soldier in the first slot alone leaves the remaining enemies. Map48 uses a 32×32 crop at (28,0), distinct from the earlier western cave fight, with its own terrain and a fixed cave backdrop. The ally templates cluster in the southeast and three regions gate selected rows. The Fairy Tear chest is a separate field interaction after battle. |

[Formation, spells and cave](../../../research/chapters/northern-travel-mitula/battle25-initialization-and-first-control.md) ·
[Full clear and cave return](../../../research/chapters/northern-travel-mitula/battle25-outcomes-through-ketto-entry.md#actual-termination-and-battle25-outcome-joins)

## Battle26 compared with Battle25

**Confirmed.** The return to Map72 brings a different battlefield and restores leader clear.
Geshp appears in the confrontation scene. The fight's leader is a Lizardman.

| Change | First-visit facts |
| --- | --- |
| Roster | **15 → 15**. The Lizardman and Wizard are new (**2/15**, 13%). The other 13 are 4 Dark Soldiers, 4 Lesser Demons, 3 Dark Snipers and 2 Dark Bishops. Skeletons leave. The Lizardman's **40 / 67 / 45** gives it 4 more ATT and 5 more HP than a Dark Soldier, with 1 less DEF and an ice weakness. |
| Magic and ring | The Wizard has **37 / 59 / 40**, 37 MP and enhanced `BLAZE 3`. With full MP spent solely on rank 3, it can cast three times versus two for a Demon. The first Dark Bishop holds the conditional one-time Black Ring drop. The ring enters inventory unequipped and adds no ATT to the Bishop. Leader cleanup does not award the ring. |
| Clear and rescue | Defeating the Lizardman with Bowie alive can clear remaining enemies. Geshp has no enemy slot in the fresh fight. Higins starts as a 0-HP neutral, outside the living-enemy count. The first-victory rescue scene recruits him. |
| Terrain | The Map72 crop is 36×32 at (28,0), with its own terrain payload and the same terrain-based background mode as 24. The ally templates are southwest of the leader group. Three regions gate selected rows. The Lizardman, Wizard and nearby Bishop bypass region standby. |

[Enemy formation, neutral and crop](../../../research/chapters/northern-travel-mitula/battle26-initialization-and-roster.md) ·
[Geshp's scene](../../../research/chapters/northern-travel-mitula/battle26-admission-and-geshp-confrontation.md) ·
[Leader clear, drop and rescue](../../../research/chapters/northern-travel-mitula/battle26-outcomes-and-higins-recruitment.md)

## Two-level strength comparison

**Inferred.** Physical samples use landed ordinary singles at effective 0% defender land
effect. Spell damage uses the named rank and the target's elemental resistance. Hit counts
start from full HP and omit criticals, follow-ups, status and healing. Hold the Battle24
Bowie profile fixed for the Rat/Demon comparison.
[Physical resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Spell resolution](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| Battle and matchup | `L_ref` | `L_grind` |
| --- | --- | --- |
| 24–25 Bowie (HP / ATT / DEF) | `HERO` Lv2 · 44 / 55 / 27 | `HERO` Lv10 · 61 / 63 / 46 |
| 24 Battle23 Rat → Bowie | 23–29 damage · 2 hits | 8–10 damage · 7–8 hits |
| 24 Lesser Demon → Bowie | 26–34 damage · 2 hits | 13–15 damage · 5 hits |
| 24 Lesser Demon `BLAZE 3` → fire-neutral Bowie | 14–18 damage · 3–4 hits | 14–18 damage · 4–5 hits |
| 25 Bowie → Skeleton | 13–15 damage · 2–3 hits | 19–23 damage · 2 hits |
| 25 Bowie → Dark Soldier | 7–9 damage · 4–5 hits | 13–17 damage · 3 hits |
| 26 Bowie (HP / ATT / DEF) | `HERO` Lv3 · 46 / 56 / 30 | `HERO` Lv10 · 61 / 63 / 46 |
| 26 Bowie → Lizardman | 9–11 damage · 4–5 hits | 14–18 damage · 3 hits |
| 26 Lizardman → Bowie | 29–37 damage · 2 hits | 17–21 damage · 3–4 hits |

Battle24's higher DEF sample leaves the Demon's `BLAZE 3` damage unchanged. The
Soldier's extra DEF separates it from the Skeleton even with the same upgraded sword.
In Battle26, keeping the earlier Broad Sword (+22 ATT) instead would take 6 / 3–4 hits on
the Lizardman, compared with 4–5 / 3 for the Buster Sword.

**Unknown.** Natural arrival levels, rolled growth, purchases, first turns, actual casts,
paths and land effect at contact remain open. Crop and region data describe the starting
field and the conditions for activation.

## Source notes

The linked owners use the USA retail baseline and pinned SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`.

| Check | Pinned source |
| --- | --- |
| Rosters, terrain and outcomes | `spriteset23.asm` through `spriteset26.asm`, `enemydefs.asm`, `battlemapcoords.asm`, `terrainentries.asm`, `custombackgrounds.asm`, `enemyleaderpresence.asm`, `battleneutralentities.asm` and `enemyitemdrops.asm`. |
| Spell and item selection | `spelldefs.asm`, `spellelements.asm`, `AdjustSpellPower`, `command/heal.asm`, `command/support.asm`, `GetNextUsableAttackItem` and `AddItem`. |
| Shop and growth | `Map6_EntityEvent5` checks 702 and 802 and requires the counter-side interaction for index 8. Ketto uses index 9. `shopinventories.asm`, `itemdefs.asm` 62/63, `allystats00.asm` and `growthcurves.asm` provide the stock, equip and growth inputs. Promoted Lv2/3/10 linear numerators are 8/17/79. |
