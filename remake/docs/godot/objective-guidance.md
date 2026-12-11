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

On the selected Late Search pair, Modern objectives reach the
[final tower](#devils-head-through-the-final-tower) and
[Granseal bedside choice](#granseal-the-royal-council-and-the-bedside-choice). The [Moun, Nazca and Roft](#moun-nazca-and-roft) and
[Grans road](#the-grans-road-from-roft) tables distinguish encounter disclosures, connected
field locations and the boundaries of earlier content.

## Guidance boundary redesign

[Design #2814](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2814) revises the
granularity of the objective panel across the campaign. The **Standard** contract covers the
rule bindings, projection and paragraph text. The chapter and verification owners retain the
evidence for actual traversal.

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
A missing detail is represented by a null route key. The panel displays the objective alone
and queries localization only for keys supplied by the matching rule.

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

Existing pre-voyage and later rules share this task boundary. Extend uncovered
story tasks under [#2557](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2557).
Do not finish a new chapter by enumerating all of its rooms. Keep the detailed traversal facts
in chapter/verification owners; they prove reachability without prescribing player-facing copy.

Review representative ordinary journeys across several small areas within one task, a
meaningful clue or completion, a detour and a retreat or Continue. The objective must remain
stable during the journey, change for the actual task transition, and permit the second paragraph
to be absent. Check disclosure and unavailable-content boundaries with their owning cases. Migrate
useful old behavior assertions without preserving obsolete wording or rebuilding a per-area test
matrix. The linked verification owner gives the current checks. Its historical records retain
observations made with earlier panel wording.

## UI, language and persistence

### Objective and next-step panel

- **Callers / entry.** The passive panel is available during ordinary field control, including
  a committed walking step, when Modern guidance is applied On and exactly one admitted rule
  supplies guidance. Opening the root [Adventure commands](field-and-shop.md#adventure-command-list)
  retains the same panel and text. Member, Prepare and the direct Magic and Item subpages
  cover it. Back from those pages returns to the launching command and refreshes guidance;
  closing Adventure returns to ordinary field control with the panel.
- **Regions & fields.** One paragraph shows the localized objective. The optional second
  paragraph supplies the rule’s detail when present. The panel uses the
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
  the current visit. Continue requeries after the restored field attaches using the applied
  preferences. Boarding gives way to the cabin objective. The shrine gate distinguishes an
  admitted interior from a selection that ends at the exterior.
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
  New Game, Continue and restart. Changing the applied language refreshes the current objective and any detail. When a rule supplies a companion, the display name honors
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
Optional content areas can keep rules inside connected parts of packed layouts. The
prison routes and the disconnected overworld regions use these eligibility bounds. A rule may name a companion, but neither a name placeholder nor a live follower is mandatory.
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

| Reached boundary | Current task | Disclosure or admission |
| --- | --- | --- |
| Opening before F603 | Start the day. Go to school after F601 and join the lesson after F602. | The actual callers establish the school and lesson. |
| F603, F605, F608, F401 | Visit the castle, join Astral, follow him to the tower, then enter it. | Each task persists while traversing the admitted passages. A defeat or EGRESS retains the known tower task. |
| F501, F609, F610 | Return to the King, hear the royal party, then find Hawel near Yeel. | The commission discloses Hawel. Battle02 victory and optional on-route scenes keep the same goal. |
| F72, then F503 | Visit Hawel with Kazin. Map66 can report that the route is unavailable until F503. | F72 owns the companion disclosure. The house entrance belongs to the admitted route. |
| F4 and F612 | Go to the Ancient Shrine. | Hawel’s final line names the shrine. |
| F504, F661, F662, F73 | Escape the cells and then Galam. The warning can add the known shortcut until the tunnel opens. | The escape continues through connected interior areas and the castle grounds. A closed or disconnected route cannot promise an exit. |
| F505, F506, F620/F621/F457 | Return to Granseal, investigate its castle, then go to the tower. | Optional Kiwi and royal following leave the disclosed task intact, including on a return. |
| F507/F74/F640, F622 and F624 | Leave the tower, get everyone to safety after the warning, and reach the docks once disclosed. Arrival at the docks hands off to departure. | Docks staff remain a useful detail. No/Cancel preserves the departure task. Boarding clears F74 and the cabin is the next settled task. |

Unadmitted setups, missing disclosures and ambiguous rules remain uncovered. The later Yeel
F650 setup and other absent content remain outside the admitted revisit coverage.

## Post-voyage coverage and disclosure

[#2436](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2436) continues through the
first playable drought-state Pacalon visit. [#2558](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2558) continues north. The accepted
[Eastern Parmecia](../../../docs/design/synthesis/chapters/eastern-parmecia/chapter-overview.md),
[Southern Travel and Creed](../../../docs/design/synthesis/chapters/southern-travel-creed/chapter-overview.md),
and [Northern Travel](../../../docs/design/synthesis/chapters/northern-travel-mitula/chapter-overview.md)
tables own storyline order and link to the text, event and field evidence. The table below identifies
the guidance decisions within those tables. Expected samples are settled field states in the
selected campaign unless a scene owns the handoff.

| Chapter boundary and evidence | Current task | Disclosure and admission |
| --- | --- | --- |
| E1–E3 · [damaged ship](../../../docs/design/synthesis/chapters/eastern-parmecia/damaged-ship-plank-through-battle08.md) | Help the ship’s crew. The plank is a useful detail across the cabin and deck. After the rescue request, keep the rescue task through retries. | F700 starts the cabin rule, F458 records the request, and F508 retires it, including on ship revisits. |
| E4–E7 · [founding](../../../docs/design/synthesis/chapters/eastern-parmecia/battle08-outcomes-through-new-granseal-handoff.md), [year-later assembly](../../../docs/design/synthesis/chapters/eastern-parmecia/new-granseal-castle-year-later-control.md), [Peter](../../../docs/design/synthesis/chapters/eastern-parmecia/peter-castle-audience-through-town-return.md) | Visit the rebuilt town, attend the castle audience with Peter and then travel east with him. | F707 returns control, F701 establishes the invitation, and F702 establishes the eastbound mission. |
| E8–E11 · [Ribble welcome](../../../docs/design/synthesis/chapters/eastern-parmecia/battle09-outcomes-through-ribble-welcome.md), [east road](../../../docs/design/synthesis/chapters/eastern-parmecia/ribble-may-through-battle10-admission.md), [cave](../../../docs/design/synthesis/chapters/eastern-parmecia/east-shrine-return-through-battle11-admission.md) | Travel east with Peter, then find a route north and continue to the mountain. | F509 preserves the eastbound task; F510 and F511 supersede it. The Ribble welcome, May and the optional East Shrine conversation leave the objective intact. |
| E12–E15 · [mountain](../../../docs/design/synthesis/chapters/eastern-parmecia/polca-fairy-through-battle12-admission.md), [Bedoe](../../../docs/design/synthesis/chapters/eastern-parmecia/bedoe-king-address-through-first-audience.md), [king's choice](../../../docs/design/synthesis/chapters/eastern-parmecia/volcanon-return-through-bedoe-king-choice.md) | Seek the king of Bedoe, visit Volcanon at his request, and return to the king. | F512, F721 and F722 distinguish the tasks. F799 ends the repeatable king choice; optional F711 does not establish that progress. |
| E16–E20 · [raft grant](../../../docs/design/synthesis/chapters/eastern-parmecia/battle13-outcomes-through-polca-raft-grant.md), [Oddler](../../../docs/design/synthesis/chapters/eastern-parmecia/polca-oddler-choice-and-following.md), [launch](../../../docs/design/synthesis/chapters/southern-travel-creed/polca-raft-boarding-through-south-parmecia-entry.md) | Seek the promised raft, then journey downriver toward Creed. After the request is heard, the mayor is a useful detail. | F799 retains the task after retreat to Bedoe. F513 and F716 preserve the request and grant. The real berth, boarding and Oddler choices keep their existing owners. |
| S1–S4 · [Hassan landing](../../../docs/design/synthesis/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md), [shrine and Panel](../application/east-shrine-panel.md), [Ribble tree](../../../docs/design/synthesis/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) | Explore the southern shore, seek the grandfather and take him to the gate. Search the Hall. After obtaining the Panel, use it at the known hollow tree in Ribble and search the opened chamber. | F516, F514, F729, F515, F152, F731 and F147 distinguish the actual tasks. Early escort skips the desert objective, and a full pack keeps the search task pending. |
| S5–S7 · [Rohde](../../../docs/design/synthesis/chapters/southern-travel-creed/hassan-ancestry-and-rohde-caravan-choice.md), [Taros](../application/taros-caravan.md), [Caravan](../application/caravan-travel.md) | Seek advice about the Sword, then follow Rohde to the shrine and equip it on the leader for Taros. Use the Caravan to cross the dry riverbed on the journey to Creed. | F147 establishes the Hassan task, F725 finishes the offer and F518 ends the shrine objective. F517 alone proves a road victory. Optional Rick leaves Caravan travel eligible. |
| S8–S10 · [village fork](../application/battle19-village.md), [Harpy Pond](../application/harpy-pond-approach.md), [Elric and the cave](../application/fairy-cave.md) | Keep the journey to Creed through optional detours. Once Elric is rescued, bring him alive to the known rock passage, then continue toward Creed after it opens. | F519 is independent of village entry and the pond. F520 marks rescue and F751 opens the passage. Elric can be in the active or reserve force. |
| S11–S13 · [mansion](../application/creed-mansion-entry.md), [Chessboard](../application/desktop-battle22.md), [Balloon and Floor World](../application/cotton-balloon-floor-world.md) | Meet Creed, find a way through the mansion and Chessboard, collect the reward and use the Balloon at the marked ledge after obtaining it. | F521, F774, F777, F522 and F212 establish the transitions. Guidance does not specify the chest location or contents before collection. |
| S14–S16 · [restoration](../application/creed-restoration.md), [consultation](../application/evil-spirit-consultation.md), [hall](../application/creed-no-recruit-exit.md), [mine](../application/dwarven-mine-cannon.md) | Cross Floor World, return to full size, consult the spirit and prepare to depart. The mine task and cannon gift then take over. | F523, F783, F784, F786, F760 and F761 distinguish these tasks. Optional conversations and recruit states leave the same departure objective. |
| N1–N6 · [audience and Dynamite](../application/new-granseal-return.md), [cliff](../application/north-cliff-rohde.md), [North Cave](../application/battle25-north-cave.md) | Report Elis’s fate, prepare the Cannon with the inventor, bring Cannon and Dynamite to North Cliff, and cross the cave once open. | F805 and F761 are independent. F804 starts the cliff task, F750 opens the cave and F525 establishes the route north. The approach battle result does not prove the cliff event. |
| N7–N9 · [Ketto](../application/ketto-town.md), [Higins](../application/battle26-higins.md), [Pacalon](../application/pacalon-first-visit.md) | Travel northeast and then toward Pacalon. Arrival there can establish the northern road task when the route is admitted. | Ketto and the centaur scene leave the main objective intact. F526 opens the Pacalon task. Earlier selections end at Pacalon. |

### Pacalon to Mitula Shrine

[#2558](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2558) covers the accepted
[Battle27 road](../application/battle27-tristan-approach.md), [Battle28 bridge](../application/battle28-bridge.md),
[Tristan and caves](../application/tristan-first-visit-and-caves.md) and
[Battle29 exterior](../application/battle29-mitula-exterior.md). Older Battle29 selections end at the exterior gate.
These owners supply the accepted routes, story boundaries and return anchors.

| Reached boundary | Current task | Disclosure and admission |
| --- | --- | --- |
| F526 and F527 | Follow Higins toward Pacalon, take the admitted northern road, and cross the bridge when the bridge route is open. | F427/F477 and F428/F478 can survive a retreat. F527 keeps the bridge task at the Pacalon refuge. Predecessor packages keep their endpoint. |
| F528 and arrival in Tristan | Head to Tristan and investigate the way onward through its connected cave rooms. | Tristan or the caves can also be reached before bridge victory. The aid withholds the shrine until reached or disclosed by progress. Optional talks and Search do not gate it. |
| Shrine exterior or F529 | Approach the gate of Mitula Shrine. A route warning is available if the actual door caller returned without opening it. | A legal exterior visit supplies location independently of Battle29 victory. F801 is the door scene return; F840 is the passable copy. |
| F840 | Enter the shrine if the interior is admitted. The earlier package reports that the gate is its endpoint. | The endpoint remains stable on the return through the caves and refuge. |

### Rain return and the Moun approach

F530 enables the admitted rain setups in Tristan and Pacalon. The Tristan task stays the same at
the exterior, caves and town. The shrine interior supplies one exploration objective across its
rooms; Taya’s presence is independent. The actual Battle31 and castle caller give the Frayja
request and town encounter. The Battle32 programs and exit admit the road to Moun, which
becomes a town visit when the Battle33 content and entrance are present. The earlier road
selection reports that Moun remains closed.

### Moun, Nazca and Roft

| Reached boundary | Current task | Disclosure and admission |
| --- | --- | --- |
| F533 and F830 | Travel to Nazca. After the battle opening, keep the retry objective at the site and on the admitted return roads. | An executable west scroll and the actual Battle34 start are needed. F484 records the opening; F534 retires the retry. |
| F534 | Seek the ship expert while his help is missing. With F836, board and launch the Nazca Ship. | In the cabin, add the cockpit operation when the ship callback is admitted and a joined member carries the Sky Orb. F76 and F26 do not stand in for F836. |
| F999 | Leave the crashed ship, then continue west if the road is admitted. | The crash setup replaces the earlier visit. The Dojo, crew conversations and optional recruitment leave the current story task intact. |
| Roft and the western boundary | Keep the road task through Roft before Battle35 is complete. After F535 the Roft-only version can end at Roft. | F910 retires the older package’s invitation. The western crossing and flower-field admission hand off to the next set of tasks. |

The [Moun restoration](../application/battle33-moun-restoration.md),
[Sky Orb and voyage](../application/battle34-nazca-voyage.md) and
[Roft return](../application/battle35-roft-return.md) owners identify the source scripts,
admitted encounters and local exits. **Unknown** at these boundaries are native panel readability
and human comprehension.

### The Grans road from Roft

| Reached boundary | Current task | Disclosure and admission |
| --- | --- | --- |
| Roft and western approaches | Continue west across the road, through Roft or on a Dojo detour. | The west scroll, both flower-field entrances and returns and the Battle36 opening must exist. Crash flags alone disclose no opponent. |
| F486 and F436 before F536 | Return to the Prism Flowers, including after a paid return to the Roft church. | The actual encounter opening is needed. An unarmed visit still permits exploration. Disconnected parts of Map77 supply no route. |
| F536 and F487 | Continue beyond the flowers and return to face the Red Baron once his opening has been seen. | Requires the Battle36 outcome, Map77 zone and Battle37 opening. |
| F537 through F538 | Continue south across Grans, face Geshp after the audience, and retain the retry after the opening. The victory advances to the southern ruins. | The Battle37 outcome, paired scrolls and Battle38 caller admit the road. The late visit requires the mounted town and bridge. Earlier packages stop at the northern approach. F4 and F612 alone authorize naming the Ancient Shrine. |

Later encounter, ending and bonus history retires these tasks. Earlier refuges without a connected
post-crash return, including Moun, do not show the Grans road task.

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

| Reached boundary | Current task |
| --- | --- |
| F537 before the audience | Continue south across Grans across the admitted town and bridge. Castle rooms share the road goal wherever their layout provides a route back. |
| F920 before F488 | Face Geshp on the road south of Galam. Zynk’s following, departure or recruitment leaves the goal intact. |
| F488 before F538 | Return to face Geshp from either the Roft or recorded Galam refuge. |
| F538 | Continue south. F4 and F612 authorize naming the Ancient Shrine. The admitted Battle39 opening hands off to the shrine rules. |

The actual church record, paid return and earlier-visit separation are covered by the
[managed cases](../verification/field-programs.md#late-galam-guidance).

### The Ancient Shrine and Devil’s Head

This Standard extension follows the existing Galam and Roft roads. It binds the shrine
attraction, menu Search and mandatory receipt, the head’s Search, opening and reentry programs,
and their map connections. The Battle39-outcome pair still has the approach directions.
Its shrine scripts stop at the earlier content boundary. [Chapter evidence](../application/battle39-ancient-shrine.md#the-force-sword-and-devils-head)

| Reached boundary | Current task | Detail if needed |
| --- | --- | --- |
| F538 and F489 | Travel south, then return to face the Hydra after seeing its opening. F4 and F612 allow naming the Ancient Shrine. | F439 alone supplies no opponent name. |
| F539 and shrine arrival | Approach or investigate the shrine. Continue into the passage only after F901 discloses it. | The rooms share the task. Search remains a player action. |
| F902 and a carried sword | Find the tower door. | At the statue, use the sword for its disclosed purpose. A carried sword permits investigating the statue before F902, without the tower-door hint. |
| F902 and no sword in a joined pack | Locate the Force Sword. | The statue visit can suggest checking the Caravan’s depot. |
| F930 | Enter the open passage where the destination is admitted. | F508 governs the road approach. An earlier pair can stop at the statue. |

**Confirmed:** Ordinary field commands carry one party from the southern Map66 entrance through
extraction, Give, current-format field capture/restore, opening, reentry and the Map28 landing.
An independent local head visit uses an unequipped sword held by a fallen reserve with F539 and
F902 clear. Lemon’s joined, active and follower flags have separate owners. Battle40 and later
tower, ending and bonus progress suppress these rules. [Managed reproduction](../verification/field-programs.md#force-sword-guidance)

**Unknown:** Native readability, natural Battle39 victory and uninterrupted travel from a prior
chapter save. The inherited Moun boundary remains with the [Grans road](#the-grans-road-from-roft).

### Devil’s Head through the final tower

The final campaign extension uses **High** rigor for disclosure, older content pairs and the
handoff between ordinary control and continuous scenes. It consumes the admitted chapter programs
and routes. The [maze](../application/battle39-ancient-shrine.md#crossing-from-the-south-landing),
[Odd Eye](../application/battle40-odd-eye.md), [tower](../application/battle41-ancient-tower.md),
[Galam](../application/battle42-galam.md) and [Zeon](../application/battle43-zeon.md) chapter
owners retain the traversal and encounter evidence.

| Ordinary control and known progress | Current task |
| --- | --- |
| Either Map28 layout, before the Battle40 opening | Find the passage beyond Devil’s Head. The northern door is a useful landmark while the destination is admitted. A maze-only pair can leave the panel empty. |
| Unarmed visit beyond the northern door | Explore beyond the door. The opening supplies Odd Eye’s identity. F440 arms entry and alone supplies no name. |
| F440 and F490 before F540 | Return to face Odd Eye. The goal follows the admitted return, including the Roft and Galam refuges. |
| F540 and an admitted tower entrance, or an ordinary tower visit | Climb the Ancient Tower. This goal spans the tower stairs and Creed’s services. F903 records the conversation; F904 latches the encounter zone. Neither proves a battle opening or a victory. |
| F441 and F491 before F541 | Return to face Reaper, including at the tower refuge or on the connected roads. An encounter that has been armed without its opening remains unnamed. |
| F541 with the switched route and an admitted encounter ahead | Continue deeper into the tower. The entry switch is F999. F442 and F443 can be armed well before either confrontation is disclosed. |
| Armed and disclosed final encounter | Return to face Galam after F492 while F442 remains armed and F542 is clear. F542 after the admitted Galam aftermath, or an independently seen F493, discloses Zeon when F443 is armed. If both encounters have been seen and are still pending, the route’s Galam admission takes precedence. |
| Continuous Galam aftermath through Zeon’s entry, or F543 ending admission | The running scenes and battles own control. The field panel is absent. |

Completion retires a retry even when a repeat unlock survives. Earlier refuges receive the
new task where the journey back is admitted. The final gate may also be reached independently;
its location alone does not disclose either opponent. F387 and F388 change terrain.

### Granseal, the royal council and the bedside choice

| Ordinary control and known progress | Current task |
| --- | --- |
| F543 Granseal before accepting Astral’s invitation | See how Granseal is faring. Optional residents and the guard leave that task in place. No or Cancel keeps ordinary walking available. |
| F981 before F982 | Visit the king when the invitation and council are admitted. The escort and council themselves hide the panel. |
| F982 after the council | Visit Elis in the royal chamber when it is accessible. This goal persists through the castle, chamber, ordinary return to town and optional dialogue. F983 confirms the Minister’s first hint. |
| F984 after the second Minister hint | Keep the visit to Elis. Mention the Minister’s suggestion only when the bedside choice is admitted. This clue can be learned independently of the invitation, council and first hint. No or Cancel at the bedside returns to exploration with the same task. |
| Accepted bedside choice through credits, WitchEnd, Battle00 and return to title | The running sequence and terminal own control. There is no new field goal. |

A predecessor can offer ordinary exploration with fewer objectives. Availability depends on the
actual chapter programs and connected destinations. A missing interaction cannot supply an
actionable hint. [Granseal and chamber](../application/ending-granseal-return.md) ·
[Battle00 terminal](../application/battle00-terminal-design.md) ·
[Final campaign verification](../verification/field-programs.md#final-campaign-guidance)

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
