# L2 · Randomness Streams and Combat Variance Dissection

This page dissects every pseudo-random number stream, probabilistic combat/progression check, and battle-UI information boundary in the USA release of *Shining Force II*. All original-game mechanics below are grounded in the pinned 68000 disassembly (`SF2DISASM` commit `c834c652b6862bc5679fd7f69a38a7093206efc6`) and tracked H2/H3 fixtures. For exact integer damage formulas, stat refresh order, and AI decision chains, pair this page with [Battle Numbers](battle-numbers.md), [Tactical Battle Loop](tactical-battle-loop.md), and [Battle AI Mechanism Dissection](battle-ai-mechanics.md).

## 1. Dual PRNG Architecture and Seed Ownership

**Confirmed** across `code/common/tech/randomnumbergenerator.asm` and `code/common/tech/thinkingairng.asm`: *Shining Force II* maintains **two distinct linear congruential generators (LCGs)** backed by separate work-RAM locations, exposed through a six-entry service surface:

| Service entry | ROM address | Static call sites | State operand & recurrence | Bounded output & edge behavior |
| --- | ---: | --- | --- | --- |
| `GenerateRandomNumber` | `0x1600` | 131 direct | 16-bit `RANDOM_SEED` (`$FFDEA4`): `s' = (13 × s + 7) & 0xFFFF` | Returns `floor(s' × range / 65536)` for `range <= 32767`; **range `0` still advances `RANDOM_SEED`** and returns `0` |
| `GenerateRandomOrDebugNumber` | `0x1674` | 26 direct | Same `RANDOM_SEED` on fallback | When `DEBUG_MODE_TOGGLE` is active, controller Right/Up/Left/Down immediately return `0/1/2/3` **without advancing `RANDOM_SEED`**; disabled debug or neutral input falls through to `GenerateRandomNumber` |
| `GenerateRandomNumberUnderD6` | `0x1AD0B4` | 6 via `j_` alias | High byte of `RANDOM_SEED_COPY` (`$FFDFB0`) via `GenerateRandomValueSigned` | Low-byte range `0, 1, 128..255` exits with `0` after one byte update; range `2..127` retries until unsigned byte `< range` (`0..range-1`), leaving `RANDOM_SEED` untouched |
| `GenerateRandomValueSigned` | `0x1AD090` | Called by `UnderD6` | High byte `b` of big-endian `$FFDFB0`: `b' = (signExtend(b) × 541 + 12345) & 0xFF` | Writes updated byte back to `$FFDFB0` high byte, leaving the word's low byte intact |
| `WaitForRandomValueToMatch` | `0x1628` | 0 direct | Word at `RANDOM_SEED_COPY` via `GenerateRandomValueUnsigned` | Unused in static call graph; tested in bounded H3 matrix |
| `GenerateRandomValueUnsigned` | `0x1652` | Called by `WaitFor...` | Full word at `$FFDFB0`: `w' = (w × 541 + 12345) & 0xFFFF`, returns low byte | Unused by normal battle callers; separate from the thinking-AI byte lane |

**Confirmed** cross-stream coupling (`code/common/scripting/text/textfunctions_1.asm` and `code/common/menus/diamondmenu.asm`): `ParseSpecialTextSymbol` (`symbol_wait1` / `@wait2`) and `ExecuteDiamondMenu` call main `GenerateRandomNumber(256)` and write the resulting byte into the **high byte of `RANDOM_SEED_COPY`** (preserving its low byte). Therefore, while thinking-AI draws never advance `RANDOM_SEED`, player text waits and diamond-menu polls periodically reseed the thinking-AI byte from the main stream.

