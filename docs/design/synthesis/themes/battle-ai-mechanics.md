# L2 · Battle AI Mechanism Dissection

This page dissects how enemy (and AI-controlled ally) turns are decided in the USA release of *Shining Force II*, from round-start region checks through activation, standby, commandset dispatch, scoring, RNG selection, movement carving, and exit cleanup. Every mechanical rule below is grounded in the pinned 68000 disassembly (`SF2DISASM` commit `c834c652b6862bc5679fd7f69a38a7093206efc6`) and tracked H2/H3 fixtures. For player turn order, action submission, and real combat damage formulas, pair this page with [Tactical Battle Loop](tactical-battle-loop.md) and [Battle Numbers](battle-numbers.md).

## 1. Execution Pipeline Overview

**Confirmed** across the complete 26-file, 5,991-line `code/gameflow/battle/ai` subtree: an AI turn does not run multi-turn lookahead or squad planning. Instead, round preparation and `StartAiControl` pass the active combatant through an ordered chain of gates and stop as soon as one path claims the turn.

```mermaid
flowchart TD
    R["Round Start: ActivateEnemies and TriggerRegionsAndActivateEnemies"] --> S["StartAiControl Entry"]
    S --> SW{"Commandset 15 SWARM at Full HP in Battles 16/20/22?"}
    SW -->|"Defeated Count Below Threshold"| SWW["Force Stay and Terminate Move String"]
    SW -->|"Ready or Non-SWARM"| REG{"Has Trigger Region and Not Activated?"}
    REG -->|"Inactive"| STB["Run Standby Patrol RNG(8) -> Force Action Stay"]
    REG -->|"Active or No Regions (15/15)"| SP{"Special Attacker? (Prism Flower 93, Zeon Guard 38, Burst Rock 32)"}
    SP -->|"Line Enemy 93 / 38"| LA["Ally-Only Ray Check -> Action 6 Laser or Stay"]
    SP -->|"Burst Rock 32"| BR["All-Combatant B_ROCK Check -> Thinking RNG(6)=4 Explode else Move1+Stay"]
    SP -->|"Ordinary Enemy"| ORD["Promote Secondary Order if Primary Follow Target Dead"]
    ORD --> PREP["Preparatory Pathfinding Mode: Temporary Terrain Carving (Bits 6-7)"]
    PREP --> CMD["Commandset Loop: ExecuteAiCommand (Stop on First Success)"]
    CMD -->|"Attack / Heal / Support"| ACT["Action Getters, Scorer, 4x4 Priority Script, Dual RNG & Tie-Break"]
    CMD -->|"Move / MoveOrder"| MOV["Build Move String (Regular, Block-Non-Movable, or Block-and-Carve)"]
    SWW --> CLN["Exit Cleanup: Always Clear Temporary Terrain Bits 6-7"]
    STB --> CLN
    LA --> CLN
    BR --> CLN
    ACT --> CLN
    MOV --> CLN
```

Functionally, the pipeline separates into two distinct layers:

1. **Activation, staging, and formation layer (before commandset dispatch):** trigger polygons, hidden/respawn waves, standby patrols, kill-count `SWARM` waits, special-attacker interceptions, move-order promotion, and preparatory temporary terrain carving. This layer governs *when* an enemy enters combat and *where* it is allowed to roam.
2. **Action-selection layer (inside commandsets):** 16 commandset sequences, spell/item filters, lightweight potential-damage estimates, the 4×4 difficulty-by-activation priority script matrix, healing/support gates, dual-stream RNG selection, and target tie-breaking. This layer governs *which single command and target* an awake enemy picks on the current turn.

## 2. Activation, Staging, and Formation Rules

**Confirmed** across all 45 USA battle spritesets (`BattleSpriteset00` through `BattleSpriteset44`): the campaign declares **500** ally placement templates, **627** enemy placements, **133** AI trigger regions, and **37** AI points. The campaign-wide census below summarizes how encounter staging and movement orders are distributed across all 45 encounters:

