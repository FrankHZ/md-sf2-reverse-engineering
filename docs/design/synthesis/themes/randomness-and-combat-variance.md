# L2 · Randomness Streams and Combat Variance Dissection

This page dissects the pseudo-random number streams, core battle and progression probabilistic checks, and battle-UI information boundary in the USA release of *Shining Force II*. All original-game mechanics below are grounded in the pinned 68000 disassembly (`SF2DISASM` commit `c834c652b6862bc5679fd7f69a38a7093206efc6`) and tracked H2/H3 fixtures, distinguishing static 68000 source confirmation from bounded H3 runtime confirmation and unresolved runtime **Unknown**s. For exact integer damage formulas, stat refresh order, and AI decision chains, pair this page with [Battle Numbers](battle-numbers.md), [Tactical Battle Loop](tactical-battle-loop.md), and [Battle AI Mechanism Dissection](battle-ai-mechanics.md).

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

**Confirmed** cross-stream coupling (`code/common/scripting/text/textfunctions_1.asm` and `code/common/menus/diamondmenu.asm`): `ParseSpecialTextSymbol` (`symbol_wait1` / `@wait2`) and `ExecuteDiamondMenu` are the only three sites that call main `GenerateRandomNumber(256)` and write the resulting byte into the **high byte of `RANDOM_SEED_COPY`** (preserving its low byte). Therefore, while thinking-AI draws never advance `RANDOM_SEED`, player text waits and diamond-menu VInt polls periodically reseed the thinking-AI byte from the main stream.

```mermaid
flowchart TD
    MS["Main 16-bit LCG: RANDOM_SEED ($FFDEA4)"] --> TO["Round Turn Order: AGI Spread + RNG(3)-1"]
    MS --> CB["Physical Combat: Inaction, Special Crit, Dodge, Crit, Spread, Curse, Double/Counter"]
    MS --> SP["Spells & Status: Spell Crit, Resistance RNG(8), SPOIT RNG(3)"]
    MS --> AT["After-Turn Recovery: STUN RNG(2), SLEEP/MUDDLE/SILENCE Masked Draws"]
    MS --> RW["Rewards & Growth: EXP RNG(16)x2, Rare Drop RNG(32), Break RNG(4), Level-Up RNG(128)x2"]
    MS --> AIM["AI Main Calls: Attack Category RNG(6), Muddled Self-Target RNG(2)"]
    MS -->|"Text Waits & Diamond Menu: GenerateRandomNumber(256)"| TC["Thinking 8-bit LCG: RANDOM_SEED_COPY High Byte ($FFDFB0)"]
    TC --> AIS["AI Thinking Calls: Script 3 RNG(3), Standby RNG(8)/RNG(2)/Direction, Spell-vs-Item RNG(2), Burst Rock RNG(6)"]
```

## 2. Core Battle and Progression RNG Rolls

### 2.1 Round Turn Order (Initiative Variance)

**Confirmed** statically and at runtime (`GenerateBattleTurnOrder`, `0x25544`; `sf2-turn-order-boundaries-v1`, `tests/fixtures/h3/turn-order-boundaries-v1.json`): every new round rebuilds `BATTLE_TURN_ORDER` across all placed, living combatants (`30` ally slots, then `30` enemy slots):

1. Extract `base = currentAGI & 0x7F` and `spread = base >> 3` (`floor(base / 8)`).
2. Draw `GenerateRandomNumber(spread)` twice (`+rng1 - rng2`) and add `GenerateRandomNumber(3) - 1`. Even when `base < 8` (`spread == 0`), the first two calls **still advance `RANDOM_SEED`** while returning `0`.
3. Store `(combatant, score)` with `score` wrapped to an **8-bit signed byte** (`-128..127`).
4. If raw `currentAGI >= 128` (bit 7 set), add a second turn entry with `base2 = floor(base × 5 / 6)` and `base2 + RNG(base2 >> 3) - RNG(base2 >> 3)` (omitting the `RNG(3) - 1` term).
5. Bubble-sort entries descending by **signed byte**; ties keep insertion order (allies precede enemies in slot order). At `AGI 127`, a positive spread can wrap raw byte `135` to signed `-121`, sorting that unit *last*.

