# Godot design preview

Select any scene from the top **scene dropdown** (`SceneSelect`), step through scenes with `‹` / `›`,
or press `F1–F11` (`F11` opens Caravan directly). Each sample opens in the production `Main.tscn` host.
The toolbar selects the scene, reset, production canvas size, reduced motion and language. The game
owns all menus, dialogue, choices, transactions and their return paths. Enter / A confirms. Esc, B or
a right-click returns when the current game page admits Cancel. L switches Chinese and English.

When the registered four-role campaign media selection (`selection.json`) is loaded — the default
through [`launch_preview.py`](launch_preview.py), or direct launch with `SF2_SHARED_INPUT_ROOT` —
`DesignPreview` preloads the shared campaign world/sprite/portrait/battle-scene assets once on a
background thread at startup and reuses that immutable `ScenarioDefinition`
for campaign starts. Returning to title from Battle 00 does a separate production content check.
Preview scenes load **real campaign assets by
default** (Title/Witch, Map19 castle portrait dialogue & Yes/No, Map26 HQ Church, Battle01 Granseal
Tower & Inspect, Granseal Map3 Members / Prepare / Shop / Field / System / Settings, Map26
Caravan and Map29 Smith). Service scenes (`Church`, `Prepare`, `Shop`, `Caravan`, `Smith`, `Settings`) auto-enter their
production UI via ordinary gameplay actions (`Esc` returns cleanly to the caller/field). Pass
`--authored-only` (or omit private media) to fall back to the public authored packages used by
public checks and legacy authored probes.

## Review role and current limits

