# Battle04: Same Terrain, Inverted Ambush — Archers, Fliers, and Dual Capture Outcomes

[中文](../../zh-CN/synthesis/analyses/battle04-galam-ambush.md) ·
[Per-Battle Index](battle-design-index.md) ·
[Battle03: First Flier on the Same Terrain](battle03-first-flier.md) ·
[Pre-Voyage Coverage](pre-voyage-battle-model-coverage.md)

**Player problem (Inferred):** Leaving Hawel's house, the party fights on the **exact same terrain
as Battle03**, but from the opposite end: five allies start boxed into the **northwest corner
(`X4–6, Y6–7`)** with **Kazin now formally in the party**, facing an eight-enemy combined-arms Galam
ambush of armored Soldiers, flying Bats, and **strict distance-2 Archers**. Three overlapping
trigger zones surround the pocket—the closest begins **just one column east (`X = 7`)**. Although
Lemon's opening dialogue orders the party taken alive and both victory and defeat lead into Galam
prison, **Battle04 is not a forced loss**: winning keeps all gold and EXP, losing halves gold before
captivity, and retreating with `EGRESS` or an `Angel Wing` preserves gold and lets you retry.

## 1. Flipped Battlefield, Roster, and Three Outcome Paths

**Confirmed:** from the original encounter setup and outcome rules
([Battle04 opening/initialization/control](../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md),
[Battle03→04 admission](../chapters/grans-opening/battle03-outcome-through-battle04.md),
[Battle04→05 outcomes](../chapters/grans-opening/battle04-outcomes-through-battle05.md)):

- **Inverted start on shared terrain:** The fight reuses Battle03's `22×30` overworld road terrain,
  placing up to **5 allies** in the northwest (`X4–6, Y6–7`)—all starting west of `X = 7`, north of
  `Y = 13`, and outside the southeast diagonal `X + Y >= 20`, so **no trigger zone fires on Turn 1**.
  Unlike Battle03, this ambush never upgrades enemy types on repeats.
- **Kazin's combat debut:** After Hawel's house, Kazin formally joins the party and enters battle
  bringing the group's first offensive spell (`BLAZE 1`). Lemon and the extra guards seen in the
  opening cutscene are staged narrative sprites, not enemy combatants.
- **All-enemies clear and three distinct outcomes:** Even though the deeper Archer occupies the
  leader AI role, there is **no leader-kill shortcut**—all **8** enemies must be defeated to win,
  and Bowie at `0 HP` ends the fight in defeat. Do not mistake the capture story beat for a forced
  loss:

| Outcome | Immediate reward / penalty | Where the party goes next |
| --- | --- | --- |
| **First victory** | Plays Lemon's capture scene and **keeps 100% of gold and earned combat EXP**. | Galam prison (wake-up restores full HP/MP for the whole roster). |
| **Defeat** | Skips the victory capture scene, **halves party gold** (rounded down), and records a defeat. | Still enters Galam prison and restores HP/MP, but **never refunds the lost half of gold**. |
| **`EGRESS` / `Angel Wing`** | Costs `8 MP` or consumes one Wing; keeps all gold and leaves the ambush uncleared. | Returns to Hawel's house (or the live retreat point) so you can heal, restock, and retry. |

## 2. Combined-Arms Enemies and Overlapping Trigger Zones

**Confirmed** on Normal difficulty: all three enemy types hit at **final Normal `ATT 15`**, even
though Soldiers and Archers rely on equipped weapons while Bats rely on higher innate attack:

| Role | Count | HP | Normal ATT | DEF / AGI / MOV | Attack range & key traits |
| --- | ---: | ---: | ---: | --- | --- |
| **Galam Soldier** (melee frontline) | 3 | 11 | **15** | `10 / 8 / 6` | Ground melee (`1–1`, Short Axe); high early `DEF 10` |
| **Huge Bat** (flying flanker) | 3 | 11 | **15** | `8 / 8 / 6` | Flying melee (`1–1`); wind weakness; critical can inflict Sleep; held Herbs cannot be used to heal |
| **Galam Archer** (ranged threat) | 2 | **15** | **15** | `10 / 10 / 5` | **Strict range `2–2` only** (cannot hit an adjacent distance-1 target); fastest unit on the map (`AGI 10`) |

