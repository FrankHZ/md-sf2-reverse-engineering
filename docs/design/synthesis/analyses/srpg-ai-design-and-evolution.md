# L2 Analysis · The Truth About Tactical RPG AI: 30 Years of Design Evolution from Shining Force II

**Why does a 1993 Mega Drive battle with zero lookahead search still feel tense, rhythmic, and alive—while dropping an optimal minimax AI into a modern strategy RPG usually makes the game miserable to play?**

For thirty years, players and even developers have casually praised memorable tactical encounters as having "smart AI." Yet when we opened the complete 68000 AI subtree of USA *Shining Force II* in [Battle AI Mechanism Dissection](../themes/battle-ai-mechanics.md), we found no minimax tree, no multi-turn planner, and no squad-level cooperation anywhere in its 5,991 lines of assembly. What we found instead exposes a foundational law of strategy RPG design that has survived three decades of hardware revolutions: **tactical tension is carried primarily by spatial encounter choreography, intentional AI throttling, and readable player contracts—not by deep artificial intelligence.**

This companion **Inferred** design analysis builds directly on the **Confirmed** mechanical reference in [Battle AI Mechanism Dissection](../themes/battle-ai-mechanics.md). Rather than repeating raw tables and instruction lists, it examines *why* *Shining Force II*'s 1993 architecture worked, *how* modern SRPGs evolved each of its pillars over the next thirty years, *what design costs* came with modernization, and *which engineering failure modes* still repeat today.

## 1. The Illusion of "Smart AI": Encounter Pacing Is Spatial Choreography