### 2.2 Physical Attack Chain (Inaction, Dodge, Critical, Spread, Curse, Follow-Ups)

**Confirmed** across `code/gameflow/battle/battleactions/` (static 68000 source, with bounded H3 runtime confirmation noted per stage; unexercised runtime branches remain **Unknown**): before `WriteBattlesceneScript` executes, a muddled actor routed through AI attack selection first hits `DetermineMuddledBattleaction` (`0xC27A`, `code/gameflow/battle/ai/command/attack/determinemuddledbattleaction.asm`), which rolls `GenerateRandomOrDebugNumber(2)` on `RANDOM_SEED` only when self-targeting (`0` acts, `1` commits `BATTLEACTION_MUDDLED` (`5`), bypassing physical attack stages 1–8 and rolling `RNG(16)` in `createbattlescenemessage.asm` for a muddled flavor message; Bowie and enemy slot `128` are protected without RNG). Once a physical attack enters `WriteBattlesceneScript`, it traverses up to eight ordered probabilistic stages on `RANDOM_SEED` (via `GenerateRandomOrDebugNumber`):

| Stage | Source routine | RNG call & success condition | Exact probability / formula & verification scope |
| --- | --- | --- | --- |
| 1. Pre-attack inaction | `initbattlesceneproperties.asm` | `CURSE`: `RNG(4)`; `STUN`: `RNG(4)` | `1/4` (`25%`) inaction chance per active condition (static source; runtime **Unknown**) |
| 2. Special-critical animation flag | `createbattlesceneanimation.asm` | `MMNK`/`RBT` in `battlesceneScript_PerformAnimation`: `RNG(16) == 0` **before** Stage 3 (Dodge) | `1/16` (`6.25%`) sets `specialCritical(a2)` for Stage 4 (static source; runtime **Unknown**) |
| 3. Dodge | `determinedodge.asm` | Skipped if target is `SLEEP`/`STUN`; `MUDDLE` attacker → `RNG(2)==0`; `FLYING`/`HOVERING` target vs non-archer → `RNG(8)==0`; default → `RNG(32)==0` | **`0%` / `3.125%` / `12.5%` / `50%`** categorical table — **AGI has zero effect on dodge**; a dodge skips stages 4–6 (`RNG(8)` airborne dodge H3-confirmed; remaining branches static source, runtime **Unknown**) |
| 4. Critical or prowess ailment | `determinecriticalhit.asm` & `table_CriticalHitDefinitions` | 4-bit critical prowess indexes 16 entries (`RNG(n)==0`); entry `8` returns early on `(a0)==0` before checking `specialCritical(a2)`; otherwise `specialCritical(a2)` forces `d0 = 1` (still advancing `RANDOM_SEED`) | Entries `0–7`: `1/32, 1/16, 1/8, 1/4` × `+50%` (`>>1`) or `+25%` (`>>2`); entry `8`: `0%`; entries `9–15`: `1/4` Poison/Sleep/Stun/Muddle/Slow/MP-drain/Silence (`+0%` damage); `Gisarme` converts non-immune critical into Desoul cutoff (entry `0` first-attack H3-confirmed; entries `1–15`, `Gisarme`, and follow-up crit eligibility static source, runtime **Unknown**) |
| 5. Downward damage spread | `inflictdamage.asm` | `range = floor(d / 8) + 1`; two draws `RNG(range)` | `final = max(d - rng1 - rng2, 1)` — symmetric triangular distribution downward from `d` (max loss `2 × floor(d / 8)`; H3-confirmed) |
| 6. Prowess MP-drain & ally Curse backlash | `inflictailment.asm` → `inflictcursedamage.asm` | Entry `14` (`inflictAilment_AbsorbMp`) calls `spellEffect_AbsorbMp` (`3 + RNG(3)`) if target MP > 0; ally attacker with `CURSE` rolls `RNG(2) != 0` | `3–5` MP drain on entry `14` proc; `1/2` (`50%`) ally self-damage `floor(final / 8) + 1`, skipped for enemies (both static source; runtime **Unknown**) |
| 7. Double attack | `determinedoubleandcounter.asm` | 2-bit double prowess (`0..3`) → `RNG(32/16/8/4) == 0` | `3.125% / 6.25% / 12.5% / 25%`; rejected if target died, actor muddled, or same-side (settings `0` and `3` H3-confirmed; settings `1–2` static source) |
| 8. Counterattack | `determinedoubleandcounter.asm` | Target's 2-bit counter prowess (`0..3`) → `RNG(32/16/8/4) == 0` | `3.125% / 6.25% / 12.5% / 25%`; halves base damage before spread; rejected if target died, out of range, asleep, stunned, same-side, or excluded (`Burst Rock`, `Kraken Head`, `Prism Flower`, `Zeon Guard`, or attacking `Taros`; settings `0` and `3` H3-confirmed, `1–2` static source) |

