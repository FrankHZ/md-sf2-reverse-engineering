# L2 · UI, UX, and Modernization Experience

Sarah has moved next to a wounded Jaha. His name is on the target card and **HEAL 1**
costs 3 MP. **Has she spent those points yet?** In the remake, you can still change the target,
try another tile or put the battle aside. Each takes you back a different distance.

The [project scope](../../../../README.md#project-goals) keeps interface work active while art
modernization is paused. For this choice, the player should be able to identify the target, see the
cost and tell whether backing out will spend MP.

<a id="1-design-direction-and-current-playable-scope"></a>
<a id="battle-actions-targeting-undo-and-free-inspection"></a>

## Check who will receive the spell

Suppose Sarah has 10 MP, can cast normally and has a clear tile beside Jaha.
HEAL 1 reaches herself or an adjacent ally. A diagonal gap puts Jaha out of reach.
[Why that step matters](tactical-battle-loop.md) · [HEAL 1 rules](../../contracts/battle/spell-resolution.md#confirmed-heal-1-subset)

Confirming a legal stop opens the command list. It leaves the move provisional.
Choose **Magic → HEAL 1** and check the cost and reach. On the battlefield, look for the
cursor and read the recipient's name and HP. The card now belongs to the target. The game
prefers Sarah herself if she is eligible, so check the name even if Jaha is the only one hurt.

You can hold a direction to walk. To change targets, release and press again or tap **Target**
(default `Tab` on keyboard). With a mouse, hover to preview. Moving over an invalid exposed
cell clears the candidate. Confirming a legal target or completing a click on that target
submits the action. A refusal leaves you on the target page with a reason.
[Spell list](../../../../remake/docs/godot/battle-ui-composition.md#magic-levels) ·
[Target selection](../../../../remake/docs/godot/battle-ui-composition.md#target-selection-and-commitment)

## How far back do you want to go?

| You want to… | What Back does before casting |
| --- | --- |
| Recheck the price | Back from Jaha restores HEAL 1 and its description. Sarah still has 10 MP. |
| Choose another command | Back from the spell list returns to **Magic** on the main list at the chosen stop. |
| Approach from the other side | Back from the main list resumes movement at the preview tile if it remains legal. If an equipment change put it out of range, Sarah retraces her path to the start. |
| Check the danger first | Cancel (default `X`) during settled movement undoes the preview and opens inspection at the turn's origin. Confirm a unit for details or empty ground for **Options → Map**. Back from the inspection cursor resumes Sarah's movement at the origin. |

The alternative is to confirm Jaha. Once the cast succeeds, Sarah has 7 MP and has used her
action. Back during playback cannot undo it. **Stay** is an especially important shortcut to
recognize. When offered, it ends the action in one step, without a target page.
[Move and undo](../../../../remake/docs/godot/battle-ui-composition.md#movement-preview-and-undo) ·
[Inspection](../../../../remake/docs/godot/battle-ui-composition.md#read-only-inspection-and-the-member-view) ·
[Playback](../../../../remake/docs/godot/battle-ui-composition.md#action-playback)

<a id="system-menu-settings-saveload-and-pause"></a>

## Leave the decision for tomorrow

In an ordinary campaign battle, **Save** and **Load** are unavailable while targeting.
With default bindings, `Esc` during movement opens the System Menu and keeps the preview.
Use `X` to undo the move. Before casting, follow the returns above until Sarah is ready to
move at her starting tile. Open **System → Save**, choose a slot and confirm. **Save and Quit** lets you leave.
The Witch's **Continue** restores Sarah's move with 10 MP and the round's earlier actions intact.
You choose her destination and target again. After casting, wait for another eligible player
movement decision to save. The bonus battle (Battle00) cannot be suspended.
[Save access by caller](../../../../remake/docs/godot/host-ui.md#access-by-caller) ·
[Save points and compatibility](engine-content-and-debug.md#supported-ordinary-save-points)

<a id="2-core-screens-along-the-players-journey"></a>
<a id="opening-title-and-witch-save-slots"></a>
<a id="exploration-hud-objective-text-and-pickups"></a>
<a id="dialogue-portraits-and-skipping"></a>
<a id="party-prepare-shops-church-and-caravan"></a>

## What does Confirm mean outside battle?

Look at what the current page is asking you to decide.

- **Which journey?** In the [Witch menu](../../../../remake/docs/godot/presentation.md#opening-title-and-witch),
  the destination and name remain editable until **Start and save** writes the first record.
  Back from Continue returns to the Witch. Back from in-game Load returns to the System Menu.
- **What can I do here?** [Modern guidance](../../../../remake/docs/godot/objective-guidance.md) defaults to on.
  Where supported, it uses what the story has revealed. Pickup glints follow each map's own
  conditions. You can still [walk, talk and search](../../../../remake/docs/godot/field-and-shop.md#exploration-controls).
  In [skippable dialogue](../../../../remake/docs/godot/presentation.md#shared-story-dialogue-agreement),
  Cancel finishes the current segment and leaves the next decision or service to you.
- **Who has room?** Check each ally's four slots in
  [Member and Prepare](../../../../remake/docs/godot/field-and-shop.md#field-member-entry) before paying at a
  [shop](../../../../remake/docs/godot/field-and-shop.md#shop-services). After Taros, the
  [Caravan](../../../../remake/docs/application/caravan-services-design.md) can free a slot. If you deposit
  a special promotion item, retrieve it before visiting the
  [church](../../../../remake/docs/godot/field-and-shop.md#church-services). A joined ally must carry it.

<a id="3-input-readability-and-pacing-controls"></a>

## Shorten the wait and keep the choice

[Settings](../../../../remake/docs/godot/host-ui.md#system-menu) keeps one draft across categories.
Apply changes to [bindings and Confirm/Cancel](../../../../remake/docs/godot/input-remapping.md) before
relying on the new prompts. Prompts follow the active device. On larger windows,
[menu placement](../../../../remake/docs/godot/ui-design-language.md#relative-menu-placement-at-high-resolution-2457)
keeps commands near the play area. [Body text and hints](../../../../remake/docs/godot/ui-design-language.md#fixed-reading-sizes)
use 36 and 29 logical units respectively.

Hold speed shortens eligible playback. Text speed and [Battle Speed](../../../../remake/docs/godot/host-ui.md#battle-speed)
adjust reading time. Turn off battle animations to see results on the board without close-ups.
Switching away pauses play and audio by default. Returning to the window resumes the live game.
To close it and come back later, save first.
[Gameplay aids](../../../../remake/docs/godot/host-ui.md#gameplay-aids) · [Art and audio](art-and-audio.md)

<a id="4-current-capabilities-vs-proposals-vs-open-issues"></a>
<a id="4-current-boundaries-and-open-questions"></a>
<a id="5-basis-boundaries-and-contributor-links"></a>

## Which interactions can I count on?

The [page index](../../../../remake/docs/godot/ui-scene-review.md#ui-function-index) distinguishes available
controls from [design proposals](../../../../remake/docs/godot/ui-design-language.md#design-changes-and-regression-review).
Lightweight root command menus (`FieldMenu`, Shop root, Church root and Caravan root) stay
corner-docked to keep central NPCs visible, while Prepare and expanded Shop, Caravan, Blacksmith
and Church subpages open in the centered content workspace
([#2551](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2551)).
Actual Menu button hits near 4K and across mixed DPI remain **Unknown** in the
[reported desktop case](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434). A [Quit crash after a cold Map36 Continue](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577)
was observed with a particular candidate. Its cause remains unresolved.

The [campaign trace](../../../../remake/docs/capability-status.md#campaign-feature-trace) separates implemented
routes, selected content and tested play. Chapter support alone cannot establish guidance
coverage, reading comfort or physical device behavior.
For original rules, see [input](../../contracts/interface/input-system.md), [dialogue](../../contracts/interface/dialogue-system.md),
[services](../../contracts/party/service-interactions.md) and [saves](../../contracts/system/save-system.md).
[Design boundaries](../../documentation-roadmap.md#three-layer-boundary) ·
[Vision](../../game-vision.md#fidelity-and-modernization) · [Controls](../../../../remake/docs/player-guide.md) ·
[Design map](../../design-map.md) · [简体中文](../../zh-CN/synthesis/themes/ui-and-modernization.md)
