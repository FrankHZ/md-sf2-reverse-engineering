# Battle13 and Polca’s raft

This chapter continues the [Dark Caves and Bedoe campaign](dark-caves-bedoe.md) from the same party’s eastern Polca save. High rigor applies to the state carried across battle return, story choices, map entry and Save/Continue. The playable boundary is the first ordinary water step after boarding.

## Historical play records

The original prepared checkout used the commands below with **Continue**, slot 1, and separate English and Chinese slots. These are historical save recipes. Use the controlled campaign start below for current Battle13 verification.

| Command | Starting position and controls |
| --- | --- |
| `./local/issue1738/play.ps1 zh-CN Battle13` | Map13 (30,6), facing west. Walk six cells west and advance the confrontation. Defeat the enemy leader while keeping Bowie alive. |
| `./local/issue1738/play.ps1 en Return` | Map13 (16,12), after the victory. Enter the mayor’s house and speak to him four times. Leave south and answer Peter. Refusing the first request leads to Oddler’s own appeal farther south. |
| `./local/issue1738/play.ps1 zh-CN Raft` | Map72 (43,47), after Luke joins. Press Down once and let the party finish boarding. Press Down again to reach (43,49). |

Each language and entry used a separate player namespace. The retained raft and Battle13 checks used ordinary Continue and keyboard events. The raft check sampled the main scene before input, after boarding and after the first water step.

## Battle13 return audio check

