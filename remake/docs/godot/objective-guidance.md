# Optional campaign text guidance

This is the current implementation and coverage owner for
[#1578](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1578).
The merged [#1705 pilot](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1706) introduced the
shared preference/query, objective text and entrance marker. The user authorized expanding coverage
from ordinary New Game through boarding. [#2072](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2072)
removes the destination circles, labels and coordinate bindings. The pilot and subsequent expansion
retain their original acceptance records in Git. Human acceptance stays in #1578/#1456.

**Standard rigor:** finite content disclosure across existing Application, preferences and field UI.
Deliver a useful current objective and next step during every supported main-story
free-control segment. Choose text precision from the disclosed story. Include ordinary detours,
defeats, EGRESS, revisits, eligible Continue and the dock decision. Do not make optional recruitment mandatory.
The pre-voyage rules end at boarding. The successor rules extend to the northern gate of Mitula Shrine.
The northern extension uses High rigor for cross-chapter disclosure, route availability and the
current private package boundary. Both ranges use the existing text panel.

The [visual language](ui-design-language.md), F7 field controls and existing Modern guidance setting
remain in force. The [design agreement](modernization-design.md#optional-objective-and-destination-guidance-1578)
sets the text-only scope. [#1710](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1710)
established one independent objective panel that remains visible across ordinary exploration and
root gameplay-menu toggles.

## Ownership and disclosure

`GameSession.QueryFieldGuidance` reads current session/revision/map, ordinary field phase, selected
setup, existing flags and any content-specified physical area/follower. It returns one result or
no coverage; ambiguity never selects the first rule. It changes no clock, RNG, resources, encounters,
party, flags or saves. Ordinary motion retains the aid; dialogue, automatic scenes, battle, services,
stopped scenes and host/window owners hide it. Return/Continue recompute from current state.

`PrivateFieldGuidance` binds the pre-voyage rules. `PrivatePostVoyageGuidance` owns the post-voyage rules.
The generic query contains no campaign map/flag constants. Variant setup identity is selected with
the existing admitted `MapSetupSelector`; source maps without setup selectors are supported.
Optional content areas distinguish packed home/school rooms and prison/tunnel/kitchen on the same
map. A rule may name a companion, but neither a name placeholder nor a live follower is mandatory.
F72 itself proves the completed Kazin guide disclosure after a return/load. Explicit follower
requirements remain supported for content that actually needs them.

The definition is immutable after admission and read-only to the UI. No objective ID is persisted.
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

This table describes the remake's modern guidance. Regions and actions use the precision the
reached story supports. `Fnnn` identifies internal story flags.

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
missing disclosure and inconsistent ambiguous rules remain uncovered. This does not assert that a
missing main-story task exists nowhere. It does not silently admit the later Yeel F650 setup or
other absent content to manufacture revisit coverage.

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
[Battle29 exterior](../application/battle29-mitula-exterior.md). The formal selection pairs
battle29-v1 and its Simplified Chinese catalog with the registered opening and entry roles.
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
useful local advice. The binding admits no new map, warp, save format, or encounter.


## UI, language and persistence

Modern guidance / 现代引导 remains one default-On general preference, including old format1 files
missing it. Existing Draft/Apply/Back, atomic write/conflict/failure retention, defaults and read-only
overrides control the panel and pickup glints. Explicit Off survives New Game, Continue and restart. Gameplay saves
contain no guidance. #1703 GraphicsMode and all existing settings/input behavior are unchanged.

Ordinary exploration and the root Member/Magic/Item/Search menu share the same passive objective
panel. It displays the current goal and next step as two paragraphs. Destination names can appear
within either paragraph. The root menu keeps the panel instance and current text across repeated
opens and closes. Command help contains its command, reasons and input hints. The objective takes
no keyboard, controller or pointer focus. Names, initial command focus, Search reasons and Back
remain. Party/Prepare hides the root and objective. Back restores the same command and requeries
the objective.

At supported1920×1080 and larger windows, the panel measures its longest unwrapped localized line,
uses at most448px of reading width plus32px horizontal padding, and grows vertically for natural
word/CJK wrapping. Its body stays30px, including custom companion names. Short copy shrinks below
the480px cap. Preferred placement is the top-left safe edge, then bottom-left/right corners as needed
to avoid the player (24px clearance) and actual root command bounds (24px clearance). The panel stays
inside safe edges, with no camera/world zoom change. Host, dialogue, Search results, services,
battle and window recovery hide the panel. Off hides the panel in both root-menu states.
The world remains at96px cells; no objective click moves an actor or camera.

The English and Simplified Chinese catalogs supply the objective and next-step text.
The [localization agreement](../application/localization-design.md#fixed-names-in-modern-guidance)
owns the spelling source. When a rule supplies a companion, `DisplayNames.Member` resolves its
display name and honors player-entered names. Copy without a companion has zero name operands.
Applying the language preference refreshes the current field projection. Continue recomputes it
from restored field state with the currently applied language. `GameText.Guidance.cs` registers the guidance rows and their
placeholder arity. `GameText.cs` loads and formats catalog text.

## Field pickup glints

**Standard scope ([#2024](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2024)).**
Modern guidance also marks unclaimed field items, including hidden Search items. The existing
default-On preference controls both aids. Assist gives the selected row a short description in
English and Chinese. Pickup and ordinary Search remain independent of the preference.

The [#2062](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2062) four-point star uses
a stepped, opaque dark outline, warm fill and a pale center. Its 5×5 source-pixel footprint
starts at source pixel (10,4) of the 24px cell, with its center over the school's pot opening.
The anchor follows the main map plane in Original and HD. At the native drawing scale each
source pixel is 4×4 screen pixels, giving a 20×20 mark inside a 96×96 cell. Only the fill and
center pulse over 2.4 seconds. Reduced flash holds both at full opacity.

Read the selected map's Search placements, working item markers and existing receipt flags.
An item that the party cannot carry yet still qualifies. Empty placements, gold-only rewards and
description callbacks have no item glint. Use the current traversal area and field draw clip.
Walking access, facing and distance to a Search side play no part in visibility. Draw the full
star only when none of its strokes are covered by later map pixels.
[World draw order](display-composition-contract.md#field-world-priority-is-not-one-number) owns
that decision. Show the aid during ordinary field control with the menus closed.

Distinct traversal areas separate packed rooms. Same-area roofs and other foreground hide the
glint through their drawn pixels. Galam's roof covers the chests behind the wall from the tested
exterior position. The source collision bits mark blocked movement for furniture as well as walls.
General separation of uncovered rooms within a single traversal rectangle remains **Unknown**.
Such a case would need authored room or occluder data for the affected layout.

Acceptance uses the same acquisition and receipt through success, Full and repeat, plus a bounded
check of closed space, foreground, settings and Save/Continue. The admitted world and saved
progress provide all inputs. There is no additional discovery or pickup record.

### Pickup observation

Use the owned Godot .NET Debug project, default English keyboard controls and
`res://probes/engine_field_pickup_glints_observation.gd`. Select the complete Kiwi world, matching
scenes, HD opening, Witch and catalogs from the [private candidate recipe](../windows-local-candidate.md#build-and-run).
The observer skips the opening through its ordinary Equipment binding when selected. Use a fresh
external `issue2365-*` save namespace per run, with `continue` reusing the `shrine` namespace.
Use the [worktree configuration](../../../docs/operations/local-private-inputs.md)
and worktree-local TEMP, APPDATA and LOCALAPPDATA. Set one `SF2_HOST_UI_CASE` and a fresh ignored
`SF2_HOST_UI_OUTPUT` per process. Controlled start coordinates and facing are under `start`.
Facing uses 0 for Right, 1 for Up, 2 for Left and 3 for Down.

```powershell
& $env:GODOT_BIN --headless --path remake/game --audio-driver Dummy --max-fps 120 `
    --resolution 1920x1080 --script res://probes/engine_field_pickup_glints_observation.gd
```

The observer reads the running draw commands and session. It frees its mounted host before exit.
Require a passing report with a nonzero check count, exit zero and a clean engine error log.
The visible school, shrine and tower witnesses compare the mark to the live plane origin.
`marks` reports `pixelSize` 4, width and height 20 and a center 10px from each edge inside the
legal screen clip. Run `school` in Original and HD. For HD, append
`-- --input-settings <absolute-settings-path>` with `formatVersion` 1 and `graphicsMode` set to
`hd`. Run `shrine` and `continue` with editable settings. These checks cover projection and input.
Player visual acceptance stays in [#1456](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1456).

| `SF2_HOST_UI_CASE` | Controlled prerequisite and ordinary observation |
| --- | --- |
| `school` | Set `start` to `map-3`, `entity-0`, position (59,12), facing 2, speed 32 and flags 0, 32, 601, 602, 603. Left descends the stair and Down reaches the upper side of the solid shelf at (58,14). The mark on the herb pot (59,17) remains visible around the shelf. Ordinary Search grants item0/F128 and clears the mark. |
| `shrine` | Prepare slot 1 from the accepted #2053 Map42 v6 shrine slot at (19,23), facing Down. Use the registered `handoffs/issue2053/snapshot-mechanisms` shrine writer to regenerate the source if needed. On a detached copy, remove F133 and layout delta index1555 to restore the base closed chest. Replace the granted item9 and the empty slots of the five joined members with item0. Keep the UTC save header and recalculate the normal save envelope. Title Continue admits the result. Observe the post-Apply Off and Reduced flash policies and hidden marks under field commands and Search feedback. Search with Full leaves the same packs and closed chest. Drop one herb, Search for item9/F133, repeat empty, then save into slot 2. |
| `continue` | New process in the same namespace, with no controlled start. Title Continue slot 2 preserves exactly one Power Water and F133, with no glint. Repeat Search and climb the CURRENT stair to (2,8). With F901 clear, (4,3) in the hall lacks its item marker. Exit to Map41 and check the new projection. |
| `foreground` | Copy the #2035 `before-writer.json` controlled input under worktree `local/` and select it via `SF2_HOST_UI_START`. Set Map17 (59,5), Up. The hidden F205 mark appears in the prison area. Up, Left, Left and Search grant item126 and clear the mark. |
| `wall` | Likewise use #2035 `return-writer.json` at Map16 (32,23), Right. An in-frame working wall at (33,23) separates the marked chests at (34–35,23). The later A-plane roof at source cells (34–35,55) draws over their glints. |
| `docks` | Use the #2053 `dock-write.json` start at Map44 (27,7), Up. The A-plane mark appears on the deck barrel, the separate hold mark is absent, and Search grants item11/F139. |
| `hold-foreground` | Use the same dock start at (59,9), Left. A later high-priority B-plane tile of block122 at (58,9) overlaps the upper strokes while the lower tip falls outside that draw. The entire glint is absent with F140 clear. |
| `tower` | Create `start` with map `map-40`, player `entity-0`, position (15,7), facing 1 and speed 32. Decode the registered #2245 Map58 slot 1 envelope's base64 `payload` and use `data.flags` with F132 removed. Write only the controlled start under worktree `local/` and point `SF2_HOST_UI_START` there. The raised star fits above the later high-priority A-plane strip at (15,6) on working word `0xDC42`. Ordinary Search grants Mithril123 and sets F132. |

The source placement and receipt at the tower belong to
[Tower Exterior Search](../application/opening-session-lifecycle.md#tower-exterior-search-admission).
The player's exact state during the earlier tower sighting remains **Unknown**. These draws
provide evidence about remake presentation.

## Verification and direct replay

`FieldGuidanceTests` covers text selection, ambiguity, follower requirements and read-only behavior.
`PreVoyageGuidanceTests` exercises the actual finite content rules at the above boundaries, selected
variants, packed rooms, optional-member independence, detours, defeat/EGRESS flags, changed story,
genuine withholding and boarding cleanup. `PostVoyageGuidanceTests` drives the successor rule
selection through actual `GameSession` field queries, including separate cave regions, local
branch alternatives and the unsupported late-game boundary. The registered selected world
also exercises a settled Map7 v6 capture and restore followed by guidance recomputation.
Use the actual media-role resolver to set `SF2_PRIVATE_EXPLORATION_CONTENT` and the paired battle
inputs for the private case. The table cases use authored field visits and require no private input.
Run `uv run sf2 verify engine`, affected `uv run sf2 verify adapter`, and the clean committed planner.
Keep completed failures and rerun only affected owning tests plus newly invalidated checks.

For a catalog-only change, compare the keys used by both private guidance bindings and the
adapter against both PO catalogs. Compare placeholder counts and indices. Include
`save.destination.yeel-field` in the bilingual check.

For the Yeel name and Continue check, use the [default-setup guide approach and private input
selection](../application/opening-session-lifecycle.md#yeel-save-and-continue-observation) in a fresh
save namespace. Supply `start.names` with a seven-character custom `ally-4` name. With English
applied, observe the initial Hawel goal, then Talk to the guide and verify the changed goal at F72.
Apply Simplified Chinese in field Settings and verify that the current objective, destination and
next action reflect the new locale and retain the exact custom name. Save at the settled field
boundary. Start a fresh process and open title Continue. Verify the Chinese Yeel slot label and
the same guidance and companion name after attachment. Compare the saved progress at attachment
and check for field and adapter errors.

**Confirmed:** a controlled default-setup Yeel visit changed the English objective after the
guide caller. Applying Simplified Chinese refreshed the same session with a custom companion
name. Fresh-process Continue showed 耶尔 on the slot and restored the localized goal, companion
name and complete saved progress at attachment.

### Northern guidance verification

Run the affected `PostVoyageGuidanceTests` and `NorthernGuidanceTests` with the locked
[.NET workflow](../development-and-verification.md#locked-net-workflow). The public
cases select the active rule through settled `GameSession` queries and check that the
snapshot instance stays intact. Select the [formal Battle29 roles](../application/battle29-mitula-exterior.md#formal-selected-pair)
for the actual reader case and set `SF2_NORTHERN_GUIDANCE_FIXTURES` to the absolute
directory containing the four seed files below. Run
`NorthernGuidanceTests.SelectedCampaignAcceptsObservationStartsAndOrdinaryRoutes`
before launching Godot. It enters Tristan by ordinary input, crosses the western
CURRENT stairs, reaches the real door's first text, verifies that guidance hides, and checks ordinary south return.

Build the Debug adapter with the [checkout-local refuge override below](#native-reproduction).
Import resources after the two PO updates, then parse
`res://probes/engine_northern_guidance_observation.gd` with `--check-only`. For the native
witness, use the same unshown desktop launcher below with the northern probe and the
formal four-role selection. Use separate fresh run logs and profiles. Configure writable
format-1 preferences in `<save root>/<namespace>/sf2-preferences/input.json` with
`runInBackground: true`, `modernGuidance: true`, `graphicsMode: "hd"` and the language
in the table. Use a fresh `issue2558-*` namespace for each distinct journey. Both shrine
processes use the same namespace. Give each process its own `SF2_HOST_UI_OUTPUT` and set
`SF2_HOST_UI_CASE` to the case below. For a controlled start set `SF2_HOST_UI_START` to the
corresponding absolute `<case>.json` path. Start `continue` at ordinary title with only the
record from `save`.

| Case | Start, language and input |
| --- | --- |
| `tristan` | Map74 (52,21), refuge Map2, English. Enter town with Up, then apply Simplified Chinese through Settings and return to free control. Read the actual visible panel label scoped to the field guidance view. |
| `caves` | Map35 (4,14), refuge Map15, Simplified Chinese. Up three times, then Left twice to take the western stairs to (2,24). Read the changed next step on the same map. |
| `door` | Map0 (14,30), refuge Map15, Simplified Chinese. Walk to the north gate, acknowledge the live door scene and read the new endpoint. |
| `save` | Open-door Map0 (14,34), Down, refuge Map15, Simplified Chinese. Walk south to the caves, read the return guidance and use System Menu Save and Return to publish the first numbered slot. |
| `continue` | No start fixture, Simplified Chinese. Acknowledge the Witch and Continue from that slot in a new process. Compare route text, flags, refuge and pose, then move south and verify the slot stays byte-identical. |

To build the seed files, use a task-owned directory under ignored `local/`. For all four fixtures
set `start.player` to `entity-0`, `facing` to 1 (3 for `save`), `speed` to 32, and use the map, position and
`egressMap` above as `"map-N"` identifiers. Join 0–5, 7, 9–11, 13, 14, 18 and 19, with the
first twelve active (add 32 to those IDs). Include 65, 67, 70, 80, 384, 399, 430,
451–478, 501–528, 700–703, 705–710, 715–716, 720–722, 725, 727–729, 732, 750–751,
760–761, 774, 777–779, 781, 783–787, 799 and 804–806. For Tristan and caves add 429.
For the shrine starts add 479 and 529 instead. Only `save` also adds 801 and 840.
The controlled `door` fixture has
F801/F840 clear and carries Peter and Astral's real follower bindings. It uses the
opening reader's source-initialized roster and custody for the named members.

**Confirmed in the remake:** Tristan's east-bank entrance changed the goal after one
ordinary Up. The mounted panel used English, hid while Settings owned input, and refreshed
both paragraphs in Simplified Chinese after Apply. The western stair changed the next step
in the same Map35 visit. At the shrine, actual door dialogue 2731–2759 hid the panel.
After F801 and F840 were set, free control returned at (14,13) with the localized exterior
boundary and the southern way back.

A separate controlled open-door start took the actual southern exit to Map35 (15,23).
System Menu Save published slot 3, format 6, sequence 1 (16,598 bytes). The production
reader and restorer independently accepted that record and retained the Tristan refuge.
Fresh native Continue selected the same numbered row, restored the pose, flags and
refuge, and recomputed identical Simplified Chinese objective and next-step text in a new
session. Ordinary Down reached (15,24) and left the slot bytes intact.

The door witness originally attempted to save immediately at (14,13). It captured the
complete door and guidance change, then found Save disabled after opening the system menu.
The empty-directory scan also reported an error. The reason for the disabled action was
not captured. The first cold observer reached the correct slot page but stopped before
selection because it counted the product's two empty rows as publications. The corrected
observer selects the actual published slot by its localized number. Both completed failures
were retained. The six bounded native starts took at most 83.6 seconds and peaked at
3,166,797,824 bytes per process. Cold exit retains the existing two ObjectDB warnings
tracked by [#1716](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716).

The native observer reads applied-language status, the live objective label, input
release, scene visibility and ordinary save and Continue. Check its compact receipt
together with exit code and stderr. The chosen wording infers what route detail can
be helpful based on durable completion and physical location. Player comprehension and
original natural traversal remain **Unknown**.

### Post-voyage presentation samples

**Confirmed** in the remake. The first cabin showed the English guide across four lines at the
480px cap and the Simplified Chinese guide across two lines at 422px. Cancelling the Off draft
kept the aid, applying Off hid it, and applying On and Simplified Chinese restored localized copy
in the same visit. The first drought-state Pacalon Town endpoint in English wrapped to five lines
at 480px. The earlier managed Map2 v6 publication and readback restored the position and
recalculated the endpoint with the production reader.

**Confirmed** in the remake. At the plank caller on Map14 (45,5), text 2261 reached a visible
`ChoiceWait` with choice input ready, no held input and the release barrier clear. The aid was
hidden. Right selected No in both the logical choice and the drawn row. A fresh Confirm returned
control at (45,5) with F257 set and F89 clear. The panel again showed `guidance.help-ship-crew` and
`guidance.bring-plank`. Ordinary Left reached (44,5) with both paragraphs visible. Field,
presentation and localization errors were absent. The system menu's Quit confirmation exited
with code 0 and reported two ObjectDB instances at shutdown.

**Confirmed** in the remake. At first drought-state Pacalon, the initially visible field still
reported `field-visit-action-pending` for the snapshot. The offer admitted Map2 (21,30) Up after
ordinary field service. System Menu → Save → Create published v6 Slot 3 at sequence 1
(22,198 bytes). The saved panel named Pacalon and the on-disk envelope passed its payload checksum.

A new process entered ordinary Witch Continue. It acknowledged 225 before the slot page, selected
Slot 3, then acknowledged 226 and 224 before attaching the field. The restored pose was Map2
(21,30) Up. All flags and the active formation matched the saved record, with F526 set, F530 clear,
Higins in reserve and Ketto (`map-25`) as refuge. The panel recomputed `guidance.explore-pacalon`
and `guidance.pacalon-town-end` for the new session, with the same text as before Save.
Ordinary Up moved to (21,29), still showing
both paragraphs. The slot bytes matched their pre-Continue values. No field, presentation or
localization error was observed. System-menu Quit exited with code 0 and reported two ObjectDB
instances at shutdown.

Earlier observers tried cabin Cancel before verifying the choice input boundary, attempted
Pacalon Menu just after the first visible projection, and waited for cold slots before
acknowledging 225. The first two cabin follow-up processes exited on observer assertions.
`waitingAtInput` describes the held Wait action and is false at ordinary free movement.
`choiceProjection.noAlternate` describes label modulation, while the journey theme shows focus
with its styled marker. The second run drew `› No` before the observer stopped. The first Pacalon
follow-up stopped on a first-frame snapshot check. The managed preflight read action pending,
then sprite pending, then eligibility at the same pose. It encoded the record in memory only.
The successful native Save process reached the saved panel and wrote Slot 3 before its observer
exited 1 trying to read Slot 1. The probe now discovers the single published numbered file.
Player-directed visual acceptance remains **Unknown**.

#### Native reproduction

Use the [registered Debug selection](../verification/debug-port.md#preparing-a-progression-start)
with `res://probes/engine_objective_guidance_observation.gd`, the Windows unshown desktop and
Dummy audio at 1920×1080. Select English with modern guidance on and background playback enabled
in an isolated format-1 settings file. Give each process a fresh `SF2_HOST_UI_OUTPUT` and a
disposable `SF2_SAVE_ROOT` outside the checkout. Use separate `issue2436-*`
`SF2_SAVE_NAMESPACE` values for the cabin and Pacalon. Pacalon Save and Continue use the same
disposable namespace, with no numbered record before Save. Use the retained Pacalon package for the two endpoint cases.

Set `SF2_HOST_UI_CASE` to `post-cabin`, `post-save` or `post-continue`. For the two controlled
starts, point `SF2_HOST_UI_START` at an absolute checkout-local JSON file under `local/`.
Its `start` object has `map`, `player: "entity-0"`, `position: {x, y}`, `facing`, `speed: 32`
and `flags`. Opening must exit to Title before the pre-session helper starts the field.
The cases use source-initialized allies and custody, 60 gold, the source text settings and the
helper's 305441741/305397760 initial RNG inputs.

| Case | Controlled input and boundary |
| --- | --- |
| `post-cabin` | Map14 (40,8) Left (2). Flags 0–5, 32–37, 384, 501–507, 600–605, 607–612, 700, 703. F703 skips the unrelated explicit-init caller. Walk the [plank route](../application/map14-plank-deck.md#play-and-review), select No only after choice input is ready and released, and read the returned field panel. |
| `post-save` | Map2 (21,30) Up (1), `egressMap: "map-25"`. Joined 0–5, 7, 9–11, 13, 14, 18, 19. Add 32 to the first twelve joined IDs for the active flags. Also set 65, 70, 384, 399, 507–513, 515–526, 700–703, 705–710, 715–716, 725, 727–729, 732, 781, 783–787, 799, 801–806. Wait for the field and production snapshot offer, then select Save, Create a new save and confirm. Verify v6 and Return. |
| `post-continue` | No checkpoint. Start a new process at ordinary entry with the slot from `post-save`. After the Witch greeting and Continue selection, acknowledge 225 before waiting for the slot page. Select the published slot and acknowledge 226 then 224. Read the attached map, pose, flags, active formation, refuge and both guidance paragraphs. Send one Up and choose Quit. |

The current pre-session helper defaults to the opening refuge. To reproduce the Pacalon
predecessor, build a Debug observation adapter with an ignored copy of
`probes/PreVoyageLocalizationObservation.cs`. In the copy, replace only `egressMap: old.Map`
with `egressMap: start.TryGetProperty("egressMap", out var refuge) ? new MapId(refuge.GetString()!) : old.Map`.
Add an ignored MSBuild targets file next to the copy and pass its absolute path via
`-p:CustomAfterMicrosoftCommonTargets=<targets>` to the
[locked Debug build](../development-and-verification.md#locked-net-workflow).

```xml
<Project>
  <ItemGroup Condition="'$(MSBuildProjectName)' == 'Sf2.Remake.Godot'">
    <Compile Remove="probes/PreVoyageLocalizationObservation.cs" />
    <Compile Include="$(MSBuildThisFileDirectory)PreVoyageLocalizationObservation.cs" />
  </ItemGroup>
</Project>
```

Load `local/private-inputs.ps1` in the launch shell. From the worktree root, parse the probe with
`& $env:GODOT_BIN --headless --path remake/game --script res://probes/engine_objective_guidance_observation.gd --check-only`.
For each process set the case and path variables above, with an owned app profile and TEMP
directory. The launcher below uses the existing selection resolver and native desktop runner.
Set `SF2_GUIDANCE_SAMPLE_SETTINGS` to the absolute settings file and
`SF2_GUIDANCE_SAMPLE_RUN` to the process's fresh external log directory.

```powershell
@'
import os
import sys
from pathlib import Path
from types import SimpleNamespace

game = Path("remake/game").resolve()
sys.path.insert(0, str(game.parent / "tools"))
from debug_desktop import run_background
from debug_dev import launch_environment

env = launch_environment(SimpleNamespace(selection=None, shared_root=os.environ["SF2_SHARED_INPUT_ROOT"], scenario=None))
run = Path(env["SF2_GUIDANCE_SAMPLE_RUN"])
run.mkdir(parents=True)
for key in ("APPDATA", "LOCALAPPDATA", "TEMP", "TMP"):
    path = run / ("TEMP" if key == "TMP" else key)
    path.mkdir(exist_ok=True)
    env[key] = str(path)
command = [env["GODOT_BIN"], "--path", str(game), "--resolution", "1920x1080",
           "--audio-driver", "Dummy", "--script", "res://probes/engine_objective_guidance_observation.gd",
           "--", "--input-settings", env["SF2_GUIDANCE_SAMPLE_SETTINGS"]]
with (run / "stdout.log").open("w", encoding="utf-8") as stdout, (run / "stderr.log").open("w", encoding="utf-8") as stderr:
    raise SystemExit(run_background(command, game, env, stdout, stderr))
'@ | uv run --no-sync python -X utf8 -
```

Read the receipt together with the process exit code and stderr. The witness uses current
InputMap keyboard bindings and stores finite state and projection checkpoints. These starts
verify the two presentation and persistence seams with selected content and controlled history.

### Pre-voyage layout and handoff

The representative native observer is
`res://probes/engine_pre_voyage_guidance_observation.gd`. It uses the existing host, actual native
input/state/projection/errors and ordinary selected world, not screenshots or active-state setters.
Its three cases are:

- `opening`: actual New Game in a fresh slot, with the panel checked both Off and On. The real house
  exit and mother caller change daily advice to school without future-story disclosure.
- `prison`: compatible pre-session Map17 wake-return state, then actual doors, stairs warning,
  shortcut, same-map tunnel/kitchen transition and menu reading. No battle replay or fake door copy.
- `voyage`: exact copy of the retained real Map58 save into a fresh disposable namespace; ordinary
  Continue compares all saved progress at attach; actual reverse tower/castle/quake/dock route,
  repeat visits, No/cancel/Yes and boarding. At Map14 read the cabin objective in the root menu
  and after the first ordinary step. The copied Map58 slot stays byte-identical.

Load the owning checkout’s ignored environment and select its accepted ordinary world/scene. Set
`SF2_SAVE_ROOT` outside checkouts and a fresh `issue1578-*` `SF2_SAVE_NAMESPACE`, an explicit fresh
`SF2_HOST_UI_OUTPUT`, and `SF2_HOST_UI_CASE`. Only `prison` uses `SF2_HOST_UI_START`, a local JSON with
`start` map17/player entity0/position `(59,5)`/facing1/speed32 and flags
`0,1,2,3,4,32,33,34,35,36,501,502,503,504,611,612,650,660`.
`voyage` reads a copied ordinary `battle07-return` slot; it does not edit the payload or replay
outcomes/healing. Existing held Shift acceleration may shorten automatic scenes; actual input and
completion still belong to the production game.

`res://probes/engine_objective_guidance_observation.gd` remains the current complementary
preference/menu/layout consumer. Its `town` case retains the disclosed Hawel task when F610 is
present, withholding the guide name until the actual F72 caller; without F610 there is no
invented commission. Use F610/F502 in the ordinary pre-invitation checkpoint to observe that change.
Its `house` and F612 `revisit` cases retain the disclosed Ancient Shrine goal after the house scene.
The town and house approaches observe the text-only projection at former marker locations.
Existing Off/Cancel/write-refusal, command/Party focus, locale/name,
controller/remapped confirm, resize/recovery and save/Continue/read-only cases remain applicable.
The old root-menu objective and overflow-reading assertions are replaced by same-panel continuity,
no duplicated command help, passive command focus and Party return checks. The `compact` case uses
an admitted pre-session checkpoint to check short or long actual localized copy at1920×1080 and
2560×1440, repeated root open/close/reopen, full wrapping/padding, Off/On and below-minimum recovery.
Run it with both English and zh-CN, including a short opening goal and a longer disclosed goal;
it uses the same existing `issue1705-*` isolation guard and no source/catalog mutation.

### Text-only observation

Reuse the Debug launcher and `derived/issue2035/galam-town-v1` inputs from
[Pickup observation](#pickup-observation). Select `derived/issue2001/catalogs-v1/world.zh-CN.json`
with `SF2_DISPLAY_CATALOG`. Run the objective guidance observer serially, with a fresh output
for each case and separate `issue1705-*` or `issue2151-*` save namespaces except for the Save/Continue pair.
For controlled starts, copy [the post-Battle02 checkpoint](../../reference/inputs/yeel-to-battle03-start.json)
to ignored scratch and apply the changes below.

| Case | Setup and observed boundary |
| --- | --- |
| `town` | Use the default Yeel guide approach at (7,7), Up, with F610/F502 set and F399 clear. Supply a custom seven-character `ally-4` name and English/HD preferences. Talk and finish the actual F72 caller. Toggle guidance, apply Chinese, then walk out the real north exit. The field projection contains only the text panel. It shows the localized north exit instruction and then replaces it with the Map66 route-unavailable text. The custom name survives the locale switch. |
| `house` | Use the same four-member checkpoint family at Map66 (6,6), Up, with F72/F503 set and F399/F403 clear. The approach shows the named house in text. The actual warp and house scene replace it with the Ancient Shrine and the instruction to leave the house. |
| `save`, `continue` | Use the pre-invitation Yeel setup for Save. Compare the recorded `saved-guidance` and `continued-on` samples. A fresh title Continue restores the same objective and next-step text and initially honors the saved Off preference. Applying On shows the objective bound to the restored field. |
| Pickup `shrine`, `continue` | Copy the retained #2024 full/unclaimed shrine slot into a fresh `issue2024-*` namespace and use the pickup observer. The shared preference still hides the glint, Reduced flash holds it steady, and Search updates the mark through Full, grant, repeat and fresh Continue. |

For the two-paragraph projection, run the same headless Debug command as for Pickup observation
with `res://probes/engine_objective_guidance_observation.gd`. Use the complete
[pre-voyage battle artwork package](../content/asset-inventory.md#battle-raster-variant-binding-2177)
with [matching world, entry, scene and opening inputs](battle-scenes.md#fixed-backdrops-for-the-private-campaign).
Run `town` with the checkpoint above, then repeat with initial `zh-CN` and F610 clear to check
uncovered field and menu states. Both runs check two nonempty paragraphs after the real invitation,
including the custom companion name after the live locale switch. The ordinary north exit replaces
the localized route with the unavailable step. For read-only Off, use `override` with a separate
formatVersion 1 `--input-settings` file with `modernGuidance: false`. The invitation still runs and both
field and menu keep the panel hidden. Use a fresh `issue2151-*` namespace for each run.
**Confirmed** in headless Godot with ordinary input, live panel state and clean process logs.

**Confirmed in the remake** at these controlled boundaries with native input, live projection and
process error checks. An initial house attempt carried F403 and failed to reach the intended
field. The corrected post-victory input clears F403.

**Confirmed:** bounded #1710 headless native English/zh-CN runs retain one panel/text
through repeated root open/close/reopen and Party return, preserve command input and paused gameplay
state, hide for host/Off/recovery, and restore on return. In those runs, short opening copy measured
345px in English and 242px in Chinese. Longer English and Chinese copy with the custom guide name
wrapped to four lines at 480×209px. The reached right-edge town checkpoint also moves commands
left and the objective right without covering the player. The affected invitation, house-scene and
F612 revisit observers pass. These are actual input/state/geometry observations, not foreground,
physical-device or human visual acceptance. Retained early runs include a cross-pause RNG comparison
failure: free-field ambient steps resume after root Back. The corrected observer compares the full
save payload and seeds while the menu is still paused; it does not discard RNG fields.

Run affected `town`, `house` and `revisit` cases with fresh disposable namespaces and fresh explicit
output. Changes to this observer can be verified at the affected local checkpoints. Older pilot
reports retain their original narrower expectations and do not establish current whole-campaign
acceptance. Their menu-hides-world/goal-in-command-help observations are superseded by #1710's
explicit human feedback; they are not current acceptance assertions. The local handoff routes both
observers and their fresh launch entries.

Reuse the approximately149MB installed local world read-only. No asset copy, seven-battle rebuild,
new tool, route platform or campaign admission is planned. Finite table expansion is below1000
records with a small bounded definition footprint; query is O(rules), one
record. Native cases run serially; bound live checkpoints to30s and a representative case to210s,
terminal reports to100KiB each and retained report material to2MiB. Record only key control/choice
boundaries, not per-frame world dumps. Replan on a missing admission or required new story ledger.
A local handoff provides fresh one-command replay and ordinary play launchers without changing the
player launcher or original slots.

**Unknown:** human usefulness, wording, default preference and physical-device readability
until #1578/#1456 review. Engineering observations do not accept those judgments or
resolve original natural traversal/timing/hardware presentation.
