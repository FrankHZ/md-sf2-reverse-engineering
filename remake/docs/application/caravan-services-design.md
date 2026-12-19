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
  The pack follows the focused member or slot owner on member-selection pages and is read-only.
  Depot index and inventory-slot pages replace the duplicate pack with an item showcase and
  description reader (`ItemDescriptions`); Depot Look keeps its own appraisal text.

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
  caller return. Caravan root stays right-corner docked while expanded formation, Depot and Item
  pages use the centered content workspace
  ([#2551](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2551)).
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

Caravan and [Adventure](#adventure-depot) use the same [ordered stacks](#shared-stacks-and-transfers).
Adventure offers Look, Deposit and Retrieve. Only Caravan offers Drop.

- **Callers / entry.** Depot on the service root opens Look, Deposit, Retrieve and Drop.
  Retrieve is the source Derive action.
- **Regions & fields.** The title shows occupied stack slots out of 64. The list pages below share
  the live order of storage and the focused member's pack. **?** indicates unavailable count.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Choose [Deposit](#depot-deposit-donor-and-slots) | The action is visible whenever Depot is open | Open donor selection even at 64/64. Check capacity after slot selection. | Cancel on the donor list returns to Depot. |
| Choose [Look, Retrieve or Drop](#depot-stored-list-look-and-drop) | The actions remain visible on empty storage | Open the numbered stored list or show the empty result. | Cancel on the stored list, or advance the empty result, to return to Depot. |
| Cancel or right-click Depot | Depot menu owns input | Leave Depot | Restore the originating Adventure or Caravan row. |

- **States.** The session's ordered `BattleItemCustody.Depot` owns stored items. Only identical
  unequipped words share a row. With unavailable custody Caravan allows Back but refuses transfers.
  Adventure disables its Depot row.
- **Status & evidence.** Implemented. **Confirmed** for ordered storage, empty/full branches
  and bounded ordinary transfers.
  [Depot rules and persistence](#depot-custody-and-save-compatibility) ·
  [Depot records](../evidence/field-program-verification-records.md#caravan-depot-records).

### Depot Deposit donor and slots

- **Callers / entry.** Choose Deposit at any occupancy.
- **Regions & fields.** The donor prompt lists joined members, including reserves, with the
  focused member's pack. Choosing a member with an initialized carried record and a non-empty pack
  opens an occupied-slot list. Each choice retains its actual slot number and shows the item,
  its icon where available, quantity and equipped or damaged state. See the [shared pack fields](../godot/field-and-shop.md#field-item-slots-recipients-and-exchange).

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Choose donor | The joined member has an initialized carried record | Open that member's occupied slots or the empty-pack result. | Donor Back returns to Depot. |
| Choose slot | An occupied slot is shown | Merge one copy or append a stack. Compact the donor's pack and refresh stats. A refusal keeps slot focus. | Slot Back returns to donor selection. Result Continue or Cancel restarts Deposit. |

- **States.** Deposit refuses a worn cursed item at submission. Unsellable items can be
  deposited. Storage clears only the equipped bit. Damage persists.
  An empty donor result restarts donor selection when acknowledged.
- **Status & evidence.** Implemented. **Confirmed** for bounded donor, reserve and capacity paths.
  [Depot checks](../verification/field-programs.md#connected-caravan-observation) ·
  [Depot records](../evidence/field-program-verification-records.md#caravan-depot-records).

### Depot stored list, Look and Drop

- **Callers / entry.** Choose Look, Retrieve or Drop with nonempty storage.
- **Regions & fields.** The stored list shows one-based position, localized name, quantity,
  damage and admitted icon. Look shows kind and estimated sale value (three quarters of price rounded down,
  or **?**), eligible joined members for recognized weapons and rings, and the admitted item
  note where available. Drop confirmation identifies one copy and its state.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Choose stored row for Look | A stored item and its terms resolve | Read the appraisal without transferring an item. | Continue or Cancel returns to the Look list. |
| Choose stored row for Retrieve | A stored item and its terms resolve | Open [recipient selection](#depot-retrieve-recipient-and-exchange). | Recipient Back returns to the Retrieve list. |
| Choose stored row for Drop | A stored item and its terms resolve | An unsellable item shows a refusal. Other items open confirmation. | Decline or Cancel returns to the Drop list without removal. |
| Confirm Drop | Index, word and quantity still match | Take one copy and remove a depleted row. A rare discard increments Deals up to 15. | Continue or Cancel repeats Drop, with an empty result if the last item was removed. |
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
| Choose return slot | The opened recipient pack is full | Take one copy and test the return against the remaining rows. Commit both changes together and refresh the recipient’s stats. | Cancel on the slots returns to recipients, retaining the stored selection. |
| Continue or Cancel after transfer | The receipt is visible | Repeat Retrieve with current storage. If it is empty, show the empty result. | Advance or cancel the empty result to return to Depot. |

- **States.** At capacity the last copy frees a row. Otherwise the returned item must stack.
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
stored index, word and quantity or the member slot and complete held word. A subsequent
caller failure retains any committed transfer. Custody carries Depot with OnceFlags and Deals
through [battle entry](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs),
[return](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleOutcome.cs) and Continue.
Equipment, unrelated actor resources and story/transport continuity stay under their existing
owners. A growth action publishes its main RNG draws with the same commit, and the save retains
that progress.

All [current writers](opening-session-lifecycle.md#reader-and-writer-cutover) include `depot`.
The [codec](../../src/Sf2.Remake.Content/Persistence/OpeningSaveJson.cs) distinguishes omission
from explicit null. The [restore check](../../src/Sf2.Remake.Application/Runtime/Persistence/DepotRestore.cs)
resolves the saved items against the admitted campaign after the compatibility check.

| Record | Restore boundary |
| --- | --- |
| v1 `new-game` | Requires names and depot. Omission reports `save-version`. [OpeningRestore](../../src/Sf2.Remake.Application/Runtime/Persistence/OpeningRestore.cs) requires empty stock before Map3 on-load. Regional v1 and v3 remain unsupported. |
| v6 settled field | [FieldSnapshotWire.Configure](../../src/Sf2.Remake.Content/Persistence/FieldSnapshotWire.cs) requires `party.depot` as individual IDs. |
| Battle v2/4/5/7 | Only these versions may omit `battle.custody.depot` for an empty store. Present lists contain individual IDs. |
| v8 settled field / v9 battle | Require ordered [stack rows](#save-compatibility-for-stacks) at the same respective paths. Battle owns custody until field return. |

Reject explicit null, more than 64 entries, invalid IDs and identities outside the admitted
campaign. Never repair the slot on read or turn unknown live custody into empty stock.
[OpeningSave.RequireCompatibility](../../src/Sf2.Remake.Application/Runtime/Persistence/OpeningSave.cs)
still applies to all three routes. Match profile and revisions, including the exact base and
ordered Mods for composed saves. An empty Mod list still has a base. [Legacy installations](campaign-ending-publication.md#rollback)
retain their own identity and [slot protections](battle-save-and-continue.md#future-shape-protection-and-binary-rollback).
Original SRAM has no import route.

<a id="proposed-adventure-depot"></a>

## Adventure Depot

[#2403](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2403) under
[#1369](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1369) is a remake enhancement.
**Standard** because field input, service returns and saved inventory must agree.
[Caravan transfers](#current-depot-implementation), battle continuity and [saves](#save-compatibility-for-stacks)
use one stock. [Adventure entry and return](../godot/field-and-shop.md#adventure-depot)
and its progression checks are implemented for [#3007](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3007).

**Decision.** Add Depot / 仓库 to Adventure at the first settled walking input in Bowie's
house, Map3 (56,3), after ordinary New Game on-load. Keep it after Caravan acquisition.
Offer Look, Deposit and Retrieve on the same `BattleItemCustody.Depot`. Keep irreversible Drop
and the rest of the Caravan root with the real service. A Depot-only NPC callback could reuse
the service return but would require an actor and a visit before the first transfer. Neither
[existing caller](#caravan-entry-and-exit) is present at startup. No new map content, flags,
vehicle access, formation, recruitment or battle access. Both entrances share the
[stack and damage rules](#shared-stacks-and-transfers).

**Confirmed in current code.** [PrivateBattleContentReader.Initialize](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleContentReader.cs)
builds the New Game party with Bowie active and known empty custody. [BattleItemCustody](../../src/Sf2.Remake.Domain/Battles/State/BattleItemCustody.cs)
already supplies the empty list. The [ordinary start](../evidence/voyage-mod-journey.md#registered-launches)
reaches that house. Compatible Continue uses the restored party as-is.

<a id="application-changes-after-acceptance"></a>

### Application entry and return

[GameSession.AdventureDepot](../../src/Sf2.Remake.Application/Runtime/GameSession.cs) and
`OpenAdventureDepot` use the same [entry query](../../src/Sf2.Remake.Application/Runtime/Exploration/CaravanDepotQuery.cs).
Submission rechecks [settled input](../../src/Sf2.Remake.Application/Runtime/SessionContract.cs),
walking mode, known custody, party flags, initialized joined packs and item terms. Movement,
story or service waits, pending warps and battle handoff or combat exclude entry. Neither
Save eligibility nor a vehicle program is required.

[CaravanDepotService](../../src/Sf2.Remake.Application/Runtime/Exploration/CaravanDepotService.cs)
starts at `DepotMenu`. The field cursor stays null and the caller stack stays empty. The
`FromAdventure` bit survives new wait tokens, repeat prompts and nested Back. The presenter
and command handler share the action list policy. Session, revision, token, phase and live
operands still govern each submission. Adventure never enters formation, Item or Drop.

At direct Depot Back a single commit clears the wait and restores `PlayerInput` without
ticks, parking, dialogue, music changes or a script resume. With a real `OpenCaravan`,
Depot Back restores the service root and only root Back
[resumes its caller](../../src/Sf2.Remake.Application/Runtime/Exploration/CaravanService.cs).

### Original Depot bug and remake correction

**Confirmed by static inspection.** The [USA source](#evidence-and-the-first-consumers)
stores only the low seven bits on Deposit and exchange. The [damage flag](../domain/equipment-use-repair-design.md#damage-destruction-and-custody)
is lost. A worn damaged Power Ring (`0x8093`) returns as intact item 19. [CaravanInventory.Deposit and Derive](../../src/Sf2.Remake.Domain/Battles/Rules/CaravanInventory.cs)
preserve that flag in the remake. The [Battle10 drop](new-granseal-east-shrine.md#observed-boundaries)
puts a breakable Ring in reach before Caravan acquisition. A natural pre-Taros damage sequence
remains **Unknown**.

**Product decision.** Treat free repair through storage as an original bug. Permit damaged
items at both entrances and preserve their full item state. Equipping belongs to the holder.
Storing worn gear removes it from the wearer. Retrieval never auto-equips. In remake words
a worn damaged Power Ring (403) stores and returns as 275, still damaged. Its next completed Use
destroys it unless [repaired](../domain/equipment-use-repair-design.md#implemented-ring-loop-and-ordinary-reproduction).

### Shared stacks and transfers

Keep one ordered Depot with **64 stack slots**. Member packs still hold four individual items.
Each stack records the complete unequipped item word and a positive integer quantity.
Merge only exact matches, currently ID plus damage. Two Herbs share one row. Intact and
damaged Power Rings occupy separate rows. Reject count overflow without changing stock.

- Both callers use the same joined, initialized holders, including reserves. Recheck the
  member, slot and expected word. Refuse worn cursed gear on either outgoing path. Allow
  unworn curses and unsellable items in storage. Clear only equipped (128), preserving
  [damage (256)](../../src/Sf2.Remake.Domain/Battles/Rules/BattleInventory.cs). Refresh the
  former wearer's stats on both Deposit and exchange.
- Move one copy per action. Increment a matching stack in place or append a new one.
  Remove depleted rows and preserve the order of survivors. Validate the stored index,
  expected word and count under the live revision and token. Retrieve to the first free
  pack slot. Caravan Drop keeps its confirmation, unsellable refusal and rare Deals rules
  for **one** discarded copy. Deals remains separate from storage.
- At 64/64, Deposit still opens. Check capacity at slot submission. Reject a new stack when all rows are occupied.
  With a full pack, stage withdrawal before testing the return. Taking the last copy frees
  a row. Taking one of several frees none, so only an existing stack can accept the return
  at capacity. Compact the pack and add the selected copy. Publish both stores together.
  Cancel, stale selection or refusal leaves both unchanged.

### Save compatibility for stacks

[Field snapshots](../../src/Sf2.Remake.Application/Runtime/Persistence/FieldPartySnapshot.cs) and
[battle continuity](../../src/Sf2.Remake.Domain/Battles/State/BattleContinuationData.cs) compare
the ordered pairs. Each row has a required `word` (unequipped, including any damage) and
`quantity` (1 through 2,147,483,647). An empty store is `[]`.

- Keep v1 New Game's required empty list. Apply [current admission](#depot-custody-and-save-compatibility)
  to old records **before** grouping. Convert each valid v6 field or v2/4/5/7 battle ID to
  one intact copy, grouping in first-seen order. For example, `[0,19,0]` becomes Herb ×2,
  Power Ring ×1. Lost damage cannot be inferred. Keep party resources, OnceFlags and Deals
  unchanged. Leave source slots untouched on read.
- Write [field v8 and battle v9](../../src/Sf2.Remake.Content/Persistence/SaveRecord.cs).
  The previous reader reports `save-version` before binding. Retain battle layout, counters and class terms as applicable.
  Require the stack list even when empty. Reject duplicate stack keys, invalid quantities,
  more than 64 rows, unknown bits, equipped or empty words, unsupported IDs and impossible
  damage. Keep composition, backup and overwrite protections. Never flatten to legacy IDs.

### Transfers and progression

Adventure refuses the Achilles Sword (61) on both Deposit and exchange return until Taros
falls (F518 set). [Rohde](ribble-sword-rohde.md) checks joined packs on first proposal.
After No, the player can say Yes without another check. Storing the Sword before or after
agreement would be risky because [F418 can force Battle18 on Map12 entry](../content/campaign-flags-parmecia.md#hassan-the-shrines-and-taros)
before another menu. [Normal attacks against Taros](../../src/Sf2.Remake.Domain/Gameplay/Sf2/TarosEffectiveness.cs)
need Bowie wielding it. Allow retrieval of existing stock. Give and Equip remain the player's
responsibility. In battle there is no withdrawal. [EGRESS or defeat](taros-caravan.md#observed-in-the-running-remake)
can restore field access. The risk is a forced detour. Sale, discard and existing saves
keep their current rules.

Allow the Wooden Panel (112). [FieldItemEvents](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldItemEvents.cs)
searches joined packs only. At [Ribble](ribble-sword-rohde.md#observed-in-the-remake) retrieve
it first, then Use a held slot at (15,19) or (16,19) facing Up. The event removes one joined
copy and sets F731. Depot copies never satisfy Use or pay for the event.

<a id="proposed-acceptance"></a>

### Acceptance cases

See [entry checks and limits](../verification/field-programs.md#adventure-depot)
for the bounded observations. These cases also describe the broader integration target.

- At first New Game control, deposit Bowie's Herb from [slot 2](../../../docs/design/synthesis/milestones/map3-battle01-readiness.md).
  Back out, Save, Quit and cold Continue. Expect `[199,127,127,127]` and Herb ×1.
  Retrieve once for `[199,0,127,127]` and empty stock. Preserve gold, flags, membership,
  Deals and OnceFlags. Keep F65 clear.
- Check the old duplicate example, legacy battle omission, required v1/v6 fields, null,
  mismatched composition and malformed stacks. A new primary with an old backup must
  remain protected in the previous reader.
- At 64/64, Herb ×2 accepts a third Herb but a new type fails. With a full pack, exchanging one
  of several Herbs for a new type must fail. Repeat with a singleton and succeed.
  A matching return can merge in either case. Cancel and stale operands preserve both
  stores. Caravan Drop reduces a stack by one.
- Test direct Deposit and exchange with a worn damaged Power Ring beside an intact copy.
  Start with two stored Herbs and an intact Ring. Expect ATT to fall by 5 below the cap
  and gold to stay unchanged. Cold field Continue must retain Herb ×2 and separate Ring
  words 19 and 275. [Service tests](../../tests/Sf2.Remake.Engine.Tests/CaravanDepotServiceTests.cs)
  check both outgoing paths clear retained `CurrentStats`. Test worn curse and Sword refusals on both paths,
  the Panel retry and the Sword after F518.
- From a save-eligible pre-Taros Continue, store a damaged Power Ring. Carry it through Battle18
  Save/Continue and controlled victory. [Exit to Map68](caravan-travel.md#from-the-shrine-road-to-the-far-bank),
  retrieve word 275 via the aligned vehicle and check Adventure for the same removal.
  At Map26 check NPC Back and a single exit. Reject entry during movement, dialogue, trade and combat.
  Reject Drop and formation commands even with a current Adventure Depot token.
  Check both languages and [focus recovery](../godot/field-and-shop.md#proposed-adventure-depot).
  The continuous Battle18 to Map68 case remains a separate integration check.

<a id="recommended-implementation-tickets"></a>

## Delivery scope

[#1870](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1870),
[#1871](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1871) and
[#1872](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1872) delivered the initial
formation, Depot and Item slices. Later admitted callers and item effects are named on their
pages above. Wider appraisal remains unsupported. Retrieve Mithril for the
[smith in Map29](dwarven-village-smithing.md#smith-service). Original behavior,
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
