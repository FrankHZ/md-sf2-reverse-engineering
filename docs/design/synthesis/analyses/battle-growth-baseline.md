# Battle Analysis Growth Baseline

[中文](../../zh-CN/synthesis/analyses/battle-growth-baseline.md) ·
[Per-battle index](battle-design-index.md) ·
[Battle numbers and growth](../themes/battle-numbers.md)

Use this pilot to look up an ally's representative base stats at a specified level for
[#2467](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2467). The input is the
**character, class, displayed level, and promotion history**. These samples all start at level 1
in the joining class with no promotions. A promoted row would need the promotion level, route,
and inherited state. The pilot assumes ordinary play without rerolling growth, permanent stat
items, hidden best-in-slot equipment, or temporary stat effects.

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

Review this method before extending the roster, levels, or promotion routes.
