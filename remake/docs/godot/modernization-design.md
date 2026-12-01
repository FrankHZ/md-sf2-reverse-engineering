# Modernization Design

This page owns the proposed local services and System Menu battle overview. The
[functional UI index](ui-scene-review.md#ui-function-index) leads to current page specifications
and evidence. For the design direction, see the bilingual L2 overview in
[English](../../../docs/design/synthesis/themes/ui-and-modernization.md) or
[Simplified Chinese](../../../docs/design/zh-CN/synthesis/themes/ui-and-modernization.md).

<a id="current-status-matrix-implemented-vs-proposed-vs-open"></a>

## Current modernization

The selected campaign reaches the Map0 north gate after Battle29, with a route south into the
Tristan caves. [Campaign coverage](../capability-status.md#campaign-feature-trace) ·
[Selected campaign and language pair](../application/battle29-mitula-exterior.md#formal-selected-pair)

[Gameplay aids](host-ui.md#gameplay-aids) includes the implemented
[Battle animations setting](battle-ui-composition.md#battle-animations-setting-2439).
The [shared visual language](ui-design-language.md) supplies the reading, layout and input rules.
Current [dialogue skip](presentation.md#scripted-skip-and-input-handoff),
[battlefield inspection](battle-ui-composition.md#read-only-inspection-and-the-member-view), and
[audio and graphics choices](../../../docs/design/synthesis/themes/art-and-audio.md) are documented
with their respective constraints.

## Local services and battle overview (#1543)

This section owns the **unimplemented design proposal** for
[#1543](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1543) (**Standard rigor**).
Its goal is to reduce repeated service travel and battlefield orientation work while keeping story
access, transactions, and hidden information under their existing owners. Product approval remains
**Unknown**; nothing in this section authorizes implementation or describes capabilities already
available to players.

*(The historical `27f7416b` Battle04-era source-chain audit that established why host shortcuts
cannot fabricate `ShopWait`/`ChurchWait` or replay absent NPC scripts is archived in
[Modernization Design Historical Records](../evidence/modernization-design-records.md#1543-historical-baseline-inspection-27f7416b).
In-world Shops [Buy/Sell/Repair/Deals], Church [Raise/Cure/Promote/Record], and post-Taros Caravan
are now implemented through ordinary NPC/world access across the accepted campaign, whereas remote
near-town access remains unimplemented.)*

Original-game evidence remains separate: the
[service contract](../../../docs/design/contracts/party/service-interactions.md) documents pinned
SF2DISASM service behavior; neither this proposal nor remake transactions claim original remote
service access.

### Recommended town access

**Proposed, awaiting product choice:** `Menu → Journey → Local services` would name one eligible
town and offer its currently admitted services inside that town's safe areas or a small
content-declared approach area outside its entrance—never as a global list of every visited
merchant.

| Condition at request time | Proposed result |
| --- | --- |
| First arrival / town never visited | No remote purchase or treatment; enter town normally first. |
| Visited town, unlocked service, safe town/approach area | Offer only that town's current setup and service list. |
| Farther wilderness, dungeon, another town's territory | No remote service; no nearest-town fallback by distance alone. |
| Battle, dialogue, cutscene, transition, pending encounter, or active transaction | Unavailable with one contextual reason; opening the Menu never makes a service legal. |
| Story lockdown, evacuated town, absent provider, or changed setup | Re-evaluate live setup; prior discovery never overrides closure or exposes future stock. |
| Overlapping or unresolved approach area | Withhold access until content assigns an unambiguous town. |
| Save requested from Local services | Close the service first, then query the real current field location; remote Church never grants save-anywhere. |

Application would own availability and committing entry; Content would own town/approach
association, discoverable providers, setup predicates, and stock bindings. No such discovery fact
or town-service association is implemented today. NPC conversation, quests, and first-visit scenes
would stay world-only.

**Product trade-offs (unapproved):**
- *Inside-town shortcut only* (conservative fallback; removes counter walk only).
- *Visited, unlocked near-town service* (**recommended default**, subject to product approval of
  the deliberate reduction in travel/attrition risk).
- *Any visited town from anywhere* (deferred; alters economy and attrition substantially).
- *Remote Church save-anywhere* (**excluded**; keep current Save eligibility and Continue rules).

### Read-only battle overview

**Proposed (separate from already-implemented Free Inspection Map `#1633`):** an on-demand
whole-board schematic via `Menu → Battle overview`, available only at a settled player
movement/action/target selection (disabled during entry, enemy turns, motion, animations, region
programs, appearances, retreat, or outcome return). Closing restores the Menu row and unchanged
battle selection.

| Displayed information | Required disclosure boundary |
| --- | --- |
| Board outline and terrain classes | Current `BattleDefinition` clipped to `SourceMapRegion`; no full world map, hidden passages, or unadmitted overlays. |
| Allies and known enemies | Public board actors after appearance/visibility filtering only; never copy raw deployment rosters, pending spawn batches (`BattleSpawnRules` before `BattleMapViewport.PresentAppearance`), reserve enemies, or hidden enemy totals. |
| Active actor, target, and preview | Approved board projection; distinguish committed position from movement preview; never show enemy AI targets, planned paths, or future queues. |
| Camera rectangle | Current viewport geometry clipped to battle region; opening never retargets the camera. |
| Objective | Only already player-disclosed text/position; omit until an owning content contract supplies it. |

The first version would be strictly **read-only** (no click-to-move, auto-path, target commit, AI
threat overlay, or camera movement), using distinct shapes plus labels and an inspectable unit list
rather than shrinking the 96px world cells for a permanent corner minimap.

**Minimum acceptance if `#1543` is later selected for implementation (not run):**
- Availability & stale-state rejection across visited/unvisited/closed/busy cases;
- Exact reuse of real Shop/Church terms, prices, inventory/status updates, and refusal rules;
- Predictable focus return and non-reusable input across Menu/Local services/Save;
- Battle overview public-board filtering proving pending spawns and hidden objectives never leak;
- Readable EN/`zh-CN` layout with keyboard/pad/mouse parity.

---

## Optional objective and destination guidance (#1578)

**Modern guidance** shows the current disclosed goal and next step during supported exploration
before and after the voyage, through the selected northern boundary. It also controls pickup
glints, which use their own visibility rules.
[Objective and pickup guidance](objective-guidance.md) ·
[Earlier panel and preference observations](../evidence/field-program-verification-records.md#pre-voyage-panel-and-preference-records)

## Held 1.5× acceleration (#1619)

<a id="behavioral-contract-current-accepted-implementation"></a>

The applied **Hold speed** setting paces eligible automatic opening, exploration and battle
playback while Accelerate is held. Dialogue reveal and routine battle messages have their own
controls.
[Host preference and defaults](host-ui.md#gameplay-aids) ·
[Opening input and playback](presentation.md#pre-title-opening) ·
[Battle Speed](host-ui.md#battle-speed)

[Current Hold speed checks](../verification/host.md#hold-speed-preference-2168) ·
[Exploration observations](../verification/field-programs.md#held-exploration-rate-1619-a) ·
[Battle observations](../verification/host.md#held-battle-rate-1619-bc) ·
[Accepted acceleration agreements](../evidence/presentation-agreement-records.md#held-acceleration-agreements-1619-a-and-1619-bc) ·
[Historical source baseline, staged plan and pilot budget](../evidence/modernization-design-records.md#1619-pre-implementation-baseline-staged-plan-and-pilot-budget-a480804e)

## Verification boundary

The page specifications and their linked records define the observed boundaries. Human reading
comfort, physical devices and original hardware timing remain **Unknown** beyond those checks.
The [historical design records](../evidence/modernization-design-records.md) preserve the earlier
service and acceleration baselines.
