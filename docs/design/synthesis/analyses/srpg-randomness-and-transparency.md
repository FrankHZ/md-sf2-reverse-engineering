# L2 Analysis · Randomness and Information Transparency: From "Black-Box Gambling" to Predictable Risk

**Why does missing a single axe swing in 1993 *Shining Force II* feel like stepping off a cliff in the dark, while missing a displayed `95%` shot in a modern strategy RPG feels like the game cheated you—and why do some modern tactical games delete hit dice altogether?**

Every strategy RPG negotiates a contract with the player over **uncertainty**: how many dice sit inside a turn, and how much of that math the interface reveals before you press Confirm. Opening the complete 68000 RNG and battle-math call chains of USA *Shining Force II* in [Randomness Streams and Combat Variance Dissection](../themes/randomness-and-combat-variance.md) reveals an astonishingly dense web of hidden rolls—from randomized round initiative and categorical dodge tables to invisible prowess tiers and an overstated terrain-defense readout. Tracing how thirty years of modern SRPGs reshaped that exact boundary exposes one of the sharpest design evolutions in tactical games: **the journey from opaque "black-box gambling" to transparent, predictable, and psychologically managed risk.**

This companion **Inferred** design analysis builds directly on the **Confirmed** mechanical reference in [Randomness Streams and Combat Variance Dissection](../themes/randomness-and-combat-variance.md) and [Battle Numbers](../themes/battle-numbers.md). Rather than repeating raw RNG tables, it explains why 1993 combat behaved as a black box, how modern SRPGs moved through three distinct transparency tiers, what each tier sacrifices, and which RNG engineering traps still recur today.

## 1. Why 1993 Tactical Combat Acted Like "Black-Box Gambling"

