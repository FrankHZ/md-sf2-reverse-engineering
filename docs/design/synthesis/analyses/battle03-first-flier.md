# Battle03: Containing the First Flier Before Pushing North

[中文](../../zh-CN/synthesis/analyses/battle03-first-flier.md) ·
[Per-Battle Index](battle-design-index.md) ·
[Battle04: Same Terrain, Inverted Ambush](battle04-galam-ambush.md) ·
[Pre-Voyage Coverage](pre-voyage-battle-model-coverage.md)

Can Jaha finish a nearby Ooze and still turn back to help Sarah? On the road to Hawel's
house, a Huge Bat can fly in from the southwest while Jaha is looking northwest.
**Inferred:** take the early attack if it removes a threat without costing the party
its answer to the Bat. Otherwise keep the available allies close enough to fight on two sides.

## 1. How far north can the party fight on its own terms?

**Confirmed** for the first encounter on Normal. On this 22×30 road the twelve starting
positions lie in the southeast (`X15–18, Y19–24`). At most Bowie, Sarah, Chester and Jaha
can fight here. Fallen allies stay out. Even if Kazin followed from Yeel, he joins the
force only later at Hawel's house. Count the attacks those present can actually make.

All six enemies fight at distance 1 and have no spells. Coordinates are local to the battle.

| Enemy | Can act normally from the start | On standby | HP / ATT / DEF / AGI / MOV |
| --- | --- | --- | --- |
| Huge Bat | `(8,26)` | — | 11 / 15 / 8 / 8 / 6 |
| Huge Rat | `(13,12)` | `(6,7)` | 10 / 12 / 8 / 7 / 6 |
| Ooze | `(9,14)`, `(14,16)` | `(5,8)` | 9 / 11 / 6 / 5 / 4 |

The nearer Ooze starts on row 16. The northern Rat and Ooze switch out of standby
on a successful region check for a living ally inside **`X0–19, Y0–15`**, edges included.
They can shift near their starting points even before that. Keeping everyone at `Y >= 16`
from the start leaves those two on standby. The other four can already act.
[Region checks and standby](../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md#region0-first-round-activation-and-control-endpoint)

## 2. Who can cover Sarah if the Bat gets there first?

Rough ground can slow the ground group while the Bat flies across. The Bat's AGI 8
scores 7–9 against the Oozes' 4–6. Its critical can inflict Sleep. A sleeping Sarah
cannot heal, and a sleeping frontliner cannot move back for help. The Bat cannot use
its own Herb to heal. You can plan the next attack around its remaining HP, but
cannot count on picking up that Herb.

**Inferred:** if several allies can reach the Bat, stop short of the northern region
and focus their attacks. Sarah needs 3 MP and a position within one tile for `HEAL 1`.
Waiting costs ground and the four threats could converge. If instead an exposed Ooze
can be finished before contact, press northwest while keeping that healing position
and an attacker in reach of the back line. Chasing the Rat into the rectangle risks
adding two opponents while the party is spread out.

## 3. Decision-Changing Numbers: Why the Bat Shifts Risk

**Bounded assumption:** Normal difficulty, first entry, Bowie, Sarah and Jaha alive, ordinary
single physical hits under the
[combat resolution contract](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline)
(`max(ATT − DEF, 1)`, truncated by `256/256` on `0%` land effect or `230/256` on displayed `15%` land effect,
then two downward random draws of `0..floor(damage/8)`). Because natural player levels arriving from
Battle02 are **Unknown**, compare two explicit reference loadouts rather than inventing a "typical"
party:

- **Level 1 comparison** (controlled baseline [`battle01-to-battle02-party.json`](../../../../remake/reference/inputs/battle01-to-battle02-party.json)):
  Bowie `12 HP / DEF 4 / ATT 9`, Sarah `11 HP / DEF 5`, Jaha `9 HP / DEF 7 / ATT 14`.
- **Carried post-Battle02 snapshot** ([`yeel-to-battle03-party.json`](../../../../remake/reference/inputs/yeel-to-battle03-party.json)):
  Bowie Lv3 `16 HP / DEF 6 / ATT 11 / AGI 7`, Sarah Lv2 `12 HP / DEF 6 / MP 11 / AGI 6`, Jaha Lv3
  `12 HP / DEF 10 / ATT 16 / AGI 6`. Chester has 0 HP in this snapshot. Without a revival,
  no one can count on him to finish the Bat.

| Conditional exchange (Huge Bat: Normal `ATT 15`, `11 HP`, `DEF 8`) | `0%` land effect | displayed `15%` land effect | Tactical consequence (**Inferred**) |
| --- | --- | --- | --- |
| Bat → Lv1 Bowie (`DEF 4`, `12 HP`) | **`9–11`** | **`7–9`** | A Rat or Ooze can finish Bowie on the same terrain. Two Bat hits defeat him. |
| Bat → Lv1 Jaha (`DEF 7`, `9 HP`) | **`6–8`** | **`7`** | Two ordinary Bat hits defeat Jaha. |
| Bat → Lv3 Jaha (`DEF 10`, `12 HP`) | **`5`** | **`4`** | Two hits leave 2 or 4 HP. Check other attackers before pressing on. |
| Lv3 Jaha (`ATT 16`) → Bat (`DEF 8`, `11 HP`) | **`6–8`** | 7 if setting 1 applies | One hit leaves at least 3 HP. Plan another attack. |

The columns compare effective target settings. They do not establish a particular
landing tile for the flier. Assume full HP, unchanged stats, no healing, criticals,
doubles or counters. At zero land effect, Lv3 Jaha can survive two hits, but he
cannot promise the same protection to Sarah. With DEF 6 and 12 HP she takes
7–9 per hit. **Inferred:** a stronger Jaha can afford to push sooner only if the
Bat cannot catch Sarah alone.

## 4. When the line breaks

Bowie at 0 HP takes priority over victory. Defeat halves gold and sends the party
to its retreat point. `EGRESS` (8 MP) or an Angel Wing gives up this attempt without
the gold penalty. The first fresh opening sets Yeel even if you skipped the visit.
Later entries that skip the opening use the current retreat point. Neither escape
nor defeat clears the fight.

Winning requires all six enemies down with Bowie alive. That puts the party back on
the overworld. The house scene recruits Kazin and opens the next battle separately.
Natural approach order, party growth, exact dodge and Sleep odds, and the actual
walk to the house remain **Unknown**. Completed repeats may change the enemy types.

**Rules and results**
[Battle03 initialization/control](../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md) ·
[Battle02→03 admission](../chapters/grans-opening/battle02-outcome-through-battle03.md) ·
[Battle03→04 outcome](../chapters/grans-opening/battle03-outcome-through-battle04.md) ·
[Combat resolution](../../contracts/battle/combat-resolution.md) ·
[Battlefield navigation](../../contracts/battle/battlefield-navigation.md) ·
[Battle control lifecycle](../../contracts/battle/battle-control-lifecycle.md)

Separate remake references — [campaign](../../../../remake/docs/application/pre-voyage-campaign.md#ordinary-new-game-through-the-battle03-return) · [capability status](../../../../remake/docs/capability-status.md#campaign-feature-trace)
