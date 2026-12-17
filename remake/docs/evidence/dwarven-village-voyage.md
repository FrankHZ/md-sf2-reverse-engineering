# Dwarven Village saves on both voyages

**Confirmed in managed play for [#3055](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3055).**
Both proposed selections reached the ship's hold and, from independent village starts,
kept the two paid weapons across exit, partial delivery and cold restore. Battle37
restored the orders at player Movement. Neither selection could take over the other's
slot or a registered campaign's slot. These are [preselection checks](../application/dwarven-village-smithing.md#saves-and-release).
The registered choice remains unchanged.

## Bind the readers

Use [c987abbd](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/c987abbdfcf4d596a87ce6888b9c7380491a6a21)
on Windows with the [locked workflow](../development-and-verification.md#locked-net-workflow)
and [serial 2 GiB Job](../application/campaign-ending-publication.md#reproducing-the-readback).
Use SDK 10.0.405, runtime 10.0.16, one world per process and disposable profiles outside Git.
In two scratch copies build a temporary console in the Release engine test project with
[LocalSaveStore](../../game/src/Persistence/LocalSaveStore.cs) linked. Keep the project locks.
Use the [restore and build flags](../application/dwarven-village-smithing.md#repeat-the-entry-check)
with fresh artifact directories. Byte comparison against tracked product sources
found just two changed declarations in the candidate copy of
[PrivateVoyageMod](../../src/Sf2.Remake.Content/Scenarios/PrivateVoyageMod.cs).
Leave the control copy intact.

| Input | Control | Candidate |
| --- | --- | --- |
| `Base` | `campaign-ending-tunnel-original-v1` | `campaign-ending-village-original-v1` |
| `Voyage` | `continuous-voyage` version 1 | `continuous-voyage` version 2 |
| World, scenes, six opening inputs and zh-CN | [Then registered tunnel roles](../application/campaign-ending-publication.md#marked-tunnel-build) | [Reviewed smith bundle](dwarven-village-smith.md#reproduce), 260 files, 660,638,735 B. World 105,610,413 B, catalog 366,800 B |
| Independent authority | Registered `pins.json` and reviewed @1 | Main-gate's `reviewed-inputs.json` for the pinned commit and adjacent `mods/continuous-voyage-2.json` |

Read the registered and candidate scripts in place. The 84,725 B @2 file
matched all 84,724 bytes of reviewed @1 after reversing only the unique version
and base header in memory. This retains the captain, Map73, chart, donors and
`cs-50426:165` continuation without replaying the old split. Use the supplied
`baseSha256` and `modSha256` for each pair. Never generate pins from the selected files.

Follow [VoyageModJourneyTests.Read](../../tests/Sf2.Remake.Engine.Tests/VoyageModJourneyTests.cs).
Pass the same absolute world twice to
[FrozenCampaignSelection](../../src/Sf2.Remake.Content/Scenarios/FrozenCampaignSelection.cs)
as below. Set `version` from the table and run once with `enabled = false` and once
with `true` per case. Require `CheckBase()` success and check the admitted provenance
against the exact base and ordered list including digest.

```csharp
var selection = new FrozenCampaignSelection(world, world, baseSha256, modRoot, modSha256,
    enabled ? [new("continuous-voyage", version)] : []);
```

Use `OpeningNewGameReader` with seeds 123/456 for starts. For each cold load start
a new process with [OpeningRestoreReader](../../src/Sf2.Remake.Content/Persistence/OpeningRestoreReader.cs),
the same inputs, main scenes and a fresh selection. Bind `world.zh-CN.json` against
each admitted definition as in [ReadWorld](../../tests/Sf2.Remake.Engine.Tests/Battle42OutcomeTests.cs).
Both catalogs had zero diagnostics. The candidate refused the control world pin,
Mod pin and release separately with `base-mismatch`, `mod-mismatch` and `unsupported-release`.

The temporary caller took two arguments per process. Use `new` for the candidate
or `old` for the control, then the case name suffixed with 0 for empty or 1 for
enabled. These are reproduction labels for the following steps, outside the game CLI.

| Copy | Independent cases | Continue the same disposable records in this order |
| --- | --- | --- |
| `new` | `sail`, `stone` | `pay` → `partial` → `empty` → `end`. Separately `battle` → `resume`. |
| `old` | Held Stone before Use | `prior` → `rollback` |
| Both | `cross` | Run `new fixtures0` once for the public controls, then inspect copies of all records under each reader. |

## Controlled starts

- **Docks.** Use [Dock and Sail with Kiwi](voyage-mod-journey.md#what-the-session-did)
  on the admitted candidate, Map44 (12,14) Up, members 0–6. Step West and Talk to
  138 three times. Answer No, Cancel and Yes on successive offers. The empty list took
  `cs-54578` through Map66 and Map73. Explicit @2 took `grans-to-parmecia` on
  `voyage-sea`. Both ran the Kiwi exchange, reached 2254 with F700 clear
  and returned control at Map14 (40,8) Left
  with F700 set. The hold used an in-memory round trip. South reached (40,9),
  then the plank route reached 2261 at (45,5) with F89 clear.
- **Crossing.** Use the [held Stone start](../application/dwarven-village-smithing.md#repeat-the-entry-check)
  on Map77 (43,42) Left with legacy Normal. Use from reserve 22, slot 0, word 115.
  Both selections resolved 421 in English and zh-CN, set F900 and changed (42,42)
  from `C086` to `0004`. West three times reached Map29 (15,20) Up with the Stone.
  North reached (15,19).
- **Smith.** Use [StartVisit](../../tests/Sf2.Remake.Engine.Tests/MithrilVillageTests.cs)
  with the reader's definition directly. Omit the test's synthetic review identity.
  Keep its flags, Map38 refuge, joined 0/7/22/24, active 0/7 and Map29 (37,5) Right.
  Set Hard, 11,234 G and empty orders. Keep reserve 22's initial HP and give 22
  `[0,123,123,8]` and 24 four empty slots. Only the start is supplied. Use
  [Send](../../tests/Sf2.Remake.Engine.Tests/EngineTestContent.cs) and
  [Complete](../../tests/Sf2.Remake.Engine.Tests/MitulaReturnTests.cs) for commands and waits.
- **Battle.** Repeat the smith start with F437 added and F537 still set. This arms the
  [repeat encounter](../../tests/Sf2.Remake.Engine.Tests/DwarvenVillageAccessTests.cs)
  on leaving. Keep this session separate from collection.

## Orders on disk

For both smith starts step East, Talk to 128 and order twice. Select 22, slot 1,
word 123 and customer 24 (GLDT) each time. Confirm both, answer Another Yes then No.
The two payments produced 41 then 40 and left 6,234 then 1,234 G. Each used the live
main seed and preserved the thinking seed at payment. Both languages resolved the smith messages
including the 5,000 price. Save stayed busy during service, including Equip.

After closing, use [Adventure Depot](../../tests/Sf2.Remake.Engine.Tests/CaravanDepotServiceTests.cs)
to deposit 22's slot 0, word 0. Continue once and Back twice. `FieldDrop(ally-22, 0, 8)`
on the compacted pack increased `Deals[8]` from zero to one. The paid slots survived
each change. Each route's four records kept 1,234 G, F900 set, one Depot stack of word 0 ×1,
the Deals entry and the emptied material pack.

Use separate numbered slot 1 profiles for each record and selection. Finish pending
sprite and actor work as in `MitulaReturnTests.ColdRestore`. Call `CaptureFieldSnapshot`
or `CaptureBattleSave` at the current session and revision, then `LocalSaveStore.Write`.
Use the [host validator](../../game/src/Entry/OpeningPersistenceHost.cs)
with `SaveRecordRestore.Restore` and `RuleCompositions.ForGame()`. On fresh Read,
restore the primary and recapture **before input**. Encode with `OpeningSaveJson.WriteRecord`
using the original slot, sequence and timestamp. All eight envelopes matched disk
byte for byte, including packs, equipped bits, targeting and both RNG streams.
Each row gives the observed values on both routes.

| Record | Slots | F80 | Main / thinking | Next input and result |
| --- | --- | --- | --- | --- |
| Pending v16 | 41,40,0,0 | Clear | 427688059 / 419430856 | Talk showed Pending with no weapon. Leave the service, exit and reenter as below. |
| Partial v16 | 0,40,0,0 | Set | 531431547 / 520094152 | Talk offered only slot 1. Give 40 to 24, decline Equip. The pack starts with 169,40. |
| Empty v14 | 0,0,0,0 | Set | 2614100091 / 2600468936 | Talk returned to Introduction. Back kept both items. West reached (37,5). |
| Battle37 v17 | 41,40,0,0 | Clear | 2614100091 / 100663752 | Ally 7 at Movement, Hard active and Super next. Confirm reached ActionChoice with both orders. |

For the first return, choose Back at Holder. Walk W W N W to (3,3) with F80 still clear.
N N N reached Map77 (41,42) Down with F80 set. West reentered Map29. Follow
`toWorkshop` from the village test, [waiting for resident 133](#first-failures-and-limits).
At (38,5) Talk, give slot 0 to 24 and equip it (word 169).
Decline slot 1 with Back, advance through MoreWork and leave at Holder.
Save partial. After the next delivery leave the same way and save empty.
Hard remained the next choice on all village field reads.

For Battle37, take W W N W N N N directly after the Depot and Deals changes.
At player Movement submit `ObserveBattleMusic` for the route's battle map, area 0,
with its looped cue and empty history, then `SetEnemyTargeting(Super)` before capture.
The ordinary exit triggered battle entry. No live state or save was edited.

## Rollback and slot protection

With both registered choices, write the held Stone start before Use and restore
under the matching control. Both v8 records recaptured identically with empty orders.
West remained blocked at the closed crossing and returned input.

For each of the four readers, pair a matching field record (control v8 or candidate
pending v16) with every foreign record above, including the other route on the same
base. For candidate battle against candidate battle use matching v17 instead.
Use unchanged copies in both primary/backup orders. Under @2 add separate
[fixture captures](../../tests/Sf2.Remake.Engine.Tests/CompositionSaveTests.cs)
of v16 and v17 with the village base and one changed Mod field, version 1 or
the old digest. These public fixtures have their own gameplay data. They check
that the reader rejects the composition before rebuilding the party. Only one
Mod is admitted, so multi-Mod ordering remains the
fixture's `ChangedBytesReleaseBaseOrOrderBlockEvenBeforeInvalidLandingIsRebuilt` case.

The foreign file gave `save-composition-mismatch` in either position. A foreign
primary blocked Continue even over a matching backup. A matching primary restored
over a foreign backup. Attempt a matching field write, a fixture v13 opening write
and a candidate battle write. Each slot refused all three with the mismatch and refused Recover with
`save-recovery-unavailable`. With the normal empty lock present, directory names and
all file bytes matched after each refusal across 60 campaign pairs and eight additional
fixture pairs, counting file order.

## First failures and limits

- The first Dry Stone assertion reused a tunnel helper requiring Map56 refuge.
  The village start specifies Map38. Checking its actual refuge and position passed.
- The first control @1 read returned `mod-file` through the registered media junction.
  Resolve that junction once as in [DevelopmentInputs](../../game/src/Entry/CampaignLaunch.cs)
  before passing the canonical Mod directory. Keep descendant checks intact.
- The fixed return walk missed the smith. A diagnostic retry showed resident 133
  at (37,11) blocking West from (38,11). Repeating blocked moves alone left the
  resident in place. Advance simulation one tick and retry the same direction
  while blocked. Both routes crossed after 40 ticks. The default retry used the original
  pending record.

Reuse [format, earlier readers and battle returns](../verification/battle-save.md#paid-mithril-orders),
[slot recovery controls](../verification/battle-save.md#campaign-composition)
and [native input](dwarven-village-smith.md#native-service-and-cold-continue) at their
own boundaries. This check covers managed commands at controlled starts. Natural
campaign reach, native launch with the proposed identities, packaging, formal
selection and an installed rollback remain unverified here. No migration was attempted.
