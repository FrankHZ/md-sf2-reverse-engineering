# Tactical Battle Loop and State Handoffs

Jaha can reach the same Huge Rat from two squares. His axe hits just as hard from either.
**If he misses, which square gives Sarah time to save him?**

Suppose the southern rat in Battle02 advances to `(10,13)`. Use the [first-contact example](../analyses/battle02-first-contact.md)
on Normal, with four healthy level 1 allies free of status effects at fresh entry. Jaha has
9 HP and a Short Axe equipped. Sarah has 10 MP. Keep Bowie and Chester in place.

## Where can Sarah reach him?

Jaha starts at `(12,13)`. He can step onto the plains or go around by the path. Both routes
fit his movement allowance after terrain costs. From either stop, the rat is one square away,
just right for his axe. Now look back at Sarah.

| Where Jaha attacks from | Where Sarah can move to help him |
| --- | --- |
| Plains `(11,13)`, one step | Step into `(12,13)`, the square he just left. |
| Path `(10,12)`, three steps | Step onto `(11,12)` after he passes through. |

Sarah starts at `(12,12)`. From there both stops are two steps away, even the one that
looks diagonally adjacent. HEAL 1 reaches herself or an ally one step away. If she stays
put, neither route gets Jaha healed. She can move and cast on the same turn.

### Player choice, cancellation, and commitment

Try the path. Before you commit the attack, you can still reconsider the ground Jaha will
have to defend. Backing out of selection costs no MP, item or turn. **Stay** commits him to
that square and uses his turn, even though he never swings.

- In the original, canceling the outer action menu returns Jaha to his starting square and
  rebuilds his movement range. Exact nested returns and input timing remain **Unknown**.
