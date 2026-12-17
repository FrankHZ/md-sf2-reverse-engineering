# Dwarven Village and Mithril orders

A party with the Dry Stone should be able to open the crossing, explore the village, pay for a
weapon, leave and collect it on return. [This branch](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3042)
uses **High rigor** because the paid result, pack and RNG must agree across field and
battle saves, and a different campaign must never claim them. The [selected campaign](campaign-ending-publication.md#resolved-content)
opens Map29 and accepts orders. [Publication and recovery](../evidence/dwarven-village-publication.md)
cover both launch choices alongside [save protection](../evidence/dwarven-village-voyage.md)
and [bilingual interaction](../evidence/dwarven-village-smith.md#native-service-and-cold-continue).
The [access-only control](../evidence/dwarven-village-access.md) remains a separate producer
output with an unavailable smith. Main-gate owns independent acceptance and release.

## Where play stops

**Confirmed in managed play at [e04ec80e](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/e04ec80e1f950d03ae4b35a56624a64d5b31ca20).**
The [then registered roles](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/e04ec80e1f950d03ae4b35a56624a64d5b31ca20/remake/docs/content/metadata/selection.json) gave `campaign-ending-tunnel-original-v1`,
zero Mods and a separate zh-CN catalog with no diagnostics (world 105,533,749 bytes,
catalog 362,446). Both [controlled starts](#repeat-the-entry-check) reached walking input
at revision 1 on Map77 (43,42) Left. F156 and F80 were set, F437 and F900 clear.
[Map30](dwarven-mine-cannon.md#acceptance-and-resources) is the earlier mine where Search
at (8,10) grants item 115 and writes F156. It has no passage to Map29.

| Where the Stone was | `QueryFieldActions` and `FieldUseItem(ally-22, 0, 115)` | Next `Move(West)` |
| --- | --- | --- |
| Joined reserve 22, slot 0 | Only this slot offered `Use = MapEvent`. The command committed `field-item-event` then stopped at `map-77-dry-stone` instruction 0, revision 2, `UnsupportedCapability / program-opcode`. | Rejected with `session-stopped`. No input handoff. |
| Depot ×1, empty pack | No joined member offered 115. Submitting the same command directly gave `IllegalCommand / field-item-slot` with the identical snapshot. | `movement-blocked`, revision 2, still `PlayerInput`. |

Both kept the Stone in place, 60 gold, all flags, layout, position and facing. The first
driver expected input after Use and aborted. The follow-up submitted West directly at
the stop. An initial F156-only control also rejected the slot. The Depot case accounts for
the picked-up Stone.

The [earlier frontier](battle36-prism-galam.md#western-road-and-opening) explains the result. The
[producer](../../../src/sf2tool/remake_battle36_content.py) emitted a real Use selector
pointing to an unsupported callback. [Field preparation](../../src/Sf2.Remake.Content/Scenarios/PrivateFieldPreparation.cs)
supplies the effect that [the menu](../../game/src/Exploration/FieldActionView.cs) checks to enable Use.
[FieldCommands](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldCommands.cs)
publishes the caller before the program fails. Independently, working words at x40–43,
y42 were `1085 002E C086 0076` (hex). The occupied tile is in bounds and clear.
`C086` blocks West. The F900 copy source (1,1) holds `0004`. A separate
`1000` marker at (40,42) targets the unavailable `map-77-warp-0` with no destination.

**Confirmed in that tunnel build.** Map29 lacks a field and visual entry.
Its local scripts and smith service are unbound. Sprites 192/208/226 and audio
commands 37/93/109 exist. The three rewards, items 115 and 123, and all 26
smith outputs have carry definitions and paired original icons. The outputs and Demon Rod
pass `PrivateFieldPreparation.Weapons`. Mithril has no field Use. Reuse
[existing equipment](../domain/equipment-use-repair-design.md) and Original fallback.
English IDs 73, 421–422, 427, 4175, 2125–2131, 166–167, 173–176 and 194–212
were present. Only 427 had a `world.text` translation. Of the 31 items only
6, 53, 65, 66, 68, 80, 97, 115 and 123 had `name.item` rows. Extend the selected catalog
for consumed dialogue and missing names. Use the existing service localization for prompts.
**Unknown** here are natural approach, traversal after opening, native playback and cold restore.

## Next candidate for the crossing and village

**Confirmed USA static** in the [item caller and scene](../../../docs/research/chapters/moun-nazca-grans/roft-to-galam-and-battle36-admission.md#dry-stone-caller-scene-and-changed-layout-lifetime)
and [Map29 tables and callers](../../../docs/research/chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md).
The following checks describe the earlier access-only candidate.

1. Build only the Map77 changes and Map29 on the selected base. Follow the
   [tunnel producer](../../../src/sf2tool/remake_magic_tunnel_content.py) with the checked
   canonical import and prepared maps. Replace just the verified Dry Stone stub and first
   warp (`open_warps`, one match). Preserve Map77's other routes, zone, Search and Battle37.
   [Item lowering](../../../src/sf2tool/remake_exploration_items.py) needs the exact
   `Map77_ItemEvent0` shape because it names the item and shows 421 **before** testing F900.
   Keep the (43,42) Left selector independent of flags. Validate member, slot and word.
   Reject stale selections. Use `name-dialogue-item` for 115 and retain the item on every
   path. Verify wrong tile and facing with the shared `field-no-effect` feedback
   (the original shows 73 then 422).
2. First use sets F900 before `cs_50ABE`. Reuse [scene lowering](../../../src/sf2tool/remake_exploration_programs.py)
   for rumble, quake 1, wait 60, boost, white flash 20, one block to (42,42), another
   flash 20, wait 60, quake 0 and wait 60. Each flash uses three pulses. Verify saving stays
   busy until control returns. Check `0004` and the same pack. Repeat shows
   421 then 422 without replay or repair. [FieldLayout.Load](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldLayout.cs)
   reapplies the copy on base load, including scroll into 77. CURRENT keeps the live layout.
   Check a settled reload on the opened bank before entering the village.
3. From the opening walk West three times to Map29 (15,20) Up. Bind [both areas](../../../src/sf2tool/remake_exploration_maps.py)
   (x0–31 and 32–63, y0–21), setup, Search, church savepoint, palette and terrain. Extend
   [mount_field_maps](../../../src/sf2tool/remake_battle34_content.py) for music `[37,37]`.
   Check the two source tile phases separately from static terrain. Include reachable
   programs and sources. Keep just smith 128 explicitly unavailable with dismissible
   [Talk feedback](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationDispatcher.cs)
   until service acceptance. No reachable native call may stop play.
4. Compare all 18 [warps](../../../docs/research/chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md#all-eighteen-warps-and-f80-lifetime).
   Walk one of eight CURRENT pairs both ways, e.g. (8,10) ↔ (40,10). `Preserve` keeps actors,
   temporary flags, F80 and working blocks across the area change. Both wildcard exits
   on marked tiles at y0 and y21 request Map77 (41,42) Down. Check the open crossing, a usable step and
   reentry. Keep [Battle37 interception](battle37-red-baron.md#from-the-prism-flowers-field-to-the-red-baron)
   with F437 armed, including the held-F537 repeat. [MapTransfer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs)
   checks battle first. Both walking warp modes heal eligible allies and subtract 20,000
   from the step counter once, floored at zero.
   Fresh exploration rebuilds population, clears F256–383 and sets F80. Scroll skips those writes.
5. Exercise logical residents through normal reach, including counters and walkers 132/133.
   Bind 131–134 to 2125–2131 and [existing services](../../../src/sf2tool/remake_exploration_services.py)
   for 129 Church and 130 shop 28 ([Roft stock](battle35-roft-return.md#roft-on-foot)).
   Successful Record sets F399 and registers 29 for [refuge](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldEgress.cs)
   at [(55,10) Up](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/global/savepointmapcoords.asm#L26).
   Check failed Record leaves the old refuge intact. Exercise the next eligible return.
6. [Search](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldSearch.cs)
   uses the faced marker. Verify (54,9) → 427/4175, chests (7,2) White Ring F193
   and (18,18) Healing Water F194, loose (44,19) Demon Rod F195. If the leader is full, try
   another joined pack. With all packs full, leave the reward retryable. Check receipts,
   opened chests and no duplicate grants on revisit and settled Continue. Use short local
   starts and check the next input. Keep the candidate unselected.

## Smith service

**Implemented in Domain.** [MithrilOrders](../../src/Sf2.Remake.Domain/Battles/State/MithrilOrders.cs)
copies exactly four words. Each must be zero or a bare result from the
[pinned USA table](../../../docs/research/chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md#complete-class-mapping-and-sequential-rng).
[MithrilSmith.Pay](../../src/Sf2.Remake.Domain/Battles/Rules/MithrilSmith.cs) checks the supplied
four-word pack, selected slot and expected word, class, funds and order space before drawing.
It returns the updated orders, written index, compacted pack, gold and main seed together.
The thinking seed stays with the caller. `Collect` checks the slot and expected nonzero weapon,
then returns the orders, pack and actual insertion index together. A full pack raises
`give-full`. A rejected transaction leaves the inputs available for retry.
[Focused cases](../../tests/Sf2.Remake.Engine.Tests/MithrilSmithTests.cs) exercise these rules.
The [save checks](../verification/battle-save.md#paid-mithril-orders) use their controlled results.

**Managed service.** [SmithService](../../src/Sf2.Remake.Application/Runtime/Exploration/SmithService.cs)
owns the visit. It checks the live offer, joined actors, custody, packs and current class.
The same weapon or material can recur in the same slot. Keep the original session, revision
and wait with each choice. Payment updates the party, RNG and flag together. Optional equipment
starts in a separate revision after delivery.

Use the [service order](../../../docs/design/contracts/party/service-interactions.md#blacksmith-source-boundary),
[weapon catalog](../../../docs/design/contracts/party/item-definition-data.md#mithril-catalog) and
[actual menu loops](../../../docs/research/chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md#smith-entry-party-list-and-order-classification).
The [producer](../../../src/sf2tool/remake_dwarven_village_content.py) lowers resident 128's
`j_BlacksmithMenu` tail to `smith` then `end` with `--smithing`.
[Content](../../src/Sf2.Remake.Content/Scenarios/SmithInstructionReader.cs) validates the ordered
table, classes and price against Domain. The existing service wrapper handles speech 194
and 198, closes the windows and resumes the entity caller, restoring its facing.

**Host input.** [SmithServiceView](../../game/src/Exploration/SmithServiceView.cs) projects
[SmithWait](../../src/Sf2.Remake.Application/Runtime/Exploration/SmithWait.cs) from
`Current.Story.Wait`. [GameText.Smith](../../game/src/Localization/GameText.cs) resolves each
message with its captured name bindings and the field catalog. Continue or Back advances
an intermediate page locally. Only the last page submits the original session, revision,
wait and applicable offer. The parent suspends walking and acceleration. Saving stays busy
through delivery and equipment.

The [service panels](../../game/src/Exploration/FieldServiceMenu.cs) show the balance and
focused pack from `QueryPartyDetails()`. Keep the holder's pack visible at payment and show
the actual insertion slot after delivery. Only a mature offer names a weapon. An empty
holder list gives one Back row. Up/Down and hover focus a row. Left/Right scroll and the
wheel reads the pointed pane. Use the same mapped Confirm, Cancel and completed left/right
clicks as the shop. [MenuInteraction](../../game/src/Input/MenuInteraction.cs) matches a
press and release on the same clipped row and wait. Native focus alone cannot enforce
that match or keep held input from advancing a replacement page. Require neutral input
on handoff and discard presses on suspension or reflow.

| Phase | Command |
| --- | --- |
| Holder, Customer, Recipient | `SelectSmithMember` from `Members` in ally order. Include reserves and fallen members. Only holders need a nonempty pack. |
| Material | `SelectSmithMaterial` with index and complete word from `MaterialPack`. Skip empty slots. |
| Confirm, Another, Full, Carry, Equip | `AnswerSmith` with the matching offer and Yes or No. |
| Any selection or question above | `BackSmith` follows the cancellation paths below. |
| Other phases | `ContinueSmith` after the message or result. MoreWork leads directly to materials. Only Another asks Yes or No after a payment. |

**Orders.** `MithrilOrders` lives in [BattleItemCustody](../../src/Sf2.Remake.Domain/Battles/State/BattleItemCustody.cs).
Each slot holds zero or one bare output ID. Preserve holes and duplicates. Store no person,
timer or extra ready bit. Snapshot occupied slots at Talk. F80 set offers each such slot
once in ascending order. Clear means pending, with no delivery. Waiting, stairs and another
Talk cannot mature an order. With four slots still occupied, exit. Otherwise offer placement.
A paid order clears F80 for **all** survivors. Start with ready slots 0 and 2, decline 0,
take 2 and order into 1. Both 0 and 1 wait on reopening.
Leaving and reentering explicitly makes both ready. Collection alone leaves F80 unchanged.

**Placement.** Choose a holder with items. Slot Back returns to holders. List Back exits.
Require bare Mithril (exact word 123). Wrong material retries. Customer Back returns to materials.
Require current promoted class ≥12 in the 15-class eligibility list. Bad class or No/Back
at the 5,000 G confirmation retries the customer. Insufficient gold ends placement.
Recheck the offer, funds, exact slot, class and space before paying. In one revision
debit 5,000 (test 4,999 and 5,000), remove and compact that slot, refresh the holder,
pick into the first zero and clear F80. Offer another until four or No/Back.
Reject stale input. Refusal and cancellation preserve earlier transactions and spend
no gold, material or picker draws.

Use [BattleRandom.NextMain](../../src/Sf2.Remake.Domain/Battles/Rules/BattleRandom.cs)
on the live party at payment. Scan groups 0–7 directly. BRN/RDBN first draw range 2
(0 → row 2, 1 → row 0). Try bounds 16, 8, 4, 1 in sequence until zero, keeping repeated
items and consuming even range 1. Update only the high word of the main seed.
Leave the thinking seed alone. At picker entry, high word `0x0000` gives HERO Levanter
in one draw and BRN Rune Axe in two. From `0x1000` BRN takes five draws to Critical Sword
(high word `0x1E0B`). Menus and speech may advance shared RNG independently.

**Collection.** Recipient Back keeps that order and advances. Full means reselect on Yes,
advance on No/Back. For an incompatible class ask whether to carry anyway. Declining
returns to recipient selection. With room, [add](../../src/Sf2.Remake.Domain/Battles/Rules/BattleInventory.cs)
unequipped and clear that exact order together. Offer [Equip](../../src/Sf2.Remake.Domain/Battles/Rules/BattleEquipment.cs)
only for a compatible recipient. Recheck the received slot. Yes unequips the old weapon,
equips the new one and refreshes stats and curse. No/Back or a cursed old weapon leaves
the new one carried and any old equipment in place. Refresh curse on blocked unequip.
No refund, reroll or second delivery. A full pack never triggers a smith exchange.
Exit to ordinary Give or Depot to make room. Recheck both selected words for a swap,
preserve damage and block cursed removal under [existing rules](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldInventory.cs).

**Deliberate safeguards.** The [source](../../../docs/research/chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md#fulfillment-inventory-and-optional-equipment)
can copy past an empty force, charge despite stale material or full orders, and clear after
failed Add. Reject empty membership, unknown custody, stale selections and invalid orders
before mutation. Failed Add keeps the order. Use the actual inserted slot in a sparse pack
instead of `count - 1`. A later equipment or presentation failure preserves committed delivery.

## Saves and release

- Order slots survive Deals, Depot and drop updates, battle entry,
  [return](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleOutcome.cs), paid retreat
  and defeat. Both [field party](../../src/Sf2.Remake.Application/Runtime/Persistence/FieldPartySnapshot.cs)
  and [battle custody](../../src/Sf2.Remake.Domain/Battles/State/BattleContinuationData.cs)
  include every slot in capture, equality and rebuild. F80 and F900 stay in story flags.
  Only settled field, Church Record and regular battle Movement can save orders.
  Keep capture blocked during service, transition or optional equip. [Restore](../../src/Sf2.Remake.Application/Runtime/Persistence/SettledFieldSnapshot.cs)
  reconstructs the visit directly. No fresh entry, payment, draw or delivery on load.
  Original [SRAM coverage](../../../docs/research/chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md#existing-observations-and-serialization-boundary)
  establishes stored bytes only.
- [Field v16 and battle v17](../../src/Sf2.Remake.Content/Persistence/SaveRecord.cs) require
  `data.party.mithrilOrders` and `data.battle.custody.mithrilOrders` respectively. Each array
  holds exactly four words including at least one admitted weapon. Zero means an empty slot.
  The [reader](../../src/Sf2.Remake.Content/Persistence/OpeningSaveJson.cs) rejects missing,
  duplicate, misplaced or extra fields and invalid words. [Earlier formats](../capability-status.md#save-compatibility)
  omit orders and restore empty without rewriting the slot. Collecting the last item returns
  the next write to the ordinary format. New Game cannot carry orders.
- Both versions [require explicit targeting](../../src/Sf2.Remake.Content/Persistence/EnemyTargetingWire.cs),
  including legacy Normal (0) and Focused (1). Field stores the next choice. Battle stores
  both active and next. A legacy active choice can lead to any of 0–5. An active 2–5
  requires a next choice of 2–5. Only a next choice of 2–5 requires `superBase` on
  slot 143. [Managed checks](../verification/battle-save.md#paid-mithril-orders) cover
  slot protection on rollback.
- The [village default](campaign-ending-publication.md#marked-village-build) and
  `continuous-voyage@2` share the village base. [One ID names one immutable base](../content/modding-design.md#resolve-a-selection-or-explain-why-it-failed).
  The optional script differs from @1 only in the required base and version header.
  It retains the captain and Map73 replacements, voyage program, chart, terrain
  donors and `cs-50426:165` continuation.
  The [offline split](../../../src/sf2tool/remake_voyage_content.py) starts from the older
  continuous package. Avoid replaying it over later work. Update only the affected
  [base and Mod checks](../../src/Sf2.Remake.Content/Scenarios/PrivateVoyageMod.cs),
  [role selection](../../../src/sf2tool/remake_media_selection.py),
  [launch](../../game/src/Entry/CampaignLaunch.cs) and [packaging](../../../src/sf2tool/remake_windows_package.py)
  bindings together with reviewed pins, gameplay, catalog and media projection. Keep entry,
  opening and the default empty selection. Reject a mixed install before play.
- [Managed preselection checks](../evidence/dwarven-village-voyage.md#orders-on-disk)
  passed on `campaign-ending-village-original-v1` with the default empty list and
  explicit `continuous-voyage@2`. Both kept paid orders through Depot, Deals, field
  saves and Battle37. Talking again after the last delivery granted nothing.
  Preserve these [slot guarantees](../evidence/dwarven-village-voyage.md#rollback-and-slot-protection)
  for every new release.
  Verify old empty records with matching content and reject a crossed base, ordered
  Mod list, release or digest with `save-composition-mismatch`. A foreign primary blocks load, replacement
  and recovery. A matching primary can load over a foreign backup, which blocks
  rotation and recovery. Preserve [slot protection](../verification/battle-save.md#campaign-composition).
  Roll back the whole build, roles, Mod, pins and matching separate profile. Retain the
  [unmarked predecessor](campaign-ending-publication.md#rollback) separately. No automatic
  migration. Require short controlled bilingual input and handoff checks. Verify both
  crossings from the docks, then use independent village starts under each choice.

## Repeat the entry check

<details>
<summary>Temporary managed caller and commands for the pinned revision</summary>

For the original stop use [e04ec80e](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/e04ec80e1f950d03ae4b35a56624a64d5b31ca20)
and its [marked tunnel inputs](campaign-ending-publication.md#marked-tunnel-build).
For current checks reuse the starting state with the [village reader and pins](../evidence/dwarven-village-publication.md#independent-readback).

Use [controlled setup](../development-and-verification.md#locked-net-workflow) from the checkout
root with a fresh operator run. Use the locked worktree Python as `$python` and the
[2 GiB job.py](campaign-ending-publication.md#reproducing-the-readback) in a fresh absolute
`$task` one level below ignored `local/`. Keep outputs there. SDK 10.0.405 and runtime
10.0.16 were used. Resolve the four roles with
[debug_environment](../../../src/sf2tool/remake_media_selection.py). Check opening and both
entry files exist. Only gameplay and display are consumed. From the registered media root
read `reviews/campaign-ending-tunnel-original-v1/pins.json` as in
[DevelopmentInputs](../../game/src/Entry/CampaignLaunch.cs).

Use a temporary `Stone.csproj` targeting net10.0 with implicit usings, nullable enabled,
output type Exe, assembly name `Sf2.Remake.Engine.Tests` for internal access, and only a
project reference to [Content](../../src/Sf2.Remake.Content/Sf2.Remake.Content.csproj).
Exclude `artifacts/**/*.cs`. Use Content's lock plus the project entry `sf2.remake.content`
depending on Application and Domain at `[1.0.0, )`.

For `Program.cs` follow [Read](../../tests/Sf2.Remake.Engine.Tests/VoyageModJourneyTests.cs)
with registered gameplay as root, the **same** absolute world for both selection paths,
the reviewed base and Mod pins, resolved `mods/continuous-voyage-1` root and `[]`.
Require `CheckBase()` success. Keep seeds 123/456, six opening inputs and main scenes.
Bind the separate catalog as in [ReadWorld](../../tests/Sf2.Remake.Engine.Tests/Battle42OutcomeTests.cs).
Compare `Maps`, `Visuals`, `Programs`, `Texts`, catalog IDs and `FieldPreparation`.
Use `held = true` then `false` with `a` the admitted read. It supplies a local
[post-Battle37 state](../../tests/Sf2.Remake.Engine.Tests/Battle38EntryTests.cs) without
playing earlier battles. Retain normal init and all other New Game actors and spells.

~~~csharp
var map = a.Definition.Exploration!.Maps[new("map-77")];
var party = a.Start.Party.WithActiveAllies([new("ally-0"), new("ally-7")]);
int[] flags = [0,7,22,24,32,39,65,67,70,76,80,156,399,440,442,443,484,485,486,487,
    508,532,533,534,535,536,537,611,830,833,836,910,999];
var actors = party.Actors.Select(b => b.Actor.Value == "ally-22"
    ? FieldInventory.WithLoadout(b, new([(ushort)(held ? 115 : 127),127,127,127], b.SourceLoadout!.Spells))
    : b);
var custody = held ? party.ItemCustody : party.ItemCustody!.WithDepot(new([new(115,1)]));
var start = new ExplorationStartInput(map.Map, new("entity-0"), new(43,42), 2, 32, flags,
    party.WithResources(actors, 60, custody), textSettings: new(2,0,0), stepCounter: 0,
    display: new(3,map.BasePalette!,map.BasePalette!,FullFadeVisibility.BaseRestored),
    egressMap: new("map-38"));
var s = ((SessionStarted)GameSession.Start(a.Definition, start)).Session;
~~~

Settle to `CanWaitAtInput` as in [Complete](../../tests/Sf2.Remake.Engine.Tests/MitulaReturnTests.cs).
Query items for allies 0, 7, 22 and 24. Use [Send](../../tests/Sf2.Remake.Engine.Tests/EngineTestContent.cs)
at the current revision for the two commands in the table. Attempt West even if Use fails.
Compare failure, cursor, observations, flags, pack, Depot and layout without resetting the session.

~~~powershell
$env:PYTHONPATH = (Resolve-Path -LiteralPath src).Path
$project = "$task/Stone.csproj"
$out = "$task/artifacts"
Push-Location -LiteralPath remake
try {
    & $python "$task/job.py" restore $project --locked-mode --disable-parallel --artifacts-path $out -m:1
    if ($LASTEXITCODE) { throw 'restore' }
    & $python "$task/job.py" build $project --no-restore -c Release --artifacts-path $out --disable-build-servers -m:1 -p:UseSharedCompilation=false
    if ($LASTEXITCODE) { throw 'build' }
    & $python "$task/job.py" "$out/bin/Stone/release/Sf2.Remake.Engine.Tests.dll"
    if ($LASTEXITCODE) { throw 'entry' }
} finally { Pop-Location }
~~~

</details>
