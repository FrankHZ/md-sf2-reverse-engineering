# Core Battle Numbers and Growth Quick Reference

In the [tactical example](tactical-battle-loop.md), Jaha starts with 9 HP. **Can he still
receive HEAL 1 after two hits?** On plains two ordinary hits from the Huge Rat leave him
at 1 HP. You can calculate that last point exactly. You can also calculate what Sarah can
restore, but her Agility only tells you when she *might* get the chance.

| What do you need to know? | What you can count on |
| --- | --- |
| [Which stats go into the calculation?](#1-base-current-status-and-equipped-stats) | Current ATT and DEF already include equipped gear. Use current HP to judge survival. |
| [How much can a hit cost?](#2-physical-damage-terrain-land-effect-and-follow-ups) | Once you know the kind of hit, calculate the highest damage before allowing for downward spread. |
| [Can a spell change that margin?](#3-spell-damage-elemental-resistance-and-healing) | Resistance changes incoming spell damage. Missing HP limits healing. |
| [Who can move first?](#4-agility-and-turn-order-why-higher-agi-never-guarantees-moving-first) | Compare score ranges. Check ties where they meet. |
| [Will a level save someone?](#5-action-exp-kill-brackets-thresholds-and-level-up) | An award can raise maximum HP. Current HP stays put. |

In the formulas, `floor` rounds down at **each** indicated step. For positive `n`, `RNG(n)`
returns an integer from `0` through `n - 1`. Two calls can give different results.

## 1. Base, current, status, and equipped stats

Read Jaha’s current DEF (7) against the Rat’s current ATT (12). If you have these values,
[go straight to damage](#2-physical-damage-terrain-land-effect-and-follow-ups). If you’re
changing gear or a status, rebuild the affected values first.

| Stat layer | What it holds | Critical rule to avoid double-counting |
| --- | --- | --- |
| **Stored base stats & class defaults** | Stored max HP/MP, base ATT/DEF/AGI, **`MOV_BASE`** (initialized from class load), plus class resistance and prowess | Changed by level-up, promotion, or **permanent growth items** (e.g., Power Water, Running Pimento; [growth items](../../../../remake/docs/domain/permanent-growth-items-design.md#effects-and-feedback)). `InitializeCurrentStats` copies stored `MOV_BASE` to `MOV_CURRENT`, so Running Pimento persists across refreshes (while class load on promotion overwrites `MOV_BASE`). **Base ATT never includes worn weapon ATT.** |
| **Current HP / MP** | Live expendable battle pools | **Untouched** by `LevelUp` and `UpdateCombatantStats`—raising max HP/MP does not heal. |
| **Derived current stats** | Live ATT/DEF/AGI/MOV/resistance/prowess used in battle formulas | Rebuilt from stored bases/class defaults → status modifiers → worn items in carried-slot order. **Do not add weapon ATT again** to an already-refreshed combatant row (e.g., Battle02 reference rows). |

**Confirmed refresh order** ([stat refresh contract](../../contracts/party/level-up.md#confirmed-current-and-derived-stat-refresh) · [ring & refresh rules](../../../../remake/docs/domain/ring-equipment-design.md#original-rules-and-evidence)):

1. Copy stored base ATT, DEF, packed AGI, and `MOV_BASE` (plus class resistance and prowess) to current stats ([pinned base-to-current copy](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/stats/updatecombatantstats.asm#L293-L304)).
2. Apply active status counters independently using integer floor division against the **refreshed
   base stat** (`counter` is `1`, `2`, or `3`, not a boolean):
   - **ATTACK**: `currentATT += floor(baseATT * counter / 8)`
   - **BOOST**: `currentDEF += floor(baseDEF * counter / 8)`, `currentAGI += floor(baseAGI * counter / 8)`
   - **SLOW**: `currentDEF -= floor(baseDEF * counter / 8)`, `currentAGI -= floor(baseAGI * counter / 8)`
   - **STUN**: `currentAGI -= 5`, `currentMOV -= 1`
3. Walk the four inventory slots and apply each equipped item's stat operations **in actual
   carried-slot order**, clamping after each operation—there is **no fixed weapon-then-ring pass**,
   and summing multiple items' deltas is not generally equivalent when an intermediate step hits
   `0` or a cap ([equipment refresh order](../../../../remake/docs/domain/equipment-use-repair-design.md#whole-game-equipment-agreement-2268)).
   When only one item is worn and no intermediate clamp triggers, direct addition matches step-by-step
   refresh: for example, Slade's THIF base `ATT 47 / DEF 39 / AGI 40 / MOV 7` with max
   ATTACK/BOOST/SLOW + STUN + worn Thieve's Dagger (`ATT +17, AGI +5`, single worn item, no clamp
   hit) yields `ATT = 47 + 17 + 17 = 81`, `DEF = 39 + 14 - 14 = 39`, `AGI = 40 + 15 - 15 - 5 + 5 = 40`,
   `MOV = 6`. For allies, worn cursed gear re-applies `CURSE` during refresh; for enemies, item stat
   bonuses still apply while `CURSE` insertion is suppressed ([enemy curse suppression](../../contracts/party/level-up.md#confirmed-enemy-curse-suppression)).

**Limits on increases.** Base and current ATT, DEF and MOV cap at 200. AGI preserves
bit 7 and caps the lower seven bits at 100 for base AGI and 127 for current AGI.
Observed DEF, MOV and AGI decreases stop at zero. Current ATT underflow and untested
helpers remain **Unknown**. [Clamp boundaries](../../contracts/party/level-up.md#confirmed-stat-clamp-boundaries)

## 2. Physical damage, terrain land effect, and follow-ups

**For a fixed kind of hit, budget for zero downward spread.** If the value just before
spread is `d`, the two spread rolls can subtract at most `2 × floor(d / 8)` in total. At `d = 7`
you take exactly 7. At `d = 8` the arithmetic allows 6 through 8. A fighter with 8 HP
can survive some of those hits, but needs **9 HP** to survive all of them.
[Physical damage](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline)

| Step | Formula / rule (integer truncation toward zero) | Scope and boundary |
| --- | --- | --- |
| 1. Dodge | Rolled **before** damage; a dodge skips all damage stages (`RNG(8) == 0` confirmed for ground non-archer vs. hovering target). | **Confirmed** for observed matchups; complete weapon/movetype dodge matrix remains **Unknown** ([dodge step](../../contracts/battle/combat-resolution.md#1-decide-dodge-before-calculating-damage)). |
| 2. Base gap | `damage = max(currentATT - currentDEF, 1)` | Uses already-refreshed current ATT and DEF ([base damage](../../contracts/battle/combat-resolution.md#2-calculate-base-physical-damage-with-integer-arithmetic)). |
| 3. Target land effect | Setting `0` (displayed `0%`): `floor(damage * 256 / 256)`<br>Setting `1` (displayed `15%`): `floor(damage * 230 / 256)`<br>Setting `2` / other (displayed `30%`): `floor(damage * 205 / 256)` | **Do not use displayed `15%` / `30%` as multipliers:** `230/256 ≈ 89.8%` (≈10.2% reduction) and `205/256 ≈ 80.1%` (≈19.9% reduction). Land effect reads the **target's** tile. |
| 4. Anti-air bonus | Flying or hovering target vs. Brass Gunner, Archer, Centaur Archer, or Stealth Archer: `damage += floor(damage / 4)` | Applied **after** land-effect truncation (`79 → floor(79*205/256) = 63 → 63 + floor(63/4) = 78`). |
| 5. Critical hit | Prowess definition 0 on first attack: `RNG(32) == 0` → `damage += floor(damage / 2)` (`78 → 117`). | Other critical definitions and second/counter critical eligibility remain **Unknown** ([critical step](../../contracts/battle/combat-resolution.md#3-apply-the-confirmed-critical-modifier)). |
| 6. Counter halving | Counterattack (attack type 2): `damage = floor(damage / 2)` **before** spread (`10 → 5`). | Applies only to counterattacks ([counter halving](../../contracts/battle/combat-resolution.md#4-apply-counter-half-damage-before-spread)). |
| 7. Downward spread | `range = floor(damage / 8) + 1`. Use that range twice in `max(damage - RNG(range) - RNG(range), 1)`. | Burst Rock skips both draws. Minimum 1 still applies. [Spread](../../contracts/battle/combat-resolution.md#5-apply-the-two-roll-downward-spread) · [Shared minimum](../../contracts/battle/spell-resolution.md#4-reuse-the-common-downward-damage-spread) |

| 8. HP clamp | Temporary HP subtracts final damage clamped at `0`; saved HP restores before persistent command replay (not healing). | Additional spread seeds and runtime lower-bound edges across all physical input ranges remain **Unknown**. |

**What if the calculation hits zero?** A gap of 1 on plains gives `floor(230 / 256) = 0`.
Halving a counter of 1 also gives 0. Both draws at `range = 1` give 0. A landed hit still
does **1 damage** after the final minimum. A dodge skips the calculation entirely.
[Original spread and minimum](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/inflictdamage.asm)

**Count strikes separately.** Resolve the first attack, then a possible second strike
against the remaining HP, then a possible counter. Each checks dodge and damage afresh.
Killing the target on the first hit rules out both follow-ups. Same-side attacks also
exclude both. A muddled attacker can’t double. A sleeping, stunned or out-of-range target
can’t counter. Burst Rock, Kraken Head, Prism Flower and Zeon Guard can’t counter, and
nobody can counter Taros. [Follow-ups](../../contracts/battle/combat-resolution.md#7-construct-follow-up-attacks-in-original-order)

### Worked Example 1: Battle02 plains vs. path survival (**Inferred** from confirmed rules)

Use the [Battle02 party](../../../../remake/reference/inputs/battle01-to-battle02-party.json)
on Normal at first entry, level 1, at full HP and MP with no status effects. Assume
the Huge Rat in slot 131 at `(10,13)` attacks Jaha twice before any
healing. Each attack lands once, with no critical, counter, other damage or stat change.
The gap is `max(12 - 7, 1) = 5`. Both results below are under 8, so neither can roll lower.

| Jaha’s tile | Per hit | HP after two hits | Minimum starting HP to survive both |
| --- | --- | --- | --- |
| Plains `(11,13)` | `floor(5 × 230 / 256) = 4` | `9 → 5 → 1` | **9** |
| Path `(10,12)` | `floor(5 × 256 / 256) = 5` | `9 → 4 → 0` | **11** |

There is **no room for even 1 extra damage** on plains. The natural party after Battle01,
the Rat’s route and target, and the actual rolls remain **Unknown**. [First contact](../analyses/battle02-first-contact.md)

The displayed 15% happens to give the same answer at a gap of 5. Try 25. Plains gives
`floor(25 × 230 / 256) = 22` before spread, while multiplying by 0.85 gives 21. At a gap
of 20, grass (30%) gives `floor(20 × 205 / 256) = 16`, while multiplying by 0.70 gives 14.
Either shortcut can make a lethal hit look survivable.

## 3. Spell damage, elemental resistance, and healing

On plains Jaha needs 8 HP. If Sarah can act within range 0–1, HEAL 1 costs 3 of her
10 MP, restores `min(15, 9 - 1) = 8 HP` and leaves 7 MP. On the path he is already
down. Even HEAL 4 can’t revive him.

For incoming attack spells, start with power and the target’s resistance. The physical
ATT gap and land effect drop out of the calculation. [Spell damage](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| Stage | Attack-spell integer rule | Key caution & owner |
| --- | --- | --- |
| 1. Promotion scaling | If caster class ID `>= 12`: `adjusted = floor(basePower * 5 / 4)` (e.g., `10 → 12`, `18 → 22`). | Unpromoted casters keep `adjusted = basePower` ([caster adjustment](../../contracts/battle/spell-resolution.md#1-resolve-base-power-and-caster-adjustment)). |
| 2. Summon target split | For `DAO`, `APOLLO`, `NEPTUN`, `ATLAS`: `adjusted = floor(adjusted / targetCount)` per target (`22 / 4 → 5`). | Dividing by more targets shrinks per-target damage; complete natural dispatch for APOLLO/NEPTUN/ATLAS remains **Unknown**. |
| 3. Elemental resistance | Let `quarter = floor(adjusted / 4)`. Two-bit setting for the spell's element:<br>• `0` neutral: `adjusted`<br>• `1` minor resistance: `adjusted - quarter`<br>• `2` major resistance: `floor(adjusted / 2)`<br>• `3` **weakness**: `adjusted + quarter` | Uses truncated `quarter`, **not** floating-point `75%` / `125%`. **Critical consumer split:** setting `3` is **weakness** for damage spells, but **immunity** (unreachable threshold `8` on `RNG(8)`) for status spells like SLEEP, MUDDLE 2, SLOW, DISPEL, and DESOUL ([resistance step](../../contracts/battle/spell-resolution.md#2-apply-the-element-resistance-with-integer-truncation)). |
| 4. Spell critical | Confirmed for BLAZE: `RNG(32) == 0` adds the same `quarter` (`15 → 18`). | Other attack-spell critical branches remain **Unknown** ([spell critical](../../contracts/battle/spell-resolution.md#3-roll-spell-critical-before-shared-variance)). |
| 5. Downward spread | Reuses `InflictDamage`: `range = floor(damage / 8) + 1`, `max(damage - RNG(range) - RNG(range), 1)`. | Minimum post-spread spell damage is `1` ([shared spread](../../contracts/battle/spell-resolution.md#4-reuse-the-common-downward-damage-spread)). |

**Healing rules** ([HEAL 1 & healing boundaries](../../contracts/battle/spell-resolution.md#confirmed-heal-1-subset)):
ordinary `HEAL 1–3` and `AURA 1–3` apply promoted `5/4` scaling (`VICR`/`MMNK` `HEAL 1`: `15 → 18`;
`HEAL 3`: `30 → 37`) and then clamp recovery to `missingHp = maxHp - currentHp` (never overhealing
or reviving a `0 HP` ally). `HEAL 4` and `AURA 4` use power `255` as a **sentinel** that skips
promotion scaling and restores each living target's full missing HP. Status-spell thresholds,
recast quirks, and after-turn expiry are kept in their single owner
[spell-resolution.md](../../contracts/battle/spell-resolution.md) rather than duplicated here.

### Worked Example 2: BLAZE 2 resistance & HEAL 1 missing-HP cap (**Confirmed** controlled fixtures)

**2A. BLAZE 2 across all four FIRE resistance settings** (`sf2-spell-damage-resistance-v1`, base
power `10`, `6 MP`, four `100 HP` targets, controlled variance rolls `[0, 0]`):

| Target FIRE setting | Caster class | `adjusted` → `quarter` | Post-resistance | Critical (`RNG(32)`) | Spread `range` | Final damage |
| --- | --- | --- | --- | --- | --- | --- |
| `0` (neutral) | Unpromoted (`0`) | `10` → `2` | `10` | roll `29` (no) | `2` (`0, 0`) | **10** |
| `1` (minor res.) | Unpromoted (`0`) | `10` → `2` | `10 - 2 = 8` | roll `29` (no) | `2` (`0, 0`) | **8** |
| `2` (major res.) | Unpromoted (`0`) | `10` → `2` | `floor(10/2) = 5` | roll `29` (no) | `1` (`0, 0`) | **5** |
| `3` (weakness) | Promoted (`12`) | `floor(10*5/4) = 12` → `3` | `12 + 3 = 15` | roll `0` (`+3`) | `3` (`0, 0`) | **18** |

The fourth result combines **promotion, weakness and a critical**. Weakness alone would
take unpromoted power 10 to `10 + floor(10 / 4) = 12` before spread. The controlled case
supplies four targets and changes class for the fourth calculation. A full natural promoted
BLAZE cast and natural multi-target ordering remain **Unknown**.

**2B. HEAL 1 missing-HP cap and healer minimum EXP** (`sf2-heal1-self-recovery-v1`, controlled
Battle 01 self-cast by unpromoted `PRST`, `HEAL 1` power `15`, `3 MP`, target `95 / 100 HP`):

1. Missing HP is `100 - 95 = 5`, capping recovery from `15` down to **`5 HP`** (HP `95 → 100`, MP `20 → 17`).
2. Because the caster is an allied `PRST` (`PRST`/`VICR`/`MMNK` whitelist), raw healing EXP is
   `floor(25 * 5 / 100) = 1`, which the healer minimum lifts to **`10`** (cumulative cap `25`).
3. Same-side targets **skip** Battle 01's EXP halving. Award `RNG(16)` rolls `14` and `0` apply
   `+0` and `-1`, producing persistent **`9 EXP`**.

## 4. Agility and turn order: why higher AGI never guarantees moving first

Knowing Sarah can restore 8 HP still leaves one question. Will she act before the next
hit? Rebuild the order every round for living units placed on the field.
[Turn order](../../contracts/battle/battle-control-lifecycle.md#turn-order-construction)

1. Mask current agility to its low 7 bits: `base = currentAGI & 0x7F`, and compute `spread = base >> 3` (`floor(base / 8)`).
2. Compute the altered score: `score = (base + RNG(spread) - RNG(spread) + RNG(3) - 1)` wrapped to
   an **8-bit signed byte** (`-128..127`).
3. **Second turn in the same round:** if raw `currentAGI >= 128` (bit 7 set), add a second entry
   with `base2 = floor(base * 5 / 6)` and `base2 + RNG(base2 >> 3) - RNG(base2 >> 3)` (no `RNG(3) - 1`).
4. Stably bubble-sort all entries **descending as signed bytes**—equal scores keep insertion order
   (allies precede enemies in slot order).

Because `RNG(spread)` draws from `0 .. spread - 1` (or `0` when `spread == 0`), an ordinary
non-wrapping combatant's score spans `[base - spread, base + spread]` when `base >= 8` (and
`[base - 1, base + 1]` when `base < 8`).

### Worked Example 3: AGI overlap, tie-breaks, and signed-byte wrap

1. **Battle02.** All three `spread` values are zero. The [score ranges](../analyses/battle02-first-contact.md#when-does-sarah-actually-get-a-window)
   are **Inferred** from `AGI + RNG(3) - 1`. The Rat (7) gets 6–8, Sarah (5) gets 4–6
   and Jaha (4) gets 3–5. The Rat always beats Jaha. **Sarah beats the Rat only on
   a 6–6 tie** because allies enter first. Jaha can also beat Sarah 5 to 4. A tie in
   one round gives her no priority in the next.

2. **Mid-AGI spread reversal** (**Inferred** from confirmed formula): the band widens at `AGI 16`. An `AGI 16` unit (`spread = 2`, each draw in `{0, 1}`) rolls in **`14..18`**, while an `AGI 14` unit (`spread = 1`, draws in `{0}`) rolls in **`13..15`**—so `AGI 14` rolling `15` acts before `AGI 16` rolling `14`.
3. **Signed-byte wrap & bit-7 double turn** (`sf2-turn-order-boundaries-v1`, **Confirmed** controlled
   Battle 01 runtime at seed `0x0000`):
   - Ally 1 set to `AGI 127` rolls raw byte **`135`**, which wraps to signed **`-121`** and sorts
     *last*, behind low-AGI enemies scoring `6, 5, 4`.
   - Ally 0 set to `AGI 128` (`bit 7` set, `low = 0`) receives **two turns** scored `0` and `255`
     (signed `-1`), while dead ally 2 and unplaced enemy 128 are omitted.

**Unknown:** status-modified agility, multiple `AGI >= 128` combatants interacting in one round,
and turn-order overflow outside these controlled Battle 01 seams remain unverified at runtime.

## 5. Action EXP, kill brackets, thresholds, and level-up

If Sarah reaches Jaha in time, how much EXP does that 8 HP earn? For a PRST healing
an ally with 9 maximum HP, `floor(25 × 8 / 9) = 22` before award rolls. **Inferred** for this example.
If that’s enough to level her up, she still has only 7 MP after the cast.
[Combat EXP](../../contracts/battle/combat-resolution.md#9-award-confirmed-battle-01-exp) · [Spell EXP](../../contracts/battle/spell-resolution.md#5-accumulate-and-award-attack-spell-exp) · [Level-up](../../contracts/party/level-up.md#confirmed-battle-award-entry)

| Reward track | Accumulation formula (integer floor) | Per-action cap & modifiers |
| --- | --- | --- |
| **Damage & Kill EXP** | Effective level difference `diff = actorLevel + (promoted ? 20 : 0) - targetLevel` (`promoted`: class ID `>= 12`).<br>Kill bracket: `diff < 3 → 50`, `3 → 40`, `4 → 30`, `5 → 20`, `6 → 10`, `>= 7 → 0`.<br>Damage EXP: `floor(killBracket * finalDamage / targetMaxHp)`. A lethal hit adds damage EXP first, then full `killBracket`. | Each addition clamps the action accumulator at **`49`**. |
| **Healing EXP** | Allied `PRST`, `VICR`, or `MMNK` only (and `targetMaxHp > 0`): `max(floor(25 * recoveredHp / targetMaxHp), 10)` per target. | Shared cumulative cap **`25`** per action (e.g., `AURA 2` across 3 wounded allies accumulates `0 → 10 → 20 → 25`). |
| **Confirmed status / SPOIT EXP** | Observed for `ATTACK 1`, `BOOST 1`, `SLOW 1`, `SLEEP 1`, `MUDDLE 1/2`, `DISPEL 1`, effective `DETOX`, and `SPOIT` (including `SPOIT` on a `0 MP` target): `+5` per effective target (`0` on failure). **Exception:** `DESOUL` uses `STATUS` resistance, but successful kills grant **kill EXP (capped at `49`) + enemy gold**, not flat `+5` ([DESOUL rewards](../../contracts/battle/spell-resolution.md#confirmed-desoul-1-resistance-and-multi-target-rewards)). | Enters the action accumulator; other status spells remain **Unknown** until separately observed. |
| **Final EXP command** | Enemy-target actions in Battle 01 halve `floor(acc / 2)` (same-side actions skip halving). Then two ordered `RNG(16)` rolls: first `== 0` adds `+1`, second `== 0` subtracts `1` (two zeroes cancel). | When an EXP command is issued it awards **at least 1 EXP**, even when `acc == 0` (e.g., promoted DAO vs. level-1 enemies). A [silenced BLAZE](../../contracts/battle/spell-resolution.md#confirmed-silence-cast-gate-and-cost-order) earns nothing. |
| **Gold** | Indexed from the 103-entry enemy gold table on kill; party balance saturates at **`9,999,999`**. | **Never** halved by Battle 01 and **never** randomized ([gold boundaries](../../../research/battle/runtime-rng-and-battle-math.md#confirmed-gold-addition-and-cap-boundaries)). |

**Stored EXP & single-threshold level-up:** when an EXP command replays, stored EXP saturates at
**`200`**, then checks `EXP >= 100` **at most once**—it never loops to grant two levels from one
command. Base classes (ID `< 12`) cap at **level 40**; promoted classes (ID `>= 12`) cap at
**level 99**. At the level cap, reaching `100 EXP` still subtracts `100` and invokes `LevelUp`,
which returns the no-level result (`255`) leaving level unchanged. Each non-capped active stat curve
consumes two `RNG(128)` draws and adds 1 only if the result falls below the expected minimum (at starting level `>= 30`, a fixed
`1.5`-point base `384/256` replaces the 29-level projection table; [level-up sequence](../../contracts/party/level-up.md#confirmed-original-sequence)).
**Current HP and MP are never healed by leveling up.**

### Worked Example 4: EXP thresholds, 200 cap, and no-heal level-up (**Confirmed** controlled fixtures)

Four `24-EXP` Battle 01 command boundaries (`sf2-exp-command-boundaries-v1` and
`sf2-battle-exp-level-up-v1`):

| Starting state | `+24 EXP` command | Saturated sum | Post-threshold result |
| --- | --- | --- | --- |
| Lv 1, `75 EXP` | `75 + 24` | `99` (`< 100`) | Stays Lv 1, **`99 EXP`** (no level-up) |
| Lv 1, `76 EXP` | `76 + 24` | `100` (`>= 100`) | Subtracts `100` → Lv 2, **`0 EXP`** (1 level-up) |
| Bowie Lv 1, `99 EXP`, HP `12/12`, MP `8/8` | `99 + 24` | `123` (`>= 100`) | Subtracts `100` → Lv 2, **`23 EXP`**, max HP `12 → 14`, **current HP/MP stay `12/8`** |
| Lv 1, `199 EXP` | `199 + 24` | Capped at **`200`** | Subtracts **one** `100` → Lv 2, **`100 EXP`** remaining (still only 1 level-up) |

**Equipped refresh and cap companion** (`sf2-level-up-refresh-v1` / `sf2-level-up-boundaries-v1`):
Slade (`THIF`, level `39 → 40`) starts with base `ATT 45`, max HP `42`, **current HP `7`**, and
equipped Short Knife (`+5 ATT`). Leveling to `40` raises base ATT `45 → 47` and max HP `42 → 44`:
`UpdateCombatantStats` refreshes current ATT to **`47 + 5 = 52`** (recomputed from the new base,
never adding `+5` twice), while **current HP remains `7`**—Slade is still critically wounded. Once
at the unpromoted cap of `40`, another `76 + 24` command spends `100 EXP` (`→ 0 EXP`) with no level
gain. **Unknown:** non-Battle-01 natural EXP-modifier tables beyond the controlled `GiveExpAndGold`
table-miss seam remain unverified in natural play.

## 6. Original facts vs. accepted remake boundaries

The formulas describe the USA original. In the remake the [music clock](../../contracts/interface/music-wait-service.md#accepted-modern-finite-music-policy)
can change later rolls even when the formulas match. Two details matter when reading current stats.

- The Ninja Katana changes NINJ prowess from `0x94` to `0x24`, clearing the counter
  field as it raises the double-attack chance from 1/16 to 1/8. The counter chance falls from 1/8 to 1/32. [Equipment effects](../../../../remake/docs/domain/equipment-use-repair-design.md#equipment-prowess-and-gisarme-2271)
- Failed ATTACK, BOOST or SLOW recasts can leave counters and current stats out of step.
  Battle Continue in the remake preserves that difference for BOOST and SLOW until the
  next refresh. Use the effective stats for the next calculation.
  [Status spells](../../design-map.md#status-spells) · [Playable coverage](../../../../remake/docs/capability-status.md#campaign-feature-trace)

## Basis and evidence map

| Topic | Canonical contract & evidence owners |
| --- | --- |
| Physical damage, land effect, anti-air, crit, spread, follow-ups & Battle 01 EXP | [Physical combat contract](../../contracts/battle/combat-resolution.md), [runtime battle math](../../../research/battle/runtime-rng-and-battle-math.md) |
| Attack spells, resistance, summon split, healing & healing EXP | [Spell resolution contract](../../contracts/battle/spell-resolution.md), [runtime battle math](../../../research/battle/runtime-rng-and-battle-math.md) |
| Movement costs, terrain decoding & range rings | [Battlefield navigation contract](../../contracts/battle/battlefield-navigation.md), [Battle02 first contact](../analyses/battle02-first-contact.md) |
| Turn-order score, second turns & signed-byte wrap | [Battle lifecycle contract](../../contracts/battle/battle-control-lifecycle.md#turn-order-construction), [runtime battle math](../../../research/battle/runtime-rng-and-battle-math.md#confirmed-statically-and-at-runtime-turn-order-score) |
| Stat refresh, status fractions, growth curves, caps & clamps | [Level-up contract](../../contracts/party/level-up.md), [runtime battle math](../../../research/battle/runtime-rng-and-battle-math.md#confirmed-statically-and-at-runtime-stat-gain-randomization) |
| Related L2 guides & encounter calibrations | [Tactical Battle Loop](tactical-battle-loop.md), [Progression and Economy](progression-and-economy.md), [Pre-voyage battle model coverage](../analyses/pre-voyage-battle-model-coverage.md), [Design Map](../../design-map.md) |
