# L2 · Tactical AI Dissection and 30-Year SRPG Evolution

**When you step into a tactical battle and feel the enemy squad holding a choke point, baiting your vanguard, or surging out in waves, how much of that tension comes from a "smart AI"?** On the Mega Drive in 1993, *Shining Force II* had no minimax search tree, no multi-turn planner, and no squad-level coordination. Yet its 45 encounters still feel tightly paced more than three decades later. Dissecting the complete 68000 AI subtree reveals a design truth that still governs modern strategy RPGs: **encounter pacing is carried primarily by spatial trigger polygons, move orders, and wave gates—not by deep lookahead intelligence.**

This L2 thematic study uses the pinned USA release of *Shining Force II* (`SF2DISASM` commit `c834c652b6862bc5679fd7f69a38a7093206efc6`) as a fully source-verified specimen, then traces how modern SRPGs kept, evolved, or discarded each of its six core pillars over the past thirty years. Keep [Tactical Battle Loop](tactical-battle-loop.md) and [Battle Numbers](battle-numbers.md) beside this page for player-side turn flow and real damage resolution.

## 1. The Whole Decision Pipeline at a Glance

**Confirmed** across the complete 26-file, 5,991-line `code/gameflow/battle/ai` subtree: an enemy turn never simulates the player's next reply. Instead, round preparation and `StartAiControl` pass each active enemy through an ordered chain of deterministic gates, stopping as soon as one step claims the turn.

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

This single pipeline cleanly splits tactical AI into two separate designer surfaces:

1. **Macro encounter pacing (before command dispatch):** polygon trigger regions, hidden/respawn waves, standby patrol jitter, kill-count `SWARM` gates, primary/secondary move orders, and temporary terrain carving. This layer decides *when* an enemy enters the fight and *what formation* it holds.
2. **Micro tactical choice (inside commandsets):** 16 commandset recipes, fast potential-damage estimates, the 4×4 difficulty-by-activation priority script matrix, healing/support gates, and dual-stream RNG selection. This layer decides *which single action* an already-awake enemy executes on this turn.

## 2. Macro Pacing: Activation Polygons, Orders, Standby, and Swarm

**Confirmed** across all 45 USA battle spritesets (`BattleSpriteset00` through `BattleSpriteset44`), the campaign declares **500** ally placement templates, **627** enemy placements, **133** AI trigger regions, and **37** AI points. The census below aggregates those 45 spritesets from the pinned disassembly baseline and proves how overwhelmingly SF2 relies on spatial and wave staging rather than free-roaming combat AI.

| Campaign-wide macro staging metric (45 battles / 627 enemies) | Count | Share / Scope | Design meaning |
| --- | ---: | --- | --- |
| Battles declaring at least one AI trigger polygon | 40 / 45 | 88.9% | Only Battles 02, 16, 20, 22, and 39 declare zero regions |
| Battles using either AI trigger polygons or `SWARM` kill thresholds | 43 / 45 | 95.6% | Three of the five zero-region battles (16, 20, 22) are the exact three `SWARM` battles; only Battles 02 and 39 use neither |
| Enemies gated by at least one AI trigger region | 301 / 627 | 48.0% | 223 primary-region-only + 78 dual primary-and-secondary regions |
| Enemies gated by `SWARM` commandset 15 (all on `15/15` regions) | 20 / 627 | 3.2% | 8 in Battle 16, 3 in Battle 20, 9 in Battle 22 |
| Combined staged enemies (region-gated or `SWARM`-gated) | 321 / 627 | 51.2% | More than half of every enemy in the game is held back from turn-1 engagement |
| Enemies starting immediately active without region or `SWARM` gate | 306 / 627 | 48.8% | `326` enemies have `15/15` regions; subtracting the 20 `SWARM` actors leaves 306 immediate starters |
| Enemies assigned an explicit primary move order | 312 / 627 | 49.8% | 191 `FOLLOW_ENEMY` (including three slot-16 `144\|0` entries), 79 `FOLLOW_TARGET` (76 Bowie, 3 Sarah), and 42 `MOVE_TO` AI points |
| Enemies carrying a secondary backup move order | 28 / 627 | 4.5% | Automatically promoted when a primary follow target dies (21 `FOLLOW_ENEMY`, 6 `FOLLOW_TARGET`, 1 `MOVE_TO`) |
| Battles declaring at least one AI point | 34 / 45 | 75.6% | 37 total anchor coordinates (`0–2` per battle; Battles 00, 29, and 43 use 2 points) |
| Non-starting spawn entries (`HIDDEN` / `RESPAWN \| HIDDEN`) | 34 / 627 | 5.4% | 25 `HIDDEN` ambush spawns (Battles 15, 30, 35, 38, 42, 44) + 9 mode-3 `RESPAWN \| HIDDEN` enemies (Battle 44 only) |

The heaviest spatial scripting appears in **Battle 44 (Fairy Woods timed trial)** with **14 AI regions**, **5** `HIDDEN` spawns, and the game's sole **9** mode-3 hidden-respawn slots, followed by **Battle 34 (Cameela, 6 regions)** and **Battles 18 (Taros) and 41 (Outside Ancient Tower)** at **5 regions** each.

