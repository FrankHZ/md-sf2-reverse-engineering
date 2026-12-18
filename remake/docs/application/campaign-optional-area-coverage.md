# Campaign optional-area coverage through first Pacalon

[Issue #2435](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2435) covers ordinary
rooms, branches and their interactions through Battle26 and the first drought visit to Pacalon.
The [campaign agreement](remaining-campaign-risk-baseline.md) applies. Rigor is **High** because
the same layout can serve different story stages and a missing destination can be intentional.

## Accepted scope and remaining work

**Inferred from the checks below:** the bounded queue is complete. We found no missing ordinary entrance,
resident interaction or reward within scope. The selected game includes
the tactical base, Hassan Talk, Fairy Woods, the F762 village return and empty-table Search.
The [controlled visits](#callback-and-interaction-follow-up) establish playable behavior for
those families. The table comparison also covers conditional setups outside those visits.

This review uses the [four roles at 3c95c7c9](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/3c95c7c9e97d5f38c3c23144eb22c644185e6f08/remake/docs/content/metadata/selection.json)
with the default original crossing. The epilogue build also supports the optional @3 crossing.
The [village and tunnel builds](remaining-campaign-risk-baseline.md#campaign-saves-and-rollback)
have separate save identities. Historical observations below apply to their producing builds.
Later chapters own the Magic Tunnel, Dwarven Village and ending. **Unknown** includes natural
whole-game histories, every possible flag combination, unobserved repeat visits and hardware timing.
Reopen a specific case with its legal predecessor, input, working layout and observed consequence.

## Denominator and reproduction

**Confirmed, static.** Freeze the 52 map IDs from `maps` in the
[pre-base selection](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/90fb880387b0a6366b6447c33aa5ec15bd310fa8/remake/content/private/pre-voyage-opening.json).
Their 281 retail warp rows originally gave 271 transfers, eight missing destinations and
two invalid shapes. Seven additional switched branches gave three transfers and four missing
destinations. On those same default maps the epilogue selection now has **279 transfers and
two invalid shapes**, plus seven transfers on the switched branches. Maps46 and 24 each supply
a return row outside that denominator.

After [setup](../../../docs/operations/local-private-inputs.md#fresh-worktree-setup), run
`uv run --locked sf2 rom verify` against [USA retail](../../../manifests/roms/sf2-us.json).
Use [SF2DISASM c834c652](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm)
and the [map and event comparison](../../../docs/research/rom-story-data-consumers.md#maps-and-events)
with the current selection above. Resolve `SF2_PRIVATE_EXPLORATION_CONTENT` via
`sf2tool.remake_media_selection.debug_environment(read_selection(), shared_root())`.
Compare eight-byte rows at the header pointer +30 to `world.maps[].events` in order, separating
flag-true substitutions first. Normalize 255 on each axis to wildcard or retained coordinate
and CURRENT to the source map. Check trigger, destination and facing.

### Selected interaction tables

Count each map body once, then each entry in its `setups` once, including later states on
the same maps. The second column of counts adds the two delivered side rooms. The last
column cross-checks the [earlier village audit](../../../docs/research/rom-story-data-consumers.md)
against the full epilogue package. Counts describe installed rows, including shared data.

| Confirmed in the default package | Original 52 maps | With Maps46 and 24 | All 78 maps |
| --- | ---: | ---: | ---: |
| Bodies / with `onLoad` | 108 / 108 | 110 / 110 | 140 / 139 |
| Entity placements / Talk rows including defaults | 791 / 825 | 821 / 857 | 988 / 997 |
| Zone / specific Use rows | 267 / 9 | 269 / 9 | 311 / 14 |
| Search with rewards / descriptions only / empty / absent | 77 / 8 / 22 / 1 | 78 / 8 / 22 / 2 | 90 / 12 / 32 / 6 |
| Chest / other item / description rows | 83 / 93 / 433 | 83 / 95 / 433 | 99 / 103 / 461 |

- **Selection and init.** At `MapSetups` ($4F6E2), compare ordered default and flag choices
  with `setup` using [the route parser](../../../src/sf2tool/h2/map_setup.py). On the 52 maps,
  44 defaults and 60 variants select 100 distinct bodies. Map7 F702, Map33 F783/F22 and
  Map40 F507 reuse defaults. Maps32/48/49/50/57/58/60/71 have no selector and an immediate
  end on load. All 130 choices across the full game now resolve, including
  [Map21 F543](ending-granseal-return.md#the-west-tower-guard). Match the sixth pointer's
  label to `onLoad.program` in lowercase with underscores converted to hyphens. Only Map24
  substitutes the authored invitation. Map64 is pipe scenery.
- **Residents and events.** Compare eight-byte entity records at pointer +0 through FFFF
  by position, facing and sprite. Assign ally IDs below 30 and number NPCs from 128.
  Compare selectors, entity flags and target labels at +4/+8/+16 through FD, retaining
  Map44's raw expression separately. All 821 placements and 857 Talk rows agree on the
  expanded set. Of those Talk rows 100 are defaults. Both Map52 bodies point directly to
  RTS. Specific Use covers Maps8/9/22/41, including [the balloon](cotton-balloon-floor-world.md#confirmed-remake-observations).
  All default item handlers return immediately. No map event carries `unavailable`.
- **Search.** Compare the header's +34/+38 four-byte rows through FFFF by coordinates,
  flag and item, repeated per body. Compare the setup's +12
  [description rows](../../../src/sf2tool/h2/map_descriptions.py) by position, menu condition,
  text pair or callback kind. Only Map24 omits retail reward rows. Map49's tables are empty.
  The four other missing Search objects are outside the early set, on both Map63 bodies,
  Map64 and Map59 F543. No general late-game Search claim follows.
- **Program stops.** From every `program` location under `events`, `input`, `onLoad` and
  `search` in the 110 bodies, follow nested instruction locations and fallthrough once per
  (ID, instruction). Explore both branch outcomes. Stop fallthrough at jump, return, end,
  end-map-script, request-bonus-battle or native-call. This visits 1,476 programs and
  17,177 instruction positions. The nine possible first native stops are seven warp guards
  and the two [default zones](#map21-and-map44-default-zone-reachability). Expanding to all
  map roots including battles adds only Map59 F543 input. [Sealing](ending-granseal-return.md)
  transfers control before ordinary input there. That setup omits the returning Talk row,
  two zone rows and Y37 exit. This walk checks references without simulating story state.

## Transition inventory

Zero-based rows below account for the eight original omissions and the invalid pair.

| Source | Ordinary route and stage |
| --- | --- |
| Map7 row 0 (19,2) → Map46 | F707 settled castle control and later supported visits share the [base door](tactical-base-design.md#implemented-visit). No F802 predicate. |
| Map23 row 3 (31,24) → Map24 | [Fairy Woods](fairy-woods.md) offers Battle44 or a return to the village. |
| Map41 row 4 (6,7) → Map28 | F508 installs the central approach marker on Map66. Force Sword Use opens the head with F930. The [southern entrance](pre-voyage-optional-locations.md#southern-shrine-and-excluded-connections) serves a separate area. |
| Map50 row 0 (27,3) and Map66 row 0 (40,7) → Map63 | [Magic Tunnel](magic-tunnel-access.md#what-the-first-visit-can-reach) now admits both. F999 opens Map50's door at (27,6) on load. Map66's row has no flag test. The [old stop](magic-tunnel-access.md#reproduce-the-interruption) belongs to a predecessor. |
| Map60 row 22 Y26 → Map56 | [Later ascent](../content/campaign-flags-late-campaign.md#ancient-tower). The opening uses Map58. F999 switches that destination to Map59. |
| Map66 row 9 Y0 → Map77 | [Later Grans scroll](battle38-geshp.md#map77-south-scroll-and-the-geshp-opening). |
| Map71 row 2 Y0 → Map74 | [Pacalon departure](../../../docs/research/chapters/northern-travel-mitula/pacalon-departure-to-battle27-admission.md) precedes Battle27 admission. F530 later switches Maps2/70/72 from Map71 to Map78. |
| Map5 rows 4 and 5 | The [source](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map05/6-warp-events.asm) marks both unusable. (4,64) is outside the 64×64 layout. The other end (22,11) has $C078, no warp marker and a Search description. Map5's door, roof, F940 and script copies leave that tile alone. The real stair uses (11,4) ↔ (4,57). |

**Confirmed, static.** The 14 guarded rows across all bodies consist of the Map5 pair in
four bodies, Map3 F543 rows 1–4 and the F640 switch in Map19 F543/F982. Movement intercepts
these before script execution. The last six belong to ending setups outside this review. The
[former castle and tower blocks](../../../docs/research/rom-story-data-consumers.md#epilogue-exits)
on Map3 row 0 and Map20 row 3 have [separate accepted routes](ending-granseal-return.md#walking-to-the-castle).

## Callback and interaction follow-up

The observations below use controlled starts or chapter histories. Native cold reads apply
only to the saves named by their owners.

| Case | Decisive check and limit |
| --- | --- |
| Tactical base | [Ordinary visit](tactical-base-design.md#effective-search-layout) gave Warrior Pride F143 on Map46 and Bread F142 on Map7. Reentry kept both receipts. Map46 Bread lacks the Search marker. Map7 Warrior is outside the active area. [Base and castle Continue](tactical-base-design.md#save-and-continue) used v6. |
| Hassan Map9, resident 134 | [Talk](polca-optional-interactions.md#candidate-repair-and-reproduction) with F725 clear completes 1365, temporary turn, wait, restored facing and 1366. Repeat and Cancel return control. F725 set gives 1370. The old stop belongs to the base-only release. Polca is Map13. |
| Map23 F762 return | [Native entry](battle19-village.md#check-ordinary-entry-and-the-v6-record) covered four residents, the following Fairy, Talk, stairs, Church Save and fresh Witch Continue. Refusal on Map24, south exit and the early six-resident control have managed coverage. Their separate native replay remains **Unknown**. |
| Map24 | [#2470](fairy-woods.md#verification-boundary) covered invitation, hidden enemies, battle, victory, return and retry. [#2471](fairy-woods.md#timing-and-records) adds timed results and a journey best. Managed saves cover v18/v19. Native checks cover timing, pause and [ordinary timed victory through v18 cold Continue and retry](../evidence/mid-late-showcase-e2e.md#timed-victory-and-cold-continue). Invitation and result transfer before free Search. [USA GetItem](../../../docs/research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md#map-content-and-actual-chest-availability) uses stride five in Battle44, probing X32–49 and missing both F215/F216 chests at X6/10. |
| Map49 | No setup selector or Search reward. [Kraken](kraken-hassan.md#observed-through-ordinary-input) first victory returns to Map69 (29,51) on the raft. Defeat and Egress return to Polca. The [original repeat fallback](../../../docs/research/chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md) uses `ms_Void`. A settled Map49 Search route remains **Unknown**. |
| Empty Search and rewards | [After Battle23](campaign-field-search.md#observation-and-reproduction), native Map27 F523 gave 423/412 twice with unchanged custody. Managed restore repeated it. Native cold landing succeeded. Native post-Continue Search remains **Unknown**. Both Map27 setups and walking Map68 have managed coverage. [First Pacalon](pacalon-first-visit.md#church-and-continue) covers town and castle pickups and cold receipts. |
| Maps41/42 | [Early door, stairs, F133 and Continue](pre-voyage-optional-locations.md#play-the-southern-shrine) work with the sword passage shut. The former Map41 description/init and Map42 `cs_5FE9A` / `cs_5FF06` stops are gone. [Managed late cases](battle39-ancient-shrine.md#the-force-sword-and-devils-head) cover F999 attraction with F901 clear, sword extraction, head Search, Use and Lemon's join. |
| Map51 | **Confirmed, static.** [Init](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map51/mapsetups/s6_initfunction.asm) calls `cs_5C3D8` with F470 clear. Its `csc_end` becomes instruction 46. No location enters the two trailing data bytes represented by native calls 47–48. [Pond Search](campaign-field-search.md#hassan-the-shrines-elven-village-and-harpy-pond) obtained F159. |

### Map21 and Map44 default-zone reachability

**Confirmed, source and USA retail ROM.** Both records start with `$FD00`. This selects the
default row after a zone request exists. Walking's `loc_5294` in `entityscriptengine_2.asm`
requires `(layoutWord & $3C00) == $1400` to produce event type 6. In
`explorationfunctions_2.asm`, `ProcessMapEventType6_ZoneEvent` passes its coordinates to
`RunMapSetupZoneEvent`, which selects the current setup, adds the signed displacement to the
table base and calls the target. The warp producer uses `$1000`. [Original zone consumer](../../../docs/research/chapters/grans-opening/earthquake-town-through-docks-departure.md#selected-zone-table-anomaly).

| Record | Resolved target and setup scope |
| --- | --- |
| Map21 `ms_map21_ZoneEvents` at `$53E8C`, displacement `$072A` | `$545B6` is `Map21_DefaultZoneEvent`, inside the awaited Bowie action list at lines 22–29 of `map44/mapsetups/scripts.asm` in `cs_54578`. The label precedes `moveDown 1`. Default, F501, F609 and F506 all point there. The epilogue F543 setup selects its own returning zone. [Stream provenance](../../../docs/research/world/map-event-scripted-transition-state.md). |
| Map44 `ms_map44_ZoneEvents` at `$54458`, displacement `$0414` | `$5486C` is `byte_54868+4`, the action pointer field in a Map6 fixed-entity record. The nearby `$5445C` return has no reference from the row. Map44 default, F609, F506 and F507 share the raw target. [Docks source owner](../../../docs/research/chapters/grans-opening/earthquake-town-through-docks-departure.md#selected-zone-table-anomaly). |

**Confirmed, selected remake content and consumers.** In the earlier `field-search-v1` and the current epilogue package,
each of those four setups per map has one coordinate-wildcard `source-zone` with marker `$1400`. The only
executable roots pointing to `map21-defaultzoneevent` and
`raw-map44-zone-default-expression-boundary` are those rows. The first instructions are
`native-call moveDown` and the raw displacement frontier respectively. The separate Map21 F543 row returns normally.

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
input and return to control.

#### Reproduce the static check

Use the registered inputs and locked ROM check above. At the pinned source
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