When a player remembers an enemy squad holding a bridge, baiting an overextended vanguard, or springing a second-act counterattack, the instinct is to credit the enemy brain. In *Shining Force II*, the **Confirmed** 45-battle census tells a very different story ([activation and staging census](../themes/battle-ai-mechanics.md#2-activation-staging-and-formation-rules)):

- **95.6% of all battles (43 / 45)** control encounter pacing through either spatial trigger polygons (40 battles, 133 triangles/quadrilaterals) or `SWARM` kill-count gates (Battles 16, 20, and 22). Only two fights in the entire campaign—Battle 02 (Road to Yeel) and Battle 39 (Ancient Shrine approach)—declare neither trigger polygons nor `SWARM` gates, leaving all placed enemies immediately active (`15/15`, still governed by their commandsets and move orders).
- **More than half of all enemies in the game (321 / 627, or 51.2%)** are held back at battle start by a region trigger or a `SWARM` threshold.
- **Half of all enemies (312 / 627, or 49.8%)** carry explicit movement orders (`FOLLOW_ENEMY`, `FOLLOW_TARGET`, or `MOVE_TO` an anchor point), and **79.9% (501 / 627)** share just four simple attacker/sentry commandsets (`ATTACKER1/2/3` and `SENTRY`).

Look at **Battle 01 (Ancient Tower)**, the player's very first encounter ([Battle 01 polygons](../themes/battle-ai-mechanics.md#21-ai-trigger-polygons-with-battle-01-example)). Every one of the six Gizmos has identical stats—5 HP, 7 ATT, 5 DEF, 5 AGI, 5 MOV, hovering—and no spells or items. Nothing in their combat brain distinguishes them. Yet **three overlapping quadrilaterals** over the tower floor partition them into distinct wake-up groups: the west diagonal wedge wakes 1 Gizmo, the east diagonal wedge wakes 2, and the northern horizontal cutoff (`y <= 12`) wakes the back 3, with center tile `(8,12)` tripping all three simultaneously (**Confirmed** in controlled runtime fixture `sf2-battle01-region-activation-v1`, `tests/fixtures/h3/battle01-region-activation-v1.json`). **Inferred:** purely through overlapping spatial regions, six identical starter Gizmos function in play like a silent tutorial on flank pulling versus reckless center rushes.

Two subtle illusion techniques complete the choreography without requiring any multi-agent planner:

1. **Standby patrol jitter makes waiting guards feel inhabited:** Instead of freezing inactive enemies like statues, SF2's standby routine lets **41.5% (125 / 301)** of region-gated enemies pace a few tiles around their starting post on a 5/8 random roll while keeping their action locked to `STAY` ([standby patrol](../themes/battle-ai-mechanics.md#22-standby-patrol-before-activation)). **Inferred:** the player sees guards shifting restlessly on patrol and reads living vigilance—even though the AI has not yet entered combat logic.
2. **Temporary terrain carving fakes disciplined formations:** How do you keep a boss on its throne or a bodyguard beside a healer without writing squad-coordination AI? SF2's `block-and-carve` mode ([temporary terrain carving](../themes/battle-ai-mechanics.md#24-move-orders-and-temporary-terrain-carving)) paints temporary obstruction bits (bits 6–7) across the **entire 48×48 map**, carves out a tiny 13-tile Manhattan bubble (rings 0–2, expanded to 41 tiles when pursuing a recorded target) around the anchor, runs the ordinary single-unit pathfinder inside that bubble, and erases the invisible walls on exit. **Inferred** takeaway: to the player, the boss appears to hold its post and refuse the bait; under the hood, the rest of the map simply ceased to exist for the duration of a single pathfinding call.

## 2. Why Good Tactical AI Must Intentionally Hold Back: The 86% Difficulty Switch

If spatial triggers carry macro pacing, what separates a fair tactical skirmish from an infuriating dogpile once combat begins? Here *Shining Force II* reveals its sharpest micro-design insight: **good SRPG AI is an asymmetric sparring partner, not a chess engine.**

On a small tactical grid where enemy units outnumber the party—or where losing the protagonist (Bowie) ends the battle immediately—an AI that plays "optimally" quickly converges on one strategy: ignore tanks, gang up on the healer or the most fragile caster, and force a game-over reset on turn 2. That AI is *smarter*, yet it destroys the tactical fantasy of frontlines, flanking, and recovery windows.

Look at how SF2 solved this problem in 1993 ([4×4 difficulty matrix](../themes/battle-ai-mechanics.md#33-the-44-difficulty-and-activation-script-matrix)):

- **86.0% of all placed enemies (539 / 627)** share a single activation column (`PRIORITYMOD_2`, Column 2, which AI-controlled allies also force).
- On **Normal (`0`)**, those 86.0% of enemies route to **Script 3**: for each candidate target, the AI draws `RNG(3)`—only a 1/3 chance evaluates lethality, while **2/3 of the time** it scores purely by `max(19 - 2 × movementCost, 1)`, targeting whoever has the lowest movement cost, with zero repeat-target memory and zero low-HP bonus.
- On **Hard (`1`)**, enemy base ATT stays identical to Normal (the same single `floor(5a/4)` pass). Instead, Column 2 switches from **Script 3 → Script 1**, shifting **86.0% of the campaign's enemies** (and AI-controlled allies) from randomized proximity scoring to deterministic lethal finishing (`+15`) and repeat-target focus (`+2`).

**Inferred** design significance: functionally, SF2's `Normal → Hard` step behaves like a difficulty dial thirty years ahead of its time—leaving enemy base ATT untouched while throttling **how reliably the AI punishes low-HP exposure**.

Even more revealing is the accidental experiment created by SF2's double-`beq` defect in `AdjustEnemyBaseAttForDifficulty` ([difficulty ATT root cause](../themes/battle-ai-mechanics.md#33-the-44-difficulty-and-activation-script-matrix)):
- **Super (`2`)** collapses all four columns to **Script 2** (full wounded focus-fire: `+15` lethal, `+2` repeat, `+1` at `<= 1/3` current HP, `+1` at `<= 1/5` max HP) **and** applies `floor(5a/4)` base ATT **twice** (`~1.56×` before gear).
- **Ouch (`3`)** collapses all four columns to the **exact same Script 2 brain**, yet falls back to the **single `floor(5a/4)` base ATT pass** (`~1.25×` before gear).

Comparing `Hard`, `Ouch`, and `Super` exposes a real structural law of SRPG difficulty design: **pure AI-intelligence scaling hits a ceiling fast.** Once `Hard` and `Ouch` already make enemies consistently finish wounded units and focus-fire, making a grid battle harder still requires either tighter encounter stats (`Super`), additional enemy abilities, or stricter objective pressure.

A parallel mechanism sits inside SF2's attack-category roll ([dual RNG selection](../themes/battle-ai-mechanics.md#35-action-category-rng-aqua-1-bypass-and-tie-breaking), **Confirmed** across all 14 runtime cases of `sf2-battle-ai-action-choice-runtime-v1`, `tests/fixtures/h3/battle-ai-action-choice-v1.json`). When both physical attacks and ordinary spells are reachable, SF2 rolls `RNG(6)` for a **4:2 physical-to-spell split**, while bypassing that roll specifically for `AQUA 1` (`0x0028`, matching `KRAKEN_HEAD`). Separately, candidate scoring uses fast deterministic potential damage rather than calling real dodge/crit/variance resolution ([potential-damage scoring](../themes/battle-ai-mechanics.md#32-potential-damage-scoring-vs-real-combat-formulas)). **Inferred** effect: in play, the 4:2 split keeps enemy spellcasters alternating melee and magic instead of spamming spells every turn while preserving `KRAKEN_HEAD`'s signature breath, and decoupled scoring keeps target evaluation fast and noise-free.

## 3. From Opaque Scripts to Readable Contracts: 30 Years of SRPG Evolution

Comparing *Shining Force II*'s **Confirmed** 1993 architecture against modern strategy RPGs (*Fire Emblem* modern entries, *Triangle Strategy*, *Into the Breach*, *XCOM*, *Sword of Convallaria*) is an **Inferred** comparative design synthesis grounded strictly in publicly observable player-facing mechanics—never assuming access to closed-source third-party internals.

```mermaid
flowchart LR
    subgraph SF2["1993 SF2 Architecture (Opaque Scripting)"]
        S1["Invisible Trigger Polygons & SWARM"] --> S2["First-Success Commandsets & 4 Priority Scripts"]
        S2 --> S3["Hidden Scoring, Dual RNG & Hardcoded Boss Bypasses"]
    end
    subgraph MOD["Modern SRPG Paradigm (Legible Tactical Contracts)"]
        M1["Visible Danger Zones, Pod Sightlines & Spawn Telegraphs"] --> M2["Composable 1-Ply Utility AI & Role Leashes"]
        M2 --> M3["Intent Arrows / Telegraphs, Data-Driven Boss Phases & Systemic Friendly Fire"]
    end
    S1 -. "Spatial transparency" .-> M1
    S2 -. "Data-driven weights" .-> M2
    S3 -. "Counter-playable intent" .-> M3
```

Almost every pillar SF2 pioneered survived the next three decades. What transformed—and what created the deepest modern design trade-offs—was the shift from **opaque battlefield scripting** to **player-legible tactical contracts**:

### 3.1 From Invisible Polygons to Transparent Aggro Boundaries

SF2 hid its 133 trigger polygons completely from the player. Discovering whether step `(8,12)` in Battle 01 wakes one Gizmo or six required intuition, scouting, or replay memory. Modern SRPGs moved decisively toward **spatial transparency**: red global and per-unit danger overlays in modern *Fire Emblem*, explicit pod sightline activation in *XCOM*, and danger tiles plus turn-ahead reinforcement markers in *Sword of Convallaria*.

- **What players gained:** movement planning became a fair, inspectable decision rather than trial-and-error map memorization.
- **The hidden design cost:** once players can read every threat boundary at a glance, invisible ambushes vanish. Modern designers have to manufacture urgency through **explicit turn limits, split side objectives, shrinking safe zones, or telegraphed reinforcement waves** instead of relying on surprise trigger lines.

### 3.2 From Hidden Scoring and RNG Hesitation to Telegraphed Intent

In SF2, hidden potential-damage math, Script 3's `RNG(3)` split, and `RNG(6)`'s 4:2 melee-vs-spell roll leave an enemy's exact turn choice opaque to the player until execution. **Inferred** comparative shift: modern SRPGs diverged along a spectrum of **intent legibility**:
- **Targeting previews** (modern *Fire Emblem* attack arrows during movement preview) show *who* an enemy plans to threaten if you stop on a given tile.
- **Full deterministic telegraphs** (*Into the Breach*) reveal the exact tile, damage, and push vector of every enemy action a full turn ahead—turning the enemy AI from a hidden opponent into a readable puzzle board.

- **What players gained:** crisp, high-agency counterplay where every defeat feels earned and every clever displacement feels brilliant.
- **The hidden design cost:** pure determinism trades away the **organic battlefield friction** of 1990s SRPGs. In SF2, surviving a chaotic skirmish because a `Master Mage` swung its rod instead of casting `BLAZE 2` (a 4/6 roll) creates messy, memorable war stories; in a fully telegraphed puzzle SRPG, every turn converges toward exact arithmetic optimization.

### 3.3 From First-Success Cascades to Utility AI—Yet Still Shallow 1-Ply

SF2's commandset loop ("try `HEAL`, else `SUPPORT`, else `ATTACK`, else `MOVE`, else `STAY`") was fast and legible to 1993 programmers, yet brittle: six of its 16 commandsets went unused (`0 / 627`), and adding nuanced trade-offs (e.g., "skip a weak heal if you can finish an enemy caster") required duplicating entire commandset variants.

Modern SRPGs largely replaced rigid cascades with **composable Utility AI** (scoring each reachable `(tile, action, target)` pair by weighted factors—lethality, knockback/hazard kills, flanking bonuses, debuff synergy, healer triage—and choosing the highest score) and replaced terrain-bit hacking (`block-and-carve`) with first-class **influence maps and tether radii**.

Yet notice what *did not* change: **modern SRPGs still rarely use deep multi-turn search trees.** Aside from narrow 2-unit combo checks (e.g., debuff before burst, or move out of an ally's lane), shallow 1-ply scoring remains king—reflecting the same tactical constraint exposed by SF2's Normal-mode Column 2 Script 3: a deeper search tree makes enemies feel inhumanly cruel rather than dramatically fun.

### 3.4 From Accidental Quirks to Systemic Mechanics

Nothing illustrates the thirty-year shift better than **friendly fire**. In SF2 Battles 36 and 43, `Prism Flower` (`93`) and `Zeon Guard` (`38`) can blast their own allies without any player-facing telegraph—a mechanical side effect of `ProcessLineAttackerAi` building an **ally-only** occupancy map while `DetermineTargetsByAction` rebuilds the beam with **all combatants** ([special-attacker rules](../themes/battle-ai-mechanics.md#34-healing-support-and-special-attacker-rules)). Likewise, `Burst Rock` (`32`), `Kraken` custom move costs, and `Healing Rain`'s enemy-slot-0 gate were wired directly into the core AI routines.

Modern SRPGs inverted both patterns:
- Boss exceptions moved out of core engine switches into **data-driven boss phase state machines** with explicit UI telegraphs.
- Enemy friendly fire and knockback collisions—an accidental quirk in 1993—became the **central player weapon** in games like *Into the Breach* and *Sword of Convallaria*, where baiting or shoving an enemy into its own teammate's line of fire is peak tactical expression.

### 3.5 Six-Pillar Evolution and Trade-Off Summary

| Design Pillar | 1993 SF2 Baseline (**Confirmed**) | Modern SRPG Direction (**Inferred** / Observable) | Kept vs. Changed | Design Cost of Modernization |
| --- | --- | --- | --- | --- |
| **1. Encounter Pacing** | 133 invisible trigger polygons (40/45 battles) + 3 `SWARM` battles; 51.2% enemies wait | Visible danger overlays, pod sightlines, explicit reinforcement markers | **Kept:** staged waves carry pacing. **Changed:** invisible bounds became inspectable UI. | Loses surprise ambushes; requires turn clocks or split objectives to sustain urgency. |
| **2. Decision Readability** | Hidden scoring + `RNG(3)` drift + `RNG(6)` 4:2 melee/spell roll | Targeting arrows and full turn-ahead enemy intent telegraphs | **Kept:** fast 1-ply evaluation. **Changed:** hidden dice gave way to counter-playable intent. | Turns messy war-story drama into exact puzzle arithmetic; loses organic friction. |
| **3. Micro AI Engine** | Rigid first-success commandset cascades (`6/16` unused) + 4 scripts | Weighted Utility AI combining lethality, hazards, flanking, and triage | **Kept:** decoupled fast scoring, no deep minimax. **Changed:** extensible data weights. | Over-optimized Utility AI feels unfair; designers must still intentionally throttle lower difficulties. |
| **4. Difficulty Ladders** | `Hard` flips 86% of enemies (`Script 3 → 1`) with identical base ATT; `Super` applies `5/4` base ATT twice | Multi-axis ladders: tighter focus-fire + enemy skills/passives + tighter objectives | **Kept:** behavioral difficulty beats pure HP sponges. **Changed:** visible enemy skills explain *why* Hard is harder. | Pure AI intelligence caps out fast on small grids; high difficulties still need encounter/skill upgrades. |
| **5. Formation Control** | `FOLLOW_ENEMY` / `MOVE_TO` + temporary terrain bits 6–7 (`block-and-carve`) | Influence maps, explicit guard zones, and declarative leash radii | **Kept:** declarative "hold post / escort" tags. **Changed:** clean spatial layers replace terrain-bit hacks. | Soft influence weights can let guards leak off choke points without hard leash caps. |
| **6. Bosses & Gimmicks** | Hardcoded enemy-ID and enemy-slot-0 / spell-slot-0 checks; accidental laser friendly fire | Data-driven boss phase machines and systemic friendly-fire/knockback puzzles | **Kept:** memorable encounters break normal AI rules. **Changed:** reusable telegraphed systems replace one-off switches. | Requires dedicated telegraph UI and content tooling rather than quick one-off code branches. |

## 4. Four Engineering Anti-Patterns That Still Recur 30 Years Later

The seven source-confirmed quirks cataloged in [Battle AI Mechanism Dissection §4](../themes/battle-ai-mechanics.md#4-source-confirmed-implementation-quirks-and-defects) are not quaint 1993 relics. **Inferred** from a software-engineering perspective, they cluster into **four classic anti-patterns** that still ship in modern tactical games under deadline pressure:

1. **Authored-Data / AI-Evaluator Drift:** SF2's enemy data tables assign `ATTACK` and `BOOST 2` to four enemy definitions (`DARK_SOLDIER`, `CHAOS_WARRIOR`, `DEVIL_SOLDIER`, `LESSER_DEMON`), yet `aiCommand_Support` rejects everything except `MUDDLE 2` and `DISPEL 1`—stranding those skills permanently. Similarly, `DetermineBattleactionForAttackAiCommand` compares `ATTACK_COMMAND_SPELL` against `0x0028` without masking level bits, silently excluding `BUBBLING_OOZE`'s `AQUA 2` (`0x68`), while 6 of 16 commandsets go unused. Whenever content tables and AI evaluators evolve in separate silos without automated reachability checks, authored abilities quietly become dead data.
2. **Decision / Execution Split-Brain:** When the AI decides using one rule and combat resolves using another, bizarre edge cases appear. In SF2, laser AI checks allies while laser resolution hits everyone; physical scoring floors to `1` *before* terrain multiplication (yielding `0` predicted damage on a guaranteed `1`-damage hit); and `CountDefeatedEnemies` loops over enemies using the ally subsection length (omitting slots `139..143` in Battle 22). Sharing typed query services across AI and combat eliminates an entire class of silent mismatches.
3. **Storage Layouts Leaking into Decision Math:** Bit-packed bytes saved precious RAM on the Mega Drive, but mixing packed representation with arithmetic caused `DetermineHealingSpellLevel` to shift candidate levels by `5` bits instead of `6` (and forget to mask existing level bits), caused signed-byte priority sums crossing `127` to wrap negative and lose to `1`-point targets, and let an unequipped battle-usable item lacking the AI-use bit (or carrying a non-attack/disallowed use spell) in slot 0 abort `GetNextUsableAttackItem` before scanning slot 1. Modern AI should always score over unpacked, wide-integer, pure-predicate domain queries.
4. **Untested Difficulty & Boundary Invariants:** Two consecutive `beq` instructions in `AdjustEnemyBaseAttForDifficulty` inverted enemy base ATT between `Super` (`~1.56×` before gear) and `Ouch` (`~1.25×` before gear). Elsewhere, a hardcoded `lastTarget == 1` (Sarah) check hijacks the Mage table, standby's move-order branch copies X into both X and Y while allowing coordinate `48` on a `0..47` grid, and quadrant comments invert actual bit polarity. Without invariant unit tests asserting monotonic difficulty curves, grid bounds, and entity-ID independence, bugs survive unnoticed for decades.

## 5. Eight Working Principles for Designing Modern SRPG AI

**Inferred** synthesis for game designers and combat programmers building or auditing a tactical RPG today:

1. **Design the encounter's three-act pacing before tuning target scoring:** Decide what fraction of enemies engage on turns 1–2 versus mid- and late-fight waves (SF2 stages **51.2%** of its army) before spending weeks polishing micro weights.
2. **Commit explicitly to an aggro visibility contract:** Decide upfront whether trigger zones and reinforcement waves are inspectable before movement commits. Hidden triggers suit exploration horror or classic war-story friction; deterministic puzzle SRPGs require transparent threat boundaries.
3. **Make focus-fire strictness your first difficulty dial:** Follow SF2's `Normal → Hard` insight—adjust how reliably enemies confirm kills and focus wounded targets before reaching for raw HP/ATT multipliers.
4. **Keep AI scoring fast, shallow (1-ply), and intentionally fallible where fun demands it:** Decouple evaluation from heavy combat simulation, but cap score arithmetic safely and treat "playing slightly suboptimally on Normal" as a deliberate design feature, not a bug.
5. **Pair soft Utility weights with hard spatial leashes:** Influence maps encourage natural positioning, yet choke-point guards and boss escorts still need declarative leash/guard constraints (the modern descendants of `block-and-carve` and `FOLLOW_ENEMY`) so players cannot trivialize maps by kiting every guard out of formation.
6. **Lint every authored enemy skill against AI reachability in CI:** Fail builds automatically whenever an enemy definition carries a spell, item, or behavior tag that no reachable AI evaluator can legally choose.
7. **Unify decision and resolution queries—or promote asymmetries into telegraphed mechanics:** Never let AI targeting and combat resolution disagree by accident; if an enemy beam or explosion causes friendly fire, telegraph it clearly and let clever players weaponize it.
8. **Write automated invariant tests for difficulty monotonicity, slot-order independence, and degenerate states:** Explicitly test empty target lists, dead follow targets, map edges, large AOE score sums, and all difficulty presets against monotonic expectations.

## 6. Evidence Boundary and Reference Map

This essay separates **Confirmed** original facts from **Inferred** comparative design analysis:

| Scope in this essay | Evidence level | Owning authority | Open boundary (**Unknown**) |
| --- | --- | --- | --- |
| Every SF2 68000 rule, 45-battle / 627-enemy statistic, Battle 01 / 02 / 16 / 20 / 22 / 36 / 38 / 39 / 43 case, and 7 source quirks | **Confirmed** (pinned USA ROM + `SF2DISASM` `c834c652b6862bc5679fd7f69a38a7093206efc6`) | [Battle AI Mechanism Dissection](../themes/battle-ai-mechanics.md) · [Battle AI Research](../../../research/battle/battle-ai.md) · [Battle AI Decision Contract](../../contracts/battle/battle-ai-decision.md) | 20 grouped runtime questions in [Battle AI runtime queue](../../../research/battle/battle-ai.md#runtime-question-queue) and full natural-campaign action frequencies |
| Battle 01 region activation & 14-case attack action-choice runtime results | **Confirmed** (bounded H3 runtime) | `sf2-battle01-region-activation-v1` (`tests/fixtures/h3/battle01-region-activation-v1.json`) · `sf2-battle-ai-action-choice-runtime-v1` (`tests/fixtures/h3/battle-ai-action-choice-v1.json`) | Natural multi-turn Battle 01 routes and unexercised priority `127/128/255` or `15+` cohort edges |
| Modern SRPG evolution comparisons, trade-off readings, engineering anti-patterns, and 8 working principles | **Inferred** (comparative design synthesis from publicly observable mechanics) | This document (L2 design analysis) | Internal closed-source implementations of modern SRPGs and unverified original 1993 developer intent |

[简体中文版](../../zh-CN/synthesis/analyses/srpg-ai-design-and-evolution.md) · [Battle AI Mechanism Dissection](../themes/battle-ai-mechanics.md) · [Remake Design Map](../../design-map.md)
