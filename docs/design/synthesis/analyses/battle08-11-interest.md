# Battle08–11 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle08-11-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Battle05–07](battle05-07-interest.md) ·
[Growth baseline](battle-growth-baseline.md)

## Comparison setup

Follow first visits on Normal in campaign order, from North Cliff through the
roads to and east of Ribble, then into the Dark Cave. Enemy triplets give
**HP / final ATT / DEF**. Final ATT includes the Normal difficulty adjustment
and equipped items. Counts refer to live enemy placements at entry. The map
dimensions describe the operating area. Each encounter selects its own terrain
payload decoded into a 48×48 array. Formation and activation records give
starting positions and region gates. Exact routes, contact tile effects and
natural AI timing are **Unknown**.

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

## Battle08 compared with Battle07

**Inferred.** North Cliff replaces the whole enemy roster. More of the field has
ordinary physical ATT in the Dark Smoke's range, while the previous encounter's
extra turns and Silence give way to fixed-distance arrows and cold damage.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster | **11/11 new, 0 retained**. 4 Goblins **18/22/13**, 3 Hunter Goblins **24/22/12**, 2 Green Oozes **17/22/12**, 2 Witches **21/19/12**. The eight ordinary Galam troops and both Dark Smokes leave. |
| Stat step | Battle07's ordinary roster maxima were **16/18/11**. Even the lowest per-stat values among the new types are **17/19/12**. The two former Smokes were **18/22/13** with extra turns. Nine of eleven new enemies match their ATT 22, but all eleven have ordinary turn counts. Hunters shoot at exactly distance 2 and have higher double/counter rates than ordinary Goblins. |
| Magic | Two Witches replace the prior roster's `BLAZE 1`, `HEAL 1` and `DISPEL 1` options with `FREEZE 1`. Each has 10 MP, enough for three 3-MP casts at range 1–2, radius 0 and base power 10. The spell damages a single target and bypasses physical DEF. |
| Rescue and clear | Slot 128 is a Hunter with the `LEADER` AI commandset. The first-visit worker is an HP0 neutral with no turn. Victory requires clearing all eleven enemies with Bowie alive. |
| Map and terrain | Map72 changes the tower interior to an overworld encounter with map-dependent battle backgrounds. The 32×30 North Cliff area starts the force on the west side and has four activation regions. The cliff and worker identify the setting. Whether the cliff imposes a special movement restriction is **Unknown**. |

