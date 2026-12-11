# Campaign field Search

This document covers optional search in the connected campaign. The ordinary input witnesses cover
empty feedback, item collection, repeats and the named save and re-entry routes.

At ordinary field control, open the field menu and choose **Search** while facing the tile. Confirm also searches when there is no one to talk to. Close the result to move again. A full party can leave the item, free a slot and search again. During departure dialogue, choices, warps and battle entry, the current scene owns the input.

## Docks and damaged ship

**Confirmed (static).** The USA retail baseline and SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6` supply two identical other-item records on Maps44 and 14. Both chest tables are empty. Their selected setups share their respective direct-return area-description handler. `CheckArea` uses the faced working-layout word masked with `0x3C00` before consulting an item table. The same flag is a single story receipt wherever a valid placement is found. [Field Search control](../../../docs/research/world/field-search-control.md) · [Map44 table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map44/8-other-items.asm) · [Map14 table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map14/8-other-items.asm).

| Target | Docks (44) | Damaged ship (14) |
| --- | --- | --- |
| (27,6), F139, Quick Chicken (11) | Barrel on deck. Face Up from (27,7). | Unmarked solid tile. From the post-Battle08 retreat deck, face Up from (27,7) for the ordinary empty response. |
| (58,9), F140, Medical Herb (0) | Barrel below deck. Before departure, walk to the stairs at (13,12), step Up, approach (58,8) and face Down. At F507 the passengers occupy the three stair entrances. | Outside all four source areas. The working word is zero. The accessible barrel at (50,9) below deck has no placement. |
| Ordinary unmarked tile | Explicit Search gives investigation and empty text 423/412. | Same result at first restored control after the voyage. |

**Confirmed (remake, ordinary input).** The F609 church Continue route exits Map3 east to Map44. The deck barrel grants Quick Chicken and sets F139. Repeating the action, then leaving through Map3 and returning, gives barrel-empty 405/410 without a second grant. The below-deck herb grants one carried item and sets F140. A second search gives barrel-empty 405/410. With all joined inventories filled on a separate controlled copy of that save, the same barrel gives Full, preserves the party and leaves F140 clear. Dropping an item through the ordinary menu permits a successful retry. The full-pack condition was supplied to this copy; the walking, menu and inventory actions used real inputs.

From a carried Map58 save, take the earthquake route. The F507 docks again allow the deck pickup at (27,6). Accept the captain and board with F139 set. The captain's choice has no field menu or exploration control. The first ship input is below deck. The accessible barrel at (50,9) gives 405/410 with no receipt. The plank crew occupies (44–46,6). During deck line 2263 the directional and field-menu keys leave the player in place, the line active and the field menu closed. Bring up the plank, advance the deck dialogue, enter Battle08 and cast Egress on Bowie's turn. At F458 take the stairs above deck and face (27,6). F139 survives departure and the paid retreat. The response is 423/412 with no receipt. The walking deck and below-deck observations cover different coordinates; the zero-word F140 coordinate is outside the active areas. [Departure route and accepted inputs](pre-voyage-campaign.md#tower-return-through-first-damaged-ship-control) · [Deck and plank](map14-plank-deck.md#play-and-review) · [Battle08 retreat](battle08-new-granseal.md).

**Unknown.** The player's precise ship tile in the initial report, original natural paths to every placement and hardware timing. The [reported feedback](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1456#issuecomment-6843398513) was captured after returning to town. The [tower correction](opening-session-lifecycle.md#tower-exterior-search-admission) admitted Map40, verified area0 empty and Mithril pickup/repeat through private Content → GameSession, and used an authored Godot scene for menu and shortcut mapping. The [independent review of #1631](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1631#issuecomment-6679695453) retained those boundaries. The later docks route explicitly tested the town exit and repeat entry, captain No/cancel/Yes, first ship control and one step. Its [acceptance table](pre-voyage-campaign.md#tower-return-through-first-damaged-ship-control) and the [later plank acceptance](map14-plank-deck.md#play-and-review) contain no dock or ship Search action.

## Map and setup inventory

**Confirmed (static).** The current campaign supplies Search on all 31 map defaults in the first-raft inventory and their compiled variants. All defaults and selected variants below have a null input program. A null input program alone does not grant control during a script. Each row lists every **compiled** flag variant alongside its default. Placements are source receipt flags, including optional and later-area entries. Counts in parentheses are ordinary text rows per setup; a dash denotes no placement. A compiled row alone gives no route to the item. [Selection](../../content/private/pre-voyage-opening.json) · [Original field menu Search entry](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/menus/main/mainactions.asm).

| Map | Additional setup flags | Source placements (descriptions) | Campaign Search / entry evidence |
| --- | --- | --- | --- |
| 3 | 609, 506 | 220 empty chest, 128 (17) | Existing. New Game and F609 church return. |
| 19 | 501, 609, 506, 507 | 129–131 (3) | Existing. Castle entry and carried earthquake return. |
| 20 | 501, 609, 506 | — (5) | Existing. Castle stairs. |
| 21 | 501, 609, 506 | — (0) | Existing. Upper castle/tower route. |
| 40 | 506 | 132 (0) | Existing. Tower exterior; #1612 private controlled Search. |
| 57 | — | — (0) | Existing. Tower antechamber. |
| 66 | — | 213 (0) | Added. Overworld field between opening encounters. |
| 5 | — | 196,197,134 (4) | Added. Yeel. The later F530 setup is outside the package. |
| 43 | 612 | 135,136 (9) | Existing. Hawel's house. |
| 17 | 505 | 205,206 (0) | Added. Galam prison, ladder and kitchen. |
| 16 | 663 | 137,138,207,208,200 (8) | Added. Galam rally, guard and battle return. |
| 18 | — | — (1) | Added. Drawbridge/camp exit from Galam. |
| 60 | — | — (0) | Added. Tower stairs. |
| 58 | — | — (0) | Added. Tower return. The two pointers alias the same empty chest table. |
| 4 | — | 217 (2) | Added. Quake entry and return crossing. |
| 44 | 609, 506, 507 | 139,140 (0) | Added. Docks, stairs and captain. F609/F507 input observed; default/F506 tables checked. |
| 73 | — | — (0) | Added. The voyage init owns control; ordinary overworld travel occurs in the later chapter. |
| 14 | 458 | 139,140 (0) | Added. Default below-deck and F458 above-deck input observed; both item coordinates lack a marker. |
| 72 | — | — (0) | Added. Eastern crossing and approach to the Polca raft. |
| 7 | 701 | 142,143 (2) | Added. Year-later castle and audience. |
| 6 | 701, 702 | 210,211,141,209 (9) | New Granseal. Default/F701 shop notice, F701 well answers and F702 empty doorway and bookcase observed. [Town details](#new-granseal-and-ribble). |
| 69 | — | — (0) | Added. Battle09 return and Ribble approach. |
| 8 | 708 | 144,145 (4) | Ribble. Both setups exercised at the well, shop, door and tree. F708 diary and Mithril pickup/repeat observed. [Town details](#new-granseal-and-ribble). |
| 70 | — | 188 (0) | Added. Battle10 field return and cave route. |
| 62 | 77 | 150 (0) | Selected. Ordinary travel from the desert victory reached the shrine and its chest on the later route. Earliest pre-raft access remains **Unknown**. [Shrine Search](#hassan-the-shrines-elven-village-and-harpy-pond) |
| 71 | — | — (0) | Added. Overworld passage between 70 and 72. |
| 48 | — | 146,168 (0) | Added. Dark Caves entrance and Battle11 return. |
| 13 | 710, 799, 513 | 148 (4) | Added. Polca and mayor. F513 ordinary sign at (5,9) shows 425/4101 in Chinese. Enter at (9,19), face Left from (36,6) and collect Protect Milk with F148. |
| 52 | 512 | — (0) | Added. Mountain battle return and Bedoe entrance. |
| 10 | 722 | 149 (9) | Added. Bedoe stairs and audience. |
| 11 | — | — (1) | Added. Volcanon Shrine. |

Route evidence outside the named Search observations is for entering the chapter or map. Separate rooms, endgame sections, unopened doors and every individual item are not implied by the entrance. See the [Grans stages](pre-voyage-campaign.md), [eastern travel and conditional shrine](new-granseal-east-shrine.md), [caves through Bedoe](dark-caves-bedoe.md) and [Polca departure](polca-first-raft.md).

## Hassan, the shrines, Elven Village and Harpy Pond

**Confirmed (static).** The USA baseline and pinned SF2DISASM commit
`c834c652b6862bc5679fd7f69a38a7093206efc6` agree with the registered canonical map export.
Map9 default/F518 share four descriptions and the same item tables. Map62 default/F77 and
Map51 default/F520 have empty description handlers and share their respective item tables.
Map12 and Map23 compile their defaults, with zero and three descriptions respectively.
All eight compiled setups admit ordinary input. [Campaign selection](../../content/private/pre-voyage-opening.json) ·
[Source map entries](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries.asm) ·
[Search control](../../../docs/research/world/field-search-control.md)

**Confirmed (remake, ordinary input).** The full private interface granted each reward below and
gave the corresponding empty result on immediate repeat. The observations start from unedited
carried slots with the respective receipt flags clear. Positions and facings describe the
successful Search input. Markers are the faced working word masked by `$3C00`.

| Map and selected setup | Faced tile and reward | Stand and face | Marker and repeat text IDs |
| --- | --- | --- | --- |
| Hassan (9), F518 | (23,22) Running Pimento F153 | (23,23) Up | `$3000`, 405/410 |
| Hassan (9), F518 | (15,40) Mithril F154 | (15,39) Down | `$3000`, 405/410 |
| Hassan (9), F518 | (1,11) Mithril F201 | (2,11) Left | `$1800`, 403/408 |
| East Shrine (62), default | (9,5) Steel Sword F150 | (9,6) Up | `$1800`, 403/408 |
| Taros Shrine (12), default after Caravan acquisition | (15,7) Healing Water F155 | (15,8) Up | `$1800`, 403/408 |
| Elven Village (23), default | (24,9) Fairy Powder F157 | (24,10) Up | `$1C00`, 423/412 |
| Elven Village (23), default | (52,2) Secret Book F158 | (52,3) Up | `$1C00`, 423/412 |
| Elven Village (23), default | (29,27) Mithril F202 | (29,26) Down | `$1800`, 403/408 |
| Elven Village (23), default | (2,3) Vigor Ball F221 | (2,4) Up | `$1800`, 403/408 |
| Harpy Pond (51), F520 | (8,5) Healing Drop F159 | (9,5) Left | `$1C00`, 423/412 |

In Map23, take the existing stair from (22,9) with Left, landing at (57,3). The working word
at (52,2) is `$DC18`. Original `CheckArea` dispatches `$1C00` to the loose-item table first, so
the Secret Book path uses 423 and the repeat uses 423/412. The compiled 427/4119 description
would require a working marker outside the item kinds. The running remake reached the upper
wing by the stairs, granted F158 once and gave 423/412 on repeat and at the adjacent (51,2)
shelf, which has the same marker and no placement. [Original Map23 dispatcher and stairs](../../../docs/research/chapters/southern-travel-creed/elven-village-conversations-and-local-exploration.md#local-descriptions-and-item-search-precedence)

Hassan's church Continue restores the church position. Walk back to the F154 barrel for an empty
result, then exit to Map69 and re-enter Hassan. The F201 chest is still empty. East Shrine's chest
stays empty after walking out to Map70 and returning. Talk to the old man twice for the ordinary
F77/F729 save recipe. Cold Continue restores the shrine entrance and the F150 receipt. Taros and
post-rescue Harpy Pond both Save on the approach tile and repeat empty after cold Continue. Leave
Elven Village through the south exit and Save on Map68. Cold Continue retains all four village
receipts. Re-enter and Search the F202 chest again for the empty result.

For the representative full-pack check, fill the empty slots on a disposable Hassan save copy
with Medical Herbs. Facing the F201 chest through ordinary input gives Full and preserves the
items, closed block and clear F201. Drop a Medical Herb through the field Item menu and retry at
the same tile. The chest grants one Mithril and sets F201. A third Search gives 403/408. The controlled
copy supplies inventory capacity only. [Engine cases](../../tests/Sf2.Remake.Engine.Tests/FieldSearchTests.cs)

The older pond approach package covered walking and save continuity on Maps67 and 51.
Both maps are selected in the current campaign. Ordinary collection of the Map67 F214 reward
remains **Unknown** here. [Pond approach](harpy-pond-approach.md)

The selected rewards use the existing carry catalog. Steel Sword follows regular class-based
Equip rules. Healing Drop already has battle Use and field NoEffect. Running Pimento, Healing
Water, Fairy Powder, Secret Book and Vigor Ball retain their own unresolved consumption rules.
[Recovery and equipment](../content/campaign-items.md#shared-supplies-and-nearby-boundaries) ·
[Promotion items](../content/campaign-items.md#promotion-supplies)

**Unknown.** Original runtime behavior on these approaches and the earliest natural pre-raft East
Shrine visit. The selected Hassan default and Harpy Pond default have static table coverage. The
Map23 F762 services are outside this selection.

Reproduce the five-map slice from the [registered runner below](#hassan-through-harpy-pond).

## New Granseal and Ribble

**Confirmed (static).** The USA retail tables select the following coordinates and text IDs. Search checks the working tile's item marker first, then the first matching description. A callback runs with current story flags. After it returns, the dispatcher closes its windows. The town callbacks read flags, display text, request the well choice, sounds and sleeps. Item grants and receipt flags belong to the separate placement tables. [Original dispatcher](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/scripting/map/mapsetupsfunctions_1.asm) · [New Granseal default/F701](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map06/mapsetups/s4_descriptions.asm) · [F702 table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map06/mapsetups/s4_descriptions_702.asm) · [Both Ribble setups](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map08/mapsetups/s4_descriptions.asm).

| Setup | Ordinary text rows (faced tile → description ID) | Callback rows (faced tile → behavior) |
| --- | --- | --- |
| Map6 default/F701 | Books at (5–6,7) → 4084–85, (4–6,14) → 4086–88, (19,6) → 4089 and (20,17) → 4093. Signs at (17,13) → 4090 and (29,7) → 4092. | (16,13) reads F702, giving 4091 when clear or Bowie's 424 then 434 when set. (21,24) offers the well. |
| Map6 F702 | Same nine rows. | Only the well remains. The released shop doorway has no description at (16,13). |
| Map8 default/F708 | Shop sign (5,15) → 1361, quiet well (27,15) → 1362, papers (6,25) → 1353 and (26,12) → 1356. | Shop (6–7,15) and doors (7,25), (25,12), (22,24) read F708. When clear they give 1350 and 1351/1352 respectively. When set both give 424/434. Diary (24,8) displays 1357–1360 in order. Tree (15–16,18) gives 1354 before F731 or 424/434 afterwards. |

**Confirmed (remake, ordinary input in English and Chinese).** All five selected setups were reached from carried Continue slots using walking, interaction and the field menu. The save copies kept their original coordinates, terrain, inventory and story flags.

| Route | Input and result |
| --- | --- |
| Map7 castle → Map6 default | Face Up from (16,14) to read the lunch notice (4091). The adjacent ITEMS sign at (17,13) gives 425/4090. |
| Peter introduction → re-enter Map6 F701 from the castle | The lunch notice still reads 4091. Face Down from (21,23) toward the well. Confirm brings up 4094. Cancel returns control. Explicit Search then Right and Confirm selects No with the same return. Yes requests falling sound 88, waits 50 ticks, then requests splash 100 and displays 4095, “A lot of water.” / “水很多。” Both locales displayed the choice labels. All three paths close the window and preserve the party, gold and flags. Subsequent walking leads back to the audience. |
| Castle audience → Map6 F702 | Face Up from (16,14). Explicit Search gives ordinary empty 423/412. Enter the library through (8,11) and face Up from (5,8) to read 427/4084, GREAT VOYAGE /《伟大的航行》. |
| Battle09 return → Map8 default | Enter Ribble at (44,7) on Map69. From (27,16) the quiet well gives 428/1362. From (15,19) the tree gives 1354. Face Up from (6,16) or (7,26) for the shop notice or both locked-door lines. |
| Continue in Ribble after the mayor, F708 | The same shop and door give 424/434. The quiet well and hollow tree still give the earlier responses. Enter through (25,12), then face Up from (24,9) for all four diary lines. Face Up from (20,15) and Search to receive Mithril at (20,14), set F145 and obtain the empty response on repeat. |

**Confirmed (static only).** The well's F802 Yes branch waits a second 50 ticks before the splash and dry-well line 4096. No/cancel jumps over both sounds and both possible results. The F702-set arm inside the older lunch callback is distinct from the ordinary F702-table result. The F731-set tree response, remaining book/sign/paper tiles and alternate coordinates of shared callbacks are source and compiled-content checks. The Bright Honey (F144), Healing Seed (F141) and chests (F210 Angel Wing, F211 Healing Drop) have selected placements. The Antidote barrel at (7,15), F209, also has the matching terrain marker. The F702 walking probe entered its house at (3,20) but did not reach the tile beside the barrel. **Unknown:** natural access to the later F802 and F731 outcomes within the current campaign, and original runtime timing.

## Empty-table admission after Battle23

[Issue #2511](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2511) is a **Standard**
content slice. It restores explicit Search at ordinary control in the burrow and the walking
Map68 setup. Acceptance covers the compiled tables, the Battle23 victory-to-field handoff, menu
feedback and return to input, repeated empty searches, and the saved field visit. The slice
uses the existing item, description, input ownership and v6 persistence rules.

**Confirmed (static).** In the pinned USA source, `FieldMenu/@SearchAction` clears `d6`.
`ProcessPlayerAction` sets `d6=1` when Confirm finds no entity. `CheckArea` first checks the
working tile's object marker, then the area's description handler. With neither match, the
menu call displays text IDs 423 and 412 and closes the window. The shortcut call returns zero
and its caller opens the field menu. Item-marked tiles and handled descriptions take their
own paths. The current Godot no-entity Confirm also dispatches `new Search()`, whose default
is `FromMenu=true`. The managed `Search(false)` command follows the no-hit return branch.
Source-faithful shortcut mapping in the adapter is outside this slice. [Original control and
provenance](../../../docs/research/world/field-search-control.md) ·
[Remake Confirm dispatch](../../game/src/Exploration/ExplorationSessionView.cs) ·
[FieldSearch command](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldSearch.cs)

### Selected setup audit

**Confirmed (static).** The accepted `elven-village-v1` world has 54 retail map bodies and
98 corresponding compiled setups, counting each default and every installed variant in
`setups`. A setup pointer alone does not count as installed. Of the 98, 75 have at least one
Search record, 18 have a Search object with all three tables empty and five lack a Search
object. All 98 have a null input program. The additional `voyage-sea` body is a synthetic
voyage transition and has no retail setup or Search table. Keep script, choice and battle
ownership separate from the presence of a table. [Private selection](../../content/private/pre-voyage-opening.json) ·
[Map setup selectors](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/mapsetups.asm)

| Base category | Compiled setups | Evidence and admission |
| --- | --- | --- |
| Search object with no descriptions, chests or loose items (18) | Map21 default/F501/F609/F506, Maps57, 60, 58, 73, 72, 69 and 71 defaults, Map52 default/F512, Map61 default/F729, Map26 default, Map34 default/F784 | The empty tables admit menu Search when the field owns input. Map26 is the ordinary-control comparison. |
| Missing (3) | Map27 default/F523, Map68 default | Both Map27 populations share the bare-return description handler. Map68 also has a bare-return handler. Both maps' chest and loose-item tables are terminator-only. Relevant existing walking routes include the burrow entrance and completed cave and the Map68 approaches to Elven Village and the mine. The candidate admits all three setups with empty source-compiled tables. |
| Missing (1) | Map24 default | The installed visit starts the Fairy Woods invitation. No/Cancel returns to Map23 and Yes enters Battle44. The two retail chest records do not establish a free-field route in this challenge. The production GameSession's choice has no field input or Search. |
| Missing (1) | Map49 default | The normal Kraken route selects Battle16. The original has no fixed setup, both reward tables are empty and first victory returns on the raft to Map69. The original repeat-return fallback consumes `ms_Void`. A settled ordinary Map49 Search route in this remake remains **Unknown**. |

[Map27 source tables](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map27) ·
[Map68 source tables](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map68) ·
[Burrow return](willard-burrow-battle23.md#post-victory-menu-search) ·
[Map68 walking return](battle19-village.md#return-after-creed) ·
[Fairy Woods](fairy-woods.md#flow-and-deliberate-variation) ·
[Kraken repeat return](../../../docs/research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md)

The [candidate producer](../../../src/sf2tool/remake_field_search_content.py) applies the
existing Search compiler to just these three setups in the accepted world. A full rebuild of
the earlier chapter selection would discard later mounted content. The candidate changes
only the three Search objects and adds their pinned source provenance to `world.json`.
It shares the other 172 immutable gameplay members through hard links. It uses the selected
Chinese catalog with 2,383 messages and 204 names. The production reader admits all 27
encounters, including Battle44.

**Confirmed (published input admission).** The current gameplay selection is `field-search-v1`.
Its 173 files match the accepted candidate byte for byte. The changed `world.json` is an independent
file; 172 unchanged members link only to the retained canonical `elven-village-v1` predecessor.
Opening, entry and the `campaign-zh-cn-elven-village-v1` catalog are unchanged. All 12 Debug inputs
and 200 Windows delivery inputs resolve under canonical media; only the world payload changes.
The 2,855 public media rows are byte-identical because no visual or audio binding changes.
With the task candidate directory temporarily unavailable, the production reader accepted the
published world and catalog, restored the actual native v6 slot, matched its full gameplay payload,
and completed two empty menu Searches without changing the slot. This is published-input admission,
not another native run or a Windows export. The cold native Search boundary below remains open.
To roll back, restore the prior gameplay selection and its matching metadata; the retained
`elven-village-v1` remains readable, but its Map27/Map68 Search omission returns. The other three
roles need no rollback. Player installations and running sessions are not upgraded by selection.

### Observation and reproduction

**Confirmed (live Godot).** The zh-CN observation started on a controlled, legal Battle23
retry at Map26 (59,4). One step south reached (59,5), where the ordinary field menu gave
423/412 with no reward. Two ordinary Up inputs reached Battle23 through the cave warp.
The existing auto-victory setting supplied one result to the actual `GameSession` victory
consumer. That consumer cleared F423, retained F473/F781, set F523 and returned to
Map27 (27,19), Down. Two separate menu Searches displayed 423/412 without localization
fallback, owned input until dismissed, and preserved position, party, item custody, gold
and flags. The ordinary system menu wrote a v6 slot and returned to the field. This run
supplied the prior retry state and victory result without replaying combat.

**Confirmed (production managed reader and session).** With the same controlled retry,
the accepted base reproduced disabled Search in the F523 setup. The candidate enabled
Search in both Map27 setups and walking Map68. The Battle23 input and Map24 invitation
excluded field Search. The production restore of the actual native v6 slot settled at
Map27 (27,19), Down. Immediate recapture matched the entire decoded gameplay payload.
Two managed menu Searches returned 423/412 and preserved all flags, party items and
custody, gold and original slot bytes.

**Confirmed (native cold landing), Unknown (native post-Continue Search).** A fresh process
used the title/Witch Continue flow and reached settled Map27 from the native v6 slot. The
observer stopped before the cold menu Search when its combined check compared live integer
flags with JSON-decoded float flags. Godot compares array element types strictly. The
corrected observer converts the saved IDs to integers and reports victory flags, all flags
and gold independently. It awaits a fresh native run. The first two game attempts
established a missing observer start file and an incorrect field-menu key, corrected before
the passing fresh run. The process logs also record ObjectDB warnings. Original natural
Search reach and hardware presentation remain **Unknown**. [Godot JSON numeric parsing](https://github.com/godotengine/godot/blob/ed1daf0bf/core/io/json.cpp#L372-L378) ·
[Array equality](https://github.com/godotengine/godot/blob/ed1daf0bf/core/variant/array.cpp#L130-L153) ·
[Variant equality](https://github.com/godotengine/godot/blob/ed1daf0bf/core/variant/variant.cpp#L3039-L3045)

Use the registered inputs and the [locked Debug adapter](../development-and-verification.md#locked-net-workflow)
in a review checkout. Choose fresh ignored `$trial` and owned external `$run` directories.
The producer checks the canonical import and pinned upstream. Apply the standard media
bindings first and replace only the gameplay world path. Keep the candidate's linked
members read-only.

```powershell
. ./local/private-inputs.ps1
$shared = $env:SF2_SHARED_INPUT_ROOT
$upstream = Join-Path (Split-Path -Parent $shared) 'upstream/SF2DISASM'
$base = Join-Path $shared 'media/gameplay/elven-village-v1'
$canonical = Join-Path $shared 'derived/canonical-map-import.json'
uv run --locked python -m sf2tool.remake_field_search_content --base $base `
  --upstream $upstream --canonical $canonical --output "$trial/gameplay"

$bindings = uv run --locked python -m sf2tool.remake_media_selection | ConvertFrom-Json -AsHashtable
foreach ($binding in $bindings.GetEnumerator()) {
    [Environment]::SetEnvironmentVariable($binding.Key, $binding.Value)
}
$env:SF2_PRIVATE_EXPLORATION_CONTENT = "$trial/gameplay/world.json"
$flags = @(0..14) + @(32..43) + @(458..472) + @(508..522) +
    @(64,65,69,80,411,423,473,700,701,702,705,706,707,710,712,713,714,715,716,718,
      725,728,729,730,732,751,774,776,777,778,779,780,781,799)
@{start = @{
    map = 'map-26'; position = @{x = 59; y = 4}; player = 'entity-0'
    facing = 1; speed = 32; flags = @($flags | Sort-Object -Unique)
}} | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath "$trial/start.json" -Encoding utf8

$env:SF2_SAVE_ROOT = "$run/saves"
$env:SF2_SAVE_NAMESPACE = 'issue2511-review'
$prefs = New-Item -ItemType Directory "$env:SF2_SAVE_ROOT/$env:SF2_SAVE_NAMESPACE/sf2-preferences"
'{"formatVersion":1,"language":"zh-CN","runInBackground":true,"debugAutoVictory":true}' |
    Set-Content -LiteralPath "$prefs/input.json" -Encoding utf8
$env:SF2_HOST_UI_START = "$trial/start.json"
$env:SF2_HOST_UI_CASE = 'fresh'
$env:SF2_HOST_UI_OUTPUT = "$run/fresh.json"
$probe = 'res://probes/engine_field_search_admission_observation.gd'
& $env:GODOT_BIN --headless --audio-driver Dummy --path remake/game --check-only --script $probe
& $env:GODOT_BIN --headless --audio-driver Dummy --path remake/game --script $probe
```

