# Map Design Principles: Exploration, Interaction and World Continuity

<a id="map-design-principles-evidence-bounded-structural-patterns"></a>

You’ve spoken to the mayor of Polca three times. The south exit is open. **If you leave
now and come back, can you pick up where you left off?** A fresh visit costs you all three
conversations. Stay for the fourth and Luke can secure a raft that will be waiting outside
town. The difference is what you finish before you go.

## Connected Example: Polca Return to Southern Travel

Luke makes his suggestion after the first victory in Battle13. Keep Bowie alive and defeat
the enemy leader to get that return to Polca. Luke walks with the party, though he has yet
to join the Force. A repeat victory skips the meeting. Defeat or a successful retreat takes
you to Bedoe. [Battle13 outcomes](../chapters/eastern-parmecia/battle13-outcomes-through-polca-raft-grant.md#battle-outcome-and-where-it-returns)

Bowie can head south without the raft, without recruiting Luke and without taking Oddler
along. If you want to sail, turn back toward the mayor’s house while you’re still in town.
The original rules for each choice are **Confirmed** from the scripts. The route connecting
them is **Inferred**. Whether every branch can be reached in ordinary play remains **Unknown**.
[South exit](../chapters/eastern-parmecia/polca-departure-through-luke-recruitment.md#leaving-polca-and-reaching-the-scene)

## Action and Interaction

Face the mayor and talk to him again. On a fresh post-victory visit, before the bargain or
either request about Oddler, **each completed conversation advances the next one**. Finish
three and Luke steps in on the fourth. He offers to keep quiet about the mayor’s conduct in
exchange for a raft for Bowie. When the scene ends, the raft has a berth outside town.

On a fresh visit you lose those first three conversations. Reloading the current map
without rebuilding the town can preserve them. Once the bargain is complete, the mayor
just replies and leaves the raft where it is. Even if Ripster reappears after walking
away during the scene, the deal still stands. [Mayor contacts and grant](../chapters/eastern-parmecia/battle13-outcomes-through-polca-raft-grant.md#optional-mayor-contacts)

What counts as finishing depends on what you do. In Ribble you can search the tree all day.
To open it, face it from either eligible spot and **use** the Wooden Panel. The Achilles Sword
still waits in a separate chest. If nobody can carry it, the chest closes and you can return
with room. Here you can safely leave the prize behind. [Ribble tree and sword](../chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) · [Search](../../../research/world/field-search-control.md#confirmed-static-spine)

## Dialogue and Continuation

On your way out of Polca there are two chances to be asked about Oddler. **Does saying
no mean he stays?** It depends on who is asking.

| After the bargain | If you agree | If you refuse or press B |
| --- | --- | --- |
| The mayor asks and Peter turns to Bowie. | Oddler accompanies the group. | That conversation ends. The group stays as it was. The mayor has used his chance to ask. |
| Oddler asks for himself. | He comes along. | He explains the danger of staying, Luke pleads for him and Peter agrees. Oddler comes along without another prompt. |

Oddler can ask even if the mayor never did. Refusing the mayor leaves that possibility open
without guaranteeing it. Walking through the right area must trigger his event. Where two
areas overlap, the first matching event takes precedence, even if it plays no scene.
Following the group gives Oddler no battle slot. [The two requests and their triggers](../chapters/eastern-parmecia/polca-oddler-choice-and-following.md)

In the original a pending map event takes priority over a button press at the same check.
A opens the menu and takes precedence over C, which can open Caravan services, talk, inspect
or fall back to the menu. Exact input timing remains **Unknown**. In the remake, revealing
a whole line still leaves time to read it before confirming. You can walk again once the
scene releases control and pending events are handled. [Field controls](../../contracts/world/exploration-control-flow.md#player-action-and-entity-interaction-boundary) · [Dialogue](../../contracts/interface/dialogue-system.md#poll-order-and-distinct-consumers) · [Remake text](../../../../remake/docs/godot/audio.md#accepted-fast-text-speech-policy)

## Transport: Acquisition, Boarding, Travel and Landing

Take the south exit. An unlocked encounter can interrupt before exploration begins. On a
fresh arrival on foot, two things can happen independently.

- **Luke can join.** His scene checks whether the bargain is complete and he has yet to
  join. It doesn’t require Oddler to be following or the raft to be present.
  [Luke’s recruitment](../chapters/eastern-parmecia/polca-departure-through-luke-recruitment.md)
- **The raft can appear.** You need to have acquired it and its recorded berth must be
  on this map. Outside battle, try to step onto an unobstructed boarding point. The raft
  must be exactly one tile ahead in the direction you face. Miss it and you stay on foot.
  Line up and try again. You take the helm once the boarding sequence finishes.
  [Boarding](../chapters/southern-travel-creed/polca-raft-boarding-through-south-parmecia-entry.md)

Once aboard, how you head south matters. The fixed exit into South Parmecia checks for an
unlocked battle before placing the party. Cross the scrolling southern border away from
corners claimed by earlier exits and the same group and raft carry on without that battle
check. Whether both routes are reachable on a given trip remains **Unknown**. So does the
full raft landing sequence beyond the request to land. [Two southern exits](../chapters/southern-travel-creed/polca-raft-boarding-through-south-parmecia-entry.md#two-southern-exits-one-correct-destination)

The Caravan you earn on first defeating Taros has its own boarding point. Using its services
there leaves you on foot. Walk aboard to drive it. After a valid landing you’re walking again
and can trigger a walking encounter such as the approach to Battle19. [Caravan acquisition](../chapters/southern-travel-creed/battle18-outcomes-and-caravan-acquisition.md) · [Travel and landing](../chapters/southern-travel-creed/caravan-boarding-and-southwest-parmecia-travel.md)

## Return and Persistence

**Leave after three conversations and you’ll need four on a fresh visit. Leave after the
bargain and look for the raft.** The town rebuilds its population to match the current
story, using the last eligible version of the map. A reload of the current map can keep
changes to the terrain, while a scrolling crossing can rebuild terrain and keep the people.
A battle return uses the battle’s destination. Entering through an exit can bring a fight
first. [Battle return](../../contracts/battle/battle-control-lifecycle.md) · [Map selection](../../contracts/world/map-exploration.md#load-and-selection-order) · [Battle checks](../../contracts/world/map-entry-routing-state.md#battle-candidate-selection)

If you intend to quit, reaching the far bank doesn’t save the trip. A church save records an
Egress return point. A normal field load looks up a save point, while loading a suspended battle
resumes combat. The original’s complete behavior after power loss, including the exact state
of a trip interrupted at Polca, remains **Unknown**. [Church Save](../../contracts/party/service-interactions.md#church-save-runtime-seam) · [Original load](../../contracts/system/save-system.md) · [Remake Save and Continue](../../design-map.md#exploration-services-and-savecontinue)

The remake has playable routes through the mayor's bargain, boarding and a first water
step, and through Taros's first defeat and Caravan travel. [Polca and the first raft step](../../../../remake/docs/application/polca-first-raft.md) · [Taros Shrine](../../../../remake/docs/application/taros-caravan.md) · [Current campaign support](../../../../remake/docs/capability-status.md#campaign-feature-trace)

Return to the [gameplay overview](../gameplay-overview.md#exploration-moving-facing-and-discovering-a-result)
for the wider loop. [Chapter guides](story-progression.md#read-story-content-in-segments) follow the routes region by region.

<a id="pre-synthesis-evidence-audit"></a>
<a id="retained-2026-08-02-audit"></a>
<a id="current-thematic-evidence-review"></a>
<a id="evidence-matrix"></a>

## Map rules and evidence

[Movement and events](../../contracts/world/map-exploration.md#areas-events-and-items) · [Map structure](../../../research/world/map-content.md) · [Map layouts](../../../research/world/common-maps.md) · [Residents and triggers](../../../research/world/map-data-inventory.md) · [Movement between maps](../../../research/world/common-scripting.md) · [Map and exploration contract](../../contracts/world/map-exploration.md)
