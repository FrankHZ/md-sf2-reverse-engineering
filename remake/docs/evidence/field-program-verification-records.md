# Field and Program Verification — Historical Observation Records

> - **Current exploration & program verification routes:** [`../verification/field-programs.md`](../verification/field-programs.md)
> - **Current development commands & Debug port:** [`../development-and-verification.md`](../development-and-verification.md) · [`../verification/debug-port.md`](../verification/debug-port.md)
> - **Pre-split verbatim source:** [`remake/docs/verification/field-programs.md` at `d77ba494`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/d77ba494f5dfdcc5c3ffc870f5a88476ce8f453b/remake/docs/verification/field-programs.md)

This page preserves historical per-slice exploration, program, multi-battle, audio-capture, and
localization verification records, single-run logs, and superseded probe recipes moved out of
[`verification/field-programs.md`](../verification/field-programs.md) during `#2383` Phase B2.
**Do not append future unrelated tickets here**—record new slice observations in their owning
feature doc or PR handoff.

## Field reader reading size observations (#2457)

[Current reproduction](../verification/field-programs.md#field-reader-reading-sizes-2457) ·
[Shared reader specification](../godot/presentation.md#shared-story-dialogue-agreement)

The static review followed all shared mounts. In the field, `ExplorationDialogueView` owns the
dialogue, Search and Yes/No presenter. `StoryDialoguePanel` supplies the body, speaker and
status roles and the independent hint. `StoryChoiceRow` inherits the body's theme.
`ContextHint` separates field notice text from the gesture and the two Adventure labels.
`ExplorationSessionView` owns the stopped field panel and its separate exit hint.
The Witch's fixed-layout instance receives its entry theme from `SessionEntryView`.
Battle story, playback, the auxiliary HUD, Search, Give, Discard and Retreat mount the shared
reader. Battle appearance mounts the shared context hint. Their accepted observations are
tracked by the [battle feedback owner](../godot/battle-ui-composition.md#shared-feedback-reading-sizes-2457).

**Confirmed** with Godot 4.7.2 .NET on the unshown native Windows desktop and Dummy audio.
The receipts record mounted label geometry and shaped glyph bounds in logical units.

| Run | Result and boundary |
| --- | --- |
| `search-02` | Exit 0, 63 checks. Cancel kept the preference bytes. Apply Off showed 30/24/24 for destination, title and binding. Apply On installed Simplified Chinese with the same session, flags, wait and token. The actual 1600×900 client used a 1920×1080 viewport. Ordinary school Search granted item word 0 and F128. The active field reader's two-line 36-unit body and 29-unit dismissal hint fit at both measured layout frames. The wait kept token 284 through activation release. Fresh Confirm closed it in the same field with F128 retained, followed by ordinary Quit. |
| `choice-02` | Exit 0. The English question, Yes and No resolved to 36, with the hint at 29. All four glyph regions fit at 1920×1080 and on the first frame of the 3800×2100 resize while the same question, token and flags remained. Cancel closed the reader with no F10. Fresh Down moved. On the second interaction, focused Yes set F10 and ran the ordinary transfer to the controlled yard destination. Fresh Down moved in the same session and ordinary Quit completed. |
| `failure-01` | Exit 0 at 1920×1080. The authored wait without an open text window mounted the real `FailurePanel`. Its two-line diagnostic at 36 and Menu → Quit… at 29 fit in disjoint regions of the 1440×180 panel. Confirm and Cancel preserved the diagnostic, session, revision, map, flags and wait/token. The scene had no gameplay continuation. Clicking the existing Menu reached ordinary Quit. |

Retained failures include the [earlier Search diagnostic](../godot/field-and-shop.md#field-guidance-and-shared-footer-2457),
which accidentally measured a hidden battle-story panel while the active field reader handed input
back successfully. In this slice, `search-01` exited 1 before field admission because the
disposable start omitted the required `controlledBoundary`. `choice-01` exited 1 waiting for
free field input. It had already measured the four text regions at both client sizes, declined
with Cancel and moved, and used Yes to set F10 and transfer to the same-session yard. The original
package then opened its required before-battle `DialogueWait` (text 101). The passing choice
variation changes only the yard's battle route, leaving the invitation, answer branches and
transfer intact.

Source-bound choice and mounted global battle failure were outside these runs. See the later
[messenger observation](#source-bound-choice-reading-size-observations-2457) and
[battle failure observation](../godot/battle-ui-composition.md#mounted-global-battle-failure-2457).
Sustained reading comfort and untested physical input devices remain **Unknown**.

## Source-bound choice reading size observations (#2457)

[Current reproduction](../verification/field-programs.md#source-bound-choice-reading-sizes) ·
[Shared reader specification](../godot/presentation.md#scripted-yesno-choice)

**Confirmed, bounded native.** Godot 4.7.2 .NET on the unshown Windows desktop at 192 DPI
used the registered campaign world and the controlled Map 3 approach. Ordinary Up entered
Zone 8 and ran the admitted messenger program. Both sessions reached text 531. Holding the
last reading Confirm brought the live choice to Release with default Yes and token 4561.
Release kept the question, flags and token and enabled fresh input.

| Run | Measured result and endpoint |
| --- | --- |
| `source-yes-01` | At actual 1920×1080 and on the first frame after resize to 3800×2100, client and viewport matched. The 1440×304 frame contained the 36-unit question and both 36-unit answers, with a 29-unit Choose/No hint. The reading regions were disjoint and the retained portrait had a 24-unit horizontal gap to their right. Resize kept the same pending answer and flags. Right focused No, Left restored Yes, and fresh Enter set F89 and reached text 535 in the same session with the choice retired. Ordinary Menu → Quit exited 0. |
| `source-no-01` | At actual 1920×1080 the same four regions fit at 36/36/36/29 with the same portrait clearance. After Right then Left restored Yes focus, X took No and reached text 532 with F89 clear and the choice retired in the same session. Ordinary Menu → Quit exited 0. |

Neither run reported a native or script error. The Yes run emitted the exit-time two-instance
[ObjectDB warning](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716).
The receipts stop at the next real story reading on each branch. Source-bound glyph coverage
for other questions/locales, full-route reading comfort and physical device behavior remain
**Unknown** beyond the sampled surfaces.

## Historical Provenance vs. Present-Day Compatibility Boundary

- **Do not treat legacy probes as active current-host recipes:** Most probes below remain tracked
  under `remake/game/probes/` for historical provenance, but static inspection at `d77ba494`
  confirms they rely on superseded host assumptions:
  - `engine_input_accessibility_observation.gd`, `engine_battle01_admission_observation.gd`,
    `engine_battle01_outcome_observation.gd`, `engine_battle01_to_battle02_observation.gd`,
    `engine_battle02_outcome_observation.gd`, `engine_battle02_egress_observation.gd`,
    `engine_battle02_angel_wing_observation.gd`, `engine_yeel_to_battle03_observation.gd`, and
    `engine_battle03_sleep_observation.gd` resize to `960×640` / `960×540` (below current
    `WindowSupportHost`'s `1600×900` floor) and/or expect pre-cutover physical `KEY_V` (`WaitAtInput`)
    or legacy derived private packages.
  - `engine_map3_opening_observation.gd`, `engine_castle_tower_observation.gd`,
    `engine_private_exploration_observation.gd`, and `engine_story_rule_observation.gd` do not set
    a supported `1920×1080` root size under `--headless` (and `map3-opening-start.json` predates
    required `display` / `mapPalettes` bindings).
  - `engine_field_rate_observation.gd`, `engine_ordinary_time_observation.gd`, and
    `engine_exploration_control_observation.gd` (`SF2_CONTROL_CASE=cadence`) send raw `KEY_F10`
    expecting `SystemMenuView` (superseded by `#2287` default `Escape`/`Start` Menu unless an
    explicit legacy `F10` Menu override is configured).
- **Non-uniform historical environments:** Recipes below used slice-specific ignored wrappers
  (`local/issue534/*`, `local/issue1491/*`, `local/issue1492/*`, `local/issue1619/*`,
  `local/issue1776/*`) and historical derived candidate worlds (e.g. `derived/issue2091/*`,
  `local/issue1441/inputs.ps1`). Never substitute modern canonical packages into an old slice
  recipe and claim it ran cleanly without reproducing it. Verify exact original commands, logs, and
  Git objects in the pre-split verbatim file at
  [`d77ba494`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/d77ba494f5dfdcc5c3ffc870f5a88476ce8f453b/remake/docs/verification/field-programs.md).
- **Closed dispositions & retained Unknowns:** `#1716` (`not_planned`) and `#1456` (`completed`
  with explicit gap dispositions) were closed by user decision—intermittent ObjectDB exit warnings
  and physical-device / human visual acceptance remain **Unknown**, not confirmed fixes. Original
  hardware totals (`138` starts / `15,583.68017570005` s / `429,625` frames / `16,332` batches),
  the retired H4 bulk workflow (`5,340` PASS / `2` FAIL / `40` Unavailable), `#1047`'s 12 unresolved
  old comparisons, and prior red aggregates remain preserved as discovery evidence.

---

## Source Line Reflow and Confirm — Historical Records

Active authored recipes live in
[`../verification/field-programs.md#source-line-reflow-observation`](../verification/field-programs.md#source-line-reflow-observation)
and [`#ordinary-dialogue-confirm-observation`](../verification/field-programs.md#ordinary-dialogue-confirm-observation).

- **`#1583` reflow historical receipts (`engine_dialogue_reflow_observation.gd`):**
  - Entry cases (`entry`, `entry-zh`, `entry-switch`) verified IDs 216–220 (592px width, 2/3/2/2/2 ->
    1/2/1/2/2 EN and 1/2/1/1/1 `zh-CN`) and menu 221 at 30px body text before `#2252` pre-title
    opening and `#2391` default-on 36px Large text; `entry-switch` exercised real menu navigation
    and locale Apply in an external non-Git namespace.
  - Initial 90-repeat long fixture failed on 3 s polling deadline and oversized logical dumps (fixed
    to 30-repeat / 20 s deadline, 32 MiB revised local budget). Retained setup failures: missing
    entry selection, missing settings `language`, invalid Chinese canonical name, unmapped `Down`,
    nonexistent package, and open-window-only choice fix before authored-question locale retention;
    entry+overlay runs reported 2 ObjectDB exit warnings (**Unknown**).
- **`#1461` & `#2073` Confirm historical receipts (`engine_dialogue_confirm_observation.gd`):**
  - Pre-change pilot reproduced old first-press reveal-only behavior (`0/55 -> 55/55`, same
    `DialogueWait` and tick).
  - `private-galam-pause` (`#2073`, bounded private Godot) used derived
    `derived/issue2091/fixed-battle-backdrops-v1-candidate` and v6 slot 1 from
    `derived/disposable-saves/issue2049-stable-kitchen/sf2-opening/slot1.json` (patched in scratch
    to place Bowie `(18,4)` Up beside maid `entity-131` `(19,4)` with `F256` set): confirmed repeat
    text 899 D1 interruption (4 `text-delay-interrupted` + 1 `text-w1-accepted` in the same process
    frame, returning to Map 17 with `F256` set). Preceding visit and original hardware timing remain
    **Unknown**.

### F2 dialogue navigation (#2147)

**Confirmed, bounded preview observation.** F2 at 1600×900 delivered two reading waits, then
resumed walking. The deeper branch routes were mapped from the presenters and linked
observations. This sample records preview navigation. The current
[choice method](../verification/field-programs.md#scripted-yesno-choice) gives the route for
checking the attached Yes/No. [Snapshot at `638d96f7`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/638d96f76684d3316c8fe84873a43583186fb7e8/remake/docs/godot/ui-scene-review.md#scenes-in-the-playable-demo)

### Special-pose dialogue portrait observation (#2070)

The [`7d2e1109` observation driver](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/7d2e110941d3d5a3a121ad222627e5da4e9f1d1f/remake/game/probes/engine_pose_dialogue_observation.gd)
used the controlled `prison` and `ship` cases at 1920×1080. The observed Slade and Jaha pages
showed their ordinary portrait with the logical source portrait closed. The control pages
distinguished an explicit source portrait, a portraitless line and the next speaker.
Earlier attempts exposed fixture positioning, observer invocation and final-control issues.
The final prison observer exited successfully with four ObjectDB warnings. The Battle08 worker
case remained a static finding. [Native results and limits](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2101)
[Current presentation rule](../godot/presentation.md#special-pose-dialogue-portraits-2070)

## Field controls and Adventure records

- **#1588 gameplay menu.** The prior host suite covers menu release, pause, close-edge, pointer
  focus recovery, host/Save exclusion, the direct Party shortcut, disabled Search and Drop.
  See the [versioned host record](host-verification-records.md#display-layer-system-menu-church--exploration-menu-observations)
  for the legacy driver and failure history.
- **#1764 field chrome (#1768).** On base `886cdcdb`, the 1080p context frame spanned x=240–1680,
  the separate Adventure label ended at x=1888 and its Chinese glyphs at x=1777. Screen-only
  containment had passed. The companion host Menu had rounded corners and its hover popup
  resolved a different radius. The corrected Ribble observation contained the context and
  Adventure hit area (x=1346–1666) and its Chinese caption (x=1457–1666). Actual clicks, a press
  interrupted by resize, mapped Back, keyboard/pad changes, language Apply and 1440p exercised
  the controls. Member and Item opened from Adventure and Back restored Item. The observation
  recorded a 24-unit Member hint and the host Menu disabled under Member. Item identities used
  the same 48×72 slot for both observed texture packs. The earlier original-only texture
  assumption and a transient probe parse error were corrected. Some processes reported two to six
  retained ObjectDB instances. Their owner remains **Unknown**. The exact controls recipe and
  related discovery runs are preserved at the reviewed
  [`87f3c3f4` candidate and #1768](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1768).
  [Current field checks](../verification/field-programs.md#exploration-controls-and-adventure).

## Field Member records

- **#1788 member footer (#1791).** At `de45a086`, the actions and hint were separate children of
  the member layer. At the `f0a2011e` candidate the actions were inside the fixed hint panel
  and independent of its reading area. The connected 1080p English and zh-CN controlled visits
  checked the seven-character wide name, current records and gold, mouse press/release and held
  or invalid gestures, keyboard and injected pad, Member/Magic/Item and the direct Party return.
  Equipment Back preserved the party. An earlier passing English run retained a two-instance
  ObjectDB warning. The final two observations exited 0 with no warnings or errors, with warning
  ownership **Unknown**. The historical recipe uses the Galam controlled start with the wide
  test name, `SF2_FIELD_MENU_CASE=party-footer` and `SF2_INSPECTION_START`. That mode inherits
  the call to `StartPreVoyageLocalizationObservation`. The current project includes that
  local helper in Debug and excludes it from `ExportRelease`. The recorded result applies
  to the pinned host, world and start inputs.
  [Exact #1791 recipe at `f0a2011e`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/f0a2011e6a905e233379c068a303f1a1243760d2/remake/docs/godot/field-and-shop.md#reproduce-the-bounded-observations) ·
  [#1791 receipts and bounds](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1791).
- **#2208 field input.** The 14-member `member-field` case used mapped pad and keyboard, rejected
  a row drag out and back in, and opened Prepare at nonzero roster scroll. Back restored the
  same actor and scroll. All four slots remained readable in the capacity case and Prepare
  returned to the long worn/damaged item. The Map66 witness covered real Prepare and a
  same-instance remount. A verbose Map66 exit retained the known Dummy-audio references.
  [Shared native Member input observations](../godot/battle-ui-composition.md#native-member-input) ·
  [Combined Member capacity and trade record](#four-slot-capacity-and-trade-record).
- **#2212 preview footer.** In the dedicated `--members` preview at 1600×900, English F5 showed
  distinct reading, Prepare… and Close areas. The ellipsis was present in the mounted label.
  Other long localized captions, physical devices and ordinary desktop comfort remain **Unknown**.
  [Reviewed preview documentation at `638d96f7`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/638d96f76684d3316c8fe84873a43583186fb7e8/remake/docs/godot/ui-scene-review.md#4-party-inventory-and-preparation).

[Current Field Member checks](../verification/field-programs.md#field-member-observation).

## Prepare command records

**Confirmed, bounded headless (#2071, #2123).** The Map16 English sample at 1920×1080 showed
both Equip frames. Chinese at 1600×900 held the focused frame with Reduced Flash. Both samples
covered the five mounted identities and localized captions, full hit rows, muted Use refusal
with unchanged revision and resources, mapped pad, caption click, right-click Back to retained
member/pane/slot and the distinct direct Adventure Magic and Item paths. The admitted authored
case showed text-only commands. Its first run used a relative package path, exited 1 at
`Deadline: authored field control` and emitted null observation reads. An absolute path and a
mount check corrected the launch. Final English registered and authored logs were clean. Final
zh-CN passed with exit 0 and retained two Dummy-audio objects in verbose shutdown. Intermittent
ownership, desktop focus, human readability and physical controller input remain **Unknown**.

[Exact #2123 recipe at candidate `9a8932cf`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/9a8932cfd8af5160d2a9f215a13a2d509cd76eb0/remake/docs/godot/field-and-shop.md#prepare-command-icons) ·
[#2123 results and failed launch](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2123).
The historical `prepare` case uses `SF2_PREPARE_START` with the registered #2035 Map16 return
writer and published world of that candidate. It calls the local Debug helper
`StartPreVoyageLocalizationObservation`, which is excluded from `ExportRelease`. The
private receipt applies to the pinned writer and world. The current `prepare-authored`
case enters through ordinary authored startup.
[Current Prepare check](../verification/field-programs.md#prepare-command-observation).

**Confirmed, authored preview (#2217).** English F5 Prepare mounted all five commands, the
numbered Practice Leaf slot and a recipient page. Back retained the selected slot, action,
member, party and gold. Empty Magic returned to its own row. The reader wrapped above the fixed
footer and the selected item distinguished itself from muted empty slots. The final native
runs reported no engine or adapter errors. Art and connected recovery coverage come from the
registered witnesses above. The F5/F6 trade preview remains a
[combined record](../godot/ui-scene-review.md#f2-and-f5-sample-observation).

## Field preparation and shop record

**Confirmed, bounded native (#1687, #1691).** Field menu and persistent Member sheet, spell
choices, fixed empty and duplicate slots, transfer with room and full-pack exchange, Equip
cancellation, confirmed Drop, Search and return. Pointer, pad, keyboard and remapped confirmation,
1080p/1440p/2160p list bounds and long reading with a fixed footer were covered. The connected
Galam Shop observed its caller, funds and full-pack refusals, sale and purchase and subsequent
movement. Original art and Chinese names used the selected private publication.

The reviewed head `d5bedd64044eb8a6af18555b053ada57b1f83b35` passed final scoped observations.
Completed discovery failures and exact receipts were retained by the original handoff. Two and
four ObjectDB instances were reported on complete-world field/shop exits; cause **Unknown**.
Passing results had no native ERROR. Human visual acceptance, physical input hardware,
desktop focus/DPI/ultrawide, continuous Battles01–07-to-Map14 reach and unusual script, language
or long-name combinations remain **Unknown** within this record. Controlled admission covers
its named boundary. [#1691 handoff](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1691) ·
[Reviewed mixed field/shop recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/d5bedd64044eb8a6af18555b053ada57b1f83b35/remake/docs/godot/field-and-shop.md#reproduce-the-bounded-observations) ·
[Current field check](../verification/field-programs.md#field-preparation-input-and-transactions).

## Church service records

**Confirmed, bounded compact list (#1685 / #1689).** English and Simplified Chinese samples
used mapped keyboard and pad input, full row clicks and canceled mismatched/relayout gestures.
The connected Map3 priest case measured stable command hit regions through a Promotion refusal
and resize, then the Record handoff and Back from the shared host. The authored case covered
the Raise quote, decline and an exact single payment through held Confirm. The original batch
also covered authored Search and Battle01 browsing. Some exits reported 4 or 6 ObjectDB
instances. Shutdown ownership remains **Unknown**.
[Reviewed #1689 candidate and recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/688ca55d28da3435b10f537137869b079ab76c14/remake/docs/godot/ui-scene-review.md#direct-reproduction) ·
[#1689 checks and limits](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1689).

The private case called `StartPreVoyageLocalizationObservation` with the registered pre-voyage
selection and a controlled Map3 (32,13) priest approach. This is a pinned local Debug observation.
The tracked helper lives in `game/probes` and is excluded in `ExportRelease`. The current authored
probe branch uses ordinary startup without that helper. Earlier Raise/Cure/funds and Record
observations, including storage and input failures, stay with their
[shared Save record](host-verification-records.md#church-and-shared-save-calibration) and
[presentation agreement](presentation-agreement-records.md#church-and-shared-save-agreement-1519).
The [promotion owner](../application/church-promotion-design.md) retains the named member, class,
commit and persistence witnesses. [Current Church checks](../verification/field-programs.md#church-service-observation)

## Shop service records

**Confirmed, bounded Galam (#1687 / #1691).** The old full-world observation reached the
merchant through the controlled Map16 item-counter approach at (35,26), facing up. The
[versioned combined field/shop record](#field-preparation-and-shop-record) retains cancellation,
funds and full-pack refusals, purchase and sale, connected return and original-art/Chinese-name
coverage. The observer mounted a compatible private world and start through
`StartPreVoyageLocalizationObservation`. The current project includes the helper in Debug and excludes it from `ExportRelease`.
Its older `shop_flow` expects immediate Repair refusal in Menu. Current Repair reaches Member
and Slot. Keep the old private Galam and `engine_shop_observation.gd` art branch with their
[finite shop evidence](development-verification-records.md#galam-shop-and-supply-observation)
and pinned inputs. For mounted Repair outcomes, read the
[equipment observations](../domain/equipment-use-repair-design.md#implemented-ring-loop-and-ordinary-reproduction).

**Confirmed, earlier production controls audit.** Ribble Continue reached two counters with
Talk, speed and Adventure enclosed. Galam showed Buy/Sell and the then-current Repair refusal,
member, slot, quote, result and Back. The observed mapped hint was 24px. Church retained focus
on refusal, and Record closed the caller before Save and field return.
[Versioned controls table at `5ff9ba4f`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/5ff9ba4f29ac32c612b229e4e69af421e8c8c5bd/remake/docs/godot/ui-scene-review.md#production-controls-audit)

**Unknown.** Complete-world item inspection retained a two-instance ObjectDB warning. The
scope also leaves human visual acceptance, physical controller, desktop focus/DPI/ultrawide,
continuous Battles01–07-to-Map14 reach and unusual script, localization and long-name
combinations open. The observations cover their own controls and inputs.
[Current Shop checks](../verification/field-programs.md#shop-service-observation)

### Church and Shop reading size record (#2457)

**Confirmed, scoped #2552 on the earlier dual-size build.** With Large text On, rendered service body and operation hints
measured 36 and 29. Chinese Shop used actual stock and recipient clicks after resizing to
1600×1000, retained gold/pack through quote Back and showed four Sell slots. The initial
receipt exited 1 because the authored Repair pack was empty, followed by failures in the
dependent Deals and exit assertions. The occupied-slot follow-up showed four Repair slots,
the undamaged refusal, unavailable Deals, Back and ordinary Quit.

The registered Map26 Church visit from (4,36), Up, showed the Chinese Church command list
and Raise refusal before continuing to Caravan. The later observation-only combined Church
footer adjustment was compiled after the rendered-label checks. The separate #2552 Caravan
footer failure and follow-up stay under the
[Caravan reading record](#caravan-preview-and-reading-records).
**Unknown** in this typography slice are eligible paid Church treatment, stocked Deals,
successful Repair, additional variants, human readability, desktop DPI and physical controls.
[Versioned recipe at `3d166808`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/3d16680893c3e8e24935af16a76bd60b9e00aa52/remake/docs/godot/field-and-shop.md#two-role-typography-observation-2457) ·
[#2552 completed results and failures](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2552).
The distinct #2554 host receipts and retained red checks remain in
[Entry and host reading sizes](host-verification-records.md#entry-and-host-reading-sizes-2457).

### Four-slot capacity and trade record

**Confirmed, bounded #2094 / #2122.** The English and Simplified Chinese native observations
at 1600×900 and 1920×1080 showed four readable slots at zero scroll with long and worn/damaged
items, synthetic icon art, a second member's empty slots, and retained member/pane/slot on
Prepare Back. Accounting kept wide values and localized unavailable values. Preview F5/F6
tracked the same party and observed 500 → 490 → 497 through Buy and Sell in both languages.
The adjoining battle Member detail and Back passed. All seven final native logs were clean.

The first compact layout clipped the fourth slot with a wrapped item. Earlier attempts hit
authored input/presentation admission, first headless window size and overstrict revision
comparisons. The final checks compare the configured viewport, session identity and resources.
The versioned capacity fixture uses `PartyCapacitySample.cs` and synthetic color rasters.
Larger content, physical input devices and human visual acceptance remain **Unknown**.
[Reviewed fixture and commands at `8b3b6557`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/8b3b655706e8b9c55493d443244d9e8f47a5fb53/remake/docs/godot/field-and-shop.md#reproduce-four-slot-capacity-and-accounting) ·
[#2122 results and failures](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2122) ·
[Current Field Member check](../verification/field-programs.md#field-member-observation)

### Hassan Deals and cold Continue record

**Confirmed, bounded #1947 / #1972.** In English and Simplified Chinese, a disposable copy
of the #1941 Search save entered ordinary Map9 play with its F201 receipt and Mithril in Bowie's
fourth slot. After Drop, the weapon merchant from (20,10), Up, listed one Mithril in Deals.
Cancel preserved the selection's resources. Repurchase at 2,000 gold changed 9,174 to 7,174
and restored Mithril to the pack. The next Deals visit was empty. Merchant exit restored
walking and the existing Hassan save anchor. Cold Continue then Save reproduced equivalent
decoded gameplay data in both languages. The separate Chinese cold-stock load restored one
listing from the pre-purchase save.

The completed engine run failed
`ShopServiceTests.ProtectedAndBrokenItemsRetainAllCustody(word: 317, expected: UnsupportedItem)`
because the broken rare weapon hit the member loadout guard. The corrected targeted check
passed. The initial cold-stock command failed before Godot due to a receipt filename mismatch.
Its retry passed. An offline comparison first read the last field text locale, then passed
against the actual Shop projection. Successful exits could report two or four ObjectDB
instances without native ERROR. Physical controls, native rare Sell and undelivered-reward
buyback remain **Unknown**. The registered private runner is the versioned `issue1947`
handoff, including its #1955 helper dependencies.
[Reviewed recipe at `447587fc`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/447587fc7da639ada4044f632daa6131fbc14749/remake/docs/godot/field-and-shop.md#hassan-deals-and-cold-continue) ·
[#1972 exact checks and failures](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1972)

## Caravan formation and caller records

**Confirmed, bounded #1870.** The accepted #1877 candidate exercised real Map22 and Map26 NPCs in
both languages, including Join, Purge, dead-reserve decline and accept, leader refusal,
empty reserve, nested Back and held Confirm. Depot and Item refusals were part of this earlier
formation-only candidate. After the final Purge of Peter, only active flag 39 was absent and
the complete resources stayed with the party. The eleven deployed members entered Battle23 via
the real cave/confrontation. Peter's resources persisted without a battle position. Cold field
and battle Continue → Save matched complete decoded records in both languages, and the old
Battle19 save round-tripped. Field movement and battle Stay resumed.

The registered `handoffs/issue1870` bundle used fresh samples from Map26 (11,36), Up, with Peter
in reserve, alongside `floor-*` and `desktop-*` siblings. The bundle's historical PowerShell 7
`Play.ps1` modes were `formation`, `cold` and `exercise`, with a versioned `Rebuild.py` recipe.
The exact arguments and retained `issue1864` seed ancestry are in the pinned agreement and its
named input owners. Access depends on the retained compatible inputs and wrapper.
Early admission, localization and source-copy attempts failed and are retained in the original
handoff. Native exit status was recorded separately from state evidence. #1716 ObjectDB exit
warnings remain and clean native shutdown is **Unknown**. The later readability-only correction
reused the earlier runtime receipts and reran the affected behavior tests and adapter checks.
[Exact historical recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/3a42f0a41d930f72330503afe4d05222baf4ab66/remake/docs/application/caravan-services-design.md#current-formation-implementation) ·
[#1877 results and exact-head CI](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1877)

The original formation observation used twelve joined members. Full-party Relief and both F70
portraits had controlled engine evidence there. Later, English Eric relieved Sarah and Chinese
Karna relieved Peter through the aligned overworld caller. The ordinary witness restored music,
following and walking, and an English branch carried Eric into and through Battle19. The
separate older NPC witnesses retain their formation histories. Native F70-set/Astral traversal
remains **Unknown**. [Creed witness and failures](../application/creed-recruitment.md#resources-and-verification) ·
[Save and engine audit](creed-stage1-engine-save-audit.md)

The original static design was inspected at `726da800a843a9af0bc951d6b83fd5d5ae0ee8df` and formation
consumed the accepted Battle23 base `84a08691384a88f69fa4e85f9f52e8655f6e03d3`. The pinned
upstream source and existing H2 fixtures were reviewed without a new ROM read or emulator run.
The old source recipe names `common-menus`, `common-stats` and `field-item-effects`. Original hardware
transaction/save behavior remains **Unknown**.
[Original provenance route](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/3a42f0a41d930f72330503afe4d05222baf4ab66/remake/docs/application/caravan-services-design.md#acceptance-and-reproduction-boundary) ·
[Current service checks](../verification/field-programs.md#caravan-service-observation)

## Caravan Depot records

**Confirmed, bounded #1871.** The bilingual ordinary Map22/26 runs moved naturally held gear and
herbs, including Bowie's Wooden Sword, free-space retrieval, cancellation before full-pack
exchange, a committed exchange and reserve Peter's transfers. They inspected the weapon and
cancelled then confirmed common-item Drop. Map22 purged and later restored Peter. The Map26
weapon in storage survived field Save, Church Raise and cave/Battle23. Ordinary English victory
and defeat and Chinese paid EGRESS retained it through their separate returns. Each cold-loaded
and revisited the NPC for Look. Complete decoded field and battle data survived Save/Continue.
The old field-v1 and Battle19 battle-v2 input gained only empty Depot. A controlled null-depot slot
refused with its source bytes intact. Duplicate indices, 63→64, 65th refusal, full-Depot exchange,
curse, rare saturation and controlled outcome coverage used engine behavior cases.

The registered `handoffs/issue1871` inputs reused the #1870 world and catalogs. The historical
`Play.ps1` recipe uses `journey`, `cold`, `exercise` and `return` in fresh samples. Exact seeds
include the field, battle, victory, EGRESS and defeat descendants. The retained rebuild recipe
mounts its compatible Debug adapter and imported PO data. The completed local aggregate reported
2593 pass / 107 fail / 45 skip. After fixing the authored optional-field omission, the focused
rerun reported 274 pass / 6 fail / 1 skip. The six failures concerned collection-reference
assertions. The corrected owning selection passed 50 and the final Caravan selection passed 67.
Tactical defeats and inherited native finalizer faults remain separate from observer success.
[Exact historical recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/3a42f0a41d930f72330503afe4d05222baf4ab66/remake/docs/application/caravan-services-design.md#current-depot-implementation) ·
[#1878 results and exact-head CI](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1878)

Later Look observations read Power Ring's eligible members and 2,250 gold valuation and the
Chirrup Sandals' bilingual step-sound note. The Sandals use the controlled Map26 checkpoint with
ordinary custody from the real prison acquisition.
[Ring appraisal](../domain/ring-equipment-design.md#implemented-behavior-and-ordinary-input) ·
[Sandals Deposit / Look / Retrieve](../content/special-equipment-reach.md#controlled-depot-ui)

## Caravan Item records

**Confirmed, bounded #1872.** Ordinary Map22/26 input in both languages exercised full-pack
self-Give, cross-member exchange and cancellation, Equip, nonusable and then-unsupported
Brave Apple feedback, target cancellation, Drop cancellation/commit and source text 10. The
Map26 route kept nonempty Depot through paid Church recovery, cave entry and Battle23. Complete
cold saves matched in both languages and ordinary Stay reached the next actor. Supported old
inputs retained all data and gained only empty Depot. A separate ordinary Field regression
kept the item on no-effect Use and exercised full self-exchange, Equip, Save and walking.
Antidote and curse cases used controlled actual-engine inputs. The earlier Depot's natural
victory, defeat and EGRESS remained separate evidence.

The original Jaha pack `[161,19,127,127]` also supported a bilingual correction route. The
Caravan gave the axe to Peter, received Bowie's Healing Seed and refused ring Use. Ordinary Field
then exercised no-effect Seed Use and gave it back. Ring 19, other resources and the complete
cold save were retained. Greeting/return ticks can advance RNG. Those comparisons separated
tick and command observations and retained the actual saved seeds.

The registered `handoffs/issue1872` reused #1870 input and #1871 slots. The pinned
`correction/Play.ps1` recipes, their comparison scripts and seed inputs are in the versioned
owner. Earlier receipts stay in `player/`. The original `en-items01` failure and earlier completed
aggregate and native results remain in the handoff. The final correction had 81 passing
affected Field/Caravan tests with one inherited skip, then 13 focused carry-policy cases.
The recorded bilingual connected/cold-save check set counted 224 passes, plus 71 on the direct
ring route. #1716 ObjectDB clean exit remains **Unknown**.
[Exact historical recipes](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/3a42f0a41d930f72330503afe4d05222baf4ab66/remake/docs/application/caravan-services-design.md#current-item-implementation) ·
[#1879 results and exact-head CI](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1879)

Later growth items, ring equipment and Fairy Powder use have their own reached witnesses.
[Growth observations](../domain/permanent-growth-items-design.md#ordinary-input-observations) ·
[Ring observations](../domain/ring-equipment-design.md#implemented-behavior-and-ordinary-input) ·
[Pacalon Fairy Powder](../application/pacalon-first-visit.md#fairy-powder-use)

## Caravan preview and reading records

**Confirmed, dedicated 1600×900 preview.** #2219 used the #1870 Map26 approach with matched #2177
world/scene/opening inputs. The historical #1870 world failed admission with
`identity-icon-binding`. The admitted sample showed Peter's Join, Bowie protection, a Wooden
Sword Deposit with its icon, Retrieve and Give cancellation, root focus and walking after source
text 10. Save wrote only the preview slot. F7 restored the seed formation, packs and Depot and
the seed bytes matched. Direct Chinese launch reached the localized root. Missing seed showed
the named selection error and F2 recovered. The positive Chinese exit was 0 with an ObjectDB
warning.
[#2219 input and failures](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2219)

#2222 checked Give, Retrieve and the Use target prompts and both full-pack exchange prompts in
English and Chinese. The pack stayed beside the focused row, the scroll area cleared the wrapped
footer, and Back from exchange kept the donor pack or stored item. The bounded Use target used
Sarah's Brave Apple. F6 Buy retained its own recipient prompt/price and returned to stock on Esc.
The first observer sampled before asynchronous Continue mounted the field, and two runs compared
the wrong projection representation of map identity. Corrected observer and separate Use routes
exited successfully without game errors.
[#2222 exact candidate and retained failures](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2222) ·
[Pinned preview recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/3a42f0a41d930f72330503afe4d05222baf4ab66/remake/docs/godot/ui-scene-review.md#caravan-service-pages)

**Confirmed, scoped #2552 on the earlier dual-size build.** The initial headless Map26 visit
from (4,36), Up passed through Church and reached Caravan Join, Depot donor and Give with
mounted 36/29 labels under Large text On.
The Caravan root hint region allocated 1,377 units for 89 units of shaped text. The observer also
sent Back once too often. The follow-up started at (11,36), Up, measured two lines in an 89-unit hint
region and passed the phase-by-phase Give Back, preserved packs/custody, returned to walking and
quit. The shared source recipe is pinned with its original input preferences and driver cases.
Human reading comfort, desktop DPI and physical controls remain **Unknown** for this headless
observation.
[#2552 receipt and failure reasons](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2552) ·
[Pinned reading recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/3d16680893c3e8e24935af16a76bd60b9e00aa52/remake/docs/godot/field-and-shop.md#two-role-typography-observation-2457) ·
[Church and Shop reading record](#church-and-shop-reading-size-record-2457) ·
[Current Caravan observation](../verification/field-programs.md#caravan-service-observation)

## Objective and pickup guidance records

These records describe specific selected worlds, builds and controlled boundaries. Find the
current [panel, preference and glint specifications](../godot/objective-guidance.md)
and [verification routes](../verification/field-programs.md#objective-and-pickup-guidance).

### Pre-voyage panel and preference records

[#1706](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1706) introduced the
shared query, preference and pilot panel. The
[#1707 pre-voyage record](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/34244d1ae1a7d33f068b2c0173418893bdd15dff/remake/docs/godot/objective-guidance.md)
covers ordinary New Game and admission at prison and the retained Map58 slot, followed by the
return to the docks and boarding. Its `opening`, `prison` and `voyage` observer uses the
`issue1578-*` guard, and the Map58 route reads the copied `battle07-return` record. The
older Witch and Menu sequences belong to that revision. The modern menu-retains-panel
acceptance superseded the pilot's menu-hides-world and goal-in-command-help expectations.
[#2075](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2075) retired the pilot's
destination circles, labels and coordinates.

The [#1710 compact record](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/7c561e6ea9a175cda95947a24731e5545d41eb10/remake/docs/godot/objective-guidance.md)
used the historical 30-unit body. `compact` checked an admitted opening and longer goal
at 1920×1080 and 2560×1440 in English and Simplified Chinese, with `issue1705-*` isolation,
Off/On and below-minimum recovery. The retained geometry and menu results follow.

**Confirmed** in the bounded #1710 headless English and Simplified Chinese runs. One panel
retained its text across repeated root-menu toggles and Party return, preserved command input
and paused gameplay state, hid for host/Off/recovery and returned when eligible. In those runs, short opening copy measured
345px in English and 242px in Chinese. Longer English and Chinese copy with the custom guide name
wrapped to four lines at 480×209px. At the reached right-edge town checkpoint, commands moved left and the objective moved right
clear of the player. The invitation, house-scene and F612 revisit observers passed. The runs
observed input, state and geometry in the headless renderer. Retained early runs include a cross-pause RNG comparison
failure: free-field ambient steps resume after root Back. The corrected observer compares the full
save payload and seeds while the menu is still paused; it does not discard RNG fields.

The [field guidance and shared footer record](../godot/field-and-shop.md#field-guidance-and-shared-footer-2457)
owns the dual-size #2457 geometry and reading observations. The
[#2570 merge](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2570) fixed the
production body and hint roles. Its [System Menu F10 record](../godot/ui-scene-review.md#fixed-reading-preview-2457)
owns the overflow failure and corrected observation.

**Unknown.** Human usefulness, wording, preferred default and physical-device readability
remain outside the bounded engineering observations. See
[#1578](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1578) and
[#1456](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1456).

### Two-paragraph and Yeel records

[#2188](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2188) confirmed the
English Yeel witness (107 checks), the Simplified Chinese witness starting uncovered (98),
and the read-only Off override (14). All three headless Godot processes exited 0 with
empty error logs. The initial wrapper returned 1 by reading a success status the
launcher had left unset. The corrected launcher set it explicitly and the direct receipt
check passed. One earlier post-battle house start carried F403 and failed to attach the
intended field. The corrected input clears F403.

A controlled default-setup Yeel visit changed the objective after the invitation. The
same live field switched language with a custom companion name intact, and cold Continue
showed 耶尔 on the slot and preserved the localized goal, name and saved progress at
attachment. The [earlier text-only recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/69a9e7ee7a36ab742d53f7ad456c38ed7a1a8439/remake/docs/godot/objective-guidance.md#text-only-observation)
used the retained `derived/issue2035/galam-town-v1` world, the `derived/issue2001/catalogs-v1`
display input and matching pre-voyage battle art. Its `town`, `house`, `revisit`, `save`,
`continue` and `override` describe the old probe routes and selected checkpoints. Use the
[current direct checks](../verification/field-programs.md#objective-panel-and-preferences)
for current input and slot flow.

### Pickup glint records

The retained roles for these fixtures are the Kiwi world and matching scene bindings,
Witch entry, HD opening and Simplified Chinese catalog from the
[#2367-time private candidate selection](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/42276ca61ca516ead3a4344c3009548800a9dab9/remake/docs/windows-local-candidate.md#build-and-run).

The [#2367 acceptance](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2367)
for #2365 recorded 26 school checks each in Original and HD, 39 shrine and 13 cold Continue
checks, exit 0 and clean logs. Native projection put the 5×5 warm star at source-cell
offset (10,4), with 4× screen scaling, a 20×20 mark, and its center 10px from each edge
inside the clip. Fill and center pulsed on a 2.4-second cycle. The school pot remained
visible during the approach around the shelf and cleared at acquisition. Galam's roof hid
the chests. The hold hid the whole star even with its lower tip outside the covering
draw. The school, shrine and tower marks tracked the sampled plane origins.

Early pickup launches failed on the startup override, old Witch sequence or older
bindings. The accepted observer corrected those cases. The tower witness establishes
the drawn and acquired mark in the remake. The earlier player's exact tower state remains
**Unknown**. Separation of uncovered rooms in one shared traversal rectangle and human
visual acceptance remain **Unknown**. [Pickup procedure](../verification/field-programs.md#pickup-observation) ·
[Tower source owner](../application/opening-session-lifecycle.md#tower-exterior-search-admission)

### Post-voyage cabin and Pacalon records (#2436)

The [#2506 rule and managed boundary](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2506)
is accepted at `a5a17f19f77e0b6ef8929f962549506600ff6338`. The [#2524 native follow-up](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2524)
merged at `fcb85614c77c6285a5cc75338b6a47b414d2ca8c`. Those receipts apply to the older selected world ending at
first drought-state Pacalon. The current Battle29 selection supplies a later endpoint.
[Current procedure for the retained cases](../verification/field-programs.md#post-voyage-native-cases)

**Confirmed at #2506.** The first cabin showed the English guide across four lines at the
480px cap and the Simplified Chinese guide across two lines at 422px. Cancelling the Off draft
kept the aid, applying Off hid it, and applying On and Simplified Chinese restored localized copy
in the same visit. The first drought-state Pacalon Town endpoint in English wrapped to five lines
at 480px. The earlier managed Map2 v6 publication and readback restored the position and
recalculated the endpoint with the production reader. The managed v6 slot was 23,074 bytes.
The first native cabin run sampled before the choice return, the late Menu attempt did not
publish a slot, and the initial cold attempt missed Witch message 225.

**Confirmed at #2524.** At the plank caller on Map14 (45,5), text 2261 reached a visible
`ChoiceWait` with choice input ready, no held input and the release barrier clear. The aid was
hidden. Right selected No in both the logical choice and the drawn row. A fresh Confirm returned
control at (45,5) with F257 set and F89 clear. The panel again showed `guidance.help-ship-crew` and
`guidance.bring-plank`. Ordinary Left reached (44,5) with both paragraphs visible. Field,
presentation and localization errors were absent. The system menu's Quit confirmation exited
with code 0 and reported two ObjectDB instances at shutdown.

At first drought-state Pacalon, the initially visible field still
reported `field-visit-action-pending` for the snapshot. The offer admitted Map2 (21,30) Up after
ordinary field service. System Menu → Save → Create published v6 Slot 3 at sequence 1
(22,198 bytes). The saved panel named Pacalon and the on-disk envelope passed its payload checksum.

A new process entered ordinary Witch Continue. It acknowledged 225 before the slot page, selected
Slot 3, then acknowledged 226 and 224 before attaching the field. The restored pose was Map2
(21,30) Up. All flags and the active formation matched the saved record, with F526 set, F530 clear,
Higins in reserve and Ketto (`map-25`) as refuge. The panel recomputed `guidance.explore-pacalon`
and `guidance.pacalon-town-end` for the new session, with the same text as before Save.
Ordinary Up moved to (21,29), still showing
both paragraphs. The slot bytes matched their pre-Continue values. No field, presentation or
localization error was observed. System-menu Quit exited with code 0 and reported two ObjectDB
instances at shutdown.

Earlier observers tried cabin Cancel before verifying the choice input boundary, attempted
Pacalon Menu just after the first visible projection, and waited for cold slots before
acknowledging 225. The first two cabin follow-up processes exited on observer assertions.
`waitingAtInput` describes the held Wait action and is false at ordinary free movement.
`choiceProjection.noAlternate` describes label modulation, while the journey theme shows focus
with its styled marker. The second run drew `› No` before the observer stopped. The first Pacalon
follow-up stopped on a first-frame snapshot check. The managed preflight read action pending,
then sprite pending, then eligibility at the same pose. It encoded the record in memory only.
The successful native Save process reached the saved panel and wrote Slot 3 before its observer
exited 1 trying to read Slot 1. The probe now discovers the single published numbered file.
Player-directed visual acceptance remains **Unknown**.

#### Recorded cabin and Pacalon inputs

The retained Pacalon endpoint and its matched world, scene, entry and display inputs
were selected for the two endpoint cases. See the [accepted #2524 recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/fcb85614c77c6285a5cc75338b6a47b414d2ca8c/remake/docs/godot/objective-guidance.md#native-reproduction).
The controlled starts used `entity-0`, speed 32, the opening reader's source-initialized
allies and custody, 60 gold, source text settings and seed inputs 305441741/305397760.
For the Pacalon refuge use the
[checkout-local Debug helper override](../verification/field-programs.md#retain-a-controlled-refuge-for-the-observation).

| Case | Controlled input and boundary |
| --- | --- |
| `post-cabin` | Map14 (40,8) Left (2). Flags 0–5, 32–37, 384, 501–507, 600–605, 607–612, 700, 703. F703 skips the unrelated explicit-init caller. Walk the [plank route](../application/map14-plank-deck.md#play-and-review), select No only after choice input is ready and released, and read the returned field panel. |
| `post-save` | Map2 (21,30) Up (1), `egressMap: "map-25"`. Joined 0–5, 7, 9–11, 13, 14, 18, 19. Add 32 to the first twelve joined IDs for the active flags. Also set 65, 70, 384, 399, 507–513, 515–526, 700–703, 705–710, 715–716, 725, 727–729, 732, 781, 783–787, 799, 801–806. Wait for the field and production snapshot offer, then select Save, Create a new save and confirm. Verify v6 and Return. |
| `post-continue` | No checkpoint. Start a new process at ordinary entry with the slot from `post-save`. After the Witch greeting and Continue selection, acknowledge 225 before waiting for the slot page. Select the published slot and acknowledge 226 then 224. Read the attached map, pose, flags, active formation, refuge and both guidance paragraphs. Send one Up and choose Quit. |

### Wooden Panel naming receipt (#2483)

**Confirmed — candidate derivation and admission.** The [#2526 candidate](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2526)
changed exactly `name.item/112` in `campaign-zh-cn-elven-village-v1`, from 木板 to 木质面板.
The production `DisplayCatalogReader` admitted both against the then-selected 27-encounter
world, with 2,383 messages, 204 names and zero diagnostics each. The exact byte comparison
preserved all messages and their order, including 60000–60003 and the #2407 and #2514
additions. Separate script IDs 2248, 2254, 2260–2262, 2265 and 2266 describe the shipboard plank
and retain 木板. The three modern Ribble guidance rows use 木质面板. See
[candidate derivation](../verification/field-programs.md#localized-wooden-panel-candidate) and
[fixed names in Modern guidance](../application/localization-design.md#fixed-names-in-modern-guidance).

**Confirmed — publication at `470ae623`.** [#2527](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2527)
published and selected the independently reproduced, byte-identical
`campaign-zh-cn-item-purpose-v1` catalog. It passed production reader admission against
`field-search-v1` with the same counts and no diagnostics. The published file held 238,028
independent bytes. The 12 Debug bindings and 200 Windows input keys resolved with only the
display payload changed. The 2,855-row role-relative metadata projection and the gameplay,
opening and entry selections stayed the same. Selecting the retained predecessor as rollback
would restore 木板 while updated UI guidance still used 木质面板. See the
[pinned publication note](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/470ae6232e62124a9b3920795388b50c63e77af2/remake/docs/godot/ui-design-language.md#selected-item-purpose-display-revision)
and the [live release selection](../content/metadata/selection.json) for subsequent revisions.
The publication inherited the native evidence of the candidate. Its own checks covered
content admission and selection. Windows export and player-install behavior were outside
that publication check.

### Item-purpose reader observations (#2483)

**Confirmed for the controlled candidate in Godot 4.7.2 Mono.** The
[#2526 observations](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2526) used ordinary
Member → Items input after explicit field seed admission, before either story item was used.
The earlier 30/36 size modes ran in English and Simplified Chinese. Ribble showed agreement
between the objective and inventory name and instruction, with weapon, recovery and empty
slots as controls (16 item and four objective readings). Desktop showed all five promotion
class pairs and the Church level requirement, including Silver Tank with a different-class
holder. Its Cotton Balloon reading named the next action in each locale (24 item and four
objective readings). Final Desktop bodies used at most 165px of the existing 196px region
with zero scroll. Both routes returned to ordinary control with the same packs, flags and gold.

- The first two Ribble attempts stopped at the menu because Escape was shared with System Menu.
  The third used the installed gameplay Cancel and passed.
- The first Desktop run found 221px of wrapped Large Text in the 196px reader. Shortened
  promotion and English Cotton Balloon text fit in the follow-up. Ordinary System Menu → Quit
  exited 0 with two ObjectDB instances reported. Their identity and cause remain **Unknown**.
- The initial local engine run reported 3,419 passed, 50 skipped and five new promotion cases
  rejected during fixture admission. The class-switch fixture still equipped the old weapon.
  All nine focused query cases passed after that fixture was corrected.

The [versioned method](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/470ae6232e62124a9b3920795388b50c63e77af2/remake/docs/godot/ui-design-language.md#observe-the-selected-item-pages)
retains the earlier controls and content boundary. Current
[item verification](../verification/field-programs.md#selected-item-description-verification)
uses the fixed reading roles. Desktop window-manager behavior, physical input and human reading
comfort remained **Unknown** for the headless record.

### Northern guidance record (#2559)

[#2559](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2559) merged at
`f0a19172457e3c7eb267d756de621adda4c11e26`. Targeted managed checks, selected Battle29
reader preflight, Release adapter compile and bilingual keys/signatures passed. The native
observations used a controlled predecessor in the formal Battle29 selection.
[Northern fixtures and procedure](../verification/field-programs.md#northern-guidance-verification)

**Confirmed in the remake:** Tristan's east-bank entrance changed the goal after one
ordinary Up. The mounted panel used English, hid while Settings owned input, and refreshed
both paragraphs in Simplified Chinese after Apply. The western stair changed the next step
in the same Map35 visit. At the shrine, actual door dialogue 2731–2759 hid the panel.
After F801 and F840 were set, free control returned at (14,13) with the localized exterior
boundary and the southern way back.

A separate controlled open-door start took the actual southern exit to Map35 (15,23).
System Menu Save published slot 3, format 6, sequence 1 (16,598 bytes). The production
reader and restorer independently accepted that record and retained the Tristan refuge.
Fresh native Continue selected the same numbered row, restored the pose, flags and
refuge, and recomputed identical Simplified Chinese objective and next-step text in a new
session. Ordinary Down reached (15,24) and left the slot bytes intact.

The door witness originally attempted to save immediately at (14,13). It captured the
complete door and guidance change, then found Save disabled after opening the system menu.
The empty-directory scan also reported an error. The reason for the disabled action was
not captured. The first cold observer reached the correct slot page but stopped before
selection because it counted the product's two empty rows as publications. The corrected
observer selects the actual published slot by its localized number. Both completed failures
were retained. The six bounded native starts took at most 83.6 seconds and peaked at
3,166,797,824 bytes per process. Cold exit retains the existing two ObjectDB warnings
tracked by [#1716](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716).

**Unknown.** The door Save refusal cause, player comprehension and original natural traversal
remain unresolved. The successful save was after the south return.

## Held movement through a source zone

Historical `#1776` keyboard observation on pinned SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6` (`s3_zoneevents_609.asm`, `Map3_261_ZoneEvent1`, x=2
wildcard checking Jaha join flag): tested at 60 Hz via ignored `./local/issue1776/run.ps1`
(`joined`, `unjoined`, `transfer`) on two unedited copies of Map3 F609 slot 2:
- Baseline `12852dea` dropped held Down after one Move `(2,27) -> (2,28)`; fixed host shared the
  zone finish and second Move in one process frame (`(2,29)`), turned Left on mid-arrival direction
  swap (`(1,28)`), relinquished held Left during unjoined Jaha recruitment (`F402` set / `F66`
  clear), and disarmed held Left across the west-gate Battle02 handoff on Map66 (`(13,13)` held for
  95 frames until release + fresh Right).
- Retained initial checkout-local save-root failure and teardown ObjectDB warnings (**Unknown**).
  Current engine rule check: `ZoneArrivalCarriesTheMoveOnlyForADirectReturn` in
  `ExplorationSessionTests`.

## Successful-step continuity (#1585)

Historical `#1585` bounded observations comparing accepted `12c6d4ac` vs. changed adapter via
`engine_exploration_control_observation.gd` (`SF2_CONTROL_CASE=cadence` / `cadence-baseline` /
`cadence-focus`, `--max-fps 60`, `local/issue1585/{baseline04,baseline32-09,late08,speed32-10,focus11,final13,final32-14}`):
- Speed 96 (`harbor-arrival.json`): completion -> next submit dropped `199.815 / 66.656 / 66.472 ms`
  -> `1.259 / 1.113 / 1.197 ms` (5/5 service ticks, same logical tick and process frame).
- Speed 32 (prelaunch copy): `64.908 / 17.067 / 17.330 ms` -> `1.328 / 1.284 / 1.262 ms` (13/13
  service ticks).
- Retained local startup/window-size, input-delivery ordering, and old Yes-selection observer
  failures. Note `cadence` sends raw `KEY_F10` (pre-`#2287` default Menu); original cadence and
  subjective feel remain **Unknown** (`#1456`).

## Replaceable Story Observation

Historical `#678` native pair (`engine_story_rule_observation.gd` on `story-rule-demo-a.json` and
`story-rule-demo-b.json`, `local/issue678/native/a-NN`, `b-NN`, ~20 KiB inputs / ~212 KiB reports)
required temporarily editing `ForGame()` to `RuleCompositions.AuthoredStory()`, rebuilding Debug,
and restoring `ForGame() => Sf2()` afterward; the base observer also does not set `1920×1080`
under `--headless`. Confirmed both branch paths (`repeat` / `first-visit-b`), nested 30-service
pause, return, and West movement; preserved initial float-vs-int membership/caller and timer-PC
observer failures. Current engine checks (`StoryPolicyReplacementTests` and
`BattleOutcomeProgramTests`) remain active in
[`../verification/field-programs.md#ordinary-field-action-and-warp-service`](../verification/field-programs.md#ordinary-field-action-and-warp-service).

## Warp Visible Return, Motion Phase, Control Handoff & Source Idle/Caller Records

Historical `#534` slices using `engine_input_accessibility_observation.gd` (`960×640`) and
slice-local wrappers under `local/issue534/`:

- **Ordinary warp visible return (`#ordinary-warp-visible-return`, PR564 `2f24f28b`):**
  `warp-transition-private` / `-reduced` and authored `warp-transition*` cases confirmed finite
  `FullFadeWait` (periods 1/3/6, `selected_map_palette_bindings`, `fadeInB`/`fadeOutB`/
  `slowFadeInB`/`slowFadeOutB`, Preserve vs. Rebuild, black failure text, and hide/pause/focus
  transfer) with identical normal/reduced entity/flag/RNG trajectories. Retained first-warp
  `75DA` vs. `C632`, JOIN timeout, index-29 occupancy, and H4 5,340/2/40 records.
- **First-warp Motion phase observation (`#first-warp-motion-phase-observation`, accepted base `5232a176`, PR568):**
  `local/issue534/warp-phase-observation/{run.py,readback.py}` verified 97 identical ordered
  observations across 85 result records (excluding `entity-sprite-ready` interleaving at event 4,
  initial stricter equality assertion failure preserved) and exposed 25 first-return 19-field/20-slot
  differences against `local/issue534/warp-field-return-source/prepared-review/runtime/observer.observed.json`.
- **Ordinary source-population control handoff (`#ordinary-source-population-control-handoff`):**
  `local/issue534/field-control-handoff/{run.py,readback.py}` confirmed `ProgramRunner` ->
  `EntityActionRunner` player `flagsA E0 -> EF` at tick 65 / `F01B` (reducing 25 -> 24 original
  readback diffs). Preserved initial `behavior-01` 30 PASS / 1 FAIL (missing `ClosedPortraitWindow`
  fixture) and committed planner 657 PASS / 1 FAIL / 30 SKIP
  (`SourceDoorChecksEntityObstructionBeforeCopyAndTraversal` corrected to require obstruction).
- **Source idle and caller verification (`#source-idle-and-caller-verification`):**
  `local/issue534/idle-callers/{run.py,read-native.py}` compared candidate world (6 maps / 158
  programs / 118 source entries) against accepted `8095ce6b634038a094be4fa663e084b431345b4a`
  (plus PR556 `f8238978` and PR564 `2f24f28b` deltas: 96 motion installs + 137 jump/idle tails) and
  ran one `engine_h4_observation.gd` 3-step prefix (`native-01`, 169 result signals / 205 events,
  tick 142 / `75DA`, `entity-128` cursor 0 / wait 30 / timer 1). Preserved `behavior-01` 42 PASS /
  2 FAIL and initial three-way/cursor-type readback failures.

## Explicit Field Wait (Superseded UX), Plain-Text Wait & W1 Records

- **Explicit field-input gameplay Wait (`#explicit-field-input-gameplay-wait`, `#retained-explicit-wait-host-observation-superseded-ordinary-ux`):**
  Pre-cutover host bound `WaitAtInput` to `V / Pad RightStick` (60 Hz monotonic 16,667 µs deadline,
  releasing paused NPCs mid-motion). Observed via `engine_input_accessibility_observation.gd`
  `field-wait-{keyboard,gamepad,remapped-keyboard,remapped-gamepad,remapped-axis-gamepad}` (with
  `SF2_INPUT_VARIANT=random|collision` and `semantic-four-waits` checkpoint across 120/30 FPS).
  Later superseded in ordinary play by automatic 60 Hz `ExplorationClock`
  (`engine_ordinary_time_observation.gd`, which itself uses pre-`#2287` `KEY_F10`); do not rerun
  `field-wait-*` as acceptance of automatic field time.
- **Plain text-input gameplay Wait (`#plain-text-input-gameplay-wait`):**
  `text-wait-{keyboard,remapped-gamepad,remapped-keyboard}` on lowered `cs_51614` (`close-portrait`,
  `close-text`, `wait-ticks(10)`) and Map3 sprites 2/30 verified `WaitForText(token)` matching
  `semantic-four-waits` across 120/30 FPS, instant/adjustable, and `collision` variants. Preserved
  earlier focus-unavailable runs (exit 2), `#531`/`#549` failures, and hardware driver Unknowns.
- **W1 entity-event input (`#w1-entity-event-input`):**
  `w1-private-{instant,normal,adjusted}` (`local/issue534/w1-implementation/native-10..16`) verified
  text 483 W1 (`F602` clear, Closed portrait, sprite 195 no portrait) entering at `75DA0000` and
  returning `FC190000`/`FC` (0 polls), `CD4C0000`/`CD` (1 poll), `878E0000`/`87` (3 polls), with
  20 vs. 40 cps equal-entry/return states; instant vs. adjustable legacy prefix entry differed at
  tick 142 vs. 145 (**Unknown** whole-route equivalence). Preserved `engine-01`/`engine-02`
  (183/4), `native-01`/`native-05` failures, and 6-instance ObjectDB exit warnings (**Unknown**).

## Bound Opening Text, Portrait, Zone Caller, Camera & Nod Records

Historical `#534` continuous Map3 bound-profile milestones on `engine_input_accessibility_observation.gd`
(`960×640`, fixed 60 FPS, explicit Wait/Ack per W boundary):

- **Bound opening field-text (`#bound-opening-field-text-observation`):**
  `opening-private-{instant,adjusted,adjusted-reveal,instant-suppressed}` (`native-05/06/07`,
  `native-09`) matched 17 boundaries (ready ticks 233/292/409, return 432 with `F601` / `C0BF0000`
  copy `D2`; suppressed close `549 -> 558`). Authored `field-projection-{adjusted,instant}`
  (`projection-after-01/02`) confirmed `{LEADER}` -> `Name{W2}` retention across `ViewWait`/
  `TickWait`/`TextCloseWait` (preserving pre-fix `projection-before-06` and ObjectDB warning).
- **Bound portrait entity-event (`#bound-portrait-entity-event-observation`):**
  `local/issue534/portrait-event/prepare.py` (25 script ends, 25 calls, 36 portrait mappings);
  `portrait-event-private-{instant,adjusted,adjusted-reveal}` (`native-06/07/08`) matched 1,423
  settled states through Sarah return (`EDCD0000`, copy `95`, `(41,7)`, `F256`, texts
  510/511/483/512/481; audio 65/67/65). Creation fix verified tick 1205 `typewriting=false`,
  1215 typing enabled, 1216 first glyph mouth 5, 1221 first draw `749B0000 -> EBE60000`. Preserved
  pre-fix `native-03/04/05`, `native-01/02`, `engine-behavior-02` (45/1), `review-correction-red`,
  `frame-sampling-comparison-failure`, and prior `normal-verify-01` missing local provenance after
  148 Python checks.
- **Source zone caller (`#source-zone-caller-observation`):**
  `local/issue534/zone-caller/{prepare.py,run-native.py}` (14 zone/init records);
  `portrait-event-zone-private-*` (`native-01/02/03`) matched 1,674 settled states through Astral
  introduction return (tick 1673 / `A9240000` copy `A9`, `(58,13)`, flags `[0,32,256,601]`, audio
  `65->67->65->65->65`). Preserved `behavior-01` 205 PASS / 2 FAIL.
- **Source-bound camera (`#source-bound-camera-observation`):**
  `local/issue534/camera-lifecycle/{run-native.py,compare-native.py,check-teacher.py}`
  (`final-native-01/02/03`) matched 5,096 settled ticks to text 531 W1 (`cs-5149a[127]`, tick 5095,
  `6CF70000` copy `BB`, B `(912,168)->(912,144)`, A `(912,936)->(912,912)`). Verified teacher
  `entity-142` wall occlusion at text 525 (pass 21 sprite vs. pass 22 block 120: 362 opaque wall
  pixels covering all nontransparent sprite pixels, 214 transparent pixels unpainted; float32 edge
  culling fixed `comparison-failure.json`). Preserved `behavior-02`, `native-02` (5,000-render
  guard), `native-02-correction` (`focused=false`), and initial teacher-checker failures.
- **Source-bound nod (`#source-bound-nod-observation`):**
  `local/issue534/nod-lifecycle/{run-native.py,compare-native.py}` (`native-01/02/03`) matched
  3,485 settled states to text 521 W1 (tick 3484 / `92610000` copy `56`; two 40-service nods at
  3294–3334 and 3334–3374 on `entity-143`/sprite 206). Preserved `comparison-failure.json`
  (natural-only speech receipts under `#517`) and `behavior-01/02/03` setup failures.

## Consumer Boundary, Choice, Raw Text & Modern Finite-Music Records

- **Consolidated field consumer boundary (`#consolidated-field-consumer-boundary-observation`):**
  `local/issue534/consumer-boundary-observation-01/run.py` and
  `local/issue534/field-consumer-observation-01/{run.py,readback.py}` verified `fieldLabel`
  (Open Sans SemiBold size 16), `EntityWaitRelease` predicate-time idle at `cs-5145c` cursor 13,
  synchronous `revealAudioPairs` (`startSequence 2`), `presentation-completion-before-submit`, and
  generic shiver/mosaic/fade draw operands (`window-01`).
- **Source-bound choice (`#source-bound-choice-observation`, initial head `2b7a7542`):**
  `portrait-event-zone-nod-camera-choice-{yes,no}-private-*` verified 6 continuous runs (Yes to
  text 536 W1 tick 5324 / `55350000` copy `EF`; No to field return tick 5385 / `61880000` copy
  `14`; 6× teacher alpha checks). Post-review shared-window 6th-service fix re-verified
  `local/issue534/choice-lifecycle/window-fix-review/native-yes-instant` (5,325 states, 1189–1196
  portrait pending-fix lifecycle, 50 sound starts). Preserved 4 failing initial engine cases,
  Yes observer-guard timeout at tick 3828, and No missing menu-draw failure.
- **Raw field text (`#raw-field-text-observation`):**
  `portrait-event-zone-nod-camera-choice-yes-private-{instant,reveal}-raw-text` matched 5,475
  logical states (raw text 447 at 5352–5474) stopping at expected `UnsupportedCapability` /
  `field-music-progress-unbound` at `cs-51614[22]` (`fullJoinComplete=false`). Preserved 263-case
  out-of-range font-width fixture failure and initial GDScript/startup failures.
- **Modern finite music (`#modern-finite-music-observation`):**
  Added `modernEndStep: 505` to command 19's finite audio row; `*-modern-music` /
  `adjustable-modern-music*` verified JOIN playback start -> `Finished` -> prior-cue restart and
  field return (`F600`/`F66`/`F603`, joined `[0,1,2]`, active `[0,1]`, reserve `[2]`). Does not
  cut over or pass the retired H4 comparator.

## Bound Map Init, Parallax, Before-Battle, Tracking, White Palette, Entry & Victory Records

Historical `#534` continuation slices extending the same `engine_input_accessibility_observation.gd`
chain through Battle01 victory and field return:

- **Bound map initialization (`#bound-map-initialization-observation`):** Added `[19, 20]` palette
  bindings via `selected_map_palette_bindings`; `*-modern-music-map-init*` verified `F604`/`F605`,
  palace init, `source255`, narration 2192 (null speaker, no speech), and Map19 field return.
- **Bound field parallax (`#bound-field-parallax-observation`):** Added `[21, 40]` palette
  bindings; `*-modern-music-field-parallax*` verified Astral refusal/acceptance, guard sprite
  completion before `F401`/`F256`, independent A/B parallax, and 45/46 inputs stopping at
  `Map40 (14,13)`.
- **Bound before-battle windows (`#bound-before-battle-windows-observation`):** Recompiled `bbcs_01`
  (explicit null detach + `wait-ticks: 1` after scene-map) + Map57 palette binding;
  `local/issue534/before-battle-windows/run-native-post-load.py` (`native-03`, `native-04`,
  `native-05`: `TickWait` at 13096 with 3 old entities, `EntitySetSpriteWait` at 13097 with 11
  replacement entities, 2292 W2 -> 2293 W1) plus authored `run-authored-scene.py` (layer 0/255
  retained player outside target area). Preserved initial CI 848 PASS / 1 FAIL / 30 SKIP.
- **Bound physical camera tracking (`#bound-physical-camera-tracking-observation`):**
  `local/issue534/bound-camera-tracking/run-native.py` (`native-01`) reached tracking, 2294–2296 W1,
  and expected `full-black-fade-binding` stop (719 tracked draws / 7,909 actor projections); raw
  probe exited 1 on two observer assertion bugs (preserved FAIL; semantic readback approved by
  main-gate; corrected probe not re-executed).
- **Bound white palette (`#bound-white-palette-observation`):**
  `*-before-battle-white` (6 finite white services to Chester 2297 W1) and authored
  `palette-mixed-warp-transition` / `remapped-reduced` (`local/issue534/bound-white-palette/`).
- **Bound before-body & battle entry (`#bound-before-body-and-battle-entry-observation`, PR587):**
  `local/issue534/bound-battle-entry/run-native.py` (`ordinary-normal-02`: 1,569 samples, 1 mosaic +
  5 shivers, hidden mosaic pause at tick 14931, loader tick 15929, Battle01 first Movement ->
  Confirm -> Cancel). Preserved `ordinary-normal-01` (6 post-handoff draw-hook script errors —
  not clean acceptance) and CS1501/NullReference/CS1503 test failures.
- **Bound victory and return (`#bound-victory-and-return-observation`):**
  `*-before-battle-white-entry-victory` (`local/issue534/bound-victory-return/`) with
  `SF2_PRIVATE_BATTLE_SCENE_CONTENT` (healing + `fieldDeath`) completed Battle01 victory through
  after-program, nested map init, and returned field Move (preserving allowed TAB `IllegalCommand/
  target-range` browse invariant).

## Early Opening, Castle, Battle01 & Layout Reproduction Records

Historical `#1047`/early-host scripts lacking `1920×1080` headless sizing or using `960×640`:
- `engine_map3_opening_observation.gd` (`map3-opening`, `map3-decline` on `map3-opening-start.json`
  and `tests/fixtures/h3/map3-battle01-natural-route-v1.json`), `engine_castle_tower_observation.gd`
  (`.castle.json`), `engine_battle01_admission_observation.gd` (`960×640`, `.admission.json`), and
  `engine_battle01_outcome_observation.gd` (`victory`/`defeat`, `.outcome.json`, reading R4a static
  spine `sf2-map3-battle01-victory-return-static-v1`).
- `engine_private_exploration_observation.gd` (`map21-guard`, missing-presentation, and
  `map-layout` via `SF2_LAYOUT_OPERANDS` / `SF2_LAYOUT_CASES` on Map3 door/roof `(4,7)` and flag
  506 `(28,24)`).

## Battle01 through Battle02 — Historical Preparation, Audio Captures & Candidate Records

Historical `#1045` candidate pipeline and original audio provenance (ROM 2,097,152 B SHA256
`9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`, pinned SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`, asset manifest
`C3951D26CE7E05996584A959AC9177A79DC6FF933F249B3766651B337A36326E`):

- **Preparation (`#prepare-the-selected-inputs`):** `sf2tool.remake_exploration_battles` (Battle02
  placement ROM `1782646–1782772`, terrain `1758304–1758636`), `remake_battle_scene_content --battle 2`
  + `--field-death-base`, `remake_audio`, `remake_authored_audio` (defeat), and
  `remake_exploration_content` (`battle01-to-battle02-programs.json`) -> 7 maps, 259 programs, 152
  source entries, 127,596,681 B (<128 MiB).
- **Audio selection & BizHawk 2.11.1 capture provenance (`#audio-selection-and-evidence-boundary`):**
  Completed finite captures (`bdddf4a58aa1a022afb11dc73294a81a5aa7bbd5`, stereo 44,100 Hz PCM16,
  3,532,592 B each; acquisition closed):
  - `110/CC` `A22792215FE6E761CA9411A9582765B6CD543A25E488CECD924D3103186E3650` (`179579–207649`, ch 9 `1DDD–1DF7`)
  - `111/CC` `BDF10A4750353F11136A5DA3FD8AEB7C3CDD9827E18D82C1EFECAE4168AD99DB` (`179621–221372`, ch 11 `1E01–1E2E`)
  - `89/BD` `9DF9A449C255165758DDB50910D0BF4F464A8AF52F0FCA9079A59E8E75B0A017` (`179476–208779`, ch 9 `1888–1893`)
  - `65/CC` `CB4FAFE48954E3CF4E9B2F3E05B955B5F9679207190C472A4A6405DDCC0EBEA3` (`179615–193010`, ch 11 `1634–164D`)
  - `67/CC` `E4C2720E35457AC4E290D1D6C1951280CB04C629EEF15D03296EE7C42D4A07EB` (`179512–205096`, ch 8 `168A–16A9`)
  - `74/CC` `C4DC3CB1F08653ECBB58DF0A4BD7198E7ED411894A36C95117C2638BD8C34200` (`179621–187345`, ch 8 `17AA–17B5`)
  - `65/C2` `A2EF2C47D13C051065C8A2118EE722EB2661E399CF446AD7C83813CA3A5666C4` (`179307–194659`)
  - `67/C2` `FB98273D3AF7FBF12F9EEECE003E94CE2E945854A868571562EDA4D50FF5693F` (`179229–209035`)
  - **MainTheme1 loop (**Inferred**):** 25,792,196 B SHA256 `3CCF76BDBD8C62B60985311B33DCD30C41135893E58211104A143B0FA40098A4`
    (source `983430–4870549`, runtime loop `358968–3887119`, 80.003424 s; original loop phase **Unknown**).
  - **Project-authored defeat cue:** retained from `8a581a82e297ea2947cc9837e661752163d2806d`
    (196/233.08/293.66 Hz, 2 s mono 22,050 Hz, 88,244 B, SHA256
    `C4EDFEF0D2B61BA3E521209963AB316106E7785347D8BE0AEF5B644290BA1A75`).
- **Compiler lowering deltas (`dee915fd` -> `f2482729`):** `cs_51406`/`cs_51614` explicit join text
  447 (32 -> 31 instructions, matching `mapscriptengine_2.asm:csc08_joinForce`) and `cs_51454`
  `moveNextToPlayer` lowering (2 -> 5 instructions). Historical H4 reports keep their original
  Git/compiler identity.
- **Native route (`engine_battle01_to_battle02_observation.gd`, `960×640`) & retained results (`#retained-candidate-results-and-open-acceptance`):**
  Confirmed Map57 `(5,12)` -> Battle01 victory -> `F609`/`F610` -> Jaha `F3`/`F35`/`F402` ->
  Battle02 (`map66` 22×18, 4 allies / 6 enemies, `route21` after ordered-AI `route20` timeout fix).
  Preserved initial 1,085 PASS / 16 FAIL engine run, CI 1,107/2/30 (`StartAiControl`), `report18`
  stale string, `report19`/`defeat02`/`startup01` ObjectDB warnings, and 4 private comparison gaps
  (`map3-opening-start.json` missing display, >128 MiB reserialized negative fixtures,
  `Encounters.Values.Single()` assumptions, admitted `activationWord`).

## Battle02 Outcomes, EGRESS, Angel Wing & Yeel through Battle03 Records

All five native probes below resize to `960×640` (superseded by `WindowSupportHost` 1600×900 floor);
their focused engine test filters remain active in
[`../verification/field-programs.md#ordinary-field-action-and-warp-service`](../verification/field-programs.md#ordinary-field-action-and-warp-service):

- **Battle02 outcomes & retry (`#battle02-outcomes-and-retry`):** `battle02-outcome-{programs,start,party}.json`
  (world 127,597,616 B) + `engine_battle02_outcome_observation.gd` (`win` -> Map66 movement;
  `defeat` -> Map3 recovery, church `(32,15)`, west exit -> fresh Battle02).
- **Battle02 EGRESS (`#battle02-egress-and-walking-retry`, `#1341`):** `engine-battle02-egress-start.json`
  + `battle02-outcome-party.json` (MP 8 vs. MP 7 copy) + `engine_battle02_egress_observation.gd`
  (`success` / `mp7`, ~8 s pilot).
- **Battle02 Angel Wing (`#battle02-angel-wing-and-walking-retry`, `#1343`):**
  `engine-battle02-angel-wing-start.json` + `battle02-angel-wing-party.json` (Chester `[184,4,4,0]`
  -> `[184,4,0,127]`, MP 0) + `engine_battle02_angel_wing_observation.gd` (`SF2_BATTLEFIELD_CASE=battle02`).
- **Yeel guide through Battle03 (`#yeel-guide-through-battle03`):** `yeel-to-battle03-{programs,start,party}.json`
  (world 94,006,868 B, peak 760,791,040 B) + authored encounter cue `109/C2` (240 ms, 10,628 B WAV,
  SHA256 `5C17BAB560827640F07979795DEB495F4D7B6EE699BF4A625340F0B4E311DB06`) +
  `engine_yeel_to_battle03_observation.gd` (`guide`/`skip`, reduced-flash check) +
  `engine_battle03_sleep_observation.gd` (independent HP 200 party copy; sample wake in round 6).
  Preserved 1 unlock-consumption regression fixed in `Battle01ToBattle02Tests` and `#1047`'s 12
  unresolved comparisons.

## Private Opening-World Chinese Text (#1491) & Ordinary-Defeat Legacy Display (#1492)

Owning contract: [Localization Design](../application/localization-design.md#m3-private-opening-world-chinese-text).
- **`#1491` (209 private source-backed rows):** Verified via task-local `local/issue1491/{catalog.ps1,review-record.py,run-native.ps1}`
  (`local/issue1441/inputs.ps1`, `local/issue1471/field-01`). `school03` (29 Chinese windows,
  `Nova7`, Map3 `(43,10)` flags 66/603) exited 2 due to float-vs-int `Array.has` observer bug
  (preserved FAIL; `school03-record-review.json` checked recorded integer flags); `battle04` exited
  0 (~5 s, 0.91 GiB, rows 2292–2294) with 2-instance ObjectDB warning (**Unknown**). Preserved
  private-configured engine gate 1,801 PASS / 6 FAIL / 1 SKIP (unrelated to `DisplayCatalogReader`).
- **`#1492` (row 363 `GameText.Dialogue`):** Verified via `local/issue1492/{direct.ps1,run-native.ps1}`
  (zh-CN, EN, missing/invalid/unavailable fallbacks, `retained` CLEAR + `WaitForTextInput`, authored
  `leader-cleanup`; ~2 s, <0.82 GiB, 2/4-instance ObjectDB warnings on some source-body runs).
  Preserved initial observer/setup/signal-duplication failures in `local/issue1492/HANDOFF.md`.

## Scene Visible Area — Historical `#1589` Private Records

Active authored clip check and `#2414` Battle08 widescreen route live in
[`../verification/field-programs.md#scene-visible-area-observation`](../verification/field-programs.md#scene-visible-area-observation).
- `#1589` private cases (`SF2_VISIBILITY_CASE=school-trigger` and `transition` in
  `engine_scene_visibility_observation.gd`) used hand-edited `map3-sarah-start.json` (`(43,11)`
  / `(45,7)`, `display` from `map3-opening-start.json`, `KEY_Z` choice) to verify Map3 `cs_5149A`
  text 525 clip `(0,0,1728,1080)` stopping at `X50` (108 high-priority foreground draws) and room
  warp `X51–61/Y10–19` clip `(432,60,1056,960)`. Preserved `local/issue1589/HANDOFF.md` failures
  (headless 64×64, unbound program entry, missing `display`, rejected layer 1, low-priority-only
  foreground assertion) and 4-instance ObjectDB exit warning on `transition` (**Unknown**).

## Held Exploration Rate (#1619 A — Historical Pre-`#2287` Record)

Current hold-speed (`1.5×`–`3×`) verification lives in
[`../verification/host.md#hold-speed-preference-2168`](../verification/host.md#hold-speed-preference-2168)
(`engine_hold_speed_observation.gd`).
- `#1619 A` used `engine_field_rate_observation.gd` (hardcoding pre-`#2287` `KEY_F10` for
  `SystemMenuView` and `StartPreVoyageLocalizationObservation`) via ignored `local/issue1619/run.ps1`,
  `local/issue1666/inputs.ps1`, and `local/issue1669/select-content.ps1`. Confirmed 6 clock runs
  (30/60/120 FPS × 1×/1.5× agreeing at tick 60, main seed `3669142477 -> 3734744013`; wall times
  `0.969/0.674 s`, `0.988/0.678 s`, `0.956/0.666 s`), `continue-04`, `automatic-01`, `remapped-01`,
  `focus-02`, `transfer-01`, `stall-01` (<=4/callback), and `battle-02`. Preserved 18 pilot runs
  including `continue-01/02/03` (`continue-02` exit 0 with `SCRIPT ERROR` — **not PASS**),
  `focus-01`, `battle-01`, CS0136/CS0833 compiler failures, and 2/4-instance ObjectDB teardown
  warnings (**Unknown**).
