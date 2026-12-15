# Campaign optional-area coverage through first Pacalon

[Issue #2435](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2435) owns this bounded
inventory and its implementation slices. Rigor is **High** under the
[campaign agreement](remaining-campaign-risk-baseline.md): an omitted destination is not by
itself permission to open it. The original inventory stopped at Battle26/first Pacalon. The
[current campaign](campaign-ending-publication.md) extends through the Witch farewell and
Battle00 terminal. The inventory distinguishes playable omissions, later gates, unusable
source rows and unresolved callbacks. The [tactical-base owner](tactical-base-design.md) owns slice A and its verification.
The umbrella Issue remains open.

## Accepted scope and remaining work

The selected gameplay successor retains the accepted Map46 visit, Hassan resident Talk,
untimed Fairy Woods and the repaired F762 Elven Village return. The current role is resolved
through [selection.json](../content/metadata/selection.json); historical package names below
identify the deliveries that introduced each capability, not a request to select an older package.
The later [empty Search admission](campaign-field-search.md) preserves those capabilities.
The selected [Magic Tunnel](magic-tunnel-access.md) also connects Maps50 and 66 to Map63
with the bridge, pipe and recruitment enabled. The original counts below describe the earlier audit.

The [Map21/Map44 default-zone audit](#map21-and-map44-default-zone-reachability) found no
ordinary trigger for either retained callback in the selected gameplay. Neither needs a repair
for the current stages. The remaining queue is the bounded review of other current-stage
interactions. Later campaign gates and unusable source rows stay excluded. Fairy Woods timing
and records remain deferred under #2471.

## Denominator and reproduction

**Confirmed, static:** at the selected pre-base gameplay role,52 admitted source maps expose281
base warp rows. The pinned source table order and trigger coordinates matched all281 consumer
rows:271 ordinary transfers,8 absent-destination frontiers and2 unsupported transfer shapes.
Seven conditional switched branches comprise3 transfers and4 absent destinations. This includes
all base rows, not only the player's currently traversable component. It is not a claim that
all rooms, script branches or optional battles have been played.

Source is `ShiningForceCentral/SF2DISASM` at
`c834c652b6862bc5679fd7f69a38a7093206efc6`, using the registered USA retail canonical-map decode.
For each admitted map, follow its header's warp pointer in `disasm/data/maps/entries.asm`, read
the corresponding `6-warp-events.asm`, resolve enum aliases from `sf2enums.asm`/`sf2const.asm`,
and compare row ordinals with ordinary/frontier events. `warpMap MAP_CURRENT` keeps the source
map;255 trigger coordinates are wildcards. Follow `data/maps/global/flagswitchedmaps.asm`
separately rather than counting a conditional replacement as another base row. Read pinned
files with `git -C <registered-source> show <pin>:disasm/<path>`. The ignored dispatch audit
retains the exact performed command and result; the named source tables and tracked producer
are the durable reproduction owners.

The base candidate adds one source map and its sole exit, and converts the existing Map7
entrance. Its282 base rows contain273 transfers,7 omitted destinations and the same2 unusable
shapes. Existing conditional replacements are unchanged. The producer's reachable Map46 program
closure contains33 programs and no native-call frontier; the independent unreferenced stubs in
the package are not runtime evidence.

## Transition inventory

Rows use zero-based source-table ordinals. Stage and queue labels refer to the original
first-Pacalon audit except where a later delivery is identified. **Confirmed** means source/table or previously
accepted static component analysis, unless explicitly labeled as remake observation.

| Source seam | Classification and later deliveries | Owner / next action |
| --- | --- | --- |
| Map7 row0 (19,2) → Map46 | Accepted optional-room visit. No F802 predicate; F707 first settled year-later control and later supported castle visits share the door. | Slice A supplies the ordinary round trip, force population/Talk/Search, music and v6 save. [Base owner](tactical-base-design.md). |
| Map23 row3 (31,24) → Map24 | [Untimed Fairy Woods](fairy-woods.md) supplies the accepted ordinary invitation, actual Battle44, hidden foes, retry and return, introduced in `fairy-woods-v1` and retained by the selected successor. | #2470 is closed for the non-timed flow and ordinary save boundary. Timers and best records are explicitly deferred to #2471; they are not prerequisites for this branch. [Original trial](../../../docs/research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md). |
| Map41 row4 (6,7) → Map28 | Force Sword/head-opening route, not an early southern-shrine doorway. The central approach requires the F508 marker; F930 and the Force Sword Use caller own the head replacement. | Keep late route gated. [Original component analysis](pre-voyage-optional-locations.md#southern-shrine-and-excluded-connections). Early lance/head interaction remains distinct from the southern exterior. |
| Map50 row0 (27,3) → Map63 | The selected pair admits the southern entrance. F999 opens the door at (27,6) on load. Battle15 aftermath alone leaves it shut. The Ribble under-tree region is separate. | [Paired landing and bridge approach](magic-tunnel-access.md#what-the-first-visit-can-reach) · [Shared storage and admission](../../../docs/research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#both-map50-admissions-and-shared-storage). |
| Map60 row22 Y26 → Map56 | Later tower-ascent component. Current F506 route connects the first five areas to Map58; F999 controls the later portal/layout changes. | Retain exclusion. [Tower component analysis](pre-voyage-optional-locations.md#southern-shrine-and-excluded-connections). |
| Map66 row0 (40,7) → Map63 and row9 Y0 → Map77 | [Early geography](pre-voyage-optional-locations.md#southern-shrine-and-excluded-connections) excludes both from the opening. The later [Map77 scroll](battle38-geshp.md#map77-south-scroll-and-the-geshp-opening) is connected. The player reached (40,8) with F999. Row0 has no flag test. | The [old interruption](magic-tunnel-access.md#reproduce-the-interruption) remains on rollback. The [selected pair](campaign-ending-publication.md#battle31-records-across-the-pair) admits the northern entrance and keeps Battle00 separate. |
| Map71 row2 Y0 → Map74 | Next mainline northern region beyond first Pacalon. The scroll and subsequent zone/Battle27 admission are separate steps. | Continue the existing campaign stage, not a side-room fix. [Pacalon departure](../../../docs/research/chapters/northern-travel-mitula/pacalon-departure-to-battle27-admission.md). |
| Map5 rows4 (4,64) and5 (22,11), MAP_CURRENT pair | Unusable source shape: row4 trigger Y64 and row5 destination Y64 lie outside the64×64 map. The source marks the latter unusable. | Preserve the explicit unsupported boundary. Do not wrap coordinates or widen the map. |
| Maps2/70/72 → Map71 replaced by Map78 on F530 | Later post-Battle30 population/region branch; three conditional omitted destinations. | Separate future campaign stage. Keep current F530-clear transfers. |
| Map60 → Map58 replaced by Map59 on F999 | Later tower branch; fourth conditional omitted destination. | Keep with the late tower/Force Sword route. |

The earlier eight missing destinations are therefore not eight immediately legal openings.
Map46 and the untimed optional trial have separate accepted deliveries. Future gates and invalid source
rows are not product defects merely because the package retains a frontier.

## Callback and interaction follow-up

A bounded static walk from each installed map/setup's event, Search and init roots follows
program locations, target/noTarget edges and fallthrough; it stops at end/jump or the first
native-call. It does not execute state predicates. This distinguishes unreachable serialized
data tails from a candidate caller path. In particular, trailing Map51 `dc.b` data after return
is not an observed playable stop.

| Candidate | What the bounded scan establishes | Queue boundary |
| --- | --- | --- |
| Hassan Map9 `Map9_EntityEvent8`, resident 134 | **Confirmed in the accepted successor.** F725-clear Talk completes 1365, the temporary turn and timed wait, the relative turn and 1366, then returns to field input. Repeat and mapped Cancel work at this boundary. The F725-set branch reads 1370 and returns. | The repair introduced in `hassan-talk-v1` remains in the selected successor; the retained `tactical-base-v1` predecessor reproduces the old stop. [Publication and rollback](polca-optional-interactions.md#selected-publication); [repair and reproduction](polca-optional-interactions.md#candidate-repair-and-reproduction). |
| Map21 and Map44 default-zone rows | **Confirmed, static.** Both maps retain the rows and have no zone marker in any admitted setup's working layout on the audited routes. | Keep the current admission. [Pointer, marker and caller audit](#map21-and-map44-default-zone-reachability). |
| Map41 description/init; Map42 `cs_5FE9A` / `cs_5FF06` | Explicit source-service frontiers remain outside the admitted early shrine behavior. | Late Force Sword route, with marker/layout/recruitment conditions. [Late owner](../../../docs/research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md). |
| F762 Elven Village revisit | **Confirmed in the remake.** The selected successor includes the repaired Map23 setup and church anchor. Ordinary entry, later population/Talk, stairs, church Save and fresh Witch Continue have native observations. | #2514 is closed after implementation and paired publication. Map24 refusal, south exit and the earlier six-resident control have production GameSession evidence; their native replay remains **Unknown**. Do not reopen the missing-setup defect or treat the outstanding native samples as completed. [Repair and observation boundaries](battle19-village.md#check-ordinary-entry-and-the-v6-record). |

**Unknown:** natural reach for the remaining unresolved callback candidates, the complete
interaction matrix for each current map, and original hardware behavior.

### Map21 and Map44 default-zone reachability

**Confirmed, source and USA retail ROM.** Both records start with `$FD00`. This selects the
default row after a zone request exists. Walking's `loc_5294` in `entityscriptengine_2.asm`
requires `(layoutWord & $3C00) == $1400` to produce event type 6. In
`explorationfunctions_2.asm`, `ProcessMapEventType6_ZoneEvent` passes its coordinates to
`RunMapSetupZoneEvent`, which selects the current setup, adds the signed displacement to the
table base and calls the target. The warp producer uses `$1000`. [Original zone consumer](../../../docs/research/chapters/grans-opening/earthquake-town-through-docks-departure.md#selected-zone-table-anomaly).

| Record | Resolved target and setup scope |
| --- | --- |
| Map21 `ms_map21_ZoneEvents` at `$53E8C`, displacement `$072A` | `$545B6` is `Map21_DefaultZoneEvent`, inside the awaited Bowie action list at lines 22–29 of `map44/mapsetups/scripts.asm` in `cs_54578`. The label precedes `moveDown 1`. Default, F501, F609 and F506 all point there. The later F543 setup selects its own zone table and lies beyond the accepted campaign boundary. [Stream provenance](../../../docs/research/world/map-event-scripted-transition-state.md). |
| Map44 `ms_map44_ZoneEvents` at `$54458`, displacement `$0414` | `$5486C` is `byte_54868+4`, the action pointer field in a Map6 fixed-entity record. The nearby `$5445C` return has no reference from the row. Map44 default, F609, F506 and F507 share the raw target. [Docks source owner](../../../docs/research/chapters/grans-opening/earthquake-town-through-docks-departure.md#selected-zone-table-anomaly). |

**Confirmed, selected remake content and consumers.** In `field-search-v1`, each of those four
admitted setups per map has one coordinate-wildcard `source-zone` with marker `$1400`. The only
executable roots pointing to `map21-defaultzoneevent` and
`raw-map44-zone-default-expression-boundary` are those rows. The first instructions are
`native-call moveDown` and the raw displacement frontier respectively. The HD opening, Witch
entry and Chinese display catalog accompany the same gameplay selection.

The two 4,096-word layouts match the retail decode word for word. Neither has a `$1400` word
under the marker mask, including secondary storage. Neither map has a door, flag or roof copy
record or a chest write. Their admitted init paths change actors or presentation without writing
layout words. The eight dock-scene copies before the scene leaves Map44 copy existing words
within that layout. Same-map boarding warps preserve it. In ordinary field input,
`MapEventDispatcher.Move` matches the candidate's working-layout word after obstruction and
door handling. Only a matching `SourceZone` event reaches `ExplorationDispatcher`'s zone entry.
[Movement dispatcher](../../src/Sf2.Remake.Application/Runtime/Exploration/MapEventDispatcher.cs) ·
[Zone entry](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationDispatcher.cs).

- **Map21.** The castle stairs from Map20 land at (3,16) and the tower return from Map40 lands at
  (9,2). The real guard interaction is Talk from (4,16) in the F608 phase. Its approach tile has
  marker zero, and the stairs (3,16) and tower exit (9,1) have `$1000`. These ordinary actions
  cannot invoke the default-zone row. [Castle route](pre-voyage-optional-locations.md#granseal-and-outlying-interactions).
- **Map44.** Map3 or earthquake Map4 enters at (1,25). The gangplank at (13,11) uses `$1000`
  under the early dock setups. In F507 the queue blocks the step from (13,12) before the warp
  check. The captain at (10,14) is entity 138, reached by Talk from (11,14) facing Left. The
  F507 handler `map44-1fb-entityevent7` returns on No or Cancel. Yes calls
  `grans-to-parmecia`, which carries the boarded scene through `voyage-sea` to Map14.
  In the original, this same Talk choice calls the beginning of `cs_54578`, whose action
  interpreter consumes the inline list containing the Map21 label. [Dock input evidence](pre-voyage-optional-locations.md#granseal-and-outlying-interactions) ·
  [Selected voyage route](continuous-voyage-design.md#map-and-story).

A control for the marker check is Map20 (27,52) with F501, where `$1400` and the explicit
`map20-1f5-zoneevent0` row both exist. Forcing either investigated row to run would instead
stop the remake at `program-opcode`. That failure requires a different caller or layout.
The serialized Map14-to-Map44 rows at (44–46,36) have marker zero in Map14's base layout.
**Unknown** covers any later working-layout route to those rows, natural original dispatch
outside the audited paths, and original execution at the two raw targets. Any separate
ordinary Map44 entry still starts with the same marker-free dock layout.

The player-facing result is that these rows do not block the admitted guard, stairs, dock
or departure interactions. Keep both rows as evidence of the source boundary. A future
repair needs a legal caller and working-layout word that actually select one of the targets.
Then scope the change to that caller or map admission and verify the first affected ordinary
input and return to control. This investigation leaves #2435 open for the other interactions.

#### Reproduce the static check

Load `. ./local/private-inputs.ps1` and run `uv run sf2 rom verify`. At the pinned source
revision named above, read the two `s3_zoneevents.asm` files, the associated setup pointer tables,
Map44 `scripts.asm`, and the Map6 record. The tracked H2 `map-events/routing-setup.json` and
`map-events/zone-programs.json` fixtures retain the target ownership and raw exclusion.

Resolve the four roles via `sf2tool.remake_media_selection.read_selection` and
`debug_environment(roles, shared_root())`. In the selected `world.json`, inspect Maps21/44
and their `setups[].events`, init paths and `layoutEvents`. Search executable program locations
in map, setup and battle roots and instructions for the two IDs above. Follow the F507 captain's
`prompt-yes-no` and call in the selected package. To reproduce layout parity, read the two
big-endian block/layout pointers from the ROM header at `u32($94B8A + 4 * mapId) + 6`.
Use `decode_map_blocks` on the bytes before the layout and `decode_map_layout` from the layout
pointer to the next map header, passing the decoded block word count divided by nine. Both
functions are in `sf2tool.h2.map_layouts`. Compare the ordered words to the flattened
`layout` in `world.json` and count the masked marker across all 4,096 positions per map.

## Acceptance and delivery boundaries

Slice A's actual ordinary route and qualified item reach are in the base owner. Shared layout
storage must be interpreted after flag/roof/step copies: a source item row may be a stale or
out-of-area coordinate, and cannot alone establish an available pickup. Native acceptance uses
running state/input/projection and errors, not screenshots or natural RNG equality.

Each remaining implementation slice must declare its exact owner paths, legal predecessor,
ordinary return and current v6 save boundary, required private media/catalog additions and
independent review. Main-gate owns canonical publication and cleanup. None of these inventory
entries authorizes bulk historical packages, new shared registries, an adapter map exception,
or a full research/native matrix.
