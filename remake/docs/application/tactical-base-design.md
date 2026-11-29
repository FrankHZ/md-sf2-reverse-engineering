# New Granseal Tactical Base visit

[Issue #2435](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2435) owns implementation
of the [#1898 design](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1898)
under the [campaign agreement](remaining-campaign-risk-baseline.md). Rigor is **High** because
early and later castle visits, the live roster, shared item receipts, media admission and Continue
meet at the same boundary. The intended player outcome is an optional visit from each implemented
legal New Granseal castle stage, beginning with first walking control after the year-later scene,
conversations with the current force, ordinary field preparation and Search, and a return to a
usable castle save. The implementation and isolated candidate admit this visit; canonical media
publication remains with independent integration. The campaign remains
at the Pacalon/Battle26 boundary.

## Design owners and evidence

Use the L2 [map interaction](../../../docs/design/synthesis/themes/map-design-principles.md#action-and-interaction),
[return and persistence](../../../docs/design/synthesis/themes/map-design-principles.md#return-and-persistence)
and [service exchanges](../../../docs/design/synthesis/themes/progression-and-economy.md#source-static-service-exchanges)
from the [design map](../../../docs/design/design-map.md). L3 decisions come from the
[map exploration contract](../../../docs/design/contracts/world/map-exploration.md),
[Caravan service contract](../../../docs/design/contracts/party/service-interactions.md#caravan-source-boundary),
[campaign Search](campaign-field-search.md) and
[save and restore policy](opening-session-lifecycle.md#eligibility-and-restoration-recipes).

**Confirmed** below means static for original behavior unless the observation explicitly says
otherwise. The registered USA retail ROM is identified by the
[existing quote evidence](../../../docs/research/world/map-event-tactical-base-quote-state.md#provenance-and-reproduction).
The source column refers to `disasm/` at
[SF2DISASM master c834c652b6862bc5679fd7f69a38a7093206efc6](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm).
Read each named file with `git -C <registered-source> show c834c652b6862bc5679fd7f69a38a7093206efc6:disasm/<file>`.
The quote evidence pins caller and callee shapes to H1 and ROM. This design adds a direct source
inspection and an accepted-remake code inspection.

| Original boundary | Confirmed source behavior |
| --- | --- |
| Entrance and exit | `data/maps/entries/map07/6-warp-events.asm` row 0 requests a no-scroll transfer from (19,2) to (19,22) Up. `MAP_TACTICAL_BASE` is the enum alias for Map46. There is no story flag on the warp row. Map46's sole warp is (19,23) to `MAP_NEW_GRANSEAL_CASTLE`, Map7 (19,3) Down. Neither target is replaced by `table_FlagSwitchedMaps`. The separate Map7 south edge still exits to town. The symbolic/numeric warp scan found only this source entrance to Map46. |
| Initial load | `data/maps/mapsetups.asm` selects Map46's single `ms_map46` pointer table. `ExplorationLoop` in `code/gameflow/exploration/explorationfunctions_2.asm` allocates entities, loads their sprites, clears setup temporary flags, loads the map and calls init before ordinary control. `InitializeFollowerEntities` returns early for Map46. `map46/3-flag-events.asm` applies the initial block copy when F0 is set. Both maps share palette and tileset identifiers, while Map46 owns its own layout, working block copy and area. Return is a fresh Map7 entry using current flags, including the F805 setup and independent Astral follower selection. |
| Population and appearance | Map46 has 29 ally records in member index order and one fixed Astral resident (event 128), in addition to the player allocated by the loader. `ms_map46_InitFunction` tail-jumps to `InitializeTacticalBaseForceMembers` in `code/common/scripting/map/headquartersfunctions.asm`. Unjoined members are moved offscreen and idled. Joined reserves keep their authored placement and ambient behavior. Joined active allies other than the player take successive active positions in ascending ally order, face Down and idle. Death does not change the placement branch. The ordinary loader and active adjustment use `GetAllyMapsprite` with current class and HP; in field a dead ally uses sprite 190. |
| Talk | Normal `ProcessPlayerAction` reaches `GetActivatedEntity` and `RunMapSetupEntityEvent` for the faced resident. The common wrapper selects portrait and speech from the actor, subject to their available binding. Map46 events 0–28 tail-call `DisplayTacticalBaseQuote` with the ally ID. It opens the ally name window, chooses ID 1 at HP zero, otherwise `0xDC3 + ally` when active or `0xDE1 + ally` in reserve, displays the line and closes the name window. The name-window helper styles dead names and looks up the actual combatant name. Astral event 29 displays ID 11 and returns. The dynamic name window is a separate operation from the common portrait wrapper. [Quote evidence](../../../docs/research/world/map-event-tactical-base-quote-state.md) |
| Formation, Depot and Item | `map46/mapsetups/s2_entityevents.asm` and the default zone/item handlers contain no `j_CaravanMenu` caller. The shared C-button Caravan path in `code/gameflow/exploration/explorationvints.asm` requires the second entity to be a co-located Caravan. Map46 suppresses that follower along with the rest. An ordinary A-button uses `FieldMenu` and its normal Member/Magic/Item/Search behavior. Astral does not open Formation, Depot, Church, Shop, or an Item service. Existing Caravan callers outside the base still own Join/Purge, Depot and Caravan Item. [Caravan ownership](caravan-services-design.md#player-behavior-and-state-transitions) |
| Search and custody | Map46's two loose item rows in `8-other-items.asm` share receipts with Map7. Cheerful Bread (13) uses F142 in both maps, and Warrior Pride (119) uses F143 despite different placements. Source aliases in the two tables use the same flags and item operands. F142 is a pickup receipt, irrespective of the source comment. A successful claim sets the receipt read by both. Table membership alone does not establish a searchable or reachable location; see the effective-layout qualification below. Map46 has no chest or scripted item reward and the default description returns. [Original Search](../../../docs/research/world/field-search-control.md) |
| Music and saving | `map46/2-areas.asm` binds `MUSIC_HEADQUARTERS` (39), while Map7's area uses `MUSIC_CASTLE` (38). The exploration loop owns the palette-sensitive default music/fade path. `data/maps/global/savepointmapcoords.asm` has neither a Map46 savepoint nor a Map7 savepoint. The ordinary source church anchor for New Granseal is in town, Map6. The Map46 exit row does not write an EGRESS anchor. |
| Shared entry behavior | The no-scroll warp returns to MainLoop. Normal exploration entry then calls `HealLivingAndImmortalAllies`, which refreshes current HP/MP for living members and for Peter/Lemon, retaining Stun/Poison/Curse. This is a shared original entry rule. The accepted remake's ordinary walking rebuild carries party resources through. A local visit would use that existing remake policy. A decision to change shared recovery belongs at the map-transfer owner. [Current MapTransfer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs) |

**Unknown:** original natural reach and path timing for this castle visit, ordinary allocation and
quote presentation, both item claims in live play, original save/reload outcomes across the visit,
and human audiovisual quality. Existing controlled evidence establishes the documented helper
boundaries. A play run of the remake would establish only its own behavior.

## Implemented visit

The Map7 door is unconditional in every admitted setup. F802-only was the earlier publication
proposal, not the source entrance rule. First settled F707 control, the Peter visit and the
F802/F805 return therefore share the same door. This adds no later campaign admission.
The [year-later owner](new-granseal-east-shrine.md) owns those castle stages.

The producer selects Map46, its ordinary events and Search. Its initializer lowers to
`InitializeTacticalBase`, carrying the source's eleven active seats and defeated sprite190.
The ordinary population allocator owns member slots and aliases. The initializer rebuilds
joined/active/reserve lists from current flags, excludes leader0 from seats, preserves class
appearance for living members, uses the flame for defeated members, hides unjoined members,
and suppresses their actions. Active members keep collision and motion flags while taking
ordered seats. Reserve members keep their source positions/actions. No follower is allocated.
Cleared actions also clear their action-source binding, so v6 can reconstruct a valid visit.

Member callers select text1 when defeated, `0xDC3 + member` when active, and `0xDE1 + member`
when reserve. Existing event/portrait/text services own their lifetime. The optional
`displayMemberName` carries semantic identity separately from the body-substitution
`NameMember`; the panel resolves localized/custom names and defeated styling. Closing or
replacing the logical window clears the name, including an ordinary unnamed caller. Existing
callers default to the unchanged unnamed layout. Astral uses text11 and opens no service.

Music39 uses the existing Headquarters asset and source timer195; returning to Map7 uses
music38/timer210. Map46's source palette, tilesets and blockset equal Map7's; the isolated
producer reuses that admitted visual data and applies Map46's own area music and layout copy.
There are no new raster/audio files, adapter map checks or standalone base framework.

## Effective Search layout

**Confirmed, static source and decoded layout:** both source `8-other-items.asm` tables carry
Bread13/F142 at (2,6). Warrior Pride119/F143 is at Map7 (43,4) and Map46 (19,4). Both maps have
one active area `(0,0)..(23,23)`. The Map46 F0 copy is source `(24,0)`, size24×48, destination
`(0,0)` in `map46/3-flag-events.asm`. F0 is held by the legal leader roster. After the ordered
copy, Map46 (2,6) is `0x004F`, without a Search marker; (19,4) is `0xDC6B`, whose marker is
`0x1C00`. Map7's Bread cell is `0xF04A` (barrel marker `0x3000`), but its Warrior table position
lies outside the active area.

[CheckArea](../../../docs/research/world/field-search-control.md#confirmed-static-spine) computes
the faced tile from the actual view target and facing, then masks the layout word with
`0x3C00` before looking up an item row. A bare row cannot grant an item through description
fallback. Map46 has no description reward, roof/step copy, alternate setup or later OnLoad
write that turns the observed Bread floor into a searchable object. The normal F0 copy applies
across the selected early and later visits. These are bounded source/layout facts, not proof
about every possible original runtime state.

**Confirmed in the remake:** ordinary base Search granted Warrior Pride and F143. Search on
the Bread approach did not grant Bread. The castle approach granted Bread and F142. Returning
to the base retained both receipts, and repeating the effective Warrior Search added no item.
Both items remained exactly once after the subsequent castle cold Continue. Do not change the
marker, move the item, or extend the active area to satisfy the two static tables. The earlier
requirement to acquire both items naturally in both directions is superseded by this evidence.
The engine tests separately exercise shared receipts across two marked authored locations,
full-pack refusal, a freed defeated carrier, retry and no duplicate grant. That test is not an
original natural-reach witness.

## Save and Continue

Follow [unified v6 snapshots](opening-session-lifecycle.md#unified-settled-field-snapshots).
Ordinary system Save captures any eligible settled physical visit, including the base. It
preserves population identities, aliases, class/death appearance, actions, layout, custody,
flags and names without replaying init. No base service, map whitelist, special save recipe
or new format is added. The previous no-base-Save proposal and the attempted early regional
recipe expansion do not apply to modern writes. Legacy fixed-anchor/F802 readers are unchanged.

A `--campaign-field` start has Controlled battle origin and is not a v6-save-eligible predecessor.
For the observed round trip, a declared pre-session fixture used ordinary source-initialized
party data and the existing NewGame policy, explicit F707/411 and completed earlier battle
flags, joined0..6, reserve2, defeated1, custom name for member3, Map7(19,3) Up and EgressMap6.
It was captured through the actual v6 API before native mounting. This is an isolated controlled
state, not a natural New Game progression or an edited save envelope.

**Confirmed in the actual adapter:** ordinary north entry/exit, active and reserve dialogue,
flame/dead name, custom name, Astral, no followers, music39/38, effective item claims, base Save
followed by a fresh-process ordinary Continue, and returned-castle Save followed by a second
fresh-process ordinary Continue and one movement input. English and Chinese used the same
world; localized base lines/names had no fallback. Normal1920×1080 and actual3837×2137 large-text
panels kept name/body/hint separated. Native reads used state/input/projection, no screenshots.

**Unknown:** natural early-to-late campaign lineage, every member/class's human audiovisual
quality, original hardware timing, and authentic historical #1896/#1927 slot cold reads. The
registered historical slots could not be located after bounded index checks; retired packages
were not rebuilt. Existing historical verdicts are unchanged. Pure legacy-recipe and general
v6 tests remain behavior coverage, not historical-slot replay.

## Selected private delivery

The four-role [selection](../content/metadata/selection.json) pairs gameplay
`media/gameplay/tactical-base-v1` with display catalog
`media/display-catalog/campaign-zh-cn-base-v1`. Opening and Witch roles retain their
existing selections. These immutable reader roots contain the accepted Map46 candidate and
its bounded Chinese catalog; they do not publish private content to the repository.

Publication compared all 168 gameplay files and the catalog byte-for-byte with the reviewed
candidate. The 167 unchanged gameplay members still match `voyage-v2`. With the producing
checkout's scratch directory unavailable, the 12 Debug bindings, Windows input resolver,
private/public metadata projection and actual world/catalog reader passed; catalog admission
reported 2,281 messages, 204 names and no diagnostics. This is published-input admission,
not a new Godot run or Windows export. Existing native observations remain applicable by byte
comparison. The producer ordering correction changes only the order of 33 appended programs,
leaving the 1,354 prior programs and all program bodies unchanged.

Older installations may retain their matching selection revision. Recovery restores the
preceding gameplay/catalog pair and its generated metadata together; retain `voyage-v2` and
`campaign-zh-cn-v1` while they serve those readers. Player saves and the maintenance installation
were not changed. The remaining optional-area inventory and documented Unknowns still apply.

## Private preparation and verification

Use the current private-input configuration and locked `uv`. For reconstruction, `$gameplay`
selects the retained `media/gameplay/voyage-v2` predecessor and `$selectedCatalog` selects
`media/display-catalog/campaign-zh-cn-v1/world.zh-CN.json`; do not feed the already extended
current role back into this one-time mount. Supply pinned upstream and canonical map inputs
explicitly:

```powershell
uv run --locked python -m sf2tool.remake_tactical_base_content mount --base $gameplay --upstream $source --canonical $canonical --output local/issue2435/candidate
uv run --locked python -m sf2tool.remake_localization --world local/issue2435/candidate/world.json --corpus $corpus --names $names --entry $entry --upstream $source --previous-world $historicalWorld --previous-entry $historicalEntry --output local/issue2435/catalog
uv run --locked python -m sf2tool.remake_tactical_base_content catalog --world local/issue2435/candidate/world.json --base $selectedCatalog --derived local/issue2435/catalog/world.zh-CN.json --output local/issue2435/catalog/final-world.zh-CN.json
uv run sf2 verify engine
uv run sf2 verify adapter
```

The existing localization producer validates corpus identity, topology and control tokens.
Use the accepted full-text corpus/names and the historical localization-v1 predecessor catalogs,
not the old 215-row accepted seed. Its general current selection also yields unrelated changes;
the final bounded catalog command keeps every selected old entry, then adds only reached base
text/name identities. The delivery pair is `candidate/world.json` with
`catalog/final-world.zh-CN.json`. Added `world.text` IDs are1,11,3524–3552,3554–3582. Added
`name.ally` IDs are20,21,23,24,26,27,29. There are no changed/removed old entries. Final consumer
admission reports2281 messages,204 names and no diagnostics. The base entries exactly match the
catalog consumed in the native observation. Opening/Witch selection and entry catalog are unchanged.

Preparation is one bounded selected-role copy, linear in role bytes, and one Map46/program-closure
compilation. Only world.json differs from the input role; added world bytes are14,078,841,
within32MiB. The physical candidate occupies384,041,729 bytes. Final catalog is227,860 bytes.
The task's1.5GiB total increment and3GiB Godot peak limits remain; the observed native peak was
1,875,574,784 bytes (including the corrected DPI resize pilot). Compact receipts are bounded by
4MiB. The conservative retained task/environment/build total measured550,255,074 bytes
(including existing scoped outputs), below1.5GiB. The independent integrator owns candidate publication, media selection and scratch cleanup.
No private content or output is committed, uploaded or attached to the public PR.

Completed discovery failures are retained in the local handoff: initial system Python lacked
jsonschema; an early initializer discarded collision flags; the temporary legacy save test
exposed fallback anchoring; initial catalog inputs were historical/corpus mismatches; controlled
campaign starts correctly refused v6 Save; observation helpers needed a sprite-ready distinction,
Astral's unnamed identity and ordinary source-zone pacing. The native processes exited normally;
some reported the existing two-instance ObjectDB exit warning, while final castle Continue did not.

The [optional-area inventory](campaign-optional-area-coverage.md) owns remaining #2435 slices.
This visit does not complete the umbrella Issue or authorize other omitted maps.
