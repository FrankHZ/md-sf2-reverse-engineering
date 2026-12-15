# Battle04: How far should you chase the Archer?

[中文](../../zh-CN/synthesis/analyses/battle04-galam-ambush.md) ·
[Per-Battle Index](battle-design-index.md) ·
[Battle03: First Flier on the Same Terrain](battle03-first-flier.md) ·
[Pre-Voyage Coverage](pre-voyage-battle-model-coverage.md)

Lemon orders the party taken alive. Why fight carefully if both victory and defeat lead
to Galam prison? **Defeat costs half your gold and ends the ambush.** If you want another
attempt with your money intact, escape while you still can. If you want to win, the first
decision is whether to step one column east.

## The first step out of the corner

**Confirmed** for a fresh first encounter on Normal. On the same 22×30 road as Battle03,
the party now starts in the northwest (`X4–6, Y6–7`). Assume Bowie, Sarah, Chester, Jaha
and newly recruited Kazin are alive and active. Lemon and the extra guards stay in the
opening scene. Of the eight opponents, only the Soldier at `(8,12)` and Bat at `(7,14)`
start free to attack. Neither has to wait for the party to move.

From `X = 6`, even one step east can change that. Each row below assumes the first
successful check of just that region, with all enemies still alive. Checks use living
allies' positions. Enemy positions here are starting points, not predicted destinations.

| Where an ally stands | Who can join the opening pair |
| --- | --- |
| All stay within `X <= 6, Y <= 12` from the start | No one else. The Bat can still fly around the front line. |
| East to `X = 7, Y <= 12` | Soldier `(14,10)`, Archer `(13,12)` and Bat `(15,20)`. That makes **five**. |
| South to `Y = 13, X <= 6` | Bat `(8,23)` with orders to follow Bowie and Bat `(15,20)` with orders to follow the deeper Archer. Both Archers stay on standby. |

The eastern and southern regions overlap. The eastern one spans `X7–19, Y0–29`, the
southern one `X0–21, Y13–29`. A third covers `X0–20, Y0–29, X + Y >= 20`. It admits
the deeper Soldier `(11,18)` and Archer `(17,21)` and can also release the eastern
Soldier and forward Archer. The Bat at `(15,20)` responds to east or south. Before
activation the two waiting Soldiers and forward Archer can shift locally. The other
three waiting enemies stay put. [Region checks and orders](../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md#three-regions-first-activation-and-control-endpoint)

## Can Kazin hit the Archer without drawing the second one?

**Inferred:** if Sarah needs a turn for `HEAL 1` or Kazin is exposed, finish the
opening pair inside the corner. Go south first if you can handle two fliers but want to delay
both bows. If the front line can finish the opening pair quickly and cover the casters,
moving east early can bring the first Archer closer. Check its actual position before
following it.

At `(13,12)` the Archer's coordinates sum to 25. From the northern strip
(`Y <= 12, X + Y < 20`) an ally's sum is at most 19. The gap alone costs at least
**six tiles**. Neither a melee attack nor `BLAZE 1` reaches that starting square
without crossing the diagonal. But the Archer can come within two tiles of the
strip while still on the far side. **Check the distance from a reachable casting
tile.** If the shot is available, Kazin can cast without crossing. The Archer's actual route
and the availability of such a tile remain **Unknown**.

| Enemy | HP / final ATT / DEF / AGI / MOV | What can reach the party |
| --- | --- | --- |
| 3 Galam Soldiers | 11 / 15 / 10 / 8 / 6 | Short Axe at distance 1 |
| 3 Huge Bats | 11 / 15 / 8 / 8 / 6 | Flying melee at distance 1, possible Sleep on a critical. The two carried Herbs cannot supply AI healing. |
| 2 Galam Archers | 15 / 15 / 10 / 10 / 5 | Exactly distance 2. An adjacent Archer must change position to shoot that ally, but can still shoot someone else. |

**What the spell buys.** Against fire-neutral Soldiers and Archers, Kazin's single-target
[`BLAZE 1`](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline) costs 2 MP at
range 1–2 and bypasses DEF. An ordinary cast deals 6, leaving an undamaged Archer at 9 HP
(7 damage on a critical, `RNG(32) = 0`). Against DEF 10, ATT 11 or less gives just 1
per ordinary hit. ATT 14–16 gives 4–6 on 0% land effect or 3–5 on displayed 15%.
[Compare finishing attacks](battle-interest-pilot.md#battle04-compared-with-battle03)

**What the position costs.** At distance 2 Kazin is also in bow range. An Archer
scores 9–11 and a Bat 7–9. If both can reach the same DEF 6 ally and hit before
Sarah heals, each ordinary hit deals 7–9 on 0% or 6–8 on displayed 15%.
Two such hits defeat a 12 HP target on either tile. For these physical examples truncate
`max(ATT − DEF, 1)` times `256/256` or `230/256` to `d`, subtract two draws of
`0..floor(d/8)` and keep at least 1. Assume unchanged stats and single hits without
criticals or counters. Actual party stats, MP, turn order and targets remain **Unknown**.

## Decide before Bowie falls

The deeper Archer uses the leader AI. Killing it alone cannot end this fight.

| First attempt | Result |
| --- | --- |
| All eight defeated, Bowie alive | Keep gold and earned EXP. Lemon's capture scene takes the party to Galam prison. |
| Bowie reaches 0 HP, even if the last enemy falls too | Keep `floor(gold/2)`. The defeat branch marks the battle complete and sends the party to Galam without Lemon's victory scene. |
| Cast `EGRESS` (8 MP) or use an Angel Wing | Keep gold and leave the ambush open for another attempt. Return to Hawel's house if its retreat point is still current, otherwise follow the current destination. |

On the first prison wake-up, even fallen allies recover full HP and MP. The missing
gold stays gone. **Inferred:** if the only way to pursue the Archer now would expose
Bowie to a fatal hit, waiting or escaping can still save that money.

**Rules and results**
[Battle04 opening/initialization/control](../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md) ·
[Battle03→04 admission](../chapters/grans-opening/battle03-outcome-through-battle04.md) ·
[Battle04→05 outcomes](../chapters/grans-opening/battle04-outcomes-through-battle05.md) ·
[Combat resolution](../../contracts/battle/combat-resolution.md) ·
[Spell resolution](../../contracts/battle/spell-resolution.md) ·
[Battlefield navigation](../../contracts/battle/battlefield-navigation.md)

Separate remake references — [campaign](../../../../remake/docs/application/pre-voyage-campaign.md#battle04-and-the-galam-prison-handoff) · [capability status](../../../../remake/docs/capability-status.md#campaign-feature-trace)
