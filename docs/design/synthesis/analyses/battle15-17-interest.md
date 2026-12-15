# Battle15–17 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle15-17-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

**Can a better sword end the battle sooner for Bowie?** In the Hall,
first identify which Arrow Launcher matters. On the river, an early
wound can let the Kraken Head act sooner. West of Hassan a new sword
can save several hits, but killing one enemy can no longer win the battle.

These first visits on Normal follow battle numbers. The raft can reach
the Kraken first and the West Road requires neither Panel nor Sword.
**Inferred tactics** assume active allies who defer promotion. Use Bedoe gear in the Hall and
on the river, then test early Hassan weapons on the road. See [routes,
equipment and projections](#comparison-setup). Cells give ally HP /
equipped ATT / DEF, damage and hits to defeat from full HP. Count ordinary
landed singles at effective 0% land effect without healing, spells or
special effects.

## Battle15 compared with Battle14

**Both Launchers shoot equally hard. Only one can end the fight.** The
desert required a full clear. The leader starts at (14,5) and the other
machine at (21,13). Here, if the defeat check finds Bowie alive
and Arrow Launcher 128 at zero HP, it sweeps the remaining enemies.
If only the other machine is in reach, killing it removes one source
of arrows but still leaves the leader to fight.

Both shoot at exactly two squares. Hold Sarah at Lv14 and both the desert
Death Archer and a Launcher take two arrows to fell her. After the first
she has at least 10 HP left against the Archer but only 3 guaranteed against
the Launcher. If Bowie needs her healing, check whether she can avoid that
distance and watch for flying Gargoyles. At Lv23 the old Archer needs 5–6
shots and the Launcher still takes just three.

Lv14 Bowie needs 4–5 Long Sword hits to remove 33 HP. If he already bought
and equipped a Steel Sword in Hassan, ATT rises from 33 to 37. Against
DEF 24 each hit deals 11–13 and three suffice. Fewer hits still leave
Sarah needing protection while Bowie attacks.

| Matchup | `L_ref` Lv14 | `L_grind` Lv23 |
| --- | --- | --- |
| Battle14 Death Archer → Sarah | 24/23/14 · 26 MP · 12–14 damage · 2 hits | 34/29/20 · 36 MP · 6–8 damage · 5–6 hits |
| Arrow Launcher → Sarah | 24/23/14 · 26 MP · 17–21 damage · 2 hits | 34/29/20 · 36 MP · 13–15 damage · 3 hits |
| Bowie → Arrow Launcher | 32/33/18 · 7–9 damage · 4–5 hits | 47/44/28 · 16–20 damage · 2–3 hits |

After first victory, leave inventory room for the Wooden Panel in the north
chest at (14,2) during exploration. Use it at Ribble’s tree to reach the Sword.
The Power Water trap is a different chest. The US battle menu offers no
in-bounds Search for it and its hidden Golem is outside the initial fifteen.

[Desert roster and outcome](../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) ·
[Hall formation and clear](../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#formation-definitions-and-hidden-golem) ·
[US trap boundary](../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#chest-triggered-spawn-and-power-water-drop) ·
[Hall victory](../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#terminal-victory-retreat-and-normal-suspend) ·
[Panel, tree and Sword](../../../research/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md)

## Battle16 compared with Battle15

**On the river, even a first cut can change when the Head acts.** With
Bowie alive, killing Head 128 can sweep the limbs and victory follows
when death processing empties the enemy count. A full-HP Head reaching
its `SWARM` check waits while fewer than five enemies have zero HP.
Any five count. A wounded Head bypasses that wait on the current check.
Both of its turn entries each round face the check separately under normal AI.

Lv14 Bowie deals just 4 per Long Sword hit against the Head and needs
nine. If allies cannot follow up, a probing blow can let it act before
the fifth limb falls. Dealing with approaching Legs and range 1–2 Arms
first can buy time to position support before the fifth limb falls. Three
Legs act normally. Five Legs and both Arms have their own wait thresholds,
so limbs may already be attacking while the Head waits.

The table compares physical hits only. Lv14 Jaha survives one Leg hit
but can fall to one from the Head. Both the Head's physical attack and
single-target `AQUA 1` reach 1–3 squares. When unconfused with both options
and no item candidate, it prefers the breath (0 MP, power 13). Physical
damage alone cannot predict targets or how many attacks will land.

| Matchup | `L_ref` Lv14 | `L_grind` Lv22 |
| --- | --- | --- |
| Leg → Jaha | 25/34/24 · 12–14 damage · 2–3 hits | 34/42/34 · 4 damage · 9 hits |
| Head → Jaha | 25/34/24 · 20–26 damage · 1–2 hits | 34/42/34 · 12–16 damage · 3 hits |
| Bowie → Head | 32/33/18 · 4 damage · 9 hits | 45/43/27 · 12–14 damage · 3 hits |

[Kraken parts and reach](../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#all-eleven-enemy-rows-and-three-complete-definitions) ·
[Waiting](../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#zero-regions-exact-defeated-count-and-swarm-waiting) ·
[Movement](../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#complete-streams-live-arm-orders-and-movement) ·
[Turn entries](../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#head-sprite-identity-round-generation-and-control-endpoint) ·
[River introduction](../../../research/chapters/southern-travel-creed/south-parmecia-through-kraken-battle16-entry.md) ·
[Victory check](../../../research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md#outcome-selection-and-return-state)

## Battle17 compared with Battle16

**West of Hassan, test new weapons against the two Soulsowers.** DEF 32
beats even the Head by 3. Killing Soulsower 128 still leaves Bowie needing
to survive all fourteen enemies. Hold one full-HP target at 27 HP and
change weapons at the same level.

| Equipped weapon | Lv15 damage / hits | Lv23 damage / hits |
| --- | --- | --- |
| Bowie's Long Sword | 2 / 14 | 10–12 / 3 |
| Bowie's Steel Sword | 6 / 5 | 12–16 / 2–3 |
| Bowie's Achilles Sword (after completing the Sword branch) | 7–9 / 3–4 | 15–19 / 2 |
| Jaha's Middle Axe | 3 / 9 | 9–11 / 3 |
| Jaha's Power Axe | 7 / 4 | 13–15 / 2–3 |

At Lv15 the Hassan Steel Sword saves nine hits and the Power Axe saves
five. At Lv23 either upgrade can still take three hits. Now use Steel
Sword and Power Axe below, holding Jaha at his road stats even against
the Kraken Leg. Lv15 Jaha needs four hits to drop a Soulsower but falls
to two. A critical can also inflict `STUN`. Without help attacking or
timely healing, even the new axe leaves him exposed. When positioning support,
watch for two Launchers shooting at exactly two squares and area fire from
two Master Mages.

| Matchup | `L_ref` Lv15 | `L_grind` Lv23 |
| --- | --- | --- |
| Battle16 Leg → Jaha | 26/39/25 · 11–13 damage · 2–3 hits | 35/47/36 · 2 damage · 18 hits |
| Soulsower → Jaha | 26/39/25 · 14–18 damage · 2 hits | 35/47/36 · 7 damage · 5 hits |
| Bowie → Soulsower | 34/38/19 · 6 damage · 5 hits | 47/48/28 · 12–16 damage · 2–3 hits |

[West Road formation](../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#all-fourteen-enemy-rows-and-six-complete-bases) ·
[Regions](../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#both-regions-exact-projections-and-assigned-standby) ·
[Repeat selection](../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#f517-and-actual-repeat-definition-selection) ·
[Outcome](../../../research/chapters/southern-travel-creed/hassan-departure-and-battle17-outcomes.md#end-conditions-and-firstrepeated-outcome-returns)

## Comparison setup

These are first-visit US retail encounters on Normal. The edges 14 → 15,
15 → 16 and 16 → 17 compare numbered slots. The raft route reaches the
Kraken before landfall near Hassan, and Battle16 admission does not require
clearing 14 or 15. Battle17 can admit independently of Battle14/15 completion,
Rohde's agreement or Sword possession. Battle17's Map69 scan can also select
Battle09 first if its unlock is still set. The comparisons therefore allow a
Kraken-first route and a West Road visit before the Panel/Sword detour.
The earliest normal pre-raft access to the shrine and the player's actual
route are **Unknown** here.
[Desert admission](../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md#map70-request-cooldown-and-ordered-admission) ·
[Kraken admission](../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#map49-and-fresh-versus-suspended-lifetime) ·
[Hassan landfall](../../../research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md#selected-map69-to-hassan-request) ·
[West Road admission](../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#ordered-map69-selection-and-entry-lifetimes)

Enemy triplets are **HP / final ATT / DEF**. Compute Normal ATT as
`floor(base ATT × 5 / 4) + equipped ATT bonus`. Counts are for live
placements at entry and “retained” means a returning enemy type. Each battle
uses its own terrain payload decoded to 48×48 storage. The operating crop
and background are separate selectors. Crop and formation records establish
the starting structure. Exact paths, first contacts and defender land effect
at contact are **Unknown**.

| Battle | **Confirmed** first-visit roster |
| --- | --- |
| 15 | **6/15 new**: 4 Gargoyles **29/38/23** and 2 Arrow Launchers **33/35/24**. **9/15 retained types**: 5 Golems **24/35/24** (+1), 2 Master Mages **28/25/18** (+1) and 2 Black Monks **30/33/18** (same). The 4 Zombies **27/32/20**, 2 Evil Clouds **22/30/18** and 2 Death Archers **27/28/19** leave. |
| 16 | **11/11 new, 0 retained**: 8 Kraken Legs **24/38/26**, 2 Kraken Arms **30/42/28** and the separate Head **35/50/29**. The limb HP/ATT/DEF maxima are **30/42/28** versus the Hall's ordinary **33/38/24**. Even the Legs match the Gargoyle's 38 ATT. |
| 17 | **14/14 new relative to Battle16, 0 retained**. Twelve placements reuse Battle15 types with unchanged stats: 4 Gargoyles **29/38/23**, 2 Golems **24/35/24**, 2 Arrow Launchers **33/35/24**, 2 Master Mages **28/25/18** and 2 Black Monks **30/33/18**. Two Soulsowers **27/43/32** join them. |

### Two level references

Use the lower spawn-weighted median of ordinary enemy levels for `L_ref`
and the highest ordinary level plus six for `L_grind`. Count the second
Arrow Launcher as ordinary, separate out the leader instance and the
Kraken Head, and include the eight Legs and two Arms as the Head's
ordinary opposition for the EXP anchor. Battle14 is shown to make the
predecessor comparable.
[EXP and level selection](battle-growth-baseline.md#use-the-two-comparison-levels)

| Battle | Ordinary enemy levels by count | Separate leader | `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 14 | Lv10 ×4, Lv11 ×4, Lv12 ×4, Lv14 ×3 | — | 11 / 20 |
| 15 | Lv12 ×5, Lv14 ×4, Lv15 ×4, Lv17 ×1 | Lv17 Arrow Launcher | 14 / 23 |
| 16 | Lv14 ×8, Lv16 ×2 | Lv18 Kraken Head | 14 / 22 |
| 17 | Lv12 ×2, Lv14 ×4, Lv15 ×4, Lv16 ×2, Lv17 ×2 | — | 15 / 23 |

At `L_grind` the highest ordinary level is in the +6 bracket (10 base
kill EXP). The Head at the Battle16 sample Lv22 is still in the +4 bracket
(30). The median is a comparison assumption and +6 denotes an EXP taper.
Actual party levels and time to reach the higher sample are **Unknown**.
Completed battles 14 and 17 can substitute enemy types on fresh entry.
The substitution list omits 15 and 16.

### Legal party, equipment and hits

Use living, active Bowie (`SDMN`), Sarah (`PRST`) and Jaha (`WARR`, if
recruited). Each joins at Lv1. Assume they defer promotion, which becomes
available at Lv20. Lv22–23 is legal in these classes and displayed level
equals EXP effective level in every sample. Hold equipment fixed between
levels. Battle15 and Battle16 use the Bedoe loadout. Battle17 assumes a
purchase at Hassan's early counter and shows the effect of keeping the
Bedoe weapons. A party may reach the Kraken before visiting Hassan. A party
that shops in Hassan before the Hall can bring those upgrades to Battle15.
[Recruitment](../chapters/grans-opening/battle01-return-through-battle02.md) ·
[Level caps](../../contracts/party/level-up.md) ·
[Bedoe purchases](battle12-14-interest.md#two-legal-levels-and-ordinary-equipment) ·
[Growth inputs](battle05-07-interest.md#calculate-the-displayed-stats-and-hits)

| Ally | Bedoe weapon / ATT bonus | Early Hassan upgrades / ATT bonus |
| --- | --- | --- |
| Bowie | Long Sword / +12 | Steel Sword / +16 |
| Sarah | Bronze Rod / +8 | Iron Rod / +12 or Power Stick / +15 |
| Jaha | Middle Axe / +13 | Power Axe / +17 |

The early Hassan counter sells Power Stick. Battle14's conditional drop
is another way to obtain it. Bowie can equip Achilles Sword (+19) after
the Panel/tree/Sword branch. Actual purchases and equipped gear are
**Unknown**.

In pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`Map10_EntityEvent9` selects Bedoe (index 5) and `Map9_EntityEvent5`
selects early Hassan (index 6). `GetShopInventoryAddress` uses zero-based
indices, corresponding to the comments “Weapon shop 6” and “Weapon shop 7”
in `shopinventories.asm`. `itemdefs.asm` supplies records 35–36, 59–61
and 87–89. Hassan's later stock (index 7) is on the merchant moved off-map
at fresh entry before Battle18 completion.
[Hassan population and init](../../../research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md#fresh-hassan-population-init-and-conditional-control) ·
[Power Stick drop](../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md#terminal-power-stick-victory-and-retreats)

Use the [cumulative growth projection](battle-growth-baseline.md#estimate-base-stats-from-the-cumulative-curve).
At Lv14/15/22/23 the `LINEAR` numerators are 114/123/185/194 and
`EARLY` numerators are 129/138/197/206 over 256. For example, Lv14 Jaha has
`9 + floor((32 × 129 + 128) / 256) = 25` HP. Sarah has `HEAL 2` at Lv14–15
and `HEAL 3` at Lv22–23, with `DETOX 2` in both brackets.
Realized growth varies.

Each cell starts with ally **HP / equipped ATT / DEF** and Sarah's MP
where shown. For an in-range ordinary landed hit at effective 0% defender
land effect, set `d = max(ATT − DEF, 1)`. The two downward rolls yield
`max(1, d − 2 × floor(d / 8))` through `d`. For the hit count, divide
full HP by each damage endpoint and round up. Healing, status, criticals,
doubles, counters and spell damage are outside those counts.
[Integer resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Damage floor and land effect](../themes/battle-numbers.md#2-physical-damage-terrain-land-effect-and-follow-ups)
