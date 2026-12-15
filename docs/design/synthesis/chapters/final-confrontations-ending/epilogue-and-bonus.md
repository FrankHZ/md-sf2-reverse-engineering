# Who can wake Elis?

[Two years after the sealing](chapter-overview.md#t10-who-makes-it-home),
everyone has an opinion about who should kiss Elis. Even after the king
asks Bowie to do it, **you can still walk away**.

- [In Granseal](#t11-is-it-time-to-see-the-king), decide when to go with Astral.
- [At the bedside](#t14-what-if-you-say-no), decide whether to kiss Elis. This is your last chance to keep exploring.
- [After the credits](#t16-when-does-the-game-record-completion), wait at the jewels for one more fight. [Fight or withdraw](#t18-where-will-a-retreat-take-you) knowing what each costs and where it leaves you.

## T11. Is it time to see the king?

A woman says the color is coming back to Elis’s cheeks. A worker thinks she
might wake today. Elsewhere you hear how Galam and Pacalon helped rebuild
Granseal and how Galam has put up a statue to Lemon. Even the guard wonders
why he’s still on duty. Head west and he has an answer. Astral wants Bowie
to stay in town today.

You can take your time with the news or **go straight to Astral** near the
students. He asks you to see the king. Say No or cancel and you can walk
away and ask again. Say Yes and he gathers the students and leads them
to the castle. You’ve agreed to an audience. You haven’t promised a kiss.

## T12. Who gets to choose?

Astral tells the court it took two years for the poison to leave Elis.
Now they can try Mitula’s remedy. Peter nominates Bowie. Jaha wants the
chance himself. If May has joined, she speaks up for Bowie. Even without
her, the question goes to Sarah. She reluctantly agrees and leaves.
Kazin follows to comfort her. Astral admits he was worried about hurting
Sarah and Jaha. He names Bowie and the king asks him to wake Elis.

You don’t get a vote. When you can move again, **talk to Peter**. He’s already
urging you upstairs. Sarah and Kazin have left the room but keep their
places in the party. Go south to town and Astral can escort you back.
You can even decline this time. Your earlier acceptance stands and the
court won’t debate the choice again.

## T13. What does the Minister need you to hear?

Take the royal stairs, then the stairs at (25,35) to reach the bedroom.
If you meet the Minister before the audience, he sends you to Astral.
Afterwards he hopes you and Elis will rule together. You can hear that
wish in conversation and again as you pass him. **That first reminder
requires the audience.** A few steps away at (27,52) he asks you to kiss
her. This second reminder can come without the first or even the
council. Each plays just once, even if you go downstairs and return.

Talk to Elis and you hear her sleeping. Search her spot and you learn
she’s sleeping quietly. Neither wakes her. To get the question, **step
north from (19,53) to the space immediately west of her**. The music
fades and Bowie shivers.

## T14. What if you say No?

The question is whether to kiss Elis. **Yes is already selected.**
Choose No or press B and the town music returns. You can leave the room,
or just step south and back north to be asked again. You don’t have to
hear either reminder to say Yes. Hearing both doesn’t oblige you to.

Say Yes and Bowie moves in. The kiss picture fills in, the room darkens
and the picture fades away. There’s no further walk around Granseal.
Your next chance to direct Bowie comes in battle.

## T15. Did it work?

First come the credits. As the staff names scroll, portraits appear in the
order of the party roster. Everyone who joined gets a turn, even a fallen
reserve. Both the names and the portraits must finish.

Back at the castle, Bowie greets the court, then **Elis walks in**.
The two stand together as the king, Astral and the Minister jump for joy.
Their friends file in and jump twice in farewell.
That’s the answer to the question at the bedside. No one says a word.

## T16. When does the game record completion?

The forest witch tells you that you’ve freed her. The screen turns white.
**The game marks completion here**, before she appears in her restored
form and thanks Bowie by name. You can finish the story without winning
the hidden battle. You haven’t made a new save to Continue from.

The jewels fall. **Stay on the final jewel screen** through the long
pause after the music fades. Allow roughly three minutes at 60 updates a
second for that wait alone. Acknowledge the extra announcement. The
screen goes black and the game calls up Battle00. Walking into the
Magic Tunnel on your travels won’t supply that invitation.

## T17. Why is the battle still going after Zeon falls?

You bring your party into a fight with ten bosses and two Prism Flowers.
Keep Bowie alive. In the tower, beating Zeon could clear the field.
Here, **even one surviving flower on the field can keep you fighting**.
The western flower fires east and the eastern one fires west. Account
for both as you move up the board.

## T18. Where will a retreat take you?

You can’t suspend this battle. If you want out, wait for a turn when
you can act and confirm Egress or use an Angel Wing. Cancelling the
target or coming up short on MP leaves you in the fight.

| Result | What happens before you leave |
| --- | --- |
| Victory | Clear the field with Bowie alive. The first win gives a closing message and records the battle as won. |
| Defeat | If Bowie falls, even alongside the last enemy, his HP refills and you keep half your gold, rounded down. |
| Retreat | Spend 8 MP on Egress or consume the Wing. Keep your gold. Neither retreat nor defeat earns a win. |

All three end the visit. **The original restarts** even if it calculated
a church return point. None of these results writes an ordinary save.
What survives power loss and what appears after reset are **Unknown**.
**The remake offers Return to title or Quit** with the normal startup
profile. Continue from the title loads an existing save, with no progress
from this fight added to it.

## Look up an event

**Confirmed** local rules from the [USA research](../../../../research/story-content-coverage.md#epilogue-credits-and-the-hidden-battle) at SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`. The itinerary is **Inferred**.
Whether you can bypass the guard, the council or both hints in ordinary play
remains **Unknown**, as does the timing on original hardware.

| Event | USA conditions and results | Evidence |
| --- | --- | --- |
| [T11](#t11-is-it-time-to-see-the-king) | With `F640` clear, `F543` (Battle43 won) selects the epilogue on `Map3`. The guard’s `X2` event moves him, leaving the `X0` exit rule intact. `Y1 → Map19 (26,30)` has no invitation check. Yes sets `F981` before the escort, even on repeat. No and B leave it alone. | [News](../../../../research/chapters/final-confrontations-ending/granseal-epilogue-and-castle-admission.md#what-the-residents-say) · [Exits](../../../../research/chapters/final-confrontations-ending/granseal-epilogue-and-castle-admission.md#west-side-restriction-and-all-nine-warp-rows) · [Escort](../../../../research/chapters/final-confrontations-ending/granseal-epilogue-and-castle-admission.md#astrals-choice-and-complete-escort) |
| [T12](#t12-who-gets-to-choose) | `Map19` runs the council with `F981` set and `F982` clear. `F8` controls May’s line. Only after the scene returns does `F982` change conversations on the current cast. The next castle entry replaces 20 actor declarations with 18, omitting Sarah and Kazin. | [Council](../../../../research/chapters/final-confrontations-ending/granseal-royal-council-and-chamber-admission.md#admission-and-actor-continuity) · [Choice](../../../../research/chapters/final-confrontations-ending/granseal-royal-council-and-chamber-admission.md#dialogue-speakers-and-cursor) · [Revisit](../../../../research/chapters/final-confrontations-ending/granseal-royal-council-and-chamber-admission.md#returned-world-and-repeat-interactions) |
| [T13](#t13-what-does-the-minister-need-you-to-hear) | `(23,3) → Map20 (23,37)` has no council check. `F543` selects the bedroom events. `(25,35) ↔ (25,50)` keeps the cast and hints. `F982` moves the Minister and permits the `X26` reminder if `F983` is clear. `(27,52)` checks only `F984`. Each sets its own flag after speaking. | [Stairs](../../../../research/chapters/final-confrontations-ending/granseal-royal-council-and-chamber-admission.md#shared-exits-and-ordinary-chamber-admission) · [Search](../../../../research/chapters/final-confrontations-ending/granseal-chamber-interactions-and-ending-kiss.md#conversations-wrapper-and-searches) · [Hints](../../../../research/chapters/final-confrontations-ending/granseal-chamber-interactions-and-ending-kiss.md#zone-admission-flags-and-complete-choice-route) |
| [T14](#t14-what-if-you-say-no) | Search `(20,52)` gives `4060`. The step at `(19,52)` asks `4014` without testing `F981–984`. Like Astral’s invitation, it reads the answer directly and leaves `F89` alone. No awakening or marriage flag follows the picture. | [Answer](../../../../research/chapters/final-confrontations-ending/granseal-chamber-interactions-and-ending-kiss.md#zone-admission-flags-and-complete-choice-route) · [Picture](../../../../research/chapters/final-confrontations-ending/granseal-chamber-interactions-and-ending-kiss.md#kiss-service-resourcewindow-interface-and-return) |
| [T15](#t15-did-it-work) | Credits follow the picture’s removal and scan joined IDs `0–29`. No local skip. The silent `Map20` finale uses its own cast before `WitchEnd`. | [Roll](../../../../research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#credits-entry-portraits-and-completion) · [Court](../../../../research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#complete-castle-finale-choreography) |
| [T16](#t16-when-does-the-game-record-completion) | Between `238` and `239`, `EndGame` sets SRAM `SAVE_FLAGS` bit 7, retaining slot bits 0 and 1. No slot copy. Configuration can also change this bit. The jewel wait requests `10,800` vertical interrupts without polling input, followed by `465` and its own `W1` wait. | [Write](../../../../research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#witchend-text-and-completion-storage) · [Wait](../../../../research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#restored-witch-falling-jewels-and-final-jewel-screen) |
| [T17](#t17-why-is-the-battle-still-going-after-zeon-falls) | Ordinary `Map63` entrances don’t set `F400`. A scan with it set can still select Battle00 at any position. `EndGame` sets it explicitly. Existing `F500` clears `F400` on selection but keeps this match. Fresh entry assumes `F88` clear. Only the ending caller establishes the reset below. | [Tunnel](../../../../research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#entrances-four-exits-and-battle-admission) · [Entry](../../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md#endgame-caller-flags-and-two-entry-paths) · [Flowers](../../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md#the-two-flower-lasers) |
| [T18](#t18-where-will-a-retreat-take-you) | `F450` marks the empty opening. No leader sweep. Count enemies with nonnegative X and nonzero HP. Victory skips `466` if `F500` is set, then clears `F400` and sets `F500` either way. Loss and escape clear `F400` only with `F500` set. Suspend returns to the menu before `F88` or save. Every normal return jumps via `p_Start`. | [Hooks](../../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md#actual-hook-tables-and-zero-values) · [Returns](../../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md#outcomes-escape-and-the-actual-reset-return) |

## What did the remake demonstrate?

[Modern guidance](../../../../../remake/docs/godot/objective-guidance.md#granseal-the-royal-council-and-the-bedside-choice) moves from town news to seeing the king, then to visiting Elis.
It mentions the kiss only after the second hint and when the choice is
available. Refusal keeps the visit as your goal. Yes ends field guidance.

The [campaign trace](../../../../../remake/docs/capability-status.md#campaign-feature-trace) and [flag index](../../../../../remake/docs/content/campaign-flags-late-campaign.md#granseal-epilogue) cover separate controlled starts.
A continuous bedside-to-title run after the fix and natural completion
from a new game remain **Unknown**.

| Event | Start and observation | Evidence |
| --- | --- | --- |
| [T11–12](#t11-is-it-time-to-see-the-king) | From `Map3 (42,10)` a native visit declined, accepted and walked south after the council. Separate managed visits checked the guard, Cancel, May’s absence, Astral’s new reply and the rebuilt court. | [Town](../../../../../remake/docs/application/ending-granseal-return.md#granseal-residents-and-the-castle-invitation) · [Hall](../../../../../remake/docs/application/ending-granseal-return.md#the-royal-council) · [Visit](../../../../../remake/docs/evidence/mid-late-showcase-e2e.md#council) |
| [T13–14](#t13-what-does-the-minister-need-you-to-hear) | Local stair and chamber starts covered both returns, independent hints and Talk. From `(19,53)` No and Cancel allowed another approach. A native visit showed the picture. The west tower exit to `Map21` remains open for verification. | [Chamber](../../../../../remake/docs/application/ending-granseal-return.md#exploring-the-royal-chamber) · [Bedside](../../../../../remake/docs/application/ending-granseal-return.md#the-bedside-choice-and-picture) · [Choice](../../../../../remake/docs/application/ending-kiss-design.md#from-the-step-to-the-branch) |
| [T15–16](#t15-did-it-work) | In a managed session, Yes at the bedside led through the credits, castle and farewell to the bonus request. At the white screen the remake waits for confirmation of a separate profile marker. A fresh store read confirmed it with slot bytes unchanged. Explicit file mode has no destination for it. | [Credits](../../../../../remake/docs/application/ending-credits-design.md#verified-remake-boundary) · [Castle](../../../../../remake/docs/application/ending-castle-finale.md#source-and-managed-behavior) · [Witch](../../../../../remake/docs/application/ending-witch-design.md#verified-remake-boundary) |
| [T14–17](#t14-what-if-you-say-no) | **Long visit on `d1a32b4d` failed.** No then Yes reached `465` with completion recorded, then a missing `entity-0` blocked battle entry. **Separate check on `e733f3c6` passed.** Starting at the castle Piano cue with music history, the corrected handoff released field music, reached Battle00 and accepted Left and Confirm. The check stopped at the action menu. Uninterrupted Piano playback was outside this check. | [#2859](../../../../../remake/docs/evidence/mid-late-showcase-e2e.md#bedside-and-witch) · [#2863](../../../../../remake/docs/evidence/ending-castle-music.md#farewell-to-battle00) |
| [T17–18](#t17-why-is-the-battle-still-going-after-zeon-falls) | The remake rejects ordinary tunnel entry with `F400` even with `F500`. A standalone fight returned control after a flower shot. Separate managed fights from the farewell covered victory, defeat and both paid exits. In another native visit Suspend was refused, Egress led to Return to title and Continue restored the unchanged primary on `Map3` in the same process. | [Tunnel](../../../../../remake/docs/application/magic-tunnel-access.md#decision-for-the-next-managed-candidate) · [Standalone](../../../../../remake/docs/application/battle00-bonus.md#player-input) · [Returns](../../../../../remake/docs/application/battle00-terminal-design.md#connected-verification) |
