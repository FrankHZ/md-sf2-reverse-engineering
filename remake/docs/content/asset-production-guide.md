# Asset Production, Specifications, and Maintenance Guide

> - **Player & designer L2 experience overview:** [Art, Audio, and Original/HD Experience](../../../docs/design/synthesis/themes/art-and-audio.md) · [中文版](../../../docs/design/zh-CN/synthesis/themes/art-and-audio.md)
> - **Current runtime selection & per-resource lookup:** [selection.json](metadata/selection.json) · [current-media.tsv](metadata/current-media.tsv)
> - **Unique specialist owners:** [Asset Inventory](asset-inventory.md) · [Asset Pipeline Workflow](asset-pipeline-workflow.md) · [Presentation Assets](presentation-assets.md) · [HD Rollout](hd-rollout.md) · [Music Command Inventory](music-command-inventory.md) · [Audio Delivery](../godot/audio.md) · [Battle Scenes](../godot/battle-scenes.md) · [Spell Presentation](../godot/spell-presentation.md) · [Local Private Inputs](../../../docs/operations/local-private-inputs.md#single-volume-local-layout)

This guide is the task-oriented entry point for asset maintainers: **find what is selected -> judge edit scope -> check family specifications and coverage -> run a supported producer into scratch -> validate and request publication**.

> **Evidence and rights boundary:** Keep five states strictly separate—**Prepared** (in `media/retail-preparation/v1` or `sources/product-assets`), **Bound/Selected** (in `selection.json` / `current-media.tsv`), **Consumer-supported** (C# reader/presenter), **Native-observed** (controlled runtime check), and **Human-accepted** (visual/listening approval, still **Unknown** unless explicitly recorded). Source-derived Original and HD media are **private** with no public redistribution right; never commit local absolute paths, ROMs, extracted/derived image or audio payloads, real saves, or keys. Public project-authored assets ([battle gauges](../../game/assets/ui/battle-status/README.md)) and licensed fonts follow their own [distribution terms](presentation-assets.md#product-design-and-distribution-limit).

---

## 1. Check What Is Currently Selected

Accepted `main` selects **four independent runtime roles** in [selection.json](metadata/selection.json), resolved through the single shared `media` NTFS junction (`SF2_SHARED_INPUT_ROOT/media` -> canonical `private-media/`):

| Runtime role | Reader / primary consumers |
| --- | --- |
| `gameplay` | `PrivateExplorationReader`, `PrivateVoyageSceneContent`, `BattleSceneContentReader` |
| `opening` | `OpeningSequenceReader` (4-scene pre-title startup and `--opening-act <1–4>`) |
| `entry` | `EntryPresentationReader` (Title + Witch 6-layer backdrop and entry cues `28` / `10`) |
| `display-catalog` | Localized campaign display names (`en` / `zh-CN` overlay, independent of world/scene media) |

- **Resolve the four roles for a shell session (read-only):** load `. ./local/private-inputs.ps1` and run `uv run --locked python -m sf2tool.remake_media_selection` (accepts `--selection <path>` and `--shared-root <path>`). Selection changes govern current four-role consumers (`remake_media_metadata`, current Debug launch setup, and new Windows exports); already-exported installations, running sessions, and explicitly pinned launchers keep their own content ([Continuous Voyage](../application/continuous-voyage-design.md#selected-publication)).
- **Look up an exact resource key without private media.** Search by `category`, `semantic_id`, `variant`, `consumer`, `role_resource`, or `recipe`. For `gameplay/world.json#world.presentation`, substitute the `gameplay` directory from the same revision's `selection.json` and keep the `#world.presentation` member. Resolve each side of a ` + ` group separately. A bare role such as `gameplay` points to the role root for grouped battle rasters. A `missing` row still identifies its expected index or role. A `prepared-only` row uses `unbound` and `-`. [Current media table](metadata/current-media.tsv)

The table supports maintainer lookup and public CI validation. Debug and Windows delivery read the four role roots directly from `selection.json`. `remake_media_pilot` uses the same inventory with a legacy serializer to compare and resume sealed, isolated publication trials.

---

## 2. Judge Edit Scope: Current Capability vs. Planned Workflow

[Asset Pipeline Workflow](asset-pipeline-workflow.md) owns immutability, same-volume hard-link reuse, and publication/rollback rules. Before editing any asset, distinguish **what is accepted and automated today** from **what still uses specialist producers or custodian-run publication**:

| Layer / concept | What it is | Current status on accepted `main` |
| --- | --- | --- |
| **Source & masters** | `sources/{product-assets,graphics,audio}` (real independent Git roots), `private-media/{source,masters}/<family>/`, and reusable `media/retail-preparation/v1` | **Active.** Edit versioned masters in their owning private Git repo, never in both copies; keep accepted inputs read-only. |
| **Runtime roles** | Four immutable directories under canonical `private-media/{gameplay,opening,entry,display-catalog}/<version>/` | **Active.** Exposed to worktrees through the single shared `media` junction. Never edit an accepted role directory in place. |
| **Specialist family producers** | Maintained Python/PowerShell modules (`sf2tool.remake_*`, `tools/Prepare-PrivateAssets.ps1`) | **Active per family.** Generate into a fresh checkout-local `local/` destination. **No universal one-click editor/publisher exists** for arbitrary terrain, sprites, or battle effects. |
| **Incremental pilot (`remake_media_pilot`)** | Checkout-local atomic cache/hard-link trial (`local/media-pilot`) | **Bounded pilot only.** Covers **only** Witch `numeral.png` HD derivation and Witch command `10` / timer `C1` loop-point binding inside disposable scratch—**not** a general campaign asset publisher. |
| **Selection & metadata** | Tracked `selection.json` + generated `current-media.tsv` | **Active.** Custodian stages fresh immutable role version(s), verifies via `remake_media_metadata` and Content readers, and includes any table changes in the selection commit. |
| **Windows delivery package** | Self-contained copy assembled by `sf2tool.remake_windows_package` | **Active on demand** ([Windows local candidate](../windows-local-candidate.md)). Regular file copies only (no junction dependency in the delivered build). |

**Generation unit vs. complete binding vs. container rewrite:** Always budget all three separately before running a producer ([cost rules](asset-pipeline-workflow.md#what-an-asset-edit-should-cost)). Unchanged validated assets should be **reused**, not re-derived: for example, `remake_media_pilot.py` regenerates only the changed Witch `numeral.png` HD unit and reuses the other unchanged entry image files during assembly. Separate that generation unit from (a) any family-specific **complete compatible group** required by a reader or presenter (such as `.normal`/`.selected` icon pairs, 3-direction sprite strips, complete battle-scene frame groups, or all six entry HD layers for `EntryPresentationAssets.Select` to choose HD), and (b) the **enclosing container rewrite** (`world.json` <= `128 MiB`, per-map `hdTerrainFile` <= `8 MiB`, `entry.json` <= `64 MiB`, `opening/world.json` <= `16 MiB`, or up to `26` battle scene files).

---

## 3. Per-Family Specifications Quick Reference

> **No single global dimension or density rule:** `1920×1080` (minimum `1600×900` at 5/6 scale, `WorldViewportLayout.PixelScale = 4`) is the display composition baseline ([Display Composition Contract](../godot/display-composition-contract.md)), **not** a uniform file size across all families. Pixel dimensions supply texture density and never implicitly alter logical grid, crop, anchor, or hit coordinates ([HD family rules](hd-rollout.md#family-rules-and-content-boundary)).

All format, size, and validation bounds below are read directly from the maintained C# Content readers and producers (static code audit; not a new runtime run):

| Family | Source / Original spec | Logical footprint & anchors | HD variant policy & bounds | Authoritative reader & owner |
| --- | --- | --- | --- | --- |
| **Terrain & animated water** | Map atlas `128*scale × 320*scale` (`scale` 1–4); `<= 1,024` blocks/map, 9 tile words/block (`24×24` source px); sparse tile-animation phases | `24×24` logical block; priority/flip flags, blank zero, opaque black, working layout copies & roofs | Optional `96×96` (`4×`) PNGs in `hdBlocks` + 9-neighbor `hdBlockContexts` (inline or `hdTerrainFile` JSON `<= 8 MiB` per map; max depth 16; no mixed inline + file) | [ExplorationAssetReader.cs](../../src/Sf2.Remake.Content/Scenarios/ExplorationAssetReader.cs) · [HdTerrainBankReader.cs](../../src/Sf2.Remake.Content/Scenarios/HdTerrainBankReader.cs) · [HD Rollout](hd-rollout.md#family-rules-and-content-boundary) |
| **Map actors (walking & special)** | Standard IDs `0–239`: 3 direction strips of `48×24` (2 phases/strip; lateral mirrored). Large IDs `252, 254, 255`: `96×48`. Alternate named `graphics` follow same `2*size × size` rule | `24×24` (or `48×48`) logical tile cell; foot offset, facing, phase, shadow/visibility flags unchanged | Optional `hdDirections` / `hdGraphics` at exact `4×` (`192×96` standard, `384×192` large); `hdGraphics` keys must match base `graphics` | [ExplorationAssetReader.cs](../../src/Sf2.Remake.Content/Scenarios/ExplorationAssetReader.cs) · [HD Rollout](hd-rollout.md#coverage-from-the-selected-package) |
| **Portraits** | IDs `0–55`: `64×64` PNG atlas plus paired `eyes` and `mouth` tile-replacement coordinates | `64×64` source crop/mirror/blink/mouth coordinates preserved in panel | Optional `hdRaster` at exact `256×256` (`4×`); tile-local eye/mouth/mirror transforms stay aligned | [ExplorationAssetReader.cs](../../src/Sf2.Remake.Content/Scenarios/ExplorationAssetReader.cs) · [Technical Graphics](../../../docs/research/presentation/technical-graphics.md) |
| **Battle backdrops, ground, bodies & weapons** | Varied native transparent frames (bodies include `192×192` and `256×192` drawn at half scale; 4-frame weapon banks with signed `[-128, 127]` `x`/`y` offsets; 30 ground & 30 backdrop variants) | Encounter scene coordinates, horizon/ground footprint, weapon layering & mirroring preserved | Optional `hdRasters` validated at exact **`2×` or `4×`** of each original key's width/height, selected in complete atomic frame groups | [BattleSceneContentReader.cs](../../src/Sf2.Remake.Content/Scenarios/BattleSceneContentReader.cs) · [Battle Scenes](../godot/battle-scenes.md) |
| **Battle spells, invocations & field death** | Family-specific source frame sizes (e.g. `BLAZE 1` `16×32`, `BLAST` `8×8..24×16`, Kraken head `96×96`, field-death exit `48×24`) and indexed palette/composition controls | Effect timeline, hit/reaction order, Reduced Flash, and screen-relative anchors preserved | Optional `2×` or `4×` `hdRasters` in complete frame groups; absent HD member falls back whole-group to Original | [BattleSceneContentReader.cs](../../src/Sf2.Remake.Content/Scenarios/BattleSceneContentReader.cs) · [Spell Presentation](../godot/spell-presentation.md) |
| **UI icons, command menus & public HUD** | Identity icons (`identity-icon.{item\|spell\|other}.<id>.{normal\|selected}`): `16×24` required pairs. Field/Item/Shop/Church/Battlefield 4-action menus: `24×24` `.normal`/`.selected` pairs. Battle cursor: `32×32` | Fixed menu/slot geometry and selection focus rules; code-drawn panels & licensed fonts separate | Optional `4×` HD variants (`64×96` identity icons, `96×96` menu icons) validated per key against Original; public authored gauges & fonts have separate provenance | [IdentityIconReader.cs](../../src/Sf2.Remake.Content/Scenarios/IdentityIconReader.cs) · [ExplorationAssetReader.cs](../../src/Sf2.Remake.Content/Scenarios/ExplorationAssetReader.cs) · [Battle Gauges](../../game/assets/ui/battle-status/README.md) |
| **Opening & Title/Witch entry** | Opening: `opening.json` (`<= 4 KiB`), `opening/world.json` (`<= 16 MiB`), Map42/Map65 + indexed terrain plane & effects `183`/`187`. Entry: `entry.json` (`<= 64 MiB`), fixed 6 layers (`title`, `numeral`, `witch-arrival`, `witch`, `witch-blink`, `witch-mouth`) at `256×224` (`<= 256 KiB` PNG each) | Opening: logical scene planes & 16-word palette slots. Entry: `256×224` logical box, numeral offset, blink/mouth cadence | Opening: Map65 `scenePalette.hdBanks` (`96×96` blocks) + `192×96` effect strips (falls back to indexed Original per absent bank). Entry: Content admission (`EntryPresentationReader`) accepts an optional/partial `hdResources` map of `1024×896` (`4×`) PNGs (`<= 4 MiB` each); presenter selection (`EntryPresentationAssets.Select`) chooses HD only when all 6 HD layers are loaded and otherwise falls back whole-bank to Original | [OpeningSequenceReader.cs](../../src/Sf2.Remake.Content/Scenarios/OpeningSequenceReader.cs) · [EntryPresentationReader.cs](../../src/Sf2.Remake.Content/Scenarios/EntryPresentationReader.cs) · [EntryPresentationAssets.cs](../../game/src/Entry/EntryPresentationAssets.cs) |
| **BGM & SFX audio** | Canonical 44-byte RIFF/WAVE PCM16 (`audio-<cmd:x2>-<timer:x2>/command-<cmd:x2>-timer-<timer:x2>.wav`) or inline base64 `pcm16`; `1–2` ch, `8000–192000` Hz, `<= 32 Mi` frames; exact SHA-256 over PCM bytes | Command `1–64` music (unique per command), `65–120` SFX (keyed by `(command, timerB)`). Optional paired `loopBegin < loopEnd`; `modernEndStep` for non-looping music only; `defaultForCommand` for non-looping SFX only | **Mode-independent** (unaffected by Original/HD graphics setting); Entry requires `MUSIC_TITLE` (cmd `28`) + looping `MUSIC_WITCH` (cmd `10`) | [ExplorationAssetReader.cs](../../src/Sf2.Remake.Content/Scenarios/ExplorationAssetReader.cs) · [PrivateAudioWave.cs](../../src/Sf2.Remake.Content/Scenarios/PrivateAudioWave.cs) · [Audio Delivery](../godot/audio.md) |

---

## 4. Current Family Coverage and Fallback Overview

This table summarizes coverage under the current four-role [selection.json](metadata/selection.json) (without duplicating [current-media.tsv](metadata/current-media.tsv)). Existence of one bound HD image never implies a complete family, and binding never implies natural reach or human visual/listening acceptance:

| Family | Current selection overview | Actual gaps, fallback & unobserved boundaries | Authoritative lookup & owner |
| --- | --- | --- | --- |
| **Terrain & animated water** | `gameplay` (`voyage-v2`) mounts `map-terrain` across admitted campaign maps (pre-voyage L1 HD banks + Original-only later maps; authored `voyage-sea` borrows `map-66`/`map-73` donor banks by reference with no new raster payload) and 8 `terrain-animation` water/shoreline banks (`original+hd`) | Maps without an HD bank fall back cleanly to Original atlas rendering; later Parmecia/post-voyage maps outside pre-voyage HD rollout remain Original-only; human visual acceptance remains **Unknown** | `current-media.tsv` (`map-terrain`, `terrain-animation`) · [HD Rollout](hd-rollout.md#coverage-from-the-selected-package) · [Continuous Voyage](../application/continuous-voyage-design.md) |
| **Map actors & sprite variants** | `gameplay` mounts `sprite` and `sprite-variant` (mostly `original+hd`, with a small subset of Original-only sprites) | Absent `hdDirections` falls back per sprite to Original; special-sprite dispatch outside admitted callers remains **Unsupported**/**Unknown** | `current-media.tsv` (`sprite`, `sprite-variant`) · [Asset Inventory](asset-inventory.md#resource-families-and-owners) |
| **Portraits** | `gameplay` mounts admitted campaign `portrait` rows (`original+hd`) | Unmounted retail portraits stay prepared-only in `media/retail-preparation/v1`; human visual/typography approval remains **Unknown** | `current-media.tsv` (`portrait`) · [HD Rollout](hd-rollout.md#coverage-from-the-selected-package) |
| **Battle backdrops, bodies & weapons** | `gameplay` indexes all `26` campaign `battle-scene` files with mixed `original+hd` and `original`-only `battle-raster` rows (fixed backdrops through Battle26, `#2268` weapon/class closure) | Later/unconverted scene rasters remain Original-only (whole-group fallback when an HD frame is absent); late holders verified by controlled custody rather than natural play | `current-media.tsv` (`battle-scene`, `battle-raster`) · [Battle Scenes](../godot/battle-scenes.md) |
| **Battle spells, invocations & effects** | Prepared playback across 26 scenes (Flame incl. `#2409` area lifetime, Freeze, Lightning, Wind, DEBUFF/BUFF/DESOUL/ABSORB, 4 summons, AQUA, Kiwi) | Consumable `Shining Ball` (`FBALL 1`) and `Blizzard` (`BREZAD 1`) keep selector `NONE` **deliberately** with original Item gesture bound (no flame/FREEZE overlay—not an asset gap); genuinely **Unavailable** spell/effect rows (`FLAME`, `SNOW`, `DEMON`, `B_ROCK`, `THUNDR`, `SHINE`, `ODDEYE`) stay outside current admission; retail hardware palette/timing parity and human visual approval remain **Unknown** | `current-media.tsv` (`battle-raster`) · [Spell Presentation](../godot/spell-presentation.md#coverage-by-family-and-rank) |
| **UI icons, menus & public HUD** | `gameplay` mounts `menu-image` (field/item/shop/church/battlefield menus and identity icons, mostly `original+hd` with Original-only rows); public authored battle gauges & bundled CJK/UI fonts are mode-independent | Missing HD menu/icon keys fall back to Original or text labels; code-drawn panels and licensed fonts have separate non-ROM provenance | `current-media.tsv` (`menu-image`) · [Presentation Assets](presentation-assets.md#fonts-theme-and-input-glyphs) · [Battle Gauges](../../game/assets/ui/battle-status/README.md) |
| **Independent opening & Title/Witch entry** | `opening` (`hd-staged-v1`) mounts Map42 (`original` palette) + Map65 (`original+hd` 9 storm banks) + `183`/`187` HD strips; `entry` (`witch-v1`) mounts all 6 Title/Witch `entry-image` layers (`original+hd`) | Absent optional Map65 storm banks fall back to indexed Original; `EntryPresentationReader` admits partial optional `hdResources` while `EntryPresentationAssets.Select` falls back whole-bank to Original unless all 6 HD layers are present; other decoded special screens have no active caller | `current-media.tsv` (`terrain-palette`, `entry-image`) · [HD Rollout](hd-rollout.md#opening-terrain-and-palette-banks-2324) |
| **BGM & SFX** | `music`: `24` bound `mode-independent` commands across `gameplay`/`entry` plus `15` `prepared-only` retail commands; `sfx`: `108` bound `(command, timerB)` `mode-independent` rows | Silent slots (`0`, `29–32`, `42–64`) have no clips; `SFX_BOOST` (`109`) is an **authored modern** 240 ms encounter cue (original waveform **Unknown**); 15 retail music tracks remain unbound (`prepared-only`); human listening acceptance and arbitrary SFX timer coverage remain **Unknown** | `current-media.tsv` (`music`, `sfx`) · [Music Command Inventory](music-command-inventory.md) · [Audio Delivery](../godot/audio.md) |

---

## 5. Audio Routing, Waits, and Mute Semantics

Audio maintenance must separate **source command/playback semantics** from **modern Godot mixer routing** ([SessionAudio.cs](../../game/src/Audio/SessionAudio.cs), [SessionAudioBuses.cs](../../game/src/Audio/SessionAudioBuses.cs), [Audio Delivery](../godot/audio.md#volume-preferences)):

| Settings row | Godot bus | Routed cues |
| --- | --- | --- |
| **Music** | `Music` | Title (`28`), opening (`9`), Witch (`10`), field & battle BGM, **and finite musical cues** (`MUSIC_JOIN` `19`, `MUSIC_SAD_JOIN` `20`, `MUSIC_PROMOTION` `25`, `MUSIC_ITEM` `27`, etc.)—script or battle origin does **not** move a music command off `Music`. |
| **System & exploration effects** | `SystemEffects` | Menu confirm/back in either mode, dialogue syllables, scripted field SFX, interactions, doors, and warps. |
| **Battle effects** | `BattleEffects` | Battle movement, attacks/hits, spells, level-up (`cmd 102`), battlefield deaths, and authored retreat tone. Shared SFX commands follow their caller. |

- **Finite music != background loop:** Non-looping cues with `modernEndStep` (e.g. `MUSIC_JOIN`, `MUSIC_SAD_JOIN`) participate in `MusicWait` story progression and `PreviousMusic` stack restoration ([Modern Finite Music](../application/session-and-programs.md#modern-finite-music)). Changing a track's loop bounds or length can break `EntryPresentationReader` (which requires looping `MUSIC_WITCH`) or finite-wait consumers.
- **Mute != skipped delivery:** Setting a bus to `0%` calls `AudioServer.SetBusMute(bus, true)` without stopping, seeking, or auto-completing players. A muted finite cue still plays silently and emits its real `Finished` completion for story continuation (`godot/audio.md#volume-preferences`).
- **Provenance accuracy:** Do not describe all bound BGM/SFX as complete original recordings. Keep **silent slots** (`0`, `29–32`, `42–64`), **modern authored cues** (`SFX_BOOST` `109`), **placeholders** (historical PGNT `cmd 12`, superseded in pre-voyage/Kiwi by original C4 PCM), **`prepared-only` retail clips** (e.g. `cmd 3, 7, 11, 14, 15, 17, 18, 21–24, 26, 36, 40, 41`), **bound/native-observed cues**, and **human listening approval** (**Unknown**) explicitly distinct ([Music Command Inventory](music-command-inventory.md)).

---

## 6. Supported Daily Workflows (Verified Current CLIs)

Always run commands from the **owning worktree root**, load `. ./local/private-inputs.ps1` in the **same shell**, treat accepted inputs under `media/` and `sources/` as **read-only**, and write candidates only to a **fresh directory under checkout-local `local/`**.

### Workflow A — Image / Variant Group Edit (Opening HD Banks or Battle-Scene Rasters)

1. **Derive the Map65 storm palette banks and effects `183`/`187` HD strips into scratch** (`src/sf2tool/remake_opening_hd.py` — consumes the canonical indexed opening input `media/opening/indexed-v1`, requires Pillow `11.3.0` and read-only `$env:SF2_GRAPHICS_ROOT`):

```powershell
. ./local/private-inputs.ps1
$base = Join-Path $env:SF2_SHARED_INPUT_ROOT 'media/opening/indexed-v1'
$out  = Join-Path $PWD 'local/candidates/opening-hd-test/opening'
uv run --locked --with pillow==11.3.0 python -m sf2tool.remake_opening_hd `
    --base $base --output $out --graphics $env:SF2_GRAPHICS_ROOT
```

- Pass `--pilot` to run a small 3-block sample (`pilot.json`) before generating all 9 alternate storm banks and complete `183`/`187` direction strips.
- **What it does / does not do:** Writes an independent candidate `opening/` subtree (`opening.json`, `world.json`, `hd-preparation.json`, and copied relative opening inputs, matching the `<role-root>/opening/opening.json` layout expected by `sf2tool.remake_media_selection`); it does **not** edit `media/opening/indexed-v1`, `media/opening/hd-v1`, `selection.json`, or `current-media.tsv`.
- **Battle-scene PNG replacement / derivation alternative (`src/sf2tool/remake_hd_battle_rasters.py`):** Requires Pillow `11.3.0` and a closed `--base` package containing `world.json`, `main-scenes.json`, `entry/entry.json`, and `opening-inputs` (such as `media/gameplay/atlas-v1` or `media/retail-preparation/v1/issue1966-original`; note `remake_hd_entry` likewise requires a closed base without existing `hdResources`, not standalone `media/entry/witch-v1`):

```powershell
. ./local/private-inputs.ps1
$base = Join-Path $env:SF2_SHARED_INPUT_ROOT 'media/gameplay/atlas-v1'
$out  = Join-Path $PWD 'local/candidates/battle-raster-test'
# Replace from prepared PNG folder (exact 2x/4x group matches):
uv run --locked --with pillow==11.3.0 python -m sf2tool.remake_hd_battle_rasters `
    --base $base --out $out --scene main-scenes.json (Join-Path $PWD 'local/my-pngs')
# Or derive selected groups from pinned graphics code (--derive requires --gfx-root):
# uv run --locked --with pillow==11.3.0 python -m sf2tool.remake_hd_battle_rasters `
#     --base $base --out $out --derive --gfx-root $env:SF2_GRAPHICS_ROOT --scene main-scenes.json --pilot
```

### Program-only opening preparation

The [Intro2 reveal producer](../application/camera-composition-review.md#first-implementation-slice)
takes the retained source-order HD role `media/opening/hd-v1/opening`. The exact-span guard rejects
the already staged `hd-staged-v1` order. Omit `--graphics` and `--pilot`. The mode validates the
input closure, the source-order reset-to-dialogue span and program locations into that span.
It copies the closed members and moves the existing retained-layout reload ahead of `FadeIn` in
`world.json`. It writes the producer receipt to stdout for retention beside the role.

```powershell
. ./local/private-inputs.ps1
$base = Join-Path $env:SF2_SHARED_INPUT_ROOT 'media/opening/hd-v1/opening'
$role = Join-Path $PWD 'local/candidates/intro2-staged'
$out = Join-Path $role 'opening'
uv run --locked --with pillow==11.3.0 python -m sf2tool.remake_opening_hd `
    --base $base --output $out --stage-intro2-reveal
```

See [candidate evidence](../evidence/opening-camera-composition.md) for the package comparison and
[canonical publication](../application/camera-composition-review.md#selected-opening-publication)
for reader verification and rollback.

### Workflow B — Audio Command Materialization and Single-Command Mount

`sf2tool.remake_private_package.mount` resolves each requested command from `<library>/<family>/<command>/` (`candidate.json` plus `command-<cmd:02x>-timer-<timerB:02x>.wav`). Use one explicit fresh local library across both steps so Mount consumes the exact audio you just materialized:

1. **Materialize a reviewed PCM16 WAV candidate into `<local-lib>/music/12`** (`src/sf2tool/remake_audio.py` — offline slicer; launches no emulator and promotes nothing; target directory must not yet exist):

```powershell
$lib = Join-Path $PWD 'local/candidates/audio-lib'
uv run --locked python -m sf2tool.remake_audio `
    --capture <reviewed-capture.wav> --expected-sha256 <capture-sha256> `
    --output (Join-Path $lib 'music/12') `
    --command 12 --timer-b 196 --cue MUSIC_SAD_THEME_2 `
    --start-sample <inclusive-frame> --end-sample <exclusive-frame> `
    --loop-begin <loop-start-frame> --loop-end <loop-end-frame>
```

   *(Alternative capture-into-same-library path from the registered USA ROM via BizHawk: `pwsh -NoProfile -File tools/Prepare-PrivateAssets.ps1 -Repo $PWD -Operation Prepare -Family music -Command 12 -Library $lib`, which populates `<lib>/music/12`; omit `--loop-begin`/`--loop-end` for finite cues.)*

2. **Mount that exact local library command into a fresh candidate package** (`tools/Prepare-PrivateAssets.ps1` wrapping `sf2tool.remake_retail_assets --mount`, passing `-Library $lib` explicitly so it reads `<lib>/music/12` instead of defaulting to shared `media/retail-preparation/v1/retail-v1`):

```powershell
. ./local/private-inputs.ps1
$base = Join-Path $env:SF2_SHARED_INPUT_ROOT 'media/retail-preparation/v1/issue1966-original'
$candidate = Join-Path $PWD 'local/candidates/retail-music12'
pwsh -NoProfile -File tools/Prepare-PrivateAssets.ps1 `
    -Repo $PWD -Operation Mount -Family music -Command 12 `
    -Library $lib -Package $base -Destination $candidate
```

- **What it does / does not do:** Mounts `<lib>/music/12` onto the explicit closed base `$base` into a fresh `$candidate` tree without touching `media/retail-preparation/v1`, `media/gameplay/voyage-v2`, `selection.json`, or `current-media.tsv` (pass `-Family sfx -Command <id>` with `<lib>/sfx/<id>` for SFX; omitting `-Library` is a separate recipe that mounts already-prepared audio from shared `media/retail-preparation/v1/retail-v1`). Note that `media/retail-preparation/v1/issue1966-original` (also the wrapper's default `-Package`) is a **historical closed base** for isolated single-command mounting—**not** automatically a complete current `media/gameplay/voyage-v2` successor, and `mount_prepared_audio` rejects conflicting bindings if a base already binds the same command to different non-placeholder audio. Promoting an edited cue into the active `gameplay` role requires staging a full compatible `gameplay` candidate and custodian cutover below.

### Family Tool Availability and Limits

| Family | Maintained producer / CLI | Current limitation |
| --- | --- | --- |
| Terrain & animated water | `sf2tool.remake_pre_voyage_terrain` (`--base --gfx-root --out [--pilot 4\|66]`), `sf2tool.remake_map3_ramp`, `sf2tool.remake_voyage_content` (`<source> <output>`) | Pre-voyage L1 banks & 8 animated maps (`remake_voyage_content` composes `voyage-sea` from retained `kiwi-v1`, never from an already-composed voyage revision); no single-tile interactive editor |
| Map actors & portraits | `sf2tool.remake_hd_actors` (`--base --gfx-root --out [--pilot]`) | Batch derivation from closed gameplay base; no single-actor patcher |
| Battle bodies/weapons/backdrops | `sf2tool.remake_hd_battle_rasters`, `sf2tool.remake_fixed_battle_backdrops`, `sf2tool.remake_promotion_appearances` | Scene-level JSON rewrites; atomic frame groups required |
| Battle spells & invocations | `sf2tool.remake_retail_assets --family <spell-family>`, `remake_{aqua,kiwi,apollo,neptun,...}_mount` | Specialist per-family mounts; no generic spell-effect editor |
| UI menus & identity icons | `sf2tool.remake_hd_identity_icons` (`--world\|--base --scene ... --out-dir [--gfx-root]`) | Requires explicit `--scene` list and complete normal/selected pairs |
| Opening (Map42/Map65 HD) | `sf2tool.remake_opening_scene`, `sf2tool.remake_opening_hd` (`--base --output --graphics [--pilot]`) | Builds from `media/opening/indexed-v1`; separate `opening` role |
| Entry (Title/Witch 6 layers) | `sf2tool.remake_hd_entry`, `sf2tool.remake_witch_continue`; checkout-local trial `sf2tool.remake_media_pilot` | Fixed 6 entry layer names (`EntryPresentationReader`); `remake_media_pilot` is a narrow Witch `numeral.png` + cmd `10` pilot only |
| BGM & SFX | `tools/Prepare-PrivateAssets.ps1`, `sf2tool.remake_audio`, `sf2tool.remake_retail_assets` | Requires reviewed capture/timer context; arbitrary SFX timer combinations remain **Unknown** |

---

### Castle finale program revision

Use the [program-only Peter staging recipe](../application/ending-castle-finale.md#peter-staging-candidate)
with the paired late-search gameplay and display-catalog roles. It writes a fresh
closed candidate under `local/` using the existing media bytes. Relocate the pair
and verify the one reversible program delta before requesting publication.

## 7. Validate a Candidate and Request Selection Cutover

1. **Check public projection & offline schema (no private media required):**
   `uv run --locked python -m sf2tool.remake_media_metadata --public-check`
2. **Project and diff a candidate selection without editing tracked metadata:** `sf2tool.remake_media_selection` requires all four role values (`gameplay`, `opening`, `entry`, `display-catalog`) in a selection JSON to be portable shared-relative directories (`<segment>/<segment>...`, no absolute paths or `..`) resolved beneath `--shared-root`. Once a candidate role revision is staged under a trial root or alongside the three unchanged roles under the shared root, write a temporary `local/candidate-selection.json` and run:
   `uv run --locked python -m sf2tool.remake_media_metadata --selection local/candidate-selection.json --shared-root <absolute-root> --table local/candidate-media.tsv --write`
   Compare the expected `semantic_id`, `variant`, and `role_resource` changes and check `missing` and `prepared-only` rows. A version change with identical bindings leaves the projection byte-identical. Payload edits under the same locator and variant require their own asset and reader checks.
3. **Spot-check with the real Content reader / Debug host:** pass `--selection local/candidate-selection.json --shared-root <absolute-root>` to `remake/tools/debug_dev.py` (or `sf2tool.remake_media_selection` for direct Godot env vars) with an isolated disposable save namespace (`remake/tools/select_save_profile.ps1`) to verify admission and visual/audio behavior before requesting publication.
4. **Publication and rollback.** The custodian stages immutable role revisions under canonical `private-media/<role>/<new-version>/` and re-runs `remake_media_metadata` against the canonical junction. Commit the selection with any generated table changes. For rollback, restore the retained selection and its matching projection. If its archived table uses `shared_selection`, regenerate the projection from the retained `selection.json` with step 2. [Asset Pipeline Workflow](asset-pipeline-workflow.md#incremental-run)

**Confirmed:** Projecting the accepted Tactical (`f3f58962`) and Hassan (`7fecce65`) selections with the command in step 2 gives identical role-relative rows. Fairy Woods (`444585c3`) changes terrain, sprites, the battle-scene index and grouped raster bindings, including Map24 and Battle44. The post-voyage catalog selection (`47578fdb`) leaves the Fairy Woods table identical. Expanding the locators through each corresponding `selection.json` reproduces the historical table rows and the Debug and Windows delivery bindings at each revision. The legacy pilot serializer reproduces the accepted Hassan and post-voyage table bytes, including when supplied the selected entry as a staging override.
