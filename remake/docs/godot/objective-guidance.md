# Optional campaign text guidance

Modern guidance supplies objectives and next steps for the admitted chapter rules below and marks
eligible unclaimed field items. Content implementation and formal package selection do not imply
guidance coverage. [#2557](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2557) tracks
the remaining chapter gaps against this owner. Both aids use the
applied preference in [Settings → Gameplay aids](host-ui.md#gameplay-aids). Shared reading,
focus and composition rules live in the [UI design language](ui-design-language.md).
See [current checks](../verification/field-programs.md#objective-and-pickup-guidance) and
[historical observations](../evidence/field-program-verification-records.md#objective-and-pickup-guidance-records).

**Scope.** Pre-voyage and pickup work use Standard rigor. The northern extension uses High rigor
for cross-chapter disclosure, route availability and the selected package boundary. The guidance
uses the same query and panel across ordinary detours, defeat, EGRESS, revisits and Continue.
This page owns the projection and disclosure at those boundaries. The campaign owners below
supply playable routes and progress, and [#1578](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1578)
and [#2024](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2024) track the aid families.

On the selected Galam pair, Modern objectives reach the
[Force Sword and ordinary entry into Devil’s Head](#the-ancient-shrine-and-devils-head). The [Moun and Nazca](#moun-nazca-and-roft) and
[Grans road](#the-grans-road-from-roft) tables distinguish encounter disclosures, connected
field locations and the boundaries of earlier content.

## Guidance boundary redesign

[Design #2814](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2814) revises the
granularity of the entire objective panel, including already implemented chapters. **Standard**
rigor for this bounded design; implementation remains pending. The current UI and chapter tables
below still describe the shipped rules, including directions that this design removes. Their
route evidence remains valid, but their granularity is not a template for further coverage.

The panel should help a player remember the current story task after a break, a detour or a
retreat. It should leave local exploration and puzzle solving to the player. The design unit is
a disclosed task that can span several maps, not a room, traversal area or stretch of road.
This replaces the requirement to supply a distinct next step for every free-control segment.

### One stable task, an optional useful detail

The first paragraph states what the party is trying to accomplish. Keep it stable across ordinary
doors, stairs, rooms, crossroads and movement within that task. Change it when new information
changes the task, the party reaches a meaningful task destination, or the task is completed or
superseded. Arrival is meaningful when the player's purpose changes, not merely because a map
or setup ID changes. Use only names and intentions already disclosed to this party.

The second paragraph is optional. Include it only when it adds a necessary, already known
landmark or special interaction that the objective alone does not convey. Omit it when it would
repeat the goal or fill space with advice to return to the street, descend stairs, leave a shop,
continue exploring or use local services. Do not replace removed directions with generic filler.
The current two-paragraph consumer will need an explicit omission path during implementation;
an empty localization key is not the design contract.

Do not give tile coordinates, exact facing, sequences of doors or stairs, maze-layer solutions,
hidden switches, undisclosed rewards or future recruits. A broad disclosed destination such as
the northern door is useful; instructions for every fork on the way there are not. Explaining a
special interaction is appropriate only after the story has established its purpose. The guide
does not solve an undiscovered puzzle or reveal a hidden route merely because content supports it.

Location, working layout, inventory and content availability can still prevent a false or
unexecutable suggestion. They are eligibility checks, not a reason to author a new instruction
for every small area. Prefer one task shared across its relevant locations; keep a location
exception only when the player's actual purpose or necessary known action differs.

### Detours, retries and no pending task

An optional recruit, chest, shop, church or side trip must not automatically replace the main
objective. Visiting one does not require a new local objective. After defeat, EGRESS or Continue,
retain the unfinished disclosed task, such as returning to a known opponent; do not reconstruct
the route to it room by room. Meaningful completion retires that task. When no pending story task
is established, the panel may be absent instead of inventing a compulsory activity.

Preserve the current preference, read-only query, unique-result rule, ordinary-control visibility,
disclosure and actual content-admission checks. Do not revive stale tasks or direct the player
through an unavailable route. Pickup glints remain a separate aid and are unchanged. This redesign
adds no quest log, waypoint, navigation mode, help timer or persistent task state.

### Representative changes

These examples describe the intended granularity, not final localized strings. Apply each only
after its destination or purpose is disclosed.

| Situation | Existing or previously proposed detail | Redesigned boundary |
| --- | --- | --- |
| Tristan and its caves | Different west stairs, return stair and branch exits | Keep the disclosed shrine objective through the cave rooms; no stair itinerary. Before that disclosure, retain the investigation objective without naming the hidden destination. |
| Galam audience and onward travel | Upper room stairs, street, gate and bridge legs | The audience can change the goal to facing Geshp. Keep that goal across town and bridge; the already known road south of Galam can be a single useful detail. |
| Force Sword route | Aisle, chamber exit, stairs, exact statue approach and facing | Investigate the known shrine, then use the sword for its disclosed purpose. Do not publish the hidden passage or exact interaction tile as navigation. |
| Devil's Head labyrinth | A new direction at each area or layer | Seek the passage beyond the head; use the known northern door as an optional landmark. Both layouts share the task, leaving the maze solution to the player. |
| Refuge after retreat or a town side room | Local instructions to reach the road again | Keep the unfinished story task. No mandatory service or room-exit task is added. |

### Migration and acceptance

First consolidate existing pre-voyage and later rules around their disclosed tasks. Then extend
uncovered story tasks under [#2557](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2557).
Do not finish a new chapter by enumerating all of its rooms. Keep the detailed traversal facts
in chapter/verification owners; they prove reachability without prescribing player-facing copy.

At implementation, review representative ordinary journeys across several small areas within one
task, a meaningful new clue/completion, a detour and a retreat/Continue. The objective must remain
stable during the journey, change for the actual task transition, and permit the second paragraph
to be absent. Check disclosure and unavailable-content boundaries with their owning cases. Migrate
useful old behavior assertions without preserving obsolete wording or rebuilding a per-area test
matrix. This design-only change makes no new runtime or visual acceptance claim.

## UI, language and persistence

### Objective and next-step panel

- **Callers / entry.** The passive panel is available during ordinary field control, including
  a committed walking step, when Modern guidance is applied On and exactly one admitted rule
  supplies guidance. Opening the root [Adventure commands](field-and-shop.md#adventure-command-list)
  retains the same panel and text. Member, Prepare and the direct Magic and Item subpages
  cover it. Back from those pages returns to the launching command and refreshes guidance;
  closing Adventure returns to ordinary field control with the panel.
- **Regions & fields.** Two paragraphs show the localized goal and next step. A destination
  may be mentioned in either paragraph. The panel uses the
  [fixed reading roles](ui-design-language.md#fixed-reading-sizes);
  operation hints belong to the command and input surfaces. The current logical viewport must
  support gameplay. Measured width follows the copy
  up to the reading cap, with word/CJK wrapping. The panel uses a field corner and checks the
  player and arranged command bounds. The renderer expands its height to fit the wrapped text.
- **Actions.** The panel takes no keyboard, controller or pointer focus. Movement and facing
  stay with exploration. Adventure focus, Confirm and Back stay with the commands. The text
  supplies an action to take in the world. The panel has no selectable destination or waypoint.
- **States.** Off or uncovered/ambiguous progress hides the panel. It is also hidden while
  [dialogue or a scripted choice](presentation.md#shared-story-dialogue-agreement),
  [Search feedback](field-and-shop.md#field-search), a service, an automatic scene, battle,
  a stopped field or a host modal owns the view, including System Menu, Settings and
  [window recovery](host-ui.md#window-recovery). Return to ordinary field control requeries
  the current visit. Continue requeries after the restored field attaches using the currently
  applied preferences. A settled visit after boarding shows the cabin objective. Open-door
  progress at the shrine gate shows the northern entrance or the southern return according to the admitted interior.
- **Status & evidence.** Implemented. **Confirmed** at the named ordinary input, locale,
  menu, scene and Continue boundaries. **Unknown** at unobserved layouts and for player
  comprehension and physical-device readability. [Panel checks](../verification/field-programs.md#objective-panel-and-preferences) ·
  [Northern records](../evidence/field-program-verification-records.md#northern-guidance-record-2559)

### Modern guidance preference callers

- **Callers / entry.** Title/Witch and eligible in-game callers open the shared
  [Settings](host-ui.md#settings) and its [Gameplay aids page](host-ui.md#gameplay-aids).
  These callers share one preference. The Witch has no field aid to update until a field
  attaches. Settings opened through System Menu covers a mounted field until the return.
- **Regions & fields.** The Modern guidance / 现代引导 row and its description identify the two
  aids. On is the default, including when an older format-1 preference omits the field.
- **Actions.** Applied Off suppresses both aids. Applied On restores eligible projections
  when control returns. Draft editing, Apply, Cancel, defaults, lock conflicts and read-only
  overrides follow [the shared Settings contract](host-ui.md#settings). Closing Settings
  returns to the launching caller. Field guidance becomes visible once that caller releases
  the field.
- **States.** Draft changes leave the applied preference and language in force. Cancel or
  an unsuccessful write leaves the applied values intact. An explicit Off persists through
  New Game, Continue and restart. Changing the applied language refreshes both paragraphs
  in the current visit. When a rule supplies a companion, the display name honors
  player-entered names. [Name and spelling ownership](../application/localization-design.md#fixed-names-in-modern-guidance)
- **Status & evidence.** Implemented. **Confirmed** for the recorded preference and
  locale cases. **Unknown** for human preference and wording judgments.
  [Current preference checks](../verification/field-programs.md#objective-panel-and-preferences) ·
  [Historical panel records](../evidence/field-program-verification-records.md#pre-voyage-panel-and-preference-records)

## Field pickup glints

- **Callers / entry.** Ordinary field control with menus closed and applied Modern guidance
  On can show an eligible unclaimed item in the active traversal area. The visit must
  support field Search and the item must have a valid placement, working marker and clear
  receipt. A view following another entity suppresses the glints.
- **Regions & fields.** A small outlined warm star sits on the main map plane in Original and
  HD. Its fill and center pulse and Reduced flash holds them steady. The full mark must fit
  the legal field clip. A later map draw covering any stroke suppresses the whole mark.
  [World draw order](display-composition-contract.md#field-world-priority-is-not-one-number)
- **Actions.** The star is a passive mark. It takes no focus or click. Use
  [ordinary Search](field-and-shop.md#field-search) at a legal approach to attempt the pickup.
  A successful grant retires the glint through the actual receipt. A Full result leaves it
  eligible once ordinary control returns. Repeat Search keeps a claimed placement unmarked.
- **States.** Glints are hidden in Adventure and its subpages, during Search feedback or
  other field programs and under services, battle, stopped scenes and host/window covers.
  Empty placements, gold-only rewards and description callbacks have no star. Carry
  capacity, facing, distance to a Search side and collision along the approach have no
  bearing on visibility. Return or Continue uses the current area's placements, working
  layout and saved receipts. Switching language affects text surfaces and leaves the mark
  and its eligibility intact.
- **Status & evidence.** Implemented. **Confirmed** for the bounded school, shrine, prison,
  tower and docks samples, and the Galam roof and hold foreground exclusions. Distinct
  traversal areas separate packed rooms. **Unknown** for uncovered rooms that share a
  traversal area and for human visual acceptance. [Glint checks](../verification/field-programs.md#pickup-observation) ·
  [Glint records](../evidence/field-program-verification-records.md#pickup-glint-records)

## Ownership and disclosure

`GameSession.QueryFieldGuidance` reads current session/revision/map, ordinary field phase, selected
setup, existing flags and any content-specified area, follower or held item. It returns one result or
no coverage. Matching rules must be unique. The query leaves the clock, RNG, resources, encounters,
party, flags and saves intact. The projection and caller transitions are defined in the
[panel specification](#objective-and-next-step-panel).

`PrivateFieldGuidance` binds the pre-voyage rules. `PrivatePostVoyageGuidance` owns the post-voyage rules.
The generic query contains no campaign map/flag constants. Variant setup identity is selected with
the existing admitted `MapSetupSelector`. Source maps without setup selectors are supported.
Optional content areas distinguish packed home/school rooms and prison/tunnel/kitchen on the same
map. A rule may name a companion, but neither a name placeholder nor a live follower is mandatory.
F72 itself proves the completed Kazin guide disclosure after a return/load. Explicit follower
requirements remain supported for content that actually needs them. A rule can require the
presence or absence of one item. The query uses the field script’s joined-inventory lookup
before deciding whether exactly one rule matches.

The definition is immutable after admission and read-only to the UI. The save persists the
underlying campaign state from which the query derives guidance.
Later source completion dominates earlier tasks, including on detours and EGRESS returns. F6/Kiwi
and current follower presence do not gate the castle/tower goal. Astral’s F620, royal disclosure
F621 and reached tower intro F457 independently establish tower knowledge; none becomes a new
mandatory companion or conversation gate. F74 clearing at boarding removes
the aftermath rules immediately; F700 prevents a later save/revisit reviving any earlier rule
and establishes the earliest post-voyage phase.

## Actual coverage and precision

The original baseline is pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6` plus the registered
USA ROM. **Confirmed source structure / accepted remake content:** the
[opening chapter](../../../docs/design/synthesis/chapters/grans-opening/opening-through-battle01.md),
[commission](../../../docs/design/synthesis/chapters/grans-opening/battle01-return-through-battle02.md),
[Yeel](../../../docs/design/synthesis/chapters/grans-opening/battle02-outcome-through-battle03.md),
[house](../../../docs/design/synthesis/chapters/grans-opening/battle03-outcome-through-battle04.md),
[captivity](../../../docs/design/synthesis/chapters/grans-opening/battle04-outcomes-through-battle05.md),
[escape](../../../docs/design/synthesis/chapters/grans-opening/battle05-outcomes-through-battle06.md),
[return](../../../docs/design/synthesis/chapters/grans-opening/battle06-outcomes-through-battle07.md),
[tower aftermath](../../../docs/design/synthesis/chapters/grans-opening/post-tower-return-through-earthquake-entry.md)
and [docks](../../../docs/design/synthesis/chapters/grans-opening/earthquake-town-through-docks-departure.md)
own source symbols, exact callers and provenance. Their original natural reach/timing Unknowns
remain. The [ordinary campaign owner](../application/pre-voyage-campaign.md) separately owns the
admitted remake world, outcomes and actual connected routes; guidance admits none of those itself.

These coverage tables describe which reached states supply guidance and how much the aid
can disclose. `Fnnn` identifies internal story flags.

| Reached free-control boundary | Current goal and next destination/action | Precision / withholding |
| --- | --- | --- |
| Initial home, before F601/F602/F603 | Start the day; leave home. Outside, speak with mother near home. | Current room / known home; no King, messenger or mission spoiler. |
| Mother’s completed caller F601, before F602/F603 | Go to school; join classmates, or speak with the teacher when already downstairs. | School/room advice. Source483 discloses school; no future visitor. |
| F602, before F603 | Return to the classroom and join the lesson. | Class area/action, not the undisclosed messenger. |
| F603, before royal F605 | Visit Granseal Castle; north town exit / royal quarters. | Known castle and room role. |
| F605, before F608 | Join Astral in the castle hall. | Return from the royal room to the hall. Refusal does not advance it. |
| F608, before F401 | Follow Astral toward the tower; western stairs and real guard. | Castle passage advice; no enemy/encounter disclosure. |
| F401, before F501 | Enter Ancient Tower through the admitted castle/tower passage. | Same on defeat/EGRESS; no fabricated victory. |
| F501, before F609/F610 | Return to the King; tower return → royal room. | Actual changed setup, not the earlier guard invitation. |
| F609, before F610 | Speak with the royal party in the hall. | Hawel withheld until the commission returns. |
| F610, before F502 | Find Hawel near Yeel; leave town west, then travel toward Yeel. | The commission already disclosed Hawel; Jaha’s on-route scene stays ordinary. No Battle02 spoiler. |
| F502/F610, before F72/F612 | Find Hawel near Yeel; enter the village and ask villagers. | Withhold Kazin's offer until its caller returns. |
| F72, before F4/F612 | Visit Hawel with Kazin. In Yeel, use the north exit. On the overworld before F503, show “Route not available” as the next step. | Withhold the encounter and the approach through it. |
| F72/F503, before F4/F612 | Same goal. Head for Hawel's house entrance. | The admitted house route owns the actual warp. |
| F4/F612, before F504 | Go to the Ancient Shrine; leave Hawel’s house / continue south outside. | Source last line834 names **Ancient Shrine**, not Galam. No capture/ambush spoiler; coarse onward leg. |
| F504, settled prison before F661 | Find a way out of the cells; approach other prisoners. | Do not disclose the hidden tunnel or future Slade recruitment. Victory and special defeat converge only after real wake-up. |
| F661, before F662/F73 | Seek a way out; approach the stairs outside the cells. | The warning, not the guide, reveals a shortcut. |
| F662, before F73 | Find the known shortcut near the cells. | The warning has disclosed the passage. |
| F73 in prison interiors | Follow tunnel to kitchen; then leave kitchen / find a door to the castle grounds. | Actual physical area changes the local action on this same map. Revisit does not invent restored layout copies. |
| Castle grounds before F505, including Battle05 defeat/EGRESS | Leave Galam; head for the western castle exit. | Live current setup. Do not send an escaped party back through the original closed cells. |
| F505, before F506, including Battle06 retreat | Return to Granseal; southern Galam gate → drawbridge → countryside. | No mandatory Church event from Slade’s advice and no tower goal from F407 alone. |
| F506, before F620/F621/F457 | Find out what happened at Granseal Castle; town north exit / castle people. | Optional Kiwi accepted, declined or absent gives the same main goal. No early Elis destination from the full catalog. |
| F620, F621 or F457, before F507, including Battle07 EGRESS | Go to the tower; castle passage and connected tower portals. With the royal scene not yet heard, the hall advice can recommend speaking with that group. | Each is actual disclosure. A reached intro/retreat keeps the tower goal even without royal following or F506; do not restore old home/castle questions. |
| F507/F74/F640, including Map58 Continue | Leave the tower with the royal party; retrace passages toward the castle. | Restore the existing aftermath; no new aftermath save recipe. |
| Castle F507 before/after warning F622 | Cross castle; after the warning, leave through the south exit to get everyone safe. | No harbor instruction before the actual warning/town scene. F623 does not prematurely finish the escape. |
| Quake town after F624 | Reach Granseal docks through the safer east exit. | Source717–720 disclose the ship and east route. |
| Docks F507/F74/F640/F624 | Depart by ship; speak with the man beside the ship. | Actual actor138/old-man handler. |
| Docks No/cancel/revisit | Same disclosed goal; usable field requery. | No departure consumed, no new choice ledger or auto-acceptance. |
| Boarding / F74 clear | The dock objective ends. | Hide through the scene. At stable cabin control the post-voyage objective takes over. |

On other admitted pre-voyage travel maps the already disclosed goal remains, with the appropriate
return-to-castle/countryside/exit action. Partial/unrelated profiles, unadmitted setups, genuine
missing disclosure and inconsistent ambiguous rules remain uncovered. The later Yeel F650 setup and other absent content remain outside the admitted revisit coverage.

Next steps describe the disclosed route. Story progress can select “Route not available”, as it does
on Map66 before F503. Moving actors or local approach collision no longer replace authored text.
The ordinary map and interaction systems own travel legality, entrances and their labels.

## Post-voyage coverage and disclosure

[#2436](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2436) continues through the
first playable drought-state Pacalon visit. [#2558](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2558) continues north. The accepted
[Eastern Parmecia](../../../docs/design/synthesis/chapters/eastern-parmecia/chapter-overview.md),
[Southern Travel and Creed](../../../docs/design/synthesis/chapters/southern-travel-creed/chapter-overview.md),
and [Northern Travel](../../../docs/design/synthesis/chapters/northern-travel-mitula/chapter-overview.md)
tables own storyline order and link to the text, event and field evidence. The table below identifies
the guidance decisions within those tables. Expected samples are settled field states in the
selected campaign unless a scene owns the handoff.

| Chapter boundary and evidence | What the aid may say | Trigger, end and sample |
| --- | --- | --- |
| E1–E3 · [damaged ship](../../../docs/design/synthesis/chapters/eastern-parmecia/damaged-ship-plank-through-battle08.md) | Take the plank upstairs or approach the workers if already on deck. Once the first rescue attempt has happened, return to the worker for another attempt. | F700 starts the cabin rule. F458 proves the rescue request was heard. F508 ends the rescue goal, including on ship revisits. Check the cabin after No, settled deck, and the ship's defeat/EGRESS return. |
| E4–E7 · [founding](../../../docs/design/synthesis/chapters/eastern-parmecia/battle08-outcomes-through-new-granseal-handoff.md), [year-later assembly](../../../docs/design/synthesis/chapters/eastern-parmecia/new-granseal-castle-year-later-control.md), [Peter](../../../docs/design/synthesis/chapters/eastern-parmecia/peter-castle-audience-through-town-return.md) | Explore the rebuilt town, then go to the castle audience after Peter is invited. The audience discloses the eastward journey with Peter and Volcanon. | Founding and the assembly run as scenes. F707 returns control, F701 establishes the invitation, and F702 establishes the eastbound mission. Check the castle landing, town, backtrack to the audience and Town Church retry. |
| E8–E11 · [Ribble welcome](../../../docs/design/synthesis/chapters/eastern-parmecia/battle09-outcomes-through-ribble-welcome.md), [east road](../../../docs/design/synthesis/chapters/eastern-parmecia/ribble-may-through-battle10-admission.md), [cave](../../../docs/design/synthesis/chapters/eastern-parmecia/east-shrine-return-through-battle11-admission.md) | Travel east with Peter. Ask for the mayor on an initial Ribble visit or leave south for the east road. Take the road north and look for a pass. Directions dialogue can name the cave, but it has no persistent flag. | F509 opens the post-road leg. F708 changes local advice, and F510 replaces it with the cave journey even on a village revisit. F8/May and F77/the optional East Shrine conversation do not gate it. F511 switches the west cave exit onward toward Polca. |
| E12–E15 · [mountain](../../../docs/design/synthesis/chapters/eastern-parmecia/polca-fairy-through-battle12-admission.md), [Bedoe](../../../docs/design/synthesis/chapters/eastern-parmecia/bedoe-king-address-through-first-audience.md), [king's choice](../../../docs/design/synthesis/chapters/eastern-parmecia/volcanon-return-through-bedoe-king-choice.md) | Leave Polca east and climb to Bedoe. Seek the king, follow the shrine invitation and return to the king after the shrine. Mention Creed only after the king's agreement. | F512, F720/F721 and F722 distinguish commitments already reached. F799 ends the repeatable king choice. F711 can come from an optional fairy rescue, so it cannot stand in for F722. The hatchling is separate. |
| E16–E20 · [raft grant](../../../docs/design/synthesis/chapters/eastern-parmecia/battle13-outcomes-through-polca-raft-grant.md), [Oddler](../../../docs/design/synthesis/chapters/eastern-parmecia/polca-oddler-choice-and-following.md), [launch](../../../docs/design/synthesis/chapters/southern-travel-creed/polca-raft-boarding-through-south-parmecia-entry.md) | Return to Polca for the promised raft, speak with the mayor again as needed, then head south and board the parked raft. Travel downriver toward Creed. | F799 keeps the return goal after defeat/EGRESS to Bedoe. F513 opens the mayor's task; F716 owns the grant across reentry. F717/F718 affect the local southbound handoff. No need to track the finite mayor talks in new state. An existing raft berth, ride and Luke's automatic scene retain their normal owners. |
| S1–S4 · [Hassan landing](../../../docs/design/synthesis/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md), [shrine and Panel](../application/east-shrine-panel.md), [Ribble tree](../../../docs/design/synthesis/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) | Land near Hassan. Cross the desert, seek the grandfather, then take him to the gate. Search the Hall without revealing the chest contents. Once obtained, bring the Panel to Ribble, use it at the hollow tree and search the chamber on that side. | F516 marks the open river, F514 the desert, F729 the escort, F515 the Hall return, F152 the Panel, F731 the tree and F147 the Sword. An early F729 skips the desert advice after the river opens and keeps the known gate as the goal. F515 ends the escort even though F77 clears. A full pack leaves the appropriate chest task pending. |
| S5–S7 · [Rohde](../../../docs/design/synthesis/chapters/southern-travel-creed/hassan-ancestry-and-rohde-caravan-choice.md), [Taros](../application/taros-caravan.md), [Caravan](../application/caravan-travel.md) | Show the sword in Hassan. Retry the offer if declined. Follow Rohde west and equip the sword on Bowie for Taros. Then use the Caravan to cross the dry riverbed west. | F147 starts the Hassan task, F725 finishes the offer, and F518 ends the shrine objective. F517 does not turn a road win into a shrine win. F727 can shorten a proposal after No. F12/Rick never gates Caravan travel. |
| S8–S10 · [village fork](../application/battle19-village.md), [Harpy Pond](../application/harpy-pond-approach.md), [Elric and the cave](../application/fairy-cave.md) | Follow the west road, then investigate the cry at the pond and rescue the captive after the party sees him. Bring Elric alive to the rock; cross Fairy Cave west toward Creed after it opens. | F519 is independent of village entry and the pond. The pond map supplies local disclosure, F520 marks the rescue, F751 the passage, and F521 the Devil's Tail win. The doorway needs living, joined Elric in either formation. Text can state the rule without claiming his current HP. The Fairy Woods optional battle shares the regional goal. |
| S11–S13 · [mansion](../application/creed-mansion-entry.md), [Chessboard](../application/desktop-battle22.md), [Balloon and Floor World](../application/cotton-balloon-floor-world.md) | Enter the mansion, continue past Goliath, seek the Desktop King, and approach the chessboard after permission. Claim the Balloon from its chest; use it on the ledge, then cross toward the burrow. | F774, F777, F522, F212 and F779 distinguish these steps. F522/F778 do not grant F212. A Desktop defeat returns to the king's domain; a Floor World retry retains the spent balloon and stays on the floor. |
| S14–S16 · [restoration](../application/creed-restoration.md), [consultation](../application/evil-spirit-consultation.md), [hall](../application/creed-no-recruit-exit.md), [mine](../application/dwarven-mine-cannon.md) | Leave the burrow for the mansion. Follow Creed downstairs after restoration. Talk to the Fairy and choose one companion to clear the hall, in either available order. After the farewell go north with the Fairy. Ask the dwarf again if Bowie needed to make room. | F523, F783 and F784 govern return, restoration and consultation. F785/F787 can occur in either order and F786 completes departure. F760/F761 distinguish recovery and the actual gift. Clearing F69 at the mine never restores the Fairy objective. |
| N1–N6 · [audience and Dynamite](../application/new-granseal-return.md), [cliff](../application/north-cliff-rohde.md), [North Cave](../application/battle25-north-cave.md) | Report Elis's fate, then ask the inventor about the Cannon. Bring Cannon and Dynamite in joined packs to North Cliff. After a refusal, correct custody and visit town before retrying. Use the opened entrance and exit the cave north. | F805 completes the independent audience; F761 completes the mine gift. If the audience occurred first, the gift remains pending. F804 starts the cliff task, F750 replaces it with the cave, and F525 establishes the route north. F524 marks a road victory, not an item test. Janet does not gate the cliff. The west and north sides of Map48 have distinct routes. |
| N7–N9 · [Ketto](../application/ketto-town.md), [Higins](../application/battle26-higins.md), [Pacalon](../application/pacalon-first-visit.md) | Continue east toward Pacalon, with an optional stop in Ketto. After F526, follow Higins's request. With the north road admitted, visit the castle or leave town south and take the north road. | The road outside town serves both arrival and departure. The town entry and the request to help Mitula have no lasting disclosure flag. F810 belongs to the optional centaur scene. Older packages without the north road retain the Pacalon endpoint. |

### Pacalon to Mitula Shrine

[#2558](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2558) covers the accepted
[Battle27 road](../application/battle27-tristan-approach.md), [Battle28 bridge](../application/battle28-bridge.md),
[Tristan and caves](../application/tristan-first-visit-and-caves.md) and
[Battle29 exterior](../application/battle29-mitula-exterior.md). Older Battle29 selections end at the exterior gate.
These owners supply the accepted routes, story boundaries and return anchors.

| Reached free-control boundary | Current goal and next action | Disclosure and return contract |
| --- | --- | --- |
| F526, before F527 | In Pacalon, ask at the castle or leave town south. On the drought overworld, visit Pacalon or take the road north. On the northern road, follow it onward. | F427/F477 can survive defeat or EGRESS to either Pacalon refuge. They preserve the approach goal. The castle's spoken request has no durable flag, so the guide keeps its exact content private. |
| F527, before F528 | Cross the bridge. From the northern road, approach the crossing. On the bridge, continue across. | F428/F478 alone leave the crossing pending. F527 retains the crossing goal on retreat to Pacalon. A package ending before the bridge retains its own route boundary. |
| F528, before F529 | Go to Tristan, which the bridge aftermath names. Leave the bridge east. On the western bank use the bridge, and on the far bank go north to town. | First and repeat bridge returns use the current position and durable result. The east-side route requires the actual executable town entry. Before completion, a legal visit already in Tristan or its caves gets local advice without assuming bridge victory. |
| Settled Tristan and caves, before F529 | In town, ask about the caves or use the middle cave entrances. In the caves, the main passage leads north. Use the west stairs, return stair from the upper east passage, east exit of the lower east branch, or lower west exit to town as appropriate. | Tristan's conversations and services have no shrine-knowledge flag. Physical position supplies the advice. No optional talk, chest, Search or recruitment is a prerequisite. The cave-only package stops at its cave-side boundary. F429/F479 alone never bind a victory or restore a completed Pacalon or bridge objective on return. |
| Exterior with F840 and F801 clear | Approach the north gate, or return south through the caves. | A settled exterior visit supplies the location. F529 proves Battle29 victory independently of the door. The actual door caller owns any further disclosure, and its dialogue hides guidance. |
| Exterior after the door, or changed door flags | With F840, show the playable endpoint and the southern way back. With F801 held and F840 clear, the way inside is unavailable and the southern route remains. | F840 is the passable copy. F801 is the scene-return latch. A changed flag pair establishes neither a missing flag nor a new victory. The ordinary completed state retains the endpoint on the journey back. |

Text may describe an action the current locale makes apparent, such as approaching the deck
workers or following a road. Specific later disclosures use their actual flags. Regional advice
remains available from other admitted field locations without prescribing an unverified route
between arbitrary maps. Each phase expressly excludes later durable boundaries and local
alternatives are disjoint. Optional flags and visit counters appear only where they distinguish
useful local advice. Map, warp, save and encounter admission stay with the campaign and persistence owners.

### Rain return and the Moun approach

F530 enables the admitted rain setups in Tristan and Pacalon. Tristan offers the square before
the local scene and services afterwards. The caves retain their room-specific exits. With the
shrine interior admitted, guidance covers its rooms, optional Taya and the south return.
With Battle31 and the castle caller admitted, Frayja’s offer leads from the castle to the
town encounter. On a completed Pacalon return, the Battle32 route and its programs open advice
for the southern exit and the Moun road. F532 directs the party to Moun if the actual entrance,
local maps and Battle33 programs exist. Older selections describe their own endpoint.
[Rain return](../application/battle30-mitula-shrine.md) · [Pacalon](../application/battle31-pacalon-return.md) ·
[Moun road](../application/battle32-jaro-moun-approach.md)

### Moun, Nazca and Roft

| Reached ordinary control | Objective and next step | Admission, disclosure and superseding progress |
| --- | --- | --- |
| Moun before restoration | With the town encounter pending, go to the square or upstairs. After victory, look for the survivors downstairs. | F433 admits the fight even on a completed repeat. F533 is victory, F833 removes the rock and F830 restores the population. On a Moun-only package, restored visits offer services, the eastern return and the real western boundary. |
| Restored Moun and the approaches, before the voyage | Return upstairs from the underground rooms, leave through the west gate and follow the road into Nazca. From the eastern approach, cross town first. A retreat to a northern refuge keeps the appropriate return leg. | Requires the admitted western scroll, Nazca entrance and the Battle34 route and opening. The Gyan membership bit adds no condition. On the Nazca side, a held unlock points to the site; after its opening, a retry can name the fight. An unarmed site permits exploration. F434 or the intro alone never announces a victory, ship or Orb. |
| Victory and return to the Nazca site | Return to the site and board in its northwest corner. In Moun, a party still seeking someone who knows the ship can look downstairs. | First victory awards the Sky Orb before F534. The hidden Orb sprite, follower and F534 alone never establish current custody. Boarding needs the real boarding program and ship visit. A held repeat unlock still selects the encounter on entry. |
| Cabin before departure | With the ship expert, stand to the right of the cockpit, face left and use the carried Sky Orb from Item. Without his help, take the eastern exit and ask in Moun. | The cockpit callback reads item, tile, facing and F836. The exit remains available. Neither following F76 nor formal membership F26 substitutes for F836. No destination incident is disclosed. |
| Cabin after F999 | Check on the crew or leave by the eastern exit. After Astral leaves, use that exit. | The alternate setup and post-crash return replace boarding and Item Use. Talking to Astral is optional. The exit runs the Map55 initializer and returns walking control on the western side of Map75. |
| Crash site, Dojo and western road | Head west. The Dojo offers an optional priest stop. From its inner room take the passage outside first. Continue west after a retreat, or follow the road in the Roft region. | Requires the connected destinations and their programs. F999 separates the western crash site from the old Moun approach. Neither joining Sheela nor visiting the priest advances the route. F435/F485 can survive retreat. F535 supersedes the pending road objective. |
| Roft and the western boundary | On the Roft-only selection, visit the settlement after F535. In town, visit residents, shops or priest, or leave by the south exit. Return to the street first from a side room. | Entry works even before F535. The greeting sets F910 and retires the old invitation. Petro and both Zynk recruitment routes are optional. When the western crossing and the flower field are admitted, the following table takes over after the road victory, including at an unvisited Roft. |

The [Moun restoration](../application/battle33-moun-restoration.md),
[Sky Orb and voyage](../application/battle34-nazca-voyage.md) and
[Roft return](../application/battle35-roft-return.md) owners identify the source scripts,
admitted encounters and local exits. **Unknown** at these boundaries are native panel readability
and human comprehension.

### The Grans road from Roft

| Reached ordinary control | Objective and next step | Admission, disclosure and superseding progress |
| --- | --- | --- |
| Roft, its road and the western approaches | Visit the shops or priest if desired. Leave town south and take the western crossing northwest of Roft. From the Dojo, return to the grounds and follow the road west. | F535 hands off the Roft road. F910, F76 and F26 are independent. F436, F440, F442 and F443 can all be set by the crash. They disclose no opponent. The west scroll, both flower-field entrances and returns, and the Battle36 opening must exist. |
| Flower-field entrances before victory | From the Roft side, turn south into the field. On the other side, enter from the south. Once the fight has been seen, return to the Prism Flowers. A visit to an unarmed field can use either exit. | The local entrance works independently of a Roft visit or Battle35 victory. F486 with the F436 encounter armed permits the retry. F536 ends it. A paid return to the Roft church keeps the known objective. The disconnected eastern spur and village island on Map77 have no outgoing road advice. |
| Flower field after F536 and road beyond it | Cross the field and leave at its south end. Continue south from the lower landing. After meeting the Red Baron, a retry names him. | The first victory scene names the Red Baron. F487 records his own opening independently of F536. Only the Battle37 aftermath reveals his identity. These rows require the Battle36 outcome, the Map77 zone and the Battle37 opening. A selection ending at the flower field retains its local exits. |
| Southern crossing after F537 | Follow the road southwest to the crossing. On the Galam pair, enter the north gate and leave town through the southern gate. On the earlier ending pair, explore the northern approach or go back north. | The Battle37 outcome, paired scroll and Battle38 caller admit the road. Through-town directions also require the mounted late visits, the open drawbridge and its audience, departure and return routes. |
| Geshp retry and the road after F538 | With F488 and F537, return to face Geshp. After the outcome, follow the road south. Name the Ancient Shrine when the party knows it from Kazin’s visit to Hawel’s house. | F438 is the encounter request. F488 records its opening. F538 completes it. The shrine direction requires the admitted Battle38 outcome and southern Y28 caller. F4 and F612 supply Kazin's earlier disclosure. Without it, the route remains geographical. The farewell itself gives no shrine instruction. |
| Earlier refuges and later returns | From Roft or the Dojo, the current goal retains the local exit. Earlier refuges without a connected post-crash return, including Moun, have no road guidance. | Battle39 entry or victory, the sword passage, extraction or head opening, subsequent encounter progress, the ending and Battle00 retire these road objectives. None of these returns restarts Nazca. |

The chapter owners document the actual [flower-field entrances and outcome](../application/battle36-prism-galam.md),
[Red Baron opening and return](../application/battle37-red-baron.md),
[Geshp crossing and aftermath](../application/battle38-geshp.md) and
[southern shrine approach](../application/battle39-ancient-shrine.md).
**Unknown:** Uninterrupted travel through late Galam from an inherited save, native readability and player comprehension.

### Through Galam to the drawbridge

This extension uses Standard rigor. The town, castle and bridge share early map IDs. The content
binding uses the F530 visit bodies and their actual programs and exits. F999 opens the north gate
and F611 lowers the bridge. The previous ending pair declares the same selectors but lacks the
late visits. Its northern approach remains the boundary. [Late visit](../application/galam-late-return.md)

| What the player has learned | Current goal | Next step at free control |
| --- | --- | --- |
| Red Baron defeated, first approach | Continue south across Grans. | Enter Galam through the north gate. Leave the grounds, shops or church by the southern gate. |
| Detour inside the castle | Keep the current road goal. | In the prison, take the west ladder to the cellar. Use the northeast stairs to the kitchen, then return to the grounds. The throne room and treasury vestibule have doors to the grounds. Retrace the stairs from the upper rooms or east wall landing. The isolated west wall pocket has no demonstrated route to the town gate. |
| Drawbridge audience completed, first battle opening still unseen | Face Geshp on the road south of Galam. | Cross the bridge and take its southern exit. From the upper room, descend the western stairs first. The audience names Geshp and gives him his orders. Its completed return sets F920. The bridge keeps the same route whether Zynk follows, leaves at Y22, has joined, or is absent. |
| Geshp's battle opening seen (F488) | Return to face Geshp. | A paid return to Roft points out of Roft. A return to the recorded Galam church points to the southern gate. F910, F76/F921 and F26/F58 govern separate visits and party roles. |
| Geshp defeated (F538) | Continue south, naming the Ancient Shrine only with F4 and F612. | Take the local exit back to the road south of the drawbridge. The Battle39 opening hands off to the shrine rules below on the selected pair. |

**Confirmed:** Repeated queries at ordinary control preserve the session snapshot. A v6 field
record restores the Galam retry and local direction. Story, church and battle waits hide the aid.
[Managed checks](../verification/field-programs.md#late-galam-guidance)

### The Ancient Shrine and Devil’s Head

This Standard extension follows the existing Galam and Roft roads. It binds the shrine
attraction, menu Search and mandatory receipt, the head’s Search, opening and reentry programs,
and their map connections. The Battle39-outcome pair still has the approach directions.
Its shrine scripts stop at the earlier content boundary. [Chapter evidence](../application/battle39-ancient-shrine.md#the-force-sword-and-devils-head)

| Reached state | Main objective | Local next step |
| --- | --- | --- |
| Geshp defeated, Battle39 opening unseen | Travel south. Kazin’s F4/F612 disclosure names the Ancient Shrine. | Follow the road south from the drawbridge. F439 alone supplies no opponent name. |
| Hydra’s opening seen (F489), battle unfinished | Return to face the Hydra. | From the recorded refuge, follow its local exit. South of the drawbridge, the western path crosses the battlefield. |
| Battle39 victory (F539) | Continue to the shrine if known, or explore the southern ruins. The victory has an empty after-program. | Approach the southern ruins from below, cross the grounds and enter the north door. The separate eastern approach leads to the statue when the F508 layout supplies its entrance. |
| In the ruins before extraction | Investigate the shrine. After the light reveals a passage (F901), follow it. | In the entrance hall, take the west stairs. Explore the aisle south of the stairs. The revealed opening is in the eastern aisle. In the rock chamber face the rock and choose **Search**. At the closed statue, examine it and look for the other ruins farther south. |
| Carrying the Force Sword | Seek the tower door after the extraction caller (F902). A carried sword also permits investigating the head before that disclosure. | Return from the chamber through the southern passage, then the western stairs and entrance hall. Approach the head from the east. Stand directly south of the statue, face north and use the sword from its holder’s pack. |
| F902 held, sword absent from joined packs | Locate the Force Sword. | At the closed statue, check whether the sword is in the Caravan depot. Search in the shrine has already been exhausted. |
| Head opened (F930), including reentry | Enter the open passage on the selected pair. | Walk north through the statue to enter Map28. This direction also applies with an empty pack and Lemon absent. |

**Confirmed:** Ordinary field commands carry one party from the southern Map66 entrance through
extraction, Give, current-format field capture/restore, opening, reentry and the Map28 landing.
An independent local head visit uses an unequipped sword held by a fallen reserve with F539 and
F902 clear. Lemon’s joined, active and follower flags have separate owners. Battle40 and later
tower, ending and bonus progress suppress these rules. [Managed reproduction](../verification/field-programs.md#force-sword-guidance)

Implemented directions end at the Map28 landing. The tower, ending and Battle00 remain later guidance work.
**Unknown:** Native readability, natural Battle39 victory and uninterrupted travel from a prior
chapter save. The inherited Moun boundary remains with the [Grans road](#the-grans-road-from-roft).

### Inside Devil’s Head and the Battle40 return (planned)

The first line states the party’s known objective and remains stable across the labyrinth,
adjacent rooms and refuge visits. A second line is optional: include a disclosed landmark or
necessary action only when the objective does not already express it. For either maze layout,
“Look for the door on the north side of the labyrinth” can supply that missing destination;
ordinary area changes do not generate another instruction. The southern entrance remains a
safe return for the labyrinth-only predecessor, not a recurring navigation prompt.
[Verified traversal on both layouts](../application/battle39-ancient-shrine.md#crossing-from-the-south-landing)

| Reached state | Proposed guidance |
| --- | --- |
| First visit, opening unseen | Seek the passage beyond the head. At the north door, suggest crossing the threshold only when the content admits Map54. The labyrinth-only predecessor offers the southern way back. F440 arms the encounter. The opening dialogue discloses the opponent. |
| Unarmed visit beyond the door, before victory | Explore the area beyond the door. The southern exit leads back into the labyrinth. |
| Known retry (F490 seen, F440 armed, F540 clear) | “Return to face Odd Eye.” Keep the same unfinished objective at either recorded refuge and on the return journey. Omit the second line unless a necessary disclosed fact is missing; do not add separate Roft/Galam exit directions. |
| After victory (F540) | Retire the retry. Once walking resumes on Map54, point to the northern tower entrance when the route to Map56 is admitted. Map56 entry hands off to the tower chapter. |

F387 and F388 change the battlefield terrain. Later tower, ending and bonus progress retire
these directions. Show them at ordinary field control under the existing guidance preference.
[Opening and return](../application/battle40-odd-eye.md#from-the-labyrinth-door-to-the-first-menu) ·
[Tower entrance and refuge](../application/battle41-ancient-tower.md#entering-and-traversing-the-tower)

## Pickup observation

[Current fixture and pickup observer](../verification/field-programs.md#pickup-observation)

## Verification and direct replay

[Current guidance checks and controlled start routes](../verification/field-programs.md#objective-and-pickup-guidance)

### Northern guidance verification

[Northern fixtures and procedure](../verification/field-programs.md#northern-guidance-verification) ·
[Northern results and failed observations](../evidence/field-program-verification-records.md#northern-guidance-record-2559)

### Post-voyage presentation samples

[Cabin and Pacalon records](../evidence/field-program-verification-records.md#post-voyage-cabin-and-pacalon-records-2436)

#### Native reproduction

[Native guidance launcher](../verification/field-programs.md#native-guidance-launcher) ·
[Post-voyage native cases](../verification/field-programs.md#post-voyage-native-cases)

### Pre-voyage layout and handoff

[Current disclosure and panel checks](../verification/field-programs.md#objective-panel-and-preferences) ·
[Pre-voyage records](../evidence/field-program-verification-records.md#pre-voyage-panel-and-preference-records)

### Text-only observation

[Current panel and preference checks](../verification/field-programs.md#objective-panel-and-preferences) ·
[Versioned two-paragraph records](../evidence/field-program-verification-records.md#two-paragraph-and-yeel-records)
