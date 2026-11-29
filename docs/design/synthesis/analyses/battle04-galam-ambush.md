# Battle04: Same Terrain, Inverted Ambush — Archers, Fliers, and Dual Capture Outcomes

[中文](../../zh-CN/synthesis/analyses/battle04-galam-ambush.md) ·
[Per-Battle Index](battle-design-index.md) ·
[Battle03: First Flier on the Same Terrain](battle03-first-flier.md) ·
[Pre-Voyage Coverage](pre-voyage-battle-model-coverage.md)

**Player problem (Inferred):** Immediately after Hawel's house, the party fights on the **exact same
terrain payload as Battle03** (`BattleTerrain03`), but from the opposite corner: five ally
templates start packed into the **northwest (`X4–6, Y6–7`)** with **Kazin now formally joined
(`F4`)**, facing an eight-unit combined-arms Galam ambush of Soldiers, flying Bats, and **distance-2
Archers** guarded by three overlapping regions—the closest starting just **one column east (`X = 7`)**.
Although Lemon's intro dialogue orders capture alive and both first victory and defeat enter Galam
prison (`Map17`), **Battle04 is not a "forced loss"**: winning preserves all gold and EXP, defeat
halves gold before captivity, and `EGRESS` / `Angel Wing` lets the party retreat and retry without
losing gold.

## 1. Same Terrain, Flipped Geometry, and Three Outcome Paths

**Confirmed static** ([Battle04 opening/initialization/control](../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md),
[Battle03→04 admission](../chapters/grans-opening/battle03-outcome-through-battle04.md),
[Battle04→05 outcomes](../chapters/grans-opening/battle04-outcomes-through-battle05.md)):

- **Shared terrain, separate encounter:** Slot `04` (`BATTLE_AMBUSHED_BY_GALAM_SOLDIERS`), `Map66`,
  battle-local **`22×30`** at origin **`(0,0)`**, aliasing **`BattleTerrain03`**. Coordinates below
  are **battle-local** (`offset = y * 48 + x`; numerically aligned with Map66 within `X0–21, Y0–29`
  because origin is `(0,0)`). Unlike Battle03, Battle04 is **not** in `list_RandomBattles`, so
  enemies never substitute types even if `F504` is set.
- **5 ally templates & Kazin's combat debut:** Templates `0–4` occupy **`(6,6)`, `(6,7)`, `(5,6)`,
  `(5,7)`, `(4,7)`** (all satisfy `X <= 6`, `Y <= 7`, `X + Y <= 13`). Hawel's house (`Map43`) sets
  Kazin's joined flag `F4`, clears `F72`, sets `F404`, and writes `EGRESS_MAP = 43`—bringing the
  party's first offensive caster (`BLAZE 1`) into battle (subject to active capacity 12 and live
  HP). Scene actors in `bbcs_04` (including Lemon) are staged sprites, not the combat roster.
- **No leader shortcut & three distinct outcomes (`leaderPresence = 0`):** Even though Archer `128`
  uses commandset `LEADER` (14), `leaderPresence` is `0`—all **8** living enemies must be defeated
  to win; Bowie at `0 HP` forces defeat. Do **not** infer from Lemon's dialogue that losing is
  required:

| Outcome (`F504` clear) | Immediate state & gold effect | Destination & retry boundary |
| --- | --- | --- |
| **First victory** | Runs Lemon's capture scene (`abcs_battle04`), clears `F404`, sets `F504`, **keeps 100% of gold and earned combat EXP**. | `Map17 (0,0)` Right (Galam prison wake-up resets all 30 allies' HP/MP). |
| **Battle04 defeat** | Skips `abcs_battle04`, restores Bowie HP, **halves party gold** (floor division), increments defeat count, clears `F404`, sets `F504` (`j_UpgradeBattle` is a no-op). | `Map17` carrying live egress coords (e.g. `(7,5)` Down from `EGRESS_MAP=43`); prison wake-up resets HP/MP but **never restores lost gold**. |
| **`EGRESS` / `Angel Wing`** | Pays `8 MP` or consumes Wing; keeps gold; does **not** set `F504` or enter captivity. | Live egress map (e.g. `Map43 (7,5)` Down) with `F404` still armed for a clean retry. |

## 2. Combined-Arms Roster, ATT Derivation, and Overlapping Regions

**Confirmed static** (`difficulty 0`, Normal). All three enemy types reach **Normal final ATT 15**,
but through **different base-ATT and equipment derivations**—do not confuse source base ATT with
final equipped ATT:

