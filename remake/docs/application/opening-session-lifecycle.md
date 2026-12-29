# Opening Session Lifecycle and Field Persistence

> - **How to launch or play:** [Quickstart Guide](../quickstart.md) · [Player Guide](../player-guide.md) · [Ordinary Host Startup](../verification/host.md#ordinary-host-startup) · [Debug Port](../verification/debug-port.md#development-default)
> - **Related owners:** [Capability Status](../capability-status.md) · [Battle Save and Continue](battle-save-and-continue.md) · [Host UI](../godot/host-ui.md) · [Dialogue Segment Skip](dialogue-skip-design.md) · [Local Private Inputs](../../../docs/operations/local-private-inputs.md#player-profiles-fixtures-and-runs)
> - **Historical single-slice observations, benchmarks, and legacy regional save logs:** [Opening Session Lifecycle Records](../evidence/opening-session-lifecycle-records.md)

This document owns the **current** remake session lifecycle from ordinary startup through Title, Witch entry, New Game, Save, In-game Load, Continue, and Quit, together with the **unified settled field snapshot** contract, local save storage policy, and opening-originated field Prepare, Search, and Church boundaries.

> **Maintenance convention:** Update the current rule or boundary section here when lifecycle or persistence semantics change. Keep per-slice measurements, regional observation logs, and superseded wrapper recipes in [Opening Session Lifecycle Records](../evidence/opening-session-lifecycle-records.md) or the PR handoff.

---

## Current Lifecycle and State Authority

[GameSession](../../src/Sf2.Remake.Application/Runtime/GameSession.cs) is the sole live gameplay state authority. Ordinary startup runs **4-scene pre-title opening -> Title -> Witch** in one host process, keeping disposable entry presentation isolated from durable saves and live gameplay sessions.

Explicit **startup route selectors**—`--authored-package`, `--private-battle-start`, `--private-exploration-start`, `--private-campaign-start`, `--load-save`, `--opening-act <1–4>`, and preview sources—bypass the ordinary 4-act -> Title -> Witch route on their own documented paths. By contrast, **output and observation configuration** (`--save-output`, `--input-settings`, and enabling the loopback debug port) does not select a startup route by itself: `GameRoot` still calls `BeginOpening()` when no direct target or seed is selected (for example, `debug_dev --entry` deliberately retains ordinary startup). See [Quickstart](../quickstart.md), [Debug Port](../verification/debug-port.md#development-default), and [Ordinary Host Startup](../verification/host.md#ordinary-host-startup).

| Stage / owner | Allowed actions | State & persistence boundary | Failure, Cancel, Return & Quit |
| --- | --- | --- | --- |
| **Pre-title 4-scene opening** ([OpeningSequenceHost.cs](../../game/src/Entry/OpeningSequenceHost.cs)) | Watch 4-act automatic sequence; hold Accelerate (`1.5×`–`3×`); Skip via mapped Equipment binding or pointer button | Disposable `OpeningOwner`; zero writes, zero RNG seeds/slots allocated, no campaign mutations; absent opening package falls straight to Title | Skip or natural finish clears owner/audio/palette, enforces held-input release, and hands off to Title; Quit exits cleanly |
| **Title & Witch entry** ([SessionEntryView.cs](../../game/src/Entry/SessionEntryView.cs)) | Title Confirm/Equipment/pointer -> Witch greeting (`216`) -> Witch menu (`New Game`, `Continue`, `Settings`, `Quit`); Witch greeting Skip jumps to Witch menu; Back returns to Title | Background read prepares immutable content definitions off-thread without caching slots or sessions; no gameplay session mounted until explicit confirmation | Cancel/Back returns cleanly without rerunning pre-title opening; Settings edits preferences independently; Quit exits directly when no session is live |
| **New Game setup** ([NewGameSetupHost.cs](../../game/src/Entry/NewGameSetupHost.cs)) | Choose numbered slot -> enter protagonist name (keyboard `LineEdit`, up to 7 ASCII chars) -> choose Difficulty -> confirm start / overwrite | Detached candidate admission & audio preparation precede atomic initial `new-game` write; mounts Map3 once only after confirmed readback | Back retains name and difficulty drafts; pre-publication Cancel or rejected operations leave existing slot files untouched and preserve any paused live session; midway publication cannot cancel, close-after-publication discards the unmounted candidate without rolling back the written slot, and `save-publication-uncertain` cannot promise unchanged bytes and blocks blind retry |
| **Live gameplay & System Menu** ([GameRoot.cs](../../game/src/GameRoot.cs)) | Explore/battle/prepare/Search/services; System Menu -> `Save`, `Load`, `Settings`, [Difficulty](enemy-difficulty.md#one-picker-in-both-places), `New Game`, `Quit`; Church -> `Record` | Single live `GameSession`; Save/Record capture a revision-bound detached snapshot ([field snapshot](#reader-and-writer-cutover) or a [battle snapshot](battle-save-and-continue.md#shared-snapshot-boundary)); in-game Load requires the same settled boundary | Admitted in-game scripted dialogue segments—including field story roots and field-presented battle outcome/return reading (where the return policy still publishes once and clears skip at handoff/stop boundaries)—support Cancel segment skip ([Dialogue Segment Skip](dialogue-skip-design.md#current-coverage)) without altering separate pre-title/Witch skip, explicit choices/services/receipts, or stop/release boundaries; dirty Load/Quit require explicit confirmation; rejected Save/Load/Attach preserves the live session and pre-publication slot bytes (while `save-publication-uncertain` cannot promise unchanged bytes and requires inspection) |

<a id="reachable-branch-disposition"></a>

### Opening Lifecycle Scope vs. Campaign Frontier

This document governs **session entry, save/load/continue mechanics, and opening-originated field Prepare/Search/Church contracts**, not the overall playable campaign frontier. On accepted `main`, private local campaign play runs from New Game through **Battle26, first drought-state Pacalon, and `Map71` departure**, including admitted campaign shops, Caravan services, and Church promotions; see [Capability Status](../capability-status.md) and [Pre-voyage Campaign](pre-voyage-campaign.md) for current frontier status and [Opening Branch Inventory](../content/opening-branch-inventory.md) for the opening map branch inventory.

> **Historical note:** Early Phase-1 opening slices (`#1418`–`#1425`) treated Map3–Battle01 as the initial vertical milestone with no admitted opening shop. Those early sample boundaries are preserved in [Opening Session Lifecycle Records](../evidence/opening-session-lifecycle-records.md#early-phase-1-slices-and-restart-criteria) and do not restrict the current campaign frontier.

---

## Pre-Title Opening, Title, and Witch Entry

<a id="proposed-opening-sequence-2247"></a>

### Ordinary Opening Sequence (#2247, #2252)

- **Disposable boot owner:** When `SF2_PRIVATE_OPENING_CONTENT` is selected (canonical role `opening` in [selection.json](../content/metadata/selection.json)), `GameRoot.BeginOpening` creates one disposable `OpeningOwner`, prepares the bounded 4-script package (`IntroCutscene1`–`IntroCutscene4` on Map42/Map65) off-thread via `OpeningSequenceReader`, and binds Godot nodes on the host thread. When the selection is absent or malformed, startup falls back directly to Title without blocking play.
- **Scripted runtime & palette contract:** Reuses `StoryProgram`/`ProgramRunner` scene transfers without campaign setup, events, save access, or persistent-party mutations. Timed lines (`{D2}`) wait 119 normal logical services independently of mouth control or instant-reveal text mode and cannot be shortened by Confirm. `ScenePaletteRunner` owns transient `FadeScenePalette` (bank masks 1 and 15) and `PulseScenePalette` (10-service terrain bank 0 swap/restore; attenuated under Reduced Flash). Map65 carries indexed Original terrain plus optional HD `scenePalette.hdBanks` (exact 16-word bank equality, falling back to indexed Original when optional banks are absent).
- **Storm-map and actor-fade projection.** Admitted scene-palette maps use the live logical planes for detached and entity-following cameras. Intro1 → Intro2 and Intro3 → Intro4 restore black node modulation before the incoming fade. The selected `hd-staged-v1` opening reloads the blank layout at Map65 (7,2) after the black tick and before `FadeIn`. This frames the actors through their dialogue and the later terrain load under black. Intro3 has its own reset area and reloads after its fade before Slade enters the clip. [Camera verification](../evidence/opening-camera-cache-removal.md)
- **Opening rollback.** Current source builds pair the renderer with `hd-staged-v1`. Use code at `cbe920af` with its staged selection to restore the prior renderer. To restore the historical source-order opening, use that same renderer with a regenerated `hd-v1` selection and media table. Installed deliveries and older checkouts keep their matched versions. [Version pairing and rollback](camera-composition-review.md#opening-rollback-and-cache-comparison)
- **Accelerate and Skip:** Holding mapped Accelerate scales scene ticks and automatic reveal by the applied `1.5×`–`3×` preference and returns to `1×` on release or focus loss. Mapped Equipment (or the pointer Skip button) discards the whole `OpeningOwner`, audio, and waits immediately and hands off to Title after clearing held inputs. Both natural completion and Skip have zero persistence side effects.
- **Related owners:** [Four-scene startup package](../content/presentation-assets.md#four-scene-startup-package-2252) · [HD opening banks](../content/hd-rollout.md#opening-terrain-and-palette-banks-2324) · [Pre-title presentation](../godot/presentation.md#pre-title-story-presentation-2247) · [Original boot story](../../../docs/research/presentation/special-screens.md#boot-story-sequence) · [Historical `#2250`/`#2324`/`#2346` records](../evidence/opening-session-lifecycle-records.md#bounded-scene-implementation-2250).

### Title and Witch Presentation

Title presents its finite score and waits for a fresh **mapped Confirm or Equipment** input (using the current/displayed binding—current default migration reserves `Start` for `Menu`, though legacy or explicitly remapped configurations may differ) or the **pointer button** (`SessionEntryView.Handle`) to enter the Witch greeting (`216`). From the greeting, Confirm advances/reveals pages, mapped Equipment skips directly to the Witch action menu (`New Game`, `Continue`, `Settings`, `Quit`), and Back returns to Title (`#1447`). Menus, idle Title, Settings, window recovery, and in-process return never rerun the pre-title opening; only a fresh ordinary launch plays it again, and no original idle-reset attract cycle is included.

### Witch Continue Dialogue and Default Selection

On entering the Witch action menu (`#2255`), the host checks asynchronously (`LocalSaveStore.HasContinuablePrimary`) whether at least one valid, compatible primary save exists for the selected content:

- **Default focus:** `Continue` when at least one continuable primary slot exists; `New Game` when no continuable primary exists (empty, incompatible, or only corrupt/backup-only slots).
- **Dialogue sequence:** Selecting `Continue` displays Witch prompt **`225`** -> opens the numbered manual save history (`continue-slots`) -> selecting a valid slot prepares and validates the detached restore candidate -> displays recognition **`226`** substituting the admitted protagonist (member `0`) display name -> farewell **`224`** -> mounts the prepared session.
- **Guard:** Cancelled selection, empty slots, incompatible versions, corrupt primaries awaiting backup confirmation, or changed-file rejections never play `226`/`224` and never mount a session.

### Startup Content Preparation (#2283)

[EntryPreparationHost.cs](../../game/src/Entry/EntryPreparationHost.cs) and [EntryContentPreparation.cs](../../game/src/Entry/EntryContentPreparation.cs) overlap immutable content admission with opening/Title/Witch presentation:

- **Background read, main-thread mount:** `StartEntryPreparation()` dispatches `OpeningRestoreReader` off the Godot thread (`Task.Run`) for the 8 selected private definition inputs without touching Godot nodes or mounting any session. All Godot views, audio binding, and session publication occur on the Godot host thread after user confirmation.
- **Validation and reuse:** `EntryContentPreparation` caches only an accepted immutable `ScenarioReadResult` keyed by exact path list and file stamps (`Length` and UTC `LastWriteTime` across all selected inputs and the world directory tree). Mid-read or post-selection file changes reject with `save-content-changed`; transient admission failures (e.g. locked files) are never cached and remain retryable. New Game serializes its own independent admission through `Exclusive<T>`.
- **On-select slot verification:** Entry preparation never caches slot records or pre-mounts sessions. Selecting a Continue slot re-reads the slot from disk and verifies `read.Matches(seen)` (rejecting external drift with `save-record-changed`) before restoring. Measurements and probe logs live in [Startup content preparation records](../evidence/opening-session-lifecycle-records.md#startup-content-preparation-measurements-2283).

### Entry Confirmation Responsiveness

[EntryLoadingHost.cs](../../game/src/Entry/EntryLoadingHost.cs) and [NewGameSetupHost.cs](../../game/src/Entry/NewGameSetupHost.cs) govern asynchronous entry work (`#1605`) together with the held-input release barrier:

- **Single in-flight operation & held-input barrier:** Only one detached entry operation (`_entryLoading`) runs at a time; repeated confirmations are ignored. Loading feedback renders before detached read/restore/publication begins, while display binding, nodes, audio, and session mounting stay on the Godot thread. Across Opening -> Title -> Witch -> Slot -> Name -> Difficulty -> Confirm transitions, the host disarms held inputs (`DisarmInput` / `Latch`) and requires an observed neutral release before accepting the next page's Confirm, Cancel, or pointer click.
- **Read cancellation vs. atomic publication:** During detached content/slot reads, `LoadEntry` allows Cancel—acknowledging the return request immediately and invoking the back action only after the in-flight read finishes. Atomic disk `publishing` and backup recovery disable midway Cancel so writes cannot be cut in half.
- **Window close after publication (`FinishEntryQuit`):** A window-close request waits for the in-flight operation to finish, records any `publicationObserved` result (`save-publication-uncertain`) on the host thread, discards the prepared candidate—even if a replacement save was **already written to disk** (this does **not** roll back the written slot)—releases entry/slot/name views, and delegates to the original session's `RequestQuit` policy (preserving its session ID, revision, and unsaved-progress confirmation; cancelling quit returns to that original playable session).
- **Lifetime, window-recovery cover, and audio:** Success and exception paths share the same host/tree, panel, and session lifetime guard (`Current()`), so an exited or replaced owner receives no late UI result or input rearming. An active window-recovery or window-quit cover holds the pending result until closed rather than mounting behind the modal. Settings and window recovery pause entry audio; slot/name/loading panels keep entry music running with entry gestures disabled. See [Entry confirmation observation](../godot/presentation.md#entry-confirmation-observation).

---

## New Game Construction

<a id="implemented-new-game-boundary"></a>

### Slot, Name, and Initial-Save Design (#1443)

Ordinary New Game follows **Witch New Game -> numbered slot -> protagonist name -> Difficulty -> explicit final confirmation -> atomic initial save -> Map3 start**:

- **Difficulty and naming (`#1446`):** Raw difficulty stays at zero. The [journey choice](enemy-difficulty.md#when-a-choice-takes-effect) in `NewGameOptions` defaults to USA Normal. Both entry routes offer Normal, Hard, Ouch and Super. Only these four values can enter through New Game or Apply. Continue preserves older choices. Protagonist naming uses a physical-keyboard-only `LineEdit` validated by shared `NewGameName` (up to **7** displayed characters from the font-supported ASCII set matching pinned static `NameAlly` / `AlphabetStart`, preserving spaces, empty = default name, rejecting overlength/unsupported characters inline without truncation). Enter confirms, Escape returns to slots with the draft retained, and gamepad events are consumed with release edges tracked (no controller alphabet grid). `StoryState` stores validated actor-keyed name overrides resolved uniformly across dialogue tokens, field text, Party Status, battle UI, and save-slot labels.
- **Detached admission and initialization:** Before any write or old-session replacement, the host selects two full-`uint` RNG seeds once for the candidate (retained across a safe write retry), admits the full scenario and required audio metadata, and builds the initial Map3 state:
  - Bowie joined/active; Sarah, Chester, and later allies join via normal programs; zero EXP/kills/defeats/gold/status, empty Deals and battle once-flags; source initial item bytes zero-extended into 4 runtime word slots with the equipped bit preserved.
  - Fresh counters (`StepCounter = 0`, battle request false), `EgressMap = Map3` (Witch `GAMESTART_MAP` override; see [special screens](../../../docs/research/presentation/special-screens.md) and [Map3 start](../../../docs/research/chapters/grans-opening/map3-admitted-start.md)), message speed `2` / mouth `0` / view `0`, admitted Map3 `basePalette`, and fade period `3`.
- **Initial save (`new-game` bootstrap) and publication:** Final confirmation names the hero, difficulty and target slot and explains backup replacement when occupied. It captures the pre-on-load `new-game` v13 record (preserving initialized party growth and seeds before Map3 on-load runs), publishes atomically via `LocalSaveStore`, and mounts Map3 once only after confirmed readback. On Continue, a `new-game` record rebuilds those exact initialized values without rerolling growth and then runs ordinary Map3 on-load.
- **Cancellation and failure:** Back returns from final confirmation to the chosen difficulty, then to the name draft. Edits invalidate prepared content and audio but retain the attempt’s seeds. Cancellation, invalid names, missing palette/content/audio, or pre-publication failures leave any paused session and existing slot files untouched. A safe write failure allows Retry/Back/Cancel; `save-publication-uncertain` keeps the old session paused, prohibits blind retry, and directs Continue inspection. See [preparation/admission](../content/profiles-and-trust.md#opening-new-game-admission).

---

## State Authority, Unified Field Snapshots, and Save/Load

[ExplorationState / StoryState](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationState.cs) and [BattleStartInput](../../src/Sf2.Remake.Domain/Battles/State/BattleStartInput.cs) own carried gameplay state. A save DTO is a detached value exported by Application from one admitted revision—never `SessionSnapshot` serialization and never a second mutable session.

| State family | Authority and persistence treatment |
| --- | --- |
| **Allies & progression** | Persist every supported retained ally's ID, class, HP/MP, EXP, kills/defeats, status, init/absence, attained level/base growth/maxima, and learned spells; never regenerate attained growth on Continue. |
| **Equipment & inventory** | Persist all 4 complete item words and spellbook consistency; recompute derived stats from admitted rules and validate against class/equipment limits. |
| **Flags, membership & followers** | Persist `Story.Flags`, counted `Story.PartyLists`, validated `ActiveAllies`, and the settled visit's physical slots, aliases, follower links, and follow phase. |
| **Gold, Deals & receipts** | Persist gold, inventory, and `ItemCustody` (once-flags, Deals, depot). Field Search commits its source flag atomically with the grant/chest block; the field snapshot retains settled `Story.ItemReceipt` and `DialogueItem` text registers. |
| **Map, pose, layout & roof** | Content owns base maps/definitions. The snapshot binds the exact loaded map/setup body, physical player pose/layer, sparse actor slots/aliases/retired records, working-layout diffs, active roof ordinal + saved-under words, and raft berth vs. local raft record. |
| **RNG, counters & Egress** | Persist both live RNG seeds, signed `StepCounter`, logical simulation tick, `Story.EgressMap`, `F399`, and the journey's best trial time when present. A pending battle request blocks capture. |
| **Story execution** | Cursor, callers, waits, event caller, warps, battle entry/outcome, and skip must be absent at save; no interpreter tokens or continuations are serialized. |
| **Logical display & audio** | Closed windows, settled view/camera area, base/restored palette and color remap, text cursor/settings, and music cue/history with fresh generation on Continue (`restore-music-phase` rejects advanced pending finite phases because logical step does not define a native PCM offset). |
| **Host & presentation** | Fresh session ID/revision/observation sequence, input release barrier, camera smoothing, Godot nodes/textures/PCM handles, and preferences are never persisted in saves. |

### Unified Settled Field Snapshots

Ordinary field Save and Church Record use the **unified settled field snapshot** (`#2045` / `#2049`), replacing regional whitelist recipes for all new field writes. [Battle Save and Continue](battle-save-and-continue.md#shared-snapshot-boundary) uses the same envelope, local store and recovery policy. Battle saves require settled player Movement at the acting unit’s starting tile.

<a id="implemented-physical-visit-boundary"></a><a id="confirmed-capture-restore-and-attachment-path"></a>

#### Implemented Settled Field Candidate

1. **Settle and query (`GameRoot.RequestFieldEntry` -> `GameSession.QueryFieldSnapshot`):** Allows up to 120 ordinary services for unfinished player movement/sprite readiness, freezes dispatch, observes current field music (`ObserveFieldMusic`), and validates a detached candidate against the current session ID and revision without advancing clocks or RNG.
2. **Capture and publish (`SettledFieldSnapshot` -> `OpeningPersistenceHost.ConfirmSave` -> `LocalSaveStore`):** Rechecks session ID and revision. Ordinary Save calls `CaptureFieldSnapshot`; Church Record calls `RecordChurchSnapshot`, which publishes the admitted refuge `EgressMap` and `F399` to live state **only after** `LocalSaveStore` confirms slot write and readback.
3. **Restore (`SaveRecordRestore` -> `SettledFieldSnapshot.Build`):** Binds each [supported field version](#reader-and-writer-cutover) directly against admitted content definitions without re-running map init, population allocation, flag writes, chest/step copies, roof activation, or rewards, then compares reconstructed values against the saved snapshot.
4. **Detached mount (`GameRoot.MountSession`):** Prepares field audio and a disabled, hidden exploration view (resolving camera, initial map planes, and visible sprites) before adopting the new session and releasing the previous one; missing required resources reject before adoption and leave the previous session usable.

**Physical visit and ambient action bindings ([FieldVisitSnapshot.cs](../../src/Sf2.Remake.Application/Runtime/Persistence/FieldVisitSnapshot.cs), [SettledFieldSnapshot.cs](../../src/Sf2.Remake.Application/Runtime/Persistence/SettledFieldSnapshot.cs), [FieldVisitBindings.cs](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldVisitBindings.cs)):**

- Records exact loaded map and setup body (supporting retained-population scrolls, `CURRENT` stairs, and visits whose current flags differ from fresh entry—e.g. post-rally Galam `F663` or retired castle procession slots).
- Stores sparse working-layout diffs plus active roof record ordinal and saved-under words (so walking off a roof after Continue exposes the true underlying tiles).
- Keeps local raft records distinct from the durable raft berth.
- Admits continuing ambient actor programs by exact producer origin: closed random-walk cycles, closed relative patrol cycles, stationary facing cycles (once sprite readiness is released), engine-owned Caravan walking followers, and configuration-only prefixes. Cursor, timer, destination, velocity, travel, and RNG seeds continue together; unbound serviced work or pending sprite readiness refuses capture.

### Eligibility and Return Semantics

- **Settled field input:** Requires `CanWaitAtInput` in walking mode (including berth-bearing walking visits) with no fault, story caller/wait, choice, naming editor, Search receipt, Church/Shop/Caravan transaction, pending warp, fade/quake, battle entry/outcome, or unbound actor motion. An active roof with complete backing is settled; raft/Caravan riding and the Battle02 enclosed recovery cell remain outside walking-save admission (Battle02 keeps its existing Egress recovery).
- **Transactions:** Opening a menu never advances or abandons an in-flight service, purchase, recruitment, or grant. Eligibility is classified by live transaction/caller ownership, never by old receipt registers or arbitrary slot counts.
- **Continue position vs. Egress refuge:** Continue restores the saved physical player pose. `Story.EgressMap` and `F399` remain independent registers validated against admitted refuges (including non-Church refuges like Map43 and legacy Map0 defeat fallback). Ordinary Save preserves incoming `EgressMap`/`F399`; Church Record updates them only through a real Church caller and only after confirmed slot readback.
- **Transfers and outcomes:** Continue runs neither fresh map entry nor battle outcome (except the explicit `new-game` pre-on-load bootstrap). Subsequent stairs/exits use normal `CURRENT` or fresh-warp transfer rules.

### Eligibility and Restoration Recipes

Field Save and Church Record use the [settled physical visit](#unified-settled-field-snapshots).
New Game uses the fixed [Map3 bootstrap](../../src/Sf2.Remake.Application/Runtime/Persistence/OpeningRestore.cs)
before on-load to preserve the initialized party, both RNG words, name, enemy targeting and registers.
Continuing that bootstrap runs ordinary Map3 on-load once for the new session.

### Reader and Writer Cutover

| Producer | Ordinary write without smith orders or trial data |
| --- | --- |
| New Game | v1 (legacy Normal), v10 (Focused) or v13 (four presets) with recipe `new-game`, the pre-on-load bootstrap including names and an empty depot |
| Field Save and Church Record | v8 (legacy Normal), v11 (Focused) or v14 (four presets) settled field visit with physical cast, layout, registers and ordered Depot stacks |
| Battle Save | v9 (both legacy Normal), v12 (legacy pair including Focused) or v15 (next choice 2–5) with ordered Depot stacks, class binding, timed counters where applicable and live layout words when reconstruction would differ. |

[Writers](../../src/Sf2.Remake.Content/Persistence/SaveRecord.cs) select versions by trial data first, then smith orders, then targeting.
A [Fairy Woods](fairy-woods.md#timing-and-records) best selects field v18 or battle v19.
An active trial clock also selects v19. Both versions can carry paid smith orders.
Without trial data, outstanding [Mithril orders](dwarven-village-smithing.md) select field v16 or battle v17.

[Enemy targeting](enemy-difficulty.md#continue-and-rollback) belongs to journey progress.
Older records without the choice restore legacy Normal (0). Settled fields must also pass zero difficulty,
manual allies and automatic enemies before mounting.

Continue also admits v6 field and v2/4/5/7 battle records. [Depot admission](caravan-services-design.md#depot-custody-and-save-compatibility)
checks the original ID list before grouping. Reading leaves the source bytes intact.
A later Save uses the current version.

The checksummed envelope and numbered store are shared. Regional v1 and all v3 records are
unsupported. Retired v1 bootstrap operands are rejected before reconstruction. An otherwise
matching older roster revision returns `save-version`. The loader requires the installed roster
and never initializes missing members. Unsupported primary or backup records block ordinary
replacement. Backup recovery cannot replace an unsupported primary.
The prior recipes and logs remain in the [historical savepoint record](../evidence/opening-session-lifecycle-records.md#implemented-legacy-savepoint-boundary).

For development, declare a pre-session predecessor using the [campaign flags and chapter tables](../content/campaign-flags.md)
and enter the route through ordinary inputs. For Save/Continue verification, publish through
the normal menu and cold Continue the fresh record. See the
[controlled start procedure](../verification/debug-port.md#preparing-a-progression-start).

### Secondary-Layer Field Saves

Current field saves capture the physical player's layer (`0` primary, `2` secondary) and validate landing against the saved working layout. Historical `#1862` secondary-layer observations live in [Opening Session Lifecycle Records](../evidence/opening-session-lifecycle-records.md#secondary-layer-field-save-observations-1862).

### In-Game Load (#2286)

System Menu -> **Load** (from settled field or settled battle Movement) uses the exact same settled boundary as Save (`ShowInGameLoad` -> `SaveOffer`):

- Opening a menu during an active script, service, or battle action never grants permission to discard in-flight work.
- If unsaved progress exists since the last Save or Continue (`_savedSession != SessionId || _savedRevision != Revision`), the host presents an explicit `confirm-load` warning before opening the Continue history; clean state opens the Continue history directly.
- Cancelling or failing load leaves the live session untouched; successful mount replaces the old session synchronously and updates `_savedSession`/`_savedRevision`. See [In-game Load UI observation](../godot/host-ui.md#in-game-load-observation-2286).

### Format, Compatibility, and Local Storage

- **Envelope and bounds ([OpeningSaveJson.cs](../../src/Sf2.Remake.Content/Persistence/OpeningSaveJson.cs)):** Exact UTF-8 JSON payload wrapped with a SHA-256 integrity digest (detecting accidental data corruption, not authentication). Strict parsing: **1 MiB** max file size, **depth 32**, no duplicate or unknown keys, no invalid ranges or dangling IDs.
- **Compatibility identity:** Requires matching format version, package/profile identity, gameplay revision, rule/recipe revision, and pinned provenance; pure art/UI/audio changes may preserve compatibility when logical cues remain valid. For a prior roster revision with otherwise matching identity, Continue reports an unsupported version. See the [historical upgrade evidence](battle-save-and-continue.md#continuing-across-historical-opening-rosters).
- **Local storage and profiles ([LocalSaveStore.cs](../../game/src/Persistence/LocalSaveStore.cs)):** Uses an explicitly configured absolute `SF2_SAVE_ROOT` outside Git checkouts with an explicit `SF2_SAVE_NAMESPACE` profile (never inferred from cwd or inside worktrees; see [Local Private Inputs](../../../docs/operations/local-private-inputs.md#player-profiles-fixtures-and-runs) and [select_save_profile.ps1](../../tools/select_save_profile.ps1)) and canonical 4-role media selection ([selection.json](../content/metadata/selection.json)). Modern manual save history uses paginated numbered slots (`slotN.json` / `slotN.bak`, no retail 2-slot limit; see [Manual save history and developer files](battle-save-and-continue.md#manual-save-history-and-developer-files)).
- **Atomic publication and backup recovery:** Single-writer lock (`slotN.lock`), sibling temporary write -> flush -> close -> readback validation -> same-volume atomic rename/replace rotating the last valid primary to `slotN.bak` (never truncate primary first; never fall back to cross-volume copy). On Continue, incomplete temp files are ignored; a corrupt or missing primary with a compatible valid backup offers **explicit** backup recovery (`recover-backup`) with timestamp—never silent rollback, and never promoting a backup over an incompatible-version primary. `save-publication-uncertain` forces inspection before retry or Quit.
- **Save and Quit presentation:** Field Save, Church Record, overwrite/result/error, backup recovery, and Quit share `SaveSlotView` (protagonist name, typed level, local timestamp, Cancel-first choices, readable error text with secondary diagnostic code, no autosave; see [Host UI](../godot/host-ui.md) and [Gameplay Save/Quit agreement](../godot/presentation.md#gameplay-save-and-quit-windows-1450)).

### Snapshot cost and decision (#2284)

**Keep the current format and restore checks.** The largest sample used under 5% of the
1 MiB limit. Warm encoding medians ranged from 0.49 to 1.66 ms, a small part of a
32–36 ms replacement. Revisit if slots approach the cap or profiling implicates the codec.

**Confirmed at `b1f98753d0684426c2e3d12748a019dde8025610`.** Use a fresh Windows
[controlled run](../development-and-verification.md#locked-net-workflow) per copied
[showcase start](../evidence/mid-late-showcase-e2e.md#current-filming-starts), Release
.NET 10.0.16, two logical processors reported, 2 GiB Job, reviewed epilogue and no Mods.
Village and post-crash Nazca carry 30 initialized allies each (11 and 10 active).
Physical actor counts differed (4 vs 32) while both ally arrays took 7,716 bytes.
For Fairy Woods take Yes, reach first Movement, submit the Map24 area 0 battle cue
with controlled empty history, advance the trial clock 60 steps and publish. Copy just
that primary into a fresh run. Battle44 has 45 actors and 64 queue entries.

| Slot | Payload / file bytes | Read first / warm | Decode | Restore | Capture | Encode | Read pair | Replace pair |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Map68 village approach v8 | 12,816 / 17,178 | 117.71 / 2.07 | 0.35 | 1.32 | 1.45 | 0.49 | 3.75 | 32.39 |
| Map37 Nazca v8 | 27,830 / 37,198 | 119.62 / 2.42 | 0.64 | 1.32 | 1.47 | 0.85 | 4.35 | 34.80 |
| Battle44 v19 | 37,024 / 49,458 | 135.83 / 2.50 | 1.27 | 0.75 | 1.03 | 1.66 | 4.49 | 35.76 |

Measure each call in ms with `Stopwatch`. Take the first primary read once per process
and report warm medians of 11 for other timings. Columns overlap.
`LocalSaveStore.Read` includes file access, `OpeningSaveJson.ReadRecord`
and validation by [full restore](../../game/src/Entry/OpeningPersistenceHost.cs)
(`SaveRecordRestore.Restore`, `RuleCompositions.ForGame`). Capture includes reconstruction.
`WriteRecord` includes self-decode. After one overwrite, read both files and time
`Write` with the seen pair supplied, including locked revalidation, flush, rotation and readbacks.

Separately, [entry preparation](../../game/src/Entry/EntryContentPreparation.cs) with
`OpeningRestoreReader` took 3.73–4.57 s first and 86–87 ms on warm hits. Process peak
working set reached 1,322–1,323 MiB during admission and stayed at that peak through
slot work. Fresh codec-only processes peaked at 38–41 MiB including runtime and JIT
(`ReadSeed` then `WriteRecord`, about 25 MiB before). Warm single reads allocated
0.58–1.11 MiB on the calling thread. OS caches were uncontrolled. These managed
samples exclude native UI/audio, full-layout battle exceptions and worst-case inventories.

**Minimum state.** Preserve the visit above and [battle state](battle-save-and-continue.md#state-ownership-and-reconstruction-proof)
including both seeds, queue, cursor, status timers, AI memory, physical aliases and reward flags.
Rebind immutable definitions by compatible identity. Rebuild selection at the queued actor's
origin and omit battle layout words only on exact reconstruction.
For theoretical savings compare `90 + 4 × ceil(payload bytes / 3)` before and after each
omission with a fixed header. These envelopes added 90 bytes around Base64.

- [Active ally IDs](../../src/Sf2.Remake.Application/Runtime/Persistence/FieldPartySnapshot.cs)
  can be rebuilt from flags and roster mapping. Omitting `activeAllies` saves 156 / 152 bytes
  but removes a cross-check. Counted field `PartyLists` can lag flags and must survive.
- [Battle progress](../../src/Sf2.Remake.Domain/Battles/State/BattleContinuationRestore.cs)
  repeated 30 actor loadouts. Keeping only `present` in each matching `progress.value.sourceLoadout`
  and rebuilding from actor `loadout` would save 2,340 bytes. Preserve absence and reject mismatches.

Removing Base64 alone would save 4,272–12,344 bytes here. Any redesign needs version dispatch,
compatible readers and rollback protection. Compression also needs bounded expansion.

**Checks.** Recapture with the original header reproduced all bytes. After replacement,
the backup retained the prior sequence. Original and restored sessions matched before
and after walking West to (54,27) or (8,12) and waiting for camera scroll to settle.
Battle Confirm reached ActionChoice for the same actor and Cancel restored equal captures.
Future changes must also check cold Witch Continue and New Game, seeds, status and once-only effects,
composition rejection, unsupported versions, atomic failure and explicit backup recovery.

### Numbered slot location and activity

Gameplay Save lists Create first on each page of numbered history. Existing rows stay in slot-number
order. Confirmation Cancel and protected-write Back restore the selected slot by number. The
dedicated New Game destination picker keeps its existing order. Continue exposes the numbered
history and its paging controls.

Each available record shows the protagonist's saved name and level, local time, and a separate
activity and location line. The v1/v10/v13 New Game recipe uses its saved initial town pose and shows
Exploring. A settled field record uses its physical landing, including the actual map after a story
substitution such as Granseal after the earthquake. A battle record uses the admitted encounter
and shows In battle. Egress, camera position, script cursor, and the next objective do not supply
the saved location. The history label reads the record already admitted by the store.

The adapter's [SaveLocationNames](../../game/src/Localization/SaveLocationNames.cs) reuses campaign
display names and the map's fixed entrance rows. It uses these conservative rules for shared maps.

| Saved place | Display rule |
| --- | --- |
| Granseal and New Granseal town maps | Town name for the town visit. Granseal's earthquake map uses the ruins name. Castle visits retain their castle name. |
| Grans countryside and the New Granseal overworld | A tile within four orthogonal steps of the respective town entrance reads Outside Granseal or Outside New Granseal. The same rule recognizes the Hawel approach and Galam drawbridge in Grans. The eastern part of the New Granseal overworld at X45 or higher reads East of New Granseal. These are display bounds for the routes in the accepted package. The remainder reads Grans countryside or Western Parmecia. |
| Field approaches in southern Parmecia, eastern Parmecia and southwest Parmecia | The same entrance rule can name the immediate approaches to Ribble, Hassan, East Shrine and Elven Village. The rest uses the wider region. |
| Shared caves and shrines | Position separates the Dark Caves and North Cave, the Ancient Hall and Ribble's tree chamber, and the southern shrine and Devil's Head. The recorded map and packed area's coordinates govern the name. |
| Map75 | The [Nazca and crash approaches](../../src/Sf2.Remake.Content/Scenarios/PrivateNazcaGuidance.cs) are separate. X42–63, Y14–28 reads Nazca. X0–18, Y13–33 reads Western road. Other coordinates stay unknown. |
| Cabin, tunnel and tower | Both Map37 visits read Nazca Ship. Ordinary Map63 visits read [Magic Tunnel](magic-tunnel-access.md), including the area shared with Battle00. That battle cannot be saved. Map59 field control and both regular battles there read Ancient Tower. Scene-only travel supplies no landing. |
| Battlefields on shared maps | The encounter identifies the battlefield. For instance, the Yeel road, Hawel approach and Granseal road battles share one field map. |
| Location without an admitted name | The row shows Location unknown in the selected language. Incompatible, unsupported and damaged records keep their own status rows. |

The [Grans optional locations](pre-voyage-optional-locations.md#selected-locations-and-interactions),
[New Granseal departure](../../../docs/research/chapters/eastern-parmecia/new-granseal-departure-through-battle09.md#town-departure-and-map73-entry),
[cave areas](battle25-north-cave.md), [Ribble chamber](ribble-sword-rohde.md), and
[battle location index](../../../docs/design/synthesis/analyses/battle-design-index.md)
own the corresponding location evidence. The [host observation](../godot/host-ui.md#numbered-save-location-observation-2477)
exercises the record display and ordinary inputs. The [late location checks](../verification/host.md#late-save-locations-3028)
cover both languages. On the southern road and beyond the labyrinth, names describe the
surroundings without revealing the shrine's identity, a future opponent or a reward.

---

## Field Preparation, Search, Church, and Host Preferences

### Implemented Field Preparation

`FieldInventory` reads joined, initialized carried members (including reserve and defeated allies; no battle position/status filter). `FieldEquip`, `FieldGive`, `FieldDrop`, `FieldUseItem`, and `FieldCast` execute as single revision-checked `GameSession` commands; queries, previews, and Cancel do not mutate state or RNG:

- **Equip / Give / Drop:** Equip shares class masks, duplicate-slot identity, Unarmed sentinel `4`, and derived ATT rules with battle. Give clears equipped on moved words, compacts removals, and supports explicit full-pack exchange. Drop rejects unsellable items and records rare drops as saturating Deals entries in `ItemCustody`.
- **Field Use & Magic ([FieldRecovery.cs](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldRecovery.cs)):**
  - *Ordinary recovery & status cure:* Medical Herb (`0`), Healing Seed (`1`), and field `HEAL` follow original NoEffect ("But nothing happened" with zero cost and zero RNG). Antidote (`3`) clears poison and Fairy Powder (`5`) clears poison and paralysis (both consume on confirm; see [Fairy Powder](pacalon-first-visit.md#fairy-powder-use)). `DETOX 1` clears poison (higher DETOX ranks expand to paralysis and curse under [DETOX ranks](../domain/detox-ranks-design.md)) and deducts MP clamped at zero even on ineffective casts. These ordinary recovery/cure callers (and field `Egress`) do not revive dead allies, award battle EXP, or draw gameplay RNG.
  - *Permanent growth items:* Committed `FieldUseItem` also dispatches admitted permanent-growth items (`FieldRecovery.Prepare` -> `FieldGrowthItems.Apply`), which **advances `MainSeed`** for applicable stat gains or level-ups and commits the updated seed; queries, previews, and Cancel remain side-effect-free. See [Permanent Growth Items](../domain/permanent-growth-items-design.md) and [Campaign Items](../content/campaign-items.md).
- **Related owners:** [Field & Shop UI](../godot/field-and-shop.md) · [Gameplay rules](../domain/gameplay-rules.md) · [Permanent Growth Items](../domain/permanent-growth-items-design.md) · [Field menu research](../../../docs/research/presentation/field-menu-control.md) · [Field item effects](../../../docs/research/world/field-item-effects.md) · [Historical host prep records](../evidence/host-verification-records.md#title-witch-new-game-savecontinue-preparation-feedback--church-observations).

### Implemented Opening Search

`Search` inspects the faced working-layout cell in source precedence: chest/vase/barrel/bookshelf/searchable markers before ordered area descriptions, then MenuOnly descriptions and empty fallback (`Confirm` shortcut invokes explicit menu `Search()`; `Search(false)` may return Unhandled with no publication).

- Grants select leader then joined members in source order (including reserve/defeated), clearing equipped on received words.
- One atomic revision publishes the item grant, source item flag in `Story.Flags`, and opened chest block (no separate pickup ledger); full packs preserve inventory, flag, and chest block for retry.
- Opening Angel Wing admission allows acquisition, Give, Save, and carry; on non-overworld opening maps field Use keeps source NoEffect.
- **Related owners:** [Campaign Field Search](campaign-field-search.md#map-and-setup-inventory) · [Search verification](../verification/field-programs.md#opening-search-and-receipts) · [Field Search research](../../../docs/research/world/field-search-control.md).

#### Tower Exterior Search Admission

Pre-voyage Map40 admits Search with empty area-description/chest tables and `8-other-items.asm` **Mithril (`123`) at `(15,6)`, flag `F132`** (`RARE`, Give and rare Drop/Deals admitted; Use unsupported; smithing and callback tables withheld). Observation receipts live in [Opening Search and Greeting Records](../evidence/opening-session-lifecycle-records.md#opening-search-tower-search-and-greeting-observations).

### Implemented Opening Church

The private reader binds native Church callers to their greeting followed by `OpenChurch(ChurchDefinition)` and `ChurchWait` (preserving the live caller cursor and validating every answer against session/revision/token):

- **Raise:** Visits dead joined members in source order; cost `level × 10 + 200` (if promoted), exact funds affordable; sets HP to `min(maxHP, 200)` while preserving MP, status, items, custody, and RNG.
- **Cure & Curse ([FieldService.cs](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldService.cs)):** Scans Poison (`0x0002`, 10 gold), then Stun (`0x0001`, 20 gold), then **Curse** (including dead members); insufficient gold skips the rest of that status family. `CurseOffer` binds the quote to the first equipped cursed weapon or ring in inventory order that matches the private item definitions. `AnswerChurch` rechecks the offer, charges a quarter of each held cursed item's price (including unequipped copies), and unequips only cursed gear via `BattleEquipment.RemoveCurse` ([Equipment & Curses](../domain/equipment-use-repair-design.md#static-equipment-and-weapon-curses-2270)). Unsupported curse states where `CurseOffer` returns none keep their curse bits and surface `CurseUnavailable` (universal curse removal is not claimed). Promotions belong to [Church Promotion Design](church-promotion-design.md) and [Service Interactions](../../../docs/design/contracts/party/service-interactions.md); the early `#1424` opening slice's no-curse/no-promotion limit is archived in [Historical Records](../evidence/opening-session-lifecycle-records.md#early-phase-1-slices-and-restart-criteria).
- **Record:** Closes `ChurchWait` first, waits for program/event return to settled field input, then runs the shared Save UI and `RecordChurchSnapshot` (never capturing a live service wait).
- **Campaign shops:** Opening Map3 default setup had no admitted shop; ordinary campaign shops across Granseal F609, Galam F663, and later towns are owned by [Ordinary Campaign Shops](../content/profiles-and-trust.md#ordinary-campaign-shops) and [Field & Shop UI](../godot/field-and-shop.md).

#### Church and Shop Entry Greetings

Pinned SF2DISASM (`c834c652`, `ChurchMenu` / `ShopMenu`) opens the speaker portrait, displays text `110` (Church, two `W2` waits) or `158` (Shop, one final interruptible `D3` 120-VInt delay), closes text and portrait, and then enters the service loop. The private reader replaces native service instructions in place while preserving return addresses, shop stock selection, EN/`zh-CN` shared wait tokens, and the held-input release barrier into menus. F609 replay receipts live in [Opening Search and Greeting Records](../evidence/opening-session-lifecycle-records.md#opening-search-tower-search-and-greeting-observations).

### Host Preferences Boundary

The host Settings modal opens only outside entry dialogue or at settled exploration/battle input without another active modal ([Host UI](../godot/host-ui.md#scope-and-ownership)). Preferences are stored in an independent local file outside game save slots; changing or applying preferences never captures progress or mutates gameplay RNG/story text settings. Explicit launch overrides apply read-only.

---

## Open Boundaries and Retained Unknowns

- **Out of scope / unsupported:** Autosave, cloud sync, original SRAM import, mid-cutscene/mid-action suspension, saving while riding the raft or Caravan, and native PCM-offset resume for advanced pending finite music phases (`restore-music-phase`).
- **Retained Unknowns:** Original hardware timing, standing cadence, natural opening/optional-route reach, original durable SRAM chronology, and human visual/listening approval remain **Unknown**.
- **Closed issues not claimed as fixes:** Intermittent native ObjectDB shutdown warnings ([`#1716`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716), closed by user choice) remain **Unknown**—not a confirmed fixed root cause. Human play preparation ([`#1456`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1456), closed) does not constitute full human aesthetic or complete-route acceptance; see [Composed Opening-Loop Acceptance](../evidence/opening-loop-acceptance.md).

---

## Historical Opening Lifecycle Records (Moved)

Per-slice observations, benchmark tables, regional v1/v3 save recipes, failed observer runs, and superseded `derived/issue2xxx` / `handoffs/issue20xx` recipes moved to [Opening Session Lifecycle Records](../evidence/opening-session-lifecycle-records.md) (verbatim pre-split archive pinned at [`a3e6c638`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/a3e6c638ef73d67d6532dd00d3bda807b348ac04/remake/docs/application/opening-session-lifecycle.md)):

| Historical anchor | Archived record |
| --- | --- |
| <a id="title-lifecycle-investigation-1447"></a>`#title-lifecycle-investigation-1447` | [Title lifecycle investigation (#1447)](../evidence/opening-session-lifecycle-records.md#title-lifecycle-investigation-1447) |
| <a id="bounded-scene-implementation-2250"></a>`#bounded-scene-implementation-2250` | [Bounded scene implementation (#2250, #2252)](../evidence/opening-session-lifecycle-records.md#bounded-scene-implementation-2250) |
| <a id="opening-hd-completion-2324"></a>`#opening-hd-completion-2324` | [Opening HD completion (#2324)](../evidence/opening-session-lifecycle-records.md#opening-hd-completion-2324) |
| <a id="storm-actor-fade-and-reload-2346"></a>`#storm-actor-fade-and-reload-2346` | [Storm actor fade and reload (#2346)](../evidence/opening-session-lifecycle-records.md#storm-actor-fade-and-reload-2346) |
| <a id="implemented-field-snapshot-cutover"></a>`#implemented-field-snapshot-cutover` | [Implemented field snapshot cutover (#2049, #2053)](../evidence/opening-session-lifecycle-records.md#implemented-field-snapshot-cutover) |
| <a id="implemented-legacy-savepoint-boundary"></a><a id="implemented-savepoint-boundary"></a>`#implemented-legacy-savepoint-boundary` · `#implemented-savepoint-boundary` | [Implemented legacy savepoint boundary](../evidence/opening-session-lifecycle-records.md#implemented-legacy-savepoint-boundary) |
| <a id="granseal-f506-save-and-continue-observation"></a>`#granseal-f506-save-and-continue-observation` | [Granseal F506 Save and Continue observation (#2034)](../evidence/opening-session-lifecycle-records.md#granseal-f506-save-and-continue-observation) |
| <a id="galam-town-save-and-continue-observation"></a><a id="reproduce-the-map16-observation"></a>`#galam-town-save-and-continue-observation` · `#reproduce-the-map16-observation` | [Galam town Save and Continue observation (#2035)](../evidence/opening-session-lifecycle-records.md#galam-town-save-and-continue-observation) |
| <a id="hawel-house-save-and-continue-observation"></a>`#hawel-house-save-and-continue-observation` | [Hawel house Save and Continue observation (#2039)](../evidence/opening-session-lifecycle-records.md#hawel-house-save-and-continue-observation) |
| <a id="granseal-castle-save-and-continue-observation"></a>`#granseal-castle-save-and-continue-observation` | [Granseal Castle Save and Continue observation (#2041)](../evidence/opening-session-lifecycle-records.md#granseal-castle-save-and-continue-observation) |
| <a id="tower-save-and-continue-observation"></a>`#tower-save-and-continue-observation` | [Tower Save and Continue observation (#2043)](../evidence/opening-session-lifecycle-records.md#tower-save-and-continue-observation) |
| <a id="yeel-save-and-continue-observation"></a>`#yeel-save-and-continue-observation` | [Yeel Save and Continue observation (#2022)](../evidence/opening-session-lifecycle-records.md#yeel-save-and-continue-observation) |
