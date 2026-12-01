# UI Along the Player's Journey

This is the scene application of the [shared visual language](ui-design-language.md) for
[#1616](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1616).
The user accepted the F1–F10 layouts in the [Godot preview](../../game/probes/previews/README.md).
The ordinary game uses the corresponding production presenters.

## Scenes in the playable demo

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
| Title → Witch greeting → choices | [Title and Witch](#1-title-and-the-witch) | Start the preview on F1 with the registered opening inputs. Start, read the greeting, then focus New Game or Continue. Open Settings from the Witch's own action. | Keep Witch art clear of the reading column; separate the paged greeting, focused action and hint. |
| New Game → slot → name → final Start; Continue → slot | [Entry and naming](#2-new-game-name-and-slot-choice) | F1 → Start → New Game; select the one disposable slot, edit the name on a keyboard and back out or confirm Start. Return to F1 → Start → Continue after writing the preview slot. For history pages, protected writes and backup recovery, use the [dedicated Main sample](#numbered-saves-and-native-window-recovery). | Slot and destination remain explicit; name errors stay by the editor. Keep Cancel, overwrite consequences and failure details readable. |
| Field speech → Yes/No → play | [Exploration and dialogue](#3-exploration-world-speech-choices-and-search) | F2 → Show Yes / No (`--dialogue-choice`). Confirm through the practice invitation, then choose Yes or use Back for No. Walk after the question closes. F2 Reading (`--dialogue`) ends after the reading waits. Use the [Map3 question](presentation.md#production-entry-and-field-dialogue-1606) for a portrait. | Reserve portrait, reading, choice and footer space. Restore walking after acknowledgement. |
| Field HUD → Adventure → Search reader | [Exploration and Search](#3-exploration-world-speech-choices-and-search) | F7 (`--field`) opens Adventure facing the sign. Select Search, read, dismiss and return to walking. | Keep the context cue and Adventure target inside the footer. Long Search text must leave a usable reading/return cue. |
| Field Member → stats, spells and numbered Items; Prepare or direct Magic/Item | [Party and inventory](#4-party-inventory-and-preparation) · [Field composition](field-and-shop.md#current-composition) | F5 → Show Preparation (`--prepare`). Confirm Prepare… on Medic A, then Give / exchange → Practice Leaf → recipient. Back out to the same member. F5 Supplies (`--members`) shares F6 purchases and shows the unavailable Prepare outcome. Use [connected Map 16](field-and-shop.md#prepare-command-icons) for command art, populated Magic and direct Adventure entries. | Compare selection, grouped stats, four slot identities, costs, the recipient/exchange and read-before-commit states. Check the fixed footer after Back. |
| Church → service → quote/refusal/result; Record → Save | [Church](#5-church-services) | F3 (`--church`) opens the practice Church. Choose Raise for a quote, decline or pay and read the result; Promotion can show refusal. Use the [ordinary Church/Record route](#direct-reproduction) for Save and the [admitted promotion route](../application/church-promotion-design.md#playable-hero-and-reproduction) for an actual rite. | Keep priest and gold visible, then check member/condition/price and distinct choices. Record must hand off to one host page and return to the field. |
| Shop → Buy, Sell, Repair or Deals → selection, quote and result | [Shop](#6-shop-stock-recipient-and-price-before-commitment) | F6 (`--shop`) talks to the faced merchant. Buy and switch directly to F5 to inspect the added item. Return to F6 and sell from its actual slot. For admitted [Repair](../domain/equipment-use-repair-design.md#implemented-ring-loop-and-ordinary-reproduction) and [Deals repurchase](field-and-shop.md#hassan-deals-and-cold-continue), use the connected inputs. | Keep the merchant and recipient pack readable. Compare exact price, gold, full-pack/funds refusals and the return from a canceled quote. |
| Caravan → Join/Purge, Depot or Item | [Caravan pages](#caravan-service-pages) | F7 → Show Caravan (`--caravan`) restores the [registered Map26 approach](../../game/probes/previews/README.md#caravan-sample). Confirm to Talk. Join opens Peter's reserve entry. Item → Give and Depot → Retrieve open their own recipient pickers. | Distinguish active/reserve lists, numbered packs, ordered Depot rows and confirmation. Compare the transfer prompts with F6 Buy. Return from a subpage to its caller and from the root through the service dialogue to the field. |
| Battle move → Main → Magic/Item → Target or confirmation | [Battle decision and target](#from-entry-to-committed-action) · [Target layout](#showing-range-and-choosing-a-target) | F4 (`--battle`): move Down, wait for delivery, Confirm Main, then H → MEND → GUARD A. Back from Target returns to the spell; execute for a production recovery scene. Main also exposes Attack, Item and Stay; connected action families have their own [decision evidence](battle-interaction-baseline.md#production-f4f8f9-contract). | Check cyan move vs warm target marks, acting vs recipient card, unavailable reasons, selected row and fixed footer. On Back, preserve the preview stop and the relevant row. |
| Inspection cursor → unit details or empty ground → Options → Member, Map, Speed or Quit | [Viewing the battlefield](#viewing-the-battlefield) | F8 (`--inspect`) starts on the acting unit; Confirm an occupied cell for details or an empty cell for Options. For Member, switch panes and inspect a slot, then Back twice to the cursor. The [large package](battle-ui-composition.md#reproduce-the-native-member-layout) adds long names and roster pressure. Options Save eligibility remains [host-owned](host-ui.md#access-through-the-finite-demo). | Compare world and detail cards, movement field, Map legend, member conditions, all four slot rows and retained cursor after cover or Back. |
| Playback → result or outcome → next input | [Presentation and outcome](#presentation-outcome-and-usable-return) | F4 MEND covers recovery playback. F9 outcome picker or `--results` / `--defeat` / `--retreat`: advance the before-battle message, confirm a stop, then Attack / Stay / Magic → EGRESS respectively. Read through actual results and resume field movement. [Connected playback and outcome evidence](battle-scenes.md#production-playback-and-result-layout) covers different content. | Keep action cards, artwork and current message distinct; read reward/defeat/retreat text before control changes. |
| System Menu → Settings → category / Help / Change controls | [Host layout](#7-host-menu-settings-save-and-recovery) · [Control editing](input-remapping.md#current-production-boundary) | F10 (`--system`) boots the authored field when opened without a session. With an eligible battle or field loaded, F10 uses that caller. Open Settings → Controls → Help or Change controls → Accelerate → Keyboard → Capture/Review; Back or Apply at the root. The Witch has its own Settings entry in F1. | Compare focus and draft values, full binding names, reader vs fixed actions, muted Apply reason and retained caller on return. Preview preferences are in memory. |
| Host Save/overwrite, Quit, backup and window recovery | [Host layout](#7-host-menu-settings-save-and-recovery) · [Host admission](host-ui.md#access-through-the-finite-demo) | F10 on the authored field shows the Save refusal and supports Quit confirmation. For admitted Save and return/quit, cold Continue, backup and undersized-window recovery, use the [ordinary host cases](host-ui.md#reproduction-and-finite-evidence). The [dedicated native-client demo](host-ui.md#dedicated-numbered-save-and-native-recovery-demo) is planned. | Keep the continuation destination, options and reasons legible. Recovery hides covered pages and restores their selection when the gameplay client is supported again. |

**Confirmed, bounded preview navigation:** at 1600×900, F2 delivered two field text waits
before walking resumed. Starting directly in F10 reached Menu with Save unavailable and Confirm
opened Settings. Switching to F5, F6 and F7 reached Member, Shop and Adventure in the same
field session. F3 mounted the practice Church wait. The deeper choices in the table are mapped
from production owners and the linked observations.

### Typography coverage (#2457)

This inventory distinguishes mounted text and observed boundaries. It follows the control factories and caller
themes under `game/src`, including direct font overrides and manual drawing. The project
scenes mount scripts and contain no independent text widgets or font-size overrides. The
production demo and probes drive or inspect these presenters. Their preview toolbar and
test output are developer surfaces.

| Journey and actual owner | Size source and migration boundary |
| --- | --- |
| Boot and Witch in `Entry/SessionEntryView`, opening in `Entry/OpeningSequenceHost` | Large text On uses body for Start, Skip, reading and Witch choices, opening/loading/diagnostic text, and Witch prose and status. Dialogue controls and tooltips separate the operation hints. Title numerals, logo and opening artwork are raster content. See the [entry and host observation](host-ui.md#entry-and-host-reading-sizes-2457). |
| New game and name entry in `Entry/NameEntryView`, selection/confirmation/save/restore in `Entry/SaveSlotView` | Large text On uses body for name title, editor, validation, choices, slot records, confirmations, backup details and localization coverage. Name and slot operation footers and slot tooltips use hint. Entry, gameplay and window Quit share the slot presenter. |
| Persistent Menu, System, Settings, Help and native window recovery | Large text On uses body for Menu, headings, groups, decisions, refusal reasons, diagnostics, values, binding records and recovery actions and consequences. Separate controls carry operation hints, including Help binding lines, capture instructions and scroll reminders. See the [entry and host observation](host-ui.md#entry-and-host-reading-sizes-2457) for the exercised pages. |
| World waits, Yes/No, item pickups and Search in `ExplorationDialogueView` and `ExplorationSessionView` | Large text On uses 36 for the destination/route, status, return, stopped-scene body and choices. Controls use 29. The bottom shortcut gives the binding and Adventure title their own labels inside one hit region. Native receipts cover guide geometry, the shortcut roles, the Member round trip and all four labels in the mixed return footer. Search mounted a 36-unit result with separate reading and hint rectangles, held the wait through release and restored input on fresh Confirm. Direct glyph and hint-size measurement on the active Search nodes, Choice and stopped-scene typography remain open. See the [field observation](field-and-shop.md#field-guidance-and-shared-footer-2457). |
| Field command list, Shop, Church, Caravan, and Prepare/Item/Magic in `FieldMenuView`, the three service views (including Caravan's depot/item partials), and `FieldActionView` | `FieldServiceMenu`, `FieldChoicePanel` and `FieldPackPanel` were fixed at 24–32. The first batch makes their command/list captions, titles, reasons, transactions and four-slot previews body, and their operation hints hint. Church uses the same policy on its own rows. Visible command captions in these lists belong to `CompactCommandList`. |
| Field member/party accounting in `PartyStatusView`, `MemberPageView`, `MemberRosterView`, `PartyDetailsPanel` and its member partial | The field sheet used scaled 24–32 variants alongside the default body. The first batch makes names, class, stats, spells, items, portraits' unavailable text, accounting and action captions body. The footer instructions and description overflow instruction use hint. The same member sheet is mounted in battle inspection with its current typography pending the battle pass. |
| Battle command, target, and detail families in `BattleMenuLayout`, `BattleCommandMenu`, `BattleStatusCard`, `BattleTerrainPanel`, `BattleInspectionView`, `BattleInspectionOptions`, `BattleOverviewView` | Large Text On uses 36 for decisions, context, cards, inspection details, member data, map legends and known units. Actual input and gesture instructions use 29. The terrain legend wraps beside the schematic without changing its hit geometry. The native samples cover Cursor and Full, Options and Map, four-slot Member, live Apply and the Main, Magic, Item and Target return routes. Map chest and actor fallback markers in `BattleMapViewport` still draw at 20 and 24 and have separate coverage. See the [battle decision and inspection witness](battle-ui-composition.md#decision-and-inspection-reading-sizes-2457). |
| Battle speech, playback, auxiliary item/equipment commands, notices, results and return in `BattleStoryView`, `BattleSceneView`, `BattleSessionView`, `BattleSearchView`, `BattleGiveView`, `BattleDiscardView`, `BattleRetreatView`, and `BattleAppearanceView` | Shared story panels follow 36/29 On for dialogue, auxiliary choices and results. `ContextHint` uses 36 On for the battle feedback body and appearance notices. Native observation covers the appearance label, the movement menu owning its refusal and the return to round-two control. A mounted global battle failure stays open. See the [shared feedback observation](battle-ui-composition.md#shared-feedback-reading-sizes-2457). `AuraRecoveryView` and `PrismLaserView` manually draw phase/recipient text at 9–10 on presentation fallback paths. They can be seen by players on those paths and remain in the inventory pending battle review. |
| Shared artwork, fallback and diagnostics | `ItemDescriptionView` inherits the caller: field readers join the first batch, the battle reader stays with its menu. `CompactCommandList` also serves the battle action and inspection menus. `DiamondCommandButton` hides its internal 28 caption when the list supplies one; the standalone `DiamondMenuView` has no production mount and keeps 28/24. Texture-only command, class, item and title art has no runtime font size. `IdentityIcon`'s 40-unit missing-art marker and tooltip, locale coverage, setting/debug reports and visible asset errors are tracked separately from ordinary game prose. Player-visible messages still require an explicit role or presentation decision. |

Field services, members, entry, host, field chrome and shared feedback have two-role coverage.
The remaining battle and visible fallback paths have their own passes. Small text
Off and its installed preference stay available until the whole table has been implemented and
the resulting player experience accepted. Relative menu placement and content centering have
separate review.

### UI size calibration

Compare Standard and Larger at the same physical client size with **U** in the
[dedicated demo](../../game/probes/previews/README.md#compare-ui-size). These are practice
scenarios in the production host. Geometry below uses Godot canvas units. The 1600×900 client
fits 1920×1080 once. The two larger clients used native coordinates. Windows reported 192 DPI.

| Page and actual client | Observed result |
| --- | --- |
| F2, Chinese, 1920×1080 | At both reading waits the panel stays at (240, 768), 1440×280. Body text changes from 30 to 36 and the continuation hint from 24 to 29. The hint rises 8 units to keep its bottom inset. Both sampled waits fit on one line. |
| F4, English, 1920×1080 | The acting card stays 560 wide and grows from 168 to 195 high. Commands use 29px captions in the same four 80px rows. The reader stays below them at the same x-position. All three English binding lines fit at 26px. Hover over Magic moves the selection from Stay. |
| F5, Chinese, 1600×900 | The sheet grows from 1712 to 1808 wide. The Practice Leaf reader gains 41 units of width and displays the full effect in two lines. The four slots, field accounting, Prepare and Close are visible. Toggling size keeps the first slot focused and mapped D-pad Down selects the second. |
| F8, English 14-member roster, 1600×900 | A narrow selector wrapped its counter, pushing slot four past the inventory viewport in an initial candidate. Giving the selector more width and using 80px slot rows leaves the 38px long name on three lines. Slot four ends at y=798 inside the viewport ending at 808. Resizing to 1080p and returning to Standard retained slot focus. |
| F10 → Settings, Chinese, 2560×1440 | The centered 960×920 panel keeps its bounds. The 36px category names raise the actual row height from 64 to 73. Clicking Display opens the language row at the larger size. Cancel returns focus to Display. Both footer actions fit. |

The [large text setting](ui-design-language.md#large-text-mode) uses these presenter layouts
in the ordinary host. U compares them in memory in the demo. The normal Settings flow verifies
Apply, Cancel, reset and restart against both a fresh namespace and older preferences.
The four-slot capacity observation also exercises full inventory, long item names and unavailable
accounting in both languages. Long dialogue with portraits and choices, target clearance in
connected battles, other service pages and sustained reading comfort remain outside this sample.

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
- **Confirmed, F5.** English Prepare mounted five commands, the numbered Practice Leaf
  row and the recipient page. Back preserved the item slot, command focus, member, party
  and gold. The empty Magic page also returned to its command. The item description
  wrapped above the fixed footer, with the selected item legible against muted empty
  slots. F6 opened a separate shop session. A purchase stayed in that session across
  F5 Supplies and F7, and a repeated F5 reset to the original shop party.

The reviewed toolbar keeps the English tab labels and the sample switch in separate controls.
The final native runs reported no engine or adapter errors. F2 uses a portraitless authored
speaker and F5 uses text-only commands. See the connected routes for portraits, command
art and field recovery. Ordinary desktop and physical-device comfort remain **Unknown**.

### Numbered saves and native window recovery

Use the [dedicated Main sample](host-ui.md#dedicated-numbered-save-and-native-recovery-demo)
to open Witch Continue or field Save with disposable numbered history. The review opens page 2
at damaged slot 7, then exercises the backup offer or protected-write reason. For resize, keep
field Save on page 2 and shrink the native client. Quit Cancel and Restore Window return to the
covered selection. Scaling the F1–F10 preview leaves its internal client fixed.

### Preview gaps and targeted follow-ups

The connected routes above already exercise production behavior. Actual appearance in a dedicated
preview is **Unknown** for the uncovered branches below. Add an entry only for a subsequent review
that needs it. Each proposal retains the real presenter, application admission and Back chain.

- **Campaign service variants and battle content.** Use the connected Promotion, Repair, Deals and
  playback routes for their supported content. If a visual change needs one of those subpages in
  the dedicated preview, stage only its existing admitted approach or package. F8's package
  override is specific to inspection.

### Player-facing copy

Keep the prompt at the point where it changes a decision. A focusable row can say it is unavailable;
an attempted action can explain why. Keep the price, item or recipient, turn cost, overwrite and
recovery path before the player commits. A readable English story row needs the same reading
controls as a translated row; text diagnostics can be inspected separately.

| Scene | What appears in play |
| --- | --- |
| Title / Witch | Start and greeting retain their mapped actions and story. “Choose your journey • Normal difficulty” no longer accompanies every line: only the focused New Game choice shows “Normal difficulty” / “普通难度”. A missing entry translation still displays the English line. |
| Slots / naming | Choosing a slot does not write it. A blank name shows the actual default once; invalid input shows the limit beside the editor. Final Start names the slot, opening return, backup and loss of unsaved progress after success. Back retains the draft. An uncertain write directs both languages to Continue. |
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

- `entry` uses the registered Witch/world inputs. In Chinese, `entry-long` varies the prelaunch
  slot prompt to exercise scrolling; `entry-fallback` and `entry-debug` use a missing entry catalog
  with diagnostics Off/On.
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

**Confirmed.** These observations used the production host, registered campaign packages, scoped test slots and native input events. The two player reports reproduced on base `886cdcdb`. At 1920×1080 the field frame covered x=240–1680. The separate 320px label ended at x=1888 and its Chinese glyphs at x=1777. Testing the label against the screen alone passed. The gameplay Menu button resolved 8px corners in five states. Its actual hover popup independently resolved 3px corners and 30px text.

| Scene and caller | Production observation and disposition |
| --- | --- |
| Title, Witch and slots | New Game and Continue showed the focused row in the Witch column, with 24px between actions and footer. The scaled entry layout is intentional. The name form showed its default, editing keys and immediate errors for eight characters or an unsupported character. A corrected draft survived Back. Settings Help gives a single keyboard instruction. [Entry presenter](presentation.md#production-entry-and-field-dialogue-1606) |
| Field and top-right Menu | In a Ribble slot, the frame now contains both the context label and the Adventure hit area. At 1080p the latter is x=1346–1666 and the Chinese keyboard caption is x=1457–1666. Talk and the mapped speed cue share the other column. Actual mouse press/release, resize during a press, mapped Back, keyboard/pad changes, language Apply and 1440p exercised the same live controls. The button and its hover popup now resolve square corners. [Field controls](field-and-shop.md#reading-input-and-return) · [Host action](host-ui.md#implemented-composition-and-return) |
| Dialogue and choices | Controlled Map3 approach, ordinary directions and Confirm reached a Chinese source question. Reading, attached choices and hint had disjoint bounds. Left/Right moved the selection and Cancel answered No. The supplied portrait and reading viewport keep their own reserved space. [Source question](presentation.md#production-entry-and-field-dialogue-1606) |
| Party and items | Member and Item opened from the field list and Back restored the Item row. The status sheet's operation hint now uses 24px. Inventory keeps four positions. Original 16×24 and mounted HD 64×96 identity textures occupy the same 48×72 field slot. The system action is disabled while Party owns input. [Member and item sheets](field-and-shop.md#current-composition) |
| Shop and Church | Ribble Continue reached two actual counters with Talk, speed and Adventure enclosed. The controlled Galam merchant exposed Buy/Sell, Repair refusal, member, slot, quote, result and Back. The same mapped hint measured 24px throughout. The Church list retained focus on refusal, Record completed the caller, and the shared Save host returned to field. [Shop phases](field-and-shop.md#reading-input-and-return) · [Church caller](#10-production-church-and-battle-command-lists) |
| Battle | At native 1080p the acting and target headers begin at (1328,112). Free inspection places the unit/ground card at (1328,238) in the observed Battle01 position. The overview and right-side close-up card clear the host entry. [Menu clearance and input](#reproduce-gameplay-menu-clearance) |
| Host layers and save recovery | Menu opens on Resume and Back restores the caller. Field cues retire during host cover. Church Record and title Continue exercise the shared slots. The 24px primary failure and translation notice scroll above fixed Cancel/Recover Backup buttons. [1080p slot recovery and overwrite](host-ui.md#slot-recovery-and-overwrite-at-1080p) |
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

Load the [registered environment](../../../docs/operations/local-private-inputs.md) and select the compatible world, scene, entry and catalogs. Use a fresh external `issue1764-*` validation namespace with a copy of a settled field save in slot 1 (observed on Ribble F708). Use its own writable input preferences with instant text and Large text Off, an ignored output directory and the current Debug host. The probe uses Settings Apply on this copy. Default controls start in zh-CN. The reverse run starts in English with Cancel on B and Accelerate on Q / RightY−.

```powershell
$env:SF2_HOST_UI_OUTPUT = Join-Path $freshRun 'field-chrome.json'
& $env:GODOT_BIN --headless --audio-driver Dummy --max-fps 120 --resolution 1920x1080 `
  --path remake/game --script res://probes/field_chrome_observation.gd --log-file (Join-Path $freshRun 'godot.log')
```

The [observer](../../game/probes/field_chrome_observation.gd) checks the rendered character bounds, child and panel rectangles, mounted tooltip, actual bindings, speed hold/release, popup return and adapter state. The [shop reproduction](field-and-shop.md#reproduce-the-bounded-observations) exercises both prices and sizes. Some bounded processes reported two to six ObjectDB instances at exit. Their owner remains **Unknown**.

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

**Components:** entry greeting → vertical text choices. Compare the selected row beside the greeting
frame in English and Chinese. Both keep the same straight edge, and the active row alone has a focus
marker.

Keep the title's original admitted art and the Witch as the visual subject. At the existing 1920×1080
entry canvas, preserve the complete Witch rectangle `(160,92,1024,896)` and the separate right region
`(1216,64,640,952)`. The 32px horizontal gap is real empty space, not a panel extending behind her.
No full-screen shade covers the Witch. Entry's smaller-window scaling remains distinct from gameplay.

```text
+-------------------------- 1920 × 1080 entry ---------------------------+
|                                                      [Settings/help]  |
|   +----------------------------+   +------------------------------+    |
|   |                            |   | Witch's greeting             |    |
|   |       WITCH ART             |   | full readable text           |    |
|   |       reserved in full      |   +------------------------------+    |
|   |                            |      › New Game                      |
|   |                            |        Continue                      |
|   |                            |        [existing entry choices]      |
|   +----------------------------+   +------------------------------+    |
|                                    | current mapped hints         |    |
|                                    +------------------------------+    |
+-----------------------------------------------------------------------+
```

The right side is one layout column, not necessarily one enclosing blue rectangle. The greeting carries stepped gold corners. Individual Witch buttons have a single dark-gold outline. The current choice adds a marker and gold text. A greeting
that requires reading owns the column before choices become available. No new simultaneous menu
is implied by the diagram. Keep existing title entrance, static idle/return and reduced-flash behavior.

| State | What the player should see / do |
| --- | --- |
| Normal and selected | Art stays unobscured; the current eligible choice has a marker and gold text/surface. Preserve the current default choice and Continue eligibility rather than selecting New Game because it is first in this sketch. |
| Unavailable / entry failure | An unavailable Continue or invalid entry resource has an explicit current reason. Safe existing retry/back actions stay reachable; no fake successful load or invisible button. |
| Long greeting / English / zh-CN | Reading grows/pages within the right region. Choices and hints use separate measured space after the reading phase; do not overlay rows on the last text line or shrink the greeting. |
| Covered / Back | Settings uses its existing allowed entry path and restores the same entry phase. A held Confirm or mouse release cannot select a new game on return. Cancel leaves the title on Start. |

The [production entry owner](presentation.md#production-entry-and-field-dialogue-1606) records
the observed layout, inputs, name validation and return from slots.

## 2. New Game, name and slot choice

Reuse the same right-column footprint while the Witch is present. Show a short heading, the current
step, choices/editor, then a fixed action/help area. Never compress the Witch to make more room.
Slot cards identify the actual slot, occupant and supported continuation information; unavailable
or corrupt data does not masquerade as an empty slot. Ordinary history starts with slots 1 and 2,
discovers stored numbered slots and pages the rows. New Game and Save can offer a new numbered
destination. F1 uses a single disposable file. [Manual save history](../application/battle-save-and-continue.md#manual-save-history-and-developer-files)

| State | Layout and return rule |
| --- | --- |
| Choose slot / focus | Clearly separated measured rows and a marker beside the current row. Page controls appear when history spans pages. Long occupant and location information wraps before the confirmation/footer. Opening a slot does not overwrite it. |
| Name editing | The focused editor shows the draft and fixed editing keys. Invalid input brings up the length or character explanation beside it. Enter/Escape retain their physical-keyboard editing behavior. The admitted alphabet and seven-character limit also apply in zh-CN. |
| Invalid name / failed storage | Error sits immediately below the editor or affected slot/action, before the fixed buttons. Keep the draft and safe Retry/Back where currently supported. Do not erase the name or consume the final Start confirmation. |
| Occupied slot / final Start | Separate confirmation names the destination and consequence; Cancel is initially selected where the existing lifecycle requires it. No pointer-down or returning held key can confirm. |
| Long labels / narrow entry window | Wrap and scroll/read within the existing scaled column. Keep full destination and overwrite wording; existing 1280×720 entry support does not imply native 720p gameplay. |
| Back / overlay | Return through the existing slot/name/setup phases with retained draft. Native focus recovery restores editor focus without editing text. System/window recovery covers the editor and consumes its own inputs first. |

This is presentation of the [slot/name lifecycle](../application/opening-session-lifecycle.md#slot-name-and-initial-save-design-1443),
not a change to initial-save publication, backup recovery or format compatibility.

## 3. Exploration: world, speech, choices and Search

**Components:** subject-aware dialogue frame → attached choice only when the script asks. The same reader handles a short portraitless line and a long question with a supplied portrait.

Ordinary field control has an unobstructed world, the existing right-top Menu and the currently
legal context hint. No new quest bar, minimap or resource dashboard is added. The Adventure entry
and Cancel retain their gameplay-menu route; Talk/Search still depend on the actual faced context.

```text
  WORLD / current speaker                                        [Menu]
                    person remains visible

  +---------------------------------------------------------------+
  | [portrait, when supplied] | Dialogue, 30px                       |
  | [reserved 192 × 256]      | wraps in its own text area           |
  |                          |                                     |
  |                          | › Yes          No   [choice phase]   |
  |                          | existing mapped reading/choice hint  |
  +---------------------------------------------------------------+
```

The normal reading frame begins at the existing 1440×280 size, 304px with a portrait, centered near
the bottom safe edge. If that position covers the speaker and the top is clear, select the top
placement once for the live window. Body, portrait, choices and hints are disjoint regions; the
portrait is not an icon floating outside the text window. Do not invent a speaker name from a
sprite or a party-name substitution. Long text uses existing measured expansion/reading pages.

| State | Visible response and boundary |
| --- | --- |
| Ordinary speech / reading | Text and portrait belong to one visible reading composition. Preserve the current ordinary Confirm/reveal policy; Cancel cannot skip story. A new segment resets reading as its owner specifies, even if words repeat. |
| Yes/No or other admitted choice | Show the actual options only in the choice phase, with marker/gold focus. Respect source defaults and source Cancel=No where applicable. Unread text is read before a fresh Confirm can answer. |
| Search result / unavailable action | Show the actual search description and acquisition/full-pack/no-result feedback in the same family. Search is not Talk. Cancel/right click may dismiss the Search result under its existing contract; an acquired item stays acquired. |
| Long source lines / translated text | Preserve meaningful Search line breaks, the current portrait column and complete fallback text. Grow/page the body, then keep the choices and footer reserved. A full-pack refusal is not clipped to make room for an item name. |
| Closing / next speaker | Close portrait and frame as one visible result when the owning close is due. The [coordinated exit](presentation.md#coordinated-dialogue-exit-1613) keeps the portrait mounted through the existing wait and retires it with the window. |
| Host cover / return | An allowed Menu covers the reading state without advancing it. Return restores that same phase and page; release barriers prevent an extra advance. A stopped scene displays its real failure over world fades, not an invented Continue. |

Field commands use the compact right-hand list beside the visible world. Member, Magic, Item and
Search retain their original art and admission. Show Search's actual reason when it is unavailable.
Back from preparation restores the initiating choice, then Back returns to field control. The
[production field menu](field-and-shop.md#reading-input-and-return) owns Up/Down selection,
Left/Right reading, pause and the member-before-item-operation flow.

## 4. Party, inventory and preparation

Preserve source-grouped information rather than producing a dense spreadsheet of every stat.
The member list is the navigation column; the selected person's name/class/level, HP/MP, combat
statistics, items and spells remain grouped in the detail region. Prepare opens the existing
action flow; it does not turn Party Status into a battle command sheet.

```text
  +----------------+  +---------------------------------------------+
  | Members        |  | Selected member · class / level              |
  | › Bowie        |  | HP / MP            combat statistics          |
  |   Sarah        |  | Items              learned spells            |
  |   Chester      |  | [selected item/spell detail or current pane]  |
  +----------------+  +---------------------------------------------+
                      [Prepare]                         [Close/Back]
```

| State | Layout and interaction |
| --- | --- |
| Member / pane selection | One marker per active navigation area; the selected member persists while a detail pane scrolls. Gauges and values remain current. Prepare/Close are ordinary actions, not both permanently gold. |
| Item / spell / equipment | Current inventory slot and real item/spell name, cost and prospective equipment change are explicit. Selection previews; a separate existing confirmation commits. A long list scrolls with the selected row visible. |
| Unavailable / no effect | Use the actual query reason; retain muted focus for inspectable unavailable rows. Field HEAL/Herb is not promised as free HP recovery. Unsupported effects remain explicit rather than looking like successful healing. |
| Give/exchange / Drop | Show the owner and item. Focusing a recipient reveals their four fixed slots. If their pack is full, select the numbered return slot before confirming the exchange. Back restores the parent selection. Successful transfers or Drop remain completed when the result is dismissed. |
| Long names / wide values | Grow rows/detail within the reading region, preserve full counts and costs, and use existing detail scrolling. Keep fixed Prepare/Back areas outside scroll content; do not reduce all text to fit the longest metadata. |
| Cover / Back | Back unwinds action → member/pane → originating field menu or direct field entry as currently owned. Party's current host-Menu exclusion stays; no new overlay access or remote-service return is introduced. |

The [Party agreement](presentation.md#party-details-agreement) and
[field preparation owner](../application/opening-session-lifecycle.md#implemented-field-preparation)
retain the detailed capabilities. F5 Members and F8 Inspect → empty ground → Member
mount the [shared roster and detail page](battle-ui-composition.md#shared-member-page-2154).
Prepare belongs to the field caller. Apply the same labeled-list treatment to Use/Give/Equip/Drop
and the admitted item/recipient/return slots. Distinct copies of an item keep their slot identity
when focus moves or Back restores a choice.

**Confirmed, visual preview:** run `DesignPreview.tscn` with `--resolution 1600x900` and
`-- --members`, then press L for English. The F5 footer kept its wrapped operation hint, Prepare
and Close in separate readable regions. The English caption is literally `Prepare…` in
[the catalog](../../game/localization/en.po); the visible ellipsis is part of the title.
Capacity under other long localized captions and ordinary desktop/device comfort remain
**Unknown**. The [large F8 review](battle-ui-composition.md#reproduce-the-native-member-layout)
covers a different roster and deliberately long content.

## 5. Church services

Use the compact right-hand service list with the priest visible. Each row shows the original
command icon and its localized name. Up/Down changes the selected service. Leave has a
separate row. A refusal expands the panel below Leave, keeping all service hit areas fixed.

```text
     priest and room                       Church          Gold [amount]
                                           [icon] Raise
                                           [icon] Cure
                                         › [icon] Promotion   Unavailable
                                           [icon] Record adventure
                                           [Leave]
                                           [actual reason for this choice]
                                                         [mapped hints]
```

In Chinese, scan 复活 / 治疗 / 转职 / 记录冒险…（存档） before moving focus. In English, compare
full service names against the existing short icon captions. Confirming an eligible service replaces
the list in the same side region with the member,
condition, exact price and Confirm/Decline prompt. Check that the priest remains identifiable while
reading the longest reason. The reviewed Church veil dims the room while the list stays on the right.

| State | Layout, transaction and return |
| --- | --- |
| Root / selected service | Show each name with its original icon and focus marker on the current row. Keep current gold visible. |
| Treatment quote / confirm | Replace the service list and use a reading panel with the actual next source-ordered member, condition, exact price and funds, followed by distinct Confirm/Decline rows. No new member picker or remote service. |
| Unavailable / refusal / no eligible member | Actual curse, promotion, funds and no-member reasons remain readable. A refusal is located where the quote/result belongs, not as a fleeting toast behind another panel. No automatic payment. |
| Long reason / name / localized hint | Grow the reading region or page the reason. Keep the focused row visible and measure the full mapped footer. Do not shrink fonts or delete hints to preserve the starting height. |
| Promotion | With an admitted class variant, select a member, read regular/special class and item terms, and confirm or decline. Keep the result and Back in the Church caller. |
| Result / Back | Result acknowledgement proceeds to the next real offer or services. Cancel declines the quote or leaves services as the existing wait dictates; prior paid treatment is retained. Restore the prior service focus where supported. |
| Record / host overlap | Record completes the Church caller before the shared Save host opens at a legal settled point. Do not stack slots above an active ChurchWait or restore a consumed quote after Save. Other host/gameplay modals retain current exclusion. |

The reviewed layout uses the transactions defined by the
[Church/save agreement](presentation.md#church-and-shared-save-agreement-1519).
The [promotion owner](../application/church-promotion-design.md#playable-hero-and-reproduction)
describes the admitted classes and connected service route. Raise and Cure keep their treatment
eligibility and quote; the practice Church can refuse Promotion.

## 6. Shop: stock, recipient and price before commitment

Buy, Sell, Repair and Deals use the right-hand service list. Stock, recipient or owner,
slot and quote replace it in place. The person's four-slot pack sits immediately to its
left during recipient, slot and quote decisions. The quote names the item, member and
price and shows the balance before and after payment. Keep the merchant visible.

| State | What must remain legible and actionable |
| --- | --- |
| Buy / Sell selection | Marker identifies the current mode and subsequently the stock/owned-item row. Show the actual eligible stock and owner; no implied infinite depot or cross-town catalogue. |
| Recipient / equipment preview | Name and occupied slots remain visible before purchase. Show only the existing equip/stat information; do not invent a purchase-and-auto-equip action. |
| Insufficient funds / pack full / unsupported | Explain the actual refusal beside the affected selection/quote. Show the Repair slot refusal when it applies and the actual Deals stock or empty state according to custody. |
| Repair | Show the selected broken item and actual price before agreeing to Repair; return to owner/slot selection with unchanged custody on decline. [Repair route](../domain/equipment-use-repair-design.md#implemented-ring-loop-and-ordinary-reproduction) |
| Long stock names / wide gold | Allow taller rows and an aligned amount column; never cut a digit or replace the full price with an ellipsis. Scroll stock independently of fixed Back/confirm controls. |
| Confirmation / result / Back | Display item, member and exact payment before the existing explicit commit. Back unwinds the current provisional phase; a successful sale/purchase stays committed. Leave completes the real service caller. |
| Overlay / access | The real service owns input throughout; no Party/Menu panel competes for clicks. No near-town shortcut is added. Actual Galam caller/setup admission stays with the [capability owner](../capability-status.md#finite-galam-shop-and-purchased-supply-closure). |

The [Galam shop observation](field-and-shop.md#verification-boundary-and-remaining-gaps)
covers actual payment, slot changes, refusal and the merchant’s return to walking.

### Caravan service pages

The ordinary Caravan uses the field choice and pack panels. Keep the selected member's HP/MP and
pack beside Join/Purge choices and show the confirmation for relief or dead members. Depot shows
ordered stored items and the selected member's numbered pack for Deposit, Derive and exchange.
Item routes Use/Give/Equip/Drop through the real service caller. Check the stored/donor slot,
recipient or return slot, then the confirmation or refusal. Back unwinds the operation. Back at
the root opens the exit dialogue. Confirm through it to restore walking. [Current Caravan composition and routes](field-and-shop.md#caravan-formation)

Select **F7 Field → Show Caravan**, then Confirm at the Map26 approach. The sample opens with
eleven active members, Peter in reserve and an empty Depot.

- **Join / Purge.** Open Join and select Peter. Read the result and return to the root with Back.
  Open Purge to review active members and their packs. Selecting the leader shows the protection
  result. Back returns through the selection to the root.
- **Depot.** Choose Depot → Deposit → Bowie → Wooden Sword in slot 1. The pack loses the item and
  the Depot gains it. Continue through the receipt and back to Depot. Retrieve opens its stored
  row and asks “Who should receive this item?” / “由谁领取这件物品？”. Choose a full recipient such
  as Sarah to read the return-to-Depot prompt. Back through the picker and stored row to the root.
- **Item.** Choose Item → Give → Bowie → Wooden Sword. The picker asks “Give to whom?” / “交给谁？”.
  Choose Sarah to read the full-pack exchange prompt. Esc returns to the picker and then to the owner
  selection. Back out to the root. Esc opens the exit dialogue. Confirm through it to walk.
- **Use.** Choose Item → Use → Sarah → Brave Apple in slot 2. The target page shows
  “Use on whom?” / “对谁使用？”. Esc returns to the member-pack picker before the item is used.
- **Shop comparison.** In F6, choose Buy → Medical Herb. The recipient page keeps
  “Who receives the purchase?” / “由谁收下物品？” and shows the stock price. Esc returns to stock.

Press F7 again to restore the initial formation, packs and Depot.

**Confirmed at 1600×900 in the dedicated preview.** On the Give, Retrieve and Use target pages, the
English and Chinese headings were readable above the focused rows. The pack slots stayed visible beside
the list, and the scroll area cleared the wrapped footer. Use L to compare languages on the same page.
The live projection also confirmed the member-pack and both full-pack exchange headings. Back from Give
exchange kept the donor pack, and Back from Depot exchange kept the stored row.
[Prompt and service ownership](field-and-shop.md#caravan-formation)

The Map26 run observed Peter's Join, leader protection on Purge, the Wooden Sword moving to
Depot, Give cancellation without a transfer, retained root focus and walking after exit text 10.
A field save wrote to the preview file. F7 restored the starting pack, Depot and roster from
the read-only seed. The Chinese seed reached the localized root through direct launch.

The Map22 callback, vehicle entry, full-party relief and other service outcomes are available
through their [connected routes](../application/caravan-services-design.md#current-formation-implementation).
[Preview launch and isolation](../../game/probes/previews/README.md#caravan-sample)

## 7. Host Menu, Settings, Save and recovery

The [implemented F10 host layout and finite observations](host-ui.md) apply this design to the
ordinary Menu, preferences/help, shared slots and window recovery. Its access table retains the
existing per-phase settings and save predicates; headless evidence does not imply desktop or human
visual acceptance.

#### Standalone buttons and grouped rows

The title Start, Witch choices, name actions, opening Skip, gameplay Menu, inspection Back,
save confirmation actions, and Settings/Help footers use a single 1px gold edge. System Menu,
numbered slot rows and scrolling settings choices share their container's outer ornament.
Exploration service lists and battle Main/inspection Options keep their existing custom row
presenters. Battle Main encloses all four actions in one panel.

**Confirmed:** in the dedicated [DesignPreview](../../game/probes/previews/README.md) at
1600×900, F1 → Start → skip greeting showed thin individual outlines on the Witch actions.
Hovering Settings brightened its blue fill. Holding the left button darkened it and turned its text
gold. Release opened Settings. With longer English and Chinese New Game captions supplied
in memory, both wrapped to two lines inside the outline, clear of the selection marker.
New Game → empty slot → type eight Latin letters showed a dimmed Use Name beside an enabled Back
and the seven-character limit above them. F10 on the authored field showed muted Save/Load
rows and reasons inside one outer frame. The selected Settings row uses the same 2px focus outline as the footer actions.

At 1920×1080 the English and Chinese Settings root and Controls pages kept the selected
reset footer's outline and marker clear of the label and hints. Reproduce these pages using
the [settings preview case](input-remapping.md) or navigate from
F1 Settings. A separate ordinary-window input check skipped the opening, opened Witch Settings
and returned to the Witch. **Unknown:** player approval and physical-controller reading comfort.

The right-top Menu remains an unmistakable host entry with its own safe region. Its centered 800px
menu groups the current Journey and Session actions. Cancel or Menu resumes play. Use the shared square
surface treatment and ≥64px rows. Existing unavailable rows keep their explanatory text even
when directional navigation skips them. Do not add a second persistent toolbar.

| Page / state | Normal and focused composition | Unavailable, long, covered and return states |
| --- | --- | --- |
| Menu | Settings receives initial focus. Journey and Session are quiet group headings. Selected action uses marker/outline plus gold. | Save, Settings and New Game retain their real access predicates. Longer reasons wrap. Mapped Cancel, right-click or Menu resumes the retained gameplay phase after release. |
| Settings / help | Current preference label, value and description are aligned; the root Apply action sits outside the reading/scroll area. Focus identifies the edited control. | Apply publishes the draft. Cancel returns through the current page. Controls → Change controls keeps capture and review in the shared draft; Help reads installed bindings. An incomplete draft keeps Apply unavailable with its reason. Long bilingual help scrolls. Return to the originating host page without applying on Cancel. |
| Save slots / overwrite | Paged numbered history with clear focus, full continuation destination and the new-slot action when offered. Overwrite is a separate consequence panel, Cancel initially selected. | Unavailable location is a reason, not a disabled-looking successful save. Wrap occupant/date/location/error text; keep Retry/Back where legal. Back from confirmation → slots → Menu for that origin; Church entry follows its completed-caller route. |
| Continue / backup recovery | Name the actual primary failure and the offered backup; recover only through the existing explicit choice. | Never label corrupt primary as Empty or silently load backup. Preserve the failure detail and safe Back. Loaded state, not UI recollection, determines the resulting world. |
| Quit / session replacement | Quit shows the clean/dirty consequence with Cancel initially selected. The replacement menu opens on Settings and also offers New Game. | Long warnings fit before action rows; no destructive click-through. Cancel returns to the origin, including recovery if it owned entry. |
| Undersized-window recovery | Recovery is the sole visible host action owner; offer the current legal restore/fullscreen/quit actions. | A physical client narrower than 1600px or shorter than 900px pauses gameplay and hides covered pages. Returning to a supported size restores the same host page and selection. At 1600×900, gameplay scales the 1920×1080 logical canvas. |

Keep the current [system Menu](presentation.md#system-menu-agreement-1518),
[preferences](presentation.md#basic-preferences-agreement),
[Save/Quit](presentation.md#gameplay-save-and-quit-windows-1450) and
[window recovery](presentation.md#window-support-and-recovery-1455) authorities.
The [implemented battle Save/Continue contract](../application/battle-save-and-continue.md#implemented-ordinary-host-boundary-c)
supplies admitted settled-Movement eligibility, Save and return / Save and Quit with shared history,
battle destination labels and fresh-process continuation. The [host observation](host-ui.md#reproduction-and-finite-evidence) covers a real save and fresh-process Continue at the saved actor.
The current user slot and backup must never be a design-validation fixture.

## 8. Battle: one complete decision, then its consequences

The [#2079 battle composition](battle-ui-composition.md#phase-focus-and-return) is mounted in
production. The [battle feature trace](battle-interaction-baseline.md#one-player-decision-from-entry-through-return)
owns gameplay and source evidence. [#2090](battle-ui-composition.md#vertical-battle-main-2090)
restores four vertical Main rows above the bounded reader. The [terrain frame](battle-ui-composition.md#terrain-panel-beside-the-focused-unit)
sits 12px below the acting card in the preferred right column. If the stack would cover the
board subject, the card, terrain, controls and reader move together to the clear left column.

```text
   Round                                              Acting unit              Class · Level
                                                      HP
                                                      MP
                                                      Land effect · Coordinates

   Battle board                                       [icon] Attack
                                                      [icon] Magic
                                                      [icon] Item
                                                      [icon] Stay / Search

                                                      Consequence or refusal
                                                      Mapped hints        Back
```

Up/Down moves through the rows and wraps at either end. Confirm or a complete row click chooses
the command. Magic and Item replace Main with a scrollable list below the terrain frame. The footer keeps
its bounds as offers change. Left/Right reads overflowing descriptions in Main and child lists,
and the wheel reads the body under the pointer. Read feedback uses the active bindings and appears
only when there is overflow. In Target, the shared board cursor marks the eligible recipient and
the recipient's card takes the card position. Allied compact cards show current level in Movement,
friendly Target and playback. Back restores the chosen level, slot or command.

[#2080](battle-ui-composition.md#fresh-target-input-and-direct-stay) delivers fresh target input
and direct Stay. [#2081](battle-ui-composition.md#read-only-inspection-and-the-member-view)
delivers the inspection movement field. [#2154](battle-ui-composition.md#shared-member-page-2154)
uses the shared field and battle Member page and its own Back target. The inspection footer contains the instructions. Cursor and details also place a Back button in that footer. Cursor keeps identity and vitals on the unit card and coordinates on the terrain panel.
Cancel or a complete right-click returns to the caller. Cursor and detail pages also accept a complete left-click on their Back button. Board-unit details restore the same cursor. The member page returns to the Member option.
[Reader, return and card observation](battle-ui-composition.md#shared-description-reading-and-inspection-return)

The selected spell reader describes the chosen level on Battle Magic and field Prepare Magic.
The shared battle view leaves the action strip unmounted and gives its space back to the
battlefield. [Spell reader](battle-ui-composition.md#selected-spell-descriptions) ·
[Current-round display status](battle-ui-composition.md#current-round-order-2065)

### From entry to committed action

| Decision phase | Visible composition and focus | Invalid/long state and return |
| --- | --- | --- |
| Battle entry / before player control | Present the existing scene/intro dialogue and real entry status. No commands while the script owns play. | Long intro uses the story reader; existing Skip appears only when eligible. No new deployment or pre-battle equipment screen is inferred. Host cover preserves delivery. |
| Movement | The acting card and terrain frame support the shared cursor and movement field. The round stays in the opposite column. The cursor follows the displayed actor through preview and undo. | Preserve actual range/refusal feedback; no invented path legality. Confirm opens actions. Current Cancel and movement-preview behavior remain session-owned. [Held directions](presentation.md#battle-directional-hold-and-mode-isolation-1615) repeat within Movement. |
| Main action | Four deep-blue rows beneath the terrain frame each contain the command icon and label. The footer shows the consequence or refusal. At a registered faced chest, the last row offers Search under the [existing admission](../content/profiles-and-trust.md#battle-search-admission). | Disabled focus is inspectable and cannot commit. Left/Right reads long reasons in the fixed reader without moving focus. Main Back resumes Movement at the legal preview. Range is still calculated from the turn origin. If equipment puts the preview beyond current MOV, Back delivers the existing return path. Choosing ordinary Stay commits once at the legal stop. [Battle input behavior](battle-ui-composition.md#fresh-target-input-and-direct-stay) |
| Spell / item list | A scrollable list replaces Main below the terrain frame. Rows identify the actual spell level, MP cost or inventory slot, and the selected offer's reason or detail uses the footer. | Confirm enters an enabled offer. Back restores the same command without changing resources or RNG. |
| Target / affected area | One cursor marks the eligible recipient. One field shows reach and affected cells. The recipient card replaces the acting card. Cycle, Confirm and Back use the footer. | An empty, defeated, wrong-side or out-of-range cell clears the cursor, recipient card and effect inset. Confirm cannot commit the old target. Back returns to the prior row or Main. |
| Equipment / Give / Drop | Reuse the auxiliary presenter and advertised mapped shortcuts from action choice; show the actual candidate, owner/recipient or consequence in one reading panel. | No simultaneous unrelated equipment/item/spell stacks. Preserve read-before-confirm and cancellation. Product connected Equip/Give have separate [Content admission](../content/profiles-and-trust.md#connected-battle-give-admission); [Drop](../content/profiles-and-trust.md#connected-battle-discard-admission) binds its own finite free transaction. Controlled field-only equipment bindings remain immutable. This layout grants no new mouse coverage or transaction capability. |
| Commit | The explicit current command owns payment/action commitment; UI retires the provisional pages and switches to the real presentation phase. | A refusal/stale offer remains with its current responsible view and reason; do not invent success or silently submit a previous choice. Returning held directions/Confirm cannot act on the next phase. |

### Showing range and choosing a target

During Movement, cyan edges mark traversable cells and a translucent fill distinguishes legal stops.
An occupied ally cell can be crossed without becoming a stop. The board draws the warm reach field
on the Target page, and a lighter inset marks the affected cells around the legal candidate.
A radius-zero effect and the cursor share one cell. The remake uses a restrained 1.2-second pulse.
Reduced Flash holds the fill steady. The original varies the tile palette during its pulse.

Up/Left selects the previous eligible combatant and Down/Right the next, wrapping within the
action's living, in-range target list. Each fresh direction or Target shortcut cycles once. Release
the key or D-pad button, or return the stick to neutral, before reusing that input. Hover previews
a candidate from the list. A complete left-click on the same legal unit commits the action.
A single candidate stays selected. With none, show the reason and Back. Returning to the command
menu allows the player to reconsider the move.
[Original grid construction](../../../docs/research/battle/battlefield-pathfinding.md#range-and-target-construction)
and [target input](../../../docs/research/battle/battle-functions.md#confirmed-player-control-state-machine).

### Viewing the battlefield

During free inspection, pointer hover and directional focus reveal the same short status.
The unit card uses the shared left name and right class and level header above stacked HP and MP.
If the header lacks width, the class and level move below the name. The separate Land effect
panel sits beneath the card and keeps its label and coordinates on both occupied and empty cells. It shows
the inspected unit’s setting or the regular ground mover’s reading on an empty cell.
Impassable cells show a localized status and an unavailable value reads as a dash.
Confirm on empty ground opens battlefield options. Confirm on a unit opens
its read-only detail sheet. Back restores the inspected cell.

For mouse camera control, use the exposed board edge during free inspection. On the 1080p
review canvas the band is 32px wide, with a 180ms dwell and a speed of two to six cells
per second according to pointer depth. The clear outer window rim also supports a pointer
pushed against the top or bottom edge. Diagonals share the same maximum speed. Center axes
that fit and stop scrolling at the encounter bounds. Keep hover and click aligned with the
moving map. Interior movement, a button press, keyboard or pad navigation, window exit,
focus loss and modal entry end the gesture. Re-entry requires fresh pointer movement.

The [battle interaction baseline](battle-interaction-baseline.md) records the original inspection
path and current cursor, details, Map, Member, Speed and Quit consumers. Empty-ground options
use the same labeled command items with each option's original art. Identify the inspected unit and terrain beside the freely moved board cursor.
The whole-board Map has room for its unit list and legend. Only disclosed unit/terrain facts
appear. Movement Cancel finishes the real undo before inspection opens at the origin. Main Cancel resumes Movement at its legal preview. On another unit, closing details restores the cursor. Map returns
to Options, then cursor. Subordinate pages hide the board cursor and retain its cell.
Member shares the field roster and sheet and returns directly to Options. Battle Quit uses its existing save eligibility and return
flow. Cyan ally and red enemy fields show traversal and legal stops from the inspected unit's actual
cell. It clears on empty ground, subordinate pages, host cover and exit.
[Inspected movement and shared members](battle-ui-composition.md#read-only-inspection-and-the-member-view)

### Battle card and terrain visual review

In the [production DesignPreview](../../game/probes/previews/README.md), use F4 Practice Yard.
Move down one cell and Confirm for Main. Open Magic, select MEND, cycle to Guard A and
commit. F8 opens inspection on Medic A. Move right from (3, 3) to (4, 3) to see the terrain
frame stay in the same column while the card clears and the reading changes from 15% to 30%.
Use L to switch language and repeat at 1920×1080 and 1600×900.

The English and Chinese previews showed the level on the name row and the terrain frame below
the acting and inspected cards. Main and Magic kept the row and reader legible. The friendly
target and MEND playback showed the card alone. Guard A's recovery displayed 12/12 HP and the
zero-MP dash beside the recovery message without overlap.

For the long-name case, open F8 with a scratch Practice Yard package. Set Medic A's maximum
HP to 30,000 and starting HP to 29,999. Use
`very-long-controlled-medic-name-for-wrap-and-five-digit-vitals` in the definition, start and
placement. At 1600×900 the two-line name left the level on its own row and both HP/MP values
readable. A controlled Chinese sample in the mounted hover card used
“北境守望祭司远行队医伊莉莎白西风谷巡旅护卫队首席治疗师” and “祭司 · 等级 1”.
It showed the same reflow at 30px with the terrain and instructions clear. That check exercises
the card's layout with supplied text. Campaign-wide visual acceptance and physical-device
reading comfort remain **Unknown**. [Native input and geometry](battle-ui-composition.md#readable-battle-status-cards)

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

- **Aligned — target preview versus execution (#1686).** The actual English and Chinese F10
  targeting help now distinguishes hover preview from a complete legal-target click, which executes
  immediately without another Confirm. An invalid click cannot submit an earlier target; Back remains
  free. The
  [narrow observer](../../game/probes/engine_battle_vitals_observation.gd) checks actual
  help and real mouse/pad/Cancel input. Cases `help`, `battle` and `wide` select the ordinary field,
  controlled private Battle01 or a prelaunch authored variant; use the
  [existing production launch/environment recipe](battle-interaction-baseline.md#direct-production-reproduction)
  with that script, `SF2_VITALS_CASE`, a fresh `SF2_VIEWPORT_OUTPUT`, matching input settings and
  `SF2_COMPACT_START` for private/field starts. [English](../../game/localization/en.po) ·
  [Chinese](../../game/localization/zh_CN.po) · [Current decision projection](battle-ui-composition.md#battle-decision-projection-2107)
- **Active input hints (#1544).** Movement, command/target and auxiliary cues now use the most
  recently effective keyboard/mouse or pad binding. Pure cue refresh preserves the live command,
  target and reader; full Help retains alternatives. Unknown layouts use localized positions;
  physical controller recognition and human discovery remain with #1456.
  [Battle footer](../../game/src/Battles/BattleCommandMenu.cs) ·
  [Mappings and acceptance](presentation.md#mappings-first-use-and-reading-limits)
- **Movement input.** F4 and the game use mapped directions, then Confirm. Mouse input is
  supported on full Main rows, child rows, eligible targets and the free-inspection board.
  [Preview controls](../../game/probes/previews/README.md#scene-ownership) ·
  [Movement agreement](presentation.md#battle-movement-range-agreement) · [Production input](battle-interaction-baseline.md#production-f4f8f9-contract)
- **F4 decision vitals and layout.** The acting and recipient cards use stacked HP and MP rows
  with aligned bars and readings, a measured name and admitted ally class/level, and a double-gold
  frame. Inspection and close-ups use the same unit card. Movement and inspection use a separate panel for coordinates and land effect.
  The Main or child list sits below the card, clear of the fixed footer. Long reasons scroll
  inside the reader. The card and footer move together when the preferred column covers the subject.
  The [native observations](battle-ui-composition.md#reproduce-slice-1) cover wide values, long text
  and disjoint geometry. [Decision cards](../../game/src/Battles/BattleMenuLayout.cs) ·
  [Mini-status card](../../game/src/UI/BattleStatusCard.cs)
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
  [Optional guidance](modernization-design.md#optional-objective-and-destination-guidance-1578) ·
  [Context hints](presentation.md#minimal-contextual-hints-1544)

## 10. Production Church and battle command lists

Church and Inspection Options use the [compact list](../../game/src/UI/CompactCommandList.cs).
It reserves the marker, 72×72 command icon and 30px label within each 528px row. Rows start at
80px with 8px gaps and grow for wrapped labels. Admitted frames alternate every 250ms on selected
available rows. Reduced Flash holds the selected frame. Public commands without mounted art
display their localized names. The [field and shop lists](field-and-shop.md#current-composition)
also use this component.

Battle Main uses one blue-and-gold frame around Attack, Magic, Item and Stay/Search. In F4
Practice Yard, confirm the stop to see all four rows between the separate terrain frame and the
reader. Compare the outer edges with the acting card and reader. The idle rows share the panel's
blue interior, with the focus marker, unavailable tint and transient pointer feedback still visible.
Check English and Chinese at 1920×1080 and 1600×900. Magic and Item replace the Main frame
with scrollable child rows and 48×72 identity icons where mounted. Target leaves only its own
controls. The [current battle observation](battle-ui-composition.md#vertical-battle-main-2090)
covers frame geometry, row clicks, child pages and Back.

In the native F4 preview, both languages at both client sizes showed all four captions inside
the shared frame. The frame aligned with the card and reader and left the terrain frame clear.
The public sample showed the unavailable Attack tint and the gold marker on Stay. The separate
[long-text observation](battle-ui-composition.md#reproduce-slice-1) checks row growth and a
right-edge target that moves the target card and reader to the left.

Church places the measured 560px service panel on the right, below the host safe area, with the
room under a 35% veil. Up/Down moves through the four services. Mapped Cancel or a complete
right-click returns from the service list. Focus and refusals keep the root hit areas fixed.
Promotion is unavailable in the public Church sample. See the
[production promotion routes](../application/church-promotion-design.md). Quotes retain
the actual source-ordered member, condition, funds and exact price; Cancel declines and paid
results stay paid. Record completes the caller before the shared Save host opens. Back from that
host resumes field control; reopening services requires a fresh priest interaction.

### Direct reproduction

Use this [compact command observer](../../game/probes/engine_compact_commands_observation.gd) for
Church and the authored Search case. It uses the ordinary presenters and installed bindings,
reading state, drawn icon identity and geometry. It does not mutate a running session, take screenshots, copy a world,
or write player saves. Select the registered full-world/entry/battle inputs and an independently
named namespace beneath the external validation save root using the
[environment owner](../../../docs/operations/local-private-inputs.md).

After loading that environment in the launching PowerShell process:

```powershell
uv run sf2 verify adapter
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
& $env:DOTNET_BIN build remake/game/Sf2.Remake.Godot.csproj --configuration Debug --no-restore
$env:SF2_COMPACT_CASE = 'church'
$env:SF2_COMPACT_START = $controlledStart
$env:SF2_INSPECTION_ROUTE = 'pad' # keyboard, pad, or remapped (installed keyboard bindings)
$env:SF2_VIEWPORT_OUTPUT = Join-Path $freshRun 'native.json'
& $env:GODOT_BIN --headless --path remake/game --audio-driver Dummy --max-fps 120 `
  --resolution 1920x1080 --script res://probes/engine_compact_commands_observation.gd `
  -- --input-settings $inputSettings
```

The start file is beneath this checkout's ignored `local/` and is consumed through the existing
`StartPreVoyageLocalizationObservation` before any session mounts. Church uses map3, entity0,
cell `(32,13)`, facing1, speed32 and flags `0,1,2,32,33,34,66,67,80,600,602,603`.
Use English or zh-CN instant-text settings. The remapped observation used U/J/K/L for
Up/Down/Left/Right and Q/B for Confirm/Cancel. The Church route resizes its own viewport
to 2560×1440 and back.

For `authored-church`, derive an ignored copy of the public `localization-pilot.json`, changing
only `start.program` to `{"program":"practice-church","instruction":0}`, and pass it through
`--authored-package`. This observes the actual quoted Raise payment and held-confirm guard.
For `authored-search`, pass the existing public `battle-search.json`; its ordinary movement and
facing must produce the real Search offer, explicit confirmation and Item result. Neither authored
case invokes private admission. Outputs and supporting scripts stay worktree-local; a few serial
native cases are sufficient and each is bounded to under 60 seconds.

**Confirmed, compact-list observations.** English/zh-CN Church used keyboard, custom bindings,
pad, complete row clicks, and canceled relayout gestures. The Church cases observed refusal,
authored quote/decline/payment and the Record host return. The authored Search case observed the
contextual Search offer and result. The earlier Battle01 compact-list run recorded HEAL targeting,
Item and Stay cancellation, and resource and RNG equality during browsing. The
[current production contract](battle-interaction-baseline.md#production-f4f8f9-contract)
links the restored Main rows and the phase layout observations. Some compact-list runs reported
ObjectDB exit warnings (4 or 6 instances). Their cause remains **Unknown**.
