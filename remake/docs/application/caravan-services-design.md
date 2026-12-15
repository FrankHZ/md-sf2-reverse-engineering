<a id="caravan-formation-and-depot-services"></a>

# Caravan service pages

## Bounded agreement

[Issue 2556](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2556) uses High rigor across
UI owners because shared input, layout and evidence have coupled review boundaries. This slice specifies the admitted remake Caravan callers, pages, operations and returns.
[Issue 1868](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1868) tracks the earlier
service delivery and [campaign risk 4](remaining-campaign-risk-baseline.md#risks-in-blocking-order)
owns its campaign dependency. Use the [scene index](../godot/ui-scene-review.md#scenes-in-the-playable-demo)
for navigation and the [visual language](../godot/ui-design-language.md) for shared presentation rules.
[Driving, boarding and landing](caravan-travel.md) have their own contract.

<a id="player-behavior-and-state-transitions"></a>

## Caravan entry and exit

<a id="current-overworld-vehicle-entry"></a>

- **Callers / entry.** Talk to the Caravan NPC at the admitted Desktop Map22 entity 128 or Floor
  World Map26 entity 134 approach. The NPC callback has no raft or Caravan ownership flag gate.
  On a supported overworld map, use the contextual Caravan interaction at settled walking input
  when the visible, stationary physical slot 1 Caravan shares the player's destination.
  The loaded campaign must bind the vehicle service program. The aligned interaction is independent
  of Creed's recruitment flag.
- **Regions & fields.** The bound service opens source text 2 on entry and source text 10 on
  exit, localized by the campaign catalog. Both use the [shared reader](../godot/presentation.md#reading-and-pagination).
  The speaker portrait is Rohde 11 with F70 clear and Astral 31 with F70 set, independently
  of the interacted actor's sprite.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Confirm the NPC interaction, then advance the greeting | Talk is available at an admitted NPC | Run the bound callback and enter the service root | Root Back completes the same caller through the exit line. |
| Confirm the aligned vehicle interaction, then advance the greeting | The settled overworld interaction targets the Caravan | Fade music, release camera tracking and shrink/park the party at the vehicle before the greeting. Headquarters music plays during the service. | Root Back resumes the vehicle program after the exit line. |
| Advance the exit dialogue | Root Back has handed control to the reader | The NPC caller returns through its program. For the vehicle, the party grows out at the Caravan, following and camera tracking resume, and previous music returns. | Walking input and ordinary Save eligibility resume once the caller and its waits settle. |

- **States.** The active reader or service owns input until the caller settles. Service exit
  uses the existing map and preserves the party's committed state.
- **Status & evidence.** Implemented. **Confirmed** for the bound NPC callbacks and vehicle
  path, including ordinary bilingual return. The F70-set portrait is covered by engine behavior
  assertions. Native traversal with F70 set remains **Unknown**.
  [Entry records](../evidence/field-program-verification-records.md#caravan-formation-and-caller-records) ·
  [Creed vehicle route](creed-recruitment.md#persistence-and-continuation).

## Caravan service root

- **Callers / entry.** Both Caravan callers open the same root after the source greeting.
- **Regions & fields.** The focused command list has Join, Depot, Item and Purge in that order.
  The title shows active battle party count and capacity. The footer shows mapped list and
  selection inputs. Pack-bearing pages reuse the numbered
  [pack presentation](../godot/field-and-shop.md#field-item-slots-recipients-and-exchange).
  The pack follows the focused member or slot owner and is read-only. Caravan lists do not
  supply a per-slot description reader. Depot Look has its own appraisal.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Up / Down, Left / Right, pointer motion or wheel | Service owns input | Up/Down changes focus, Left/Right scrolls the list and visible pack, and the wheel scrolls the panel it is over. | Browsing leaves party state intact. |
| Confirm or click a command | Root has input after the release gate | Join and Purge open their member flow. Depot and Item open their action lists. | Back from either submenu root or the initial formation list restores root focus. |
| Cancel or right-click | Root owns input | Close the service wait and resume the [caller](#caravan-entry-and-exit) through source text 10. | The caller restores walking when it settles. |

- **States.** Join stays visible with no reserves. The same wrapped choice and pack surfaces
  use the shared [fixed body and hint roles](../godot/ui-design-language.md#fixed-reading-sizes).
  They remember focus by phase within the view and require input release at transitions.
  An unavailable row may be focusable and submit a refusal. Recoverable command failures show
  a reason on the same page. Menu, movement and ordinary field preparation stay unavailable
  while the service owns input.
- **Status & evidence.** Implemented. **Confirmed** for scoped root focus, input barriers and
  caller return. Central workspace layout remains pending design in
  [#2551](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2551).
  Physical device behavior remains **Unknown**.
  [Service checks](../verification/field-programs.md#caravan-service-observation) ·
  [Preview and reading records](../evidence/field-program-verification-records.md#caravan-preview-and-reading-records).

<a id="join-and-purge"></a>

## Current formation implementation

- **Callers / entry.** Choose Join for reserves or Purge for the active party from the root.
  Join with no reserves opens a result directly.
- **Regions & fields.** The roster is in member order, with localized name and current/max
  HP and MP. Focus shows the member's four-slot pack. Relief has its own prompt and lists
  active members. Dead Join names the selected reserve and offers Confirm and Back.
  Results distinguish joined, returned to reserve, no reserve and leader protection.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Choose a reserve in Join | A live reserve record supplies the member | A defeated reserve opens confirmation. A living reserve joins directly below capacity or opens Relief at or above capacity. | Cancel on the reserve list returns to the root. |
| Confirm defeated reserve | The selected reserve is still defeated and available | Deploy below capacity or choose Relief at or above capacity. | Decline or Cancel restarts reserve selection. |
| Choose Relief | The reserve remains eligible and at least 12 members are active | Exchange active flags. Bowie cannot leave. With 13 active, Jaro must stay active. | Cancel returns to reserve selection. |
| Choose active member in Purge | The member is active and available | Move the member to reserve immediately. Bowie gives the leader refusal. | Cancel on the active list returns to the root. |
| Continue or Cancel on result | A formation result is visible | Return to the active operation's initial selection. No reserve returns to the root. | Cancel uses the same return; a completed deployment change persists. |

- **States.** Joined membership, HP/MP, conditions, growth, gear and packs remain with each
  ally across deployment changes. The next battle derives formation from active flags and
  retained resources. There is no arbitrary reorder action. An unavailable carried record
  refuses the selection. Stale or rejected choices preserve both members.
- **After [Battle32](battle32-jaro-moun-approach.md) conversion.** At 13 active, choosing Jaro
  for Relief gives the existing member selection error and leaves the reserve selected.
  Choose another nonleader or cancel. To exchange Jaro, first use Purge on another nonleader
  to return to 12, then use Join. Purge can also move Jaro directly to reserve.
- **Status & evidence.** Implemented. **Confirmed** for bounded engine branches and ordinary
  NPC Join/Purge and Creed full-party Relief.
  [Formation and caller records](../evidence/field-program-verification-records.md#caravan-formation-and-caller-records) ·
  [Recruitment and next battle](creed-recruitment.md#persistence-and-continuation).

<a id="depot"></a>

## Current depot implementation

- **Callers / entry.** Depot on the service root opens Look, Deposit, Retrieve and Drop.
  Retrieve is the source Derive action.
- **Regions & fields.** The title shows stored count out of 64. The list pages below share
  the live order of storage and the focused member's pack. **?** indicates unavailable count.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Choose [Deposit](#depot-deposit-donor-and-slots) | The action is visible whenever Depot is open | Open donor selection if storage has room. At 64 items show the full result. | Cancel on the donor list returns to Depot. |
| Choose [Look, Retrieve or Drop](#depot-stored-list-look-and-drop) | The actions remain visible on empty storage | Open the numbered stored list or show the empty result. | Cancel on the stored list, or advance the full/empty result, to return to Depot. |
| Cancel or right-click Depot | Depot menu owns input | Leave Depot | Restore Caravan root focus. |

- **States.** The session's ordered `BattleItemCustody.Depot` owns stored items. Duplicates
  occupy different indices. With unavailable custody the menu still opens and operations
  refuse. The player can still return.
- **Status & evidence.** Implemented. **Confirmed** for ordered storage, empty/full branches
  and bounded ordinary transfers.
  [Depot rules and persistence](#depot-custody-and-save-compatibility) ·
  [Depot records](../evidence/field-program-verification-records.md#caravan-depot-records).

### Depot Deposit donor and slots

- **Callers / entry.** Choose Deposit with at least one free Depot position.
- **Regions & fields.** The donor prompt lists joined members, including reserves, with the
  focused member's pack. Choosing a member with an initialized carried record and a non-empty pack
  opens an occupied-slot list. Each choice retains its actual slot number and shows the item,
  its icon where available and its equipped marker. See the [shared pack fields](../godot/field-and-shop.md#field-item-slots-recipients-and-exchange).

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Choose donor | The joined member has an initialized carried record | Open that member's occupied slots or the empty-pack result. | Donor Back returns to Depot. |
| Choose slot | An occupied slot is shown | Deposit immediately. Append identity to Depot, compact the donor's pack and show the result. | Slot Back returns to donor selection. Result Continue or Cancel restarts Deposit. |

- **States.** Deposit refuses a worn cursed item at submission. Unsellable items can be
  deposited. The stored item has its bare identity, with equipped and broken bits cleared.
  An empty donor result restarts donor selection when acknowledged.
- **Status & evidence.** Implemented. **Confirmed** for bounded donor, reserve and capacity paths.
  [Depot checks](../verification/field-programs.md#connected-caravan-observation) ·
  [Depot records](../evidence/field-program-verification-records.md#caravan-depot-records).

### Depot stored list, Look and Drop

- **Callers / entry.** Choose Look, Retrieve or Drop with nonempty storage.
- **Regions & fields.** The stored list shows one-based position, localized item name and
  admitted icon. Look shows kind and estimated sale value (three quarters of price rounded down,
  or **?**), eligible joined members for recognized weapons and rings, and the admitted item
  note where available. Drop confirmation names the item.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Choose stored row for Look | A stored item and its terms resolve | Read the appraisal without transferring an item. | Continue or Cancel returns to the Look list. |
| Choose stored row for Retrieve | A stored item and its terms resolve | Open [recipient selection](#depot-retrieve-recipient-and-exchange). | Recipient Back returns to the Retrieve list. |
| Choose stored row for Drop | A stored item and its terms resolve | An unsellable item shows a refusal. Other items open confirmation. | Decline or Cancel returns to the Drop list without removal. |
| Confirm Drop | The pending index and identity still match | Remove and compact the stored list. A rare discard increments Deals up to 15. | Continue or Cancel repeats Drop, with an empty result if the last item was removed. |
| Cancel on a stored list | Stored list owns input | Return to Depot | Restore the Depot command row. |

- **States.** Unknown price and unavailable wider appraisal have explicit presentation.
  Chirrup Sandals have an admitted step-sound note. Appraisal is read-only. Wider appraisal
  remains unsupported.
- **Status & evidence.** Implemented for admitted appraisal and Drop. **Confirmed** for
  bounded weapon, Power Ring and Chirrup Sandals Look, and common/rare discard rules.
  [Depot records](../evidence/field-program-verification-records.md#caravan-depot-records) ·
  [Sandals appraisal](../content/special-equipment-reach.md#controlled-depot-ui).

### Depot Retrieve recipient and exchange

- **Callers / entry.** Select a row from the Retrieve list.
- **Regions & fields.** The prompt asks who should receive the stored item. The list shows
  joined members, including reserves, and the focused member's pack. A full recipient pack
  opens its numbered occupied slots with the prompt to choose an item to return to Depot.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Choose recipient | The joined member has an initialized carried record | With room, transfer the stored item immediately. With four held items, open exchange. | Cancel on recipients returns to the Retrieve list and keeps the stored item. |
| Choose return slot | The opened recipient pack is full | Exchange immediately if the outgoing slot is legal. Remove the stored index and append the returned bare identity at the Depot tail. | Cancel on the slots returns to recipients, retaining the stored selection. |
| Continue or Cancel after transfer | The receipt is visible | Repeat Retrieve with current storage. If it is empty, show the empty result. | Advance or cancel the empty result to return to Depot. |

- **States.** A full Depot can still exchange because the selected index leaves first.
  Equipped cursed return items refuse. Stale slot or index and rejected exchanges leave both
  stores untouched. A successful exchange compacts the recipient pack before adding the item.
- **Status & evidence.** Implemented. **Confirmed** for scoped Retrieve, full-pack exchange
  and cancellation. The full-Depot exchange case has controlled engine evidence.
  [Depot records](../evidence/field-program-verification-records.md#caravan-depot-records).

<a id="item-and-cancellation"></a>

## Current Item implementation

- **Callers / entry.** Item on the service root opens Use, Give, Equip and Drop.
  This caller uses the carried inventory while the Caravan wait owns input.
- **Regions & fields.** The submenu shows the four action rows. Every action opens a
  member-pack prompt with joined members, including reserves. Focus shows the
  [four numbered slots and item state](../godot/field-and-shop.md#field-item-slots-recipients-and-exchange).
  Selecting an initialized member opens the action's slot choices or an empty-pack result.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Choose [Use or Give](#caravan-use-and-give-targets), or [Equip or Drop](#caravan-equip-drop-and-results) | Item submenu owns input | Choose the member whose pack supplies the action. | Cancel from member choice returns to Item. |
| Choose member | A joined record admits carried-item operations | Show that member's occupied slots, or equipment choices for Equip. | Slot Back returns to the member-pack picker for the same action. |
| Cancel Item | Item submenu owns input | Return to Caravan root | Restore root focus on Item. |

- **States.** Empty packs show a readable result. Continue or Cancel restarts the action at
  member selection. Available-looking occupied rows still undergo action-specific checks.
  The member picker and packs use the ordinary presentation. Caravan's distinct commit and
  return rules are below.
- **Status & evidence.** Implemented for admitted carried operations. **Confirmed** for
  bounded NPC and overworld Item calls.
  [Item records](../evidence/field-program-verification-records.md#caravan-item-records).

### Caravan Use and Give targets

- **Callers / entry.** Select an occupied slot through Use or Give. The caller validates
  a Use effect or the outgoing Give word before opening targets.
- **Regions & fields.** Use asks who receives the effect. Give asks who receives the item.
  Joined targets include reserves. Focus shows the target's pack. When a different Give
  recipient has four items, the exchange page shows the recipient's occupied return slots
  and the [shared Give exchange prompt](../godot/field-and-shop.md#field-item-slots-recipients-and-exchange).

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Choose Use target | The selected slot and target admit the effect | Apply and pay for the effect on target selection, then show recovery or growth feedback. | Target Back restarts at the member-pack picker without consumption. |
| Choose Give target | The selected slot can leave its donor and the recipient is valid | Transfer immediately if the recipient has room. Self-Give removes and appends the item even with a full pack. A different full recipient opens exchange. | Target Back restarts at the member-pack picker. |
| Choose Give return slot | A different recipient has a full pack and both outgoing words are legal | Swap immediately, compact both packs and append the moved words with equipped state cleared. | Back returns to the recipient picker, with no transfer. |
| Continue or Cancel on result | Result owns input | Return to the same action's member-pack picker. | Committed changes persist. |

- **States.** Antidote clears poison. Fairy Powder clears poison and paralysis. Both consume
  the holder's selected slot even when the target has no corresponding status and show distinct
  no-effect feedback. The seven admitted [permanent growth effects](../domain/permanent-growth-items-design.md#remake-decision-and-implementation-boundary)
  use the shared growth, payment and RNG rules, including Apple's EXP reset. Nonusable items
  such as Medical Herbs, Angel Wings and map-event items refuse before targets. A missing effect binding,
  invalid pack, invalid target or changed selection rejects without consumption. Give retains
  the broken marker on moved words and refuses equipped cursed outgoing items on either side.
- **Status & evidence.** Implemented. **Confirmed** for scoped Give and growth/recovery paths.
  [Item records](../evidence/field-program-verification-records.md#caravan-item-records) ·
  [Ordinary Fairy Powder](pacalon-first-visit.md#fairy-powder-use) ·
  [Growth observations](../domain/permanent-growth-items-design.md#ordinary-input-observations).

### Caravan Equip, Drop and results

- **Callers / entry.** After Equip or Drop, choose the member whose pack is being changed.
- **Regions & fields.** Equip shows the admitted class-eligible choices and their shared
  equipment row presentation, including the separate weapon and ring choices where offered.
  Drop shows occupied slots and then a confirmation naming the item. The result area shows
  the operation's localized receipt.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Confirm equipment change | The query offers the exact current choice | Apply directly and show the equipment result. Equipped-curse and stale checks still apply at submission. | Back or an equipment-unavailable Back row returns to member selection. |
| Choose Drop slot | An occupied row may be selected | A valid droppable item opens confirmation. Unsellable or worn cursed items refuse before confirmation. | Slot Back returns to member selection. |
| Confirm Drop | Slot and expected word still admit the action | Compact the pack and route a rare discard to Deals with saturation at 15. | Decline or Cancel returns to member selection with the item intact. |
| Continue or Cancel on result | The result is visible | Repeat the same Item action from member selection. | The visible receipt does not reopen the completed choice. |

- **States.** A missing or empty equipment query shows an unavailable reason. Eligible static
  rings can be equipped independently of weapons. Known worn effects retain their existing
  restrictions, and unsupported loadouts refuse as defined by the equipment query.
  [Ring rules](../domain/ring-equipment-design.md#remake-loadout-actions-and-stats) ·
  [Ring use, durability and repair](../domain/equipment-use-repair-design.md).
- **Status & evidence.** Implemented for admitted equipment and discard rules. **Confirmed**
  for bounded re-equip, Drop and cancellation. Wider item functionality stays with
  [#1369](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1369).
  [Item records](../evidence/field-program-verification-records.md#caravan-item-records).

<a id="existing-owners-and-minimum-changes"></a>

## State and persistence ownership

Application's `CaravanWait` owns phase and selection. `CaravanService`, `CaravanDepotService` and
`CaravanItemService` resolve phase/token and live operands. The Godot presenter owns transient
focus, gestures and feedback. Content binds the lowered `j_CaravanMenu` callback and source text
through `PrivateServicePrograms`. `ProgramRunner` resumes the original caller once when the root
closes. The transport program supplies only the overworld caller and its choreography.

`MapPartyMembership` owns flag-authoritative joined and active membership. Formation publishes
flags, `PartyLists` and `ActiveAllies` together. Changing deployment retains initialized ally
resources and leaves following and story flags under their own owners. The next battle uses live
deployment and resources. The service keeps field commands gated and uses `FieldInventory` and
`FieldRecovery` with Caravan caller rules for admitted Item mutations.

### Depot custody and save compatibility

`CaravanInventory` prepares both stores before Application publishes a transfer. Selection uses the
index or slot and expected identity or word, so duplicate items remain distinct. A subsequent
caller failure retains any committed transfer. Custody carries Depot with OnceFlags and Deals
through field and battle state, return and Continue. Equipment, unrelated actor resources
and story/transport continuity stay under their existing owners. A growth action publishes its
main RNG draws with the same commit, and the save retains that progress.

New field-v1 and battle-v2 saves write `depot`. Missing depot in compatible older remake payloads
decodes as empty. Admission rejects explicit null, invalid/out-of-range or unadmitted identities
and more than 64 entries without rewriting the source slot. Order and duplicates survive. Live
unavailable custody continues to refuse storage operations. Original SRAM has no import route.

<a id="recommended-implementation-tickets"></a>

## Delivery scope

[#1870](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1870),
[#1871](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1871) and
[#1872](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1872) delivered the initial
formation, Depot and Item slices. Later admitted callers and item effects are named on their
pages above. Wider appraisal and Mithril smithing remain unsupported. Original behavior,
equipment lifecycles and later recruitment variants retain their respective source and
capability owners. [Current campaign feature trace](../capability-status.md#campaign-feature-trace)

## Evidence and the first consumers

**Confirmed, static.** The original boundary uses [SF2DISASM master c834c652](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm)
and the registered USA retail ROM identity
`9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`.
The [common-menu research](../../../docs/research/presentation/common-menus.md) and
[original Caravan service contract](../../../docs/design/contracts/party/service-interactions.md#caravan-source-boundary)
own the source action loops.

| Source in the pinned `disasm/` tree | Boundary |
| --- | --- |
| `data/maps/entries/map22/mapsetups/s2_entityevents.asm:Map22_EntityEvent2` and `data/maps/entries/map26/mapsetups/s2_entityevents.asm:Map26_EntityEvent5` | Entity 128 and 134 call `j_CaravanMenu` with no vehicle flag check in the callback. |
| `code/gameflow/exploration/explorationvints.asm:loc_25B40..return_25BF2` | Aligned field-action vehicle caller and return. |
| `code/common/menus/caravan/caravanactions_1.asm:CaravanMenu` (`0x21FD2..0x228A2`) and `caravanactions_2.asm` (`0x228A8..0x229CA`) | Four root actions and separate Depot and Item loops. |
| `code/common/stats/battleparty.asm:JoinForce, JoinBattleParty, LeaveBattleParty, UpdateForce` | JoinForce sets joined, rebuilds lists in member order, then sets active below 12 without a second rebuild. LeaveBattleParty clears active and writes combatant X=-1, retaining membership and items. [Creed recruitment source](../../../docs/research/chapters/southern-travel-creed/creed-return-fairy-and-recruitment-choices.md) |
| `code/common/stats/caravaninventory.asm:AddItemToCaravan, RemoveItemFromCaravan` (`0x9A3C..0x9A9A`) and `sf2enums.asm` | Capacity 64, index mask `0x7F`, append, no-op on full add, ordered removal by index and four-slot member packs. This service boundary supplies capacity and mask beyond the six facts in the [Caravan/Deals schema contract](../../../docs/design/contracts/party/caravan-and-deals-state.md). |

The controlled original common-menu H3 evidence covers entry, cancellation and saved-frame
return. Natural original menu transactions, presentation timing, and hardware save/reload
remain **Unknown**.

## Acceptance and reproduction boundary

Use the [verification owner](../verification/field-programs.md#caravan-service-observation)
for current fixture, command and observation selection. [Historical records](../evidence/field-program-verification-records.md#caravan-formation-and-caller-records)
retain the original recipes, versions, outcomes and failures. [Creed engine/save audit](../evidence/creed-stage1-engine-save-audit.md)
covers the downstream service and battle continuity boundary.
