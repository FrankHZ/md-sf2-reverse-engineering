# Battle UI verification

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
| Entry, round program, appearance and stop | [Entry and appearance](#entry-round-and-appearance) · [Mounted stop](#mounted-stop-observation) |
| Actual participants, reader and animations | [Playback](#action-playback-observations) · [Full-screen playback](#full-screen-battle-playback) |
| Authored diagrams, numbered board and missing icon | [Fallback](#authored-fallback-projections) |
| Results, retreat, next input and strip-free HUD | [Outcomes](#outcomes-and-usable-return) · [HUD](#current-round-hud) |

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

### Magic comparison

Use the [Design Preview route](../../game/probes/previews/README.md#magic-comparison).
Both tabs stage [the same authored battle](../../game/probes/previews/DesignPreview.Samples.cs)
with full-screen playback. The extra level and long healing name are sample data.

- **Confirmed in preview.** At 1600×900 fit and 1920×1080 in zh-CN and en, fixed 36/29,
  Mage's first two grouped rows fit. Flat shows three complete levels and 7 logical pixels
  of BLAST before scrolling. BLAZE 1 costs 2 MP for one enemy, level 2 costs 6 MP and
  adds radius 1 at range 1–2. Level 3 remains marked unavailable. Scroll the reader for
  the MP reason. Guard's RESTORING-LIGHT wraps and both levels remain readable at zero MP.
- From Reset, confirm BLAZE 2 on Wing once. Both routes spent 6 MP, left Wing at 0 HP
  and Center at 2 HP, gave Mage 49 EXP and reached Guard's Movement with matching RNG.
  Guard opens at the first spell. Inspect the second group's two ranges and Back to it.
- Before committing, compare Mage MP, HP and seed across Target Back, list Back and refusal.
  Check held Confirm/Cancel, a held direction across Target entry then a fresh direction,
  mapped pad buttons, row clicks, right-click and a mouse release after a keyboard page
  change. Injected Godot events cover the embedded viewport. Physical picking stays with
  [#2434](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434).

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

For a multi-page Drop result, append 24 repetitions of a newline and `x` to the
`Medical Herb` name in a disposable copy of the authored Drop package. Use English,
1920×1080 and 20 characters per second. Page through the item and confirmation menus
before committing. Confirm once to reveal the result and again to page. Compare
`discard.panel` with the visible action bar after drawing the first frame of the final
page. Expect positive scroll, unchanged token and revision, `moreBelow=false` and
**Continue**. Only the next Confirm returns to ActionChoice. The next result starts at
scroll zero. This forced overflow makes no claim about normal item names.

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

## Entry, round and appearance

Select a start from the [lifecycle cases](../evidence/development-verification-records.md#ordinary-host-lifecycle-observation).
[The lifecycle observer](../../game/probes/engine_host_lifecycle_observation.gd) takes
`SF2_HOST_LIFECYCLE_CASE` and the authored package through the ordinary host. Set
`SF2_EXPLORATION_OBSERVATION_OUTPUT` for its receipt. Observe field-owned waits and visible
mount separately from legal control. Record each scene, wait and input owner before fresh
Movement. A standalone terminal start retains its result and rejects battle input.

For the reading roles use the [native launcher](field-programs.md#field-reader-reading-sizes-2457)
with editable format-1 preferences and ordinary bindings. Run
[`engine_active_hints_observation.gd`](../../game/probes/engine_active_hints_observation.gd)
at 1920×1080 with `SF2_VIEWPORT_OUTPUT` and an `issue2457-*` namespace.

| `SF2_HINT_CASE` | Authored package and actual input | Checkpoint |
| --- | --- | --- |
| `reading-appearance` | English [hidden-spawns.json](../../content/authored/hidden-spawns.json). Cross the left range boundary, restore the column with legal Right inputs, then Up, Confirm, Stay. | The movement menu owns the refusal. The two appearance notices own their body text and hide commands until release. Open Main and Back during round two. |
| `reading-return` | Simplified Chinese [leader-cleanup.json](../../content/authored/leader-cleanup.json). Talk, read the arrival, and attack `enemy` with the leader as the fixture allows. Read the actual action and victory program. | Measure the return footer, including separate body and mapped hint regions. Then fresh Left moves and dismisses the notice. |

Verify shaped glyph bounds, same-session handoff and ordinary Quit.
[Appearance and return records](../evidence/development-verification-records.md#battle-feedback-reading-observations-2457).

### Mounted stop observation

Use the same native launcher with
[`engine_story_dialogue_observation.gd`](../../game/probes/engine_story_dialogue_observation.gd),
`SF2_VIEWPORT_CASE=reader-battle-failure`, `SF2_VIEWPORT_OUTPUT`,
`--rendering-method gl_compatibility --max-fps 120` and `--authored-package`. In an ignored copy
of [hidden-spawns.json](../../content/authored/hidden-spawns.json), override the leader's
`start.actors` position to (2,3). Set the encounter's `initialization.regionProgram` to
`authored` and `regionPrograms` to `[{"region":0,"playedFlag":386,"program":"region"}]`.
Add a `battleStory.texts` row with id 1 and “The patrol has reached the practice court.”
Add a `battleStory.programs` row with id `region` and these instructions.

```json
[
  {"op":"show-text","mode":"single","speaker":null,"text":1},
  {"op":"reset-party-battle-stats"},
  {"op":"end"}
]
```

Acknowledge the initial text to stop the mounted round program on `battle-program-instruction`.
Read the body-role `BattleFeedback/Help` diagnostic, hidden decision/auxiliary surfaces, and
unchanged session, revision, sequence, round, cursor, selection and flags after Confirm, X
and Right. Use ordinary Menu → Quit.
[Retained mounted stop](../evidence/development-verification-records.md#mounted-stop-reading-observation-2457).

## Action playback observations

Use the [direct production observer](../godot/battle-interaction-baseline.md#direct-production-reproduction)
with `battle`, `area` or `aura` as appropriate. Check current actor, displayed participant,
live HP/MP and message token through physical attack, friendly recovery and multi-target
switches. Read art/board visibility, mounted card bounds and reader fit separately.
For paused close-up resize use
[`engine_battle_cursor_observation.gd`](../../game/probes/engine_battle_cursor_observation.gd),
`SF2_CURSOR_CLOSEUP_ONLY=1`, `SF2_INSPECTION_ROUTE=keyboard`, `SF2_VIEWPORT_OUTPUT` and
the [versioned private Battle01 selection and controlled start](../godot/battle-ui-composition.md#reproduce-slice-1).
Compare the held token before and after cover, then deliver its actual remaining input.

Compare default and suppressed playback using the
[settled Speed caller](../godot/host-ui.md#battle-speed). Use the same controlled attack and
read the actual phase sequence. The eligible damage and coin waits each acknowledge once
with no mounted text. Check required attack, death and EXP readers and compare HP, EXP,
gold and next legal turn. The legacy Options driver, draft/cold restore and paired result
remain pinned in the [Speed observation](../evidence/development-verification-records.md#battle-speed-and-message-observation).

The [earlier E1-based map visibility script](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b2132c0d5de9658c48cbad1ebd1d2cc81c4bebef/remake/game/probes/engine_battle_scene_visibility_observation.gd)
and private HEAL comparison belong to the
[versioned playback records](../evidence/development-verification-records.md#production-playback-and-result-observations).

<a id="battle-animation-settings"></a>

### Full-screen battle playback

Use the [public launcher](#launch-and-read-the-active-page) with
[`engine_battle_animation_setting_observation.gd`](../../game/probes/engine_battle_animation_setting_observation.gd)
and [progression-outcome-victory.json](../../content/authored/progression-outcome-victory.json).
Set `SF2_OBSERVATION_EXPECT_POLICY=sf2`, a fresh `SF2_EXPLORATION_OBSERVATION_OUTPUT`,
an isolated `SF2_SAVE_ROOT` and a fresh `SF2_SAVE_NAMESPACE` starting with `issue3122-`.
Seed `<root>/<namespace>/sf2-preferences/input.json` with this disposable fixture.

```json
{"formatVersion":1,"language":"en","runInBackground":true,"musicVolume":38,"reducedFlash":true,"battleAnimations":false}
```

- With `SF2_OBSERVATION_EXPECT_OUTCOME=victory`, run once with ordinary preferences and once
  with the file as a read-only `--input-settings` override. Check Gameplay aids, navigation
  between guidance and Hold speed, and byte preservation on Cancel. The fresh host uses
  the [progression observer](../../game/probes/engine_progression_outcome_observation.gd).
  Check full-screen action, reaction and reward with the board hidden, Leader's +49 at
  148 EXP, level 2 with 48 EXP, ordered settlement and one step west after the return.
- With `SF2_OBSERVATION_EXPECT_OUTCOME=settings`, omit the override. Try `zh-CN`, a legacy
  true value and a file without the key. Reset the page, restore background playback and
  Apply. Check that the saved file omits the retired key and retains language and volume.
  Relaunch with a copy of that file in a fresh namespace to verify cold load.
- In [Design Preview](../../game/probes/previews/README.md#full-screen-battle), check BLAZE 2,
  both Magic samples, HP & EXP and Fairy Woods. Reset each during playback and check the
  initial actor. F4 returns to Battle. The selector has no window or map feedback samples.

The [three-way comparison and map feedback recipes](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/819fc1c05bfa1d6cc08d27b587a23025bf93e180/remake/docs/verification/battle-ui.md#battle-close-up-comparison)
belong to that revision. The [earlier records](../evidence/development-verification-records.md#battle-animation-setting-observations-2439)
retain their original limits and failures.

## Campaign Prism lasers

Use the [controlled launch](../development-and-verification.md#locked-net-workflow) and a
disposable Debug profile with the selected campaign, original crossing, no Mods, instant text
and full-screen battles. Start each pair independently with controlled Normal 0, seeds 123/456
and only Bowie active at level 30 with DEF and AGI 100. Keep all enemies and the campaign
loadouts. Use the [Title probe](../../game/probes/PreVoyageLocalizationObservation.cs) in a
disposable source copy. For 43 and 00 take the initialized roster as in the
[Guard](../../tests/Sf2.Remake.Engine.Tests/Battle43ContentTests.cs) and
[Flower](../../tests/Sf2.Remake.Engine.Tests/Battle00ContentTests.cs) cases, keeping reserves
absent. Set the starting cell and seeds before mounting. All living units on the board
start with zero status. Confirm the destination and choose Stay on both visits.

| Battle | Language and graphics | Bowie at entry | Trigger | Control | Expected shooter and ray |
| --- | --- | --- | --- | --- | --- |
| [36](../evidence/mid-late-showcase-e2e.md#battle36-prism-flowers) | Simplified Chinese, Original | (19,5), 80 HP | Left ×4 to (15,5) | Stay at entry | 134 north from (15,20) |
| [43](../application/battle43-zeon.md#the-guards-line-and-arch-demons-spell) | Simplified Chinese, Original | (12,10), 120 HP | Up to (12,9) | Stay at entry | 132 east from (7,9) |
| [00](../application/battle00-bonus.md#player-input) | English, HD | (11,21), 120 HP | Up to (11,20) | Stay at entry | 138 east from (5,20) |

Follow the automatic decision and damage draws through `scene-prepared`. Check that Initialize
advances and the announcement waits for Confirm. Observe the [close-up](../godot/battle-scenes.md#authored-prism-laser)
canvas and the same ActionAnimation token through charge, visible beam and settle. Compare
each target and HP change with the prepared order and acknowledge each result separately.
Require End to retire the shot. The controls must reach the next turn without a shot.
Check host errors throughout. In 43 also repeat the trigger with 200 HP to survive later
attacks. At the next player turn open Bowie's Main menu and return to Movement.

**Confirmed** on the [selected campaign](../content/metadata/selection.json) with Godot
4.7.2 Mono Debug, 1920×1080, Dummy audio and ordinary Debug commands. The probe observed
session events and the live presenter. Each animation token held through all three stages.
All three controls returned to the round-two menu and back without laser damage draws.

| Battle | Initialize → animation → End tokens | HP changes in result order | Next input |
| --- | --- | --- | --- |
| 36 | 209 → 214 → 278 | Bowie 78 → 65, Dragonewt 60 → 44 | Round 2 Main and Back |
| 43 | 131 → 136 → 262 | Bowie 65 → 53, Horseman 67 → 54, Demon Master 73 → 61, Arch Demon 99 → 85 | Later Flame Breath defeated Bowie. The standalone start lacked a defeat route (`outcome-route`). |
| 43, 200 HP | 131 → 136 → 262 | Bowie 145 → 133, same three enemy results | Round 2 Main and Back at 63 HP |
| 00 | 161 → 166 → 199 | Bowie 120 → 104 | Round 2 Main and Back at 100 HP |

For the [status regression](../../tests/Sf2.Remake.Engine.Tests/PrismLaserCampaignTests.cs)
repeat the 00 trigger with only Bowie's initial status changed to BOOST `0x3000`.
**Confirmed** with the generated queue and the same seeds. After Stay, `0x2000` persisted
through two shots by slot 138. Animation token 167 preceded 16 damage to Bowie. On the next round
token 623 preceded Bowie taking 14 and Willard taking 12. Each shot ended and committed.
The next Confirm opened Main in round three at 71 HP and Back returned to Movement.

The first launch used an undersized client and timed out before battle. An observer waiting
only for round two timed out after player control returned in round three. Some runs,
including controls, warned of ObjectDB leaks at exit. Cause **Unknown**. These short starts
do not establish connected arrival, physical input, export behavior or original visual fidelity.

## Authored fallback projections

Use the [native launcher](field-programs.md#field-reader-reading-sizes-2457) with disposable
format-1 preferences, instant text and `runInBackground=true`.
Pass the fixture with `--authored-package`. Measure the actual focused Windows client and viewport
together. For Aura and Prism set
`SF2_FALLBACK_READING=1` and `SF2_EXPLORATION_OBSERVATION_OUTPUT`. For board and icons set
`SF2_VIEWPORT_OUTPUT`.

| Case | Setup and observer | Required boundary |
| --- | --- | --- |
| Aura | English, 1600×900. [aura-healing.json](../../content/authored/aura-healing.json), [Aura observer](../../game/probes/engine_aura_observation.gd). | Confirm Main, H opens Magic once, choose the fourth row and select the target. Exercise X back and reselect. Read the caption, ordered recipients, cost and next movement. |
| Prism | Simplified Chinese, 1920×1080. [prism-laser.json](../../content/authored/prism-laser.json), [Prism observer](../../game/probes/engine_prism_laser_observation.gd). | Stay off-ray for one round, then move the allies onto it and Stay. Hold the announcement over resize, inspect the first resized frame and read charge/fire/settle, deaths and next control. |
| Board | English, 1920×1080. In an ignored [battle-search.json](../../content/authored/battle-search.json) copy move Receiver to (2,2). [Viewport observer](../../game/probes/engine_world_viewport_observation.gd), `SF2_VIEWPORT_CASE=fallback-board`. | Apply Simplified Chinese. Read separate chest and actor glyphs and facing. X into Cursor, inspect Champion then Receiver with Right and Confirm, Back to each cell and fresh Up after closing Cursor. |
| Field icons | English, 1920×1080. In an ignored [localization-pilot.json](../../content/authored/localization-pilot.json) copy remove the start program, give `medic-a` HP70, no status and item words 0 and 113. Add only the item-0 normal/selected pair to `world.presentation.identityIcons` with valid synthetic 16×24 RGBA8 rasters. Same viewport observer with `SF2_VIEWPORT_CASE=fallback-icons`. | E opens Member, X backs out, Apply through the host, then reopen Member. Check item 0 texture, item 113 warning, stable field identity and usable Back. |

The [DesignPreview entry](../../game/probes/previews/README.md#run-from-the-repository-root)
accepts `-- --inspect --authored-package <absolute adjacent fixture>`. Read the mounted
`ProductionViewport/GameRoot` with the same Cursor/Full/Back/fresh movement sequence.
The [accepted #2562 tree](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/2a3952b1908d7e77302f99646f90c9e6b21a3237/remake/docs/godot/battle-ui-composition.md#reproduce-the-fallback-text-and-return)
retains the historical dual-size and earlier navigation recipe.
[Completed passes, failures and limits](../evidence/development-verification-records.md#authored-fallback-reading-observations-2457).

## Outcomes and usable return

Use `victory` or `defeat` in the
[direct production observer](../godot/battle-interaction-baseline.md#direct-production-reproduction)
with the corresponding authored progression package. Follow actual field entry, before text and
Attack or Stay. Read delivered death, reward, growth and outcome where reached. Require retired
battle chrome and a fresh field step. For the production policy and resource trace, use the
[progression/outcome witness](battles.md#replaceable-progression-and-outcome-observation) with its
ordinary `sf2` policy. For retreat use the [Battle02 EGRESS / Angel Wing routes](field-programs.md#battle02-outcomes-and-retry)
for free pre-commit Back, paid MP or item once, closure and field retry. A terminal-only result is
covered separately by the [lifecycle observer](#entry-round-and-appearance).

Use [F4 recovery and F9 outcomes](../../game/probes/previews/README.md#run-from-the-repository-root)
in the public preview. F4 MEND reaches real recovery. F9 selects authored Victory, Defeat or
Retreat with `--results`, `--defeat` or `--retreat`. Take the corresponding actual Attack, Stay or
Magic → EGRESS through ordinary input. Read and complete each wait before stepping on the field.
[Production outcome records](../evidence/development-verification-records.md#production-playback-and-result-observations).

## Current-round HUD

Use the [battle UI launch](#launch-and-read-the-active-page) with
[`engine_battle_round_order_observation.gd`](../../game/probes/engine_battle_round_order_observation.gd)
and unmodified [attack-spells.json](../../content/authored/attack-spells.json). Set
`SF2_VIEWPORT_OUTPUT` and `SF2_INSPECTION_ROUTE=keyboard` or `pad` with matching bindings.
The observer starts at 1920×1080, enters free inspection, checks hover and Back, moves and
samples the 1600×900 command, Target and delivery phases. Require no RoundOrder node or
layout slot and check remaining focus and card regions. For the preview branch pass `--battle`
after the user-argument separator in place of the package and settings.
[Historical display and withdrawal](../evidence/development-verification-records.md#current-round-display-observations).
