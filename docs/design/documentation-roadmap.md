# Documentation Roadmap and Governance Boundaries

- Status: **Confirmed repository governance guidance**; this document is not evidence about the
  original game and does not select a remake engine, product, platform, or commercial direction.
- Revised: 2026-11-29 (language scope under `#2468`)
- Scope: organize sourced rules and remake design into readable L0–L3 explanations without blurring
  evidence labels, original-game provenance, accepted remake choices, or unresolved **Unknown**s.

## Design and Support Scope

Use the [design map](design-map.md) to enter at the right depth: L0 vision, L1 overall gameplay,
L2 system design, or L3 mechanism specification. These levels organize reader questions; the
[Three-Layer Boundary](#three-layer-boundary) still governs who may change a claim and what
evidence backs it.

Maintain high-quality **English and Chinese L0–L2** design content. **L3 is English-only**:
L2 pages in either language link directly to the English mechanism or evidence owner. Do not
create, expand, translate, or review Chinese L3 summaries. Keep technical support in English:

| Source content | Disposition |
| --- | --- |
| [Vision](game-vision.md), [Gameplay Overview](synthesis/gameplay-overview.md), and system themes | Publish L0–L2 vision, gameplay loop, player choices, costs, and handoffs in English and Chinese. Keep evidence audits and historical slice comparisons in English repository owners. |
| Chapter and encounter design | Include story flow, player goals, optional/missable branches, encounter rules, and consequences. Worked analyses (such as [Battle01, Taros and Chessboard](synthesis/analyses/battle-design-analysis-pilot.md)) contribute **Inferred** design readings under explicit assumptions. Source matrices, capture comparisons, and reproduction commands stay in English. |
| L3 mechanism specifications and mixed behavior contracts (e.g., [map exploration](contracts/world/map-exploration.md), [spell resolution](contracts/battle/spell-resolution.md)) | Maintain complete, accurate English rules and evidence boundaries. Link directly from both L2 languages; do not maintain Chinese L3 excerpts. Player-facing implications belong in the relevant bilingual L2 theme. |
| Raw tables, ROM inventories, and developer lifecycle indexes ([items](contracts/party/item-definition-data.md), [spells](contracts/party/spell-definition-data.md), [campaign flags](../../remake/docs/content/campaign-flags.md)) | English technical support. Cite rule-significant values directly in L2/L3 design prose and link back to the single English owner. |
| Original research, [Map3 readiness](synthesis/milestones/map3-battle01-readiness.md), capability/verification ledgers, tooling, and operations | English repository support. Keep readiness ledgers and acceptance reports out of Chinese design bodies and the Wiki; extract distinct player-facing decisions to their design owner when needed. |
| Navigation | Offer English and Chinese L0–L2 routes. All L3 rule, evidence, configuration and implementation links go directly to the English owner, labeled `（英文源）` in Chinese prose. |

L0–L2 bilingual pages must preserve substantive goals, choices, conditions, consequences and
accepted/unknown boundaries. They are not replacements for, or abbreviated translations of, L3.


## Authoring Language Policy

**Confirmed repository policy:** English remains the canonical authoring and review language for
technical authority, original-game evidence, and new design specifications. Chinese design pages
under `docs/design/zh-CN/` provide complete, readable L0–L2 counterparts derived from accepted
`main`. A factual or design correction updates the affected English and Chinese L0–L2 pages
together. A translation-only correction need not change accurate English. Consult deeper evidence
only for a concrete conflict, ambiguity or new claim; do not turn translation review into a fresh
research audit. English L3 quality is reviewed in its own owning change.

**Confirmed current policy:** [`glossary.md`](./glossary.md) governs terminology
and readability across L0–L2 Chinese design prose:

- **Natural L0–L2 design prose, exact technical identifiers:** explain player situations, choices,
  costs, and consequences in natural Chinese rather than disassembly or audit jargon. Keep source
  symbols, macros, handlers, fixture IDs, paths, and numeric literals verbatim under R2.
- **Preserve gameplay-critical distinctions:** do not collapse `round` (整轮回合), `individual
  turn` (轮到某单位行动), and `action` (具体行动), nor blur joined / active / temporary follower
  or carried / equipped states.
- **Accepted `#1468` proper nouns:** Chinese L0–L2 prose may use independently accepted Chinese
  proper nouns from the `#1468` localization corpus (`#1504`/`#1506`, owned by
  [`remake/docs/application/localization-design.md`](../../remake/docs/application/localization-design.md#current-full-text-chinese-corpus)),
  optionally annotating the English name at first occurrence. Do **not** invent ad-hoc Chinese
  proper nouns; leave unreviewed entries in English.
- **Clean evidence placement:** collect repetitive general source/scope caveats into a compact
  **依据与边界** note or table column, while keeping decision-changing conditions, **Inferred**
  interpretations, and **Unknown** questions directly adjacent to the claim they qualify.
- See [`glossary.md#calibration-examples-l0l2-chinese-design-prose`](./glossary.md#calibration-examples-l0l2-chinese-design-prose)
  for the three short calibration examples (turn/action, proper nouns, evidence placement).

The [translation inventory](../../manifests/zh-translation-index.json) lists the maintained
L0–L2 mirrors. Under `#2468`, the 105 legacy Chinese L3 excerpts and detailed chapter files and
their index records were retired. Git retains the historical content. Bilingual L0–L2 pages link
directly to canonical English L3 owners. Glossary drift stays explicit until each page is
reviewed in its own slice. Do not re-anchor unreviewed mirrors. Update the live Wiki only through
the accepted-source publication workflow after repository integration. Game localization remains
independent under `#1468`.

## Design Information Architecture

**Confirmed repository policy:** `docs/design/` organizes its first level by ownership and evidence
role:

- `contracts/` — evidence-bound subsystem contracts, updated with the research slice when accepted
  findings change.
- `synthesis/` — cross-subsystem and player-facing explanations (`gameplay-overview.md`, `themes/`,
  `analyses/`, `milestones/`, and `chapters/`) consuming accepted evidence from `main`.
- Root governance files (`documentation-roadmap.md`, `glossary.md`, `game-vision.md`,
  `design-map.md`) govern or route across categories.
- `zh-CN/` — maintained L0–L2 Chinese counterparts preserving the canonical English relative
  path. Links to L3 mechanism contracts and detailed chapter guides go directly to canonical
  English owners.

Chapter folders follow the editorial sequence: `grans-opening`, `eastern-parmecia`,
`southern-travel-creed`, `northern-travel-mitula`, `moun-nazca-grans`, and
`final-confrontations-ending`. Keep one owner per cross-cutting topic and link rather than copying.
Do not create empty category scaffolding or wholesale file moves without a concrete navigation
need.

## Three-Layer Boundary

| Layer | Ownership and allowed content | Prohibited shortcut |
| --- | --- | --- |
| A. Original behavior/data contracts | `docs/research/`, `schemas/`, manifests, H2/H3 fixtures, and sourced design contracts record **Confirmed**, **Inferred**, and **Unknown** facts. | A source macro, field, or symbol name does not automatically establish player-visible meaning. Preserve the source label and explain only supported interpretations. |
| B. Reconstructed design explanation | `docs/design/` explains player-facing rules and consequences supported by Layer A, links the owning evidence, and keeps gaps **Unknown**. | Do not promote a static call, address, or plausible reading into confirmed original behavior, natural campaign reach, or original author intent. |
| C. Remake decisions | Modernization, implementation intent, and product choices belong in explicit decisions and remake acceptance owners. | Do not rewrite modernization as original behavior or use a synthesis page to silently pick an engine or product direction. |

**Confirmed repository rule:** Layer B is a traceable interpretation of accepted Layer A evidence,
not a second evidence system. **Inferred** readings remain **Inferred**, and **Unknown** behavior
stays explicit rather than being filled with narrative guesses.

## Pre-Synthesis Evidence Review

**Confirmed repository rule:** every substantive Layer B synthesis change must adversarially review
the Layer A evidence it explains—not merely copy a link. Where relevant to a claimed quantity,
order, or state transition, inspect the owning research prose, contract, fixture payload/ID, and
narrow H2/H3 owner. Test specifically for stale question queues, summaries broader than their
fixture, units reused across lifecycle stages, static call order presented as runtime outcome, and
controlled test seams presented as natural campaign play.

When owners disagree, do not pick the convenient answer or silently edit Layer A: exclude the
disputed claim or keep it **Unknown**, report the mismatch to the owning research lane, and wait
for an accepted owner correction.

## Current Baseline and Near-Term Synthesis

**Current scope agreement — Standard.** Bilingual L0–L2 design and English L3 rules lead readers from player
experience (`design-map.md`, `game-vision.md`, `gameplay-overview.md`) through system themes and
chapter overviews to exact behavior rules, then link out to English research, configuration, and
remake implementation owners.

Previous round-freeze notes (such as historical claims that the five core themes needed no further
rewrite) are **superseded**; full historical round records (`#1280`, `#1047`, `#2129`, `#2228`)
remain in Git and their Issue/PR history rather than being repeated here. Current active design
documentation status:

| Design surface | Current status | Active coordination |
| --- | --- | --- |
| Language scope and L3 navigation | Bilingual L0–L2 quality is maintained; Chinese L3 work is stopped. Repository link migration and retirement of the legacy Chinese L3 pages/index entries are complete. The maintained L0–L2 mirrors link directly to English L3 owners; the accepted-source Wiki migration is published and independently read back. | `#2468` complete |
| `game-vision.md`, `gameplay-overview.md`, `map-design-principles.md` (EN + `zh-CN`) | Reader-perspective rewrites are synchronized to the live Wiki. | `#2259` complete |
| `design-map.md`, `tactical-battle-loop.md`, `progression-and-economy.md` (EN + `zh-CN`) | Accepted bilingual rewrites are synchronized to the live Wiki, including both core L2 themes. | `#2259` complete |
| Wiki entry templates (`Home.md`, `_Sidebar.md`, `wiki-mirrors.tsv`) & live publication | `wiki-mirrors.tsv` maps **12** L0–L2 Chinese design bodies plus **3** fixed entries (**15** managed pages) with direct English L3 links (adding `Battle-AI-Mechanics` under `#3188`, plus `Randomness-and-Combat-Variance` and `SRPG-Randomness-Transparency` under `#3192`; live Wiki publication updates from post-merge accepted `origin/main`). The retired `Map-Exploration-Contract` page is removed; independent readback and repeat-publication no-op passed for the prior baseline. Follow the [publication workflow](../operations/wiki-preview.md) for accepted-source updates; chapter overviews and English L3 rules stay linked to the main repository. | `#2259` and `#2468` complete; `#3188` and `#3192` pending post-merge Wiki sync |
| `battle-numbers.md` (EN + `zh-CN`) — core combat numbers and growth quick reference | Accepted bilingual source; the Chinese theme is synchronized to Wiki title `Battle-Numbers`. | `#2259` complete |
| `battle-ai-mechanics.md` (EN + `zh-CN`) — battle AI mechanism dissection | Bilingual L2 mechanism Wiki covering the 68000 `StartAiControl` pipeline, 45-encounter staging census, trigger polygons, `SWARM`, 16 AI commandsets, 4×4 difficulty matrix, special attackers, dual RNG, and 7 source-confirmed implementation quirks; mapped to Wiki title `Battle-AI-Mechanics` (live Wiki publication follows post-merge `origin/main`). | `#3188` |
| `randomness-and-combat-variance.md` (EN + `zh-CN`) — randomness streams & combat variance dissection | Bilingual L2 mechanism Wiki covering both 68000 PRNGs, cross-stream overwrite sites, every combat/status/drop/break/EXP/level-up roll table, and the 1993 battle UI's hidden-information boundary (including the `0% / 15% / 30%` terrain-display offset); mapped to Wiki title `Randomness-and-Combat-Variance` (live Wiki publication follows post-merge `origin/main`). | `#3192` |
| `srpg-randomness-and-transparency.md` (EN + `zh-CN`) — SRPG randomness & information transparency analysis | Bilingual L2 comparative design essay (`Inferred` readings anchored to `randomness-and-combat-variance.md`) tracing how SRPGs evolved from SF2's 1993 hidden rolls toward combat forecasts, two-roll curves, deterministic intent displays, and modern tactical risk design; mapped to Wiki title `SRPG-Randomness-Transparency` (live Wiki publication follows post-merge `origin/main`). | `#3192` |
| UI, UX & modernization L2 overview and boundary calibration | Accepted bilingual `ui-and-modernization.md` and calibrated `modernization-design.md`; the Chinese theme is synchronized to Wiki title `UI-and-Modernization`. Historical baselines remain in their evidence owner, and open product/visual follow-ups retain separate ownership. | `#2386` complete; Wiki sync under completed `#2259` |
| `story-progression.md` and campaign event/chapter overviews | Bilingual chapter overviews run from Grans through [first Pacalon](synthesis/chapters/northern-travel-mitula/chapter-overview.md) and [Mitula and the rain return](synthesis/chapters/northern-travel-mitula/mitula-and-rain-return.md) ([中文](zh-CN/synthesis/chapters/northern-travel-mitula/mitula-and-rain-return.md)), then [Moun and the Nazca Ship](synthesis/chapters/moun-nazca-grans/chapter-overview.md) ([中文](zh-CN/synthesis/chapters/moun-nazca-grans/chapter-overview.md)), [the road to Granseal](synthesis/chapters/moun-nazca-grans/road-to-granseal.md) ([中文](zh-CN/synthesis/chapters/moun-nazca-grans/road-to-granseal.md)), [the final tower](synthesis/chapters/final-confrontations-ending/chapter-overview.md) ([中文](zh-CN/synthesis/chapters/final-confrontations-ending/chapter-overview.md)) and [the epilogue, credits, Battle00 and return](synthesis/chapters/final-confrontations-ending/epilogue-and-bonus.md) ([中文](zh-CN/synthesis/chapters/final-confrontations-ending/epilogue-and-bonus.md)). [Recruitment and following](synthesis/chapters/recruitment-and-following.md) ([中文](zh-CN/synthesis/chapters/recruitment-and-following.md)) connects all 30 members to their first opportunities, return visits and deployment. [Story items and vehicles](synthesis/chapters/story-items-and-vehicles.md) ([中文](zh-CN/synthesis/chapters/story-items-and-vehicles.md)) follows pickups, use and travel across chapters. Repository only. | `#2366` · `#2973` · `#2975` |
| Modern remake engine architecture & Debug support design entry | Accepted bilingual `engine-content-and-debug.md`, linked from design-map, architecture and debug-port; the Chinese theme is synchronized to Wiki title `Engine-Content-and-Debug`. Technical implementation owners remain in the main repository. | `#2358` complete; Wiki sync under completed `#2259` |
| Human quickstart, player guide, and local Windows packaging docs | `remake/docs/quickstart*.md`, `remake/docs/player-guide*.md`, `remake/README.md`, and `remake/docs/windows-local-candidate.md` authored for packaged play, public authored scenarios, and private collaborators (repo-only; live Wiki untouched; outside `zh-translation-index.json`). | `#2385` accepted after independent review (repo-only) |
| Engineering docs current-state / evidence separation | Eight current engineering entry pages and their historical evidence owners have completed independent acceptance. Final dialogue-skip and canonical-media wording is synchronized; future behavior changes update their capability owners. These engineering pages remain repo-only. | `#2383` complete |
| Art & audio asset production guide and experience overview | Accepted English asset-production guide and bilingual `art-and-audio.md`; the Chinese theme is synchronized to Wiki title `Art-and-Audio`. The production guide and implementation details remain in the main repository. | `#2384` complete; Wiki sync under completed `#2259` |
| ADR status index and developer navigation governance | Phases A (`docs/decisions/README.md` status index across ADRs `0001`–`0019` with minimal `agent-resume.md` routing, `#2446`), B (compact canonical `docs/README.md` top-level navigation preserving contract and unique-leaf discovery paths, `#2449`), and C (`docs/research/source-coverage.md` and `docs/research/indexing.md` calibration against live tracked `research-index` metrics and current ADR/verification policy, `#2450`) accepted and merged (repo-only; live Wiki untouched). | `#2387` complete (`#2446`, `#2449`, `#2450`; repo-only; live Wiki untouched) |
| Detailed chapter guides through Battle27 & later story sections | Accepted static research/synthesis within each page's stated boundary; later chapters link directly to English research rather than pending Chinese guides. | Story coverage in `docs/research/story-content-coverage.md` |

Historical reports, failed comparisons, [Map3–Battle01 readiness](synthesis/milestones/map3-battle01-readiness.md#accepted-current-milestone),
[retained comparisons](../../remake/docs/evidence/retained-comparisons.md#accepted-composition-review),
and [capability status](../../remake/docs/capability-status.md) retain their own authority.
Reorganizing or rewriting design prose never upgrades an **Unknown**, turns a failed comparison
into PASS, or expands claimed natural-play or remake coverage. [ADR 0019](../decisions/0019-state-and-content-driven-remake-engine.md)
owns current engine direction.

### Campaign lifecycle indexes

Developer lifecycle lookups under `remake/docs/content/` remain English technical owners linked
from L2/L3 design prose:

- [campaign flags](../../remake/docs/content/campaign-flags.md) — flag writers, readers, lifetimes,
  and receipts;
- [campaign items](../../remake/docs/content/campaign-items.md) — story item acquisition, custody,
  effects and persistence through first Pacalon.
- [campaign locations](../../remake/docs/content/campaign-locations.md) — setups, services, exits,
  and return/Continue;
- [campaign characters](../../remake/docs/content/campaign-characters.md) — recruitment, following,
  deployment, and persistence through first Pacalon. For later events see the
  [late campaign flags](../../remake/docs/content/campaign-flags-late-campaign.md).
- [campaign feature trace](../../remake/docs/capability-status.md#campaign-feature-trace) — shared
  remake capability entry.

Design pages cite these owners for technical lookup rather than copying raw flag or item tables.

### Bounded battle-design analysis pilot

The accepted [battle-design analysis pilot](synthesis/analyses/battle-design-analysis-pilot.md)
([中文](zh-CN/synthesis/analyses/battle-design-analysis-pilot.md)) and
[Battle02 first-contact analysis](synthesis/analyses/battle02-first-contact.md)
([中文](zh-CN/synthesis/analyses/battle02-first-contact.md)) demonstrate encounter-level design
readings: problem → rule/placement → player response and tradeoffs. The
[per-battle design analysis index](synthesis/analyses/battle-design-index.md)
([中文](zh-CN/synthesis/analyses/battle-design-index.md)) tracks the 45 original battle slots and
staged bilingual L2 encounter-analysis batches under
[`#2467`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2467). Such readings remain
**Inferred** under explicit preparation assumptions and never claim original author intent,
optimal routes, or difficulty scores.

### Reader structure and readability checklist

Organize L0–L3 design prose around three depths—**Overview** (L0/L1), **Themes and Chapter
Groups** (L2), and **Detailed References** (L3/contracts/research)—and check every revised design
page against these five rules:

1. **Player-first framing:** lead with the player's situation, legal choices, costs, and
   consequences—not disassembly call order, internal guards, or C# class lists.
2. **Natural wording with exact distinctions:** apply [`glossary.md`](./glossary.md) (keeping
   `round` / `individual turn` / `action`, joined / active / follower, and held / equipped
   distinct; preserving R2 identifiers only where needed).
3. **Disciplined evidence placement:** put general baseline/scope caveats in a compact
   **依据与边界** note or table column; keep decision-changing conditions, **Inferred** readings,
   and **Unknown**s immediately next to the affected claim.
4. **No execution-log bloat:** keep per-PR test transcripts, seed logs, and historical acceptance
   receipts in `remake/docs/evidence/` or PR history, never piled onto design prose.
5. **No invented intent or ad-hoc names:** never speculate on original author intent or invent
   Chinese proper nouns outside accepted `#1468` / reviewed glossary entries.

**Verification for documentation-only slices:** run direct prose/scope review, relative-link and
anchor checks, UTF-8 and private-boundary checks, `git diff --check`, applicable `zh-meta` checks,
and the clean-head verification planner / scoped CI. Do **not** run Godot, engine suites, H3, or
normal/full verification solely for documentation changes.

### Bounded translation repair agreement

**Current scope agreement — Standard.** Maintain bilingual L0–L2 quality and direct English
L3 references. Repository-side link/file/inventory retirement and accepted-source Wiki navigation
publication are complete under `#2468`. Use the [inventory](../../manifests/zh-translation-index.json)
for the maintained page set and `sf2 zh-meta list --json` for per-page drift.

For each bounded update:

1. **Start from accepted `main`:** identify the level, English owner, substantive changes and
   competing writes. No new L3 translation or summary task is in scope.
2. **Review the right problem:** check both languages when facts or design change; for translation
   corrections, compare the existing English and glossary. Follow deeper evidence only to resolve
   a concrete discrepancy. Preserve complete L0–L2 meaning, not a shortened surrogate.
3. **Use direct references:** bilingual L0–L2 navigation remains available; links to L3 go directly
   to English, clearly labeled in Chinese. Do not route through legacy Chinese L3 excerpts.
4. **Keep inventory honest:** remove retired L3 records with their navigation/page migration;
   re-anchor only actually reviewed retained L0–L2 pages. A glossary revision may expose drift in
   old records during migration; it is not a reason to resume the stopped L3 queue.
5. **Verify proportionally:** direct scope, link/anchor, private-boundary and `zh-meta` checks plus
   the committed planner/scoped CI. Keep remaining drift and cutover gaps explicit. No game,
   engine or full research run is required solely by prose changes.

## Long-Term Directions

Beyond the maintained bilingual L0–L2 explanations and English L3 rules, broader extensions—experiential map redesign, exhaustive roster
optimization, balance curves, or battle simulators—remain **Unknown future directions**, not active
commitments or remake balance targets.

## Reusable Authoring Structure

Organize design documents by coherent subject matter, reader flow, and maintainable ownership. Do
not impose arbitrary line or word caps, split documents solely for length, or strip necessary
explanation to hit a brevity target (the handwritten-source line limit does not apply to design
Markdown). Choose an opening that fits the level: L0 conveys the journey and remake vision; L1
connects preparation, battle, and return; L2 explains system choices and tradeoffs; L3 states exact
conditions, order, exceptions, cancellation, and failure rules.

## External Reference Provenance and Selective Adoption

**Confirmed external-reference provenance:** selected structural prompts (player-verb inventory,
system-dynamics map, game-dissection report, full design brief, reference-game boundary) were
adapted on 2026-08-01 from MIT-licensed `DY-2026/GameDesignOS` at pinned commit
`d01dfebc6eac7a619b9a18f3cbafa51270d1edba` without copying template text or adopting its
nine-directory workspace, commercial framing, or second evidence system.

## Collaboration and Continuing Hygiene

Synthesis edits must not rewrite a Layer A subsystem contract in parallel with its active research
worker. When an accepted finding changes a conclusion, update the owning research note,
fixture/contract, and design explanation together so traceability stays bidirectional.
[`party-roster-state.md`](contracts/party/party-roster-state.md) remains registered in
`src/sf2tool/design_contracts.py` with bidirectional fixture validation.