The eight enemies divide cleanly across four activation groups:

| Activation group | Trigger boundary | Units & starting positions | Standby behavior before trigger |
| --- | --- | --- | --- |
| **Immediate vanguard** | Active from Round 1 | 1 Soldier `(8,12)` + 1 Bat `(7,14)` | Advance immediately toward the northwest pocket. |
| **Eastern group** | Step east onto **`X >= 7`** (also wakes if **`X + Y >= 20`** or, for the Bat, **`Y >= 13`**) | 1 Soldier `(14,10)` + **Forward Archer `(13,12)`** + 1 Bat `(15,20)` (escorts the deeper Archer) | Soldier and Forward Archer may shift locally near start; Bat stays fixed until triggered. |
| **Southern flanker** | Step south onto **`Y >= 13`** | 1 Bat `(8,23)` (targets Bowie) | Stays fixed until triggered (stepping south to `Y = 13` also wakes the eastern Bat at `(15,20)`). |
| **Deeper southeast group** | Cross the **slanted line `X + Y >= 20`** | 1 Soldier `(11,18)` + **Deeper Archer `(17,21)`** | Soldier may shift locally; Deeper Archer stays fixed until triggered. |

## 3. Decision-Changing Comparisons: `X = 7`, `DEF 10`, and Strict Range 2

**Bounded assumption:** Normal difficulty, Bowie/Sarah/Chester/Jaha/Kazin alive. Because natural
party stats arriving from Battle03 are **Unknown**, the comparisons below use only confirmed enemy
stats and committed combat/spell rules rather than inventing a natural roster:

1. **Crossing `X = 7` more than doubles active enemies (from 2 to 5):** Stepping even one tile east
   onto `X = 7` before clearing the vanguard wakes the eastern Soldier, the **Forward Archer (`15
   HP, DEF 10, AGI 10, range 2–2`)**, and the eastern Bat while the initial Soldier `(8,12)` and Bat
   `(7,14)` are still closing. Staying inside **`X <= 6, Y <= 12`** keeps all three trigger zones
   closed so five allies fight only two enemies first.
2. **Why `DEF 10` makes Kazin's `BLAZE 1` decisive:** Against Soldiers and Archers (`DEF 10`), any
   ally with `ATT <= 11` deals only the floor of **`1` physical damage** (`max(ATT − 10, 1)`), and
   even a `14–16 ATT` frontliner deals only **`4–6`** on `0%` land effect (`3–5` on `10%`) against a
   15-HP Archer. Kazin's `BLAZE 1` (`2 MP`, range `1–2`, single target, power `6`;
   [spell resolution](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)) ignores
   `DEF 10` completely—dealing a reliable **`6` damage** (`7` on a 1/32 spell crit) on fire-neutral
   targets from distance 2 without taking a melee counterattack.
3. **Overlapping Archer + Bat reach vs. low-DEF casters:** With `AGI 10` (score `9..11`) and `AGI 8`
   (score `7..9`), both Archers and Bats regularly act before early casters. Against a `DEF 6`
   backliner (natural Battle04 caster stats remain **Unknown**, though at `DEF 6` an `ATT 15` hit
   deals **`7–9`** on `0%` land effect or **`6–8`** on `10%`), **one Archer shot plus one flying Bat
   hit inside the same round can knock out Sarah or Kazin** before `HEAL 1` fires. Conversely,
   because Archers can attack **only at exact distance 2**, placing a melee ally directly adjacent
   forces an Archer to reposition to a legal distance-2 tile before firing (subject to blocking and
   terrain).

## 4. Two Conditional Responses and Tradeoffs

