# Battle15–17 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle15-17-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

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

## Battle15 compared with Battle14

**Inferred.** The Ancient Hall adds stronger distance-two shots and flying
melee enemies while keeping the desert spell ranks. The move from full clear
to a leader clear changes the objective. On the first-victory route, the
Wooden Panel comes from a separate chest interaction after combat.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster | **6/15 new**: 4 Gargoyles **29/38/23** and 2 Arrow Launchers **33/35/24**. **9/15 retained types**: 5 Golems **24/35/24** (+1), 2 Master Mages **28/25/18** (+1) and 2 Black Monks **30/33/18** (same). The 4 Zombies **27/32/20**, 2 Evil Clouds **22/30/18** and 2 Death Archers **27/28/19** leave. |
| Stat step | The Steel Arrow Launchers replace the Iron Arrow Death Archers at the same exact range of 2, with **+6 HP / +7 ATT / +5 DEF**. Gargoyles fly and set the new 38 ATT high. The per-stat roster maxima move **30/35/24 → 33/38/24**. |
| Magic | Two 14-MP Master Mages now carry `BLAZE 2` (up from one). Its rank-2 cast costs 6 MP, range 1–2, radius 1 and power 10. Two 19-MP Monks keep `HEAL 2` (5 MP, range 0–2, radius 0, power 15) and `BLAST 1` (2 MP, range 1, radius 0, power 6). |
| Clear | Arrow Launcher 128 has `LEADER` AI. The separate leader-presence rule sweeps remaining enemies when the defeated hook sees Bowie alive and slot 128 at HP0. Battle14 requires a full clear with Bowie alive. |
| Room and trap | The 32×24 Ancient Hall crop on Map50 uses a fixed shrine background after the 32×32 overworld desert crop on Map70. The Hall has two activation regions and a fixed movement point. A hidden Golem at the Power Water chest is offscreen with HP0 at entry and has no region spawn. The US battle menu uses the wrong coordinate-record stride, so no in-bounds Search candidate offers that chest. If the nonempty handler is reached and spawn reset succeeds, the Golem carries Power Water and the search action dispatches its attack on the opener. Receipt requires the separate qualifying kill/drop transaction. |
| Wooden Panel | First victory returns to the Hall. The north chest at (14,2) offers the Wooden Panel through exploration with inventory room. A valid Use at Ribble's tree opens the separate entrance and consumes one Panel. The Sword chest is in the Ribble-side chamber. The battle trap and the Panel have separate chest flags and interactions. |