| Enemy type | Lv / HP | Source base ATT → difficulty → weapon | Final Normal ATT (SUPER) | DEF / AGI / MOV | Movement, range & key traits |
| --- | --- | --- | --- | --- | --- |
| `GALAM_SOLDIER` (×3) | `2 / 11` | `8` → `floor(8×5/4)=10` → `+5` Short Axe | **15** (`17`) | `10 / 8 / 6` | `REGULAR`; range **`1–1`**; crit 150 (1/32); no resistance |
| `HUGE_BAT` (×3) | `0 / 11` | `12` → `floor(12×5/4)=15` → unarmed | **15** (`18`) | `8 / 8 / 6` | `FLYING`; range **`1–1`**; wind weakness; `CRITICAL_SLEEP`; masked `Herb 0` on `130`/`131` unusable by AI |
| `GALAM_ARCHER` (×2) | `3 / 15` | `7` → `floor(7×5/4)=8` → `+7` Wooden Arrow | **15** (`17`) | `10 / 10 / 5` | `ARCHER`; **strict range `2–2` only** (cannot hit adjacent distance-1 target); crit 150 (1/32); no resistance |

**Complete activation & order matrix (`8` enemies, `3` regions, `1` AI point `(17,21)`):**

- **Region 0 (`F90`):** inclusive rectangle **`X7–19, Y0–29`** (triggered by stepping even **1 tile
  east** from column `X = 6` to `X = 7`).
- **Region 1 (`F91`):** inclusive rectangle **`X0–21, Y13–29`** (triggered by stepping south to
  `Y = 13`).
- **Region 2 (`F92`):** quadrilateral `(0,20)–(0,29)–(20,29)–(20,0)`—a **slanted upper edge
  `X + Y >= 20`**, not a flat `Y >= 20` rectangle.
- On fresh entry (`X <= 6, Y <= 7, X + Y <= 13`), **zero regions trigger**.

| Slot / ID | Enemy | Start `(x,y)` | Regions (pri/sec) | Commandset & primary order | Standby behavior before activation |
| --- | --- | --- | --- | --- | --- |
| 1 / `129` | `GALAM_SOLDIER` | `(8,12)` | `15/15` | `ATTACKER1` (6) / `NONE` | Active from Round 1 |
| 2 / `130` | `HUGE_BAT` | `(7,14)` | `15/15` | `ATTACKER1` (6) / `NONE` | Active from Round 1 (`Herb 0` unusable) |
| 4 / `132` | `GALAM_SOLDIER` | `(14,10)` | `0/2` | `ATTACKER1` (6) / `NONE` | `STAY`, may wander locally near start |
| 5 / `133` | `GALAM_ARCHER` | `(13,12)` | `0/2` | `ATTACKER1` (6) / `NONE` | `STAY`, may wander locally near start |
| 7 / `135` | `HUGE_BAT` | `(15,20)` | `0/1` | `ATTACKER3` (9) / `FOLLOW_ENEMY0` (`128`) | Static `STAY` (`moveString = -1`) until triggered |
| 3 / `131` | `HUGE_BAT` | `(8,23)` | `1/15` | `ATTACKER3` (9) / `FOLLOW_TARGET0` (Bowie) | Static `STAY` (`moveString = -1`) until triggered (`Herb 0` unusable) |
| 6 / `134` | `GALAM_SOLDIER` | `(11,18)` | `2/15` | `ATTACKER1` (6) / `NONE` | `STAY`, may wander locally near start |
| 0 / `128` | `GALAM_ARCHER` | `(17,21)` | `2/15` | `LEADER` (14) / `MOVE_TO0 (17,21)` | Static `STAY` (`moveString = -1`) until triggered |

## 3. Narrow Conditional Comparisons: Why `X = 7`, `DEF 10`, and `range 2–2` Drive the Fight

**Explicit bounded assumption:** Normal (`difficulty 0`), Bowie/Sarah/Chester/Jaha/Kazin alive and
active. Because natural party levels at Battle04 are **Unknown**, use exact confirmed enemy stats
and spell/equipment definitions rather than inventing a natural roster:

1. **The `X = 7` tripwire immediately triples active enemies:** Stepping east onto `X = 7` on Turn 1
   wakes Soldier `132`, **Archer `133` (`15 HP, DEF 10, AGI 10, range 2–2`)**, and Bat `135` while
   vanguard Soldier `129` and Bat `130` are already closing from `(8,12)` and `(7,14)`. Holding west
   at **`X <= 6, Y <= 12`** keeps all three regions dormant so the five allies engage only `129` and
   `130` first.
2. **Why `DEF 10` makes Kazin's `BLAZE 1` decisive:** Against `GALAM_SOLDIER` and `GALAM_ARCHER`
   (`DEF 10`), any ally with `ATT <= 11` (such as a Level 1–3 Bowie or Sarah) deals only the floor
   of **`1` physical damage** (`max(ATT − 10, 1)`), and even a `14–16 ATT` frontliner deals only
   `4–6` on land-effect setting `0` (`3–5` on setting `1`) against a 15-HP Archer. By contrast,
   Kazin's `BLAZE 1` (`2 MP`, `range 1–2`, `radius 0`, `power 6`; [Battle06 spell def](../../../research/chapters/grans-opening/battle06-opening-and-first-control.md),
   [spell resolution](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)) bypasses
   `DEF 10` completely on fire-neutral targets (resistance setting `0`, downward spread `range =
   floor(6/8)+1 = 1` → **`6` reliable damage**, or `7` on a 1/32 spell crit) from distance 2 without
   risking a melee counterattack.
