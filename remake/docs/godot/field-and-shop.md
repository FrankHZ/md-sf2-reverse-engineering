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

## Church services

- **Callers / entry.** Talk to an admitted priest and finish the service greeting. The
  [caller program](../application/opening-session-lifecycle.md#church-and-shop-entry-greetings)
  supplies the Church wait and continues when it closes. The practice sample supplies its own wait.
- **Regions & fields.** A compact list beside the dimmed room shows current gold and the localized
  Raise, Cure, Promote and Record rows, with command art where mounted. The reason or Record
  explanation has its own reading label above the current binding hint.

**Actions**

| Operation | Visible / enabled | Result | Back / return |
| --- | --- | --- | --- |
| Raise / Cure | Both rows are available at the root | Open the first [treatment quote](#church-treatment-quote) or a no-applicable-member result. | Acknowledge the last result to return to this service row. |
| Promote | Row is always shown. Enabled when the session has promotion variants. | Open [promotion members](#church-promotion-members) or a no-applicable-member result. Activating the unavailable row explains the refusal in place. | Return through the promotion flow. |
| Record adventure… (Save) | Available at the root. Focusing it shows the Save explanation. | Complete the Church caller and [request shared Save](#church-record-and-field-return). | Save Back returns to the field. |
| Mapped Cancel / complete right-click | Root owns input after release | Leave the Church service and continue its caller. | Finish any remaining caller work to resume field input. |

- **States.** Up/Down and pointer motion focus the rows. Confirm or a complete row click
  activates the focused choice. Root return restores its service focus. Refusal and Record
  copy use the body reading role. Bindings use the hint role.
  [Large text mode](ui-design-language.md#large-text-mode) · [Focus and return](ui-design-language.md#focus-action-and-return)
- **Status & evidence.** Implemented. **Confirmed** at the sampled practice and connected
  callers for focus, unsupported promotion, Cancel and separate Record handoff.
  [Church checks](../verification/field-programs.md#church-service-observation) ·
  [Church records](../evidence/field-program-verification-records.md#church-service-records)

## Church treatment quote

- **Callers / entry.** Raise or Cure with an applicable treatment, or Continue from the prior
  result when more offers remain. The session selects one member at a time in source order
  within each treatment family. Cure visits Poison, Stun and admitted worn-curse treatments
  in that order. [Eligibility and costs](../application/opening-session-lifecycle.md#implemented-opening-church)
- **Regions & fields.** The side reading panel shows the treatment, member name, exact cost,
  current gold and separate Confirm treatment and Decline rows.

**Actions**

| Operation | Visible / enabled | Result | Back / return |
| --- | --- | --- | --- |
| Confirm treatment | An offer is active and input has been released, including when displayed gold is short | Recheck the offer and current balance. Apply effect and payment together when admitted, or show insufficient gold. | Continue through the [result](#church-result-and-another-service). |
| Decline / mapped Cancel / complete right-click | The active offer owns input | Decline the current offer with no payment. | Acknowledge the declined result before the next offer or root. |

- **States.** Without an applicable member the caller goes straight to the result. Unsupported
  curse treatment can be explained on the result. Insufficient funds for Cure skip the rest of
  that treatment family. A stale offer produces a refusal without payment.
- **Status & evidence.** Implemented. **Confirmed** for bounded Raise/Cure quotes,
  decline, single payment and insufficient funds. See the equipment owner for the admitted
  curse case. [Church records](../evidence/field-program-verification-records.md#church-service-records) ·
  [Curse treatment observation](../domain/equipment-use-repair-design.md#black-ring-reproduction)

## Church promotion members

- **Callers / entry.** Choose the enabled Promote row. If the session finds no applicable member,
  it opens a result instead. Most promotion results and declined consent return to this selection.
- **Regions & fields.** A prompt asks whom to promote. The list shows each supplied member's
  displayed name and level, four rows per page, with the current focus marked. This is the
  Church selection list. The [shared Member sheet](battle-ui-composition.md#shared-member-page-2154)
  is specified separately.

**Actions**

| Operation | Visible / enabled | Result | Back / return |
| --- | --- | --- | --- |
| Up/Down or wheel | Member list owns input | Move focus, paging as focus crosses a group of four rows. | A freshly entered list starts at its first row. |
| Confirm / complete row click | Any listed member | Open consent for that member, or show a class or level refusal. | Continue from that refusal to the refreshed list. |
| Mapped Cancel / complete right-click | Member list owns input | Ask whether another Church service is wanted. | Yes restores the Church root and Promote focus. No or Cancel leaves. |

- **States.** The list can include members who will receive a refusal on selection. Its contents
  refresh after a promotion result.
- **Status & evidence.** Implemented for admitted content. **Confirmed** for the named promotion
  routes. [Promotion availability and reproduction](../application/church-promotion-design.md#playable-hero-and-reproduction) ·
  [Church checks](../verification/field-programs.md#church-service-observation)

## Church promotion decisions

- **Callers / entry.** Select an admitted member from [promotion members](#church-promotion-members).
  After consent the session supplies the regular class or special item route for that member.
- **Regions & fields.** Each prompt presents Yes and No. Consent names the member. The regular
  offer names the member and destination class. A supported special offer names the holder,
  item, member and destination class. An unsupported special offer can still identify the holder
  and item. The Sorcerer follow-up names the member and warns that current spells will be forgotten.

**Actions**

| Operation | Visible / enabled | Result | Back / return |
| --- | --- | --- | --- |
| Yes on consent | Consent for the selected member | Advance to a special or regular offer or an unavailable result. | No, mapped Cancel or complete right-click restores member selection. |
| Yes on special offer | The session supplies a held special item | Commit an admitted rite, ask separately about replacing the spellbook for Sorcerer, or show special promotion unavailable. | No, mapped Cancel or complete right-click proceeds to the regular offer when supplied, otherwise an unavailable result. |
| Yes on regular offer or spellbook replacement | That decision owns input | Revalidate and commit the admitted promotion, then show the result. | No, mapped Cancel or complete right-click restores member selection. |

- **States.** Each decision starts at the first row and requires fresh activation. The session
  owns class eligibility, effects, item custody and spellbook replacement.
  [Commit and refresh](../application/church-promotion-design.md#commit-and-refresh-boundary) ·
  [Sorcerer route](../application/church-promotion-design.md#sorcerer-promotion)
- **Status & evidence.** Implemented for admitted variants. **Confirmed** within the individual
  class witnesses linked by the [promotion owner](../application/church-promotion-design.md).
  Other member and content combinations follow their admission limits.

## Church result and another service

- **Callers / entry.** Choosing a service with no applicable member, answering a treatment, or
  selecting or answering a promotion can open a result. Back from promotion members also reaches
  the separate Another service prompt.
- **Regions & fields.** Result information and a Continue row replace the decision. The result
  can name the promoted member and class, explain a refusal or decline, or state the completed
  treatment and charge. Unavailable curse treatment can add an explanation. Another service
  has its own question with Yes and No.

**Actions**

| Operation | Visible / enabled | Result | Back / return |
| --- | --- | --- | --- |
| Continue / mapped Cancel / complete right-click on a treatment result | Treatment result is active | Acknowledge the outcome. Paid results stay paid. | Next pending treatment quote, or root with the service focus restored. |
| Continue / mapped Cancel / complete right-click on a promotion result | Promotion result is active | Acknowledge the outcome. | Refresh member selection, or ask about another service for the no-applicable-member result. |
| Yes on Another service | Another service prompt is active | Reopen the root. | Restore Promote focus. |
| No / mapped Cancel / complete right-click on Another service | Another service prompt is active | Close Church and complete its caller. | Return through the caller to field input. |

- **States.** A command rejection with the current wait still active can display an inline
  failure instead of a result transition. Changing focus clears that note.
- **Status & evidence.** Implemented. **Confirmed** for the named refusal, treatment result and
  caller-return observations. [Church records](../evidence/field-program-verification-records.md#church-service-records)

## Church Record and field return

- **Callers / entry.** Choose Record at the Church root. The service wait closes first and the
  caller continues. At ordinary field input the host requests settled field Save admission.
- **Regions & fields.** Church shows the Record explanation while its row has focus. Once the
  caller has finished, the shared [numbered save history](host-ui.md#numbered-save-history)
  owns slot details, confirmation and any admission or storage refusal.

**Actions**

| Operation | Visible / enabled | Result | Back / return |
| --- | --- | --- | --- |
| Confirm Record / complete row click | Record row at an active root after release | Finish the caller and request shared Save at the field boundary. | Back in shared Save returns to the field. Opening Church again requires a fresh priest interaction. |
| Slot choice, recovery or write | Shared host owns input and applies its [caller rules](host-ui.md#access-by-caller) | Use the shared host flow. | Save and return resumes field control. Save and Quit exits after successful publication. |

- **States.** Save admission can refuse at the field boundary. A live service wait is never a Save
  snapshot. [Settlement rules](../application/session-and-programs.md#ordinary-exploration-clock-and-save-boundary)
- **Status & evidence.** Implemented. **Confirmed** for the sampled Record → shared host → Back
  handoff. [Church records](../evidence/field-program-verification-records.md#church-service-records) ·
  [Shared save agreement](../evidence/presentation-agreement-records.md#church-and-shared-save-agreement-1519)

## Shop services

- **Callers / entry.** Talk to an admitted merchant and finish the greeting to reach the shop wait.
  Each shop uses its own stock and catalog. [Campaign shops](../content/profiles-and-trust.md#ordinary-campaign-shops)
- **Regions & fields.** The side list shows current gold and the localized Buy, Sell, Repair and
  Deals rows, with art where mounted. Subpages replace that list. The merchant and room remain
  visible under the service overlay.

**Actions**

| Operation | Visible / enabled | Result | Back / return |
| --- | --- | --- | --- |
| Buy | Active at the root | Open this shop's [regular stock](#shop-buy-and-deals-stock). | Stock Back restores Buy focus at the root. |
| Sell / Repair | Both rows are active at the root | Choose a [party member](#shop-recipient-or-owner) before selecting a held slot. | Owner Back returns to the service row. |
| Deals | Row is shown. Enabled when item custody is available. | Open [Deals stock](#shop-buy-and-deals-stock), including its empty state. Activating unavailable Deals shows an inline explanation. | Stock Back restores Deals focus at the root. |
| Mapped Cancel / complete right-click | Root owns input after release | Leave and continue the merchant's actual caller. | Finish the return dialogue if supplied, then resume walking. |

- **States.** Up/Down and pointer motion focus rows. Confirm or a complete click activates one
  choice after release. Left/Right scrolls the active Shop reading region and the visible pack.
  The wheel can scroll the pack under the pointer independently. The footer keeps the mapped
  instructions separate. [Large text mode](ui-design-language.md#large-text-mode) ·
  [Focus and return](ui-design-language.md#focus-action-and-return)
- **Status & evidence.** Implemented. **Confirmed** at the sampled merchant and authored
  boundaries. The central workspace is pending design in
  [#2551](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2551).
  [Shop checks](../verification/field-programs.md#shop-service-observation) ·
  [Shop records](../evidence/field-program-verification-records.md#shop-service-records)

## Shop Buy and Deals stock

- **Callers / entry.** Choose Buy or Deals at the [Shop root](#shop-services), or Back from a
  purchase recipient. The latter restores the corresponding stock and its prior focus.
- **Regions & fields.** Stock rows show localized item identity and list price, with the selected
  item description and art where supplied. The header shows current gold and identifies Deals
  when applicable. Deals lists catalogued items with positive counts outside this shop's
  regular list. [Stock and custody rules](../application/session-and-programs.md#rare-stock-and-deals-repurchase) ·
  [Item reader](ui-design-language.md#selected-item-descriptions)

**Actions**

| Operation | Visible / enabled | Result | Back / return |
| --- | --- | --- | --- |
| Confirm / click a stock row | Item is in the displayed stock. Funds and recipient capacity are checked later. | Open recipient selection for that item. | Back there returns to the same stock row. |
| Mapped Cancel / complete right-click | Stock owns input, including with zero rows | Close stock. | Return to the service row. |

- **States.** A zero-row stock list shows the localized empty-stock message and still accepts
  Back. Long names and prices use the scrollable reading area.
- **Status & evidence.** Implemented. **Confirmed** for ordinary Buy and the Hassan Deals
  repurchase and empty-list boundary. [Shop checks](../verification/field-programs.md#shop-service-observation) ·
  [Hassan record](../evidence/field-program-verification-records.md#hassan-deals-and-cold-continue-record)

## Shop recipient or owner

- **Callers / entry.** Select an item for Buy or Deals, choose Sell or Repair at the root, or
  return from a slot, canceled quote or Repair result.
- **Regions & fields.** The page asks for a recipient, seller or repair owner and shows current
  gold, member rows and any selected item context carried by the wait. The adjacent pack shows
  the focused member's name and four slots. Purchase selection also shows the selected product's
  price and description.

**Actions**

| Operation | Visible / enabled | Result | Back / return |
| --- | --- | --- | --- |
| Browse members | Member rows are supplied by the party query | Changing focus updates the pack. | Returning to Member restores its saved row, clamped to the available rows. |
| Choose Buy or Deals recipient | Member row is selectable, including with a full pack or short balance | Validate the member and loadout and open the quote. | Quote Back restores the recipient row. |
| Choose Sell or Repair owner | Member row is selectable | Validate the member and loadout and open the actual slots. | Slot Back restores the owner row. |
| Mapped Cancel / complete right-click | Member selection owns input | Close the selection. | Buy/Deals return to stock. Sell/Repair return to the root. |

- **States.** A rejected member or loadout keeps the active page and shows a failure. A pack is
  visible when the selection resolves to a member. Returning focus belongs to the Shop phase.
- **Status & evidence.** Implemented. **Confirmed** for bounded member selection and
  quote/slot return. [Shop checks](../verification/field-programs.md#shop-service-observation) ·
  [Shop records](../evidence/field-program-verification-records.md#shop-service-records)

## Shop Sell and Repair slots

- **Callers / entry.** Choose the owner from the Sell or Repair member page.
- **Regions & fields.** Each row refers to an actual numbered slot. Filled rows display the item
  or unknown-item label, equipped and broken indicators where applicable, and art where mounted.
  Empty rows keep their slot position. The owner's pack stays visible and the selected item
  description appears when available.

**Actions**

| Operation | Visible / enabled | Result | Back / return |
| --- | --- | --- | --- |
| Confirm / click a held slot | Occupied slots are selectable, including items subject to a service refusal | Check the actual slot and item. Open an eligible quote, or show a slot-specific refusal. | A quote's Back returns to the owner selection. A result follows its service return. |
| Confirm / click an empty slot | Visible and focusable, with no slot command | Show the unavailable reason in place. | Remain on the slot page. |
| Mapped Cancel / complete right-click | Slot selection owns input | Leave the slots. | Return to the owner row. Revisiting Slot restores the remembered slot index. |

- **States.** Sell can refuse unpriced/unsupported, unsellable, broken or equipped cursed items.
  Repair can refuse undamaged or unsupported items at slot selection. An admitted damaged,
  equipped cursed item can instead reach a quote and refuse at confirmation.
  [Repair rules and admitted items](../domain/equipment-use-repair-design.md#implemented-ring-loop-and-ordinary-reproduction)
- **Status & evidence.** Implemented. **Confirmed** for actual Sell slots, Repair refusal and
  admitted Repair services within their respective witnesses.
  [Shop records](../evidence/field-program-verification-records.md#shop-service-records) ·
  [Repair and Continue](../domain/equipment-use-repair-design.md#implemented-ring-loop-and-ordinary-reproduction)

## Shop quote and confirmation

- **Callers / entry.** Choose a Buy/Deals recipient or an eligible Sell/Repair slot.
- **Regions & fields.** The quote names the action, item, member and exact price. It shows
  current → prospective gold, using the sale ceiling when applicable. The pack remains visible.
  Known full-pack, funds or equipped-curse refusals show the reason and unchanged prospective gold.

**Actions**

| Operation | Visible / enabled | Result | Back / return |
| --- | --- | --- | --- |
| Confirm transaction | Active quote. The Confirm row remains available with the displayed full-pack, funds or equipped-curse warning. | Revalidate live offer, member and stock or held slot, plus applicable funds, capacity and terms. Commit the item, gold and custody changes together or show the actual refusal. | Continue through [the result](#shop-result-and-return). A rejected command can leave the quote open with an error. |
| Back / Cancel row, mapped Cancel or complete right-click | Quote owns input | Discard the quote with no charge or item change. | Return to the remembered recipient or owner row, including for Sell and Repair. |

- **States.** A full pack or short balance can reach a purchase quote. The prospective amount
  is a preview. The accepted transaction applies Buy/Deals delivery, Sell removal, or Repair
  damage removal according to the [shop and custody rules](../application/session-and-programs.md#finite-galam-shop-transactions)
  and the [Repair owner](../domain/equipment-use-repair-design.md#implemented-ring-loop-and-ordinary-reproduction).
- **Status & evidence.** Implemented. **Confirmed** for exact quotes, cancellations, payment
  and no-mutation refusals in the named cases. [Shop checks](../verification/field-programs.md#shop-service-observation) ·
  [Shop records](../evidence/field-program-verification-records.md#shop-service-records)

## Shop result and return

- **Callers / entry.** Submit a quote or select a held slot that the service refuses.
- **Regions & fields.** The result replaces the choice, shows current gold and a localized
  completion or refusal with a Continue row. The pack is hidden here.

**Actions**

| Operation | Visible / enabled | Result | Back / return |
| --- | --- | --- | --- |
| Continue / mapped Cancel / complete right-click | Result owns input after release | Acknowledge the displayed outcome. A completed purchase, sale or repair stays committed. | Repair returns to owner selection. Buy, Deals and Sell return to the root. |
| Leave | Root owns input after returning | Finish the waiting merchant program. | Resume walking when the caller completes. |

- **States.** Refused transactions retain the previous resources. The next phase reads the
  current party and shop state, including any admitted custody change.
- **Status & evidence.** Implemented. **Confirmed** for the named trade and refusal results
  and merchant return. **Unknown** coverage includes physical devices, human visual acceptance
  and unobserved campaign variants. [Shop records](../evidence/field-program-verification-records.md#shop-service-records)


## Current composition

[Adventure](#adventure-command-list) · [Field Member entry](#field-member-entry) ·
[Shared Member sheet](battle-ui-composition.md#shared-member-page-2154) · [Shop services](#shop-services)

## Reading, input and return

[Exploration controls](#exploration-controls) · [Preparation confirmation](#preparation-confirmation-and-result) ·
[Church](#church-services) · [Shop](#shop-services) · [Shared focus rules](ui-design-language.md#focus-action-and-return)

## Reproduce the bounded observations

[Field verification](../verification/field-programs.md#exploration-controls-and-adventure) ·
[Shop and Church checks](../verification/field-programs.md#church-and-shop-verification)

### Prepare command icons

[Current Prepare command check](../verification/field-programs.md#prepare-command-observation) ·
[Recorded results and versioned recipe](../evidence/field-program-verification-records.md#prepare-command-records).

### Field and shop

[Current Shop checks](../verification/field-programs.md#shop-service-observation) ·
[Versioned Galam observation](../evidence/field-program-verification-records.md#field-preparation-and-shop-record).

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
| `map26-type` | `--private-campaign-start` with the current [registered Tristan media selection](../content/asset-inventory.md#pre-voyage-package-locations) and a version 1 controlled field start at (4,36), Up. | Route past Church to the Caravan, reserve Join, Depot donor and Item family with real four-slot packs. |
| `caravan-type-followup` | Same private start at (11,36), Up. | First-open footer height equals the two shaped lines. Give slot, recipient and layered Back keep the pack, custody, flags and gold. Exit dialogue returns to walking and ordinary Quit. |

For the controlled field starts, use the existing campaign admission envelope. Set a descriptive
`controlledBoundary`. The `start` fields are `map: "map-26"`, `player: "entity-0"`,
`position: {x: 4, y: 36}` (or x = 11), `facing: 1`, `speed: 32`,
`flags: [0,1,2,7,32,33,34,212,522,776,777,778,779,780]`, and
`textSettings: {messageSpeed: 3, mouthControl: 0, viewSpeed: 0}`. These are controlled visits
rather than evidence of how a player arrived.

**Confirmed.** The samples measure mounted 36/29 labels, including shaped character bounds and
visible lines, separate choice scroll and footer regions, and input routed to actual row rectangles.
The initial Caravan root allocated a 1,377-unit hint
rectangle for 89 units of shaped text. The same observation also sent Back once beyond the root.
The footer correction and phase-by-phase follow-up measured an 89-unit hint rectangle and confirmed
ordinary exit.

**Unknown.** These headless Godot observations use actual control geometry and window dimensions.
Human readability, physical desktop DPI and device feel remain open. For the Church and Shop parts of this typography observation, see the
[service reading-size record](../evidence/field-program-verification-records.md#church-and-shop-reading-size-record-2457).

### Reproduce four-slot capacity and accounting

[Capacity and trade records and versioned fixture](../evidence/field-program-verification-records.md#four-slot-capacity-and-trade-record).

### Hassan Deals and cold Continue

[Deals stock and purchase](#shop-buy-and-deals-stock) ·
[Hassan observation and historical recipe](../evidence/field-program-verification-records.md#hassan-deals-and-cold-continue-record).

## Verification boundary and remaining gaps

[Galam controlled start and retained limits](../evidence/field-program-verification-records.md#shop-service-records) ·
[Field preparation and shop record](../evidence/field-program-verification-records.md#field-preparation-and-shop-record).

## Current verification entry points

[Exploration and preparation](../verification/field-programs.md#exploration-controls-and-adventure) ·
[Church and Shop](../verification/field-programs.md#church-and-shop-verification) ·
[Host Help](../verification/host.md#choose-verification-by-changed-host-behavior).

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