| Campaign-wide staging metric (45 battles / 627 enemies) | Count | Share / Scope | Exact distribution across spritesets |
| --- | ---: | --- | --- |
| Battles declaring at least one AI trigger polygon | 40 / 45 | 88.9% | Only Battles 02, 16, 20, 22, and 39 declare zero regions |
| Battles using either AI trigger polygons or `SWARM` kill thresholds | 43 / 45 | 95.6% | Battles 16, 20, and 22 are the exact three `SWARM` battles; only Battles 02 and 39 use neither |
| Enemies gated by at least one AI trigger region | 301 / 627 | 48.0% | 223 primary-region-only + 78 dual primary-and-secondary regions |
| Enemies gated by `SWARM` commandset 15 (all on `15/15` regions) | 20 / 627 | 3.2% | 8 in Battle 16, 3 in Battle 20, 9 in Battle 22 |
| Combined staged enemies (region-gated or `SWARM`-gated) | 321 / 627 | 51.2% | Held back from full turn-1 engagement until triggered or damaged |
| Enemies starting immediately active without region or `SWARM` gate | 306 / 627 | 48.8% | `326` enemies have `15/15` regions; subtracting the 20 `SWARM` actors leaves 306 immediate starters |
| Enemies assigned an explicit primary move order | 312 / 627 | 49.8% | 191 `FOLLOW_ENEMY` (including three slot-16 `144\|0` entries), 79 `FOLLOW_TARGET` (76 Bowie, 3 Sarah), and 42 `MOVE_TO` AI points |
| Enemies carrying a secondary backup move order | 28 / 627 | 4.5% | Promoted if a primary follow target dies (21 `FOLLOW_ENEMY`, 6 `FOLLOW_TARGET`, 1 `MOVE_TO`) |
| Battles declaring at least one AI point | 34 / 45 | 75.6% | 37 total anchor coordinates (`0–2` per battle; Battles 00, 29, and 43 declare 2 points) |
| Non-starting spawn entries (`HIDDEN` / `RESPAWN \| HIDDEN`) | 34 / 627 | 5.4% | 25 `HIDDEN` ambush spawns (Battles 15, 30, 35, 38, 42, 44) + 9 mode-3 `RESPAWN \| HIDDEN` enemies (Battle 44 only) |

By region count, the densest battle is **Battle 44 (Fairy Woods timed trial)** with **14 AI regions**, **5** `HIDDEN` spawns, and the game's sole **9** mode-3 hidden-respawn slots, followed by **Battle 34 (Cameela, 6 regions)** and **Battles 18 (Taros) and 41 (Outside Ancient Tower)** at **5 regions** each.

### 2.1 AI Trigger Polygons (with Battle 01 Example)

**Confirmed** in `battleloop/triggerregions.asm`: each AI region is a 12-byte definition encoding either **Type 3** (a triangle) or **Type 4** (a quadrilateral split into two triangles sharing diagonal vertex 2–4). At the start of each round, `ActivateEnemies` invokes `TriggerRegionsAndActivateEnemies`, which tests every placed, living ally against each defined polygon via `AreAnyAlliesInTriangle`. Boundary edges count as inside. Once triggered, a region sets a persistent battle flag (`F90`–`F105`, cleared on fresh battle entry) and activates every enemy linked to that region index.

**Battle 01 (Ancient Tower)** illustrates how overlapping convex polygons partition identical units. All six enemies are Gizmos with identical stats (5 HP, 7 ATT, 5 DEF, 5 AGI, 5 MOV, hovering), yet three overlapping quadrilaterals separate them into distinct wake-up groups:

| Battle 01 AI Region | Polygon vertices `(x, y)` | Linked enemies | Activation effect when crossed |
| --- | --- | --- | --- |
| Region 0 (West wedge) | `(0,0) → (0,19) → (15,7) → (15,0)` | Enemy 5 (`ATTACKER2` at `(6,5)`) | Entering only the west flank activates 1 Gizmo |
| Region 1 (East wedge) | `(0,0) → (0,7) → (15,19) → (15,0)` | Enemies 3–4 (`ATTACKER1` at `(8,3)`, `ATTACKER2` at `(9,5)`) | Entering only the east flank activates 2 Gizmos |
| Region 2 (North cutoff) | `(0,0) → (0,12) → (15,12) → (15,0)` | Enemies 0–2 (three `ATTACKER1` Gizmos at `(7,3)`, `(9,4)`, `(6,4)`) | Crossing row `y <= 12` wakes the back trio; standing at `(8,12)` triggers all 3 regions simultaneously |

