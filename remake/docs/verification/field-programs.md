# Field and Program Verification

> - **Environment, SDK & gate selection:** [Development and Verification](../development-and-verification.md) · [Local Private Inputs](../../../docs/operations/local-private-inputs.md)
> - **Debug port & host/input owners:** [Local Game Debug Port](debug-port.md#launch-and-operate) · [Host and Input Verification](host.md) · [Godot Host and Presentation](../godot/presentation.md)
> - **Historical program/route logs & superseded probes:** [Historical Field and Program Verification Records](../evidence/field-program-verification-records.md)

Use this entry to pick the **smallest valid verification route** for a changed exploration,
dialogue, program, camera, or battle-handoff behavior. Do not duplicate environment setup from
[Development and Verification](../development-and-verification.md#locked-net-workflow) or launch
tutorials from [Local Game Debug Port](debug-port.md#launch-and-operate).

- **Static check vs. live execution boundary:** The active recipes below were checked statically
  against current `GameRoot`, `WindowSupportHost` (1600×900 minimum), `#2287` default input
  precedence, and probe source during `#2383` Phase B2 (no fresh Godot/.NET run occurred in that
  documentation slice). Passing a controlled or authored check never establishes natural campaign
  reach, original hardware timing, or physical controller feel.
- **Current open / closed boundaries:**
  - `#2414` (`fcac6b25`) fixed Battle08 victory scene coordinates and widescreen terrain within its
    controlled 1080p/4K `Map72 → Map73 → Map7` regression boundary
    ([Battle08 acceptance evidence](../application/battle08-new-granseal.md#acceptance-evidence)); do
    not extrapolate that controlled regression to full natural post-battle campaign play.
  - Mapped Cancel at eligible field-program reading requests the remainder of that root through
    its next decision, independent root or input handoff. The
    [segment skip observation](../application/dialogue-skip-design.md#reproduce-the-field-slice)
    covers the voyage handoffs. The [outcome and region comparison](../application/dialogue-skip-design.md#outcome-and-region-comparison)
    covers Battle08, defeat, staged defeated actors and round programs. Direct receipts and services keep explicit input.
  - `#1716` (`not_planned`) and `#1456` (`completed` with explicit gap dispositions) were closed by
    user decision—intermittent ObjectDB exit warnings/shutdown crashes and physical-device/human
    visual comfort remain **Unknown**, not confirmed fixes.
- **Maintenance convention:** Keep only active reusable routes and engine filters here; record
  per-slice run logs, single-run failures, and historical probes in the owning feature doc, PR
  handoff, or [Historical Field and Program Verification Records](../evidence/field-program-verification-records.md).

## Choose Verification by Changed Behavior

| Changed exploration / program behavior | Authoritative mechanism owner | Smallest active check & prerequisites | Pass / fail boundary |
| --- | --- | --- | --- |
| **Walking, directional hold, Talk offer, zone pass-through & release barriers** | [Session & Programs](../application/session-and-programs.md#ordinary-exploration-clock-and-save-boundary) · [Control & Talk](#continuous-exploration-control-and-contextual-talk) | `Sf2.Remake.Engine.Tests` (`ExplorationSessionTests`, `ZoneArrivalCarriesTheMoveOnlyForADirectReturn`); visible 1920×1080 `res://probes/engine_exploration_control_observation.gd` on `harbor-arrival.json` + `J`-Down `input.json`; `debug_dev.py --scenario` / `--campaign-field` + `debug_client.py` (`field up/down/left/right`, `field interact`). For hold speed (`1.5×`–`3×`), use [Host hold-speed check](host.md#hold-speed-preference-2168). | Exit 0, `passed: true`, zero Godot/script errors, live `focus_ready` (exit 2 = environment unavailable, never product PASS); movement-hold release barriers disarm when a script, interaction, focus loss, hide, pause, warp, or battle takes ownership (Accelerate follows its own automatic-work eligibility below). |
| **Dialogue reflow, overflow paging, Confirm, W1/D1 pauses & JOIN music Confirm** | [Presentation Dialogue](../godot/presentation.md#shared-story-dialogue-agreement) · [Field Story Waits](../application/session-and-programs.md#confirm-during-field-story-waits) · [Dialogue Skip Design](../application/dialogue-skip-design.md) | `Sf2.Remake.Engine.Tests` (`ExplorationTextWaitTests`, `ExplorationMusicTests`, `ServiceGreetingTests`, `LocalizationDisplayTests`); headless 1920×1080/2560×1440 `res://probes/engine_dialogue_reflow_observation.gd` (authored `field*`/`w1`/`choice*`) and `res://probes/engine_dialogue_confirm_observation.gd` (authored `field-join` only); [corpus layout audit](../evidence/dialogue-corpus-layout.md). | Exit 0, `passed: true`, zero native/script errors; one fresh Confirm advances single-screen text or D1/JOIN pauses, overflow pages retain token until final page, held/echo Confirm never crosses next token, use the segment skip observation for mapped Cancel at eligible field reading. |
| **Search, authored Yes/No and stopped field typography** | [Shared reader](../godot/presentation.md#shared-story-dialogue-agreement) | [Native field reader cases](#field-reader-reading-sizes-2457) | Body and decisions at 36, operation hints at 29, contained shaped glyphs, and the legal input return or stop for each case. |
| **Scripted choice, Cancel skip and input handoff** | [Shared choice](../godot/presentation.md#scripted-yesno-choice) · [Skip contract](../application/dialogue-skip-design.md#current-coverage) | [Scripted choice](#scripted-yesno-choice) and [skip comparison](#skip-and-input-handoff) | Choice keeps its question and owns the next answer. Skip services the admitted segment and drains held input at the next owner's boundary. |
| **Adventure, Field Member and field preparation** | [Field specification](../godot/field-and-shop.md#exploration-controls) · [Preparation rules](../application/opening-session-lifecycle.md#implemented-field-preparation) | [Field controls](#exploration-controls-and-adventure), [Field Member](#field-member-observation), [Prepare commands](#prepare-command-observation) or [field transactions](#field-preparation-input-and-transactions). | Keep pause and release, command availability, slot identities, and caller return. Require a fresh confirmation and revalidated commit. |
| **Selected item descriptions and localized names** | [Field and Shop reader](../godot/field-and-shop.md#selected-item-reading) · [Battle Item](../godot/battle-ui-composition.md#item-slots-and-use) | [Item-purpose reader cases and catalog derivation](#selected-item-description-verification) | The selected item supplies the admitted facts and name. Reading and return preserve the caller and resources. Candidate catalog generation changes the item name alone. |
| **Church and Shop pages, quotes and caller return** | [Church](../godot/field-and-shop.md#church-services) · [Shop](../godot/field-and-shop.md#shop-services) | [Church observation](#church-service-observation) · [Shop observation](#shop-service-observation) | Check active wait, focus and applicable fields, explicit revalidated payment, unchanged resources on refusal and the actual caller or Save return. |
| **Objective, Modern guidance and pickup glints** | [Guidance specification](../godot/objective-guidance.md) · [Settings caller](../godot/host-ui.md#gameplay-aids) | [Guidance checks](#objective-and-pickup-guidance) | Compare the objective, any necessary detail, the current input owner and covered surfaces. Verify eligible marks and receipts and, when affected, recomputation at Save/Continue. |
| **Opening Search, Church/Shop/Caravan services & finite music** | [Session & Programs](../application/session-and-programs.md#source-bound-yesno-lifecycle) · [Modern Finite Music](../application/session-and-programs.md#modern-finite-music) · [Field & Shop UI](../godot/field-and-shop.md) · [Opening Branch Inventory](../content/opening-branch-inventory.md) | `Sf2.Remake.Engine.Tests` (`ExplorationTextWaitTests`, `ExplorationSessionTests`, `ExplorationMusicTests`); `sf2 h2 field-search-control` & `sf2 h2 map3-optional-interactions` (pinned upstream + H1 listing); `debug_dev.py` + `debug_client.py` (`story confirm/back`, `menu confirm/back`, `observe audio`, `observe state`); [Opening Loop Acceptance](../evidence/opening-loop-acceptance.md). | Choice Confirm/Cancel and service modals keep dedicated ownership; Search receipts/custody/revisit persistence stay intact; finite music starts once, finishes, and restores prior cue without silent fallback. |
| **Map transfer, map init, visible area / camera clipping & pre-/post-battle handoff** | [Display Composition Contract](../godot/display-composition-contract.md) · [Staged Battle Return](../godot/presentation.md#staged-battle-return) · [Pre-Voyage Campaign](../application/pre-voyage-campaign.md) · [Battle08](../application/battle08-new-granseal.md#acceptance-evidence) | `Sf2.Remake.Engine.Tests` (`ExplorationSessionTests`, `MapEntityLifecycleTests`, `CommandsetContinuationTests`, `CastleTowerProgramTests`, `BattleEntryProgramTests`, `BattleOutcomeProgramTests`, `StoryPolicyReplacementTests`); headless 1920×1080 `res://probes/engine_scene_visibility_observation.gd` (`SF2_VISIBILITY_CASE=authored`); `debug_dev.py --campaign-field <start>` + `observe state` at 1920×1080 / 3840×2160 for Battle08→Map7. | Exit 0, `passed: true`, zero adapter/audio/script errors; main-plane clip matches `cameraProjection.legalScreen`, detached/battle views keep separate coordinates, controlled victory/retreat handoff returns settled field control. |

---

## Wait, Input, and Observation Distinctions

Do not collapse these six distinct mechanisms when writing or selecting verification:

1. **Ordinary dialogue Confirm (`DialogueWait` / `W1TextWait` / `FieldTextWait`):** One fresh mapped
   Confirm reveals/advances a single-screen exploration text segment, pages overflow text without
   prematurely dismissing the final page, and can shorten admitted D1 pauses or eligible finite JOIN
   music waits ([field story waits](../application/session-and-programs.md#confirm-during-field-story-waits)).
   Held/echo Confirm never crosses the next token.
2. **Explicit engine Wait (`WaitAtInput` / `WaitForText`):** Retained deterministic engine commands
   under [ADR 0010 Option A](../../../docs/decisions/0010-map3-battle01-product-acceptance.md#evidenced-gameplay-waits-accepted-option-a).
   In ordinary play, automatic 60 Hz field scheduling (`ExplorationClock`) supersedes physical
   `V / RightStick` field-Wait gating (`WaitAtInput` is no longer player-gated in ordinary field
   play), while bound text/W1 consumers retain `CanWaitForText` / `WaitForText(token)` semantics.
   Do **not** rerun pre-cutover `field-wait-*` host assertions as acceptance of automatic field time.
3. **Choice, Search, and Service waits:** `ChoiceWait`, direct `FieldSearchWait`, and Church/Shop/
   Caravan/naming modals own their own Confirm/Cancel/Back semantics, reveal-first rules, and
   payment/custody receipts. Ordinary dialogue Confirm and automatic holds never bypass them.
4. **Finite music waits (`Modern Finite Music`):** Governed by
   [music-wait-service.md](../../../docs/design/contracts/interface/music-wait-service.md#accepted-modern-finite-music-policy).
   Logical completion and real `SessionAudio` playback start/`Finished`/previous-cue restoration are
   checked separately from ordinary dialogue ticks.
5. **Held movement (`ExplorationMovementHold`):** Owns only its ordinary field `Move` and
   synchronous zone return, including a deferred source encounter check. Script effects beyond
   that check, interaction, focus loss, hide, pause, warp, or battle handoff clear the hold and
   require a fresh direction edge after release ([Device repeat and gesture](../godot/ui-architecture.md#device-repeat-and-gesture)).
6. **Held Accelerate (`Shift`, `1.5×`–`3×`) & `#2405` boundary:** Separate from movement hold;
   Accelerate may continue through eligible automatic script work (such as a `TickWait`,
   `FieldTextWait` work before its input boundary, and opening scene-map changes) and drops to `1×`
   / requires release at reading, choice/service, focus/modal, and ordinary map/battle handoff
   boundaries ([Held exploration acceleration](../godot/presentation.md#held-exploration-acceleration-1619-a)
   · [Host Hold Speed](host.md#hold-speed-preference-2168)). A fresh mapped Cancel at an eligible reading requests a root-scoped
   [dialogue skip](../application/dialogue-skip-design.md). Choices retain Cancel/Back.

---

## Continuous Exploration Control and Contextual Talk

> **Shared setup prerequisite:** Before any native probe below, load `./local/private-inputs.ps1`
> (or public `DOTNET_BIN`/`DOTNET_CLI_HOME`/`GODOT_BIN`), force
> `$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'`, build the Debug adapter from `remake/`
> (`game/Sf2.Remake.Godot.csproj --configuration Debug --no-restore`), and run first-use Godot
> import from the repository root (`& $env:GODOT_BIN --headless --path remake/game --editor --import --quit`)
> per [Locked .NET Workflow](../development-and-verification.md#locked-net-workflow). Keep
> `APPDATA`/`LOCALAPPDATA`/`TEMP`/`TMP`, generated packages/settings, logs, and JSON output in a
> fresh ignored worktree-local run directory. Functional probes prohibit screenshots.

`GameInput` separates mapped direction holds from choices (`ExplorationMovementHold` tracks only the
active ordinary field `Move` token); `GameSession.QueryExplorationInteraction()` is read-only and
drives the contextual `Confirm + Talk` hint.

### Bounded host reproduction

Default mode of [`engine_exploration_control_observation.gd`](../../game/probes/engine_exploration_control_observation.gd)
(static-checked at `1920×1080`, compatible with `#1461` one-Confirm advance and `#2287` battle
`ActionChoice -> Escape -> Movement`; requires a **visible, focused** window for native OS focus
transfer):

1. Write a fresh ignored `$run/input.json` remapping `down` to `J`:
   ```json
   {"formatVersion":1,"textMode":"adjustable","charactersPerSecond":120,"bindings":{"down":{"keys":["J"],"buttons":["DpadDown"],"axes":["LeftY+"]}}}
   ```
2. From the **repository root**, resolve absolute paths and launch without `--headless`:
   ```powershell
   $package = (Resolve-Path -LiteralPath 'remake/content/authored/harbor-arrival.json').Path
   $settings = (Resolve-Path -LiteralPath (Join-Path $run 'input.json')).Path
   $env:SF2_CONTROL_CASE = ''
   $env:SF2_EXPLORATION_OBSERVATION_OUTPUT = (Join-Path $run 'control.json')
   & $env:GODOT_BIN --path remake/game --log-file (Join-Path $run 'godot.log') `
     --script res://probes/engine_exploration_control_observation.gd -- `
     --authored-package $package --input-settings $settings
   ```
3. **Pass/fail boundary:** Require exit 0, `passed: true`, empty failures, and clean `godot.log`.
   Exit 2 (`status: environment-unavailable`) means OS focus was lost outside the intentional focus
   transfer—preserve it as unavailable, never as PASS or a product failure. Physical controller
   drivers and off-focus hardware key release remain **Unknown**.

### Held movement through a source zone

Synchronous direct-return zone events (`#1776`, e.g. pinned `s3_zoneevents_609.asm`
`Map3_261_ZoneEvent1`) carry the producing `Move` token across arrival without dropping a held
direction, while blocked zone steps, story effects, and intervening waits clear the hold.
[#2441](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2441) uses Standard
rigor because this boundary joins the engine's event return with the adapter's mapped input
and simulation cadence. A deferred source random check can carry the same token. The source
helper owns the completed-battle counter and ordered RNG draws. A battle request or later
script takeover drops the token before arrival returns control to the adapter.

- **Current engine checks:** `ZoneArrivalCarriesTheMoveOnlyForADirectReturn` and
  `RandomZoneArrivalKeepsTheMoveOnlyWhenAnEncounterIsDeferred` in `ExplorationSessionTests`
  (see [Focused Engine Filters](#ordinary-field-action-and-warp-service)). The latter covers
  a nonzero counter, a zero-counter deferred roll and a zero-counter repeat request.
- **Historical private native check (`#1776`):** `local/issue1776/run.ps1` on Map3 F609 slot 2 is
  archived in [Historical Records](../evidence/field-program-verification-records.md#held-movement-through-a-source-zone).

#### Map72 repeat-zone observation

Use the tracked four-role media selection (`voyage-v2` for gameplay) and a fresh isolated run.
Resolve the role environment as in the [development launcher](debug-port.md#preparing-a-progression-start).
Give the native control observer the campaign start below using `--private-campaign-start`
in place of `--authored-package`. Use default bindings, Dummy audio and a focused window on
the isolated native desktop. Set `SF2_EXPLORATION_OBSERVATION_OUTPUT` to that run's JSON
output path. Both Map72 cases use the campaign start's initialized seeds and step counter.

```json
{
  "formatVersion": 1,
  "controlledBoundary": "Map72 Battle08 repeat-zone input after Peter joins",
  "start": {
    "map": "map-72",
    "player": "entity-0",
    "position": {"x": 6, "y": 42},
    "facing": 3,
    "speed": 32,
    "flags": [0, 1, 2, 3, 4, 5, 6, 7, 32, 33, 34, 35, 36, 37, 38, 39,
              67, 458, 501, 502, 503, 504, 505, 506, 507, 508, 700, 701, 702, 703, 705, 706, 707],
    "textSettings": {"messageSpeed": 2, "mouthControl": 0, "viewSpeed": 0}
  }
}
```

At (6,43) and (6,44) the layout allows ordinary movement. From (6,45) the
`$1400` cells select `map72-defaultzoneevent`. F523 clear selects Battle08 and F508 set
selects the completed branch. [Pinned source row](../../../docs/research/chapters/eastern-parmecia/new-granseal-departure-through-battle09.md#selected-overworld-connections-and-transition-consumers)
· [Counter and RNG rules](../../../docs/research/world/map-event-random-battle-state.md).

- `SF2_CONTROL_CASE=random-zone` holds one mapped Down press across the ordinary cells
  and four encounter cells. Check the destinations, counters, seeds and matching
  completion/next-submit ticks and frames. The first check consumes RNG and resets the
  counter. The next three checks decrement it without a draw. Turn Right to (7,48),
  release and re-press Up for one step to (7,47).
- `SF2_CONTROL_CASE=random-zone-battle` holds Down to (6,55), then releases and holds Up
  back through the same zone until the source rule requests Battle08. Check the disarmed
  direction on the request and the unchanged first battle movement preview after echoing
  the old Up press.
- `SF2_CONTROL_CASE=takeover` uses the authored harbor package and J remap above to cross
  a choice, map transfer and pre-battle reading with an old direction held.

**Confirmed (remake).** In the native baseline at `729b3c9d`, one Down press completed
the two ordinary steps and stopped at (6,45) with the counter reset to 4 and the held
direction cleared. With the fix, the same press continued to (6,48). The four zone checks
reported counters 4, 3, 2 and 1. Only the first consumed RNG. Each consecutive ordinary and
zone step took 13 simulation ticks and chained on its completion tick and frame. Turning
Right, releasing and pressing Up reached (7,47) as expected.

The return leg of the repeat case requested Battle08 at (6,46) with counter 30000 and cleared
Up before handoff. The old Up and its echo left the first battle movement preview unchanged.
The authored choice and warp likewise admitted no field Move from the held direction.
All three fixed cases passed on Godot 4.7.2 Mono with Dummy audio. The repeat case logged an
ObjectDB cleanup warning at exit. The cause and physical device behavior remain **Unknown**.

### Successful-step continuity (#1585)

Adapter-owned held-step chaining submits the next `Move` on the same logical tick/frame when an
owned step completes at ordinary input without queuing future steps.

- **Pre-`#2287` observer caveat:** `SF2_CONTROL_CASE=cadence` / `cadence-focus` in
  `engine_exploration_control_observation.gd` sends raw `KEY_F10` (lines 389–393) expecting
  `SystemMenuView`. Under `#2287`, default `Menu` is `Escape`/`Start`, so `cadence` requires an
  explicit legacy `menu: {"keys":["F10"],"buttons":[],"axes":["RightX+"]}` row in
  `--input-settings` ([Input Remapping](../godot/input-remapping.md#bounded-ordinary-input-observation)).
  Historical `#1585` timing tables and `local/issue1585/*` receipts live in
  [Historical Records](../evidence/field-program-verification-records.md#successful-step-continuity-1585).

---

## Dialogue Reflow, Confirm, D1 Pause, and Join Music

### Source line reflow observation

Owning contract: [Source line reflow (#1583)](../godot/presentation.md#source-line-reflow-1583) and
the 4,267-pair [full-corpus layout review](../evidence/dialogue-corpus-layout.md).

Active **authored** cases in
[`engine_dialogue_reflow_observation.gd`](../../game/probes/engine_dialogue_reflow_observation.gd)
(`field`, `field-zh`, `field-portrait`, `field-portrait-zh`, `field-name-zh`, `field-long`,
`field-long-portrait-zh`, `field-wide-portrait-zh`, `w1`, `choice`, `choice-zh`) set `1920×1080`
(`2560×1440` for `field-wide-portrait-zh`), read the fixed 36-unit body via
`SettingsNav.BODY_SIZE`, generate their finite authored package + `zh-CN` display
overlay before `Main.tscn`, and use `KEY_ENTER` / `KEY_X`. From the **repository root** with a
fresh ignored `$run` and a format-1 `$inputSettings` JSON whose `language` matches
`SF2_REFLOW_LOCALE` (`{"formatVersion":1,"language":"zh-CN","textMode":"adjustable","charactersPerSecond":120}`):

```powershell
$env:SF2_EXPLORATION_OBSERVATION_OUTPUT = Join-Path $run 'reflow.json'
$env:SF2_READING_PACKAGE = Join-Path $run 'package.json'
$env:SF2_REFLOW_LOCALE = 'zh-CN' # or 'en' (must match $inputSettings language)
$env:SF2_READING_CASE = 'field-portrait-zh' # use --resolution 2560x1440 for field-wide-portrait-zh
& $env:GODOT_BIN --headless --max-fps 60 --resolution 1920x1080 `
  --path remake/game --rendering-method gl_compatibility --audio-driver Dummy `
  --log-file (Join-Path $run 'godot.log') `
  --script res://probes/engine_dialogue_reflow_observation.gd -- `
  --authored-package $env:SF2_READING_PACKAGE --input-settings $inputSettings
```

Use default keyboard bindings for the observer. Require exit 0, `passed: true`, and clean `godot.log`.
For a resolver change, use `LocalizationDisplayTests` in the dedicated engine project.

**Historical / superseded sub-cases (do not use as active entry checks):** `entry`, `entry-zh`, and
`entry-switch` expect `SessionEntryView` on frame 2 without pre-title opening (`#2252`) and hardcode
30px body text from that build. Their `#1583` evidence is archived in
[Historical Records](../evidence/field-program-verification-records.md#source-line-reflow-and-confirm--historical-records).

### Ordinary dialogue Confirm observation

Owning contract: [Ordinary dialogue Confirm](../godot/presentation.md#ordinary-dialogue-confirm) and
[Confirm during field story waits](../application/session-and-programs.md#confirm-during-field-story-waits).

The authored `field-join` branch of the [Confirm probe](../../game/probes/engine_dialogue_confirm_observation.gd)
checks Confirm during recruitment music and returns before the old Escape assertion. Use the following command
for that branch. The other authored Confirm cases run a superseded check that Escape leaves the same reading
token live. Their invocations and results are historical. The private Galam branch also returns early and
retains its historical fixture boundary below. For mapped Cancel at an eligible field reading, use the
[segment skip reproduction](../application/dialogue-skip-design.md#reproduce-the-field-slice).
Run from the repository root with fresh ignored `$run` and adjustable 120 cps `$inputSettings`.

```powershell
$env:SF2_EXPLORATION_OBSERVATION_OUTPUT = Join-Path $run 'confirm.json'
$env:SF2_READING_PACKAGE = Join-Path $run 'package.json'
$env:SF2_READING_CASE = 'field-join'
& $env:GODOT_BIN --headless --max-fps 60 --resolution 1920x1080 `
  --path remake/game --rendering-method gl_compatibility --audio-driver Dummy `
  --log-file (Join-Path $run 'godot.log') `
  --script res://probes/engine_dialogue_confirm_observation.gd -- `
  --authored-package $env:SF2_READING_PACKAGE --input-settings $inputSettings
```

Require exit 0, `passed: true`, and zero native/script errors (45 s bound per serial run).

#### Confirm during D1 and recruitment

- **Engine unit filter (from `remake/`):**
  ```powershell
  & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj `
    --configuration Release --no-restore `
    --filter 'FullyQualifiedName~ExplorationMusicTests|FullyQualifiedName~ExplorationTextWaitTests|FullyQualifiedName~ServiceGreetingTests'
  ```
- The authored `field-join` run above verifies that fresh Confirm shortens the recruitment cue and leaves
  the subsequent text acknowledgement pending. The D1 engine filter above covers interruption of the pause.
- **Historical private case:** `private-galam-pause` (`#2073`, using derived `issue2091` candidate
  world and `issue2049` kitchen save seed) is archived in
  [Historical Records](../evidence/field-program-verification-records.md#source-line-reflow-and-confirm--historical-records).

### Scripted Yes/No choice

Use `SF2_READING_CASE=choice` with English settings or `choice-zh` with Simplified Chinese in
the [authored reflow recipe](#source-line-reflow-observation). The observer uses Enter to reach
the question, compares its resolved locale across the reading-to-choice handoff and uses X to
decline. Require return to ordinary input. This authored check covers question retention and
decline. The source choice's automatic entry and release phases have a separate
[historical record](../evidence/field-program-verification-records.md#consumer-boundary-choice-raw-text--modern-finite-music-records).

For a focused projection and gesture check, open F2 → Show Yes / No, or start the tracked
[preview launcher](../../game/probes/previews/README.md#run-from-the-repository-root) with
`--dialogue-choice`. Confirm through the practice invitation and use a fresh gesture on Yes
or No. On a separate attempt use the installed Back or complete a right click at a ready
choice. Check that the prior reading gesture cannot answer, the projected answer matches
the activation, and movement resumes only after the branch returns. F2 uses a portraitless
authored question. Use the [#1606 record](../evidence/presentation-agreement-records.md#production-entry-and-field-dialogue-1606)
for the earlier Map3 portrait observation. [Choice specification](../godot/presentation.md#scripted-yesno-choice)

### Field reader reading sizes (#2457)

For [F2](../../game/probes/previews/README.md#review-dialogue-and-choices), check the question
at 1920×1080 and 3560×2089 in both languages. Keep the same choice token through resize,
check the 36-unit labels and 29-unit dock, then click the scaled answer. Compare the
portrait and its backing against the body and answers. Both must be absent on the
authored-only sample. For the named case, start the registered campaign on Map46 at
(17,8) facing up with flags 0, 1, 2, 32, 33, 34, 411 and 707. Talk to the seated member
(3524), check the name above the body and confirm. Through portrait movement and text
close the portrait stays 32 units below the frame top. At field control the name and
texture are clear. Use the [speaker handoff](../evidence/portrait-dialogue-close.md#ordinary-confirmation-and-speaker-handoff)
for the following portraitless window.

Use the [locked Debug adapter](../development-and-verification.md#locked-net-workflow) on the
native unshown Windows desktop with Dummy audio and a fresh external save namespace and log
directory per case. Load the [format-1 editable preferences](host.md#entry-and-host-reading-size-cases)
with English, Instant text and background playback enabled. Use the default
keyboard bindings. Keep the preference in the disposable namespace so the Search case can use
actual Settings Apply and Cancel. Start at 1920×1080.

| Case and observer | Startup fixture | Required observations |
| --- | --- | --- |
| `SF2_HOST_UI_CASE=reading-search`, `engine_objective_guidance_observation.gd`, `SF2_HOST_UI_OUTPUT` | Use the [current private selection](debug-port.md#preparing-a-progression-start) and `--private-campaign-start` with the [school start](../godot/field-and-shop.md#field-guidance-and-shared-footer-2457). Include a nonblank `controlledBoundary` in the format-1 envelope. | Start in Simplified Chinese, or apply Simplified Chinese from the English preference. Compare the same session, flags and wait across Apply if used. At an actual 1600×900 client take the ordinary school route and select Search in Adventure. Check F128 and item word 0, the active field panel body and hint, release on the same token, and fresh Confirm returning field control. |
| `SF2_VIEWPORT_CASE=reader-choice`, `engine_story_dialogue_observation.gd`, `SF2_VIEWPORT_OUTPUT` | Use `--authored-package` with an ignored copy of [harbor-arrival.json](../../content/authored/harbor-arrival.json). Set only `battle` on the `yard-map` entry in `world.maps` to null. This keeps the transfer and arrival program with a free field destination. | Measure question, Yes, No and the hint with the choice open at 1920×1080 and on the first frame after resizing to 3800×2100. Check the same question, token and flags across resize. Focus No and Cancel, then move and return to the same interaction. Focus Yes and Confirm. Require F10, the authored transfer, and fresh movement in the same session. |
| `SF2_VIEWPORT_CASE=reader-failure`, `engine_story_dialogue_observation.gd`, `SF2_VIEWPORT_OUTPUT` | Use `--authored-package` with a separate ignored copy of the same tracked package. In `world.programs` insert `{"op":"wait-text-input"}` just after `show-text` in `invitation`. | Acknowledge the normal question and observe the existing `text-input-without-window` stop. Measure its diagnostic and exit hint, check that Confirm and Cancel leave the stopped state and diagnostic intact, then click the persistent Menu and exit through ordinary Quit. |

Pass `--script res://probes/<observer>` before the Godot user-argument delimiter `--` and pass
the startup fixture after it. The [native launcher recipe](#native-guidance-launcher)
uses the existing Windows desktop runner. Set `SF2_SAVE_NAMESPACE` to an `issue2457-*`
name for Search. The original authored fixture and installed private inputs are read-only.

Require a focused native client, the expected-size mounted labels and complete shaped glyph
bounds in their reading regions. Check presentation ownership and the actual next input boundary.
Free field time can advance during settings transitions, so compare the relevant state and wait.
Read the finite JSON receipt together with exit 0 and clean Godot and stderr logs. The cases
use ordinary Quit and collect no screenshots. [Observations and failed runs](../evidence/field-program-verification-records.md#field-reader-reading-size-observations-2457)

#### Source-bound choice reading sizes

Use the same native launcher, locked Debug adapter and editable English preferences above,
with `--rendering-method gl_compatibility --max-fps 120`. Use the registered
[campaign selection](../content/metadata/selection.json) and pass
`-- --private-campaign-start <absolute messenger start>`. Use a format-1 envelope with a
nonblank `controlledBoundary` and this `start`:

```json
{
  "map": "map-3",
  "player": "entity-0",
  "position": { "x": 43, "y": 11 },
  "facing": 1,
  "speed": 32,
  "flags": [0, 32, 601, 602],
  "textSettings": { "messageSpeed": 2, "mouthControl": 0, "viewSpeed": 0 }
}
```

Use `engine_story_dialogue_observation.gd`, a fresh `SF2_VIEWPORT_OUTPUT` and disposable
namespace for each of `SF2_VIEWPORT_CASE=reader-source-yes` and `reader-source-no`. Up enters
Zone 8 from the adjacent tile. Confirm the ordinary script readings and hold the acknowledgement
of text 531 through choice opening until the same token waits for release. Measure the visible
field reader at 1920×1080 after release. The Yes case also reads it on the first frame at
3800×2100. Require contained and disjoint question, choice and hint regions, 36/36/36/29 and
the same question, flags and token through resize. Right and Left change focus without
answering. Fresh Enter takes Yes to text 535 with F89 set. Fresh X takes No to text 532 with
F89 clear. X maps only to Cancel under this setup. Both branches clear the choice, retain
the session and exit through the persistent Menu and ordinary Quit.
[Native source-bound record](../evidence/field-program-verification-records.md#source-bound-choice-reading-size-observations-2457)

### Skip and input handoff

Use the [field segment-skip reproduction](../application/dialogue-skip-design.md#reproduce-the-field-slice)
and its named cases for the installed selection. Compare ordinary acknowledgement and a new
mapped Cancel at the same eligible reading. Read the projected hint, wait and next input
owner. Hold through the handoff, release, then send a fresh action. Confirm the held gesture
neither answers a new choice nor activates walking, a command or a newly presented reading.
The [accepted outcome and region cases](../application/dialogue-skip-design.md#outcome-and-region-comparison)
cover the battle-specific owners and keep their case prerequisites. Opening/Witch skip uses
the [ordinary entry method](host.md#ordinary-opening-title-and-witch).
[Skip specification](../godot/presentation.md#scripted-skip-and-input-handoff)

---

## Scene Visible Area Observation

Owning contracts: [Display Composition Contract](../godot/display-composition-contract.md) and
[Battle08 New Granseal Handoff](../application/battle08-new-granseal.md#acceptance-evidence).

- **Authored main-plane/parallax/quake clip check (`engine_scene_visibility_observation.gd`):**
  Static-checked at `1920×1080` (`SF2_VISIBILITY_CASE=authored`), generating a self-contained
  authored fixture from `harbor-arrival.json` (layer 255 main plane, half-parallax B, detached/
  followed cameras, quake ±2) before mounting `Main.tscn`. From the **repository root** with fresh
  ignored `$run` and version-1 instant `$settings`:
  ```powershell
  $env:SF2_VISIBILITY_CASE = 'authored'
  $env:SF2_VISIBILITY_CHECK = '1'
  $env:SF2_VISIBILITY_PACKAGE = Join-Path $run 'visibility.json'
  $env:SF2_EXPLORATION_OBSERVATION_OUTPUT = Join-Path $run 'native.json'
  & $env:GODOT_BIN --headless --fixed-fps 60 --resolution 1920x1080 --path remake/game `
    --audio-driver Dummy --log-file (Join-Path $run 'godot.log') `
    --script res://probes/engine_scene_visibility_observation.gd -- `
    --authored-package $env:SF2_VISIBILITY_PACKAGE --input-settings $settings
  ```
  Require exit 0, `passed: true`, zero native errors, and `cameraProjection.legalScreen` enclosing
  all bounded `ReadLayoutRegion` draws.
- **Battle08 victory scene coordinates & widescreen terrain (`#2414`, accepted `fcac6b25`):** Use
  `debug_dev.py --campaign-field <start>` with the tracked four-role media selection and read
  `observe state` at 1920×1080 and 3840×2160 while holding dialogue 2468, then advance through
  `Map73` to settled `Map7 (11,7) -> (11,6)`
  ([exact controlled start and acceptance evidence](../application/battle08-new-granseal.md#acceptance-evidence)).
  This verifies the controlled North Cliff victory and Map7 handoff only—not full natural campaign
  progression or later post-battle routes.
- **Historical `#1589` private `school-trigger` / `transition` cases:** Require a manually edited
  `map3-sarah-start.json` + legacy `SF2_PRIVATE_*` world selections; preserved in
  [Historical Records](../evidence/field-program-verification-records.md#scene-visible-area--historical-1589-private-records).

---

## Exploration controls and Adventure

The [field specification](../godot/field-and-shop.md#exploration-controls) covers the footer,
Adventure and Search. Use the [locked adapter workflow](../development-and-verification.md#locked-net-workflow)
and [registered environment](../../../docs/operations/local-private-inputs.md) when changing a
production surface. Select compatible inputs read-only, an owned ignored report directory and
worktree app data and TEMP. Use a fresh disposable save namespace outside Git. Use the
[Debug Port](debug-port.md#development-default) for a live spot check of the relevant admission,
pause, selection, release and return. Keep runtime state and error observations.

For the dedicated preview use [DesignPreview](../../game/probes/previews/README.md#run-from-the-repository-root).
F7 (`--field`) opens the sample Adventure facing the sign. Select Search, acknowledge the
response and verify movement after release. The connected Search receipt check is
[Opening Search and receipts](#opening-search-and-receipts).

The [field chrome observer](../../game/probes/field_chrome_observation.gd) needs the registered
world, scene, entry and catalogs and a test copy of a settled ordinary field save in slot 1
(the recorded route used Ribble F708). Use an isolated `issue1764-*` namespace with writable input
preferences for Settings Apply. Use instant text.
The default case starts in zh-CN. The reverse case starts in English with Cancel on B and
Accelerate on Q / RightY−.

```powershell
$env:SF2_HOST_UI_OUTPUT = Join-Path $freshRun 'field-chrome.json'
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --resolution 1920x1080 `
  --path remake/game --script res://probes/field_chrome_observation.gd --log-file (Join-Path $freshRun 'godot.log')
```

Inspect the actual mounted captions, button and child bounds, tooltip, current bindings,
speed hold/release, Adventure/Member/Item navigation, retained Item row and usable return.
The probe tests a complete click and a press invalidated by relayout. See the
[earlier controls results and failures](../evidence/field-program-verification-records.md#field-controls-and-adventure-records).
For the original host menu input driver and its legacy key assumptions, see its
[versioned record](../evidence/host-verification-records.md#display-layer-system-menu-church--exploration-menu-observations).
The direct `engine_field_menu_observation.gd` driver retains hardcoded F10 and Escape cases.
Use compatible bindings from that record when reproducing those cases.

### Field Member observation

Use F5 Members (`--members`) to browse the [shared member page](../godot/battle-ui-composition.md#shared-member-page-2154),
and F5 → Show Preparation (`--prepare`) to exercise the authored Prepare path. Inspect a
slot, open Prepare, then Back to the same actor, pane and slot. F5 Supplies shares an authored
shop session and can show the unavailable Prepare result. See the
[shared roster observation](../godot/battle-ui-composition.md#reproduce-the-shared-roster) for the
14-member scroll/gesture case, and the
[historical capacity and trade record](../evidence/field-program-verification-records.md#four-slot-capacity-and-trade-record)
for the versioned stress fixture that spans Member and Shop.

From settled input in an ordinary field session, open Member, Magic and Item through Adventure,
then open Member with the mapped Party shortcut. Check the applicable footer actions, current
records and gold, and Back to the originating Adventure row or ordinary field input. For the
older wide-name Galam measurement, see the
[versioned member footer recipe and results](../evidence/field-program-verification-records.md#field-member-records).

### Prepare command observation

For the authored sample select **F5 Members → Show Preparation** or `-- --prepare` in
[DesignPreview](../../game/probes/previews/README.md). Confirm **Prepare…** on Medic A.
Inspect the command captions, choose **Give / exchange → Practice Leaf → recipient**, then Back
to the selected slot and member. Check the empty Magic list and its Back.

The [Prepare observer](../../game/probes/engine_prepare_commands_observation.gd) has a
text-only `prepare-authored` case. Copy the tracked `remake/content/authored/localization-pilot.json`
to ignored scratch with `start.program` removed. Set `$ignoredAuthoredInput` to its absolute
path and use isolated English input settings at `$prepareSettings`. The observer uses E for Party,
Enter for Confirm and Escape for gameplay Cancel. Give the host Menu a separate binding.

```powershell
$env:SF2_VIEWPORT_CASE = 'prepare-authored'
$env:SF2_PREPARE_LANGUAGE = 'en'
$env:SF2_VIEWPORT_OUTPUT = $freshIgnoredReport
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --quit-after 5200 --path remake/game `
  --log-file $godotLog --script res://probes/engine_prepare_commands_observation.gd -- `
  --input-settings $prepareSettings --authored-package $ignoredAuthoredInput
```

Check five visible text-only rows and Back to the member sheet. Require exit 0, `passed:true`,
empty failure and unavailable lists and no native errors. The private Map16 art, Reduced Flash,
populated choices and direct caller results are historical observations tied to the
[versioned #2123 recipe](../evidence/field-program-verification-records.md#prepare-command-records).

### Field preparation input and transactions

Use [`engine_field_service_ui_observation.gd`](../../game/probes/engine_field_service_ui_observation.gd)
with the Debug adapter and isolated launch environment above. Leave `SF2_INSPECTION_START`
unset so the driver follows ordinary authored admission. This `localization-pilot` variation
covers the field consumer with no additional assets:

```powershell
$case = Get-Content remake/content/authored/localization-pilot.json -Raw -Encoding utf8 | ConvertFrom-Json -AsHashtable
$case.start.Remove('program')
$case.start.position = @{ x = 2; y = 2 }
$case.start.facing = 2
$case.battle.actors[0].items = @(0, 0)
$case.battle.actors[1].items = @(0, 0, 0, 0) # use @() for transfer into a free slot
$case | ConvertTo-Json -Depth 100 | Set-Content -LiteralPath $ignoredAuthoredInput -Encoding utf8
$env:SF2_FIELD_MENU_CASE = 'field'
$env:SF2_FIELD_UI_FULL = '1' # omit for the free-slot case
$env:SF2_FIELD_MENU_OUTPUT = $freshIgnoredReport
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 60 --resolution 1920x1080 `
  --path remake/game --script res://probes/engine_field_service_ui_observation.gd -- `
  --authored-package $ignoredAuthoredInput --input-settings $instantEnglishOrChineseSettings
```

For remapped Confirm and Cancel, supply F5 and F6 in the input settings and set
`SF2_FIELD_UI_REMAP=1`. For long preparation text, set `SF2_FIELD_UI_LONG=1` and replace
`Practice Leaf` consistently in the ignored variation with a legal long name (up to 64 characters).
Set the report, absolute fixture and settings paths before launch. Check exit 0, `pass:true`,
an empty failure list, live state and runtime errors. Observe four slot identities, Give with
room and explicit full-pack exchange, cancellation and retained selection, one confirmed mutation
and return to usable field control. An empty slot must never reuse the previous selected item.
The supported outcomes and limits are in the
[field preparation record](../evidence/field-program-verification-records.md#field-preparation-and-shop-record).
Use the [field preparation rules](../application/opening-session-lifecycle.md#implemented-field-preparation)
and the owning `FieldInventoryTests` for changes to transaction behavior.

## Selected item description verification

### Item-purpose reader observation

The [Debug observer](../../game/probes/engine_item_description_observation.gd) mounts production
`Main.tscn`. Its `purpose-ribble` and `purpose-desktop` modes use the ordinary
[read-only seed route](../../game/src/Entry/OpeningPersistenceHost.cs) with `--load-save`.
Use the [locked Debug workflow](../development-and-verification.md#locked-net-workflow) and the
registered selection for current checks. To review naming independently, set
`SF2_DISPLAY_CATALOG` to a candidate compatible with the world for this process.
The official default comes from the [release selection](../content/metadata/selection.json).

| Mode | Controlled field input and packs in slot order |
| --- | --- |
| `purpose-ribble` | Map8 (15,19), Up, after acquisition (F152) with F731 clear. Bowie holds his equipped sword, Medical Herb, Wooden Panel and an empty slot. |
| `purpose-desktop` | Map22 (25,11), Up, after the reward chest (F212/F522/F776–778) with F779 clear. Bowie holds Pegasus Wing, Warrior Pride, Silver Tank and Secret Book. Sarah holds Vigor Ball, Cotton Balloon, Medical Herb and an empty slot. The promotion materials are controlled inventory. |

Use the [controlled progression start](debug-port.md#preparing-a-progression-start) as the
field-input boundary. Prepare the disposable v8 seeds from the `OpeningNewGameReader`
party with seeds 305441741 and 305397760, its spell books, the slot overrides above and 60 gold.
Begin with `entity-0`, speed 32, the admitted map base palette, New Game text settings, zero
steps and Map3 refuge. Use the party's New Game policy for the settled record.

- Ribble uses F0–10, F32–42, F458–465, F508–515, F64, F67, F68, F80, F152, F411, F700–702,
  F705–710, F712–716, F718, F728–730, F732 and F799.
- Desktop adds F11–14, F43, F65, F147, F212, F466–472, F516–522, F725, F731, F751,
  F774 and F776–778.

At ordinary input, settle ambient actions with `WaitAtInput` and acknowledge pending sprite
requests by slot and request ID. Capture the field snapshot with `GameSession.CaptureFieldSnapshot`
and write it with `OpeningSaveJson.WriteRecord`. Put the seed at an absolute ignored path
outside the save namespace. Give each process isolated app-data and TEMP, a fresh disposable
save and preferences namespace, and a fresh ignored `SF2_ITEM_DESCRIPTION_OUTPUT`. Start the
namespace with format-1 preferences, `language="en"`, `modernGuidance=true`,
`runInBackground=true` and installed gameplay Cancel distinct from System Menu. Set `SF2_ITEM_DESCRIPTION_CASE` to the case above.

```powershell
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --path remake/game `
    --script res://probes/engine_item_description_observation.gd -- --load-save $seed
```

The purpose modes set their own 1920×1080 viewport, open Member → Items through mapped input,
and switch locale through ordinary Settings. Check the objective, item identity, complete
36-unit description, neighboring geometry and any overflow. Both locale passes must return to
ordinary control with the same packs, flags and gold. Record exit status and diagnostics
separately. The entry was checked statically. Earlier seed and catalog results apply to the
[recorded content pair and observations](../evidence/field-program-verification-records.md#item-purpose-reader-observations-2483).

### Earlier Party, Shop and Battle02 recipe

The observer's earlier `party`, `shop` and `battle` modes used a controlled Galam start
and an edited disposable Battle02 slot. The first two call `StartPreVoyageLocalizationObservation`,
a local Debug probe entry excluded from ExportRelease. Parts of the Prepare and Shop checks
still default to a 30-unit assertion. The earlier Battle02 slot was prepared against its own
registered content. Use the
[pinned case table, inputs and command](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/470ae6232e62124a9b3920795388b50c63e77af2/remake/docs/godot/ui-design-language.md#observe-the-selected-item-pages)
as the historical recipe. For current coverage use the
[Field Member](#field-member-observation), [Prepare](#field-preparation-input-and-transactions),
[Shop](#shop-service-observation) and [Battle Item](battle-ui.md#command-rows-and-reading) methods.

### Localized Wooden Panel candidate

Load the registered input configuration from the task checkout. Use the retained
`campaign-zh-cn-elven-village-v1` display role as the predecessor and the registered full-text
name authority as the identity check. The [producer](../../../src/sf2tool/remake_localization.py) checks locale, namespace/index and
the source name before writing to a fresh ignored directory. Run from the checkout root with
the locked Python environment. This derives a review candidate from the recorded predecessor.
Selection belongs to the [release workflow](../content/asset-production-guide.md#7-validate-a-candidate-and-request-selection-cutover).

```powershell
. ./local/private-inputs.ps1
$base = Join-Path $env:SF2_SHARED_INPUT_ROOT 'media/display-catalog/campaign-zh-cn-elven-village-v1/world.zh-CN.json'
$names = Join-Path $env:SF2_SHARED_INPUT_ROOT 'sources/localization/v1/full-text/names.zh-CN.jsonl'
$out = Join-Path (Get-Location).Path 'local/item-purpose-review/catalog'
uv run python -m sf2tool.remake_localization --scope wooden-panel-name `
    --base-catalog $base --names $names --output $out
if ($LASTEXITCODE -ne 0) { throw 'Catalog derivation failed' }
$utf8 = [Text.UTF8Encoding]::new($false, $true)
$old = $utf8.GetString([IO.File]::ReadAllBytes($base))
$new = $utf8.GetString([IO.File]::ReadAllBytes((Join-Path $out 'world.zh-CN.json')))
$row = '{"namespace":"name.item","index":112,"text":"木板"}'
$replacement = '{"namespace":"name.item","index":112,"text":"木质面板"}'
if ([regex]::Matches($old, [regex]::Escape($row)).Count -ne 1 -or
    -not [string]::Equals($old.Replace($row, $replacement), $new, [StringComparison]::Ordinal)) {
    throw 'Expected one Wooden Panel name change'
}
```

The exact comparison covers all message content and order, other names and the final newline.
Content compatibility belongs to the production
[display catalog reader](../../src/Sf2.Remake.Content/Localization/DisplayCatalogReader.cs)
with the applicable world selection. See the
[recorded derivation and publication](../evidence/field-program-verification-records.md#wooden-panel-naming-receipt-2483).

## Church and Shop verification

Use the [service page specifications](../godot/field-and-shop.md#church-services) to select
the affected phase and its parent. Start with a compatible [locked Debug adapter](../development-and-verification.md#locked-net-workflow)
and [isolated environment](#exploration-controls-and-adventure). Use a fresh external save
namespace and worktree-local reports. Read the live wait, focus, offer, gold, pack and error
state as applicable. Use mapped gameplay input and verify input after the caller returns.
The historical matches and failures live in the
[service observation records](../evidence/field-program-verification-records.md#church-service-records).

### Church service observation

- **Practice page.** Use [F3 Church](../../game/probes/previews/README.md#run-from-the-repository-root)
  or `-- --church` for Raise, decline/payment, unsupported Promote and its reason. Check that
  root focus survives the refusal and a held Confirm crosses neither the offer nor result gate.
- **Bounded authored input.** In an ignored copy of
  [localization-pilot.json](../../content/authored/localization-pilot.json), set only
  `start.program` to `{"program":"practice-church","instruction":0}`. Use Debug and
  [engine_compact_commands_observation.gd](../../game/probes/engine_compact_commands_observation.gd)
  with `SF2_COMPACT_CASE=authored-church` and a fresh `SF2_VIEWPORT_OUTPUT`. This authored
  mode enters through `--authored-package`. Record may reach shared slots or the host error.
  Check that Back restores field input from either outcome.
- **Connected caller.** Use a compatible ordinary campaign Continue at an admitted Church and
  a disposable save copy. Talk, finish the greeting, compare quote member/condition/cost/gold,
  exercise decline or a legal payment, and confirm the correct next offer or service focus.
  For Record, finish the caller, check the shared [Save admission](host.md#numbered-save-main-state-and-input-checks)
  and return to ordinary field input. Use the [promotion reproduction](../application/church-promotion-design.md#playable-hero-and-reproduction)
  for actual member selection and class offers. Sampled private controlled recipes are pinned
  in the [Church record](../evidence/field-program-verification-records.md#church-service-records).

```powershell
$env:SF2_COMPACT_CASE = 'authored-church'
$env:SF2_VIEWPORT_OUTPUT = $freshIgnoredReport
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --resolution 1920x1080 `
  --path remake/game --script res://probes/engine_compact_commands_observation.gd -- `
  --authored-package $ignoredAuthoredChurchInput --input-settings $instantSettings
```

Read `passed`, failure details and the native log along with the exit code. The authored case
does not establish a connected saveable visit. For service behavior changes, run the affected
`FieldServiceTests` cases through the [locked engine test workflow](#focused-engine-behavior-filters-and-source-checks).

### Shop service observation

- **Trade and caller return.** Use [F6 Shop](../../game/probes/previews/README.md#run-from-the-repository-root)
  or `-- --shop`. Buy an item for a recipient with room. Confirm exact gold and the item in
  F5 Supplies of the same session. Return to Shop, Sell from the changed pack, and verify Cancel
  at the Sell quote returns to the owner. Submit a fresh quote and inspect the actual removal
  and proceeds. Check root Cancel and the next usable field input through a compatible
  ordinary merchant caller. A full pack and short balance should remain able to reach their
  purchase quotes, with unchanged pending and final funds on refusal.
- **Reading and actual clicks.** Use the Debug
  [service UI driver](../../game/probes/engine_field_service_ui_observation.gd) in the normal
  authored startup below. The `shop` typography case checks resized pointer hits, Buy quote
  Back, Sell slots and ordinary return. The `shop-type-followup` case needs an ignored copy
  with `battle.actors[0].items` set to `[0,127,127,127]` to reach the undamaged Repair refusal.
  The follow-up also checks unavailable Deals, Back and ordinary Quit. For a zh-CN replay, use
  isolated input preferences with instant text and the current bindings.
- **Connected services.** For legal successful Repair use the
  [equipment owner](../domain/equipment-use-repair-design.md#implemented-ring-loop-and-ordinary-reproduction).
  For rare stock, use an ordinary Continue with compatible vendor and custody data. Observe
  the existing item/stock identity through decline, repurchase or refusal, caller exit and
  cold Continue in the same disposable namespace if persistence is affected. The
  [Hassan record](../evidence/field-program-verification-records.md#hassan-deals-and-cold-continue-record)
  identifies the historical inputs and private runner. [Shop business rules](../application/session-and-programs.md#rare-stock-and-deals-repurchase)

```powershell
Remove-Item Env:SF2_INSPECTION_START -ErrorAction SilentlyContinue
$env:SF2_FIELD_UI_TYPE = '1'
$env:SF2_FIELD_MENU_CASE = 'shop' # use shop-type-followup with the occupied-slot variant
$env:SF2_FIELD_MENU_OUTPUT = $freshIgnoredReport
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --resolution 1920x1080 `
  --path remake/game --script res://probes/engine_field_service_ui_observation.gd -- `
  --authored-package $shopInput
```

Point `$shopInput` at the absolute
[shop-supplies.json](../../content/authored/shop-supplies.json) or the applicable ignored
variant. Require exit 0, `pass:true`, no failures, and clean runtime error output. For
transaction changes, use the affected `ShopServiceTests` cases through the
[locked engine test workflow](#focused-engine-behavior-filters-and-source-checks).
The earlier private Galam and plain `shop_flow` recipes carry old assertions that expect
Repair to refuse at the root. The current presenter opens owner selection.
[Historical Shop coverage](../evidence/field-program-verification-records.md#shop-service-records)

## Adventure Depot

Use the [registered four roles](debug-port.md#preparing-a-progression-start) with the
[isolated Debug workflow](../development-and-verification.md#locked-net-workflow).
Check [entry and returns](../application/caravan-services-design.md#application-entry-and-return)
through the [shared controls](../godot/field-and-shop.md#adventure-depot).

**Confirmed in the remake, #3007.** Ordinary English New Game reached Map3 (56,3).
Wait for initial sprite requests to settle without walking. Adventure → Depot started on Look,
with only Deposit and Retrieve below it. Back from the Herb slot and donor preserved both
stores. Depositing slot 2 changed the pack from `[199,0,127,127]` to `[199,127,127,127]`.
Save to a new slot and quit normally. Select that v8 slot on cold Continue, distinct from
the v1 New Game record. A separate Simplified Chinese process opened Depot by pointer,
appraised Herb ×1 and retrieved it. The original pack returned and storage was empty.
Holding Back at Depot restored Adventure on row five with no tick. A fresh Back returned
to walking. Gold, flags including clear F65, membership, Deals and OnceFlags were unchanged.

For both languages, use separate disposable controlled v8 copies with pack `[199,61,403,127]`,
Herb ×2 and intact Power Ring ×1 in storage, F518 clear. The Sword refusal retained the slot
and both stores. Depositing the worn broken Ring produced a separate broken ×1 row (275).
Back then Up reached Search, which submitted to `FieldSearchWait`.

For engine changes select the affected cases in
[CaravanDepotServiceTests](../../tests/Sf2.Remake.Engine.Tests/CaravanDepotServiceTests.cs)
and [CaravanWorldServiceTests](../../tests/Sf2.Remake.Engine.Tests/CaravanWorldServiceTests.cs).
They cover entry exclusions, stale and cross-service commands, both outgoing Sword and curse
paths, stored Sword retrieval, held Panel use, damage and stats, NPC return and the aligned
vehicle program. The vehicle retrieves an Adventure deposit and Adventure sees the removal.
These are controlled starts. Natural travel from the opening through Taros, a continuous
Battle18 to Map68 transfer and a fresh native Map26 visit remain unverified here.
Reuse [stack and save checks](#connected-caravan-observation) for unchanged persistence.

## Caravan service verification

Choose the affected [Caravan page](../application/caravan-services-design.md) and its immediate
parent. For runtime checks, use the [locked Debug adapter](../development-and-verification.md#locked-net-workflow)
and [isolated environment](#exploration-controls-and-adventure). Keep registered inputs read-only,
with separate worktree-local reports and disposable save destinations. These routes use live
state, mapped input, projection and runtime errors. Historical candidate commands and outcomes
are in the [Caravan records](../evidence/field-program-verification-records.md#caravan-formation-and-caller-records).

### Caravan service observation

Use [`launch_preview.py`](../../game/probes/previews/launch_preview.py) and the
[Caravan launch recipe](../../game/probes/previews/README.md#caravan-sample) to load the
registered campaign selection (`selection.json`) with the tracked Map26 start
[`caravan-map26-start.json`](../../game/probes/previews/caravan-map26-start.json) via
`PrivateExplorationReader.CampaignStart`. Selecting **Caravan** in the top scene dropdown (`F11` or
`-- --caravan`) auto-enters `CaravanServiceView` via ordinary Confirm (`Esc` exits back to Map26);
use **Reset** to reload between checks and the toolbar or `--canvas` to switch canvas sizes. Run
[`ui_preview_geometry_observation.gd`](../../game/probes/previews/ui_preview_geometry_observation.gd)
for bounded geometry, resize, nested Back and Join checks across `DesignPreview` and native
`Main.tscn`. Explicit `SF2_CARAVAN_PREVIEW_SEED` remains a legacy Continue fallback. This preview
is included in Debug and excluded from `ExportRelease`.

After the service and action hints settle, check the following at 1920×1080 and 3560×2089
in English and Simplified Chinese. Click each root symbol (add member, chest, pack, remove
member), then return with the mapped Back action. The gold outline follows the focused row
with keyboard and gamepad movement too. On Join and Purge, compare the first reserve and
first active member with their pack titles. The same member keeps their portrait in Depot
and Item pickers. Missing portraits leave the name and availability intact. Text-only action
lists clear the previous symbol, and occupied slots and stored stacks keep their item icons.

| Affected check | Input and observation |
| --- | --- |
| Formation | Inspect a reserve and its pack, deploy if appropriate, and acknowledge the result. Back to root, try Purge on Bowie and verify the refusal preserves deployment. Check return focus and that a held Confirm does not submit a second action. |
| Depot | Deposit the same item from two packs. Check the compacted slots, a single ×2 row and Look. Retrieve one copy and check focus on the remaining ×1 row. Check equipped and damage markers where available. Use Retrieve with a full recipient to inspect the return-to-Depot prompt. Back from exchange and recipients, then verify the original stored item remains at the same index. |
| Item | Choose Give and select an admitted held item to open the target picker. Select a different member with a full pack to inspect the exchange prompt. Back to targets, then to the owner picker, and verify both packs remain intact. For Use, choose an admitted usable item and cancel at the target before any consumption. Compare the action-specific captions in English and Simplified Chinese. |
| Caller return | Back through the submenu and root. Read the exit line and use fresh field input after release. If checking Save, use only the disposable preview output. |

The original Peter, Bowie, Wooden Sword, Sarah and Brave Apple selections belong to the
[retained preview run](../evidence/field-program-verification-records.md#caravan-preview-and-reading-records).
Choose equivalent legal items and members in the loaded start or seed. For a compatible Map26
controlled reading check, use the tracked
[`caravan-map26-start.json`](../../game/probes/previews/caravan-map26-start.json) (which matches
the Map26 fixture fields below) with the existing Debug
[service UI driver](../../game/probes/engine_field_service_ui_observation.gd) and its
`caravan-type-followup` case, or construct a custom version-1
[controlled campaign envelope](#map72-repeat-zone-observation) with a descriptive
`controlledBoundary`:

| Field | Map26 Caravan fixture |
| --- | --- |
| Map and player | `map-26`, `entity-0` |
| Position, facing and speed | `{"x":11,"y":36}`, `1`, `32` |
| Flags | `[0,1,2,7,32,33,34,212,522,776,777,778,779,780]` |
| Text settings | `{"messageSpeed":3,"mouthControl":0,"viewSpeed":0}` |

Use the [registered campaign media](../content/asset-inventory.md#pre-voyage-package-locations)
and an absolute `$map26Start`. Use current InputMap bindings and set the isolated preferences to
Simplified Chinese and instant text. The mounted body and operation hints use the fixed
[36 and 29 reading roles](../godot/ui-design-language.md#fixed-reading-sizes). Point
`$freshIgnoredReport` and `$nativeLog` at fresh worktree-local outputs.

```powershell
Remove-Item Env:SF2_INSPECTION_START -ErrorAction SilentlyContinue
$env:SF2_FIELD_UI_TYPE = '1'
$env:SF2_FIELD_MENU_CASE = 'caravan-type-followup'
$env:SF2_FIELD_MENU_OUTPUT = $freshIgnoredReport
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --resolution 1920x1080 `
  --path remake/game --script res://probes/engine_field_service_ui_observation.gd `
  --log-file $nativeLog -- `
  --private-campaign-start $map26Start
```

The same driver accepts `map26-type` for the broader (4,36), Up visit. Use x = 4 in the
fixture and inspect the Church stop before Caravan, then Join from reserve and Depot donor
slots before the Give flow.

Check the mounted wait and four-slot pack, fitted footer, Give recipient-to-owner-to-Item-to-root
Back, unchanged pack/custody/flags/gold, usable field return and ordinary Quit. Read the report's
`pass` and failures alongside the process exit and native log.
[Retained reading results](../evidence/field-program-verification-records.md#caravan-preview-and-reading-records)

### Connected Caravan observation

Use a compatible ordinary Continue at the actual Map22 or Map26 NPC, or a settled
[Creed overworld approach](../application/creed-recruitment.md#resources-and-verification).
Visit the actual caller in a disposable save namespace and read the live service wait, flags,
packs, custody and errors as applicable. Exercise a matching successful operation and refusal
or cancellation when those branches can change. For full formation check the chosen joined
reserve, current active Relief, leader protection and retained actor resources. For storage compare
exact donor slot, stored index, return slot and post-operation order. For Use compare selected
slot and target before and after, including consumption on admitted no-effect. Confirm the
greeting and exit speaker, service-specific music return for the vehicle, and usable walking.

When persistence is affected, Save after field return and cold Continue, using the complete
decoded progress where the test concerns persistence. For a battle boundary use the actual next
supported encounter and inspect active placement, carried resources and storage across battle
Save/Continue and return. [Recorded formation, Depot and Item input ancestry](../evidence/field-program-verification-records.md#caravan-formation-and-caller-records)

Use the [locked filtered workflow](#focused-engine-behavior-filters-and-source-checks) for the
affected `CaravanServiceTests` / `CaravanWorldServiceTests` (caller and formation),
`DepotStackTests` / `CaravanInventoryTests` / `CaravanDepotServiceTests` / `CaravanDepotPersistenceTests`
(storage and saves), `BattleSaveReturnTests` (detached outcomes), or `CaravanItemTests` (carried effects and item actions).
The original pinned-source review and fixture routes stay with the
[original-data boundary](../application/caravan-services-design.md#evidence-and-the-first-consumers).

## Objective and pickup guidance

Use the [objective, preference and glint specifications](../godot/objective-guidance.md).
Choose the affected rule, projection, preference or persistence seam. A controlled start
sets up prior history. Drive the subsequent transition, choice, Save or Continue through
ordinary input and read the running state and projection. Compare receipt, process exit
and stderr. Keep the original failure if a setup or observer assertion fails. See the
[versioned observations](../evidence/field-program-verification-records.md#objective-and-pickup-guidance-records).

### Rule selection and catalog checks

Use `FieldGuidanceTests` for ambiguity, follower conditions and read-only queries.
`PreVoyageGuidanceTests` covers the admitted finite rules and `PostVoyageGuidanceTests`
and `NorthernGuidanceTests` cover stable tasks through detours, successor selection and later
boundaries. Use `uv run sf2 verify engine` for affected behavior and `uv run sf2 verify adapter`
for a changed presenter. See the [locked workflow](../development-and-verification.md#locked-net-workflow). The public tests
construct field visits. For the private Map7 v6 reader case, use the four-role resolver
to set `SF2_PRIVATE_EXPLORATION_CONTENT` and the paired battle reader inputs.
For catalog changes, compare keys and placeholder arity/indices across the private
rule bindings, `GameText.Guidance.cs` and both PO catalogs. Include `save.destination.yeel-field`
and compare companion-name handling against the [name owner](../application/localization-design.md#fixed-names-in-modern-guidance).

For the [Moun through Roft rules](../godot/objective-guidance.md#moun-nazca-and-roft), load the
worktree configuration and export the four-role resolver’s
`debug_environment(read_selection(), shared_root())` values to the test process, including
`SF2_DISPLAY_CATALOG` for the paired Chinese catalog. After locked restore, run from `remake/`:

```powershell
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj --no-restore --filter 'FullyQualifiedName~NazcaGuidanceTests|FullyQualifiedName~PostVoyageGuidanceTests.Moun'
```

Check the restored Moun exits, Nazca site and cockpit, crash-site and Dojo visits, and Roft's
greeting, exit and restored visit. These sessions use controlled local starts. The authored
Moun-only and unavailable-scroll cases run without private media. Build the actual adapter for
registration or catalog changes.

For the [Grans road](../godot/objective-guidance.md#the-grans-road-from-roft), use the same
selected world and catalog. Point `SF2_PRIVATE_ROFT_WORLD` to the retained
[Roft town candidate](../application/battle35-roft-return.md#roft-on-foot) for its western
boundary. After locked Release build, run the selected Grans cases, the Roft-only reader and
the adjacent Nazca case in separate processes. Use the same artifacts path as the build.
The Grans cases cover both flower-field entrances, paid EGRESS to Roft, the southern crossing
and the drawbridge-side encounter. The Nazca case covers the Roft greeting, restore and south exit.

```powershell
foreach ($filter in @(
    'FullyQualifiedName~GransRoadGuidanceTests&FullyQualifiedName!~EarlierRoftWorld',
    'FullyQualifiedName~GransRoadGuidanceTests.EarlierRoftWorld',
    'FullyQualifiedName~NazcaGuidanceTests.RoftVisitEndsTheInvitationAndLaterRetreatsDoNotReviveIt'
)) {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter $filter
    if ($LASTEXITCODE) { throw "Failed $filter" }
}
```

### Late Galam guidance

Load the checkout's private configuration. Resolve both pairs with the
[publication commands](../application/campaign-ending-publication.md#reproducing-the-readback) and keep each
binding map separate. For each SDK launch use the absolute configured SDK and shared CLI home,
force `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false` and run serially in a 2 GiB Job. Use task-local
uv, TEMP, NuGet and build paths. Restore Engine.Tests, the game adapter and PrivateAdmission
in locked mode and build Release. The [isolated adapter build](../application/galam-late-return.md#reproduce-the-runtime-candidate)
describes the Godot output-path override.

From the checkout root, export the resolver outputs for the selected pair. The earlier pair
reader takes the gameplay directory and separate catalog. Both readers open canonical inputs
directly. Run the following three filters in separate processes from `remake/`.

```powershell
$galam = Get-Content -Raw "$task/galam-bindings.json" | ConvertFrom-Json -AsHashtable
foreach ($key in $galam.Keys) { Set-Item "env:$key" $galam[$key] }
$ending = Get-Content -Raw "$task/ending-bindings.json" | ConvertFrom-Json -AsHashtable
$env:SF2_PREVIOUS_ENDING_GAMEPLAY = Split-Path $ending.SF2_PRIVATE_EXPLORATION_CONTENT
$env:SF2_PREVIOUS_ENDING_CATALOG = $ending.SF2_DISPLAY_CATALOG
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
foreach ($case in @('GalamGuidanceTests', 'PreviousEndingGuidanceTests',
    'SouthernCrossingAndDrawbridgeRespectTheRevealedTask')) {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter "FullyQualifiedName~$case"
    if ($LASTEXITCODE) { throw "Failed $case" }
}
```

**Confirmed:** One controlled Map77 start walks through town, waits through the audience and
Zynk’s departure, then reaches Geshp's battle control. Local starts check held F920 with absent
or joined/active Zynk, castle doors and stairs, church Record, v6 cold restore and later suppression.
Two controlled Battle38 retries pay for EGRESS and land at the named church with the retry goal.
The predecessor retains its approach hint and the south step returns `map-setup / ms-map16-flag530`.
[Session cases](../../tests/Sf2.Remake.Engine.Tests/GalamGuidanceTests.cs)

The first local checks exposed a blocked cellar start at (35,3) and an ineffective indoor field
EGRESS. Approach the diagonal stair from (34,3) heading east and use paid battle retreat.
The ladder's collision word initially suggested the north step would stop. Ordinary input from
(2,25) reaches (32,9) because the field dispatcher processes its warp marker before collision.

For the bilingual check, load the Release adapter in a managed process, read the initialized
`GameText.Arguments` and `Recovery` dictionaries by reflection, and compare the complete
`guidance.*` key set with the `msgid` rows in each PO. Apply `GameText.Valid` to every
translation and recovery row with its registered argument count and compare the English
translations to their recovery strings. Native typography remains **Unknown**.

### Force Sword guidance

Load the checkout’s private configuration. Use the registered absolute SDK and CLI home,
the locked Release build, task-local NuGet, TEMP and artifact paths, and the two GiB
Job launcher described under [late Galam guidance](#late-galam-guidance). Resolve the current
four roles once. Point `$outcome` to the retained Battle39-outcome candidate after reading its
RETENTION record. Its catalog lives beside its world. The selected pair uses the separate
catalog binding. Both readers open the original files directly.

```powershell
# From the checkout root, with the locked task-local uv environment.
uv run --locked --no-dev python -m sf2tool.remake_media_selection > "$task/bindings.json"
$bindings = Get-Content -Raw "$task/bindings.json" | ConvertFrom-Json -AsHashtable
foreach ($key in $bindings.Keys) { Set-Item "env:$key" $bindings[$key] }
$env:SF2_PRIVATE_BATTLE39_OUTCOME = (Resolve-Path -LiteralPath $outcome).Path
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
# From remake/. Each sdk call starts the configured SDK in a separate serial Job.
foreach ($case in @('ForceSwordGuidanceTests', 'PreviousShrineGuidanceTests',
    'FieldGuidanceInventoryTests', 'SouthernCrossingAndDrawbridgeRespectTheRevealedTask',
    'EarlierVisitsAndLaterProgressKeepSeparateObjectives', 'RoftVisitEndsTheInvitationAndLaterRetreatsDoNotReviveIt')) {
    sdk test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter "FullyQualifiedName~$case"
}
```

**Confirmed:** A local Y28 approach plays the fresh opening. Paid EGRESS returns the
party to Roft with its known retry. Church service hides the aid and closing it restores the retry.
A separate seen-opening retry uses controlled victory and receives the geographical shrine
direction after the empty outcome. Another session starts
at Map66 (33,44), enters the southern ruins, follows the light and chooses menu Search.
Guidance hides during the mandatory receipt, updates after F902 and survives Give to Peter
and a serialized field capture/restore. Ordinary walking takes that party back to the eastern
inlet, through the opening and Lemon’s scene, out to the road and back through the open head
to Map28 (16,30). Local counterexamples cover a fallen reserve, unjoined and depot-only custody,
wrong facing, the independent F508 entrance and an F930 return without Lemon. The
retained Battle39-outcome reader stops before the unavailable sword scripts.
[Selected and predecessor sessions](../../tests/Sf2.Remake.Engine.Tests/ForceSwordGuidanceTests.cs)

The public inventory case drops a held rare item into Deals and checks that both the absence
rule and ambiguous-rule rejection use the live pack. Its initial build stopped at CS0246
on a test command name. The replay uses the engine’s `FieldDrop` command.
Build the Release adapter and PrivateAdmission and run the initialized `GameText.Valid`/PO
comparison above. **Unknown:** Native readability, natural Battle39 completion and inherited
chapter-to-chapter continuity. The Map28 landing hands off to the [final campaign rules](#final-campaign-guidance).
[Player-facing scope](../godot/objective-guidance.md#the-ancient-shrine-and-devils-head)

### Devil’s Head through route

Use the locked Release Engine.Tests build, the registered absolute SDK and shared CLI home
with `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`. Keep artifacts, TEMP and NuGet paths in the
ignored task directory. Use a separate serial 2 GiB Job for each SDK command. From the
checkout root load the ignored configuration and task-local uv environment. Resolve the four
roles in place. Set `$predecessor` to the retained labyrinth candidate after checking its
RETENTION record. Its local catalog and unavailable northern destination are part of its
historical input contract. [Publication and role mapping](../application/campaign-ending-publication.md#resolved-content)

```powershell
uv run --locked --no-dev python -m sf2tool.remake_media_selection > "$task/bindings.json"
if ($LASTEXITCODE) { throw 'Selection failed' }
$bindings = Get-Content -Raw -LiteralPath "$task/bindings.json" | ConvertFrom-Json -AsHashtable
foreach ($key in $bindings.Keys) { Set-Item "env:$key" $bindings[$key] }
$env:SF2_PRIVATE_DEVILS_HEAD_LABYRINTH = (Resolve-Path -LiteralPath $predecessor).Path
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
# From remake/, run each test command in its own bounded Job.
$testArgs = @('test', 'tests/Sf2.Remake.Engine.Tests', '-c', 'Release', '--no-build', '--no-restore',
    '--artifacts-path', $artifacts, '--results-directory', "$task/results", '--filter')
& $env:DOTNET_BIN @testArgs 'FullyQualifiedName~DevilsHeadRouteTests'
if ($LASTEXITCODE) { throw 'Selected route failed' }
& $env:DOTNET_BIN @testArgs 'FullyQualifiedName~DevilsHeadLabyrinthTests'
if ($LASTEXITCODE) { throw 'Labyrinth predecessor failed' }
```

**Confirmed:** On the selected pair the two cases walk in from Map41. The clear layout
takes the long circuit, recovers from an eastern fall, crosses (4,20) on both layers
and reaches Battle40 ActionChoice. The held layout uses the west passage. Its unarmed
party enters Map54, returns through the freshly loaded maze and exits to Map41. On the
labyrinth-only candidate the original local fall and door cases retain their earlier
boundary. The falls return to layer 0 on the witnessed landings. The first route attempt
expected layer 2 there. After correcting that expectation, the armed case reached the
opening but its generic wait driver stopped at `scene-palette-awaiting-presentation`.
Delivering the actual scene-palette completions reaches the menu. These managed cases
start with a controlled carried party. Native readability, original hardware behavior
and inherited continuous campaign play remain **Unknown**.
[Exact inputs and waypoints](../application/battle39-ancient-shrine.md#crossing-from-the-south-landing) ·
[GameSession cases](../../tests/Sf2.Remake.Engine.Tests/DevilsHeadLabyrinthTests.cs)

### Final campaign guidance

Use the registered Late Search selection from the [four-role resolver](../application/campaign-ending-publication.md#resolved-content).
Use its paired reader inputs in each selected case and set `SF2_REQUIRE_PRIVATE_TESTS=1`.
Run the filters below in fresh serial 2 GiB Jobs after the locked Release Engine.Tests build.
For the maze predecessor, set `SF2_PRIVATE_DEVILS_HEAD_LABYRINTH` to the retained
[Map28 candidate](../application/battle39-ancient-shrine.md#reproduce-the-labyrinth)
with its own catalog and opening inputs. Keep that reader in a separate process.

```powershell
$project = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
foreach ($filter in @(
    'FullyQualifiedName~Engine.Tests.FinalTowerGuidanceTests&FullyQualifiedName!~LabyrinthOnlyPair',
    'FullyQualifiedName~Engine.Tests.FinalTowerGuidanceTests.TheLabyrinthOnlyPair',
    'FullyQualifiedName~Engine.Tests.EndingGuidanceTests',
    'FullyQualifiedName~Engine.Tests.ForceSwordGuidanceTests'
)) {
    & $env:DOTNET_BIN test $project -c Release --no-build --no-restore --filter $filter
    if ($LASTEXITCODE) { throw "Failed $filter" }
}
```

The managed checks use real GameSession movement, interaction and choices. They cover both
labyrinth layouts, a visited refuge, Creed's services, a paid retreat, the independent final gate
flags, the council and a bedside choice that can be declined and revisited. Start the WitchEnd
case at the black farewell seam and deliver its existing service waits to Battle00 and the
terminal. That check requires no replay of the kiss, procession or credits.

For the short native check, use the locked Debug adapter and a 4 GiB Job with the
[semantic launcher](debug-port.md#preparing-a-progression-start). Use ordinary Map20 (27,53),
Up, F543 with F981–984 clear, and the initialized campaign party. In each supported locale,
observe the initial one-paragraph objective, walk north into the Minister's hint, confirm the
reading, and walk back. Read `hello`, `observe host` and `observe state`. Check there is no
trailing newline, there is no objective during the hint, and the new two-paragraph objective
remains visible on walking back. Compare the reported module with the clean Debug build's
PE/PDB identity and read the logs for errors. [Observations and limitations](../evidence/final-campaign-guidance.md)

### Objective panel and preferences

Use `SF2_HOST_UI_CASE=reading-field` with
[engine_objective_guidance_observation.gd](../../game/probes/engine_objective_guidance_observation.gd)
and the [school start and native preference format](#field-reader-reading-sizes-2457).
Pass the fixture via `--private-campaign-start`. Check resolved body and hint roles,
an objective with only its available detail, complete wrapping at the actual client sizes, and clearance from Adventure.
The keyboard/controller focus stays with commands. Open Member from Adventure, go Back,
and verify the panel and ordinary input return. Cancel a locale draft, then publish
Simplified Chinese and compare the controlling session, flags and wait. Use `reading-search`
for the Search reader itself.

For an affected preference or disclosure rule, use the checkpoints below with the
[ordinary Debug host](debug-port.md#preparing-a-progression-start). Use the
[shared Settings write and override checks](host.md#choose-verification-by-changed-host-behavior)
for draft, write refusal, defaults and read-only admission. While in the field, check Off and
On at ordinary control and Adventure, and verify persistence on New Game or Continue when
that boundary is affected. Compare paused progress at the same input boundary. Ambient field
steps can consume RNG after Back. Use the production movement and dialogue inputs rather than
setting active flags.

| Affected seam | Fixture and direct observation |
| --- | --- |
| Initial disclosure | Start ordinary New Game into a disposable slot. Read the home goal, take the house exit and finish the mother caller. Compare before/after goal, hide during dialogue, and read the school goal on return. |
| Prison and same-map transition | Use `start` Map17 (59,5), `entity-0`, Up (1), speed 32, flags 0–4, 32–36, 501–504, 611, 612, 650, 660. Check the actual doors, stairs warning, shortcut and tunnel/kitchen area change. |
| Tower return, docks and boarding | In a compatible selection, Continue a disposable copy of the retained `battle07-return` Map58 slot. Compare the payload at attachment, take the ordinary return to the docks, choose No and Cancel before accepting, and check the cabin goal after input returns. Compare source and copied slot bytes across the observation. |
| Yeel, locale and companion name | Copy the [post-Battle02 checkpoint](../../reference/inputs/yeel-to-battle03-start.json) under ignored `local/`. At (7,7) Up use F610/F502 set, F399 clear, and a seven-character `start.names["ally-4"]`. Compare the disclosed Hawel task with the uncovered case with F610 clear. Complete the actual F72 Talk, apply Simplified Chinese and check one paragraph, the exact name and no trailing newline. Take the real north exit and check the same objective with the unavailable-route detail on Map66 before F503. Use the [Yeel settled save](../application/opening-session-lifecycle.md#yeel-save-and-continue-observation) for the v8 publication, localized slot name and fresh attachment check. |
| Hawel's house | Use the same checkpoint family at Map66 (6,6), Up, with F72/F503 set and F399/F403 clear. Follow the actual warp and house scene, then read the Ancient Shrine goal in one paragraph. For a completed Map43 revisit use F4/F612 set and F72 clear. |
| Read-only Off | Admit a separate format-1 `--input-settings` with `modernGuidance: false`. Complete the Yeel invitation, check field and Adventure remain clear, and compare preference bytes. |

See the [pre-voyage records](../evidence/field-program-verification-records.md#pre-voyage-panel-and-preference-records)
and [earlier text-only receipts](../evidence/field-program-verification-records.md#two-paragraph-and-yeel-records)
for the historical observer boundaries. The old `compact`
case still asserts 30. The older objective observer cases that send F10 require the historical
Menu binding. Its old `continue` and the pre-voyage `voyage` flows lack the current explicit
Witch acknowledgements. For current continuation use the ordinary slot flow and the
[post-voyage](#post-voyage-native-cases) or [northern](#northern-guidance-verification) observer.

### Native guidance launcher

Use the [locked Debug adapter](../development-and-verification.md#locked-net-workflow) and
load `. ./local/private-inputs.ps1` in the launch shell. Use the registered selection and
[worktree environment](../../../docs/operations/local-private-inputs.md).
Import resources after a resource/PO change and parse the affected probe with
`--headless --path remake/game --script res://probes/<observer>.gd --check-only`. Native runs use
the unshown Windows desktop, Dummy audio and a fresh absolute log directory and app profile.
Set `SF2_SAVE_ROOT` to an owned location outside the checkout, `SF2_SAVE_NAMESPACE` to the
case prefix, `SF2_HOST_UI_CASE` to the case, `SF2_HOST_UI_OUTPUT` to a fresh ignored receipt, and
`SF2_GUIDANCE_SAMPLE_RUN` to the fresh log directory. Clear `SF2_HOST_UI_START` for cold entry.
Use the editable format-1 file at `<save root>/<namespace>/sf2-preferences/input.json` when the
case changes preferences. Only override cases pass `--input-settings`. Use the current keyboard
bindings and `runInBackground: true`. Serial observation keeps each receipt bounded.

From the worktree root, set `SF2_GUIDANCE_OBSERVER` to the probe filename and pass any Godot
user arguments after the Python `-`. For `reading-field`, append `--private-campaign-start $schoolStart` to the last line. The resolver fills the selected role variables and preserves
explicit complete role overrides for a compatible older selection.

```powershell
@'
import os
import sys
from pathlib import Path
from types import SimpleNamespace

game = Path("remake/game").resolve()
sys.path.insert(0, str(game.parent / "tools"))
from debug_desktop import run_background
from debug_dev import launch_environment

env = launch_environment(SimpleNamespace(selection=None, shared_root=None, scenario=None))
run = Path(env["SF2_GUIDANCE_SAMPLE_RUN"])
run.mkdir(parents=True)
for key in ("APPDATA", "LOCALAPPDATA", "TEMP", "TMP"):
    path = run / ("TEMP" if key == "TMP" else key)
    path.mkdir(exist_ok=True)
    env[key] = str(path)
probe = "res://probes/" + env["SF2_GUIDANCE_OBSERVER"]
command = [env["GODOT_BIN"], "--path", str(game), "--resolution", "1920x1080",
           "--audio-driver", "Dummy", "--script", probe, "--", *sys.argv[1:]]
with (run / "stdout.log").open("w", encoding="utf-8") as stdout, (run / "stderr.log").open("w", encoding="utf-8") as stderr:
    raise SystemExit(run_background(command, game, env, stdout, stderr))
'@ | uv run --no-sync python -X utf8 -
```

#### Retain a controlled refuge for the observation

`StartPreVoyageLocalizationObservation` currently defaults to the New Game refuge. When the
case specifies a different refuge, build the local Debug adapter with a checkout-local,
ignored copy of [the helper](../../game/probes/PreVoyageLocalizationObservation.cs). Replace
`egressMap: old.Map` in that copy with
`egressMap: start.TryGetProperty("egressMap", out var refuge) ? new MapId(refuge.GetString()!) : old.Map`.
Put the following targets beside the copy, outside the game project tree, and pass the
absolute file via `-p:CustomAfterMicrosoftCommonTargets=<targets>` to the locked Debug build.

```xml
<Project>
  <ItemGroup Condition="'$(MSBuildProjectName)' == 'Sf2.Remake.Godot'">
    <Compile Remove="probes/PreVoyageLocalizationObservation.cs" />
    <Compile Include="$(MSBuildThisFileDirectory)PreVoyageLocalizationObservation.cs" />
  </ItemGroup>
</Project>
```

The input is an absolute checkout-local JSON path under ignored `local/`. Its `start` has
`map`, `player`, `position: {x, y}`, `facing`, `speed`, `flags` and the optional `egressMap`.
The probe waits for Title and invokes the helper before attaching a field session. The
production reader initializes the party, custody and text settings.

### Post-voyage native cases

Use `engine_objective_guidance_observation.gd` with `post-cabin`, `post-save` or
`post-continue` in the [native launcher](#native-guidance-launcher). Set `modernGuidance: true`
and English, with separate `issue2436-*` namespaces for cabin and Pacalon. Keep the
Save/Continue pair together. The Pacalon observer asserts the old endpoint keys, so select
the retained endpoint package with its paired catalog, entry and opening roles, and use the
[pinned #2436 predecessor and setup](../evidence/field-program-verification-records.md#post-voyage-cabin-and-pacalon-records-2436).
The current Battle29 selection has an onward route.

At the plank choice wait for released choice input, select No and Confirm. Read the restored
the current objective and take one ordinary field step. At Pacalon wait for the production
snapshot offer, then Save/Create and confirm through the numbered history. Select the
actual publication in a cold Witch Continue, acknowledging 225 before slots and 226/224
after selection. Compare pose, flags, active party, refuge and guidance across attach; take
one ordinary step and compare slot bytes. Use ordinary Quit at the end.

### Northern guidance verification

Run the affected `PostVoyageGuidanceTests` and `NorthernGuidanceTests` with the locked
[.NET workflow](../development-and-verification.md#locked-net-workflow). The public
cases select the active rule through settled `GameSession` queries and check that the
snapshot instance stays intact. Select the [formal Battle29 roles](../application/battle29-mitula-exterior.md#formal-selected-pair)
for the actual reader case and set `SF2_NORTHERN_GUIDANCE_FIXTURES` to the absolute
directory containing the four seed files below. Run
`NorthernGuidanceTests.SelectedCampaignAcceptsObservationStartsAndOrdinaryRoutes`
before launching Godot. It enters Tristan by ordinary input, crosses the western
CURRENT stairs, reaches the real door's first text, verifies that guidance hides, and checks ordinary south return.

Build the Debug adapter with the [checkout-local refuge override](#retain-a-controlled-refuge-for-the-observation).
Import resources on first setup or after changing the PO catalogs, then parse
`res://probes/engine_northern_guidance_observation.gd` with `--check-only`. For the native
witness, use the [native launcher](#native-guidance-launcher) with the northern probe and
formal four-role selection. Use separate fresh run logs and profiles. Configure writable
format-1 preferences in `<save root>/<namespace>/sf2-preferences/input.json` with
`runInBackground: true`, `modernGuidance: true`, `graphicsMode: "hd"` and the language
in the table. Use a fresh `issue2558-*` namespace for each distinct journey. Only `save`
and `continue` share a namespace. Give each process its own `SF2_HOST_UI_OUTPUT` and set
`SF2_HOST_UI_CASE` to the case below. For a controlled start set `SF2_HOST_UI_START` to the
corresponding absolute `<case>.json` path. Start `continue` at ordinary title with only the
record from `save`.

| Case | Start, language and input |
| --- | --- |
| `tristan` | Map74 (52,21), refuge Map2, English. Enter town with Up, then apply Simplified Chinese through Settings and return to free control. Read the actual visible panel label scoped to the field guidance view. |
| `caves` | Map35 (4,14), refuge Map15, Simplified Chinese. Up three times, then Left twice to take the western stairs to (2,24). Verify the same investigation objective and one paragraph in both compartments. |
| `door` | Map0 (14,30), refuge Map15, Simplified Chinese. Walk to the north gate, acknowledge the live door scene and read the new endpoint. |
| `save` | Open-door Map0 (14,34), Down, refuge Map15, Simplified Chinese. Walk south to the caves, read the same exterior endpoint objective and use System Menu Save and Return to publish a numbered slot. |
| `continue` | No start fixture, Simplified Chinese. Acknowledge the Witch and Continue from that slot in a new process. Compare objective text, flags, refuge and pose, then move south and verify the slot stays byte-identical. |

To build the seed files, use a task-owned directory under ignored `local/`. For all four fixtures
set `start.player` to `entity-0`, `facing` to 1 (3 for `save`), `speed` to 32, and use the map, position and
`egressMap` above as `"map-N"` identifiers. Join 0–5, 7, 9–11, 13, 14, 18 and 19, with the
first twelve active (add 32 to those IDs). Include 65, 67, 70, 80, 384, 399, 430,
451–478, 501–528, 700–703, 705–710, 715–716, 720–722, 725, 727–729, 732, 750–751,
760–761, 774, 777–779, 781, 783–787, 799 and 804–806. For Tristan and caves add 429.
For the shrine starts add 479 and 529 instead. Only `save` also adds 801 and 840.
The controlled `door` fixture has F801/F840 clear and carries Peter and Astral's real
follower bindings. Use the opening reader's source-initialized roster and custody.

Read the applied locale, mounted objective label, release state, scene visibility and the
actual Save/Continue result. Compare the compact receipt, exit code and stderr.

### Pickup observation

Use the owned Godot .NET Debug project, default English keyboard controls and
`res://probes/engine_field_pickup_glints_observation.gd`. Use the
[registered Debug environment](debug-port.md#launch-and-operate). For the historical
closed-chest or occlusion fixtures select the [matched Kiwi roles](../evidence/field-program-verification-records.md#pickup-glint-records).
The observer skips the opening through the ordinary Equipment binding when available. Set an
external `SF2_SAVE_ROOT` and a fresh disposable `issue2365-*` namespace for each journey.
`continue` reuses the `shrine` namespace.
Use the [worktree configuration](../../../docs/operations/local-private-inputs.md)
and worktree-local TEMP, APPDATA and LOCALAPPDATA. Set one `SF2_HOST_UI_CASE` and a fresh ignored
`SF2_HOST_UI_OUTPUT` per process. Use an absolute `SF2_HOST_UI_START` path under ignored
`local/` for controlled cases. Coordinates and facing go under `start`. Facing uses 0 for Right,
1 for Up, 2 for Left and 3 for Down.

```powershell
& $env:GODOT_BIN --headless --path remake/game --audio-driver Dummy --max-fps 120 `
    --resolution 1920x1080 --script res://probes/engine_field_pickup_glints_observation.gd
```

The observer reads the running draw commands and session. It frees its mounted host before exit.
Require a passing report with a nonzero check count, exit zero and a clean engine error log.
The school, shrine and tower witnesses compare the entire mark and its scale to the live
plane origin and legal clip. Run `school` in Original and HD. For HD, append
`-- --input-settings <absolute-settings-path>` with `formatVersion` 1 and `graphicsMode` set to
`hd`. Run `shrine` and `continue` with editable settings.

| `SF2_HOST_UI_CASE` | Controlled prerequisite and ordinary observation |
| --- | --- |
| `school` | Set `start` to `map-3`, `entity-0`, position (59,12), facing 2, speed 32 and flags 0, 32, 601, 602, 603. Left descends the stair and Down reaches the upper side of the solid shelf at (58,14). The mark on the herb pot (59,17) remains visible around the shelf. Ordinary Search grants item0/F128 and clears the mark. |
| `shrine` | Prepare slot 1 from the accepted #2053 Map42 v6 shrine slot at (19,23), facing Down. Use the registered `handoffs/issue2053/snapshot-mechanisms` shrine writer to regenerate the source if needed. On a detached copy, remove F133 and layout delta index1555 to restore the base closed chest. Replace the granted item9 and the empty slots of the five joined members with item0. Keep the UTC save header and recalculate the normal save envelope checksum. Title Continue admits the result. Observe the post-Apply Off and Reduced flash policies and hidden marks under field commands and Search feedback. Search with Full leaves the same packs and closed chest. Drop one herb, Search for item9/F133, repeat empty, then save into slot 2. |
| `continue` | New process in the same namespace, with no controlled start. Title Continue slot 2 preserves exactly one Power Water and F133, with no glint. Repeat Search and climb the CURRENT stair to (2,8). With F901 clear, (4,3) in the hall lacks its item marker. Exit to Map41 and check the new projection. |
| `foreground` | Copy the #2035 `before-writer.json` controlled input under worktree `local/` and select it via `SF2_HOST_UI_START`. Set Map17 (59,5), Up. The hidden F205 mark appears in the prison area. Up, Left, Left and Search grant item126 and clear the mark. |
| `wall` | Likewise use #2035 `return-writer.json` at Map16 (32,23), Right. An in-frame working wall at (33,23) separates the marked chests at (34–35,23). The later A-plane roof at source cells (34–35,55) draws over their glints. |
| `docks` | Use the #2053 `dock-write.json` start at Map44 (27,7), Up. The A-plane mark appears on the deck barrel, the separate hold mark is absent, and Search grants item11/F139. |
| `hold-foreground` | Use the same dock start at (59,9), Left. A later high-priority B-plane tile of block122 at (58,9) overlaps the upper strokes while the lower tip falls outside that draw. The entire glint is absent with F140 clear. |
| `tower` | Create `start` with map `map-40`, player `entity-0`, position (15,7), facing 1 and speed 32. Decode the registered #2245 Map58 slot 1 envelope's base64 `payload` and use `data.flags` with F132 removed. Write only the controlled start under worktree `local/` and point `SF2_HOST_UI_START` there. The raised star fits above the later high-priority A-plane strip at (15,6) on working word `0xDC42`. Ordinary Search grants Mithril123 and sets F132. |

## Focused Engine Behavior Filters and Source Checks

### Ordinary field action and warp service

Domain/Application reducers (`EntityActionRunner`, `MapTransfer.Apply`, `ProgramRunner`,
`ExplorationDispatcher`) own pending `Move` consumption, obstruction, door/warp ordering,
Preserve/Rebuild transfer, and invalid-destination rejection without partial publication.

Select only the affected `Sf2.Remake.Engine.Tests` filter from **`remake/`** after locked restore
(`& $env:DOTNET_BIN restore tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj --locked-mode`,
with `$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'`)—do not run the broad engine gate merely to
prepare a narrow test ([Proportional Gate Guide](../development-and-verification.md#proportional-gate-guide)):

| Affected program / field area | `--filter` pattern (`tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj`) |
| --- | --- |
| **Field Move, warp, doors, zone arrival & entity lifecycle** | `FullyQualifiedName~ExplorationSessionTests\|FullyQualifiedName~MapEntityLifecycleTests\|FullyQualifiedName~CommandsetContinuationTests` |
| **Dialogue, W1/W2, D1, portrait, choice, raw text & finite music** | `FullyQualifiedName~ExplorationTextWaitTests\|FullyQualifiedName~ExplorationMusicTests\|FullyQualifiedName~ServiceGreetingTests` |
| **Authored conditional story (`story-rule-demo-a/b.json`)** | `(FullyQualifiedName~StoryPolicyReplacementTests\|FullyQualifiedName~BattleOutcomeProgramTests\|FullyQualifiedName~ExplorationContentTests)&FullyQualifiedName!~PrivateBattleOutcomeProgramTests` |
| **Castle/tower init, battle entry, victory/defeat & paid retreat** | `FullyQualifiedName~CastleTowerProgramTests\|FullyQualifiedName~BattleEntryProgramTests\|FullyQualifiedName~BattleOutcomeProgramTests\|FullyQualifiedName~BattleRetreatTests\|FullyQualifiedName~AngelWingTests` |
| **Multi-battle continuity (`Battle01→02`, `Yeel→Battle03`, sleep)** | `FullyQualifiedName~Battle01ToBattle02Tests\|FullyQualifiedName~YeelToBattle03Tests\|FullyQualifiedName~SleepAndFlyingTests` |

Run `uv run sf2 verify adapter` when the Godot adapter changes, and use
[`debug_dev.py` + `debug_client.py`](debug-port.md#launch-and-operate) (`--scenario`, `--save`,
`--field`, `--campaign-field`, `--entry`, `--opening-act`) on canonical four-role media selections
when live 1920×1080 host/projection inspection is needed.

### Fixed portrait pose

From `remake/`, select
`FullyQualifiedName~PortraitPoseTests|FullyQualifiedName~NodServicesLiveEntitiesThenWindowAndPortraitWithoutOverwritingPollCopy`
in the locked engine test build. The authored dialogue checks the registered
window before and after the one-service wait, repeated open, text acknowledgement,
counter and RNG behavior, normal reopening, stale input and dialogue skip.
The nod case exercises automatic eye and mouth service. Both use the immutable
portrait state consumed by the field view.
[Pose cases](../../tests/Sf2.Remake.Engine.Tests/PortraitPoseTests.cs)

To inspect the lowering from the repository root, set `$pinnedSource` to
SF2DISASM at `c834c652b6862bc5679fd7f69a38a7093206efc6` and `$canonical` to
the registered canonical map import. The compiler reads both inputs in place.

```powershell
. ./local/private-inputs.ps1
@'
import json, sys
from pathlib import Path
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.remake_exploration_scene import graphics_helper

compiler = OriginalPrograms(json.loads(Path(sys.argv[1]).read_bytes()), Path(sys.argv[2]))
source = "disasm/data/maps/entries/map59/mapsetups/s6_initfunction_543.asm"
compiler.register_file(source)
print(source, "csub_6269C", graphics_helper(compiler, "csub_6269C"))
scene = compiler.programs[compiler.compile("cs_615E6")]
pose = {"op": "hold-closed-portrait-pose"}
index = scene["instructions"].index(pose)
print(scene["source"], index, scene["instructions"][index-1:index+2])
'@ | uv run --locked python -X utf8 - $canonical $pinnedSource
```

The exact helper yields one typed instruction. In `cs_615E6` it sits at
zero-based index 991 between two right-side requests for entity 132.
[Battle43 ending boundary](../application/battle43-zeon.md#eliss-portrait-during-the-examination)

### Opening Search and receipts

Owning contracts: [Opening New Game Admission](../content/profiles-and-trust.md#opening-new-game-admission)
and [Opening Branch Inventory](../content/opening-branch-inventory.md). Select only the layer(s)
affected by the change ([Proportional Gate Guide](../development-and-verification.md#proportional-gate-guide)):

- **Changed original-evidence / source claims (from repository root, pinned upstream + H1 listing):**
  ```powershell
  uv run sf2 h2 field-search-control --upstream-path $pinnedUpstream
  uv run sf2 h2 map3-optional-interactions --upstream-path $pinnedUpstream
  ```
- **Changed engine Search / custody / revisit behavior:** run the affected `Sf2.Remake.Engine.Tests`
  filter with locked restore above (or `uv run sf2 verify engine` when broader engine behavior is
  affected).
- **Changed Godot Search / entry / save consumer:** run `uv run sf2 verify adapter` and observe live
  Search/save/revisit through `debug_dev.py --entry --journey` / `--continue-journey`
  ([Debug Port](debug-port.md#launch-and-operate)) in a fresh disposable run directory outside Git
  to verify chest/item acquisition, full-pack rollback, save + cold Continue non-repeat, field Use
  of Angel Wing (`NoEffect`), and dismissal returning playable field control. Original runtime reach
  and timing remain **Unknown**; modern Search shortcut and safe repeated hide are explicit remake
  policies.

---

## Historical Field and Program Verification Records (Moved)

Per-slice `#534` bound-profile observations, pre-cutover explicit `WaitAtInput` host checks,
`960×640` legacy multi-battle probes (`engine_input_accessibility_observation.gd`,
`engine_battle01_*`, `engine_battle02_*`, `engine_yeel_to_battle03_*`, `engine_battle03_sleep_*`),
pre-`#2287` `KEY_F10` rate/clock probes, and task-local wrapper runs (`local/issue534/*`,
`local/issue1491/*`, `local/issue1492/*`, `local/issue1619/*`) moved to
[`../evidence/field-program-verification-records.md`](../evidence/field-program-verification-records.md)
during `#2383` Phase B2 (pre-split verbatim archive pinned at
[`d77ba494`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/d77ba494f5dfdcc5c3ffc870f5a88476ce8f453b/remake/docs/verification/field-programs.md)).
All inbound anchors remain preserved below:

| Preserved anchor | Moved record / current owner |
| --- | --- |
| <a id="replaceable-story-observation"></a>`#replaceable-story-observation` | [Replaceable Story Observation](../evidence/field-program-verification-records.md#replaceable-story-observation) · [Engine Filters](#ordinary-field-action-and-warp-service) |
| <a id="ordinary-warp-visible-return"></a><a id="first-warp-motion-phase-observation"></a><a id="ordinary-source-population-control-handoff"></a><a id="source-idle-and-caller-verification"></a>Warp visible return, motion phase, control handoff & source idle/caller anchors | [Warp Visible Return, Motion Phase, Control Handoff & Source Idle/Caller Records](../evidence/field-program-verification-records.md#warp-visible-return-motion-phase-control-handoff--source-idlecaller-records) |
| <a id="explicit-field-input-gameplay-wait"></a><a id="retained-explicit-wait-host-observation-superseded-ordinary-ux"></a><a id="plain-text-input-gameplay-wait"></a><a id="w1-entity-event-input"></a>Explicit field Wait (superseded UX), plain-text Wait & W1 anchors | [Explicit Field Wait (Superseded UX), Plain-Text Wait & W1 Records](../evidence/field-program-verification-records.md#explicit-field-wait-superseded-ux-plain-text-wait--w1-records) · [Wait Distinctions](#wait-input-and-observation-distinctions) |
| <a id="bound-opening-field-text-observation"></a><a id="bound-portrait-entity-event-observation"></a><a id="source-zone-caller-observation"></a><a id="source-bound-camera-observation"></a><a id="source-bound-nod-observation"></a>Bound opening text, portrait, zone caller, camera & nod anchors | [Bound Opening Text, Portrait, Zone Caller, Camera & Nod Records](../evidence/field-program-verification-records.md#bound-opening-text-portrait-zone-caller-camera--nod-records) |
| <a id="consolidated-field-consumer-boundary-observation"></a><a id="source-bound-choice-observation"></a><a id="raw-field-text-observation"></a><a id="modern-finite-music-observation"></a>Consumer boundary, choice, raw text & modern finite-music anchors | [Consumer Boundary, Choice, Raw Text & Modern Finite-Music Records](../evidence/field-program-verification-records.md#consumer-boundary-choice-raw-text--modern-finite-music-records) |
| <a id="bound-map-initialization-observation"></a><a id="bound-field-parallax-observation"></a><a id="bound-before-battle-windows-observation"></a><a id="bound-physical-camera-tracking-observation"></a><a id="bound-white-palette-observation"></a><a id="bound-before-body-and-battle-entry-observation"></a><a id="bound-victory-and-return-observation"></a>Bound map init, parallax, before-battle, tracking, white palette, battle entry & victory/return anchors | [Bound Map Init, Parallax, Before-Battle, Tracking, White Palette, Entry & Victory Records](../evidence/field-program-verification-records.md#bound-map-init-parallax-before-battle-tracking-white-palette-entry--victory-records) |
| <a id="exploration-and-program-observations"></a><a id="reproduction"></a><a id="reproduce-the-bounded-local-observation"></a>`#exploration-and-program-observations` · `#reproduction` · `#reproduce-the-bounded-local-observation` | [Early Opening, Castle, Battle01 & Layout Reproduction Records](../evidence/field-program-verification-records.md#early-opening-castle-battle01--layout-reproduction-records) |
| <a id="battle01-through-battle02"></a><a id="prepare-the-selected-inputs"></a><a id="audio-selection-and-evidence-boundary"></a><a id="retained-candidate-results-and-open-acceptance"></a>Battle01 through Battle02, preparation, audio boundary & candidate results anchors | [Battle01 through Battle02 — Historical Preparation, Audio Captures & Candidate Records](../evidence/field-program-verification-records.md#battle01-through-battle02--historical-preparation-audio-captures--candidate-records) |
| <a id="battle02-outcomes-and-retry"></a><a id="battle02-egress-and-walking-retry"></a><a id="battle02-angel-wing-and-walking-retry"></a><a id="yeel-guide-through-battle03"></a>Battle02 outcomes, EGRESS, Angel Wing & Yeel through Battle03 anchors | [Battle02 Outcomes, EGRESS, Angel Wing & Yeel through Battle03 Records](../evidence/field-program-verification-records.md#battle02-outcomes-egress-angel-wing--yeel-through-battle03-records) |
| <a id="private-opening-world-chinese-text"></a><a id="ordinary-defeat-legacy-display"></a>`#private-opening-world-chinese-text` · `#ordinary-defeat-legacy-display` | [Private Opening-World Chinese Text (#1491) & Ordinary-Defeat Legacy Display (#1492)](../evidence/field-program-verification-records.md#private-opening-world-chinese-text-1491--ordinary-defeat-legacy-display-1492) · [Localization Design](../application/localization-design.md) |
| <a id="held-exploration-rate-1619-a"></a>`#held-exploration-rate-1619-a` | [Held Exploration Rate (#1619 A — Historical Pre-#2287 Record)](../evidence/field-program-verification-records.md#held-exploration-rate-1619-a--historical-pre-2287-record) · [Host Hold Speed](host.md#hold-speed-preference-2168) |
