# Overworld Angel Wing

[#2542](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2542) owns ordinary
field Item → Use and return. This is a Standard slice because item custody, field
transfer, presentation and field saves share the result. Stage A ends with the
original caller analysis and the managed refusal on selected gameplay. The proposed
payment and admission rules require main-gate acceptance before implementation.

## USA retail caller and payment

**Confirmed** from the registered [USA ROM](../../../manifests/roms/sf2-us.json) and
[SF2DISASM c834c652](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6).
Load the checkout's ignored configuration in the command process and run
`uv run --locked sf2 rom verify`. The registered 2,097,152-byte ROM passed SHA-256
and header/computed checksum `8921`. Inspect the named paths using `git show
c834c652b6862bc5679fd7f69a38a7093206efc6:<path>` in the registered upstream checkout.
The instruction offsets below were checked directly in that ROM.

- `disasm/code/gameflow/exploration/explorationvints.asm:ProcessPlayerAction` calls
  `FieldMenu` on A or on C when exploration has no intervening interaction. Caravan
  services have a separate caller. In `disasm/code/common/menus/main/mainactions.asm`,
  `FieldMenu:@StartItemUse` uses the members list's Item summary with the Give
  selection mode. In `disasm/code/common/menus/memberslistscreen.asm`,
  `LoadMemberSummaryIcons` returns the selected slot in `d1.w` and its full item
  word in `d2.w`. The caller stores `d0/d1/d2` in the member, slot and item locals
  at `$214BA`. Member cancel exits Item Use. Slot cancel returns to the member list.
- The special path compares the entire `d2.w` with `ITEM_ANGEL_WING=$0004` and
  requires `CURRENT_MAP` (`$FFF711`) in 66–78 inclusive. At `$214EC` it reloads the
  member and slot and calls `disasm/code/common/stats/itemstats.asm:RemoveItemBySlot`.
  That routine shifts later words left, fills the end with `$007F` and updates stats.
  It returns `d2.w=3` for an empty slot and `0` on removal. The caller ignores this
  result. It reports text 73 and branches to shared `@Egress` with no target selection.
  Outside the map range the action falls through to the regular item/map event path.
  Wing is absent from `disasm/data/stats/items/usableoutsidebattleitems.asm`. An
  unhandled map item event shows 73/422 and returns to the item submenu without payment.
- `FieldMenu` allocates 32 bytes with `link a6,#-32` at `$21282`. Magic stores
  `d1.w` to `spellEntry(a6)` at `$212FC`. The Wing path has no write to that
  slot and never reads the item definition's EGRESS entry. `@Egress` at
  `$21366` reads a byte from `-26(a6)` into `d1` (ROM `122E FFE6`, also used
  at `$213E8` by Detox). `disasm/code/common/stats/spellstats.asm:GetSpellDefinitionAddress`
  compares that full byte against the spell definitions, falling back to the
  first definition on a miss. `disasm/data/stats/spells/spelldefs.asm` and ROM
  table `$176A6..$1796D` give HEAL 1 entry `$00` cost 3 and EGRESS 1 entry
  `$0A` cost 8. On 68000 a Magic write of word `$000A` places byte `$00` at
  `a6-26`. Magic actions that return to `@StartMain` can leave their write
  in the same frame. The Wing path supplies no initial value for that byte.
- The shared branch loads the selected MP cost into `d1.b` and the Wing holder
  into `d0`. `disasm/code/common/stats/combatantstats_2.asm:DecreaseCurrentMp`
  uses `combatantstats_3.asm:DecreaseAndClampByte` to clamp between zero and max
  MP. The branch has no sufficient-MP gate. The selected item has already been
  removed. The debit operands depend on the stack byte, so the source provides
  no fixed Wing cost of 0, 3 or 8.
- After the flash, `disasm/code/common/maps/egressinit.asm:GetSavepointForMap` reads
  the live return map supplied from `EGRESS_MAP` (`$FFF719`). Church Record
  writes that map and sets F399 in `churchactions_1.asm:@DoSaveGame`. With F399
  clear the original uses Map3 (56,3) Down. With F399 set it uses the matching
  `savepointmapcoords.asm` row, or the live map at (1,1) Up on a miss. Roft
  (Map38) returns to (21,27) Right and Ketto (Map25) to (12,11) Up. F64 enables
  a destination-dependent raft berth reset with Map69 (42,15) as the table default.
  The caller queues warp type 1 with parameter 1 = 0 and the returned map, X, Y and
  facing. It clears `PLAYER_TYPE` (`$FFF710`) to Bowie. The map test has no
  F399/F64/F640 or travel-mode refusal. `explorationfunctions_2.asm:ProcessMapEventType1_Warp`
  hands the warp to the main loop. On reentry, `ExplorationLoop` calls
  `HealLivingAndImmortalAllies`. Town MP therefore cannot identify the earlier payment.

**Unknown** in original runtime are the stack byte and actual MP delta for ordinary
Wing use, natural mounted access, audiovisual timing and any specific travel sequence.
The Ketto visit's original field Wing result remains Unknown. If a measured cost is
required, use one owned ordinary-input start in registered BizHawk with a usable Wing.
Follow the actual menu and use an instruction callback at `$21366` to record
`a6-26`, holder and slot. Record the resolved cost and holder MP on either side of
the immediately following decrease, before flash and map entry. A before/after slot
read and the resulting warp close the sample. Use the existing execution-callback
pattern in `tools/bizhawk/after_turn_status_lifecycle_observer.lua`.
The [bounded bridge](../../../docs/operations/bizhawk-debug-bridge.md#wire-and-command-contract)
alone gives frame-end state and cannot supply instruction-time operands. A second
input history through Magic back to Item in the same frame is relevant if a
history-independent debit is at issue. Each sample would support its named history.

## Selected remake refusal

**Confirmed** on accepted commit `839388da7d99b6804da176d2f0a0bff718c88718`.
Resolve the four roles with `uv run --locked python -m sf2tool.remake_media_selection`
and the [tracked selection](../content/metadata/selection.json). They select Late Search
gameplay and its paired Chinese catalog with HD opening and Witch entry. Pass the
resolver's exploration, Battle01 placement/scene/terrain, static, enemy, gold and
battle-scene bindings to the production `OpeningNewGameReader` with controlled seeds
123 and 456. It returned `ExplorationReadAccepted`. The reader consumes gameplay
here. Catalog, opening and entry accompany the package. Their rendering is outside
this managed observation.

Use `GameSession.Start(definition, start, RuleCompositions.ForGame())` with the Map66
start from [`LateFieldSearchTests.ExistingOverworldSearchStillReturnsEmptyFeedbackAtOrdinaryInput`](../../tests/Sf2.Remake.Engine.Tests/LateFieldSearchTests.cs).
Start `entity-0` at (19,24), facing 3, speed 32, with the Map66 base palette in both
display slots, palette selector 3, `BaseRestored` display, text settings (2,0,0),
step counter 0 and recorded Map38. Use `AfterRoft` plus F486/F536 as in the test.
Keep the reader's carried party and seed a normal Wing in `ally-0`'s first empty
slot in both loadout views before start. Content and flags stay fixed throughout
the observation. The opening party and carried Wing are controlled inputs.

| Check | Result |
| --- | --- |
| Settled field | Map66 (19,24), Down, Walking. F399 set and F64/F640 clear. The selected Map38 church is (21,27) Right. |
| `QueryFieldActions(ally-0)` | No error. Zero-based slot 2, word 4, Angel Wing, `Use=null`. |
| Ordinary Use projection | `FieldActionView.Use` displays the slot as unavailable. The row can receive focus and show the unsupported-use message. It cannot reach confirmation or submit a normal Use. This combines the observed managed choice with the adapter code. |
| Direct `FieldUseItem(ally-0, 2, 4)` with current session and revision | `Unsupported`, `UnsupportedCapability`, `field-item-effect-unsupported`, field `item`, zero observations. |
| After refusal | Same snapshot and party, revision 1, pack `[199,0,4,127]`, MP 8 and gold 0. Still Map66 (19,24) with ordinary input and neither warp set. |

## Proposed implementation boundary

Charge exactly one selected Wing. Keep the holder's MP at the payment boundary
and apply existing field entry recovery after the flash. This deliberately avoids
the original's stack-dependent charge. The action needs neither a cast nor a
learned spell. Admit ordinary word 4 on the bound overworld maps with the existing
validated walking and saved-town context. The current route's F399, F64, F640
and travel-mode checks define this initial remake scope. The original fallback
destinations, raft reset, mounted disembarkation and flagged item words need separate
admission. This scope excludes parties carrying F64, including the two documented
[Ketto](ketto-town.md) parties.

- [`OpeningLoadoutBindings`](../../src/Sf2.Remake.Content/Persistence/OpeningLoadoutBindings.cs)
  verifies item 4 and supplies the indoor no-effect maps (1, 3, 15, 19, 20, 21,
  35, 57). [`PrivateFieldPreparation`](../../src/Sf2.Remake.Content/Scenarios/PrivateFieldPreparation.cs)
  binds those maps. Add overworld Use on the already admitted
  [`PrivateFieldEgress`](../../src/Sf2.Remake.Content/Scenarios/PrivateFieldEgress.cs)
  maps alongside the existing indoor behavior.
- [`FieldRecovery.Prepare`](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldRecovery.cs)
  currently rejects the Egress effect without a spell via `field-egress-target`.
  Adding the effect mapping alone reaches that rejection. Validate the exact
  slot and word and prepare a targetless payment with `BattleInventory.Remove`
  and `FieldInventory.WithLoadout`. Preserve the spell's clamped MP payment
  and the Caravan service's separate caller policy.
- [`FieldCommands`](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldCommands.cs)
  already hands prepared Egress resources to
  [`FieldEgress.Begin`](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldEgress.cs).
  Reuse its route lookup and destination prevalidation before publishing custody.
  A refused route, destination, slot, word, revision or target leaves the live
  snapshot intact. Commit payment once before existing sound, flash and warp.
  Duplicate input and presentation retries preserve that one payment.
- [`FieldActionView.Use`](../../game/src/Exploration/FieldActionView.cs) routes
  item effects other than NoEffect and MapEvent through target selection. Stage B
  needs authorization for targetless Egress dispatch in this method through its
  existing confirmation route. Reuse the localized Use label and item name
  construction from MapEvent. The targeted confirmation text mentions poison.
- [`FieldEgressTests`](../../tests/Sf2.Remake.Engine.Tests/FieldEgressTests.cs)
  covers spell payment before sound/flash, rejected destinations, landing and
  next movement. The [field EGRESS owner](pre-voyage-campaign.md#enclosed-battle02-return-and-field-egress)
  records the existing adapter observation. Battle Wing uses a separate
  [`Sf2ItemAction`](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2ItemAction.cs)
  with `ItemRetreatPayment`.
  [`BattleRetreatContinuation`](../../src/Sf2.Remake.Application/Runtime/Battles/BattleRetreatContinuation.cs)
  owns the combat payment receipt, presentation and outcome.
  [`AngelWingTests`](../../tests/Sf2.Remake.Engine.Tests/AngelWingTests.cs) covers it.

For Stage B, exercise the existing Use confirmation on the selected gameplay
from a lawful controlled walking start. Cancel once, then confirm. Observe the
selected word's removal and compaction and unchanged MP before recovery at the
presentation wait. Check a stale retry and a refused route with intact custody.
Check the recorded destination and immediate ordinary movement. For Roft expect
(21,27) Right and West to (20,27), as in the [existing Roft return](battle37-red-baron.md).
Verify field snapshot capture and restore retain the paid pack and recorded anchor
using disposable data. Use focused engine behavior tests, an adapter build and a
bounded ordinary native input check for the changed command routing. Stage A has
observed the refusal. Successful field Wing use remains pending.
