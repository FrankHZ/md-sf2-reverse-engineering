# Battle UI composition

[Issue #2064](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2064) accepted the
**High** rigor design. Several presenters consumed the same battle decision independently, and
misrouted input could commit an action. [Issue #2079](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2079)
implements phase visibility, board marks, decision layout and geometry-only close-up resize.
[Issue #2080](#fresh-target-input-and-direct-stay) delivers fresh target navigation and direct Stay.
[Issue #2090](#vertical-battle-main-2090) restores the vertical Main command list.
The [feature trace](battle-interaction-baseline.md#one-player-decision-from-entry-through-return)
records current behavior. [#1456](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1456)
owns the player's review of the composed experience.

## Scope agreement

Use the mounted battle presenters and existing canvas, input, movement, action, transaction and
save contracts. The session publishes the active phase, and the battle presenter owns the local
command focus and decision projection. The map owns spatial marks. Command controls measure their
hit rectangles, and inspection owns its read-only local focus. Short controlled input routes supply
native acceptance. The implementation handoff tracks the delivered inspection movement, roster,
spell descriptions and the deferred current-round display. Original-game evidence and
intentional remake features retain their separate provenance.

**Confirmed, pre-#2079 remake source.** The acting bracket, target cursor or rectangle and
inspection cursor had independent lifetimes. Main and the child lists could paint action reach
while the acting bracket was still visible. Inspection subpages retained a visible board cursor.
The origin of each line in the [player report](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1616#issuecomment-7085667332)
remains **Unknown**.

## Phase, focus and return

Host cover has precedence for input. Next come authoritative continuation, outcome and failure
states, then the active inspection page, then the live player selection and command page. Player
preview/undo delivery belongs to Movement until it completes. `TargetChoice` and `CommitReady`
share the same target page. Only a legal control or presentation state can supply its corresponding focus. Derive this
on transitions and refreshes, including refusal, settings, resize, restoration and battle exit.
Visibility and hit testing change together.

| Phase | Sole primary focus | Allowed support | Input and exit |
| --- | --- | --- | --- |
| Battle entry, round program or appearance | Current scene, or the current message when it needs acknowledgement | Board and authored motion when delivery owns them | Existing continuation. Decision cards, command hints and board selection marks are hidden. |
| Enemy action, close-up, field notice/death, result or battle exit | Actual delivered action or current message/return prompt | Playback cards for the actual participants, message reader, board only when owned by the continuation | Existing completion token and acknowledgement. All decision surfaces and board marks retire. Rebuild from live control after delivery. Field return uses field chrome. A failure shows once at its owning view. |
| Host Menu, Save, Speed or recovery cover | Host/modal's current choice or reader | Only the permitted covered backdrop | Suspend battle gestures, holds and pacing using existing ownership. Restore the same eligible caller, with its current layout and fresh input after release. A resize while covered may recompute geometry. |

See [Movement and the command pages](#movement-preview-and-undo) and
[read-only inspection](#read-only-inspection-and-the-member-view) for decision-specific focus,
availability and returns.

### Decision and inspection reading sizes (#2457)

Use the [fixed reading roles](ui-design-language.md#fixed-reading-sizes) for command captions,
cards, map and unit data, descriptions and mapped instructions. The [reading-size method](../verification/battle-ui.md#reading-sizes)
and [retained #2560 observations](../evidence/development-verification-records.md#battle-decision-reading-size-observations-2457)
cover the decision and inspection callers.

### Shared feedback reading sizes (#2457)

**High rigor.** The battle's shared `ContextHint` receives body copy at 36.
This applies to the authored appearance and the global
feedback mounted outside command-owned failure, inspection, and auxiliary readers. The
existing outcome, refusal, appearance phase and completion token still determine visibility.
Its frame measures the actual mounted notice. The [field footer](field-and-shop.md#field-guidance-and-shared-footer-2457)
handles return copy when the field takes over.

Use the locked Debug adapter, Dummy audio and the
[same native run isolation](field-and-shop.md#field-guidance-and-shared-footer-2457). Set
`SF2_VIEWPORT_OUTPUT` to a fresh ignored receipt and `SF2_HINT_CASE` to the case below. Launch
`res://probes/engine_active_hints_observation.gd` with the `--authored-package` user option and
the corresponding tracked package.

| Case | Fixture and input boundary |
| --- | --- |
| `reading-appearance` | [hidden-spawns.json](../../content/authored/hidden-spawns.json), English. Cross the left movement boundary, use Right to restore the original column, then Up, Confirm and Stay. Read the two authored appearances. Open and close the next turn's action list. |
| `reading-return` | [leader-cleanup.json](../../content/authored/leader-cleanup.json), Simplified Chinese. Talk to the ferry operator, read the arrival and use the fixture's gate attack from the first leader turn. Select `enemy` and acknowledge playback and the victory program. Read the return notice before a fresh Left step. |

**Confirmed, bounded native.** The appearance route continued after the
[decision-owned refusal](../evidence/development-verification-records.md#battle-menu-preview-and-target-observation-records).
Returner and Hidden each had their own 36-unit, one-line notice in a 1440×77 frame.
Round two allowed fresh Confirm into the action list and Back to Movement. Ordinary Quit
completed.

The initial return case used Stay and hit its deadline. The follow-up used the
[fixture's gate attack](../evidence/development-verification-records.md#leader-cleanup-authored-observation)
and completed the victory program in the same session. At 1920×1080 client and viewport the
1440×120 footer contained the Simplified Chinese victory notice at 36, acceleration at 29,
Adventure binding at 29 and title at 36. All shaped glyph rectangles fit. The two copy rows
were disjoint and clear of the shortcut. Fresh Left moved the traveler one cell, dismissed
the notice and left ordinary Quit available. The additional dialogue status row did not mount
during this route.

A visible global battle failure was outside the appearance and return runs. The
[stopped battle run below](#mounted-global-battle-failure-2457) covers it separately.
The legacy appearance observer selects its expected size from the installed preference.
Its full animation and focus route and sustained human reading remain **Unknown**.

#### Mounted global battle failure (#2457)

Use an ignored copy of [hidden-spawns.json](../../content/authored/hidden-spawns.json) and the
[field reader native launcher](../verification/field-programs.md#field-reader-reading-sizes-2457).
Set the leader's `start.actors` position override to (2,3). Set the encounter's
`initialization.regionProgram` to `authored`, and its `regionPrograms` to
`[{"region":0,"playedFlag":386,"program":"region"}]`. Add `battleStory` with a `texts` row
for id 1 and text “The patrol has reached the practice court.” Add a `programs` row with id
`region` and these instructions:

```json
[
  {"op":"show-text","mode":"single","speaker":null,"text":1},
  {"op":"reset-party-battle-stats"},
  {"op":"end"}
]
```

Use `engine_story_dialogue_observation.gd`, `SF2_VIEWPORT_CASE=reader-battle-failure`,
`--rendering-method gl_compatibility --max-fps 120` and the authored package option.
The initial region text wait admits through the ordinary startup
reader and mounts the battle. Confirm the real text to reach the region runner's unsupported
instruction. The fault occurs after mount, where `BattleFeedback` owns it.

**Confirmed, bounded native.** `battle-01` used Godot 4.7.2 .NET at 192 DPI, with a
1920×1080 Windows client and matching viewport. The battle stayed in the same session and
stopped at round zero with `UnsupportedCapability: battle-program-instruction`. The mounted
`BattleFeedback/Help` label showed the recovery notice and diagnostic at 36. Three shaped
lines fit inside the 1440×189 frame. The command menu, auxiliary reader and their hints
were hidden. Confirm, X and Right preserved the failure, revision, observation sequence,
round, queue cursor, selection and flags. The visible persistent Menu reached ordinary
Quit and the process exited 0 with clean logs. This covers the global stopped feedback.
The [movement refusal above](#shared-feedback-reading-sizes-2457) remains menu-owned.

### Authored fallback reading sizes (#2457)

This High-rigor slice covers four mounted text consumers on authored or missing-art paths.
The Aura level and recovery target count, Prism Laser name and beam status,
battlefield chest and actor labels and the missing identity icon warning use the 36-unit body role.
Playback retains the 29-unit operation hint on the existing story reader.

Aura and Prism put their captions under `SceneUi` at the top of the diagram. The captions use
ordinary Labels in the game's logical UI space. The diagram still fits at the 256×224 scene
scale. Aura's raw phase enum and Prism's internal stage remain in the scene observation.
The caption uses localized copy. The existing message shows the action and target-specific
outcome, and the diagram still shows the recovery pulse or live laser stage. A caption retires
with its diagram.

Each authored actor marker uses a one-based number from the battle's complete deployment
order, with an arrow for facing. A number follows its existing physical slot through movement,
appearance and death. The Cursor inspection on that cell shows the actor's full name and
current and maximum HP. Confirm opens the same actor's Full details. Chest state follows its
existing flag, and each label uses its own cell. The shared identity icon draws its 36-unit
warning in the existing icon cell. The binding code and resource identity remain available in the icon
observation. The icon and its warning still ignore pointer input. A successful binding uses the
existing texture slot and draw path in both battle and field callers.

#### Reproduce the fallback text and return

Use the [native Windows isolation](#decision-and-inspection-reading-sizes-2457) with the locked
Debug adapter and one disposable namespace per case. Write version-1 preferences to
`<save root>/<namespace>/sf2-preferences/input.json` with `runInBackground=true`,
`textMode=instant` and `battleAnimations=true`. Use regular preferences storage for the Apply
cases. Pair Godot's window PID, HWND and viewport with a per-monitor-DPI-aware client rectangle
from the same native window.

| Case | Start and observer |
| --- | --- |
| Aura | English, On, 1600×900, [`aura-healing.json`](../../content/authored/aura-healing.json). Set `SF2_FALLBACK_READING=1` and `SF2_EXPLORATION_OBSERVATION_OUTPUT`. Run [the Aura observer](../../game/probes/engine_aura_observation.gd). Confirm Main, open Magic with H, choose the fourth row and Confirm. X backs out from the target. Confirm the same row and its target, then read each received result. |
| Prism | Simplified Chinese, 1920×1080, [`prism-laser.json`](../../content/authored/prism-laser.json). Use the same environment with [the Prism observer](../../game/probes/engine_prism_laser_observation.gd). Stay off the ray for one round, move both allies onto the ray and Stay. At the action announcement the observer resizes to the near-4K client and samples the first frame at the held token before acknowledging it. |
| Authored board | English, 1920×1080. In an ignored copy of [`battle-search.json`](../../content/authored/battle-search.json), move Receiver from (5, 2) to (2, 2) to sample adjacent actors. Set `SF2_VIEWPORT_CASE=fallback-board` and `SF2_VIEWPORT_OUTPUT`. Run [the viewport observer](../../game/probes/engine_world_viewport_observation.gd). Apply Simplified Chinese, read the three numbers and four chests, then use X, Right and Confirm to inspect Champion and Receiver. Back out and move Up. |
| Authored board in the design demo | Start the [production design demo](../../game/probes/previews/README.md#run-from-the-repository-root) at `res://probes/previews/DesignPreview.tscn -- --inspect --authored-package <absolute path to the adjacent fixture>`. Use the default Simplified Chinese at 1920×1080. The F8 entry opens Champion's Cursor. Press Enter and X, then Right to Receiver, Enter and X. Press X again to leave Cursor and Up to move. Read the mounted `ProductionViewport/GameRoot` and its battle observation at each step. |
| Field icon binding | English, 1920×1080, with the [viewport observer](../../game/probes/engine_world_viewport_observation.gd) and `SF2_VIEWPORT_CASE=fallback-icons`. Use an ignored copy of [`localization-pilot.json`](../../content/authored/localization-pilot.json). Remove the start program, start `medic-a` at HP 70 with no status and give the actor item words 0 and 113. Add only the item-0 normal/selected pair to `world.presentation.identityIcons` using valid synthetic 16×24 RGBA8 rasters. Open Member with E, Back with X, Apply via the host Menu and reopen Member. The supplied pair draws through the ordinary texture path while the absent item-113 pair mounts the real warning. |

**Confirmed, build and parse.** Locked Debug and Release builds passed. The Aura, Prism, world
viewport and battle scene visibility scripts parsed with the pinned Godot Mono editor.

**Confirmed, bounded Windows clients at 192 DPI.** English Aura at 1600×900 used a
1920×1080 viewport. The mounted caption read “Aura 4 · Recipients: 6” at 36 and
the separate Confirm hint measured 29. The caster paid 20 MP once. All six recipients
received the ordered target-specific result, and the next actor accepted a fresh move.
Chinese Prism held the action announcement's token and revision from 1920×1080 to
3560×2089. The first resized frame used a 3560×2089 viewport, 36-unit caption and
29-unit Confirm hint. The charge, fire and settle captions fit, field death delivered,
and the returned leader accepted movement. The Prism run exited 0 with an empty error log.

Two earlier Aura attempts stopped before spell submission. The first used the obsolete
repeated-H route. The second stopped at the Magic offer checkpoint with a changed preview,
still in Movement. The third passed the action and typography checks and exited 1 on the
legacy simulated focus-suspension assertion under `runInBackground=true`. The typography
route retains the hidden-view hold check. The separate non-typography route retains the
legacy simulated focus check.

The first board run exposed a clipping failure at the map's bottom and crowded the chest below
Champion. The adjacent-actor run used the compact numbers. At a 1920×1080 client and viewport,
Apply changed all four closed chest labels from English 20 to Simplified Chinese 36. All three
number glyphs stayed in their own cells, had distinct identities and drew the expected facing.
Champion and Chest 700 had disjoint glyph bounds and the Reserve marker fit at the bottom of
the board. The Cursor receipt shows Champion and 200/200 HP at the correct cell. The run
exited 1 because the observer compared a JSON float coordinate dictionary to an integer
dictionary. The observer now normalizes coordinates.

The design demo ran the same adjacent fixture through F8's production `Main.tscn` at a
1920×1080 Windows client and a 1920×1080 production viewport. In that earlier On layout, the four
chest labels and all three numbered actors fit their own cells at 36 with disjoint glyph
bounds. All three actors drew their expected facing arrows. Cursor and Full both
showed Champion at (1, 2) with 200/200 HP and Receiver at (2, 2) with 100/200 HP. X from
each Full view restored its original cell. X from Cursor retained Champion's turn and
preview at (1, 2). A fresh Up reached (1, 1) in the same turn without a session failure.
The demo exited 0 with an empty error log. Human reading comfort and physical-device
review remain **Unknown**.

At 1920×1080, the field Member receipt measured the real missing item-113 warning at 40
Off and 36 On inside its 48×72 cell. Item 0 drew its registered Original texture in both
visits, with the same field session, map, player position, party, gold and item custody
after Apply. Back restored field input. The earlier field run reached the 40-unit warning
and normal texture, then exited 1 after Apply because it required the ordinary field
revision to stay fixed. The completed run recorded revisions 8 and 13. Both Prism and
the completed field run exited with empty runtime error logs.

### Battle animations setting (#2439)

**Standard rigor.** The [host preference](host-ui.md#battle-animations) extends the
existing action presenter and completion protocol. Animation selection is latched
at the start of the action scene and retained through target changes, chained
strikes, counters and the final return. A new action uses the applied value.

With animations off, the board stays visible with the existing participant cards
and reader. The presenter skips the close-up backdrop, sprites, effect textures,
slides, and music transitions. Its BattleLoad, Gesture and SoundFade receipts
still go through the ordinary continuation for their current tokens. Healing
retains its logical simulation steps and message delivery or timed-input gates.
Finite status notices retain their reading time. The existing hit/coin message
preference still applies. Result, death, item, EXP, growth and gold messages use
the current reader and its input rules.

Board movement, field death, after-turn notices and battle story programs keep
their existing delivery owners. The action leaves the current battlefield music
playing and retains result sounds on the existing battle-effects bus. The
Application reducer continues to own all rule effects and outcome handoffs.

#### Verify the action and field return

Use the [debug launcher](../verification/debug-port.md#development-default) and two
fresh run directories with silent background playback. Copy
[`attack-spells.json`](../../content/authored/attack-spells.json) to ignored
scratch. Keep its seeds and placements except for these controlled inputs.

- Place Mage at (3,2) and Guard at (2,2). Start Mage at 20 HP and 0 EXP, Center at
  11 HP, and Wing at 6 HP. Give Guard item word 0 and add the Practice Leaf
  definition from [`localization-pilot.json`](../../content/authored/localization-pilot.json).
- Set Center, Wing and Reserve to the `stay` strategy. Retain Reserve so the
  battle returns to a player decision and can exit through Menu → Quit.
- Launch each copy with `debug_dev.py --scenario <copy> --settings <prefs>`.
  Use format version 1 with `battleAnimations: false` in one preferences file and
  omit the field in the other. Use the same package in both processes.
- From round 1, attack Center with Mage, use Guard's Practice Leaf on Mage, then
  cast BLAZE 2 at Center on Mage's next turn. At each action wait, read
  `observe scene` and acknowledge only the current readable message. At the next
  player decision, compare vitals, statuses, inventory, EXP, kills and gold
  from `observe state` and `observe scene`.

**Confirmed in both native modes.** Mage dealt 5 damage and earned 8 EXP.
Practice Leaf restored 10 HP and consumed one item. BLAZE 2 spent 6 MP,
defeated Wing then Center, and brought Mage to 57 EXP and the party to 114 gold.
Field death kept the board visible and control returned to Guard. During the
action messages, the disabled mode showed the board, participant cards and
reader with zero close-up textures and a hidden art canvas. The legacy preference
selected the enabled mode. The first pilot used 99 EXP for Mage and the authored
fixture refused the resulting unbound level-up. The paired run used the legal
0 EXP start.

The [connected outcome witness](../../game/probes/engine_battle_animation_setting_observation.gd)
uses the production preference store and the public
[`progression-outcome-victory.json`](../../content/authored/progression-outcome-victory.json).
Seed a fresh external `SF2_SAVE_ROOT` with `SF2_SAVE_NAMESPACE=issue2439-settings`
and `sf2-preferences/input.json` containing
`{"formatVersion":1,"runInBackground":true}` in that namespace. Set
`SF2_OBSERVATION_EXPECT_OUTCOME=victory`, `SF2_OBSERVATION_EXPECT_POLICY=sf2`
and `SF2_EXPLORATION_OBSERVATION_OUTPUT` to a fresh path. Use the locked Debug
build and this Godot command from the checkout after loading `local/private-inputs.ps1`.

```powershell
$package = (Resolve-Path -LiteralPath remake/content/authored/progression-outcome-victory.json).Path
& $env:GODOT_BIN --headless --path remake/game --audio-driver Dummy --max-fps 120 `
    --quit-after 6600 --script res://probes/engine_battle_animation_setting_observation.gd `
    -- --authored-package $package
```

**Confirmed in the connected outcome witness.** The ordinary Settings draft
toggles Off, Cancel preserves the legacy file, Apply persists Off, and the
Gameplay aids reset stages and persists On. A fresh host reads the reapplied
Off value. Holding Confirm through the first acknowledgement leaves the result
at its next reading boundary. The same session delivers the before-battle and
victory dialogue, a 49 EXP award and one level-up, a kill and 11 gold, the
authored join, and one field return. A fresh direction moves after the return.
The first invocation selected the legacy witness's `authored` expectations for
the production `sf2` rules and exited 1. Its receipt is retained. The corrected
`sf2` invocation exited 0 with no failed assertions or Godot errors.

#### Verify a counter, timed healing, and active status

Copy [`silence-watch.json`](../../content/authored/silence-watch.json) to ignored
scratch. Move Smoke to (3,1), set its strategy to `stay` and initial MP to 0,
and append DISPEL 1 to Mage's spell list. The starts were checked using ordinary
managed session commands before launching Godot.

| Witness | Controlled inputs | Ordinary actions |
| --- | --- | --- |
| `compact-reactions` | Mage starts at 20 HP. Main seed `0x000e1234`. Keep the fixture's agility and extra-action settings. | Mage attacks Smoke. Read both hit results and continue to Priest's Movement. |
| `compact-heal-return` | Mage starts at 18 HP and agility 60. Priest has agility 100. Set Smoke's `extraRoundAction` to false. Main seed `0x00001234`. | Priest casts HEAL 1 on Mage. Confirm the cast, recovery and EXP. From Mage's Movement, open Main, cancel and quit. |
| `compact-dispel` | Use the same 18 HP start and seed with Mage at agility 100 and Priest at 60. Smoke has no extra action. | Mage casts DISPEL 1 on Smoke as the first action. Confirm the cast, silence and EXP. From Priest's Movement, open Main, cancel and quit. |
| `compact-heal-status` | Mage starts at 18 HP and agility 60. Priest has agility 100. Set Smoke's `extraRoundAction` to false. Main seed `0x00001234`. | Priest casts HEAL 1 on Mage. At the action's timed input, press Wait, send a held-key echo, release, press Wait again, then Confirm. Read and Confirm recovery. At Mage's next decision cast DISPEL 1 on Smoke, read the status result and continue to Priest's next movement. |

Use the same Godot command as the connected outcome witness with the selected
scratch package, a fresh output and save root, and
`SF2_OBSERVATION_EXPECT_OUTCOME` from the table. Copy a preference file with
`battleAnimations: false` saved by Apply into the new namespace. Launch with
ordinary preference-store selection.

**Confirmed.** A fresh Godot process used stored Off. Compact displayed
`Smoke takes 5 damage.`, `Smoke counterattacks.` and `Mage takes 2 damage.`.
The actual receipt ends at Priest's Movement with one HP write per hit and
one action commit for Mage. A separate cold launch displayed the HEAL action
and `Recovery for Mage: 12 HP.` at their timed-input boundaries. Wait,
held echo, release and fresh Wait left the same action token with counts
65, 64, 64 and 63. The receipt records one MP write from 20 to 17 and one
HP write from 18 to 30.

The first added launch failed to parse a multiline lambda. The next launch's
counter receipt was red because the observer compared nested JSON floats
directly with integer expectations. Reading the raw receipt with numeric
normalization confirmed the counter and return above. The combined healing and status launch
timed out after collecting the HEAL results. Preserve all three results.

The combined observer also required pre-Confirm delivery at the EXP reader.
Only the healing action and recovery readers receive that delivery. A fresh
Confirm acknowledges EXP once its text is revealed and its last page is visible.
The combined receipt omitted its timeout phase, so the exact stall remains **Unknown**.

**Confirmed in the independent native starts.** With stored Off and instant English
text, all three readers per spell showed complete text over the board with zero
close-up textures. HEAL's action and recovery reached timed input. Priest spent
3 MP, Mage recovered 12 HP, and Priest gained 10 EXP. DISPEL showed
`Smoke is silenced.` after Mage paid 5 MP. Smoke's status changed from 0 to
`0x300`, and Mage gained 5 EXP. Each receipt contains one payment, target effect,
award and action commit. The next player opened Main with a fresh Confirm and
returned to Movement with Cancel. Both hosts exited through Menu → Quit.

Separate observations for a second hit, dodge, drop, defeat, private soundtrack
and Title Continue remain outside this evidence. The two independent starts
used the last two of ten allocated launches and added 4,953 receipt bytes within
the 8 MiB total, 3 GiB process peak and 1 GiB retained limits.

## Movement, preview and Undo

- **Callers / entry.** The current player-controlled actor enters Movement when battle delivery
  hands over input. Main Back can resume the confirmed preview on that same turn.
- **Regions & fields.** One cursor tracks the displayed actor through preview and undo. The
  [compact unit card](#readable-battle-status-cards), terrain reading, round context and mapped
  Movement hint accompany the board. The movement overlay distinguishes reachable tiles from
  legal destinations and uses the committed turn origin for its budget.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped direction or held direction | Movement owns input and the prior step has delivered | Request one legal preview step. A held direction can continue on arrival. | The preview stays provisional until a battle command commits it. |
| Confirm | Movement owns input and is settled | The session checks the actual stop. A legal stop opens Main, and a refusal stays on Movement. | Main Back resumes the preview if still in range. |
| Mapped Cancel | Movement owns input and is settled | Open inspection at the origin. From a provisional move, deliver the real Undo first. | Cursor Back resumes the same actor's Movement at the origin. |

- **States.** Friendly occupied cells can be traversable and still refuse Confirm as a stop.
  Move refusals leave the current decision in place. Delivery retains the Movement projection
  and fences new movement and command input. If a free loadout change made the stop exceed
  current Move, Main Back delivers the reverse preview path to the origin before Movement
  resumes with the new Move budget.
- **Status & evidence.** Implemented. **Confirmed** at the dispatcher, movement and input owners.
  [Dispatcher](../../src/Sf2.Remake.Application/Runtime/Battles/BattleCommandDispatcher.cs) ·
  [Navigation](../../game/src/Battles/BattleSessionView.Navigation.cs) ·
  [Movement and action observations](../verification/battle-ui.md#movement-and-action-return) ·
  [Observed preview return](../evidence/development-verification-records.md#battle-menu-preview-and-target-observation-records)

<a id="main-back-and-movement-reselection"></a>

### Main Back

The [Movement and Undo actions](#movement-preview-and-undo) own this return. **Confirmed, original
static evidence.** The original outer menu cancellation restores `BATTLE_ACTOR_X/Y`, rebuilds
the grid and branches to Movement. Immediate remake reselection at the retained legal preview
is the decision from #2153. Original input timing and presentation remain **Unknown**.
[Pinned original branch](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlefunctions/battlefunctions_2.asm#L145-L159)

## Vertical battle Main (#2090)

- **Callers / entry.** Confirm a legal Movement stop. The starting row is Attack when available,
  otherwise Stay or Search. Child and auxiliary Back paths preserve the preview and return
  to Main.
- **Regions & fields.** A framed vertical list shows Attack, Magic, Item and Stay/Search in
  order, with mounted command art where available and a localized caption on each row. The
  acting card and Land reading remain. The footer shows the focused command, consequence or
  refusal when present, active input hints, auxiliary shortcuts and Back.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Up/Down, pointer focus | Main owns input | Browse the four rows, with mapped wrap. A disabled row remains readable. | Focus alone preserves the stop. |
| Confirm, complete row click or mapped Attack/Spell/Item/Stay shortcut | The requested command is available | Attack enters Target. Magic and Item open their lists. The last row performs Stay or opens Search confirmation. | Child Back returns to Main. |
| Mapped Left/Right or reader wheel | Focused copy overflows | Scroll the reader at the same row. | Retain its reading offset on a cover/resume. |
| Mapped Equipment, Give or Discard shortcut | Main owns ActionChoice | Submit the corresponding entry request. The session can refuse at entry. | Each auxiliary page owns its Back path. |
| Mapped Cancel or complete right-click | Main owns input | Close Main. | Return to Movement as specified above. |

- **States.** Attack is available only for an enabled offer. A declined attack shows its reason
  and stays in Main. Magic and Item open even with empty or disabled offers. Border, padding and
  row gaps do not activate a command. A stale gesture after cover or resize is rejected.
- **Status & evidence.** Implemented. **Confirmed** at the presenter and bounded Main runs.
  [Command presenter](../../game/src/Battles/BattleCommandMenu.cs) ·
  [Command rows and reading](../verification/battle-ui.md#command-rows-and-reading)

## Magic levels

- **Callers / entry.** Main Magic or its mapped Spell shortcut opens the level list at the
  confirmed stop.
- **Regions & fields.** The acting card, terrain and round context stay. Rows show learned spell
  name, exact level, MP cost, availability and any mounted identity art. The selected row's
  bounded reader shows effect, target side, range, area, consequences and refusal when
  applicable. The shared formatter uses the exact spell level and installed language.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Up/Down or row pointer focus | A row exists | Browse and reveal the focused row. Wheel over the list scrolls it. | The newly focused level starts reading at the top. |
| Confirm or complete row click | That level's offer is enabled | Select the spell and open Target. The presenter chooses an initial eligible candidate if present. | Target Back restores this level and its description. |
| Mapped Left/Right or reader wheel | The description overflows | Scroll within the selected description. | Focus stays on the same level. |
| Mapped Cancel or complete right-click | Magic owns input | Close Magic. | Return to Main at Magic. |

- **States.** The list can be empty. Unavailable levels remain readable. The reader identifies
  insufficient MP and unbound effects and explains paid suppression for admitted silenced casts.
  Self and all-allies offers use their own center choice. EGRESS uses the admitted retreat
  offer, including while silenced. Field Magic has [its own caller, offers and payment](field-and-shop.md#field-magic-levels-and-targets).
- **Status & evidence.** Implemented. **Confirmed** for the named battle and field contexts.
  [Battle offers](../../src/Sf2.Remake.Application/Runtime/Battles/BattleChoices.cs) ·
  [Localized descriptions](../../game/src/Localization/SpellDescriptions.cs) ·
  [Spell reading method](../verification/battle-ui.md#command-rows-and-reading)

## Item slots and Use

- **Callers / entry.** Main Item or the mapped Item shortcut opens the battle item-use list. The
  mapped Give, Drop and Equip shortcuts belong to Main. Exploration owns the
  [field Item operations menu](field-and-shop.md#field-item-operations).
- **Regions & fields.** The acting card and Land stay. The list displays admitted item offers
  by actual one-based pack slot and item name, with any mounted icon and unavailable marker.
  The reader shows the holder-specific effect, range when supplied, and the current refusal.
  An admitted pack supplies its actual slots, including disabled empty rows.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Up/Down, pointer focus and reader scrolling | A row exists or its reader overflows, respectively | Browse slots, scroll the list under the wheel or read the selected item's copy. | Selection changes reset the reader. |
| Confirm or complete row click | The selected slot offer is enabled | Select Use for that exact slot and open Target. The Target confirmation submits the use. | Target Back restores the exact Item slot. |
| Mapped Cancel or complete right-click | Item owns input | Close Item. | Return to Main at Item. |

- **States.** A missing slot offer list has no selectable slot. Empty or refused rows stay readable and cannot
  enter Target. The session verifies the selected item again at commit. Choosing the slot alone
  does not use an item.
- **Status & evidence.** Implemented. **Confirmed** at the action/slot, description and input
  owners. [Offers](../../src/Sf2.Remake.Application/Runtime/Battles/BattleChoices.cs) ·
  [Command rows and Item restoration](../verification/battle-ui.md#command-rows-and-reading)

## Target selection and commitment

- **Callers / entry.** An enabled Attack, exact Magic level or Item slot advances to
  `TargetChoice`. Selection of a target advances the session to `CommitReady`. Both stages
  use this same page. Action entry prefers an eligible self candidate, otherwise the first
  enabled target.
- **Regions & fields.** One legal candidate has the board cursor, recipient card and
  [action footprint](#rule-backed-action-footprint). The footer shows the short action identity,
  current instructions and any refusal. The recipient card takes the acting card's position.
  Terrain is hidden. The footer keeps the mapped Back instruction. Previous/Next controls appear when there are
  candidates, and Confirm enables at a valid current candidate.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Fresh mapped direction or Target shortcut, previous/next control | There are eligible targets | Cycle the live candidates with wrap. Up/Left selects previous and Down/Right or Target selects next. | A single candidate remains selected. |
| Board hover or press | Pointer is on the exposed board | Focus an eligible actor. An invalid cell clears the current candidate, card, cursor and candidate-specific effect. | A prior session target cannot commit from the invalid focus. |
| Mapped Confirm, footer Confirm or complete click at the same legal target | Current candidate is eligible and the input gesture matches the live page | Revalidate and submit the action once. Admitted success hands off to the action's delivery. | Refusal remains on Target with its reason. |
| Mapped Cancel or complete right-click | Target owns input | Clear targeting and return to the originating row. | Main Attack, the exact Magic level, or the exact Item slot at the confirmed stop. |

- **States.** With invalid focus and remaining offers, show retargeting and Back. With no
  candidates, show the reason and Back. Disabled Main or list offers usually prevent entry.
  Key echo, held D-pad and held stick deflection cannot cycle repeatedly. The stick rearms
  below the fresh-direction neutral threshold. Page transitions and host cover clear pending
  gestures. The wheel or middle button does not retarget.
- **Status & evidence.** Implemented. **Confirmed** for the current page projection and bounded
  valid/invalid input. The empty-Target display after ordinary selection has static coverage.
  [Decision projection](../../game/src/Battles/BattleDecision.cs) ·
  [Input and return](../../game/src/Battles/BattleSessionView.Decision.cs) ·
  [Movement and action return](../verification/battle-ui.md#movement-and-action-return)

### Rule-backed action footprint

The confirmed stop supplies the live reach and eligible centers. Draw warm reach without barrier
tiles. A legal center adds the nominal affected cells, including empty or ineligible cells for
an area effect. A radius-zero effect shares the candidate cell. Party-wide healing shows the
admitted source-side roster, and a suppressed spell can retain its nominal shape with no
recipients. Prospective recipients come from the rule query before resolution. An invalid
candidate can leave the admitted offer's reach visible. Reduced Flash keeps the overlay steady.
Exact original pulse and graphics parity remain **Unknown**.
[Footprint query](../../src/Sf2.Remake.Application/Runtime/Battles/BattleActionFootprint.cs) ·
[Observed area and recipients](../evidence/development-verification-records.md#battle-menu-preview-and-target-observation-records)

## Stay and Search

- **Callers / entry.** Main uses the final row for Stay at an ordinary stop and substitutes
  Search when the current battle query supplies a faced chest.
- **Regions & fields.** Stay has its Main caption and footer. Search replaces that caption and
  opens an explicit confirmation with the acting identity, Search consequence, Confirm control
  and mapped Back instruction.
  Search results use the shared [story reading pattern](presentation.md#reading-and-pagination).

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Confirm Stay, mapped Stay shortcut or complete Stay row click | Stay is the available last command | Commit the current legal stop and end the turn through the normal continuation. There is no ordinary Stay confirmation page. | A refusal stays in Main. |
| Confirm Search, mapped last-command shortcut or complete Search row click | The battle supplies a faced chest | Open Search confirmation. | Back returns to Search in Main at the same stop. |
| Mapped or footer Confirm on Search | The confirmation owns input | Recheck the faced chest and present the actual result. | Read and acknowledge the result. Full or occupied returns free to Main. Other admitted outcomes continue the turn suffix or the trap reaction. |

- **States.** Search availability comes from the faced-chest offer. Capacity and occupant
  outcomes are resolved at submission. The triggering input does not operate the next actor or
  acknowledge an after-turn notice. A staged Stay confirmation exists for explicit session
  callers outside ordinary Main activation.
- **Status & evidence.** Implemented. **Confirmed** for ordinary Stay and the named Search
  routes. Original static `@CheckChoice_SearchStay` branches between a faced chest and
  `BATTLEACTION_STAY`.
  [Pinned branch](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlefunctions/battlefunctions_2.asm#L952-L964) ·
  [Search continuation](../../src/Sf2.Remake.Application/Runtime/Battles/BattleSearchContinuation.cs) ·
  [Chest admission](../content/profiles-and-trust.md#battle-search-admission) ·
  [Auxiliary command methods](../verification/battle-ui.md#auxiliary-commands)

## Give, Drop and Equip

- **Callers / entry.** From Main at a confirmed stop, use the advertised mapped Give, Discard
  or Equipment shortcut. These selections use the auxiliary reader and mapped input. They do
  not open through the Item use list.
- **Regions & fields.** One auxiliary page shows acting identity, the current title, choice,
  applicable mounted icon, instructions and refusal. Search, Give and Drop result messages use
  [shared reading and pagination](presentation.md#reading-and-pagination). The table identifies
  each displayed selection or confirmation.

**Actions**

| Page and fields | Operation and availability | Result | Back / return |
| --- | --- | --- | --- |
| Give slot: ordinal/count, actual slot, item name | Enter when there is a transferable item and eligible deployed adjacent ally. Browse with directions, Target or Give. Confirm validates the selected slot. | Open recipient choice. | Main at the confirmed stop. |
| Give recipient: item, ordinal/count, recipient name | Cycle the admitted recipients, then Confirm a selected eligible recipient. | Open transfer confirmation if there is space. With a full pack, open exchange selection. | Give slot with the selected item. |
| Give exchange: recipient, ordinal/count, return slot and item | Browse returned items, then Confirm a still-valid exchange. | Open exchange confirmation. | Give recipient with the selected recipient. |
| Give confirmation: item and recipient, plus return item for exchange | Confirm after reading. The session revalidates the transfer or exchange. | Submit once. Acknowledge the actual result to return free to Main. | Recipient, or exchange with the return slot preserved. |
| Drop slot: ordinal/count, actual slot, item name and equipped/protected/rare tags when applicable | Enter if there is a Drop choice. Browse with directions or Discard. Confirm checks the selected slot and protection. | A protected slot is refused here. Other eligible slots open Drop confirmation. | Main at the confirmed stop. |
| Drop confirmation: selected item and discard consequence | Confirm to revalidate and discard the item. | Acknowledge the result to return free to Main. | Main at the confirmed stop. |
| Equip selection: ordinal/count, candidate weapon, ring or Unarmed, Attack and range and applicable ring stats | Enter when the actor has an admitted choice. Browse with directions or Equipment. Confirm after reading and validation. | Equip free at the confirmed stop and return to Main in one Confirm. There is no separate Equip confirmation page. | Main with the prior loadout. |

- **States.** Entry can refuse absent Give items/targets, Drop items or equipment choices
  while leaving Main active. Give recipient Confirm requires a selected target. Stale slots and
  changed conditions can refuse at the current page. If the auxiliary body has more to read,
  Confirm advances the reader first. There is no ordinary target-click commit on these pages.
- **Status & evidence.** Implemented for admitted loadouts and content. **Confirmed** at the
  presenters and application selectors, with authored and connected observations.
  [Give](../../src/Sf2.Remake.Application/Runtime/Battles/BattleGiveSelection.cs) ·
  [Drop](../../src/Sf2.Remake.Application/Runtime/Battles/BattleDiscardSelection.cs) ·
  [Equipment](../domain/ring-equipment-design.md#remake-loadout-actions-and-stats) ·
  [Connected Give admission](../content/profiles-and-trust.md#connected-battle-give-admission) ·
  [Connected Drop admission](../content/profiles-and-trust.md#connected-battle-discard-admission) ·
  [Auxiliary command methods](../verification/battle-ui.md#auxiliary-commands)

## World marks and panel placement

One board-owned cell cursor serves Movement, Target and inspection Cursor. It draws the
[published 32×32 asset](battle-scenes.md#original-target-and-inspection-cursor-publication) at
nearest 4× centered on 96px cells, with 16px overhang per side. Public and older private packages
use the same board-aligned authored pixel corners. The movement cursor follows the displayed actor
through preview and undo. Subordinate inspection pages hide the mark and retain the inspected cell
and camera. Command and panel pages express focus in their own controls. Actor colors and source
foreground priority are preserved.

Reuse the board-local movement and action drawing owners. Only one field may be visible, below
units and source foreground, using a pixel-aligned tile motif that leaves terrain readable.
Movement uses cyan for allies and red for enemies, with distinct interior fill for legal stops and a simpler edge mark for
traversable-only cells such as occupied friendly cells. In targeting use warm reach tiles and one
lighter inset for the nominal effect area. A cell in both has one outline and a distinct effect
interior. A radius-zero effect shares the candidate cell with the cursor. The
[action footprint](#rule-backed-action-footprint) supplies geometry and separates selectable
centers from prospective recipients. When the candidate is invalid, only the valid offer's
reach can remain. Keep a restrained
version of the existing pulse, with a steady presentation under Reduced Flash. Exact original
pulse and graphics parity remain **Unknown**. [Original range construction](../../../docs/research/battle/battlefield-pathfinding.md#range-and-target-construction)

The [rule-backed action footprint](#rule-backed-action-footprint) supplies the Target marks.
The acting or recipient card, command rows and reader share a dock inside the
[centered menu placement area](ui-design-language.md#relative-menu-placement-at-high-resolution-2457).
The layout tries the other centered dock when the preferred one overlaps the projected subject
or Menu reservation. If neither centered dock clears, it uses the viewport-edge placements.
Options uses the same centered area. Cursor and close-up cards retain their subject placement
and adjust when their measured stack intersects the Menu reservation. Map fits around that
reservation and its marker picking uses the fitted schematic.

The battle view routes visibility, transition fences and resize. The layout uses the measured
panel and row rectangles for coverage and picking, including the first render after resize.
The map owns its markers and terrain effects. Use the
[relative placement methods](../verification/host.md#relative-menu-placement-2457) and
[accepted observation boundary](../evidence/host-verification-records.md#relative-menu-placement-2457).

Keep the existing transaction viewers and restrict the legacy HUD to the auxiliary or failure
information it actually owns. Show each error once at its current owner. Keep the
`PresentationCanvas` boundaries and the local actor/weapon/effect order. Wire the existing
resize owner into a geometry-only `BattleSceneView` refresh for close-up art, cards and message
bounds, including a paused cover. Keep the same participants, phase, token, reveal state and
elapsed delivery. [Close-up resize finding](display-composition-contract.md#findings-and-minimum-remedies)

## Read-only inspection and the member view

### Cursor and terrain

- **Callers / entry.** Mapped Movement Cancel opens Cursor at the active actor's committed
  origin when settled. A provisional move must finish real Undo first. Entry and refresh use
  the same session, active actor and admitted inspection revision.
- **Regions & fields.** The board cursor can focus any cell in the admitted encounter. A
  disclosed living unit shows its [compact card](#readable-battle-status-cards) and its current
  movement field, including outside action range. The separate Land frame shows cell
  coordinates and the unit-specific effect. On empty ground it uses the regular ground mover;
  blocked terrain has a localized impassable label and unavailable values use a dash.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Directional browse or exposed-board hover | Cursor owns input | Move local focus and keep it in view. A fresh pointer edge gesture can pan within the encounter. | The gameplay actor and resources stay at the origin. |
| Mapped Attack/Confirm or complete click on the same cell | Cursor owns input | Open Full for a disclosed unit or Options on a cell with no disclosed unit. | Each page retains the inspected cell for Back. |
| Footer Back, mapped Cancel or complete right-click | Cursor owns input | Close inspection. | Resume the same actor's Movement at the origin. |

- **States.** The inspected field uses live Move, movement type, terrain and occupancy from
  the inspected unit's actual cell. Allies and enemies show different faction colors.
  Reachable friendly occupied cells are traversable only. Empty or undisclosed cells clear
  the unit card and range. Full, Options, Map, Member and host cover hide board marks while
  retaining an eligible cursor. Clicks on visible cards or the footer stay with the UI.
  Edge pan ends on keyboard/pad navigation, press, window exit, focus loss or cover.
- **Status & evidence.** Implemented. **Confirmed** at the query and bounded Cursor routes.
  [Inspection and range query](../../src/Sf2.Remake.Application/Runtime/Battles/BattleInspectionQuery.cs) ·
  [Cursor pointer owner](../../game/src/Battles/BattleInspectionPointer.cs) ·
  [Inspection methods](../verification/battle-ui.md#free-inspection)

### Full unit details

- **Callers / entry.** Open a disclosed living placed unit from inspection Cursor, including
  an enemy or the acting unit. The unit must still be available in the admitted inspection.
- **Regions & fields.** The read-only sheet shows name, class and status, HP and MP gauges,
  level, EXP, Attack, Defense, Agility and Move when admitted, plus learned spells and the
  projected inventory. Enemy class, level and EXP use the not-applicable value. Unsupported
  or unavailable data use the existing unavailable presentation. The board cursor and Land
  frame hide while the sheet is open.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Target | Full owns input | Switch between Spell and Item reading panes. | The unit stays selected. |
| Mapped Up/Down or wheel over a reading pane | Its contents can scroll | Read the pane. | Focus stays on this unit. |
| Footer Back, complete right-click or mapped Attack/Confirm/Cancel | Full owns input | Close the sheet. | Restore the same Cursor cell. |

- **States.** Private stat and loadout disclosure follows the
  [inspection disclosure boundary](battle-interaction-baseline.md#what-status-and-terrain-inspection-may-disclose).
  Direct Full provides read-only spell and inventory rows. The shared Member caller below
  adds item-slot description browsing. A stale unit query closes inspection.
- **Status & evidence.** Implemented. **Confirmed** at the query, sheet and bounded same-cell
  return. [Inspection presenter](../../game/src/Battles/BattleInspectionView.cs) ·
  [Shared detail fields](../../game/src/Exploration/PartyDetailsPanel.cs) ·
  [Inspection records](../evidence/development-verification-records.md#battle-inspection-and-member-observation-records)

### Battlefield Options

- **Callers / entry.** Open the inspected cell when it has no disclosed unit.
- **Regions & fields.** The compact list shows Member, Map, Speed and Quit with localized
  captions and any mounted command art. Its footer shows the Options title, mapped controls
  and return instructions. A mounting error appears here and disables the options.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Up/Down or row hover | Options owns input | Move focus through the options. Mapped direction wraps. | The cursor cell is retained. |
| Mapped Attack/Confirm or complete row click | The selected command is available | Open Member or Map. Speed requests the shared [Battle Speed](host-ui.md#battle-speed) modal. Quit requests the host [battle save path](host-ui.md#access-by-caller). | Member and Map Back restore their row. Closing Speed or the save cover returns to the eligible Options caller. |
| Mapped Cancel or complete right-click | Options owns input | Close Options. | Restore the same Cursor cell. |

- **States.** The Options row advertises Quit while the host owns actual save eligibility,
  storage errors and refusal. Map and Member read the current inspection snapshot.
  The persistent [System Menu](host-ui.md#system-menu), Settings and Save use host rules.
- **Status & evidence.** Implemented. **Confirmed** at the mounted list, inspection input
  and host entry. [Options presenter](../../game/src/Battles/BattleInspectionOptions.cs) ·
  [Battle host callers](../../game/src/Battles/BattleSessionView.Inspection.cs) ·
  [Inspection methods](../verification/battle-ui.md#free-inspection)

### Battlefield Map

- **Callers / entry.** Choose Map in Options.
- **Regions & fields.** The schematic shows admitted terrain classes and encounter outline,
  known ally/enemy markers, the active-unit ring and the clipped camera rectangle. The
  sidebar shows legend, known-unit count and a scrollable list with faction, names and cells.
  The footer shows the mapped browse and return instructions.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Up/Down or pointer hover on a known marker | A known unit exists | Focus a known unit in the sidebar, with mapped wrap and scroll to selection. | Continue browsing Map. |
| Complete click on a known marker | That disclosed unit has a live hit region | Locate the unit and leave Map. | Open Cursor on that unit's cell. |
| Mapped Cancel or complete right-click | Map owns input | Close Map. | Restore the Map option and retain the prior Cursor cell. |

- **States.** Legend wrapping and list scrolling leave the schematic and hit conversion
  stable. Browsing keeps the battle revision and ordinary board scale. The map is only
  available on demand and discloses the same units as Cursor. The sidebar follows focus;
  locating a unit is a schematic marker click. Mapped Confirm leaves the Map open. Original minimap pixel and
  terrain-category fidelity remain **Unknown**.
- **Status & evidence.** Implemented. **Confirmed** at the schematic and admission owners.
  [Overview](../../game/src/Battles/BattleOverviewView.cs) ·
  [Map checks](../verification/battle-ui.md#free-inspection) ·
  [Map geometry](../verification/battles.md#battlefield-map-observation)

<a id="shared-member-roster-2082"></a>

### Shared member page (#2154)

- **Callers / entry.** Options Member and the [Field Member callers](field-and-shop.md#field-member-entry)
  mount the same roster and detail page. Battle starts at the roster and reads the active force
  in its current order. Field Adventure Member and Party start at the roster, field Magic and
  Item start in the corresponding pane.
- **Regions & fields.** The roster names each member and available condition. The selected
  member's sheet shows portrait or its unavailable state, name, class, vitals, attributes,
  learned spells, and actual numbered inventory slots with empty, unavailable, equipped or
  damaged status as applicable. A selected item can show the holder-specific description.
  The footer identifies the active reading pane and caller actions. Field adds the disclosed
  accounting fields and Prepare/Magic/Item. Battle offers Back.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Left/Right or previous/next arrow | The roster has members | Change selected member from any pane and reveal the selected row. | The active reading pane stays selected. |
| Mapped Target, mapped Up/Down or complete row/slot click | The pane and its controls are available | Cycle roster, Spell and Item panes. Browse the focused pane or select the clicked row or slot. | Clicking a slot browses its reading; it never submits a battle command. |
| Wheel or mapped reading within the focused pane | The region can scroll | Scroll the roster or reading region; retain current selection. | Cover/resume preserves eligible page focus. |
| Field primary action | The field caller provides a command callback and a selected member | Open the caller's preparation, Magic or Item page. | Child Back restores the field member, pane, slot and scroll. |
| Back/Close, mapped Cancel or complete right-click | Member owns input | Leave the shared page. | Battle returns to the Member row of Options. Field returns to its originating Adventure row or the field shortcut caller. |

- **States.** Battle reads initialized defeated or unplaced allies, keeps a named unavailable
  row for an uninitialized member, and shows a localized empty-roster message. An unavailable
  row has no actionable detail, and selecting an empty slot clears the previous item
  description. The shared roster preserves actor identity if it survives refresh, otherwise
  takes the nearest surviving row. Battle browsing is read-only. Field uses its joined party and
  command authority. Direct Full has its own board return.
- **Status & evidence.** Implemented. **Confirmed** for shared projection and bounded remapped
  routes. Live membership change during pause and physical-device comfort remain **Unknown**.
  [Member view](../../game/src/UI/MemberPageView.cs) ·
  [Battle read authority](../../src/Sf2.Remake.Application/Runtime/Battles/BattleMemberQuery.cs) ·
  [Member methods](../verification/battle-ui.md#member) ·
  [Member records](../evidence/development-verification-records.md#battle-inspection-and-member-observation-records)

## Readable battle status cards

Movement, Main and child lists show the acting unit. Target shows the legal candidate and
Cursor shows the inspected unit. The compact card shows admitted name and ally class/level,
together with stacked HP and MP gauges and values. Enemy cards use admitted vitals and name.
The card can reflow the role below a long name. A zero maximum has an empty gauge and dash.
Land is its own frame below the acting or hover card. It survives without the card on an empty
Cursor cell. Target omits Land. Actual playback participants use the same compact card through
the [battle scene owner](battle-scenes.md#message-and-outcome-presentation).

Use the [fixed reading roles](ui-design-language.md#fixed-reading-sizes) and
[layout rules](ui-design-language.md#layout-that-preserves-the-world).
[Card owner](../../game/src/UI/BattleStatusCard.cs) ·
[Card and terrain records](../evidence/development-verification-records.md#battle-reader-and-card-observation-records)

## Shared description reading and inspection return

The Main, Magic, Item and Member pages above specify their reader and Back controls. The
[shared reader rules](ui-design-language.md#reading-without-shrinking) apply across battle and
[field Prepare](field-and-shop.md#prepare-commands). Changing the page, actor or focused offer
starts that description at the top. Resuming the same eligible battle page preserves reading
focus and offset. Scripted battle reads and choices follow the
[shared reader and choice contract](presentation.md#shared-story-dialogue-agreement).

<a id="terrain-panel-beside-the-focused-unit"></a>
<a id="selected-spell-descriptions"></a>
<a id="fresh-target-input-and-direct-stay"></a>
<a id="battle-decision-projection-2107"></a>
<a id="reproduce-the-main-rows"></a>
<a id="reproduce-target-navigation-and-stay"></a>
<a id="reproduce-the-battle-decision"></a>
<a id="reproduce-shared-description-reading-and-inspection-return"></a>
<a id="reproduce-selected-spell-descriptions"></a>

The [command and reading methods](../verification/battle-ui.md#command-rows-and-reading) cover Main, the
selected spell reader and card layout. Use
[Movement and action return](../verification/battle-ui.md#movement-and-action-return) for Target and Stay, and
[card and terrain fields](#readable-battle-status-cards) for the focused unit.

<a id="reproduce-the-shared-roster"></a>
<a id="reproduce-the-native-member-layout"></a>
<a id="native-member-input"></a>
<a id="reproduce-registered-portraits"></a>
<a id="reproduce-the-inspected-movement-field"></a>

Use the [Member](../verification/battle-ui.md#member) and [free inspection](../verification/battle-ui.md#free-inspection)
methods, and the [versioned records](../evidence/development-verification-records.md#battle-inspection-and-member-observation-records).

## Current-round order (#2065)

[#2144](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2144) withdraws the action
preview strip from the shared battle view and defers its redesign. The battlefield uses the space
below the round and terrain stack. The acting unit still has its status card and movement focus.
DesignPreview's Battle and Inspect tabs mount the same production battle view.
[Layout owner](../../game/src/Battles/BattleMenuLayout.cs)

`GameSession.QueryBattleRoundOrder` reads the queue from the cursor through the first null-actor
sentinel or the end. It shares dead, unplaced, sleeping and stunned classification with
`BattleAdvancer` and board disclosure with inspection. Dispatch owns skip effects, AI and RNG.
The battle save stores the queue and cursor. Engine cases compare eligibility with dispatch and
exercise duplicate entries, a fresh round and cold restore of a partly consumed queue.
[Order query](../../src/Sf2.Remake.Application/Runtime/Battles/BattleRoundOrderQuery.cs) ·
[Turn advancement](../../src/Sf2.Remake.Application/Runtime/Battles/BattleAdvancer.cs) ·
[Engine cases](../../tests/Sf2.Remake.Engine.Tests/BattleRoundOrderTests.cs)

The prior display and its native reproduction are recorded at
[accepted #2125](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/8240a449bc334987bf05efa3ca7a28074c371a5c/remake/docs/godot/battle-ui-composition.md#current-round-order-2065).

### Observe the battle HUD without the strip

Use the Debug build, isolated settings and native launch under [Reproduce slice 1](#reproduce-slice-1).
Select the unmodified `remake/content/authored/attack-spells.json` as the authored package.
Substitute `res://probes/engine_battle_round_order_observation.gd` as the script. Use
`SF2_INSPECTION_ROUTE=keyboard` for English or `pad` for Simplified Chinese with Reduced Flash.
For the DesignPreview Battle tab, pass `--battle` after the Godot argument separator in place
of the package and settings arguments.
[Native observer](../../game/probes/engine_battle_round_order_observation.gd)

**Confirmed, bounded remake.** Ordinary Main starts Movement and free inspection at 1920×1080.
The board receives mouse hover in free inspection, and returning restores the same live battle
state. Mapped movement reaches a legal adjacent square. At 1600×900 the Attack row click opens
Target and a board click starts delivery. The strip has no mounted control or layout slot in
any of these phases. The surviving decision panels fit and the acting or recipient card appears
as applicable. The DesignPreview Battle tab shows the same strip-free Movement layout.
Physical device and human review remain **Unknown** under #1456.

## Implementation handoff

Main-gate owns acceptance and dispatch. Slice 1 settles composition. Slices 2 and 3 share battle
session input/presentation paths with it and with each other, so schedule their writes serially.
Slice 4 consumes the reader and phase layout from slice 1.
Serialize any overlap with other writers of its battle layout or trace. Declare exact paths
before each implementation. The following are principal owners and distinct acceptance outcomes.

| Slice | Player behavior and principal owners | Acceptance and risk |
| --- | --- | --- |
| 1. [#2079](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2079) Board focus and decision layout | One cursor/field/card owner per phase, the #2079 Main diamond (later corrected by [#2090](#vertical-battle-main-2090)), stable child and footer regions, auxiliary and close-up retirement. `BattleSessionView`, `BattleMapViewport`, range/cursor views, `BattleCommandMenu`/`BattleMenuLayout`, `BattleInspectionView`, `BattleSceneView`. | Short real Move → command → Attack/Magic/item target → Back → Movement and inspection/options/return. Include a rejected mouse target, ally crossing, multi-target and field delivery. Inspect visible/hit rectangles, focus, map clipping and errors in both languages, at supported minimum/1080p/larger wide viewport, with wide values/long text and Reduced Flash. Verify private source cursor and public fallback. Resize a retained close-up token while paused and check art/card positions and unchanged delivery on return. |
| 2. [#2080](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2080) Target edges and ordinary Stay | One selection per fresh direction, one gesture to Stay, continuous Movement. `BattleSessionView.Navigation`, `BattleCommandMenu`, current `GameInput` release tracking and `BattleCommandDispatcher`. | Keyboard and pad/d-pad or stick single target and multiple targets for physical, Magic and Item. Compare hold, neutral/repress, fast taps, menu/move → target with inherited direction, target Back/reentry, host cover, and continued held movement. Origin and moved Stay commit once on key/pad/click. Exercise next actor or after-turn delivery while holding Confirm. Search and Give/Drop confirmations, refusal and backwards routes still work. |
| 3a. [#2081](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2081) Inspected movement | Delivered through `QueryBattleInspectionRange`, `BattleInspectionView` and the shared board overlay. | [Authored corridor observation](#reproduce-the-inspected-movement-field) checks ally → enemy → empty, traversal versus stops, details/Map/Members/host transitions, cursor exit and state/seed equality. |
| 3b. [#2082](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2082) Shared member presentation | [#2154](#shared-member-page-2154) composes the roster, reading panes and footer in the same production page for both callers. | [Short authored observations](#reproduce-the-shared-roster) cover roster size, long names, retained conditions, pointer and mapped focus, Back/scroll and field Prepare. |
| 4. [#2083](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2083) Describe spells by level and context | Implemented through `BattleChoices`, `FieldRecovery`, `SpellDescriptionFacts` and the shared localized reader. | [Battle and field observation](#reproduce-selected-spell-descriptions) covers two ranks, area, self, refusal, cancellation, free field use and recovery payment. |
| 5. [#2144](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2144) Withdraw the current-round strip | The shared battle HUD leaves the strip unmounted. Redesign is deferred. | [Native HUD observation](#observe-the-battle-hud-without-the-strip) covers ordinary input, phase geometry and the DesignPreview Battle tab. |

[#2068](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2068) owns formal BLAZE
playback assets and shares the playback writer only as needed. The [field Prepare command rows](field-and-shop.md#prepare-command-icons)
use the common field list and current Back path. [#2070](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2070)
owns special dialogue portraits, [#2073](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2073)
owns story wait/Confirm, and [#2062](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2062)
owns pickup glints. Schedule shared-path work around those owners.

## Reproduce slice 1

Use the [battle UI methods](../verification/battle-ui.md) for the board cursor and decision pages. The
[versioned Slice 1 recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/f4681a977f94cce184d737a3e2920dc1f1699796/remake/docs/godot/battle-ui-composition.md#reproduce-slice-1) retains the
registered Battle01 admission and controlled start. Its close-up segment checks a paused
message through host cover, resize and actual completion.
