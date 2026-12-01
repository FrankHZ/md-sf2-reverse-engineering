# UI Along the Player's Journey

This is the scene application of the [shared visual language](ui-design-language.md) for
[#1616](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1616).
The user accepted the F1–F10 layouts in the [Godot preview](../../game/probes/previews/README.md).
The ordinary game uses the corresponding production presenters.

## Scenes in the playable demo

A page specification lists **Callers / entry**, **Regions & fields**, **Actions**, **States**,
and **Status & evidence**. Actions give input, availability, consequence and Back destination.
Shared pages list caller differences in their own specification. Evidence labels apply to the
named boundary. Use the [shared visual language](ui-design-language.md) for common rules.

This Standard-rigor coverage audit for [#2147](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2147)
maps the main player-facing layers to their design and current review entry. It distinguishes a
reachable preview page from a connected game route and from a proposed sample. The review boundary
is the affected page and its parent/return, with representative content and input states. UI
mechanism migration, new gameplay and comprehensive visual coverage have separate scope.

The [preview launcher](../../game/probes/previews/README.md#run-from-the-repository-root) mounts
production `Main.tscn` in a fixed gameplay-size viewport below its toolbar. The paths below
were checked against the [tab and sample selection](../../game/probes/previews/DesignPreview.cs),
[authored inputs](../../game/probes/previews/DesignPreview.Samples.cs) and
[host admission](../../game/src/Entry/PreviewHost.cs). A direct entry stages its named sample.
Subsequent choices use the same controls as the game. Use the
[display composition contract](display-composition-contract.md#viewport-and-visible-group-contract)
for world/UI layering and the [shared visual language](ui-design-language.md) for text, focus and spacing.

| Scene or main layer | Design | Current production review entry | Visual acceptance focus |
| --- | --- | --- | --- |
| Opening, Title and Witch | [Opening](presentation.md#pre-title-opening) · [Title](presentation.md#title) · [Witch actions](presentation.md#witch-greeting-and-actions) · [Continue](presentation.md#witch-continue) | Implemented for admitted media and save callers. [Ordinary entry](../verification/host.md#ordinary-opening-title-and-witch) · [#2556](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2556) | See each page's evidence and remaining coverage. |
| New Game setup | [Destination and name](presentation.md#destination-and-name) · [Final Start](presentation.md#final-start) · [Shared history](host-ui.md#numbered-save-history) | Implemented from Witch and admitted replacement entry. [Naming and write checks](../verification/host.md#new-game-name-and-final-start) · [#2556](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2556) | See each page's evidence and remaining coverage. |
| Shared story reader and choices | [Reading and pagination](presentation.md#reading-and-pagination) · [Yes/No](presentation.md#scripted-yesno-choice) · [Skip and handoff](presentation.md#scripted-skip-and-input-handoff) | Implemented for the named field, battle and entry callers. [Reading and choice checks](../verification/field-programs.md#dialogue-reflow-confirm-d1-pause-and-join-music) · [#2556](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2556) | See each page's evidence and remaining coverage. |
| Exploration and Adventure | [Field controls](field-and-shop.md#exploration-controls) · [Adventure commands](field-and-shop.md#adventure-command-list) · [Search](field-and-shop.md#field-search) | Implemented at admitted field input. [Field checks](../verification/field-programs.md#exploration-controls-and-adventure) · [#2556](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2556) | See each page's evidence and remaining coverage. |
| Objective and pickup guidance | [Goal and next step](objective-guidance.md#objective-and-next-step-panel) · [Modern guidance callers](objective-guidance.md#modern-guidance-preference-callers) · [Pickup glints](objective-guidance.md#field-pickup-glints) | Implemented in supported field states. [Guidance checks](../verification/field-programs.md#objective-and-pickup-guidance) · [#2556](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2556) | See each aid's evidence and limits. |
| Field Member and preparation | [Member entry](field-and-shop.md#field-member-entry) · [Prepare](field-and-shop.md#prepare-commands) · [Magic](field-and-shop.md#field-magic-levels-and-targets) · [Item operations](field-and-shop.md#field-item-operations) · [Slots and exchange](field-and-shop.md#field-item-slots-recipients-and-exchange) · [Confirmation and results](field-and-shop.md#preparation-confirmation-and-result) | Implemented for admitted party and content. [Member and preparation checks](../verification/field-programs.md#field-member-observation) · [#2556](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2556) | See each page's evidence and remaining coverage. |
| Church services and Record | [Services](field-and-shop.md#church-services) · [Treatment](field-and-shop.md#church-treatment-quote) · [Promotion members](field-and-shop.md#church-promotion-members) · [Promotion decisions](field-and-shop.md#church-promotion-decisions) · [Results](field-and-shop.md#church-result-and-another-service) · [Record / Save](field-and-shop.md#church-record-and-field-return) | Implemented for admitted Church callers. [Church checks](../verification/field-programs.md#church-service-observation) · [#2556](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2556) | See each page's evidence and remaining coverage. |
| Shop Buy, Sell, Repair and Deals | [Services](field-and-shop.md#shop-services) · [Buy and Deals stock](field-and-shop.md#shop-buy-and-deals-stock) · [Member choice](field-and-shop.md#shop-recipient-or-owner) · [Sell and Repair slots](field-and-shop.md#shop-sell-and-repair-slots) · [Quote](field-and-shop.md#shop-quote-and-confirmation) · [Result and return](field-and-shop.md#shop-result-and-return) | Implemented for admitted shop stock and services. [Shop checks](../verification/field-programs.md#shop-service-observation) · [#2556](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2556) | See each page's evidence and remaining coverage. |
| Caravan services | [Entry and exit](../application/caravan-services-design.md#caravan-entry-and-exit) · [Service root](../application/caravan-services-design.md#caravan-service-root) · [Join/Purge and Relief](../application/caravan-services-design.md#current-formation-implementation) · [Depot](../application/caravan-services-design.md#current-depot-implementation) · [Item](../application/caravan-services-design.md#current-item-implementation) | Implemented for admitted NPC and vehicle callers. [Caravan checks](../verification/field-programs.md#caravan-service-observation) · [#2556](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2556) | See page-specific evidence and remaining coverage. |
| Battle Movement → Main → Target or confirmation | [Movement and Undo](battle-ui-composition.md#movement-preview-and-undo) · [Main](battle-ui-composition.md#vertical-battle-main-2090) · [Magic](battle-ui-composition.md#magic-levels) · [Item Use](battle-ui-composition.md#item-slots-and-use) · [Target](battle-ui-composition.md#target-selection-and-commitment) · [Stay/Search](battle-ui-composition.md#stay-and-search) · [Give/Drop/Equip](battle-ui-composition.md#give-drop-and-equip) | Implemented for admitted actors and offers. [Decision methods](../verification/battle-ui.md) · [#2556](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2556) | See each page's evidence and coverage. |
| Battlefield inspection | [Cursor](battle-ui-composition.md#cursor-and-terrain) · [Full](battle-ui-composition.md#full-unit-details) · [Options](battle-ui-composition.md#battlefield-options) · [Map](battle-ui-composition.md#battlefield-map) · [Shared Member](battle-ui-composition.md#shared-member-page-2154) | Implemented at the settled origin. [Inspection and Map methods](../verification/battle-ui.md#free-inspection) · [#2556](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2556) | See each page's evidence and coverage. |
| Playback → result or outcome → next input | [Presentation and outcome](#presentation-outcome-and-usable-return) | F4 MEND covers recovery playback. F9 outcome picker or `--results` / `--defeat` / `--retreat`: advance the before-battle message, confirm a stop, then Attack / Stay / Magic → EGRESS respectively. Read through actual results and resume field movement. [Connected playback and outcome evidence](battle-scenes.md#production-playback-and-result-layout) covers different content. | Keep action cards, artwork and current message distinct; read reward/defeat/retreat text before control changes. |
| System Menu, Settings and save recovery | [System](host-ui.md#system-menu) · [Settings and categories](host-ui.md#settings) · [Help](host-ui.md#controls-help) · [Binding editor](host-ui.md#change-controls) · [History and write prompts](host-ui.md#numbered-save-history) · [Load warning](host-ui.md#in-game-load-warning) · [Backup](host-ui.md#recover-backup) · [Quit](host-ui.md#quit) · [Window recovery](host-ui.md#window-recovery) | Implemented on admitted callers. [Host methods](../verification/host.md#choose-verification-by-changed-host-behavior) · [#2556](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2556) | See each page's evidence and remaining coverage. |

**Confirmed, bounded preview navigation:** at 1600×900, starting directly in F10 reached Menu with Save unavailable and Confirm
opened Settings. Switching to F5, F6 and F7 reached Member, Shop and Adventure in the same
field session. F3 mounted the practice Church wait. The deeper choices in the table are mapped
from production owners and the linked observations.

### Typography coverage (#2457)

The inventory follows `Main.tscn` through `GameRoot` and the entry, host, field and battle
mounts. It traces the caller's theme through shared controls, direct font overrides and manual
draws. The production scenes mount scripts and contain no independent text widgets or font-size
overrides. `DesignPreview` embeds the same GameRoot under `ProductionViewport`. Its toolbar
and probe output are developer surfaces. The table pairs the fixed role with representative
observations from the mounted production presenters.

| Journey and actual owner | Size source and observation |
| --- | --- |
| Boot and Witch in `Entry/SessionEntryView`, opening in `Entry/OpeningSequenceHost` | The body role covers Start, Skip, reading and Witch choices, opening/loading/diagnostic text, and Witch prose and status. Dialogue controls and tooltips separate the operation hints. Title numerals, logo and opening artwork are raster content. See the [entry and host observation](host-ui.md#entry-and-host-reading-sizes-2457). |
| New game and name entry in `Entry/NameEntryView`, selection/confirmation/save/restore in `Entry/SaveSlotView` | The body role covers name title, editor, validation, choices, slot records, confirmations, backup details and localization coverage. Name and slot operation footers and slot tooltips use hint. Entry, gameplay and window Quit share the slot presenter. |
| Persistent Menu, System, Settings, Help and native window recovery | The body role covers Menu, headings, groups, decisions, refusal reasons, diagnostics, values, binding records and recovery actions and consequences. Separate controls carry operation hints, including Help binding lines, capture instructions and scroll reminders. See the [entry and host observation](host-ui.md#entry-and-host-reading-sizes-2457) for the exercised pages. |
| World waits, Yes/No, item pickups and Search in `ExplorationDialogueView` and `ExplorationSessionView` | The field uses 36 for the destination/route, status, return, stopped-scene body and choices. Controls use 29. The bottom shortcut gives the binding and Adventure title their own labels inside one hit region. Native receipts cover guide geometry, the shortcut roles, the Member round trip and all four labels in the mixed return footer. At 1600×900, active Simplified Chinese Search body and hint fit and fresh Confirm returned field input. The English authored question, both answer rows and hint fit at 1920×1080 and after resizing to 3800×2100 while open. Cancel and Yes returned input along the sampled authored branches. The source-bound messenger has the same 36/29 roles with its portrait, held release and next-reading branch intact through native input. The stopped field specimen used the real Menu → Quit route. See the [messenger observation](../evidence/field-program-verification-records.md#source-bound-choice-reading-size-observations-2457), [field guidance observation](field-and-shop.md#field-guidance-and-shared-footer-2457) and [native reader observations](../evidence/field-program-verification-records.md#field-reader-reading-size-observations-2457). |
| Field command list, Shop, Church, Caravan, and Prepare/Item/Magic in `FieldMenuView`, the three service views (including Caravan's depot/item partials), and `FieldActionView` | `FieldServiceMenu`, `FieldChoicePanel` and `FieldPackPanel` use body for command/list captions, titles, reasons, transactions and four-slot previews. Operation instructions use hint. Church uses the same policy on its own rows. Visible command captions in these lists belong to `CompactCommandList`. See the [Church and Shop reading-size record](../evidence/field-program-verification-records.md#church-and-shop-reading-size-record-2457) · [Field observation](field-and-shop.md#two-role-typography-observation-2457) · [Caravan reading record](../evidence/field-program-verification-records.md#caravan-preview-and-reading-records). |
| Field member/party accounting in `PartyStatusView`, `MemberPageView`, `MemberRosterView`, `PartyDetailsPanel` and its member partial | Names, class, stats, spells, items, portraits' unavailable text, accounting and action captions use body. The footer instructions and description overflow instruction use hint. Field `PartyStatusView` and battle `BattleInspectionView` both mount `MemberPageView` with body-size labels. The battle inspection witness reads the roster and four slots through the battle caller. |
| Battle command, target, and detail families in `BattleMenuLayout`, `BattleCommandMenu`, `BattleStatusCard`, `BattleTerrainPanel`, `BattleInspectionView`, `BattleInspectionOptions`, `BattleOverviewView` | See the [decision and inspection roles](battle-ui-composition.md#decision-and-inspection-reading-sizes-2457) and [versioned record](../evidence/development-verification-records.md#battle-decision-reading-size-observations-2457). Authored chest labels and actor numbers use 36. Each number and its facing arrow stay in the actor's cell. Cursor and Full own the full actor name and HP. The adjacent design demo verified both actors' names and HP in Cursor and Full, Back to each cell and fresh movement after closing Cursor. See the [authored fallback scope](battle-ui-composition.md#authored-fallback-reading-sizes-2457). |
| Battle speech, playback, auxiliary item/equipment commands, notices, results and return in `BattleStoryView`, `BattleSceneView`, `BattleSessionView`, `BattleSearchView`, `BattleGiveView`, `BattleDiscardView`, `BattleRetreatView`, and `BattleAppearanceView` | Shared story panels follow 36/29 for dialogue, auxiliary choices and results. `ContextHint` uses 36 for the battle feedback body and appearance notices. Native observation covers the appearance label, the movement menu owning its refusal and the return to round-two control. The global region-program stop displayed a complete diagnostic at 36, rejected further battle input and reached ordinary Menu → Quit. See the [mounted global battle failure](battle-ui-composition.md#mounted-global-battle-failure-2457) and [shared feedback observation](battle-ui-composition.md#shared-feedback-reading-sizes-2457). `AuraRecoveryView` and `PrismLaserView` use body captions in logical UI space. See the [authored fallback scope](battle-ui-composition.md#authored-fallback-reading-sizes-2457) for replay and resize evidence. |
| Shared artwork, fallback and diagnostics | `ItemDescriptionView` takes body and operation hint roles from `FieldChoicePanel`, either caller of `PartyDetailsPanel`, or `BattleMenuLayout`. `CompactCommandList` supplies body captions in field and service menus, Church, battle action and inspection options. It hides the icon's internal 28 caption. The standalone `DiamondMenuView` has no production mount and keeps 28/24. Texture-only command, class, item and title art has no runtime font size. `IdentityIcon` uses a 36-unit missing-art warning inside the existing icon cell. The error code and asset identity remain in the observation. The earlier dual-size field Member sample measured 40 and 36 and drew the registered comparison icon before and after Apply. |

The mounted roles are 36 and 29. Existing glyph and input observations cover the named specimens,
including the source-bound messenger and a mounted global battle stop. Relative menu placement
and content centering have separate review. Sustained reading and untested physical devices
remain **Unknown**. [Settings compatibility and native resize](../verification/host.md#fixed-reading-preference-2457)

### Fixed reading preview (#2457)

Use the [production preview](../../game/probes/previews/README.md#run-from-the-repository-root)
with the current registered entry bank and catalog for F1. The F8 long roster uses the
[14-member authored variation](battle-ui-composition.md#reproduce-the-shared-roster). At an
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

The current [fixed reading preview](#fixed-reading-preview-2457) uses one layout.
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
- [Authored F5 Prepare observations](../evidence/field-program-verification-records.md#prepare-command-records).
  In the combined preview, F6 opened a separate shop session. A purchase stayed in that session
  across F5 Supplies and F7, and a repeated F5 reset to the original shop party.

The reviewed toolbar keeps the English tab labels and the sample switch in separate controls.
The final native runs reported no engine or adapter errors. F2 uses a portraitless authored
speaker and F5 uses text-only commands. See the connected routes for portraits, command
art and field recovery. Ordinary desktop and physical-device comfort remain **Unknown**.

### Numbered saves and native window recovery

See the [ordinary Main sample](../verification/host.md#numbered-save-main-state-and-input-checks)
and its [bounded native result](../evidence/host-verification-records.md#numbered-save-main-state-and-input-checks).

### Preview gaps and targeted follow-ups

The connected routes above already exercise production behavior. Actual appearance in a dedicated
preview is **Unknown** for the uncovered branches below. Add an entry only for a subsequent review
that needs it. Each proposal retains the real presenter, application admission and Back chain.

- **Campaign service variants and battle content.** Use the connected Promotion, Repair, Deals and
  playback routes for their supported content. If a visual change needs one of those subpages in
  the dedicated preview, stage only its existing admitted approach or package. F8's package
  override is specific to inspection.

### Player-facing copy

See the [entry and naming methods](../verification/host.md#ordinary-opening-title-and-witch)
and [earlier entry copy record](../evidence/host-verification-records.md#entry-copy-observation-1789)
for Title, the Witch and New Game.

Keep the prompt at the point where it changes a decision. A focusable row can say it is unavailable;
an attempted action can explain why. Keep the price, item or recipient, turn cost, overwrite and
recovery path before the player commits. A readable English story row needs the same reading
controls as a translated row; text diagnostics can be inspected separately.

| Scene | What appears in play |
| --- | --- |
| Field / Search | Each Adventure row says what it does. “Field effects and MP costs follow the existing preparation rules” becomes “Choose who will cast the spell.” / “选择施法的队员。” The reading hint appears for overflowing notes. Talk, choice, item/full-pack results and navigation bindings remain. A missing story translation preserves the body and diagnostic reason; only Debug diagnostics adds that reason to the reading cue. |
| Party / inventory | The selected field row leads to the existing member or preparation screen. Keep the four slot identities, full-pack exchange, equipment changes and resource costs at their own choices. The [member footer](field-and-shop.md#current-composition) owns its actions and layout. |
| Shop / Church | Unavailable offers and invalid selections retain their service-specific reasons. Record explains that closing the slots returns to the field. Keep merchant/priest dialogue, quotes, payment and refusal results. |
| System / recovery | Short System and slot pages omit the scroll instruction; overflowing pages keep it. Host actions that skip disabled rows still show their reasons. Save destinations, uncertain writes, backup recovery and Quit consequences retain their own messages. “Restore window size” names the action; the recovery body still gives the host's required and current dimensions. [Settings](host-ui.md) and the desktop size policy have separate owners. |
| Battle / results | Give and exchange name the items, recipient and end of the action. Drop asks once and says that movement and another action remain available. Keep targeted-click execution, MP, damage, item, reward and return messages. English battle-story lines in Chinese mode keep the reading cue; Debug diagnostics can add the untranslated-body reason. |

**Confirmed:** [ordinary production input observer](../../game/probes/player_copy_observation.gd)
at 1920×1080, using English and zh-CN instant text and default keyboard bindings. It reads mounted
controls and session state. No screenshots, player slots or generated game exports are needed.
Use the [existing adapter/Debug launch](#direct-reproduction), a fresh external validation namespace
starting with `issue1789-`, and a fresh ignored path for `SF2_COPY_OUTPUT`. Set `SF2_COPY_LANG`
to match the read-only input settings. Run the script with these `SF2_COPY_CASE` selections:

- `field` and `window` use an ignored copy of [the Map3 start](../../reference/inputs/map3-followers-start.json)
  in `SF2_COPY_START`; `field-fallback` and `field-debug` exercise Search with a missing world
  catalog and diagnostics Off/On. `church` and `shop` use the [Map3 priest](#direct-reproduction)
  and [Galam merchant](field-and-shop.md#verification-boundary-and-remaining-gaps) controlled starts.
  Talk and subsequent choices are ordinary inputs; these starts do not prove travel to the counters.
- `give` and `discard` use the public `battle-give.json` and `battle-discard.json` packages.
  For `exchange`, add item 0 to the receiver's three starting items in an ignored authored copy
  of `battle-give.json`. For `story` and `story-debug`, use `jaro-conversion.json` with Chinese
  selected and diagnostics Off/On. Two real acknowledgements return control to Movement.

Human reading comfort, physical controller testing and a cross-resolution scene matrix are outside
this copy observation. It exercises ordinary cancellation, not a storage-fault injection.

### Desktop clients

**Confirmed.** The [window policy](presentation.md#window-support-and-recovery-1455) uses the
actual client in physical pixels. These measurements come from running Windows game windows.

| Client | Title, Witch and entry slots | Gameplay canvas | One world cell |
| --- | --- | --- | --- |
| 1600×900 | 1920×1080 scaled to 5/6 | 1920×1080 scaled to 5/6 | 80 physical pixels |
| 1920×1080 | 1920×1080 | 1920×1080 | 96 physical pixels |
| 1920×1200 | 1920×1080, centered with 60px above and below | 1920×1200 | 96 physical pixels |
| 2560×1440 | 1920×1080 scaled to 4/3 | 2560×1440 | 96 physical pixels |

| Production page | Bounded input and return at each size |
| --- | --- |
| Title → Witch → Continue | Click Start and Continue in window pixels. Select the occupied first slot with Confirm. The Map3 field and saved player battle turn each mount through the ordinary host. |
| Field and Party | Open Member from the field menu. Its [footer](field-and-shop.md) contains Prepare and Close to the right of the hint. Clicking Close restores field navigation. |
| Dialogue and shop | Start at the controlled Map3 merchant approach. Face the counter, speak, read its greeting, click Buy, back out of stock and leave. |
| Battle and inspection | Open the action menu and measure the cards. Back out to inspection, hover a second unit by its projected map cell, click for details and return to that cell. At 1600×900, logical (1008,936) landed at client (840,780) in the observed Battle01. |
| Menu, settings, slots and recovery | Click the top-right Menu, Settings, Assist and its flash setting. Cross the width and height thresholds independently. Cancel recovery Quit and restore the supported size. The paused session revision, edited draft and subpage focus survive. Click Back twice to discard the edit and return to Menu. Back from the Save list returns to Save. |

To reproduce, build the actual Debug adapter and use the selected private entry/world/battle
packages and a disposable populated first slot. Set `SF2_HOST_UI_CASE` to `field`, `battle` or
`shop` and `SF2_HOST_UI_OUTPUT` to a fresh ignored report. For shop, set `SF2_HOST_UI_START` to a
worktree-local controlled start at Map3 (7,20), entity-0, speed32, flags 0/1/2/32/33/34/609.
Launch the configured Godot with `--path remake/game --resolution 1600x900 --max-fps 120
--audio-driver Dummy --script res://probes/desktop_layout_observation.gd` and repeat at the other
three sizes. The [camera resize recipe](display-composition-contract.md) checks actual player draw, camera origin
and cell size through live resizing at the center, edges, in a small room and during story framing.
Some exits emitted the existing ObjectDB warnings. **Unknown:** physical monitor/DPI combinations
and human reading comfort remain with the [play review](../evidence/opening-loop-acceptance.md).

### Production controls audit

**Confirmed.** These observations used the production host, registered campaign packages,
scoped test slots and native input events. The two player reports reproduced on base `886cdcdb`.
The gameplay Menu button resolved 8px corners in five states. Its actual hover popup
independently resolved 3px corners and 30px text. See the
[field controls record](../evidence/field-program-verification-records.md#field-controls-and-adventure-records)
for the reproduced clipping and the corrected field bounds.

| Scene and caller | Production observation and disposition |
| --- | --- |
| Title, Witch and slots | New Game and Continue showed the focused row in the Witch column, with 24px between actions and footer. The scaled entry layout is intentional. The name form showed its default, editing keys and immediate errors for eight characters or an unsupported character. A corrected draft survived Back. Settings Help gives a single keyboard instruction. [Entry presenter](presentation.md#production-entry-and-field-dialogue-1606) |
| Field and top-right Menu | The field frame contains the context and Adventure hit area. The host Menu button and hover popup resolved square corners. [Field controls and evidence](../evidence/field-program-verification-records.md#field-controls-and-adventure-records) · [Host action](host-ui.md#implemented-composition-and-return) |
| Dialogue and choices | Controlled Map3 approach, ordinary directions and Confirm reached a Chinese source question. Reading, attached choices and hint had disjoint bounds. Left/Right moved the selection and Cancel answered No. The supplied portrait and reading viewport keep their own reserved space. [Source question](presentation.md#production-entry-and-field-dialogue-1606) |
| Party and items | [Field Member](field-and-shop.md#field-member-entry) · [Recorded bounds and retained Item return](../evidence/field-program-verification-records.md#field-controls-and-adventure-records) |
| Shop and Church | [Church and Shop specifications](field-and-shop.md#church-services) · [Earlier Church and Shop controls audit](../evidence/field-program-verification-records.md#shop-service-records) |
| Battle | At native 1080p the acting and target headers begin at (1328,112). Free inspection places the unit/ground card at (1328,238) in the observed Battle01 position. The overview and right-side close-up card clear the host entry. [Menu clearance and input](#reproduce-gameplay-menu-clearance) |
| Host layers and save recovery | [Earlier controls audit record](../evidence/host-verification-records.md#earlier-production-controls-audit) · [Current host specification](host-ui.md#system-menu) · [Current verification](../verification/host.md#numbered-save-main-state-and-input-checks) |
| Settings reset footer | Root shows Apply and Reset all settings; Display, Gameplay aids, Controls, Debug and Battle Speed show Reset this page outside the scrolling choices. The dedicated F1 preview was visually inspected in EN/zh at 1920×1080, including keyboard H and pad north captions. Controls reset stages bindings/convention; installed hints remain active until Apply. Capture/review/Help and read-only boundaries use the ordinary host. [Scope, direct observations and retained failures](input-remapping.md#reset-footer-2290) |

Physical controller legends, desktop DPI and reading comfort remain **Unknown** under [human play review](../verification/host.md#later-physical-focus-human-checklist-1456).

### Review changed UI responsibilities

Use this check in the existing independent review when a change touches a decision page,
input boundary, description reader, gameplay projection or resource lifetime. Start with the
accepted caller and the requested behavior. Compare the changed layout and controls against
that baseline, including their direction and Back semantics. A change to an accepted player
interaction needs explicit scope. [UI architecture and current product constraint](ui-architecture.md)

Open the changed layer through the table and compare its actual appearance to the linked design.
Pick the relevant states, such as normal and focused, an unavailable choice, long localized
content, or a page covered by another modal. Read at the affected supported size. Check that text
fits or can be read in full, hierarchy and focus are clear, and fixed actions remain distinct.
State, focus and geometry evidence serve the separate behavior check. Use the
[dedicated preview exception](../development-and-verification.md#dedicated-ui-preview-visual-review)
for any necessary local stills. Record the page, route, size, language and what was seen or remains
**Unknown** in the owning review.

Follow one changed operation through input, admission, result, projection and return. Name
the authoritative snapshot or wait, the local focus owner and the visible activation target.
Check the relevant counterexample, such as a rejected command, a non-activation button,
overflow on mapped input, cover or resize during a press, or replacement of a borrowed texture.
Confirm that captions, geometry and mapped/pointer activation match the same available
operation. When the change uses game rules for a preview, compare one changed legal state
with actual resolution and verify that reading alone publishes no state. Keep the review
with the affected scene and its existing reproduction. Passing the final screen alone
does not establish intermediate ordering, input ownership or resource lifetime.
[Independent review boundary](../../../docs/operations/bounded-inspection-and-review.md#consolidated-independent-review)

#### Reproduce gameplay Menu clearance

Use the [relative placement runs](../verification/host.md#relative-menu-placement-2457) for the
centered anchors and the relocated Map and close-up card. Run the F7, F3 and F10 preview
routes inside the fixed 1920×1080 production viewport. Sample the near-4K menu and resized
board on ordinary Main with an actual native client. The
[relative placement receipts](../evidence/host-verification-records.md#relative-menu-placement-2457)
record the sampled hit geometry, incomplete exit cases and remaining physical-input checks.

**Confirmed in the earlier clearance observation.** At 1920×1080 the square 160×56 Menu hit area spans x=1728–1888 and y=32–88.
The acting and target headers, the F8 overview and the right-side ally close-up start at y=112,
leaving 24px below Menu. The left-side close-up keeps its own position. The overview ends at y=948,
12px above its mapped Back hint. Clicking a marker on the resized map returns to that unit.
A click 3px inside the Menu corner opens Resume on release. Mapped Back restores the field,
inspection cell or battle command/target, and the caller accepts its next input.

On the first Battle01 actor, focusing unavailable Magic wraps the complete reason. At 1080p its
right-aligned footer widens below the fixed 560px command group to 1117px in English with keyboard
hints and 722px in Chinese with pad hints. Back occupies y=965–1009 in both cases. At 2560×1440
the reason fits the ordinary 560px column. The Attack row and the chosen target accept full clicks.
On base `bccb670c`, the Menu intersected both the overview and the ally close-up card, and the
same Magic reason placed Back below the viewport in both languages.

Build Debug and load the registered world, scenes, catalogs and disposable namespace as in the
[battle reproduction](battle-interaction-baseline.md#direct-production-reproduction). The Battle01
samples use the registered pre-voyage BLAZE2 publication. Point `SF2_COMPACT_START` to an ignored copy of
[`map3-followers-start.json`](../../reference/inputs/map3-followers-start.json) for the field.
For the short Battle01 run, use the linked `battle` JSON with
`start.activeAllies = ["ally-0", "ally-1", "ally-2"]` and set `ally-1` HP to zero. This starts
with the swordsman at (8,14), a visible no-Magic reason and a legal adjacent Attack.
Use English keyboard and zh-CN pad settings, with `SF2_INSPECTION_ROUTE` set to `keyboard` or `pad`.
Each run uses its own output and settings. The [observer](../../game/probes/gameplay_menu_clearance.gd)
reads the current mounted inspection frame and Back button, the shared reader viewport and
shaped description text, and the caller's selection through pause and return. Earlier processes
reported two or six ObjectDB instances at exit; their owner remains **Unknown**.

```powershell
$env:SF2_VIEWPORT_OUTPUT = Join-Path $freshRun 'menu-clearance.json'
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --resolution 1920x1080 `
  --path remake/game --script res://probes/gameplay_menu_clearance.gd `
  --log-file (Join-Path $freshRun 'godot.log') -- --input-settings $inputSettings
```

#### Reproduce the field controls

[Current field controls and Adventure check](../verification/field-programs.md#exploration-controls-and-adventure) ·
[Earlier controls observations](../evidence/field-program-verification-records.md#field-controls-and-adventure-records).

### Short play route

Use the ordinary demo with a fresh play slot and a gameplay client of at least 1600×900.
[Launch and Continue instructions](../evidence/opening-loop-acceptance.md#current-human-play-preparation-1456)

1. At the Witch, open Settings → Controls help to see your bindings. Choose New Game in an empty
   slot, enter a name with the keyboard and confirm Start.
2. In Granseal, hold a direction to walk, face someone and use Confirm to talk. After the dialogue,
   open the field menu with Cancel, inspect Member → Prepare, then back out to walking. At the
   Granseal priest, choose Record at a supported savepoint, save to your play slot and quit.
   Relaunch and Continue that slot. Take a step to check that you are back in control.
3. Follow Astral to the tower. On your first turn, Cancel to inspect a unit, then Back to Movement.
   Move with directions and confirm your stop. Choose Attack when an enemy is in range. Hover to
   inspect the target, then click it or press Confirm to attack. Read the result until control returns.
4. If you already have a compatible post-Battle07 tower save, Continue it for a short late-game segment. Walk down
   through the castle and east through the damaged town to the docks. Tell the captain No to stay,
   then Yes to board. After the crossing, take one step on the damaged ship. That is the demo endpoint.
   [Tower save, dock choice and ship arrival](../application/pre-voyage-campaign.md#tower-return-through-first-damaged-ship-control)

## 1. Title and the Witch

[Opening, Title and Witch specification](presentation.md#opening-title-and-witch) ·
[Ordinary entry and F1](../verification/host.md#ordinary-opening-title-and-witch)

## 2. New Game, name and slot choice

[Destination, name and Final Start specification](presentation.md#new-game-setup) ·
[Shared history and Back by caller](host-ui.md#access-by-caller) ·
[Naming and final Start checks](../verification/host.md#new-game-name-and-final-start)

## 3. Exploration: world, speech, choices and Search

[Field controls](field-and-shop.md#exploration-controls) ·
[Adventure](field-and-shop.md#adventure-command-list) · [Search](field-and-shop.md#field-search) ·
[Shared story reader, Confirm, choices and skip](presentation.md#shared-story-dialogue-agreement) ·
[Reading and choice checks](../verification/field-programs.md#dialogue-reflow-confirm-d1-pause-and-join-music) ·
[Native Search, choice and stopped-scene coverage](../evidence/field-program-verification-records.md#field-reader-reading-size-observations-2457).

## 4. Party, inventory and preparation

[Field Member entry](field-and-shop.md#field-member-entry) · [Prepare commands](field-and-shop.md#prepare-commands) ·
[Item](field-and-shop.md#field-item-operations) · [Magic](field-and-shop.md#field-magic-levels-and-targets) ·
[Field Member checks](../verification/field-programs.md#field-member-observation).

## 5. Church services

[Church specifications](field-and-shop.md#church-services) ·
[Church checks](../verification/field-programs.md#church-service-observation)

## 6. Shop: stock, recipient and price before commitment

[Shop specifications](field-and-shop.md#shop-services) ·
[Shop checks](../verification/field-programs.md#shop-service-observation)

### Caravan service pages

See the [Caravan service specification](../application/caravan-services-design.md) and
[preview and connected checks](../verification/field-programs.md#caravan-service-observation).

## 7. Host Menu, Settings, Save and recovery

See the system-family entry in the [scene index](#scenes-in-the-playable-demo).

<a id="standalone-buttons-and-grouped-rows"></a>
See the [shared components](ui-design-language.md#components) and the
[earlier preview observations](../evidence/host-verification-records.md#standalone-buttons-and-grouped-rows).

## 8. Battle: one complete decision, then its consequences

| Review | Owner |
| --- | --- |
| Battle decision, command fields and Back | [Battle UI composition](battle-ui-composition.md#movement-preview-and-undo) |
| Rule and source trace | [Battle interaction baseline](battle-interaction-baseline.md#one-player-decision-from-entry-through-return) |
| Current-round display | [Status](battle-ui-composition.md#current-round-order-2065) |

<a id="from-entry-to-committed-action"></a>
<a id="showing-range-and-choosing-a-target"></a>
<a id="viewing-the-battlefield"></a>
<a id="battle-card-and-terrain-visual-review"></a>

For page and layout checks see the
[battle UI methods](../verification/battle-ui.md) and [retained versioned observations](../evidence/development-verification-records.md#battle-decision-and-inspection-records).

### Battle entry preview

| Phase | Visible composition | Input and review |
| --- | --- | --- |
| Battle entry / before player control | Present the existing scene/intro dialogue and real entry status. No commands while the script owns play. | Long intro uses the story reader; existing Skip appears only when eligible. No new deployment or pre-battle equipment screen is inferred. Host cover preserves delivery. |

### Presentation, outcome and usable return

**Close-up layout decision.** Use the original battlescene mini-status window placement during
action playback. The ordinary ally/enemy opening places the ally's window at the **upper right**
and the enemy's at the **lower left**. For ally-to-ally healing, the actual scene participant
switches from the caster at the upper right to the recipient at the upper left. Self-healing
keeps the caster in place. F4 exercises the switch through MEND on the Practice Yard guard.

**Confirmed (pinned US source).** At SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`InitializeBattlescene` opens each present combatant's window with a zero placement argument and
skips an absent index (-1). In tile coordinates, the ally opener chooses x = 31 − window width,
y = 1, and the enemy opener chooses x = 1, y = 20. Their nonzero branches change the horizontal
side while retaining the respective row. The switch/reaction routines supply these placement
flags when reopening windows. Use the actual scene participants and phase for cases such as
ally-to-ally healing. Exact on-screen transitions in that particular case remain **Unknown**
here. [Initialization](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlescenes/initializebattlescene.asm#L253-L269)
· [window destinations](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/menus/ministatuswindow.asm#L110-L205)
· [ally reaction](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlescenes/battlesceneengine_0.asm#L1218-L1224)

| Phase | Composition | Stress state, acknowledgement and return |
| --- | --- | --- |
| Physical / item / spell close-up | Hide the board under the existing close-up rule. Show only actual acting/current reaction-target cards and the current message; retire command panels and round strip. Character/weapon/effects stay in their own local composition below UI. | Costs and HP/MP update at the real committed phases. Multi-target reactions switch the target card at that boundary. Long messages read/page without premature acknowledgement. [Weapon-frame composition](battle-scenes.md#weapon-frame-composition-1620) owns front/back order. |
| Quiet support / suppressed / no-effect | Existing message/card presentation may have a quiet black backdrop. Keep the actual reason and recipient readable. | Do not fabricate an attack animation to fill silence. Preserve source/delivery semantics and supported effects; a quiet frame is not evidence of a stuck action. |
| Death / after-turn notice / automatic enemy turn | Restore the board for field-owned removal and notices; show only relevant status/text. Player command controls are absent while automatic progression owns play. | Low/zero HP is explicit; cards never retain a departed target into the next action. Message delivery, removal completion and focus suspension remain under current owners. |
| Reward / growth / victory / loss / retreat | Show the existing ordered results and current return prompt in the same reading family. No new duplicate reward summary or clickable future actor strip. | Wide amounts and multiple growth lines use reading pages. Closing cannot replay rewards. Retreat payment/return and special victory/loss programs keep their owners. |
| Back to player or field control | Restore live status/context and only the legal input owner after the real presentation/program finishes. Field returns use field chrome, not a lingering battle HUD. | Preserve failure feedback if return stops. An animation ending is not proof that exploration can move or save. No Return button bypasses the current continuation. |
| Host Menu / recovery during any permitted phase | Host owns pause/input and covers battle UI; recovery hides covered host pages first. | Close to the same actor/phase/page. Input release cannot move, confirm, acknowledge or start the next actor. Decision overlays hide during cover and restore from the live phase. A paused close-up resize repositions its art, cards and reader while retaining playback state. |

The [battle-scene owner](battle-scenes.md#message-and-outcome-presentation) and
[current status-card contract](presentation.md#battle-status-card-agreement) own committed values,
scene pairing and delivery. [Selection feedback](presentation.md#battle-selection-and-preview-feedback-1617)
keeps sprite colors intact and marks the moving actor with steady brackets.

## 9. Remaining differences in play

**Progression.** The recorded campaign carries the party through Battles01–07, restores the
post-Battle07 tower save in a fresh process and reaches a movable player on Map14. The UI records
cover individual scenes and identify no new progression or restore blocker. Mid-battle Save needs settled
Movement at the actor’s origin. For the final stretch, save on the Map58 tower return before leaving for the docks.
[Campaign route](../application/pre-voyage-campaign.md#tower-return-through-first-damaged-ship-control) ·
[Save access by phase](host-ui.md#access-through-the-finite-demo)

- **Targeting help.** See the [Target page](battle-ui-composition.md#target-selection-and-commitment)
  and [active host Help](host-ui.md#controls-help).
- **Active input hints (#1544).** Movement, command/target and auxiliary cues now use the most
  recently effective keyboard/mouse or pad binding. Pure cue refresh preserves the live command,
  target and reader; full Help retains alternatives. Unknown layouts use localized positions;
  physical controller recognition and human discovery remain with #1456.
  [Battle footer](../../game/src/Battles/BattleCommandMenu.cs) ·
  [Mappings and acceptance](presentation.md#mappings-first-use-and-reading-limits)
- **Movement and command layout.** See the
  [decision and inspection pages](battle-ui-composition.md#movement-preview-and-undo).
- **Artwork — shared battlefield cursor (#2079).** Movement, Target and free inspection share
  one cursor. The admitted 32×32 source art is centered at nearest 4× on a 96px cell. Public and
  older private packages draw the authored pixel corners. Native input and geometry checks cover
  the bounded consumer. Foreground human appearance remains **Unknown**.
  [Publication owner](battle-scenes.md#original-target-and-inspection-cursor-publication) ·
  [Current board marks](battle-ui-composition.md#world-marks-and-panel-placement)
- **Human review.** Physical pad use, release after switching desktop focus, fullscreen/DPI fit
  and reading comfort in the ordinary game remain **Unknown**. The most useful checks are whether
  focus returns to the intended row and whether a player can read the next action after a long
  choice or battle result. Text guidance and contextual hints retain their own design owners.
  [Human review](../verification/host.md#later-physical-focus-human-checklist-1456) ·
  [Objective and pickup guidance](objective-guidance.md) ·
  [Context hints](presentation.md#minimal-contextual-hints-1544)

## 10. Production Church and battle command lists

[Church services](field-and-shop.md#church-services) ·
[Battle Main](battle-ui-composition.md#vertical-battle-main-2090) ·
[Battlefield Options](battle-ui-composition.md#battlefield-options)

### Direct reproduction

[Church service checks](../verification/field-programs.md#church-service-observation) ·
[Versioned compact-list Church evidence](../evidence/field-program-verification-records.md#church-service-records) ·
[Battle command methods](../verification/battle-ui.md#command-rows-and-reading) ·
[Battle command records](../evidence/development-verification-records.md#battle-menu-preview-and-target-observation-records)