For `cold`, use the same disposable namespace in a new process with a new output and TEMP
directory. Read the receipt and Godot errors as well as the exit code. To repeat the managed
slot check, load slot 1 with `OpeningSaveJson.ReadRecord` and pass it and the configured
`OpeningRestoreReader` to `SaveRecordRestore.Restore`. Recapture with
`GameSession.CaptureFieldSnapshot`, compare decoded `data`, then submit `Search` and
`Acknowledge` twice through `GameSession`.

To reproduce the denominator, enumerate the prepared baseline's defaults and installed
variants directly before applying the candidate. The synthetic transition is excluded.

```powershell
@'
from collections import Counter
from pathlib import Path
import json
import sys

world = json.loads(Path(sys.argv[1]).read_bytes())["world"]
counts = Counter()
for row in world["maps"]:
    if not row["id"].startswith("map-"):
        continue
    for setup in (row, *row.get("setups", [])):
        search = setup.get("search")
        kind = "missing" if search is None else (
            "populated" if any(search[key] for key in ("chests", "otherItems", "descriptions"))
            else "empty"
        )
        counts[kind] += 1
        if kind == "missing":
            print(row["id"], setup["id"], setup.get("input"))
print(counts)
'@ | uv run --locked python -X utf8 - "$base/world.json"
```