[Desert roster and outcome](../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) ·
[Hall formation and clear](../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#formation-definitions-and-hidden-golem) ·
[US trap boundary](../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#chest-triggered-spawn-and-power-water-drop) ·
[Hall victory](../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#terminal-victory-retreat-and-normal-suspend) ·
[Panel, tree and Sword](../../../research/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md)

| Matchup | `L_ref` Lv14 | `L_grind` Lv23 |
| --- | --- | --- |
| Battle14 Death Archer → Sarah | 24/23/14 · 26 MP · 12–14 damage · 2 hits | 34/29/20 · 36 MP · 6–8 damage · 5–6 hits |
| Arrow Launcher → Sarah | 24/23/14 · 26 MP · 17–21 damage · 2 hits | 34/29/20 · 36 MP · 13–15 damage · 3 hits |
| Bowie → Arrow Launcher | 32/33/18 · 7–9 damage · 4–5 hits | 47/44/28 · 16–20 damage · 2–3 hits |

**Inferred.** The higher sample exposes the difference in ranged pressure.
The Launcher takes three landed shots to fell Sarah where the old Archer
takes five or six at the same level. Its leader instance can end the battle
through the separate sweep rule. Natural spell choices and terrain at
contact are **Unknown**.

## Battle16 compared with Battle15

**Inferred.** The river encounter concentrates pressure in one head and
ten limbs. The Head's action gate and extra turn shape when its threat can
appear. Its defeat can clear the limbs through the same leader mechanism as
the Hall.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster | **11/11 new, 0 retained**: 8 Kraken Legs **24/38/26**, 2 Kraken Arms **30/42/28** and the separate Head **35/50/29**. The limb HP/ATT/DEF maxima are **30/42/28** versus the Hall's ordinary **33/38/24**. Even the Legs match the Gargoyle's 38 ATT. |
| Physical and spell reach | Arms reach 1–2, the Head 1–3. The standard unarmed Leg getter shows 1; its AI candidate construction uses 0–1. The Hall spells disappear. The Head's `AQUA 1` is a single-target breath with 0 MP cost, range 1–3 and power 13. The unconfused attack selector gives it priority over a physical attack when both categories are available and there is no item candidate. |
| Waiting and turns | Three Legs use ordinary attacker AI. The other five Legs, two Arms and Head use `SWARM`. At full HP they wait below their assigned count of HP0 enemies. The Head threshold is five regardless of which five have HP0. A damaged actor bypasses that wait on the current check. The Head alone has two turn entries per round (initiative bases 25 and 20), each subject to the gate when normal AI is reached. |
| Clear | The separate leader-presence rule uses slot 128 (the Head). With Bowie alive, the defeated hook followed by death processing can remove surviving limbs from the count. The HP0 threshold controls AI. Victory checks for an empty enemy count after death processing. |
| River and movement | Map49 uses a 30×30 crop and a fixed river background. The introduction stages the raft and river monster. There are zero activation regions. All parts are aquatic. The ordinary aquatic profile is water-only; the Kraken attack-position reverse search uses its own cost table that can consider other terrain before final path checks. Actual routes and casting positions are **Unknown**. |

[Kraken parts and reach](../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#all-eleven-enemy-rows-and-three-complete-definitions) ·
[Waiting](../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#zero-regions-exact-defeated-count-and-swarm-waiting) ·
[Movement](../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#complete-streams-live-arm-orders-and-movement) ·
[Turn entries](../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md#head-sprite-identity-round-generation-and-control-endpoint) ·
[River introduction](../../../research/chapters/southern-travel-creed/south-parmecia-through-kraken-battle16-entry.md) ·
[Victory check](../../../research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md#outcome-selection-and-return-state)

| Matchup | `L_ref` Lv14 | `L_grind` Lv22 |
| --- | --- | --- |
| Leg → Jaha | 25/34/24 · 12–14 damage · 2–3 hits | 34/42/34 · 4 damage · 9 hits |
| Head → Jaha | 25/34/24 · 20–26 damage · 1–2 hits | 34/42/34 · 12–16 damage · 3 hits |
| Bowie → Head | 32/33/18 · 4 damage · 9 hits | 45/43/27 · 12–14 damage · 3 hits |

**Inferred.** At Lv14 a high physical roll from the Head can fell Jaha in a
single hit. At Lv22 the leg comparison falls to four damage while the Head
can still deal 12–16 per landed single. Actual Head turns, spell targets
and how a given party reaches the end check are **Unknown**.

## Battle17 compared with Battle16

**Inferred.** West of Hassan the ordinary army returns. The Head's 50 ATT
and extra turn disappear. The Soulsower has higher DEF and ATT than either
limb type. Full clear returns, with ranged, area and healing threats spread
across the roster again.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster | **14/14 new relative to Battle16, 0 retained**. Twelve placements reuse Battle15 types with unchanged stats: 4 Gargoyles **29/38/23**, 2 Golems **24/35/24**, 2 Arrow Launchers **33/35/24**, 2 Master Mages **28/25/18** and 2 Black Monks **30/33/18**. Two Soulsowers **27/43/32** join them. |
| Stat step and special attack | Ordinary roster maxima rise **30/42/28 → 33/43/32** relative to the Kraken limbs. The Soulsower has **+1 ATT / +4 DEF** and 3 less HP than an Arm, with a stun critical, and **+3 DEF** compared with the Head. |
| Magic and clear | `AQUA 1` leaves. The two Mages and two Monks restore the Hall's `BLAZE 2`, `HEAL 2` and `BLAST 1`. All fourteen count toward the clear with Bowie alive. Slot 128 is a Soulsower and there is no leader sweep. |
| Ground and entry | Map69 returns to an overworld background, sharing the source map with Battle09 but using a different 30×32 crop at (0,31) and its own terrain payload. Two activation regions are declared. Only region 0 is assigned to enemies here, gating the Golem/Soulsower pair. The base roster is for first entry. Completed fresh re-entry can substitute definitions. |

[West Road formation](../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#all-fourteen-enemy-rows-and-six-complete-bases) ·
[Regions](../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#both-regions-exact-projections-and-assigned-standby) ·
[Repeat selection](../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md#f517-and-actual-repeat-definition-selection) ·
[Outcome](../../../research/chapters/southern-travel-creed/hassan-departure-and-battle17-outcomes.md#end-conditions-and-firstrepeated-outcome-returns)

Battle17 uses the Steel Sword and Power Axe below. The Kraken Leg row holds Battle17 Jaha fixed to compare the enemies.

| Matchup | `L_ref` Lv15 | `L_grind` Lv23 |
| --- | --- | --- |
| Battle16 Leg → Jaha | 26/39/25 · 11–13 damage · 2–3 hits | 35/47/36 · 2 damage · 18 hits |
| Soulsower → Jaha | 26/39/25 · 14–18 damage · 2 hits | 35/47/36 · 7 damage · 5 hits |
| Bowie → Soulsower | 34/38/19 · 6 damage · 5 hits | 47/48/28 · 12–16 damage · 2–3 hits |

**Inferred.** Ordinary Hassan purchases make the higher DEF easier to
overcome. At Lv15/Lv23, keeping Bowie's Long Sword gives 2 / 10–12 damage
and 14 / 3 hits. The Steel Sword in the table brings those thresholds to
5 / 2–3 hits. Jaha's Middle Axe gives 3 / 9–11 damage and 9 / 3 hits.
The Power Axe raises that to 7 / 13–15 damage and lowers the thresholds
to 4 / 2–3 hits. If Bowie completes the Sword branch first and equips
Achilles Sword, he deals 7–9 / 15–19 damage and needs 3–4 / 2 hits.
Actual branch order, the Soulsowers' first targets and the composition of
any upgraded repeat are **Unknown**.
