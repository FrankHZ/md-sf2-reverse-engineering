# Documentation Index

The English index is canonical; [中文入口](./README.zh-CN.md) provides Chinese L0–L2 reading routes with direct links to canonical English L3 rules.
Keep authority boundaries distinct: **Research** owns original-game evidence and **Unknown**s,
**Contracts** express evidence-bound behavior, **Synthesis** explains connected rules (**Inferred**
readings stay labeled), **Remake docs** own implemented capability and playability, and **Decisions /
Operations** govern current engineering practice. Bounded private-local acceptance grants no public
asset redistribution rights; live status and counters stay at their owning documents and CLI commands.

The [project goals](../README.md#project-goals) put research first. To trace one example,
start with [Bowie and Taros](design/game-vision.md), follow the rule back to its evidence,
then check the [remake’s tested scope](../remake/docs/capability-status.md).

## Choose a Reading Route

| Read to… | Follow… |
| --- | --- |
| Play or run the remake locally | [Quickstart Guide](../remake/docs/quickstart.md) · [Player Guide](../remake/docs/player-guide.md) → [Local play](../remake/README.md#run-locally) → [capability status](../remake/docs/capability-status.md#campaign-feature-trace) |
| Understand the remake's design (L0–L3) | [L0 vision](./design/game-vision.md) → [L1 gameplay](./design/synthesis/gameplay-overview.md) → [L2 systems & L3 traces](./design/design-map.md) |
| Trace a rule to code and verification | [Design-to-implementation traces](./design/design-map.md#equipment-and-promotion) → [architecture](../remake/docs/architecture.md) · [verification scope](../remake/docs/development-and-verification.md#scope) |
| Find a chapter, location, or encounter | [Chapter overviews and story guides](#chapter-overviews-and-story-guides) · [Story Progression](./design/synthesis/themes/story-progression.md#read-story-content-in-segments) |
| Find a recruit or check who can fight | [Recruitment, following and second chances](./design/synthesis/chapters/recruitment-and-following.md) |
| Find a story item or board a vehicle | [Story items and vehicles](./design/synthesis/chapters/story-items-and-vehicles.md) |
| Check an exact subsystem contract | [Combat](#contracts-combat-turns-and-encounter-decisions), [party/services](#contracts-party-definitions-growth-and-services), [world/scripts](#contracts-exploration-scripts-and-world-state), [interface/audio](#contracts-dialogue-input-windows-and-audio), [graphics](#contracts-graphics-and-presentation-data), or [system/save](#contracts-startup-save-and-technical-boundaries) |
| Reproduce an original-game claim | [Research](#research) · [source coverage](./research/source-coverage.md) · [story coverage](./research/story-content-coverage.md) and the owner's command/fixture |
| Check active vs. superseded decisions | [ADR status index](./decisions/README.md) · [Decisions](#decisions) |
| Resume repository work | Inspect live Git/worktrees, apply [`AGENTS.md`](../AGENTS.md) once, then follow [agent resume](./operations/agent-resume.md) and [governance](./operations/github-project-governance.md#task-lifecycle) |

## Folder Map and Authority

| Folder | What belongs here |
| --- | --- |
| `research/` | Source/ROM/fixture/runtime evidence; chapter evidence is routed by [story coverage](./research/story-content-coverage.md). |
| `design/synthesis/` | Player-facing themes, chapter overviews/guides, analyses, and milestone ledgers consuming accepted evidence. |
| `design/contracts/` | Implementation-neutral, evidence-bound subsystem contracts (validated by `uv run sf2 design-contracts test`). |
| `design/zh-CN/` | Chinese L0–L2 design prose derived from canonical English (L3 links directly to canonical English). [Scope and migration](./design/documentation-roadmap.md#design-and-support-scope) |
| `decisions/`, `operations/` | [ADR status index](./decisions/README.md), architectural decisions, setup, ownership, and work/verification runbooks. |
| `../remake/docs/` | Current engine implementation, play/quickstart guides, capability status, and scoped verification, separate from original evidence. |

Within these ownership boundaries, physical folders group research by subject and story chapters,
contracts by subsystem responsibility, and synthesis into themes, analyses, milestones, and chapter
folders around `gameplay-overview.md`. L0–L2 Chinese mirrors preserve the same relative hierarchy
(L3 contracts and detailed chapter guides stay English-only). Tracked
documents and exact Git objects are durable state; old chats and launch scripts do not supersede
current owners.

## Remake Implementation and Play

Remake documentation owns implemented behavior, active gaps, and local workflows; it is **not**
evidence for original-game claims, and private-local play does not authorize public redistribution of
original assets.

| Need | Canonical owner |
| --- | --- |
| Play, controls & local Windows packaging | [Remake README](../remake/README.md#run-locally) · [Quickstart Guide](../remake/docs/quickstart.md) · [Player Guide](../remake/docs/player-guide.md) · [Private Local Windows Candidate](../remake/docs/windows-local-candidate.md) |
| Playable frontier, gaps & retained evidence | [Capability Status](../remake/docs/capability-status.md#campaign-feature-trace) · [Remaining Campaign Risk Baseline](../remake/docs/application/remaining-campaign-risk-baseline.md) · [Retained Comparisons](../remake/docs/evidence/retained-comparisons.md) |
| Architecture, verification & debug | [Remake Architecture](../remake/docs/architecture.md) · [Development & Verification](../remake/docs/development-and-verification.md#scope) · [Local Game Debug Port](../remake/docs/verification/debug-port.md) |
| Presentation, UI/UX & asset production | [Presentation](../remake/docs/godot/presentation.md) · [Modernization Design](../remake/docs/godot/modernization-design.md) · [Asset Production Guide](../remake/docs/content/asset-production-guide.md) |

## Design

Start with the [L0–L3 design map](./design/design-map.md). It routes from product vision through the
gameplay overview and L2 themes to exact behavior rules, English evidence/configuration, and the
[remake capability trace](../remake/docs/capability-status.md#campaign-feature-trace). The
[Chinese design entry](./README.zh-CN.md) covers L0–L2 Chinese prose with direct links to canonical
English L3 rules; L3 contracts, detailed chapter guides, and technical owners stay in canonical
English (see [translation index](../manifests/zh-translation-index.json),
`uv run --locked sf2 zh-meta list`, and [roadmap scope](./design/documentation-roadmap.md#design-and-support-scope)).

### Themes, analyses, and design governance

- **Governance & entry:** [Remake Vision](./design/game-vision.md) · [Remake Design Map](./design/design-map.md) · [Documentation Roadmap and Governance Boundaries](./design/documentation-roadmap.md) · [Design Localization Glossary (EN → 中文)](./design/glossary.md)
- **L1 & L2 themes:** [Gameplay Overview and System Boundaries](./design/synthesis/gameplay-overview.md) · [Tactical Battle Loop and State Handoffs](./design/synthesis/themes/tactical-battle-loop.md) · [Battle Numbers and Growth](./design/synthesis/themes/battle-numbers.md) · [Battle AI Mechanism Dissection](./design/synthesis/themes/battle-ai-mechanics.md) · [Randomness Streams and Combat Variance](./design/synthesis/themes/randomness-and-combat-variance.md) · [Progression and Economy](./design/synthesis/themes/progression-and-economy.md) · [Story Progression](./design/synthesis/themes/story-progression.md) · [Map Design Principles](./design/synthesis/themes/map-design-principles.md) · [UI, UX & Modernization](./design/synthesis/themes/ui-and-modernization.md) · [Art, Audio & Original/HD Experience](./design/synthesis/themes/art-and-audio.md) · [Modern Engine, Content Collaboration, and Debug Support](./design/synthesis/themes/engine-content-and-debug.md)
- **SRPG design & evolution analyses (`Inferred` comparative readings anchored to L2 mechanism Wikis):** [Randomness and Information Transparency: From "Black-Box Gambling" to Predictable Risk](./design/synthesis/analyses/srpg-randomness-and-transparency.md)
- **Bounded encounter analyses (`Inferred` readings under explicit assumptions):** [Battle Design Analysis Pilot (Battle01, Taros and Chessboard)](./design/synthesis/analyses/battle-design-analysis-pilot.md) · [Pre-Voyage Battle Models (Battle01–07)](./design/synthesis/analyses/pre-voyage-battle-model-coverage.md) · [Battle02 First Contact](./design/synthesis/analyses/battle02-first-contact.md)

### Chapter overviews and story guides

Chronological chapter overviews summarize player goals, branches, and remake traces for authored
chapters. [Story Progression](./design/synthesis/themes/story-progression.md#read-story-content-in-segments)
owns the complete detailed English guide lists (through Battle27) and connected later-chapter
sections; [Story Content Coverage](./research/story-content-coverage.md) routes the underlying
original static research.

| Story segment | Chronological overview | Detailed guides & connected story owner | Original static research |
| --- | --- | --- | --- |
| Grans opening & departure (`Battle01`–`07`) | [Grans Chapter Overview](./design/synthesis/chapters/grans-opening/chapter-overview.md) | [Grans opening & departure](./design/synthesis/themes/story-progression.md#grans-opening-and-departure) *(detailed English guides)* | [Grans & departure coverage](./research/story-content-coverage.md#grans-opening-captivity-and-the-first-tower) |
| New Granseal & eastern Parmecia (`Battle08`–`13`) | [Eastern Parmecia Overview](./design/synthesis/chapters/eastern-parmecia/chapter-overview.md) | [New Granseal & eastern Parmecia](./design/synthesis/themes/story-progression.md#new-granseal-and-eastern-parmecia) *(detailed English guides)* | [Eastern Parmecia coverage](./research/story-content-coverage.md#eastern-parmecia-ribble-polca-and-bedoe) |
| Southern travel, Caravan & Creed (`Battle14`–`23`) | [Southern Travel & Creed Overview](./design/synthesis/chapters/southern-travel-creed/chapter-overview.md) | [Southern travel, Caravan & Creed](./design/synthesis/themes/story-progression.md#southern-travel-caravan-and-creed) *(detailed English guides)* · [Worked example: Taros & Caravan](./design/synthesis/themes/story-progression.md#worked-example-taros-and-the-caravan) | [Southern Parmecia & Creed coverage](./research/story-content-coverage.md#southern-parmecia-transport-the-sword-and-taros) |
| Northern travel, Pacalon, Tristan & Mitula (`Battle24`–`31`) | [Northern Travel through First Pacalon Overview](./design/synthesis/chapters/northern-travel-mitula/chapter-overview.md) · [Mitula and the return to rainy Pacalon](./design/synthesis/chapters/northern-travel-mitula/mitula-and-rain-return.md) | [Northern travel, Pacalon, Tristan & Mitula](./design/synthesis/themes/story-progression.md#northern-travel-pacalon-tristan-and-mitula) *(detailed English guides through Battle27)* · [Tristan, Mitula & restored Pacalon](./design/synthesis/themes/story-progression.md#tristans-people-and-the-cave-route-to-mitula) | [Northern travel coverage](./research/story-content-coverage.md#returning-for-the-cannon-and-opening-north-cliff) |
| Moun, Nazca & return to Grans (`Battle32`–`38`) | [From Moun to leaving the wreck of the Nazca Ship](./design/synthesis/chapters/moun-nazca-grans/chapter-overview.md) (`Battle32`–`34`). [Roft to the Ancient Shrine approach](./design/synthesis/chapters/moun-nazca-grans/road-to-granseal.md) (`Battle35`–`38`). | [Connected story section](./design/synthesis/themes/story-progression.md#moun-nazca-and-the-return-to-grans) *(no separate detailed-guide series)* | [Moun, Nazca & Grans return](./research/story-content-coverage.md#moun-jaro-and-the-nazca-approach) |
| Final confrontations & ending (`Battle39`–`43`, `Battle00`) | [The Force Sword, the tower and the return to Granseal](./design/synthesis/chapters/final-confrontations-ending/chapter-overview.md) (`Battle39`–`43`). [Who can wake Elis?](./design/synthesis/chapters/final-confrontations-ending/epilogue-and-bonus.md) From the council to the hidden battle and return. | [Connected story section](./design/synthesis/themes/story-progression.md#final-confrontations-and-ending) *(no separate detailed-guide series)* | [Force Sword & final tower](./research/story-content-coverage.md#force-sword-devils-head-and-the-final-tower) · [Epilogue & Battle00](./research/story-content-coverage.md#epilogue-credits-and-the-hidden-battle) |

### Milestone acceptance and historical proposals

- [Map 3 to Battle 01 Readiness Ledger](./design/synthesis/milestones/map3-battle01-readiness.md#accepted-current-milestone) —
  independently accepted (2026-10-05) composed private continuous Map 3 → Battle 01 victory → usable
  `5B` return milestone (default-keyboard-A, modern deterministic clock, `7C`/`8D`/`10A`, with no
  fresh full executable modern report generated); historical `Unavailable`/`milestonePass=false`
  verdicts, retained original **Unknown**s, and public-redistribution/`8C` exclusions stay unchanged
- [Continuous Map3–Battle01 Scenario Contract](./design/contracts/milestones/map3-battle01-continuous-scenario.md) —
  bounded private milestone composition contract
- [Phase 4 Bootstrap Plan](./design/synthesis/milestones/phase4-bootstrap-plan.md) — **Historical**
  proposal; current implementation guidance is superseded by
  [ADR 0019](./decisions/0019-state-and-content-driven-remake-engine.md) and
  [Remake Architecture](../remake/docs/architecture.md)

### Contracts: combat, turns and encounter decisions

- **Loop, movement & actions:** [Battle Control and Combatant Lifecycle](./design/contracts/battle/battle-control-lifecycle.md) · [Battlefield Navigation and Target-Space](./design/contracts/battle/battlefield-navigation.md) · [Battle Action Construction](./design/contracts/battle/battle-action-construction.md) · [Battle Functions Control-Flow](./design/contracts/battle/battle-functions-control-flow.md)
- **Resolution & AI:** [Physical Combat Resolution](./design/contracts/battle/combat-resolution.md) · [Spell Damage Resolution](./design/contracts/battle/spell-resolution.md) · [Battle AI Decision](./design/contracts/battle/battle-ai-decision.md)
- **Encounters & battle scenes:** [Battle Encounter Definition](./design/contracts/battle/battle-encounter-definition.md) · [Battle Cutscene Routing](./design/contracts/battle/battle-cutscene-routing.md) · [Battle Scene Command and Presentation-Data](./design/contracts/battle/battle-scene-presentation.md)

### Contracts: party, definitions, growth and services

- **Party & combatant state:** [Party Membership State](./design/contracts/party/party-membership-state.md) · [Party and Roster State](./design/contracts/party/party-roster-state.md) · [Combatant State Access](./design/contracts/party/combatant-state-access.md) · [Stats Null-Return Service](./design/contracts/party/stats-null-return-service.md)
- **Definitions & growth:** [Ally Definition and Growth-Data](./design/contracts/party/ally-definition-data.md) · [Enemy Definition and Presentation-Index](./design/contracts/party/enemy-definition-data.md) · [Item Definition and Auxiliary-Catalog](./design/contracts/party/item-definition-data.md) · [Spell Definition Data](./design/contracts/party/spell-definition-data.md) · [Spellbook State](./design/contracts/party/spellbook-state.md) · [Level-Up and Stat-Growth](./design/contracts/party/level-up.md)
- **Services & Caravan:** [Service Interactions](./design/contracts/party/service-interactions.md) · [Caravan and Deals State](./design/contracts/party/caravan-and-deals-state.md)

### Contracts: exploration, scripts and world state

- **Exploration & routing:** [Map and Exploration](./design/contracts/world/map-exploration.md) · [Exploration Control Flow](./design/contracts/world/exploration-control-flow.md) · [Map Entry Routing State](./design/contracts/world/map-entry-routing-state.md) · [Map Camera Update Control-Flow](./design/contracts/world/map-camera-update-control-flow.md)
- **Map data, scripts & flags:** [Map Entity Data](./design/contracts/world/map-entity-data.md) · [Map Setup Data](./design/contracts/world/map-setup-data.md) · [Map Area-Description Routing](./design/contracts/world/map-area-description-routing.md) · [Standalone Map-Script Program Data](./design/contracts/world/standalone-map-script-program-data.md) · [Global Flag State](./design/contracts/world/global-flag-state.md)
- **Bounded admission:** [Map 3 Controlled Admission](./design/contracts/milestones/map3-controlled-admission.md) — **Proposed** bounded R1 admission contract; current acceptance has separate owners

### Contracts: dialogue, input, windows and audio

- **Dialogue, text & portraits:** [Dialogue Commands and Reached Text-Wait](./design/contracts/interface/dialogue-system.md) · [Text Storage, Decoding, and Font](./design/contracts/interface/text-and-font-system.md) · [Sprite-Dialogue Property Data](./design/contracts/interface/sprite-dialogue-property-data.md) · [Portrait Window and State](./design/contracts/interface/portrait-window-state.md) · [Name-Table Lookup Service](./design/contracts/interface/name-table-lookup-service.md)
- **Input, windows & audio:** [Input-System](./design/contracts/interface/input-system.md) · [Window-System](./design/contracts/interface/window-system.md) · [UI Layout Data](./design/contracts/interface/ui-layout-data.md) · [Audio Command and Playback-State](./design/contracts/interface/audio-system.md) · [Music-Wait Service](./design/contracts/interface/music-wait-service.md)

### Contracts: graphics and presentation data

- **Map & field graphics:** [Map Layout Data](./design/contracts/graphics/map-layout-data.md) · [Map Palette Data](./design/contracts/graphics/map-palette-data.md) · [Map Tileset Data](./design/contracts/graphics/map-tileset-data.md) · [Map-Sprite Assignment Surface](./design/contracts/graphics/map-sprite-assignment-surface.md) · [Map Sprite Graphics Data](./design/contracts/graphics/map-sprite-graphics-data.md) · [Graphics Service and State](./design/contracts/graphics/graphics-service-state.md)
- **Portraits, screens & UI:** [Portrait Graphics Data](./design/contracts/graphics/portrait-graphics-data.md) · [Special-Sprite Graphics Data](./design/contracts/graphics/special-sprite-graphics-data.md) · [Special-Screen Asset Data](./design/contracts/graphics/special-screen-asset-data.md) · [UI Graphics Asset Data](./design/contracts/graphics/ui-graphics-asset-data.md)
- **Battle graphics:** [Battle Background Graphics Data](./design/contracts/graphics/battle-background-graphics-data.md) · [Battle Effect Graphics Data](./design/contracts/graphics/battle-effect-graphics-data.md) · [Battle Sprite Graphics Data](./design/contracts/graphics/battle-sprite-graphics-data.md) · [Battle Weapon and Ground Graphics Data](./design/contracts/graphics/battle-weapon-ground-graphics-data.md)

### Contracts: startup, save and technical boundaries

- **Startup, save & RNG:** [New-Game State Initialization](./design/contracts/system/new-game-state-initialization.md) · [Startup Control Flow](./design/contracts/system/startup-control-flow.md) · [Special-Screen Control-Flow](./design/contracts/system/special-screen-control-flow.md) · [Save-System](./design/contracts/system/save-system.md) · [Randomness Services](./design/contracts/system/randomness.md)
- **Low-level & unused surfaces:** [ROM Header Data](./design/contracts/system/rom-header-data.md) · [Byte-Copy Service](./design/contracts/system/byte-copy-service.md) · [Interrupt, DMA, and Trap State](./design/contracts/system/interrupt-dma-and-trap-state.md) · [Debug Control Flow](./design/contracts/system/debug-control-flow.md) · [Unused Mapload Control-Flow](./design/contracts/system/unused-mapload-control-flow.md) · [Unused Menu Constant-Write Control-Flow](./design/contracts/system/unused-menu-constant-write-control-flow.md) · [Unused Technical Asset Data](./design/contracts/system/unused-technical-asset-data.md)

## Research

Source, ROM, fixture, and runtime provenance live in these owners. The
[story-content coverage map](./research/story-content-coverage.md) routes static chapter accounts by
chapter and conditional connection through the ending and Battle0, keeping encounter/optional gaps
and distinct original-runtime, design, and remake frontiers explicit.
[Source Coverage](./research/source-coverage.md) and `uv run sf2 research-index list --summary`
retain registered evidence denominators; story prose does not add fixture or index credit.

### Baseline, coverage and indexing

- [Reproducible Original Baseline](./research/reproducible-original.md) · [Source Coverage and Research Cadence](./research/source-coverage.md) · [Story Content Coverage](./research/story-content-coverage.md) · [Reverse-Engineering Research Index](./research/indexing.md)
- **ROM layout ledgers:** [USA ROM Block Ledger](./research/rom-block-ledger.md) · [ROM Split Families](./research/rom-split-families.md)

### Battle, party and core rules

- **Stats, growth & Battle 01 placement:** [Static Core Data Contract](./research/party/static-core-data.md) · [Ally Growth and Spell Learning](./research/party/ally-growth.md) · [Runtime RNG and Battle-Math Call Chains](./research/battle/runtime-rng-and-battle-math.md) · [Promotions, Enemy Definitions, and Rewards](./research/party/enemy-promotions.md) · [Battle 01 Static Scene Contract](./research/chapters/grans-opening/battle01-placement.md)
- **Battle engine & cutscenes:** [Battle AI Static Inventory and Decision Contracts](./research/battle/battle-ai.md) · [Battlefield and Pathfinding](./research/battle/battlefield-pathfinding.md) · [Battle Loop and Combatant Lifecycle](./research/battle/battle-loop.md) · [Battle Action Script Construction](./research/battle/battle-actions.md) · [Shared Battle Functions](./research/battle/battle-functions.md) · [Battle Scene Engine](./research/battle/battle-scene-engine.md) · [Battle Cutscene Routing](./research/battle/battle-cutscenes.md)
- **Source data inventories:** [Global Battle Data Tables](./research/battle/battle-global-data.md) · [Ally and Class Data Inventory](./research/party/ally-data-inventory.md) · [Item, Spell, and Enemy Data Inventory](./research/party/core-stats-data-inventory.md) · [Battle Cutscene Data Inventory](./research/battle/battle-cutscene-data.md) · [Battle Spriteset Data Inventory](./research/battle/battle-spriteset-data.md) · [Battle Routing and Terrain Data Inventory](./research/battle/battle-routing-data.md)

### Shared scripts, exploration, menus and technical services

- **Scripting, maps & party services:** [Common Scripting Engines](./research/world/common-scripting.md) · [Common Map Engine](./research/world/common-maps.md) · [Common Stats and Inventory Services](./research/party/common-stats.md)
- **Menus & field actions:** [Common Menu Engines and Services](./research/presentation/common-menus.md) · [Field Menu Control](./research/presentation/field-menu-control.md) · [Field Search Control](./research/world/field-search-control.md) · [Field Item Effects](./research/world/field-item-effects.md)
- **Core flow & technical services:** [Startup, Main Loop, and Exploration Core](./research/system/gameflow-core.md) · [Special Screens](./research/presentation/special-screens.md) · [ROM Header, Window Engine, and Special Debug Flows](./research/system/remaining-core.md) · [Technical Interrupt, DMA, and Trap Services](./research/system/technical-interrupts.md) · [Technical Graphics and Decompression Services](./research/presentation/technical-graphics.md) · [Technical Jump Interfaces and Pointer Tables](./research/system/technical-interfaces.md) · [Remaining Technical Services](./research/system/technical-services.md)
- **Auxiliary data & Z80 sound:** [Auxiliary Graphics, Scripting, and Technical Data Inventory](./research/presentation/auxiliary-data-inventory.md) · [Z80 Music-Bank and Runtime-State Inventory](./research/presentation/sound-data-inventory.md)

### Map data, event state and caller handoffs

- **Map inventories & content:** [Complete Map ASM Inventory](./research/world/map-data-inventory.md) · [Map Content Tables and Binary Payload Parity](./research/world/map-content.md)
- **Direct & flag state:** [Map-Event Direct Fixed-RAM State](./research/world/map-event-direct-state.md) · [Map-Event Direct-Flag Lifecycle State](./research/world/map-event-flag-lifecycle-state.md) · [Map-Event Cross-Program Flag State](./research/world/map-event-cross-program-flag-state.md) · [Map-Event Flag Route Selection](./research/world/map-event-flag-route-selection.md)
- **Interactions, items & transitions:** [Map-Event Interaction State](./research/world/map-event-interaction-state.md) · [Map-Event Item Transactions](./research/world/map-event-item-transactions.md) · [Map-Event Combatant-State Callers](./research/world/map-event-combatant-state.md) · [Map-Event Random-Battle State](./research/world/map-event-random-battle-state.md) · [Map-Event Tactical-Base Quote State](./research/world/map-event-tactical-base-quote-state.md) · [Map-Event Scripted Transition State](./research/world/map-event-scripted-transition-state.md)
- **Control, dialogue & requests:** [Map-Event Direct Control Topology](./research/world/map-event-direct-control.md) · [Map-Event Dialogue State](./research/world/map-event-dialogue-state.md) · [Map-Event Request State](./research/world/map-event-request-state.md) · [Map-Event Request Consumption](./research/world/map-event-request-consumption.md) · [Map-Event Direct Handoff](./research/world/map-event-direct-handoff.md) · [Map-Event Predicate Results](./research/world/map-event-predicate-results.md)

### Opening and Battle01: controlled observations and retained limits

- **Audit & opening route:** [Map 3 to Battle 01 Research Gap Audit](./research/chapters/grans-opening/map3-battle01-audit.md) · [Map 3 Admitted-Start Evidence](./research/chapters/grans-opening/map3-admitted-start.md) · [Map 3 Natural Route to Messenger Entry](./research/chapters/grans-opening/map3-battle01-natural-route.md) · [Map 3 Messenger Acceptance](./research/chapters/grans-opening/map3-messenger-acceptance.md) · [Map 3 Optional Interactions](./research/chapters/grans-opening/map3-optional-interactions.md) · [Map 3 Castle to Battle 01 Unlock](./research/chapters/grans-opening/map3-castle-battle-unlock.md)
- **Controlled Map 3 observations & references:** [Map 3 Controlled-Start Egress Transition](./research/chapters/grans-opening/map3-controlled-start-egress-transition.md) · [Map 3 Original Player Locomotion and Animation](./research/chapters/grans-opening/map3-original-player-locomotion-animation.md) · [Map 3 Original Player Reference Frame](./research/chapters/grans-opening/map3-original-player-reference-frame.md) · [Map 3 Entity 142 Interactable Reference](./research/chapters/grans-opening/map3-entity142-interactable-reference.md)
- **Battle 01 static contracts:** [Map 3 to Battle 01 Admission](./research/chapters/grans-opening/map3-battle01-admission.md) · [Turn/Control](./research/chapters/grans-opening/map3-battle01-turn-control.md) · [Action/Effect](./research/chapters/grans-opening/map3-battle01-action-effect.md) · [Action Completion](./research/chapters/grans-opening/map3-battle01-action-completion.md) · [Turn Finalization](./research/chapters/grans-opening/map3-battle01-turn-finalization.md) · [Victory and Return](./research/chapters/grans-opening/map3-battle01-victory-return.md)
- **Retained replay records (disabled as current acceptance path per ADR 0010 `8D`):** [Original-Reference Replay Capability](./research/methods/original-reference-replay-capability.md) · [Original-Reference Replay Scenario API](./research/methods/original-reference-replay-scenario-api.md)

## Operations

[Remake entry](../remake/README.md), [development and verification](../remake/docs/development-and-verification.md#scope),
and [retained comparisons](../remake/docs/evidence/retained-comparisons.md) own current engine usage,
scoped acceptance, and historical failures. Read those owners before applying an old gate recipe.

- **Core task & governance runbooks:** [Agent Resume Route](./operations/agent-resume.md) · [Issue Governance](./operations/github-project-governance.md) *([Issues](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues) track work, linked PRs record review, and tracked documents own evidence and accepted behavior)* · [Bounded Data Work, Inspection, and Review Runbook](./operations/bounded-inspection-and-review.md) · [Local Private Inputs and Shared Tools](./operations/local-private-inputs.md) · [Phase 2 Research and Design Lane Runbook](./operations/phase2-lane-runbook.md) · [Documentation and Agent Instruction Audit](./operations/documentation-agent-audit.md)
- **Specialized tool & publication runbooks:** [Wiki Preview and Publication](./operations/wiki-preview.md) · [Godot Live Inspection](./operations/godot-live-inspection.md) · [BizHawk Debug Bridge](./operations/bizhawk-debug-bridge.md) · [Antigravity Collaboration](./operations/antigravity-collaboration.md)

## Decisions

Use the [ADR Status Index (`0001`–`0019`)](./decisions/README.md) to select currently active
guidance without reconstructing retired mechanisms or duplicating historical ADR authority:

- **Navigate by need:** [Quick Route by Question](./decisions/README.md#1-how-to-choose-current-guidance-quick-route) · [Complete ADR Status Matrix (`0001`–`0019`)](./decisions/README.md#2-complete-adr-status-matrix-00010019) · [Cross-ADR Overrides & Retired Mechanisms](./decisions/README.md#3-key-cross-adr-relationships-and-retired-mechanisms) · [Accepted Milestone vs. Open Boundaries](./decisions/README.md#4-accepted-milestone-status-vs-open--unsettled-boundaries)
- **Controlling overrides:** read scope and operational status before applying any older ADR.
  [ADR 0018](./decisions/0018-astra-role-routing-trial.md#current-routing) governs current task
  model routing, and [ADR 0019](./decisions/0019-state-and-content-driven-remake-engine.md) plus
  [`AGENTS.md`](../AGENTS.md#verification-rules) govern current remake engine architecture and
  verification policy.

## Evidence Vocabulary

- **Confirmed:** reproduced by the owning command or supported by appropriate named original evidence.
- **Inferred:** supported but not independently reproduced at the required boundary.
- **Unknown:** an explicit unresolved question, not an automatic emulator queue.

[README](../README.md) owns project scope, [`AGENTS.md`](../AGENTS.md) current working rules, and
the linked topic documents their detailed claims. History stays in Git and retained evidence.
