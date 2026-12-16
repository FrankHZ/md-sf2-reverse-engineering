# Managed voyage from the evacuation docks

**Confirmed for [#2989](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2989).**
The [reviewed pair](../content/modding-design.md#read-the-private-pair-internally) changed the
captain's Yes route and preserved the playable hold. Fresh readers ran the empty list with and
without Kiwi, the continuous Mod with and without Kiwi, then the empty list again with Kiwi.
The Mod stayed on disk throughout. The last launch returned to the first route.

The production code was [9a2ab132](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/9a2ab1320cee27223817636cab2bcda258452c86).
The selected gameplay role was `campaign-ending-tunnel-v1`. It supplied the unchanged opening,
encounter and scene dependencies. Only the derived world and explicitly requested Mod used the
offline review. The installed selection did not change.

## What the session did

Each launch used [OpeningNewGameReader](../../src/Sf2.Remake.Content/Scenarios/OpeningNewGameReader.cs)
with seeds 123 and 456 and a fresh frozen selection. Supply the resulting definition and initialized
party to `GameSession.Start` with a controlled `ExplorationStartInput` for Map44 (12,14) Up.
This preserves the New Game origin required by [settled capture](../../src/Sf2.Remake.Application/Runtime/Persistence/SettledFieldSnapshot.cs).
`CampaignStart` gives the party a Controlled origin. No old save, replacement identity, explicit
entry program or mid-session state injection was used.

- The [evacuation reference](opening-loop-acceptance.md#pre-voyage-showcase-e2e-2357) supplied
  the dock preconditions. Use joined and active members 0–5 or 0–6 with matching flags 32–37
  or 32–38. Also set 74, 80, 385, 507, 622–624 and 640. Supply Map16 egress, 1,778 gold,
  Sarah at 1 HP, 0 MP, 37 EXP and status 0x102. Keep initialized equipment and packs.
- Walk West to (11,14) Left. Setup `ms-map44-flag507` put Astral, King and Minister in
  follower slots 1–3 with sprites 209, 203 and 205. The field snapshot carried the selected
  composition. Ordinary Talk resolved the captain (138). Release input at the choice.
  Right then Confirm (No) and a new Talk then Cancel (Back) both returned control at the
  same tile with unchanged flags and actor records. A third Talk and Confirm departed.
- The prompt was at `map44-1fb-entityevent7:7`. The first differing suspended cursor after
  Yes was at instruction 2 of the program below, with the captain's return at 9 in both.
  This agrees with the [call at 8](../content/modding-design.md#trace-both-routes-from-talk).
  The dock readings 1013–1020 retained speaker references 31, 138, 159, 31, 31, 159, 30, 31.

| Selection | First Yes program | Observed transfer and first visit |
| --- | --- | --- |
| Empty, including the repeat | `cs-54578` | Map66, then pending Map73 (26,13) Right with F640 clear. Map73 ran `cs-503a6` with return to `ms-map73-initfunction:2`. The shared landing continued through `cs-50426`. |
| `continuous-voyage` v1 | `grans-to-parmecia` | `voyage-sea` then Map14 with no Map73 admission. The hold ran with return to `grans-to-parmecia:383` inside the captain call. |

Both crossed with F74 cleared before the sea and F640 cleared by the recovery. Sarah had
11 HP, 10 MP and poison (2) at arrival. Silence cleared. At equal membership the observed
text IDs and logical speakers matched across routes from 1013 through 1020 and 2213 through
2254 with the following branch.

| F6 | From 2220 to 2229 | Kiwi in the hold |
| --- | --- | --- |
| Set | Sarah (1), then 2221–2228 from Kiwi (6), Sarah, Kiwi, Sarah, Kiwi, Sarah, Astral (128), King (130), then Astral | Visible and addressable |
| Clear | Sarah (1) directly to Astral (128) | Physical record hidden and alias removed |

The initial test looked up a hidden Kiwi through the alias dictionary and failed on the empty
list without F6. [Hide](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationState.cs)
removes the alias. The test now checks the physical record and the alias separately.

At the prompt, during the crossing and on scripted Map14 entry, saving returned
`field-snapshot-busy`. F700 was still clear at 2254 in `cs-50624` and set on return to
control at Map14 (40,8) Left. No royal follower remained. F507, joined and active membership,
all packed items including equipped bits, custody, gold and EXP survived. Down reached (40,9).
At matched F6 the entire saved visit matched between routes. Other differences were the
composition, simulation tick and, with Kiwi, both RNG streams. Each restore preserved its own
seeds. The repeated empty selection matched every field of the first arrival record.

## Cold restore and the next two boundaries

**Confirmed in separate processes.** For each first arrival capture the current session ID and
revision with `CaptureFieldSnapshot`. Serialize a v6 `FieldSnapshotRecord` (slot 1, sequence 1,
Unix epoch) with `OpeningSaveJson.WriteRecord` into isolated temporary storage. In a fresh process
use the same dependencies and a new frozen selection with
[OpeningRestoreReader](../../src/Sf2.Remake.Content/Persistence/OpeningRestoreReader.cs).
Read the file with `OpeningSaveJson.ReadRecord(bytes, 1)` and apply
[SaveRecordRestore.Restore](../../src/Sf2.Remake.Content/Persistence/SaveRecord.cs) with the
admitted definition and `RuleCompositions.Sf2()`. All four matching combinations recaptured
identical bytes before the next input. Both opposite-selection reads of the F6-set records
returned `save-composition-mismatch`.

1. **Plank.** After each cold Down, walk North, East, North three times and East four times.
   The [plank](../application/map14-plank-deck.md) at (45,5) asked 2261 with F89 clear.
   Yes reached the deck at (13,11) Down, F89 set, with merchant 128 speaking 2262 in
   `cs-58fa4`. F508 and F705 were still clear.
2. **Later town.** Independently start each selection at the
   [Battle08 return](../application/battle08-new-granseal.md) Map73 (62,49) Left with
   seven active members, Map14 egress and initialized resources. Use the F6-set dock flags
   minus 74 and 640 plus 89, 458, 508, 700 and 703. F408 and F705 start clear.
   Both ran `cs-50806` readings 2288–2291 with F705 clear and reached Map7 (11,10) Up
   with F705 set. Stop at transfer. This independent start skips Battle08.

## Repeat the engine checks

On Windows use the [controlled SDK setup](../development-and-verification.md#locked-net-workflow)
and a fresh run directory. Set `SF2_PRIVATE_VOYAGE_CAMPAIGN` to the absolute registered gameplay
role directory. Set `SF2_PRIVATE_VOYAGE_REVIEW` to the trusted review directory containing
`reviewed-inputs.json` (independently supplied `baseSha256` and `modSha256`) alongside
`candidate/base/world.json` and `candidate/mods/continuous-voyage-1.json`. Never derive the
expected values from the files under test. Keep all records and inputs private.

From `remake/`, use locked restore and Release build of
`tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj`. Run each method in its own
process, serially. The observations used SDK 10.0.405 and a 2 GiB Windows Job per command.

```powershell
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$dll = 'tests/Sf2.Remake.Engine.Tests/bin/Release/net10.0/Sf2.Remake.Engine.Tests.dll'
foreach ($case in 'OriginalWithKiwi','OriginalWithoutKiwi','ContinuousWithKiwi','ContinuousWithoutKiwi','OriginalWithKiwi') {
    & $env:DOTNET_BIN vstest $dll "--TestCaseFilter:FullyQualifiedName~VoyageModJourneyTests.$case"
    if ($LASTEXITCODE) { throw "Journey failed in $case" }
}
```

[The tests](../../tests/Sf2.Remake.Engine.Tests/VoyageModJourneyTests.cs) use ordinary wait
delivery, round-trip the hold with the same admitted definition and stop at the plank question.
The fresh-reader, deck and town observations above are separate checks. Public runs skip the
private cases. **Unknown:** Natural campaign reach, original hardware behavior, native rendering,
skip delivery and [#2406](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406)
artistic acceptance. No launcher, selection or distribution change is implied.
