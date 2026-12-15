# Magic Tunnel native interaction

**Confirmed for [#2939](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2939).**
English Talk and Simplified Chinese Item → Use each consumed the sole Arm from a
dead reserve and returned field control with Claude following. Talk without the
Arm left the party unchanged. These results apply to the unselected
[interaction candidate](../application/magic-tunnel-access.md#interaction-candidate).

## Reproduce

Use clean `bfd4b8be5c7cdb71aebf0ad522fc385d2b895447` and the
[controlled Debug workflow](../development-and-verification.md#locked-net-workflow).
An isolated archive of the tracked project used SDK 10.0.405, runtime 10.0.16
and Godot 4.7.2 Mono. The retained #2937 bundle had a 105,617,314-byte world
and 362,446-byte zh-CN catalog. Keep the registered opening and entry from
[selection.json](../content/metadata/selection.json). Override the eight gameplay
readers and `SF2_DISPLAY_CATALOG` with the matching bundle files as for the
[pipe check](magic-tunnel-scene-return.md#reproduce).

Prepare two disposable v6 seeds before launch. Use the New Game reader with
seeds 123 and 456 and the [preflight party](../application/magic-tunnel-access.md#talk-and-arm-preflight).
Use the two packs and F835 values in that table. Start directly on Map63 at
(21,26) Up with normal init and the Map63 base palette, as in
[MagicTunnelInteractionTests.Start](../../tests/Sf2.Remake.Engine.Tests/MagicTunnelInteractionTests.cs).
Service startup waits and sprite requests to settled input. Capture with
`CaptureFieldSnapshot` and write slot 1, sequence 1, Unix epoch using
[OpeningSaveJson](../../src/Sf2.Remake.Content/Persistence/OpeningSaveJson.cs).
Both paid routes read the same seed. No live edits or player saves were used.

Launch [debug_dev.py](../../tools/debug_dev.py) with `--save`, format-1
`--settings` selecting the language, instant text, `--resolution 1920x1080`,
a fresh port and run directory per row. Use the unshown desktop and Dummy audio.
Each [v2 hello](../verification/debug-port.md#verify-the-operating-connection)
matched the launcher PID and verified launch ID, with `exported=false` and the
deployed module ID `c001cef4-113a-4ac4-b641-efc045c13537`. Read state, host and
audio through the semantic client. The numbers below are sampled session revisions.

| Input | PID | First text | 446 first observed | Field input after closure |
| --- | ---: | ---: | ---: | ---: |
| en Talk, empty pack and F835 | 5304 | 4177 at 1333 | Absent | 1656 |
| en Talk, Arm | 11508 | 4179 at 704 | 1885 | 2996 |
| zh-CN Item → Use, Arm | 15348 | 4179 at 533 | 1772 | 2883 |

## Input and custody

- Talk used `field interact` facing the resident at (21,25). Without 117,
  4177 and 4178 had sprite 176 and no open portrait. The actor records, custody,
  flags and lists matched the start after dismissal and Down to (21,27).
  F835 stayed set. F29 and F61 stayed clear.
- For Use, send `field back`, Down twice and Confirm on 道具. Left selected
  弗雷亚 (ally 22, HP 0, reserve, third of three). Confirm opened the enabled
  使用道具 command. Confirm it and select 魔像之臂. The pack and selected row
  reported normal and selected icon 117 draws. At the final 确认 prompt the
  pack still held `[117,127,127,127]`. Confirm released the menu to
  `ItemEventContext`. Talk used `EntityEventContext`.
- By 4179 both paid routes showed four empty slots on 22. No other pack changed
  and the depot remained empty. F835 stayed clear. The field and member menus
  were hidden. Use `story confirm` at each reading boundary.

## Awakening and return

4179 had sprite 176 and no portrait. At 4180–4183 the resident had sprite 58
and portrait 29 was open. F29 stayed clear through 4183. At 446 the portrait
was closed. Both `fieldText.DisplayNames` projections identified member 29
and class 30. English displayed CLAUDE and GLM, Chinese 克劳德 and 魔像.
No text fallback appeared. Read the operands during `FieldTextWait`. The later
`DialogueWait` still shows the line but has no `fieldText` object.

At 446 F29 and F61 were set. Joined changed from `[0,7,22]` to `[0,7,22,29]`,
active remained `[0,7]` and reserve became `[22,29]`. At the reading prompt
slot 5 still had no leader. After confirmation both windows closed, the caller
cleared and the same visible entity 29 followed slot 4. Down reached (21,27).
Left twice, Up three times and Left once reached (18,24) on Talk. With six
more Left inputs on Use the player settled at (12,24), slot 4 at (16,24)
and Claude at (17,24). During catch-up at revision 3551 `menu open` returned
`action-unavailable` with field input available but `settledFieldEntry=false`.
At 3730 the [menu guard](../../game/src/Observation/DebugPortHost.cs) admitted Quit.

## Playback and limits

Both paid runs recorded two starts and finishes of command 78. Shrine (35)
stopped, MUSIC_JOIN (19) played during 446 and finished, then shrine playback
restarted before confirmation. The empty run kept shrine music without a join.
[Instant text](../godot/audio.md#accepted-fast-text-speech-policy) omitted
incremental speech. No session, presentation or playback error was observed.
All three system-menu quits exited 0 with a warning about two leaked ObjectDB
instances each. The owned Jobs closed and no listener remained.

These observations do not establish audibility, final pixels, physical device input,
natural travel from Moun, cold Continue or formal selection. The
[managed checks](../application/magic-tunnel-access.md#interaction-candidate)
own duplicate custody, full deployment, persistence and Battle00 coverage.