1. **Inferred response — hold the northwest pocket (`X <= 6, Y <= 12`) to clear the initial pair first, then open one flank deliberately.**
   Keep all five allies inside `X <= 6, Y <= 12` until the vanguard Soldier and Bat are down, with
   frontliners screening Kazin (`BLAZE 1` at distance 2) and Sarah (`HEAL 1`). Once the vanguard is
   gone, choose which wave to pull next: stepping east to `X = 7` (staying at `Y <= 12`, `X + Y < 20`)
   wakes the eastern Soldier, Forward Archer, and eastern Bat while keeping the southern Bat and
   deeper southeast group closed; stepping south to `Y = 13` (staying at `X <= 6`) wakes only the
   two Bats while keeping both Archers dormant.
   - *Tradeoff:* The northwest pocket is cramped, and the flying vanguard Bat can still bypass melee
     blockers to hit Sarah or Kazin; pulling the eastern group before topping off HP exposes weak
     allies to high-AGI Archer shots at distance 2.
2. **Inferred response — cross `X = 7` early inside the northern strip (`Y <= 12`, `X + Y < 20`) to pull the eastern wave early, while respecting the `X + Y >= 20` geometry around Forward Archer `(13,12)`.**
   If the party has enough HP/DEF margin to handle the vanguard quickly, stepping onto `X >= 7`
   while staying strictly inside `Y <= 12` and `X + Y < 20` wakes the eastern Soldier, Forward
   Archer, and eastern Bat without waking the southern Bat or the deeper southeast pair (`(11,18)`
   and `(17,21)`). **Crucial geometric condition:** because Forward Archer starts at `(13,12)`
   (`X + Y = 25`), every cell inside `X + Y < 20` is at least **6 Manhattan tiles away**—outside
   both melee reach (`1`) and `BLAZE 1` reach (`1–2`). The party can therefore pin or focus that
   Archer without opening the deeper southeast region **only if the Archer first advances westward or
   northward into reachable range outside `X + Y >= 20`** (and whether or when its AI path moves it
   there remains **Unknown**). Pushing directly to `(13,12)` itself crosses `X + Y >= 20` and
   deliberately opens the deeper Soldier and second Archer as well.
   - *Tradeoff:* Active enemies immediately jump from 2 to 5 while the vanguard may still be alive;
     any caster left inside overlapping Archer (`MOV 5` + range 2) and Bat reach risks a one-round
     knockout, and committing past `X + Y >= 20` to chase the Archer pulls the final two enemies
     before the center is clear.

## 5. Remake Status, Evidence Boundaries, and Open Unknowns

- **Confirmed in the remake (separate from original evidence):** In the current local private
  campaign ([Battle04 and Galam prison handoff](../../../../remake/docs/application/pre-voyage-campaign.md#battle04-and-the-galam-prison-handoff),
  [capability status](../../../../remake/docs/capability-status.md#campaign-feature-trace)),
  Battle04 is playable with the five-member party including Kazin, exercising `EGRESS` back to
  Hawel's house, Kazin casting `BLAZE 1` at distance 2 against an Archer (`15 → 9 HP`, `2 MP`),
  distance-2 Archer fire, first victory entering Galam prison with gold preserved, and Bowie defeat
  halving gold on the way into prison. *(The older 2026-10-22 code-status table inside
  `battle04-initialization-and-first-control.md` reflects a pre-admission snapshot; use
  `capability-status.md` and `pre-voyage-campaign.md` for current remake status.)*
- **Evidence boundary & open Unknowns:** Natural party levels, HP, DEF, and MP arriving from
  Battle03/Hawel's house; exact cell-by-cell AI movement paths on this terrain (including whether
  Forward Archer moves inside `X + Y < 20` after activation and how the eastern Bat moves while its
  deeper Archer escort target is still dormant); exact Bat Sleep-critical and flying-dodge odds;
  and original hardware timing/save durability remain **Unknown**.

**English L3 owners:**
[Battle04 opening/initialization/control](../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md) ·
[Battle03→04 admission](../chapters/grans-opening/battle03-outcome-through-battle04.md) ·
[Battle04→05 outcomes](../chapters/grans-opening/battle04-outcomes-through-battle05.md) ·
[Combat resolution](../../contracts/battle/combat-resolution.md) ·
[Spell resolution](../../contracts/battle/spell-resolution.md) ·
[Battlefield navigation](../../contracts/battle/battlefield-navigation.md)