```mermaid
flowchart TD
    MS["Main 16-bit LCG: RANDOM_SEED ($FFDEA4)"] --> TO["Round Turn Order: AGI Spread + RNG(3)-1"]
    MS --> CB["Physical Combat: Inaction, Dodge, Crit, Spread, Curse, Double/Counter"]
    MS --> SP["Spells & Status: Spell Crit, Resistance RNG(8), SPOIT RNG(3)"]
    MS --> AT["After-Turn Recovery: STUN RNG(2), SLEEP/MUDDLE/SILENCE Masked Draws"]
    MS --> RW["Rewards & Growth: EXP RNG(16)x2, Rare Drop RNG(32), Break RNG(4), Level-Up RNG(128)x2"]
    MS --> AIM["AI Main Calls: Script 3 RNG(3), Attack Category RNG(6)"]
    MS -->|"Text Waits & Diamond Menu: GenerateRandomNumber(256)"| TC["Thinking 8-bit LCG: RANDOM_SEED_COPY High Byte ($FFDFB0)"]
    TC --> AIS["AI Thinking Calls: Standby RNG(8)/RNG(2), Spell-vs-Item RNG(2), Burst Rock RNG(6)"]
```

## 2. Complete Inventory of Battle and Progression RNG Rolls

### 2.1 Round Turn Order (Initiative Variance)

**Confirmed** statically and at runtime (`GenerateBattleTurnOrder`, `0x25544`; `sf2-turn-order-boundaries-v1`, `tests/fixtures/h3/turn-order-boundaries-v1.json`): every new round rebuilds `BATTLE_TURN_ORDER` across all placed, living combatants (`30` ally slots, then `30` enemy slots):

1. Extract `base = currentAGI & 0x7F` and `spread = base >> 3` (`floor(base / 8)`).
2. Draw `GenerateRandomNumber(spread)` twice (`+rng1 - rng2`) and add `GenerateRandomNumber(3) - 1`. Even when `base < 8` (`spread == 0`), the first two calls **still advance `RANDOM_SEED`** while returning `0`.
3. Store `(combatant, score)` with `score` wrapped to an **8-bit signed byte** (`-128..127`).
4. If raw `currentAGI >= 128` (bit 7 set), add a second turn entry with `base2 = floor(base × 5 / 6)` and `base2 + RNG(base2 >> 3) - RNG(base2 >> 3)` (omitting the `RNG(3) - 1` term).
5. Bubble-sort entries descending by **signed byte**; ties keep insertion order (allies precede enemies in slot order). At `AGI 127`, a positive spread can wrap raw byte `135` to signed `-121`, sorting that unit *last*.

### 2.2 Physical Attack Chain (Inaction, Dodge, Critical, Spread, Curse, Follow-Ups)

**Confirmed** across `code/gameflow/battle/battleactions/` (static source + bounded H3 fixtures): a single physical attack action can trigger up to eight ordered probabilistic checks on `RANDOM_SEED` (via `GenerateRandomOrDebugNumber`):

