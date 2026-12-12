# Remake Implementation Architecture

The remake is a deterministic modular monolith hosted by Godot. Validated content, live state and
implemented rules determine behavior, while external comparisons consume the same public entry.
For a designer- and collaborator-facing guide to content-vs-code boundaries, save compatibility,
and Debug starting points, start with
[Modern Engine, Content Collaboration, and Debug Support](../../docs/design/synthesis/themes/engine-content-and-debug.md)
(and [Local game debug port](verification/debug-port.md) for the wire v2 protocol and launcher).

The common session runs both public authored packages and the connected private campaign; current
playable chapter coverage, settled-scene restoration, location-owned return points, and remaining
gaps belong to the [capability status](capability-status.md#campaign-feature-trace),
[remaining campaign baseline](application/remaining-campaign-risk-baseline.md), and the
[location](content/campaign-locations.md) and [character](content/campaign-characters.md) indexes
(see [Pacalon first visit](application/pacalon-first-visit.md) and
[Polca first raft](application/polca-first-raft.md) for chapter-level handoffs). Historical
engine-boundary and save-compatibility audits live in the
[Battle08–13 and raft audit](evidence/polca-raft-engine-save-audit.md) and the
[earlier engine and script audit](evidence/engine-script-boundary-review.md#post-campaign-boundary-assessment).

The adopted boundaries are [ADR 0011](../../docs/decisions/0011-phase4-remake-runtime-architecture.md),
[ADR 0017](../../docs/decisions/0017-heavy-boundaries-light-internals.md) and
[ADR 0019](../../docs/decisions/0019-state-and-content-driven-remake-engine.md).
The [capability owner](capability-status.md) distinguishes runnable behavior, Unsupported and Unknown.
The [accepted private milestone](../../docs/design/synthesis/milestones/map3-battle01-readiness.md#accepted-current-milestone)
does not establish full-game coverage, natural original reach, hardware parity or distribution rights.

## Purpose

Use the owner that matches the responsibility being changed:

| Responsibility | Current owner |
| --- | --- |
| Domain rules, selected algorithms, deterministic state transitions and author workflow | [Gameplay rules](domain/gameplay-rules.md) |
| Proposed special-mechanic gaps, finite extensions and staged implementation recommendation | [Special mechanics design](domain/special-mechanics-design.md) |
| Application session authority, program execution, waits, map and outcome continuation | [Session and programs](application/session-and-programs.md) |
| Opening New Game, shared field savepoints, recovery and feature closure | [Opening session lifecycle](application/opening-session-lifecycle.md) |
| Battle Save/Continue eligibility, continuation values, versioned admission and ordinary host recovery | [Battle Save and Continue](application/battle-save-and-continue.md) |
| Proposed game localization, semantic display operands and language/save separation | [Game localization design](application/localization-design.md) |
| Content profiles, admission, explicit starts and private provenance | [Profiles and trust](content/profiles-and-trust.md) |
| Local source/master/runtime assets and offline preparation | [Presentation assets](content/presentation-assets.md) |
| Godot entry, semantic input, field projection and UI boundaries | [Presentation](godot/presentation.md) |
| Modern camera composition, selected scene coverage and implementation order | [Camera composition review](application/camera-composition-review.md) |
| Godot UI phase, input, local navigation, read queries and responsibility changes | [UI architecture](godot/ui-architecture.md) |
| Audio cue delivery and source limits | [Audio](godot/audio.md) |
| Battle scene, movement and death presentation | [Battle scenes](godot/battle-scenes.md) |
| Player action, implementation, chapter coverage and remaining gaps | [Campaign features and optional field interactions](capability-status.md#campaign-feature-trace) · [Battle decisions and return](godot/battle-interaction-baseline.md) |
| Environment, checks and observation selection | [Development and verification](development-and-verification.md) |
| Structural review, concrete defects and bounded engineering follow-ups | [Structure and quality review](evidence/structure-and-quality-review.md) |
| Runtime, SF2 rule and story-content boundaries; focused correction proposals | [Engine and script boundary review](evidence/engine-script-boundary-review.md) |
| Accepted compositions, failed comparisons and retired implementation records | [Retained evidence](evidence/retained-comparisons.md) |

## State and Content Direction

Definitions contain reusable immutable actors, deployments, terrain, actions and programs. Separate
start inputs supply controlled vitals, flags, positions and independent RNG seeds. Content admits
them once. A selected immutable rule composition is bound before session creation and remains fixed
for that session. The [finite replacement scope](domain/gameplay-rules.md#scope-and-fixed-services)
supports ordinary C# algorithm changes and external typed programs, with explicit fixed services.

Gameplay legality never depends on a comparison ID, receipt count, named round or one walkthrough's
character sequence. A genuine source guard or unsupported capability remains explicit. Private
source identities are Content trust checks, not universal authored gameplay predicates.

## Modernizing campaign content

For original behavior, the research owner establishes the source contract and the remake compares its execution
at the relevant boundary. For a modernized location or sequence, Content binds the authored replacement at the
ordinary campaign entry. Its map, actors and program own the route, camera targets, dialogue timing and story
effects. Verify the intended player experience, meaningful choices, durable outcomes and compatible
save/continuation boundaries.

Extend a shared mechanism when a concrete requirement exceeds the existing vocabulary. Application owns the
instruction and its state or wait semantics. The adapter projects that state and delivers any presentation
completion. Verify the new ability independently of the chapter's program names, then exercise it through the
authored content. The [continuous voyage](application/continuous-voyage-design.md) illustrates this decision.

**Proposed:** [Choosing campaign scripts with Mods](content/modding-design.md) describes an original-route
default and an optional continuous voyage. Current campaign admission still uses the selected package.

## Production Assemblies

| Assembly | Responsibility | Dependencies |
| --- | --- | --- |
| `Sf2.Remake.Domain` | Immutable numerical/state primitives, battle rules, layout, traversal and entity motion | .NET base libraries |
| `Sf2.Remake.Application` | `GameSession`, command admission, selected rules, program/battle continuation, content ports and observations | Domain |
| `Sf2.Remake.Content` | External byte/path/provenance admission and immutable definition/start construction | Application and Domain |
| `Sf2.Remake.Godot` | Ordinary startup, semantic input and disposable node/audio/texture projections | Application, Content, Domain and Godot |

Production has no Reference, test or verification-tool dependency. `GameRoot` joins source and rule
composition; its views submit commands and actual completion. Focused dispatchers/runners compute
transitions behind the facade. No second gameplay state authority lives in a presenter or reader.

## State and Command Flow

```text
device input -> Godot semantic input -> GameSession command admission
             -> selected deterministic rule / program continuation
             -> authoritative snapshot + ordered observations
             -> disposable Godot presentation -> actual matching completion
```

`GameSession` alone publishes its current snapshot. The explicit active-state union distinguishes
battle and exploration, with shared story continuation. Stale session/revision/actor commands reject
before rule invocation. Preparation failure publishes no speculative movement/resources/RNG; a later
scene/program failure retains earlier accepted commits and the live token/cursor/queue.
See [session authority](application/session-and-programs.md#session-authority) and
[rule transaction boundaries](domain/gameplay-rules.md#implementable-api-and-transaction-boundary).

## Review Constraints

Keep public protocols for actual trust, authoritative mutation, independently versioned ports or
stable observations. Internal helpers use direct calls unless another boundary is justified.
Content readers preserve validation ordering and fail-closed profiles. Avoid alternate parsers,
caller-selected trust roots, silent fallback and a second mutable state owner.

Use small tests of actual engine behavior and meaningful changed states/content. Comparisons, probes,
planners and reports are already verification; use them directly. Counts, private spelling and a
green retired aggregate are not acceptance targets. Current setup and checks belong to the
[verification scope](development-and-verification.md#scope).

## Review Questions

- Does authoritative state still have exactly one publisher?
- Does valid changed content/history work without case-ID or receipt edits?
- Do query, confirmation and actual delivery retain their distinct authority?
- Are deterministic RNG, staged publication, failure attribution and private trust preserved?
- Can the view be reconstructed from current observations without choosing gameplay policy?
- Are Unsupported, original-game Unknowns and fixed-service exclusions visible?

Historical audit findings and migration plans are available through the [evidence route](evidence/retained-comparisons.md#historical-implementation-and-audits).
They do not impose a new repair queue or test-retention quota.