3. **Overlapping Archer + Bat reach vs. fragile casters (qualitative + bounded margin):**
   `GALAM_ARCHER` has **`AGI 10`** (score `9..11`) and `HUGE_BAT` has **`AGI 8`** (score `7..9`),
   so both routinely act before early casters. Against a low-DEF caster (e.g. Sarah at `DEF 5–6`,
   `11–12 HP`, or newly joined Kazin—exact natural Battle04 stats **Unknown**, though at `DEF 6` an
   `ATT 15` hit deals `7–9` on setting `0` or `6–8` on setting `1`), **one Archer shot from distance
   2 plus one flying Bat hit can defeat Sarah or Kazin inside a single round** before `HEAL 1` fires.
   Conversely, because `Wooden Arrow` is strictly **`range 2–2`**, an Archer cannot shoot an adjacent
   distance-1 ally without first stepping back to a legal distance-2 tile (bounded by occupancy and
   terrain).

## 4. Two Conditional Responses and Tradeoffs

1. **Inferred response — hold the northwest pocket (`X <= 6, Y <= 12`) to clear the `15/15` vanguard first, then trigger one region at a time.**
   Keep all five allies inside `X <= 6, Y <= 12` until `GALAM_SOLDIER 129` and `HUGE_BAT 130` are
   defeated—using frontliners to screen Kazin (`BLAZE 1` at distance 2) and Sarah (`HEAL 1`). Once
   the vanguard falls, choose deliberately between stepping east (`X = 7`, waking `132`/`133`/`135`
   while leaving southern Bat `131` and Region 2 dormant) or south (`Y = 13`, waking Bowie-tracking
   Bat `131` and secondary-Region-1 Bat `135` while keeping Archer `133` dormant).
   - *Tradeoff:* Compact northwest spacing leaves little room to spread out and still lets `FLYING`
     Bat `130` bypass melee blockers to threaten Sarah or Kazin; if Region 0 is triggered before
     healing up, high-AGI Archer `133` can immediately punish an exposed tile at distance 2.
2. **Inferred response — cross `X = 7` early while staying north (`Y <= 12`, `X + Y < 20`) to collapse onto Archer `133` while Region 2 (`128`/`134`) and Bat `131` stay dormant.**
   If the party has enough HP/DEF margin to absorb or quickly finish the vanguard, push east across
   `X = 7` (strictly keeping `Y <= 12` and `X + Y < 20`) to engage Soldier `132` and pin/focus
   Archer `133` with melee + Kazin's `BLAZE 1` before waking southern Bat `131` or deep Archer `128`.
   - *Tradeoff:* Activates three enemies (`132`, `133`, `135`) while `129`/`130` may still be alive;
     any caster left inside Archer `133`'s `MOV 5 + range 2` envelope and Bat reach risks a one-round
     KO. (Bat `135` follows live Archer `128` at `(17,21)`, but exact AI target switching once active
     remains **Unknown**.)

## 5. Remake Status, Evidence Boundaries, and Open Unknowns

- **Confirmed in the remake (separate from original evidence):** In the current local private
  campaign ([Battle04 and Galam prison handoff](../../../../remake/docs/application/pre-voyage-campaign.md#battle04-and-the-galam-prison-handoff),
  [capability status](../../../../remake/docs/capability-status.md#campaign-feature-trace)),
  Battle04 is playable with the five-member party including Kazin, exercising `EGRESS` back to
  `Map43`, Kazin casting `BLAZE 1` at Archer slot 5 (`15 → 9 HP`, `2 MP`), distance-2 Archer
  attacks, first victory capture to `Map17 (0,0)` keeping gold, and Bowie defeat halving gold into
  `Map17 (7,5)` Down. *(Note: the older 2026-10-22 code-inspection table inside
  `battle04-initialization-and-first-control.md` reflects an earlier pre-admission codebase state;
  `capability-status.md` and `pre-voyage-campaign.md` are the current remake owners.)*
- **Unresolved Unknowns (non-blocking for this L2 reading):** Natural party levels, HP, DEF, and MP
  arriving from Battle03/Hawel's house; exact cell-by-cell AI paths on `BattleTerrain03` (including
  how `FOLLOW_ENEMY0` Bat `135` behaves relative to dormant Archer `128` after Region 0 triggers);
  exact `CRITICAL_SLEEP` and flying-target dodge probability branches; and original hardware
  timing/save durability.

**Primary English L3 owners:**
[Battle04 opening/initialization/control](../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md) ·
[Battle03→04 admission](../chapters/grans-opening/battle03-outcome-through-battle04.md) ·
[Battle04→05 outcomes](../chapters/grans-opening/battle04-outcomes-through-battle05.md) ·
[Combat resolution](../../contracts/battle/combat-resolution.md) ·
[Spell resolution](../../contracts/battle/spell-resolution.md) ·
[Battlefield navigation](../../contracts/battle/battlefield-navigation.md)