### 2.1 How Polygon Triggers Actually Work: Battle 01 Worked Case

**Confirmed** in `battleloop/triggerregions.asm`: every AI region is a 12-byte entry specifying either **Type 3** (a triangle) or **Type 4** (a quadrilateral split into two triangles sharing diagonal vertex 2–4). At the start of each round, `ActivateEnemies` invokes `TriggerRegionsAndActivateEnemies`, which tests every placed, living ally against each polygon via `AreAnyAlliesInTriangle`. Edges count as inside, and a triggered region sets a persistent battle flag (`F90`–`F105`, cleared on fresh battle entry) so an activated wave stays awake.

Look at **Battle 01 (Ancient Tower)**, the player's very first encounter. All six enemies are identical Gizmos (5 HP, 7 ATT, 5 DEF, 5 AGI, 5 MOV, hovering). No stat or spell separates them—yet three overlapping quadrilaterals silently teach the entire discipline of SRPG pull control:

| Battle 01 AI Region | Polygon vertices `(x, y)` | Enemies tied to this region | Tactical effect when crossed |
| --- | --- | --- | --- |
| Region 0 (West wedge) | `(0,0) → (0,19) → (15,7) → (15,0)` | Enemy 5 (`ATTACKER2` at `(6,5)`) | Advancing up the west flank wakes only 1 Gizmo |
| Region 1 (East wedge) | `(0,0) → (0,7) → (15,19) → (15,0)` | Enemies 3–4 (`ATTACKER1` at `(8,3)`, `ATTACKER2` at `(9,5)`) | Advancing up the east flank wakes 2 Gizmos |
| Region 2 (North cutoff) | `(0,0) → (0,12) → (15,12) → (15,0)` | Enemies 0–2 (three `ATTACKER1` Gizmos at `(7,3)`, `(9,4)`, `(6,4)`) | Stepping to row `y <= 12` wakes the back trio—and at center `(8,12)` triggers all 3 regions at once |

**Confirmed** in controlled runtime tests: Bowie, Sarah, and Chester starting at `(8,18)`, `(9,18)`, and `(7,18)` sit inside the untriggered southern triangle and trip zero regions (`regionFlags: [false, false, false]`). Moving Bowie directly to `(8,12)` hits Region 2's southern edge while standing inside both Regions 0 and 1, flipping all three region flags to `true` and setting the primary activation bit on all six Gizmos (`sf2-battle01-region-activation-v1`, `tests/fixtures/h3/battle01-region-activation-v1.json`). A companion controlled test proves that assigning a combatant's secondary region instead sets both primary and secondary activation bits (`bitfield 8291`) when that polygon fires (`sf2-battle01-secondary-activation-v1`, `tests/fixtures/h3/battle01-secondary-activation-v1.json`).

