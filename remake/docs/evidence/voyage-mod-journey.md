# Voyage from the evacuation docks

These are historical tunnel checks. Use each section's revision, roles and test variables.
The [village build](dwarven-village-publication.md) defaults to the original crossing and
takes `--mod continuous-voyage@2` for the optional route.

## Registered launches

For [#3001](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3001) use the
[marked tunnel build](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/31cb9416c05089bf9c21abba9c61a0b566e45bab)
and [its roles and pins](../application/campaign-ending-publication.md#marked-tunnel-build)
with the [locked setup](../development-and-verification.md#locked-net-workflow).
Use separate profiles, ports and logs, one native Windows Job at a time, Dummy audio and
[verify the launcher, readers and deployed module](../verification/debug-port.md#verify-the-operating-connection)
before input. Use the main scene directly throughout. Keep the script installed.

**Confirmed in Debug.** With a stale inherited world path, start `debug_dev.py --entry --journey`
once without options and once with `--mod continuous-voyage@1`. Use English, instant text,
skip the opening and Witch greeting, choose New Game, slot 1, BOWIE. Save and Quit from
Map3 (56,3) to a separate slot. Decode each disposable envelope and check both the initial v1
and settled v6 payloads. Both carried `campaign-ending-tunnel-original-v1` with exactly the
requested list. Restart with `--save` on each initial file. Both matching choices reached
(56,3). Both opposite choices showed current and required selections, Quit and no session.
The inputs retained their bytes and no new slot appeared.

Repeat New Game and cold restore with the Debug adapter and selection from
`39a246d2d6f70c2b3797c92a3f5693fbcce6d146`. Both records omitted composition.
The current adapter with that explicit selection also restored the initial file.
The new default rejected it and directed the player back to the older version.
Short headless starts rejected mixed readers, absent registration, the Mod on the predecessor
and version 2. The public harbor start passed startup. The absent registration also lacked
entry art. The first Debug launch rejected a mixed-slash root until the registered root
was normalized. An early menu command in the predecessor run was unavailable. Waiting for
input before Save succeeded. Some exits warned of ObjectDB leaks. Cause unknown.

Two failed early launches outlived their outer Job and overlapped the single export.
After stopping both, the final Debug and relocated checks bound each suspended native
process directly and exited with zero active Job processes. The original export’s exclusive
use and process-tree memory limit remain unverified.

These checks cover launch, identification and compatibility. Use the Issue delivery for
the exact build and relocated export receipts. The route, mapped input and later starts
below retain their own revisions and limits. No migration, full campaign or new presentation
acceptance is claimed. [#2406](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406) remains open.

## Managed journey

**Confirmed for [#2989](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2989).**
The [reviewed pair](../content/modding-design.md#read-the-private-pair-internally) changed the
captain's Yes route and preserved the playable hold. Fresh readers ran the empty list with and
without Kiwi, the continuous Mod with and without Kiwi, then the empty list again with Kiwi.
The Mod stayed on disk throughout. The last launch returned to the first route.

The production code was [9a2ab132](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/9a2ab1320cee27223817636cab2bcda258452c86).
The selected gameplay role was `campaign-ending-tunnel-v1`. It supplied the unchanged opening,
encounter and scene dependencies. Only the derived world and explicitly requested Mod used the
offline review. The installed selection did not change.

### What the session did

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

### Cold restore and the next two boundaries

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

### Repeat the engine checks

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
private cases. These checks leave natural reach, original hardware behavior, rendering,
skip delivery and [#2406](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406)
artistic acceptance **unknown**. No launcher, selection or distribution change is implied.

## Native Debug from a dock save

**Confirmed for [#2991](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2991).**
The selection changed the captain's Yes route. Both routes restored control in the hold
with Kiwi present. A temporary Debug host fixed the selection before entry. The ordinary host
still uses the selected publication when the selection is null.

### Reproduce the controlled entry

Use [604f7965](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/604f79654e8240873b13f606e0e11df073f157ca)
and the [four registered roles](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/604f79654e8240873b13f606e0e11df073f157ca/remake/docs/content/metadata/selection.json). From the checkout root use
the [locked Windows setup](../development-and-verification.md#locked-net-workflow), SDK 10.0.405
and separate disposable profiles, logs, saves and ports. Run serially in Windows Jobs
(2 GiB for SDK and readers, 4 GiB for Godot). Keep the Mod on disk for all three starts.

1. In a clean Git export of the remake and its test fixtures, use a temporary test observer
   to invoke the journey test's `Read` and `Dock` with members
   0–6 once per selection. Capture **before** moving and write slot 1 as above. The decoded
   v6 payloads matched after excluding only `data.compatibility.composition`. Use the empty
   record again on the third launch. Never edit an existing save.
2. Add a temporary Debug factory under the exported game's probes. Build the selection
   [from the independent review](../content/modding-design.md#read-the-private-pair-internally)
   and construct `new GameRoot { Name = "GameRoot", CampaignSelection = selection }` before
   adding it to the tree. This replaces the observer's instantiation of the single root node
   in [Main](../../game/Main.tscn). Keep [GameRoot._Ready](../../game/src/GameRoot.cs),
   [preparation](../../game/src/Entry/EntryPreparationHost.cs) and
   [seed restore](../../game/src/Entry/OpeningPersistenceHost.cs) intact. Build Debug once
   and import. The tracked game and engine inputs matched the source after line-ending
   normalization.
3. Launch on an unshown Windows desktop with Godot 4.7.2 Mono, OpenGL Compatibility,
   Dummy audio, `--script` for the observer and `-- --load-save` plus `--input-settings`.
   Use English, instant text, Original and background play. At each start verify
   [v2 hello](../verification/debug-port.md#verify-the-operating-connection) against the
   owned PID, deployed module, unexported mode and reader-bound launch ID before input.
4. Reuse the [dock observer](../../game/probes/engine_dialogue_segment_skip_observation.gd)
   predicates with v2 field and story commands instead of mapped key events. Record
   `SessionResultObserved` by sequence and sample `ReadCaptureState(false, false)` plus
   audio after draw on map, wait, token or cursor change or after six process frames.
   Use `observe state` for full stops and camera observation. This samples draw submissions
   and playback receipts. It does not test keyboard focus, measure frame timing or establish
   what a player saw or heard.

### Ordinary input and handoff

Both full runs used `field left` from (12,14), then `field interact` at (11,14) Left.
They used `story confirm` at reading waits. At the released choice on 1009, `story back` and, on
a new Talk, `story right` then `story confirm` (No) each gave 1010 and the same tile,
facing and flags. The third Talk took Yes. Both retained the captain return address at 9
on the call stack. The first suspended child was a `ViewWait` at instruction 2.

| Explicit selection | Native evidence after Yes |
| --- | --- |
| Empty | `cs-54578:2`. Map66 drew entity 0 moving from (34,33) to (40,28). A pending Map73 (26,13) Right warp and `map-transferred` preceded `cs-503a6` with return to `ms-map73-initfunction:2`. At 2213 and 2230 the camera stayed at (−108,−15) while the background plane X changed from −117.875 to 908. Entity 132 now drew the ship. `cs-50426` loaded Map14 at 84 and 166. |
| `continuous-voyage` v1 | `grans-to-parmecia:2`. One `voyage-sea` scene from instruction 95 until Map14 at 300. No Map73 transfer. The camera targeted slot 9, ship 132. Visible samples included (10,33), (19,29), (32,30), (45,30), (52,30) and (55,30). Camera X advanced from 24 to 1056 between those endpoint samples. The hold entered `cs-50426:165` with return to `grans-to-parmecia:383` inside the captain call. |
| Cleared | A fresh Talk and Yes restored `cs-54578:2`. The observer requested a tree quit after confirming the branch. |

Both sea routes showed quake offsets from −5 to +5. Ship sprite 211 used a 24-pixel
Original source drawn at 96×96. Only the Mod recorded
[dissolves](../../game/src/Exploration/ExplorationPresentation.Transition.cs), at 93, 297
and 381. Dock to chart, chart to shore and shore to hold each submitted outgoing, blend
and arrived samples with mix 0, strictly intermediate and 1. The middle had no further
scene load or dissolve. Both first populated Map14 draw samples had 13 visible actors
and no visible sprite 211.

The 58 ordered text ID and speaker pairs matched, including retries. After Yes these
were 1013–1020 and 2213–2254. Kiwi spoke 2221, 2223 and 2225, entity 129 gave 2230,
and entity 4 spoke 2254 in `cs-50624` with F700 clear. Audio receipts 1–193 included starts for Boss Attack,
lightning, Town, falling and the door in that order. No Main Theme start appeared in
these dock runs. Both reached Map14 (40,8) Left with 12 visible actors, F74/F640 clear,
F507/F700 set, Sarah at 11 HP, 10 MP and status 2, and 1,778 gold. `field down` reached
(40,9). Both exited through system menu Quit and confirmation.

### Launch receipts and limits

The same Debug module `076b3c38-12a4-4435-9ce3-e26ae2b811de` ran on .NET 10.0.16.
Empty, enabled and cleared used PIDs 21052, 2604 and 1000. Each had one completed,
retained preparation read and a 1920×1080 client and viewport. No sampled session,
presentation or audio failure occurred. All exited 0 with zero active Job processes.

The first cleared run recorded the branch but closed the trace before disconnecting
the result signal. A late callback logged `Parameter "f" is null` in the observer's
`store_buffer` path. Disconnecting before close and repeating only that short run
(PID 29832, same module) preserved the branch and removed that error. It also exited 0.
All four launches warned about two ObjectDB instances at shutdown. Verbose output on
the enabled and corrected cleared runs identified `AudioStreamWAV` and
`AudioStreamPlaybackWAV`. Verbose launches also logged `NVAPI_EXECUTABLE_ALREADY_IN_USE`
at startup. The cause of these diagnostics remains open.

This covers ordinary semantic input from the controlled save. Native F6-clear,
Shift, fresh Esc, HD, near-4K and [artistic review](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406)
remain outside this result. It does not change the installed selection or authorize rollout.

## Mapped input in HD

**Confirmed for [#2993](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2993).**
Use the [same controlled entry](#reproduce-the-controlled-entry) and matching F6-set v6 dock
record for each selection. Only the two voyage documents changed between the build source
above and [f58cc533](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/f58cc5333afd77aa9c37a5ccbbf5b25bebb875f8).
Reuse the imported Debug game and factory. Adapt the temporary GDScript observer and its
launch and analysis helpers as follows.

- Start a fresh process per input and selection. Set `graphicsMode` to `hd` and
  `accelerationMultiplier` to 3 in the disposable settings. Keep the standard bindings,
  English, instant text and background play. Exclude gamepads as in the
  [landing observation](../application/continuous-voyage-design.md#arrival-and-the-unbuilt-coast).
- Request `--resolution 3586x2115`. The first attempt (PID 22780) actually started play at
  1600×900 with a 1920×1080 viewport. The observer stopped before input and exited 1 with
  zero active Job processes. After [window setup](../../game/src/Entry/WindowSupportHost.cs)
  and restore, set the root window size to 3586×2115 and allow eight process frames.
  Check v2 identity, `observe host` client and `observe state` viewport before sending keys.
- Use the [dock probe](../../game/probes/engine_dialogue_segment_skip_observation.gd)
  helpers `_press`, `shift_event` and `cancel_event` on the focused private desktop.
  These inject Godot `InputEventKey` events through `Input.parse_input_event`. The port
  only observes. This exercises game mappings without a physical keyboard.
  Press Left from (12,14), Enter to Talk at (11,14) Left and Enter at reading waits.
  Keep 1009 open for eight process frames. Check the same choice token and released
  controls before a fresh Enter for Yes.
- Keep ordered session observations for program entry, scene loads, dissolves, transfers
  and skip stops. After draw, record changes to flags, text and speaker, camera, visible
  ship and actor count, plus new audio receipts and any errors. On the chart use
  `begin_landfall_observation` at 2230 before continuing.

### Holding Shift

Hold from Talk through the choice. Both runs kept 1009 at 1× with Shift held and release
required. Release cleared the latch. After Yes, hold again during eligible automatic work,
release for readings and confirm individually. At 1013 the held key again showed 1× and
required release. For a pace sample, release mid-script for ten process frames, then resume.
The [field clock](../../game/src/Exploration/ExplorationSessionView.Clock.cs) advanced as
follows within one `NodWait` per selection. Each interval spans four process frames.
The samples measure simulation progress per frame, without estimating wall-clock speed.

| Selection | Wait token | Held at 3× | Released at 1× |
| --- | --- | --- | --- |
| Empty | 663 | 362 → 377 | 389 → 393 |
| Continuous | 662 | 361 → 375 | 387 → 391 |

All 52 text ID and speaker pairs matched across these two runs, from 1008 and 1009
through 1013–1020 and 2213–2254. Each recorded 167 contiguous playback receipts, including
starts for Boss Attack, lightning, Town, falling and the door in that order. Neither started
the Main Theme. Neither requested a skip.

### Two fresh Esc presses

Use ordinary Enter through Yes and up to the reading at 1020. Press and hold Esc there.
Record the actual `dialogue-skip-stopped` detail separately from the first reading that
accepts input after the stop. The two routes agree with the
[segment contract](../application/dialogue-skip-design.md#current-coverage).

| Selection | First stop | Next reading with Esc still down | Fresh Esc stopped at |
| --- | --- | --- | --- |
| Empty | `warp-admission` on Map66, before `map-transferred` | Map73, 2213, token 4210, tick 2666 | `field-input` |
| Continuous | `segment-boundary` on the chart | `voyage-sea`, 2230, token 8188, tick 4514 | `field-input` |

At that next reading, wait five frames, inject a pressed Esc echo and wait three frames.
Each reading kept its token and tick with no active skip. Both `dialogueSkipRequiresRelease`
and `skipRequiresRelease` stayed set. Release and sample both clear on the same reading
before pressing again. Each run recorded exactly two requests. Keep the second press down
through first control, send another echo and wait five frames. Neither moved the party nor
opened a menu. Release cleared both guards before ordinary movement.

Both Esc runs recorded 155 contiguous audio receipts with the same five cue starts in order
as Shift. Text delivery can finish between draws during skip. The empty Esc draw samples
omitted 2236, so they cannot establish every skipped line or speaker.

### Route and landing evidence

All four first suspended Yes calls retained the captain return at 9. Ship 211 used an HD
96-pixel source drawn at 96×96 wherever sampled visible. Both sea routes recorded quake
offsets from −5 to +5.

- **Empty.** `cs-54578:2` led to Map66. Entity 0 moved from (34,33) to (40,28).
  The pending Map73 (26,13) Right transfer led to `cs-503a6` returning to
  `ms-map73-initfunction:2`. Entity 132 drew the ship there. At the first draws sampled
  with 2213 and 2230, camera (−316.25,−144.5) stayed fixed. Background X advanced
  from −326.125 to 699.75 with Shift and to 721.5 with Esc. `cs-50426` loaded Map14 at
  84 and 166. There were no dissolves.
- **Continuous.** `grans-to-parmecia:2` led to one chart at 95, then Map14 at 300.
  No Map73 transfer occurred. Camera slot 9 followed ship 132 from (10,33) to (55,30).
  Camera and background X changed from 0 to 639.5 between the first and last visible ship
  samples. The hold entered `cs-50426:165` with return to `grans-to-parmecia:383`.
  Only 93, 297 and 381 issued dissolves. Dock to chart, chart to shore and shore to hold
  each recorded outgoing, blend and arrived draws with mix 0, strictly intermediate and 1.

At 2230 both chart runs drew contextual block 513 at (52,35), the unbuilt site.
At first contact the motion cell and projected ship both reached (55,30) facing Right.
The [HD bow point](../application/continuous-voyage-design.md#arrival-and-the-unbuilt-coast)
at local (90,58) fell inside the submitted shore tile for block 505. Both blocks used
96-pixel sources. The last visible chart ship remained at (55,30).

| Continuous | First contact frame | Client point | Last ship frame | First populated Map14 frame |
| --- | --- | --- | --- | --- |
| Shift | 23995 | (2812,936) | 24173 | 24181 |
| Esc | 23095 | (2839,936) | 23119 | 23138 |

### Control and diagnostics

All four first populated Map14 samples had 13 visible actors and no visible ship.
F74 cleared first, then F640. F700 stayed clear through the crossing and was set at
Map14 (40,8) Left with 12 visible actors. F6 and F507 remained set. After release,
Shift runs were back at 1×. In every case Down reached (40,9) facing Down.

Shift (empty PID 32160, continuous 15388) and Esc (empty 3840, continuous 18524)
each reported the same Debug module above, one completed retained preparation read,
no connected gamepads and a 3586×2115 client and viewport. The observer disconnected
the result signal and quit the tree after the step. All four exited 0 with zero active
Job processes. No session, presentation, audio or script error was observed.
All logged the startup NVAPI diagnostic above and unclaimed string names on exit.
Continuous Shift also reported the two WAV objects at shutdown. Their cause remains open.

These observations cover controlled input, simulation and draw submissions. Physical input, perceived
motion and sound, [artistic acceptance](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406),
native play without Kiwi and other input/display combinations remain unverified here.
The installed selection and player launch path are unchanged.

## Magic Tunnel and staged finale

**Confirmed for [#2995](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2995).**
With either the empty list or `continuous-voyage` v1, Claude joined in the Magic Tunnel and
remained a follower after a cold restore. An independent Map20 start reached the castle
handoff with Peter entering fifth. Neither start depends on a playthrough from the docks.

### Bind the two controlled starts

Use a temporary Git export of [a8017d38](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/a8017d38745f9d2e90ebe2385e895e08faa94d30)
with the remake and test fixtures. Use the [managed setup](#repeat-the-engine-checks),
locked restore and Release build. Run one exact method per VSTest process, serially.
The seven runs used SDK 10.0.405, .NET 10.0.16 and a 2 GiB Windows Job per command.

1. Set `SF2_PRIVATE_MAGIC_TUNNEL_INTERACTION` and `SF2_PRIVATE_ENDING_FINALE_STAGED_WORLD`
   to the registered `campaign-ending-tunnel-v1` directory. Set
   `SF2_PRIVATE_MAGIC_TUNNEL_INTERACTION_CATALOG` and `SF2_PRIVATE_ENDING_FINALE_STAGED_CATALOG`
   to the absolute `world.zh-CN.json` in the separate
   [selected display role](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/a8017d38745f9d2e90ebe2385e895e08faa94d30/remake/docs/content/metadata/selection.json).
2. In the copy of [Battle42OutcomeTests.ReadWorld](../../tests/Sf2.Remake.Engine.Tests/Battle42OutcomeTests.cs),
   construct the selection exactly as in [VoyageModJourneyTests.Read](../../tests/Sf2.Remake.Engine.Tests/VoyageModJourneyTests.cs).
   Take both pins only from the independent `reviewed-inputs.json`. Pass the selection last to
   `OpeningNewGameReader` with unchanged gameplay paths, seeds 123 and 456 and main scenes.
   For each restart use `OpeningRestoreReader` with the same paths and a fresh selection, omitting
   the seeds. Require the separate catalog path and keep all original assertions.
3. Check the admitted provenance on every read as in `Read`. The base was
   `campaign-ending-tunnel-original-v1` with zero Mods or exactly the requested ID, version and
   reviewed digest. Every catalog bound without error or diagnostics. Check reference equality
   between the admitted definition and each started or successfully restored session's definition.

### Tunnel payment and restart

**Existing assertions.** Run [MagicTunnelInteractionTests](../../tests/Sf2.Remake.Engine.Tests/MagicTunnelInteractionTests.cs)
method `OrdinaryUseFromTheNorthernApproachCanPayWithTheSelectedReserveSlot` for each selection.
From Map66 (40,8), the walk reached Map63 (10,21) and then (21,26) Up facing Claude.
Using the Arm (117) emptied reserve ally 22's first slot by line 4179. F29 was still clear
after 4183. At 446, F29 and F61 were set. Saving was busy at 4179, 446 and during zone arrival.
Control returned at (21,26) with Claude active and following, his HP preserved and the
carrier's pack empty. The original same-definition round trip and South input passed.

**Additional observations.** In [MitulaReturnTests.ColdRestore](../../tests/Sf2.Remake.Engine.Tests/MitulaReturnTests.cs),
after the existing settle loop and successful capture, check the snapshot composition against
the session definition. Write the existing v6 bytes once per selection to separate disposable
files before the helper reads them back. Keep slot 1, sequence 1 and Unix epoch.

In three fresh processes use the [restore procedure](#cold-restore-and-the-next-two-boundaries)
with those files. On success recapture immediately and serialize `record with { Data = capture.Data! }`.
Both matching restores retained F29/F61, active Claude, his follower link and the empty pack before South.

| Record | Restore selection | Result |
| --- | --- | --- |
| Empty | Empty | All 18,170 bytes identical. South reached Map63 (21,27) Down. |
| Continuous | Continuous | All 18,322 bytes identical. South reached Map63 (21,27) Down. |
| Empty | Continuous | `save-composition-mismatch` before play. |

The first tunnel run with the empty list passed. The temporary runner then stopped on the localized VSTest
summary. The log confirmed one passing method. Correcting the summary match let the remaining
six runs proceed without replaying the first.

### Peter's fifth entrance

Run [EndingFinaleTests](../../tests/Sf2.Remake.Engine.Tests/Ending/EndingFinaleTests.cs)
method `StagedPeterPausesTheLiveFollowerUntilTheFifthEntrance` separately for each selection.
Check F67 at the controlled Map20 (19,53) start. The existing assertions gave the same result
in both runs.

- North, choice release and Confirm C led through the kiss and credits. The credits reached
  `AwaitRemoval` at staff cursor 222.
- Peter occupied follower slot 1. At `endcutscene` cursors 13, 27, 41 and 66 he remained a
  single idle entity at (63,63) with following suspended. He was separate from entity 131
  at 41 and 66. The entrances were 20 simulation ticks apart. Peter stayed parked through
  the fourth, entered fifth at (23,37) with action 89, reached (23,38) and rose in both jumps.
- Flags, joined and active lists, actors, gold, item custody and Map56 egress survived.
  Both stopped at `CastleHold` with a black display, empty caller stack, no field input and
  cursor `witchend:0`.

These managed checks stop before Witch End playback or the bonus battle. Natural progression
between starts, native presentation and a player-facing default change remain outside this evidence.

## Relocated Windows candidate

**Confirmed for [#2997](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2997).**
The [reviewed build](../windows-local-candidate.md#reviewed-campaign-build) at
[9dd0aebd](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/9dd0aebdfc5b5f3a4feef0a4d9933b9713e1db9d)
restored both compositions through the exported main scene. Restarting without the option
restored the original call. No factory, observer script, live edit or save migration was used.

### Build and admission checks

- Use the registered roles and the [independent review](#repeat-the-engine-checks). The ordinary
  mapping matched all 286 inputs at [5ea7872a](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/5ea7872a2cf501abdb1fce8a1012b896016dcd63).
  Calling the ordinary Release adapter's resolver directly left the default null and returned
  `unsupported-mod-launch` for the explicit request. No second ordinary export was needed.
- The reviewed export delivered 287 inputs (698,578,046 bytes). Compare every input with its
  source and the ZIP with the inventory and staged files. The clean export contained 482 files
  plus `candidate.json`. The ZIP measured 577,720,833 bytes. The build budget was 5,611,211,642
  bytes. SDK and reader Jobs used 2 GiB, export and native Jobs 4 GiB, all serial.
- The first export at [865f6005](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/865f6005db10b06a1e44e6756daa272c3f58fcc9)
  retained absolute PDB paths in all four production DLLs despite removal of the PDB files.
  Disabling debug symbols for the reviewed export left only `Reproducible` in each PE debug
  directory. Scanning the new candidate for the host checkout, review storage, user, shared
  input and CLI home roots in UTF-8 and UTF-16LE found no matches.
- Temporary build inputs with a missing review, duplicate field, wrong identity or changed
  base or Mod bytes failed before export. On the relocated executable, withhold the Mod,
  then try a copy with one trailing space and finally extract the exact ZIP member.
  The first two explicit launches gave `mod-file` and `mod-mismatch`. Version 2 gave
  `unsupported-release`. A missing argument, zero version and traversal ID gave
  `invalid-release`. A repeated option, exploration-only start and save output inside
  the installation gave `duplicate-startup-option`, `conflicting-startup-options` and
  `conflicting-startup-path`. Check the startup log before the debug port opens.

### Restore and choose Yes

Use the [dock record procedure](#reproduce-the-controlled-entry) through step 1 only.
Include Kiwi. Decode each envelope's Base64 payload and compare after removing only
`data.compatibility.composition`. The first comparison looked for `data` on the envelope and
failed. After decoding, both payloads matched apart from the independently checked identities.

Unpack outside Git to a path with spaces. Start in another directory on an unshown desktop
with OS-only PATH, developer variables removed, disposable profiles, settings, saves, logs
and a new port per run. Use the [export identity check](../verification/debug-port.md#direct-endpoint-and-export-setup)
before input, OpenGL Compatibility, Dummy audio, Original, English, instant text and background
play. Pass `-- --input-settings <settings> --load-save <record>` and append the option only on
the middle run. Keep the script installed throughout. All three 1920×1080 launches reported
exported mode, matching launch and PID, and deployed module `52267e95-e258-4ddc-a201-71094bd64291`.

From Map44 (12,14), send `field left`, wait at (11,14) Left, then `field interact`.
Use `story confirm` at readings and again at released choice 1009 at
`map44-1fb-entityevent7:7`. Every sampled branch had that caller's return at 9.

| PID | Record and option | First sampled child after Yes |
| --- | --- | --- |
| 24532 | Empty, omitted | `cs-54578:2`, ViewWait |
| 30928 | Enabled, `--mod continuous-voyage@1` | `grans-to-parmecia:3`, FieldTextWait |
| 25308 | Empty, omitted | `cs-54578:3`, FieldTextWait |

Request window close and confirm Quit at the branch. No later crossing is claimed.
An empty record with the Mod enabled (14520) and an enabled record with the option omitted
while the Mod was exclusively locked (11684) both showed the matching-content error with
Quit and no session. The slot projection exposes the message only. Every seed retained its
bytes and no profile save appeared.

The first missing-file run observed the rejection but its close helper found multiple windows.
The Job stopped it with exit 1. Targeting the owned game-sized window fixed that observation.
The repeat and all other completed launch checks exited 0 with zero active Job processes.
The three dock launches warned of two, two and four ObjectDB instances at shutdown. The cause
remains unknown. These checks cover short controlled restores and semantic input on one host.
They leave first-run entry, physical input, presentation quality and rollout unverified here.
