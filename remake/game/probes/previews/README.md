# Godot design preview

Click a tab or press F1–F10. Each sample opens in the production `Main.tscn` host.
The toolbar selects the entry, reset and review preferences. The game owns all menus,
dialogue, choices, transactions and their return paths. Enter / A confirms. Esc, B or a
right-click returns when the current game page admits Cancel. L switches Chinese and English.

## Review role and current limits

Use these production samples for the
[two-stage design review](../../../docs/godot/ui-design-language.md#design-changes-and-regression-review).
L switches UI language between Simplified Chinese and English; script text still needs its
admitted paired catalog.

`DesignPreview` mounts `Main.tscn` inside `ProductionViewport` and switches its actual internal
production canvas across `1600×900` fit (`1920×1080` internal `CanvasItems` logical canvas),
`1920×1080` (default), `2560×1440`, and representative near-4K `3560×2089` via the toolbar
`CanvasSize` selector or `-- --canvas WIDTHxHEIGHT`. Changing the canvas resizes the embedded
`SubViewport` so `PresentationCanvas.MenuArea` and `SystemMenuEntry` follow production high-res
centering, updates `PictureBounds` and `InputTransform`, and keeps the internal canvas size visible
in the toolbar.

Embedded canvas scaling and pointer translation do **not** replace native `Main.tscn` checks for
OS DPI (`192`/200%), non-zero window origin, real OS mouse picking ([#2434](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434)),
or native window recovery. Use the `native-main` probe mode or ordinary `Main.tscn` for those
checks. Fixed `36`/`29` reading roles remain locked; do not reintroduce a third text-size toggle.

## Scene ownership

Use the [scene review](../../../docs/godot/ui-scene-review.md#scenes-in-the-playable-demo) for
the subpage paths, visual checks and connected-game fallbacks.

| Tab | Production entry and sample |
| --- | --- |
| F1 Witch | `SessionEntryView` at the actual title. Start opens the Witch greeting and menu. New Game, name, final Start and Continue use the actual entry host and one isolated preview file. After creating a journey, reopen Witch to see Continue selected by default. With the current private entry bank, acknowledge the question, select the preview slot, then acknowledge recognition and farewell. Settings opens from the Witch's own action. |
| F2 Dialogue | **Reading** runs the original practice invitation. Click **Show Yes / No** to keep its two reading waits and open the production choice before closing the question. Confirm through the waits, then use Left/Right and Confirm or press Esc for No. The choice closes and walking resumes. The authored speaker is portraitless. |
| F3 Church | `ChurchServiceView` enters the existing practice Church program from the same authored package. Choose Raise to read or decline the treatment quote, or see Promotion refusal on the practice party. Connected Record and admitted Promotion have separate routes in the scene review. |
| F4 Battle | `BattleSessionView` opens Practice Yard. Move Down, let the step settle and confirm. Each deep-blue Main row contains its icon and label. Main Back reselects a legal preview immediately with the original movement budget. H opens Magic from Main. Select MEND and GUARD A for the real friendly target and production recovery scene. |
| F5 Members | **Supplies** opens Member in the shared shop session and shows the unavailable Prepare outcome. Click **Show Preparation** for the `localization-pilot` party. On Medic A, Confirm **Prepare…** → **Give / exchange** → **Practice Leaf** to see the item and recipient pages. Esc returns through the item, command list and retained Member. Magic opens its empty choice page in this package. |
| F6 Shop | `ShopServiceView` opens through ordinary interaction with the `shop-supplies` merchant. Buy or sell through the actual stock, slot, quote and receipt. |
| F7 Field | The production field command list opens in the same shop/supplies area, with an authored description on the cell facing the merchant. Choose Search to read it through the existing field reader. **Show Caravan** opens the [registered service approach](#caravan-sample). |
| F8 Inspect | `BattleInspectionView` opens at the acting unit in Practice Yard. Inspect the enemy at (8, 5) for its red movement field. Confirm an empty cell → Member. Switch rows to read live details, focus Items and select a slot. Back returns to Options, then Cursor. The field and battle pages share layout and browsing. Battle offers Back only. |
| F9 Results | Select Victory, Defeat or Retreat in the toolbar. The current sample enters its actual before-battle message. Advance to Movement, confirm a stop, then use Attack for Victory, Stay for Defeat, or Magic → EGRESS for Retreat. The normal presenters own messages, rewards, departure and field return. |
| F10 System | The production System Menu covers the current eligible session. Without a session (including the title), F10 opens the authored field sample first. Settings categories, Help and Change controls are reachable. Save is subject to ordinary admission; the authored sample exposes its refusal. Cancel returns to the covered game phase. |

For a larger F8 roster, append `-- --inspect --authored-package <absolute member-large.json>`
using the [14-member recipe](../../../docs/godot/battle-ui-composition.md#reproduce-the-shared-roster).
Review the production Member pages at 1600×900 and 1920×1080.
Use the [dedicated preview visual review rules](../../../docs/development-and-verification.md#dedicated-ui-preview-visual-review) for necessary local stills.

Switch directly among F5 Supplies, F6 and F7 to keep the same live party and inventories.
Selecting Preparation starts a fresh sample. F6 or F7 from Preparation starts a fresh
Supplies session, and F5 then opens Member in that session. F6 opens the shop automatically
while the party faces the merchant. If the party has walked elsewhere, face the merchant again
or press F6 again for a fresh sample. Re-select the current tab to restart its sample. F10 toggles
the eligible live host menu.
Close an input-owning field page before opening it. The [preview gaps](../../../docs/godot/ui-scene-review.md#preview-gaps-and-targeted-follow-ups)
cover remaining connected campaign variants.

The production viewport defaults to 1920×1080 and fits below the toolbar; selecting `1600×900`
keeps the `1920×1080` internal `CanvasItems` canvas (matching native `1600×900` single-fit),
while `2560×1440` and `3560×2089` resize `ProductionViewport` to those actual logical dimensions
and recompute `PictureBounds` and pointer translation dynamically. Main panels, menus, dialogue,
tooltips and status cards use the shared gold art from [StoryTheme](../../src/UI/StoryTheme.cs).
Each presenter keeps its own layout and content padding.

## Run from the repository root

Load the checkout's [registered local environment](../../../../docs/operations/local-private-inputs.md)
and build the adapter in Debug using the [locked SDK workflow](../../../docs/development-and-verification.md#locked-net-workflow).
Import the project once. Use isolated app-data and temp directories for the child process.
For the F1 full lifecycle and Caravan, the thin launcher
[`launch_preview.py`](launch_preview.py) resolves the registered four-role media selection
(`selection.json`) through `sf2tool.remake_media_selection` and isolates `APPDATA`/`LOCALAPPDATA`/`TEMP`
automatically; pass `--authored-only` for public-authored tabs without private media.

```powershell
. ./local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
uv run --locked python remake/game/probes/previews/launch_preview.py --tab shop --canvas 3560x2089 --lang zh-CN
```

Direct Godot launch still works for any tab:

```powershell
$project = (Resolve-Path -LiteralPath 'remake/game').Path
& $env:GODOT_BIN --path $project --resolution 1600x900 res://probes/previews/DesignPreview.tscn -- --shop --canvas 3560x2089 --lang zh-CN
```

Pass `-- --dialogue`, `-- --church`, `-- --battle`, `-- --members`, `-- --shop`,
`-- --field`, `-- --caravan`, `-- --inspect` or `-- --system` for direct entry. `-- --dialogue-choice`
and `-- --prepare` select the alternate samples directly. `-- --canvas WIDTHxHEIGHT` sets the
initial production canvas (`1600x900`, `1920x1080`, `2560x1440`, `3560x2089`, or any positive
dimensions), `-- --lang zh-CN|en` selects the initial UI language, and `-- --caravan-start <path>`
overrides the tracked Map26 start. For localized F2 script text without private media, set
`SF2_DISPLAY_CATALOG` to the absolute path of
[`localization-pilot.zh-CN.json`](../../../content/authored/localization-pilot.zh-CN.json) in the
launching process. L switches the UI language. F9 starts on Victory with `-- --results`. Select
Defeat or Retreat directly with `-- --defeat` or `-- --retreat`. F1 uses one explicit save file in a
fresh `user://design-preview` directory. The preview keeps preferences in memory. The public export excludes `probes/`.

### Bounded geometry and workflow check

Run [`ui_preview_geometry_observation.gd`](ui_preview_geometry_observation.gd) in a native Godot
window (never `--headless` when verifying rendered text bounds and focus) to verify Shop, Member,
Prepare and Caravan across `1600×900` fit, `1920×1080` and `3560×2089` in Simplified Chinese and
English, including live resize while open, dynamic preview pointer hit, nested Back focus
preservation, real Shop Buy / Prepare Give / Caravan Join, fixed `36`/`29` roles, glyph clipping,
and viewport/Menu-reservation geometry:

```powershell
. ./local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
uv run --locked python remake/game/probes/previews/launch_preview.py `
  --script res://probes/previews/ui_preview_geometry_observation.gd `
  --probe-mode preview `
  --run-dir local/preview-check/run-preview `
  --report local/preview-check/preview-geometry-report.json
```

No screenshots are captured by default. For dedicated production UI demo visual review only, add
`--still-dir local/preview-check/stills` (strictly ignored worktree-local output; never commit or
publish stills containing private media). Add `--strict-layout` to promote unmigrated wide-screen
`MenuReservation` overlaps (tracked under [#2551](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2551))
from `layoutFindings` into hard exit-1 failures.

To check real OS client size, DPI, non-zero window origin, `finalTransform` and centered `Menu`
placement on native `Main.tscn` (keeping [#2434](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434)
separate from `DesignPreview`'s embedded transform), run `native-main` mode with
[`caravan-map26-start.json`](caravan-map26-start.json):

```powershell
$caravanStart = (Resolve-Path -LiteralPath 'remake/game/probes/previews/caravan-map26-start.json').Path
uv run --locked python remake/game/probes/previews/launch_preview.py `
  --script res://probes/previews/ui_preview_geometry_observation.gd `
  --probe-mode native-main `
  --run-dir local/preview-check/run-native-main `
  --report local/preview-check/native-main-report.json `
  -- --private-campaign-start $caravanStart
```

For direct checks, inspect the actual mounted `GameRoot`, field and battle views and their
`ReadObservationJson` projections. The toolbar's and the game's panel style boxes use the
same texture. Check that a purchase changes the party seen in F5, inspection returns through
the right parent, F10 restores the covered session, and outcome waits reach actual field
control. The scene review records bounded visual findings by page. Ordinary-game reading comfort and physical-device review remain **Unknown**.

<a id="compare-ui-size"></a>

## Review fixed reading sizes

The preview mounts production presenters at 36 body and 29 hint. Use F2 for a reading wait,
F5 and F8 for the shared Member page, and F10 for System and Settings. Resize the client to
1600×900 and 1920×1080 to exercise the preview's fitted canvas. Use the
[ordinary host method](../../../docs/verification/host.md#fixed-reading-preference-2457)
for actual gameplay window resize and preferences written through Apply. Earlier comparisons
are recorded in the [calibration observations](../../../docs/godot/ui-scene-review.md#ui-size-calibration).

## Numbered saves and native window recovery

Use the [dedicated Main launch and reset recipe](../../../docs/godot/host-ui.md#dedicated-numbered-save-and-native-recovery-demo)
for Witch Continue and field Save on page 2, slot protection and backup recovery, and window
recovery while Save is open. The launch opens a native root window with a fresh disposable copy
of numbered history. The F1–F10 preview embeds `Main.tscn` in `ProductionViewport` and does not
substitute for native window-recovery or OS-mouse checks.

## Caravan sample

Caravan now enters through the registered four-role campaign media selection
(`selection.json`, via `PrivateExplorationReader.CampaignStart`) and the tracked controlled Map26
start [`caravan-map26-start.json`](caravan-map26-start.json) — no manual `#2177`/`#1870` package
stitching or external approach save is required. From the repository root, load the registered local
environment and launch with `launch_preview.py`:

```powershell
. ./local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
uv run --locked python remake/game/probes/previews/launch_preview.py --tab caravan --canvas 1920x1080 --lang zh-CN
```

Omit `--tab caravan` to enter via **F7 Field → Show Caravan**, or pass `--canvas 3560x2089` to
inspect wide-screen docking directly. Press Confirm to Talk to the faced Map26 Caravan NPC and
advance the greeting into the real `CaravanServiceView`. For representative subpage paths, see
[Caravan pages](../../../docs/godot/ui-scene-review.md#caravan-service-pages). Press F7 again to
reload the read-only Map26 start. **Show Field** returns to the authored F7 sample. Switching from
Caravan to F5 or F6 starts the authored supplies session.

*Legacy seed fallback:* if the registered campaign role variables are not loaded, setting an
absolute `SF2_CARAVAN_PREVIEW_SEED` still falls back to the older Continue-based seed path used
by historical `#2177`/`#1870` archives.
