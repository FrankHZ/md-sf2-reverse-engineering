# Battle decision and inspection verification

[Battle UI page specifications](../godot/battle-ui-composition.md) define the player-visible
behavior. Choose the observation for the affected page. Use [battle and rule verification](battles.md)
for combat algorithms, map resources and lifecycle. The
[historical records](../evidence/development-verification-records.md#battle-decision-and-inspection-records)
identify prior results and their limits.

| Affected behavior | Observation |
| --- | --- |
| Movement delivery, Main Back, Stop, Stay and Target edges | [Movement and action return](#movement-and-action-return) |
| Main, child lists, focus, coverage and resize | [Command rows and reading](#command-rows-and-reading) |
| Search, Give, Drop and Equip | [Auxiliary commands](#auxiliary-commands) |
| Cursor, Full, Options and Map | [Free inspection](#free-inspection) |
| Shared Member and caller-specific returns | [Member](#member) |
| Fixed roles, settings and cover | [Reading sizes](#reading-sizes) |

## Launch and read the active page

Use the [locked SDK and registered Godot setup](../development-and-verification.md#locked-net-workflow).
Load the owning checkout's `local/private-inputs.ps1` in the launching process. Prepare the Debug
adapter with the locked restore/build route. Use a fresh ignored directory for app data, TEMP,
logs and each JSON receipt. If the case writes preferences or requires saves, use the
[disposable save scope](host.md#native-background-playback). Select any registered private
admission in place through its owning publication route. Start one case at a time.

For mapped input and projection, run from the repository root with absolute paths and one
tracked or prepared authored package. Set the case-specific environment variables before
launch. Use format-1 English or Chinese settings with instant text and the bindings named by
the case. `--input-settings` is read-only. For a case that applies settings through the host,
seed ordinary preferences in the disposable namespace and omit that override.

```powershell
& $env:GODOT_BIN --headless --path remake/game --audio-driver Dummy --max-fps 60 `
    --resolution $resolution --log-file $nativeLog --script "res://probes/$observer" -- `
    --authored-package $package --input-settings $settings
```

Read the live selection and input owner, visible controls and hit regions, emitted receipts,
the relevant resources and the return state. Wait for actual movement delivery before sending
the next input. Require a passing receipt and inspect the native log for script, adapter and
shutdown errors. Native client geometry needs the Windows renderer on an actual client. For
bounded scripted client checks, pass the same command without `--headless` to
[`run_background(command, cwd, environment, stdout, stderr)`](../../tools/debug_desktop.py)
with the game checkout's working directory and separate absolute stdout/stderr files. Use
ordinary visible play only when a planned review needs it. Gameplay observations use live
input, state and geometry without screenshots.

## Movement and action return

Use the existing [allied traversal corridor](../godot/battle-interaction-baseline.md#allied-traversal-range-2019)
and [held preview step handoff](../godot/battle-interaction-baseline.md#held-preview-step-handoff)
for the movement boundary. Compare the visual preview stop and delivered path with the
authoritative origin. Check occupied friendly traversal, stop refusal, Main Back at a legal
preview, and a separate Movement Cancel that completes undo before Cursor.

Use [the navigation observer](../../game/probes/engine_battle_navigation_observation.gd).
Set `SF2_BATTLE_NAVIGATION_OUTPUT` to the receipt and select `SF2_BATTLE_NAVIGATION_AUX` and
`SF2_BATTLE_NAVIGATION_ROUTE` from the table. For the Target cases, copy
[battle-give.json](../../content/authored/battle-give.json). Give champion the unpromoted-priest
class, 190 HP, 12 starting and maximum MP, and Care levels 1–3 using Care 1 from
[garden-watch.json](../../content/authored/garden-watch.json). Set both weapon class masks to
17. Clone reserve as reserve-2 in actor definitions, start and placements, with processing
order 155. Keep the allied placements and Herb slot.

| Case | Route | Setup and acceptance |
| --- | --- | --- |
| `fresh-targets-2` | `keyboard`, `pad`, `axis` separately | Place reserve at (1,1) and reserve-2 at (1,3). Check fresh direction/Target, echo, hold and neutral rearm, invalid hover/click, exact list return and the pending gesture across cover/resize. |
| `fresh-targets-1` | `pad` | Place reserve at (1,1) and reserve-2 at (6,5). Check the single-candidate case. |
| `fresh-targets-0` | `keyboard` | Place reserve at (7,5) and reserve-2 at (6,5). Check disabled Attack in Main. Ordinary entry cannot reach an empty Target through the disabled offer. |
| `handoff`, `direct-stay-click` | `keyboard` | Use unchanged [garden-watch.json](../../content/authored/garden-watch.json). Check held movement or a single stable Stay click. |
| `direct-stay-confirm`, `direct-stay-shortcut` | `pad` | Use unchanged garden-watch. Check ordinary Stay commits once at the preview. |
| `direct-stay-notice` | `keyboard` | Use unchanged [poison-turn.json](../../content/authored/poison-turn.json). Check that the triggering input does not acknowledge the following notice. |

Use the controlled
[semantic action selection](battles.md#semantic-action-selection-observation)
and [multi-target selection](battles.md#multi-target-selection-observation) for admission.
In the [demo observation](../godot/battle-interaction-baseline.md#direct-production-reproduction),
`SF2_DEMO_BATTLE_CASE=area` with
[attack-spells.json](../../content/authored/attack-spells.json) reads selectable centers, nominal
cells and ordered recipients. Compare the painted field against admitted centers and recipients,
and verify that browsing spends nothing and confirmation pays once. See the
[existing footprint record](../evidence/capability-acceptance-records.md#battle-action-preview-and-status-card-readability).

## Command rows and reading

Use the [compact command observer](../../game/probes/engine_compact_commands_observation.gd)
with `SF2_VIEWPORT_OUTPUT`, `SF2_INSPECTION_ROUTE=keyboard` or `pad` and the corresponding
input settings. For `SF2_COMPACT_CASE=authored-battle`, use the champion/spell/weapon changes
from the Target setup with only reserve at (1,1). Check EN keyboard and zh-CN mapped pad with
Reduced Flash. Read all four rows and their hit regions on the actual client at 1600×900 and
1920×1080. Check that border, gaps and cross-resize release do not choose a row. Compare
positions, resources and revisions before and after browsing and Back. For mounted asset
identity, the observer's `battle` case uses `SF2_COMPACT_START` with the
[registered Battle01 setup](../godot/battle-interaction-baseline.md#direct-production-reproduction);
omit the authored-package argument.

For the centered docks, resize and live hit geometry, use the battle command and inspection
cases in the [relative placement methods](host.md#relative-menu-placement-2457). These cases
exercise the fitted viewport at 1600×900, the reference size and larger actual clients. The
[accepted relative placement receipts](../evidence/host-verification-records.md#relative-menu-placement-2457)
scope the first-frame geometry and Back observations separately from the decision case's
failed Quit click. The inspection case observed the mapped Quit path.

The [cursor observer](../../game/probes/engine_battle_cursor_observation.gd) uses
`SF2_VIEWPORT_OUTPUT`, `SF2_INSPECTION_ROUTE=keyboard` and `SF2_DEMO_BATTLE_CASE=public` for
long text. Its
[versioned fixture recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#reproduce-slice-1)
names the authored package edits for right-edge clearance and wide vitals. Match
`SF2_CURSOR_LANGUAGE` and settings locale, set `SF2_CURSOR_ORIGINAL=0`, and use the fitted
1600×900 client. Check overflow-only Read hints and reader scroll without a command or row
change, scroll reset on another offer, stable focus under cover, and a short Target footer.
Use the [retained vitals and Help cases](../evidence/development-verification-records.md#battle-reader-and-card-observation-records)
for the source pins of older measured card and target-help checks.

The [spell observer](../../game/probes/engine_spell_description_observation.gd) accepts
`SF2_DEMO_BATTLE_CASE=spell-battle`, `SF2_SPELL_DESCRIPTION_LANGUAGE=en|zh-CN`,
`SF2_SPELL_DESCRIPTION_LOW_MP=0|1`, `SF2_INSPECTION_ROUTE=keyboard` and `SF2_VIEWPORT_OUTPUT`.
Use the
[versioned two-rank controlled input](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#reproduce-selected-spell-descriptions).
Keep it read-only. Check effect, range, cost and reasons against the exact selected rank, including
low MP and paid suppression. Back from Target restores that rank. Use the
[field preparation methods](field-programs.md#field-preparation-input-and-transactions)
for the field caller.

## Auxiliary commands

| Route | Existing focused input and scenario | Check at the submitting boundary |
| --- | --- | --- |
| Search | [Search observer](../../game/probes/engine_battle_search_observation.gd) with [battle-search.json](../../content/authored/battle-search.json) and `SF2_VIEWPORT_OUTPUT`. For Chinese use `SF2_SEARCH_ZH=1` with zh-CN input settings. For the full-pack case set `SF2_SEARCH_FULL=1` and fill champion slot four in a copy. | Move and face, read Search in place of Stay, cancel confirmation, then reopen. Compare receipt, inventory and opened marker after acknowledgement. The full-pack path returns to Main without claiming the chest or spending the turn. |
| Give and Drop confirmation | Navigation observer with `confirm-give` / `confirm-discard`, `keyboard`, and [battle-give.json](../../content/authored/battle-give.json) / [battle-discard.json](../../content/authored/battle-discard.json). | Confirm and cancel from the actual auxiliary stages. Read the parent, unchanged stop and receipt only on the successful path. |
| Full Give, Drop and Equip | Use `SF2_OBSERVATION_OUTPUT` with the authored [Give](../../game/probes/engine_give_observation.gd), [Drop](../../game/probes/engine_discard_observation.gd) and [Equip](../../game/probes/engine_equipment_observation.gd) observers. Equip uses [battle-equipment.json](../../content/authored/battle-equipment.json). | Check recipient and full-pack exchange, protected Drop refusal and custody, real weapon or ring selection and free return. Reopen actions at the confirmed stop and read the changed offer before committing. |

The existing [connected Give](../evidence/development-verification-records.md#connected-battle-give-observation),
[connected Drop](../evidence/development-verification-records.md#connected-battle-discard-observation)
and [connected Equip](../evidence/development-verification-records.md#connected-battle-equipment-observation)
records identify their controlled Map57 starts and asset boundary. The
[Search capability record](../evidence/capability-acceptance-records.md#battle-search-capability)
owns the larger Search outcomes. Keep reaction and after-turn playback checks with their rule and
scene owners.

## Free inspection

Use [the inspection observer](../../game/probes/engine_battle_inspection_observation.gd).
Set `SF2_VIEWPORT_CASE=inspected-movement-range`, `SF2_INSPECTION_ROUTE=keyboard`,
`SF2_INSPECTION_PRIVATE=0` and `SF2_VIEWPORT_OUTPUT`. Copy
[stone-court.json](../../content/authored/stone-court.json) and use the
[corridor terrain and placements](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#reproduce-the-inspected-movement-field).
The raider's Move is top-level and its movement type is under `physical`. Run with and
without Reduced Flash. Compare ally, hovering enemy and empty cells. Verify Full retains the
same cell on return, board highlights clear beneath subordinate pages, Map Back restores Options
focus, and closing Cursor resumes Movement. Read the actual client hit results and compare
session, revision, actor state, turn and seeds across browsing.

For the whole-board Map use the [map resource and consumer observation](battles.md#battlefield-map-observation)
where a source-region offset or terrain projection is at issue. For a targeted reading check,
browse the known list with mapped Up/Down and click a known marker to locate its disclosed unit.
Check that it changes only local cursor/camera and leaves the Map rectangle stable while browsing. After resize or Menu clearance changes the rectangle,
click the marker at its new live position. Exercise
the admitted [host cover/save return](battle-save.md) separately when that boundary changes.

## Member

Use [the Member observer](../../game/probes/engine_battle_member_observation.gd) with
`SF2_VIEWPORT_OUTPUT`, `SF2_INSPECTION_PRIVATE=0`, and `SF2_VIEWPORT_CASE=member-small`
with tracked stone-court or `member-large` with the
[controlled 14-member fixture](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#reproduce-the-shared-roster).
The [mapped pad input](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#native-member-input)
reverses D-pad Up/Down and uses F6/F7 for the keyboard. Set `SF2_INSPECTION_ROUTE=pad` for it.
Check selected row and pane, roster scroll, four real slots and empty-slot clearing, window
exit and host cover, no preparation callback, then Members → Options → Cursor at the same cell.
Use the [registered portrait and empty cases](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#reproduce-registered-portraits)
only with the named publication and disposable copied starts. Use the [field Member method](field-programs.md#field-member-observation)
to check accounting and Prepare Back in its actual caller.

## Reading sizes

Current fixed roles are specified in the [design system](../godot/ui-design-language.md#fixed-reading-sizes).
The current inspection, Member and compact command observers still accept
`SF2_BATTLE_READING_CASE=inspection|member|apply` respectively. They read mounted text roles and
rectangles. Use the current authored cases above: `inspected-movement-range` in zh-CN,
`member-large` at 1600×900 in English with Care 1 and 12 MP on first and last allies, or
`authored-battle` with writable English preferences and native Settings language Apply.
Use the Windows background desktop and an actual client. The Apply witness requires a usable
client of at least 3200×1800 for its larger resize checkpoint. Compare the live page, focus and
battle revision before cover and after Apply/Back; use the visible Menu control for cover and
the installed Back/Cancel mapping for the local page. Read the visible hit targets after resize.

The old Off → On observation and its exact input, settings and launcher are historical at
[#2560's accepted tree](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/1f6324e41a52895543ddf6d8b6a4bf760490cbdd/remake/docs/godot/battle-ui-composition.md#decision-and-inspection-reading-sizes-2457).
[#2570 removed the Off state](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2570).
The [retained result](../evidence/development-verification-records.md#battle-decision-reading-size-observations-2457)
separates the partial corridor from the independent Member and Apply passes. Current source
routing was checked for the above method. New native, human, physical device and DPI results
remain **Unknown** for this documentation slice.
