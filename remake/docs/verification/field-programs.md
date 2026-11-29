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
    covers the two independent voyage roots. Outcome programs, direct receipts and services retain their owners.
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
| **Dialogue reflow, overflow paging, Confirm, W1/D1 pauses & JOIN music Confirm** | [Presentation Dialogue](../godot/presentation.md#shared-story-dialogue-agreement) · [Field Story Waits](../application/session-and-programs.md#confirm-during-field-story-waits) · [Dialogue Skip Design](../application/dialogue-skip-design.md) | `Sf2.Remake.Engine.Tests` (`ExplorationTextWaitTests`, `ExplorationMusicTests`, `ServiceGreetingTests`, `LocalizationDisplayTests`); headless 1920×1080/2560×1440 `res://probes/engine_dialogue_reflow_observation.gd` (authored `field*`/`w1`/`choice*`) and `res://probes/engine_dialogue_confirm_observation.gd` (authored `plain`/`field*`/`w1`/`long`); [corpus layout audit](../evidence/dialogue-corpus-layout.md). | Exit 0, `passed: true`, zero native/script errors; one fresh Confirm advances single-screen text or D1/JOIN pauses, overflow pages retain token until final page, held/echo Confirm never crosses next token, use the segment skip observation for mapped Cancel at eligible field reading. |
| **Choices, Opening Search, Church/Shop/Caravan services & finite music** | [Session & Programs](../application/session-and-programs.md#source-bound-yesno-lifecycle) · [Modern Finite Music](../application/session-and-programs.md#modern-finite-music) · [Field & Shop UI](../godot/field-and-shop.md) · [Opening Branch Inventory](../content/opening-branch-inventory.md) | `Sf2.Remake.Engine.Tests` (`ExplorationTextWaitTests`, `ExplorationSessionTests`, `ExplorationMusicTests`); `sf2 h2 field-search-control` & `sf2 h2 map3-optional-interactions` (pinned upstream + H1 listing); `debug_dev.py` + `debug_client.py` (`story confirm/back`, `menu confirm/back`, `observe audio`, `observe state`); [Opening Loop Acceptance](../evidence/opening-loop-acceptance.md). | Choice Confirm/Cancel and service modals keep dedicated ownership; Search receipts/custody/revisit persistence stay intact; finite music starts once, finishes, and restores prior cue without silent fallback. |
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
   synchronous direct-return zone chain. Any script/story effect, interaction, focus loss, hide,
   pause, warp, or battle handoff clears the pending movement hold and requires a fresh direction
   edge after release ([Device repeat and gesture](../godot/ui-architecture.md#device-repeat-and-gesture)).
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
direction, while blocked steps, story effects, and intervening waits clear the hold.

- **Current engine check:** `ZoneArrivalCarriesTheMoveOnlyForADirectReturn` in
  `ExplorationSessionTests` (see [Focused Engine Filters](#ordinary-field-action-and-warp-service)).
- **Historical private native check (`#1776`):** `local/issue1776/run.ps1` on Map3 F609 slot 2 is
  archived in [Historical Records](../evidence/field-program-verification-records.md#held-movement-through-a-source-zone).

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
(`2560×1440` for `field-wide-portrait-zh`), read the active Large-text font size via
`SettingsNav.reading_size(host, 30, 36)`, generate their finite authored package + `zh-CN` display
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

Require exit 0, `passed: true`, and clean `godot.log` (pair with `LocalizationDisplayTests`).
**Historical / superseded sub-cases (do not use as active entry checks):** `entry`, `entry-zh`, and
`entry-switch` expect `SessionEntryView` on frame 2 without pre-title opening (`#2252`) and hardcode
30px body text (`#2391` Large text defaults to 36px); their `#1583` evidence is archived in
[Historical Records](../evidence/field-program-verification-records.md#source-line-reflow-and-confirm--historical-records).

### Ordinary dialogue Confirm observation

Owning contract: [Ordinary dialogue Confirm](../godot/presentation.md#ordinary-dialogue-confirm) and
[Confirm during field story waits](../application/session-and-programs.md#confirm-during-field-story-waits).

Active **authored** cases in
[`engine_dialogue_confirm_observation.gd`](../../game/probes/engine_dialogue_confirm_observation.gd)
(`plain`, `field`, `field-portrait`, `w1`, `long`, `field-pause`, `field-clear`, `field-interrupt`,
`field-join`) derive a prelaunch authored package from `remake/content/authored/harbor-arrival.json`
at `1920×1080` and exercise `KEY_ENTER`, pad South (`JOY_BUTTON_A`), and a legacy `KEY_ESCAPE` assertion. That assertion predates
root-scoped skip and cannot gate eligible reading. For current Cancel behavior use the
[segment skip reproduction](../application/dialogue-skip-design.md#reproduce-the-field-slice). From the **repository root** with fresh ignored `$run` and 120 cps
adjustable `$inputSettings` (default Confirm active):

```powershell
$env:SF2_EXPLORATION_OBSERVATION_OUTPUT = Join-Path $run 'confirm.json'
$env:SF2_READING_PACKAGE = Join-Path $run 'package.json'
$env:SF2_READING_CASE = 'field-pause' # plain, field, field-portrait, w1, long, field-pause, field-clear, field-interrupt, field-join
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
- **Authored native cases:** `field-pause` (4 D1 pauses interrupted by one fresh Enter) and
  `field-join` (8 s silent PCM join cue shortened by one fresh Enter, restoring prior music once and
  leaving text acknowledgement pending) via the command above.
- **Historical private case:** `private-galam-pause` (`#2073`, using derived `issue2091` candidate
  world and `issue2049` kitchen save seed) is archived in
  [Historical Records](../evidence/field-program-verification-records.md#source-line-reflow-and-confirm--historical-records).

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