Use the current four-role selection and the ordinary Debug host's controlled campaign start. The
supplied party is initialized by the campaign reader. F710 and F799 select the return from Bedoe,
and F715, F413 and F513 are clear before the first confrontation. [Preparing a progression start](../verification/debug-port.md#preparing-a-progression-start)

```json
{
  "formatVersion": 1,
  "controlledBoundary": "Polca eastern road before the first Battle13 admission after Bedoe",
  "start": {
    "map": "map-13",
    "player": "entity-0",
    "position": {"x": 30, "y": 6},
    "facing": 3,
    "speed": 32,
    "textSettings": {"messageSpeed": 3, "mouthControl": 0, "viewSpeed": 0},
    "flags": [0,1,2,3,4,5,6,7,8,32,33,34,35,36,37,38,39,40,67,80,
      501,502,503,504,505,506,507,508,509,510,511,512,
      700,701,702,703,705,706,707,708,709,710,711,712,713,714,719,720,721,722,799]
  }
}
```

Set the isolated launch preferences to format 1, `debugAutoVictory: true`, `musicVolume: 30`, and
`textMode: "instant"`. Load the worktree configuration and use a fresh external run directory.

```powershell
. ./local/private-inputs.ps1
uv run --locked python -B remake/tools/debug_dev.py --port 42495 --run-dir $Run `
  --campaign-field $Start --settings $Preferences --selection remake/docs/content/metadata/selection.json
```

Walk six steps Left and acknowledge the confrontation and Gerhalt's recruitment. The automatic
victory runs at the first eligible battle input. Sample `observe audio` and `observe state` through
the opening of `abcs-battle13`, text 2495 and its return to field input at (16,12). Compare two
playback positions after return. Walk Right six, Up five, Left five, Up three, Left twice and Up
to face mayor137. Talk four times, acknowledging each script. After the grant, leave at (17,7),
walk right to x22 and south to y11, then accept Oddler's request. [Debug commands](../verification/debug-port.md#wire-contract-version-2)

**Confirmed in the remake.** The `a512d984` baseline selected Town at the start of the outcome
program, issued the fade, and stopped the player at −60 dB. The authored Town request retained
the logical generation but issued no native start. Playback remained at 0 s during text 2495,
on return and through the mayor and Oddler scenes. In the repaired run, the authored request
started Town once after the fade. At field return the position advanced from 15.61 to 15.98 s
with 0 dB player gain, an unmuted Music bus at −10.46 dB, and completed fade state cleared.
The field theme kept the same logical generation from text 2495. [Audio fade and playback ownership](../godot/audio.md#sound-fade-request-and-effect-lifetime)

Both runs returned to (16,12) with F513 and F75 set, F413 clear and the same gold. The mayor
awarded the berth at Map72 (43,48). After accepting Oddler, F68 and F716–F718 were set and F75
was clear. In the repaired run Town continued throughout those scenes, and Right advanced the
party from (22,10) to (23,10) at field input. Both sessions exited through ordinary Quit.
The repaired run retained a two-instance ObjectDB exit warning. Human listening remains **Unknown**.

## Observed in the remake

- **Confirmed** — The starting party carried 7,413 gold, with Chester and Slade dead. Defeat restored Bowie and returned to Bedoe (27,35) Up with 4,761 gold after earnings and halving. F413 remained set, with F513, F75, F716 and F64 clear.
- **Confirmed** — The winning party returned to Polca (16,12) Down with 9,753 gold. F413 cleared, F513 and Luke’s follower flag F75 were set, and neither the raft berth nor F64 or Luke’s membership was present. The first three conversations with mayor137 advanced his temporary flags. Returning from the fourth conversation set F716, F64 and the stored berth on Map72 (43,48).
- **Confirmed** — The Chinese route accepted the first Oddler request. An English replay refused the first and second requests. The second refusal played the longer appeal before the shared conclusion. At the first refusal F75 remained set. On departure F68, F717 and F718 were set and F75 was clear. Luke joined during Map72 init. His join committed F10 and F42 before the final exit line, movement, hide and F416. The immediate join projection still listed Luke in reserve. Save/Continue rebuilds the force lists from the stored membership and active flags. The save retains the eleven actor records including Luke’s level, HP, equipped middle sword and the party’s existing casualties.
- **Confirmed** — Luke’s scene returned control at (45,47). From (44,47), Down toward a different water cell left the player on foot. From (43,47), Down aligned with physical slot 31 at (43,48). After boarding, the player displayed raft sprite 61 and mode 2. The next Down reached (43,49) at player input with the same party resources, gold and step counter. The stored berth stayed at (43,48). The separate raft actor and listed followers moved off-map. Mode 1 belongs to the Caravan.
- **Unknown** — Hardware-exact animation, sound timing and human play feel. The field save offered at the berth covers walking before boarding. Disembarkation, cross-map navigation, Battle14, Kraken and later Caravan travel are outside this chapter.

## Save and Continue

The SF2 field savepoint policy rebuilds the walking party and parked raft, then checks the same
southward move used during play. The restored layout must offer the water boarding event and
physical slot 31 must align with the move. This check uses the rebuilt position and leaves the
party's stored facing intact. Other field recipes can carry a berth on another map.

A v2 battle save carries an optional `data.story.raft` object with `map`, `x` and `y`. Continue
restores the recorded berth. On field return, the existing map loader places slot 31 when the
destination matches and F64 is set. An older v2 with no berth still loads. F64 alone preserves the
acquisition flag and leaves the berth unknown.

**Confirmed** — With the [audit's private samples](../evidence/polca-raft-engine-save-audit.md),
restoring `before-raft` and submitting two ordinary Down commands reached raft mode at (43,48)
and field input at (43,49). Re-encoding the same field save with a missing berth, Map13, the
player's land tile, the unaligned water tile (43,49), or y=64 produced `save-raft-berth` in all
five cases. The Map13 victory recipe accepted a carried Map72 berth. The historical Battle01
v2 continued without one.

For the battle comparison, use the audit's controlled Battle13 Movement input and repeat its
capture with F64, once with the Map72 berth and once without. Write the v2 envelope to a file,
read it with `OpeningSaveJson.ReadRecord`, restore via `SaveRecordRestore.Restore`, and recapture
with the same header. Both records reproduced their bytes. To observe the entity on the return
map, use the same comparison on a controlled, already-completed Battle08 with its Map72 return
and F416 set. Submitting `DebugWinBattle` after Continue reached field input with F64 in both
cases. Only the record carrying (43,48) produced slot 31 there. The ordinary attack-to-victory
return is also covered with a different parked map and coordinates in
[BattleSaveReturnTests](../../tests/Sf2.Remake.Engine.Tests/BattleSaveReturnTests.cs).

## Source and preparation

The original predicates and script operands come from the [Battle13 outcome and mayor](../../../docs/research/chapters/eastern-parmecia/battle13-outcomes-through-polca-raft-grant.md), [Oddler choices](../../../docs/research/chapters/eastern-parmecia/polca-oddler-choice-and-following.md), [Luke’s departure](../../../docs/research/chapters/eastern-parmecia/polca-departure-through-luke-recruitment.md) and [raft controller](../../../docs/research/chapters/southern-travel-creed/polca-raft-boarding-through-south-parmecia-entry.md) owners. The private world uses the pinned US ROM and disassembly identified there. The campaign selection admits the F513 setup, Battle13 aftermath and Bedoe egress, Luke’s starting growth, and the source mayor and departure programs. The field controller compares adjacent physical destinations before running the boarding actions. Riding uses the active area, current working-layout water mask and current physical obstructions.

Reuse the predecessor’s encounter inputs and reviewed audio, then run the chapter’s local preparation and English/Chinese review commands in `local/issue1738/HANDOFF.md`. The three private save files originate from the ordinary game save UI. Regenerate the selected world and catalogs with the tracked producers and campaign selection. Private saves, images, audio, source text, generated packages and input receipts stay local.