### 2.3 Spells, Status Thresholds, and After-Turn Expiry

**Confirmed** across `sf2enums.asm`, `castspell.asm`, `calculatespelldamage.asm`, and `processafterturneffects.asm` (static source + bounded H3 runtime where noted):

| Spell / status category | RNG rule | Confirmed probabilities, exceptions & verification scope |
| --- | --- | --- |
| Attack-spell critical | `RNG(n) == 0` adds `floor(adjustedPower / 4)` before shared downward spread | Source enum ranges (including `castspell.asm:rjt_SpellEffects` aliases): `1/32` (`BLAZE`, `FREEZE`, `BLAST`, `DAO`, `APOLLO`, plus aliases `KATON`, `F.BALL`, `SNOW`, `BREZAD`), `1/16` (`FLAME_BREATH`, `NEPTUN`, plus alias `KIWI`), `1/8` (`BOLT`, `ATLAS`, `BUBBLE_BREATH`/`SPELL_AQUA`, plus aliases `RAIJIN`, `THUNDR`, `ODDEYE`), `0` (`DEMON_BREATH`); H3-confirmed for `BLAZE`, remaining families static source (runtime **Unknown**) |
| Shared spell damage spread | `InflictDamage`: `range = floor(d / 8) + 1`, `max(d - rng1 - rng2, 1)` | Identical two-roll downward spread as physical attacks (H3-confirmed); `HEAL`/`AURA` do not roll spread |
| Status spells (`SLEEP`, `MUDDLE 2`, `DESOUL`, `DISPEL`) | `RNG(8) >= 5 + setting` (`setting` = 2-bit `STATUS` resistance `0..3`) | Success odds by setting `0/1/2/3`: **`3/8` (`37.5%`), `2/8` (`25%`), `1/8` (`12.5%`), `0/8` (`0%` immunity)**; `DISPEL` also forces threshold `8` if target knows no spells |
| `SLOW` & `MUDDLE 1` exceptions | Fresh target `SLOW` setting `0` → threshold `0` (`100%`; recast on an already-slowed target enters a second threshold-`8` check), settings `1/2/3` → `6/7/8`; `MUDDLE 1` ignores resistance → threshold `5` (`3/8`), unless `MUDDLE 2` flag (`0x0008`) is active → threshold `8` (`0%`) | Status spells do not share one uniform resistance formula |
| `SPOIT` MP absorption | `3 + RNG(3)` per target, clamped to target's current MP | Uniform `3, 4, or 5` MP; unaffected by `SILENCE` |
| After-turn `STUN` recovery | `GenerateRandomNumber(2) == 0` | `1/2` (`50%`) chance to clear `STUN` at end of the actor's turn (static source; not exercised in `sf2-after-turn-status-lifecycle-v1` — runtime **Unknown**) |
| After-turn `SLEEP`, `MUDDLE`, `SILENCE` recovery | `GenerateRandomNumber(counter × unit)` masked by field mask `== 0` at end of the actor's turn | Actual bit-mask math yields **`1/3` at counter 3, `1/2` at counter 2, `100%` at counter 1** (counter 1 cannot produce its own mask bit; upstream comment `1/4, 1/3, 1/2` is off by one step); `MUDDLE`, `SILENCE`, `SLOW`, `ATTACK`, `BOOST` are H3-confirmed (`SLOW`/`ATTACK`/`BOOST` decrement deterministically `3→2→1→0`), while `SLEEP` remains static source (runtime **Unknown**) |

