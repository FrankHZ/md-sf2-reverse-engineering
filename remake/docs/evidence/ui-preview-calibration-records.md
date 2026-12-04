# UI Preview and Reading Calibration — Historical Records

These records were moved from the UI specifications without changing their observed results,
completed failures or Unknowns. They describe their recorded builds, not current acceptance or
a new requirement to rerun the samples. The [shared language](../godot/ui-design-language.md)
and [scene index](../godot/ui-scene-review.md) own current behavior and navigation.

### Fixed reading preview (#2457)

Use the [production preview](../../game/probes/previews/README.md#run-from-the-repository-root)
with the current registered entry bank and catalog for F1. The F8 long roster uses the
[14-member authored variation](../godot/battle-ui-composition.md#reproduce-the-shared-roster). At an
actual 1600×900 Windows client and 192 DPI, F10 mounted the 36-unit Settings action, 29-unit
System instructions and 36/29 Settings labels. F5 and F8 mounted 36-unit names and 29-unit
footers. The 64-character battle name showed two complete lines, and four 36-unit inventory
rows fit their pack without overlapping. Back retired the Member page and returned to Movement.
The first preview exited 1 because the launch omitted the entry selection. With the registered
entry selected, F1 showed Start at 36 and Confirm opened the Witch body and hint at 36/29.

**Earlier clipping.** The same native F10 sample mounted a visible System panel at
(560, −241), 800×1562 in the 1920×1080 production viewport. Its 29-unit hint occupied
(574, 1220), 772×89 on the first four renderer pre-draw samples and after layout settled.
The System reading area expanded to 1380 units and its scroll bar was hidden. Settings and
Back remained reachable in the observed route. The follow-up exited 1 on the five System
containment checks. The point at which clipping began is **Unknown** because this launch
has no exact geometry receipt from the earlier On build.

**Confirmed correction.** An offline mount trace found vertical scrolling already set to Auto.
The 29-unit hint wrapped into 32 lines at its initial width of one unit. Its temporary minimum
raised the panel to 1562 units. After the hint rewrapped, the panel minimum fell to 182 while
the manually sized panel stayed at 1562. System now uses the same centering container as
Settings. The container lays out the panel again when the hint minimum falls.

On native Windows at 192 DPI, the F10 panel stayed at (560, 80), 800×920 in a 1920×1080
production viewport. The title, 692-unit reading region and 135-unit footer fit on the first
render and after layout settled at 1600×900 and following the open-menu resize to 2560×1440.
The observer read both complete refusal labels using the wheel and mapped directions.
Each reason used six lines in Simplified Chinese and nine in English. Keyboard selection
scrolled the current button into view. A click on a clipped part of Quit had no effect.
A visible Settings click, Back and ordinary Quit followed the production route. All 39
checks passed. Godot reported two ObjectDB instances at shutdown. Their identity is
**Unknown**. [Native System Menu overflow method](../verification/host.md#native-system-menu-overflow-2457)

### UI size calibration

The archived demo compared Standard and Larger using U in the sampled build. These figures
describe the practice scenarios in that production host. Geometry below uses Godot canvas units. The 1600×900 client
fits 1920×1080 once. The two larger clients used native coordinates. Windows reported 192 DPI.

| Page and actual client | Observed result |
| --- | --- |
| F2, Chinese, 1920×1080 | At both reading waits the panel stays at (240, 768), 1440×280. Body text changes from 30 to 36 and the continuation hint from 24 to 29. The hint rises 8 units to keep its bottom inset. Both sampled waits fit on one line. |
| F4, English, 1920×1080 | The acting card stays 560 wide and grows from 168 to 195 high. Commands use 29px captions in the same four 80px rows. The reader stays below them at the same x-position. All three English binding lines fit at 26px. Hover over Magic moves the selection from Stay. |
| F5, Chinese, 1600×900 | The sheet grows from 1712 to 1808 wide. The Practice Leaf reader gains 41 units of width and displays the full effect in two lines. The four slots, field accounting, Prepare and Close are visible. Toggling size keeps the first slot focused and mapped D-pad Down selects the second. |
| F8, English 14-member roster, 1600×900 | A narrow selector wrapped its counter, pushing slot four past the inventory viewport in an initial candidate. Giving the selector more width and using 80px slot rows leaves the 38px long name on three lines. Slot four ends at y=798 inside the viewport ending at 808. Resizing to 1080p and returning to Standard retained slot focus. |
| F10 → Settings, Chinese, 2560×1440 | The centered 960×920 panel keeps its bounds. The 36px category names raise the actual row height from 64 to 73. Clicking Display opens the language row at the larger size. Cancel returns focus to Display. Both footer actions fit. |

The current [fixed reading preview](../godot/ui-scene-review.md#fixed-reading-preview-2457) uses one layout.
The four-slot capacity observation exercises full inventory, long item names and unavailable
accounting in both languages. Long dialogue with portraits and choices, target clearance in
connected battles, other service pages and sustained reading comfort remained outside the
archived calibration sample.

### F2 and F5 sample observation

Use the [preview launcher](../../game/probes/previews/README.md#run-from-the-repository-root) with
`--resolution 1600x900` and run `-- --dialogue-choice` or `-- --prepare`. Also enter each
alternate from its default using the toolbar. For Chinese dialogue, set the authored display
catalog as described in the launcher. Use ordinary keyboard or pointer input and read the
mounted `ExplorationSessionView.ReadObservationJson` and native log.

- **Confirmed, F2.** The two reading waits delivered a `ChoiceWait` with the retained question.
  Confirm on Yes set the authored result flag 10. Esc returned No with the flag unset in the same
  field session. After either response, Up moved the player. The English and Chinese stills
  showed separate question, choice and help regions and a clear focus marker. The first
  choice observation failed with `presentation-unavailable` at the choice window's open
  sound. The sample now supplies command 65 using the existing authored clip.
- [Authored F5 Prepare observations](field-program-verification-records.md#prepare-command-records).
  In the combined preview, F6 opened a separate shop session. A purchase stayed in that session
  across F5 Supplies and F7, and a repeated F5 reset to the original shop party.

The reviewed toolbar keeps the English tab labels and the sample switch in separate controls.
The final native runs reported no engine or adapter errors. F2 uses a portraitless authored
speaker and F5 uses text-only commands. See the connected routes for portraits, command
art and field recovery. Ordinary desktop and physical-device comfort remain **Unknown**.

### Field guidance and shared footer (#2457)

**High rigor.** Destinations, routes, return notices, scene status and stopped-scene details
use 36. The Adventure title uses 36 and its binding uses 29. The same 29 applies to field
operation instructions and the dialogue footer. Status in the dialogue footer reserves
measured body space. Guidance measures wrapping with the resolved
label font and size. Its existing corner order and exclusions use the resulting panel rectangle.
The command row continues to own one pointer gesture.

Use the [locked Debug adapter](../development-and-verification.md#locked-net-workflow) and the
[current four-role selection](../content/metadata/selection.json) with an unshown native Windows
desktop and Dummy audio. Set `SF2_SAVE_ROOT` to a fresh external directory and
`SF2_SAVE_NAMESPACE` to an `issue2457-*` namespace. Use the
[host preference format](../godot/host-ui.md#reproduce-the-native-observations) with Modern Guidance. The `reading-field` case starts in English, cancels a draft locale
change and publishes Simplified Chinese through Apply. The `reading-search` case accepts an
installed Simplified Chinese preference or applies it before taking the school Search route.
Set `SF2_HOST_UI_CASE` to the case and `SF2_HOST_UI_OUTPUT` to a fresh ignored receipt path.

```powershell
& $env:GODOT_BIN --path remake/game --audio-driver Dummy --max-fps 120 `
  --script res://probes/engine_objective_guidance_observation.gd --log-file $godotLog `
  -- --private-campaign-start $schoolStart
```

The school start uses the [ordinary school witness](../godot/objective-guidance.md#pickup-observation).
Prepare a version 1 controlled field start at Map3, `entity-0`, (59,12), facing 2 and speed 32,
with flags 0, 32, 601, 602, 603 and text settings `messageSpeed: 3`, `mouthControl: 0`,
`viewSpeed: 0`. The observer opens the actual shortcut from the gap between its two labels.
The report captures text, measured rectangles, actual client size and logical viewport.

**Confirmed in the earlier dual-size native run.** On showed 36/36/29 for objective, Adventure title and binding.
The first-frame objective and shortcut remained inside their respective frames. The English and
Simplified Chinese castle objective and route each used three lines at 36. The shortcut accepted
a gap click in the resized non-16:9 client. The objective cleared the open command rectangle.
Member covered the footer and objective and Back restored ordinary field input. Cancel kept the
preference bytes, Apply Off resolved 30/24/24, and Apply On with the language change restored
36/36/29.

| Actual client | First-frame logical viewport |
| --- | --- |
| 1920×1080 | 1920×1080 |
| 1600×900 | 1920×1080 |
| 3800×2100 | 3800×2100 |
| 2560×1080 | 2560×1080 |

The first field run measured the Chinese Search gesture at 29 and acquired the real F128 herb.
Its paired-key sample missed the mounted result. The second run entered Host Menu through
shared Escape. The third used the enabled Search row and recorded F128, item word 0 and a
visible two-line Search result at 36. Its composite layout assertion stopped the probe before
release.

A diagnostic run recorded node paths and identities at activation and two consecutive layout
frames. The failing assertion measured the hidden `BattleStory/DialoguePanel` returned by
the host-wide lookup. The actual field observation showed a visible 36-unit Search body and
a hidden context footer on all three samples. At a 1920×1080 viewport the panel was
(240, 768), 1440×280. The reader at (264, 792), 1392×173 and the hint at (264, 981), 1392×43
were contained and disjoint throughout. The same Search token survived release and a fresh
Confirm returned input to the existing field with F128 still set. Ordinary Quit completed.
The diagnostic retained the failed assertions. The corrected probe starts its dialogue lookup
from the active exploration view and passed script parsing.

The [authored battle return](../godot/battle-ui-composition.md#shared-feedback-reading-sizes-2457)
mounted the 36-unit field notice beside the shortcut and above the 29-unit acceleration hint.
All four labels had complete shaped glyph bounds. Fresh Left restored movement and dismissed the
notice.

**Unknown.** The corrected Search lookup still needs a native glyph fit and resolved hint-size
measurement on the active panel. Yes/No, the stopped-scene panel, human reading comfort and
physical input remain open. The field-chrome and settings-counter observers follow the applied
role sizes in their checks. Their original full scenarios were outside this sample.

The later [accepted school Search observation](field-program-verification-records.md#field-reader-reading-size-observations-2457)
measured glyph fit and the dismissal hint on the active field panel for that sample. The same
record gives the separate authored choice and stopped-field results and their remaining limits.

### Two-role typography observation (#2457)

Build the locked Debug adapter and use an imported Godot project. Load the worktree input
configuration, create a disposable external save directory per run, and set
`SF2_SAVE_ROOT` and `SF2_SAVE_NAMESPACE` before launch. Use worker-local app data, TEMP and
`SF2_FIELD_MENU_OUTPUT`. Start with defaults for the field case. For the Chinese cases, place
`{"formatVersion":1,"language":"zh-CN","textMode":"instant","runInBackground":true}`
in `<save-root>/<namespace>/sf2-preferences/input.json`. Select the current InputMap bindings.

```powershell
$env:SF2_FIELD_UI_TYPE = '1'
$env:SF2_FIELD_MENU_CASE = $caseName
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --resolution 1920x1080 `
  --path remake/game --script res://probes/engine_field_service_ui_observation.gd -- `
  $caseOption $caseInput
```

| Case | Launch input | Observed boundary |
| --- | --- | --- |
| `field` | `--authored-package` with the [authored preparation variation](../verification/field-programs.md#field-preparation-input-and-transactions). Set `SF2_FIELD_UI_FULL=1` and replace `Practice Leaf` consistently with `Wide Practice Leaf with an Unusually Long Name for Inventory`. | Field member glyphs, accounting, four slots, full Give exchange, quote Back, equipment and Drop. Field command list resizes to 1600×900, 3800×2100 and back to 1920×1080. |

Use the [controlled Map26 observation](../verification/field-programs.md#caravan-service-observation)
for the Caravan portion of the shared probe. Its original results and failed first-open footer
remain in the [Caravan reading record](field-program-verification-records.md#caravan-preview-and-reading-records).

**Confirmed in the earlier field observation.** The sample measured mounted 36/29 labels,
including shaped character bounds and visible lines, separate choice scroll and footer regions,
and input routed to actual row rectangles.

**Unknown.** These headless Godot observations use actual control geometry and window dimensions.
Human readability, physical desktop DPI and device feel remain open. For the Church and Shop parts of this typography observation, see the
[service reading-size record](field-program-verification-records.md#church-and-shop-reading-size-record-2457).
The [native Settings witness](../verification/host.md#fixed-reading-preference-2457) now owns
the retired preference, Cancel and ordinary Apply checks.
