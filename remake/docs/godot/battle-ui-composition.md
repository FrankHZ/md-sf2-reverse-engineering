# Battle UI composition

[Issue #2064](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2064) accepted the
**High** rigor design. Several presenters consumed the same battle decision independently, and
misrouted input could commit an action. [Issue #2079](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2079)
implements phase visibility, board marks, decision layout and geometry-only close-up resize.
[Issue #2080](#fresh-target-input-and-direct-stay) delivers fresh target navigation and direct Stay.
[Issue #2090](#vertical-battle-main-2090) restores the vertical Main command list.
The [feature trace](battle-interaction-baseline.md#one-player-decision-from-entry-through-return)
records current behavior. [#1456](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1456)
owns the player's review of the composed experience.

## Scope agreement

Use the mounted battle presenters and existing canvas, input, movement, action, transaction and
save contracts. The session publishes the active phase, and the battle presenter owns the local
command focus and decision projection. The map owns spatial marks. Command controls measure their
hit rectangles, and inspection owns its read-only local focus. Short controlled input routes supply
native acceptance. The implementation handoff tracks the delivered inspection movement, roster,
spell descriptions and the deferred current-round display. Original-game evidence and
intentional remake features retain their separate provenance.

**Confirmed, pre-#2079 remake source.** The acting bracket, target cursor or rectangle and
inspection cursor had independent lifetimes. Main and the child lists could paint action reach
while the acting bracket was still visible. Inspection subpages retained a visible board cursor.
The origin of each line in the [player report](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1616#issuecomment-7085667332)
remains **Unknown**.

## Phase, focus and return

Host cover has precedence for input. Next come authoritative continuation, outcome and failure
states, then the active inspection page, then the live player selection and command page. Player
preview/undo delivery belongs to Movement until it completes. `TargetChoice` and `CommitReady`
share the same target page. Only a legal control or presentation state can supply its corresponding focus. Derive this
on transitions and refreshes, including refusal, settings, resize, restoration and battle exit.
Visibility and hit testing change together.

| Phase | Sole primary focus | Allowed support | Input and exit |
| --- | --- | --- | --- |
| Battle entry, round program or appearance | Current scene, or the current message when it needs acknowledgement | Board and authored motion when delivery owns them | Existing continuation. Decision cards, command hints and board selection marks are hidden. |
| Enemy action, close-up, field notice/death, result or battle exit | Actual delivered action or current message/return prompt | Playback cards for the actual participants, message reader, board only when owned by the continuation | Existing completion token and acknowledgement. All decision surfaces and board marks retire. Rebuild from live control after delivery. Field return uses field chrome. A failure shows once at its owning view. |
| Host Menu, Save, Speed or recovery cover | Host/modal's current choice or reader | Only the permitted covered backdrop | Suspend battle gestures, holds and pacing using existing ownership. Restore the same eligible caller, with its current layout and fresh input after release. A resize while covered may recompute geometry. |

See [Movement and the command pages](#movement-preview-and-undo) and
[read-only inspection](#read-only-inspection-and-the-member-view) for decision-specific focus,
availability and returns.

### Decision and inspection reading sizes (#2457)

Use the [fixed reading roles](ui-design-language.md#fixed-reading-sizes) for command captions,
cards, map and unit data, descriptions and mapped instructions. The [reading-size method](../verification/battle-ui.md#reading-sizes)
and [retained #2560 observations](../evidence/development-verification-records.md#battle-decision-reading-size-observations-2457)
cover the decision and inspection callers.

### Battle entry and round programs

**Callers / entry.** Field interaction or transition can start a connected encounter.
A directly admitted battle or restored turn enters at its published phase. A field-owned
before/load/start program keeps the field reader until the battle mount and takeover.
Once mounted, a round or region program uses the battle story reader. A committed
appearance uses its own delivery before the queue releases a turn.

**Regions & fields.** The current stage supplies the board or staged field scene, dialogue
and eligible choices, or the appearance name/notice and its motion. Command cards and
selection marks stay hidden while the continuation owns the board.

**Actions**

| Input or transition | Condition and result | Return |
| --- | --- | --- |
| Read and Confirm | The current program presents a text wait. Follow [shared reveal and pagination](presentation.md#reading-and-pagination) and acknowledge the completed page sequence. | The current program advances to its next wait, mount, or turn. |
| Choose an answer | A field-owned program exposes a [shared Yes/No choice](presentation.md#scripted-yesno-choice). The mounted round reader offers text acknowledgement. | The selected branch retains program ownership. |
| Skip | The current dialogue offers [scripted Skip](presentation.md#scripted-skip-and-input-handoff). | Continue the eligible segment and release the input before the next owner accepts an action. |
| Wait | Camera travel, a timed program step or an appearance owns delivery. | Its completion advances the continuation. The first legal turn restores Movement or runs the automatic actor. |

**States.** Before-battle is a program phase with no independent deployment or equipment
page. A mounted round text wait offers reading input; appearance motion and notices advance
automatically. Host cover follows the [battle caller rules](host-ui.md#settings-applied-during-battle).

**Status & evidence.** Implemented on admitted routes. **Confirmed**, bounded authored
mount, dialogue, appearance and usable control. [Entry and round method](../verification/battle-ui.md#entry-round-and-appearance)
· [Lifecycle records](../evidence/development-verification-records.md#ordinary-host-lifecycle-observation).

### Action playback

**Callers / entry.** A committed Attack, Item Use, spell, or automatic action enters the
scene for its actual participants. [Command and target selection](#target-selection-and-commitment)
owns the input and cancellation before commitment.

**Regions & fields.** Full close-up owns the art canvas, current reader and live participant
cards. Ally/enemy opens ally upper right and enemy lower left, with space for the reader.
Friendly healing switches from caster upper right to the other ally upper left at the
actual switch and back to the caster when delivery does. Self-healing keeps one card.
Multi-target actions switch to the real reaction target; card HP and MP follow published
state. The board and command chrome retire for the full close-up.

**Actions**

| Input or transition | Condition and result | Return |
| --- | --- | --- |
| Confirm | A visible action or result requests acknowledgement. Finish reveal and overflow pages before acknowledging the current wait. | Continue the committed action to its next effect, recipient, message or handoff. |
| Wait or Confirm at timed healing | The reader advertises the timed-input operation. Each fresh Wait consumes a step; Confirm takes the eligible read/advance path. | The same healing continuation consumes the input. |
| Automatic delivery | Motion, sound fade, timed notice or a suppressed message owns the current token. | Advance on the current completion. Player Back does not undo a committed action. |

**States.** A support action may show a quiet backdrop and the actual reason or recipient.
An admitted ineffective physical reaction reads as ineffective and omits damaging recoil.
Host cover suspends the active wait. Resizing under cover lays out the existing art, cards and
reader again. Returning requires fresh input at the same wait.
In close-ups, when Speed suppresses optional messages, only ordinary noncritical physical damage text
and gold text auto-acknowledge their exact waits. The other messages and effects keep
their input and delivery. [Battle Speed](host-ui.md#battle-speed) ·
[Message eligibility](battle-scenes.md#selective-hitcoin-message-delivery-1650).

**Status & evidence.** Implemented on admitted content. **Confirmed**, bounded physical,
recovery and multi-target presentation. Specific natural enemy actions and physical-device
and human review remain **Unknown**. [Playback methods](../verification/battle-ui.md#action-playback-observations)
· [Playback records](../evidence/development-verification-records.md#production-playback-and-result-observations).

### Battle close-up comparison

**Design Preview only (#3017).** Compare [Window, Full screen and Off](../../game/probes/previews/README.md#battle-close-up-comparison)
from the same authored start. Switching restarts the sample so each mode gets the same
participants, positions and seeds. Keep the existing On → full screen and Off → map
preference in ordinary play. Any change of default or migration needs human review.

**Recommended first layout.** Center the 672×337 frame 32 logical pixels from the top.
It leaves 32 pixels to either 560-wide card column at 1920×1080 and keeps the combatants
below the effect. The 640×305 interior shows the complete 256×122 public spell diagram
at 2.5× logical scale, about half its full-screen width at 1080p. The frame covers 10.9%
of that canvas and overlaps 19.1% of this small board before cards and reader. A fixed
location keeps the diagram still as recipients change. It can cover upper cells.

**Layers and return.** The existing clipped scene contains the backdrop, flashes and
effect with a mouse-transparent theme frame. Keep the board at normal brightness and
let the same battle UI place cards, reader and input hints at their usual reading sizes.
The visible board has no decision during playback. The same player, audio calls and
wait tokens retire the close-up, deliver field events and restore the live turn.
Off uses [map feedback](#map-feedback-with-animations-off-2510).
[Bounded check and limits](../verification/battle-ui.md#battle-close-up-comparison).

### Battle animations setting (#2439)

**Callers / entry.** The [host preference](host-ui.md#battle-animations) is selected when a
new action starts. The same selection lasts through target switches, chained strikes,
counters and the scene's return.

**Regions & fields.** With Battle animations Off, the battlefield, live participant cards
and any required reader stay visible. The action skips close-up art, slides and music transitions.
Battlefield music continues and result sounds use the battle-effects bus.

**Actions.** Apply or cancel the setting through the [host](host-ui.md#settings-applied-during-battle).
During playback use the eligible inputs below. Finite notices keep their reading time.
Board movement, field death, after-turn delivery and story keep their own owners.

**Status & evidence.** Implemented. **Confirmed**, bounded paired actions, cold preference,
connected outcome, counter, timed healing and status. [Animation setting method](../verification/battle-ui.md#battle-animation-settings)
· [Results and failures](../evidence/development-verification-records.md#battle-animation-setting-observations-2439).

### Map feedback with animations Off (#2510)

**Compact playback.** Keep the combatants in view. On each HP reaction, the affected
unit gets a short pair of inward marks and a dark-outlined, body-size number. Warm `−12`
means damage and cool `+8` means HP recovery. Hold close to the unit, lift slightly and fade
over 0.7 seconds total at normal speed. Reduced Flash holds the marks and number steady.
No screen flash, actor movement or new audio. One result at a time costs a little time on
area spells but keeps adjacent targets, repeated strikes and counters unambiguous.

Use the first presentation of each compact `Reaction` token, after
[`ApplyReaction`](../../src/Sf2.Remake.Application/Runtime/Battles/BattleSceneContinuation.cs).
Read the current recipient's battle cell and the result reader's `Amount` there. A lethal hit
keeps the reported damage, healing uses the capped recovery, and a numeric zero stays zero.
Keep the cell through knockout. Reproject it with the camera in the scaled battle UI, leave
room for the cards and Menu, and move the number below or beside a crowded unit.
A short line points back to a cell under Menu. The native Label handles text and scaling.
The two small drawn marks need the projected cell edges, independent of the label width.
Host cover freezes the beat. Reflow and repeated presentation cannot start another beat.

| Delivery | Reading and input |
| --- | --- |
| Ordinary attack, restorative item, HP result and knockout | Let the map number and participant cards tell the story. Finish the reaction before retiring its numeric line. Speed can suppress eligible text independently of the mark. |
| Timed HEAL | Keep the cast reader and fresh Wait/Confirm. Run the recovery work on its existing clock and acknowledge the numeric result at the first eligible input or logical completion. |
| Distinct actions and effects | Briefly show spell and level, counter or second strike. Explain critical hits, recoil, status, misses, ineffective results, MP changes and instant death. Keep equipment wear on its reader. |
| EXP and growth | Hold the [credited card](#readable-battle-status-cards) for 1.1 seconds at normal speed. Without its growth row, show the recipient and signed EXP instead. Only after the reward acknowledgement can the new level and remainder appear. Show the new level for 1.6 seconds, each stat for one second and a learned spell for two seconds. |
| Gold | At GoldMessage show the delivered amount for one second unless Speed suppresses hit/coin text. Neither path asks for input. |
| Special drop | Retire the drop line. At ItemReceivedMessage show the item and recipient together immediately and keep one Confirm with normal overflow handling. Only a successful [inventory receipt](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EnemyItemDropRules.cs) has this pair of tokens. Full packs have no scene receipt for Deals or discard. |

A noninteractive native label above the action bar shows timed notices. The scene clock owns
their duration and the current token owns each acknowledgement or presentation completion.
Pausing and reprojecting preserve elapsed time. Manual operations, choices and story retain
their readers. The hit/coin preference and compact delivery are separate decisions.

Keep close-ups and their default unchanged. Use the [paired controlled routes](../verification/battle-ui.md#battle-animation-settings)
for order, pause, placement, return and equal gameplay outcomes. Cadence and appearance await player review.

### Authored fallback reading sizes (#2457)

**Callers / entry.** Authored Aura and Prism use their own diagrams when shown in full
playback. A board without admitted actor art uses existing fallback markers. The shared
identity icon can also be missing in a Battle or Field Member list.

**Regions & fields.** Aura shows the level and recipient count above its recovery pulse,
with target-specific outcomes in the reader. Prism shows its name and beam status while
the diagram charges, fires and settles. Each closes with its diagram. On the board each
actor has a stable one-based deployment number and facing arrow in its cell. Chests use
their own cell and follow their existing flag. A missing icon shows the body-role warning
in the icon cell. A bound icon uses the existing texture slot.

**Actions.** Read and Confirm using [action playback](#action-playback). Empty Prism shots
finish through the same diagram without a target card. [Cursor](#cursor-and-terrain)
reveals name and current/max HP when disclosure permits. Confirm opens [Full details](#full-unit-details),
Back restores the cell, and Cursor Back returns to the live caller. The icon cell has no
pointer action.

**States.** Apply can change locale while preserving the caller. Actor numbers follow their
deployment slot through movement, appearance and removal. Caption labels and the mapped
Confirm hint use the [fixed reading roles](ui-design-language.md#fixed-reading-sizes) in logical UI space.
Missing icon binding code and asset identity remain available in diagnostics.
The diagrams' modern effects and lengths belong to [Aura](battle-scenes.md#authored-aura-recovery)
and [Prism](battle-scenes.md#authored-prism-laser).

**Status & evidence.** Implemented on the named authored and missing-art paths.
**Confirmed**, bounded close-up resize, inspection and field Member return.
[Fallback method](../verification/battle-ui.md#authored-fallback-projections)
· [Versioned and completed runs](../evidence/development-verification-records.md#authored-fallback-reading-observations-2457).
Original effect timing and hardware presentation remain **Unknown**.

### Field delivery, rewards and battle return

**Callers / entry.** Action resolution can publish death, after-turn status, rewards or growth
before the next turn or an outcome. Victory and defeat can run distinct connected programs.
An admitted EGRESS or Angel Wing commits the selected retreat and payment.

**Regions & fields.** Field-owned removal and after-turn notices show the board. An after-turn
notice shows its actual actor. The close-up cards retire for field death, including leader
survivor removal. Delivered result text names the affected actor, amount or stat as applicable.
Victory and defeat use the current program reader or the standalone terminal result. Retreat
shows the actor and spell/item text, then its effect and closure.

**Actions**

| Input or transition | Condition and result | Return |
| --- | --- | --- |
| Read and Confirm | An active reward, growth, death message, outcome line or retreat reader requests it. Shared reading applies to each token. | Continue the ordered results/program. There is no separate reward summary or return button. |
| Wait | Field motion/removal, a finite notice, effect or transition is active. | Complete the current delivery before advancing. |
| Retreat Back | Before commitment, use the [calling target page](#target-selection-and-commitment). Once paid, acknowledge the retreat text at its own wait. | Fade completion releases the connected field and keeps the paid MP or consumed slot. |
| Fresh direction | The return sequence has finished and the field admits input. | Move in the retained field session and dismiss the return notice as applicable. |

**States.** Automatic turns and after-turn waits still own input until delivery releases a
legal player turn. Connected outcomes can switch to the staged field draw for program
dialogue before movement becomes legal. Defeat and retry follow the encounter's own route.
A standalone terminal battle stays at its result. Use shared pagination for long amounts or
growth lines. Completing or leaving a reader does not award its results again.
Field return retires battle chrome and uses the [field footer](field-and-shop.md#field-guidance-and-shared-footer-2457);
[Save eligibility and host cover](host-ui.md#access-by-caller) follow the live owner.
A stopped continuation uses [global battle failure](#mounted-global-battle-failure-2457).

**Status & evidence.** Implemented on admitted outcomes and retreat callers.
**Confirmed**, bounded connected victory, defeat, paid retreat and usable return.
[Outcome methods](../verification/battle-ui.md#outcomes-and-usable-return)
· [Lifecycle and return records](../evidence/development-verification-records.md#ordinary-host-lifecycle-observation).
Encounter-specific outcomes retain their [campaign admission](../application/pre-voyage-campaign.md).

### Shared feedback reading sizes (#2457)

Appearance and global feedback use the [body reading role](ui-design-language.md#fixed-reading-sizes).
Appearance uses its own measured notice. A menu-owned refusal stays in the owning
[decision page](#movement-preview-and-undo). The field footer owns copy after a usable field
return. [Appearance and return observations](../evidence/development-verification-records.md#battle-feedback-reading-observations-2457).

#### Mounted global battle failure (#2457)

**Callers / entry.** A mounted battle continuation can stop on an unsupported capability.
The confirmed specimen reaches a region text wait, then stops on the next instruction.

**Regions & fields.** Global BattleFeedback shows the recovery notice and diagnostic. Decision
controls, auxiliary reader and their hints retire.

**Actions.** Confirm, Cancel and direction do not advance the stopped battle. The
[host Menu](host-ui.md#persistent-menu-entry) supplies eligible recovery or Quit choices.
There is no battle Back to the interrupted turn.

**States.** The stopped session retains its phase and failure. A legal command refusal stays at
its active decision owner and can clear on valid input.

**Status & evidence.** Implemented. **Confirmed**, bounded native unsupported region instruction,
retained state and ordinary Quit. [Stopped-battle method](../verification/battle-ui.md#mounted-stop-observation)
· [Mounted stop record](../evidence/development-verification-records.md#mounted-stop-reading-observation-2457).

<a id="reproduce-the-fallback-text-and-return"></a>
<a id="verify-the-action-and-field-return"></a>
<a id="verify-a-counter-timed-healing-and-active-status"></a>

[Reading, playback and return methods](../verification/battle-ui.md#entry-round-and-appearance).

## Movement, preview and Undo

- **Callers / entry.** The current player-controlled actor enters Movement when battle delivery
  hands over input. Main Back can resume the confirmed preview on that same turn.
- **Regions & fields.** One cursor tracks the displayed actor through preview and undo. The
  [compact unit card](#readable-battle-status-cards), terrain reading, round context and mapped
  Movement hint accompany the board. The movement overlay distinguishes reachable tiles from
  legal destinations and uses the committed turn origin for its budget.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped direction or held direction | Movement owns input and the prior step has delivered | Request one legal preview step. A held direction can continue on arrival. | The preview stays provisional until a battle command commits it. |
| Confirm | Movement owns input and is settled | The session checks the actual stop. A legal stop opens Main, and a refusal stays on Movement. | Main Back resumes the preview if still in range. |
| Mapped Cancel | Movement owns input and is settled | Open inspection at the origin. From a provisional move, deliver the real Undo first. | Cursor Back resumes the same actor's Movement at the origin. |

- **States.** Friendly occupied cells can be traversable and still refuse Confirm as a stop.
  Move refusals leave the current decision in place. Delivery retains the Movement projection
  and fences new movement and command input. If a free loadout change made the stop exceed
  current Move, Main Back delivers the reverse preview path to the origin before Movement
  resumes with the new Move budget.
- **Status & evidence.** Implemented. **Confirmed** at the dispatcher, movement and input owners.
  [Dispatcher](../../src/Sf2.Remake.Application/Runtime/Battles/BattleCommandDispatcher.cs) ·
  [Navigation](../../game/src/Battles/BattleSessionView.Navigation.cs) ·
  [Movement and action observations](../verification/battle-ui.md#movement-and-action-return) ·
  [Observed preview return](../evidence/development-verification-records.md#battle-menu-preview-and-target-observation-records)

### Main Back

The [Movement and Undo actions](#movement-preview-and-undo) own this return.

#### Main Back and movement reselection

**Confirmed, original static evidence.** The original outer menu cancellation restores
`BATTLE_ACTOR_X/Y`, rebuilds the grid and branches to Movement. Immediate remake reselection
at the retained legal preview is the decision from #2153. Original input timing and
presentation remain **Unknown**.
[Pinned original branch](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlefunctions/battlefunctions_2.asm#L145-L159)

## Vertical battle Main (#2090)

- **Callers / entry.** Confirm a legal Movement stop. The starting row is Attack when available,
  otherwise Stay or Search. Child and auxiliary Back paths preserve the preview and return
  to Main.
- **Regions & fields.** A framed vertical list shows Attack, Magic, Item and Stay/Search in
  order, with mounted command art where available and a localized caption on each row. The
  acting card and Land reading remain. `DescriptionPanel` shows the focused command's detail,
  consequence or refusal in its body reader, while active input hints, scroll-overflow cues,
  auxiliary shortcuts and Back live in the global bottom `ActionHintBar` (the internal
  `BattleMenuLayout` `Help` and `ItemDescriptionView` `ReadHint` footers are retired). Auxiliary
  battle prompts (`EquipmentChoice`, `GiveItemChoice`, `GiveTargetChoice`, `GiveExchangeChoice`,
  `GiveCommitReady`, `DiscardItemChoice`, `DiscardCommitReady`) project context-specific
  `ActionHintBar` cues (including distinct `Confirm discard` + right-capsule `Cancel` on
  `DiscardCommitReady`) rather than a generic Continue cue.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Up/Down, pointer focus | Main owns input | Browse the four rows, with mapped wrap. A disabled row remains readable. | Focus alone preserves the stop. |
| Confirm, complete row click or mapped Attack/Spell/Item/Stay shortcut | The requested command is available | Attack enters Target. Magic and Item open their lists. The last row performs Stay or opens Search confirmation. | Child Back returns to Main. |
| Mapped Left/Right or reader wheel | Focused copy overflows | Scroll the reader at the same row. | Retain its reading offset on a cover/resume. |
| Mapped Equipment, Give or Discard shortcut | Main owns ActionChoice | Submit the corresponding entry request. The session can refuse at entry. | Each auxiliary page owns its Back path. |
| Mapped Cancel or complete right-click | Main owns input | Close Main. | Return to Movement as specified above. |

- **States.** Attack is available only for an enabled offer. A declined attack shows its reason
  and stays in Main. Magic and Item open even with empty or disabled offers. Border, padding and
  row gaps do not activate a command. A stale gesture after cover or resize is rejected.
- **Status & evidence.** Implemented. **Confirmed** at the presenter and bounded Main runs.
  [Command presenter](../../game/src/Battles/BattleCommandMenu.cs) ·
  [Command rows and reading](../verification/battle-ui.md#command-rows-and-reading)

## Magic levels

- **Callers / entry.** Main Magic or its mapped Spell shortcut opens the level list at the
  confirmed stop.
- **Regions & fields.** The acting card, terrain and round context stay. Rows show learned spell
  name, exact level, MP cost, availability and any mounted identity art. The selected row's
  bounded reader shows effect, target side, range, area, consequences and refusal when
  applicable. The shared formatter uses the exact spell level and installed language.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Up/Down or row pointer focus | A row exists | Browse and reveal the focused row. Wheel over the list scrolls it. | The newly focused level starts reading at the top. |
| Confirm or complete row click | That level's offer is enabled | Select the spell and open Target. The presenter chooses an initial eligible candidate if present. | Target Back restores this level and its description. |
| Mapped Left/Right or reader wheel | The description overflows | Scroll within the selected description. | Focus stays on the same level. |
| Mapped Cancel or complete right-click | Magic owns input | Close Magic. | Return to Main at Magic. |

- **States.** The list can be empty. Unavailable levels remain readable. The reader identifies
  insufficient MP and unbound effects and explains paid suppression for admitted silenced casts.
  Self and all-allies offers use their own center choice. EGRESS uses the admitted retreat
  offer, including while silenced. Field Magic has [its own caller, offers and payment](field-and-shop.md#field-magic-levels-and-targets).
- **Status & evidence.** Implemented. **Confirmed** for the named battle and field contexts.
  [Battle offers](../../src/Sf2.Remake.Application/Runtime/Battles/BattleChoices.cs) ·
  [Localized descriptions](../../game/src/Localization/SpellDescriptions.cs) ·
  [Spell reading method](../verification/battle-ui.md#command-rows-and-reading)

### Spell first in Design Preview

**Confirmed, static USA source.** The pinned
[spell menu](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/menus/magicmenu.asm#L65-L171)
maps directions to occupied slots. A/C enters
[SelectSpellLevel](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/menus/magicmenu.asm#L278-L343)
even for one level. D5 starts at the encoded learned maximum in D4. Left/Right wrap,
A/C accepts and B rebuilds the spell menu on the same slot. Outer B returns to commands.
The [battle caller](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlefunctions/battlefunctions_2.asm#L213-L288)
starts at slot zero and loops back to spell selection after insufficient MP, no target
or target cancellation. These branches establish control flow only.

**Standard scope for #2410.** The comparison spans menu focus, input and presentation.
Acceptance covers the two preview paths, identical cast results and safe cancellation.
Promotion to ordinary play needs user review.

**Preview choice.** [Two samples](../../game/probes/previews/README.md#magic-comparison)
share the same battle. Only Spell first groups live offers by spell ID in learned order.
A single level opens Target directly. A multi-level row shows its level span and ›, with
the lowest level's name, cost and description below. Open it to compare exact costs
and availability in ascending order. Start at the lowest learned level on each entry
to avoid preselecting a costly cast. Even a wholly unavailable group opens for reading.
Individual rows retain the production icon binding, effect, target side, range, area and
scrollable refusal. Public samples use text identities. Keep Up/Down for rows and
[Left/Right for reading](ui-design-language.md#reading-without-shrinking).

Back from Target restores the exact level or single-level spell. Back from levels restores
the parent spell. Closing Magic returns to Main at Magic. Reopening starts at the first
spell. Movement, a new actor or a new session clears the selection. No setting is saved.

**Recommendation for review.** Keep Flat as the ordinary default pending user choice.
In the [comparison](../verification/battle-ui.md#magic-comparison), grouping exposes both
spells immediately and makes the second one easier to find with a pointer. From Magic,
BLAZE 2 takes Down and Confirm in Flat, with one extra Confirm in Spell first. BLAST
takes three Down presses versus one, but wrapping Up once works in both. Flat also
exposes competing MP costs without entering a subpage. Reconsider grouping for longer
lists after user review. The public reader caps each actor at four learned levels.

[Field and Prepare](field-and-shop.md#field-magic-levels-and-targets) could share grouping,
level descriptions and restore-by-level. Keep their member, field query, recipient and
confirmation paths, including NoEffect, Egress and field payment. Defer changes until
[#2551](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2551) settles.

## Item slots and Use

- **Callers / entry.** Main Item or the mapped Item shortcut opens the battle item-use list. The
  mapped Give, Drop and Equip shortcuts belong to Main. Exploration owns the
  [field Item operations menu](field-and-shop.md#field-item-operations).
- **Regions & fields.** The acting card and Land stay. The list displays admitted item offers
  by actual one-based pack slot and item name, with any mounted icon and unavailable marker.
  The reader shows the holder-specific effect, range when supplied, and the current refusal.
  An admitted pack supplies its actual slots, including disabled empty rows.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Up/Down, pointer focus and reader scrolling | A row exists or its reader overflows, respectively | Browse slots, scroll the list under the wheel or read the selected item's copy. | Selection changes reset the reader. |
| Confirm or complete row click | The selected slot offer is enabled | Select Use for that exact slot and open Target. The Target confirmation submits the use. | Target Back restores the exact Item slot. |
| Mapped Cancel or complete right-click | Item owns input | Close Item. | Return to Main at Item. |

- **States.** A missing slot offer list has no selectable slot. Empty or refused rows stay readable and cannot
  enter Target. The session verifies the selected item again at commit. Choosing the slot alone
  does not use an item.
- **Status & evidence.** Implemented. **Confirmed** at the action/slot, description and input
  owners. [Offers](../../src/Sf2.Remake.Application/Runtime/Battles/BattleChoices.cs) ·
  [Command rows and Item restoration](../verification/battle-ui.md#command-rows-and-reading)

## Target selection and commitment

- **Callers / entry.** An enabled Attack, exact Magic level or Item slot advances to
  `TargetChoice`. Selection of a target advances the session to `CommitReady`. Both stages
  use this same page. Action entry prefers an eligible self candidate, otherwise the first
  enabled target.
- **Regions & fields.** One legal candidate has the board cursor, recipient card and
  [action footprint](#rule-backed-action-footprint). The footer shows the short action identity,
  current instructions and any refusal. The recipient card takes the acting card's position.
  Terrain is hidden. The footer keeps the mapped Back instruction. Previous/Next controls appear when there are
  candidates, and Confirm enables at a valid current candidate.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Fresh mapped direction or Target shortcut, previous/next control | There are eligible targets | Cycle the live candidates with wrap. Up/Left selects previous and Down/Right or Target selects next. | A single candidate remains selected. |
| Board hover or press | Pointer is on the exposed board | Focus an eligible actor. An invalid cell clears the current candidate, card, cursor and candidate-specific effect. | A prior session target cannot commit from the invalid focus. |
| Mapped Confirm, footer Confirm or complete click at the same legal target | Current candidate is eligible and the input gesture matches the live page | Revalidate and submit the action once. Admitted success hands off to the action's delivery. | Refusal remains on Target with its reason. |
| Mapped Cancel or complete right-click | Target owns input | Clear targeting and return to the originating row. | Main Attack, the exact Magic level, or the exact Item slot at the confirmed stop. |

- **States.** With invalid focus and remaining offers, show retargeting and Back. With no
  candidates, show the reason and Back. Disabled Main or list offers usually prevent entry.
  Key echo, held D-pad and held stick deflection cannot cycle repeatedly. The stick rearms
  below the fresh-direction neutral threshold. Page transitions and host cover clear pending
  gestures. The wheel or middle button does not retarget.
- **Status & evidence.** Implemented. **Confirmed** for the current page projection and bounded
  valid/invalid input. The empty-Target display after ordinary selection has static coverage.
  [Decision projection](../../game/src/Battles/BattleDecision.cs) ·
  [Input and return](../../game/src/Battles/BattleSessionView.Decision.cs) ·
  [Movement and action return](../verification/battle-ui.md#movement-and-action-return)

### Rule-backed action footprint

The confirmed stop supplies the live reach and eligible centers. Draw warm reach without barrier
tiles. A legal center adds the nominal affected cells, including empty or ineligible cells for
an area effect. A radius-zero effect shares the candidate cell. Party-wide healing shows the
admitted source-side roster, and a suppressed spell can retain its nominal shape with no
recipients. Prospective recipients come from the rule query before resolution. An invalid
candidate can leave the admitted offer's reach visible. Reduced Flash keeps the overlay steady.
Exact original pulse and graphics parity remain **Unknown**.
[Footprint query](../../src/Sf2.Remake.Application/Runtime/Battles/BattleActionFootprint.cs) ·
[Observed area and recipients](../evidence/development-verification-records.md#battle-menu-preview-and-target-observation-records)

## Stay and Search

- **Callers / entry.** Main uses the final row for Stay at an ordinary stop and substitutes
  Search when the current battle query supplies a faced chest.
- **Regions & fields.** Stay has its Main caption and footer. Search replaces that caption and
  opens an explicit confirmation with the acting identity, Search consequence, Confirm control
  and mapped Back instruction.
  Search results use the shared [story reading pattern](presentation.md#reading-and-pagination).

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Confirm Stay, mapped Stay shortcut or complete Stay row click | Stay is the available last command | Commit the current legal stop and end the turn through the normal continuation. There is no ordinary Stay confirmation page. | A refusal stays in Main. |
| Confirm Search, mapped last-command shortcut or complete Search row click | The battle supplies a faced chest | Open Search confirmation. | Back returns to Search in Main at the same stop. |
| Mapped or footer Confirm on Search | The confirmation owns input | Recheck the faced chest and present the actual result. | Read and acknowledge the result. Full or occupied returns free to Main. Other admitted outcomes continue the turn suffix or the trap reaction. |

- **States.** Search availability comes from the faced-chest offer. Capacity and occupant
  outcomes are resolved at submission. The triggering input does not operate the next actor or
  acknowledge an after-turn notice. A staged Stay confirmation exists for explicit session
  callers outside ordinary Main activation.
- **Status & evidence.** Implemented. **Confirmed** for ordinary Stay and the named Search
  routes. Original static `@CheckChoice_SearchStay` branches between a faced chest and
  `BATTLEACTION_STAY`.
  [Pinned branch](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlefunctions/battlefunctions_2.asm#L952-L964) ·
  [Search continuation](../../src/Sf2.Remake.Application/Runtime/Battles/BattleSearchContinuation.cs) ·
  [Chest admission](../content/profiles-and-trust.md#battle-search-admission) ·
  [Auxiliary command methods](../verification/battle-ui.md#auxiliary-commands)

## Give, Drop and Equip

- **Callers / entry.** From Main at a confirmed stop, use the advertised mapped Give, Discard
  or Equipment shortcut. These selections use the auxiliary reader and mapped input. They do
  not open through the Item use list.
- **Regions & fields.** One auxiliary page shows acting identity, the current title, choice,
  applicable mounted icon, instructions and refusal. Search, Give and Drop result messages use
  [shared reading and pagination](presentation.md#reading-and-pagination). The table identifies
  each displayed selection or confirmation.

**Actions**

| Page and fields | Operation and availability | Result | Back / return |
| --- | --- | --- | --- |
| Give slot: ordinal/count, actual slot, item name | Enter when there is a transferable item and eligible deployed adjacent ally. Browse with directions, Target or Give. Confirm validates the selected slot. | Open recipient choice. | Main at the confirmed stop. |
| Give recipient: item, ordinal/count, recipient name | Cycle the admitted recipients, then Confirm a selected eligible recipient. | Open transfer confirmation if there is space. With a full pack, open exchange selection. | Give slot with the selected item. |
| Give exchange: recipient, ordinal/count, return slot and item | Browse returned items, then Confirm a still-valid exchange. | Open exchange confirmation. | Give recipient with the selected recipient. |
| Give confirmation: item and recipient, plus return item for exchange | Confirm after reading. The session revalidates the transfer or exchange. | Apply the transfer or exchange once. Acknowledging the result commits the giver's action and advances the battle. | Recipient, or exchange with the return slot preserved. |
| Drop slot: ordinal/count, actual slot, item name and equipped/protected/rare tags when applicable | Enter if there is a Drop choice. Browse with directions or Discard. Confirm checks the selected slot and protection. | A protected slot is refused here. Other eligible slots open Drop confirmation. | Main at the confirmed stop. |
| Drop confirmation: selected item and discard consequence | Confirm to revalidate and discard the item. | Acknowledge the result to return free to Main. | Main at the confirmed stop. |
| Equip selection: ordinal/count, candidate weapon, ring or Unarmed, Attack and range and applicable ring stats | Enter when the actor has an admitted choice. Browse with directions or Equipment. Confirm after reading and validation. | Equip free at the confirmed stop and return to Main in one Confirm. There is no separate Equip confirmation page. | Main with the prior loadout. |

- **States.** Entry can refuse absent Give items/targets, Drop items or equipment choices
  while leaving Main active. Give recipient Confirm requires a selected target. Stale slots and
  changed conditions can refuse at the current page. If the auxiliary body has more to read,
  Confirm advances the reader first. There is no ordinary target-click commit on these pages.
- **Status & evidence.** Implemented for admitted loadouts and content. **Confirmed** at the
  presenters and application selectors, with authored and connected observations.
  [Give](../../src/Sf2.Remake.Application/Runtime/Battles/BattleGiveSelection.cs) ·
  [Drop](../../src/Sf2.Remake.Application/Runtime/Battles/BattleDiscardSelection.cs) ·
  [Equipment](../domain/ring-equipment-design.md#remake-loadout-actions-and-stats) ·
  [Connected Give admission](../content/profiles-and-trust.md#connected-battle-give-admission) ·
  [Connected Drop admission](../content/profiles-and-trust.md#connected-battle-discard-admission) ·
  [Auxiliary command methods](../verification/battle-ui.md#auxiliary-commands)

## World marks and panel placement

One board-owned cell cursor serves Movement, Target and inspection Cursor. It draws the
[published 32×32 asset](battle-scenes.md#original-target-and-inspection-cursor-publication) at
nearest 4× centered on 96px cells, with 16px overhang per side. Public and older private packages
use the same board-aligned authored pixel corners. The movement cursor follows the displayed actor
through preview and undo. Subordinate inspection pages hide the mark and retain the inspected cell
and camera. Command and panel pages express focus in their own controls. Actor colors and source
foreground priority are preserved.

Reuse the board-local movement and action drawing owners. Only one field may be visible, below
units and source foreground, using a pixel-aligned tile motif that leaves terrain readable.
Movement uses cyan for allies and red for enemies, with distinct interior fill for legal stops and a simpler edge mark for
traversable-only cells such as occupied friendly cells. In targeting use warm reach tiles and one
lighter inset for the nominal effect area. A cell in both has one outline and a distinct effect
interior. A radius-zero effect shares the candidate cell with the cursor. The
[action footprint](#rule-backed-action-footprint) supplies geometry and separates selectable
centers from prospective recipients. When the candidate is invalid, only the valid offer's
reach can remain. Keep a restrained
version of the existing pulse, with a steady presentation under Reduced Flash. Exact original
pulse and graphics parity remain **Unknown**. [Original range construction](../../../docs/research/battle/battlefield-pathfinding.md#range-and-target-construction)

The [rule-backed action footprint](#rule-backed-action-footprint) supplies the Target marks.
The acting or recipient card, command rows and reader share a dock inside the
[centered menu placement area](ui-design-language.md#relative-menu-placement-at-high-resolution-2457).
The layout tries the other centered dock when the preferred one overlaps the projected subject
or Menu reservation. If neither centered dock clears, it uses the viewport-edge placements.
Options uses the same centered area. Cursor and close-up cards retain their subject placement
and adjust when their measured stack intersects the Menu reservation. Map fits around that
reservation and its marker picking uses the fitted schematic.

The battle view routes visibility, transition fences and resize. The layout uses the measured
panel and row rectangles for coverage and picking, including the first render after resize.
The map owns its markers and terrain effects. Use the
[relative placement methods](../verification/host.md#relative-menu-placement-2457) and
[accepted observation boundary](../evidence/host-verification-records.md#relative-menu-placement-2457).

Keep the existing transaction viewers and restrict the legacy HUD to the auxiliary or failure
information it actually owns. Show each error once at its current owner. Keep the
`PresentationCanvas` boundaries and the local actor/weapon/effect order. Wire the existing
resize owner into a geometry-only `BattleSceneView` refresh for close-up art, cards and message
bounds, including a paused cover. Keep the same participants, phase, token, reveal state and
elapsed delivery. [Close-up resize finding](display-composition-contract.md#findings-and-minimum-remedies)

## Read-only inspection and the member view

### Cursor and terrain

- **Callers / entry.** Mapped Movement Cancel opens Cursor at the active actor's committed
  origin when settled. A provisional move must finish real Undo first. Entry and refresh use
  the same session, active actor and admitted inspection revision.
- **Regions & fields.** The board cursor can focus any cell in the admitted encounter. A
  disclosed living unit shows its [compact card](#readable-battle-status-cards) and its current
  movement field, including outside action range. The separate Land frame shows cell
  coordinates and the unit-specific effect. On empty ground it uses the regular ground mover;
  blocked terrain has a localized impassable label and unavailable values use a dash.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Directional browse or exposed-board hover | Cursor owns input | Move local focus and keep it in view. A fresh pointer edge gesture can pan within the encounter. | The gameplay actor and resources stay at the origin. |
| Mapped Attack/Confirm or complete click on the same cell | Cursor owns input | Open Full for a disclosed unit or Options on a cell with no disclosed unit. | Each page retains the inspected cell for Back. |
| Footer Back, mapped Cancel or complete right-click | Cursor owns input | Close inspection. | Resume the same actor's Movement at the origin. |

- **States.** The inspected field uses live Move, movement type, terrain and occupancy from
  the inspected unit's actual cell. Allies and enemies show different faction colors.
  Reachable friendly occupied cells are traversable only. Empty or undisclosed cells clear
  the unit card and range. Full, Options, Map, Member and host cover hide board marks while
  retaining an eligible cursor. Inspection operation hints and the clickable Return/Back button
  live in the global bottom `ActionHintBar` (`FieldMenuShortcut`), retiring the standalone
  `InspectionFooter` panel and its center-bottom pointer hit-test so clicks in the open center
  reach the battlefield directly while clicks on visible cards or `ActionHintBar` capsules stay
  with the UI. Edge pan ends on keyboard/pad navigation, press, window exit, focus loss or cover.
- **Status & evidence.** Implemented. **Confirmed** at the query and bounded Cursor routes.
  [Inspection and range query](../../src/Sf2.Remake.Application/Runtime/Battles/BattleInspectionQuery.cs) ·
  [Cursor pointer owner](../../game/src/Battles/BattleInspectionPointer.cs) ·
  [Inspection methods](../verification/battle-ui.md#free-inspection)

### Full unit details

- **Callers / entry.** Open a disclosed living placed unit from inspection Cursor, including
  an enemy or the acting unit. The unit must still be available in the admitted inspection.
- **Regions & fields.** The read-only sheet shows name, class and status, HP and MP gauges,
  level, EXP, Attack, Defense, Agility and Move when admitted, plus learned spells and the
  projected inventory. Enemy class, level and EXP use the not-applicable value. Unsupported
  or unavailable data use the existing unavailable presentation. The board cursor and Land
  frame hide while the sheet is open.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Target | Full owns input | Switch between Spell and Item reading panes. | The unit stays selected. |
| Mapped Up/Down or wheel over a reading pane | Its contents can scroll | Read the pane. | Focus stays on this unit. |
| Footer Back, complete right-click or mapped Attack/Confirm/Cancel | Full owns input | Close the sheet. | Restore the same Cursor cell. |

- **States.** Private stat and loadout disclosure follows the
  [inspection disclosure boundary](battle-interaction-baseline.md#what-status-and-terrain-inspection-may-disclose).
  Direct Full provides read-only spell and inventory rows. The shared Member caller below
  adds item-slot description browsing. A stale unit query closes inspection.
- **Status & evidence.** Implemented. **Confirmed** at the query, sheet and bounded same-cell
  return. [Inspection presenter](../../game/src/Battles/BattleInspectionView.cs) ·
  [Shared detail fields](../../game/src/Exploration/PartyDetailsPanel.cs) ·
  [Inspection records](../evidence/development-verification-records.md#battle-inspection-and-member-observation-records)

### Battlefield Options

- **Callers / entry.** Open the inspected cell when it has no disclosed unit.
- **Regions & fields.** The compact list shows Member, Map, Speed and Quit with localized
  captions and any mounted command art. Mapped controls, return cues and any mounting error route
  to the global bottom `ActionHintBar` (with mounting errors shown in `ActionStatusNotice`). A
  mounting error disables the options.

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Up/Down or row hover | Options owns input | Move focus through the options. Mapped direction wraps. | The cursor cell is retained. |
| Mapped Attack/Confirm or complete row click | The selected command is available | Open Member or Map. Speed requests the shared [Battle Speed](host-ui.md#battle-speed) modal. Quit requests the host [battle save path](host-ui.md#access-by-caller). | Member and Map Back restore their row. Closing Speed or the save cover returns to the eligible Options caller. |
| Mapped Cancel or complete right-click | Options owns input | Close Options. | Restore the same Cursor cell. |

- **States.** The Options row advertises Quit while the host owns actual save eligibility,
  storage errors and refusal. Map and Member read the current inspection snapshot.
  The persistent [System Menu](host-ui.md#system-menu), Settings and Save use host rules.
- **Status & evidence.** Implemented. **Confirmed** at the mounted list, inspection input
  and host entry. [Options presenter](../../game/src/Battles/BattleInspectionOptions.cs) ·
  [Battle host callers](../../game/src/Battles/BattleSessionView.Inspection.cs) ·
  [Inspection methods](../verification/battle-ui.md#free-inspection)

### Battlefield Map

- **Callers / entry.** Choose Map in Options.
- **Regions & fields.** The schematic shows admitted terrain classes and encounter outline,
  known ally/enemy markers, the active-unit ring and the clipped camera rectangle. The
  sidebar shows legend, known-unit count and a scrollable list with faction, names and cells.
  Mapped browse and return cues live in the global bottom `ActionHintBar` (including the clickable
  Back button in the right capsule).

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Up/Down or pointer hover on a known marker | A known unit exists | Focus a known unit in the sidebar, with mapped wrap and scroll to selection. | Continue browsing Map. |
| Complete click on a known marker | That disclosed unit has a live hit region | Locate the unit and leave Map. | Open Cursor on that unit's cell. |
| Mapped Cancel or complete right-click | Map owns input | Close Map. | Restore the Map option and retain the prior Cursor cell. |

- **States.** Legend wrapping and list scrolling leave the schematic and hit conversion
  stable. Browsing keeps the battle revision and ordinary board scale. The map is only
  available on demand and discloses the same units as Cursor. The sidebar follows focus;
  locating a unit is a schematic marker click. Mapped Confirm leaves the Map open. Original minimap pixel and
  terrain-category fidelity remain **Unknown**.
- **Status & evidence.** Implemented. **Confirmed** at the schematic and admission owners.
  [Overview](../../game/src/Battles/BattleOverviewView.cs) ·
  [Map checks](../verification/battle-ui.md#free-inspection) ·
  [Map geometry](../verification/battles.md#battlefield-map-observation)

<a id="shared-member-roster-2082"></a>

### Shared member page (#2154)

- **Callers / entry.** Options Member and the [Field Member callers](field-and-shop.md#field-member-entry)
  mount the same roster and detail page. Battle starts at the roster and reads the active force
  in its current order. Field Adventure Member and Party start at the roster, field Magic and
  Item start in the corresponding pane.
- **Regions & fields.** The page separates the far-left `RosterFrame` (`Member X / N`,
  scrollable member rows with active gold frame and `#2786` pointer hover, and `◀ / ▶` chips)
  from the SF2-style tightly joined character sheet (`0px` seam between the middle profile
  column and right `MemberDetails`): the middle column stacks flush-framed `PortraitFrame`
  (`4×` `192×256` portrait with zero inner padding), `RecordFrame` (live `5×` `120×120`
  front-facing map walk sprite paired with stacked field kills/defeats), and—in field
  callers—`GoldFrame`. Inside `MemberDetails`, hairline dividers separate the identity header,
  equal `50% / 50%` two-column × four-row attributes (displaying numeric `HP` and `MP` alongside
  `LEVEL`/`EXP` and `ATTACK`/`DEFENSE`/`AGILITY`/`MOVE`), and aligned `50% / 50%` primary-level
  `Magic` and `Items` lists with flat rows at rest. Learned spells are grouped by spell family
  across shared Member and direct board Full inspection (`#2410` / `#2790`), showing each
  family's icon, base name, SF2-style golden level pills, and explicit `Lv.` indicator so up to
  four multi-level spells fit simultaneously with zero scrolling; numbered inventory slots show
  warm-amber equipped and coral damaged tags beside the item name while preserving full
  projection text. Hovering any learned spell or non-empty item (or focusing it via
  keyboard/gamepad on the shared Member page; Direct Full uses hover tooltips while keyboard
  Up/Down scrolls the active pane) reveals its description (`SpellDescriptions.ReadGroup` for
  MP/effect/target/range per learned tier; `ItemDescriptions.Read` for holder-specific item
  effects) in a floating overlay tooltip on the opposite column—transparent at rest with zero
  layout reflow. The footer pairs the active reading-pane hint with styled caller action chips
  (field Prepare/Magic/Item and Close; battle Back).

**Actions**

| Operation | Available when | Result | Back / return |
| --- | --- | --- | --- |
| Mapped Left/Right or previous/next arrow | The roster has members | Change selected member from any pane and reveal the selected row. | The active reading pane stays selected. |
| Mapped Target, mapped Up/Down or complete row/slot click | The pane and its controls are available | Cycle roster, Spell and Item panes. Browse the focused pane or select the clicked row or slot. | Clicking a slot browses its reading; it never submits a battle command. |
| Wheel or mapped reading within the focused pane | The region can scroll | Scroll the roster or reading region; retain current selection. | Cover/resume preserves eligible page focus. |
| Field primary action | The field caller provides a command callback and a selected member | Open the caller's preparation, Magic or Item page. | Child Back restores the field member, pane, slot and scroll. |
| Back/Close, mapped Cancel or complete right-click | Member owns input | Leave the shared page. | Battle returns to the Member row of Options. Field returns to its originating Adventure row or the field shortcut caller. |

- **States.** Battle reads initialized defeated or unplaced allies, keeps a named unavailable
  row for an uninitialized member, and shows a localized empty-roster message. An unavailable
  row has no actionable detail, and selecting an empty slot clears the previous item
  description. The shared roster preserves actor identity if it survives refresh, otherwise
  takes the nearest surviving row. Battle browsing is read-only. Field uses its joined party and
  command authority. Direct Full has its own board return.
- **Status & evidence.** Implemented. **Confirmed** for shared projection and bounded remapped
  routes. Live membership change during pause and physical-device comfort remain **Unknown**.
  [Member view](../../game/src/UI/MemberPageView.cs) ·
  [Battle read authority](../../src/Sf2.Remake.Application/Runtime/Battles/BattleMemberQuery.cs) ·
  [Member methods](../verification/battle-ui.md#member) ·
  [Member records](../evidence/development-verification-records.md#battle-inspection-and-member-observation-records)

## Readable battle status cards

Movement, Main and child lists show the acting unit. Target shows the legal candidate and
Cursor shows the inspected unit. The compact card shows admitted name and ally class/level,
together with stacked HP and MP gauges and values. Enemy cards use admitted vitals and name.
The card can reflow the role below a long name. A zero maximum has an empty gauge and dash.
Land is its own frame below the acting or hover card. It survives without the card on an empty
Cursor cell. Target omits Land. Actual playback participants use the same compact card through
the [battle scene owner](battle-scenes.md#message-and-outcome-presentation).

**Source reference.** In the pinned USA [mini status routine](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/menus/ministatuswindow.asm#L248-L356),
`DrawColoredStatBar` takes the larger of current and maximum, capped at 100 columns, for HP
and MP. The current value divided by 100 selects a color pair. The remainder sets the leading
width, so exactly 100 fills one whole layer. [Column data](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/menus/ministatuswindow.asm#L395-L418)
uses yellow over red, green over yellow, blue over green, then black entries. This is static
evidence for the layout, with no claim about which totals occur in play.

**Unified single-bar design (#2369).** Both **HP** and **MP** share one fixed `28px`
single-bar gauge (`2px` antique-gold rim matching the `36px` `HP`/`MP` cap height, optically
centered with a `+6px` top margin offset to compensate for Noto Sans CJK top leading, and pure
flat solid fills). Within `1–100`, the track grows smoothly from a readable `56px` floor to
full width at `100`; zero-maximum readings (`—`) show a narrower `44px` muted empty slot.
Above `100`, the gauge stays at full single-bar width and overlays each completed layer from
left to right in a distinct solid color (100-point tiers up to `500`, scaling in 100-point
steps above `500` to stay within five tiers): **HP** runs dark crimson empty track → emerald
(`≤25%` coral-red low-HP warning on Layer 1) → gold → cyan → amethyst → pearl; **MP** runs
deep indigo empty track → azure → ice-teal → violet → gold → pearl. Exact numbers stay
visible. Unavailable enemy readings (`?/?`) draw a full-width neutral muted track without
leaking capacity or tier hints. Acting and inspection retain their query disclosure, including
private stats at or above 100. Direct target and scene cards also mask those enemy stats. Full
details and field sheets keep their existing layout.

**Inline EXP beside Level.** EXP is placed compactly to the right of `Class · Level` inside
the card header (returning the card to three rows) whenever an ally has a growth class, level
and known EXP, paired with a crisp `6px` framed gold micro-progress bar underneath (`EXP 32`,
`EXP 107 +10`, or `EXP MAX`). [Growth rules](../../../docs/design/contracts/party/level-up.md)
set a 100-point threshold and level limits of 40 for class IDs below 12 and 99 otherwise.
**MAX** replaces progress at the limit. The signed gain belongs only to the credited unit
during Reward, RewardMessage and GrowthMessage. Credit can publish a total above 100 before
growth; keep the micro-bar full and highlighted in gold until the session publishes the new
level and residual EXP. Changes are immediate in both motion modes. The readout adds no timer,
input or wait. The [compact scene](#map-feedback-with-animations-off-2510) owns the reward
interval when animations are Off. Close-ups retain their reader.
[Replay the sample](../../game/probes/previews/README.md#battle-hp-and-exp) for visual review.

Use the [fixed reading roles](ui-design-language.md#fixed-reading-sizes) and
[layout rules](ui-design-language.md#layout-that-preserves-the-world).
[Card owner](../../game/src/UI/BattleStatusCard.cs) ·
[Card and terrain records](../evidence/development-verification-records.md#battle-reader-and-card-observation-records)

## Shared description reading and inspection return

The Main, Magic, Item and Member pages above specify their reader and Back controls. The
[shared reader rules](ui-design-language.md#reading-without-shrinking) apply across battle and
[field Prepare](field-and-shop.md#prepare-commands). Changing the page, actor or focused offer
starts that description at the top. Resuming the same eligible battle page preserves reading
focus and offset. Scripted battle reads and choices follow the
[shared reader and choice contract](presentation.md#shared-story-dialogue-agreement).

<a id="terrain-panel-beside-the-focused-unit"></a>
<a id="selected-spell-descriptions"></a>
<a id="fresh-target-input-and-direct-stay"></a>
<a id="battle-decision-projection-2107"></a>
<a id="reproduce-the-main-rows"></a>
<a id="reproduce-target-navigation-and-stay"></a>
<a id="reproduce-the-battle-decision"></a>
<a id="reproduce-shared-description-reading-and-inspection-return"></a>
<a id="reproduce-selected-spell-descriptions"></a>

The [command and reading methods](../verification/battle-ui.md#command-rows-and-reading) cover Main, the
selected spell reader and card layout. Use
[Movement and action return](../verification/battle-ui.md#movement-and-action-return) for Target and Stay, and
[card and terrain fields](#readable-battle-status-cards) for the focused unit.

<a id="reproduce-the-shared-roster"></a>
<a id="reproduce-the-native-member-layout"></a>
<a id="native-member-input"></a>
<a id="reproduce-registered-portraits"></a>
<a id="reproduce-the-inspected-movement-field"></a>

Use the [Member](../verification/battle-ui.md#member) and [free inspection](../verification/battle-ui.md#free-inspection)
methods, and the [versioned records](../evidence/development-verification-records.md#battle-inspection-and-member-observation-records).

## Current-round order (#2065)

**Callers / entry.** Ordinary battle control and DesignPreview's Battle and Inspect tabs
mount the same production battle view.

**Regions & fields.** The board uses the space below the round and terrain stack. The acting
unit has its live status card and movement focus. The actor-order strip has no mounted slot.

**Actions.** Use the live [Movement](#movement-preview-and-undo) and [inspection](#read-only-inspection-and-the-member-view)
controls. The round label has no future-actor selection or return action.

**States.** The queue and cursor still drive turn dispatch and restoration.
[Order query](../../src/Sf2.Remake.Application/Runtime/Battles/BattleRoundOrderQuery.cs) ·
[Turn advancement](../../src/Sf2.Remake.Application/Runtime/Battles/BattleAdvancer.cs) ·
[Engine behavior cases](../../tests/Sf2.Remake.Engine.Tests/BattleRoundOrderTests.cs).

**Status & evidence.** **Confirmed**, the live HUD is strip-free in the bounded native and
preview cases. [#2144](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2144) withdrew
the display and deferred redesign. [HUD method](../verification/battle-ui.md#current-round-hud)
· [Historical strip and withdrawal](../evidence/development-verification-records.md#current-round-display-observations).

<a id="observe-the-battle-hud-without-the-strip"></a>

[Current-round HUD observation](../verification/battle-ui.md#current-round-hud).

## Implementation handoff

Main-gate owns acceptance and dispatch. Slice 1 settles composition. Slices 2 and 3 share battle
session input/presentation paths with it and with each other, so schedule their writes serially.
Slice 4 consumes the reader and phase layout from slice 1.
Serialize any overlap with other writers of its battle layout or trace. Declare exact paths
before each implementation. The following are principal owners and distinct acceptance outcomes.

| Slice | Player behavior and principal owners | Acceptance and risk |
| --- | --- | --- |
| 1. [#2079](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2079) Board focus and decision layout | One cursor/field/card owner per phase, the #2079 Main diamond (later corrected by [#2090](#vertical-battle-main-2090)), stable child and footer regions, auxiliary and close-up retirement. `BattleSessionView`, `BattleMapViewport`, range/cursor views, `BattleCommandMenu`/`BattleMenuLayout`, `BattleInspectionView`, `BattleSceneView`. | Short real Move → command → Attack/Magic/item target → Back → Movement and inspection/options/return. Include a rejected mouse target, ally crossing, multi-target and field delivery. Inspect visible/hit rectangles, focus, map clipping and errors in both languages, at supported minimum/1080p/larger wide viewport, with wide values/long text and Reduced Flash. Verify private source cursor and public fallback. Resize a retained close-up token while paused and check art/card positions and unchanged delivery on return. |
| 2. [#2080](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2080) Target edges and ordinary Stay | One selection per fresh direction, one gesture to Stay, continuous Movement. `BattleSessionView.Navigation`, `BattleCommandMenu`, current `GameInput` release tracking and `BattleCommandDispatcher`. | Keyboard and pad/d-pad or stick single target and multiple targets for physical, Magic and Item. Compare hold, neutral/repress, fast taps, menu/move → target with inherited direction, target Back/reentry, host cover, and continued held movement. Origin and moved Stay commit once on key/pad/click. Exercise next actor or after-turn delivery while holding Confirm. Search and Give/Drop confirmations, refusal and backwards routes still work. |
| 3a. [#2081](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2081) Inspected movement | Delivered through `QueryBattleInspectionRange`, `BattleInspectionView` and the shared board overlay. | [Authored corridor observation](#reproduce-the-inspected-movement-field) checks ally → enemy → empty, traversal versus stops, details/Map/Members/host transitions, cursor exit and state/seed equality. |
| 3b. [#2082](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2082) Shared member presentation | [#2154](#shared-member-page-2154) composes the roster, reading panes and footer in the same production page for both callers. | [Short authored observations](#reproduce-the-shared-roster) cover roster size, long names, retained conditions, pointer and mapped focus, Back/scroll and field Prepare. |
| 4. [#2083](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2083) Describe spells by level and context | Implemented through `BattleChoices`, `FieldRecovery`, `SpellDescriptionFacts` and the shared localized reader. | [Battle and field observation](#reproduce-selected-spell-descriptions) covers two ranks, area, self, refusal, cancellation, free field use and recovery payment. |
| 5. [#2144](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2144) Withdraw the current-round strip | The shared battle HUD leaves the strip unmounted. Redesign is deferred. | [Native HUD observation](#observe-the-battle-hud-without-the-strip) covers ordinary input, phase geometry and the DesignPreview Battle tab. |

[#2068](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2068) owns formal BLAZE
playback assets and shares the playback writer only as needed. The [field Prepare command rows](field-and-shop.md#prepare-command-icons)
use the common field list and current Back path. [#2070](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2070)
owns special dialogue portraits, [#2073](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2073)
owns story wait/Confirm, and [#2062](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2062)
owns pickup glints. Schedule shared-path work around those owners.

## Reproduce slice 1

Use the [battle UI methods](../verification/battle-ui.md) for the board cursor and decision pages. The
[versioned Slice 1 recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/f4681a977f94cce184d737a3e2920dc1f1699796/remake/docs/godot/battle-ui-composition.md#reproduce-slice-1) retains the
registered Battle01 admission and controlled start. Its close-up segment checks a paused
message through host cover, resize and actual completion.
