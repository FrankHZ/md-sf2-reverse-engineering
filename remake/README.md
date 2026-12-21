# SF2 Remake

The remake is a playable reconstruction of the USA game's design. It serves the
[research project](../README.md#project-goals) by making rules, story transitions and their
consequences observable. Godot hosts presentation and input. The C# engine runs gameplay.
Compare results against independently established original evidence and label deliberate differences.

Prioritize missing behavior, reproducible comparisons and usable controls. Keep existing
[Original/HD choices](./docs/content/hd-rollout.md) working while art modernization is paused.
Use the original crossing for fidelity checks and identify the
[optional continuous voyage](./docs/application/continuous-voyage-design.md) when testing the adaptation.

## Current Status

One common `GameSession` runs public authored scenarios and the private campaign.
The [selected roles](./docs/application/campaign-ending-publication.md#resolved-content)
include content through the Witch farewell and Battle00 terminal. Check the
[Windows export](./docs/windows-local-candidate.md#identify-your-build) separately.
Content admits reusable immutable definitions and separate controlled starts.
Domain supplies deterministic movement, admitted actions, progression and rules; Application owns
program execution, waits, automatic turns, staged effects and return. Godot submits semantic
input and presents current state. Production has no Reference or verification dependency.

The accepted finite rule-composition scope lets a project author replace admitted action algorithms,
automatic decisions, progression/outcomes and source-story policy in C#, or author conditional typed
programs, then rebuild/start a new session. Refresh/activation/control, movement-cost tables and
field/scene logical services remain fixed source-specific algorithms. The
[architecture route](./docs/architecture.md) explains these boundaries; the
[capability owner](./docs/capability-status.md) records runnable, Unsupported and Unknown behavior.

The private continuous Map 3 through Battle 01 victory and usable-return milestone is accepted under
keyboard A, the modern deterministic clock and composed 8D/H4 semantics. The
[readiness owner](../docs/design/synthesis/milestones/map3-battle01-readiness.md#accepted-current-milestone)
records independent acceptance and unchanged historical reports. Natural original reach, hardware 8C,
full-game parity and public distribution remain outside that acceptance. The
[retained evidence route](./docs/evidence/retained-comparisons.md) preserves failed comparisons,
source/provenance and the retired reference implementation without turning them into current run plans.

For a chapter such as [Battle27](docs/application/battle27-tristan-approach.md#bounded-reproduction-and-actual-results),
use the [campaign trace](docs/capability-status.md#campaign-feature-trace) to distinguish managed
sessions, controlled Godot visits and ordinary player input. The
[remaining risks](docs/application/remaining-campaign-risk-baseline.md#risks-in-blocking-order)
include natural victories and carrying one party and save through the late campaign and restart.

The [current Godot presentation](./docs/godot/presentation.md) includes continuous exploration/Talk,
a shared 1920×1080 world at 96px per cell, story dialogue, battle movement ranges, HP/MP cards,
battle messages, return feedback and read-only Party Status. These accepted presentation changes retain
their own observation limits; broader #438 UI/UX and final human/aesthetic acceptance remain separate.

## Start Here

| Work | Read |
| --- | --- |
| **Quickstart (packaged play, public scenarios, private campaign)** | [Quickstart Guide](./docs/quickstart.md) · [中文上手指南](./docs/quickstart.zh-CN.md) |
| **Controls, menus, services, settings & Save/Load** | [Player Guide](./docs/player-guide.md) · [中文操作手册](./docs/player-guide.zh-CN.md) |
| **Local Windows candidate packaging & play** | [Private Local Windows Candidate](./docs/windows-local-candidate.md) |
| **Content vs. code, save safety & Debug concepts (L2)** | [Modern Engine, Content Collaboration, and Debug Support](../docs/design/synthesis/themes/engine-content-and-debug.md) · [中文入口](../docs/design/zh-CN/synthesis/themes/engine-content-and-debug.md) |
| Architecture and state ownership | [Architecture](./docs/architecture.md), [ADR 0019](../docs/decisions/0019-state-and-content-driven-remake-engine.md), and the consumed behavior contract |
| Rule authoring and algorithms | [Domain gameplay rules](./docs/domain/gameplay-rules.md) |
| Session, exploration and story execution | [Application session and programs](./docs/application/session-and-programs.md) |
| Current capability or controlled reference | [Capability status](./docs/capability-status.md), then the named behavior/evidence owner |
| Content and profile admission | [Runtime profiles and trust](docs/content/profiles-and-trust.md) |
| Build, unit tests, reference or adapter observation | [Development and verification](./docs/development-and-verification.md) |
| Godot input and rendering | [Host/presentation](./docs/godot/presentation.md), [audio](./docs/godot/audio.md), [battle scenes](./docs/godot/battle-scenes.md) |
| Playable UI and opening review | [Pre-voyage scenes and controls](docs/godot/ui-scene-review.md#scenes-in-the-playable-demo), [Opening UI assessment](./docs/evidence/opening-ui-gaps.md) |
| Local asset preparation | [Content presentation assets](./docs/content/presentation-assets.md) |
| Historical comparisons and remaining Unknowns | [Retained evidence](./docs/evidence/retained-comparisons.md); current test policy is in the verification guide |

## Run Locally

Follow [Quickstart Guide](./docs/quickstart.md) ([中文上手指南](./docs/quickstart.zh-CN.md)) for
the full three-track setup (packaged Windows play, private-free public authored scenarios, and
full private campaign play/packaging), including setting tool paths without
`local/private-inputs.ps1`, building the **Debug** adapter from `remake/`, and running the
first-use headless Godot resource import on a fresh checkout. From the repository root after
configuring your shell and building Debug
([locked environment setup](./docs/development-and-verification.md#locked-net-workflow)):

```powershell
# Public authored scenario (no private inputs or local/private-inputs.ps1 required):
& $env:GODOT_BIN --path remake/game -- --authored-package (Resolve-Path -LiteralPath 'remake/content/authored/harbor-arrival.json').Path

# Ordinary private campaign play (after dot-sourcing local/private-inputs.ps1,
# selecting a manual save profile, and loading the 4-role media selection):
& $env:GODOT_BIN --path remake/game
```

- **Controls, menus, settings, and Save/Load limits:** see [Player Guide](./docs/player-guide.md)
  ([中文操作手册](./docs/player-guide.zh-CN.md)) and in-game **Settings → Controls → Help**.
- **Explicit Debug launches and local wire v2 port:** see
  [Local Game Debug Port](./docs/verification/debug-port.md) (`remake/tools/debug_dev.py` defaults
  to an isolated disposable `--run-dir`, hidden Windows desktop, and silent audio; pass
  `--foreground` and `--audio` for human review).
- **Direct file/save flags (`--load-save`, `--save-output`, `--input-settings`):** see
  [Battle Save and Continue](./docs/application/battle-save-and-continue.md#manual-save-history-and-developer-files)
  and [Quickstart Guide](./docs/quickstart.md).
- For build/test selection continue to [Build and Test](#build-and-test); documentation-only edits
  do not require a game launch.

## Runtime Profiles

| Profile | Current input boundary | Claim |
| --- | --- | --- |
| `public-authored` | explicit `--authored-package <path>`; validated configurable authored scenario | connected semantic battle/exploration subset; no private inputs, original fidelity, or export claim |
| `private-local-new-game` | ordinary title → New Game or Continue with admitted private content, no checkpoint | fresh opening party/progress, confirmed initial save, custom protagonist name and compatible saves at [supported points](docs/application/battle-save-and-continue.md). See the [campaign trace](./docs/capability-status.md#campaign-feature-trace) for observed restores. |
| `private-local-controlled-start` | explicit battle/exploration/campaign start plus selected private inputs | controlled diagnostic starts for named scenes and encounters; initial party/accounting/seeds remain explicit controlled inputs, not natural-route evidence |

Profile selection is explicit and content remains validated. Private startup cannot silently fall back
while reporting private success. Authored battles, the standalone initialized private entry and the
connected private world use the common runtime. The legacy `public-synthetic` and `private-local`
profiles were retired with the reference host at M5.

## Local Presentation Asset Preflight

The separate local product-art repository and its manifest/runtime payloads remain private inputs.
Use the existing `sf2tool.remake_assets` checkout/export command only when the owning asset change or
launch needs it. [Presentation and assets](docs/content/presentation-assets.md#local-product-asset-pack)
owns the admitted pack, current identities, candidate derivation, mounting and distribution boundary.
Reuse accepted inputs and the selected Godot installation; a new topic or verification check does not
require another checkout, extraction, SDK, project copy, or asset export.

## Build and Test

Reuse the owning worktree and its configured Python/NuGet caches. Before any .NET command, select the
existing absolute `DOTNET_BIN` and shared `DOTNET_CLI_HOME`, and force
`DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`. The
[locked workflow](./docs/development-and-verification.md#locked-net-workflow) owns exact launch setup.

Add small unit tests of actual engine behavior. Reference comparisons, probes, fixture drivers,
planners, gates, reports and helpers are verification; do not add tests of those tools. Old tests may
migrate or retire by behavior, without count parity, one replacement per deletion, or a green old
aggregate. Needed adapter checks observe the actual running Godot state/input; screenshots are prohibited.

From the repository root, `uv run sf2 verify engine` runs locked restore/build/unit tests of the
dedicated engine project. `uv run sf2 verify adapter` compiles the actual adapter. The
[verification guide](./docs/development-and-verification.md#github-public) owns current CI scopes and
main-gate's required-check configuration boundary.
Documentation-only work uses direct document checks.

## Repository Layout

```text
remake/
  Sf2.Remake.sln                 production projects and Engine.Tests
  src/Sf2.Remake.Domain/         deterministic rules and state transitions
  src/Sf2.Remake.Application/    GameSession, control flow, content ports and observations
  src/Sf2.Remake.Content/        validated input readers and definition construction
  game/                         Godot project, composition, input and presentation
  tests/Sf2.Remake.Engine.Tests/ actual new-engine behavior unit tests
  tests/Shared/                 private-input test selection attribute
  reference/inputs/             external controlled comparison inputs
  docs/                         current implementation, direction, capability and usage owners
  global.json                   pinned SDK
  toolchain.json                pinned official Godot artifacts
```

## Boundaries

- `GameSession` owns logical gameplay mutation. Domain and Application remain independent of Godot,
  machine paths and byte decoding; Content validates external inputs before constructing definitions.
- Gameplay legality follows live state, data and supported rules. Reference case IDs, receipt counts
  and one walkthrough's rounds or character sequence belong to comparison code, not engine predicates.
- Preserve real source-specific rules and explicit unsupported capabilities. Generalization does not
  mean removing provenance, numeric domains, atomicity or meaningful failure reasons.
- Godot submits semantic input and projects state. Reference verification consumes the engine through
  its ordinary API; it cannot become a production dependency or evidence for original-game claims.
- Private payloads, derived content and runtime outputs remain ignored. Public success grants no
  right to distribute original assets.

## Architecture Decisions

The [architecture guide](./docs/architecture.md) routes ADR 0008's engine choice, ADR 0011's state and
assembly boundaries, ADR 0017's lightweight internals, and ADR 0019's adopted migration direction.
Historical slices and review chronology remain in Git and their evidence owners.