Use these production samples for the
[two-stage design review](../../../docs/godot/ui-design-language.md#design-changes-and-regression-review).
L switches UI language between Simplified Chinese and English; script text still needs its
admitted paired catalog.

`DesignPreview` mounts `Main.tscn` inside `ProductionViewport` and switches its actual internal
production canvas across `1600×900` fit (`1920×1080` internal `CanvasItems` logical canvas),
`1920×1080` (default), `2560×1440`, and representative near-4K `3560×2089` via the toolbar
`CanvasSize` selector or `-- --canvas WIDTHxHEIGHT`. Changing the canvas resizes the embedded `SubViewport` so the world layer renders at native
pixels while `PresentationCanvas` applies automatic logical UI scaling (`uiScale = max(1, min(W/1920, H/1080))`
with `OversamplingOverride`), horizontal-capped `MenuArea`, and `SystemMenuEntry` placement, updates
`PictureBounds` and `InputTransform`, and keeps the internal canvas size visible in the toolbar.

Embedded canvas scaling and pointer translation do **not** replace native `Main.tscn` checks for
OS DPI (`192`/200%), non-zero window origin, real OS mouse picking (historical scope in [#2434](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434)),
or native window recovery. Use the `native-main` probe mode or ordinary `Main.tscn` for those
checks. Fixed `36`/`29` reading roles remain locked; do not reintroduce a third text-size toggle.

## Scene ownership

Use the [scene review](../../../docs/godot/ui-scene-review.md#scenes-in-the-playable-demo) for
the subpage paths, visual checks and connected-game fallbacks.

| Scene (dropdown / key) | Production entry and default assets |
| --- | --- |
| F1 Title & Witch | `SessionEntryView` at the actual title with registered entry/opening media. Start opens the Witch greeting and menu. New Game, name, Difficulty, final Start and Continue use the actual entry host and isolated preview slots. |
| F2 Dialogue: Reading / Yes & No | With registered campaign media, opens Map19 facing Astral (`entity-140`) with real portrait and localized text; **Yes / No** advances straight to the real portrait `ChoiceWait`. With `--authored-only`, uses `localization-pilot`. |
| Story Item: Full Packs / 剧情必得物品：背包已满 | [Make room for a story item](#story-item-with-full-packs) in the public `MandatoryItemReceiptView` sample. |
| F3 Church | With registered campaign media, opens Map26 HQ facing the priest and auto-enters `ChurchServiceView` (with real icons and sprites). With `--authored-only`, enters `practice-church`. |
| F4 Battle | With registered campaign media, enters real Granseal Tower Battle01 (`map-57`) and auto-skips the opening pan straight to Turn 1 Movement. With `--authored-only`, opens Practice Yard. |
| Battle: Full screen / 战场：全屏特写 | [Cast BLAZE 2](#full-screen-battle) in a public encounter. |
| Magic: Flat / 魔法：平铺 | [Compare casting](#magic-comparison) with one row per learned level. |
| Magic: Spell first / 魔法：先选法术 | Same public battle and production menu with a separate level choice for multi-level spells. |
| Battle: HP & EXP / 战场：生命与经验 | [Layered health and growth](#battle-hp-and-exp) in an authored battle with full-screen playback. |
| Fairy Woods: Time Trial / 妖精森林：计时试炼 | [Time a short battle and retry](#fairy-woods-time-trial) with the public Battle44 sample. |
| F5 Members / Prepare | With registered campaign media, opens Granseal Map3 (`Bowie`, `Sarah`, `Chester`) with real portraits and item/spell icons; **Members** opens `PartyStatusView` and **Prepare** auto-opens `FieldActionView` (`Esc` returns to Member). With `--authored-only`, uses `shop-supplies` / `localization-pilot`. |
| F6 Shop | With registered campaign media, opens Granseal Map3 Item Shop (`(8, 20)` facing the counter) and auto-enters `ShopServiceView` (Sell / Buy / Repair / Deals with real icons). With `--authored-only`, uses `shop-supplies`. |
| F7 Field & Adventure | With registered campaign media, opens Granseal Map3 `FieldMenuView` with **Party / Magic / Item / Search / Depot**. With `--authored-only`, Adventure opens in `shop-supplies` with a sign for Search. |
| F11 Caravan | Top-level scene in the dropdown: loads Map26 from registered `selection.json` + [`caravan-map26-start.json`](caravan-map26-start.json) and auto-enters `CaravanServiceView` (`Esc` exits back to Map26). See [Caravan sample](#caravan-sample). |
| Dwarven Smith / Dwarven Smith: Pickup | [Order or collect a weapon](#dwarven-smith) in `SmithServiceView` on Map29. Both require registered campaign media. |
| F8 Battle Inspect | With registered campaign media, opens real Battle01 and auto-enters `BattleInspectionView`. With `--authored-only` or `--authored-package <path>`, uses Practice Yard or the supplied package. |
| F9 Results (Victory / Defeat / Retreat) | Listed directly as three scenes in the dropdown; uses the fast 1-turn outcome packages so Victory, Defeat and Retreat return routes remain immediately inspectable. |
| Ending Witch: Farewell / 片尾女巫：告别 | [Read both forms](#ending-previews) on the campaign farewell screen. |
| Completion: Write Failed / 完成记录：写入失败 | Retry at the white transition or quit. |
| Completion: Check Record / 完成记录：待检查 | Inspect the empty preview profile before retrying. |
| Battle 00: Finish / 奖励战：结束菜单 | Return to title or quit after a controlled bonus victory. |
| Battle 00: No Destination / 奖励战：无存档位置 | Only Quit is available. |
| F10 System / Settings | Covers the live session with `SystemMenuView`. **Difficulty** follows Settings and shows the journey's current and next choice where applicable. **Settings** opens `SettingsView` directly (`Esc` returns to `SystemMenuView`). |

For a larger F8 roster, append `-- --inspect --authored-package <absolute member-large.json>`
using the [14-member recipe](../../../docs/godot/battle-ui-composition.md#reproduce-the-shared-roster).
Review the production Member pages at 1600×900 and 1920×1080.
Use the [dedicated preview visual review rules](../../../docs/development-and-verification.md#dedicated-ui-preview-visual-review) for necessary local stills.

Switch directly among F5 Members, F6 Shop and F7 Field & Adventure to keep the same live
party and inventories. Prepare has its own sample. F6 or F7 from Prepare starts a fresh field
session. F6 opens the shop when facing the merchant. If the party has walked away, face the
merchant again or use **Reset** in Shop.

**Reset** restarts the displayed sample. Choosing the same dropdown row again restarts only
Story Item, Full screen, both Magic samples, Fairy Woods, both Smith samples and the ending
group (including Battle 00). F10 toggles System over an eligible live session.
Close an input-owning field page before opening it. The [preview gaps](../../../docs/godot/ui-scene-review.md#preview-gaps-and-targeted-follow-ups)
cover remaining connected campaign variants.

The production viewport defaults to 1920×1080 and fits below the toolbar; selecting `1600×900`
keeps the `1920×1080` internal `CanvasItems` canvas (matching native `1600×900` single-fit),
while `2560×1440` and `3560×2089` resize `ProductionViewport` to those actual physical dimensions
(rendering the world natively while scaling UI layers logically with crisp oversampled fonts)
and recompute `PictureBounds` and pointer translation dynamically. Main panels, menus, dialogue,
tooltips and status cards use the shared gold art from [StoryTheme](../../src/UI/StoryTheme.cs).
Each presenter keeps its own layout and content padding.

## Run from the repository root

Load the checkout's [registered local environment](../../../../docs/operations/local-private-inputs.md)
and follow the [locked SDK workflow](../../../docs/development-and-verification.md#locked-net-workflow)
for the initial Debug build and Godot import.

Before starting Godot, the launcher runs an incremental Debug build from this checkout
with locked NuGet dependencies. MSBuild recompiles changed projects and restores missing
DLLs. A build failure stops the launch. `--dry-run` skips the build. Direct Godot launches
still require a manual Debug build after code changes.

For the F1 full lifecycle, Caravan and the ending previews, the launcher
[`launch_preview.py`](launch_preview.py) resolves the registered four-role media selection
(`selection.json`) through `sf2tool.remake_media_selection`, isolates `APPDATA`/`LOCALAPPDATA`/`TEMP`,
clears any inherited `SF2_SAVE_ROOT`/`SF2_SAVE_NAMESPACE` so previews never read operator saves or
preferences, and passes a disposable read-only `--input-settings` in `native-main` mode; pass
`--authored-only` for public-authored tabs without private media.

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

Pass `-- --dialogue`, `-- --dialogue-choice`, `-- --mandatory-item`, `-- --church`, `-- --battle`, `-- --battle-full`,
`-- --magic-flat`, `-- --magic-grouped`, `-- --gauges`, `-- --fairy-trial`,
`-- --members`, `-- --prepare`, `-- --shop`, `-- --field`, `-- --caravan`, `-- --smith`,
`-- --smith-ready`, `-- --inspect`, `-- --results`,
`-- --defeat`, `-- --retreat`, `-- --ending-witch`, `-- --completion-failed`, `-- --completion-check`,
`-- --bonus-terminal`, `-- --bonus-no-destination`, `-- --system`, or `-- --settings` for direct entry. Pass
`-- --authored-only` to force public authored packages when private media is configured (under
`--script` probe runs, `DesignPreview` stays on synchronous public authored packages unless
`-- --campaign-assets` or `SF2_UI_PREVIEW_MODE` opts into registered campaign preloading).
`-- --canvas WIDTHxHEIGHT` sets the initial production canvas (`1600x900`, `1920x1080`, `2560x1440`,
`3560x2089`, or any dimensions within `1600x900`–`7680x4320`), `-- --lang zh-CN|en` selects the
initial UI language, and `-- --caravan-start <path>` overrides the tracked Map26 start. For localized F2 script text without private media, set
`SF2_DISPLAY_CATALOG` to the absolute path of
[`localization-pilot.zh-CN.json`](../../../content/authored/localization-pilot.zh-CN.json) in the
launching process. L switches the UI language. With campaign media, F1 and the
System sample share eight temporary slots in a fresh directory under `user://design-preview`.
From Load or Continue, move right to slot 7. Its damaged primary has a valid backup.
Cancel on the recovery prompt returns to slot 7 on page 2. From there, Left reaches slot 6
and Down reaches slot 8. Back from history returns to the Witch for Continue or the System
Load row for in-game Load.
Closing the preview removes its temporary directory, including saves made during the session.
The preview keeps preferences in memory. The public export excludes `probes/`.

### Story item with full packs

Choose **剧情必得物品：背包已满 / Story Item: Full Packs** after Dialogue: Yes / No, or run

```powershell
uv run --locked python remake/game/probes/previews/launch_preview.py --authored-only --tab mandatory-item --lang zh-CN
```

This [public start](DesignPreview.Samples.cs) puts both joined members of `jaro-victory`
on the quay with four items each. It uses the `battle-discard` catalog and a preview-only
gift instruction. No campaign media is required. **L** switches the controls and prompts.
The authored names and follow-up dialogue are in English.

- **Enter, Enter** selects Leader's first Medical Herb and asks to drop it. Keep holding
  the second press to check that it waits. Release and press **Esc** to decline and
  return to member selection with both packs intact.
- **Right, Enter, Enter, Enter** chooses Ally Jaro, selects a Medical Herb and confirms.
  One Sky Orb replaces one herb. Press **Enter** to resume the encounter briefing,
  then advance the dialogue to regain field control.
- **Reset**, then **Enter, Down, Enter** tries Leader's protected Sky Orb. Press **Down**
  or click the third slot. The refusal clears and the details follow the Achilles Sword.
  **Enter** opens **Confirm discard**. Press **Tab** twice, try the arrows, hover another
  item and click it. The marker and details must stay on the sword. Right-click to
  decline and return to member selection. Only slot selection and confirmation offer Back.
- **Enter, Down, Down, Enter, Enter** drops the rare Achilles Sword into Deals. Press
  **Enter** to return to member selection. The gift still needs an ordinary discard.

Reselect the scene or press **Reset** to restart. **F5** switches to the separate Members sample.

### Magic comparison

```powershell
uv run --locked python remake/game/probes/previews/launch_preview.py --authored-only --tab magic-grouped --lang zh-CN
```

1. **Enter, H** opens Magic at Mage's starting position. In **Spell first**, press **Enter**
   for BLAZE levels, **Down, Enter** for BLAZE 2 on Wing. **Esc** returns to level 2.
   **Down** shows the unaffordable 10 MP level. Read with Left/Right or the wheel.
2. **Esc, Down, Enter** goes straight from BLAST to its target. Back up twice to Main.
   On a pad use South to confirm, North for Magic, D-pad to browse and East to return.
   With a mouse click a row to choose it and right-click to go back.
3. Use **‹** for **Flat**, **›** to switch back, or **Reset** to restart. From Movement cast
   BLAZE 2 with **Enter, H, Down, Enter, Enter** in Flat. Insert one **Enter** after H in
   Spell first. Advance prompts until Guard moves, then **Enter, H** to inspect both
   unavailable groups. [Expected results](../../../docs/verification/battle-ui.md#magic-comparison).

### Full-screen battle

```powershell
uv run --locked python remake/game/probes/previews/launch_preview.py --authored-only --tab battle-full --lang zh-CN
```

From Mage's first turn press **Enter, H, ↓, Enter, Enter** to cast BLAZE 2.
The public spell diagram fills the close-up. Watch Wing and Center in turn.
Press **Enter** at each prompt until Guard can move. **Reset** restarts the encounter.
**F10** covers or resumes playback and **F4** opens Battle.

### Battle HP and EXP

Choose **Battle: HP & EXP** (战场：生命与经验) or launch the authored sample directly.

```powershell
uv run --locked python remake/game/probes/previews/launch_preview.py --authored-only --tab gauges --lang zh-CN
```

Tap each key separately. **L** switches languages. **Reset** restarts this sample.
Press **Enter** to advance the action and reward messages.

1. From Mage (`HP 96/125`, `MP 118/140` Layer-2 ice-teal over azure, inline `EXP 32`) press
   **Enter, F, Enter**. Center falls from `103/140` (Layer-2 gold sliver) to `98/140`.
   Mage earns **+1** and moves from `EXP 32` to `EXP 33`. Wait for Guard's Movement
   (`HP 58/75`, `MP 28/45`, `EXP 97`).
2. From Guard press **Enter, I, Enter, Right, Enter**. Check the target changes
   from Guard to Mage, then Mage recovers from `96/125` to `106/125` (crossing back into Layer 2).
3. Watch the inline gold EXP readout beside Level before confirming the reward. Guard earns **+10**
   from `EXP 97`, highlighting **EXP 107 +10** at level 5, then level 6 and **EXP 7**. Reserve
   takes the next turn at level 40 with **EXP MAX**, Layer-2 `HP 168/190`, and zero `MP —`.
   The sample uses real growth with flat stats.

### Fairy Woods time trial

Choose **妖精森林：计时试炼 / Fairy Woods: Time Trial** after Battle: HP & EXP, or run

```powershell
uv run --locked python remake/game/probes/previews/launch_preview.py --authored-only --tab fairy-trial --lang zh-CN
```

1. Watch the round clock start at **00:00**. **F10** pauses it in the system menu.
   Press **Esc** to resume. **L** switches languages.
2. Press **Enter, F, Enter** to attack the adjacent enemy. Press **Enter** through the battle messages until the result appears.
   The first timed win sets the record. Press **Enter** to read the invitation.
3. Press **Enter** for Yes. The clock restarts at zero. Wait until the clock passes the
   previous best, then repeat the attack to see both times. Only a faster finish replaces
   the record. If text is still appearing, press **Enter** to reveal it first.
4. At the invitation, **Esc** declines and returns to the quay. Press **Enter** facing
   the ferryman for the same invitation. **Reset** or reselect the sample to clear the record.

The [preview start](DesignPreview.FairyWoods.cs) uses the initialized arena from
`jaro-victory` with only Leader and one 1 HP enemy, plus Leader's growth data from
`progression-outcome-victory` for repeated wins. It opens directly in battle. The [Battle44 clock, victory and Map24 dialogue](../../../docs/application/fairy-woods.md#timing-and-records)
run in one preview session. The invitation follows the result directly. No campaign
media or player save is required. For the full forest, village and save route see
[the campaign run](../../../docs/evidence/mid-late-showcase-e2e.md#battle44-fairy-woods).

### Ending previews

Choose one of the five scenes after **Results: Retreat**, or pass its ID to the launcher.
Use the registered four-role selection with the WitchEnd world, Battle 00, entry media
and paired catalogs. Without it, **F2** opens the dialogue sample. Relaunch with media
to try the ending. **L** switches languages. **Reset** or reselect to start fresh.

```powershell
uv run --locked python remake/game/probes/previews/launch_preview.py --tab ending-witch --lang zh-CN
```

| Tab ID | Shortest route |
| --- | --- |
| `ending-witch` | Wait through black for the old witch (238). The speech runs on timers. Wait for white and the restored witch (239). Enter can reveal typing. Esc cannot skip the farewell. Switch scenes before the long jewel hold. F1 opens the title. Press Enter there for the separate greeting. |
| `completion-failed` | Choose **Retry** under **Save completion record**. A confirmed write resumes with the restored witch. |
| `completion-check` | Press **Enter** to check the record. The missing record changes **Check completion record** to **Save completion record**. Press **Enter** again to retry and resume. |
| `bonus-terminal` | Press **Enter** to prepare the title in this host, or **Down, Enter** to quit to the F1 preview. |
| `bonus-no-destination` | Press **Enter** to quit to F1. There is no return-to-title action. |

On all four menus, **Esc** and right-click leave the selection in place. Hover each
choice to check its tooltip. The bottom bar names the selected action and offers no Back.
With **Quit** selected, press **L** and verify that Quit stays selected. **Enter**
quits to F1 in the preview. Returning to title keeps the bonus scene selected in the
toolbar so **Reset** can replay it. Compare **System → Save**, where Back still works.

The [controlled start](DesignPreview.Ending.cs) enters the black Map20 WitchEnd program
with one active leader. The completion samples advance to white and supply one
`WriteFailed` or `Uncertain` result. The [host](../../src/Entry/EndingCompletionHost.cs)
then inspects or creates a real record under a fresh `user://design-preview/<id>` profile.
This is separate from F1 and ignores inherited save roles. The launcher defaults to a
fresh system temp directory. Keep any explicit `--run-dir` outside Git for numbered profiles.

The bonus samples advance the same session with simulated draw and completion receipts,
then use `DebugWinBattle` at first movement to reach the
[terminal host](../../src/Entry/BonusBattleTerminalHost.cs). No completion write is
needed for this shortcut. The no-destination sample keeps the preview's explicit file
instead of a numbered profile. For the connected journey see the
[bedside visit](../../../docs/evidence/ending-castle-music.md#bedside-to-battle00-in-one-native-session).

### Bounded geometry and workflow check

Run [`ui_preview_geometry_observation.gd`](ui_preview_geometry_observation.gd) in a native Godot
window (never `--headless` when verifying rendered text bounds and focus) to verify the Shop,
Member and Caravan roots across `1600×900` fit, `1920×1080` and `3560×2089` in Simplified Chinese and
English, including live resize while open, dynamic preview pointer hit, nested Back focus
preservation, real Shop Buy / Prepare Give / Caravan Join, fixed `36`/`29` roles, glyph clipping,
and viewport/Menu-reservation geometry. The separate Prepare sample measures the Chinese
actions page at `3560×2089` before returning to Member.

Use registered campaign media. A cold preload may take several seconds. The probe checks the
requested scene, loaded campaign and visible view before interacting. The report separates
load timeouts and rejected starts from layout findings. In `saveLoadChecks`, compare both
languages for F10 over Shop (both actions disabled, one busy reason) and the settled System
sample (both enabled, no save refusal). Other menu notices can appear independently.
Use Right to read the full notice when the menu scrolls.

Set `$operatorRoot` as in the [locked workflow](../../../docs/development-and-verification.md#locked-net-workflow).
Choose a fresh attempt for each run.

```powershell
$run = Join-Path $operatorRoot 'local/runs/ui-preview/geometry-1'
& ./src/sf2tool/worktree.ps1 -RunDirectory $run
& uv run --locked python remake/game/probes/previews/launch_preview.py `
  --script res://probes/previews/ui_preview_geometry_observation.gd `
  --probe-mode preview --strict-layout `
  --run-dir (Join-Path $run 'profile') `
  --report (Join-Path $run 'report.json')
```

No screenshots are captured by default. For dedicated production UI demo visual review only, add
`--still-dir (Join-Path $run 'stills')`. Keep stills private and outside Git. The
`--strict-layout` option makes any `layoutFindings` fail the run.

To check real OS client size, DPI, non-zero window origin, `finalTransform` and centered `Menu`
placement on native `Main.tscn`, run `native-main` mode with
[`caravan-map26-start.json`](caravan-map26-start.json):

```powershell
$run = Join-Path $operatorRoot 'local/runs/ui-preview/native-1'
& ./src/sf2tool/worktree.ps1 -RunDirectory $run
$caravanStart = (Resolve-Path -LiteralPath 'remake/game/probes/previews/caravan-map26-start.json').Path
uv run --locked python remake/game/probes/previews/launch_preview.py `
  --script res://probes/previews/ui_preview_geometry_observation.gd `
  --probe-mode native-main `
  --run-dir (Join-Path $run 'profile') `
  --report (Join-Path $run 'report.json') `
  -- --private-campaign-start $caravanStart
```

For direct checks, inspect the actual mounted `GameRoot`, field and battle views and their
`ReadObservationJson` projections. The toolbar's and the game's panel style boxes use the
same texture. Check that a purchase changes the party seen in F5, inspection returns through
the right parent, F10 restores the covered session, and outcome waits reach actual field
control. The scene review records bounded visual findings by page. Ordinary-game reading comfort and physical-device review remain **Unknown**.

## Review dialogue and choices

Press **F2** (or launch with `--tab dialogue`) and use fresh Enter presses to read the
Map19 conversation. For the attached question directly, choose **Dialogue: Yes / No**
(`--tab dialogue-choice`). Switch canvas size with the question open. Move focus with
Left/Right, then click an answer or press Enter. Watch the portrait, its inset and the
question leave together when the window closes.

Use **L** and reopen the sample to read the other language from the beginning.
For the same controls without a portrait, launch with `--authored-only` and the
[authored display catalog](#run-from-the-repository-root). Neither sample supplies a
speaker name. The [field reader check](../../../docs/verification/field-programs.md#field-reader-reading-sizes-2457)
covers a named caller.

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

## Dwarven Smith

Choose **矮人铁匠 / Dwarven Smith** or **矮人铁匠：取件 / Dwarven Smith: Pickup** beside
Caravan in the dropdown. From the repository root with the registered campaign loaded,
run either command.

```powershell
uv run --locked python remake/game/probes/previews/launch_preview.py --tab smith --lang zh-CN
uv run --locked python remake/game/probes/previews/launch_preview.py --tab smith-ready --lang en
```

If the welcome dialogue is still on screen, press **Enter** once to advance it. Start
the steps below when the smith introduces the service or announces the finished weapon.

- **Order** — From the introduction, press **Enter, Enter, ↓, ↓, Enter, ↑, Enter**.
  The quote names Gyan as the customer and highlights slot 3 in Bowie's pack.
  Press **↓** to select **No**, tap **L** to switch languages, then press **Enter**.
  Both pieces of Mithril and all 10,000 gold should remain. Press **Enter** to return
  to Gyan, then **Enter** for a fresh quote. **Yes** is selected again. Confirm to
  spend 5,000 gold and one Mithril. Advance twice to choose whether to order again.
- **Pickup** — From the weapon announcement, press **Enter, ↑, Enter** to give Gyan
  the weapon. At the equip question, choose **Yes** to wear it or **No** to keep it
  in his pack. Advance to the holder list, press **Esc** and acknowledge the farewell
  to return to Map29.

**Reset** or reselect either scene to start over. The two samples are independent.
[Setup](DesignPreview.Smith.cs) uses two [Hassan searches](../../../docs/application/campaign-field-search.md)
and 10,000 gold. Pickup also places one order through the service and carries the paid
party into a controlled Map29 return with F80 set. Both start facing the smith at (38,5)
and use ordinary Talk. See the [full departure and return](../../../docs/evidence/dwarven-village-smith.md#native-service-and-cold-continue)
for the connected journey. Without campaign media, switch from the configuration message to
a public sample such as F6.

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

Omit `--tab caravan` to pick **马车服务 / Caravan Service** directly from the top scene dropdown
(or press `F11`), and pass `--canvas 3560x2089` to inspect wide-screen docking directly. Caravan
auto-talks to the faced Map26 NPC through ordinary Confirm actions so `CaravanServiceView` opens
immediately (`Esc` returns to Map26). For representative subpage paths, see
[Caravan pages](../../../docs/godot/ui-scene-review.md#caravan-service-pages). Click **Reset**
(or re-select Caravan in the dropdown) to reload the read-only Map26 start.

*Legacy seed fallback:* if the registered campaign role variables are not loaded, setting an
absolute `SF2_CARAVAN_PREVIEW_SEED` still falls back to the older Continue-based seed path used
by historical `#2177`/`#1870` archives.
