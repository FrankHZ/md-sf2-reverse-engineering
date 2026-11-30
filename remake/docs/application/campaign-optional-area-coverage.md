# Campaign optional-area coverage through first Pacalon

[Issue #2435](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2435) owns this bounded
inventory and its implementation slices. Rigor is **High** under the
[campaign agreement](remaining-campaign-risk-baseline.md): an omitted destination is not by
itself permission to open it. The current campaign ends at Battle26/first Pacalon. This inventory
separates a playable-stage omission, a future gate, an unusable source row and an unresolved
callback. The [tactical-base owner](tactical-base-design.md) owns slice A and its verification.
The umbrella Issue remains open.

## Accepted scope and remaining work

The selected gameplay successor retains the accepted Map46 visit, Hassan resident Talk,
untimed Fairy Woods and the repaired F762 Elven Village return. The current role is resolved
through [selection.json](../content/metadata/selection.json); historical package names below
identify the deliveries that introduced each capability, not a request to select an older package.
The later [empty Search admission](campaign-field-search.md) also preserves those capabilities.

The next bounded investigation is the Map21/Map44 default-zone pointer and caller provenance.
It must first establish a legal player-triggered path before proposing a repair. The broader
interaction matrix remains incomplete; the original warp inventory is not proof that every
current NPC and stage works. Later campaign gates and unusable source rows stay excluded.
Fairy Woods timing and records remain deferred under #2471.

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

Rows below use zero-based source-table ordinals. **Confirmed** means source/table or previously
accepted static component analysis, unless explicitly labeled as remake observation.

| Source seam | Classification at the current boundary | Owner / next action |
| --- | --- | --- |
| Map7 row0 (19,2) → Map46 | Accepted optional-room visit. No F802 predicate; F707 first settled year-later control and later supported castle visits share the door. | Slice A supplies the ordinary round trip, force population/Talk/Search, music and v6 save. [Base owner](tactical-base-design.md). |
| Map23 row3 (31,24) → Map24 | [Untimed Fairy Woods](fairy-woods.md) supplies the accepted ordinary invitation, actual Battle44, hidden foes, retry and return, introduced in `fairy-woods-v1` and retained by the selected successor. | #2470 is closed for the non-timed flow and ordinary save boundary. Timers and best records are explicitly deferred to #2471; they are not prerequisites for this branch. [Original trial](../../../docs/research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md). |
| Map41 row4 (6,7) → Map28 | Force Sword/head-opening route, not an early southern-shrine doorway. The central approach requires the F508 marker; F930 and the Force Sword Use caller own the head replacement. | Keep late route gated. [Original component analysis](pre-voyage-optional-locations.md#southern-shrine-and-excluded-connections). Early lance/head interaction remains distinct from the southern exterior. |
| Map50 row0 (27,3) → Map63 | Tunnel destination omitted. F999 owns the door copy at (27,6); Battle15 aftermath itself does not open it. The Ribble under-tree region is a separate area. | Defer tunnel/Claude/bonus route to its stage; do not infer walking reach from the wildcard battle row. [Shared storage/admission](../../../docs/research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#both-map50-admissions-and-shared-storage). |
| Map60 row22 Y26 → Map56 | Later tower-ascent component. Current F506 route connects the first five areas to Map58; F999 controls the later portal/layout changes. | Retain exclusion. [Tower component analysis](pre-voyage-optional-locations.md#southern-shrine-and-excluded-connections). |
| Map66 row0 (40,7) → Map63; row9 Y0 → Map77 | Northern Grans components, disconnected from the accepted southern and north-Yeel/Hawel approaches. F611 does not join them; Galam's north return is blocked until F999. | Retain exclusion. [Northern component analysis](pre-voyage-optional-locations.md#southern-shrine-and-excluded-connections). |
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
| Map21 `Map21_DefaultZoneEvent` and Map44 raw default-zone expression | Serialized root references exist. The Map21 label is embedded in Map44's inline action data; a root name is not proof of a standalone player callback. | Resolve pointer/marker/caller provenance before implementation. [Docks source owner](../../../docs/research/chapters/grans-opening/earthquake-town-through-docks-departure.md). Existing successful docks verdicts remain scoped to their observed route. |
| Map41 description/init; Map42 `cs_5FE9A` / `cs_5FF06` | Explicit source-service frontiers remain outside the admitted early shrine behavior. | Late Force Sword route, with marker/layout/recruitment conditions. [Late owner](../../../docs/research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md). |
| F762 Elven Village revisit | **Confirmed in the remake.** The selected successor includes the repaired Map23 setup and church anchor. Ordinary entry, later population/Talk, stairs, church Save and fresh Witch Continue have native observations. | #2514 is closed after implementation and paired publication. Map24 refusal, south exit and the earlier six-resident control have production GameSession evidence; their native replay remains **Unknown**. Do not reopen the missing-setup defect or treat the outstanding native samples as completed. [Repair and observation boundaries](battle19-village.md#check-ordinary-entry-and-the-v6-record). |

**Unknown:** natural reach for the other callback candidates, the complete interaction matrix
for each current map, and original hardware behavior.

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
