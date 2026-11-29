# Opening Session Lifecycle Historical Records

> - **Current lifecycle and persistence owner:** [Opening Session Lifecycle and Field Persistence](../application/opening-session-lifecycle.md)
> - **Current operational configuration (supersedes historical `derived/issue2xxx` / `handoffs/issue20xx` wrappers below):** [Local Private Inputs](../../../docs/operations/local-private-inputs.md#player-profiles-fixtures-and-runs) · [Canonical 4-Role Media Selection](../content/metadata/selection.json) · [select_save_profile.ps1](../../tools/select_save_profile.ps1)
> - **Verbatim pre-split archive:** [`opening-session-lifecycle.md` at `a3e6c638`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/a3e6c638ef73d67d6532dd00d3bda807b348ac04/remake/docs/application/opening-session-lifecycle.md)

This archive retains per-slice observations, benchmark tables, regional v1/v3 Save/Continue logs, failed observer runs, and superseded operational recipes moved out of `opening-session-lifecycle.md` during `#2383` Phase C2.

> **Evidence boundary:** Moving historical logs here is a documentation reorganization only—it does not rerun observations, upgrade any **Unknown**, expand natural-play claims, or treat closed [`#1716`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716) (ObjectDB shutdown warnings) or [`#1456`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1456) (human play preparation) as resolved root causes or complete human acceptance.

---

## Startup Preparation and Title/Witch Records

### Startup content preparation measurements (#2283)

**Confirmed remake observations (`#2283`, historical package inputs):** Exercised [engine_witch_continue_observation.gd](../../game/probes/engine_witch_continue_observation.gd) against `derived/issue2282/buff-v1` (plus `derived/issue2252` opening and `derived/issue2255` entry/display selections) with disposable save namespaces, comparing immediate opening Skip (`dwell=0`), `dwell=1.0s` / `dwell=3.0s`, empty/abnormal/corrupt slots, `New Game`, mid-session external slot mutation (`save-record-changed`), mid-session world file mutation (`save-content-changed`), and locked-input retry (`EntryContentPreparation` does not cache transient admission failures).

- **Observed behavior:** Background `EntryContentPreparation.Read` overlapped opening/Title/Witch dwell so Continue slot selection reused the admitted `ScenarioReadResult` (`reads=1` across cancel + reopen + restore) without blocking the Godot main thread; `New Game` serialized via `Exclusive<T>` and mounted Map3 once after atomic initial save; corrupted/changed inputs rejected before Witch `226`/`224` and never mounted a session.
- **Historical scope note:** Latency, GC counts, and working-set samples recorded in the pre-split archive (`a3e6c638`) are single-host bounded regression checks under those historical `derived/issue2282` inputs, not portable latency guarantees. For current media selection use [selection.json](../content/metadata/selection.json).

### Title lifecycle investigation (#1447)

**Confirmed remake investigation (`#1447`):** Established the Title -> Witch greeting (`216`) -> Witch menu -> Back-to-Title lifecycle, finite Title/Witch audio handoff, and input isolation boundaries. Companion UI gap records remain in [Opening UI Gaps](opening-ui-gaps.md#entry-and-exploration-matrix) and [Host Verification Records](host-verification-records.md#title-witch-new-game-savecontinue-preparation-feedback--church-observations). Title animation expansion and idle attract choreography remained explicitly deferred.

---

## Pre-Title Opening Implementation and HD Records

### Bounded scene implementation (#2250)

**Confirmed bounded pilot (`#2250`, accepted in `#2251`; full 4-script startup integrated in `#2252` / [PR2254](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2254)):**

- **Pilot package (`#2250`):** `python -m sf2tool.remake_opening_scene` selected complete `IntroCutscene1` and the `IntroCutscene2` prefix ending after the first post-tint storm pair restored (Map65, effects `183`/`187`, 81 localized lines `4186–4266`, command9 PCM + accepted modern SFX). Confirmed automatic playback in EN and `zh-CN` with 6 Reduced Flash storm restoration pairs and zero save writes or party/gold mutations after moving producer scratch away ([package details](../content/presentation-assets.md#controlled-opening-scene-package-2250)).
- **Bounded Accelerate observation (`#2344`, using the `#2252` 81-line opening package):** Against the 81-line timed opening package (no `W1`/`W2` input tokens) at fixed 60 process frames/s, 12 frames of automatic dialogue advanced 18 simulation ticks with default Shift (`1.5×`) and 36 ticks with remapped pad input at `3×`. Focus loss restored `1×` (background-off paused; background-on ran at `1×`). A **shortened first-scene natural-end control** and whole-package Skip both required fresh Title input before Witch greeting (`216`); this bounded `#2344` control does not claim a fresh full four-act accelerated run.
- **Retained Unknowns:** Original hardware timing, C4 synthesis parity, and human visual/listening approval remain **Unknown**.

### Opening HD completion (#2324)

**Confirmed remake observations (`#2324`, historical package `derived/issue2324/opening-hd-v1/opening/opening.json`; canonical selection now in [selection.json](../content/metadata/selection.json)):**

- **Producer pilot and full build:** Pilot (3 Map65 blocks × 10 banks + 6 strips for `183`/`187`) ran in `0.211s`, writing `75,861` bytes (initial plain locked Python run failed due to missing Pillow; resolved with `uv run --locked --with pillow==11.3.0`). Full build ran in `2.446s`, writing `27,250,723` bytes (`77.91 MiB` peak; world `7,162,097` bytes, `127` Map65 blocks, `166` context rasters, 9 alternate storm banks). Cold rebuild was byte-identical across payload files.
- **Controlled camera defect fixed:** At `1920×1080`, a `target -> entity 130 -> target` transition kept logical X `2688` (168 source px) while drawn origin jumped from `48` to `-24` source px (`288` screen px) because entity-following clamped against Map65's 432 px width vs. the 480 px view. Unifying logical-plane projection for admitted scene-palette maps eliminated the jump.
- **Confirmed static camera operands (pinned SF2DISASM `c834c652`, `cs_intro1.asm`–`cs_intro4.asm`):**

| Source scene | Load/reload origins | Explicit destinations in source order | Followed source entities |
| --- | --- | --- | --- |
| Intro1 | Map42 `(2,5)`; reload `(15,0)` | `(15,5)`, `(21,1)` | Slade; neutral between rooms |
| Intro2 | Map65 `(7,2)`; reload `(7,2)` | `(7,4)`, `(7,2)` | `130`; neutral before return |
| Intro3 | Map42 `(21,1)`; reload `(21,1)`, `(0,3)` | None | Slade |
| Intro4 | Map65 `(7,3)` | `(0,5)`, `(7,5)`, `(7,5)`, `(7,1)` | `130`, `130`, `128`, `128`; neutral before second `(7,5)` |

- **Complete scene camera observation (`run-full-camera-v2`):** Ran all 4 unchanged source scripts in `416.598s` (`27,632` camera frames: `11,816` Map42, `15,816` Map65, `1,558` moving frames; live working-set sample `830 MiB` < `2 GiB` budget; zero errors/leaks). Every foreground/background and actor origin matched its draw's logical snapshot including quake and layer offsets.
- **Published-input & fallback runs (`run-published-hd-v3`, `small-v3`, `reduced-v3`, and post-AQUA `run-final-hd`/`original`/`missing`/`missing-art`):** Verified 1920×1080 and 1600×900 uploaded color-bank pixel equality against decoded PNGs, 1280×720 minimum-size recovery UI, and Original fallback when HD terrain/strips/storm banks are removed. Caching immutable HD resource banks across palette changes reduced the same witness run from `7.198s` to `4.785s`.
- **Retained failed observer attempts:** Two earlier pixel-comparison runs failed on GDScript float-vs-int JSON array comparison (direct offline digest confirmed pixels identical); earlier native observer type-inference errors and a full-camera run that omitted intentional quake offsets are retained as failed observations, not passed evidence. See [HD opening banks](../content/hd-rollout.md#opening-terrain-and-palette-banks-2324).

### First visible storm-map draw and actor fade (#2346)

<a id="first-visible-storm-map-draw-2346"></a>

**Confirmed first-draw modulation fix (`#2346`):** Keeping one exploration view across `Intro1 -> Intro2` (`1920×1080`) and `Intro3 -> Intro4` (`1920×1200`) discarded the outgoing baked darkness on Map65 load and drew bright terrain at modulation `1` before the incoming fade. Restoring black node modulation on settled-black scene-palette transitions held the first Map65 draw at brightness `0` (`Logical B (2688,768)` / origin `(48,45)` in Intro2; `Logical B (2688,1152)` / origin `(48,69)` in Intro4) until the scripted fade revealed actors.

#### Storm actor fade and reload (#2346)

**Confirmed blank-layout fade fix (`#2346`):** In Intro2 after resetting the layout/view and fading actors against blank terrain before reloading for dialogue, the projected origin jumped from `(-120,-3)` to `(48,45)` and a visible actor jumped from `(1632,556)` to `(960,364)` in one draw. Holding the settled-black staged frame for detached stationary views in the same area kept the actor at `(960,364)` (origin `(48,45)`) smoothly across the fade and reload. Observed via both single-act `--opening-act 2` ([debug launch](../verification/debug-port.md#development-default)) and ordinary `--entry` with Shift `1.5×` acceleration and Skip/natural release to Title. **Unknown:** exact original hardware reset sprite timing and the precise frame from the player's prior session.

---

## Unified Field Snapshot Cutover and Historical Pre-Cutover Analysis

### Pre-cutover snapshot gaps and regional disposition (#2045)

At baseline `2cf93119`, regional v1/v3 save recipes exhibited concrete counterexamples that motivated unified field **v6** snapshots (`#2045`):

- **Loaded body vs. fresh flags:** Post-rally Galam (`F663`) kept default Talk/zone bindings and retired slots while fresh `F663` entry selected a different body; `MapTransfer.Scroll` could swap map bindings while retaining population; Castle `F610` kept retired `cs-53176` slots.
- **Working layout & active roof:** Calling `RoofOnLoad` after applying layout diffs could back up already-overlaid roof words or lose the active roof record.
- **Physical slots, raft & ambient motion:** Dense 0-based assumptions broke sparse raft slot `31` (`entity-159`); restarting `RandomWalkEntity` altered the next `MainSeed` draw; Ketto/Pacalon idle merchants needed hard-coded suppressions.
- **Field registers:** `ExplorationTextRunner.Initialize` cleared `EntityServices`, `WindowFixPending`, and `PaletteColorTransition` tick relationships.

These gaps were resolved across the three `#2045` slices: physical visit binding (`FieldVisitSnapshot`), settled candidate & ambient action bindings (`SettledFieldSnapshot`, `FieldVisitBindings`), and v6 disk reader/writer cutover (`#2049`).

### Implemented field snapshot cutover

**Confirmed in the remake (`#2049`, `#2053`; historical package `derived/issue2035/galam-town-v1`, historical runner `handoffs/issue2049/unified-field-v6`):**

- Ordinary Save and fresh Title Continue at Map17 `(18,4)` West (kitchen start, refused by the pre-cutover binary) produced a `19,030`-byte v6 record (6 containers deep, well within `1 MiB` / depth `32`), retaining Slade's follow link and slot 12's closed patrol and accepting the next Left input into Map16. Native Galam Church Record and ordinary Save produced `52,206` and `52,202` bytes.
- **Control matrix (`#2049`):**
  - *Galam Church Record:* Priest talk -> Record at `(27,7)` published Map16 Egress + `F399`; subsequent ordinary Save preserved them; kitchen Save preserved Map3 + clear `F399`.
  - *Definite publication failure:* Directory-as-lock refused Record, leaving primary/backup bytes and live Egress/`F399` intact.
  - *Corrupt primary recovery:* Explicit confirmation promoted a healthy v6 backup on structural corruption; version/content/unknown-field refusals left both files unchanged.
  - *Missing sprite attachment:* Checksum-valid save with missing required sprite rejected before adoption, keeping the live previous session usable.
  - *Native cue delivery:* Already-delivered finite cues stayed silent with completion eligibility; advanced pending finite phases reported `restore-music-phase`.
  - *Retained readers:* Title Continue loaded v1 anchored Map3 / B01 / B07, scene-bearing v1 Yeel, v3 town/castle/tower, and v2 battle (engine tests cover battle v4/v5). Resaving a restored v3 castle slot wrote v6 to another slot without modifying the v3 primary.
  - *Pre-cutover binary protection:* Adapter at `c62a53ef567c98e2e69e87532dcee7e9eddd38b8` reported `save-version` on a v6 primary beside a readable v3 backup and refused both Continue and overwrite, leaving both files byte-identical.
- **Cross-visit mechanism matrix (`#2053`):** Tracked in [Remaining Save Coverage](../application/pre-voyage-optional-locations.md#remaining-save-coverage). Unit controls run via `uv run sf2 verify engine` (`SettledFieldSnapshotTests`, `FieldVisitSnapshotTests`, `BattleSaveReturnTests`, `BattleSaveProgressTests`).

---

## Historical Legacy Savepoint Boundary and Regional Observations

<a id="implemented-savepoint-boundary"></a>

### Implemented legacy savepoint boundary

Prior to the `#2049` v6 cutover, field saves used `GameSession.QuerySave` / `CaptureSave` with finite location-and-flag recipes (`OpeningRestore` / `Sf2OpeningRestore`), covering pre-messenger Map3 `(56,3)`, joined Map3 `(32,13)` (default & F609), Battle01 Map57 return, Battle07 Map58 return, and six regional scene-bearing visits below. Those writer paths are superseded by v6; reproduce writer-specific historical assertions only at their recorded pre-cutover revision. Legacy read/restore compatibility remains active in `OpeningRestore.Build`.

> **Operational note:** The six regional observations below cite historical `derived/issue20xx` packages and `handoffs/issue20xx` runners from their acceptance dates. They are preserved strictly as historical provenance—do **not** use them as current player or developer launch instructions (use [selection.json](../content/metadata/selection.json) and [select_save_profile.ps1](../../tools/select_save_profile.ps1)).

#### Granseal F506 Save and Continue observation

- **Issue & historical input/runner (`#2034`):** `derived/issue2034/granseal-f506-v1` (`102,142,485` bytes, extending `south-shrine-v1` with Map3 Church binding; `handoffs/issue2034/granseal-f506-v1/Run.ps1`).
- **Confirmed remake observation:** Post-Battle06 Map66 `(30,45)` Search (`F213` Mithril) -> Map3 F506 -> save before Kiwi `(37,22)`, cancel overwrite, decline Kiwi, save again -> separate Continue processes -> name Kiwi `SHELL` (`F6`/`F38` + in-visit follow) -> exit/reentry retires resident -> priest `(32,13)` Church Record -> held lock produced `save-storage-unavailable` preserving bytes and `F399`/Egress -> retry Record committed Map3 Egress/`F399` consumed by Map66 Magic Egress; legacy default/F609/Yeel slots also continued.
- **Retained warnings & Unknowns:** All 9 native processes exited 0; **6 logged ObjectDB shutdown warnings** (6 objects on Record writer, 2 on others — retained `#1716` Unknown). Original timing, SRAM parity, and broader Granseal branches remain **Unknown**.

#### Galam town Save and Continue observation

- **Issue & historical input/runner (`#2035`):** `derived/issue2035/galam-town-v1` (`102,142,557` bytes, adding Map16 Church refuge `(27,7)` Up; `handoffs/issue2035/galam-town-v1/Run.ps1`).
- **Confirmed remake observation:** Kitchen diagonal-stairs start (`F73`) -> pre-rally save -> cold Continue completes rally once -> save/Continue retains hidden army, removed aliases, and default priest -> reverse kitchen warp loads F663 population. Battle05 return `(16,18)` (`F505`/`F663`/`F664`) crossed completed guard zone, opened `F207` Healing Herb chest once, exercised default and F663 priest Record, lock-held refusal preserving bytes/registers, post-Battle06 Map18->Map66 Egress back to Map16 `(27,7)` Up, and legacy Map3/Yeel reads.
- **Retained Unknowns:** Original SRAM/timing parity and unadmitted setup families.

##### Reproduce the Map16 observation

Historical reproduction used `handoffs/issue2035/galam-town-v1/Run.ps1` across groups `pre`, `return` (with held `slot1.lock` on `return-record-failure`), `egress`, and `legacy1`–`legacy3`, and `PublishWorld.py` to add the Map16 Church binding from `derived/issue2034/granseal-f506-v1` plus pinned `c834c652` upstream. Exact historical PowerShell invocations remain verbatim in [`a3e6c638`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/a3e6c638ef73d67d6532dd00d3bda807b348ac04/remake/docs/application/opening-session-lifecycle.md#reproduce-the-map16-observation).

#### Hawel house Save and Continue observation

- **Issue & historical input/runner (`#2039`):** `derived/issue2035/galam-town-v1`, `handoffs/issue2039/hawel-save-v1/Run.ps1`.
- **Confirmed remake observation:** Post-Battle03 Map66 `(6,6)` -> Map43 house arrival (Save refused during dialogue) -> Kazin join + Map43 Egress -> `(11,4)` Up Search opens `F135` Antidote chest -> default visit Continue retained opened layout, parked Hawel, retired soldiers, Kazin follow link, diary `(3,3)`, non-repeating Search, and south exit to Battle04. Post-Battle06 `F612` revisit preserved Kazin roster without same-visit follow link, incoming Egress/`F399`, diary, and south exit to Map66 `(6,6)`. Legacy Yeel/Galam slots continued; relabeled `F612` corrupt scene rejected cleanly.
- **Retained Unknowns:** Ordinary `F136` chest acquisition on sampled routes and original SRAM/timing parity.

#### Granseal Castle Save and Continue observation

- **Issue & historical input/runner (`#2041`):** `derived/issue2035/galam-town-v1`, `handoffs/issue2041/granseal-castle-save-v1/Run.ps1`; engine controls in [`CastleSaveTests`](../../tests/Sf2.Remake.Engine.Tests/CastleSaveTests.cs).
- **Confirmed remake observation (Maps 19/20/21):**
  1. Map19 default storeroom `(9,11)` Up: `F130` Angel Wing chest non-repeating after Continue; wall blocks Down.
  2. Map20 `F501` `(38,41)`: diagonal `CURRENT` stairs to `(39,53)`, reverse stairs to `(39,39)`, east exit to Map19 `(35,7)`.
  3. Map19 `F609` `(29,8)`: Save refused at commission choice; accepting committed `F89`/`F610` and retained retired procession slots/removed aliases across Continue.
  4. Map19 `F506` `(29,16)`: completed `F620`/`F621`/`F83` kept king/minister resident follower slots (`130`/`129`).
  5. Map19 `F507` `(16,6)`->`(25,13)`: Save refused during `F622` dialogue; saved after `F623` keeping Astral/king/minister follower slots separate from force and non-retriggering warnings.
  6. Map21 `F609` `(4,16)` Left exited to Map20 `(3,36)`; legacy Hawel slot continued; mismatched setup rejected cleanly.
- **Retained failure & Unknowns:** Earlier royal readers hit a Godot Mono finalizer shutdown error after gameplay checks passed (runner updated to free host and pump tree before exit; see [teardown evidence](../verification/map3-commission-save.md#later-finalizer-faults-and-ordinary-quit)). Exhaustive room approaches, `F129`/`F131` receipts, and original SRAM/hardware parity remain **Unknown**.

#### Tower Save and Continue observation

- **Issue & historical input/runner (`#2043`):** `derived/issue2035/galam-town-v1`, `handoffs/issue2043/tower-save-v1/Run.ps1`; pinned source `c834c652` (`ms_map40_InitFunction`, `cs_53FE0`, Map57 `F506` copy, Map60 warps, `table_Followers`).
- **Confirmed remake observation (Maps 40/57/60/58):**
  1. Map40 `F506` `(14,14)` before/after Lemon Talk (prone pose & text cursor preserved).
  2. Map40 `F506` `(15,7)` -> `(15,6)` Mithril `F132` non-repeating after Continue.
  3. Map57 `(7,5)` open staircase + followers -> Up to Map60 `(53,1)`.
  4. Map60 `(61,9)` Down -> same-map portal `(13,2)`.
  5. Map58 `(13,36)` royal train -> Down to Map60 `(8,52)` and Up back to Map58.
  6. Map40 `F507` `(4,30)` default cast -> Down to Map21 `(9,2)` and back; mismatched setup rejected; legacy v1 Battle01/Battle07/Hawel slots continued.
- **Retained Unknowns:** Exhaustive optional Talk/landings, original timing, and SRAM parity.

#### Yeel Save and Continue observation

- **Issue & historical input/runner (`#2022`):** `derived/issue2022/yeel-f650-v1` (`102,036,676` bytes, adding Map5 Church anchor and `ms-map5-flag650`), `handoffs/issue2022/yeel-revisit-v1/Run.ps1`, and predecessor `church-anchor-v1` / `phoenix-wave-v1`.
- **Confirmed remake observation:**
  - *Default setup (`church-anchor-v1`):* Controlled guide approach Map5 `(7,7)` (`yeel-to-battle03-start.json`) -> ordinary Save kept `F399` clear / Map3 Egress -> Talk guide (`F72` set, `F4` clear) -> priest `(11,6)` Record committed `F399` + Map5 Egress to slot 2; both cold Continues matched; held lock refused write cleanly (`phoenix-wave-v1`).
  - *F650 revisit (`yeel-f650-v1`):* Map66 `(19,24)` Up into south Yeel loaded all 15 residents (no village Kazin), resident `140` displayed `807–809`, Search `(24,26)` granted Healing Seed + `F134`, ordinary Save preserved incoming Egress/`F399`, resident `141` Record saved at `(11,5)` committing `F399` + Map5 Egress, north exit/reentry kept `F134` non-repeating, and copied default-setup slots restored cleanly.

#### Secondary-layer field save observations (#1862)

**Confirmed bounded native acceptance (`#1862`, historical `handoffs/issue1862` over read-only `issue1861` world):** Both EN and `zh-CN` Desktop victory histories stepped from `(25,12)` onto layer 2 `(26,12)` and `(28,12)`, performed cold Continue -> Save with full field equality and layer-2 followers, reached `(32,12)`, hit the secondary wall on Right, and took the stairs to `(15,3)` layer 0. Legacy primary Creed/Desktop/Battle22/Battle19 slots retained full equality; 5 malformed/unsupported-layer records rejected without mutating slot bytes. Existing ObjectDB exit warnings persisted (`#1716` **Unknown**); unit controls live in [`LayeredFieldSaveTests`](../../tests/Sf2.Remake.Engine.Tests/LayeredFieldSaveTests.cs).

---

## Early Phase-1 Slices, Search/Greeting Receipts, and Retained Failures

### Early Phase-1 slices and restart criteria

The initial opening vertical-slice delivery plan (`#1420` New Game, `#1421` Save/Continue, `#1422` Field Preparation, `#1423` Search/branches, `#1424` Required Services, `#1425` Composed Loop) established the original Map3–Battle01 lifecycle closure and restart acceptance checklist. Within that historical opening boundary, `#1422` covered only non-RNG recovery/Equip/Give/Drop before permanent-growth items were added, and `#1424` excluded shops, Church promotions, and curse removal (now superseded by the shared Church/growth/shop owners linked in [Opening Session Lifecycle](../application/opening-session-lifecycle.md)). Composed `#1425` acceptance is owned by [Composed Opening-Loop Acceptance](opening-loop-acceptance.md); current campaign capabilities through Battle26/Pacalon are owned by [Capability Status](../capability-status.md).

### Opening Search, Tower Search, and Greeting Observations

- **Tower exterior Search (`#1612`):** `FieldSearchTests` and optional `TowerFieldSearchTests` (selecting `SF2_PRIVATE_TOWER_SEARCH_WORLD`) confirmed Map40 `(14,14)` empty Search and `(15,7)` -> `(15,6)` Mithril `F132` pickup/repeat/Give/rare Drop/Deals and unsupported Use, plus withheld callback tables. An authored headless Godot check confirmed shared menu Search and Confirm-shortcut empty feedback. **Unknown:** exact player snapshot, natural original reach, and original timing.
- **F609 Church and Shop entry greetings:** Exercised [engine_service_greetings_observation.gd](../../game/probes/engine_service_greetings_observation.gd) from a disposable copy of the Map3 `F609` slot in slot 2 across all 4 `en`/`zh-CN` × `adjustable`/`instant` combinations (`SF2_HOST_UI_CASE`, `SF2_HOST_UI_OUTPUT`) at priest `(32,13)` and weapon shop `(7,20)`. Verified localized text `110` (two `W2` spans) and `158` (`D3` neutral timeout vs. interrupt), portrait visibility, held-key release barriers into menus, healthy-party Raise / Buy stock return, replay on repeat talk, and unchanged gold (`360`) and party. Other town speeches, original hardware cadence, and human visual approval remain **Unknown**.
