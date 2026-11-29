# Session and Program Historical Records

> - **Current execution and scheduling owner:** [Session and Resumable Programs](../application/session-and-programs.md)
> - **Current verification & capability entries:** [Field and Program Verification](../verification/field-programs.md) · [Capability Status](../capability-status.md) · [Opening Session Lifecycle](../application/opening-session-lifecycle.md)
> - **Verbatim pre-split archive:** [`session-and-programs.md` at `b78c9514`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b78c9514aeb1dc7ab1a02b900a736e264744dcdf/remake/docs/application/session-and-programs.md)

This archive retains historical starvation diagnoses, playtest incident replays, single-run native observations, M3–M5 reference-retirement notes, and early connected-route chronicles moved out of `session-and-programs.md` during `#2383` Phase C3.

> **Evidence boundary:** Moving records here is a documentation reorganization only—it does not rerun native observations, upgrade any **Unknown**, turn a retained failure into PASS, or expand natural-play claims. Do not use superseded `derived/issue2xxx` packages or retired reference inputs listed below as current operational instructions.

---

## Ordinary Clock Diagnosis and Pre-v6 Acceptance (#1580, #1586, #1591)

- **Pre-`#1591` starvation diagnosis (accepted `b0f7871a`):** `ExplorationSessionView._Process` previously cleared elapsed debt and returned at `CanWaitAtInput` unless movement or explicit `V` Wait was pressed, stranding moving followers behind an arrived player; `ShowSystemMenu` queried once before motion settled and `ApplyHostPause` disabled exploration processing; `EntityActionRunner` lacked the normal `+1` standing sprite-counter pass. Live inspection ([interpreting save refusal](../../../docs/operations/godot-live-inspection.md#interpreting-save-refusal)) confirmed unchanged revision/tick with a physically moving follower, and the `#1580` follow-up ([comment 6667523004](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1580#issuecomment-6667523004)) reported `V -> settled followers -> slot 2 save`.
- **Pre-v6 bounded acceptance (`#1591`):** Engine and native runs verified follower settlement, standing frame updates without `V`, physical focus pause with zero resume debt, 120-step menu/Church settlement, budget/transition cancellation, conservative quit warnings, and pre-v6 recipe Continue before the first automatic step ([historical verification records](development-verification-records.md#ordinary-clock-and-save-entry)). Later unified v6 cutover rules live in [Opening Session Lifecycle](../application/opening-session-lifecycle.md#unified-settled-field-snapshots).

## Hidden Window and Search-After-Movement Incidents (#2066)

- **Map17 stairs warning incident (`#2066`):** Playtest stopped at text `948` (`byte-5241e` instruction 1) with player stationary at `(43,9)`, `HideWindows` and `WindowFixPending` set, and `AX`/`BX` stuck at `15904 -> 15744` across two samples 45 seconds apart ([incident provenance](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2066#issuecomment-7086190558)). Controlled `harbor-arrival` (Quay 31×31, camera target `(8,0)`, spans `100`/`101`) reproduced 200 hidden frames on the old build and settled planes at `3072` with two fresh Confirms on the fix. A controlled private Map17 `(54,9)` (`F661` set, `F662` clear) run confirmed texts `948` and `951` became visible and accepted separate Confirms.
- **Map43 F612 Search feedback after movement (`#1456` / `#2066`):** Controlled run on historical `derived/issue2035/galam-town-v1` via `StartPreVoyageLocalizationObservation` (`entity-0` at `(11,7)` South, speed `24`, `F0`/`F32`/`F612`/`F650`, 1920×1080 headless) held Left to `(9,7)` and pressed Confirm at the first input-ready frame (and Up against diary `(9,6)`). Baseline stalled at tick `37` (`AX`/`BX` `2016 -> 1920`, panel hidden); the fix settled at `1920` and unhid at tick `42` with the same Search token, ignored early Confirm while hidden, and committed `(12,4)` Healing Drop + `F136` atomically. Exact physical keystrokes of the original `#1456` playtest remain **Inferred**.

---

## Historical Connected-Opening and Early-Battle Chronicles

### Original Map 3 opening

Early controlled-seam acceptance used `map3-opening-start.json` (Map3 `(56,3)` Down, Bowie only, not natural Title reach) against R1/R2/R2a controller traces: house exit, doors, Sarah classroom talk, stairs, entity `142`, Astral zone, complete messenger script (motion, text, choice, two nods, camera waits, join music/fade, membership, follower installation, guards, `F603`, `(43,10)` Down). Confirmed rematch of R1 start RNG/membership, R2 route positions, R2a text/speaker/flag/follower state, ordinary Godot decline-then-accept Sarah talk, and independent live-flag slot shifting (`entity 142` moving from physical slot 17 to 18).

### Castle, palace, Astral and tower

Connected Map3 castle gate -> Map19 -> first Map20 palace (`cs_51652`, `cs_53104`, `cs_53996`, `cs_52F0C`, `cs_52F40`, `cs_53EF4`) -> royal return (`F604`/`F605`, Astral `130` alias removal) -> Astral refusal (`F607`) / acceptance (`F608`) -> Map21 guard `128` + unassigned `135` -> player slot `0` facing sprite wait -> `F401`/`F256` -> `(5,15)` verified against the static [castle H2 graph](../../../tests/fixtures/h2/map3-castle-battle-unlock-static-v1.json) and 60/30 FPS native runs. Historical direct-castle `F600`-clear `cs_51454` stop was later resolved by implementing `moveNextToPlayer` (opcode support does not establish whole optional-route closure).

### Battle01 admission and first input

Continued the R1 session from Map21 `(5,15)` through 46-input Map21/40 extension, marked Map40 exit, `bbcs_01` (`loadMapFadeIn`, `loadMapEntities`, Astral `135` real allocation, shiver, white fades, mosaic), `F399`, new-battle initialization (clearing `F90–F105`, living-ally heal, immortal 7/28 exception), `LoadBattle`, `F451`, and first battle input. Separate H3 comparison supplied external `0x1234` seed and 3-member roster to verify first actor `1`, RNG, and turn order without injecting them into R1. Modern half-second white/black fades, mosaic, and 3×5-tick shiver are bounded modern services; original hardware cadence/DMA remain **Unknown**.

### Battle01 outcome, after-program and return

Bound `BattleReturn` initialized Map57 via `ExplorationTextRunner.Initialize`, executed `abcs_battle01`, `resetForceBattleStats`, source join-table tail, cleared `F401`, set `F501`, and returned to Map57 (capturing first active ally battlefield position before script). Controlled defeat halved gold, restored leader HP, kept `F401` and skipped after-program/join, returning to explicit Map3 `(32,13)` Up (`F399` set, `F64`/`F640` clear). Normal Map3 reload verified `Sf2StoryPolicy`'s bounded `byte-513a8:1` inactive-scratch hide guard (live `142` alias hide vs. removed-alias `F1` tombstone at `0x7000`).

### Continuous second-encounter boundary

Kept one `GameSession` from controlled tower start through Battle01 outcome, castle return, Jaha join (`csc08`), and Battle02 admission: `BattleEntry` carried live allies, gold, and both RNG images while applying source new-battle living-ally refresh; host rebuilt the battle board only on definition/resource change and selected published map music after outcome rather than stale `EnteringBattle` anchors ([verification records](field-program-verification-records.md#battle01-through-battle02--historical-preparation-audio-captures--candidate-records)).

### Battle02 outcomes and live facing

Admitted Battle02's empty after-program + `JoinForce(0)` tail with pinned `battleOrigin` `(16,19)` (mapping combatant coordinates + live facing back to Map66, clearing `F402`, setting `F502`, without requesting Battle03). Defeat returned to controlled Map3 `(32,13)` Up and supported walking retry back into Battle02. Synchronized Herb consumption with `Progress.SourceLoadout`, kept immutable battle facing on movement/cancel/no-action/scene-reload boundaries, and admitted Map66 source layer `254` (`Plane A`, unit parallax, zero origins/autoscroll).

### Yeel guide, zone request and sleep continuation

Early Yeel (`texts 784–787`) lowered explicit close-text/close-portrait/copy-and-clear-speech sequences to `ShowText.Narration` and `{CLEAR}` (1 logical VInt), setting `F72` after offer return. Established ordered `Battles` map collections, Map66 ordered zone dispatch, `SourceRandomBattle` (`StepCounter` decrement on move launch, `30000` unlock counter, WaitView/Sound/FlashWhite program returning to zone boundary), `SetEgressMap`, and two-stage physical sleep (`BattleActionResolution` -> `SleepMessage` -> `BattleAfterTurnContinuation` skipping command selection on sleeping queue entries with single main draw before texts `306`/`354`).

### Finite Galam shop transactions

Initial finite shop vertical slice (`OpenShop` -> `ShopWait` -> `ShopService` Buy/Sell, `floor(price * 3/4)`, unequipped purchases) paired with battle `PoisonCureRules` (Antidote / `DETOX 1` clearing poison, Healing Seed +20 HP, ordinary scenery admission without requiring HEAL fairy assets) and carried death-credit propagation across field copies into battle entry. Expanded later by `#1947` rare stock / Deals repurchase and [Ordinary Campaign Shops](../content/profiles-and-trust.md#ordinary-campaign-shops).

---

## Bound-Presentation Single-Run Observations and Retained Failures

- **Bound map-initialization & palace/tower route:** Instant and adjustable-reveal runs agreed through opening/JOIN, guard `F604`, Map19 init, first palace `F605`, Astral refusal/re-prompt/acceptance, tower guard `F401`/`F256`, and Map21 -> Map40 `(14,13)` with identical post-JOIN logical transitions and RNG.
- **Bound camera, nod, before-battle, and white palette:** Native observations covered Messenger camera destinations (to text `531` W1), both Messenger nods (to text `521` W1), Map40 -> Map57 `scene-map`/`scene-entities` (to text `2292`/`2293`), six white palette helpers (to Chester `2297` W1), and full bound before-body -> battle first input ([field program verification records](field-program-verification-records.md)).
- **Retained raw observer failure (bound physical camera tracking):** Independent ordinary native readback reached tracked motion and three later W1s before the expected white-palette Unsupported stop; its **raw observer FAIL** from two expected-stop assertions is retained separately from semantic readback PASS, and the corrected observer was not rerun.
- **Reference migration boundary (M3–M5):** Legacy reference executors (Sarah, zone601, entity142, Astral, messenger, castle gate/palace/tower, Map40 pending admission, defeat return) were removed in M3/M4; M5 retired the remaining reference host, frozen context DTOs, `map3-post-opening-reference-start.json`, and `SF2_REFERENCE_POST_OPENING_START`. Common sessions have zero Reference dependency; A1–A8 closure and hardware 8C/H4 remain unclaimed.
