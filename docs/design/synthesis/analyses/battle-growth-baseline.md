# Battle Analysis Growth Baseline

[中文](../../zh-CN/synthesis/analyses/battle-growth-baseline.md) ·
[Per-battle index](battle-design-index.md) ·
[Battle numbers and growth](../themes/battle-numbers.md)

Can Jaha take two ordinary hits from Battle03's Huge Bat before Sarah acts? At full HP on
0% land effect, the Lv1 sample falls on the second hit. The Lv6 sample loses just 2 HP.
**Inferred:** check the front line again when the party changes. The Bat can still fly over
rough ground and threaten someone else. [Compare the hits](battle-interest-pilot.md#battle03-compared-with-battle02)

To try another party, [choose the two levels](#use-the-two-comparison-levels), then look up the
**character, class, displayed level, and promotion history**. The early samples start at Lv1
in the joining class. The promotion samples specify the route and inherited state at a Lv20
rite. Both comparisons assume ordinary play without rerolling growth, permanent stat items,
hidden best-in-slot equipment, or temporary stat effects.

## Estimate base stats from the cumulative curve

**Confirmed** inputs come from the existing growth extraction (30 allies, 59 class records).
Each stat has a starting value, a projected level-30 value, and a curve. The original rounds a
randomized gain on every level-up and adds one point if the resulting stat falls below the
cumulative target. [Growth evidence](../../../research/party/ally-growth.md) ·
[Level-up contract](../../contracts/party/level-up.md#confirmed-original-sequence)

**Inferred** representative stats use that cumulative target directly. The curve supplies a stable,
hand-checkable anchor for comparing levels without accumulating per-level rounding or choosing
an RNG trajectory. The game's `expectedMinimum` is a trigger for the one-point correction. A
realized stat can fall on either side of the target. The projection supplies neither a guaranteed
minimum nor a mathematical expectation. **Unknown** here are the distribution of natural growth
and the party levels and equipment players actually bring into each battle.

```text
base(L) = start + floor(((projected30 - start) * cumulative(L) + 128) / 256)
```

Apply the formula to each active stat curve. At level 1 use `start`. For `NONE`, keep `start`
at every sampled level. HP and MP are maxima. ATT, DEF, and AGI are base values. For these rows,
look up the cumulative fractions in pinned `SF2DISASM` `c834c652b6862bc5679fd7f69a38a7093206efc6`.
Under `disasm/data/stats/allies/`, use `growthcurves.asm:table_StatGrowthCurves` and the first class
blocks in `stats/allystats00.asm`, `stats/allystats01.asm`, and `stats/allystats03.asm`.

| Curve | Lv1 | Lv2 | Lv6 | Lv9 |
| --- | ---: | ---: | ---: | ---: |
| `LINEAR` | 0 | 8 | 44 | 70 |
| `EARLY` | 0 | 11 | 53 | 82 |

For example, Sarah's `EARLY` MP starts at 10 and projects to 42 at Lv30. At Lv9 the calculation
is `10 + floor((32 × 82 + 128) / 256) = 20`.

## Base stat samples

| Ally / class | Lv | Max HP | Max MP | Base ATT | Base DEF | Base AGI |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Bowie / `SDMN` | 1 | 12 | 8 | 6 | 4 | 4 |
| Bowie / `SDMN` | 2 | 13 | 8 | 7 | 5 | 5 |
| Bowie / `SDMN` | 6 | 20 | 10 | 12 | 10 | 10 |
| Bowie / `SDMN` | 9 | 25 | 11 | 15 | 13 | 13 |
| Sarah / `PRST` | 1 | 11 | 10 | 6 | 5 | 5 |
| Sarah / `PRST` | 2 | 12 | 11 | 7 | 6 | 6 |
| Sarah / `PRST` | 6 | 16 | 17 | 9 | 8 | 9 |
| Sarah / `PRST` | 9 | 19 | 20 | 11 | 10 | 12 |
| Jaha / `WARR` | 1 | 9 | 0 | 9 | 7 | 4 |
| Jaha / `WARR` | 2 | 10 | 0 | 10 | 8 | 5 |
| Jaha / `WARR` | 6 | 16 | 0 | 14 | 14 | 8 |
| Jaha / `WARR` | 9 | 19 | 0 | 17 | 17 | 11 |

## Equipment and learned spells

Hold each ally's equipped starting weapon fixed at both comparison levels. In this setup
equipped ATT = base ATT + weapon bonus. For example, Jaha at Lv6 has base ATT 14 and equipped
ATT 19. An already refreshed ATT value includes equipment. Use it directly in a damage calculation.
The selected starting weapons have no DEF or AGI bonus. Weapon sources are
`allystartdefs.asm:table_AllyStartDefinitions` and `disasm/data/stats/items/itemdefs.asm`
(records 71, 85, 33). [Current and derived stats](../../contracts/party/level-up.md#confirmed-current-and-derived-stat-refresh)

| Ally | Equipped starting weapon | ATT bonus | Learned spell progression in the sampled range |
| --- | --- | ---: | --- |
| Bowie | Wooden Sword | +3 | `EGRESS` from Lv1 |
| Sarah | Wooden Rod | +3 | `HEAL 1` from Lv1, adds `DETOX 1` at Lv4, upgrades to `HEAL 2` at Lv7 |
| Jaha | Short Axe | +5 | None |

Read the spells from the same class records. Start with spells learned at joining and apply the
matching thresholds in order. Use the highest rank learned for each spell. The spell list and
available MP are separate inputs to a threat comparison.

## Cross the promotion boundary

**Confirmed** for the ordinary Church routes `SDMN → HERO` and `MAGE → WIZ` at Lv20.
Promotion keeps max and current HP/MP, base ATT/DEF/AGI, learned spells, and the
equipped weapons used here. It loads the new class's movement allowance, movement type,
resistance and combat prowess, then refreshes derived stats with status and equipment.
These routes keep the same base movement (6 for Bowie, 5 for Kazin) and resistance (none).
Bowie's double and counter rates and Kazin's counter rate increase. The rite ends at displayed
Lv1 with 0 EXP. For EXP from damage and kills, promoted Lv1 counts as effective Lv21. Use the
displayed level for the promoted growth curve and the effective level for EXP.
[Church contract](../../contracts/party/service-interactions.md#church-source-boundary) ·
[Ally class and promotion tables](../../contracts/party/ally-definition-data.md#class-and-promotion-definition-topology)

**Inferred** comparison method. Project the unpromoted Lv20 row with the
[existing cumulative formula](#estimate-base-stats-from-the-cumulative-curve) and carry those
values into promoted Lv1 as the assumed inherited state. The estimate for later displayed
levels through 30 adds the cumulative gain from the promoted class.

```text
promotedEstimate(L) = inherited + base_promoted(L) - base_promoted(1)
```

Here `base_promoted` uses the same cumulative formula with the promoted class record. Its
Lv1 values are curve inputs. They happen to match the projected Lv20 stats shown here.
A different inherited state keeps its own starting values. Original level-ups use the promoted
curve's per-level fraction, per-level rounding and RNG. The one-point correction compares
the actual stat plus that level's randomized gain with the promoted class's cumulative target.
The comparison rounds cumulative growth once and leaves out that correction. For example, Bowie's assumed 42 HP carries into `HERO` Lv1.
The Lv2 curve contributes 2 HP from the 42-to-102 projection and `LINEAR` fraction 8,
giving 44. With 43 inherited HP, the same projection gives 45. Actual promotion states
and later rolls are **Unknown**. Use a sourced inherited state in place of the Lv20
projection when a suitable comparison provides one.

## Two ordinary promotion samples

Assume both allies are active and reach Lv20 before taking their regular promotion. Kazin
joins as a Lv4 `MAGE` before Battle04. His Lv20 HP and MP use the stored class curve from Lv1
as a projection anchor. The displayed Lv20 → Lv1 → Lv2 sequence maps to EXP levels 20 → 21 → 22
for both examples. A comparison using `L_ref` or `L_grind` must still declare whether the rite has
happened before using a promoted row.
[Kazin's recruitment](../../../research/chapters/grans-opening/battle03-to-battle04-content-route.md#hawel-house-content-and-caller-state)

Hold Steel Sword on Bowie and Power Stick on Kazin across the rite. Both are ordinary
purchases from early Hassan, where the Church and this counter are available before Battle18.
The counter uses zero-based index 6 (the “Weapon shop 7” comment). The merchant using index 7
appears on fresh entry after Battle18 completion. Steel Sword is legal for `SDMN/HERO` and adds
16 ATT. Power Stick is legal for `MAGE/WIZ` and adds 15 ATT, with no HP, MP or spell-power
bonus. The comparison assumes the purchases and keeps that loadout in the later row.
[Hassan entry and shop timing](battle15-17-interest.md#legal-party-equipment-and-hits)

| Bowie / displayed Lv | Max HP | Max MP | Base ATT | Base DEF | Base AGI | Equipped ATT | Learned spells (MP) |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| `SDMN` 20 | 42 | 14 | 28 | 25 | 24 | 44 | `EGRESS` (8) |
| `HERO` 1 | 42 | 14 | 28 | 25 | 24 | 44 | `EGRESS` (8) |
| `HERO` 2 | 44 | 14 | 29 | 27 | 26 | 45 | `EGRESS` (8), `BOLT 1` (8) |

| Kazin / displayed Lv | Max HP | Max MP | Highest learned `BLAZE` (MP) | Other learned spells (MP) |
| --- | ---: | ---: | --- | --- |
| `MAGE` 20 | 26 | 40 | `BLAZE 2` (6) | `MUDDLE 1` (6), `DISPEL 1` (5), `DESOUL 1` (8) |
| `WIZ` 1 | 26 | 40 | `BLAZE 2` (6) | `MUDDLE 1` (6), `DISPEL 1` (5), `DESOUL 1` (8) |
| `WIZ` 2 | 27 | 41 | `BLAZE 3` (10) | `MUDDLE 1` (6), `DISPEL 1` (5), `DESOUL 1` (8) |

Both promoted classes reuse their first class's learn list. The rite preserves the old
spellbook. On the next level-up the spell check reaches exactly effective Lv22, so Bowie
learns `BOLT 1` and Kazin upgrades `BLAZE 2 → 3`. Kazin learned `BLAZE 2`, `MUDDLE 1`,
`DISPEL 1` and `DESOUL 1` at base Lv5, 9, 13 and 18.
[Spell learning evidence](../../contracts/party/level-up.md#confirmed-projection-cap-and-spell-boundaries)

Kazin's first gain is stronger fire magic even with the same HP, MP and spell rank.
Against a fire-neutral target with no critical, `BLAZE 2` goes from 8–10 damage per target
before promotion to 10–12 after it. `BLAZE 3` at `WIZ` Lv2 deals 14–18 under the same
conditions. Both ranks reach 1–2 tiles with radius 1. Starting at full MP and spending it
only on the listed rank gives six casts at `WIZ` Lv1 or four at Lv2. Current MP in a
particular fight and target resistances affect the usable damage.
[Spell power, resistance and spread](../../contracts/battle/spell-resolution.md#1-resolve-base-power-and-caster-adjustment)

Source references for these samples follow the same pinned revision.

- `churchactions_1.asm:ChurchMenu`, `newgame.asm:Promote/LoadAllyClassData`,
  `updatecombatantstats.asm:UpdateCombatantStats`, `classes/promotions.asm`,
  and `classes/classdefs.asm` give the rite, class defaults and refresh.
- `levelup.asm:LevelUp/CalculateStatGain`, `earnexp.asm:battlesceneScript_GetKillExp`,
  `allystats00.asm`, `allystats04.asm`, and `spelldefs.asm` give growth, EXP, and spell inputs.
  The curve numerators are `LINEAR/EARLY = 167/181` at Lv20 and
  `LINEAR/EARLY/LATE/EARLYANDLATE = 8/11/6/12` at Lv2.
- `Map9_EntityEvent5/7`, `shopactions.asm:GetShopInventoryAddress`,
  `shopinventories.asm`, `itemdefs.asm` records 60 and 89, and
  `itemstats.asm:IsWeaponOrRingEquippable` give the Church, stock and equip checks.

## Use the two comparison levels

- **`L_ref`** is a representative level assumption. Prefer a sourced controlled party reference
  when its state fits the comparison. For a shared scalar comparison without comparable
  references, use the spawn-count-weighted median effective level of ordinary enemies (lower
  middle for an even roster), then adjust to a legal joining level or class as needed. This
  choice gives a reproducible comparison anchor. Actual player-average levels are **Unknown**.
- **`L_grind`** is the proposed last nonzero base kill-EXP bracket against the highest-level
  ordinary enemy (enemy level +6). Check rare high-level enemies and bosses separately and
  document the repeat setup if it changes the roster. Subtract the target's stored level from
  the actor's effective level. Differences below 3 and at 3/4/5/6 yield base kill EXP of
  50/40/30/20/10. From +7 the base is zero, but the final award has a minimum of 1 and
  healing and support use separate rules.
  This is an EXP taper reference. Characters can still gain levels beyond it. Write EXP
  effective level and displayed class/level separately for promoted allies.
  [EXP rules](../../contracts/battle/combat-resolution.md#9-award-confirmed-battle-01-exp)

The unupgraded first-visit rosters illustrate only the level selection. All six Battle03 enemies
have stored level 0 (records 0, 1, 40 of `disasm/data/stats/enemies/enemydefs.asm`). This gives
a median of 0 (adjusted to the allies' joining level 1) and a taper reference of Lv6. Battle04 has
three level-0 Bats, three level-2 Soldiers, and two level-3 Archers, giving a median of 2
and a taper reference of Lv9. The Bat remains part of the ordinary roster in both cases. No repeat-roster or time-to-grind claim follows. The controlled party
snapshots already cited in the Battle03 analysis cover different comparison conditions.
[Battle03 analysis](battle03-first-flier.md) · [Battle04 analysis](battle04-galam-ambush.md) ·
[Battle03 enemy refresh](../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md#enemy-refresh-the-bats-item-and-completed-repeats) ·
[Battle04 enemy refresh](../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md#all-selected-combatants-and-refresh)

Now check Jaha against the same ATT 15 at each level. His Short Axe changes only his offense.
At Lv1, 9 HP and DEF 7 give 6–8 damage per hit. At projected Lv6, 16 HP and DEF 14 give 1.
Even the [controlled Lv3 example](battle03-first-flier.md#3-decision-changing-numbers-why-the-bat-shifts-risk)
survives two hits with 2 HP left. If you have current stats, use them directly and check
**current HP > twice the maximum ordinary damage** for survival across that whole range.
This assumes two landed single hits with unchanged stats and no other damage or healing.
