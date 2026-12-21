# A Shared Visual Language

This is the remake's design system for shared surfaces, reading, input and layout
([#1616](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1616)). The accepted
design reference is the production preview at 1920×1080. Use the
[scene index](ui-scene-review.md#scenes-in-the-playable-demo) for page specifications and
[UI architecture](ui-architecture.md) for implementation responsibilities.

**High rigor.** Shared controls and geometry affect glyph layout, focus, hit regions, and
cover and return across host, field and battle. Page specifications own their caller's
actions, availability, transaction results and return.

## Components

| Component | Contents and states | When to use it |
| --- | --- | --- |
| Command item | Admitted original icon, persistent localized name, focus marker. Align an amount, level, MP cost or slot when it distinguishes offers. Unavailable items keep their name and status. | A choice in a list, bar or diamond slot. Entry and host actions can use text alone. |
| Choice list or command bar | One ordered set of items. Up/Down moves focus in a vertical list, Left/Right in a horizontal bar. Confirm selects the focused offer. Retain the caller's initial choice. | Right-hand lists support commands, submenus and long labels. Horizontal choices suit an attached dialogue question. |
| Contextual detail | Show a cost, consequence or actual refusal reason when the item leaves a question. A self-explanatory command needs only its label. | Beside the current collection. Allow for a long reason without displacing focus. |
| Dialogue frame | Body, supplied portrait, choices only in a real choice phase, generous inner padding (`36×32px` default / `28×24px` compact, with portrait nod headroom). Mapped operation hints live in the global bottom `ActionHintBar`. | Greeting, story, Search and battle messages. Preserve each reader's reveal/page/acknowledge behavior. |
| Confirmation prompt | Identify the person, item or slot, exact price or consequence, and existing confirm/decline actions. Retain the caller's safe default. | Replace the previous group during a quote, overwrite or other existing confirmation step. |
| Status card | Stable identity, HP/MP gauges and numeric values. Show the actual acting, targeted or inspected unit. | Keep a card while its person matters to the decision or presentation. |

These roles use existing presenters. The owning session or host supplies offers, availability,
prices and transaction state.

## Scope, evidence and boundaries

**Confirmed — accepted design and source structure.** The remake uses shared framed readers,
labeled controls, localized names and independent operation hints across the admitted entry,
host, field, service and battle views. The [UI architecture](ui-architecture.md) identifies
implementation owners. The [original common-menu input contract](../../../docs/research/presentation/common-menus.md#confirmed-input-contracts)
and [battle action contract](../../../docs/design/contracts/battle/battle-functions-control-flow.md)
trace original selection and command meaning. The vertical list is a remake design.

Production and historical observations apply to their recorded caller, build, language and
window size. **Unknown:** sustained reading comfort and behavior on untested physical display
and input combinations. The [scene index](ui-scene-review.md#scenes-in-the-playable-demo)
links the evidence for each page.

## Surfaces and hierarchy

Use the existing licensed bundled font and current English/zh-CN display admission.
The SF2-inspired gold-and-white frame covers panels, popups and tooltips. Entry and host action buttons
keep the square journey treatment. Preserve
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

The 36/29 roles apply across mounted production readers and controls under
[#2457](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2457). Wrap choices in
their own reading areas and reserve space for action hints. Artwork and the developer preview
toolbar have their own presentation. See the [coverage inventory](ui-scene-review.md#typography-coverage-2457)
for the sampled surfaces.

Use the caller's viewport and the window owner's single fit. At 1600×900 the 1920×1080
canvas is fitted at 5/6. Body and hint measure about 30 and 24.2 client pixels and a 96-unit
world cell measures 80. Native gameplay at 1920×1080 and above keeps world canvas 0 in native
viewport pixels (96-pixel world cells, revealing more map/battlefield) while UI canvases 1–3 run
under [decoupled logical UI scaling](#relative-menu-placement-at-high-resolution-2457).

<a id="off-retirement-scope-2457"></a>

#### Format-1 preferences and verification

The fixed layout is the same for absent, true and false legacy `largeText` in valid
format-1 preferences. Cold load and Cancel retain the original bytes. Apply omits the retired
key and preserves unrelated draft values and bindings. Display and whole-settings reset stage
the remaining preferences. See [Settings responsibility](ui-architecture.md#settings-and-its-children),
[compatibility checks](../verification/host.md#fixed-reading-preference-2457) and the
[bounded production preview record](ui-scene-review.md#fixed-reading-preview-2457).
Earlier A/B measurements apply to their recorded builds before
[the fixed-reading cutover](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2570).

### Panels and states

| Surface or state | Design baseline at native 1080p | Use and limit |
| --- | --- | --- |
| Reading panel | Project-authored SF2-inspired 4-way symmetric 9-slice frame (`96×96`, `16px` corners/margins, `64×64` tiled interior on both axes): outer black ink → burnt amber shoulder → uninterrupted sun-gold rail → crisp pure-white highlight band → burnt-amber inner rim (`0..9px` straight edges), with continuous gold-wrapped corners cradling a hollow black-and-amber corner triangle accent and a reverse-45° white-and-amber chamfered inner corner (kept strictly inside `0..13px` corner zone, clear of `14×12` text insets), framing a calm, uniform matte royal-cobalt interior (`#09256d` / `#0b2564`, ~96%–97.5% alpha) with a crisp 2px recessed top/left cast shadow (`#2789`). `original` graphics mode renders bold 2× retro-crisp bands on clean cobalt; `hd` mode renders smooth 1px metallic bevels, a subtle 1px bottom/right recessed bevel, and an ultra-fine 1:1 tiled matte bookcloth micro-weave (`<= 1.5%` contrast, zero linear/radial gradient) with identical layout margins. | Rounded outer corners with chamfered inner corners and clear square text insets. The world may remain visible around it; terrain detail and micro-texture must not compete with `#f4f5fc` body text or Chinese glyph strokes. |
| Recessed sub-card & slot | Recessed royal-navy secondary card (`#081b47d8`, 1px `#2d5291` edge) and interactive slot (`#102b66e6` idle / `#1a428ef2` + 2px `#e8be4e` gold selected) via `StoryTheme.SubCardStyle` / `SlotSurfaceStyle`. | Secondary visual tier inside reading panels so grouped attributes and slots organize information without competing with the outer gold-and-white frame. |
| Bottom-bar tactile button & keycap pill | Elevated royal-sapphire chip (`#184296` secondary / `#1f51ad` primary, `1px` cool-blue `#618ee0` or warm-gold `#d4aa46` edge, `5px` radius, soft 2px drop shadow) paired with dark-navy keycap pills (`#07183e`, `1px` `#4f78c4` edge, `4px` radius, `29px` `#ffd86a` text) via `StoryTheme.CreateActionBarButton` / `KeycapPillStyle`. | Clickable shortcut and footer controls inside gold-framed bars (`ActionHintBar` right capsule for field Adventure, battle inspection Back, modal Back/Close, and System Menu, plus `MemberPageView`'s single-bar `PartyFooter`): clearly readable as pressable buttons while harmonizing with the surrounding gold frame and keycap-pill hint strip without competing double gold borders. |
| Standalone button | Regal royal sapphire `123274`, a single 1px antique-gold edge `b58d34` and square corners. | Standalone non-list triggers (for example inspection Back, opening skip, and name-entry buttons) lift to `1e4999` with a `e8be4e` gold edge on hover and deepen to `0d265e` on press. Selection illuminates to `1a428e` with a 2px `e8be4e` gold outline and the existing marker. Disabled recedes to deep royal-navy `091c4a` with a 1px `223c70` edge and cool steel-blue text. |
| Grouped actions | System Menu, numbered slots, settings choices, help pagination, window recovery and preview tabs use royal sapphire `123274` with a calm `2f579e` cobalt edge inside the enclosing panel, illuminating to `1a428e` + 2px `e8be4e` gold when selected. | List and menu rows have no separate hover-only highlight (`hover` matches `normal` and selected states); moving the pointer directly updates the single illuminated gold selected state (`#2786`). Custom battle and service lists share the same unified selection rule. |
| Selected and available | `ffe68f`, plus `›`/`▸`, `e8be4e` outline or original selected raster | Exactly one current choice per input owner. Pointer hover is not command submission. |
| Unavailable | `7b92b8`, explicit unavailable wording and actual reason | Focus may still mark an inspectable disabled option; never recolor it as available. Do not fade the whole panel and its explanation. |
| Health, danger and error | Unified `28px` flat-solid HP/MP gauges (`1–100` growth + `>100` threshold color overlay, HP emerald/gold/cyan/amethyst/pearl with `≤25%` coral-red low-HP warning; MP azure/ice-teal/violet/gold/pearl) + inline framed gold `EXP` micro-bar beside Level (`#2369`); explicit Low HP, Defeated or failure wording | Do not use gold for damage/error. Color supplements the existing text/icon meaning; no new palette or status authority. |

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

An enclosing command panel groups the rows as a single surface. Its interior shows through
idle rows, padding and gaps. Compact action rows do not paint a separate hover-only fill;
pointer motion updates the single gold selected state directly, while `224ea0` marks an active
press. An unavailable row keeps its muted caption and `091c4a` recessed fill when focused or
pointed at. Feedback fills the row's hit rectangle, and pressing ends on release or cancellation. Panel padding and gaps can shield the world without
activating a row. See the [Battle Main](battle-ui-composition.md#vertical-battle-main-2090),
[Church](field-and-shop.md#church-services), [Prepare](field-and-shop.md#prepare-commands)
and [inspection Options](battle-ui-composition.md#battlefield-options) specifications.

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

These are example values. Take actual values and availability from the existing offer or query.
When an unavailable row can receive focus, its Confirm leaves the transaction state intact.
When navigation skips such a row, keep its explanation visible.

Move focus along the collection's visible axis. Update the marker, icon and detail together.
On pointer-enabled controls, the icon and label form one action target. Use the installed
`GameInput` mappings for hints and accept the caller's complete press/release gesture. Across list
and command menus (`#2786`), gliding the pointer past a 4-logical-unit cumulative activation
deadzone directly switches the single gold selected state (including slow high-polling-rate
motion and scaled high-resolution canvases); there is no split hover-only highlight. A stationary
pointer, zero-relative cursor warp, or sub-threshold micro-jitter after menu open, transition, or
keyboard/pad navigation leaves mapped focus in place. Browse-only member pages
(`MemberPageButton`) remain click-to-select and display a subtle hover highlight over hovered
roster portraits and rows without switching the active member until clicked. Closing, relayout,
hiding, loss of native
focus and modal handoff cancel incomplete gestures and respect release barriers. The
[name editor](presentation.md#destination-and-name) owns its fixed editing keys.

Back removes a provisional page and restores its parent's selection. A committed transaction
or save follows its own result and return contract. See the
[scene index](ui-scene-review.md#scenes-in-the-playable-demo) for each caller's Back operation,
including pages with separate dismissal, decline or Quit semantics.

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

The selected offer or slot has a reserved reading region using the shared body role. Wrap and
scroll inside that region. Selection may bring a slot into view. Its prose leaves the slot,
list and footer geometry stable. Keep the current cost, range, refusal and action hints
legible in their own roles, with transaction decisions in the caller's confirmation or result.

Project facts from the mounted definitions and current snapshot. Equipment eligibility and
damage use the relevant holder or slot. Distinguish field and battle effects, and use the
admitted display catalog for identity and complete localized phrases for descriptions.
An empty slot or an item with no admitted facts leaves the prose blank and retains the reader
space. The same reading pattern applies to the
[selected spell description](battle-ui-composition.md#selected-spell-descriptions). Its row
identifies the level and nominal MP. The reader explains effect, targeting and restrictions.

See the [field item reader](field-and-shop.md#selected-item-reading) and
[battle Item page](battle-ui-composition.md#item-slots-and-use) for caller behavior.
The [read-query boundary](ui-architecture.md#read-queries-and-renderer-responsibilities)
owns fact projection and formatting.

### Reproduce the Simplified Chinese Wooden Panel candidate

See [catalog derivation and validation](../verification/field-programs.md#localized-wooden-panel-candidate).

### Selected item-purpose display revision

See the [recorded publication and naming boundary](../evidence/field-program-verification-records.md#wooden-panel-naming-receipt-2483)
and the [current release selection](../content/metadata/selection.json).

### Observe the selected item pages

See [item-reader verification](../verification/field-programs.md#selected-item-description-verification)
and the [bounded item-purpose observations](../evidence/field-program-verification-records.md#item-purpose-reader-observations-2483).

## Layout that preserves the world

The [desktop window policy](presentation.md#window-support-and-recovery-1455) fits the entry
canvas and supported smaller gameplay clients. Gameplay world rendering (canvas 0) uses native
coordinates when both design axes are met, revealing more world with 96-unit world cells and
ordinary sprites at nearest 4×. UI canvases (1–3) scale independently to preserve the 1080p
reading proportions and edge anchors without stretching world pixels. A supported wide-but-short
client uses the uniform fit and its letterbox offset. A 2560×900 client fits a 1600×900 picture
with 480 pixels on either side. A gameplay client below 1600×900 on either axis enters
[window recovery](host-ui.md#window-recovery).

Protect the world subject that the current page refers to. When a measured column changes
sides, move the card, command rows and reader together. Fit wide values and wrapped copy with
measured widths and the existing scroll regions. Entry art, speaker avoidance, service docks,
and battle subject cards are specified in their [own pages](ui-scene-review.md#scenes-in-the-playable-demo).

### Relative menu placement at high resolution (#2457)

High-resolution gameplay decouples **world framing** (canvas 0) from **UI logical scaling**
(canvases 1 `BattleUi`, 2 `FieldUi`, and 3 `HostUi`):

- **UI scale:** `uiScale = min(viewport.W / 1920, viewport.H / 1080)` when both axes exceed
  `1920×1080`, otherwise `1.0`. Each `PresentationCanvas` applies `Scale = (uiScale, uiScale)` and
  sizes its root `Content` control to the logical UI canvas `uiSize = viewport.Size / uiScale`
  (guaranteed `≥ 1920×1080`). When `uiScale > 1`, `Viewport.OversamplingOverride` is set to
  `uiScale` so dynamic fonts (`NotoSansCJKsc-Regular.otf`) rasterize crisply at physical viewport
  pixel density.
- **Horizontal safe area (`MenuArea`):** `width = min(1920, uiSize.X)` centered horizontally while
  preserving the full logical UI height `uiSize.Y`. On 16:9 clients (`1600×900` fit, `1920×1080`,
  `2560×1440`, `3840×2160`), `uiSize` is `1920×1080` and edge anchors stay identical across
  resolutions (the split bottom `ActionHintBar` aligns to `StoryDialoguePanel`'s centered 1440-unit
  rail and stays locked at `ui_h - 26` with top edge at `972/1080`, while top gameplay anchors use
  the clean 32-unit `GameplayInset` with zero top-right avoidance tax).
  On slightly taller windowed near-4K clients (`3560×2089`, `uiScale ≈ 1.854`, `uiSize ≈ 1920×1127`)
  the full logical height keeps bottom/top anchors consistent; on ultrawide clients (`3440×1440`,
  `uiScale ≈ 1.333`, `uiSize = 2580×1080`) the centered 1920-wide safe zone keeps HUD bars and docks
  within comfortable reach while the world fills the full ultrawide viewport.
- **Split gold-framed bottom `ActionHintBar` & global hint unification (`#2787` / `#2793`):**
  `ActionHintBar` (`ZIndex = 200`, always last child of `PresentationCanvas.Host`) retires the
  floating top-right `180×72` button (`BelowMenu = 32`) and unifies operation hints across
  gameplay, dialogue, field/service menus, battle commands/inspection/auxiliary prompts, and host
  modals into one fixed bottom dock aligned to `StoryDialoguePanel`'s 1440-unit horizontal rail
  (`ActionBarMaxWidth = 1440`, `ActionBarBottomInset = 26`, `ActionBarHeight = 82`,
  `ActionBarGap = 12`, `AboveActionBar = 120`): a gold-framed content-hugging left `HintCapsule`
  (`StoryTheme.PanelFrame(18, 12)`, dark-navy `KeycapPillStyle()` badges + `29px` verbs plus
  ephemeral status notices), an open transparent click-through center, and a matching gold-framed
  right `ActionCapsule` (`StoryTheme.PanelFrame(16, 12)`) hosting clickable `FieldMenuShortcut`
  (contextual Adventure, Battle Inspection Back, Discard Cancel, or modal Back/Close) and
  `SystemMenuEntry` buttons built with the shared tactile bottom-bar template
  (`StoryTheme.CreateActionBarButton`, embedding a matching `29px` keycap pill + `36px` title).
  `GameRoot.RefreshActionBar()` resolves ownership top-down via `ActiveInputLayer()`
  (`WindowQuit → WindowRecovery → Opening [hidden] → Settings → NameEntry → SaveSlots → Entry →
  SystemMenu → Members [hidden] → Gameplay`). Retired internal hint footers (`DialogueHint`,
  `SystemMenuHint`, `SettingsHint`, `HelpHint`, `SlotHint`, `RecoveryHint`, `NameHint`,
  `InspectionFooter`, `ItemDescriptionView` `ReadHint`, `BattleMenuLayout` `Help`, and
  `ChurchServiceView` hint) are removed rather than hidden. `MemberPageView`'s `PartyFooter` is
  the sole intentional single-bar exception (hiding `ActionHintBar` while open and reusing the
  exact same 3-paradigm keycap-pill strip and tactile bottom-bar button template). Centered host
  modals (`ModalWindowShell`) reserve `AboveActionBar = 120` below their panels, right-hand
  field/service/battle stacks anchor at `32` from top and clear `AboveActionBar = 120` from bottom,
  and `StoryDialoguePanel` uses `36×32px` padding (`28×24px` in compact regions, with portrait nod
  headroom) while lifting `12px` above `ActionHintBar` in default placement. Both `ActionHintBar`
  and `MemberPageView` render live paradigm keycap badges for `KeyboardMouse` (`WASD` / `L-Click` /
  `R-Click` / `Esc`), `KeyboardOnly` (`Arrows` / `Z` / `X` / `Esc`), and `Gamepad` (active
  controller layout).
- **Unified consumers & preview toolbar:** `ActionHintBar` always anchors in `MenuArea` regardless
  of whether the Adventure shortcut is visible (eliminating vertical jumps between idle and
  movement). `StoryDialoguePanel`, `FieldGuidanceView`, `FieldServiceMenu`, `FieldChoicePanel`,
  `FieldPackPanel`, `ChurchServiceView`, `BattleMenuLayout`, `BattleInspectionView`,
  `BattleInspectionOptions`, and `BattleSceneView` all read `UiRect` / `MenuArea` in logical UI
  space, converting world-space subject rectangles via `PresentationCanvas.WorldRectToUi` and
  routing custom pointer input through `PresentationCanvas.WithUiInput` / `ToUiPoint` (while battle
  board tile picking remains in native canvas-0 coordinates). `DesignPreview` uses an `88px` top
  toolbar (`56px` controls with `16px` top/bottom margin) and includes an input paradigm preview
  toggle (`KeyboardMouse` / `KeyboardOnly` / `Gamepad`).

Recompute scale, oversampling, geometry and hits together on mount, resize and recovery, including
while covered. Restore the same caller, selection, draft and readable scroll position. Expire
interrupted gestures on a geometry or physical transform change and require fresh input. The
[geometry owners](ui-architecture.md#geometry-and-resources) identify the input and rendering
boundaries. [#2551](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2551) implements
the distinction between lightweight right-corner entry menus (`FieldMenu`, Shop root, Church root,
and Caravan root at `560px` wide so the central NPC/map scene remains visible) and centered
content workspaces inside `MenuArea` above `ActionHintBar` (`ServiceWorkspaceLayout`: up to
`1440px` two-column `768px` list + `16px` gap + `656px` companion panel, or `840px` single-column
for standalone menus/quotes/receipts). Companion four-slot packs appear on the right only when the
left column is not already listing that member's items or spells; inventory, catalog, and spell
pages replace the duplicate pack with a full-height item/spell showcase and description reader.

#### Placement and input owners

See the [geometry and input responsibilities](ui-architecture.md#geometry-and-resources)
and [window policy](presentation.md#window-support-and-recovery-1455).

#### Supersedes centered unscaled 1080p box

An earlier `#2572`/`#2575` pass kept `uiScale = 1` and centered a fixed `1920×1080` box inside the
unscaled viewport (`6a729660`, `f4681a97`). Live 2K/4K preview review showed that the unscaled
centered box pushed the Menu button and Adventure footer 15–26% inward (causing movement jumps in
`ContextHint` and collisions with `PreparePack` and `CaravanRootPage`) while shrinking physical
36-unit text on HiDPI 4K monitors. Decoupled UI scaling resolves both issues while retaining full
native world extent on canvas 0.

#### Default and compatibility

Use [decoupled logical UI scaling](#relative-menu-placement-at-high-resolution-2457) with
[fixed reading roles](#fixed-reading-sizes) automatically (no new user setting or save-schema field).

#### Implementation and acceptance

See [current geometry ownership](ui-architecture.md#geometry-and-resources),
[relative placement methods](../verification/host.md#relative-menu-placement-2457) and
[accepted native observations](../evidence/host-verification-records.md#relative-menu-placement-2457).
The observations used injected Godot events. Desktop mouse delivery in this matrix,
mixed-DPI picking and sustained reading comfort remain **Unknown**. The separate [#2434 pointer report](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434)
tracked the retired top-right floating button; bottom-bar picking on scaled near-4K desktop clients
remains **Unknown** until verified with physical desktop mouse delivery.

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

### Design changes and regression review

Use the existing production `DesignPreview` and page presenters for layout proposals.
For a change with a substantive visual or interaction choice, first show one or two representative
pages with real controls, EN/zh-CN content, actual geometry and the relevant input/Back path.
The user accepts the visual direction before migration across the remaining page family.
Main-gate then freezes that family's scope and shared owners. A `design` label alone is not an
approval requirement: routine defects and implementation of an already accepted direction use
their existing acceptance without another visual approval.

The preview currently fits a fixed 1920×1080 production viewport below its toolbar and transforms
pointer input. Resizing that outer window does not establish native high-resolution layout or
OS pointer accuracy. Review representative 1600×900, 1920×1080 and near-4K clients, recording the
actual production viewport, fit and docking rectangle. Test 200% desktop DPI and physical picking
in the native production host; do not infer them from semantic commands or a scaled preview image.
Use both languages with admitted paired text and the fixed 36/29 roles, not the retired size toggle.

Read visible control rectangles, clipping and text bounds from the running production views.
Check the specific containment and separation rules of the page, including first layout, resize
and return. Intentional nesting, tooltips and modal overlap are not generic overlap failures.
Geometry and semantic input checks support human review; neither proves visual comfort or physical
mouse delivery. Extend existing observation only for a concrete missing fact, not a second UI tree
or general collision checker. Necessary local stills are allowed only for
[dedicated production UI review](../development-and-verification.md#dedicated-ui-preview-visual-review);
ordinary gameplay and research checks continue without screenshots or bulk frames.

### Current UI work routing

[#1616](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1616) tracks remaining UI work;
this document owns the shared language. Reproduce
[#2434](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434) against the current centered
docking layout before accepting later mouse-dependent changes. The bounded
[preview improvement](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2716) supplies
missing viewport/geometry and Caravan entry support where needed; it is not a gate for unrelated fixes.

[#2551](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2551) established the
corner-entry vs centered content workspace layout within the logical UI area. [#2501](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2501)
mounts the original ROM `24×24` `caravanMenu`, `depotMenu`, and `itemMenu` icons through shared
`FieldServiceMenu` panels (right-corner Caravan root, centered single-column Depot/Item submenus,
and Adventure Depot) alongside real member portraits. The same shared family layout feeds
[#2410](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2410) four-spell details.
The latter's required four-spell capacity does not wait for the separate casting-menu decision.
Map feedback [#2510](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2510) may proceed
independently when its battle view/document owners and native execution slot are free.
Unified HP/MP growth/overlay gauges and inline EXP beside Level ([#2369](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2369)) live in [`BattleStatusCard`](../../game/src/UI/BattleStatusCard.cs) and [`BattleExperienceGauge`](../../game/src/UI/BattleExperienceGauge.cs).
Main-gate settles exact ownership before dispatch; one shared path has one writer.

### Specification and evidence ownership

Keep `remake/docs/godot/` focused on current interface behavior, layout rules, entry/return and
navigation. Put repeatable checking procedures in `remake/docs/verification/`; put individual
preview runs, clipping diagnostics, failed assertions and correction history in `remake/docs/evidence/`.
Link those records from the specification and preserve old inbound anchors when moving them.
Do not copy campaign endpoints into UI overviews: the capability trace and chapter owners distinguish
implemented content, selected packages and actual observations. Guidance coverage is a separate
claim owned by [objective guidance](objective-guidance.md), not implied by chapter completion.
