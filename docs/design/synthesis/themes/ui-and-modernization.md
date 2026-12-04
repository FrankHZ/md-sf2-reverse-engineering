# L2 · UI, UX, and Modernization Experience

The remake preserves tactical positioning, four-slot character inventories, town services, and
story-gated progression. Its desktop interface makes the next action easier to read, gives players
a way back before committing, and lets them adjust the pace of play.
[Remake Vision](../../game-vision.md#fidelity-and-modernization) ·
[Player & Controls Guide](../../../../remake/docs/player-guide.md)

## 1. Design Direction and Current Playable Scope

Use the [campaign trace](../../../../remake/docs/capability-status.md#campaign-feature-trace) and its chapter links
for implemented routes, the formally selected package and actual acceptance. These are different
boundaries; this theme does not maintain another campaign endpoint. UI previews, human review and
[text guidance](../../../../remake/docs/godot/objective-guidance.md) each have their own coverage.

## 2. Core Screens Along the Player's Journey

Keep focus visible and explain unavailable choices. Preview consequences where a purchase, save
replacement, or targeted action could cost the player something. A routine action such as battle
**Stay** can commit in one step. Each page defines when these choices are available and where Back
returns.
[Functional UI index](../../../../remake/docs/godot/ui-scene-review.md#ui-function-index)

### Opening, Title, and Witch Save Slots

Players can read through the opening and Witch greeting or use each scene's shortcut. Naming and
choosing a destination remain reversible until final Start writes the new journey. Continue and
in-game Load share slot history, with return paths that restore their own callers.
[Opening and Witch](../../../../remake/docs/godot/presentation.md#opening-title-and-witch) ·
[Save history by caller](../../../../remake/docs/godot/host-ui.md#access-by-caller)

### Exploration HUD, Objective Text, and Pickups

Free exploration leaves room to see the world and find things by walking, talking, and using
Search. **Modern guidance** is on by default. Short goal and next-step text follows disclosed
progress through areas with implemented guidance before and after the voyage. Chapter
implementation alone does not establish guidance coverage. Pickup glints help players notice items.
Each map determines which glints are eligible
independently of the current objective.
[Exploration](../../../../remake/docs/godot/field-and-shop.md#exploration-controls) ·
[Objective and pickup guidance](../../../../remake/docs/godot/objective-guidance.md)

### Dialogue, Portraits, and Skipping

Framed text and portraits give each speaker a readable turn. Confirm lets players read at their
own pace. Cancel can finish the current scripted segment, then hands control back at the next
decision or service. Opening and Witch keep their own entry controls.
[Shared story reader and choices](../../../../remake/docs/godot/presentation.md#shared-story-dialogue-agreement)

### Party, Prepare, Shops, Church, and Caravan

Use Member and Prepare to review the party and manage each ally's limited pack. Shops and Church
make the choice and price visible before commitment. After Taros, the Caravan adds formation
management and storage. Moving an item into storage frees space in a pack. Story checks that
require a carried item still need it in a joined member's pack.
[Member and Prepare](../../../../remake/docs/godot/field-and-shop.md#field-member-entry) ·
[Church](../../../../remake/docs/godot/field-and-shop.md#church-services) ·
[Shops](../../../../remake/docs/godot/field-and-shop.md#shop-services) ·
[Caravan](../../../../remake/docs/application/caravan-services-design.md)

### Battle Actions, Targeting, Undo, and Free Inspection

Preview movement to plan around terrain and range. Main Back lets you reconsider a legal stop.
Target Back keeps the chosen command context so you can revise a decision before spending a
resource. Cancel from Movement returns to the turn's origin and opens read-only inspection,
including the optional map. After a committed action, playback and result feedback lead back to
the next available decision.
[Decision and Undo](../../../../remake/docs/godot/battle-ui-composition.md#movement-preview-and-undo) ·
[Inspection](../../../../remake/docs/godot/battle-ui-composition.md#read-only-inspection-and-the-member-view) ·
[Playback and return](../../../../remake/docs/godot/battle-ui-composition.md#action-playback)

### System Menu, Settings, Save/Load, and Pause

Open the System Menu from its eligible play states. Settings collects changes in one draft so
players can adjust several categories before choosing Apply. Save and Load use settled control points
and deliberate confirmation to protect an existing journey. Background playback defaults to Off,
so switching away pauses gameplay and audio.
[System Menu and Settings](../../../../remake/docs/godot/host-ui.md#system-menu)

## 3. Input, Readability, and Pacing Controls

Keyboard, pad, and mouse share the same flow. Prompts follow the active input, and the Controls
editor can change bindings and the Confirm/Cancel convention. Fresh input at battle targets
protects deliberate selection. The **36-unit body and 29-unit action hints** give readers
predictable text. On larger clients, relative docking keeps the main menus within reach.
The design system owns both rules and compatibility with the retired Large Text preference.
[Controls](../../../../remake/docs/godot/input-remapping.md) ·
[Reading roles and preference compatibility](../../../../remake/docs/godot/ui-design-language.md#fixed-reading-sizes) ·
[Relative placement](../../../../remake/docs/godot/ui-design-language.md#relative-menu-placement-at-high-resolution-2457)

Hold speed accelerates eligible playback while held. Text and Battle Speed tune reading and
routine battle messages. Dialogue skip completes a scripted segment. The Battle animations
setting lets players bypass action close-ups while retaining the action's result and board
feedback. These choices give players ways to shorten waits while keeping decisions deliberate.
[Gameplay aids](../../../../remake/docs/godot/host-ui.md#gameplay-aids) ·
[Battle Speed](../../../../remake/docs/godot/host-ui.md#battle-speed) ·
[Art, Audio, and Original/HD Experience](art-and-audio.md)

<a id="4-current-capabilities-vs-proposals-vs-open-issues"></a>

## 4. Current Boundaries and Open Questions

Use the [functional UI index](../../../../remake/docs/godot/ui-scene-review.md#ui-function-index)
for implementation status and evidence by page. The central content area for Member, Prepare,
Shop, and Caravan is pending design and implementation ([#2551](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2551)).
Physical pointer delivery and mixed-DPI picking remain **Unknown** at the affected desktop
boundary ([#2434](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2434)).
The historical Quit failure and its current disposition belong to
[#2577](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577), rather than a candidate
or process snapshot in this overview.

For substantive visual choices, review one or two production pages with real style, geometry and
interaction; obtain the user's direction before migrating the page family. Routine defects do not
need another approval. Check pointer delivery in the current layout, then settle the central
workspace before Caravan icons and four-spell details. Map feedback can proceed independently
when shared files and execution resources are free.
[Review and dispatch rules](../../../../remake/docs/godot/ui-design-language.md#design-changes-and-regression-review)

## 5. Basis, Boundaries, and Contributor Links

The [original input](../../contracts/interface/input-system.md),
[dialogue](../../contracts/interface/dialogue-system.md),
[service](../../contracts/party/service-interactions.md), and
[save](../../contracts/system/save-system.md) contracts describe the original game.
The [three-layer boundary](../../documentation-roadmap.md#three-layer-boundary) explains how
those contracts inform remake choices. Human reading comfort, audiovisual judgment, original
hardware timing, and physical controller behavior remain **Unknown** beyond their named checks.

[Remake Design Map](../../design-map.md) ·
[Modern Engine, Content & Debug](engine-content-and-debug.md) ·
[简体中文](../../zh-CN/synthesis/themes/ui-and-modernization.md)
