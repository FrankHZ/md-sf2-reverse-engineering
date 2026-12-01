# Field, party and shop UI

This is the production F5–F7 owner for [#1687](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1687).
See the [functional index](ui-scene-review.md#scenes-in-the-playable-demo) and the
[shared design language](ui-design-language.md). **Standard** implementation rigor: the parent #1616
controls the accepted visual scope; this bounded adapter change keeps the existing session, content,
transactions, pause and modal boundaries. Acceptance is the real field/service input, current state,
geometry and errors, followed by independent main-gate review.

## Exploration controls

- **Callers / entry.** An active exploration scene at ordinary player input. Dialogue, services
  and battle handoffs own their inputs when active. See [continuous exploration](../verification/field-programs.md#continuous-exploration-control-and-contextual-talk)
  and the [System Menu entry conditions](host-ui.md#system-menu).
- **Regions & fields.** The world remains visible. The field footer presents the current
  interaction and acceleration cues, with Adventure's mapped binding and title in one shortcut.
  A pad without an assigned acceleration control shows the keyboard fallback. The shortcut
  appears when Adventure can be opened and the command art has no presentation error.
  [Shared reading and input rules](ui-design-language.md#focus-action-and-return).

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Direction | Field owns movement | Move in the selected direction | Release the held direction. |
| Confirm | A faced interaction is available, or a faced Search is available with no interaction taking priority | Interact with the offered target, otherwise Search | The interaction or [reader](presentation.md#shared-story-dialogue-agreement) owns the next input. |
| Mapped gameplay Cancel or click Adventure | Settled field input admits Adventure, with a fresh gesture | Open [Adventure](#adventure-command-list) | Adventure Back resumes field control. |
| Mapped Party shortcut | Field accepts direct equipment input and no battle is mounted | Open [Field Member](#field-member-entry) on its default pane | Close to the field. |

- **States.** Interaction offers follow the faced context. Adventure's complete pointer target
  includes the gap between its labels. Relayout cancels a pending press. The independent host
  Menu and gameplay Adventure routes keep their own bindings and availability.
- **Status & evidence.** Implemented. **Confirmed** for bounded field-chrome input and return.
  [Current checks](../verification/field-programs.md#exploration-controls-and-adventure) ·
  [Field controls records](../evidence/field-program-verification-records.md#field-controls-and-adventure-records).

## Adventure command list

- **Callers / entry.** [Exploration controls](#exploration-controls). Admission requires a field
  input boundary and an available presentation, with no active Member page, pending host entry
  or battle handoff.
- **Regions & fields.** A compact list beside the dimmed world shows Member, Magic, Item and
  Search in that order. Each row has its caption, focus and availability, with command art
  when supplied. The selected row has help or an unavailable reason, with input and overflow
  cues in the footer. [Shared panels and states](ui-design-language.md#panels-and-states).

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Up/Down, pointer focus, Left/Right or wheel | List owns input | Focus a row or scroll its reading region | Focus and reading leave the session unchanged. |
| Member | Party details query is available | Open Field Member with Prepare | Close restores the Member row. |
| Magic / Item | At least one member has an admitted preparation query | Open Field Member on its spell / item pane with the corresponding primary action | Close restores the originating row. |
| Search | The session admits Search at the faced cell | Close Adventure and submit [Search](#field-search) | The Search response owns dismissal. |
| Cancel or right-click | List owns input | Close Adventure | Resume field control. |

- **States.** Unavailable rows remain visible and focusable. Confirm or click on them leaves the
  list open without submitting. Adventure pauses field time and excludes the host Menu and Save.
  A held input must release before it can activate a newly opened page.
- **Status & evidence.** Implemented. **Confirmed** for bounded list input, pause, denied commands
  and caller return. [Current checks](../verification/field-programs.md#exploration-controls-and-adventure) ·
  [Field controls records](../evidence/field-program-verification-records.md#field-controls-and-adventure-records).

## Field Search

- **Callers / entry.** Choose the admitted Search row in Adventure, or use Confirm on an admitted
  faced Search with no interaction taking precedence.
  [Search admission and grants](../application/opening-session-lifecycle.md#implemented-opening-search).
- **Regions & fields.** The active exploration reader presents the actual faced response with
  its line breaks, including an item receipt, full-pack feedback or descriptive text as supplied
  by the Search result. The context footer yields to the reader.
  [Shared reading and pagination](presentation.md#reading-and-pagination).

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Search | Session admits the faced cell | Resolve the actual cell and receipt in the field session | Response takes over input. |
| Fresh Confirm / Cancel | Search response owns input, after the release barrier | Reveal or read more on Confirm while text remains. Acknowledge on final Confirm or Cancel | Restore ordinary field input. |

- **States.** Search with no eligible row submits nothing. Full packs preserve the pending grant
  for retry. An acknowledged pickup stays collected. Receipt and chest changes follow the
  [Search contract](../application/opening-session-lifecycle.md#implemented-opening-search).
- **Status & evidence.** Implemented. **Confirmed** for bounded Search receipts and return.
  The accepted school sample measured the active Simplified Chinese body and dismissal hint
  at a 1600×900 client and verified fresh Confirm returning field input. The
  [earlier diagnostic](#field-guidance-and-shared-footer-2457) retains its failures.
  [Search receipt checks](../verification/field-programs.md#opening-search-and-receipts) ·
  [Native reading check](../verification/field-programs.md#field-reader-reading-sizes-2457) ·
  [Accepted reader record](../evidence/field-program-verification-records.md#field-reader-reading-size-observations-2457).

## Field Member entry

- **Callers / entry.** Adventure Member and the mapped Party shortcut open the shared page on
  its roster pane. Adventure Magic starts on spells and Adventure Item starts on inventory.
  [Shared Member page](battle-ui-composition.md#shared-member-page-2154) owns its complete sheet,
  browsing, pane and numbered-slot behavior.
- **Regions & fields.** The live joined party supplies the roster. The field sheet adds selected
  member kills and defeats and the party's current gold, with a localized unavailable value
  when one is missing. The footer pairs the shared reading hint with the caller's primary action
  (Prepare…, Magic or Item) and Close. Each action has its own pointer target.
  [Shared Member adapter](ui-architecture.md#member-page-from-either-caller).

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Shared roster, pane and slot controls | Member owns input | Browse the member and their details | Browsing never submits a preparation action. |
| Confirm / primary footer action | A member is selected and the field command callback is present | Open [Prepare](#prepare-commands), [Magic levels](#field-magic-levels-and-targets) or [Item operations](#field-item-operations), according to the caller | Child Back restores the same member, pane, slot and roster scroll. |
| Close, mapped Cancel, mapped Party shortcut or right-click | Member owns input | Close Member | Resume the originating Adventure row or return directly to the field from the shortcut. |

- **States.** The current query can include reserve and defeated members. Unavailable members
  retain the shared unavailable presentation. A preparation query can reject the selected member
  even when the page opens. Field time stays paused while Member owns input. The host Menu and
  Save are unavailable under Member.
- **Status & evidence.** Implemented. **Confirmed** for bounded Member return, gesture
  and accounting behavior. [Field Member checks](../verification/field-programs.md#field-member-observation) ·
  [Member records](../evidence/field-program-verification-records.md#field-member-records) ·
  [Combined capacity and trade observation](#reproduce-four-slot-capacity-and-accounting).

## Prepare commands

- **Callers / entry.** Confirm Prepare… on the selected member reached through Adventure Member
  or the Party shortcut. Preparation queries require admitted field content and a valid member
  and pack. Query failure opens a readable unavailable result.
- **Regions & fields.** The compact command list names the member. Equip, Give / exchange,
  Use item, Magic and Drop have visible captions and use registered Item or Field Magic art
  when supplied. Authored content can use text-only rows. The adjacent pack shows the member's
  four slots. Shared [motion](ui-design-language.md#motion-composition-and-modal-ownership)
  governs focused art.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Equip, Give / exchange, Use item or Drop | Preparation query succeeded | Open the corresponding [item selection](#field-item-slots-recipients-and-exchange) | Back restores the Prepare command. |
| Magic | Preparation query succeeded | Open the member's [Magic levels](#field-magic-levels-and-targets) | Back restores the Magic command. |
| Cancel, Party shortcut or right-click | Prepare owns input | Close the command list | Return to the retained member sheet. |

- **States.** Command availability opens the corresponding query results. A command can lead
  to a list of empty or refused choices. Browsing, provisional choices and Back do not make a
  field command. The member remains the command owner through the child pages.
- **Status & evidence.** Implemented. **Confirmed** for mounted and text-only command routes
  within the named samples. [Command checks](../verification/field-programs.md#prepare-command-observation) ·
  [Prepare command records](../evidence/field-program-verification-records.md#prepare-command-records).

## Field Item operations

- **Callers / entry.** Adventure Item opens the member sheet on inventory. Confirm Item there
  for the selected member. Its query and unavailable result follow [Prepare](#prepare-commands).
- **Regions & fields.** The command list names the selected member and shows Use, Give, Equip
  and Drop in that order, with the member's pack beside it.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Use, Give, Equip or Drop | Preparation query succeeded | Open the same [item selection](#field-item-slots-recipients-and-exchange) as Prepare | Back restores the initiating Item command. |
| Cancel, Party shortcut or right-click | Item operations own input | Close the command list | Return to the retained member sheet. |

- **States.** A successful preparation query admits the operation list even with empty slots
  or no supported effect for a particular item. Those conditions are shown in the next choice.
- **Status & evidence.** Implemented. **Confirmed** for bounded direct Item and Drop routes.
  [Field checks](../verification/field-programs.md#exploration-controls-and-adventure) ·
  [Field preparation records](../evidence/field-program-verification-records.md#field-preparation-and-shop-record).

## Field Item slots, recipients and exchange

- **Callers / entry.** Equip, Give, Use or Drop from [Prepare](#prepare-commands) or
  [Item operations](#field-item-operations), with the selected member's live field query.
- **Regions & fields.** The choice pane shows all four numbered owner slots including gaps and
  duplicates, with item identity, worn/damaged labels and selected description where supplied.
  Empty-slot focus clears the previous item's description.
  Equip shows the available equipment changes and prospective attack or ring stats. Give names
  the donor and item. Focusing a recipient shows their four-slot pack. A full pack has a
  separate numbered return-slot list. [Item reading](ui-design-language.md#selected-item-descriptions).

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Choose Equip slot or alternate equipment row such as Unarmed | Query offers that change | Show equipment confirmation with the proposed change | Cancel returns to that choice. |
| Choose Give item, then recipient | Donor slot is occupied. The recipient query is checked on selection. | With room, show transfer confirmation. With all four slots occupied, choose a return slot and confirm both items. An unavailable recipient shows a refusal. | Back returns confirmation to the selected recipient or exchange slot, exchange to recipients, and recipients to the donor slot. |
| Choose Use slot, then recipient where prompted | Slot is occupied and the item has an admitted field effect | Admitted NoEffect or map effects can go directly to confirmation. A targeted effect first shows recipients. | Back returns to the prior slot or recipient. |
| Choose Drop slot | Query marks the occupied slot droppable | Show confirmation for that item | Cancel returns to the selected slot. |
| Choose a muted or empty slot | Row remains focusable | Show its empty or unavailable response without submitting | Back restores the slot and focus. |

- **States.** Duplicate items retain their slot identities. Exchange is provisional until confirmed.
  Both slot identities are checked on submission. Eligibility, equipped restrictions, rare
  Drop custody and applied effects come from the
  [field preparation rules](../application/opening-session-lifecycle.md#implemented-field-preparation).
  The choice pane and pack support scoped reading and keep the input cue available.
- **Status & evidence.** Implemented. **Confirmed** for bounded empty/duplicate slots, Give with
  room and full-pack exchange, Equip cancellation and Drop.
  [Field preparation check](../verification/field-programs.md#field-preparation-input-and-transactions) ·
  [Field preparation records](../evidence/field-program-verification-records.md#field-preparation-and-shop-record).

## Field Magic levels and targets

- **Callers / entry.** Choose Magic in Prepare, or Confirm Magic on the member sheet reached
  from Adventure Magic. The direct caller skips the Prepare command list. Both use the selected
  member's field query.
- **Regions & fields.** Rows show admitted learned spell names, levels and nominal MP costs.
  The reader explains the selected level's field effect, any lower current deduction and
  unavailable reason. Target repeats the chosen level and shows the recipient prompt and pack.
  [Shared reading](ui-design-language.md#reading-without-shrinking).

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Browse / read | Levels are present | Focus a level and read its effect or reason | Reading spends no MP. |
| Choose a level | The field query admits the level with no refusal reason | Open a recipient list for a targeted effect. Admitted Egress and NoEffect can go directly to confirmation. | Back from target selection or an untargeted confirmation restores that level. |
| Choose a recipient | Target selection is open | Show cast confirmation for that level | Back from targeted confirmation restores that recipient. |
| Choose a level with a refusal reason | The level remains inspectable | Show the rule-backed refusal | Back restores that level. |
| Back | Levels or the empty choice owns input | Close the list | Return to Prepare's Magic row or the direct caller's member sheet. |

- **States.** No admitted levels shows the localized empty choice. The row cost is nominal.
  Field HEAL can produce a confirmed NoEffect at zero cost. DETOX and Egress follow their actual
  field rules. Cancel before confirmation leaves MP and gameplay state intact.
- **Status & evidence.** Implemented. **Confirmed** for the named direct, empty and populated
  routes. [Prepare command check](../verification/field-programs.md#prepare-command-observation) ·
  [Spell description checks](battle-ui-composition.md#reproduce-selected-spell-descriptions) ·
  [Field recovery rules](../application/opening-session-lifecycle.md#implemented-field-preparation).

## Preparation confirmation and result

- **Callers / entry.** An admitted item, recipient, exchange, equipment or spell selection
  reaches its confirmation page.
- **Regions & fields.** The prompt names the action's selected operands, such as the item,
  return item, spell level and nominal cost or prospective equipment effect. It shows Confirm
  and Cancel and retains the applicable pack. The outcome replaces the choice with a localized
  success, NoEffect or refusal and a Back action. Refusals can include the failing field and reason.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Confirm | Confirmation owns input after release | Submit once against the queried revision and current session. The session revalidates the action and publishes an admitted change. | A field result is shown unless the action gives input to a new owner. |
| Cancel / Back before submission | Confirmation owns input | Discard the provisional action | Restore the preceding choice and selected row. |
| Visible Back on a refusal | Refusal result owns input | Acknowledge without applying the refused command | Restore the preceding page and index. |
| Visible Back on a committed result | Result owns input | Acknowledge and refresh the member's current field query | Resume the originating Prepare, Item or Magic page. |
| Mapped Cancel, Party shortcut or right-click on a result | Result owns input | Unwind the active page | Refusal returns to its preceding choice. After success, return to the member sheet with the committed result retained. |

- **States.** A stale or rejected action shows its actual failure. An admitted NoEffect is a
  result of the selected effect. A successful action can enter an exploration program and give
  the next input to that program. The release barrier prevents held Confirm from crossing
  into a second submission.
- **Status & evidence.** Implemented. **Confirmed** for bounded held-confirm, cancellation,
  refusal and completed field inventory actions. [Field preparation check](../verification/field-programs.md#field-preparation-input-and-transactions) ·
  [Field preparation records](../evidence/field-program-verification-records.md#field-preparation-and-shop-record).

## Current composition

For the field list and member sheet, see [Adventure](#adventure-command-list) and
[Field Member](#field-member-entry). [Field Item slots](#field-item-slots-recipients-and-exchange)
specifies preparation choices. The [shared member page](battle-ui-composition.md#shared-member-page-2154)
owns the entire roster and detail sheet.

- `ShopServiceView` shows Buy / Sell / Repair / Deals. B, Esc or a complete right-click returns
  through the current service caller. The service list yields
  to stock, member, slot, quote or result in the same region. The chosen person's four slots remain
  to its left during member, slot and quote decisions. Quotes name the item/member/price and show
  current → prospective gold, including the existing sale ceiling. A known funds/capacity/unsupported
  refusal shows unchanged prospective funds; only the revalidated session command can commit.

## Reading, input and return

See [exploration controls](#exploration-controls), [field Search](#field-search), and
[preparation confirmation and result](#preparation-confirmation-and-result) for field callers.
Shared [focus and reading rules](ui-design-language.md#focus-action-and-return) apply.

With Large text On, commands, offers, prices, member names, pack slots, descriptions and
refusal copy use 36 logical units. Input and reading hints use 29. Off uses the existing
standard sizes. The command list keeps prose and controls in separate wrapping labels.

`FieldChoicePanel` measures the full heading and rows inside its scroll region and reserves
a fixed footer outside it. The hint receives its wrap width before the first calculation of
its height. `FieldPackPanel` scrolls its own complete pack when needed. Command-list reasons
scroll below the command rows. Church measures its outcome or Save explanation as body
above the binding hint. Deals uses the recipient and quote flow shared with Buy. With empty
stock or unavailable custody, the page still gives the player a way back.
[Typography and mounted consumers](ui-scene-review.md#typography-coverage-2457)

Use mapped Up/Down for focus and Confirm for the selected action. Mapped Left/Right reads the
active service region, including its pack when supported. The wheel scrolls the region beneath
the pointer. Pointer motion updates focus and a complete gesture activates a row. Release
barriers, focus and relayout cancellation keep input with the active owner.

Completed purchases and sales remain committed after acknowledgement. Shop Back follows
`ShopService.Back`: a quote returns to member selection (including Sell), a sale slot returns to its
owner, a purchase recipient returns to its Buy or Deals stock, and Leave completes the actual
source caller. The UI retains the corresponding owner/stock/slot focus when that phase is
re-entered.

Services retain their actual wait owner. Repair opens member and held-slot selection with damage and
worn indicators. Damaged Power and Protect Rings quote 750 gold. Indra Staff quotes 800.
Confirm checks current
funds and the selected slot, then charges and clears damage together. Cancel at the quote
and dismissal after a result return to the member selection. Back at the member selection
returns to the shop menu. [Ordinary New Granseal Repair and Continue](../domain/equipment-use-repair-design.md#implemented-ring-loop-and-ordinary-reproduction)

## Reproduce the bounded observations

[Field verification entry points](../verification/field-programs.md#exploration-controls-and-adventure)
cover Adventure, Member and preparation. The combined shop, accounting and typography
observations below also cross service boundaries.

### Prepare command icons

[Current Prepare command check](../verification/field-programs.md#prepare-command-observation) ·
[Recorded results and versioned recipe](../evidence/field-program-verification-records.md#prepare-command-records).

### Field and shop

Load the owning ignored environment in the launching process. Override its inherited save selection
**before launching any game**, selecting a fresh disposable namespace outside every worktree; never
select a player's namespace. Keep app data, TEMP and reports local to this checkout. Use the existing
Godot installation/project and actual Debug assembly; no screenshots or new capture platform.

```powershell
. ./local/private-inputs.ps1
$env:SF2_SAVE_ROOT = $disposableExternalRoot
$env:SF2_SAVE_NAMESPACE = $freshNamespace
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
uv run sf2 verify adapter
Push-Location remake
& $env:DOTNET_BIN build game/Sf2.Remake.Godot.csproj --configuration Debug --no-restore
Pop-Location
```

The direct observer is `res://probes/engine_field_service_ui_observation.gd`. See the
[field preparation check](../verification/field-programs.md#field-preparation-input-and-transactions)
for the authored field case, remapping options and shared observer output. The shared
`SF2_FIELD_UI_LONG=1` case also exercises long quote, refusal and help text with unchanged
translation operands.

For the actual private Galam caller, select the registered complete pre-voyage world, matching scene,
static inputs and name catalog read-only. Use the existing
[`StartPreVoyageLocalizationObservation`](../../game/probes/PreVoyageLocalizationObservation.cs) envelope:
Map16/entity0 at (35,26), facing1, speed32, flags0/1/2/32/33/34/663. Set its worktree-local input path
as `SF2_INSPECTION_START`, `SF2_FIELD_MENU_CASE=shop`, `SF2_FIELD_UI_ART=1`, and omit `--authored-package` from the command.
The direct observer admits the ordinary production session, talks to the real merchant, verifies
quotes/cancel/funds/full/actual purchase and sale, then leaves and moves in that same session. The art case also opens the real field/Item owner, checks original command and identity art, inspects Use and returns without spending party resources. Paused menu RNG/flags/time are checked before resuming ordinary field time.
Controlled initial admission does not prove natural preceding campaign reach.

No acquisition or asset/world copy is required. Work is bounded by the selected party, four slots and
finite shop stock; reports contain only named semantic boundaries. Budget 55 seconds / 2 MiB per
native case, serial ownership, and 16 MiB for small authored inputs and reports (existing build/import
state excluded). Completed cases take roughly 7–11 seconds; replan if a case exceeds those bounds.
Build outputs, private inputs and retained prior reports remain ignored.

### Field guidance and shared footer (#2457)

**High rigor.** The installed reading preference sets 36 for destinations, routes, return notices,
scene status and stopped-scene details. The Adventure title uses 36 and its binding uses 29.
The same 29 applies to field operation instructions and the dialogue footer. Status in the
dialogue footer reserves measured body space. Off retains 30 for destinations and stopped scenes
and 24 for the former context copy and shortcut. Guidance measures wrapping with the resolved
label font and size. Its existing corner order and exclusions use the resulting panel rectangle.
The command row continues to own one pointer gesture.

Use the [locked Debug adapter](../development-and-verification.md#locked-net-workflow) and the
[current four-role selection](../content/metadata/selection.json) with an unshown native Windows
desktop and Dummy audio. Set `SF2_SAVE_ROOT` to a fresh external directory and
`SF2_SAVE_NAMESPACE` to an `issue2457-*` namespace. Use the
[host preference format](host-ui.md#reproduce-the-native-observations) with Modern Guidance and
Large Text On. In the observer, `reading-field` starts in English and publishes Simplified Chinese
through Apply. `reading-search` starts in Simplified Chinese and exercises only the school Search.
Set `SF2_HOST_UI_CASE` to the case and `SF2_HOST_UI_OUTPUT` to a fresh ignored receipt path.

```powershell
& $env:GODOT_BIN --path remake/game --audio-driver Dummy --max-fps 120 `
  --script res://probes/engine_objective_guidance_observation.gd --log-file $godotLog `
  -- --private-campaign-start $schoolStart
```

The school start uses the [ordinary school witness](objective-guidance.md#pickup-observation).
Prepare a version 1 controlled field start at Map3, `entity-0`, (59,12), facing 2 and speed 32,
with flags 0, 32, 601, 602, 603 and text settings `messageSpeed: 3`, `mouthControl: 0`,
`viewSpeed: 0`. The observer opens the actual shortcut from the gap between its two labels.
The report captures text, measured rectangles, actual client size and logical viewport.

**Confirmed, bounded native.** On showed 36/36/29 for objective, Adventure title and binding.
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

The [authored battle return](battle-ui-composition.md#shared-feedback-reading-sizes-2457)
mounted the 36-unit field notice beside the shortcut and above the 29-unit acceleration hint.
All four labels had complete shaped glyph bounds. Fresh Left restored movement and dismissed the
notice.

**Unknown.** The corrected Search lookup still needs a native glyph fit and resolved hint-size
measurement on the active panel. Yes/No, the stopped-scene panel, human reading comfort and
physical input remain open. The field-chrome and settings-counter observers follow the applied
role sizes in their checks. Their original full scenarios were outside this sample.

The later [accepted school Search observation](../evidence/field-program-verification-records.md#field-reader-reading-size-observations-2457)
measured glyph fit and the dismissal hint on the active field panel for that sample. The same
record gives the separate authored choice and stopped-field results and their remaining limits.

### Two-role typography observation (#2457)

Build the locked Debug adapter and use an imported Godot project. Load the worktree input
configuration, create a disposable external save directory per run, and set
`SF2_SAVE_ROOT` and `SF2_SAVE_NAMESPACE` before launch. Use worker-local app data, TEMP and
`SF2_FIELD_MENU_OUTPUT`. The field case writes preferences through real Apply, so it needs
writable isolated storage. Start with defaults for that case. For the Chinese cases, place
`{"formatVersion":1,"language":"zh-CN","largeText":true,"textMode":"instant","runInBackground":true}`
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
| `field` | `--authored-package` with the [authored preparation variation](../verification/field-programs.md#field-preparation-input-and-transactions). Set `SF2_FIELD_UI_FULL=1` and replace `Practice Leaf` consistently with `Wide Practice Leaf with an Unusually Long Name for Inventory`. | Settings draft, Apply Off, persisted Off, reset staged and cancelled, reset applied On. Field member glyphs, accounting, four slots, full Give exchange, quote Back, equipment and Drop. Field command list resizes to 1600×900, 3800×2100 and back to 1920×1080. |
| `shop` | `--authored-package` with `remake/content/authored/shop-supplies.json`. | Chinese stock and recipient pointer hits after 1600×1000 resize, quote and gold, Back with resources intact, and four Sell slots. |
| `shop-type-followup` | Same shop input with `battle.actors[0].items` set to `[0,127,127,127]` in an ignored copy. | Four Repair slots, real undamaged-item refusal, unavailable Deals, Back and ordinary Quit. |
| `map26-type` | `--private-campaign-start` with the current [registered Tristan media selection](../content/asset-inventory.md#pre-voyage-package-locations) and a version 1 controlled field start at (4,36), Up. | Ordinary Church commands and Raise refusal, route to the Caravan, reserve Join, Depot donor and Item family with real four-slot packs. |
| `caravan-type-followup` | Same private start at (11,36), Up. | First-open footer height equals the two shaped lines. Give slot, recipient and layered Back keep the pack, custody, flags and gold. Exit dialogue returns to walking and ordinary Quit. |

For the controlled field starts, use the existing campaign admission envelope. Set a descriptive
`controlledBoundary`. The `start` fields are `map: "map-26"`, `player: "entity-0"`,
`position: {x: 4, y: 36}` (or x = 11), `facing: 1`, `speed: 32`,
`flags: [0,1,2,7,32,33,34,212,522,776,777,778,779,780]`, and
`textSettings: {messageSpeed: 3, mouthControl: 0, viewSpeed: 0}`. These are controlled visits
rather than evidence of how a player arrived.

**Confirmed.** The samples measure mounted 36/29 labels, including shaped character bounds and
visible lines, separate choice scroll and footer regions, and input routed to actual row rectangles.
The initial Shop case used an empty authored pack, which prevented the Repair result check and
caused the subsequent Deals and exit assertions to fail. The occupied-slot follow-up reproduced
those boundaries with a legal carried item. The initial Caravan root allocated a 1,377-unit hint
rectangle for 89 units of shaped text. The same observation also sent Back once beyond the root.
The footer correction and phase-by-phase follow-up measured an 89-unit hint rectangle and confirmed
ordinary exit.

**Unknown.** These headless Godot observations use actual control geometry and window dimensions.
Human readability, physical desktop DPI and device feel remain open. An eligible paid Church quote,
a stocked Deals page, a successful Repair and the other campaign variant pages were not rerun for
this typography slice. Their layout and business ownership remain in the listed presenters.

### Reproduce four-slot capacity and accounting

Large text keeps four selectable items visible in the supported 1600×900 client. The inventory
can reduce the gap between its 80px rows when a long name or status needs extra height. The
three accounting cells share the width needed by the widest translated value.

Load the checkout-local environment and build the adapter in Release and Debug using the
[locked workflow](../development-and-verification.md#locked-net-workflow). From the repository root,
prepare this controlled variant of the tracked shop sample. The fixture uses synthetic color rasters
to exercise actual identity texture layout without requiring game assets.

```python
from pathlib import Path
import base64
import hashlib
import json

p = json.loads(Path("remake/content/authored/shop-supplies.json").read_text(encoding="utf-8"))
p["start"]["player"] = "entity-0"
battle = p["battle"]
battle["start"]["gold"] = 999999
battle["start"]["actors"][0].update(kills=9999, defeats=4321)

name = "Long-handled practice supply with a reinforced training grip"
battle["items"][0]["name"] = name
for row in p["world"]["programs"]:
    for instruction in row["instructions"]:
        if instruction["op"] == "shop":
            for item in instruction["items"]:
                if item["id"] == 0:
                    item["name"] = name
battle["actors"][0]["items"] = [128 | 256, 0, 1, 3]
battle["actors"][1]["items"] = [0, 127, 127, 127]

def raster(width, height):
    raw = bytes([91, 173, 214, 255]) * (width * height)
    return dict(width=width, height=height, format="rgba8", data=base64.b64encode(raw).decode(),
                sha256=hashlib.sha256(raw).hexdigest())

for field_map in p["world"]["maps"]:
    field_map["population"] = dict(allyCount=30, nonAllyStart=128, playerSprite=0, followers=[], allySprites=[])
    for entity in field_map["entities"]:
        entity["sprite"] = 128
direction = raster(48, 24)
p["world"]["presentation"] = dict(
    maps=[dict(map=m["id"], scale=1, atlas=raster(128, 320),
               blocks=[[0] * 9] * (1 + max(word & 1023 for row in m["layout"] for word in row)))
          for m in p["world"]["maps"]],
    sprites=[dict(sprite=i, directions=[direction] * 3, portrait=None, speech=0) for i in (0, 128)],
    portraits=[],
    identityIcons={
        f"identity-icon.item.{item}.{variant}": raster(16, 24)
        for item in (0, 1, 3) for variant in ("normal", "selected")
    })
Path("local/party-capacity.json").write_text(json.dumps(p), encoding="utf-8")
```

The [sample loader](../../game/probes/PartyCapacitySample.cs) admits this package through the
ordinary authored reader and supplies the second member's unavailable records and a wide first
member name at startup. It mounts the real host. The
[observer](../../game/probes/party_capacity_observation.gd) reads native controls and sends ordinary
key and pointer input.

For each case, set `$review` to a fresh absolute directory under the checkout's ignored `local/`.
Create its `appdata` and `temp` directories before launch. Run in a PowerShell child so these
environment selections are confined to the observation.

```powershell
. ./local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:APPDATA = $env:LOCALAPPDATA = Join-Path $review 'appdata'
$env:TEMP = $env:TMP = Join-Path $review 'temp'
$env:SF2_VIEWPORT_CASE = 'party-capacity'
$env:SF2_PARTY_LANGUAGE = 'en'
$env:SF2_PARTY_RESOLUTION = '1600x900'
$env:SF2_PARTY_PACKAGE = (Resolve-Path -LiteralPath 'local/party-capacity.json').Path
$env:SF2_VIEWPORT_OUTPUT = Join-Path $review 'observation.json'
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 60 --path remake/game `
    --log-file (Join-Path $review 'native.log') --script res://probes/party_capacity_observation.gd
```

Run the capacity case at both 1600×900 and 1920×1080 with `en` and `zh-CN`. For the trade case,
set `SF2_VIEWPORT_CASE=party-trade` and append `-- --members`. It drives F5 → F6 → F5 through each
ordinary transaction and checks the balance of the same session. Use the
[member-small route](battle-ui-composition.md#reproduce-the-shared-roster) for the adjacent
battle Member sheet. Require exit 0, `passed:true`, empty failure and unavailable lists, and clean
native logs.

**Confirmed, bounded native.** At both window sizes in both languages, native rectangles and
font measurements show the full four-slot inventory at zero scroll, including the wide member name,
wrapped item name, mounted icon, equipped/damaged labels and the second member's empty slots.
The reader fits the selected text at 30px in standard mode and 36px in large text mode. Mouse and mapped actions select the same visible slots,
and Prepare Back retains the member, pane, slot and geometry. Member changes retain the six-digit
balance and update the personal record or localized unavailable value. The production preview
observed 500 → 490 → 497 in both languages. The existing battle Member observer reached the details
and returned to the retained roster. Larger content and physical device or human visual review
remain **Unknown**.

See the [field member records](../evidence/field-program-verification-records.md#field-member-records)
for the separate 14-member input observation.

### Hassan Deals and cold Continue

**Confirmed, bounded native.** Continue a disposable copy of the registered #1941 Hassan
Search slot (`hassan-en-final`) with the matching #1941 world, scene and name catalog. This
slot carries Search receipt F201 and Bowie holds Mithril in slot four. Use Field → Item →
Bowie → Drop and confirm that piece. His pack loses the item and Deals gains one copy.
Approach the weapon counter in Map9 from (20,10), facing Up. Talk, acknowledge the greeting
and select Deals. Select Mithril and Bowie, decline, then reselect the recipient and confirm
the same 2,000-gold quote. Gold moves from 9,174 to 7,174, Mithril returns to slot four, and
the next visit to Deals shows its localized empty state. Back and Leave finish the merchant
script. Walking remains available. F10 → Save uses the existing Hassan anchor.

Both English and Simplified Chinese shop projections passed this flow. A fresh process
continued each post-purchase save and saved identical decoded gameplay data, including the
party, gold, location, flags, depot and Deals. In a separate Chinese Continue from the Save
made just after Drop, the same merchant still listed one Mithril before purchase.
The checked inputs, trade rules and remaining coverage are in the
[session owner](../application/session-and-programs.md#rare-stock-and-deals-repurchase).

The registered `handoffs/issue1947` entry stages the observer and its required #1955 helpers in
the selected checkout. Load the worktree copy of the
[private input configuration](../../../docs/operations/local-private-inputs.md#fresh-worktree-setup)
and build the Debug adapter as above. On a fresh Godot project or after a localization edit,
import the resources once before running the observer. Run from the owned review checkout.
Use a fresh sample for Trade, and reuse it for the two cold modes. Each mode keeps its reports in
the selected checkout and its save copies in a disposable namespace outside the worktree.

```powershell
$repo = (Get-Location).Path
. ./local/private-inputs.ps1
$review = Join-Path $env:SF2_SHARED_INPUT_ROOT 'handoffs/issue1947/Review.ps1'
& $review -Repo $repo -Mode prepare -Language zh-CN
& $review -Repo $repo -Mode trade -Language zh-CN -Sample review01
& $review -Repo $repo -Mode cold-stock -Language zh-CN -Sample review01
& $review -Repo $repo -Mode cold -Language zh-CN -Sample review01
```

The runner uses keyboard input, live state, UI projection and error output. It reuses the
existing roughly 102 MB world read-only. Budget one native process at a time, 60 seconds and
2 MiB of receipts per process. Some successful exits produced ObjectDB warnings.
Physical input hardware and a native rare Sell or undelivered-reward buyback are **Unknown**.

## Verification boundary and remaining gaps

[Field preparation and shop record](../evidence/field-program-verification-records.md#field-preparation-and-shop-record)
preserves the field UI results and their limits. The real Galam shop exercises insufficient funds, full-pack refusal,
exact sale/payment/slot changes, actual purchase and subsequent movement. Original command art and
Chinese source names are checked when their existing private publication is selected. Shop behavior
changes also run the relevant [engine tests](../../tests/Sf2.Remake.Engine.Tests/ShopServiceTests.cs).
Exact candidate identities, native receipts, completed failures and CI belong to the Issue/PR handoff.

**Unknown:** human visual acceptance, physical controller hardware, native focus/DPI/ultrawide coverage,
all campaign/script combinations, and every unusual long name/status combination. The complete-world item inspection retains a two-instance ObjectDB shutdown warning; its ownership is unresolved. Passing observations contain no native ERROR, which does not certify clean shutdown. This is bounded
F5–F7 acceptance, not a fresh continuous Battles01–07-to-Map14 playthrough. Original natural reach and
hardware timing are not established. Future content/translation changes require their actual reader
check; the stress variants do not admit unlimited command-caption/footer sizes. Original unavailable
services and the existing campaign/save boundaries remain with their capability owners.

## Current verification entry points

[Exploration and preparation checks](../verification/field-programs.md#exploration-controls-and-adventure)
cover the gameplay list, direct Member and preparation callers. The
[shop route](../development-and-verification.md#galam-shop-and-supply-observation) retains
`engine_shop_observation.gd` and its supply consumer against the current list and page projection.

Use `SF2_FIELD_MENU_CASE=help` with the F5–F7 observer to open Menu → Settings → Help,
read the Exploration/Menus pages in the selected language and return to usable field control.
Older combined field-art observers are historical at `6c2d0982` under their presentation owner.

## Caravan formation

The ordinary Map22/26 Caravan service uses the field choice and pack panels.
Up/Down selects a row, Left/Right scrolls, Confirm chooses and Back returns to the owning selection
or exits the root. Pointer rows/footer and controller actions use the same commands.

- [Join and Purge](../application/caravan-services-design.md#current-formation-implementation)
  show current HP/MP and the selected pack, with dead-member confirmation, full-formation Relief
  and a readable Bowie refusal.
- [Depot](../application/caravan-services-design.md#current-depot-implementation) opens Look,
  Deposit, Derive (retrieve) and Drop. Stored indices and numbered pack slots remain explicit
  when choosing an item, recipient or return slot. The Retrieve prompt asks who should receive the
  stored item. For a full pack, the exchange prompt asks which item to return to the Depot.
- [Item](../application/caravan-services-design.md#current-item-implementation) opens Use, Give,
  Equip and Drop. Choose a member's pack, then an item. Give and Use reuse the corresponding field
  target prompts. Give uses the field exchange prompt when the recipient's pack is full. Admitted
  actions return to the owning service page. Unsupported effects keep their refusal.

Application owns phases and member validation. Each token requires release before another
confirmation. Service input excludes movement and ordinary field menus. The greeting and exit
dialogue bracket the service before field input and Save resume. The linked ordinary observations
cover the current pages. Physical hardware remains **Unknown**.
[Dedicated preview routes and observations](ui-scene-review.md#caravan-service-pages)
