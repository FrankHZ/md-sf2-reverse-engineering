# Battle28 bridge transition audit

This is the Stage A preflight for [#2532](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2532)
preflight under [#1818](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1818).
High rigor applies because the transition crosses encounter admission, scripted field state,
outcome delivery and persistence. Each boundary needs its own evidence before the route can be
accepted. The [original-game research owner](../../../docs/research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md)
holds the static source observations. The [Battle27 owner](battle27-tristan-approach.md) holds the
accepted predecessor and its runtime evidence.

## Predecessor and route evidence

**Confirmed** at accepted commit `07fc8a688eda1d24f847fe351ddc645b79c254d9`. The
[selection](../content/metadata/selection.json) names gameplay `battle27-v1`, opening `hd-v1`,
entry `witch-v1` and display catalog `campaign-zh-cn-battle27-v1`. All twelve entry files
returned by `debug_environment` in the [role resolver](../../../src/sf2tool/remake_media_selection.py)
exist under the configured shared root. Battle27 code and the published canonical gameplay/catalog
pair are accepted. Review inputs resolve through that canonical pair. The implementation scratch
has been retired after acceptance.
The pair is formally selected by #2537. Its producer predecessor remains the independently
accepted `field-search-v1` and `campaign-zh-cn-item-purpose-v1` described in the Battle27 owner. The
[registered ROM verifier](../../../docs/operations/local-private-inputs.md) passed at 2,097,152
bytes with header and computed checksums both `8921`.

**Confirmed** within the accepted layout model. The ordinary walking route from the Battle27
return area to the Tristan approach crosses the bridge transfer markers. A west-side approach
already has an accepted candidate witness. The research owner records two entrance requests and
an unlock-dependent encounter scan. These facts leave an independent bypass **Unknown**. Source
exit rows establish possible destinations. A post-outcome walk reaching and consuming the far
exit is still **Unknown**. [Walking topology](battle27-tristan-approach.md#walking-topology-and-the-bridge-seam) ·
[Return and exits](../../../docs/research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md#actual-return-consumption-and-the-two-exits)

## Engine and save boundaries

| Boundary | Confirmed consumer behavior and its consequence |
| --- | --- |
| Admission | `MapTransfer.Apply` scans eligible routes against the destination setup before it rebuilds the field. The before program therefore owns any map and population changes before `BattleEntry` captures the field binding. The existing encounter producer excludes 28 from `SUPPORTED_ENCOUNTERS`. The code path establishes where selection happens and where static admission stops. [Transfer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs) · [Entry](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs) · [Producer](../../../src/sf2tool/remake_exploration_battles.py) |
| Start program | `BattleEntryProgram` stages a view of the initialized battle for text, camera, flags and finite control flow. On completion the stored combat state resumes with text RNG carried back. Movement and actor, resource or lifecycle mutations are outside its instruction allowlist. Program effects need to be evaluated at their actual hook, since a typed field operation can still fail here. [Entry projection](../../src/Sf2.Remake.Application/Runtime/Battles/BattleEntryProgram.cs) |
| Actor follow guard | The research owner's consumer snapshot predates the current source-scoped reader. The producer still supplies actor operands and offsets. The reader derives the optional HP guard from the source operand, and `ProgramRunner` checks the live party actor before resolving scene aliases. HP zero skips the instruction. A missing guard actor faults. A valid guard binding and correct live population remain separate questions from whether the instruction type exists. [Reader](../../src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs) · [Execution](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs) |
| Outcome return | `ReturnBattleMap` consumes a pending script destination once and disables a second battle scan. It always passes `MapLoadMode.Rebuild`. The existing `Preserve` branch of `MapTransfer.Apply` instead keeps the current layout and population and validates the new position. The accepted source record distinguishes a first victory retaining scene aliases and working layout from a completed victory rebuilding the visit. An explicit return to the same map via the current outcome caller would discard the retained visit. [Return instruction](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs) · [Transfer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs) · [Source outcomes](../../../docs/research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md#actual-return-consumption-and-the-two-exits) |
| Repeat, loss and retreat | The default source outcome policy suppresses the after program on completed victory. Loss and paid retreat resolve a live egress destination through the current church anchor and route policy. Distinct incomplete and completed flags stay material to both admission and outcome. Separate observations are required for first and repeat return and for a legal loss or retreat anchor. [Outcome policy](../../src/Sf2.Remake.Application/Gameplay/Sf2/Sf2OutcomeReturnPolicy.cs) · [Outcome caller](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleOutcome.cs) |
| Save and Continue | The battle save requires settled player selection with no pending story or scene work. The settled field snapshot captures layout changes, entity origins, aliases and action bindings, and verifies reconstruction before issuing a save. Stable control by itself cannot prove a retained visit is saveable. A Continue observation must check preserved visit state and a subsequent ordinary action. [Battle save](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleSave.cs) · [Settled field save](../../src/Sf2.Remake.Application/Runtime/Persistence/SettledFieldSnapshot.cs) · [Visit bindings](../../src/Sf2.Remake.Application/Runtime/Persistence/FieldVisitSnapshot.cs) |

## Stage B acceptance boundaries

- Resolve the return contract before relying on a content binding. A minimal authored case can
  distinguish a same-map retained return from a rebuild using a changed layout cell and a scene
  alias. It can also observe whether the return consumes its destination once and leaves ordinary
  field input available. The repeat case should prove the expected fresh population separately.
- A settled combat save and a settled field save exercise different readers. Verify each from a
  lawful predecessor. For the field case, exercise whichever entity, alias and layout state is
  required after Continue, then walk through a normal exit. A debug landing beyond the bridge
  cannot establish traversal.
- **Unknown** for actual complete encounter admission, bilingual scene delivery, native control
  and the complete runtime route. The static closure and proposed implementation budget below
  support a separate Phase B dispatch. Phase A delivers this document only.

## Complete encounter and script closure

**Confirmed** from the fixed `c834c652b6862bc5679fd7f69a38a7093206efc6` source checkout,
registered canonical import, and current consumers. Battle28 uses Map47 crop (0,0,26,38),
12 formation positions, 16 starting enemies, three regions and one AI point. There is no upgrade,
spawn wave, region script or item drop row. All placement items are NOTHING, so definition gear
survives. Preserve the actual carried roster, dead/reserve members, inventory and church anchor.
All eight enemy types use enhanced spell power. The source's full placement and stat tables remain
in the [research owner](../../../docs/research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md#formation-enemies-and-actual-battle-population).

| Logical IDs and definition | AI, book and equipment | Current capability and remaining binding |
| --- | --- | --- |
| 128 Wizard72 | LEADER, point0. BLAZE3, Flail +19, Mage. | Existing ordered AI, rank fallback, fire resistance and 150% critical/double/counter at 1/32. Bind body38/0 and map sprite136. This row owns leader cleanup. |
| 129 Master Monk82 | HEALER3, point0. HEAL4, DISPEL1, Brass Knuckles +39, Healer. | Existing HEAL4 level selection, silence, DISPEL target scoring and MasterMonk prowess, 125% critical 1/4, double1/8, counter1/16. Bind body41/2 and sprite146. Verify both a healing and a support opportunity through real AI. |
| 130 Dark Soldier18 | ATTACKER3, point0. ATTACK1, Large Axe +25, Regular. | Existing physical, ordinary prowess and book. The source support command rejects ATTACK before target scoring, matching the current support allowlist. Bind body5/1 and sprite82. |
| 131,134,141,143 Lesser Demon45 | ATTACKER1. BLAZE3 and BOOST2, unarmed, Flying. Regions15,15,0,1 respectively. | Existing flying movement, status resistance and ordinary prowess. BOOST reaches the same source support rejection as ATTACK. BLAZE remains usable. Bind body24/1 and sprite109. |
| 132 Lizardman19 | SENTRY, no orders/book. Large Axe +25, Regular. | Existing stationary command sequence, ice weakness, 150% critical1/8, double1/32, counter1/16. Bind body12/0 and sprite83. |
| 133 Dark Sniper62 | SENTRY, no orders/book. Hyper Cannon +40, Stealth Archer. | Existing range2–3, 150% critical1/32, double/counter1/16. Bind body32/1 and sprite126. |
| 135,136,142 Wyvern46 | ATTACKER1, FLAME1, unarmed, Flying. 136 follows live ally0 in region0. 142 uses region1. | Battle27 already supplies FLAME damage, zero MP cost, silence immunity, poison critical and counter1/16. Bind body26/0 and sprite110. Preserve follow-target0 as an ally reference. |
| 137–140 Worm20 | First three SENTRY, last ATTACKER1/region2. No book/gear, Stealth. | Existing poison/counter tuple, stealth movement and unarmed range1. New body13/1 and sprite84 bindings, plus the missing WORM→(13,1) species mapping in `BattleSceneContentReader.Body`. |

Ordinary prowess above means 150% critical1/32, double1/32, counter1/16. All equipped items have
Use NOTHING. Region flags90–92 begin clear, all formations lie outside them, and 15/15 rows can
act without a region flag. Initial initiative depends on carried party and RNG. The current reader
accepts HEALER3/SENTRY, Mage/Stealth Archer and FOLLOW_TARGET0. Its region-program restriction
excludes only 32/40. The remaining encounter gates are the explicit producer/reader identity pin and scene-builder admission for28.
Shared rewards, status, difficulty refresh and leader cleanup already exist. First-source runtime
choices remain **Unknown**. [Reader](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs) ·
[Physical bindings](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleActionBindings.cs) ·
[Healing and attack AI](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EnemySpellDecision.cs) ·
[Support AI](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EnemySupportDecision.cs)

**Confirmed** by an in-memory invocation of the existing `OriginalPrograms`, with scene map47
admitted, on both complete source hook files. Before lowers to120 instructions and after to353.
Recursive inspection of programs and all nine reached action streams finds one `native-call`,
the final `warp MAP_CURRENT` in after. The compiler's map gate excludes255. Merely admitting255
would produce an unresolved `map-255` destination. The producer and typed return consumer need
an explicit current-map preservation contract. Prefer carrying the existing `OrdinaryWarp.Mode`
through queued return, resolving current map at execution, and consuming its preserve mode once. No emitted package or candidate was produced.

| Lifecycle | Population, mutation and required consumer |
| --- | --- |
| Two Map74 entries | (50,31) requests47/(1,8)/Right, (52,31) requests47/(24,30)/Left. F428 selects28. F478 clear admits before, then fresh battle initialization. Held F478 skips before/start. The start hook is empty, so the Battle27 entry projection requires no new mutation merge for this hook. |
| Before scene | `bbcs_28` loads scene47, then `ce_4C03C`. Flag followers precede fixed rows and main physical0. Peter is deduplicated when already declared. Logical128 is Caravan,129 the posed woman,130–133 four Worm scene actors. FOLLOWER_B depends on live F74/F68/F70 ordering. All nine text calls and asynchronous/waited movements must finish at their actual service boundaries before battle initialization replaces the population. No layout copy, collapse timer, item transaction or rescue reward occurs. |
| Combat | Fresh combatants replace the before actors. With F528 clear, one motionless woman at(12,24) uses sprite176. She has HP0 and does not enter initiative, collision occupancy through living combatants, targeting or victory counts. The source's alias31 points to her. Existing neutral presentation supports completed-flag gating, position and facing. The empty start/end hooks never consume this alias. Preserve the visible neutral through battle Continue using the existing completed-flag scene content. If a future script reads alias31 during combat, its authoritative projection requires separate admission. |
| After scene | `abcs_battle28` explicitly rebuilds with `ce_4C3B4`, restoring flag follower B. Logical128 becomes the posed woman/Cameela,129 Caravan,130 the effect actor. Actor128 changes sprites176→197→175→156. Actor130 uses178 and is hidden after its visual movement. Existing operations cover priority, sprite changes, quake, white flashes, camera following, jumps, resizing, orientation and motion separately. All 48 text calls, final three guarded follows and the current-map return belong to this one outcome continuation. |
| First victory | Bowie alive and Wizard128 dead admits leader cleanup, or enemy exhaustion wins. Simultaneous defeat has precedence. Heal eligible allies, run after once, shared JoinForce(0), clear428/set528 while retaining478. Preserve the final working visit and move main to(16,30)/Right. Resolve the remaining warp lowering and rebuild mismatch together. |
| Repeat victory | A legally supplied428/528 admission clears428 on selection, skips the neutral and after, uses the member-derived explicit47 return and fresh population. There is no level-based enemy upgrade. Scene followers and temporary aliases disappear through the ordinary rebuild. |
| Loss or escape | Use a lawful live Pacalon town/castle anchor, or Tristan only after its visit is admitted. Loss revives Bowie and halves gold. Egress costs8 MP and Wing consumes the selected item before recovery. Incomplete428 survives, completed428 clears,528 is never newly set,478 survives. Repeat combat may be supplied as a controlled case, with its origin stated. |

The nine action streams are Init, Jump, 2xRightLeft, 2xUpDown, JumpRight, StopMoving,
DeactivateAutoFacing, JumpLeft and TwirlShrinkDisappear. Current lowering handles their complete
instructions, including the last stream's43 operations and source orientation/refresh distinction.
This establishes static conversion. Adapter delivery, wait completion and visual timing are
**Unknown** until observed. The existing field renderer reads render size and sprite refresh state.
[Program lowering](../../../src/sf2tool/remake_exploration_programs.py) ·
[Action lowering](../../../src/sf2tool/remake_exploration_actions.py) ·
[Neutral binding](../../../src/sf2tool/remake_battle_scene_content.py) ·
[Neutral display](../../game/src/Battles/BattleMapViewport.cs)

## Resources and ordinary exit

**Confirmed** by metadata and JSON inspection of the formally selected Battle27 pair. Its gameplay
closure is398,057,098 bytes. Seven of the eight enemy body/palette pairs already occur in selected
scene banks. Worm13/1 is absent. `BattleSceneContentReader.Body` also lacks WORM and rejects its
scene with `scene-enemy-species`, so the finite WORM→(13,1) reader mapping is required alongside
the raster binding. Required map sprites84,176,175,156 are absent. Sprites136,146,82,
109,83,126,110,197,178,62 and the ordinary follower sprites209/213 exist. Map47 requires its own
palette0, tilesets0/24/25/26/57, blocks/layout and active area. Include both field and battle ground/
background choices, weapon/idle/cast/exit frames and the full carried ally roster. Reuse Original
fallback when HD coverage is absent. Cameela portrait44 is absent and needed for the C0 text controls.

English world text2661–2717 is present, all57 matching Chinese `world.text` rows are absent.
Worm `name.enemy`20 is absent, the other seven enemy names exist. Add controls-preserving Chinese
rows from the registered localization authority and bind portrait/speaker cues through the actual
text reader. Retain all prior item-purpose wording. The battle's HEAL, DISPEL, BLAZE and FLAME
effects already have consumers, but their per-encounter actors and effects still require scene
binding. Music BATTLE_THEME_3 command33, hit84 and jump87 are in the selected audio command set.
Monster scream94 and woman/Cameela speech71 are absent and require bindings. Posed woman,
effect and Worm use source fallback speech74. Source dialogue properties give Cameela44/71
and young woman no portrait/71. Preserve timer/variant identity through existing audio preparation.
A command-number match alone does not prove the right recording.

**Confirmed** for static layout traversal. Starting at the scripted return(16,30), nine east
candidates reach the actual east warp cell(25,30). The source row uses X25 with wildcard Y and
requests Map74(53,31)/Down. From that landing, a stay-on-map path is north to(53,22), west to(52,22),
north to(52,21), eleven steps. It avoids both bridge markers. The next north candidate is the
Tristan marker(52,20). Keep town admission as the #2531 frontier until its owning slice is accepted.
The west bridge exit is also statically reachable in45 steps, terminating at(0,7) and returning
Map74(49,31). These checks use the canonical4096-word layouts, matching horizontal stair pairs,
Map47 area0..25/0..37, collision maskC000 and warp-before-collision dispatch. They omit moving
actors, input ownership and timing. Actual traversal with retained Caravan/followers remains
**Unknown** and is an explicit native acceptance checkpoint.

## Proposed implementation ownership and budget

Phase B should use one worker, current accepted main and the formally selected Battle27 pair.
Its outcome is the complete bridge journey through ordinary east return and the Tristan doorstep,
plus first/repeat result and save behavior. The following exact paths form the initial write budget.
Inspect current line counts before changes and extract only affected responsibilities if an
oversized owner requires it. Sharing or extending this list needs an ownership check.

| Ordered group | Proposed paths and reason |
| --- | --- |
| Encounter and content | `src/sf2tool/remake_exploration_battles.py`, `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs`, `src/sf2tool/remake_battle_scene_content.py`, [remake/src/Sf2.Remake.Content/Scenarios/BattleSceneContentReader.cs](../../src/Sf2.Remake.Content/Scenarios/BattleSceneContentReader.cs), new `src/sf2tool/remake_battle28_content.py`. Add the finite WORM→(13,1) species mapping in `Body`, admit the pinned encounter, one neutral binding and one bounded successor producer using existing maps, programs, scene and catalog helpers. Preserve prior encounter ordinals and all unrelated inputs. |
| Retained result | `src/sf2tool/remake_exploration_programs.py`, `remake/src/Sf2.Remake.Application/Content/Scenarios/StoryProgram.cs`, `remake/src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs`, `remake/src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs`, `remake/src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs`. Represent current-map return explicitly, reuse preserve mode and consume it once at outcome return. Keep ordinary explicit-map rebuild behavior. |
| Save and behavior evidence | `remake/src/Sf2.Remake.Application/Runtime/Persistence/FieldVisitSnapshot.cs`, `remake/src/Sf2.Remake.Application/Runtime/Persistence/SettledFieldSnapshot.cs`, new `remake/tests/Sf2.Remake.Engine.Tests/BattleRetainedReturnTests.cs`. The two persistence files are conditional edits only if the retained scene cannot round-trip under existing origin/action bindings. Tests cover actual return behavior and stable save reconstruction across changed valid states. |
| Owning documentation and gate routing | `remake/docs/application/battle28-bridge.md`, `remake/docs/content/campaign-flags.md`, `remake/docs/content/asset-inventory.md`, `src/sf2tool/verification_engine_paths.py`. Describe actual accepted capability and register the new payload producer for affected consumers. Main-gate serializes these shared paths. |

This is 17 proposed tracked paths, including two conditional persistence owners. The existing enemy AI,
combat spell, prowess, entry scene, neutral framework and validation tooling cover this static scope. An actual reader or native failure can justify a bounded amendment with its
exact owning path. In particular, inspect `BattleMapViewport` for neutral presentation before
assuming it requires a code change. Metadata selection/publication remains a later main-gate slice.

Use existing producer helpers to prepare encounter/scene once, bind the map, resources and hooks,
then consume the whole candidate through the private reader before native admission. Require zero
native/unsupported operations on both reached scripts. Compare all preserved maps, programs,
encounters and catalog rows directly. A failed reader is a stop for diagnosis before launching
Godot. The current-map return, surviving scene origins and settled save contract must be resolved
before considering the journey accepted.

Planning estimates use the measured398.1MB predecessor and113.6MB world. Budget one successor at
at most450MiB logical bytes, changed world/scene/catalog at most150MiB, and at most1.5GiB total
new lane output including a second reproducibility candidate and dependencies. Unchanged canonical
payloads may use the existing read-only linking mechanism. Reserve128MiB separately for task-owned
external saves/logs, with main-gate cleanup after acceptance. Plan3GiB peak Python memory for JSON
parse plus serialization and4GiB for the native process. Processing is linear in the selected world,
resources and direct comparisons, with one worker and one owned native instance. Pilot the single
Map47 raster and encounter scene, then re-estimate before exceeding either cap. Expected preparation
is minutes and bounded native observations tens of minutes, with no external model/API budget.
Those are planning estimates, not measurements from a completed Phase B run.

Minimum acceptance comprises six small scenarios. First, ordinary west entry from the accepted
Battle27 return, complete before, neutral display and first player input, including battle Save/
fresh Continue and one ordinary action. Second, east entry with seen intro and changed lawful party
bindings, proving no repeated intro and correct neutral gating. Third, first victory with other foes
alive, full after, retained aliases/layout, field Save/Continue, east exit and doorstep. Fourth,
completed repeat victory with no after/neutral and fresh field population. Fifth, legal loss plus
paid Egress/Wing alternatives using the current church anchor and checking flags/custody. Sixth,
targeted AI actions for Monk HEAL4/DISPEL, SENTRY range, poison, FLAME and BLAZE. Shared already
accepted behavior needs only the minimum changed-route witness. Controlled seeds/state must be
identified and never substitute for the ordinary approach/exit witness. Preserve first completed
failures and rerun only affected cases. Native observations use state, input, projection and errors.

Use engine-unit for changed behavior, adapter-build and private-admission-build for affected product
consumers, plus the planner-selected producer/research checks. Run the actual private reader,
candidate comparison and native cases separately from public CI. Phase A itself is documentation
scope and requires no executable suite.

## Reproduction boundary

From the assigned checkout, load the ignored config and verify the registered ROM. Use
`git show HEAD:remake/docs/content/metadata/selection.json` for the tracked snapshot. Resolve it
with `read_selection`, `shared_root` and `debug_environment` in the existing resolver and check
only file presence when recording the selected inputs. Keep resolved absolute paths local.

```powershell
. ./local/private-inputs.ps1
uv run --locked sf2 rom verify
uv run --locked sf2 verify plan --base origin/main --head HEAD
git diff --check origin/main..HEAD
```

This audit used static source and code inspection, file metadata and the narrow ROM verifier.
Selected entry files total about126MB and the canonical JSON is12,000,595 bytes. Bounded JSON
reads inspected the world and scene banks sequentially. No media copies were needed. Scratch
contains only review text, far below16MiB. It used the assigned checkout and created no external run.

For the script audit, instantiate `OriginalPrograms(canonical, upstream, 32, [47])`, register
`disasm/data/battles/entries/battle28/cs_beforebattle.asm` and `cs_afterbattle.asm`, then call
`compile("bbcs_28")` and `compile("abcs_battle28")`. Walk `programs` and `actions` recursively for
`op == "native-call"`. Expected output is the one final warp above. This uses existing read-only
lowering and requires no invocation of a package producer. Validate the canonical identity with
`checked_canonical(canonical_path, upstream)` first. Both input paths come from local configuration.
For topology, breadth-first search each4096-word layout with the exact stair pairing in
`OriginalMapTraversal.ResolveCandidateTarget`, active area bounds and the event-before-collision
rule in `MapEventDispatcher`. Stop on X25/X0 candidates on47. Exclude bridge markers when searching
74 from(53,31) to(52,21). The listed short east paths can also be checked cell by cell.
