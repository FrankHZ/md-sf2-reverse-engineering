# Source Coverage and Research Cadence

- Status: **Confirmed** for tracked research-index relationships and cited prior pinned-checkout
  denominators (no new acquisition or upstream/H1 re-verification added in this summary calibration)
- Calibration date: 2026-11-29 (tracked index verified at `manifests/research-index.json` with
  `UpstreamSourcesChecked=False`, `H1ListingChecked=False`)
- ROM baseline: USA retail, SHA-256
  `9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9` ([baseline](../../README.md#pinned-original-baseline))
- Source baseline: `ShiningForceCentral/SF2DISASM` `master` commit
  `c834c652b6862bc5679fd7f69a38a7093206efc6`

## What “Covered” Means

There is no honest single completion percentage for reverse engineering this game. One ASM file can
contain unrelated routines, one H3 fixture can observe a bounded handler seam without proving
natural play reachability, and a parsed static table does not prove runtime consumer semantics.
Report every research counter with its exact denominator, command/source, and evidence level rather
than treating file, fixture, or address counts as instruction, natural-route, or whole-game
completion.

Use the right ledger for the question you are asking:

- **Physical ROM offsets & split files:** [`rom-block-ledger.md`](./rom-block-ledger.md) (18
  physical sections covering all `2,097,152` bytes, `1,748` split entries),
  [documented subranges and byte totals](./rom-block-ledger.md#documented-subranges) and
  [split families](./rom-split-families.md).
- **Chapter & conditional story evidence:** [`story-content-coverage.md`](./story-content-coverage.md)
  routes accepted static story accounts through Zeon, the epilogue, credits, and `Battle0`, keeping
  encounter/optional omissions explicit. Prose chapter accounts do **not** inflate the registered
  fixture or index denominators below.
- **Machine-readable symbol/fixture bindings:** [`indexing.md`](./indexing.md) owns the validation
  contract for `manifests/research-index.json`.

The strictest executable-code proxy is **indexed file reach**: a source file counts once when at
least one named symbol in it is bound in `manifests/research-index.json` to executable H2/H3
evidence. It proves file-level symbol reach, **not** line, branch, or semantic completeness.

### Current Tracked Metrics and Denominators

| Metric | Value | Denominator / provenance | What it does **not** prove |
| --- | ---: | --- | --- |
| Pinned ASM files *(prior pinned-checkout denominator)* | 2,106 | `387` under `disasm/code`, `1,690` under `disasm/data`, `29` root/support files from prior pinned-checkout enumeration of `SF2DISASM` `c834c652` (not re-enumerated by tracked-only `sf2 research-index test` when `UpstreamSourcesChecked=False`). | Instruction coverage or semantic understanding. |
| Indexed findings (`Records`) | 1,627 | `uv run --locked sf2 research-index list --summary` / `test`: `1,627` `confirmed`, `0` `inferred`, `0` `unknown` (`1,590` `h1-68000` + `37` `z80-music-bank`). | Zero open research **Unknown**s — open behavioral questions live in the linked research docs and contracts. |
| Referenced fixtures (`Fixtures`) | 199 | `sf2 research-index list --summary` / `test`: `103` indexed H2 fixtures (`103/103` files in `tests/fixtures/h2/`) + `96` indexed H3 fixtures (`96/96` files in `tests/fixtures/h3/`). | Whole-game runtime parity; each H3 fixture proves only its named bounded seam. |
| Address bindings (`AddressBindings`) | 3,111 | `sf2 research-index test` checked ROM/RAM bindings between `manifests/research-index.json` and referenced fixtures. | Unobserved caller chains or frame/hardware timing. |
| Executable code-file reach | 98.45% | `381` `IndexedCodeFiles` (`sf2 research-index test`) / `387` prior pinned `disasm/code` ASM files. The remaining `6` files are explicit H2-owned exceptions listed below. | Function, branch, or instruction coverage. |
| H2 data-ASM inventory | 100.00% | `1,690 / 1,690` prior pinned `disasm/data` ASM files belong to deterministic H2 inventory rails (closure recorded in [`sound-data-inventory.md`](./presentation/sound-data-inventory.md) alongside [`map-data-inventory.md`](./world/map-data-inventory.md) and the other data-inventory owners). | Runtime consumer semantics or natural campaign reach. |
| Indexed data-file reach | 60.18% | `1,017` `IndexedDataFiles` (`sf2 research-index test`: `980` H1-domain + `37` Z80 music-bank songs) / `1,690` prior pinned `disasm/data` ASM files. | Unlabeled containers, `662` include-site-only map bodies, and unassembled alternates stay outside strict symbol reach despite H2 inventory coverage. |
| Linked research docs & design contracts | 66 / 68 | `sf2 research-index test`: `66` `ResearchDocuments` and `68` `DesignContracts` (all `68` also validated by `uv run --locked sf2 design-contracts test`). | Does not count unregistered chapter prose accounts in `story-content-coverage.md`. |

*Note on retired manual counters:* an earlier table row (`H2 ROM table ranges = 25`) was a manual
July 2026 snapshot frozen at commit `75a291dd` (when H2 fixtures stood at `70`) covering only early
core/enemy/item-auxiliary/sprite-dialogue ranges. The [ROM ledger](./rom-block-ledger.md#documented-subranges)
counts disjoint subranges across `18` sections separately from the `103` H2 fixtures and
`77` tracked `manifests/extractions/*.json` manifests.

### Six Explicit Code-File Exceptions Outside Strict Symbol Reach (`381 / 387`)

The six `disasm/code` files outside `IndexedCodeFiles` are explicitly owned H2 exceptions, not
uninspected backlog:

- `code/common/stats/items/fielditemeffects.asm`, `itemactions_1.asm`, and
  `itemfunctions_s7_0.asm` — unassembled alternate item sources covered by
  [`common-stats.md`](./party/common-stats.md);
- `code/common/menus/writememberlisttext.asm` — overlapping alternate implementation covered by
  [`common-menus.md`](./presentation/common-menus.md);
- `code/common/scripting/text/unused_textfunctionsdata.asm` — unlabeled byte range covered by
  [`common-scripting.md`](./world/common-scripting.md) that cannot satisfy a named-symbol contract;
- `code/common/tech/sound/sounddriver.asm` — standalone Z80 sound driver separately assembled and
  H2-hashed under [`technical-services.md`](./system/technical-services.md), whose symbols do not
  exist in the 68000 H1 listing.

### Four Independent Frontiers (Do Not Conflate)

| Frontier | Current authoritative owner | Boundary |
| --- | --- | --- |
| **Original static evidence (H1/H2)** | This page, [`rom-block-ledger.md`](./rom-block-ledger.md), [`story-content-coverage.md`](./story-content-coverage.md), and the subsystem owners below | Byte-identical USA ROM rebuild (`H1`), `381/387` code-file symbol reach (+ `6` H2 exceptions), `1,690/1,690` data-ASM inventory, and static story spine through Zeon/epilogue/`Battle0` with explicit omissions. |
| **Original runtime observations (H3)** | [`map3-battle01-readiness.md#accepted-original-frontier`](../design/synthesis/milestones/map3-battle01-readiness.md#accepted-original-frontier), [`map3-messenger-acceptance.md`](./chapters/grans-opening/map3-messenger-acceptance.md), and the `96` bounded H3 fixtures | Bounded single-seam handler/service/combat matrices plus controlled Map 3 → Battle 01 observations; does **not** prove natural New Game continuity, uninterrupted play, later chapters, or hardware-exact `8C` timing. |
| **Design contracts & synthesis (EN / `zh-CN`)** | [`design-map.md`](../design/design-map.md), [`documentation-roadmap.md`](../design/documentation-roadmap.md), and `docs/design/contracts/` | Engine-neutral L0–L3 rules and **Inferred** explanations consuming accepted evidence; never upgrades an **Unknown** or acts as original-game proof. |
| **Remake implementation & playability** | [`capability-status.md#campaign-feature-trace`](../../remake/docs/capability-status.md#campaign-feature-trace), [`remaining-campaign-risk-baseline.md`](../../remake/docs/application/remaining-campaign-risk-baseline.md), and [`map3-battle01-readiness.md#accepted-current-milestone`](../design/synthesis/milestones/map3-battle01-readiness.md#accepted-current-milestone) | The private continuous Map 3 → Battle 01 victory → usable `5B` return milestone was independently accepted on **2026-10-05** under default-keyboard-A, modern deterministic clock, `7C`/`8D`/`10A` (composed evidence without generating a fresh full executable modern report; historical `Unavailable`/`milestonePass=false` verdicts stay unchanged). Broader remake playability is owned under `remake/docs/`, not duplicated here; public asset redistribution and `8C` remain outside acceptance. |

## Subsystem Boundary

Every historical per-slice closure, fixture matrix, and grouped **Unknown** register lives in its
owning research document rather than being duplicated here. Use the table below to jump directly to
the authoritative owner for each domain:

| Domain | Authoritative research owners | Established static / bounded H3 scope | Retained **Unknown** / excluded boundary |
| --- | --- | --- | --- |
| **Original ROM rebuild & layout** | [`reproducible-original.md`](./reproducible-original.md) · [`rom-block-ledger.md`](./rom-block-ledger.md) · [`rom-split-families.md`](./rom-split-families.md) | Byte-identical USA ROM build (`H0`/`H1`), `18` physical sections, `1,748` split entries and [documented subranges](./rom-block-ledger.md#documented-subranges). | Unreferenced/reserved byte semantics (e.g., `S17-ally-tail`); ROM layout is not runtime behavior. |
| **Core stats, growth & party data** | [`static-core-data.md`](./party/static-core-data.md) · [`ally-growth.md`](./party/ally-growth.md) · [`enemy-promotions.md`](./party/enemy-promotions.md) · [`common-stats.md`](./party/common-stats.md) · [`ally-data-inventory.md`](./party/ally-data-inventory.md) · [`core-stats-data-inventory.md`](./party/core-stats-data-inventory.md) | Complete ally/class/item/spell/enemy/promotion/drop/gold/item-auxiliary/enemy-map-sprite inventories, `31` getters, `53` mutators, clamp & distance contracts. | Natural campaign reachability, full-transaction promotion/SRAM persistence, unused tail/corrupt-state reach. |
| **Battle engine, AI, pathfinding & scenes** | [`runtime-rng-and-battle-math.md`](./battle/runtime-rng-and-battle-math.md) · [`battle-ai.md`](./battle/battle-ai.md) · [`battlefield-pathfinding.md`](./battle/battlefield-pathfinding.md) · [`battle-loop.md`](./battle/battle-loop.md) · [`battle-actions.md`](./battle/battle-actions.md) · [`battle-functions.md`](./battle/battle-functions.md) · [`battle-scene-engine.md`](./battle/battle-scene-engine.md) · [`battle-cutscenes.md`](./battle/battle-cutscenes.md) | File-level reach across all `183` files in `code/gameflow/battle`; combat/spell/EXP/status math, `48×48` pathfinding, AI filters/scoring/commandsets, `54`-site message corpus, scene/animation/cutscene inventories. | Deeper special-helper branches, full boss action trajectories, suspended battle persistence, VDP/frame playback timing. |
| **Battle static data tables** | [`battle-global-data.md`](./battle/battle-global-data.md) · [`battle-cutscene-data.md`](./battle/battle-cutscene-data.md) · [`battle-spriteset-data.md`](./battle/battle-spriteset-data.md) · [`battle-routing-data.md`](./battle/battle-routing-data.md) · [`battle01-placement.md`](./chapters/grans-opening/battle01-placement.md) | Complete global battle, cutscene, spriteset, routing, and terrain tables (`slots 0–44`) with source/H1/ROM parity. | Table presence does not establish natural encounter order, mandatory play, or runtime consumer outcomes. |
| **Scripting, maps & map-event state** | [`common-scripting.md`](./world/common-scripting.md) · [`common-maps.md`](./world/common-maps.md) · [`map-data-inventory.md`](./world/map-data-inventory.md) · [`map-content.md`](./world/map-content.md) · [`field-search-control.md`](./world/field-search-control.md) · [`field-item-effects.md`](./world/field-item-effects.md) · [Map-event state owners](../README.md#map-data-event-state-and-caller-handoffs) | `90`-slot map-script & `80`-slot entity-action dispatchers, `304` programs, `79`-map canonical import, `914`-program map-event corpus (`direct-state`, `flag-lifecycle`, `cross-program-flag`, `flag-route-selection`, `interaction`, `item-transactions`, `combatant`, `random-battle`, `tactical-base-quote`, `scripted-transition`, `direct-control`, `dialogue`, `request`, `request-consumption`, `direct-handoff`, `predicate-results`), and bounded handler H3 matrices. | Normal-story reachability, multi-service frame/VDP timing, cross-caller persistence, player-visible presentation, and story meaning beyond bounded handler seams. |
| **Menus, services, graphics, screens & sound** | [`common-menus.md`](./presentation/common-menus.md) · [`field-menu-control.md`](./presentation/field-menu-control.md) · [`special-screens.md`](./presentation/special-screens.md) · [`technical-graphics.md`](./presentation/technical-graphics.md) · [`auxiliary-data-inventory.md`](./presentation/auxiliary-data-inventory.md) · [`sound-data-inventory.md`](./presentation/sound-data-inventory.md) | Shop/Church/Caravan/Blacksmith static surfaces & bounded H3 matrices (`69` service callers, Blacksmith v6, Church Cure/Save, Witch New/Load/Copy/Delete), Stack/Basic decoders, text Huffman (`17` banks / `4,267` lines), UI/icon/portrait/tileset/palette corpora, Z80 music (`37` songs) & `56`-command SFX streams. | UI/prompt input cadence, rendered VDP/DMA/CRAM timing, oversized DMA staging tails, audible/YM2612/PSG register exactness (priority-frozen under [ADR 0005](../decisions/0005-remake-value-driven-driver-freeze.md)). |
| **Core gameflow, interrupts & technical services** | [`gameflow-core.md`](./system/gameflow-core.md) · [`remaining-core.md`](./system/remaining-core.md) · [`technical-interrupts.md`](./system/technical-interrupts.md) · [`technical-interfaces.md`](./system/technical-interfaces.md) · [`technical-services.md`](./system/technical-services.md) | Startup/MainLoop/exploration core, `331`-stub/`60`-pointer jump map, window engine (`16` entries) & debug flows, `21` VInt/DMA/trap files, SRAM (`4,016`-byte slots), two-port input, and RNG helper/caller matrices. | Durable physical SRAM hardware failure, controller hardware latency, VInt/DMA cycle exactness (priority-frozen under ADR 0005). |
| **Opening & Map 3 → Battle 01 evidence** | [`map3-battle01-audit.md`](./chapters/grans-opening/map3-battle01-audit.md) · [`map3-messenger-acceptance.md`](./chapters/grans-opening/map3-messenger-acceptance.md) · [Opening & Battle01 owners](../README.md#opening-and-battle01-controlled-observations-and-retained-limits) | Controlled R1 admission, Map 3 locomotion/animation, messenger acceptance, static unlock/admission/turn/action/finalization/victory spine, and bounded native victory/return observations; retired original-reference replay records preserved without being active prerequisites. | Wholly natural New Game → victory continuity without controlled seams, all action/dialogue branches, and hardware `8C` parity (superseded for current milestone acceptance by [ADR 0010 `8D`](../decisions/0010-map3-battle01-product-acceptance.md#current-acceptance-amendment)). |
| **Story chapters & encounter gaps** | [`story-content-coverage.md`](./story-content-coverage.md) (including [`#encounter-omission-check`](./story-content-coverage.md#encounter-omission-check) and [`#remaining-labels-and-next-content-task`](./story-content-coverage.md#remaining-labels-and-next-content-task)) | Conditional static story spine from Grans through Zeon, epilogue, credits, and `Battle0`, including `Battle02`–`25`, `Battle14`/`15`/`28`/`44`, Dwarven Village, Claude, and late Yeel/Chaz/Lemon static accounts. | Natural chronology, exhaustive NPC/town/service combinations, all-action combat audits, and remake playability (owned separately under `remake/docs/`). |

## Reproduction

Reproduce the current tracked index counts and relationship checks directly from a clean checkout:

```powershell
uv run --locked sf2 research-index list --summary
uv run --locked sf2 research-index test
```

Check the output fields carefully:

- **`UpstreamSourcesChecked=False`, `H1ListingChecked=False`:** when `local/upstream/SF2DISASM` and
  the local H1 listing are absent, `sf2 research-index test` validates **tracked** JSON schema,
  unique IDs, fixture bindings, and document references only. Do **not** describe that run as a
  fresh pinned-source or H1-listing re-verification, and do **not** download or initialize upstream
  checkouts solely for a documentation-only edit.
- **Pinned-checkout file denominators (`387` / `1,690`):** when an existing local pinned checkout
  is present, `rg --files local/upstream/SF2DISASM/disasm/code -g '*.asm'` yields `387` files and
  the corresponding `data` query yields `1,690`.
- **Verification scope by change type** ([`AGENTS.md`](../../AGENTS.md#verification-rules) ·
  [Verification Scope](../../remake/docs/development-and-verification.md#scope) ·
  [ADR 0012](../decisions/0012-dependency-aware-partitioned-verification.md) ·
  [ADR 0019](../decisions/0019-state-and-content-driven-remake-engine.md)):
  - **Documentation-only slices:** direct document, link/anchor, provenance, private-boundary, and
    clean-head `uv run --locked sf2 verify plan --base origin/main --head HEAD` / scoped CI checks
    (plus narrow `sf2 research-index` / `sf2 design-contracts` checks when touching indexed summaries
    or indexes). Do **not** run `verify`, `verify --full`, `.NET`, Godot, or H3 suites solely for
    documentation updates.
  - **Affected research slices:** run the owning narrow H2/H3 command plus `uv run sf2 verify` (and
    verify `UpstreamSourcesChecked=True` / `H1ListingChecked=True` when changing indexed source/H1
    bindings with local inputs loaded).
  - **`uv run sf2 verify --full`:** exceptional only — reserved for research milestones, shared
    evidence-harness changes, upstream/invalidation boundaries, or explicit full-parity requests.

## Static-First Cadence

Phase 2 research runs in bounded subsystem batches ([ADR 0003](../decisions/0003-static-first-batched-runtime-research.md),
[ADR 0004 Checklist](../decisions/0004-single-terra-worker-with-root-acceptance.md#worker-acceptance-checklist),
[ADR 0014](../decisions/0014-static-first-runtime-evidence-after-map3-battle01.md),
[ADR 0016](../decisions/0016-remake-start-evidence-deferral.md)):

1. **Inventory first:** enumerate the subsystem's pinned source files, public symbols, call edges,
   tables, constants, state reads/writes, and explicit unreachable or build-conditional paths.
2. **Parse and model statically (H2):** encode deterministic structure and branch rules into
   Python-owned extractors/verifiers and fixtures. Label runtime meaning **Inferred** when static
   shape alone cannot prove it.
3. **Record deferred runtime questions:** keep only concrete ambiguity involving timing, state
   persistence, caller context, signedness/overflow, RNG, hardware behavior, or conflicting source
   comments. A deferred **Unknown** register is **not** an automatic H3 backlog.
4. **Apply the three-part H3 admission gate immediately (ADR 0014 + ADR 0016):** optional, later
   full-game, and continuous-scenario coverage default to complete static H2. New H3 runtime
   observation requires all three conditions: (a) static-unresolvable caller/runtime dependence,
   (b) material impact on an accepted contract or acceptance boundary, and (c) no reusable existing
   rail. Natural end-to-end continuity and hardware `8C` capture are not fallback triggers.
5. **Batch admitted runtime work:** when H3 is admitted, group coherent questions into one
   generated case-table matrix and one BizHawk launch, validate after exit, and preserve callback
   exception/exit/cleanup guarantees (ADR 0004 #23).
6. **Close cleanly:** promote only reproduced conclusions to **Confirmed**, keep unresolved items
   explicitly **Unknown**, and update the owning research doc, `manifests/research-index.json`, and
   design contract together.

## Current Direction

File discovery is structurally closed (`381/387` code-file symbol reach plus `6` explicitly owned
H2 exceptions; `1,690/1,690` data-ASM inventory; static story spine through `Battle0` in
[`story-content-coverage.md`](./story-content-coverage.md)), and the private continuous Map 3 →
Battle 01 milestone is already independently accepted under its amended `7C`/`8D`/`10A` boundary
([`map3-battle01-readiness.md#accepted-current-milestone`](../design/synthesis/milestones/map3-battle01-readiness.md#accepted-current-milestone)).

Choose new Phase 2 research slices by **concrete contract or remake value**, not by chasing higher
index percentages or replaying retired queues:

- **Static-first H2 by default:** target concrete unresolved original rules needed by a design
  contract or active remake work (for example, specific unverified special-mechanic branches,
  encounter/event edge rules, or remaining story-content omissions tracked in
  [`story-content-coverage.md#remaining-labels-and-next-content-task`](./story-content-coverage.md#remaining-labels-and-next-content-task)).
- **No automatic H3 or VDP/graphics queue:** do **not** treat deferred **Unknown** registers or the
  historical pre-`8D` map/icon/VDP comparison wishlist as an active emulator queue. Under
  [ADR 0005](../decisions/0005-remake-value-driven-driver-freeze.md) and
  [ADR 0010 (`8D`)](../decisions/0010-map3-battle01-product-acceptance.md#current-acceptance-amendment),
  SRAM hardware-failure, VDP/DMA/Z80 cycle, raw controller-latency, and YM2612/PSG register
  exactness stay frozen unless ADR 0005's bounded reopen criteria and ADR 0014's three-part gate are
  explicitly met.
- **Keep consumer frontiers separate:** remake implementation status, active gameplay gaps, and
  modernization choices live in [`capability-status.md`](../../remake/docs/capability-status.md#campaign-feature-trace)
  and [`docs/decisions/README.md`](../decisions/README.md). Historical per-slice closure logs remain
  in Git and each owning research document.