Consider the opening skirmish on the road to Yeel in [Battle02 First Contact](battle02-first-contact.md) and [Battle Numbers](../themes/battle-numbers.md#worked-example-1-battle02-plains-vs-path-survival-inferred-from-confirmed-rules). Jaha steps up to strike a Huge Rat. Even in a tiny early battle with no spells or status ailments yet, three independent layers of hidden variance stack on top of one another under a minimal 1993 UI ([original UI boundary](../themes/randomness-and-combat-variance.md#3-original-battle-ui-visible-vs-hidden-information-boundary)):

1. **Hidden, re-rolled round initiative:** Every round rebuilds `BATTLE_TURN_ORDER` from `AGI + RNG(spread) - RNG(spread) + RNG(3) - 1` ([turn-order variance](../themes/randomness-and-combat-variance.md#21-round-turn-order-initiative-variance), **Confirmed** in `sf2-turn-order-boundaries-v1`, `tests/fixtures/h3/turn-order-boundaries-v1.json`). Players see raw `AGI`, never the sorted round queue. Sarah (`AGI 5`) can act before the Huge Rat (`AGI 7`) on a `6–6` tie in round 2—and then fall behind it in round 3, letting two bites land consecutively with zero healing window between them.
2. **Stacked, unpreviewed combat dice:** Before confirming Attack, there is no combat forecast window and no hit, critical, double, or counter percentage anywhere on `MemberScreen` or the target card. Once inside `WriteBattlesceneScript`, one physical strike can traverse up to eight ordered rolls on `RANDOM_SEED` ([physical attack chain](../themes/randomness-and-combat-variance.md#22-physical-attack-chain-inaction-dodge-critical-spread-curse-follow-ups)): pre-attack curse/stun inaction (`1/4`), `MMNK`/`RBT` special-critical flag (`1/16`, rolled before dodge), categorical dodge (`0% / 3.125% / 12.5% / 50%`—where **AGI has zero effect on evasion**, surprising players used to AGI-based dodge), hidden critical or ailment prowess procs (up to `1/4`), two-roll downward damage spread (`max(d - rng1 - rng2, 1)`), MP-drain ailment or ally curse backlash (`1/2`), double attack (up to `1/4`), and counterattack (up to `1/4`). Spell casters likewise face invisible 2-bit elemental/status resistance tiers (`0..3`) where `SLEEP`/`MUDDLE 2`/`DESOUL`/`DISPEL` succeed at `37.5% / 25% / 12.5% / 0%`, while `SLOW` on a fresh setting-`0` target jumps straight to `100%` ([spell & status rolls](../themes/randomness-and-combat-variance.md#23-spells-status-thresholds-and-after-turn-expiry)).
3. **Even visible UI values are masked or diverge from actual math:** One of the few combat defense numbers shown on screen—`LandEffectWindow` (`LAND EFFECT 0% / 15% / 30%`)—computes its display via `mulu.w #15,d0`, whereas `calculatedamage.asm` scales damage by `256/256`, `230/256` (**≈10.2%** reduction), and `205/256` (**≈19.9%** reduction) (**Confirmed** in `sf2-physical-damage-land-archer-v1`, `tests/fixtures/h3/physical-damage-v1.json`). Relying on the displayed `30%` on a `20`-gap hit predicts `14` damage when actual pre-spread damage is `16`. Even `MemberScreen` masks enemy `LV`/`EXP` as `N/A`, renders stats `>= 100` as `??`, and strips `AGI` bit 7 (`$7F` mask).

**Inferred** experiential consequence: under this opaque multi-roll model, players cannot optimize down to exact 1-HP breakpoints from the UI alone. Instead, rational play shifts toward **wide survival buffers**—moving in cohesive packs, keeping Bowie safely above lethal thresholds, and treating unexpected dodges, criticals, or double attacks as battlefield weather rather than calculable tactics.

## 2. Three Stages of Information Transparency Across 30 Years

Comparing USA *Shining Force II*'s **Confirmed** 1993 mechanisms against modern SRPGs (*Fire Emblem* modern entries, *XCOM*, *Triangle Strategy*, *Sword of Convallaria*, *Into the Breach*, *Tactical Breach Wizards*) is an **Inferred** comparative design synthesis grounded strictly in publicly observable interfaces and gameplay rules, never assuming access to proprietary third-party code.

```mermaid
flowchart LR
    subgraph S1["Stage 1: 1993 Black-Box 1RN (SF2)"]
        A1["No Forecast / No Turn Bar"] --> A2["Raw 1RN Multi-Roll Chains"]
        A2 --> A3["Hidden Resistance, Prowess & Overstated Land %"]
    end
    subgraph S2["Stage 2: Predictable Risk (Fire Emblem / XCOM / Triangle Strategy)"]
        B1["Combat Forecast & Visible Turn Timeline"] --> B2["Explicit Hit/Crit % + Smoothed Curves or Grazing"]
        B2 --> B3["Limited Rewind / Backtrack Safety Net"]
    end
    subgraph S3["Stage 3: Deterministic Tactics (Into the Breach / Tactical Breach Wizards)"]
        C1["Full Enemy-Intent Telegraphs"] --> C2["Zero Combat Hit or Damage RNG"]
        C2 --> C3["Unlimited Turn Rehearsal / Spatial Puzzle"]
    end
    S1 -. "Reveal math & queue" .-> S2
    S2 -. "Remove combat dice" .-> S3
```

### 2.1 Stage 1: Opaque State and Raw Single-Roll Variance (1993 SF2)

In 1993 SF2, almost every combat probability is a single uniform draw (`1RN`: `RNG(32) == 0`, `RNG(8) >= 5 + setting`, `RNG(4) == 0`) evaluated behind the curtain after Confirm. The main exceptions that smooth variance are **triangular two-roll sums**—used for physical/spell downward damage spread (`-rng1 - rng2`), turn-order agility spread (`+rng1 - rng2`), and level-up stat gains (`+rng1 - rng2`). Notably, level-up progression already includes a **Confirmed** anti-collapse floor: `CalculateStatGain`'s **`+1` minimum-stat pity bonus** whenever randomized growth falls below the curve's expected minimum ([level-up pity](../themes/randomness-and-combat-variance.md#24-rewards-item-breakage-ai-rolls-and-level-up-pity)). Combat itself, however, has no forecast, no turn bar, and no undo once submitted.

### 2.2 Stage 2: Predictable Risk—Forecasts, Timelines, Smoothed Odds, and Rewinds

Over the next two decades, mainstream SRPGs kept randomness alive while systematically dismantling the black box (**Inferred** from observable systems):

- **Pre-commit combat forecasts and turn timelines:** Modern *Fire Emblem* displays exact projected HP change, Hit%, Crit%, and follow-up strike count before confirmation; *Triangle Strategy* and *Sword of Convallaria* expose the full turn-order timeline bar along the screen edge so players can see—and manipulate with speed/delay skills—whether a healer acts before the enemy's second hit.
- **Psychological RNG massaging and partial hits:** Showing raw `1RN` percentages exposed a sharp human-psychology problem: players intuitively treat `90%` as "almost certain" and experience a `10%` miss as unfair. Modern *Fire Emblem* entries are widely observed and community-documented to skew displayed hit rates via two-roll averaging (making high displayed odds like `85%–95%` land more often than raw 1RN while very low odds miss more often), and modern tactical games like *XCOM* or graze-based SRPGs soften binary all-or-nothing misses through cover gradients, guaranteed abilities, or partial grazing damage.
- **Bounded rewind mechanics:** Features such as *Fire Emblem*'s Mila's Turnwheel / Divine Pulse and *Sword of Convallaria*'s Backtrack give players limited charges per battle to step back a turn. **Inferred** role: rewinds let designers keep sharp, high-stakes combat variance (including lethal criticals and rare misses) without forcing players to replay 40 minutes of a map over a single `3%` tail event.

### 2.3 Stage 3: Zero-RNG Deterministic Telegraphing

A third wave of modern tactical games—epitomized by *Into the Breach* and *Tactical Breach Wizards*—pushed transparency to its logical endpoint (**Inferred** from observable rules): **remove combat hit, dodge, critical, and initiative dice completely.** Every attack deals exact displayed damage, every push vector resolves deterministically, enemy actions are telegraphed a full turn in advance, and rehearsal/undo turns each round into a crisp combinatorial puzzle. Uncertainty does not disappear—it migrates from **post-commit dice** to **between-turn board state and enemy spawn variety**.

## 3. The Hidden Cost of Both Extremes: Trade-Offs Across the Spectrum

Neither black-box randomness nor zero-RNG determinism is universally superior. **Inferred** across all three stages, every step toward transparency buys player agency at a concrete experiential cost:

| Dimension | Stage 1: SF2 (1993, **Confirmed**) | Stage 2: Predictable Risk (**Inferred**) | Stage 3: Deterministic Tactics (**Inferred**) | Core Design Trade-Off |
| --- | --- | --- | --- | --- |
| **Combat Forecast** | None; `LandEffectWindow` displays `15%/30%` vs `~10.2%/19.9%` actual | Full pre-confirm HP / Hit% / Crit% / follow-up preview | Exact guaranteed HP, push, and chain-reaction preview | Forecast math enables tight 1-HP plays, but shifts mental focus from battlefield feel to spreadsheet checking. |
| **Turn Order** | Re-rolled every round (`AGI` spread); queue hidden | Visible timeline bar with predictable speed/delay shifts | Fixed alternating Player Phase / Enemy Phase | Visible timelines eliminate "healer randomly went late" frustration, but remove chaotic round-boundary surprises. |
| **Hit & Crit Rolls** | Hidden raw `1RN` dodge (`0–50%`), crit/double/counter (`3.125%–25%`), 2-roll downward spread | Visible % often paired with smoothed hit curves, grazing, or guaranteed skills | Zero combat hit/crit rolls (exact deterministic outcomes) | Visible raw `1RN` triggers `"95% miss feels rigged"` outrage; zero RNG kills lucky-crit / miracle-dodge war stories. |
| **Tail-Risk Safety Net** | No in-battle undo/rewind (Bowie falling ends the battle, halves gold, and restarts from egress while keeping earned EXP; only `EGRESS`/`Angel Wing` offers tactical retreat) | Limited rewind charges per battle (Turnwheel / Backtrack) | Turn reset or unlimited single-turn move rehearsal | Rewinds prevent rage-quits from tail events, yet soften permadeath tension and reduce commitment weight. |
| **Long-Term Growth** | Randomized 2-roll stat gain + `+1` expected-minimum pity floor | Random growth, fixed-growth mode option, or deterministic class templates | Deterministic upgrade trees / fixed unit loadouts | Random growth with pity creates unique playthrough rosters; fixed growth ensures balanced late-game tuning. |

Two recurring design pitfalls sit directly on this spectrum:

- **The "Visible Raw 1RN" Trap:** Simply bolting a Hit% number onto an unsmoothed 1993-style binary roll often *worsens* player perception compared to hiding it. When a player sees `96%` and misses twice in one evening, loss aversion makes the RNG feel broken even when the code is mathematically unbiased.
- **The "Exhaustive Puzzle" Trap:** Eliminating all combat variance removes unfair losses, yet can induce **analysis paralysis** on large 12-vs-20 campaign maps—when a perfect zero-loss turn is mathematically provable, many players feel compelled to hunt for it for ten minutes every round instead of playing briskly through a long RPG campaign.

## 4. Four RNG Engineering Anti-Patterns Exposed by SF2's 68000 Source

Beyond player-facing design, the seven source-confirmed quirks documented in [Randomness Streams and Combat Variance Dissection §4](../themes/randomness-and-combat-variance.md#4-source-confirmed-rng-quirks-and-determinism-traps) reveal **four recurring RNG engineering anti-patterns** (**Inferred** engineering takeaways):

1. **Forecast / Display Formula Drift:** `landeffectwindow.asm` computes display numbers with `mulu.w #15,d0` (`0% / 15% / 30%`) while `calculatedamage.asm` runs `256 / 230 / 205` divided by `256` (`0% / ~10.2% / ~19.9%`). Whenever UI previews re-implement combat math instead of calling the exact same calculation service as resolution, players lose trust in the forecast.
2. **Hidden Consumption and Cross-Stream Contamination:** In SF2, `GenerateRandomNumber(0)` still advances `RANDOM_SEED` during low-AGI turn sorting, `dropenemyitem.asm` still consumes `RNG(32)` for already-dropped rare weapons, and `symbol_wait1`, `@wait2`, and `ExecuteDiamondMenu` overwrite the high byte of `RANDOM_SEED_COPY` with `GenerateRandomNumber(256)` (**Confirmed** in `sf2-random-services-matrix-runtime-v1`, `tests/fixtures/h3/random-services-v1.json`). On original hardware, text-wait and diamond-menu VInt polling cadence can therefore perturb both streams. Modern tactical engines should strictly separate cosmetic/UI randomness, AI thinking streams, and combat resolution streams—and persist exact RNG state across battle Suspend/Continue saves.
3. **Bit-Packing & Comment Blind Spots:** `processafterturneffects.asm` comments claim `1/4, 1/3, 1/2` early wake-up odds while the actual bit-masked draw yields **`1/3, 1/2, 100%`**; `GenerateRandomNumberUnderD6` comments claim lower bound `2` while code admits `0..range-1` and can spin 57 retries; `AGI 127` wraps signed to `-121` in turn order; and `INCREASE_DOUBLE` on `Ninja Katana` accidentally wipes `NINJ`'s counter prowess bits (`0x94 → 0x24`). Never derive probabilities by masking raw packed bitfields or trust comments over unit-tested mathematical specs.
4. **Silent Dead Branches Around Rare Rewards:** `dropenemyitem.asm` jumps unconditionally past a dead `j_IsBattleUpgradable` + `RNG(3)` branch, and two RNG services (`WaitForRandomValueToMatch`, `GenerateRandomValueUnsigned`) sit unused in normal gameplay. Unreachable reward or RNG code creates misleading audits and hidden traps during balance patches.

## 5. Seven Working Principles for Modern SRPG Risk and Transparency Design

**Inferred** synthesis for game designers and combat programmers choosing where their tactical RPG should sit on the randomness spectrum:

1. **Match your transparency tier to battle scale:** Compact 3-vs-5 skirmishes thrive on Stage 3 deterministic puzzles; sprawling 12-vs-20 RPG campaigns usually pace better in Stage 2 (transparent forecasts + bounded variance) so every turn does not stall into exhaustive search.
2. **Drive UI previews and combat resolution from a single shared math path:** Never duplicate terrain, resistance, or damage formulas in UI code (avoiding SF2's `15%/30%` vs `10.2%/19.9%` split).
3. **Expose every stat that materially changes survival:** If elemental resistance, dodge tiers, or critical/counter rates can decide whether a unit lives, surface them cleanly on inspection cards and combat forecasts rather than burying them in hidden bytes.
4. **Budget variance deliberately—avoid stacking five silent dice on one swing:** When hit, crit, damage spread, double, counter, and initiative all swing independently on raw 1RN, tail outcomes explode; anchor at least one axis (such as deterministic turn order or narrow damage spread) so player planning retains leverage.
5. **Pair high-variance combat with psychological smoothing or a safety net:** If you display `1RN` percentages and lethal criticals, either use smoothed hit curves/grazing or provide limited battle rewinds so rare `3%` outliers do not punish players with 40-minute resets.
6. **Keep progression pity floors whenever growth is randomized:** SF2's `+1` expected-minimum level-up pity is a timeless low-cost guardrail—it preserves roster variety across playthroughs while preventing a key hero from getting permanently stat-screwed.
7. **Isolate RNG streams and unit-test statistical distributions directly:** Keep UI/menu/audio randomness completely separate from combat RNG, avoid consuming draws on no-op or range-0 paths, and run automated distribution checks on every hit/crit/recovery formula rather than trusting comments.

## 6. Evidence Boundary and Reference Map

This essay strictly separates **Confirmed** original SF2 mechanisms from **Inferred** comparative design analysis:

| Scope in this essay | Evidence level | Owning authority | Open boundary (**Unknown**) |
| --- | --- | --- | --- |
| SF2 dual PRNG formulas, 131/26/6 call inventory, dodge/crit/spread/status/after-turn/EXP/drop/pity rules, UI windows & `mulu.w #15` readout, and 7 RNG quirks | **Confirmed** (pinned USA ROM + `SF2DISASM` `c834c652b6862bc5679fd7f69a38a7093206efc6`) | [Randomness Streams & Combat Variance](../themes/randomness-and-combat-variance.md) · [Battle Numbers](../themes/battle-numbers.md) · [Randomness Contract](../../contracts/system/randomness.md) · [Physical Combat Contract](../../contracts/battle/combat-resolution.md) · [Spell Resolution Contract](../../contracts/battle/spell-resolution.md) · [Level-Up Contract](../../contracts/party/level-up.md) | Full natural-play caller timing, cross-caller seed-copy lifetime, and unexercised critical/item-break runtime branches |
| Bounded runtime RNG, turn-order wrap, physical land-effect & seed-copy observations | **Confirmed** (bounded H3 runtime) | `sf2-rng-generate-random-number-v1` (`tests/fixtures/h3/rng-v1.json`) · `sf2-random-services-matrix-runtime-v1` (`tests/fixtures/h3/random-services-v1.json`) · `sf2-turn-order-boundaries-v1` (`tests/fixtures/h3/turn-order-boundaries-v1.json`) · `sf2-physical-damage-land-archer-v1` (`tests/fixtures/h3/physical-damage-v1.json`) | Multi-turn natural campaign RNG trajectories and text-wait / diamond-menu VInt polling cadence |
| Three-stage transparency framework, modern SRPG comparisons, trade-off matrix, 4 RNG engineering anti-patterns, and 7 working principles | **Inferred** (comparative design synthesis from publicly observable mechanics) | This document (L2 design analysis) | Closed-source internal implementations of modern SRPGs and unverified original 1993 developer intent |

[简体中文版](../../zh-CN/synthesis/analyses/srpg-randomness-and-transparency.md) · [Randomness Streams & Combat Variance](../themes/randomness-and-combat-variance.md) · [Battle Numbers](../themes/battle-numbers.md) · [Remake Design Map](../../design-map.md)
