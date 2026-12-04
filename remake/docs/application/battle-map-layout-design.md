# Battle working layout for Odd Eye’s region scenes

**Implementation decision.** A map-backed encounter owns one `WorkingMapLayout`
on `EngineBattleState`. Each region copy changes the board the player sees at
the next wait. Ordinary combat and Continue retain those words. A later map load
applies the templates selected by the flags held at load time. This High-rigor
decision crosses session, rendering and persistence. One implementation slice
under #1369 supplies the mechanism for #2617. [Issue #2693](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2693) · [Architecture](../architecture.md#state-and-command-flow)

## Evidence and choice of owner

**Confirmed:** In the original, the round dispatcher sets the played flag before
entering the first eligible row. Both scripts set camera speed 48, request a
destination and copy from working cell (11,11). Scene 1 issues 25 copies and
24 waits, scene 2 issues 21 copies and 20 waits. Each ends by setting its own
flag. A fresh Map54 load applies the larger F387 and F388 rectangles in table
order. The 64×64 layout holds 16-bit words. Movement and land effect read a
separate 48×48 combat terrain array. **Unknown:** Equality between the template
and animated results, natural region reach and original audiovisual timing.
[Original dispatcher, sequences and load rules](../../../docs/research/chapters/final-confrontations-ending/battle40-regions-terrain-and-first-control.md#dispatcher-flags-and-interruption)

**Confirmed:** The connected opening restores all 319 temporary words before LoadBattle.
The world and standalone now mount both compiled region programs. A three-step approach
on the standalone board reaches the first camera and copy waits. A controlled placement
with F387 held reaches the second body from the connected program table. Both return
ordinary input. [Play and reproduction](battle40-odd-eye.md#region-scenes-and-live-drawing)

`ActiveBattle` is reconstructed by selection, movement, action, retreat and round
continuations. Adding an operand there would require forwarding it at each site.
`StoryState.Copy` survives those replacements but also survives field exit.
`EngineBattleState.With` already carries battle operands through those transitions
and through a temporarily suspended battle. The read-only nullable layout lives there.
`With` retains its reference by default. The existing immutable word-copy
operation supplies the only script mutation required. [Session union](../../src/Sf2.Remake.Application/Runtime/SessionContract.cs) ·
[Story copy](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationState.cs) · [Battle state](../../src/Sf2.Remake.Domain/Battles/State/EngineBattleState.cs) · [WorkingMapLayout](../../src/Sf2.Remake.Domain/Maps/WorkingMapLayout.cs)

## Lifetime and execution

| Boundary | Required behavior |
| --- | --- |
| Fresh connected battle | At the validated `battle-initialized` commit in `BattleEntry.Continue`, after formation and flag clears, resolve `SourceMapRegion.Map` in the admitted world. Build from that map and the load flags. The before-program may have used its own temporary layout. Both ordinary and skipped openings enter here before Load/Start and round dispatch. |
| Standalone or authored start | Pass the selected map from `GameSession.Start(definition, BattleStartInput)` into `BattleAdvancer.Start`. Install after `BattleTurnFlow.Start` and before its first `Advance`, using the supplied story flags. Resolve a world map if mounted, otherwise the matching `Battlefield.Map`. A colored authored board or a headless encounter without map data can run with absent layout. A reached copy then fails at its PC. Reject a mismatched supplied map or invalid crop. Private native attachment still requires map resources. |
| Load words | Run `FieldLayout.Load(map.SelectSetup(flags), flags)` once for ordered flag copies and chest overlays. Validate the declared crop against 64×64 and the admitted area. Copy it to working (0,0), retaining the full buffer and off-crop sources, as in `MapTransfer.LoadScene`. At zero origin the loaded reference suffices. Move the viewport's load-time roof activation here. Use its existing separate-foreground condition, placed combatant zero, packed foreground offset and `MapBlockCopyActionReducer.ActivateOnLoad`. Apply that mutation once, after crop installation. |
| Region execution | Keep `BattleRoundContinuation.Begin`'s region test, first-row selection and flag prewrite. Admit `CopyMapLayout` in `ProgramRunner`'s round-program whitelist. The battle arm uses `live.ApplyBlockCopy(copy.Copy)` on raw working coordinates, then replaces only `Battle` in the current active record. Commit next PC and instruction observation together with the layout. The field arm continues to update exploration. Preserve the committed prefix and failing PC on refusal. |
| Wait and return to control | Store round-program camera speed on `BattleRoundState` so standalone can execute the first instruction. Use the existing battle camera target, settled `CameraWait` and token-bound `TickWait`. Deliver the speed to the story pan (48 sixteenths of a source pixel per tick). End releases the override and resumes `Populate`, spawn appearances and queue generation. Each new scan occurs at its ordinary round boundary. Only these existing consumers advance combat. |
| Scene staging and exit | `BattleEntryProgram` and `BattleDefeatedProgram` suspend the battle while the field interpreter owns its source-space shell. Resume the exact battle layout through the existing seed update via `With`. Defeated staging's own edits stay with `CompletedWorld` for field death/after-program. A terminal battle still displays its board. On victory/defeat/retreat field handoff the field owns its layout. Party carry contains no battle words. The next actual map load rebuilds from content and current flags. |

[Battle load and crop](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs) ·
[Region continuation](../../src/Sf2.Remake.Application/Runtime/Battles/BattleRoundContinuation.cs) ·
[Scene staging](session-and-programs.md#finite-defeated-scene-staging)

## Drawing and Search

At first mount, including hidden load and restored entry, build terrain from
the current battle layout. On each presentation compare its reference with the
last presented one. A changed reference updates all mounted low/high layers
through `BattlefieldTerrain.PresentLayout`, including animated tiles and HD
neighborhoods. Keep board nodes, actors, clocks and camera. Route resource
preparation errors to the existing adapter failure display.

- The main plane samples working (x,y) for local cell (x,y). At a crop origin
  of (16,19), working (0,0) starts with the word from map (16,19). A subsequent
  script write to (0,0) must appear at that cell. Retain the geographic origin
  for area selection, camera bounds, board transform and source-coordinate
  observations. A shared plane uses the same working address for both priorities.
- A separate plane samples from its packed area start, with its existing
  target-follow, parallax or wrapped rear offset. Layer type chooses the main
  plane. Use working sample coordinates and corresponding bounds for texture
  and neighbor lookup. Preserve tile priority, roof clear and overlay transparency.
  [Battlefield map projection](../godot/battle-scenes.md#battlefield-maps) · [Nonzero crop and roof](../verification/battles.md#castle-battle-projection)
- Remove the viewport's packed flag-reload branch and the layers' reconstruction
  from `_originalLayout`. Otherwise setting F387 before the camera wait could
  install its final template. At battle Search admission bind the open word from
  `map.Search.OpenChest` alongside the chest's flag and crop-local position.
  On a new receipt set that cell on the **current** layout in the same revision
  as the grant and flag. Reuse the field's single-cell write. Full, occupied and
  already-open cases retain the layout. Chest labels and receipt observations
  can still derive from flags. [Battle Search](session-and-programs.md#battle-search-and-chest-return)

## Settled saves

Keep `BattleSave.RequireStable` and its connected route, music, movement and
revision checks. A region wait stays busy. For a settled capture, build the
layout that restore would derive from the **saved** encounter, flags and placed
leader, including the roof and chest rules above. Compare all words directly.

- When that reconstruction equals the live layout, use the existing v2/v4/v5
  writer. Legacy records reconstruct the map from their saved inputs. Mapless
  records retain their existing absence.
- On a difference, write battle **format 7**, kind `battle-player-input`, with
  exactly 4,096 row-major unsigned words in `BattleSaveData`. The values occupy
  8 KiB (under 25 KiB compact decimal JSON before the envelope). This bounded
  field avoids replay or a patch format. Only normal loaded layouts and
  copy/chest writes are admitted here (`BlankBlockZero` is false).
- Add early v7 dispatch to the existing codec. Require a bound map, the exact
  word count and ushort range. Forbid the operand on old wire versions. Carry
  `HasClassTerms` explicitly on v7 and validate timed status/refresh operands
  independently. Keep route/enemy recipe revisions and the 1 MiB cap.
  In detached `BattleRestore.Build`, install v7 words directly, compare the
  reconstructed layout on recapture and publish the queued actor at Movement.
  No initialization, region replay or load templates run over the saved words.
  [Reconstruction contract](battle-save-and-continue.md#state-ownership-and-reconstruction-proof) · [Version protection](battle-save-and-continue.md#future-shape-protection-and-binary-rollback)

## Implementation write set

Use the retained #2692 world and #2691 standalone as read-only inputs. In the
Battle40 producer register and compile the two pinned `cs_regiontriggered` files
with `OriginalPrograms`. Replace the named frontier bodies at
`rbcs-battle40-1` and `rbcs-battle40-2` after checking their source labels.
Keep the row order region 0/F387 then region 1/F388. Mount the same compiled
instructions in standalone's `BattleStoryDefinition`. Its battlefield member
carries geometry, visuals, the two compiled programs and Map54's ordered layout
events through the existing instruction and event readers.
Earlier bundles keep their recorded frontier. Leave the Map56 warp, outcome
and unrelated package members at their accepted boundaries.

| Directory | Files for this slice |
| --- | --- |
| `src/sf2tool/` | `remake_battle40_content.py` owns both preparation routes and the update of the retained pair to fresh output. |
| `remake/src/Sf2.Remake.Content/Scenarios/` | `PrivateBattlefieldReader.cs`, `PrivateBattleScenarioReader.cs`, `BattleStoryReader.cs`, `ExplorationContentReader.cs` and `BattleSearchReader.cs`. Return the optional standalone story alongside the existing presentation to its sole caller. Admit program source metadata and validate both targets. Both readers use the same layout-event parser. |
| `remake/src/Sf2.Remake.Domain/Battles/` | `State/EngineBattleState.cs` carries the layout. `Rules/BattleSearch.cs` carries the bound open word. |
| `remake/src/Sf2.Remake.Application/Runtime/` | `GameSession.cs`, `Battles/BattleAdvancer.cs`, `Exploration/BattleEntry.cs`, `Battles/BattleRoundContinuation.cs`, `Exploration/ProgramRunner.cs`, `Battles/BattleSearchContinuation.cs`, `Exploration/FieldSearch.cs`. Extract shared battle map selection, load/crop, roof and copy handling to new `Battles/BattleMapLayout.cs`. The runner delegates its battle arm here. |
| `remake/game/src/` | `Battles/BattleMapViewport.cs`, `Battles/BattlefieldTerrain.cs`, `Battles/BattleSessionView.cs` (live resource errors), `Maps/WorldViewportLayout.cs` (story pan speed). `BattleStoryView` already delivers the waits. |
| `remake/src/Sf2.Remake.Application/Runtime/Persistence/` | `BattleSave.cs`, `BattleSaveData.cs`, `BattleRestore.cs`. |
| `remake/src/Sf2.Remake.Content/Persistence/` | `SaveRecord.cs`, `BattleSaveWire.cs`, `OpeningSaveJson.cs`. Reuse existing slot publication. |
| `remake/tests/Sf2.Remake.Engine.Tests/` | `BattleRegionProgramTests.cs`, `BattleSearchTests.cs`, `BattleSaveRegionTests.cs`, `Battle40ContentTests.cs`, `Battle40EntryTests.cs`. |

After implementation, record the observed boundary in [Odd Eye](battle40-odd-eye.md),
[battle save](battle-save-and-continue.md) and [battlefield maps](../godot/battle-scenes.md).
The source compiler already lowers the required operations.

## Minimum acceptance for implementation

1. **Ordered play.** Read authored instruction JSON, compose the admitted programs
   with a small typed map and a legal nonzero crop, then use `GameSession.Start`
   and normal commands. Use distinct full words and a reload template deliberately
   different from the script. At the camera wait check the played flag and zero
   copies. At the first tick wait check the first write, its high bits and an
   untouched neighbor. A stale token retains that prefix. Resume and have a later
   copy read the earlier result. Check the same actor positions, HP, queue and
   combat terrain across copy/wait, then ordinary spawn/queue work and the next
   action with the final layout. Exercise row 1 alone and two eligible rows on
   successive scans. A fresh load with both flags applies both rectangles in order.
   Place distinguishable words in the crop and packed plane and check their
   respective addresses. A claimed chest must keep a prior copy elsewhere.
2. **Continue.** Extend the connected, save-eligible region case. Make the
   settled words differ from the flag template. Use real wire write/read and
   detached restore. Compare the board, guard and next action with uninterrupted
   play. Include an existing-format case and reject an incomplete v7 layout.
   Battle40 itself lacks the outcome route required for settled saves.
   [Region save case](../../tests/Sf2.Remake.Engine.Tests/BattleSaveRegionTests.cs)
3. **Actual Battle40.** Replace the standalone three-north/Stay frontier assertion
   and the connected held-F490 frontier read. Check both bindings, source order,
   a first-copy wait and the final words of each body. For row 1 use a legal
   controlled placement in its polygon with F387 held. Follow the real dispatcher
   through to the next player input. Keep the full opening result from #2692.
4. **Visible projection.** Using ordinary input and bounded clock grants, read `observe state` and
   `observe terrain` at the camera wait, after a copy and at control return.
   Verify a discriminating drawn block/priority sample, stable build count,
   layer redraw and host/process errors. If Map54's changes are indistinguishable
   in the existing first/first-context/animated samples and draw totals, use a
   clearly synthetic copy to the first sampled cell with distinct drawable
   blocks in a disposable standalone input for this check. The actual Map54
   program remains the managed content case. [Observation commands](../verification/debug-port.md#wire-contract-version-2)

Run `uv run sf2 verify engine` and `uv run sf2 verify adapter` in the
implementation slice, plus the named private consumer and the bounded native
observation. Use the committed planner for other affected content gates.

**Confirmed:** The managed cases exercise both original region bodies, both ordered reload
templates, a nonzero crop, chest retention and wire Continue after an incremental change.
The actual Map54 native run distinguishes its first copy by nine removed low-priority
foreground tile draws and reaches the next action menu with one board build.
[Map54 readback](battle40-odd-eye.md#region-scenes-and-live-drawing) ·
[Settled save](battle-save-and-continue.md)

**Unknown:** Natural victory, long campaign save inheritance and original frame timing.