- In the remake, Back from a target returns to the command or spell/item row. Back from
  Magic or Item returns to Main. Main Back keeps the preview square and lets you choose
  again within range of the original start. If changing equipment put the stop out of
  reach, you return to the start. Cancel again in Movement to undo the move and inspect
  the battlefield. [Main Back and movement reselection](../../../../remake/docs/godot/battle-ui-composition.md#main-back-and-movement-reselection)

## What a committed action changes

The rat has 10 HP. Two ordinary hits from Jaha for 5 each can finish it before it hits him
twice. But suppose it dodges one of his first two swings. Jaha has spent the action, the
rat still has 5 HP and it may attack again.

The defender's terrain matters. The rat stays on the same plains square in both cases, so
Jaha's axe does the same damage. Move Jaha onto the path and the rat hits him harder.

| Two hits on Jaha before healing | After the first | After the second |
| --- | --- | --- |
| Plains, 4 damage per hit | 9 → 5 HP | 5 → **1 HP** |
| Path, 5 damage per hit | 9 → 4 HP | 4 → **0 HP** |

These are **Inferred** results from **Confirmed** rules. Assume the rat targets Jaha both
times, ordinary single hits apart from that one miss, unchanged stats, no counters and no
other damage. A critical, double attack or another enemy joining in can change the answer.
[Damage calculation](../analyses/battle02-first-contact.md#damage-and-the-one-discriminating-comparison) · [Battle numbers](battle-numbers.md)

### Magic, healing, and support

Sarah's best move depends on **when** she gets to act. Each round brings a new turn order.
Agility and random adjustments can put her ahead of the rat in one round and behind it
in the next. Imagine she moves up after Jaha's first swing. In the next round she acts
before the rat, then in the following round it acts before her. Two hits can land without
a single turn for Sarah between them.

- **Before the first hit**, healing a full 9 HP banks nothing. Getting into position now
  lets Sarah help later, but the rat can reach her too.
- **Between hits**, if the order allows it, HEAL 1 restores the missing 4 or 5 HP. Jaha
  survives the next ordinary hit on either square.
- **After both hits**, on the plains she can restore all 8 missing HP. On the path Jaha
  has fallen. HEAL 1 cannot revive him.

A cast costs Sarah her action and 3 MP, leaving 7 of her original 10. **Prefer the plains
here.** They give her one more chance to act without costing Jaha an attack. The rat's
actual route and target remain **Unknown**. Check the other enemies too. Even one extra
point of damage would erase that margin.
[Possible turn orders](../analyses/battle02-first-contact.md#when-does-sarah-actually-get-a-window) · [HEAL 1](../../contracts/battle/spell-resolution.md#confirmed-heal-1-subset)

### Items: custody, equipment, and use are separate

If Jaha acts before Sarah can help, a Medical Herb in his own pack lets him heal instead of
attacking. His axe stays equipped. He spends one herb and one action, with no MP cost.
Successfully giving an item to someone else also ends his turn.
[The next trip to town](../gameplay-overview.md) · [Item commands](../../contracts/battle/battle-functions-control-flow.md#equipment-items-and-chests)

Check how much the target is missing. Healing Water fills one ally's missing HP, Healing Rain
does the same for all living allies on the field, and Fairy Tear restores up to 20 MP to one
ally. Confirming a valid use consumes the item even at zero recovery. Full natural use and
suspend recovery for these three in the original remain **Unknown**. [Recovery items in the remake](../../../../remake/docs/domain/recovery-items-design.md)

## Action commit, construction, and replay

Just as a miss uses up Jaha's attack, a spell can cost MP without taking effect. Cancel a spell
before committing and a caster with 20 MP keeps all 20. In a **Confirmed** original example,
committing BLAZE 1 under SILENCE leaves 18 MP, deals no damage and earns no EXP.
SPOIT still works under the same status because the silence check depends on the spell. [SILENCE and cost order](../../contracts/battle/spell-resolution.md#confirmed-silence-cast-gate-and-cost-order)

The game prepares effects and rewards before playing them out. It can change a status
while preparing the action and apply an MP charge during playback. To judge who can take a
hit or act first, check current Defense and Agility. A failed SLOW or BOOST recast can
change a duration counter while the old stats still apply until refresh. The remake
preserves that distinction across battle Continue. How long a SLOW 2 recast lasts in
natural play and what happens on loading before refresh remain **Unknown** in the original.
[Action construction](../../contracts/battle/battle-action-construction.md) · [Spell and status rules](../../contracts/battle/spell-resolution.md) · [SLOW and BOOST in the remake](../../../../remake/docs/domain/support-spell-status-design.md)

## Post-action, after-turn, and outcome

Suppose Sarah heals Jaha at 1 HP. He may now survive long enough to finish the rat,
but the next turn need not be his. The game removes fallen units and
checks the outcome first. If battle continues, it processes the acting unit's end-of-turn
effects, including poison or equipment recovery where applicable, then checks again. Only
then can the next eligible combatant act. Even Stay goes through these checks. If Bowie
falls as the last enemy dies, defeat takes priority.

### Victory, defeat, and admitted retreat leave different state

| Outcome | What the party takes into the next outing |
| --- | --- |
| Victory | Eligible allies regain HP and MP. A fallen Jaha stays down. Victory records completion and can open a new route after the fight. |
| Ordinary defeat | Bowie regains HP. The party returns to its retreat town with half its gold, rounded down. Other fallen allies stay down. Battle04 applies the loss costs before its special story return. |
| Retreat where allowed | EGRESS costs MP or an Angel Wing is consumed. The party returns without losing half its gold or earning victory. Canceling or failing to meet the requirements leaves the fight in progress. |

### Entering battle and building a round

Returning to the field does not save the game. A fresh battle restores HP and MP for living
allies. Peter and Lemon get this recovery even if they fell. Resuming an original suspended battle
continues the turn sequence without that recovery. If you left Jaha at 1 HP, he still
needs help. Original survival across power loss
remains **Unknown**. [Original entry rules](../../contracts/battle/battle-control-lifecycle.md#entry-and-round-scheduling) · [Remake Save and Continue](../../../../remake/docs/application/battle-save-and-continue.md)

## Equipment can gate an effect: Taros

In Battle18, ask the same question about support with Bowie in Jaha's place. Entry checks
the battle unlock. To damage Taros with an ordinary attack, **Bowie must have the Achilles
Sword equipped**. Another attacker cannot take his place, so a square that keeps him in
healing range may be worth more than an extra attack on a guard. First victory grants the
Caravan. Boarding it and getting a possible Taros Sword drop are separate matters.
[Taros and the Caravan](story-progression.md#worked-example-taros-and-the-caravan) · [Battle18 rules](../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md)

Before you commit to a similar plan elsewhere, check what ends the fight. Defeating the
leader can end the Fairy Woods trial. In the hidden battle, enemies still standing after
Zeon falls keep fighting. You cannot suspend that battle, and leaving it triggers a reset.
What persists after reset is **Unknown**.

## Basis and evidence map

The example uses original rules. A full natural playthrough, every enemy decision and
hardware timing remain **Unknown** outside the cited observations.

| Topic | Canonical contract & original evidence owners |
| --- | --- |
| Entry, round setup, turn order, cleanup & outcomes | [Battle lifecycle](../../contracts/battle/battle-control-lifecycle.md), [battle-loop research](../../../research/battle/battle-loop.md) |
| Player/AI control, cancel, chests, items & retreat | [Battle functions control flow](../../contracts/battle/battle-functions-control-flow.md), [shared functions](../../../research/battle/battle-functions.md) |
| Movement cost, ranges & target lists | [Battlefield navigation](../../contracts/battle/battlefield-navigation.md), [pathfinding](../../../research/battle/battlefield-pathfinding.md) |
| AI commandsets, resource filters & scoring | [AI decision](../../contracts/battle/battle-ai-decision.md), [AI research](../../../research/battle/battle-ai.md) |
| Action pipeline, item break & replay | [Action construction](../../contracts/battle/battle-action-construction.md), [scene engine](../../../research/battle/battle-scene-engine.md) |
| Combat math, spells, statuses & rewards | [Battle Numbers & Growth](battle-numbers.md), [Physical combat](../../contracts/battle/combat-resolution.md), [spell resolution](../../contracts/battle/spell-resolution.md), [runtime battle math](../../../research/battle/runtime-rng-and-battle-math.md) |
| Encounter exceptions (Taros, Jaro, Prism Flowers, Fairy Woods, Battle0) | [Story Progression](story-progression.md), [Battle18](../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md), [Battle32](../../../research/chapters/moun-nazca-grans/battle32-activation-jaro-and-first-turn-dispatch.md), [Battle36](../../../research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md), [Battle44](../../../research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md), [Battle0](../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md) |
| Growth, drops and services | [Progression and Economy](progression-and-economy.md) |
| Original observations and remake scope | [Original opening](../milestones/map3-battle01-readiness.md#accepted-original-frontier), [playable coverage](../../../../remake/docs/capability-status.md#campaign-feature-trace), [comparisons](../../../../remake/docs/evidence/retained-comparisons.md) |
| Why a replay can draw different random numbers | [Music timing](../../contracts/interface/music-wait-service.md#accepted-modern-finite-music-policy), [remake architecture](../../../decisions/0019-state-and-content-driven-remake-engine.md) |
