# Live map entity-event selection

[Issue #2442](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2442) uses
Standard rigor because one lookup serves the field hint, command submission and restored
visits across chapters. Acceptance covers ordinary character interaction in the selected
gameplay package, `voyage-v2`.

The original `RunMapSetupEntityEvent` selects the current setup before scanning its
ordered rows. The event index comes from the current physical actor. The last matching
setup flag selects the table, then the first eligible explicit or default row selects the
callback and its facing mask. The engine uses that rule when offering and submitting Talk.
The installed body identifies the visit for layout, population, entity actions and
persistence. Explicit scene commands own mid-visit changes to those surfaces. If the winning
selector names a table outside the admitted package, the visit keeps using its installed event
table. An admitted table with no match returns the usual no-interaction result.
[Source dispatch](../../../docs/research/chapters/eastern-parmecia/ribble-may-through-battle10-admission.md#mays-interaction-and-its-caller)
· [Selector evidence](../../../docs/research/world/map-data-inventory.md#setup-selection-and-rom-parity)
· [Runtime lookup](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationInteractionQuery.cs)

## Ribble acceptance

**Confirmed** on the normal Debug Godot scene with the selected package. Launch silently with
`debug_dev.py --campaign-field` and a fresh run directory. Use the controlled
`formatVersion: 1` start on Map69 at (44,8), facing Up, speed 32 and text settings (2,0,0).
Use joined flags 0–7, active flags 32–39, and F67, F80, F501–509, F700, F701, F702, F703,
F705, F706 and F707. Advance with `field up` into town, through the accusation at (15,28),
and into the mayor's house from (14,10). Acknowledge the scenes with ordinary story input.
The sample starts after Battle09 on the field approach and crosses the ordinary map entrance.

| Sample | Observed result |
| --- | --- |
| Base `16b3ef67`, same visit | F708/F709 set after the mayor. Face Up from (16,17) toward resident 133. Talk consumed the input without a reading. |
| Base, walk south and re-enter | The south warp clears F258. Re-enter from (44,8) on Map69 and face the same resident. Talk enters `map8-2c4-entityevent5`. |
| Fixed, same visit | Resident 133 enters `map8-2c4-entityevent5`. From (22,22) Up, the priest opens Church. From (5,13) Up, the merchant opens Shop. Talk to May in the southern part of town. Her event joins her once with F8/F40 set. Repeated Confirm after the recruitment returns the ordinary Search action at the sampled tile. |
| Save and restore | The controlled start has a diagnostic party origin. System Save was unavailable and Church Save returned an unavailable-save panel. Native cold Continue from this run is **Unknown**. The engine regression serializes a settled mixed visit, restores it in a fresh session and checks that the next Talk selects the same callback while preserving the working layout and installed cast. |

The native sample observed service entry and Church cancel. Purchases were outside the
sample and the controlled party carried zero gold. The baseline and fixed processes used
separate disposable runs. The larger sampled working-set peak was 1.38 GiB.

## Cross-map audit of the selected package

Resolve the [media selection](../content/metadata/selection.json) with
`sf2tool.remake_media_selection.debug_environment` and inspect the selected `world.json`.
For each map with alternatives, compare ordered `events` and `search` across the default
and admitted `setups`. Join `setup.variants[].flag` to `set-flag` instructions and map
entry writes, then check each relevant call and jump chain through the first free-field
input. Include battle-completion and join producers, which write flags outside ordinary
story instructions. None of the entry-flag lists writes a setup selector.

| Maps and admitted selectors | Finding at the ordinary interaction boundary |
| --- | --- |
| Map8, F708 | **Confirmed** in both native runs. `map8-zoneevent2` writes F708 after the explicit cast reload. Resident 133, priest 131, merchant 134 and May gain explicit event rows. [Mayor script and caller](../../../docs/research/chapters/eastern-parmecia/battle09-outcomes-through-ribble-welcome.md#mayor-scene-through-explicit-reload-and-control) |
| Map6, F701/F702 | **Confirmed** in the compiled package and source. `map6-zoneevent2` sets F701 after `cs-54f26` and returns to control in town. Resident 130's callback uses facing mask 1 in place of 3. The F702 caller is on Map7 and transfers to Map6, so Map6's F702 description change is selected on entry. [Peter introduction](../../../docs/research/chapters/eastern-parmecia/new-granseal-town-through-peter-introduction.md) |
| Map16, F663 | **Confirmed** in the compiled package and source. `map16-zoneevent0` sets F663 after `cs-51f88` and returns on Map16. Actor 145 stays in the cast. Its callback changes from the empty default to `map16-entityevent0` with mask 1. [Army departure and actors](../../../docs/research/chapters/grans-opening/battle04-to-battle05-content-route.md) |
| Map7, F701/F702/F805 | F701 is set on Map6. F702 aliases the default table and the caller already has a queued warp to Map6. F805 changes the live table after `byte-557d8`, removing resident 139's row from the normal predecessor's table. The scene installs that actor as a follower, which the ordinary Talk scan skips. [Audience transfer](../../../docs/research/chapters/eastern-parmecia/peter-castle-audience-through-town-return.md) · [Astral following](../../../docs/research/chapters/northern-travel-mitula/new-granseal-return-and-astral-following.md#following-caller-return-and-changed-state) |
| Maps 3, 19, 20, 21, 44, F501/F506/F507/F609 where routed | F501/F506/F507 come from battle outcomes. `cs-53c42` sets F609 on Map20 through the exorcism zone or Astral callback, then queues the Map19 warp before free-field input. Map20 has different F501/F609 entity and zone rows. [Exorcism and warp](../../../docs/research/chapters/grans-opening/battle01-to-battle02-content-route.md) |
| Map5 F650, Map10 F722, Map14 F458, Map17 F505 | A new visit selects the changed table. `ms-map43-initfunction` writes F650, `map11-zoneevent0` writes F722, Battle08 intro writes F458 and Battle05 outcome writes F505. F722 changes Map10's entity and zone rows. [Bedoe return](../../../docs/research/chapters/eastern-parmecia/volcanon-return-through-bedoe-king-choice.md) |
| Map13, F710/F799/F513 | `byte-5825e` sets F710 on Map13 and `map10-2d2-entityevent19` sets F799 on Map10. Both select equivalent event rows to default. F513 selects different Talk rows on the Battle13 return. [Polca setup](../../../docs/research/chapters/eastern-parmecia/battle11-outcomes-through-polca-arrival.md) |
| Maps 9 F518, 22 F522, 27 F523, 30 F785/F761, 33 F523/F783/F784/F786/F22, 34 F784, 40 F506/F507, 43 F612, 51 F520, 52 F512, 61 F729, 62 F77 | Equivalent event and description rows within each map's admitted setups. Current-visit writes include `ms-map43-initfunction` setting F612, `cs-5c914` setting F77 on Map62, `loc-5a296` setting F761 on Map30 and `map34-zoneevent0` setting F784 on Map34. |
| Maps 2, 5, 16, 17, 18, 36 F530, Map5 F28, Maps 3, 19, 20, 21 F543, Map19 F982, Map23 F762 | **Unknown** for those alternate tables. The selectors exist and the package omits the corresponding alternate tables. `byte-5a814` writes F762 on Map33, apart from Map23's entry. [Content coverage #2435](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2435) |

Run `uv run sf2 verify engine` or filter the engine test project to
`ExplorationInteractionTests.LiveTalkTableFollowsTheCallerFlagAfterAnExplicitPopulationReload`.
The cases cover an unrelated flag, a later override, a default row, an admitted empty table,
a default-setup alias and a missing alternate.
