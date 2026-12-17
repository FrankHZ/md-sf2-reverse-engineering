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
with the same registered roles, verified base and voyage pins, clean upstream, canonical
import, retail preparation and localization sources. Use an independent fresh output
and append `--smithing` to the producer argument list. Keep the sibling `producer.json`.
Use the locked SDK 10.0.405 and runtime 10.0.16 in the same serial 2 GiB Job setup.

Set `SF2_PRIVATE_MITHRIL_WORLD` to the absolute new candidate directory. Run the Release
engine test project with `--filter "FullyQualifiedName~Tests.SmithServiceTests|FullyQualifiedName~MithrilVillageTests"`.
In a separate process set `SF2_PRIVATE_DWARVEN_VILLAGE_WORLD` to the access-only candidate
and run `--filter FullyQualifiedName~DwarvenVillageAccessTests.AllFourConversationsAndTheUnavailableSmithReturnControl`.
Require no skips. Load one world per process.

**Unknown** here are native presentation and input, full campaign reach, process-restart
compatibility across selections and the voyage combination. This check uses in-memory
record bytes. No player profile, save format, UI, Mod or registered selection changed.
