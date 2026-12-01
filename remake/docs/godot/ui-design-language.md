# A Shared Visual Language

[Issue #1616](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1616) uses this page as the
remake's design system. The [scene review](ui-scene-review.md) applies it to the player journey.
The [presentation agreement](presentation.md) records what runs today. [#2079](battle-ui-composition.md)
delivers the first slice of #2064, with phase-specific battle focus, one shared board cursor,
and a fixed reader for the current decision. [#2090](battle-ui-composition.md#vertical-battle-main-2090)
restores the vertical Main command list.

**High rigor.** Shared controls and scene layouts affect the whole player journey. The user
accepted the Godot review at its 1920×1080 design size. Each gameplay or host caller owns its
input, transactions and return.

Field, Church, shop and battle Main use compact labeled lists. Battle Main places four vertical
rows between the measured acting card and the separate footer. Magic and Item replace Main with
scrollable lists. Targeting moves focus to the board and replaces the acting card with the recipient
card. Admitted icons keep their localized names visible before focus. The
[scene review](ui-scene-review.md#scenes-in-the-playable-demo) links each layout to its mounted
consumer and evidence.

## Components

| Component | Contents and states | When to use it |
| --- | --- | --- |
| Command item | Admitted original icon, persistent localized name, focus marker. Align an amount, level, MP cost or slot when it distinguishes offers. Unavailable items keep their name and status. | A choice in a list, bar or diamond slot. Entry and host actions can use text alone. |
| Choice list or command bar | One ordered set of items. Up/Down moves focus in a vertical list, Left/Right in a horizontal bar. Confirm selects the focused offer. Retain the caller's initial choice. | Right-hand lists support commands, submenus and long labels. Horizontal choices suit an attached dialogue question. |
| Contextual detail | Show a cost, consequence or actual refusal reason when the item leaves a question. A self-explanatory command needs only its label. | Beside the current collection. Allow for a long reason without displacing focus. |
| Dialogue frame | Body, supplied portrait, choices only in a real choice phase, footer for mapped hints. | Greeting, story, Search and battle messages. Preserve each reader's reveal/page/acknowledge behavior. |
| Confirmation prompt | Identify the person, item or slot, exact price or consequence, and existing confirm/decline actions. Retain the caller's safe default. | Replace the previous group during a quote, overwrite or other existing confirmation step. |
| Status card | Stable identity, HP/MP gauges and numeric values. Show the actual acting, targeted or inspected unit. | Keep a card while its person matters to the decision or presentation. |

These roles use existing presenters. The owning session or host supplies offers, availability,
prices and transaction state.

## Scope, evidence and boundaries

**Confirmed — accepted implementation/source structure:**
[StoryTheme](../../game/src/UI/StoryTheme.cs) supplies the shared double-gold frame with corner
accents for blue panel, reading, popup and tooltip surfaces, 36-unit body,
29-unit hints, selected `ffe19a` and unavailable `8e9bab`. Entry and host actions use the square
journey theme. Field, Church and shop use labeled lists with nearest 3× command art where mounted.
Battle Main uses nearest 3× command art and 36-unit labels in the shared compact rows.
Magic and Item retain labeled rows. The [Church agreement](ui-scene-review.md#10-production-church-and-battle-command-lists)
and [field and shop owner](field-and-shop.md#current-composition) identify the actual consumers.
The [display contract](display-composition-contract.md) owns the world and UI layers.

**Confirmed — original structural evidence:** the linked
[common-menu input contract](../../../docs/research/presentation/common-menus.md#confirmed-input-contracts)
and [battle action contract](../../../docs/design/contracts/battle/battle-functions-control-flow.md)
own cardinal selection and source command meaning. The field mapping is documented with its pinned
source in [the exploration agreement](presentation.md#exploration-gameplay-diamond-agreement-1588).
The vertical lists are a remake choice. Original timing and natural reach require their own evidence.

**Inferred:** a consistent frame language, nearby command explanation and less persistent HUD
competition should make these screens easier to scan. The scene owners record which English/zh-CN, long-text and
window-size combinations were observed. Physical display fit and human readability remain
**Unknown**. Layout values below describe the accepted design.

In scope: existing entry, field, party/preparation, service, host and battle presentation, including
their supported languages, windows, reading and return states. Keep the [implemented battle inspection and return paths](battle-interaction-baseline.md).

The existing font, scale, input mappings, pause ownership and save eligibility bound these layouts.
Remote services and an additional host Overview remain outside this design. The shared battle
view leaves the space below the round and terrain panels available to the battlefield. The
current-round action strip is withdrawn in gameplay and DesignPreview, with redesign deferred.
[Current-round display status](battle-ui-composition.md#current-round-order-2065)
The battle Target phase uses one candidate change per fresh input, and choosing ordinary Stay
commits in one gesture. The [battle input owner](battle-ui-composition.md#fresh-target-input-and-direct-stay)
records the delivered behavior. The inspection Cursor page uses the shared board overlay to show
the disclosed unit's movement field. The overlay clears when a panel or host cover takes focus.
[Inspected movement #2081](battle-ui-composition.md#read-only-inspection-and-the-member-view)

Field Party and battle Member use shared scrollable rows with wrapped names, optional portraits,
and focused and unavailable treatment.
[Shared roster #2082](battle-ui-composition.md#shared-member-roster-2082)
[Implementation handoff](battle-ui-composition.md#implementation-handoff)

## Surfaces and hierarchy

Use the existing licensed bundled font and current English/zh-CN display admission. Preserve
canonical/custom names and fallback notices under the
[localization owner](../application/localization-design.md). No font substitution, Chinese naming
or IME admission follows from these layouts.

### Gameplay typography

Production UI uses two semantic sizes on the logical gameplay canvas.

| Role | Size | What the player reads |
| --- | --- | --- |
| Body | 36 | Dialogue, choices and command captions, headings, names, class, vitals, status, prices, accounting, descriptions, refusals and consequences |
| Hint | 29 | Bindings, gestures, paging, scrolling and other operation instructions |

Use the existing light body color (`f4f5fc`). Give headings their own line and spacing.
Use alignment to associate labels with values and the existing focus marker, border and explicit
status text for selection, danger or refusal. Keep the title artwork. Use wrapping, column width,
row height and the existing scroll regions for long text.

<a id="large-text-mode"></a>

### Fixed reading sizes

The [#2457 coverage agreement](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2457)
uses High rigor because shared presenters couple glyph layout, scrolling, focus and hit regions.
The [scene inventory](ui-scene-review.md#typography-coverage-2457) covers opening, entry, host
pages, exploration, services and battle, including art and readable diagnostics.

`StoryTheme` initializes the body size and the explicit hint label role. Field and battle use
the same Member page. Command captions, class names, Church refusals, Save consequences and recovery
diagnostics use the body role. Choices wrap and grow inside their reading areas. Footer hints
have their own space. Help puts installed gestures below the corresponding descriptions.
Artwork and developer toolbar labels have their own entries in the scene inventory.

Use the caller's existing viewport and the window owner's single fit. At 1600×900 a 36-unit
body on the 1920×1080 gameplay canvas occupies about 30 physical pixels and a 96-unit world cell
occupies 80. At native 1080p and larger gameplay sizes, the viewport reveals more of the world
with 96-unit cells. Center placement and high-resolution anchoring have separate decisions.

<a id="off-retirement-scope-2457"></a>

#### Format-1 preferences and verification

`InputSettings.Parse` serves both ordinary cold load and `--input-settings`. It accepts the
legacy optional boolean `largeText` through a setter-only JSON property. Either boolean and
absence produce the same settings and fixed layout. Invalid types and unknown members still
fail validation. Cold load and Cancel keep the original bytes. Ordinary Apply writes format 1
without the retired key and preserves unrelated settings and bindings in the draft. Display
and whole-settings reset stage the remaining preferences.

Use the [native Settings cases](../verification/host.md#fixed-reading-preference-2457) for cold
load, live layout, Cancel, Apply and independent restart. Use the [production preview](../../game/probes/previews/README.md#run-from-the-repository-root)
for representative UI and return navigation. Earlier A/B measurements describe their recorded
builds. Sustained reading comfort and behavior on untested physical devices remain **Unknown**.

### Panels and states

| Surface or state | Design baseline at native 1080p | Use and limit |
| --- | --- | --- |
| Reading panel | Shared double-gold frame with stepped corner accents and a near-opaque blue interior (`08275bf5`) | Square corners. The world may remain visible around it; terrain detail must not compete through the text. |
| Standalone button | Deep blue `102c50`, a single 1px dark-gold edge `756345` and square corners. | Hover lifts the fill to `19395a`; press deepens it to `0a2039`. Selection and keyboard focus share one 2px `d9b76f` outline and the existing marker. Disabled uses `152333` with a 1px `46505a` edge and muted text. |
| Grouped actions | System Menu, numbered slots, settings choices and preview tabs use a quiet blue edge inside the enclosing panel. | The current native row uses the same focus outline. Custom battle and service lists keep their shared frame and row feedback. |
| Selected and available | `ffe19a`, plus `›`/`▸`, outline or original selected raster | Exactly one current choice per input owner. Pointer hover is not command submission. |
| Unavailable | `8e9bab`, explicit unavailable wording and actual reason | Focus may still mark an inspectable disabled option; never recolor it as available. Do not fade the whole panel and its explanation. |
| Health, danger and error | Keep current HP/MP gauges and numeric values; explicit Low HP, Defeated or failure wording | Do not use gold for damage/error. Color supplements the existing text/icon meaning; no new palette or status authority. |

Keep ordinary panel content margins at least the existing 14px horizontal/12px vertical; use 24px
between text groups or reading and action areas, 12px between related rows, and 32px at gameplay
viewport edges. A larger portrait or service panel can use 24–32px internal padding. These are a
small spacing vocabulary, not a demand to replace every layout constant with a token system.
Use alignment and space to group content before adding another border.

In compact command rows, render 24×24 source art at nearest 3× (72×72px) and 16×24 identity
icons at 48×72px. Keep each icon's aspect ratio and both admitted frames. In the right column,
use 528×80px rows, 8px gaps and 16px panel insets. Spell levels and item slots have visible
labels. The public schematic uses text when art is unavailable. Private art stays local.
The [asset inventory](../content/presentation-assets.md#ordinary-menu-publication-and-coverage-1666)
owns resource identity.

Battle Main uses one shared blue-and-gold panel for all four vertical rows. The panel aligns
with the acting card and reader. Its blue interior shows through idle rows, padding and gaps.
A selected row keeps its gold marker, caption and selected art. An unavailable row uses the
muted caption and disabled blue (`142235`) even when focused or pointed at. Hover and pressed
feedback fill the row's hit rectangle, and pressing ends on release or cancellation. Panel
padding and gaps cover the board without activating a row. Church, field Prepare and battle
inspection Options continue to use their enclosing panels as the action surface.

In [DesignPreview](../../game/probes/previews/README.md), enter F4 and confirm the starting tile
to see normal, selected and disabled rows. Hover over Magic and hold the left button to see
the hover and pressed colors before releasing into the spell list. Back restores Main. Use L to
compare English and Chinese at 1920×1080 and 1600×900. F3 Church shows the compact rows inside
their enclosing panel. The [vertical Main observation](battle-ui-composition.md#reproduce-the-main-rows)
covers ordinary input and layout.

## Focus, action and return

**Keep item slots still.** Within the same inventory view, selectable, focused, unavailable
and read-only versions of a slot share the row bounds and the same positions for icon, slot
number/name and trailing status. Reserve these columns for empty slots and text-only fallback
too. Use color, an outline or the selected image for feedback. A marker needs its own reserved
space. Confirming a transfer may change which item occupies a slot. Moving focus or changing
which pack accepts input must leave the slot geometry intact.

```text
Normal                 Focused available       Focused unavailable
  Medical Herb  ×1     › Medical Herb  ×1      › HEAL 2   Unavailable
  light body text        gold + marker           muted text + marker
                                                 Needs 5 MP; Sarah has 3 MP.
```

The example illustrates hierarchy, not an assertion about current inventory, learned spells or
source costs. Real values and availability always come from the existing offer/query. Inspecting
a disabled choice is useful; confirming it must not commit an older valid choice. Host menus that
currently skip unavailable rows keep doing so and show their reasons in the row. Each menu keeps its own navigation rules.

Move focus along the visible collection's axis. Focus updates the marker, icon and detail together.
Battle movement uses mapped directions and Confirm. Directions move the inspection cursor freely
and cycle eligible combatants during action targeting. On pointer-enabled controls, the icon and
its label form one hit target. Back to a list restores its selected offer or slot.
Use the installed `GameInput` mappings for keyboard/pad hints and the existing complete
press/release pointer gesture. A stationary pointer does not steal directional focus. Closing,
relayout, hiding, loss of native focus and modal handoff cancel incomplete pointer gestures and
respect existing release barriers. The physical-keyboard name editor retains its separate fixed
editing keys. Do not imply controller text entry or pointer activation where a consumer lacks it.

Back removes one provisional page and restores its parent's selection. A paid transaction, used
item or accepted save does not become undoable because the panel closes. Ordinary story Cancel
cannot skip dialogue; Search result dismissal, Church decline, battle movement cancellation and
host Quit each retain their own semantics. The scene review names these differences explicitly.

## Reading without shrinking

Measure the full shaped string, portrait, choices and hints before placing the reading surface.
Keep current consumer-specific reading/reveal/acknowledgement ownership. The [dialogue exit agreement](presentation.md#coordinated-dialogue-exit-1613)
owns the coordinated end of the portrait and text window.

1. Wrap at the allocated width; grow the panel within its declared region. A long option becomes
   a taller row with its marker aligned to the first line. Cost/count columns remain readable.
2. When height is exhausted, use the existing menu scroll or story reading pages. Keep the
   focused row and fixed Back/action footer visible. Focus, scrolling and reading are separate
   from committing an action; unread text cannot cause accidental confirmation.
3. Preserve intentional source Search line boundaries and admitted translation/fallback notes.
   Do not collapse all newlines as a layout shortcut. [#1608](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1608)
   records the implemented Search correction.
4. Keep the assigned size for long text. Give unavailable reasons, prices, HP and Back sufficient
   space through wrapping and scrolling. The older bounded status-name ellipsis remains listed
   with its battle owner for the coverage pass.

Use the footer for the current action, its cost or its consequence; allow multiple lines when
needed. Keep unavailable labels visible and explain a refusal when the player tries it. Rows
that skip disabled focus still need an inline reason. Keep tutorials that teach an unfamiliar
operation; omit descriptions of the implementation. See the [scene-by-scene examples](ui-scene-review.md#player-facing-copy)
and [mapped input hints](presentation.md#minimal-contextual-hints-1544).

## Selected item descriptions

[Issue #2023](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2023)
is a Standard slice within the shared design. It covers field Party inventory and preparation
item/equipment lists, merchant stock and held-item selection, and the battle Item command page.
The selected item gets a fixed reading area with the shared 36-unit body face, word wrapping and
reserved space for empty slots or items without admitted facts. Preparation, Shop and Battle place
it below their choice list. Field Party places the reader below Magic, beside the
[full-height four-slot inventory](field-and-shop.md#current-composition). The rows,
reading area and mapped actions have separate bounds. Selection can scroll a row into view.
Changing its prose cannot change row, list or footer geometry. The same layout fits the existing
1920×1080 design canvas at smaller supported window sizes.

Party inventory uses Up/Down to inspect slots when that pane has focus and Left/Right to change
members. A complete inventory row click also inspects a slot. In field preparation and the shop,
the description follows the existing choice, including unavailable rows. In battle the acting
card and choice rows retain their position and the description shares the existing footer frame.
Range and actual refusal reasons stay readable beside the item effect, and quotes, results and
target confirmation use their own existing pages.

Use the mounted weapon, ring, recovery and action definitions for effects and numbers, and the
current actor/slot for conditions such as class eligibility or damage. Distinguish field effects
from battle effects. Keep descriptions short and localize complete phrases in the UI catalog.
Battle Magic and field Prepare Magic use the same fixed reader for
[selected spell descriptions](battle-ui-composition.md#selected-spell-descriptions).
The row identifies the level and nominal MP. The reader explains the effect, targeting and
current restriction.
Names use the existing display catalog. Where gameplay has no bound effect or purpose, leave the
item prose blank.

[#2483](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2483) is a Standard slice
across the shared query, bilingual reader and one private display-name revision. Special promotion
materials show the two classes and minimum level from the
[church promotion rules](../application/church-promotion-design.md). Their prose describes the
material carried by the party, independent of the selected holder. The five rows share the
same localized sentence. Wooden Panel and Cotton Balloon replace the generic map-effect hint
with a field Use instruction. The Panel names the recess in Ribble's tree and the required
position and facing. The Balloon names the marked table edge past the Desktop Kingdom guard.
Both are steady descriptions of the admitted purpose. Positions, flags and consumption stay
with the [Ribble](../application/ribble-sword-rohde.md) and
[Desktop Kingdom](../application/cotton-balloon-floor-world.md) rules.

### Reproduce the Simplified Chinese Wooden Panel candidate

Load the registered input configuration from the task checkout. Use the retained
`campaign-zh-cn-elven-village-v1` display role as the predecessor and the registered full-text
name authority as the identity check. The producer accepts a fresh ignored directory.

```powershell
. ./local/private-inputs.ps1
$base = Join-Path $env:SF2_SHARED_INPUT_ROOT 'media/display-catalog/campaign-zh-cn-elven-village-v1/world.zh-CN.json'
$names = Join-Path $env:SF2_SHARED_INPUT_ROOT 'sources/localization/v1/full-text/names.zh-CN.jsonl'
$out = Join-Path (Get-Location).Path 'local/item-purpose-review/catalog'
uv run python -m sf2tool.remake_localization --scope wooden-panel-name `
    --base-catalog $base --names $names --output $out
if ($LASTEXITCODE -ne 0) { throw 'Catalog derivation failed' }
$old = [IO.File]::ReadAllText($base)
$new = [IO.File]::ReadAllText((Join-Path $out 'world.zh-CN.json'))
$row = '{"namespace":"name.item","index":112,"text":"木板"}'
$replacement = '{"namespace":"name.item","index":112,"text":"木质面板"}'
if ([regex]::Matches($old, [regex]::Escape($row)).Count -ne 1 -or
    -not [string]::Equals($old.Replace($row, $replacement), $new, [StringComparison]::Ordinal)) {
    throw 'Expected one Wooden Panel name change'
}
```

**Confirmed.** The private candidate differs by exactly that name, preserving the order and
content of all 2,383 messages, including 60000–60003 and the #2407 and #2514 additions. The
production `DisplayCatalogReader` admitted both catalogs against the selected 27-encounter world,
each with 204 names and zero diagnostics. The three Ribble guidance rows use 木质面板 in the UI
catalog. Script IDs 2248, 2254, 2260–2262, 2265 and 2266 refer to the shipboard plank and retain
木板. The candidate is a separate display-role publication for the release owner to review under
the [role selection workflow](../content/asset-production-guide.md#7-validate-a-candidate-and-request-selection-cutover).

### Selected item-purpose display revision

The [selected display role](../content/metadata/selection.json) is
`campaign-zh-cn-item-purpose-v1`. It contains a new independent catalog file reproduced with the
command above and byte-equal to the accepted candidate. Only `name.item/112` changes from 木板
to 木质面板; all messages, other names and their order remain unchanged. Gameplay, opening and
entry keep their existing selections. All 12 Debug bindings and 200 Windows input keys resolve;
only the catalog payload changes. The 2,855-row role-relative metadata projection is unchanged.

The actual production reader admitted the published input against `field-search-v1`: 27 encounters,
2,383 messages, 204 names and zero diagnostics. Publication adds 238,028 independent bytes and
does not depend on task scratch. Native evidence above belongs to the byte-identical candidate;
this cutover is not another native run, Windows export or player-install verification. For rollback,
select the retained `campaign-zh-cn-elven-village-v1` display role; the other roles and metadata
table stay unchanged. That rollback restores the old item name while the newer UI guidance still
says 木质面板, so use the new role with this UI unless deliberately diagnosing the previous name.

### Observe the selected item pages

Build Debug and load the registered local inputs as in the
[locked .NET workflow](../development-and-verification.md#locked-net-workflow). Use the existing
[Map16 package selectors](../application/opening-session-lifecycle.md#reproduce-the-map16-observation)
for the world, scene, entry and opening inputs. Run each case once in English at 1920×1080 and once
in Chinese at 1600×900. Use fresh checkout-local APPDATA, LOCALAPPDATA, TEMP/TMP and output, with
a fresh namespace under the registered disposable save root for each process.

| Case | Controlled start and ordinary input |
| --- | --- |
| `party` | Copy the `start` document from `handoffs/issue2035/galam-town-v1/return-writer.json` to checkout-local scratch. Set its position to (35,26) and facing to 1. Open Member from the field list, Tab twice to Items, click slot 2, choose slot 3, and change holder with Right. Open Prepare → Equip, examine the first two slots and Cancel all the way back. |
| `shop` | Use the same approach for the F663 Galam item counter. Talk, browse Herb and Seed, change recipient and decline the purchase quote. Return to the same stock row. Browse Sell and Repair slot selections for the first two holders and Leave. |
| `battle` | Prepare the disposable Battle02 record below. Continue it at the title, confirm movement in place and open Item. Browse the equipped weapon, damaged ring, Herb and empty slot. Cover Item with the host Menu, Resume, open the Herb target page, then Cancel to Item, actions and Movement. |

For the controlled battle pack, read the existing `issue2049-stable-battle2/sf2-opening/slot1.json`
under the disposable save root. Decode the envelope's base64 `payload` as UTF-8 JSON. In
`data.battle.actors`, select `actorId=ally-1`, the saved queue owner. In both
`loadout.value.items` and `progress.value.sourceLoadout.value.items`, replace
`[214,15,0,123]` with `[214,276,0,127]`. The second word is a bare damaged Protect Ring.
Retain the recorded class, equipped weapon and actor stats. Serialize the payload as UTF-8 JSON,
base64-encode those bytes and compute their SHA-256 for the envelope's existing `sha256` field.
Write the envelope to slot 1 in the fresh namespace only. This controlled starting pack permits
a long description and an empty slot in the same selection without performing a Use.

Set `SF2_ITEM_DESCRIPTION_CASE`, `SF2_ITEM_DESCRIPTION_LANGUAGE` (`en` or `zh-CN`),
`SF2_ITEM_DESCRIPTION_RESOLUTION` (`1920x1080` or `1600x900`) and
`SF2_ITEM_DESCRIPTION_OUTPUT` to a fresh ignored report. For the two field cases select the
checkout-local start with `SF2_ITEM_DESCRIPTION_START`. Use an input settings file with
`formatVersion=1`, the matching `language`, `textMode="instant"` and the default mappings.
Launch with the isolated runtime selections above.

```powershell
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --quit-after 3600 `
    --path remake/game --script res://probes/engine_item_description_observation.gd `
    --log-file $nativeLog -- --input-settings $settings
```

The [native observer](../../game/probes/engine_item_description_observation.gd) reads the running
host's current selection, contents, 36-unit body font, wrapped minimum height, layout and scroll state.
It compares live packs, gold and flags and checks the disposable battle file after Continue.
Native window-manager behavior and human reading comfort remain **Unknown**.

For the #2483 modes, use the current selected world, a disposable supported field snapshot and an
explicit `--load-save` user argument. Use an external disposable preferences namespace with
`formatVersion=1`, `language="en"` and `runInBackground=true`.
Set `SF2_DISPLAY_CATALOG` to the candidate and select the mode with
`SF2_ITEM_DESCRIPTION_CASE` and a fresh `SF2_ITEM_DESCRIPTION_OUTPUT`.

| Mode | Controlled field input and packs in slot order |
| --- | --- |
| `purpose-ribble` | Map8 (15,19), Up, after acquisition (F152) with F731 clear. Bowie holds his equipped sword, Medical Herb, Wooden Panel and an empty slot. |
| `purpose-desktop` | Map22 (25,11), Up, after the reward chest (F212/F522/F776–778) with F779 clear. For the reader, Bowie holds Pegasus Wing, Warrior Pride, Silver Tank and Secret Book. Sarah holds Vigor Ball, Cotton Balloon, Medical Herb and an empty slot. Promotion materials here are controlled inventory. |

Use the existing [controlled progression start](../verification/debug-port.md#preparing-a-progression-start)
and v6 reader against the selected world. Build the two disposable reader inputs from the
`OpeningNewGameReader` party with seeds 305441741 and 305397760. Keep the source spell books,
use the slot overrides above, and set gold to 60. Begin with `entity-0`, speed 32, the admitted
map base palette, the New Game text settings, a zero step counter and Map3 refuge. Use the party's
New Game policy for the settled field record. The samples use these controlled story flags.

- Ribble uses F0–10, F32–42, F458–465, F508–515, F64, F67, F68, F80, F152, F411, F700–702,
  F705–710, F712–716, F718, F728–730, F732 and F799.
- Desktop adds F11–14, F43, F65, F147, F212, F466–472, F516–522, F725, F731, F751,
  F774 and F776–778.

At ordinary field control, settle ambient actions with `WaitAtInput` and acknowledge pending
sprite requests by slot and request ID. Use `GameSession.CaptureFieldSnapshot` and
`OpeningSaveJson.WriteRecord` for the v6 input. Set `$seed` to that file in the disposable run
namespace and run the observer with the matching mode.

```powershell
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --path remake/game `
    --script res://probes/engine_item_description_observation.gd -- --load-save $seed
```

The probe checks the objective at field control, then opens Member → Items. The reading area
must contain the complete prose at 36 in English and Simplified Chinese. The probe
switches language through ordinary Settings and compares flags, packs and gold on return
from each pass.

**Confirmed in the earlier dual-size Godot 4.7.2 Mono run.** Ribble showed the same instruction and selected item name in
the inventory and objective for each locale. Weapon, recovery and empty rows provided the
comparison. Desktop showed all five class pairs and the church level requirement, including
the Silver Tank with a different-class holder. Both locales showed the Balloon's next action.
The Desktop readings used at most 165px of the existing 196px area with zero scroll. Both
samples returned to ordinary input with the same packs, flags and gold.

The first two Ribble attempts stopped at the menu because Escape is shared with System Menu.
Using the installed Cancel key distinct from System Menu passed in the third attempt. The first
Desktop run found 221px wrapped descriptions in Large Text. Shorter promotion and English
Balloon copy fit the original reader in the follow-up. System Menu → Quit in that follow-up
exited 0 with an ObjectDB warning about two instances. The cause is **Unknown**.

## Layout that preserves the world

The [desktop window policy](presentation.md#window-support-and-recovery-1455) fits the 1920×1080
design canvas into supported smaller clients down to 1600×900. Gameplay uses native coordinates
when width ≥1920 and height ≥1080, with 96px world cells and
ordinary sprites at nearest 4×. Larger supported native windows, including 2560×1440, 3840×2160
and wider aspect ratios, reveal more world; fonts and icons do not automatically double at 4K.
Current presenters use the active viewport's bounds and their own edge or center anchors.
Entry always fits its 16:9 canvas. Settings and Help inherit the active caller’s canvas.

Choose the overall composition by what the player needs to see during each step.

| Player task | Subject to protect | Active components |
| --- | --- | --- |
| Meet someone, then choose | Witch artwork keeps its full rectangle | Right-column greeting gives way to actions. |
| Read while watching the world | Speaker or searched object | Stable top/bottom reading frame with optional portrait and choices. |
| Compare services and goods | Priest or merchant | Side list with labeled actions. A quote replaces the list. |
| Decide on a battle action | Acting unit, candidate cell or target | The acting card heads the Main or child list. The recipient card and board take over during targeting. |

The [battle composition](battle-ui-composition.md#world-marks-and-panel-placement) defines the
battle grid at 1920×1080. Keep the host Menu and the projected subject clear on the fitted smaller
canvas and larger native viewports.

| Phase | Components and placement |
| --- | --- |
| Movement | Quiet round and a movement hint support the shared cursor and cyan field. Traversable ally cells have an edge and legal stops also have a fill. |
| Main and spell/item lists | A measured acting card heads the 560px decision column. Main uses four labeled vertical rows above the blue reader. Magic and Item replace them with scrollable rows. The fixed footer contains descriptions, refusals and the mapped actions. |
| Choose a target | The selected recipient takes the card. The cursor denotes the legal candidate, with one reach and effect field. Back retains the previous command, spell level or item slot. |
| Free inspection | The shared 36-unit body card aligns the name left and admitted class and level right, moving the role below when the header needs more width. HP and MP sit below the header. A separate frame 12px beneath the unit card shows coordinates and land effect. Empty ground shows the terrain frame alone. [Battle composition](battle-ui-composition.md#terrain-panel-beside-the-focused-unit) |
| Action playback and outcome | Decision windows retire. Actual close-up participants and their messages own the scene. Resize refreshes the art, cards and reader around the retained delivery state. |

At supported sizes, move the card and footer together when the preferred column would cover the
subject. Wide values can expand the measured card and long text scrolls inside the reserved reader.

Entry uses its established Witch art and right-column reservation instead of this battle grid.
Field dialogue keeps its stable top/bottom speaker avoidance. Church and Shop position their services beside the visible provider.
Party and Settings use working panels. The [scene review](ui-scene-review.md) applies these rules.

### Relative menu placement at high resolution (#2457)

**High rigor.** A shared anchor change affects drawn geometry, native hits and covered pages
across the host, field and battle canvases. The proposed default preserves the 1080p composition
and brings corner controls inward as the native viewport grows. This section owns the placement
rule and implementation boundary. [#2457](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2457)
owns reading sizes and relative placement. [#2551](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2551)
owns central workspaces for item preparation, trade and Caravan content. The
[display contract](display-composition-contract.md#viewport-and-visible-group-contract) owns layer
order. World framing and the intermittent [#2434](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434)
pointer report have their own verification boundaries.

#### Confirmed placement and input owners

| Mounted role | Current geometry and hit owner | Proposed reach |
| --- | --- | --- |
| Host corner entry | `GameRoot` mounts the native 160×56 Menu button at top-right with a 32-unit inset. Its Control rect also excludes gameplay pointer routing. [Host entry](host-ui.md#persistent-menu-entry) | Apply the safe area to the button and keep its tooltip attached. Use the same reservation when laying out neighbors, including while covered. |
| Field shortcut and light commands | `ExplorationDialogueView` mounts Adventure inside `ContextHint` (1440-unit width cap, centered, 32 above the bottom). `FieldMenuView` picks its live HBox rect and uses `FieldServiceMenu`, which caps width at 560, starts 112 from the top and can flip across the projected player. Shop root shares this control. Church draws its service panel separately at the same top/right offsets. | Move Adventure with its composite footer, the four field commands and the Shop root list. The Church service panel keeps one dock through its current root and inline service steps. |
| Battle commands and subject cards | `BattleSessionView` mounts `BattleCommandMenu`. `BattleMenuLayout` aligns the card, Main/child rows and description as one stack, with 560-unit base width, measured name growth, subject exclusion and a bottom reader. Rows use live rectangles clipped to the reader where applicable. `BattleInspectionOptions` uses a 556-unit right panel at y=160. Cursor hover/terrain and close-up cards have independent presenters. [Battle composition](battle-ui-composition.md#world-marks-and-panel-placement) | Move the decision stack and Options. Keep the Cursor cards tied to their projected unit or cell and close-up cards tied to their scene. Reserve Menu clearance wherever measured rects intersect it. |
| Content and map workspaces | Field/battle share `MemberPageView`. `FieldActionView` also mounts `FieldServiceMenu` inside preparation. Shop, Prepare and Caravan use `FieldChoicePanel` and some use `FieldPackPanel`. F8 Map uses the inspection viewport and depends on its overview rect for cell picking. | Keep Member, preparation, Shop content and the Caravan phase stack on their existing layouts. Fit F8 Map around the new Menu reservation if they intersect, with its marker and pointer conversion derived from the fitted map rect. |
| Reader, modal, hints and recovery | Field speech and battle readers own subject avoidance and reading state. System, Settings and Help use centered containers. Numbered slots and entry art use the caller’s composition. `WindowSupportHost` covers with `WindowRecoveryView` when either native client axis fails the minimum. | Keep centered and entry compositions, reader and recovery rules. Resolve a demonstrated Menu intersection in the affected presenter. Passive tips, the board edge-pan band and full-view shades retain their own bounds. |

`WindowSupportHost` selects CanvasItems/keep for entry or supported gameplay below either design
axis. At or above both design axes, gameplay uses native viewport coordinates.
[Window policy](presentation.md#window-support-and-recovery-1455)
`WorldViewportLayout` continues to frame the full gameplay view with 96-unit cells.
Use the production viewport rect as the only geometry input. Log actual desktop client, viewport,
stretch and reported DPI separately. The OS client excludes window chrome. At a fitted
1600×900 client, the one 5/6 transform makes 36/29 logical units approximately 30/24.2 client
pixels and 96 world units 80. At larger native sizes the factor is 1. Record DPI as observed. Godot already maps pointer input into viewport coordinates. The
[battle observation](battle-ui-composition.md#decision-and-inspection-reading-sizes-2457)
reports a 3560×2089 native client and viewport, and preserves a headless receipt with a zero
system client. The [Settings record](../verification/host.md#fixed-reading-preference-2457)
records 192 DPI for its sampled Windows clients. The F1–F10 preview always mounts a 1920×1080
`ProductionViewport` and maps its own picture once below the toolbar.

#### Options on the same clients

**Inferred — geometry examples.** Use a 560-wide right command column at the existing (1328, 112)
design position. A scales its 32 right gap and 112 top gap by the respective viewport ratios.
B centers a 1920×1080 placement rectangle and uses the same design offsets inside it.
C adds 160 to the right inset and 90 to the top once both axes reach 2560×1440. Each retains
the same logical width. The last column gives A/B/C horizontal distance from viewport center
to the center of the 160-wide Menu button using the corresponding right gap. Values other
than the first row’s client conversion are viewport units, rounded to one decimal where needed.

| Client → production viewport | Current column (x, y) | A relative gaps | B centered area | C one breakpoint | Menu center reach A / B / C |
| --- | --- | --- | --- | --- | --- |
| 1600×900 → 1920×1080 | (1328, 112) | (1328, 112) | (1328, 112) | (1328, 112) | 848 / 848 / 848 (706.7 client px each) |
| 1920×1080 → 1920×1080 | (1328, 112) | (1328, 112) | (1328, 112) | (1328, 112) | 848 / 848 / 848 |
| 2560×1440 → 2560×1440 | (1968, 112) | (1957.3, 149.3) | (1648, 292) | (1808, 202) | 1157.3 / 848 / 1008 |
| 3560×2089 → 3560×2089 | (2968, 112) | (2940.7, 216.6) | (2148, 616.5) | (2808, 202) | 1640.7 / 848 / 1508 |
| 3440×1440 → 3440×1440 (ultrawide) | (2848, 112) | (2822.7, 149.3) | (2088, 292) | (2688, 202) | 1582.7 / 848 / 1448 |

At 1600×900 the column begins at approximately (1106.7, 93.3) in client pixels.
All three retain a 560-unit panel (466.7 client px at 1600×900), with 528 units between
two 16-unit field insets. Long EN/zh-CN text still measures, wraps and scrolls at 36/29.
A leaves the near-4K frame less than 60 units from the right edge. Its growing top gap needs
a matching height budget and an atomic update of the frame and hit rect on resize.
C creates a 160×90 jump from a one-unit threshold crossing. Focus can stay on the same
row while the former pointer position leaves it. The first rendered frame and hit geometry
must switch together. C also leaves the center-to-menu travel growing beyond the threshold.
B bounds the travel and reuses the line and reader budgets at 1080p. It gives up the extra native
height for the docked reader and can move panes over a subject that the current edge location
clears. The existing side-choice and scroll paths must work at the inward position.

#### Default and compatibility

Use **B**, a centered placement area of size `min(viewport.Size, (1920, 1080))` componentwise,
with origin `viewport.Position + (viewport.Size - area.Size) / 2`. Normalize design anchors in
this area. Keep 32 units for the Menu top/right and the default bottom and side insets,
112 for the command stack top and 160 for Inspection Options. The area
supplies coordinates only. Its 32-unit inside inset yields a maximum ordinary dock span of
1856×1016. Menu center stays within 848 horizontally and 480 vertically of viewport center
(about 975 diagonally) on the baseline or larger viewport. At 3560×2089 the Menu right inset
from the client is 852 and its top inset is 536.5. Use measured widths within the available
span, preserve constrained readers and existing scroll affordances, and fit the outer frame
after long hints wrap. Keep the full viewport available to the board and its coordinate mapping.

Field and battle decision stacks try the preferred side and then the other side against the
live subject rect, with the current protection padding. Keep a card, command rows and reader
together when flipping. Subject-driven cards and speech retain their current anchoring and
full viewport clamp where the owner uses it. Check for intersection with the Menu rect
extended 24 units downward to retain the existing clearance. For example, the current F8
Map starts at y=112 at 2560×1440 and spans the new Menu rect at (2048, 212), 160×56.
In that case raise the map's top bound to y=292 and recompute its size and marker conversion.
Use the same local clearance for an intersecting right close-up or Cursor stack, retaining
their reader and subject exclusions. If a measured
decision stack cannot clear the Menu and its subject in either side of the area, try the
existing viewport-edge placements against the same exclusion rects before retaining the owner's
existing legal fallback. Keep the input-owning controls visible and the protected board pick
free where an existing legal placement permits it. Validate an actual overlap case before
broadening any subject owner's geometry.

A supported wide-but-short window continues through the existing uniform fit and any letterbox
offset. At 2560×900 that gives a 1600×900 picture with 480 client pixels on either side.
An active gameplay client below 1600×900 on either axis goes through the existing pause/recovery
and restoration flow. Entry retains its fit. Geometry is recomputed from the admitted viewport
when restoring. Keep the current caller, focus, selected row/slot/target, draft and readable
scroll position. Reflow may clamp the scroll or reveal the selected row inside its clip.
Expire interrupted gestures on viewport or physical transform changes, including resize while
covered, and require fresh input. The [format-1 compatibility](#off-retirement-scope-2457)
and [two text roles](#gameplay-typography) continue through the same paths.

#### Implementation preflight and acceptance

This design slice owns only this document. Implementation follows independent acceptance and
serializes the following candidate ownership. Other pages can link to this rule during their own
updates. Geometry is disposable and derived at the existing arrange boundaries.

1. **Shared geometry and host.** Add the small pure rect calculation and Menu reservation in
   [PresentationCanvas](../../game/src/UI/PresentationCanvas.cs) alongside its existing viewport
   boundary, reusing the insets in `StoryTheme.cs`. Keep its three full-size canvas roots and
   the existing Control hierarchy. [GameRoot](../../game/src/GameRoot.cs) places the same button
   on mount and size change. `WindowSupportHost.cs` stays responsible for scale and recovery.
   Refresh before the first render and after the viewport transform is applied. Keep native GUI
   picking and the host exclusion check on the same live button rect. Invalidate a press on
   resize even if its release still lands inside the new button.
2. **Field.** Scope the new area to `ExplorationDialogueView.cs` and `ContextHint.cs` for the
   Adventure footer, `FieldMenuView.cs` and `FieldServiceMenu.cs` for the field and Shop root
   list, and `ChurchServiceView.cs` for the existing service dock. Opt in the field and Shop
   mount points explicitly (`ShopServiceView.cs`). A shared default would also relocate
   `FieldActionView` and its choice/pack subtree. Serialize the shared list and service files
   with #2551 and any active #2556 service work. Use the existing `ExplorationSessionView`
   layout-only resize path so covering the page cannot postpone geometry until processing resumes.
   Choose the final dock before assigning Position. Moving to the right and back on every arrange
   would emit rect changes on an otherwise stable left dock and cancel its pointer press.
3. **Battle and observer.** Start from `BattleMenuLayout.cs`, `BattleInspectionOptions.cs` and the
   existing `BattleSessionView.cs` resize route. Use `BattleInspectionView.cs` for Map clearance,
   `BattleInspectionPointer.cs` and `BattleSceneView.Compact.cs` for local card clearance where
   required by the measured host intersection. Refresh the moved geometry and existing pointer
   invalidation together. Keep the world and board phase owners. Adapt the existing
   [clearance observer](../../game/probes/gameplay_menu_clearance.gd), whose exact edge assertion
   encodes the current 32-unit viewport inset, and the directly affected cases in
   `engine_field_service_ui_observation.gd`. Keep exact baseline, current Control hit rect,
   subject separation and return assertions. The prior Map/Menu and close-up/Menu overlap are
   recorded at the [clearance owner](ui-scene-review.md#reproduce-gameplay-menu-clearance).

**Static acceptance.** At 1920×1080 the selected anchors resolve to the existing positions.
Check the offset arithmetic, field opt-ins, three canvas roles, width and reader budgets, live
rect hit sources, unchanged projection extent, and mount/resize/dispose paths. The implementation
also runs the adapter compile gate. Placement must be free of session and settings writes.

**Production demo.** Use F7 Adventure/field commands, F4 Main → Magic or Target → Back,
F8 Cursor → Options → Map → Back and F10 System/Settings → covered caller. Use one F3 root
and quote round trip for Church's separate dock. F7 exercises the list shared by the Shop root.
Use a long refusal or name, both language roles, and mapped focus, scroll and Back. The
F1–F10 picture proves the reference composition and routes. A resized outer preview window
still has a 1920×1080 internal canvas. Preserve the
[#2570 red and corrected F10 receipts](ui-scene-review.md#fixed-reading-preview-2457), including
the 1562-unit first-frame panel failure and corrected 800×920 System panel.

**Native acceptance.** Reuse the [host native pointer route](../verification/host.md#native-system-menu-button-hit-area)
and the [native command resize observer](battle-ui-composition.md#decision-and-inspection-reading-sizes-2457)
on ordinary Main with matching controlled samples. Sweep 1600×900 → 1920×1080 → usable near-4K on
one open battle/host path. Use 2560×1440 for Map clearance and sample the right close-up in
that route if its placement changes. Use one non-16:9 client for the field or battle dock.
Record actual native sizes, first renderer
pre-draw and settled rects, live row/clip bounds, a protected subject and one resize back.
At a moved Menu location compare the actual desktop click inside with a click outside and a
pre-resize press released after moving. Check a row gap or clipped row against the same negative
case. Confirm unchanged command/target/scroll ownership through cover and Back, then send fresh
input. Reuse the [window recovery route](host-ui.md#window-recovery) once around a covered
caller below the client floor and back. Review errors and the ordinary adapter output.
Sample one zh-CN long reader and one EN long reader across the demo and native runs.

First native geometry, mixed-DPI picking and physical reading comfort for the proposed
anchors remain **Unknown**. This preflight reads source and accepted receipts. Runtime
observations are for the implementation gate.

## Motion, composition and modal ownership

For an available focused command, alternate its admitted frames every 250ms while focus remains. Keep the label, hit area and outline steady. Reduced Flash holds the selected frame. Unavailable commands and spell/item identity icons remain still. Any focus
movement stays inside the item, clear of the name, neighboring items and hit bounds.
HP/MP follow committed state immediately; a UI flourish cannot postpone a scene acknowledgement.
Existing title/story/effect clocks retain their owners. Use direct panel transitions by default;
do not introduce a decorative fade that masks a lifecycle or input bug.

World terrain/actors, local weapon composition and UI overlays are different responsibilities.
Keep the existing world / `BattleUi` / `FieldUi` / `HostUi` roles and scene-owned visibility.
The [display contract](display-composition-contract.md) owns layer ordering.
[Weapon-frame composition](battle-scenes.md#weapon-frame-composition-1620) owns front/back,
offset and flip within the combatant.

At most one gameplay page accepts input. An allowed host Menu covers it, owns its own pause and
input, and returns to the same selection/reading state. Subpages hide the parent host controls.
Window recovery hides those covered host views, owns recovery actions and restores the retained
page before gameplay can resume. A veil is only visual; it never supplies pause/input protection.
Stopped-scene feedback remains readable above world fades and does not invent a retry.

## Production and human review

The [playable scene review](ui-scene-review.md#scenes-in-the-playable-demo) connects F1–F10
to their deployed controls. The reviewed layouts establish the design reference. The production
owners record actual inputs, geometry and returns. For ordinary-game readability, physical
devices and desktop focus, use the [short play route](ui-scene-review.md#short-play-route)
and [human review](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1456).