**Inferred** design takeaway: without writing a single line of encounter-specific AI code, overlapping convex regions turn six identical early-game slimes into a silent tutorial on flank pulling versus reckless center rushes. Actual player routes and turn sequences remain **Unknown**. See [Battle01, Taros and Chessboard](../analyses/battle-design-analysis-pilot.md#battle01-commit-the-small-force-together).

### 2.2 Standby Pacing: Making Inactive Guards Look Alive

**Confirmed** statically: an enemy gated by an untriggered region does not simply freeze like a statue. `StartAiControl` still enters `DetermineAiStandbyMovement` before forcing the turn action to `STAY`. First, the thinking RNG rolls `RNG(8)`: rolls `2`, `4`, and `6` stay put immediately, while the other five outcomes (`0, 1, 3, 5, 7`) consult `ValidateAiStandbyEligibility`.

Its 16-state eligibility table checks four booleans—presence of primary order, secondary order, primary trigger, and secondary trigger—yielding **11 Stay**, **4 regular-move**, and **1 move-order** outcomes. On a regular-move outcome, the unit uses a packed memory byte (low nibble = move count `3` or `4`, initialized via `RNG(2)`; high nibble = previous relative-position index, excluded on the next roll) to step one tile around its starting square along either a 3-point triangle `(0,-1), (-1,1), (1,1)` or the 4-point cardinal ring. Because the action stays `STAY` while the move string is preserved, the guard paces gently around its post without chasing the player.

Cross-checking all 627 retail placements against that 16-state matrix yields an important reality check: **125 of the 301 region-gated enemies (41.5%)** have no move orders and can pace during standby (`103` with primary region only + `22` with both regions), whereas **176** carry a primary order and stay stationary until triggered. Exactly **0 of 627** retail enemies satisfy the single `(primaryOrder=true, secondaryOrder=false, primaryTrigger=false, secondaryTrigger=true)` combination that enters the defective `move-order` standby branch. Natural observed pacing frequency during full play remains **Unknown**.

### 2.3 Kill-Count Swarm Waves: Battles 16, 20, and 22

**Confirmed** statically: in the three zero-region boss/setpiece battles where the player starts close to the whole enemy roster, SF2 replaces spatial polygons with **Commandset 15 (`SWARM`)**. A `SWARM` unit waits (forced `STAY` with terminated move string) **only if** it is still at full HP (`currentHP == maxHP`) **and** the battle is one of the three hardcoded IDs (`16`, `20`, `22`) **and** its slot's threshold byte is nonzero and exceeds `CountDefeatedEnemies`:

| Battle | `SWARM` actors / total enemies | Complete slot-indexed threshold table (`slots 0..N-1`) | Counted slots (`CountDefeatedEnemies`) | Uncounted slots due to ally-length bug |
| --- | ---: | --- | --- | --- |
| `16` Kraken | 8 / 11 | `5, 4, 2, 2, 3, 0, 0, 4, 1, 3, 0` (Head at slot 0 = `5`) | `128..138` (11 tests, matches 11 enemies) | None (`allies = 12 → 11` loops covers all 11 enemies) |
| `20` Harpies' Pond | 3 / 12 | `3, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 1` (Harpies 128/134/139) | `128..138` (11 tests) | Enemy `139` (Harpy, itself threshold `1`) is omitted from the count |
| `22` Chessboard | 9 / 16 | `0, 0, 0, 6, 1, 3, 0, 1, 3, 6, 6, 1, 0, 3, 3, 0` (thresholds `1 / 3 / 6`) | `128..138` (11 tests) | Enemies `139..143` (five Pawns, including two active set-7 Pawns) never increment the count |

Notice the clever systemic twist: because the wait test checks `currentHP == maxHP`, **chipping a waiting `SWARM` enemy immediately wakes it up**, and an enemy healer restoring that unit to full HP can put it back into waiting on a later turn (**Confirmed** statically; natural multi-turn recurrence remains **Unknown**). Meanwhile, in Battle 22, the ally-subsection length bug creates an unintended tactical puzzle: defeating any of the five uncounted Pawns (`139..143`) thins the board without raising the counter toward the 1/3/6 wave thresholds. See [Battle22 SWARM rules](../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md#zero-regions-swarm-count-and-re-waiting).

### 2.4 Temporary Terrain Carving: Faking Formations Without Squad AI

**Confirmed** statically: SF2 has no squad-level formation planner, yet bodyguards escort bosses and sentries hold choke points cleanly. The secret is **temporary terrain carving** in `ai/command/movementhelperfunctions.asm`. Before running pathfinding, `StartAiControl` and `aiCommand_MoveOrder` temporarily set bits 6 and 7 on selected cells of the 48×48 battle terrain grid (leaving permanent `0xFF` walls untouched), then **always clear bits 6 and 7 on every exit** (including `SWARM` waits and special attackers):

- **`regular` (mode 0):** standard movement costs with no temporary blocks.
- **`block-non-movable` (mode 1 — `HEALER3/4`, `ATTACKER3`, `SUPPORT`):** builds a movement grid from the move-order destination and temporarily marks unreachable terrain with bits 6–7, plus quadrant marking (three of four directional rectangles marked, leaving only the destination-facing corridor open; note bit 0 = destination left, bit 1 = destination below, opposite to source comments).
- **`block-and-carve` (mode 2 — `HEALER5/6`, `CRITICAL`, `LEADER`):** blocks *all* non-permanent terrain across the map, then carves open only **Manhattan rings 0–2** around the move-order anchor (`1 + 4 + 8 = 13` tiles)—or **rings 0–4** (`13 + 12 + 16 = 41` tiles) when the unit has a recorded last target (tethered pursuit).

**Inferred** design takeaway: `block-and-carve` is a 1993 ancestor of modern boss tether/leash radii. Instead of writing complex "stay near the king" heuristics inside the pathfinder, SF2 literally turns the rest of the map into temporary walls for one turn, lets the normal pathfinder run inside a 13- or 41-tile bubble, and erases the invisible walls before handing control back.

## 3. Micro Tactics: Commandsets, Scoring, Difficulty, and Dual RNG

Once an enemy clears activation, standby, and `SWARM`, `StartAiControl` loops through its assigned **commandset**—an ordered byte list of AI commands—and stops at the **first command that returns success**.

### 3.1 Sixteen Commandsets on Paper, Ten in the Game

**Confirmed** from `data/battles/global/aicommandsets.asm` and our 45-battle spriteset census: the engine defines 16 commandset pointers (plus an 18-byte pathfinding-mode table), and AI-controlled allies always use commandset `6` (`ATTACKER1`). In actual campaign data across all **627** enemy placements, **six commandsets are never used even once**, while `ATTACKER1/2/3` (`442`, 70.5%) plus `SENTRY` (`59`, 9.4%) alone account for **501 / 627 (79.9%)** of all enemies:

| ID | Enum name | Ordered command sequence (stop on first success) | Pathfinding mode | Placed enemies (627 total) | Share |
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

Notice two subtle structural truths that a surface glance misses:
- First, `SENTRY` (`8`, 59 enemies) achieves stationary turret/guard behavior simply by **omitting `MOVE` from its command list** (`ATTACK1 → HEAL1 → SUPPORT → STAY`).
- Second, `ATTACKER2/3`, `LEADER`, and `SWARM` all place a `MOVE_ORDER` command **before** standalone `ATTACK`—and `aiCommand_MoveOrder` itself tries an attack opportunity before moving, so bodyguards and tethered leaders naturally attack targets entering their patrol zone without abandoning their anchor.

### 3.2 Potential-Damage Scoring vs. Real Combat Math

**Confirmed** statically: AI target evaluation deliberately **does not call** the battle-scene combat engine. On a 7.67 MHz 68000 evaluating dozens of candidate tiles and spell centers in a few frames, running full variance, dodge, critical, double-attack, and counter rolls for every tile would waste cycles and inject noise into scoring. Instead, SF2 uses lightweight deterministic estimates:

| Attack family | AI scoring estimate (static) | Deliberate divergence from real combat resolution |
| --- | --- | --- |
| Physical attack | `floor(max(currentATT - currentDEF, 1) × landMult / 256)` where `landMult` is `256` (land 0), `230` (land 1), or `205` (land 2+) | Clamps minimum 1 *before* multiplying by terrain, so `1 × 230 >> 8 = 0` and `1 × 205 >> 8 = 0`—AI predicts **0** damage even when real resolution guarantees minimum 1; ignores variance, crit, double, and counter |
| Spell / item spell | Base spell definition power adjusted only by resistance: minor `-floor(power/4)`, major `floor(power/2)`, weakness `+floor(power/4)` | Ignores real spell variance, resistance immunity/status procs, and enhanced spell-power quirks; AOE centers simply sum individual target priorities |

For both families, predicted remaining HP clamps at `0` (`r = max(0, currentHP - estimate)`), feeding the priority script matrix below.

### 3.3 The 4×4 Difficulty Matrix: What Normal, Hard, Super, and Ouch Actually Change

**Confirmed** statically in `code/gameflow/battle/getdifficulty.asm`, `ai/command/attack/prioritizetargets.asm`, and `battleloop/initializecombatants.asm`: `GetDifficulty` combines game flags `F78 + 2 × F79` into values `0..3` (`NORMAL`, `HARD`, `SUPER`, `OUCH`). That value drives **two** systems: the 16-pointer `pt_TargetPriorityScripts` table (`difficulty × 4 + activationColumn`) and enemy base ATT scaling `AdjustEnemyBaseAttForDifficulty`.

To understand why difficulty changes feel so dramatic in play, look first at how SF2's 627 placed enemies distribute across the four activation columns (`PRIORITYMOD_0`–`3` in `enemydefs.asm`):
- **Column 0:** `5 / 627` (**0.8%**) — only Dark Smoke and Willard definitions use `PRIORITYMOD_0`.
- **Column 1:** `28 / 627` (**4.5%**) — 11 enemy definitions (many bosses/mini-bosses such as King and Kraken Head).
- **Column 2:** **`539 / 627` (`86.0%`)** — 79 of the 103 enemy definitions, **plus every AI-controlled ally** (allies force Column 2).
- **Column 3:** `55 / 627` (**8.8%**) — 11 enemy definitions (primarily healers/bishops).

Now map that **86.0% concentration in Column 2** onto the actual USA difficulty table:

| USA Difficulty (`F78 + 2×F79`) | Col 0 (0.8%) | Col 1 (4.5%) | Col 2 (86.0% + allies) | Col 3 (8.8%) | Enemy base ATT before gear (`Q(a) = floor(5a/4)`) | Practical behavioral shift |
| --- | :---: | :---: | :---: | :---: | --- | --- |
| `0` Normal | Script 1 | Script 2 | **Script 3** | Script 4 | `Q(a)` (single pass) | **86.0% of enemies** roll `RNG(3)`: 2/3 chance to ignore lethality and pick purely by `max(19 - 2×moveCost, 1)` (closest/easiest target) |
| `1` Hard | Script 1 | Script 2 | **Script 1** | Script 4 | `Q(a)` (single pass) | Flips **86.0% of enemies** from chaotic Script 3 to deterministic lethal-finishing (`+15`) + repeat-target focus fire (`+2`) with **zero** ATT increase |
| `2` Super | **Script 2** | **Script 2** | **Script 2** | **Script 2** | **`Q(Q(a))` (double pass!)** | Upgrades 95.5% of enemies to full wounded focus-fire (`Script 2`) **and** applies `5/4` ATT twice (~1.56× raw base ATT before equipment) |
| `3` Ouch | **Script 2** | **Script 2** | **Script 2** | **Script 2** | **`Q(a)` (single pass!)** | Identical all-Script-2 targeting brain as `Super`, but only a **single** `5/4` ATT pass—lower raw enemy attack than `Super`! |

The four scoring formulas (where `L = 1 + 15 × [r == 0]` and `P = 2 × [target == AI_LAST_TARGET]`):
- **Script 1:** `L + P` (+ optional non-confused ally class adjustment `0..4`).
- **Script 2:** `L + P + [3r <= currentHP] + [5r <= maxHP]` (+ ally class adjustment). Both threshold checks include equality (`<=`) despite source comments saying "less than".
- **Script 3:** draws `RNG(3)` per target; `0` scores `L`, while `1` or `2` scores `max(19 - 2 × movementCost, 1)` with no class adjustment and no repeat-target memory.
- **Script 4:** `L + [5r <= maxHP]`, ignoring repeat-target memory and class adjustment.

**Confirmed** static defect behind the `Super` vs. `Ouch` inversion: `AdjustEnemyBaseAttForDifficulty` runs `cmpi.w #DIFFICULTY_SUPER,d1` followed by **two consecutive equal branches (`beq.s @Continue`, `beq.w @Done`)**. Because the second `beq` tests the exact same Z flag that just failed, `@Done` is unreachable—so `@Continue` applies `floor(5a/4)` on **every** difficulty (`Normal`, `Hard`, `Super`, and `Ouch`). A second check then compares `DIFFICULTY_SUPER` again and repeats `floor(5a/4)` **exclusively on `Super (2)`**. Whether natural play difficulty feels harder on `Super` versus `Ouch` across every encounter depends on party state and remains **Unknown**.

### 3.4 Healing, Support Gates, and Special-Attacker Bypasses

**Confirmed** statically: SF2 keeps non-attack AI extremely tight and rule-bound, using narrow entry gates instead of general utility evaluation:

- **Healing (`aiCommand_Heal`):** confused casters exit immediately. First, it checks **Healing Rain** (`ITEM 8`), bypassing the normal AI-use flag—but only if enemy slot 0 (`COMBATANT_ENEMIES_START`) is at or below half HP (`2 × HP <= maxHP`). Across all 103 enemy definitions, `BLUE_SHAMAN_0` (enemy 102) is the **sole** definition carrying Healing Rain, placed in Battle 43 (slot 15, also carrying a placement Healing Rain alongside Zeon at slot 0) and Battle 44 (slot 1, alongside `BUBBLING_OOZE` at slot 0). Otherwise, only `HEAL` (min 3 MP) or `AURA` (min 7 MP) is accepted before falling back to ordinary healing items (and if both spell and item reach action load, the item wins). Same-side targets qualify at `3 × currentHP <= 2 × maxHP` (exact two-thirds qualifies), missing HP selects spell level (`0–2`: skip; `3–14`: Lv 1; `15–28`: Lv 3 else Lv 1; `29+`: Lv 4 else Lv 3 else Lv 1), and target triage ranks `CRITICAL/LEADER` at `13`, `Healer` at `12`, `Mage` at `11`, archers `10/9/8`, fliers `7/6`, down to `Aquatic` at `1`, summing `priority + 4` per AOE target into a single byte.
- **Support (`aiCommand_Support`):** strictly enemy-only (confused enemies stay). It inspects **only the first support-type spell** from slot 0 and immediately stays unless that exact entry is **`MUDDLE 2`** (`0x47`, requires `>= 3` affected targets) or **`DISPEL 1`** (`0x06`, requires `>= 2` affected targets holding a usable attack or healing spell). If the highest-scoring AOE center has no legal cast tile, the command stays without trying the second-best center. Crucially, four enemy definitions in `enemydefs.asm` (`DARK_SOLDIER` 18, `CHAOS_WARRIOR` 34 with `ATTACK`; `DEVIL_SOLDIER` 23, `LESSER_DEMON` 45 with `BOOST 2`) are sealed off at this gate and can **never** cast those spells through normal `aiCommand_Support`.
- **Special-Attacker Bypasses (`StartAiControl` after activation, before commandsets):**
  - **Prism Flower (`93`, Battle 36) & Zeon Guard (`38`, Battle 43):** `ProcessLineAttackerAi` builds an **ally-only** occupancy map (`BuildTargetsArrayWithAllies`) and scans the fixed cardinal ray from `laserbattles.asm` across the full 48×48 grid (ignoring walls, terrain, and battle crop). If at least one ally sits on the ray, it picks action `6` (Prism Laser) and terminates the move string; enemies alone never trigger it. Yet when `WriteBattlesceneScript` actually fires action `6`, `DetermineTargetsByAction` rebuilds the ray using **all combatants** (`BuildTargetsArrayWithAllCombatants`)—causing **confirmed friendly fire** on any enemy caught along the beam (for example, Battle 43 Guard 132 fires across Horseman 131 and Arch Demon 137, and Guard 135 fires across Blue Shaman 143).
  - **Burst Rock (`32`, Battle 38):** `ProcessExploderAi` calls `PopulateTargetsListForSpell` for `SPELL_B_ROCK` (the 12 tiles at Manhattan distance 1–2, excluding origin), which **overwrites** the ally occupancy grid with `BuildTargetsArrayWithAllCombatants`. Thus adjacent enemies—even another Burst Rock—suffice to enable its thinking `RNG(6) == 4` self-destruct roll (action `4` on self, base damage 18). Every non-exploding outcome executes `MOVE1`, then forces action `STAY` while retaining the movement string so the rock still creeps closer.

### 3.5 Action-Category RNG, AQUA 1 Bypass, and Tie-Breaking

**Confirmed** statically and verified at runtime across all 14 cases of the Battle 01 action-choice matrix (`sf2-battle-ai-action-choice-runtime-v1`, `tests/fixtures/h3/battle-ai-action-choice-v1.json`): when `aiCommand_Attack` finishes scoring reachable physical, spell, and attack-item candidates, `DetermineBattleactionForAttackAiCommand` resolves the category using **two distinct RNG streams**:

| Non-empty viable categories | Selection rule and RNG stream | Confirmed runtime / static nuance |
| --- | --- | --- |
| None | `STAY`, target `-1`, priority `0` | No RNG consumed |
| Physical only | Physical attack | No RNG consumed |
| Spell only / Item only | Sole special category chosen | Ordinary path still draws and discards base `RNG(6)` before noticing physical is empty |
| Physical + Spell (ordinary) | Base `RNG(6)`: `2, 4` → Spell (2/6); `0, 1, 3, 5` → Physical (4/6) | Keeps enemy spellcasters alternating melee and magic instead of spamming spells |
| Physical + `AQUA 1` spell (`0x28`) | Always casts `AQUA 1` (bypasses `RNG(6)`) | Compares `ATTACK_COMMAND_SPELL` against `0x0028` without masking level bits: matches `KRAKEN_HEAD` (87, `AQUA 1`), while `BUBBLING_OOZE` (16, `AQUA 2` = `0x68`) falls through to ordinary `RNG(6)` |
| Physical + Attack Item | Base `RNG(6)`: `3, 5` → Item (2/6); `0, 1, 2, 4` → Physical (4/6) | Mirrors spell odds with slightly shifted roll slots |
| Spell + Attack Item (with or without Physical) | Physical is **ignored**; thinking RNG updates `RANDOM_SEED_COPY` byte via `(seed × 541 + 12345) & 0xFF` until `< 2`: `0` → Spell, `1` → Item | Separate RNG byte from combat `RANDOM_SEED` so AI hesitation does not perturb core battle rolls |

Once the category is picked, target selection compares priority bytes as **signed bytes** from initial max `0`, caps the returned priority at `15`, and collects every target tied at the raw maximum in **reverse input order**. For an enemy with critical priority `15+`, one of four 32-class order tables (spells force the Mage table) filters down to the earliest represented class cohort. Remaining ties break on a signed-byte movement comparison that—for ordinary `0–127` values—selects the **largest** stored movement cost, with equal movement picking the later collected target.

## 4. Seven Source-Confirmed Quirks and Defects — And What They Teach Modern AI Engineers

Every single defect below is **Confirmed** directly in the pinned 68000 source. Beyond historical trivia, each one exposes a classic failure mode that still sneaks into modern tactical games when AI code grows under shipping deadlines:

| # | Source-confirmed SF2 defect or quirk | Mechanical consequence in SF2 | Lesson for modern SRPG AI engineering |
| --- | --- | --- | --- |
| 1 | **Double `beq` in `AdjustEnemyBaseAttForDifficulty`** | All four difficulties apply `floor(5a/4)` once; only `Super (2)` loops for a second pass (`~1.56×`), leaving `Ouch (3)` with lower enemy ATT than `Super`. | Make difficulty tables declarative data and write automated invariant tests asserting monotonic difficulty curves across all presets. |
| 2 | **Healing 5-bit MP shift & missing Lv 2 (`DetermineHealingSpellLevel`)** | Shifts candidate level by `5` bits instead of `6` and adds the unmasked packed spell byte during MP fallback; also maps Lv 2 back to Lv 1 (only a separate caller override at `>= 11 MP` and known Lv 3+ can reintroduce Lv 2). | Never perform decision math directly on bit-packed storage bytes; expose a single shared `GetSpellCost(spell, level)` query used by both UI and AI. |
| 3 | **Sealed-off `ATTACK` / `BOOST 2` support branches & 255 saturation** | Admission gate allows only `MUDDLE 2` and `DISPEL 1`, stranding 4 enemy defs' buffs; dormant code also uses `DISPEL 2` AOE lookup and overwrites `cmpi #255` flags with `addi #1`, saturating any hit to `255`. | Add a CI content lint asserting that every spell or item authored on an enemy definition has a reachable, tested AI evaluator. |
| 4 | **Signed-byte priority comparison (`128–255` negative)** | AOE spells summing many high-priority targets can cross `127`, wrap negative under signed comparison, and lose to a 1-point target—or leave no winner at all. | Accumulate utility scores in wide signed integers (or explicitly saturate at a positive ceiling) before ranking candidates. |
| 5 | **Attack-item abort vs. heal-item continue & forced ally filter** | An unequipped non-AI item or non-attack use spell in slot 0 aborts `GetNextUsableAttackItem` with `ITEM_NOTHING` instead of scanning slot 1; allies unconditionally hit the 6-spell confusion allowlist (`BLAZE/FREEZE/BOLT/BLAST/KATON/RAIJIN`). | Implement inventory candidate filters as pure collection predicates (`filter` over all slots) with uniform skip semantics across item families. |
| 6 | **`CountDefeatedEnemies` reads ally subsection length** | Iterates enemies starting at `128`, but bounds loop count by `allies - 1`, omitting enemy `139` in Battle 20 and five Pawns (`139..143`) in Battle 22. | Use strongly typed faction rosters (`battle.Enemies.Count`) instead of raw shared-buffer subsection offsets. |
| 7 | **Sarah (`ally 1`) mage override, standby X-to-Y copy, coord-48 & flipped comments** | `AdjustTargetPriority` checks `lastTarget == 1` (Sarah) to force the Mage table; standby move-order branch copies X into both X and Y and accepts coord `48` on a `0..47` grid; quadrant comments contradict actual bit polarity. | Ban magic entity IDs in generic AI code, verify coordinate bounds at one map API boundary, and test code behavior rather than trusting comments. |

## 5. Thirty Years of Evolution: How Modern SRPGs Evolved SF2's Six Pillars

Comparing SF2's verified 1993 architecture against observable player-facing mechanics in modern SRPGs (such as modern *Fire Emblem* entries, *Triangle Strategy*, *Into the Breach*, *XCOM*, and *Sword of Convallaria*) is an **Inferred** design synthesis—we examine publicly observable gameplay rules and player feedback, never claiming access to proprietary closed-source internals. Across three decades, almost every SF2 pillar survived in spirit, yet almost every one shifted from **opaque scripting** toward **player-legible tactical contracts**:

| Design Pillar | SF2 (1993, Confirmed) | Modern SRPG Evolution (Observable / Inferred) | What Was Kept vs. Changed | Hidden Design Cost of the Modern Choice |
| --- | --- | --- | --- | --- |
| **1. Encounter Pacing & Aggro** | 40/45 battles use invisible Type 3/4 trigger polygons (133 total); 3 battles use `SWARM` kill thresholds; 51.2% of enemies wait at battle start. | **Visible danger zones, aggro-range previews, pod sightlines, and telegraphed reinforcement markers** (e.g., *Fire Emblem* red threat overlays, *XCOM* pod activation, *Sword of Convallaria* danger tiles & spawn warnings). | **Kept:** staged wave pacing is still the backbone of SRPG map design. **Changed:** hidden trial-and-error trigger boundaries became inspectable player information. | Full boundary visibility erodes first-time surprise ambushes and forces designers to create tension through visible turn clocks, split objectives, or telegraphed reinforcements. |
| **2. Decision Readability & RNG** | Hidden potential-damage scoring + `RNG(3)` Script-3 drift + `RNG(6)` 4:2 physical/spell rolls + separate thinking RNG byte. | **Deterministic targeting arrows and explicit enemy intent telegraphs** (*Into the Breach* shows exact enemy attacks/push vectors a full turn ahead; modern *Fire Emblem* shows target lines during movement preview). | **Kept:** shallow 1-turn tactical evaluation still dominates over deep search trees. **Changed:** opaque dice rolls at the decision layer gave way to deterministic, counter-playable intent. | Pure determinism turns SRPG combat into a crisp puzzle game, trading away SF2's "organic unpredictability" where surviving a messy skirmish feels like battlefield friction. |
| **3. Micro AI Architecture** | Rigid first-success commandset cascades (`ATTACKER1/3` cover 61.2% of enemies) + 4 hand-written priority scripts (`1..4`). | **Composable Utility AI curves and role archetypes** (summing weighted lethality, knockback/hazard kills, flanking, debuff synergy, and healer triage—still mostly 1-ply with bounded squad coordination). | **Kept:** fast heuristic scoring decoupled from expensive combat simulation. **Changed:** brittle hard-coded order lists became extensible, data-driven utility weights. | Over-tuned Utility AI that ruthlessly focus-fires the weakest unit every turn feels oppressive; modern designers still have to **intentionally throttle** AI lethality on standard difficulties (just as SF2's Script 3 did!). |
| **4. Difficulty Design** | `Hard` flips 86.0% of enemies from Script 3 to Script 1 with **0%** extra ATT; `Super` upgrades all enemies to Script 2 plus double `5/4` ATT; `Ouch` accidentally drops back to single `5/4` ATT. | **Multi-axis difficulty ladders:** tighter focus-fire AI, enemy-only skills/passives, extra enemy placements, and tighter objective pressure, trying to avoid pure HP/ATT sponge scaling. | **Kept:** SF2's `Normal → Hard` behavioral upgrade without stat bloat was 30 years ahead of its time. **Changed:** modern games pair smarter AI with visible enemy skills so players can read *why* a harder mode plays differently. | Pure AI-intelligence scaling has a low ceiling on small grids—once enemies already focus-fire optimally, harder modes still need encounter/skill changes rather than merely smarter heuristics. |
| **5. Formation & Positioning** | `FOLLOW_ENEMY` (191), `FOLLOW_TARGET` (79), `MOVE_TO` (42), plus `block-and-carve` temporary terrain bits 6–7 creating 13- or 41-tile bubbles. | **Influence maps, tether/leash radii, guard zones, and explicit escort/formation AI tags** baked directly into level-editor patrol splines and threat maps. | **Kept:** designers still need declarative "hold this bridge / escort this mage" controls. **Changed:** hacking temporary wall bits onto the terrain map was replaced by first-class spatial influence layers. | Influence maps are cleaner to maintain, but soft penalty weights can cause units to "leak" off choke points unless paired with hard leash rules like SF2's `block-and-carve`. |
| **6. Boss & Gimmick Scripts** | Hardcoded enemy-ID and item-slot bypasses (`Prism Flower 93`, `Zeon Guard 38`, `Burst Rock 32`, `Kraken` custom move costs, Healing Rain item 8 / slot-0 gate). | **Data-driven boss phase state machines, telegraphed AOE patterns, and systemic friendly-fire/displacement puzzles** (where *Into the Breach* turns enemy friendly fire into the player's primary weapon). | **Kept:** memorable encounters still break ordinary AI rules on purpose. **Changed:** one-off engine switches became reusable telegraphed boss behaviors—and accidental friendly fire became an intentional mechanic. | Hardcoding boss logic in the core AI dispatcher (as SF2 did) does not scale past a handful of bosses; data-driven triggers and explicit telegraph UI are essential for live or large campaigns. |

The deepest continuity across all thirty years is counterintuitive: **modern SRPGs almost never beat SF2 by adding deeper lookahead search.** A ruthless 3-ply minimax AI on a tactical grid quickly discovers that dogpiling the player's healer or protagonist on turn 2 wins every time—producing misery instead of drama. What actually evolved from 1993 to today is **legibility, authorability, and intentionality**: turning invisible polygons into readable threat maps, replacing hidden random hesitation with telegraphed tactical dilemmas, and keeping level designers firmly in control of the battle's three-act rhythm.

## 6. Reusable SRPG Designer Checklist

**Inferred** synthesis for designing or auditing a tactical RPG AI system today:

1. **Budget encounter pacing first, micro AI second:** decide how many enemies engage on turns 1–2 versus later waves (SF2 holds back **51.2%** via regions or kill gates) before tuning target-scoring weights.
2. **Choose a deliberate visibility contract for aggro:** if trigger zones or reinforcement waves exist, explicitly decide whether players can preview aggro boundaries before committing movement—and never leave invisible polygons unexplained if your game sells itself as a deterministic puzzle.
3. **Throttle focus-fire intentionally by difficulty:** SF2's `Normal` vs. `Hard` split proves that changing *how reliably enemies finish wounded targets* (Script 3 vs. Script 1 across 86% of enemies) transforms difficulty feel far more gracefully than inflating HP/ATT alone.
4. **Keep the AI scorer fast and cleanly decoupled—but unit-test edge floors:** approximate damage is good engineering, provided terrain/resistance floors never produce nonsensical `0`-damage illusions or signed-integer wraparound on large AOEs.
5. **Lint every authored enemy skill against AI reachability:** automatically fail builds if an enemy carries a spell, item, or commandset that the AI dispatcher can never legally select (avoiding SF2's 6 unused commandsets and 4 stranded `ATTACK`/`BOOST 2` enemy rosters).
6. **Separate formation leashing from combat scoring:** give level designers declarative guard/escort/leash constraints (modern equivalents of `MOVE_TO`, `FOLLOW_ENEMY`, and `block-and-carve`) so melee brutes do not abandon choke points to chase a decoy.
7. **Audit friendly-fire and occupancy rules as one contract:** if a gimmick attack (laser, bomb, knockback) decides targets on one faction filter and resolves hits on another, make that asymmetry an intentional, telegraphed mechanic—not an accidental split between two helper calls.
8. **Enforce invariant tests on difficulty, inventory scan order, and degenerate states:** verify monotonic difficulty curves, order-independent item filtering, valid grid bounds, and graceful no-op handling when target lists are empty or follow targets die.

## 7. Evidence Basis, Fixtures, and Open Boundaries

Every original-game claim in this article is bound to the pinned USA retail ROM (`SHA-256: 9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`) and `ShiningForceCentral/SF2DISASM` commit `c834c652b6862bc5679fd7f69a38a7093206efc6`. Comparative statements about modern SRPGs and designer lessons are explicitly **Inferred** from observable player-facing mechanics and carry no claim about proprietary third-party code.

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

Remaining 20 grouped emulator questions stay tracked in the [Battle AI runtime question queue](../../../research/battle/battle-ai.md#runtime-question-queue). For remake product boundaries, see [Fidelity and Modernization Boundary](../../contracts/battle/battle-ai-decision.md#fidelity-and-modernization-boundary) and the [Per-Battle Tactical Design Index](../analyses/battle-design-index.md).

[简体中文版](../../zh-CN/synthesis/themes/srpg-ai-evolution.md) · [Remake Design Map](../../design-map.md) · [Tactical Battle Loop](tactical-battle-loop.md)