### 2.4 Rewards, Item Breakage, AI Rolls, and Level-Up Pity

**Confirmed** statically and via H2/H3 fixtures where noted:

- **Action EXP randomization (`giveexpandgold.asm`, H3-confirmed in `sf2-award-exp-randomization-v1`, `tests/fixtures/h3/award-exp-randomization-v1.json`):** after Battle 01 halving (when applicable), two ordered `RNG(16)` calls independently add `+1` if the first roll is `0` and subtract `-1` if the second roll is `0` (net `15/256` each for `+1` and `-1`, `226/256` unchanged), clamped to minimum `1` EXP. Gold is never randomized.
- **Enemy item drops (`dropenemyitem.asm`, `sf2-enemy-item-drops-v1` / `sf2-enemy-item-drop-behavior-v1`):** of `30` table entries across `22` battles, `27` drop deterministically when the enemy holds the listed item and its flag (`0–29`) is clear; **3** hardcoded boss weapons (`TAROS_SWORD`, `IRON_BALL`, `COUNTER_SWORD`) roll `RNG(32) == 0` (`3.125%`). Even if the one-time flag is already set, those three items still consume `RNG(32)` before the flag check skips delivery.
- **Used-equipment breakage (`breakuseditem.asm`, static source only — zero H3 runtime coverage, runtime Unknown):** using a breakable item equipped/held by an ally rolls `RNG(4) == 0` (`25%`) to crack fresh equipment; using already-cracked equipment destroys it deterministically.
- **AI decision rolls (static + bounded H3):** main `RANDOM_SEED` handles only `determinebattleaction.asm` attack-category `RNG(6)` (2 sites, bypassed for `AQUA 1`) and `determinemuddledbattleaction.asm` self-target `RNG(2)` (2 `GenerateRandomOrDebugNumber` sites). All **6** `j_GenerateRandomNumberUnderD6` calls run on `RANDOM_SEED_COPY`: `prioritizetargets.asm` (`TargetPriorityScript3` `RNG(3)`), `determinebattleaction.asm` (spell-vs-item `RNG(2)`), `determineaistandbymovement_1.asm` (3 sites: stay-vs-move `RNG(8)`, move-count `RNG(2)`, and valid-candidate direction `RNG(validCount)`), and `startaicontrol.asm` (`Burst Rock` `RNG(6)==4`). See [Battle AI Mechanism Dissection](battle-ai-mechanics.md#35-action-category-rng-aqua-1-bypass-and-tie-breaking).
- **Level-up stat growth & pity floor (`levelup.asm`, `sf2-calculate-stat-gain-startup-v1`):** each active stat curve (in order HP, MP, ATT, DEF, AGI; curve `NONE` consumes zero RNG) draws `GenerateRandomNumber(128)` twice: `randomizedGain = floor((projectedDelta + rng1 - rng2 + 128) / 256)`, where `projectedDelta` is the 8.8 fixed-point product `(projected - start) × thisLevelFraction` (switching to fixed `384 = 1.5 × 256` at level `30+`). If `current + randomizedGain < expectedMinimum`, the routine adds a **`+1` minimum-stat pity bonus** against the curve's stored projection.
- **Additional battle & progression RNG hooks:** Kiwi's `MNST` physical attack rolls `RNG(4) == 0` in `executeindividualturn.asm` to convert into `KIWI` spell level `0–3` (level thresholds `32 / 40 / 50`; static-confirmed in [Shared Battle Functions](../../../research/battle/battle-functions.md)); permanent stat-growth consumables (`Power Water`, `Protect Milk`, `Quick Chicken`, `Cheerful Bread`, `Bright Honey`) roll `2 + RNG(3)` (`2..4` gain) in `UseItemOnField` (`0x229EC`) and `castspell.asm` (static-confirmed in [Field Item Effects](../../../research/world/field-item-effects.md)); Blacksmith Mithril crafting (`pickmithrilweapon.asm`) rolls `BRN`/`RDBN` fallback `RNG(2)` plus weighted `[16, 8, 4, 1]` denominators (H3-confirmed in [Common Menu Engines and Services](../../../research/presentation/common-menus.md)); and repeat random battles run enemy-upgrade rolls in `upgradeenemies.asm` (static-confirmed).

## 3. Original Battle UI: Visible vs. Hidden Information Boundary

**Confirmed** across `code/common/menus/landeffectwindow.asm`, `memberscreen.asm`, `ministatuswindow.asm`, and `code/gameflow/battle/battlefunctions/` (`battlefunctions_0/1/2.asm`, `executeindividualturn.asm`): before confirming a combat command, the 1993 battle UI exposes five battlefield stat/inspection HUD windows—`BattlefieldMiniStatusWindow`, `LandEffectWindow`, `BattleEquipWindow`, `MemberScreen`, and (in Battle 44 only) `TimerWindow`—alongside the action/magic/item diamond menus (`ExecuteDiamondMenu`, `magicmenu.asm`, `itemmenu.asm`), member list (`ExecuteMembersListScreenOnMainSummaryPage`), minimap (`BuildMinimapScreen`), and settings screen (`BuildBattlefieldSettingsScreen`).

| Information class | Original 1993 battle UI state | Exact source fact or divergence |
| --- | --- | --- |
| Current HP, MP, LV, EXP, ATT, DEF, AGI, MOV, spells, items, active status | **Visible — with source-confirmed masking** | Rendered via `BattlefieldMiniStatusWindow` and `MemberScreen` (`memberscreen.asm`), with three masking rules: enemy `LV`/`EXP` display **`N/A`** (`@WriteEnemyLVandEXP`, hiding Kill-EXP level brackets); stats `>= 100` (`UNKNOWN_STAT_VALUE_THRESHOLD = $64`) display as **`??`** while `AGI` is masked with `DISPLAYED_AGI_VALUE_MASK = $7F` (hiding bit 7's second-turn flag); and `MemberScreen` skips spells lacking `SPELLPROPS_BIT_AFFECTEDBYSILENCE` (hiding `SPOIT` and breath skills) |
| Terrain defense readout (`LAND EFFECT`) | **Visible — overstated vs. math** | `landeffectwindow.asm` executes **`mulu.w #15,d0`**, displaying **`0% / 15% / 30%`**, whereas `calculatedamage.asm` multiplies by `256/256`, `230/256` (**≈10.2%** reduction), and `205/256` (**≈19.9%** reduction) |
| Combat forecast (predicted HP loss / lethal preview) | **Hidden** | No pre-confirmation combat forecast window exists in `battlefunctions` |
| Dodge, critical, double-attack, counterattack, and ailment rates (`prowess`) | **Hidden** | Packed prowess byte is never rendered on `MemberScreen` or target cards |
| Elemental and status resistance (`0..3` settings) | **Hidden** | Packed resistance word is never displayed in battle or member inspection |
| Exact round turn-order queue (`BATTLE_TURN_ORDER`) | **Hidden** | Only current actor is focused; players see raw (bit-7 masked) `AGI`, not the randomized queue |
| Status-spell hit odds, remaining status counters (`1–3`), and AI triggers | **Hidden** | Buff and ailment counters (`ATTACK`/`BOOST`/`SLOW`/`SLEEP`/`MUDDLE`/`SILENCE`) show presence markers only, without turn count or hit `%`; AI polygons and difficulty scripts are invisible |

## 4. Source-Confirmed RNG Quirks and Determinism Traps

Every entry below is **Confirmed** directly in the pinned 68000 source and H2/H3 fixtures:

| # | Source-confirmed quirk or trap | Mechanical consequence in USA SF2 |
| --- | --- | --- |
| 1 | **`GenerateRandomNumber(0)` still advances `RANDOM_SEED`** | Low-AGI units (`AGI < 8`, `spread = 0`) consume two RNG steps during turn-order generation despite always receiving `0` from both calls. |
| 2 | **`LandEffectWindow` `mulu.w #15,d0` display mismatch** | Displays `15%` (plains) and `30%` (forest/grass) while actual integer multipliers (`230/256`, `205/256`) reduce damage by only `~10.2%` and `~19.9%`. |
| 3 | **After-turn recovery comment vs. bit-mask math (`processafterturneffects.asm`)** | `SLEEP`/`MUDDLE`/`SILENCE` early-clear draws test `(RNG(counter × unit) & mask) == 0`, yielding **`1/3`, `1/2`, `100%`** rather than the upstream comment's `1/4, 1/3, 1/2`. |
| 4 | **`GenerateRandomNumberUnderD6` comment discrepancy & retry length** | Returns `0..range-1` (not lower bound `2`), exits immediately for `0, 1, 128..255`, and can run long retry chains (e.g., 57 steps in `random-services-v1.json`) on the big-endian high byte of `$FFDFB0`. |
| 5 | **Text-wait & diamond-menu high-byte overwrite + non-decision consumers** | `symbol_wait1`, `@wait2`, and `ExecuteDiamondMenu` are the exact three sites overwriting `$FFDFB0`'s high byte with `GenerateRandomNumber(256)`, so text-wait and menu VInt polling cadence shifts both `RANDOM_SEED` and subsequent thinking-AI rolls (alongside non-decision `RANDOM_SEED` draws in `NumberPrompt` and battle-scene animations). |
| 6 | **Rare drop consumes `RNG(32)` even on set flag + unreachable `RNG(3)` tail** | `dropenemyitem.asm` rolls `RNG(32)` for `TAROS_SWORD`/`IRON_BALL`/`COUNTER_SWORD` before checking the one-time drop flag, and jumps unconditionally over a dead `j_IsBattleUpgradable` + `RNG(3)` branch. |
| 7 | **Turn-order signed-byte wrap & `INCREASE_DOUBLE` prowess mask bug** | `AGI 127` can roll raw byte `135` (signed `-121`) and sort last; equipping `Ninja Katana` (`INCREASE_DOUBLE`) masks off `NINJ`'s `1/8` counter bits and resets counter prowess to `1/32` (`0x94 → 0x24`). |

## 5. Evidence Basis, Fixtures, and Open Boundaries

Every original-game claim on this page is bound to the pinned USA retail ROM (`SHA-256: 9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`) and `ShiningForceCentral/SF2DISASM` commit `c834c652b6862bc5679fd7f69a38a7093206efc6`. Unreproduced caller-visible timing, complete multi-turn distributions, and untested item/class combinations remain **Inferred** where statically chained or **Unknown** where unverified at runtime.

| Evidence surface | Status | Canonical owner & executable fixture | Explicit open boundary (**Unknown**) |
| --- | --- | --- | --- |
| Main 16-bit LCG, debug directional override & 6-entry RNG service surface | **Confirmed** (static + H3 runtime) | [Randomness Services](../../contracts/system/randomness.md) · [Technical Services](../../../research/system/technical-services.md#rng-service-contract) · `sf2-rng-generate-random-number-v1` (`tests/fixtures/h3/rng-v1.json`) · `sf2-rng-debug-override-v1` (`tests/fixtures/h3/debug-rng-v1.json`) · `sf2-random-services-matrix-runtime-v1` (`tests/fixtures/h3/random-services-v1.json`) | Full natural text/menu/AI caller loop timing and cross-caller seed-copy lifetime |
| Turn-order randomization, double turn & signed-byte wrap | **Confirmed** (static + H3 runtime) | [Battle Control Lifecycle](../../contracts/battle/battle-control-lifecycle.md#turn-order-construction) · [Runtime RNG & Battle Math](../../../research/battle/runtime-rng-and-battle-math.md#confirmed-statically-and-at-runtime-turn-order-score) · `sf2-turn-order-boundaries-v1` (`tests/fixtures/h3/turn-order-boundaries-v1.json`) | Status-modified AGI interactions and multi-actor `AGI >= 128` rounds |
| Physical dodge, land effect, critical, spread, double/counter & follow-up gates | **Confirmed** (static + bounded H3 runtime) | [Physical Combat Resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) · `sf2-physical-damage-land-archer-v1` (`tests/fixtures/h3/physical-damage-v1.json`) · `sf2-physical-damage-application-v1` (`tests/fixtures/h3/physical-damage-application-v1.json`) · `sf2-successful-airborne-dodge-v1` (`tests/fixtures/h3/dodge-v1.json`) · `sf2-attack-chain-double-counter-v1` (`tests/fixtures/h3/attack-chain-v1.json`) | Runtime execution of static-only branches (`CURSE`/`STUN` inaction, `SLEEP`/`STUN`/`MUDDLE` dodge, `MMNK`/`RBT` special crit, crit/ailment entries `1–15`, `Gisarme`, ally `CURSE` backlash, double/counter settings `1–2`) and follow-up critical eligibility |
| Spell resistance, critical, status thresholds & after-turn counter expiry | **Confirmed** (static + bounded H3 runtime) | [Spell Damage Resolution](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline) · `sf2-spell-damage-resistance-v1` (`tests/fixtures/h3/spell-damage-resistance-v1.json`) · `sf2-after-turn-status-lifecycle-v1` (`tests/fixtures/h3/after-turn-status-lifecycle-v1.json`) | Runtime `STUN`/`SLEEP` after-turn recovery (not in `sf2-after-turn-status-lifecycle-v1`), non-`BLAZE` spell-crit branches, and full multi-turn natural expiry runs |
| EXP randomization, rare boss drops, item breakage, level-up pity & extra RNG hooks | **Confirmed** (static + bounded H3 runtime; `breakuseditem.asm` static-only) | [Battle Actions](../../../research/battle/battle-actions.md) · [Level-Up Contract](../../contracts/party/level-up.md#confirmed-original-sequence) · [Common Menu Engines and Services](../../../research/presentation/common-menus.md) · `sf2-award-exp-randomization-v1` (`tests/fixtures/h3/award-exp-randomization-v1.json`) · `sf2-enemy-item-drops-v1` (`tests/fixtures/h2/enemy-item-drops-v1.json`) · `sf2-enemy-item-drop-behavior-v1` (`tests/fixtures/h3/enemy-item-drop-behavior-v1.json`) · `sf2-calculate-stat-gain-startup-v1` (`tests/fixtures/h3/stat-gain-v1.json`) | Runtime item-breakage (`breakuseditem.asm`, zero H3 coverage), Kiwi Flame Breath conversion, permanent-growth consumable rolls, and natural campaign drop frequencies |

[简体中文版](../../zh-CN/synthesis/themes/randomness-and-combat-variance.md) · [Randomness & Transparency 30-Year Analysis](../analyses/srpg-randomness-and-transparency.md) · [Battle Numbers](battle-numbers.md) · [Remake Design Map](../../design-map.md)
