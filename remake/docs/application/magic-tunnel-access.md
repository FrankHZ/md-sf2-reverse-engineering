# Magic Tunnel access from northern Grans

**Confirmed in the selected package.** North at Map66 (40,8) offers unavailable-destination feedback.
The move stops before Map63 admission. Replacing the event alone would hit a second guard
because the selected Map63 serves only Battle00.

[Issue #2921](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2921) covers diagnosis
and design under the [campaign agreement](remaining-campaign-risk-baseline.md). High rigor applies
because field visits, saves and the ending share a map. [#2923](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2923)
connects the two entrance loops. [#2925](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2925)
enables both bridge switches. [#2929](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2929)
adds the two pipe journeys to the [audio-bound bridge](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2928)
in an unselected managed candidate. Publication remains separate
under [#2435](campaign-optional-area-coverage.md#transition-inventory).

## Reproduce the interruption

The [Galam play report](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2435#issuecomment-7506958786)
records the late position and F999 at `90b2226d`. The observer did not step north. At
`38f0807854637139117d1b89e92e9ef25f1dd205`, resolve [selection.json](../content/metadata/selection.json)
with [read_selection and debug_environment](../../../src/sf2tool/remake_media_selection.py).
All 12 files resolved across gameplay `campaign-ending-peter-staged-v1`, opening `hd-staged-v1`,
entry `witch-v1` and display catalog `campaign-zh-cn-ending-late-search-v1`. Only gameplay
(world, main scenes and six opening inputs) ran through the campaign reader. Gameplay revision is 4.

Use [PrivateExplorationReader.CampaignStart](../../src/Sf2.Remake.Content/Scenarios/PrivateExplorationReader.cs)
with a v1 controlled map load, a nonempty boundary, `map-66`, `entity-0`, (40,8), facing 1,
speed 32, message speed 2, mouth control and view speed 0. Supply only flags
`0,7,32,39,65,67,70,71,76,80,488,515,534,537,538,910,999`. This reduced party passed
reader and membership checks. It does not reconstruct the player's save. In one
[GameSession](../../src/Sf2.Remake.Application/Runtime/GameSession.cs), submit at the current
revision and service sprite requests and simulation waits through the next input.

| Command | Observed result on Map66 |
| --- | --- |
| Start | Revision 1, Walking, PlayerInput at (40,8) facing north |
| Move North | 2, same position and facing, PresentationWait, `field-search` with `FieldSearchWait(Unavailable)` |
| Acknowledge that token | 3, `field-search-closed`, PlayerInput at (40,8) |
| Move West | `movement-requested`, then 18, PlayerInput at (39,8) facing west |

F999 stayed set. No command failed. [Move](../../src/Sf2.Remake.Application/Runtime/Exploration/MapEventDispatcher.cs)
matches the candidate marker before resolving collision. Even on `0xD097`, mask `0x3C00`
gives `0x1000`. Row 0 is an unconditional `warp-frontier` (`map-66-warp-0`).
[ExplorationDispatcher](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationDispatcher.cs)
returns feedback during preview, before validation, fade or transfer. Map50 (27,3) also has
a frontier. Map63 has empty events and entities, null setup and `ms-empty` on load. Map64 is absent.

## What the first visit can reach

**Confirmed in SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.** The [hub tables](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#entrances-four-exits-and-battle-admission)
give six no-scroll rows. Neither entrance tests F999. [Early geography](pre-voyage-optional-locations.md#southern-shrine-and-excluded-connections)
excludes the southern and north-Yeel approaches even with F611. F999 opens Galam's north gate
in another component.

**Confirmed in selected data.** Map66 has the Y0 scroll to Map77. A passable layout path
connects (40,8) to the edge at X57. The [tested X31 scroll](battle38-geshp.md#map77-south-scroll-and-the-geshp-opening)
alone cannot establish that journey.

**Inferred walking routes.** The second column uses selected layouts with
[FieldLayout.Load](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldLayout.cs) and
[OriginalMapTraversal.TryMove](../../src/Sf2.Remake.Domain/Maps/OriginalMapTraversal.cs).
Search four directions from each landing, stopping each branch on the next warp or zone
marker. Ignore actors and scripts. These are candidate inputs for a field implementation.

| Original requests and facing on arrival | First markers and interaction limits |
| --- | --- |
| 66 (40,7) → 63 (37,57) Up. 63 (37,58) → 66 (40,8) Down. | South returns immediately. North 17 steps reaches (37,40). |
| 63 (37,40) → CURRENT (17,2) Left. (17,2) → CURRENT (37,40) Down. | West nine times then South reaches (8,7), the pipe zone. The first west step uses stairs. |
| 50 (27,3) → 63 (8,51) Right. 63 (8,51) → 50 (27,3) Down. | From (27,7), North four times reaches the frontier after the [F999 copy](../../../docs/research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md#both-map50-admissions-and-shared-storage) changes (27,6) from `C444` to `0008`. F515 alone leaves it shut. From (8,51), East seven times reaches (15,55) via stairs. |

**Later source interactions.** [Pipe64](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#both-pipe64-scene-directions)
links (8,7) and (10,21) by scripted loads. From (10,21) the layout reaches the other
[bridge switch](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#bridge-toggle-and-layout-lifetime)
at (13,42) and the south side of Claude (21,25). Only this later component offers
[Talk or Arm use](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#talk-and-explicit-item-use-custody-and-result).
F29 clear supplies Claude and his pose. Talk without Arm shows 4177–4178. Talk with a
force-held Arm or Use 117 from (21,26) facing Up can consume it before awakening.
F29 held omits him on fresh entry. No local chest, loose item or description supplies this.
The [Moun pickup](battle33-moun-restoration.md#second-entrance-and-restored-town-managed-consumers)
does not implement recruitment.

## Decision for the next managed candidate

The [candidate producer](../../../src/sf2tool/remake_magic_tunnel_content.py) preserves the
[bonus board](../../../src/sf2tool/remake_battle00_content.py), visual, music and map identity.
It uses [compile_maps](../../../src/sf2tool/remake_exploration_maps.py) for both F29 setups and
[open_warps](../../../src/sf2tool/remake_battle36_content.py) for one matching frontier per entrance.
By default all four specific 0x1400 markers retain their callback and stop before movement.
`--bridge` admits the two rows sharing Map63_ZoneEvent0 as source zones in both setups.
The reader matches both switch rows to the callback's F256 branch or both stops to the
unavailable stub. Only `--scene` enables both pipe rows alongside the bridge. Claude's Talk
still gives unavailable feedback. The [interaction preflight](#talk-and-arm-preflight)
checks both Talk and Use before any recruitment change.

[ExplorationContentReader](../../src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs)
retains the single reset route, region, area and program checks.
[BindBonusField](../../src/Sf2.Remake.Content/Scenarios/ExplorationPopulationReader.cs)
accepts the inert board or validates the population, resident, init, exits and stops in both setups,
palette, layout events and entry writes. [BindSetup](../../src/Sf2.Remake.Application/Content/Scenarios/ExplorationDefinition.cs)
carries field permission. Start, [transfer and scroll](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs)
and [v6 visit and population bindings](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldVisitBindings.cs)
apply the same guard. The old board returns `board-only-map`. Ordinary F400 returns
`unsupported-field-bonus` even with F500. Move preview rejects either before consuming input.

[BattleEntry](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs) excludes the reset
route from ordinary selection and map-load continuation. Only
[BonusBattleEntry](../../src/Sf2.Remake.Application/Runtime/Exploration/BonusBattleEntry.cs)
consumes the ending request. [BattleMapLayout.Install](../../src/Sf2.Remake.Application/Runtime/Battles/BattleMapLayout.cs)
loads the selected setup before cropping (0,12), 32×36. The
[terminal returns](battle00-terminal-design.md#caller-and-return-authority), blocked suspend,
[battle restore](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleSaveStory.cs)
and save format are unchanged.

## Bridge execution

The [source callback and copy order](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#bridge-toggle-and-layout-lifetime)
distinguish a working write (`setBlocksVar`) from a write requesting a plane update
(`setBlocks`). The [compiler](../../../src/sf2tool/remake_exploration_programs.py) lowers the
former only immediately before the latter. Both use [copy-layout](../../../src/sf2tool/remake_exploration_scene.py).
[ProgramRunner](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs) commits
each instruction against the preceding working layout. Each closing pair runs within one
submission before the tick wait. No intermediate snapshot reaches the host. A standalone
working write across a yield remains unsupported. This binding makes no claim about VDP timing.

[Move and zone dispatch](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationDispatcher.cs)
start movement and install the zone init before physical arrival. With F256 clear the opening
script exposes one more cell per sound request, followed by the corresponding tick wait.
With F256 set the closing script exposes two edits per wait without a sound request.
The caller changes F256 after script return, before the final zone arrival wait releases input.
Collision reads the live words. A later scripted layout reload cannot reconstruct them from F256.

## Acceptance and counterexamples

From a [controlled shell](../development-and-verification.md#locked-net-workflow) with registered
selection, pass the pinned upstream and a fresh ignored checkout-local output directory.

```powershell
& uv run --locked python -m sf2tool.remake_magic_tunnel_content --upstream $upstream --output $output
```

Set `SF2_PRIVATE_MAGIC_TUNNEL` to the result. For the predecessor comparison set
`SF2_PRIVATE_MAGIC_TUNNEL_BOARD` to the original gameplay directory and `SF2_DISPLAY_CATALOG`
to the original selected catalog file. Run [MagicTunnelAccessTests](../../tests/Sf2.Remake.Engine.Tests/MagicTunnelAccessTests.cs)
in separate test processes with filters `FullyQualifiedName~MagicTunnelAccessTests&FullyQualifiedName!~OldBoard`
and `FullyQualifiedName~MagicTunnelAccessTests.OldBoard`. Retain only the detached save across
reader loads under a 2 GiB job limit. The party comes from New Game with controlled field positions
and flags. Controlled-origin parties cannot satisfy the settled save contract.

**Confirmed in managed sessions.** Both entrance loops and both CURRENT directions in the table
returned visible input with music and allowed the next move. North works without F999. The southern
door stays shut with F515 alone. Both F29 setups survived a v6 round trip. A changed resident sprite
survived restore and returned to the init pose on CURRENT. A seeded layout cell and F256 survived
CURRENT with the installed population. Leaving cleared F256 and re-entry restored the original cell.
The near pipe stopped movement in both candidates. The default candidate also stopped at
the southern switch. Controlled Talk beyond the pipe left F29 clear.
F400 with F500 rejected North at the same snapshot and West succeeded.

At the transfer boundary F415 and [all six Map66 unlocks](../../../docs/research/chapters/moun-nazca-grans/granseal-overworld-return-and-battle38-admission.md#independent-ordered-checkbattle-and-stopping-interface)
including F438 and F439 intercepted return before ordinary arrival. Incomplete bindings failed.
The old board rejected the candidate save, direct start, transfer, scroll preview and population
references. [Farewell](../../tests/Sf2.Remake.Engine.Tests/Ending/BonusBattleJourneyTests.cs)
installed the original crop and exercised combat input, suspend refusal and terminal outcomes
on the old board and both setups of each candidate.

### Bridge candidate

Append `--bridge` to the producer command with a fresh output. This mode and `--scene` mount
command 78 from the registered [retail preparation library](../content/asset-production-guide.md)
at `media/retail-preparation/v1/retail-v1/sfx/78` under the shared input root. Preparation
fails if either input file is missing or the command or WAV digest is wrong. Against the
[managed bridge candidate](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2926)
the only changes are one audio row in `world.json` and its runtime WAV. The 14 named
requests and both switch programs are unchanged.

Set `SF2_PRIVATE_MAGIC_TUNNEL_BRIDGE` to this output and run
[MagicTunnelBridgeTests](../../tests/Sf2.Remake.Engine.Tests/MagicTunnelBridgeTests.cs)
with `FullyQualifiedName~MagicTunnelBridgeTests`. In separate processes set
`SF2_PRIVATE_MAGIC_TUNNEL` to this same output and run the access filters above, adding
`&FullyQualifiedName!~SouthernDoor` to the first filter to exclude the predecessor stop.

**Confirmed in managed sessions.** From controlled Map50 (27,7) with F999, North four
and East seven opened the bridge. All 14 opening and seven closing waits retained the old
flag. Sound, tick and arrival waits rejected movement and settled capture. After a v6
round trip, North seven, West two and North six crossed to (13,42) and closed it. All
working words matched the initial layout. After another round trip South was blocked.
North then South reopened it. Crossing back closed it again. Leaving via Map50 with
the bridge open cleared F256 and re-entry restored the base layout. A direct Preserve
transfer to the disconnected CURRENT landing kept the open layout and flag.

With F29 set, a controlled restore at (13,41) supplied F256 on a closed bridge and
changed two copy sources. South ran the closing branch, cleared F256 and copied the
restored words. South could then reach (13,43) but could go no farther. Neither restore
nor collision repaired the mismatch.

### Pipe scene candidate

Use `--scene` in place of `--bridge` with a fresh output. Against the audio-bound bridge
only `world.json` changes. Both setups enable the two pipe callbacks. Eight new programs
and Map64 with its prepared visual are added. The [map binding](../../../src/sf2tool/remake_battle34_content.py)
checks the same registered preparation and canonical geometry. The original selection stays in use.

The [two source scripts](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#both-pipe64-scene-directions)
use native white fades and a final plane B Y clear. These lower to the existing fades
and absolute zero autoscroll. [High-speed rotation](../../../src/sf2tool/remake_exploration_actions.py)
uses the shared backward branch at `word_46020`. Recompiling Intro4, Map18 or Map27
from these same actions also retains that loop. Their installed programs are unchanged.

The reader binds private Map64 as scene-only with a void setup, ordinary follower
population and no battle. Field admission and visit reconstruction reject it.
[MapTransfer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs)
preserves settled white while replacing the base palette. The scene load replaces
geometry and detaches the view, keeping the old actors for one tick. Returning from
the pipe selects the live Map63 setup without entry writes, battle selection or init.
The following setup load rebuilds physical actors and waits for sprite service.
Input cannot resume on the interlude.

Set `SF2_PRIVATE_MAGIC_TUNNEL_SCENE` to the output and run
[MagicTunnelSceneTests](../../tests/Sf2.Remake.Engine.Tests/MagicTunnelSceneTests.cs)
with `FullyQualifiedName~MagicTunnelSceneTests`. Repeat the bridge and access filters
above in separate processes using this output.

**Confirmed in managed sessions.** With F29 clear, North 18 from Map66 (40,8),
West nine and South entered at (8,7) and landed at (10,21). Claude had stopped
pose 176. After a settled v6 round trip, South and North returned to (8,7).
Claude had class sprite 58. Another round trip allowed North. With F29 held,
the Map50 approach opened, crossed, closed and reopened the bridge. Walking to
(10,21) and through both directions omitted Claude. Each return restored base
geometry with F256 still set, including after save and restore. Walking back to
(13,42) ran the close branch and cleared F256. South remained blocked.

In both directions the four white fades bracketed two loads. The same music cue
followed the active map despite Map64's zero area cue. Followers returned with the
player. Rotation continued through the signed ±87 to ±127 scroll waits, then
scroll cleared before return. Allocation faced Up. With this wait servicing,
input resumed facing Down at the other marker, with camera follow restored and
no immediate bounce. During scripted waits, movement and settled capture failed.
These checks do not establish native timing, rendering, sound or uninterrupted
campaign access.

### Native pipe return

**Confirmed in the unselected candidate.** [Native QA for #2931](../evidence/magic-tunnel-scene-return.md)
observed both white transitions per journey, a rotating player, opposite scroll
directions and continued shrine playback. Both landings restored camera follow
and accepted another step. Arrival facing varied. The
[original draw gap](../evidence/magic-tunnel-scene-return.md#rear-plane-gap)
occurred in both directions. The [corrected adapter](../evidence/magic-tunnel-scene-return.md#wrapped-rear-submissions)
submitted wrapped rows across both boundaries and retained control and music
on return. Final pixel coverage and audible continuity remain unverified.

### Native bridge audio

**Confirmed from pinned source.** In SF2DISASM `c834c652`, `sf2enums.asm` assigns
`SFX_DOOR_OPEN_HIGH_PITCH` to 78. The [slot classifier](../../../src/sf2tool/remake_h4/audio_source.py)
uses the H2 header parser on `sounddriver.asm`. Type 2 `sfx_0E` activates YM4 and YM5
(`byte_1D7A` and `byte_1D87`). The YM6 target `byte_1D94` begins with FF.
[SessionAudio](../../game/src/Audio/SessionAudio.cs) resolves the name through its timer
suffix. Map63 plays `MUSIC_SHRINE` (35, Timer B BD). The [finite selection rule](../godot/audio.md#finite-sfx-overlap)
chooses the sole command 78 recording, `SFX_DOOR_OPEN_HIGH_PITCH_TIMER_CB`, without retiming.

**Confirmed in two isolated native Debug launches.** Use `--campaign-field` with the [debug launcher](../verification/debug-port.md#development-default)
and the v1 settings and flags above, changing the start to Map63 (14,55) facing East (0).
Override the eight gameplay readers and the display catalog from the candidate. Keep the
registered opening and entry roles. Verify each launch against the same built module.
Use ordinary field commands and observe state, audio and layout rows 40, 44, 48 and 52.

- On the managed predecessor, Right stopped at the first Sound wait with
  `presentation-unavailable` and `audio-content-unavailable`. No effect started.
  Menu was unavailable and the observer stopped its own process.
- With the binding, Right reached (15,55) with F256 set and 14 changed words. Fourteen
  distinct wait tokens started command 78 with requested BD and recorded CB. Live
  players reported YM4 and YM5. Five finished naturally and nine were stopped by
  subsequent starts in this run. The split can vary with scheduling.
- Up seven, Left twice and Up six reached (13,42), cleared F256 and restored the
  observed layout without another start. Down was blocked and Up reached (13,41).
  No session or playback error appeared. Menu Quit exited 0 with a warning about
  two leaked ObjectDB instances.

**Unknown.** Dummy playback does not establish audible or hardware fidelity. Continuous
natural access, ordinary F400 reach, successful recruitment, visual fidelity
and cold Continue remain unverified. A natural F400 witness requires a separate field
outcome design.

## Talk and Arm preflight

**Confirmed in managed sessions for [#2935](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2935).**
The interaction tile is reachable. Neither command recruits in the retained, unselected
[#2929 pipe candidate](#pipe-scene-candidate) (world 105,611,529 bytes, catalog 361,623).
At `8b8a421a98389fcb47b6eff0313f887e50dba98b` use
[ReadWorld](../../tests/Sf2.Remake.Engine.Tests/Battle42OutcomeTests.cs) with
`SF2_PRIVATE_MAGIC_TUNNEL_SCENE` (OpeningNewGameReader seeds 123 and 456, bundled zh-CN).
Follow [StartAt and Complete](../../tests/Sf2.Remake.Engine.Tests/MitulaReturnTests.cs)
with these overrides. Keep all New Game actors unchanged except ally 22.
Give that member zero HP, the original four spell slots and the pack below. Set gold to 60.
Use Map66 (40,8) Up at speed 32, [the flags above](#reproduce-the-interruption) plus F22,
text settings (2,0,0), restored base palette (period 3), step counter 0 and Egress Map56.
Actors 0 and 7 are active. Member 22 is in reserve.

Walk North 18, West nine, South through the pipe. From (10,21) walk East twice, South
three, East seven, South three, East twice and North. At (21,26) facing Up, revision 1473,
`QueryExplorationInteraction` returned `entity-29`. In both runs `Interact` on that target
produced `FieldSearchWait(Unavailable)`. Acknowledging its token restored PlayerInput at
revision 1475. [Interact](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationDispatcher.cs)
returns this feedback before running the callback.

| Controlled state | QueryFieldActions after Talk | Direct `FieldUseItem(ally-22, 0, 117)` |
| --- | --- | --- |
| F835 set, four empty slots (127) | No joined member offered 117 | Rejected with `field-item-slot` |
| F835 clear, `[117, 127, 127, 127]` | One Arm, slot 0, word 117, Use null | Unsupported with `field-item-effect-unsupported` |

These direct submissions tested rejection at the current revision. Neither was an available
menu action. [FieldActionView.Use](../../game/src/Exploration/FieldActionView.cs) disables
a null effect. Each rejection preserved the current snapshot. Actor records, active allies
and item custody matched pre-Talk state. F29 and F61 remained clear, F835 retained its
input value and the depot held no Arm.

In both runs `QueryFieldSnapshot` initially reported `field-visit-action-pending`.
After three single simulation ticks capture succeeded at revision 1478. A v6 in-memory
round trip through `OpeningSaveJson` and `SaveRecordRestore.Restore` as in
`MitulaReturnTests.ColdRestore` retained position, facing, interaction target and Arm
count. South reached (21,27). West twice, North three, West seven, North three and West
twice returned through the pipe to (8,7). North reached (8,6) with control.
Post-join saves, native Continue and a continuous Moun journey remain **Unknown**.

### Minimum change for a later candidate

**Proposed.** Admit both callers together in a successor to the pipe candidate. Keep the
existing menu, party services and save format. Protect the following boundaries before
selection.

- **Producer and reader.** [prepare](../../../src/sf2tool/remake_magic_tunnel_content.py)
  leaves `Map63_EntityEvent0` unavailable and selects no item tables. Enable that callback,
  remove its feedback override and include Map63 in `itemEventMaps`. The
  [item compiler](../../../src/sf2tool/remake_exploration_items.py) already reads guarded
  rows, but its inventory service allowlist omits both Map63 callers. Bind only the reviewed
  lookup and removal forms. Check both paths to `cs_5CBB4` for unresolved native calls
  with [include_approach_programs](../../../src/sf2tool/remake_battle34_content.py).
  [compile_maps](../../../src/sf2tool/remake_exploration_maps.py) inserts item rows before
  entity rows. [BindBonusField](../../src/Sf2.Remake.Content/Scenarios/ExplorationPopulationReader.cs)
  currently requires 11 events with unavailable Talk at index 4 in **both** setups.
  Admit the complete paired variant with the specific guarded row and working Talk in both.
  Reject partial mixtures. Preserve the board, stop, bridge and pipe forms. Keep ordinary
  F400 blocked even with F500 and [Battle00](#decision-for-the-next-managed-candidate)
  exclusive to the ending with its original crop, suspend refusal and terminal returns.
- **Dispatch.** [PrivateFieldPreparation](../../src/Sf2.Remake.Content/Scenarios/PrivateFieldPreparation.cs)
  admits carry through the Moun pickup. A `UseItem` row adds `MapEvent` for that item across
  the world. [FieldCommands](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldCommands.cs)
  checks [member, slot and exact word](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldInventory.cs)
  through [FieldRecovery](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldRecovery.cs).
  Match 117 only on Map63 at the player's tile (21,26), Up, F29 clear. Wrong tile,
  facing, map or held F29 should give no-effect feedback without consumption. Reject
  stale selections and keep Caravan Use separate.
  [Talk](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationInteractionQuery.cs)
  uses the live setup and a reachable non-follower. Item matching reads the loaded events
  with live flags, so retain the F29 guard even before population rebuild. Verify both
  [caller returns](../../src/Sf2.Remake.Application/Runtime/Exploration/MapEventDispatcher.cs)
  close windows and release input after the item caller's arrival wait where applicable.
- **One removal.** Follow the [pinned custody rules](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#party-wide-search-and-physical-removal).
  F835 records acquisition and cannot authorize recruitment. Count joined members,
  including reserves and dead members. Exclude the depot and unjoined actors. With no
  Arm found, Talk takes 4177–4178. Both successful paths must remove once before 4179,
  then share the [awakening and join](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#awakening-membership-and-immediate-following).
  [Find and Remove](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldItemEvents.cs)
  scan ascending member IDs, then slots from occupied count minus one down to zero,
  comparing the low seven bits. With two Arms on an earlier holder, selecting a later holder removes the
  earlier holder's highest matching slot and shifts later words left. The menu must never
  debit again. [Ribble](../../tests/Sf2.Remake.Engine.Tests/RibbleItemEventTests.cs) covers
  shared removal.
- **Inferred risk.** With only `[127, 117, 127, 127]`, the menu scans all four slots
  but Find checks only slot 0. Remove then returns unchanged. The original Use handler
  ignores failure, so matching the row alone could allow recruitment without payment.
  Require the same lookup before removal on Use. This proposal deliberately excludes
  that unchecked source case. Natural sparse packs remain **Unknown**.
- **Join and visit.** Reuse [join_service](../../../src/sf2tool/remake_exploration_joins.py),
  [ProgramRunner](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs)
  and [MapPartyMembership.Join](../../src/Sf2.Remake.Domain/Maps/MapPartyMembership.cs).
  Join sets F29 without healing. The counted lists precede the conditional F61 write.
  With room, expect F61. At 12 active, leave F61 unchanged, normally making 29 a reserve.
  [addNewFollower](../../../src/sf2tool/remake_exploration_programs.py) attaches the
  existing physical actor to the last current slot independently of deployment.
  Prevent repeat consumption or duplicate following. Check busy capture
  refusal through removal, join and follower installation. A settled
  [visit](../../src/Sf2.Remake.Application/Runtime/Persistence/FieldVisitSnapshot.cs)
  should retain the loaded body, aliases and follower, as in the
  [Creed cases](../../tests/Sf2.Remake.Engine.Tests/CreedRecruitmentTests.cs).
  Distinguish preserved CURRENT population from a fresh visit or pipe rebuild, where
  [held F29 omits the resident](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#revisit-interruption-and-alternate-state)
  and the ordinary follower table lacks 29. An interruption after removal or after join
  does not imply rollback or follower repair.

**Confirmed dependencies.** The reader supplied the Arm icon pair, sprites 176 and 58,
portrait 29 with eyes and mouth, audio commands 74, 75 and 78, and MUSIC_JOIN.
Sprite 176 maps to speech 74 with no portrait, while 58 maps to portrait 29 and speech 75.
Check the explicit [absent-Arm speaker](../../../docs/research/chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#talk-and-explicit-item-use-custody-and-result)
against [portrait selection](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationPortraitRunner.cs)
on both poses. Asset presence does not prove playback. World tokens include 4177–4183,
446 and 73/422. The bundled catalog admitted with zero diagnostics, but among those keys
only 446 has a zh-CN row. Ally 29 resolves in Chinese. Item 117 and class 30 fall back
to English. Bind the missing interaction lines and names and verify 446 with its actual
operands. The existing unmatched Use path displays `prepare.no-effect` instead of playing
the original 73/422 sequence.
