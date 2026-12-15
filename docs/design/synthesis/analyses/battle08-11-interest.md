# Battle08–11 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle08-11-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Battle05–07](battle05-07-interest.md) ·
[Growth baseline](battle-growth-baseline.md)

**Should the toughest enemy in the cave be the first to fall?** From North
Cliff to the Dark Cave, start by asking which ally is in danger. Someone
who can take an arrow for the party may put the healer beside him at risk.

**Inferred tactics** for first visits on Normal assume all three allies are
active and unpromoted with Short Sword, Short Rod and Short Axe at the cliff. From the road
to Ribble, assume Middle Sword and Hand Axe with Sarah keeping her rod.
The [two growth projections](#comparison-setup) use full HP and ordinary
landed singles at effective 0% land effect unless specified. Cells give
ally HP / equipped ATT / DEF, damage and hits to defeat. Healing, special
effects and turn order are separate questions.

## Battle08 compared with Battle07

**Who could end up exactly two squares from a Hunter?** Only the two Dark
Smokes reached ATT 22 in the tower. Nine of eleven enemies do here. None
have extra turns, but three Hunter Goblins shoot at exactly two squares.
The neutral worker has zero HP and no turn on the first visit.
Measure Bowie's exposure from where a Hunter can stand to shoot.

Against Battle07's highest ordinary ATT of 18, the same Lv6 Bowie takes
3–4 hits to fall. The Hunter below needs just two. If Bowie can stand on
land setting 2, each arrow does 7–9 damage and it takes three. If only
Lv13 Jaha is exposed, each arrow deals just 1. Check the two Witches as
well before swapping defenders. Their single-target `FREEZE 1` bypasses
physical DEF at range 1–2.

| Defender | `L_ref` Lv6 | `L_grind` Lv13 |
| --- | --- | --- |
| Bowie | 20/17/10 · 10–12 damage · 2 hits | 31/25/17 · 5 damage · 7 hits |
| Sarah | 16/14/8 · 17 MP · 12–14 damage · 2 hits | 23/19/13 · 25 MP · 7–9 damage · 3–4 hits |
| Jaha | 16/19/14 · 6–8 damage · 2–3 hits | 24/25/23 · 1 damage · 24 hits |

[Battle07 roster](battle05-07-interest.md#battle07-compared-with-battle06) ·
[Battle08 roster, terrain and worker](../../../research/chapters/eastern-parmecia/battle08-initialization-and-first-control.md) ·
[Clear condition](../../../research/chapters/eastern-parmecia/battle08-outcomes-through-new-granseal-handoff.md#outcomes-rows-and-return-fields) ·
[Spell damage](../themes/battle-numbers.md#3-spell-damage-elemental-resistance-and-healing)

## Battle09 compared with Battle08

**Closing ranks around Sarah on the road to Ribble can expose her escorts.**
Two new Vampire Bats fly and one physical hit can take all 17 of Lv7 Sarah's
HP. Even clear of melee, check who stands beside her. Each Bat starts with
8 MP, enough for one `BLAZE 2` (6 MP, range 1–2, radius 1). Spacing can
limit how many allies burn together. A close critical can still poison.

Who can help finish a Bat before its next action? Lv7
Jaha deals 4 per Short Axe hit and needs five to remove 20 HP. Even a
Hand Axe takes 3–4. A joined, active Peter still acts under AI control
while his forced-AI flag holds. A plan that needs him to finish a specific
Bat on command can fail.

| Matchup | `L_ref` Lv7 | `L_grind` Lv13 |
| --- | --- | --- |
| Bat → Bowie | 21/21/11 · 13–15 damage · 2 hits | 31/28/17 · 7–9 damage · 4–5 hits |
| Bat → Sarah | 17/15/9 · 18 MP · 13–17 damage · 1–2 hits | 23/19/13 · 25 MP · 11–13 damage · 2–3 hits |
| Jaha → Bat | 17/24/15 · 6–8 damage · 3–4 hits | 24/29/23 · 11–13 damage · 2 hits |

[Battle09 roster, Peter and terrain](../../../research/chapters/eastern-parmecia/battle09-initialization-and-first-control.md) ·
[Castle join](../../../research/chapters/eastern-parmecia/peter-castle-audience-through-town-return.md#membership-ai-and-the-two-follower-mechanisms) ·
[Clear condition](../../../research/chapters/eastern-parmecia/battle09-outcomes-through-ribble-welcome.md#battle09-outcome-and-first-exploration-return)

## Battle10 compared with Battle09

**East of Ribble, should Jaha pursue a Bat or stay with a Dark Dwarf?**
Three Bats can now cast area fire. Committing Jaha to a Dwarf may leave
nobody to help kill the Bat threatening Sarah. Once she is safe, compare
who can dispatch either of the two new Dwarves.

Against 21 HP and DEF 17, Lv7 Jaha needs three Hand Axe hits and Bowie
needs six with a Middle Sword. At Lv13 both take 2–3, so proximity can
decide the assignment. Neither calculation relies on optional May joining
and deploying or on the Power Ring held unequipped by Witch 129. A
qualifying kill can trigger the drop. Its destination depends on the
actor's survival, inventory room and rare Deals capacity.

| Attacker | `L_ref` Lv7 | `L_grind` Lv13 |
| --- | --- | --- |
| Bowie | 21/21/11 · 4 damage · 6 hits | 31/28/17 · 9–11 damage · 2–3 hits |
| Jaha | 17/24/15 · 7 damage · 3 hits | 24/29/23 · 10–12 damage · 2–3 hits |

[Battle10 roster and formation](../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md#twelve-enemies-and-five-base-definitions) ·
[May's recruitment](../../../research/chapters/eastern-parmecia/ribble-may-through-battle10-admission.md#membership-active-capacity-ai-and-current-following) ·
[Ring custody](../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md#power-ring-conditional-action-drop-custody) ·
[Clear condition](../../../research/chapters/eastern-parmecia/battle10-outcomes-through-east-shrine-visit.md#battle10-outcomes-and-immediate-return)

## Battle11 compared with Battle10

**In the cave, separate staying power from the danger to Jaha.** The Lv9
Hobgoblin has the same 21 HP as a Dwarf but DEF 19 instead of 17. Lv7
Bowie deals just 2 per hit, turning six hits into eleven. Killing the
Hobgoblin with its `LEADER` orders leaves the others in play. All four
battles require Bowie to survive a full clear.

Turn the comparison around. The Dwarf has ATT 27 against the Hobgoblin's
25. If both can reach a full-HP Lv7 Jaha, two Dwarf hits always drop him
under these conditions. The Hobgoblin may need a third. If either can be
removed now but there is only time for one, target the Dwarf first.
A Bat still threatening Sarah
can reverse that priority. Cave visibility, routes and first contact are
**Unknown**.

| Matchup | `L_ref` Lv7 | `L_grind` Lv13 |
| --- | --- | --- |
| Dwarf → Jaha | 17/24/15 · 10–12 damage · 2 hits | 24/29/23 · 4 damage · 6 hits |
| Hobgoblin → Jaha | 17/24/15 · 8–10 damage · 2–3 hits | 24/29/23 · 2 damage · 12 hits |
| Bowie → Hobgoblin | 21/21/11 · 2 damage · 11 hits | 31/28/17 · 7–9 damage · 3 hits |

[Battle11 roster and cave area](../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md) ·
[Cave presentation boundary](../../../research/chapters/eastern-parmecia/east-shrine-return-through-battle11-admission.md#plane-b-helper-and-darkness-evidence-boundary) ·
[Clear condition](../../../research/chapters/eastern-parmecia/battle11-outcomes-through-polca-arrival.md#outcomes-and-the-separate-cave-return)

## Comparison setup

Follow first visits on Normal in campaign order, from North Cliff through the
roads to and east of Ribble, then into the Dark Cave. Enemy triplets give
**HP / final ATT / DEF**. Final ATT includes the Normal difficulty adjustment
and equipped items. Counts refer to live enemy placements at entry. Each encounter selects its own terrain
payload decoded into a 48×48 array. Formation and activation records give
starting positions and region gates. Exact routes, contact tile effects and
natural AI timing are **Unknown**.

| Battle | **Confirmed** first-visit roster |
| --- | --- |
| 08 | **11/11 new, 0 retained**. 4 Goblins **18/22/13**, 3 Hunter Goblins **24/22/12**, 2 Green Oozes **17/22/12**, 2 Witches **21/19/12**. The eight ordinary Galam troops and both Dark Smokes leave. |
| 09 | **2/11 new** Vampire Bats **20/26/16**. **9/11 retained**: 3 Goblins, 2 Hunters, 2 Oozes and 2 Witches, all with the same stats. One Goblin and one Hunter give up their places to the Bats. |
| 10 | **2/12 new** Dark Dwarves **21/27/17**. **10/12 retained types**: 3 Bats (+1), 3 Goblins, 2 Hunters and 2 Witches. Both Green Oozes leave. |
| 11 | **1/10 new** Hobgoblin **21/25/19**. **9/10 retained**: 3 Bats, 2 Dwarves, 2 Hunters and 2 Witches, with the same counts and stats. All 3 Goblins leave. |

### Two level references

The earlier controlled parties precede this sequence. Use the lower
spawn-weighted median of ordinary enemy stored levels for `L_ref` and the
highest ordinary level plus six for `L_grind`. Battle11's single Lv9
Hobgoblin is a separate high-level comparison. Its AI commandset and the
victory condition are separate rules.
[Level selection and EXP rules](battle-growth-baseline.md#use-the-two-comparison-levels)

| Battle | Ordinary enemy levels by count | Separate high-level enemies | `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 08 | 2 at Lv5, 4 at Lv6, 5 at Lv7 | — | 6 / 13 |
| 09 | 2 at Lv5, 3 at Lv6, 6 at Lv7 | — | 7 / 13 |
| 10 | 3 at Lv6, 9 at Lv7 | — | 7 / 13 |
| 11 | 9 at Lv7 | 1 Hobgoblin at Lv9 | 7 / 13 |

At Lv13, Lv7 targets reach the +6 base kill-EXP bracket (10). Lv5–6 targets
are in the zero base bracket (+7 or more), and the Lv9 Hobgoblin still gives
base 30 at +4. The final action award has a minimum of 1. The median is a
comparison assumption and +6 is an EXP taper reference. Actual player levels
and the time to reach the higher sample are **Unknown**. Fresh initialization
after completion can substitute types in 08–10. Battle11 is outside that
substitution list. The estimates cover first-visit lineups.

### Legal party and equipment

Use living, joined and active Bowie (`SDMN`), Sarah (`PRST`) and Jaha
(`WARR`, if recruited), all with Lv1 start records. They remain unpromoted and
their displayed and EXP effective levels coincide. Peter joins at displayed
Lv9 `PHNK` and optional May at displayed Lv10 `RNGR`. Applying the Lv7
projection to either would fall below their joining levels. Even at Lv13 their
presence depends on actual membership and deployment, so the tables use the
same three earlier allies. Joining levels come from
`allystartdefs.asm:table_AllyStartDefinitions` records 7 and 8.
[Jaha's recruitment](../chapters/grans-opening/battle01-return-through-battle02.md) ·
[Growth and starting equipment](battle-growth-baseline.md#equipment-and-learned-spells)

Assume ordinary purchases and keep gear fixed between the two levels within
each encounter. Battle08 carries the Galam purchases across the voyage. From
Battle09, use the upgrades available at the New Granseal F702 weapon counter
under the early stock selection. Ribble's F708 counter still stocks those
three weapons before Battle10, so carry the same setup through Battle11.
Actual purchases and gold allocation are **Unknown**.
[Campaign shop selections](../../../../remake/docs/content/profiles-and-trust.md#ordinary-campaign-shops) ·
[Battle05–07 weapons](battle05-07-interest.md#legal-party-and-weapons)

| Ally | Battle08 weapon / ATT bonus | Battle09–11 weapon / ATT bonus |
| --- | --- | --- |
| Bowie | Short Sword / +5 | Middle Sword / +8 |
| Sarah | Short Rod / +5 | Short Rod / +5 |
| Jaha | Short Axe / +5 | Hand Axe / +9 |

Stock and equipment sources are the pinned `shopinventories.asm` indices
1–3 and `itemdefs.asm` entries 33, 34, 57, 58 and 86. Sarah has `DETOX 1` at
both levels. At Lv6 she has 17 projected MP and `HEAL 1`. At Lv7 and Lv13
she has 18 and 25 projected MP respectively and knows `HEAL 2`.

### Calculate stats and landed hits

Use the [cumulative projection](battle-growth-baseline.md#estimate-base-stats-from-the-cumulative-curve)
with the same start and projected Lv30 stat inputs as
[Battle05–07](battle05-07-interest.md#calculate-the-displayed-stats-and-hits).
The LINEAR numerators for Lv6/7/13 are 44/52/105 and the EARLY numerators
are 53/62/120, each over 256 in `growthcurves.asm:table_StatGrowthCurves`.
For example, at Lv7 Jaha's HP is `9 + floor((32 × 62 + 128) / 256) = 17`.
These are growth targets used as representative estimates. Realized stats vary.

For a legal ordinary hit with effective 0% defender land effect,
`d = floor(max(ATT − DEF, 1) × 256 / 256)`. The interval after the two
downward rolls and the damage floor is `max(1, d − 2 × floor(d / 8))`
through `max(1, d)`. Use 230 or 205 in place of 256 at land settings 1
or 2 respectively, with the same integer truncation. Divide full HP by
the high and low damage endpoints and round up for the fewest and most
landed hits. The sampled matchups have no anti-air bonus and hold healing,
status, criticals, doubles and counters out of the calculation. Hit counts
describe a full-HP threshold for landed singles. They carry no probability
of hitting or surviving a turn.
[Integer resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Final damage floor](../themes/battle-numbers.md#2-physical-damage-terrain-land-effect-and-follow-ups)
