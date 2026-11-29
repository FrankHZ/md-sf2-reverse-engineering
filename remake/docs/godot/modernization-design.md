# Modernization Design

> - **Player & designer L2 overview:** [UI, UX, and Modernization](../../../docs/design/synthesis/themes/ui-and-modernization.md) · [中文版](../../../docs/design/zh-CN/synthesis/themes/ui-and-modernization.md)
> - **Visual language & scene owners:** [Shared Visual Language](ui-design-language.md) · [UI Scene Review](ui-scene-review.md) · [Host UI](host-ui.md) · [Input Remapping](input-remapping.md) · [Historical baseline records](../evidence/modernization-design-records.md)

This technical owner tracks the status and design boundaries of remake modernizations across
exploration, battle, guidance, pacing, and proposed convenience features. Every item below keeps
**implemented accepted behavior**, **unimplemented proposals**, and **open defects / human review**
strictly separate against accepted `main` (connected campaign playable through Battle26 and first
drought-state Pacalon; see [Capability Status](../capability-status.md#campaign-feature-trace)).

## Current Status Matrix (Implemented vs. Proposed vs. Open)

| Feature or proposal | Status on accepted `main` | Authoritative owner & explicit boundary |
| --- | --- | --- |
| **Optional objective text & pickup glints (`#1578`, `#2024`)** | **Implemented (text pre-boarding; glints separate)** | [Objective Guidance](objective-guidance.md) · [Section below](#optional-objective-and-destination-guidance-1578). Shared `Modern guidance` toggle (default On): **objective text** covers New Game through ship boarding (`#2436` post-boarding text is **open / not implemented**); **pickup glints** query `QueryUnclaimedFieldItems` independently per map under collection/area/occlusion rules (not gated by boarding; not every later pickup individually observed). |
| **Held acceleration (`#1619`, `#2168`)** | **Implemented (exploration & battle)** | [Section below](#held-15-acceleration-1619) · [Presentation](presentation.md#held-exploration-acceleration-1619-a) · [Host UI](host-ui.md#implemented-composition-and-return). `Shift` hold at `1.5×`–`3×` (default `1.5×`); subjective comfort remains **Unknown**. |
| **Large text mode (`#2391`)** | **Implemented (per-scene layouts)** | [Shared Visual Language](ui-design-language.md#large-text-mode). Default On (36px body / 29px caption; Off restores 30px/24px); adapts dialogue, battle HUD/cards, party/inventory, and Settings individually rather than uniform scaling. Service lists (Shop/Church) remain proposed follow-up. |
| **Global dialogue segment skip (`#2405`, `#2438`)** | **Implemented (field, battle story, outcomes)** | [Dialogue Skip Design](../application/dialogue-skip-design.md). Mapped `Cancel` (`Esc`) finishes active scripted dialogue segments while preserving explicit choices, services, battle receipts, and independent opening/Witch entry. |
| **Read-only battle inspection & on-demand Map (`#1633`)** | **Implemented** | [Battle UI Composition](battle-ui-composition.md) · [Presentation](presentation.md#battle-inspection-and-on-demand-map-1633). Reached via Movement Cancel → Free Inspection → empty tile → Map. Distinct from `#1543`'s unimplemented System Menu schematic proposal. |
| **Three-bus Audio & Original/HD mode (`#2361`, `#1699`)** | **Implemented (partial HD rollout)** | [Art, Audio & Original/HD Experience](../../../docs/design/synthesis/themes/art-and-audio.md) · [Asset Production Guide](../content/asset-production-guide.md). Human visual/listening acceptance remains **Unknown**. |
| **Near-town remote services (`#1543`)** | **Proposed (unimplemented)** | [Section below](#local-services-and-battle-overview-1543) · [Recommended town access](#recommended-town-access). Awaiting product choice. |
| **System Menu battle overview schematic (`#1543`)** | **Proposed (unimplemented)** | [Read-only battle overview](#read-only-battle-overview). Separate from already-implemented Free Inspection Map (`#1633`). |
| **Post-boarding objective guidance (`#2436`)** | **Proposed / open** | Extend `#1578` text guidance from boarding through Battle26 / Pacalon. Not yet implemented. |
| **Disable battle close-up animations (`#2439`)** | **Proposed / open** | Optional setting to skip battle close-up animations while retaining result feedback and full settlement. Not yet implemented. |
| **Starting unified item depot (`#2403`)** | **Proposed / open** | Early item storage before post-Taros Caravan (`Battle18`). Not yet implemented. |
| **Enemy strategy / difficulty settings (`#2404`)** | **Proposed / open** | New Game and System Menu difficulty / enemy strategy options. Not yet implemented. |
| **Open UI, viewport, rendering & story defects** | **Open (do not treat as resolved)** | `#2434` (near-4K maximized top-right Menu button hit mismatch), `#2440` (paused exploration resize redraw), `#2437` (Map6 NPC dynamic roof-tile occlusion), `#2442` (Ribble post-mayor event-table switching), and `#2406` (voyage pacing/camera human visual review still open). |

---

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

**Implemented: objective text covers pre-boarding main story (`#1578`, `#1710`, `#2072`;
post-boarding text tracked under `#2436`); field pickup glints (`#2024`, `#2062`) share the same
toggle via a separate per-map query.**

Modern guidance renders one passive, non-focusable text panel with two short paragraphs (current
objective and next step) during ordinary field control and while the root gameplay menu owns input.
It obeys the **Settings → Gameplay aids → Modern guidance** preference (default On, including older
preference files without the key) and collapses whenever dialogue, automatic scenes, services,
battle, or other host windows own input. The same preference independently enables field
[pickup glints](objective-guidance.md#field-pickup-glints) (`ExplorationSessionView` queries
`QueryUnclaimedFieldItems` separately from objective-text rules, applying map placement, receipt
flag, traversal-area, and foreground/roof occlusion rules during open field control without a
pre-boarding cutoff; shared mechanism eligibility does not claim every later pickup was individually
observed).

- **Historical evolution:** The early `#1705` pilot included world entrance markers; `#1710`
  established the independent text panel; `#2072` retired destination circles/markers and per-map
  coordinate bindings in favor of pure text precision.
- **Objective-text disclosure rule:** `GameSession.QueryFieldGuidance` reads only reached story
  flags, admitted map/setup, and optional area/companion predicates without mutating clocks, RNG,
  flags, or saves. Text stays strictly within story-disclosed knowledge, honors custom protagonist
  names, and clears immediately at ship boarding (`F74`/`F700`).
- **Coverage & open work:** Accepted objective-text coverage covers New Game through boarding
  ([Objective Guidance](objective-guidance.md)). Extending objective text from boarding through
  Battle26 and Pacalon is an **open implementation request** (`#2436`); human review of default-on
  wording and usefulness remains with `#1578` / `#1456`.

---

## Held 1.5× acceleration (#1619)

**Implemented and accepted in both exploration and battle (`#1619` Stages A/B/C and `#2168`).**

Holding `Accelerate` (default keyboard `Shift` on either side; gamepad unbound by default and
optionally bindable in Settings) applies the selected **Settings → Gameplay aids → Hold speed**
multiplier (`1.5×` / `2×` / `2.5×` / `3×`, default `1.5×`) while held and restores `1×`
immediately on release.

### Behavioral contract (current accepted implementation)

| Domain | Accepted behavior and boundary |
| --- | --- |
| **Exploration & autonomous scripts** | Feeds `wallDelta × rate` into the existing 60 Hz clock (capped at 4 steps/callback; excess host time dropped, never compensating bursts). Player, NPCs, followers, animations, and autonomous script waits/camera/fades scale together so the player never outruns the world clock. |
| **Battle** | One scaled 60 Hz parent budget routes player/automatic board movement, appearances, attack/spell/HEAL/death/status scenes, round programs, and automatic continuation while keeping turn legality, AI, ranges, and costs in Application/Domain. |
| **Reading, choices & menus** | Ordinary dialogue, input-waiting/overflowing reading (`FieldTextPhase.Input` or panel `MoreBelow`), choice polls, Confirm/Cancel/shortcuts, services, and menu/target/inspection navigation stay `1×`. **Accepted automatic-opening exception (`AutomaticOpeningPlayback`):** during eligible non-input, non-overflowing pre-title opening playback (`IsOpeningSequence`), text reveal scales with `gameplayDelta`. Holding `Shift` never confirms a choice, skips text, or submits a movement command on its own. |
| **Audio** | Sample rate, pitch, and music playback speed stay unchanged; finite music/cue completions remain real (never synthetically finished). |
| **Input & safety guards** | Uses a dedicated acceleration release latch; disarms synchronously on modals, menus, focus loss, hide, ordinary field map transfers (`fieldChanged && !IsOpeningSequence`), field↔battle handoff, Save/Continue (always starts `1×`), and active entry/dialogue skip; requires fresh press after disarming. Pre-title opening playback retains held acceleration across its own internal scene-map loads. |

- **Distinct from Message Speed:** Original battle Speed presets (`0`–`3` in Options → Speed, mapped
  to modern reveal rates 15/30/60 cps and Instant, plus optional ordinary hit/coin message
  filtering) remain a separate control ([Battle Speed](presentation.md#battle-speed-and-selective-messages-1650))
  and are never rewritten by held acceleration.
- **Determinism note:** Acceleration adds no extra RNG draws per action, but equal real-time hold
  durations advance more logical steps and NPC opportunities, so seeds/collisions can legitimately
  differ across different wall-clock holds.
- **Accepted verification owners:** [Presentation acceleration records](../evidence/presentation-agreement-records.md#held-acceleration-agreements-1619-a-and-1619-bc),
  [Field exploration rate acceptance](../verification/field-programs.md#held-exploration-rate-1619-a),
  [Battle rate acceptance](../verification/host.md#held-battle-rate-1619-bc), and
  [Host preferences transaction](host-ui.md#implemented-composition-and-return). Pre-implementation
  source baseline (`a480804e`), slice plan, and pilot budgets are archived in
  [Modernization Design Historical Records](../evidence/modernization-design-records.md#1619-pre-implementation-baseline-staged-plan-and-pilot-budget-a480804e).
  Subjective comfort, original hardware timing, all-device drivers, and unrelated shutdown warnings
  remain **Unknown**.

---

## Verification boundary

Documentation-only updates to this page use direct link/anchor, diff, and committed-plan/CI checks
and establish **no** new runtime acceptance. Each implemented feature retains its own linked
verification owner above; unimplemented proposals (`#1543`, `#2436`, `#2439`, `#2403`, `#2404`) and
open defects (`#2434`, `#2440`, `#2437`, `#2442`, `#2406`) require their own scoped code and
acceptance slices before being described as implemented or resolved.
