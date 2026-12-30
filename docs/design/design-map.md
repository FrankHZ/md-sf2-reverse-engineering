# Remake Design Map

**Jaha can step up and attack the Huge Rat. Should he wait for Sarah?** If you’re unsure she can
reach him, check where each of them can stand. If she can get there but might be too late,
check how many bites he can survive on that tile. Follow the question from the choice to the
rule that changes the answer.

## System map

| Decision | Start here | Change one condition |
| --- | --- | --- |
| Where should Jaha stop? | See how to leave Sarah room to reach him in the [Tactical Battle Loop](synthesis/themes/tactical-battle-loop.md). | She can reach him on [both Battle02 routes](synthesis/analyses/battle02-first-contact.md). If one axe swing misses and he takes two ordinary hits before she heals him, the difference between plains and path can cost him his life. Check damage and turn order in [Battle Numbers](synthesis/themes/battle-numbers.md). |
| Why do enemies wait, hold formations, or focus-fire on higher difficulties? | [Battle AI Mechanism Dissection](synthesis/themes/battle-ai-mechanics.md) traces all 45 encounters' trigger polygons, `SWARM` waves, 16 AI commandsets, and 4×4 difficulty scripts. | Follow the exact 68000 gate order, potential-damage scoring, dual RNG streams, and source-confirmed implementation quirks down to the [Battle AI contract](contracts/battle/battle-ai-decision.md). |
| Why can a "sure hit" still miss, double, crit, or leave you guessing damage? | [Randomness & Combat Variance Dissection](synthesis/themes/randomness-and-combat-variance.md) documents both 68000 RNG streams, every combat/reward/growth roll table, and the 1993 battle UI's hidden-information boundary (including the `0% / 15% / 30%` terrain-display offset). | Pair it with the [30-year randomness & transparency design analysis](synthesis/analyses/srpg-randomness-and-transparency.md) to trace how modern SRPGs evolved from black-box rolls toward combat forecasts, two-roll curves, and deterministic intent systems. |
| Can Jaha save himself if Sarah is late? | The [Gameplay Overview](synthesis/gameplay-overview.md) follows a Medical Herb from packing for the trip to restocking in town. | If the herb takes his last slot, what happens to a drop? [Progression and Economy](synthesis/themes/progression-and-economy.md) follows Slade into battle with a full pack. |
| When should the party escort Bowie straight to the leader? | The [Remake Vision](game-vision.md) follows the Achilles Sword. Any member can carry it for Rohde's first offer. Only Bowie can hurt Taros with an ordinary physical attack, and he must equip the sword. | Compare [the shrine and the fight outside Elven Village](synthesis/analyses/battle18-20-interest.md). Outside the village, a companion can land the last hit. Use the [battle index](synthesis/analyses/battle-design-index.md) to find fights where killing the leader still leaves work to do. |

**Can you still change your mind?** With Sarah targeting Jaha, [UI and interaction](synthesis/themes/ui-and-modernization.md)
shows how far you can back out and keep the MP. After confirmation, [Art and Audio](synthesis/themes/art-and-audio.md)
shows how to read a spell's result with battle close-ups off. If changing a weapon seems to have
no effect on damage, [Engine, Content and Debug](synthesis/themes/engine-content-and-debug.md)
uses a practice blade to show how to check the attack bonus.

## What do you need to do again when you return?

Leave Polca after three talks with the mayor and you have to start the conversation over.
Stay for the fourth, secure the raft and you can find it outside town on later departures.
[Map Design Principles](synthesis/themes/map-design-principles.md) explains what survives the trip.
To pick up the purpose of the journey, find the relevant part of [Story Progression](synthesis/themes/story-progression.md).
Looking for someone you left behind? Check [recruitment and following](synthesis/chapters/recruitment-and-following.md) before you turn back.

Have the item but still stuck? Check [story items and vehicles](synthesis/chapters/story-items-and-vehicles.md) for where to use it and what you keep.

