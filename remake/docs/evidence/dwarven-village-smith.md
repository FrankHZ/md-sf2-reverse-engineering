# Dwarven Village smith service

[Issue #3051](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3051) covers the
[managed service and host commands](../application/dwarven-village-smithing.md#smith-service).
**Confirmed** on an unselected candidate based on
[a1eaf552](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/a1eaf552963dc9a5db3b3b6131b0054353941e39).
The [access-only control](dwarven-village-access.md) remains reproducible without the
`--smithing` option. Its resident 128 still returns dismissible unavailable feedback.

## Candidate comparison

The [service compiler](../../../src/sf2tool/remake_exploration_services.py) reads the
[USA menu and picker](../../../docs/research/chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md#complete-class-mapping-and-sequential-rng)
at SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`. The
[reader](../../src/Sf2.Remake.Content/Scenarios/SmithInstructionReader.cs) checks material
123, cost 5,000, the 15 eligible classes, nine class groups and each of the eight ordered
rows of four draws against [Domain](../../src/Sf2.Remake.Domain/Battles/Rules/MithrilSmith.cs).
Repeated choices remain separate. Only admitted weapons can be outputs.

| Member | Access only | With smith | Change in bytes |
| --- | ---: | ---: | ---: |
| World | 105,609,077 | 105,610,413 | +1,336 |
| zh-CN catalog | 363,441 | 366,800 | +3,359 |
| Complete directory | 660,634,040 | 660,638,735 | +4,695 |

Both producer receipts matched totals. Compared relative names and bytes of all 258 other
members directly. All 260 files have independent identities. Reversing only the following
changes reproduced the access-only world byte for byte.

- Restore the unavailable marker on Map29 entity 128 and the native stub at
  `map29-entityevent0` in place of the running-entities service and end.
- Remove the four additional provenance entries for `blacksmithactions.asm`,
  `pickmithrilweapon.asm`, `blacksmitheligibleclasses.asm` and `mithrilweapons.asm`.
- Restore the one numeric operand in world text 202. The
  [producer](../../../src/sf2tool/remake_dwarven_village_content.py) checks the source row
  and binds the fixed price in both languages because the ordinary dialogue reader does
  not support arbitrary numeric substitutions. Member and item names remain live bindings.

Catalog comparison found only world rows 166–167, 173–176, 194–212 and item names
30–31, 40–43, 52, 54, 69, 81–83, 95–96, 98–100 and 107–109 added. The admitted catalog
had no diagnostics. Checked Mithril and all 26 weapon names, both languages on the
service path, and 5000 in each confirmation.

## Controlled managed play

[The village test](../../tests/Sf2.Remake.Engine.Tests/MithrilVillageTests.cs) uses the
production opening reader, seeds 123/456, a separate `mithril-3051-review-v1` identity
with no Mods and legacy Normal targeting. It supplies joined 0/7/22/24, active 0/7,
5,000 gold, F80/F900 set and F437 clear. Initial slots 0 and 2 hold item 69.
Only the starting state is injected. Movement, service choices, saving and restore use
normal session boundaries.

1. From Map29 (37,5) step East and Talk. Decline 0. Ally 7 accepts 2 unequipped.
   The fallen reserve 22 supplies slot 1 from `[0,123,8,127]`. Choose 24 (GLDT).
   Payment leaves zero gold, `[0,8,127,127]`, the old order in 0, a new one in 1
   and clear F80. The picker receives the live main seed and leaves thinking unchanged.
   The paid result and subsequent pending message omit the weapon. No further order.
2. Capture is busy during service, including optional equip. At settled input, encode
   slot 1 with sequence 1 and Unix epoch. Read v16, restore into a fresh session and
   require identical recaptured bytes. A new Talk offers no delivery. Walk West twice,
   North and West to the CURRENT stair landing (3,3). F80 is still clear.
3. Three North steps reach Map77 with F80 set. West returns to Map29 (15,20).
   Walk back via the stairs and Talk. The old slot 0 selection cannot be replayed
   despite identical terms. Ally 22 takes 0 unequipped. Ally 24 receives the paid
   item from 1 and equips it. Empty custody saves as v8 and round-trips identically.
   A further Talk starts fresh. Each exit closes both windows, restores facing and
   releases the event caller. West reaches (37,5).

The first post-delivery capture in a single-order run gave `field-visit-action-pending`.
The existing [settled restore helper](../../tests/Sf2.Remake.Engine.Tests/MitulaReturnTests.cs)
finishes pending actor work before capture. The single-order retry and the mixed-order
journey both passed.

[Small service scenarios](../../tests/Sf2.Remake.Engine.Tests/SmithServiceTests.cs) cover
unknown custody, empty membership, stale input, identical material after compaction,
wrong words, class gates, refusal and retry, 4,999 gold, full orders, recipient
reselection, sparse packs, attack and curse refresh, damage preservation and a caller
failure after delivery. Neither cancellation nor that failure restores a spent order.

## Reproduce

Follow the [access build](dwarven-village-access.md#reproduction-and-save-boundary)
using the [smith revision](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/e755c551c1e768f00bddae57f1ef6d7c1a5e412d),
[marked tunnel roles and pins](../application/campaign-ending-publication.md#marked-tunnel-build), clean upstream, canonical
import, retail preparation and localization sources. Use an independent fresh output
and append `--smithing` to the producer argument list. Keep the sibling `producer.json`.
Use the locked SDK 10.0.405 and runtime 10.0.16 in the same serial 2 GiB Job setup.

Set `SF2_PRIVATE_MITHRIL_WORLD` to the absolute new candidate directory. Run the Release
engine test project with `--filter "FullyQualifiedName~Tests.SmithServiceTests|FullyQualifiedName~MithrilVillageTests"`.
In a separate process set `SF2_PRIVATE_DWARVEN_VILLAGE_WORLD` to the access-only candidate
and run `--filter FullyQualifiedName~DwarvenVillageAccessTests.AllFourConversationsAndTheUnavailableSmithReturnControl`.
Require no skips. Load one world per process.

These managed checks use in-memory record bytes. The native check below covers disk
persistence, presentation and input.

## Native service and cold Continue

**Confirmed** for [#3053](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3053)
on the same 260-file smith candidate, with the adapter changes against
[e755c551](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/e755c551c1e768f00bddae57f1ef6d7c1a5e412d).
The [view](../../game/src/Exploration/SmithServiceView.cs) owns message pages and focus.
The [session](../../src/Sf2.Remake.Application/Runtime/Exploration/SmithService.cs) owns each
transaction. That check kept the registered tunnel selection in place.

### One paid order across two processes

1. **English.** From Map29 (37,5) step East and Talk. After 194 and 195, hover between
   holders and click fallen reserve 22. The pack showed four numbered slots. The material
   rows offered 1, 3 and 4. Stay (Save) and horizontal scrolling left revision 3094
   unchanged with `field-snapshot-busy`. Slot 1 gave 200. Retry with slot 3, word 123.
   Customer 0 gave 211. Cancel the quote for 22 and reselect 24. Text 202 bound the
   customer and 5,000 gold. A direction key during a pointer press cancelled that click.
2. Press remapped J and pad South together, hold and send an echo. Revision 3104 → 3105
   charged once. Gold fell from 5,000 to zero, pack 22 changed from `[0,127,123,8]` to
   `[0,127,8,127]`, orders became `[40,0,0,0]` and F80 cleared. The first page stayed
   at 204 until release and fresh input. Reading 205 kept revision 3105. Neither page
   disclosed the weapon. Right-click Back at Another. Acknowledge 197 and 198.
3. With both windows closed and the caller released, use Space, slot 1, **Save and Quit**.
   The process exited 0. Disk v16 held the same resources, F900 set, F80 clear and
   composition `smith-3053-native-v1` with no Mods. Copy the numbered slot unchanged into
   a fresh isolated profile. In a new **Simplified Chinese** process skip the opening
   with Equipment, advance the title and Witch dialogue, choose Continue and slot 1.
   Map29 (38,5), gold, orders, packs and F80 agreed. Talk showed 206 without a weapon.
   Continue past MoreWork, back out of holders and finish the closing line.
4. Walk West twice, North and West. The CURRENT stairs landed at (3,3) with F80 clear.
   Three North steps reached Map77 (41,42) with F80 set. West reentered Map29 at (15,20).
   Follow the [village test route](../../tests/Sf2.Remake.Engine.Tests/MithrilVillageTests.cs)
   to the workshop, checking position after each step. A West step at (38,11) timed out
   without displacement. A later West succeeded in the same session. North at (37,11)
   and two East attempts at (36,15) left the position unchanged. At (36,16) the two
   East steps reached the stairs. Cause of the first obstruction is **Unknown**.
5. Talk showed 207 with the translated name for item 40, then 166 with all four members.
   Click 24. Revision 5843 cleared slot 0 and inserted 40 into the hole at pack index 1.
   Text 173 showed slot 2 and the item. A double-click event left the equip question
   intact. Pad Confirm equipped it in revision 5844, pack `[0,168,8,127]`. Close and
   Talk again. Text 195 returned without another delivery. Both windows closed, the caller
   cleared, smith facing returned to 0 and West reached (37,5) with the same pack.

### Short starts and limits

| Change from the order start | Observed through mapped input |
| --- | --- |
| All four packs empty, zh-CN | One localized Back row, no pack panel. Press across focus loss and regain, then across a window resize. Both releases left Holder at revision 1328. Down and Confirm returned through 198. |
| Join 0–29, 4,999 gold, pack 22 starts with word 379, zh-CN | 24 holders, 30 customers. Broken Mithril gave 200. Word 123 reached customers. Member 29 gave 212. Member 24 reached 202 then 203. No debit or order. |
| Mature `[69,0,69,0]`, full pack 0, English | Full → Yes reselected with 166 alone. Decline Carry for 7 and retry. Acceptance delivered 69 unequipped. Cancel the second recipient and leave by Menu Back. Only order 2 remained. |
| Pending `[69,69,0,69]`, English | Back from Customer returned to Holder. Repeating the held two-device confirmation filled only slot 2 with 41. Pages 204 and 205 shared revision 1114. Limit 210 closed placement. |

The long roster first restored focus below the visible area after 200 and 212. Deferring
the smith's reveal until container layout restored holder row 19 and customer row 30
entirely inside the scroll clip. The short starts above cover that correction and the
price on Yes. The two-process journey preceded those presentation adjustments. The
expanded party is a UI-only start. It lacked retained enemy data for saving and logged
name fallback for unrelated items 70 and 93. The four-member journey had no such diagnostics.

### Repeat the native check

Use [controlled setup](../development-and-verification.md#locked-net-workflow)
and an isolated [native revision](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/c987abbdfcf4d596a87ce6888b9c7380491a6a21)
copy. Verify the marked tunnel roles, base digest and pins,
then use the [candidate](#candidate-comparison) for gameplay, six opening inputs, scenes
and world display. Keep registered entry and opening. In the copy only, bind a separate
test base ID and the candidate world digest to the empty selection. Use
[OpeningNewGameReader](../../src/Sf2.Remake.Content/Scenarios/OpeningNewGameReader.cs)
with seeds 123/456. Before session creation apply the village test's flags, map, active
party, targeting and display with empty orders, 5,000 gold, empty packs for 0/7, HP zero
for 22, pack 22 `[0,127,123,8]` and pack 24 `[0,127,8,127]`. Keep the ordinary entry
and [restore reader](../../src/Sf2.Remake.Content/Persistence/OpeningRestoreReader.cs)
for Continue. Do not edit a running session or its records.

Build Debug with locked SDK 10.0.405 and runtime 10.0.16 in a serial 2 GiB Job. Import
and run Godot 4.7.2 Mono with 4 GiB, Dummy audio and separate application data, temporary
files and saves. Use [an unshown desktop](../../tools/debug_desktop.py), assign the suspended
native process to its Job before resume, then compare actual PID, module ID, reader paths,
profile, language and composition. Use format-1 instant text, Original, background playback,
J for Confirm and the normal pad layout. The temporary observer read session state and
node projections, and fed mapped key, joypad and mouse events through `Input.ParseInputEvent`.
Check the host's input layer, selected row, clipped bounds, visible pack, messages, offer,
revision, flags, orders, caller, disk slot and next input. No hardware controller or visual
fidelity claim.

**Diagnostics.** The first SDK check lost stdout and the first observer build had an
ambiguous Environment reference. Explicit output capture and qualification fixed both.
Two file-sharing errors in the English observer delayed reading commands before dispatch.
Both completed once. Allowing shared reads across atomic rename removed the errors on
subsequent runs. All native roots exited 0 with empty Jobs. Some exits warned of two
ObjectDB instances. A verbose no-Talk control reproduced the warning for AudioStreamWAV
and AudioStreamPlaybackWAV and logged NVAPI_EXECUTABLE_ALREADY_IN_USE on startup.
Shutdown cause remains **Unknown**. Natural campaign reach, different selections,
voyage compatibility and release remain outside this check.
