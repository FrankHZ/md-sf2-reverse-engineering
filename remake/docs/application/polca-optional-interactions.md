# Polca optional interactions

[Issue #2435](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2435) assigns
Standard rigor to this bounded check of ordinary village Talk. The acceptance question was
whether the reported callback could interrupt the player's current visit to Polca. The fixed
source, selected content and ordinary-input reproduction place the reported defect in Hassan.
The [optional-area inventory](campaign-optional-area-coverage.md#callback-and-interaction-follow-up)
tracks it there.

## Polca scope

**Confirmed, static.** At pinned upstream `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`disasm/sf2enums.asm` defines `MAP_POLCA=13` and `MAP_HASSAN=9`. Polca's default, F710
and F799 setups point to `ms_map13_EntityEvents`; F513 points to
`ms_map13_flag513_EntityEvents`. The similarly named `Map13_EntityEvent8` belongs to
logical actor 135 in the first table. `Map13_201_EntityEvent8` belongs to logical actor 136
in the second. The [Polca arrival evidence](../../../docs/research/chapters/eastern-parmecia/battle11-outcomes-through-polca-arrival.md#ordinary-polca-population-and-init)
owns population and setup priority.

**Confirmed, selected content.** The `tactical-base-v1` world admits all four Map13
setups and their Talk rows. Starting at their serialized Talk rows, the instruction walk found neither
a reference to `map9-entityevent8` nor a reachable `native-call` before a return, even
when following both sides of each branch. The default, F710 and F799 tables each expose
14 Talk rows reaching 25 programs. F513 exposes 14 rows reaching 28 programs. These are
structural bounds over selected instructions. **Unknown** includes each resident's
physical reach and the full ordinary interaction matrix in Polca.

To reproduce, read the pinned enum and `disasm/data/maps/mapsetups.asm` with
`git -C <registered-source> show <pin>:<path>`. Follow the setup pointer tables under
`disasm/data/maps/entries/map13/mapsetups/`. Resolve the tracked
[media selection](../content/metadata/selection.json) through the
[private-input setup](../../../docs/operations/local-private-inputs.md#selections).
In the selected gameplay `world.json`, take `world.maps` entry `map-13` and its three
`setups`. Seed the walk with the `program` locations of their `interact` events. Index
`world.programs` by ID. Visit each distinct (program, instruction), following explicit
target locations and fallthrough. Stop fallthrough at a jump, return, native call or
program end. Inspect the set of reached instructions and repeat for Map9.

## Hassan callback and ordinary reach

**Confirmed, static.** In `disasm/data/maps/entries/map09/mapsetups/`, both the default
and F518 pointer tables use `ms_map9_EntityEvents`. The population rows place logical
actor 134 at (12,20), Right, in both setups. The Talk table selects
`Map9_EntityEvent8` for actor 134 with event flag bit 0 set, which turns the resident
toward the player on entry. The [ordinary caller](live-map-event-selection.md) owns the
setup lookup and event ordering. In the pinned source, `GetActivatedEntity` in
`explorationfunctions_0.asm` puts the masked player facing in D2 on a successful
activation. `RunMapSetupEntityEvent` in `mapsetupsfunctions_1.asm` copies D2 into
`EVENT_RELATIVE_POSITION` before dispatch. The F725-clear callback requests 1365,
turns actor 134 Down, calls Sleep with 40, then assigns
`(EVENT_RELATIVE_POSITION + 2) & DIRECTION_MASK` to that actor's facing before 1366.
F725 set takes the 1370 branch.

The direction enum is Right=0, Up=1, Left=2, Down=3, with mask 3. From the tested
southern tile, Up is the latched direction and the computed resident facing is Down.
The existing [`FaceInteraction` instruction](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs)
uses that transform. Its [`GetRhodeFacing` producer](../../../src/sf2tool/remake_exploration_items.py)
is the related supported caller. This establishes the source relation and a bounded
implementation option for the Hassan owner.

**Confirmed in the running remake.** Using the selected gameplay and catalog in a
silent background Debug instance at 1920×1080, start from the walking tile after the
[Kraken landing](kraken-hassan.md#play), Map69 (27,55). Ordinary Left uses the town
warp at (26,55) and lands at Map9 (14,1). Walk to (12,21) and face Up. The Talk hint
selects resident 134, and the live event records interaction facing 1 and resident
facing 3. Read the text and advance it through the ordinary story input.

| Controlled progression state | Result |
| --- | --- |
| F516 set, F725/F518 clear | Talk displays 1365. Acknowledging the reading reaches `map9-entityevent8` instruction 5 and stops at `Unsupported / program-opcode`. The selected instruction is the `move.b` native call. Control remains held and 1366 is absent from the observation. |
| F516/F517 set, Rohde agreement F725/F727/F84/F418 set, F518 clear | The same Talk displays 1370 through `byte-567c2` and returns to field input at (12,21). |

For both checks use [the controlled campaign-field launch](../verification/debug-port.md#preparing-a-progression-start).
Use the normal population and init with `entity-0`, facing 2, speed 32 and text
settings (2,0,0). The first fixture had joined flags 0–10, active flags 32–42 and flags
64, 67, 68, 80, 501–513, 516, 700–703, 705–711, 716–718 and 799. The second adds
84, 418, 517, 725 and 727, representing the accepted
[Rohde choice](ribble-sword-rohde.md). From town entry use Down twice, Left twice,
Down 15 times, Right once, Down four times, Left once and Up once. Allow moving
residents to clear the path. Send `field interact`, observe the event and text ID,
then send `story confirm` at the reading waits until return or failure. The clear
branch's unsupported state also blocked the ordinary system menu. The isolated
instance was stopped after the failure was captured, and the F725-set control quit
through the system menu.

**Unknown.** The sample covers the remake's ordinary entrance and Talk with controlled
prior flag states. Natural play from a retained save, original hardware timing, other
approach directions, repeated interaction, and Cancel skip across a repaired
sequence require their own observations. The recorded failure and working alternate
branch support a Hassan follow-up under #2435.