| Stage | Source routine | RNG call & success condition | Exact probability / formula |
| --- | --- | --- | --- |
| 1. Pre-attack inaction | `initbattlesceneproperties.asm` | `CURSE`: `RNG(4)`; `STUN`: `RNG(4)` | `1/4` (`25%`) inaction chance per active condition |
| 2. Dodge | `determinedodge.asm` | Skipped if target is `SLEEP`/`STUN`; `MUDDLE` attacker → `RNG(2)==0`; `FLYING`/`HOVERING` target vs non-archer → `RNG(8)==0`; default → `RNG(32)==0` | **`0%` / `3.125%` / `12.5%` / `50%`** categorical table — **AGI has zero effect on dodge**; a dodge skips stages 3–5 |
| 3. Special / ordinary critical or ailment | `determinecriticalhit.asm` & `table_CriticalHitDefinitions` | 4-bit critical prowess indexes 16 entries (`RNG(n)==0`); `MMNK`/`RBT` special critical (`1/16`) forces `range = 1` | Entries `0–7`: `1/32, 1/16, 1/8, 1/4` × `+50%` (`>>1`) or `+25%` (`>>2`); entry `8`: `0%`; entries `9–15`: `1/4` inflict Poison/Sleep/Stun/Muddle/Slow/MP-drain/Silence (`+0%` damage); `Gisarme` converts non-immune critical into Desoul cutoff |
| 4. Downward damage spread | `inflictdamage.asm` | `range = floor(d / 8) + 1`; two draws `RNG(range)` | `final = max(d - rng1 - rng2, 1)` — symmetric triangular distribution downward from `d` (max loss `2 × floor(d / 8)`) |
| 5. Ally Curse backlash | `inflictcursedamage.asm` | Ally attacker with `CURSE`: `RNG(2) != 0` | `1/2` (`50%`) chance of self-damage equal to `floor(final / 8) + 1`; skipped for enemies |
| 6. Double attack | `determinedoubleandcounter.asm` | 2-bit double prowess (`0..3`) → `RNG(32/16/8/4) == 0` | `3.125% / 6.25% / 12.5% / 25%`; rejected if target died, actor muddled, or same-side |
| 7. Counterattack | `determinedoubleandcounter.asm` | Target's 2-bit counter prowess (`0..3`) → `RNG(32/16/8/4) == 0` | `3.125% / 6.25% / 12.5% / 25%`; halves base damage before spread; rejected if target died, out of range, asleep, stunned, same-side, or excluded (`Burst Rock`, `Kraken Head`, `Prism Flower`, `Zeon Guard`, or attacking `Taros`) |
| 8. Muddled self-target guard | `battleactions` action guard | Confused self-target only: `RNG(2)` (`0` acts, `1` inaction) | `50%` self-hit vs. `BATTLEACTION_MUDDLED` inaction; Bowie and enemy slot `128` are protected without RNG |

### 2.3 Spells, Status Thresholds, and After-Turn Expiry

**Confirmed** across `sf2enums.asm`, `castspell.asm`, `calculatespelldamage.asm`, and `processafterturneffects.asm`:

| Spell / status category | RNG rule | Confirmed probabilities & exceptions |
| --- | --- | --- |
| Attack-spell critical | `RNG(n) == 0` adds `floor(adjustedPower / 4)` before shared downward spread | Source enum ranges: `1/32` (`BLAZE`, `FREEZE`, `BLAST`, `DAO`, `APOLLO`), `1/16` (`FLAME_BREATH`, `NEPTUN`), `1/8` (`BOLT`, `ATLAS`, `BUBBLE_BREATH`), `0` (`DEMON_BREATH`); runtime-confirmed for `BLAZE` |
| Shared spell damage spread | `InflictDamage`: `range = floor(d / 8) + 1`, `max(d - rng1 - rng2, 1)` | Identical two-roll downward spread as physical attacks; `HEAL`/`AURA` do not roll spread |
| Status spells (`SLEEP`, `MUDDLE 2`, `DESOUL`, `DISPEL`) | `RNG(8) >= 5 + setting` (`setting` = 2-bit `STATUS` resistance `0..3`) | Success odds by setting `0/1/2/3`: **`3/8` (`37.5%`), `2/8` (`25%`), `1/8` (`12.5%`), `0/8` (`0%` immunity)**; `DISPEL` also forces threshold `8` if target knows no spells |
| `SLOW` & `MUDDLE 1` exceptions | `SLOW` setting `0` → threshold `0` (`100%`), settings `1/2/3` → `6/7/8`; `MUDDLE 1` ignores resistance → threshold `5` (`3/8`) unless `MUDDLE 2` flag (`0x0008`) is active | Status spells do not share one uniform resistance formula |
| `SPOIT` MP absorption | `3 + RNG(3)` per target, clamped to target's current MP | Uniform `3, 4, or 5` MP; unaffected by `SILENCE` |
| After-turn `STUN` recovery | `GenerateRandomNumber(2) == 0` | `1/2` (`50%`) chance to clear `STUN` at end of turn |
| After-turn `SLEEP`, `MUDDLE`, `SILENCE` recovery | `GenerateRandomNumber(counter × unit)` masked by field mask `== 0` | Actual bit-mask math yields **`1/3` at counter 3, `1/2` at counter 2, `100%` at counter 1** (counter 1 cannot produce its own mask bit; upstream comment `1/4, 1/3, 1/2` is off by one step); `SLOW`/`ATTACK`/`BOOST` decrement deterministically (`3→2→1→0`) |

