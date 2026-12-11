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