## Prism Flowers and the outside road

**Confirmed (static).** The selected Search pair has 136 installed retail setups, counting
each default and each mounted variant. Of these, 99 have populated Search objects, 24 have
empty Search objects and 13 lack an object. The synthetic voyage transition is outside the count.
Map53 has one chest record, and Map77 has an empty Search object.
[Publication and rollback](campaign-ending-publication.md)

| Missing setups | Existing control and scope |
| --- | --- |
| Map47, Map54, Map55, Map75, Map76, Map78 defaults | Existing walking or return routes. All six have empty source description and reward tables. [Bridge](battle28-bridge.md) · [Odd Eye](battle40-odd-eye.md) · [Nazca](battle34-nazca-voyage.md) · [Roft road](battle36-prism-galam.md#western-road-and-opening) · [Rainy crossing](battle32-jaro-moun-approach.md) |
| Map37 default and F999 | Ordinary cabin input on both visits. Both setups share one source chest. [Nazca](battle34-nazca-voyage.md) |
| Map59 default | A completed battle return restores walking. Other flags admit scenes or battle. The source Search tables are empty. [Zeon](battle43-zeon.md) |
| Map24 default, Map59 F543 and Map63 | Invitation, installed input program and EndGame bonus board respectively. [Fairy Woods](fairy-woods.md) · [Zeon](battle43-zeon.md) · [Battle00](battle00-terminal-design.md) |
| Map49 default | Kraken battle board. First victory returns to Map69. Ordinary field reach stays **Unknown**. [Kraken](kraken-hassan.md) |

[Issue #2820](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2820) owns the nine
additional walking setups.

**Confirmed (managed).** The Yeel rollback pair disables menu Search at settled Map53 (19,5)
and Map77 (57,32). The selected Search pair returns 423/412 on both maps and preserves the
same response at Map66 (19,24). From a controlled post-Roft start, ordinary entry takes the north Battle36 opening.
Search is unavailable during the opening and active battle. One DebugWin runs the usual
victory program, sets F536 and restores Map53 control. Ordinary walking exits north to Map77
and re-enters Map53. Repeat Search preserves party, custody, gold and flags. A current field
capture and restore at (19,2) support another Search and step.

**Confirmed (native adapter).** A controlled post-Battle36 start at Map53 (19,2) used the
ordinary field menu. Search displayed 423/412 in zh-CN, closed to field input, and Up reached
(19,1). Another Up crossed to Map77 (57,32). The same menu result closed normally and Left
reached (56,32). The live hello matched the clean Debug module, and ordinary Quit exited 0.

**Confirmed (chest boundary).** The installed 4,096 Map53 layout words match the canonical
Map53s1_Layout. The F192 Valkyrie chest at (24,27) is $D801. Adjacent words west, east, north
and south are $C025, $C005, $C05B and $C005. All four block walking. The map has no flag-copy,
step or roof records. A field start at (25,28) fails with map-entry-position, and the four
adjacent Battle36 squares have terrain 0, impassable for the walking leader. The inspected routes supply no legal stand for the chest. Actual
grant and natural retail reach remain **Unknown**. [Source setup and tables](../../../docs/research/chapters/moun-nazca-grans/roft-to-galam-and-battle36-admission.md#map53-default-setup-and-battle36-scan) ·
[Issue #2808](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2808)


## Reproduce

### Reproduce the Prism Flowers candidate

Load the registered USA inputs and resolve the Yeel rollback gameplay and catalog from the
pinned predecessor selection. Choose a fresh absolute `$task` under the checkout's ignored
`local/` for the exported selection and producer output. The producer keeps the existing
early mode when both catalog arguments are omitted.

```powershell
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. ./local/private-inputs.ps1
New-Item -ItemType Directory -Path $task | Out-Null
$shared = $env:SF2_SHARED_INPUT_ROOT
$baseRevision = '2c4f3c383d6cdcb83a09b63f038448f4e3402f31'
$selection = 'remake/docs/content/metadata/selection.json'
git show "${baseRevision}:$selection" > "$task/yeel-selection.json"
$trial = "$task/candidate"
$bindings = uv run --locked python -m sf2tool.remake_media_selection --selection "$task/yeel-selection.json" |
    ConvertFrom-Json -AsHashtable
$base = Split-Path -Parent $bindings.SF2_PRIVATE_EXPLORATION_CONTENT
$upstream = Join-Path (Split-Path -Parent $shared) 'upstream/SF2DISASM'
uv run --locked python -m sf2tool.remake_field_search_content --base $base `
  --upstream $upstream --canonical "$shared/derived/canonical-map-import.json" `
  --catalog $bindings.SF2_DISPLAY_CATALOG `
  --names "$shared/sources/localization/v1/full-text/names.zh-CN.jsonl" --output $trial
```

Read back the produced world and catalog separately. Compare both Search objects and the five
appended source rows, then compare the remaining world object with the base. Compare all 257
other gameplay files byte for byte. The catalog adds exactly one authority row for
name.item/80 with its existing envelope and translations preserved. The compact pair adds
1,006 bytes. Run the two managed cases against the published roles using the
[canonical readback recipe](campaign-ending-publication.md#reproducing-the-readback).

The initial chest trial tried a field start at (25,28) and failed with map-entry-position.
The acceptance decision in #2808 requires ordinary menu Search and direct admission of the
source chest and localized name. Chest acquisition, the opened block, repeated opening and
natural retail reach remain **Unknown**. The earlier invalid-start result is retained.

Use the [existing native launcher](../verification/debug-port.md#development-default) with a
post-Battle36 controlled start at Map53 (19,2) facing right, F486/F536 held, F436 clear and
the party/flags of the managed test. Select the candidate world and catalog together. Open the
ordinary field menu, select Search, dismiss 423/412, then move north twice to Map77 (57,32).
Repeat Search and walk west to (56,32). Record the live hello PID and adapter module alongside
the clean Debug build and the process exit. This observation starts at an explicit field seed.


## Late field Search candidate

The [#2820 candidate](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2820)
extends the selected `campaign-ending-search-v1` pair. It admits ordinary menu Search on
Map47, Map54, Map55, Map75, Map76 and Map78 defaults, both Map37 populations, and the Map59
default after ordinary control returns. The current selection still points to the predecessor.

**Confirmed (source and package).** The pinned source and canonical map import agree on the
empty reward and description tables for the seven ordinary setups outside Map37. Both Map37
populations use the same empty description handler and map-level chest table.
`disasm/data/maps/entries/map37/7-chest-items.asm` places item 51 at (25,8) with F185.
The other-item table is empty. Map59 receives its Search object through the producer's
default-only admission. F543 retains its input program and the existing battle arbitration.
Map24, Map49 and Map63 retain their existing admission boundaries.

**Confirmed (managed).** The production reader and `LateFieldSearchTests` exercise two
ordinary Searches and the next step in each empty-table setup. The Map59 test enters
Battle42 through the stairs, checks the combat lock, wins the completed repeat and
walks after Search settles. On each Map37 visit, the party walks from (29,8) to (25,9)
and faces the chest. Search grants item 51 once, sets F185 and swaps $D801 for $D802.
Repeat Search returns 403/408 with the same placement receipt and no second item.
Current field capture and restore retain the open block, flag, item and repeat feedback.
A full-pack trial preserves the closed layout, flag and inventory. Map53/77 Search and
the Battle36 input lock continue to pass.

**Confirmed (native adapter).** At a controlled Map47 start at (5,6), ordinary menu Search
shows 423/412 in zh-CN without fallback and Right reaches (6,6). A separate Map37 default
start follows the managed path, displays the localized item and subsequent empty-chest
feedback without fallback, and Down reaches (25,10). Both live hellos match the compiled
Debug adapter module. Both instances quit through the system menu and exit 0. Each exit
reports two leaked Godot ObjectDB instances. These observations use bounded controlled
starts.

The predecessor test run reproduced missing Map47 admission and a missing cabin Search
definition. The first candidate run exposed an armed Battle40 flag in the Map54 fixture
and the wrong repeat-feedback expectation for an opened chest. F999 sent the Map55
fixture into a scene. The settled tests use an F999-clear Map55 visit and a Galam repeat
return for Map59. The first native launch hit the minimum window
size and the second was rejected for a missing controlled-start envelope. The completed
observations use the supported window size and the documented format-1 envelope.

### Reproducing the late field Search candidate

Load the configured USA inputs and resolve the four roles through the selected pair as
recorded at [c086ec1c](https://github.com/FrankHZ/md-sf2-reverse-engineering/commit/c086ec1c).
Choose a fresh absolute `$task` under the checkout's ignored `local/`. Use the selected
gameplay and catalog as read-only inputs.

```powershell
. ./local/private-inputs.ps1
$shared = $env:SF2_SHARED_INPUT_ROOT
$upstream = Join-Path (Split-Path -Parent $shared) 'upstream/SF2DISASM'
$selection = 'remake/docs/content/metadata/selection.json'
git show "c086ec1c:$selection" > "$task/search-selection.json"
$bindings = uv run --locked python -m sf2tool.remake_media_selection --selection "$task/search-selection.json" |
    ConvertFrom-Json -AsHashtable
$base = Split-Path -Parent $bindings.SF2_PRIVATE_EXPLORATION_CONTENT
$trial = "$task/candidate"
uv run --locked python -m sf2tool.remake_field_search_content --ending-search --base $base `
  --upstream $upstream --canonical "$shared/derived/canonical-map-import.json" `
  --catalog $bindings.SF2_DISPLAY_CATALOG `
  --names "$shared/sources/localization/v1/full-text/names.zh-CN.jsonl" --output $trial
$env:SF2_PRIVATE_LATE_FIELD_SEARCH = $trial
```

Run the `LateFieldSearchTests` filter in `Sf2.Remake.Engine.Tests` with the
[locked SDK workflow](../development-and-verification.md#locked-net-workflow).
Compare the nine Search additions and their 20 source records, plus the single catalog
name for item 51. The compact pair adds 3,822 bytes and reuses the identical 257
other gameplay file identities. The two earlier producer modes reproduce their prior
outputs and receipts. For native review use the [debug launcher](../verification/debug-port.md#development-default),
the recorded controlled starts and both candidate JSON roles. Inspect the live field
menu, result, feedback locale and next movement through the semantic port.

### Hassan through Harpy Pond

Run from the repository root of a configured review checkout. Use the registered Godot
installation and the checkout's Debug adapter. `Rebuild.ps1` reuses the #1955 private world and
media. It compiles the new Search metadata, mounts the normal and selected icon pairs for
items 12, 121 and 122, then derives the Chinese catalog. It stages the launcher and writes one
candidate under the ignored `local/issue1941` directory. Use a fresh candidate destination and
fresh sample names. [Private input setup](../../../docs/operations/local-private-inputs.md#fresh-worktree-setup) ·
[Locked .NET workflow](../development-and-verification.md#locked-net-workflow)

```powershell
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. ./local/private-inputs.ps1
$repo = (Get-Location).Path
$handoffs = Join-Path $env:SF2_SHARED_INPUT_ROOT 'handoffs'
$review = Join-Path $handoffs 'issue1941'

uv sync --locked
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
Push-Location ./remake
try {
    & $env:DOTNET_BIN build game/Sf2.Remake.Godot.csproj --configuration Debug -p:RestoreLockedMode=true
} finally {
    Pop-Location
}
# On a checkout that needs its initial Godot resource import, run this once.
# & $env:GODOT_BIN --headless --path remake/game --editor --import --quit

& pwsh -NoProfile -File (Join-Path $review 'runner/Rebuild.ps1') -Repo $repo
$sample = 'village-' + [guid]::NewGuid().ToString('N').Substring(0, 8)
$seed = Join-Path $handoffs 'issue1834/slots/after-battle19-zh-CN.json'
& pwsh -NoProfile -File ./local/issue1941/Play.ps1 -Task village -Language zh-CN -Sample $sample -Seed $seed
$coldSeed = Join-Path $review "player-saves/$sample/search/sf2-opening/slot1.json"
& pwsh -NoProfile -File ./local/issue1941/Play.ps1 -Task village-cold -Language zh-CN -Sample "$sample-cold" -Seed $coldSeed
```

The first process enters from Map68, collects the four village rewards, checks immediate
repeats and saves after leaving the village. The second starts at the title, loads that save,
checks F157/F158/F202/F221, and re-enters the village for the empty F202 chest. Both processes
should exit 0. In `local/issue1941/runs/<sample>/`, `area158-result.json` records the upstairs
grant and `area158-repeat-result.json` records 423/412. In the cold sample,
`chest202-cold-result.json` records 403/408. Each launch writes to its own save namespace.

The registered `handoffs/issue1941/HANDOFF.md` gives the other route modes, their seed slots, and
the controlled full-pack sample. Archived candidate and earlier failed observations are in that
handoff's `receipts` directory. Keep the handoff and the ignored candidate available through
independent review.

### Towns and docks

For the towns in the prepared review checkout, run `./local/issue1759/play.ps1 town en` (Continue slot 2), `./local/issue1759/play.ps1 arrival en` (post-Battle09, slot 1) or `./local/issue1759/play.ps1 ribble zh-CN` (after the mayor, slot 1). Either language works at each entry. Add `-Observe -Run review` to replay the ordinary input checks in a separate namespace.

For the docks, start `./local/issue1757/play.ps1 Docks` and choose Continue, slot 1. Walk east from the F609 church, leave Granseal at (50,24) and use the two docks approaches above. `Voyage` starts at the tower return in slot 1. `Shops` starts at the F609 church with spending money in slot 2 for the [two shop counters](../content/profiles-and-trust.md#ordinary-campaign-shops). Each start seeds its own namespace once. All three use the same Chinese v2 publication.

Build the selected opening world using the [campaign producer](pre-voyage-campaign.md#preparing-the-ordinary-selection) and publish its finite inventory art and [current Chinese catalog](../development-and-verification.md#pre-voyage-chinese-consumer-observation). The catalog includes the actual compiled shop stock, nonempty Search rewards and the text from descriptions and callback branches across defaults and variants. Field receipt identity enables carry and Give. Equipment, item Use, promotion and other services retain their own capability checks.

For the ledger, join each selected map's canonical `chestItemTable`, `otherItemTable`, layout and `setupRoute` to its default and selected `areaDescriptions`. Inspect the compiled world's `search`, `input`, `setup` and `setups`; verify each placement against the faced marker and active area. Run the engine's `FieldSearchTests` and, with the prepared private world selected as `SF2_PRIVATE_TOWER_SEARCH_WORLD`, `TowerFieldSearchTests`. No per-frame trace or original runtime run is required for the static inventory.