### 2.4 Rewards, Item Breakage, AI Rolls, and Level-Up Pity

**Confirmed** statically and via H2/H3 fixtures:

- **Action EXP randomization (`giveexpandgold.asm`):** after Battle 01 halving (when applicable), two ordered `RNG(16)` calls independently add `+1` if the first roll is `0` and subtract `-1` if the second roll is `0` (net `15/256` each for `+1` and `-1`, `226/256` unchanged), clamped to minimum `1` EXP. Gold is never randomized.
- **Enemy item drops (`dropenemyitem.asm`, `sf2-enemy-item-drops-v1`):** of `30` table entries across `22` battles, `27` drop deterministically when the enemy holds the listed item and its flag (`0–29`) is clear; **3** hardcoded boss weapons (`TAROS_SWORD`, `IRON_BALL`, `COUNTER_SWORD`) roll `RNG(32) == 0` (`3.125%`). Even if the one-time flag is already set, those three items still consume `RNG(32)` before the flag check skips delivery.
- **Used-equipment breakage (`breakuseditem.asm`):** using a breakable item equipped/held by an ally rolls `RNG(4) == 0` (`25%`) to crack fresh equipment; using already-cracked equipment destroys it deterministically.
- **AI decision rolls:** `Script 3` draws `RNG(3)` per target and attack-category choice draws `RNG(6)` on `RANDOM_SEED` (bypassed for `AQUA 1`), while standby (`RNG(8)`, `RNG(2)`), spell-vs-item (`RNG(2)`), and `Burst Rock` (`RNG(6)==4`) draw from `RANDOM_SEED_COPY`. See [Battle AI Mechanism Dissection](battle-ai-mechanics.md#35-action-category-rng-aqua-1-bypass-and-tie-breaking).
- **Level-up stat growth & pity floor (`levelup.asm`, `sf2-calculate-stat-gain-startup-v1`):** each active stat curve (in order HP, MP, ATT, DEF, AGI; curve `NONE` consumes zero RNG) draws `GenerateRandomNumber(128)` twice: `randomizedGain = floor((projectedDelta + rng1 - rng2 + 128) / 256)`. If `current + randomizedGain < expectedMinimum`, the routine adds a **`+1` minimum-stat pity bonus** (preventing long-run stat collapse below the curve; at level `30+`, `projectedDelta` switches to fixed `384 = 1.5 × 256` against the stored projected stat).

## 3. Original Battle UI: Visible vs. Hidden Information Boundary

**Confirmed** across `code/common/menus/landeffectwindow.asm`, `memberscreen.asm`, and `code/gameflow/battle/battlefunctions/` (`battlefunctions_0/1/2.asm`, `executeindividualturn.asm`): before confirming a combat command, the 1993 battle UI opens only five window types—`BattlefieldMiniStatusWindow`, `LandEffectWindow`, `BattleEquipWindow`, `MemberScreen`, and (in Battle 44 only) `TimerWindow`.

| Information class | Original 1993 battle UI state | Exact source fact or divergence |
| --- | --- | --- |
| Current HP, MP, LV, EXP, ATT, DEF, AGI, MOV, spells, items, active status | **Visible** | Shown via `BattlefieldMiniStatusWindow` and `MemberScreen` (`memberscreen.asm`) |
| Terrain defense readout (`LAND EFFECT`) | **Visible — overstated vs. math** | `landeffectwindow.asm` executes **`mulu.w #15,d0`**, displaying **`0% / 15% / 30%`**, whereas `calculatedamage.asm` multiplies by `256/256`, `230/256` (**≈10.2%** reduction), and `205/256` (**≈19.9%** reduction) |
| Combat forecast (predicted HP loss / lethal preview) | **Hidden** | No pre-confirmation combat forecast window exists in `battlefunctions` |
| Dodge, critical, double-attack, counterattack, and ailment rates (`prowess`) | **Hidden** | Packed prowess byte is never rendered on `MemberScreen` or target cards |
| Elemental and status resistance (`0..3` settings) | **Hidden** | Packed resistance word is never displayed in battle or member inspection |
| Exact round turn-order queue (`BATTLE_TURN_ORDER`) | **Hidden** | Only current actor is focused; players see raw `AGI`, not the randomized queue |
| Status-spell hit odds, remaining status counters (`1–3`), and AI triggers | **Hidden** | Counters (`ATTACK`/`BOOST`/`SLOW`/`SLEEP`/`MUDDLE`/`SILENCE`) show icon/text presence only, without turn count or hit `%`; AI polygons and difficulty scripts are invisible |

## 4. Source-Confirmed RNG Quirks and Determinism Traps

Every entry below is **Confirmed** directly in the pinned 68000 source and H2/H3 fixtures:

| # | Source-confirmed quirk or trap | Mechanical consequence in USA SF2 |
| --- | --- | --- |
| 1 | **`GenerateRandomNumber(0)` still advances `RANDOM_SEED`** | Low-AGI units (`AGI < 8`, `spread = 0`) consume two RNG steps during turn-order generation despite always receiving `0` from both calls. |
| 2 | **`LandEffectWindow` `mulu.w #15,d0` display mismatch** | Displays `15%` (plains) and `30%` (forest/grass) while actual integer multipliers (`230/256`, `205/256`) reduce damage by only `~10.2%` and `~19.9%`. |
| 3 | **After-turn recovery comment vs. bit-mask math (`processafterturneffects.asm`)** | `SLEEP`/`MUDDLE`/`SILENCE` early-clear draws test `(RNG(counter × unit) & mask) == 0`, yielding **`1/3`, `1/2`, `100%`** rather than the upstream comment's `1/4, 1/3, 1/2`. |
| 4 | **`GenerateRandomNumberUnderD6` comment discrepancy & retry length** | Returns `0..range-1` (not lower bound `2`), exits immediately for `0, 1, 128..255`, and can run long retry chains (e.g., 57 steps in `random-services-v1.json`) on the big-endian high byte of `$FFDFB0`. |
| 5 | **Text/diamond-menu high-byte overwrite & audio/frame cadence coupling** | `symbol_wait1`, `@wait2`, and `ExecuteDiamondMenu` overwrite `$FFDFB0`'s high byte with `GenerateRandomNumber(256)`, so menu polling and wait timing shift both `RANDOM_SEED` and subsequent thinking-AI rolls. |
| 6 | **Rare drop consumes `RNG(32)` even on set flag + unreachable `RNG(3)` tail** | `dropenemyitem.asm` rolls `RNG(32)` for `TAROS_SWORD`/`IRON_BALL`/`COUNTER_SWORD` before checking the one-time drop flag, and jumps unconditionally over a dead `j_IsBattleUpgradable` + `RNG(3)` branch. |
| 7 | **Turn-order signed-byte wrap & `INCREASE_DOUBLE` prowess mask bug** | `AGI 127` can roll raw byte `135` (signed `-121`) and sort last; equipping `Ninja Katana` (`INCREASE_DOUBLE`) masks off `NINJ`'s `1/8` counter bits and resets counter prowess to `1/32` (`0x94 → 0x24`). |

## 5. Evidence Basis, Fixtures, and Open Boundaries

Every original-game claim on this page is bound to the pinned USA retail ROM (`SHA-256: 9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`) and `ShiningForceCentral/SF2DISASM` commit `c834c652b6862bc5679fd7f69a38a7093206efc6`. Unreproduced caller-visible timing, complete multi-turn distributions, and untested item/class combinations remain **Inferred** where statically chained or **Unknown** where unverified at runtime.

| Evidence surface | Status | Canonical owner & executable fixture | Explicit open boundary (**Unknown**) |
| --- | --- | --- | --- |
| Main 16-bit LCG, debug directional override & 6-entry RNG service surface | **Confirmed** (static + H3 runtime) | [Randomness Services](../../contracts/system/randomness.md) · [Technical Services](../../../research/system/technical-services.md#rng-service-contract) · `sf2-rng-generate-random-number-v1` (`tests/fixtures/h3/rng-v1.json`) · `sf2-rng-debug-override-v1` (`tests/fixtures/h3/debug-rng-v1.json`) · `sf2-random-services-matrix-runtime-v1` (`tests/fixtures/h3/random-services-v1.json`) | Full natural text/menu/AI caller loop timing and cross-caller seed-copy lifetime |
| Turn-order randomization, double turn & signed-byte wrap | **Confirmed** (static + H3 runtime) | [Battle Control Lifecycle](../../contracts/battle/battle-control-lifecycle.md#turn-order-construction) · [Runtime RNG & Battle Math](../../../research/battle/runtime-rng-and-battle-math.md#confirmed-statically-and-at-runtime-turn-order-score) · `sf2-turn-order-boundaries-v1` (`tests/fixtures/h3/turn-order-boundaries-v1.json`) | Status-modified AGI interactions and multi-actor `AGI >= 128` rounds |
| Physical dodge, land effect, critical, spread, double/counter & follow-up gates | **Confirmed** (static + bounded H3 runtime) | [Physical Combat Resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) · `sf2-physical-damage-land-archer-v1` (`tests/fixtures/h3/physical-damage-v1.json`) · `sf2-physical-damage-application-v1` (`tests/fixtures/h3/physical-damage-application-v1.json`) · `sf2-successful-airborne-dodge-v1` (`tests/fixtures/h3/dodge-v1.json`) · `sf2-attack-chain-double-counter-v1` (`tests/fixtures/h3/attack-chain-v1.json`) | Complete critical/ailment table runtime coverage beyond verified cases; second/counter critical eligibility |
| Spell resistance, critical, status thresholds & after-turn counter expiry | **Confirmed** (static + bounded H3 runtime) | [Spell Damage Resolution](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline) · `sf2-spell-damage-resistance-v1` (`tests/fixtures/h3/spell-damage-resistance-v1.json`) · `sf2-after-turn-status-lifecycle-v1` (`tests/fixtures/h3/after-turn-status-lifecycle-v1.json`) | Full multi-turn natural expiry runs and untested spell/breath families |
| EXP randomization, rare boss drops, item breakage & level-up pity | **Confirmed** (static + bounded H3 runtime) | [Battle Actions](../../../research/battle/battle-actions.md) · [Level-Up Contract](../../contracts/party/level-up.md#confirmed-original-sequence) · `sf2-enemy-item-drops-v1` (`tests/fixtures/h2/enemy-item-drops-v1.json`) · `sf2-enemy-item-drop-behavior-v1` (`tests/fixtures/h3/enemy-item-drop-behavior-v1.json`) · `sf2-calculate-stat-gain-startup-v1` (`tests/fixtures/h3/stat-gain-v1.json`) | Runtime item-breakage frequencies across all breakable items and natural campaign drop frequencies |

[简体中文版](../../zh-CN/synthesis/themes/randomness-and-combat-variance.md) · [Randomness & Transparency 30-Year Analysis](../analyses/srpg-randomness-and-transparency.md) · [Battle Numbers](battle-numbers.md) · [Remake Design Map](../../design-map.md)
