# Battle24–26 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle24-26-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

**When the front line is tied up and the back line is under fire, who needs help first?** On the
northern road and in the cave every enemy must fall. Spending several attacks on the toughest one may
give distant gunners more shots. Back on Map72, focusing on one target can finally silence them all.

These **Inferred** first-visit comparisons on US Normal assume ordinary promotion at Swordsman Lv20
and a purchased, equipped Buster Sword. Use the same Lv2 and Lv10 Hero projections on the road and in
the cave, then Lv3 for the lower ambush sample. Count ordinary singles from full HP at effective 0%
defender land effect without healing or assumed turn order.
[Damage at both levels](#two-level-strength-comparison) ·
[Levels and sword availability](#comparison-setup)

## Battle24 compared with Battle23

In the Burrow, a wounded ally out of adjacency was safe from an Ooze's breath at that moment. On the
road three Dark Snipers can shoot 2–3 tiles with Hyper Cannons even with Bowie in front. Five flying
Lesser Demons know `BLAZE 3` and two Dark Bishops know `BLAST 3`. Both spells target 1–2 tiles away
with radius 1, dealing 14–18 fire and 13–15 wind damage respectively to neutral targets. A companion
one square behind Bowie can share the hit.

How much room does sending Bowie ahead buy? At 44 HP he falls to two physical hits from a Lesser
Demon. At 61 HP it takes five. Fire damage against fire-neutral Bowie stays the same. Even the higher
sample could fall in four casts. A single Demon has 21 MP for at most two casts at 10 MP each. When
several can cast, check more than the nearest one's MP.

Try to get the wounded ally out of range while keeping healing in reach. If that fails, prioritize
the enemy that can reach past the front line. The first Dark Bishop uses leader orders, yet Bowie
must survive all sixteen enemies. The reason to focus on a Bishop is to stop healing.

An enemy at or below two-thirds HP can prompt a reachable `AURA 1` (7 MP, range 0–3, radius 1,
enhanced power 18) that helps several wounded enemies at once. The second Bishop's Blizzard has its
own drop conditions and is unavailable to the ordinary attack-item selection here.

[Formation, spells and item rules](../../../research/chapters/northern-travel-mitula/battle24-initialization-and-first-control.md) ·
[Full clear](../../../research/chapters/northern-travel-mitula/battle24-outcomes-through-north-cliff-preparation.md#actual-end-checks-and-battle24-discriminators)

## Battle25 compared with Battle24

Two Bishops and three Lesser Demons remain in the cave. The number of Dark Snipers rises from three
to four. If a gunner can already shoot the healer, can Bowie afford to cut down the Dark Soldier
first?

The Soldier's Large Axe needs adjacency. He has 35 HP and 46 DEF. At Lv2 Bowie needs two or three
hits against a Skeleton (30 HP, 40 DEF), four or five against the Soldier. Even the higher sample
needs two and three respectively. If Bowie can stay clear of the axe and reach a gunner, leave the
Soldier for later. If the Soldier is beside the wounded ally or blocking help, combine attacks to
clear him out.

The Soldier occupies the first enemy slot, yet Bowie must survive all fifteen enemies. Passing him
may relieve the back line, but the party must still finish him later. The Fairy Tear chest is a
separate interaction after battle.

[Formation, spells and cave](../../../research/chapters/northern-travel-mitula/battle25-initialization-and-first-control.md) ·
[Full clear and cave return](../../../research/chapters/northern-travel-mitula/battle25-outcomes-through-ketto-entry.md#actual-termination-and-battle25-outcome-joins)

## Battle26 compared with Battle25

Now one target may be worth the risk. The road uses a 32×30 area of Map72 starting at `(1,32)`. The
ambush uses different terrain in a 36×32 area starting at `(28,0)`. Reconsider the approach. Geshp
appears in the confrontation and has no combat slot. Higins starts as a neutral with 0 combatant HP
and joins in the first victory's rescue. Among fifteen foes the **Lizardman** starting at `(22,7)`
can trigger cleanup on defeat with Bowie alive.

The leader has 40 HP, 67 ATT, 45 DEF and an ice weakness. At Lv3 Bowie needs four or five hits with
the Buster Sword. Keeping the Broad Sword (+22 ATT, 52 total) gives 7 damage for six hits. Bowie
falls in two hits. In the higher sample upgrading from 59 to 63 ATT changes three or four hits to
three, yet Bowie himself could fall on the third hit. Check who can contribute damage or healing even
if he can reach the leader.

The leader, nearby Wizard and Dark Bishop all bypass region standby. The Wizard's 37 MP buys up to
three casts if spent only on `BLAZE 3`. If support is lagging, deal with fire or gunfire threatening
the back line first. If help is in place, finishing the leader can skip the rest of the field at the
cost of the first Bishop's Black Ring if its drop is still pending.

[Enemy formation, neutral and crop](../../../research/chapters/northern-travel-mitula/battle26-initialization-and-roster.md) ·
[Region checks and orders](../../../research/chapters/northern-travel-mitula/battle26-activation-and-first-turn-dispatch.md#per-row-activation-writes) ·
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
| 24 Battle23 Rat (56 ATT) → Bowie | 23–29 damage · 2 hits | 8–10 damage · 7–8 hits |
| 24 Lesser Demon (61 ATT) → Bowie | 26–34 damage · 2 hits | 13–15 damage · 5 hits |
| 24 Lesser Demon `BLAZE 3` → fire-neutral Bowie | 14–18 damage · 3–4 hits | 14–18 damage · 4–5 hits |
| 25 Bowie → Skeleton | 13–15 damage · 2–3 hits | 19–23 damage · 2 hits |
| 25 Bowie → Dark Soldier | 7–9 damage · 4–5 hits | 13–17 damage · 3 hits |
| 26 Bowie (HP / ATT / DEF) | `HERO` Lv3 · 46 / 56 / 30 | `HERO` Lv10 · 61 / 63 / 46 |
| 26 Bowie → Lizardman | 9–11 damage · 4–5 hits | 14–18 damage · 3 hits |
| 26 Lizardman → Bowie | 29–37 damage · 2 hits | 17–21 damage · 3–4 hits |

**Unknown.** Natural arrival levels, rolled growth, purchases, first turns, actual casts,
paths and land effect at contact remain open. Crop and region data describe the starting
field and the conditions for activation.

## Comparison setup

Compare numbered slots 23 through 26 at first fresh entry in US retail Normal.
The northbound route returns to New Granseal before Battle24, opens North Cave for
Battle25 and passes the Ketto area before the Battle26 ambush.
[Chapter route](../chapters/northern-travel-mitula/chapter-overview.md)

**Confirmed.** Counts use living enemy placements at entry. HP / ATT / DEF includes difficulty and equipment in ATT.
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
The table assumes that Bowie equips it at both levels in all three battles.
[New Granseal return](../../../research/chapters/northern-travel-mitula/new-granseal-return-and-astral-following.md) ·
[Ketto merchant](../../../research/chapters/northern-travel-mitula/ketto-interactions-and-merchant-relocation.md)

## Source notes

The linked owners use the USA retail baseline and pinned SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`.

| Check | Pinned source |
| --- | --- |
| Rosters, terrain and outcomes | `spriteset23.asm` through `spriteset26.asm`, `enemydefs.asm`, `battlemapcoords.asm`, `terrainentries.asm`, `custombackgrounds.asm`, `enemyleaderpresence.asm`, `battleneutralentities.asm` and `enemyitemdrops.asm`. |
| Spell and item selection | `spelldefs.asm`, `spellelements.asm`, `AdjustSpellPower`, `command/heal.asm`, `command/support.asm`, `GetNextUsableAttackItem` and `AddItem`. |
| Shop and growth | `Map6_EntityEvent5` checks 702 and 802 and requires the counter-side interaction for index 8. Ketto uses index 9. `shopinventories.asm`, `itemdefs.asm` 62/63, `allystats00.asm` and `growthcurves.asm` provide the stock, equip and growth inputs. Promoted Lv2/3/10 linear numerators are 8/17/79. |
