# Overworld Angel Wing verification

The [behavior owner](../application/field-angel-wing.md#remake-behavior) defines
the supported walking route and its limits. These observations start from
controlled inputs to the selected Late Search package.

## Engine and selected package

With the [locked SDK](../development-and-verification.md#locked-net-workflow),
restore the engine test project in locked mode and run the following filter:

```powershell
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj --no-restore `
  --filter 'FullyQualifiedName~OverworldAngelWingTests|FullyQualifiedName~FieldEgressTests|FullyQualifiedName~AngelWingTests|FullyQualifiedName~FieldRecoveryTests'
```

The focused run passed 48 cases. One optional private New Game case in
FieldRecoveryTests skipped with its private test environment unset.
The new tests check a selected Wing among duplicates, compaction, 2 MP and 0 MP,
no learned spell, stale or duplicate command and presentation input, wrong slot,
word and target, a flagged Wing, F64, an unbound refuge, indoor no-effect,
and the paid field record through serialization and restore.

**Confirmed** with the production `OpeningNewGameReader` and `GameSession`.
Resolve the tracked four-role media selection as in the
[Stage A setup](../application/field-angel-wing.md#selected-remake-refusal).
Use the same Map66 (19,24) Down controlled start, recorded Roft (Map38), flags
and seeds, with visited-Roft F910 from
[`Battle37OutcomeTests`](../../tests/Sf2.Remake.Engine.Tests/Battle37OutcomeTests.cs).
Bowie starts with pack `[199,0,4,0]` and 8 MP. The final Herb exercises slot
compaction. Capture the settled starting field with the existing v6
`GameSession.CaptureFieldSnapshot` and `OpeningSaveJson.WriteRecord` if a native
starting record is needed.

Query slot 2 (zero-based) and submit the revision-bound `FieldUseItem(ally-0, 2, 4)`
with no target. The managed session emitted one `field-egress-paid` observation,
left Bowie at 8 MP on Map66 and compacted the pack to `[199,0,0,127]`.
Deliver the presentation waits by token. Command 77 preceded the white flash.
After the transfer, capture and serialize the returned field and restore via
`SaveRecordRestore`. The restored pack and Map38 anchor persisted. It settled
at (21,27) Right and accepted West to (20,27).

## Ordinary native Use

The registered Godot 4.7.2 Mono installation ran the game in an unshown
Windows desktop with the Dummy audio driver, using the maintained
[direct-save launcher](../verification/debug-port.md#development-default).
Build the adapter in Debug from a clean checkout and import resources if the
checkout has never been imported. The test used a fresh disposable namespace,
the fixture above, the tracked selection, 1600×1000 and separate format-1
preferences with `language` set to `zh-CN` or `en`.
Launch using the same installation's native executable (the executable
without the `_console` suffix). Bind `hello` to the job's held creation PID and
the built module ID before sending input.

1. Use `field back` to open the field menu. Press Down twice and Confirm to open
   Item. Confirm the first member, then the Use action. Press Down twice to
   select the third slot and Confirm. The next screen is the Use confirmation.
2. Choose Cancel. Verify the same revision and full pack at the slot list.
   Select the same slot again and confirm Use.
3. Observe the compacted pack, MP and presentation while input is held. At settled
   (21,27) Right on Map38, verify the paid pack, recorded anchor and no field
   failure. Send `field left` and check the settled position (20,27).
4. Open the system menu, select Quit, then move from Cancel to Quit in the
   confirmation and confirm. Check the process exit and released listener.

| Run | Confirmation | Result |
| --- | --- | --- |
| zh-CN, PID 17148 | 使用道具 · 天使之翼 | Cancel kept revision 8 and the full pack. Confirm paid one Wing, leaving MP 8 at the projected white-flash wait. Returned to Roft and walked West. Quit 0. Two ObjectDB instances reported at exit. |
| en, PID 39684 | Use item · Angel Wing | Cancel kept revision 8 and the full pack. Confirm paid one Wing, leaving MP 8 at the projected white-flash wait. Returned to Roft and walked West. Quit 0. |

Both launches matched module `6b89951d-bf59-4cbf-aad2-75c636940d57` from clean
code commit `b5c2aa7a5c4c7017171679c19065515a6ac5148a`. The portable PDB matched
the DLL CodeView identity and the `FieldActionView.cs` source checksum. Each
4 GiB Job finished with zero active processes and clean cleanup. The Debug
rebuild, Release adapter build and initial resource import succeeded. This
observes native input and projection, including sound starts and flash. Real
audio listening and original hardware presentation remain **Unknown**.

The first managed delivery attempt advanced through a sound wait and received
`audio-delivery-only`. After supplying the real delivery token, the initial
fixture reached Roft's first-visit text and the scratch caller received
`explicit-text-wait-required`. The settled sample uses the existing
visited-Roft start as a separate controlled input. Neither failure changed the
product or bypassed a map program. The first native launch used the console
front end. Its `hello` PID identified the native child, so the receipt was
rejected before Use and the instance exited through Quit. The completing
samples own the native process directly.

## Vehicle and refuge contexts

**Confirmed** on the selected Late Search package with the production
`OpeningNewGameReader`, `GameSession`, and the existing field snapshot codec.
Use the four registered roles and the Stage B seeds 123 and 456. Bowie has
8 MP and pack `[199,0,4,0]`. The base flags are
`0,1,7,22,32,33,39,64,65,66,67,80,399,520`. Ketto samples add
`523,524,525`. Supply the recorded town and berth as controlled input.
For the berthed starts, build the Walking visit with
`ExplorationDispatcher.Initialize`, declare the saved berth with
`RaftRuntime.Declare`, and capture/restore through the settled field snapshot.
The preserved record is a disposable fixture. Boarding is an ordinary Move
after restore. [Known boarding tiles](../application/caravan-travel.md)

| Controlled start and action | Payment and settled result |
| --- | --- |
| Map72 (31,27) Down, Walking, berth Map69 (28,55), Ketto recorded. Use Wing. | MP 8 remained at payment and the pack became `[199,0,0,127]`. Returned to Map25 (12,11) Up and reset the raft to Map69 (42,15). South reached (12,12). |
| Map69 (27,55) Right, same Ketto record and berth. East boards the raft at (28,55). Use Wing. | Paid once in Raft mode. MP 8 and the old berth held through sound. Rebuilt Walking with sprite 0 and current slots 0–3 at Map25 (12,11) Up. The raft reset to Map69 (42,15). South reached (12,12). |
| Map69 (9,32) Up, berth Map69 (42,15), Hassan recorded. North boards the Caravan. Cast EGRESS. | Spell debit was 8 → 0 before entry recovery restored 8. Pack unchanged. Rebuilt Walking with sprite 0 and slots 0–3 at Map9 (8,9) Up. The raft reset to Map69 (28,55). South reached (8,10). |

Each trial emitted one `field-egress-paid` observation and rejected the old
revision with custody intact. The v6 field snapshot after stepping and its
ordinary restore kept the walking population, the paid or unchanged pack,
the recorded town and the new berth.

Additional checks use a Map66 (19,24) Down controlled field start.

| Context | Selected-package result |
| --- | --- |
| No F399, flags `0,32,80`, Map25 recorded | Returned to Map3 (56,3) Down. |
| F399 set, Map20 in the live register, no table row | Returned to Map20 (1,1) Up with the paid pack. With the same pose, Map1 and Map19 refused before payment. |
| F399 set, Map57 in the live register, no table row | Refused with `map-entry-position`, unchanged snapshot and zero observations. |
| F399/F640 set, Map3 live register, flags `0,32,74,80,399,507,622,624,640` | The requested pose (32,13) Up on effective Map4 was rejected with `map-entry-position` before payment. The engine test with an admitted Map4 pose covers the successful substitution. |
| F399/F640 set, Ketto live register | Settled at Map25 (12,11) Up with the default raft reset. |

Focused engine tests for OverworldAngelWing, FieldEgress, AngelWing, RaftTravel
and Caravan passed 59 cases with no skips. The local Release adapter and
private-admission builds passed. Earlier focused attempts caught a synthetic
Map4 fixture without view areas and then without a field-music binding. The
fixture uses the existing public test resources. The first managed Ketto run
returned correctly and the assumed West step stayed in place. The completing
trial took the ordinary South exit from the same pose.

### Native raft return

Build the adapter from the clean code commit
`5982e39db32062b345ea7883673e10c704ce1bc0` and use the
[direct-save launcher](../verification/debug-port.md#development-default) with the
disposable Map69 shore record above. The 1600×1000 unshown Windows desktop used
Godot 4.7.2 Mono, the Dummy audio driver and the pre-existing English Use page.
The held native Job root and `hello` matched PID 30172. The adapter MVID was
`7be39efe-4217-4869-a95f-7a3741419f39`. The deployed application and content
DLLs also matched their portable PDB CodeView IDs and the document checksums
for FieldEgress, ProgramRunner and PrivateFieldEgress.

Send `field right` from (27,55) and wait for Raft mode, sprite 61, at (28,55).
Use the existing Item menu sequence above for Bowie's third slot, then
confirm. The native flash sample still had Raft mode and berth (28,55),
with MP 8 and the paid pack `[199,0,0,127]`. Ordinary input resumed in Ketto
at (12,11) Up with sprite 0, rebuilt followers in slots 1–3, and the reset
Map69 (42,15) berth. `field down` settled at (12,12) with no field failure.
Ordinary Quit exited 0 and released the 4 GiB Job and listener. The instance
reported the existing two ObjectDB instances at exit. This is one controlled
native mounted boundary. Physical audio listening remains **Unknown**.