| Where are you? | What do you need to find out? |
| --- | --- |
| [Grans opening](synthesis/chapters/grans-opening/chapter-overview.md) | How do you escape Galam prison and return to Granseal? |
| [Eastern Parmecia](synthesis/chapters/eastern-parmecia/chapter-overview.md) | Why return to Polca to see the mayor? |
| [Southern travel and Creed](synthesis/chapters/southern-travel-creed/chapter-overview.md) | Once in Hassan, why double back to Ribble for a sword? |
| [Northern travel through first Pacalon](synthesis/chapters/northern-travel-mitula/chapter-overview.md) | What's still missing when you return to North Cliff to open the way? |
| [Mitula and the return to rainy Pacalon](synthesis/chapters/northern-travel-mitula/mitula-and-rain-return.md) | Why seek out Frayja once the rain returns? |
| [Moun and the Nazca Ship](synthesis/chapters/moun-nazca-grans/chapter-overview.md) | Why won’t the ship fly even with the Sky Orb aboard? |
| [The road to Granseal](synthesis/chapters/moun-nazca-grans/road-to-granseal.md) | What opens the road past Geshp, and who can still join on the way? |
| [The Force Sword and the final tower](synthesis/chapters/final-confrontations-ending/chapter-overview.md) | Why is the door still shut after Hydra, and why is Elis still asleep after Zeon? |
| [Granseal after the sealing](synthesis/chapters/final-confrontations-ending/epilogue-and-bonus.md) | The court chose Bowie. Can you still walk away from Elis’s bedside? What survives the hidden battle? |

## Representative design-to-implementation traces

To check the two approaches to the rat, use [battlefield navigation](contracts/battle/battlefield-navigation.md)
to find legal stopping tiles and [physical damage](contracts/battle/combat-resolution.md) to apply
terrain effects. [Original Battle02 research](../research/chapters/grans-opening/battle02-initialization-and-first-control.md)
establishes the opening conditions. The rat's actual route remains **Unknown**.

### Equipment and promotion

Once Slade becomes a Ninja, does the weapon in his pack still add attack power?
Check [what promotion unequips](synthesis/themes/progression-and-economy.md#carried-gear-becomes-an-equipped-contribution),
then [stat refresh](contracts/party/level-up.md#confirmed-current-and-derived-stat-refresh)
and the [remake's Church promotion](../../remake/docs/application/church-promotion-design.md).
For [the decision to escort Bowie](synthesis/analyses/battle-design-analysis-pilot.md), check the [original check on Bowie's equipped weapon](../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md#bowies-equipped-achilles-gate-and-its-lifetime).

### Status spells

Which DEF applies to the next hit after a failed BOOST or SLOW recast?
[Spell resolution](contracts/battle/spell-resolution.md) separates counter changes from stat refresh.
The [remake support spell guide](../../remake/docs/domain/support-spell-status-design.md) shows how battle
Continue preserves the difference. Original reload behavior before refresh remains **Unknown**.

### Exploration services and Save/Continue

Walking back into town, retreating there and resuming after shutdown raise different questions.
Start with [return and persistence](synthesis/themes/map-design-principles.md#return-and-persistence),
then check [Church Record](contracts/party/service-interactions.md#church-save-runtime-seam) and
[original loads](contracts/system/save-system.md). For the remake, check
[where a field save restores the party](../../remake/docs/application/opening-session-lifecycle.md#eligibility-and-restoration-recipes)
or [how a suspended battle resumes](../../remake/docs/application/battle-save-and-continue.md).

## Basis and boundaries

The vision, gameplay overview, themes and case studies (L0–L2) are available in both languages.
[L3 rules](../README.md#contracts-combat-turns-and-encounter-decisions), detailed chapter guides,
[original research](../research/story-content-coverage.md) and implementation references are in English.
[Confirmed, Inferred and Unknown](documentation-roadmap.md#three-layer-boundary) distinguish supported
facts, interpretations and open questions. For remake playability, check the
[starting point and observations for each segment](../../remake/docs/capability-status.md#campaign-feature-trace).

[中文设计地图](zh-CN/design-map.md) · [中文文档入口](../README.zh-CN.md)
