# Development and Verification — Historical Slice Observation Records

> - **Current commands, gates, and verification rules:** [`../development-and-verification.md`](../development-and-verification.md)
> - **Human setup and launch routes:** [`../quickstart.md`](../quickstart.md) ([中文上手指南](../quickstart.zh-CN.md))
> - **Pre-split verbatim source:** [`remake/docs/development-and-verification.md` at `50e4c61e`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/50e4c61e0ceedff7502104b4fe8fab340a9c336c/remake/docs/development-and-verification.md)

This page preserves per-slice native observation recipes, single-run measurements, completed
failures, and retained Unknowns moved out of [`development-and-verification.md`](../development-and-verification.md)
during `#2383` Phase A. **Do not append future unrelated tickets here**—record new slice results
in their owning feature/mechanism doc or PR handoff. Moving a record here never upgrades a failure
to PASS or turns a controlled witness into natural original reach.

## Replay Guidance and Historical Provenance Boundary

- **Present-day replay guidance:** If replaying a retained probe today, use the current locked SDK
  and Godot rules in [`../development-and-verification.md`](../development-and-verification.md#locked-net-workflow):
  load `./local/private-inputs.ps1`, force `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`, reuse the
  worktree's locked `DOTNET_BIN`, shared `DOTNET_CLI_HOME`, and pinned `GODOT_BIN`, and build
  `game/Sf2.Remake.Godot.csproj --configuration Debug --no-restore` from `remake/` (or
  `remake/game/Sf2.Remake.Godot.csproj` from the repository root). Run serial headless/background
  Godot processes (`--headless --audio-driver Dummy --fixed-fps 60` or `--max-fps 60`) against a
  fresh ignored worktree-local run directory for `APPDATA`, `LOCALAPPDATA`, `TEMP`/`TMP`, logs,
  and JSON output; probes submit mapped input and read live state/projections/errors without
  screenshots or post-start state setters.
- **Historical provenance (non-uniform across slices):** Individual records below were captured at
  different points in the migration and **varied in their actual launchers, flags, SDK/tool
  versions, and validation commands** (including historical per-slice wrappers such as
  `local/issue1441/inputs.ps1`, `local/issue1524/run-native.ps1`, `local/issue1525/run-native.ps1`,
  and `Review.ps1`, visible non-headless `focus` runs, and differing unit-test/planner invocations).
  This overview does **not** retrospectively certify uniform execution across older slices; consult
  each section's named owner, linked Issue/PR, or the pre-split verbatim file at
  [`50e4c61e`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/50e4c61e0ceedff7502104b4fe8fab340a9c336c/remake/docs/development-and-verification.md)
  for exact original commands and completed failures. Passing narrow reruns never erase prior
  completed red aggregates.
- **Retained cross-slice boundaries unless superseded by a named owner:** twelve `#1047` unresolved
  comparisons, closed `#1716` native shutdown/ObjectDB warnings (user stopped investigation; **not**
  a confirmed fix), and **Unknown** natural original timing / hardware presentation / human
  aesthetic approval. *(Historical references to a `#638` pause in older slices reflect that
  slice's state at the time; `#638` was later closed `NOT_PLANNED` by user decision, which does not
  establish a technical fix.)*

---

## Pre-voyage Chinese consumer observation

Owned by the [finite admission agreement](../application/pre-voyage-chinese-admission.md) (806
pre-voyage world IDs, six entry aliases, 51 names; extended by [Battle08](../application/battle08-new-granseal.md)
and [eastern Parmecia](../application/new-granseal-east-shrine.md) to 1,010 world messages and
65 names; `--scope pre-voyage` selects the prior catalog). Keep sole corpora and historical
209/six-alias catalogs read-only.

```powershell
. ./local/private-inputs.ps1
uv run python -m sf2tool.remake_localization --world $world --corpus $corpus --names $names `
  --entry $entry --upstream $pinnedSource --previous-world $previousWorld `
  --previous-entry $previousEntry --output local/current-catalog
```

- **Checks:** `LocalizationDisplayTests` plus `ExplorationTextWaitTests`, `Battle01ToBattle02Tests`,
  `PartyDetailsQueryTests`, `BattleGiveSessionTests`, `BattleDiscardSessionTests`, and
  `BattleSceneDisplayIdentityTests`/`BattleSceneTests`; `uv run sf2 verify adapter`; prior
  executable rejecting new shape with `overlay-unavailable` while accepting retained 209-row catalog.
- **Native probe:** `probes/PreVoyageLocalizationObservation.cs` admits the real world through
  `OpeningNewGameReader` and production `GameSession.Start` (no field mutation or catalog
  injection). Covers ordinary entry/aliases, Settings Apply/Cancel, fresh restart, custom name
  equal to canonical, Talk/calibrated480, 662/663 source-zone flow, join446 NAME/CLASS, Kiwi
  choice/no/cancel/wide name, Search4065 breaks, Party, Galam Shop, item-use/HEAL, enemy card/field
  identity, and equivalent paused boundaries across language Apply with unchanged disposable save
  bytes.
- **Budget & limits:** candidate <128 KiB (one 118 MB world read), reports <32 MiB, serial native
  <=60 s; ObjectDB exit warnings remain **Unknown** (`#1716`). Connected battle Discard remains
  separate.

## Ordinary clock and save entry

Owned by [ordinary exploration clock and save boundary](../application/session-and-programs.md#ordinary-exploration-clock-and-save-boundary).
Focused unit filter: `FullyQualifiedName~OrdinaryFieldTimeTests|FullyQualifiedName~ExplorationSessionTests|FullyQualifiedName~OpeningSaveTests|FullyQualifiedName~OpeningRestoreTests`
(note: `PrivateSourceAiTests` requires `SF2_PRIVATE_CONTROLLED_START` pointing to
`remake/reference/inputs/battle01-player-ready.json`, not an entry-observation controlled party).

### Native reproduction

Tracked observer: [`engine_ordinary_time_observation.gd`](../../game/probes/engine_ordinary_time_observation.gd),
output via `SF2_EXPLORATION_OBSERVATION_OUTPUT`, cases via `SF2_CLOCK_CASE`. Disposable slot 1
prepared via `OpeningNewGameReader`/`GameSession.Start`/`CaptureSave`/`OpeningSaveJson.Write`
(main/thinking seeds `305441741`/`305397760`, recipe `map3-joined`, Map3 `(32,13)` facing 1, gold
60, `ally-0,ally-1,ally-2`, flags `0,1,2,32,33,34,66,67,80,600,602,603`).

```powershell
$env:SF2_CLOCK_CASE = 'field'
$env:SF2_SAVE_NAMESPACE = $disposableNamespace
$env:SF2_EXPLORATION_OBSERVATION_OUTPUT = (Join-Path $runRoot 'native.json')
& $env:GODOT_BIN --headless --fullscreen --path remake/game --rendering-method gl_compatibility `
  --audio-driver Dummy --resolution 1920x1080 --fixed-fps 60 --max-fps 60 `
  --script res://probes/engine_ordinary_time_observation.gd -- --input-settings $englishInputSettings
```

- **Cases covered:** `field` (standing sprites, held V, release walk, menu/direct/Church Save,
  Cancel, conservative Quit), `continue` (synchronous progress equality), `focus` (visible launch
  without `--headless`, OS focus freeze/return), `quit-pending`, `pause-pending`, `partition-a` vs.
  `partition-b` (1 vs. 3 steps per callback reaching tick 88 and main seed `3593120717`,
  `abs(tickDebtA-tickDebtB) < 1e-12`), `clock-policy` (animation-only vs. RNG Quit warnings, slow
  callback 4-step cap, retained half-step debt), plus prelaunch controlled world copy (`budget`,
  `transition`, `music` with entity141 flag 651 `clock-stress`, step `(33,13)` `clock-transition`,
  `clock-music` text 65000 `MUSIC_JOIN` `modernEndStep=6`).
- **Confirmed results & preserved failures:** 206 focused tests passed; earlier completed failures
  retained (unrepresentative follower fixture, old sprite-counter expectations, native setup/focus/
  content errors, exact float-debt comparison). Committed-plan aggregate completed 2,140 PASS /
  2 SKIP / 3 FAIL (Caravan stationary-counter + 2 Battle01 `SF2_PRIVATE_CONTROLLED_START` input
  mismatches; their 3 owning classes later passed 22 checks). Native runs retained 2–6 ObjectDB
  exit warnings (**Unknown** cause). Universal follower convergence, original offscreen cadence,
  and text-idle policy remain **Unknown**.

## Galam shop and supply observation

Owned by [finite purchased supplies and DETOX1](../domain/gameplay-rules.md#finite-purchased-supplies-and-detox1)
and [private admission](../content/profiles-and-trust.md#finite-galam-shop-admission).
Unit checks: `ShopServiceTests`, `PoisonCureTests`,
`OpeningSaveTests.CompletedShopResourcesUseTheExistingSavePayloadAndRestoreAuthority`, optional
`GalamShopContentTests` (`SF2_GALAM_WORLD` + `party.json`, `start-item.json`, `start-weapon.json`,
`start-default.json` at Map16 F663 `(35,26)` entity144 / `(39,26)` entity135 / default `(17,22)`).

- **World producer:** `uv run python -m sf2tool.remake_exploration_content --canonical $canonicalMapExport --upstream $pinnedSource --selection remake/reference/inputs/galam-shop-programs.json --output local/galam/world.json` (plus `--rom-path` and `--presentation-root` for native audio/rendering; Map16 `MUSIC_CASTLE` cmd 38; leave `SF2_PRIVATE_BATTLE_SCENE_CONTENT` unset).
- **Private probe:** `remake/game/probes/engine_shop_observation.gd` (`SF2_SHOP_CASE=item|weapon`, `SF2_SHOP_ART=1`, `SF2_MENU_ASSETS_EXPECT=original`).
- **Public authored witness:** `remake/game/probes/engine_supplies_observation.gd` with `remake/content/authored/shop-supplies.json` (Buy Seed for Medic & Antidote for Guard -> battle -> +20 HP, poison cure, DETOX1 3 MP cure Scout -> continued movement). Budget <=15 MiB, >=1 GiB free. Original natural reach, shop/audio timing, and full Map16 remain **Unknown**/**Unsupported**.

## Silence observation

Unit tests: `SilenceSpellTests`, `SilenceSessionTests`, `SupportDecisionTests` (plus `PrivateSourceAiTests` with `battle01-player-ready.json`).
Native probe: `remake/game/probes/engine_silence_observation.gd` with `remake/content/authored/silence-watch.json` (EN + `zh-CN`, 45 s/run, <=15 MiB): observes SUPPORT two-area result (5 MP), packed statuses/cards, selectable silenced BLAZE (2 MP paid, no damage/EXP), expiry, effective later BLAZE, and usable subsequent movement.

## Enemy spell observation

Owned by [finite early enemy spell decisions](../domain/gameplay-rules.md#finite-early-enemy-spell-decisions),
[source binding](../content/profiles-and-trust.md#early-enemy-spell-admission), and
[capability record](capability-acceptance-records.md#early-enemy-blaze1-and-heal1).
Unit tests: `EnemySpellDecisionTests|EnemySpellSessionTests|EnemySpellAdmissionTests` (7 private inputs + `battle01-player-ready.json` for `PrivateSourceAiTests`).
Native probe: `res://probes/engine_enemy_spell_observation.gd` with `remake/content/authored/enemy-spells.json` (EN + `zh-CN`; historical local wrapper `local/issue1525/run-native.ps1`): Stay dispatches Mage BLAZE1 `(6,2)->(4,2)` (MP 5->3, Scout 60->53) and Cleric HEAL1 `(6,5)->(5,5)` (MP 7->4, Wounded 8->23), 2 MP events, no enemy EXP/gold, Scout regains control and moves `2->3`.

## Player attack-spell observation

Owned by [finite player attack spells](../domain/gameplay-rules.md#finite-player-attack-spells) and
[attack-spell admission](../content/profiles-and-trust.md#attack-spell-admission).
Unit tests: `AttackSpellTests|AttackSpellSessionTests|AttackSpellAdmissionTests`.
Native probe: `res://probes/engine_attack_spell_observation.gd` (historical wrapper `local/issue1524/run-native.ps1`, 45 s/run, <1 MiB/report):
- `SF2_ATTACK_SPELL_KIND=blaze` (EN, `remake/content/authored/attack-spells.json`): cancel magic list without MP/RNG change -> cast BLAZE2 -> hits wing (`30->20`) then center (`4->0`), MP `20->14`, +49 EXP, 1 kill, gold `100->107`, usable guard control.
- `SF2_ATTACK_SPELL_KIND=blast` (`zh-CN`, prelaunch copy changing actor 0 to `(3,2)`, `unpromoted-priest`, `regular`, level 10): BLAST1 pays MP `20->18`, kills center, leaves wing 30, +24 EXP, gold `100->107`, usable guard control.
- **Preserved earlier failures:** `#1491` 1,801 PASS / 6 FAIL / 1 SKIP, `school03` exit 2 / ObjectDB Unknown, `#1523` 437 PASS / 2 existing `PrivateBattleOutcomeProgramTests` failures, `#1519` observer lock-file failure.

## High-rank elemental Magic observation

**Confirmed in remake** (Godot 4.7.2 .NET) using controlled copies of registered `#1966` Chinese
learned slot (Tyrin MAGE 24 -> WIZ 1 -> stored L40, bases 92 HP / 100 MP / 51 ATT / 80 DEF / 87
AGI, equipped ATT 66, packed book `[203,204,9,205]`, 49 MP, start `(9,23)`, edge recipient
`(12,25)`). [Source schedule (`allystats17.asm`)](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/allies/stats/allystats17.asm) ·
[Mechanism](../domain/gameplay-rules.md#high-rank-elemental-magic).

| Cast | Center | Area cells | MP | Ordered target HP before → after |
| --- | --- | ---: | --- | --- |
| BLAZE 4 | enemy-13 `(11,23)` | 1 | 49→39 | enemy-13 39→0 |
| FREEZE 3 | enemy-12 `(12,23)` | 5 | 49→37 | enemy-12 40→18, enemy-13 39→19 |
| FREEZE 4 | enemy-12 `(12,23)` | 1 | 49→37 | enemy-12 40→0 |
| BOLT 3 | enemy-12 `(12,23)` | 13 | 49→29 | enemy-12 40→10, enemy-13 39→11, enemy-14 22→0 |
| BOLT 4 | enemy-12 `(12,23)` | 1 | 49→29 | enemy-12 40→0 |

- Each case canceled once (preserving state/RNG/queue) then committed into Karna's round-6 cursor-19
  Movement. One BOLT 3 fork saved through Options and cold-continued v4 battle data (sequence `8->9`).
- **Reproduction:** registered `derived/issue2162/review-v1/Review.ps1` with read-only
  `derived/issue1957/pgnt-v3` inputs, `#1957` catalog, `#1927` entry, `#1955`/`#1966` drivers/seed
  (6 serial runs, <=15 MiB, 45 s/child); narrow engine filter
  `FullyQualifiedName~AttackSpell|FullyQualifiedName~EnemySpell|FullyQualifiedName~AttackItemSessionTests`.
- **Preserved failures & limits:** initial unit run had 5 failures from reselecting directly after
  Cancel; native pilots had transient-projection, wrong-node, and Quit-vs-Save failures; cold
  process logged ObjectDB shutdown warning (**Unknown**). Natural acquisition and original timing/
  animation fidelity remain **Unknown** (`#2104`).

## Early ranged physical observation

Unit filter: `EarlyRangedPhysicalTests|EarlyClassAdmissionTests` plus affected equipment/physical/AI/
selection/initialization tests. Preserves retained `PrivateBattleOutcomeProgramTests`
`Single()` failures (`ImportedGrowthMatchesTheAcceptedConnectedBattleExperienceBoundary`,
`CompletedFlagSkipsOnlyTheAfterProgramAndRetainsItsJoinTail`), `#1491` (1,801 PASS / 6 FAIL / 1
SKIP), `school03` exit 2, and `#1519` lock-file failure.

Native witness (`remake/content/authored/early-ranged.json`, historical wrapper
`local/issue1523/run-native.ps1 -Kind spear|bow -Language en|zh-CN`, <3 s, <250 MiB peak, <1 MiB
JSON): lancer Unarmed (`ATT 20`, range 1) -> re-equip Short Spear (`ATT 26`, range 1–2) -> distance-2
attack -> archer distance-2 bow -> mage Stay -> enemy action -> lancer moves; second variant
(`unpromoted-archer`, `archer`, ATT 27, items `[173,127,127,127]`, Wooden Arrow 45, `zh-CN`).

## Typed JSON object-shape observation

Owned by [F2 admission correction](structure-and-quality-review.md#f2--p2-validate-json-object-shape-before-optional-field-discovery).
Tested `AuthoredScenarioPackageReader.FromDocumentBytes` + `GameSession.Start` directly against
Release `Domain`/`Application`/`Content` assemblies over scalar/malformed roots (`[]`, `null`, `1`,
`true`, `"scalar"`, `{}`, `{`), valid `hidden-spawns.json` and `battle-drops.json`, malformed
nested object shapes (`start`, `actors[0]`, `encounters[0]`, `placements[0]`, `world.programs[0]`,
`maps[0]`, `areas[0]`, `entities[0]`, `maps[1].battle`, `presentation`), unexpected/duplicate keys,
and `ruleProfile='unimplemented'`.
- **Confirmed:** malformed object shapes return `ContentError/object-required`; distinct results
  preserved for `{}`, syntax, unknown/duplicate, and unsupported rule. Engine gate: 1,594 PASS /
  30 optional-private skips; adapter Release 0 warnings/errors.

## Authored field-player return

Owned by [field-player binding across connected battles](../application/session-and-programs.md#field-player-binding-across-connected-battles)
and [B1 disposition](engine-script-boundary-review.md#b1--implemented-retain-field-player-binding-across-battle).
Unit filter: `FullyQualifiedName~FieldPlayerReturnTests` (prior to fix, 2 named-player outcome
cases failed with `program-entity` at after-program; preserved).
Native witness: `res://probes/engine_host_lifecycle_observation.gd` (`SF2_HOST_LIFECYCLE_CASE=direct-return`,
`SF2_EXPECT_FIELD_PLAYER=traveler`, `SF2_EXPECT_FIELD_SPEED=96`) on prelaunch variant of
`battle-drops.json` (`map='arena'`, flag 401, `player='traveler'`, `speed=96`, empty `before`
program). Passed in ~1.5 s (38 KiB total logs): real victory/return, `traveler` moved `x 768->864`
at `y 768` with speed 96, exit 0, zero runtime errors.

## Ordinary host lifecycle observation

[Issue #1375](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1375) repairing
[audit F1](structure-and-quality-review.md#f1--p1-make-host-ownership-and-return-wiring-cover-every-admitted-entry).
Probe: `res://probes/engine_host_lifecycle_observation.gd` over 8 prelaunch authored variants
derived from `hidden-spawns.json`, `jaro-conversion.json`, `battle-drops.json`, and
`poison-turn.json` (actual elapsed 0.35–1.28 s at fixed-fps 60; 245,982 bytes total reports/logs).

| Case | Actual result / boundary |
| --- | --- |
| `initial-appearance` | PASS: round 0 ordered `[returner, hidden]` tokens, blocked input, real spin/notice, exactly-once completion before queue and movement/cancel. |
| `initial-program` | PASS: round 0 region program, camera completion, two text acks, one region run, usable battle control. |
| `connected-appearance` | PASS: field interaction/before text, one `BattleLoad` mount beneath field-owned load/start with `ActiveBattle`, `survivor` appearance, detached field, battle control. |
| `direct-return` | PASS (on corrected witness): direct initial battle control, physical victory, one return view, same-session field movement. |
| `initial-prebattle` | PASS: root selects field for `ActiveBattle` load, `BattleLoad` mounts once, load/start text finishes before appearance and battle control. |
| `ordinary-control` | PASS: unmodified `hidden-spawns.json` action/cancel, STAY, automatic work, round 2 player control. |
| `terminal` | PASS: initial terminal Defeat label, no field attachment, input cannot restart ended battle. |
| `battle-failure` | PASS: stopped region program displays `battle-program-instruction`, retains round 0, rejects input (expected engine diagnostic, not native error). |

- **Preserved failures:** `direct-return-run1` **FAIL** (probe reconnected signal on reparent and
  read missing top-level position keys; stopped exit -1; probe fixed without product code change).
  Audit `local/issue1373` red results remain untouched; F2/F3, `#1047` Unknowns, the then-paused
  `#638` (later closed `NOT_PLANNED`), and private/natural reach remained separate.

## Jaro victory authored observation

Package: `remake/content/authored/jaro-victory.json`; probe: `res://probes/engine_jaro_victory_observation.gd`;
unit tests: `JaroVictoryTests`/`JaroVictoryProgramTests`. Observes before text -> adjacent attack
-> battle/recruitment text -> saved field anchor return -> Left movement, plus hidden-view input
suspension and exactly-once writes (<180 s, <2 MiB).

## Poison authored observation

Package: `remake/content/authored/poison-turn.json`; probe: `res://probes/engine_poison_observation.gd`;
unit tests: `PoisonTurnTests`/`PoisonSessionTests`. Observes STAY -> champion `3->1` nonlethal
feedback -> receiver `2->0` exhaustion, ordered removal, defeat -> next-round champion movement/
cancel, focus/hide suspension, and exact damage/action/death counts (<180 s, <2 MiB).

## Battle decision and inspection records

The [battle UI methods](../verification/battle-ui.md) give the current observation routes.
The [pre-migration composition source](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md)
preserves the original scenario details and commands. These results retain the layout, theme,
settings and input boundary of the named revisions.

### Battle decision reading-size observations (#2457)

**Confirmed, bounded native, [#2560](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2560).**
The [accepted version and launcher](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/1f6324e41a52895543ddf6d8b6a4bf760490cbdd/remake/docs/godot/battle-ui-composition.md#decision-and-inspection-reading-sizes-2457)
used the Windows renderer, an unshown desktop, instant text and isolated settings. At that
revision On used 36-unit body and 29-unit instruction roles and Off used smaller roles.
The legacy Off setting was retired by [#2570](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2570).

| Receipt | Observed scope |
| --- | --- |
| Cursor and Full | 17 native measurements in zh-CN at 1920×1080. Hover identity/vitals, Land and details used body size and inspection/Back instructions used hint. Full Back after resize restored the same enemy cell. The composite corridor then failed before a complete return result. |
| Member | Independent English run at 1600×900 with a fitted 1920×1080 viewport. All four Options captions, Map and its selected unit, wrapped member/class, spell, four slots and slot-four description measured within the layout. Map legend wrapping and known-unit selection preserved map bounds. Map Back restored its Options row, host cover restored member and slot, and hierarchical Back reached Movement. 27 matching samples, exit 0 and clean runtime log. |
| Apply and commands | Independent run started English Off, applied Chinese and On, then resumed the selected Magic command at the same revision. The first 3560×2089 client/viewport frame retained all four hit regions. A fresh pointer click opened Magic and a fresh movement input worked after Back. At 1600×900 and 1920×1080 the observer covered the invalid physical target without spending resources, Magic/Item exact row returns, inert row gaps, stale-pointer rejection on resize, Main Back and a fresh Stay that advanced the turn. 114 matching samples, exit 0 and clean runtime log. |

**Retained attempts.** The first headless command run missed `BattleUi/Content`. A second
headless attempt measured 12 Movement labels and reached Main with zero native client size.
The first corridor sent shared Escape while in Movement and opened Host Menu. Native
inspection-b reached the 17 Cursor and Full measurements and same-cell Full Back, then
shared Escape on Cursor requested local Back where the observer expected Host Menu.
The observer uses the installed non-Menu Cancel binding for the local page and visible Menu
for cover. The independent Member and Apply routes exercised the corrected inputs.
A complete standalone inspection-b replacement receipt remains **Unknown**. Human reading
comfort and physical controller feel remain **Unknown**.

### Battle menu, preview and target observation records

- **Vertical Main and ordinary Stay.** The
  [accepted compact command record](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/7082b441dccc546474a2cabbb01218181a3f8360/remake/docs/godot/battle-ui-composition.md#reproduce-the-main-rows)
  covered English keyboard and Chinese mapped pad, all four rows and wrap at 1600×900 and
  1920×1080, actual row clicks, Back from Attack and exact Magic/Item entry, and no spend from
  browsing. A cross-resize release was rejected. Private Battle01 drew registered command
  art and Stay advanced exactly once from pad Confirm or a complete click. The authored
  Search route opened its own confirmation, canceled, then displayed the Item result.
  Initial geometry exited 1 by comparing fitted canvas with physical client coordinates.
  First Stay runs exited 1 on the old cardinal Down assumption. The corrected runs used
  the viewport transform and traversed the vertical rows. One private attempt reported six
  ObjectDB instances at exit and the rerun emitted no warning.
- **Preview and selected target.** The
  [#2190 movement return](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/6619cceaa5f7350069d344bc8f120215da503bb2/remake/docs/godot/battle-interaction-baseline.md#allied-traversal-range-2019)
  retained the preview at (5,3) and origin range at (3,3) after Back. Fresh Right still
  reached (6,3). The
  [#2107 decision observation](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/1e38d52496421d25ea45ea85d772f597eff602c2/remake/docs/godot/battle-ui-composition.md#reproduce-the-battle-decision)
  used keyboard, pad and axis to distinguish fresh target edges, legal/invalid pointer cells,
  stale gestures and exact parent returns. Disabled zero-target Attack was observed at Main.
  An empty Target after normal action entry had static coverage. The
  [#2080 input and Stay recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#reproduce-target-navigation-and-stay)
  identifies the separate one-, two- and zero-target, notice, Give and Drop cases.
- **Rule-backed footprint.** The
  [BLAZE2 and AURA4 observation](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/4c88f006fbb863e5a28b38b041b5dcf13a4ac6dc/remake/docs/godot/battle-ui-composition.md#rule-backed-action-footprint)
  recorded five nominal BLAZE2 cells and two recipients, and AURA4's ordered source-side
  recipients. Repeated reads preserved revision, RNG, turn and resources. Back cleared marks.
  Confirmation paid once and returned to usable control. Healing Rain was a controlled engine
  case. See the [capability record](capability-acceptance-records.md#battle-action-preview-and-status-card-readability).
- **Compact-list predecessor.** The
  [historical mixed Church/battle review](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/ui-scene-review.md#direct-reproduction)
  recorded earlier Battle01 HEAL targeting, Item and staged Stay cancellation, and resource/RNG
  equality while browsing. Some runs reported four or six ObjectDB instances. Cause **Unknown**.
  The ordinary Stay route now commits directly.
- **Movement refusal within the shared feedback observation.** The
  [#2457 appearance-route record](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#shared-feedback-reading-sizes-2457)
  observed a Movement refusal at unchanged revision and preview. The movement menu carried
  the reason, while global feedback stayed hidden. On the initial attempt, Cancel opened
  inspection and the inherited wait stopped on the previous refusal. The successful route
  cleared it with a legal Right input and went on to observe the appearances.

### Battle inspection and Member observation records

- **Inspected range and return.** The
  [#2081 controlled corridor](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#reproduce-the-inspected-movement-field)
  passed with Reduced Flash off/on, with ally and hovering enemy traversal, legal stops,
  empty terrain, subordinate page hiding and unchanged state/seed signature. This was an
  earlier route than the #2560 composite corridor. Exact original pulse, graphics and timing
  remain **Unknown**. The
  [foundational inspection and Map record](presentation-agreement-records.md#battle-movement-selection-inspection-member-navigation--camera-records)
  owns the earlier #1633/#1686 methods and private disclosure boundary.
- **Roster and registered portraits.** The
  [shared roster record](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#reproduce-the-shared-roster)
  covered 2 and 14 battle members, length-64 name, defeated and absent details, exact focus
  and scroll, and free return. The first large attempt's length-65 ID failed admission.
  The first field attempt failed with `field-preparation-unsupported` before adding matching
  item metadata. The first long-name detail layout failed its width check and passed on rerun.
  Native authored admission rejects uninitialized allies. Its unavailable details and nearest
  surviving row were checked at query/source boundaries. The
  [registered portrait record](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#reproduce-registered-portraits)
  observed Battle02's custom seven-character name, borrowed row portrait, and independent
  Map66 Prepare Back. It preserves `observation-party-rejected`, the premature Battle02
  deadline, `observation-input` for a non-copied start, `ally-formation` for omitted deployment,
  and two signal disconnect errors on reparent/exit. Corrected starts and subscription
  restored the named routes. The mounted empty roster had no actor or stale description
  and returned to Options. Shutdown warnings of two or four instances remain recorded.
- **Member layout and actual input.** The
  [layout record](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#reproduce-the-native-member-layout)
  preserves the zero-width body failure in the capacity, retained-member click and parallel
  reading checks, followed by a failed accounting height check. Corrections passed the
  narrow observers; earlier roster arrows behind the frame were also corrected. The
  [native Member input record](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#native-member-input)
  retains pilot settings rejection, missing locked restore, the actual movement field shape,
  the incorrect retained-slot expectation after leaving Items, and the `_can_process`
  error restoring focus during a host process-mode change. Corrected cases passed remapped
  input, pane/row/slot retention, pointer release and clean return. Map66 and empty roster
  retained two ObjectDB warnings with WAV audio identified in verbose logs.
  Live membership removal during pause and physical-device comfort remain **Unknown**.
  The [field Member record](field-program-verification-records.md#field-member-records) owns
  the field-only account and Prepare runs.

### Battle reader and card observation records

- **Shared description and return.** The
  [#2113/#2085 observations](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#reproduce-shared-description-reading-and-inspection-return)
  exercised scoped reader overflow in both locales, named return targets, a resize between
  press/release, same-cell return, and retained Member scroll. The linked close-up route
  resized a covered live message and resumed its actual completion. The
  [versioned spell observation](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#reproduce-selected-spell-descriptions)
  read two ranks, area, self, insufficient MP, unbound effects and paid Silence suppression.
  Mapped input and wheel did not change the gameplay signature. Its field counterpart
  read free HEAL and DETOX 2, returned through selection pages, and observed an actual
  recovery with MP deduction. That field process exited 0 with two ObjectDB instances.
- **Target Help.** The
  [#1686 review](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/ui-scene-review.md#9-remaining-differences-in-play)
  checked English and Chinese F10 guidance for preview on hover, commit on complete legal
  click, and invalid click with free Back. Its pinned source records the `help`,
  `battle` and `wide` vitals observer routes and launch settings.
- **Card and terrain.** The
  [legacy card observation](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/battle-ui-composition.md#readable-battle-status-cards)
  compared fitted and native geometry, name and class reflow, aligned gauges, public wide
  vitals, card shielding, invalid Target and a legal commit. The earlier window recovery
  covered the pending target at 1280×720 and restored it at 1920×1080. The
  [F4/F8 visual review](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cb796c485839fdac761d0095ae7fe9d7b7f5dccb/remake/docs/godot/ui-scene-review.md#battle-card-and-terrain-visual-review)
  sampled both languages, the terrain on an empty cell, a long authored name and wide HP.
  Its 30-unit measurement belongs to the pre-fixed-role card. Physical feel, reading
  comfort, campaign-wide visual acceptance and DPI coverage beyond the named samples
  remain **Unknown**. See the [existing capability record](capability-acceptance-records.md#battle-action-preview-and-status-card-readability).

## Battle discard authored observation

Package: `remake/content/authored/battle-discard.json`; probe: `res://probes/engine_discard_observation.gd`;
unit tests: `BattleDiscardTests`/`BattleDiscardSessionTests`. Observes Drop (`R`), Sky Orb refusal,
normal Herb and equipped Achilles discard, free return to ActionChoice/preview, outer Cancel
retaining inventory/Deals, independent Equip (`E`)/Item (`I`), and focus/hide suspension. Preserves
[predecessor failure records](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1363#issuecomment-6458523190).

## Battle Give authored observation

Package: `remake/content/authored/battle-give.json`; probe: `res://probes/engine_give_observation.gd`;
unit tests: `BattleGiveTests`/`BattleGiveSessionTests`. Observes Give (`G`), normal transfer and
full-pack exchange, equipped removals, stage cancellations, focus/hide suspension, later Equip/Herb
use, and movement/cancel (<180 s, <2 MiB).

## Connected battle Give observation

Owned by [connected battle Give agreement](../domain/gameplay-rules.md#connected-battle-give-agreement).
Unit tests: `ConnectedBattleGiveTests`, `BattleGivePersistenceTests` (in-memory v2 codec).
Native probe: `res://probes/engine_connected_give_observation.gd` (`SF2_INSPECTION_ROUTE=keyboard`,
`SF2_INSPECTION_START=$registeredMap57Start`, `SF2_EQUIPMENT_ZH=0|1`, `SF2_DISPLAY_CATALOG=$reviewedWorldCatalog`,
`SF2_VIEWPORT_OUTPUT`).
- **Confirmed:** EN/default (5.4 s) and `zh-CN`/remapped/catalog (4.3 s) both <250 KiB, exit 0,
  zero native ERROR, 4 retained ObjectDB exit warnings. Prior probe parse failure and catalog-less
  Chinese template-only run remain recorded separately.

## Connected battle discard observation

Owned by [connected battle discard agreement](../domain/gameplay-rules.md#connected-battle-discard-agreement).
Unit tests: `ConnectedBattleDiscardTests`, `BattleDiscardPersistenceTests` (in-memory v2 codec).
Native probe: `res://probes/engine_connected_discard_observation.gd` (same Map57 start and catalog
env vars as connected Give).
- **Confirmed:** EN/default (3.8 s) and `zh-CN`/remapped/catalog (3.6 s) both <250 KiB, exit 0,
  zero native ERROR, 6 retained ObjectDB exit warnings; Chinese names resolved Chester/wooden stick/
  Herb from selected catalog. First native failure (asserted `null` instead of Unarmed slot 4
  sentinel) remains preserved separately.

## Battle equipment authored observation

Package: `remake/content/authored/battle-equipment.json`; probe: `res://probes/engine_equipment_observation.gd`;
unit tests: `BattleEquipmentTests`/`BattleEquipmentSessionTests`. Observes carried Achilles
ineffective attack -> next turn Equip (`E`) -> Unarmed/alternate range/Achilles preview & cancel ->
equip Achilles -> effective Taros damage -> movement/cancel (<180 s, <2 MiB).

## Connected battle equipment observation

Unit tests: `ConnectedBattleEquipmentTests`, `BattleEquipmentPersistenceTests.FreeEquipmentSurvivesV2RecordRestoreActualAttackAndFieldReturn`
(in-memory v2 codec). Native probe: `res://probes/engine_connected_equipment_observation.gd` on
controlled Map57 start (`(8,14)`, facing 3, speed 32, flags `[0,1,2,32,33,34,66,80,401,451]`;
`SF2_EQUIPMENT_ZH=1`, optional `SF2_EQUIPMENT_APPROACH_ONLY=1`).
- **Confirmed (`#1646`):** EN ordinary and `zh-CN` remapped runs complete Map57 entry, free
  Unarmed/re-equip (`ATT 8->5->8`), preview/cancel, physical damage delivery, and subsequent player
  control (<75 s, <2 MiB). Existing ObjectDB/WAV/playback exit warnings remain **Unknown**.

## AURA authored observation

Package: `remake/content/authored/aura-healing.json`; probe: `res://probes/engine_aura_observation.gd`;
unit tests: `AuraHealingTests`, `AuraHealingSessionTests`, `HealingRulesTests`
([Issue #1359](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1359); preserves
[predecessor failures](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1357#issuecomment-6451208918)).
Observes AURA 1–4 cycling, AURA 4 self-center recovering placed/neutral/distant allies in
source-slot order, cancel, cost/EXP/award ordering, hide/focus suspension, and next-actor movement.

## Caravan authored observation

Package: `remake/content/authored/caravan-travel.json`; probe: `res://probes/engine_caravan_observation.gd`;
unit tests: `CaravanTests` (preserves [predecessor handoff](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1355#issuecomment-6445201005)).
Observes Right boarding/shrinking, 5 river steps, landing, Down/Up walking and green zone flag,
view hide/show suspension, and exactly two mode commits (<180 s, <5 MiB).

## Jaro conversion authored observation

Package: `remake/content/authored/jaro-conversion.json`; probe: `res://probes/engine_jaro_conversion_observation.gd`
(preserves [PR #1354 failures](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1354#issuecomment-6434646121)).
Observes trigger entry -> Stay -> next-round played flag & conversion -> two dialogue acks ->
automatic ally physical combat -> played-flag suppression -> usable Down movement (<180 s, <5 MiB).

## Hidden-spawn authored observation

Package: `remake/content/authored/hidden-spawns.json`; probe: `res://probes/engine_hidden_spawns_observation.gd`
(preserves [`#1351` seven failures](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1352#issuecomment-6434280116)
and `#1341`–`#1349` failures). Observes trigger entry -> Stay -> enemy checked-word clear ->
next-round `[returner, hidden]` appearance spin/fade -> kill returner -> later-round appearance ->
Down movement (<180 s, <5 MiB).

## Prism laser authored observation

Package: `remake/content/authored/prism-laser.json`; probe: `res://probes/engine_prism_laser_observation.gd`;
unit tests: `PrismLaserTests`/`PrismLaserSessionTests`. Observes off-ray Stay (no laser) -> move
onto ray -> Stay -> Flower hits companion, leader, and sentry in source-slot order (removing two
HP-1 targets without ally kill credit) -> leader Down movement (<180 s, <5 MiB).

## Battle item-drop authored observations

Packages: `remake/content/authored/battle-drops.json` and `battle-drops-full.json`; probe:
`res://probes/engine_battle_drops_observation.gd`; unit tests: `EnemyItemDropTests`/
`EnemyItemDropSessionTests`. Observes direct drop receipt vs. silent full-pack Deals fallback,
field return, walking retry, and held once-flag suppression on second kill (<180 s, <5 MiB).

## Leader cleanup authored observation

Package: `remake/content/authored/leader-cleanup.json`; probe: `res://probes/engine_leader_cleanup_observation.gd`;
unit tests: `LeaderCleanupTests`. Observes ferryman talk -> gate defeat -> ordered field death
cleanup of gate and living survivor -> victory text -> usable Left exploration (<180 s, <5 MiB).

## Taros authored observation

Package: `remake/content/authored/taros-effectiveness.json`; probe: `res://probes/engine_taros_effectiveness_observation.gd`;
unit tests: `TarosEffectivenessTests`. Observes non-Bowie apprentice with equipped item 61
(ineffective, no recoil/damage) vs. bound champion (normal damage/recoil) and returned battle
control (<180 s, <5 MiB).

## Battle Search observation

Owned by [`#1649`](capability-acceptance-records.md#battle-search-capability). Package:
`remake/content/authored/battle-search.json` (plus prelaunch full-pack copy filling champion slot
4); probe: `res://probes/engine_battle_search_observation.gd`; unit tests: `BattleSearchTests`.
Observes unfaced Stay, delivered preview/facing, Down Search, Cancel, receipt, turn suffix, opened
marker, full-pack free refusal/outer undo, and EN/`zh-CN` remapped captions (<75 s, <2 MiB).
Authored fallback nouns remain distinct from the provenance-bound private `#1602` catalog.

## Weapon composition observation

Owned by [weapon-frame composition (`#1620`)](../godot/battle-scenes.md#weapon-frame-composition-1620).
Probe: `res://probes/engine_weapon_layer_observation.gd` on controlled Map57 approach
(`SF2_WEAPON_SWORD=0|1`, `SF2_WEAPON_FRONT_VARIATION=0|1`, instant `zh-CN` settings).
- **Confirmed bounded native:** Chester knight attack (`layer1->Z1` under `body Z2`), Bowie Wooden
  Sword Herb gesture (`sequence 0`, hold 15, both-flip weapon 50), and prelaunch authored valid-content
  variation (`layer 1->2`, `behind->front->behind`, unchanged gameplay/RNG). Reports <60 KiB,
  <30 s/run, zero native ERROR, ObjectDB exit warnings **Unknown**.
- **Completed discovery failures preserved:** old layer mapping failed knight idle and early
  teardown read freed host; two-actor march and single-actor sword attack reached defeat; initial
  item check omitted list selection; initial static script expected ROM binaries in Git instead of
  comparing pinned ROM sequences directly (128 bytes).

## Battle Speed and message observation

Owned by `#1650` (`#1686` replaced cardinal battlefield Options with Up/Down rows; use
[current production observer](../godot/battle-interaction-baseline.md#direct-production-reproduction)
case `retreat` for current Options/Speed/Back; pinned legacy driver at
[`83a5d47a`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/83a5d47adcabab295420ef15a54848529180cd2e/remake/game/probes/engine_battle_speed_observation.gd)).
Probe ran `stone-court.json` across `transaction`, `restore`, and `baseline` modes (<6 s, <100 KiB),
proving B rollback, A/C persistence (preserving custom `47.5 cps`), preset cycling, new-process
restore, and identical gameplay/RNG between visible and suppressed hit/coin messages.

## Private world mutation probes — preserved run records

Historical measurement records for [`Sf2.Remake.PrivateAdmission`](../development-and-verification.md#private-world-mutation-probes)
(`#1569`/`#1576`, .NET 8.0.31 / `System.Text.Json 8.0.0.0`):

| Expected and actual result | Bytes | Failure kind |
| --- | ---: | --- |
| `accepted` | 125,828,417 | none |
| `world-rom-identity` | 125,828,417 | `ContentError` |
| `raster-identity` | 125,799,637 | `ContentError` |
| `missing-sprite-visual` | 125,809,545 | `ContentError` |
| `document-size` | 146,157,627 | `ContentError` |

- **Confirmed runs:** root and `remake/` invocations exited 0 in `3.03`/`3.04 s` (peak
  `1,891,250,176`/`1,892,032,512` bytes, `146,827,114` scratch bytes); default JSON serialization
  expanded `125,828,417` bytes to `146,157,627` bytes (`4,064,367` `\u002B` escapes), whereas
  `UnsafeRelaxedJsonEscaping` preserved `125,828,417` bytes under the `134,217,728`-byte reader
  guard. Synthetic 397-byte negative path/dependency checks exited 1 before writing scratch.
- **Preserved failures:** initial run without staged 8 encounter dependencies failed
  `private-encounter` before provenance (`local/issue1569/measurement.log` retained); subsequent
  staged-TEMP run passed 2/0/0, final direct run passed 5/5 in `3.07 s` (`1,731,530,752` B peak;
  original serial measurement `1.63 s` / `2,002,157,568` B peak). Preserves the completed
  2,069 PASS / 25 FAIL / 2 SKIP aggregate and later 20 PASS / 2 FAIL disposition.