**Confirmed** in controlled runtime tests: Bowie, Sarah, and Chester starting at `(8,18)`, `(9,18)`, and `(7,18)` sit outside all three regions (`regionFlags: [false, false, false]`). Placing Bowie at `(8,12)` touches Region 2's southern edge while inside Regions 0 and 1, flipping all three region flags to `true` and setting the primary activation bit on all six Gizmos (`sf2-battle01-region-activation-v1`, `tests/fixtures/h3/battle01-region-activation-v1.json`). A companion controlled test confirms that triggering a combatant's secondary region sets both primary and secondary activation bits (`bitfield 8291`, `sf2-battle01-secondary-activation-v1`, `tests/fixtures/h3/battle01-secondary-activation-v1.json`). Natural multi-turn Battle 01 routes remain **Unknown**; see [Battle01, Taros and Chessboard](../analyses/battle-design-analysis-pilot.md#battle01-commit-the-small-force-together).

### 2.2 Standby Patrol Before Activation

**Confirmed** statically: when a combatant has a configured trigger region (`!= 15`) and is not yet activated, `StartAiControl` runs `DetermineAiStandbyMovement` before forcing the turn action to `STAY`. First, the thinking RNG draws `RNG(8)`: rolls `2`, `4`, and `6` stay put immediately, while `0, 1, 3, 5, 7` consult `ValidateAiStandbyEligibility`.

Its 16-state eligibility table evaluates four booleans—primary order present, secondary order present, primary trigger configured, and secondary trigger configured—producing **11 Stay**, **4 regular-move**, and **1 move-order** outcomes. On a regular-move outcome, the combatant reads a packed per-unit memory byte (low nibble = move count `3` or `4`, initialized via `RNG(2)`; high nibble = previous relative-position index, excluded from the next draw so the unit does not repeat the same tile) and steps around its starting coordinates along either the 3-point triangle `(0,-1), (-1,1), (1,1)` or the 4-point cardinal ring. Because the action field stays `STAY` while the move string is retained, the unit paces without attacking or chasing.

Cross-checking all 627 retail enemy records against the 16-state table shows: **125 of the 301 region-gated enemies (41.5%)** have no move orders and can pace during standby (`103` primary-region-only + `22` dual-region), while **176** carry a primary order and remain stationary until activated. Exactly **0 of 627** retail enemies match the single `(primaryOrder=true, secondaryOrder=false, primaryTrigger=false, secondaryTrigger=true)` state that reaches the defective `move-order` standby branch. Natural runtime pacing frequencies remain **Unknown**.

### 2.3 Kill-Count Swarm Gates (Battles 16, 20, and 22)

**Confirmed** statically: in the three zero-region encounters using **Commandset 15 (`SWARM`)**, `StartAiControl` checks the swarm wait gate **before** trigger regions. A `SWARM` enemy waits (forced `STAY` with terminated move string) **only when** it is at full HP (`currentHP == maxHP`), the battle ID is `16`, `20`, or `22`, and its slot's threshold byte is nonzero and greater than `CountDefeatedEnemies`:

| Battle | `SWARM` actors / total enemies | Complete slot-indexed threshold table (`slots 0..N-1`) | Counted slots (`CountDefeatedEnemies`) | Uncounted slots due to ally-length bug |
| --- | ---: | --- | --- | --- |
| `16` Kraken | 8 / 11 | `5, 4, 2, 2, 3, 0, 0, 4, 1, 3, 0` (Head at slot 0 = `5`) | `128..138` (11 tests, covers all 11 enemies) | None (`allies = 12 → 11` iterations covers all 11 enemies) |
| `20` Harpies' Pond | 3 / 12 | `3, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 1` (Harpies 128/134/139) | `128..138` (11 tests) | Enemy `139` (Harpy, itself threshold `1`) is omitted |
| `22` Chessboard | 9 / 16 | `0, 0, 0, 6, 1, 3, 0, 1, 3, 6, 6, 1, 0, 3, 3, 0` (thresholds `1 / 3 / 6`) | `128..138` (11 tests) | Enemies `139..143` (five Pawns, including two active set-7 Pawns) never increment the count |

Because the gate tests `currentHP == maxHP`, damaging a waiting `SWARM` unit immediately bypasses the wait on its next turn, and healing it back to full HP can re-enable waiting while the defeat count stays below threshold (**Confirmed** statically; natural multi-turn re-waiting remains **Unknown**). See [Battle22 SWARM rules](../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md#zero-regions-swarm-count-and-re-waiting).

### 2.4 Move Orders and Temporary Terrain Carving

**Confirmed** statically: each enemy record stores a primary order (`NONE = 0xFF`, `MOVE_TO = 0x40 | pointIndex`, `FOLLOW_ENEMY = 0x80 | enemySlot`, or `FOLLOW_TARGET = 0x00 | allyId`) and an optional secondary order. Before pathfinding setup, `StartAiControl` promotes the secondary order (and clears secondary to `NONE`) if a primary follow target is dead.

To constrain movement around anchors or escorted allies without changing permanent map geometry, `StartAiControl` and `aiCommand_MoveOrder` temporarily set **bits 6 and 7** on selected cells of the 48×48 terrain grid (leaving permanent `0xFF` walls intact) and **unconditionally clear bits 6 and 7 on every exit** (`@Done`):

- **`regular` (mode 0):** standard movement costs with no temporary blocks.
- **`block-non-movable` (mode 1 — `HEALER3/4`, `ATTACKER3`, `SUPPORT`):** builds a movement grid from the primary move-order destination and marks unreachable tiles with bits 6–7, paired with quadrant marking (three of four directional rectangles marked, leaving the destination-facing corridor open; bit 0 = destination left, bit 1 = destination below, opposite to upstream comments). Obstruction helpers inspect only the primary order and ignore a secondary-only order.
- **`block-and-carve` (mode 2 — `HEALER5/6`, `CRITICAL`, `LEADER`):** blocks *all* non-permanent terrain on the map, then clears only **Manhattan rings 0–2** around the move-order anchor (`1 + 4 + 8 = 13` tiles)—or **rings 0–4** (`13 + 12 + 16 = 41` tiles) when the unit has a recorded last target (tethered pursuit).

## 3. Commandsets, Scoring, Difficulty, and Action Resolution

After passing `SWARM`, activation/standby, special-attacker checks, secondary-order promotion, and preparatory terrain carving, `StartAiControl` iterates through the unit's **commandset**—an ordered list of command IDs dispatched by `ExecuteAiCommand`—and stops at the **first command returning success**.

### 3.1 The 16 AI Commandsets and Campaign Usage

**Confirmed** from `data/battles/global/aicommandsets.asm` and the 45-battle spriteset census: the engine defines 16 commandset pointers (plus an 18-entry pathfinding-mode table), and AI-controlled allies always use commandset `6` (`ATTACKER1`). Across all **627** placed enemies, **6 defined commandsets are unused (`0 / 627`)**, while `ATTACKER1/2/3` (`442`, 70.5%) plus `SENTRY` (`59`, 9.4%) account for **501 / 627 (79.9%)**:

| ID | Enum name | Ordered command sequence (stop on first success) | Preparatory pathfinding mode | Placed enemies (627 total) | Share |
| ---: | --- | --- | --- | ---: | ---: |
| `0` | `HEALER1` | `HEAL1 → SUPPORT → ATTACK1 → MOVE1 → STAY` | Regular | 16 | 2.6% |
| `1` | `HEALER2` | `MOVE_ORDER1 → HEAL1 → SUPPORT → ATTACK1 → MOVE2 → STAY` | Regular | 0 | 0.0% |
| `2` | `HEALER3` | `HEAL2 → MOVE_ORDER4 → SUPPORT → ATTACK3 → MOVE2 → STAY` | Block-non-movable | 37 | 5.9% |
| `3` | `HEALER4` | `HEAL2 → MOVE_ORDER4 → SUPPORT → ATTACK3 → MOVE1 → STAY` | Block-non-movable | 7 | 1.1% |
| `4` | `HEALER5` | `HEAL3 → MOVE_ORDER5 → SUPPORT → ATTACK2 → MOVE3 → STAY` | Block-and-carve | 11 | 1.8% |
| `5` | `HEALER6` | `HEAL3 → MOVE_ORDER5 → SUPPORT → ATTACK2 → MOVE3 → STAY` | Block-and-carve | 0 | 0.0% |
| `6` | `ATTACKER1` | `ATTACK1 → HEAL1 → SUPPORT → MOVE1 → STAY` | Regular | 250 | 39.9% |
| `7` | `ATTACKER2` | `MOVE_ORDER1 → ATTACK1 → HEAL1 → SUPPORT → MOVE1 → STAY` | Regular | 58 | 9.3% |
| `8` | `SENTRY` | `ATTACK1 → HEAL1 → SUPPORT → STAY` | Regular | 59 | 9.4% |
| `9` | `ATTACKER3` | `MOVE_ORDER3 → ATTACK3 → HEAL2 → SUPPORT → MOVE_ORDER4 → MOVE2 → STAY` | Block-non-movable | 134 | 21.4% |
| `10` | `INACTIVE1` | `STAY` | Regular | 0 | 0.0% |
| `11` | `INACTIVE2` | `STAY` (shares `AiCommandset10`) | Regular | 0 | 0.0% |
| `12` | `SUPPORT` | `MOVE_ORDER4 → SUPPORT → ATTACK3 → HEAL2 → MOVE1 → MOVE2 → STAY` | Block-non-movable | 0 | 0.0% |
| `13` | `CRITICAL` | `MOVE_ORDER5 → ATTACK2 → HEAL3 → SUPPORT → MOVE_ORDER2 → MOVE3 → STAY` | Block-and-carve | 0 | 0.0% |
| `14` | `LEADER` | `MOVE_ORDER5 → ATTACK2 → HEAL3 → SUPPORT → MOVE_ORDER2 → MOVE3 → STAY` (shares `AiCommandset13`) | Block-and-carve | 35 | 5.6% |
| `15` | `SWARM` | `MOVE_ORDER1 → ATTACK3 → HEAL2 → SUPPORT → MOVE_ORDER2 → MOVE2 → STAY` | Regular | 20 | 3.2% |

Two structural mechanics govern how these sequences behave in practice:
- `SENTRY` (`8`, 59 placements) produces stationary behavior simply by **omitting any `MOVE` command** (`ATTACK1 → HEAL1 → SUPPORT → STAY`).
- `ATTACKER2/3`, `LEADER`, and `SWARM` invoke a `MOVE_ORDER` command **before** standalone `ATTACK`, and `aiCommand_MoveOrder` tests attack opportunities before generating a movement-only string (`STAY` + move string). `ExecuteAiCommand` dispatches command values `0–7`, `10–14`, and `16–19`; reserved values `8, 9, 15` and unknown values return without selecting an action.

### 3.2 Potential-Damage Scoring vs. Real Combat Formulas

**Confirmed** statically: AI target evaluation does not call the battle-scene combat engine. Instead, it computes fast deterministic potential-damage estimates for every reachable target or AOE center:

| Attack family | AI static estimate | Difference from real combat resolution |
| --- | --- | --- |
| Physical attack | `floor(max(currentATT - currentDEF, 1) × landMult / 256)`, where `landMult` is `256` (land 0), `230` (land 1), or `205` (land 2+) | Enforces minimum 1 *before* terrain scaling, so `1 × 230 >> 8 = 0` and `1 × 205 >> 8 = 0` (predicts **0** damage even though real resolution clamps to 1); omits variance, dodge, critical, double, and counter |
| Spell / item spell | Definition spell power adjusted only by resistance: minor `-floor(power/4)`, major `floor(power/2)`, weakness `+floor(power/4)` | Omits real spell damage spread and status procs; for AOE spells, each affected target's priority score is summed |

Both paths clamp predicted remaining HP at `0` (`r = max(0, currentHP - estimate)`), which feeds directly into the priority script table below.

### 3.3 The 4×4 Difficulty and Activation Script Matrix

**Confirmed** statically in `code/gameflow/battle/getdifficulty.asm`, `ai/command/attack/prioritizetargets.asm`, and `battleloop/initializecombatants.asm`: `GetDifficulty` reads `F78 + 2 × F79` (`0..3`, corresponding to `NORMAL`, `HARD`, `SUPER`, `OUCH`). That value selects both a row in the 16-pointer table `pt_TargetPriorityScripts` (`difficulty × 4 + activationColumn`) and the enemy base ATT scaling path in `AdjustEnemyBaseAttForDifficulty`.

Across all 627 placed enemies, the activation column (`PRIORITYMOD_0`–`3` in `enemydefs.asm`) is heavily concentrated in **Column 2**:
- **Column 0:** `5 / 627` (**0.8%**) — 2 enemy definitions (`DARK_SMOKE`, `WILLARD`).
- **Column 1:** `28 / 627` (**4.5%**) — 11 enemy definitions (including `KING`, `KRAKEN_HEAD`).
- **Column 2:** **`539 / 627` (`86.0%`)** — 79 of the 103 enemy definitions, **plus all AI-controlled allies** (allies force Column 2).
- **Column 3:** `55 / 627` (**8.8%**) — 11 enemy definitions (primarily healers/bishops).

| USA Difficulty (`F78 + 2×F79`) | Col 0 (0.8%) | Col 1 (4.5%) | Col 2 (86.0% + allies) | Col 3 (8.8%) | Enemy base ATT before gear (`Q(a) = floor(5a/4)`) | Mechanical shift across the roster |
| --- | :---: | :---: | :---: | :---: | --- | --- |
| `0` Normal | Script 1 | Script 2 | **Script 3** | Script 4 | `Q(a)` (single pass) | **86.0% of enemies** draw `RNG(3)` per target: 1/3 lethality scoring, 2/3 `max(19 - 2×moveCost, 1)` |
| `1` Hard | Script 1 | Script 2 | **Script 1** | Script 4 | `Q(a)` (single pass) | Switches **86.0% of enemies** from Script 3 to deterministic lethal (`+15`) + repeat-target (`+2`) with identical base ATT |
| `2` Super | **Script 2** | **Script 2** | **Script 2** | **Script 2** | **`Q(Q(a))` (double pass)** | Switches all 4 columns to full wounded focus-fire (`Script 2`) and applies `5/4` base ATT twice (~1.56× before gear) |
| `3` Ouch | **Script 2** | **Script 2** | **Script 2** | **Script 2** | **`Q(a)` (single pass)** | Identical all-Script-2 targeting matrix as `Super`, but only one `5/4` base ATT pass (lower raw base ATT than `Super`) |

With `L = 1 + 15 × [r == 0]` and `P = 2 × [target == AI_LAST_TARGET]`, the four scripts score each candidate as:
- **Script 1:** `L + P` (+ optional non-confused ally class adjustment `0..4`).
- **Script 2:** `L + P + [3r <= currentHP] + [5r <= maxHP]` (+ ally class adjustment). Both threshold comparisons include equality (`<=`) despite source comments saying "less than".
- **Script 3:** draws `RNG(3)` per target; `0` scores `L`, while `1` or `2` scores `max(19 - 2 × movementCost, 1)` with no repeat-target bonus and no class adjustment.
- **Script 4:** `L + [5r <= maxHP]`, ignoring repeat-target memory and class adjustment.

**Confirmed** root cause of the `Super` vs. `Ouch` ATT inversion: `AdjustEnemyBaseAttForDifficulty` executes `cmpi.w #DIFFICULTY_SUPER,d1` followed immediately by **two consecutive equal branches (`beq.s @Continue`, `beq.w @Done`)**. Because the second `beq` re-tests the same Z flag that just failed, `@Done` is unreachable and `@Continue` applies `floor(5a/4)` on **all four difficulties**. A second `cmpi.w #DIFFICULTY_SUPER,d1` then repeats `floor(5a/4)` **only when `difficulty == 2` (`Super`)**. Relative difficulty feel across full natural play remains **Unknown**.

### 3.4 Healing, Support, and Special-Attacker Rules

**Confirmed** statically: non-attack commands and boss/gimmick enemies use explicit entry gates rather than general attack scoring:

- **Healing (`aiCommand_Heal`):** confused casters exit immediately. First, it checks **Healing Rain** (`ITEM 8`), bypassing the normal AI-use flag—but only when enemy slot 0 (`COMBATANT_ENEMIES_START`) is at or below half HP (`2 × HP <= maxHP`). Across all 103 enemy definitions, `BLUE_SHAMAN_0` (enemy 102) is the **sole** definition carrying Healing Rain, placed in Battle 43 (slot 15, also carrying a placement Healing Rain alongside Zeon at slot 0) and Battle 44 (slot 1, alongside `BUBBLING_OOZE` at slot 0). Otherwise, only `HEAL` (min 3 MP) or `AURA` (min 7 MP) is accepted before falling back to ordinary healing items (if both spell and item reach action load, the item wins). Same-side targets qualify at `3 × currentHP <= 2 × maxHP` (exact two-thirds qualifies); missing HP selects level (`0–2`: skip; `3–14`: Lv 1; `15–28`: Lv 3 else Lv 1; `29+`: Lv 4 else Lv 3 else Lv 1); triage ranks `CRITICAL/LEADER` at `13`, `Healer` `12`, `Mage` `11`, archers `10/9/8`, fliers `7/6`, down to `Aquatic` `1`, summing `priority + 4` per AOE target into one byte.
- **Support (`aiCommand_Support`):** strictly enemy-only (confused enemies stay). It inspects **only the first support-type spell** from slot 0 and stays unless that exact entry is **`MUDDLE 2`** (`0x47`, requiring `>= 3` affected targets) or **`DISPEL 1`** (`0x06`, requiring `>= 2` affected targets with a usable attack or healing spell). Equal byte priority picks the later center; if `DetermineAttackPosition` fails for the winning center, the command stays without trying the next candidate. Four enemy definitions in `enemydefs.asm` (`DARK_SOLDIER` 18, `CHAOS_WARRIOR` 34 with `ATTACK`; `DEVIL_SOLDIER` 23, `LESSER_DEMON` 45 with `BOOST 2`) are blocked at this gate and cannot cast those spells through normal `aiCommand_Support`.
- **Special-Attacker Interceptions (`StartAiControl` after activation, before commandsets):**
  - **Prism Flower (`93`, Battle 36) & Zeon Guard (`38`, Battle 43):** `ProcessLineAttackerAi` populates an **ally-only** occupancy array (`BuildTargetsArrayWithAllies`) and scans the fixed cardinal ray from `laserbattles.asm` across the 48×48 grid (ignoring terrain, walls, and battle crop). Any ally on the ray selects action `6` (Prism Laser) and terminates the move string; enemies alone never trigger it. However, when `WriteBattlesceneScript` executes action `6`, `DetermineTargetsByAction` rebuilds the ray with **all combatants** (`BuildTargetsArrayWithAllCombatants`), causing **confirmed friendly fire** on enemies along the ray (for example, Battle 43 Guard 132 hits Horseman 131 and Arch Demon 137, and Guard 135 hits Blue Shaman 143).
  - **Burst Rock (`32`, Battle 38):** `ProcessExploderAi` calls `PopulateTargetsListForSpell` for `SPELL_B_ROCK` (the 12 squares at Manhattan distance 1–2, excluding origin), which **overwrites** the ally occupancy map with `BuildTargetsArrayWithAllCombatants`. Adjacent enemies alone (including another Burst Rock) therefore enable the thinking `RNG(6) == 4` self-destruct roll (action `4` on self, base damage 18). Every non-exploding outcome runs `MOVE1` and forces action `STAY` while retaining the movement string.

### 3.5 Action-Category RNG, AQUA 1 Bypass, and Tie-Breaking

**Confirmed** statically and verified at runtime across all 14 cases of the Battle 01 action-choice matrix (`sf2-battle-ai-action-choice-runtime-v1`, `tests/fixtures/h3/battle-ai-action-choice-v1.json`): after `aiCommand_Attack` scores reachable physical, spell, and attack-item lists, `DetermineBattleactionForAttackAiCommand` selects the category via **two separate RNG streams**:

| Non-empty viable categories | Selection rule and RNG stream | Confirmed static / runtime details |
| --- | --- | --- |
| None | `STAY`, target `-1`, priority `0` | No RNG draw |
| Physical only | Physical attack | No RNG draw |
| Spell only / Item only | Sole special category chosen | Ordinary path still draws and discards base `RNG(6)` before noticing physical is empty |
| Physical + Spell (ordinary) | Base `RNG(6)`: `2, 4` → Spell (2/6); `0, 1, 3, 5` → Physical (4/6) | Alternates melee and spell casts when both are reachable |
| Physical + `AQUA 1` spell (`0x28`) | Always casts `AQUA 1` (bypasses `RNG(6)`) | Compares `ATTACK_COMMAND_SPELL` against `0x0028` without masking level bits: matches `KRAKEN_HEAD` (87, `AQUA 1`), while `BUBBLING_OOZE` (16, `AQUA 2` = `0x68`) falls through to ordinary `RNG(6)` |
| Physical + Attack Item | Base `RNG(6)`: `3, 5` → Item (2/6); `0, 1, 2, 4` → Physical (4/6) | Same 2:4 split with shifted roll values |
| Spell + Attack Item (with or without Physical) | Physical is **ignored**; thinking RNG updates `RANDOM_SEED_COPY` byte via `(seed × 541 + 12345) & 0xFF` until `< 2`: `0` → Spell, `1` → Item | Uses a separate RNG byte from main combat `RANDOM_SEED` |

Within the chosen category, target priorities compare as **signed bytes** starting from max `0`, cap the returned priority at `15`, and retain all targets tied at the raw maximum in **reverse input order**. For an enemy with critical priority `15+`, one of four 32-class order tables (spells force the Mage table) retains only the earliest represented class cohort. Remaining ties break on a signed-byte movement comparison that—for ordinary `0–127` values—picks the **largest** stored movement cost, with equal movement selecting the later collected target.

## 4. Source-Confirmed Implementation Quirks and Defects

Every entry below is **Confirmed** statically in the pinned 68000 source and directly affects how original-fidelity AI behaves or bounds edge cases:

| # | Source-confirmed quirk or defect | Mechanical consequence in USA SF2 |
| --- | --- | --- |
| 1 | **Double `beq` in `AdjustEnemyBaseAttForDifficulty`** | All four difficulties apply `floor(5a/4)` once; only `Super (2)` loops for a second pass (`~1.56×`), leaving `Ouch (3)` with lower enemy base ATT than `Super`. |
| 2 | **Healing 5-bit MP shift & missing Lv 2 (`DetermineHealingSpellLevel`)** | Shifts candidate level by `5` bits instead of `6` and adds the unmasked packed spell byte during MP fallback; maps Lv 2 back to Lv 1 (only a separate caller override at `>= 11 MP` and known Lv 3+ can reintroduce Lv 2). |
| 3 | **Sealed-off `ATTACK` / `BOOST 2` support branches & 255 saturation** | Admission gate allows only `MUDDLE 2` and `DISPEL 1`, stranding 4 enemy defs' buffs; dormant code also uses `DISPEL 2` AOE lookup and overwrites `cmpi #255` flags with `addi #1`, saturating any eligible hit to `255`. |
| 4 | **Signed-byte priority comparison (`128–255` treated as negative)** | Summed AOE priorities crossing `127` compare negative and can lose to a 1-point target—or leave no winner at all. |
| 5 | **Attack-item abort vs. heal-item continue & forced ally filter** | An unequipped non-AI item or non-attack use spell in slot 0 aborts `GetNextUsableAttackItem` with `ITEM_NOTHING` instead of checking slot 1; allies unconditionally pass through the 6-spell confusion allowlist (`BLAZE/FREEZE/BOLT/BLAST/KATON/RAIJIN`). |
| 6 | **`CountDefeatedEnemies` reads ally subsection length** | Iterates enemies from `128`, but bounds iterations by `allies - 1`, omitting enemy `139` in Battle 20 and five Pawns (`139..143`) in Battle 22. |
| 7 | **Sarah (`ally 1`) mage override, standby X-to-Y copy, coord-48 & flipped comments** | `AdjustTargetPriority` checks `lastTarget == 1` (Sarah) to force the Mage table; standby move-order branch copies X into both X and Y and accepts coord `48` on a `0..47` grid (`0 / 627` retail placements reach it); quadrant bit comments contradict actual polarity. |

## 5. Evidence Basis, Fixtures, and Open Boundaries

Every original-game claim on this page is bound to the pinned USA retail ROM (`SHA-256: 9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`) and `ShiningForceCentral/SF2DISASM` commit `c834c652b6862bc5679fd7f69a38a7093206efc6`. Unreproduced caller-visible interactions remain **Inferred** where statically chained or **Unknown** where unverified at runtime.

| Evidence surface | Status | Canonical owner & executable fixture | Explicit open boundary (**Unknown**) |
| --- | --- | --- | --- |
| AI subtree inventory, spell/item getters & filter asymmetries | **Confirmed** (static) | [Battle AI Research](../../../research/battle/battle-ai.md#spell-filtering) · [Battle AI Contract](../../contracts/battle/battle-ai-decision.md#canonical-decision-state) · `sf2-battle-ai-static-v1` (`tests/fixtures/h2/battle-ai-static-v1.json`) | Caller-visible runtime inventory ordering & forced ally-filter consequences in natural play |
| Potential damage, 4×4 `pt_TargetPriorityScripts` matrix & class tables | **Confirmed** (static) | [Difficulty & Activation Matrix](../../../research/battle/battle-ai.md#difficulty-and-activation-script-matrix) · [Priority Scoring](../../contracts/battle/battle-ai-decision.md#priority-is-a-scoring-model-not-resolution) · `sf2-battle-ai-priority-static-v1` (`tests/fixtures/h2/battle-ai-priority-static-v1.json`) | Natural-play relative challenge across Normal/Hard/Super/Ouch; out-of-range physical nibble (`4–15`) outcomes |
| Healing eligibility, 5-bit MP shift bug, Healing Rain & triage table | **Confirmed** (static) | [Healing Rules](../../../research/battle/battle-ai.md#healing-eligibility-and-entry-choice) · `sf2-battle-ai-healing-static-v1` (`tests/fixtures/h2/battle-ai-healing-static-v1.json`) | Runtime AOE byte-score overflow and natural multi-turn Healing Rain usage |
| Support admission (`MUDDLE 2` / `DISPEL 1`) & unreachable `ATTACK` / `BOOST 2` | **Confirmed** (static) | [Support Rules](../../../research/battle/battle-ai.md#support-admission-and-reachable-scoring) · `sf2-battle-ai-support-static-v1` (`tests/fixtures/h2/battle-ai-support-static-v1.json`) | Whether debug or patched entry points can invoke dormant helper routes |
| Action-category dual RNG, AQUA 1 bypass & tie-breaking | **Confirmed** (static + bounded H3 runtime) | [Final Action Choice](../../../research/battle/battle-ai.md#final-attack-action-and-target-choice) · [Action Choice Contract](../../contracts/battle/battle-ai-decision.md#final-attack-action-and-target-choice) · `sf2-battle-ai-action-choice-static-v1` (`tests/fixtures/h2/battle-ai-action-choice-static-v1.json`) · `sf2-battle-ai-action-choice-runtime-v1` (`tests/fixtures/h3/battle-ai-action-choice-v1.json`) | Runtime priority `127/128/255` edges, movement `> 127`, and critical `15+` class cohorts |
| Move, Move Order, Kraken costs & temporary terrain carving | **Confirmed** (static) | [Move & Terrain Helpers](../../../research/battle/battle-ai.md#move-and-move-order-commands) · `sf2-battle-ai-movement-static-v1` (`tests/fixtures/h2/battle-ai-movement-static-v1.json`) | Natural-map path choices, map-edge carving behavior, and confused invalid-target recovery |
| 16 commandsets, standby 16-state eligibility, `SWARM` & special attackers | **Confirmed** (static) | [Control, Swarm & Special Attackers](../../../research/battle/battle-ai.md#top-level-control-swarm-and-special-attackers) · `sf2-battle-ai-remaining-static-v1` (`tests/fixtures/h2/battle-ai-remaining-static-v1.json`) | Natural standby move frequencies, coordinate-48 downstream rejection, and live `SWARM` re-waiting cycles |
| 45-battle spriteset census (500 allies, 627 enemies, 133 regions, 37 points) | **Confirmed** (static) | [Battle Spriteset Inventory](../../../research/battle/battle-spriteset-data.md) · [Battle Loop](../../../research/battle/battle-loop.md) · `sf2-battle-spriteset-data-static-v1` (`tests/fixtures/h2/battle-spriteset-data-static-v1.json`) | Full natural campaign playthrough frequencies and enemy action distributions beyond bounded fixtures |
| Battle 01 primary & secondary region activation | **Confirmed** (bounded H3 runtime) | [Battle01 Placement](../../../research/chapters/grans-opening/battle01-placement.md) · `sf2-battle01-region-activation-v1` (`tests/fixtures/h3/battle01-region-activation-v1.json`) · `sf2-battle01-secondary-activation-v1` (`tests/fixtures/h3/battle01-secondary-activation-v1.json`) | Natural multi-turn Battle 01 player movement and subsequent enemy trajectories |
| Difficulty ATT scaling & worked encounters (Battles 02, 16, 20, 22, 36, 38, 43) | **Confirmed** (static) | [Battle02 ATT/Activation](../../../research/chapters/grans-opening/battle02-initialization-and-first-control.md#enemy-refresh-entity-load-and-activation) · [Battle16](../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md) · [Battle20](../../../research/chapters/southern-travel-creed/battle20-initialization-and-first-control.md) · [Battle22](../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md#zero-regions-swarm-count-and-re-waiting) · [Battle36 Laser](../../../research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md) · [Battle38 Burst Rock](../../../research/chapters/moun-nazca-grans/battle38-burst-rock-explosion.md) · [Battle43 Guard Laser](../../../research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md) | Complete natural-play execution, presentation timing, and unverified original author intent |

Remaining 20 grouped emulator questions stay tracked in the [Battle AI runtime question queue](../../../research/battle/battle-ai.md#runtime-question-queue). For remake product boundaries and per-encounter studies, see [Fidelity and Modernization Boundary](../../contracts/battle/battle-ai-decision.md#fidelity-and-modernization-boundary) and the [Per-Battle Tactical Design Index](../analyses/battle-design-index.md).

[简体中文版](../../zh-CN/synthesis/themes/battle-ai-mechanics.md) · [SRPG AI Design & 30-Year Evolution](../analyses/srpg-ai-design-and-evolution.md) · [Remake Design Map](../../design-map.md) · [Tactical Battle Loop](tactical-battle-loop.md)