[Battle07 roster](battle05-07-interest.md#battle07-compared-with-battle06) ·
[Battle08 roster, terrain and worker](../../../research/chapters/eastern-parmecia/battle08-initialization-and-first-control.md) ·
[Clear condition](../../../research/chapters/eastern-parmecia/battle08-outcomes-through-new-granseal-handoff.md#outcomes-rows-and-return-fields) ·
[Spell damage](../themes/battle-numbers.md#3-spell-damage-elemental-resistance-and-healing)

**Hunter Goblin → ally.** At its legal range of 2 the Hunter uses ATT 22.
Cells show ally **HP / equipped ATT / DEF** (Sarah also lists MP), then damage
per ordinary landed hit and hits to defeat.

| Defender | `L_ref` Lv6 | `L_grind` Lv13 |
| --- | --- | --- |
| Bowie | 20/17/10 · 10–12 damage · 2 hits | 31/25/17 · 5 damage · 7 hits |
| Sarah | 16/14/8 · 17 MP · 12–14 damage · 2 hits | 23/19/13 · 25 MP · 7–9 damage · 3–4 hits |
| Jaha | 16/19/14 · 6–8 damage · 2–3 hits | 24/25/23 · 1 damage · 24 hits |

**Inferred.** Against the same Lv6 Bowie and 0% land effect, Battle07's
highest ordinary ATT (18) takes 3–4 landed hits. Here, ATT 22 takes two, or
three at land setting 2 (7–9 damage). A Lv13 Jaha projection can largely
absorb ordinary arrows, while `FREEZE 1` still targets a different defense
rule. Natural contact positions and cast choices are **Unknown**.

## Battle09 compared with Battle08

**Inferred.** The road to Ribble keeps most of North Cliff's roster. The
Vampire Bats create a distinct threat through flight, fire coverage and physical
pressure. Peter changes the potential allied lineup and who selects his actions.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster | **2/11 new** Vampire Bats **20/26/16**. **9/11 retained**: 3 Goblins, 2 Hunters, 2 Oozes and 2 Witches, all with the same stats. One Goblin and one Hunter give up their places to the Bats. |
| Stat step and special attacks | The Bats raise the ATT and DEF maxima by +4 and +3, while the Hunters keep the 24 HP maximum. Bats fly and their critical can inflict poison. They have an ordinary turn count. |
| Magic | The two `FREEZE 1` Witches return. Each Bat has 8 MP and `BLAZE 2` (6 MP, range 1–2, radius 1, base power 10). One rank-2 cast fits per Bat at entry, with a lower rank possible under the remaining MP and ordinary casting gates. Its area increases the number of possible targets compared with `FREEZE 1`. |
| Peter and clear | The castle join sets Peter's force-AI bit. If he is joined and active, he places as an ally; a reached turn with that bit retained uses ally AI. His map follower flag alone establishes only the follower state. All eleven enemies must fall with Bowie alive. |
| Map and terrain | Map69 uses a 48×32 overworld area and map-dependent backgrounds. The party starts in the northwest with enemies farther east and south. There are two activation regions and no fixed movement point in the formation. |

[Battle09 roster, Peter and terrain](../../../research/chapters/eastern-parmecia/battle09-initialization-and-first-control.md) ·
[Castle join](../../../research/chapters/eastern-parmecia/peter-castle-audience-through-town-return.md#membership-ai-and-the-two-follower-mechanisms) ·
[Clear condition](../../../research/chapters/eastern-parmecia/battle09-outcomes-through-ribble-welcome.md#battle09-outcome-and-first-exploration-return)

**Bat ↔ allies.** The Bat has ATT 26, DEF 16 and 20 HP. Each cell gives the
ally's **HP / equipped ATT / DEF** (Sarah also lists MP), then damage and
hits in the indicated direction.

| Matchup | `L_ref` Lv7 | `L_grind` Lv13 |
| --- | --- | --- |
| Bat → Bowie | 21/21/11 · 13–15 damage · 2 hits | 31/28/17 · 7–9 damage · 4–5 hits |
| Bat → Sarah | 17/15/9 · 18 MP · 13–17 damage · 1–2 hits | 23/19/13 · 25 MP · 11–13 damage · 2–3 hits |
| Jaha → Bat | 17/24/15 · 6–8 damage · 3–4 hits | 24/29/23 · 11–13 damage · 2 hits |

**Inferred.** A high roll can fell Lv7 Sarah in one landed physical hit. At
Lv7, Jaha's Hand Axe moves the Bat from five hits with the Short Axe (4
damage) to 3–4. The spell area and poison threat persist across both levels.
Actual use of Peter, Bat actions and target clustering are **Unknown**.

## Battle10 compared with Battle09

**Inferred.** The eastward fight adds a third flying caster and two Dark
Dwarves with higher physical stats. The optional recruit in Ribble and a
conditional Power Ring drop distinguish this battle even without a new spell.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster | **2/12 new** Dark Dwarves **21/27/17**. **10/12 retained types**: 3 Bats (+1), 3 Goblins, 2 Hunters and 2 Witches. Both Green Oozes leave. |
| Stats and magic | The Dwarves raise the ATT and DEF maxima by one each. They use Short Axes and have no spells. Three Bats now each have 8 MP for `BLAZE 2` and both Witches retain 10 MP and `FREEZE 1`. |
| May | The optional Ribble interaction joins May. With room she can become active, and living deployment depends on actual party state. Joining is independent of Battle10 admission. |
| Ring and clear | Witch 129 starts with the Power Ring held unequipped and ATT 19. A qualifying ally action that kills slot 129 while it holds the Ring can trigger the once-only drop. With a live actor and a free inventory slot it goes to that actor; otherwise it can enter rare Deals subject to capacity. Victory still requires all twelve enemies with Bowie alive. |
| Map and terrain | Map70 keeps overworld backgrounds in a new 32×32 area. The force starts in the west; three activation regions and one fixed movement point are defined. No distinct terrain hazard is established in the selected evidence. |

[Battle10 roster and formation](../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md#twelve-enemies-and-five-base-definitions) ·
[May's recruitment](../../../research/chapters/eastern-parmecia/ribble-may-through-battle10-admission.md#membership-active-capacity-ai-and-current-following) ·
[Ring custody](../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md#power-ring-conditional-action-drop-custody) ·
[Clear condition](../../../research/chapters/eastern-parmecia/battle10-outcomes-through-east-shrine-visit.md#battle10-outcomes-and-immediate-return)

**Ally → Dark Dwarf.** The Dwarf has 21 HP and DEF 17. Each cell gives
the ally's **HP / equipped ATT / DEF**, then damage and hits against the Dwarf.

| Attacker | `L_ref` Lv7 | `L_grind` Lv13 |
| --- | --- | --- |
| Bowie | 21/21/11 · 4 damage · 6 hits | 31/28/17 · 9–11 damage · 2–3 hits |
| Jaha | 17/24/15 · 7 damage · 3 hits | 24/29/23 · 10–12 damage · 2–3 hits |

**Inferred.** At Lv7, the hand-axe Jaha projection needs half as many hits
as Bowie to remove a Dwarf under the stated conditions. The encounter adds
physical resistance and another source of area damage without a new spell
rank. May's deployment, actual Ring receipt and spell timing remain **Unknown**.

## Battle11 compared with Battle10

**Inferred.** The cave removes the weakest remaining melee type and adds one
higher-level, high-DEF Hobgoblin. The Dwarves still hit harder. The main
change in setting is the cave area and presentation, with the Bat and Witch
spell pressure intact.

| Change | Confirmed first-visit facts |
| --- | --- |
| Roster | **1/10 new** Hobgoblin **21/25/19**. **9/10 retained**: 3 Bats, 2 Dwarves, 2 Hunters and 2 Witches, with the same counts and stats. All 3 Goblins leave. |
| Stats and magic | The Lv9 Hobgoblin's Middle Axe adds 13 ATT after difficulty adjustment. The Hobgoblin raises the DEF maximum by two, while the Dwarves still lead at ATT 27 and the Hunters at 24 HP. Three Bats and two Witches keep the same spell ranks, costs and MP as Battle10. |
| Clear | Hobgoblin 128 has the `LEADER` AI commandset. Victory requires all ten enemies with Bowie alive. No Power Ring drop or other selected enemy drop row carries over. |
| Map and terrain | Map48 selects its own 27×32 cave area at the exact admission trigger, with the force starting south of the northern Hobgoblin group. It has four activation regions and a fixed cave battle background. The before scene aligns the secondary plane with the camera target. The resulting darkness, visibility and any associated movement constraints remain **Unknown**. |

[Battle11 roster and cave area](../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md) ·
[Cave presentation boundary](../../../research/chapters/eastern-parmecia/east-shrine-return-through-battle11-admission.md#plane-b-helper-and-darkness-evidence-boundary) ·
[Clear condition](../../../research/chapters/eastern-parmecia/battle11-outcomes-through-polca-arrival.md#outcomes-and-the-separate-cave-return)

**Hobgoblin and Dwarf ↔ allies.** The Hobgoblin has 21 HP, ATT 25 and DEF 19.
Each cell gives the ally's **HP / equipped ATT / DEF**, then damage and hits.

| Matchup | `L_ref` Lv7 | `L_grind` Lv13 |
| --- | --- | --- |
| Dwarf → Jaha | 17/24/15 · 10–12 damage · 2 hits | 24/29/23 · 4 damage · 6 hits |
| Hobgoblin → Jaha | 17/24/15 · 8–10 damage · 2–3 hits | 24/29/23 · 2 damage · 12 hits |
| Bowie → Hobgoblin | 21/21/11 · 2 damage · 11 hits | 31/28/17 · 7–9 damage · 3 hits |

**Inferred.** The Lv7 Bowie estimate needs eleven landed hits against the
Hobgoblin versus six against a Dwarf. In the other direction the Dwarf crosses
Jaha's full-HP threshold sooner. The Hobgoblin's higher level chiefly marks
durability in this comparison. Natural cave visibility, routes and first
contact remain **Unknown**.
