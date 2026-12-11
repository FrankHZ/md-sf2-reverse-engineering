# Final campaign guidance observations

The [verification procedure](../verification/field-programs.md#final-campaign-guidance)
uses the registered Late Search pair and retained labyrinth predecessor. The
[guidance contract](../godot/objective-guidance.md#devils-head-through-the-final-tower)
owns the remake's disclosure choices.

## Managed behavior

**Confirmed in the remake:** Both maze layouts display the same objective and northern
landmark. An unarmed Map54 return reinstates the maze objective; a disclosed, still armed
Odd Eye retry appears at both connected refuges. F540 retires it and the ascent remains
stable at the Map54–56 crossing and the Map56–60 round trip. Creed's service hides the
panel and leaves the task unchanged on closing. A real Battle41 EGRESS pays 8 MP and
returns to the tower refuge with the Reaper task. F903 and F904 are clear in that start.

The final stair distinguishes F442/F492 and F443/F493. The admitted Galam aftermath
authorizes the Zeon goal with F542/F443 before F493. Field guidance is empty during actual
Zeon entry and battle. The older maze pair has ordinary control and a south return while
the north destination is unavailable. Its field panel offers no unavailable route.

Before Astral's acceptance, a resident's dialogue and an invitation refusal return to the
same Granseal task. A held invitation survives Cancel. The actual council hides the panel
and discloses the visit to Elis. That task persists on the way back to town and after the
Minister's first hint. His second hint supplies the bedside detail even without F981–983.
No and Cancel return ordinary exploration and retain the goal; Yes hides it. A separate
black-farewell start drives WitchEnd, actual Battle00 admission, battle input and the
connected terminal. The query stays empty throughout. The [existing ending owner](../application/battle00-terminal-design.md#caller-and-return-authority)
covers the credits and title handoffs.

The locked engine command passed 3,759 cases with 293 private cases skipped by input
selection. The Release adapter and PrivateAdmission built without warnings. Eight fresh
2 GiB Jobs with required private inputs ran 22 cases with no skips: four final tower,
four ending, four Force Sword, four late Galam, three Grans road, and one each for the
retained labyrinth, Battle39-outcome and Roft predecessors. The committed planner selected
engine, adapter and admission builds. All 14 new keys pass compiled `GameText.Valid` in
both PO catalogs with zero operands and matching English recovery.

## Short native readback

**Confirmed in the remake:** The registered Late Search content opened at ordinary Map20
(27,53) with F543 and F981–984 clear. The running adapter displayed an initial objective
with no detail. A north input reached Minister line 4012, with no field guidance key or
visible panel. Confirm completed the hint, set F984 and restored the panel with one
paragraph break and no trailing newline. A south input returned to (27,53) within the
same session and kept the exact guidance text. Both locales reached their own rendering
with no source-line fallback or presentation failure.

| Locale | Hello PID | Initial objective | Objective and detail after the hint |
| --- | ---: | --- | --- |
| English | 7872 | See how Granseal is faring. | Visit Elis in the royal chamber. / The Minister suggested a kiss. |
| Simplified Chinese | 5664 | 看看格兰希尔近况如何。 | 去王室寝宫探望艾莉丝。 / 大臣建议亲吻艾莉丝。 |

Both Debug launches reported protocol 2 and module `2787d0e6-87fb-4b6a-a442-53a60037a673`.
That matches the adapter PE from clean commit `021ebe5e040831b8157d72bf8fb625d9afc449aa`,
tree `05f11ec512cdd17c65e8c40a4fd38a5bfbbaea72`. The adapter PE CodeView and portable PDB
match at `d416404e-4d02-4c1e-bb4a-f15493f49903`; the Content PDB matches at
`81a4a4e6-d724-4eda-afd3-c83ad0158c50`. Both assemblies report that source revision.
The serial 4 GiB native Jobs exited normally. English logged the Godot ObjectDB warning
for two instances at exit; the Simplified Chinese log had no warning. No frames were
captured. The observation exercised controlled chamber walking and the hint, with the
existing guidance preference and layout checks covered by the prior slice.

## Retained failures and limits

The first engine build stopped at CS0246 on the missing test namespace. The first
private pass exposed two invalid test starts: an armed Map54 start entered the real
repeat before walking and a castle start used an unwalkable tile. The ending filter
also matched an unrelated predecessor test whose input was unset. The corrected cases
use an armed completed Map28 visit, an unarmed Map54 walking start, the accepted castle
landing and the fully qualified ending class filter. The initial catalog adapter script
misparsed CRLF PO lines and passed a wrapped PowerShell value to reflection. The corrected
readback uses actual lines and string/int arguments. The first import launcher stopped
before Godot on a reserved PowerShell variable name. The successful import's generated
UID files and semantically unchanged import metadata were kept outside the tracked diff.

**Unknown:** Natural victories across the final encounters, inherited-save continuity to
the ending, and native coverage of the entire ending and Battle00 on this build.
The [campaign boundary](../application/remaining-campaign-risk-baseline.md) retains the
broader acceptance limits.
