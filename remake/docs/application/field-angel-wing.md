# Overworld Angel Wing

[#2542](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2542) owns ordinary
field Item → Use and return. This is a Standard slice because item custody, field
transfer, presentation and field saves share the result. Stage A established the
original caller and the managed refusal on selected gameplay. Stage B connects the
initial walking return. Stage C covers vehicle and refuge contexts in the [verification evidence](../evidence/field-angel-wing.md).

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

## Return-context decision

The field command selects a refuge before paying. On the pinned source,
`GetSavepointForMap` returns the opening-room pose before checking F64 when
F399 is clear. With F399 set, it uses the live recorded map and the table's
pose, or (1,1) Up on that map for a miss. F64 then selects a destination-based
raft berth. The main loop at `$75C4` calls `SwitchMap` after the lookup and keeps the pose. F640 changes a Map3
request to Map4 (`mapinit_0.asm` and `flagswitchedmaps.asm`). It leaves other requests
alone. The same table changes Map71 to Map78 with F530 and Map58 to Map59 with
F999. The source clears `PLAYER_TYPE` for the field return.

Apply these rules to the bound field command. Keep the existing saved-town
lookup for an admitted anchor. Check the effective map and require its selected
setup and return pose to load before payment. A missing register with F399
set is insufficient to choose a destination. Keep the register and story
flags, with ordinary destination programs retaining their existing authority.
The field-return program releases the vehicle after the flash and before the
rebuild, as a distinct operation of this caller. The rebuild installs the
destination's ordinary player and followers. With F399/F64 set, it uses the
existing shared raft reset table. Without F399, it preserves the previous
berth. Ordinary raft warps keep their riding rebuild.

## Remake behavior

**Confirmed** for ordinary word 4 on bound overworld maps 66–78. While Walking,
on the raft or driving the Caravan, use Item → Use, choose the carrier and
slot, then confirm. Cancel keeps the pack and MP. Confirm removes exactly one
Wing and compacts the pack. Holder MP stays at its prior value during payment,
including at zero MP. The source's stack-dependent original MP cost remains
**Unknown**.

The shared field EGRESS route validates the effective destination and its
selected setup before publishing payment. A refused destination, target, slot,
word or revision preserves custody. After one payment, command 77 and the
white flash run. The return releases the vehicle, rebuilds the destination
player and followers, and resumes walking through ordinary entry. When F399
and F64 are set the landing uses the town's raft reset row. The existing
field record keeps the paid pack, live return register, and updated berth.

The verified selected package admits Bowie's room before F399 and a table
miss at Map20 (1,1) Up. It rejects the tested Map57 table miss and the tested
F640 substitution of the Map3 church to Map4 (32,13), since those poses cannot
be admitted. An F640-held return to Ketto still uses Ketto's recorded anchor.
[Selected-package results](../evidence/field-angel-wing.md#vehicle-and-refuge-contexts)

[`PrivateFieldPreparation`](../../src/Sf2.Remake.Content/Scenarios/PrivateFieldPreparation.cs)
binds the item to the admitted Egress maps.
[`FieldRecovery.Prepare`](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldRecovery.cs)
validates the selected word and uses the existing inventory removal. The
prepared party goes through
[`FieldCommands`](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldCommands.cs)
and [`FieldEgress.Begin`](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldEgress.cs).
Field EGRESS uses the same return context with its clamped spell MP debit.
Indoor Wing retains NoEffect across its existing maps (1, 3, 15, 19, 20, 21, 35,
57). Battle Wing continues through its separate combat payment and return.
[Field spell](../../tests/Sf2.Remake.Engine.Tests/FieldEgressTests.cs) ·
[Battle Wing](../../tests/Sf2.Remake.Engine.Tests/AngelWingTests.cs)

Flagged Wing item words, original natural execution and exact original
audiovisual timing remain outside this evidence. The documented [Ketto town
visit](ketto-town.md) still has its own observation boundary.
