# Choosing campaign scripts with Mods

**Local implementation** for [#2855](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2855).
[Design #2856](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2856) ends with this decision and its
acceptance plan. **High** because changing one call can strand a save, replay a story effect or skip a later chapter.
The player decision is settled. A fresh campaign should follow the original story by default. An explicit choice
of the continuous voyage should give the same captain a different Yes route. Restart with an empty selection
to return to the original for new play. Existing campaigns keep their own requirements.

The [public harbor example](#try-the-public-harbor-example) is available through Content on Windows.
The [registered campaign](../application/campaign-ending-publication.md#resolved-content)
uses the [reviewed epilogue world and script](../evidence/epilogue-publication.md).
Private Debug and the [default Windows export](../windows-local-candidate.md#reviewed-campaign-build)
freeze the original route or one explicit `--mod continuous-voyage@4` before preparation.
[Save identity and slot protection](#which-campaign-can-open-a-save) apply to both.
Public distribution remains outside this scope.

## What the player selects

Resolve an explicit list of local data Mods **once at launch**, before campaign preparation. Show the resolved
base and ordered Mod IDs and versions at entry and when inspecting saves. Start with a launcher option and
an empty default. Never infer consent from files in a directory. A broken explicit choice stops campaign
entry with repair instructions. The player can remove the choice and restart. No change to a running session.

| Decision | Owner |
| --- | --- |
| What belongs in the baseline? | Research establishes original behavior. Accepted campaign content encodes it, including fidelity corrections and later chapters. Preserve general fixes such as correct music persistence across a scene load. A reported difference needs evidence before classification. |
| What changes with the Mod? | Its authored programs and required map own the continuous sea, timing, route, camera targets and landfall. A correction to the chart's preconstruction coast stays with the chart. Original/HD art, language, controls and host support are independent choices. |
| What works for either route? | Content admits definitions. Application and Domain execute the same rules, motion, dialogue, waits, choices, transfers and skip boundaries. Godot projects state and reports delivery. A missing general capability needs a separate change and behavior check. |

### Why compose at launch

| Alternative | Failure and maintenance tradeoff |
| --- | --- |
| Derive every selection offline | The existing producer can create a closed private package for review. It copies a campaign, rewrites its world and has no player combination identity. Each combination would need its own preparation, publication and rollback. Choosing between two such packages leaves authors without a reusable replacement boundary. |
| Compose selected rows during Content admission **(chosen)** | Resolve targets and dependencies with their authors still known. Reuse the production reader, linker and installed media. Pay a bounded per-read merge and thread one selection through all entry paths. Pin it in saves. No rewritten world per choice. |
| Redirect calls during play | Too late for item discovery, visual binding, link checks and saved action addresses. It would also put replacement knowledge into execution and recovery. Exclude it. |

Keep offline work for **making** a baseline and authoring a small private delta. Do not run Python, source
lowering or an author-supplied executable in the shipped game.

## How to recover the default without losing later content

**Confirmed:** At [accepted d1a32b4d](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/d1a32b4daa3c4c6d2ca44c962cd87d59013a7da6),
[selection.json](metadata/selection.json) names gameplay `campaign-ending-peter-staged-v1`, opening
`hd-staged-v1`, entry `witch-v1` and display catalog `campaign-zh-cn-ending-late-search-v1`.
[Resolution](../../../src/sf2tool/remake_media_selection.py) supplies the gameplay world, main scenes and
opening battle inputs separately from the opening sequence, Witch entry and catalogs.
[Windows delivery](../../../src/sf2tool/remake_windows_package.py) maps those inputs into a closed installation.
The standalone opening has its own world, party, start and catalog. Leave those and the entry profile alone.

[OriginalPrograms.compile](../../../src/sf2tool/remake_exploration_programs.py) lowers selected source labels into
programs with source metadata and explicit targets. [World preparation](../../../src/sf2tool/remake_exploration_content.py)
combines them with selected maps, events and visuals. The pinned upstream is SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6` with the registered USA ROM. The
[dock](../../../docs/research/chapters/grans-opening/earthquake-town-through-docks-departure.md) and
[Map73 init and hold](../../../docs/research/chapters/grans-opening/voyage-through-damaged-ship-control.md)
owners give the source symbols, ROM identity, branches and limits of the static evidence. The later
[voyage producer](../../../src/sf2tool/remake_voyage_content.py) edits a prepared world. Its positional
splices are private authoring details. They are unsuitable as a stable patch language.

### Trace both routes from Talk

**Confirmed:** The [bounded comparison](#reproduce-the-bounded-comparison) uses `kiwi-v1` for the
source route and the [tunnel predecessor](../application/campaign-ending-publication.md#tunnel-predecessor)
`campaign-ending-tunnel-v1` for the continuous route. The latter is the 105,617,314-byte
world containing `grans-to-parmecia` and `voyage-sea`. Numbers after program names are zero-based
lowered instruction offsets. Static evidence alone cannot establish which route ran.

- Both enter Map44 setup `ms-map44-flag507` through the evacuation branch. Interact with `entity-138`
  at (10,14) → `map44-1fb-entityevent7:0` → prompt at 7. No/Back take `byte-5454a` and return
  through `return-5454e`. Yes calls at 8 with `activateEntities=true`. Both the captain and Map73
  init programs declare `entitiesRunning=false`. Preserve that setting.
- **Source route.** Yes → `cs-54578:0` → dock staging, F74 clear, `csub-54714`, Map66 scene and quake →
  queue Map73 (26,13) Right at 121 → F640 clear → end. [ProgramRunner](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs)
  handles the pending warp at the script boundary. Map73 `onLoad` → `ms-map73-initfunction` with F700
  clear → call `cs-503a6:0` with entity activation → reset battle stats, reload, ship, plane scroll and
  F6-dependent conversation → `cs-50426:0` → landing, two Map14 scene loads and `cs-50624` →
  return to init, set F700 once, end. This is a map admission between two scripts.
- **Continuous route.** Yes → `grans-to-parmecia:0` (385 instructions) → boarding → `voyage-sea` at 95,
  follow ship 132 (sprite 211), quake and F640 clear → reset at 116 → F6 branch at 169 →
  landing order, segment boundary at 226, joined motion to (55,30), impact and first Map14 scene →
  call `cs-50426:165` at 382 for the shared populated hold and `cs-50624` → set F700 at 383 → end.
  No Map73 admission during this passage. The second edit below removes the alternate first-visit trigger.
- **Both after arrival.** F700 set → `byte-50354` on later Map73 init. F508 set and F705 clear
  dispatch `cs-50806` then set F705. Preserve the other early returns and the player-triggered
  [Map14 plank](../application/map14-plank-deck.md). The shared tail uses the inherited text cursor
  and population/action origins. Copying its visible dialogue alone would break that contract.

### Make one reversible content change

**Inferred:** The minimum delta to reproduce the accepted replacement **including its alternate-entry
policy** is four rows. Redirecting only the captain would leave the old sea script callable on F700-clear
Map73 entry. The following operations are one transaction. The reverse column describes preparation
of a new immutable default from the latest accepted descendant, never edits to an installed package.

| Stable target | Prepare default offline | Enable the continuous Mod |
| --- | --- | --- |
| program `map44-1fb-entityevent7` | Restore the Yes call to `cs-54578:0`. Keep prompt, refusal, activation and return. | Replace its body with the equivalent caller targeting `grans-to-parmecia:0`. |
| program `ms-map73-initfunction` | Keep the F700 branch. Restore call to `cs-503a6:0`, set F700 and end on fallthrough. | Replace its body with the same F700 branch and an end on fallthrough. |
| program `grans-to-parmecia` | Remove only after verifying all incoming references. | Add the complete program including its internal F6 jump to 218 and external hold call. |
| map `voyage-sea` | Remove only the chart. Keep both world maps. | Add the 64×64 chart, west areas, palette and population, with no events, setup, battle or init. |

Use the retained source-shaped callers as comparison inputs. Verify their source labels
`Map44_1FB_EntityEvent7` and `ms_map73_InitFunction` and the called bodies against the pinned lowering
and research contracts. Preserve provenance for the base and record replacement ownership separately.
Compare the latest accepted rows before reversing the edits. Require exactly the expected changed edges,
unchanged shared tails, compatible donor geometry and no other references to the removed IDs. On drift,
stop and reconcile the affected labels with the source compiler and the newer chapter owner.
Review the complete dependency difference, including later Map66 events and battles, palace finale,
encounters, catalog and media. Reapply the delta and compare the four effective rows and untouched
references with the starting campaign. Keep ordinary playback as a separate gate.

**Confirmed in managed play.** The [dock journeys](../evidence/voyage-mod-journey.md) reached the
populated hold and restored current saves with each selection. Both F6 branches retained their
speakers. [Native Debug with Kiwi](../evidence/voyage-mod-journey.md#native-debug-from-a-dock-save)
also reached the hold with both choices. The empty list scrolled the Map73 background.
The Mod followed ship 132 across one chart and submitted three dissolves. Clearing the list
restored the original Yes call. This covers ordinary semantic input in Original at 1080p.

[Mapped Shift and Esc in HD](../evidence/voyage-mod-journey.md#mapped-input-in-hd) also reached
hold control at 3586×2115 with Kiwi. Shift accelerated automatic work and stopped at the choice.
Esc at boarding stopped at Map73 admission for the empty list and at the landing order on the
continuous chart. A fresh Esc completed each passage. The chart drew the
unbuilt coast and delivered the bow to (55,30) before the populated shore. Physical keyboard
delivery and artistic acceptance remain open.

[Independent managed starts](../evidence/voyage-mod-journey.md#magic-tunnel-and-staged-finale)
confirmed that both selections retain Claude's recruitment and a playable Magic Tunnel
save after restart. Both also preserve Peter's fifth entrance and reach the `witchend:0`
handoff. These starts leave the intervening campaign untested.

Selecting all of `kiwi-v1` would discard later work. Map66 already differs in events and battles.

### References that travel with the script

The existing [visual binder](../../src/Sf2.Remake.Content/Scenarios/PrivateVoyageSceneContent.cs) recognizes
the private chart ID during Content admission. Reserve that ID for this supported recipe. Reuse the binder
and its admitted donor rasters. The producer uses Map66 and Map73, shared water block 3, east block
offset, the ten-bit limit and the preconstruction copy from `cs-50806:8` on a temporary donor layout.
Keep the atlas, scale, animation phase and HD neighborhood checks. Optional missing animation selects
base terrain. There is no extra presentation map file to install. Preserve the ship, portraits,
lightning, Town music and ordinary audio/gesture resources. The chart uses existing scene and
landmark transitions. No adapter route dispatch or extra story clock.

Keep the same world text IDs and speakers. [Localization traversal](../../../src/sf2tool/remake_localization.py)
follows calls, branches and text cursors. Give it the additional first-visit root on the source route
because it does not dispatch queued warps. Its map selection also mentions `voyage-sea`. Check both
effective worlds when preparing coverage. [DisplayCatalogReader](../../src/Sf2.Remake.Content/Localization/DisplayCatalogReader.cs)
checks package, locale, source pin and tokens against the admitted definition. Catalog row presence
alone cannot establish token validity, order or speaker. Preserve the canonical English fallback and
surface rejected translations. Keep entry text in its own namespace.

## What an author can ship

Use one closed UTF-8 JSON document per Mod. Start with a published, finite set of replaceable program
IDs on an exact base. Replacement supplies the **whole instruction body**. Preserve the program ID and
execution settings. Only the base can declare source metadata. Keep the original target's provenance
for comparison and omit its source label on the replacement so source-only conversions cannot run on it.
Keep the private reader profile. Do not expose source-checked entries such as the
[castle init](../../src/Sf2.Remake.Content/Scenarios/PrivateCastleSceneContent.cs) as replaceable targets.
An addition supplies a whole new row. No byte offsets, JSON paths, wildcard edits or arbitrary redirects.

### Try the public harbor example

This example changes the ferryman's ledger in the project's
[harbor-arrival](../../content/authored/harbor-arrival.json) format-8 world. The Yes path still calls
`ledger` from `acceptance`, sets F12, returns, sets F13 and transfers to `yard-map`. The replacement
inserts a short wait before F12. No extracted content is needed.

```json
{
  "format": 1,
  "id": "harbor-pause",
  "version": 1,
  "base": "harbor-arrival-v1",
  "requires": [],
  "capabilities": ["field-program-v1"],
  "replacePrograms": [
    { "id": "ledger", "instructions": [
      { "op": "wait-ticks", "ticks": 8 },
      { "op": "set-flag", "flag": 12, "value": true },
      { "op": "return" }
    ] }
  ],
  "addPrograms": [],
  "addMaps": []
}
```

Save the JSON above as **`harbor-pause-1.json`** (UTF-8 without a BOM) in a dedicated directory on
a local Windows fixed drive. Keep that directory separate from the base, outputs and saves. Pass
its absolute path as `modRoot` and the path of the tracked `harbor-arrival.json` as `harborPath`.
Use the [Content reader](../../src/Sf2.Remake.Content/Scenarios/AuthoredScenarioPackageReader.cs)
from C# with the Application runtime.

```csharp
var reader = AuthoredScenarioPackageReader.HarborArrival(
    harborPath, modRoot, new FieldModRelease("harbor-pause", 1));
var start = GameSession.Start(reader);

// For a new session with the original timing, leave the file in place and clear the selection.
var original = GameSession.Start(AuthoredScenarioPackageReader.HarborArrival(harborPath, modRoot));
```

The [session test](../../tests/Sf2.Remake.Engine.Tests/FieldProgramModTests.cs) shows the commands.
Decline to regain control on the quay with no flags set. Talk again and accept. After the ferryman
moves, advance eight simulation ticks in `ledger` to set F12. The caller waits two more ticks,
sets F13 and transfers to `yard-map`. Try changing `ticks` to 3 before starting another session.
The original has only the caller's two ticks. Each read admits its selected files once. A running
session keeps its admitted program. For diagnostics call `reader.Read()` and inspect
`ScenarioReadRejected.Failure` for the code, field and repair action.

**Current limits.** Only this explicit API admits harbor Mods. The private launch option
cannot select them. The [selection](../../src/Sf2.Remake.Content/Scenarios/FieldModSelection.cs) pins the SHA-256
of the exact reviewed LF file for `harbor-arrival-v1`. Even reformatting changes that identity.
The [Windows file checks](../../src/Sf2.Remake.Content/Scenarios/FieldModFiles.cs) verify the opened
handle and exact filename. Other platforms reject nonempty selections. Follow the limits and
dependency rules below. Each document requires exactly `field-program-v1`. A dependency may have
an empty `replacePrograms`. Across the selection only one document may replace `ledger`, using
`wait-ticks`, `set-flag` and `return`. Use the existing unsigned 16-bit tick and flag ranges,
a Boolean flag value and a final return. Keep `addPrograms` and `addMaps` empty. Only run reviewed
scripts since a replacement can write other story flags.

### Prepare the private pair offline

Run from the checkout root with [registered inputs](../../../docs/operations/local-private-inputs.md#fresh-worktree-setup).
Choose a fresh ignored directory under this checkout's `local/`. Keep both files private.
Never distribute the resulting extracted layouts, program fragments, images, audio, catalog or saves.
Only project-owned or explicitly licensed examples and the format description belong in public materials.

```powershell
& ./src/sf2tool/worktree.ps1
& uv run --locked python -m sf2tool.remake_voyage_content --split-mod local/voyage-review
```

The [producer](../../../src/sf2tool/remake_voyage_content.py) resolves the
[reviewed predecessor](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/a836c6d3ae17c2c47044b336a636d962abe5a68d/remake/docs/content/metadata/selection.json) even after the default switch. It requires gameplay `campaign-ending-tunnel-v1` and
compares the restored callers, their program closure and the four route maps with `kiwi-v1`.
Map66 keeps the predecessor’s events and battles. The existing `SOURCE OUTPUT` mode still authors
a full package. Split mode accepts only the output directory and writes two files after validation.
Existing destinations fail. After interrupted writes, discard the partial pair and use a fresh directory.

| Relative file | Offline contract |
| --- | --- |
| `base/world.json` | Original Yes call and first Map73 arrival, with both source labels and execution settings intact. Bind this exact derived world as `campaign-ending-tunnel-original-v1` outside the world schema. Keep the existing package, revision, provenance, tunnel and ending. |
| `mods/continuous-voyage-1.json` | Format 1, `continuous-voyage` version 1, exact base above, no requirements, `field-program-v1` and `paired-terrain-v1`. Only the [four operations](#make-one-reversible-content-change) are present. |

Move the pair together for comparison. Resolve unchanged world-relative references against the
predecessor’s **gameplay** directory using [world_dependencies](../../../src/sf2tool/remake_command_menu.py)
with the predecessor world path. Use [package_arguments](../../../src/sf2tool/remake_media_selection.py)
for the other roles. The pair alone cannot run. No media, catalog, launcher or save is staged.

For independent readback, index the two arrays by unique ID. Require exactly the two existing
replacement targets and two fresh additions. Substitute only `instructions`. Restore the additions
at the positions observed in the predecessor **for comparison only**. No array positions travel in
the Mod. Compare the complete compact UTF-8 document with that predecessor, including all untouched
rows, order and metadata. This comparison retains base labels. During controlled admission the effective
replacement must suppress its program source label as described above. Neither replacement nor addition
declares program provenance or a file binding. The reviewed program includes required
[`refresh-sprite` action operands](../../src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs)
named `source` and layout copy coordinates named `source`. Preserve them exactly as checked by the
recipe and original closure. They confer no file access or authority to supply a new source label.

**Confirmed offline.** The reconstructed document matched all 105,617,314 bytes of the predecessor’s
`campaign-ending-tunnel-v1/world.json`, including 44 encounters and the ending presentation.
Both routes reached the same 53 possible text IDs with selected catalog entries. The 250 world-relative dependencies resolved against the same gameplay role.
This checks registered inputs and a fixed recipe. Content admission checks the resulting pair separately.

### Read the private pair internally

For the current epilogue build use [the same registered world for both paths](../evidence/epilogue-publication.md#independent-readback)
and version 3. Keep the offline split above fixed on the unmarked predecessor. The village
producer starts from that split's marked tunnel release. Only the version and base header of
the script change for the reviewed village package and again for the epilogue.

To repeat the #2979 comparison with the [tunnel build](../application/campaign-ending-publication.md#marked-tunnel-build), construct one
[FrozenCampaignSelection](../../src/Sf2.Remake.Content/Scenarios/FrozenCampaignSelection.cs)
before creating the host. Supply the absolute predecessor world path as the anchor, absolute derived
world path, reviewed base SHA-256, dedicated absolute Mod directory, reviewed Mod SHA-256
and either no releases or one `FieldModRelease("continuous-voyage", 1)`.
Keep both expected digests outside the pair. The trusted caller supplies them from independent
offline review, never by hashing the files it is about to admit. Review binds the exact base
to its source callers, donors and hold entry and the exact Mod to every nested operand.
Even reformatting requires fresh review. Other recipes remain closed.

The selected world path anchors encounters and visual dependencies. Only the derived world is
decoded for an explicit selection. [EffectiveFieldRows](../../src/Sf2.Remake.Content/Scenarios/EffectiveFieldRows.cs)
indexes borrowed definitions by ID and keeps original settings separate from replacement bodies.
The item scan and typed reader use that same set. The existing binder and linker check the result.
A rejected read returns no scenario. Bind the selected display catalog separately against each
accepted definition through `DisplayCatalogReader.Read`.

**Confirmed at admission.** The empty list restores the two source calls. Enabling the Mod restores
the predecessor’s callers, voyage program and chart with both donors. Clearing the list restores the
source route. Both definitions admit the tunnel, ending and selected catalog without translation
diagnostics. Only the predecessor uses the unmarked campaign launch.

### Resolve a selection or explain why it failed

1. Bind one reviewed base ID to the installed gameplay publication and its supported content contract
   in the existing launch/delivery configuration. Advance it for incompatible content or changed
   exports. Keep the existing `package`, gameplay revision and private source checks, and independent role choices.
   An ID names one immutable base. An unregistered or mixed installation cannot assert compatibility.
2. Use the [reader ID grammar](../../src/Sf2.Remake.Content/Scenarios/ScenarioJson.cs)
   `^[a-z][a-z0-9-]{0,63}$` and positive integer releases. Resolve explicit ID/version pairs to
   `<id>-<version>.json` in one dedicated local input directory. Require matching headers. Reject
   duplicate selections, duplicate providers and two versions of one ID. Do not search alternate
   folders or pick the newest. Other, unselected files have no effect.
3. Require exact base, format and supported capability versions. Each `requires` entry is an exact
   `{id, version}` pair that must also be selected. Reject missing versions and cycles. Topologically
   order dependencies first, breaking ties by ordinal ID. A reference to another Mod's export requires
   a declared dependency. No implicit downloads. For the private pair, allow the exported
   `cs-50426:165` entry only on a base that verifies the hold fade and following Map14 load and cast.
   A changed offset needs a new base contract and an updated Mod even if it still falls inside the program.
4. Reserve each (kind, ID) once across the transaction. Replace only an exported base target, add
   only a fresh ID. Reject duplicates even within one file, collisions with generated programs,
   and every second writer, including a dependent. Order gives no overwrite rights. Use Mod-prefixed
   additions except for declared private recipe IDs. Only the chart addition and its paired donor
   binding are supported for maps initially. No edits to unrelated setups, encounters, starts or rules.
5. Resolve references against the final set. Permit existing text, scene, actor, palette, sound and
   raster IDs only. No new text rows, translation overrides, media paths or standalone art uploads in
   this version. Check the allowed instruction subset and nested actions, target bounds, usable map
   and setup references, entities, block ranges, donor compatibility and text cursor closure.
   Keep dynamic failures observable. A valid target alone cannot prove a reachable branch or a
   terminating program. Restrict the first releases to reviewed scripts and existing execution limits.

Use an absolute configured root separate from canonical roles, saves and output. Accept only regular
local files directly below it. Verify the real parent and opened file, reject links, junctions,
reparse points, device and stream names, traversal and ambiguous aliases. Never accept a path from
a Mod or save. Read once into bounded memory, reject duplicate JSON keys, unknown fields, excessive
depth and size before admission. Start with at most eight files, 256 KiB each, 1 MiB total and depth
32. Apply the existing world and instruction limits to the effective input too. No archives, network,
source imports, native code, `native-call` placeholders, custom VM or file writes. Current
`native-call` decoding denotes unsupported content. Exclude it from Mod instructions. Data scripts
can still damage game progress. This is a trust boundary for local reviewed content, no sandbox for
arbitrary code.

Reject the **entire** selection on error. Keep the installed base, saves and previous working launch
choice intact. Report phase, error code, Mod/version, target and field, expected and actual versions
or both writers, and a repair action. For example, `target-conflict` on program
`ms-map73-initfunction` names both packages and asks the player to disable one and restart.
A changed hold address should identify the call and incompatible base. Avoid absolute paths and
private payloads. Never fall back silently to an empty or partial list.

## One effective world from preparation through play

**Ordinary campaign entry.** [GameRoot](../../game/src/GameRoot.cs) starts with a null
`CampaignSelection`. Before preferences and preparation, [CampaignLaunch](../../game/src/Entry/CampaignLaunch.cs)
freezes a selection for the registered campaign, even when the player omits `--mod`.
Private Debug reads the registered pins. Windows uses the pins embedded at export.
The installed world anchors its own dependencies. Only an explicit request reads the separate
script. Both choices carry a save identity. The complete predecessor stays unmarked.
The Windows `mods/` directory stays outside preparation's recursive file checks. An invalid
selection stops before campaign preparation. See the [registered launches](../evidence/voyage-mod-journey.md#registered-launches)
and [relocated Talk and Yes observations](../evidence/voyage-mod-journey.md#relocated-windows-candidate).

**Controlled construction.** A managed observer can instead initialize `GameRoot.CampaignSelection`
with the [reviewed pair](#read-the-private-pair-internally) before adding the host to the tree.
This supplies the frozen selection directly. Omit `--mod` on that host. A rejected request retains
its failure for the launch. Repair the inputs and construct a fresh selection and host to retry.

1. Content freezes the bounded request and admits the selected Mod file once. It retains the parsed
   document and composition together. [Entry preparation](../../game/src/Entry/EntryPreparationHost.cs)
   and slot inspection, recovery and Continue share the [restore reader](../../src/Sf2.Remake.Content/Persistence/OpeningRestoreReader.cs).
   The [cache](../../game/src/Entry/EntryContentPreparation.cs) requires the same selection instance
   and unchanged gameplay file stamps. Stream the derived world through the reviewed digest
   check before publishing or reusing a result. Discard a stale result and allow retry after a
   transient base failure. [New Game](../../game/src/Entry/NewGameSetupHost.cs) serializes its independent
   [seeded admission](../../src/Sf2.Remake.Content/Scenarios/OpeningNewGameReader.cs) with preparation.
   It and controlled `CampaignStart` take the same frozen selection. Each admission verifies the
   actual base bytes before decoding. Changing or removing a Mod cannot change a running host.
2. In [PrivateExplorationReader.Read](../../src/Sf2.Remake.Content/Scenarios/PrivateExplorationReader.cs),
   validate base identity and resolve program and map row sequences **before**
   [PrivateBattleContentReader.FieldItems](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleContentReader.cs).
   That format-2 scan selects item definitions from programs, shops and searches before party and
   encounter admission. Pass the same effective sequences to the scan and world reader. Borrow
   unchanged JSON rows for the duration of admission. Reject duplicate base IDs before overlay.
   Never build a second decoded campaign or mutate shared definitions.
3. Share that small row selection step with [authored format 8](../../src/Sf2.Remake.Content/Scenarios/AuthoredScenarioPackageReader.cs).
   [ExplorationContentReader](../../src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs)
   still reads [typed instructions](../../src/Sf2.Remake.Application/Content/Scenarios/StoryProgram.cs),
   maps and texts, binds services, castle, raft and visuals as applicable, then calls
   [ExplorationProgramLinker](../../src/Sf2.Remake.Content/Scenarios/ExplorationProgramLinker.cs)
   before private guidance and start admission. Protect generated bindings from replacement. Preserve
   profile, source and asset checks. Validate the additional Mod constraints here where typed
   references exist. Reuse Content failures with the referring Mod's ID.
4. Publish the admitted scenario and composition identity together only after checks succeed.
   [GameRoot](../../game/src/GameRoot.cs) and [GameText](../../game/src/Localization/GameText.cs) bind
   the same scenario's visuals, names and catalog. `GameSession` executes ordinary interaction and
   `ProgramLocation` continuations. No runtime lookup of Mod files and no second interpretation of
   script timing. Keep identity on the final scenario across initialization and restore.

## Which campaign can open a save?

**Confirmed:** Both sampled worlds say `private-battle01-to-battle02`, gameplay revision 4, despite
different Yes calls. [OpeningSave.FieldCompatibility](../../src/Sf2.Remake.Application/Runtime/Persistence/OpeningSave.cs)
also records profile, rule and recipe versions and source identity. The
[earlier endpoint comparison](../application/continuous-voyage-design.md#acceptance-observations)
even found identical compatibility and visit sections for two settled arrivals. Those fields cannot
identify a Mod set. [Settled capture](../../src/Sf2.Remake.Application/Runtime/Persistence/SettledFieldSnapshot.cs)
excludes active story work. A [field visit](../../src/Sf2.Remake.Application/Runtime/Persistence/FieldVisitSnapshot.cs)
still references population, actions, cursors and graphic instructions. A valid offset can name different work.

**Campaign reads.** Pass the same independently reviewed selection to the
New Game and [restore](../../src/Sf2.Remake.Content/Persistence/OpeningRestoreReader.cs) readers.
Admission binds [the identity](../../src/Sf2.Remake.Application/Runtime/Persistence/SaveComposition.cs)
to world provenance, which survives party initialization and field bindings. Readers constructed without a selection
still use the installed world. No save selects files.

[OpeningSaveJson](../../src/Sf2.Remake.Content/Persistence/OpeningSaveJson.cs) checks the shared
[compatibility record](../../src/Sf2.Remake.Application/Runtime/Persistence/OpeningSaveData.cs) inside
the checksummed payload for New Game v1, settled field v6 and battle v2/4/5/7.

| Profile | Required shape |
| --- | --- |
| `sf2-opening` | Existing fields only. Omit `composition` entirely. |
| `sf2-opening-composed-v1` | Add `composition` with the reviewed `base` ID and ordered `mods` array. An explicit empty selection writes `[]`. Each entry has a unique `id`, positive integer `version` and uppercase hex `sha256` of the exact admitted file bytes. |

The same ID and eight-file limits apply. Missing, null, mixed, duplicate or extra fields fail decoding.
Older readers reject the added member. Reformatting a Mod changes its digest even under the same ID
and version. The digest addresses accidental file substitution. It authenticates neither files nor saves.
Language, rendering and installation paths stay outside the identity.

[Restore](../../src/Sf2.Remake.Content/Persistence/SaveRecord.cs) compares the ordered values before
rebuilding party, visit or battle references. A valid record for another composition, including an
unmarked legacy record against an explicit empty list, returns `save-composition-mismatch`. Keep this
code separate from corruption and ordinary incompatible-overwrite handling.
[Session tests](../../tests/Sf2.Remake.Engine.Tests/CompositionSaveTests.cs) cover all three record
families through the next input using controlled states. This establishes no natural voyage reach.

**Campaign slots.** [Slot inspection](../../game/src/Entry/OpeningPersistenceHost.cs)
validates both files through the configured campaign. A mismatched primary blocks Continue, overwrite
and recovery even with a matching backup. A mismatched backup blocks writes and recovery while a
matching primary remains playable. [LocalSaveStore](../../game/src/Persistence/LocalSaveStore.cs)
rechecks both files under the writer lock. Only a missing or corrupt primary permits explicit
promotion of a compatible backup.

**Player feedback.** The entry menu and slot list show the frozen base and ordered releases, or
“No Mods” for an explicit empty selection. A legacy launch adds no heading.
On a composition mismatch, the slot identifies the primary or backup. The error compares the
current campaign with the decoded requirement, flags changed bytes under the same release and
explains how to restart. An unmarked save points back to its compatible game and content.
Explicit loads use the same explanation. Only the [read-only identity](../../src/Sf2.Remake.Content/Scenarios/FrozenCampaignSelection.cs)
survives rejection for display. A rejected record stays unavailable.
See the [disk and native checks](../verification/battle-save.md#campaign-composition).

| Player action | Result |
| --- | --- |
| New Game or save before Talk | Bind the selected composition from the initial record onward. Restore only with that exact composition. The unspent captain choice follows it. |
| Save during a prompt, transfer, sailing, skip or pending handoff | Keep the busy boundary. No in-flight format or cursor conversion. Reject unsupported records before dispatch. |
| Restore after arrival, later in the campaign or in a battle | Require the same identity and every existing state check. Rebuild the settled visit or battle directly. Never replay a voyage to repair a save. |
| Enable, disable, lose, edit, reorder or upgrade Mods | Compare resolved identities. Harmless request reordering resolves identically. Any mismatch blocks Continue even outside the changed scene. Show required and installed IDs/versions and flag changed bytes. Restore the exact files and relaunch, or start in a fresh slot. |
| Open an unmarked historical record | Preserve it and direct the player to the retained compatible pre-cutover build and content. Never assume it belongs to the new empty list or to the Mod. A separate proven migration can relax this later. |

**Unknown:** Compatibility of arbitrary earlier records beyond the [controlled rollback](../evidence/voyage-mod-journey.md#registered-launches). Preserve the
last working pair and verify recovery on disposable copies before offering a cutover.

## What must pass before changing the default?

These are the acceptance conditions for the local selection. See the [launch and rollback checks](../evidence/voyage-mod-journey.md#registered-launches) for the switch and its limits.

1. **Prove the author boundary.** In Content's scenario readers, support the bounded program
   replacement above on `harbor-arrival`. Use a small actual-engine behavior test under
   `remake/tests/Sf2.Remake.Engine.Tests`. Interact with the ferryman, decline, accept and observe the
   extra wait before F12, then the same F13 and transfer. Disable and repeat. Change the wait to
   exclude fixture-specific timing. Exercise malformed, unknown, duplicate, conflicting, missing,
   cyclic and out-of-root inputs directly. No tests of a validator or probe.
2. **Prepare the private pair.** The voyage producer and private package owner isolate the four rows
   from current accepted gameplay, retain later changes and produce a fresh ignored default candidate
   and separate private delta. Content routes both through the same effective rows, item scan, donor
   binding and linker. Compare the round trip, all incoming references, F700 routes, missing donors,
   broken targets and rejected catalog entries. Do not publish. Block player access until persistence
   is safe.
3. **Bind launch and saves.** Entry, Application persistence, Content wire and slot owners thread the
   frozen selection through both readers. Test normal saves and rejection across the table above,
   including edited same-version bytes, stale preparation, mixed primary/backup, missing Mods and
   a cold restart. Confirm failing loads leave the previous slot bytes intact. Use disposable storage.
4. **Demonstrate both ordinary routes.** Run the affected engine behavior and adapter gates per the
   [verification owner](../development-and-verification.md), then the
   [field observation](../verification/field-programs.md) from legal evacuation state or a controlled
   predeparture start. Approach (11,14), face left and Talk. Observe disabled → enabled → disabled on
   separate launches. Check No, Back, Yes, F6 present/absent and the first differing program, warp
   and init. Exercise normal reading, Shift and fresh Esc separately. Check choice stops, released
   input, ordered dialogue and speakers, quake, music, entity motion, camera, transfer delivery and
   errors in Original and HD at ordinary and near-4K sizes. Verify the continuous middle, endpoint
   dissolves, visible grounding and unbuilt coast only where designed. Read state and projection,
   without screenshots.
5. **Verify consequences and release separately.** Compare membership, temporary followers, intended
   HP/MP/status reset, gear, inventory, gold, F74/F640 clear and F700 set once. Resume populated
   Map14 (40,8) Left, move Down to (40,9), initiate the plank and check later Map73 town progression.
   Preserve save seeds without requiring equal natural final seeds. Check a later chapter and the
   staged finale remain reachable. Publish author instructions with the public example. Only after
   independent review update the registered base, [selection and media projection](asset-inventory.md),
   launcher and delivery together. Install alongside the previous working build, with a separately
   selectable local delta. Verify a clean installation defaults to original and an explicit choice
   selects the Mod. Roll back the matched build, role selection and inventory together. Retain both
   save sets and compatible content. Never patch an active installation in place.

[Issue #2406](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406) remains open for the
continuous route's quake timing, camera target, early mainland visibility, speed and framing.
Technical equivalence to the current replacement confers no new artistic acceptance. Preserve the
[previous failed pilots and resource observations](../application/continuous-voyage-design.md#resource-results-and-completed-failures).
No hot switching, automatic migration, plugin store, updater, editor or arbitrary scripting platform.

## Cost and reproducible evidence

**Confirmed offline.** The producer reads one full world at a time, retaining the relevant older
rows for comparison. The baseline measured 105,533,749 bytes and the delta 84,724 bytes under the
256 KiB limit. The [selected publication](../application/campaign-ending-publication.md#resolved-content)
owns the immutable inputs and their role assignments. Keep offline runs serial. Rebudget any
full-package staging separately, including temporary output, installation and rollback.

**Admission budget.** For B base bytes, D selected bytes and R references,
one indexed composition and link pass should cost O(B + D + R) time with O(D + number of row IDs)
extra storage over existing parsing, plus ordering at most eight Mods. This excludes path-sensitive
dialogue traversal. Bound that work to changed roots and report unresolved paths. Pilot one serial
read per choice, no network or model cost. Budget at most 16 MiB additional managed peak and 10%
additional admission time against a matched unchanged read. Measure with existing entry observations
and working-set counters. Absolute startup time and memory remain **Unknown**. Stop for review on
a second world decode, exceeded limits or unexplained peak. The private reader caps the world at
128 MiB. Keep the authored reader's 4 MiB limit.

### Reproduce the bounded comparison

Run from this checkout’s root with registered inputs and the accepted Git object
`a836c6d3ae17c2c47044b336a636d962abe5a68d`. `voyage_predecessor()` resolves that revision’s
four roles. The current original-route base omits `grans-to-parmecia` and `voyage-sea`.
Read only the first 8 MiB of each historical world and the predecessor’s Chinese catalog.
Stop on compact layout drift. This sample cannot establish admission.

```powershell
& ./src/sf2tool/worktree.ps1
@'
import codecs, json
from sf2tool.remake_localization import _program_texts
from sf2tool.remake_media_selection import package_arguments, shared_root, voyage_predecessor
paths = package_arguments(voyage_predecessor(), shared_root())
zh = {r["id"] for r in json.loads(paths["catalog"].read_bytes())["texts"]}
captain, init = "map44-1fb-entityevent7", "ms-map73-initfunction"
added = ["grans-to-parmecia", "voyage-sea"]
common = [captain, init, "map-44", "map-73", "map-66", "map-14",
          "cs-54578", "cs-503a6", "cs-50426", "cs-50624", "cs-50806"]
def sample(folder, modern):
    file = folder / "world.json"
    with file.open("rb") as stream:
        prefix = stream.read(8 * 1024**2)
    def row(key):
        i = prefix.index(b'{"id":' + json.dumps(key).encode() + b',')
        fragment = codecs.getincrementaldecoder("utf8")().decode(prefix[i:i+131072])
        return json.JSONDecoder().raw_decode(fragment)[0]
    rows = {key: row(key) for key in common + (added if modern else [])}
    class Programs(dict):
        def __missing__(self, key):
            self[key] = row(key)["instructions"]
            return self[key]
    programs = Programs()
    roots = [captain] if modern else [captain, "cs-503a6"]
    texts, unresolved = _program_texts(programs, [{"program": k, "instruction": 0} for k in roots],
                                       {k: row(k) for k in [*range(1008,1021), *range(2213,2255)]})
    print(file.stat().st_size, len(texts), sorted(texts-zh), sorted(unresolved))
    return rows, texts
kiwi, a = sample(shared_root() / "media/gameplay/kiwi-v1", False)
prior, b = sample(paths["campaign"], True)
print([k for k in common if kiwi[k] != prior[k]], a == b)
print(sorted(k for k in kiwi["map-66"].keys() | prior["map-66"].keys()
             if kiwi["map-66"].get(k) != prior["map-66"].get(k)))
for k in (captain, init):
    for rows in (kiwi, prior):
        ops = rows[k]["instructions"]
        print(k, ops[8] if k == captain else ops)
print([len(json.dumps(prior[k], separators=(",", ":")).encode()) for k in added])
'@ | & uv run --locked python -X utf8 -
```

**Confirmed:** Both traversals returned the same 53 possible text IDs with no missing selected
Chinese row or unresolved native frontier. The differing common rows were the two callers and
Map66 (`events` and `battles`). The sampled shared scene programs and Maps 44, 73 and 14 compared
equal. The extra source-route root represents only the F700-clear call. This comparison counts
distinct reachable IDs across alternatives. It does not count displayed lines or verify runtime
warp admission, map art, timing or every later chapter.
